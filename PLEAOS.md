# PleaOS — çalışma notları

Bu dosya projenin özeti: bir şeyi değiştirmeden önce burası okunur, kodu baştan okumak
gerekmesin diye. Bir özellik eklenince ya da bir karar değişince burası da güncellenir.

Son güncelleme: 22.12.2026

## Depo

| Klasör | Ne | Durum |
| --- | --- | --- |
| `Unity-Simulation/` | Asıl PleaOS: Unity 6000.5.3f1 projesi | Geliştiriliyor |
| `Web-Simulation/frontend/` | Tarayıcıdaki PleaOS: Angular 22 | Geçici olarak askıda, ama vitrin olarak yayında (Vercel) |
| `Real-OS/` | Gerçek işletim sistemi: 32-bit x86, C + Assembly | Öğrenme projesi, başlangıçta |

Kökteki dosyalar:

- `README.md`: dışarıya anlatım, İngilizce. Web kısmı ayrıntılı, Unity kısmı kısa.
- `PLEAOS.md`: bu dosya, Türkçe, bizim için.
- `Last Commit-Update Notes.md`: son commit'te ne değişti, İngilizce, insanlar için.

## Kurallar

- **Kod İngilizce.** İsimler, yorumlar, `<summary>`, `[Tooltip]` dahil. Bu dosya Türkçe.
- **Her commit'te `Last Commit-Update Notes.md` güncellenir.** İngilizce, en üstte
  `Last updated: GG.AA.YYYY SS:DD`, altında konu başına bir paragraf (`Konu: ne değişti`).
  Teknik ayrıntı değil, kullanan birinin göreceği fark anlatılır. Dosya her commit'te baştan
  yazılır, eski notlar git geçmişinde kalır.
- **Commit mesajlarında yapay zekâ atfı yok** (Co-Authored-By satırı eklenmez).
- **Push'u kullanıcı yapar.** Commit hazırlanır, `git push github main` ve `git push-gitlab`
  komutları ona bırakılır.
- **Web tarafında her şey `app.ts`'e yazılmaz.** Her parça kendi klasöründe, kendi
  `.ts` / `.html` / `.css` dosyasıyla (aşağıda "Web simülasyonu").

## Real-OS

Amaç öğrenmek: kodu kullanıcı kendisi yazar, Claude öğretmen gibi adım adım anlatır, kontrol
eder ve sorular sorar. Kod tek seferde verilmez; adım çalışmadan sonrakine geçilmez.

- **Kararlar:** C + Assembly, 32-bit x86, QEMU. Önce kernel, kendi bootloader'ımız 2. adımdan
  sonra; o zamana kadar QEMU `-kernel` / GRUB (Multiboot). Diskte önce MBR, sonra istenirse GPT.
- **`kernel/`**: `entry.asm` (giriş noktası, stack), `kernel.c` (`kernel_main` ve VGA'ya
  yazanlar: `clear_screen`, `print_at`, `print_centered`; imleci hatırlayan `put_char` / `print` /
  `print_int`, ekran dolunca `scroll`; `outb` ile serial port'a `serial_print`), `linker.ld` (bellek yerleşimi, 1 MiB), `Makefile` (`make`, `make run`, `make debug`, `make clean`).
  **`boot/`**: ileride bootloader.
- **Yol haritası:** 1) boot ve ilk yazı 2) terminal ve debug 3) interrupt'lar 4) timer ve
  klavye 5) bellek yönetimi 6) süreçler ve scheduler.
