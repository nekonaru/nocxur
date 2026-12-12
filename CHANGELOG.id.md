# Catatan Perubahan

## Unreleased

Port Android native dari game yang sama, dibangun dengan Unity 6.3 dan dilampirkan ke rilis v0.1.0 sebagai aset. Sistem yang dituntaskan: semua efek relik, hadiah peti Kurnia Fajar, bookmark fusi, pembelian jalur class, serangan elemen hibrida penuh, kartu modifier senjata dengan bounce, peristiwa kabut dan hujan meteor, grid spasial untuk query musuh, musik hasil synth, pipeline URP dengan Pixel Perfect Camera di build Unity.

## Fitur baru

- **APK Android.** Build ARM64 IL2CPP (package `com.nekonaru.nocxur`, API minimum 25) dari port Unity di `unity/`.
- **Tes EditMode Unity.** Dua belas tes C# yang mencerminkan suite simulasi web, semuanya lulus.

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
