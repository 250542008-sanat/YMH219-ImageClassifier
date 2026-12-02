using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier
{
    public static class GoruntuOzellikCikarici
    {
        public static float[] OzellikCikar(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
                throw new FileNotFoundException("Seçilen görüntü dosyası bulunamadı.", dosyaYolu);

            try
            {
                byte[] dosyaBaytlari = File.ReadAllBytes(dosyaYolu);
                using var bellekAkisi = new MemoryStream(dosyaBaytlari);
                using var orijinal = new Bitmap(bellekAkisi);
                using var kucuk = new Bitmap(GoruntuGirdisi.Genislik, GoruntuGirdisi.Yukseklik);

                using (var g = Graphics.FromImage(kucuk))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(orijinal, 0, 0, GoruntuGirdisi.Genislik, GoruntuGirdisi.Yukseklik);
                }

                float[] ozellikler = new float[GoruntuGirdisi.OzellikBoyutu];
                int indeks = 0;

                for (int y = 0; y < GoruntuGirdisi.Yukseklik; y++)
                {
                    for (int x = 0; x < GoruntuGirdisi.Genislik; x++)
                    {
                        Color p = kucuk.GetPixel(x, y);
                        float gri = (0.299f * p.R + 0.587f * p.G + 0.114f * p.B) / 255f;
                        ozellikler[indeks++] = 1f - gri;
                    }
                }

                return ozellikler;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException)
            {
                throw new InvalidOperationException("Geçersiz veya bozuk görüntü dosyası seçildi.", ex);
            }
        }
    }

    public static class VeriSetiUretici
    {
        private static readonly string[] Kategoriler = { "Daire", "Kare", "Ucgen" };

        public static void OrnekVeriSetiOlustur(string veriSetiKlasoru, string testKlasoru, int kategoriBasinaAdet = 30)
        {
            var rastgele = new Random(42);
            Directory.CreateDirectory(veriSetiKlasoru);
            Directory.CreateDirectory(testKlasoru);

            foreach (string kategori in Kategoriler)
            {
                string altKlasor = Path.Combine(veriSetiKlasoru, kategori);
                Directory.CreateDirectory(altKlasor);

                for (int i = 1; i <= kategoriBasinaAdet; i++)
                {
                    string dosya = Path.Combine(altKlasor, $"{kategori.ToLower()}_{i:D2}.png");
                    SekilCizVeKaydet(kategori, dosya, rastgele);
                }

                for (int t = 1; t <= 2; t++)
                {
                    string testDosya = Path.Combine(testKlasoru, $"test_{kategori.ToLower()}_{t}.png");
                    SekilCizVeKaydet(kategori, testDosya, rastgele);
                }
            }
        }

        private static void SekilCizVeKaydet(string sekil, string kayitYolu, Random rnd)
        {
            const int boyut = 128;
            using var bmp = new Bitmap(boyut, boyut);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(rnd.Next(235, 256), rnd.Next(235, 256), rnd.Next(235, 256)));

            Color renk = Color.FromArgb(rnd.Next(20, 140), rnd.Next(20, 140), rnd.Next(20, 140));
            using var firca = new SolidBrush(renk);

            int kenar = rnd.Next(66, 90);
            int x = (boyut - kenar) / 2 + rnd.Next(-8, 9);
            int y = (boyut - kenar) / 2 + rnd.Next(-8, 9);

            if (sekil == "Daire")
            {
                g.FillEllipse(firca, x, y, kenar, kenar);
            }
            else if (sekil == "Kare")
            {
                g.FillRectangle(firca, x, y, kenar, kenar);
            }
            else
            {
                Point[] noktalar =
                {
                    new Point(x + kenar / 2, y),
                    new Point(x, y + kenar),
                    new Point(x + kenar, y + kenar)
                };
                g.FillPolygon(firca, noktalar);
            }

            bmp.Save(kayitYolu, ImageFormat.Png);
        }
    }

    public class GoruntuSiniflandirici
    {
        private readonly MLContext _mlContext = new MLContext(seed: 42);
        private ITransformer? _model;
        private PredictionEngine<GoruntuGirdisi, HamTahmin>? _tahminMotoru;

        public string ModelYolu { get; }
        public bool ModelHazir => _tahminMotoru != null;

        public GoruntuSiniflandirici(string modelYolu)
        {
            ModelYolu = modelYolu;
        }

        public (int toplamGorsel, int kategoriSayisi, double dogruluk) EgitVeKaydet(string veriSetiKlasoru)
        {
            if (!Directory.Exists(veriSetiKlasoru))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı: " + veriSetiKlasoru);

            var desteklenenUzantilar = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp" };
            var veriler = new List<GoruntuGirdisi>();
            var klasorler = Directory.GetDirectories(veriSetiKlasoru);

            if (klasorler.Length < 2)
                throw new InvalidOperationException("Eğitim için en az 2 kategori klasörü gereklidir.");

            foreach (string klasor in klasorler)
            {
                string etiket = Path.GetFileName(klasor);
                foreach (string dosya in Directory.GetFiles(klasor))
                {
                    if (!desteklenenUzantilar.Contains(Path.GetExtension(dosya)))
                        continue;

                    veriler.Add(new GoruntuGirdisi
                    {
                        Etiket = etiket,
                        Ozellikler = GoruntuOzellikCikarici.OzellikCikar(dosya)
                    });
                }
            }

            if (veriler.Count < 4)
                throw new InvalidOperationException("Eğitim için yeterli görüntü bulunamadı.");

            IDataView tumVeri = _mlContext.Data.LoadFromEnumerable(veriler);
            var bolunmus = _mlContext.Data.TrainTestSplit(tumVeri, testFraction: 0.2, seed: 42);

            var pipeline = _mlContext.Transforms.Conversion
                .MapValueToKey(outputColumnName: "Label", inputColumnName: nameof(GoruntuGirdisi.Etiket))
                .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                    labelColumnName: "Label",
                    featureColumnName: nameof(GoruntuGirdisi.Ozellikler)))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var testModeli = pipeline.Fit(bolunmus.TrainSet);
            var testTahminleri = testModeli.Transform(bolunmus.TestSet);
            var metrikler = _mlContext.MulticlassClassification.Evaluate(testTahminleri);

            _model = pipeline.Fit(tumVeri);
            _mlContext.Model.Save(_model, tumVeri.Schema, ModelYolu);
            _tahminMotoru = _mlContext.Model.CreatePredictionEngine<GoruntuGirdisi, HamTahmin>(_model);

            return (veriler.Count, klasorler.Length, metrikler.MacroAccuracy);
        }

        public bool ModeliYukle()
        {
            if (!File.Exists(ModelYolu))
                return false;

            _model = _mlContext.Model.Load(ModelYolu, out _);
            _tahminMotoru = _mlContext.Model.CreatePredictionEngine<GoruntuGirdisi, HamTahmin>(_model);
            return true;
        }

        public TahminSonucu TahminEt(string goruntuYolu)
        {
            if (_tahminMotoru == null)
                throw new InvalidOperationException("Eğitilmiş model yüklü değil. Önce modeli eğitin.");

            var girdi = new GoruntuGirdisi
            {
                Ozellikler = GoruntuOzellikCikarici.OzellikCikar(goruntuYolu)
            };

            HamTahmin ham = _tahminMotoru.Predict(girdi);
            var tumSkorlar = new List<SinifSkoru>();

            VBuffer<ReadOnlyMemory<char>> etiketler = default;
            var skorKolonu = _tahminMotoru.OutputSchema.GetColumnOrNull("Score");

            if (skorKolonu.HasValue && skorKolonu.Value.HasSlotNames())
            {
                skorKolonu.Value.GetSlotNames(ref etiketler);
                var etiketDizisi = etiketler.DenseValues().Select(v => v.ToString()).ToArray();

                for (int i = 0; i < ham.Skorlar.Length && i < etiketDizisi.Length; i++)
                {
                    tumSkorlar.Add(new SinifSkoru
                    {
                        Etiket = etiketDizisi[i],
                        Olasilik = ham.Skorlar[i]
                    });
                }
            }
            else
            {
                for (int i = 0; i < ham.Skorlar.Length; i++)
                {
                    tumSkorlar.Add(new SinifSkoru
                    {
                        Etiket = $"Sınıf {i + 1}",
                        Olasilik = ham.Skorlar[i]
                    });
                }
            }

            tumSkorlar = tumSkorlar.OrderByDescending(s => s.Olasilik).ToList();
            float enYuksekSkor = tumSkorlar.FirstOrDefault()?.Olasilik ?? 0f;

            return new TahminSonucu
            {
                TahminEdilenEtiket = ham.TahminEdilenEtiket,
                GuvenSkoru = enYuksekSkor,
                TumSkorlar = tumSkorlar
            };
        }
    }
}
