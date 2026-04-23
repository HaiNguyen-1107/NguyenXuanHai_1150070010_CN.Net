using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal class AdminDashboardPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel _host;

        // Colors
        private readonly Color C_ForestGreen   = Color.FromArgb(34, 120, 72);
        private readonly Color C_DarkGreen     = Color.FromArgb(22, 90, 55);
        private readonly Color C_LightGreen    = Color.FromArgb(46, 139, 87);
        private readonly Color C_CardBg        = Color.White;
        private readonly Color C_TextDark      = Color.FromArgb(40, 40, 40);
        private readonly Color C_TextMuted     = Color.FromArgb(110, 110, 110);
        private readonly Color C_DangerRed     = Color.FromArgb(220, 53, 69);
        private readonly Color C_Outline       = Color.FromArgb(210, 225, 215);

        // State
        private DateTime _startDate;
        private DateTime _endDate;
        private string _filterLabel = "Báo cáo: 7 ngày qua";

        private (long Rev, int Orders) _stats;
        private int _totalCustomers;
        private List<(DateTime Date, long Amount)> _chartData;
        private List<(string Name, int SoldCount)> _topSelling;
        private List<(string Name, int Stock)> _lowStock;

        public AdminDashboardPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
            
            // Default: last 7 days
            _endDate = DateTime.Today.AddDays(1).AddTicks(-1);
            _startDate = DateTime.Today.AddDays(-6);
            
            LoadData();
        }

        private void LoadData()
        {
            _stats          = Database.GetFilteredStats(_startDate, _endDate);
            _totalCustomers = Database.GetTotalCustomersCount(); 
            _lowStock       = Database.GetLowStockProducts() ?? new List<(string Name, int Stock)>();
            _chartData      = Database.GetFilteredRevenueChart(_startDate, _endDate) ?? new List<(DateTime, long)>();
            _topSelling     = Database.GetFilteredTopSellingProducts(_startDate, _endDate, 5) ?? new List<(string, int)>();
        }

        public void Build()
        {
            _host.Controls.Clear();
            _host.AutoScroll = true;
            
            BuildHeaderAndFilter();
            BuildStatCards();
            BuildMidSection();
            BuildBottomSection();
        }

        private void BuildHeaderAndFilter()
        {
            var pnlHead = new Panel { Size = new Size(_host.Width, 80), Location = new Point(0, 0), BackColor = Color.Transparent };
            _host.Controls.Add(pnlHead);

            // Title
            var lblTitle = new Label { Text = "BÁO CÁO TỔNG QUAN", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = C_ForestGreen, Location = new Point(30, 20), AutoSize = true };
            pnlHead.Controls.Add(lblTitle);



            // Filter Control Panel (Optimized layout - extra spacing)
            var filterPnl = new Panel { Size = new Size(680, 50), Location = new Point(_host.Width - 700 - SystemInformation.VerticalScrollBarWidth, 18), BackColor = Color.Transparent };
            pnlHead.Controls.Add(filterPnl);

            var lblPre = new Label { Text = "Khoảng TG:", Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(80, 80, 80), Location = new Point(0, 15), AutoSize = true };
            filterPnl.Controls.Add(lblPre);

            var cbQuick = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f),
                Size = new Size(130, 28),
                Location = new Point(105, 11),
                BackColor = Color.White
            };
            cbQuick.Items.AddRange(new[] { "Hôm nay", "7 ngày qua", "Tháng này", "Tháng trước", "Năm nay", "Tùy chỉnh..." });
            
            // Set correct dropdown state
            if (_filterLabel.Contains("7 ngày qua")) cbQuick.SelectedIndex = 1;
            else if (_filterLabel.Contains("Hôm nay")) cbQuick.SelectedIndex = 0;
            else if (_filterLabel.Contains("Tháng này")) cbQuick.SelectedIndex = 2;
            else if (_filterLabel.Contains("Tháng trước")) cbQuick.SelectedIndex = 3;
            else if (_filterLabel.Contains("Năm nay")) cbQuick.SelectedIndex = 4;
            else cbQuick.SelectedIndex = 5;

            filterPnl.Controls.Add(cbQuick);

            var dtpStart = new DateTimePicker { Format = DateTimePickerFormat.Short, Size = new Size(115, 26), Location = new Point(245, 11), Font = new Font("Segoe UI", 9.5f) };
            var lblTo = new Label { Text = "đến", Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(80, 80, 80), Location = new Point(365, 15), AutoSize = true };
            var dtpEnd = new DateTimePicker { Format = DateTimePickerFormat.Short, Size = new Size(115, 26), Location = new Point(405, 11), Font = new Font("Segoe UI", 9.5f) };
            
            dtpStart.Value = _startDate;
            dtpEnd.Value = _endDate;

            filterPnl.Controls.Add(dtpStart);
            filterPnl.Controls.Add(lblTo);
            filterPnl.Controls.Add(dtpEnd);

            var btnFilter = new Button { Text = "Lọc", Size = new Size(75, 30), Location = new Point(535, 10), FlatStyle = FlatStyle.Flat, BackColor = C_ForestGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnFilter.FlatAppearance.BorderSize = 0;
            filterPnl.Controls.Add(btnFilter);

            // Logic 
            cbQuick.SelectedIndexChanged += (s, e) => {
                var now = DateTime.Now;
                switch (cbQuick.SelectedItem.ToString())
                {
                    case "Hôm nay": dtpStart.Value = now.Date; dtpEnd.Value = now.Date; break;
                    case "7 ngày qua": dtpStart.Value = now.Date.AddDays(-6); dtpEnd.Value = now.Date; break;
                    case "Tháng này": dtpStart.Value = new DateTime(now.Year, now.Month, 1); dtpEnd.Value = now.Date; break;
                    case "Tháng trước": 
                        var prev = now.AddMonths(-1);
                        dtpStart.Value = new DateTime(prev.Year, prev.Month, 1);
                        dtpEnd.Value = new DateTime(now.Year, now.Month, 1).AddDays(-1); break;
                    case "Năm nay": dtpStart.Value = new DateTime(now.Year, 1, 1); dtpEnd.Value = now.Date; break;
                }
            };

            btnFilter.Click += (s, e) => {
                _startDate = dtpStart.Value.Date;
                _endDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);
                
                if (cbQuick.SelectedItem.ToString() == "Tùy chỉnh...")
                    _filterLabel = $"Báo cáo: {_startDate:dd/MM/yyyy} - {_endDate:dd/MM/yyyy}";
                else
                    _filterLabel = $"Báo cáo: {cbQuick.SelectedItem.ToString()}";

                LoadData();
                Build(); 
            };
        }

        private void BuildStatCards()
        {
            int top = 95;
            int h = 105;
            int margin = 30;
            int gap = 20;
            int cardsWidth = _host.Width - (margin * 2) - SystemInformation.VerticalScrollBarWidth;
            if (cardsWidth < 800) cardsWidth = 1050;
            int cardW = (cardsWidth - gap * 3) / 4;

            string revStr = _stats.Rev.ToString("N0") + " VND";
            if (_stats.Rev == 0) revStr = "0 VND";
            
            string soldStr = _topSelling.Sum(x => x.SoldCount).ToString("N0")+" máy";

            var cards = new[] {
                new { T = "Tổng doanh thu", V = revStr, I = "💰" },
                new { T = "Đơn hoàn thành", V = _stats.Orders.ToString("N0")+" đơn", I = "📦" },
                new { T = "Sản phẩm đã bán", V = soldStr, I = "📱" },
                new { T = "Tổng khách (Toàn bộ)", V = _totalCustomers.ToString("N0")+" KH", I = "👥" }
            };

            for (int i=0; i<4; i++)
            {
                var pnl = new AdminCardPanel(12) { Location = new Point(margin + i*(cardW+gap), top), Size = new Size(cardW, h), BackColor = C_CardBg };
                _host.Controls.Add(pnl);

                var iconBg = new Panel { Size = new Size(54, 54), Location = new Point(15, (h-54)/2), BackColor=Color.FromArgb(20, C_LightGreen) };
                MainShellForm.CircleClip(iconBg, 27);
                pnl.Controls.Add(iconBg);

                iconBg.Controls.Add(new Label { Text=cards[i].I, Font=new Font("Segoe UI Emoji", 24f), Size=new Size(54,54), TextAlign=ContentAlignment.MiddleCenter, BackColor=Color.Transparent });
                pnl.Controls.Add(new Label { Text=cards[i].V, Font=new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor=C_ForestGreen, Location=new Point(80, 25), Size=new Size(cardW-90,30), TextAlign=ContentAlignment.MiddleLeft });
                pnl.Controls.Add(new Label { Text=cards[i].T, Font=new Font("Segoe UI", 9.5f), ForeColor=C_TextMuted, Location=new Point(80, 58), Size=new Size(cardW-90,20) });
            }
        }

        private void BuildMidSection()
        {
            int top = 225, margin = 30, gap = 20;
            int contentW = _host.Width - margin*2 - SystemInformation.VerticalScrollBarWidth;
            if (contentW < 800) contentW = 1050;

            int leftW = (int)(contentW * 0.65f), rightW = contentW - leftW - gap, h = 350;

            var chartPnl = new AdminCardPanel(12) { Location = new Point(margin, top), Size = new Size(leftW, h), BackColor = C_CardBg };
            _host.Controls.Add(chartPnl);
            chartPnl.Controls.Add(new Label { Text = "BIỂU ĐỒ DOANH THU", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = C_ForestGreen, Location = new Point(25, 20), AutoSize=true });
            
            var chartDrawPnl = new Panel { Location = new Point(20, 60), Size = new Size(leftW-40, h-80), BackColor = Color.Transparent };
            chartDrawPnl.Paint += DrawRevenueChart;
            chartPnl.Controls.Add(chartDrawPnl);


            var topPnl = new AdminCardPanel(12) { Location=new Point(margin+leftW+gap, top), Size=new Size(rightW, h), BackColor=C_CardBg };
            _host.Controls.Add(topPnl);
            topPnl.Controls.Add(new Label { Text="TOP 5 BÁN CHẠY NHẤT", Font=new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor=C_ForestGreen, Location=new Point(25, 20), AutoSize=true });

            int itemY = 65;
            if (_topSelling.Count == 0 || _topSelling.All(x=>x.SoldCount==0)) { topPnl.Controls.Add(new Label { Text="Chưa có dữ liệu trong khoảng thời gian này.", Location=new Point(25, itemY), AutoSize=true, ForeColor=C_TextMuted }); }
            else {
                for (int i=0; i<_topSelling.Count; i++) {
                    var item = _topSelling[i];
                    var row = new Panel { Location=new Point(25, itemY), Size=new Size(rightW-50, 48) };
                    topPnl.Controls.Add(row);

                    var rankPnl = new Panel { Size=new Size(28,28), Location=new Point(0,10), BackColor=(i<3)?C_LightGreen:Color.FromArgb(200,200,200) };
                    MainShellForm.CircleClip(rankPnl, 14);
                    rankPnl.Controls.Add(new Label { Text=(i+1).ToString(), ForeColor=Color.White, Font=new Font("Segoe UI", 9.5f, FontStyle.Bold), Size=new Size(28,28), TextAlign=ContentAlignment.MiddleCenter });
                    row.Controls.Add(rankPnl);

                    row.Controls.Add(new Label { Text=item.Name, Font=new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor=C_TextDark, Location=new Point(40,14), Size=new Size(rightW-140,20), AutoEllipsis = true });
                    row.Controls.Add(new Label { Text=item.SoldCount+" máy", Font=new Font("Segoe UI", 9.5f), ForeColor=C_TextMuted, Location=new Point(rightW-100,14), Size=new Size(50,20), TextAlign=ContentAlignment.MiddleRight });
                    
                    if (i<4) row.Controls.Add(new Panel { BackColor=Color.FromArgb(240,240,240), Size=new Size(rightW-50, 1), Location=new Point(0, 47) });
                    itemY += 52;
                }
            }
        }

        private void BuildBottomSection()
        {
            int top = 600, margin = 30, contentW = _host.Width - margin*2 - SystemInformation.VerticalScrollBarWidth;
            if (contentW < 800) contentW = 1050; int h = 200;

            var lowStockPnl = new AdminCardPanel(12) { Location = new Point(margin, top), Size = new Size(contentW, h), BackColor = C_CardBg };
            _host.Controls.Add(lowStockPnl);
            lowStockPnl.Controls.Add(new Label { Text="CẢNH BÁO SẢN PHẨM SẮP HẾT HÀNG (< 5 máy)", Font=new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor=C_DangerRed, Location=new Point(25, 20), AutoSize=true });

            var flow = new FlowLayoutPanel { AutoScroll=true, Location=new Point(20, 60), Size=new Size(contentW-40, h-80), FlowDirection=FlowDirection.LeftToRight, WrapContents=true };
            lowStockPnl.Controls.Add(flow);    

            if (_lowStock.Count == 0) flow.Controls.Add(new Label { Text="Kho hàng hiện tại đang dồi dào, không có sản phẩm nào sắp hết.", ForeColor=C_ForestGreen, Font=new Font("Segoe UI", 10f), AutoSize=true });
            else {
                foreach(var item in _lowStock) {
                    var p = new Panel { Size=new Size(310, 50), Margin=new Padding(0,0,15,15) };
                    p.Paint += (s, e) => {
                        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                        e.Graphics.FillRoundedRectangleThick(new SolidBrush(Color.FromArgb(255,246,246)), new Rectangle(0,0,p.Width-1,p.Height-1),8);
                        e.Graphics.DrawRoundedRectangleThick(new Pen(Color.FromArgb(255,210,210)), new Rectangle(0,0,p.Width-1,p.Height-1),8);
                    };
                    p.Controls.Add(new Label { Text="⚠️", Font=new Font("Segoe UI Emoji", 14f), Location=new Point(12,12), Size=new Size(30,30) });
                    p.Controls.Add(new Label { Text=item.Name, Font=new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor=C_TextDark, Location=new Point(45,15), Size=new Size(190,22), AutoEllipsis = true });
                    p.Controls.Add(new Label { Text=$"Còn {item.Stock}", Font=new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor=C_DangerRed, Location=new Point(235,15), Size=new Size(65,22), TextAlign=ContentAlignment.MiddleRight });
                    flow.Controls.Add(p);
                }
            }
        }

        private void DrawRevenueChart(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel; var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;

            int daysSpan = (int)(_endDate.Date - _startDate.Date).TotalDays + 1;
            if (daysSpan <= 0) daysSpan = 1;

            if (_chartData.Count == 0 || _chartData.All(x=>x.Amount==0)) {
                g.DrawString("Không có dữ liệu lợi nhuận/doanh thu trong khoảng thời gian này.", new Font("Segoe UI", 10f), new SolidBrush(C_TextMuted), new PointF(pnl.Width/2f-150f, pnl.Height/2f-10f));
                return;
            }

            // Generate full points
            var pointsData = new List<(DateTime Date, long Amount)>();
            if (daysSpan <= 31) {
                for (int i=0; i<daysSpan; i++) {
                    var d = _startDate.AddDays(i);
                    var entry = _chartData.FirstOrDefault(x => x.Date.Date == d.Date);
                    pointsData.Add((d, entry != default ? entry.Amount : 0));
                }
            } else {
                pointsData = _chartData.OrderBy(x => x.Date).ToList(); // Just points with data if too many days to avoid empty big gaps
                if (pointsData.Count == 1) {
                    pointsData.Insert(0, (pointsData[0].Date.AddDays(-1), 0)); // make it a line
                }
            }

            long maxRev = pointsData.Max(x => x.Amount);
            if (maxRev == 0) maxRev = 1000000;

            int chartX = 65, chartY = 10, chartW = pnl.Width - chartX - 25, chartH = pnl.Height - chartY - 30;
            int steps = 4;
            using var fontAxis = new Font("Segoe UI", 8.5f); using var textBrush = new SolidBrush(C_TextMuted);
            using var gridPen = new Pen(Color.FromArgb(235,235,235)) { DashStyle = DashStyle.Dash };

            for (int i=0; i<=steps; i++) {
                long val = maxRev * i / steps; int y = chartY + chartH - (i * chartH / steps);
                g.DrawLine(gridPen, chartX, y, chartX + chartW, y);
                g.DrawString((val/1e6f).ToString("0.#")+" Tr VND", fontAxis, textBrush, new PointF(chartX-55f, y-7f));
            }

            if (pointsData.Count > 1) {
                PointF[] pts = new PointF[pointsData.Count];
                float dx = chartW / (float)(pointsData.Count - 1);
                for (int i=0; i<pointsData.Count; i++) {
                    pts[i] = new PointF(chartX + i*dx, chartY + chartH - (pointsData[i].Amount / (float)maxRev * chartH));
                    // Draw X axis labels (skip some if too many)
                    if (pointsData.Count <= 14 || i % (pointsData.Count/7 + 1) == 0 || i == pointsData.Count-1)
                        g.DrawString(pointsData[i].Date.ToString("dd/MM"), fontAxis, textBrush, new PointF(pts[i].X-17f, chartY+chartH+10f));
                }

                using var path = new GraphicsPath();
                path.AddLines(pts);
                var pBR = new PointF(pts[pts.Length-1].X, chartY+chartH);
                var pBL = new PointF(pts[0].X, chartY+chartH);
                path.AddLine(pts[pts.Length-1], pBR); path.AddLine(pBR, pBL); path.AddLine(pBL, pts[0]);
                
                using (var lgb = new LinearGradientBrush(new Point(0, chartY), new Point(0, chartY+chartH), Color.FromArgb(90, C_LightGreen), Color.FromArgb(5, C_LightGreen)))
                    g.FillPath(lgb, path);

                g.DrawLines(new Pen(C_ForestGreen, 3.5f) { LineJoin=LineJoin.Round }, pts);

                using var ptB = new SolidBrush(C_CardBg); using var ptP = new Pen(C_ForestGreen, 2f);
                foreach(var pt in pts) {
                    if (pointsData.Count <= 31) {
                         RectangleF rect = new RectangleF(pt.X-4.5f, pt.Y-4.5f, 9f, 9f);
                         g.FillEllipse(ptB, rect); g.DrawEllipse(ptP, rect);
                    }
                }
            }
        }
    }

    internal class AdminCardPanel : Panel
    {
        private readonly int _r;
        public AdminCardPanel(int r) { _r = r; DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var path = new GraphicsPath(); int d = _r*2;
            path.AddArc(0,0,d,d,180,90); path.AddArc(Width-d-1,0,d,d,270,90);
            path.AddArc(Width-d-1,Height-d-1,d,d,0,90); path.AddArc(0,Height-d-1,d,d,90,90);
            path.CloseFigure();
            using var br = new SolidBrush(BackColor); e.Graphics.FillPath(br, path);
            using var pen = new Pen(Color.FromArgb(225,235,228), 1.5f); e.Graphics.DrawPath(pen, path);
        }
    }

    internal static class AdminDashboardGraphicsExtensions
    {
        public static void DrawRoundedRectangleThick(this Graphics g, Pen pen, Rectangle bounds, int r)
        {
            using (var path = GetRect(bounds, r)) g.DrawPath(pen, path);
        }
        public static void FillRoundedRectangleThick(this Graphics g, Brush brush, Rectangle bounds, int r)
        {
            using (var path = GetRect(bounds, r)) g.FillPath(brush, path);
        }
        private static GraphicsPath GetRect(Rectangle b, int r)
        {
            int d = r*2; var p = new GraphicsPath();
            if (r==0) { p.AddRectangle(b); return p; }
            p.AddArc(b.X, b.Y, d, d, 180, 90); p.AddArc(b.Right-d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right-d, b.Bottom-d, d, d, 0, 90); p.AddArc(b.X, b.Bottom-d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }
    }
}
