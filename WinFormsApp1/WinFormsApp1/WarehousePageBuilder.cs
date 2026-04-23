using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class WarehousePageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;

        private readonly Color CardGreen  = Color.FromArgb(22, 115, 70);
        private readonly Color MainBg     = Color.FromArgb(236, 248, 238);
        private readonly Color TextDark   = Color.FromArgb(28, 28, 28);
        private readonly Color TextMuted  = Color.FromArgb(110, 110, 110);
        private readonly Color White      = Color.White;
        private readonly Color CardBorder = Color.FromArgb(210, 230, 215);

        // Dữ liệu hãng lấy từ CSDL (giống SalesPageBuilder)
        private List<(string Name, string Sub, string LogoPath)> _categories = new();

        public WarehousePageBuilder(MainShellForm shell, Panel host)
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

                string text = "THÔNG TIN TỒN KHO";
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
            // Nạp dữ liệu từ CSDL (dùng chung bảng Brands)
            _categories = Database.GetBrands();

            int cols = 3;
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
            (string Name, string Sub, string LogoPath) cat)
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

            // Logo: load ảnh từ file (giống SalesPageBuilder)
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

            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    string basePath = System.Windows.Forms.Application.StartupPath;
                    if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                        basePath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, @"..\..\..\");

                    if (!string.IsNullOrEmpty(cat.LogoPath))
                    {
                        string fullPath = System.IO.Path.Combine(basePath, cat.LogoPath);
                        if (System.IO.File.Exists(fullPath))
                            picLogo.Load(fullPath);
                    }
                }
                catch { }
            });

            card.Controls.Add(picLogo);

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

            // Click → sang trang chi tiết kho theo hãng
            Action nav = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.WarehouseDetail, BrandName = cat.Name });
            card.Click += (s, e) => nav();
            foreach (Control c in card.Controls) c.Click += (s, e) => nav();
        }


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
}
