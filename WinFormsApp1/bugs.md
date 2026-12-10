# Daftar Audit Bug EDOM (Alur Bisnis & UI/UX untuk Demo Dosen)

> **Basis audit:** Commit `2b98896` (`Update semester genap`)
> **Cara pakai:** Ubah `[ ]` menjadi `[x]` setelah bug diperbaiki dan diuji ulang.

---

## Kritis

- [ ] **1. Anomali Perhitungan Fuzzy Tsukamoto: nilai `3.00` semua menghasilkan `Z = 75.00`, sedangkan `3.10-3.80` malah turun jadi `71.17-73.24`**
  - **File:** `edom.py` (baris 59–66, 215–221), `WinFormsApp1/DatabaseHelper.vb` (baris 2191–2219)
  - **Detail:** Update `58ad6f9` mengubah batas `z <= 75` menjadi `Cukup` (jadi `3.00` sekarang berpredikat `Cukup`), namun kurva `z_cukup` tetap membuat `3.00` bernilai `Z = 75.00``, tetapi `3.10` -> `71.17 (Cukup)`, `3.50` -> `73.16 (Cukup)`, `3.80` -> `73.24 (Cukup)`. Terjadi karena `z_cukup(1.0) = 75.0` menyentuh batas bawah predikat `"Baik"` (`z >= 75`). Sangat rawan ditemukan dosen saat menguji isi semua butir dengan skor tengah `3 (Cukup)`.

- [x] **2. Data sample `edom_pengisian` tidak memiliki `edom_jawaban` -> Rincian Butir & form "Lihat / Ubah Evaluasi" kosong, skor tidak sinkron**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 1139–1182), `WinFormsApp1/FormRincianButir.vb` (baris 92–98), `WinFormsApp1/FormEvaluasiEdom.vb` (baris 108–113)
  - **Detail:** Saat login sebagai `dosen`, Indeks Kinerja tampil ~96 dari 3 responden tetapi **Rincian Nilai per Butir** kosong. Jika ada 1 mahasiswa baru mengisi, Dashboard Dosen menghitung rata-rata dari 4 responden sementara Rincian Butir hanya dari 1 responden (angka kompetensi kedua layar tidak sama). Mahasiswa `2507411026`/`27`/`29` yang membuka *Lihat / Ubah Evaluasi* pada *Pemrograman Web Lanjut* juga mendapati 27 butir kosong.

- [ ] **3. `AdminDashboard` masih `MinimumSize(1255, 918)` & `FormEvaluasiEdom` fixed height `760px` -> UI terpotong di proyektor / laptop scaling 125%–150%**
  - **File:** `WinFormsApp1/AdminDashboard.Designer.vb` (baris 1315–1321), `WinFormsApp1/FormEvaluasiEdom.Designer.vb` (baris 184–190)
  - **Detail:** Pada layar 1280x720, 1366x768, atau 1080p dengan Windows DPI scaling 125%–150% (tinggi efektif 720–864px), bagian bawah `AdminDashboard` (termasuk tombol **Logout**) terpotong keluar layar dan tidak bisa diperkecil. `FormEvaluasiEdom` (`FixedDialog`, tinggi 760px) berisiko memotong footer tombol **Kirim Evaluasi** di bawah taskbar.

- [ ] **4. Kolom `"Status Evaluasi"` di tab Mata Kuliah Diajar (Dosen) menyesatkan — dihitung dari `% partisipasi`, bukan skor nilai**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 1855–1863), `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 1066–1073)
  - **Detail:** Status `"Sangat Baik (Optimal)"` ditentukan oleh `persen >= 75%`. Jika 4 dari 5 mahasiswa memberi nilai `1 (Sangat Kurang)` semua (`Rata-rata Skor = 1.00`), kolom **Status Evaluasi** tetap bertuliskan **`Sangat Baik (Optimal)`**. Seharusnya kolom bernama `"Status Partisipasi"` atau status evaluasi dihitung dari skor.

