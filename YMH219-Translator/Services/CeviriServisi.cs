using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services
{
    /// <summary>
    /// MyMemory çeviri API'si ile yapılan bütün iletişimi kapsülleyen servis sınıfı.
    /// Form; isteğin nasıl gönderildiğini ve JSON'un nasıl çözüldüğünü bilmez,
    /// yalnızca CevirAsync metodunu çağırır.
    /// </summary>
    public class CeviriServisi
    {
        // MyMemory: ücretsiz ve API anahtarı gerektirmeyen çeviri servisi.
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";

        /// <summary>MyMemory'nin tek istekte kabul ettiği en uzun metin.</summary>
        public const int MaksimumKarakter = 500;

        // HttpClient her istekte yeniden oluşturulmaz; tek örnek bütün istekler için kullanılır.
        private static readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        // "responseStatus" alanı bazen "403" gibi metin olarak geldiği için
        // sayıların metinden de okunmasına izin veriyoruz.
        private static readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        /// <summary>Uygulamada seçilebilecek hazır dil listesi.</summary>
        public static IReadOnlyList<Dil> Diller { get; } = new List<Dil>
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("ja", "Japonca"),
            new Dil("zh-CN", "Çince")
        };

        /// <summary>
        /// Metni kaynak dilden hedef dile asenkron olarak çevirir.
        /// </summary>
        /// <exception cref="CeviriHatasi">Girdi hatalıysa, servise ulaşılamazsa veya servis hata döndürürse.</exception>
        public async Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu)
        {
            // 1) Girdi kontrolleri: hatalı istekler servise hiç gönderilmez.
            metin = metin.Trim();
            if (metin.Length == 0)
                throw new CeviriHatasi("Lütfen çevrilecek metni yazın.");
            if (metin.Length > MaksimumKarakter)
                throw new CeviriHatasi($"Metin en fazla {MaksimumKarakter} karakter olabilir (şu an {metin.Length} karakter).");
            if (kaynakDilKodu == hedefDilKodu)
                throw new CeviriHatasi("Kaynak dil ile hedef dil aynı olamaz.\nLütfen farklı iki dil seçin.");

            // 2) İstek adresi: metin ve dil çifti URL'ye uygun biçimde kodlanır (ör. boşluk -> %20).
            string adres = ApiAdresi
                + "?q=" + Uri.EscapeDataString(metin)
                + "&langpair=" + Uri.EscapeDataString(kaynakDilKodu + "|" + hedefDilKodu);

            // 3) İstek asenkron gönderilir: await beklerken arayüz donmaz.
            string json;
            try
            {
                using HttpResponseMessage cevap = await httpClient.GetAsync(adres);
                if (!cevap.IsSuccessStatusCode)
                    throw new CeviriHatasi($"Çeviri servisi bir hata döndürdü (HTTP {(int)cevap.StatusCode}).\nLütfen daha sonra tekrar deneyin.");

                json = await cevap.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi("Çeviri servisine bağlanılamadı.\nİnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new CeviriHatasi("Çeviri servisi zamanında cevap vermedi (zaman aşımı).\nLütfen biraz sonra tekrar deneyin.", ex);
            }

            // 4) JSON cevabı System.Text.Json ile nesneye dönüştürülür.
            MyMemoryCevap? sonuc;
            try
            {
                sonuc = JsonSerializer.Deserialize<MyMemoryCevap>(json, jsonAyarlari);
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi("Çeviri servisinden gelen cevap okunamadı.", ex);
            }

            // 5) Servisin kendi bildirdiği hatalar kontrol edilir.
            if (sonuc == null)
                throw new CeviriHatasi("Çeviri servisinden boş cevap geldi.");
            if (sonuc.QuotaFinished == true)
                throw new CeviriHatasi("Bugünkü ücretsiz çeviri hakkı doldu.\nLütfen yarın tekrar deneyin.");

            string? ceviri = sonuc.ResponseData?.TranslatedText;
            if (sonuc.ResponseStatus != 200)
                throw new CeviriHatasi($"Çeviri servisi isteği işleyemedi (kod {sonuc.ResponseStatus}).\nServis mesajı: {ceviri}");
            if (string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasi("Çeviri servisi bu metin için bir sonuç döndürmedi.");

            // Servis bazı karakterleri HTML biçiminde gönderebilir (ör. &#39; -> ').
            return WebUtility.HtmlDecode(ceviri);
        }
    }
}
