using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class DashboardPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel _host;

        // ── Color Palette ──────────────────────────────────────────────
        private readonly Color C_ForestGreen  = Color.FromArgb(34, 120, 72);
        private readonly Color C_DarkGreen    = Color.FromArgb(22, 90, 55);
        private readonly Color C_LightGreen   = Color.FromArgb(46, 139, 87);
        private readonly Color C_CardBg       = Color.White;
        private readonly Color C_CardBorder   = Color.FromArgb(220, 235, 225);
        private readonly Color C_TextDark     = Color.FromArgb(40, 40, 40);
        private readonly Color C_TextMuted    = Color.FromArgb(110, 110, 110);
        private readonly Color C_HeaderBg     = Color.White;
        private readonly Color C_HoverBg      = Color.FromArgb(240, 252, 244);
        private readonly Color C_ShadowBorder = Color.FromArgb(30, 0, 0, 0);

        public DashboardPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            BuildTitle();
            BuildMenuGrid();
        }

        // ═══════════════════════════════════════════════════════════════
        //  TITLE – "MÀN HÌNH CHÍNH NHÂN VIÊN" centered
        // ═══════════════════════════════════════════════════════════════
        private void BuildTitle()
        {
            // Title text
            _host.Controls.Add(new Label
            {
                Text      = "MÀN HÌNH CHÍNH NHÂN VIÊN",
                Font      = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = C_ForestGreen,
                Size      = new Size(_host.Width, 50),
                Location  = new Point(0, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
        }

        // ═══════════════════════════════════════════════════════════════
        //  4 ô MENU lớn – Grid 2×2
        // ═══════════════════════════════════════════════════════════════
        private void BuildMenuGrid()
        {
            int gridTop  = 105;
            int padX     = 60;
            int padRight = 40;
            int gapX     = 28;
            int gapY     = 28;
            int gridW    = _host.Width - padX - padRight;
            int gridH    = _host.Height - gridTop - 40;
            int cardW    = (gridW - gapX) / 2;
            int cardH    = (gridH - gapY) / 2;

            var cards = new[]
            {
                new MenuCardData
                {
                    IconDraw  = DrawSalesIcon,
                    Title     = "BÁN HÀNG",
                    Subtitle  = "Lập hóa đơn, thanh toán",
                    Page      = AppPage.Sales,
                    AccentClr = C_ForestGreen
                },
                new MenuCardData
                {
                    IconDraw  = DrawWarehouseIcon,
                    Title     = "KHO HÀNG",
                    Subtitle  = "Xem tồn kho, nhập/xuất",
                    Page      = AppPage.Warehouse,
                    AccentClr = C_ForestGreen
                },
                new MenuCardData
                {
                    IconDraw  = DrawCustomerIcon,
                    Title     = "KHÁCH HÀNG",
                    Subtitle  = "Quản lý thông tin, lịch sử",
                    Page      = AppPage.Customer,
                    AccentClr = C_ForestGreen
                },
                new MenuCardData
                {
                    IconDraw  = DrawOrderHistoryIcon,
                    Title     = "LỊCH SỬ ĐƠN HÀNG",
                    Subtitle  = "Xem hóa đơn đã thanh toán",
                    Page      = AppPage.OrderHistory,
                    AccentClr = C_ForestGreen
                },
            };

            for (int i = 0; i < cards.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                int x   = padX + col * (cardW + gapX);
                int y   = gridTop + row * (cardH + gapY);

                BuildMenuCard(x, y, cardW, cardH, cards[i]);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  Single MENU CARD with custom-drawn icon
        // ═══════════════════════════════════════════════════════════════
        private void BuildMenuCard(int x, int y, int w, int h, MenuCardData data)
        {
            var card = new MenuCardPanel(14, data.AccentClr)
            {
                Size      = new Size(w, h),
                Location  = new Point(x, y),
                BackColor = C_CardBg,
                Cursor    = Cursors.Hand
            };
            _host.Controls.Add(card);

            // ── Icon area (custom drawn) ───────────────────────────────
            int iconSize = 80;
            var iconPanel = new IconDrawPanel(data.IconDraw, data.AccentClr)
            {
                Size      = new Size(iconSize, iconSize),
                Location  = new Point((w - iconSize) / 2, h / 2 - 76),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };
            card.Controls.Add(iconPanel);

            // ── Title ──────────────────────────────────────────────────
            var lblTitle = new Label
            {
                Text      = data.Title,
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = C_ForestGreen,
                Size      = new Size(w - 20, 32),
                Location  = new Point(10, h / 2 + 16),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };
            card.Controls.Add(lblTitle);

            // ── Subtitle ───────────────────────────────────────────────
            var lblSub = new Label
            {
                Text      = data.Subtitle,
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = C_TextMuted,
                Size      = new Size(w - 30, 22),
                Location  = new Point(15, h / 2 + 50),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };
            card.Controls.Add(lblSub);

            // ── Hover effects ──────────────────────────────────────────
            var normalBg = C_CardBg;
            var hoverBg  = C_HoverBg;

            void OnEnter(object s, EventArgs e)
            {
                card.BackColor   = hoverBg;
                card.IsHovered   = true;
                card.Invalidate();
            }
            void OnLeave(object s, EventArgs e)
            {
                card.BackColor   = normalBg;
                card.IsHovered   = false;
                card.Invalidate();
            }

            card.MouseEnter      += OnEnter;
            card.MouseLeave      += OnLeave;
            iconPanel.MouseEnter += OnEnter;
            iconPanel.MouseLeave += OnLeave;
            lblTitle.MouseEnter  += OnEnter;
            lblTitle.MouseLeave  += OnLeave;
            lblSub.MouseEnter    += OnEnter;
            lblSub.MouseLeave    += OnLeave;

            // ── Click navigate ─────────────────────────────────────────
            AppPage targetPage = data.Page;
            void OnClick(object s, EventArgs e) =>
                _shell.NavigateTo(new NavigationArgs { Page = targetPage });

            card.Click      += OnClick;
            iconPanel.Click += OnClick;
            lblTitle.Click  += OnClick;
            lblSub.Click    += OnClick;
        }

        // ═══════════════════════════════════════════════════════════════
        //  ICON DRAWING – flat, consistent stroke style
        // ═══════════════════════════════════════════════════════════════

        // 🛒 BÁN HÀNG – Cash register / POS machine
        private void DrawSalesIcon(Graphics g, Rectangle bounds, Color clr)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float s  = bounds.Width * 0.4f;

            using var pen   = new Pen(clr, 2.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var penThin = new Pen(clr, 2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var brush = new SolidBrush(clr);

            // Monitor/screen
            float scrL = cx - s * 0.85f, scrT = cy - s * 0.9f;
            float scrW = s * 1.7f, scrH = s * 1.1f;
            g.DrawRectangle(pen, scrL, scrT, scrW, scrH);

            // Screen inner (display)
            float innerPad = 4f;
            using var lightBrush = new SolidBrush(Color.FromArgb(40, clr));
            g.FillRectangle(lightBrush, scrL + innerPad, scrT + innerPad,
                scrW - innerPad * 2, scrH - innerPad * 2);

            // Dollar sign on screen
            using var dollarFont = new Font("Segoe UI", s * 0.38f, FontStyle.Bold);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("$", dollarFont, brush,
                new RectangleF(scrL, scrT, scrW, scrH), sf);

            // Stand
            float standW = s * 0.5f;
            g.DrawLine(pen, cx, scrT + scrH, cx, scrT + scrH + s * 0.2f);

            // Base
            float baseW = s * 1.0f;
            g.DrawLine(pen, cx - baseW / 2, scrT + scrH + s * 0.2f,
                           cx + baseW / 2, scrT + scrH + s * 0.2f);

            // Receipt coming out
            float rcptL = cx + s * 0.55f;
            float rcptT = scrT + s * 0.1f;
            g.DrawRectangle(penThin, rcptL, rcptT, s * 0.35f, s * 0.6f);
            // receipt lines
            for (int i = 0; i < 3; i++)
            {
                float ly = rcptT + 6 + i * 7;
                g.DrawLine(penThin, rcptL + 3, ly, rcptL + s * 0.35f - 3, ly);
            }
        }

        // 📦 KHO HÀNG – Warehouse / boxes
        private void DrawWarehouseIcon(Graphics g, Rectangle bounds, Color clr)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float s  = bounds.Width * 0.38f;

            using var pen   = new Pen(clr, 2.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var penThin = new Pen(clr, 2f);
            using var brush = new SolidBrush(Color.FromArgb(35, clr));

            // Large box (front)
            float bx = cx - s * 1.0f, by = cy - s * 0.4f;
            float bw = s * 1.6f, bh = s * 1.4f;
            var boxRect = new RectangleF(bx, by, bw, bh);
            g.FillRectangle(brush, boxRect);
            g.DrawRectangle(pen, bx, by, bw, bh);

            // Cross lines on box (tape)
            g.DrawLine(penThin, bx + bw / 2, by, bx + bw / 2, by + bh);
            g.DrawLine(penThin, bx, by + bh * 0.35f, bx + bw, by + bh * 0.35f);

            // Small box top-right (stacked)
            float sx = cx + s * 0.3f, sy = cy - s * 1.2f;
            float sw = s * 1.0f, sh = s * 0.8f;
            g.FillRectangle(brush, sx, sy, sw, sh);
            g.DrawRectangle(pen, sx, sy, sw, sh);
            g.DrawLine(penThin, sx + sw / 2, sy, sx + sw / 2, sy + sh);

            // Arrow (import/export indicator)
            float arrX = cx - s * 1.2f, arrY = cy - s * 0.8f;
            // Up arrow
            g.DrawLine(pen, arrX, arrY + s * 0.6f, arrX, arrY);
            g.DrawLine(pen, arrX - s * 0.2f, arrY + s * 0.2f, arrX, arrY);
            g.DrawLine(pen, arrX + s * 0.2f, arrY + s * 0.2f, arrX, arrY);
        }

        // 👥 KHÁCH HÀNG – People
        private void DrawCustomerIcon(Graphics g, Rectangle bounds, Color clr)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float s  = bounds.Width * 0.35f;

            using var pen   = new Pen(clr, 2.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var brush = new SolidBrush(Color.FromArgb(35, clr));

            // Main person (center-left)
            float p1x = cx - s * 0.3f;
            // Head
            float headR = s * 0.38f;
            g.DrawEllipse(pen, p1x - headR, cy - s * 1.1f, headR * 2, headR * 2);
            // Body arc
            g.DrawArc(pen, p1x - s * 0.6f, cy - s * 0.15f, s * 1.2f, s * 1.2f, 180, 180);

            // Second person (center-right, slightly behind)
            float p2x = cx + s * 0.5f;
            float headR2 = s * 0.32f;
            g.DrawEllipse(pen, p2x - headR2, cy - s * 0.95f, headR2 * 2, headR2 * 2);
            g.DrawArc(pen, p2x - s * 0.5f, cy - s * 0.05f, s * 1.0f, s * 1.0f, 180, 180);

            // Document/card icon below
            float docX = cx - s * 0.5f, docY = cy + s * 0.65f;
            float docW = s * 1.0f, docH = s * 0.55f;
            g.FillRectangle(brush, docX, docY, docW, docH);
            g.DrawRectangle(pen, docX, docY, docW, docH);
            // lines on document
            using var penDoc = new Pen(clr, 1.5f);
            g.DrawLine(penDoc, docX + 5, docY + docH * 0.35f, docX + docW - 5, docY + docH * 0.35f);
            g.DrawLine(penDoc, docX + 5, docY + docH * 0.65f, docX + docW * 0.6f, docY + docH * 0.65f);
        }

        // 📄 LỊCH SỬ ĐƠN HÀNG - Receipt / Document with clock
        private void DrawOrderHistoryIcon(Graphics g, Rectangle bounds, Color clr)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float s  = bounds.Width * 0.35f;

            using var pen   = new Pen(clr, 2.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var brush = new SolidBrush(Color.FromArgb(35, clr));
            using var linePen = new Pen(clr, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            // Document paper
            float docW = s * 1.4f;
            float docH = s * 1.8f;
            float docX = cx - docW / 2;
            float docY = cy - docH / 2;

            g.FillRectangle(brush, docX, docY, docW, docH);
            g.DrawRectangle(pen, docX, docY, docW, docH);

            // Header line (thicker)
            using var thickPen = new Pen(clr, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(thickPen, docX + s * 0.3f, docY + s * 0.35f, docX + docW - s * 0.3f, docY + s * 0.35f);
            
            // Text lines
            for(int i = 0; i < 3; i++) {
                g.DrawLine(linePen, docX + s * 0.3f, docY + s * 0.8f + i * s * 0.35f, docX + docW - s * 0.3f, docY + s * 0.8f + i * s * 0.35f);
            }

            // A small clock/time icon at bottom right overlap
            float clockR = s * 0.45f;
            float clockX = docX + docW - s * 0.2f;
            float clockY = docY + docH - s * 0.1f;

            // Use a background for the clock to cover the document corner
            using var bgBrush = new SolidBrush(Color.White);
            g.FillEllipse(bgBrush, clockX - clockR, clockY - clockR, clockR * 2, clockR * 2);
            g.FillEllipse(brush, clockX - clockR, clockY - clockR, clockR * 2, clockR * 2);
            g.DrawEllipse(pen, clockX - clockR, clockY - clockR, clockR * 2, clockR * 2);
            
            // clock hands
            g.DrawLine(pen, clockX, clockY, clockX, clockY - clockR * 0.5f);
            g.DrawLine(pen, clockX, clockY, clockX + clockR * 0.3f, clockY + clockR * 0.3f);
        }

        // ═══════════════════════════════════════════════════════════════
        //  Helper types
        // ═══════════════════════════════════════════════════════════════
        private class MenuCardData
        {
            public Action<Graphics, Rectangle, Color> IconDraw { get; set; }
            public string Title    { get; set; }
            public string Subtitle { get; set; }
            public AppPage Page    { get; set; }
            public Color AccentClr { get; set; }
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  MenuCardPanel – Card bo góc with subtle border + shadow effect
    // ═══════════════════════════════════════════════════════════════════
    internal class MenuCardPanel : Panel
    {
        private readonly int _r;
        private readonly Color _borderColor;
        public bool IsHovered { get; set; }

        public MenuCardPanel(int r, Color borderClr)
        {
            _r = r;
            _borderColor = borderClr;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(2, 2, Width - 4, Height - 4);
            using var path = BuildPath(rect, _r);

            // Shadow
            if (IsHovered)
            {
                var shadowRect = new Rectangle(4, 4, Width - 4, Height - 4);
                using var shadowPath = BuildPath(shadowRect, _r);
                using var shadowBrush = new SolidBrush(Color.FromArgb(25, 0, 0, 0));
                g.FillPath(shadowBrush, shadowPath);
            }

            // Fill
            using var fillBrush = new SolidBrush(BackColor);
            g.FillPath(fillBrush, path);

            // Border
            float borderAlpha = IsHovered ? 0.5f : 0.15f;
            using var borderPen = new Pen(Color.FromArgb((int)(borderAlpha * 255), _borderColor), IsHovered ? 2f : 1.2f);
            g.DrawPath(borderPen, path);

            // Top accent bar
            int barH = IsHovered ? 5 : 4;
            using var barBrush = new SolidBrush(Color.FromArgb(IsHovered ? 220 : 160, _borderColor));
            using var barPath = new GraphicsPath();
            barPath.AddArc(rect.X, rect.Y, _r * 2, _r * 2, 180, 90);
            barPath.AddArc(rect.Right - _r * 2, rect.Y, _r * 2, _r * 2, 270, 90);
            barPath.AddLine(rect.Right, rect.Y + _r, rect.Right, rect.Y + barH);
            barPath.AddLine(rect.Right, rect.Y + barH, rect.X, rect.Y + barH);
            barPath.AddLine(rect.X, rect.Y + barH, rect.X, rect.Y + _r);
            barPath.CloseFigure();
            g.FillPath(barBrush, barPath);
        }

        private static GraphicsPath BuildPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X,         r.Y,          d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y,          d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d,   0, 90);
            p.AddArc(r.X,         r.Bottom - d, d, d,  90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  IconDrawPanel – custom icon drawing surface
    // ═══════════════════════════════════════════════════════════════════
    internal class IconDrawPanel : Panel
    {
        private readonly Action<Graphics, Rectangle, Color> _drawAction;
        private readonly Color _color;

        public IconDrawPanel(Action<Graphics, Rectangle, Color> drawAction, Color color)
        {
            _drawAction    = drawAction;
            _color         = color;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            _drawAction?.Invoke(e.Graphics, new Rectangle(0, 0, Width, Height), _color);
        }
    }
}