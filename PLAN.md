# Grimveil · Geliştirme listesi

24 Aralık 2026 · 09.30 okul sunumu · Telefondaki sürüm 1.17 · Bilgisayardaki sürüm 1.18

## Mevcut temel

- [x] MAUI Android sürümü, ana menü, rehber, duraklatma, ses tercihi ve tekrar oynama
- [x] Üç oda, deneyim, seviye, altı güçlendirme ve oda arası üçlü seçim
- [x] Ruh ayrılması, zincir, sıfır canda iyileşme ve bedene dönüş
- [x] Keşiş, büyücü, diriltici, bekçi ve iki aşamalı son boss
- [x] Çalışan 1.11 APK, kaynak paketi ve sunum notları için doğrulanmış yedek

## Rota A · Sunum sürümü

Her aşamada önceki çalışan paketi koru. Önerilen kesim saati 08.00. Sonrasında yalnızca prova ve sunumu engelleyen hataların çözümü var.

### A1 · Hasar ve hareket
- [x] Lavın görünen kızgın yüzeyini ve ayak temasını aynı geometriden hesapla. Taş kenarda, üstteki boşlukta ve köşelerde hasar oluşmasın.
- [x] Ruh lavdan geçerken, ayrılma ve dönüş sırasında hasarın kaynağını ayrı ayrı sınayıp uçuşta zemin hasarını engelle.
- [x] Her isabette gerçek can kaybını, kısa darbe tepkisini ve can çubuğunda azalan parçayı göster. Sıfır hasarı isabet gibi gösterme.
- [x] Sağ üst duvarı ve diğer mimari sınırları oda görselleriyle eşleştir. Kahraman ve düşmanlar aynı yürünebilir alanı kullansın.
- [x] Dirilticiyi normal nişan, diriltme, saldırı sonrası ve köşede geri çekilme durumlarında dene. Büyücüler duvar içine kaçamasın.
- [x] Kaçış, ışın, artı saldırısı, tüm oda geçişleri ve rastgele yerleşimleri yeniden test et.

### A2 · Ruhun görsel kimliği
- [x] Can kaybıyla omuzları düşür, atkıyı yıprat, zırh parçalarını kır. İyileşmeyle yaraları geri al.
- [x] Ruh çubuğu doldukça zırh aralarındaki ışık ve titreşim artsın. Can ve ruh birbirinden bağımsız okunabilsin.
- [x] Kalp ve baş üstü kırmızı karoları kaldır. Özgün kırık mühür, göğüsten ayrılan ışık ve eksilen zincir halkaları kullan.
- [ ] En az bir tam ölüm ve bir sıfır candan kurtuluşu telefonda göster.

### A3 · Oda, boss ve sonuç ekranı
- [x] Kemer yerine açık arazide devam eden bir yol, doğal geçiş ve hafif kar yağışı dene. Lav ve uçurumları çevrenin kırıklarıyla bütünleştir.
- [x] 2. oda bekçisine özgün siluet ve yönlü hücum, 3. oda hükümdarına farklı siluet ve alan kontrolü ver. Aynı tırpanın güçlü sürümü gibi görünmesinler.
- [x] Zafer ve yenilgide son oyun karesini koru. Yarı saydam koyu katmanda süre, kat, seviye, öldürülen düşman ve boss, verilen ve alınan hasar, iyileşme, ruh kullanımı, sıfır canda geçirilen süre, kurtuluşlar, seçilen güçler ve ölüm sebebini göster. Yeniden dene ve ana menü seçenekleri ekle.
- [x] Duraklatmadan da erişilebilen karakter görünümünü seviye göstergesine bağla. Can, hasar, saldırı aralığı, hız, hasar azaltma, ruh süresi ve her güçlendirmenin sayısal etkisini göster. İnceleme sırasında savaşı dondur.

### A4 · Sunum provası
- [x] Ana menüye ayarlar ve emeği geçenler ekle. Yapımcı için yerel Git adı Xolmir kullanıldı. İlham kaynaklarını, kullanılan yapay zekâ araçlarını ve varlık lisanslarını ayır.
- [ ] B3 ile birlikte hikâyeyi yeniden oynatma ile tüm kayıtları silmeyi ayrı tut. Veri silme açık onay istesin.
- [ ] Sunumdan önce yeni özellikleri durdur. Telefonda üç odalı tur, ses, duraklatma, arka plandan dönüş, performans, ölme ve tekrar başlatmayı dene. İmzalı APK, kaynak ve sunum notlarını eşleştir.
- [x] Süre daralırsa son doğrulanmış üç odalı paketi kullan. Genişlemeyi sunumun ön koşulu yapma.

### Prova kaydı

- 750 yerleşim ve 30, 60, 120 FPS senaryoları geçti. Uçuşta lav, iniş, kalkan hücumu, sıfır candan kurtulma ve süre dolunca ölüm otomatik olarak sınandı.
- OPPO A74 üzerinde 1.12 ile üç kat, karakter ekranı, ruh bağı ve zafer istatistikleri görüldü. 1.12.1 zemin çizimini önbelleğe alır ve lav dokusunu yeniler.
- Ayarlar sayfası yalnız ses tercihini kaydeder. Hikâye ve kalıcı oyun kayıtları B3 kapsamındadır.

## Rota B · 20 katlık tam oyun

Önerilen sıra B0 → B1 → B2 → B3 → B4. B0 ve B1 kodlandı. İşaretler uygulamayı belirtir. Telefon kontrolleri ayrı tutulur. Mevcut üç katlık sunum sürümü v1.12.1 etiketiyle korunur.

