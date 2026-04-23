using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class ProductListPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;
        private readonly string        _brandName;

        private readonly Color MainBg     = Color.FromArgb(236, 248, 238);
        private readonly Color CardGreen  = Color.FromArgb(22, 115, 70);
        private readonly Color TextDark   = Color.FromArgb(28, 28, 28);
        private readonly Color TextMuted  = Color.FromArgb(110, 110, 110);
        private readonly Color White      = Color.White;
        private readonly Color CardBorder = Color.FromArgb(210, 230, 215);

        private readonly (string Name, long Price, int Stock, string ImgUrl)[] _products;
        
        private Label _lblCartText;
        private Panel _btnCartPanel;
        private int _cartItemCount;

        public ProductListPageBuilder(MainShellForm shell, Panel host, string brandName)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol  = SecurityProtocolType.Tls12;

            _shell     = shell;
            _host      = host;
            _brandName = string.IsNullOrWhiteSpace(brandName) ? "Apple" : brandName;
            _products  = GetProducts(_brandName);
        }

        private static (string Name, long Price, int Stock, string ImgUrl)[] GetProducts(string brand)
        {
            var dbProducts = Database.GetProductsByBrand(brand);
            return dbProducts.ToArray();
        }
        public void Build()
        {
            _host.BackColor = MainBg;

            BuildBackButton();
            BuildHeader();
            BuildTools();
            BuildGrid();
            if (_products.Length > 8)
            {
                BuildPagination();
            }
        }

        // ── Back button ─────────────────────────────────────────────────────
        private void BuildBackButton()
        {
            var btn = new Panel
            {
                Size      = new Size(110, 36),
                Location  = new Point(24, 16),
                BackColor = White,
                Cursor    = Cursors.Hand,
                Tag       = "back"
            };
            RoundCorners(btn, 10);
            _host.Controls.Add(btn);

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
                Location  = new Point(8, 0),
                Size      = new Size(24, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            btn.Controls.Add(arrow);

            var lbl = new Label
            {
                Text      = "Quay lại",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = TextDark,
                Location  = new Point(32, 0),
                Size      = new Size(70, 36),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            btn.Controls.Add(lbl);

            Action goBack = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Sales });
            btn.Click += (s, e) => goBack();
            foreach (Control c in btn.Controls) c.Click += (s, e) => goBack();

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(240, 250, 244);
            btn.MouseLeave += (s, e) => btn.BackColor = White;
        }

        // ── Titles ────────────────────────────────────────────────────────
        private void BuildHeader()
        {
            // Title
            _host.Controls.Add(new Label
            {
                Text      = $"DANH SÁCH ĐIỆN THOẠI {_brandName.ToUpper()}",
                Font      = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = TextDark,
                Location  = new Point(0, 30),
                Size      = new Size(_host.Width, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            // Subtitle
            // Adjust subtitle word based on brand
            string deviceType = _brandName.Equals("Apple", StringComparison.OrdinalIgnoreCase) ? "iPhone" : _brandName;
            _host.Controls.Add(new Label
            {
                Text      = $"(Đang xem danh sách các mẫu {deviceType} hiện có)",
                Font      = new Font("Segoe UI", 10.5f),
                ForeColor = TextDark,
                Location  = new Point(0, 70),
                Size      = new Size(_host.Width, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
        }

        // ── Search & Filter ────────────────────────────────────────────────
        private void BuildTools()
        {
            int topY = 110;
            int padx = 40;

            // Search Bar
            var pnlSearch = new Panel
            {
                Size      = new Size(500, 38),
                Location  = new Point(padx, topY),
                BackColor = White
            };
            RoundCorners(pnlSearch, 19);
            _host.Controls.Add(pnlSearch);

            pnlSearch.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(CardBorder, 1.5f);
                var rect = new Rectangle(0, 0, pnlSearch.Width - 1, pnlSearch.Height - 1);
                using var path = RoundedRect(rect, 19);
                g.DrawPath(pen, path);
            };

            var txtSearch = new TextBox
            {
                Text        = "Tìm kiếm mẫu máy...",
                Font        = new Font("Segoe UI", 10f),
                ForeColor   = TextMuted,
                Location    = new Point(20, 9),
                Size        = new Size(440, 20),
                BorderStyle = BorderStyle.None,
                BackColor   = White
            };
            txtSearch.GotFocus  += (s, e) => { if (txtSearch.Text == "Tìm kiếm mẫu máy...") { txtSearch.Text = ""; txtSearch.ForeColor = TextDark; } };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Tìm kiếm mẫu máy..."; txtSearch.ForeColor = TextMuted; } };
            pnlSearch.Controls.Add(txtSearch);

            pnlSearch.Controls.Add(new Label { Text = "🔍", Font = new Font("Segoe UI Emoji", 12f), ForeColor = TextMuted, Location = new Point(460, 0), Size = new Size(40, 38), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });

            // Sort Label
            var lblSort = new Label
            {
                Text      = "Sắp xếp theo:",
                Font      = new Font("Segoe UI", 10f),
                ForeColor = TextDark,
                Location  = new Point(_host.Width - padx - 420, topY + 8),
                Size      = new Size(110, 24),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(lblSort);

            // Sort Dropdown (Mock using Panel + Label for styling)
            var pnlSort = new Panel
            {
                Size      = new Size(130, 38),
                Location  = new Point(_host.Width - padx - 306, topY),
                BackColor = White,
                Cursor    = Cursors.Hand
            };
            RoundCorners(pnlSort, 19);
            _host.Controls.Add(pnlSort);

            pnlSort.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(CardBorder, 1.5f);
                var rect = new Rectangle(0, 0, pnlSort.Width - 1, pnlSort.Height - 1);
                using var path = RoundedRect(rect, 19);
                g.DrawPath(pen, path);

                // Down arrow
                using var arrowPen = new Pen(TextMuted, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                int ax = pnlSort.Width - 24;
                int ay = 16;
                g.DrawLine(arrowPen, ax, ay, ax + 5, ay + 5);
                g.DrawLine(arrowPen, ax + 5, ay + 5, ax + 10, ay);
            };

            // ── Cart Button (Tools Row) ──
            _cartItemCount = 0;
            foreach (var item in _shell.GetCartItems()) _cartItemCount += item.Qty;

            _btnCartPanel = new Panel
            {
                Size      = new Size(160, 42),
                Location  = new Point(_host.Width - padx - 160, topY - 2),
                BackColor = CardGreen,
                Cursor    = Cursors.Hand
            };
            RoundCorners(_btnCartPanel, 21);
            _host.Controls.Add(_btnCartPanel);

            var cartIcon = new Label
            {
                Text      = "🛒",
                Font      = new Font("Segoe UI Emoji", 13f),
                ForeColor = White,
                Location  = new Point(16, 10),
                Size      = new Size(30, 24),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };
            _btnCartPanel.Controls.Add(cartIcon);

            _lblCartText = new Label
            {
                Text      = $"Giỏ hàng ({_cartItemCount})",
                Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = White,
                Location  = new Point(48, 10),
                Size      = new Size(100, 24),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _btnCartPanel.Controls.Add(_lblCartText);

            Action goCart = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.Cart });
            _btnCartPanel.Click += (s, e) => goCart();
            cartIcon.Click += (s, e) => goCart();
            _lblCartText.Click += (s, e) => goCart();

            Action enterHover = () => _btnCartPanel.BackColor = Color.FromArgb(34, 135, 85);
            Action leaveHover = () => _btnCartPanel.BackColor = CardGreen;

            _btnCartPanel.MouseEnter += (s, e) => enterHover();
            _btnCartPanel.MouseLeave += (s, e) => leaveHover();
            cartIcon.MouseEnter += (s, e) => enterHover();
            cartIcon.MouseLeave += (s, e) => leaveHover();
            _lblCartText.MouseEnter += (s, e) => enterHover();
            _lblCartText.MouseLeave += (s, e) => leaveHover();
        }

        // ── Grid ─────────────────────────────────────────────────────────────
        private void BuildGrid()
        {
            int cols = 4, rows = 2;
            int padX = 40, topY = 165;
            int gapX = 16, gapY = 16;
            
            // Calc width and height based on the available space minus padding and gaps
            int gridW = _host.Width - padX * 2;
            // Height minus top offset, pagination offset (about 60px) and gaps
            int gridH = _host.Height - topY - 70;
            
            int cardW = (gridW - gapX * (cols - 1)) / cols;
            int cardH = (gridH - gapY * (rows - 1)) / rows;

            for (int i = 0; i < _products.Length; i++)
            {
                int col = i % cols, row = i / cols;
                int cx  = padX + col * (cardW + gapX);
                int cy  = topY + row * (cardH + gapY);
                BuildProductCard(cx, cy, cardW, cardH, _products[i]);
            }
        }

        // ── Product Card ──────────────────────────────────────────────────────
        private void BuildProductCard(int x, int y, int w, int h, (string Name, long Price, int Stock, string ImgUrl) prod)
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
                using var pen = new Pen(hovered ? CardGreen : CardBorder, hovered ? 2.5f : 1.5f);
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = RoundedRect(rect, 18);
                g.DrawPath(pen, path);
            };

            card.MouseEnter += (s, e) => { hovered = true; card.Invalidate(); };
            card.MouseLeave += (s, e) => { hovered = false; card.Invalidate(); };

            // Image
            int imgH = (int)(h * 0.65);
            var pic = new PictureBox
            {
                Size     = new Size(w - 20, imgH - 10),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor= Color.Transparent
            };
            card.Controls.Add(pic);
            System.Threading.Tasks.Task.Run(() => 
            { 
                try 
                { 
                    // Load từ file local (giống ở Brand logo)
                    string basePath = System.Windows.Forms.Application.StartupPath;
                    if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                        basePath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, @"..\..\..\");

                    if (!string.IsNullOrEmpty(prod.ImgUrl))
                    {
                        string fullPath = System.IO.Path.Combine(basePath, prod.ImgUrl);
                        if (System.IO.File.Exists(fullPath))
                            pic.Load(fullPath);
                        else
                            pic.ImageLocation = prod.ImgUrl; // fallback thử load như url web
                    }
                } 
                catch { } 
            });

            // Name
            card.Controls.Add(new Label
            {
                Text      = prod.Name,
                Font      = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = TextDark,
                Location  = new Point(0, imgH + 10),
                Size      = new Size(w, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            // Price - styled green
            card.Controls.Add(new Label
            {
                Text      = $"Giá: {prod.Price:N0} ₫",
                Font      = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = CardGreen,
                Location  = new Point(0, imgH + 42),
                Size      = new Size(w, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });


            // Click handling for card
            var args = new NavigationArgs
            {
                Page        = AppPage.ProductDetail,
                ProductName = prod.Name,
                Price       = prod.Price,
                Stock       = prod.Stock,
                ImgUrl      = prod.ImgUrl,
                BrandName   = _brandName
            };
            Action nav = () => _shell.NavigateTo(args);
            card.Click += (s, e) => nav();
            foreach (Control c in card.Controls)
            {
                c.Click += (s, e) => nav();
                c.MouseEnter += (s, e) => { hovered = true; card.Invalidate(); };
                c.MouseLeave += (s, e) => { hovered = false; card.Invalidate(); };
            }
        }

        // ── Pagination ────────────────────────────────────────────────────────
        private void BuildPagination()
        {
            var pnl = new Panel
            {
                Size      = new Size(200, 30),
                Location  = new Point((_host.Width - 200) / 2, _host.Height - 45),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(pnl);

            string[] pages = { "1", "2", "3", "..." };
            int pw = 28;
            int px = (200 - (pw * pages.Length)) / 2;

            for (int i = 0; i < pages.Length; i++)
            {
                bool isFirst = (i == 0);
                var lbl = new Label
                {
                    Text      = pages[i],
                    Font      = new Font("Segoe UI", 9.5f, isFirst ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = isFirst ? White : TextDark,
                    BackColor = isFirst ? CardGreen : Color.Transparent,
                    Size      = new Size(pw, pw),
                    Location  = new Point(px + i * pw, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor    = pages[i] == "..." ? Cursors.Default : Cursors.Hand
                };

                if (isFirst)
                    RoundCorners(lbl, 6);

                pnl.Controls.Add(lbl);
            }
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
}
