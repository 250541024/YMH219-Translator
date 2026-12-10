# Çok Dilli Sözlük ve Çeviri (Translator)

**Nesne Tabanlı Programlama (YMH 219): Ek Uygulama Ödevi 8**

C# ve Windows Forms ile yazılmış bir masaüstü çeviri uygulaması. Kullanıcı kaynak ve hedef dili seçip bir metin yazar; uygulama metni **MyMemory** çeviri web servisine (API) gönderir, dönen **JSON** cevabını çözümler ve çeviriyi ekranda gösterir. İstek `HttpClient` ile **asenkron** (`async`/`await`) gönderilir, bu yüzden çeviri sürerken arayüz donmaz.

| Öğrenci | Bilgi |
|---|---|
| Adı Soyadı | Berkay Tatar |
| Öğrenci No | 250541024 |

## Ekran Görüntüleri

**Çeviri ve geçmiş:** Türkçe → İngilizce çeviri. Altta eşleşme kalitesi ve isteğin süresi, sağda çeviri geçmişi gösterilir.

![Çeviri](docs/screenshots/01-ceviri.png)

**Bağlantı hatası (çevrimdışı):** servise ulaşılamazsa anlaşılır bir mesaj çıkar, başlıktaki gösterge "BAĞLANTI YOK" olur ve uygulama kapanmaz.

![Bağlantı hatası](docs/screenshots/02-baglanti-hatasi.png)

**Girdi hatası:** kaynak ve hedef dil aynıysa hedef dil etiketi kırmızıyla uyarır; "Çevir"e basılırsa istek gönderilmeden bilgi verilir.

![Girdi hatası](docs/screenshots/03-girdi-hatasi.png)

**Sesli okuma:** çeviri hedef dilin sesiyle okunur; okuma sürerken düğme "Durdur" olur, kullanılan ses durum çubuğunda yazar.

![Sesli okuma](docs/screenshots/04-sesli-okuma.png)

## Kullanılan Teknolojiler ve NuGet Paketleri

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz (`TextBox`, `ComboBox`, `Button`, `ListView`, `ProgressBar`, `StatusStrip`) |
| `System.Net.Http.HttpClient` | Çeviri servisine HTTP isteği |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan istek, isteği iptal etme |
| `System.Text.Json` | Servisin JSON cevabını C# sınıflarına çözümleme |
| **MyMemory API** | Çeviri web servisi: <https://mymemory.translated.net/doc/spec.php> |
| `System.IO`, JSON dosyası | Çeviri geçmişini uygulama kapanınca da saklama |
| Windows konuşma bileşeni (SAPI, COM) | Çeviriyi sesli okuma |

Ek NuGet paketi kullanılmadı; MyMemory dışındakilerin hepsi .NET veya Windows ile birlikte gelir.

### API tercihi

Föyde istendiği gibi tercih burada belirtilmiştir: **MyMemory**, ücretsiz ve **anahtarsız** bir API'dir. Bu yüzden depoda gizli tutulması gereken bir API anahtarı **yoktur**. İleride anahtar gerektiren bir servise geçilirse anahtar kaynak koda yazılmamalı; `.gitignore` dosyası `appsettings.local.json`, `*.secret.json` ve `.env` dosyalarını şimdiden hariç tutar.

İstek biçimi:

```
GET https://api.mymemory.translated.net/get?q=Merhaba%20d%C3%BCnya&langpair=tr|en
```

Cevaptan kullanılan alanlar:

```json
{
  "responseData": { "translatedText": "Hello world", "match": 0.99 },
  "responseStatus": 200,
  "responseDetails": "",
  "quotaFinished": false
}
```

Servisin iki özelliği kodda ele alınır: hata durumunda da HTTP 200 dönebilir (asıl kod `responseStatus` alanındadır), ve `responseStatus` bazen sayı (`200`), bazen metin (`"403"`) olarak gelir (`JsonNumberHandling.AllowReadingFromString`).

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022/2026, ".NET masaüstü geliştirme" iş yükü) ve **internet bağlantısı** (çeviri için).

1. Depoyu klonlayın:
   ```
   git clone https://github.com/250541024/YMH219-Translator.git
   cd YMH219-Translator
   ```
2. Uygulamayı çalıştırın:
   ```
   dotnet run --project Translator
   ```
   veya `Translator.slnx` dosyasını Visual Studio ile açıp **F5**.
3. Kaynak ve hedef dili seçin, metni yazın ve **Çevir**'e (veya **Ctrl+Enter**) basın.

