# Catatan Perubahan

## Unreleased

## v1.57.0

Reaksi elemen yang terlihat, dirilis sebagai versi 1.57.0.

## Peningkatan

- **Ledakan reaksi (web dan native).** Reaksi elemen kini menggambar ledakan pendek berwarna elemen di musuh dan memainkan nada dua-tone, jadi steam, konduksi dan reaksi lain terlihat dan terdengar, bukan hanya tercatat di log.

## v1.56.0

Main layar penuh di APK WebView, dirilis sebagai versi 1.56.0.

## Peningkatan

- **Mode immersive dan layar tetap menyala (NocxurWeb.apk).** Shell WebView menyembunyikan bilah sistem saat bermain dan menjaga layar tetap menyala, jadi pengalaman di ponsel sama dengan main localhost layar penuh.

## v1.55.0

Build web sebagai APK, dirilis sebagai versi 1.55.0.

## Fitur baru

- **NocxurWeb.apk: build web persis di Android.** Shell WebView menjalankan build web dari aset yang dibundel melalui origin https lokal, jadi ES module, localStorage dan WebAudio berperilaku sama seperti di localhost. Dibangun dengan pipeline aapt2, javac, d8, zipalign dan apksigner biasa (`scripts/build-web-apk.ps1`, tanpa Gradle) dan dikirim bersama APK Unity sebagai `NocxurWeb.apk`.

## v1.54.0

Kanvas web yang lebih tajam, dirilis sebagai versi 1.54.0.

## Peningkatan

- **Kanvas tajam di layar kepadatan tinggi (web).** Kanvas kini merender pada device pixel ratio, dibatasi 2 dan dipaksa 1 pada kualitas minimal, jadi teks dan bentuk tajam di ponsel dan layar retina. Joystick tetap digambar dalam piksel CSS agar umpan balik sentuh tetap sejajar.

## v1.53.0

Guard soak untuk simulasi, dirilis sebagai versi 1.53.0.

## Peningkatan

- **Guard soak di suite tes (web).** Suite kini memainkan setiap kombinasi area, karakter dan percobaan selama 90 detik plus satu run penuh sampai boss di setiap area, memeriksa posisi tetap finite, cap terjaga, dan hadiah hasil tetap valid. Audit mendalam tidak menemukan pelanggaran, jadi stabilitas saat ini dikunci sebagai tes.

## v1.52.0

Run terakhir di feedback native, dirilis sebagai versi 1.52.0.

## Peningkatan

- **Run terakhir di ringkasan feedback native.** 10 run terakhir (area, karakter, waktu, level, penyebab mati) disimpan dan ditampilkan di panel Feedback, sama dengan ringkasan web.

## v1.51.0

Paritas fitur di native, dirilis sebagai versi 1.51.0.

## Peningkatan

- **Paritas dengan web (native).** Build native kini menampilkan passive pasangan di kartu senjata, petunjuk tutorial di layar kartu pertama, baris target berikutnya di menu, dan panel Feedback yang menyalin ringkasan run ke clipboard.
- **Beat adaptif (native).** Lapisan perkusi bergabung setelah menit 5 dan menguat saat boss hidup, sejalan dengan lapisan mood web.

## v1.50.0

Hadiah Malam Harian, dirilis sebagai versi 1.50.0.

## Fitur baru

- **Bonus Malam Harian (web dan native).** Run dengan seed harian kini membayar 50% koin lebih banyak, dan layar hasil menyebutkannya. Malam Harian akhirnya punya hadiah lebih dari sekadar seed bersama.

## v1.49.0

Optimasi mikro berbasis pengukuran, dirilis sebagai versi 1.49.0.

## Peningkatan

- **Petunjuk tutorial hanya ditulis saat berubah (web).** Profil CPU 12 detik gameplay menunjukkan game memakai sekitar 2.5 persen CPU di desktop, dengan petunjuk tutorial sebagai satu-satunya tulisan DOM berulang. Teks petunjuk kini diperbarui hanya saat petunjuknya berganti.

## v1.48.0

Keterbacaan elite, dirilis sebagai versi 1.48.0.

## Peningkatan

- **Aura elite (web dan native).** Elite dan boss mendapat aura berdenyut di bawahnya, dan bar HP elite berwarna ungu di web, jadi target prioritas langsung terbaca di layar penuh.

## v1.47.0

Saran setelah kematian, dirilis sebagai versi 1.47.0.

## Peningkatan

- **Saran setelah setiap kekalahan (web dan native).** Layar hasil kini menyarankan satu perbaikan konkret berdasarkan cara run berakhir dan build-nya: armor untuk menahan hit, keluar dari lingkaran meteor, kite, atau dash dari kerumunan.

## v1.46.0

Cakupan boss di render smoke test, dirilis sebagai versi 1.46.0.

## Peningkatan

- **Jendela boss tercakup tes (web).** Render smoke test kini mempercepat simulasi ke boss, menggambar jendela boss dan ledakan kalahnya, jadi error render boss menggagalkan suite, bukan ikut rilis.

## v1.45.0

Paritas aksesibilitas dan onboarding, dirilis sebagai versi 1.45.0.

## Peningkatan

- **Warna aman buta warna di native.** Pengaturan buta warna kini berlaku di native juga: semua warna elemen beralih ke palet terinspirasi Okabe-Ito.
- **Petunjuk tutorial di native.** Run pertama menampilkan petunjuk bergerak, tembakan otomatis dan permata di HUD, sama dengan tutorial web.

## v1.44.0

Controller native yang lebih kecil, dirilis sebagai versi 1.44.0.

## Peningkatan

- **ArenaController dipecah (native).** Controller 2500 baris kini class partial di lima file: loop inti, HUD, efek, overlay dan sinkronisasi dunia, plus tipe snapshot restore di file sendiri. Perilaku tidak berubah; semua tes Unity tetap lulus.

## v1.43.0

Konstanta balance terpusat dan warna aman buta warna, dirilis sebagai versi 1.43.0.

