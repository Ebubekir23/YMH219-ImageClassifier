namespace ImageClassifier.Core
{
    public class SinifSkoru
    {
        public string Etiket { get; }
        public float Olasilik { get; } // 0..1

        public SinifSkoru(string etiket, float olasilik)
        {
            Etiket = etiket;
            Olasilik = olasilik;
        }
    }

    public class SiniflandirmaSonucu
    {
        public string DosyaYolu { get; }
        public string Etiket { get; }
        public float Guven { get; }                       // tahmin edilen sınıfın olasılığı
        public IReadOnlyList<SinifSkoru> TumSkorlar { get; } // büyükten küçüğe

        public SiniflandirmaSonucu(string dosyaYolu, string etiket, float guven, IReadOnlyList<SinifSkoru> tumSkorlar)
        {
            DosyaYolu = dosyaYolu;
            Etiket = etiket;
            Guven = guven;
            TumSkorlar = tumSkorlar;
        }
    }
}
