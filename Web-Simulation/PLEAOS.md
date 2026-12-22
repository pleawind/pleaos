# Web-Simulation: çalışma notları

Tarayıcıdaki PleaOS'un özeti: ne nerede, neden öyle. Bir şeyi değiştirmeden önce burası okunur;
bir özellik eklenince ya da bir karar değişince burası da güncellenir. Bütün proje için geçerli
kurallar kökteki `PLEAOS.md`'de; Tarayıcı'nın bilinen sorunları `BROWSER.md`'de.

Son güncelleme: 22.12.2026

`Web-Simulation/frontend/`: Angular 22 (standalone bileşenler, sinyaller). Tek sayfa:
masaüstü, simgeler, sağ üstte duyuru, içinde ataernn.com açık bir Tarayıcı penceresi,
görev çubuğu. Unity'deki görselleri ve ölçüleri kullanır.

Durum: geçici olarak askıda, ama vitrin olarak yayında (Vercel).

## Çalıştırma

```bash
cd Web-Simulation/frontend
npm install
npm start        # http://localhost:4200
npm run build    # dist/frontend/browser
```

Node 22.22.3+, 24.15+ ya da 26+. Vercel `Web-Simulation/frontend`'den yayınlar
(`vercel.json`). `ng build` bazen `angular.json`'a bir `analytics` kimliği yazar; o
commit'lenmez, geri alınır.

## Ölçü

Her şey Unity sahnesinin biriminde: `--u` = 1920 × 1080'lik ekranın bir birimi
(`styles.css`, en az 0.6 px). Ölçüler `calc(N * var(--u))` diye yazılır, N Unity'deki
değer; sayfa pencereyle Unity ekranı gibi büyür küçülür. `--taskbar-h` görev çubuğunun
ekranda görünen kısmı (56 birim; çubuk 62 birim, 6'sı ekranın altında, Unity'deki gibi).

## Dosyalar (`src/app`)

```text
app.ts / .html / .css        Masaüstü: duvar kâğıdı ve parçaları bir araya koyar, başka iş yapmaz
core/
  os-asset.ts                osAsset(): public/os altındaki bir dosyanın yolu; şablonda | osAsset
  desktop.service.ts         Masaüstünün ve görev çubuğunun yeri; pencereler sınırları buradan alır
desktop/
  desktop-icons/             Sol üstteki simge sütunu (input: icons)
  notice/                    Sağ üstteki "UNDER CONSTRUCTION", PleaOS, sürüm, not (input: version)
window/
  os-window/                 Genel pencere: başlık, üç düğme, içine uygulama konur (ng-content)
apps/
  browser/                   Tarayıcı: araç çubuğu ve iframe (input: url); address.ts: yazılanı adrese çevirir
taskbar/
  taskbar/                   Başlat düğmesi, açık pencerelerin düğmeleri (input: items), tepsi
  tray/                      Tepsi simgeleri ve saat
```

`styles.css`: `--u`, `--taskbar-h`, sıfırlamalar, ortak `.blink` animasyonu. Her parçanın
kendi görünümü kendi `.css` dosyasında (Angular bileşen stilleri kapsüllü, dışarı taşmaz).

## Pencere (`OsWindow`)

- Başlıktan sürüklenir (dokunmatikte de). Yanlarda en az 100 px ekranda kalır; başlık ekranın
  üstü ile görev çubuğu arasında kalır.
- Büyüt düğmesi ya da başlığa çift tıklama: görev çubuğunun üstünü doldurur, düğme "geri al"
  olur. Büyütülmüş pencere sürüklenince imlecin altında eski boyutuna döner (Windows gibi).
- `minimizable` / `closable` input'ları: `false` ise düğme gri ve kapalı. Tarayıcı penceresi
  ikisini de kapatır.
- İlk yeri tutan bileşenden CSS değişkenleriyle gelir: `--win-top`, `--win-left`,
  `--win-right`, `--win-bottom` (bkz. `app.css`'teki `.browser-window`).
- Sürüklenirken içerik fareyi almaz (iframe fareyi yutmasın diye).
- Duyuru pencerenin arkasında (pencere `z-index: 1`, görev çubuğu `2`).

## Tarayıcı (`Browser`)

- Site başka bir alan adında: iframe'in adresi ve geçmişi okunamaz. Adres çubuğu
  PleaOS'tan açılan son adresi gösterir; site içinde tıklanan bağlantılar onu
  ancak site adresini kendisi bildirirse değiştirir: `{ type: 'pleaos:address', url }` mesajı
  (sitenin `index.html`'ine konacak kod `README.md`'de). Site sadece kendi
  alan adını bildirebilir, başka bir sitenin adını gösteremez.
  Geri / İleri o adımın adresini geri getirir.
- Adres çubuğuna yazılır: Enter ya da Git açar, Esc vazgeçer. Nokta içeren boşluksuz yazı
  adrestir (`https://` eklenir, `http` de `https` olur); gerisi Bing'de aranır (çerçevede
  açılmaya izin veren arama motoru).
- Bazı siteler (YouTube, GitHub, Google ana sayfası...) çerçevede açılmayı kendisi engeller;
  gerçek tarayıcının hata sayfası görünür. Bu, sayfa tarafından aşılamaz ve algılanamaz. "Yeni
  sekmede aç" düğmesi adres çubuğundaki sayfayı gerçek tarayıcıda açar.
- Geri / İleri sayfanın kendi geçmişini yürür (iframe'in adımları da oradadır), ama sadece
  eklendiğini gördüğü adımları (geçmiş uzunluğu artınca). Böylece Geri PleaOS'tan çıkmaz.
  Bir adım geri gidip site içinde bağlantıya tıklayınca uzunluk değişmez; İleri o zaman açık
  kalır ama bir şey yapmaz.
- Ev, ana sayfayı (`url`) açar.
- Bilinen sorunlar ve bekleyen eklenti fikri: `BROWSER.md`.

## Yeni parça eklemek

1. Kendi klasörünü aç: `apps/<ad>/<ad>.ts`, `.html`, `.css` (uygulama), ya da `desktop/`,
   `taskbar/` altında.
2. Uygulamaysa `app.html`'de bir `app-os-window` içine koy; ilk yerini `app.css`'te
   `--win-*` değişkenleriyle ver; görev çubuğu için `taskbarItems`'a ekle.
3. Görselleri Unity'nin `Art/` klasöründen `public/os/` altına kopyala; ölçüleri sahneden al.
