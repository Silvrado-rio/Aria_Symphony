# Pemeriksaan prototipe Aria Symphony

Tanggal: 30 November 2026. Lingkungan: Unity 6000.6.11f1, Windows, URP 17.6, Unity Pipeline 1.0.1.

## Aturan deterministik

`AgentScripts/VerifyRhythmRules.cs` menjalankan **35 pemeriksaan**, seluruhnya lulus. Cakupan: bobot poin, EX/SSS, batas A/B/C/D, persentase Miss pecahan, combo, kecepatan setelah satu atau dua Miss, aktivasi dan durasi boost, peningkatan Judgment Up satu tingkat, Encore yang dapat diisi ulang, toleransi Rhythm Assist, pencegahan poin ganda, arah dan posisi panah, kontribusi panah pada skor/combo/kecepatan, serta penolakan tujuan panah yang mustahil.

`Tools/verify_charts.py` lulus untuk kedua chart. Seluruh not sebelum detik 20 berada di tengah. Normal memiliki 14 panah dan 2 perpindahan bebas, dengan jarak antarpindah minimal 12,9 detik; Hard memiliki 19 panah dan 2 perpindahan bebas, dengan jarak minimal 9,9 detik. Tujuan setiap panah sesuai satu langkah dari jalur sebelumnya.

## Playthrough terbaru dengan not panah

Chart Normal versi jalur panjang dijalankan sampai akhir lagu menggunakan Rhythm Assist. Driver memanggil `Move` untuk panah dan `PressNote` untuk not J/K, serta mengarahkan dua perpindahan bebas menjelang not pada jalur baru. Ini pengujian input lewat metode permainan di Editor, bukan input keyboard fisik atau permainan manusia.

| Ukuran | Hasil |
| --- | ---: |
| Total / not dinilai | 363 / 363 |
| Perfect | 363 |
| Good / Hit / Miss | 0 / 0 / 0 |
| Panah manual berhasil | 14 / 14 |
| Poin | 36.300 |
| Rank | EX |
| Max combo | 363 |

Pada setiap panah, driver terlebih dahulu mencoba J/K dan memeriksa skor tetap; kemudian A/D mengambil panah dan jalur pesawat sama dengan tujuan. Seluruh pemeriksaan lulus. Laporan mentah: `Docs/Validation-Playthrough.json`. Rhythm Assist bersifat pasif, sehingga `sawBoost` dan `sawReturnToManual` pada laporan ini memang bernilai false. Auto-note diperiksa secara terpisah.

## Playthrough awal sebelum perubahan panah

Chart Normal dimainkan sampai lagu selesai melalui `AgentScripts/Playthrough.cs`. Penggerak pengujian memanggil metode perpindahan dan input not yang sama dengan jalur keyboard permainan; ini bukan rekaman pemain manusia atau pengujian input perangkat keras.

| Ukuran | Hasil |
| --- | ---: |
| Total not | 363 |
| Not dinilai | 363 |
| Perfect | 361 |
| Good | 1 |
| Hit | 1 |
| Miss | 0 |
| Poin | 36.210 |
| Rank | SSS |
| Max combo | 363 |

Auto-note teramati aktif dan berakhir kembali ke manual. Poin sesuai `361 x 100 + 1 x 70 + 1 x 40`. Hasil SSS sesuai aturan tanpa Miss dan tidak seluruhnya Perfect. Pemeriksaan ini dilakukan pada susunan jalur awal; hasil versi panah dicatat terpisah di bawah.

## Pemeriksaan runtime tambahan

- Unity player loop terverifikasi terus bertambah melalui `job wait` pada `Time.frameCount`.
- Saat pause, posisi lagu tetap 172,711333 detik dan sisa Auto-note tetap 1,253333 detik pada dua pembacaan yang terpisah. Posisi AudioSource juga tetap. Resume melanjutkan permainan dan pitch audio tetap 1.
- Pengaturan volume musik mengubah volume AudioSource ke nol dan dapat dikembalikan.
- Tombol **Ulang Lagu** pada hasil akhir memulai sesi baru dengan skor dan jumlah not dinilai kembali nol.
- `AgentScripts/VerifyRuntimeSkills.cs` memeriksa pengambilan not terlambat dengan Rhythm Assist, perpindahan tanpa not arah, penyelamatan Encore pertama, dan Miss berikutnya selama cooldown. Semuanya lulus.
- Pemeriksaan runtime Rhythm Assist/perpindahan bebas/Encore diulang setelah perubahan panah dan tetap lulus.
- `AgentScripts/VerifyAutoArrow.cs` mengambil intro melalui metode input biasa, kemudian sengaja tidak menekan panah pertama saat Auto-note aktif. Panah tetap Perfect dan pesawat tetap di tengah. Hasil: lulus; laporan mentah disalin ke `Docs/Validation-AutoArrow.txt`.
- HUD, menu, jeda, dan hasil akhir diperiksa dari tangkapan Game View 1600 x 900.
- Chart Hard dijalankan pada pilot Judgment Up; aktivasi dengan durasi 20 detik teramati di runtime. Ini pemeriksaan parsial Hard, bukan playthrough kedua sampai akhir.

## Review visual

Penilaian berikut adalah review internal prototipe dengan skala 1 sampai 5, bukan hasil penilaian pemain. Perbaikan mencakup kontras not dan jalur, pembatasan bloom, normal pesawat, penanda pilot terpilih, serta layout yang tidak terpotong pada Game View.

