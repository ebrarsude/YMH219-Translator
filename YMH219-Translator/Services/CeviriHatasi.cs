namespace YMH219_Translator.Services
{
    /// <summary>
    /// Çeviri sırasında oluşan ve kullanıcıya gösterilebilecek (anlaşılır) hataları temsil eder.
    /// CeviriServisi teknik hataları (ağ, zaman aşımı, JSON) yakalayıp bu türe dönüştürür;
    /// form da yalnızca Message özelliğini kullanıcıya gösterir.
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj)
        {
        }

        public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
