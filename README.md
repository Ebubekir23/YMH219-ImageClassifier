# YMH219-ImageClassifier

ML.NET ile görüntü sınıflandırma yapan Windows Forms uygulaması. Model, çiçek fotoğraflarından oluşan etiketli bir veri setiyle **kodla eğitilmiştir**; uygulama seçilen bir görüntünün hangi çiçek türüne ait olduğunu tahmin eder ve tüm sınıfların olasılıklarını gösterir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 10, Windows Forms
- `Microsoft.ML` 6.0 — model eğitimi ve tahmin
- `Microsoft.ML.ImageAnalytics` 6.0 — görüntü yükleme, yeniden boyutlandırma, piksel çıkarma
- `Microsoft.ML.DnnImageFeaturizer.ResNet18` 0.24 + `Microsoft.ML.OnnxTransformer` 6.0 + `Microsoft.ML.OnnxRuntime` 1.32 — önceden eğitilmiş ResNet18 ağı ile özellik çıkarma

## Model ve Veri Seti

| Bilgi | Değer |
|---|---|
| Veri seti | TensorFlow [flower_photos](https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz) (3670 görüntü, CC-BY lisanslı) |
| Kategoriler (5) | Papatya (daisy), Karahindiba (dandelion), Gül (roses), Ayçiçeği (sunflowers), Lale (tulips) |
| Eğitim / test | Kategori başına 400 / 100 görüntü (toplam 2000 / 500) |
| Yöntem | Transfer öğrenme: ResNet18 (ONNX) ile 512 boyutlu özellik çıkarma + L-BFGS Maximum Entropy çok sınıflı sınıflandırıcı |
| Eğitim ortamı | CPU (GPU kullanılmadı), eğitim süresi yaklaşık 36 saniye |
| Test doğruluğu | **%89,0** (micro ve macro), log-loss 0,320 |

Ayrıntılı sonuç ve karışıklık matrisi: [`Model/egitim_raporu.txt`](Model/egitim_raporu.txt). En çok karışan sınıflar lale ile güldür.

Kaydedilen model (`Model/model.zip`, ~8 KB) yalnızca eğitilen sınıflandırıcıyı içerir; ResNet18 ağı NuGet paketiyle gelir. Bu sayede model repoda bulunur ve uygulama yeniden eğitim yapmadan çalışır.

## Proje Yapısı

| Proje / Sınıf | Görevi |
|---|---|
| `ImageClassifier.Core` | Ortak sınıf kütüphanesi |
| `OzellikCikarici` | Görüntüyü yükler, 224x224 yapar ve ResNet18 ile özellik vektörüne çevirir |
| `VeriSeti` | Klasör düzeninden etiketli görüntü listesi oluşturur, eğitim/test olarak böler |
| `ModelEgitici` | Sınıflandırıcıyı eğitir, test verisiyle değerlendirir, modeli kaydeder |
| `GoruntuSiniflandirici` | Kaydedilmiş modeli yükler, görüntü için tahmin yapar; dosya ve model hatalarını anlaşılır istisnalara çevirir |
| `SiniflandirmaSonucu`, `SinifSkoru` | Tahmin edilen etiket, güven ve tüm sınıfların olasılıkları |
| `ImageClassifier.Egitim` | Modeli eğiten konsol programı |
| `ImageClassifier` | Windows Forms arayüzü |

## Kurulum ve Çalıştırma

Gereksinimler: Windows 10/11 (64 bit), .NET 10 SDK (Visual Studio 2026 ".NET masaüstü geliştirme" iş yüküyle gelir).

**Uygulamayı çalıştırma** (eğitilmiş model repoda olduğu için veri seti gerekmez):

- Visual Studio: `ImageClassifier.slnx` → başlangıç projesi `ImageClassifier` → `Ctrl+F5`
- Komut satırı:

```bash
dotnet run --project ImageClassifier
```

**Modeli yeniden eğitme (isteğe bağlı):**

1. [flower_photos.tgz](https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz) dosyasını indirip içindeki kategori klasörlerini (`daisy`, `dandelion`...) proje kökündeki `VeriSeti` klasörüne çıkarın. Bu klasör `.gitignore` ile repodan hariçtir.
2. Eğitimi çalıştırın; `Model/model.zip` ve `Model/egitim_raporu.txt` yeniden oluşturulur:

```bash
dotnet run --project ImageClassifier.Egitim
```

İsteğe bağlı parametreler: `[veriSetiKlasoru] [kategoriBasinaEgitim] [kategoriBasinaTest]` (varsayılan 400 ve 100). Kendi veri setinizle eğitmek için her kategoriyi ayrı bir alt klasöre koymanız yeterlidir.

## Özellikler

- **Görüntü Seç** ile JPG/PNG/BMP açma; görüntü PictureBox'ta gösterilir
- Tahmin edilen kategori ve güven skoru (olasılık)
- Tüm sınıfların olasılıklarının çubuklarla listelenmesi
- **Klasörü Toplu Tahmin Et**: bir klasördeki (alt klasörler dahil) tüm görüntüleri sırayla tahmin eder; ilerleme çubuğu ve **Durdur** desteği
- Tahmin geçmişi tablosu; satıra tıklayınca o görüntü ve skorları yeniden gösterilir
- Sonuçları **CSV** dosyasına kaydetme (dosya, tahmin, güven ve her sınıfın olasılığı)
- Hata yönetimi: model dosyası yok veya bozuksa, görüntü bulunamazsa, desteklenmeyen veya bozuk dosya seçilirse uygulama kapanmaz, kullanıcıya mesaj gösterilir; toplu tahminde bozuk dosyalar atlanır

## Ekran Görüntüleri

Tek görüntü tahmini ve tüm sınıfların olasılıkları:

![Tek görüntü tahmini](docs/ekran1.png)

Klasör üzerinde toplu tahmin:

![Toplu tahmin](docs/ekran2.png)

## Bilinen Sınırlamalar

- Model yalnızca 5 çiçek türünü tanır; başka bir nesnenin fotoğrafı da bu 5 sınıftan birine atanır ("bilinmiyor" sınıfı yoktur).
- Lale ve gül fotoğrafları birbirine en çok karışan sınıflardır (test setinde 12 lale gül olarak tahmin edildi).
- Uygulama açılırken ResNet18 ağının yüklenmesi birkaç saniye sürer.
- Yalnızca Windows'ta (64 bit) çalışır.

## Geliştirici

Ebubekir Yılmaz – 250541051
