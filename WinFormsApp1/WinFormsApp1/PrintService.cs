using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public static class PrintService
    {
        public static void PrintInvoice(string maHD, string date, string customer, string phone, string emp, string total, string payment, List<(string ProductName, string Thumbnail, string IMEI, long UnitPrice, int Qty)> details)
        {
            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169); // A4 size in hundredths of an inch

            pd.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                Font fTitle = new Font("Segoe UI", 20, FontStyle.Bold);
                Font fSection = new Font("Segoe UI", 12, FontStyle.Bold);
                Font fNormal = new Font("Segoe UI", 10);
                Font fTableHead = new Font("Segoe UI", 10, FontStyle.Bold);
                
                int y = 40;
                int xCenter = ev.PageBounds.Width / 2;

                // Title
                string storeName = "CỬA HÀNG ĐIỆN THOẠI CAO CẤP";
                g.DrawString(storeName, fTitle, Brushes.DarkGreen, xCenter - g.MeasureString(storeName, fTitle).Width / 2, y);
                y += 45;
                
                string subTitle = "HÓA ĐƠN BÁN HÀNG";
                g.DrawString(subTitle, fSection, Brushes.Black, xCenter - g.MeasureString(subTitle, fSection).Width / 2, y);
                y += 40;

                // Info Header
                g.DrawString($"Mã hóa đơn: {maHD}", fNormal, Brushes.Black, 50, y);
                g.DrawString($"Ngày lập: {date}", fNormal, Brushes.Black, 50, y + 25);
                g.DrawString($"Nhân viên: {emp}", fNormal, Brushes.Black, 50, y + 50);

                g.DrawString($"Khách hàng: {customer}", fNormal, Brushes.Black, 450, y);
                g.DrawString($"SĐT: {phone}", fNormal, Brushes.Black, 450, y + 25);
                g.DrawString($"Thanh toán: {payment}", fNormal, Brushes.Black, 450, y + 50);
                
                y += 90;
                g.DrawLine(Pens.Black, 50, y, ev.PageBounds.Width - 50, y);
                y += 10;

                // Table Header
                g.DrawString("STT", fTableHead, Brushes.Black, 50, y);
                g.DrawString("Sản phẩm", fTableHead, Brushes.Black, 90, y);
                g.DrawString("IMEI", fTableHead, Brushes.Black, 350, y);
                g.DrawString("Đơn giá", fTableHead, Brushes.Black, 520, y);
                g.DrawString("SL", fTableHead, Brushes.Black, 630, y);
                g.DrawString("Thành tiền", fTableHead, Brushes.Black, 680, y);
                
                y += 30;
                g.DrawLine(Pens.Gray, 50, y, ev.PageBounds.Width - 50, y);
                y += 10;

                // Table Rows
                int stt = 1;
                foreach (var item in details)
                {
                    g.DrawString(stt.ToString(), fNormal, Brushes.Black, 55, y);
                    g.DrawString(item.ProductName, fNormal, Brushes.Black, 90, y);
                    g.DrawString(item.IMEI, fNormal, Brushes.Black, 350, y);
                    g.DrawString(item.UnitPrice.ToString("N0") + "đ", fNormal, Brushes.Black, 520, y);
                    g.DrawString(item.Qty.ToString(), fNormal, Brushes.Black, 635, y);
                    g.DrawString((item.UnitPrice * item.Qty).ToString("N0") + "đ", fTableHead, Brushes.Black, 680, y);
                    
                    y += 30;
                    stt++;
                }

                y += 20;
                g.DrawLine(Pens.Black, 50, y, ev.PageBounds.Width - 50, y);
                y += 15;

                // Total
                string totalStr = $"TỔNG CỘNG: {total}";
                g.DrawString(totalStr, new Font("Segoe UI", 14, FontStyle.Bold), Brushes.DarkRed, ev.PageBounds.Width - 50 - g.MeasureString(totalStr, new Font("Segoe UI", 14, FontStyle.Bold)).Width, y);

                y += 60;
                string thankYou = "Cảm ơn quý khách đã tin dùng sản phẩm của chúng tôi!";
                g.DrawString(thankYou, new Font("Segoe UI", 10, FontStyle.Italic), Brushes.DimGray, xCenter - g.MeasureString(thankYou, new Font("Segoe UI", 10, FontStyle.Italic)).Width / 2, y);
            };

            PrintDialog dlg = new PrintDialog();
            dlg.Document = pd;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
            }
        }
    }
}
