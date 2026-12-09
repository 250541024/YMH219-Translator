using System;
using System.Text.Json.Serialization;

namespace Translator.Models
{
    /// <summary>
    /// Çeviri geçmişindeki bir kayıt. JSON dosyasına yazılıp okunabilmesi için
    /// diller nesne olarak değil, kodlarıyla ("tr", "en") saklanır.
    /// </summary>
    public sealed class HistoryEntry
    {
        public DateTime Time { get; set; }
        public string SourceCode { get; set; }
        public string TargetCode { get; set; }
        public string SourceText { get; set; }
        public string TranslatedText { get; set; }
        public double? MatchQuality { get; set; }

        public static HistoryEntry FromResult(TranslationResult result) => new HistoryEntry
        {
            Time = result.Time,
            SourceCode = result.Source.Code,
            TargetCode = result.Target.Code,
            SourceText = result.SourceText,
            TranslatedText = result.TranslatedText,
            MatchQuality = result.MatchQuality
        };

        /// <summary>Kayıttaki dil listede yoksa (eski veya elle düzenlenmiş dosya) null.</summary>
        [JsonIgnore]
        public Language Source => Language.FromCode(SourceCode);
        [JsonIgnore]
        public Language Target => Language.FromCode(TargetCode);

        /// <summary>Arayüzde gösterilecek kısa dil çifti, ör. "TR → EN".</summary>
        [JsonIgnore]
        public string LanguagePair => (SourceCode ?? "?").ToUpperInvariant() + " → " + (TargetCode ?? "?").ToUpperInvariant();

        /// <summary>Aynı metnin aynı dillere çevirisi mi? (Geçmişte tekrar eden kayıt tutulmaz.)</summary>
        public bool IsSameRequest(HistoryEntry other) =>
            other != null &&
            string.Equals(SourceCode, other.SourceCode, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(TargetCode, other.TargetCode, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(SourceText, other.SourceText, StringComparison.Ordinal);

        /// <summary>Kayıt kullanılabilir mi? (Bozuk dosyadan gelen eksik kayıtlar atlanır.)</summary>
        [JsonIgnore]
        public bool IsValid =>
            !string.IsNullOrWhiteSpace(SourceCode) && !string.IsNullOrWhiteSpace(TargetCode) &&
            !string.IsNullOrEmpty(SourceText) && TranslatedText != null;
    }
}
