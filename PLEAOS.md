# PleaOS — çalışma notları

Bu dosya projenin özeti: bir şeyi değiştirmeden önce burası okunur, kodu baştan okumak
gerekmesin diye. Bir özellik eklenince ya da bir karar değişince burası da güncellenir.

Son güncelleme: 25.12.2026

## Depo

| Klasör | Ne | Durum |
| --- | --- | --- |
| `Unity-Simulation/` | Asıl PleaOS: Unity 6000.5.3f1 projesi | Geliştiriliyor |
| `Web-Simulation/frontend/` | Tarayıcıdaki PleaOS: Angular 22 | Geçici olarak askıda, ama vitrin olarak yayında (Vercel) |
| `Real-OS/` | Gerçek PleaOS: Linux çekirdeği + kendi programlarımız (C) | Yeni başladı |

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
- **Push'u kullanıcı yapar.** Commit hazırlanır, `git push github main` ve `git push origin main`
  komutları ona bırakılır.
- **Web tarafında her şey `app.ts`'e yazılmaz.** Her parça kendi klasöründe, kendi
  `.ts` / `.html` / `.css` dosyasıyla (`Web-Simulation/PLEAOS.md`).

## Real-OS

Gerçek bilgisayarda açılan PleaOS. Claude öğretmen gibi adım adım anlatır, kontrol eder; adım
çalışmadan sonrakine geçilmez.

**Anlatım biçimi** (kullanıcının isteği, 22.12.2026): Büyük blokları açıklamadan yapıştırtmak da,
"kendin yaz" deyip yalnız bırakmak da olmuyor. Kod küçük parçalar hâlinde, her parça doğrudan ve
sade açıklanarak, sayılarla örneklenerek verilir.

**Kim yazar** (25.12.2026): Yeni kodu kullanıcı yazar. Var olanı taşıma, bölme, yeniden düzenleme
gibi işleri, özet yorumlarını ve notları Claude yapar, sonra ne değiştiğini anlatır.

- **Karar (25.12.2026): Linux çekirdeği üzerine kurulacak.** Sıfırdan kernel'de her donanım için
  sürücü yazmak gerekirdi; Linux bunları hazır getiriyor. Klasörü `Real-OS/`;
  notlar `Real-OS/PLEAOS.md`, anlatım `Real-OS/README.md`, adımlar `Real-OS/roadmap.md`.
- **Çekirdeğin kaynağı repoya konmaz** (on binlerce dosya); nereden indirileceği yazılır.
- **Yol haritası:** 1) QEMU'da Linux çekirdeği + kendi `init`'imiz 2) basit shell 3) kendi
  ayarlarımızla derlenen çekirdek 4) açılabilir imaj, USB'den gerçek bilgisayar 5) masaüstü.
- **Sıfırdan yazılan kernel** (C + Assembly, kendi bootloader'ı) `real-os-from-scratch` etiketinde
  duruyor; notları orada `Real-OS/PLEAOS.md` ve `Real-OS/progress.md`.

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

Tarayıcıdaki PleaOS: tek sayfalık masaüstü, içinde Tarayıcı penceresi (Angular 22).

- **`Web-Simulation/PLEAOS.md`**: çalıştırma, ölçü birimi, dosyalar, pencere ve Tarayıcı, yeni
  parça ekleme. Web'de bir şey değiştirmeden önce orası okunur.
- **`Web-Simulation/BROWSER.md`**: Tarayıcı'nın bilinen sorunları ve bekleyen eklenti fikri.
