# Daftar Audit Bug EDOM (Alur Bisnis & UI/UX untuk Demo Dosen)

> **Basis audit:** Commit `2b98896` (`Update semester genap`) dan pembaruan lanjutan lokal
> **Cara pakai:** Ubah `[ ]` menjadi `[x]` setelah bug diperbaiki dan diuji ulang.

---

## Kritis

- [ ] **1. Anomali Perhitungan Fuzzy Tsukamoto: nilai `3.00` semua menghasilkan `Z = 75.00`, sedangkan `3.10-3.80` malah turun jadi `71.17-73.24`**
  - **File:** `edom.py` (baris 59–66, 215–221), `WinFormsApp1/DatabaseHelper.vb` (baris 2510–2532)
  - **Detail:** Update `58ad6f9` mengubah batas `z <= 75` menjadi `Cukup` (jadi `3.00` sekarang berpredikat `Cukup`), namun kurva `z_cukup` tetap membuat `3.00` bernilai `Z = 75.00`, sedangkan `3.10` -> `71.17 (Cukup)`, `3.50` -> `73.16 (Cukup)`, `3.80` -> `73.24 (Cukup)`. Terjadi karena `z_cukup(1.0) = 75.0` menyentuh batas bawah predikat `"Baik"`.

- [x] **2. Data sample `edom_pengisian` tidak memiliki `edom_jawaban` -> Rincian Butir & form "Lihat / Ubah Evaluasi" kosong, skor tidak sinkron**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 1237–1489, 2567–2580, 2794–2807), `WinFormsApp1/FormRincianButir.vb`, `WinFormsApp1/FormEvaluasiEdom.vb`
  - **Status Fix:** Sudah ditambahkan `GetSampleJawabanPreset` & `BackfillJawabanPengisianLama` (dan otomatis dijalankan ulang sebelum `GetRataRataPerButir` serta `GetJawabanEdom`) sehingga rincian 27 butir selalu terisi dan sinkron.

- [x] **3. `AdminDashboard` masih `MinimumSize(1255, 918)` & `FormEvaluasiEdom` fixed height `760px` -> UI terpotong di proyektor / laptop scaling 125%–150%**
  - **File:** `WinFormsApp1/AdminDashboard.Designer.vb`, `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/FormEvaluasiEdom.Designer.vb`, `WinFormsApp1/FormEvaluasiEdom.vb`
  - **Status Fix:** `AdminDashboard` diubah ke `ClientSize(1240, 740)`, `MinimumSize(960, 600)`, menyesuaikan `Screen.WorkingArea` saat load, mengaktifkan `AutoScroll` dengan `MinimumSize` panel isi, dan tombol `Logout` ditambatkan di bawah sidebar. `FormEvaluasiEdom` diubah ke `ClientSize(720, 620)`, `FormBorderStyle.Sizable`, `MaximizeBox = True`, `MinimumSize(540, 460)`, menyesuaikan `WorkingArea`, serta menata ulang lebar butir saat resize.

- [x] **4. Kolom `"Status Evaluasi"` di tab Mata Kuliah Diajar (Dosen) menyesatkan — dihitung dari `% partisipasi`, bukan skor nilai**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 2122–2175), `WinFormsApp1/dashboard_dosen.Designer.vb`, `WinFormsApp1/dashboard_dosen.vb`
  - **Status Fix:** `Status Evaluasi` di `GetStatistikEdomDosen` kini dihitung dari skor Fuzzy Tsukamoto per mata kuliah (`Baik (<Z>)`, `Cukup (<Z>)`, `Kurang (<Z>)`, `Belum Ada Pengisian`) dengan pewarnaan predikat. Akses **Rincian Nilai per Butir** dipusatkan khusus di tab *Mata Kuliah Diajar* (tombol header `Rincian Nilai per Butir` + kolom link `Lihat Butir`).