## Peningkatan

- **Konstanta balance di satu tempat.** Timing dash, jadwal event dan damage meteor kini ada di data balance (web `TIMING`, native `BalanceFactory`), bukan di dalam kode sistem.
- **Warna elemen aman buta warna (web).** Toggle di pengaturan mengganti warna elemen ke palet terinspirasi Okabe-Ito yang tetap bisa dibedakan dengan deuteranopia dan protanopia.

## v1.42.0

Lapisan musik adaptif, dirilis sebagai versi 1.42.0.

## Peningkatan

- **Musik adaptif (web).** Musik menambah pulsa perkusi setelah menit 5 dan drone rendah dengan pulsa lebih cepat saat boss hidup, semuanya dari osilator murah.
- **Intensitas musik boss (native).** Volume musik naik sedikit saat boss hidup.

## v1.41.0

Umpan balik dampak dan pembersihan, dirilis sebagai versi 1.41.0.

## Peningkatan

- **Hit-stop saat kill besar (web dan native).** Membunuh elite atau boss membekukan aksi 45 sampai 60 ms dengan guncangan lebih kuat, jadi momennya terasa.
- **Flash level-up (web).** Kilatan layar singkat menandai setiap level-up.
- **Versi di pengaturan (web dan native).** Panel pengaturan menampilkan versi build yang berjalan.

## Pembersihan

- **Kode mati dihapus (web).** Stub meta bonus yang kosong dan baris time tanpa efek dihilangkan; modifier meta tetap diinisialisasi nol.

## v1.40.0

Pelonggaran kesulitan dan data playtest, dirilis sebagai versi 1.40.0.

## Fitur baru

- **Log kematian dan ringkasan feedback (web).** 10 run terakhir disimpan, dan panel Feedback menyalin ringkasan (versi, perangkat, run terakhir beserta penyebab mati) agar pemain bisa melaporkan bug atau masalah keseimbangan.

## Peningkatan

- **Pemanasan area.** 30 detik pertama setiap area spawn 60% rate dengan musuh dasar saja, jadi run baru tidak langsung terkubur musuh berat.
- **Area 3 dan 4 lebih ringan.** Danau Cermin tidak lagi mengirim necromancer di band pertama, Kawah Bara dibuka dengan musuh dasar, dan skala area kini mengalikan damage musuh dengan akar kuadrat pengali area, sementara HP tetap penuh.
- **Diukur, bukan ditebak.** Bot lokal yang menghindar, men-dash dan mengambil gem menjadi dasar angka keseimbangan; ini alat analisis, bukan bagian game.

## v1.39.0

Onboarding dan umpan balik run, dirilis sebagai versi 1.39.0.

## Fitur baru

- **Tutorial run pertama (web).** Run pertama menampilkan petunjuk kontekstual untuk bergerak, tembakan otomatis, mengambil permata dan memilih kartu, dengan masa tenggang 10 detik sebelum musuh bisa melukai. Masa tenggang juga berlaku di native, yang menandai tutorial selesai saat level-up pertama.
- **Ringkasan kematian (web dan native).** Layar hasil kini menyebut penyebab run berakhir: kawanan musuh, tembakan musuh, meteor atau racun.
- **Target berikutnya di menu (web).** Menu menampilkan target berikutnya: karakter selanjutnya yang bisa dibuka beserta biayanya, atau area yang harus diselesaikan.

## v1.38.0

Poles pengaturan, audio dan perangkat, dirilis sebagai versi 1.38.0.

## Peningkatan

- **Haptic pendek (native).** Getaran saat kena hit kini 35 ms dengan jeda 150 ms, bukan getaran panjang tetap Android, jadi kerumunan musuh tidak lagi mengguncang ponsel.
- **Volume musik dan efek suara (web dan native).** Kontrol volume terpisah untuk musik dan efek, tersimpan bersama pengaturan lain.
- **Petunjuk landscape (web).** Overlay yang bisa ditutup menyarankan memutar perangkat ke posisi mendatar saat portrait.
- **Petunjuk pasangan evolusi (web).** Kartu senjata menampilkan passive pasangan yang membuka evolusi.
- **Log event terbatas.** Log event simulasi menyimpan maksimal 400 entri, jadi run panjang tidak menumbuhkannya tanpa batas.
- **Kontrol pengaturan berlaku setiap perubahan (web).** Listener pengaturan hanya terpasang sekali, jadi hanya geseran slider pertama yang berlaku. Kini setiap perubahan berlaku dan tersimpan.

## Perbaikan bug

- **Penulisan save bertahan saat storage gagal.** Storage penuh atau diblokir tidak lagi melempar error saat persist; run tetap lanjut tanpa menyimpan.

## Dokumen

- Versi didukung di `SECURITY.md` diperbarui ke lini rilis saat ini.
- Disclaimer README kini sesuai lisensi aset yang dibundel, dan checksum save dijelaskan sebagai deteksi korupsi.

## v1.37.0

Perbaikan restore dan satu tabel evolusi, dirilis sebagai versi 1.37.0.

## Perbaikan bug

- **Run hasil restore di boss bisa dimenangkan lagi (web dan native).** Melanjutkan run yang tersimpan di menit 10 membuat boss tetap ditandai sudah muncul padahal musuh tidak disimpan, jadi boss tidak pernah muncul dan run tidak bisa dimenangkan. Boss yang muncul tapi belum dikalahkan kini muncul lagi; boss yang sudah dikalahkan tetap kalah.
- **Judul kartu evolusi (web).** Kartu menampilkan kunci mentah seperti `evo_holyRain` karena prefiks kunci diterapkan dua kali. Kini menampilkan nama evolusi yang benar.
- **Bar XP hasil restore (web).** XP yang dibutuhkan untuk level berikutnya dihitung ulang saat restore, bukan tetap nilai level 1.

## Peningkatan

