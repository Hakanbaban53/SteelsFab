# Steel's CAM

Steel’s CAM, CAD, CAM, boru açınımı ve kesim simülasyonu uygulamasıdır. Kaynak kodunu derlemek için .NET 11 SDK gerekir.

## Linux, macOS ve Windows çekirdek derlemesi

Depo kökünde `global.json` içindeki .NET SDK sürümünü kullanın. Linux ve macOS üzerinde test projesi, CAD/CAM, Pipe ve simülatörün taşınabilir `net11.0` hedeflerini derler.

```sh
dotnet build Tests/SteelsCAM.Tests.csproj -c Release -warnaserror
dotnet test --project Tests/SteelsCAM.Tests.csproj -c Release --no-build
```

## Windows masaüstü uygulaması

```powershell
dotnet build SteelsCAM.sln -c Release -warnaserror
dotnet run --project Desktop/SteelsCAM.Desktop.csproj -c Release --no-build
```

Visual Studio’da başlangıç projesi olarak `SteelsCAM.Desktop` projesini ve `net11.0-windows` hedefini seçin. Simülatör ve çalışma zamanı varlıkları derleme sırasında uygulamanın çıktı klasörüne kopyalanır.

Kullanıcı ayarları `%LocalAppData%\SteelsCAM\Profile` altında saklanır. Uygulama kimliği `Assets/Branding/Product.props` dosyasından, ürün ikonları `Assets/Icons/Product` klasöründen gelir.
