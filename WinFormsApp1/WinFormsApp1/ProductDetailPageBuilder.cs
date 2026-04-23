using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class ProductDetailPageBuilder
    {
        private readonly MainShellForm  _shell;
        private readonly Panel          _host;
        private readonly NavigationArgs _args;

        private readonly Color C_MainBg     = Color.FromArgb(240, 250, 243); // light green bg, matched to image 2
        private readonly Color C_GreenDark  = Color.FromArgb(28,  105, 55);
        private readonly Color C_GreenBtn   = Color.FromArgb(83, 155, 110);
        private readonly Color C_Text       = Color.FromArgb(33,   33, 33);
        private readonly Color C_Muted      = Color.FromArgb(110, 110, 110);
        private readonly Color C_Border     = Color.FromArgb(190, 220, 200); // clear green border
        private readonly Color C_Highlight  = Color.FromArgb(226, 243, 230); // table bg slightly green
        private readonly Color C_Blue       = Color.FromArgb(100, 130, 170); // for titan xanh

        private string _selColor   = "";
        private string _selStorage = "";
        private Panel  _pColors, _pStorage;

        private System.Collections.Generic.List<(string Name, Color Clr)> _colors = new System.Collections.Generic.List<(string Name, Color Clr)>();
        private System.Collections.Generic.List<string> _storages = new System.Collections.Generic.List<string>();
        private System.Collections.Generic.List<(int VariantID, string Capacity, string ColorName, long Price, int Stock)> _variants;
        private Label _lblPrice;
        private Label _lblStock;

        public ProductDetailPageBuilder(MainShellForm shell, Panel host, NavigationArgs args)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol  = SecurityProtocolType.Tls12;
            _shell = shell;
            _host  = host;
            _args  = args;

            _variants = Database.GetProductVariants(_args.ProductName);
            if (_variants != null && _variants.Count > 0)
            {
                var uniqueCapacities = new System.Collections.Generic.HashSet<string>();
                var uniqueColors = new System.Collections.Generic.HashSet<string>();
                foreach (var v in _variants) {
                    if(!string.IsNullOrEmpty(v.Capacity)) uniqueCapacities.Add(v.Capacity);
                    if(!string.IsNullOrEmpty(v.ColorName)) uniqueColors.Add(v.ColorName);
                }
                _storages = new System.Collections.Generic.List<string>(uniqueCapacities);
                if (_storages.Count > 0) _selStorage = _storages[0];

                foreach(var c in uniqueColors) {
                    _colors.Add((c, GetColorFromName(c)));
                }
                if (_colors.Count > 0) _selColor = _colors[0].Name;
            }
        }

        private Color GetColorFromName(string name) {
            string lower = name.ToLower();
            if(lower.Contains("trắng") || lower.Contains("white") || lower.Contains("bạc") || lower.Contains("silver")) return Color.WhiteSmoke;
            if(lower.Contains("xanh") || lower.Contains("blue")) return Color.FromArgb(100, 130, 170);
            if(lower.Contains("đỏ") || lower.Contains("red")) return Color.Firebrick;
            if(lower.Contains("vàng") || lower.Contains("gold")) return Color.Gold;
            if(lower.Contains("xám") || lower.Contains("gray") || lower.Contains("titan")) return Color.DarkGray;
            if(lower.Contains("tím") || lower.Contains("purple")) return Color.Purple;
            if(lower.Contains("hồng") || lower.Contains("pink")) return Color.LightPink;
            return Color.FromArgb(65, 65, 70); // Đen, Dark
        }

        public void Build()
        {
            _host.BackColor = C_MainBg;
            BuildHeader();
            BuildBody();
        }

        private void BuildHeader()
        {
            const int PL = 60;
            Control btnBack;
            
            // Redesigned Back Button (Rounded Rect style)
            var pnlBack = new DetailRPanel(10) { Location = new Point(PL, 18), Size = new Size(110, 36), BackColor = Color.White, Cursor = Cursors.Hand };
            _host.Controls.Add(pnlBack);
            
            pnlBack.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(C_Border, 1.5f);
                var rect = new Rectangle(0, 0, pnlBack.Width - 1, pnlBack.Height - 1);
                using var path = pnlBack.GetP(rect, 10);
                e.Graphics.DrawPath(pen, path);
            };

            var arrow = new Label { Text = "←", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = C_GreenDark, Location = new Point(8, 0), Size = new Size(24, 36), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlBack.Controls.Add(arrow);

            var lblBack = new Label { Text = "Quay lại", Font = new Font("Segoe UI", 9.5f), ForeColor = C_Text, Location = new Point(32, 0), Size = new Size(70, 36), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlBack.Controls.Add(lblBack);
            
            Action backA = () => _shell.NavigateTo(new NavigationArgs { Page = AppPage.ProductList, BrandName = _args.BrandName });
            pnlBack.Click += (s, e) => backA();
            arrow.Click  += (s, e) => backA();
            lblBack.Click += (s, e) => backA();

            pnlBack.MouseEnter += (s, e) => pnlBack.BackColor = Color.FromArgb(240, 250, 244);
            pnlBack.MouseLeave += (s, e) => pnlBack.BackColor = Color.White;
            foreach (Control c in pnlBack.Controls) {
                c.MouseEnter += (s, e) => pnlBack.BackColor = Color.FromArgb(240, 250, 244);
                c.MouseLeave += (s, e) => pnlBack.BackColor = Color.White;
            }

            btnBack = pnlBack; // For Z-order later

            // Title
            _host.Controls.Add(new Label
            {
                Text      = "THÔNG TIN CHI TIẾT SẢN PHẨM",
                Font      = new Font("Segoe UI", 16.5f, FontStyle.Bold),
                ForeColor = C_Text,
                Location  = new Point(0, 16),
                Size      = new Size(_host.Width, 38),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            // Subtitle
            _host.Controls.Add(new Label
            {
                Text      = _args.ProductName,
                Font      = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = C_Text,
                Location  = new Point(0, 48),
                Size      = new Size(_host.Width, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            
            btnBack.BringToFront(); // Fix: Force to front of Z-order so it doesn't get eclipsed by the wide Title labels
        }

        private void BuildBody()
        {
            const int PL    = 60;
            const int PR    = 60;
            const int GAP   = 24;
            const int TOP   = 114;
            
            int totalW = _host.Width - PL - PR;
            int leftW  = 340; 
            int rightW = totalW - leftW - GAP;
            int bodyH  = _host.Height - TOP - 24;

            // Left Card
            var leftCard = new DetailRPanel(16) { 
                Location = new Point(PL, TOP), Size = new Size(leftW, bodyH), 
                BackColor = Color.White, BorderColor = C_Border, BorderSize = 1.5f 
            };
            _host.Controls.Add(leftCard);
            BuildLeftCard(leftCard, leftW, bodyH);

            // Right Cards Stack
            int cardHTop = 210;
            int cardHBot = bodyH - cardHTop - GAP;

            var rightCardTop = new DetailRPanel(16) { 
                Location = new Point(PL + leftW + GAP, TOP), Size = new Size(rightW, cardHTop), 
                BackColor = Color.White, BorderColor = C_Border, BorderSize = 1.5f 
            };
            _host.Controls.Add(rightCardTop);
            BuildRightCardTop(rightCardTop, rightW, cardHTop);

            var rightCardBot = new DetailRPanel(16) { 
                Location = new Point(PL + leftW + GAP, TOP + cardHTop + GAP), Size = new Size(rightW, cardHBot), 
                BackColor = Color.White, BorderColor = C_Border, BorderSize = 1.5f 
            };
            _host.Controls.Add(rightCardBot);
            BuildRightCardBot(rightCardBot, rightW, cardHBot);
        }

        private void BuildLeftCard(Panel p, int w, int h)
        {
            int pad = 24;
            int imgW = w - pad * 2;
            int imgH = 340;

            // Inner image box
            var imgBox = new DetailRPanel(14) { 
                Location = new Point(pad, pad), Size = new Size(imgW, imgH), 
                BackColor = Color.White, BorderColor = Color.FromArgb(230, 230, 230), BorderSize = 1.2f 
            };
            p.Controls.Add(imgBox);

            var pic = new PictureBox { Location = new Point(20, 20), Size = new Size(imgW - 40, imgH - 40), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
            imgBox.Controls.Add(pic);
            
            string basePath = System.Windows.Forms.Application.StartupPath;
            if (!System.IO.Directory.Exists(System.IO.Path.Combine(basePath, "Images")))
                basePath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, @"..\..\..\");

            if (!string.IsNullOrEmpty(_args.ImgUrl))
            {
                string fullPath = System.IO.Path.Combine(basePath, _args.ImgUrl);
                if (System.IO.File.Exists(fullPath))
                    pic.Load(fullPath);
                else
                    System.Threading.Tasks.Task.Run(() => { try { pic.ImageLocation = _args.ImgUrl; } catch { } });
            }

            int y = pad + imgH + 24;

            // Separator Line
            p.Controls.Add(new Panel { Location = new Point(30, y), Size = new Size(w - 60, 1), BackColor = Color.FromArgb(230, 230, 230) });
            y += 24;

            // Lấy giá và tồn kho dựa trên Capacity đã chọn (hoặc args mặc định)
            long currentPrice = _args.Price;
            int currentStock = _args.Stock;
            if (_variants != null && _variants.Count > 0)
            {
                var v = _variants.Find(x => x.Capacity == _selStorage && x.ColorName == _selColor);
                if (v.VariantID > 0) { currentPrice = v.Price; currentStock = v.Stock; }
            }

            // Price
            _lblPrice = new Label { Text = $"Giá: {currentPrice:N0} đ", Font = new Font("Segoe UI", 17f, FontStyle.Bold), ForeColor = C_Text, Location = new Point(0, y), Size = new Size(w, 36), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            p.Controls.Add(_lblPrice);
            y += 40;

            // Stock
            _lblStock = new Label { Text = $"Tình trạng kho: {currentStock} chiếc", Font = new Font("Segoe UI", 10.5f), ForeColor = C_Text, Location = new Point(0, y), Size = new Size(w, 24), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            p.Controls.Add(_lblStock);
            y += 36;

            int btnW = w - 48; // padding 24 each side

            // Add To Cart Button
            var btnCart = new DetailRPanel(10) {
                Location = new Point(24, y), Size = new Size(btnW, 44),
                BackColor = C_GreenBtn, Cursor = Cursors.Hand
            };
            p.Controls.Add(btnCart);
            var lblCart = new Label { 
                Text = "🛒 Thêm vào giỏ hàng", Font = new Font("Segoe UI", 12f, FontStyle.Bold), 
                ForeColor = Color.White, Location = new Point(0,0), Size = new Size(btnW, 44), 
                TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor=Cursors.Hand 
            };
            btnCart.Controls.Add(lblCart);

            Action addToCart = () => 
            {
                long pPrice = _args.Price;
                int variantId = 0;
                if (_variants != null && _variants.Count > 0)
                {
                    var vx = _variants.Find(x => x.Capacity == _selStorage && x.ColorName == _selColor);
                    if (vx.VariantID > 0) { pPrice = vx.Price; variantId = vx.VariantID; }
                }
                
                _shell.AddToCart(new CartItem 
                { 
                    Name      = _args.ProductName, 
                    UnitPrice = pPrice, 
                    Color     = _selColor, 
                    Storage   = _selStorage, 
                    Qty       = 1, 
                    ImgUrl    = _args.ImgUrl,
                    VariantID = variantId,
                    Stock     = variantId > 0 ? _variants.Find(x => x.VariantID == variantId).Stock : _args.Stock
                });
                MessageBox.Show("Đã thêm vào giỏ hàng!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            btnCart.Click += (s, e) => addToCart();
            lblCart.Click += (s, e) => addToCart();

            Action enter2 = () => btnCart.BackColor = Color.FromArgb(60, 125, 85);
            Action leave2 = () => btnCart.BackColor = C_GreenBtn;
            btnCart.MouseEnter += (s, e) => enter2();
            lblCart.MouseEnter += (s, e) => enter2();
            btnCart.MouseLeave += (s, e) => leave2();
            lblCart.MouseLeave += (s, e) => leave2();
        }

        private void BuildRightCardTop(Panel p, int w, int h)
        {
            L(p, "LỰA CHỌN MÀU SẮC & DUNG LƯỢNG", new Font("Segoe UI", 13.5f, FontStyle.Bold), C_Text, new Point(0, 24), new Size(w, 30), ContentAlignment.MiddleCenter);

            int groupW = 440; 
            int startX = (w - groupW) / 2;
            int yColor = 76;

            L(p, "Màu sắc:", new Font("Segoe UI", 11f), C_Text, new Point(startX + 10, yColor + 14), new Size(95, 30));
            
            _pColors = new Panel { Location = new Point(startX + 120, yColor), Size = new Size(320, 60), BackColor = Color.Transparent };
            p.Controls.Add(_pColors);
            DrawColors(_pColors);

            int yStore = 150;
            L(p, "Dung lượng:", new Font("Segoe UI", 11f), C_Text, new Point(startX + 10, yStore + 6), new Size(120, 30));
            
            _pStorage = new Panel { Location = new Point(startX + 140, yStore), Size = new Size(300, 40), BackColor = Color.Transparent };
            p.Controls.Add(_pStorage);
            DrawStorage(_pStorage);
        }

        private void DrawColors(Panel container)
        {
            container.Controls.Clear();
            int x = 0;
            foreach (var c in _colors)
            {
                bool sel = c.Name == _selColor;
                var colorGroup = new Panel { Location = new Point(x, 0), Size = new Size(80, 60), BackColor = Color.Transparent };
                container.Controls.Add(colorGroup);

                var circle = new Panel { Size = new Size(36, 36), Location = new Point(22, 0), BackColor = Color.Transparent, Cursor = Cursors.Hand };
                var cLocal = c;
                circle.Paint += (s, e) => {
                    var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                    if (sel) {
                        using var p2 = new Pen(C_GreenBtn, 1.5f); g.DrawEllipse(p2, 1, 1, 33, 33);
                        using var br = new SolidBrush(cLocal.Clr); g.FillEllipse(br, 4, 4, 27, 27);
                        using var pen = new Pen(Color.FromArgb(180, 180, 180), 1f); g.DrawEllipse(pen, 4, 4, 27, 27);
                    } else {
                        using var br = new SolidBrush(cLocal.Clr); g.FillEllipse(br, 4, 4, 27, 27);
                        using var pen = new Pen(Color.FromArgb(180, 180, 180), 1f); g.DrawEllipse(pen, 4, 4, 27, 27);
                    }
                };
                
                string cn = c.Name;
                Action selectAction = () => { _selColor = cn; DrawColors(container); };
                circle.Click += (s, e) => selectAction();

                L(colorGroup, c.Name, new Font("Segoe UI", 9f, sel ? FontStyle.Bold : FontStyle.Regular), C_Text, new Point(0, 40), new Size(80, 20), ContentAlignment.TopCenter);
                colorGroup.Controls.Add(circle);
                
                foreach(Control ctrl in colorGroup.Controls) ctrl.Click += (s,e) => selectAction();
                colorGroup.Click += (s,e) => selectAction();

                x += 80;
            }
        }

        private void DrawStorage(Panel container)
        {
            container.Controls.Clear();
            int x = 2; // Offset to prevent left edge border clipping
            foreach (var st in _storages)
            {
                bool sel = st == _selStorage;
                var pill = new DetailRPanel(10) { 
                    Location = new Point(x, 0), Size = new Size(76, 38), 
                    BackColor = sel ? C_Highlight : Color.White, Cursor = Cursors.Hand,
                    BorderColor = sel ? C_GreenDark : Color.FromArgb(180, 180, 180), BorderSize = 1.5f
                };
                container.Controls.Add(pill);

                var lbl = new Label { Text = st, Font = new Font("Segoe UI", 10.5f, sel ? FontStyle.Bold : FontStyle.Regular), ForeColor = C_Text, Size = new Size(76, 38), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
                pill.Controls.Add(lbl);

                string stLocal = st;
                Action selectAction = () => { _selStorage = stLocal; DrawStorage(container); UpdatePriceAndStock(); };
                pill.Click += (s, e) => selectAction();
                lbl.Click += (s, e) => selectAction();
                
                x += 92;
            }
        }

        private void UpdatePriceAndStock()
        {
            if (_lblPrice == null || _lblStock == null || _variants == null || _variants.Count == 0) return;
            var v = _variants.Find(x => x.Capacity == _selStorage && x.ColorName == _selColor);
            if (v.VariantID > 0)
            {
                _lblPrice.Text = $"Giá: {v.Price:N0} đ";
                _lblStock.Text = $"Tình trạng kho: {v.Stock} chiếc";
            }
        }

        private void BuildRightCardBot(Panel p, int w, int h)
        {
            L(p, "THÔNG SỐ KỸ THUẬT CHI TIẾT", new Font("Segoe UI", 13.5f, FontStyle.Bold), C_Text, new Point(0, 20), new Size(w, 30), ContentAlignment.MiddleCenter);

            int innerY = 70;
            int innerH = h - 70 - 24;

            // Expand Table to full width (minus padding)
            int tableX = 32;
            int tableW = w - 64;

            var tableFrame = new DetailRPanel(12) {
                Location = new Point(tableX, innerY), Size = new Size(tableW, innerH),
                BackColor = Color.White, BorderColor = C_Border, BorderSize = 1.5f 
            };
            p.Controls.Add(tableFrame);

            // Header row
            int headerH = 36;
            var hRow = new Panel { Size = new Size(tableW - 2, headerH), Location = new Point(1, 1), BackColor = C_Highlight };
            tableFrame.Controls.Add(hRow);
            
            int col1W = 140;
            L(hRow, "Thông số", new Font("Segoe UI", 10f, FontStyle.Bold), C_Text, new Point(0, 0), new Size(col1W, headerH), ContentAlignment.MiddleCenter);
            L(hRow, "Chi tiết", new Font("Segoe UI", 10f, FontStyle.Bold), C_Text, new Point(col1W + 10, 0), new Size(tableW - col1W - 20, headerH), ContentAlignment.MiddleLeft);

            // Header bottom border
            tableFrame.Controls.Add(new Panel { Size = new Size(tableW - 2, 1), Location = new Point(1, headerH + 1), BackColor = C_Border });

            // Scrollable area for rows
            var tableContent = new Panel { 
                Location = new Point(1, headerH + 2), 
                Size = new Size(tableW - 2, innerH - headerH - 3), 
                AutoScroll = true, 
                BackColor = Color.White 
            };
            tableFrame.Controls.Add(tableContent);

            var (t1, t2) = GetSpecs(_args.ProductName);

            int ry = 0; // Starts at 0 inside the scrollable panel
            for(int i = 0; i < t1.Length; i++)
            {
                int wrapWidth = tableW - col1W - 24 - 15;
                var dummy = new Label { Text = t2[i], Font = new Font("Segoe UI", 9.5f), MaximumSize = new Size(wrapWidth, 0), AutoSize = true };
                int rowH = Math.Max(34, dummy.PreferredHeight + 14);
                dummy.Dispose();

                var rPanel = new Panel { Location = new Point(0, ry), Size = new Size(tableW - 2, rowH), BackColor = Color.White };
                tableContent.Controls.Add(rPanel);
                
                // Left Column
                L(rPanel, t1[i], new Font("Segoe UI", 9.5f, FontStyle.Bold), C_Text, new Point(12, 0), new Size(col1W - 20, rowH), ContentAlignment.MiddleLeft);
                
                // Right Column
                var l2 = new Label { 
                    Text = t2[i], Font = new Font("Segoe UI", 9.5f), ForeColor = C_Text, 
                    Location = new Point(col1W + 10, 7), 
                    MaximumSize = new Size(wrapWidth, 0), AutoSize = true, BackColor = Color.Transparent 
                };
                rPanel.Controls.Add(l2);

                // Row bottom border
                if (i < t1.Length - 1)
                {
                    rPanel.Controls.Add(new Panel { Location = new Point(0, rowH - 1), Size = new Size(tableW - 2, 1), BackColor = Color.FromArgb(230, 230, 230) });
                }
                ry += rowH;
            }

            // Vertical Column Divider Line
            var headerLine = new Panel { Location = new Point(col1W, 0), Size = new Size(1, headerH), BackColor = C_Border };
            hRow.Controls.Add(headerLine);
            headerLine.BringToFront();

            var vLine = new Panel { Location = new Point(col1W, 0), Size = new Size(1, ry), BackColor = C_Border };
            tableContent.Controls.Add(vLine);
            vLine.BringToFront();
        }

        private (string[], string[]) GetSpecs(string prod)
        {
            return Database.GetProductSpecs(prod);
        }

        private void L(Control c, string t, Font f, Color fc, Point loc, Size sz, ContentAlignment a = ContentAlignment.MiddleLeft) =>
            c.Controls.Add(new Label { Text = t, Font = f, ForeColor = fc, Location = loc, Size = sz, TextAlign = a, BackColor = Color.Transparent });
    }

    // Lớp RPanel tùy chỉnh sửa lỗi viền, hiển thị bo góc mượt mà
    internal class DetailRPanel : Panel
    {
        private int _r;
        public int Radius { get => _r; set { _r = value; UpdateRgn(); Invalidate(); } }
        private Color _borderColor = Color.Transparent;
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }
        private float _borderSize = 0f;
        public float BorderSize { get => _borderSize; set { _borderSize = value; Invalidate(); } }

        public DetailRPanel(int r) { 
            _r = r; 
            DoubleBuffered = true; 
        }
        
        protected override void OnResize(EventArgs e) { 
            base.OnResize(e); 
            UpdateRgn(); 
        }
        
        private void UpdateRgn() {
            if (Width <= 0 || Height <= 0) return;
            var path = GetP(new Rectangle(0, 0, Width, Height), _r);
            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (_borderSize > 0 && _borderColor != Color.Transparent) {
                using var pen = new Pen(_borderColor, _borderSize);
                var path = GetP(new Rectangle(0, 0, Width - 1, Height - 1), _r);
                e.Graphics.DrawPath(pen, path);
            }
        }
        
        public GraphicsPath GetP(Rectangle r, int rad) {
            int d = rad * 2; var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }
    }
}
