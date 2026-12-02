using Microsoft.ML;

namespace ImageClassifier.Core
{
    // Görüntüyü önceden eğitilmiş ResNet18 ağından geçirip 512 sayılık bir özellik vektörüne çevirir.
    // Bu kısım eğitilmez; ResNet18 modeli NuGet paketiyle (DnnImageModels klasörü) gelir.
    public static class OzellikCikarici
    {
        public const int GoruntuBoyutu = 224;

        public static IEstimator<ITransformer> Olustur(MLContext ml)
        {
            return ml.Transforms.LoadImages(outputColumnName: "Image", imageFolder: null, inputColumnName: nameof(GoruntuGirdisi.ImagePath))
                .Append(ml.Transforms.ResizeImages("Image", GoruntuBoyutu, GoruntuBoyutu))
                .Append(ml.Transforms.ExtractPixels("Pixels", "Image"))
                .Append(ml.Transforms.DnnFeaturizeImage("Features",
                    m => m.ModelSelector.ResNet18(ml, m.OutputColumn, m.InputColumn), "Pixels"));
        }

        // Öğrenilecek parametresi olmadığı için boş veriyle "eğitilir"
        public static ITransformer Hazirla(MLContext ml)
        {
            IDataView bos = ml.Data.LoadFromEnumerable(new List<GoruntuGirdisi>());
            return Olustur(ml).Fit(bos);
        }
    }
}
