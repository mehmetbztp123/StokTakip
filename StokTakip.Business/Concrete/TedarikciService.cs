using System.Text.RegularExpressions;
using StokTakip.Business.Abstract;
using StokTakip.DataAccess.Abstract;
using StokTakip.Entities.Concrete;

namespace StokTakip.Business.Concrete
{
    public class TedarikciService : ServiceBase<Tedarikci>
    {
        private static readonly Regex EpostaDeseni =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public TedarikciService(ITedarikciRepository repository) : base(repository) { }

        protected override void Dogrula(Tedarikci t, List<string> hatalar)
        {
            t.FirmaAdi = t.FirmaAdi?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(t.FirmaAdi))
                hatalar.Add("Firma adı boş olamaz.");

            if (!string.IsNullOrWhiteSpace(t.Eposta) && !EpostaDeseni.IsMatch(t.Eposta))
                hatalar.Add("E-posta adresi geçerli değil.");

            if (!string.IsNullOrWhiteSpace(t.Telefon) && t.Telefon.Count(char.IsDigit) < 10)
                hatalar.Add("Telefon numarası en az 10 rakam içermelidir.");
        }
    }
}
