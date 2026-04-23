using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public class AdminWarehousePageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;

        // ── Palette ──────────────────────────────────────────────────
        private readonly Color C_Bg        = Color.FromArgb(248, 250, 252);
        private readonly Color C_White     = Color.White;
        private readonly Color C_Primary   = Color.FromArgb(79, 70, 229);
        private readonly Color C_Secondary = Color.FromArgb(16, 185, 129);
        private readonly Color C_TextMain  = Color.FromArgb(15, 23, 42);
        private readonly Color C_TextMuted = Color.FromArgb(100, 116, 139);
        private readonly Color C_Border    = Color.FromArgb(226, 232, 240);
        private readonly Color C_RowAlt    = Color.FromArgb(252, 253, 254);
        private readonly Color C_Red       = Color.FromArgb(239, 68, 68);
        private readonly Color C_Amber     = Color.FromArgb(245, 158, 11);
        private readonly Color C_Info      = Color.FromArgb(59, 130, 246);
        private readonly Color C_Header    = Color.FromArgb(249, 250, 251);

        // ── State ────────────────────────────────────────────────────
        private int     _activeTab = 0;
        private Panel   _tabContentPanel;
        private Panel[] _tabBtns = new Panel[3];

        public AdminWarehousePageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.Controls.Clear();
            _host.BackColor = C_Bg;
            BuildHeader();
            BuildTabBar();
            BuildTabContentArea();
            ShowTab(0);
        }

        // ── Page header ──────────────────────────────────────────────
        private void BuildHeader()
        {
            var hdr = new Panel { Location = new Point(0, 0), Size = new Size(_host.Width, 86), BackColor = Color.Transparent };
            _host.Controls.Add(hdr);

            hdr.Controls.Add(new Label
            {
                Text      = "Quản Lý Kho Hàng",
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = C_TextMain,
                Location  = new Point(32, 16),
                Size      = new Size(500, 44),
                TextAlign = ContentAlignment.MiddleLeft
            });
            hdr.Controls.Add(new Label
            {
                Text      = "Theo dõi tồn kho, nhập hàng IMEI và quản lý đối tác cung cấp thiết bị",
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = C_TextMuted,
                Location  = new Point(34, 62),
                Size      = new Size(700, 22),
                TextAlign = ContentAlignment.MiddleLeft
            });
        }

        // ── Tab bar ──────────────────────────────────────────────────
        private void BuildTabBar()
        {
            var tabBar = new Panel
            {
                Location  = new Point(32, 100),
                Size      = new Size(_host.Width - 64, 48),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(tabBar);

            // Separator line
            tabBar.Paint += (s, e) =>
                e.Graphics.DrawLine(new Pen(C_Border, 1f), 0, tabBar.Height - 1, tabBar.Width, tabBar.Height - 1);

            string[] labels = { "Tổng Quan Kho", "Nhập Hàng Mới", "Lịch Sử & NCC" };
            int x = 0;
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var tab = MakeTabBtn(tabBar, labels[i], x, idx == 0);
                tab.Click += (s, e) => ShowTab(idx);
                foreach (Control c in tab.Controls) c.Click += (s, e) => ShowTab(idx);
                _tabBtns[i] = tab;
                x += 170;
            }
        }

        private Panel MakeTabBtn(Panel parent, string text, int x, bool active)
        {
            var btn = new Panel
            {
                Location  = new Point(x, 0),
                Size      = new Size(160, 48),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };
            parent.Controls.Add(btn);

            btn.Controls.Add(new Label
            {
                Text      = text,
                Name      = "lbl",
                Font      = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = active ? C_Primary : C_TextMuted,
                Size      = new Size(160, 44),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            });
            btn.Controls.Add(new Panel
            {
                Name      = "ind",
                Location  = new Point(8, 44),
                Size      = new Size(144, 3),
                BackColor = active ? C_Primary : Color.Transparent
            });
            return btn;
        }

        private void BuildTabContentArea()
        {
            _tabContentPanel = new Panel
            {
                Location  = new Point(32, 162),
                Size      = new Size(_host.Width - 64, _host.Height - 170),
                BackColor = Color.Transparent
            };
            _host.Controls.Add(_tabContentPanel);
        }

        private void ShowTab(int idx)
        {
            _activeTab = idx;
            for (int i = 0; i < 3; i++)
            {
                bool active = i == idx;
                var btn = _tabBtns[i];
                var lbl = (Label)btn.Controls["lbl"];
                var ind = btn.Controls["ind"];
                lbl.ForeColor = active ? C_Primary : C_TextMuted;
                lbl.Font      = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);
                ind.BackColor = active ? C_Primary : Color.Transparent;
            }
            _tabContentPanel.SuspendLayout();
            ClearPanel(_tabContentPanel);
            switch (idx)
            {
                case 0: BuildInventoryTab(); break;
                case 1: BuildImportTab();    break;
                case 2: BuildHistoryTab();   break;
            }
            _tabContentPanel.ResumeLayout();
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB 0 – TỔNG QUAN KHO
        // ═══════════════════════════════════════════════════════════════
        private void BuildInventoryTab()
        {
            int W = _tabContentPanel.Width;
            int H = _tabContentPanel.Height;
            var inv = Database.AdminGetInventoryOverview();
            int total = inv.Count, low = 0, empty = 0, imei = 0;
            foreach (var v in inv) { imei += v.IMEICount; if (v.Stock <= 0) empty++; else if (v.Stock < 5) low++; }

            // ── Stat cards ───────────────────────────────────────────
            int cW = (W - 48) / 4;
            var (sd0, sd1, sd2, sd3) = (
                ("Biến Thể",  total.ToString(), C_Info,      "📦"),
                ("Sắp Hết",   low.ToString(),   C_Amber,     "⚠️"),
                ("Đã Hết",    empty.ToString(),  C_Red,       "🚫"),
                ("Tồn IMEI",  imei.ToString(),   C_Secondary, "📱")
            );
            _tabContentPanel.Controls.Add(StatCard(sd0.Item1, sd0.Item2, sd0.Item4, sd0.Item3, 0,       cW));
            _tabContentPanel.Controls.Add(StatCard(sd1.Item1, sd1.Item2, sd1.Item4, sd1.Item3, cW+16,   cW));
            _tabContentPanel.Controls.Add(StatCard(sd2.Item1, sd2.Item2, sd2.Item4, sd2.Item3, (cW+16)*2, cW));
            _tabContentPanel.Controls.Add(StatCard(sd3.Item1, sd3.Item2, sd3.Item4, sd3.Item3, (cW+16)*3, cW));

            // ── Toolbar ───────────────────────────────────────────────
            var toolbar = MakeCard(new Point(0, 116), new Size(W, 56));
            _tabContentPanel.Controls.Add(toolbar);

            // Search
            var sBg = new Panel { Location = new Point(16, 12), Size = new Size(300, 32), BackColor = Color.FromArgb(241, 245, 249) };
            Rc(sBg, 8); toolbar.Controls.Add(sBg);
            var searchBox = new TextBox
            {
                Location      = new Point(10, 6), Size = new Size(278, 20),
                Font          = new Font("Segoe UI", 10f), PlaceholderText = "Tìm sản phẩm, hãng...",
                BorderStyle   = BorderStyle.None, BackColor = sBg.BackColor
            };
            sBg.Controls.Add(searchBox);

            // Brand filter
            var cmbBrand = new ComboBox
            {
                Location     = new Point(332, 14), Size = new Size(164, 28),
                Font         = new Font("Segoe UI", 10f), DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle    = FlatStyle.Flat, BackColor = Color.FromArgb(241, 245, 249)
            };
            cmbBrand.Items.Add("TẤT CẢ HÃNG");
            foreach (var b in Database.GetBrands()) cmbBrand.Items.Add(b.Name.ToUpper());
            cmbBrand.SelectedIndex = 0;
            toolbar.Controls.Add(cmbBrand);

            var chkLow = new CheckBox
            {
                Text = "Chỉ hàng sắp hết", Font = new Font("Segoe UI", 9.5f),
                ForeColor = C_Amber, Location = new Point(512, 16), Size = new Size(180, 24)
            };
            toolbar.Controls.Add(chkLow);

            // Sync button
            var btnSync = SBtn("🔄 Đồng bộ tồn", new Point(W - 160, 12), new Size(140, 32), C_Header, C_Primary, () =>
            {
                if (MessageBox.Show("Hệ thống sẽ đếm lại tất cả mã IMEI chưa bán để cập nhật số tồn kho chính xác nhất.\n\nBạn có muốn thực hiện?", "Đồng bộ tồn kho", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Database.AdminSyncInventory();
                    MessageBox.Show("Đã đồng bộ thành công!");
                    ShowTab(0);
                }
            });
            toolbar.Controls.Add(btnSync);

            // ── Table ─────────────────────────────────────────────────
            var tbl = MakeCard(new Point(0, 188), new Size(W, H - 190));
            _tabContentPanel.Controls.Add(tbl);

            int[] cws   = { (int)(W*0.05), (int)(W*0.28), (int)(W*0.08), (int)(W*0.11), (int)(W*0.10), (int)(W*0.07), (int)(W*0.07), (int)(W*0.12), (int)(W*0.11) };
            string[] hh = { "#", "Sản Phẩm", "RAM", "Dung Lượng", "Màu Sắc", "Tồn", "IMEI", "Giá Nhập", "Thao Tác" };

            var hdrPnl = new Panel { Location = new Point(0, 0), Size = new Size(W - 2, 44), BackColor = C_Header };
            tbl.Controls.Add(hdrPnl);
            DrawHdr(hdrPnl, hh, cws);

            var scr = new Panel { Location = new Point(0, 44), Size = new Size(W - 2, tbl.Height - 46), AutoScroll = true };
            tbl.Controls.Add(scr);
            if (inv.Count == 0) scr.Controls.Add(EmptyLbl("Không có dữ liệu tồn kho.", W));

            int ry = 0;
            for (int i = 0; i < inv.Count; i++)
            {
                var v   = inv[i];
                var row = new Panel
                {
                    Location  = new Point(0, ry), Size = new Size(W - 20, 52),
                    BackColor = i % 2 == 1 ? C_RowAlt : C_White, Tag = (v.ProductName, v.Brand, v.Stock)
                };
                scr.Controls.Add(row);
                row.Paint += (s, e) => e.Graphics.DrawLine(new Pen(C_Border, 1f), 0, row.Height - 1, row.Width, row.Height - 1);

                int rx = 0;
                RL(row, (i+1).ToString(),  rx, cws[0], C_TextMuted);         rx += cws[0];
                RL(row, v.ProductName,     rx, cws[1], C_TextMain, true);    rx += cws[1];
                RL(row, v.RAM,             rx, cws[2], C_TextMuted);         rx += cws[2];
                RL(row, v.Capacity,        rx, cws[3], C_TextMuted);         rx += cws[3];
                RL(row, v.ColorName,       rx, cws[4], C_TextMuted);         rx += cws[4];
                Color sc = v.Stock <= 0 ? C_Red : v.Stock < 5 ? C_Amber : C_Secondary;
                RL(row, v.Stock.ToString(),    rx, cws[5], sc, true);        rx += cws[5];
                RL(row, v.IMEICount.ToString(),rx, cws[6], C_Info, true);    rx += cws[6];
                RL(row, FmtMoney(v.AvgCost),   rx, cws[7], C_TextMain);      rx += cws[7];
                row.Controls.Add(IBtn("📱", new Point(rx+24, 10), C_Primary, "Danh sách IMEI", 
                    () => ShowImeiListDialog(v.VariantID, v.ProductName, v.Capacity, v.ColorName)));
                ry += 52;
            }

            // Filter logic
            Action filter = null; filter = () =>
            {
                string q  = searchBox.Text.ToLower();
                string br = cmbBrand.SelectedIndex > 0 ? cmbBrand.SelectedItem.ToString().ToLower() : "";
                scr.SuspendLayout(); int cy2 = 0;
                foreach (Control r in scr.Controls)
                    if (r is Panel p && p.Tag is (string n, string b, int s))
                    {
                        bool ok = (q == "" || n.ToLower().Contains(q) || b.ToLower().Contains(q))
                               && (br == "" || br == "tất cả hãng" || b.ToLower() == br)
                               && (!chkLow.Checked || s < 5);
                        p.Visible = ok; if (ok) { p.Location = new Point(0, cy2); cy2 += p.Height; }
                    }
                scr.ResumeLayout();
            };
            searchBox.TextChanged           += (s, e) => filter();
            cmbBrand.SelectedIndexChanged   += (s, e) => filter();
            chkLow.CheckedChanged           += (s, e) => filter();
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB 1 – NHẬP HÀNG MỚI
        // ═══════════════════════════════════════════════════════════════
        private void BuildImportTab()
        {
            int W = _tabContentPanel.Width;
            int H = _tabContentPanel.Height;
            var outer = new Panel { Location = new Point(0, 0), Size = new Size(W, H), AutoScroll = true };
            _tabContentPanel.Controls.Add(outer);

            // Pending list & Variant Cache
            var pLines = new List<(int vId, string pN, string vN, int q, long c, List<string> imeis)>();
            var vList = new List<(int vId, string Cap, string Clr, long P, int S)>();


            // ── Form card ─────────────────────────────────────────────
            var fCard = MakeCard(new Point(0, 0), new Size(W, 350)); // Tăng chiều cao (320->350)
            outer.Controls.Add(fCard);
            fCard.Controls.Add(new Label
            {
                Text = "Tạo Phiếu Nhập Kho", Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = C_TextMain, Location = new Point(24, 16), Size = new Size(340, 30)
            });

            var suppliers = Database.AdminGetSuppliers();
            // Row 1: NCC + Notes
            int ry1 = 54;
            fCard.Controls.Add(FLbl("NHÀ CUNG CẤP", 24, ry1));
            var cmbSup = new ComboBox { Location=new Point(24, ry1 + 22), Size=new Size(280, 32), Font=new Font("Segoe UI", 10.5f), DropDownStyle=ComboBoxStyle.DropDownList, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(243, 244, 246) };
            cmbSup.Items.Add("-- Chọn nhà cung cấp --"); foreach (var s in suppliers) cmbSup.Items.Add(s.Name); cmbSup.SelectedIndex=0;
            fCard.Controls.Add(cmbSup);

            fCard.Controls.Add(FLbl("GHI CHÚ NHẬP KHO", 320, ry1));
            var txtNotes = new TextBox { Location=new Point(320, ry1 + 22), Size=new Size(W-344, 32), Font=new Font("Segoe UI", 10.5f), BorderStyle=BorderStyle.FixedSingle };
            fCard.Controls.Add(txtNotes);

            // Row 2: Product + Variant
            int ry2 = 120;
            var prods = Database.AdminGetAllProducts();
            fCard.Controls.Add(FLbl("SẢN PHẨM", 24, ry2));

            int selectedPid = -1;
            var pnlPSel = new Panel { Location=new Point(24, ry2 + 22), Size=new Size(280, 32), BackColor=Color.FromArgb(243, 244, 246), Cursor=Cursors.Hand };
            Rc(pnlPSel, 6); fCard.Controls.Add(pnlPSel);
            var lblPSel = new Label { Text = "-- Nhấn để tìm sản phẩm --", Font = new Font("Segoe UI", 10f), ForeColor = C_TextMuted, Location = new Point(8, 0), Size = new Size(240, 32), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            pnlPSel.Controls.Add(lblPSel);
            pnlPSel.Controls.Add(new Label { Text = "🔍", Font = new Font("Segoe UI", 10f), Location = new Point(252, 0), Size = new Size(28, 32), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand });

            fCard.Controls.Add(FLbl("BIẾN THỂ", 320, ry2));
            var cmbV = new ComboBox { Location=new Point(320, ry2 + 22), Size=new Size(260, 32), Font=new Font("Segoe UI", 10.5f), DropDownStyle=ComboBoxStyle.DropDownList, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(243, 244, 246), Enabled=false };
            cmbV.Items.Add("-- Phải chọn SP --"); cmbV.SelectedIndex=0;
            fCard.Controls.Add(cmbV);

            pnlPSel.Click += (s, e) => {
                var pick = ShowProductPicker(prods);
                if (pick != null) {
                    selectedPid = pick.Value.ID;
                    lblPSel.Text = pick.Value.Name;
                    lblPSel.ForeColor = C_Primary;
                    lblPSel.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

                    // Update Variants
                    cmbV.Items.Clear(); vList.Clear();
                    var data = Database.GetProductVariants(pick.Value.Name);
                    if (data != null && data.Count > 0) {
                        foreach (var vv in data) { 
                            vList.Add((vv.VariantID, vv.Capacity, vv.ColorName, vv.Price, vv.Stock));
                            cmbV.Items.Add($"{vv.Capacity} | {vv.ColorName} (Hiện có: {vv.Stock})");
                        }
                        cmbV.SelectedIndex = 0; cmbV.Enabled = true;
                    } else {
                        cmbV.Items.Add("-- SP không có biến thể --"); cmbV.SelectedIndex = 0; cmbV.Enabled = false;
                    }
                }
            };
            foreach(Control c in pnlPSel.Controls) c.Click += (s,e) => { MouseEventArgs me = new MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0); pnlPSel.AutoScroll = true; pnlPSel.Focus(); pnlPSel_Click(pnlPSel, EventArgs.Empty); };
            void pnlPSel_Click(object sender, EventArgs e) { pnlPSel.GetType().GetMethod("OnClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(pnlPSel, new object[] { e }); }

            // Row 3: Qty + Cost + IMEI
            int ry3 = 186;
            fCard.Controls.Add(FLbl("SỐ LƯỢNG", 24, ry3));
            var txtQ = new TextBox { Location=new Point(24, ry3 + 22), Size=new Size(80, 32), Font=new Font("Segoe UI", 10.5f), Text="1", TextAlign=HorizontalAlignment.Center, BorderStyle=BorderStyle.FixedSingle };
            fCard.Controls.Add(txtQ);

            fCard.Controls.Add(FLbl("GIÁ NHẬP (VND)", 120, ry3));
            var txtC = new TextBox { Location=new Point(120, ry3 + 22), Size=new Size(184, 32), Font=new Font("Segoe UI", 10.5f), PlaceholderText="Ví dụ: 20000000", BorderStyle=BorderStyle.FixedSingle };
            fCard.Controls.Add(txtC);

            fCard.Controls.Add(FLbl("DANH SÁCH MÃ IMEI (mỗi dòng 1 mã, trùng sẽ tự bỏ qua)", 320, ry3));
            var txtI = new RichTextBox { Location=new Point(320, ry3 + 22), Size=new Size(W-344, 76), Font=new Font("Consolas", 10f), BorderStyle=BorderStyle.FixedSingle };
            fCard.Controls.Add(txtI);

            // Auto-update quantity based on IMEI count
            txtI.TextChanged += (s, e) =>
            {
                var linesArr = txtI.Text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                if (linesArr.Length > 0) txtQ.Text = linesArr.Length.ToString();
            };

            // Pending list
            var wCard  = MakeCard(new Point(0, 336), new Size(W, 280));
            outer.Controls.Add(wCard);
            var lblTotal = new Label { Text="Tổng: 0 đ", Font=new Font("Segoe UI Semibold",13f), ForeColor=C_Primary, Location=new Point(0, 632), Size=new Size(500,36) };
            outer.Controls.Add(lblTotal);

            Action render = null; render = () =>
            {
                ClearPanel(wCard);
                wCard.Controls.Add(new Label { Text="Mặt Hàng Chờ Nhập", Font=new Font("Segoe UI",12f,FontStyle.Bold), ForeColor=C_TextMain, Location=new Point(20,14), Size=new Size(320,28) });
                if (pLines.Count == 0)
                {
                    wCard.Controls.Add(new Label { Text="Danh sách trống, thêm mặt hàng bên trên.", ForeColor=C_TextMuted, Location=new Point(20,52), Size=new Size(500,28) });
                    lblTotal.Text = "Tổng: 0 đ"; return;
                }
                int[] gw   = { (int)(W*0.05), (int)(W*0.28), (int)(W*0.20), (int)(W*0.08), (int)(W*0.16), (int)(W*0.16), (int)(W*0.07) };
                string[] gn = { "#", "Sản Phẩm", "Biến Thể", "SL", "Đơn Giá", "Thành Tiền", "Xóa" };
                var gh = new Panel { Location=new Point(0,50), Size=new Size(W-2,38), BackColor=C_Header }; wCard.Controls.Add(gh); DrawHdr(gh,gn,gw);
                int gy=88; long tot=0;
                for (int i=0; i<pLines.Count; i++)
                {
                    var L=pLines[i]; int ci=i; long lt=L.q*L.c; tot+=lt;
                    var r=new Panel { Location=new Point(0,gy), Size=new Size(W-2,48), BackColor=i%2==1?C_RowAlt:C_White }; wCard.Controls.Add(r);
                    r.Paint+=(s,e)=>e.Graphics.DrawLine(new Pen(C_Border,1f),0,r.Height-1,r.Width,r.Height-1);
                    int gx=0;
                    RL(r,(i+1).ToString(),gx,gw[0],C_TextMuted);gx+=gw[0];
                    RL(r,L.pN,gx,gw[1],C_TextMain,true);gx+=gw[1];
                    RL(r,L.vN,gx,gw[2],C_TextMuted);gx+=gw[2];
                    RL(r,L.q.ToString(),gx,gw[3],C_TextMain,true);gx+=gw[3];
                    RL(r,FmtMoney(L.c),gx,gw[4],C_TextMuted);gx+=gw[4];
                    RL(r,FmtMoney(lt),gx,gw[5],C_Primary,true);gx+=gw[5];
                    r.Controls.Add(IBtn("✕",new Point(gx+8,8),C_Red,"Xóa",()=>{pLines.RemoveAt(ci);render();}));
                    gy+=48;
                }
                wCard.Height=gy+16; lblTotal.Text="Tổng Giá Trị: "+FmtMoney(tot);
                lblTotal.Location=new Point(0, wCard.Bottom+10);
            };

            // Action buttons inside form card
            fCard.Controls.Add(SBtn("Thêm vào danh sách", new Point(24, 304), new Size(220, 36), C_TextMain, Color.White, ()=>
            {
                if (selectedPid == -1 || cmbV.SelectedIndex < 0 || vList.Count == 0){MessageBox.Show("Chọn Sản phẩm & Biến thể!");return;}
                if (!int.TryParse(txtQ.Text,out int q)||q<=0){MessageBox.Show("Số lượng không hợp lệ!");return;}
                long.TryParse(txtC.Text.Replace(",","").Replace(".",""),out long c);
                if (c<=0){MessageBox.Show("Giá nhập không hợp lệ!");return;}
                var v=vList[cmbV.SelectedIndex];
                var ims=new List<string>(txtI.Text.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries));
                pLines.Add((v.vId,lblPSel.Text,$"{v.Cap} {v.Clr}",q,c,ims));
                txtQ.Text="1";txtC.Clear();txtI.Clear(); selectedPid = -1; lblPSel.Text="-- Chọn sản phẩm --"; lblPSel.Font=new Font("Segoe UI",10f); lblPSel.ForeColor=C_TextMuted; cmbV.Items.Clear(); cmbV.Items.Add("-- Phải chọn SP --"); cmbV.SelectedIndex=0; cmbV.Enabled=false; render();
            }));

            fCard.Controls.Add(SBtn("💾  XÁC NHẬN NHẬP KHO", new Point(W - 248, 304), new Size(224, 36), C_Secondary, Color.White, ()=>
            {
                if (cmbSup.SelectedIndex<=0||pLines.Count==0){MessageBox.Show("Thiếu NCC hoặc danh sách hàng!");return;}
                if (MessageBox.Show("Xác nhận nhập "+pLines.Count+" mặt hàng?","Xác nhận",MessageBoxButtons.YesNo)==DialogResult.No) return;
                var lines=new List<(int,int,long)>(); foreach(var L in pLines) lines.Add((L.vId,L.q,L.c));
                int sid=suppliers[cmbSup.SelectedIndex-1].ID;
                if (Database.AdminSaveImport(sid,_shell.CurrentAccountID,txtNotes.Text.Trim(),lines))
                {
                    foreach(var L in pLines) if(L.imeis.Count>0) Database.AdminImportIMEIs(L.vId,L.imeis);
                    MessageBox.Show("Nhập kho thành công!","OK",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    pLines.Clear(); render(); cmbSup.SelectedIndex=0; txtNotes.Clear();
                }
                else MessageBox.Show("Lỗi khi lưu phiếu nhập!","Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }));

            render();
        }

        // ═══════════════════════════════════════════════════════════════
        //  TAB 2 – LỊCH SỬ & NCC
        // ═══════════════════════════════════════════════════════════════
        private void BuildHistoryTab()
        {
            int W = _tabContentPanel.Width;
            int H = _tabContentPanel.Height;
            var outer = new Panel { Location=new Point(0,0), Size=new Size(W,H), AutoScroll=true };
            _tabContentPanel.Controls.Add(outer);

            // Import history card
            var imports = Database.AdminGetImports();
            int hH = Math.Max(180, Math.Min(300, imports.Count*52+60));
            outer.Controls.Add(new Label { Text="Lịch Sử Nhập Hàng", Font=new Font("Segoe UI",13f,FontStyle.Bold), ForeColor=C_TextMain, Location=new Point(0,8), Size=new Size(400,34) });
            var hCard = MakeCard(new Point(0,48), new Size(W, hH)); outer.Controls.Add(hCard);

            int[] hw    = { (int)(W*0.13), (int)(W*0.15), (int)(W*0.25), (int)(W*0.18), (int)(W*0.18), (int)(W*0.11) };
            string[] hh = { "Số Phiếu","Ngày Nhập","Nhà Cung Cấp","Người Nhập","Giá Trị","Xem" };
            var hhd = new Panel { Location=new Point(0,0), Size=new Size(W-2,42), BackColor=C_Header }; hCard.Controls.Add(hhd); DrawHdr(hhd,hh,hw);
            var hscr = new Panel { Location=new Point(0,42), Size=new Size(W-2,hH-44), AutoScroll=true }; hCard.Controls.Add(hscr);
            int hy=0;
            for (int i=0;i<imports.Count;i++)
            {
                var imp=imports[i];
                var r=new Panel { Location=new Point(0,hy), Size=new Size(hscr.Width-20,50), BackColor=i%2==1?C_RowAlt:C_White }; hscr.Controls.Add(r);
                r.Paint+=(s,e)=>e.Graphics.DrawLine(new Pen(C_Border,1f),0,r.Height-1,r.Width,r.Height-1);
                int rx=0;
                RL(r,"PN-"+imp.ImportID.ToString("D5"),rx,hw[0],C_Primary,true);rx+=hw[0];
                RL(r,imp.Date,rx,hw[1],C_TextMuted);rx+=hw[1];
                RL(r,imp.Supplier,rx,hw[2],C_TextMain,true);rx+=hw[2];
                RL(r,imp.StaffName,rx,hw[3],C_TextMuted);rx+=hw[3];
                RL(r,FmtMoney(imp.TotalAmount),rx,hw[4],C_Secondary,true);rx+=hw[4];
                r.Controls.Add(IBtn("👁️",new Point(rx+14,10),C_Info,"Chi tiết",()=>ShowImportDetail(imp.ImportID,imp.Supplier,imp.Date)));
                hy+=50;
            }
            if (imports.Count==0) hscr.Controls.Add(EmptyLbl("Chưa có phiếu nhập nào.",W));

            // Suppliers card
            int sTop = hH+68;
            outer.Controls.Add(new Label { Text="Danh Sách Nhà Cung Cấp", Font=new Font("Segoe UI",13f,FontStyle.Bold), ForeColor=C_TextMain, Location=new Point(0,sTop), Size=new Size(400,34) });
            outer.Controls.Add(SBtn("+ Thêm NCC",new Point(W-140,sTop+2),new Size(130,34),C_Primary,Color.White,()=>ShowSupplierDlg(0)));
            sTop+=44;
            var sups = Database.AdminGetSuppliers();
            int sH = Math.Max(180, Math.Min(320, sups.Count*52+60));
            var sCard = MakeCard(new Point(0,sTop), new Size(W,sH)); outer.Controls.Add(sCard);

            int[] sw    = { (int)(W*0.06), (int)(W*0.25), (int)(W*0.15), (int)(W*0.18), (int)(W*0.26), (int)(W*0.10) };
            string[] sh = { "ID","Tên Đối Tác","Liên Hệ","Email","Địa Chỉ","Sửa" };
            var shd = new Panel { Location=new Point(0,0), Size=new Size(W-2,42), BackColor=C_Header }; sCard.Controls.Add(shd); DrawHdr(shd,sh,sw);
            var sscr = new Panel { Location=new Point(0,42), Size=new Size(W-2,sH-44), AutoScroll=true }; sCard.Controls.Add(sscr);
            int sy=0;
            for (int i=0;i<sups.Count;i++)
            {
                var s=sups[i];
                var r=new Panel { Location=new Point(0,sy), Size=new Size(sscr.Width-20,50), BackColor=i%2==1?C_RowAlt:C_White }; sscr.Controls.Add(r);
                r.Paint+=(s2,e)=>e.Graphics.DrawLine(new Pen(C_Border,1f),0,r.Height-1,r.Width,r.Height-1);
                int rx=0;
                RL(r,s.ID.ToString(),rx,sw[0],C_TextMuted);rx+=sw[0];
                RL(r,s.Name,rx,sw[1],C_TextMain,true);rx+=sw[1];
                RL(r,s.Phone,rx,sw[2],C_TextMuted);rx+=sw[2];
                RL(r,s.Email,rx,sw[3],C_TextMuted);rx+=sw[3];
                RL(r,s.Address,rx,sw[4],C_TextMuted);rx+=sw[4];
                r.Controls.Add(IBtn("✏️",new Point(rx+12,10),C_Amber,"Chỉnh sửa",()=>ShowSupplierDlg(s.ID)));
                sy+=50;
            }
            if (sups.Count==0) sscr.Controls.Add(EmptyLbl("Chưa có nhà cung cấp nào.",W));
        }

        // ═══════════════════════════════════════════════════════════════
        //  DIALOGS
        // ═══════════════════════════════════════════════════════════════
        private void ShowImportDetail(int id,string sup,string date)
        {
            var dlg=new Form{Text="Chi tiết phiếu PN-"+id,Size=new Size(580,460),StartPosition=FormStartPosition.CenterParent,BackColor=C_White};
            dlg.Controls.Add(new Label{Text="PHIẾU NHẬP PN-"+id.ToString("D5"),Font=new Font("Segoe UI Bold",14f),ForeColor=C_TextMain,Location=new Point(20,14),Size=new Size(400,30)});
            dlg.Controls.Add(new Label{Text="NCC: "+sup+"  |  Ngày: "+date,ForeColor=C_TextMuted,Location=new Point(20,48),Size=new Size(500,22)});
            var pnl=new Panel{Location=new Point(20,78),Size=new Size(520,320),AutoScroll=true,BackColor=Color.FromArgb(248,250,252),BorderStyle=BorderStyle.FixedSingle};
            dlg.Controls.Add(pnl);
            var dets=Database.AdminGetImportDetails(id); int dy=10;
            foreach(var d in dets)
            {
                pnl.Controls.Add(new Label{Text="• "+d.ProductName+" ("+d.Capacity+") x "+d.Quantity+" – "+FmtMoney(d.ImportPrice),
                    Font=new Font("Segoe UI Semibold",10f),ForeColor=C_TextMain,Location=new Point(10,dy),Size=new Size(500,28)});
                        dy+=34;
            }
            dlg.ShowDialog(_shell);
        }

        private (int ID, string Name)? ShowProductPicker(List<(int ID, string Name, string Brand, long MinPrice, int TotalStock, string Status, int VariantCount, string Thumbnail)> prods)
        {
            (int ID, string Name)? result = null;
            var dlg = new Form { Text = "Tìm kiếm sản phẩm", Size = new Size(500, 550), StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            
            dlg.Controls.Add(new Label { Text = "CHỌN SẢN PHẨM NHẬP KHO", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = C_Primary, Location = new Point(20, 16), Size = new Size(400, 30) });
            
            var txtS = new TextBox { Location = new Point(20, 56), Size = new Size(445, 32), Font = new Font("Segoe UI", 12f), PlaceholderText = "🔍 Nhập tên sản phẩm để tìm..." };
            dlg.Controls.Add(txtS);

            var lb = new ListBox { Location = new Point(20, 100), Size = new Size(445, 350), Font = new Font("Segoe UI", 10.5f), BorderStyle = BorderStyle.FixedSingle };
            dlg.Controls.Add(lb);

            Action filter = () => {
                lb.Items.Clear();
                string q = txtS.Text.Trim().ToLower();
                var matches = prods.Where(p => string.IsNullOrEmpty(q) || p.Name.ToLower().Contains(q) || p.Brand.ToLower().Contains(q)).Take(50).ToList();
                foreach (var m in matches) lb.Items.Add($"{m.Name} ({m.Brand}) | ID:{m.ID}");
            };
            filter();
            txtS.TextChanged += (s, e) => filter();

            lb.DoubleClick += (s, e) => {
                if (lb.SelectedIndex >= 0) {
                    string txt = lb.SelectedItem.ToString();
                    int idStart = txt.LastIndexOf("ID:") + 3;
                    int id = int.Parse(txt.Substring(idStart));
                    var p = prods.First(x => x.ID == id);
                    result = (p.ID, p.Name);
                    dlg.Close();
                }
            };

            var btnOk = SBtn("XÁC NHẬN CHỌN", new Point(20, 460), new Size(445, 40), C_Primary, Color.White, () => {
                if (lb.SelectedIndex >= 0) {
                    string txt = lb.SelectedItem.ToString();
                    int idStart = txt.LastIndexOf("ID:") + 3;
                    int id = int.Parse(txt.Substring(idStart));
                    var p = prods.First(x => x.ID == id);
                    result = (p.ID, p.Name);
                    dlg.Close();
                } else MessageBox.Show("Vui lòng chọn một sản phẩm!");
            });
            dlg.Controls.Add(btnOk);

            dlg.ShowDialog(_shell);
            return result;
        }



        private void ShowImeiListDialog(int vId, string pNm, string cap, string clr)
        {
            var imeis = Database.GetIMEIsByVariant(vId);
            var dlg = new Form
            {
                Text = $"Danh sách IMEI - {pNm}",
                Size = new Size(450, 520),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = C_White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // 1. Header Area
            var pnlHdr = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.FromArgb(249, 250, 251) };
            dlg.Controls.Add(pnlHdr);

            pnlHdr.Controls.Add(new Label { Text = "📱 DANH SÁCH MÃ IMEI", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(24, 18), AutoSize = true });
            pnlHdr.Controls.Add(new Label { Text = $"{pNm} ({cap} · {clr})", Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted, Location = new Point(27, 44), AutoSize = true });
            
            var badge = new Panel { Location = new Point(24, 68), Size = new Size(110, 22), BackColor = Color.FromArgb(236, 253, 245) };
            Rc(badge, 4); pnlHdr.Controls.Add(badge);
            badge.Controls.Add(new Label { Text = $"Tồn: {imeis.Count} máy", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = C_Secondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });

            // 2. List Container (Just for viewing)
            var main = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 10, 10, 10) };
            dlg.Controls.Add(main);
            main.BringToFront();

            var listPnl = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            main.Controls.Add(listPnl);

            int y = 0;
            for (int i = 0; i < imeis.Count; i++)
            {
                var row = new Panel { Location = new Point(0, y), Size = new Size(listPnl.Width - 5, 36), BackColor = i % 2 == 1 ? C_RowAlt : C_White };
                listPnl.Controls.Add(row);
                row.Paint += (s, e) => e.Graphics.DrawLine(new Pen(C_Border, 1f), 0, row.Height - 1, row.Width, row.Height - 1);

                row.Controls.Add(new Label { Text = (i + 1).ToString() + ".", Font = new Font("Segoe UI", 9f), ForeColor = C_TextMuted, Location = new Point(0, 0), Size = new Size(40, 36), TextAlign = ContentAlignment.MiddleCenter });
                row.Controls.Add(new Label { Text = imeis[i], Font = new Font("Consolas", 11f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(50, 0), Size = new Size(300, 36), TextAlign = ContentAlignment.MiddleLeft });
                y += 36;
            }

            if (imeis.Count == 0)
            {
                listPnl.Controls.Add(new Label { Text = "(Chưa có dữ liệu)", Font = new Font("Segoe UI", 9.5f, FontStyle.Italic), ForeColor = C_TextMuted, Dock = DockStyle.Top, Height = 100, TextAlign = ContentAlignment.MiddleCenter });
            }

            // 3. Footer
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = C_White };
            dlg.Controls.Add(footer);
            footer.Controls.Add(SBtn("ĐÓNG", new Point(160, 10), new Size(130, 36), Color.FromArgb(241, 245, 249), C_TextMain, () => dlg.Close()));

            dlg.ShowDialog(_shell);
        }

        private void ShowSupplierDlg(int id)
        {
            var dlg=new Form{Text=id==0?"Thêm NCC":"Sửa NCC",Size=new Size(430,440),StartPosition=FormStartPosition.CenterParent,
                BackColor=C_White,FormBorderStyle=FormBorderStyle.FixedDialog};
            var sup=id>0?Database.AdminGetSuppliers().Find(x=>x.ID==id):(ID:0,Name:"",Phone:"",Email:"",Address:"",IsActive:true);
            int y=20;
            Func<string,string,TextBox> af=(lbl,val)=>{
                dlg.Controls.Add(new Label{Text=lbl.ToUpper(),Font=new Font("Segoe UI Bold",8.5f),ForeColor=C_TextMuted,Location=new Point(24,y),Size=new Size(320,18)});
                var t=new TextBox{Location=new Point(24,y+20),Size=new Size(366,30),Font=new Font("Segoe UI",10.5f),Text=val,BorderStyle=BorderStyle.FixedSingle};
                dlg.Controls.Add(t);y+=64;return t;
            };
            var tn=af("Tên nhà cung cấp *",sup.Name);
            var tp=af("Số điện thoại",sup.Phone);
            var te=af("Email",sup.Email);
            var ta=af("Địa chỉ",sup.Address);
            dlg.Controls.Add(SBtn("💾  LƯU THÔNG TIN",new Point(24,y+8),new Size(188,42),C_Primary,C_White,()=>{
                if(string.IsNullOrWhiteSpace(tn.Text)){MessageBox.Show("Tên NCC không được để trống!");return;}
                if(Database.AdminSaveSupplier(id,tn.Text.Trim(),tp.Text.Trim(),te.Text.Trim(),ta.Text.Trim()))
                    {dlg.Close();ShowTab(2);} else MessageBox.Show("Lỗi khi lưu!");
            }));
            dlg.ShowDialog(_shell);
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════
        Panel MakeCard(Point loc, Size sz)
        {
            var p=new Panel{Location=loc,Size=sz,BackColor=C_White};
            Rc(p,12);
            p.Paint+=(s,e)=>{
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                using var pen=new Pen(C_Border,1f);
                e.Graphics.DrawPath(pen,RPath(new Rectangle(0,0,p.Width-1,p.Height-1),12));
            };
            return p;
        }

        Panel StatCard(string lbl,string val,string icon,Color accent,int x,int w)
        {
            var c=new Panel{Location=new Point(x,0),Size=new Size(w,98),BackColor=C_White};
            Rc(c,12);
            c.Paint+=(s,e)=>{
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                using var pen=new Pen(C_Border,1f);
                e.Graphics.DrawPath(pen,RPath(new Rectangle(0,0,c.Width-1,c.Height-1),12));
                using var b=new SolidBrush(accent);
                e.Graphics.FillRectangle(b,0,22,5,54);
            };
            c.Controls.Add(new Label{Text=icon,Font=new Font("Segoe UI Emoji",18f),Location=new Point(14,24),Size=new Size(44,50),TextAlign=ContentAlignment.MiddleCenter,UseCompatibleTextRendering=true});
            c.Controls.Add(new Label{Text=val,Font=new Font("Segoe UI",20f,FontStyle.Bold),ForeColor=C_TextMain,Location=new Point(62,20),Size=new Size(w-72,38),TextAlign=ContentAlignment.MiddleLeft,UseCompatibleTextRendering=true});
            c.Controls.Add(new Label{Text=lbl.ToUpper(),Font=new Font("Segoe UI Semibold",8f),ForeColor=C_TextMuted,Location=new Point(64,62),Size=new Size(w-72,22),TextAlign=ContentAlignment.MiddleLeft,UseCompatibleTextRendering=true});
            return c;
        }

        void DrawHdr(Panel h,string[] names,int[] widths)
        {
            int x=12;
            for(int i=0;i<names.Length;i++){
                h.Controls.Add(new Label{Text=names[i].ToUpper(),Font=new Font("Segoe UI Bold",7.8f),ForeColor=C_TextMuted,Location=new Point(x,0),Size=new Size(widths[i],h.Height),TextAlign=ContentAlignment.MiddleLeft,UseCompatibleTextRendering=true});
                x+=widths[i];
            }
        }

        void RL(Panel r,string txt,int x,int w,Color clr,bool bold=false)
        {
            r.Controls.Add(new Label{Text=txt,Font=new Font("Segoe UI",9f,bold?FontStyle.Bold:FontStyle.Regular),
                ForeColor=clr,Location=new Point(x+10,0),Size=new Size(w-12,r.Height),TextAlign=ContentAlignment.MiddleLeft,UseCompatibleTextRendering=true});
        }

        Panel IBtn(string icon,Point loc,Color clr,string tip,Action onClick)
        {
            var p=new Panel{Location=loc,Size=new Size(30,30),BackColor=Color.FromArgb(241,245,249),Cursor=Cursors.Hand};
            Rc(p,8);
            var l=new Label{Text=icon,Font=new Font("Segoe UI Emoji",9.5f),ForeColor=clr,Size=new Size(30,30),TextAlign=ContentAlignment.MiddleCenter,Cursor=Cursors.Hand,UseCompatibleTextRendering=true};
            p.Controls.Add(l); l.Click+=(s,e)=>onClick(); p.Click+=(s,e)=>onClick();
            if(!string.IsNullOrEmpty(tip)){var tt=new ToolTip();tt.SetToolTip(l,tip);tt.SetToolTip(p,tip);}
            return p;
        }

        Panel SBtn(string txt,Point loc,Size sz,Color bg,Color fg,Action onClick)
        {
            var p=new Panel{Location=loc,Size=sz,BackColor=bg,Cursor=Cursors.Hand};
            Rc(p,8);
            var l=new Label{Text=txt,Font=new Font("Segoe UI",9.5f,FontStyle.Bold),ForeColor=fg,Size=sz,TextAlign=ContentAlignment.MiddleCenter,Cursor=Cursors.Hand,UseCompatibleTextRendering=true};
            p.Controls.Add(l); l.Click+=(s,e)=>onClick(); p.Click+=(s,e)=>onClick();
            p.MouseEnter+=(s,e)=>p.BackColor=ControlPaint.Dark(bg,0.06f);
            p.MouseLeave+=(s,e)=>p.BackColor=bg;
            return p;
        }

        Label FLbl(string t,int x,int y)=>new Label{Text=t,Font=new Font("Segoe UI Semibold",8.5f),ForeColor=C_TextMuted,Location=new Point(x,y),Size=new Size(280,18),UseCompatibleTextRendering=true};
        Label EmptyLbl(string t,int w)=>new Label{Text=t,Font=new Font("Segoe UI",10f),ForeColor=C_TextMuted,Location=new Point(0,40),Size=new Size(w-20,36),TextAlign=ContentAlignment.MiddleCenter,UseCompatibleTextRendering=true};
        string FmtMoney(long a) => a.ToString("N0") + " VND";
        void ClearPanel(Panel p){var ls=new List<Control>();foreach(Control c in p.Controls)ls.Add(c);p.Controls.Clear();foreach(var c in ls)c.Dispose();}
        static void Rc(Control c,int r){if(c.Width<=0||c.Height<=0)return;c.Region=new Region(RPath(new Rectangle(0,0,c.Width,c.Height),r));}
        static GraphicsPath RPath(Rectangle rc,int r){var p=new GraphicsPath();int d=r*2;
            p.AddArc(rc.X,rc.Y,d,d,180,90);p.AddArc(rc.Right-d,rc.Y,d,d,270,90);
            p.AddArc(rc.Right-d,rc.Bottom-d,d,d,0,90);p.AddArc(rc.X,rc.Bottom-d,d,d,90,90);
            p.CloseFigure();return p;}
    }
}
