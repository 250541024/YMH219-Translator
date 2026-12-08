using System;

namespace Translator.Models
{
    /// <summary>Başarılı bir çevirinin sonucu.</summary>
    public sealed class TranslationResult
    {
        public TranslationResult(string sourceText, string translatedText, Language source, Language target,
                                 double? matchQuality, TimeSpan duration, DateTime time)
        {
            SourceText = sourceText;
            TranslatedText = translatedText;
            Source = source;
            Target = target;
            MatchQuality = matchQuality;
            Duration = duration;
            Time = time;
        }

        public string SourceText { get; }
        public string TranslatedText { get; }
        public Language Source { get; }
        public Language Target { get; }

        /// <summary>Servisin verdiği eşleşme kalitesi (0-1). Servis bildirmezse null.</summary>
        public double? MatchQuality { get; }

        /// <summary>İsteğin sürdüğü zaman.</summary>
        public TimeSpan Duration { get; }

        /// <summary>Çevirinin yapıldığı an.</summary>
        public DateTime Time { get; }
    }
}
