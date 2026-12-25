# Real-OS: Claude'un notları

Yalnızca Claude için kısa notlar; kullanıcıya anlatım `README.md` ve `roadmap.md`'de. Adım bitince
ya da karar değişince güncellenir. Çalışma biçimi ve genel kurallar kökteki `PLEAOS.md`'de.

Son güncelleme: 25.12.2026

## Durum

- Son biten: 1.6 (1. ana adım tamam). Sıradaki: 2.1 (shell ayrı program, `init` başlatıyor).
- Kod: `src/init.c`, PID 1. `PleaOS> ` sorar, `fgets` ile satır okur, geri yazar. Komutlar: `shutdown`,
  `restart`; shell'e geçince oraya taşınacak.

## Yapılanlar

- **1.1** `init.c`, Mint'te sıradan program olarak çalıştı.
- **1.2** initramfs + Mint çekirdeği, QEMU'da PID 1.
- **1.3** Klavyeden okuma ve cevap. Takılınan yer: `if`'in `{ }`'i ve `== NULL` eksikti, `continue`
  hep çalışıyordu.
- **1.4** `Makefile` (`make run`, `make clean`).
- Klasör düzeni: `src/`, `build/`, `kernel/`.
- **1.5** `mount_fs` ile `/proc`, `/sys`, `/dev`; `print_first_line` ile çekirdek sürümü ve bellek.
  Takılınan yer: fonksiyonlar `main`'in altına yazılmıştı (implicit declaration).
- **1.6** `shut_down`: `sync` + `reboot(RB_POWER_OFF / RB_AUTOBOOT)`; komutlar `strcmp` ile.
  Adları kullanıcı seçti: `shutdown`, `restart`.

## Kararlar

- Linux çekirdeği üzerine, 64-bit. Sıfırdan kernel'e dönülmeyecek (25.12.2026'da tekrar soruldu);
  eskisi `real-os-from-scratch` etiketinde.
- Çekirdek şimdilik Mint'ten kopya; kendi derlememiz 3. adımda.
- `kernel/vmlinuz` `build/` dışında: `make clean` silmesin, kopyalamak `sudo` istiyor.
- Bölümleme tablosu GPT (4. adım).

## Teknik

- Açılış: QEMU `-kernel` / `-initrd` → vmlinuz → `build/initramfs.gz` belleğe açılır → `/init`.
- `build/rootfs/` PleaOS'un `/` dizini; yeni programlar `build/rootfs/bin/` altına gidecek.
- Her program `-static`: rootfs'ta kütüphane yok.
- PID 1 bitmemeli (kernel panic).
- Satır düzenleme (Backspace, echo) çekirdeğin tty katmanında, bizim kodumuzda değil.
- `Ctrl+C` şimdilik yalnızca `^C` yazıyor; 2.6'da ele alınacak.
- Kod dosyasının başında İngilizce özet yorumu; adından anlaşılmayan fonksiyonun üstünde `/** ... */`.
- QEMU'da KVM yok (geliştirme makinesi de sanal), açılış yaklaşık 7 saniye.
