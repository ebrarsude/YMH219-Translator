using System.Text.Json.Serialization;

namespace YMH219_Translator.Models
{
    /// <summary>
    /// MyMemory API'sinin döndürdüğü JSON cevabının bu uygulamada kullanılan kısmı.
    /// Örnek cevap (kısaltılmış):
    /// {
    ///   "responseData": { "translatedText": "Hello world", "match": 0.99 },
    ///   "quotaFinished": false,
    ///   "responseStatus": 200,
    ///   "matches": [ ... ]
    /// }
    /// Sınıfta karşılığı olmayan alanlar (matches vb.) çözümleme sırasında yok sayılır.
    /// </summary>
    public class MyMemoryCevap
    {
        [JsonPropertyName("responseData")]
        public CeviriVerisi? ResponseData { get; set; }

        // Servis bu alanı bazen sayı (200), bazen metin ("403") olarak gönderir.
        // CeviriServisi'ndeki JSON ayarı iki durumu da okuyabilecek şekildedir.
        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; set; }

        [JsonPropertyName("quotaFinished")]
        public bool? QuotaFinished { get; set; }
    }

    /// <summary>
    /// "responseData" nesnesi: çevrilmiş metni taşır.
    /// </summary>
    public class CeviriVerisi
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }
}
