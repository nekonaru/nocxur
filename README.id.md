<div align="center">
  <img src="assets/nocxur-mark.png" alt="Logo Nocxur" width="120" />
  <h1>Nocxur: Bertahan Semalam</h1>
  <p><b>Bertahan satu malam sepuluh menit melawan gelombang yang terus menguat, gabungkan skill elemen,<br/>
  dan tumbuhkan kekuatan permanen antar run.</b></p>

  <a href="https://github.com/nekonaru/nocxur/releases"><img src="https://img.shields.io/github/v/release/nekonaru/nocxur?style=flat-square&color=blue" alt="Rilis" /></a>
  <a href="https://github.com/nekonaru/nocxur/actions/workflows/ci.yml"><img src="https://github.com/nekonaru/nocxur/actions/workflows/ci.yml/badge.svg" alt="CI" /></a>
  <img src="https://img.shields.io/badge/JavaScript-ES2022-F7DF1E?style=flat-square&logo=javascript&logoColor=black" alt="JavaScript" />
  <img src="https://img.shields.io/badge/Platform-Browser%20Web-5EE6E6?style=flat-square" alt="Platform" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="Lisensi" />
  <img src="https://img.shields.io/badge/Status-Aktif-brightgreen?style=flat-square" alt="Status" />
</div>

<br />

[English](README.md) | **Bahasa Indonesia**

> [!NOTE]
> Nocxur berjalan sepenuhnya offline di browser. Progres disimpan hanya di local storage browser di perangkat ini. Tidak ada akun, tidak ada iklan, dan game tidak membuat panggilan jaringan apa pun.

---

## Daftar Isi

