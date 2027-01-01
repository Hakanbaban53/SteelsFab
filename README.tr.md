<p align="center">
  <img src="Assets/Icons/Product/logo-128.png" alt="SteelsFab logosu" width="96">
</p>

<h1 align="center">SteelsFab</h1>

<p align="center">Sac ve boru işleri için CAD, CAM, boru açınımı ve kesim simülasyonu.</p>

<p align="center">
  <a href="https://github.com/Hakanbaban53/SteelsFab/releases/latest">İndir</a> ·
  <a href="README.md">English</a>
</p>

![CAM ekranında saca yerleştirilmiş parçalar](docs/images/nesting.png)

![3B boru bağlantısı ve düz açınımı](docs/images/pipe.png)

## Özellikler

- **CAD:** 2B parça çizin ve düzenleyin, DXF çizimlerini açın, açık kontur olup olmadığını denetleyin.
- **CAM:** Parçaları saca otomatik ya da elle yerleştirin. Giriş/çıkış, mikro bağlantı, ortak kesim ve pah ile takım yolu üretin, kesim programını dışa aktarın.
- **Boru:** Dirsek, Y bağlantı veya branşman gibi bir şablonla başlayın, 3B görünümünü inceleyin, düz açınımını CAD'e gönderin ya da DXF olarak kaydedin.
- **Simülasyon:** Kesim programını makineye göndermeden önce izleyin.
- **Diller:** Türkçe, İngilizce, Almanca, İspanyolca, Portekizce, Lehçe, Macarca, Rusça ve Arapça.

## İndirme

Sisteminize uygun paketi [son sürümden](https://github.com/Hakanbaban53/SteelsFab/releases/latest) indirin.

| Sistem | Mimari | Paket |
| --- | --- | --- |
| Windows | x64, ARM64 | `.exe` kurulum veya `.msi` |
| macOS | Apple Silicon, Intel | `.pkg` |
| Debian, Ubuntu | x64, ARM64 | `.deb` |
| Fedora, openSUSE | x64, ARM64 | `.rpm` |
| Arch Linux | x64, ARM64 | `.pkg.tar.zst` |
| Android | ARM64 | `.apk` |

SteelsFab açılışta yeni sürüm arar. Bunu **Güncellemeler** penceresinden değiştirebilirsiniz.

## Dosya biçimleri

| Kullanım | Biçimler |
| --- | --- |
| Çizimler ve boru açınımları | `.dxf` |
| Yerleşim işleri | `.nest` |
| Kesim programları | `.cam`, `.nc` (AJAN G-code), `.gcode` (XY önizleme) |
| Simülatör | `.mpg`, `.nc`, `.cam`, `.gcode` |

`.gcode` önizlemesi yalnızca XY hareketlerini içerir. Makineye özgü kesim, ateşleme veya yükseklik komutu içermez.

## Derleme

`global.json` içinde belirtilen .NET 11 SDK sürümü gerekir.

```sh
dotnet build SteelsFab.sln -c Release -warnaserror
dotnet run --project Desktop/SteelsFab.Desktop.csproj -c Release --no-build
```

Testleri çalıştırın:

```sh
dotnet test --project Tests/SteelsFab.Tests.csproj -c Release
```

Yerel (native) derleme alın. `linux-x64` yerine `linux-arm64`, `win-x64`, `win-arm64`, `osx-x64` veya `osx-arm64` yazabilirsiniz. Komutu hedefle aynı işletim sisteminde çalıştırın:

```sh
dotnet publish Desktop/SteelsFab.Desktop.csproj -c Release -r linux-x64 --self-contained -p:PublishAot=true
```

Çıktı `Desktop/bin/Release/net11.0/<hedef>/publish/` klasöründedir. Native AOT için [sisteminizin C++ derleme araçları](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites) da gerekir.
