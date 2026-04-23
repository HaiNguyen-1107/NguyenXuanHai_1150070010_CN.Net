using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class WarehouseDetailPageBuilder
    {
        private readonly MainShellForm  _shell;
        private readonly Panel          _host;
        private readonly NavigationArgs _args;

        private readonly Color C_MainBg     = Color.FromArgb(236, 248, 238);
        private readonly Color C_GreenDark  = Color.FromArgb(22, 115, 70);
        private readonly Color C_Border     = Color.FromArgb(180, 210, 190);
        private readonly Color C_TextDark   = Color.FromArgb(30, 30, 30);
        private readonly Color C_RowAlt     = Color.FromArgb(245, 252, 246);
        private readonly Color C_BtnBg      = Color.FromArgb(183, 222, 192);

        private TextBox      _txtSearch;
        private ComboBox     _cmbStatus;
        private DataGridView _dgv;
        private (int VariantID, string Name, string Img, string DungLuong, int Qty, string Status, string NgayNhap)[] _allData;

        public WarehouseDetailPageBuilder(MainShellForm shell, Panel host, NavigationArgs args)
        {
            _shell = shell;
            _host  = host;
            _args  = args;
        }

        public void Build()
        {
            _host.BackColor = C_MainBg;
            string brand = (_args.BrandName ?? "APPLE").ToUpper();
            _allData = GetInventoryDataFromDB(brand);
            int total = 0; foreach (var x in _allData) total += x.Qty;

            BuildTitle(brand);
            BuildFilters(brand);
            BuildGrid(_allData);
            BuildFooter(brand, total);
        }

        private void BuildTitle(string brand)
        {
            // Redesigned Back Button (Rounded Rect style)
            var pnlBack = new Panel { Location = new Point(32, 28), Size = new Size(110, 36), BackColor = Color.White, Cursor = Cursors.Hand };
            RoundPanel(pnlBack, 10);
            _host.Controls.Add(pnlBack);
            
            pnlBack.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(C_Border, 1.5f);
                var rect = new Rectangle(0, 0, pnlBack.Width - 1, pnlBack.Height - 1);
                using var path = GetRoundRect(rect, 10);
                e.Graphics.DrawPath(pen, path);
            };

            var arrow = new Label { Text = "←", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(8, 0), Size = new Size(24, 36), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlBack.Controls.Add(arrow);

            var lblBack = new Label { Text = "Quay lại", Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextDark, Location = new Point(32, 0), Size = new Size(70, 36), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlBack.Controls.Add(lblBack);
            
            Action backA = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Warehouse });
            pnlBack.Click += (s, e) => backA();
            arrow.Click  += (s, e) => backA();
            lblBack.Click += (s, e) => backA();

            pnlBack.MouseEnter += (s, e) => pnlBack.BackColor = Color.FromArgb(240, 250, 244);
            pnlBack.MouseLeave += (s, e) => pnlBack.BackColor = Color.White;
            foreach (Control c in pnlBack.Controls) {
                c.MouseEnter += (s, e) => pnlBack.BackColor = Color.FromArgb(240, 250, 244);
                c.MouseLeave += (s, e) => pnlBack.BackColor = Color.White;
            }

            string brandText = _args.BrandName == "Phụ kiện & Khác" ? "PHỤ KIỆN DÀNH CHO SMARTPHONE" : $"SẢN PHẨM {brand}";
            var title = new Label
            {
                Text      = $"CHI TIẾT TỒN KHO {brandText}",
                Font      = new Font("Segoe UI", 24f, FontStyle.Bold),
                ForeColor = C_GreenDark,
                Location  = new Point(0, 24),
                Size      = new Size(_host.Width, 48),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            _host.Controls.Add(title);
        }

        private void BuildFilters(string brand)
        {
            int top = 90;
            int pl = 64;

            // Search box
            var pnlSearch = new Panel { Location = new Point(pl, top), Size = new Size(300, 36), BackColor = Color.White };
            RoundPanel(pnlSearch, 8);
            _host.Controls.Add(pnlSearch);
            
            pnlSearch.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var p = new Pen(C_Border, 1.5f);
                var path = GetRoundRect(new Rectangle(0, 0, pnlSearch.Width - 1, pnlSearch.Height - 1), 8);
                e.Graphics.DrawPath(p, path);
            };

            var lblIcon = new Label { Text = "🔍", Font = new Font("Segoe UI Emoji", 11f), ForeColor = Color.FromArgb(150, 150, 150), Location = new Point(8, 6), Size = new Size(24, 24), TextAlign = ContentAlignment.MiddleCenter };
            pnlSearch.Controls.Add(lblIcon);

            var txtSearch = new TextBox { Text = "Tìm kiếm Tên máy/IMEI...", ForeColor = Color.Gray, Font = new Font("Segoe UI", 10.5f), Location = new Point(36, 7), Size = new Size(250, 24), BorderStyle = BorderStyle.None };
            pnlSearch.Controls.Add(txtSearch);
            _txtSearch = txtSearch;
            txtSearch.GotFocus += (s, e) => { if (txtSearch.Text == "Tìm kiếm Tên máy/IMEI...") { txtSearch.Text = ""; txtSearch.ForeColor = C_TextDark; } };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Tìm kiếm Tên máy/IMEI..."; txtSearch.ForeColor = Color.Gray; } };
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            // Combo Trạng Thái
            var cmbStatus = new ComboBox { Location = new Point(pl + 320, top + 4), Size = new Size(160, 28), Font = new Font("Segoe UI", 10.5f), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbStatus.Items.AddRange(new[] { "Chọn Trạng Thái", "Còn hàng", "Sắp hết", "Hết hàng" });
            cmbStatus.SelectedIndex = 0;
            _cmbStatus = cmbStatus;
            cmbStatus.SelectedIndexChanged += (s, e) => ApplyFilter();
            _host.Controls.Add(cmbStatus);
        }

        private void BuildGrid((int VariantID, string Name, string Img, string DungLuong, int Qty, string Status, string NgayNhap)[] data)
        {
            int pl = 64;
            int pr = 64;
            int w = _host.Width - pl - pr;
            int h = 480; // Tăng chiều cao vì đã bỏ phân trang
            int top = 146;

            var frame = new Panel { Location = new Point(pl, top), Size = new Size(w, h), BackColor = C_GreenDark, Padding = new Padding(2) };
            _host.Controls.Add(frame);

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(220, 230, 220),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.Vertical
            };
            
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 245, 238);
            dgv.DefaultCellStyle.SelectionForeColor = C_TextDark;
            dgv.DefaultCellStyle.ForeColor = C_TextDark;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 252, 248);

            dgv.ColumnHeadersHeight = 56;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = C_GreenDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = C_GreenDark;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.RowTemplate.Height = 70;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "STT", FillWeight = 40 });
            var colImg = new DataGridViewImageColumn { Name = "HinhAnh", HeaderText = "Hình Ảnh", FillWeight = 70, ImageLayout = DataGridViewImageCellLayout.Zoom };
            dgv.Columns.Add(colImg);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenMay", HeaderText = "Tên Máy", FillWeight = 220, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) } });
            var btnImei = new DataGridViewLinkColumn { 
                Name = "IMEI", 
                HeaderText = "Mã IMEI", 
                FillWeight = 130, 
                Text = "🔍 Xem danh sách", 
                UseColumnTextForLinkValue = true,
                ActiveLinkColor = Color.FromArgb(16, 85, 50),
                LinkColor = C_GreenDark,
                VisitedLinkColor = C_GreenDark,
                LinkBehavior = LinkBehavior.HoverUnderline
            };
            btnImei.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns.Add(btnImei);
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "DungLuong", HeaderText = "Dung\nLượng", FillWeight = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TonKho", HeaderText = "Số Lượng\nTồn Kho", FillWeight = 90 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayNhap", HeaderText = "Ngày Nhập", FillWeight = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng Thái", FillWeight = 110, DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) } });

            Image phImg = CreatePlaceholderPhoneImage();

            for (int i = 0; i < data.Length; i++)
            {
                var d = data[i];
                int rIdx = dgv.Rows.Add((i + 1).ToString(), phImg, d.Name, "", d.DungLuong, d.Qty.ToString(), d.NgayNhap, d.Status);
                dgv.Rows[rIdx].Tag = d.VariantID;
                if (!string.IsNullOrEmpty(d.Img))
                {
                    LoadRealImageAsync(dgv, rIdx, d.Img);
                }
            }

            dgv.CellFormatting += (s, e) => {
                if (dgv.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
                {
                    string status = e.Value.ToString();
                    if (status == "Còn hàng") e.CellStyle.ForeColor = Color.FromArgb(22, 115, 70);       // Dark green
                    else if (status == "Sắp hết") e.CellStyle.ForeColor = Color.FromArgb(204, 153, 0);   // Dark yellow/orange
                    else if (status == "Hết hàng") e.CellStyle.ForeColor = Color.FromArgb(190, 40, 40);  // Dark red
                }
            };
            
            dgv.CellContentClick += (s, e) => {
                if (e.RowIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "IMEI")
                {
                    string pName = dgv.Rows[e.RowIndex].Cells["TenMay"].Value.ToString();
                    if (dgv.Rows[e.RowIndex].Tag is int vid)
                    {
                        ShowImeiPopup(pName, vid);
                    }
                }
            };

            frame.Controls.Add(dgv);
            _dgv = dgv;
            dgv.ClearSelection();
        }

        private void ApplyFilter()
        {
            if (_dgv == null || _allData == null) return;
            string q = _txtSearch.Text == "Tìm kiếm Tên máy/IMEI..." ? "" : _txtSearch.Text.ToLower();
            string status = _cmbStatus.SelectedIndex > 0 ? _cmbStatus.SelectedItem.ToString() : "";

            _dgv.Rows.Clear();
            Image phImg = CreatePlaceholderPhoneImage();
            int stt = 1;
            for (int i = 0; i < _allData.Length; i++)
            {
                var d = _allData[i];
                bool matchText = string.IsNullOrEmpty(q) || d.Name.ToLower().Contains(q);
                bool matchStatus = string.IsNullOrEmpty(status) || d.Status == status;

                if (matchText && matchStatus)
                {
                    int rIdx = _dgv.Rows.Add(stt.ToString(), phImg, d.Name, "", d.DungLuong, d.Qty.ToString(), d.NgayNhap, d.Status);
                    _dgv.Rows[rIdx].Tag = d.VariantID;
                    if (!string.IsNullOrEmpty(d.Img)) LoadRealImageAsync(_dgv, rIdx, d.Img);
                    stt++;
                }
            }
            _dgv.ClearSelection();
        }

        private void ShowImeiPopup(string productName, int variantId)
        {
            var frm = new Form {
                Text = "Danh sách mã IMEI",
                Size = new Size(420, 500),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblTitle = new Label {
                Text = $"Mã IMEI hiện có: {productName}",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = C_GreenDark,
                Location = new Point(20, 20),
                Size = new Size(360, 50),
                TextAlign = ContentAlignment.TopCenter
            };
            frm.Controls.Add(lblTitle);

            var lst = new ListBox {
                Location = new Point(30, 70),
                Size = new Size(340, 360),
                Font = new Font("Consolas", 12f),
                BorderStyle = BorderStyle.FixedSingle
            };
            frm.Controls.Add(lst);

            var imeis = Database.GetIMEIsByVariant(variantId);

            if (imeis.Count == 0)
            {
                lst.Items.Add("Sản phẩm đã hết hàng, không có mã IMEI.");
            }
            else
            {
                for (int i = 0; i < imeis.Count; i++)
                {
                    lst.Items.Add($"[{i + 1:00}] {imeis[i]}");
                }
            }

            frm.ShowDialog();
        }

        private void LoadRealImageAsync(DataGridView dgv, int rowIndex, string pathOrUrl)
        {
            System.Threading.Tasks.Task.Run(() => {
                try {
                    Image img = null;
                    if (pathOrUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        var request = System.Net.WebRequest.Create(pathOrUrl);
                        request.Timeout = 5000;
                        using var response = request.GetResponse();
                        using var stream = response.GetResponseStream();
                        img = Image.FromStream(stream);
                    }
                    else
                    {
                        string basePath = Application.StartupPath;
                        if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                            basePath = System.IO.Path.Combine(Application.StartupPath, @"..\..\..\");
                        
                        string fullPath = System.IO.Path.Combine(basePath, pathOrUrl);
                        if (System.IO.File.Exists(fullPath)) 
                        {
                            img = Image.FromFile(fullPath);
                        }
                    }

                    if (img != null)
                    {
                        dgv.Invoke(new Action(() => {
                            try {
                                if (dgv.Rows.Count > rowIndex)
                                {
                                    dgv.Rows[rowIndex].Cells["HinhAnh"].Value = img;
                                }
                            } catch { } // cross-thread or disposed safety
                        }));
                    }
                } catch { } // Ignore failures, fallback is already there
            });
        }

        private Image CreatePlaceholderPhoneImage()
        {
            var bmp = new Bitmap(60, 60);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var bg = new SolidBrush(Color.White);
            g.FillRectangle(bg, 0, 0, 60, 60);
            
            // Draw a phone body
            using var p = new Pen(Color.FromArgb(120, 130, 140), 2f);
            using var path = GetRoundRect(new Rectangle(16, 6, 28, 48), 6);
            g.DrawPath(p, path);

            // Draw a screen inside
            using var screenFill = new SolidBrush(Color.FromArgb(40, 50, 60));
            g.FillRectangle(screenFill, 18, 10, 24, 40);
            return bmp;
        }

        private void BuildFooter(string brand, int totalSum)
        {
            int pl = 64;
            int top = 600;
            L($"Tổng tồn kho ({brand}): {totalSum}", new Font("Segoe UI", 12f, FontStyle.Bold), C_TextDark, new Point(pl, top + 36), new Size(450, 30));
        }

        private Label L(string t, Font f, Color fc, Point loc, Size sz, ContentAlignment a = ContentAlignment.MiddleLeft)
        {
            var lbl = new Label { Text = t, Font = f, ForeColor = fc, Location = loc, Size = sz, TextAlign = a, BackColor = Color.Transparent };
            _host.Controls.Add(lbl);
            return lbl;
        }

        private void RoundPanel(Control c, int r)
        {
            c.Region = new Region(GetRoundRect(new Rectangle(0, 0, c.Width, c.Height), r));
        }

        private GraphicsPath GetRoundRect(Rectangle r, int rad)
        {
            int d = rad * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }

        private string[] GetSeries(string brand)
        {
            if (brand == "SAMSUNG") return new[] { "Chọn Dòng Máy", "Galaxy S Series", "Galaxy Z Series", "Galaxy A Series" };
            if (brand == "XIAOMI") return new[] { "Chọn Dòng Máy", "Xiaomi 14 Series", "Xiaomi 13 Series", "Redmi Note Series" };
            if (brand == "OPPO") return new[] { "Chọn Dòng Máy", "Find N Series", "Reno Series", "A Series" };
            if (brand == "VIVO") return new[] { "Chọn Dòng Máy", "V Series", "Y Series", "X Series" };
            if (brand == "PHỤ KIỆN & KHÁC") return new[] { "Chọn Loại Phụ Kiện", "Sạc / Cáp", "Tai nghe", "Ốp lưng" };
            
            return new[] { "Chọn Dòng Máy", "iPhone 15 Series", "iPhone 14 Series", "iPhone 13 Series" };
        }

        private (int VariantID, string Name, string Img, string DungLuong, int Qty, string Status, string NgayNhap)[] GetInventoryDataFromDB(string brand)
        {
            var dbData = Database.GetInventoryByBrand(brand);
            var results = new List<(int, string, string, string, int, string, string)>();
            
            foreach (var d in dbData)
            {
                string status = "Còn hàng";
                if (d.Qty == 0) status = "Hết hàng";
                else if (d.Qty <= 3) status = "Sắp hết";
                
                results.Add((d.VariantID, d.Name, d.Img, d.DungLuong, d.Qty, status, d.NgayNhap));
            }
            return results.ToArray();
        }
    }
}
