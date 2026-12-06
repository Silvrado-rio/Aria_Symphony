# PRD Aria Symphony

| Informasi | Keterangan |
| --- | --- |
| Versi | 0.2 |
| Tanggal | 30 November 2026 |
| Status | Draft untuk review tim |
| Nama kerja | Aria Symphony |
| Sasaran dokumen | Menyatukan aturan permainan, karakter, penilaian, dan lingkup prototipe |

Aria Symphony adalah game ritme bertema penerbangan. Pemain mengendalikan posisi pesawat dan menekan not mengikuti musik. Keberhasilan mengambil not meningkatkan kecepatan perjalanan, sedangkan karakter memberikan satu kemampuan aktif atau pasif. Tantangan utamanya adalah menjaga timing, membaca posisi not, dan mempertahankan performa sepanjang lagu.

Dokumen ini menjadi acuan rancangan, bukan laporan fitur yang sudah diimplementasikan. Aturan inti mengikuti keputusan desain yang telah disepakati. Nilai berlabel **awal pengujian** dan bagian **keputusan terbuka** masih dapat disesuaikan setelah review dan playtest.

## 1 Tujuan produk

1. Memberikan pengalaman mengikuti ritme yang jelas melalui hubungan antara not, pesawat, dan musik.
2. Membuat keberhasilan bermain terasa melalui peningkatan kecepatan, combo, dan respons visual.
3. Memberikan pilihan karakter dengan bantuan yang berbeda tanpa menambah tombol aktivasi skill.
4. Mendorong pemain mengulang lagu untuk mengurangi Miss, mencapai SSS, dan mengejar EX.

Pemain sasaran adalah orang yang menikmati permainan ritme dan ingin memilih bantuan sesuai kesulitan yang dialaminya, baik dalam timing maupun menjaga rangkaian not.

## 2 Lingkup permainan

### 2.1 Fitur utama

- Pemilihan lagu, chart atau tingkat kesulitan yang tersedia, serta karakter.
- Penerbangan maju otomatis dengan perpindahan posisi yang dikendalikan pemain.
- Not pada posisi kiri, tengah, atau kanan lintasan.
- Penilaian Miss, Hit, Good, dan Perfect.
- Combo, kecepatan dasar yang berkembang, dan pengisian energi untuk karakter aktif.
- Empat pilihan skill: Auto-note, Judgment Up, Rhythm Assist, dan Encore.
- Hasil akhir berisi skor, distribusi penilaian, persentase Miss, dan rank.

### 2.2 Batas lingkup

Versi ini tidak menggunakan boss, pertarungan, atau rintangan laser. Skill Magnet, Fokus, dan Perfect Window tidak termasuk rancangan. Setiap karakter hanya memiliki satu skill; tidak ada kombinasi aktif dan pasif pada karakter yang sama.

Prototipe menggunakan Unity untuk Windows, satu lagu **With Glory I Shall Fall**, serta chart Normal dan Hard. Rancangan tidak mensyaratkan multiplayer, leaderboard daring, toko, atau sistem equipment.

## 3 Alur pemain

1. Pemain memilih lagu dan chart atau difficulty yang tersedia.
2. Pemain memilih satu karakter dan membaca efek skillnya.
3. Permainan dimulai dengan kecepatan dasar awal lagu.
4. Pemain mengarahkan pesawat serta menekan tombol sesuai posisi dan jenis not.
5. Not berhasil menambah skor dan combo serta membangun kecepatan dasar. Pada karakter aktif, not berhasil juga mengisi energi ketika skill tidak sedang aktif.
6. Energi penuh memicu skill aktif secara otomatis. Karakter pasif mengikuti aturan skillnya tanpa meter energi.
7. Setelah skill aktif selesai, permainan kembali sepenuhnya manual.
8. Lagu selesai, lalu pemain melihat hasil dan dapat mengulang atau memilih lagu lain.

Rank rendah tidak menghentikan lagu. Rancangan awal memungkinkan pemain mengikuti lagu sampai selesai tanpa sistem HP atau kalah di tengah lagu.

## 4 Kontrol dan pembacaan not

