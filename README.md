# SteelsFab

SteelsFab, CAD, CAM, boru açınımı ve kesim simülasyonu uygulamasıdır. Kaynak kodunu derlemek için .NET 11 SDK gerekir.

## Windows, Linux ve macOS

Depo kökünde `global.json` içindeki SDK'yı kullanarak tam çözümü derleyin. Avalonia masaüstü uygulaması ve simülatör `net11.0` hedefini kullanır.

```sh
dotnet build SteelsFab.sln -c Release -warnaserror
dotnet run --project Desktop/SteelsFab.Desktop.csproj -c Release --no-build
```

Visual Studio’da başlangıç projesi olarak `SteelsFab.Desktop` projesini seçin. Derleme, simülatörü ve çalışma zamanı varlıklarını masaüstü uygulamasının çıktı klasörüne kopyalar. Linux ve macOS’ta fiziksel yazıcılar sistemin CUPS hizmetiyle kullanılır.

Uygulama ayarları platformun yerel uygulama verisi dizininde, `SteelsFab/Profile` altında saklanır. Geçici doğrulamalar için `STEELSFAB_PROFILE_ROOT` değişkenine mutlak bir klasör yolu verin.

## Pipe, CAD, CAM ve G-code

Pipe'ta **2D pattern** görünümündeki seçili açınımı CAD'e kopyalayabilir veya CAM'e parça olarak gönderebilirsiniz. CAD çizimini ya da seçili nesneleri çizim alanının sağ tık menüsünden CAM'e gönderin. CAM'de **G-code dışa aktar** için sacın takım yolunu üretin. Çıktı yazıldıktan sonra aynı dosyayı simülatörde açabilirsiniz.

- **G-code XY önizleme (.gcode)**, programlanmış XY hareketlerini gösterir. Yazıcı G17, G20/G21, G90, G91.1, G0–G3, I/J, varsa kayıtlı F ve M30 kullanır. Genel önizleme dosyası makineye özgü kesim, ateşleme veya yükseklik komutları içermez.
- Okuyucu ayrıca G91, G90.1, modal hareket, satır numaraları, yorumlar, tek başına `%` satırları ve M2'yi kabul eder. I/J ile tam daire okunabilir. R yayları, başka eksen veya düzlemler, koordinat dönüşümleri ve tanınmayan M kodları satır numarasıyla bildirilir.
- **AJAN G-code (.CAM veya .NC)**, AJAN'ın M7/M8 kesim ve M9/M10 markalama sınırlarını kullanır. Yazıcı koordinatları milimetre olarak en fazla üç ondalıkla yazar. `.NC` dosyası ESSI de içerebilir. Uygulama biçimi içerikten ayırır. `.CCM` CAM çalışma verisidir.
- CAD, desteklenen programın ilerlemeli hareketlerini düzenlenebilir XY yol olarak açar. Bu yol takım payını ve giriş/çıkış hareketlerini içerebilir. Nominal parçayı CAD çiziminde ve yerleşimi NEST projesinde saklayın.
- Bağımsız simülatör, seçiciden veya komut satırından `.mpg`, `.nc`, `.cam` ve `.gcode` açar. G-code önizlemesindeki süre, simülatörün hareket hızlarına göre hesaplanır.
- Bağımsız Android simülatörü bu programları sistem paylaşım menüsünden alabilir. Yüklü programın **Paylaş** düğmesi dosyayı Android Share sheet üzerinden MIME türü ve salt-okunur `FileProvider` URI'siyle gönderir.

## ARM64

Windows için `win-arm64`, Linux için `linux-arm64`, Apple Silicon için `osx-arm64` hedefini kullanın.

```sh
dotnet publish Desktop/SteelsFab.Desktop.csproj -c Release -r win-arm64 --self-contained
```

`Desktop/bin/Release/net11.0/<RID>/publish/` klasörü masaüstü uygulamasını, aynı mimarideki simülatörü ve .NET çalışma zamanını içerir.

## Testler

```sh
dotnet test --project Tests/SteelsFab.Tests.csproj -c Release --no-build
```

CI, üç platformda tam çözümü derler, testleri çalıştırır ve bir DXF çiziminin masaüstü uygulamasında açıldığını doğrular.
ARM64 çalıştırıcılarında açılış kontrolü yayımlanan ARM64 uygulamasıyla yapılır.

## Masaüstü paketleri ve güncellemeler

`.github/workflows/release.yml` iş akışı elle çalıştırıldığında (**Actions > Release Desktop > Run workflow**)
Windows x64/ARM64, Linux x64/ARM64 ve macOS x64/ARM64 masaüstü paketlerini üretir.
Android için yalnızca yeni nesil ARM64 APK hedefi çalışır. Release APK'sı CAD/CAM uygulamasını ve uygulama içinde açılan kesim simülatörünü içerir.
Windows’ta Inno Setup ile `.exe` ve WiX Toolset ile `.msi`, Linux’ta `.deb`, `.rpm`
ve Arch Linux `.pkg.tar.zst`, macOS’ta `.pkg` ve entegre simülatörlü Android uygulaması için imzalı `.apk` üretilir.
İş akışı önce çözümü ve testleri çalıştırır, sonra paketleri taslak GitHub sürümüne yükler.
Her hedef için SHA-256 bilgisi oluşturulur ve `updater.json` içinde birleştirilir.
Payload ve metadata RSA-SHA256 ile imzalanır. Bunun için GitHub’daki `release` ortamında (yalnızca `main` dalına açık) secret olarak
`STEELSFAB_UPDATE_PRIVATE_KEY_BASE64` tanımlanmalı ve karşılık gelen public key
`Assets/Updates/updater.pub` dosyasında bulunmalıdır. Yeni anahtar oluşturmak için
`openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:3072 -aes-256-cbc -out private.pem` ve
`openssl rsa -in private.pem -pubout -out Assets/Updates/updater.pub` komutları kullanılabilir.
Android işi ayrıca `STEELSFAB_ANDROID_KEYSTORE_BASE64` ve
`STEELSFAB_SIGNING_PASSWORD` secret’larını kullanır. Bu parola hem güncelleme anahtarını hem keystore’u korur. Keystore PKCS12 biçiminde,
anahtar adı `steelsfab` olmalıdır.
Uygulama güncellemeyi açılışta ve dört saatte bir arar; arama, ön sürümler ve atlanan sürüm **Güncellemeler** penceresinden ayarlanır.
Her kurulum kendi paketini alır: Windows'ta kurulum ya da MSI, Linux'ta dosyanın sahibi olan `dpkg`, `rpm` veya `pacman`, Android'de APK.
Paket yöneticisiyle kurulmamış kopyalar yalnızca yeni sürümü haber verir. İndirilen paket kurulmadan önce imzasıyla doğrulanır.
Android bir APK'yı ancak aynı anahtarla imzalanmışsa ve sürüm kodu daha yüksekse günceller; sürüm kodu `ApplicationRelease` değerinden hesaplanır.
Bu yüzden her yayında sürüm numarası yükseltilmeli ve keystore değiştirilmemelidir.
Portable hedefi bu akışa dahil değildir. Android tarafında yalnızca `android-arm64`
paketi üretilir. Eski ARMv7, x86 ve x64 Android hedefleri çalıştırılmaz.
