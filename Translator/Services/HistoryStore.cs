using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>Geçmiş dosyası okunamadı veya yazılamadı.</summary>
    public class HistoryFileException : Exception
    {
        public HistoryFileException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>
    /// Çeviri geçmişini JSON dosyasında saklar; uygulama kapanıp açılınca geçmiş kaybolmaz.
    /// Varsayılan konum: %LOCALAPPDATA%\YMH219-Translator\gecmis.json (depoya girmez).
    /// </summary>
    public sealed class HistoryStore
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            // Türkçe karakterler ş gibi kaçış dizisi yerine okunur halde yazılsın
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public HistoryStore(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Dosya yolu boş olamaz.", nameof(path));
            FilePath = path;
        }

        public static string DefaultPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-Translator", "gecmis.json");

        public string FilePath { get; }

        /// <summary>Dosya yoksa boş liste döndürür.</summary>
        /// <exception cref="HistoryFileException">Dosya okunamadı veya JSON bozuk.</exception>
        public List<HistoryEntry> Load()
        {
            if (!File.Exists(FilePath)) return new List<HistoryEntry>();
            try
            {
                string json = File.ReadAllText(FilePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<List<HistoryEntry>>(json, JsonOptions) ?? new List<HistoryEntry>();
            }
            catch (JsonException ex)
            {
                throw new HistoryFileException("Geçmiş dosyası bozuk, okunamadı:\n" + FilePath, ex);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new HistoryFileException("Geçmiş dosyası okunamadı:\n" + FilePath + "\n" + ex.Message, ex);
            }
        }

        /// <summary>
        /// Önce geçici dosyaya yazar, sonra asıl dosyanın yerine koyar; yazma yarıda kalırsa
        /// eski geçmiş bozulmaz.
        /// </summary>
        /// <exception cref="HistoryFileException">Dosya yazılamadı.</exception>
        public void Save(IEnumerable<HistoryEntry> entries)
        {
            string temp = FilePath + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(temp, JsonSerializer.Serialize(entries, JsonOptions), new UTF8Encoding(false));
                File.Move(temp, FilePath, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new HistoryFileException("Geçmiş kaydedilemedi:\n" + FilePath + "\n" + ex.Message, ex);
            }
        }

        /// <summary>
        /// Bozuk dosyayı silmek yerine yanına "gecmis.bozuk-...json" adıyla taşır,
        /// böylece yeni geçmiş başlarken eski içerik kaybolmaz. Taşınan dosyanın yolunu döndürür.
        /// </summary>
        public string MoveAsideCorruptFile()
        {
            if (!File.Exists(FilePath)) return null;
            string target = Path.Combine(Path.GetDirectoryName(FilePath),
                "gecmis.bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");
            try
            {
                File.Move(FilePath, target);
                return target;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
