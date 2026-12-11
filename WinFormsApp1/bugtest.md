# Panduan Test Manual Bug EDOM (Sebelum & Sesudah Perbaikan)

> **Acuan:** [bugs.md](bugs.md) (basis commit `242947a` — *fiks bug 3, 4, 5, 7, 12, 22*)
> **Cakupan:** Bug **#2 sampai #22** *(Bug **#1** dikecualikan sesuai permintaan)*
> **Cara pakai:** Jalankan langkah **Test Manual** pada versi sebelum perbaikan untuk memastikan bug dapat direproduksi (`Test Sebelum Fix`), lalu ulangi langkah yang sama sesudah perbaikan untuk memverifikasi kriteria lulus (`Test Sesudah Fix`). Centang `[x]` pada setiap item yang sudah diuji.

---

## Prasyarat & Akun Uji

1. Pastikan layanan **MySQL** (Laragon/XAMPP) berjalan dan database `winforms_login` sudah dimuat.
2. Jalankan aplikasi `WinFormsApp1` (`EDOM`).
3. Daftar akun yang dipakai dalam pengujian:
   - **Admin:** `admin` / `admin123`
   - **Dosen (NIP pengampu TI 3C, password `dosen123`):**
     - `198410282019031005` / `dosen123` (*Asep Taufik Muharram, S.Kom., M.Kom.* — memiliki data contoh EDOM pada *Pemrograman Web Lanjut* `TI 3C`)
     - `198502272015042001` / `dosen123` (*Risna Sari, S.Kom., M.T.I.*)
   - **Mahasiswa kelas `TI 3C` (password `12345`):**
     - `2507411026` (*Deni Dwi Prasetya* — sudah mengisi *Pemrograman Web Lanjut* & *Pemrograman Basis Data*)
     - `2507411027` (*Arya Dwi Prasetyo* — sudah mengisi *Pemrograman Web Lanjut*)
     - `2507411029` (*Raja Arya Darma Putra* — sudah mengisi *Pemrograman Web Lanjut*)
     - `2507411023` (*Faadhila Ravid Baladewa* — belum mengisi evaluasi; cocok untuk uji nama panjang & pengisian baru)
     - `2507411086` (*Arraya Andika* — belum mengisi evaluasi)
   - **Mahasiswa kelas lain (42 kelas di luar `TI 3C`, password `12345`):** format `mahasiswa<kelas_tanpa_spasi_huruf_kecil>`, misalnya `mahasiswati3a`, `mahasiswatmd3a`, `mahasiswatmj3a`, `mahasiswarks1a`.
4. **Catatan kebersihan data:** Setelah selesai menguji bug yang membuat/mengubah data uji (dosen, mata kuliah, pengisian, atau butir pertanyaan), kembalikan atau hapus data uji tersebut agar data demo tetap rapi.

---

## Kritis

*(Bug #1 dikecualikan.)*

---

### Bug #2 - Data sample `edom_pengisian` tidak memiliki `edom_jawaban` (Rincian Butir & "Lihat / Ubah Evaluasi" kosong, skor tidak sinkron)
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki — lolos audit 9/9)*

**Skenario Sebelum Diperbaiki:**
- Pada database awal, 4 data contoh `edom_pengisian` belum memiliki 27 baris jawaban di tabel `edom_jawaban`.
- Saat dosen *Asep Taufik Muharram* membuka **Rincian Nilai per Butir** untuk *Pemrograman Web Lanjut* (`TI 3C`), semua butir menampilkan `0` responden / kosong padahal di tab Statistik tercatat `3` responden dan Indeks Kinerja tampil.
- Jika 1 mahasiswa baru ikut mengisi, angka kompetensi di Dashboard Dosen (rata-rata dari 4 responden) tidak cocok dengan **Rincian Nilai per Butir** (rata-rata dari 1 responden).
- Saat mahasiswa `2507411026`, `2507411027`, atau `2507411029` klik **Lihat / Ubah Evaluasi** pada *Pemrograman Web Lanjut*, seluruh 27 butir radio button kosong (tidak ada pilihan yang tercentang).

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123` (*Asep Taufik Muharram*).
2. Pada tab **Statistik Hasil EDOM**, pilih filter **Mata Kuliah** = `Pemrograman Web Lanjut`, **Kelas** = `TI 3C`. Catat jumlah **Sudah Mengisi** (`3`) dan 4 skor kompetensi (*Pedagogik*, *Profesional*, *Kepribadian*, *Sosial*).
3. Pindah ke tab **Mata Kuliah Diajar**, lalu buka **Rincian Nilai per Butir** untuk *Pemrograman Web Lanjut* (`TI 3C`) dengan klik tombol **Rincian Nilai per Butir** atau link **Lihat Butir** pada baris tersebut.
4. Periksa kolom **Responden** dan **Rata-rata** untuk seluruh 27 butir (A. Pedagogik, B. Profesional, C. Kepribadian, D. Sosial), lalu bandingkan rata-rata tiap kompetensi dengan angka di Dashboard Dosen.
5. Logout, lalu login sebagai mahasiswa `2507411026` / `12345`.
6. Buka halaman **Pengisian EDOM**, klik **Lihat / Ubah Evaluasi** pada kartu *Pemrograman Web Lanjut* (dan juga *Pemrograman Basis Data*).
7. Periksa apakah seluruh 27 butir pertanyaan sudah menampilkan pilihan skala (`1–5`) yang terisi sebelumnya.

**Skenario Sesudah Diperbaiki:**
- **Rincian Nilai per Butir** langsung menampilkan `3` responden pada seluruh 27 butir untuk *Pemrograman Web Lanjut* (`TI 3C`), dengan nilai rata-rata tiap kompetensi 100% sinkron dengan 4 kartu kompetensi di Dashboard Dosen.
- Form **Lihat / Ubah Evaluasi** pada akun `2507411026` (serta `2507411027` dan `2507411029`) menampilkan seluruh 27 butir radio button sudah tercentang sesuai jawaban tersimpan, bukan kosong.

---

### Bug #3 - `AdminDashboard` terlalu besar (`MinimumSize 1255x918`) & `FormEvaluasiEdom` fixed height `760px` sehingga terpotong di layar kecil / proyektor
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki — lolos audit 9/9)*

**Skenario Sebelum Diperbaiki:**
- Pada resolusi `1280x720`, `1366x768`, atau layar `1080p` dengan Windows DPI scaling `125%–150%` (tinggi area kerja `~720–864px`), jendela `AdminDashboard` tidak dapat diperkecil di bawah `1255x918` sehingga bagian bawah (termasuk tombol **Logout** di sidebar dan tombol aksi bawah) terpotong keluar layar.
- Jendela `FormEvaluasiEdom` bertipe `FixedDialog` dengan tinggi tetap `760px` dan tidak bisa di-resize/maximize, sehingga footer tombol **Batal** & **Kirim Evaluasi** bisa terpotong di bawah taskbar.

**Langkah Test Manual:**
1. *(Jika memakai layar `1080p` 100%)* perkecil ukuran jendela aplikasi atau ubah sementara resolusi layar ke `1280x720` / Windows Display Scaling ke `125%–150%`.
2. Login sebagai `admin` / `admin123` untuk membuka `AdminDashboard`.
3. Periksa saat pertama kali terbuka apakah seluruh jendela masuk rapi di dalam area kerja layar (tidak menembus taskbar).
4. Tarik sudut jendela untuk memperkecil hingga batas minimum (`960 x 600`), lalu cek ketiga menu sidebar: **Progres EDOM**, **Dosen & Mata Kuliah**, dan **Butir Pertanyaan**.
5. Pastikan tombol **Logout** tetap terlihat menempel di bagian bawah sidebar dan konten utama dapat di-scroll tanpa ada tombol/tabel yang terpotong.
6. Logout, lalu login sebagai mahasiswa `2507411023` / `12345`.
7. Buka **Pengisian EDOM**, klik **Isi Evaluasi** pada salah satu mata kuliah untuk membuka `FormEvaluasiEdom`.
8. Cek apakah header, daftar butir pertanyaan, kotak saran, serta tombol **Batal** dan **Kirim Evaluasi** di footer semuanya terlihat utuh di dalam layar.
9. Coba tarik tepi jendela `FormEvaluasiEdom` untuk memperkecil hingga batas minimum (`540 x 460`) dan klik tombol **Maximize**, lalu pastikan lebar teks butir pertanyaan & opsi skala ikut menyesuaikan rapi.

**Skenario Sesudah Diperbaiki:**
- `AdminDashboard` otomatis menyesuaikan `Screen.WorkingArea` saat dibuka, bisa diperkecil hingga `960 x 600`, panel isi mendukung scroll dengan mulus, dan tombol **Logout** selalu terlihat di dasar sidebar.
- `FormEvaluasiEdom` berukuran awal `720 x 620` (menyesuaikan `WorkingArea`), bisa di-resize hingga `540 x 460` maupun di-maximize, tata letak butir ikut menyesuaikan lebar jendela, dan tombol **Batal** / **Kirim Evaluasi** tidak pernah terpotong.

---

### Bug #4 - Kolom `"Status Evaluasi"` di tab Mata Kuliah Diajar (Dosen) menyesatkan karena dihitung dari `% partisipasi`, bukan skor nilai
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki — lolos audit 4/4)*

**Skenario Sebelum Diperbaiki:**
- Kolom **Status Evaluasi** di tab **Mata Kuliah Diajar** hanya mengecek persentase partisipasi (mis. `>= 75%` tampil `"Sangat Baik (Optimal)"`).
- Akibatnya, jika mayoritas mahasiswa memberi skor `1 (Sangat Kurang)` pada seluruh 27 butir (rata-rata skor `1.00`), kolom **Status Evaluasi** tetap menampilkan `"Sangat Baik (Optimal)"` — bertolak belakang dengan **Indeks Kinerja Dosen** (`Kurang`) di tab Statistik.

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123` (*Asep Taufik Muharram*).
2. Pada tab **Statistik Hasil EDOM**, pilih **Mata Kuliah** = `Pemrograman Web Lanjut` dan **Kelas** = `TI 3C`. Catat nilai **Indeks Kinerja Dosen** dan predikat Fuzzy-nya (mis. `Baik` dengan skor `Z`).
3. Pindah ke tab **Mata Kuliah Diajar**, lalu periksa baris *Pemrograman Web Lanjut* (`TI 3C`) pada kolom **Status Evaluasi** serta mata kuliah lain yang belum ada pengisian (`0`).
4. *(Uji kasus ekstrem skor rendah)* Logout, login sebagai mahasiswa kelas lain yang belum mengisi mata kuliah Pak Asep — misalnya `mahasiswati3b` / `12345` (kelas `TI 3B`, mata kuliah *Desain UI/UX* — 1 dari 1 mahasiswa = partisipasi `100%`).
5. Buka **Pengisian EDOM**, klik **Isi Evaluasi** pada *Desain UI/UX*, isi **seluruh 27 butir dengan nilai `1`**, lalu klik **Kirim Evaluasi**.
6. Logout, login kembali sebagai dosen `198410282019031005` / `dosen123`, buka tab **Mata Kuliah Diajar**, dan cek baris *Desain UI/UX* (`TI 3B`) pada kolom **Partisipasi (%)**, **Rata-rata Skor**, dan **Status Evaluasi**.
7. Klik baris *Desain UI/UX* (`TI 3B`) untuk mengecek **Indeks Kinerja Dosen** di tab **Statistik Hasil EDOM**, lalu bandingkan angka & predikatnya dengan kolom **Status Evaluasi** tadi.
8. *(Opsional pembersihan)* Hapus pengisian uji `mahasiswati3b` dari tabel `edom_pengisian` atau ubah kembali setelah selesai pengujian.