- Pesawat bergerak maju otomatis.
- J dan K mengambil not hijau dan biru. A dan D mengambil not panah kiri dan kanan sekaligus memindahkan pesawat satu jalur sesuai tujuan panah. Tombol panah keyboard juga didukung untuk arah.
- Spasi mengambil satu garis kuning yang membentang di ketiga jalur. Input berlaku dari kiri, tengah, atau kanan tanpa memindahkan pesawat; garis pendek ditekan sekali, sedangkan pita panjang ditahan dari kepala sampai ekornya melewati lingkaran. Satu tahan dinilai sekali berdasarkan timing awal, dengan toleransi lepas 100 ms. Lepas lebih awal adalah Miss dan tetap mengikuti skill yang dipakai.
- Pemain tetap dapat berpindah posisi tanpa menunggu atau mengambil not arah, tetapi chart lebih sering memandu pergantian dengan panah.
- Lagu dimulai dengan not di tengah selama 20 detik. Selanjutnya pesawat bertahan di satu jalur selama beberapa waktu; setelah panah diambil, not biasa berikutnya berada di jalur tujuan tersebut sampai pergantian berikutnya.
- Panah muncul di jalur asal dan dinilai menurut timing. Pada not biasa, pesawat harus berada di jalur not. Auto-note mengambil semua jenis not tanpa memindahkan pesawat.
- Normal memakai bagian jalur sekitar 13 detik, 14 panah, dan 2 pergantian tanpa panah dari 120 not. Hard memakai bagian sekitar 10 detik, 19 panah, dan 2 pergantian tanpa panah dari 305 not. Normal lebih renggang; Hard mendekati kepadatan Normal lama. Keduanya memiliki jeda per frasa dan beberapa pasangan not setengah ketukan. Nilai ini adalah pengaturan awal chart percobaan.
- Rute mengunjungi tengah, kiri, tengah, kanan, lalu tengah. Pergantian tanpa panah tetap ada dalam jumlah kecil; pemain mengarahkannya memakai A/D sebelum mengambil not biasa pada jalur baru.
- Pada permainan manual, posisi pesawat dan input pemain digunakan untuk mengambil not. Ukuran jangkauan posisi masih perlu ditentukan.
- Pemain menentukan waktu menekan tombol dari jarak visual not menuju lingkaran putih yang mengikuti pesawat.
- Layar tidak menampilkan timestamp, waktu kedatangan not, atau hitung mundur untuk menekan not.
- Sistem tetap menggunakan waktu ketukan dari audio untuk menilai input. Acuan internal ini tidak ditampilkan sebagai petunjuk waktu numerik.

Versi ini memiliki lima jenis not: J, K, panah kiri/A, panah kanan/D, dan garis Spasi. Satu lingkaran putih mendatar di bawah-depan pesawat selalu mengikuti pergeserannya dan menunjukkan waktu penekanan bagi semua not, termasuk garis Spasi. Kamera dinaikkan agar lingkaran terlihat; tidak ada lingkaran tetap di jalur maupun garis putih melintang. J/K berdiri dengan bentuk pick hijau mengarah ke bawah dan biru ke atas, berisi ikon musik. Petunjuk besar kiri tersusun A/J/Spasi dan kanan D/K/Spasi. Spasi tahan termasuk lingkup; pasangan not memakai jarak setengah ketukan.

## 5 Musik dan perubahan kecepatan

### 5.1 Sinkronisasi

Tempo musik dan waktu target setiap not tetap sama selama lagu. Perubahan kecepatan penerbangan mengubah jarak visual antarnot dan kecepatan perjalanan, sehingga not tetap mencapai posisi penilaian pada ketukan yang benar.

Contoh pada interval berkecepatan tetap: dua not berjarak waktu 0,5 detik. Pada kecepatan 10 unit/detik, jaraknya 5 unit; pada 16 unit/detik, jaraknya 8 unit. Waktu menekan kedua not tetap berjarak 0,5 detik.

Transisi kecepatan harus menjaga kontinuitas visual dan waktu target not, termasuk untuk not yang sudah terlihat. Mempercepat pesawat saja tanpa menyesuaikan representasi not tidak memenuhi kebutuhan ini.

### 5.2 Kecepatan dasar

Hit, Good, dan Perfect memiliki kontribusi keberhasilan yang sama terhadap peningkatan kecepatan. Kualitas penilaian tetap memengaruhi skor.

