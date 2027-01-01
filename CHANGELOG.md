# Değişiklikler

## 0.1.5 (2027-01-01)

Bu sürümde ortak kesim tamamlandı, CAD'de döndürme ve hizalama geldi, kayıtlı işler ve yerleştirme hızlandı.

**Güncellemeden önce okuyun:** 0.1.4'te kaydedilen bazı dosyalar bu sürümde açılmıyor. Lazım olanları önce 0.1.4'te dışa aktarın.
- **.NEST işleri ve levha stoğu:** Dosya biçimi değişti. Eski işleri 0.1.4'te açıp ESSI ya da DXF olarak kaydedin. Yeni .NEST dosyaları da 0.1.4'te açılmaz.
- **CCA ve PIPE çizimleri:** 0.1.4'te açıp DXF olarak kaydedin. Çizimler ve borular artık yalnızca DXF olarak kaydediliyor.

### Yenilikler
- **Otomatik Ortak Kesim:** Kalan parçaları ikişer eşler, çiftleri kendisi yerleştirir ve ortak kenarı bir kez keser.
- **Manuel Ortak Kesim:** Bir parçanın kenarını seçin, kopyaları imleci izleyerek yan yana dizilsin. İkisi de CAM > Ortak kesim menüsünde.
- **Döndürme tutamacı:** Seçimin üstündeki tutamacı çekerek döndürün, 15 derecenin katlarında tutar.
- **Hizalama:** Birden çok parça seçiliyken hizalayın, ortalayın ya da eşit aralıkla dizin. Toplu ölçü ve konum da yazabilirsiniz.
- **Çekerek çizme:** Dikdörtgen, daire, çizgi, elips ve çokgen parmakla ya da fareyle tek seferde çizilir.
- **.NEST dosyaları:** Kendi simgesi var, Linux ve macOS'ta da SteelsFab ile açılabiliyor.

### İyileştirmeler
- Kayıtlı yerleşim ve çizimler daha çabuk açılıyor. Çok parçalı işlerde yerleştirme ve takım yolu da hızlandı.
- CAD parça listesi döndürülmüş ve aynalanmış plakaları eşleriyle sayıyor, delikleri farklı olanları ayırıyor.
- Cetvel sayıları her yakınlıkta okunuyor, ızgarada yuvarlak değerler daha belirgin.
- Telefonda dokunurken titreyen parmak şekli yerinden oynatmıyor.
- Boru açınımını DXF kaydederken parça adı öneriliyor.
- Android'de .NEST kaydı dosyanın nereye yazılacağını soruyor.

### Düzeltmeler
- **Boru bağlantıları:** Eksenel, radyal, çoklu boru ve düzlem şablonlarında ana borudaki üst üste binen delikler artık tek kesim hattı.
- **Makine dosyası:** Dil değiştirdikten sonra dışa aktarma sessizce başarısız olmuyor.
- **ESSI + PDF:** Var olan PDF raporunun üstüne sormadan yazmıyor.
- **Ortak kesim:** Dikdörtgen ortak kesim levha boyutunu açık çizimden alıyor.
- **Geri al:** Parçanın tamamına verilen pah geri alınabiliyor. Silinmiş yazı ve artık parçada hata vermiyor.
- **CAM:** Esc, fareyle döndürmeyi gerçekten iptal ediyor.
- **Simülasyon:** Delme işaretinden sonraki boşta hareket levha köşesinden değil işaretten başlıyor.
- **Spline ve yay:** Uzunluk ya da açı yazınca uç nokta imleci izliyor.
- Büyüt düğmesine bastıktan sonra klavye kısayolları çalışmaya devam ediyor.
- Eski ya da bozuk bir .NEST dosyası açılınca uygulama kapanmıyor, nedenini yazıyor.
- Arka planda süren "Yaya çevir" işlemi bitince ya da iptal edilince gerçekten duruyor.

## 0.1.4 (2026-12-31)

Bu sürümde telefon ve tablet kullanımı elden geçti, pencereler hızlandı ve güncelleme Android'e de geldi.

**Android kullanıyorsanız:** 0.1.3 kendini güncelleyemez. Bu sürümü bir kez elle indirip eskisinin üstüne kurun, sonrakiler uygulamanın içinden gelir.

### Yenilikler
- **Çoklu seçim:** Şekle ya da parçaya basılı tutun, sonra diğerlerine dokunun. Parmağınızı sürükleyerek kutuyla da seçebilirsiniz.
- **CAD telefonda ve tablette:** Yeni yerleşim, parmağa uygun düğmeler, parmağı izleyen büyüteç.
- **CAD araçları:** Kenardan mesafe, ölçme ve delik çemberi.
- **CAM telefonda:** Sac listesi ve parça ekleme kartlarla.
- **Menüler:** Telefonda üstte dosya işlemleri, altta çizim ve kesim araçları.
- **Güncelleme:** Android dahil her kurulum kendi paketini indirir. Bir sürümü atlayabilir, otomatik kontrolü kapatabilirsiniz.

### İyileştirmeler
- Ayarlar ve boru ekranı daha hızlı açılıyor. Bilgisayarda uygulamanın kendisi de.
- Klavye telefonda kendiliğinden açılmıyor.
- Hatalı Arapça çeviriler düzeltildi.

### Düzeltmeler
- Android'de Geri tuşu açık çizimi kapatmıyor.
- Güncellemeden vazgeçince uygulama kapanmıyor.
- Yuvarlatılmış köşeli DXF önizlemesi ve AJAN .NC/.CAM dosyalarının açılması düzeltildi.
- "Hata bildir" doğru sayfayı açıyor.