**Skenario Sesudah Diperbaiki:**
- Kolom **Status Evaluasi** menampilkan hasil Fuzzy Tsukamoto per mata kuliah berformat **`Baik (<Z>)`**, **`Cukup (<Z>)`**, **`Kurang (<Z>)`** (dengan warna hijau/oranye/merah sesuai predikat), atau **`Belum Ada Pengisian`** bila responden `0`.
- Pada uji *Desain UI/UX* (`TI 3B`) dengan partisipasi `100%` namun semua skor `1.00`, kolom **Status Evaluasi** tampil **`Kurang (25.00)`** (berwarna merah), **bukan** `"Sangat Baik (Optimal)"`, dan nilainya 100% sama dengan **Indeks Kinerja Dosen** di tab Statistik.

---

### Bug #5 - Filter `Mata Kuliah` & `Kelas` di Portal Dosen tidak berfungsi di tab `"Mata Kuliah Diajar"` & petunjuk klik tidak sesuai
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki — lolos audit 9/9)*

**Skenario Sebelum Diperbaiki:**
- Saat berada di tab **Mata Kuliah Diajar**, dropdown **Mata Kuliah** dan **Kelas** tetap tampil di bagian atas bersama teks petunjuk *"Pilih baris atau gunakan dropdown di atas..."*, tetapi mengubah kedua dropdown tersebut tidak menyaring isi tabel `dgvMataKuliahDiajar` sama sekali.
- Mengklik 1× pada baris tabel tidak melakukan apa-apa karena sebelumnya memakai `CellDoubleClick` (harus klik 2×), tidak sesuai dengan teks petunjuk.

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123` (*Asep Taufik Muharram*).
2. Klik menu sidebar **Mata Kuliah Diajar** dan catat jumlah seluruh baris yang tampil (mis. 7 kelas) serta baca teks petunjuk di bawah judul tabel.
3. Ubah dropdown **Mata Kuliah** menjadi `Organisasi & Arsitektur Komputer` (punya 3 kelas: `TI 1A`, `TI 1B`, `TI-MSU 1A`). Amati apakah isi tabel langsung tersaring menjadi 3 baris.
4. Tetap di tab **Mata Kuliah Diajar**, ubah dropdown **Kelas** menjadi `TI 1B`. Amati apakah tabel langsung menyaring menjadi 1 baris.
5. Kembalikan dropdown **Mata Kuliah** ke `Semua Mata Kuliah` dan **Kelas** ke `Semua Kelas`, lalu ubah dropdown **Periode** ke `2026/2027 - Semester Genap`. Pastikan tabel menampilkan kondisi kosong dengan jelas tanpa error.
6. Kembalikan **Periode** ke `2026/2027 - Semester Ganjil`.
7. Pada baris *Pemrograman Web Lanjut* (`TI 3C`), uji dua interaksi klik **1×**:
   - **Klik 1× link `Lihat Butir`** pada kolom **Rincian Butir** → periksa apakah jendela **Rincian Nilai per Butir** untuk MK & kelas tersebut langsung terbuka. Tutup jendela rincian.
   - **Klik 1× pada sel lain** di baris yang sama (mis. nama mata kuliah) → periksa apakah aplikasi langsung berpindah ke tab **Statistik Hasil EDOM** dengan dropdown **Mata Kuliah** dan **Kelas** otomatis terisi `Pemrograman Web Lanjut` & `TI 3C`.
8. Kembali ke tab **Mata Kuliah Diajar**, klik tombol header **Rincian Nilai per Butir** dan pastikan jendela rincian terbuka sesuai filter aktif.

**Skenario Sesudah Diperbaiki:**
- Dropdown **Periode**, **Mata Kuliah**, dan **Kelas** langsung menyaring isi tabel `dgvMataKuliahDiajar` secara *real-time* (sinkron dengan tab Statistik).
- Teks petunjuk sesuai interaksi aktual: **1× klik** pada link **Lihat Butir** langsung membuka jendela **Rincian Nilai per Butir** kelas tersebut; **1× klik** pada bagian lain baris langsung membuka tab **Statistik Hasil EDOM** dengan filter MK & kelas terpasang otomatis.

---

### Bug #6 - Akun login NIP baru tersedia untuk 10 dosen TI 3C (51 dosen lain & dosen baru dari Admin tidak bisa login)
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Belum diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Hanya 10 dosen pengampu kelas `TI 3C` yang otomatis dibuatkan akun login di tabel `users`.
- Ke-51 dosen lain (mis. *Hata Maulana* NIP `198410232014041001`, *Euis Oktavianti* NIP `198010272023212008`) maupun dosen baru yang ditambahkan Admin lewat menu **Dosen & Mata Kuliah** selalu ditolak saat mencoba login dengan pesan kredensial tidak cocok.

**Langkah Test Manual:**
1. Buka halaman **Login** (`EDOM - Login`).
2. Coba login menggunakan NIP dosen di luar 10 pengampu `TI 3C`, misalnya:
   - **NIM / NIP:** `198410232014041001` (*Hata Maulana*)
   - **Password:** `dosen123`
   - Klik **Masuk ke EDOM**, catat hasilnya (berhasil masuk Portal Dosen atau gagal login).
3. Login sebagai `admin` / `admin123`, buka menu **Dosen & Mata Kuliah**.
4. Pada panel **Daftar Dosen**, tambahkan dosen uji baru:
   - **Nama dosen:** `Dr. Uji Login Dosen`
   - **NIP:** `199901012026011099`
   - Klik **Tambah dosen**.
5. Logout dari Admin, lalu coba login dengan:
   - **NIM / NIP:** `199901012026011099`
   - **Password:** `dosen123`
   - Klik **Masuk ke EDOM**, catat hasilnya.
6. *(Pembersihan)* Login kembali sebagai `admin` / `admin123` dan hapus `Dr. Uji Login Dosen` setelah pengujian selesai.

**Skenario Sesudah Diperbaiki:**
- Seluruh dosen yang memiliki NIP di tabel `dosen` (termasuk 51 dosen di luar `TI 3C`) dapat login langsung ke **Portal Dosen** menggunakan NIP dan password default `dosen123` serta menampilkan mata kuliah yang mereka ampu.
- Dosen baru ber-NIP yang ditambahkan lewat form Admin langsung otomatis dibuatkan akun di tabel `users` dan bisa langsung login tanpa perlu konfigurasi database manual.

---

## Sedang

---

### Bug #7 - Header `Dashboard` Mahasiswa tabrakan saat window mendekati `MinimumSize (1100px)`
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Saat mahasiswa dengan nama panjang (`Faadhila Ravid Baladewa`) membuka **Dashboard Mahasiswa** lalu memperkecil lebar jendela mendekati `1100px`, label sapaan `Selamat datang, Faadhila Ravid Baladewa` menabrak/tumpang tindih dengan label `Periode:` dan dropdown pilihan semester di sisi kanan header.

**Langkah Test Manual:**
1. Login sebagai mahasiswa bernama panjang: `2507411023` / `12345` (*Faadhila Ravid Baladewa*).
2. Pada halaman **Dashboard Mahasiswa**, tarik tepi jendela untuk memperkecil lebar sampai batas minimum (`1100 x 720`).
3. Amati area header atas: periksa jarak antara teks sapaan `Selamat datang, Faadhila Ravid Baladewa` (dan info kelas/NIM) di kiri dengan label `Periode:` + dropdown periode di kanan.
4. Arahkan kursor mouse (*hover*) ke teks sapaan/info jika teks terpotong elipsis (`...`) untuk memeriksa kemunculan `ToolTip` nama lengkap.
5. Coba pula **Maximize** lalu **Restore** jendela dan periksa apakah tata letak header & kartu ringkasan tetap rapi tanpa tumpang tindih atau *ghost border*.

**Skenario Sesudah Diperbaiki:**
- Pada lebar `1100px`, teks `lblWelcome` dan `lblInfo` terpotong rapi dengan elipsis (`...`) sebelum menyentuh label `Periode:`, tidak pernah menabrak dropdown semester, dan menampilkan teks lengkap saat di-*hover* dengan `ToolTip`.

---

### Bug #8 - Form `Dosen & Mata Kuliah` (Admin): bisa membuat duplikat, tanpa tombol `"Kosongkan"`, tanpa notifikasi sukses, dan tombol `"Tambah"` tetap aktif saat edit
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki — lolos audit 38/38)*

**Skenario Sebelum Diperbaiki:**
- Di panel **Dosen** dan **Mata Kuliah** pada menu **Dosen & Mata Kuliah**, tidak ada tombol **Kosongkan** untuk keluar dari mode edit.
- Saat 1 baris sedang dipilih untuk diedit, tombol hijau **Tambah dosen** / **Tambah mata kuliah** tetap aktif; jika Admin salah klik tombol hijau tersebut, langsung tercipta baris duplikat (untuk mata kuliah, mahasiswa akan melihat 2 kartu evaluasi kembar untuk MK & dosen yang sama).
- Tidak ada validasi anti-duplikat untuk nama dosen kembar (saat NIP kosong) maupun mata kuliah dengan kombinasi `(nama, kelas, dosen, periode)` yang sama.
- Tidak ada pesan konfirmasi/notifikasi sukses setelah berhasil menambah, mengubah, atau menghapus data.

**Langkah Test Manual:**
1. Login sebagai `admin` / `admin123`, buka menu **Dosen & Mata Kuliah**.
2. Periksa panel **Dosen** dan panel **Mata Kuliah**: cek apakah tersedia tombol **Kosongkan** (seperti yang ada di menu *Butir Pertanyaan*).
3. Klik salah satu baris di tabel **Mata Kuliah** (mis. *Pemrograman Web Lanjut* `TI 3C`). Perhatikan apakah tombol **Tambah mata kuliah** tetap aktif (bisa diklik) atau otomatis dinonaktifkan selama mode edit.
4. Uji coba duplikat mata kuliah: isi Nama = `Pemrograman Web Lanjut`, Kelas = `TI 3C`, Dosen = `Asep Taufik Muharram, S.Kom., M.Kom.` (pada periode `2026/2027 - Semester Ganjil`), lalu klik **Tambah mata kuliah**. Periksa apakah sistem menolak atau malah membuat baris kembar.
5. Uji coba duplikat dosen tanpa NIP: isi Nama = `Ali`, NIP = *(kosong)*, klik **Tambah dosen**. Periksa apakah sistem menolak atau membuat baris `Ali` kedua.
6. Lakukan 1 aksi tambah, 1 aksi edit (**Simpan**), dan 1 aksi **Hapus** pada data uji, lalu perhatikan apakah muncul notifikasi sukses yang jelas.
7. *(Pembersihan)* Hapus seluruh data duplikat/uji yang sempat terbuat dari langkah 4–6.

**Skenario Sesudah Diperbaiki:**
- Tersedia tombol **Kosongkan** di panel **Dosen** dan panel **Mata Kuliah** untuk membersihkan input dan keluar dari mode edit.
- Saat baris dipilih (mode edit), tombol **Tambah dosen** / **Tambah mata kuliah** otomatis dinonaktifkan (warna redup) sehingga tidak rawan salah klik.
- Input nama dosen kembar tanpa NIP pembeda, NIP duplikat, maupun kombinasi mata kuliah `(nama, kelas, dosen, periode)` yang sama ditolak dengan pesan peringatan yang jelas (sementara dua dosen bernama sama dengan NIP berbeda, team teaching beda dosen, dan MK sama di periode berbeda tetap diperbolehkan).
- Setiap operasi Tambah, Simpan, dan Hapus yang berhasil menampilkan popup notifikasi sukses (`MessageBox.Show`).

---

### Bug #9 - Tidak ada pencarian/filter di tabel Kelola Dosen (61) & Mata Kuliah (329), serta belum ada kelola akun & rekap skor di Admin
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Di menu **Dosen & Mata Kuliah**, Admin harus menggulir (*scroll*) manual 61+ baris dosen dan 329+ baris mata kuliah untuk mencari satu dosen/kelas tertentu karena belum ada kotak pencarian maupun filter Prodi/Kelas.
- Admin belum memiliki menu untuk melihat **Rekap Skor Dosen** (4 kompetensi & Indeks Fuzzy Z) maupun mengelola akun pengguna (`admin`, `dosen`, `mahasiswa`).
- *(Catatan yang sudah teratasi sebelumnya)* Di menu **Progres EDOM**, memilih Prodi `TMD`, `TMJ`, atau `RKS` kini tidak lagi `0 / 0` karena 42 kelas di luar `TI 3C` sudah memiliki masing-masing 1 akun mahasiswa (`mahasiswa<kelas>`).

**Langkah Test Manual:**
1. Login sebagai `admin` / `admin123`, cek sidebar Admin kini menampilkan 5 menu (`Progres EDOM`, `Rekap Skor Dosen`, `Dosen & Mata Kuliah`, `Kelola Akun`, `Butir Pertanyaan`) dengan tombol `Logout` tetap lega di bawah walau jendela diperkecil ke `960 x 600`.
2. Buka **Dosen & Mata Kuliah**:
   - Ketik `Asep` lalu `198410282019031005` pada kotak pencarian tabel **Dosen** — pastikan baris langsung tersaring dan penghitung (`X / 62`) berubah, sementara dropdown **Dosen pengampu** di panel Mata Kuliah tetap memuat seluruh dosen.
   - Pilih filter Prodi `TI` dan ketik `TI 3C` pada pencarian tabel **Mata Kuliah** — pastikan hanya menampilkan 11 mata kuliah kelas `TI 3C`.
3. Buka menu **Rekap Skor Dosen**:
   - Pastikan dosen yang sudah dinilai muncul teratas sesuai urutan **Nilai Z** tertinggi (*Risna Sari* `95.83`, *Asep Taufik Muharram* `90.10`), nilai cocok dengan Portal Dosen.
   - Uji filter **Tahun Ajaran / Semester** (Ganjil ↔ Genap, pastikan sinkron dengan menu lain), **Program Studi**, **Predikat Fuzzy**, dan pencarian **Nama / NIP**.
   - Klik tautan **Lihat Butir** (atau klik ganda baris yang sudah dinilai) — pastikan jendela **Rincian Nilai per Butir** terbuka menampilkan 27 butir.
4. Buka menu **Kelola Akun**:
   - Uji filter **Role** (`Admin`, `Dosen`, `Mahasiswa`) dan kotak pencarian (mis. ketik `TI 3C`).
   - Klik baris akun `admin` yang sedang login — pastikan tombol **Tambah akun**, **Hapus**, dan dropdown **Role** terkunci (proteksi akun yang sedang login), sementara **Simpan** tetap aktif untuk ubah nama/password.
   - Tambah akun uji `mahasiswa` (isi kelas `TI 3C`), `dosen` (tautkan ke dosen), dan `admin` baru; uji edit tanpa isi password (password lama tetap berlaku), reset password (password lama ditolak, baru diterima saat login), validasi username duplikat, dan hapus seluruh akun uji tersebut.

**Skenario Sesudah Diperbaiki:**
- Tabel **Dosen** dan **Mata Kuliah** dilengkapi kotak pencarian dan filter Prodi instan yang akurat tanpa memengaruhi dropdown penugasan dosen.
- Menu **Rekap Skor Dosen** menampilkan peringkat skor 4 kompetensi, Indeks Fuzzy Z, predikat berwarna, dan akses 1-klik **Lihat Butir** untuk dosen yang sudah dinilai.
- Menu **Kelola Akun** mendukung CRUD lengkap untuk seluruh 3 role (`admin`, `dosen`, `mahasiswa`) termasuk reset password opsional, sinkronisasi username mahasiswa pada `edom_pengisian`, penghapusan bersih tanpa data yatim, dan proteksi anti hapus/turun role pada akun admin yang sedang login maupun admin terakhir.

---

### Bug #10 - Input `Kelas` bebas di Admin bisa memutus sinkronisasi dengan filter Prodi & daftar matkul Mahasiswa
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Kotak input **Kelas** pada form Admin menerima teks bebas tanpa validasi format.
- Jika Admin mengetik `"3C"` (tanpa awalan `TI`/`TMD`/`TMJ`/`RKS`), `prodi` tidak terdeteksi sehingga mata kuliah hilang dari semua filter Prodi di **Progres EDOM**.
- Jika Admin mengetik `"TI3C"` (tanpa spasi, beda dari `"TI 3C"`), mata kuliah tidak muncul di daftar evaluasi mahasiswa kelas `TI 3C`.

**Langkah Test Manual:**
1. Login sebagai `admin` / `admin123`, buka menu **Dosen & Mata Kuliah**.
2. Coba tambahkan mata kuliah uji pertama:
   - **Mata kuliah:** `MK Uji Kelas Tanpa Prodi`
   - **Kelas:** `3C`
   - **Dosen:** pilih salah satu dosen, klik **Tambah mata kuliah**.
3. Coba tambahkan mata kuliah uji kedua:
   - **Mata kuliah:** `MK Uji Kelas Tanpa Spasi`
   - **Kelas:** `TI3C`
   - **Dosen:** pilih salah satu dosen, klik **Tambah mata kuliah**.
4. Buka menu **Progres EDOM**, pilih **Program Studi** = `TI`, lalu ketik `MK Uji Kelas` di kotak pencarian mata kuliah — cek apakah `MK Uji Kelas Tanpa Prodi` (`3C`) tampil atau hilang.
5. Logout, login sebagai mahasiswa `2507411023` / `12345` (kelas `TI 3C`), buka **Pengisian EDOM**, dan cek apakah `MK Uji Kelas Tanpa Spasi` (`TI3C`) muncul di daftar evaluasi mahasiswa.
6. *(Pembersihan)* Login kembali sebagai `admin` / `admin123` dan hapus kedua mata kuliah uji tersebut.

**Skenario Sesudah Diperbaiki:**
- Input **Kelas** di form Admin memvalidasi format awalan prodi (`TI`, `TMD`, `TMJ`, `RKS`) dan menormalisasi spasi (atau menggunakan daftar pilihan kelas/dropdown Prodi terpisah), sehingga input tidak valid seperti `"3C"` ditolak dengan pesan jelas dan `"TI3C"` ternormalisasi/konsisten menjadi `"TI 3C"`.
- Mata kuliah yang berhasil disimpan selalu muncul di filter Prodi terkait pada **Progres EDOM** dan langsung tampil di akun mahasiswa kelas tersebut.

---

### Bug #11 - Mengubah kompetensi atau menonaktifkan butir pertanyaan yang sudah dijawab tidak menghitung ulang skor di `edom_pengisian`
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Ketika Admin menonaktifkan 1 butir pertanyaan yang sudah pernah dijawab mahasiswa atau memindahkan kompetensinya (mis. dari *Pedagogik* ke *Profesional*), angka `skor_*` dan `nilai_rata_rata` di tabel `edom_pengisian` tetap memakai snapshot lama.
- Sementara jendela **Rincian Nilai per Butir** menghitung langsung dari `edom_jawaban` berdasarkan struktur `edom_pertanyaan` terbaru, sehingga skor di **Dashboard Dosen** dan **Rincian Nilai per Butir** menjadi tidak sama.

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123` (*Asep Taufik Muharram*).
2. Filter **Mata Kuliah** = `Pemrograman Web Lanjut`, **Kelas** = `TI 3C`. Catat skor **Pedagogik** & **Profesional** di kartu **Statistik Hasil EDOM**, lalu buka tab **Mata Kuliah Diajar** → klik **Lihat Butir** dan catat rata-rata **A. Kompetensi Pedagogik** & **B. Kompetensi Profesional**.
3. Logout, login sebagai `admin` / `admin123`, buka menu **Butir Pertanyaan**.
4. Pilih butir **No. 6** (*Keanekaragaman cara pengukuran/penilaian hasil belajar*, kategori Pedagogik, yang bernilai `4` pada data contoh sehingga memengaruhi rata-rata).
5. Hilangkan centang **Aktif**, lalu klik **Simpan** *(atau ubah sementara dropdown Kompetensi ke `Profesional` lalu klik **Simpan**)*.
6. Logout, login kembali sebagai dosen `198410282019031005` / `dosen123`, pilih `Pemrograman Web Lanjut` / `TI 3C`.
7. Bandingkan skor **Pedagogik** (dan **Profesional**) pada kartu **Statistik Hasil EDOM** dengan rata-rata kompetensi di jendela **Rincian Nilai per Butir**.
8. *(Pembersihan wajib)* Login lagi sebagai `admin` / `admin123`, kembalikan butir **No. 6** ke **Kompetensi** = `Pedagogik` dan centang **Aktif**, lalu klik **Simpan**.

