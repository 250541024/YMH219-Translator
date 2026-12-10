using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Translator.Models;
using Translator.Services;

namespace Translator
{
    /// <summary>
    /// Ana pencere. Kullanıcı kaynak/hedef dili seçer, metni yazar ve "Çevir"e basar.
    /// Çeviri ITranslationService üzerinden asenkron yapılır; istek sürerken arayüz donmaz
    /// ve istek iptal edilebilir. Form HTTP/JSON ayrıntılarını bilmez.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color ReadyColor = Color.FromArgb(22, 163, 74);
        private static readonly Color BusyColor = Color.FromArgb(217, 119, 6);
        private static readonly Color ErrorColor = Color.FromArgb(220, 38, 38);
        private static readonly Color CountColor = Color.FromArgb(100, 116, 139);

        private readonly ITranslationService service;
        private readonly TranslationHistory history = new TranslationHistory();
        private readonly HistoryStore historyStore;
        private readonly ISpeechService speech;
        private CancellationTokenSource cancellation;

        // Ekrandaki çevirinin dili. Çeviriden sonra hedef dil kutusu değiştirilse bile metin doğru sesle okunur.
        private Language translatedLanguage;

        public MainForm() : this(new MyMemoryTranslationService(), new HistoryStore(HistoryStore.DefaultPath), new SapiSpeechService()) { }

        public MainForm(ITranslationService service, HistoryStore historyStore, ISpeechService speech)
        {
            this.service = service ?? throw new ArgumentNullException(nameof(service));
            this.historyStore = historyStore ?? throw new ArgumentNullException(nameof(historyStore));
            this.speech = speech ?? throw new ArgumentNullException(nameof(speech));
            InitializeComponent();
            history.Changed += (s, e) => RefreshHistoryList();

            lblSubtitle.Text = "Yazdığınız metni seçtiğiniz dile çevirir.  Servis: " + service.Name;
            txtSource.MaxLength = service.MaxTextLength;
            toolTip.SetToolTip(btnSwap, "Dilleri değiştir");
            toolTip.SetToolTip(btnTranslate, "Çevir (Ctrl+Enter)");

            // Hazır dil listesi: iki ComboBox aynı listeyi gösterir
            foreach (Language language in Language.All)
            {
                cmbSource.Items.Add(language);
                cmbTarget.Items.Add(language);
            }
            cmbSource.SelectedItem = Language.Turkish;
            cmbTarget.SelectedItem = Language.English;

            UpdateCount();
            RefreshHistoryList();
            SetStatus("●  HAZIR", ReadyColor);
        }

        private bool IsBusy => cancellation != null;

        private Language SourceLanguage => cmbSource.SelectedItem as Language;
        private Language TargetLanguage => cmbTarget.SelectedItem as Language;

        // ---------------------------------------------------------------
        //  Çeviri
        // ---------------------------------------------------------------

        private async void BtnTranslate_Click(object sender, EventArgs e)
        {
            // İstek sürerken aynı düğme "İptal" olarak çalışır
            if (IsBusy)
            {
                cancellation.Cancel();
                return;
            }
            await TranslateAsync();
        }

