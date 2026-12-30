using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using StokTakip.Business.Abstract;
using StokTakip.DataAccess;
using StokTakip.Entities.Abstract;
using StokTakip.UI.Yardimcilar;

namespace StokTakip.UI.Forms
{
    /// <summary>
    /// Basit tablolar (Kategori, Tedarikçi) için ortak, generic liste/düzenleme formu.
    /// Kayıtlar doğrudan grid üzerinde eklenir ve düzenlenir; her satır kaydedilmeden
    /// önce iş katmanında doğrulanır. Alt sınıflar yalnızca servisi ve kolonları belirler.
    /// </summary>
    public abstract class KayitListeFormu<T> : XtraForm where T : BaseEntity, new()
    {
        protected readonly GridControl Grid = new() { Dock = DockStyle.Fill };
        protected readonly GridView View;

        private StokTakipContext _db = null!;
        private ServiceBase<T> _servis = null!;
        private BindingList<T> _liste = new();

        protected KayitListeFormu(string baslik)
        {
            Text = baslik;
            Size = new Size(900, 560);

            View = GridYardimcisi.Olustur(Grid, duzenlenebilir: true);
            View.OptionsView.NewItemRowPosition = NewItemRowPosition.Top;
            View.NewItemRowText = "Yeni kayıt eklemek için buraya tıklayın";
            View.ValidateRow += View_ValidateRow;
            View.InvalidRowException += (s, e) => e.WindowCaption = "Geçersiz kayıt";

            var arac = AracCubugu.Olustur();
            AracCubugu.Buton(arac, "Sil", "sil", (s, e) => SeciliyiSil());
            AracCubugu.Buton(arac, "Yenile", "yenile", (s, e) => Yukle());
            AracCubugu.Buton(arac, "Excel'e Aktar", "excel", (s, e) => GridYardimcisi.DisaAktar(Grid, Text, pdf: false));

            Controls.Add(Grid);
            Controls.Add(arac);

            Load += (s, e) => Yukle();
            FormClosed += (s, e) => _db?.Dispose();
        }

        /// <summary>Alt sınıf, verilen context ile kendi servisini oluşturur.</summary>
        protected abstract ServiceBase<T> ServisOlustur(StokTakipContext db);

        /// <summary>Alt sınıf kolon başlıklarını ayarlar.</summary>
        protected abstract void KolonlariAyarla();

        private void Yukle()
        {
            try
            {
                // Her yenilemede temiz bir context: eski/geçersiz değişiklikler taşınmaz
                _db?.Dispose();
                _db = new StokTakipContext();
                _servis = ServisOlustur(_db);

                _liste = new BindingList<T>(_servis.HepsiniGetir());
                Grid.DataSource = _liste;

                if (View.Columns.Count == 0)
                    View.PopulateColumns();

                GridYardimcisi.Gizle(View, nameof(BaseEntity.Id), nameof(BaseEntity.OlusturmaTarihi));

                // Navigation özellikleri (ör. Kategori.Urunler listesi) tabloda sütun olarak gösterilmez
                foreach (DevExpress.XtraGrid.Columns.GridColumn kolon in View.Columns)
                {
                    var tip = kolon.ColumnType;
                    if (tip != typeof(string) && !tip.IsValueType)
                        kolon.Visible = false;
                }
                KolonlariAyarla();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void View_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            if (e.Row is not T kayit) return;

            try
            {
                if (kayit.Id == 0) _servis.Ekle(kayit);
                else _servis.Guncelle(kayit);

                Bildirim.Yayinla(this);
            }
            catch (Exception ex)
            {
                e.Valid = false;
                e.ErrorText = Mesaj.HataMetni(ex) + Environment.NewLine + Environment.NewLine + "Düzeltmek ister misiniz?";
            }
        }

        private void SeciliyiSil()
        {
            if (View.GetFocusedRow() is not T kayit) return;

            if (kayit.Id == 0)
            {
                View.DeleteSelectedRows();
                return;
            }

            if (!Mesaj.Onay("Seçili kayıt silinsin mi?")) return;

            try
            {
                _servis.Sil(kayit.Id);
                _liste.Remove(kayit);
                Bildirim.Yayinla(this);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
                Yukle();
            }
        }
    }
}
