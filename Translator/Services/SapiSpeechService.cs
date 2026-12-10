using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Windows'un konuşma bileşeni (SAPI) ile sesli okuma. Bileşene COM üzerinden (dynamic) erişilir,
    /// bu yüzden ek NuGet paketi gerekmez. Nesne, oluşturulduğu arayüz iş parçacığından kullanılmalıdır.
    /// </summary>
    public sealed class SapiSpeechService : ISpeechService
    {
        // Windows sesleri iki ayrı yerde kayıtlıdır; örneğin Türkçe ses yalnızca ikincisinde olabilir
        private static readonly string[] VoiceCategories =
        {
            @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech\Voices",
            @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech_OneCore\Voices"
        };

        // SpeechVoiceSpeakFlags değerleri
        private const int SpeakAsync = 1;
        private const int PurgeBeforeSpeak = 2;
        private const int IsNotXml = 16; // Metindeki < > işaretleri komut sanılmasın

        private dynamic voice; // SAPI.SpVoice; ilk okumada oluşturulur

        public bool IsSpeaking
        {
            get
            {
                if (voice == null) return false;
                try
                {
                    return !(bool)voice.WaitUntilDone(0);
                }
                catch (COMException)
                {
                    return false; // Ör. okuma sırasında ses aygıtı çıkarıldı
                }
            }
        }

        public string Speak(string text, Language language)
        {
            if (language == null) throw new ArgumentNullException(nameof(language));
            if (string.IsNullOrWhiteSpace(text)) throw new SpeechException("Okunacak bir çeviri yok.");

            try
            {
                dynamic token = FindVoice(language);
                if (token == null)
                    throw new SpeechException("Bu bilgisayarda " + language.Name + " için yüklü bir ses yok.\n\n" +
                                              "Windows'ta Ayarlar > Zaman ve dil > Konuşma bölümünden ses ekleyebilirsiniz.");

                voice ??= CreateComObject("SAPI.SpVoice");
                voice.Speak("", SpeakAsync | PurgeBeforeSpeak); // Süren okuma varsa kes
                voice.Voice = token;
                voice.Speak(text, SpeakAsync | IsNotXml);
                return (string)token.GetDescription(0);
            }
            catch (COMException ex)
            {
                throw new SpeechException("Metin okunamadı. Ses aygıtınızı kontrol edin.\n(Ayrıntı: " + ex.Message + ")", ex);
            }
        }

        public void Stop()
        {
            if (voice == null) return;
            try
            {
                voice.Speak("", SpeakAsync | PurgeBeforeSpeak);
            }
            catch (COMException)
            {
                // Durdurulacak bir okuma kalmamış demektir
            }
        }

        /// <summary>Dile uyan ilk yüklü sesi bulur; yoksa null.</summary>
        private static dynamic FindVoice(Language language)
        {
            foreach (string id in VoiceCategories)
            {
                dynamic category = CreateComObject("SAPI.SpObjectTokenCategory");
                try
                {
                    category.SetId(id, false);
                }
                catch (COMException)
                {
                    continue; // Bu Windows sürümünde böyle bir ses kaydı yok
                }

                foreach (dynamic token in category.EnumerateTokens("", ""))
                {
                    if (Matches((string)token.GetAttribute("Language"), language)) return token;
                }
            }
            return null;
        }

        /// <summary>
        /// Sesin dil bilgisi onaltılık Windows dil kodudur ("41F" = tr-TR), bazen birden çok: "409;9".
        /// Bölgesi belirtilen dillerde (zh-CN) tam eşleşme, diğerlerinde (en) dilin kendisi aranır.
        /// </summary>
        private static bool Matches(string attribute, Language language)
        {
            foreach (string part in (attribute ?? "").Split(';'))
            {
                if (!int.TryParse(part, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int lcid)) continue;
                try
                {
                    CultureInfo culture = CultureInfo.GetCultureInfo(lcid);
                    string code = language.Code.Contains('-') ? culture.Name : culture.TwoLetterISOLanguageName;
                    if (string.Equals(code, language.Code, StringComparison.OrdinalIgnoreCase)) return true;
                }
                catch (ArgumentException)
                {
                    // Tanınmayan dil kodu: bu sesi atla
                }
            }
            return false;
        }

        private static dynamic CreateComObject(string progId)
        {
            Type type = Type.GetTypeFromProgID(progId);
            if (type == null) throw new SpeechException("Windows konuşma bileşeni (SAPI) bu bilgisayarda bulunamadı.");
            return Activator.CreateInstance(type);
        }
    }
}
