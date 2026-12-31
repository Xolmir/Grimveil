[Windows x64 · v1.21](https://github.com/Xolmir/Grimveil/releases/download/v1.21/Grimveil-Cloud-v1.21-win-x64.zip) · [Android APK · v1.21](https://github.com/Xolmir/Grimveil/releases/download/v1.21/Grimveil-Cloud-v1.21-arm64.apk) · [Canlı sıralama](https://grimveil-six.vercel.app/) · [Yerel web paneli](http://127.0.0.1:5237/) · [Yerel Swagger](http://127.0.0.1:5237/swagger/) · [64 saniyelik demo GIF](docs/companion/demo.gif)

# Grimveil · Vadi kayıtları

Grimveil, yirmi katlık bir aksiyon oyunudur. **Companion** tamamlanan seferleri varsayılan olarak SQLite’ta saklar. Web panelinden oyuncuların en iyi sonuçlarını karşılaştırabilir, kendi seferlerini inceleyebilir ve yönetici hesabıyla hatalı kayıtları silebilirsin. Yerel demo bulut hesabı gerektirmez. [Neon, Render ve Vercel kurulumu](docs/companion/cloud.md) isteğe bağlıdır.

## Windows’ta oyna

[Windows x64 ZIP dosyasını indir](https://github.com/Xolmir/Grimveil/releases/download/v1.21/Grimveil-Cloud-v1.21-win-x64.zip). Arşivin tamamını bir klasöre çıkar ve **Grimveil.exe** dosyasını çalıştır. .NET ve Windows App SDK pakete dahildir. Android’de kullandığın bulut hesabıyla giriş yaparak aynı sefer geçmişine erişebilirsin. İlerleme dosyaları cihazda kalır.

## Telefonda oyna

[Grimveil Cloud APK’sını indir](https://github.com/Xolmir/Grimveil/releases/tag/v1.21) (Android 7.0 ve üzeri, ARM64). Uygulama Grimveil ve GrimveilTest’in yanına kurulur. Aynı bulut hesabıyla giriş yapabilir veya yeni bir hesap oluşturabilirsin. Kablo ve yerel sunucu gerekmez. Yerel kayıtlar diğer kurulumlarda kalır.

[Canlı panelde](https://grimveil-six.vercel.app/) **Seferlerim** bölümünden sonuçlarını kontrol edebilirsin. Herkese açık sıralama 15 dakika önbellekte tutulur. Sunucu uykudaysa ilk giriş biraz sürebilir.

## Yerel geliştirme için hızlı başlangıç

Depo kökünde .NET 10 SDK ile aşağıdaki komutu çalıştır. .NET 11 SDK ve ASP.NET Core 10 çalışma zamanı da kullanılabilir. Yalnız paneli denemek için MAUI, Android SDK veya Python gerekmez.

```sh
dotnet run --project Companion
```

1. [Paneli aç](http://127.0.0.1:5237/). İlk açılış migration'ları uygular ve dört hesaba toplam 12 örnek sefer ekler.
2. **Giriş yap** üzerinden hesap oluştur veya `Companion/.local/demo.txt` dosyasındaki yerel parolaları kullan. Vaelis yönetici, Selin, Korin ve Riven oyuncudur. Bu dosyayı paylaşma.
3. **Seferlerim** kişisel geçmişi ve ana oyun istatistiklerini gösterir. Prova turları sıralamaya girmez. **Yönetim** son 50 seferi listeler ve onayla tek kayıt siler.
4. Yeni sonuç eklemek için oyunun açılış ekranında **Giriş yap** veya **Hesap oluştur** seç. Zafer ve yenilgiler otomatik kaydedilir. Android'de önce USB hata ayıklama bağlantısıyla `adb reverse tcp:5237 tcp:5237` çalıştır. **Çevrimdışı oyna** ile ilk açılışta sunucu gerekmez. Ayarlar → Giriş yap üzerinden cihazdaki seferleri seçtiğin hesaba aktarabilir veya yerelde bırakabilirsin. Kayıtlı cihaz oturumuyla çevrimdışı oynadığında skorlar yalnız o hesabın kuyruğuna girer. Oyun açıkken 10 saniyede bir, ayrıca sonraki oturum açılışında eşitleme denenir. Geçersiz oturumda aynı hesapla tekrar giriş yap.

**Swagger ile deneme.** `POST /api/auth/login` için `name` ve `password` gir. Dönen `token` değerini Authorize alanına yapıştır. `POST /api/runs` için aşağıdaki örneği kullan. İlk kayıt 204, aynı kimlik tekrar gönderilirse 409 döner. `GET /api/runs` ile geçmişi kontrol et. `POST /api/auth/logout` hesaptaki tüm oturumları sonlandırır.

```json
{"id":"9310de63-678a-447c-894a-b538e010876f","hero":"Hunter","floor":3,"kills":9,"seconds":75,"practice":true,"won":true}
```

## Mimari ve doğrulama

Web ve MAUI yalnız REST üzerinden skor gönderir. ASP.NET Core Identity ve JWT oturumu doğrular. API katmanı DTO alır. Application içindeki Scores, Domain kurallarını uygular ve DI ile verilen IScoreRepository üzerinden Infrastructure katmanındaki EF Core SQLite deposunu kullanır. [Veri modeli](docs/companion/er.md) · [Ajan düzeni](AGENTS.md) · [İstemler ve düzeltmeler](PROMPTS.md)

Örnek yapılandırma [appsettings.example.json](Companion/appsettings.example.json) üzerinden yüklenir. Yerel ayarları `Companion/appsettings.json` veya `ConnectionStrings__Game`, `Demo__AdminPassword`, `Demo__UserPassword` ortam değişkenleriyle geçersiz kılabilirsin. Sunucu ilk açılışta imzalama anahtarını Companion/.local/signing.key içinde üretir. .local klasörünü paylaşma. Oyun cihaz oturumunu 30 gün boyunca güvenli depoda tutar. Ayarlar üzerinden çıkış cihaz oturumunu kaldırır. Panel oturumu bellekte tutar. Yerel demo istemcinin bildirdiği skorun biçimini ve sınırlarını denetler. Savaşın kendisini sunucuda yeniden oynatmaz.

```sh
dotnet test Companion.Tests
```

<p><img src="docs/companion/desktop.png" width="71%" alt="Masaüstü sıralaması"> <img src="docs/companion/mobile.png" width="21%" alt="Mobil sefer geçmişi"></p>

### Yapay zekâ kullanım beyanı

OpenAI Codex uygulama kodu, testler ve belgelerin hazırlanmasında kullanıldı. Antigravity üzerinden Gemini Neon High görev planı ve inceleme soruları üretti. Özgün oyun görsellerinde OpenAI ImageGen kullanıldı.

## Grimveil oyunu



**Android ve Windows için piksel sanatlı bir aksiyon roguelite’ı** · C# · .NET MAUI · Türkçe / English

Bir zamanlar karda yolunu kaybedenlere yol gösteren çan, şimdi vadideki insanların ruhlarını zirveye çekiyor. Senin ruhun geri döndü. Yirmi katı aş, dört mührü kır ve çanı sustur.

<p align="center">
  <img src="docs/screenshots/story.png" width="30%" alt="Kayıp Vadi’nin çizgi roman biçimindeki açılışı">
  <img src="docs/screenshots/court.png" width="30%" alt="Muhafız ilk katta bir keşişle karşılaşıyor">
  <img src="docs/screenshots/level-up.png" width="30%" alt="Seviye atladığında sunulan üç farklı güç">
</p>

## Son Direniş

Düşmanlar hayattayken ruh çubuğun dolar. Darbe almak bunu hızlandırır. Çubuk yükseldikçe daha sert vurur, daha az hasar alırsın. Çubuk dolmadan ölümcül bir darbe alırsan turun biter.

**Çubuk dolduğunda bedenin yere düşer ve kontrol ruhuna geçer.** Zincirin kopana kadar sıfır canla bile savaşabilirsin. Kalan birkaç saniyeyi son düşmanı yenmek için mi kullanacaksın, yoksa uçurumun üzerinden süzülüp kırmızı şişeye mi yetişeceksin?

Canın varsa savaş bitince ruhun bedene döner. Son normal düşmanı çubuğun dolduğu ilk saniyede yenersen dönüşüm sonraki kata saklanır.

## İlk tur

- **Prova** üç katlık kısa bir turdur. **Son Çan** dört bölgede geçen 20 katlık ana maceradır.
- **Muhafız** kılıçla yakın dövüşür. **Kül Avcısı** hendeklerin üzerinden ok atabilir.
- Tur başında avantajıyla birlikte bir bedel de getiren bir yadigâr seçebilir veya yadigârsız başlayabilirsin.
- Her seviye atladığında üç güçten birini seçersin. Havuzda beş nadirlikte 30 güç bulunur.
- Beş kalıcı **Anıt** başarımından üçü yeni yadigârlar açar.

## Kontroller

| İşlem | Android | Windows |
| --- | --- | --- |
| Hareket | Parmağını sürükle | WASD, yön tuşları veya fareyle sürükleme |
| Saldırı | Menzilde otomatik | Menzilde otomatik |
| Karakter ve güçler | Sv göstergesine dokun | Sv göstergesine tıkla |
| Duraklatma | Sağ üstteki duraklatma simgesi | Esc veya duraklatma simgesi |

Odayı temizledikten sonra kuzey geçidine yürü. Dili **Ayarlar → Dil** bölümünden veya çizgi romanın altındaki **EN / TR** düğmesinden değiştirebilirsin.

## Kaynaktan çalıştırma

Windows üzerinde .NET 10 (.NET 10 / .NET 11 SDK), .NET MAUI ve Android geliştirme araçlarıyla uyumludur. İlk paket geri yüklemesinde internet gerekebilir.

**Python gerekmez.** Oyun, [Art](Grimveil/Art) klasöründeki hazır WAV dosyalarını kullanır. [Effects.py](Effects.py) bazı efektleri yeniden üretmek için kullanılan isteğe bağlı bir araçtır. Derleme sırasında çalışmaz.

Visual Studio’da [Grimveil.sln](Grimveil.sln) çözümünü aç. Başlangıç projesi olarak **Grimveil**’i, hedef olarak **Windows Machine** veya USB hata ayıklaması açık bir Android cihazı seç. F5 ile başlat.

Komut satırından derlemek için proje kökünde aşağıdaki komutları kullanabilirsin.

~~~powershell
dotnet restore Grimveil.sln
dotnet build Grimveil/Grimveil.csproj -f net10.0-windows10.0.19041.0
dotnet build Grimveil/Grimveil.csproj -f net10.0-android
~~~

Oyun mantığı testleri pencere açmadan çalışır.

~~~powershell
dotnet run --project Tests
~~~

## Kodda nereden başlamalı?

| Dosya | İçerik |
| --- | --- |
| [Battle.cs](Grimveil/Battle.cs) | Savaş döngüsü, hareket, hasar ve ruh formu |
| [GateChapter.cs](Grimveil/GateChapter.cs) ve [Summit.cs](Grimveil/Summit.cs) | Kat düzenleri, düşman dalgaları ve boss saldırıları |
| [Talents.cs](Grimveil/Talents.cs) ve [Monuments.cs](Grimveil/Monuments.cs) | Güçler, nadirlikler ve kalıcı başarımlar |
| [ArenaView.cs](Grimveil/ArenaView.cs) | Oyun ekranı, çizim ve girişler |
| [Language.cs](Grimveil/Language.cs) | İngilizce karşılıklar ve dil tercihi |

## Emeği geçenler

**Oyun tasarımı ve yönetimi** · İsmail Efe Telli (Xolmir)

Grimveil bağımsız bir öğrenci projesidir. Kod ve testlerde OpenAI Codex, görsel üretiminde OpenAI ImageGen kullanıldı. [İlham kaynakları, görseller ve üçüncü taraf bileşenleri](Grimveil/ASSET-CREDITS.md) ayrı bir belgede açıklanmıştır.

## Lisans

Üçüncü taraf bileşenlerin kendi lisans koşulları saklı kalmak üzere, Grimveil'in geçmiş, mevcut ve gelecekteki tüm sürümleri **MIT Lisansı** altında lisanslanmıştır.

Ayrıntılar için [`LICENSE`](LICENSE) ve [`Grimveil/ASSET-CREDITS.md`](Grimveil/ASSET-CREDITS.md) dosyalarına bakabilirsin.
