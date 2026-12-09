using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Geçmişi kullanıcının seçtiği dosyaya kaydeder. Uzantı .csv ise tablo (Türkçe Excel için
    /// ";" ayraçlı, BOM'lu UTF-8), değilse okunabilir düz metin yazılır.
    /// </summary>
    public static class HistoryExporter
    {
        public const string FileFilter = "Metin dosyası (*.txt)|*.txt|CSV dosyası, Excel (*.csv)|*.csv";

        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        public static string SuggestFileName(DateTime time) => "ceviri-gecmisi_" + time.ToString("yyyyMMdd_HHmm") + ".txt";

        /// <exception cref="HistoryFileException">Dosya yazılamadı.</exception>
        public static void Export(IReadOnlyList<HistoryEntry> entries, string path)
        {
            bool csv = string.Equals(Path.GetExtension(path), ".csv", StringComparison.OrdinalIgnoreCase);
            string content = csv ? BuildCsv(entries) : BuildText(entries);
            try
            {
                File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
            {
                throw new HistoryFileException("Geçmiş dosyaya kaydedilemedi:\n" + path + "\n" + ex.Message, ex);
            }
        }

        public static string BuildText(IReadOnlyList<HistoryEntry> entries)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Çeviri Geçmişi (" + entries.Count + " kayıt, " + DateTime.Now.ToString("dd.MM.yyyy HH:mm", Turkish) + ")");
            sb.AppendLine(new string('=', 60));
            foreach (HistoryEntry e in entries)
            {
                sb.AppendLine();
                sb.AppendLine(e.Time.ToString("dd.MM.yyyy HH:mm", Turkish) + "   " +
                              LanguageName(e.Source, e.SourceCode) + " → " + LanguageName(e.Target, e.TargetCode));
                sb.AppendLine("  Metin : " + OneLine(e.SourceText));
                sb.AppendLine("  Çeviri: " + OneLine(e.TranslatedText));
            }
            return sb.ToString();
        }

        public static string BuildCsv(IReadOnlyList<HistoryEntry> entries)
        {
            var sb = new StringBuilder();
            AppendRow(sb, "Tarih", "Kaynak Dil", "Hedef Dil", "Metin", "Çeviri", "Eşleşme (%)");
            foreach (HistoryEntry e in entries)
            {
                AppendRow(sb,
                    e.Time.ToString("dd.MM.yyyy HH:mm:ss", Turkish),
                    LanguageName(e.Source, e.SourceCode),
                    LanguageName(e.Target, e.TargetCode),
                    e.SourceText,
                    e.TranslatedText,
                    e.MatchQuality.HasValue ? (e.MatchQuality.Value * 100).ToString("0", Turkish) : "");
            }
            return sb.ToString();
        }

        private static string LanguageName(Language language, string code) => language?.Name ?? code;

        private static string OneLine(string text) => (text ?? "").Replace("\r\n", " ").Replace('\n', ' ');

        private static void AppendRow(StringBuilder sb, params string[] fields)
        {
            sb.Append(string.Join(";", fields.Select(Escape)));
            sb.Append("\r\n");
        }

        /// <summary>Ayraç, tırnak veya satır sonu içeren alan tırnak içine alınır; içteki tırnaklar ikilenir.</summary>
        private static string Escape(string field)
        {
            field ??= "";
            if (field.IndexOfAny(new[] { ';', '"', '\r', '\n' }) < 0) return field;
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        }
    }
}
