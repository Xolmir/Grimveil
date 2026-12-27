# Grimveil çalışma düzeni

Katmanlı .NET 10 uygulamasında Companion/Api.cs ve wwwroot sunumu, Application iş akışını, Domain tur kurallarını, Infrastructure EF Core ve Identity verilerini yönetir. .NET 11 MAUI oyunu isteğe bağlı REST istemcisidir.

[Vaelis](.agents/agents/vaelis.md) isteği böler. [Korin](.agents/agents/korin.md) skor sözleşmesini, [Selin](.agents/agents/selin.md) web ekranlarını, [Riven](.agents/agents/riven.md) oyun bağlantısını üstlenir. [Nöbetçi](.agents/agents/nobetci.md) kanıtları salt okunur inceler. Vaelis doğrulanan sonuçlarla açık kalan riskleri raporlar. Bunlar görev tanımlarıdır. Otomatik çalışan bir hizmet kurulmaz.

[Kurallar](.agents/rules) ve [görev tarifleri](.agents/skills) değişiklik alanına göre okunur.

```sh
dotnet build Companion
dotnet test Companion.Tests
dotnet run --project Companion
dotnet run --project Tests
dotnet build Grimveil/Grimveil.csproj -f net11.0-android
dotnet build Grimveil/Grimveil.csproj -f net11.0-windows10.0.19041.0
```

