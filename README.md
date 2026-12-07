# Aria Symphony

Game ritme penerbangan untuk Windows yang dibuat dengan Unity 6000.6.11f1 dan Universal Render Pipeline. Pilih satu pilot, arahkan pesawat ke posisi not, lalu tekan tombol yang sesuai ketika not mencapai lingkaran timing di depan pesawat. Musik tetap pada tempo aslinya ketika kecepatan penerbangan meningkat.

![Gameplay Aria Symphony](Docs/Screenshots/ThreeSongs.png)

## Menjalankan di Unity

1. Buka proyek ini melalui Unity Hub menggunakan Unity 6000.6.11f1.
2. Buka `Assets/Scenes/AriaSymphony.unity`.
3. Tekan Play, pilih piringan lagu, pilih Normal atau Hard, lalu pilih pilot melalui **Pilih Pilot**. Klik **Mulai Terbang**.
4. Gunakan tampilan Game berasio 16:9. Antarmuka juga menyesuaikan ukuran lain tanpa memotong area menu.

## Kontrol

| Tombol | Fungsi |
| --- | --- |
| A / panah kiri | Ambil not panah kiri dan pindah ke kiri; tetap dapat dipakai untuk perpindahan bebas |
| D / panah kanan | Ambil not panah kanan dan pindah ke kanan; tetap dapat dipakai untuk perpindahan bebas |
| J | Ambil not hijau |
| K | Ambil not biru |
| Spasi | Garis pendek: tekan sekali. Pita panjang: tekan saat kepalanya tiba lalu tahan sampai ekornya lewat, dari jalur mana pun |
| Escape | Jeda / lanjutkan |

Mulai di jalur tengah selama 20 detik pertama. Ketika not panah kuning mencapai pesawat, tekan A atau D sesuai arahnya. Pesawat berpindah, kemudian not J/K berikutnya berada di jalur tersebut sampai pergantian berikutnya. Panah ditampilkan di jalur asal dan tetap mendapat penilaian timing, skor, combo, serta energi. J/K tidak mengambil not panah.

Perpindahan bebas tetap tersedia. Chart hanya meminta perpindahan tanpa panah pada sebagian kecil bagian. Pada permainan manual, pesawat perlu berada dekat posisi not J/K. Penekanan tombol tambahan yang tidak mengenai not tidak memberikan poin. Selama Auto-note, pemain boleh tetap menggerakkan pesawat dan menekan tombol tanpa penilaian ganda. Panah yang diambil otomatis tidak memindahkan pesawat; pemain tetap memakai A/D untuk mengarahkannya.

J memakai not tegak berbentuk pick hijau dengan ujung ke bawah; K memakai pick biru dengan ujung ke atas. Keduanya memiliki ikon musik. Not Spasi berupa satu garis kuning yang membentang di ketiga jalur. J/K dan A/D tidak mengambil not Spasi; Spasi tidak mengambil not J/K. Petunjuk besar tersusun vertikal: kiri A/J/Spasi, kanan D/K/Spasi. Kedua gambar Spasi merupakan petunjuk untuk tombol yang sama, bukan dua not berbeda.

## Menjalankan build Windows

Build lokal berada di `Builds/AriaSymphony/AriaSymphony.exe`. Buka berkas tersebut untuk bermain tanpa Unity Editor. Pertahankan seluruh isi folder `AriaSymphony`, termasuk folder data dan DLL pendamping, ketika memindahkan build ke komputer lain. Tutup permainan melalui tombol jendela atau Alt+F4.

Paket Windows terbaru dengan menu piringan, pick tegak, Spasi tahan, dan chart berfrasa tersedia di `Builds/AriaSymphony-Windows-Release-2026-12-07.zip`. Ekstrak seluruh ZIP, lalu jalankan executable di dalam folder `AriaSymphony`.

## Menjalankan build Linux

Paket Linux terbaru tersedia secara lokal di `Builds/AriaSymphony-Linux-Release-2026-12-07.zip`. Ekstrak seluruh ZIP, buka terminal di folder `AriaSymphony-Linux`, lalu jalankan:

```bash
chmod +x AriaSymphony.x86_64
./AriaSymphony.x86_64
```

