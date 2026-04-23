using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public static class Database
    {
        // ── Color & Config ──────────────────────────────────────────────
        private static string _connectionString = "Server=127.0.0.1,60858;Database=CN.Net;User Id=sa;Password=1107;TrustServerCertificate=True";

        /// <summary>
        /// Mã hóa mật khẩu sử dụng SHA256 để bảo mật thông tin trong DB
        /// </summary>
        private static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return "";
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        /// <summary>
        /// Xác thực đăng nhập. Trả về (AccountID, FullName, Role) nếu thành công, null nếu sai.
        /// </summary>
        public static (int AccountID, string FullName, string Role)? Login(string username, string password)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT AccountID, FullName, Role FROM Accounts WHERE Username = @U AND Password = @P AND IsActive = 1",
                    conn);
                cmd.Parameters.AddWithValue("@U", username ?? "");
                cmd.Parameters.AddWithValue("@P", HashPassword(password));
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int id       = reader.GetInt32(0);
                    string name  = reader.IsDBNull(1) ? username : reader.GetString(1);
                    string role  = reader.IsDBNull(2) ? "Staff"  : reader.GetString(2);
                    return (id, name, role);
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Login Error: " + ex.Message); }
            return null;
        }

        public static bool VerifyAccount(string username, string email)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Accounts WHERE Username = @U AND Email = @E AND IsActive = 1",
                    conn);
                cmd.Parameters.AddWithValue("@U", username ?? "");
                cmd.Parameters.AddWithValue("@E", email ?? "");
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
            catch { return false; }
        }

        public static bool ResetPassword(string username, string newPassword)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Accounts SET Password = @P WHERE Username = @U",
                    conn);
                cmd.Parameters.AddWithValue("@P", HashPassword(newPassword));
                cmd.Parameters.AddWithValue("@U", username ?? "");
                cmd.ExecuteNonQuery();
                return true;
            }
            catch { return false; }
        }


        // ═══════════════════════════════════════════════════════════════
        //  CUSTOMER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Lấy danh sách tất cả khách hàng kèm tổng đơn và tổng chi tiêu</summary>
        public static List<(int ID, string Name, string Phone, string Address, int OrderCount, long TotalSpent)>
            GetCustomers()
        {
            var list = new List<(int, string, string, string, int, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT c.CustomerID,
                           ISNULL(c.CustomerName,''),
                           ISNULL(c.PhoneNumber,''),
                           ISNULL(c.Address,''),
                           COUNT(i.InvoiceID),
                           ISNULL(SUM(i.TotalAmount),0)
                    FROM Customers c
                    LEFT JOIN Invoices i ON c.CustomerID = i.CustomerID
                    GROUP BY c.CustomerID, c.CustomerName, c.PhoneNumber, c.Address
                    ORDER BY c.CustomerName", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
                              r.GetInt32(4), Convert.ToInt64(r.GetValue(5))));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("GetCustomers: " + ex.Message); }
            return list;
        }

        /// <summary>Lấy danh sách hóa đơn theo SĐT khách hàng</summary>
        public static List<(string MaHD, string NgayGio, long TotalAmount, string TrangThai)>
            GetInvoicesByCustomer(string phone)
        {
            var list = new List<(string, string, long, string)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT 'HD' + RIGHT('000'+CAST(i.InvoiceID AS VARCHAR),3),
                           FORMAT(i.InvoiceDate,'dd/MM/yyyy HH:mm'),
                           i.TotalAmount,
                           ISNULL(i.Status,'')
                    FROM Invoices i
                    JOIN Customers c ON i.CustomerID = c.CustomerID
                    WHERE c.PhoneNumber = @Phone
                    ORDER BY i.InvoiceDate DESC", conn);
                cmd.Parameters.AddWithValue("@Phone", phone ?? "");
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetString(0), r.GetString(1), Convert.ToInt64(r.GetValue(2)), r.GetString(3)));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("GetInvoicesByCustomer: " + ex.Message); }
            return list;
        }

        /// <summary>Thêm hoặc cập nhật thông tin khách hàng</summary>
        public static bool SaveCustomer(int? custId, string name, string phone, string address)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                SqlCommand cmd;
                if (custId.HasValue)
                {
                    cmd = new SqlCommand(@"
                        UPDATE Customers SET CustomerName=@Name, PhoneNumber=@Phone, Address=@Addr
                        WHERE CustomerID=@ID", conn);
                    cmd.Parameters.AddWithValue("@ID",   custId.Value);
                }
                else
                {
                    cmd = new SqlCommand(@"
                        INSERT INTO Customers (CustomerName, PhoneNumber, Address)
                        VALUES (@Name, @Phone, @Addr)", conn);
                }
                cmd.Parameters.AddWithValue("@Name",  name    ?? "");
                cmd.Parameters.AddWithValue("@Phone", phone   ?? "");
                cmd.Parameters.AddWithValue("@Addr",  address ?? "");
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("SaveCustomer: " + ex.Message); return false; }
        }

        /// <summary>
        /// Lấy danh sách các hãng sản xuất đang hoạt động (IsActive = 1)
        /// Trả về một List các Tuple (Tên hãng, Chú thích phụ, Đường dẫn logo)
        /// </summary>
        public static List<(string Name, string Sub, string LogoPath)> GetBrands()
        {
            var list = new List<(string Name, string Sub, string LogoPath)>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT BrandName, Subtitle, LogoPath FROM Brands WHERE IsActive = 1", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString(0);
                            string sub = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            string logo = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            
                            list.Add((name, sub, logo));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // In ra lỗi kết nối ở cửa sổ Output (nếu có lỗi sai đường dẫn, mật khẩu...)
                System.Diagnostics.Debug.WriteLine("Database Connection Error: " + ex.Message);
            }
            
            return list;
        }

        /// <summary>
        /// Lấy danh sách sản phẩm theo Tên hãng (BrandName)
        /// Nếu bảng ProductVariants đã có, sẽ JOIN lấy giá rẻ nhất và tổng kho. Ngược lại trả về giá 0.
        /// </summary>
        public static List<(string Name, long Price, int Stock, string ImgUrl)> GetProductsByBrand(string brandName)
        {
            var list = new List<(string Name, long Price, int Stock, string ImgUrl)>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    // Script kiểm tra nếu bảng ProductVariants tồn tại thì JOIN, không thì SELECT chay
                    string query = @"
                        IF OBJECT_ID('ProductVariants', 'U') IS NOT NULL
                        BEGIN
                            SELECT p.ProductName, ISNULL(MIN(v.Price), 0), p.Thumbnail, ISNULL(SUM(v.Stock), 0)
                            FROM Products p
                            JOIN Brands b ON p.BrandID = b.BrandID
                            LEFT JOIN ProductVariants v ON p.ProductID = v.ProductID
                            WHERE (b.BrandName = @BName OR @BName = '') AND p.IsActive = 1
                            GROUP BY p.ProductID, p.ProductName, p.Thumbnail
                        END
                        ELSE
                        BEGIN
                            SELECT p.ProductName, CAST(0 AS BIGINT), p.Thumbnail, CAST(0 AS INT)
                            FROM Products p
                            JOIN Brands b ON p.BrandID = b.BrandID
                            WHERE (b.BrandName = @BName OR @BName = '') AND p.IsActive = 1
                        END";

                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@BName", brandName ?? "");
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString(0);
                            
                            long price = 0;
                            if (!reader.IsDBNull(1)) price = Convert.ToInt64(reader.GetValue(1));
                            
                            string thumb = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            
                            int stock = 0;
                            if (!reader.IsDBNull(3)) stock = Convert.ToInt32(reader.GetValue(3));
                            
                            list.Add((name, price, stock, thumb));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database GetProducts Error: " + ex.Message);
            }
            return list;
        }

        /// <summary>
        /// Lấy các phiên bản của sản phẩm (dung lượng, giá, tồn kho) theo tên sản phẩm.
        /// Bỏ qua phân tách theo màu vì mặc định là 'Đen'
        /// </summary>
        public static List<(int VariantID, string Capacity, string ColorName, long Price, int Stock)> GetProductVariants(string productName)
        {
            var list = new List<(int VariantID, string Capacity, string ColorName, long Price, int Stock)>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT v.VariantID, v.Capacity, v.ColorName, v.Price, v.Stock
                        FROM ProductVariants v
                        JOIN Products p ON v.ProductID = p.ProductID
                        WHERE p.ProductName = @PName
                        ORDER BY v.Price ASC";

                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PName", productName ?? "");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int vid   = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                            string cap = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            string clr = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            long price = reader.IsDBNull(3) ? 0 : Convert.ToInt64(reader.GetValue(3));
                            int stock  = reader.IsDBNull(4) ? 0 : Convert.ToInt32(reader.GetValue(4));
                            list.Add((vid, cap, clr, price, stock));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database GetProductVariants Error: " + ex.Message);
            }
            return list;
        }

        /// <summary>
        /// Lấy thông số kỹ thuật cấu hình cho một sản phẩm.
        /// </summary>
        public static (string[] labels, string[] values) GetProductSpecs(string productName)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT s.Screen, s.Chip, s.RearCamera, s.FrontCamera, s.Battery, s.OS
                        FROM ProductSpecs s
                        JOIN Products p ON s.ProductID = p.ProductID
                        WHERE p.ProductName = @PName";
                        
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PName", productName ?? "");
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string[] labels = new[] { "Màn hình:", "Chip:", "Camera sau:", "Camera trước:", "Pin, sạc:", "Hệ điều hành:" };
                            string[] values = new string[6];
                            for (int i = 0; i < 6; i++)
                            {
                                values[i] = reader.IsDBNull(i) ? "" : reader.GetString(i);
                            }
                            return (labels, values);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database GetProductSpecs Error: " + ex.Message);
            }
            
            // Fallback (Nếu lỗi hoặc chưa có data thì trả về thông số mẫu)
            return (
                new[] { "Màn hình:", "Chip:", "Camera sau:", "Camera trước:", "Pin, sạc:", "Hệ điều hành:" },
                new[] { "Chưa cập nhật", "Chưa cập nhật", "Chưa cập nhật", "Chưa cập nhật", "Chưa cập nhật", "Chưa cập nhật" }
            );
        }

        /// <summary>
        /// Lấy tồn kho thực tế từ bảng IMEI
        /// </summary>
        public static List<(int VariantID, string Name, string Img, string DungLuong, int Qty, string NgayNhap)> GetInventoryByBrand(string brandName)
        {
            var list = new List<(int, string, string, string, int, string)>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            v.VariantID,
                            p.ProductName + CASE WHEN v.Capacity IS NOT NULL AND v.Capacity <> '' THEN ' ' + v.Capacity ELSE '' END + CASE WHEN v.ColorName IS NOT NULL AND v.ColorName <> '' THEN ' ' + v.ColorName ELSE '' END AS FullName,
                            p.Thumbnail,
                            v.Capacity,
                            COUNT(i.IMEIID) AS StockQty,
                            MAX(i.DateImported) AS LastImport
                        FROM Products p
                        JOIN Brands b ON p.BrandID = b.BrandID
                        JOIN ProductVariants v ON p.ProductID = v.ProductID
                        LEFT JOIN IMEI i ON v.VariantID = i.VariantID AND i.IsSold = 0
                        WHERE (b.BrandName = @BName OR @BName = '' OR @BName = 'PHỤ KIỆN & KHÁC') AND p.IsActive = 1
                        GROUP BY v.VariantID, p.ProductName, v.Capacity, v.ColorName, p.Thumbnail";
                        
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@BName", brandName ?? "");
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int vid = reader.GetInt32(0);
                            string name = reader.GetString(1).Trim();
                            string img = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            string cap = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            int qty = reader.GetInt32(4);
                            string date = reader.IsDBNull(5) ? "N/A" : reader.GetDateTime(5).ToString("dd/MM/yyyy");
                            
                            list.Add((vid, name, img, cap, qty, date));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database GetInventory Error: " + ex.Message);
            }
            return list;
        }

        /// <summary>
        /// Lấy danh sách IMEI còn trong kho theo VariantID
        /// </summary>
        public static List<string>  GetIMEIsByVariant(int variantId)
        {
            var list = new List<string>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT IMEICode FROM IMEI WHERE VariantID = @VID AND IsSold = 0 ORDER BY DateImported ASC", conn);
                    cmd.Parameters.AddWithValue("@VID", variantId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch { }
            return list;
        }
        /// <summary>
        /// Lấy danh sách hóa đơn từ bảng Invoices JOIN Customers
        /// </summary>
        public static List<(string MaHD, string NgayGio, string KhachHang, string SoDT, long TongTien, string NhanVien, string PhuongThuc, string TrangThai)>
            GetInvoices(int? accountId = null)
        {
            var list = new List<(string MaHD, string NgayGio, string KhachHang, string SoDT, long TongTien, string NhanVien, string PhuongThuc, string TrangThai)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                string query = @"
                    SELECT
                        i.InvoiceID,
                        i.InvoiceDate,
                        ISNULL(c.CustomerName, N'Khách vãng lai') AS CustomerName,
                        ISNULL(c.PhoneNumber, N'') AS PhoneNumber,
                        i.TotalAmount,
                        ISNULL(a.FullName, N'') AS StaffFullName,
                        ISNULL(i.PaymentMethod, N'Tiền mặt') AS PaymentMethod,
                        i.Status
                    FROM Invoices i
                    LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
                    LEFT JOIN Accounts  a ON i.AccountID  = a.AccountID
                    WHERE (@AccID IS NULL OR i.AccountID = @AccID)
                    ORDER BY i.InvoiceDate DESC";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AccID", (object)accountId ?? DBNull.Value);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string maHD     = "HD" + reader.GetInt32(0).ToString("D3");
                    string ngayGio  = reader.GetDateTime(1).ToString("dd/MM/yyyy HH:mm");
                    string tenKH    = reader.GetString(2);
                    string sdt      = reader.GetString(3);
                    string khachHang = string.IsNullOrEmpty(sdt) ? tenKH : $"{tenKH} ({sdt})";
                    long tongTien   = reader.IsDBNull(4) ? 0 : Convert.ToInt64(reader.GetValue(4));
                    string nhanVien = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    string pttt     = reader.GetString(6);
                    string trangThai = reader.IsDBNull(7) ? "" : reader.GetString(7);
                    list.Add((maHD, ngayGio, khachHang, sdt, tongTien, nhanVien, pttt, trangThai));
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("GetInvoices Error: " + ex.Message); }
            return list;
        }

        /// <summary>
        /// Lấy chi tiết sản phẩm của một hóa đơn theo InvoiceID (số nguyên)
        /// </summary>
        public static List<(string ProductName, string Thumbnail, string IMEI, long UnitPrice, int Qty)>
            GetInvoiceDetails(int invoiceId)
        {
            var list = new List<(string ProductName, string Thumbnail, string IMEI, long UnitPrice, int Qty)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                string query = @"
                    SELECT
                        p.ProductName + N' ' + ISNULL(v.Capacity,N'') + N' ' + ISNULL(v.ColorName,N'') AS ProductName,
                        p.Thumbnail,
                        d.IMEICode,
                        d.UnitPrice,
                        d.Quantity
                    FROM InvoiceDetails d
                    JOIN ProductVariants v ON d.VariantID = v.VariantID
                    JOIN Products p ON v.ProductID = p.ProductID
                    WHERE d.InvoiceID = @IID";
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IID", invoiceId);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string name = reader.GetString(0).Trim();
                    string thumb = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    string imei = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    long price = reader.IsDBNull(3) ? 0 : Convert.ToInt64(reader.GetValue(3));
                    int qty = reader.IsDBNull(4) ? 1 : reader.GetInt32(4);
                    list.Add((name, thumb, imei, price, qty));
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("GetInvoiceDetails Error: " + ex.Message); }
            return list;
        }
        /// <summary>
        /// Lưu hóa đơn mới vào database khi thanh toán.
        /// Tự động tìm hoặc tạo khách hàng theo SĐT.
        /// </summary>
        public static bool SaveInvoice(
            string customerName, string phoneNumber, string address,
            int accountId, string paymentMethod,
            System.Collections.Generic.List<CartItem> items)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var tran = conn.BeginTransaction();
                try
                {
                    // 1. Tìm hoặc tạo khách hàng
                    int customerId;
                    var cmdFindCust = new SqlCommand(
                        "SELECT CustomerID FROM Customers WHERE PhoneNumber = @Phone", conn, tran);
                    cmdFindCust.Parameters.AddWithValue("@Phone", phoneNumber ?? "");
                    var existing = cmdFindCust.ExecuteScalar();

                    if (existing != null)
                    {
                        customerId = (int)existing;
                    }
                    else
                    {
                        var cmdInsertCust = new SqlCommand(@"
                            INSERT INTO Customers (CustomerName, PhoneNumber, Address)
                            VALUES (@Name, @Phone, @Address);
                            SELECT SCOPE_IDENTITY();", conn, tran);
                        cmdInsertCust.Parameters.AddWithValue("@Name",    customerName ?? "Khách vãng lai");
                        cmdInsertCust.Parameters.AddWithValue("@Phone",   phoneNumber  ?? "");
                        cmdInsertCust.Parameters.AddWithValue("@Address", address      ?? "");
                        customerId = Convert.ToInt32(cmdInsertCust.ExecuteScalar());
                    }

                    // 2. Tính tổng tiền
                    long total = 0;
                    foreach (var it in items) total += it.LineTotal;

                    // 3. Insert Invoices (dùng AccountID thay StaffName)
                    var cmdInv = new SqlCommand(@"
                        INSERT INTO Invoices (CustomerID, AccountID, InvoiceDate, TotalAmount, PaymentMethod, Status)
                        VALUES (@CustID, @AccID, GETDATE(), @Total, @Method, N'Đã hoàn thành');
                        SELECT SCOPE_IDENTITY();", conn, tran);
                    cmdInv.Parameters.AddWithValue("@CustID", customerId);
                    cmdInv.Parameters.AddWithValue("@AccID",  accountId);
                    cmdInv.Parameters.AddWithValue("@Total",  total);
                    cmdInv.Parameters.AddWithValue("@Method", paymentMethod ?? "Tiền mặt");
                    int invoiceId = Convert.ToInt32(cmdInv.ExecuteScalar());

                    // 4. Insert InvoiceDetails + đánh dấu IMEI đã bán
                    foreach (var item in items)
                    {
                        var cmdDet = new SqlCommand(@"
                            INSERT INTO InvoiceDetails (InvoiceID, VariantID, IMEICode, UnitPrice, Quantity)
                            VALUES (@InvID, @VarID, @IMEI, @Price, @Qty)", conn, tran);
                        cmdDet.Parameters.AddWithValue("@InvID", invoiceId);
                        cmdDet.Parameters.AddWithValue("@VarID", item.VariantID);
                        cmdDet.Parameters.AddWithValue("@IMEI",  (object)item.IMEICode ?? DBNull.Value);
                        cmdDet.Parameters.AddWithValue("@Price", item.UnitPrice);
                        cmdDet.Parameters.AddWithValue("@Qty",   item.Qty);
                        cmdDet.ExecuteNonQuery();

                        // Đánh dấu IMEI đã bán + trừ tồn kho
                        if (!string.IsNullOrEmpty(item.IMEICode))
                        {
                            var cmdImei = new SqlCommand(
                                "UPDATE IMEI SET IsSold = 1 WHERE IMEICode = @IMEI", conn, tran);
                            cmdImei.Parameters.AddWithValue("@IMEI", item.IMEICode);
                            cmdImei.ExecuteNonQuery();
                        }

                        // Trừ tồn kho trong ProductVariants
                        if (item.VariantID > 0)
                        {
                            var cmdStock = new SqlCommand(
                                "UPDATE ProductVariants SET Stock = CASE WHEN Stock >= @Qty THEN Stock - @Qty ELSE 0 END WHERE VariantID = @VID",
                                conn, tran);
                            cmdStock.Parameters.AddWithValue("@Qty", item.Qty);
                            cmdStock.Parameters.AddWithValue("@VID", item.VariantID);
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("SaveInvoice Error: " + ex.Message);
                return false;
            }
        }
        // ═══════════════════════════════════════════════════════════════
        //  ADMIN DASHBOARD METHODS
        // ═══════════════════════════════════════════════════════════════

        public static (long Today, long Month, long Year) GetTotalRevenue()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN CAST(InvoiceDate AS DATE) = CAST(GETDATE() AS DATE) THEN TotalAmount ELSE 0 END), 0),
                        ISNULL(SUM(CASE WHEN MONTH(InvoiceDate) = MONTH(GETDATE()) AND YEAR(InvoiceDate) = YEAR(GETDATE()) THEN TotalAmount ELSE 0 END), 0),
                        ISNULL(SUM(CASE WHEN YEAR(InvoiceDate) = YEAR(GETDATE()) THEN TotalAmount ELSE 0 END), 0)
                    FROM Invoices 
                    WHERE Status = N'Đã hoàn thành'", conn);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (Convert.ToInt64(r.GetValue(0)), Convert.ToInt64(r.GetValue(1)), Convert.ToInt64(r.GetValue(2)));
            }
            catch { }
            return (0, 0, 0);
        }

        public static (int Today, int Month, int Year) GetNewOrdersCount()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN CAST(InvoiceDate AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END), 0),
                        ISNULL(SUM(CASE WHEN MONTH(InvoiceDate) = MONTH(GETDATE()) AND YEAR(InvoiceDate) = YEAR(GETDATE()) THEN 1 ELSE 0 END), 0),
                        ISNULL(SUM(CASE WHEN YEAR(InvoiceDate) = YEAR(GETDATE()) THEN 1 ELSE 0 END), 0)
                    FROM Invoices", conn);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (Convert.ToInt32(r.GetValue(0)), Convert.ToInt32(r.GetValue(1)), Convert.ToInt32(r.GetValue(2)));
            }
            catch { }
            return (0, 0, 0);
        }

        public static int GetTotalCustomersCount()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Customers", conn);
                return (int)cmd.ExecuteScalar();
            }
            catch { return 0; }
        }

        public static List<(string Name, int Stock)> GetLowStockProducts()
        {
            var list = new List<(string, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT TOP 10 p.ProductName + ' ' + ISNULL(v.Capacity, ''), v.Stock 
                    FROM ProductVariants v 
                    JOIN Products p ON v.ProductID = p.ProductID 
                    WHERE v.Stock < 5
                    ORDER BY v.Stock ASC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetString(0), r.GetInt32(1)));
            }
            catch { }
            return list;
        }

        public static List<(DateTime Date, long Amount)> GetRevenueLast7Days()
        {
            var list = new List<(DateTime, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT CAST(InvoiceDate AS DATE) as d, SUM(TotalAmount) 
                    FROM Invoices 
                    WHERE InvoiceDate >= CAST(GETDATE() - 7 AS DATE) AND Status = N'Đã hoàn thành'
                    GROUP BY CAST(InvoiceDate AS DATE)
                    ORDER BY d ASC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetDateTime(0), Convert.ToInt64(r.GetValue(1))));
            }
            catch { }
            return list;
        }

        public static List<(string Name, int SoldCount)> GetTopSellingProducts(int top = 5)
        {
            var list = new List<(string, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand($@"
                    SELECT TOP {top} p.ProductName, SUM(d.Quantity) as TotalSold
                    FROM InvoiceDetails d
                    JOIN ProductVariants v ON d.VariantID = v.VariantID
                    JOIN Products p ON v.ProductID = p.ProductID
                    JOIN Invoices i ON d.InvoiceID = i.InvoiceID
                    WHERE i.Status = N'Đã hoàn thành' AND MONTH(i.InvoiceDate) = MONTH(GETDATE()) AND YEAR(i.InvoiceDate) = YEAR(GETDATE())
                    GROUP BY p.ProductName
                    ORDER BY TotalSold DESC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetString(0), r.GetInt32(1)));
            }
            catch { }
            return list;
        }
        public static (long TotalRevenue, int TotalOrders) GetFilteredStats(DateTime start, DateTime end)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT 
                        ISNULL(SUM(TotalAmount), 0),
                        COUNT(InvoiceID)
                    FROM Invoices 
                    WHERE Status = N'Đã hoàn thành' AND InvoiceDate >= @Start AND InvoiceDate <= @End", conn);
                cmd.Parameters.AddWithValue("@Start", start);
                cmd.Parameters.AddWithValue("@End", end);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (Convert.ToInt64(r.GetValue(0)), r.GetInt32(1));
            }
            catch { }
            return (0, 0);
        }

        public static List<(DateTime Date, long Amount)> GetFilteredRevenueChart(DateTime start, DateTime end)
        {
            var list = new List<(DateTime, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT CAST(InvoiceDate AS DATE) as d, SUM(TotalAmount) 
                    FROM Invoices 
                    WHERE Status = N'Đã hoàn thành' AND InvoiceDate >= @Start AND InvoiceDate <= @End
                    GROUP BY CAST(InvoiceDate AS DATE)
                    ORDER BY d ASC", conn);
                cmd.Parameters.AddWithValue("@Start", start);
                cmd.Parameters.AddWithValue("@End", end);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetDateTime(0), Convert.ToInt64(r.GetValue(1))));
            }
            catch { }
            return list;
        }

        public static List<(string Name, int SoldCount)> GetFilteredTopSellingProducts(DateTime start, DateTime end, int top = 5)
        {
            var list = new List<(string, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand($@"
                    SELECT TOP {top} p.ProductName, SUM(d.Quantity) as TotalSold
                    FROM InvoiceDetails d
                    JOIN ProductVariants v ON d.VariantID = v.VariantID
                    JOIN Products p ON v.ProductID = p.ProductID
                    JOIN Invoices i ON d.InvoiceID = i.InvoiceID
                    WHERE i.Status = N'Đã hoàn thành' AND i.InvoiceDate >= @Start AND i.InvoiceDate <= @End
                    GROUP BY p.ProductName
                    ORDER BY TotalSold DESC", conn);
                cmd.Parameters.AddWithValue("@Start", start);
                cmd.Parameters.AddWithValue("@End", end);
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add((r.GetString(0), r.GetInt32(1)));
            }
            catch { }
            return list;
        }

        // ═══════════════════════════════════════════════════════════════
        //  ADMIN PRODUCT MANAGEMENT METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Lấy tất cả sản phẩm (kể cả IsActive=0) cho trang Admin quản lý</summary>
        public static List<(int ID, string Name, string Brand, long MinPrice, int TotalStock, string Status, int VariantCount, string Thumbnail)>
            AdminGetAllProducts()
        {
            var list = new List<(int, string, string, long, int, string, int, string)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT
                        p.ProductID,
                        p.ProductName,
                        ISNULL(b.BrandName, ''),
                        ISNULL(MIN(v.Price), 0)        AS MinPrice,
                        ISNULL(SUM(v.Stock), 0)        AS TotalStock,
                        CASE p.IsActive
                            WHEN 1 THEN N'Đang bán'
                            WHEN 0 THEN N'Ngừng kinh doanh'
                            ELSE        N'Ẩn'
                        END                            AS Status,
                        COUNT(v.VariantID)             AS VariantCount,
                        ISNULL(p.Thumbnail, '')
                    FROM Products p
                    LEFT JOIN Brands b        ON p.BrandID = b.BrandID
                    LEFT JOIN ProductVariants v ON p.ProductID = v.ProductID
                    GROUP BY p.ProductID, p.ProductName, b.BrandName, p.IsActive, p.Thumbnail
                    ORDER BY b.BrandName, p.ProductName", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((
                        r.GetInt32(0),
                        r.GetString(1),
                        r.GetString(2),
                        Convert.ToInt64(r.GetValue(3)),
                        Convert.ToInt32(r.GetValue(4)),
                        r.GetString(5),
                        r.GetInt32(6),
                        r.GetString(7)
                    ));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetAllProducts: " + ex.Message); }
            return list;
        }

        /// <summary>Lấy chi tiết sản phẩm để fill form Edit</summary>
        public static (string Name, string Brand, string Thumbnail, string Status)
            AdminGetProductDetail(int productId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT p.ProductName, ISNULL(b.BrandName,''), ISNULL(p.Thumbnail,''),
                           CASE p.IsActive WHEN 1 THEN N'Đang bán' ELSE N'Ngừng kinh doanh' END
                    FROM Products p LEFT JOIN Brands b ON p.BrandID=b.BrandID
                    WHERE p.ProductID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", productId);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetProductDetail: " + ex.Message); }
            return ("", "", "", "");
        }

        /// <summary>Lấy thông số kỹ thuật của sản phẩm theo ProductID để fill form Edit</summary>
        public static (string Screen, string Chip, string RearCam, string FrontCam, string Battery, string OS)
            AdminGetProductSpecs(int productId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT ISNULL(Screen,''), ISNULL(Chip,''), ISNULL(RearCamera,''),
                           ISNULL(FrontCamera,''), ISNULL(Battery,''), ISNULL(OS,'')
                    FROM ProductSpecs WHERE ProductID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", productId);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetProductSpecs: " + ex.Message); }
            return ("", "", "", "", "", "");
        }

        /// <summary>Thêm hoặc cập nhật sản phẩm + thông số kỹ thuật</summary>
        public static bool AdminSaveProduct(
            int productId, string name, string brandName, string thumbnail,
            string screen, string chip, string rearCam, string frontCam, string battery, string os)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var tran = conn.BeginTransaction();

                int brandId = 0;
                var cmdBrand = new SqlCommand("SELECT BrandID FROM Brands WHERE BrandName=@B", conn, tran);
                cmdBrand.Parameters.AddWithValue("@B", brandName);
                var bRes = cmdBrand.ExecuteScalar();
                if (bRes != null) brandId = (int)bRes;

                int pid = productId;
                if (productId <= 0)
                {
                    // INSERT
                    var cmdIns = new SqlCommand(@"
                        INSERT INTO Products (ProductName, BrandID, Thumbnail, IsActive)
                        VALUES (@N, @BID, @T, 1);
                        SELECT SCOPE_IDENTITY();", conn, tran);
                    cmdIns.Parameters.AddWithValue("@N",   name);
                    cmdIns.Parameters.AddWithValue("@BID", brandId);
                    cmdIns.Parameters.AddWithValue("@T",   thumbnail);
                    pid = Convert.ToInt32(cmdIns.ExecuteScalar());
                }
                else
                {
                    // UPDATE
                    var cmdUpd = new SqlCommand(@"
                        UPDATE Products SET ProductName=@N, BrandID=@BID, Thumbnail=@T WHERE ProductID=@ID", conn, tran);
                    cmdUpd.Parameters.AddWithValue("@N",   name);
                    cmdUpd.Parameters.AddWithValue("@BID", brandId);
                    cmdUpd.Parameters.AddWithValue("@T",   thumbnail);
                    cmdUpd.Parameters.AddWithValue("@ID",  productId);
                    cmdUpd.ExecuteNonQuery();
                }

                // Upsert Specs
                var cmdSpecCheck = new SqlCommand("SELECT COUNT(*) FROM ProductSpecs WHERE ProductID=@ID", conn, tran);
                cmdSpecCheck.Parameters.AddWithValue("@ID", pid);
                int specExists = (int)cmdSpecCheck.ExecuteScalar();

                if (specExists > 0)
                {
                    var cmdSpecUpd = new SqlCommand(@"
                        UPDATE ProductSpecs SET Screen=@S, Chip=@C, RearCamera=@RC,
                        FrontCamera=@FC, Battery=@B, OS=@O WHERE ProductID=@ID", conn, tran);
                    cmdSpecUpd.Parameters.AddWithValue("@S",  screen);  cmdSpecUpd.Parameters.AddWithValue("@C",  chip);
                    cmdSpecUpd.Parameters.AddWithValue("@RC", rearCam); cmdSpecUpd.Parameters.AddWithValue("@FC", frontCam);
                    cmdSpecUpd.Parameters.AddWithValue("@B",  battery); cmdSpecUpd.Parameters.AddWithValue("@O",  os);
                    cmdSpecUpd.Parameters.AddWithValue("@ID", pid);
                    cmdSpecUpd.ExecuteNonQuery();
                }
                else
                {
                    var cmdSpecIns = new SqlCommand(@"
                        INSERT INTO ProductSpecs (ProductID, Screen, Chip, RearCamera, FrontCamera, Battery, OS)
                        VALUES (@ID, @S, @C, @RC, @FC, @B, @O)", conn, tran);
                    cmdSpecIns.Parameters.AddWithValue("@ID", pid);     cmdSpecIns.Parameters.AddWithValue("@S",  screen);
                    cmdSpecIns.Parameters.AddWithValue("@C",  chip);    cmdSpecIns.Parameters.AddWithValue("@RC", rearCam);
                    cmdSpecIns.Parameters.AddWithValue("@FC", frontCam); cmdSpecIns.Parameters.AddWithValue("@B", battery);
                    cmdSpecIns.Parameters.AddWithValue("@O",  os);
                    cmdSpecIns.ExecuteNonQuery();
                }

                tran.Commit();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminSaveProduct: " + ex.Message); return false; }
        }

        /// <summary>Bật/tắt trạng thái sản phẩm (ẩn khỏi giao diện nhân viên khi IsActive=0)</summary>
        public static bool AdminUpdateProductStatus(int productId, string status)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                int isActive = status == "Đang bán" ? 1 : 0;
                var cmd = new SqlCommand("UPDATE Products SET IsActive=@A WHERE ProductID=@ID", conn);
                cmd.Parameters.AddWithValue("@A",  isActive);
                cmd.Parameters.AddWithValue("@ID", productId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminUpdateProductStatus: " + ex.Message); return false; }
        }

        /// <summary>Lấy danh sách biến thể của sản phẩm theo ProductID</summary>
        public static List<(int VariantID, string Capacity, string RAM, string ColorName, long Price, int Stock)>
            AdminGetVariantsByProduct(int productId)
        {
            var list = new List<(int, string, string, string, long, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT VariantID, ISNULL(Capacity,''), ISNULL(RAM,''), ISNULL(ColorName,''),
                           ISNULL(Price,0), ISNULL(Stock,0)
                    FROM ProductVariants
                    WHERE ProductID=@ID
                    ORDER BY Price ASC", conn);
                cmd.Parameters.AddWithValue("@ID", productId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
                              Convert.ToInt64(r.GetValue(4)), r.GetInt32(5)));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetVariantsByProduct: " + ex.Message); }
            return list;
        }

        /// <summary>Thêm hoặc cập nhật biến thể sản phẩm</summary>
        public static bool AdminSaveVariant(int variantId, int productId,
            string capacity, string ram, string colorName, long price)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                if (variantId <= 0)
                {
                    var cmd = new SqlCommand(@"
                        INSERT INTO ProductVariants (ProductID, Capacity, RAM, ColorName, Price, Stock)
                        VALUES (@PID, @Cap, @Ram, @Col, @Price, 0)", conn);
                    cmd.Parameters.AddWithValue("@PID",   productId);
                    cmd.Parameters.AddWithValue("@Cap",   capacity);
                    cmd.Parameters.AddWithValue("@Ram",   ram);
                    cmd.Parameters.AddWithValue("@Col",   colorName);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new SqlCommand(@"
                        UPDATE ProductVariants
                        SET Capacity=@Cap, RAM=@Ram, ColorName=@Col, Price=@Price
                        WHERE VariantID=@VID", conn);
                    cmd.Parameters.AddWithValue("@Cap",   capacity);
                    cmd.Parameters.AddWithValue("@Ram",   ram);
                    cmd.Parameters.AddWithValue("@Col",   colorName);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@VID",   variantId);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminSaveVariant: " + ex.Message); return false; }
        }

        /// <summary>Xóa biến thể (chỉ khi không có IMEI hoặc hóa đơn liên quan)</summary>
        public static bool AdminDeleteVariant(int variantId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                // Soft delete – đặt Stock=0, không xóa để giữ lịch sử hóa đơn
                var cmd = new SqlCommand("UPDATE ProductVariants SET Stock=0 WHERE VariantID=@VID", conn);
                cmd.Parameters.AddWithValue("@VID", variantId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminDeleteVariant: " + ex.Message); return false; }
        }

        /// <summary>Nhập hàng loạt IMEI cho một biến thể, bỏ qua IMEI đã tồn tại</summary>
        public static (int Imported, int Duplicates) AdminImportIMEIs(int variantId, List<string> imeiCodes)
        {
            int imported = 0, duplicates = 0;
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                foreach (var imei in imeiCodes)
                {
                    try
                    {
                        // Check duplicate
                        var chk = new SqlCommand("SELECT COUNT(*) FROM IMEI WHERE IMEICode=@I", conn);
                        chk.Parameters.AddWithValue("@I", imei);
                        int exists = (int)chk.ExecuteScalar();
                        if (exists > 0) { duplicates++; continue; }

                        // Insert
                        var ins = new SqlCommand(@"
                            INSERT INTO IMEI (VariantID, IMEICode, IsSold, DateImported)
                            VALUES (@VID, @I, 0, GETDATE())", conn);
                        ins.Parameters.AddWithValue("@VID", variantId);
                        ins.Parameters.AddWithValue("@I",   imei);
                        ins.ExecuteNonQuery();

                        imported++;
                    }
                    catch { duplicates++; }
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminImportIMEIs: " + ex.Message); }
            return (imported, duplicates);
        }

        // ═══════════════════════════════════════════════════════════════
        //  ADMIN WAREHOUSE METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Đồng bộ lại Stock trong ProductVariants khớp với số lượng IMEI chưa bán thực tế</summary>
        public static void AdminSyncInventory()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    UPDATE ProductVariants
                    SET Stock = (SELECT COUNT(*) FROM IMEI WHERE IMEI.VariantID = ProductVariants.VariantID AND IMEI.IsSold = 0)", conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminSyncInventory: " + ex.Message); }
        }
        public static List<(int VariantID, string ProductName, string Brand, string RAM, string Capacity, string ColorName, long AvgCost, int Stock, int IMEICount)>
            AdminGetInventoryOverview()
        {
            var list = new List<(int, string, string, string, string, string, long, int, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT
                        v.VariantID,
                        p.ProductName,
                        ISNULL(b.BrandName, ''),
                        ISNULL(v.RAM, ''),
                        ISNULL(v.Capacity, ''),
                        ISNULL(v.ColorName, ''),
                        ISNULL(
                            (SELECT AVG(id.ImportPrice)
                             FROM ImportDetails id WHERE id.VariantID = v.VariantID), 0) AS AvgCost,
                        ISNULL(v.Stock, 0),
                        (SELECT COUNT(*) FROM IMEI i WHERE i.VariantID = v.VariantID AND i.IsSold = 0) AS IMEICount
                    FROM ProductVariants v
                    JOIN Products p  ON v.ProductID = p.ProductID
                    LEFT JOIN Brands b ON p.BrandID  = b.BrandID
                    WHERE p.IsActive = 1
                    ORDER BY b.BrandName, p.ProductName, v.Price", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((
                        r.GetInt32(0), r.GetString(1), r.GetString(2),
                        r.GetString(3), r.GetString(4), r.GetString(5),
                        Convert.ToInt64(r.GetValue(6)),
                        r.GetInt32(7), r.GetInt32(8)
                    ));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetInventoryOverview: " + ex.Message); }
            return list;
        }

        /// <summary>Danh sách phiếu nhập kho</summary>
        public static List<(int ImportID, string Date, string Supplier, string StaffName, long TotalAmount, string Notes, int ItemCount)>
            AdminGetImports()
        {
            var list = new List<(int, string, string, string, long, string, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT
                        i.ImportID,
                        FORMAT(i.ImportDate, 'dd/MM/yyyy'),
                        ISNULL(s.SupplierName, 'Không rõ'),
                        ISNULL(a.FullName, 'Admin'),
                        ISNULL(i.TotalAmount, 0),
                        ISNULL(i.Notes, ''),
                        (SELECT COUNT(*) FROM ImportDetails id WHERE id.ImportID = i.ImportID)
                    FROM Imports i
                    LEFT JOIN Suppliers s ON i.SupplierID = s.SupplierID
                    LEFT JOIN Accounts  a ON i.AccountID  = a.AccountID
                    ORDER BY i.ImportDate DESC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((
                        r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
                        Convert.ToInt64(r.GetValue(4)), r.GetString(5), r.GetInt32(6)
                    ));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetImports: " + ex.Message); }
            return list;
        }

        /// <summary>Chi tiết một phiếu nhập kho</summary>
        public static List<(string ProductName, string RAM, string Capacity, int Quantity, long ImportPrice)>
            AdminGetImportDetails(int importId)
        {
            var list = new List<(string, string, string, int, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT
                        p.ProductName,
                        ISNULL(v.RAM, ''),
                        ISNULL(v.Capacity, ''),
                        id.Quantity,
                        ISNULL(id.ImportPrice, 0)
                    FROM ImportDetails id
                    JOIN ProductVariants v ON id.VariantID = v.VariantID
                    JOIN Products p       ON v.ProductID  = p.ProductID
                    WHERE id.ImportID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", importId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt32(3), Convert.ToInt64(r.GetValue(4))));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetImportDetails: " + ex.Message); }
            return list;
        }

        /// <summary>Tạo phiếu nhập kho mới (transaction: Imports + ImportDetails + Stock update)</summary>
        public static bool AdminSaveImport(int supplierId, int accountId, string notes,
            List<(int VariantID, int Qty, long Cost)> lines)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var tran = conn.BeginTransaction();

                long total = 0;
                foreach (var l in lines) total += l.Qty * l.Cost;

                // Insert header
                var cmdIns = new SqlCommand(@"
                    INSERT INTO Imports (SupplierID, AccountID, ImportDate, TotalAmount, Notes)
                    VALUES (@SID, @AID, GETDATE(), @Total, @Notes);
                    SELECT SCOPE_IDENTITY();", conn, tran);
                cmdIns.Parameters.AddWithValue("@SID",   supplierId);
                cmdIns.Parameters.AddWithValue("@AID",   accountId);
                cmdIns.Parameters.AddWithValue("@Total", total);
                cmdIns.Parameters.AddWithValue("@Notes", notes);
                int importId = Convert.ToInt32(cmdIns.ExecuteScalar());

                foreach (var line in lines)
                {
                    // Insert detail
                    var cmdDet = new SqlCommand(@"
                        INSERT INTO ImportDetails (ImportID, VariantID, Quantity, ImportPrice)
                        VALUES (@IID, @VID, @Qty, @Cost)", conn, tran);
                    cmdDet.Parameters.AddWithValue("@IID",  importId);
                    cmdDet.Parameters.AddWithValue("@VID",  line.VariantID);
                    cmdDet.Parameters.AddWithValue("@Qty",  line.Qty);
                    cmdDet.Parameters.AddWithValue("@Cost", line.Cost);
                    cmdDet.ExecuteNonQuery();

                    // Update stock (liên kết với trang nhân viên)
                    var cmdStock = new SqlCommand(
                        "UPDATE ProductVariants SET Stock = Stock + @Qty WHERE VariantID = @VID", conn, tran);
                    cmdStock.Parameters.AddWithValue("@Qty", line.Qty);
                    cmdStock.Parameters.AddWithValue("@VID", line.VariantID);
                    cmdStock.ExecuteNonQuery();
                }

                tran.Commit();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminSaveImport: " + ex.Message); return false; }
        }

        /// <summary>Danh sách nhà cung cấp</summary>
        public static List<(int ID, string Name, string Phone, string Email, string Address, bool IsActive)>
            AdminGetSuppliers()
        {
            var list = new List<(int, string, string, string, string, bool)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT SupplierID, ISNULL(SupplierName,''), ISNULL(PhoneNumber,''),
                           ISNULL(Email,''), ISNULL(Address,''), ISNULL(IsActive,1)
                    FROM Suppliers ORDER BY SupplierName", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2),
                              r.GetString(3), r.GetString(4), Convert.ToBoolean(r.GetValue(5))));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetSuppliers: " + ex.Message); }
            return list;
        }

        /// <summary>Chi tiết 1 nhà cung cấp để fill form Edit</summary>
        public static (string Name, string Phone, string Email, string Address, bool IsActive)
            AdminGetSupplierDetail(int supplierId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT ISNULL(SupplierName,''), ISNULL(PhoneNumber,''),
                           ISNULL(Email,''), ISNULL(Address,''), ISNULL(IsActive,1)
                    FROM Suppliers WHERE SupplierID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", supplierId);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), Convert.ToBoolean(r.GetValue(4)));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetSupplierDetail: " + ex.Message); }
            return ("", "", "", "", true);
        }

        /// <summary>Thêm mới hoặc cập nhật nhà cung cấp</summary>
        public static bool AdminSaveSupplier(int supplierId, string name, string phone, string email, string address)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                if (supplierId <= 0)
                {
                    var cmd = new SqlCommand(@"
                        INSERT INTO Suppliers (SupplierName, PhoneNumber, Email, Address, IsActive)
                        VALUES (@N, @P, @E, @A, 1)", conn);
                    cmd.Parameters.AddWithValue("@N", name); cmd.Parameters.AddWithValue("@P", phone);
                    cmd.Parameters.AddWithValue("@E", email); cmd.Parameters.AddWithValue("@A", address);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new SqlCommand(@"
                        UPDATE Suppliers SET SupplierName=@N, PhoneNumber=@P, Email=@E, Address=@A
                        WHERE SupplierID=@ID", conn);
                    cmd.Parameters.AddWithValue("@N", name); cmd.Parameters.AddWithValue("@P", phone);
                    cmd.Parameters.AddWithValue("@E", email); cmd.Parameters.AddWithValue("@A", address);
                    cmd.Parameters.AddWithValue("@ID", supplierId);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminSaveSupplier: " + ex.Message); return false; }
        }

        /// <summary>Kiểm kê: điều chỉnh tồn kho thực tế (liên kết với trang nhân viên)</summary>
        public static bool AdminAdjustStock(int variantId, int newStock)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE ProductVariants SET Stock=@S WHERE VariantID=@VID", conn);
                cmd.Parameters.AddWithValue("@S",   newStock);
                cmd.Parameters.AddWithValue("@VID", variantId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminAdjustStock: " + ex.Message); return false; }
        }

        /// <summary>Lưu thông số kỹ thuật riêng (Specs tab) – không ảnh hưởng thông tin SP</summary>
        public static bool AdminSaveSpecs(int productId,
            string screen, string chip, string rearCam, string frontCam, string battery, string os)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var chk = new SqlCommand("SELECT COUNT(*) FROM ProductSpecs WHERE ProductID=@ID", conn);
                chk.Parameters.AddWithValue("@ID", productId);
                int exists = (int)chk.ExecuteScalar();

                if (exists > 0)
                {
                    var cmd = new SqlCommand(@"
                        UPDATE ProductSpecs SET Screen=@S, Chip=@C, RearCamera=@RC,
                        FrontCamera=@FC, Battery=@B, OS=@O WHERE ProductID=@ID", conn);
                    cmd.Parameters.AddWithValue("@S",  screen);  cmd.Parameters.AddWithValue("@C",  chip);
                    cmd.Parameters.AddWithValue("@RC", rearCam); cmd.Parameters.AddWithValue("@FC", frontCam);
                    cmd.Parameters.AddWithValue("@B",  battery); cmd.Parameters.AddWithValue("@O",  os);
                    cmd.Parameters.AddWithValue("@ID", productId);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    var cmd = new SqlCommand(@"
                        INSERT INTO ProductSpecs (ProductID, Screen, Chip, RearCamera, FrontCamera, Battery, OS)
                        VALUES (@ID, @S, @C, @RC, @FC, @B, @O)", conn);
                    cmd.Parameters.AddWithValue("@ID", productId); cmd.Parameters.AddWithValue("@S",  screen);
                    cmd.Parameters.AddWithValue("@C",  chip);     cmd.Parameters.AddWithValue("@RC", rearCam);
                    cmd.Parameters.AddWithValue("@FC", frontCam); cmd.Parameters.AddWithValue("@B",  battery);
                    cmd.Parameters.AddWithValue("@O",  os);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminSaveSpecs: " + ex.Message); return false; }
        }

        /// <summary>Đánh dấu IMEI lỗi: IsSold=1 + giảm Stock 1 (NV không thấy IMEI này nữa)</summary>
        public static bool AdminMarkIMEIDefective(int variantId, string imeiCode)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var tran = conn.BeginTransaction();

                // Đánh dấu IMEI là đã bán/lỗi
                var cmd1 = new SqlCommand("UPDATE IMEI SET IsSold=1 WHERE VariantID=@VID AND IMEICode=@Code AND IsSold=0", conn, tran);
                cmd1.Parameters.AddWithValue("@VID", variantId);
                cmd1.Parameters.AddWithValue("@Code", imeiCode);
                int affected = cmd1.ExecuteNonQuery();

                // Giảm stock nếu thực sự đánh dấu được
                if (affected > 0)
                {
                    var cmd2 = new SqlCommand("UPDATE ProductVariants SET Stock = CASE WHEN Stock > 0 THEN Stock - 1 ELSE 0 END WHERE VariantID=@VID", conn, tran);
                    cmd2.Parameters.AddWithValue("@VID", variantId);
                    cmd2.ExecuteNonQuery();
                }

                tran.Commit();
                return affected > 0;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminMarkIMEIDefective: " + ex.Message); return false; }
        }

        // ═══════════════════════════════════════════════════════════════
        //  ADMIN HR MANAGEMENT METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Lấy tất cả tài khoản kèm số hóa đơn</summary>
        public static List<(int AccountID, string Username, string FullName, string Role, bool IsActive, string Email, int InvoiceCount)>
            AdminGetAllAccounts()
        {
            var list = new List<(int, string, string, string, bool, string, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT a.AccountID, a.Username, ISNULL(a.FullName,''),
                           ISNULL(a.Role,'Staff'), a.IsActive, ISNULL(a.Email,''),
                           (SELECT COUNT(*) FROM Invoices i WHERE i.AccountID = a.AccountID)
                    FROM Accounts a
                    ORDER BY a.Role DESC, a.FullName", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2),
                              r.GetString(3), r.GetBoolean(4), r.GetString(5), r.GetInt32(6)));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetAllAccounts: " + ex.Message); }
            return list;
        }

        /// <summary>Chi tiết tài khoản để fill form Edit</summary>
        public static (string Username, string FullName, string Role, string Email)
            AdminGetAccountDetail(int accountId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("SELECT Username, ISNULL(FullName,''), ISNULL(Role,'Staff'), ISNULL(Email,'') FROM Accounts WHERE AccountID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", accountId);
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetAccountDetail: " + ex.Message); }
            return ("", "", "Staff", "");
        }

        /// <summary>Tạo tài khoản mới</summary>
        public static bool AdminCreateAccount(string username, string password, string fullName, string role, string email)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                // Check username trùng
                var chk = new SqlCommand("SELECT COUNT(*) FROM Accounts WHERE Username=@U", conn);
                chk.Parameters.AddWithValue("@U", username);
                if ((int)chk.ExecuteScalar() > 0) return false;

                var cmd = new SqlCommand(@"
                    INSERT INTO Accounts (Username, Password, FullName, Role, IsActive, Email)
                    VALUES (@U, @P, @F, @R, 1, @E)", conn);
                cmd.Parameters.AddWithValue("@U", username);
                cmd.Parameters.AddWithValue("@P", HashPassword(password));
                cmd.Parameters.AddWithValue("@F", fullName);
                cmd.Parameters.AddWithValue("@R", role);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminCreateAccount: " + ex.Message); return false; }
        }

        /// <summary>Cập nhật thông tin tài khoản (không đổi username/password)</summary>
        public static bool AdminUpdateAccount(int accountId, string fullName, string role, string email)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Accounts SET FullName=@F, Role=@R, Email=@E WHERE AccountID=@ID", conn);
                cmd.Parameters.AddWithValue("@F", fullName);
                cmd.Parameters.AddWithValue("@R", role);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.Parameters.AddWithValue("@ID", accountId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminUpdateAccount: " + ex.Message); return false; }
        }

        /// <summary>Khóa/Mở khóa tài khoản (toggle IsActive)</summary>
        public static bool AdminToggleAccountStatus(int accountId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Accounts SET IsActive = CASE WHEN IsActive=1 THEN 0 ELSE 1 END WHERE AccountID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", accountId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminToggleAccountStatus: " + ex.Message); return false; }
        }

        /// <summary>Reset mật khẩu về giá trị mới</summary>
        public static bool AdminResetPassword(int accountId, string newPassword)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Accounts SET Password=@P WHERE AccountID=@ID", conn);
                cmd.Parameters.AddWithValue("@P", HashPassword(newPassword));
                cmd.Parameters.AddWithValue("@ID", accountId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminResetPassword: " + ex.Message); return false; }
        }

        /// <summary>Thay đổi Role (Staff ↔ Admin)</summary>
        public static bool AdminUpdateRole(int accountId, string newRole)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Accounts SET Role=@R WHERE AccountID=@ID", conn);
                cmd.Parameters.AddWithValue("@R", newRole);
                cmd.Parameters.AddWithValue("@ID", accountId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminUpdateRole: " + ex.Message); return false; }
        }

        /// <summary>Thống kê hóa đơn theo nhân viên (Tab KPI)</summary>
        public static List<(int AccountID, string Username, string FullName, string Role, int InvoiceCount, long TotalRevenue)>
            AdminGetStaffStats()
        {
            var list = new List<(int, string, string, string, int, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT a.AccountID, a.Username, ISNULL(a.FullName,''),
                           ISNULL(a.Role,'Staff'),
                           COUNT(i.InvoiceID),
                           ISNULL(SUM(i.TotalAmount),0)
                    FROM Accounts a
                    LEFT JOIN Invoices i ON a.AccountID = i.AccountID
                    GROUP BY a.AccountID, a.Username, a.FullName, a.Role
                    ORDER BY COUNT(i.InvoiceID) DESC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2),
                              r.GetString(3), r.GetInt32(4), Convert.ToInt64(r.GetValue(5))));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetStaffStats: " + ex.Message); }
            return list;
        }

        /// <summary>Lịch sử hóa đơn của 1 nhân viên cụ thể</summary>
        public static List<(int InvoiceID, string Date, string Customer, int ItemCount, long Amount)>
            AdminGetStaffInvoices(int accountId)
        {
            var list = new List<(int, string, string, int, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT i.InvoiceID,
                           FORMAT(i.InvoiceDate,'dd/MM/yyyy HH:mm'),
                           ISNULL(c.CustomerName, N'Khách lẻ'),
                           (SELECT COUNT(*) FROM InvoiceDetails d WHERE d.InvoiceID=i.InvoiceID),
                           ISNULL(i.TotalAmount,0)
                    FROM Invoices i
                    LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
                    WHERE i.AccountID = @AID
                    ORDER BY i.InvoiceDate DESC", conn);
                cmd.Parameters.AddWithValue("@AID", accountId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), Convert.ToInt64(r.GetValue(4))));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetStaffInvoices: " + ex.Message); }
            return list;
        }

        // ════════════════════════════════════════════════════════════════════════
        //  ADMIN CUSTOMER METHODS
        // ════════════════════════════════════════════════════════════════════════
        public static List<(int ID, string Name, string Phone, string Address, int InvoiceCount, long TotalSpent, string Rank)> AdminGetCustomers()
        {
            var list = new List<(int, string, string, string, int, long, string)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT 
                        c.CustomerID,
                        ISNULL(c.CustomerName,''),
                        ISNULL(c.PhoneNumber,''),
                        ISNULL(c.Address,''),
                        COUNT(i.InvoiceID),
                        ISNULL(SUM(i.TotalAmount), 0)
                    FROM Customers c
                    LEFT JOIN Invoices i ON c.CustomerID = i.CustomerID
                    GROUP BY c.CustomerID, c.CustomerName, c.PhoneNumber, c.Address
                    ORDER BY ISNULL(SUM(i.TotalAmount), 0) DESC, COUNT(i.InvoiceID) DESC, c.CustomerID DESC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int id = r.GetInt32(0);
                    string name = r.GetString(1);
                    string phone = r.GetString(2);
                    string address = r.GetString(3);
                    int cnt = r.GetInt32(4);
                    long total = Convert.ToInt64(r.GetValue(5));
                    
                    string rank = "Thành viên";
                    if (total >= 500_000_000) rank = "Hạng Vàng";
                    else if (total >= 300_000_000) rank = "Hạng Bạc";
                    else if (total >= 100_000_000) rank = "Hạng Đồng";
                    
                    list.Add((id, name, phone, address, cnt, total, rank));
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetCustomers: " + ex.Message); }
            return list;
        }

        public static bool AdminUpdateCustomer(int id, string phone, string address)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("UPDATE Customers SET PhoneNumber=@p, Address=@a WHERE CustomerID=@id", conn);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@a", address);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
        }

        public static bool AdminDeleteCustomer(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
        }

        public static List<(int InvoiceID, string Date, string Customer, int ItemCount, long Amount)> AdminGetCustomerInvoices(int customerId)
        {
            var list = new List<(int, string, string, int, long)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT i.InvoiceID,
                           FORMAT(i.InvoiceDate, 'dd/MM/yyyy HH:mm'),
                           ISNULL(c.CustomerName, N'Khách lẻ'),
                           (SELECT ISNULL(SUM(Quantity),0) FROM InvoiceDetails WHERE InvoiceID = i.InvoiceID),
                           i.TotalAmount
                    FROM Invoices i
                    LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
                    WHERE i.CustomerID = @Id
                    ORDER BY i.InvoiceDate DESC", conn);
                cmd.Parameters.AddWithValue("@Id", customerId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), Convert.ToInt64(r.GetValue(4))));
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("AdminGetCustomerInvoices: " + ex.Message); }
            return list;
        }
    }
}