API anahtarı veya ek ayar gerekmez.

## Temel Özellikler

### Föydeki asgari gereksinimler

| Gereksinim | Uygulamada |
|---|---|
| Kaynak ve hedef dil seçilip metin girilebilmeli | İki `ComboBox` (15 dil) ve çok satırlı metin kutusu (en fazla 500 karakter, sayaçlı) |
| API'ye asenkron istek, çeviri arayüzde gösterilmeli, arayüz donmamalı | `await service.TranslateAsync(...)`; istek sürerken "Çevir" düğmesi **İptal** olur, ilerleme çubuğu döner, pencere kullanılabilir kalır |
| Ücretsiz/anahtarsız veya anahtarlı API; tercih README'de | MyMemory (anahtarsız), bkz. "API tercihi" |
| Ağ/servis hatasında anlaşılır mesaj, uygulama kapanmamalı | İnternet yok, servise ulaşılamıyor, zaman aşımı (15 sn), HTTP hatası, günlük kota, beklenmeyen JSON: her biri Türkçe mesajla bildirilir |
| Çeviri ayrı bir servis sınıfında kapsüllenmeli | `ITranslationService` arayüzü ve `MyMemoryTranslationService` sınıfı (föydeki "CeviriServisi") |

### İsteğe bağlı geliştirmeler

- **Çeviri geçmişini tutma ve listeleme:** her başarılı çeviri sağdaki "Çeviri Geçmişi" listesine eklenir (saat, diller, metin, çeviri). En yeni kayıt en üsttedir; aynı metin aynı dillere tekrar çevrilirse tek kayıt tutulur (en fazla 200 kayıt). Bir kayda **çift tıklamak** metni, çeviriyi ve dilleri geri yükler.
- **Geçmişi dosyaya kaydetme:**
  - Geçmiş her çeviriden sonra otomatik olarak `%LOCALAPPDATA%\YMH219-Translator\gecmis.json` dosyasına yazılır; uygulama yeniden açılınca geri yüklenir.
  - **Geçmişi Dosyaya Kaydet…** düğmesi geçmişi seçilen yere **TXT** (okunabilir liste) veya **CSV** (Excel'de açılır; `;` ayraçlı, BOM'lu UTF-8) olarak kaydeder.
  - **Geçmişi Temizle** önce onay ister (varsayılan seçenek "Hayır").
- **Çeviriyi sesli okutma:** **Çeviriyi Sesli Oku** düğmesi çeviriyi, Windows'ta o dil için yüklü olan sesle okur. Okuma arka planda sürer, arayüz donmaz; aynı düğmeyle (**Durdur**) kesilebilir.
- **Hazır dil listesi (menü) ile kolay seçim:** Türkçe, İngilizce, Almanca, Arapça, Azerbaycan Türkçesi, Çince, Felemenkçe, Fransızca, İspanyolca, İtalyanca, Japonca, Korece, Portekizce, Rusça, Yunanca.

### Ek olarak

- **⇄** düğmesi dilleri yer değiştirir; çeviri varsa onu yeni kaynak metin yapar (tersine çeviri kolayca denenir).
- Başlıktaki gösterge durumu gösterir: **HAZIR**, **ÇEVRİLİYOR…**, **BAĞLANTI YOK**, **SERVİS HATASI**.
- Çeviriyi panoya kopyalama, temizleme, karakter sayacı (sınıra yaklaşınca kırmızı).
- Eşleşme kalitesi (servisin `match` değeri) ve isteğin süresi gösterilir.

## Hata Yönetimi

| Durum | Ne olur |
|---|---|
| Metin boş, 500 karakterden uzun veya diller aynı | `InvalidInputException`: istek gönderilmez, bilgi mesajı gösterilir |
| İnternet bağlantısı yok / servise ulaşılamıyor | `ConnectionException`: "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin." |
| Servis 15 saniyede cevap vermedi | `ConnectionException`: zaman aşımı mesajı |
| HTTP hata kodu, servis isteği reddetti (`responseStatus` ≠ 200) | `ServiceException`: kod ve servisin mesajı gösterilir |
| Günlük ücretsiz kota doldu | `ServiceException`: "Günlük ücretsiz kullanım sınırı doldu" |
| JSON çözümlenemedi | `ServiceException`: "Beklenmeyen bir cevap geldi" |
| Kullanıcı **İptal**'e bastı | İstek iptal edilir, durum çubuğunda bildirilir |
| Geçmiş dosyası bozuk | `HistoryFileException`: uyarı gösterilir, bozuk dosya silinmez, `gecmis.bozuk-<tarih>.json` adıyla kenara alınır; boş geçmişle devam edilir |
| Hedef dil için yüklü ses yok veya ses aygıtı çalışmıyor | `SpeechException`: bilgi mesajı gösterilir, çeviri ekranda kalır |
| Geçmiş dosyası yazılamadı | Durum çubuğunda uyarı; geçmiş bu oturumda bellekte tutulmaya devam eder |