- **Satu tabel evolusi (web).** `EVOLUTIONS` di data balance kini satu-satunya sumber, lengkap untuk 16 senjata. Tabel duplikat di kode simulasi dihapus.
- **Restore ada di simulasi (web).** Menerapkan titik restore kini method simulasi, tercakup unit test.

## v1.36.0

Smoke test renderer, dirilis sebagai versi 1.36.0.

## Peningkatan

- **Smoke test renderer (web).** Suite tes kini menggambar setiap area selama 12 detik simulasi dengan canvas stub, jadi error runtime di kode view menggagalkan build, bukan mengirim arena kosong.

## v1.35.0

Lebih sedikit garbage per-frame, bagian dua, dirilis sebagai versi 1.35.0.

## Peningkatan

- **Garbage per-frame lebih sedikit (web).** Posisi jejak gem diperbarui di tempat dan set pelacak cast dipakai ulang, bukan mengalokasikan objek baru per gem dan set baru tiap frame.

## v1.34.0

HUD hanya ditulis saat nilai berubah, dirilis sebagai versi 1.34.0.

## Peningkatan

- **Update HUD lebih murah (web dan native).** Bar HP, XP dan mana, timer, penghitung kill dan koin kini hanya diperbarui saat nilainya benar-benar berubah, bukan menulis ulang DOM atau membangun string baru tiap frame.

## Perbaikan bug

- **Tampilan HP tidak cocok (web).** Run dimulai dengan 110 HP tapi batas stat masih 100, tampil "110 / 100". Keduanya kini memakai basis yang sama.

## v1.33.0

Kecepatan musuh yang bisa dikejar, dirilis sebagai versi 1.33.0.

## Peningkatan

- **Musuh bisa dijauhi.** Shadow, bat, bomber dan wisp bergerak lebih lambat, musuh reguler tidak lagi menempel ke player. Elite dan charger tetap menekan.
- **Konstanta kecepatan player bersama.** Base speed player ada di satu tempat di tiap build, jadi tuning berikutnya tidak bisa melenceng antara web dan native.

## Penjaga keseimbangan

- Kedua suite tes kini memeriksa tidak ada musuh reguler yang lebih cepat dari 112% base speed player.

## v1.32.0

Lebih sedikit garbage per-frame di renderer web, dirilis sebagai versi 1.32.0.

## Peningkatan

- **Garbage per-frame lebih sedikit (web).** Renderer kini memakai ulang map pelacak musuh dan set scratch serta meng-cache gradient vignette dan tabel lookup bersama, bukan mengalokasikan objek baru tiap frame.

## v1.31.0

Mana ambient, dirilis sebagai versi 1.31.0.

## Fitur baru

- **Mana ambient (web dan native).** Bola mana kini juga muncul sendiri di dekat player sesekali, jadi mana tidak hanya bergantung pada kill.

## v1.30.0

XP ambient, kurva kesulitan yang lebih ramah dan tekstur tanah yang lebih tenang, dirilis sebagai versi 1.30.0.

## Fitur baru

- **XP ambient (web dan native).** Gem, dan sesekali bola mana, kini muncul sendiri di dekat player setiap beberapa detik, jadi naik level tidak lagi hanya bergantung pada kill.

## Peningkatan

- **Kurva kesulitan lebih ramah.** Damage musuh tumbuh 0.05 per menit, bukan 0.08, dan HP musuh tumbuh 0.10, bukan 0.12, jadi gelombang akhir tidak terlalu brutal.
- **Spawn lebih ringan.** Setiap area memunculkan 20% lebih sedikit musuh per detik, layar tetap terbaca.
- **Musuh cepat lebih tenang.** Bat, wisp dan bomber bergerak lebih lambat, lebih mudah dihindari.
- **Awal lebih kuat.** Base HP player naik dari 100 ke 110.
- **Tekstur tanah lebih tenang (web dan native).** Lebih sedikit speckle, titik dan dekorasi dengan kontras lebih rendah, player dan musuh menonjol jelas.

## v1.29.0

Cache render ground dan dua perbaikan render web, dirilis sebagai versi 1.29.0.

## Peningkatan

- **Layer ground ter-cache (web).** Ground prosedural kini digambar sekali ke layer offscreen lalu di-blit tiap frame, bukan menggambar ulang setiap tile, titik dan dekorasi tiap frame. Repaint hanya terjadi saat view keluar dari area cache atau area berganti.
- **HUD chip senjata stabil (web).** Baris chip senjata hanya dibangun ulang saat senjata bertambah, naik level atau berevolusi, bukan tiap frame.

## Perbaikan bug

- **Crash render musuh (web).** Menggambar musuh melempar `spawnScale is not defined`, sehingga canvas arena kosong. Skala pop-in spawn dipulihkan, musuh kembali tampil.
- **Inline style diblokir (web).** Warna dinamis pada chip senjata, kartu pilihan dan baris karakter dipasang sebagai inline style yang diblokir Content Security Policy halaman. Kini dipasang lewat CSSOM, warna tampil dan console bersih.

## v1.28.0

Daur ulang dekor di native, dirilis sebagai versi 1.28.0.

## Peningkatan

- **Dekor didaur ulang (native).** Ubin dekor tanah kini memakai ulang objek pooled dan set scratch saat bergerak, bukan alokasi dan destroy objek tiap frame.

## v1.27.0

Penjaga paritas area dan cache renderer ring ledakan, dirilis sebagai versi 1.27.0.

## Peningkatan

- **Penjaga paritas area.** Tes paritas keseimbangan kini juga mencakup skalar area dan semua spawn band. Data saat ini sama di kedua build.
- **Ring ledakan ter-cache (native).** Efek ring ledakan memakai ulang sprite renderer yang ter-cache, bukan lookup tiap frame.

## v1.26.0

Guncangan layar spawn boss plus tes penjaga paritas keseimbangan, dirilis sebagai versi 1.26.0.

## Peningkatan

- **Guncangan kedatangan boss.** Boss akhir yang mendarat kini mengguncang layar pada kedua build, di bawah banner dan alarmnya.
- **Penjaga paritas keseimbangan.** Tes kini gagal jika angka dasar senjata atau musuh Unity meleset dari data web. Angka saat ini sama di kedua sisi.