- [x] **5. Filter `Mata Kuliah` & `Kelas` di Portal Dosen tidak berfungsi saat di tab `"Mata Kuliah Diajar"` & petunjuk klik tidak sesuai**
  - **File:** `WinFormsApp1/dashboard_dosen.vb` (baris 283–358, 462–486), `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 1004, 1135)
  - **Status Fix:** Tabel `dgvMataKuliahDiajar` kini tersaring otomatis oleh dropdown `Periode`, `Mata Kuliah`, dan `Kelas`, interaksi diubah menjadi **1× klik** (`CellClick`), kolom link `Rincian Butir` (`Lihat Butir`) ditambahkan untuk buka rincian langsung, dan teks petunjuk `lblMkViewSub` diperbarui.

- [ ] **6. Akun login NIP baru tersedia untuk 10 dosen TI 3C — 51 dosen lain & dosen baru yang ditambah Admin tetap tidak bisa login**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 564–639, 1730–1735)
  - **Detail:** Jika saat demo dosen meminta menguji login pakai NIP dosen di luar 10 pengampu TI 3C atau dosen yang baru ditambahkan melalui menu Admin (`AddDosen`), login gagal karena akun di tabel `users` tidak otomatis dibuatkan.

---

## Sedang

- [x] **7. Header `Dashboard` Mahasiswa tabrakan saat window mendekati `MinimumSize (1100px)`**
  - **File:** `WinFormsApp1/Dashboard.Designer.vb`, `WinFormsApp1/Dashboard.vb`
  - **Status Fix:** `MinimumSize` diatur ke `1100 x 720`; `lblWelcome` dan `lblInfo` memakai anchor `Top Or Left Or Right` dengan `AutoEllipsis = True` dan lebar terkunci di kiri kontrol `Periode:`, ditambah `ToolTip` nama/info lengkap sehingga tidak pernah bertabrakan di lebar `1100px`.

- [x] **8. Form `Dosen & Mata Kuliah` (Admin): bisa membuat data duplikat, tanpa tombol `"Kosongkan"`, tanpa notifikasi sukses, dan tombol `"Tambah"` tetap aktif saat edit**
  - **File:** `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/AdminDashboard.Designer.vb`, `WinFormsApp1/DatabaseHelper.vb`
  - **Status Fix:** Ditambahkan proteksi duplikat di `DatabaseHelper` (`CekDosenDuplikat`: NIP unik, nama dosen sama diperbolehkan hanya jika NIP berbeda dan ditolak jika NIP kosong; `CekMataKuliahDuplikat`: kombinasi `(nama, kelas, dosen_id, periode)` unik dengan tetap mengizinkan team teaching beda dosen & beda semester). Ditambahkan tombol **`Kosongkan`** pada panel Dosen & Mata Kuliah dalam `FlowLayoutPanel` adaptif, tombol **`Tambah`** otomatis nonaktif (warna redup) selama mode edit, serta popup **`MessageBox.Show`** informasi setiap kali Tambah/Simpan/Hapus berhasil.

- [x] **9. Tidak ada pencarian/filter di tabel Kelola Dosen (61 baris) & Mata Kuliah (329 baris), serta belum ada kelola akun & rekap skor di Admin**
  - **File:** `WinFormsApp1/AdminDashboard.Designer.vb`, `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/DatabaseHelper.vb`
  - **Status Fix:** Ditambahkan pencarian instan **Nama/NIP** pada tabel Kelola Dosen serta filter **Prodi + pencarian Nama MK/Kelas/Dosen** pada tabel Kelola Mata Kuliah (lengkap dengan penghitung hasil & clear edit-mode aman saat baris tersaring keluar). Ditambahkan menu baru **Rekap Skor Dosen** (agregasi per dosen per periode & Prodi, filter predikat & cari Nama/NIP, nilai 4 kompetensi + Indeks Fuzzy Tsukamoto Z sinkron 100% dengan Portal Dosen, serta akses 1-klik **Lihat Butir** ke `FormRincianButir`). Ditambahkan menu baru **Kelola Akun** untuk semua 3 role (`admin`, `dosen`, `mahasiswa`) lengkap dengan tambah, edit, reset password opsional, tampilkan password, hapus (cascade aman untuk mahasiswa & mempertahankan master dosen), filter role & cari, serta proteksi anti hapus/ubah role akun admin yang sedang login maupun admin terakhir.

- [x] **10. Input `Kelas` bebas di Admin bisa memutus sinkronisasi dengan filter Prodi & daftar matkul Mahasiswa**
  - **File:** `WinFormsApp1/DatabaseHelper.vb`, `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/AdminDashboard.Designer.vb`
  - **Status Fix:** Ditambahkan `DatabaseHelper.NormalisasiDanValidasiKelas` yang mewajibkan awalan kode prodi resmi (`TI`, `TMD`, `TMJ`, `RKS`, termasuk variasi kerjasama seperti `TI-CCIT 1A`, `TMD-LZPU 1A`, `TI-MSU 1A`) serta menormalisasi spasi/kapitalisasi otomatis (mis. `"TI3C"`, `"ti 3 c"`, `"TI-3C"` → `"TI 3C"` dengan `prodi = "TI"`, `"ti-ccit1a"` → `"TI-CCIT 1A"`). Diterapkan di validasi UI & backend untuk **Kelola Mata Kuliah** (`AddMataKuliah`/`UpdateMataKuliah`, sebelum cek duplikat) dan **Kelola Akun** mahasiswa (`ValidasiAkunInput`), dilengkapi `ToolTip` format kelas serta `GetDaftarKelas` gabungan `mata_kuliah` & `users`.

- [x] **11. Mengubah kompetensi atau menonaktifkan butir pertanyaan yang sudah dijawab tidak menghitung ulang skor di `edom_pengisian`**
  - **File:** `WinFormsApp1/DatabaseHelper.vb`, `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/FormRincianButir.vb`
  - **Status Fix:** Ditambahkan `HitungUlangSkorPengisian` di dalam transaksi `UpdatePertanyaanEdom` (didahului `BackfillJawabanPengisianLama`) yang otomatis menghitung ulang `skor_pedagogik`, `skor_profesional`, `skor_kepribadian`, `skor_sosial`, dan `nilai_rata_rata` di `edom_pengisian` dari jawaban butir aktif (`edom_jawaban`) tanpa mengubah timestamp `diisi_pada` setiap kali status `aktif` atau `kompetensi` butir aktif berubah. Presisi `GetRataRataPerButir` juga dinaikkan ke 6 desimal (dengan `PredikatButir` tetap membulatkan ke 2 desimal) untuk menghilangkan selisih *double-rounding* `0.01`, sehingga **Dashboard Dosen**, **Rincian Nilai per Butir**, **Rekap Skor Admin**, dan **Dashboard Mahasiswa** sinkron 100% (`0.00`).

- [x] **12. Kritik & Saran di Dashboard Dosen terpotong, dan 4 judul kompetensi di `pnlAspects` terpotong pada lebar minimum `1100px`**
  - **File:** `WinFormsApp1/dashboard_dosen.vb`, `WinFormsApp1/dashboard_dosen.Designer.vb`
  - **Status Fix:** `colFSaran` diaktifkan `WrapMode = True` dengan `AutoSizeRowsMode = AllCells` serta popup detail saat baris diklik; 4 label judul kompetensi di `pnlAspects` menggunakan `Dock = Fill` dengan tinggi baris `40px` di posisi `(270, 20)` agar otomatis wrap rapi tanpa terpotong di lebar `1100px`; `pnlMainContent.AutoScroll` dimatikan agar tidak terjadi nested scroll; ditambahkan pemisah `pnlSpacerMetrics` (`14px`) antara 4 kartu metrik dan `Indeks Kinerja Dosen`, serta tombol `Rincian Nilai per Butir` dipusatkan di tab *Mata Kuliah Diajar*.

- [x] **13. Teks nama matkul/dosen di kartu `Pengisian EDOM` bisa menabrak badge status, & kolom `"Aksi"` di `Dashboard` Mahasiswa tidak tampak seperti tombol**
  - **File:** `WinFormsApp1/pengisianEdom.vb`, `WinFormsApp1/Dashboard.vb`, `WinFormsApp1/Dashboard.Designer.vb`
  - **Status Fix:** Di `pengisianEdom.vb` ditambahkan `LayoutDosenCard` & `ComputeCardWidth` yang membatasi lebar teks `lblNama` & `lblMatkul` dengan jarak aman `≥ 20px` dari `lblStatus`, membungkus multi-baris otomatis (*word-wrap*) sambil menyesuaikan tinggi kartu dan posisi vertikal badge/tombol saat load maupun resize (termasuk mematikan scrollbar horizontal dan berbagi font GDI agar tidak bocor). Di `Dashboard.vb` & `Dashboard.Designer.vb`, proporsi 4 kolom tabel diseimbangkan, kolom `Status Evaluasi` diberi warna amber tegas, kolom `Aksi` digambar sebagai tombol pill hijau `#1E3B33` (`CellPainting`) dengan efek hover `#2E5248` dan kursor tangan (`Cursors.Hand`), serta klik di seluruh kolom baris langsung membuka `FormEvaluasiEdom`.

