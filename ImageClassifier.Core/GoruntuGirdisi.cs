namespace ImageClassifier.Core
{
    // Modele verilen tek bir görüntü. Eğitimde Label doludur, tahminde boş kalır.
    public class GoruntuGirdisi
    {
        public string ImagePath { get; set; } = "";
        public string Label { get; set; } = "";
    }

    // ML.NET'in tahmin çıktısı: en olası etiket ve her sınıfın olasılığı
    public class TahminCiktisi
    {
        public string PredictedLabel { get; set; } = "";
        public float[] Score { get; set; } = Array.Empty<float>();
    }
}
