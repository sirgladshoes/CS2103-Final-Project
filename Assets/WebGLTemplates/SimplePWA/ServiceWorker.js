#if USE_DATA_CACHING
const cacheName = {{{JSON.stringify(COMPANY_NAME + "-" + PRODUCT_NAME + "-" + PRODUCT_VERSION )}}};
const contentToCache = [
    "Build/{{{ LOADER_FILENAME }}}",
    "Build/{{{ FRAMEWORK_FILENAME }}}",
#if !PROGRESSIVE_ASSET_LOADING
    "Build/{{{ DATA_FILENAME }}}",
#endif
    "Build/{{{ CODE_FILENAME }}}",
    "TemplateData/style.css"

];


#if PROGRESSIVE_ASSET_LOADING
const primaryDataUrls = {{{ JSON.stringify(PRIMARY_DATA_FILES) }}};
const secondaryDataUrls = {{{ JSON.stringify(SECONDARY_DATA_FILES) }}};
contentToCache.push(...primaryDataUrls);
contentToCache.push(...secondaryDataUrls);
#endif

#endif

self.addEventListener('install', function (e) {
    console.log('[Service Worker] Install');
    
#if USE_DATA_CACHING
    e.waitUntil((async function () {
      const cache = await caches.open(cacheName);
      console.log('[Service Worker] Caching all: app shell and content');
      await cache.addAll(contentToCache);
    })());
#endif
});

#if USE_DATA_CACHING
self.addEventListener('fetch', function (e) {
    e.respondWith((async function () {
      let response = await caches.match(e.request);
      console.log(`[Service Worker] Fetching resource: ${e.request.url}`);
      if (response) { return response; }

      response = await fetch(e.request);
      const cache = await caches.open(cacheName);
      console.log(`[Service Worker] Caching new resource: ${e.request.url}`);
      cache.put(e.request, response.clone());
      return response;
    })());
});
#endif