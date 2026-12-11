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

- [ ] **8. Form `Dosen & Mata Kuliah` (Admin): bisa membuat data duplikat, tanpa tombol `"Kosongkan"`, tanpa notifikasi sukses, dan tombol `"Tambah"` tetap aktif saat edit**
  - **File:** `WinFormsApp1/AdminDashboard.vb` (baris 360–591), `WinFormsApp1/DatabaseHelper.vb` (baris 1730–1743, 1906–1951)
  - **Detail:** Tidak ada proteksi duplikat nama dosen (ketika NIP kosong) maupun duplikat mata kuliah `(nama, kelas, dosen_id, periode)`. Karena tombol hijau utama **Tambah mata kuliah** tetap aktif saat memilih baris untuk edit, salah klik langsung menciptakan mata kuliah kembar. Tidak ada tombol *Kosongkan* dan tidak ada pesan sukses setelah simpan/tambah/hapus.

- [ ] **9. Tidak ada pencarian/filter di tabel Kelola Dosen (61 baris) & Mata Kuliah (329 baris), serta belum ada kelola akun & rekap skor di Admin** *(Sebagian)*
  - **File:** `WinFormsApp1/AdminDashboard.Designer.vb`, `WinFormsApp1/DatabaseHelper.vb` (baris 689–717)
  - **Detail:** 42 kelas di luar `TI 3C` kini sudah memiliki masing-masing 1 akun mahasiswa (`mahasiswa<kelas>` / `12345`) sehingga progres Prodi lain (`TMD`, `TMJ`, `RKS`) tidak lagi `0 / 0`. Namun pencarian/filter di tabel Kelola Dosen & Mata Kuliah serta menu kelola akun dan rekap skor dosen di Admin belum dibuat.

- [ ] **10. Input `Kelas` bebas di Admin bisa memutus sinkronisasi dengan filter Prodi & daftar matkul Mahasiswa**
  - **File:** `WinFormsApp1/DatabaseHelper.vb`
  - **Detail:** Jika admin mengetik kelas tanpa awalan `TI`/`TMD`/`TMJ`/`RKS` (mis. `"3C"`), mata kuliah tidak muncul saat difilter per Prodi. Jika salah spasi (mis. `"TI3C"` vs `"TI 3C"`), mata kuliah tidak tampil di akun mahasiswa kelas `TI 3C`.

- [ ] **11. Mengubah kompetensi atau menonaktifkan butir pertanyaan yang sudah dijawab tidak menghitung ulang skor di `edom_pengisian`**
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 2965–3008)
  - **Detail:** Skor di `edom_pengisian` tetap menyimpan snapshot lama, sedangkan *Rincian Nilai per Butir* memakai struktur/status `edom_pertanyaan` terbaru, sehingga nilai kedua tampilan bisa berbeda setelah admin mengubah butir.

- [x] **12. Kritik & Saran di Dashboard Dosen terpotong, dan 4 judul kompetensi di `pnlAspects` terpotong pada lebar minimum `1100px`**
  - **File:** `WinFormsApp1/dashboard_dosen.vb`, `WinFormsApp1/dashboard_dosen.Designer.vb`
  - **Status Fix:** `colFSaran` diaktifkan `WrapMode = True` dengan `AutoSizeRowsMode = AllCells` serta popup detail saat baris diklik; 4 label judul kompetensi di `pnlAspects` menggunakan `Dock = Fill` dengan tinggi baris `40px` di posisi `(270, 20)` agar otomatis wrap rapi tanpa terpotong di lebar `1100px`; `pnlMainContent.AutoScroll` dimatikan agar tidak terjadi nested scroll; ditambahkan pemisah `pnlSpacerMetrics` (`14px`) antara 4 kartu metrik dan `Indeks Kinerja Dosen`, serta tombol `Rincian Nilai per Butir` dipusatkan di tab *Mata Kuliah Diajar*.

