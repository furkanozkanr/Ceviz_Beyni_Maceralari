# Sürüm Notları

## 2.0.0

### Yeni
- **Yeni logo**: ana ekran/kısayol ikonu, tarayıcı sekmesi ikonu ve "İNDİR" çubuğu artık Ceviz Beyni logosunu gösterir (normal ve maskable ikonlar).
- **Ses**: WebAudio ile canlı üretilen efektler (altın, zıplama, çarpma, kalkan, güç, zafer…) ve bölüme göre tonu/temposu değişen müzik. Ses dosyası yoktur.
- **Duraklatma**: ⏸ düğmesi, `Esc`/`P`, uygulama arka plana atılınca otomatik duraklatma.
- **Skor sistemi**: kombo çarpanı (en çok x5), bölüm sonu 1–3 yıldız, yerel en iyi 5 skor (Rekorlar). Sahte liderlik tablosu kaldırıldı.
- **Bölüm seçimi**: tamamlanan bölümler ‹ › okları ile tekrar oynanabilir.
- **Güçlendiriciler**: yolda kalkan (çarpma emer) ve mıknatıs (altın çeker).
- **Mağaza**: Mıknatıs, Şapka Süresi, Başlangıç Kalkanı yükseltmeleri; Gümüş/Gül/Zümrüt şapka renkleri.
- **Görevler**: gerçek ilerleme sayaçları ve tek seferlik altın ödülleri (9 görev).
- **Ayarlar**: ses, müzik, titreşim, grafik kalitesi; iki dokunuşlu güvenli sıfırlama.
- Çarpmada kırmızı ekran vuruşu ve titreşim; hızlanırken kamera görüş açısı genişler.

### Denge
- Bölüm hızı en çok 26'da sınırlanır; engel aralığı hıza göre ölçeklenir (yüksek bölümlerde ~0,8 sn tepki süresi).
- Bölüm uzunluğu en çok 640 birim.

### Teknik
- Bölüm değişince GPU kaynakları (geometri/doku/malzeme) serbest bırakılır (bellek sızıntısı giderildi).
- Otomatik kalite: FPS düşünce çözünürlük, sonra gölge kısılır.
- Grafik bağlamı kaybolursa ilerleme kaydedilir ve yeniden yükleme önerilir.
- Kayıt şeması sürümlendi; eski kayıtlar ve bozuk kayıtlar güvenle yeni biçime taşınır.
- Bölüm ilerlemesi artık bitiş anında kaydedilir (kart açıkken uygulama kapansa da kaybolmaz).
- Servis çalışanı v2: Three.js dahil önbelleğe alınır, oyun ilk açılıştan sonra internetsiz çalışır; yeni sürüm hazır olunca bildirim gösterilir.

## 1.0.0
- İlk web (PWA) sürümü: 3 şeritli koşu, şapka gücü, labirent, 6 tema, günlük ödül.
