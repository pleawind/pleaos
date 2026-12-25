# Real-OS: çalışma notları

Claude için: ne nerede, neden öyle. Bir şeyi değiştirmeden önce burası okunur; bir adım bitince ya
da bir karar değişince ilgili yer güncellenir. Kullanıcıya anlatım `README.md` ve `roadmap.md`'de,
genel kurallar kökteki `PLEAOS.md`'de.

Son güncelleme: 25.12.2026

**Durum:** 2.1 bitti. Sıradaki: 2.2 (satırı komut ve parametrelere ayırma).

## Kararlar

- **Linux çekirdeği üzerine, 64-bit.** Sıfırdan kernel'e dönülmeyecek; eskisi
  `real-os-from-scratch` etiketinde.
- **Çekirdek şimdilik Mint'ten kopya.** Kendi derlememiz 3. adımda.
- **Her program `-static`.** PleaOS'un içinde kütüphane dosyası yok.
- **Komut adlarını kullanıcı seçer:** `shutdown`, `restart` (Linux'taki `poweroff`, `reboot` değil).
- **Bölümleme tablosu GPT** (4. adım).
- **Masaüstü (5. adım) Rust ile.** Kullanıcının sebebi: bellek hataları ve hız. init, shell ve küçük
  programlar C'de kalır.

## Açılış sırası

`QEMU → vmlinuz → initramfs.gz belleğe açılır → /init (PID 1) → /bin/shell`

## Klasörler

- `src/`: yazdığımız kod, program başına bir dosya.
- `build/`: derleme çıktıları, `make clean` siler. `build/rootfs/` PleaOS'un `/` dizini olur;
  `init` kökünde, diğer programlar `bin/` altında. `initramfs.gz` onun paketi.
- `kernel/vmlinuz`: çekirdek. `build/` dışında, çünkü `make clean` silmemeli; kopyalamak `sudo` ister.

## Programlar (`src/`)

Her dosyanın başında ne yaptığını anlatan bir özet, adından anlaşılmayan fonksiyonların üstünde
`/** ... */` var (C#'taki `<summary>` gibi, İngilizce). Bir fonksiyon değişince özeti de değişir.

**`init.c`**: çekirdeğin başlattığı ilk program, PID 1. Biterse çekirdek durur (kernel panic).

- `mount_fs(type, path)`: klasörü açar, çekirdeğin dosya sistemini bağlar. `/proc`, `/sys`, `/dev`.
- `print_first_line(path)`: dosyanın ilk satırını yazar. Açılışta çekirdek sürümü ve bellek.
- Döngü: `fork` + `execl` ile `/bin/shell`'i başlatır, `waitpid` ile bekler, kapanınca 1 saniye sonra
  yeniden açar. Shell hiç açılamazsa kopya `_exit(1)` ile biter, yoksa ikinci bir `init` olurdu.

**`shell.c`**: komut satırı. `PleaOS> ` sorar, `fgets` ile satır okur (en fazla 127 byte).

- `exit` shell'i bitirir (`init` yenisini açar), `shutdown` kapatır, `restart` yeniden başlatır.
  Bilinmeyen satır geri yazılır.
- `shut_down(action, message)`: mesajı yazar, `sync`, 1 saniye bekler, `reboot` system call'u.
- `Ctrl+D` shell'i kapatmaz, yeniden sorar. `Ctrl+C` şimdilik yalnızca `^C` yazar (2.6).
- Backspace ve yazılanın görünmesi çekirdeğin terminal katmanında (tty), bizim kodumuzda değil.

## Çalıştırma

`make run` derler, paketler, QEMU'da açar (KVM yok, yaklaşık 7 saniye). `shutdown` ile kapanır;
cevap vermezse `Ctrl+A`, sonra `X`. `Makefile` girintileri Tab olmalı.

**Yeni program eklemek:** `src/<ad>.c` yaz, `Makefile`'a `build/rootfs/bin/<ad>` kuralını ekle ve
`initramfs.gz`'nin bağlı olduklarına yaz.

## Takıldığımız hatalar

| Belirti | Sebep |
| --- | --- |
| Yazılana cevap gelmiyor | `if`'in `{ }`'i eksik, `continue` her seferinde çalışıyor |
| `implicit declaration of function` | Fonksiyon kullanıldığı yerin altında yazılmış |
