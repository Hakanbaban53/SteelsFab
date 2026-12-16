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