Setiap lagu memiliki profil kecepatan yang mengatur kecepatan awal, maksimum, dan perkembangan kecepatan berdasarkan not berhasil. Profil dirancang sesuai lagu dan kepadatan chart, bukan menggunakan jumlah combo yang sama secara membabi buta untuk semua lagu.

Kecepatan dasar mencapai maksimum relatif cepat. Pada skenario seluruh not Perfect dengan karakter aktif, kecepatan dasar sudah maksimum paling lambat saat boost pertama aktif. Angka dan kurva per lagu masih perlu ditentukan.

### 5.3 Kecepatan saat Auto-note

Auto-note memberikan tambahan kecepatan sementara di atas kecepatan dasar. Perfect otomatis tetap mengembangkan kecepatan dasar hingga batas maksimumnya.

Ketika Auto-note selesai, tambahan sementara hilang. Pesawat kembali ke kecepatan dasar terbaru, bukan kembali ke kecepatan awal atau mengambil nilai lama sebelum boost.

## 6 Combo dan Miss berturut-turut

| Hasil akhir not | Combo | Kecepatan dasar | Hitungan Miss berturut-turut |
| --- | --- | --- | --- |
| Hit, Good, atau Perfect | Bertambah satu | Mengikuti perkembangan kecepatan lagu | Kembali nol |
| Miss pertama | Putus | Dipertahankan | Menjadi satu |
| Miss kedua berturut-turut | Tetap putus | Kembali ke kecepatan awal lagu | Telah mencapai kondisi reset |

Miss tambahan sebelum ada not berhasil tidak menaikkan kecepatan. Setelah not berhasil, hitungan Miss berturut-turut kembali nol dan pemain dapat membangun kecepatan lagi.

Kecepatan yang sudah diperoleh disimpan meskipun combo putus akibat satu Miss. Combo yang kembali kecil tidak otomatis menurunkan kecepatan.

Contoh:

- `Perfect -> Miss -> Good -> Miss`: dua Miss tidak berturut-turut; tidak ada reset kecepatan ke awal.
- `Perfect -> Miss -> Miss`: combo putus pada Miss pertama; kecepatan kembali ke awal pada Miss kedua.

## 7 Karakter dan skill

### 7.1 Aturan umum

Setiap karakter memiliki tepat satu skill: aktif atau pasif. Nama dan pemetaan karakter visual ke skill belum final. Nama di bawah merupakan nama kemampuan.

| Skill | Jenis | Efek utama | Durasi atau cooldown |
| --- | --- | --- | --- |
| Auto-note | Aktif otomatis | Seluruh not otomatis Perfect tanpa perpindahan pesawat otomatis | 10 detik, awal pengujian |
| Judgment Up | Aktif otomatis | Meningkatkan hasil penilaian satu tingkat tertentu | 20 detik, awal pengujian |
| Rhythm Assist | Pasif | Memperlebar toleransi Hit/Good | Sepanjang lagu; besar pelebaran belum ditentukan |
| Encore | Pasif dengan cooldown | Menyelamatkan satu calon Miss menjadi Hit | Cooldown 10 detik, awal pengujian |

### 7.2 Energi skill aktif

- Meter mulai kosong pada awal lagu sebagai aturan pendukung prototipe.
- Setiap not berhasil memberikan tambahan energi yang sama, baik Hit, Good, maupun Perfect.
- Miss tidak memberikan energi.
- Energi penuh mengaktifkan skill secara otomatis; tidak ada tombol aktivasi.
- Not pemicu diselesaikan satu kali sebelum skill memengaruhi not berikutnya, sebagai aturan pendukung prototipe untuk mencegah penilaian ganda.
- Energi tidak terisi selama skill aktif. Setelah efek selesai, meter kembali kosong dan mulai dapat diisi lagi.
- Kapasitas meter dan kebutuhan pengisian per lagu atau chart belum ditentukan.
- Karakter pasif tidak menggunakan meter energi; perkembangan kecepatan dasar tetap berlaku.

### 7.3 Auto-note

Selama 10 detik aktif, semua not yang mencapai waktu penilaiannya otomatis menghasilkan Perfect, 100 poin. Efek berlaku untuk not di kiri, tengah, maupun kanan tanpa mensyaratkan pesawat berada pada jalur not tersebut. Pesawat tidak dipindahkan otomatis.

