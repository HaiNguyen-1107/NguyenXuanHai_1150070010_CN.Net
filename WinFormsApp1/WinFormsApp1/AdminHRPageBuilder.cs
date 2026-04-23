using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // ═══════════════════════════════════════════════════════════════════════
    //  AdminHRPageBuilder – Quản lý Nhân sự cho Admin
    //  Tab 0: 👥 Quản lý Tài khoản (CRUD + Khóa/Mở + Reset MK + Role)
    //  Tab 1: 📊 Lịch sử Hoạt động  (Hóa đơn, KPI nhân viên)
    // ═══════════════════════════════════════════════════════════════════════
    internal class AdminHRPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;

        // ── Palette ──────────────────────────────────────────────────
        private readonly Color C_Bg         = Color.FromArgb(240, 248, 242);
        private readonly Color C_White      = Color.White;
        private readonly Color C_Green      = Color.FromArgb(34, 120, 72);
        private readonly Color C_GreenDark  = Color.FromArgb(18, 85, 48);
        private readonly Color C_GreenLight = Color.FromArgb(200, 235, 212);
        private readonly Color C_Accent     = Color.FromArgb(46, 160, 98);
        private readonly Color C_TextDark   = Color.FromArgb(28, 35, 30);
        private readonly Color C_TextMuted  = Color.FromArgb(110, 130, 115);
        private readonly Color C_Border     = Color.FromArgb(190, 220, 200);
        private readonly Color C_RowAlt     = Color.FromArgb(245, 252, 247);
        private readonly Color C_Red        = Color.FromArgb(192, 57, 57);
        private readonly Color C_Amber      = Color.FromArgb(210, 140, 30);
        private readonly Color C_Blue       = Color.FromArgb(52, 120, 190);
        private readonly Color C_Purple     = Color.FromArgb(130, 80, 180);

        // ── State ────────────────────────────────────────────────────
        private int   _activeTab = 0;
        private Panel _tabContentPanel;
        private Panel[] _tabBtns = new Panel[2];

        public AdminHRPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.BackColor = C_Bg;
            BuildHeader();
            BuildTabBar();
            BuildTabContentArea();
            ShowTab(0);
        }

        // ═══════════════════════════════════════════════════════════════
        //  HEADER
        // ═══════════════════════════════════════════════════════════════
        private void BuildHeader()
        {
            var hdr = new Panel { Location = new Point(0, 0), Size = new Size(_host.Width, 70), BackColor = Color.Transparent };
            _host.Controls.Add(hdr);
            hdr.Controls.Add(new Label { Text = "👥", Font = new Font("Segoe UI Emoji", 22f), Location = new Point(32, 12), Size = new Size(48, 46), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            hdr.Controls.Add(new Label { Text = "QUẢN LÝ NHÂN SỰ", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(84, 12), Size = new Size(440, 36), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
            hdr.Controls.Add(new Label { Text = "Tài khoản · Phân quyền · Khóa/Mở khóa · Reset mật khẩu · Lịch sử hoạt động", Font = new Font("Segoe UI", 9f), ForeColor = C_TextMuted, Location = new Point(86, 46), Size = new Size(700, 20), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
            _host.Controls.Add(new Panel { Location = new Point(32, 70), Size = new Size(_host.Width - 64, 1), BackColor = C_Border });
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB BAR
        // ═══════════════════════════════════════════════════════════════
        private void BuildTabBar()
        {
            var tabBar = new Panel { Location = new Point(32, 82), Size = new Size(_host.Width - 64, 42), BackColor = Color.Transparent };
            _host.Controls.Add(tabBar);
            string[] labels = { "👥  Quản lý Tài khoản", "📊  Lịch sử Hoạt động" };
            int x = 0;
            for (int i = 0; i < 2; i++)
            {
                int idx = i;
                var tab = MakeTabBtn(tabBar, labels[i], x, idx == 0);
                tab.Click += (s, e) => ShowTab(idx);
                foreach (Control c in tab.Controls) c.Click += (s, e) => ShowTab(idx);
                _tabBtns[i] = tab;
                x += 210;
            }
        }

        private Panel MakeTabBtn(Panel parent, string text, int x, bool active)
        {
            var btn = new Panel { Location = new Point(x, 0), Size = new Size(202, 40), BackColor = active ? C_Green : Color.FromArgb(220, 238, 226), Cursor = Cursors.Hand };
            RoundTop(btn, 10);
            parent.Controls.Add(btn);
            btn.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 9.5f, active ? FontStyle.Bold : FontStyle.Regular), ForeColor = active ? Color.White : C_GreenDark, Size = new Size(202, 40), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand });
            if (!active)
            {
                btn.MouseEnter += (s, e) => { if (btn.BackColor != C_Green) btn.BackColor = Color.FromArgb(195, 228, 210); };
                btn.MouseLeave += (s, e) => { if (btn.BackColor != C_Green) btn.BackColor = Color.FromArgb(220, 238, 226); };
            }
            return btn;
        }

        private void BuildTabContentArea()
        {
            _tabContentPanel = new Panel { Location = new Point(32, 124), Size = new Size(_host.Width - 64, _host.Height - 138), BackColor = C_White };
            RoundBottom(_tabContentPanel, 14);
            _tabContentPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(C_Border, 1.5f);
                e.Graphics.DrawPath(pen, GetRoundPath(new Rectangle(0, 0, _tabContentPanel.Width - 1, _tabContentPanel.Height - 1), 0, 14, 14, 14));
            };
            _host.Controls.Add(_tabContentPanel);
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB SWITCHING
        // ═══════════════════════════════════════════════════════════════
        private void ShowTab(int idx)
        {
            _activeTab = idx;
            for (int i = 0; i < 2; i++)
            {
                bool active = i == idx;
                _tabBtns[i].BackColor = active ? C_Green : Color.FromArgb(220, 238, 226);
                if (_tabBtns[i].Controls.Count > 0)
                {
                    _tabBtns[i].Controls[0].ForeColor = active ? Color.White : C_GreenDark;
                    ((Label)_tabBtns[i].Controls[0]).Font = new Font("Segoe UI", 9.5f, active ? FontStyle.Bold : FontStyle.Regular);
                }
            }
            _tabContentPanel.SuspendLayout();
            var old = new List<Control>(); foreach (Control c in _tabContentPanel.Controls) old.Add(c);
            _tabContentPanel.Controls.Clear(); foreach (Control c in old) c.Dispose();
            switch (idx) { case 0: BuildAccountsTab(); break; case 1: BuildActivityTab(); break; }
            _tabContentPanel.ResumeLayout(true);
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB 0: QUẢN LÝ TÀI KHOẢN
        //  Chức năng: Cấp TK mới, Chỉnh sửa, Khóa/Mở, Reset MK, Role
        // ═══════════════════════════════════════════════════════════════
        private void BuildAccountsTab()
        {
            int W = _tabContentPanel.Width, H = _tabContentPanel.Height;

            // ── Summary cards ──────────────────────────────────────
            var accounts = Database.AdminGetAllAccounts();
            int total = accounts.Count;
            int active = accounts.FindAll(a => a.IsActive).Count;
            int locked = total - active;
            int admins = accounts.FindAll(a => a.Role == "Admin").Count;

            var cardArea = new Panel { Location = new Point(0, 0), Size = new Size(W, 80), BackColor = Color.Transparent };
            _tabContentPanel.Controls.Add(cardArea);

            var cardDefs = new[]
            {
                ("👥", "Tổng tài khoản", total.ToString(), C_Blue),
                ("✅", "Đang hoạt động", active.ToString(), C_Green),
                ("🔒", "Bị khóa", locked.ToString(), C_Red),
                ("👑", "Quản trị viên", admins.ToString(), C_Purple),
            };

            int cW = (W - 100) / 4, cx = 16;
            foreach (var (icon, label, val, clr) in cardDefs)
            {
                var card = new Panel { Location = new Point(cx, 10), Size = new Size(cW, 58), BackColor = C_White };
                MainShellForm.CircleClip(card, 10);
                card.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1); };
                cardArea.Controls.Add(card);
                card.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI Emoji", 13f), Location = new Point(10, 10), Size = new Size(32, 36), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = clr, Location = new Point(46, 4), Size = new Size(cW - 60, 26), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 8f), ForeColor = C_TextMuted, Location = new Point(46, 30), Size = new Size(cW - 60, 20), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
                cx += cW + 20;
            }

            // ── Toolbar ────────────────────────────────────────────
            var toolbar = new Panel { Location = new Point(0, 80), Size = new Size(W, 42), BackColor = Color.Transparent };
            _tabContentPanel.Controls.Add(toolbar);

            var searchBox = new TextBox { Location = new Point(16, 8), Size = new Size(220, 26), Font = new Font("Segoe UI", 9f), PlaceholderText = "🔍  Tìm theo tên, username...", BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(245, 252, 247) };
            toolbar.Controls.Add(searchBox);

            var cmbRole = new ComboBox { Location = new Point(248, 8), Size = new Size(120, 26), Font = new Font("Segoe UI", 8.5f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] { "Tất cả", "Admin", "Staff" });
            cmbRole.SelectedIndex = 0;
            toolbar.Controls.Add(cmbRole);

            var cmbStatus = new ComboBox { Location = new Point(380, 8), Size = new Size(130, 26), Font = new Font("Segoe UI", 8.5f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Tất cả", "Hoạt động", "Bị khóa" });
            cmbStatus.SelectedIndex = 0;
            toolbar.Controls.Add(cmbStatus);

            var btnAdd = MakeGreenBtn("➕  Cấp tài khoản mới", new Point(W - 200, 8), new Size(184, 28), () => ShowAccountDialog(-1));
            toolbar.Controls.Add(btnAdd);

            toolbar.Controls.Add(new Panel { Location = new Point(0, 40), Size = new Size(W, 1), BackColor = C_Border });

            // ── Grid header ────────────────────────────────────────
            int[] colW = { (int)(W*0.05), (int)(W*0.12), (int)(W*0.18), (int)(W*0.09), (int)(W*0.10), (int)(W*0.15), (int)(W*0.09), (int)(W*0.22) };
            string[] colNames = { "#", "Username", "Họ tên", "Quyền", "Trạng thái", "Email", "Hóa đơn", "Thao tác" };
            var hdr = new Panel { Location = new Point(0, 122), Size = new Size(W, 32), BackColor = C_GreenLight };
            _tabContentPanel.Controls.Add(hdr);
            DrawGridHeader(hdr, colNames, colW, W);

            // ── Rows ───────────────────────────────────────────────
            var scroll = new Panel { Location = new Point(0, 154), Size = new Size(W, H - 158), AutoScroll = true, BackColor = Color.Transparent };
            _tabContentPanel.Controls.Add(scroll);

            if (accounts.Count == 0)
                scroll.Controls.Add(EmptyLabel("📭  Chưa có tài khoản nào", W));

            int ry = 0;
            for (int i = 0; i < accounts.Count; i++)
            {
                var a = accounts[i];
                var row = new Panel
                {
                    Location = new Point(0, ry), Size = new Size(W - 20, 48),
                    BackColor = i % 2 == 0 ? Color.White : C_RowAlt,
                    Tag = (a.AccountID, a.Username, a.FullName, a.Role, a.IsActive)
                };
                scroll.Controls.Add(row);
                row.Controls.Add(new Panel { Location = new Point(0, 47), Size = new Size(W, 1), BackColor = C_Border });

                int x = 0;
                AddRowLabel(row, $"{a.AccountID}", x, colW[0], C_TextMuted); x += colW[0];
                AddRowLabel(row, a.Username, x, colW[1], C_Blue, true); x += colW[1];
                AddRowLabel(row, a.FullName, x, colW[2], C_TextDark, true); x += colW[2];

                // Role badge
                DrawRoleBadge(row, a.Role, x, colW[3]); x += colW[3];

                // Status badge
                DrawStatusBadge(row, a.IsActive, x, colW[4]); x += colW[4];

                AddRowLabel(row, a.Email, x, colW[5], C_TextMuted); x += colW[5];
                AddRowLabel(row, $"{a.InvoiceCount} đơn", x, colW[6], C_TextMuted); x += colW[6];

                // ── Action buttons ────────────────────────────────
                int bx = x + 2;
                int captId = a.AccountID; string captUser = a.Username; string captName = a.FullName;
                string captRole = a.Role; bool captActive = a.IsActive;

                // Sửa thông tin
                var btnEdit = MakeSmallBtn("✏️", new Point(bx, 10), C_Accent, 28, "Sửa thông tin", () => ShowAccountDialog(captId));
                row.Controls.Add(btnEdit);

                // Khóa / Mở khóa
                var btnLock = MakeSmallBtn(captActive ? "🔒" : "🔓", new Point(bx + 32, 10), captActive ? C_Amber : C_Green, 28, captActive ? "Khóa TK" : "Mở khóa TK", () =>
                {
                    string action = captActive ? "KHÓA" : "MỞ KHÓA";
                    if (MessageBox.Show($"{action} tài khoản '{captUser}' ({captName})?\n\n→ {(captActive ? "Nhân viên sẽ không thể đăng nhập" : "Nhân viên có thể đăng nhập lại")}", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (Database.AdminToggleAccountStatus(captId))
                        { MessageBox.Show($"✅ Đã {action.ToLower()} tài khoản!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information); ShowTab(0); }
                    }
                });
                row.Controls.Add(btnLock);

                // Reset mật khẩu
                var btnReset = MakeSmallBtn("🔑", new Point(bx + 64, 10), C_Red, 28, "Reset mật khẩu", () => ShowResetPasswordDialog(captId, captUser, captName));
                row.Controls.Add(btnReset);

                // Xem lịch sử
                var btnHistory = MakeSmallBtn("📊", new Point(bx + 96, 10), C_Blue, 28, "Lịch sử HĐ", () => ShowStaffHistoryDialog(captId, captName));
                row.Controls.Add(btnHistory);

                ry += 48;
            }

            // Filter
            Action filter = () =>
            {
                string q = searchBox.Text.Trim().ToLower();
                string role = (string)cmbRole.SelectedItem;
                string status = (string)cmbStatus.SelectedItem;
                foreach (Control row in scroll.Controls)
                    if (row.Tag is (int id, string user, string name, string r, bool act))
                    {
                        bool show = (string.IsNullOrEmpty(q) || user.ToLower().Contains(q) || name.ToLower().Contains(q))
                                 && (role == "Tất cả" || r == role)
                                 && (status == "Tất cả" || (status == "Hoạt động" && act) || (status == "Bị khóa" && !act));
                        row.Visible = show;
                    }
            };
            searchBox.TextChanged += (s, e) => filter();
            cmbRole.SelectedIndexChanged += (s, e) => filter();
            cmbStatus.SelectedIndexChanged += (s, e) => filter();
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB 1: LỊCH SỬ HOẠT ĐỘNG (KPI)
        //  Chức năng: Xem NV đã thực hiện bao nhiêu hóa đơn
        //  Ghi chú: Link từ bảng Invoices
        // ═══════════════════════════════════════════════════════════════
        private void BuildActivityTab()
        {
            int W = _tabContentPanel.Width, H = _tabContentPanel.Height;

            _tabContentPanel.Controls.Add(new Label { Text = "📊  TỔNG QUAN HIỆU SUẤT NHÂN VIÊN", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(16, 12), Size = new Size(500, 28), BackColor = Color.Transparent });
            _tabContentPanel.Controls.Add(new Label { Text = "Dựa trên số hóa đơn đã thực hiện · Hỗ trợ đánh giá KPI", Font = new Font("Segoe UI", 8.5f), ForeColor = C_TextMuted, Location = new Point(16, 38), Size = new Size(600, 18), BackColor = Color.Transparent });

            // Grid header
            int[] colW = { 44, 110, 180, 80, 100, 120, 130 };
            string[] colNames = { "#", "Username", "Họ tên", "Quyền", "Số hóa đơn", "Doanh thu", "Thao tác" };
            var hdr = new Panel { Location = new Point(0, 60), Size = new Size(W, 32), BackColor = C_GreenLight };
            _tabContentPanel.Controls.Add(hdr);
            DrawGridHeader(hdr, colNames, colW, W);

            var scroll = new Panel { Location = new Point(0, 92), Size = new Size(W, H - 96), AutoScroll = true, BackColor = Color.Transparent };
            _tabContentPanel.Controls.Add(scroll);

            var staffStats = Database.AdminGetStaffStats();

            if (staffStats.Count == 0)
                scroll.Controls.Add(EmptyLabel("📭  Chưa có dữ liệu hoạt động", W));

            int ry = 0;
            for (int i = 0; i < staffStats.Count; i++)
            {
                var s = staffStats[i];
                var row = new Panel { Location = new Point(0, ry), Size = new Size(W - 20, 48), BackColor = i % 2 == 0 ? Color.White : C_RowAlt };
                scroll.Controls.Add(row);
                row.Controls.Add(new Panel { Location = new Point(0, 47), Size = new Size(W, 1), BackColor = C_Border });

                int x = 0;
                AddRowLabel(row, $"{i + 1}", x, colW[0], C_TextMuted); x += colW[0];
                AddRowLabel(row, s.Username, x, colW[1], C_Blue, true); x += colW[1];
                AddRowLabel(row, s.FullName, x, colW[2], C_TextDark, true); x += colW[2];
                DrawRoleBadge(row, s.Role, x, colW[3]); x += colW[3];

                // Hóa đơn count with color intensity
                Color invClr = s.InvoiceCount == 0 ? C_Red : s.InvoiceCount < 5 ? C_Amber : C_Green;
                AddRowLabel(row, $"{s.InvoiceCount} đơn", x, colW[4], invClr, true); x += colW[4];

                // Doanh thu
                string rev = s.TotalRevenue.ToString("N0") + " VND";
                AddRowLabel(row, rev, x, colW[5], C_Green, true); x += colW[5];

                // Chi tiết
                int captId = s.AccountID; string captName = s.FullName;
                var btnDetail = MakeSmallBtn("👁", new Point(x + 6, 10), C_Blue, 28, "Xem chi tiết", () => ShowStaffHistoryDialog(captId, captName));
                row.Controls.Add(btnDetail);

                ry += 48;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  DIALOG: Cấp / Sửa tài khoản
        // ═══════════════════════════════════════════════════════════════
        private void ShowAccountDialog(int accountId)
        {
            bool isEdit = accountId > 0;
            var detail = isEdit ? Database.AdminGetAccountDetail(accountId) : (Username: "", FullName: "", Role: "Staff", Email: "");

            var dlg = new Form
            {
                Text = isEdit ? "✏️ Sửa thông tin nhân viên" : "➕ Cấp tài khoản mới",
                Size = new Size(460, isEdit ? 380 : 440),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false,
                BackColor = Color.FromArgb(245, 252, 247), Font = new Font("Segoe UI", 9.5f)
            };

            int y = 16;
            dlg.Controls.Add(new Label { Text = isEdit ? "Chỉnh sửa thông tin" : "Cấp tài khoản nhân viên mới", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(20, y), Size = new Size(400, 28), BackColor = Color.Transparent });
            y += 38;

            Func<string, string, TextBox> addF = (lbl, val) =>
            {
                dlg.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextDark, Location = new Point(20, y), Size = new Size(400, 18), BackColor = Color.Transparent });
                var t = new TextBox { Location = new Point(20, y + 20), Size = new Size(400, 26), Font = new Font("Segoe UI", 9.5f), Text = val, BorderStyle = BorderStyle.FixedSingle };
                dlg.Controls.Add(t); y += 50; return t;
            };

            TextBox txtUsername = null, txtPassword = null;

            if (!isEdit)
            {
                txtUsername = addF("Tên đăng nhập (Username) *", "");
                txtPassword = addF("Mật khẩu mặc định *", "123456");
            }

            var txtFullName = addF("Họ tên nhân viên *", detail.FullName);
            var txtEmail = addF("Email", detail.Email);

            // Role selector
            dlg.Controls.Add(new Label { Text = "Quyền hạn (Role)", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextDark, Location = new Point(20, y), Size = new Size(400, 18), BackColor = Color.Transparent });
            var cmbRole = new ComboBox { Location = new Point(20, y + 20), Size = new Size(200, 26), Font = new Font("Segoe UI", 9.5f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });
            cmbRole.SelectedItem = detail.Role;
            dlg.Controls.Add(cmbRole);
            y += 50;

            if (!isEdit)
            {
                dlg.Controls.Add(new Label { Text = "⚠ Nhân viên sẽ dùng Username & Mật khẩu trên để đăng nhập", Font = new Font("Segoe UI", 8f), ForeColor = C_Amber, Location = new Point(20, y), Size = new Size(400, 16), BackColor = Color.Transparent });
                y += 20;
            }

            var btnSave = MakeGreenBtnCtrl("💾 Lưu", new Point(20, y + 4), new Size(140, 36));
            dlg.Controls.Add(btnSave);
            var btnCancel = new Button { Text = "Hủy", Location = new Point(175, y + 4), Size = new Size(80, 36), Font = new Font("Segoe UI", 9f), BackColor = Color.FromArgb(220, 220, 220), FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);

            btnSave.Click += (s, e) =>
            {
                string fullName = txtFullName.Text.Trim();
                if (string.IsNullOrWhiteSpace(fullName)) { MessageBox.Show("Họ tên không được trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                string role = (string)cmbRole.SelectedItem;
                string email = txtEmail.Text.Trim();

                if (isEdit)
                {
                    if (Database.AdminUpdateAccount(accountId, fullName, role, email))
                    { MessageBox.Show("✅ Cập nhật thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); ShowTab(0); }
                    else MessageBox.Show("Lưu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    string username = txtUsername.Text.Trim();
                    string password = txtPassword.Text.Trim();
                    if (string.IsNullOrWhiteSpace(username)) { MessageBox.Show("Username không được trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    if (string.IsNullOrWhiteSpace(password)) { MessageBox.Show("Mật khẩu không được trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                    if (Database.AdminCreateAccount(username, password, fullName, role, email))
                    { MessageBox.Show($"✅ Tạo tài khoản '{username}' thành công!\nMật khẩu: {password}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); ShowTab(0); }
                    else MessageBox.Show("Tạo thất bại! Username có thể đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.ShowDialog(_shell);
        }

        // ═══════════════════════════════════════════════════════════════
        //  DIALOG: Reset mật khẩu
        // ═══════════════════════════════════════════════════════════════
        private void ShowResetPasswordDialog(int accountId, string username, string fullName)
        {
            var dlg = new Form
            {
                Text = $"🔑 Reset mật khẩu: {username}",
                Size = new Size(400, 240), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                BackColor = Color.FromArgb(245, 252, 247), Font = new Font("Segoe UI", 9.5f)
            };

            dlg.Controls.Add(new Label { Text = $"Reset mật khẩu cho: {fullName}", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(20, 14), Size = new Size(340, 26), BackColor = Color.Transparent });
            dlg.Controls.Add(new Label { Text = $"Username: {username}", Font = new Font("Segoe UI", 9.5f), ForeColor = C_Blue, Location = new Point(20, 44), Size = new Size(340, 20), BackColor = Color.Transparent });

            dlg.Controls.Add(new Label { Text = "Mật khẩu mới:", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = C_TextDark, Location = new Point(20, 76), Size = new Size(340, 20), BackColor = Color.Transparent });
            var txtNewPwd = new TextBox { Location = new Point(20, 98), Size = new Size(340, 28), Font = new Font("Segoe UI", 10f), Text = "123456", BorderStyle = BorderStyle.FixedSingle };
            dlg.Controls.Add(txtNewPwd);

            dlg.Controls.Add(new Label { Text = "⚠ Nhân viên sẽ dùng mật khẩu mới này để đăng nhập", Font = new Font("Segoe UI", 8f), ForeColor = C_Amber, Location = new Point(20, 132), Size = new Size(340, 18), BackColor = Color.Transparent });

            var btnSave = MakeGreenBtnCtrl("🔑 Đặt lại MK", new Point(20, 160), new Size(150, 36));
            dlg.Controls.Add(btnSave);
            btnSave.Click += (s, e) =>
            {
                string newPwd = txtNewPwd.Text.Trim();
                if (string.IsNullOrWhiteSpace(newPwd)) { MessageBox.Show("Mật khẩu không được trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (Database.AdminResetPassword(accountId, newPwd))
                { MessageBox.Show($"✅ Đã reset mật khẩu!\nMật khẩu mới: {newPwd}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); }
                else MessageBox.Show("Thao tác thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            var btnCancel = new Button { Text = "Hủy", Location = new Point(185, 160), Size = new Size(80, 36), Font = new Font("Segoe UI", 9f), BackColor = Color.FromArgb(220, 220, 220), FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);

            dlg.ShowDialog(_shell);
        }

        // ═══════════════════════════════════════════════════════════════
        //  DIALOG: Lịch sử hoạt động nhân viên
        // ═══════════════════════════════════════════════════════════════
        private void ShowStaffHistoryDialog(int accountId, string fullName)
        {
            var invoices = Database.AdminGetStaffInvoices(accountId);
            var dlg = new Form
            {
                Text = $"📊 Lịch sử: {fullName}",
                Size = new Size(600, 440), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                BackColor = Color.FromArgb(245, 252, 247), Font = new Font("Segoe UI", 9.5f)
            };

            long totalRev = 0; foreach (var inv in invoices) totalRev += inv.Amount;

            dlg.Controls.Add(new Label { Text = $"📊  {fullName}", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(16, 12), Size = new Size(540, 26), BackColor = Color.Transparent });
            dlg.Controls.Add(new Label { Text = $"Tổng: {invoices.Count} hóa đơn  ·  Doanh thu: {totalRev.ToString("N0")} VND", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = C_Green, Location = new Point(16, 40), Size = new Size(540, 22), BackColor = Color.Transparent });

            // Grid header
            int[] cW = { 80, 120, 120, 80, 120 };
            string[] cN = { "Mã HĐ", "Ngày", "Khách hàng", "SP", "Tổng tiền" };
            var hdr = new Panel { Location = new Point(16, 68), Size = new Size(550, 28), BackColor = C_GreenLight };
            dlg.Controls.Add(hdr);
            DrawGridHeader(hdr, cN, cW, 550);

            var scroll = new Panel { Location = new Point(16, 98), Size = new Size(550, 280), AutoScroll = true, BackColor = Color.White };
            scroll.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); e.Graphics.DrawRectangle(pen, 0, 0, scroll.Width - 1, scroll.Height - 1); };
            dlg.Controls.Add(scroll);

            if (invoices.Count == 0)
                scroll.Controls.Add(new Label { Text = "(Chưa có hóa đơn nào)", Font = new Font("Segoe UI", 10f), ForeColor = C_TextMuted, Location = new Point(10, 20), Size = new Size(500, 30), BackColor = Color.Transparent });

            for (int i = 0; i < invoices.Count; i++)
            {
                var inv = invoices[i];
                var row = new Panel { Location = new Point(0, i * 36), Size = new Size(546, 34), BackColor = i % 2 == 0 ? Color.White : C_RowAlt };
                scroll.Controls.Add(row);
                int x = 0;
                AddRowLabel(row, $"HD{inv.InvoiceID:D3}", x, cW[0], C_Blue, true); x += cW[0];
                AddRowLabel(row, inv.Date, x, cW[1], C_TextMuted); x += cW[1];
                AddRowLabel(row, inv.Customer, x, cW[2], C_TextDark); x += cW[2];
                AddRowLabel(row, $"{inv.ItemCount} SP", x, cW[3], C_TextMuted); x += cW[3];
                string amtStr = inv.Amount.ToString("N0") + " VND";
                AddRowLabel(row, amtStr, x, cW[4], C_Green, true);
            }

            var btnClose = MakeGreenBtnCtrl("Đóng", new Point(16, 388), new Size(100, 32));
            dlg.Controls.Add(btnClose); btnClose.Click += (s, e) => dlg.Close();

            dlg.ShowDialog(_shell);
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════
        private void DrawGridHeader(Panel hdr, string[] names, int[] widths, int totalW)
        {
            int x = 0;
            for (int i = 0; i < names.Length; i++)
            {
                hdr.Controls.Add(new Label { Text = names[i], Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(x + 8, 0), Size = new Size(widths[i] - 8, hdr.Height), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
                x += widths[i];
            }
        }

        private void AddRowLabel(Panel row, string text, int x, int w, Color color, bool bold = false)
        {
            row.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 8.5f, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = color, Location = new Point(x + 8, 0), Size = new Size(w - 8, row.Height), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
        }

        private void DrawRoleBadge(Panel row, string role, int x, int w)
        {
            bool isAdmin = role == "Admin";
            Color bg = isAdmin ? Color.FromArgb(236, 224, 248) : Color.FromArgb(220, 238, 226);
            Color fg = isAdmin ? C_Purple : C_Green;
            var badge = new Panel { Location = new Point(x + 4, row.Height / 2 - 11), Size = new Size(w - 10, 22), BackColor = bg };
            MainShellForm.CircleClip(badge, 8);
            badge.Controls.Add(new Label { Text = isAdmin ? "👑 Admin" : "👤 Staff", Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = fg, Size = new Size(w - 10, 22), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            row.Controls.Add(badge);
        }

        private void DrawStatusBadge(Panel row, bool isActive, int x, int w)
        {
            Color bg = isActive ? Color.FromArgb(214, 243, 224) : Color.FromArgb(255, 230, 230);
            Color fg = isActive ? C_Green : C_Red;
            var badge = new Panel { Location = new Point(x + 4, row.Height / 2 - 11), Size = new Size(w - 10, 22), BackColor = bg };
            MainShellForm.CircleClip(badge, 8);
            badge.Controls.Add(new Label { Text = isActive ? "✅ Active" : "🔒 Locked", Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = fg, Size = new Size(w - 10, 22), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            row.Controls.Add(badge);
        }

        private Panel MakeGreenBtn(string text, Point loc, Size sz, Action onClick)
        {
            var btn = new Panel { Location = loc, Size = sz, BackColor = C_Green, Cursor = Cursors.Hand };
            MainShellForm.CircleClip(btn, 7);
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.White, Size = sz, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btn.Controls.Add(lbl);

            EventHandler handler = (s, e) => onClick?.Invoke();
            btn.Click += handler;
            lbl.Click += handler;

            btn.MouseEnter += (s, e) => btn.BackColor = C_GreenDark;
            btn.MouseLeave += (s, e) => btn.BackColor = C_Green;
            lbl.MouseEnter += (s, e) => btn.BackColor = C_GreenDark;
            lbl.MouseLeave += (s, e) => btn.BackColor = C_Green;
            return btn;
        }

        private Button MakeGreenBtnCtrl(string text, Point loc, Size sz)
        {
            var b = new Button { Text = text, Location = loc, Size = sz, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), BackColor = C_Green, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }

        private Panel MakeSmallBtn(string icon, Point loc, Color bg, int size, string tooltip, Action onClick)
        {
            var btn = new Panel { Location = loc, Size = new Size(size, size), BackColor = bg, Cursor = Cursors.Hand };
            MainShellForm.CircleClip(btn, size / 2);
            var lbl = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 8.5f), ForeColor = Color.White, Size = new Size(size, size), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btn.Controls.Add(lbl);

            EventHandler handler = (s, e) => onClick?.Invoke();
            btn.Click += handler;
            lbl.Click += handler;

            Color hover = ControlPaint.Dark(bg, 0.15f);
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = bg;
            lbl.MouseEnter += (s, e) => btn.BackColor = hover;
            lbl.MouseLeave += (s, e) => btn.BackColor = bg;
            if (!string.IsNullOrEmpty(tooltip))
            {
                var tip = new ToolTip();
                tip.SetToolTip(btn, tooltip);
                tip.SetToolTip(lbl, tooltip);
            }
            return btn;
        }

        private Label EmptyLabel(string text, int W) => new Label { Text = text, Font = new Font("Segoe UI", 10.5f), ForeColor = C_TextMuted, Location = new Point(0, 30), Size = new Size(W - 40, 40), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };

        private static void RoundTop(Control c, int r) { if (c.Width <= 0 || c.Height <= 0) return; c.Region = new Region(GetRoundPath(new Rectangle(0, 0, c.Width, c.Height), r, r, 0, 0)); }
        private static void RoundBottom(Control c, int r) { if (c.Width <= 0 || c.Height <= 0) return; c.Region = new Region(GetRoundPath(new Rectangle(0, 0, c.Width, c.Height), 0, 0, r, r)); }

        private static GraphicsPath GetRoundPath(Rectangle r, int tlR, int trR, int brR, int blR)
        {
            var p = new GraphicsPath();
            if (tlR > 0) p.AddArc(r.X, r.Y, tlR * 2, tlR * 2, 180, 90); else p.AddLine(r.X, r.Y, r.X, r.Y);
            if (trR > 0) p.AddArc(r.Right - trR * 2, r.Y, trR * 2, trR * 2, 270, 90); else p.AddLine(r.Right, r.Y, r.Right, r.Y);
            if (brR > 0) p.AddArc(r.Right - brR * 2, r.Bottom - brR * 2, brR * 2, brR * 2, 0, 90); else p.AddLine(r.Right, r.Bottom, r.Right, r.Bottom);
            if (blR > 0) p.AddArc(r.X, r.Bottom - blR * 2, blR * 2, blR * 2, 90, 90); else p.AddLine(r.X, r.Bottom, r.X, r.Bottom);
            p.CloseFigure(); return p;
        }
    }
}
