# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının girdiği metni, seçtiği kaynak dilden hedef dile çeviren bir **C# Windows Forms** uygulamasıdır. Çeviri, **MyMemory** çeviri web servisine (API) `HttpClient` ile gönderilen asenkron istekle yapılır; servisten dönen JSON cevabı `System.Text.Json` ile çözümlenir. İstek sürerken arayüz donmaz.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve platformu |
| Windows Forms | Arayüz (TextBox, ComboBox, Button, StatusStrip) |
| `HttpClient` (System.Net.Http) | Çeviri API'sine istek gönderme |
| `async` / `await` | İsteği arayüzü dondurmadan gönderme |
| `System.Text.Json` | API'den dönen JSON cevabını çözümleme |
| Visual Studio 2026 | Geliştirme ortamı |

**Ek NuGet paketi kullanılmamıştır.** `HttpClient` ve `System.Text.Json` .NET ile birlikte gelir.

### API tercihi

- **MyMemory Translation API** kullanılmıştır: `https://api.mymemory.translated.net/get?q=<metin>&langpair=tr|en`
- Servis ücretsizdir ve **API anahtarı gerektirmez**. Bu nedenle depoda gizli bilgi (anahtar) bulunmaz.

## Kurulum ve Çalıştırma

1. Gereksinimler: Windows 10/11, **Visual Studio 2026** (".NET masaüstü geliştirme" iş yükü, .NET 10 SDK) ve internet bağlantısı.
2. Depoyu klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adiniz>/YMH219-Translator.git
   ```
3. `YMH219-Translator.sln` dosyasını Visual Studio ile açın.
4. **F5** (Başlat) ile derleyip çalıştırın.

Komut satırından çalıştırmak için:

```bash
dotnet run --project YMH219-Translator
```

## Uygulamanın Temel Özellikleri

- Hazır dil listesinden (10 dil) **kaynak ve hedef dil seçimi**
- Metin girişi ve canlı **karakter sayacı** (en fazla 500 karakter)
- **Asenkron çeviri:** istek sürerken arayüz donmaz; "Çevir" butonu pasif olur, durum çubuğunda ilerleme gösterilir
- Çeviri sonucunun salt okunur bir kutuda gösterilmesi
- **Hata yönetimi:** boş metin, aynı dil seçimi, internet bağlantısı olmaması, zaman aşımı (15 sn), servis/kota hataları ve okunamayan JSON cevabı için anlaşılır mesaj verilir; uygulama kapanmaz
- Çeviri işlemi ayrı bir servis sınıfında (**`CeviriServisi`**) kapsüllenmiştir; form API ile doğrudan konuşmaz

### Proje yapısı

```
YMH219-Translator/
├── YMH219-Translator.sln
├── YMH219-Translator/
│   ├── Program.cs              # Uygulamanın giriş noktası
│   ├── AnaForm.cs              # Form olayları: async/await, durum çubuğu, hata mesajları
│   ├── AnaForm.Designer.cs     # Form tasarımı (Visual Studio Designer)
│   ├── Models/
│   │   ├── Dil.cs              # Dil kodu + adı (ComboBox öğesi)
│   │   └── MyMemoryCevap.cs    # API'nin JSON cevabı için model sınıfları
│   └── Services/
│       ├── CeviriServisi.cs    # HttpClient ile istek + System.Text.Json ile çözümleme
│       └── CeviriHatasi.cs     # Kullanıcıya gösterilecek hatalar için özel exception
└── docs/ekran-goruntuleri/     # README ekran görüntüleri
```

## Ekran Görüntüleri

**1. Ana ekran:** dil seçimi ve metin girişi

![Ana ekran](docs/ekran-goruntuleri/01-ana-ekran.png)

**2. Çeviri sürerken:** arayüz donmaz, ilerleme çubuğu çalışır, buton pasif olur

![Çeviri sürüyor](docs/ekran-goruntuleri/02-ceviri-suruyor.png)

**3. İnternet bağlantısı yokken:** anlaşılır hata mesajı, uygulama kapanmaz

![Çevrimdışı hata mesajı](docs/ekran-goruntuleri/03-cevrimdisi-hata.png)

**4. Girdi kontrolü:** kaynak ve hedef dil aynı seçildiğinde

![Girdi uyarısı](docs/ekran-goruntuleri/04-girdi-uyarisi.png)

<!--
**5. Başarılı çeviri**

![Başarılı çeviri](docs/ekran-goruntuleri/05-basarili-ceviri.png)
-->

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama internet bağlantısı gerektirir; çevrimdışıyken çeviri yapılamaz, kullanıcıya hata mesajı gösterilir.
- MyMemory tek istekte en fazla **500 bayt** metin kabul eder; bu yüzden metin kutusu 500 karakterle sınırlandırılmıştır. Türkçe karakterler UTF-8'de 2 bayt tuttuğu için 500 karaktere yakın Türkçe metinlerde servis hata döndürebilir; bu durumda servisin mesajı kullanıcıya gösterilir.
- Anahtarsız kullanımda MyMemory'nin **günlük yaklaşık 5.000 karakter** sınırı vardır; sınır dolduğunda uygulama uyarı verir.
- Çeviri kalitesi MyMemory'nin çeviri belleğine ve makine çevirisine bağlıdır.
- İsteğe bağlı geliştirmelerden yalnızca hazır dil listesi eklenmiştir; çeviri geçmişi, geçmişi dosyaya kaydetme ve sesli okutma bu sürümde yoktur.
- Windows Forms kullanıldığı için uygulama yalnızca Windows'ta çalışır.

## Öğrenci Bilgileri

- **Ad Soyad:** Ebrar Suda Yıldırım
- **Öğrenci No:** 250541104
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