- [ ] **5. Filter `Mata Kuliah` & `Kelas` di Portal Dosen tidak berfungsi saat di tab `"Mata Kuliah Diajar"` & petunjuk klik tidak sesuai**
  - **File:** `WinFormsApp1/dashboard_dosen.vb` (baris 284–307, 431–442), `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 1107)
  - **Detail:** Bar filter tetap tampil di atas tab *Mata Kuliah Diajar* dengan petunjuk *"Pilih baris atau gunakan dropdown di atas..."*, namun mengubah dropdown tidak memfilter tabel maupun berpindah tab. Selain itu, klik 1x pada baris tidak melakukan apa-apa karena event menggunakan `CellDoubleClick` (harus klik 2x).

- [ ] **6. Akun login NIP baru tersedia untuk 10 dosen TI 3C — 51 dosen lain & dosen baru yang ditambah Admin tetap tidak bisa login**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 438–512, 1435–1440)
  - **Detail:** Jika saat demo dosen meminta menguji login pakai NIP dosen di luar 10 pengampu TI 3C atau dosen yang baru ditambahkan melalui menu Admin (`AddDosen`), login gagal karena akun di tabel `users` tidak otomatis dibuatkan.

---

## Sedang

- [ ] **7. Header `Dashboard` Mahasiswa tabrakan saat window mendekati `MinimumSize (1100px)`**
  - **File:** `WinFormsApp1/Dashboard.Designer.vb` (baris 160–239)
  - **Detail:** Pada lebar mendekati 1100px, teks `lblWelcome` untuk nama panjang (mis. *"Selamat datang, Faadhila Ravid Baladewa"*) menabrak label `Periode:` dan dropdown `cmbPeriode` yang di-anchor di sebelah kanan header.

- [ ] **8. Form `Dosen & Mata Kuliah` (Admin): bisa membuat data duplikat, tanpa tombol `"Kosongkan"`, tanpa notifikasi sukses, dan tombol `"Tambah"` tetap aktif saat edit**
  - **File:** `WinFormsApp1/AdminDashboard.vb` (baris 351–580), `WinFormsApp1/DatabaseHelper.vb` (baris 1435–1440, 1627–1640)
  - **Detail:** Tidak ada proteksi duplikat nama dosen (ketika NIDN kosong) maupun duplikat mata kuliah `(nama, kelas, dosen_id, periode)`. Karena tombol hijau utama **Tambah mata kuliah** tetap aktif saat memilih baris untuk edit, salah klik langsung menciptakan mata kuliah kembar (di mahasiswa muncul 2 kartu evaluasi untuk MK & dosen yang sama). Tidak ada tombol *Kosongkan* dan tidak ada pesan sukses setelah simpan/tambah/hapus.

- [ ] **9. Tidak ada pencarian/filter di tabel Kelola Dosen (61 baris) & Mata Kuliah (329 baris), serta belum ada kelola akun & rekap skor di Admin**
  - **File:** `WinFormsApp1/AdminDashboard.Designer.vb` (baris 620–830), `WinFormsApp1/DatabaseHelper.vb` (baris 280–286)
  - **Detail:** Admin harus scroll manual 329 baris untuk mencari mata kuliah yang ingin diedit. Selain itu hanya kelas `TI 3C` (5 mahasiswa) yang punya akun sehingga 319 kelas lain tampil `0 / 0 (0%)` (jika filter Prodi `TMD`/`TMJ`/`RKS` semuanya 0/0), dan belum ada fitur Admin untuk menambah akun mahasiswa/dosen maupun melihat rekap skor/indeks Fuzzy dosen.

- [ ] **10. Input `Kelas` bebas di Admin bisa memutus sinkronisasi dengan filter Prodi & daftar matkul Mahasiswa**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 1331, 1577–1585)
  - **Detail:** Jika admin mengetik kelas tanpa awalan `TI`/`TMD`/`TMJ`/`RKS` (mis. `"3C"`), mata kuliah tidak muncul saat difilter per Prodi. Jika salah spasi (mis. `"TI3C"` vs `"TI 3C"`), mata kuliah tidak tampil di akun mahasiswa kelas `TI 3C`.

- [ ] **11. Mengubah kompetensi atau menonaktifkan butir pertanyaan yang sudah dijawab tidak menghitung ulang skor di `edom_pengisian`**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 2223–2275, 2636–2679)
  - **Detail:** Skor di `edom_pengisian` tetap menyimpan snapshot lama, sedangkan *Rincian Nilai per Butir* memakai struktur/status `edom_pertanyaan` terbaru, sehingga nilai kedua tampilan bisa berbeda setelah admin mengubah butir.

- [ ] **12. Kritik & Saran di Dashboard Dosen terpotong, dan 4 judul kompetensi di `pnlAspects` terpotong pada lebar minimum `1100px`**
  - **File:** `WinFormsApp1/dashboard_dosen.vb` (baris 458–496), `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 560–569, 654–763)
  - **Detail:** Kolom `colFSaran` tidak mengaktifkan `WrapMode = True` dan tinggi baris fix `40px` sehingga masukan mahasiswa panjang terpotong dan tidak bisa diklik untuk melihat detail penuh. Pada lebar minimum `1100px`, 4 kolom judul di `pnlAspects` menyempit (~118px/kolom) dan memotong teks *"Kompetensi Kepribadian"*, dll. Selain itu `pnlMainContent` dan `pnlStatistikView` sama-sama `AutoScroll = True` (nested scroll) dan bagian respon/tombol *Rincian Butir* tersembunyi jauh di bawah grafik (648px).

