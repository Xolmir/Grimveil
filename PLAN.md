# Grimveil · Geliştirme listesi

24 Aralık 2026 · 09.30 okul sunumu · Sunum sürümü 1.12.1 · Yedek v1.11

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

### B1 · Tur başlangıcı ve ödüller
- [ ] Ana menüden karakter, ardından başlangıç yadigârı seçimi. Karakterlere farklı pasifler ve ruh yetenekleri ver.
- [ ] Judas’ın Bedeli, Kırık Taç, Vampirin Dişi ve diğer yadigârları dengeli kombinasyonlarla ekle.
- [ ] Seviye atlayınca seçim hakkı kazan. Güvenli anda rastgele üç güç sun. Ödül havuzunu genişlet.
- [ ] Bosslar bazen can, bazen güçlendirme düşürsün. Son Direniş sırasında ödülü toplamak için zaman kalsın.

### B2 · Bölgeler ve düşmanlar
- [ ] Önerilen düzen 4 bölge × 5 kat. Yıkılmış Avlu, Kar Geçidi, Kül Ovası ve Sessiz Zirve. 5, 10, 15 ve 20. katlarda farklı bosslar.
- [ ] Her bölgede farklı açık alan, hava, zemin tehlikesi ve düşman kombinasyonu. Bazı katlarda lav hiç olmasın.
- [ ] Elitlere okunabilir özel yetenekler, her türe özgü ölüm sesi, diriltmeye ayrı ses ve efekt, eksik yön ve hareket kareleri ekle.
- [ ] Boss başına farklı siluet, en az iki ayırt edilebilir saldırı ve karşı saldırı fırsatı tasarla.

### B3 · Hikâye, kayıtlar ve anıtlar
- [ ] Hikâye önerisinde vadinin ölüleri zirvedeki çana zincirlenmiştir. Şövalye kendi ruhunu bedenden ayırabilen son muhafızdır. Dört mührü kırmak için yükselir. 20. katta zinciri koparıp vadiyi özgür bırakır. Son anıt ve yeni bir başlangıç yadigârı açılır.
- [ ] İlk açılışta menüden önce kısa giriş göster. Geçme, tekrar izleme ve finali yeniden oynatma sun. Girişin izlendiğini ve finalin tamamlandığını ayrı ayrı kaydet.
- [ ] Beş anıt için önerilen hedefler 50 düşman yenmek, sıfır candan kurtulmak, bir bossu hasarsız yenmek, beş diriltmeyi engellemek ve 20. katı tamamlamak.
- [ ] Görev sayaçları, açılan anıtlar, en iyi süre ve ulaşılan kat uygulama kapanınca korunsun. Öğretmen için hikâye sıfırlama ilerlemeyi silmesin.