- [Tentang](#tentang)
- [Fitur](#fitur)
- [Persyaratan](#persyaratan)
- [Instalasi](#instalasi)
- [Penggunaan](#penggunaan)
- [Bahasa Tampilan](#bahasa-tampilan)
- [Struktur Proyek](#struktur-proyek)
- [Pengembangan](#pengembangan)
- [Pengujian](#pengujian)
- [Keamanan](#keamanan)
- [Integrasi Berkelanjutan](#integrasi-berkelanjutan)
- [FAQ](#faq)
- [Penulis](#penulis)
- [Sangkalan](#sangkalan)
- [Lisensi](#lisensi)

---

## Tentang

**Nocxur** adalah game roguelike survival lanskap untuk browser. Kamu adalah Penjaga Lentera terakhir yang bertahan satu arena selama satu malam sepuluh menit: senjata menembak sendiri, kamu yang mengemudi, menghindar, dan dash. Musuh yang mati menjatuhkan permata XP dan mana ball, naik level memberi pilihan 1 dari 3 kartu, dan malam berakhir di fajar dengan bos akhir dan final wave. Antar run, koin, poin research, dan poin class membuka pertumbuhan permanen, karakter baru, dan area baru.

> _"Bertahan semalam. Leburkan elemen. Sambut fajar."_

---

## Fitur

### Loop Inti

| Fitur | Deskripsi |
|---------|-------------|
| **Run malam sepuluh menit** | Bertahan sampai fajar, kalahkan bos akhir, dan tahan final wave untuk clear area |
| **Senjata otomatis** | Senjata menembak sendiri sehingga kamu fokus bergerak, menghindar, dan dash |
| **Kartu naik level** | Pilih 1 dari 3 kartu saat naik level, dengan reroll dan skip terbatas per run |
| **Area** | Terbuka berurutan: clear Hutan Senja untuk Reruntuhan Kristal, clear Reruntuhan Kristal untuk Danau Cermin, dan clear Danau Cermin untuk Kawah Bara, lalu mainkan lagi area yang sudah clear dalam mode infinite |
| **Peristiwa dalam run** | Merchant sekitar menit 5, treasure box dari tonggak kill, peti elit dan bos |

### Combat dan Elemen

| Fitur | Deskripsi |
|---------|-------------|
| **Enam belas senjata** | Panah Cahaya, Bola Api, Orbit Bumi, Petir Berantai, Aura Embun, Ranjau Rune, Pisau Zephyr, Panah Pasang, Orbit Badai, Rantai Batu, Aura Gale, Rantai Fajar, Ranjau Bara, Mortir Komet, Bumerang Gale, dan Kipas Embun, masing-masing 8 level |
| **Pasif dan evolusi** | Lima belas pasif memberi makan evolusi berpasangan saat senjata maksimal bertemu pasif pasangannya |
| **Fusi elemen** | Delapan fusi hibrida (Uap, Lava, Surya, Badai Bara, Es, Badai Listrik, Kristal, Tempest) yang membebaskan satu slot senjata |
| **Reaksi elemen** | Konduksi, pecah, uap, sebar api, penghakiman, dan kristalisasi, masing-masing dibatasi satu tingkat reaksi |
| **Elit dan bos** | Empat elit terjadwal dan bos akhir tiga fase dengan serangan bertelegraph |
| **Meter ultimate** | Mana ball dari elit dan tonggak kill mengisi meter untuk satu ultimate pembersih layar |
| **Modifier senjata** | Kartu penembus, tembakan ekstra, daya, area, tembakan cepat, dan pantul yang menempel pada satu senjata |
| **Kurnia Fajar dan peristiwa** | Hadiah peti langka berisi fusi gratis atau ultimate penuh, kabut di menit 3, dan hujan meteor di menit 6 |

### Progresi Meta

| Fitur | Deskripsi |
|---------|-------------|
| **Pohon research** | 40 node permanen dalam 8 cabang, dibeli dengan poin research |
| **Koin dan poin class** | Koin membuka karakter dan dasar, poin class membuka jalur karakter |
| **Tiga karakter** | Lira Penjaga Lentera, Brann Perisai Tua, dan Sefa Penyihir Badai |
| **Percobaan** | Kutukan opsional pra-run dengan musuh lebih keras dan hadiah berlipat |
| **Relik** | Relik bergrade dari peti, dengan reroll sheet dan buang |
| **Book dan Journal** | Entry penemuan untuk senjata, relik, ultimate, elit, dan lore area |

### Penyajian dan Data

| Fitur | Deskripsi |
|---------|-------------|
| **Sprite dan partikel digambar kode** | Karakter dan musuh stickman digambar kode dengan siklus jalan dan properti kelas, sprite elemen dan ikon hasil generate, ledakan spawn dan mati, jejak, percikan hit, dan angka damage |
| **Save offline** | Save lokal berversi dengan checksum, plus restore point di tengah run |
| **Musik hasil synth** | Loop pad hasil generate, tanpa file audio |
| **UI Inggris dan Indonesia** | Bisa diganti di Pengaturan, diingat antar sesi |

---

## Persyaratan

| Dependensi | Versi Minimum | Catatan |
|------------|---------------|---------|
| **Node.js** | 20 | Hanya untuk menjalankan game secara lokal, tidak ada dependensi yang dipasang |
| **Browser modern** | Chrome, Edge, Firefox, atau Safari terkini | Wajib untuk bermain, sentuh atau keyboard didukung |

> [!TIP]
> Jika kamu hanya ingin bermain, buka build live di https://nekonaru.github.io/nocxur/ di browser, atau clone repo ini lalu jalankan `npm start`. Tidak ada langkah build dan tidak ada yang perlu dipasang.

### Belum pernah memakai terminal? Mulai dari sini

<details>
<summary><b>Cara membuka terminal di Windows</b></summary>

1. Tekan tombol **Windows**, ketik `PowerShell`, lalu tekan **Enter**
2. Jendela biru terbuka. Di situlah kamu mengetik perintah
3. Setiap perintah `npm ...` atau `git ...` di panduan ini diketik di jendela itu, diikuti **Enter**

</details>

---

## Instalasi

### Main online (paling cepat)

Buka https://nekonaru.github.io/nocxur/ di browser modern. Ini build web yang sama dengan menjalankan `npm start` lokal, selalu diperbarui dari rilis terbaru.

### Opsi A: Jalankan game (paling mudah)

1. Ambil kode lewat langkah 1 Opsi B di bawah, atau download ZIP dari halaman repo
2. Buka terminal di folder proyek
3. Jalankan `npm start`
4. Buka http://localhost:8080 di browser

> [!IMPORTANT]
> Biarkan jendela terminal tetap terbuka selama kamu bermain. Tutup jendela itu atau tekan `Ctrl+C` di dalamnya untuk menghentikan server lokal. Progres disimpan di browser, jadi pakai browser dan alamat localhost yang sama agar save kamu tetap ada.

### Build Android

Ada dua unduhan Android:

- `Nocxur.apk`: port Unity
- `NocxurWeb.apk`: build web persis yang di-host di WebView

1. Download salah satu APK dari halaman [Rilis](https://github.com/nekonaru/nocxur/releases)
2. Pasang di Android 7.1 (API 25) atau lebih baru lalu buka Nocxur
3. Kedua APK adalah build uji dengan signature debug, dimaksudkan untuk sideload testing. Rilis Play Store membutuhkan upload keystore milikmu sendiri

Untuk membangun APK Unity sendiri, pasang Unity 6.3.30f1 dengan modul Android dari Unity Hub, lalu jalankan skrip setup, tes, dan build dari langkah 2 Opsi B secara berurutan: `scripts/unity-setup.ps1`, `scripts/unity-test.ps1`, `scripts/unity-build.ps1`. Hasilnya adalah `Builds/Nocxur.apk`.

Untuk membangun APK WebView, set `ANDROID_SDK_ROOT` dan `JAVA_HOME`, lalu jalankan `scripts/build-web-apk.ps1`. Hasilnya adalah `Builds/NocxurWeb.apk`.

### Opsi B: Build dari sumber (untuk pengembangan / untuk membaca atau mengubah kode)

#### 1. Ambil kode proyek

<details>
<summary><b>Saya sudah memasang Git</b></summary>

```bash
git clone https://github.com/nekonaru/nocxur.git
cd nocxur
```

</details>

<details>
<summary><b>Saya belum memasang Git</b></summary>

1. Buka halaman repo di GitHub
2. Klik tombol hijau **`Code`**, pilih **`Download ZIP`**
3. Ekstrak ZIP ke folder pilihanmu
4. Di terminal, masuk ke folder hasil ekstrak, misalnya:

```bash
cd Downloads/nocxur-main
```

</details>

#### 2. Pasang dependensi dan verifikasi

Tidak ada dependensi yang perlu dipasang. Verifikasi proyek:

```bash
npm run verify
```

> [!IMPORTANT]
> `npm run verify` harus lulus dengan semua tes hijau. Verify yang merah berarti jangan mulai run, perbaiki kegagalannya dulu.

#### 3. Jalankan game

```bash
npm start
```

Buka http://localhost:8080 di browser. Tidak ada hasil build karena game dikirim sebagai module biasa.

---

## Penggunaan

### Peluncuran pertama

1. Pilih **Mulai Malam** di menu utama (Lira dan Hutan Senja terpilih sebagai default)
2. Bergerak dengan **WASD**, tombol panah, atau joystick sentuh melayang di separuh kiri layar
3. Tekan **Spasi** atau **Shift**, atau tombol DASH, untuk dash dengan kebal singkat
4. Tekan **F** atau tombol ULTIMATE saat meter mana penuh

> [!NOTE]
> Senjata menembak otomatis. Tugasmu hanya posisi, waktu dash, dan pilihan kartu yang bagus saat naik level.

### Pemakaian sehari-hari

- Belanjakan koin dan poin research antar run di layar Research, buka karakter, dan jalur class
- Buka **Area** untuk main lagi area yang sudah clear dalam mode infinite atau menghadapi area terkunci berikutnya dalam rantai unlock
- Buka **Percobaan** sebelum run untuk menukar kutukan dengan hadiah berlipat
- Buka **Book** dan **Journal** untuk melihat yang sudah kamu temukan dan yang masih tersembunyi
- Tekan **Esc** atau tombol jeda untuk pause, lanjut, atau keluar dari run lewat menu jeda

---

## Bahasa Tampilan

UI game tersedia dalam **Bahasa Indonesia** dan **English** (sumber).

1. Buka **Pengaturan** di menu utama
2. Di bawah **Bahasa**, pilih **English** atau **Bahasa Indonesia**
3. Label menu langsung berubah dan pilihan diingat antar sesi

---

## Struktur Proyek

```
nocxur/
├── index.html                    # kerangka halaman dan wadah layar
├── style.css                     # HUD lanskap, menu, kartu, dan panel
├── assets/
│   ├── cc0/                      # seni sprite CC0, sheet, dan teks lisensi
│   ├── icon.png                  # ikon aplikasi (lentera piksel dan bulan)
│   ├── nocxur-mark.png           # logo yang dipakai di header README ini
│   └── ASSET_LICENSES.md          # kredit aset pihak ketiga
├── android-web/                  # shell WebView yang menjalankan build web persis
│   └── src/com/nekonaru/nocxurweb/MainActivity.java  # menyajikan aset lewat origin https lokal
├── src/
│   ├── data.js                   # semua data keseimbangan: senjata, musuh, area, research
│   ├── sim.js                    # inti simulasi: combat, spawn, reaksi, hasil
│   ├── save.js                   # save lokal dengan versi dan checksum
│   └── client/
│       ├── main.js               # layar, HUD, kartu, loop, dan wiring save
│       ├── render.js             # renderer canvas dan sprite piksel hasil generate
│       ├── input.js              # input keyboard dan joystick sentuh
│       ├── audio.js              # efek suara WebAudio mungil dengan batas bersamaan
│       └── strings.js            # string UI Inggris (sumber) dan Indonesia
├── docs/
│   └── specs/
│       └── mvp.md                # spesifikasi MVP yang bisa dimainkan dengan kriteria teruji mesin
├── scripts/
│   ├── serve.mjs                 # server lokal tanpa dependensi (npm start)
│   ├── verify.mjs                # gerbang tes plus aturan tanda baca
│   ├── unity-setup.ps1            # setup proyek Unity dalam batchmode
│   ├── unity-test.ps1            # tes EditMode Unity dalam batchmode
│   ├── unity-build.ps1           # build APK Android Unity dalam batchmode
│   └── build-web-apk.ps1          # build APK WebView (aapt2, javac, d8, apksigner)
├── tests/
│   ├── sim.test.js               # tes aturan simulasi dan keseimbangan
│   ├── save.test.js              # tes round trip save dan tamper
│   ├── version-tag.test.js       # tag versi menu web sama dengan versi paket
│   ├── balance-parity.test.js    # data balance web sama dengan database Unity
│   ├── render-smoke.test.js      # renderer menggambar semua area dan boss tanpa error
│   ├── soak.test.js              # run panjang di banyak konfigurasi tetap sehat
│   └── assets.test.js            # aset seni yang dirujuk benar-benar ada
├── unity/                        # proyek Unity 6.3 (port Android native, ARM64 IL2CPP)
│   └── Assets/_Game/             # skrip C#, scene, dan aset database hasil generate
├── .github/
│   └── workflows/
│       ├── ci.yml                # cek sintaks, tes, dan gerbang tanda baca di setiap push
│       └── pages.yml             # deploy build web ke GitHub Pages
├── package.json
├── LICENSE
├── README.md                     # dokumentasi utama (English)
└── README.id.md                  # dokumentasi (Bahasa Indonesia)
```

---

## Pengembangan

### Menambah atau menyetel konten keseimbangan

1. Edit hanya `src/data.js` (stat musuh, angka senjata, band area, node research)
2. Jalankan `npm run verify` dan perbaiki tes keseimbangan yang gagal, jangan longgarkan tesnya
3. Mainkan satu malam penuh dari `npm start` dan cek rasa durasi dan kesulitannya

### Menambah string yang terlihat pemain

1. Tambahkan kunci ke kedua kamus di `src/client/strings.js` (Inggris dulu, lalu Indonesia)
2. Pakai lewat helper `t()` di `src/client/main.js`
3. Jalankan `npm run verify` agar aturan tanda baca mencakup teks baru

> [!WARNING]
> Angka keseimbangan milik `src/data.js`. Jangan hardcode damage, HP, atau biaya di dalam `src/sim.js`, atau tes dan penyetelan akan terpisah arah.

---

## Pengujian

Verifikasi sebelum setiap push, keduanya harus bersih:

```bash
npm run verify
```

| Cek | Persyaratan |
|-----|-------------|
| `node --test` | Harus lulus seluruh suite (aturan simulasi, clamp keseimbangan, integritas save) |
| Gerbang tanda baca | Nol karakter em dash (U+2014) dan nol en dash (U+2013) di file teks yang terlacak |

CI juga memeriksa sintaks setiap file JavaScript dengan `node --check` sebelum menjalankan gerbang verify yang sama.

---

## Keamanan

Nocxur tidak punya akun, tidak punya backend, dan tidak membuat panggilan jaringan dari kode game. Daftar dependensinya kosong, jadi tidak ada yang perlu diaudit selain standard library. Save hanya hidup di local storage browser kamu dengan checksum yang mendeteksi save rusak, dan CI menjalankan suite tes serta gerbang tanda baca di setiap push.

> [!NOTE]
> Menemukan masalah keamanan? Laporkan secara privat lewat GitHub Security Advisories seperti dijelaskan di [`SECURITY.md`](SECURITY.md). Jangan membuka issue publik dengan detail eksploitasi.

---

## Integrasi Berkelanjutan

| Workflow | Tujuan |
|----------|--------|
| `ci.yml` | Cek sintaks, unit tes, dan gerbang tanda baca di setiap push, pull request, dan tag versi |
| `pages.yml` | Deploy build web ke GitHub Pages di setiap push ke main |

Workflow berjalan di Node 24 dan menggagalkan push bila cek mana pun berubah merah.

---

## FAQ

<details>
<summary><b>Tidak ada suara pada klik pertama?</b></summary>

Browser memblokir audio sampai interaksi pertama. Mengklik Mulai Malam membuka suara untuk sesi itu. Cek Pengaturan bila kamu mematikan efek.

</details>

<details>
<summary><b>Progres saya hilang?</b></summary>

Progres disimpan per browser dan per alamat situs (misalnya http://localhost:8080 atau https://nekonaru.github.io/nocxur/). Berganti browser, menghapus data situs, atau membuka alamat lain berarti save baru. Pakai browser dan alamat yang sama agar progresmu tetap ada.

</details>

<details>
<summary><b>Bisa dimainkan satu jempol?</b></summary>

Bisa. Matikan Dash di Pengaturan. Senjata menembak otomatis, jadi gerak dan pilihan kartu adalah seluruh permainannya.

</details>

<details>
<summary><b>Bagaimana cara memenangkan satu malam?</b></summary>

Bertahan sampai menit 10, kalahkan bos akhir (Penjaga Kegelapan), lalu clear final wave. Clear satu area membuka mode infinite areanya dan area berikutnya dalam rantai (Hutan Senja ke Reruntuhan Kristal ke Danau Cermin ke Kawah Bara).

</details>

---

## Penulis

<div align="center">

| [![Nicolas Dwi Dharma](https://github.com/nekonaru.png?size=100)](https://github.com/nekonaru) |
|:---:|
| **Nicolas Dwi Dharma** |
| [github.com/nekonaru](https://github.com/nekonaru) |

</div>

---

## Sangkalan

Nocxur adalah proyek independen yang orisinal. Seluruh kode, teks, nama, dan angka di repo ini dibuat untuk Nocxur. Seni sprite CC0 pihak ketiga yang dibundel dikreditkan di [`assets/ASSET_LICENSES.md`](assets/ASSET_LICENSES.md).

---

## Lisensi

Didistribusikan di bawah **Lisensi MIT**. Lihat [`LICENSE`](LICENSE) untuk informasi lebih lanjut.
