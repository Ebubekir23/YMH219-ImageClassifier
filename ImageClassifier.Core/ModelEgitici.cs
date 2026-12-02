using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core
{
    // Transfer öğrenme: ResNet18 özelliklerinin üzerine çok sınıflı bir sınıflandırıcı eğitir.
    // Kaydedilen dosyada yalnızca bu küçük sınıflandırıcı bulunur (ResNet18 her seferinde paketten yüklenir).
    public class ModelEgitici
    {
        private readonly MLContext ml;
        private readonly ITransformer ozellikCikarici;

        public ModelEgitici(int tohum = 1)
        {
            ml = new MLContext(seed: tohum);
            ozellikCikarici = OzellikCikarici.Hazirla(ml);
        }

        // Görüntüler bir kez ResNet18'den geçirilip bellekte tutulur; eğitim bu özellikler üzerinde döner
        public IDataView OzellikleriCikar(List<GoruntuGirdisi> goruntuler)
        {
            IDataView ham = ml.Data.LoadFromEnumerable(goruntuler);
            return ml.Data.Cache(ozellikCikarici.Transform(ham), nameof(GoruntuGirdisi.Label), "Features");
        }

        public ITransformer Egit(IDataView ozellikler)
        {
            IEstimator<ITransformer> siniflandirici = ml.Transforms.Conversion.MapValueToKey("LabelKey", nameof(GoruntuGirdisi.Label))
                .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy("LabelKey", "Features"))
                .Append(ml.Transforms.Conversion.MapKeyToValue(nameof(TahminCiktisi.PredictedLabel)));

            return siniflandirici.Fit(ozellikler);
        }

        public MulticlassClassificationMetrics Degerlendir(ITransformer model, IDataView testOzellikleri)
        {
            return ml.MulticlassClassification.Evaluate(model.Transform(testOzellikleri), "LabelKey");
        }

        public void Kaydet(ITransformer model, IDataView ozellikler, string dosyaYolu)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dosyaYolu))!);
            ml.Model.Save(model, ozellikler.Schema, dosyaYolu);
        }
    }
}
