using KYKcamasirhane.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KYKcamasirhane
{
    public enum MakineKartDurumu
    {
        Bos,
        Dolu,
        AraBekleme,
        Arizali
    }

    public class MakineKartiControl : Control
    {
        private bool _hover;
        private bool _basili;

        public Makine Makine { get; set; }
        public MakineKartDurumu KartDurumu { get; set; } = MakineKartDurumu.Bos;
        public string BaslikMetni { get; set; } = "";
        public string DurumMetni { get; set; } = "Boş - Kullanıma Hazır";
        public string DetaySatir1 { get; set; } = "";
        public string DetaySatir2 { get; set; } = "";
        public string AltIpucuMetni { get; set; } = "Çalıştırmak için tıklayın";

        public MakineKartiControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Size = new Size(232, 268);
            Margin = new Padding(12);
            Cursor = Cursors.Hand;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _basili = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _basili = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_basili)
            {
                _basili = false;
                Invalidate();
            }
        }

        public void Guncelle(
            MakineKartDurumu durum,
            string baslik,
            string durumMetni,
            string detay1,
            string detay2,
            string altIpucu)
        {
            KartDurumu = durum;
            BaslikMetni = baslik;
            DurumMetni = durumMetni;
            DetaySatir1 = detay1;
            DetaySatir2 = detay2;
            AltIpucuMetni = altIpucu;
            Invalidate();
        }

        private void RenkleriGetir(out Color kartArkaPlan, out Color vurguRenk, out Color vurguAcik, out Color cerceveRenk)
        {
            switch (KartDurumu)
            {
                case MakineKartDurumu.Dolu:
                    vurguRenk = Color.FromArgb(230, 81, 0);
                    vurguAcik = Color.FromArgb(255, 183, 77);
                    kartArkaPlan = _hover ? Color.FromArgb(255, 236, 209) : Color.FromArgb(255, 245, 235);
                    cerceveRenk = _hover ? Color.FromArgb(230, 81, 0) : Color.FromArgb(255, 183, 125);
                    break;
                case MakineKartDurumu.AraBekleme:
                    vurguRenk = Color.FromArgb(245, 124, 0);
                    vurguAcik = Color.FromArgb(255, 213, 79);
                    kartArkaPlan = _hover ? Color.FromArgb(255, 242, 204) : Color.FromArgb(255, 249, 230);
                    cerceveRenk = _hover ? Color.FromArgb(245, 124, 0) : Color.FromArgb(255, 204, 128);
                    break;
                case MakineKartDurumu.Arizali:
                    vurguRenk = Color.FromArgb(117, 117, 117);
                    vurguAcik = Color.FromArgb(189, 189, 189);
                    kartArkaPlan = _hover ? Color.FromArgb(232, 232, 232) : Color.FromArgb(242, 242, 242);
                    cerceveRenk = _hover ? Color.FromArgb(117, 117, 117) : Color.FromArgb(204, 204, 204);
                    break;
                default:
                    vurguRenk = Color.FromArgb(46, 125, 50);
                    vurguAcik = Color.FromArgb(129, 199, 132);
                    kartArkaPlan = _hover ? Color.FromArgb(220, 241, 222) : Color.FromArgb(237, 247, 238);
                    cerceveRenk = _hover ? Color.FromArgb(46, 125, 50) : Color.FromArgb(165, 214, 167);
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color kartArkaPlan, vurguRenk, vurguAcik, cerceveRenk;
            RenkleriGetir(out kartArkaPlan, out vurguRenk, out vurguAcik, out cerceveRenk);

            int offsetY = _basili ? 2 : 0;
            Rectangle kartRect = new Rectangle(2, 2 + offsetY, Width - 5, Height - 7);
            Rectangle golgeRect = new Rectangle(3, 5 + offsetY, Width - 5, Height - 7);

            // Hafif gölge
            using (GraphicsPath golgePath = YuvarlakDikdortgen(golgeRect, 14))
            using (SolidBrush golgeBrush = new SolidBrush(Color.FromArgb(_hover ? 36 : 20, 0, 0, 0)))
            {
                g.FillPath(golgeBrush, golgePath);
            }

            // Kart gövdesi
            using (GraphicsPath kartPath = YuvarlakDikdortgen(kartRect, 14))
            {
                using (SolidBrush bgBrush = new SolidBrush(kartArkaPlan))
                {
                    g.FillPath(bgBrush, kartPath);
                }

                // Üst vurgu şeridi
                g.SetClip(kartPath);
                using (SolidBrush seritBrush = new SolidBrush(vurguRenk))
                {
                    g.FillRectangle(seritBrush, kartRect.X, kartRect.Y, kartRect.Width, 9);
                }
                g.ResetClip();

                using (Pen borderPen = new Pen(cerceveRenk, _hover ? 2f : 1.4f))
                {
                    g.DrawPath(borderPen, kartPath);
                }
            }

            // Makine adı
            Rectangle baslikRect = new Rectangle(kartRect.X + 10, kartRect.Y + 14, kartRect.Width - 20, 26);
            using (Font baslikFont = new Font("Segoe UI", 12.5F, FontStyle.Bold))
            using (SolidBrush baslikBrush = new SolidBrush(Color.FromArgb(38, 50, 56)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(BaslikMetni, baslikFont, baslikBrush, baslikRect, sf);
            }

            // Çamaşır makinesi çizimi
            int ikonGenislik = 78;
            int ikonYukseklik = 90;
            Rectangle makineRect = new Rectangle(
                kartRect.X + (kartRect.Width - ikonGenislik) / 2,
                kartRect.Y + 46,
                ikonGenislik,
                ikonYukseklik);
            CamasirMakinesiCiz(g, makineRect, vurguRenk, vurguAcik);

            // Durum rozeti (pill)
            Rectangle rozetRect = new Rectangle(kartRect.X + 16, kartRect.Y + 146, kartRect.Width - 32, 26);
            using (GraphicsPath rozetPath = YuvarlakDikdortgen(rozetRect, 13))
            using (SolidBrush rozetBrush = new SolidBrush(vurguRenk))
            {
                g.FillPath(rozetBrush, rozetPath);
            }
            using (Font rozetFont = new Font("Segoe UI", 8.8F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(DurumMetni, rozetFont, textBrush, rozetRect, sf);
            }

            // Detay satırları
            Rectangle detay1Rect = new Rectangle(kartRect.X + 10, kartRect.Y + 178, kartRect.Width - 20, 22);
            using (Font d1Font = new Font("Segoe UI", 9.0F, FontStyle.Bold))
            using (SolidBrush d1Brush = new SolidBrush(Color.FromArgb(55, 71, 79)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(DetaySatir1 ?? "", d1Font, d1Brush, detay1Rect, sf);
            }

            Rectangle detay2Rect = new Rectangle(kartRect.X + 10, kartRect.Y + 200, kartRect.Width - 20, 22);
            Color d2Renk = (KartDurumu == MakineKartDurumu.Dolu || KartDurumu == MakineKartDurumu.AraBekleme)
                ? Color.FromArgb(191, 54, 12)
                : Color.FromArgb(84, 110, 122);
            using (Font d2Font = new Font("Segoe UI", 8.8F, KartDurumu == MakineKartDurumu.Dolu ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush d2Brush = new SolidBrush(d2Renk))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(DetaySatir2 ?? "", d2Font, d2Brush, detay2Rect, sf);
            }

            // Alt ipucu metni
            Rectangle ipucuRect = new Rectangle(kartRect.X + 10, kartRect.Y + 228, kartRect.Width - 20, 20);
            using (Font ipucuFont = new Font("Segoe UI", 8.0F, FontStyle.Italic))
            using (SolidBrush ipucuBrush = new SolidBrush(Color.FromArgb(110, 125, 134)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawString(AltIpucuMetni ?? "", ipucuFont, ipucuBrush, ipucuRect, sf);
            }
        }

        private void CamasirMakinesiCiz(Graphics g, Rectangle rect, Color vurguRenk, Color vurguAcik)
        {
            // Gövde alt gölge
            using (SolidBrush ayakShadow = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
            {
                g.FillEllipse(ayakShadow, rect.X + 4, rect.Bottom - 2, rect.Width - 8, 7);
            }

            // Makine dış gövdesi
            using (GraphicsPath govdePath = YuvarlakDikdortgen(rect, 9))
            {
                using (LinearGradientBrush govdeBrush = new LinearGradientBrush(
                    rect, Color.White, Color.FromArgb(236, 239, 241), LinearGradientMode.Vertical))
                {
                    g.FillPath(govdeBrush, govdePath);
                }

                // Üst kontrol paneli
                g.SetClip(govdePath);
                Rectangle ustPanel = new Rectangle(rect.X, rect.Y, rect.Width, 21);
                using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(224, 229, 232)))
                {
                    g.FillRectangle(panelBrush, ustPanel);
                }
                using (Pen ayirici = new Pen(Color.FromArgb(176, 190, 197), 1.2f))
                {
                    g.DrawLine(ayirici, rect.X, rect.Y + 21, rect.Right, rect.Y + 21);
                }
                g.ResetClip();

                using (Pen disPen = new Pen(Color.FromArgb(120, 144, 156), 1.6f))
                {
                    g.DrawPath(disPen, govdePath);
                }
            }

            // Deterjan çekmecesi (sol üst)
            Rectangle cekmece = new Rectangle(rect.X + 7, rect.Y + 6, 18, 9);
            using (GraphicsPath cp = YuvarlakDikdortgen(cekmece, 2))
            using (SolidBrush cb = new SolidBrush(Color.White))
            using (Pen cpPen = new Pen(Color.FromArgb(144, 164, 174), 1f))
            {
                g.FillPath(cb, cp);
                g.DrawPath(cpPen, cp);
            }

            // Program düğmesi (orta üst)
            Rectangle dugme = new Rectangle(rect.X + rect.Width / 2 - 5, rect.Y + 5, 11, 11);
            using (SolidBrush db = new SolidBrush(Color.FromArgb(144, 164, 174)))
            {
                g.FillEllipse(db, dugme);
            }
            using (SolidBrush dbIc = new SolidBrush(Color.White))
            {
                g.FillEllipse(dbIc, dugme.X + 2, dugme.Y + 2, dugme.Width - 4, dugme.Height - 4);
            }

            // Durum LED ışığı (sağ üst)
            Rectangle led = new Rectangle(rect.Right - 17, rect.Y + 6, 9, 9);
            using (SolidBrush ledGlow = new SolidBrush(Color.FromArgb(90, vurguRenk)))
            {
                g.FillEllipse(ledGlow, led.X - 2, led.Y - 2, led.Width + 4, led.Height + 4);
            }
            using (SolidBrush ledBrush = new SolidBrush(vurguRenk))
            {
                g.FillEllipse(ledBrush, led);
            }

            // Ön kapak (dış çerçeve)
            int disCap = 50;
            Rectangle kapakDis = new Rectangle(
                rect.X + (rect.Width - disCap) / 2,
                rect.Y + 30,
                disCap,
                disCap);
            using (SolidBrush kapakBrush = new SolidBrush(Color.FromArgb(176, 190, 197)))
            using (Pen kapakPen = new Pen(Color.FromArgb(96, 125, 139), 1.4f))
            {
                g.FillEllipse(kapakBrush, kapakDis);
                g.DrawEllipse(kapakPen, kapakDis);
            }

            // Kapak iç camı
            Rectangle kapakIc = Rectangle.Inflate(kapakDis, -7, -7);
            using (GraphicsPath camPath = new GraphicsPath())
            {
                camPath.AddEllipse(kapakIc);

                Color camUst = KartDurumu == MakineKartDurumu.Arizali
                    ? Color.FromArgb(207, 216, 220)
                    : Color.FromArgb(227, 242, 253);
                Color camAlt = KartDurumu == MakineKartDurumu.Arizali
                    ? Color.FromArgb(158, 158, 158)
                    : vurguAcik;

                using (LinearGradientBrush camBrush = new LinearGradientBrush(kapakIc, camUst, camAlt, LinearGradientMode.Vertical))
                {
                    g.FillPath(camBrush, camPath);
                }

                g.SetClip(camPath);
                if (KartDurumu == MakineKartDurumu.Dolu || KartDurumu == MakineKartDurumu.AraBekleme)
                {
                    // Yıkama suyu dalgası
                    using (GraphicsPath dalga = new GraphicsPath())
                    {
                        int yOrta = kapakIc.Y + kapakIc.Height / 2 + 2;
                        dalga.AddBezier(
                            kapakIc.X - 4, yOrta,
                            kapakIc.X + kapakIc.Width / 3, yOrta - 8,
                            kapakIc.X + (kapakIc.Width * 2) / 3, yOrta + 8,
                            kapakIc.Right + 4, yOrta - 2);
                        dalga.AddLine(kapakIc.Right + 4, kapakIc.Bottom + 4, kapakIc.X - 4, kapakIc.Bottom + 4);
                        dalga.CloseFigure();
                        using (SolidBrush suBrush = new SolidBrush(Color.FromArgb(200, vurguRenk)))
                        {
                            g.FillPath(suBrush, dalga);
                        }
                    }
                    // Küçük köpük baloncukları
                    using (SolidBrush kopuk = new SolidBrush(Color.FromArgb(220, Color.White)))
                    {
                        g.FillEllipse(kopuk, kapakIc.X + 9, kapakIc.Y + 12, 6, 6);
                        g.FillEllipse(kopuk, kapakIc.X + 20, kapakIc.Y + 8, 5, 5);
                        g.FillEllipse(kopuk, kapakIc.X + 24, kapakIc.Y + 17, 4, 4);
                    }
                }
                else if (KartDurumu == MakineKartDurumu.Arizali)
                {
                    // Arıza çarpı simgesi
                    using (Pen xPen = new Pen(Color.FromArgb(198, 40, 40), 3.2f))
                    {
                        xPen.StartCap = LineCap.Round;
                        xPen.EndCap = LineCap.Round;
                        g.DrawLine(xPen, kapakIc.X + 10, kapakIc.Y + 10, kapakIc.Right - 10, kapakIc.Bottom - 10);
                        g.DrawLine(xPen, kapakIc.Right - 10, kapakIc.Y + 10, kapakIc.X + 10, kapakIc.Bottom - 10);
                    }
                }
                else
                {
                    // Boş makine onay tiki
                    using (Pen tikPen = new Pen(Color.FromArgb(46, 125, 50), 3.2f))
                    {
                        tikPen.StartCap = LineCap.Round;
                        tikPen.EndCap = LineCap.Round;
                        tikPen.LineJoin = LineJoin.Round;
                        Point[] tik =
                        {
                            new Point(kapakIc.X + 10, kapakIc.Y + 19),
                            new Point(kapakIc.X + 16, kapakIc.Y + 25),
                            new Point(kapakIc.Right - 9, kapakIc.Y + 11)
                        };
                        g.DrawLines(tikPen, tik);
                    }
                }

                // Cam yansıması
                using (Pen yansima = new Pen(Color.FromArgb(150, Color.White), 2f))
                {
                    g.DrawArc(yansima, kapakIc.X + 4, kapakIc.Y + 4, kapakIc.Width - 14, kapakIc.Height - 14, 195, 70);
                }

                g.ResetClip();
                using (Pen camPen = new Pen(Color.FromArgb(120, 144, 156), 1.1f))
                {
                    g.DrawPath(camPen, camPath);
                }
            }

            // Kapak tutamacı (sağ kenar)
            using (SolidBrush kolBrush = new SolidBrush(Color.FromArgb(96, 125, 139)))
            {
                g.FillRectangle(kolBrush, kapakDis.Right - 5, kapakDis.Y + kapakDis.Height / 2 - 5, 4, 10);
            }
        }

        private static GraphicsPath YuvarlakDikdortgen(Rectangle rect, int yaricap)
        {
            GraphicsPath path = new GraphicsPath();
            int cap = yaricap * 2;
            path.AddArc(rect.X, rect.Y, cap, cap, 180, 90);
            path.AddArc(rect.Right - cap, rect.Y, cap, cap, 270, 90);
            path.AddArc(rect.Right - cap, rect.Bottom - cap, cap, cap, 0, 90);
            path.AddArc(rect.X, rect.Bottom - cap, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
