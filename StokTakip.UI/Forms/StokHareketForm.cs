using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using StokTakip.Business.Concrete;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.Entities.Concrete;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    /// <summary>Stok girişi veya çıkışı yapılan pencere.</summary>
    public class StokHareketForm : XtraForm
    {
        private readonly bool _giris;
        private readonly List<Urun> _urunler;

        private readonly LookUpEdit _lkUrun = new();
        private readonly LabelControl _lblMevcut = new();
        private readonly SpinEdit _spnMiktar = new();
        private readonly DateEdit _dtTarih = new();
        private readonly MemoEdit _memoAciklama = new();

        public StokHareketForm(bool giris, int? seciliUrunId)
        {
            _giris = giris;

            using (var db = new StokTakipContext())
                _urunler = new UrunRepository(db).DetayliListe();

            Text = giris ? "Stok Girişi" : "Stok Çıkışı";
            Size = new Size(500, 400);
            StartPosition = FormStartPosition.CenterParent;
            Icon = Gorseller.UygulamaIkonu ?? Icon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            EditorleriHazirla();
            ArayuzuOlustur();

            if (seciliUrunId.HasValue)
                _lkUrun.EditValue = seciliUrunId.Value;
            MevcutStokuGoster();
        }

        private void EditorleriHazirla()
        {
            _lkUrun.Properties.DataSource = _urunler;
            _lkUrun.Properties.DisplayMember = nameof(Urun.Ad);
            _lkUrun.Properties.ValueMember = nameof(Urun.Id);
            // Açılır liste editörden geniş olsun; kod ve ad kesilmeden görünsün
            _lkUrun.Properties.PopupFormMinSize = new Size(460, 0);
            _lkUrun.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            _lkUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.Kod), "Kod", 70));
            _lkUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.Ad), "Ürün", 200));
            _lkUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.StokMiktari), "Stok", 50));
            _lkUrun.Properties.NullText = "Ürün seçin...";
            _lkUrun.Properties.SearchMode = SearchMode.AutoFilter;
            _lkUrun.EditValueChanged += (s, e) => MevcutStokuGoster();

            _spnMiktar.Properties.IsFloatValue = false;
            _spnMiktar.Properties.MinValue = 1;
            _spnMiktar.Properties.MaxValue = 1_000_000;
            _spnMiktar.Value = 1;

            _dtTarih.DateTime = DateTime.Now;
            _dtTarih.Properties.MaxValue = DateTime.Today.AddDays(1).AddSeconds(-1);
            _dtTarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dtTarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

            _memoAciklama.Properties.MaxLength = 500;

            _lblMevcut.Appearance.Font = new Font(_lblMevcut.Appearance.Font, FontStyle.Bold);
        }

        private void ArayuzuOlustur()
        {
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            layout.BeginUpdate();
            layout.AddItem("Ürün *", _lkUrun);
            layout.AddItem("Mevcut Stok", _lblMevcut);
            layout.AddItem(_giris ? "Giriş Miktarı *" : "Çıkış Miktarı *", _spnMiktar);
            layout.AddItem("Tarih", _dtTarih);
            var aciklama = layout.AddItem("Açıklama", _memoAciklama);
            aciklama.TextLocation = Locations.Top;
            layout.EndUpdate();

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 52 };
            var btnKaydet = new SimpleButton { Text = _giris ? "Girişi Kaydet" : "Çıkışı Kaydet", Size = new Size(130, 34) };
            var btnIptal = new SimpleButton { Text = "İptal", Size = new Size(110, 34), DialogResult = DialogResult.Cancel };
            btnKaydet.ImageOptions.SvgImage = Ikonlar.Getir("kaydet_beyaz");
            btnKaydet.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Click += (s, e) => Kaydet();
            alt.Controls.Add(btnKaydet);
            alt.Controls.Add(btnIptal);
            alt.Resize += (s, e) =>
            {
                btnIptal.Location = new Point(alt.Width - btnIptal.Width - 10, 9);
                btnKaydet.Location = new Point(btnIptal.Left - btnKaydet.Width - 8, 9);
            };

            Controls.Add(layout);
            Controls.Add(alt);
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
        }

        private void MevcutStokuGoster()
        {
            var urun = _urunler.FirstOrDefault(u => _lkUrun.EditValue is int id && u.Id == id);
            if (urun == null)
            {
                _lblMevcut.Text = "-";
                return;
            }

            _lblMevcut.Text = $"{urun.StokMiktari} adet (kritik seviye: {urun.KritikStok})";
            _lblMevcut.Appearance.ForeColor = urun.KritikSeviyede ? Color.Firebrick : Color.SeaGreen;
        }

        private void Kaydet()
        {
            // Çok biçimlilik: türüne göre farklı davranan nesne oluşturulur,
            // servis ikisine de aynı şekilde davranır.
            StokHareketi hareket = _giris ? new GirisHareketi() : new CikisHareketi();
            hareket.UrunId = _lkUrun.EditValue is int id ? id : 0;
            hareket.Miktar = (int)_spnMiktar.Value;
            hareket.Tarih = _dtTarih.DateTime;
            hareket.Aciklama = string.IsNullOrWhiteSpace(_memoAciklama.Text) ? null : _memoAciklama.Text.Trim();

            try
            {
                using var db = new StokTakipContext();
                var servis = new StokHareketService(new StokHareketRepository(db), new UrunRepository(db));
                servis.Ekle(hareket);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
