# Nocxur: Rancangan Game Roguelike Top-Down 2D untuk Android (Unity)

Penulis: Nicolas Dwi Dharma (Niko) · Versi 2.3 · 12 Desember 2026 · Judul game: **Nocxur**

Versi 2.3 ini adalah peleburan rancangan v2.2 dengan DNA sistem **Magic Survival**: sistem area, mana ball dan meter ultimate, merchant dalam run, sheet pilihan artifact (di Nocxur menjadi Relik), research point, class point, percobaan pra-run, Book dan Journal, serta restore point run. Identitas Nocxur dipertahankan penuh: **lanskap dua jempol, dash aktif, gaya piksel, tema fantasi umum satu malam menuju fajar, tiga karakter bernama, sistem reaksi elemen yang formal, dan arsitektur bersih yang teruji**. Pola mega-class dan ikatan ratusan field manual ala Magic Survival tidak ditiru. Keputusan yang sudah ditetapkan: **lanskap, gaya piksel, tema fantasi umum, perangkat uji utama Infinix Hot 40 Pro**. Fokusnya tetap satu: **game yang jalan native dan stabil di HP Android kelas menengah, dengan 300 musuh di layar.**

Perubahan v2.3 dari v2.2:

- Sistem Area berbasis `AreaData`: distribusi musuh dan jadwal wave per area, final wave, status clear, best record per area, dan mode infinite setelah clear (bagian 3.4).
- Mana ball sebagai drop kedua yang mengisi Meter Ultimate, ditambah pemicu Divine sebagai subtipe relik (bagian 4.9.1 dan 18.18 sampai 18.20).
- Merchant dalam run di sekitar menit 5 dan treasure box dari tonggak jumlah kill (bagian 3.3 dan 4.10).
- Relik memakai pengalaman sheet pilihan ala artifact: grade, reroll dan ganti memakai koin, synergy set bertahap (bagian 18.19).
- Meta-progression memakai dua mata uang: Koin dan Poin Research, ditambah Poin Class untuk membuka jalur pasif karakter (bagian 4.11).
- Percobaan pra-run: satu kutukan pilihan dengan hadiah pengali, hasil peleburan Experiment/Test Subject dengan sistem Kutukan (bagian 18.21).
- Book dan Journal dengan entry progres yang terbuka saat ditemui pemain (bagian 18.22).
- Restore point run pada save lokal, cloud save ditunda ke fase pascarilis (bagian 10).
- Lanskap dikunci final sebagai pembeda utama dari Magic Survival yang portrait (bagian 17).

## 1. Ringkasan Konsep

Pemain adalah penjaga terakhir yang bertahan satu malam penuh di arena yang terus digerogoti kegelapan. Senjata menembak otomatis ke musuh terdekat, pemain fokus bergerak dan menghindar. Musuh datang bergelombang, makin banyak dan makin kuat. Musuh mati menjatuhkan XP dan sesekali mana ball. Tiap naik level, pemain memilih 1 dari 3 upgrade. Mana ball mengisi Meter Ultimate yang bisa dilepas satu kali bila penuh. Satu sesi sekitar 10 menit di satu area: menang bila bertahan sampai fajar, mengalahkan bos akhir, dan menahan final wave; area yang sudah clear bisa dimainkan lagi dalam mode infinite. Kalah bila HP habis.

**Pilar desain:**

1. **Sekali jempol, dua jempol opsional:** bisa dimainkan dengan joystick kiri saja; tombol dash kanan hanya tambahan.
2. **Sesi singkat, keputusan berarti:** 10 menit per run, setiap pilihan upgrade mengubah gaya main.
3. **Performa dulu:** 60 FPS stabil di Helio G99 dengan 300 musuh adalah syarat, bukan bonus.
4. **Data-driven:** musuh, senjata, upgrade, gelombang, karakter adalah data (ScriptableObject), bukan kode.
5. **Terbaca jelas:** gaya piksel dengan siluet kuat, peluru musuh dan area bahaya selalu mudah dilihat di layar kecil.
6. **Kedalaman ala Magic Survival, identitas Nocxur:** pola sistem Magic Survival (area, mana ball, artifact, research, class, Book) diambil sebagai referensi desain, sedangkan lanskap, dash, pixel art, tema malam menuju fajar, dan arsitektur teruji tetap ciri khas Nocxur.

### 1.1 Identitas Nocxur

