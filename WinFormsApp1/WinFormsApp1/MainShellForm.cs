using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public enum AppPage
    {
        Dashboard, Sales, ProductList, ProductDetail, Cart,
        Warehouse, WarehouseDetail, Customer, Warranty, OrderHistory,
        AdminDashboard, AdminProduct, AdminWarehouse, AdminHR, AdminCustomer
    }

    public class NavigationArgs
    {
        public AppPage Page { get; set; }
        public string BrandName { get; set; }
        public string ProductName { get; set; }
        public long   Price       { get; set; }
        public int    Stock       { get; set; }
        public string ImgUrl      { get; set; }
        public List<CartItem> CartItems { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  MainShellForm – SPA Shell (Redesigned)
    //  Sidebar: tối giản, Forest Green, bo góc
    //  Content: swap _contentPanel.Controls
    // ═══════════════════════════════════════════════════════════════════════
    public class MainShellForm : Form
    {
        // ── Color Palette ──────────────────────────────────────────────
        private readonly Color C_SidebarDark   = Color.FromArgb(18, 65, 40);    // Sidebar chính
        private readonly Color C_SidebarTop    = Color.FromArgb(14, 55, 32);    // Header sidebar (đậm hơn)
        private readonly Color C_SidebarHover  = Color.FromArgb(25, 85, 52);    // Hover item
        private readonly Color C_ActivePill    = Color.FromArgb(46, 139, 87);   // Active menu pill
        private readonly Color C_ActiveText    = Color.White;
        private readonly Color C_InactiveText  = Color.FromArgb(160, 210, 180); // Text inactive
        private readonly Color C_MainBg        = Color.FromArgb(240, 248, 242); // Nền chính
        private readonly Color C_AccentGreen   = Color.FromArgb(34, 120, 72);   // Accent
        private readonly Color C_Separator     = Color.FromArgb(40, 255, 255, 255);
        private readonly Color C_LogoutRed     = Color.FromArgb(180, 60, 60);

        private const int SIDE_W = 270;

        private Panel           _contentPanel;
        private int             _activeMenuIndex = -1;
        private readonly List<CartItem>   _cartItems   = new List<CartItem>();
        private readonly List<SaleRecord> _saleRecords = new List<SaleRecord>();

        // Thông tin nhân viên đang đăng nhập
        public string CurrentStaffName  { get; set; } = "Nguyễn Văn Tuấn";
        public int    CurrentAccountID  { get; set; } = 0;
        public string CurrentRole       { get; set; } = "Staff";

        // Menu row UI caching
        private struct MenuRowUI
        {
            public Panel Row;
            public Panel PillBg;       // nền pill khi active
            public Label LblText;      // icon + text
            public Label LblArrow;     // mũi tên "▸" khi active
        }
        private MenuRowUI[] _menuUI;

        private (string Icon, string Label, AppPage Page)[] _activeMenuItems;

        private readonly (string Icon, string Label, AppPage Page)[] _staffMenuItems =
        {
            ("🏠", "Trang Chủ",     AppPage.Dashboard),
            ("🛒", "Bán Hàng",      AppPage.Sales),
            ("📦", "Kho Hàng",      AppPage.Warehouse),
            ("👥", "Khách Hàng",    AppPage.Customer),
            ("📄", "Lịch sử Đơn hàng", AppPage.OrderHistory),
        };

        private readonly (string Icon, string Label, AppPage Page)[] _adminMenuItems =
        {
            ("📊", "Báo Cáo Tổng Quan", AppPage.AdminDashboard),
            ("📦", "Quản lý Sản phẩm", AppPage.AdminProduct),
            ("🏭", "Quản lý Kho",       AppPage.AdminWarehouse),
            ("👥", "Quản lý Nhân sự",   AppPage.AdminHR),
            ("🤝", "Quản lý Khách hàng", AppPage.AdminCustomer),
        };

        public MainShellForm(int accId = 0, string name = "Nhân viên", string role = "Staff")
        {
            CurrentAccountID = accId;
            CurrentStaffName = name;
            CurrentRole      = role;

            _activeMenuItems = (role == "Admin") ? _adminMenuItems : _staffMenuItems;

            Text            = "Quản Lý Cửa Hàng Điện Thoại - TRANG CHỦ";
            Size            = new Size(1400, 760);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = C_SidebarDark;
            Font            = new Font("Segoe UI", 9f);
            DoubleBuffered  = true;

            InitializeComponent();
            InitializeDummyData();
            BuildShell();
            NavigateTo(new NavigationArgs { Page = (role == "Admin" ? AppPage.AdminDashboard : AppPage.Dashboard) });
        }

        private void InitializeDummyData()
        {
            _saleRecords.Add(new SaleRecord { ProductName = "iPhone 15 Pro Max", Price = 30990000, Time = DateTime.Now.AddMinutes(-30), ThemeColor = Color.FromArgb(22, 115, 70) });
            _saleRecords.Add(new SaleRecord { ProductName = "Samsung S24 Ultra", Price = 28050000, Time = DateTime.Now.AddMinutes(-45), ThemeColor = Color.FromArgb(120, 60, 190) });
            _saleRecords.Add(new SaleRecord { ProductName = "AirPods Pro 2",    Price = 5990000,  Time = DateTime.Now.AddHours(-1),   ThemeColor = Color.FromArgb(220, 140, 20) });
        }

        // ═══════════════════════════════════════════════════════════════
        //  BUILD SHELL – gọi 1 lần duy nhất
        // ═══════════════════════════════════════════════════════════════
        private void BuildShell()
        {
            SuspendLayout();

            // 1) Sidebar
            BuildSidebar();

            // 2) Content panel – bo góc trái
            _contentPanel = new ShellRPanel(28)
            {
                Location  = new Point(SIDE_W, 0),
                Size      = new Size(ClientSize.Width - SIDE_W, ClientSize.Height),
                BackColor = C_MainBg
            };
            Controls.Add(_contentPanel);

            ResumeLayout(false);
        }

        // ═══════════════════════════════════════════════════════════════
        //  SIDEBAR – tối giản, sang trọng
        // ═══════════════════════════════════════════════════════════════
        private void BuildSidebar()
        {
            var sb = new Panel
            {
                Size      = new Size(SIDE_W, ClientSize.Height),
                Location  = new Point(0, 0),
                BackColor = C_SidebarDark
            };
            Controls.Add(sb);

            // ── Header: Logo + App name ────────────────────────────────
            var topPanel = new Panel
            {
                Size      = new Size(SIDE_W, 60),
                Location  = new Point(0, 0),
                BackColor = C_SidebarTop
            };
            sb.Controls.Add(topPanel);

            // Logo icon
            topPanel.Controls.Add(new Label
            {
                Text      = "📱",
                Font      = new Font("Segoe UI Emoji", 18f),
                ForeColor = Color.FromArgb(120, 220, 160),
                Location  = new Point(14, 10),
                Size      = new Size(40, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });

            // App name
            topPanel.Controls.Add(new Label
            {
                Text      = "Quản Lý\nCửa Hàng ĐT",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(56, 10),
                Size      = new Size(SIDE_W - 62, 40),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });

            // ── Employee info ──────────────────────────────────────────
            var empPanel = new Panel
            {
                Size      = new Size(SIDE_W - 20, 50),
                Location  = new Point(10, 70),
                BackColor = Color.Transparent
            };
            sb.Controls.Add(empPanel);

            // Small avatar circle
            var avPanel = new Panel
            {
                Size      = new Size(36, 36),
                Location  = new Point(4, 7),
                BackColor = Color.FromArgb(80, 180, 120)
            };
            CircleClip(avPanel, 18);
            empPanel.Controls.Add(avPanel);

            avPanel.Controls.Add(new Label
            {
                Text      = "👤",
                Font      = new Font("Segoe UI Emoji", 14f),
                Size      = new Size(36, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = Color.White
            });

            // Employee name + role
            empPanel.Controls.Add(new Label
            {
                Text      = (CurrentRole == "Admin" ? "Quản trị viên: " : "Nhân viên: ") + CurrentStaffName,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(46, 3),
                Size      = new Size(SIDE_W - 55, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });

            empPanel.Controls.Add(new Label
            {
                Text      = (CurrentRole == "Admin" ? "Chức vụ: Quản lý" : "Chức vụ: Bán hàng"),
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = C_InactiveText,
                Location  = new Point(46, 24),
                Size      = new Size(SIDE_W - 76, 16),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });

            // Separator
            sb.Controls.Add(new Panel
            {
                Size      = new Size(SIDE_W - 30, 1),
                Location  = new Point(15, 128),
                BackColor = C_Separator
            });

            // ── Menu items ─────────────────────────────────────────────
            _menuUI = new MenuRowUI[_activeMenuItems.Length];
            int y = 140;

            for (int i = 0; i < _activeMenuItems.Length; i++)
            {
                int idx   = i;
                var icon  = _activeMenuItems[i].Icon;
                var label = _activeMenuItems[i].Label;

                // Row container
                var row = new Panel
                {
                    Size      = new Size(SIDE_W, 44),
                    Location  = new Point(0, y),
                    BackColor = Color.Transparent,
                    Cursor    = Cursors.Hand
                };
                sb.Controls.Add(row);

                // Active pill background (hidden by default)
                var pillBg = new Panel
                {
                    Size      = new Size(SIDE_W - 16, 38),
                    Location  = new Point(8, 3),
                    BackColor = C_ActivePill,
                    Visible   = false
                };
                CircleClip(pillBg, 10);
                row.Controls.Add(pillBg);

                // Active pill label (inside pill)
                pillBg.Controls.Add(new Label
                {
                    Text      = $"  {icon}  {label}",
                    Font      = new Font("Segoe UI Emoji", 9f, FontStyle.Bold),
                    ForeColor = Color.White,
                    Size      = new Size(SIDE_W - 60, 38),   
                    Location  = new Point(6, 0),
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent,
                    UseCompatibleTextRendering = true,
                    Cursor    = Cursors.Hand
                });

                // Arrow indicator for active
                var lblArrow = new Label
                {
                    Text      = "▸",
                    Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                    ForeColor = Color.White,
                    Size      = new Size(24, 38),
                    Location  = new Point(SIDE_W - 46, 0), 
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    UseCompatibleTextRendering = true,
                    Visible   = false
                };
                pillBg.Controls.Add(lblArrow);

                // Inactive text label
                var lblText = new Label
                {
                    Text      = $"      {icon}  {label}",
                    Font      = new Font("Segoe UI Emoji", 9f),
                    ForeColor = C_InactiveText,
                    Size      = new Size(SIDE_W, 44),
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent,
                    UseCompatibleTextRendering = true,
                    Cursor    = Cursors.Hand,
                    Visible   = true
                };
                row.Controls.Add(lblText);

                // Click handlers
                row.Click        += (s, e) => OnMenuClick(idx);
                lblText.Click    += (s, e) => OnMenuClick(idx);
                pillBg.Click     += (s, e) => OnMenuClick(idx);
                foreach (Control c in pillBg.Controls)
                    c.Click += (s, e) => OnMenuClick(idx);

                // Hover for inactive
                void EnterHover(object s, EventArgs e) { if (lblText.Visible) row.BackColor = C_SidebarHover; }
                void LeaveHover(object s, EventArgs e) { row.BackColor = Color.Transparent; }
                row.MouseEnter     += EnterHover;
                row.MouseLeave     += LeaveHover;
                lblText.MouseEnter += EnterHover;
                lblText.MouseLeave += LeaveHover;

                _menuUI[i] = new MenuRowUI
                {
                    Row      = row,
                    PillBg   = pillBg,
                    LblText  = lblText,
                    LblArrow = lblArrow
                };

                y += 44;
            }

            // ── Separator before logout ────────────────────────────────
            sb.Controls.Add(new Panel
            {
                Size      = new Size(SIDE_W - 30, 1),
                Location  = new Point(15, ClientSize.Height - 72),
                BackColor = C_Separator
            });

            // ── ĐĂNG XUẤT button ───────────────────────────────────────
            var logoutBtn = new Panel
            {
                Size      = new Size(SIDE_W - 24, 40),
                Location  = new Point(12, ClientSize.Height - 60),
                BackColor = Color.FromArgb(35, 90, 55),
                Cursor    = Cursors.Hand
            };
            CircleClip(logoutBtn, 10);
            sb.Controls.Add(logoutBtn);

            logoutBtn.Controls.Add(new Label
            {
                Text      = "🚪  ĐĂNG XUẤT",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 180, 180),
                Size      = new Size(logoutBtn.Width, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            });

            logoutBtn.Click += (s, e) => { new LoginForm().Show(); Hide(); };
            logoutBtn.Controls[0].Click += (s, e) => { new LoginForm().Show(); Hide(); };

            logoutBtn.MouseEnter += (s, e) => logoutBtn.BackColor = Color.FromArgb(60, 40, 40);
            logoutBtn.MouseLeave += (s, e) => logoutBtn.BackColor = Color.FromArgb(35, 90, 55);
            logoutBtn.Controls[0].MouseEnter += (s, e) => logoutBtn.BackColor = Color.FromArgb(60, 40, 40);
            logoutBtn.Controls[0].MouseLeave += (s, e) => logoutBtn.BackColor = Color.FromArgb(35, 90, 55);
        }

        // ═══════════════════════════════════════════════════════════════
        //  NAVIGATE
        // ═══════════════════════════════════════════════════════════════
        public void NavigateTo(NavigationArgs args)
        {
            Text = "Quản Lý Cửa Hàng Điện Thoại - " + GetPageTitle(args.Page);
            SetActiveMenu(args.Page);
            SwapContent(args);
        }

        private void SetActiveMenu(AppPage page)
        {
            int newActive = -1;
            for (int i = 0; i < _activeMenuItems.Length; i++)
            {
                bool active = false;
                switch (page)
                {
                    case AppPage.AdminDashboard:  active = (CurrentRole == "Admin" && i == 0); break;
                    case AppPage.AdminProduct:    active = (CurrentRole == "Admin" && i == 1); break;
                    case AppPage.AdminWarehouse:  active = (CurrentRole == "Admin" && i == 2); break;
                    case AppPage.AdminHR:         active = (CurrentRole == "Admin" && i == 3); break;
                    case AppPage.Dashboard:      active = (CurrentRole != "Admin" && i == 0); break;
                    case AppPage.Sales:
                    case AppPage.ProductList:
                    case AppPage.ProductDetail:
                    case AppPage.Cart:          active = (CurrentRole != "Admin" && i == 1); break;
                    case AppPage.Warehouse:     
                    case AppPage.WarehouseDetail: active = (CurrentRole != "Admin" && i == 2); break;
                    case AppPage.Customer:      active = (CurrentRole != "Admin" && i == 3); break;
                    case AppPage.Warranty:       active = (CurrentRole != "Admin" && i == 4); break;
                    case AppPage.OrderHistory:   active = (CurrentRole != "Admin" && i == 5); break;
                }

                if (active) newActive = i;

                bool wasActive = _menuUI[i].PillBg.Visible;
                if (active != wasActive)
                {
                    _menuUI[i].PillBg.Visible   = active;
                    _menuUI[i].LblArrow.Visible = active;
                    _menuUI[i].LblText.Visible  = !active;
                    _menuUI[i].Row.BackColor    = Color.Transparent;
                }
            }
            _activeMenuIndex = newActive;
        }

        private void OnMenuClick(int idx)
        {
            NavigateTo(new NavigationArgs { Page = _activeMenuItems[idx].Page });
        }

        private void SwapContent(NavigationArgs args)
        {
            _contentPanel.SuspendLayout();

            // Dispose old controls
            var old = new List<Control>();
            foreach (Control c in _contentPanel.Controls) old.Add(c);
            _contentPanel.Controls.Clear();
            foreach (Control c in old) c.Dispose();

            // Build new page
            switch (args.Page)
            {
                case AppPage.AdminDashboard:
                    new AdminDashboardPageBuilder(this, _contentPanel).Build();
                    break;
                case AppPage.AdminProduct:
                    new AdminProductPageBuilder(this, _contentPanel).Build();
                    break;
                case AppPage.AdminWarehouse:
                    new AdminWarehousePageBuilder(this, _contentPanel).Build();
                    break;
                case AppPage.AdminHR:
                    new AdminHRPageBuilder(this, _contentPanel).Build();
                    break;
                case AppPage.AdminCustomer:
                    new AdminCustomerPageBuilder(this, _contentPanel).Build();
                    break;
                case AppPage.Dashboard:
                    new DashboardPageBuilder(this, _contentPanel).Build();
                    break;
                case AppPage.Sales:         new SalesPageBuilder(this, _contentPanel).Build(); break;
                case AppPage.ProductList:   new ProductListPageBuilder(this, _contentPanel, args.BrandName).Build(); break;
                case AppPage.ProductDetail: new ProductDetailPageBuilder(this, _contentPanel, args).Build(); break;
                case AppPage.Cart:          new CartPageBuilder(this, _contentPanel, _cartItems).Build(); break;
                case AppPage.Warehouse:     new WarehousePageBuilder(this, _contentPanel).Build(); break;
                case AppPage.WarehouseDetail: new WarehouseDetailPageBuilder(this, _contentPanel, args).Build(); break;
                case AppPage.Customer:      new CustomerPageBuilder(this, _contentPanel).Build(); break;
                case AppPage.Warranty:      BuildPlaceholderPage("🔧", "BẢO HÀNH", "Chức năng quản lý bảo hành đang được phát triển..."); break;
                case AppPage.OrderHistory:  new OrderHistoryPageBuilder(this, _contentPanel).Build(); break;
            }

            _contentPanel.ResumeLayout(true);
        }

        private void BuildPlaceholderPage(string icon, string title, string desc)
        {
            _contentPanel.Controls.Add(new Label
            {
                Text      = icon,
                Font      = new Font("Segoe UI Emoji", 60f),
                Size      = new Size(_contentPanel.Width, 120),
                Location  = new Point(0, _contentPanel.Height / 2 - 120),
                TextAlign = ContentAlignment.BottomCenter,
                BackColor = Color.Transparent
            });
            _contentPanel.Controls.Add(new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 120, 72),
                Size      = new Size(_contentPanel.Width, 40),
                Location  = new Point(0, _contentPanel.Height / 2 + 10),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            _contentPanel.Controls.Add(new Label
            {
                Text      = desc,
                Font      = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(120, 120, 120),
                Size      = new Size(_contentPanel.Width, 30),
                Location  = new Point(0, _contentPanel.Height / 2 + 55),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
        }

        private string GetPageTitle(AppPage page) => page switch
        {
            AppPage.Dashboard       => "TRANG CHỦ",
            AppPage.Sales           => "BÁN HÀNG",
            AppPage.ProductList     => "DANH SÁCH SẢN PHẨM",
            AppPage.ProductDetail   => "CHI TIẾT SẢN PHẨM",
            AppPage.Cart            => "GIỎ HÀNG",
            AppPage.Warehouse       => "KHO HÀNG",
            AppPage.WarehouseDetail => "CHI TIẾT TỒN KHO",
            AppPage.Customer        => "KHÁCH HÀNG",
            AppPage.Warranty        => "BẢO HÀNH",
            AppPage.OrderHistory    => "LỊCH SỬ ĐƠN HÀNG",
            AppPage.AdminDashboard  => "BÁO CÁO TỔNG",
            AppPage.AdminProduct    => "QUẢN LÝ SẢN PHẨM",
            AppPage.AdminWarehouse  => "QUẢN LÝ KHO HÀNG",
            AppPage.AdminHR         => "QUẢN LÝ NHÂN SỰ",
            AppPage.AdminCustomer   => "QUẢN LÝ KHÁCH HÀNG",
            _                       => ""
        };

        // ═══════════════════════════════════════════════════════════════
        //  CART SERVICE
        // ═══════════════════════════════════════════════════════════════
        public void AddToCart(CartItem item)
        {
            var existing = _cartItems.Find(x =>
                x.Name == item.Name &&
                x.Color == item.Color &&
                x.Storage == item.Storage);

            if (existing != null)
                existing.Qty += item.Qty;
            else
                _cartItems.Add(item);
        }
      
        public void AddSale(string productName, long price)
        {
            _saleRecords.Insert(0, new SaleRecord {
                ProductName = productName,
                Price = price,
                Time = DateTime.Now,
                ThemeColor = Color.FromArgb(22, 115, 70)
            });
        }
                    
        public List<SaleRecord> GetSaleRecords() => _saleRecords;
        public List<CartItem> GetCartItems() => _cartItems;

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════
        internal static void AddLabel(Control parent, string text, Font font, Color fore,
            Point loc, Size size, ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            parent.Controls.Add(new Label
            {
                Text = text, Font = font, ForeColor = fore,
                Location = loc, Size = size, TextAlign = align,
                BackColor = Color.Transparent
            });
        }

        internal static void CircleClip(Control c, int r)
        {
            var path = new GraphicsPath(); int d = r * 2;
            path.AddArc(0, 0, d, d, 180, 90); path.AddArc(c.Width - d, 0, d, d, 270, 90);
            path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90); path.AddArc(0, c.Height - d, d, d, 90, 90);
            path.CloseFigure(); c.Region = new Region(path);
        }

        private void InitializeComponent() { }
    }

    internal class ShellRPanel : Panel
    {
        private readonly int _r;
        public ShellRPanel(int r) { _r = r; DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var path = new GraphicsPath(); int d = _r * 2;
            path.AddArc(0, 0, d, d, 180, 90); path.AddArc(Width - d, 0, d, d, 270, 90);
            path.AddArc(Width - d, Height - d, d, d, 0, 90); path.AddArc(0, Height - d, d, d, 90, 90);
            path.CloseFigure();
            using var br = new SolidBrush(BackColor);
            e.Graphics.FillPath(br, path);
        }
    }
}
