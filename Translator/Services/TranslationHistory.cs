using System;
using System.Collections.Generic;
using System.Linq;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Bellekteki çeviri geçmişi: en yeni kayıt başta. Aynı metin aynı dillere yeniden çevrilirse
    /// eski kayıt silinip yenisi başa eklenir. Liste değişince Changed olayı tetiklenir.
    /// Dosyaya yazma/okuma bu sınıfın değil HistoryStore'un işidir.
    /// </summary>
    public sealed class TranslationHistory
    {
        public const int MaxEntries = 200;

        private readonly List<HistoryEntry> entries = new List<HistoryEntry>();

        public event EventHandler Changed;

        public IReadOnlyList<HistoryEntry> Entries => entries;

        public int Count => entries.Count;

        public HistoryEntry Add(TranslationResult result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));

            HistoryEntry entry = HistoryEntry.FromResult(result);
            entries.RemoveAll(e => e.IsSameRequest(entry));
            entries.Insert(0, entry);
            TrimToLimit();
            OnChanged();
            return entry;
        }

        /// <summary>Dosyadan okunan kayıtlarla listeyi değiştirir (geçersiz kayıtlar atlanır).</summary>
        public void ReplaceAll(IEnumerable<HistoryEntry> loaded)
        {
            entries.Clear();
            if (loaded != null)
                entries.AddRange(loaded.Where(e => e != null && e.IsValid).OrderByDescending(e => e.Time));
            TrimToLimit();
            OnChanged();
        }

        public void Clear()
        {
            if (entries.Count == 0) return;
            entries.Clear();
            OnChanged();
        }

        private void TrimToLimit()
        {
            if (entries.Count > MaxEntries)
                entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
        }

        private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);
    }
}