- **Nama:** Nocxur. Nuansa gelap, singkat, mudah diingat, ejaan tidak umum sehingga lebih mudah dicari di toko aplikasi.
- **Tagline usulan:** "Bertahan sampai fajar." Alternatif: "Malam ini tidak ada yang selamat sendirian."
- **Warna merek:** ungu malam (#1B1034), biru tengah malam (#0F1B3D), aksen emas fajar (#F6C453) dan cyan sihir (#5EE6E6).
- **Ikon aplikasi:** siluet karakter memegang lentera di depan bulan sabit, piksel 64x64 yang diperbesar.

### 1.2 Lore singkat (dasar tema fantasi)

Dunia Nocxur dulu diterangi Kristal Fajar. Kristal pecah, kegelapan bernama **Nocxur** merembes dan mengubah makhluk menjadi monster. Para Penjaga Lentera, kelompok kecil dengan sihir cahaya, masuk ke Arena Senja untuk menyalakan kembali fajar. Tiap run adalah satu malam: pemain harus bertahan sampai pecahan kristal menyala di menit ke-10 dan mengalahkan penjaga kegelapan. Lore cukup disampaikan lewat teks pendek di layar pilih karakter dan layar hasil, tanpa cutscene.

## 2. Target Platform Android

| Aspek | Keputusan |
| --- | --- |
| Engine | Unity 6 (LTS), template 2D (URP) |
| Bahasa | C# |
| Orientasi | **Lanskap (sensor landscape)**, kedua arah putar diizinkan |
| Scripting backend | IL2CPP, ARM64 |
| Format rilis | AAB untuk Google Play, APK untuk uji langsung |
| Android minimum | Sekitar Android 7.0 (API 24); cek batas minimum versi Unity yang dipakai |
| Target API | Ikuti persyaratan Google Play terbaru saat rilis (cek di Play Console) |
| Perangkat uji utama | Infinix Hot 40 Pro (chip kelas menengah, layar 120 Hz; verifikasi spesifikasi persis di pengaturan HP) |
| Target performa | 60 FPS stabil, opsi 30 FPS untuk mode hemat daya |
| Ukuran build | Di bawah 100 MB |
| Input | Layar sentuh, gamepad opsional di tahap akhir |
| Koneksi | Offline penuh di MVP |

**Kunci frame rate:** layar 120 Hz tidak boleh membuat game berjalan 120 FPS. Setel `Application.targetFrameRate = 60` dan `QualitySettings.vSyncCount = 0` saat boot. Ini menghemat baterai dan menekan panas.

**Setup Unity untuk Android:** pasang *Android Build Support* beserta OpenJDK dan Android SDK & NDK lewat Unity Hub. Aktifkan *Developer Options* dan *USB debugging* di HP. Pastikan ruang SSD laptop cukup (proyek di SSD, bukan HDD).

## 3. Alur Permainan

### 3.1 Satu sesi

1. Menu utama: pilih area, pilih karakter, pilih Percobaan opsional (maksimal satu kutukan, lihat 18.21), mulai.
2. Masuk arena malam milik area itu. Gelombang pertama muncul dari luar layar sesuai `AreaData`.
3. Pemain bergerak, senjata menembak otomatis, musuh mati dan menjatuhkan XP. Elit dan tonggak kill menjatuhkan mana ball yang mengisi Meter Ultimate.
4. XP penuh, naik level, permainan jeda, pilih 1 dari 3 upgrade. Pada tonggak kill tertentu, treasure box muncul.
5. Di sekitar menit 5, Merchant muncul membawa barang yang dibeli dengan koin hasil run.
6. Elit muncul di menit 2, 4, 6, 8. Bos akhir di menit 10, disusul final wave sebagai syarat clear area.
7. Menang atau kalah, layar hasil: waktu bertahan, kill, koin, Poin Research, Poin Class, serpihan kristal. Bila clear, status area berubah dan mode infinite terbuka.
8. Koin, Poin Research, dan Poin Class dipakai di menu utama untuk upgrade permanen, pohon Research, dan jalur pasif karakter.

### 3.2 Alur aplikasi

Splash, Menu Utama, (Pilih Area / Pilih Karakter / Percobaan / Research / Book / Pengaturan), Arena, Layar Hasil, Menu Utama.

### 3.3 Peristiwa dalam run (variasi agar tiap run terasa beda)

- **Kabut gelap (menit 3):** jarak pandang menyempit sementara, musuh penembak lebih berbahaya. Lentera pemain membuat lingkaran terang.
- **Hujan meteor (menit 6):** area bahaya berkedip merah sebelum jatuh.
- **Berkah Fajar (menit 7):** pilihan 1 dari 3 berkah sementara (kecepatan, damage, regenerasi) selama 60 detik.
- **Merchant (sekitar menit 5):** pedagang keliling membuka lapak singkat. Pemain bisa membeli pemulihan, magnet XP, bom cahaya, dan kadang relik dengan koin hasil run. Satu slot pembelian gratis terbatas tersedia per kemunculan.
- **Treasure box tonggak kill:** setiap tonggak jumlah kill tertentu (dari tabel area) muncul peti harta di arena. Menyentuhnya memberi koin, mana ball, atau membuka sheet hadiah kecil.

### 3.4 Sistem Area

Diadaptasi dari sistem area Magic Survival, disederhanakan agar tetap bisa dikerjakan satu orang:

- Tiap area adalah satu `AreaData` (ScriptableObject): daftar musuh dan bobot distribusinya, jadwal wave per menit, rasio HP musuh, tonggak treasure box, waktu final wave, dan hadiah clear. Menambah area berarti menambah data, bukan scene baru. MVP memakai satu area, Hutan Senja, sebagai `AreaData` pertama.
- Setiap area dimainkan sebagai satu malam sekitar 10 menit. Syarat clear: bertahan sampai fajar, mengalahkan bos akhir, dan menahan final wave sampai habis.
- Setelah clear, area yang sama bisa dimainkan dalam mode infinite: malam tidak berakhir, musuh terus menguat, skor waktu bertahan dicatat sebagai best record area.
- Progres per area disimpan: status clear, best record waktu, dan entry Journal terkait. Leaderboard daring per area ditunda ke fase pascarilis dan hanya dibuat bila rilis publik diputuskan.

## 4. Sistem Permainan

### 4.1 Pemain

| Statistik | Fungsi | Nilai awal |
| --- | --- | --- |
| HP maksimum | Ketahanan | 100 |
| Kecepatan gerak | Mobilitas | 3,5 unit/detik |
| Magnet | Jarak tarik XP dan drop | 1,5 unit |
| Armor | Pengurang damage masuk (datar) | 0 |
| Regenerasi | HP per detik | 0 |
| Pengali damage | Semua senjata | 1,0 |
| Pengali cooldown | Percepat tembakan | 1,0 |
| Area | Ukuran serangan | 1,0 |
| Luck | Kualitas upgrade dan drop | 1,0 |
| Dash | Isi ulang dash (detik) | 6 |

Rumus damage masuk: `damageAkhir = max(1, damageMusuh - armor)`. Tiap karakter punya statistik awal, satu senjata awal, dan satu pasif unik.

### 4.2 Karakter awal (3 untuk versi 1.0)

| Karakter | Senjata awal | Pasif unik | Gaya main |
| --- | --- | --- | --- |
| **Lira, Penjaga Lentera** | Proyektil Cahaya | +10% area tiap 5 level | Seimbang, cocok pemula |
| **Brann, Perisai Tua** | Bola Orbit | Armor +1 awal, kebal 0,5 detik setelah terkena | Bertahan dekat, HP tinggi |
| **Sefa, Penyihir Petir** | Petir Berantai | Cooldown dash lebih singkat, kecepatan tinggi, HP rendah | Gesit, risiko tinggi |

Karakter 2 dan 3 dibuka dengan Koin ditambah Poin Class dan syarat clear sederhana (lihat 4.11). Di MVP cukup Lira.

### 4.3 Senjata

> Bagian 4.3 sampai 4.5 digantikan oleh sistem elemen di **bagian 18**. Tabel di bawah disimpan sebagai acuan awal saja.

Semua senjata berbasis data dan naik sampai level 8. Maksimal 6 senjata dan 6 pasif per run.

| Senjata | Perilaku | Skalasi per level (garis besar) |
| --- | --- | --- |
| Proyektil Cahaya | Menembak ke musuh terdekat | +damage, +jumlah proyektil di level 3, 5, 7 |
| Bola Orbit | Bola berputar mengelilingi pemain | +jumlah bola, +kecepatan putar, +durasi |
| Aura Fajar | Area damage terus-menerus | +radius, +frekuensi tick |
| Petir Berantai | Menyambar dan melompat antar musuh | +jumlah lompatan, +damage |
| Ranjau Rune | Dijatuhkan di jejak pemain, meledak saat disentuh | +radius ledakan, +jumlah |
| Bumerang Bulan | Dilempar dan kembali, menembus musuh | +ukuran, +tembus |

Tiap senjata menyimpan tabel level di `WeaponData`, sehingga penyetelan angka tidak menyentuh kode.

### 4.4 Item pasif

| Pasif | Efek per level (maks level 5) |
| --- | --- |
| Jantung Besi | +HP maksimum |
| Sepatu Angin | +kecepatan gerak |
| Batu Magnet | +jarak magnet |
| Gauntlet Api | +pengali damage |
| Jam Pasir | +kecepatan tembak (kurangi cooldown) |
| Zirah Bulan | +armor |
| Daun Pemulih | +regenerasi |
| Cermin Rune | +area serangan |
| Kristal Lama | +durasi efek |
| Gema Ganda | +jumlah proyektil |

### 4.5 Evolusi senjata

Senjata level 8 ditambah pasif pasangan dari peti elit atau bos berubah menjadi versi evolusi.

| Senjata | Pasif pasangan | Evolusi |
| --- | --- | --- |
| Proyektil Cahaya | Gema Ganda | **Hujan Cahaya**: tembakan menyebar ke banyak arah |
| Bola Orbit | Cermin Rune | **Cincin Gerhana**: bola besar, menahan peluru musuh |
| Aura Fajar | Daun Pemulih | **Matahari Kecil**: damage aura juga memulihkan HP |
| Petir Berantai | Jam Pasir | **Badai Tak Berhenti**: sambaran terus-menerus |
| Ranjau Rune | Kristal Lama | **Ladang Rune**: ranjau bertahan lama dan meledak berantai |
| Bumerang Bulan | Gauntlet Api | **Sabit Purnama**: menembus semua musuh |

### 4.6 Musuh

Angka di bawah adalah titik awal untuk disetel, bukan final.

| Jenis | Perilaku | HP dasar | Kecepatan | Damage kontak | XP |
| --- | --- | --- | --- | --- | --- |
| Bayangan (Pengejar) | Lari lurus ke pemain | 10 | 1,6 | 5 | 1 |
| Kelelawar (Cepat) | Kecil dan cepat, zig-zag | 6 | 3,0 | 4 | 1 |
| Golem (Tank) | Lambat, HP tinggi | 60 | 0,9 | 12 | 4 |
| Pemanah Kelam (Penembak) | Menjaga jarak, menembak lambat | 14 | 1,2 | 6 (peluru) | 3 |
| Penerjang (Penyerbu) | Jeda singkat lalu melaju lurus | 18 | 5,0 (saat menerjang) | 15 | 3 |
| Elit | Versi besar dengan sifat khusus | 400 | 1,4 | 20 | peti |
| Bos | Pola serangan unik | 4000 | 1,0 | 25 | peti besar |

**Skalasi waktu:** `hp = hpDasar * (1 + 0,12 * menit)` dan `damage = damageDasar * (1 + 0,08 * menit)`. Kurva disimpan di aset `ScalingCurve` (AnimationCurve) agar bisa disetel visual.

### 4.7 Elit dan bos

- **Elit (menit 2, 4, 6, 8):** *Kesatria Abu* (menerjang berulang), *Penyihir Kabut* (memanggil bayangan kecil), *Golem Retak* (gelombang kejut), *Ratu Kelelawar* (pusaran peluru).
- **Bos akhir, Penjaga Kegelapan (menit 10):** tiga fase.
  1. Fase 1 (100% sampai 60% HP): peluru berpola cincin dan panggil Bayangan.
  2. Fase 2 (60% sampai 30%): menerjang dengan peringatan garis merah, hujan meteor.
  3. Fase 3 (di bawah 30%): arena menyempit, kecepatan serangan naik. Mengalahkannya memicu fajar dan kemenangan.

Semua serangan bos diberi *telegraph* (peringatan visual 0,6 sampai 1 detik) agar adil di layar kecil.

### 4.8 Gelombang dan spawner

| Menit | Jenis musuh | Spawn per detik | Catatan |
| --- | --- | --- | --- |
| 0 sampai 1 | Bayangan | 1 sampai 3 | Pengenalan |
| 1 sampai 3 | Bayangan, Kelelawar | 3 sampai 6 | Elit pertama di menit 2 |
| 3 sampai 5 | + Golem, Pemanah | 5 sampai 10 | Kabut gelap |
| 5 sampai 8 | Semua jenis | 8 sampai 15 | Hujan meteor, kerumunan |
| 8 sampai 10 | Semua + elit berulang | 12 sampai 20 | Bos di menit 10 |

Musuh muncul di cincin di luar layar, mengelilingi pemain. Batas musuh aktif **300**. Bila batas tercapai, musuh yang paling jauh dari pemain dipindahkan (*recycled*) ke cincin spawn, bukan dibuat baru.

### 4.9 XP dan level

- Kebutuhan XP: `xpLevel(n) = 5 + 4 * n + 0,35 * n^2` (setel di data).
- Permata XP 3 ukuran (1, 5, 25). Permata yang berdekatan digabung otomatis untuk menghemat objek.
- Tiap level muncul 3 pilihan acak, dipengaruhi *Luck*. Ada *reroll* (default 1 per run) dan *skip* (default 1), bisa ditambah lewat meta-progression.
- Bila slot senjata penuh, pilihan hanya berisi upgrade senjata yang dimiliki dan pasif.

### 4.9.1 Mana Ball dan Meter Ultimate

Diadaptasi dari ekonomi mana ball Magic Survival:

- Mana ball adalah orb biru cyan yang dijatuhkan elit, bos, dan pada tonggak kill tertentu. Berbeda dengan permata XP, mana ball tidak pernah digabung otomatis dan hilang bila run berakhir tanpa terpakai.
- Tiap mana ball mengisi Meter Ultimate. Bila meter penuh, pemain bisa melepas satu Ultimate: ledakan layar-penuh yang skalanya mengikuti skill ultimate yang dipilih dari daftar ultimate karakter (syarat tiga kondisi per ultimate ditampilkan di Book, lihat 18.18).
- Meter Ultimate juga menjadi syarat sebagian pemicu Divine pada relik bertipe rune (lihat 18.20), sehingga mengejar mana ball adalah keputusan posisi yang nyata, bukan sekadar koleksi.

### 4.10 Drop

Permata XP, mana ball (lihat 4.9.1), koin, daging (pulihkan HP), magnet (sedot semua XP), bom cahaya (bersihkan layar), peti dari elit dan bos (membuka sheet hadiah, bisa memicu evolusi, fusi, atau relik), dan treasure box dari tonggak kill (koin, mana ball, atau hadiah kecil).

### 4.11 Meta-progression: Koin, Poin Research, dan Poin Class

Peleburan tiga sumber progres Magic Survival (Gold, Research Point, Class Point) menjadi tiga dompet yang tetap ramping untuk proyek solo. Gem premium dan mata uang artifact khusus tidak diambil di tahap ini.

- **Koin:** mata uang utama dari hasil run. Dipakai membeli upgrade permanen sederhana, membuka karakter, reroll relik dan kartu, serta belanja di Merchant dalam run.
- **Poin Research:** diperoleh dari hasil run dan tonggak level karakter di dalam run (kurva per level disimpan di data seperti `Dictionary_AllStat` pada Magic Survival). Dipakai membeli node pada pohon Research 40 node (lihat 18.9).
- **Poin Class:** diperoleh dari clear area dan dari hadiah run. Dipakai membuka jalur pasif unik tiap karakter (misalnya Lira membuka jalur Area, Brann membuka jalur Armor, Sefa membuka jalur Dash).

Upgrade permanen dasar (versi Koin):

| Upgrade permanen | Efek per tingkat | Maks tingkat |
| --- | --- | --- |
| Vitalitas | +5 HP awal | 10 |
| Kekuatan | +3% damage | 10 |
| Penarik | +8% magnet | 5 |
| Keberuntungan | +5% luck | 5 |
| Reroll Tambahan | +1 reroll per run | 3 |
| Pemulih | +0,1 regenerasi | 5 |

Formula biaya: `biaya = dasar * 1,5 ^ tingkat` untuk Koin, dan biaya node pohon Research menaik per cabang. Karakter baru dibuka dengan Koin ditambah Poin Class dan syarat sederhana (misalnya bertahan 5 menit atau clear area pertama).

## 5. Kontrol dan UI Lanskap

### 5.1 Tata letak kontrol

- **Kiri bawah:** joystick virtual melayang, muncul di titik sentuh pertama pada separuh kiri layar. Zona mati kecil (10%) dan kurva respons dapat diatur.
- **Kanan bawah:** tombol **Dash** (opsional). Dash memberi kebalikan singkat (invulnerable 0,2 detik) dengan cooldown. Bila dimatikan di pengaturan, game tetap penuh bisa dimainkan satu jempol.
- **Kanan atas:** tombol jeda kecil.
- Tidak ada tombol serangan, senjata otomatis.
- Sentuhan multi-jari ditangani lewat `Touch` per id, sehingga joystick dan dash tidak saling mengganggu.

### 5.2 Prinsip UI

- Target tekan minimal 48 dp, tombol dash sekitar 64 dp.
- Hormati *safe area* (`Screen.safeArea`). Di lanskap, notch atau lubang kamera berada di sisi kiri atau kanan, jadi HUD dan joystick diberi margin dari tepi aman.
- Skala UI memakai `CanvasScaler` dengan resolusi acuan 1920x1080, *match* 0,5.
- Teks besar, kontras tinggi, dan ada opsi ukuran teks.

### 5.3 HUD lanskap

- **Atas penuh:** bilah XP tipis di tepi atas, level di kiri bilah.
- **Kiri atas:** bilah HP dan ikon senjata/pasif kecil di bawahnya.
- **Tengah atas:** timer (hitung mundur menuju fajar).
- **Kanan atas:** jumlah kill, koin, lalu tombol jeda.
- Area tengah dan bawah sebisa mungkin dibiarkan kosong agar pemain melihat musuh.

### 5.4 Daftar layar

| Layar | Isi |
| --- | --- |
| Splash | Logo Nocxur, muat aset awal |
| Menu utama | Mulai, area, karakter, Research, Percobaan, Book, pengaturan |
| Pilih area | Daftar area, status clear, best record, mode infinite bila sudah clear |
| Pilih karakter | Daftar kartu, statistik, senjata awal, jalur class, lore singkat |
| Percobaan | Pilihan maksimal satu kutukan pra-run dengan hadiah pengali (lihat 18.21) |
| Research | Pohon 40 node yang dibeli dengan Poin Research |
| Book | Halaman Skill, Fusi, Ultimate, Relik, Musuh; entry yang belum terbuka tampak sebagai siluet |
| Journal | Catatan lore per area dan progres penemuan |
| HUD arena | HP, XP, level, meter ultimate, timer, kill, jeda, joystick, dash |
| Pilih upgrade | 3 kartu lebar berdampingan (memanfaatkan lebar lanskap), reroll, skip |
| Sheet relik | Pilih 1 dari 3 relik dari peti, tombol ganti dan buang dengan biaya koin (lihat 18.19) |
| Merchant | Lapak pedagang menit 5, daftar barang dan harga koin |
| Jeda | Lanjut, ulang, keluar, ringkasan build, pengaturan |
| Hasil | Menang atau kalah, statistik, koin, Poin Research, Poin Class, serpihan |
| Pengaturan | Suara, getaran, FPS, joystick (posisi, ukuran, tetap), dash, ukuran teks, mode hemat daya |

## 6. Gaya Piksel dan Seni

### 6.1 Spesifikasi teknis seni

- **Resolusi virtual:** tinggi tetap **270 piksel**, lebar menyesuaikan rasio layar (16:9 sampai sekitar 20:9, yaitu 480 sampai 600 piksel). Kamera memakai *Pixel Perfect Camera* (URP 2D) dengan *Assets PPU* 16 dan *Upscale Render Texture* agar piksel tajam dan tidak bergetar.
- **Ukuran sprite:** pemain 16x16 atau 24x24, musuh umum 16x16, elit 32x32, bos 64x64 sampai 96x96.
- **Filter dan kompresi:** *Filter Mode: Point (no filter)*, *Compression: None* atau ASTC untuk atlas besar, *Mesh Type: Tight* hanya bila perlu.
- **Palet terbatas:** 32 warna utama agar konsisten, dengan aksen emas dan cyan untuk hal penting (XP, upgrade, bahaya).
- **Atlas:** semua sprite arena dalam satu atau dua *Sprite Atlas* supaya SRP Batcher dan batching bekerja maksimal.

### 6.2 Keterbacaan

- Peluru musuh selalu berwarna kontras (merah-oranye) dan lebih terang dari latar.
- Area bahaya memakai peringatan berkedip sebelum aktif.
- Teks damage dibatasi dan digabung bila terlalu banyak agar tidak menutupi layar.
- Opsi mode buta warna (pola bentuk berbeda untuk bahaya).

### 6.3 Arena dan latar

- **Arena 1: Hutan Senja** (MVP), tilemap ubin 16x16 yang diulang tanpa batas dengan pembaruan sel di sekitar kamera. Hutan Senja adalah `AreaData` pertama (lihat 3.4), jadi arena berikut cukup menambah data area baru.
- **Arena 2: Reruntuhan Kristal** (setelah rilis).
- Latar bergerak sederhana (parallax kabut) hanya bila anggaran performa mencukupi.

### 6.4 Sumber aset

Prototipe memakai aset gratis berlisensi jelas (Kenney, itch.io, OpenGameArt). Catat sumber dan lisensi setiap aset dalam file `ASSETS.md`. Ganti bertahap dengan seni sendiri atau pesanan setelah loop inti terbukti seru.

## 7. Audio

- Satu musik latar per arena dengan intensitas bertambah (lapisan tambahan di menit 5 dan 8).
- Efek singkat: tembak, kena, mati, level up, drop, peringatan bos.
- Batasi suara bersamaan (misalnya maksimal 16) dan pakai *pooling* `AudioSource` dengan prioritas.
- `AudioMixer` dengan grup Musik dan SFX, volume terpisah di pengaturan.

## 8. Arsitektur Teknis Unity

### 8.1 Paket dan komponen

| Kebutuhan | Pilihan |
| --- | --- |
| Input | Unity Input System (sentuh, gamepad opsional) |
| Kamera | Ortografik, Pixel Perfect Camera, ikuti pemain dengan *smoothing* ringan |
| Fisika | Physics2D dengan layer matrix ketat di tahap awal, lalu **grid spasial** sendiri untuk musuh, proyektil, dan XP |
| Data | ScriptableObject untuk senjata, musuh, upgrade, gelombang, karakter, kurva skalasi |
| Penyimpanan | JSON di `Application.persistentDataPath` |
| UI | uGUI (referensi lebih banyak) |
| Audio | AudioMixer + pooling |
| Rendering | URP 2D, Sprite Atlas, SRP Batcher |
| Debug | Unity Profiler, Frame Debugger, Logcat, overlay FPS di build debug |

### 8.2 Pola desain utama

1. **Object Pooling** untuk musuh, proyektil, permata XP, teks damage, efek. Tidak ada `Instantiate` atau `Destroy` di tengah permainan.
2. **ScriptableObject sebagai data:** `WeaponData`, `EnemyData`, `WaveData`, `UpgradeData`, `CharacterData`, `ScalingCurve`.
3. **Event dan interface kecil:** `IDamageable`, `IPoolable`, event `OnEnemyKilled`, `OnLevelUp`, `OnPlayerDamaged`.
4. **Satu manajer per tanggung jawab:** `GameManager`, `SpawnManager`, `XPManager`, `UpgradeManager`, `SaveManager`, `AudioManager`, `UIManager`.
5. **Pemisahan logika dan tampilan:** statistik dan serangan tidak bergantung pada komponen UI.
6. **Satu pengendali pembaruan musuh:** satu skrip `EnemyManager` memperbarui semua musuh dalam satu loop (array struct), bukan 300 `Update()` terpisah. Ini pengurangan overhead terbesar yang murah dibuat.

### 8.3 Struktur folder

- `Assets/_Game/Scripts/` (Core, Player, Enemies, Weapons, Upgrades, UI, Systems, Data)
- `Assets/_Game/ScriptableObjects/` (Weapons, Enemies, Waves, Upgrades, Characters, Curves)
- `Assets/_Game/Prefabs/`
- `Assets/_Game/Art/` (Sprites, Atlases, Animations, UI, VFX)
- `Assets/_Game/Audio/` (Music, SFX)
- `Assets/_Game/Scenes/` (Boot, MainMenu, Arena)
- `Assets/_Game/Settings/` (URP, Input)

### 8.4 Kerangka kode inti (gambaran, bukan kode final)

```csharp
[CreateAssetMenu(menuName = "Nocxur/Enemy")]
public class EnemyData : ScriptableObject {
    public string id;
    public float baseHp, moveSpeed, contactDamage;
    public int xpValue;
    public Sprite sprite;
    public EnemyBehavior behavior; // Chase, Ranged, Charger, Erratic
}

// Grid spasial sederhana untuk cari musuh terdekat tanpa Physics2D
public class SpatialGrid {
    readonly int cell; readonly Dictionary<int, List<int>> buckets = new();
    public SpatialGrid(int cellSize) { cell = cellSize; }
    int Key(Vector2 p) => (Mathf.FloorToInt(p.x / cell) * 73856093)
                        ^ (Mathf.FloorToInt(p.y / cell) * 19349663);
    public void Clear() { foreach (var l in buckets.Values) l.Clear(); }
    public void Insert(int id, Vector2 p) {
        int k = Key(p);
        if (!buckets.TryGetValue(k, out var l)) buckets[k] = l = new List<int>(8);
        l.Add(id);
    }
    // Query: periksa sel sekitar titik, hindari alokasi baru tiap frame
}
```

Joystick melayang dibuat dengan menyimpan `fingerId` sentuhan pertama di separuh kiri layar, menghitung arah dari titik awal, dan menormalkan vektor dengan zona mati. Sentuhan di separuh kanan dialihkan ke tombol dash.

## 9. Strategi Performa di Android

Anggaran per frame pada 60 FPS adalah **16,6 ms**. Anggaran kasar: gerak dan AI musuh 3 ms, deteksi kontak dan serangan 3 ms, render 6 ms, UI 1 ms, sisa 3,6 ms sebagai cadangan.

| Masalah | Penyebab | Solusi |
| --- | --- | --- |
| Lag saat banyak musuh | Terlalu banyak objek dan `Update()` | Batas 300, pooling, `EnemyManager` tunggal, matikan komponen yang tidak perlu |
| *Frame drop* periodik | Garbage Collector | Tanpa alokasi di loop panas, cache referensi, hindari LINQ dan string concat, pakai `NonAlloc` |
| Draw call tinggi | Tekstur terpisah | Sprite Atlas, satu material, SRP Batcher |
| HP panas, baterai boros | FPS tinggi, partikel banyak | Kunci 60 FPS, batasi partikel, mode hemat daya 30 FPS |
| Fisika mahal | Banyak pasangan tabrakan | Layer matrix ketat, musuh tidak bertabrakan satu sama lain, grid spasial, pemisahan dengan *steering* |
| Memori | Tekstur besar | Atlas terkompresi ASTC, sprite kecil (keuntungan gaya piksel) |
| Waktu muat | Aset besar | Scene ringan, `Addressables` hanya bila perlu |

**Optimasi lanjutan (bila profil menuntut):** Job System dan Burst untuk gerak musuh, culling musuh jauh di luar layar, *LOD logika* (musuh jauh diperbarui tiap 2 sampai 3 frame).

**Aturan emas:** ukur dulu dengan Profiler yang tersambung ke HP sungguhan. Uji di Hot 40 Pro sejak minggu pertama, bukan hanya di editor. Sediakan tombol debug "spawn 300 musuh" untuk uji beban kapan saja.

**Anggaran performa yang dijaga selama pengembangan:** rata-rata 60 FPS, 1% terendah di atas 45 FPS, memori di bawah 800 MB, suhu terasa wajar setelah 10 menit bermain.

## 10. Data dan Penyimpanan

**Data permanen (JSON lokal):** koin, upgrade permanen, karakter terbuka, rekor, pengaturan (suara, getaran, FPS, joystick, dash, ukuran teks).

- Tulis ke file sementara lalu ganti file utama, agar data tidak rusak saat aplikasi mati mendadak.
- Simpan nomor versi data untuk migrasi di pembaruan berikutnya.
- Simpan saat sesi selesai dan saat `OnApplicationPause` / `OnApplicationFocus`.
- Sediakan *checksum* sederhana untuk mendeteksi file rusak dan pulihkan dari cadangan terakhir.
- *Restore point* run: satu slot autosave yang dibuat berkala di dalam run dan saat jeda atau aplikasi ke latar belakang. Pemain yang keluar tiba-tiba bisa melanjutkan malam yang sama dari restore point (pola autosave dan restore point Magic Survival). Masuk target minggu stabilitas pertama, bukan MVP.
- Cloud save ditunda ke fase pascarilis. Bila rilis publik diputuskan, pola yang dipakai mengikuti Magic Survival: save manual dan otomatis ke cloud dengan cek tanggal dan peringatan sebelum menimpa, lewat layanan same-game (Play Games Saved Games). Jangan menulis kode cloud sebelum jalur rilis diputuskan.

## 11. Aksesibilitas dan Kenyamanan

- Ukuran teks dan joystick dapat diatur, opsi dash dimatikan, getaran dapat dimatikan.
- Mode buta warna dan opsi kurangi kilatan.
- Jeda otomatis saat aplikasi ke latar belakang atau telepon masuk.
- Bahasa: Indonesia dan Inggris sejak awal lewat tabel teks (Unity Localization atau CSV sederhana), supaya tidak ada teks tertanam di kode.

## 12. Pengujian

| Jenis | Fokus |
| --- | --- |
| Fungsional | Setiap senjata, upgrade, evolusi, dan musuh sesuai data |
| Performa | 300 musuh di layar, ukur FPS, memori, suhu di Hot 40 Pro |
| Perangkat | Minimal 2 HP (Hot 40 Pro dan satu lebih lama atau lebih baru) |
| Layar | Rasio berbeda, notch di sisi, cek safe area lanskap dan putar 180 derajat |
| Interupsi | Telepon masuk, ganti aplikasi, layar mati, rotasi |
| Penyimpanan | Tutup paksa saat menyimpan, buka kembali |
| Keseimbangan | Uji ke teman: kapan bosan, kapan terlalu sulit, upgrade mana yang dipilih terus |
| Regresi | Daftar cek singkat dijalankan sebelum tiap build uji |

**Metrik keseimbangan yang dicatat sederhana (log lokal):** durasi bertahan rata-rata, penyebab kematian, upgrade paling sering dipilih, tingkat menang. Dipakai untuk menyetel angka di ScriptableObject.

## 13. Risiko dan Mitigasi

| Risiko | Dampak | Mitigasi |
| --- | --- | --- |
| Performa buruk di HP menengah | Tidak layak dimainkan | Profil sejak awal di HP asli, pooling, `EnemyManager` tunggal, batas musuh, opsi FPS |
| Cakupan melebar | Proyek molor | Kunci MVP, fitur lanjutan hanya setelah MVP bisa tamat |
| Setup Android (SDK/NDK, driver USB) | Terhambat di awal | Pasang lewat Unity Hub, build kosong ke HP di minggu 1 |
| Ruang penyimpanan laptop | Build gagal | Kosongkan SSD sebelum mulai, proyek di SSD |
| Balance sulit | Tidak seru | Semua angka di ScriptableObject, uji ke teman sejak awal |
| Aset visual kurang | Tampilan kurang menarik | Aset gratis berlisensi untuk prototipe, polesan belakangan |
| Nama Nocxur bentrok | Masalah di toko aplikasi | Cek ketersediaan di Play Store, itch.io, dan Steam; cek merek dagang bila akan dirilis komersial |
| Bug lintas perangkat | Crash di sebagian HP | Beberapa perangkat uji, Logcat, tangani pengecualian penyimpanan |
| Persyaratan Google Play | Terhambat publikasi | Cek persyaratan akun dan jalur uji tertutup jauh sebelum rilis |
| Kelelahan proyek solo | Berhenti di tengah | Target mingguan kecil, build yang bisa dimainkan tiap minggu |

## 14. Rencana Pengerjaan (16 Minggu + 2 Minggu Cadangan)

Jadwal ini sudah diselaraskan dengan sistem elemen di bagian 18 (revisi v2.2).

| Minggu | Target | Hasil yang bisa diuji di HP |
| --- | --- | --- |
| 1 | Setup Unity, modul Android, Pixel Perfect Camera, joystick kiri, gerak, kunci 60 FPS. **Build kosong pertama ke HP.** | Karakter bergerak di HP |
| 2 | Musuh Bayangan, HP dan damage, `EnemyManager`, `AreaData` pertama, spawner membaca data area, pooling | Musuh mengejar dan bisa mati |
| 3 | Sistem statistik + modifier + batas aman, tag, `SkillDef`, skill pertama (Panah Cahaya), XP, level | Loop inti bermain |
| 4 | `EffectModule` (daftar tertutup), pemroses status 10 Hz, impor CSV, validator | Data dari spreadsheet masuk ke game |
| 5 | Menu pilih upgrade, 3 elemen awal (Api, Air, Petir) tier T1, jenis musuh tambahan, tabel gelombang | Sesi 10 menit terasa utuh |
| 6 | Tier T2 dan Katalis Elemen, elit pertama, bos fase 1, drop dan peti | Transformasi pertama bisa dicoba |
| 7 | HUD lanskap, layar hasil, menu utama, penyimpanan, audio dasar, 60 upgrade | **MVP selesai** |
| Cadangan 1 | Menyerap keterlambatan | |
| 8 | **Minggu stabilitas 1:** grid spasial, profiling di Hot 40 Pro, uji 300 musuh, uji per skill otomatis | FPS stabil |
| 9 | 6 elemen lengkap T1 dan T2, reaksi elemen | Semua elemen dasar ada |
| 10 | Tier T3 (bentuk akhir) dan Katalis Fajar, sekitar 150 upgrade | Meteor, Matahari, Lava bisa dicapai |
| 11 | Fusi dan 8 hibrida, dash elemen, peristiwa kabut dan meteor, Merchant menit 5, treasure box tonggak kill, Kurnia Fajar dari peti langka, bos fase 2 dan 3 | Run terasa bervariasi |
| 12 | **Minggu stabilitas 2:** uji kombinasi berat, soak test 30 menit, bot sederhana bila sempat | Tidak ada crash dan bocor memori |
| Cadangan 2 | Menyerap keterlambatan | |
| 13 | Relik dan sheet relik, sinergi set, pohon Research, Percobaan pra-run, Book dan Journal, karakter Brann | Ada alasan bermain lagi |
| 14 | Karakter Sefa, sekitar 270 upgrade lengkap, pengaturan lengkap, lokalisasi | Fitur 1.0 lengkap |
| 15 | Uji teman, keseimbangan, polesan seni dan audio | Versi uji coba |
| 16 | Build rilis (AAB), 50 run uji tanpa crash, aset toko, persiapan uji tertutup | Siap uji tertutup |

Waktu fleksibel mengikuti jadwal kuliah. Urutannya: **loop inti dulu, stabilitas di tengah dan di akhir, konten diperbanyak hanya setelah sistem lolos uji.**

## 15. Cakupan per Versi

**MVP (minggu 1 sampai 7):** joystick lanskap, 1 karakter (Lira), 1 area sebagai `AreaData` pertama (Hutan Senja), 3 elemen (Api, Air, Petir) tier T1 sampai T2, sekitar 60 upgrade, 5 jenis musuh, tabel gelombang per area, XP dan level, mana ball dan Meter Ultimate dasar, menu upgrade, HUD, layar hasil, penyimpanan dasar, 1 elit, bos fase 1.

**Versi 1.0 (minggu 8 sampai 16):** 6 elemen, tier T3 (bentuk akhir), fusi dan 8 hibrida, reaksi elemen, sekitar 270 upgrade dalam run + pohon Research 40 node, 88 skill, relik lewat sheet pilihan dengan grade dan reroll, Percobaan pra-run, dash elemen, peristiwa dalam run termasuk Merchant dan treasure box, Book dan Journal, 3 karakter dengan jalur Poin Class, bos lengkap, status clear area dan mode infinite, pengaturan lengkap, dua bahasa, build AAB.

**Setelah rilis:** elemen Racun dan Gelap beserta hibridanya, arena berikutnya sebagai `AreaData` baru, bos baru, mode build bebas, tantangan harian, dukungan gamepad, cloud save dan papan peringkat per area (butuh layanan daring, mengikuti pola Magic Survival dengan project dan ID milik sendiri).

## 16. Daftar Cek Rilis Android

1. Ikon aplikasi, nama paket unik (misalnya `com.namamu.nocxur`), versi dan *version code*.
2. Keystore disimpan aman dan dicadangkan di dua tempat.
3. Build AAB dengan IL2CPP dan ARM64.
4. Uji di beberapa HP, termasuk layar kecil dan HP lama.
5. Halaman toko: deskripsi, tangkapan layar lanskap, ikon fitur, kebijakan privasi.
6. Cek persyaratan terbaru Google Play (target API, jalur uji tertutup untuk akun baru, aturan lain) di Play Console.
7. Mulai dari uji internal atau tertutup sebelum rilis publik.
8. Cek ketersediaan nama dan merek sebelum mencetak aset promosi.

## 17. Keputusan yang Sudah Ditetapkan dan yang Masih Terbuka

**Sudah ditetapkan:**

1. Orientasi: **lanskap**, dikunci final pada v2.3 sebagai pembeda utama dari Magic Survival yang portrait. Sistem Magic Survival yang dilebur tidak bergantung orientasi.
2. Gaya visual: **piksel**.
3. Tema: **fantasi umum**.
4. Perangkat uji utama: **Infinix Hot 40 Pro**.
5. Judul: **Nocxur**.
6. Peleburan: DNA sistem Magic Survival (area, mana ball, sheet artifact, research point, class point, percobaan, Book dan Journal, restore point) masuk sebagai referensi desain. Identitas Nocxur (lanskap, dash, pixel art, tema malam menuju fajar, karakter bernama, reaksi elemen, arsitektur bersih) dipertahankan. Pola mega-class Magic Survival tidak ditiru.

**Masih terbuka:**

1. Target akhir: portofolio, rilis Google Play, atau keduanya.
2. Apakah dash dijadikan fitur inti atau tetap opsional.
3. Seni dibuat sendiri, memakai aset gratis, atau memesan.
4. Apakah ada tema lokal (Minang/nusantara) sebagai pembeda di arena lanjutan.
5. Monetisasi bila rilis publik diputuskan, mengikuti urutan Magic Survival tetapi dengan akun dan ID sendiri: cloud save dan leaderboard dulu, rewarded ad dan pembelian sekali bayar (misalnya menghilangkan iklan) hanya setelah retensi terbukti. Tidak ada IAP atau iklan di MVP.

## 18. Sistem Elemen, Skill, dan Upgrade (Revisi v2.2: Ratusan, Fokus Stabil)

Bagian ini **menggantikan** bagian 4.3 (Senjata), 4.4 (Pasif), 4.5 (Evolusi), dan versi v2.1 sebelumnya. Arah revisi: dari "ribuan upgrade" menjadi **ratusan upgrade yang ditulis dan diuji satu per satu**, supaya game stabil (tidak crash, FPS terjaga, tidak ada kombinasi yang merusak game) dan bisa diselesaikan oleh satu orang.

Yang tetap ada: elemen bisa **digabung (fusi)** dan **ditransformasi** sampai bentuk akhir (Api bisa menjadi Meteor atau Matahari, Api + Tanah menjadi Lava), serta skill serang, bertahan, buff, debuff, panggil, dan utilitas.

### 18.1 Prinsip: sedikit bagian, semua teruji

`Skill = Bentuk x Elemen x Tier`, ditambah **Modifier** yang menempel lewat tag.

Bedanya dengan v2.1:

1. **Tidak ada generator otomatis.** Setiap skill dan upgrade ditulis di spreadsheet, diimpor, dan lolos uji otomatis. Yang tampil ke pemain sama persis dengan yang sudah diuji.
2. **Daftar efek tertutup.** Modifier dan relik hanya boleh memakai modul efek yang sudah ada (sekitar 20 modul). Tidak ada upgrade yang membawa logika baru sendiri.
3. **Semua angka punya batas atas.** Sebanyak apa pun upgrade yang ditumpuk, nilai akhir dipotong (*clamp*) ke batas aman (lihat 18.10).
4. **Reaksi elemen satu tingkat.** Reaksi tidak memicu reaksi lain, jadi tidak ada ledakan berantai yang tak terkendali.

### 18.2 Enam elemen dasar

Racun dan Gelap ditunda ke pembaruan setelah rilis. Gelap juga cocok tetap menjadi milik musuh, sesuai lore.

| Elemen | Ciri utama | Status bawaan |
| --- | --- | --- |
| Api | Damage tinggi, area | Bakar (damage berkala) |
| Air | Kontrol, dorongan | Basah (rentan petir, mudah beku) |
| Tanah | Berat, tahan, tembus armor | Tertahan (kecepatan turun) |
| Angin | Cepat, menyebar, dorong | Terhempas (terdorong) |
| Petir | Rantai, kecepatan | Kejut (jeda singkat) |
| Cahaya | Pemulihan, bonus ke musuh kegelapan | Silau (serangan musuh melambat) |

### 18.3 Delapan elemen gabungan (hibrida)

Dari 15 pasangan yang mungkin, hanya 8 yang dibuat untuk versi 1.0. Pasangan lain tidak bisa difusi (kartu fusi tidak muncul), jadi tidak ada kombinasi setengah jadi.

| Pasangan | Hibrida | Ciri singkat |
| --- | --- | --- |
| Api + Air | Uap | Awan panas, musuh di dalamnya kehilangan arah |
| Api + Tanah | Lava | Genangan panas yang bertahan lama |
| Api + Cahaya | Surya | Sinar panas sekaligus pemulihan |
| Api + Angin | Badai Bara | Pusaran api yang menyebar |
| Air + Angin | Es | Membekukan, siap dipecahkan |
| Air + Petir | Badai Listrik | Konduksi ke musuh basah |
| Tanah + Cahaya | Kristal | Memantulkan peluru musuh |
| Angin + Petir | Tempest | Sambaran di dalam angin puyuh |

### 18.4 Tangga transformasi: 3 tier

Empat tier di v2.1 dipangkas menjadi tiga supaya jalur lebih pendek dan mudah diuji.

| Tier | Nama | Syarat naik | Sumber |
| --- | --- | --- | --- |
| T1 | Dasar | Skill diambil saat level up | Pilihan level up |
| T2 | Lanjut | Skill level 6 + Katalis Elemen | Peti elit |
| T3 | Bentuk Akhir | T2 level 6 + Katalis Fajar + syarat cabang | Peti elit menit 6 ke atas atau peti bos |

Setiap T2 bercabang **2** ke T3. Syarat cabang memakai tag pasif yang dimiliki, sehingga pilihan sebelumnya menentukan hasil akhir.

Contoh jalur Api:

```
Percikan (T1, proyektil)
  -> Bola Api (T2)
       -> Meteor        (T3, butuh pasif Area)       serangan area dari langit
       -> Matahari Kecil (T3, butuh pasif Durasi)    matahari mini yang mengorbit
Bara Tanah (T1, ranjau)
  -> Kawah (T2)
       -> Lava Raksasa  (T3, butuh pasif Area)       genangan besar yang bergerak
       -> Gunung Api    (T3, butuh pasif Damage)     letusan berkala di sekitar pemain
```

Bentuk akhir per elemen (2 cabang dari tiap jalur, contoh):

| Elemen | Bentuk akhir (T3) contoh |
| --- | --- |
| Api | Meteor, Matahari Kecil, Lava Raksasa, Gunung Api, Kobaran Naga, Cincin Neraka |
| Air | Tsunami, Lautan Es, Hujan Penyembuh, Pusaran Laut |
| Tanah | Gempa, Golem Raja, Benteng Batu, Hujan Batu |
| Angin | Topan, Pisau Badai, Langkah Angin, Mata Badai |
| Petir | Raja Guntur, Sangkar Petir, Bintang Jatuh, Badai Tak Berhenti |
| Cahaya | Matahari Suci, Hujan Bintang, Pedang Fajar, Lentera Abadi |

Hibrida punya dua tingkat saja: **Hibrida** (hasil fusi) dan **Hibrida Akhir** (dengan Katalis Fajar), misalnya Lava menjadi *Lautan Magma*, Es menjadi *Zaman Es*, Surya menjadi *Fajar Pertama*.

### 18.5 Fusi

1. Pemain punya dua skill T2 dari elemen yang pasangannya terdaftar di 18.3.
2. Pemain mendapat **Katalis Fusi** dari peti elit.
3. Kedua skill dilebur menjadi satu skill hibrida dan hanya memakai **satu slot**.
4. Bentuk mengikuti skill pertama yang dipilih pemain, elemen menjadi hibrida.

Layar fusi menampilkan pratinjau hasil sebelum pemain menekan konfirmasi. Pemain bisa menandai pasangan fusi favorit di Book (bookmark fusi, pola MagicComBookMark pada Magic Survival) sehingga pasangan itu diprioritaskan tipis pada kemunculan kartu fusi sesudahnya. Bookmark tidak mengubah angka, hanya urutan tampil.

Dari peti elit atau peti bos yang langka, pemain sesekali mendapat tawaran **Kurnia Fajar**: pilih satu dari tiga hadiah acak yang belum dimiliki (skill, fusi siap pakai, atau ultimate). Kurnia Fajar adalah padanan mekanis dari DeusExMachina pada Magic Survival dengan nama dan aturan milik Nocxur.

### 18.6 Bentuk skill (12 bentuk)

| Kategori | Bentuk | Jumlah |
| --- | --- | --- |
| Serang | Proyektil, Orbit, Aura, Rantai, Ranjau, Hujan Area, Sinar | 7 |
| Bertahan | Perisai (menyerap damage), Pemantul Peluru | 2 |
| Buff | Lonjakan (buff sementara: kecepatan, damage, atau regenerasi) | 1 |
| Debuff | Medan (area yang memberi status ke musuh) | 1 |
| Panggil | Roh Elemen (maksimal 6 roh aktif) | 1 |

Utilitas tidak dijadikan bentuk sendiri, tetapi masuk sebagai **dash elemen** (dash meninggalkan jejak elemen) dan modifier magnet.

### 18.7 Jumlah skill

Setiap elemen punya **3 jalur skill**, masing-masing T1, T2, dan 2 cabang T3.

| Kelompok | Hitungan | Jumlah |
| --- | --- | --- |
| Skill elemen dasar | 6 elemen x 3 jalur x (1 T1 + 1 T2 + 2 T3) | 72 |
| Skill hibrida | 8 hibrida x 2 tingkat | 16 |
| **Total skill unik** | | **88** |

Ditambah modifier yang menempel (tembus, pantul, ledak saat mati, dan seterusnya), tiap skill punya banyak variasi dalam permainan, sehingga **ratusan variasi skill** tetap terasa tanpa harus membuat ratusan skill terpisah.

Senjata awal karakter dipetakan ulang: **Lira** memulai dengan *Panah Cahaya* (Cahaya, proyektil), **Brann** dengan *Batu Orbit* (Tanah, orbit), **Sefa** dengan *Petir Berantai* (Petir, rantai).

### 18.8 Status dan reaksi

**Status (6, satu per elemen, ditambah Beku dari Es):** Bakar, Basah, Tertahan, Terhempas, Kejut, Silau, Beku.

Aturan stabil:

- Satu musuh maksimal membawa **3 status** sekaligus. Status baru menggantikan yang paling lama.
- Setiap musuh punya **jeda reaksi 0,5 detik**.
- Reaksi **tidak memicu reaksi lain** (kedalaman 1).
- Damage dari reaksi tidak memicu efek *on-hit* lagi, untuk mencegah loop.

| Reaksi | Syarat | Hasil |
| --- | --- | --- |
| Konduksi | Basah + Petir | Petir melompat ke maksimal 3 musuh basah di dekatnya |
| Pecah | Beku + damage Tanah | Damage besar, beku hilang |
| Uap | Basah + Api | Area kecil membuat musuh kehilangan arah 1 detik |
| Sebar Api | Bakar + Angin | Bakar menular ke maksimal 2 musuh dekat |
| Penghakiman | Silau + Petir | Damage bonus 50% |
| Kristalisasi | Tertahan + Cahaya | Musuh berhenti 0,5 detik |

### 18.9 Ratusan upgrade: rincian

| Jenis | Penjelasan | Jumlah ditulis | Tampil ke pemain |
| --- | --- | --- | --- |
| Modifier skill | Menempel lewat tag (tembus, pantul, ledak saat mati, tembakan ganda, area lebih besar, dan seterusnya) | 60 template | x 3 kelangkaan (Biasa, Langka, Epik) = **180** |
| Pasif | 12 statistik umum + 3 pasif per elemen | **30** | 30 |
| Sinergi | Bonus otomatis bila punya kombinasi tag tertentu | **20** | 20 |
| Relik | Aturan unik, slot terbatas (misalnya: dash meninggalkan ranjau api) | **25** | 25 |
| Katalis | 6 Katalis Elemen, Katalis Fusi, Katalis Fajar | **8** | 8 |
| Kutukan | Risiko untuk hadiah (musuh lebih cepat, XP lebih banyak) | **10** | 10 |
| **Total dalam run** | | | **sekitar 273** |
| Pohon Research | Pohon permanen di menu utama, dibeli dengan Poin Research (pengganti tabel 4.11) | 40 node | 40 |

Ditambah 88 skill, totalnya **sekitar 400 pilihan** yang bisa ditemui pemain, semuanya ditulis tangan dan diuji. Itu cukup untuk membuat tiap run berbeda, tanpa kombinasi liar yang tidak terkendali.

### 18.10 Batas aman (clamp)

Semua statistik melewati rumus `nilaiAkhir = clamp((dasar + tambahan) * pengali, min, maks)`.

| Statistik | Batas |
| --- | --- |
| Pengali cooldown | minimal 0,4 (skill tidak bisa lebih dari 2,5 kali lebih cepat) |
| Jumlah proyektil per tembakan | maksimal 12 |
| Tembus | maksimal 10 musuh |
| Pengali area | maksimal 2,5 |
| Lifesteal | maksimal 5% damage |
| Peluang kritikal | maksimal 60% |
| Roh panggilan aktif | maksimal 6 |
| Lompatan rantai | maksimal 8 |
| Armor | maksimal 15 |

Batas global objek (sama dengan target performa):

| Objek | Batas |
| --- | --- |
| Musuh aktif | 300 |
| Proyektil pemain | 150 |
| Peluru musuh | 100 |
| VFX aktif | 150 (bila penuh, efek kosmetik dilewati, damage tetap dihitung) |
| Angka damage | 30 (digabung bila lebih) |

### 18.11 Slot dan pilihan

- **5 slot skill aktif**, **5 slot pasif**, **2 slot relik**. Fusi membebaskan satu slot.
- Level up menampilkan 3 kartu (4 bila Luck tinggi). Sekitar 60% kartu cocok dengan tag yang sudah dimiliki, 40% acak.
- Kartu menampilkan ikon elemen berwarna, label tier, dan satu baris efek. Tekan lama untuk detail.
- Layar jeda menampilkan ringkasan build: skill, tier, sinergi aktif.
- Pemain boleh **membuang** satu skill saat level up untuk membebaskan slot (maksimal 2 kali per run).

### 18.12 Arsitektur data

```csharp
[Flags] public enum Tag { Projectile=1, Orbit=2, Aura=4, Chain=8, Mine=16, Rain=32,
    Beam=64, Shield=128, Summon=256, Fire=512, Water=1024, Earth=2048,
    Wind=4096, Lightning=8192, Light=16384 }

[CreateAssetMenu(menuName = "Nocxur/Skill")]
public class SkillDef : ScriptableObject {
    public string id;
    public SkillForm form;
    public Element element;          // dasar atau hibrida
    public Tag tags;
    public int tier;                 // 1 sampai 3
    public SkillStats baseStats;     // damage, cooldown, area, jumlah, durasi
    public EffectModule[] onHit, onKill, onCast; // hanya dari daftar modul tertutup
    public SkillBranch[] branches;   // cabang T3 + syarat tag
    public int renderCost;           // dipakai anggaran VFX
}

public struct StatModifier { public StatId stat; public float add, mul; }

public static class StatRules {
    // Batas aman dibaca dari satu aset StatLimits, bukan tersebar di kode
    public static float Resolve(StatId s, float baseVal, float add, float mul, StatLimits lim)
        => Mathf.Clamp((baseVal + add) * mul, lim.Min(s), lim.Max(s));
}
```

Prinsip:

1. **Satu sumber angka:** semua isi dari spreadsheet (CSV), diimpor menjadi ScriptableObject oleh alat editor.
2. **Validator wajib sebelum build:** tolak data tanpa ikon, tanpa teks lokalisasi, referensi putus, cabang T3 tanpa syarat, atau modul di luar daftar tertutup. Build gagal bila validator gagal.
3. **Status musuh** disimpan sebagai bitmask di array struct milik `EnemyManager`, bukan komponen.
4. **Efek berkala** (bakar dan sejenisnya) diproses satu sistem pusat pada 10 Hz.
5. **Tanpa alokasi di loop permainan:** semua proyektil, VFX, dan roh dipool. Tidak ada LINQ atau string baru per frame.
6. **RNG dengan seed per run.** Seed ditampilkan di layar hasil dan log, sehingga bug bisa diulang persis.

### 18.13 Pengujian stabilitas

| Uji | Cara | Lulus bila |
| --- | --- | --- |
| Uji per skill | Scene uji otomatis memasang tiap skill di setiap tier selama 60 detik dengan 300 musuh | Tidak ada error di log, FPS di atas 50 |
| Uji per relik dan kutukan | Sama, satu per satu dengan build acak | Tidak ada error |
| Uji kombinasi berat | Build berisi 5 skill T3 + 2 relik + semua pasif maks, di Hot 40 Pro | 1% terendah di atas 45 FPS |
| Soak test | Biarkan game berjalan 30 menit (mode tanpa akhir debug) | Memori tidak naik lebih dari 5% antara menit 5 dan 30 |
| Uji interupsi | Telepon masuk, ganti aplikasi, layar mati saat level up dan fusi | Game lanjut normal, data tidak rusak |
| Bot sederhana (opsional) | Bot memilih kartu acak dan bergerak acak, 100 run semalaman di editor | Tidak ada crash, catat build yang terlalu kuat |

Target rilis: **0 crash dalam 50 run uji**, rata-rata 60 FPS, 1% terendah di atas 45 FPS.

### 18.14 Keseimbangan

- Setiap skill dan upgrade punya **nilai kekuatan** di spreadsheet. Alat editor menghitung DPS teoretis per skill per tier.
- Target: tiap elemen menang tidak lebih dari sekitar 20% di atas rata-rata.
- Log lokal mencatat pilihan kartu, durasi bertahan, dan penyebab kematian untuk menyetel angka.
- Dengan sekitar 400 entri, uji manual bersama teman masih masuk akal, dibantu bot sederhana bila sempat.

### 18.15 Contoh build

| Build | Jalur | Gaya main |
| --- | --- | --- |
| Penguasa Meteor | Percikan, Bola Api, Meteor + pasif Area | Hujan area dari langit, aman di tengah |
| Zaman Es | Air + Angin difusi menjadi Es, lalu Zaman Es, dipecahkan dengan skill Tanah | Bekukan kerumunan lalu pecahkan |
| Fajar Pertama | Api + Cahaya menjadi Surya, lalu Fajar Pertama + pasif regenerasi | Bertahan, tahan lama |
| Raja Guntur | Petir Berantai sampai Raja Guntur + skill Air untuk Konduksi | Sambaran beruntun ke kerumunan basah |

### 18.16 Risiko dan pengendalian

| Risiko | Mitigasi |
| --- | --- |
| Kombinasi merusak game | Batas aman (18.10), daftar modul tertutup, reaksi satu tingkat |
| Crash atau error jarang | Uji per skill otomatis, seed per run, validator wajib |
| FPS turun karena efek | Batas objek global, anggaran render per skill, opsi kualitas efek (Penuh, Sedang, Minimal) |
| Memori bocor dalam run panjang | Pooling penuh, soak test 30 menit |
| Konten terlalu banyak untuk satu orang | Ratusan, bukan ribuan; 3 elemen dulu, baru 6 |
| Seni VFX terlalu banyak | Satu sprite dasar per bentuk, diwarnai ulang per elemen (tint) |
| Pemain bingung | Kartu condong ke build, ringkasan build di layar jeda |

### 18.17 Keputusan terbuka (dengan usulan default)

| Pertanyaan | Usulan default |
| --- | --- |
| Skill bisa dibuang? | Ya, maksimal 2 kali per run |
| Berapa skill T3 per run? | Tidak dibatasi aturan, tetapi Katalis Fajar langka sehingga biasanya 1 sampai 2 |
| Mode build bebas? | Setelah rilis |
| Seberapa dalam reaksi? | Satu tingkat (sudah ditetapkan demi stabilitas) |
| Racun dan Gelap kapan? | Pembaruan pertama setelah rilis, bersama arena kedua |

### 18.18 Mana Ball, Meter Ultimate, dan Divine

Diadaptasi dari mana ball, Ultimate, dan ability Divine pada Magic Survival, dinyatakan ulang sebagai aturan Nocxur:

- **Meter Ultimate** (0 sampai 100) terisi dari mana ball. Penuh berarti satu Ultimate siap. Ultimate dilepas manual dengan tombol atau otomatis bila pemain memilih gaya main itu di pengaturan (default manual, elemen kejutan tetap di tangan pemain).
- Tiap karakter memiliki daftar ultimate dengan **tiga syarat prasyarat yang terbaca di Book**, misalnya: punya skill elemen X minimal tier T2, pernah melepas mana ball jenis tertentu sebanyak N kali dalam satu run, dan membawa pasif tag tertentu. Syarat adalah kondisi data, bukan kode khusus per ultimate.
- **Divine** adalah keluarga pemicu aktif berbatas waktu: damage divine menembus armor untuk durasi singkat, rune defence divine memberi perisai, dan sejenisnya. Divine aktif dari relik bertipe rune yang syaratnya terpenuhi, atau dari Berkah Fajar. Semua durasi dan cooldown Divine melewati clamp 18.10.

### 18.19 Sheet Relik, Reroll, Grade, dan Synergy Set

Pengalaman memilih artifact pada Magic Survival diterapkan pada Relik Nocxur:

- Relik diperoleh lewat sheet pilih 1 dari 3 dari peti elit, peti bos, treasure box besar, dan kadang lapak Merchant. Sheet menampilkan grade relik, ikon, dan satu baris efek.
- **Grade** memakai jenjang sendiri: Biasa, Langka, Epik, Legendaris. Grade menentukan besar angka dan peluang memegang aturan unik. Distribusi grade dibaca dari data area dan jenis peti, bukan angka tetap di kode.
- Tombol **Ganti** mengganti isi sheet dengan reroll terbatas per run (default mengikuti jatah reroll kartu). Tombol **Buang** membuang satu relik untuk membebaskan slot, mengikuti pola buang skill pada 18.11.
- **Synergy set:** relik dan pasif tertentu membentuk set. Mengumpulkan anggota set menaikkan progress set dari 1 sampai maksimal 5 (mengikuti pola SynergyProgress pada Magic Survival), tiap tingkat memberi bonus kecil yang sudah diuji. Bonus set ditampilkan di layar jeda dan di Book.

### 18.20 Rune sebagai Subtipe Relik

Sistem Rune pada Magic Survival (Attack, Obtain, Defence) menjadi subtipe relik Nocxur, bukan sistem paralel:

- Relik rune membawa **pemicu** dari daftar tertutup: saat jumlah kill mencapai tonggak, saat mana ball terkumpul, saat dash dipakai, dan saat HP turun di bawah ambang.
- Hasil pemicu hanya memakai modul efek yang sudah ada (18.12): damage area sesaat, pengisian Meter Ultimate, perisai singkat, dan pemulihan kecil. Tidak ada modul baru untuk rune.
- Maksimal dua relik rune aktif bersamaan disimpan oleh pembatas slot relik (18.11), sehingga build rune tetap terbaca.

### 18.21 Percobaan: Kutukan Pilihan Pra-run

Sistem Experiment/Test Subject pada Magic Survival dilebur dengan Kutukan Nocxur (18.9):

- Sebelum run, pemain boleh memilih maksimal **satu** Percobaan dari daftar kutukan yang sudah terbuka. Percobaan bersifat risiko dan hadiah: musuh lebih cepat atau lebih tebal, sebagai gantinya pengali Koin, Poin Research, dan peluang mana ball naik.
- Percobaan dipilih di layar Percobaan, disimpan sebagai bagian dari konfigurasi run, dan tercatat di layar hasil. Tidak ada Percobaan yang wajib diambil.
- Karena memakai daftar kutukan yang sama dengan drop dalam run, tidak ada sistem angka kedua. Pengali dihitung satu kali di akhir run oleh `StatRules`.

### 18.22 Book dan Journal

Diadaptasi dari Book/Encyclopedia dan Journal pada Magic Survival:

- **Book** berisi halaman Skill, Fusi, Ultimate, Relik, dan Musuh. Halaman menampilkan daftar, syarat, bookmark fusi, dan kondisi ultimate. Entry yang belum pernah ditemui tampil sebagai siluet bertanda tanya.
- **Journal** berisi catatan lore per area dan tingkat penemuan. Entry terbuka oleh peristiwa nyata: clear area, mengalahkan bos area, pertama kali melepas ultimate tertentu, dan membuka fusi tertentu.
- Book dan Journal adalah layar baca di menu utama. Tidak memberi bonus angka, hanya progres penemuan. Bonus permanen tetap lewat pohon Research, sehingga pemain santai tidak dirugikan karena tidak membaca.
