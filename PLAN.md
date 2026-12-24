# Grimveil · Geliştirme listesi

24 Aralık 2026 · 09.30 okul sunumu · Telefondaki sürüm 1.14 · Bilgisayardaki sürüm 1.15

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
- [x] Her 100 deneyimde savaş hemen durur. Dokuz güçten üç farklı seçenek gelir. Seçim yapılınca aynı yerden devam edilir.
- [x] Bosslar bazen can, bazen güçlendirme düşürsün. Son Direniş sırasında ödülü toplamak için zaman kalsın.

- [x] İlk öneri iki karakter. Muhafız yakın dövüş ve zincirle alan kontrolünde, Kül Avcısı menzilli saldırı ve ruh atılımında öne çıksın. Seçim ekranında hareketli önizleme, silah, temel değerler ve ruh yeteneği göster.
- [x] Kat çıkışında güç seçimi yok. Arka arkaya seviye alınırsa her birinde seçim yapılır. Aynı üçlüde tekrar olmasın. Sv ekranında değişen değerleri göster.
- [x] Diriltilen düşman tekrar deneyim vermesin. Can düşmeyen boss turunda sıfır candaki ruh yerdeki şişeyi arayabilsin. Ödül menüsü ruhun kontrolünü almasın.

- [ ] Telefon provasında iki seçim ekranını, aynı odada seviye atlamayı, ruh süresinin donmasını, bossların ölüm karelerini ve sesleri dene.

### B2 · Bölgeler ve düşmanlar
- [ ] Önerilen düzen 4 bölge × 5 kat. Yıkılmış Avlu, Kar Geçidi, Kül Ovası ve Sessiz Zirve. 5, 10, 15 ve 20. katlarda farklı bosslar.
- [ ] Her bölgede farklı açık alan, hava, zemin tehlikesi ve düşman kombinasyonu. Bazı katlarda lav hiç olmasın.
- [ ] Elitlere okunabilir özel yetenekler, her türe özgü ölüm sesi, diriltmeye ayrı ses ve efekt, eksik yön ve hareket kareleri ekle.
- [ ] Boss başına farklı siluet, en az iki ayırt edilebilir saldırı ve karşı saldırı fırsatı tasarla.

- [x] 1–5. katlar. Yıkılmış Avlu, Su Kemeri, Zincir Nöbeti, Kızgın Dökümhane ve Cellat Meydanı.
- [x] Üçüncü katta Zincir Nöbetçisi, dördüncü katta isteğe bağlı lav mührü, beşinci katta zincir, balta ve artçı halka kullanan Kapı Celladı.
- [x] Muhafız ve Kül Avcısı ile beş kat otomatik tamamlandı. 250 tohumda beş katın doğuşları ve merkezi yol denetlendi. Önceki üç kat Prova menüsünde korunuyor.
- [ ] Cihazda kanca ve balta işaretlerini, 5. kattaki şok dalgasını, altı güç satırının yerleşimini ve sesleri doğrula.
- [ ] Sonraki beşli için Kar Geçidi ve Buz Bekçisi.
- [ ] Boss önerileri sırasıyla zincirle çeken Kapı Celladı, hücum eden Buz Bekçisi, lav yolları açan Kül Dokumacısı ve son mührü koruyan Kızıl Hükümdar. Her zafer bir mührü kırsın.
- [ ] Yerleşimde bölgeye uygun doğal engel kümeleri seç. Giriş, çıkış ve ödüle hasarsız yürünebilen rota, büyücülere erişim ve boss saldırılarından kaçış alanı doğrulansın.

#### 20. kat · Son Çan arenası
- [ ] Ayrı çizilmiş, kar ve külün savrulduğu dairesel bir zirve. Dört kırık mühür çevrede, dev bir çatlak çan merkezde asılı. Kenarlardan vadi görünür. Savaş alanında rastgele duvar bulunmaz.
- [ ] Hükümdar ilk evrede dört mührü sırayla uyandırır. Her çan darbesinden önce yerde güvenli geçitler görünür. İkinci evrede tacını geride bırakıp ruhuyla savaşır.
- [ ] Ruhla veya bedende bitirilebilen son darbe, zincirlerin kopması, vadinin aydınlanması ve hikâye finali. Sıfır candaki oyuncuya ödülü toplaması için kalan süreyi ver.

### B3 · Hikâye, kayıtlar ve anıtlar
- [ ] Hikâye önerisinde vadinin ölüleri zirvedeki çana zincirlenmiştir. Şövalye kendi ruhunu bedenden ayırabilen son muhafızdır. Dört mührü kırmak için yükselir. 20. katta zinciri koparıp vadiyi özgür bırakır. Son anıt ve yeni bir başlangıç yadigârı açılır.
- [ ] İlk açılışta menüden önce kısa giriş göster. Geçme, tekrar izleme ve finali yeniden oynatma sun. Girişin izlendiğini ve finalin tamamlandığını ayrı ayrı kaydet.
- [ ] Beş anıt için önerilen hedefler 50 düşman yenmek, sıfır candan kurtulmak, bir bossu hasarsız yenmek, beş diriltmeyi engellemek ve 20. katı tamamlamak.
- [ ] Görev sayaçları, açılan anıtlar, en iyi süre ve ulaşılan kat uygulama kapanınca korunsun. Öğretmen için hikâye sıfırlama ilerlemeyi silmesin.

### B4 · Tam tur provası
- [ ] İki karakterle 20 katı baştan sona oyna. Başarısız turda geçici güçlerin silindiğini, anıtların korunduğunu ve yeniden açılışta girişin tekrarlanmadığını doğrula.
- [ ] Seslerin ayırt edilebilirliğini, yoğun efektlerde kare sürelerini ve uzun turda bellek kullanımını telefonda ölç. Hikâyeyi yeniden oynatmayı ve onaylı kayıt temizlemeyi deneme kaydında ayrı ayrı sına.
