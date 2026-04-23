using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // ═══════════════════════════════════════════════════════════════════════
    //  AdminProductPageBuilder – Quản lý Sản phẩm
    //  Thiết kế Clean & Minimalist, bố cục cân đối thoáng đãng
    // ═══════════════════════════════════════════════════════════════════════
    internal class AdminProductPageBuilder
    {
        private readonly MainShellForm _shell;
        private readonly Panel         _host;

        // ── Palette (Clean / Modern Slate & Emerald theme) ──────────────
        private readonly Color C_Bg         = Color.FromArgb(248, 250, 252); // Nền xám xanh cực nhạt
        private readonly Color C_Card       = Color.White;                   // Nền block trắng
        private readonly Color C_Border     = Color.FromArgb(226, 232, 240); // Viền xám nhạt tinh tế
        private readonly Color C_TextMain   = Color.FromArgb(15, 23, 42);    // Chữ đậm slate
        private readonly Color C_TextMuted  = Color.FromArgb(100, 116, 139); // Chữ xám slate
        
        // Brand/AccentColors
        private readonly Color C_Primary    = Color.FromArgb(16, 185, 129);  // Emerald lục nhạt
        private readonly Color C_PrimaryDk  = Color.FromArgb(5, 150, 105);
        private readonly Color C_PrimaryL   = Color.FromArgb(209, 250, 229); 
        
        private readonly Color C_Danger     = Color.FromArgb(239, 68, 68);
        private readonly Color C_DangerL    = Color.FromArgb(254, 226, 226);
        private readonly Color C_Warning    = Color.FromArgb(245, 158, 11);
        private readonly Color C_WarningL   = Color.FromArgb(254, 243, 199);
        private readonly Color C_Info       = Color.FromArgb(59, 130, 246);

        // ── State ─────────────────────────────────────────────────────────
        private int    _selProductId   = -1;
        private string _selProductName = "";

        // ── Layout ────────────────────────────────────────────────────────
        private Panel _masterPanel;
        private Panel _masterList;
        private Panel _detailPanel;

        private const int MASTER_W = 320; // Rộng hơn 1 chút cho đỡ tù bết

        public AdminProductPageBuilder(MainShellForm shell, Panel host)
        {
            _shell = shell;
            _host  = host;
        }

        public void Build()
        {
            _host.BackColor = C_Bg;
            BuildHeader();
            BuildMasterDetailLayout();
        }

        // ═══════════════════════════════════════════════════════════════
        //  HEADER
        // ═══════════════════════════════════════════════════════════════
        private void BuildHeader()
        {
            var hdr = new Panel { Location = new Point(0, 0), Size = new Size(_host.Width, 80), BackColor = C_Card };
            _host.Controls.Add(hdr);

            hdr.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(C_Border, 1f);
                e.Graphics.DrawLine(pen, 0, hdr.Height - 1, hdr.Width, hdr.Height - 1);
            };

            hdr.Controls.Add(new Label { Text = "📦 Quản Lý Sản Phẩm", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(30, 23), Size = new Size(400, 40), BackColor = Color.Transparent });
        }

        // ═══════════════════════════════════════════════════════════════
        //  MASTER-DETAIL LAYOUT
        // ═══════════════════════════════════════════════════════════════
        private void BuildMasterDetailLayout()
        {
            int topY  = 96; // Khoảng cách từ header xuống
            int padding = 30;
            int bodyH = _host.Height - topY - padding;

            // --- MASTER (Left) ---
            _masterPanel = new Panel
            {
                Location  = new Point(padding, topY),
                Size      = new Size(MASTER_W, bodyH),
                BackColor = C_Card
            };
            ApplyCardStyle(_masterPanel);
            _host.Controls.Add(_masterPanel);

            BuildMasterPanel();

            // --- DETAIL (Right) ---
            int detailX = padding + MASTER_W + 24; // Gap 24px
            int detailW = _host.Width - detailX - padding;
            
            _detailPanel = new Panel
            {
                Location    = new Point(detailX, topY),
                Size        = new Size(detailW, bodyH),
                AutoScroll  = true,
                BackColor   = Color.Transparent
            };
            _host.Controls.Add(_detailPanel);

            RenderDetailPanel();
        }

        // ═══════════════════════════════════════════════════════════════
        //  MASTER PANEL
        // ═══════════════════════════════════════════════════════════════
        private void BuildMasterPanel()
        {
            _masterPanel.SuspendLayout();
            _masterPanel.Controls.Clear();

            // 1. Toolbar (Search, Filter, Add)
            var toolbar = new Panel { Location = new Point(0, 0), Size = new Size(MASTER_W, 130), BackColor = Color.Transparent };
            _masterPanel.Controls.Add(toolbar);

            // Container cho Search Box
            var searchBg = new Panel { Location = new Point(16, 16), Size = new Size(MASTER_W - 32, 36), BackColor = C_Bg };
            RoundCorners(searchBg, 8);
            toolbar.Controls.Add(searchBg);
            
            var lblIcon = new Label { Text = "🔍", Font = new Label().Font, ForeColor = C_TextMuted, Location = new Point(10, 8), Size = new Size(20, 20), BackColor = Color.Transparent};
            searchBg.Controls.Add(lblIcon);

            var txtSearch = new TextBox
            {
                Location      = new Point(36, 8),
                Size          = new Size(searchBg.Width - 46, 20),
                Font          = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Tìm tên sản phẩm...",
                BorderStyle   = BorderStyle.None,
                BackColor     = C_Bg,
                ForeColor     = C_TextMain
            };
            searchBg.Controls.Add(txtSearch);

            // Dropdown & Button
            var cmbBrand = new ComboBox
            {
                Location       = new Point(16, 60),
                Size           = new Size(160, 24),
                Font           = new Font("Segoe UI", 9.5f),
                DropDownStyle  = ComboBoxStyle.DropDownList
            };
            cmbBrand.Items.Add("-- Tất cả hãng --");
            foreach (var b in Database.GetBrands()) cmbBrand.Items.Add(b.Name);
            cmbBrand.SelectedIndex = 0;
            toolbar.Controls.Add(cmbBrand);

            var btnAdd = MakeSolidBtn("➕ Thêm SP", new Point(184, 59), new Size(MASTER_W - 200, 30), C_Primary, Color.White, () => ShowProductDialog(-1));
            toolbar.Controls.Add(btnAdd);

            // Đường chỉ ngăn cách
            toolbar.Controls.Add(new Panel { Location = new Point(16, 129), Size = new Size(MASTER_W - 32, 1), BackColor = C_Border });

            // 2. List 
            _masterList = new Panel
            {
                Location   = new Point(0, 130),
                Size       = new Size(MASTER_W, _masterPanel.Height - 130),
                AutoScroll = true,
                BackColor  = Color.Transparent
            };
            _masterPanel.Controls.Add(_masterList);

            var allProds = Database.AdminGetAllProducts();
            PopulateMasterList(allProds);

            Action filter = () =>
            {
                string q     = txtSearch.Text.Trim().ToLower();
                string brand = cmbBrand.SelectedIndex > 0 ? (string)cmbBrand.SelectedItem : "";
                var filtered = allProds.FindAll(p =>
                    (string.IsNullOrEmpty(q) || p.Name.ToLower().Contains(q)) &&
                    (string.IsNullOrEmpty(brand) || p.Brand == brand));
                PopulateMasterList(filtered);
            };
            txtSearch.TextChanged         += (s, e) => filter();
            cmbBrand.SelectedIndexChanged += (s, e) => filter();
            _masterPanel.ResumeLayout();
        }

        private void PopulateMasterList(List<(int ID, string Name, string Brand, long MinPrice, int TotalStock, string Status, int VariantCount, string Thumbnail)> prods)
        {
            _masterList.SuspendLayout();
            var old = new List<Control>(); foreach (Control c in _masterList.Controls) old.Add(c);
            _masterList.Controls.Clear(); foreach (Control c in old) c.Dispose();

            if (prods.Count == 0)
            {
                _masterList.Controls.Add(new Label { Text = "Không tìm thấy sản phẩm", Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted, Location = new Point(0, 30), Size = new Size(MASTER_W, 30), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
                _masterList.ResumeLayout();
                return;
            }

            int y = 8;
            foreach (var p in prods)
            {
                bool selected = p.ID == _selProductId;
                var item = new Panel
                {
                    Location  = new Point(16, y),
                    Size      = new Size(MASTER_W - 34, 66),
                    BackColor = selected ? C_Bg : Color.Transparent, // background highlight nhạt
                    Cursor    = Cursors.Hand,
                    Tag       = p.ID
                };
                if (selected) RoundCorners(item, 8);
                _masterList.Controls.Add(item);

                // Avatar
                var picbg = new Panel { Location = new Point(10, 10), Size = new Size(46, 46), BackColor = C_Card };
                RoundCorners(picbg, 8);
                if(!selected) ApplyBorder(picbg, 1);
                item.Controls.Add(picbg);

                var pic = new PictureBox { Location = new Point(3, 3), Size = new Size(40, 40), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
                picbg.Controls.Add(pic);
                LoadThumbnail(pic, p.Thumbnail);

                // Info
                item.Controls.Add(new Label
                {
                    Text      = p.Name,
                    Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ForeColor = selected ? C_PrimaryDk : C_TextMain,
                    Location  = new Point(66, 12),
                    Size      = new Size(MASTER_W - 110, 20),
                    BackColor = Color.Transparent
                });

                Color stockClr = p.TotalStock <= 0 ? C_Danger : p.TotalStock < 5 ? C_Warning : C_TextMuted;
                item.Controls.Add(new Label
                {
                    Text      = $"{p.Brand} • {p.VariantCount} phiên bản • Kho: {p.TotalStock}",
                    Font      = new Font("Segoe UI", 8.5f),
                    ForeColor = stockClr,
                    Location  = new Point(66, 34),
                    Size      = new Size(MASTER_W - 110, 20),
                    BackColor = Color.Transparent
                });

                // Dòng kẻ dứoi nếu ko select
                if (!selected)
                {
                    item.Controls.Add(new Panel { Location = new Point(66, 65), Size = new Size(MASTER_W - 110, 1), BackColor = C_Bg });
                }

                int captId    = p.ID;
                string captNm = p.Name;

                Action select = () =>
                {
                    _selProductId   = captId;
                    _selProductName = captNm;
                    PopulateMasterList(prods); // re-render list de cap nhat highlight
                    RenderDetailPanel();
                };
                item.Click += (s, e) => select();
                foreach (Control c in item.Controls) 
                {
                    c.Click += (s, e) => select();
                    c.Cursor = Cursors.Hand;
                }

                item.MouseEnter += (s, e) => { if (!selected) item.BackColor = C_Bg; _masterList.Focus(); };
                item.MouseLeave += (s, e) => { if (!selected) item.BackColor = Color.Transparent; };

                y += 66 + 4;
            }

            // Spacer bottom để cuộn mượt hơn
            _masterList.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(1, 20), BackColor = Color.Transparent });
            _masterList.ResumeLayout();
        }

        // ═══════════════════════════════════════════════════════════════
        //  DETAIL PANEL
        // ═══════════════════════════════════════════════════════════════
        private void RenderDetailPanel()
        {
            var old = new List<Control>(); foreach (Control c in _detailPanel.Controls) old.Add(c);
            _detailPanel.Controls.Clear(); foreach (Control c in old) c.Dispose();

            if (_selProductId < 0)
            {
                var pnlEmpty = new Panel { Location = new Point(0, 0), Size = new Size(_detailPanel.Width, _detailPanel.Height), BackColor = Color.Transparent };
                _detailPanel.Controls.Add(pnlEmpty);
                var lbl = new Label { Text = "Chọn sản phẩm ở thanh bên để quản lý chi tiết", Font = new Font("Segoe UI", 12f), ForeColor = C_TextMuted, Location = new Point(0, _detailPanel.Height/2 - 20), Size = new Size(pnlEmpty.Width, 30), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
                pnlEmpty.Controls.Add(lbl);
                return;
            }

            int dW = _detailPanel.Width - 10; // offset cho scrollbar
            int y  = 0;

            // 1. HEADER CHÍNH CỦA DETAIL (Avatar, Name, Status, Hành động)
            var pnlHead = new Panel { Location = new Point(0, y), Size = new Size(dW, 130), BackColor = C_Card };
            ApplyCardStyle(pnlHead);
            _detailPanel.Controls.Add(pnlHead);

            var detail = Database.AdminGetProductDetail(_selProductId);
            
            // Avatar
            var picBigBg = new Panel { Location = new Point(24, 24), Size = new Size(82, 82), BackColor = C_Bg };
            RoundCorners(picBigBg, 12);
            pnlHead.Controls.Add(picBigBg);
            var picBig = new PictureBox { Location = new Point(6, 6), Size = new Size(70, 70), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
            picBigBg.Controls.Add(picBig);
            LoadThumbnail(picBig, detail.Thumbnail);

            // Title
            var lblName = new Label { Text = detail.Name, Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(124, 22), Size = new Size(dW - 150, 45), BackColor = Color.Transparent };
            pnlHead.Controls.Add(lblName);

            // Harmonized Buttons: Status, Edit, Toggle
            int btnY = 78;
            int btnW = 150;
            int btnH = 34;
            int gap  = 12;

            // Status Badge
            bool isActive = detail.Status == "Đang bán";
            Color bgStt = isActive ? C_PrimaryL : C_DangerL;
            Color fgStt = isActive ? C_PrimaryDk : C_Danger;
            var badge = new Panel { Location = new Point(124, btnY), Size = new Size(btnW, btnH), BackColor = bgStt };
            RoundCorners(badge, 8);
            badge.Controls.Add(new Label { Text = isActive ? "• Đang bán" : "• Ngừng kinh doanh", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = fgStt, Location = new Point(0,0), Size = badge.Size, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent });
            pnlHead.Controls.Add(badge);

            var btnEdit   = MakeOutlineBtn("✏ Sửa Thông Tin", new Point(124 + btnW + gap, btnY), new Size(btnW, btnH), C_TextMain, () => ShowProductDialog(_selProductId));
            var btnToggle = MakeSolidBtn(isActive ? "🚫 Ngừng Bán" : "✅ Mở Bán", new Point(124 + (btnW + gap) * 2, btnY), new Size(btnW, btnH), 
                                         isActive ? C_Danger : C_Primary, Color.White, () => {
                                             string ns = isActive ? "Ngừng kinh doanh" : "Đang bán";
                                             if (Database.AdminUpdateProductStatus(_selProductId, ns)) RefreshAll();
                                         });
            pnlHead.Controls.AddRange(new Control[] { btnEdit, btnToggle });
            y += 130 + 24;

            // 2. BIẾN THỂ
            y = BuildSection(_detailPanel, y, dW, "🎨 Biến Thể", (panel, pW, startY) =>
            {
                // Nút thêm biến thể - Di chuyển lên ngang hàng tiêu đề
                var btnAddVar = MakeSolidBtn("➕ Thêm biến thể", new Point(pW - 180, 20), new Size(155, 34), C_Primary, Color.White, 
                                             () => ShowVariantDialog(_selProductId, _selProductName, -1, "", "", "", 0));
                panel.Controls.Add(btnAddVar);
                btnAddVar.BringToFront();

                int cY = startY;
                cY += 48;

                // Grid table
                var variants = Database.AdminGetVariantsByProduct(_selProductId);
                if (variants.Count == 0)
                {
                    panel.Controls.Add(new Label { Text = "Chưa có biến thể nào.", Font = new Font("Segoe UI", 10f), ForeColor = C_TextMuted, Location = new Point(24, cY), Size = new Size(300, 30), BackColor = Color.Transparent });
                    cY += 40;
                }
                else
                {
                    // Header Bảng
                    var pnlHdr = new Panel { Location = new Point(24, cY), Size = new Size(pW - 48, 36), BackColor = C_Bg };
                    RoundCorners(pnlHdr, 6);
                    panel.Controls.Add(pnlHdr);

                    int availW = pW - 48;
                    int[] colW = { (int)(availW * 0.12), (int)(availW * 0.18), (int)(availW * 0.16), (int)(availW * 0.26), (int)(availW * 0.12), (int)(availW * 0.16) };
                    string[] colNm = { "RAM", "Dung Lượng", "Màu Sắc", "Giá Bán", "Kho", "Thao tác" };
                    int hX = 16;
                    for (int i=0; i<colNm.Length; i++) {
                        pnlHdr.Controls.Add(new Label { Text = colNm[i], Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(hX, 0), Size = new Size(colW[i], 36), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent});
                        hX += colW[i];
                    }
                    cY += 44;

                    // Rows
                    foreach(var v in variants)
                    {
                        var row = new Panel { Location = new Point(24, cY), Size = new Size(pW - 48, 48), BackColor = C_Card };
                        panel.Controls.Add(row);
                        row.Paint += (s, e) => { e.Graphics.DrawLine(new Pen(C_Bg, 2f), 0, 47, row.Width, 47); };

                        int rX = 16;
                        row.Controls.Add(new Label { Text = v.RAM, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(rX, 0), Size = new Size(colW[0], 48), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent}); rX += colW[0];
                        row.Controls.Add(new Label { Text = v.Capacity, Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted, Location = new Point(rX, 0), Size = new Size(colW[1], 48), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent}); rX += colW[1];
                        row.Controls.Add(new Label { Text = v.ColorName, Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted, Location = new Point(rX, 0), Size = new Size(colW[2], 48), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent}); rX += colW[2];
                        row.Controls.Add(new Label { Text = $"{v.Price:N0} VND", Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = C_PrimaryDk, Location = new Point(rX, 0), Size = new Size(colW[3], 48), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent}); rX += colW[3];
                        
                        Color stClr = v.Stock <= 0 ? C_Danger : (v.Stock < 5 ? C_Warning : C_TextMain);
                        row.Controls.Add(new Label { Text = v.Stock.ToString(), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = stClr, Location = new Point(rX, 0), Size = new Size(colW[4], 48), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent}); rX += colW[4];

                        // Buttons for row
                        int captVid = v.VariantID; string captCap = v.Capacity, captRam = v.RAM, captClr = v.ColorName; long captPr = v.Price;
                        int btnY = 8;
                        var bEdit = MakeIconBtn("✏", new Point(rX + 4, btnY), C_Bg, C_TextMain, "Sửa", () => ShowVariantDialog(_selProductId, _selProductName, captVid, captCap, captRam, captClr, captPr));
                        var bSee  = MakeIconBtn("👁", new Point(rX + 42, btnY), C_Bg, C_Info, "Xem IMEI", () => {
                            var imeis = Database.GetIMEIsByVariant(captVid);
                            var d = new Form { Text = $"IMEI: {captCap} {captClr}", Size = new Size(350, 420), StartPosition = FormStartPosition.CenterParent, BackColor = C_Card, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
                            d.Controls.Add(new Label { Text = $"Danh Sách IMEI", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(20, 20), Size = new Size(300, 30) });
                            d.Controls.Add(new Label { Text = $"Tổng cộng: {imeis.Count} mã", Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted, Location = new Point(22, 50), Size = new Size(300, 20) });
                            
                            var pRt = new Panel { Location = new Point(20, 80), Size = new Size(290, 230), BackColor = C_Bg };
                            RoundCorners(pRt, 6); ApplyBorder(pRt, 6); d.Controls.Add(pRt);
                            
                            var rt = new RichTextBox { Location = new Point(10, 10), Size = new Size(270, 210), Font = new Font("Consolas", 9.5f), BackColor = C_Bg, ForeColor = C_TextMain, BorderStyle = BorderStyle.None, ReadOnly = true };
                            if (imeis.Count == 0) rt.Text = "(Trống)"; else rt.Text = string.Join("\n", imeis);
                            pRt.Controls.Add(rt);

                            var btnOk = MakeSolidBtn("Đóng", new Point(125, 330), new Size(80, 34), C_Bg, C_TextMain, () => d.Close());
                            ApplyBorder(btnOk, 6); d.Controls.Add(btnOk);
                            d.ShowDialog(_shell);
                        }); rX += 36;

                        row.Controls.AddRange(new Control[] { bEdit, bSee });
                        cY += 48;
                    }
                    cY += 12; // gap bottom
                }
                return cY;
            });
            y += 24;

            // 3. THÔNG SỐ KỸ THUẬT
            y = BuildSection(_detailPanel, y, dW, "📋 Thông Số Kỹ Thuật", (panel, pW, startY) =>
            {
                var specs = Database.AdminGetProductSpecs(_selProductId);
                int cY = startY;

                (string Lbl, string Icon, string Val)[] fields = {
                    ("Màn hình", "📱", specs.Screen),     ("Chip xử lý", "⚡", specs.Chip),
                    ("Camera sau", "📸", specs.RearCam),   ("Camera trước", "🤳", specs.FrontCam),
                    ("Pin", "🔋", specs.Battery),         ("Hệ điều hành", "💻", specs.OS),
                };

                int fW = (pW - 72) / 2; // Rộng mỗi field (trừ lề 2 bên 24x2 và gap giữa 24)
                var txts = new TextBox[fields.Length];

                for (int i = 0; i < fields.Length; i++)
                {
                    int col = i % 2; 
                    int row = i / 2;
                    int fX  = 24 + col * (fW + 24);
                    int fY  = cY + row * 70;

                    // Label
                    panel.Controls.Add(new Label { Text = $"{fields[i].Icon} {fields[i].Lbl}", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(fX, fY), Size = new Size(fW, 24), BackColor = Color.Transparent });
                    
                    // TextBox Wrap
                    var tw = new Panel { Location = new Point(fX, fY + 24), Size = new Size(fW, 36), BackColor = C_Bg };
                    RoundCorners(tw, 6);
                    ApplyBorder(tw, 1);
                    panel.Controls.Add(tw);

                    txts[i] = new TextBox { Location = new Point(10, 8), Size = new Size(fW - 20, 20), Font = new Font("Segoe UI", 9.5f), Text = fields[i].Val, BorderStyle = BorderStyle.None, BackColor = C_Bg, ForeColor = C_TextMain };
                    tw.Controls.Add(txts[i]);
                }

                int totalRows = (int)Math.Ceiling(fields.Length / 2.0);
                cY += totalRows * 70 + 20;

                // Strip ngang
                panel.Controls.Add(new Panel { Location = new Point(24, cY), Size = new Size(pW - 48, 1), BackColor = C_Bg });
                cY += 20;

                // Nút Save
                var lblRes = new Label { Text = "", Font = new Font("Segoe UI", 9.5f), Location = new Point(200, cY+10), Size = new Size(300, 20), BackColor = Color.Transparent };
                panel.Controls.Add(lblRes);

                var btnSave = MakeSolidBtn("💾 Lưu Thông Số", new Point(24, cY), new Size(160, 40), C_TextMain, Color.White, () => {
                    bool ok = Database.AdminSaveSpecs(_selProductId, txts[0].Text.Trim(), txts[1].Text.Trim(), txts[2].Text.Trim(), txts[3].Text.Trim(), txts[4].Text.Trim(), txts[5].Text.Trim());
                    lblRes.ForeColor = ok ? C_PrimaryDk : C_Danger;
                    lblRes.Text      = ok ? "✅ Đã lưu thành công!" : "❌ Đã có lỗi xảy ra.";
                });
                panel.Controls.Add(btnSave);

                return cY + 40 + 24;
            });

            _detailPanel.MouseEnter += (s, e) => _detailPanel.Focus();
            _detailPanel.Controls.Add(new Panel { Location = new Point(0, y), Size = new Size(dW, 60), BackColor = Color.Transparent });
        }

        // ═══════════════════════════════════════════════════════════════
        //  UI COMPONENTS & HELPERS
        // ═══════════════════════════════════════════════════════════════

        // Vẽ 1 section box (Card) có title
        private int BuildSection(Panel host, int y, int w, string title, Func<Panel, int, int, int> buildContent)
        {
            var card = new Panel { Location = new Point(0, y), Size = new Size(w, 200), BackColor = C_Card };
            ApplyCardStyle(card);
            host.Controls.Add(card);

            // Title
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(24, 22), Size = new Size(w - 48, 30), BackColor = Color.Transparent });
            
            // Content
            int contentEndX = buildContent(card, w, 70);

            // Resize
            card.Size = new Size(w, contentEndX);
            ApplyCardStyle(card); // Re-apply path
            return y + card.Height;
        }

        private Panel MakeSolidBtn(string text, Point loc, Size sz, Color bg, Color fg, Action onClick)
        {
            var p = new Panel { Location = loc, Size = sz, BackColor = bg, Cursor = Cursors.Hand };
            RoundCorners(p, 6);
            var l = new Label { Text = text, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = fg, Location=new Point(0,0), Size = sz, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            p.Controls.Add(l);

            if(onClick != null) {
                p.Click += (s,e) => onClick(); l.Click += (s,e) => onClick();
            }

            Color hover = ControlPaint.Light(bg, 0.1f);
            p.MouseEnter += (s,e) => p.BackColor = hover; p.MouseLeave += (s,e) => p.BackColor = bg;
            l.MouseEnter += (s,e) => p.BackColor = hover; l.MouseLeave += (s,e) => p.BackColor = bg;
            return p;
        }

        private Panel MakeOutlineBtn(string text, Point loc, Size sz, Color fg, Action onClick)
        {
            var p = new Panel { Location = loc, Size = sz, BackColor = C_Card, Cursor = Cursors.Hand };
            RoundCorners(p, 6);
            p.Paint += (s, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.DrawPath(new Pen(C_Border, 1.5f), GetRoundPath(new Rectangle(0,0,sz.Width-1,sz.Height-1), 6)); };
            var l = new Label { Text = text, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = fg, Location=new Point(0,0), Size = sz, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            p.Controls.Add(l);

            p.Click += (s,e) => onClick(); l.Click += (s,e) => onClick();
            p.MouseEnter += (s,e) => p.BackColor = C_Bg; p.MouseLeave += (s,e) => p.BackColor = C_Card;
            l.MouseEnter += (s,e) => p.BackColor = C_Bg; l.MouseLeave += (s,e) => p.BackColor = C_Card;
            return p;
        }

        private Panel MakeIconBtn(string icon, Point loc, Color bg, Color fg, string tooltip, Action onClick)
        {
            int sz = 32;
            var p = new Panel { Location = loc, Size = new Size(sz, sz), BackColor = bg, Cursor = Cursors.Hand };
            RoundCorners(p, 6);
            var l = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 10f), ForeColor = fg, Size = new Size(sz, sz), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            p.Controls.Add(l);

            p.Click += (s,e) => onClick(); l.Click += (s,e) => onClick();
            Color hover = ControlPaint.Dark(bg, 0.05f);
            p.MouseEnter += (s,e) => p.BackColor = hover; p.MouseLeave += (s,e) => p.BackColor = bg;
            l.MouseEnter += (s,e) => p.BackColor = hover; l.MouseLeave += (s,e) => p.BackColor = bg;

            if (!string.IsNullOrEmpty(tooltip)) { var tip = new ToolTip(); tip.SetToolTip(p, tooltip); tip.SetToolTip(l, tooltip); }
            return p;
        }

        // Apply Card Styling (Bo góc mềm mại + Viền)
        private void ApplyCardStyle(Panel p)
        {
            RoundCorners(p, 12);
            p.Paint -= PaintCardBorder;
            p.Paint += PaintCardBorder;
        }
        private void PaintCardBorder(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(C_Border, 1.5f);
            e.Graphics.DrawPath(pen, GetRoundPath(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 12));
        }

        private void ApplyBorder(Control c, int r)
        {
            c.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(new Pen(C_Border, 1f), GetRoundPath(new Rectangle(0,0,c.Width-1,c.Height-1), r));
            };
        }

        private static void RoundCorners(Control c, int r) {
            if (c.Width <= 0 || c.Height <= 0) return;
            c.Region = new Region(GetRoundPath(new Rectangle(0, 0, c.Width, c.Height), r));
        }
        private static GraphicsPath GetRoundPath(Rectangle b, int r) {
            var p = new GraphicsPath(); int d = r * 2;
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }

        private void RefreshAll()
        {
            BuildMasterPanel();
            RenderDetailPanel();
        }

        // ═══════════════════════════════════════════════════════════════
        //  RE-USE DIALOGS (Giữ logic cũ, thêm xíu style)
        // ═══════════════════════════════════════════════════════════════
        private void ShowProductDialog(int productId)
        {
            bool isEdit = productId > 0;
            var detail  = isEdit ? Database.AdminGetProductDetail(productId) : (Name: "", Brand: "", Thumbnail: "", Status: "");
            var dlg = new Form
            {
                Text            = isEdit ? "Cập nhật Sản Phẩm" : " Thêm Nhanh Sản Phẩm",
                Size            = new Size(460, 440),
                StartPosition   = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox     = false, MinimizeBox = false,
                BackColor       = C_Card,
                Font            = new Font("Segoe UI", 9.5f)
            };
            int y = 20;
            dlg.Controls.Add(new Label { Text = isEdit ? "Sửa thông tin cơ bản" : "Tạo sản phẩm mới", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(20, y), Size = new Size(400, 30) });
            y += 44;
            Func<string, string, TextBox> addF = (lbl, val) => {
                dlg.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(400, 18) });
                var p = new Panel { Location = new Point(20, y+20), Size=new Size(400,32), BackColor=C_Bg }; RoundCorners(p,6); ApplyBorder(p,6); dlg.Controls.Add(p);
                var t = new TextBox { Location = new Point(10, 6), Size = new Size(380, 20), Font = new Font("Segoe UI", 9.5f), Text = val, BorderStyle = BorderStyle.None, BackColor = C_Bg };
                p.Controls.Add(t); y += 64; return t;
            };
            var txtName  = addF("Tên sản phẩm * (VD: iPhone 15)", detail.Name);

            // Chuyển Hãng sang ComboBox
            dlg.Controls.Add(new Label { Text = "Hãng * (VD: Apple)", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(400, 18) });
            var pB = new Panel { Location = new Point(20, y+20), Size=new Size(400,32), BackColor=C_Bg }; RoundCorners(pB,6); ApplyBorder(pB,6); dlg.Controls.Add(pB);
            var cbBrand = new ComboBox { Location = new Point(8, 4), Size = new Size(384, 24), Font = new Font("Segoe UI", 9.5f), Text = detail.Brand, FlatStyle = FlatStyle.Flat, BackColor = C_Bg };
            foreach(var b in Database.GetBrands()) cbBrand.Items.Add(b.Name);
            pB.Controls.Add(cbBrand); y += 64; 
            var txtBrand = cbBrand; // Alias để reuse logic save bên dưới

            dlg.Controls.Add(new Label { Text = "Đường dẫn ảnh *", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(400, 18) });
            var pThumb = new Panel { Location = new Point(20, y+20), Size=new Size(350,32), BackColor=C_Bg }; RoundCorners(pThumb,6); ApplyBorder(pThumb,6); dlg.Controls.Add(pThumb);
            var txtThumb = new TextBox { Location = new Point(10, 6), Size = new Size(330, 20), Font = new Font("Segoe UI", 9.5f), Text = detail.Thumbnail, BorderStyle = BorderStyle.None, BackColor = C_Bg };
            pThumb.Controls.Add(txtThumb);
            var btnBrowse = MakeSolidBtn("📁", new Point(380, y+20), new Size(40, 32), C_Card, C_TextMain, () => {
                using var ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.webp;*.bmp" };
                if (ofd.ShowDialog() == DialogResult.OK) txtThumb.Text = ofd.FileName;
            });
            ApplyBorder(btnBrowse, 6); dlg.Controls.Add(btnBrowse);
            y += 64 + 10;
            Action onSave = () => {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtBrand.Text)) { MessageBox.Show("Vui lòng nhập đủ Tên và Hãng!"); return; }
                if (Database.AdminSaveProduct(productId, txtName.Text.Trim(), txtBrand.Text.Trim(), txtThumb.Text.Trim(), "", "", "", "", "", "")) {
                    dlg.Close(); if (productId < 0) { _selProductId = -1; } RefreshAll();
                } else MessageBox.Show("Lỗi lưu DB!");
            };

            var btnSave   = MakeSolidBtn("Lưu Lại", new Point(20, y), new Size(120, 38), C_TextMain, Color.White, onSave);
            var btnCancel = MakeOutlineBtn("Hủy", new Point(150, y), new Size(80, 38), C_TextMuted, () => dlg.Close());
            dlg.Controls.AddRange(new Control[]{btnSave, btnCancel});
            
            dlg.ShowDialog(_shell);
        }

        private void ShowVariantDialog(int productId, string productName, int variantId, string capacity, string ram, string colorName, long price)
        {
            bool isEdit = variantId > 0;
            var dlg = new Form
            {
                Text            = isEdit ? "Cập nhật Phiên bản" : "Thêm Phiên bản mới",
                Size            = new Size(460, 420),
                StartPosition   = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox     = false, MinimizeBox = false,
                BackColor       = C_Card,
                Font            = new Font("Segoe UI", 9.5f)
            };
            int y = 20;
            dlg.Controls.Add(new Label { Text = isEdit ? "Sửa biến thể" : "Thêm biến thể", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(20, y), Size = new Size(400, 30) });
            y += 44;

            Func<string, string, string[], ComboBox> addC = (lbl, val, list) => {
                dlg.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(400, 18) });
                var p = new Panel { Location = new Point(20, y+20), Size=new Size(400,32), BackColor=C_Bg }; RoundCorners(p,6); ApplyBorder(p,6); dlg.Controls.Add(p);
                var c = new ComboBox { Location = new Point(8, 4), Size = new Size(384, 24), Font = new Font("Segoe UI", 9.5f), Text = val, FlatStyle = FlatStyle.Flat, BackColor = C_Bg };
                if (list != null) foreach(var i in list) c.Items.Add(i);
                p.Controls.Add(c); y += 64; return c;
            };

            Func<string, string, TextBox> addF = (lbl, val) => {
                dlg.Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = C_TextMuted, Location = new Point(20, y), Size = new Size(400, 18) });
                var p = new Panel { Location = new Point(20, y+20), Size=new Size(400,32), BackColor=C_Bg }; RoundCorners(p,6); ApplyBorder(p,6); dlg.Controls.Add(p);
                var t = new TextBox { Location = new Point(10, 6), Size = new Size(380, 20), Font = new Font("Segoe UI", 9.5f), Text = val, BorderStyle = BorderStyle.None, BackColor = C_Bg };
                p.Controls.Add(t); y += 64; return t;
            };

            var cbRam   = addC("RAM (Gợi ý: 8GB, 12GB...)", ram, new[] { "4GB", "6GB", "8GB", "12GB", "16GB" });
            var cbCap   = addC("Dung lượng (Gợi ý: 128GB, 256GB...)", capacity, new[] { "64GB", "128GB", "256GB", "512GB", "1TB" });
            var cbColor = addC("Màu sắc (Gợi ý: Đen, Trắng...)", colorName, new[] { "Đen", "Trắng", "Bạc", "Xám", "Vàng", "Xanh", "Đỏ", "Tím", "Xanh Lá" });
            var txtPrice = addF("Giá bán (VND) *", price > 0 ? price.ToString() : "");

            y += 10;
            Action onSave = () => {
                if (string.IsNullOrWhiteSpace(cbCap.Text) || !long.TryParse(txtPrice.Text, out long pr) || pr <= 0) { MessageBox.Show("Nhập đủ Dung lượng và Giá hợp lệ!"); return; }
                if (Database.AdminSaveVariant(variantId, productId, cbCap.Text.Trim(), cbRam.Text.Trim(), cbColor.Text.Trim(), pr)) {
                    dlg.Close(); RefreshAll();
                } else MessageBox.Show("Lỗi lưu DB!");
            };

            var btnSave   = MakeSolidBtn("Lưu Lại", new Point(20, y), new Size(120, 38), C_TextMain, Color.White, onSave);
            var btnCancel = MakeOutlineBtn("Hủy", new Point(150, y), new Size(80, 38), C_TextMuted, () => dlg.Close());
            dlg.Controls.AddRange(new Control[]{btnSave, btnCancel});
            
            dlg.ShowDialog(_shell);
        }

        private void ShowImeiDialog(int variantId, string title)
        {
            var dlg = new Form
            {
                Text            = $"Nhập IMEI",
                Size            = new Size(480, 520),
                StartPosition   = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox     = false, MinimizeBox = false,
                BackColor       = C_Card,
                Font            = new Font("Segoe UI", 9.5f)
            };
            dlg.Controls.Add(new Label { Text = "Nhập danh sách mã IMEI", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = C_TextMain, Location = new Point(20, 20), Size = new Size(400, 30) });
            dlg.Controls.Add(new Label { Text = "(Mỗi dòng 1 mã hoặc dán từ Excel)", Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted, Location = new Point(22, 50), Size = new Size(400, 20) });
            
            var txtIMEI = new RichTextBox
            {
                Location    = new Point(20, 80), Size = new Size(420, 300),
                Font        = new Font("Consolas", 10f), BorderStyle = BorderStyle.None,
                BackColor   = C_Bg, ForeColor = C_TextMain,
                ScrollBars  = RichTextBoxScrollBars.Vertical
            };
            
            var pRich = new Panel { Location = new Point(20, 80), Size = new Size(420, 300), BackColor = C_Bg };
            RoundCorners(pRich, 6); ApplyBorder(pRich, 6);
            dlg.Controls.Add(pRich);
            txtIMEI.Location = new Point(10,10); txtIMEI.Size = new Size(400, 280);
            pRich.Controls.Add(txtIMEI);

            var lblRes = new Label { Text = "", Font = new Font("Segoe UI", 9.5f), ForeColor = C_PrimaryDk, Location = new Point(20, 390), Size = new Size(420, 24) };
            dlg.Controls.Add(lblRes);

            var btnImport = MakeSolidBtn("📥 Nhập Kho", new Point(20, 420), new Size(140, 38), C_Primary, Color.White, null);
            var btnClose  = MakeOutlineBtn("Đóng", new Point(170, 420), new Size(80, 38), C_TextMuted, () => { dlg.Close(); RefreshAll(); });
            dlg.Controls.AddRange(new Control[]{btnImport, btnClose});

            btnImport.Click += (s, e) => {
                var lines = txtIMEI.Text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                var clean = new List<string>();
                foreach (var l in lines) { string code = l.Trim(); if (!string.IsNullOrEmpty(code)) clean.Add(code); }
                if (clean.Count == 0) { lblRes.ForeColor = C_Danger; lblRes.Text = "⚠ Vui lòng nhập dữ liệu"; return; }
                var (im, dup) = Database.AdminImportIMEIs(variantId, clean);
                if (im > 0) {
                    lblRes.ForeColor = C_PrimaryDk; lblRes.Text = $"✅ Nhập {im} chiếc." + (dup > 0 ? $" (Bỏ qua {dup} mã trùng)" : "");
                    txtIMEI.Clear();
                } else {
                    lblRes.ForeColor = C_Danger; lblRes.Text = $"⚠ Thất bại hoặc trùng mã ({dup})";
                }
            };
            dlg.ShowDialog(_shell);
        }

        private void LoadThumbnail(PictureBox pic, string thumbPath)
        {
            if (string.IsNullOrWhiteSpace(thumbPath)) return;
            System.Threading.Tasks.Task.Run(() => {
                try {
                    string basePath = Application.StartupPath;
                    if (!Directory.Exists(Path.Combine(basePath, "Images"))) basePath = Path.Combine(Application.StartupPath, @"..\..\..\\");
                    string full = Path.Combine(basePath, thumbPath);
                    if (File.Exists(full)) pic.Load(full);
                } catch { }
            });
        }
    }
}