- [ ] **13. Teks nama matkul/dosen di kartu `Pengisian EDOM` bisa menabrak badge status, & kolom `"Aksi"` di `Dashboard` Mahasiswa tidak tampak seperti tombol**
  - **File:** `WinFormsApp1/pengisianEdom.vb` (baris 122–214), `WinFormsApp1/Dashboard.vb` (baris 295–315), `WinFormsApp1/Dashboard.Designer.vb` (baris 348–354)
  - **Detail:** Di `Pengisian EDOM`, `lblNama` & `lblMatkul` tidak dibatasi lebarnya (`MaximumSize`) sehingga menabrak `lblStatus` saat nama dosen/matkul panjang di window sempit. Di `Dashboard` Mahasiswa, kolom `Aksi` (`"Isi Evaluasi"`) adalah sel teks biasa (bukan tombol/link, tanpa kursor tangan) dan klik hanya merespons tepat di kolom ke-4.

- [ ] **14. Menutup `FormEvaluasiEdom` (`Batal` / `X` / `Esc`) langsung membuang jawaban tanpa konfirmasi**
  - **File:** `WinFormsApp1/FormEvaluasiEdom.vb` (baris 318–321), `WinFormsApp1/FormEvaluasiEdom.Designer.vb` (baris 183)
  - **Detail:** Jika mahasiswa/presenter tidak sengaja menekan `Esc` atau klik `Batal` saat sudah mengisi sebagian dari 27 butir, semua input langsung hilang tanpa dialog konfirmasi.

- [ ] **15. Inkonsistensi skala & label metrik di Portal Dosen**
  - **File:** `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 617–763), `WinFormsApp1/FormRincianButir.vb` (baris 213–219), `WinFormsApp1/DatabaseHelper.vb` (baris 1889)
  - **Detail:** 4 skor kompetensi (skala 1–5) tampil tanpa keterangan `/ 5.00` di samping Indeks Kinerja `/ 100`. Predikat Fuzzy memakai 3 level (*Baik, Cukup, Kurang*) sedangkan *Rincian per Butir* memakai 4 level (*Sangat Baik, Baik, Cukup, Perlu Evaluasi*). Kartu `TOTAL MAHASISWA` menjumlahkan per MK (jika 1 dosen mengajar 2 MK di kelas 5 orang, tertulis `10`—lebih akurat dilabeli *Target Evaluasi / Responden*).

- [ ] **16. Fallback login hardcoded (`admin`/`dosen`) tetap lolos walau MySQL mati atau dosen terkait sudah dihapus**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 1195–1218, 1696–1747)
  - **Detail:** Login `admin`/`admin123` dan `dosen`/`dosen123` tetap mengembalikan role meski DB mati atau dosen *Asep Taufik Muharram* dihapus oleh Admin, sehingga error baru muncul di dashboard tujuan (*"Profil dosen tidak ditemukan"*).

---

## Minor

- [ ] **17. Title bar jendela Portal Dosen masih bertuliskan `"dashboard_dosen"`**
  - **File:** `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 1330–1340)
  - **Detail:** Properti `Text` form belum diisi (seharusnya mis. `"EDOM - Dashboard Dosen"`).