## v1.25.0

Cache renderer selesai untuk mine, hazard, dan orb orbit di native, dirilis sebagai versi 1.25.0.

## Peningkatan

- **Cache renderer view selesai (native).** Mine, hazard meteor, dan orb senjata orbit kini juga memakai ulang sprite renderer yang ter-cache, menuntaskan pemotongan lookup per frame.

## v1.24.0

Ghost afterimage saat dash, bunyi koin, dan cache renderer view lebih luas di native, dirilis sebagai versi 1.24.0.

## Peningkatan

- **Ghost dash.** Dash kini meninggalkan siluet afterimage keeper yang memudar pada kedua build.
- **Bunyi koin.** Memungut koin run memainkan blip tinggi pendek di bawah percikannya.
- **Cache renderer view (native).** Proyektil, peluru musuh, gem, mana ball, dan drop kini memakai ulang sprite renderer yang ter-cache seperti musuh sebelumnya.

## v1.23.0

Rendering musuh lebih cepat di native plus penjaga runtime untuk orb senjata dan tanda boss, dirilis sebagai versi 1.23.0.

## Peningkatan

- **Renderer musuh ter-cache (native).** Tampilan musuh dan bayangannya kini memakai ulang sprite renderer yang ter-cache, bukan lookup komponen tiap frame, mengurangi kerja per frame pada wave ramai.

## v1.22.0

Bilah HP musuh di native, dirilis sebagai versi 1.22.0.

## Peningkatan

- **Bilah HP musuh (native).** Musuh yang terluka kini menampilkan bilah HP kecil di atas kepalanya pada Android, menyamai build web. Boss tetap memakai bilah mini merahnya di bawah boss bar utama.

## v1.21.0

Tanda fase pada boss bar, dirilis sebagai versi 1.21.0.

## Peningkatan

- **Tanda fase boss.** Boss bar kini menandai ambang fase 60 dan 30 persen pada kedua build, sehingga perubahan fase terbaca sekilas.

## v1.20.0

Kata UI hardcoded terakhir terlokalisasi: tombol kualitas, label waktu hasil, label mana, dan entri Journal, dirilis sebagai versi 1.20.0.

## Perbaikan bug

- **Label kualitas, waktu, dan mana terlokalisasi.** Tombol kualitas Pengaturan, baris waktu layar hasil, dan label mana HUD kini mengikuti pengaturan bahasa pada kedua build.
- **Entri Journal terlokalisasi.** Entri Journal elite dan boss kini menampilkan nama elite terlokalisasi, bukan id entri mentah.

## v1.19.0

Heading relik Book terlokalisasi di kedua build, dirilis sebagai versi 1.19.0.

## Perbaikan bug

- **Heading relik Book terlokalisasi.** Heading bagian relik di Book tadinya kata Inggris hardcoded di kedua build. Kini mengikuti pengaturan bahasa.

## v1.18.0

Baris kondisi ultimate di Book terlokalisasi, plus koreksi baris relik README, dirilis sebagai versi 1.18.0.

## Perbaikan bug

- **Baris ultimate Book terlokalisasi.** Kondisi ultimate per karakter di Book tadinya hardcoded Inggris di kedua build. Kini mengikuti pengaturan bahasa.
- **Baris relik README.** Baris itu mengklaim synergy set relik yang tidak ada di game. Kedua README kini hanya menyebut reroll sheet dan buang.

## v1.17.0

Pembersihan kecil di balik layar: update partikel lebih stabil dan renderer orb ter-cache di native, dirilis sebagai versi 1.17.0.

## Peningkatan

- **Partikel lebih stabil (web).** Update partikel kini memadatkan di tempat, bukan alokasi array baru tiap frame.
- **Renderer orb ter-cache (native).** Orb orbit senjata memakai ulang sprite renderer yang ter-cache, bukan lookup tiap frame.

## v1.16.0

Fog terlihat selama event fog menit 3, plus perbaikan jumlah pasif di README, dirilis sebagai versi 1.16.0.

## Peningkatan

- **Overlay fog event.** Event fog menit 3 kini secara visual menebalkan fog di arena pada kedua build, sejalan dengan perlambatan spawn dan tembakannya.
- **Jumlah pasif README.** Baris pasif tertulis sepuluh. Game ini punya lima belas pasif, dan kedua README kini menyebut angka yang benar.

## v1.15.0

Perbaikan akurasi README dan tes penjaga tag versi, dirilis sebagai versi 1.15.0.

## Peningkatan

- **Akurasi README.** Jumlah dan daftar senjata, rantai unlock empat area, dan baris penyajian kini sama dengan game yang dirilis dalam kedua bahasa.
- **Penjaga tag versi.** Tes kini gagal jika tag versi menu web meleset lagi dari versi paket.

## v1.14.0

Perbaikan tag versi web yang usang dan percikan pickup koin, dirilis sebagai versi 1.14.0.

## Perbaikan bug

- **Tag versi web.** Footer menu web masih menampilkan v1.7.0. Kini menampilkan versi terkini seperti build Android.

## Peningkatan

- **Percikan koin.** Memungut koin memunculkan percikan emas kecil di pemain pada kedua build.

## v1.13.0

Angka damage tidak lagi menggambar di atas panel, dan chest terbuka dengan ledakan emas, dirilis sebagai versi 1.13.0.

## Perbaikan bug

- **Angka damage tetap di arena.** Teks damage melayang kini bersembunyi saat panel naik level, chest, merchant, atau hasil terbuka.

## Peningkatan

- **Ledakan chest.** Membuka chest memunculkan ledakan emas dan ring di pemain pada kedua build.

## v1.12.0

Percikan portal spawn musuh, debu langkah kaki, dan jejak gem magnet, dirilis sebagai versi 1.12.0.

## Peningkatan