Palette discipline: 3/5 — warna navy, cyan, violet, dan gold konsisten pada lingkungan dan antarmuka.

Style uniformity: 3/5 — pesawat dan lintasan memakai bentuk sederhana bertema orbital; ilustrasi karakter memakai aset proyek yang sama.

Lighting depth: 3/5 — key hangat, rim cyan, planet, dan latar gelap membedakan lapisan kedalaman.

Silhouette: 3/5 — sayap menyapu dan dua jejak mesin terbaca sebagai pesawat; model masih merupakan geometri prototipe.

UI intentionality: 4/5 — menu pilot, indikator terpilih, HUD, jeda, dan hasil memiliki hierarki serta warna yang sama.

Feedback visibility: 3/5 — hasil penilaian, lingkaran benturan, combo, energi, serta zoom boost memberi respons yang terlihat.

Tangkapan yang diperiksa berada di `Temp/UIReview`: `menu-final.png`, `gameplay-polish.png`, `feedback-final.png`, `pause-final.png`, `results-final.png`, dan `aircraft-final.png`. Setelah perubahan jalur, `arrow-gameplay.png` menunjukkan panah kuning di jalur tengah serta not biasa berikutnya pada jalur kiri. Tangkapan tersebut disalin ke `Docs/Screenshots/Gameplay.png`. Direktori Temp tidak masuk Git.

## Batas bukti

Status versi panah: siap untuk playtest lokal dengan batasan di bawah. Build, chart, aturan, satu lagu penuh Normal, serta perilaku panah Auto-note diperiksa. Hard mendapat pemeriksaan struktur chart dan pemeriksaan runtime parsial; belum menjalani playthrough penuh kedua.

Chart berasal dari estimasi audio dan pola jalur prototipe. Kecocokan musikal setiap not dan kenyamanan bermain manusia belum dinyatakan selesai. Nilai skill, jendela timing, serta offset perangkat masih memerlukan playtest pengguna. Pengujian satu lagu penuh tidak membuktikan semua kemungkinan input atau keseimbangan antar karakter.

Tidak ada pembuktian performa lintas perangkat atau multiplayer. Runtime memakai gain volume AudioSource langsung; belum ada aset AudioMixer. Kamera mengikuti kebutuhan lintasan ritme dan zoom boost tanpa menambah paket Cinemachine. Layanan akun, cloud save, dan leaderboard berada di luar lingkup PRD.

## Build Windows

- Target: `StandaloneWindows64`.
- Hasil BuildReport: **Succeeded**, **0 error**.
- Output: `Builds/AriaSymphony/AriaSymphony.exe`; berkas executable terverifikasi ada dan berukuran 667.136 byte.
- Build terbaru setelah perubahan panah: `build_5e5a00149c66`, Succeeded, 0 error, selesai dalam sekitar 35,5 detik. Ringkasan: `Docs/Validation-Build.json`.
- Ukuran total build terbaru yang dilaporkan Unity: 143.449.267 byte, termasuk data dan dependensi pendamping. Assembly permainan diperbarui pada build ini.
- Build pertama memerlukan sekitar 9 menit 18 detik, termasuk kompilasi shader paket bawaan; build terbaru memanfaatkan cache Unity.
- Build melaporkan **509 warning shader** dari paket `com.unity.ai.inference` yang sudah terpasang sebelum implementasi: ConvGeneric 460, Hidden/Sentis/ScatterND 18, ConvTranspose 12, SliceSet 8, GridSample 5, ScatterElements 4, dan Pad 2. Tidak ada warning tersebut yang berasal dari shader Aria. Paket bawaan tidak dihapus atau diubah untuk menyembunyikan warning.
- Executable terbaru dijalankan singkat dalam batch mode tersembunyi. Proses tetap hidup/responsif dan log startup tidak memuat exception atau kegagalan pemuatan aset yang terdeteksi. Ada pesan D3D12 `failed to query info queue interface (0x80004002)`; inisialisasi renderer dan engine tetap berlanjut. Ini pemeriksaan startup native, bukan playthrough native dengan perangkat input manusia.
- Console akhir Editor: tidak ada error atau kegagalan kompilasi; 64 entri warning terlihat setelah build. BuildReport lengkap mencatat 509 warning, seluruhnya berasal dari Sentis/ConvGeneric pada paket AI Inference yang sudah terpasang. Warning tidak dihapus atau disembunyikan.

## Perubahan dan kondisi akhir

Scene utama, skrip, shader, material, data chart, musik, dan ilustrasi berada di `Assets/Aria` dan `Assets/Scenes/AriaSymphony.unity`. TMP Essential Resources diimpor untuk font dan UI. Tidak ada paket runtime baru yang ditambahkan.

`EditorBuildSettings` diatur ke scene permainan. `ProjectSettings` menyimpan nama produk, ukuran awal 1600 x 900, mode jendela, dan dukungan resize. Unity juga menyimpan normalisasi GraphicsSettings/URP, prefilter shader untuk build, serta status UnityConnectSettings selama proses Editor/build; kode permainan tidak menambahkan login layanan.

Unity dikembalikan ke Edit Mode, override Run In Background dilepas, dan auto-tick pengujian dimatikan. Player verifikasi ditutup. Game View disiapkan pada 1600 x 900. Perubahan tetap lokal di cabang `feature/first-playable`; tidak ada push atau PR yang dibuat.