Çevrimdışı durumun ekran görüntüsü, internet kapatılmadan, uygulama erişilemeyen bir vekil sunucuyla (`HTTPS_PROXY=http://127.0.0.1:9`) başlatılarak alındı; uygulama için bu, bağlantının kopmasıyla aynıdır.

## Proje Yapısı

```
YMH219-Translator/
├── Translator.slnx
├── docs/screenshots/                    README ekran görüntüleri
└── Translator/
    ├── Program.cs
    ├── MainForm.cs / .Designer.cs       Arayüz: dil seçimi, çeviri, hata mesajları, geçmiş paneli
    ├── Models/
    │   ├── Language.cs                  Dil (kod + Türkçe ad) ve hazır dil listesi
    │   ├── HistoryEntry.cs              Geçmişteki bir kayıt (JSON'a yazılır)
    │   └── TranslationResult.cs         Çeviri sonucu (metinler, diller, kalite, süre)
    └── Services/
        ├── ITranslationService.cs       Çeviri servisi arayüzü
        ├── MyMemoryTranslationService.cs  HttpClient + JSON + hata yönetimi
        ├── MyMemoryResponse.cs          JSON cevabının C# karşılığı
        ├── TranslationHistory.cs        Bellekteki geçmiş listesi (Changed olayı)
        ├── HistoryStore.cs              Geçmişi JSON dosyasına yazma/okuma
        ├── HistoryExporter.cs           Geçmişi TXT/CSV olarak dışa aktarma
        ├── ISpeechService.cs            Sesli okuma arayüzü ve SpeechException
        ├── SapiSpeechService.cs         Windows sesleriyle okuma, dile uygun sesi bulma
        └── TranslationException.cs      InvalidInputException, ConnectionException, ServiceException
```

### Nesne tabanlı tasarım

| Kavram | Projede |
|---|---|
| **Kapsülleme** | HTTP isteği, URL oluşturma, JSON çözümleme ve hata çevirisi `MyMemoryTranslationService` içindedir; form yalnızca `TranslateAsync` çağırır. |
| **Arayüz (soyutlama)** | Form `ITranslationService` arayüzüne bağımlıdır; başka bir API için yeni bir sınıf yazıp `MainForm` kurucusuna vermek yeterlidir. Sesli okuma da aynı şekilde `ISpeechService` arkasındadır. |
| **Kalıtım** | `InvalidInputException`, `ConnectionException` ve `ServiceException`, ortak `TranslationException` sınıfından türer; form her türe ayrı mesaj gösterir. |
| **Olaylar (event)** | `TranslationHistory.Changed` olayı tetiklenince form listeyi yeniler; geçmiş sınıfı formu tanımaz. |
| **Sorumlulukların ayrılması** | Geçmiş listesi (`TranslationHistory`), dosyada saklama (`HistoryStore`) ve dışa aktarma (`HistoryExporter`) ayrı sınıflardadır. |
| **Değer nesnesi** | `Language` ve `TranslationResult` değiştirilemez (yalnızca `get`) sınıflardır. |

## Bilinen Sınırlamalar / Geliştirme Notları

- Çeviri için internet bağlantısı gerekir; çevrimdışı çeviri yoktur.
- MyMemory tek istekte en fazla **500 karakter** çevirir; uygulama da girişi 500 karakterle sınırlar.
- Anahtarsız kullanımda servisin **günlük ücretsiz kotası** vardır; dolunca uygulama bunu bildirir.
- Çeviri kalitesi servise bağlıdır; MyMemory önce çeviri belleğinde arar, bulamazsa makine çevirisi kullanır. Uzun ve günlük dildeki cümlelerde sonuç kusurlu olabilir.
- Sesli okuma yalnızca Windows'ta sesi yüklü olan dillerde çalışır. Ses yoksa uygulama bunu söyler; sesler **Ayarlar > Zaman ve dil > Konuşma** bölümünden eklenebilir.
- Yalnızca Windows'ta çalışır (Windows Forms).