Pertahankan `AriaSymphony_Data`, `UnityPlayer.so` dan library pendamping di samping executable. Paket ini untuk desktop Linux x86_64. Ubuntu 22.04/24.04 dan driver grafis yang sesuai menjadi acuan [persyaratan Unity 6](https://docs.unity3d.com/6000.0/Documentation/Manual/system-requirements.html). Rincian build dan batas pengujian ada di `Docs/Validation-LinuxRelease.json`.

## Tampilan dan efek gameplay

- Pesawat keramik dengan sayap berdimensi, rumah mesin, aileron bergerak, kemiringan saat berpindah, dan jejak ion berpartikel.
- Lintasan bercahaya dengan panel, beacon, gerbang orbital, nebula, serta planet bertekstur prosedural dan atmosfer.
- Satu lingkaran putih mendatar di bawah-depan pesawat selalu mengikuti pergeserannya. Kamera lebih tinggi agar lingkaran terlihat melewati hidung pesawat. Not tegak tiba di atas bidang lingkaran pada waktu ketukan, termasuk saat kecepatan berubah; garis Spasi berada mendatar dan melintasi pusat lingkaran yang sama.
- Not J/K lebih besar, memiliki ikon musik, halo pendekatan dan jejak cahaya. Lingkaran tetap di lintasan dan garis putih melintang sudah dihapus. Garis Spasi dinilai sekali dan memberi percikan di depan posisi pesawat.
- Hit, Good, dan Perfect memunculkan satu percikan kuning tipis dan singkat sebagai reward; Miss memakai percikan dan warna rose di tepi layar. Efek hit tidak menambah lingkaran lain pada patokan timing.
- Auto-note memakai orbit cyan, jejak mesin lebih panjang, efek kecepatan di tepi layar, dan zoom kamera. Judgment Up memakai orbit violet; Rhythm Assist memakai orbit mint yang lebih tenang; Encore memberi ledakan violet dan pengumuman ketika menyelamatkan not.
- HUD menampilkan pengumuman skill, milestone setiap 25 combo, animasi combo, waktu lagu, transisi layar, dan animasi skor pada hasil akhir.

Dashboard menampilkan tiga piringan berputar dengan sampul yang diberikan pengguna. Pilih piringan, atau gunakan tombol kiri/kanan pada detail lagu. Judul, gambar, durasi, HUD, pause dan hasil mengikuti lagu terpilih; rekor tersimpan terpisah per lagu/kesulitan. Detail lagu menampilkan kesulitan, jumlah not, serta rekor lokal; pemilihan pilot memakai empat kartu. Pause menampilkan detail lagu, waktu, serta pilot dan skill, dengan tombol kembali, ulang, dan lanjutkan.

Halaman koleksi memutar instrumental **Magic Space**. Detail lagu memutar cuplikan 25 detik dari lagu yang dipilih; memilih kesulitan atau pilot tidak mengulang cuplikan. Mulai Terbang selalu memulai lagu dari awal. Hit/Good/Perfect memberi bunyi chime pendek 120 ms. Volume musik menu/preview mengikuti pengaturan Musik, sedangkan bunyi hit mengikuti Efek. Sumber audio CC0 tercatat di `Docs/AudioCredits.md`; alur dan pengujiannya ada di `Docs/MenuAudio.md`.

Tombol informasi **i** berbentuk bulat. Panelnya berisi petunjuk kontrol, nama dan NIM ketiga pembuat, serta disclaimer **Dalam pembuatan game ini dibantu dengan AI**. Lihat `Docs/AboutCredits.md`.

Efek dan Spasi tahan mengikuti pause dan dibersihkan ketika ulang lagu atau kembali ke menu. Pembaruan terbaru mengurangi kepadatan chart dan menambahkan pasangan not setengah ketukan; tempo audio, aturan skor, dan parameter skill tetap. Detail menu/tahan ada di `Docs/OrbitalMenuHolds.md`, dan tambahan lagu/percikan ada di `Docs/SongLibrary.md`. Detail pemeriksaan visual lama ada di `Docs/VisualPolish.md`, perubahan kontrol di `Docs/NoteControls.md`, serta koreksi lingkaran dan kamera terbaru di `Docs/FollowingTarget.md`.

## Pilot dan skill

Nama pilot merupakan nama sementara untuk prototipe. Setiap pilot memiliki satu kemampuan.

| Pilot | Skill | Efek |
| --- | --- | --- |
| Aria | Auto-note | Semua not di semua jalur otomatis Perfect selama 10 detik; pesawat tidak bergerak otomatis. Kamera zoom out dan penerbangan mendapat tambahan kecepatan sementara. |
| Kael | Judgment Up | Selama 20 detik, Hit menjadi Good dan Good menjadi Perfect; Miss tetap Miss. |
| Lyra | Rhythm Assist | Memperlebar toleransi Hit/Good sepanjang lagu; toleransi Perfect tetap. |
| Nova | Encore | Menyelamatkan satu calon Miss menjadi Hit; siap kembali setelah 10 detik permainan. |

Skill aktif terpicu otomatis saat energi penuh. Setiap Hit, Good, atau Perfect mengisi energi dengan nilai yang sama. Energi tidak diisi selama efek aktif. Semua pilot tersedia untuk pengujian; aturan pembukaan Auto-note belum diputuskan.

## Penilaian

Miss = 0, Hit = 40, Good = 70, Perfect = 100. Total poin menggunakan hasil akhir setelah skill. Setiap not hanya dihitung sekali.

| Kondisi | Rank |
| --- | --- |
| Semua not Perfect | EX |
| Tidak ada Miss, tetapi tidak semuanya Perfect | SSS |
| Lebih dari 0% sampai 5% Miss | A |
| Lebih dari 5% sampai 10% Miss | B |
| Lebih dari 10% sampai 25% Miss | C |
| Lebih dari 25% Miss | D |

Rank tidak bergantung pada poin. Satu Miss langsung memutus combo tetapi mempertahankan kecepatan. Dua Miss berturut-turut mengembalikan kecepatan dasar ke awal. Keberhasilan berikutnya memutus rangkaian Miss. Pause membekukan audio, waktu penilaian, durasi boost, dan cooldown.

## Lagu dan chart

| Lagu | Durasi | Normal | Hard |
| --- | --- | ---: | ---: |
| With Glory I Shall Fall | 03:53 | 120 not / 9 tahan | 305 not / 22 tahan |
| Dancing Through Fantasies | 03:20 | 133 not / 5 tahan | 368 not / 29 tahan |
| Till Dawn | 03:21 | 142 not / 9 tahan | 365 not / 20 tahan |

Ketiga lagu memiliki frasa istirahat, not arah, Spasi tekan/tahan dan empat skill yang sama. Chart lagu pertama tetap. Lagu baru memakai analisis audio dan grid estimasi; keduanya masih perlu playtest musikal. Audio Dancing Through Fantasies berasal dari AAC yang didekode ke PCM WAV stereo tanpa mengubah tempo, sedangkan Till Dawn memakai MP3 yang diberikan. Tidak ada Python/FFmpeg yang dibutuhkan pemain.

Rincian chart lagu pertama:

- Lagu: **With Glory I Shall Fall**, file MP3 yang diberikan pengguna, durasi sekitar 3 menit 53 detik.
- Normal: 120 not, termasuk 14 panah dan 18 Spasi (9 tekan, 9 tahan); frasa lebih renggang dengan jeda lebih panjang. Jalur bertahan sekitar 13 detik per bagian, dengan 2 pergantian tanpa panah.
- Hard: 305 not, termasuk 19 panah dan 44 Spasi (22 tekan, 22 tahan); kepadatan mendekati Normal lama, dengan jeda lebih pendek dan lebih banyak pasangan not setengah ketukan. Jalur bertahan sekitar 10 detik per bagian, dengan 2 pergantian tanpa panah.
- Keduanya dimulai di tengah selama 20 detik. Rute berulang: tengah, kiri, tengah, kanan, tengah. Pergantian mengikuti not yang tersedia setelah durasi bagian terlewati.
- Data chart: `Assets/Aria/Resources/Charts/Normal.json` dan `Hard.json`.
- `duration` pada Spasi: tidak ada/0 = tekan biasa; positif = tahan selama durasi tersebut. Satu tahan dinilai sekali saat ekor selesai berdasarkan timing awal; toleransi lepas ekor 100 ms. Lepas lebih awal menghasilkan Miss, dengan interaksi skill yang sama. Auto-note yang mengambil kepala tahan mempertahankannya sampai ekor, termasuk jika boost berakhir di tengah.
- Nilai `type`: 0 = J, 1 = K, 2 = panah kiri/A, 3 = panah kanan/D, 4 = Spasi. `lane` pada panah adalah jalur tujuan; gambar panah muncul pada jalur asal. Pada Spasi, `lane` hanya menyimpan rute chart; input berlaku dari semua jalur dan garis ditampilkan penuh di tengah lintasan.
- Chart menggunakan estimasi pola ketukan rekaman dan onset audio, lalu disusun ke frasa 16 ketukan dengan jeda dan aksen setengah ketukan oleh `Tools/arrange_phrases.py`. Ini bukan transkripsi atau chart final yang sudah diperiksa secara musikal pada setiap not.
- Grid awal: 106,667 ketukan per menit, offset 0,253 detik. Angka ini adalah pilihan grid prototipe; estimasi analisis juga menemukan kandidat terkait sekitar 160 BPM.
- Profil kecepatan dan kapasitas energi disimpan bersama setiap chart sehingga lagu lain dapat memiliki pengaturan berbeda.
- Jendela awal: Perfect 55 ms, Good 115 ms, Hit 180 ms. Rhythm Assist mempertahankan Perfect 55 ms dan memperlebar Good menjadi 155 ms serta Hit menjadi 270 ms. Semua nilai merupakan titik awal playtest.

`Tools/analyze_song.py` dan `Tools/build_charts.py` mendokumentasikan proses pembuatan chart. Keduanya memakai NumPy/SciPy pada lingkungan pengembangan; player Unity tidak memerlukan Python. Pemain tidak melihat timestamp atau hitung mundur tiap not.

## Struktur proyek

| Lokasi | Tanggung jawab |
| --- | --- |
| `Assets/Aria/Scripts/RhythmSession.cs` | Penilaian, skor, combo, rank, kecepatan dasar, energi, dan empat skill |
| `Assets/Aria/Scripts/FlightSong.cs` | Data runtime audio, sampul dan dua chart tiap lagu |
| `Assets/Aria/Scripts/FlightGame.cs` | Input, jam audio DSP, pause, pemutaran lagu, serta alur menu sampai hasil |
| `Assets/Aria/Scripts/FlightWorld.cs` | Pesawat, lintasan, tampilan not, lingkungan, dan kamera |
| `Assets/Aria/Scripts/FlightEffects.cs` | Partikel hit, jejak mesin, dan orbit skill dengan jumlah objek tetap |
| `Assets/Aria/Scripts/FlightScreenEffects.cs` | Warna dan efek kecepatan di tepi layar |
| `Assets/Aria/Scripts/FlightUI.cs` dan `FlightMenus.cs` | Dashboard, detail lagu, kartu pilot, HUD, pause, hasil dan audio |
| `Assets/Aria/Scripts/OrbitalGraphic.cs` | Geometri piringan, sampul melingkar dan latar orbital |
| `Assets/Aria/Scripts/NoteGlyph.cs` dan `NoteControlIcon.cs` | Geometri ikon yang konsisten antara not dan petunjuk kontrol |
| `Assets/Aria/Shaders` | Shader lintasan, sinyal neon, dan langit |
| `AgentScripts/BuildAria.cs` | Membuat ulang scene, material, pengaturan audio, dan referensi UI melalui Editor |
| `AgentScripts/VerifyRhythmRules.cs` | Pemeriksaan deterministik aturan permainan |
| `AgentScripts/Playthrough.cs` | Penggerak input khusus verifikasi Editor; tidak masuk build |
| `AgentScripts/PolishVisuals.cs` | Memperbarui material, referensi efek, pencahayaan, dan post-processing scene |
| `AgentScripts/VerifyVisualPolish.cs` | Memeriksa efek/pause serta menyiapkan skenario tangkapan visual khusus Editor |
| `AgentScripts/VerifyNoteControls.cs` | Memeriksa input Spasi, semua jalur, skill, dan petunjuk kontrol |
| `AgentScripts/VerifyFollowingTarget.cs` | Memeriksa lingkaran mengikuti pesawat, kamera, dan kedatangan lima jenis not |
| `Tools/add_space_notes.py` | Menambahkan not Spasi pada chart tersimpan tanpa mengubah waktu dan rute |
| `Docs/PRD.md` | PRD yang menjadi acuan |

## Memeriksa aturan permainan

Dengan proyek terbuka dan Unity CLI tersedia, jalankan dari PowerShell di folder proyek:

```powershell
unity command script run --caller plugin --skill unity-pipeline --project-path "C:\UnityProjects\Aria Symphony" --format json -- --file AgentScripts/VerifyRhythmRules.cs --entry VerifyRhythmRules.Run
py -3.13 Tools/verify_charts.py
```

42 pemeriksaan aturan meliputi batas rank, skor, reset kecepatan, boost, Encore, timing, not panah, Spasi, dan pencegahan penilaian ganda. Pemeriksaan chart terpisah memeriksa intro tengah, jarak pergantian jalur, arah tujuan, proporsi perpindahan dengan panah, serta keberadaan not Spasi. Laporan pengujian awal ada di `Docs/Validation.md`; pemeriksaan kontrol ada di `Docs/NoteControls.md`, koreksi kamera/lingkaran ada di `Docs/FollowingTarget.md`, serta menu/tahan/chart terbaru ada di `Docs/OrbitalMenuHolds.md`.

## Aset dan sumber

Ilustrasi karakter serta jacket diambil dari aset Aria Symphony yang sebelumnya sudah dibuat di folder proyek desain. Pesawat, lintasan, dan lingkungan dibentuk oleh kode dalam proyek ini. Audio musik berasal dari file yang diberikan pengguna; tidak ada klaim lisensi redistribusi yang disertakan dari sumber file tersebut. Tidak ada pengunduhan aset pihak ketiga tambahan untuk runtime.

## Lingkup versi ini

Versi ini menyediakan tiga lagu, enam chart, dan empat skill dengan tampilan orbital serta efek gameplay. Pembaruan visual 5 Desember 2026 mempertahankan chart dan parameter skill yang sudah dimainkan dan disetujui untuk versi ini. Tidak ada boss, rintangan, multiplayer, atau sistem HP. Tambahan lagu, pembukaan karakter, dan penyesuaian untuk perangkat lain merupakan pengembangan terpisah.
