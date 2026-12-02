# Slime Island

Unity ile geliştirilmiş 2D **aksiyon roguelike hayatta kalma** oyunu. Sakarya Üniversitesi Bilgisayar Mühendisliği BSM 498 Bitirme Çalışması (2023-2024 Bahar, danışman Prof. Dr. Cemil Öz) kapsamında hazırlanmıştır.

![Slime Island poster](docs/poster/poster.png)

## İndir ve Oyna

**[Son sürümü indir (Windows)](https://github.com/fiiratturan/Bitirme/releases/latest)**

1. Releases sayfasından `SlimeIsland-Windows.zip` dosyasını indirin.
2. Zip'i bir klasöre çıkarın.
3. `SlimeIsland/bitirmeproje.exe` dosyasını çalıştırın.

## Oyun Hakkında

Bir adada, her turda rastgele noktalarda doğup üzerinize gelen slime'lara karşı hayatta kalmaya çalışırsınız. Karakterin etrafında dönen **Fire**, **Nature** ve **Water** küreleri düşmanlara otomatik olarak hasar verir. Düşman öldürdükçe deneyim puanı kazanır, seviye atlar ve yeteneklerinizi geliştirirsiniz.

### Oynanış

- **Turlar**: Oyun turlardan oluşur. Her turda düşmanlar haritada rastgele yerlerde doğar ve oyuncuya doğru ilerler. Hangi turda olduğunuz ekranın üst ortasında gösterilir.
- **Element ve direnç sistemi**: Üç saldırı türü vardır: Fire, Nature, Water. Düşmanların dirençleri rastgele oluşur; kırmızı düşmanlar Fire'a, yeşil düşmanlar Nature'a, mavi düşmanlar Water'a dayanıklıdır ve o türden daha az hasar alır.
- **Can sistemi**: 6 canınız vardır; hepsi bittiğinde oyun tamamen biter (kalıcı ölüm). Canlar her tur başında yenilenir. Düşmanlardan düşük ihtimalle düşen eti toplamak canı tamamen doldurur.
- **Seviye atlama / yetenek geliştirme**: Her seviyede Fire, Nature ve Water kürelerinin boyutunu büyütebilir, son seviyeye ulaşan yeteneği **Evolve** ile daha güçlü hale getirebilirsiniz. Tüm yetenekleri etkileyen dönüş hızı, saldırı alanı, oyuncu hızı ve eşya düşme oranı geliştirmeleri de vardır.
- **Hasar geliştirme**: Her tur sonunda 10 yetenek puanıyla Fire, Nature ve Water hasarlarını artırırsınız.
- **HUD**: Sol üstte can, seviye ve deneyim çubuğu görünür.

### Kontroller

| Tuş | İşlem |
|---|---|
| `W` `A` `S` `D` veya yön tuşları | Karakteri hareket ettir |
| Fare | Geliştirme menülerinde seçim yap |

Saldırılar otomatiktir; karakterin etrafında dönen küreler temas ettiği düşmanlara hasar verir.

## Ekran Görüntüleri

| Oyun içi | Yetenek geliştirme |
|---|---|
| ![Oyun içi](docs/poster/gorseller/oyun-ici.png) | ![Yetenek geliştirme](docs/poster/gorseller/yetenek-gelistirme.png) |
| **Düşmanlar** | **Can ve seviye** |
| ![Düşmanlar](docs/poster/gorseller/dusmanlar.png) | ![Can sistemi](docs/poster/gorseller/can-sistemi.png) |

## Kullanılan Teknolojiler

- **Unity 2022.3.5f1** (2D, Tilemap, Animator, AudioSource/AudioMixer, UI)
- **C#**
- **GIMP**: sprite ve görsel düzenleme
- Hazır 2D asset paketleri (karakter, yetenek efektleri, zemin ve dalga animasyonları)

## Klasör Yapısı

```
Assets/
├── Scenes/                 # StartScreen, CharacterScreen, MainScene
├── Script/
│   ├── Player/             # Hareket, seviye, istatistikler, kamera takibi
│   ├── Enemy/              # Düşman, hareket, doğma noktaları, rastgele direnç
│   ├── Elemental/          # Fire/Nature/Water hasarı, karakter etrafında dönen küreler
│   ├── Round/              # Tur yönetimi ve tur sonu istatistik hesabı
│   ├── SkillScreen/        # Seviye atlayınca yetenek geliştirme
│   ├── Stat/               # Ana ve element istatistikleri
│   ├── Items/              # Düşen eşyalar (can yenileyen et)
│   ├── Singleton/          # GameManager
│   └── ...                 # Menüler, GameOver, arayüzler, yardımcılar
├── Prefabs/, Animations/, Sounds/, Fonts/, Backgrounds/
└── Assets/                 # Hazır sprite ve UI paketleri
Packages/                   # Unity paket listesi (manifest.json)
ProjectSettings/            # Unity proje ayarları
docs/
├── poster/
│   ├── poster.pdf          # Bitirme posteri
│   ├── poster.pptx         # Posterin kaynak dosyası
│   ├── poster.png          # README için poster görseli
│   └── gorseller/          # Posterde kullanılan ekran görüntüleri
├── sunum/
│   └── bitirme-sunum.pptx  # Bitirme sunumu
└── tez/
    └── bitirme-tezi.pdf    # Bitirme tezi
SlimeIslandTrailer_Final.mp4  # Oyun fragmanı (Git LFS)
```

Derlenmiş oyun repoda tutulmaz, [Releases](https://github.com/fiiratturan/Bitirme/releases) sayfasından indirilir.

## Projeyi Unity'de Açma

1. Unity Hub ile **Unity 2022.3.5f1** sürümünü kurun.
2. Unity Hub'da **Add project from disk** ile repo klasörünü seçin. İlk açılışta `Library/` klasörü yeniden oluşturulacağı için yükleme birkaç dakika sürebilir.
3. `Assets/Scenes/StartScreen.unity` sahnesini açıp **Play** ile çalıştırın. Sahne sırası: StartScreen → CharacterScreen → MainScene.
4. Windows build'i için **File > Build Settings > Build** kullanın.

## Geliştirici

Fırat Turan