Pemain tetap dapat menggerakkan pesawat dan menekan tombol mengikuti ritme. Input tersebut boleh memberikan respons visual, tetapi tidak menggandakan penilaian, menambah poin kedua, atau menurunkan Perfect otomatis.

Perfect otomatis menambah skor, combo, dan perkembangan kecepatan dasar. Pengisian energi tetap berhenti selama skill aktif.

Saat mulai, kamera zoom out secara halus dan tambahan kecepatan sementara aktif. Saat selesai, kamera kembali zoom in, tambahan kecepatan sementara berakhir, dan pengambilan not kembali manual. Indikator sisa durasi membantu pemain mempertahankan momentum saat transisi.

EX tetap dapat diperoleh dengan bantuan Auto-note selama hasil akhir seluruh not adalah Perfect.

### 7.4 Judgment Up

Selama 20 detik aktif, penilaian manual ditingkatkan satu kali:

| Penilaian awal | Penilaian akhir | Poin |
| --- | --- | ---: |
| Miss | Miss | 0 |
| Hit | Good | 70 |
| Good | Perfect | 100 |
| Perfect | Perfect | 100 |

Hit tidak ditingkatkan lagi dari Good menjadi Perfect pada not yang sama. Pemain tetap harus mengendalikan posisi pesawat dan menekan not. Skill tidak menyelamatkan Miss.

Hasil akhir setelah peningkatan dipakai untuk skor, distribusi penilaian, dan pemeriksaan EX. Tambahan kecepatan sementara dan efek kamera khusus untuk Judgment Up belum diputuskan; perilaku Auto-note tidak otomatis diberlakukan pada skill ini.

### 7.5 Rhythm Assist

Pasif aktif sepanjang lagu dan memperlebar toleransi waktu Hit/Good. Rentang Perfect tetap sama. Pemain tetap harus mengarahkan pesawat dan menekan tombol.

Kemampuan ini membantu timing yang sedikit terlalu cepat atau terlambat tanpa mengambil not secara otomatis. Lebar toleransi dan susunan batas penilaiannya masih perlu diuji.

### 7.6 Encore

Encore siap sejak awal lagu. Ketika not pertama akan menjadi Miss dan skill siap, not tersebut otomatis diselamatkan sebagai Hit, 40 poin.

- Hasil akhir dicatat sebagai Hit, bukan Miss.
- Combo tetap berlanjut dan hitungan Miss berturut-turut kembali nol.
- Keberhasilan tersebut berkontribusi terhadap perkembangan kecepatan dasar.
- Cooldown 10 detik dimulai setelah penyelamatan.
- Selama cooldown, not terlewat tetap menghasilkan Miss sesuai aturan biasa.
- Setelah cooldown berakhir, satu penyelamatan kembali tersedia; tidak menumpuk menjadi beberapa penggunaan.
- Not di jalur lain juga dapat diselamatkan tanpa memindahkan pesawat.

Contoh: penyelamatan pada detik 20 membuat Encore siap lagi pada detik 30. Not terlewat pada detik 25 tetap Miss. Calon Miss pada detik 34 dapat diselamatkan.

Encore dapat membantu mempertahankan SSS. Ketika terpakai, hasil Hit menggagalkan EX pada percobaan tersebut. Jika seluruh not Perfect, Encore tidak terpicu dan EX tetap mungkin.

## 8 Poin dan rank

### 8.1 Poin

| Penilaian akhir | Poin |
| --- | ---: |
| Miss | 0 |
| Hit | 40 |
| Good | 70 |
| Perfect | 100 |

Dengan `H` = Hit, `G` = Good, `P` = Perfect, `M` = Miss, dan `N = H + G + P + M`:

`Skor = 40H + 70G + 100P`

`Skor maksimum = 100N`

Setiap not dihitung sekali. Hasil setelah efek skill digunakan sebagai hasil akhir not. Tidak ada pengali skor dari combo atau boost dalam lingkup ini.

### 8.2 Rank

`Persentase Miss = (M / N) x 100%`

Rank ditentukan dari persentase Miss, dengan EX diperiksa terlebih dahulu sebagai kondisi khusus. Total poin tidak menentukan rank.

| Kondisi hasil akhir | Rank |
| --- | --- |
| Seluruh not Perfect | EX |
| Tidak ada Miss, tetapi tidak seluruh not Perfect | SSS |
| Lebih dari 0% sampai dengan 5% Miss | A |
| Lebih dari 5% sampai dengan 10% Miss | B |
| Lebih dari 10% sampai dengan 25% Miss | C |
| Lebih dari 25% Miss | D |

