using System;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri sırasında kullanıcıya gösterilebilecek hataların temel sınıfı. Mesajlar Türkçedir.
    /// Form tek bir catch ile tüm türleri yakalayabilir.
    /// </summary>
    public class TranslationException : Exception
    {
        public TranslationException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>Kullanıcının girdisi geçersiz: boş metin, çok uzun metin, aynı kaynak/hedef dil.</summary>
    public class InvalidInputException : TranslationException
    {
        public InvalidInputException(string message) : base(message) { }
    }

    /// <summary>Servise ulaşılamadı: internet yok, DNS hatası, zaman aşımı.</summary>
    public class ConnectionException : TranslationException
    {
        public ConnectionException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>Servis cevap verdi ama çeviri yapamadı: hata kodu, günlük kota doldu, beklenmeyen JSON.</summary>
    public class ServiceException : TranslationException
    {
        public ServiceException(string message, int? statusCode = null, Exception inner = null) : base(message, inner)
        {
            StatusCode = statusCode;
        }

        /// <summary>HTTP veya servisin kendi durum kodu (biliniyorsa).</summary>
        public int? StatusCode { get; }
    }
}
