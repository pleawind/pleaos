# Real-OS: çalışma notları

Gerçek PleaOS'un özeti: ne nerede, neden öyle. Bir şeyi değiştirmeden önce burası okunur; bir
özellik eklenince ya da bir karar değişince burası da güncellenir. Biten ve sıradaki adımlar
`progress.md`'de.

Son güncelleme: 22.12.2026

## Kararlar

- **C + Assembly, 32-bit x86 (i686).** 64-bit, ilk yazıdan önce paging kurmayı gerektirirdi.
- **Şimdilik QEMU'da çalışıyor**, BIOS ile. Derleyici sistemin `gcc`'si (`-m32 -ffreestanding`);
  cross-compiler ihtiyaç doğunca.
- **Önce kernel, sonra kendi bootloader'ımız.** O gelene kadar kernel'i QEMU'nun `-kernel`
  seçeneği yüklüyor (Multiboot).
- **Diskte önce MBR**, istenirse sonra GPT. Bölüm okuma ayrı bir katman olacak.

## Açılış sırası

`BIOS → QEMU (-kernel) → _start (entry.asm) → kernel_main (kernel.c) → hlt`

## Klasörler

- `kernel/`: kernel.
- `boot/`: bootloader. Henüz kernel'i yüklemiyor, ayrı çalışıyor.

## Kernel (`kernel/`)

Her kod dosyasının başında ne yaptığını anlatan bir özet, adından anlaşılmayan fonksiyonların
üstünde de `/** ... */` var (C#'taki `<summary>` gibi, İngilizce).

**`entry.asm`**: giriş noktası.

- Multiboot imzası (magic, flags, checksum; toplamları 0). Dosyanın ilk 8 KiB'ında olmalı.
- 16 KiB stack ayırır, `esp`'yi tepesine koyar, `kernel_main`'i çağırır.
- `kernel_main` dönerse `.hang`: interrupt'ları kapatır, işlemciyi durdurur.

**`linker.ld`**: kernel'i 1 MiB'den başlatır. Sıra: `.multiboot`, `.text`, `.rodata`, `.data`,
`.bss`.

**`kernel.c`**: şimdilik her şey burada.

Ekran, VGA metin belleği (`0xB8000`), 80 × 25. Her hücre 2 byte: altta harf, üstte renk
(zemin + yazı, `0x1F` = mavi üstüne beyaz).

- `clear_screen(color)`: her hücreye boşluk yazar, ekran o zemin rengine boyanır. İmleci
  başa almaz.
- `print_at(row, col, color, text)`: verilen yere yazar. İmleci oynatmaz, kaydırmaz.
- `str_length(text)`: `\0`'a kadar harf sayar.
- `print_centered(row, color, text)`: sütunu hesaplayıp `print_at`'e verir.

Akan yazı, `cursor_row` / `cursor_col` ile kaldığı yeri hatırlar. Başlıkların altında kalsın diye
6. satırdan başlar.

- `put_char(color, c)`: tek harf. `\n` alt satıra iner; 80. sütuna gelince de kendisi iner.
- `scroll(color)`: ekran dolunca satırları bir yukarı taşır, sonuncuyu boşaltır.
- `print(color, text)`: metni harf harf `put_char`'a verir.
- `print_int(color, number)`: rakamları tersten biriktirip sondan yazar. Yalnızca `unsigned`.

Serial port (COM1, `0x3F8`), QEMU'yu başlatan terminale mesaj.

- `outb(port, value)`: port'a 1 byte gönderir (inline assembly).
- `serial_print(text)`: metni harf harf gönderir. Hız ayarı ve hazır olmasını bekleme yok;
  gerçek bilgisayarda gerekecek.

## Bootloader (`boot/`)

**`boot.asm`**: boot sector, diskin ilk 512 byte'ı. BIOS onu `0x7C00`'e yükleyip 16-bit modda
(real mode) başlatır.

- `org 0x7C00` ve `ds = 0`: adresler doğru hesaplansın diye.
- Metni BIOS'un `int 0x10` (`ah = 0x0E`) fonksiyonuyla harf harf yazar.
- `times` 510. byte'a kadar sıfırla doldurur, sonuna `0xAA55` imzası gelir. İmza yerinde değilse
  BIOS diski açmaz.

`boot/` içinde `make run`, `boot.bin`'i QEMU'da disk olarak açar (`-kernel` yok).

## Çalıştırma

`kernel/` içinde:

| Komut | Ne yapar |
| --- | --- |
| `make` | Değişen dosyaları derler, `kernel.elf` üretir |
| `make run` | Derler, QEMU'da açar; serial mesajlar terminale gelir |
| `make debug` | QEMU'yu durmuş açar, GDB'yi 1234 numaralı port'ta bekler |
| `make clean` | Derleme çıktılarını siler |

`make debug` açıkken ikinci terminalde:

```bash
gdb -q kernel.elf -ex "target remote :1234" -ex "break print_int" -ex "continue"
```

`Makefile` girintileri Tab olmalı. `ld`'nin `RWX permissions` uyarısı şimdilik bilinen ve zararsız.