Gunakan nilai persentase sebenarnya untuk menentukan rank, bukan angka tampilan yang sudah dibulatkan. Satu Miss dari 300 not adalah sekitar 0,33% dan tetap menghasilkan A.

Contoh pada chart 100 not:

| Hasil | Skor | Rank |
| --- | ---: | --- |
| 100 Perfect | 10.000 | EX |
| 99 Perfect dan 1 Good | 9.970 | SSS |
| 100 Hit | 4.000 | SSS |
| 99 Perfect dan 1 Miss | 9.900 | A |
| 5 Miss | Bergantung penilaian not lainnya | A |
| 10 Miss | Bergantung penilaian not lainnya | B |
| 25 Miss | Bergantung penilaian not lainnya | C |
| 26 Miss | Bergantung penilaian not lainnya | D |

Jika menampilkan 100% not berhasil, gunakan label yang jelas. Nilai tersebut berarti tidak ada not terlewat dan tidak menyatakan seluruh not Perfect.

## 9 Antarmuka

| Layar | Informasi utama |
| --- | --- |
| Pilih lagu | Judul, chart atau difficulty yang tersedia, serta akses mulai bermain |
| Pilih karakter | Karakter, satu skill, jenis aktif/pasif, efek, serta durasi atau cooldown yang relevan |
| Gameplay | Pesawat, not, garis penilaian, skor, combo, hasil penilaian, dan status skill |
| Pause | Lanjutkan, ulang lagu, atau kembali ke pemilihan |
| Hasil | Lagu/chart, karakter, skor, jumlah Miss/Hit/Good/Perfect, persentase Miss, rank, dan max combo |

Meter energi hanya tampil untuk karakter aktif. Encore menampilkan status siap atau cooldown, sedangkan Rhythm Assist menampilkan status pasif. UI skill tidak boleh menutupi lintasan atau garis penilaian.

Gerakan kamera harus mempertahankan keterbacaan not dan acuan penilaian. Efek visual tidak menggeser waktu target not.

Durasi skill aktif dan cooldown memakai waktu permainan dalam detik, bukan jumlah not. Audio, posisi permainan, durasi skill, dan cooldown ikut berhenti saat pause, lalu berlanjut dari kondisi yang sama.

## 10 Progres pembukaan karakter

Auto-note direncanakan menjadi kemampuan yang dibuka setelah menyelesaikan beberapa lagu. Jumlah lagu masih dipilih antara dua atau tiga; lagu berbeda atau pengulangan, serta syarat performa minimum belum final.

Usulan tiga lagu berbeda dengan minimal 80% not berhasil belum menjadi syarat resmi. Prototipe pengujian dapat menyediakan semua karakter agar tim dapat membandingkan skill sebelum sistem pembukaan karakter ditetapkan.

## 11 Lingkup prototipe dan urutan pengerjaan

1. **Permainan manual:** satu lagu dan chart, perpindahan pesawat, penilaian, combo, skor, serta hasil akhir.
2. **Kecepatan:** profil lagu, peningkatan kecepatan, reset setelah dua Miss berturut-turut, dan sinkronisasi saat transisi.
3. **Karakter:** Auto-note, Judgment Up, Rhythm Assist, dan Encore; setiap karakter hanya membawa satu kemampuan.
4. **Presentasi:** transisi kamera Auto-note, indikator skill, dan respons visual yang tetap menjaga keterbacaan.
5. **Pengujian variasi lagu:** tambahan lagu atau chart dengan kepadatan berbeda sebelum nilai skill dianggap seimbang.
6. **Progres:** pembukaan karakter setelah jumlah lagu dan syaratnya disepakati.

Urutan ini adalah usulan pelaksanaan, bukan jadwal atau estimasi waktu. Pembagian tugas tim belum ditentukan.

## 12 Kriteria penerimaan

