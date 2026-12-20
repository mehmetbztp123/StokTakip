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
    public class HareketGecmisiForm : XtraForm
    {
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private bool _kolonlarHazir;

        public HareketGecmisiForm()
        {
            Text = "Stok Hareket Geçmişi";
            Size = new Size(1000, 600);

            _view = GridYardimcisi.Olustur(_grid, duzenlenebilir: false);
            _view.RowCellStyle += View_RowCellStyle;

            var arac = AracCubugu.Olustur();
            AracCubugu.Buton(arac, "Stok Girişi", "arrows/moveup", (s, e) => HareketAc(true), birincil: true);
            AracCubugu.Buton(arac, "Stok Çıkışı", "arrows/movedown", (s, e) => HareketAc(false));
            AracCubugu.Buton(arac, "Yenile", "actions/refresh", (s, e) => Yukle());
            AracCubugu.Buton(arac, "Excel", "export/exporttoxlsx", (s, e) => GridYardimcisi.DisaAktar(_grid, "StokHareketleri", pdf: false));
            AracCubugu.Buton(arac, "PDF", "export/exporttopdf", (s, e) => GridYardimcisi.DisaAktar(_grid, "StokHareketleri", pdf: true));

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
                using var db = new StokTakipContext();
                var servis = new StokHareketService(new StokHareketRepository(db), new UrunRepository(db));
                _grid.DataSource = servis.SonHareketler();

                if (!_kolonlarHazir)
                {
                    if (_view.Columns.Count == 0) _view.PopulateColumns();
                    GridYardimcisi.Gizle(_view, nameof(HareketListeDto.Id));
                    var tarih = GridYardimcisi.Kolon(_view, nameof(HareketListeDto.Tarih), "Tarih");
                    if (tarih != null)
                    {
                        tarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                    }
                    GridYardimcisi.Kolon(_view, nameof(HareketListeDto.Tur), "Hareket Türü");
                    GridYardimcisi.Kolon(_view, nameof(HareketListeDto.UrunKodu), "Ürün Kodu");
                    GridYardimcisi.Kolon(_view, nameof(HareketListeDto.UrunAdi), "Ürün Adı");
                    GridYardimcisi.Kolon(_view, nameof(HareketListeDto.Miktar), "Miktar");
                    GridYardimcisi.Kolon(_view, nameof(HareketListeDto.Aciklama), "Açıklama");
                    _kolonlarHazir = true;
                }
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        /// <summary>Giriş yeşil, çıkış kırmızı renkte gösterilir.</summary>
        private void View_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != nameof(HareketListeDto.Tur)) return;
            if (_view.GetRow(e.RowHandle) is not HareketListeDto h) return;

            e.Appearance.ForeColor = h.Tur == "Giriş" ? Renkler.Zumrut : Renkler.Gul;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }

        private void HareketAc(bool giris)
        {
            using var frm = new StokHareketForm(giris, null);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                Yukle();
                Bildirim.Yayinla(this);
            }
        }
    }
}