- **Durum:** 1. kilometre taşı bitti (boot, stack, C'ye geçiş, ekrana metin). 2. bitti:
  temizleme, ortalama, imleç, kaydırma, uzun satır, sayı yazdırma, serial port ve GDB
  (`make debug`, port 1234). Sırada `boot/`: kendi bootloader'ımız. Serial port'un hız ayarı ve hazır olmasını bekleme yok; QEMU'da gerekmiyor,
  gerçek bilgisayarda gerekecek.

## Unity simülasyonu

Sahne `Assets/PleaOS/SampleScene.unity`; bütün masaüstü orada. Kod `PleaOS` namespace'inde
ve `PleaOS` assembly'sinde, editör araçları `PleaOS.Editor`'da.

**Arayüz sahnede kurulur, kodla değil.** Pencere içerikleri sahnede gerçek nesneler; renk,
sprite, font, yerleşim Inspector'dan. Kod bağlar ve davranışı yürütür. Görseller koddan
çizilmez, `Art/` altında PNG olur. Sahne ölçüsü 1920 × 1080 birim.

### Klasörler

- `Art/`: görseller. Her görselin kaynağı ve lisansı `Art/SOURCES.md`'de; yeni görsel
  gelince oraya satır eklenir.
- `Sounds/`: sistem sesleri (CC0).
- `Prefabs/`: görev çubuğu düğmesi (`Item_Taskbar`), Mayın Tarlası hücresi.
- `Resources/Lang/tr/pleaos.txt`: Türkçe çeviriler, satır başına `English => Türkçe`.
- `Editor/`: `Tools > PleaOS > Test` (dil, sinyal, elektrik, bildirim denemeleri) ve
  `Tools > PleaOS > Add Title Bar Looks` (yeni pencerenin başlığına odak görünümünü ekler).
- `Scripts/Core/`: işletim sistemi. `Scripts/Apps/`: uygulamalar.

### Çekirdek (`Scripts/Core`)

**Pencereler**

- `Window`: bir pencere. Aç, kapat, küçült, büyüt/geri al, öne getir; sol/sağ yarıya ya da
  tam ekrana yapışma (`Snap`). Pencereler `Screen/Area_Windows` altında durur.
- `WindowDragger`: başlıktan sürükleme. İmleç sol/sağ kenara gelince o yarıya, üst kenara
  gelince tam ekrana yapışır; bırakmadan önce yarı saydam kutu gösterir. Çift tıklama büyütür,
  ama sadece yerinde duran iki tıklama sayılır (sürükleme bitişindeki tıklama saymaz).
- `WindowResizer`: sağ alt köşeden boyutlandırma. Sol ve üst kenar yerinde kalır, köşe
  imlecin ucunu izler; alt kenar görev çubuğunda, sağ kenar ekranın kenarında durur.
- `TitleBarLook`: odaktaki pencerenin başlığı görev çubuğunun resminde, onun mavisinin bir tık
  açık ve soluk tonunda (`TaskbarManager.TitleTone`); düğmeler daha parlak mavi / daha kırmızı.
  Katmanlar sahnede gerçek nesneler, `TaskbarManager` odağa göre soldurur.

**Görev çubuğu ve menüler**

- `TaskbarManager`: açık pencere başına bir düğme (`TaskbarItem`), Windows gibi tıklama
  (geri getir, öne al, küçült), odaktaki pencereyi bilir.
- `TrayMenu`: Başlat, ses ve ağ menülerinin ortak sınıfı. Açılış/kapanış, arkadaki perde
  (`*Backdrop`: dışarı tıklama menüyü kapatır ve tıklama alttakine de gider), aynı anda tek
  menü, `Esc` kapatır. `StartMenuController`, `SoundMenuController`,
  `NetworkMenuController` bundan türer.
- `MenuReveal`: menü açılırken XP gibi biraz yükselip belirir.
- `StartLogo`: Başlat düğmesindeki logo, menü açıkken döner.
- `DesktopIcon`: masaüstü simgesi, çift tıklamayla pencere açar.

**Tepsi**

- `NetworkTray` + `Signal`: sinyal çubukları (0–3) ve bağlantı. Oyun `Signal.Set` ile
  verir; kendi sahnemizde hep tam. Balonlar: "Connection Lost", "Weak Signal",
  "Connection Established".
- `Notifications` / `NotificationTray` / `NotificationBalloon` / `BalloonTail`: bildirim.
  `Notifications.Post(...)` balon çıkarır ve zildeki sayacı artırır; balonlar üst üste dizilir,
  kuyruğu ilgili simgeye eğilir.
- `AntivirusTray` (Apps altında): PleaGuard kalkanı, tıklayınca PleaGuard'ı açar.
- `TrayClock`: bilgisayarın saati, SS:dd.
- Ses: `SoundMenuController` (kaydırıcı ve sessiz, oturumlar arası saklanır),
  `SystemSoundManager` (tıklama, hata, uyarı, bildirim sesleri, sistem ses düzeyinde).

**Sistem**

- `LoginScreenController`: kilit ekranı. `Enter` girer, `Esc` ekrandan çıkar
  (`onExitScreen` olayı).
- `OsPower` / `OsState` / `RebootScreen` / `PowerNotice`: elektrik kesilince ekran kararır,
  ses kesilir; gelince yeniden başlatma ekranı (dönen çubuk halkası), sonra kilit ekranı.
  Pencereler korunur; girişten sonra küçük bir not kesintiyi söyler.
- `OsReset` + `IRestartReset`: bilgisayar baştan başlarken her şeyi unutur (pencereler,
  yazılar, Paint çizimi, Mayın Tarlası oyunu).
- `OsInput`: PleaOS'u ekranda gösteren oyunun kancaları (`Here`: oyuncu ekranda mı,
  `Loudness`: ses düzeyi). Boşsa klavye hep OS'un, ses tam.
- `OsCursor`: PleaOS'un kendi imleci. Ekrana tıklama fareyi alır, `Esc` geri verir. Şekli
  değişir: boyutlandırma köşesinde çift ok, yazı alanında I imleci (`CursorShape`).
  Boyutlandırırken imleç görev çubuğunun altına inmez (`SetFloor`).
- `TextClicks`: yazı alanında bir tıklama imleci koyar, iki tıklama kelimeyi, üç tıklama
  satırı seçer.