| ID | Skenario | Hasil yang wajib terjadi |
| --- | --- | --- |
| AC01 | Pemain berpindah saat tidak ada not arah | Perpindahan tetap dapat dilakukan |
| AC02 | Kecepatan berubah sebelum not mencapai garis penilaian | Not tetap mencapai garis pada waktu ketukan yang sama; audio tidak berubah tempo |
| AC03 | Perubahan kecepatan terjadi ketika not sudah terlihat | Representasi not tetap kontinu tanpa loncatan yang mengganggu |
| AC04 | Satu Miss setelah kecepatan meningkat | Combo putus; kecepatan dipertahankan |
| AC05 | Dua Miss berturut-turut | Kecepatan dasar kembali ke awal lagu |
| AC06 | Miss, lalu Good, lalu Miss | Tidak terjadi reset kecepatan karena kedua Miss tidak berturut-turut |
| AC07 | Skenario semua Perfect pada karakter aktif | Kecepatan dasar sudah maksimum paling lambat saat boost pertama aktif |
| AC08 | Auto-note aktif dan pesawat berada di jalur lain | Not tetap Perfect tanpa perpindahan otomatis |
| AC09 | Pemain menekan not saat Auto-note aktif | Hanya satu hasil Perfect dan satu pemberian poin per not |
| AC10 | Auto-note berakhir | Input kembali manual; tambahan kecepatan hilang; kecepatan dasar terbaru dipertahankan |
| AC11 | Judgment Up menerima penilaian Hit | Hasil akhir Good, 70 poin; tidak meningkat lagi menjadi Perfect |
| AC12 | Judgment Up menerima Miss | Hasil tetap Miss |
| AC13 | Rhythm Assist aktif | Toleransi Hit/Good berubah sesuai parameter; rentang Perfect tetap |
| AC14 | Encore siap lalu sebuah not akan terlewat | Not menjadi Hit, combo berlanjut, Miss tidak bertambah, dan cooldown dimulai |
| AC15 | Encore digunakan pada detik 20, lalu ada calon Miss pada detik 25 | Not kedua tetap Miss; Encore baru siap lagi pada detik 30 |
| AC16 | Pause saat skill atau cooldown berjalan | Audio, permainan, durasi skill, dan cooldown berhenti bersama |
| AC17 | Semua not Perfect, termasuk bantuan Auto-note atau Judgment Up | EX |
| AC18 | Semua not berhasil, termasuk Hit dari Encore | SSS jika tidak seluruhnya Perfect |
| AC19 | Miss tepat 5%, 10%, atau 25% | Berturut-turut A, B, dan C |
| AC20 | Miss lebih dari 25% | D |
| AC21 | Satu Miss dari 300 not | A, meskipun persentase tampilan dibulatkan |
| AC22 | Lagu selesai | Jumlah seluruh penilaian sama dengan total not; skor dan rank mengikuti hasil akhir yang sama |
| AC23 | Awal chart | Not J/K sebelum detik 20 berada di tengah dan tidak ada not arah; Spasi berlaku di semua jalur |
| AC24 | Pemain menekan A/D sesuai not panah | Panah dinilai satu kali dan pesawat berpindah ke jalur tujuan; J/K tidak mengambil panah |
| AC25 | Setelah pergantian jalur | Not biasa bertahan di jalur tujuan hingga pergantian berikutnya; mayoritas pergantian dipandu panah |
| AC26 | Auto-note mengambil panah | Hasil Perfect, tetapi jalur pesawat tidak berubah otomatis |
| AC27 | Not mencapai waktu ketukan | Pusat not berada pada bidang lingkaran timing di depan pesawat |
| AC28 | Tampilan J/K | Lingkaran lebih besar dengan ikon musik, hijau untuk J dan biru untuk K |
| AC29 | Petunjuk kontrol | Kiri menampilkan A/J/Spasi, kanan D/K/Spasi; setiap ikon memiliki tombol di bawahnya |
| AC30 | Spasi ditekan dari kiri, tengah, atau kanan | Satu garis kuning dinilai sekali tanpa memindahkan pesawat |
| AC31 | J/K ditekan pada garis Spasi | Garis tetap menunggu Spasi dan tidak memberi poin dari tombol yang salah |
| AC32 | Skill memproses Spasi | Auto-note, Judgment Up, Rhythm Assist dan Encore mengikuti aturan penilaian yang sama seperti not lain |

## 13 Pengujian keseimbangan skill

Auto-note 10 detik, Judgment Up 20 detik, dan cooldown Encore 10 detik adalah nilai awal pengujian. Belum ada klaim bahwa nilai tersebut seimbang.

