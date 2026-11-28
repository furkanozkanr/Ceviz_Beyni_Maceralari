/* Ceviz Beyni Maceraları — hafif servis çalışanı (kurulum + çevrimdışı yedek) */
const V = 'cbm-v1';
const SHELL = ['./', './index.html', './manifest.webmanifest',
  './docs/icons/icon-192.png', './docs/icons/icon-512.png',
  './docs/images/karakter-portre.jpg', './docs/images/ceviz-beyni-logo-web.png', './docs/images/arkaplan-web.jpg'];
self.addEventListener('install', e => {
  e.waitUntil(caches.open(V).then(c => Promise.all(SHELL.map(u => c.add(u).catch(() => {})))).then(() => self.skipWaiting()));
});
self.addEventListener('activate', e => {
  e.waitUntil(caches.keys().then(k => Promise.all(k.filter(x => x !== V).map(x => caches.delete(x)))).then(() => self.clients.claim()));
});
self.addEventListener('fetch', e => {
  if (e.request.method !== 'GET') return;
  e.respondWith(fetch(e.request).then(r => {
    if (r && r.status === 200) { const cp = r.clone(); caches.open(V).then(c => c.put(e.request, cp)).catch(() => {}); }
    return r;
  }).catch(() => caches.match(e.request).then(r => r || caches.match('./index.html'))));
});