### B0 · Savaş animasyonları ve ses
- [x] İki bossun ikişer pozunu genişlet. Her birine bekleme, hareket, hazırlık, vuruş, toparlanma, hasar ve ölüm için ayrı hareketler hazırla. Her boss için 16 ayrı kare kullanıldı. Küçük darbeler saldırıyı veya kilitlenmiş hedefi bozmasın.
- [x] Buz Bekçisi hücum için eğilir. Darbede buz parçaları sıçrar. Ölürken diz çöküp kalkanıyla yere yığılır.
- [x] Kızıl Hükümdar büyü için ellerini açar. Darbede sendeleyip kor saçar. İkinci fazda korlar tacının etrafında döner. Ölümde taç düşüp pelerin çöker.
- [x] Şövalye, ruh, keşiş, iki büyücü ve iki boss için hazırlık, saldırı, alınan darbe ve ölüm seslerini tek tek dinle. Yeşil diriltmeye ayrı işaret ver. Boşa savuruşla isabeti ayır.
- [x] Seslerin yüklenme ve çalma sonuçlarını denetle. Son darbede kılıç, ölüm ve seviye seslerinin birbirini bastırmasını önle. Saldırı uyarısını koru.
- [ ] Cihazda ilk saldırı, üst üste darbeler, aynı anda ölüm ve seviye atlama, sessize alma ve arka plandan dönüşü sına. İki bossu ses ve hareketlerinden ayırt edebil. Aynı sahnede kare sürelerini önceki sürümle karşılaştır.

### B1 · Tur başlangıcı ve ödüller
- [x] Ana menüden karakter, ardından başlangıç yadigârı seçimi. Karakterlere farklı pasifler ve ruh yetenekleri ver.
- [x] Judas’ın Bedeli, Kırık Taç, Vampirin Dişi ve diğer yadigârları dengeli kombinasyonlarla ekle.
- [x] Her 100 deneyimde savaş hemen durur. 30 güçten üç farklı seçenek gelir. Karta dokunup ardından onaylamak gerekir. Seçim yapılınca aynı yerden devam edilir.
- [x] Bosslar bazen can, bazen güçlendirme düşürsün. Son Direniş sırasında ödülü toplamak için zaman kalsın.

- [x] İlk öneri iki karakter. Muhafız yakın dövüş ve zincirle alan kontrolünde, Kül Avcısı menzilli saldırı ve ruh atılımında öne çıksın. Seçim ekranında hareketli önizleme, silah, temel değerler ve ruh yeteneği göster.
- [x] Kat çıkışında güç seçimi yok. Arka arkaya seviye alınırsa her birinde seçim yapılır. Aynı üçlüde tekrar olmasın. Sv ekranında değişen değerleri göster.
- [x] Diriltilen düşman tekrar deneyim vermesin. Can düşmeyen boss turunda sıfır candaki ruh yerdeki şişeyi arayabilsin. Ödül menüsü ruhun kontrolünü almasın.

- [ ] Telefon provasında iki seçim ekranını, aynı odada seviye atlamayı, ruh süresinin donmasını, bossların ölüm karelerini ve sesleri dene.

### B2 · Son Çan
- [x] Dört bölge ve 20 kat. Üç katlık Prova ayrı oynanabilir.
- [x] 5. katta Kapı Celladı, 10. katta Buz Bekçisi, 15. katta Kül Dokumacısı, 20. katta Kızıl Hükümdar.
- [x] Yeni ortamlar, kenarlardan uzanan hendekler, taş duvarlar ve lav kanalları. Boss meydanları engellerden arındırıldı.
- [x] 4, 9, 14 ve 19. katlarda güvenli alanda +3 hasar mührü. Şişeler ve düşen mühürler için güvenli zemin kontrolü.
- [x] Son Çan meydanında iki aşamalı final, ruh ayrılması, dört mührün açılması ve kapanış.
- [x] 30 güç, beş nadirlik rengi, kartı işaretleme ve ayrı onay. 2.500 otomatik seçim ve iki karakterle on tam tur.
- [ ] Gerçek telefonda seçim ekranını, özellikle sürüklerken açıldığında onayı, tüm arazi kenarlarını ve finali kontrol et.
- [ ] Son kat dengesini değerlendir. Otomatik turlar yüksek canla sonuçlandı.

### B3 · Hikâye, kayıtlar ve anıtlar
- [x] Üç giriş ve üç final karesi. Geçme, tekrar izleme ve giriş kaydını ayrı sıfırlama.
- [x] Beş kalıcı anıt, üç kilitli yadigâr, oyun içinde sıralı bildirimler. Hedefler Sunum.txt içinde.
- [x] Son Çan kat ve süre rekorları, onaylı kayıt silme.
- [x] Taş duvar çarpışması ve hendek üzerinden ok atışı. Yeni şişe, ayrıntılı ilham kaynakları ve geçmiş görsel kaydı.

### 1.18 · Son düşman ve menüler
- [x] Son normal düşmanda bir saniyelik bekleme ve sonraki kata dolu ruh taşıma. İki çıkış ve dört boss için testler.
- [x] Yenilenen ana menü, ayarlar, ekip, ilham kaynakları ve lisanslar.
- [x] Onaylı tam silme sonrasında giriş, ardından doğrudan Muhafız ile Son Çan.
- [ ] Arayüz ve geçişleri cihazda doğrula. Tam silmeyi yalnız deneme kaydında sına.

### B4 · Tam tur provası
- [ ] İki karakterle 20 katı baştan sona oyna. Başarısız turda geçici güçlerin silindiğini, anıtların korunduğunu ve yeniden açılışta girişin tekrarlanmadığını doğrula.
- [ ] Seslerin ayırt edilebilirliğini, yoğun efektlerde kare sürelerini ve uzun turda bellek kullanımını telefonda ölç. Hikâyeyi yeniden oynatmayı ve onaylı kayıt temizlemeyi deneme kaydında ayrı ayrı sına.