**Skenario Sesudah Diperbaiki:**
- Setelah Admin menonaktifkan atau memindahkan kompetensi butir pertanyaan yang sudah dijawab, sistem otomatis menghitung ulang `skor_pedagogik`, `skor_profesional`, `skor_kepribadian`, `skor_sosial`, dan `nilai_rata_rata` di `edom_pengisian` dari `edom_jawaban` butir aktif.
- Skor di kartu **Statistik Hasil EDOM**, kolom **Status Evaluasi**, dan rata-rata kompetensi di **Rincian Nilai per Butir** tetap 100% sinkron.

---

### Bug #12 - Kritik & Saran di Dashboard Dosen terpotong, 4 judul kompetensi di `pnlAspects` terpotong di lebar `1100px`, & nested scroll
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Pada tabel **Rincian Respon Pengisian & Masukan Mahasiswa**, teks saran yang panjang (mis. milik `2507411026`) terpotong karena `WrapMode` nonaktif dengan tinggi baris tetap `40px` dan tidak bisa diklik untuk melihat detail penuh.
- Saat lebar jendela diperkecil ke minimum `1100px`, keempat judul kompetensi (*Kompetensi Pedagogik*, *Kompetensi Profesional*, *Kompetensi Kepribadian*, *Kompetensi Sosial*) terpotong.
- Terjadi *nested scroll* (dua scrollbar vertikal bertumpuk antara `pnlMainContent` dan `pnlStatistikView`), serta jarak antara 4 kartu metrik dan panel Indeks Kinerja terlalu rapat.

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123` (*Asep Taufik Muharram*).
2. Perkecil jendela **Portal Dosen** ke ukuran minimum (`1100 x 750`).
3. Pada tab **Statistik Hasil EDOM**, periksa:
   - Jarak pemisah antara 4 kartu metrik di atas dengan kotak **Indeks Kinerja Dosen**.
   - Keempat judul kompetensi (`Kompetensi Pedagogik`, `Kompetensi Profesional`, `Kompetensi Kepribadian`, `Kompetensi Sosial`) — pastikan semuanya terbaca utuh (wrap rapi, tidak terpotong).
   - Scrollbar vertikal — pastikan hanya ada **1 scrollbar** yang mulus tanpa dua scrollbar bertumpuk.
4. Scroll ke bawah ke tabel **Rincian Respon Pengisian & Masukan Mahasiswa**.
5. Periksa kolom **Kritik & Saran / Masukan Mahasiswa** pada baris dengan masukan panjang (*"Penyampaian materi sangat interaktif..."*) — pastikan teks membungkus multi-baris secara utuh.
6. Klik baris masukan tersebut dan periksa apakah muncul popup **Detail Masukan Mahasiswa** yang menampilkan Mata Kuliah, Kelas, Rata-rata, Waktu, dan teks saran lengkap.
7. Pastikan tombol **Rincian Nilai per Butir** tidak lagi menggandakan akses di tab Statistik melainkan dipusatkan di tab **Mata Kuliah Diajar**.

**Skenario Sesudah Diperbaiki:**
- Ke-4 judul kompetensi terbaca utuh pada lebar `1100px`, jarak kartu metrik dan Indeks Kinerja rapi, dan tidak ada nested scroll.
- Kolom Kritik & Saran otomatis *word-wrap* menyesuaikan tinggi baris dan menampilkan popup **Detail Masukan Mahasiswa** saat baris diklik.

---

### Bug #13 - Teks nama matkul/dosen di kartu `Pengisian EDOM` bisa menabrak badge status & kolom `"Aksi"` di `Dashboard` Mahasiswa tidak tampak seperti tombol
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Pada halaman **Pengisian EDOM**, label nama dosen & nama mata kuliah di dalam kartu tidak dibatasi lebarnya (`MaximumSize`) sehingga saat judul mata kuliah panjang (mis. *Analisis dan Desain Sistem Informasi* atau *Pengantar Teknologi Informasi dan Komunikasi*) di jendela sempit, teks dapat menabrak badge status di sebelah kanan kartu.
- Pada tabel **Dashboard Mahasiswa**, kolom **Aksi** (`"Isi Evaluasi"`) hanya berupa sel teks biasa tanpa gaya tombol/link maupun perubahan kursor tangan (*hand cursor*), dan klik baris hanya bekerja jika tepat di kolom ke-4.

**Langkah Test Manual:**
1. Login sebagai mahasiswa `2507411023` / `12345` (*Faadhila Ravid Baladewa*).
2. Pada halaman **Dashboard Mahasiswa**, arahkan kursor mouse ke kolom **Aksi** (`Isi Evaluasi`) di tabel mata kuliah:
   - Cek apakah kursor berubah menjadi kursor tangan (*hand cursor*) dan tampil jelas seperti tautan/tombol yang dapat diklik.
   - Coba klik pada kolom **Nama Dosen** atau **Mata Kuliah** di baris yang sama (bukan hanya kolom ke-4) — catat apakah form evaluasi terbuka atau tidak merespons.
3. Klik menu sidebar **Pengisian Evaluasi / Pengisian EDOM**.
4. Perkecil jendela hingga batas minimum (`1180 x 760`).
5. Periksa kartu dengan nama dosen & mata kuliah terpanjang (mis. *Dr. Anita Hidayati, S.Kom., M.Kom.* — *Analisis dan Desain Sistem Informasi*, atau uji di akun `mahasiswatmd1b` / `12345` untuk *Pengantar Teknologi Informasi dan Komunikasi*).
6. Pastikan tidak ada teks nama dosen/mata kuliah yang menabrak atau menumpuk badge status `Belum Dievaluasi` / `Sudah Dievaluasi` di sisi kanan kartu.

**Skenario Sesudah Diperbaiki:**
- Di halaman **Pengisian EDOM**, teks nama dosen dan mata kuliah dibatasi lebarnya (wrap rapi atau elipsis) sehingga selalu menyisakan jarak aman dari badge status pada ukuran minimum jendela.
- Di **Dashboard Mahasiswa**, kolom **Aksi** tampil jelas seperti tombol/link interaktif dengan *hand cursor* saat di-*hover* (serta respons klik yang intuitif).

---

### Bug #14 - Menutup `FormEvaluasiEdom` (`Batal` / `X` / `Esc`) langsung membuang jawaban tanpa konfirmasi
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Saat mahasiswa sudah mengisi sebagian atau seluruh 27 butir pertanyaan (atau mengetik saran) di `FormEvaluasiEdom`, menekan tombol **Esc**, klik tombol **Batal**, atau klik tombol silang **`X`** di pojok kanan atas langsung menutup form dan membuang semua jawaban tanpa dialog konfirmasi.

**Langkah Test Manual:**
1. Login sebagai mahasiswa `2507411023` / `12345` (*Faadhila Ravid Baladewa*).
2. Buka **Pengisian EDOM** dan klik **Isi Evaluasi** pada salah satu mata kuliah yang belum diisi.
3. **Uji tanpa perubahan:** Jangan klik/ketik apa pun, langsung klik **Batal** (atau tekan `Esc`) → form seharusnya boleh langsung menutup tanpa gangguan.
4. **Uji setelah ada input:** Buka lagi **Isi Evaluasi**, pilih skor pada 5–10 butir pertama dan ketik beberapa kata di kolom **Kritik & Saran**.
5. Coba tutup form melalui **3 cara** (masing-masing uji pilih **Tidak / Batal tutup** dulu untuk memastikan jawaban tidak hilang):
   - Tekan tombol **`Esc`** di keyboard.
   - Klik tombol **`Batal`**.
   - Klik tombol silang **`X`** di pojok kanan atas jendela.
6. Pilih **Ya / Tetap tutup** pada dialog konfirmasi untuk memastikan form bisa ditutup saat memang diinginkan.

**Skenario Sesudah Diperbaiki:**
- Jika mahasiswa belum mengubah jawaban apa pun, form menutup langsung tanpa popup yang mengganggu.
- Jika sudah ada butir yang diisi atau saran yang diketik/diubah, klik **Batal**, **`X`**, maupun **`Esc`** memunculkan dialog konfirmasi (*"Perubahan belum disimpan. Yakin ingin keluar?"*); memilih **Tidak** mempertahankan seluruh isian, dan memilih **Ya** menutup form.

---

### Bug #15 - Inkonsistensi skala & label metrik di Portal Dosen
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Belum diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Di **Statistik Hasil EDOM**, 4 skor kompetensi (skala `1–5`, mis. `4.30`) tampil tanpa keterangan `/ 5.00` tepat di samping **Indeks Kinerja Dosen** yang memakai `/ 100`, sehingga pembaca bisa bingung membaca skala.
- Istilah predikat tidak selaras: Fuzzy memakai 3 tingkat (*Baik, Cukup, Kurang*) sementara **Rincian Nilai per Butir** memakai 4 tingkat (*Sangat Baik, Baik, Cukup, Perlu Evaluasi*).
- Kartu **`TOTAL MAHASISWA`** sebenarnya menjumlahkan target responden per mata kuliah (jika 1 dosen mengajar 2 kelas × 5 mahasiswa, tertulis `10` padahal mahasiswanya 5 orang yang sama — lebih tepat dilabeli *Target Evaluasi / Responden*).

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123` (*Asep Taufik Muharram*).
2. Pada tab **Statistik Hasil EDOM** dengan filter `Semua Mata Kuliah` dan `Semua Kelas`, periksa:
   - Label kartu metrik pertama (`TOTAL MAHASISWA` vs `TARGET EVALUASI / RESPONDEN`) dan bandingkan angkanya dengan jumlah mahasiswa per kelas di tab **Mata Kuliah Diajar**.
   - Empat angka skor kompetensi (*Pedagogik, Profesional, Kepribadian, Sosial*) — periksa apakah skala `/ 5.00` sudah tertulis jelas.