Evaluasi setiap skill pada bagian lagu yang tenang dan padat. Durasi dalam detik berarti lebih banyak not dapat dipengaruhi ketika chart lebih padat.

Catat persentase Miss, jumlah Perfect, rank, frekuensi aktivasi, jumlah not yang dipengaruhi skill, dan kenyamanan kembali ke manual. Periksa apakah pemain memahami perbedaan kemampuan dan apakah satu karakter selalu dipilih karena manfaatnya terlalu dominan.

Encore berulang dapat mempertahankan SSS jika seluruh kesalahan berjarak lebih lama daripada cooldown. Rhythm Assist dapat mencegah banyak kesalahan timing sepanjang lagu. Kedua efek ini perlu dibandingkan dalam playtest, bukan hanya berdasarkan deskripsi kemampuan.

## 14 Keputusan terbuka

| Keputusan | Hal yang perlu disepakati |
| --- | --- |
| Performa | Batas performa perangkat Windows sasaran |
| Kontrol | Kenyamanan A/D untuk panah sekaligus perpindahan bebas, serta jangkauan posisi not biasa |
| Jendela penilaian | Batas waktu Hit/Good/Perfect dan prioritas penilaian |
| Rhythm Assist | Besar pelebaran toleransi Hit/Good |
| Profil kecepatan | Kecepatan awal/maksimum, tahapan kenaikan, serta transisi untuk setiap lagu atau chart |
| Energi aktif | Kapasitas dan jumlah keberhasilan yang diperlukan untuk aktivasi pada tiap lagu atau chart |
| Efek boost | Besar tambahan kecepatan Auto-note dan durasi transisi kamera |
| Judgment Up | Apakah menggunakan tambahan kecepatan sementara atau efek kamera khusus |
| Kasus not bersamaan | Jika didukung, urutan pemrosesan dan prioritas Encore ketika beberapa not terlewat bersamaan |
| Pembukaan Auto-note | Dua atau tiga lagu, kebutuhan lagu berbeda, dan syarat performa |
| Konten | Lagu, izin penggunaan musik/aset, jumlah chart, dan difficulty yang benar-benar dibuat |
| Karakter visual | Nama, identitas, dan pemetaan empat skill ke karakter |

Keputusan tersebut perlu dilengkapi sebelum fitur terkait dianggap siap diimplementasikan secara final. Tim dapat memulai permainan manual dan penilaian menggunakan parameter sementara yang dicatat secara jelas.

## 15 Referensi gameplay

- [Folder video referensi](https://drive.google.com/drive/folders/1tO71-7jXlMf6CdGXTB-nzGSq_bvVbQO7)
- [Video gameplay referensi](https://drive.google.com/file/d/1maM5Www4b6eKQY3EKhX0YvVIGzpFAHbU/view)

Referensi digunakan untuk memahami arah permainan pesawat dan ritme. Aturan karakter, kecepatan, penilaian, dan rank dalam dokumen ini merupakan rancangan Aria Symphony.


## Pembaruan tampilan 6 Desember 2026

Dashboard menggunakan satu piringan lagu berputar dengan sampul yang diberikan pengguna; elemen silang pada referensi tidak ditambahkan. Memilih piringan membuka detail lagu, Normal/Hard, rekor lokal dan tombol mulai. Pilih Pilot membuka empat kartu karakter dengan skill yang sudah disepakati. Pause menampilkan detail lagu dan partner, waktu, serta kembali/ulang/lanjutkan. Rekor poin, akurasi berbobot skor dan rank terbaik tersimpan per kesulitan dan versi chart; angka kosong ditampilkan jika belum pernah selesai.


## Tambahan lagu dan reward 7 Desember 2026

Koleksi kini berisi With Glory I Shall Fall, Dancing Through Fantasies, dan Till Dawn. Dua lagu baru memakai audio serta sampul yang diberikan pengguna dan masing-masing memiliki Normal/Hard. Pilihan lagu menentukan audio, chart, gambar, judul, durasi dan rekor; rekor berbeda untuk tiap lagu/kesulitan. Chart lama dan empat skill tetap. Hit/Good/Perfect memunculkan percikan kuning tipis dan singkat satu kali per not sukses, termasuk hasil skill; Miss tidak mendapat reward kuning. Detail implementasi dan batas validasi ada di Docs/SongLibrary.md.
