using System.ComponentModel;
using System.Drawing.Drawing2D;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Kontroller
{
    /// <summary>
    /// Köşeleri yuvarlatılmış, renk geçişli kart çizen kontrollerin ortak soyut atası.
    /// Alt sınıflar yalnızca içeriği (IcerigiCiz) çizer.
    /// </summary>
    public abstract class YuvarlakKart : Control
    {
        protected YuvarlakKart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Renk1 { get; set; } = Renkler.Civit;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Renk2 { get; set; } = Renkler.Gok;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int KoseYaricapi { get; set; } = 14;

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var alan = new Rectangle(0, 0, Width - 1, Height - 1);
            if (alan.Width <= 0 || alan.Height <= 0) return;

            using var yol = YuvarlakDikdortgen(alan, KoseYaricapi);
            using var firca = new LinearGradientBrush(alan, Renk1, Renk2, LinearGradientMode.ForwardDiagonal);
            g.FillPath(firca, yol);

            IcerigiCiz(g, alan);
        }

        protected abstract void IcerigiCiz(Graphics g, Rectangle alan);

        protected static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            int d = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }

    /// <summary>Gösterge panelindeki sayı kartı (KPI): başlık, büyük değer ve açıklama.</summary>
    public class KpiKarti : YuvarlakKart
    {
        private string _baslik = string.Empty;
        private string _deger = "-";
        private string _aciklama = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Deger { get => _deger; set { _deger = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Aciklama { get => _aciklama; set { _aciklama = value; Invalidate(); } }

        public KpiKarti()
        {
            MinimumSize = new Size(200, 110);
            Margin = new Padding(8);
        }

        protected override void IcerigiCiz(Graphics g, Rectangle alan)
        {
            using var baslikFont = new Font("Segoe UI", 10f, FontStyle.Regular);
            using var degerFont = new Font("Segoe UI Semibold", 24f, FontStyle.Bold);
            using var aciklamaFont = new Font("Segoe UI", 9f);
            using var soluk = new SolidBrush(Color.FromArgb(225, Color.White));
            using var beyaz = new SolidBrush(Color.White);

            // Sağ üstte dekoratif yarı saydam daire
            using (var daire = new SolidBrush(Color.FromArgb(28, Color.White)))
                g.FillEllipse(daire, alan.Right - 90, alan.Top - 30, 120, 120);

            g.DrawString(Baslik.ToUpper(), baslikFont, soluk, 18, 14);
            g.DrawString(Deger, degerFont, beyaz, 14, 36);
            g.DrawString(Aciklama, aciklamaFont, soluk, 18, alan.Bottom - 28);
        }
    }

    /// <summary>Gösterge panelinin üstündeki logo ve karşılama bandı.</summary>
    public class BaslikBandi : YuvarlakKart
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AltBaslik { get; set; } = string.Empty;

        public BaslikBandi()
        {
            Renk1 = Renkler.Lacivert;
            Renk2 = Renkler.Camgobegi;
            Height = 120;
            Dock = DockStyle.Top;
            Margin = new Padding(8);
        }

        protected override void IcerigiCiz(Graphics g, Rectangle alan)
        {
            var logo = Gorseller.YatayLogoAcik;
            if (logo != null)
            {
                int yukseklik = alan.Height - 24;
                int genislik = logo.Width * yukseklik / logo.Height;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(logo, 16, 12, genislik, yukseklik);
            }

            using var tarihFont = new Font("Segoe UI Semibold", 13f, FontStyle.Bold);
            using var altFont = new Font("Segoe UI", 10f);
            using var beyaz = new SolidBrush(Color.White);
            using var soluk = new SolidBrush(Color.FromArgb(215, Color.White));
            var sagaYasli = new StringFormat { Alignment = StringAlignment.Far };

            string tarih = DateTime.Now.ToString("d MMMM yyyy, dddd");
            g.DrawString(tarih, tarihFont, beyaz, new RectangleF(0, 34, alan.Width - 24, 30), sagaYasli);
            g.DrawString(AltBaslik, altFont, soluk, new RectangleF(0, 64, alan.Width - 24, 24), sagaYasli);
        }
    }
}
