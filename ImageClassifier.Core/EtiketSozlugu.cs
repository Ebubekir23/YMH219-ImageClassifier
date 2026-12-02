namespace ImageClassifier.Core
{
    // Veri setindeki İngilizce klasör adlarının ekranda gösterilecek Türkçe karşılıkları
    public static class EtiketSozlugu
    {
        private static readonly Dictionary<string, string> turkce = new Dictionary<string, string>
        {
            ["daisy"] = "Papatya",
            ["dandelion"] = "Karahindiba",
            ["roses"] = "Gül",
            ["sunflowers"] = "Ayçiçeği",
            ["tulips"] = "Lale"
        };

        public static string Goster(string etiket)
        {
            return turkce.TryGetValue(etiket, out string? ad) ? ad : etiket;
        }
    }
}
