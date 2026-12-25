# Real-OS: yol haritası

Gerçek PleaOS'ta neredeyiz, sırada ne var. Biten adım burada işaretlenir.

Son güncelleme: 26.12.2026

**Şu an:** PleaOS QEMU'da açılıyor, yazdığına cevap veriyor, `shutdown` ve `restart` ile
kapanıyor. Shell ayrı bir program oldu. Yazılan satır komut ve
parametrelere ayrılıyor. `help` ve `cd`
çalışıyor, `/bin`'deki programlar adıyla başlıyor. `echo`, `cat` ve
`ls` yazıldı. **1. ana adım ve 2.1-2.5 bitti**, sırada **2.6** var.

Bir adım çalışmadan sonrakine geçilmez; ileriki adımların
ayrıntısı oraya gelince değişebilir.

## 1. Linux çekirdeği + kendi `init`'imiz

Hedef: PleaOS açılıyor, yazılana cevap veriyor, düzgün kapanıyor.

- [x] **1.1** `init.c`: Mint'te sıradan bir program olarak çalıştı
- [x] **1.2** `initramfs.gz`: aynı program QEMU'da PID 1 olarak çalıştı
- [x] **1.3** Klavyeden satır okuma ve cevap verme
- [x] **1.4** `Makefile`: `make run`, `make clean`; dosyalar `src/`, `build/`, `kernel/` olarak ayrıldı
- [x] **1.5** `/proc`, `/sys` ve `/dev`'i bağlama (`mount`)
- [x] **1.6** Bilgisayarı kapatma ve yeniden başlatma (`reboot` system call'u)

Öğrenilen: kernel space / user space, system call, PID 1, initramfs.

## 2. Basit shell

Hedef: komut yazınca program çalışıyor, bitince yeni komut bekleniyor.

- [x] **2.1** Shell ayrı bir program; `init` onu başlatıyor, kapanırsa yeniden açıyor
- [x] **2.2** Yazılan satırı komut ve parametrelere ayırma
- [x] **2.3** Shell'in kendi komutları: `help`, `cd`, `exit`
- [x] **2.4** Program çalıştırma: `fork`, `exec`, `wait`
- [x] **2.5** Kendi küçük programlarımız
  - [x] `echo`
  - [x] `cat`
  - [x] Shell'de tırnak: `echo "merhaba dünya"` tek parametre olsun, tırnaklar yazılmasın
  - [x] `ls`
- [ ] **2.6** `Ctrl+C` yalnızca çalışan programı durdursun (signal)
- [ ] **2.7** Çıktıyı dosyaya ve başka programa verme: `>` ve `|`

Öğrenilen: süreçler, file descriptor, signal, pipe.

## 3. Kendi derlediğimiz çekirdek

Hedef: Mint'in çekirdeği yerine, ayarlarını bizim seçtiğimiz çekirdek açılıyor.

- [ ] **3.1** Kaynağı kernel.org'dan indirme, derleme araçlarını kurma
- [ ] **3.2** Küçük bir ayarla (`.config`) derleyip QEMU'da açma
- [ ] **3.3** Gereksiz özellikleri kapatma; boyutu ve açılış süresini karşılaştırma
- [ ] **3.4** Kendi küçük kernel module'ümüz

Öğrenilen: çekirdek ayarları, sürücünün çekirdeğe gömülü ya da modül olması.

## 4. Açılabilir imaj ve gerçek bilgisayar

Hedef: PleaOS USB'den gerçek bir bilgisayarda açılıyor.

- [ ] **4.1** Disk imajı: bölümleme tablosu (GPT), dosya sistemi, bootloader (GRUB)
- [ ] **4.2** İmajı QEMU'da UEFI ile, `-kernel` olmadan açma
- [ ] **4.3** Dosyaların kapanınca kaybolmaması: diskteki kök dosya sistemi (ext4)
- [ ] **4.4** USB'ye yazıp gerçek bilgisayarda açma. Yanlış diske yazmak veri siler; hedef disk iki
  kez kontrol edilir

Öğrenilen: UEFI, bölümler, dosya sistemi, açılışın tamamı.

## 5. Masaüstü

Hedef: gerçek PleaOS'ta fareyle kullanılan, simülasyonlara benzeyen bir masaüstü.

Dil: Rust (karar 25.12.2026). init, shell ve küçük programlar C olarak kalır.

- [ ] **5.1** Ekrana piksel çizme (DRM/KMS), Unity sürümünün duvar kâğıdını gösterme
- [ ] **5.2** Klavye ve fare olayları (evdev), imleç
- [ ] **5.3** Yazı tipi, düğme, sürüklenen pencere
- [ ] **5.4** Görev çubuğu, Başlat menüsü, saat
- [ ] **5.5** İlk uygulama: Terminal, içinde 2. adımdaki shell

En uzun adım bu. Karar oraya gelince: her şeyi kendimiz mi çizeceğiz, hazır bir grafik sistemi mi
(Wayland) kullanacağız? VS Code gibi hazır uygulamalar için Wayland gerekir.

## Uzak hedef: hazır uygulamalar

Hedef: başkalarının yazdığı Linux uygulamaları PleaOS'ta çalışıyor. Kolaydan zora:

- [ ] Tek dosyalık hazır bir program: `busybox` (2.5'ten sonra denenebilir)
- [ ] Ortak kütüphane isteyen bir program: `nano`
- [ ] Basit bir Wayland penceresi (5. adımdan sonra)
- [ ] VS Code

## Sonrası için fikirler

Ağ ve internet, kullanıcı girişi, ses, paket kurma, diske kurulum programı.
