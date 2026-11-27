<div align="center">

<img src="docs/images/ceviz-beyni-logo-v2.png" alt="Ceviz Beyni Maceraları Logo" width="420"/>

<img src="docs/images/ceviz-beyni-on-arka.jpg" alt="Ceviz Beyni - ön ve arka görünüm" width="75%"/>

# 🧠🎩 Ceviz Beyni Maceraları

### *"Efendim, zekâ bende; macera ise her yerde!"*

**Küçük boy, kocaman zeka!**

Sihirli altın şapkalı, kaslı bir beyin kahramanıyla oynanan, bilgisayar için geliştirilmiş hızlı tempolu sonsuz koşu macerası.

![Unity](https://img.shields.io/badge/Unity-URP-black?logo=unity)
![Platform](https://img.shields.io/badge/Platform-PC%20(Windows)-0078D6?logo=windows&logoColor=white)
![Language](https://img.shields.io/badge/C%23-Clean%20Code-239120?logo=csharp&logoColor=white)
![Input](https://img.shields.io/badge/Input-New%20Input%20System-blue)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)
![License](https://img.shields.io/badge/License-Proprietary-red)
![Repo](https://img.shields.io/badge/Repo-Private-lightgrey?logo=github)

[Oyun Hakkında](#-oyun-hakkında) •
[Karakter](#-karakter-ceviz-beyni) •
[Mekanikler](#-oyun-mekanikleri) •
[Mimari](#-mimari) •
[Kurulum](#-kurulum) •
[Yol Haritası](#-yol-haritası)

</div>

---

## 🎮 Oyun Hakkında

**Ceviz Beyni Maceraları**, Unity **URP (Universal Render Pipeline)** ile bilgisayar (PC) için geliştirilen 3D bir video oyunudur. Oyuncu, 3 şeritli bir yolda sürekli ileri koşan **Ceviz Beyni**'ni yönetir; karşıdan gelen ateş toplarından şerit değiştirerek kaçar ya da **sihirli altın şapkasının** gücüyle bir spor arabaya dönüşerek tehlikenin içinden geçip gider.

Proje; temiz kod (Clean Code), SOLID prensipleri ve performans odaklı mimari kararların bir vitrini olarak geliştirilmektedir.

### 📸 Ekran Görüntüleri

<!-- 📸 Aşağıdaki görselleri docs/images/ klasörüne ekleyin -->

| Ana Menü | Oyun İçi | Araba Dönüşümü |
|:---:|:---:|:---:|
| <img src="docs/images/screenshot-menu.png" alt="Ana Menü" width="250"/> | <img src="docs/images/screenshot-gameplay.png" alt="Oyun İçi" width="250"/> | <img src="docs/images/screenshot-car-form.png" alt="Araba Formu" width="250"/> |

### 🎬 Oynanış Videosu / GIF

<!-- 🎬 docs/images/gameplay.gif veya YouTube bağlantısı -->
<p align="center">
  <img src="docs/images/gameplay.gif" alt="Oynanış GIF" width="320"/>
</p>

---

## 🧠 Karakter: Ceviz Beyni

<table>
<tr>
<td width="280" align="center">

<img src="docs/images/ceviz-beyni-on.jpg" alt="Ceviz Beyni" width="260"/>

*Karakter tasarımı*

</td>
<td>

| | |
|---|---|
| **Adı** | Ceviz Beyni |
| **Boy** | 1,30 m |
| **Görünüm** | Buz mavisi ceviz/beyin dokusu, kaslı ve atletik yapı, damarlı kollar ve bacaklar, kahverengi gözler, kırmızı dudaklar |
| **Özel Gücü** | Sihirli altın şapka |
| **Motto** | *"Efendim, zekâ bende; macera ise her yerde!"* |

</td>
</tr>
</table>

### 🖼️ Karakter Galerisi

<table>
<tr>
<td align="center" width="50%">
<img src="docs/images/ceviz-beyni-on.jpg" alt="Ceviz Beyni - ön görünüm" width="100%"/>
<br/><sub><b>Ön görünüm</b></sub>
</td>
<td align="center" width="50%">
<img src="docs/images/ceviz-beyni-arka.jpg" alt="Ceviz Beyni - arka görünüm" width="100%"/>
<br/><sub><b>Arka görünüm</b></sub>
</td>
</tr>
</table>

<p align="center">
  <img src="docs/images/ceviz-beyni-on-arka.jpg" alt="Ceviz Beyni - ön/arka tasarım sayfası" width="80%"/>
  <br/><sub><b>Karakter tasarım sayfası (ön / arka)</b></sub>
</p>

### Kişilik

Çok zeki, konuşkan, esprili ve kendinden emin bir **İstanbul beyefendisi** gibi konuşan Ceviz Beyni, meraklı ve maceracıdır. **Gri bir karakterdir**; tamamen iyi ya da tamamen kötü değildir.

| ❤️ Sevdikleri | ❌ Sevmedikleri |
|---|---|
| Macera | Haksızlık |
| Keşfetmek | Kötü niyetli kişiler |
| Zekâsını kullanmak | Gereksiz engeller |
| Yeni yerler görmek | |
| Özgürlük | |

### 🎩 Sihirli Şapka

Ceviz Beyni'nin altın şapkası ulaşım araçlarına dönüşebilir. Hangi araca dönüşürse dönüşsün, araç Ceviz Beyni'nin **1,30 m boyuna ve kullanımına uygun** şekilde şekillenir.

| Araç | Durum |
|:---:|:---:|
| 🚗 Araba | ✅ Oynanabilir |
| 🚁 Helikopter | 🗓️ Planlanıyor |
| ✈️ Uçak | 🗓️ Planlanıyor |
| 🚌 Otobüs | 🗓️ Planlanıyor |
| 🚆 Tren | 🗓️ Planlanıyor |
| 🚢 Tekne | 🗓️ Planlanıyor |

<!-- 🖼️ DÖNÜŞÜM GÖRSELİ: docs/images/vehicles.png (6 araç yan yana) -->
<p align="center">
  <img src="docs/images/vehicles.png" alt="Dönüşebildiği araçlar" width="90%"/>
</p>

---

## ⚙️ Oyun Mekanikleri

### 🏃 Şerit Sistemi
- Karakter **3 şeritli** yolda sürekli ileri koşar.
- Klavye (**← →** veya **A / D**) ya da gamepad ile şerit değiştirilir.
- Geçiş, kare hızından bağımsız **Lerp** ile pürüzsüz yapılır (30 ve 60 FPS'te aynı hissi verir).
- Yeni Unity **Input System** desteği: klavye ve gamepad.

### 🔥 Ateş Topları (Bölüm 1)
- Karşıdan, oyuncunun ilerisinde **rastgele şeritlerde** ateş topları gelir.
- Performans için **Object Pooling** kullanılır; çalışma anında `Instantiate`/`Destroy` yoktur.
- Havuz dolduğunda spawn atlanır; FPS korunur.

### 🎩 Dönüşüm Mekaniği
Ateş topları yaklaşırken oyuncu **Dönüş** tuşuna (**Boşluk** / gamepad **A**) basar:

1. Altın şapkanın gücü devreye girer ve **partikül efekti** tetiklenir.
2. Ceviz Beyni anında **yüksek çözünürlüklü bir spor arabaya** dönüşür.
3. Araba formunda **hız 2 katına çıkar** (yumuşak geçişle).
4. Araba formunda **ateş toplarından hasar alınmaz**; toplar içinden geçip gider.
5. Süre dolunca Ceviz Beyni'ne geri dönülür; kısa bir bekleme süresi (cooldown) uygulanır ve çıkışta kısa bir koruma süresi verilir.

> Süre, bekleme ve hız çarpanı Inspector'dan ayarlanabilir.

### 📈 Zorluk ve Skor

- **Zorluk eğrisi:** `DifficultyController` koşu süresine göre 0..1 arası bir seviye üretir (`AnimationCurve`, varsayılan 90 sn). Oyuncunun ileri hızı ve ateş topu hızı/sıklığı bu seviyeye göre artar; ayarlar Inspector'dan yapılır.
- **Skor:** Katedilen mesafe (metre) skordur. En yüksek skor `PlayerPrefs` ile saklanır; Game Over panelinde skor ve "Yeni Rekor" rozeti gösterilir.

### 🔁 Oyun Durumları

```mermaid
stateDiagram-v2
    [*] --> Menu
    Menu --> Playing: StartGame
    Playing --> Transformation: Dönüş tuşu
    Transformation --> Playing: Süre doldu
    Playing --> GameOver: Ateş topu çarptı
    Transformation --> GameOver
    GameOver --> Playing: Yeniden başla
    GameOver --> Menu
    Playing --> Menu
```

### 🚪 Açılış Ekranı

Uygulama açılışında karakter logosu ve **© 2026 Furkan Özkan — Tüm hakları saklıdır.** yazısı gösterilir. Bu sırada ana sahne arka planda yüklenir; yükleme süresi splash içinde gizlenir.

---

## 🏗️ Mimari

Proje, sorumlulukları ayıran ve birbirine gevşek bağlı bir yapıyla tasarlanmıştır.

| Prensip | Projedeki Karşılığı |
|---|---|
| **S** – Tek Sorumluluk | `MobileLaneInput` yalnızca girdi okur, `PlayerController` yalnızca hareketi yönetir, `PlayerDamageReceiver` yalnızca hasar kuralını tutar |
| **O** – Açık/Kapalı | Yeni araç formları ve yeni tehlikeler mevcut kodu bozmadan eklenebilir |
| **D** – Bağımlılığın Tersine Çevrilmesi | `ILaneInput` ve `IDamageable` arayüzleri; oyuncu girdinin kaynağını, ateş topu hedefin kim olduğunu bilmez |
| Olay tabanlı iletişim | `GameManager.OnStateChanged` ile sistemler durumu dinler |

### 📁 Klasör Yapısı

```
Assets/
└── _Project/
    ├── Scripts/
    │   ├── Core/          # GameManager, GameState, GameStateExtensions,
    │   │                  # IDifficultyProvider, DifficultyController,
    │   │                  # ScoreTracker, CameraFollow
    │   ├── Player/        # PlayerController, TransformationController,
    │   │                  # PlayerDamageReceiver, ILaneInput, MobileLaneInput,
    │   │                  # ITransformInput, TransformInput,
    │   │                  # IDamageable, PlayerForm
    │   ├── Obstacles/     # Fireball, FireballSpawner
    │   ├── Pooling/       # ObjectPooler<T>
    │   └── UI/            # SplashScreenController, TransformHudController,
    │                      # ScoreHudController, GameOverPanelController
    ├── Prefabs/
    ├── Scenes/
    ├── Art/               # Icons (uygulama ikonu), Branding (logo, splash)
    └── Settings/          # URP Asset'leri
docs/
└── images/                # README görselleri
```

### ⚡ Performans
- **Object Pooling** ile sıfır çalışma anı bellek ayırma (allocation).
- Ateş toplarını **tek döngüde** güncelleme (nesne başına `Update` yok).
- Önbelleğe alınmış `Transform` referansları, `Update` içinde `GetComponent` yok.
- İki model (Ceviz Beyni + Araba) önceden hazır; dönüşümde sadece `SetActive`.
- URP, SRP Batcher uyumlu materyaller ve gerçek zamanlı ışık yerine emissive materyal.

---

## 🚀 Kurulum

### Gereksinimler

| Gereksinim | Sürüm |
|---|---|
| Unity Editor | `X.X.X` (projenin kullandığı sürümü yazın) |
| Render Pipeline | Universal RP |
| Paketler | Input System, Universal RP |
| Windows Build Support | Windows (Mono veya IL2CPP) modülü (Unity Hub ile) |

### Adımlar

```bash
# 1. Depoyu klonla (özel depo: erişim yetkisi ve kimlik doğrulama gerekir)
git clone https://github.com/<kullanici-adi>/ceviz-beyni-maceralari.git
cd ceviz-beyni-maceralari
```

1. **Unity Hub**'da *Add > Add project from disk* ile klasörü seç.
2. Belirtilen Unity sürümüyle projeyi aç. İlk açılışta paketler otomatik yüklenir.
3. **Project Settings > Player > Other Settings > Active Input Handling** değerini **Input System Package (New)** yap.
4. `Assets/_Project/Scenes/` altındaki ana sahneyi aç ve **Play**'e bas.
5. Oyunu **← →** / **A D** tuşlarıyla oynayabilirsin.

### 🖥️ PC Sürümü Oluşturma

1. **File > Build Settings** menüsünden platformu **Windows, Mac, Linux**'a çevir (*Switch Platform*), hedefi **Windows** seç.
2. **Player Settings** altında şirket/ürün adını ve **Default Icon**'u ayarla.
3. **Build** ile `.exe` oluştur veya **Build And Run** kullan.

---

## 🎛️ Kontroller

| Eylem | Klavye | Gamepad |
|---|---|---|
| Sola şerit değiştir | `←` / `A` | D-Pad sol / Sol analog sola |
| Sağa şerit değiştir | `→` / `D` | D-Pad sağ / Sol analog sağa |
| Dönüş (araba formu) | `Boşluk` | `A` (Güney) tuşu |

> Girdi bağlamaları kodda tanımlıdır (`MobileLaneInput`, `TransformInput`); ekrandaki butonlar için `RequestLeft()`, `RequestRight()` ve `Request()` UI `OnClick`'e bağlanabilir.

---

## 🗺️ Yol Haritası

- [x] GameManager ve durum makinesi (Menü, Oyun İçi, Dönüşüm, Game Over)
- [x] 3 şeritli koşu ve Lerp ile şerit değiştirme
- [x] Object Pooling ile ateş topu sistemi
- [x] Araba dönüşümü (2x hız, hasar almama, partikül efekti)
- [x] Klavye/gamepad girdisi, Dönüş tuşu UI'ı, bekleme göstergesi ve süre barı
- [x] Zorluk eğrisi (zamanla artan hız ve sıklık)
- [x] Skor / mesafe sistemi (en yüksek skor PlayerPrefs'te saklanır, Game Over paneli)
- [ ] Sonsuz yol parçaları (pooling ile)
- [ ] Helikopter, Uçak, Otobüs, Tren ve Tekne dönüşümleri
- [ ] Ses efektleri ve müzik
- [ ] Ek bölümler ve düşman çeşitleri
- [ ] PC yayını (Steam / itch.io)

---

## 🤝 Geliştirme Akışı

Bu depo **özeldir (private)**; yalnızca depo sahibi ve davet edilen ekip üyeleri erişebilir.

1. Özellik dalı oluştur (`git checkout -b feature/yeni-ozellik`)
2. Değişikliklerini commit'le (`git commit -m "feat: yeni özellik"`)
3. Dalı gönder (`git push origin feature/yeni-ozellik`)
4. `main` dalına Pull Request aç

Kod stili: Clean Code, anlamlı isimlendirme, tek sorumluluk, `[SerializeField] private` alanlar.

---

## 👤 Kredi

- **Yaratıcı ve Geliştirici:** Furkan Özkan

## 📄 Lisans ve Telif Hakkı

**© 2026 Furkan Özkan. Tüm hakları saklıdır.**

Bu proje, [LICENSE](LICENSE) dosyasındaki özel (proprietary) lisansla korunmaktadır. Kaynak kod, "Ceviz Beyni" karakteri, logo ve tüm görseller Furkan Özkan'a aittir. Depo **gizlidir (private)**; içeriği yalnızca depo sahibinin erişim verdiği kişiler görüntüleyebilir. İzinsiz paylaşma, kopyalama, dağıtma, değiştirme, ticari kullanım, karakterin/logonun kullanımı veya yapay zekâ modellerini eğitmek için kullanım yasaktır.

<div align="center">

*🎩 "Efendim, zekâ bende; macera ise her yerde!" — Ceviz Beyni*

<sub>© 2026 Furkan Özkan. Tüm hakları saklıdır.</sub>

</div>
