using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory (https://mymemory.translated.net) ücretsiz ve anahtarsız çeviri API'si ile çeviri yapar.
    /// Föydeki "CeviriServisi": HTTP isteği, JSON çözümleme ve hata yönetimi bu sınıfta kapsüllenir.
    /// </summary>
    public sealed class MyMemoryTranslationService : ITranslationService
    {
        private const string Endpoint = "https://api.mymemory.translated.net/get";

        // HttpClient her istekte yeniden oluşturulmaz; tek örnek bağlantıları yeniden kullanır
        private static readonly HttpClient SharedClient = CreateClient();

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            // responseStatus bazen 200, bazen "403" (metin) olarak gelir
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        private readonly HttpClient client;

        public MyMemoryTranslationService() : this(SharedClient) { }

        /// <summary>Farklı ayarlı bir HttpClient vermek için (ör. kısa zaman aşımı).</summary>
        public MyMemoryTranslationService(HttpClient client)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public string Name => "MyMemory (ücretsiz, anahtarsız)";

        public int MaxTextLength => 500;

        public async Task<TranslationResult> TranslateAsync(string text, Language source, Language target, CancellationToken token = default)
        {
            text = Validate(text, source, target);

            if (!NetworkInterface.GetIsNetworkAvailable())
                throw new ConnectionException("İnternet bağlantısı yok.\n\nÇeviri için internet gerekir. Bağlantınızı kontrol edip tekrar deneyin.");

            string url = Endpoint + "?q=" + Uri.EscapeDataString(text) +
                         "&langpair=" + Uri.EscapeDataString(source.Code + "|" + target.Code);

            var watch = Stopwatch.StartNew();
            string json;
            HttpStatusCode httpStatus;
            try
            {
                using (HttpResponseMessage response = await client.GetAsync(url, token).ConfigureAwait(false))
                {
                    httpStatus = response.StatusCode;
                    json = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
                }
            }
            catch (TaskCanceledException ex) when (!token.IsCancellationRequested)
            {
                // Kullanıcı iptal etmediyse bu, HttpClient.Timeout süresinin dolmasıdır
                throw new ConnectionException("Çeviri servisi " + client.Timeout.TotalSeconds.ToString("0") +
                                              " saniye içinde cevap vermedi (zaman aşımı).\n\nBiraz sonra tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ConnectionException("Çeviri servisine ulaşılamadı.\n\nİnternet bağlantınızı kontrol edin.\n(Ayrıntı: " + ex.Message + ")", ex);
            }
            watch.Stop();

            if (httpStatus == HttpStatusCode.TooManyRequests)
                throw QuotaException();
            if (!IsSuccess(httpStatus))
                throw new ServiceException("Çeviri servisi hata döndürdü (HTTP " + (int)httpStatus + ").\n\nBiraz sonra tekrar deneyin.", (int)httpStatus);

            MyMemoryResponse parsed = Parse(json);
            int status = parsed.ResponseStatus ?? 200;
            string translated = parsed.ResponseData?.TranslatedText;

            if (status == 429 || parsed.QuotaFinished == true)
                throw QuotaException();
            if (status != 200)
            {
                string details = !string.IsNullOrWhiteSpace(parsed.ResponseDetails) ? parsed.ResponseDetails : translated;
                throw new ServiceException("Çeviri servisi isteği kabul etmedi (kod " + status + ").\n\nServisin mesajı: " + details, status);
            }
            if (string.IsNullOrWhiteSpace(translated))
                throw new ServiceException("Çeviri servisi boş bir cevap döndürdü.");

            // Servis bazı karakterleri HTML biçiminde döndürebilir (&#39; → ')
            translated = WebUtility.HtmlDecode(translated).Trim();

            return new TranslationResult(text, translated, source, target, parsed.ResponseData.Match, watch.Elapsed, DateTime.Now);
        }

        /// <summary>Girdiyi denetler ve kırpılmış metni döndürür.</summary>
        private string Validate(string text, Language source, Language target)
        {
            if (source == null || target == null)
                throw new InvalidInputException("Kaynak ve hedef dili seçin.");
            if (source.Equals(target))
                throw new InvalidInputException("Kaynak ve hedef dil aynı (" + source.Name + "). Farklı iki dil seçin.");

            text = (text ?? "").Trim();
            if (text.Length == 0)
                throw new InvalidInputException("Çevrilecek bir metin yazın.");
            if (text.Length > MaxTextLength)
                throw new InvalidInputException("Metin çok uzun: " + text.Length + " karakter. Servis tek seferde en fazla " +
                                                MaxTextLength + " karakter çevirebilir.");
            return text;
        }

        private static MyMemoryResponse Parse(string json)
        {
            try
            {
                MyMemoryResponse parsed = JsonSerializer.Deserialize<MyMemoryResponse>(json, JsonOptions);
                if (parsed == null) throw new JsonException("Boş cevap");
                return parsed;
            }
            catch (JsonException ex)
            {
                throw new ServiceException("Çeviri servisinden beklenmeyen bir cevap geldi (JSON çözümlenemedi).", inner: ex);
            }
        }

        private static ServiceException QuotaException() =>
            new ServiceException("Çeviri servisinin günlük ücretsiz kullanım sınırı doldu.\n\nYarın tekrar deneyin.", 429);

        private static bool IsSuccess(HttpStatusCode code) => (int)code >= 200 && (int)code < 300;

        private static HttpClient CreateClient()
        {
            var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
            return http;
        }
    }
}
