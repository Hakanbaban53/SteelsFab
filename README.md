# Steel's CAM

Steel’s CAM, CAD, CAM, boru açınımı ve kesim simülasyonu uygulamasıdır. Kaynak kodunu derlemek için .NET 11 SDK gerekir.

## Windows, Linux ve macOS

Depo kökünde `global.json` içindeki SDK'yı kullanarak tam çözümü derleyin. Avalonia masaüstü uygulaması ve simülatör `net11.0` hedefini kullanır.

```sh
dotnet build SteelsCAM.sln -c Release -warnaserror
dotnet run --project Desktop/SteelsCAM.Desktop.csproj -c Release --no-build
```

Visual Studio’da başlangıç projesi olarak `SteelsCAM.Desktop` projesini seçin. Derleme, simülatörü ve çalışma zamanı varlıklarını masaüstü uygulamasının çıktı klasörüne kopyalar. Linux ve macOS’ta fiziksel yazıcılar sistemin CUPS hizmetiyle kullanılır.

Uygulama ayarları platformun yerel uygulama verisi dizininde, `SteelsCAM/Profile` altında saklanır. Geçici doğrulamalar için `STEELSCAM_PROFILE_ROOT` değişkenine mutlak bir klasör yolu verin.

## Pipe, CAD, CAM ve G-code

Pipe'ta **2D pattern** görünümündeki seçili açınımı CAD'e kopyalayabilir veya CAM'e parça olarak gönderebilirsiniz. CAD çizimini ya da seçili nesneleri çizim alanının sağ tık menüsünden CAM'e gönderin. CAM'de **G-code dışa aktar** için sacın takım yolunu üretin. Çıktı yazıldıktan sonra aynı dosyayı simülatörde açabilirsiniz.

- **G-code XY önizleme (.gcode)**, programlanmış XY hareketlerini gösterir. Yazıcı G17, G20/G21, G90, G91.1, G0–G3, I/J, varsa kayıtlı F ve M30 kullanır. Genel önizleme dosyası makineye özgü kesim, ateşleme veya yükseklik komutları içermez.
- Okuyucu ayrıca G91, G90.1, modal hareket, satır numaraları, yorumlar ve M2'yi kabul eder. I/J ile tam daire okunabilir. R yayları, başka eksen veya düzlemler, koordinat dönüşümleri ve tanınmayan M kodları satır numarasıyla bildirilir.
- **AJAN G-code (.CAM veya .NC)**, AJAN'ın M7/M8 kesim ve M9/M10 markalama sınırlarını kullanır. `.NC` dosyası ESSI de içerebilir. Uygulama biçimi içerikten ayırır. `.CCM` CAM çalışma verisidir.
- CAD, desteklenen programın ilerlemeli hareketlerini düzenlenebilir XY yol olarak açar. Bu yol takım payını ve giriş/çıkış hareketlerini içerebilir. Nominal parçayı CAD çiziminde ve yerleşimi NEST projesinde saklayın.
- Bağımsız simülatör, seçiciden veya komut satırından `.mpg`, `.nc`, `.cam` ve `.gcode` açar. G-code önizlemesindeki süre, simülatörün hareket hızlarına göre hesaplanır.

## ARM64

Windows için `win-arm64`, Linux için `linux-arm64`, Apple Silicon için `osx-arm64` hedefini kullanın.

```sh
dotnet publish Desktop/SteelsCAM.Desktop.csproj -c Release -r win-arm64 --self-contained
```

`Desktop/bin/Release/net11.0/<RID>/publish/` klasörü masaüstü uygulamasını, aynı mimarideki simülatörü ve .NET çalışma zamanını içerir.

## Testler

```sh
dotnet test --project Tests/SteelsCAM.Tests.csproj -c Release --no-build
```

CI, üç platformda tam çözümü derler, testleri çalıştırır ve bir DXF çiziminin masaüstü uygulamasında açıldığını doğrular.
ARM64 çalıştırıcılarında açılış kontrolü yayımlanan ARM64 uygulamasıyla yapılır.
