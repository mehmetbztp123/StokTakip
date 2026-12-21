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
    /// <summary>Ürün ekleme / düzenleme penceresi.</summary>
    public class UrunDuzenleForm : XtraForm
    {
        private readonly StokTakipContext _db = new();
        private readonly UrunService _servis;
        private readonly Urun _urun;
        private readonly bool _yeniKayit;

        private readonly TextEdit _txtKod = new();
        private readonly TextEdit _txtAd = new();
        private readonly LookUpEdit _lkKategori = new();
        private readonly LookUpEdit _lkTedarikci = new();
        private readonly SpinEdit _spnFiyat = new();
        private readonly SpinEdit _spnKritik = new();
        private readonly LabelControl _lblStok = new();
        private readonly MemoEdit _memoAciklama = new();

        public UrunDuzenleForm(int? urunId)
        {
            _servis = new UrunService(new UrunRepository(_db));
            _yeniKayit = urunId == null;
            _urun = _yeniKayit
                ? new Urun()
                : _servis.Getir(urunId!.Value) ?? throw new InvalidOperationException("Ürün bulunamadı.");

            Text = _yeniKayit ? "Yeni Ürün" : $"Ürün Düzenle - {_urun.Kod}";
            Size = new Size(520, 480);
            StartPosition = FormStartPosition.CenterParent;
            Icon = Gorseller.UygulamaIkonu ?? Icon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            EditorleriHazirla();
            ArayuzuOlustur();
            DegerleriDoldur();

            FormClosed += (s, e) => _db.Dispose();
        }

        private void EditorleriHazirla()
        {
            _txtKod.Properties.MaxLength = 30;
            _txtKod.Properties.CharacterCasing = CharacterCasing.Upper;
            _txtAd.Properties.MaxLength = 150;

            _lkKategori.Properties.DataSource = new KategoriRepository(_db).HepsiniGetir();
            _lkKategori.Properties.DisplayMember = nameof(Kategori.Ad);
            _lkKategori.Properties.ValueMember = nameof(Kategori.Id);
            _lkKategori.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kategori.Ad), "Kategori"));
            _lkKategori.Properties.ShowHeader = false;
            _lkKategori.Properties.NullText = "Kategori seçin...";

            _lkTedarikci.Properties.DataSource = new TedarikciRepository(_db).HepsiniGetir();
            _lkTedarikci.Properties.DisplayMember = nameof(Tedarikci.FirmaAdi);
            _lkTedarikci.Properties.ValueMember = nameof(Tedarikci.Id);
            _lkTedarikci.Properties.Columns.Add(new LookUpColumnInfo(nameof(Tedarikci.FirmaAdi), "Tedarikçi"));
            _lkTedarikci.Properties.ShowHeader = false;
            _lkTedarikci.Properties.NullText = "(Tedarikçi yok)";
            _lkTedarikci.Properties.AllowNullInput = DefaultBoolean.True;

            _spnFiyat.Properties.IsFloatValue = true;
            _spnFiyat.Properties.MinValue = 0;
            _spnFiyat.Properties.MaxValue = 10_000_000;
            _spnFiyat.Properties.Increment = 1;
            _spnFiyat.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            _spnFiyat.Properties.DisplayFormat.FormatString = "c2";

            _spnKritik.Properties.IsFloatValue = false;
            _spnKritik.Properties.MinValue = 0;
            _spnKritik.Properties.MaxValue = 1_000_000;

            _memoAciklama.Properties.MaxLength = 500;
        }

        private void ArayuzuOlustur()
        {
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            layout.BeginUpdate();
            layout.AddItem("Ürün Kodu *", _txtKod);
            layout.AddItem("Ürün Adı *", _txtAd);
            layout.AddItem("Kategori *", _lkKategori);
            layout.AddItem("Tedarikçi", _lkTedarikci);
            layout.AddItem("Birim Fiyat", _spnFiyat);
            layout.AddItem("Kritik Stok Seviyesi", _spnKritik);
            layout.AddItem("Mevcut Stok", _lblStok);
            var aciklama = layout.AddItem("Açıklama", _memoAciklama);
            aciklama.TextLocation = Locations.Top;
            layout.EndUpdate();

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 52 };
            var btnKaydet = new SimpleButton { Text = "Kaydet", Size = new Size(110, 34), Anchor = AnchorStyles.Right | AnchorStyles.Top };
            var btnIptal = new SimpleButton { Text = "İptal", Size = new Size(110, 34), Anchor = AnchorStyles.Right | AnchorStyles.Top, DialogResult = DialogResult.Cancel };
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

        private void DegerleriDoldur()
        {
            _txtKod.Text = _urun.Kod;
            _txtAd.Text = _urun.Ad;
            _lkKategori.EditValue = _urun.KategoriId > 0 ? _urun.KategoriId : null;
            _lkTedarikci.EditValue = _urun.TedarikciId;
            _spnFiyat.Value = _urun.BirimFiyat;
            _spnKritik.Value = _urun.KritikStok;
            _memoAciklama.Text = _urun.Aciklama;
            _lblStok.Text = _yeniKayit
                ? "0 (stok, 'Stok Girişi' ile eklenir)"
                : _urun.StokMiktari.ToString();
        }

        private void Kaydet()
        {
            _urun.Kod = _txtKod.Text;
            _urun.Ad = _txtAd.Text;
            _urun.KategoriId = _lkKategori.EditValue is int kategoriId ? kategoriId : 0;
            _urun.TedarikciId = _lkTedarikci.EditValue is int tedarikciId ? tedarikciId : null;
            _urun.BirimFiyat = _spnFiyat.Value;
            _urun.KritikStok = (int)_spnKritik.Value;
            _urun.Aciklama = string.IsNullOrWhiteSpace(_memoAciklama.Text) ? null : _memoAciklama.Text.Trim();

            try
            {
                if (_yeniKayit) _servis.Ekle(_urun);
                else _servis.Guncelle(_urun);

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
