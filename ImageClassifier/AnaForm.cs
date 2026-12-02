using System.Text;
using ImageClassifier.Core;

namespace ImageClassifier
{
    public partial class AnaForm : Form
    {
        private GoruntuSiniflandirici? siniflandirici;
        private string? modelHatasi;
        private bool calisiyor;                          // tahmin veya toplu işlem sürüyor
        private CancellationTokenSource? topluIptal;

        // Tek ve toplu tahminlerin hepsi burada tutulur; tablo ve CSV buradan üretilir
        private readonly List<SiniflandirmaSonucu> sonuclar = new List<SiniflandirmaSonucu>();

        public AnaForm()
        {
            InitializeComponent();
        }

        private async void AnaForm_Load(object? sender, EventArgs e)
        {
            DurumGoster("Model yükleniyor...", Color.SteelBlue);
            ButonlariGuncelle();

            string modelYolu = Path.Combine(AppContext.BaseDirectory, "Model", "model.zip");
            try
            {
                // ResNet18 ağının yüklenmesi birkaç saniye sürebilir; arayüz donmasın diye arka planda
                siniflandirici = await Task.Run(() => new GoruntuSiniflandirici(modelYolu));
                string kategoriler = string.Join(", ", siniflandirici.Siniflar.Select(EtiketSozlugu.Goster));
                DurumGoster($"Hazır - kategoriler: {kategoriler}", Color.SeaGreen);
            }
            catch (Exception hata) when (hata is FileNotFoundException || hata is InvalidDataException || hata is InvalidOperationException)
            {
                modelHatasi = hata.Message;
                DurumGoster("Model yüklenemedi", Color.Firebrick);
                HataGoster(hata.Message);
            }
            ButonlariGuncelle();
        }

        // ---------- Tek görüntü ----------