- `Lang` + `OsTranslator`: dil. Sahnedeki İngilizce yazılar `OsTranslator` ile, koddaki
  yazılar `Lang.T` / `Lang.F` ile çevrilir. Seçim oturumlar arası saklanır.
- Yardımcılar: `UiTween` (kısa animasyonlar), `ConsoleScale` (konsol yazısı pencereyle
  büyür), `NoDragScrollRect` (sürükleyerek kaydırma yok, tekerlek ve kaydırma çubuğu var),
  `SliderRelease`, `AboutWindow` (winver gibi; terminalde `pleaver`).

### Uygulamalar (`Scripts/Apps`)

| Uygulama | Özet |
| --- | --- |
| Minesweeper | 9×9, 10 mayın, ilk tıklama güvenli, bayrak, sayaç, süre; boş alanlar BFS ile açılır; mayınlar bomba simgesiyle. |
| Paint | Piksel tuval, yuvarlak fırça, silgi, boyutlar; hızlı çizgiler Bresenham ile birleştirilir. Tuval pencereyle büyür. |
| Notepad | Düz yazı. |
| Terminal | `help`, `cls`, `echo`, `ver`, `pleaver`, `time`, `exit`; ok tuşlarıyla eski komutlar. Yeni komut `Terminal.Register` ile. |
| PleaGuard | Antivirüs penceresi: bilgisayar korunuyor, bulunan bir şey yok. |
| Tutorial | İlk girişten sonra kendiliğinden açılır; pencereler, Başlat menüsü ve görev çubuğu, bildirimler, terminal. Sarı oklar ekranda gösterir (`TutorialTarget`), anlatılmayan yerler tıklanmaz (`TutorialBlocker`). |
| This PC | Planlandı. |

### Yeni uygulama eklemek

1. Penceresini `SampleScene`'de `Screen/Area_Windows` altına kur, `Window` ekle.
2. Başlığına `Tools > PleaOS > Add Title Bar Looks` ile odak görünümünü ekle.
3. Masaüstü simgesi ve/veya Başlat menüsü girdisi ekle.
4. Kodunu `Scripts/Apps/<Ad>/` altına koy.
5. Yazıları sahnede ya da `Lang.T(...)` ile İngilizce yaz, Türkçesini `pleaos.txt`'ye ekle.
6. Yeni görsel ya da ses varsa `Art/SOURCES.md`'ye satır ekle.

## Web simülasyonu

`Web-Simulation/frontend/`: Angular 22 (standalone bileşenler, sinyaller). Tek sayfa:
masaüstü, simgeler, sağ üstte duyuru, içinde ataernn.com açık bir Tarayıcı penceresi,
görev çubuğu. Unity'deki görselleri ve ölçüleri kullanır.

### Çalıştırma

```bash
cd Web-Simulation/frontend
npm install
npm start        # http://localhost:4200
npm run build    # dist/frontend/browser
```

Node 22.22.3+, 24.15+ ya da 26+. Vercel `Web-Simulation/frontend`'den yayınlar
(`vercel.json`). `ng build` bazen `angular.json`'a bir `analytics` kimliği yazar; o
commit'lenmez, geri alınır.

### Ölçü

Her şey Unity sahnesinin biriminde: `--u` = 1920 × 1080'lik ekranın bir birimi
(`styles.css`, en az 0.6 px). Ölçüler `calc(N * var(--u))` diye yazılır, N Unity'deki
değer; sayfa pencereyle Unity ekranı gibi büyür küçülür. `--taskbar-h` görev çubuğunun
ekranda görünen kısmı (56 birim; çubuk 62 birim, 6'sı ekranın altında, Unity'deki gibi).

### Dosyalar (`src/app`)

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

### Pencere (`OsWindow`)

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

### Tarayıcı (`Browser`)

- Site başka bir alan adında: iframe'in adresi ve geçmişi okunamaz. Adres çubuğu
  PleaOS'tan açılan son adresi gösterir; site içinde tıklanan bağlantılar onu
  ancak site adresini kendisi bildirirse değiştirir: `{ type: 'pleaos:address', url }` mesajı
  (sitenin `index.html`'ine konacak kod `Web-Simulation/README.md`'de). Site sadece kendi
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
- Bilinen sorunlar ve bekleyen eklenti fikri: `Web-Simulation/BROWSER.md`.

### Yeni parça eklemek

1. Kendi klasörünü aç: `apps/<ad>/<ad>.ts`, `.html`, `.css` (uygulama), ya da `desktop/`,
   `taskbar/` altında.
2. Uygulamaysa `app.html`'de bir `app-os-window` içine koy; ilk yerini `app.css`'te
   `--win-*` değişkenleriyle ver; görev çubuğu için `taskbarItems`'a ekle.
3. Görselleri Unity'nin `Art/` klasöründen `public/os/` altına kopyala; ölçüleri sahneden al.