3. Buka tab **Mata Kuliah Diajar** → klik **Lihat Butir** pada *Pemrograman Web Lanjut* (`TI 3C`), lalu bandingkan keterangan/skala predikat di **Rincian Nilai per Butir** dengan predikat pada **Indeks Kinerja Dosen**.

**Skenario Sesudah Diperbaiki:**
- Skala `/ 5.00` tercantum jelas pada 4 skor kompetensi agar kontras dan tidak rancu dengan `/ 100` pada Indeks Kinerja Dosen.
- Label kartu total target tidak lagi menyesatkan (mis. `TARGET EVALUASI` / `TARGET RESPONDEN` dengan keterangan jelas), dan keterangan perbedaan/penyelarasan predikat antara Indeks Fuzzy dan Rincian Butir konsisten serta mudah dipahami saat demo.

---

### Bug #16 - Fallback login hardcoded (`admin`) tetap lolos walau MySQL mati
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Pada `DatabaseHelper.Login`, kredensial hardcoded `admin` / `admin123` tetap mengembalikan `RoleAdmin` meskipun layanan MySQL sedang mati, sehingga user berhasil masuk ke `AdminDashboard` lalu baru menemui tampilan error database di dalam dashboard.
- *(Catatan yang sudah teratasi sebagian)* Akun hardcoded `dosen` / `dosen123` sudah dihapus sehingga dosen wajib login lewat database menggunakan NIP.

