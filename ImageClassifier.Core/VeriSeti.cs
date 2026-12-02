namespace ImageClassifier.Core
{
    // Klasör düzeninden etiketli görüntü listesi oluşturur: her alt klasörün adı bir kategoridir.
    //   VeriSeti/daisy/*.jpg, VeriSeti/roses/*.jpg ...
    public static class VeriSeti
    {
        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

        public static List<GoruntuGirdisi> KlasordenYukle(string kokKlasor)
        {
            if (!Directory.Exists(kokKlasor))
                throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı: {kokKlasor}");

            List<GoruntuGirdisi> liste = new List<GoruntuGirdisi>();
            foreach (string kategoriKlasoru in Directory.GetDirectories(kokKlasor).OrderBy(k => k))
            {
                string etiket = Path.GetFileName(kategoriKlasoru);
                foreach (string dosya in Directory.GetFiles(kategoriKlasoru).Where(GoruntuDosyasiMi).OrderBy(f => f))
                    liste.Add(new GoruntuGirdisi { ImagePath = dosya, Label = etiket });
            }

            int kategoriSayisi = liste.Select(g => g.Label).Distinct().Count();
            if (kategoriSayisi < 2)
                throw new InvalidOperationException($"Veri setinde en az iki kategori (alt klasör) olmalı; bulunan: {kategoriSayisi}.");
            return liste;
        }

        // Her kategoriden karışık sırayla 'egitimAdedi' kadarını eğitime, sonraki 'testAdedi' kadarını teste ayırır
        public static (List<GoruntuGirdisi> Egitim, List<GoruntuGirdisi> Test) Bol(List<GoruntuGirdisi> tum, int egitimAdedi, int testAdedi, int tohum = 1)
        {
            Random rastgele = new Random(tohum);
            List<GoruntuGirdisi> egitim = new List<GoruntuGirdisi>();
            List<GoruntuGirdisi> test = new List<GoruntuGirdisi>();

            foreach (IGrouping<string, GoruntuGirdisi> kategori in tum.GroupBy(g => g.Label))
            {
                List<GoruntuGirdisi> karisik = kategori.OrderBy(_ => rastgele.Next()).ToList();
                egitim.AddRange(karisik.Take(egitimAdedi));
                test.AddRange(karisik.Skip(egitimAdedi).Take(testAdedi));
            }
            return (egitim, test);
        }

        public static bool GoruntuDosyasiMi(string dosya)
        {
            return Uzantilar.Contains(Path.GetExtension(dosya).ToLowerInvariant());
        }
    }
}