        private async void btnGorselSec_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog pencere = new OpenFileDialog())
            {
                pencere.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                if (!ResmiGoster(pencere.FileName))
                    return;

                calisiyor = true;
                ButonlariGuncelle();
                DurumGoster("Tahmin ediliyor...", Color.DarkOrange);
                try
                {
                    SiniflandirmaSonucu sonuc = await Task.Run(() => siniflandirici!.Tahmin(pencere.FileName));
                    SonucuGoster(sonuc);
                    SonucEkle(sonuc);
                    DurumGoster($"Tahmin: {EtiketSozlugu.Goster(sonuc.Etiket)} (%{sonuc.Guven * 100:F1})", Color.SeaGreen);
                }
                catch (Exception hata) when (hata is FileNotFoundException || hata is InvalidDataException)
                {
                    DurumGoster("Tahmin yapılamadı", Color.Firebrick);
                    HataGoster(hata.Message);
                }
                finally
                {
                    calisiyor = false;
                    ButonlariGuncelle();
                }
            }
        }

        // Resim dosyayı kilitlemesin diye bellekte bir kopyası gösterilir
        private bool ResmiGoster(string dosya)
        {
            try
            {
                using (FileStream akis = File.OpenRead(dosya))
                using (Image resim = Image.FromStream(akis))
                {
                    Image? eski = pbGoruntu.Image;
                    pbGoruntu.Image = new Bitmap(resim);
                    eski?.Dispose();
                }
                return true;
            }
            catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException || hata is ArgumentException || hata is OutOfMemoryException)
            {
                HataGoster($"Görüntü açılamadı; dosya bozuk veya resim değil:\n{dosya}");
                return false;
            }
        }

        private void SonucuGoster(SiniflandirmaSonucu sonuc)
        {
            lblTahmin.Text = EtiketSozlugu.Goster(sonuc.Etiket);
            lblGuven.Text = $"Güven: %{sonuc.Guven * 100:F1}   ({Path.GetFileName(sonuc.DosyaYolu)})";

            lvSkorlar.BeginUpdate();
            lvSkorlar.Items.Clear();
            foreach (SinifSkoru skor in sonuc.TumSkorlar)
            {
                ListViewItem satir = new ListViewItem(EtiketSozlugu.Goster(skor.Etiket));
                satir.SubItems.Add($"%{skor.Olasilik * 100:F1}");
                satir.SubItems.Add(new string('█', (int)Math.Round(skor.Olasilik * 12)));
                lvSkorlar.Items.Add(satir);
            }
            lvSkorlar.EndUpdate();
        }

        // ---------- Toplu tahmin ----------

        private async void btnKlasor_Click(object? sender, EventArgs e)
        {
            // Toplu işlem sürerken aynı düğme "Durdur" olarak çalışır
            if (topluIptal != null)
            {
                topluIptal.Cancel();
                return;
            }

            string klasor;
            using (FolderBrowserDialog pencere = new FolderBrowserDialog())
            {
                pencere.Description = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin (alt klasörler dahil)";
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;
                klasor = pencere.SelectedPath;
            }

            List<string> dosyalar;
            try
            {
                dosyalar = Directory.EnumerateFiles(klasor, "*.*", SearchOption.AllDirectories).Where(VeriSeti.GoruntuDosyasiMi).ToList();
            }
            catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
            {
                HataGoster($"Klasör okunamadı:\n{hata.Message}");
                return;
            }

            if (dosyalar.Count == 0)
            {
                MessageBox.Show(this, "Seçilen klasörde JPG, PNG veya BMP görüntü bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await TopluTahminEt(dosyalar);
        }

        private async Task TopluTahminEt(List<string> dosyalar)
        {
            topluIptal = new CancellationTokenSource();
            calisiyor = true;
            btnKlasor.Text = "Durdur";
            prbToplu.Maximum = dosyalar.Count;
            prbToplu.Value = 0;
            prbToplu.Visible = true;
            ButonlariGuncelle();

            int hataSayisi = 0;
            int islenen = 0;
            int ilkYeniSatir = dgvToplu.Rows.Count;
            CancellationToken iptal = topluIptal.Token;
            foreach (string dosya in dosyalar)
            {
                if (iptal.IsCancellationRequested)
                    break;

                try
                {
                    SiniflandirmaSonucu sonuc = await Task.Run(() => siniflandirici!.Tahmin(dosya));
                    SonucEkle(sonuc);
                }
                catch (Exception hata) when (hata is FileNotFoundException || hata is InvalidDataException)
                {
                    hataSayisi++; // bozuk dosya atlanır, toplu işlem devam eder
                }

                islenen++;
                prbToplu.Value = islenen;
                DurumGoster($"Toplu tahmin: {islenen} / {dosyalar.Count}", Color.DarkOrange);
            }

            bool durduruldu = iptal.IsCancellationRequested;
            topluIptal.Dispose();
            topluIptal = null;
            calisiyor = false;
            btnKlasor.Text = "Klasörü Toplu Tahmin Et...";
            prbToplu.Visible = false;
            ButonlariGuncelle();

            // Toplu işlemin ilk sonucu açılır
            if (dgvToplu.Rows.Count > ilkYeniSatir)
            {
                dgvToplu.CurrentCell = dgvToplu.Rows[ilkYeniSatir].Cells[0];
                SeciliSatiriGoster();
            }

            string ozet = $"{islenen - hataSayisi} görüntü tahmin edildi" + (hataSayisi > 0 ? $", {hataSayisi} dosya okunamadı" : "");
            DurumGoster((durduruldu ? "Toplu tahmin durduruldu: " : "Toplu tahmin bitti: ") + ozet, Color.SeaGreen);
        }

        // ---------- Tahmin geçmişi ve CSV ----------

        private void SonucEkle(SiniflandirmaSonucu sonuc)
        {
            sonuclar.Add(sonuc);
            int satir = dgvToplu.Rows.Add(Path.GetFileName(sonuc.DosyaYolu), EtiketSozlugu.Goster(sonuc.Etiket), $"%{sonuc.Guven * 100:F1}");
            dgvToplu.Rows[satir].Tag = sonuc;
            dgvToplu.Rows[satir].Cells[0].ToolTipText = sonuc.DosyaYolu;
            dgvToplu.FirstDisplayedScrollingRowIndex = satir;
            ButonlariGuncelle();
        }

        private void dgvToplu_SelectionChanged(object? sender, EventArgs e)
        {
            if (!calisiyor)
                SeciliSatiriGoster();
        }

        private void SeciliSatiriGoster()
        {
            if (dgvToplu.CurrentRow?.Tag is not SiniflandirmaSonucu sonuc)
                return;

            if (ResmiGoster(sonuc.DosyaYolu))
                SonucuGoster(sonuc);
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Filter = "CSV dosyası (*.csv)|*.csv";
                pencere.FileName = $"tahminler_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(pencere.FileName, CsvOlustur(), new UTF8Encoding(true)); // BOM: Excel Türkçe karakterleri doğru açsın
                    DurumGoster($"{sonuclar.Count} sonuç kaydedildi: {Path.GetFileName(pencere.FileName)}", Color.SeaGreen);
                }
                catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
                {
                    HataGoster($"Dosya kaydedilemedi:\n{hata.Message}");
                }
            }
        }

        // Excel'in Türkçe ayarında açılabilmesi için ayırıcı noktalı virgül
        private string CsvOlustur()
        {
            List<string> siniflar = siniflandirici!.Siniflar.ToList();
            StringBuilder csv = new StringBuilder();
            csv.AppendLine("Dosya;Tahmin;Guven;" + string.Join(";", siniflar.Select(EtiketSozlugu.Goster)));

            foreach (SiniflandirmaSonucu sonuc in sonuclar)
            {
                IEnumerable<string> skorlar = siniflar.Select(s => sonuc.TumSkorlar.First(t => t.Etiket == s).Olasilik.ToString("0.0000"));
                csv.AppendLine($"\"{sonuc.DosyaYolu}\";{EtiketSozlugu.Goster(sonuc.Etiket)};{sonuc.Guven:0.0000};{string.Join(";", skorlar)}");
            }
            return csv.ToString();
        }

        // ---------- Ortak ----------

        private void ButonlariGuncelle()
        {
            bool hazir = siniflandirici != null;
            btnGorselSec.Enabled = hazir && !calisiyor;
            btnKlasor.Enabled = hazir && (!calisiyor || topluIptal != null);
            btnKaydet.Enabled = hazir && !calisiyor && sonuclar.Count > 0;
        }

        private void DurumGoster(string metin, Color renk)
        {
            lblDurum.Text = metin;
            lblDurum.BackColor = renk;
        }

        private void HataGoster(string mesaj)
        {
            MessageBox.Show(this, mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            topluIptal?.Cancel();
            siniflandirici?.Dispose();
        }
    }
}
