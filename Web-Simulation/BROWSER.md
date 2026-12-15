# Tarayıcı: bilinen sorunlar ve eklenti fikri

Web simülasyonundaki Tarayıcı uygulamasının (`Web-Simulation/frontend/src/app/apps/browser/`)
notları. Durum: **beklemede**, şimdilik bir şey yapılmayacak.

Sorunların çoğunun nedeni aynı: site bir iframe içinde, başka bir alan adından açılıyor.
Gerçek tarayıcı güvenlik için PleaOS'un o sitenin içine bakmasına izin vermiyor.

## Sorunlar

| # | Sorun | Neden | Şimdiki durum | Eklenti çözer mi? |
|---|---|---|---|---|
| 1 | YouTube, GitHub, Google ana sayfası gibi siteler açılmıyor, hata simgesi çıkıyor | Site, çerçevede gösterilmeyi yasaklıyor (`X-Frame-Options`, CSP `frame-ancestors`) | "Yeni sekmede aç" düğmesi var. Google ana sayfası `google.com/webhp?igu=1` adresiyle açılıyor (resmî değil, kapanabilir) | Çoğunda evet |
| 2 | Site içinde bağlantıya tıklayınca adres çubuğu değişmiyor; "yeni sekmede aç" da eski adresi açıyor | iframe'in adresi okunamıyor | Site adresini kendisi bildirirse değişiyor (kod `Web-Simulation/README.md`'de) | Evet |
| 3 | Sitenin açılmadığını PleaOS anlayamıyor, kendi hata sayfasını gösteremiyor | Engellenen sayfa da "yüklendi" sayılıyor | Gerçek tarayıcının hata sayfası görünüyor | Evet |
| 4 | Bir adım geri gidip site içinde bağlantıya tıklayınca İleri açık kalıyor ama bir şey yapmıyor | Geçmişin sadece uzunluğu görülüyor, o da değişmiyor | Duruyor | Evet |
| 5 | Çok uzun gezintide yeni adımlar sayılmıyor olabilir (denenmedi) | Tarayıcılar geçmişi 50 adımda sınırlıyor, uzunluk artık artmıyor | Duruyor | Evet |
| 6 | Bazı sitelerde giriş yapılamayabilir ya da oturum görünmeyebilir (denenmedi) | Tarayıcılar çerçevedeki sitenin çerezlerini kısıtlıyor | Duruyor | Kesin değil |
| 7 | Sadece `http` olan siteler açılmıyor | `https` sayfanın içinde `http` sayfa engelleniyor; adres hep `https`'e çevriliyor | Duruyor | Hayır |
| 8 | Arama sadece Bing'de | Google ve DuckDuckGo çerçevede açılmıyor | Duruyor | Evet |
| 9 | Araç çubuğundaki ses düğmesi bir şey yapmıyor | Henüz yazılmadı; iframe'in sesi de dışarıdan kısılamıyor | Duruyor | Sekmenin tamamını susturabilir |

Yapılacak: 2. sorunun ataernn.com'da çözülmesi için bildirim kodunun o siteye eklenmesi
gerekiyor. Bu, eklentiden bağımsız.

## Eklenti fikri

PleaOS'a eşlik eden bir Chrome / Edge eklentisi (Manifest V3):

- **Adres (2, 3, 4, 5):** `webNavigation` ile çerçevedeki gezinmeleri ve hataları görür,
  PleaOS'a bildirir. PleaOS'ta adres bildirimi zaten var (`pleaos:address`), ama şimdi
  yalnızca sitenin kendisinden gelen mesajı kabul ediyor; eklenti için ayrı, güvenli bir yol
  gerekir.
- **Engellenen siteler (1, 8):** `declarativeNetRequest` ile `X-Frame-Options` ve CSP
  başlıklarını kaldırır.

Dikkat edilecekler:

- Bu başlıklar siteleri tıklama tuzaklarına (clickjacking) karşı korur. Kaldırma **sadece
  PleaOS sekmesindeki çerçevelerde** çalışmalı, asla bütün tarayıcıda değil.
- Bu API, CSP'nin yalnızca bir parçasını silemez, başlığın tamamını kaldırır; sitenin diğer
  korumaları da o çerçevede gider.
- Bazı siteler çerçevede olduğunu kendi koduyla anlayıp yine açılmayabilir.
- Eklenti geniş izin ister ("tüm sitelerdeki verileri okuma"); mağaza incelemesi uzayabilir
  ve kullanıcıyı ürkütebilir.
- Sadece kuranlarda çalışır. Telefondaki Chrome'da eklenti yok. Bu yüzden PleaOS eklentisiz
  de şimdiki gibi çalışmaya devam etmeli.

## Ertelenen: "neden açılmadı" şeridi

İstenen: site açılmayınca pencerenin altında kısa bir açıklama ve "yeni sekmede aç" düğmesi.
15.12.2026'da denendi, vazgeçildi: PleaOS sitenin açılıp açılmadığını göremediği için (3)
otomatik kontrol yapılamıyor. Eklentisiz yollar:

- **Elle tutulan liste:** reddettiği bilinen siteler (Google, YouTube, GitHub...) için kesin
  yazı. Liste eskir; listede olmayan sitelerde ancak "Sayfa görünmüyor mu?" denebilir ve bu,
  düzgün açılan sitelerde de çıkar. Arama sonucundan gidilen siteyi de göremez.
- **Küçük bir sunucu işlevi:** sitenin başlıklarına bakıp söyler. Sunucu ister ve yazılan
  adresler bizim sunucumuza gider.

Eklenti yapılırsa hatayı doğrudan görür; şerit o zaman eklenmeli.

## Elenen yol

**Siteleri kendi sunucumuzdan geçirmek (proxy):** 1 ve 2'yi eklentisiz çözer, ama girişler
ve birçok site bozulur, sunucu başkalarının kötüye kullanımına açılır ve trafiği biz öderiz.
