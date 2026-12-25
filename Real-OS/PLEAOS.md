# Real-OS: çalışma notları

Claude için: ne yaptık, ne nerede, neden öyle. Bir şeyi değiştirmeden önce burası okunur; bir adım
bitince ya da bir karar değişince burası da güncellenir. Sıradaki adımlar `roadmap.md`'de.

Son güncelleme: 25.12.2026

## Yaptıklarımız

- **1.1** (25.12.2026) `init.c` yazıldı; selam yazısını ve süreç numarasını basıyor. Mint'te
  sıradan bir program olarak çalıştı (PID 3243).
- **1.2** (25.12.2026) `init`, `initramfs.gz` olarak paketlendi ve Mint'in çekirdeğiyle QEMU'da
  açıldı: `Hello from PleaOS! My PID is 1`.

## Kararlar

- **Linux çekirdeği üzerine kuruluyor**, 64-bit. Donanım sürücüleri Linux'tan geliyor; çekirdeğin
  başlattığı programlar bizim.
- **Şimdilik Mint'in kendi çekirdeği** kullanılıyor. Kendi ayarlarımızla derlemek 3. adımda.
- **Çekirdek repoya konmaz**, derleme çıktıları da (`.gitignore`).
- Önceki kernel (C + Assembly, sıfırdan) `real-os-from-scratch` etiketinde.

## Açılış sırası

`QEMU → vmlinuz (Linux çekirdeği) → initramfs.gz belleğe açılır → init (PID 1)`

Bootloader'ın işini şimdilik QEMU'nun `-kernel` ve `-initrd` seçenekleri yapıyor.

## Dosyalar

Her kod dosyasının başında ne yaptığını anlatan İngilizce bir özet yorumu var; adından
anlaşılmayan fonksiyonların üstüne de `/** ... */` yazılır (C#'taki `<summary>` gibi).

| Dosya | Ne | Repoda |
| --- | --- | --- |
| `init.c` | Çekirdeğin başlattığı ilk program | Evet |
| `init` | `init.c`'nin derlenmiş hâli | Hayır |
| `initramfs.gz` | Çekirdeğin belleğe açtığı küçük dosya sistemi; içinde yalnızca `init` var | Hayır |
| `vmlinuz` | Sıkıştırılmış Linux çekirdeği, Mint'ten kopya | Hayır |

**`init.c`**

- Selam yazısını ve süreç numarasını (`getpid`) yazar. Çekirdek başlattıysa numara 1'dir.
- `pause()` döngüsüyle uyur. PID 1 biterse çekirdek durur (kernel panic).
- `-static` ile derlenir: sistemde kütüphane dosyası yok, `printf` programın içine gömülür.

## Çalıştırma

`Real-OS/` içinde. Çekirdeği bir kez kopyalamak yeterli:

```bash
sudo install -m 644 /boot/vmlinuz-$(uname -r) vmlinuz
```

`init.c` her değiştiğinde:

```bash
gcc -static -Wall init.c -o init
echo init | cpio -o -H newc | gzip > initramfs.gz
qemu-system-x86_64 -m 512 -kernel vmlinuz -initrd initramfs.gz -append "console=ttyS0 quiet" -nographic
```

QEMU'dan çıkış: `Ctrl+A`, bırak, sonra `X`.
