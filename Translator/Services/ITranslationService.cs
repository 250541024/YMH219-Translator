using System.Threading;
using System.Threading.Tasks;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri servisi sözleşmesi. Form yalnızca bu arayüzü bilir; başka bir API'ye geçmek için
    /// yeni bir sınıf yazmak yeterlidir (ör. anahtar gerektiren bir servis).
    /// </summary>
    public interface ITranslationService
    {
        /// <summary>Servisin adı (arayüzde ve README'de gösterilir).</summary>
        string Name { get; }

        /// <summary>Tek istekte çevrilebilecek en fazla karakter sayısı.</summary>
        int MaxTextLength { get; }

        /// <exception cref="InvalidInputException">Metin boş/çok uzun veya diller aynı.</exception>
        /// <exception cref="ConnectionException">Servise ulaşılamadı veya zaman aşımı.</exception>
        /// <exception cref="ServiceException">Servis hata döndürdü veya cevap çözümlenemedi.</exception>
        /// <exception cref="System.OperationCanceledException">Kullanıcı isteği iptal etti.</exception>
        Task<TranslationResult> TranslateAsync(string text, Language source, Language target, CancellationToken token = default);
    }
}
