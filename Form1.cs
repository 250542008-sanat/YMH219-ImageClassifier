using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly string _veriSetiKlasoru;
        private readonly string _testKlasoru;
        private readonly GoruntuSiniflandirici _siniflandirici;
        private string? _seciliGoruntuYolu;

        private PictureBox _pbGoruntu = null!;
        private Button _btnEgit = null!;
        private Button _btnGoruntuSec = null!;
        private Button _btnTahminEt = null!;
        private Label _lblTahmin = null!;
        private Label _lblGuven = null!;
        private Label _lblDurum = null!;
        private ListBox _lstSkorlar = null!;

        public Form1()
        {
            InitializeComponent();

            string kokKlasor = AppDomain.CurrentDomain.BaseDirectory;
            _veriSetiKlasoru = Path.Combine(kokKlasor, "dataset");
            _testKlasoru = Path.Combine(kokKlasor, "test_gorselleri");
            string modelYolu = Path.Combine(kokKlasor, "model.zip");

            _siniflandirici = new GoruntuSiniflandirici(modelYolu);

            ArayuzuOlustur();
            ModeliBaslangictaYukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "YMH219 - ML.NET Görüntü Sýnýflandýrma";
            Size = new Size(820, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            _pbGoruntu = new PictureBox
            {
                Location = new Point(24, 24),
                Size = new Size(380, 380),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            _btnEgit = new Button
            {
                Text = "1. Veri Seti Oluþtur ve Modeli Eðit",
                Location = new Point(430, 24),
                Size = new Size(345, 44),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnEgit.Click += BtnEgit_Click;

            _btnGoruntuSec = new Button
            {
                Text = "2. Görüntü Seç (.jpg / .png / .bmp)",
                Location = new Point(430, 80),
                Size = new Size(345, 42),
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnGoruntuSec.Click += BtnGoruntuSec_Click;

            _btnTahminEt = new Button
            {
                Text = "3. Tahmin Et",
                Location = new Point(430, 134),
                Size = new Size(345, 44),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnTahminEt.Click += BtnTahminEt_Click;

            _lblTahmin = new Label
            {
                Text = "Tahmin: -",
                Location = new Point(430, 198),
                Size = new Size(345, 34),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            _lblGuven = new Label
            {
                Text = "Güven Skoru: -",
                Location = new Point(430, 234),
                Size = new Size(345, 26),
                Font = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            var lblSkorBaslik = new Label
            {
                Text = "Tüm Sýnýflarýn Güven Skorlarý:",
                Location = new Point(430, 272),
                Size = new Size(345, 22),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _lstSkorlar = new ListBox
            {
                Location = new Point(430, 298),
                Size = new Size(345, 106),
                Font = new Font("Consolas", 10.5f)
            };

            _lblDurum = new Label
            {
                Text = "Hazýr. Baþlamak için önce modeli eðitin.",
                Location = new Point(24, 424),
                Size = new Size(750, 32),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            Controls.AddRange(new Control[]
            {
                _pbGoruntu, _btnEgit, _btnGoruntuSec, _btnTahminEt,
                _lblTahmin, _lblGuven, lblSkorBaslik, _lstSkorlar, _lblDurum
            });
        }

        private void ModeliBaslangictaYukle()
        {
            try
            {
                if (_siniflandirici.ModeliYukle())
                {
                    _lblDurum.Text = "Kayýtlý model yüklendi. Görüntü seçip tahmin yapabilirsiniz.";
                }
            }
            catch (Exception ex)
            {
                _lblDurum.Text = "Model yüklenemedi: " + ex.Message;
            }
        }

        private void BtnEgit_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _lblDurum.Text = "Veri seti oluþturuluyor ve ML.NET modeli eðitiliyor...";
                Application.DoEvents();

                VeriSetiUretici.OrnekVeriSetiOlustur(_veriSetiKlasoru, _testKlasoru, kategoriBasinaAdet: 30);
                var (toplamGorsel, kategoriSayisi, dogruluk) = _siniflandirici.EgitVeKaydet(_veriSetiKlasoru);

                _lblDurum.Text = $"Eðitim tamamlandý: {kategoriSayisi} kategori, {toplamGorsel} görsel | Test Doðruluðu: %{dogruluk * 100:F1}";
                MessageBox.Show(
                    $"Model baþarýyla eðitildi ve kaydedildi!\n\n" +
                    $"Kategori Sayýsý: {kategoriSayisi} (Daire, Kare, Ucgen)\n" +
                    $"Eðitim Görseli: {toplamGorsel}\n" +
                    $"Doðruluk Oraný: %{dogruluk * 100:F1}\n\n" +
                    $"Hazýr test görselleri þu klasöre kaydedildi:\n{_testKlasoru}",
                    "Eðitim Tamamlandý",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _lblDurum.Text = "Eðitim hatasý oluþtu.";
                MessageBox.Show("Model eðitimi sýrasýnda hata oluþtu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnGoruntuSec_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Sýnýflandýrýlacak Görüntüyü Seçin",
                Filter = "Görüntü Dosyalarý|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.*"
            };

            if (Directory.Exists(_testKlasoru))
                dialog.InitialDirectory = _testKlasoru;

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                byte[] baytlar = File.ReadAllBytes(dialog.FileName);
                using var akis = new MemoryStream(baytlar);
                using var gecici = Image.FromStream(akis);

                _pbGoruntu.Image?.Dispose();
                _pbGoruntu.Image = new Bitmap(gecici);
                _seciliGoruntuYolu = dialog.FileName;

                _lblTahmin.Text = "Tahmin: -";
                _lblGuven.Text = "Güven Skoru: -";
                _lstSkorlar.Items.Clear();
                _lblDurum.Text = "Seçilen dosya: " + Path.GetFileName(dialog.FileName);
            }
            catch (Exception ex)
            {
                _seciliGoruntuYolu = null;
                MessageBox.Show("Geçersiz veya bozuk görüntü dosyasý:\n" + ex.Message, "Dosya Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTahminEt_Click(object? sender, EventArgs e)
        {
            if (!_siniflandirici.ModelHazir)
            {
                MessageBox.Show("Önce '1. Veri Seti Oluþtur ve Modeli Eðit' butonuna basýn.", "Model Bulunamadý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_seciliGoruntuYolu) || !File.Exists(_seciliGoruntuYolu))
            {
                MessageBox.Show("Lütfen önce geçerli bir görüntü seçin.", "Görüntü Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                TahminSonucu sonuc = _siniflandirici.TahminEt(_seciliGoruntuYolu);

                _lblTahmin.Text = $"Tahmin: {sonuc.TahminEdilenEtiket}";
                _lblGuven.Text = $"Güven Skoru: %{sonuc.GuvenSkoru * 100:F2}";

                _lstSkorlar.Items.Clear();
                foreach (var skor in sonuc.TumSkorlar)
                {
                    _lstSkorlar.Items.Add($"{skor.Etiket,-10} : %{skor.Olasilik * 100:F2}");
                }

                _lblDurum.Text = $"Tahmin tamamlandý -> {sonuc.TahminEdilenEtiket} (%{sonuc.GuvenSkoru * 100:F2})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahmin sýrasýnda hata oluþtu:\n" + ex.Message, "Tahmin Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
