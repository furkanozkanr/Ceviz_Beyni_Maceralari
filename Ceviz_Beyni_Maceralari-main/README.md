<div align="center">

<img src="docs/images/ceviz-beyni-logo-v2.png" alt="Ceviz Beyni’nin Maceraları Logo" width="420"/>

<img src="docs/images/ceviz-beyni-on-arka.jpg" alt="Ceviz Beyni - ön ve arka görünüm" width="75%"/>

# 🧠🎩 Ceviz Beyni’nin Maceraları

### *"Efendim, zekâ bende; macera ise her yerde!"*

**Küçük oğlan, kocaman zeka!**

Sihirli altın şapkalı, kaslı bir beyin kahramanıyla oynanan, **telefon için geliştirilmiş** hızlı tempolu 3D sonsuz koşu macerası. Tarayıcıdan aç, ana ekrana ekle, uygulama gibi oyna.

![Platform](https://img.shields.io/badge/Platform-Mobil%20(Android%20%7C%20iOS)-3ddc84?logo=android&logoColor=white)
![Web](https://img.shields.io/badge/Web-PWA-5a0fc8?logo=pwa&logoColor=white)
![Three.js](https://img.shields.io/badge/3D-Three.js-black?logo=threedotjs&logoColor=white)
![Input](https://img.shields.io/badge/Kontrol-Dokunmatik-blue)
![Status](https://img.shields.io/badge/Durum-Geliştiriliyor-orange)
![License](https://img.shields.io/badge/Lisans-Tüm%20hakları%20saklıdır-red)

### 👉 [**HEMEN OYNA**](https://furkanozkanr.github.io/Ceviz_Beyni_Maceralari/) 👈

[Oyun Hakkında](#-oyun-hakkında) •
[Telefona Kurulum](#-telefona-kurulum) •
[Karakter](#-karakter-ceviz-beyni) •
[Referans Görseller](#-referans-görseller) •
[Mekanikler](#-oyun-mekanikleri) •
[Kontroller](#-kontroller) •
[Yol Haritası](#-yol-haritası)

</div>

---

## 🎮 Oyun Hakkında

**Ceviz Beyni’nin Maceraları**, telefonda parmakla oynanan 3D bir sonsuz koşu oyunudur. Oyuncu, 3 şeritli bir köprü yolda sürekli ileri koşan **Ceviz Beyni**'ni yönetir; engellerden kaçar, altınları toplar ve **sihirli altın şapkasının** gücüyle farklı araçlara dönüşür.

Oyun tek dosyalık bir web uygulaması (`index.html`) olarak çalışır ve **PWA** desteği sayesinde telefona uygulama gibi kurulabilir. Kurulum, mağaza veya APK gerekmez.

### ✨ Öne Çıkanlar

- 📱 Telefon için tasarlanmış dokunmatik kontroller ve arayüz
- 🎬 Tam ekran, **4K** özel çizim açılış görseli (Ceviz Beyni, Baş Muhafız ve şato); **OYNA**'ya basınca motto kısa süre görünür ve oyun başlar
- 🧠 3D karakter, kristal köprü yol, uçan adalar ve şatolu atmosfer
- 🎩 **Şapka Gücü** ile araca dönüşüm
- 💵 **Türk Lirası banknotları** (5, 10, 20, 50, 100, 200 ₺) toplama, **kombo çarpanı**, skor ve bölüm sonunda **3 yıldız** değerlendirmesi
- 🛡️🧲 Yolda toplanan **kalkan** ve **mıknatıs** güçlendiricileri
- 🔊 Dosyasız, canlı üretilen **ses efektleri ve müzik** (ayarlardan kapatılabilir)
- ⏸️ Özel tasarım duraklat düğmesi (uygulama arka plana atılınca otomatik duraklar)
- 🛒 Toplanan parayla alınan **yükseltmeler** ve **şapka renkleri**
- 🎁 Günlük ödül, ödüllü görevler, başarılar, mağaza ve rekorlar ekranları
- 🌍 Her bölümde değişen tema (çayır, çöl, kış, gün batımı, lav, kristal)
- 💾 İlerleme telefonda otomatik kaydedilir
- 📲 Telefona indirme (PWA); ilk açılıştan sonra **internetsiz de oynanır**

<!-- 📸 Ekran görüntülerini docs/images/ klasörüne ekleyip aşağıdaki tabloyu açmak için bu yorum bloğunu kaldırın

| Açılış | Oyun İçi | Menü |
|:---:|:---:|:---:|
| <img src="docs/images/screenshot-intro.png" width="220"/> | <img src="docs/images/screenshot-gameplay.png" width="220"/> | <img src="docs/images/screenshot-menu.png" width="220"/> |
-->

---

## 🎨 Referans Görseller

Oyundaki açılış ekranı, ana menü ve Baş Muhafız karakteri bu referans çizimlere sadık kalınarak hazırlanmıştır.

<table>
<tr>
<td align="center" width="60%">
<img src="docs/images/referans-acilis.jpg" alt="Açılış ekranı referansı: Ceviz Beyni, Baş Muhafız ve şato" width="100%"/>
<br/><sub><b>Açılış ekranı referansı</b> — Ceviz Beyni, Baş Muhafız ve şato</sub>
</td>
<td align="center" width="40%">
<img src="docs/images/referans-muhafiz.jpg" alt="Baş Muhafız karakter referansı" width="100%"/>
<br/><sub><b>Baş Muhafız</b> — taç, kılıç, pelerin ve pençe</sub>
</td>
</tr>
</table>

<table>
<tr>
<td align="center">
<img src="docs/images/referans-menu.jpg" alt="Ana menü tasarım referansı" width="260"/>
<br/><sub><b>Ana menü referansı</b> — ahşap tabela, çelenkli araçlar, OYNA ve menü düğmeleri</sub>
</td>
</tr>
</table>

---

## 📲 Telefona Kurulum

Oyunu mağazadan indirmene gerek yok; tarayıcıdan telefonuna kurabilirsin.

### 🤖 Android (Chrome)

1. Oyun bağlantısını Chrome'da aç.
2. Üstte çıkan **İNDİR** çubuğuna dokun (ya da ⋮ menüsünden **Uygulamayı yükle / Ana ekrana ekle**).
3. Onayla. Ceviz Beyni ikonu ana ekranına eklenir, indirme tamamlanınca çubuk kaybolur.

### 🍎 iPhone / iPad (Safari)

1. Oyun bağlantısını **Safari**'de aç.
2. **Paylaş** ⬆ düğmesine dokun.
3. **Ana Ekrana Ekle**'yi seç.

> Kurulumdan sonra oyun tam ekran, uygulama gibi açılır. Kurulum teklifi yalnızca `https` adresinden açıldığında çıkar.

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

Altın şapka, ulaşım araçlarına dönüşebilir. Hangi araca dönüşürse dönüşsün, araç Ceviz Beyni'nin **1,30 m boyuna ve kullanımına uygun** şekilde şekillenir.

| 🚗 Araba | ⛵ Tekne | 🚁 Helikopter | 🚌 Otobüs | 🚆 Tren | ✈️ Uçak |
|:---:|:---:|:---:|:---:|:---:|:---:|
| ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

---

## ⚙️ Oyun Mekanikleri

### 🏃 Şerit Sistemi
- Karakter **3 şeritli** köprü yolda sürekli ileri koşar.
- Ekranda parmağını kaydırarak şerit değiştirir, zıplar veya kayarsın.

### 🧱 Engeller ve Paralar
- Yolda dönen **TL banknotları** toplanır: çoğu 5/10/20 ₺, nadiren 50/100/200 ₺ çıkar; engellerin üstündeki havadaki notlar daha değerlidir. Banknotlar oyuna özel tasarımdır, gerçek paranın kopyası değildir.
- Yolda tahta sandıklar, çizgili bariyerler ve alçak engeller çıkar.
- Çarpınca para kaybedersin (**Çarptın! −50 ₺**) ve kombon sıfırlanır; ekran kızarır, telefon titrer.
- Art arda toplanan banknotlar **kombo** yapar (10 notta bir çarpan artar, en çok **x5**).
- Yoldaki **🛡️ kalkan** bir çarpmayı emer (en fazla 3), **🧲 mıknatıs** 8 saniye banknotları kendine çeker.
- Engel aralığı hıza göre ayarlanır; yüksek bölümlerde bile tepki süresi adildir.

### 👑 Baş Muhafız
- Taçlı, kılıçlı, pelerinli **Baş Muhafız** koşu boyunca Ceviz Beyni'nin **hemen arkasında** görünür, onu kovalar ve kılıcını savurur.
- Bir engele çarpınca Baş Muhafız yaklaşır ve savurması hızlanır; **iki çarpma art arda** olursa seni yakalar (**−150 ₺**, yavaşlama) ve geri savrulur.
- 🛡️ Kalkan seni yakalamadan korur; 🎩 şapka aracı ve hız pedleri onu geride bırakır.

### 🎩 Şapka Gücü
Sağ alttaki **ŞAPKA GÜCÜ** düğmesine dokununca altın şapka devreye girer ve Ceviz Beyni o bölümün aracına dönüşür. Araç formunda tehlikelerden korunur ve daha hızlı ilerlersin. Süre dolunca Ceviz Beyni'ne geri dönülür.

### ⭐ Skor, Yıldız ve Rekorlar
- Skor; mesafe, banknot (kombo ile çarpılır), güçlendirici ve kırılan engellerden gelir; labirenti ne kadar hızlı bitirirsen o kadar bonus alırsın.
- Bölüm sonunda **1–3 yıldız** verilir: bitirmek 1, banknotların %35'i 2, banknotların %60'ı ve en çok 2 çarpma 3 yıldızdır. Yıldız sayısı Hazine Sandığı'ndaki ödülü artırır.
- Üstteki **‹ ›** oklarıyla tamamladığın bölümleri tekrar oynayıp daha çok yıldız toplayabilirsin.
- **Rekorlar** ekranı bu telefondaki en iyi 5 skoru gösterir.

### 🛒 Mağaza
| Yükseltme | Etki | Seviye |
|---|---|---|
| 🧲 Mıknatıs | Banknot çekme alanı büyür | 5 |
| 🎩 Şapka Süresi | Araç gücü +1 sn / seviye | 5 |
| 🛡️ Başlangıç Kalkanı | Her bölüme kalkanla başla | 3 |

Ayrıca **Gümüş, Gül ve Zümrüt** şapka renkleri satın alınabilir. Fiyatlar TL cinsindendir (ör. Mıknatıs 800 ₺, şapka rengi 2.000–3.000 ₺).

### 📈 Bölümler ve İlerleme
- Üstteki çubukta **bölüm numarası**, **ilerleme yüzdesi** ve **kupa** puanı görünür.
- Bölüm tamamlandıkça yeni araçların kilidi açılır; araç simgeleri ekranın üstünde sıralanır.
- Her bölümde zemin, gökyüzü ve renk teması değişir.
- İlerleme ve para, telefonun tarayıcı depolamasında saklanır. **Ayarlar** ⚙️ üzerinden sıfırlanabilir.

### 🏠 Menü
**Günlük Ödül**, **Görevler** (tamamlayınca TL ödülü), **Başarılar**, **Mağaza** ve **Rekorlar** ekranları ana menüden açılır, ortadaki büyük **OYNA** butonu oyunu başlatır.

---

## 🎛️ Kontroller

| Eylem | Telefon (dokunmatik) |
|---|---|
| Sola / sağa şerit değiştir | Ekranda sola / sağa kaydır |
| Zıpla | Yukarı kaydır |
| Kay | Aşağı kaydır |
| Şapka Gücü (dönüşüm) | Sağ alttaki **ŞAPKA GÜCÜ** düğmesine dokun |
| Duraklat | Sağ üstteki altın çerçeveli duraklat düğmesi |

> Bilgisayarda deneme için klavye de desteklenir: ← → ↑ ↓ / **A W S D**, dönüşüm için **Boşluk**, duraklatmak için **Esc** veya **P**.

---

## 🏗️ Teknik Yapı

| Katman | Teknoloji |
|---|---|
| Oyun motoru | **Three.js** (r128), tek dosya `index.html` |
| Arayüz | HTML + CSS, satır içi SVG simgeler |
| Ses | WebAudio ile canlı sentez (ses dosyası yok) |
| Kayıt | `localStorage` (sürümler arası güvenli göç) |
| Kurulum | **PWA**: `manifest.webmanifest` + `sw.js` servis çalışanı |
| Yayın | GitHub Pages |

### 📁 Klasör Yapısı

```
index.html              # Oyunun tamamı (sahne, oynanış, arayüz, açılış, kurulum çubuğu)
manifest.webmanifest    # Uygulama adı, ikonlar, tam ekran ayarı
sw.js                   # Servis çalışanı (çevrimdışı oynama, Three.js önbelleği)
CHANGELOG.md            # Sürüm notları
docs/
├── icons/              # Uygulama ve kısayol ikonları
└── images/             # Logo, karakter görselleri, 4K açılış görseli (acilis-sanati-4k.jpg), link önizlemesi (og-image.jpg) ve TL banknot dokuları (tl/)
Assets/                 # Unity prototipi: C# betikleri ve dokular (arşiv)
.github/workflows/      # Otomatik zip açma ve görsel düzenleme
```

> `Assets/` altındaki Unity URP betikleri, oyunun ilk prototipinden kalan arşiv çalışmasıdır. Güncel ve oynanabilir sürüm web (mobil) sürümüdür.

### ⚡ Performans
- Mobil için piksel oranı sınırlandırılır; **otomatik kalite** FPS düşerse önce çözünürlüğü, sonra gölgeyi kısar (Ayarlar'dan Yüksek/Düşük seçilebilir).
- Bölüm değişirken eski sahnenin GPU belleği (geometri, doku, malzeme) serbest bırakılır.
- Dünya parçaları ve süslemeler tekrar kullanılan (instanced) nesnelerle çizilir.
- Servis çalışanı sayesinde ikinci açılışlar daha hızlıdır ve oyun çevrimdışı açılır.

---

## 🔄 Güncelleme Akışı

1. Değişen dosyaları **`guncelleme.zip`** içine koy (klasör yapısını koruyarak).
2. Zip'i deponun ana dizinine yükle.
3. GitHub Actions içeriği doğru yerlere açar ve zip'i siler. Ana dizindeki görseller `docs/images/` klasörüne taşınır.

---

## 🗺️ Yol Haritası

- [x] Telefon için dokunmatik kontrol ve arayüz
- [x] 3 şeritli koşu, zıplama ve kayma
- [x] Şapka Gücü ile 6 araca dönüşüm
- [x] Bölüm ilerlemesi, TL banknotları, kupa ve tema çeşitliliği
- [x] Günlük ödül, görevler, başarılar, liderlik ekranı
- [x] Tam ekran 4K açılış ekranı (karakter, OYNA → motto → oyun)
- [x] Telefona indirme (PWA) ve buz mavisi zeminli ana ekran ikonu
- [x] Ses efektleri ve müzik
- [x] Mağaza: yükseltmeler ve şapka renkleri
- [x] Skor, kombo, yıldız ve yerel rekorlar
- [x] Duraklatma, kalkan ve mıknatıs güçlendiricileri
- [ ] Yeni kostümler (şapka dışı)
- [ ] Gerçek çevrimiçi liderlik tablosu
- [ ] Ek düşman ve engel çeşitleri
- [ ] Boss bölümleri
- [ ] Google Play / App Store yayını

---

## 👤 Kredi

- **Yaratıcı ve Geliştirici:** Furkan Özkan

## 📄 Lisans ve Telif Hakkı

**© 2026 Furkan Özkan. Tüm hakları saklıdır.**

Oyunu resmî bağlantıdan kişisel ve ticari olmayan amaçla oynayabilirsin. Kaynak kod, "Ceviz Beyni" karakteri, logo ve tüm görseller Furkan Özkan'a aittir. İzinsiz kopyalama, dağıtma, değiştirme, ticari kullanım, karakterin/logonun kullanımı veya yapay zekâ modellerini eğitmek için kullanım yasaktır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bak.

<div align="center">

*🎩 "Efendim, zekâ bende; macera ise her yerde!" — Ceviz Beyni*

<sub>© 2026 Furkan Özkan. Tüm hakları saklıdır.</sub>

</div>

---

## 🌿 Kredi

Uçan adalardaki ağaç, palmiye, kaktüs, taş, çiçek, mantar, kütük ve dikilitaş modelleri **[Kenney Nature Kit](https://kenney.nl/assets/nature-kit)**, bitiş şatosu (kuleler, surlar, sancaklar) ve adalardaki savaş makineleri ise **[Kenney Castle Kit](https://kenney.nl/assets/castle-kit)** paketinden alınmıştır (CC0 — kamu malı). Modeller `docs/models/nature-kit.js` ve `docs/models/castle-kit.js` içinde sıkıştırılmış olarak durur.

Gökyüzü HDRI'si (`sunflowers_puresky`), kaldırım taşı (`cobblestone_floor_03`) ve kale duvarı (`castle_wall_varriation`) dokuları **[Poly Haven](https://polyhaven.com)** (CC0) kaynaklıdır.
