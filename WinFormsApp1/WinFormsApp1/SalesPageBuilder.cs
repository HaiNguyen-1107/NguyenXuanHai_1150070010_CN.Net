using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class SalesPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;

        private readonly Color CardGreen  = Color.FromArgb(22, 115, 70);
        private readonly Color MainBg     = Color.FromArgb(236, 248, 238);
        private readonly Color TextDark   = Color.FromArgb(28, 28, 28);
        private readonly Color TextMuted  = Color.FromArgb(110, 110, 110);
        private readonly Color White      = Color.White;
        private readonly Color CardBorder = Color.FromArgb(210, 230, 215);

        // (Name, Subtitle, LogoPath)
        private List<(string Name, string Sub, string LogoPath)> _categories = new();

        public SalesPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.BackColor = MainBg;

           
            BuildTitle();
            BuildCategoryGrid();
        }

        // ── Back button ─────────────────────────────────────────────────────
        private void BuildBackButton()
        {
            var btn = new Panel
            {
                Size      = new Size(200, 36),
                Location  = new Point(24, 16),
                BackColor = White,
                Cursor    = Cursors.Hand,
                Tag       = "back"
            };
            RoundCorners(btn, 10);
            _host.Controls.Add(btn);

            // border via Paint
            btn.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(CardBorder, 1.5f);
                var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
                using var path = RoundedRect(rect, 10);
                g.DrawPath(pen, path);
            };

            var arrow = new Label
            {
                Text      = "←",
                Font      = new Font("Segoe UI", 11f),
                ForeColor = CardGreen,
                Location  = new Point(10, 0),
                Size      = new Size(24, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            btn.Controls.Add(arrow);

            var lbl = new Label
            {
                Text      = "Quay lại Màn hình chính",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = TextDark,
                Location  = new Point(34, 0),
                Size      = new Size(160, 36),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            btn.Controls.Add(lbl);

            Action goBack = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Dashboard });
            btn.Click += (s, e) => goBack();
            foreach (Control c in btn.Controls) c.Click += (s, e) => goBack();

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(240, 250, 244);
            btn.MouseLeave += (s, e) => btn.BackColor = White;
        }

        // ── Title ────────────────────────────────────────────────────────────
        private void BuildTitle()
        {
            var pnl = new Panel
            {
                Location  = new Point(0, 16),
                Size      = new Size(_host.Width, 56),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(pnl);

            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                string text = "DANH MỤC SẢN PHẨM";
                using var f = new Font("Segoe UI", 22f, FontStyle.Bold);
                using var br = new SolidBrush(TextDark);

                SizeF size = g.MeasureString(text, f);
                float startX = (pnl.Width - size.Width) / 2f;
                float y = (pnl.Height - size.Height) / 2f;

                g.DrawString(text, f, br, startX, y);
            };
        }

        // ── Grid ─────────────────────────────────────────────────────────────
        private void BuildCategoryGrid()
        {
            // Nạp dữ liệu tự động từ bảng Brands trong CSDL
            _categories = Database.GetBrands();

            int cols = 3;
            // Nếu có dữ liệu thì chia thành nhiều dòng tùy biến, nếu không thì mặc định 2 dòng cho đẹp giao diện trống
            int rows = Math.Max(2, (int)Math.Ceiling(_categories.Count / (double)cols));
            
            int padX = 60, topY = 80;
            int gapX = 20, gapY = 20;
            int cardW = (_host.Width  - padX * 2 - gapX * (cols - 1)) / cols;
            int cardH = (_host.Height - topY - 24 - gapY * (rows - 1)) / rows;

            for (int i = 0; i < _categories.Count; i++)
            {
                int col = i % cols, row = i / cols;
                int cx  = padX + col * (cardW + gapX);
                int cy  = topY + row * (cardH + gapY);
                BuildCard(cx, cy, cardW, cardH, _categories[i]);
            }
        }

        // ── Single card ───────────────────────────────────────────────────────
        private void BuildCard(int x, int y, int w, int h,
            (string Name, string Sub, string LogoPath)  cat)
        {
            var card = new Panel
            {
                Size      = new Size(w, h),
                Location  = new Point(x, y),
                BackColor = White,
                Cursor    = Cursors.Hand
            };
            RoundCorners(card, 18);
            _host.Controls.Add(card);

            bool hovered = false;
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                // shadow-like border
                using var pen = new Pen(hovered ? CardGreen : CardBorder, hovered ? 2f : 1.5f);
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = RoundedRect(rect, 18);
                g.DrawPath(pen, path);
            };

            card.MouseEnter += (s, e) =>
            {
                hovered = true;
                card.BackColor = Color.FromArgb(242, 252, 245);
                card.Invalidate();
            };
            card.MouseLeave += (s, e) =>
            {
                hovered = false;
                card.BackColor = White;
                card.Invalidate();
            };

            // Image Logo (load từ Database qua đường dẫn ảnh)
            int logoSize = Math.Min(w, h) / 2;
            logoSize = Math.Max(56, Math.Min(logoSize, 80));
            int logoW = w - 40; 
            int logoX = (w - logoW) / 2;
            int logoY = (h - logoSize) / 2 - 18;

            var picLogo = new PictureBox
            {
                Size      = new Size(logoW, logoSize),
                Location  = new Point(logoX, logoY),
                SizeMode  = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            
            // Xử lý đọc file ảnh
            System.Threading.Tasks.Task.Run(() => 
            {
                try 
                {
                    string basePath = Application.StartupPath;
                    if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                        basePath = System.IO.Path.Combine(Application.StartupPath, @"..\..\..\");
                    
                    if (!string.IsNullOrEmpty(cat.LogoPath))
                    {
                        string fullPath = System.IO.Path.Combine(basePath, cat.LogoPath);
                        if (System.IO.File.Exists(fullPath)) 
                        {
                            picLogo.Load(fullPath);
                        }
                    }
                } 
                catch { } 
            });

            card.Controls.Add(picLogo);

            // Brand name
            card.Controls.Add(new Label
            {
                Text      = cat.Name,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = TextDark,
                Location  = new Point(0, h - 52),
                Size      = new Size(w, 22),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            // Subtitle
            card.Controls.Add(new Label
            {
                Text      = cat.Sub,
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = TextMuted,
                Location  = new Point(0, h - 30),
                Size      = new Size(w, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            // Click navigation
            // Nếu tên hãng là "PHỤ KIỆN", trang ProductList sẽ nhận diện để hiển thị đúng
            Action nav = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.ProductList, BrandName = cat.Name });
            card.Click += (s, e) => nav();
            foreach (Control c in card.Controls) c.Click += (s, e) => nav();
        }





        // ── Helpers ───────────────────────────────────────────────────────────
        private static void RoundCorners(Control ctrl, int radius)
        {
            ctrl.Region = new Region(RoundedRect(new Rectangle(0, 0, ctrl.Width, ctrl.Height), radius));
        }

        private static GraphicsPath RoundedRect(Rectangle r, int rad)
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

    // Extension for Graphics.FillRoundedRectangle
    internal static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, SolidBrush brush,
            float x, float y, float width, float height, float radius)
        {
            using var path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + width - d, y, d, d, 270, 90);
            path.AddArc(x + width - d, y + height - d, d, d, 0, 90);
            path.AddArc(x, y + height - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(brush, path);
        }
    }
}
