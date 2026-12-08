using System;
using System.Collections.Generic;
using System.Linq;

namespace Translator.Models
{
    /// <summary>
    /// Bir dil: kullanıcıya gösterilen Türkçe adı ve API'ye gönderilen ISO kodu (ör. "tr", "zh-CN").
    /// </summary>
    public sealed class Language
    {
        public Language(string code, string name)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Dil kodu boş olamaz.", nameof(code));
            Code = code;
            Name = name;
        }

        public string Code { get; }
        public string Name { get; }

        public static readonly Language Turkish = new Language("tr", "Türkçe");
        public static readonly Language English = new Language("en", "İngilizce");

        /// <summary>Arayüzdeki hazır dil listesi (menü). Türkçe ve İngilizce başta, diğerleri alfabetik.</summary>
        public static IReadOnlyList<Language> All { get; } = new[]
        {
            Turkish,
            English,
            new Language("de", "Almanca"),
            new Language("ar", "Arapça"),
            new Language("az", "Azerbaycan Türkçesi"),
            new Language("zh-CN", "Çince (Basitleştirilmiş)"),
            new Language("nl", "Felemenkçe"),
            new Language("fr", "Fransızca"),
            new Language("es", "İspanyolca"),
            new Language("it", "İtalyanca"),
            new Language("ja", "Japonca"),
            new Language("ko", "Korece"),
            new Language("pt", "Portekizce"),
            new Language("ru", "Rusça"),
            new Language("el", "Yunanca"),
        };

        /// <summary>Koda göre dil bulur (büyük/küçük harf duyarsız); yoksa null.</summary>
        public static Language FromCode(string code) =>
            All.FirstOrDefault(l => string.Equals(l.Code, code, StringComparison.OrdinalIgnoreCase));

        // ComboBox öğeyi bu metinle gösterir
        public override string ToString() => Name;

        public override bool Equals(object obj) =>
            obj is Language other && string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);
    }
}
