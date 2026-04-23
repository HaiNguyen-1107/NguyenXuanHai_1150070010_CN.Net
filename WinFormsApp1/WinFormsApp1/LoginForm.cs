using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public class LoginForm : Form
    {
        // Controls
        private TextBox txtUsername;
        private TextBox txtPassword;
        private RoundedButton btnLogin;
        private bool _passwordVisible = false;
        private Label lblShowPassword;

        // Drag support (not needed with standard border but keep for safety)
        private bool _dragging = false;
        private Point _dragStart;

        // Colors
        private readonly Color DarkGreen   = Color.FromArgb(22, 115, 70);
        private readonly Color MidGreen    = Color.FromArgb(56, 161, 105);
        private readonly Color LightGreen  = Color.FromArgb(104, 195, 140);
        private readonly Color BorderGreen = Color.FromArgb(134, 197, 143);
        private readonly Color TextGreen   = Color.FromArgb(22, 115, 70);
        private readonly Color TextDark    = Color.FromArgb(33, 33, 33);
        private readonly Color TextMuted   = Color.FromArgb(120, 120, 120);

        public LoginForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text            = "Phone Store Manager - Đăng Nhập";
            this.Size            = new Size(900, 540);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9f);

            BuildUI();
        }

        private void BuildUI()
        {
            int margin    = 10;
            int cW        = this.ClientSize.Width  - margin * 2;   // ~878
            int cH        = this.ClientSize.Height - margin * 2;   // ~498

            // ── Outer rounded container (green background) ────────────────────
            var pnlOuter = new GradientPanel(
                Color.FromArgb(25, 130, 80),
                Color.FromArgb(80, 190, 120))
            {
                Size     = new Size(cW, cH),
                Location = new Point(margin, margin)
            };
            MakeRounded(pnlOuter, 24);
            this.Controls.Add(pnlOuter);

            // ── Right white card ─────────────────────────────────────────────
            int cardW = 510;
            var pnlCard = new RoundedPanel(24)
            {
                BackColor = Color.White,
                Size      = new Size(cardW, cH),
                Location  = new Point(cW - cardW, 0)
            };
            pnlOuter.Controls.Add(pnlCard);

            // ── Left branding content ─────────────────────────────────────────
            int leftW = cW - cardW; // ~368

            // Phone icon in light-green circle
            int iconSize = 110;
            var pnlIcon = new Panel
            {
                Size      = new Size(iconSize, iconSize),
                BackColor = Color.FromArgb(120, 255, 255, 255),
                Location  = new Point((leftW - iconSize) / 2, 80)
            };
            MakeRounded(pnlIcon, iconSize / 2);
            pnlOuter.Controls.Add(pnlIcon);

            var lblPhoneIcon = new Label
            {
                Text      = "📱",
                Font      = new Font("Segoe UI Emoji", 48f),
                Size      = new Size(iconSize, iconSize),
                Location  = new Point(0, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = Color.White
            };
            pnlIcon.Controls.Add(lblPhoneIcon);

            // Slogan
            var lblSlogan = new Label
            {
                Text      = "QUẢN LÝ\nCỬA HÀNG ĐIỆN THOẠI",
                Font      = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size      = new Size(leftW - 10, 120),
                Location  = new Point(5, 200),
                BackColor = Color.Transparent
            };
            pnlOuter.Controls.Add(lblSlogan);

            var lblSub = new Label
            {
                Text      = "Chào mừng bạn trở lại!",
                Font      = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(230, 255, 230),
                TextAlign = ContentAlignment.MiddleCenter,
                Size      = new Size(leftW - 10, 30),
                Location  = new Point(5, 328),
                BackColor = Color.Transparent
            };
            pnlOuter.Controls.Add(lblSub);

            // Left decorative outline phones (subtle)
            AddOutlineDecor(pnlOuter, new Point(10,  20),  55, 200);
            AddOutlineDecor(pnlOuter, new Point(280, 350), 45, 80);

            // ── Right card content ────────────────────────────────────────────
            int pad = 55;
            int fieldW = cardW - pad * 2;  // ~400

            // "Đăng Nhập" title
            var lblTitle = new Label
            {
                Text      = "Đăng Nhập",
                Font      = new Font("Segoe UI", 26f, FontStyle.Bold),
                ForeColor = TextGreen,
                Location  = new Point(pad, 45),
                AutoSize  = true,
                BackColor = Color.Transparent
            };
            pnlCard.Controls.Add(lblTitle);

            // Decor phones top-right of card
            var lblDecorTop = new Label
            {
                Text      = "📱",
                Font      = new Font("Segoe UI Emoji", 28f),
                ForeColor = Color.FromArgb(180, TextGreen),
                Size      = new Size(80, 80),
                Location  = new Point(cardW - 90, 10),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlCard.Controls.Add(lblDecorTop);

            // Username input
            var pnlUser = MakeInputPanel(pad, 130, fieldW, "👤", "Tên đăng nhập", out txtUsername, false);
            pnlCard.Controls.Add(pnlUser);

            // Password input
            var pnlPass = MakeInputPanel(pad, 205, fieldW, "🔒", "Mật khẩu", out txtPassword, true);
            pnlCard.Controls.Add(pnlPass);

            // Show/hide password eye
            lblShowPassword = new Label
            {
                Text      = "👁",
                Font      = new Font("Segoe UI Emoji", 12f),
                Size      = new Size(34, 44),
                Location  = new Point(fieldW - 34, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = Color.Gray,
                Cursor    = Cursors.Hand
            };
            lblShowPassword.Click += TogglePassword;
            pnlPass.Controls.Add(lblShowPassword);
            txtPassword.Width -= 36; // shrink textbox to make room

            // Quên mật khẩu link
            var lnkForgot = new LinkLabel
            {
                Text      = "Quên mật khẩu?",
                Font      = new Font("Segoe UI", 10f),
                LinkColor = TextGreen,
                Location  = new Point(cardW - pad - 120, 276),
                AutoSize  = true,
                BackColor = Color.Transparent
            };
            lnkForgot.LinkClicked += (s, e) => ShowForgotPasswordPopup();
            pnlCard.Controls.Add(lnkForgot);

            // ĐĂNG NHẬP button
            btnLogin = new RoundedButton
            {
                Text      = "ĐĂNG NHẬP",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = DarkGreen,
                Size      = new Size(fieldW, 52),
                Location  = new Point(pad, 335),
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize          = 0;
            btnLogin.FlatAppearance.MouseOverBackColor  = MidGreen;
            btnLogin.FlatAppearance.MouseDownBackColor  = Color.FromArgb(15, 90, 50);
            btnLogin.Click += BtnLogin_Click;
            pnlCard.Controls.Add(btnLogin);

            pnlCard.Controls.Add(btnLogin);

            // Decor phone bottom-right of card
            var lblDecorBot = new Label
            {
                Text      = "📱",
                Font      = new Font("Segoe UI Emoji", 40f),
                ForeColor = Color.FromArgb(180, TextGreen),
                Size      = new Size(100, 100),
                Location  = new Point(cardW - 110, cH - 120),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlCard.Controls.Add(lblDecorBot);
        }

        // ── Helper: create bordered input panel ───────────────────────────────
        private Panel MakeInputPanel(int x, int y, int w,
                                     string icon, string placeholder,
                                     out TextBox tb, bool isPassword)
        {
            var pnl = new Panel
            {
                Size      = new Size(w, 44),
                Location  = new Point(x, y),
                BackColor = Color.White
            };
            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = RoundedPath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
                e.Graphics.DrawPath(new Pen(BorderGreen, 2f), path);
            };

            var lblIco = new Label
            {
                Text      = icon,
                Font      = new Font("Segoe UI Emoji", 13f),
                Size      = new Size(38, 44),
                Location  = new Point(4, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = MidGreen
            };
            pnl.Controls.Add(lblIco);

            tb = new TextBox
            {
                Font            = new Font("Segoe UI", 11f),
                BorderStyle     = BorderStyle.None,
                BackColor       = Color.White,
                ForeColor       = TextDark,
                PlaceholderText = placeholder,
                Location        = new Point(46, 11),
                Width           = w - 50
            };
            if (isPassword) tb.PasswordChar = '●';
            pnl.Controls.Add(tb);

            return pnl;
        }

        // ── Helper: add subtle outline phone decoration ────────────────────────
        private void ShowForgotPasswordPopup()
        {
            var frm = new Form {
                Text = "Khôi Phục Mật Khẩu",
                Size = new Size(420, 380),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false
            };

            var lblT = new Label { 
                Text = "QUÊN MẬT KHẨU", 
                Font = new Font("Segoe UI", 17, FontStyle.Bold), 
                ForeColor = DarkGreen, 
                Location = new Point(0, 25), 
                Size = new Size(420, 40), 
                TextAlign = ContentAlignment.MiddleCenter 
            };
            frm.Controls.Add(lblT);

            // Phase 1: Verify Username + Email
            var pnlContainer = new Panel { Location = new Point(40, 80), Size = new Size(340, 250) };
            frm.Controls.Add(pnlContainer);

            var lblUser = new Label { Text = "Tên đăng nhập:", Font = new Font("Segoe UI", 10), Location = new Point(0, 0), AutoSize = true };
            var txtUser = new TextBox { Location = new Point(0, 25), Width = 330, Font = new Font("Segoe UI", 11) };
            var lblEmail = new Label { Text = "Email registered:", Font = new Font("Segoe UI", 10), Location = new Point(0, 70), AutoSize = true };
            var txtEmail = new TextBox { Location = new Point(0, 95), Width = 330, Font = new Font("Segoe UI", 11) };
            
            var btnVerify = new Button { 
                Text = "XÁC MINH THÔNG TIN", 
                Location = new Point(0, 160), 
                Size = new Size(330, 45), 
                BackColor = DarkGreen, 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnVerify.FlatAppearance.BorderSize = 0;
            
            pnlContainer.Controls.AddRange(new Control[] { lblUser, txtUser, lblEmail, txtEmail, btnVerify });

            btnVerify.Click += (s, e) => {
                string u = txtUser.Text.Trim();
                string em = txtEmail.Text.Trim();
                if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(em)) {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin xác minh!");
                    return;
                }

                if (Database.VerifyAccount(u, em)) {
                    // Success -> Phase 2: Reset Password
                    pnlContainer.Controls.Clear();
                    lblT.Text = "ĐẶT LẠI MẬT KHẨU";
                    lblT.ForeColor = Color.FromArgb(200, 40, 40);

                    var lblNew = new Label { Text = "Mật khẩu mới:", Font = new Font("Segoe UI", 10), Location = new Point(0, 0), AutoSize = true };
                    var txtNew = new TextBox { Location = new Point(0, 25), Width = 330, Font = new Font("Segoe UI", 11), PasswordChar = '●' };
                    var lblConf = new Label { Text = "Xác nhận mật khẩu:", Font = new Font("Segoe UI", 10), Location = new Point(0, 70), AutoSize = true };
                    var txtConf = new TextBox { Location = new Point(0, 95), Width = 330, Font = new Font("Segoe UI", 11), PasswordChar = '●' };
                    
                    var btnReset = new Button { 
                        Text = "CẬP NHẬT MẬT KHẨU", 
                        Location = new Point(0, 160), 
                        Size = new Size(330, 45), 
                        BackColor = Color.FromArgb(200, 40, 40), 
                        ForeColor = Color.White, 
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        Cursor = Cursors.Hand
                    };
                    btnReset.FlatAppearance.BorderSize = 0;

                    pnlContainer.Controls.AddRange(new Control[] { lblNew, txtNew, lblConf, txtConf, btnReset });

                    btnReset.Click += (s2, e2) => {
                        if (txtNew.Text.Length < 4) {
                            MessageBox.Show("Mật khẩu mới phải có ít nhất 4 ký tự!");
                            return;
                        }
                        if (txtNew.Text != txtConf.Text) {
                            MessageBox.Show("Mật khẩu xác nhận không trùng khớp!");
                            return;
                        }
                        
                        if (Database.ResetPassword(u, txtNew.Text)) {
                            MessageBox.Show("Chúc mừng! Mật khẩu của bạn đã được cập nhật thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frm.Close();
                        } else {
                            MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật. Vui lòng thử lại sau!");
                        }
                    };
                } else {
                    MessageBox.Show("Tên đăng nhập hoặc Email không chính xác trong hệ thống!", "Xác minh thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            frm.ShowDialog();
        }

        private void AddOutlineDecor(Control parent, Point loc, int size, int opacity)
        {
            var lbl = new Label
            {
                Text      = "📱",
                Font      = new Font("Segoe UI Emoji", size * 0.5f),
                ForeColor = Color.FromArgb(opacity, 255, 255, 255),
                Size      = new Size(size + 10, size + 10),
                Location  = loc,
                BackColor = Color.Transparent
            };
            parent.Controls.Add(lbl);
            lbl.SendToBack();
        }

        private void TogglePassword(object? sender, EventArgs e)
        {
            _passwordVisible = !_passwordVisible;
            txtPassword.PasswordChar  = _passwordVisible ? '\0' : '●';
            lblShowPassword.Text      = _passwordVisible ? "🙈" : "👁";
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string u = txtUsername.Text.Trim();
            string p = txtPassword.Text;

            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác thực từ database
            var result = Database.Login(u, p);
            if (result != null)
            {
                this.Hide();
                var shell = new MainShellForm(result.Value.AccountID, result.Value.FullName, result.Value.Role);
                shell.FormClosed += (s2, e2) => this.Close();
                shell.Show();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.\nVui lòng kiểm tra lại!",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // ── Path helpers ──────────────────────────────────────────────────────
        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X,           r.Y,            d, d, 180, 90);
            p.AddArc(r.Right - d,   r.Y,            d, d, 270, 90);
            p.AddArc(r.Right - d,   r.Bottom - d,   d, d,   0, 90);
            p.AddArc(r.X,           r.Bottom - d,   d, d,  90, 90);
            p.CloseFigure();
            return p;
        }

        private static void MakeRounded(Control ctrl, int radius)
        {
            var path = RoundedPath(new Rectangle(0, 0, ctrl.Width, ctrl.Height), radius);
            ctrl.Region = new Region(path);
        }

        private void InitializeComponent() { }
    }

    // ── Gradient Panel (left side green gradient) ─────────────────────────────
    public class GradientPanel : Panel
    {
        private readonly Color _from, _to;
        public GradientPanel(Color from, Color to) { _from = from; _to = to; DoubleBuffered = true; }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var br = new LinearGradientBrush(
                ClientRectangle, _from, _to, 135f);
            e.Graphics.FillRectangle(br, ClientRectangle);
        }
    }

    // ── Rounded Panel ─────────────────────────────────────────────────────────
    public class RoundedPanel : Panel
    {
        private readonly int _r;
        public RoundedPanel(int r) { _r = r; DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = Build(new Rectangle(0, 0, Width - 1, Height - 1), _r);
            using var br   = new SolidBrush(BackColor);
            e.Graphics.FillPath(br, path);
            this.Region = new Region(path);
        }

        private static GraphicsPath Build(Rectangle r, int radius)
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

    // ── Rounded Button ────────────────────────────────────────────────────────
    public class RoundedButton : Button
    {
        public RoundedButton() { DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Build(rect, 26);
            using var br   = new SolidBrush(BackColor);
            g.FillPath(br, path);
            this.Region = new Region(path);

            var sf = new StringFormat
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(Text, Font, new SolidBrush(ForeColor),
                new RectangleF(0, 0, Width, Height), sf);
        }

        private static GraphicsPath Build(Rectangle r, int radius)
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
}
