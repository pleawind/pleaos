# Real-OS: progress

What has been built, where we are and what comes next. Updated after every step.

[English](#english) · [Türkçe](#türkçe)

## English

Last updated: 22.12.2026

**Now:** Milestone 2 is done. We are writing our own bootloader; reading from the disk comes next.

### Roadmap

- [x] 1. Boot and first text
- [x] 2. Terminal and debugging
- [ ] In between: our own bootloader
- [ ] 3. Interrupts
- [ ] 4. Timer and keyboard
- [ ] 5. Memory management
- [ ] 6. Processes and scheduler

### Done

#### 1. Boot and first text

- [x] **1.1** `entry.asm` and `linker.ld`: Multiboot header, first letters on the screen
- [x] **1.2** Stack setup and the move from Assembly to C (`kernel_main`)
- [x] **1.3** `Makefile`: `make`, `make run`, `make clean`
- [x] **1.4** `print_at`: text at any place on the screen

#### 2. Terminal and debugging

- [x] **2.1** `clear_screen`: clears the screen
- [x] **2.2** `str_length` and `print_centered`: centered text
- [x] **2.3** `put_char`: a cursor that remembers its place, `\n` for a new line
- [x] **2.4** `print`: text that continues where the last one ended
- [x] **2.5** `scroll`: moves the lines up when the screen is full
- [x] **2.6** Text longer than 80 columns continues on the next line
- [x] **2.7** `print_int`: prints numbers
- [x] **2.8** `outb` and `serial_print`: messages to the Linux terminal
- [x] **2.9** `make debug`: stops the kernel and looks inside with GDB

### In progress: bootloader (`boot/`)

QEMU loads the kernel for now (`-kernel`). We will do this ourselves:

- [x] A 512-byte boot sector: started by the BIOS, prints a message
- [ ] Reading from the disk through the BIOS
- [ ] Switching from 16-bit to 32-bit (protected mode)
- [ ] Loading the kernel into memory and jumping to it

### Later

- **3. Interrupts:** GDT, IDT, exceptions, PIC. Goal: the kernel catches a division by zero.
- **4. Timer and keyboard:** IRQs, PIT, scancodes. Goal: a pressed key shows up on the screen.
- **5. Memory management:** physical memory, paging, heap. Goal: our own `kmalloc`.
- **6. Processes and scheduler:** context switch, round-robin. Goal: two tasks take turns.
- **Ideas for afterwards:** user mode, system calls, a shell, a file system (MBR first, GPT if wanted).

### Known gaps

- The serial port's speed is not set and the kernel does not wait until it is ready. QEMU does
  not need this; a real computer will.
- `print_int` cannot print negative numbers.
- Turkish letters (ş, ğ, ı...) do not show correctly on the screen.

### Errors we ran into

| Symptom | Cause |
| --- | --- |
| `parser: instruction expected` | A misspelled instruction (`mow` instead of `mov`) |
| No error, but a section is not found | Upper and lower case differ (`.Multiboot` and `.multiboot`) |
| It compiles, but the text from C is missing | `kernel_main` was never called |
| `expected ';' before '}'` | A missing `;` at the end of a line |
| `expected declaration or statement at end of input` | A `}` that was never closed |
| `Boot failed: not a bootable disk` | The boot signature is missing or not in bytes 511-512 (the `times` line was deleted) |
| A change has no effect | The file was not compiled again; `make` takes care of this |
| QEMU opens twice | The old `run` line was still in the `Makefile` |
| `next` does not answer in GDB | `continue` ran the kernel to its end; press `Ctrl+C` |

### Interview review

Try to answer without looking:

1. What happens between switching the computer on and seeing text on the screen?
2. What does little-endian mean?
3. Why does the stack have to be set up before moving to C? Which way does it grow?
4. Why is `volatile` needed?
5. How does C know where a text ends? Write your own `strlen`.
6. How is a number printed without a library?
7. What is the difference between memory-mapped I/O and port I/O?

## Türkçe

Ne yaptık, neredeyiz, sırada ne var. Her adım bitince güncellenir.

Son güncelleme: 22.12.2026

**Şu an:** 2. kilometre taşı bitti. Kendi bootloader'ımızı yazıyoruz, sırada diskten okuma var.

### Yol haritası

- [x] 1. Boot ve ilk yazı
- [x] 2. Terminal ve debug
- [ ] Ara adım: kendi bootloader'ımız
- [ ] 3. Interrupt'lar
- [ ] 4. Timer ve klavye
- [ ] 5. Bellek yönetimi
- [ ] 6. Süreçler ve scheduler

### Yaptıklarımız

#### 1. Boot ve ilk yazı

- [x] **1.1** `entry.asm` ve `linker.ld`: Multiboot imzası, ekrana ilk harfler
- [x] **1.2** Stack kurup Assembly'den C'ye geçiş (`kernel_main`)
- [x] **1.3** `Makefile`: `make`, `make run`, `make clean`
- [x] **1.4** `print_at`: ekranın istenen yerine metin yazma

#### 2. Terminal ve debug

- [x] **2.1** `clear_screen`: ekranı temizleme
- [x] **2.2** `str_length` ve `print_centered`: metni ortalama
- [x] **2.3** `put_char`: yerini hatırlayan imleç, `\n` ile alt satır
- [x] **2.4** `print`: metni kaldığı yerden yazma
- [x] **2.5** `scroll`: ekran dolunca yukarı kaydırma
- [x] **2.6** 80 sütunu aşan yazının alt satırdan devam etmesi
- [x] **2.7** `print_int`: sayı yazdırma
- [x] **2.8** `outb` ve `serial_print`: Linux terminaline mesaj gönderme
- [x] **2.9** `make debug`: GDB ile kernel'i durdurup içine bakma

### Şu anki iş: bootloader (`boot/`)

Şu an kernel'i QEMU yüklüyor (`-kernel`). Bu işi kendimiz yapacağız:

- [x] 512 byte'lık boot sector: BIOS açıyor, ekrana metin yazıyor
- [ ] BIOS ile diskten okuma
- [ ] 16-bit'ten 32-bit'e geçiş (protected mode)
- [ ] Kernel'i belleğe yükleyip ona atlama

### Daha sonra

- **3. Interrupt'lar:** GDT, IDT, exception'lar, PIC. Hedef: sıfıra bölme hatasını kernel yakalasın.
- **4. Timer ve klavye:** IRQ, PIT, scancode. Hedef: basılan harf ekrana çıksın.
- **5. Bellek yönetimi:** fiziksel bellek, paging, heap. Hedef: kendi `kmalloc`'umuz.
- **6. Süreçler ve scheduler:** context switch, round-robin. Hedef: iki görev sırayla çalışsın.
- **Sonrası için fikirler:** user mode, system call, shell, dosya sistemi (önce MBR, istenirse GPT).

### Bilinen eksikler

- Serial port'un hız ayarı ve hazır olmasını bekleme yok. QEMU'da gerekmiyor, gerçek
  bilgisayarda gerekecek.
- `print_int` eksi sayı yazamıyor.
- Türkçe karakterler (ş, ğ, ı...) ekranda doğru çıkmıyor.

### Karşılaştığımız hatalar

| Belirti | Sebep |
| --- | --- |
| `parser: instruction expected` | Komut yanlış yazılmış (`mow` yerine `mov`) |
| Hata yok ama bölüm bulunmuyor | Büyük/küçük harf farkı (`.Multiboot` ve `.multiboot`) |
| Derleniyor ama C'nin yazısı çıkmıyor | `kernel_main` hiç çağrılmamış |
| `expected ';' before '}'` | Satır sonunda `;` eksik |
| `expected declaration or statement at end of input` | Kapanmamış `}` |
| `Boot failed: not a bootable disk` | Boot imzası yok ya da 511-512. byte'larda değil (`times` satırı silinmiş) |
| Değişiklik etki etmiyor | Dosya yeniden derlenmemiş; `make` bunu kendisi takip eder |
| QEMU iki kez açılıyor | `Makefile`'da eski `run` satırı kalmış |
| GDB'de `next` cevap vermiyor | `continue` kernel'i sonuna kadar çalıştırmış; `Ctrl+C` |

### Mülakat için tekrar

Bakmadan anlatmayı dene:

1. Bilgisayar açıldıktan ekranda yazı çıkana kadar neler oluyor?
2. Little-endian ne demek?
3. C'ye geçmeden önce neden stack kurmak gerekiyor? Stack hangi yöne büyür?
4. `volatile` neden gerekli?
5. C'de metnin bittiği nasıl anlaşılır? `strlen`'i kendin yaz.
6. Bir sayı kütüphane olmadan ekrana nasıl yazılır?
7. Memory-mapped I/O ile port I/O arasındaki fark nedir?