- **Percikan spawn.** Musuh kini muncul dengan ledakan portal ungu kecil, bukan muncul diam-diam.
- **Debu langkah.** Berlari menendang debu kecil di kaki, mengikuti pengaturan kualitas efek.
- **Jejak gem.** Gem yang terbang ke pemain karena magnet meninggalkan jejak sian pendek.

## v1.11.0

Perbaikan tampilan HP negatif, jejak orb senjata, dan percikan heal, dirilis sebagai versi 1.11.0.

## Perbaikan bug

- **HP tidak pernah negatif.** Teks HP kini berhenti di nol pada frame kematian dan di layar hasil.

## Peningkatan

- **Jejak orb senjata.** Orb senjata pengorbit meninggalkan jejak pendek yang memudar sehingga orbit terbaca sebagai ring.
- **Semburan heal.** Heal kini memunculkan semburan percikan hijau di pemain.

## v1.10.0

Bara ledakan, percikan chain lightning, guncangan kematian boss dan elite, dan orb orbit senjata lebih besar, dirilis sebagai versi 1.10.0.

## Peningkatan

- **Bara ledakan.** Ledakan kini melempar partikel bara berwarna elemen di atas kilat ringnya.
- **Percikan chain.** Busur chain lightning memercik di tiap titik loncatan saat menyambar.
- **Guncangan kematian.** Kematian boss dan elite mengguncang layar pada kedua build.
- **Orb orbit lebih besar.** Orb orbit senjata lebih besar dan mengorbit lebih lebar agar mudah terbaca sekilas.

## v1.9.0

Percikan hit elemen, ledakan kematian elite dan boss lebih besar, flash cast dengan suara tembak per elemen, orb senjata pengorbit, mote ambient, dan pengurangan alokasi native, dirilis sebagai versi 1.9.0.

## Peningkatan

- **Percikan hit elemen.** Hit pada musuh terbakar, membeku, basah, atau tersengat kini memercik warna elemen itu, bukan selalu emas.
- **Kematian besar.** Kematian boss dan elite kini meledak lebih besar dan menambah ring gelombang kejut pada kedua build.
- **Umpan balik cast.** Tembakan baru berkedip di mulutnya dan memainkan suara tembak dengan pitch per elemen, menyamai kedua build.
- **Orb orbit senjata.** Satu orb elemen kecil mengorbit pemain per senjata yang dimiliki, lebih besar dan lebih putih saat berevolusi.
- **Mote ambient.** Mote yang melayang pelan memenuhi udara arena, mengikuti pengaturan kualitas efek.
- **Percikan naik level.** Percikan naik bergabung dengan ring naik level.
- **Optimasi native.** Sinkronisasi tampilan dan partikel kini memakai ulang buffer scratch dan renderer ter-cache, bukan alokasi tiap frame.

## v1.8.0

Tint status elemen, jejak proyektil, effect quality Unity terpasang, efek suara lebih kaya, dan penjaga paritas lokalisasi, dirilis sebagai versi 1.8.0.

## Peningkatan

- **Tint status elemen.** Musuh yang terbakar, membeku, dan basah kini menuju warna elemennya pada kedua build.
- **Jejak proyektil.** Amunisi meninggalkan jejak berwarna elemen yang memudar di udara.
- **Toggle kualitas efek (Unity).** Pengaturan kualitas yang sudah ada kini benar-benar menskalakan jumlah partikel dan batasnya, menyamai build web.
- **Efek suara lebih kaya.** Tembakan, hit, dan hurt kini memakai waveform kotak dan noise, bukan hanya nada sinus polos di Unity.
- **Tes paritas lokalisasi.** Tes penjaga baru menjaga kamus Inggris dan Indonesia Unity tetap sinkron tanpa kunci duplikat.

## v1.7.0

Senjata Frost Fan, musuh Necromancer, pasif Greed Orb, relik Glass Cannon, toggle musik, dan ikon Book, dirilis sebagai versi 1.7.0.

## Fitur baru

- **Senjata Frost Fan.** Proyektil es cepat yang membekukan musuh yang ditembusnya.
- **Musuh Necromancer.** Pemanggil jarak jauh yang membangkitkan shadow sambil menembak dari kejauhan.
- **Pasif Greed Orb.** Tiap level menaikkan peluang menemukan koin dari kill.
- **Relik Glass Cannon.** Tukar HP maksimum dengan boost damage besar sesuai grade.

## Peningkatan

- **Toggle musik.** Musik kini bisa dimatikan terpisah dari efek suara di pengaturan.
- **Ikon Book.** Baris senjata dan relik pada Book membawa ikonnya masing-masing.

## v1.6.0

Area Kawah Bara, relik Phoenix Feather, toggle angka damage, label area bos, dan waktu Continue, dirilis sebagai versi 1.6.0.

## Fitur baru

- **Area Kawah Bara.** Area malam keempat dengan tanah basal gelap, skala 1.9, dan final wave 48 musuh.
- **Rantai unlock.** Area kini terbuka berurutan: selesaikan Hutan Senja untuk Reruntuhan Kristal, Reruntuhan untuk Danau Cermin, dan Danau Cermin untuk Kawah Bara.
- **Relik Phoenix Feather.** Hidup kembali sekali dengan separuh HP dan kebal singkat saat run seharusnya berakhir.

## Peningkatan

- **Toggle angka damage.** Angka damage melayang bisa dimatikan di pengaturan pada kedua build.
- **Label area bos.** Bar bos kini menyebut bos areanya di samping label BOSS.
- **Label waktu Continue.** Tombol continue menampilkan sejauh mana run tersimpan bertahan.

## v1.5.0

Banner bos dan elit terverifikasi tes, telegraph charge di Unity, penghitung FPS, tonggak kill, dan cahaya api menu, dirilis sebagai versi 1.5.0.

## Peningkatan

