using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using StokTakip.Business.Concrete;
using StokTakip.Business.Dto;
using StokTakip.DataAccess;
using StokTakip.DataAccess.Concrete;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    public class UrunListeForm : XtraForm
    {
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private bool _kolonlarHazir;

        public UrunListeForm()
        {
            Text = "Ürünler";
            Size = new Size(1100, 620);

            _view = GridYardimcisi.Olustur(_grid, duzenlenebilir: false);
            _view.OptionsView.ShowFooter = true;
            _view.RowCellStyle += View_RowCellStyle;
            _view.DoubleClick += (s, e) => SeciliyiDuzenle();

            var arac = AracCubugu.Olustur();
            AracCubugu.Buton(arac, "Yeni Ürün", "actions/add", (s, e) => YeniUrun(), birincil: true);
            AracCubugu.Buton(arac, "Düzenle", "actions/edit", (s, e) => SeciliyiDuzenle());
            AracCubugu.Buton(arac, "Sil", "actions/delete", (s, e) => SeciliyiSil());
            AracCubugu.Buton(arac, "Stok Girişi", "arrows/moveup", (s, e) => HareketAc(giris: true));
            AracCubugu.Buton(arac, "Stok Çıkışı", "arrows/movedown", (s, e) => HareketAc(giris: false));
            AracCubugu.Buton(arac, "Yenile", "actions/refresh", (s, e) => Yukle());
            AracCubugu.Buton(arac, "Excel", "export/exporttoxlsx", (s, e) => GridYardimcisi.DisaAktar(_grid, "UrunListesi", pdf: false));
            AracCubugu.Buton(arac, "PDF", "export/exporttopdf", (s, e) => GridYardimcisi.DisaAktar(_grid, "UrunListesi", pdf: true));

            _grid.Padding = new Padding(10, 0, 10, 10);
            Controls.Add(_grid);
            Controls.Add(arac);

            Load += (s, e) => Yukle();
            Bildirim.VeriDegisti += Bildirim_VeriDegisti;
            FormClosed += (s, e) => Bildirim.VeriDegisti -= Bildirim_VeriDegisti;
        }

        private void Bildirim_VeriDegisti(object? sender, EventArgs e)
        {
            if (sender != this) Yukle();
        }

        private void Yukle()
        {
            try
            {
                int? seciliId = SeciliUrun()?.Id;

                using var db = new StokTakipContext();
                var servis = new UrunService(new UrunRepository(db));
                _grid.DataSource = servis.ListeGetir();

                if (!_kolonlarHazir)
                {
                    KolonlariAyarla();
                    _kolonlarHazir = true;
                }

                if (seciliId.HasValue)
                {
                    int satir = _view.LocateByValue(nameof(UrunListeDto.Id), seciliId.Value);
                    if (satir >= 0) _view.FocusedRowHandle = satir;
                }
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void KolonlariAyarla()
        {
            if (_view.Columns.Count == 0) _view.PopulateColumns();

            GridYardimcisi.Gizle(_view, nameof(UrunListeDto.Id), nameof(UrunListeDto.KritikSeviyede));
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.Kod), "Ürün Kodu");
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.Ad), "Ürün Adı");
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.Kategori), "Kategori");
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.Tedarikci), "Tedarikçi");
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.StokMiktari), "Stok");
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.KritikStok), "Kritik Seviye");
            GridYardimcisi.Kolon(_view, nameof(UrunListeDto.BirimFiyat), "Birim Fiyat", "c2");
            var deger = GridYardimcisi.Kolon(_view, nameof(UrunListeDto.StokDegeri), "Stok Değeri", "c2");
            GridYardimcisi.Toplam(deger, "Toplam: {0:c2}");
        }

        /// <summary>
        /// Kritik seviyedeki ürünlerin stok hücresi kırmızı, ürün adı kalın gösterilir.
        /// Yalnızca ilgili hücreler boyandığı için açık ve koyu temalarda da okunaklı kalır.
        /// </summary>
        private void View_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;
            if (_view.GetRow(e.RowHandle) is not UrunListeDto { KritikSeviyede: true }) return;

            if (e.Column.FieldName == nameof(UrunListeDto.StokMiktari))
            {
                e.Appearance.BackColor = Renkler.Gul;
                e.Appearance.ForeColor = Color.White;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
            else if (e.Column.FieldName == nameof(UrunListeDto.Ad))
            {
                e.Appearance.ForeColor = Renkler.Gul;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        }

        private UrunListeDto? SeciliUrun() => _view.GetFocusedRow() as UrunListeDto;

        private void YeniUrun()
        {
            using var frm = new UrunDuzenleForm(null);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                Yukle();
                Bildirim.Yayinla(this);
            }
        }

        private void SeciliyiDuzenle()
        {
            var secili = SeciliUrun();
            if (secili == null) { Mesaj.Uyari("Lütfen bir ürün seçin."); return; }

            using var frm = new UrunDuzenleForm(secili.Id);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                Yukle();
                Bildirim.Yayinla(this);
            }
        }

        private void SeciliyiSil()
        {
            var secili = SeciliUrun();
            if (secili == null) { Mesaj.Uyari("Lütfen bir ürün seçin."); return; }

            if (!Mesaj.Onay($"'{secili.Ad}' ürünü ve tüm stok hareketleri silinsin mi?")) return;

            try
            {
                using var db = new StokTakipContext();
                new UrunService(new UrunRepository(db)).Sil(secili.Id);
                Yukle();
                Bildirim.Yayinla(this);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void HareketAc(bool giris)
        {
            using var frm = new StokHareketForm(giris, SeciliUrun()?.Id);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                Yukle();
                Bildirim.Yayinla(this);
            }
        }
    }
}
