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
        private CancellationTokenSource cancellation;

        public MainForm() : this(new MyMemoryTranslationService()) { }

        public MainForm(ITranslationService service)
        {
            this.service = service ?? throw new ArgumentNullException(nameof(service));
            InitializeComponent();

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
            lblMatch.Text = result.MatchQuality.HasValue
                ? "Eşleşme kalitesi: %" + (result.MatchQuality.Value * 100).ToString("0")
                : "";
            SetStatus("●  HAZIR", ReadyColor);
            tsslStatus.Text = result.Source.Name + " → " + result.Target.Name + " çevrildi (" +
                              result.Duration.TotalSeconds.ToString("0.00") + " sn).";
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