- **Banner bos dan elit terverifikasi.** Tes PlayMode kini menaikkan banner di scene arena dan memeriksa nama elit terlokalisasi, bukan pengenal mentah.
- **Telegraph charge di Unity.** Windup charger dan bos menggambar garis bidik merah menyamai build web.
- **Penghitung FPS.** Bacaan frame-rate kecil duduk di bawah penghitung koin agar performa di HP terlihat sekilas.
- **Banner tonggak kill.** Setiap seratus kill menaikkan banner tengah berisi hitungan tonggak.
- **Cahaya api menu.** Api unggun pada scene menu berdenyut dengan cahaya hangat yang hidup.

## v1.4.0

Banner bos dan elit, denyut chest, dengung ultimate siap, dan nama tampilan elit, dirilis sebagai versi 1.4.0.

## Peningkatan

- **Banner bos dan elit.** Kemunculan bos dan elit kini diumumkan dengan banner tengah yang menyebut arena bos atau nama elitnya.
- **Nama tampilan elit.** Kedatangan elit kini menampilkan nama lokalisasi yang benar seperti Ksatria Abu dan Penyihir Kabut, bukan pengenal mentah.
- **Dengung ultimate siap.** Klik pickup lembut berbunyi saat meter ultimate penuh.
- **Denyut cahaya chest.** Drop chest dan harta kini berdenyut dengan cahaya hangat agar mudah terlihat dalam gelap.

## v1.3.0

Siluet musuh khas, dekorasi kristal, ikon penghitung HUD, dengung dash siap, dan potret panel, dirilis sebagai versi 1.3.0.

## Peningkatan

- **Siluet musuh khas.** Penerbang bersayap mendapat telinga runcing, pemanah mendapat busur tudung, dan brute bertanduk besar menumbuhkan duri kepala berbatu.
- **Dekorasi kristal.** Rumpun kristal cyan bergabung dalam scatter arena di samping batu, bunga bercahaya, dan tiang lentera.
- **Ikon penghitung HUD.** Penghitung kill dan koin mendapat ikon tengkorak dan koin kecil di samping teksnya.
- **Dengung dash siap.** Klik lembut berbunyi saat dash selesai cooldown.
- **Potret panel.** Layar jeda dan hasil menampilkan potret pahlawanmu, judul hasil kini menuju sesuai menang atau kalah, dan barang merchant membawa ikon.
- **Posisi ulang trio menu.** Trio api unggun meringkuk terlihat penuh di kiri bawah, bersih dari kartu menu.

## v1.2.0

Stickman lebih tajam, varian elit bermahkota, tiang lentera, label bos, dan ring level up, dirilis sebagai versi 1.2.0.

## Peningkatan

- **Stickman resolusi lebih tinggi.** Kanvas figur membesar dari 32 ke 48 piksel pada ukuran dunia yang sama, sehingga anggota badan dan aksesori tetap tajam di HP.
- **Figur berpakaian dan berjubah.** Stickman mendapat isian pakaian badan, bantalan bahu pada figur besar, dan jubah untuk elit bermahkota serta bos.
- **Varian elit bermahkota.** Elite charger, summoner, tank, dan bat queen kini punya sprite bermahkota sendiri, bukan sekadar bentuk dasar yang diperbesar.
- **Dekorasi tiang lentera.** Tiang lampu hangat bergabung dengan batu dan bunga bercahaya dalam scatter arena di kedua build.
- **Label bos dan tint kartu.** Bar bos mendapat label BOSS, kartu upgrade menuju warna elemennya, angka damage crit tampil lebih besar, dan trio menu meringkuk terlihat penuh di samping api.
- **Ring level up.** Naik level memancarkan ring cahaya mengembang di sekitar pemain pada kedua build.

## v1.1.0

Poles visual dan antarmuka: stickman lebih kaya, ikon menu dan panel, ikon senjata HUD, dan dekorasi tanah bervariasi, dirilis sebagai versi 1.1.0.

## Peningkatan

- **Stickman lebih kaya.** Isian pakaian, bantalan bahu pada figur besar, dan jubah untuk figur bermahkota di kedua build.
- **Tombol menu berikon.** Aksi menu utama membawa ikon piksel, baris area membawa thumbnail lanskap, dan baris karakter membawa potret stickman.
- **Ikon senjata HUD.** Senjata yang dimiliki menampilkan ikon elemen di samping teks ringkasan, dibangun ulang hanya saat loadout berubah.
- **Dekorasi tanah bervariasi.** Rumpun rumput ditemani batu dan bunga bercahaya yang tersebar dengan hash deterministik yang sama.
- **Ikon relik.** Pilihan relik kini membawa ikon per relik di kedua build.
- **Outline teks damage.** Angka damage mendapat outline gelap agar terbaca di atas efek terang.
- **Ledakan kematian elit dan bos.** Kill elit dan bos kini memancarkan ring ledakan besar selain loot.

## v1.0.0

Musuh splitter, senjata boomerang, pasif crit, relik jiwa, area ketiga, presentasi stickman, menu scene, dan perbaikan bug, dirilis sebagai versi 1.0.0.

## Fitur baru

- **Musuh Splitter.** Golem yang membelah menjadi dua shadow saat mati, diantrekan dengan aman di akhir frame pada kedua build.
- **Bumerang Gale.** Senjata angin yang terbang keluar, berbalik ke pemain, dan mengenai musuh di kedua arah perjalanan.
- **Pasif Jimat Crit.** Tiap level menambah 0.15 ke pengali damage crit di atas basis 1.8.
- **Relik Sifon Jiwa.** Setiap kill memulihkan HP sebesar skala grade relik.
- **Area Danau Cermin.** Area malam ketiga dengan tanah teal, spawn splitter lebih awal, dan final wave 42 musuh pada skala 1.55.
- **Presentasi stickman.** Karakter, musuh, dan bos kini stickman genderless hasil gambar kode dengan animasi jalan, aksesori kelas, dan siluet musuh yang khas di kedua build.
- **Menu scene.** Menu utama kini adegan api unggun malam dengan bukit berlapis, bulan, bintang, dan tiga pahlawan mengelilingi api.
- **Efek skill terbaca.** Proyektil berbentuk per elemen, chain lightning menggambar sambarannya, ledakan menampilkan ring mengembang, dan kartu upgrade membawa ikon.