- [x] **14. Menutup `FormEvaluasiEdom` (`Batal` / `X` / `Esc`) langsung membuang jawaban tanpa konfirmasi**
  - **File:** `WinFormsApp1/FormEvaluasiEdom.vb`
  - **Status Fix:** Ditambahkan perbandingan snapshot awal (`_jawabanAwal`, `_saranAwal`) melalui `AdaPerubahanBelumDisimpan()` serta penjaga terpadu di `FormEvaluasiEdom_FormClosing` (mencakup `CloseReason.UserClosing` untuk tombol `X`/`Alt+F4` dan `CloseReason.None` untuk `DialogResult.Cancel` dari tombol `Batal`/`Esc`, tanpa memicu konfirmasi ganda, dengan default tombol `No`/`Tidak` agar tidak sengaja tertutup). Jika belum ada perubahan (termasuk saat membuka *Lihat / Ubah Evaluasi* tanpa mengedit atau saat perubahan dikembalikan ke nilai awal) atau saat simpan berhasil (`_tersimpan = True`), form langsung tertutup mulus tanpa dialog; selama proses simpan berlangsung (`_sedangMenyimpan = True`), penutupan sementara dicegah.

- [x] **15. Inkonsistensi skala & label metrik di Portal Dosen**
  - **File:** `WinFormsApp1/dashboard_dosen.Designer.vb`, `WinFormsApp1/dashboard_dosen.vb`, `WinFormsApp1/FormRincianButir.vb`, `WinFormsApp1/FormRincianButir.Designer.vb`, `WinFormsApp1/DatabaseHelper.vb`
  - **Status Fix:** Keempat skor kompetensi di `pnlScoreCard` (`Pedagogik`, `Profesional`, `Kepribadian`, `Sosial`) kini menampilkan keterangan skala `/ 5.00` (diposisikan dinamis tepat di sebelah nilai dan aman di `1100×750`, plus tinggi baris judul kompetensi diperbesar agar wrap 2 baris tidak terpotong) serta header kolom skor tabel diperjelas menjadi `Skor (1-5)` / `Rata-rata (1-5)` agar kontras jelas dengan Indeks Kinerja `/ 100`. Predikat di `FormRincianButir` diselaraskan ke **3 tingkat yang sama dengan Fuzzy Tsukamoto** (`>= 4.00 Baik`, `3.00–3.99 Cukup`, `< 3.00 Kurang`) lengkap dengan pewarnaan semantik, tampilan `/ 5.00` pada ringkasan, dan keterangan pemetaan skala `1–5` vs `0–100` di footer (serta `MinimumWidth` kolom agar `Responden` tidak terpotong di `760×560`). Kartu metrik pertama diubah dari `TOTAL MAHASISWA` menjadi **`TARGET EVALUASI`** dengan sub-label adaptif (`Target pengisian per MK` / `Target pengisian sesuai filter`, atau `Per MK (N mhs unik)` via `DosenEdomStatistik.JumlahMahasiswaUnik` saat dosen mengajar ≥ 2 MK di kelas yang sama) disertai tooltip penjelasan.

