# Grimveil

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