**Langkah Test Manual:**
1. Pastikan MySQL masih **menyala** dulu: uji coba login `dosen` / `dosen123` → verifikasi bahwa akun fallback lama `dosen` sudah ditolak (harus memakai NIP `198410282019031005`).
2. **Matikan service MySQL** di Laragon/XAMPP.
3. Pada halaman **Login** (`EDOM - Login`), masukkan:
   - **NIM / NIP:** `admin`
   - **Password:** `admin123`
   - Klik **Masuk ke EDOM**.
4. Amati apakah aplikasi langsung menampilkan pesan error koneksi database di halaman Login, atau tetap lolos membuka `AdminDashboard` dalam kondisi error.
5. **Nyalakan kembali service MySQL** di Laragon/XAMPP, lalu ulangi login `admin` / `admin123` dan pastikan masuk normal ke `AdminDashboard`.

**Skenario Sesudah Diperbaiki:**
- Saat MySQL mati, login `admin` / `admin123` **tidak lolos** membuka `AdminDashboard`; halaman Login langsung menampilkan pesan kesalahan koneksi database yang jelas (*"Database tidak bisa dihubungi. Pastikan MySQL di Laragon sudah berjalan..."*).
- Saat MySQL menyala kembali, login `admin` / `admin123` berhasil masuk seperti biasa melalui verifikasi database.

