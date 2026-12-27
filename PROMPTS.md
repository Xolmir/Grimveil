# Grimveil Companion geliştirme günlüğü

Antigravity CLI aracına Gemini Neon High (`gemini-4-neon-high`) ile gönderilen üç istem aşağıda aynen yer alıyor. Komutlar ayrı bir çalışma klasöründe metin üretimi için çalıştırıldı. Uygulama değişikliklerini ve doğrulamayı Codex yürüttü.

## Görev paylaşımı

```text
/plan Grimveil Companion için kısa bir Türkçe görev planı hazırla. .NET 10 Identity, SQLite, REST, mobil uyumlu web, MAUI sonuç aktarımı. Yönetici ve üç uzman ajana özgün adlar ve somut kabul koşulları öner. Sadece metin döndür, dosya okuma veya yazma.
```

Vaelis API sözleşmesi ve kabul koşullarını, Korin Identity ve veritabanını, Selin mobil web görünümünü, Riven oyun aktarımını üstlenecek şekilde bir plan çıktı. Proje tanımlarına ayrıca salt okunur Nöbetçi rolü eklendi. Bu rollerin her biri için ayrı bir model oturumu çalıştırılmadı.

## Skor kuralları

```text
/grill-me Süre kısıtlı bir .NET 10 yerel oyun skor API tasarımında Admin ve User, tekrar tur kaydı, 3 kat prova ve 20 kat zaferi için en önemli test sorularını sor. Dosya okuma veya yazma.
```

Etkileşimli sorular yerine varsayımlı bir soru listesi geldi. Özellikle tur sahipliği, 401 ve 403 ayrımı ve tekrar gönderim incelendi. Sahip kimliği JWT içinden okunuyor. Aynı tur için ikinci POST 409 dönüyor. Üç katlık prova sonuçları geçmişte tutuluyor.

## Son inceleme

```text
/boost Grimveil Companion için kısa Türkçe salt okunur inceleme kontrol listesi yaz. SQLite migration, rol denetimi, yerel demo kayıtları, mobil görünüm ve test kanıtlarını kapsa. Dosya açma veya değiştirme, yalnız metin üret.
```

Çıktı migration güvenliği, rol kontrolleri ve mobil test kanıtları için bir kontrol listesiydi. İkinci açılış, rol kısıtları, çıkış sonrası token ve mobil tablo denetlendi. Ayrı bir /btw denemesi yazdırma modunda başarısız oldu ve kullanılan üç komuta dahil edilmedi.

## Proje sahibinin kararları ve uygulama düzeltmeleri

İsmail Efe Telli tek depoda main dalını, küçük kapsamı, SQLite kullanımını ve yerel gösterimi seçti. Bulut yayını kapsamdan çıkarıldı. Bu çalışma için elle yazılmış bir öğrenci kod düzeltmesi beyan edilmiyor.

Codex ilk xUnit çalışmasında EF Core aynı kimliği izlerken ikinci kaydın hata verdiğini gördü. İzlenen nesne kontrolünü ekledi ve bağımsız isteklerde veritabanının benzersizlik kontrolünü korudu. Demo parolaları kurulumda üretiliyor. Dışarıdan verilen parolalar dosyaya yazılmıyor.
