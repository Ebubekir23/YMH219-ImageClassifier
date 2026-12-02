using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core
{
    // Eğitilmiş modeli yükler ve görüntü dosyası için tahmin yapar
    public class GoruntuSiniflandirici : IDisposable
    {
        private readonly MLContext ml = new MLContext();
        private readonly PredictionEngine<GoruntuGirdisi, TahminCiktisi> motor;
        private readonly string[] siniflar;
        private readonly object kilit = new object(); // PredictionEngine aynı anda iki iş parçacığından kullanılamaz

        public IReadOnlyList<string> Siniflar
        {
            get { return siniflar; }
        }

        public GoruntuSiniflandirici(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException($"Model dosyası bulunamadı:\n{modelYolu}\nÖnce ImageClassifier.Egitim projesiyle modeli eğitin.");

            ITransformer siniflandirici;
            try
            {
                siniflandirici = ml.Model.Load(modelYolu, out _);
            }
            catch (Exception hata) when (hata is InvalidOperationException || hata is FormatException || hata is InvalidDataException || hata is ArgumentException)
            {
                throw new InvalidDataException($"Model dosyası okunamadı veya bozuk:\n{modelYolu}", hata);
            }

            // Özellik çıkarıcı + kaydedilmiş sınıflandırıcı tek bir zincirde birleştirilir
            TransformerChain<ITransformer> tamModel = new TransformerChain<ITransformer>(OzellikCikarici.Hazirla(ml), siniflandirici);
            motor = ml.Model.CreatePredictionEngine<GoruntuGirdisi, TahminCiktisi>(tamModel);
            siniflar = SinifAdlariniOku(tamModel);
        }

        public SiniflandirmaSonucu Tahmin(string dosyaYolu)
        {
            if (!File.Exists(dosyaYolu))
                throw new FileNotFoundException($"Görüntü dosyası bulunamadı:\n{dosyaYolu}");
            if (!VeriSeti.GoruntuDosyasiMi(dosyaYolu))
                throw new InvalidDataException("Desteklenmeyen dosya türü. JPG, PNG veya BMP seçin.");

            TahminCiktisi cikti;
            try
            {
                lock (kilit)
                    cikti = motor.Predict(new GoruntuGirdisi { ImagePath = dosyaYolu });
            }
            catch (Exception hata) when (hata is InvalidOperationException || hata is ArgumentException || hata is OutOfMemoryException)
            {
                throw new InvalidDataException($"Görüntü okunamadı; dosya bozuk olabilir:\n{dosyaYolu}", hata);
            }

            List<SinifSkoru> skorlar = new List<SinifSkoru>();
            for (int i = 0; i < siniflar.Length && i < cikti.Score.Length; i++)
                skorlar.Add(new SinifSkoru(siniflar[i], cikti.Score[i]));
            skorlar.Sort((a, b) => b.Olasilik.CompareTo(a.Olasilik));

            return new SiniflandirmaSonucu(dosyaYolu, cikti.PredictedLabel, skorlar[0].Olasilik, skorlar);
        }

        // Score sütunundaki her sayının hangi sınıfa ait olduğu, sütunun "slot" adlarında saklıdır
        private string[] SinifAdlariniOku(ITransformer model)
        {
            DataViewSchema girdiSemasi = ml.Data.LoadFromEnumerable(new List<GoruntuGirdisi>()).Schema;
            DataViewSchema.Column skorSutunu = model.GetOutputSchema(girdiSemasi)[nameof(TahminCiktisi.Score)];

            VBuffer<ReadOnlyMemory<char>> adlar = default;
            skorSutunu.GetSlotNames(ref adlar);
            return adlar.DenseValues().Select(a => a.ToString()).ToArray();
        }

        public void Dispose()
        {
            motor.Dispose();
        }
    }
}
