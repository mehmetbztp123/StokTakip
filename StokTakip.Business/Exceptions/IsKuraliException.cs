namespace StokTakip.Business.Exceptions
{
    /// <summary>
    /// İş kuralı ihlallerinde fırlatılan özel istisna.
    /// Arayüz bu istisnayı yakalayıp kullanıcıya anlamlı mesaj gösterir.
    /// </summary>
    public class IsKuraliException : Exception
    {
        public IReadOnlyList<string> Hatalar { get; }

        public IsKuraliException(string mesaj) : base(mesaj)
        {
            Hatalar = new List<string> { mesaj };
        }

        public IsKuraliException(IEnumerable<string> hatalar)
            : base(string.Join(Environment.NewLine, hatalar))
        {
            Hatalar = hatalar.ToList();
        }
    }
}
