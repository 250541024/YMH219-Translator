using System;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>Metin okunamadı: o dil için yüklü ses yok veya ses motoru çalışmıyor. Mesajlar Türkçedir.</summary>
    public class SpeechException : Exception
    {
        public SpeechException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>Metni sesli okuyan servisin sözleşmesi.</summary>
    public interface ISpeechService
    {
        /// <summary>Okuma sürüyor mu?</summary>
        bool IsSpeaking { get; }

        /// <summary>
        /// Metni verilen dilin sesiyle okumaya başlar ve beklemeden döner. Süren okuma varsa kesilir.
        /// Kullanılan sesin adını döndürür.
        /// </summary>
        /// <exception cref="SpeechException">O dilde ses yok veya ses motoru hata verdi.</exception>
        string Speak(string text, Language language);

        /// <summary>Süren okumayı durdurur; okuma yoksa bir şey yapmaz.</summary>
        void Stop();
    }
}
