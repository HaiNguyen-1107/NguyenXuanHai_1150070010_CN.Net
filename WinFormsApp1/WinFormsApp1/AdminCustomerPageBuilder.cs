using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // ═══════════════════════════════════════════════════════════════════════
    //  AdminCustomerPageBuilder – Quản lý Khách hàng cho Admin
    // ═══════════════════════════════════════════════════════════════════════
    internal class AdminCustomerPageBuilder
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

        private Panel _contentPanel;

        public AdminCustomerPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.BackColor = C_Bg;
            BuildHeader();
            BuildContentArea();
            BuildCustomerTab();
        }

        // ═══════════════════════════════════════════════════════════════
        //  HEADER
        // ═══════════════════════════════════════════════════════════════
        private void BuildHeader()
        {
            var hdr = new Panel { Location = new Point(0, 0), Size = new Size(_host.Width, 70), BackColor = Color.Transparent };
            _host.Controls.Add(hdr);
            hdr.Controls.Add(new Label { Text = "🤝", Font = new Font("Segoe UI Emoji", 22f), Location = new Point(32, 12), Size = new Size(48, 46), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            hdr.Controls.Add(new Label { Text = "QUẢN LÝ KHÁCH HÀNG", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(84, 12), Size = new Size(440, 36), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
            hdr.Controls.Add(new Label { Text = "Tra cứu, phân loại hạng thành viên · Lịch sử mua hàng · Thống kê chi tiêu", Font = new Font("Segoe UI", 9f), ForeColor = C_TextMuted, Location = new Point(86, 46), Size = new Size(700, 20), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
            _host.Controls.Add(new Panel { Location = new Point(32, 70), Size = new Size(_host.Width - 64, 1), BackColor = C_Border });
        }

        private void BuildContentArea()
        {
            _contentPanel = new Panel { Location = new Point(32, 90), Size = new Size(_host.Width - 64, _host.Height - 110), BackColor = C_White };
            _contentPanel.SuspendLayout();
            RoundPanel(_contentPanel, 14);
            _contentPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(C_Border, 1.5f);
                e.Graphics.DrawPath(pen, GetRoundPath(new Rectangle(0, 0, _contentPanel.Width - 1, _contentPanel.Height - 1), 14, 14, 14, 14));
            };
            _host.Controls.Add(_contentPanel);
            _contentPanel.ResumeLayout();
        }

        private void BuildCustomerTab()
        {
            int W = _contentPanel.Width, H = _contentPanel.Height;

            // Dữ liệu
            var data = Database.AdminGetCustomers();
            int total = data.Count;
            int vips = data.Count(c => c.Rank != "Thành viên");
            long totalRevenue = data.Sum(c => c.TotalSpent);

            // ── Summary cards ──────────────────────────────────────
            var cardArea = new Panel { Location = new Point(0, 0), Size = new Size(W, 80), BackColor = Color.Transparent };
            _contentPanel.Controls.Add(cardArea);

            var cardDefs = new[]
            {
                ("🤝", "Tổng khách hàng", total.ToString(), C_Blue),
                ("👑", "Khách VIP", vips.ToString(), C_Purple),
                ("💰", "Doanh thu tích lũy", FormatMoney(totalRevenue), C_Green),
            };

            int cW = (W - 44) / 3, cx = 12;
            foreach (var (icon, label, val, clr) in cardDefs)
            {
                var card = new Panel { Location = new Point(cx, 16), Size = new Size(cW, 62), BackColor = C_White };
                RoundPanel(card, 10);
                card.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1); };
                cardArea.Controls.Add(card);
                card.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI Emoji", 14f), Location = new Point(8, 10), Size = new Size(36, 40), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = clr, Location = new Point(46, 6), Size = new Size(cW - 52, 28), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 8f), ForeColor = C_TextMuted, Location = new Point(48, 34), Size = new Size(cW - 55, 20), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });
                cx += cW + 10;
            }

            // ── Toolbar ────────────────────────────────────────────
            var toolbar = new Panel { Location = new Point(0, 86), Size = new Size(W, 42), BackColor = Color.Transparent };
            _contentPanel.Controls.Add(toolbar);

            var searchBox = new TextBox { Location = new Point(16, 8), Size = new Size(240, 26), Font = new Font("Segoe UI", 9f), PlaceholderText = "🔍  Tìm SDT, Tên khách hàng...", BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(245, 252, 247) };
            toolbar.Controls.Add(searchBox);

            var cmbRank = new ComboBox { Location = new Point(270, 8), Size = new Size(160, 26), Font = new Font("Segoe UI", 8.5f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRank.Items.AddRange(new object[] { "Tất cả hạng", "Thành viên", "Hạng Đồng", "Hạng Bạc", "Hạng Vàng", "Nhóm Ưu Tiên" });
            cmbRank.SelectedIndex = 0;
            toolbar.Controls.Add(cmbRank);

            var cmbSort = new ComboBox { Location = new Point(445, 8), Size = new Size(180, 26), Font = new Font("Segoe UI", 8.5f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSort.Items.AddRange(new object[] { "Mua nhiều nhất", "Tổng chi tiêu cao nhất", "ID Mới nhất" });
            cmbSort.SelectedIndex = 1;
            toolbar.Controls.Add(cmbSort);

            toolbar.Controls.Add(new Panel { Location = new Point(0, 40), Size = new Size(W, 1), BackColor = C_Border });

            // ── Grid header ────────────────────────────────────────
            int[] colW = { (int)(W*0.04), (int)(W*0.18), (int)(W*0.11), (int)(W*0.20), (int)(W*0.08), (int)(W*0.12), (int)(W*0.13), (int)(W*0.14) };
            string[] colNames = { "ID", "Họ tên", "Số điện thoại", "Địa chỉ", "Số đơn", "Tổng chi tiêu", "Hạng", "Thao tác" };
            var hdr = new Panel { Location = new Point(0, 128), Size = new Size(W, 32), BackColor = C_GreenLight };
            _contentPanel.Controls.Add(hdr);
            DrawGridHeader(hdr, colNames, colW, W);

            // ── Rows ───────────────────────────────────────────────
            var scroll = new Panel { Location = new Point(0, 160), Size = new Size(W, H - 164), AutoScroll = true, BackColor = Color.Transparent };
            _contentPanel.Controls.Add(scroll);

            if (data.Count == 0)
                scroll.Controls.Add(EmptyLabel("📭  Chưa có khách hàng", W));

            Action renderRows = null;
            renderRows = () =>
            {
                scroll.SuspendLayout();
                var old = scroll.Controls.Cast<Control>().ToList();
                scroll.Controls.Clear();
                foreach (Control c in old) c.Dispose();

                string q = searchBox.Text.Trim().ToLower();
                string rankSort = cmbRank.SelectedItem.ToString();
                int sortIdx = cmbSort.SelectedIndex;

                var filtered = data.Where(d => 
                    (string.IsNullOrEmpty(q) || d.Name.ToLower().Contains(q) || d.Phone.Contains(q)) &&
                    (rankSort == "Tất cả hạng" || 
                     (rankSort == "Nhóm Ưu Tiên" && d.Rank != "Thành viên") || 
                     d.Rank == rankSort)
                ).ToList();

                if (sortIdx == 0) filtered = filtered.OrderByDescending(d => d.InvoiceCount).ToList();
                else if (sortIdx == 1) filtered = filtered.OrderByDescending(d => d.TotalSpent).ToList();
                else if (sortIdx == 2) filtered = filtered.OrderByDescending(d => d.ID).ToList();

                if (filtered.Count == 0) { scroll.Controls.Add(EmptyLabel("Không tìm thấy kết quả", W)); scroll.ResumeLayout(); return; }

                int ry = 0;
                for (int i = 0; i < filtered.Count; i++)
                {
                    var a = filtered[i];
                    var row = new Panel { Location = new Point(0, ry), Size = new Size(W - 20, 48), BackColor = i % 2 == 0 ? Color.White : C_RowAlt };
                    scroll.Controls.Add(row);
                    row.Controls.Add(new Panel { Location = new Point(0, 47), Size = new Size(W, 1), BackColor = C_Border });

                    int x = 0;
                    AddRowLabel(row, $"{a.ID}", x, colW[0], C_TextMuted); x += colW[0];
                    AddRowLabel(row, a.Name, x, colW[1], C_Blue, true); x += colW[1];
                    AddRowLabel(row, a.Phone, x, colW[2], C_TextDark, true); x += colW[2];
                    AddRowLabel(row, string.IsNullOrWhiteSpace(a.Address)? "—": a.Address, x, colW[3], C_TextMuted); x += colW[3];
                    AddRowLabel(row, $"{a.InvoiceCount} đơn", x, colW[4], C_TextDark); x += colW[4];
                    AddRowLabel(row, FormatMoney(a.TotalSpent), x, colW[5], C_Green, true); x += colW[5];
                    DrawRankBadge(row, a.Rank, x, colW[6]); x += colW[6];

                    // ── Action buttons ────────────────────────────────
                    int bx = x + 4;
                    int captId = a.ID; string captName = a.Name; string captPhone = a.Phone; string captAddr = a.Address;

                    // Sửa thông tin
                    var btnEdit = MakeSmallBtn("✏️", new Point(bx, 10), C_Accent, 28, "Sửa thông tin", () =>
                    {
                        if (ShowEditCustomerDialog(captId, captName, captPhone, captAddr))
                        {
                            data = Database.AdminGetCustomers();
                            renderRows();
                        }
                    });
                    row.Controls.Add(btnEdit);

                    // Hóa đơn
                    var btnHistory = MakeSmallBtn("📊", new Point(bx + 34, 10), C_Blue, 28, "Lịch sử mua hàng", () => ShowCustomerHistoryDialog(captId, captName));
                    row.Controls.Add(btnHistory);

                    // Xóa (Gộp)
                    var btnTrash = MakeSmallBtn("🗑️", new Point(bx + 68, 10), C_Red, 28, "Xóa (nếu trùng)", () => 
                    {
                        if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{captName}' (ID:{captId})?\n\nChỉ có thể xóa khách hàng chưa từng mua hàng.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            if (Database.AdminDeleteCustomer(captId))
                            {
                                MessageBox.Show("Đã xóa khách hàng!");
                                data = Database.AdminGetCustomers();
                                renderRows();
                            }
                            else MessageBox.Show("Không thể xóa lúc này, khách đã có dữ liệu hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    });
                    row.Controls.Add(btnTrash);

                    ry += 48;
                }
                scroll.ResumeLayout(true);
            };

            renderRows();

            searchBox.TextChanged += (s, e) => renderRows();
            cmbRank.SelectedIndexChanged += (s, e) => renderRows();
            cmbSort.SelectedIndexChanged += (s, e) => renderRows();
        }

        // ═══════════════════════════════════════════════════════════════
        //  DIALOGS
        // ═══════════════════════════════════════════════════════════════
        private bool ShowEditCustomerDialog(int id, string name, string phone, string address)
        {
            bool ok = false;
            var dlg = new Form
            {
                Text = "Cập nhật Khách Hàng",
                Size = new Size(400, 320), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                BackColor = Color.FromArgb(245, 252, 247), Font = new Font("Segoe UI", 9.5f)
            };

            int y = 16;
            dlg.Controls.Add(new Label { Text = "Sửa thông tin khách hàng", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(20, y), Size = new Size(340, 26), BackColor = Color.Transparent });
            y += 36;
            dlg.Controls.Add(new Label { Text = $"Tên KH: {name}", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = C_TextDark, Location = new Point(20, y), Size = new Size(340, 22), BackColor = Color.Transparent });
            y += 36;

            dlg.Controls.Add(new Label { Text = "Số điện thoại:", Font = new Font("Segoe UI", 9f), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(340, 18), BackColor = Color.Transparent });
            var txtPhone = new TextBox { Location = new Point(20, y + 20), Size = new Size(340, 26), Text = phone, BorderStyle = BorderStyle.FixedSingle };
            dlg.Controls.Add(txtPhone);
            y += 56;

            dlg.Controls.Add(new Label { Text = "Địa chỉ:", Font = new Font("Segoe UI", 9f), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(340, 18), BackColor = Color.Transparent });
            var txtAddr = new TextBox { Location = new Point(20, y + 20), Size = new Size(340, 26), Text = address, BorderStyle = BorderStyle.FixedSingle };
            dlg.Controls.Add(txtAddr);
            y += 56;

            var btnSave = MakeGreenBtnCtrl("💾 Lưu thay đổi", new Point(20, y), new Size(130, 36));
            dlg.Controls.Add(btnSave);
            btnSave.Click += (s, e) =>
            {
                if (Database.AdminUpdateCustomer(id, txtPhone.Text.Trim(), txtAddr.Text.Trim()))
                {
                    ok = true; dlg.Close();
                } else MessageBox.Show("Cập nhật thất bại!", "Lỗi");
            };

            var btnCancel = new Button { Text = "Hủy", Location = new Point(160, y), Size = new Size(80, 36), BackColor = Color.FromArgb(220, 220, 220), FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);

            dlg.ShowDialog(_shell);
            return ok;
        }

        private void ShowCustomerHistoryDialog(int customerId, string name)
        {
            var invoices = Database.AdminGetCustomerInvoices(customerId);
            var dlg = new Form
            {
                Text = $"Lịch sử mua hàng: {name}",
                Size = new Size(560, 400), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                BackColor = Color.FromArgb(245, 252, 247), Font = new Font("Segoe UI", 9.5f)
            };

            dlg.Controls.Add(new Label { Text = $"📊 Khách hàng: {name}", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(16, 12), Size = new Size(500, 26), BackColor = Color.Transparent });

            int[] cW = { 80, 140, 140, 80, 100 };
            string[] cN = { "Mã HĐ", "Ngày mua", "Khách hàng", "Số SP", "Tổng tiền" };
            var hdr = new Panel { Location = new Point(16, 44), Size = new Size(512, 28), BackColor = C_GreenLight };
            dlg.Controls.Add(hdr);
            DrawGridHeader(hdr, cN, cW, 512);

            var scroll = new Panel { Location = new Point(16, 74), Size = new Size(512, 240), AutoScroll = true, BackColor = Color.White };
            scroll.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); e.Graphics.DrawRectangle(pen, 0, 0, scroll.Width - 1, scroll.Height - 1); };
            dlg.Controls.Add(scroll);

            if (invoices.Count == 0)
                scroll.Controls.Add(new Label { Text = "Không có dữ liệu mua hàng", ForeColor = C_TextMuted, Location = new Point(10, 20), Size = new Size(400, 20) });

            for (int i = 0; i < invoices.Count; i++)
            {
                var inv = invoices[i];
                var row = new Panel { Location = new Point(0, i * 36), Size = new Size(508, 34), BackColor = i % 2 == 0 ? Color.White : C_RowAlt };
                scroll.Controls.Add(row);
                int x = 0;
                AddRowLabel(row, $"HD{inv.InvoiceID:D3}", x, cW[0], C_Blue, true); x += cW[0];
                AddRowLabel(row, inv.Date, x, cW[1], C_TextMuted); x += cW[1];
                AddRowLabel(row, string.IsNullOrWhiteSpace(inv.Customer)?"N/A":inv.Customer, x, cW[2], C_TextDark); x += cW[2];
                AddRowLabel(row, $"{inv.ItemCount}", x, cW[3], C_TextMuted); x += cW[3];
                AddRowLabel(row, FormatMoney(inv.Amount), x, cW[4], C_Green, true);
            }

            var btnClose = MakeGreenBtnCtrl("Đóng", new Point(16, 320), new Size(100, 32));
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

        private void DrawRankBadge(Panel row, string rank, int x, int w)
        {
            Color bk = C_RowAlt; Color fc = C_TextDark;
            if (rank == "Hạng Vàng") { bk = Color.FromArgb(255, 248, 220); fc = Color.FromArgb(218, 165, 32); } // GoldenRod
            else if (rank == "Hạng Bạc") { bk = Color.FromArgb(245, 245, 245); fc = Color.FromArgb(112, 128, 144); } // SlateGray
            else if (rank == "Hạng Đồng") { bk = Color.FromArgb(255, 240, 230); fc = Color.FromArgb(160, 82, 45); } // Sienna
            else { bk = Color.FromArgb(241, 245, 249); fc = C_TextMuted; }

            var badge = new Panel { Location = new Point(x + 4, row.Height / 2 - 11), Size = new Size(w - 10, 22), BackColor = bk };
            RoundPanel(badge, 8);
            badge.Controls.Add(new Label { Text = rank, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = fc, Size = new Size(w - 10, 22), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            row.Controls.Add(badge);
        }

        private Panel MakeSmallBtn(string icon, Point loc, Color bg, int size, string tooltip, Action onClick)
        {
            var btn = new Panel { Location = loc, Size = new Size(size, size), BackColor = bg, Cursor = Cursors.Hand };
            RoundPanel(btn, size / 2);
            var lbl = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 8.5f), ForeColor = Color.White, Size = new Size(size, size), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btn.Controls.Add(lbl);

            EventHandler handler = (s, e) => onClick?.Invoke();
            btn.Click += handler;
            lbl.Click += handler;

            Color hover = ControlPaint.Dark(bg, 0.10f);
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

        private Button MakeGreenBtnCtrl(string text, Point loc, Size sz)
        {
            var b = new Button { Text = text, Location = loc, Size = sz, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), BackColor = C_Green, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }

        private Label EmptyLabel(string text, int W) => new Label { Text = text, Font = new Font("Segoe UI", 10.5f), ForeColor = C_TextMuted, Location = new Point(0, 30), Size = new Size(W - 40, 40), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
        
        private string FormatMoney(long a) => a.ToString("N0") + " VND";

        private static void RoundPanel(Control c, int r) { if (c.Width <= 0 || c.Height <= 0) return; c.Region = new Region(GetRoundPath(new Rectangle(0, 0, c.Width, c.Height), r, r, r, r)); }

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
