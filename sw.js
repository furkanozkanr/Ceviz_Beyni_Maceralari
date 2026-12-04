/* Ceviz Beyni’nin Maceraları — servis çalışanı v2
 * - Oyun dosyaları ve görseller kurulumda önbelleğe alınır.
 * - Three.js (CDN) de önbelleğe alınır; böylece oyun İLK açılıştan sonra internetsiz de çalışır.
 * - Sayfa: önce ağ, olmazsa önbellek. Görsel/ikon: önbellekten hemen, arkada yenile.
 * Sürüm değişince eski önbellekler otomatik silinir.
 */
const V = 'cbm-v27';   // v27: gökyüzü köprüsü ana mekan arka planı (docs/images/bg/), mavi cam karo zemin, fener parıltısı;   // v26: renklendirilmiş 3B kahraman (assets/models/hero.bin), grafik iyileştirmeleri;   // v25: yol koyulaştırıldı, kış gökyüzü mavileştirildi;   // v24: HDRI gökyüzü + PMREM ortam ışığı (assets/hdri/sunflowers_puresky_*), kaldırım taşı zemin (cobblestone_floor_03) ve taş duvar korkuluk (castle_wall_varriation); v23: Baş Muhafız yakalama sahnesi; v22: kenar çitleri (assets/textures/box_profile_metal/box_profile_metal_sheet_{diff,nor_gl,rough}_{1k,2k,4k}.jpg); v21: granit karo dokuları (assets/textures/granite_tile/granite_tile_{diff,nor_gl,rough}_{1k,2k,4k}.jpg); v19: ıslak taş zemin (envMap yansıması), su birikintileri, su sıçrama parçacıkları; v17: Kenney Nature Kit ada dekoru
const SHELL = ['./', './index.html', './assets/models/hero.bin', './manifest.webmanifest',
  './docs/icons/icon-192.png', './docs/icons/icon-512.png', './docs/icons/apple-touch-icon.png', './docs/icons/favicon-32.png',
  // HDRI gökyüzü (RGBE ortam haritası + LDR arka plan) — düşük donanım 512, diğerleri 1k
  ...['1k', '512'].map(z => './assets/hdri/sunflowers_puresky_' + z + '.hdr'),
  ...['1k', '512'].map(z => './assets/hdri/sunflowers_puresky_sky_' + z + '.jpg'),
  // kaldırım taşı zemin: 1k (düşük donanım) ve 2k
  ...['diff','nor_gl','rough'].flatMap(n => ['1k', '2k'].map(z => './assets/textures/cobblestone_floor_03/cobblestone_floor_03_' + n + '_' + z + '.jpg')),
  // taş duvar korkuluk: yalnız 1k
  ...['diff','nor_gl','rough'].map(n => './assets/textures/castle_wall_varriation/castle_wall_varriation_' + n + '_1k.jpg'),
  './docs/models/kotu-kral.js', './docs/models/nature-kit.js', './docs/models/castle-kit.js', './docs/images/karakter-portre.jpg', './docs/images/acilis-sanati-4k.jpg', './docs/images/og-image.jpg', './docs/images/arkaplan-web.jpg',
  // gökyüzü köprüsü arka planı (balonlar ve bulutlar ayrı katman)
  ...['ana-mekan.jpg', 'balloon-b1.png', 'balloon-b2.png', 'balloon-b3.png', 'balloon-b4.png', 'cloud-a.png', 'cloud-b.png', 'cloud-c.png', 'cloud-sea.png'].map(n => './docs/images/bg/' + n),
  ...[5, 10, 20, 50, 100, 200].flatMap(d => ['f', 'b'].map(f => './docs/images/tl/' + d + '-' + f + '.webp'))];
const THREE_URLS = [
  'https://cdnjs.cloudflare.com/ajax/libs/three.js/r128/three.min.js',
  'https://cdn.jsdelivr.net/npm/three@0.128.0/build/three.min.js',
  'https://unpkg.com/three@0.128.0/build/three.min.js'
];
const put = (req, res) => caches.open(V).then(c => c.put(req, res)).catch(() => {});

self.addEventListener('install', e => {
  e.waitUntil((async () => {
    const c = await caches.open(V);
    await Promise.all(SHELL.map(u => c.add(u).catch(() => {})));
    // Three.js yalnızca ilk CDN'den ön yüklenir (opak yanıt, <script> için yeterli)
    try { const r = await fetch(new Request(THREE_URLS[0], { mode: 'no-cors' })); await c.put(THREE_URLS[0], r); } catch (_) {}
    await self.skipWaiting();
  })());
});

self.addEventListener('activate', e => {
  e.waitUntil(caches.keys().then(k => Promise.all(k.filter(x => x !== V).map(x => caches.delete(x)))).then(() => self.clients.claim()));
});

self.addEventListener('fetch', e => {
  const r = e.request;
  if (r.method !== 'GET') return;

  // Three.js: önbellekte varsa onu ver, yoksa ağdan al ve sakla
  if (THREE_URLS.includes(r.url)) {
    e.respondWith(caches.match(r.url).then(hit => hit || fetch(r).then(res => {
      if (res && (res.ok || res.type === 'opaque')) put(r.url, res.clone());
      return res;
    })));
    return;
  }

  const u = new URL(r.url);
  if (u.origin !== location.origin) return;

  // Sayfa gezintisi: önce ağ (güncel sürüm), çevrimdışıysa önbellekteki sayfa
  if (r.mode === 'navigate') {
    e.respondWith(fetch(r).then(res => {
      if (res && res.ok) put(r, res.clone());
      return res;
    }).catch(() => caches.match(r).then(hit => hit || caches.match('./index.html'))));
    return;
  }

  // Diğer dosyalar: önbellekten hemen, arkada yenile
  e.respondWith(caches.match(r).then(hit => {
    const net = fetch(r).then(res => {
      if (res && res.ok) put(r, res.clone());
      return res;
    }).catch(() => hit);
    return hit || net;
  }));
});
