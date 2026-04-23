using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class CartPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;
        private List<CartItem>          _items;

        private readonly Color C_GreenDark = Color.FromArgb(28,  105,  55);
        private readonly Color C_GreenBtn  = Color.FromArgb(38,  150,  80);
        private readonly Color C_BlueBtn   = Color.FromArgb(30,  100, 200);
        private readonly Color C_RedXoa    = Color.FromArgb(220,  60,  60);
        private readonly Color C_Text      = Color.FromArgb(33,   33,  33);
        private readonly Color C_Muted     = Color.FromArgb(110, 110, 110);
        private readonly Color C_Border    = Color.FromArgb(200, 220, 205);
        private readonly Color C_TableHdr  = Color.FromArgb(242, 250, 244);

        private string _selMethod = "tienmat";
        private Panel  _rightPane;
        private Label  _lblFooterQty;
        private Label  _lblFooterTotal;

        private readonly (string Txt, string Key, string Emoji)[] _methods =
        {
            ("Tiền mặt",              "tienmat",     "💵"),
            ("Chuyển khoản",         "chuyenkhoan", "🏦")
        };

        public CartPageBuilder(MainShellForm shell, Panel host, List<CartItem> items)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol  = SecurityProtocolType.Tls12;
            _shell = shell;
            _host  = host;
            _items = items ?? new List<CartItem>();
        }

        public void Build()
        {
            if (_items.Count == 0) BuildEmptyState();
            else                   BuildFullState();
        }

        // ── EMPTY STATE ───────────────────────────────────────────────────
        private void BuildEmptyState()
        {
            int mainW = _host.Width, mainH = _host.Height;
            L(_host, "GIỎ HÀNG CỦA BẠN", new Font("Segoe UI", 26f, FontStyle.Bold), C_Text,
                new Point(60, 22), new Size(mainW - 80, 60), ContentAlignment.MiddleCenter);

            int cX = 60, cY = 96, cW = mainW - 120, cH = mainH - 110;
            var card = new CartRPanel(16) { Location = new Point(cX, cY), Size = new Size(cW, cH), BackColor = Color.White };
            _host.Controls.Add(card);

            int iconSize = 140, iconX = (cW - iconSize) / 2, iconY = (cH / 2) - iconSize - 10;
            var iconPanel = new Panel { Location = new Point(iconX, iconY), Size = new Size(iconSize, iconSize), BackColor = Color.Transparent };
            iconPanel.Paint += (s, e) => DrawCartIcon(e.Graphics, iconSize);
            card.Controls.Add(iconPanel);

            int textY = iconY + iconSize + 20;
            L(card, "Giỏ hàng của bạn đang trống.", new Font("Segoe UI", 15f, FontStyle.Bold), C_Text,
                new Point(0, textY), new Size(cW, 38), ContentAlignment.MiddleCenter);

            int btnW = 560, btnH = 52, btnX = (cW - btnW) / 2, btnY = textY + 52;
            var btn    = new CartRPanel(10) { Location = new Point(btnX, btnY), Size = new Size(btnW, btnH), BackColor = C_GreenDark, Cursor = Cursors.Hand };
            var lblBtn = new Label { Text = "TIẾP TỤC BÁN HÀNG", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, Size = new Size(btnW, btnH), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btn.Controls.Add(lblBtn); card.Controls.Add(btn);

            Color hov = ControlPaint.Dark(C_GreenDark, 0.15f);
            btn.MouseEnter    += (s, e) => btn.BackColor = hov;       btn.MouseLeave    += (s, e) => btn.BackColor = C_GreenDark;
            lblBtn.MouseEnter += (s, e) => btn.BackColor = hov;       lblBtn.MouseLeave += (s, e) => btn.BackColor = C_GreenDark;
            btn.Click         += (s, e) => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Sales });
            lblBtn.Click      += (s, e) => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Sales });
        }

        // ── FULL STATE ────────────────────────────────────────────────────
        private void BuildFullState()
        {
            int W = _host.Width, H = _host.Height;
            const int PL = 55, PT = 16, PR = 14;   // PL=55: tránh rounded corner sidebar

            // ── Title ──
            L(_host, "QUẢN LÝ GIỎ HÀNG CỦA BẠN",
                new Font("Segoe UI", 18f, FontStyle.Bold), C_Text,
                new Point(PL, PT), new Size(W - PL - PR, 44));

            // ── Back Button ──
            int backY = PT + 48;
            var pnlBack = new CartRPanel(10) { Location = new Point(PL, backY), Size = new Size(110, 36), BackColor = Color.White, Cursor = Cursors.Hand };
            _host.Controls.Add(pnlBack);
            
            pnlBack.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(C_Border, 1.5f);
                RRect(e.Graphics, pen, new Rectangle(0, 0, pnlBack.Width - 1, pnlBack.Height - 1), 10);
            };

            var arrow = new Label { Text = "←", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(8, 0), Size = new Size(24, 36), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlBack.Controls.Add(arrow);

            var lblB = new Label { Text = "Quay lại", Font = new Font("Segoe UI", 9.5f), ForeColor = C_Text, Location = new Point(32, 0), Size = new Size(70, 36), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlBack.Controls.Add(lblB);

            Action backA = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Sales });
            pnlBack.Click += (s, e) => backA();
            arrow.Click  += (s, e) => backA();
            lblB.Click += (s, e) => backA();

            pnlBack.MouseEnter += (s, e) => pnlBack.BackColor = Color.FromArgb(240, 250, 244);
            pnlBack.MouseLeave += (s, e) => pnlBack.BackColor = Color.White;
            foreach (Control c in pnlBack.Controls) {
                c.MouseEnter += (s, e) => pnlBack.BackColor = Color.FromArgb(240, 250, 244);
                c.MouseLeave += (s, e) => pnlBack.BackColor = Color.White;
            }

            // ── Body ──
            int bodyY = backY + 52;
            int bodyH = H - bodyY - 10;
            const int rightW = 340, gap = 12;
            int leftW = W - PL - rightW - gap - PR;

            // Left: product table card
            var leftCard = new CartRPanel(10) { Location = new Point(PL, bodyY), Size = new Size(leftW, bodyH), BackColor = Color.White };
            leftCard.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); RRect(e.Graphics, pen, new Rectangle(0, 0, leftCard.Width - 1, leftCard.Height - 1), 10); };
            _host.Controls.Add(leftCard);
            BuildTable(leftCard, leftW, bodyH);

            // Right: card container (Cart Item Container)
            int rX = PL + leftW + gap;
            var rightCard = new CartRPanel(10) { Location = new Point(rX, bodyY), Size = new Size(rightW, bodyH), BackColor = Color.White };
            rightCard.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); RRect(e.Graphics, pen, new Rectangle(0, 0, rightCard.Width - 1, rightCard.Height - 1), 10); };
            _host.Controls.Add(rightCard);

            // Inner panel với padding để nội dung không dính vào border
            const int PAD = 14;
            _rightPane = new Panel { Location = new Point(PAD, PAD), Size = new Size(rightW - PAD * 2, bodyH - PAD * 2), BackColor = Color.Transparent };
            rightCard.Controls.Add(_rightPane);
            BuildRightPanel(_rightPane);
        }


        // ── TABLE (left card) ─────────────────────────────────────────────
        private void BuildTable(Panel card, int W, int H)
        {
            const int HEADER_H = 38, FOOTER_H = 46;

            // Header row
            var header = new Panel { Location = new Point(0, 0), Size = new Size(W, HEADER_H), BackColor = C_TableHdr };
            card.Controls.Add(header);
            header.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); e.Graphics.DrawLine(pen, 0, HEADER_H - 1, W, HEADER_H - 1); };
            ColHeader(header, "Sản phẩm",          new Point(14, 0),       new Size(200, HEADER_H));
            ColHeader(header, "Đơn giá",           new Point(W - 320, 0),  new Size(120, HEADER_H));
            ColHeader(header, "Số lượng",          new Point(W - 178, 0),  new Size(168, HEADER_H));

            // Scrollable item area
            int scrollH = H - HEADER_H - FOOTER_H;
            var scroll = new Panel { Location = new Point(0, HEADER_H), Size = new Size(W, scrollH), AutoScroll = true, BackColor = Color.Transparent };
            card.Controls.Add(scroll);

            int y = 0;
            foreach (var item in _items)
            {
                var row = BuildRow(item, W);
                row.Location = new Point(0, y);
                scroll.Controls.Add(row);
                y += row.Height;
            }

            // Footer totals bar
            long totalPrice = 0; int totalQty = 0;
            foreach (var it in _items) { totalQty += it.Qty; totalPrice += it.LineTotal; }

            var footer = new Panel { Location = new Point(0, H - FOOTER_H), Size = new Size(W, FOOTER_H), BackColor = C_TableHdr };
            card.Controls.Add(footer);
            footer.Paint += (s, e) => { using var pen = new Pen(C_Border, 1f); e.Graphics.DrawLine(pen, 0, 0, W, 0); };

            _lblFooterQty   = L2(footer, $"Tổng items: {totalQty}",
                new Font("Segoe UI", 9f), C_Text,
                new Point(14, 0), new Size(240, FOOTER_H));
            _lblFooterTotal = L2(footer, $"Tổng tiền hàng: {totalPrice:N0} VNĐ",
                new Font("Segoe UI", 9.5f, FontStyle.Bold), C_GreenDark,
                new Point(W / 2, 0), new Size(W / 2 - 14, FOOTER_H), ContentAlignment.MiddleRight);
        }

        private Panel BuildRow(CartItem item, int w)
        {
            const int ROW_H = 114, IMG_S = 66;
            var row = new Panel { Size = new Size(w, ROW_H), BackColor = Color.White };
            row.Paint += (s, e) => {
                using var pen = new Pen(Color.FromArgb(224, 238, 226), 1f);
                e.Graphics.DrawLine(pen, 10, ROW_H - 1, w - 10, ROW_H - 1);
            };

            // Image
            var imgBox = new CartRPanel(6) { Location = new Point(14, 15), Size = new Size(IMG_S, IMG_S), BackColor = Color.White };
            row.Controls.Add(imgBox);
            var pic = new PictureBox { Location = new Point(0, 0), Size = new Size(IMG_S, IMG_S), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
            imgBox.Controls.Add(pic);

            string basePath = System.Windows.Forms.Application.StartupPath;
            if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                basePath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, @"..\..\..\");
            if (!string.IsNullOrEmpty(item.ImgUrl))
            {
                string fullPath = System.IO.Path.Combine(basePath, item.ImgUrl);
                if (System.IO.File.Exists(fullPath)) pic.Load(fullPath);
                else System.Threading.Tasks.Task.Run(() => { try { pic.ImageLocation = item.ImgUrl; } catch { } });
            }

            // Product info
            int infoX = 14 + IMG_S + 14;
            int infoW = w - infoX - 330;
            L(row, item.Name, new Font("Segoe UI", 10.5f, FontStyle.Bold), C_Text,  new Point(infoX, 8),  new Size(infoW, 24));
            L(row, $"Phi\u00ean b\u1ea3n: {item.Storage} - M\u00e0u: {item.Color}", new Font("Segoe UI", 9f), C_Muted, new Point(infoX, 33), new Size(infoW, 18));

            // IMEI display label
            CartItem cap = item;
            var lblImei = new Label {
                Text      = string.IsNullOrEmpty(cap.IMEICode) ? "\u26a0 Ch\u01b0a ch\u1ecdn IMEI" : $"IMEI: {cap.IMEICode}",
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = string.IsNullOrEmpty(cap.IMEICode) ? Color.OrangeRed : C_GreenDark,
                Location  = new Point(infoX, 53),
                Size      = new Size(infoW, 18),
                BackColor = Color.Transparent
            };
            row.Controls.Add(lblImei);

            // IMEI picker button
            var btnImei = new CartRPanel(8) { Location = new Point(infoX, 74), Size = new Size(130, 26), BackColor = Color.FromArgb(235, 248, 238), Cursor = Cursors.Hand };
            btnImei.Paint += (s, e) => { using var pen = new Pen(C_GreenDark, 1f); e.Graphics.DrawRectangle(pen, 0, 0, btnImei.Width-1, btnImei.Height-1); };
            var lblBtnImei = new Label { Text = "\ud83d\udcf1 Ch\u1ecdn m\u00e3 IMEI", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = C_GreenDark, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btnImei.Controls.Add(lblBtnImei);
            row.Controls.Add(btnImei);

            // IMEI picker popup
            Action openImeiPicker = () => {
                var imeis = cap.VariantID > 0
                    ? Database.GetIMEIsByVariant(cap.VariantID)
                    : new System.Collections.Generic.List<string>();

                var dlg = new Form {
                    Text = $"Ch\u1ecdn IMEI \u2013 {cap.Name}", Size = new Size(380, 450),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false, MinimizeBox = false, BackColor = Color.White
                };
                var lblHead = new Label { Text = "Ch\u1ecdn m\u00e3 IMEI c\u00f2n trong kho:", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(16, 14), Size = new Size(340, 26), BackColor = Color.Transparent };
                dlg.Controls.Add(lblHead);
                var lblCount = new Label { Text = $"C\u00f3 {imeis.Count} IMEI s\u1eb5n c\u00f3", Font = new Font("Segoe UI", 9f), ForeColor = C_Muted, Location = new Point(16, 40), Size = new Size(340, 18), BackColor = Color.Transparent };
                dlg.Controls.Add(lblCount);

                var listBox = new ListBox { Location = new Point(16, 62), Size = new Size(340, 300), Font = new Font("Segoe UI", 10.5f), BorderStyle = BorderStyle.FixedSingle, SelectionMode = SelectionMode.One };
                if (imeis.Count == 0) listBox.Items.Add("-- Kh\u00f4ng c\u00f3 IMEI trong kho --");
                else foreach (var im in imeis) listBox.Items.Add(im);
                if (!string.IsNullOrEmpty(cap.IMEICode) && listBox.Items.Contains(cap.IMEICode))
                    listBox.SelectedItem = cap.IMEICode;
                dlg.Controls.Add(listBox);

                var btnOk = new Button { Text = "\u2714 X\u00e1c nh\u1eadn", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.White, BackColor = C_GreenDark, FlatStyle = FlatStyle.Flat, Location = new Point(16, 374), Size = new Size(160, 38), Cursor = Cursors.Hand };
                btnOk.FlatAppearance.BorderSize = 0;
                btnOk.Click += (s2, e2) => {
                    if (imeis.Count == 0 || listBox.SelectedItem == null) { dlg.Close(); return; }
                    cap.IMEICode      = listBox.SelectedItem.ToString();
                    lblImei.Text      = $"IMEI: {cap.IMEICode}";
                    lblImei.ForeColor = C_GreenDark;
                    dlg.Close();
                };
                dlg.Controls.Add(btnOk);

                var btnNo = new Button { Text = "\u2715 \u0110\u00f3ng", Font = new Font("Segoe UI", 10f), ForeColor = C_Text, BackColor = Color.FromArgb(240, 240, 240), FlatStyle = FlatStyle.Flat, Location = new Point(196, 374), Size = new Size(160, 38), Cursor = Cursors.Hand };
                btnNo.FlatAppearance.BorderSize = 0;
                btnNo.Click += (s2, e2) => dlg.Close();
                dlg.Controls.Add(btnNo);
                dlg.ShowDialog();
            };
            btnImei.Click    += (s, e) => openImeiPicker();
            lblBtnImei.Click += (s, e) => openImeiPicker();

            // Price column
            int priceX = w - 320;
            L(row, $"{item.UnitPrice:N0} \u0111", new Font("Segoe UI", 10.5f, FontStyle.Bold), C_GreenDark, new Point(priceX, 0), new Size(120, ROW_H), ContentAlignment.MiddleLeft);

            // Qty (fixed 1) + delete
            int ctrlX = w - 192, ctrlY = (ROW_H - 32) / 2;
            var bMinus = new CartRPanel(14) { Size = new Size(32, 32), Location = new Point(ctrlX, ctrlY), BackColor = C_GreenBtn, Cursor = Cursors.Hand };
            var lMinus = new Label { Text = "\u2212", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.White, Size = new Size(32, 32), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            bMinus.Controls.Add(lMinus); row.Controls.Add(bMinus);

            var txtQ = new TextBox {
                Text        = cap.Qty.ToString(),
                Font        = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor   = C_Text,
                BackColor   = Color.White,
                BorderStyle = BorderStyle.None,
                Location    = new Point(ctrlX + 36, ctrlY + 6),
                Size        = new Size(32, 22),
                TextAlign   = HorizontalAlignment.Center,
                MaxLength   = 3,
                Cursor      = Cursors.IBeam
            };
            row.Controls.Add(txtQ);

            // Xác nhận khi nhấn Enter hoặc mất focus
            Action applyQty = () => {
                if (int.TryParse(txtQ.Text.Trim(), out int newQty) && newQty >= 1)
                {
                    // Kiểm tra tồn kho
                    if (cap.Stock > 0 && newQty > cap.Stock)
                    {
                        MessageBox.Show(
                            $"Số lượng vượt quá tồn kho!\nHiện kho còn {cap.Stock} chiếc {cap.Name} ({cap.Storage}).",
                            "Quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtQ.Text = cap.Qty.ToString();
                        return;
                    }
                    if (newQty != cap.Qty)
                    {
                        cap.Qty = newQty;
                        cap.IMEICode      = "";
                        lblImei.Text      = "\u26a0 Ch\u01b0a ch\u1ecdn IMEI";
                        lblImei.ForeColor = Color.OrangeRed;
                        RefreshTotals();
                    }
                }
                else
                {
                    txtQ.Text = cap.Qty.ToString();
                }
            };
            txtQ.KeyDown  += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; applyQty(); } };
            txtQ.Leave    += (s, e) => applyQty();
            txtQ.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) e.Handled = true; };

            // Nút + bật lại bình thường
            var bPlus = new CartRPanel(14) { Size = new Size(32, 32), Location = new Point(ctrlX + 72, ctrlY), BackColor = C_GreenBtn, Cursor = Cursors.Hand };
            var lPlus = new Label { Text = "+", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.White, Size = new Size(32, 32), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            bPlus.Controls.Add(lPlus); row.Controls.Add(bPlus);

            var btnDel = new Label { Text = "\ud83d\uddd1", Font = new Font("Segoe UI Emoji", 14f), ForeColor = C_RedXoa, Location = new Point(ctrlX + 120, ctrlY + 2), Size = new Size(34, 28), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            row.Controls.Add(btnDel);

            Action dec = () => {
                // Đọc giá trị đang hiển thị (user có thể đã gõ số mới chưa confirm)
                int baseQty = int.TryParse(txtQ.Text.Trim(), out int pd) && pd >= 1 ? pd : cap.Qty;
                if (baseQty > 1) {
                    cap.Qty           = baseQty - 1;
                    txtQ.Text         = cap.Qty.ToString();
                    cap.IMEICode      = "";
                    lblImei.Text      = "\u26a0 Ch\u01b0a ch\u1ecdn IMEI";
                    lblImei.ForeColor = Color.OrangeRed;
                    RefreshTotals();
                }
            };
            Action inc = () => {
                // Đọc giá trị đang hiển thị (user có thể đã gõ số mới chưa confirm)
                int baseQty = int.TryParse(txtQ.Text.Trim(), out int pi) && pi >= 1 ? pi : cap.Qty;
                int next = baseQty + 1;
                if (cap.Stock > 0 && next > cap.Stock)
                {
                    MessageBox.Show(
                        $"Số lượng vượt quá tồn kho!\nHiện kho còn {cap.Stock} chiếc {cap.Name} ({cap.Storage}).",
                        "Quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQ.Text = cap.Qty.ToString(); // khôi phục
                    return;
                }
                cap.Qty           = next;
                txtQ.Text         = cap.Qty.ToString();
                cap.IMEICode      = "";
                lblImei.Text      = "\u26a0 Ch\u01b0a ch\u1ecdn IMEI";
                lblImei.ForeColor = Color.OrangeRed;
                RefreshTotals();
            };
            Action del = () => { _items.Remove(cap); _host.Controls.Clear(); Build(); };
            bMinus.Click += (s, e) => dec(); lMinus.Click += (s, e) => dec();
            bPlus.Click  += (s, e) => inc(); lPlus.Click  += (s, e) => inc();
            btnDel.Click += (s, e) => del();

            return row;
        }


        private void RefreshTotals()
        {
            long total = 0; int qty = 0;
            foreach (var it in _items) { qty += it.Qty; total += it.LineTotal; }

            if (_lblFooterQty   != null && !_lblFooterQty.IsDisposed)   _lblFooterQty.Text   = $"Tổng items: {qty}";
            if (_lblFooterTotal != null && !_lblFooterTotal.IsDisposed)  _lblFooterTotal.Text = $"Tổng tiền hàng: {total:N0} VNĐ";
            if (_rightPane      != null && !_rightPane.IsDisposed)       { _rightPane.Controls.Clear(); BuildRightPanel(_rightPane); }
        }

        // ── RIGHT PANEL (flat) ────────────────────────────────────────────
        private void BuildRightPanel(Panel p)
        {
            int w = p.Width, y = 0;

            // ── Thông tin khách hàng ──
            y = LabelInput(p, "Tên khách hàng:", "Nhập tên khách hàng...",               y, w);
            y = LabelInput(p, "Số điện thoại:",  "Nhập số điện thoại...",               y, w);
            y = LabelInput(p, "Địa chỉ nhận hàng:", "Nhập địa chỉ (không bắt buộc)...", y, w);
            y += 8;

            // ── Phương thức thanh toán ──
            L(p, "XÁC NHẬN THANH TOÁN", new Font("Segoe UI", 11.5f, FontStyle.Bold), C_GreenDark, new Point(0, y), new Size(w, 28)); y += 36;
            var methodPanel = new Panel { Location = new Point(0, y), Size = new Size(w, 72), BackColor = Color.Transparent };
            p.Controls.Add(methodPanel);
            DrawMethods(methodPanel, w);
            y += 86;

            // ── Tổng kết đơn hàng ──
            int totalQty = 0; long subtotal = 0;
            foreach (var it in _items) { totalQty += it.Qty; subtotal += it.LineTotal; }

            SummRow(p, "Tổng sản phẩm:", totalQty.ToString() + " chiếc", y, w);   y += 28;
            SummRow(p, "Tổng thanh toán:", $"{subtotal:N0} đ",   y, w, bold:true); y += 36;

            // ── Nút Thanh toán ──
            var btnCheck = new CartRPanel(16) { Location = new Point(0, y), Size = new Size(w, 52), BackColor = C_GreenBtn, Cursor = Cursors.Hand };
            var lblCheck = new Label { Text = "XÁC NHẬN BÁN HÀNG", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.White, Size = new Size(w, 52), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btnCheck.Controls.Add(lblCheck); p.Controls.Add(btnCheck);
            Color hGreen = ControlPaint.Dark(C_GreenBtn, 0.1f);
            btnCheck.MouseEnter += (s, e) => btnCheck.BackColor = hGreen; btnCheck.MouseLeave += (s, e) => btnCheck.BackColor = C_GreenBtn;
            lblCheck.MouseEnter += (s, e) => btnCheck.BackColor = hGreen; lblCheck.MouseLeave += (s, e) => btnCheck.BackColor = C_GreenBtn;
            Action checkA = () => {
                // Đọc thông tin từ TextBox trong panel
                string custName = "", phone = "", addr = "";
                foreach (Control ctrl in p.Controls)
                {
                    if (ctrl is Panel box)
                        foreach (Control inner in box.Controls)
                            if (inner is TextBox tb && tb.ForeColor != Color.Gray)
                            {
                                if (custName == "") custName = tb.Text;
                                else if (phone == "") phone = tb.Text;
                                else if (addr == "") addr = tb.Text;
                            }
                }
                // Lấy nhân viên từ shell
                string staff = _shell.CurrentStaffName ?? "Nhân viên";
                bool ok = Database.SaveInvoice(custName, phone, addr, _shell.CurrentAccountID, _selMethod == "tienmat" ? "Tiền mặt" : "Chuyển khoản", _items);
                if (ok)
                {
                    _items.Clear();
                    MessageBox.Show("Đơn hàng đã được lưu thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _shell.NavigateTo(new NavigationArgs { Page = AppPage.OrderHistory });
                }
                else
                {
                    MessageBox.Show("Lưu đơn hàng thất bại! Kiểm tra kết nối database.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            btnCheck.Click += (s, e) => checkA(); lblCheck.Click += (s, e) => checkA();
            y += 60;

            // ── Tiếp tục mua sắm (Link) ──
            var lblCont = new Label { Text = "Tiếp tục bán hàng", Font = new Font("Segoe UI", 10.5f, FontStyle.Underline), ForeColor = C_GreenDark, Location = new Point(0, y), Size = new Size(w, 30), TextAlign = ContentAlignment.TopCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            p.Controls.Add(lblCont);
            lblCont.MouseEnter += (s, e) => lblCont.ForeColor = ControlPaint.Dark(C_GreenDark, 0.2f);
            lblCont.MouseLeave += (s, e) => lblCont.ForeColor = C_GreenDark;
            lblCont.Click += (s, e) => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Sales });
            y += 34;

            // VAT note
            L(p, "(Giá trên đã bao gồm VAT và Phí vận chuyển)", new Font("Segoe UI", 8.5f, FontStyle.Italic), C_Muted, new Point(0, y), new Size(w, 22), ContentAlignment.TopCenter);
        }

        private void DrawMethods(Panel panel, int w)
        {
            panel.Controls.Clear();
            int bw = (w - 10) / 2; // 2 half-width buttons -> 2x2 grid
            int bh = 32;
            
            Color selBg  = Color.FromArgb(212, 242, 222);
            Color selBdr = C_GreenBtn;
            Color norBdr = Color.FromArgb(210, 225, 215);  

            for (int i = 0; i < _methods.Length; i++)
            {
                int x = (i % 2) * (bw + 10);
                int y = (i / 2) * (bh + 8);
                var (txt, key, emoji) = _methods[i];
                string cleanTxt = txt.Replace("\n", " ");
                
                bool sel = key == _selMethod;
                Color bg  = sel ? selBg  : Color.White;
                Color fg  = sel ? C_GreenDark : C_Text;
                
                var btn = new CartRPanel(8) { Size = new Size(bw, bh), Location = new Point(x, y), BackColor = bg, Cursor = Cursors.Hand };
                btn.Paint += (s, e) => {
                    using var pen = new Pen(sel ? selBdr : norBdr, sel ? 1.5f : 1f);
                    RRect(e.Graphics, pen, new Rectangle(1, 1, btn.Width - 2, btn.Height - 2), 8);
                };
                
                var lbl = new Label { Text = $"{emoji} {cleanTxt}", Font = new Font("Segoe UI", 8.5f, sel ? FontStyle.Bold : FontStyle.Regular), ForeColor = fg, Size = new Size(bw, bh), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
                btn.Controls.Add(lbl); panel.Controls.Add(btn);
                
                string k = key;
                Action selM = () => { _selMethod = k; DrawMethods(panel, w); };
                btn.Click += (s, e) => selM(); lbl.Click += (s, e) => selM();
            }
        }

        // ── HELPERS ───────────────────────────────────────────────────────
        private int LabelInput(Panel parent, string labelTxt, string placeholder, int y, int w)
        {
            L(parent, labelTxt, new Font("Segoe UI", 9f, FontStyle.Bold), C_Text, new Point(0, y), new Size(w, 20));
            y += 24;
            var box = new CartRPanel(8) { Location = new Point(0, y), Size = new Size(w, 38), BackColor = Color.White };
            parent.Controls.Add(box);
            box.Paint += (s, e) => {
                using var pen = new Pen(Color.FromArgb(180, 200, 190), 1.6f); // Thẫm hơn xíu để rõ khung
                RRect(e.Graphics, pen, new Rectangle(1, 1, box.Width - 3, box.Height - 3), 8);
            };
            var txt = new TextBox {
                Text        = placeholder,
                ForeColor   = Color.Gray,
                Font        = new Font("Segoe UI", 10.5f),
                Location    = new Point(12, 8),
                Size        = new Size(w - 24, 24),
                BorderStyle = BorderStyle.None,
                BackColor   = Color.White
            };
            txt.GotFocus  += (s, e) => { if (txt.Text == placeholder) { txt.Text = ""; txt.ForeColor = C_Text; } };
            txt.LostFocus += (s, e) => { if (txt.Text == "")           { txt.Text = placeholder; txt.ForeColor = Color.Gray; } };
            box.Controls.Add(txt);
            return y + 48;
        }

        private void SummRow(Panel p, string label, string value, int y, int w, bool bold = false)
        {
            L(p, label, new Font("Segoe UI", 10.5f), C_Text, new Point(0, y), new Size(w / 2, 24));
            L(p, value, new Font("Segoe UI", bold ? 13f : 10.5f, bold ? FontStyle.Bold : FontStyle.Regular),
                bold ? C_GreenDark : C_Text, new Point(w / 2, y), new Size(w / 2, 24), ContentAlignment.MiddleRight);
        }

        private void ColHeader(Panel parent, string text, Point loc, Size sz) =>
            parent.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_Muted, Location = loc, Size = sz, TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent });

        private void L(Control c, string t, Font f, Color fc, Point loc, Size sz, ContentAlignment a = ContentAlignment.MiddleLeft) =>
            c.Controls.Add(new Label { Text = t, Font = f, ForeColor = fc, Location = loc, Size = sz, TextAlign = a, BackColor = Color.Transparent });

        private Label L2(Control c, string t, Font f, Color fc, Point loc, Size sz, ContentAlignment a = ContentAlignment.MiddleLeft)
        {
            var lbl = new Label { Text = t, Font = f, ForeColor = fc, Location = loc, Size = sz, TextAlign = a, BackColor = Color.Transparent };
            c.Controls.Add(lbl); return lbl;
        }

        private void RRect(Graphics g, Pen pen, Rectangle r, int rad)
        {
            int d = rad * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90); path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure(); g.DrawPath(pen, path);
        }

        private void DrawCartIcon(Graphics g, int size)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var brGray  = new SolidBrush(Color.FromArgb(190, 190, 190));
            using var penGray = new Pen(Color.FromArgb(190, 190, 190), 7f);
            var body = new PointF[] {
                new PointF(size * 0.18f, size * 0.20f), new PointF(size * 1.00f, size * 0.20f),
                new PointF(size * 0.88f, size * 0.70f), new PointF(size * 0.28f, size * 0.70f),
            };
            g.FillPolygon(brGray, body);
            g.DrawLine(penGray, size * 0.06f, size * 0.10f, size * 0.18f, size * 0.20f);
            float r1 = size * 0.11f, wheelY = size * 0.73f;
            g.FillEllipse(brGray, size * 0.30f - r1, wheelY, r1 * 2, r1 * 2);
            g.FillEllipse(brGray, size * 0.78f - r1, wheelY, r1 * 2, r1 * 2);
            using var brWhite = new SolidBrush(Color.White);
            float r2 = size * 0.05f;
            g.FillEllipse(brWhite, size * 0.30f - r2, wheelY + r1 - r2, r2 * 2, r2 * 2);
            g.FillEllipse(brWhite, size * 0.78f - r2, wheelY + r1 - r2, r2 * 2, r2 * 2);
        }
    }
}