        private async Task TranslateAsync()
        {
            cancellation = new CancellationTokenSource();
            SetBusy(true);

            // Hata mesajı, arayüz "meşgul" durumundan çıktıktan sonra gösterilir;
            // yoksa mesaj kutusunun arkasında "İptal" düğmesi ve dönen çubuk kalır.
            string errorMessage = null, errorTitle = null;
            MessageBoxIcon errorIcon = MessageBoxIcon.Warning;
            try
            {
                TranslationResult result = await service.TranslateAsync(txtSource.Text, SourceLanguage, TargetLanguage, cancellation.Token);
                ShowResult(result);
            }
            catch (OperationCanceledException)
            {
                SetStatus("●  HAZIR", ReadyColor);
                tsslStatus.Text = "Çeviri iptal edildi.";
            }
            catch (InvalidInputException ex)
            {
                // Girdi hatası: servis hiç çağrılmadı, durum göstergesi "hazır" kalır
                SetStatus("●  HAZIR", ReadyColor);
                tsslStatus.Text = FirstLine(ex.Message);
                (errorMessage, errorTitle, errorIcon) = (ex.Message, "Eksik veya hatalı girdi", MessageBoxIcon.Information);
            }
            catch (ConnectionException ex)
            {
                SetStatus("●  BAĞLANTI YOK", ErrorColor);
                tsslStatus.Text = "Bağlantı hatası: " + FirstLine(ex.Message);
                (errorMessage, errorTitle) = (ex.Message, "Bağlantı hatası");
            }
            catch (ServiceException ex)
            {
                SetStatus("●  SERVİS HATASI", ErrorColor);
                tsslStatus.Text = "Servis hatası: " + FirstLine(ex.Message);
                (errorMessage, errorTitle) = (ex.Message, "Çeviri servisi hatası");
            }
            catch (Exception ex)
            {
                // Beklenmeyen bir hata da uygulamayı kapatmasın
                SetStatus("●  HATA", ErrorColor);
                tsslStatus.Text = "Beklenmeyen hata: " + ex.Message;
                (errorMessage, errorTitle, errorIcon) = ("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxIcon.Error);
            }
            finally
            {
                cancellation.Dispose();
                cancellation = null;
                SetBusy(false);
            }

            if (errorMessage != null)
            {
                ShowError(errorMessage, errorTitle, errorIcon);
                txtSource.Focus();
            }
        }

        private void ShowResult(TranslationResult result)
        {
            txtTarget.Text = result.TranslatedText;
            translatedLanguage = result.Target;
            lblMatch.Text = result.MatchQuality.HasValue
                ? "Eşleşme kalitesi: %" + (result.MatchQuality.Value * 100).ToString("0")
                : "";
            SetStatus("●  HAZIR", ReadyColor);
            tsslStatus.Text = result.Source.Name + " → " + result.Target.Name + " çevrildi (" +
                              result.Duration.TotalSeconds.ToString("0.00") + " sn).";

            history.Add(result);
            SaveHistory();
        }

        /// <summary>İstek sürerken düğmeleri ve göstergeleri ayarlar; arayüz kullanılabilir kalır.</summary>
        private void SetBusy(bool busy)
        {
            btnTranslate.Text = busy ? "İptal" : "Çevir";
            btnTranslate.BackColor = busy ? BusyColor : Color.FromArgb(37, 99, 235);
            barBusy.Visible = busy;
            cmbSource.Enabled = cmbTarget.Enabled = btnSwap.Enabled = !busy;
            txtSource.ReadOnly = busy;
            if (busy)
            {
                SetStatus("●  ÇEVRİLİYOR…", BusyColor);
                tsslStatus.Text = "Çeviri servisine istek gönderildi, cevap bekleniyor…";
                txtTarget.Clear();
                lblMatch.Text = "";
            }
        }

        // ---------------------------------------------------------------
        //  Çeviri geçmişi
        // ---------------------------------------------------------------

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                history.ReplaceAll(historyStore.Load());
                if (history.Count > 0)
                    tsslStatus.Text = "Önceki oturumlardan " + history.Count + " çeviri yüklendi.";
            }
            catch (HistoryFileException ex)
            {
                // Bozuk geçmiş dosyası uygulamayı durdurmasın: dosya kenara alınır, boş geçmişle devam edilir
                string movedTo = historyStore.MoveAsideCorruptFile();
                history.Clear();
                ShowError(ex.Message + "\n\nYeni, boş bir geçmişle devam ediliyor." +
                          (movedTo != null ? "\nEski dosya şuraya taşındı:\n" + movedTo : ""),
                          "Geçmiş okunamadı", MessageBoxIcon.Warning);
            }
        }

        /// <summary>Her çeviriden sonra geçmiş dosyaya yazılır; yazılamazsa yalnızca durum çubuğunda bildirilir.</summary>
        private void SaveHistory()
        {
            try
            {
                historyStore.Save(history.Entries);
            }
            catch (HistoryFileException ex)
            {
                tsslStatus.Text = "Uyarı: " + FirstLine(ex.Message) + " (geçmiş yalnızca bu oturumda tutulacak)";
            }
        }

        private void RefreshHistoryList()
        {
            lvHistory.BeginUpdate();
            lvHistory.Items.Clear();
            foreach (HistoryEntry entry in history.Entries)
            {
                var item = new ListViewItem(entry.Time.ToString(entry.Time.Date == DateTime.Today ? "HH:mm" : "dd.MM"));
                item.SubItems.Add(entry.LanguagePair);
                item.SubItems.Add(OneLine(entry.SourceText));
                item.SubItems.Add(OneLine(entry.TranslatedText));
                item.ToolTipText = entry.SourceText + "\n→ " + entry.TranslatedText;
                item.Tag = entry;
                lvHistory.Items.Add(item);
            }
            lvHistory.EndUpdate();

            lblHistoryInfo.Text = history.Count == 0
                ? "Henüz çeviri yok. Yaptığınız çeviriler burada listelenir."
                : history.Count + " kayıt. Bir kaydı tekrar açmak için çift tıklayın.";
            btnExportHistory.Enabled = btnClearHistory.Enabled = history.Count > 0;
        }

        /// <summary>Geçmişteki kayda çift tıklanınca (veya Enter) metin, çeviri ve diller geri yüklenir.</summary>
        private void LvHistory_ItemActivate(object sender, EventArgs e)
        {
            if (IsBusy || lvHistory.SelectedItems.Count == 0) return;
            var entry = (HistoryEntry)lvHistory.SelectedItems[0].Tag;
            if (entry.Source == null || entry.Target == null)
            {
                tsslStatus.Text = "Bu kayıttaki dil artık listede yok: " + entry.LanguagePair;
                return;
            }

            cmbSource.SelectedItem = entry.Source;
            cmbTarget.SelectedItem = entry.Target;
            txtSource.Text = entry.SourceText;
            txtTarget.Text = entry.TranslatedText;
            translatedLanguage = entry.Target;
            lblMatch.Text = entry.MatchQuality.HasValue ? "Eşleşme kalitesi: %" + (entry.MatchQuality.Value * 100).ToString("0") : "";
            tsslStatus.Text = "Geçmişten açıldı: " + entry.Time.ToString("dd.MM.yyyy HH:mm") + "  " + entry.LanguagePair;
        }

        private void BtnExportHistory_Click(object sender, EventArgs e)
        {
            if (history.Count == 0) return;
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Çeviri geçmişini kaydet";
                dialog.Filter = HistoryExporter.FileFilter;
                dialog.FileName = HistoryExporter.SuggestFileName(DateTime.Now);
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    HistoryExporter.Export(history.Entries, dialog.FileName);
                    tsslStatus.Text = history.Count + " kayıt kaydedildi: " + dialog.FileName;
                }
                catch (HistoryFileException ex)
                {
                    ShowError(ex.Message, "Kaydedilemedi", MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnClearHistory_Click(object sender, EventArgs e)
        {
            if (history.Count == 0) return;
            DialogResult answer = MessageBox.Show(this,
                history.Count + " kayıtlık çeviri geçmişi silinsin mi?\nBu işlem geri alınamaz.",
                "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            history.Clear();
            SaveHistory();
            tsslStatus.Text = "Çeviri geçmişi temizlendi.";
        }

        private static string OneLine(string text) => (text ?? "").Replace("\r\n", " ").Replace('\n', ' ');

        // ---------------------------------------------------------------
        //  Sesli okuma
        // ---------------------------------------------------------------

        private void BtnSpeak_Click(object sender, EventArgs e)
        {
            // Okuma sürerken aynı düğme "Durdur" olarak çalışır
            if (tmrSpeech.Enabled)
            {
                StopSpeech();
                tsslStatus.Text = "Sesli okuma durduruldu.";
                return;
            }

            try
            {
                string voiceName = speech.Speak(txtTarget.Text, translatedLanguage);
                btnSpeak.Text = "Durdur";
                tmrSpeech.Start();
                tsslStatus.Text = "Okunuyor: " + voiceName;
            }
            catch (SpeechException ex)
            {
                tsslStatus.Text = FirstLine(ex.Message);
                ShowError(ex.Message, "Sesli okuma", MessageBoxIcon.Information);
            }
        }

        /// <summary>Okuma arka planda sürer; bitince düğme eski haline döner.</summary>
        private void TmrSpeech_Tick(object sender, EventArgs e)
        {
            if (speech.IsSpeaking) return;
            StopSpeech();
            tsslStatus.Text = "Sesli okuma bitti.";
        }

        private void StopSpeech()
        {
            tmrSpeech.Stop();
            speech.Stop();
            btnSpeak.Text = "Çeviriyi Sesli Oku";
        }

        /// <summary>Çeviri değişince veya silinince eski metnin okunması kesilir.</summary>
        private void TxtTarget_TextChanged(object sender, EventArgs e)
        {
            StopSpeech();
            btnSpeak.Enabled = txtTarget.TextLength > 0;
        }

        // ---------------------------------------------------------------
        //  Diğer kontroller
        // ---------------------------------------------------------------

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            Language source = SourceLanguage;
            cmbSource.SelectedItem = TargetLanguage;
            cmbTarget.SelectedItem = source;

            // Çeviri varsa onu yeni kaynak metin yap: tersine çeviri kolayca denensin
            if (txtTarget.TextLength > 0)
            {
                txtSource.Text = txtTarget.Text;
                txtTarget.Clear();
                lblMatch.Text = "";
            }
            tsslStatus.Text = "Diller değiştirildi: " + SourceLanguage.Name + " → " + TargetLanguage.Name;
        }

        private void Languages_Changed(object sender, EventArgs e)
        {
            // Aynı dil seçilirse kullanıcı hemen görsün (çevirmeye çalıştığında da uyarılır)
            bool same = SourceLanguage != null && SourceLanguage.Equals(TargetLanguage);
            lblTargetLang.Text = same ? "Hedef dil  (kaynak dille aynı!)" : "Hedef dil";
            lblTargetLang.ForeColor = same ? ErrorColor : Color.FromArgb(71, 85, 105);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtSource.Clear();
            txtTarget.Clear();
            lblMatch.Text = "";
            tsslStatus.Text = "Temizlendi.";
            txtSource.Focus();
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (txtTarget.TextLength == 0)
            {
                tsslStatus.Text = "Kopyalanacak çeviri yok.";
                return;
            }
            try
            {
                Clipboard.SetText(txtTarget.Text);
                tsslStatus.Text = "Çeviri panoya kopyalandı.";
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                // Pano başka bir uygulama tarafından kilitli olabilir
                tsslStatus.Text = "Pano şu anda kullanılamıyor, tekrar deneyin.";
            }
        }

        private void TxtSource_TextChanged(object sender, EventArgs e) => UpdateCount();

        private void UpdateCount()
        {
            int length = txtSource.TextLength;
            lblCount.Text = length + " / " + service.MaxTextLength;
            lblCount.ForeColor = length >= service.MaxTextLength * 0.9 ? ErrorColor : CountColor;
        }

        /// <summary>Ctrl+Enter ile çeviri (metin kutusu çok satırlı olduğu için Enter yeni satırdır).</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Enter))
            {
                btnTranslate.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            cancellation?.Cancel();
            StopSpeech();
            base.OnFormClosing(e);
        }

        // ---------------------------------------------------------------
        //  Yardımcılar
        // ---------------------------------------------------------------

        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.BackColor = color;
        }

        private void ShowError(string message, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, icon);
        }

        private static string FirstLine(string text)
        {
            int newline = text.IndexOf('\n');
            return newline < 0 ? text : text.Substring(0, newline).TrimEnd();
        }
    }
}