---

## Minor

---

### Bug #17 - Title bar jendela Portal Dosen masih bertuliskan `"dashboard_dosen"`
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Bagian *title bar* jendela Windows pada Portal Dosen menampilkan nama kelas mentah `"dashboard_dosen"`, berbeda dengan form lain (`"EDOM - Login"`, `"EDOM - Dashboard Mahasiswa"`, `"EDOM - Dashboard Admin"`).

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123`.
2. Perhatikan teks pada *title bar* paling atas jendela Portal Dosen serta nama jendela saat di-*hover* di taskbar Windows.

**Skenario Sesudah Diperbaiki:**
- *Title bar* jendela Portal Dosen bertuliskan **`EDOM - Dashboard Dosen`** secara konsisten dengan form lainnya.

---

### Bug #18 - Pesan `"Lupa password?"` di halaman Login mencantumkan kata `"belum tersedia"`
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Di halaman Login terdapat link `"Lupa password?"` yang jika diklik menampilkan pesan mengandung kalimat *"belum tersedia"* sehingga kurang profesional saat demo.

**Langkah Test Manual:**
1. Buka halaman **Login** (`EDOM - Login`).
2. Periksa area di bawah kotak input **Password**: cek apakah link `"Lupa password?"` masih ada atau sudah dihilangkan, serta periksa kerapian posisi checkbox **Ingat saya**.

**Skenario Sesudah Diperbaiki:**
- Link `"Lupa password?"` sudah dihapus sepenuhnya dari halaman Login sehingga tidak ada pesan *"belum tersedia"*, dan checkbox **Ingat saya** sejajar rapi di tepi kanan bidang input.

---

### Bug #19 - Dropdown `Filter predikat` di `FormRincianButir` terlalu sempit (`230px`)
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Belum diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Lebar `cmbPredikat` pada jendela **Rincian Nilai per Butir** hanya `230px`, sehingga teks pilihan panjang seperti `"Sangat Baik (>= 4.50) - 27 butir"` atau `"Perlu Evaluasi (< 3.00) - 0 butir"` terpotong di dalam combobox.

**Langkah Test Manual:**
1. Login sebagai dosen `198410282019031005` / `dosen123`.
2. Buka tab **Mata Kuliah Diajar**, lalu klik **Lihat Butir** pada *Pemrograman Web Lanjut* (`TI 3C`) untuk membuka **Rincian Nilai per Butir**.
3. Klik dropdown **Filter predikat** dan pilih masing-masing opsi satu per satu:
   - `Semua predikat - 27 butir`
   - `Sangat Baik (>= 4.50) - ... butir`
   - `Baik (3.75 - 4.49) - ... butir`
   - `Cukup (3.00 - 3.74) - ... butir`
   - `Perlu Evaluasi (< 3.00) - ... butir`
4. Periksa apakah seluruh teks di kotak dropdown maupun daftar tarik-turunnya terbaca lengkap tanpa terpotong, baik pada ukuran normal maupun saat jendela diperkecil ke ukuran minimum (`760 x 560`).

**Skenario Sesudah Diperbaiki:**
- Lebar dropdown **Filter predikat** (dan lebar daftar dropdown-nya) cukup lega sehingga seluruh teks opsi predikat hingga kata `"butir"` terbaca penuh tanpa terpotong dan tetap rapi saat form di-resize.

---

### Bug #20 - Tooltip Grafik Fuzzy tidak membedakan 2 kompetensi dengan skor sama & titik hover aturan aktif tanpa marker visual
- [ ] Test Sebelum Fix | [x] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Pada grafik input **Fuzzy Tsukamoto**, jika 2 atau lebih kompetensi memiliki skor identik (mis. *Profesional = 4.75* dan *Sosial = 4.75*, atau semua skor `4.00`), garis vertikalnya bertumpuk dan *hover* hanya menampilkan tooltip untuk 1 kompetensi pertama saja.
- Pada grafik output aturan aktif, area *hover* (`14x14px`) tidak memiliki titik/marker visual sehingga pengguna tidak mengetahui bagian mana yang bisa di-*hover*.

**Langkah Test Manual:**
1. *(Siapkan kasus 2 kompetensi sama)* Login sebagai dosen `198502272015042001` / `dosen123` (*Risna Sari* — pada *Pemrograman Basis Data* `TI 3C`, data contoh `2507411026` memiliki **Pedagogik = `4.67` & Kepribadian = `4.67`**, serta **Profesional = `4.75` & Sosial = `4.75`**).
2. Pada tab **Statistik Hasil EDOM**, pilih **Mata Kuliah** = `Pemrograman Basis Data`, **Kelas** = `TI 3C`, lalu scroll ke panel **Grafik Fuzzy Tsukamoto**.
3. Arahkan kursor mouse (*hover*) ke garis vertikal di posisi `4.67` dan `4.75` pada grafik input: periksa apakah tooltip menampilkan **kedua kompetensi** yang nilainya sama atau hanya satu saja.
4. Arahkan pandangan ke grafik output (sebelah kanan) pada garis/kurva aturan aktif: periksa apakah terdapat titik/dot marker visual yang jelas menandakan titik *hover* aturan aktif, lalu *hover* ke marker tersebut untuk memastikan tooltip aturan tampil akurat.

**Skenario Sesudah Diperbaiki:**
- Ketika 2 atau lebih kompetensi bernilai sama, tooltip *hover* pada grafik input menampilkan seluruh kompetensi yang berada di titik tersebut secara bersamaan (tidak menyembunyikan kompetensi kedua).
- Grafik output menampilkan titik/dot marker visual yang jelas pada setiap titik aturan aktif sehingga pengguna langsung tahu area yang interaktif untuk di-*hover*.

---

### Bug #21 - Ringkasan `Progres EDOM` tidak mengikuti filter, tabel `Butir Pertanyaan` bisa di-sort, & input pertanyaan menerima `Enter`
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Belum diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Di menu **Progres EDOM** Admin, angka ringkasan mahasiswa selesai tetap menampilkan total global seluruh prodi meskipun dropdown **Program Studi** diubah (mis. ke `TI` atau `TMD`).
- Di menu **Butir Pertanyaan**, mengklik header kolom tabel (`No`, `Kompetensi`, `Pertanyaan`, dll.) mengacak urutan nomor butir.
- Kotak input teks pertanyaan (`txtPTeks`) menerima karakter baris baru (`Enter`), dan butir yang berstatus **Nonaktif** tetap menampilkan nomor urut angka (mis. `27`) bukan `-`.

**Langkah Test Manual:**
1. Login sebagai `admin` / `admin123`, buka menu **Progres EDOM**.
2. Catat angka ringkasan mahasiswa selesai saat **Program Studi** = `Semua Prodi`.
3. Ubah dropdown **Program Studi** ke `TI`, lalu ke `TMD` — periksa apakah angka ringkasan mahasiswa ikut menyesuaikan cakupan prodi yang dipilih (atau tetap angka global).
4. Pindah ke menu **Butir Pertanyaan**.
5. Klik beberapa kali pada header kolom **`Pertanyaan`** dan **`Kompetensi`** di tabel `dgvPertanyaan` — periksa apakah urutan nomor `1..27` teracak.
6. Klik kotak input teks pertanyaan (`txtPTeks`), ketik `Baris satu`, tekan **`Enter`**, lalu ketik `Baris dua` — periksa apakah teks terpecah menjadi dua baris.
7. *(Uji butir nonaktif)* Pilih butir terakhir (mis. No. 27), hilangkan centang **Aktif**, klik **Simpan**, lalu cek tampilan kolom **No** pada baris nonaktif tersebut.
8. *(Pembersihan)* Aktifkan kembali butir No. 27 dan klik **Simpan**.

**Skenario Sesudah Diperbaiki:**
- Ringkasan progres di **Progres EDOM** menyesuaikan filter **Program Studi** yang dipilih.
- Header kolom tabel **Butir Pertanyaan** dinonaktifkan *sorting*-nya (`NotSortable`) sehingga urutan nomor instrumen selalu konsisten.
- Input teks pertanyaan tidak menerima newline (`Enter`), dan butir yang **Nonaktif** tampil rapi tanpa nomor urut aktif (mis. `-`).

---

### Bug #22 - Inkonsistensi istilah (`NIP` vs `NIDN`), tombol refresh (`Muat ulang` vs `Segarkan`), dan tampilan `| Ruang -`
- [ ] Test Sebelum Fix | [ ] Test Sesudah Fix *(Status di `bugs.md`: Sudah diperbaiki)*

**Skenario Sebelum Diperbaiki:**
- Halaman Login memakai istilah **NIP**, sedangkan Dashboard Dosen & Admin memakai **NIDN** padahal datanya berupa NIP 18 digit.
- Label tombol refresh tidak seragam: Admin memakai **`Muat ulang`**, sementara Mahasiswa & Dosen memakai **`Segarkan`**.
- Karena data `ruang` pada 329 mata kuliah bernilai kosong (`NULL`), kartu mahasiswa, form evaluasi, tabel Admin, dan tabel Dosen menampilkan `| Ruang -` / kolom `Ruang` yang tidak berguna.

**Langkah Test Manual:**
1. Periksa halaman **Login**: pastikan label input memakai **NIM / NIP**.
2. Login sebagai `admin` / `admin123`:
   - Cek tombol refresh di **Progres EDOM** bertuliskan **`Muat ulang`**.
   - Buka **Dosen & Mata Kuliah**: pastikan kolom/input dosen memakai label **`NIP`** (bukan `NIDN`), dan di tabel/form **Mata Kuliah** tidak ada lagi kolom atau kotak input **Ruang**.
3. Logout, login sebagai dosen `198410282019031005` / `dosen123`:
   - Pastikan profil dosen menampilkan **`NIP`** (bukan `NIDN`), tombol refresh bertuliskan **`Muat ulang`**, dan tabel **Mata Kuliah Diajar** tidak menampilkan kolom `Ruang`.
4. Logout, login sebagai mahasiswa `2507411023` / `12345`:
   - Cek tombol refresh di **Dashboard Mahasiswa** dan **Pengisian EDOM** bertuliskan **`Muat ulang`**.
   - Cek kartu mata kuliah di **Pengisian EDOM** dan header jendela **Isi Evaluasi** (`FormEvaluasiEdom`) — pastikan teks `| Ruang -` tidak muncul lagi.

**Skenario Sesudah Diperbaiki:**
- Seluruh layar aplikasi konsisten menggunakan istilah **`NIP`** (tidak ada lagi `NIDN`).
- Seluruh tombol refresh di Admin, Portal Dosen, Dashboard Mahasiswa, dan Pengisian EDOM seragam bertuliskan **`Muat ulang`**.
- Kolom, input, dan teks `| Ruang -` sudah bersih dihapus dari seluruh tampilan dan form.

---

## Ringkasan Checklist Uji Cepat

| No | Tingkat | Ringkasan Bug | Status di `bugs.md` | Sebelum Fix | Sesudah Fix |
|---:|---|---|---|:---:|:---:|
| 2 | Kritis | Data sample `edom_pengisian` tanpa `edom_jawaban` | `[x]` Selesai | [ ] | [x] |
| 3 | Kritis | `AdminDashboard` & `FormEvaluasiEdom` terpotong di layar kecil | `[x]` Selesai | [ ] | [x] |
| 4 | Kritis | Kolom `Status Evaluasi` Dosen pakai `% partisipasi` bukan Fuzzy | `[x]` Selesai | [ ] | [x] |
| 5 | Kritis | Filter & klik 1× di tab `Mata Kuliah Diajar` Portal Dosen | `[x]` Selesai | [ ] | [x] |
| 6 | Kritis | Akun login NIP untuk 51 dosen lain & dosen baru dari Admin | `[ ]` Belum | [ ] | [ ] |
| 7 | Sedang | Header `Dashboard` Mahasiswa tabrakan di lebar `1100px` | `[x]` Selesai | [ ] | [ ] |
| 8 | Sedang | Anti-duplikat, tombol `Kosongkan`, notif sukses & mode edit Admin | `[x]` Selesai | [ ] | [x] |
| 9 | Sedang | Pencarian/filter tabel Kelola, kelola akun & rekap skor Admin | `[ ]` Sebagian | [ ] | [ ] |
| 10 | Sedang | Validasi format `Kelas` di Admin agar sinkron Prodi & Mahasiswa | `[ ]` Belum | [ ] | [ ] |
| 11 | Sedang | Hitung ulang skor saat butir diubah kompetensi / dinonaktifkan | `[ ]` Belum | [ ] | [ ] |
| 12 | Sedang | Kritik & Saran wrap/popup, judul `pnlAspects` & anti nested scroll | `[x]` Selesai | [ ] | [ ] |
| 13 | Sedang | Teks kartu `Pengisian EDOM` & tombol/kursor `Aksi` Dashboard Mhs | `[ ]` Belum | [ ] | [ ] |
| 14 | Sedang | Konfirmasi saat menutup `FormEvaluasiEdom` (`Batal`/`X`/`Esc`) | `[ ]` Belum | [ ] | [ ] |
| 15 | Sedang | Skala `/ 5.00`, label target responden & konsistensi predikat Dosen | `[ ]` Belum | [ ] | [ ] |
| 16 | Sedang | Fallback login hardcoded `admin` lolos saat MySQL mati | `[ ]` Sebagian | [ ] | [ ] |
| 17 | Minor | Title bar Portal Dosen bertuliskan `"dashboard_dosen"` | `[x]` Selesai | [ ] | [ ] |
| 18 | Minor | Link `"Lupa password?"` dengan pesan `"belum tersedia"` | `[x]` Selesai | [ ] | [ ] |
| 19 | Minor | Dropdown `Filter predikat` di `FormRincianButir` terlalu sempit | `[ ]` Belum | [ ] | [ ] |
| 20 | Minor | Tooltip Grafik Fuzzy skor identik & dot marker aturan aktif | `[ ]` Belum | [ ] | [ ] |
| 21 | Minor | Ringkasan Progres per filter, sort `dgvPertanyaan` & `Enter` teks | `[ ]` Belum | [ ] | [ ] |
| 22 | Minor | Penyeragaman `NIP`, tombol `Muat ulang`, & hapus `Ruang` | `[x]` Selesai | [ ] | [ ] |