- [ ] **18. Pesan `"Lupa password?"` di halaman Login mencantumkan kata `"belum tersedia"`**
  - **File:** `WinFormsApp1/Form1.vb` (baris 574–579)
  - **Detail:** Lebih profesional langsung mengarahkan ke Admin/Akademik Program Studi tanpa menyebut fitur *"belum tersedia"* saat demo.

- [ ] **19. Dropdown `Filter predikat` di `FormRincianButir` terlalu sempit (`230px`)**
  - **File:** `WinFormsApp1/FormRincianButir.Designer.vb` (baris 266), `WinFormsApp1/FormRincianButir.vb` (baris 115)
  - **Detail:** Teks seperti `"Sangat Baik (>= 4.50) - 27 butir"` terpotong di dalam combobox.

- [ ] **20. Tooltip Grafik Fuzzy tidak membedakan 2 kompetensi dengan skor sama & titik hover aturan aktif tanpa marker visual**
  - **File:** `WinFormsApp1/FuzzyTsukamotoChartControl.vb` (baris 256–276, 547–566)
  - **Detail:** Jika 2 kompetensi bernilai identik, garis vertikal bertumpuk dan hover hanya menampilkan tooltip kompetensi pertama. Pada grafik output, area hover aturan (`14x14px`) belum memiliki titik/dot visual sebagai penanda interaktif.

- [ ] **21. Ringkasan `Progres EDOM` tidak mengikuti filter, tabel `Butir Pertanyaan` bisa di-sort, dan input pertanyaan menerima `Enter`**
  - **File:** `WinFormsApp1/AdminDashboard.vb` (baris 183–184), `WinFormsApp1/AdminDashboard.Designer.vb` (baris 1175–1310)
  - **Detail:** Ringkasan mahasiswa selesai tetap menampilkan angka global walau filter Prodi diubah; klik header kolom `dgvPertanyaan` mengacak urutan nomor; `txtPTeks` menerima newline (`Enter`) di tengah teks pertanyaan; dan nomor urut butir nonaktif tetap tampil nomor angka (mis. `27`).

- [ ] **22. Inkonsistensi istilah (`NIP` vs `NIDN`), tombol refresh (`Muat ulang` vs `Segarkan`), dan tampilan `| Ruang -`**
  - **File:** `WinFormsApp1/dashboard_dosen.vb` (baris 70), `WinFormsApp1/AdminDashboard.Designer.vb` (baris 550, 740), `WinFormsApp1/pengisianEdom.vb` (baris 133), `WinFormsApp1/FormEvaluasiEdom.vb` (baris 35–36)
  - **Detail:** Halaman Login memakai istilah **NIP**, sementara Dashboard Dosen & Admin memakai **NIDN** padahal datanya NIP 18 digit; Admin memakai `"Muat ulang"` sedangkan Mahasiswa & Dosen memakai `"Segarkan"`; seluruh 329 MK memiliki `ruang = NULL` sehingga semua kartu mahasiswa menampilkan `"| Ruang -"` (lebih rapi jika disembunyikan bila kosong).

---

## Sudah Teratasi di Pull Terbaru (`2b98896`)

- [x] Login NIP untuk 10 dosen pengampu TI 3C + gelar lengkap
- [x] Bar filter & tombol `Segarkan` di Dashboard Dosen tabrakan pada lebar `1100px`
- [x] `MinimumSize` halaman `pengisianEdom` diturunkan dari `1255x918` ke `1180x760`
- [x] Logout dari `pengisianEdom` tidak memanggil `LoginForm.PrepareForLogout()`
- [x] Empty state tabel `Dashboard` Mahasiswa saat semua evaluasi sudah selesai diisi
- [x] Alignment opsi `chkIngatSaya`, `lnkForgotPassword`, dan teks error `"NIM / NIP"` di Login
- [x] Sidebar bevel `Fixed3D` diseragamkan flat, sapaan `"kamu"` diganti formal, dan typo `"Faadhila"` di SQL disamakan

