using System.Diagnostics;
using System.Text;
using ImageClassifier.Core;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Egitim
{
    // Modeli kodla eğiten konsol programı.
    // Kullanım: dotnet run --project ImageClassifier.Egitim -- [veriSetiKlasoru] [kategoriBasinaEgitim] [kategoriBasinaTest]
    class Program
    {
        static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string kok = ProjeKokKlasoru();
            string veriSeti = args.Length > 0 ? args[0] : Path.Combine(kok, "VeriSeti");
            int egitimAdedi = args.Length > 1 ? int.Parse(args[1]) : 400;
            int testAdedi = args.Length > 2 ? int.Parse(args[2]) : 100;
            string modelYolu = Path.Combine(kok, "Model", "model.zip");
            string raporYolu = Path.Combine(kok, "Model", "egitim_raporu.txt");

            try
            {
                List<GoruntuGirdisi> tum = VeriSeti.KlasordenYukle(veriSeti);
                (List<GoruntuGirdisi> egitim, List<GoruntuGirdisi> test) = VeriSeti.Bol(tum, egitimAdedi, testAdedi);

                StringBuilder rapor = new StringBuilder();
                void Yaz(string satir) { Console.WriteLine(satir); rapor.AppendLine(satir); }

                Yaz($"Eğitim tarihi      : {DateTime.Now:dd.MM.yyyy HH:mm}");
                Yaz($"Veri seti          : TensorFlow flower_photos ({tum.Count} görüntü)");
                Yaz($"Kategoriler        : {string.Join(", ", tum.Select(g => g.Label).Distinct())}");
                Yaz($"Eğitim / test      : {egitim.Count} / {test.Count} görüntü (kategori başına {egitimAdedi} / {testAdedi})");
                Yaz($"Yöntem             : ResNet18 özellik çıkarıcı (ONNX) + L-BFGS Maximum Entropy");
                Yaz($"Donanım            : CPU ({Environment.ProcessorCount} mantıksal çekirdek)");

                Stopwatch sure = Stopwatch.StartNew();
                ModelEgitici egitici = new ModelEgitici();
                IDataView egitimOzellikleri = egitici.OzellikleriCikar(egitim);
                ITransformer model = egitici.Egit(egitimOzellikleri);
                Yaz($"Eğitim süresi      : {sure.Elapsed.TotalSeconds:F1} sn");

                MulticlassClassificationMetrics olcum = egitici.Degerlendir(model, egitici.OzellikleriCikar(test));
                Yaz($"Doğruluk (micro)   : {olcum.MicroAccuracy:P1}");
                Yaz($"Doğruluk (macro)   : {olcum.MacroAccuracy:P1}");
                Yaz($"Log-loss           : {olcum.LogLoss:F3}");
                Yaz("");
                Yaz("Karışıklık matrisi (satır: gerçek, sütun: tahmin):");
                Yaz(olcum.ConfusionMatrix.GetFormattedConfusionTable());

                egitici.Kaydet(model, egitimOzellikleri, modelYolu);
                File.WriteAllText(raporYolu, rapor.ToString(), new UTF8Encoding(true));
                Console.WriteLine($"Model kaydedildi: {modelYolu} ({new FileInfo(modelYolu).Length / 1024} KB)");
                return 0;
            }
            catch (Exception hata) when (hata is DirectoryNotFoundException || hata is InvalidOperationException || hata is IOException)
            {
                Console.Error.WriteLine($"HATA: {hata.Message}");
                Console.Error.WriteLine("Veri setini README'deki adımlarla proje kökündeki VeriSeti klasörüne çıkarın.");
                return 1;
            }
        }

        private static string ProjeKokKlasoru()
        {
            DirectoryInfo? klasor = new DirectoryInfo(AppContext.BaseDirectory);
            while (klasor != null)
            {
                if (klasor.GetFiles("*.slnx").Length > 0)
                    return klasor.FullName;
                klasor = klasor.Parent;
            }
            return Directory.GetCurrentDirectory();
        }
    }
}