- [ ] **13. Teks nama matkul/dosen di kartu `Pengisian EDOM` bisa menabrak badge status, & kolom `"Aksi"` di `Dashboard` Mahasiswa tidak tampak seperti tombol**
  - **File:** `WinFormsApp1/pengisianEdom.vb` (baris 122–214), `WinFormsApp1/Dashboard.vb` (baris 303–321), `WinFormsApp1/Dashboard.Designer.vb` (baris 348–354)
  - **Detail:** Di `Pengisian EDOM`, `lblNama` & `lblMatkul` tidak dibatasi lebarnya (`MaximumSize`) sehingga menabrak `lblStatus` saat nama dosen/matkul panjang di window sempit. Di `Dashboard` Mahasiswa, kolom `Aksi` (`"Isi Evaluasi"`) adalah sel teks biasa dan klik hanya merespons di kolom ke-4.

- [ ] **14. Menutup `FormEvaluasiEdom` (`Batal` / `X` / `Esc`) langsung membuang jawaban tanpa konfirmasi**
  - **File:** `WinFormsApp1/FormEvaluasiEdom.vb` (baris 349–352), `WinFormsApp1/FormEvaluasiEdom.Designer.vb` (baris 183)
  - **Detail:** Jika mahasiswa/presenter tidak sengaja menekan `Esc` atau klik `Batal` saat sudah mengisi sebagian dari 27 butir, semua input langsung hilang tanpa dialog konfirmasi.

- [ ] **15. Inkonsistensi skala & label metrik di Portal Dosen**
  - **File:** `WinFormsApp1/dashboard_dosen.Designer.vb` (baris 617–763), `WinFormsApp1/FormRincianButir.vb` (baris 213–219), `WinFormsApp1/DatabaseHelper.vb`
  - **Detail:** 4 skor kompetensi (skala 1–5) tampil tanpa keterangan `/ 5.00` di samping Indeks Kinerja `/ 100`. Predikat Fuzzy memakai 3 level (*Baik, Cukup, Kurang*) sedangkan *Rincian per Butir* memakai 4 level (*Sangat Baik, Baik, Cukup, Perlu Evaluasi*). Kartu `TOTAL MAHASISWA` menjumlahkan per MK (jika 1 dosen mengajar 2 MK di kelas 5 orang, tertulis `10`).

- [ ] **16. Fallback login hardcoded (`admin`) tetap lolos walau MySQL mati** *(Sebagian)*
  - **File:** `WinFormsApp1/DatabaseHelper.vb` (baris 1503–1515)
  - **Detail:** Fallback hardcoded `"dosen"` sudah dihapus (Pak Asep wajib lewat DB menggunakan NIP `198410282019031005`), namun fallback hardcoded `"admin"`/`"admin123"` masih lolos saat DB mati.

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

- [ ] **20. Tooltip Grafik Fuzzy tidak membedakan 2 kompetensi dengan skor sama & titik hover aturan aktif tanpa marker visual**
  - **File:** `WinFormsApp1/FuzzyTsukamotoChartControl.vb` (baris 256–276, 547–566)
  - **Detail:** Jika 2 kompetensi bernilai identik, garis vertikal bertumpuk dan hover hanya menampilkan tooltip kompetensi pertama. Pada grafik output, area hover aturan (`14x14px`) belum memiliki titik/dot visual sebagai penanda interaktif.

- [ ] **21. Ringkasan `Progres EDOM` tidak mengikuti filter, tabel `Butir Pertanyaan` bisa di-sort, dan input pertanyaan menerima `Enter`**
  - **File:** `WinFormsApp1/AdminDashboard.vb` (baris 183–184), `WinFormsApp1/AdminDashboard.Designer.vb` (baris 1175–1310)
  - **Detail:** Ringkasan mahasiswa selesai tetap menampilkan angka global walau filter Prodi diubah; klik header kolom `dgvPertanyaan` mengacak urutan nomor; `txtPTeks` menerima newline (`Enter`) di tengah teks pertanyaan; dan nomor urut butir nonaktif tetap tampil nomor angka (mis. `27`).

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