- [x] **16. Fallback login hardcoded (`admin`) tetap lolos walau MySQL mati**
  - **File:** `WinFormsApp1/DatabaseHelper.vb`
  - **Status Fix:** Seluruh fallback login hardcoded (`admin`/`admin123`) dihapus dari `DatabaseHelper.Login` sehingga semua role (`admin`, `dosen`, `mahasiswa`) wajib terautentikasi melalui tabel `users` di MySQL. `DescribeError` diperbarui menangani kode koneksi gagal (`0, 1042, 2002, 2003, 2006, 2013` / *"Unable to connect"*) agar langsung menampilkan pesan ramah *"Database tidak bisa dihubungi. Pastikan MySQL di Laragon sudah berjalan, lalu coba lagi."* di halaman Login. `ResolveConnectionString` juga hanya meng-cache connection string yang berhasil tersambung sehingga saat MySQL dinyalakan kembali, login langsung pulih tanpa restart aplikasi; dan `EnsureAccount` tidak membuat ulang akun `admin` bawaan bila sudah ada akun admin lain di database.

---

## Minor

- [x] **17. Title bar jendela Portal Dosen masih bertuliskan `"dashboard_dosen"`**
  - **File:** `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 1379)
  - **Status Fix:** Properti `Text` form sudah diatur menjadi `"EDOM - Dashboard Dosen"`.

- [x] **18. Pesan `"Lupa password?"` di halaman Login mencantumkan kata `"belum tersedia"`**
  - **File:** `WinFormsApp1/Form1.vb`, `WinFormsApp1/Form1.Designer.vb`
  - **Status Fix:** Fitur dan link `"Lupa password?"` (`lnkForgotPassword`) sudah dihapus seluruhnya dari halaman Login, dan posisi `chkIngatSaya` disejajarkan ke tepi kanan input.

- [ ] **19. Dropdown `Filter predikat` di `FormRincianButir` terlalu sempit (`230px`)**
  - **File:** `WinFormsApp1/FormRincianButir.Designer.vb` (baris 266), `WinFormsApp1/FormRincianButir.vb` (baris 115)
  - **Detail:** Teks seperti `"Sangat Baik (>= 4.50) - 27 butir"` terpotong di dalam combobox.

- [x] **20. Tooltip Grafik Fuzzy tidak membedakan 2 kompetensi dengan skor sama & titik hover aturan aktif tanpa marker visual**
  - **File:** `WinFormsApp1/FuzzyTsukamotoChartControl.vb`, `WinFormsApp1/dashboard_dosen.Designer.vb`
  - **Status Fix:** Kompetensi dengan skor/posisi X identik pada grafik input kini dikelompokkan sehingga garis vertikal tiap kompetensi tampil berdampingan (*ribbon* multi-warna yang tetap jelas hingga tepi `1.00`/`5.00`) dan *hover* pada garis maupun *tag pill* (`Ped`/`Prof`/`Kep`/`Sos`) menampilkan seluruh kompetensi yang berada di titik tersebut secara bersamaan (termasuk dukungan 4 kompetensi identik). Pada grafik output, setiap titik aturan aktif kini digambar dengan dot marker visual (lingkaran warna + halo putih + efek sorot & garis siku tegas saat *hover*, lengkap dengan legenda `Titik aturan aktif` serta penghindaran otomatis badge `Z` agar tidak menutup dot), kursor berubah menjadi `Cursors.Hand`, margin kanan legenda diperlebar agar teks `Baik` tidak terpotong di lebar `1100px`, dan `UseMnemonic = False` diterapkan pada `lblFuzzyTitle` & `lblFeedbackTitle` agar karakter `&` tampil utuh.

- [x] **21. Ringkasan `Progres EDOM` tidak mengikuti filter, tabel `Butir Pertanyaan` bisa di-sort, dan input pertanyaan menerima `Enter`**
  - **File:** `WinFormsApp1/DatabaseHelper.vb`, `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/AdminDashboard.Designer.vb`
  - **Status Fix:** `GetRingkasanProgres` kini menghitung agregat `TotalMahasiswa` dan `MahasiswaSelesai` per prodi (`RingkasanProgres.PerProdi`) dan `RenderProgres` menyesuaikan teks `lblProgresSummary` sesuai dropdown **Program Studi** (dengan anchor & tinggi wrap aman agar tidak menabrak `lblLastUpdated` pada `960×600`). Seluruh 5 kolom `dgvPertanyaan` dinonaktifkan sorting-nya (`SortMode = NotSortable`), input `txtPTeks` menolak `Enter` (`KeyDown` + sanitasi *paste* multi-baris di `TextChanged` & `ValidasiTeksPertanyaan`), dan butir berstatus **Nonaktif** kini menampilkan `-` pada kolom `No` dengan pesan pemilihan/konfirmasi hapus yang konsisten.

- [x] **22. Inkonsistensi istilah (`NIP` vs `NIDN`), tombol refresh (`Muat ulang` vs `Segarkan`), dan tampilan `| Ruang -`**
  - **File:** `WinFormsApp1/Dashboard.Designer.vb`, `WinFormsApp1/pengisianEdom.Designer.vb`, `WinFormsApp1/pengisianEdom.vb`, `WinFormsApp1/dashboard_dosen.Designer.vb`, `WinFormsApp1/dashboard_dosen.vb`, `WinFormsApp1/AdminDashboard.Designer.vb`, `WinFormsApp1/AdminDashboard.vb`, `WinFormsApp1/FormEvaluasiEdom.vb`, `WinFormsApp1/DatabaseHelper.vb`
  - **Status Fix:** Seluruh keterangan **`NIDN`** diubah ke **`NIP`**; seluruh tombol refresh diseragamkan menjadi **`Muat ulang`** (`Dashboard`, `Pengisian EDOM`, `Portal Dosen`, `Admin`); tampilan & input **`Ruang`** dihapus dari kartu, tabel, serta form evaluasi/admin.

---

## Sudah Teratasi di Pull & Pembaruan Terbaru

- [x] Login NIP untuk 10 dosen pengampu TI 3C + gelar lengkap (termasuk akun Pak Asep memakai NIP `198410282019031005`)
- [x] Bar filter & tombol `Muat ulang` di Dashboard Dosen responsif pada lebar `1100px`
- [x] `MinimumSize` halaman `pengisianEdom` diturunkan dari `1255x918` ke `1180x760`
- [x] Logout dari `pengisianEdom` tidak memanggil `LoginForm.PrepareForLogout()`
- [x] Empty state tabel `Dashboard` Mahasiswa saat semua evaluasi sudah selesai diisi
- [x] Alignment opsi `chkIngatSaya` dan teks error `"NIM / NIP"` di Login, serta penghapusan link `"Lupa password?"`
- [x] Sidebar bevel `Fixed3D` diseragamkan flat, sapaan `"kamu"` diganti formal, dan typo `"Faadhila"` di SQL disamakan
- [x] Penambahan 1 akun mahasiswa per kelas di luar `TI 3C` (42 kelas) + perbaikan duplikasi daftar mata kuliah akun mahasiswa
- [x] Perbaikan *ghost border* kartu ringkasan `Dashboard` Mahasiswa saat *full screen* / resize & perbaikan tombol `Logout` `AdminDashboard` menempel di bawah sidebar
- [x] Pemisahan kartu metrik & `Indeks Kinerja Dosen` (`pnlSpacerMetrics`) serta pemusatan tombol `Rincian Nilai per Butir` hanya di tab `Mata Kuliah Diajar`
- [x] Bug #2, #3, #4, #5, #7, #12, #17, #18, dan #22 di atas terverifikasi selesai (`Build succeeded`)
