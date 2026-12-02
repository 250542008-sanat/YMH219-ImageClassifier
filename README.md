# YMH219-ImageClassifier

C# Windows Forms ve ML.NET kullanýlarak geliþtirilmiþ, seçilen bir görüntüyü eðitilmiþ makine öðrenmesi modeliyle sýnýflandýrarak tahmin edilen kategoriyi ve tüm sýnýflara ait güven skorlarýný gösteren masaüstü uygulamasý.

## Kullanýlan Teknolojiler ve NuGet Paketleri

- **C# / .NET Windows Forms**
- **Microsoft.ML** (`LbfgsMaximumEntropy` çok sýnýflý sýnýflandýrma)
- **System.Drawing** (görüntü iþleme, yeniden boyutlandýrma ve özellik çýkarýmý)

## Veri Seti ve Eðitim Ortamý

- **Veri Seti:** Uygulama içerisindeki `VeriSetiUretici` sýnýfý ile oluþturulan 3 kategorili sentetik görüntü veri seti (kategori baþýna 30 adet olmak üzere toplam 90 eðitim görseli ve 6 test görseli).
- **Kategoriler (Sýnýflar):** `Daire`, `Kare`, `Ucgen`
- **Özellik Çýkarýmý:** Görüntüler 32x32 piksel boyutuna ölçeklenerek gri tonlamalý normalize özellik vektörüne (1024 özellik) dönüþtürülür.
- **Eðitim Ortamý:** Local CPU — ML.NET kod tabanlý eðitim pipeline'ý (%80 eðitim / %20 test ayrýmý) ve eðitilmiþ modelin `model.zip` olarak diske kaydedilmesi.

## Proje Mimarisi

- `GoruntuModelleri.cs`: Girdi (`GoruntuGirdisi`), ham tahmin (`HamTahmin`), sýnýf skoru (`SinifSkoru`) ve sonuç (`TahminSonucu`) veri modelleri.
- `GoruntuSiniflandirici.cs`: Görüntüden özellik çýkaran (`GoruntuOzellikCikarici`), örnek veri seti oluþturan (`VeriSetiUretici`) ve ML.NET modelini eðiten/yükleyen/tahmin yapan (`GoruntuSiniflandirici`) sýnýflar.
- `Form1.cs`: Kullanýcý arayüzü, dosya seçimi, görsel önizleme, tahmin sonuçlarýnýn gösterimi ve hata yönetimi.

## Kurulum ve Çalýþtýrma Adýmlarý

1. Bu depoyu yerel bilgisayarýnýza klonlayýn:
   ```bash
   git clone [https://github.com/250542008-sanat/YMH219-ImageClassifier.git](https://github.com/250542008-sanat/YMH219-ImageClassifier.git)
   ```
2. `ImageClassifier.sln` dosyasýný Visual Studio ile açýn.
3. NuGet paketlerinin geri yüklenmesini bekleyin (gerekirse **Restore NuGet Packages** seçeneðini kullanýn).
4. Platform hedefini **x64** olarak seçip `F5` tuþu veya **Baþlat** butonu ile uygulamayý çalýþtýrýn.
5. Uygulama açýldýðýnda sýrasýyla:
   - **1. Veri Seti Oluþtur ve Modeli Eðit** butonuna basarak modeli eðitin.
   - **2. Görüntü Seç** butonundan test görsellerinden birini seçin.
   - **3. Tahmin Et** butonuna basarak tahmin edilen sýnýfý ve güven skorlarýný görüntüleyin.

## Uygulamanýn Temel Özellikleri

- **Tek Týkla Veri Seti ve Model Eðitimi:** Uygulama içinden veri setini oluþturup ML.NET modelini eðitme, doðruluk oranýný hesaplama ve modeli kaydetme.
- **Görüntü Seçme ve Önizleme:** `.jpg`, `.png` veya `.bmp` formatýndaki görüntüleri `PictureBox` üzerinde önizleme.
- **Sýnýflandýrma ve Güven Skorlarý:** Tahmin edilen etiketi, en yüksek güven skorunu ve tüm sýnýflarýn olasýlýk daðýlýmýný listeleme.
- **Hata Yönetimi:** Eksik model, seçilmemiþ görsel veya bozuk dosya durumlarýnda kullanýcýyý bilgilendirerek uygulamanýn çökmesini önleme.

## Ekran Görüntüleri

### Tahmin Örneði 1
![Tahmin Örneði 1](screenshots/tahmin1.png)

### Tahmin Örneði 2
![Tahmin Örneði 2](screenshots/tahmin2.png)

### Tahmin Örneði 3
![Tahmin Örneði 3](screenshots/tahmin3.png)

## Bilinen Sýnýrlamalar / Geliþtirme Notlarý

- Model yalnýzca eðitimde kullanýlan geometrik þekil kategorileri (`Daire`, `Kare`, `Ucgen`) arasýnda tahmin yapabilir; veri seti dýþýndaki karmaþýk fotoðraflarda güven skoru düþebilir veya hatalý sýnýflandýrma yapýlabilir.
- Küçük ölçekli sentetik veri seti ve temel piksel vektörü kullanýldýðý için, gerçek dünya nesneleri için derin öðrenme (CNN / transfer learning) tabanlý bir model ve daha büyük veri seti gereklidir.

## Geliþtirici

Mustafa Þahingöz - 250542008