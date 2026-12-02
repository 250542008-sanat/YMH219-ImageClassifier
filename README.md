# YMH219-ImageClassifier

C# Windows Forms ve ML.NET kullanılarak geliştirilmiş, seçilen bir görüntüyü eğitilmiş makine öğrenmesi modeliyle sınıflandırarak tahmin edilen kategoriyi ve tüm sınıflara ait güven skorlarını gösteren masaüstü uygulaması.

## Kullanılan Teknolojiler ve NuGet Paketleri

- **C# / .NET Windows Forms**
- **Microsoft.ML** (`LbfgsMaximumEntropy` çok sınıflı sınıflandırma)
- **System.Drawing** (görüntü işleme, yeniden boyutlandırma ve özellik çıkarımı)

## Veri Seti ve Eğitim Ortamı

- **Veri Seti:** Uygulama içerisindeki `VeriSetiUretici` sınıfı ile oluşturulan 3 kategorili sentetik görüntü veri seti (kategori başına 30 adet olmak üzere toplam 90 eğitim görseli ve 6 test görseli).
- **Kategoriler (Sınıflar):** `Daire`, `Kare`, `Ucgen`
- **Özellik Çıkarımı:** Görüntüler 32x32 piksel boyutuna ölçeklenerek gri tonlamalı normalize özellik vektörüne (1024 özellik) dönüştürülür.
- **Eğitim Ortamı:** Local CPU — ML.NET kod tabanlı eğitim pipeline'ı (%80 eğitim / %20 test ayrımı) ve eğitilmiş modelin `model.zip` olarak diske kaydedilmesi.

## Proje Mimarisi

- `GoruntuModelleri.cs`: Girdi (`GoruntuGirdisi`), ham tahmin (`HamTahmin`), sınıf skoru (`SinifSkoru`) ve sonuç (`TahminSonucu`) veri modelleri.
- `GoruntuSiniflandirici.cs`: Görüntüden özellik çıkaran (`GoruntuOzellikCikarici`), örnek veri seti oluşturan (`VeriSetiUretici`) ve ML.NET modelini eğiten/yükleyen/tahmin yapan (`GoruntuSiniflandirici`) sınıflar.
- `Form1.cs`: Kullanıcı arayüzü, dosya seçimi, görsel önizleme, tahmin sonuçlarının gösterimi ve hata yönetimi.

## Kurulum ve Çalıştırma Adımları

1. Bu depoyu yerel bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/250542008-sanat/YMH219-ImageClassifier.git
   ```
2. `ImageClassifier.sln` dosyasını Visual Studio ile açın.
3. NuGet paketlerinin geri yüklenmesini bekleyin (gerekirse **Restore NuGet Packages** seçeneğini kullanın).
4. Platform hedefini **x64** olarak seçip `F5` tuşu veya **Başlat** butonu ile uygulamayı çalıştırın.
5. Uygulama açıldığında sırasıyla:
   - **1. Veri Seti Oluştur ve Modeli Eğit** butonuna basarak modeli eğitin.
   - **2. Görüntü Seç** butonundan test görsellerinden birini seçin.
   - **3. Tahmin Et** butonuna basarak tahmin edilen sınıfı ve güven skorlarını görüntüleyin.

## Uygulamanın Temel Özellikleri

- **Tek Tıkla Veri Seti ve Model Eğitimi:** Uygulama içinden veri setini oluşturup ML.NET modelini eğitme, doğruluk oranını hesaplama ve modeli kaydetme.
- **Görüntü Seçme ve Önizleme:** `.jpg`, `.png` veya `.bmp` formatındaki görüntüleri `PictureBox` üzerinde önizleme.
- **Sınıflandırma ve Güven Skorları:** Tahmin edilen etiketi, en yüksek güven skorunu ve tüm sınıfların olasılık dağılımını listeleme.
- **Hata Yönetimi:** Eksik model, seçilmemiş görsel veya bozuk dosya durumlarında kullanıcıyı bilgilendirerek uygulamanın çökmesini önleme.

## Ekran Görüntüleri

### Tahmin Örneği 1
![Tahmin Örneği 1](screenshots/tahmin1.png)

### Tahmin Örneği 2
![Tahmin Örneği 2](screenshots/tahmin2.png)

### Tahmin Örneği 3
![Tahmin Örneği 3](screenshots/tahmin3.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca eğitimde kullanılan geometrik şekil kategorileri (`Daire`, `Kare`, `Ucgen`) arasında tahmin yapabilir; veri seti dışındaki karmaşık fotoğraflarda güven skoru düşebilir veya hatalı sınıflandırma yapılabilir.
- Küçük ölçekli sentetik veri seti ve temel piksel vektörü kullanıldığı için, gerçek dünya nesneleri için derin öğrenme (CNN / transfer learning) tabanlı bir model ve daha büyük veri seti gereklidir.

## Geliştirici

Mustafa Şahingöz - 250542008