## Peningkatan

- **Toggle guncangan layar.** Guncangan kamera kini bisa dimatikan di pengaturan pada kedua build.
- **Detak jantung HP rendah.** Di bawah 25 persen HP, ketukan ganda lembut berdenyut kira-kira sekali per detik.
- **Spawn tertunda.** Summon milik summoner dan final wave bos kini spawn lewat antrean akhir frame, bukan di tengah iterasi.

## Perbaikan bug

- **Risiko crash spawn di tengah iterasi (Unity).** Spawn musuh saat mengiterasi daftar musuh bisa melempar error saat summoner tick dan kematian bos; spawn kini diantrekan dan diproses setelah update sistem.
- **Loop buka chest tanpa akhir.** Drop chest yang dibuka tidak pernah terhapus, jadi sheet relik membuka terus dan run tidak bisa lanjut; drop kini terkonsumsi saat dibuka.
- **Dash sentuh terabaikan.** Flag dash sentuh terhapus setiap frame sebelum dipakai, dan dash saat diam kini melesat ke arah hadap.
- **Tanah tersendat mengikuti kamera.** Quad tanah melompat dalam langkah besar di belakang kamera; kini mengikuti terus dengan offset tekstur terkunci dunia.
- **Meter tombol ultimate.** Tombol ultimate kini menampilkan persentase dan hanya aktif saat meter penuh di kedua build.

## v0.8.0

Bentuk musuh dan senjata baru, guncangan layar, umpan balik hit, jeda otomatis, dan backup save, dirilis sebagai versi 0.8.0.

## Fitur baru

- **Musuh Wisp.** Penerbang cepat yang meliuk melewati gerombolan dan mengabaikan steering separasi.
- **Mortir Komet.** Senjata api yang melontarkan cangkang peledak ke kerumunan sasaran dengan damage area.
- **Pasif Orb Kebijaksanaan.** Tiap level menambah bonus pengalaman 8 persen dari semua sumber.
- **Relik Frost Ward.** Hit kontak membuat musuh di sekitar pemain melambat sesaat.

## Peningkatan

- **Guncangan layar.** Ledakan, detonasi bomber, dan damage yang diterima mengguncang kamera sesaat di kedua build.
- **Suara hit.** Angka damage kini memicu tick hit ter-throttle di build web dan Unity.
- **Jeda otomatis.** Menyembunyikan tab atau men-background-kan app membuka layar jeda, bukan membiarkan run lanjut tanpa pengawasan.
- **Backup save.** Setiap persist menyimpan save valid sebelumnya sebagai cadangan bila file utama rusak.

## v0.7.0

Jenis musuh baru, steering separasi, malam harian, dan kenyamanan mobile, dirilis sebagai versi 0.7.0.

## Fitur baru

- **Bomber, brute, dan spitter.** Laba-laba bunuh diri yang sudah dirilis bergabung dengan brute berarmor dan spitter jarak jauh yang meninggalkan genangan racun di kedua build.
- **Malam Harian.** Mode run ber-seed tanggal di menu utama, identik untuk semua pemain di hari yang sama.
- **Steering separasi.** Musuh saling mendorong menjauh lewat grid spasial sehingga gerombolan berhenti menumpuk di satu titik.

## Peningkatan

- **Haptik.** Damage memicu getaran perangkat singkat bila pengaturan getaran baru aktif.
- **Skala teks yang diterapkan.** Pengaturan ukuran teks kini menskala kanvas Unity secara langsung, bukan hanya menyimpan nilai.
- **Tekstur tanah.** Tanah value noise tileable menggantikan komposit polos, menghilangkan jahitan pengulangan yang terlihat.

## Perbaikan bug

- **Kunci lokalisasi duplikat.** String Malam Harian dan getaran masuk ke kamus yang salah dan membuat startup crash dengan error kunci duplikat.
- **Skala quad tanah.** Quad tanah diskala terlalu besar, sehingga satu pengulangan tekstur memenuhi seperlima layar sebagai blok kasar.

## v0.6.0

Musuh bomber, serangan charge bos, ultimate karakter, dan pooling presentasi, dirilis sebagai versi 0.6.0.

## Fitur baru

- **Musuh bomber.** Laba-laba cepat yang berkelip sumbunya di dekat pemain lalu meledak dengan damage area ke kedua sisi.
- **Charge bos.** Dari fase 2 bos memberi telegraph lalu melesat melintasi arena di antara pola peluru.
- **Ultimate karakter.** Lira memulihkan HP saat ultimate, Brann mendapat kebal tiga detik plus pulih kecil, dan Sefa mendapat refund sebagian meter.

## Peningkatan

- **Pooling view.** View musuh, proyektil, permata, dan drop didaur ulang alih-alih dibuat dan dihancurkan, mengurangi churn alokasi runtime di mobile.
- **Transisi dan umpan balik hurt.** Fade masuk scene di menu dan arena, plus kilat vignette merah saat terkena damage dan denyut HP rendah.
- **Tanah prosedural.** Tanah Unity kini patch tanah bertekstur hasil generate dengan tint malam alih-alih tile warna polos.

## Perbaikan bug

- **Null reference fade.** Overlay fade scene dibangun dari pencarian komponen teks yang menghasilkan null dan menggagalkan pembangunan layar.
- **Flag bundle bocor (build tool).** Flag app bundle kini direset di setiap run build sehingga build APK tidak lagi keluar dengan layout bundle.

## v0.5.0

Rombakan visual dan poles mobile dengan runtime terverifikasi emulator, dirilis sebagai versi 0.5.0.

## Peningkatan

