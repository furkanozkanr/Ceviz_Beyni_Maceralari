# Sürüm Notları

## 2.12.0 — Gökyüzü Köprüsü (ana mekan)
- **Yeni ana mekan arka planı** (Çayır teması / 1. seviye ve her 6. seviye): şato, mavi portal, taş yüzlü şelale kayası, balonlar ve bulutlar (`docs/images/bg/`).
- **Katman mimarisi**: arka plan + ortam animasyonları (DOM, WebGL tuvalinin arkasında) → zemin, engeller, altınlar (WebGL) → karakter (WebGL) → arayüz (HTML). Arka plan görseli her karede 3B kameranın ufuk noktasına hizalanır; şatoya yaklaştıkça hafifçe büyür.
- **Ortam animasyonları** (yalnız CSS `transform`/`opacity`, GPU'da çalışır): portal nabzı ve halka dalgaları, balonlara/bulutlara yumuşak süzülme, fener parıltısı, şelale ışıltısı, ufuk altında kayan bulut denizi.
- **Zemin**: parlak mavi cam karo (kareler esnemez), şerit sınırlarında beyaz kesikli çizgiler, karakter hızıyla akan yansıma/parıltı katmanı.
- **Korkuluk**: altın renkli korkuluk + direk üstü fener küreleri (tek `InstancedMesh`) ve 3 grup hâlinde nabız atan ışıltı; 3B balonlar kırmızı-beyaz çizgili.
- Düşük kalite modunda ağır süslemeler (şelale, bulut, ufuk şeritleri) kapanır. Arka plan yüklenemezse eski gökyüzü otomatik devrede kalır.
- Önbellek sürümü `cbm-v27`.

## 2.11.0
- **Yeni kahraman**: renklendirilmiş 3B Ceviz Beyni modeli (`assets/models/hero.bin`): açık mavi beyin gövde, altın silindir şapka + kırmızı dalgalı bant, siyah eldiven, kahverengi bot, yüz (kaşlar, gözler, kırmızı dudak, diş). Bacaklar koşuda sallanır; yüklenemezse eski prosedürel kahraman çalışır. Şapka rengi mağazadaki kostümlerle değişmeye devam eder.
- Patlama parçacıkları kare yerine yumuşak yuvarlak oldu.
- Önbellek sürümü `cbm-v26`.

## 2.10.0

### Yeni (HDRI gökyüzü, kaldırım taşı yol, taş duvar korkuluk)
- **HDRI gökyüzü ve ortam ışığı** (Poly Haven `sunflowers_puresky`, CC0): `assets/hdri/`. RGBE `.hdr` ortam haritası PMREM ile `scene.environment` olur (kahraman, engeller, altınlar, şato); aynı gökyüzünün LDR hali gökyüzü küresine bindirilir. EXR, oyunun gamma-uzayına pişirildi: güneş tepe değeri kısıldı (patlama/çift ışık yok), alt yarı "bulut denizi", doygunluk artırıldı. Düşük donanımda 512×256, diğerlerinde 1k.
- **Tema uyumu**: her tema HDRI'yi kendi renk tonuyla boyar (çayır doğal, çöl sıcak, kış serin, gün batımı mor/pembe, lav koyu kızıl, kristal mor/mavi); ortam ışığı ve sis rengi ufuk bandından türetilir. Islak zemin yansıması da aynı (temalı) gökyüzünü yansıtır.
- **Kaldırım taşı yol** (`cobblestone_floor_03`): Diffuse + Normal GL + Rough; 1 karo = 4×4 birim (taş ≈0.5 birim). Rough haritası taş yüzü/derz farkını açacak şekilde yeniden aralıklandı; ıslak temada taşlar parlar. 1k (düşük donanım) / 2k.
- **Taş duvar korkuluk** (`castle_wall_varriation`, 1k): kenar çitleri taş duvara dönüştü; iç yüz eskisiyle aynı (x≈3.06), yalnızca dışa kalınlaştı → şerit/engel okunabilirliği aynı. Taş küpeşte ve payandalar eklendi; hâlâ 5 çizim çağrısı, gölge yok.
- Eski granit ve metal doku dosyaları (4k dahil) kaldırıldı; paket çok küçüldü. Hepsi yüklenemezse eski prosedürel gökyüzü/zemin yedeği çalışır.
- Şerit mantığı, zıplama/kayma, engeller, altınlar, ıslak zemin efektleri ve tema geçişleri değişmedi.
- Ayar: kaldırım yolu koyulaştırıldı (karakter/altın öne çıkar), kış gökyüzü mavileştirildi, ufuk sisi hafifletildi.
- Servis çalışanı v25. `tools/`: EXR→RGBE pişirme ve doku hazırlama betikleri.

## 2.9.0

### Yeni (yakalama animasyonu)
- **Baş Muhafız artık gerçekten yakalıyor**: mesafe kapanınca Muhafız atılır, Ceviz Beyni yavaşlar; Muhafız onu yakasından kapıp havaya kaldırır, sallar (her sarsıntıda altın dökülür: 3×50 = −150 ₺), sonra ileri fırlatır. Ceviz Beyni takla atıp yola düşer.
- Kamera sahneye yaklaşır; kılıç kıvılcımları, ekran sarsıntısı, titreşim ve sesler eklendi.
- Ceza ve oynanış dengesi eskisiyle aynı: −150 ₺, kısa yavaşlama, Muhafız geri çekilir. Düşüşten sonra önündeki engeller temizlenir ve kısa süre dokunulmazlık (yanıp sönme) verilir.
- Yakalanma sahnesinde duraklatma, menüye dönüş ve yeniden başlatma çalışır.
- Servis çalışanı v23.

## 2.8.0

### Yeni (kenar çitleri)
- **Yüksek metal kenar çitleri**: koşu yolunun sağ ve sol kenarında 1.45 birim yüksekliğinde korkuluk (karakterin yoldan düşmesini önler). Çit, şeritlerin dışında (x=±3.06) durur; kamera, karakter, engeller ve şeritler görünür kalır. Çit start çizgisinin gerisinden labirent girişine (−L) kadar uzanır.
- **Poly Haven box_profile_metal_sheet dokusu** (CC0): Diffuse (map), Normal GL (normalMap), Rough (roughnessMap). Dosyalar `assets/textures/box_profile_metal/box_profile_metal_sheet_{diff,nor_gl,rough}_{1k,2k,4k}.jpg` (hepsi küçük harf; 4k = orijinaller). Displacement/.exr yok. Aynı boyut seçimi granit dokusuyla: düşük donanım 1k, otomatik 2k, Yüksek kalite 4k; yüklenemezse bir küçük boyut denenir, hiçbiri olmazsa düz bakır renkli metal.
- **Orantılı doku**: 1 doku karosu 2.4×2.4 birim; kaburgalar dikey, perçin sırası çit yüksekliğinde görünür.
- **Ton uyumu**: parlak kırmızı, `color` çarpanıyla toz bakır/bronz tona çekildi (açık mavi/beyaz köprü sahnesiyle uyumlu); ıslak zeminde ortam yansıması hafif artar.
- **Hafif yapı**: 2 panel + 2 küpeşte + 1 InstancedMesh (direkler) = 5 çizim çağrısı, gölge yok. Yol kenarı ışık direkleri çitin üstünden görünsün diye uzatıldı.
- Oynanış, şeritler, engeller, altınlar, ıslak zemin ve tema geçişleri değişmedi (çit yalnızca görsel).
- Servis çalışanı v22.

## 2.7.0

### Yeni (granit koşu yolu)
- **Poly Haven granite_tile dokuları** (CC0) koşu yoluna bağlandı: Diffuse (map), Normal GL (normalMap), Rough (roughnessMap). Displacement ve .exr kullanılmadı. Dosyalar `assets/textures/granite_tile/granite_tile_{diff,nor_gl,rough}_{1k,2k,4k}.jpg` (hepsi küçük harf; 4k = Poly Haven orijinalleri).
- **Cihaza göre boyut**: düşük RAM/CPU (≤4 GB veya ≤4 çekirdek) ve düşük kalitede 1k, otomatikte 2k, Yüksek kalitede 4k yüklenir; yüklenemezse bir küçük boyut denenir. Dokular bir kez yüklenir, bölümler arası silinmez.
- **Orantılı tekrar**: karolar 2×2 birim (şerit aralığı), yol uzunluğuna göre `repeat` ayarlanır; karolar esnemez, ortadaki karo orta şeritte durur.
- **Islak granit**: roughnessMap ile düşük roughness (ıslakta ≈0.19), gökyüzü/şato/altın yansıması (envMap), su birikintileri ve sıçrama efekti korunur. Reflector yok.
- **Tema uyumu**: granit, temanın yol rengiyle tonlanır; yolun iki kenarına tema renkli ince şerit eklendi. Bölüm/tema geçişleri aynen çalışır.
- **Güvenli yedek**: doku yüklenemezse eski prosedürel taş zemin kullanılır; doku oyun başladıktan sonra gelirse zemin yerinde yükseltilir.
- Su birikintileri artık yolun kenarına taşmaz.
- Servis çalışanı v21 (tüm granit dokuları önbelleğe alınır).

## 2.6.1

- **Ayarlar imgesi yenilendi**: ince çizgili güneş yerine altın degradeli, 8 dişli, parlaklık vurgulu gerçek çark; düğme biraz büyüdü, altın kenar ve alt gölge eklendi. Servis çalışanı v20.

## 2.6.0

### Yeni (ıslak zemin)
- **Islak taş zemin**: koşu yolunun roughness değeri düşürüldü, taş yüzleri pürüzsüz / derzler pürüzlü olacak şekilde pürüzlülük haritası eklendi. Gökyüzü, güneş, altın parıltısı ve şato silüeti, **tema başına bir kez pişirilen küçük bir ortam haritasıyla** (envMap) zeminde yansır. Gerçek zamanlı ayna kamerası (Reflector) kullanılmadı, bu yüzden FPS maliyeti çok düşüktür.
- **Su birikintileri**: yol şeritlerine rastgele serpilmiş, zemin üstünde 0.01 yükseklikte, çok parlak (roughness 0.05) ve hafif saydam yamalar. Tek çizim çağrısıyla (InstancedMesh) çizilir; oynanışı etkilemez (çarpışma/kayma yok).
- **Su sıçrama efekti**: Ceviz Beyni'nin ayağı yere değdiği anda küçük beyaz/açık mavi damlacıklar; birikintinin içinde ve inişte daha güçlü. Araçlarda tekerlekten sıçrar.
- **Tema uyumu**: ıslaklık temaya göre ayarlanır: Çayır (şato/ana tema) tam ıslak, Gün batımı yağmur sonrası, Kristal ve Kış hafif, Lav çok hafif, Çöl kuru (eski görünüm aynen korunur).
- **Düşük donanım**: Düşük kalite seçilince veya otomatik kalite FPS düşüşü yakaladığında birikinti sayısı ve sıçrama parçacıkları azalır.
- Servis çalışanı v19.

## 2.5.0

### Yeni (ana menü tasarımı)
- **Ana menü yeniden tasarlandı** (referans görsele göre): bulutlar üzerinde şato ve uçan adalar arka planı, ahşap tabelalı çelenkli başlık, altın para + yeşil **+** (Mağaza) düğmeli bakiye, altın çerçeveli bölüm çubuğu ve kupa.
- **Çelenkli araç simgeleri**, tacın üstünde durduğu kırmızı-altın **OYNA** düğmesi ve lacivert-altın menü düğmeleri (hediye, parşömen, kupa, sepet, taç simgeleriyle).
- Menüde 3B sahne şeffaf: Ceviz Beyni yeni arka planın önünde durur; koyu platform kaldırıldı. Oyun içi görünüm değişmedi.
- Dar ekranlarda (≤380 px) başlık ve bakiye otomatik küçülür.


## 2.4.2

### Düzeltme
- **Baş Muhafız ekranda görünmüyordu**: yalnızca engele çarpınca yaklaşıyordu ve o noktada kameranın gerisinde kalıp görünmez oluyordu. Artık koşu boyunca Ceviz Beyni'nin hemen arkasında, kadrajda görünür ve kovalar.
- **Kılıç savurma**: model üzerinde kılıç kolu yumuşak ağırlıkla ayrıldı; Baş Muhafız kılıcı kaldırıp aşağı vurur, vuruşta kıvılcım çıkar. Yaklaştıkça savurma sıklaşır.
- Koşu duruşu (öne eğik, sekme ve sallanma); çarpmada yaklaşma, şapka aracı/hız padinde geride kalma.
- Kamera biraz geri ve yukarı alındı (Baş Muhafız her zaman görünür).
- README'ye **Referans Görseller** bölümü ve Baş Muhafız mekaniği eklendi.
- Servis çalışanı v14.

## 2.4.1

### Düzeltme
- **Oyun açılmıyordu**: `index.html` dosyası `buildRun` içinde yarım kalmıştı (kapanış etiketleri ve oyun mantığı yoktu), bu yüzden OYNA'dan sonra oyun hiç başlamıyordu. Dosyanın eksik kısmı tamamlandı: dünya kurulumu, koşu döngüsü, kontroller, çarpışma/banknot/güçlendirici, Şapka Gücü, Baş Muhafız kovalaması, labirent, bölüm sonu, menü/mağaza/görev/ayar ekranları.
- Servis çalışanı v13.

### Yeni (oyun hissi)
- Banknot toplayınca parıltı ve uçan puan yazısı (kombo rengi), yakın geçişte bonus.
- Koşarken toz, inişte ezilme, zıplarken uzama; çarpınca karakter yanıp söner.
- Bölüm sonunda "YENİ REKOR" göstergesi.

## 2.4.0

### Yeni (ortam grafikleri)
- **Temaya göre dünya**: adalar, çimen, kayalar, ağaçlar, çiçekler ve bulutlar artık her bölümün temasının renklerini kullanır (çöl, kış, lav, kristal… hepsi çayır gibi yeşil değildi). Çam temalarında yuvarlak yerine koni biçimli çamlar.
- **Işık ve atmosfer**: her temada farklı güneş rengi/konumu/boyutu, gökyüzü ve zemin ışığı, ufuk parıltısı ve tema sisi (kışta ve lavda yakın, çölde sıcak).
- **Uzak dağlar**: sisle kaybolan iki katmanlı dağ silüeti.
- **Yıldızlar**: gün batımı ve kristal temalarında yanıp sönen yıldızlar.
- **Süzülen parçacıklar**: çayırda polen, çölde toz, kışta kar, lavda kor, kristalde pırıltı.

## 2.3.0

### Yeni
- **Baş Muhafız kovalıyor**: referanstaki taçlı, kılıçlı, pelerinli Baş Muhafız artık Ceviz Beyni'ni arkadan kovalar. Yeni 3B model (715 bin üçgenden ~25 bin üçgene küçültüldü, renkli) oyuna eklendi; koşarken zıplar, pelerini dalgalanır, yaklaşınca kılıç savurup pençesiyle yakalamaya çalışır.
- **Kovalama kuralı**: engele çarpınca Baş Muhafız yaklaşır. İki çarpma arka arkaya olursa seni yakalar: −150 ₺ ve yavaşlama; sonra geri savrulur. Kalkan seni yakalamadan da korur. Şapka aracı ve hız pedleri onu geride bırakır.
- Kamera Baş Muhafız göründüğünde biraz geri çekilir.

### Teknik
- Model `docs/models/kotu-kral.js` içinde (~390 KB, ayrı ve asenkron yüklenir); servis çalışanı v11 çevrimdışı önbelleğe alır.

## 2.2.0

### Yeni
- **Türk Lirası banknotları**: altın paraların yerine 5, 10, 20, 50, 100 ve 200 ₺ banknotlar geldi (ön ve arka yüz). Tasarımlar oyuna özeldir; 8K vektör ana dosyalardan 1024×512 oyun dokularına küçültüldü.
- **Ekonomi TL'ye çevrildi**: tüm fiyat ve ödüller 10 kat ölçeklendi, eski kayıtlar otomatik 10 ile çarpılır.
- **Tam ekran 4K açılış**: bulanık arka plan kaldırıldı. OYNA'ya basınca motto kısa süre görünür, sonra oyun başlar; oyun hazır değilse "Oyun yükleniyor…" gösterilir.
- **Yeni logo ve ikonlar**: ana ekran, sekme, iOS, link önizlemesi; ikon zemini buz mavisi.
- **Grafik**: 2048 gölge haritası, daha yüksek anizotropik filtre, kenar ışığı, hız çizgileri ve vinyet.

## 2.1.0

### Yeni
- **Yeni açılış ekranı**: referans görsel (Ceviz Beyni, Baş Muhafız, şato) oyunun açılışına eklendi. Telefonda dikey ekranda çerçeveli kart, yatay ekran ve masaüstünde tam ekran gösterilir; çevresi görselin renklerinden oluşan bulanık bir arka planla dolar.
- **Gerçek OYNA butonu**: görselin içindeki OYNA kaldırıldı; yerine görseldeki stile uygun, dokunmatik, kırmızı-altın, defne yapraklı ve parlama animasyonlu gerçek bir düğme eklendi.
- **Özel duraklat düğmesi**: sade çubuk simgesi yerine altın çerçeveli, camsı lacivert kubbeli, şapka bantlı özel tasarım duraklat simgesi.
- **Yeni ikon/logo**: ana ekran ikonu, tarayıcı sekmesi ikonu ve İNDİR çubuğu artık yeni görseldeki Ceviz Beyni karakterini gösterir (normal ve maskable).
- **Başlık**: oyunun adı her yerde **Ceviz Beyni’nin Maceraları** olarak güncellendi (sekme başlığı, uygulama adı, üst çubuk logosu).

### Teknik
- Servis çalışanı v4: yeni açılış görselleri önbelleğe alınır, oyun çevrimdışı da aynı açılışla başlar.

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
