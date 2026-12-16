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

## Testler

```sh
dotnet test --project Tests/SteelsCAM.Tests.csproj -c Release --no-build
```

CI, üç platformda tam çözümü derler, testleri çalıştırır ve bir DXF çiziminin masaüstü uygulamasında açıldığını doğrular.