- **Tanah terbaca.** Tekstur lantai komposit CC0 dengan tint malam menggantikan lantai satu warna polos di kedua build.
- **Musuh beranimasi.** Sheet siklus jalan CC0 untuk shadow, golem, charger, dan kapten bos, dipilih mengikuti arah gerak.
- **Pijakan scene.** Bayangan blob, dekorasi rumput terhash, glow lentera halus, vignette, dan bar HP bos di HUD.
- **Tata letak mobile.** Skala kanvas tinggi konstan, target sentuh lebih besar, dan hint kontrol sentuh pertama di perangkat sentuh.
- **Bukti runtime.** Tes asap PlayMode memuat kedua scene dan klik sampai ke arena, dan APK dipasang serta discreenshot di emulator selama pengembangan.

## Perbaikan bug

- **Crash tekstur arena.** Tekstur lantai tidak readable untuk komposit sehingga startup arena gagal. Importer kini menandai lantai sebagai readable dan builder jatuh aman ke fallback.
- **Flag bundle bocor.** Build tool Android kini mereset flag app bundle di setiap run, sehingga build APK tidak lagi keluar dengan layout bundle.

## v0.4.0

Perbaikan dan poles sentuh mobile-first di kedua build, dirilis sebagai versi 0.4.0.

## Peningkatan

- **Input sentuh berfungsi.** Modul UI Unity kini membawa action asset hasil bangun program untuk mouse dan touchscreen, dan proyek memakai kedua sistem input, sehingga setiap tombol menu dan kontrol sentuh merespons di perangkat.
- **Tata letak mobile.** Skala kanvas tinggi konstan, tombol menu dan sentuh lebih besar, dan teks HUD lebih besar untuk ponsel lanskap.
- **Hint sentuh dulu.** Menu menjelaskan kontrol sentuh di perangkat sentuh dan hanya menyebut tombol keyboard bila keyboard memang ada.
- **Pijakan scene.** Bayangan blob di bawah karakter dan musuh, dekorasi rumput terhash di tanah, dan bar HP bos di HUD.

## Perbaikan bug

- **Menu tidak bisa dipencet.** Tombol tergambar tetapi tidak pernah menerima event pointer karena handler input tersetel hanya ke sistem lama dan modul UI tidak punya action yang terpasang.
- **Kunci lokalisasi ganda.** Kunci hint sentuh terinsert dua kali ke kamus Inggris, yang membuat seluruh tabel lokalisasi gagal diinisialisasi.

## v0.3.0

Perluasan konten, peralatan keseimbangan, dan tes runtime, dirilis sebagai versi 0.3.0.

## Fitur baru

- **Enam senjata baru.** Panah Pasang, Orbit Badai, Rantai Batu, Aura Gale, Rantai Fajar, dan Ranjau Bara bergabung di web dan Unity.
- **Pasif dan relik baru.** Pasif Batu Kritis dan Piala Darah, plus relik Lonjakan XP, Pelat Zirah, Gema Dash, dan Lentera Jiwa, semuanya terhubung di kedua simulasi.
- **Pipeline CSV keseimbangan.** Musuh, senjata, dan pasif diimpor dari spreadsheet CSV ke database Unity saat setup, dijaga validator yang menggagalkan build bila ada referensi putus.
- **Tes runtime.** Tes PlayMode memuat scene menu dan arena lalu menjalankan frame sungguhan, menangkap error pembangunan scene sebelum sampai ke perangkat.
- **Tes tekanan.** Run simulasi headless menguji batas 300 musuh selama satu menit penuh.

## v0.2.0

Sprite sheet CC0 beranimasi dan tuntasan sistem di web dan Unity, dirilis sebagai versi 0.2.0.

Port Android native dari game yang sama, dibangun dengan Unity 6.3 dan dilampirkan ke rilis v0.1.0 sebagai aset. Sistem yang dituntaskan: semua efek relik, hadiah peti Kurnia Fajar, bookmark fusi, pembelian jalur class, serangan elemen hibrida penuh, kartu modifier senjata dengan bounce, peristiwa kabut dan hujan meteor, grid spasial untuk query musuh, musik hasil synth, pipeline URP dengan Pixel Perfect Camera di build Unity.

## Fitur baru

- **APK Android.** Build ARM64 IL2CPP (package `com.nekonaru.nocxur`, API minimum 25) dari port Unity di `unity/`.
- **Tes EditMode Unity.** Dua puluh dua tes C# yang mencerminkan suite simulasi web, semuanya lulus.
- **Musuh beranimasi.** Siklus jalan CC0 Undead Pirate untuk shadow, golem, charger, dan kapten bos, dipilih mengikuti arah gerak.
- **Sistem yang dituntaskan.** Semua efek relik, Kurnia Fajar, bookmark fusi, pembelian jalur class, serangan elemen hibrida penuh, kartu modifier, peristiwa kabut dan meteor, query grid spasial, musik hasil synth, pipeline URP, dan Pixel Perfect Camera.

## v0.1.0

Rilis pertama yang bisa dimainkan: satu malam sepuluh menit yang lengkap dengan combat elemen, fusi, relik, dan research permanen, sepenuhnya offline di browser.

## Fitur baru

- **Run malam.** Run lanskap sekitar sepuluh menit dengan permata XP, mana ball, kartu naik level, dan batas fajar.
- **Senjata elemen.** Enam senjata dari api, air, tanah, petir, dan cahaya, dengan pasif, evolusi, dan delapan fusi.
- **Elit dan bos akhir.** Empat elit terjadwal dan bos tiga fase yang menjaga final wave.
- **Area.** Hutan Senja saat rilis, Reruntuhan Kristal setelah clear pertama, dan mode infinite di area yang sudah clear.
- **Progresi meta.** Koin, pohon research 40 node, poin class, tiga karakter, percobaan, sheet relik, Book, dan Journal.
- **Save offline.** Save lokal berversi dengan checksum dan restore point di tengah run.

## Peningkatan

- **Seni hasil generate.** Semua sprite digambar oleh kode di repo ini, tanpa aset seni biner.
- **Nol dependensi.** Game berjalan dari module biasa dengan server lokal bawaan.

## Perbaikan bug

- **Rilis awal.** Belum ada riwayat perbaikan bug.
