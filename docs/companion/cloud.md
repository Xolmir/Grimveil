# Grimveil çevrimiçi kurulum

Yerel deneme için depo kökünde `dotnet run --project Companion` çalıştırın. Android cihazda `adb reverse tcp:5237 tcp:5237` kullanın. Yerel SQLite verileri otomatik olarak buluta aktarılmaz.

## Mevcut yayını güncelleme

[Panel](https://grimveil-six.vercel.app/) ve [API](https://grimveil-companion.onrender.com/health) ayrı yayımlanır. Render, herkese açık depodaki `feature/companion-cloud` dalını kullanır. Sunucu kodunu bu dala gönderdikten sonra mevcut serviste **Manual Deploy → Deploy latest commit** seçin. Dalı silmeden önce Render ayarlarında kaynak dalı değiştirin.

Paneli yenilemek için depo kökünde Node.js 24 veya üzeriyle aşağıdaki komutları çalıştırın. Yalnızca oluşturulan geçici klasörü Vercel Drop ekranına taşıyın ve **Deploy to an existing project → grimveil** seçin. Bu işlem GitHub erişimi gerektirmez.

```sh
out=$(mktemp -d)
cp -R Companion/wwwroot/. "$out/"
COMPANION_ORIGIN=https://grimveil-companion.onrender.com node -e '
  const { framework, rewrites } = require("./Companion/vercel.ts").config
  console.log(JSON.stringify({ framework, rewrites }))
' > "$out/vercel.json" && echo "$out"
```

## API ve veritabanı

1. Neon üzerinde boş bir PostgreSQL veritabanı oluşturun. Npgsql bağlantı dizesi biçimini kullanın. Örnek biçim `Host=...;Database=...;Username=...;Password=...;SSL Mode=VerifyFull`. URI biçimindeki adresi doğrudan yapıştırmayın.
2. Render üzerinde depodan Blueprint oluşturun. Kök dizindeki `render.yaml` dosyasını seçin. Bağlantı dizesini yalnızca Render’daki `ConnectionStrings__Postgres` alanına yazın. Oturumlar için otomatik üretilen `Jwt__SigningKey` değerini dağıtımlar arasında koruyun.
3. API ilk açılışta PostgreSQL tablolarını ve User/Admin rollerini oluşturur. Demo hesapları ve Swagger yalnızca yerel SQLite sürümünde açılır. Kayıt herkese açıktır. Yeni hesaplar User rolü alır. Yönetici gerekiyorsa yalnızca kimliğini doğruladığınız hesabı veritabanında Admin rolüne ekleyin.
4. Render adresinde `/health` ve `/api/leaders` yollarını kontrol edin. Sağlık kontrolü veritabanını sorgulamaz. İlk sıralama boş olabilir. Paneli doğrudan Render adresinden de kullanabilirsiniz.

## Vercel

Depoyu içe aktarırken kök dizini `Companion`, framework seçimini Other yapın. `COMPANION_ORIGIN` değerini Render adresine ayarlayın (örneğin `https://grimveil-companion.onrender.com`, sonunda eğik çizgi olmadan). `vercel.ts` yalnızca `wwwroot` içeriğini yayımlar ve `/api/*` isteklerini Render’a yönlendirir. Vercel’e veritabanı parolası veya imzalama anahtarı girmeyin.

Yalnızca anonim sıralama ortak önbelleğe uygundur. API belleğinde en fazla 60 saniye tutulur. Yeni kampanya kaydı veya silme işlemi bu kaydı temizler. CDN’deki kopya 15 dakika taze sayılır. Sonrasında bir saat boyunca arka planda yenilenebilir, hata halinde bir güne kadar eski sonuç gösterilebilir. CDN kopyası erken silinebilir. Yönetici silme işlemi CDN kopyasını anında temizlemez. Acil kaldırma gerektiğinde Vercel önbelleğini temizleyin. Yayında iki kez `curl -i https://PANEL-ADRESI/api/leaders` ile `x-vercel-cache` değerini kontrol edin.

## MAUI

GitHub Actions için depo değişkeni `COMPANION_ORIGIN` olarak doğrudan Render HTTPS adresini girin. İş akışı ana dala gönderimde veya elle başlatıldığında Android ve Windows test paketleri üretir. Değişken boşsa yerel API kullanılır. Yerel Android derlemesinde aynı ayar şu şekilde verilebilir.

```sh
dotnet build Grimveil/Grimveil.csproj -f net10.0-android -p:TargetFrameworks=net10.0-android -p:CompanionOrigin=https://grimveil-companion.onrender.com
```

Bulut girişinde 90 saniyeye kadar beklenir. Kayıtlı oturum kontrolü 5 saniye sonra çevrimdışı devam edebilir. Yerel ve uzak oturum anahtarları ayrıdır. Debug APK dağıtım imzası taşımaz. Mevcut kurulumu güncellemek için aynı imzalama anahtarı ve uygun sürüm kodu gerekir. Yerel skorları korumak için uygulamayı kaldırmayın.

SQLite ve PostgreSQL migration’larını ayrı tutun. EF komutlarında sırasıyla `--context Database` ve `--context PostgresDatabase` kullanın.
