---
name: can-gocu
description: SQLite şema değişikliklerini güvenle uygula.
---

Model değişikliğini Database ile karşılaştır. Kökten `dotnet tool restore` ve `dotnet ef migrations add DegisiklikAdi -p Companion -o Infrastructure/Migrations` çalıştır. Up ve Down işlemlerini incele. Test veritabanında ilk açılışta rollerin oluştuğunu ve ikinci açılışta kayıt sayısının sabit kaldığını kontrol et.
