using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace WinFormsApp1
{
    internal class OrderHistoryPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel _host;

        private readonly Color C_MainBg     = Color.FromArgb(236, 248, 238);
        private readonly Color C_GreenDark  = Color.FromArgb(22, 115, 70);
        private readonly Color C_Border     = Color.FromArgb(180, 210, 190);
        private readonly Color C_TextDark   = Color.FromArgb(30, 30, 30);
        private readonly Color C_RowAlt     = Color.FromArgb(245, 252, 246);
        private readonly Color C_BtnBg      = Color.FromArgb(60, 140, 90);
        private readonly Color C_RedCancel   = Color.FromArgb(210, 60, 60);
        
        private DataGridView _dgv;
        private List<(string MaHD, string NgayGio, string KhachHang, string SoDT, long TongTien, string NhanVien, string PhuongThuc, string TrangThai)> _allInvoices;
        private TextBox _txtSearch;
        // Lưu phương thức thanh toán theo mã HD để dùng trong popup
        private readonly System.Collections.Generic.Dictionary<string, string> _paymentsByHD
            = new System.Collections.Generic.Dictionary<string, string>();

        public OrderHistoryPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.BackColor = C_MainBg;

            // Load data once
            _allInvoices = Database.GetInvoices();

            BuildTitle();
            BuildFilters();
            BuildGrid();
            BuildFooter();
        }

        private void BuildTitle()
        {
            var title = new Label
            {
                Text      = "LỊCH SỬ ĐƠN HÀNG",
                Font      = new Font("Segoe UI", 24f, FontStyle.Bold),
                ForeColor = C_TextDark,
                Location  = new Point(0, 24),
                Size      = new Size(_host.Width, 48),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            _host.Controls.Add(title);
        }

        private void BuildFilters()
        {
            int pl = 40;
            int top = 90;
            int w = _host.Width - pl * 2;

            var lblSubtitle = new Label
            {
                Text = "TÌM KIẾM ĐƠN HÀNG",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = C_TextDark,
                Location = new Point(pl, top),
                Size = new Size(300, 24),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(lblSubtitle);

            var pnlFilter = new Panel
            {
                Location = new Point(pl, top + 32),
                Size = new Size(w, 64),
                BackColor = Color.White
            };
            _host.Controls.Add(pnlFilter);

            pnlFilter.Paint += (s, e) => {
                using var p = new Pen(C_Border, 1f);
                e.Graphics.DrawRectangle(p, 0, 0, pnlFilter.Width - 1, pnlFilter.Height - 1);
            };

            // Một thanh tìm kiếm duy nhất, gọn gàng
            _txtSearch = CreateSearchBox(pnlFilter, "Tìm theo mã HD, SĐT hoặc mã IMEI...", "🔍", 20, 14, 450);
            
            // Căn lề lại icon tìm kiếm trong panel của SearchBox
            foreach (Control c in _txtSearch.Parent.Controls) {
                if (c is Label lbl && lbl.Text == "🔍") {
                    lbl.Location = new Point(_txtSearch.Parent.Width - 35, lbl.Top);
                }
            }

            // Gắn sự kiện tìm kiếm tức thời
            _txtSearch.TextChanged += (s, e) => ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_dgv == null || _allInvoices == null) return;
            
            string q = _txtSearch.Text.Trim().ToLower();
            string placeholder = "Tìm theo mã HD, SĐT hoặc mã IMEI...";
            
            // Nếu là placeholder hoặc rỗng -> Hiện tất cả
            if (string.IsNullOrEmpty(q) || q == placeholder.ToLower() || _txtSearch.ForeColor == Color.Gray)
            {
                RefreshGrid(_allInvoices);
                return;
            }

            var filtered = _allInvoices.FindAll(inv => 
                inv.MaHD.ToLower().Contains(q) || 
                inv.KhachHang.ToLower().Contains(q) || 
                inv.SoDT.ToLower().Contains(q) ||
                inv.NhanVien.ToLower().Contains(q)
            );

            RefreshGrid(filtered);
        }

        private void RefreshGrid(List<(string MaHD, string NgayGio, string KhachHang, string SoDT, long TongTien, string NhanVien, string PhuongThuc, string TrangThai)> data)
        {
            _dgv.Rows.Clear();
            foreach (var inv in data)
            {
                string tongTienFmt = inv.TongTien.ToString("N0") + "đ";
                _dgv.Rows.Add(inv.MaHD, inv.NgayGio, inv.KhachHang, tongTienFmt, inv.NhanVien, inv.TrangThai);
                _paymentsByHD[inv.MaHD] = inv.PhuongThuc;
            }
        }

        private TextBox CreateSearchBox(Panel parent, string placeholder, string icon, int x, int y, int w)
        {
            var pnl = new Panel { Name = "pnlSearch", Location = new Point(x, y), Size = new Size(w, 36), BackColor = Color.White };
            parent.Controls.Add(pnl);
            
            pnl.Paint += (s, e) => {
                using var p = new Pen(C_Border, 1.25f);
                e.Graphics.DrawRectangle(p, 0, 0, pnl.Width - 1, pnl.Height - 1);
            };

            var txt = new TextBox
            {
                Text = placeholder,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.None,
                Location = new Point(10, 8),
                Size = new Size(w - 45, 25)
            };
            pnl.Controls.Add(txt);

            txt.GotFocus += (s, e) => { 
                if (txt.Text == placeholder) { 
                    txt.Text = ""; 
                    txt.ForeColor = C_TextDark; 
                } 
            };
            txt.LostFocus += (s, e) => { 
                if (string.IsNullOrWhiteSpace(txt.Text)) { 
                    txt.Text = placeholder; 
                    txt.ForeColor = Color.Gray; 
                    RefreshGrid(_allInvoices); // Đảm bảo hiện lại hết khi bỏ trống
                } 
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 11f),
                ForeColor = C_GreenDark,
                Location = new Point(w - 32, 7),
                Size = new Size(24, 24),
                BackColor = Color.Transparent
            };
            pnl.Controls.Add(lblIcon);

            return txt;
        }

        private Panel CreateButton(Panel parent, string text, Color bg, Color fg, int x, int y, int w)
        {
            var btn = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, 34),
                BackColor = bg,
                Cursor = Cursors.Hand
            };
            btn.Region = new Region(GetRoundRect(new Rectangle(0, 0, w, 34), 6));
            parent.Controls.Add(btn);

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = fg,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                UseCompatibleTextRendering = true
            };
            btn.Controls.Add(lbl);

            return btn;
        }

        private void BuildGrid()
        {
            int pl = 40;
            int top = 200;
            int w = _host.Width - pl * 2;
            int h = (_host.Height - top - 80);

            var frame = new Panel { Location = new Point(pl, top), Size = new Size(w, h), BackColor = C_Border, Padding = new Padding(1) };
            _host.Controls.Add(frame);

            _dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(220, 230, 220),
                RowHeadersVisible = true,
                RowHeadersWidth = 30,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                EnableHeadersVisualStyles = false
            };
            
            _dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            _dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 245, 238);
            _dgv.DefaultCellStyle.SelectionForeColor = C_TextDark;
            _dgv.DefaultCellStyle.ForeColor = C_TextDark;
            
            _dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 245);
            _dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 245, 238);

            _dgv.ColumnHeadersHeight = 56;
            _dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            _dgv.ColumnHeadersDefaultCellStyle.BackColor = C_Border;
            _dgv.ColumnHeadersDefaultCellStyle.ForeColor = C_TextDark;
            _dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = C_Border;
            _dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _dgv.RowTemplate.Height = 48;
            _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHD", HeaderText = "Mã HD", MinimumWidth = 100 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayGio", HeaderText = "Ngày Giờ", MinimumWidth = 150 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "KhachHang", HeaderText = "Khách Hàng (SĐT)", MinimumWidth = 250 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongTien", HeaderText = "Tổng Tiền", MinimumWidth = 130 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "NhanVien", HeaderText = "Nhân Viên Lập", MinimumWidth = 150 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng Thái", MinimumWidth = 140 });

            // Nạp dữ liệu từ bộ nhớ đệm
            RefreshGrid(_allInvoices);

            _dgv.CellFormatting += (s, e) => {
                // Formatting cho cột Mã HD
                if (_dgv.Columns[e.ColumnIndex].Name == "MaHD")
                {
                    e.CellStyle.Font = new Font(_dgv.DefaultCellStyle.Font, FontStyle.Bold);
                    e.CellStyle.ForeColor = C_GreenDark;
                }
                
                // Formatting theo Trạng thái
                if (_dgv.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
                {
                    string status = e.Value.ToString();
                    if (status == "Đã Hoàn Thành")
                    {
                        e.CellStyle.BackColor = Color.FromArgb(210, 240, 210);
                        e.CellStyle.ForeColor = Color.FromArgb(0, 100, 0);
                    }
                    else if (status == "Đã Hủy")
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 210, 210);
                        e.CellStyle.ForeColor = Color.DarkRed;
                    }
                }

                // Luôn đảm bảo khi Select thì chữ phải nhìn rõ
                if (_dgv.Rows[e.RowIndex].Selected)
                {
                    // Nếu đang chọn hàng, ép màu nền Gray/Green nhạt cho dễ nhìn
                    e.CellStyle.SelectionBackColor = Color.FromArgb(200, 230, 210);
                    e.CellStyle.SelectionForeColor = Color.Black;
                }
            };

            _dgv.CellDoubleClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    var r = _dgv.Rows[e.RowIndex];
                    ShowDetailPopup(
                        r.Cells["MaHD"].Value?.ToString() ?? "",
                        r.Cells["NgayGio"].Value?.ToString() ?? "",
                        r.Cells["KhachHang"].Value?.ToString() ?? "",
                        r.Cells["NhanVien"].Value?.ToString() ?? "",
                        r.Cells["TongTien"].Value?.ToString() ?? "",
                        r.Cells["TrangThai"].Value?.ToString() ?? ""
                    );
                }
            };

            frame.Controls.Add(_dgv);
        }

        private void BuildFooter()
        {
            int pl = 40;
            int top = _host.Height - 60;

            var btnDetail = CreateButton(_host, "👁 Xem Chi Tiết Đơn Hàng", C_BtnBg, Color.White, pl, top, 220);

            btnDetail.Controls[0].Click += (s, e) => {
                if (_dgv.SelectedRows.Count > 0)
                {
                    var r = _dgv.SelectedRows[0];
                    string maHD = r.Cells["MaHD"].Value?.ToString() ?? "";
                    _paymentsByHD.TryGetValue(maHD, out string pttt);
                    ShowDetailPopup(
                        maHD,
                        r.Cells["NgayGio"].Value?.ToString() ?? "",
                        r.Cells["KhachHang"].Value?.ToString() ?? "",
                        r.Cells["NhanVien"].Value?.ToString() ?? "",
                        r.Cells["TongTien"].Value?.ToString() ?? "",
                        r.Cells["TrangThai"].Value?.ToString() ?? "",
                        pttt ?? "Tiền mặt"
                    );
                }
            };


        }

        private void ShowDetailPopup(string maHD, string date, string phone, string emp, string total, string status, string paymentMethod = "Tiền mặt")
        {
            var frm = new Form {
                Text = "Chi Tiết Đơn Hàng - " + maHD,
                Size = new Size(840, 680),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // Font definitions
            var fTitle = new Font("Segoe UI", 17f, FontStyle.Bold);
            var fSection = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            var fNormal = new Font("Segoe UI", 10.5f);
            var fValue = new Font("Segoe UI", 10.5f, FontStyle.Bold);

            // 1. Header Title
            var lblTitle = new Label {
                Text = $"CHI TIẾT HÓA ĐƠN {maHD}",
                Font = fTitle,
                ForeColor = C_GreenDark,
                Location = new Point(0, 15),
                Size = new Size(840, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            frm.Controls.Add(lblTitle);

            // 2. Info Box (Panel with border)
            var pnlInfo = new Panel {
                Location = new Point(40, 70),
                Size = new Size(740, 140),
                BackColor = Color.FromArgb(248, 252, 248)
            };
            frm.Controls.Add(pnlInfo);
            pnlInfo.Paint += (s, e) => {
                using var p = new Pen(C_Border, 1f);
                e.Graphics.DrawRectangle(p, 0, 0, pnlInfo.Width - 1, pnlInfo.Height - 1);
            };

            // Extract Name and Phone
            string khName = "Khách Vãng Lai";
            string khPhone = phone;
            if (phone.Contains("(")) {
                var parts = phone.Split('(');
                khName = parts[0].Trim();
                khPhone = parts[1].TrimEnd(')');
            } else {
                khName = phone;
            }

            // Left Col Info
            AddLabel(pnlInfo, "Mã Hóa Đơn:", fNormal, C_TextDark, 30, 20);
            AddLabel(pnlInfo, maHD, fValue, C_TextDark, 140, 20);

            AddLabel(pnlInfo, "Ngày Lập:", fNormal, C_TextDark, 30, 50);
            AddLabel(pnlInfo, date, fValue, C_TextDark, 140, 50);

            AddLabel(pnlInfo, "Nhân Viên:", fNormal, C_TextDark, 30, 80);
            AddLabel(pnlInfo, emp, fValue, C_TextDark, 140, 80);

            // Right Col Info
            AddLabel(pnlInfo, "Khách Hàng:", fNormal, C_TextDark, 400, 20);
            AddLabel(pnlInfo, khName, fValue, C_TextDark, 510, 20);

            AddLabel(pnlInfo, "SĐT:", fNormal, C_TextDark, 400, 50);
            AddLabel(pnlInfo, khPhone, fValue, C_TextDark, 510, 50);

            AddLabel(pnlInfo, "Thanh Toán:", fNormal, C_TextDark, 400, 80);
            AddLabel(pnlInfo, paymentMethod, fValue, Color.FromArgb(30, 100, 200), 510, 80);

            AddLabel(pnlInfo, "Trạng Thái:", fNormal, C_TextDark, 400, 110);
            AddLabel(pnlInfo, status, fValue, (status == "Đã Hủy" ? Color.DarkRed : C_GreenDark), 510, 110);
            
            // 3. Product Grid 
            var lblGridTitle = new Label {
                Text = "DANH SÁCH SẢN PHẨM",
                Font = fSection,
                ForeColor = C_GreenDark,
                Location = new Point(40, 220),
                Size = new Size(300, 25)
            };
            frm.Controls.Add(lblGridTitle);

            var pnlDgvBorder = new Panel {
                Location = new Point(40, 250),
                Size = new Size(740, 220),
                Padding = new Padding(1),
                BackColor = C_GreenDark
            };
            frm.Controls.Add(pnlDgvBorder);

            var dgvDetail = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 240, 230),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = true,
                ReadOnly = true,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ScrollBars = ScrollBars.Both
            };

            dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetail.ColumnHeadersHeight = 40;
            dgvDetail.ColumnHeadersDefaultCellStyle.BackColor = C_GreenDark;
            dgvDetail.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetail.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            dgvDetail.ColumnHeadersDefaultCellStyle.SelectionBackColor = C_GreenDark;
            dgvDetail.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetail.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            
            dgvDetail.DefaultCellStyle.Font = new Font("Segoe UI", 10f);
            dgvDetail.DefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 252, 248);
            dgvDetail.DefaultCellStyle.SelectionForeColor = C_TextDark;
            dgvDetail.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetail.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 250);
            dgvDetail.RowTemplate.Height = 60;
            dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetail.Columns.Add(new DataGridViewImageColumn { Name = "HinhAnh", HeaderText = "Ảnh", FillWeight = 60, MinimumWidth = 50, ImageLayout = DataGridViewImageCellLayout.Zoom });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Tên Sản Phẩm", FillWeight = 260, MinimumWidth = 150, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(10,0,0,0) }});
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "IMEI", HeaderText = "IMEI", FillWeight = 160, MinimumWidth = 135 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Đơn Giá", FillWeight = 140, MinimumWidth = 110 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "Qty", HeaderText = "SL", FillWeight = 50, MinimumWidth = 40 });
            dgvDetail.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Thành Tiền", FillWeight = 150, MinimumWidth = 120, DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) } });

            // Load chi tiết sản phẩm từ Database
            int invoiceIdNum = 0;
            if (maHD.StartsWith("HD")) int.TryParse(maHD.Substring(2), out invoiceIdNum);

            var details = invoiceIdNum > 0 ? Database.GetInvoiceDetails(invoiceIdNum)
                : new System.Collections.Generic.List<(string ProductName, string Thumbnail, string IMEI, long UnitPrice, int Qty)>();

            if (details.Count > 0)
            {
                foreach (var d in details)
                {
                    string priceFmt = d.UnitPrice.ToString("N0") + "đ";
                    string totalFmt = (d.UnitPrice * d.Qty).ToString("N0") + "đ";
                    dgvDetail.Rows.Add(GetImage(d.Thumbnail), d.ProductName, d.IMEI, priceFmt, d.Qty.ToString(), totalFmt);
                }
            }
            
            pnlDgvBorder.Controls.Add(dgvDetail);

            // 4. Summary Total Box - No Subtotal
            var pnlTotal = new Panel {
                Location = new Point(480, 490),
                Size = new Size(300, 50),
                BackColor = Color.White
            };
            frm.Controls.Add(pnlTotal);
            pnlTotal.Paint += (s, e) => {
                using var p = new Pen(C_Border, 1f);
                e.Graphics.DrawRectangle(p, 0, 0, pnlTotal.Width - 1, pnlTotal.Height - 1);
            };

            AddLabel(pnlTotal, "TỔNG CỘNG:", new Font("Segoe UI", 12f, FontStyle.Bold), C_GreenDark, 10, 15);
            AddLabelTotal(pnlTotal, total, new Font("Segoe UI", 13.5f, FontStyle.Bold), Color.DarkRed, 120, 12, 175, 30);

            // 5. Bottom Buttons
            var btnPrint = CreateFormButton(frm, "🖨 IN HÓA ĐƠN", C_BtnBg, Color.White, 40, 580, 180);
            var btnClose = CreateFormButton(frm, "ĐÓNG", Color.White, C_TextDark, 660, 580, 120, true);
            
            btnPrint.Controls[0].Click += (s, e) => {
                PrintService.PrintInvoice(maHD, date, khName, khPhone, emp, total, paymentMethod, details);
            };
            
            btnClose.Controls[0].Click += (s, e) => frm.Close();

            frm.ShowDialog();
        }

        private Label AddLabel(Panel parent, string text, Font font, Color color, int x, int y)
        {
            var lbl = new Label { Text = text, Font = font, ForeColor = color, Location = new Point(x, y), AutoSize = true, BackColor = Color.Transparent };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private void AddLabelTotal(Panel parent, string text, Font font, Color color, int x, int y, int w, int h = 25)
        {
            var lbl = new Label { Text = text, Font = font, ForeColor = color, Location = new Point(x, y), AutoSize = false, Size = new Size(w, h), TextAlign = ContentAlignment.TopRight, BackColor = Color.Transparent };
            parent.Controls.Add(lbl);
        }

        private Panel CreateFormButton(Form parent, string text, Color bg, Color fg, int x, int y, int w, bool border = false)
        {
            var pnl = new Panel { Location = new Point(x, y), Size = new Size(w, 40), BackColor = bg, Cursor = Cursors.Hand };
            parent.Controls.Add(pnl);

            if (border) {
                pnl.Paint += (s, e) => {
                    using var p = new Pen(C_Border, 1.5f);
                    e.Graphics.DrawRectangle(p, 0, 0, pnl.Width - 1, pnl.Height - 1);
                };
            }

            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = fg, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand, UseCompatibleTextRendering = true };
            pnl.Controls.Add(lbl);

            return pnl;
        }
        
        private Image GetImage(string fileName)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    string basePath = Application.StartupPath;
                    if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                        basePath = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.StartupPath, @"..\..\..\"));

                    // Thu cac dang duong dan co the co trong DB
                    string[] candidates = {
                        System.IO.Path.Combine(basePath, fileName),
                        System.IO.Path.Combine(basePath, "Images", "Products", fileName),
                        System.IO.Path.Combine(basePath, "Images", fileName),
                        System.IO.Path.Combine(basePath, "Images", "Products", System.IO.Path.GetFileName(fileName))
                    };

                    foreach (var p in candidates)
                        if (System.IO.File.Exists(p)) return Image.FromFile(p);
                }
            }
            catch { }

            var bmp = new Bitmap(50, 50);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.FromArgb(220, 220, 220));
            using var brush = new SolidBrush(Color.FromArgb(150, 150, 150));
            g.FillEllipse(brush, 18, 18, 14, 14);
            return bmp;
        }

        private GraphicsPath GetRoundRect(Rectangle r, int rad)
        {
            int d = rad * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
