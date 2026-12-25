# Real-OS: çalışma notları

Claude için: ne nerede, neden öyle. Bir şeyi değiştirmeden önce burası okunur; bir adım bitince ya
da bir karar değişince ilgili yer güncellenir. Kullanıcıya anlatım `README.md` ve `roadmap.md`'de,
genel kurallar kökteki `PLEAOS.md`'de.

Son güncelleme: 26.12.2026

**Durum:** 2.5 bitti. Sıradaki: 2.6 (`Ctrl+C` yalnızca çalışan programı durdursun).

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
- `enable_utf8()`: terminalde `IUTF8` ayarını açar, Backspace çok byte'lı harfin (`ı`, `ş`) tamamını
  siler. Ayar terminale ait, sonraki her shell'de geçerli.
- `print_first_line(path)`: dosyanın ilk satırını yazar. Açılışta çekirdek sürümü ve bellek.
- Döngü: `fork` + `execl` ile `/bin/shell`'i başlatır, `waitpid` ile bekler, kapanınca 1 saniye sonra
  yeniden açar. Shell hiç açılamazsa kopya `_exit(1)` ile biter, yoksa ikinci bir `init` olurdu.

**`shell.c`**: komut satırı. `PleaOS <klasör>> ` sorar (`getcwd`), `fgets` ile satır okur (en fazla 127 byte).

- `help` komutları listeler; yeni komut eklenince listeye de yazılır.
- `cd <klasör>`: `chdir`, shell'in kendi içinde. Ayrı program olsaydı yalnızca kopyanın klasörü
  değişirdi. Yeni shell hep `/`'de başlar, klasörü `init`'ten alır.
- `exit` shell'i bitirir (`init` yenisini açar), `shutdown` kapatır, `restart` yeniden başlatır.
- Başka her komut program olarak çalışır: `fork` + `execvp`, shell `waitpid` ile bekler. PATH tanımlı
  değil; `execvp` o zaman `/bin` ve `/usr/bin`'e bakar. Program yoksa kopya `_exit(1)` ile biter.
  Sonuç kodu şimdilik kullanılmıyor.
- `split_line(line, args)`: satırı yerinde böler (`from` okur, `to` yazar), `"` içindeki boşluk kelimeyi
  bitirmez, tırnaklar silinir. `'` ve `\` desteklenmiyor, kapanmayan tırnak satır sonuna kadar sürer. `args[0]` komut, sonu `NULL` (`exec`'in istediği
  biçim). En fazla 15 kelime, fazlası sessizce atılır. 127 byte'tan uzun
  satırın kalanı ayrı komut gibi okunur.
- `shut_down(action, message)`: mesajı yazar, `sync`, 1 saniye bekler, `reboot` system call'u.
- `Ctrl+D` shell'i kapatmaz, yeniden sorar. `Ctrl+C` şimdilik yalnızca `^C` yazar (2.6).
- Backspace ve yazılanın görünmesi çekirdeğin terminal katmanında (tty), bizim kodumuzda değil.

**`echo.c`**: parametrelerini aralarında birer boşlukla yazar.

**`cat.c`**: verilen dosyanın tamamını `fgets` ile satır satır yazar. Tek dosya alır; yalnızca metin
dosyaları için (`\0` içeren dosyada satırın kalanı yazılmaz).

**`ls.c`**: klasördeki adları her satıra bir tane yazar, sırasız (`readdir` sırası). Klasör verilmezse
bulunulan klasör (`.`). Noktayla başlayanlar gizli.

## Çalıştırma

`make run` derler, paketler, QEMU'da açar (KVM yok, yaklaşık 7 saniye). `shutdown` ile kapanır;
cevap vermezse `Ctrl+A`, sonra `X`. `Makefile` girintileri Tab olmalı.

**Yeni program eklemek:** `src/<ad>.c` yaz, `Makefile`'a `build/rootfs/bin/<ad>` kuralını ekle ve
`initramfs.gz`'nin bağlı olduklarına yaz.

**Hazır program denemek:** `-static` olanı `build/rootfs/bin/`'e kopyala, `build/initramfs.gz`'yi sil,
`make run`. Mint'in `busybox`'ı böyle çalıştı (25.12.2026). Uzak hedef VS Code, bu yüzden 5. adımda
Wayland gerekir.

## Takıldığımız hatalar

| Belirti | Sebep |
| --- | --- |
| Yazılana cevap gelmiyor | `if`'in `{ }`'i eksik, `continue` her seferinde çalışıyor |
| Ekranda `shutdown`, shell'e giden `shutd�own` ya da `sjhutdown` | Türkçe harf + Backspace, `IUTF8` kapalıydı |
| Baştaki boşlukla `  shutdown` çalışmıyor | `args[0]` yerine `line` karşılaştırılmış |
| `cat /yok` çöküyor (`Segmentation fault`) | `fopen`'dan sonra `file == NULL` yerine `argc`'ye bakılmış |
| `implicit declaration of function` | Fonksiyon kullanıldığı yerin altında yazılmış |
