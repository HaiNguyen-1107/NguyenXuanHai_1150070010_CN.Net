using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class CustomerPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;

        // ── Màu sắc đồng nhất với toàn app ──────────────────────────
        private readonly Color C_MainBg    = Color.FromArgb(236, 248, 238);
        private readonly Color C_GreenDark = Color.FromArgb(22,  115, 70);
        private readonly Color C_GreenBtn  = Color.FromArgb(60,  140, 90);
        private readonly Color C_Border    = Color.FromArgb(180, 210, 190);
        private readonly Color C_TextDark  = Color.FromArgb(30,   30, 30);
        private readonly Color C_RowAlt    = Color.FromArgb(245, 252, 246);
        private readonly Color C_Muted     = Color.FromArgb(120, 120, 120);
        private readonly Color C_Tag       = Color.FromArgb(210,  60, 60);

        private DataGridView _dgv;
        private TextBox      _txtSearch;
        private List<(int ID, string Name, string Phone, string Address, int OrderCount, long TotalSpent)> _allData;

        public CustomerPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.BackColor = C_MainBg;
            _allData = Database.GetCustomers();

            BuildTitle();
            BuildTopBar();
            BuildGrid();
            BuildFooter();
        }

        // ── 1. TIÊU ĐỀ ───────────────────────────────────────────────
        private void BuildTitle()
        {
            _host.Controls.Add(new Label
            {
                Text      = "THÔNG TIN KHÁCH HÀNG",
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = C_TextDark,
                Location  = new Point(0, 22),
                Size      = new Size(_host.Width, 46),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
        }

        // ── 2. THANH TÌM KIẾM + NÚT THÊM ────────────────────────────
        private void BuildTopBar()
        {
            int pl  = 40;
            int top = 82;
            int w   = _host.Width - pl * 2;

            // Label section
            _host.Controls.Add(new Label
            {
                Text      = "TÌM KIẾM KHÁCH HÀNG",
                Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = C_TextDark,
                Location  = new Point(pl, top),
                Size      = new Size(220, 22),
                BackColor = Color.Transparent
            });

            // Panel chứa filter + nút
            var pnl = new Panel
            {
                Location  = new Point(pl, top + 26),
                Size      = new Size(w, 44),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(pnl);

            // Ô tìm kiếm
            var searchBox = new Panel
            {
                Location  = new Point(0, 4),
                Size      = new Size(300, 36),
                BackColor = Color.White
            };
            searchBox.Paint += (s, e) =>
            {
                using var pen = new Pen(C_Border, 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, searchBox.Width - 1, searchBox.Height - 1);
            };
            pnl.Controls.Add(searchBox);

            var lblSearchIcon = new Label
            {
                Text      = "🔍",
                Font      = new Font("Segoe UI Emoji", 10f),
                Location  = new Point(8, 0),
                Size      = new Size(26, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            searchBox.Controls.Add(lblSearchIcon);

            _txtSearch = new TextBox
            {
                Font        = new Font("Segoe UI", 10f),
                Location    = new Point(36, 8),
                Size        = new Size(256, 20),
                BorderStyle = BorderStyle.None,
                PlaceholderText = "Tên hoặc số điện thoại..."
            };
            searchBox.Controls.Add(_txtSearch);
            _txtSearch.TextChanged += (s, e) => ApplyFilter();

        }

        // ── 3. LƯỚI DỮ LIỆU ──────────────────────────────────────────
        private void BuildGrid()
        {
            int pl  = 40;
            int top = 178;
            int w   = _host.Width - pl * 2;
            int h   = _host.Height - top - 70;

            var border = new Panel
            {
                Location  = new Point(pl, top),
                Size      = new Size(w, h),
                Padding   = new Padding(1),
                BackColor = C_GreenDark
            };
            _host.Controls.Add(border);

            _dgv = new DataGridView
            {
                Dock                    = DockStyle.Fill,
                BackgroundColor         = Color.White,
                BorderStyle             = BorderStyle.None,
                CellBorderStyle         = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor               = Color.FromArgb(225, 240, 228),
                RowHeadersVisible       = false,
                AllowUserToAddRows      = false,
                AllowUserToResizeColumns = true,
                ReadOnly                = true,
                EnableHeadersVisualStyles = false,
                SelectionMode           = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect             = false,
                ScrollBars              = ScrollBars.Vertical
            };

            // Header style
            _dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _dgv.ColumnHeadersHeight = 40;
            _dgv.ColumnHeadersDefaultCellStyle.BackColor          = C_GreenDark;
            _dgv.ColumnHeadersDefaultCellStyle.ForeColor          = Color.White;
            _dgv.ColumnHeadersDefaultCellStyle.Font               = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = C_GreenDark;
            _dgv.ColumnHeadersDefaultCellStyle.Alignment          = DataGridViewContentAlignment.MiddleCenter;

            // Row style
            _dgv.DefaultCellStyle.Font               = new Font("Segoe UI", 10f);
            _dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 240, 220);
            _dgv.DefaultCellStyle.SelectionForeColor = C_TextDark;
            _dgv.DefaultCellStyle.Alignment          = DataGridViewContentAlignment.MiddleCenter;
            _dgv.AlternatingRowsDefaultCellStyle.BackColor = C_RowAlt;
            _dgv.RowTemplate.Height = 46;
            _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Columns
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT",     HeaderText = "STT",              FillWeight = 45,  MinimumWidth = 40 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name",    HeaderText = "Tên Khách Hàng",   FillWeight = 220, MinimumWidth = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(10,0,0,0) }});
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone",   HeaderText = "Số Điện Thoại",    FillWeight = 130, MinimumWidth = 110 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", HeaderText = "Địa Chỉ",          FillWeight = 240, MinimumWidth = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(10,0,0,0) }});
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Orders",  HeaderText = "Số Đơn",           FillWeight = 75,  MinimumWidth = 60 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Spent",   HeaderText = "Tổng Chi Tiêu",    FillWeight = 145, MinimumWidth = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = C_GreenDark }});

            border.Controls.Add(_dgv);
            PopulateGrid(_allData);

            // Double-click → xem chi tiết
            _dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _dgv.Rows.Count) return;
                var row  = _dgv.Rows[e.RowIndex];
                int custId = (int)row.Tag;
                string name  = row.Cells["Name"].Value?.ToString()  ?? "";
                string phone = row.Cells["Phone"].Value?.ToString() ?? "";
                ShowCustomerDetail(custId, name, phone);
            };
        }

        private void PopulateGrid(List<(int ID, string Name, string Phone, string Address, int OrderCount, long TotalSpent)> data)
        {
            _dgv.Rows.Clear();
            int stt = 1;
            foreach (var c in data)
            {
                int idx = _dgv.Rows.Add(
                    stt++,
                    c.Name,
                    c.Phone,
                    string.IsNullOrWhiteSpace(c.Address) ? "(chưa có)" : c.Address,
                    c.OrderCount + " đơn",
                    c.TotalSpent.ToString("N0") + " đ"
                );
                _dgv.Rows[idx].Tag = c.ID;

                // Highlight khách VIP (>= 2 đơn hoặc >= 50tr)
                if (c.OrderCount >= 2 || c.TotalSpent >= 50_000_000)
                    _dgv.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(150, 0, 0);
            }
        }

        private void ApplyFilter()
        {
            string kw = _txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(kw))
            {
                PopulateGrid(_allData);
                return;
            }
            var filtered = _allData.FindAll(c =>
                c.Name.ToLower().Contains(kw) ||
                c.Phone.Contains(kw));
            PopulateGrid(filtered);
        }

        // ── 4. FOOTER – Nút hành động ────────────────────────────────
        private void BuildFooter()
        {
            int pl     = 40;
            int footY  = _host.Height - 58;

            var btnView = MakeBtn("👁  Xem Chi Tiết",      C_GreenBtn,                Color.White, pl,       footY, 160, 38);
            var btnHist = MakeBtn("📄  Lịch Sử Đơn Hàng",  Color.FromArgb(40,100,180), Color.White, pl+172,  footY, 180, 38);
            var lblCount = new Label
            {
                Font      = new Font("Segoe UI", 10f),
                ForeColor = C_Muted,
                Location  = new Point(pl + 365, footY + 8),
                Size      = new Size(300, 24),
                BackColor = Color.Transparent
            };

            _host.Controls.Add(btnView);
            _host.Controls.Add(btnHist);
            _host.Controls.Add(lblCount);

            // Cập nhật số lượng hiển thị
            _dgv.RowsAdded   += (s, e) => UpdateCount(lblCount);
            _dgv.RowsRemoved += (s, e) => UpdateCount(lblCount);
            UpdateCount(lblCount);

            Action viewAction = () => {
                var row = GetSelectedRow();
                if (row == null) return;
                ShowCustomerDetail((int)row.Tag, row.Cells["Name"].Value?.ToString(), row.Cells["Phone"].Value?.ToString());
            };
            Action editAction = () => {
                var row = GetSelectedRow();
                if (row == null) return;
                OpenCustomerForm((int)row.Tag);
            };
            Action histAction = () => {
                var row = GetSelectedRow();
                if (row == null) return;
                string phone = row.Cells["Phone"].Value?.ToString() ?? "";
                _shell.NavigateTo(new NavigationArgs { Page = AppPage.OrderHistory, ProductName = phone });
            };

            // Wire cả panel lẫn label bên trong
            btnView.Click += (s, e) => viewAction();
            btnView.Controls[0].Click += (s, e) => viewAction();
            btnHist.Click += (s, e) => histAction();
            btnHist.Controls[0].Click += (s, e) => histAction();
        }

        private void UpdateCount(Label lbl)
        {
            lbl.Text = $"Tổng: {_dgv.RowCount} khách hàng";
        }

        private DataGridViewRow GetSelectedRow()
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return _dgv.SelectedRows[0];
        }

        // ── 5. POPUP CHI TIẾT KHÁCH HÀNG ─────────────────────────────
        private void ShowCustomerDetail(int custId, string name, string phone)
        {
            var frm = new Form
            {
                Text            = $"Chi Tiết Khách Hàng – {name}",
                ClientSize      = new Size(720, 600), // Dùng ClientSize để chuẩn xác hơn
                StartPosition   = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox     = false,
                MinimizeBox     = false,
                BackColor       = Color.FromArgb(245, 247, 250) // Nền Slate nhẹ nhàng
            };

            var fTitle     = new Font("Segoe UI", 16f, FontStyle.Bold);
            var fStatLabel = new Font("Segoe UI Semibold", 8f);
            var fStatValue = new Font("Segoe UI", 12f, FontStyle.Bold);
            var fSection   = new Font("Segoe UI", 11f, FontStyle.Bold);

            // ── Top Banner ──────────────────────────────────────────
            var banner = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White };
            frm.Controls.Add(banner);
            banner.Paint += (s, e) => {
                using var p = new Pen(Color.FromArgb(230, 235, 245), 1f);
                e.Graphics.DrawLine(p, 0, banner.Height - 1, banner.Width, banner.Height - 1);
            };

            var lblIcon = new Label { Text = "👤", Font = new Font("Segoe UI Emoji", 22f), Location = new Point(20, 10), Size = new Size(50, 50), TextAlign = ContentAlignment.MiddleCenter };
            banner.Controls.Add(lblIcon);

            var lblTitle = new Label { Text = "THÔNG TIN KHÁCH HÀNG", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(75, 12), Size = new Size(200, 20) };
            banner.Controls.Add(lblTitle);

            var lblCustName = new Label { Text = name, Font = fTitle, ForeColor = C_GreenDark, Location = new Point(75, 30), Size = new Size(500, 32), TextAlign = ContentAlignment.MiddleLeft };
            banner.Controls.Add(lblCustName);

            // ── Info Card (Grid Layout) ─────────────────────────────
            var card = new Panel { Location = new Point(20, 90), Size = new Size(680, 100), BackColor = Color.White };
            frm.Controls.Add(card);
            card.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var p = new Pen(Color.FromArgb(226, 232, 240), 1.5f);
                var r = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = GetRoundPath(r, 12);
                e.Graphics.DrawPath(p, path);
            };

            var orders = Database.GetInvoicesByCustomer(phone);
            long totalSpent = 0; foreach (var o in orders) totalSpent += o.TotalAmount;

            void AddItem(string l, string v, Color vc, int x, int w) {
                var p = new Panel { Location = new Point(x, 20), Size = new Size(w, 60), BackColor = Color.Transparent };
                card.Controls.Add(p);
                p.Controls.Add(new Label { Text = l.ToUpper(), Font = fStatLabel, ForeColor = Color.FromArgb(148, 163, 184), Dock = DockStyle.Top, Height = 20, TextAlign = ContentAlignment.MiddleCenter });
                p.Controls.Add(new Label { Text = v, Font = fStatValue, ForeColor = vc, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
                if (x > 30) { // Vẽ gạch dọc phân cách
                    p.Paint += (s,e) => { using var pen = new Pen(Color.FromArgb(241, 245, 249), 1f); e.Graphics.DrawLine(pen, 0, 10, 0, 50); };
                }
            }

            AddItem("Mã KH",   $"KH{custId:D4}", C_TextDark, 10, 120);
            AddItem("Liên Hệ", phone,            C_TextDark, 140, 160);
            AddItem("Số Đơn",  $"{orders.Count} đơn", C_TextDark, 310, 130);
            AddItem("Tích Lũy", totalSpent.ToString("N0") + " đ", C_GreenDark, 450, 220);

            // ── Grid Section ──────────────────────────────────────────
            var lblSection = new Label { Text = "LỊCH SỬ GIAO DỊCH", Font = fSection, ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(22, 210), Size = new Size(300, 24) };
            frm.Controls.Add(lblSection);

            var gridBorder = new Panel { Location = new Point(20, 240), Size = new Size(680, 290), BackColor = Color.White, Padding = new Padding(1) };
            frm.Controls.Add(gridBorder);
            gridBorder.Paint += (s, e) => {
                using var p = new Pen(Color.FromArgb(226, 232, 240), 1f);
                e.Graphics.DrawRectangle(p, 0, 0, gridBorder.Width - 1, gridBorder.Height - 1);
            };

            var dgvO = new DataGridView
            {
                Dock                     = DockStyle.Fill,
                BackgroundColor          = Color.White,
                BorderStyle              = BorderStyle.None,
                CellBorderStyle          = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor                = Color.FromArgb(241, 245, 249),
                RowHeadersVisible        = false,
                AllowUserToAddRows       = false,
                ReadOnly                 = true,
                EnableHeadersVisualStyles = false,
                SelectionMode            = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode      = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate              = { Height = 42 },
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };

            dgvO.ColumnHeadersHeight = 44;
            dgvO.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvO.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            dgvO.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvO.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvO.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            
            dgvO.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvO.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvO.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgvO.DefaultCellStyle.SelectionForeColor = C_TextDark;
            dgvO.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 253, 254);

            dgvO.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "MÃ HĐ",       FillWeight = 80  });
            dgvO.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "NGÀY LẬP",   FillWeight = 140 });
            dgvO.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "TỔNG TIỀN",  FillWeight = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = C_GreenDark }});
            dgvO.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "TRẠNG THÁI", FillWeight = 110 });

            foreach (var o in orders)
                dgvO.Rows.Add(o.MaHD, o.NgayGio, o.TotalAmount.ToString("N0") + " đ", o.TrangThai);

            if (orders.Count == 0)
                dgvO.Rows.Add("—", "Không có đơn hàng nào", "0 đ", "—");

            gridBorder.Controls.Add(dgvO);

            // ── Footer ────────────────────────────────────────────────
            var btnClose = MakeFrmBtn(frm, "ĐÓNG CỬA SỔ", Color.FromArgb(71, 85, 105), Color.White, 570, 545, 130, 38);
            btnClose.Click += (s, e) => frm.Close();
            btnClose.Controls[0].Click += (s, e) => frm.Close();

            frm.ShowDialog(_shell.FindForm());
        }

        private GraphicsPath GetRoundPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ── 6. FORM THÊM / SỬA KHÁCH HÀNG ───────────────────────────
        private void OpenCustomerForm(int? custId)
        {
            var existing = custId.HasValue
                ? _allData.Find(c => c.ID == custId.Value)
                : default;
            bool isEdit = custId.HasValue;

            var frm = new Form
            {
                Text            = isEdit ? "Sửa Thông Tin Khách Hàng" : "Thêm Khách Hàng Mới",
                Size            = new Size(480, 340),
                StartPosition   = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox     = false,
                MinimizeBox     = false,
                BackColor       = Color.White
            };

            var fLabel = new Font("Segoe UI", 10f);
            var fValue = new Font("Segoe UI", 10.5f);

            // Banner
            var banner = new Panel { Location = new Point(0,0), Size = new Size(480, 52), BackColor = C_GreenDark };
            frm.Controls.Add(banner);
            banner.Controls.Add(new Label {
                Text = isEdit ? "✏  Sửa Thông Tin" : "➕  Thêm Khách Hàng",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = Color.White,
                Location = new Point(16, 0), Size = new Size(450, 52),
                TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent
            });

            // Fields
            int y = 68; int lx = 30; int tx = 140; int tw = 300;
            AddFL(frm, "Họ và tên *", fLabel, C_Muted, lx, y + 4);
            var txtName = MakeTxt(frm, existing.Name ?? "", fValue, tx, y, tw);

            y += 48;
            AddFL(frm, "Số điện thoại *", fLabel, C_Muted, lx, y + 4);
            var txtPhone = MakeTxt(frm, existing.Phone ?? "", fValue, tx, y, tw);

            y += 48;
            AddFL(frm, "Địa chỉ", fLabel, C_Muted, lx, y + 4);
            var txtAddr = MakeTxt(frm, existing.Address ?? "", fValue, tx, y, tw);

            // Buttons
            var btnSave = MakeFrmBtn(frm, isEdit ? "💾  Lưu Thay Đổi" : "✅  Lưu", C_GreenBtn, Color.White, 140, 248, 170, 38);
            var btnCancel = MakeFrmBtn(frm, "Hủy", Color.White, C_TextDark, 325, 248, 90, 38, true);

            btnCancel.Click += (s, e) => frm.Close();
            btnCancel.Controls[0].Click += (s, e) => frm.Close();
            btnSave.Click += (s, e) =>
            {
                string name  = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string addr  = txtAddr.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ Tên và Số điện thoại!", "Thiếu thông tin",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool ok = Database.SaveCustomer(custId, name, phone, addr);
                if (ok)
                {
                    MessageBox.Show(isEdit ? "Cập nhật thành công!" : "Đã thêm khách hàng mới!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frm.Close();
                    // Reload trang
                    _shell.NavigateTo(new NavigationArgs { Page = AppPage.Customer });
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra, vui lòng thử lại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            frm.ShowDialog(_host.FindForm());
        }

        // ── HELPERS ───────────────────────────────────────────────────
        private Panel MakeBtn(string text, Color bg, Color fg, int x, int y, int w, int h)
        {
            var pnl = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, Cursor = Cursors.Hand };
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = fg,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnl.Controls.Add(lbl);
            Color hover = ControlPaint.Dark(bg, 0.1f);
            pnl.MouseEnter += (s, e) => pnl.BackColor = hover;
            pnl.MouseLeave += (s, e) => pnl.BackColor = bg;
            lbl.MouseEnter += (s, e) => pnl.BackColor = hover;
            lbl.MouseLeave += (s, e) => pnl.BackColor = bg;
            return pnl;
        }

        private Panel MakeFrmBtn(Form frm, string text, Color bg, Color fg, int x, int y, int w, int h, bool border = false)
        {
            var pnl = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, Cursor = Cursors.Hand };
            frm.Controls.Add(pnl);
            if (border) pnl.Paint += (s, e) => { using var p = new Pen(C_Border, 1.5f); e.Graphics.DrawRectangle(p, 0, 0, w - 1, h - 1); };
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = fg,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnl.Controls.Add(lbl);
            return pnl;
        }

        private void AddFL(Control parent, string text, Font font, Color color, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text, Font = font, ForeColor = color,
                Location = new Point(x, y), AutoSize = true, BackColor = Color.Transparent
            });
        }

        private TextBox MakeTxt(Control parent, string value, Font font, int x, int y, int w)
        {
            var txt = new TextBox
            {
                Text = value, Font = font,
                Location = new Point(x, y), Size = new Size(w, 28),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(txt);
            return txt;
        }
    }
}
