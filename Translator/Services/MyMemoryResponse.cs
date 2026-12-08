using System.Text.Json.Serialization;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory API'sinin JSON cevabı (yalnızca kullanılan alanlar). Örnek:
    /// <code>{"responseData":{"translatedText":"Hello world","match":0.99},"quotaFinished":false,
    /// "responseDetails":"","responseStatus":200, "matches":[...]}</code>
    /// Hata durumunda da HTTP 200 dönebilir; o zaman responseStatus 403/429 gibi bir değerdir
    /// (bazen sayı, bazen metin: "403") ve hata mesajı translatedText/responseDetails içindedir.
    /// </summary>
    internal sealed class MyMemoryResponse
    {
        [JsonPropertyName("responseData")]
        public MyMemoryResponseData ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public int? ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string ResponseDetails { get; set; }

        [JsonPropertyName("quotaFinished")]
        public bool? QuotaFinished { get; set; }
    }

    internal sealed class MyMemoryResponseData
    {
        [JsonPropertyName("translatedText")]
        public string TranslatedText { get; set; }

        /// <summary>Çevirinin bellekteki kayıtla eşleşme oranı (0-1).</summary>
        [JsonPropertyName("match")]
        public double? Match { get; set; }
    }
}
