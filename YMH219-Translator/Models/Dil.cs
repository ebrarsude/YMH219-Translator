namespace YMH219_Translator.Models
{
    /// <summary>
    /// Kaynak/hedef dil seçim kutularında (ComboBox) listelenen bir dili temsil eder.
    /// </summary>
    public class Dil
    {
        /// <summary>API'ye gönderilen dil kodu (ör. "tr", "en").</summary>
        public string Kod { get; }

        /// <summary>Kullanıcıya gösterilen dil adı (ör. "Türkçe").</summary>
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        // ComboBox, listedeki nesneyi ekranda gösterirken ToString() sonucunu kullanır.
        public override string ToString()
        {
            return Ad;
        }
    }
}
