Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient

Public Module DatabaseHelper

    Private Const BaseConnectionString As String =
        "Server=localhost;" &
        "Port=3306;" &
        "Database=winforms_login;" &
        "Uid=root;"

    Private resolvedConnectionString As String

    ' Otomatis mendeteksi password MySQL lokal (kosong untuk default Laragon/XAMPP, atau password lokal rekan tim)
    ' lalu menyimpannya di cache %LocalAppData%\EDOM agar tidak bentrok saat git pull / push.
    Private ReadOnly Property ConnectionString As String
        Get
            If String.IsNullOrEmpty(resolvedConnectionString) Then
                Dim resolved As String = ResolveConnectionString()
                If Not String.IsNullOrEmpty(resolved) Then
                    resolvedConnectionString = resolved
                Else
                    Return BaseConnectionString & "Pwd=;Connection Timeout=3;"
                End If
            End If
            Return resolvedConnectionString
        End Get
    End Property

    <DebuggerNonUserCode()>
    Private Function ResolveConnectionString() As String
        Dim candidates As New List(Of String)()

        Dim envPwd As String = Environment.GetEnvironmentVariable("EDOM_MYSQL_PASSWORD")
        If envPwd IsNot Nothing Then
            candidates.Add(envPwd)
        End If

        Dim cacheFile As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EDOM",
            "mysql_pwd.cache")
        Try
            If File.Exists(cacheFile) Then
                Dim cached As String = File.ReadAllText(cacheFile)
                If Not candidates.Contains(cached) Then candidates.Add(cached)
            End If
        Catch
        End Try

        For Each pwd In New String() {"", "raja123"}
            If Not candidates.Contains(pwd) Then candidates.Add(pwd)
        Next

        For Each pwd In candidates
            Dim probeBuilder As New MySqlConnectionStringBuilder(BaseConnectionString) With {
                .Database = "",
                .Password = pwd,
                .ConnectionTimeout = 3
            }
            Try
                Using probeConn As New MySqlConnection(probeBuilder.ConnectionString)
                    probeConn.Open()
                End Using

                Try
                    Directory.CreateDirectory(Path.GetDirectoryName(cacheFile))
                    File.WriteAllText(cacheFile, pwd)
                Catch
                End Try

                Dim finalBuilder As New MySqlConnectionStringBuilder(BaseConnectionString) With {
                    .Password = pwd
                }
                Return finalBuilder.ConnectionString
            Catch ex As MySqlException When ex.Number = 1045
                ' Password tidak cocok di perangkat ini, coba kandidat berikutnya
            Catch
                Exit For
            End Try
        Next

        Return Nothing
    End Function

    Public Const RoleAdmin As String = "admin"
    Public Const RoleMahasiswa As String = "mahasiswa"
    Public Const RoleDosen As String = "dosen"

    Private schemaInitialized As Boolean
    Private databaseEnsured As Boolean

    ' Membuat database (mis. winforms_login) jika belum ada, supaya aplikasi bisa langsung
    ' dijalankan di MySQL/XAMPP/Laragon yang masih kosong tanpa import SQL manual.
    Private Sub EnsureDatabaseExists()
        If databaseEnsured Then Return

        Dim builder As New MySqlConnectionStringBuilder(ConnectionString)
        Dim databaseName As String = builder.Database
        If String.IsNullOrWhiteSpace(databaseName) Then
            databaseEnsured = True
            Return
        End If

        builder.Database = ""
        Using connection As New MySqlConnection(builder.ConnectionString)
            connection.Open()
            Dim safeName As String = databaseName.Replace("`", "``")
            Using cmd As New MySqlCommand(
                $"CREATE DATABASE IF NOT EXISTS `{safeName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci",
                connection)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        databaseEnsured = True
    End Sub

    ' Ensures the role column, EDOM tables, and default accounts exist.
    ' Each step is isolated so an existing database quirk never blocks login.
    Private Sub EnsureSchema(connection As MySqlConnection)
        If schemaInitialized Then Return

        Try
            Using cmd As New MySqlCommand(
                "CREATE TABLE IF NOT EXISTS users (" &
                "  id INT AUTO_INCREMENT PRIMARY KEY," &
                "  username VARCHAR(50) NOT NULL," &
                "  password VARCHAR(255) NOT NULL," &
                "  role ENUM('mahasiswa', 'admin', 'dosen') NOT NULL DEFAULT 'mahasiswa'" &
                ")", connection)
                cmd.ExecuteNonQuery()
            End Using
        Catch
        End Try

        Try
            Dim hasRoleColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM users LIKE 'role'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasRoleColumn = reader.HasRows
                End Using
            End Using

            If Not hasRoleColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE users ADD COLUMN role ENUM('mahasiswa', 'admin', 'dosen') NOT NULL DEFAULT 'mahasiswa'",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                Using cmd As New MySqlCommand(
                    "ALTER TABLE users MODIFY COLUMN role ENUM('mahasiswa', 'admin', 'dosen') NOT NULL DEFAULT 'mahasiswa'",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        Catch
        End Try

        Try
            Dim hasDosenIdColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM users LIKE 'dosen_id'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasDosenIdColumn = reader.HasRows
                End Using
            End Using

            If Not hasDosenIdColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE users ADD COLUMN dosen_id INT NULL",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            Dim hasUserKelasColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM users LIKE 'kelas'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasUserKelasColumn = reader.HasRows
                End Using
            End Using

            If Not hasUserKelasColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE users ADD COLUMN kelas VARCHAR(30) NULL",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                Using cmd As New MySqlCommand(
                    "ALTER TABLE users MODIFY COLUMN kelas VARCHAR(30) NULL",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            Dim hasUserNamaColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM users LIKE 'nama'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasUserNamaColumn = reader.HasRows
                End Using
            End Using

            If Not hasUserNamaColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE users ADD COLUMN nama VARCHAR(100) NULL AFTER username",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        Catch
        End Try

        Try
            Using cmd As New MySqlCommand(
                "CREATE TABLE IF NOT EXISTS dosen (" &
                "  id INT AUTO_INCREMENT PRIMARY KEY," &
                "  nidn VARCHAR(30) NULL UNIQUE," &
                "  nama VARCHAR(100) NOT NULL" &
                ")", connection)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New MySqlCommand(
                "ALTER TABLE dosen MODIFY COLUMN nidn VARCHAR(30) NULL",
                connection)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New MySqlCommand(
                "CREATE TABLE IF NOT EXISTS mata_kuliah (" &
                "  id INT AUTO_INCREMENT PRIMARY KEY," &
                "  nama VARCHAR(120) NOT NULL," &
                "  prodi VARCHAR(10) NULL DEFAULT NULL," &
                "  kelas VARCHAR(30) NULL DEFAULT NULL," &
                "  periode VARCHAR(30) NOT NULL DEFAULT '2026/2027 Ganjil'," &
                "  ruang VARCHAR(20) NULL," &
                "  dosen_id INT NOT NULL," &
                "  CONSTRAINT fk_mata_kuliah_dosen FOREIGN KEY (dosen_id) REFERENCES dosen (id) ON DELETE RESTRICT" &
                ")", connection)
                cmd.ExecuteNonQuery()
            End Using

            Dim hasMkKelasColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM mata_kuliah LIKE 'kelas'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasMkKelasColumn = reader.HasRows
                End Using
            End Using

            If Not hasMkKelasColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE mata_kuliah ADD COLUMN kelas VARCHAR(30) NULL DEFAULT NULL",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                Using cmd As New MySqlCommand(
                    "ALTER TABLE mata_kuliah MODIFY COLUMN nama VARCHAR(120) NOT NULL, MODIFY COLUMN kelas VARCHAR(30) NULL DEFAULT NULL",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            Dim hasMkProdiColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM mata_kuliah LIKE 'prodi'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasMkProdiColumn = reader.HasRows
                End Using
            End Using

            If Not hasMkProdiColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE mata_kuliah ADD COLUMN prodi VARCHAR(10) NULL DEFAULT 'TI' AFTER nama",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            Dim hasMkPeriodeColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM mata_kuliah LIKE 'periode'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasMkPeriodeColumn = reader.HasRows
                End Using
            End Using

            If Not hasMkPeriodeColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE mata_kuliah ADD COLUMN periode VARCHAR(30) NOT NULL DEFAULT '2026/2027 Ganjil' AFTER kelas",
                    connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            Using cmd As New MySqlCommand(
                "UPDATE mata_kuliah SET periode = '2026/2027 Ganjil' WHERE periode IS NULL OR TRIM(periode) = ''",
                connection)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New MySqlCommand(
                "CREATE TABLE IF NOT EXISTS edom_pengisian (" &
                "  id INT AUTO_INCREMENT PRIMARY KEY," &
                "  username VARCHAR(50) NOT NULL," &
                "  mata_kuliah_id INT NOT NULL," &
                "  skor_pedagogik DECIMAL(5,4) NULL DEFAULT 4.5000," &
                "  skor_profesional DECIMAL(5,4) NULL DEFAULT 4.5000," &
                "  skor_kepribadian DECIMAL(5,4) NULL DEFAULT 4.5000," &
                "  skor_sosial DECIMAL(5,4) NULL DEFAULT 4.5000," &
                "  nilai_rata_rata DECIMAL(5,4) NULL DEFAULT 4.5000," &
                "  saran TEXT NULL," &
                "  diisi_pada TIMESTAMP DEFAULT CURRENT_TIMESTAMP," &
                "  UNIQUE KEY uq_pengisian (username, mata_kuliah_id)," &
                "  CONSTRAINT fk_pengisian_mata_kuliah FOREIGN KEY (mata_kuliah_id) REFERENCES mata_kuliah (id) ON DELETE CASCADE" &
                ")", connection)
                cmd.ExecuteNonQuery()
            End Using

            ' Ensure columns in edom_pengisian if table was created previously without scores
            Dim hasSkorColumn As Boolean
            Using cmd As New MySqlCommand("SHOW COLUMNS FROM edom_pengisian LIKE 'nilai_rata_rata'", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    hasSkorColumn = reader.HasRows
                End Using
            End Using

            If Not hasSkorColumn Then
                Using cmd As New MySqlCommand(
                    "ALTER TABLE edom_pengisian " &
                    "MODIFY COLUMN skor_pedagogik DECIMAL(5,4) NULL DEFAULT 4.5000, " &
                    "MODIFY COLUMN skor_profesional DECIMAL(5,4) NULL DEFAULT 4.5000, " &
                    "MODIFY COLUMN skor_kepribadian DECIMAL(5,4) NULL DEFAULT 4.5000, " &
                    "MODIFY COLUMN skor_sosial DECIMAL(5,4) NULL DEFAULT 4.5000, " &
                    "MODIFY COLUMN nilai_rata_rata DECIMAL(5,4) NULL DEFAULT 4.5000", connection)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' Rapikan data seed lama & pastikan 10 dosen + 10 mata kuliah TI 3C tersedia
            EnsureTI3CCoursesAndLecturers(connection)

            ' Hapus akun dummy mahasiswa & akun login dosen lama yang tidak dipakai lagi
            CleanupLegacySeedUsers(connection)

            ' Ensure default accounts: 1 admin, 5 mahasiswa TI 3C (password sama: 12345), 1 akun login dosen
            EnsureAccount(connection, "admin", "admin123", RoleAdmin, "Administrator")

            EnsureMahasiswaAccount(connection, "2507411027", "Arya Dwi Prasetyo", "12345", "TI 3C")
            EnsureMahasiswaAccount(connection, "2507411086", "Arraya Andika", "12345", "TI 3C")
            EnsureMahasiswaAccount(connection, "2507411026", "Deni Dwi Prasetya", "12345", "TI 3C")
            EnsureMahasiswaAccount(connection, "2507411023", "Faadhila Ravid Baladewa", "12345", "TI 3C")
            EnsureMahasiswaAccount(connection, "2507411029", "Raja Arya Darma Putra", "12345", "TI 3C")

            Try
                EnsureMahasiswaKelasLainAccounts(connection)
            Catch
            End Try

            Using cmd As New MySqlCommand(
                "UPDATE users SET kelas = 'TI 3C' WHERE role = 'mahasiswa' AND (kelas IS NULL OR TRIM(kelas) = '')",
                connection)
                cmd.ExecuteNonQuery()
            End Using

            Dim asepId As Integer = EnsureDaftarAkunDosen(connection)
        Catch
        End Try

        Try
            EnsureInstrumenEdom(connection)
        Catch
        End Try

        Try
            EnsureSampleEdomFeedback(connection)
        Catch
        End Try

        schemaInitialized = True
    End Sub

    ' ---------- Instrumen EDOM (butir pertanyaan & jawaban per butir) ----------

    Public Const KompetensiPedagogik As String = "pedagogik"
    Public Const KompetensiProfesional As String = "profesional"
    Public Const KompetensiKepribadian As String = "kepribadian"
    Public Const KompetensiSosial As String = "sosial"

    Public ReadOnly DaftarKompetensi As String() = {
        KompetensiPedagogik,
        KompetensiProfesional,
        KompetensiKepribadian,
        KompetensiSosial
    }

    Public ReadOnly DaftarProdi As String() = {"TI", "TMD", "TMJ", "RKS"}

    Public Const PeriodeGanjilDefault As String = "2026/2027 Ganjil"
    Public Const PeriodeGenapDefault As String = "2026/2027 Genap"

    Public ReadOnly DaftarPeriodeSemester As (Kode As String, Label As String)() = {
        (PeriodeGanjilDefault, "2026/2027 - Semester Ganjil"),
        (PeriodeGenapDefault, "2026/2027 - Semester Genap")
    }

    Public Function LabelPeriode(periode As String) As String
        Dim p As String = If(periode, "").Trim()
        For Each item In DaftarPeriodeSemester
            If String.Equals(item.Kode, p, StringComparison.OrdinalIgnoreCase) Then
                Return item.Label
            End If
        Next
        Return If(p.Length > 0, p, "2026/2027 - Semester Ganjil")
    End Function

    ' Butir sesuai INSTRUMEN EDOM 2023 (skala 1-5).
    Private ReadOnly InstrumenEdom2023 As (Nomor As Integer, Kompetensi As String, Pertanyaan As String)() = {
        (1, KompetensiPedagogik, "Kesiapan memberikan kuliah dan/atau praktek/praktikum"),
        (2, KompetensiPedagogik, "Keteraturan dan ketertiban penyelenggaraan perkuliahan"),
        (3, KompetensiPedagogik, "Kemampuan menghidupkan suasana kelas"),
        (4, KompetensiPedagogik, "Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas"),
        (5, KompetensiPedagogik, "Pemanfaatan media dan teknologi pembelajaran"),
        (6, KompetensiPedagogik, "Keanekaragaman cara pengukuran/penilaian hasil belajar"),
        (7, KompetensiPedagogik, "Pemberian umpan balik terhadap tugas/penilaian"),
        (8, KompetensiPedagogik, "Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah"),
        (9, KompetensiPedagogik, "Kesesuaian nilai yang diberikan dengan hasil belajar"),
        (10, KompetensiProfesional, "Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)"),
        (11, KompetensiProfesional, "Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi"),
        (12, KompetensiProfesional, "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain"),
        (13, KompetensiProfesional, "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan"),
        (14, KompetensiProfesional, "Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)"),
        (15, KompetensiProfesional, "Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan"),
        (16, KompetensiProfesional, "Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen"),
        (17, KompetensiProfesional, "Kemampuan menggunakan beragam teknologi komunikasi"),
        (18, KompetensiKepribadian, "Kewibawaan sebagai pribadi dosen"),
        (19, KompetensiKepribadian, "Kearifan dalam mengambil keputusan"),
        (20, KompetensiKepribadian, "Menjadi contoh dalam bersikap dan berperilaku"),
        (21, KompetensiKepribadian, "Satu kata dan tindakan"),
        (22, KompetensiKepribadian, "Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi"),
        (23, KompetensiKepribadian, "Adil dalam memperlakukan mahasiswa"),
        (24, KompetensiSosial, "Kemampuan menyampaikan pendapat"),
        (25, KompetensiSosial, "Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa"),
        (26, KompetensiSosial, "Mengenal dengan baik mahasiswa yang mengikuti kuliahnya"),
        (27, KompetensiSosial, "Toleransi terhadap keberagaman mahasiswa")
    }

    Public Function JudulKompetensi(kompetensi As String) As String
        Select Case If(kompetensi, "").Trim().ToLowerInvariant()
            Case KompetensiPedagogik : Return "A. Kompetensi Pedagogik"
            Case KompetensiProfesional : Return "B. Kompetensi Profesional"
            Case KompetensiKepribadian : Return "C. Kompetensi Kepribadian"
            Case KompetensiSosial : Return "D. Kompetensi Sosial"
            Case Else : Return "Kompetensi Lainnya"
        End Select
    End Function

    Private Sub EnsureInstrumenEdom(connection As MySqlConnection)
        Using cmd As New MySqlCommand(
            "CREATE TABLE IF NOT EXISTS edom_pertanyaan (" &
            "  id INT AUTO_INCREMENT PRIMARY KEY," &
            "  nomor INT NOT NULL," &
            "  kompetensi VARCHAR(20) NOT NULL," &
            "  pertanyaan VARCHAR(255) NOT NULL," &
            "  aktif TINYINT(1) NOT NULL DEFAULT 1," &
            "  UNIQUE KEY uq_pertanyaan_nomor (nomor)" &
            ")", connection)
            cmd.ExecuteNonQuery()
        End Using

        ' Tipe kolom FK harus sama persis dengan kolom induknya. Tabel induk bisa dibuat oleh
        ' aplikasi (INT) atau oleh database\winforms_login.sql (INT UNSIGNED), jadi dicek dulu.
        Dim pengisianIdType As String = GetIntColumnType(connection, "edom_pengisian", "id")
        Dim pertanyaanIdType As String = GetIntColumnType(connection, "edom_pertanyaan", "id")

        Dim kolomJawaban As String =
            "  id INT AUTO_INCREMENT PRIMARY KEY," &
            $"  pengisian_id {pengisianIdType} NOT NULL," &
            $"  pertanyaan_id {pertanyaanIdType} NOT NULL," &
            "  nilai TINYINT NOT NULL," &
            "  UNIQUE KEY uq_jawaban (pengisian_id, pertanyaan_id)"

        Try
            Using cmd As New MySqlCommand(
                "CREATE TABLE IF NOT EXISTS edom_jawaban (" & kolomJawaban & "," &
                "  CONSTRAINT fk_jawaban_pengisian FOREIGN KEY (pengisian_id) REFERENCES edom_pengisian (id) ON DELETE CASCADE," &
                "  CONSTRAINT fk_jawaban_pertanyaan FOREIGN KEY (pertanyaan_id) REFERENCES edom_pertanyaan (id) ON DELETE CASCADE" &
                ")", connection)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As MySqlException
            ' Database lama yang tidak mendukung FK tetap bisa dipakai; penghapusan jawaban
            ' juga dilakukan manual di DeleteDosen/DeleteMataKuliah.
            Using cmd As New MySqlCommand("CREATE TABLE IF NOT EXISTS edom_jawaban (" & kolomJawaban & ")", connection)
                cmd.ExecuteNonQuery()
            End Using
        End Try

        Dim jumlahPertanyaan As Integer
        Using cmd As New MySqlCommand("SELECT COUNT(*) FROM edom_pertanyaan", connection)
            jumlahPertanyaan = Convert.ToInt32(cmd.ExecuteScalar())
        End Using

        If jumlahPertanyaan = 0 Then
            Using cmd As New MySqlCommand(
                "INSERT IGNORE INTO edom_pertanyaan (nomor, kompetensi, pertanyaan) VALUES (@n, @k, @p)", connection)
                cmd.Parameters.Add("@n", MySqlDbType.Int32)
                cmd.Parameters.Add("@k", MySqlDbType.VarChar)
                cmd.Parameters.Add("@p", MySqlDbType.VarChar)

                For Each butir In InstrumenEdom2023
                    cmd.Parameters("@n").Value = butir.Nomor
                    cmd.Parameters("@k").Value = butir.Kompetensi
                    cmd.Parameters("@p").Value = butir.Pertanyaan
                    cmd.ExecuteNonQuery()
                Next
            End Using
        End If

        ' Merapikan butir yang terlanjur bernomor di luar kelompok kompetensinya
        ' (mis. butir Pedagogik di nomor paling akhir). Tidak mengubah apa pun jika sudah rapi.
        Using tx As MySqlTransaction = connection.BeginTransaction()
            Try
                UrutkanUlangNomorPertanyaan(connection, tx)
                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub

    Private Function GetIntColumnType(connection As MySqlConnection, table As String, column As String) As String
        Using cmd As New MySqlCommand(
            "SELECT COLUMN_TYPE FROM information_schema.COLUMNS " &
            "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @t AND COLUMN_NAME = @c", connection)
            cmd.Parameters.AddWithValue("@t", table)
            cmd.Parameters.AddWithValue("@c", column)
            Dim res As Object = cmd.ExecuteScalar()
            Dim columnType As String = If(res Is Nothing OrElse res Is DBNull.Value, "", res.ToString())
            Return If(columnType.IndexOf("unsigned", StringComparison.OrdinalIgnoreCase) >= 0, "INT UNSIGNED", "INT")
        End Using
    End Function

    Private Sub EnsureAccount(connection As MySqlConnection, username As String, password As String, role As String, Optional nama As String = Nothing)
        Dim exists As Integer
        Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username = @u", connection)
            checkCmd.Parameters.AddWithValue("@u", username)
            exists = Convert.ToInt32(checkCmd.ExecuteScalar())
        End Using

        If exists = 0 Then
            If role = RoleAdmin Then
                Using adminCntCmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM users WHERE LOWER(TRIM(role)) = 'admin'", connection)
                    If Convert.ToInt32(adminCntCmd.ExecuteScalar()) > 0 Then
                        Return
                    End If
                End Using
            End If

            Using insertCmd As New MySqlCommand(
                "INSERT INTO users (username, nama, password, role) VALUES (@u, @n, @p, @r)", connection)
                insertCmd.Parameters.AddWithValue("@u", username)
                insertCmd.Parameters.AddWithValue("@n", NullIfEmpty(nama))
                insertCmd.Parameters.AddWithValue("@p", password)
                insertCmd.Parameters.AddWithValue("@r", role)
                insertCmd.ExecuteNonQuery()
            End Using
        ElseIf role = RoleAdmin Then
            Using updateCmd As New MySqlCommand(
                "UPDATE users SET role = 'admin', nama = COALESCE(NULLIF(TRIM(nama), ''), @n) WHERE username = @u", connection)
                updateCmd.Parameters.AddWithValue("@n", NullIfEmpty(nama))
                updateCmd.Parameters.AddWithValue("@u", username)
                updateCmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    ' 10 akun login dosen berbasis NIP (password default: dosen123)
    Private ReadOnly DaftarAkunDosenNip As (Nip As String, NamaLengkap As String, NamaDasar As String)() = {
        ("199201302019032018", "Rizki Elisa Nalawati, S.T., M.T.", "Rizki Elisa Nalawati"),
        ("198502272015042001", "Risna Sari, S.Kom., M.T.I.", "Risna Sari"),
        ("198606072019031011", "Anggi Mardiyono, S.Kom., M.Kom.", "Anggi Mardiyono"),
        ("198410282019031005", "Asep Taufik Muharram, S.Kom., M.Kom.", "Asep Taufik Muharram"),
        ("198909092025061002", "Fajar Septian, M.Kom.", "Fajar Septian"),
        ("199708172025061006", "Chairul Fikri, M.Kom", "Chairul Fikri"),
        ("198112012015041001", "Defiana Arnaldy, S.Tp., M.Si.", "Defiana Arnaldy"),
        ("197605302008121002", "Iwan Sonjaya, S.T., M.T.", "Iwan Sonjaya"),
        ("197908032003122003", "Dr. Anita Hidayati, S.Kom., M.Kom.", "Anita Hidayati"),
        ("198411292020121002", "Bambang Warsuta, S.Kom., M.T.I.", "Bambang Warsuta")
    }

    Private Function EnsureDaftarAkunDosen(connection As MySqlConnection) As Integer
        Dim asepId As Integer = 0

        For Each d In DaftarAkunDosenNip
            Dim dosenId As Integer = 0

            ' 1. Cari baris dosen berdasarkan NIP terlebih dahulu agar tidak membuat duplikat
            Using cmd As New MySqlCommand("SELECT id FROM dosen WHERE TRIM(nidn) = @nip LIMIT 1", connection)
                cmd.Parameters.AddWithValue("@nip", d.Nip)
                Dim res As Object = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso res IsNot DBNull.Value Then
                    dosenId = Convert.ToInt32(res)
                End If
            End Using

            ' 2. Jika belum ketemu via NIP, cari berdasarkan nama dasar / nama bergelar
            If dosenId = 0 Then
                Using cmd As New MySqlCommand(
                    "SELECT id FROM dosen WHERE LOWER(TRIM(nama)) IN (LOWER(@lengkap), LOWER(@dasar)) ORDER BY id ASC LIMIT 1",
                    connection)
                    cmd.Parameters.AddWithValue("@lengkap", d.NamaLengkap)
                    cmd.Parameters.AddWithValue("@dasar", d.NamaDasar)
                    Dim res As Object = cmd.ExecuteScalar()
                    If res IsNot Nothing AndAlso res IsNot DBNull.Value Then
                        dosenId = Convert.ToInt32(res)
                    End If
                End Using
            End If

            ' 3. Perbarui gelar & NIP pada baris dosen yang sudah ada, atau sisipkan jika benar-benar belum ada
            If dosenId > 0 Then
                Try
                    Using upd As New MySqlCommand("UPDATE dosen SET nama = @nama, nidn = @nip WHERE id = @id", connection)
                        upd.Parameters.AddWithValue("@nama", d.NamaLengkap)
                        upd.Parameters.AddWithValue("@nip", d.Nip)
                        upd.Parameters.AddWithValue("@id", dosenId)
                        upd.ExecuteNonQuery()
                    End Using
                Catch
                End Try
            Else
                Using ins As New MySqlCommand("INSERT INTO dosen (nidn, nama) VALUES (@nip, @nama)", connection)
                    ins.Parameters.AddWithValue("@nip", d.Nip)
                    ins.Parameters.AddWithValue("@nama", d.NamaLengkap)
                    ins.ExecuteNonQuery()
                    dosenId = Convert.ToInt32(ins.LastInsertedId)
                End Using
            End If

            If d.Nip = "198410282019031005" Then
                asepId = dosenId
            End If

            EnsureDosenAccount(connection, d.Nip, "dosen123", RoleDosen, dosenId, d.NamaLengkap)
        Next

        Return asepId
    End Function

    Private Sub EnsureDosenAccount(connection As MySqlConnection, username As String, password As String, role As String, dosenId As Integer, Optional nama As String = Nothing)
        Dim exists As Integer
        Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username = @u", connection)
            checkCmd.Parameters.AddWithValue("@u", username)
            exists = Convert.ToInt32(checkCmd.ExecuteScalar())
        End Using

        If exists = 0 Then
            Using insertCmd As New MySqlCommand(
                "INSERT INTO users (username, nama, password, role, dosen_id) VALUES (@u, @n, @p, @r, @d)", connection)
                insertCmd.Parameters.AddWithValue("@u", username)
                insertCmd.Parameters.AddWithValue("@n", NullIfEmpty(nama))
                insertCmd.Parameters.AddWithValue("@p", password)
                insertCmd.Parameters.AddWithValue("@r", role)
                insertCmd.Parameters.AddWithValue("@d", If(dosenId > 0, dosenId, DBNull.Value))
                insertCmd.ExecuteNonQuery()
            End Using
        Else
            Using updateCmd As New MySqlCommand(
                "UPDATE users SET role = @r, dosen_id = @d, nama = COALESCE(@n, nama), " &
                "password = COALESCE(NULLIF(password, ''), @p) WHERE username = @u", connection)
                updateCmd.Parameters.AddWithValue("@r", role)
                updateCmd.Parameters.AddWithValue("@d", If(dosenId > 0, dosenId, DBNull.Value))
                updateCmd.Parameters.AddWithValue("@n", NullIfEmpty(nama))
                updateCmd.Parameters.AddWithValue("@p", password)
                updateCmd.Parameters.AddWithValue("@u", username)
                updateCmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Sub EnsureMahasiswaAccount(connection As MySqlConnection, username As String, nama As String, password As String, kelas As String)
        Dim exists As Integer
        Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username = @u", connection)
            checkCmd.Parameters.AddWithValue("@u", username)
            exists = Convert.ToInt32(checkCmd.ExecuteScalar())
        End Using

        If exists = 0 Then
            Using insertCmd As New MySqlCommand(
                "INSERT INTO users (username, nama, password, role, kelas) VALUES (@u, @n, @p, @r, @k)", connection)
                insertCmd.Parameters.AddWithValue("@u", username)
                insertCmd.Parameters.AddWithValue("@n", nama)
                insertCmd.Parameters.AddWithValue("@p", password)
                insertCmd.Parameters.AddWithValue("@r", RoleMahasiswa)
                insertCmd.Parameters.AddWithValue("@k", kelas)
                insertCmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Sub EnsureMahasiswaKelasLainAccounts(connection As MySqlConnection)
        ' Bersihkan baris users duplikat jika tabel users lama belum memiliki UNIQUE KEY pada username
        Using cleanupCmd As New MySqlCommand(
            "DELETE u1 FROM users u1 " &
            "INNER JOIN users u2 ON LOWER(TRIM(u1.username)) = LOWER(TRIM(u2.username)) AND u1.id > u2.id",
            connection)
            cleanupCmd.ExecuteNonQuery()
        End Using

        Const sql As String =
            "INSERT INTO users (username, nama, password, role, kelas, dosen_id) " &
            "SELECT CONCAT('mahasiswa', k.slug), CONCAT('mahasiswa ', LOWER(k.kelas)), '12345', 'mahasiswa', k.kelas, NULL " &
            "FROM (" &
            "  SELECT " &
            "    LOWER(REPLACE(TRIM(mk.kelas), ' ', '')) AS slug, " &
            "    MIN(TRIM(mk.kelas)) AS kelas " &
            "  FROM mata_kuliah mk " &
            "  WHERE mk.kelas IS NOT NULL " &
            "    AND TRIM(mk.kelas) <> '' " &
            "    AND UPPER(TRIM(mk.kelas)) <> 'TI 3C' " &
            "  GROUP BY LOWER(REPLACE(TRIM(mk.kelas), ' ', ''))" &
            ") AS k " &
            "WHERE NOT EXISTS (" &
            "  SELECT 1 FROM users u WHERE LOWER(TRIM(u.username)) = LOWER(CONCAT('mahasiswa', k.slug))" &
            ")"

        Using cmd As New MySqlCommand(sql, connection)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub CleanupLegacySeedUsers(connection As MySqlConnection)
        Dim legacyMahasiswa As String() = {
            "2507411001", "2507411002", "2507411003", "2507411004", "2507411005",
            "2507411006", "2507411007", "2507411008", "2507411009", "2507411010",
            "2507411011", "2507411012", "2507411013", "2507411014", "2507411015"
        }

        For Each nim In legacyMahasiswa
            Using cmd As New MySqlCommand("DELETE FROM edom_pengisian WHERE username = @u", connection)
                cmd.Parameters.AddWithValue("@u", nim)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New MySqlCommand("DELETE FROM users WHERE username = @u AND role = 'mahasiswa'", connection)
                cmd.Parameters.AddWithValue("@u", nim)
                cmd.ExecuteNonQuery()
            End Using
        Next

        Dim legacyDosenUsers As String() = {"dosen", "0012038501", "0015078802", "0021098603", "0005118004"}
        For Each u In legacyDosenUsers
            Using cmd As New MySqlCommand("DELETE FROM users WHERE username = @u AND role = 'dosen'", connection)
                cmd.Parameters.AddWithValue("@u", u)
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    ' Daftar resmi dosen & mata kuliah JTK (TI, TMD, TMJ, RKS) 2026/2027 Ganjil
    Private ReadOnly DataPengampu2026Ganjil As String() = {
        "Hata Maulana - 198410232014041001 - Dosen - TI TMD TMJ RKS: TMD-Matematika Diskrit-TMD-CCIT 1A-2026/2027-Ganjil; TMD-Matematika Diskrit-TMD-LZPU 1A-2026/2027-Ganjil; TMD-Sistem Operasi-TMD 3A-2026/2027-Ganjil; TMD-Sistem Operasi-TMD 3B-2026/2027-Ganjil; TMD-Sistem Operasi-TMD-CCIT 3A-2026/2027-Ganjil; TMD-Produksi-TMD 5A-2026/2027-Ganjil",
        "Euis Oktavianti - 198010272023212008 - Dosen - TI: TI-Matematika Diskrit-TI 1A-2026/2027-Ganjil; TI-Metode Numerik-TI 3A-2026/2027-Ganjil; TI-Metode Numerik-TI 3B-2026/2027-Ganjil; TI-Metode Numerik-TI-CCIT 3A-2026/2027-Ganjil; TI-Requirement Engineering-TI 5C-2026/2027-Ganjil; TI-Komunikasi Profesional-TI-CCIT 5A-2026/2027-Ganjil",
        "Bambang Warsuta - 198411292020121002 - Dosen - TI TMD: TI-Manajemen Proyek TIK-TI 3A-2026/2027-Ganjil; TI-Manajemen Proyek TIK-TI 3C-2026/2027-Ganjil; TI-Desain UI/UX-TI-CCIT 3A-2026/2027-Ganjil; TI-Dokumentasi Sistem-TI 5B-2026/2027-Ganjil; TI-Dokumentasi Sistem-TI 5C-2026/2027-Ganjil; TI-Etika Profesional-TI-CCIT 5A-2026/2027-Ganjil; TMD-Hukum dan Etika-TMD 3A-2026/2027-Ganjil",
        "Susana Dwi Yulianti - 198605222023212032 - Dosen - TMJ RKS: TMJ-Matematika Diskrit-TMJ-CCIT 1A-2026/2027-Ganjil; TMJ-Rekayasa Perangkat Lunak-TMJ 3B-2026/2027-Ganjil; TMJ-Pemrograman web (Front, Back End)-TMJ 3C-2026/2027-Ganjil; TMJ-Pemrograman web (Front, Back End)-TMJ-CCIT 3A-2026/2027-Ganjil; TMJ-Etika Profesional-TMJ 5A-2026/2027-Ganjil; TMJ-Etika Profesional-TMJ 5B-2026/2027-Ganjil; RKS-Matematika Diskrit-RKS 1A-2026/2027-Ganjil; RKS-Matematika Diskrit-RKS 1B-2026/2027-Ganjil",
        "Mira Rosalina - 198701072022032004 - Dosen - TMD: TMD-Pengantar Teknologi Informasi dan Komunikasi-TMD-LZPU 1A-2026/2027-Ganjil; TMD-Pemodelan 3D-TMD 3A-2026/2027-Ganjil; TMD-Pengujian dan Evaluasi-TMD 5A-2026/2027-Ganjil; TMD-Pasca Produksi-TMD 5C-2026/2027-Ganjil; TMD-Pasca Produksi-TMD-CCIT 5A-2026/2027-Ganjil",
        "Iik Muhamad Malik Matin - 199408202022031009 - Dosen - TMJ RKS: TMJ-Infrastruktur Jaringan/ perutean dan penyambungan-TMJ 3A-2026/2027-Ganjil; TMJ-Infrastruktur Jaringan/ perutean dan penyambungan-TMJ 3B-2026/2027-Ganjil; TMJ-Infrastruktur Jaringan/ perutean dan penyambungan-TMJ 3C-2026/2027-Ganjil; TMJ-Infrastruktur Jaringan/ perutean dan penyambungan-TMJ-CCIT 3A-2026/2027-Ganjil; TMJ-Pemodelan Jaringan-TMJ 5A-2026/2027-Ganjil; TMJ-Pemodelan Jaringan-TMJ-CCIT 5A-2026/2027-Ganjil; RKS-Pengantar Teknologi Informasi dan Komunikasi-RKS 1A-2026/2027-Ganjil",
        "Rizki Elisa Nalawati - 199201302019032018 - Dosen - TI: TI-Matematika Diskrit-TI-MSU 1A-2026/2027-Ganjil; TI-Kecerdasan Buatan-TI 3B-2026/2027-Ganjil; TI-Kecerdasan Buatan-TI 3C-2026/2027-Ganjil; TI-Kecerdasan Buatan-TI-CCIT 3A-2026/2027-Ganjil; TI-Pemodelan Sistem-TI 5A-2026/2027-Ganjil; TI-Pemodelan Sistem-TI 5C-2026/2027-Ganjil",
        "Maria Agustin - 197509152003122003 - Dosen - TI TMJ: TI-Matematika Diskrit-TI-CCIT 1A-2026/2027-Ganjil; TMJ-Rekayasa Perangkat Lunak-TMJ 3A-2026/2027-Ganjil; TMJ-Rekayasa Perangkat Lunak-TMJ 3C-2026/2027-Ganjil; TMJ-Etika Profesional-TMJ 5C-2026/2027-Ganjil; TMJ-Etika Profesional-TMJ-CCIT 5A-2026/2027-Ganjil",
        "Anita Hidayati - 197908032003122003 - Dosen - TI TMJ: TI-Analisis dan Desain Sistem Informasi-TI 3A-2026/2027-Ganjil; TI-Analisis dan Desain Sistem Informasi-TI 3B-2026/2027-Ganjil; TI-Analisis dan Desain Sistem Informasi-TI 3C-2026/2027-Ganjil; TI-Requirement Engineering-TI 5A-2026/2027-Ganjil; TI-Requirement Engineering-TI 5B-2026/2027-Ganjil; TI-Requirement Engineering-TI-CCIT 5A-2026/2027-Ganjil; TMJ-Rekayasa Perangkat Lunak-TMJ-CCIT 3A-2026/2027-Ganjil",
        "Dewi Yanti Liliana - 198111162005012004 - Dosen - TI TMJ: TI-Algoritma & Pemrograman-TI-LZPU 1A-2026/2027-Ganjil; TI-Kecerdasan Buatan-TI 3A-2026/2027-Ganjil; TI-Perencanaan Sistem-TI 5A-2026/2027-Ganjil; TI-Perencanaan Sistem-TI 5C-2026/2027-Ganjil; TMJ-Algoritma dan Pemrograman-TMJ 1B-2026/2027-Ganjil",
        "Mera Kartika Delimayanti - 197904282005012002 - Dosen - TI: TI-Matematika Diskrit-TI-CCIT 1B-2026/2027-Ganjil; TI-Pemodelan Sistem-TI 5B-2026/2027-Ganjil; TI-Pemodelan Sistem-TI-CCIT 5A-2026/2027-Ganjil",
        "Risna Sari - 198502272015042001 - Dosen - TI: TI-Pemrograman Basis Data-TI 3A-2026/2027-Ganjil; TI-Pemrograman Basis Data-TI 3B-2026/2027-Ganjil; TI-Pemrograman Basis Data-TI 3C-2026/2027-Ganjil; TI-Analisis dan Desain Sistem Informasi-TI-CCIT 3A-2026/2027-Ganjil; TI-Perencanaan Sistem-TI 5B-2026/2027-Ganjil; TI-Perencanaan Sistem-TI 5C-2026/2027-Ganjil; TI-Perencanaan Sistem-TI-CCIT 5A-2026/2027-Ganjil",
        "Anggi Mardiyono - 198606072019031011 - Dosen - TI TMD TMJ: TI-Sistem Operasi-TI 1A-2026/2027-Ganjil; TI-Sistem Operasi-TI-LZPU 1A-2026/2027-Ganjil; TI-Grafika Komputer-TI 3C-2026/2027-Ganjil; TI-Implementasi Sistem-TI 5A-2026/2027-Ganjil; TI-Implementasi Sistem-TI 5B-2026/2027-Ganjil; TMD-Sistem Operasi-TMD 3C-2026/2027-Ganjil; TMJ-Pengantar Teknologi Informasi dan Komunikasi-TMJ 1B-2026/2027-Ganjil",
        "Asep Taufik Muharram - 198410282019031005 - Dosen - TI: TI-Organisasi & Arsitektur Komputer-TI 1A-2026/2027-Ganjil; TI-Organisasi & Arsitektur Komputer-TI 1B-2026/2027-Ganjil; TI-Organisasi & Arsitektur Komputer-TI-MSU 1A-2026/2027-Ganjil; TI-Desain UI/UX-TI 3B-2026/2027-Ganjil; TI-Pemrograman Web Lanjut-TI 3C-2026/2027-Ganjil; TI-Implementasi Sistem-TI 5C-2026/2027-Ganjil; TI-Implementasi Sistem-TI-CCIT 5A-2026/2027-Ganjil",
        "Iklima Ermis Ismail - 198807122018032001 - Dosen - TI TMD TMJ: TI-Algoritma & Pemrograman-TI 1B-2026/2027-Ganjil; TI-Algoritma & Pemrograman-TI 1C-2026/2027-Ganjil; TI-Algoritma & Pemrograman-TI-MSU 1A-2026/2027-Ganjil; TI-Dokumentasi Sistem-TI 5A-2026/2027-Ganjil; TI-Dokumentasi Sistem-TI-CCIT 5A-2026/2027-Ganjil; TMD-Matematika Diskrit-TMD 1C-2026/2027-Ganjil; TMJ-Algoritma dan Pemrograman-TMJ 1A-2026/2027-Ganjil",
        "Ayres Pradiptyas - 198709122022032005 - Dosen - TI TMD: TI-Pancasila-TI 1A-2026/2027-Ganjil; TI-Pancasila-TI-CCIT 1A-2026/2027-Ganjil; TI-Pancasila-TI-CCIT 1B-2026/2027-Ganjil; TI-Pancasila-TI-MSU 1A-2026/2027-Ganjil; TI-Etika Profesional-TI 5B-2026/2027-Ganjil; TI-Komunikasi Profesional-TI 5C-2026/2027-Ganjil; TMD-Pancasila-TMD 1A-2026/2027-Ganjil; TMD-Pengantar Teknologi Informasi dan Komunikasi-TMD 1B-2026/2027-Ganjil",
        "Mauli Denil - 199209092025061007 - Dosen - TI TMD: TI-Bahasa Inggris untuk TIK-TI 1A-2026/2027-Ganjil; TI-Bahasa Inggris untuk TIK-TI 1C-2026/2027-Ganjil; TI-Bahasa Inggris untuk TIK-TI-CCIT 1A-2026/2027-Ganjil; TI-Bahasa Inggris untuk TIK-TI-CCIT 1B-2026/2027-Ganjil; TI-Komunikasi Profesional-TI 5A-2026/2027-Ganjil; TI-Komunikasi Profesional-TI 5B-2026/2027-Ganjil; TMD-Bahasa Inggris untuk TIK-TMD 1B-2026/2027-Ganjil",
        "Fajar Septian - 198909092025061002 - Dosen - TI TMD: TI-Organisasi & Arsitektur Komputer-TI-LZPU 1A-2026/2027-Ganjil; TI-Grafika Komputer-TI 3A-2026/2027-Ganjil; TI-Grafika Komputer-TI 3B-2026/2027-Ganjil; TI-Metode Numerik-TI 3C-2026/2027-Ganjil; TI-Grafika Komputer-TI-CCIT 3A-2026/2027-Ganjil; TI-Etika Profesional-TI 5A-2026/2027-Ganjil; TI-Etika Profesional-TI 5C-2026/2027-Ganjil; TMD-Algoritma dan Pemrograman-TMD 1B-2026/2027-Ganjil; TMD-Algoritma dan Pemrograman-TMD 1C-2026/2027-Ganjil",
        "Chairul Fikri - 199708172025061006 - Dosen - TI TMJ: TI-Matematika Diskrit-TI 1B-2026/2027-Ganjil; TI-Organisasi & Arsitektur Komputer-TI 1C-2026/2027-Ganjil; TI-Sistem Operasi-TI-MSU 1A-2026/2027-Ganjil; TI-Pemrograman Visual-TI 3A-2026/2027-Ganjil; TI-Pemrograman Visual-TI 3B-2026/2027-Ganjil; TI-Pemrograman Visual-TI 3C-2026/2027-Ganjil; TI-Pemrograman Visual-TI-CCIT 3A-2026/2027-Ganjil; TMJ-Matematika Diskrit-TMJ 1C-2026/2027-Ganjil",
        "Prihatin Oktivasari - 197910062003122001 - Dosen - TMJ RKS: TMJ-Dokumentasi Jaringan-TMJ 5A-2026/2027-Ganjil; TMJ-Dokumentasi Jaringan-TMJ 5B-2026/2027-Ganjil; TMJ-Dokumentasi Jaringan-TMJ-CCIT 5A-2026/2027-Ganjil; RKS-Fisika Dasar-RKS 1A-2026/2027-Ganjil; RKS-Fisika Dasar-RKS 1B-2026/2027-Ganjil",
        "Defiana Arnaldy - 198112012015041001 - Dosen - TI TMJ RKS: TI-Sistem Operasi-TI 1B-2026/2027-Ganjil; TI-Sistem Terdistribusi-TI 3C-2026/2027-Ganjil; TMJ-Analisis Permintaan Jaringan-TMJ 5A-2026/2027-Ganjil; TMJ-Analisis Permintaan Jaringan-TMJ 5B-2026/2027-Ganjil; TMJ-Analisis Permintaan Jaringan-TMJ 5C-2026/2027-Ganjil; TMJ-Analisis Permintaan Jaringan-TMJ-CCIT 5A-2026/2027-Ganjil; RKS-Sistem Operasi-RKS 1B-2026/2027-Ganjil",
        "Ayu Rosyida Zain - 198910112018032002 - Dosen - TI TMJ RKS: TI-Sistem Operasi-TI 1C-2026/2027-Ganjil; TMJ-Matematika Diskrit-TMJ 1B-2026/2027-Ganjil; TMJ-Metode Numerik-TMJ-CCIT 3A-2026/2027-Ganjil; TMJ-Pemodelan Jaringan-TMJ 5B-2026/2027-Ganjil; TMJ-Pemodelan Jaringan-TMJ 5C-2026/2027-Ganjil; RKS-Sistem Operasi-RKS 1A-2026/2027-Ganjil",
        "Indra Hermawan - 198703132019031012 - Dosen - TMD TMJ: TMD-Pengantar Teknologi Informasi dan Komunikasi-TMD 1C-2026/2027-Ganjil; TMD-Pengantar Teknologi Informasi dan Komunikasi-TMD-CCIT 1A-2026/2027-Ganjil; TMJ-Pengantar Teknologi Informasi dan Komunikasi-TMJ 1A-2026/2027-Ganjil; TMJ-Pengantar Teknologi Informasi dan Komunikasi-TMJ 1C-2026/2027-Ganjil; TMJ-Komunikasi Profesional-TMJ 5A-2026/2027-Ganjil; TMJ-Komunikasi Profesional-TMJ 5B-2026/2027-Ganjil; TMJ-Komunikasi Profesional-TMJ 5C-2026/2027-Ganjil; TMJ-Komunikasi Profesional-TMJ-CCIT 5A-2026/2027-Ganjil",
        "Asep Kurniawan - 199109262019031012 - Dosen - TMJ RKS: TMJ-Jaringan Komputer-TMJ 1C-2026/2027-Ganjil; TMJ-Keamanan Komputer-TMJ 3C-2026/2027-Ganjil; TMJ-Perencanaan Jaringan-TMJ 5A-2026/2027-Ganjil; TMJ-Perencanaan Jaringan-TMJ 5B-2026/2027-Ganjil; TMJ-Perencanaan Jaringan-TMJ 5C-2026/2027-Ganjil; TMJ-Perencanaan Jaringan-TMJ-CCIT 5A-2026/2027-Ganjil; RKS-Jaringan Komputer-RKS 1B-2026/2027-Ganjil",
        "Ariawan Andi Suhandana - 198501292010121003 - Dosen - TI TMJ RKS: TI-Algoritma & Pemrograman-TI 1A-2026/2027-Ganjil; TMJ-Algoritma dan Pemrograman-TMJ 1C-2026/2027-Ganjil; TMJ-Algoritma dan Pemrograman-TMJ-CCIT 1A-2026/2027-Ganjil; TMJ-Pemrograman Berorientasi Objek-TMJ 3A-2026/2027-Ganjil; TMJ-Pemrograman Berorientasi Objek-TMJ 3B-2026/2027-Ganjil; TMJ-Pemrograman Berorientasi Objek-TMJ 3C-2026/2027-Ganjil; RKS-Algoritma dan Pemrograman Dasar-RKS 1A-2026/2027-Ganjil",
        "Chandra Wirawan - 198211282024211009 - Dosen - TMJ: TMJ-Piranti Komputer-TMJ 1A-2026/2027-Ganjil; TMJ-Piranti Komputer-TMJ 1B-2026/2027-Ganjil; TMJ-Piranti Komputer-TMJ 1C-2026/2027-Ganjil; TMJ-Piranti Komputer-TMJ-CCIT 1A-2026/2027-Ganjil; TMJ-Pemrograman web (Front, Back End)-TMJ 3A-2026/2027-Ganjil; TMJ-Pemrograman web (Front, Back End)-TMJ 3B-2026/2027-Ganjil; TMJ-Implementasi Jaringan-TMJ 5B-2026/2027-Ganjil; TMJ-Dokumentasi Jaringan-TMJ 5C-2026/2027-Ganjil",
        "Dwi Ermawati - 199106202025062002 - Dosen - TMJ: TMJ-Pengantar Teknologi Informasi dan Komunikasi-TMJ 1A-2026/2027-Ganjil; TMJ-Sistem Operasi-TMJ 1B-2026/2027-Ganjil; TMJ-Pengantar Teknologi Informasi dan Komunikasi-TMJ 1C-2026/2027-Ganjil; TMJ-Implementasi Jaringan-TMJ 5A-2026/2027-Ganjil; TMJ-Implementasi Jaringan-TMJ 5B-2026/2027-Ganjil; TMJ-Dokumentasi Jaringan-TMJ 5C-2026/2027-Ganjil",
        "Ratna Widya Iswara - 199206052022032008 - Dosen - TI TMD TMJ: TI-Bahasa Inggris untuk TIK-TI 1B-2026/2027-Ganjil; TMD-Bahasa Inggris untuk TIK-TMD 1A-2026/2027-Ganjil; TMD-Pancasila-TMD 1C-2026/2027-Ganjil; TMD-Bahasa Mandarin-TMD-LZPU 1A-2026/2027-Ganjil; TMJ-Bahasa Inggris untuk TIK-TMJ-CCIT 1A-2026/2027-Ganjil; TMJ-English for IT Professional-TMJ 3A-2026/2027-Ganjil; TMJ-English for IT Professional-TMJ 3B-2026/2027-Ganjil; TMJ-English for IT Professional-TMJ 3C-2026/2027-Ganjil; TMJ-English for IT Professional-TMJ-CCIT 3A-2026/2027-Ganjil",
        "Dinda Kadarwati - 199403102022032016 - Dosen - TMD TMJ RKS: TMD-Pancasila-TMD-LZPU 1A-2026/2027-Ganjil; TMD-Kewarganegaraan-TMD 3B-2026/2027-Ganjil; TMD-Bahasa Indonesia-TMD 3C-2026/2027-Ganjil; TMJ-Bahasa Indonesia-TMJ 1A-2026/2027-Ganjil; TMJ-Bahasa Indonesia-TMJ 1B-2026/2027-Ganjil; TMJ-Bahasa Indonesia-TMJ 1C-2026/2027-Ganjil; TMJ-Bahasa Indonesia-TMJ-CCIT 1A-2026/2027-Ganjil; RKS-Pancasila-RKS 1A-2026/2027-Ganjil; RKS-Pancasila-RKS 1B-2026/2027-Ganjil",
        "Iwan Sonjaya - 197605302008121002 - Dosen - TI TMD: TI-Desain UI/UX-TI 3A-2026/2027-Ganjil; TI-Desain UI/UX-TI 3C-2026/2027-Ganjil; TMD-Perancangan dan Pengembangan Game-TMD 3A-2026/2027-Ganjil; TMD-Perancangan dan Pengembangan Game-TMD 3B-2026/2027-Ganjil; TMD-Perancangan dan Pengembangan Game-TMD 3C-2026/2027-Ganjil; TMD-Perancangan dan Pengembangan Game-TMD-CCIT 3A-2026/2027-Ganjil; TMD-Pengujian dan Evaluasi-TMD 5C-2026/2027-Ganjil; TMD-Pengujian dan Evaluasi-TMD-CCIT 5A-2026/2027-Ganjil",
        "Noorlela Marcheta - 199303022019032022 - Dosen - TMD: TMD-Pengantar Multimedia-TMD 1A-2026/2027-Ganjil; TMD-Pengantar Multimedia-TMD 1B-2026/2027-Ganjil; TMD-Pengantar Multimedia-TMD 1C-2026/2027-Ganjil; TMD-Pengantar Multimedia-TMD-LZPU 1A-2026/2027-Ganjil; TMD-Rekayasa Perangkat Lunak Multimedia-TMD 3A-2026/2027-Ganjil; TMD-Dokumentasi Produk-TMD-CCIT 5A-2026/2027-Ganjil",
        "Ade Rahma Yuly - 199007252020122012 - Dosen - TMD: TMD-Pengantar Desain Komunikasi Visual-TMD 1A-2026/2027-Ganjil; TMD-Pengantar Desain Komunikasi Visual-TMD 1B-2026/2027-Ganjil; TMD-Pengantar Desain Komunikasi Visual-TMD 1C-2026/2027-Ganjil; TMD-Pengantar Desain Komunikasi Visual-TMD-LZPU 1A-2026/2027-Ganjil; TMD-Desain Web-TMD 3A-2026/2027-Ganjil; TMD-Pra Produksi-TMD 5B-2026/2027-Ganjil; TMD-Pra Produksi-TMD 5C-2026/2027-Ganjil; TMD-Produksi-TMD-CCIT 5A-2026/2027-Ganjil",
        "Malisa Huzaifa - 199110042019032024 - Dosen - TMD: TMD-Algoritma dan Pemrograman-TMD 1A-2026/2027-Ganjil; TMD-Algoritma dan Pemrograman-TMD-CCIT 1A-2026/2027-Ganjil; TMD-Algoritma dan Pemrograman-TMD-LZPU 1A-2026/2027-Ganjil; TMD-Pemrograman Berbasis Objek-TMD 3A-2026/2027-Ganjil; TMD-Pemrograman Berbasis Objek-TMD-CCIT 3A-2026/2027-Ganjil; TMD-Pasca Produksi-TMD 5A-2026/2027-Ganjil; TMD-Pasca Produksi-TMD 5B-2026/2027-Ganjil; TMD-Dokumentasi Produk-TMD 5C-2026/2027-Ganjil",
        "Yoyok Sabar Waluyo - 197011061998021001 - Dosen - TMD: TMD-Bahasa Inggris untuk TIK-TMD 1C-2026/2027-Ganjil; TMD-Hukum dan Etika-TMD 3B-2026/2027-Ganjil; TMD-Kewarganegaraan-TMD-CCIT 3A-2026/2027-Ganjil; TMD-Etika Profesi-TMD 5A-2026/2027-Ganjil; TMD-Etika Profesi-TMD 5B-2026/2027-Ganjil; TMD-Etika Profesi-TMD 5C-2026/2027-Ganjil; TMD-Etika Profesi-TMD-CCIT 5A-2026/2027-Ganjil",
        "Fitria Nugrahani - 198905102022032006 - Dosen - TMD TMJ: TMD-Pancasila-TMD-CCIT 1A-2026/2027-Ganjil; TMD-Kewarganegaraan-TMD 3A-2026/2027-Ganjil; TMD-Hukum dan Etika-TMD 3C-2026/2027-Ganjil; TMD-Komunikasi Profesional-TMD 5A-2026/2027-Ganjil; TMD-Komunikasi Profesional-TMD 5B-2026/2027-Ganjil; TMD-Komunikasi Profesional-TMD 5C-2026/2027-Ganjil; TMD-Komunikasi Profesional-TMD-CCIT 5A-2026/2027-Ganjil; TMJ-Kewarganegaraan-TMJ-CCIT 1A-2026/2027-Ganjil",
        "Sinantya Feranti Anindya - 199302012022032010 - Dosen - TMD: TMD-Pengantar Teknologi Informasi dan Komunikasi-TMD 1A-2026/2027-Ganjil; TMD-Grafika Komputer-TMD 3A-2026/2027-Ganjil; TMD-Grafika Komputer-TMD-CCIT 3A-2026/2027-Ganjil; TMD-Pra Produksi-TMD 5A-2026/2027-Ganjil; TMD-Produksi-TMD 5B-2026/2027-Ganjil; TMD-Produksi-TMD 5C-2026/2027-Ganjil; TMD-Pra Produksi-TMD-CCIT 5A-2026/2027-Ganjil",
        "Fachroni Arbi Murad - 9202017012019840513 - Dosen - TI TMJ RKS: TI-Sistem Terdistribusi-TI 3A-2026/2027-Ganjil; TI-Sistem Terdistribusi-TI 3B-2026/2027-Ganjil; TMJ-Jaringan Komputer-TMJ 1A-2026/2027-Ganjil; TMJ-Jaringan Komputer-TMJ 1B-2026/2027-Ganjil; TMJ-Organisasi & Arsitektur Komputer-TMJ 3C-2026/2027-Ganjil; TMJ-Implementasi Jaringan-TMJ 5C-2026/2027-Ganjil; TMJ-Implementasi Jaringan-TMJ-CCIT 5A-2026/2027-Ganjil; RKS-Jaringan Komputer-RKS 1A-2026/2027-Ganjil",
        "Andika Riyadi Jasril - 199108142025061008 - Dosen - TMJ RKS: TMJ-Sistem Operasi-TMJ 1A-2026/2027-Ganjil; TMJ-Sistem Operasi-TMJ 1B-2026/2027-Ganjil; TMJ-Sistem Operasi-TMJ 1C-2026/2027-Ganjil; TMJ-Jaringan Komputer-TMJ-CCIT 1A-2026/2027-Ganjil; TMJ-Keamanan Komputer-TMJ 3A-2026/2027-Ganjil; TMJ-Keamanan Komputer-TMJ 3B-2026/2027-Ganjil; TMJ-Implementasi Jaringan-TMJ 5A-2026/2027-Ganjil; RKS-Pengantar Teknologi Informasi dan Komunikasi-RKS 1B-2026/2027-Ganjil",
        "Agus Setiawan - 520000000000000588 - Dosen - TMD TMJ: TMD-Matematika Diskrit-TMD 1A-2026/2027-Ganjil; TMD-Matematika Diskrit-TMD 1B-2026/2027-Ganjil; TMJ-Metode Numerik-TMJ 3A-2026/2027-Ganjil; TMJ-Metode Numerik-TMJ 3B-2026/2027-Ganjil; TMJ-Metode Numerik-TMJ 3C-2026/2027-Ganjil",
        "Muhammad Abdul Hadi - 520000000000000226 - Dosen - TI TMD: TI-Manajemen Proyek TIK-TI 3B-2026/2027-Ganjil; TMD-Rekayasa Perangkat Lunak Multimedia-TMD 3B-2026/2027-Ganjil; TMD-Rekayasa Perangkat Lunak Multimedia-TMD 3C-2026/2027-Ganjil",
        "Aryajaya Alamsyah - 520000000000000676 - Dosen - TMD: TMD-Pemrograman Berbasis Objek-TMD 3B-2026/2027-Ganjil; TMD-Pemrograman Berbasis Objek-TMD 3C-2026/2027-Ganjil",
        "Asep Erlan Maulana - 520000000000000658 - Dosen - TMD: TMD-Desain Web-TMD 3B-2026/2027-Ganjil; TMD-Desain Web-TMD 3C-2026/2027-Ganjil; TMD-Desain Web-TMD-CCIT 3A-2026/2027-Ganjil",
        "Budiarto - 520000000000000745 - Dosen - TMJ: TMJ-Organisasi & Arsitektur Komputer-TMJ 3A-2026/2027-Ganjil; TMJ-Organisasi & Arsitektur Komputer-TMJ 3B-2026/2027-Ganjil",
        "Feri Fahrianto - 520000000000000021 - Dosen - RKS: RKS-Algoritma dan Pemrograman Dasar-RKS 1B-2026/2027-Ganjil",
        "Ikbal Maulana - 520000000000000746 - Dosen - TI: TI-Pemrograman Web Lanjut-TI 3A-2026/2027-Ganjil; TI-Pemrograman Web Lanjut-TI 3B-2026/2027-Ganjil",
        "Indah Sari Mukarrahmah - 520000000000000302 - Dosen - TMD: TMD-Pemodelan 3D-TMD 3B-2026/2027-Ganjil; TMD-Pemodelan 3D-TMD 3C-2026/2027-Ganjil; TMD-Pengujian dan Evaluasi-TMD 5B-2026/2027-Ganjil",
        "Mahbubul Wathoni - 520000000000000233 - Dosen - TMD: TMD-Grafika Komputer-TMD 3B-2026/2027-Ganjil; TMD-Grafika Komputer-TMD 3C-2026/2027-Ganjil",
        "Oscar Rachman - 520000000000000771 - Dosen - TMJ: TMJ-Sistem Embedded-TMJ 3C-2026/2027-Ganjil",
        "Rahmatia Ayu Widyaningrum - 520000000000000696 - Dosen - TMD: TMD-Bahasa Indonesia-TMD 3A-2026/2027-Ganjil; TMD-Bahasa Indonesia-TMD 3B-2026/2027-Ganjil; TMD-Bahasa Indonesia-TMD-CCIT 3A-2026/2027-Ganjil",
        "Syamsi Dwi Cahya - 59152016040119890406 - Dosen - TMD: TMD-Dokumentasi Produk-TMD 5A-2026/2027-Ganjil; TMD-Dokumentasi Produk-TMD 5B-2026/2027-Ganjil",
        "Kusnar Budi Handaka - - Dosen - TI TMD: TI-Pancasila-TI 1B-2026/2027-Ganjil; TI-Pancasila-TI 1C-2026/2027-Ganjil; TI-Pancasila-TI-LZPU 1A-2026/2027-Ganjil; TI-Pancasila-TI-CCIT 1B-2026/2027-Ganjil; TMD-Pancasila-TMD 1B-2026/2027-Ganjil; TMD-Kewarganegaraan-TMD 3C-2026/2027-Ganjil",
        "Ali - - Dosen - TI: TI-Pendidikan Agama-TI 1A-2026/2027-Ganjil; TI-Pendidikan Agama-TI 1C-2026/2027-Ganjil; TI-Pendidikan Agama-TI-CCIT 1B-2026/2027-Ganjil; TI-Pendidikan Agama-TI-LZPU 1A-2026/2027-Ganjil; TI-Pendidikan Agama-TI-MSU 1A-2026/2027-Ganjil",
        "Ismah - - Dosen - TI: TI-Matematika Diskrit-TI 1C-2026/2027-Ganjil; TI-Matematika Diskrit-TI-CCIT 1C-2026/2027-Ganjil; TI-Matematika Diskrit-TI-LZPU 1A-2026/2027-Ganjil",
        "Adi Arman - - Dosen - RKS: RKS-Pendidikan Agama-RKS 1A-2026/2027-Ganjil; RKS-Pendidikan Agama-RKS 1B-2026/2027-Ganjil",
        "Dicky Kurniawan - - Dosen - TMJ: TMJ-Sistem Embedded-TMJ-CCIT 3A-2026/2027-Ganjil",
        "Hidayat - - Dosen - TI TMD TMJ: TI-Pendidikan Agama-TI 1B-2026/2027-Ganjil; TI-Pendidikan Agama-TI-CCIT 1A-2026/2027-Ganjil; TMD-Pendidikan Agama-TMD 1C-2026/2027-Ganjil; TMD-Pendidikan Agama-TMD-LZPU 1A-2026/2027-Ganjil; TMJ-Pendidikan Agama-TMJ 1C-2026/2027-Ganjil",
        "Ibnu Mulyana - - Dosen - TMD: TMD-Menggambar-TMD 1A-2026/2027-Ganjil; TMD-Menggambar-TMD 1C-2026/2027-Ganjil; TMD-Menggambar-TMD-LZPU 1A-2026/2027-Ganjil",
        "Melisa - - Dosen - TMD TMJ: TMD-Pendidikan Agama-TMD 1A-2026/2027-Ganjil; TMD-Pendidikan Agama-TMD 1B-2026/2027-Ganjil; TMD-Pendidikan Agama-TMD-CCIT 1A-2026/2027-Ganjil; TMJ-Pendidikan Agama-TMJ 1A-2026/2027-Ganjil; TMJ-Pendidikan Agama-TMJ 1B-2026/2027-Ganjil",
        "Nur Fauzi - - Dosen - TMJ: TMJ-Sistem Embedded-TMJ 3A-2026/2027-Ganjil; TMJ-Sistem Embedded-TMJ 3B-2026/2027-Ganjil",
        "Yogi Widiawati - - Dosen - TI: TI-Bahasa Inggris untuk TIK-TI-LZPU 1A-2026/2027-Ganjil; TI-Bahasa Inggris untuk TIK-TI-MSU 1A-2026/2027-Ganjil",
        "Yulianto Hadiprawiro - - Dosen - TMD: TMD-Menggambar-TMD 1B-2026/2027-Ganjil"
    }

    Private Sub EnsureTI3CCoursesAndLecturers(connection As MySqlConnection)
        ' 1. Perbaiki mata kuliah yang tidak sengaja tersimpan sebagai TI 3C akibat form lama tanpa kolom Kelas
        CleanupMisassignedTI3CCourses(connection)

        ' 2. Jika database sudah terisi daftar dosen JTK (>= 30 dosen), jangan menimpa/mengubah nama dosen
        '    maupun mata kuliah yang sudah dirapikan atau ditambah manual oleh admin.
        Dim existingDosenCount As Integer = 0
        Using cntCmd As New MySqlCommand("SELECT COUNT(*) FROM dosen", connection)
            existingDosenCount = Convert.ToInt32(cntCmd.ExecuteScalar())
        End Using

        If existingDosenCount >= 30 Then
            Return
        End If

        ' 3. Normalisasi data dummy lama hanya untuk database awal (< 30 dosen)
        Try
            Using cmd As New MySqlCommand(
                "UPDATE dosen SET nama = 'Asep Taufik Muharram' WHERE LOWER(TRIM(nama)) IN ('asep taufik, m.kom.', 'asep taufik')",
                connection)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New MySqlCommand(
                "UPDATE dosen SET nama = 'Risna Sari' WHERE LOWER(TRIM(nama)) = 'risna sari, m.kom.'",
                connection)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New MySqlCommand("UPDATE dosen SET nama = TRIM(nama)", connection)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New MySqlCommand(
                "UPDATE mata_kuliah SET nama = TRIM(SUBSTRING_INDEX(nama, ' - ', -1)), prodi = 'TI' WHERE nama LIKE 'TIK3__ - %'",
                connection)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New MySqlCommand(
                "UPDATE mata_kuliah SET nama = TRIM(nama), kelas = TRIM(kelas) WHERE kelas IS NOT NULL",
                connection)
                cmd.ExecuteNonQuery()
            End Using
        Catch
        End Try

        Try
            Dim legacyDosen As String() = {"Bagus Wijaya, M.Kom.", "Bagus Wijaya", "Dr. Hendra Pratama, M.T.", "Hendra Pratama"}
            For Each dNama In legacyDosen
                Using cmd As New MySqlCommand("UPDATE users SET dosen_id = NULL WHERE dosen_id IN (SELECT id FROM dosen WHERE nama = @n)", connection)
                    cmd.Parameters.AddWithValue("@n", dNama)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New MySqlCommand(
                    "DELETE j FROM edom_jawaban j JOIN edom_pengisian p ON p.id = j.pengisian_id " &
                    "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id JOIN dosen d ON d.id = mk.dosen_id WHERE d.nama = @n", connection)
                    cmd.Parameters.AddWithValue("@n", dNama)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New MySqlCommand(
                    "DELETE p FROM edom_pengisian p JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
                    "JOIN dosen d ON d.id = mk.dosen_id WHERE d.nama = @n", connection)
                    cmd.Parameters.AddWithValue("@n", dNama)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New MySqlCommand("DELETE FROM mata_kuliah WHERE dosen_id IN (SELECT id FROM dosen WHERE nama = @n)", connection)
                    cmd.Parameters.AddWithValue("@n", dNama)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New MySqlCommand("DELETE FROM dosen WHERE nama = @n", connection)
                    cmd.Parameters.AddWithValue("@n", dNama)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            Dim legacyOnlyCourses As String() = {"Workshop Aplikasi Enterprise", "Administrasi Basis Data", "Analisis Sistem"}
            For Each mkNama In legacyOnlyCourses
                Using cmd As New MySqlCommand("DELETE FROM mata_kuliah WHERE nama = @n", connection)
                    cmd.Parameters.AddWithValue("@n", mkNama)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            Using cmd As New MySqlCommand(
                "DELETE FROM mata_kuliah WHERE nama IN ('Pemrograman Berorientasi Objek', 'Rekayasa Perangkat Lunak') AND kelas LIKE 'TI%'",
                connection)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New MySqlCommand(
                "DELETE mk FROM mata_kuliah mk JOIN dosen d ON d.id = mk.dosen_id " &
                "WHERE mk.nama = 'Pemrograman Web Lanjut' AND mk.kelas = 'TI 3A' AND d.nama = 'Asep Taufik Muharram'",
                connection)
                cmd.ExecuteNonQuery()
            End Using
        Catch
        End Try

        DeduplicateDosenDanMataKuliah(connection)

        ' 4. Seed awal 61 dosen & 329 kelas mata kuliah resmi (tanpa membuat akun login baru)
        Dim dosenByName As New Dictionary(Of String, (Id As Integer, Nidn As String))(StringComparer.OrdinalIgnoreCase)
        Dim dosenByNidn As New Dictionary(Of String, (Id As Integer, Nama As String))(StringComparer.OrdinalIgnoreCase)
        Using cmd As New MySqlCommand("SELECT id, nama, COALESCE(nidn, '') AS nidn FROM dosen ORDER BY id ASC", connection)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim dId As Integer = reader.GetInt32("id")
                    Dim dNama As String = reader.GetString("nama").Trim()
                    Dim dNidn As String = reader.GetString("nidn").Trim()
                    If Not dosenByName.ContainsKey(dNama) Then
                        dosenByName(dNama) = (dId, dNidn)
                    End If
                    If dNidn.Length > 0 AndAlso Not dosenByNidn.ContainsKey(dNidn) Then
                        dosenByNidn(dNidn) = (dId, dNama)
                    End If
                End While
            End Using
        End Using

        Dim mkSet As New Dictionary(Of String, (Id As Integer, Prodi As String))(StringComparer.OrdinalIgnoreCase)
        Using cmd As New MySqlCommand("SELECT id, nama, COALESCE(kelas, '') AS kelas, dosen_id, COALESCE(prodi, '') AS prodi FROM mata_kuliah ORDER BY id ASC", connection)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim key As String = $"{reader.GetString("nama").Trim()}|{reader.GetString("kelas").Trim()}|{reader.GetInt32("dosen_id")}"
                    If Not mkSet.ContainsKey(key) Then
                        mkSet(key) = (reader.GetInt32("id"), reader.GetString("prodi").Trim())
                    End If
                End While
            End Using
        End Using

        Using transaction As MySqlTransaction = connection.BeginTransaction()
            Try
                For Each rawLine As String In DataPengampu2026Ganjil
                    Dim colonIdx As Integer = rawLine.IndexOf(":"c)
                    If colonIdx <= 0 Then Continue For

                    Dim head As String = rawLine.Substring(0, colonIdx).Trim()
                    Dim tail As String = rawLine.Substring(colonIdx + 1).Trim()

                    Dim dosenIdx As Integer = head.IndexOf(" - Dosen - ", StringComparison.OrdinalIgnoreCase)
                    If dosenIdx <= 0 Then Continue For

                    Dim nameAndNip As String = head.Substring(0, dosenIdx).Trim()
                    Dim dashIdx As Integer = nameAndNip.IndexOf(" - ", StringComparison.Ordinal)
                    Dim namaDosen As String
                    Dim nipDosen As String = ""

                    If dashIdx > 0 Then
                        namaDosen = nameAndNip.Substring(0, dashIdx).Trim()
                        nipDosen = nameAndNip.Substring(dashIdx + 3).Trim()
                        If nipDosen = "-" Then nipDosen = ""
                    ElseIf nameAndNip.EndsWith(" -", StringComparison.Ordinal) Then
                        namaDosen = nameAndNip.Substring(0, nameAndNip.Length - 2).Trim()
                    Else
                        namaDosen = nameAndNip.TrimEnd("-"c, " "c)
                    End If

                    Dim dosenEntry As (Id As Integer, Nidn As String) = Nothing
                    Dim nidnOwner As (Id As Integer, Nama As String) = Nothing
                    Dim dosenId As Integer

                    If dosenByName.TryGetValue(namaDosen, dosenEntry) Then
                        dosenId = dosenEntry.Id
                        If Not String.IsNullOrEmpty(nipDosen) AndAlso
                           Not String.Equals(dosenEntry.Nidn, nipDosen, StringComparison.Ordinal) AndAlso
                           Not dosenByNidn.ContainsKey(nipDosen) Then
                            Using updCmd As New MySqlCommand("UPDATE dosen SET nidn = @nidn WHERE id = @id", connection, transaction)
                                updCmd.Parameters.AddWithValue("@nidn", nipDosen)
                                updCmd.Parameters.AddWithValue("@id", dosenId)
                                updCmd.ExecuteNonQuery()
                            End Using
                            dosenByName(namaDosen) = (dosenId, nipDosen)
                            dosenByNidn(nipDosen) = (dosenId, namaDosen)
                        End If
                    ElseIf nipDosen.Length > 0 AndAlso dosenByNidn.TryGetValue(nipDosen, nidnOwner) Then
                        dosenId = nidnOwner.Id
                    Else
                        Using insCmd As New MySqlCommand("INSERT INTO dosen (nidn, nama) VALUES (@nidn, @nama)", connection, transaction)
                            insCmd.Parameters.AddWithValue("@nidn", NullIfEmpty(nipDosen))
                            insCmd.Parameters.AddWithValue("@nama", namaDosen)
                            insCmd.ExecuteNonQuery()
                            dosenId = Convert.ToInt32(insCmd.LastInsertedId)
                        End Using
                        dosenByName(namaDosen) = (dosenId, nipDosen)
                        If nipDosen.Length > 0 Then
                            dosenByNidn(nipDosen) = (dosenId, namaDosen)
                        End If
                    End If

                    Const suffix As String = "-2026/2027-Ganjil"
                    For Each rawItem As String In tail.Split(";"c)
                        Dim itemStr As String = rawItem.Trim()
                        If String.IsNullOrEmpty(itemStr) Then Continue For

                        If itemStr.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) Then
                            itemStr = itemStr.Substring(0, itemStr.Length - suffix.Length)
                        End If

                        Dim firstDash As Integer = itemStr.IndexOf("-"c)
                        If firstDash <= 0 Then Continue For

                        Dim prodi As String = itemStr.Substring(0, firstDash).Trim()
                        Dim rest As String = itemStr.Substring(firstDash + 1)
                        Dim kelasMarker As Integer = rest.LastIndexOf("-" & prodi, StringComparison.Ordinal)
                        If kelasMarker <= 0 Then Continue For

                        Dim namaMatkul As String = rest.Substring(0, kelasMarker).Trim()
                        Dim namaKelas As String = rest.Substring(kelasMarker + 1).Trim()
                        Dim mkKey As String = $"{namaMatkul}|{namaKelas}|{dosenId}"

                        Dim mkExisting As (Id As Integer, Prodi As String) = Nothing
                        If mkSet.TryGetValue(mkKey, mkExisting) Then
                            If Not String.Equals(mkExisting.Prodi, prodi, StringComparison.OrdinalIgnoreCase) Then
                                Using updMk As New MySqlCommand("UPDATE mata_kuliah SET prodi = @prodi WHERE id = @id", connection, transaction)
                                    updMk.Parameters.AddWithValue("@prodi", prodi)
                                    updMk.Parameters.AddWithValue("@id", mkExisting.Id)
                                    updMk.ExecuteNonQuery()
                                End Using
                                mkSet(mkKey) = (mkExisting.Id, prodi)
                            End If
                        Else
                            Using insMk As New MySqlCommand(
                                "INSERT INTO mata_kuliah (nama, prodi, kelas, ruang, dosen_id) VALUES (@nama, @prodi, @kelas, NULL, @dosen)",
                                connection, transaction)
                                insMk.Parameters.AddWithValue("@nama", namaMatkul)
                                insMk.Parameters.AddWithValue("@prodi", prodi)
                                insMk.Parameters.AddWithValue("@kelas", namaKelas)
                                insMk.Parameters.AddWithValue("@dosen", dosenId)
                                insMk.ExecuteNonQuery()
                                mkSet(mkKey) = (Convert.ToInt32(insMk.LastInsertedId), prodi)
                            End Using
                        End If
                    Next
                Next

                transaction.Commit()
            Catch
                transaction.Rollback()
                Throw
            End Try
        End Using

        DeduplicateDosenDanMataKuliah(connection)
    End Sub

    Private Sub CleanupMisassignedTI3CCourses(connection As MySqlConnection)
        Try
            ' Jika sebelumnya admin mengisi kode kelas di kotak Ruang saat form lama belum memiliki input Kelas,
            ' pindahkan nilai tersebut ke kolom kelas yang sebenarnya.
            Using cmd As New MySqlCommand(
                "UPDATE mata_kuliah " &
                "SET kelas = TRIM(ruang), ruang = NULL " &
                "WHERE LOWER(TRIM(COALESCE(kelas, ''))) = 'ti 3c' " &
                "  AND (TRIM(COALESCE(ruang, '')) LIKE 'TI %' " &
                "    OR TRIM(COALESCE(ruang, '')) LIKE 'TI-%' " &
                "    OR TRIM(COALESCE(ruang, '')) LIKE 'TMD%' " &
                "    OR TRIM(COALESCE(ruang, '')) LIKE 'TMJ%' " &
                "    OR TRIM(COALESCE(ruang, '')) LIKE 'RKS%')", connection)
                cmd.ExecuteNonQuery()
            End Using

            ' Matematika Diskrit adalah mata kuliah semester 1 (bukan TI 3C).
            ' Jika Matematika Diskrit tidak sengaja tersimpan sebagai kelas TI 3C (mis. Ismah - Matematika Diskrit),
            ' pindahkan ke TI 1C atau hapus baris duplikatnya bila dosen tersebut sudah punya kelas TI 1C.
            Dim strayMatdis As New List(Of (Id As Integer, DosenId As Integer))
            Using cmd As New MySqlCommand(
                "SELECT id, dosen_id FROM mata_kuliah " &
                "WHERE LOWER(TRIM(nama)) = 'matematika diskrit' AND LOWER(TRIM(COALESCE(kelas, ''))) = 'ti 3c'",
                connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        strayMatdis.Add((reader.GetInt32("id"), reader.GetInt32("dosen_id")))
                    End While
                End Using
            End Using

            For Each stray In strayMatdis
                Dim otherCount As Integer = 0
                Using chk As New MySqlCommand(
                    "SELECT COUNT(*) FROM mata_kuliah " &
                    "WHERE dosen_id = @dosenId AND LOWER(TRIM(nama)) = 'matematika diskrit' AND id <> @id",
                    connection)
                    chk.Parameters.AddWithValue("@dosenId", stray.DosenId)
                    chk.Parameters.AddWithValue("@id", stray.Id)
                    otherCount = Convert.ToInt32(chk.ExecuteScalar())
                End Using

                If otherCount > 0 Then
                    Using delJ As New MySqlCommand(
                        "DELETE j FROM edom_jawaban j JOIN edom_pengisian p ON p.id = j.pengisian_id WHERE p.mata_kuliah_id = @id",
                        connection)
                        delJ.Parameters.AddWithValue("@id", stray.Id)
                        delJ.ExecuteNonQuery()
                    End Using
                    Using delP As New MySqlCommand("DELETE FROM edom_pengisian WHERE mata_kuliah_id = @id", connection)
                        delP.Parameters.AddWithValue("@id", stray.Id)
                        delP.ExecuteNonQuery()
                    End Using
                    Using delMk As New MySqlCommand("DELETE FROM mata_kuliah WHERE id = @id", connection)
                        delMk.Parameters.AddWithValue("@id", stray.Id)
                        delMk.ExecuteNonQuery()
                    End Using
                Else
                    Using updMk As New MySqlCommand(
                        "UPDATE mata_kuliah SET kelas = 'TI 1C', prodi = 'TI' WHERE id = @id",
                        connection)
                        updMk.Parameters.AddWithValue("@id", stray.Id)
                        updMk.ExecuteNonQuery()
                    End Using
                End If
            Next
        Catch
        End Try
    End Sub

    Private Sub DeduplicateDosenDanMataKuliah(connection As MySqlConnection)
        ' A. Satukan baris dosen yang memiliki nama sama (case-insensitive)
        Dim semuaDosen As New List(Of (Id As Integer, Nama As String, Nidn As String))
        Using cmd As New MySqlCommand("SELECT id, TRIM(nama) AS nama, COALESCE(TRIM(nidn), '') AS nidn FROM dosen ORDER BY id ASC", connection)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    semuaDosen.Add((reader.GetInt32("id"), reader.GetString("nama"), reader.GetString("nidn")))
                End While
            End Using
        End Using

        For Each grp In semuaDosen.GroupBy(Function(d) d.Nama.ToLowerInvariant())
            If grp.Count() <= 1 Then Continue For
            ' Jika ada lebih dari satu NIP berbeda yang terisi pada nama sama, biarkan terpisah sebagai dosen berbeda.
            If grp.Select(Function(d) d.Nidn).Where(Function(n) n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1 Then
                Continue For
            End If

            Dim keep = grp.OrderByDescending(Function(d) If(d.Nidn.Length > 0, 1, 0)).ThenBy(Function(d) d.Id).First()
            Dim bestNidn As String = grp.Select(Function(d) d.Nidn).FirstOrDefault(Function(n) Not String.IsNullOrEmpty(n))

            For Each dup In grp
                If dup.Id = keep.Id Then Continue For

                Using cmd As New MySqlCommand("UPDATE users SET dosen_id = @keepId WHERE dosen_id = @dupId", connection)
                    cmd.Parameters.AddWithValue("@keepId", keep.Id)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New MySqlCommand("UPDATE mata_kuliah SET dosen_id = @keepId WHERE dosen_id = @dupId", connection)
                    cmd.Parameters.AddWithValue("@keepId", keep.Id)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New MySqlCommand("DELETE FROM dosen WHERE id = @dupId", connection)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            If Not String.IsNullOrEmpty(bestNidn) AndAlso Not String.Equals(keep.Nidn, bestNidn, StringComparison.Ordinal) Then
                Try
                    Using cmd As New MySqlCommand("UPDATE dosen SET nidn = @nidn WHERE id = @id", connection)
                        cmd.Parameters.AddWithValue("@nidn", bestNidn)
                        cmd.Parameters.AddWithValue("@id", keep.Id)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                End Try
            End If
        Next

        ' B. Satukan baris mata_kuliah yang ganda untuk kombinasi (nama, kelas, dosen_id) yang sama
        Dim semuaMk As New List(Of (Id As Integer, Nama As String, Kelas As String, DosenId As Integer, JmlPengisian As Integer))
        Const mkListQuery As String =
            "SELECT mk.id, TRIM(mk.nama) AS nama, COALESCE(TRIM(mk.kelas), '') AS kelas, mk.dosen_id, " &
            "(SELECT COUNT(*) FROM edom_pengisian p WHERE p.mata_kuliah_id = mk.id) AS jml " &
            "FROM mata_kuliah mk ORDER BY mk.id ASC"

        Using cmd As New MySqlCommand(mkListQuery, connection)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    semuaMk.Add((
                        reader.GetInt32("id"),
                        reader.GetString("nama"),
                        reader.GetString("kelas"),
                        reader.GetInt32("dosen_id"),
                        Convert.ToInt32(reader("jml"))
                    ))
                End While
            End Using
        End Using

        For Each grp In semuaMk.GroupBy(Function(m) $"{m.Nama.ToLowerInvariant()}|{m.Kelas.ToLowerInvariant()}|{m.DosenId}")
            If grp.Count() <= 1 Then Continue For

            Dim keep = grp.OrderByDescending(Function(m) m.JmlPengisian).ThenBy(Function(m) m.Id).First()

            For Each dup In grp
                If dup.Id = keep.Id Then Continue For

                Using cmd As New MySqlCommand(
                    "UPDATE edom_pengisian p_dup " &
                    "LEFT JOIN edom_pengisian p_keep ON p_keep.mata_kuliah_id = @keepId AND p_keep.username = p_dup.username " &
                    "SET p_dup.mata_kuliah_id = @keepId " &
                    "WHERE p_dup.mata_kuliah_id = @dupId AND p_keep.id IS NULL", connection)
                    cmd.Parameters.AddWithValue("@keepId", keep.Id)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New MySqlCommand(
                    "DELETE j FROM edom_jawaban j JOIN edom_pengisian p ON p.id = j.pengisian_id WHERE p.mata_kuliah_id = @dupId",
                    connection)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New MySqlCommand("DELETE FROM edom_pengisian WHERE mata_kuliah_id = @dupId", connection)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New MySqlCommand("DELETE FROM mata_kuliah WHERE id = @dupId", connection)
                    cmd.Parameters.AddWithValue("@dupId", dup.Id)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        Next
    End Sub

    ' Preset jawaban per butir (skala 1-5) untuk 4 data contoh EDOM agar skor di edom_pengisian,
    ' Rincian Nilai per Butir, dan form Lihat/Ubah Evaluasi selalu 100% sinkron.
    Private Function GetSampleJawabanPreset(username As String, mataKuliahNama As String) As Dictionary(Of String, Integer())
        Dim key As String = $"{If(username, "").Trim()}|{If(mataKuliahNama, "").Trim().ToLowerInvariant()}"
        Select Case key
            Case "2507411026|pemrograman web lanjut"
                Return New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase) From {
                    {KompetensiPedagogik, New Integer() {5, 5, 5, 5, 5, 4, 5, 4, 5}},
                    {KompetensiProfesional, New Integer() {5, 5, 5, 5, 5, 4, 5, 5}},
                    {KompetensiKepribadian, New Integer() {5, 5, 5, 5, 5, 5}},
                    {KompetensiSosial, New Integer() {5, 5, 4, 5}}
                }
            Case "2507411027|pemrograman web lanjut"
                Return New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase) From {
                    {KompetensiPedagogik, New Integer() {5, 4, 5, 5, 4, 4, 5, 4, 5}},
                    {KompetensiProfesional, New Integer() {5, 5, 4, 5, 4, 4, 4, 5}},
                    {KompetensiKepribadian, New Integer() {5, 5, 5, 4, 4, 5}},
                    {KompetensiSosial, New Integer() {5, 5, 4, 4}}
                }
            Case "2507411029|pemrograman web lanjut"
                Return New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase) From {
                    {KompetensiPedagogik, New Integer() {5, 5, 4, 5, 5, 4, 4, 5, 4}},
                    {KompetensiProfesional, New Integer() {5, 5, 5, 4, 5, 4, 5, 5}},
                    {KompetensiKepribadian, New Integer() {5, 5, 5, 5, 4, 5}},
                    {KompetensiSosial, New Integer() {4, 5, 4, 5}}
                }
            Case "2507411026|pemrograman basis data"
                Return New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase) From {
                    {KompetensiPedagogik, New Integer() {5, 5, 4, 5, 5, 4, 5, 5, 4}},
                    {KompetensiProfesional, New Integer() {5, 5, 5, 5, 5, 4, 4, 5}},
                    {KompetensiKepribadian, New Integer() {5, 5, 4, 5, 4, 5}},
                    {KompetensiSosial, New Integer() {5, 5, 4, 5}}
                }
            Case Else
                Return Nothing
        End Select
    End Function

    Private Function DistribusiNilaiKompetensi(targetSkor As Double, jumlahButir As Integer, offset As Integer) As Integer()
        Dim hasil(jumlahButir - 1) As Integer
        If jumlahButir <= 0 Then Return hasil

        Dim targetClamped As Double = Math.Max(1.0, Math.Min(5.0, If(targetSkor > 0, targetSkor, 4.5)))
        Dim total As Integer = CInt(Math.Round(targetClamped * jumlahButir, MidpointRounding.AwayFromZero))
        total = Math.Max(jumlahButir, Math.Min(jumlahButir * 5, total))

        Dim dasar As Integer = total \ jumlahButir
        Dim sisa As Integer = total Mod jumlahButir

        For i As Integer = 0 To jumlahButir - 1
            hasil(i) = dasar
        Next
        For k As Integer = 0 To sisa - 1
            Dim idx As Integer = (k + Math.Abs(offset)) Mod jumlahButir
            hasil(idx) += 1
        Next

        Return hasil
    End Function

    Private Sub EnsureSampleEdomFeedback(connection As MySqlConnection)
        Dim count As Integer
        Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM edom_pengisian", connection)
            count = Convert.ToInt32(checkCmd.ExecuteScalar())
        End Using

        If count = 0 Then
            Dim mkIdWeb As Integer = 0
            Using cmd As New MySqlCommand(
                "SELECT id FROM mata_kuliah WHERE nama = 'Pemrograman Web Lanjut' AND kelas = 'TI 3C' ORDER BY id ASC LIMIT 1",
                connection)
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso res IsNot DBNull.Value Then mkIdWeb = Convert.ToInt32(res)
            End Using

            If mkIdWeb > 0 Then
                Using insertCmd As New MySqlCommand(
                    "INSERT INTO edom_pengisian (username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada) " &
                    "VALUES " &
                    "('2507411026', @id, 4.78, 4.88, 5.00, 4.75, 4.85, 'Penyampaian materi sangat interaktif dan mudah dipahami. Contoh coding langsung relevan dengan industri.', NOW() - INTERVAL 3 DAY), " &
                    "('2507411027', @id, 4.56, 4.50, 4.67, 4.50, 4.56, 'Dosen sangat ramah dan sabar membimbing saat mahasiswa mengalami error saat praktikum.', NOW() - INTERVAL 2 DAY), " &
                    "('2507411029', @id, 4.56, 4.75, 4.83, 4.50, 4.67, 'Modul dan slide presentasi lengkap, penjelasan tugas terstruktur dengan baik.', NOW() - INTERVAL 1 DAY)",
                    connection)
                    insertCmd.Parameters.AddWithValue("@id", mkIdWeb)
                    insertCmd.ExecuteNonQuery()
                End Using
            End If

            Dim mkIdDb As Integer = 0
            Using cmd As New MySqlCommand(
                "SELECT id FROM mata_kuliah WHERE nama = 'Pemrograman Basis Data' AND kelas = 'TI 3C' ORDER BY id ASC LIMIT 1",
                connection)
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso res IsNot DBNull.Value Then mkIdDb = Convert.ToInt32(res)
            End Using

            If mkIdDb > 0 Then
                Using insertCmd As New MySqlCommand(
                    "INSERT INTO edom_pengisian (username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada) " &
                    "VALUES " &
                    "('2507411026', @id, 4.67, 4.75, 4.67, 4.75, 4.70, 'Latihan query SQL dan normalisasi dijelaskan tahap demi tahap.', NOW() - INTERVAL 2 DAY)",
                    connection)
                    insertCmd.Parameters.AddWithValue("@id", mkIdDb)
                    insertCmd.ExecuteNonQuery()
                End Using
            End If
        End If

        ' Lengkapi jawaban per butir (edom_jawaban) untuk pengisian sample/lama yang belum memilikinya,
        ' lalu samakan rata-rata di edom_pengisian agar Dashboard Dosen, Rincian Butir, dan form Mahasiswa sinkron.
        BackfillJawabanPengisianLama(connection)
    End Sub

    Private Sub BackfillJawabanPengisianLama(connection As MySqlConnection)
        Dim pengisianTanpaJawaban As New List(Of (
            Id As Long,
            Username As String,
            MataKuliahNama As String,
            Ped As Double,
            Prof As Double,
            Kep As Double,
            Sos As Double
        ))

        Const cariQuery As String =
            "SELECT p.id, p.username, mk.nama AS mk_nama, " &
            "  COALESCE(p.skor_pedagogik, 4.50) AS skor_pedagogik, " &
            "  COALESCE(p.skor_profesional, 4.50) AS skor_profesional, " &
            "  COALESCE(p.skor_kepribadian, 4.50) AS skor_kepribadian, " &
            "  COALESCE(p.skor_sosial, 4.50) AS skor_sosial " &
            "FROM edom_pengisian p " &
            "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
            "WHERE NOT EXISTS (SELECT 1 FROM edom_jawaban j WHERE j.pengisian_id = p.id)"

        Using cmd As New MySqlCommand(cariQuery, connection)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    pengisianTanpaJawaban.Add((
                        Convert.ToInt64(reader("id")),
                        reader.GetString("username"),
                        reader.GetString("mk_nama"),
                        Convert.ToDouble(reader("skor_pedagogik")),
                        Convert.ToDouble(reader("skor_profesional")),
                        Convert.ToDouble(reader("skor_kepribadian")),
                        Convert.ToDouble(reader("skor_sosial"))
                    ))
                End While
            End Using
        End Using

        If pengisianTanpaJawaban.Count = 0 Then Return

        Dim pertanyaanAktif As New List(Of (Id As Integer, Nomor As Integer, Kompetensi As String))
        Using cmd As New MySqlCommand(
            "SELECT id, nomor, LOWER(TRIM(kompetensi)) AS kompetensi FROM edom_pertanyaan WHERE aktif = 1 ORDER BY nomor",
            connection)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    pertanyaanAktif.Add((
                        Convert.ToInt32(reader("id")),
                        Convert.ToInt32(reader("nomor")),
                        reader.GetString("kompetensi")
                    ))
                End While
            End Using
        End Using

        If pertanyaanAktif.Count = 0 Then Return

        Dim pertanyaanPerKompetensi = pertanyaanAktif _
            .GroupBy(Function(q) q.Kompetensi, StringComparer.OrdinalIgnoreCase) _
            .ToDictionary(Function(g) g.Key, Function(g) g.ToList(), StringComparer.OrdinalIgnoreCase)

        For Each row In pengisianTanpaJawaban
            Dim preset = GetSampleJawabanPreset(row.Username, row.MataKuliahNama)
            Dim targetPerKompetensi As New Dictionary(Of String, Double)(StringComparer.OrdinalIgnoreCase) From {
                {KompetensiPedagogik, row.Ped},
                {KompetensiProfesional, row.Prof},
                {KompetensiKepribadian, row.Kep},
                {KompetensiSosial, row.Sos}
            }

            Dim jawabanPerPertanyaan As New List(Of (PertanyaanId As Integer, Nilai As Integer))
            Dim nilaiPerKompetensi As New Dictionary(Of String, List(Of Integer))(StringComparer.OrdinalIgnoreCase)

            For Each kompetensi As String In DaftarKompetensi
                Dim daftarSoal As List(Of (Id As Integer, Nomor As Integer, Kompetensi As String)) = Nothing
                If Not pertanyaanPerKompetensi.TryGetValue(kompetensi, daftarSoal) OrElse daftarSoal.Count = 0 Then
                    Continue For
                End If

                Dim skorButir As Integer() = Nothing
                If preset IsNot Nothing AndAlso preset.TryGetValue(kompetensi, skorButir) AndAlso skorButir.Length > 0 Then
                    Dim mapped(daftarSoal.Count - 1) As Integer
                    For i As Integer = 0 To daftarSoal.Count - 1
                        mapped(i) = skorButir(i Mod skorButir.Length)
                    Next
                    skorButir = mapped
                Else
                    skorButir = DistribusiNilaiKompetensi(targetPerKompetensi(kompetensi), daftarSoal.Count, CInt(row.Id Mod Integer.MaxValue))
                End If

                Dim listNilai As New List(Of Integer)
                For i As Integer = 0 To daftarSoal.Count - 1
                    Dim n As Integer = Math.Max(1, Math.Min(5, skorButir(i)))
                    jawabanPerPertanyaan.Add((daftarSoal(i).Id, n))
                    listNilai.Add(n)
                Next
                nilaiPerKompetensi(kompetensi) = listNilai
            Next

            If jawabanPerPertanyaan.Count = 0 Then Continue For

            Dim rataTotal As Double = Math.Round(jawabanPerPertanyaan.Average(Function(x) x.Nilai), 4)

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    Using insCmd As New MySqlCommand(
                        "INSERT IGNORE INTO edom_jawaban (pengisian_id, pertanyaan_id, nilai) VALUES (@pid, @qid, @val)",
                        connection, tx)
                        insCmd.Parameters.AddWithValue("@pid", row.Id)
                        insCmd.Parameters.Add("@qid", MySqlDbType.Int32)
                        insCmd.Parameters.Add("@val", MySqlDbType.Int32)

                        For Each item In jawabanPerPertanyaan
                            insCmd.Parameters("@qid").Value = item.PertanyaanId
                            insCmd.Parameters("@val").Value = item.Nilai
                            insCmd.ExecuteNonQuery()
                        Next
                    End Using

                    Using updCmd As New MySqlCommand(
                        "UPDATE edom_pengisian SET " &
                        "  skor_pedagogik = @ped, " &
                        "  skor_profesional = @pro, " &
                        "  skor_kepribadian = @kep, " &
                        "  skor_sosial = @sos, " &
                        "  nilai_rata_rata = @avg " &
                        "WHERE id = @id", connection, tx)
                        updCmd.Parameters.AddWithValue("@ped", RataRataKompetensi(nilaiPerKompetensi, KompetensiPedagogik))
                        updCmd.Parameters.AddWithValue("@pro", RataRataKompetensi(nilaiPerKompetensi, KompetensiProfesional))
                        updCmd.Parameters.AddWithValue("@kep", RataRataKompetensi(nilaiPerKompetensi, KompetensiKepribadian))
                        updCmd.Parameters.AddWithValue("@sos", RataRataKompetensi(nilaiPerKompetensi, KompetensiSosial))
                        updCmd.Parameters.AddWithValue("@avg", rataTotal)
                        updCmd.Parameters.AddWithValue("@id", row.Id)
                        updCmd.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        Next
    End Sub

    ' Returns the account's role, or Nothing when the credentials don't match.
    Public Function Login(username As String, password As String) As String
        ' Login selalu menjadi akses database pertama, jadi database dipastikan ada di sini.
        ' Kegagalan di sini (MySQL mati, tidak punya hak CREATE DATABASE) diabaikan; koneksi
        ' di bawah akan memunculkan error yang sama dan diterjemahkan oleh DescribeError.
        Try
            EnsureDatabaseExists()
        Catch ex As MySqlException
        End Try

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Try
                Const queryWithRole As String =
                    "SELECT role " &
                    "FROM users " &
                    "WHERE username = @username AND password = @password " &
                    "LIMIT 1"

                Using command As New MySqlCommand(queryWithRole, connection)
                    command.Parameters.AddWithValue("@username", username)
                    command.Parameters.AddWithValue("@password", password)

                    Dim result As Object = command.ExecuteScalar()
                    If result Is Nothing OrElse result Is DBNull.Value Then
                        Return Nothing
                    End If

                    Dim roleValue As String = result.ToString().Trim().ToLowerInvariant()
                    If String.IsNullOrEmpty(roleValue) Then
                        Return If(String.Equals(username, "admin", StringComparison.OrdinalIgnoreCase), RoleAdmin, RoleMahasiswa)
                    End If
                    Return roleValue
                End Using
            Catch ex As MySqlException When ex.Number = 1054
                ' Fallback if the users table does not have a role column.
                Const queryLegacy As String =
                    "SELECT COUNT(*) " &
                    "FROM users " &
                    "WHERE username = @username AND password = @password"

                Using command As New MySqlCommand(queryLegacy, connection)
                    command.Parameters.AddWithValue("@username", username)
                    command.Parameters.AddWithValue("@password", password)

                    Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())
                    If count <= 0 Then Return Nothing

                    Return If(String.Equals(username, "admin", StringComparison.OrdinalIgnoreCase), RoleAdmin, RoleMahasiswa)
                End Using
            End Try
        End Using
    End Function

    ' Turns a database exception into a message the user can act on.
    Public Function DescribeError(ex As Exception) As String
        Dim sqlEx As MySqlException = TryCast(ex, MySqlException)
        If sqlEx Is Nothing AndAlso ex.InnerException IsNot Nothing Then
            sqlEx = TryCast(ex.InnerException, MySqlException)
        End If

        If sqlEx IsNot Nothing Then
            Select Case sqlEx.Number
                Case 0, 1042, 2002, 2003, 2006, 2013
                    Return "Database tidak bisa dihubungi. Pastikan MySQL di Laragon sudah berjalan, lalu coba lagi."
                Case 1054, 1146
                    Return "Struktur database belum diperbarui. Jalankan database\winforms_login.sql, lalu coba lagi."
                Case 1049
                    Return "Database winforms_login belum dibuat di MySQL."
                Case 1045
                    Return "MySQL menolak login. Periksa user dan password di DatabaseHelper.vb."
                Case 1451, 1217
                    Return "Data ini masih memiliki relasi aktif di database dan tidak dapat dihapus."
                Case 1062
                    Return "Data dengan identitas tersebut (NIM/NIP/Username) sudah ada di database (duplikat)."
                Case Else
                    If sqlEx.Message IsNot Nothing AndAlso
                       sqlEx.Message.IndexOf("Unable to connect", StringComparison.OrdinalIgnoreCase) >= 0 Then
                        Return "Database tidak bisa dihubungi. Pastikan MySQL di Laragon sudah berjalan, lalu coba lagi."
                    End If
                    Return $"Kesalahan database (kode {sqlEx.Number}): {sqlEx.Message}"
            End Select
        End If

        Return "Database tidak bisa dihubungi. Pastikan MySQL di Laragon sudah berjalan, lalu coba lagi."
    End Function

    ' ---------- Admin: progres ----------

    Public Function GetRingkasanProgres(Optional periode As String = PeriodeGanjilDefault) As RingkasanProgres
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())

        Const perProdiMhsQuery As String =
            "SELECT " &
            "  UPPER(SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(u.kelas), ''), 'TI 3C'), ' ', 1), '-', 1)) AS prodi, " &
            "  COUNT(*) AS total_mhs, " &
            "  SUM(CASE WHEN " &
            "      (SELECT COUNT(*) FROM mata_kuliah mk " &
            "       WHERE NULLIF(TRIM(mk.kelas), '') IS NOT NULL " &
            "         AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "         AND LOWER(TRIM(mk.kelas)) = LOWER(COALESCE(NULLIF(TRIM(u.kelas), ''), 'TI 3C'))) > 0 " &
            "      AND (SELECT COUNT(DISTINCT p.mata_kuliah_id) " &
            "           FROM edom_pengisian p " &
            "           JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
            "           WHERE LOWER(TRIM(p.username)) = LOWER(TRIM(u.username)) " &
            "             AND NULLIF(TRIM(mk.kelas), '') IS NOT NULL " &
            "             AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "             AND LOWER(TRIM(mk.kelas)) = LOWER(COALESCE(NULLIF(TRIM(u.kelas), ''), 'TI 3C'))) " &
            "          >= (SELECT COUNT(*) FROM mata_kuliah mk " &
            "              WHERE NULLIF(TRIM(mk.kelas), '') IS NOT NULL " &
            "                AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "                AND LOWER(TRIM(mk.kelas)) = LOWER(COALESCE(NULLIF(TRIM(u.kelas), ''), 'TI 3C'))) " &
            "  THEN 1 ELSE 0 END) AS selesai_mhs " &
            "FROM users u " &
            "WHERE u.role = 'mahasiswa' " &
            "GROUP BY UPPER(SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(u.kelas), ''), 'TI 3C'), ' ', 1), '-', 1))"

        Const mhsPerKelasQuery As String =
            "SELECT COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C') AS kelas, COUNT(*) AS jumlah " &
            "FROM users WHERE role = 'mahasiswa' " &
            "GROUP BY COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C')"

        Const perMataKuliahQuery As String =
            "SELECT mk.id, mk.nama, " &
            "COALESCE(NULLIF(TRIM(mk.prodi), ''), SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(mk.kelas), ''), 'TI'), ' ', 1), '-', 1)) AS prodi, " &
            "COALESCE(NULLIF(TRIM(mk.kelas), ''), '-') AS kelas, " &
            "d.nama AS dosen, " &
            "COUNT(DISTINCT p.username) AS sudah " &
            "FROM mata_kuliah mk " &
            "JOIN dosen d ON d.id = mk.dosen_id " &
            "LEFT JOIN edom_pengisian p ON p.mata_kuliah_id = mk.id " &
            "WHERE COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "GROUP BY mk.id, mk.nama, mk.prodi, mk.kelas, d.nama " &
            "ORDER BY mk.nama, mk.kelas, d.nama"

        Dim ringkasan As New RingkasanProgres

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Try
                Using command As New MySqlCommand(perProdiMhsQuery, connection)
                    command.Parameters.AddWithValue("@periode", cleanPeriode)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            Dim prodiKode As String = If(reader.IsDBNull(reader.GetOrdinal("prodi")), "TI", reader.GetString("prodi").Trim().ToUpperInvariant())
                            Dim totalProdi As Integer = Convert.ToInt32(reader("total_mhs"))
                            Dim selesaiProdi As Integer = If(reader.IsDBNull(reader.GetOrdinal("selesai_mhs")), 0, Convert.ToInt32(reader("selesai_mhs")))

                            ringkasan.PerProdi(prodiKode) = New ProgresProdiSummary With {
                                .TotalMahasiswa = totalProdi,
                                .MahasiswaSelesai = selesaiProdi
                            }
                            ringkasan.TotalMahasiswa += totalProdi
                            ringkasan.MahasiswaSelesai += selesaiProdi
                        End While
                    End Using
                End Using
            Catch
                Try
                    Using command As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username <> 'admin'", connection)
                        ringkasan.TotalMahasiswa = Convert.ToInt32(command.ExecuteScalar())
                    End Using
                Catch
                    ringkasan.TotalMahasiswa = 0
                End Try
                ringkasan.MahasiswaSelesai = 0
            End Try

            Dim mhsPerKelas As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Try
                Using command As New MySqlCommand(mhsPerKelasQuery, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            mhsPerKelas(reader.GetString("kelas")) = Convert.ToInt32(reader("jumlah"))
                        End While
                    End Using
                End Using
            Catch
            End Try

            Using command As New MySqlCommand(perMataKuliahQuery, connection)
                command.Parameters.AddWithValue("@periode", cleanPeriode)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim kls As String = reader.GetString("kelas")
                        Dim totalKelas As Integer = If(mhsPerKelas.ContainsKey(kls), mhsPerKelas(kls), 0)
                        ringkasan.PerMataKuliah.Add(New ProgresMataKuliah With {
                            .Id = reader.GetInt32("id"),
                            .Nama = reader.GetString("nama"),
                            .Prodi = reader.GetString("prodi"),
                            .Kelas = kls,
                            .Dosen = reader.GetString("dosen"),
                            .Sudah = Convert.ToInt32(reader("sudah")),
                            .TotalMahasiswaKelas = totalKelas
                        })
                    End While
                End Using
            End Using
        End Using

        ' Urutkan kelas yang memiliki mahasiswa terdaftar lebih dulu (dari persentase pengisian terendah),
        ' diikuti kelas lainnya berdasarkan nama mata kuliah dan kelas.
        ringkasan.PerMataKuliah = ringkasan.PerMataKuliah _
            .OrderBy(Function(m) If(m.TotalMahasiswaKelas > 0, 0, 1)) _
            .ThenBy(Function(m) If(m.TotalMahasiswaKelas > 0, CDbl(m.Sudah) / m.TotalMahasiswaKelas, 0.0)) _
            .ThenBy(Function(m) m.Nama, StringComparer.OrdinalIgnoreCase) _
            .ThenBy(Function(m) m.Kelas, StringComparer.OrdinalIgnoreCase) _
            .ThenBy(Function(m) m.Dosen, StringComparer.OrdinalIgnoreCase) _
            .ToList()

        Return ringkasan
    End Function

    ' ---------- Admin: rekap skor dosen ----------

    Public Function GetRekapSkorDosen(
        Optional periode As String = PeriodeGanjilDefault,
        Optional prodiFilter As String = Nothing
    ) As List(Of RekapSkorDosenItem)

        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())
        Dim cleanProdi As String = If(prodiFilter, "").Trim()
        If String.Equals(cleanProdi, "Semua Prodi", StringComparison.OrdinalIgnoreCase) Then
            cleanProdi = ""
        End If

        Const mhsPerKelasQuery As String =
            "SELECT COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C') AS kelas, COUNT(*) AS jumlah " &
            "FROM users WHERE role = 'mahasiswa' " &
            "GROUP BY COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C')"

        Const mkPerDosenQuery As String =
            "SELECT " &
            "  d.id AS dosen_id, " &
            "  d.nama AS dosen_nama, " &
            "  COALESCE(d.nidn, '') AS dosen_nidn, " &
            "  COALESCE(NULLIF(TRIM(mk.kelas), ''), '-') AS kelas, " &
            "  COALESCE(NULLIF(TRIM(mk.prodi), ''), SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(mk.kelas), ''), 'TI'), ' ', 1), '-', 1)) AS prodi " &
            "FROM mata_kuliah mk " &
            "JOIN dosen d ON d.id = mk.dosen_id " &
            "WHERE COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "  AND (@prodi = '' OR UPPER(COALESCE(NULLIF(TRIM(mk.prodi), ''), SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(mk.kelas), ''), 'TI'), ' ', 1), '-', 1))) = UPPER(@prodi)) " &
            "ORDER BY d.nama, mk.kelas, mk.nama"

        Const skorPerDosenQuery As String =
            "SELECT " &
            "  mk.dosen_id, " &
            "  COUNT(p.id) AS sudah, " &
            "  COALESCE(AVG(p.nilai_rata_rata), 0) AS avg_total, " &
            "  COALESCE(AVG(p.skor_pedagogik), 0) AS avg_ped, " &
            "  COALESCE(AVG(p.skor_profesional), 0) AS avg_prof, " &
            "  COALESCE(AVG(p.skor_kepribadian), 0) AS avg_kep, " &
            "  COALESCE(AVG(p.skor_sosial), 0) AS avg_sos " &
            "FROM edom_pengisian p " &
            "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
            "WHERE COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "  AND (@prodi = '' OR UPPER(COALESCE(NULLIF(TRIM(mk.prodi), ''), SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(mk.kelas), ''), 'TI'), ' ', 1), '-', 1))) = UPPER(@prodi)) " &
            "GROUP BY mk.dosen_id"

        Dim byDosen As New Dictionary(Of Integer, RekapSkorDosenItem)
        Dim prodiPerDosen As New Dictionary(Of Integer, HashSet(Of String))

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Dim mhsPerKelas As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Try
                Using cmd As New MySqlCommand(mhsPerKelasQuery, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            mhsPerKelas(reader.GetString("kelas")) = Convert.ToInt32(reader("jumlah"))
                        End While
                    End Using
                End Using
            Catch
            End Try

            Using cmd As New MySqlCommand(mkPerDosenQuery, connection)
                cmd.Parameters.AddWithValue("@periode", cleanPeriode)
                cmd.Parameters.AddWithValue("@prodi", cleanProdi)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim dosenId As Integer = reader.GetInt32("dosen_id")
                        Dim kelas As String = reader.GetString("kelas")
                        Dim prodi As String = reader.GetString("prodi").Trim().ToUpperInvariant()

                        Dim item As RekapSkorDosenItem = Nothing
                        If Not byDosen.TryGetValue(dosenId, item) Then
                            item = New RekapSkorDosenItem With {
                                .DosenId = dosenId,
                                .DosenNama = reader.GetString("dosen_nama"),
                                .DosenNidn = reader.GetString("dosen_nidn")
                            }
                            byDosen(dosenId) = item
                            prodiPerDosen(dosenId) = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                        End If

                        item.JumlahKelas += 1
                        If mhsPerKelas.ContainsKey(kelas) Then
                            item.TotalMahasiswa += mhsPerKelas(kelas)
                        End If
                        If Not String.IsNullOrWhiteSpace(prodi) Then
                            prodiPerDosen(dosenId).Add(prodi)
                        End If
                    End While
                End Using
            End Using

            If byDosen.Count > 0 Then
                Using cmd As New MySqlCommand(skorPerDosenQuery, connection)
                    cmd.Parameters.AddWithValue("@periode", cleanPeriode)
                    cmd.Parameters.AddWithValue("@prodi", cleanProdi)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim dosenId As Integer = reader.GetInt32("dosen_id")
                            Dim item As RekapSkorDosenItem = Nothing
                            If Not byDosen.TryGetValue(dosenId, item) Then Continue While

                            item.SudahMengisi = Convert.ToInt32(reader("sudah"))
                            item.RataRataSkor = Math.Round(Convert.ToDouble(reader("avg_total")), 4)
                            item.SkorPedagogik = Math.Round(Convert.ToDouble(reader("avg_ped")), 4)
                            item.SkorProfesional = Math.Round(Convert.ToDouble(reader("avg_prof")), 4)
                            item.SkorKepribadian = Math.Round(Convert.ToDouble(reader("avg_kep")), 4)
                            item.SkorSosial = Math.Round(Convert.ToDouble(reader("avg_sos")), 4)
                        End While
                    End Using
                End Using
            End If
        End Using

        For Each kv In byDosen
            Dim item As RekapSkorDosenItem = kv.Value
            item.ProdiList = String.Join(
                ", ",
                prodiPerDosen(kv.Key).OrderBy(Function(p) p, StringComparer.OrdinalIgnoreCase))

            If item.SudahMengisi > 0 AndAlso item.RataRataSkor > 0 Then
                Dim ped As Double = If(item.SkorPedagogik > 0, item.SkorPedagogik, item.RataRataSkor)
                Dim prof As Double = If(item.SkorProfesional > 0, item.SkorProfesional, item.RataRataSkor)
                Dim kep As Double = If(item.SkorKepribadian > 0, item.SkorKepribadian, item.RataRataSkor)
                Dim sos As Double = If(item.SkorSosial > 0, item.SkorSosial, item.RataRataSkor)
                Dim fuzzy As FuzzyTsukamotoDetail = EvaluasiFuzzyTsukamoto(ped, prof, kep, sos)
                If fuzzy.HasData Then
                    item.NilaiFuzzy = fuzzy.NilaiZ
                    item.PredikatFuzzy = fuzzy.Predikat
                Else
                    item.NilaiFuzzy = 0
                    item.PredikatFuzzy = "Belum Ada Nilai"
                End If
            Else
                item.NilaiFuzzy = 0
                item.PredikatFuzzy = "Belum Ada Nilai"
            End If
        Next

        Return byDosen.Values _
            .OrderBy(Function(r) If(r.SudahMengisi > 0 AndAlso r.NilaiFuzzy > 0, 0, 1)) _
            .ThenByDescending(Function(r) r.NilaiFuzzy) _
            .ThenByDescending(Function(r) r.SudahMengisi) _
            .ThenBy(Function(r) r.DosenNama, StringComparer.OrdinalIgnoreCase) _
            .ToList()
    End Function

    ' ---------- Admin: kelola akun ----------

    Public Function GetSemuaAkun() As List(Of AkunAdminItem)
        Const query As String =
            "SELECT " &
            "  u.id, " &
            "  u.username, " &
            "  COALESCE(NULLIF(TRIM(u.nama), ''), '') AS nama, " &
            "  COALESCE(NULLIF(TRIM(u.role), ''), 'mahasiswa') AS role, " &
            "  COALESCE(NULLIF(TRIM(u.kelas), ''), '') AS kelas, " &
            "  u.dosen_id, " &
            "  COALESCE(d.nama, '') AS dosen_nama " &
            "FROM users u " &
            "LEFT JOIN dosen d ON d.id = u.dosen_id " &
            "ORDER BY " &
            "  CASE LOWER(COALESCE(NULLIF(TRIM(u.role), ''), 'mahasiswa')) " &
            "    WHEN 'admin' THEN 0 " &
            "    WHEN 'dosen' THEN 1 " &
            "    ELSE 2 " &
            "  END, " &
            "  COALESCE(NULLIF(TRIM(u.kelas), ''), ''), " &
            "  u.username"

        Dim items As New List(Of AkunAdminItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim ordDosenId As Integer = reader.GetOrdinal("dosen_id")
                    While reader.Read()
                        Dim dosenIdVal As Integer? = Nothing
                        If Not reader.IsDBNull(ordDosenId) Then
                            dosenIdVal = Convert.ToInt32(reader(ordDosenId))
                        End If

                        items.Add(New AkunAdminItem With {
                            .Id = Convert.ToInt32(reader("id")),
                            .Username = reader.GetString("username").Trim(),
                            .Nama = reader.GetString("nama"),
                            .Role = reader.GetString("role").Trim().ToLowerInvariant(),
                            .Kelas = reader.GetString("kelas"),
                            .DosenId = dosenIdVal,
                            .DosenNama = reader.GetString("dosen_nama")
                        })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    Public Sub AddAkun(
        username As String,
        nama As String,
        password As String,
        role As String,
        kelas As String,
        dosenId As Integer?
    )
        Dim validated = ValidasiAkunInput(username, nama, password, requirePassword:=True, role, kelas, dosenId)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    CekUsernameDuplikat(connection, tx, validated.Username, Nothing)
                    If validated.DosenId.HasValue Then
                        CekDosenAda(connection, tx, validated.DosenId.Value)
                    End If

                    Using cmd As New MySqlCommand(
                        "INSERT INTO users (username, nama, password, role, kelas, dosen_id) " &
                        "VALUES (@u, @nama, @pwd, @role, @kelas, @dosenId)",
                        connection, tx)
                        cmd.Parameters.AddWithValue("@u", validated.Username)
                        cmd.Parameters.AddWithValue("@nama", validated.Nama)
                        cmd.Parameters.AddWithValue("@pwd", validated.Password)
                        cmd.Parameters.AddWithValue("@role", validated.Role)
                        cmd.Parameters.AddWithValue("@kelas", If(validated.Kelas Is Nothing, CObj(DBNull.Value), validated.Kelas))
                        cmd.Parameters.AddWithValue("@dosenId", If(validated.DosenId.HasValue, CObj(validated.DosenId.Value), DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Sub UpdateAkun(
        id As Integer,
        username As String,
        nama As String,
        newPassword As String,
        role As String,
        kelas As String,
        dosenId As Integer?,
        currentAdminUsername As String
    )
        Dim validated = ValidasiAkunInput(username, nama, newPassword, requirePassword:=False, role, kelas, dosenId)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    Dim existing = AmbilAkun(connection, tx, id)
                    CekUsernameDuplikat(connection, tx, validated.Username, id)

                    Dim cleanCurrentAdmin As String = If(currentAdminUsername, "").Trim()
                    Dim isSelf As Boolean = cleanCurrentAdmin.Length > 0 AndAlso
                        String.Equals(existing.Username, cleanCurrentAdmin, StringComparison.OrdinalIgnoreCase)

                    If isSelf AndAlso validated.Role <> RoleAdmin Then
                        Throw New InvalidOperationException(
                            "Role akun admin yang sedang login tidak dapat diubah menjadi role lain.")
                    End If

                    If existing.Role = RoleAdmin AndAlso validated.Role <> RoleAdmin Then
                        CekMasihAdaAdminLain(connection, tx, id)
                    End If

                    If validated.DosenId.HasValue Then
                        CekDosenAda(connection, tx, validated.DosenId.Value)
                    End If

                    Dim updatePassword As Boolean = Not String.IsNullOrEmpty(validated.Password)
                    Dim sql As String =
                        If(updatePassword,
                           "UPDATE users SET username = @u, nama = @nama, password = @pwd, role = @role, kelas = @kelas, dosen_id = @dosenId WHERE id = @id",
                           "UPDATE users SET username = @u, nama = @nama, role = @role, kelas = @kelas, dosen_id = @dosenId WHERE id = @id")

                    Using cmd As New MySqlCommand(sql, connection, tx)
                        cmd.Parameters.AddWithValue("@u", validated.Username)
                        cmd.Parameters.AddWithValue("@nama", validated.Nama)
                        If updatePassword Then
                            cmd.Parameters.AddWithValue("@pwd", validated.Password)
                        End If
                        cmd.Parameters.AddWithValue("@role", validated.Role)
                        cmd.Parameters.AddWithValue("@kelas", If(validated.Kelas Is Nothing, CObj(DBNull.Value), validated.Kelas))
                        cmd.Parameters.AddWithValue("@dosenId", If(validated.DosenId.HasValue, CObj(validated.DosenId.Value), DBNull.Value))
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Jika username mahasiswa diubah, sinkronkan riwayat pengisian EDOM miliknya agar tidak yatim.
                    If existing.Role = RoleMahasiswa AndAlso
                       Not String.Equals(existing.Username, validated.Username, StringComparison.Ordinal) Then
                        Using cmdSync As New MySqlCommand(
                            "UPDATE edom_pengisian SET username = @newU WHERE LOWER(TRIM(username)) = LOWER(@oldU)",
                            connection, tx)
                            cmdSync.Parameters.AddWithValue("@newU", validated.Username)
                            cmdSync.Parameters.AddWithValue("@oldU", existing.Username)
                            cmdSync.ExecuteNonQuery()
                        End Using
                    End If

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Sub DeleteAkun(id As Integer, currentAdminUsername As String)
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    Dim existing = AmbilAkun(connection, tx, id)
                    Dim cleanCurrentAdmin As String = If(currentAdminUsername, "").Trim()

                    If cleanCurrentAdmin.Length > 0 AndAlso
                       String.Equals(existing.Username, cleanCurrentAdmin, StringComparison.OrdinalIgnoreCase) Then
                        Throw New InvalidOperationException(
                            "Akun admin yang sedang login tidak dapat dihapus.")
                    End If

                    If existing.Role = RoleAdmin Then
                        CekMasihAdaAdminLain(connection, tx, id)
                    End If

                    If existing.Role = RoleMahasiswa Then
                        Using cmdDelJ As New MySqlCommand(
                            "DELETE j FROM edom_jawaban j " &
                            "JOIN edom_pengisian p ON p.id = j.pengisian_id " &
                            "WHERE LOWER(TRIM(p.username)) = LOWER(@u)",
                            connection, tx)
                            cmdDelJ.Parameters.AddWithValue("@u", existing.Username)
                            cmdDelJ.ExecuteNonQuery()
                        End Using

                        Using cmdDelP As New MySqlCommand(
                            "DELETE FROM edom_pengisian WHERE LOWER(TRIM(username)) = LOWER(@u)",
                            connection, tx)
                            cmdDelP.Parameters.AddWithValue("@u", existing.Username)
                            cmdDelP.ExecuteNonQuery()
                        End Using
                    End If

                    Using cmdDelUser As New MySqlCommand("DELETE FROM users WHERE id = @id", connection, tx)
                        cmdDelUser.Parameters.AddWithValue("@id", id)
                        cmdDelUser.ExecuteNonQuery()
                    End Using

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Function ValidasiAkunInput(
        username As String,
        nama As String,
        password As String,
        requirePassword As Boolean,
        role As String,
        kelas As String,
        dosenId As Integer?
    ) As (Username As String, Nama As String, Password As String, Role As String, Kelas As String, DosenId As Integer?)

        Dim cleanUsername As String = If(username, "").Trim()
        If cleanUsername.Length = 0 Then
            Throw New ArgumentException("Username (NIM / NIP / ID) belum diisi.")
        End If
        If cleanUsername.Length > 50 Then
            Throw New ArgumentException($"Username maksimal 50 karakter (sekarang {cleanUsername.Length}).")
        End If
        If cleanUsername.Any(Function(c) Char.IsWhiteSpace(c)) Then
            Throw New ArgumentException("Username tidak boleh mengandung spasi.")
        End If

        Dim cleanNama As String = If(nama, "").Trim()
        If cleanNama.Length = 0 Then
            Throw New ArgumentException("Nama lengkap belum diisi.")
        End If
        If cleanNama.Length > 100 Then
            Throw New ArgumentException($"Nama lengkap maksimal 100 karakter (sekarang {cleanNama.Length}).")
        End If

        Dim rawPassword As String = If(password, "")
        If requirePassword AndAlso String.IsNullOrWhiteSpace(rawPassword) Then
            Throw New ArgumentException("Password belum diisi.")
        End If
        If Not requirePassword AndAlso rawPassword.Length > 0 AndAlso String.IsNullOrWhiteSpace(rawPassword) Then
            Throw New ArgumentException("Password baru tidak boleh hanya berisi spasi.")
        End If
        If rawPassword.Length > 255 Then
            Throw New ArgumentException("Password maksimal 255 karakter.")
        End If

        Dim cleanRole As String = If(role, "").Trim().ToLowerInvariant()
        If cleanRole <> RoleAdmin AndAlso cleanRole <> RoleDosen AndAlso cleanRole <> RoleMahasiswa Then
            Throw New ArgumentException("Pilih role akun yang valid (admin, dosen, atau mahasiswa).")
        End If

        Dim finalKelas As String = Nothing
        Dim finalDosenId As Integer? = Nothing

        If cleanRole = RoleMahasiswa Then
            finalKelas = NormalisasiDanValidasiKelas(kelas).Kelas
        ElseIf cleanRole = RoleDosen Then
            If Not dosenId.HasValue OrElse dosenId.Value <= 0 Then
                Throw New ArgumentException("Pilih data dosen yang ditautkan untuk akun dosen ini.")
            End If
            finalDosenId = dosenId.Value
        End If

        Return (cleanUsername, cleanNama, rawPassword, cleanRole, finalKelas, finalDosenId)
    End Function

    Private Function AmbilAkun(connection As MySqlConnection, tx As MySqlTransaction, id As Integer) _
        As (Username As String, Role As String)

        Using cmd As New MySqlCommand(
            "SELECT username, COALESCE(NULLIF(TRIM(role), ''), 'mahasiswa') AS role FROM users WHERE id = @id",
            connection, tx)
            cmd.Parameters.AddWithValue("@id", id)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                If Not reader.Read() Then
                    Throw New InvalidOperationException("Akun ini sudah tidak ada di database. Muat ulang halaman.")
                End If
                Return (reader.GetString("username").Trim(), reader.GetString("role").Trim().ToLowerInvariant())
            End Using
        End Using
    End Function

    Private Sub CekUsernameDuplikat(connection As MySqlConnection, tx As MySqlTransaction, username As String, kecualiId As Integer?)
        Using cmd As New MySqlCommand(
            "SELECT COUNT(*) FROM users WHERE LOWER(TRIM(username)) = LOWER(@u) AND id <> @id",
            connection, tx)
            cmd.Parameters.AddWithValue("@u", username)
            cmd.Parameters.AddWithValue("@id", If(kecualiId, 0))
            If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                Throw New ArgumentException($"Username '{username}' sudah dipakai oleh akun lain.")
            End If
        End Using
    End Sub

    Private Sub CekDosenAda(connection As MySqlConnection, tx As MySqlTransaction, dosenId As Integer)
        Using cmd As New MySqlCommand("SELECT COUNT(*) FROM dosen WHERE id = @id", connection, tx)
            cmd.Parameters.AddWithValue("@id", dosenId)
            If Convert.ToInt32(cmd.ExecuteScalar()) = 0 Then
                Throw New ArgumentException("Data dosen yang dipilih tidak ditemukan di database. Muat ulang halaman.")
            End If
        End Using
    End Sub

    Private Sub CekMasihAdaAdminLain(connection As MySqlConnection, tx As MySqlTransaction, kecualiId As Integer)
        Using cmd As New MySqlCommand(
            "SELECT COUNT(*) FROM users WHERE LOWER(TRIM(role)) = 'admin' AND id <> @id",
            connection, tx)
            cmd.Parameters.AddWithValue("@id", kecualiId)
            If Convert.ToInt32(cmd.ExecuteScalar()) = 0 Then
                Throw New InvalidOperationException("Minimal harus tersisa 1 akun admin di sistem.")
            End If
        End Using
    End Sub

    ' ---------- Admin: dosen ----------

    Public Function GetDosen() As List(Of DosenItem)
        Const query As String = "SELECT id, nidn, nama FROM dosen ORDER BY nama"

        Dim items As New List(Of DosenItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        items.Add(New DosenItem With {
                            .Id = reader.GetInt32("id"),
                            .Nidn = If(reader.IsDBNull(reader.GetOrdinal("nidn")), "", reader.GetString("nidn")),
                            .Nama = reader.GetString("nama")
                        })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    Private Sub CekDosenDuplikat(connection As MySqlConnection, nama As String, nidn As String, kecualiId As Integer?)
        Dim cleanNama As String = If(nama, "").Trim()
        Dim cleanNidn As String = If(nidn, "").Trim()

        If cleanNama.Length = 0 Then
            Throw New ArgumentException("Nama dosen belum diisi.")
        End If

        If cleanNidn.Length > 0 Then
            Using cmd As New MySqlCommand(
                "SELECT COUNT(*) FROM dosen WHERE TRIM(COALESCE(nidn, '')) = @nidn AND id <> @id",
                connection)
                cmd.Parameters.AddWithValue("@nidn", cleanNidn)
                cmd.Parameters.AddWithValue("@id", If(kecualiId, 0))
                If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                    Throw New ArgumentException($"NIP '{cleanNidn}' sudah dipakai dosen lain.")
                End If
            End Using
        Else
            Using cmd As New MySqlCommand(
                "SELECT COUNT(*) FROM dosen WHERE LOWER(TRIM(nama)) = LOWER(@nama) AND id <> @id",
                connection)
                cmd.Parameters.AddWithValue("@nama", cleanNama)
                cmd.Parameters.AddWithValue("@id", If(kecualiId, 0))
                If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                    Throw New ArgumentException(
                        $"Dosen dengan nama '{cleanNama}' sudah ada. Isi NIP yang berbeda jika ini dosen lain.")
                End If
            End Using
        End If
    End Sub

    Public Sub AddDosen(nama As String, nidn As String)
        Dim cleanNama As String = If(nama, "").Trim()
        Dim cleanNidn As String = If(nidn, "").Trim()

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            CekDosenDuplikat(connection, cleanNama, cleanNidn, Nothing)

            Using cmd As New MySqlCommand("INSERT INTO dosen (nama, nidn) VALUES (@nama, @nidn)", connection)
                cmd.Parameters.AddWithValue("@nama", cleanNama)
                cmd.Parameters.AddWithValue("@nidn", NullIfEmpty(cleanNidn))
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub UpdateDosen(id As Integer, nama As String, nidn As String)
        Dim cleanNama As String = If(nama, "").Trim()
        Dim cleanNidn As String = If(nidn, "").Trim()

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            CekDosenDuplikat(connection, cleanNama, cleanNidn, id)

            Using cmd As New MySqlCommand("UPDATE dosen SET nama = @nama, nidn = @nidn WHERE id = @id", connection)
                cmd.Parameters.AddWithValue("@nama", cleanNama)
                cmd.Parameters.AddWithValue("@nidn", NullIfEmpty(cleanNidn))
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub DeleteDosen(id As Integer)
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Dim nidn As String = Nothing
            Using getCmd As New MySqlCommand("SELECT nidn FROM dosen WHERE id = @id", connection)
                getCmd.Parameters.AddWithValue("@id", id)
                Dim res As Object = getCmd.ExecuteScalar()
                If res IsNot Nothing AndAlso res IsNot DBNull.Value Then
                    nidn = res.ToString().Trim()
                End If
            End Using

            Using transaction As MySqlTransaction = connection.BeginTransaction()
                Try
                    ' 1. Unlink dosen_id pada tabel users agar tidak melanggar foreign key
                    Using cmd As New MySqlCommand("UPDATE users SET dosen_id = NULL WHERE dosen_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Jika ada akun user khusus untuk dosen ini, hapus juga akunnya
                    If Not String.IsNullOrWhiteSpace(nidn) Then
                        Using cmd As New MySqlCommand("DELETE FROM users WHERE username = @nidn AND role = 'dosen'", connection, transaction)
                            cmd.Parameters.AddWithValue("@nidn", nidn)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If

                    ' 2. Hapus jawaban per butir lalu data evaluasi edom_pengisian untuk seluruh mata kuliah yang diampu dosen ini
                    Using cmd As New MySqlCommand(
                        "DELETE j FROM edom_jawaban j " &
                        "JOIN edom_pengisian p ON p.id = j.pengisian_id " &
                        "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
                        "WHERE mk.dosen_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New MySqlCommand(
                        "DELETE p FROM edom_pengisian p " &
                        "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
                        "WHERE mk.dosen_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 3. Hapus seluruh mata kuliah yang diampu dosen ini
                    Using cmd As New MySqlCommand("DELETE FROM mata_kuliah WHERE dosen_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 4. Hapus dosen dari tabel dosen
                    Using cmd As New MySqlCommand("DELETE FROM dosen WHERE id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    transaction.Commit()
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ' ---------- Admin: mata kuliah ----------

    Public Function GetUserProfil(username As String) As UserProfilItem
        Dim item As New UserProfilItem With {
            .Username = If(username, "").Trim(),
            .Nama = If(username, "").Trim(),
            .Kelas = "TI 3C",
            .Role = RoleMahasiswa
        }

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Const query As String =
                "SELECT username, COALESCE(NULLIF(TRIM(nama), ''), username) AS nama, " &
                "COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C') AS kelas, role " &
                "FROM users WHERE username = @u LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@u", item.Username)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        item.Username = reader.GetString("username")
                        item.Nama = reader.GetString("nama")
                        item.Kelas = reader.GetString("kelas")
                        item.Role = reader.GetString("role")
                    End If
                End Using
            End Using
        End Using

        Return item
    End Function

    Public Function GetDaftarKelas() As List(Of String)
        Dim hasil As New List(Of String)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Const query As String =
                "SELECT DISTINCT kelas FROM (" &
                "  SELECT TRIM(kelas) AS kelas FROM mata_kuliah WHERE NULLIF(TRIM(kelas), '') IS NOT NULL " &
                "  UNION " &
                "  SELECT TRIM(kelas) AS kelas FROM users WHERE role = 'mahasiswa' AND NULLIF(TRIM(kelas), '') IS NOT NULL" &
                ") k ORDER BY kelas"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        hasil.Add(reader.GetString("kelas"))
                    End While
                End Using
            End Using
        End Using

        Return hasil
    End Function

    Private ReadOnly KelasPattern As New Regex(
        "^\s*(TMD|TMJ|RKS|TI)(?:\s*-\s*([A-Z]{2,12}))?(?:[\s-]+|(?=\d))([1-9]|1[0-4])\s*([A-Z]{1,2})\s*$",
        RegexOptions.IgnoreCase Or RegexOptions.Compiled)

    Private ReadOnly ProdiPrefixPattern As New Regex(
        "^\s*(TMD|TMJ|RKS|TI)(?:\s|$|-|\d)",
        RegexOptions.IgnoreCase Or RegexOptions.Compiled)

    ' Memvalidasi awalan prodi resmi (TI/TMD/TMJ/RKS) dan menormalisasi spasi/kapitalisasi kelas,
    ' mis. "ti3c" / "TI  3C" / "TI-3C" -> ("TI 3C", "TI"), "ti-ccit1a" -> ("TI-CCIT 1A", "TI").
    Public Function NormalisasiDanValidasiKelas(kelas As String) As (Kelas As String, Prodi As String)
        Dim raw As String = If(kelas, "").Trim()
        If raw.Length = 0 Then
            Throw New ArgumentException(
                "Kelas belum diisi. Contoh format: TI 3C, TMD 1A, atau TI-CCIT 1A.")
        End If

        Dim m As Match = KelasPattern.Match(raw)
        If Not m.Success Then
            If Not ProdiPrefixPattern.IsMatch(raw) Then
                Throw New ArgumentException(
                    "Awali kelas dengan kode prodi (TI, TMD, TMJ, RKS), mis. TI 3C atau TI-CCIT 1A.")
            End If
            Throw New ArgumentException(
                "Format kelas tidak sesuai. Contoh: TI 3C, TMD 1A, atau TI-CCIT 1A.")
        End If

        Dim prodi As String = m.Groups(1).Value.ToUpperInvariant()
        Dim subProgram As String = If(m.Groups(2).Success, m.Groups(2).Value.ToUpperInvariant(), "")
        Dim tingkat As String = m.Groups(3).Value
        Dim huruf As String = m.Groups(4).Value.ToUpperInvariant()

        Dim canonicalKelas As String = If(
            subProgram.Length > 0,
            $"{prodi}-{subProgram} {tingkat}{huruf}",
            $"{prodi} {tingkat}{huruf}")

        If canonicalKelas.Length > 30 Then
            Throw New ArgumentException("Kelas maksimal 30 karakter.")
        End If

        Return (canonicalKelas, prodi)
    End Function

    Private Function InferProdiFromKelas(kelas As String) As String
        Dim raw As String = If(kelas, "").Trim()
        Dim m As Match = ProdiPrefixPattern.Match(raw)
        If m.Success Then
            Return m.Groups(1).Value.ToUpperInvariant()
        End If
        Return ""
    End Function

    Public Function GetMataKuliah(Optional kelasFilter As String = Nothing, Optional periodeFilter As String = Nothing) As List(Of MataKuliahItem)
        Dim filterKelas As String = If(kelasFilter, "").Trim()
        Dim filterPeriode As String = If(periodeFilter, "").Trim()
        Const query As String =
            "SELECT mk.id, mk.nama, " &
            "COALESCE(NULLIF(TRIM(mk.prodi), ''), SUBSTRING_INDEX(SUBSTRING_INDEX(COALESCE(NULLIF(TRIM(mk.kelas), ''), 'TI'), ' ', 1), '-', 1)) AS prodi, " &
            "COALESCE(NULLIF(TRIM(mk.kelas), ''), '-') AS kelas, " &
            "COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') AS periode, " &
            "mk.ruang, mk.dosen_id, d.nama AS dosen " &
            "FROM mata_kuliah mk " &
            "JOIN dosen d ON d.id = mk.dosen_id " &
            "WHERE (@kelas = '' OR LOWER(TRIM(COALESCE(mk.kelas, ''))) = LOWER(@kelas)) " &
            "  AND (@periode = '' OR COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode) " &
            "ORDER BY mk.nama, mk.kelas, d.nama"

        Dim items As New List(Of MataKuliahItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@kelas", filterKelas)
                command.Parameters.AddWithValue("@periode", filterPeriode)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        items.Add(New MataKuliahItem With {
                            .Id = reader.GetInt32("id"),
                            .Nama = reader.GetString("nama"),
                            .Prodi = reader.GetString("prodi"),
                            .Kelas = reader.GetString("kelas"),
                            .Periode = reader.GetString("periode"),
                            .Ruang = If(reader.IsDBNull(reader.GetOrdinal("ruang")), "", reader.GetString("ruang")),
                            .DosenId = reader.GetInt32("dosen_id"),
                            .DosenNama = reader.GetString("dosen")
                        })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    Private Sub CekMataKuliahDuplikat(
        connection As MySqlConnection,
        nama As String,
        kelas As String,
        dosenId As Integer,
        periode As String,
        kecualiId As Integer?
    )
        Dim cleanNama As String = If(nama, "").Trim()
        Dim cleanKelas As String = If(kelas, "").Trim()
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())

        If cleanNama.Length = 0 Then
            Throw New ArgumentException("Nama mata kuliah belum diisi.")
        End If

        Const checkQuery As String =
            "SELECT COUNT(*) FROM mata_kuliah " &
            "WHERE LOWER(TRIM(nama)) = LOWER(@nama) " &
            "  AND LOWER(TRIM(COALESCE(kelas, ''))) = LOWER(@kelas) " &
            "  AND dosen_id = @dosenId " &
            "  AND LOWER(COALESCE(NULLIF(TRIM(periode), ''), '2026/2027 Ganjil')) = LOWER(@periode) " &
            "  AND id <> @id"

        Using cmd As New MySqlCommand(checkQuery, connection)
            cmd.Parameters.AddWithValue("@nama", cleanNama)
            cmd.Parameters.AddWithValue("@kelas", cleanKelas)
            cmd.Parameters.AddWithValue("@dosenId", dosenId)
            cmd.Parameters.AddWithValue("@periode", cleanPeriode)
            cmd.Parameters.AddWithValue("@id", If(kecualiId, 0))
            If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                Dim kelasLabel As String = If(cleanKelas.Length > 0, cleanKelas, "-")
                Throw New ArgumentException(
                    $"Mata kuliah '{cleanNama}' kelas {kelasLabel} dengan dosen tersebut pada {LabelPeriode(cleanPeriode)} sudah ada.")
            End If
        End Using
    End Sub

    Public Sub AddMataKuliah(nama As String, kelas As String, ruang As String, dosenId As Integer, Optional periode As String = PeriodeGanjilDefault)
        Dim cleanNama As String = If(nama, "").Trim()
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())
        Dim infoKelas = NormalisasiDanValidasiKelas(kelas)
        Dim cleanKelas As String = infoKelas.Kelas
        Dim prodi As String = infoKelas.Prodi

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            CekMataKuliahDuplikat(connection, cleanNama, cleanKelas, dosenId, cleanPeriode, Nothing)

            Using cmd As New MySqlCommand(
                "INSERT INTO mata_kuliah (nama, prodi, kelas, periode, ruang, dosen_id) VALUES (@nama, @prodi, @kelas, @periode, @ruang, @dosen)",
                connection)
                cmd.Parameters.AddWithValue("@nama", cleanNama)
                cmd.Parameters.AddWithValue("@prodi", NullIfEmpty(prodi))
                cmd.Parameters.AddWithValue("@kelas", NullIfEmpty(cleanKelas))
                cmd.Parameters.AddWithValue("@periode", cleanPeriode)
                cmd.Parameters.AddWithValue("@ruang", NullIfEmpty(ruang))
                cmd.Parameters.AddWithValue("@dosen", dosenId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub UpdateMataKuliah(id As Integer, nama As String, kelas As String, ruang As String, dosenId As Integer, Optional periode As String = PeriodeGanjilDefault)
        Dim cleanNama As String = If(nama, "").Trim()
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())
        Dim infoKelas = NormalisasiDanValidasiKelas(kelas)
        Dim cleanKelas As String = infoKelas.Kelas
        Dim prodi As String = infoKelas.Prodi

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            CekMataKuliahDuplikat(connection, cleanNama, cleanKelas, dosenId, cleanPeriode, id)

            Using cmd As New MySqlCommand(
                "UPDATE mata_kuliah SET nama = @nama, prodi = @prodi, kelas = @kelas, periode = @periode, ruang = @ruang, dosen_id = @dosen WHERE id = @id",
                connection)
                cmd.Parameters.AddWithValue("@nama", cleanNama)
                cmd.Parameters.AddWithValue("@prodi", NullIfEmpty(prodi))
                cmd.Parameters.AddWithValue("@kelas", NullIfEmpty(cleanKelas))
                cmd.Parameters.AddWithValue("@periode", cleanPeriode)
                cmd.Parameters.AddWithValue("@ruang", NullIfEmpty(ruang))
                cmd.Parameters.AddWithValue("@dosen", dosenId)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub DeleteMataKuliah(id As Integer)
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using transaction As MySqlTransaction = connection.BeginTransaction()
                Try
                    ' 1. Hapus jawaban per butir dan data pengisian EDOM terkait mata kuliah ini
                    Using cmd As New MySqlCommand(
                        "DELETE j FROM edom_jawaban j " &
                        "JOIN edom_pengisian p ON p.id = j.pengisian_id " &
                        "WHERE p.mata_kuliah_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New MySqlCommand("DELETE FROM edom_pengisian WHERE mata_kuliah_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 2. Hapus mata kuliah
                    Using cmd As New MySqlCommand("DELETE FROM mata_kuliah WHERE id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    transaction.Commit()
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ' ---------- Dosen: Pengambilan Profil & Mata Kuliah ----------

    Public Function GetDosenByUsername(username As String) As DosenItem
        Dim item As DosenItem = Nothing

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            ' 1. Cek berdasarkan users.dosen_id
            Const queryUser As String =
                "SELECT d.id, d.nidn, d.nama " &
                "FROM dosen d " &
                "JOIN users u ON u.dosen_id = d.id " &
                "WHERE u.username = @u LIMIT 1"

            Using cmd As New MySqlCommand(queryUser, connection)
                cmd.Parameters.AddWithValue("@u", username)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        item = New DosenItem With {
                            .Id = reader.GetInt32("id"),
                            .Nidn = If(reader.IsDBNull(reader.GetOrdinal("nidn")), "", reader.GetString("nidn")),
                            .Nama = reader.GetString("nama")
                        }
                    End If
                End Using
            End Using

            If item IsNot Nothing Then Return item

            ' 2. Cek berdasarkan NIDN atau kesamaan nama dosen
            Const queryDosen As String =
                "SELECT id, nidn, nama FROM dosen " &
                "WHERE nidn = @u OR nama LIKE CONCAT('%', @u, '%') LIMIT 1"

            Using cmd As New MySqlCommand(queryDosen, connection)
                cmd.Parameters.AddWithValue("@u", username)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        item = New DosenItem With {
                            .Id = reader.GetInt32("id"),
                            .Nidn = If(reader.IsDBNull(reader.GetOrdinal("nidn")), "", reader.GetString("nidn")),
                            .Nama = reader.GetString("nama")
                        }
                    End If
                End Using
            End Using

            If item IsNot Nothing Then Return item
        End Using

        Return item
    End Function

    Public Function GetMataKuliahByDosen(dosenId As Integer, Optional periode As String = PeriodeGanjilDefault) As List(Of MataKuliahItem)
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())
        Const query As String =
            "SELECT mk.id, mk.nama, COALESCE(NULLIF(TRIM(mk.kelas), ''), '-') AS kelas, " &
            "COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') AS periode, " &
            "mk.ruang, mk.dosen_id, d.nama AS dosen " &
            "FROM mata_kuliah mk " &
            "JOIN dosen d ON d.id = mk.dosen_id " &
            "WHERE mk.dosen_id = @dosenId " &
            "  AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "ORDER BY COALESCE(NULLIF(TRIM(mk.kelas), ''), '-'), mk.nama"

        Dim items As New List(Of MataKuliahItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@dosenId", dosenId)
                command.Parameters.AddWithValue("@periode", cleanPeriode)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        items.Add(New MataKuliahItem With {
                            .Id = reader.GetInt32("id"),
                            .Nama = reader.GetString("nama"),
                            .Kelas = reader.GetString("kelas"),
                            .Periode = reader.GetString("periode"),
                            .Ruang = If(reader.IsDBNull(reader.GetOrdinal("ruang")), "", reader.GetString("ruang")),
                            .DosenId = reader.GetInt32("dosen_id"),
                            .DosenNama = reader.GetString("dosen")
                        })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    ' ---------- Dosen: Statistik Hasil Pengisian EDOM (Berbasis Kelas) ----------

    ' kelasFilter / mataKuliahFilter kosong = tanpa filter. mataKuliahFilter berisi nama mata kuliah,
    ' karena satu mata kuliah bisa diajar dosen yang sama di beberapa kelas.
    Public Function GetStatistikEdomDosen(
        dosenId As Integer,
        Optional kelasFilter As String = Nothing,
        Optional mataKuliahFilter As String = Nothing,
        Optional periode As String = PeriodeGanjilDefault
    ) As DosenEdomStatistik

        Dim stats As New DosenEdomStatistik
        Dim filterKelas As String = If(kelasFilter, "").Trim()
        Dim filterMk As String = If(mataKuliahFilter, "").Trim()
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            ' Hitung jumlah mahasiswa terdaftar per kelas
            Dim mahasiswaPerKelas As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Const mhsPerKelasQuery As String =
                "SELECT COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C') AS kelas, COUNT(*) AS jumlah " &
                "FROM users " &
                "WHERE role = 'mahasiswa' " &
                "GROUP BY COALESCE(NULLIF(TRIM(kelas), ''), 'TI 3C')"

            Using cmd As New MySqlCommand(mhsPerKelasQuery, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim k As String = reader.GetString("kelas")
                        Dim jml As Integer = Convert.ToInt32(reader("jumlah"))
                        mahasiswaPerKelas(k) = jml
                    End While
                End Using
            End Using

            ' Statistik per mata kuliah & kelas yang diampu dosen pada periode terpilih
            Const mkQuery As String =
                "SELECT mk.id, mk.nama, mk.ruang, " &
                "COALESCE(NULLIF(TRIM(mk.kelas), ''), '-') AS kelas, " &
                "COUNT(DISTINCT p.username) AS sudah, " &
                "COALESCE(AVG(p.nilai_rata_rata), 0) AS avg_skor, " &
                "COALESCE(AVG(p.skor_pedagogik), 0) AS avg_pedagogik, " &
                "COALESCE(AVG(p.skor_profesional), 0) AS avg_profesional, " &
                "COALESCE(AVG(p.skor_kepribadian), 0) AS avg_kepribadian, " &
                "COALESCE(AVG(p.skor_sosial), 0) AS avg_sosial " &
                "FROM mata_kuliah mk " &
                "LEFT JOIN edom_pengisian p ON p.mata_kuliah_id = mk.id " &
                "WHERE mk.dosen_id = @dosenId " &
                "  AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
                "GROUP BY mk.id, mk.nama, mk.ruang, COALESCE(NULLIF(TRIM(mk.kelas), ''), '-') " &
                "ORDER BY COALESCE(NULLIF(TRIM(mk.kelas), ''), '-'), mk.nama"

            Using cmd As New MySqlCommand(mkQuery, connection)
                cmd.Parameters.AddWithValue("@dosenId", dosenId)
                cmd.Parameters.AddWithValue("@periode", cleanPeriode)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim mkId As Integer = reader.GetInt32("id")
                        Dim mkNama As String = reader.GetString("nama")
                        Dim mkKelas As String = reader.GetString("kelas")
                        Dim mkRuang As String = If(reader.IsDBNull(reader.GetOrdinal("ruang")), "-", reader.GetString("ruang"))
                        Dim totalMhsKelas As Integer = If(mahasiswaPerKelas.ContainsKey(mkKelas), mahasiswaPerKelas(mkKelas), 0)
                        Dim sudah As Integer = Convert.ToInt32(reader("sudah"))
                        Dim avgSkor As Double = Convert.ToDouble(reader("avg_skor"))
                        Dim avgPed As Double = Convert.ToDouble(reader("avg_pedagogik"))
                        Dim avgProf As Double = Convert.ToDouble(reader("avg_profesional"))
                        Dim avgKep As Double = Convert.ToDouble(reader("avg_kepribadian"))
                        Dim avgSos As Double = Convert.ToDouble(reader("avg_sosial"))
                        Dim belum As Integer = Math.Max(0, totalMhsKelas - sudah)
                        Dim persen As Double = If(totalMhsKelas > 0, (CDbl(sudah) / totalMhsKelas) * 100, 0)

                        ' Status Evaluasi dihitung dari skor evaluasi (Fuzzy Tsukamoto), bukan persentase partisipasi
                        Dim status As String = "Belum Ada Pengisian"
                        If sudah > 0 AndAlso avgSkor > 0 Then
                            Dim fuzzyMk As FuzzyTsukamotoDetail = EvaluasiFuzzyTsukamoto(
                                If(avgPed > 0, avgPed, avgSkor),
                                If(avgProf > 0, avgProf, avgSkor),
                                If(avgKep > 0, avgKep, avgSkor),
                                If(avgSos > 0, avgSos, avgSkor))
                            If fuzzyMk.HasData Then
                                status = $"{fuzzyMk.Predikat} ({fuzzyMk.NilaiZ:0.00})"
                            ElseIf avgSkor >= 3.75 Then
                                status = "Baik"
                            ElseIf avgSkor >= 3.0 Then
                                status = "Cukup"
                            Else
                                status = "Kurang"
                            End If
                        End If

                        stats.PerMataKuliah.Add(New DosenMkStatistik With {
                            .Id = mkId,
                            .Nama = mkNama,
                            .Kelas = mkKelas,
                            .Ruang = mkRuang,
                            .TotalMahasiswa = totalMhsKelas,
                            .Sudah = sudah,
                            .Belum = belum,
                            .Persentase = Math.Round(persen, 1),
                            .RataRataSkor = Math.Round(avgSkor, 2),
                            .Status = status
                        })
                    End While
                End Using
            End Using

            ' Mata kuliah yang masuk cakupan filter (kosong = semua). Statistik dihitung dari id-id ini,
            ' jadi filter Mata Kuliah dan Kelas bisa dipakai sendiri-sendiri maupun bersamaan.
            Dim terpilih As List(Of DosenMkStatistik) = stats.PerMataKuliah.Where(
                Function(m) (filterKelas.Length = 0 OrElse String.Equals(m.Kelas, filterKelas, StringComparison.OrdinalIgnoreCase)) AndAlso
                            (filterMk.Length = 0 OrElse String.Equals(If(m.Nama, "").Trim(), filterMk, StringComparison.OrdinalIgnoreCase))
            ).ToList()

            stats.TotalMahasiswa = terpilih.Sum(Function(m) m.TotalMahasiswa)
            stats.JumlahMahasiswaUnik = terpilih _
                .Select(Function(m) If(m.Kelas, "").Trim()) _
                .Where(Function(k) k.Length > 0 AndAlso k <> "-") _
                .Distinct(StringComparer.OrdinalIgnoreCase) _
                .Sum(Function(k) If(mahasiswaPerKelas.ContainsKey(k), mahasiswaPerKelas(k), 0))
            stats.SudahMengisi = terpilih.Sum(Function(m) m.Sudah)
            stats.BelumMengisi = Math.Max(0, stats.TotalMahasiswa - stats.SudahMengisi)
            stats.Persentase = If(stats.TotalMahasiswa > 0, Math.Round((CDbl(stats.SudahMengisi) / stats.TotalMahasiswa) * 100, 1), 0)

            If terpilih.Count > 0 Then
                ' Isinya hanya angka id dari database, jadi aman dirangkai langsung ke query.
                Dim daftarId As String = String.Join(",", terpilih.Select(Function(m) m.Id.ToString(CultureInfo.InvariantCulture)))

                Dim avgScoreQuery As String =
                    "SELECT " &
                    "  COALESCE(AVG(p.nilai_rata_rata), 0) AS avg_total, " &
                    "  COALESCE(AVG(p.skor_pedagogik), 0) AS avg_pedagogik, " &
                    "  COALESCE(AVG(p.skor_profesional), 0) AS avg_profesional, " &
                    "  COALESCE(AVG(p.skor_kepribadian), 0) AS avg_kepribadian, " &
                    "  COALESCE(AVG(p.skor_sosial), 0) AS avg_sosial " &
                    "FROM edom_pengisian p " &
                    $"WHERE p.mata_kuliah_id IN ({daftarId})"

                Using cmd As New MySqlCommand(avgScoreQuery, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            stats.RataRataSkor = Math.Round(Convert.ToDouble(reader("avg_total")), 4)
                            stats.SkorPedagogik = Math.Round(Convert.ToDouble(reader("avg_pedagogik")), 4)
                            stats.SkorProfesional = Math.Round(Convert.ToDouble(reader("avg_profesional")), 4)
                            stats.SkorKepribadian = Math.Round(Convert.ToDouble(reader("avg_kepribadian")), 4)
                            stats.SkorSosial = Math.Round(Convert.ToDouble(reader("avg_sosial")), 4)
                        End If
                    End Using
                End Using

                Dim feedbackQuery As String =
                    "SELECT p.id, p.username, mk.nama AS mata_kuliah, " &
                    "COALESCE(NULLIF(TRIM(mk.kelas), ''), NULLIF(TRIM(u.kelas), ''), '-') AS kelas, " &
                    "p.diisi_pada, " &
                    "COALESCE(p.nilai_rata_rata, 0) AS nilai_rata_rata, " &
                    "COALESCE(p.skor_pedagogik, 0) AS skor_pedagogik, " &
                    "COALESCE(p.skor_profesional, 0) AS skor_profesional, " &
                    "COALESCE(p.skor_kepribadian, 0) AS skor_kepribadian, " &
                    "COALESCE(p.skor_sosial, 0) AS skor_sosial, " &
                    "p.saran " &
                    "FROM edom_pengisian p " &
                    "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
                    "LEFT JOIN users u ON u.username = p.username " &
                    $"WHERE p.mata_kuliah_id IN ({daftarId}) " &
                    "ORDER BY p.diisi_pada DESC"

                Using cmd As New MySqlCommand(feedbackQuery, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            stats.DaftarFeedback.Add(New EdomFeedbackItem With {
                                .Id = reader.GetInt32("id"),
                                .Username = reader.GetString("username"),
                                .Kelas = reader.GetString("kelas"),
                                .MataKuliah = reader.GetString("mata_kuliah"),
                                .DiisiPada = reader.GetDateTime("diisi_pada"),
                                .NilaiRataRata = Math.Round(Convert.ToDouble(reader("nilai_rata_rata")), 2),
                                .SkorPedagogik = Math.Round(Convert.ToDouble(reader("skor_pedagogik")), 2),
                                .SkorProfesional = Math.Round(Convert.ToDouble(reader("skor_profesional")), 2),
                                .SkorKepribadian = Math.Round(Convert.ToDouble(reader("skor_kepribadian")), 2),
                                .SkorSosial = Math.Round(Convert.ToDouble(reader("skor_sosial")), 2),
                                .Saran = If(reader.IsDBNull(reader.GetOrdinal("saran")), "", reader.GetString("saran"))
                            })
                        End While
                    End Using
                End Using
            End If
        End Using

        ' Hitung nilai Z & predikat Fuzzy Tsukamoto menggunakan backend edom.py
        If stats.RataRataSkor > 0 Then
            Dim hasilFuzzy = HitungFuzzyTsukamoto(
                stats.SkorPedagogik,
                stats.SkorProfesional,
                stats.SkorKepribadian,
                stats.SkorSosial
            )
            stats.NilaiFuzzy = hasilFuzzy.NilaiZ
            stats.PredikatFuzzy = hasilFuzzy.Predikat
            stats.DetailFuzzy = EvaluasiFuzzyTsukamoto(
                stats.SkorPedagogik,
                stats.SkorProfesional,
                stats.SkorKepribadian,
                stats.SkorSosial
            )
            If stats.DetailFuzzy.HasData Then
                stats.DetailFuzzy.NilaiZ = stats.NilaiFuzzy
                stats.DetailFuzzy.Predikat = stats.PredikatFuzzy
            End If
        Else
            stats.NilaiFuzzy = 0
            stats.PredikatFuzzy = "Belum Ada Nilai"
            stats.DetailFuzzy = New FuzzyTsukamotoDetail()
        End If

        Return stats
    End Function

    ' Sidik jari ringan untuk mendeteksi penambahan/perubahan pengisian EDOM atau mata kuliah dosen di database.
    Public Function GetFingerprintEdomDosen(dosenId As Integer) As String
        Const query As String =
            "SELECT " &
            "  COUNT(p.id) AS cnt, " &
            "  COALESCE(MAX(p.id), 0) AS max_id, " &
            "  COALESCE(DATE_FORMAT(MAX(p.diisi_pada), '%Y-%m-%d %H:%i:%s'), '') AS max_ts, " &
            "  COALESCE(SUM(COALESCE(p.skor_pedagogik, 0) + COALESCE(p.skor_profesional, 0) + COALESCE(p.skor_kepribadian, 0) + COALESCE(p.skor_sosial, 0) + COALESCE(p.nilai_rata_rata, 0)), 0) AS sum_skor, " &
            "  (SELECT COUNT(*) FROM mata_kuliah WHERE dosen_id = @dosenId) AS mk_cnt " &
            "FROM edom_pengisian p " &
            "JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
            "WHERE mk.dosen_id = @dosenId"

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@dosenId", dosenId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim cnt As Long = Convert.ToInt64(reader("cnt"))
                        Dim maxId As Long = Convert.ToInt64(reader("max_id"))
                        Dim maxTs As String = reader.GetString("max_ts")
                        Dim sumSkor As Double = Convert.ToDouble(reader("sum_skor"))
                        Dim mkCnt As Long = Convert.ToInt64(reader("mk_cnt"))
                        Return $"{cnt}|{maxId}|{maxTs}|{sumSkor.ToString("0.0000", CultureInfo.InvariantCulture)}|{mkCnt}"
                    End If
                End Using
            End Using
        End Using

        Return "0|0||0.0000|0"
    End Function

    ' Memanggil backend Python edom.py untuk menghitung nilai defuzzifikasi Z (0..100) & predikat Fuzzy Tsukamoto.
    Public Function HitungFuzzyTsukamoto(
        pedagogik As Double,
        profesional As Double,
        kepribadian As Double,
        sosial As Double
    ) As (NilaiZ As Double, Predikat As String)

        If pedagogik <= 0 OrElse profesional <= 0 OrElse kepribadian <= 0 OrElse sosial <= 0 Then
            Return (0.0, "Belum Ada Nilai")
        End If

        Dim scriptPath As String = CariFileEdomPy()
        If Not String.IsNullOrEmpty(scriptPath) Then
            Try
                Dim inv As CultureInfo = CultureInfo.InvariantCulture
                Dim args As String =
                    $"--json {pedagogik.ToString("0.0000", inv)} {profesional.ToString("0.0000", inv)} " &
                    $"{kepribadian.ToString("0.0000", inv)} {sosial.ToString("0.0000", inv)}"

                Dim psi As New ProcessStartInfo With {
                    .FileName = "python",
                    .Arguments = $"""{scriptPath}"" {args}",
                    .WorkingDirectory = Path.GetDirectoryName(scriptPath),
                    .UseShellExecute = False,
                    .RedirectStandardOutput = True,
                    .RedirectStandardError = True,
                    .CreateNoWindow = True
                }

                Using proc As Process = Process.Start(psi)
                    If proc IsNot Nothing Then
                        Dim stdout As String = proc.StandardOutput.ReadToEnd().Trim()
                        proc.WaitForExit(3000)

                        If proc.ExitCode = 0 AndAlso Not String.IsNullOrWhiteSpace(stdout) Then
                            Using doc As JsonDocument = JsonDocument.Parse(stdout)
                                Dim root As JsonElement = doc.RootElement
                                Dim zVal As Double = root.GetProperty("z_akhir").GetDouble()
                                Dim predVal As String = root.GetProperty("predikat").GetString()
                                Return (Math.Round(zVal, 2), If(String.IsNullOrWhiteSpace(predVal), PredikatFuzzyTsukamoto(zVal), predVal))
                            End Using
                        End If
                    End If
                End Using
            Catch
            End Try
        End If

        ' Fallback perhitungan Fuzzy Tsukamoto identik jika Python tidak ditemukan di PATH
        Return HitungFuzzyTsukamotoFallback(pedagogik, profesional, kepribadian, sosial)
    End Function

    Private Function CariFileEdomPy() As String
        Dim dir As DirectoryInfo = New DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory)
        For i As Integer = 0 To 6
            If dir Is Nothing Then Exit For
            Dim candidate As String = Path.Combine(dir.FullName, "edom.py")
            If File.Exists(candidate) Then Return candidate
            dir = dir.Parent
        Next

        Dim cwdCandidate As String = Path.Combine(Environment.CurrentDirectory, "edom.py")
        If File.Exists(cwdCandidate) Then Return cwdCandidate
        Return Nothing
    End Function

    Private Function HitungFuzzyTsukamotoFallback(
        ped As Double,
        prof As Double,
        kep As Double,
        sos As Double
    ) As (NilaiZ As Double, Predikat As String)

        Dim detail As FuzzyTsukamotoDetail = EvaluasiFuzzyTsukamoto(ped, prof, kep, sos)
        Return (detail.NilaiZ, detail.Predikat)
    End Function

    ' Menghitung seluruh tahapan Fuzzy Tsukamoto (fuzzifikasi, aturan aktif 81 aturan, inferensi z, dan defuzzifikasi)
    ' sesuai edom.py agar grafik dan rincian perhitungan selalu sinkron.
    Public Function EvaluasiFuzzyTsukamoto(
        ped As Double,
        prof As Double,
        kep As Double,
        sos As Double
    ) As FuzzyTsukamotoDetail

        Dim detail As New FuzzyTsukamotoDetail()
        If ped <= 0 OrElse prof <= 0 OrElse kep <= 0 OrElse sos <= 0 Then
            Return detail
        End If

        Dim namaKategori As String() = {"Pedagogik", "Profesional", "Kepribadian", "Sosial"}
        Dim skorInput As Double() = {ped, prof, kep, sos}
        Dim mu(3)() As Double

        For i As Integer = 0 To 3
            Dim x As Double = skorInput(i)
            Dim mk As Double = MuKurang(x)
            Dim mc As Double = MuCukup(x)
            Dim mb As Double = MuBaik(x)
            mu(i) = New Double() {mk, mc, mb}

            detail.Inputs.Add(New FuzzyInputKompetensi With {
                .Nama = namaKategori(i),
                .Skor = Math.Round(x, 2),
                .MuKurang = mk,
                .MuCukup = mc,
                .MuBaik = mb
            })
        Next

        ' 81 aturan kesimpulan sesuai ATURAN di edom.py (0 = kurang, 1 = cukup, 2 = baik)
        Dim kesimpulan81 As Integer() = {
            0, 0, 0, 0, 0, 1, 0, 1, 1,
            0, 0, 1, 0, 1, 1, 1, 1, 1,
            0, 1, 1, 1, 1, 1, 1, 1, 2,
            0, 0, 1, 0, 1, 1, 1, 1, 1,
            0, 1, 1, 1, 1, 1, 1, 1, 2,
            1, 1, 1, 1, 1, 2, 1, 2, 2,
            0, 1, 1, 1, 1, 1, 1, 1, 2,
            1, 1, 1, 1, 1, 2, 1, 2, 2,
            1, 1, 2, 1, 2, 2, 2, 2, 2
        }

        Dim labelFull As String() = {"kurang", "cukup", "baik"}
        Dim labelShort As String() = {"K", "C", "B"}
        Dim totalAlpha As Double = 0
        Dim totalAlphaZ As Double = 0
        Dim idx As Integer = 0

        For iPed As Integer = 0 To 2
            For iProf As Integer = 0 To 2
                For iKep As Integer = 0 To 2
                    For iSos As Integer = 0 To 2
                        Dim alpha As Double = Math.Min(
                            Math.Min(mu(0)(iPed), mu(1)(iProf)),
                            Math.Min(mu(2)(iKep), mu(3)(iSos))
                        )
                        Dim outClass As Integer = kesimpulan81(idx)
                        Dim z As Double = HitungZOutput(outClass, alpha)

                        If alpha > 0 Then
                            detail.AturanAktif.Add(New FuzzyAturanAktif With {
                                .Nomor = idx + 1,
                                .KondisiSingkat = $"{labelShort(iPed)},{labelShort(iProf)},{labelShort(iKep)},{labelShort(iSos)}",
                                .KondisiLengkap = $"Ped={labelFull(iPed)}, Prof={labelFull(iProf)}, Kep={labelFull(iKep)}, Sos={labelFull(iSos)}",
                                .Kesimpulan = labelFull(outClass),
                                .Alpha = alpha,
                                .Z = z
                            })
                        End If

                        totalAlpha += alpha
                        totalAlphaZ += alpha * z
                        idx += 1
                    Next
                Next
            Next
        Next

        If totalAlpha <= 0 Then Return detail

        detail.HasData = True
        detail.TotalAlpha = totalAlpha
        detail.TotalAlphaZ = totalAlphaZ
        detail.NilaiZ = Math.Round(totalAlphaZ / totalAlpha, 2)
        detail.Predikat = PredikatFuzzyTsukamoto(detail.NilaiZ)
        Return detail
    End Function

    Friend Function HitungZOutput(kelasOutput As Integer, alpha As Double) As Double
        If kelasOutput = 0 Then Return 50.0 - 25.0 * alpha
        If kelasOutput = 1 Then Return 50.0 + 25.0 * alpha
        Return 75.0 + 25.0 * alpha
    End Function

    Public Function MuKurang(x As Double) As Double
        If x <= 1.0 Then Return 1.0
        If x < 3.0 Then Return (3.0 - x) / 2.0
        Return 0.0
    End Function

    Public Function MuCukup(x As Double) As Double
        If x <= 2.0 OrElse x >= 4.0 Then Return 0.0
        If x <= 3.0 Then Return x - 2.0
        Return 4.0 - x
    End Function

    Public Function MuBaik(x As Double) As Double
        If x <= 3.0 Then Return 0.0
        If x < 5.0 Then Return (x - 3.0) / 2.0
        Return 1.0
    End Function

    Public Function PredikatFuzzyTsukamoto(z As Double) As String
        If z < 50.0 Then Return "Kurang"
        If z <= 75.0 Then Return "Cukup"
        Return "Baik"
    End Function

    ' Rata-rata nilai setiap butir instrumen untuk seorang dosen. kelasFilter kosong = seluruh kelas yang diajar dosen.
    ' Hanya pengisian yang memiliki jawaban per butir (edom_jawaban) yang ikut dihitung.
    Public Function GetRataRataPerButir(
        dosenId As Integer,
        Optional kelasFilter As String = Nothing,
        Optional mataKuliahFilter As String = Nothing,
        Optional periode As String = PeriodeGanjilDefault
    ) As List(Of RataRataButirItem)

        Dim filterKelas As String = If(kelasFilter, "").Trim()
        Dim filterMk As String = If(mataKuliahFilter, "").Trim()
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())
        Const query As String =
            "SELECT q.id, q.nomor, q.kompetensi, q.pertanyaan, " &
            "  COUNT(x.nilai) AS responden, " &
            "  COALESCE(AVG(x.nilai), 0) AS rata_rata " &
            "FROM edom_pertanyaan q " &
            "LEFT JOIN (" &
            "  SELECT j.pertanyaan_id, j.nilai " &
            "  FROM edom_jawaban j " &
            "  JOIN edom_pengisian p ON p.id = j.pengisian_id " &
            "  JOIN mata_kuliah mk ON mk.id = p.mata_kuliah_id " &
            "  WHERE mk.dosen_id = @dosenId " &
            "    AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "    AND (@kelas = '' OR LOWER(TRIM(COALESCE(mk.kelas, ''))) = LOWER(@kelas))" &
            "    AND (@mk = '' OR LOWER(TRIM(mk.nama)) = LOWER(@mk))" &
            ") x ON x.pertanyaan_id = q.id " &
            "WHERE q.aktif = 1 " &
            "GROUP BY q.id, q.nomor, q.kompetensi, q.pertanyaan " &
            "ORDER BY q.nomor"

        Dim items As New List(Of RataRataButirItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Try
                BackfillJawabanPengisianLama(connection)
            Catch
            End Try

            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@dosenId", dosenId)
                command.Parameters.AddWithValue("@periode", cleanPeriode)
                command.Parameters.AddWithValue("@kelas", filterKelas)
                command.Parameters.AddWithValue("@mk", filterMk)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        items.Add(New RataRataButirItem With {
                            .PertanyaanId = Convert.ToInt32(reader("id")),
                            .Nomor = Convert.ToInt32(reader("nomor")),
                            .Kompetensi = reader.GetString("kompetensi"),
                            .Pertanyaan = reader.GetString("pertanyaan"),
                            .Responden = Convert.ToInt32(reader("responden")),
                            .RataRata = Math.Round(Convert.ToDouble(reader("rata_rata")), 6)
                        })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    ' ---------- Mahasiswa: Pengisian EDOM ----------

    Public Function GetEdomMahasiswa(username As String, Optional periode As String = PeriodeGanjilDefault) As List(Of EdomMahasiswaItem)
        Dim cleanPeriode As String = If(String.IsNullOrWhiteSpace(periode), PeriodeGanjilDefault, periode.Trim())
        Const query As String =
            "SELECT " &
            "  d.id AS dosen_id, " &
            "  d.nama AS dosen_nama, " &
            "  COALESCE(d.nidn, '') AS dosen_nidn, " &
            "  mk.id AS mata_kuliah_id, " &
            "  mk.nama AS mata_kuliah_nama, " &
            "  COALESCE(mk.ruang, '') AS ruang, " &
            "  p.id AS pengisian_id, " &
            "  COALESCE(p.nilai_rata_rata, 0) AS nilai_rata_rata, " &
            "  COALESCE(p.skor_pedagogik, 0) AS skor_pedagogik, " &
            "  COALESCE(p.skor_profesional, 0) AS skor_profesional, " &
            "  COALESCE(p.skor_kepribadian, 0) AS skor_kepribadian, " &
            "  COALESCE(p.skor_sosial, 0) AS skor_sosial, " &
            "  p.diisi_pada, " &
            "  p.saran " &
            "FROM dosen d " &
            "JOIN mata_kuliah mk ON mk.dosen_id = d.id " &
            "LEFT JOIN edom_pengisian p ON p.mata_kuliah_id = mk.id AND LOWER(TRIM(p.username)) = LOWER(TRIM(@username)) " &
            "WHERE NULLIF(TRIM(mk.kelas), '') IS NOT NULL " &
            "  AND COALESCE(NULLIF(TRIM(mk.periode), ''), '2026/2027 Ganjil') = @periode " &
            "  AND LOWER(TRIM(mk.kelas)) = LOWER(COALESCE(" &
            "      (SELECT NULLIF(TRIM(u.kelas), '') FROM users u WHERE LOWER(TRIM(u.username)) = LOWER(TRIM(@username)) ORDER BY u.id ASC LIMIT 1)," &
            "      'TI 3C')) " &
            "GROUP BY mk.id, d.id, d.nama, d.nidn, mk.nama, mk.ruang, p.id, p.nilai_rata_rata, p.skor_pedagogik, p.skor_profesional, p.skor_kepribadian, p.skor_sosial, p.diisi_pada, p.saran " &
            "ORDER BY mk.nama ASC, d.nama ASC"

        Dim items As New List(Of EdomMahasiswaItem)
        Dim seenCourses As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", username)
                command.Parameters.AddWithValue("@periode", cleanPeriode)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim item As New EdomMahasiswaItem With {
                            .DosenId = reader.GetInt32("dosen_id"),
                            .DosenNama = reader.GetString("dosen_nama"),
                            .DosenNidn = reader.GetString("dosen_nidn"),
                            .SudahDievaluasi = Not reader.IsDBNull(reader.GetOrdinal("pengisian_id"))
                        }

                        If Not reader.IsDBNull(reader.GetOrdinal("mata_kuliah_id")) Then
                            item.MataKuliahId = reader.GetInt32("mata_kuliah_id")
                            item.MataKuliahNama = reader.GetString("mata_kuliah_nama")
                            item.Ruang = reader.GetString("ruang")
                        End If

                        If item.SudahDievaluasi Then
                            item.NilaiRataRata = Convert.ToDouble(reader("nilai_rata_rata"))
                            item.SkorPedagogik = Convert.ToDouble(reader("skor_pedagogik"))
                            item.SkorProfesional = Convert.ToDouble(reader("skor_profesional"))
                            item.SkorKepribadian = Convert.ToDouble(reader("skor_kepribadian"))
                            item.SkorSosial = Convert.ToDouble(reader("skor_sosial"))
                            If Not reader.IsDBNull(reader.GetOrdinal("diisi_pada")) Then
                                item.DiisiPada = reader.GetDateTime("diisi_pada")
                            End If
                            item.Saran = If(reader.IsDBNull(reader.GetOrdinal("saran")), "", reader.GetString("saran"))
                        End If

                        Dim dedupKey As String = $"{If(item.MataKuliahNama, "").Trim()}|{If(item.DosenNama, "").Trim()}"
                        If seenCourses.Add(dedupKey) Then
                            items.Add(item)
                        End If
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    ' Butir pertanyaan aktif, urut sesuai nomor di instrumen.
    Public Function GetPertanyaanEdom() As List(Of PertanyaanEdomItem)
        Const query As String =
            "SELECT id, nomor, kompetensi, pertanyaan " &
            "FROM edom_pertanyaan " &
            "WHERE aktif = 1 " &
            "ORDER BY nomor"

        Dim items As New List(Of PertanyaanEdomItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        items.Add(New PertanyaanEdomItem With {
                            .Id = Convert.ToInt32(reader("id")),
                            .Nomor = Convert.ToInt32(reader("nomor")),
                            .Kompetensi = reader.GetString("kompetensi"),
                            .Pertanyaan = reader.GetString("pertanyaan")
                        })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function
    Public Function GetSemuaPertanyaanEdom() As List(Of PertanyaanAdminItem)
        Const query As String =
        "SELECT q.id, q.nomor, q.kompetensi, q.pertanyaan, q.aktif, " &
        "(SELECT COUNT(*) FROM edom_jawaban j " &
        "WHERE j.pertanyaan_id = q.id) AS jumlah_jawaban " &
        "FROM edom_pertanyaan q " &
        "ORDER BY q.nomor"

        Dim items As New List(Of PertanyaanAdminItem)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        items.Add(New PertanyaanAdminItem With {
                        .Id = Convert.ToInt32(reader("id")),
                        .Nomor = Convert.ToInt32(reader("nomor")),
                        .Kompetensi = reader.GetString("kompetensi").Trim().ToLowerInvariant(),
                        .Pertanyaan = reader.GetString("pertanyaan"),
                        .Aktif = Convert.ToBoolean(reader("aktif")),
                        .JumlahJawaban = Convert.ToInt32(reader("jumlah_jawaban"))
                    })
                    End While
                End Using
            End Using
        End Using

        Return items
    End Function

    ' Butir yang sudah pernah dijawab tidak dihapus supaya data jawaban mahasiswa tidak hilang; cukup dinonaktifkan.
    Public Sub DeletePertanyaanEdom(id As Integer)
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    Dim lama = AmbilPertanyaan(connection, tx, id)

                    Dim jumlahJawaban As Integer
                    Using cmd As New MySqlCommand("SELECT COUNT(*) FROM edom_jawaban WHERE pertanyaan_id = @id", connection, tx)
                        cmd.Parameters.AddWithValue("@id", id)
                        jumlahJawaban = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    If jumlahJawaban > 0 Then
                        Throw New InvalidOperationException(
                            $"Butir ini sudah dijawab {jumlahJawaban} kali, jadi tidak bisa dihapus. " &
                            "Hilangkan centang Aktif lalu klik Simpan agar tidak muncul lagi di formulir mahasiswa.")
                    End If

                    If lama.Aktif Then
                        CekMasihAdaButirAktif(connection, tx, lama.Kompetensi, id)
                    End If

                    Using cmd As New MySqlCommand("DELETE FROM edom_pertanyaan WHERE id = @id", connection, tx)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    UrutkanUlangNomorPertanyaan(connection, tx)
                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ' Jawaban mahasiswa sebelumnya untuk satu mata kuliah: pertanyaan_id -> nilai (1-5).
    Public Function GetJawabanEdom(username As String, mataKuliahId As Integer) As Dictionary(Of Integer, Integer)
        Const query As String =
            "SELECT j.pertanyaan_id, j.nilai " &
            "FROM edom_jawaban j " &
            "JOIN edom_pengisian p ON p.id = j.pengisian_id " &
            "WHERE p.username = @u AND p.mata_kuliah_id = @mkId"

        Dim jawaban As New Dictionary(Of Integer, Integer)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Try
                BackfillJawabanPengisianLama(connection)
            Catch
            End Try

            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@u", username)
                command.Parameters.AddWithValue("@mkId", mataKuliahId)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        jawaban(Convert.ToInt32(reader("pertanyaan_id"))) = Convert.ToInt32(reader("nilai"))
                    End While
                End Using
            End Using
        End Using

        Return jawaban
    End Function

    ' Menyimpan nilai setiap butir ke edom_jawaban, lalu merangkumnya ke edom_pengisian
    ' (rata-rata per kompetensi + rata-rata seluruh butir) agar dashboard dosen tetap bekerja.
    Public Sub SimpanPengisianEdom(
        username As String,
        mataKuliahId As Integer,
        jawaban As IReadOnlyDictionary(Of Integer, Integer),
        saran As String
    )
        If jawaban Is Nothing OrElse jawaban.Count = 0 Then
            Throw New ArgumentException("Belum ada butir yang dinilai.", NameOf(jawaban))
        End If

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Dim kompetensiPerPertanyaan As New Dictionary(Of Integer, String)
            Using cmd As New MySqlCommand("SELECT id, kompetensi FROM edom_pertanyaan", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        kompetensiPerPertanyaan(Convert.ToInt32(reader("id"))) = reader.GetString("kompetensi").Trim().ToLowerInvariant()
                    End While
                End Using
            End Using

            Dim nilaiPerKompetensi As New Dictionary(Of String, List(Of Integer))
            For Each kv In jawaban
                If kv.Value < 1 OrElse kv.Value > 5 Then
                    Throw New ArgumentOutOfRangeException(NameOf(jawaban), $"Nilai butir harus 1-5 (didapat {kv.Value}).")
                End If

                Dim kompetensi As String = Nothing
                If Not kompetensiPerPertanyaan.TryGetValue(kv.Key, kompetensi) Then
                    Throw New ArgumentException($"Butir pertanyaan dengan id {kv.Key} tidak ada di database.", NameOf(jawaban))
                End If

                If Not nilaiPerKompetensi.ContainsKey(kompetensi) Then
                    nilaiPerKompetensi(kompetensi) = New List(Of Integer)
                End If
                nilaiPerKompetensi(kompetensi).Add(kv.Value)
            Next

            Dim rataRata As Double = Math.Round(jawaban.Values.Average(), 4)

            Using transaction As MySqlTransaction = connection.BeginTransaction()
                Try
                    Using cmd As New MySqlCommand(
                        "INSERT INTO edom_pengisian (" &
                        "  username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada" &
                        ") VALUES (" &
                        "  @u, @mkId, @ped, @pro, @kep, @sos, @avg, @saran, NOW()" &
                        ") ON DUPLICATE KEY UPDATE " &
                        "  skor_pedagogik = VALUES(skor_pedagogik), " &
                        "  skor_profesional = VALUES(skor_profesional), " &
                        "  skor_kepribadian = VALUES(skor_kepribadian), " &
                        "  skor_sosial = VALUES(skor_sosial), " &
                        "  nilai_rata_rata = VALUES(nilai_rata_rata), " &
                        "  saran = VALUES(saran), " &
                        "  diisi_pada = VALUES(diisi_pada)", connection, transaction)
                        cmd.Parameters.AddWithValue("@u", username)
                        cmd.Parameters.AddWithValue("@mkId", mataKuliahId)
                        cmd.Parameters.AddWithValue("@ped", RataRataKompetensi(nilaiPerKompetensi, KompetensiPedagogik))
                        cmd.Parameters.AddWithValue("@pro", RataRataKompetensi(nilaiPerKompetensi, KompetensiProfesional))
                        cmd.Parameters.AddWithValue("@kep", RataRataKompetensi(nilaiPerKompetensi, KompetensiKepribadian))
                        cmd.Parameters.AddWithValue("@sos", RataRataKompetensi(nilaiPerKompetensi, KompetensiSosial))
                        cmd.Parameters.AddWithValue("@avg", rataRata)
                        cmd.Parameters.AddWithValue("@saran", NullIfEmpty(saran))
                        cmd.ExecuteNonQuery()
                    End Using

                    Dim pengisianId As Long
                    Using cmd As New MySqlCommand(
                        "SELECT id FROM edom_pengisian WHERE username = @u AND mata_kuliah_id = @mkId", connection, transaction)
                        cmd.Parameters.AddWithValue("@u", username)
                        cmd.Parameters.AddWithValue("@mkId", mataKuliahId)
                        pengisianId = Convert.ToInt64(cmd.ExecuteScalar())
                    End Using

                    Using cmd As New MySqlCommand("DELETE FROM edom_jawaban WHERE pengisian_id = @id", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", pengisianId)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New MySqlCommand(
                        "INSERT INTO edom_jawaban (pengisian_id, pertanyaan_id, nilai) VALUES (@id, @q, @n)", connection, transaction)
                        cmd.Parameters.AddWithValue("@id", pengisianId)
                        cmd.Parameters.Add("@q", MySqlDbType.Int32)
                        cmd.Parameters.Add("@n", MySqlDbType.Int32)

                        For Each kv In jawaban
                            cmd.Parameters("@q").Value = kv.Key
                            cmd.Parameters("@n").Value = kv.Value
                            cmd.ExecuteNonQuery()
                        Next
                    End Using

                    transaction.Commit()
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Function RataRataKompetensi(nilaiPerKompetensi As Dictionary(Of String, List(Of Integer)), kompetensi As String) As Object
        Dim nilai As List(Of Integer) = Nothing
        If nilaiPerKompetensi.TryGetValue(kompetensi, nilai) AndAlso nilai.Count > 0 Then
            Return Math.Round(nilai.Average(), 4)
        End If
        Return DBNull.Value
    End Function

    ' ---------- Admin: Kelola Butir Pertanyaan ----------

    ' Butir baru ditaruh di akhir kelompok kompetensinya, lalu seluruh nomor dirapikan ulang,
    ' supaya judul kompetensi di formulir mahasiswa tidak muncul dua kali.
    Public Sub AddPertanyaanEdom(kompetensi As String, teks As String, aktif As Boolean)
        Dim k As String = NormalisasiKompetensi(kompetensi)
        Dim p As String = ValidasiTeksPertanyaan(teks)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    CekPertanyaanDuplikat(connection, tx, p, Nothing)

                    Using cmd As New MySqlCommand(
                        "INSERT INTO edom_pertanyaan (nomor, kompetensi, pertanyaan, aktif) VALUES (@n, @k, @p, @a)",
                        connection, tx)
                        cmd.Parameters.AddWithValue("@n", AmbilNomorTerakhir(connection, tx) + 1)
                        cmd.Parameters.AddWithValue("@k", k)
                        cmd.Parameters.AddWithValue("@p", p)
                        cmd.Parameters.AddWithValue("@a", If(aktif, 1, 0))
                        cmd.ExecuteNonQuery()
                    End Using

                    UrutkanUlangNomorPertanyaan(connection, tx)
                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Sub UpdatePertanyaanEdom(id As Integer, kompetensi As String, teks As String, aktif As Boolean)
        Dim k As String = NormalisasiKompetensi(kompetensi)
        Dim p As String = ValidasiTeksPertanyaan(teks)

        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            ' Pastikan data pengisian lama sudah memiliki rincian edom_jawaban sebelum dihitung ulang.
            Try
                BackfillJawabanPengisianLama(connection)
            Catch
            End Try

            Using tx As MySqlTransaction = connection.BeginTransaction()
                Try
                    Dim lama = AmbilPertanyaan(connection, tx, id)
                    CekPertanyaanDuplikat(connection, tx, p, id)

                    Dim pindahKompetensi As Boolean = lama.Kompetensi <> k
                    If lama.Aktif AndAlso (Not aktif OrElse pindahKompetensi) Then
                        CekMasihAdaButirAktif(connection, tx, lama.Kompetensi, id)
                    End If

                    ' Pindah kompetensi (atau diaktifkan lagi) -> taruh di akhir kelompok barunya.
                    Dim nomorBaru As Integer = lama.Nomor
                    If pindahKompetensi OrElse (aktif AndAlso Not lama.Aktif) Then
                        nomorBaru = AmbilNomorTerakhir(connection, tx) + 1
                    End If

                    Using cmd As New MySqlCommand(
                        "UPDATE edom_pertanyaan SET nomor = @n, kompetensi = @k, pertanyaan = @p, aktif = @a WHERE id = @id",
                        connection, tx)
                        cmd.Parameters.AddWithValue("@n", nomorBaru)
                        cmd.Parameters.AddWithValue("@k", k)
                        cmd.Parameters.AddWithValue("@p", p)
                        cmd.Parameters.AddWithValue("@a", If(aktif, 1, 0))
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    UrutkanUlangNomorPertanyaan(connection, tx)

                    Dim statusBerubah As Boolean = lama.Aktif <> aktif
                    Dim kompetensiAktifBerubah As Boolean = pindahKompetensi AndAlso (lama.Aktif OrElse aktif)
                    If statusBerubah OrElse kompetensiAktifBerubah Then
                        HitungUlangSkorPengisian(connection, tx)
                    End If

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ' Menghitung ulang skor per kompetensi dan nilai rata-rata di edom_pengisian berdasarkan jawaban butir aktif
    ' pada edom_jawaban agar Dashboard Dosen, Rekap Skor Admin, dan Rincian Nilai per Butir selalu sinkron.
    Private Sub HitungUlangSkorPengisian(connection As MySqlConnection, tx As MySqlTransaction)
        Const recalcQuery As String =
            "UPDATE edom_pengisian p " &
            "JOIN (" &
            "  SELECT " &
            "    j.pengisian_id, " &
            "    ROUND(AVG(CASE WHEN LOWER(TRIM(q.kompetensi)) = 'pedagogik' THEN j.nilai END), 4) AS skor_pedagogik, " &
            "    ROUND(AVG(CASE WHEN LOWER(TRIM(q.kompetensi)) = 'profesional' THEN j.nilai END), 4) AS skor_profesional, " &
            "    ROUND(AVG(CASE WHEN LOWER(TRIM(q.kompetensi)) = 'kepribadian' THEN j.nilai END), 4) AS skor_kepribadian, " &
            "    ROUND(AVG(CASE WHEN LOWER(TRIM(q.kompetensi)) = 'sosial' THEN j.nilai END), 4) AS skor_sosial, " &
            "    ROUND(AVG(j.nilai), 4) AS nilai_rata_rata " &
            "  FROM edom_jawaban j " &
            "  JOIN edom_pertanyaan q ON q.id = j.pertanyaan_id " &
            "  WHERE q.aktif = 1 " &
            "  GROUP BY j.pengisian_id" &
            ") s ON s.pengisian_id = p.id " &
            "SET " &
            "  p.skor_pedagogik = s.skor_pedagogik, " &
            "  p.skor_profesional = s.skor_profesional, " &
            "  p.skor_kepribadian = s.skor_kepribadian, " &
            "  p.skor_sosial = s.skor_sosial, " &
            "  p.nilai_rata_rata = s.nilai_rata_rata, " &
            "  p.diisi_pada = p.diisi_pada"

        Using cmd As New MySqlCommand(recalcQuery, connection, tx)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Function UrutanKompetensi(kompetensi As String) As Integer
        Dim idx As Integer = Array.IndexOf(DaftarKompetensi, If(kompetensi, "").Trim().ToLowerInvariant())
        Return If(idx < 0, DaftarKompetensi.Length, idx)
    End Function

    Private Function NormalisasiKompetensi(kompetensi As String) As String
        Dim k As String = If(kompetensi, "").Trim().ToLowerInvariant()
        If Not DaftarKompetensi.Contains(k) Then
            Throw New ArgumentException("Pilih salah satu dari 4 kompetensi (pedagogik, profesional, kepribadian, sosial).")
        End If
        Return k
    End Function

    Private Function ValidasiTeksPertanyaan(pertanyaan As String) As String
        Dim teks As String = If(pertanyaan, "") _
            .Replace(vbCrLf, " ") _
            .Replace(vbCr, " ") _
            .Replace(vbLf, " ") _
            .Trim()
        While teks.Contains("  ")
            teks = teks.Replace("  ", " ")
        End While
        If teks.Length = 0 Then
            Throw New ArgumentException("Teks pertanyaan belum diisi.")
        End If
        If teks.Length > 255 Then
            Throw New ArgumentException($"Teks pertanyaan maksimal 255 karakter (sekarang {teks.Length}).")
        End If
        Return teks
    End Function

    Private Function AmbilPertanyaan(connection As MySqlConnection, tx As MySqlTransaction, id As Integer) _
        As (Nomor As Integer, Kompetensi As String, Aktif As Boolean)

        Using cmd As New MySqlCommand("SELECT nomor, kompetensi, aktif FROM edom_pertanyaan WHERE id = @id", connection, tx)
            cmd.Parameters.AddWithValue("@id", id)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                If Not reader.Read() Then
                    Throw New InvalidOperationException("Butir pertanyaan ini sudah tidak ada di database. Muat ulang halaman.")
                End If
                Return (Convert.ToInt32(reader("nomor")),
                        reader.GetString("kompetensi").Trim().ToLowerInvariant(),
                        Convert.ToInt32(reader("aktif")) <> 0)
            End Using
        End Using
    End Function

    Private Function AmbilNomorTerakhir(connection As MySqlConnection, tx As MySqlTransaction) As Integer
        Using cmd As New MySqlCommand("SELECT COALESCE(MAX(nomor), 0) FROM edom_pertanyaan", connection, tx)
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Private Sub CekPertanyaanDuplikat(connection As MySqlConnection, tx As MySqlTransaction, teks As String, kecualiId As Integer?)
        Using cmd As New MySqlCommand(
            "SELECT COUNT(*) FROM edom_pertanyaan WHERE LOWER(TRIM(pertanyaan)) = LOWER(@p) AND id <> @id",
            connection, tx)
            cmd.Parameters.AddWithValue("@p", teks)
            cmd.Parameters.AddWithValue("@id", If(kecualiId, 0))
            If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                Throw New ArgumentException("Pertanyaan dengan teks yang sama sudah ada.")
            End If
        End Using
    End Sub

    ' Setiap kompetensi wajib punya minimal 1 butir aktif; kalau kosong, skornya tidak bisa dihitung
    ' dan Fuzzy Tsukamoto akan menganggap dosen "Belum Ada Nilai".
    Private Sub CekMasihAdaButirAktif(connection As MySqlConnection, tx As MySqlTransaction, kompetensi As String, kecualiId As Integer)
        Using cmd As New MySqlCommand(
            "SELECT COUNT(*) FROM edom_pertanyaan WHERE aktif = 1 AND LOWER(TRIM(kompetensi)) = @k AND id <> @id",
            connection, tx)
            cmd.Parameters.AddWithValue("@k", kompetensi)
            cmd.Parameters.AddWithValue("@id", kecualiId)
            If Convert.ToInt32(cmd.ExecuteScalar()) = 0 Then
                Throw New InvalidOperationException(
                    $"{JudulKompetensi(kompetensi)} minimal harus punya 1 butir aktif, " &
                    "karena skornya dipakai dalam perhitungan Fuzzy Tsukamoto.")
            End If
        End Using
    End Sub

    ' Nomor dirapikan jadi 1..N: butir aktif dulu (dikelompokkan per kompetensi A-D), lalu butir nonaktif.
    ' Dengan begitu formulir mahasiswa selalu bernomor urut tanpa loncat dan tanpa judul kompetensi ganda.
    ' Kalau urutannya sudah benar, tidak ada yang diubah.
    Private Sub UrutkanUlangNomorPertanyaan(connection As MySqlConnection, tx As MySqlTransaction)
        Dim daftar As New List(Of (Id As Integer, Nomor As Integer, Kompetensi As String, Aktif As Boolean))

        Using cmd As New MySqlCommand("SELECT id, nomor, kompetensi, aktif FROM edom_pertanyaan", connection, tx)
            Using reader As MySqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    daftar.Add((Convert.ToInt32(reader("id")),
                                Convert.ToInt32(reader("nomor")),
                                reader.GetString("kompetensi"),
                                Convert.ToInt32(reader("aktif")) <> 0))
                End While
            End Using
        End Using

        Dim urut = daftar.
            OrderByDescending(Function(q) q.Aktif).
            ThenBy(Function(q) UrutanKompetensi(q.Kompetensi)).
            ThenBy(Function(q) q.Nomor).
            ToList()

        Dim sudahRapi As Boolean = True
        For i As Integer = 0 To urut.Count - 1
            If urut(i).Nomor <> i + 1 Then
                sudahRapi = False
                Exit For
            End If
        Next
        If sudahRapi Then Return

        ' Dibuat negatif dulu supaya tidak bentrok dengan UNIQUE KEY nomor saat diisi ulang.
        Using cmd As New MySqlCommand("UPDATE edom_pertanyaan SET nomor = -nomor WHERE nomor > 0", connection, tx)
            cmd.ExecuteNonQuery()
        End Using

        Using cmd As New MySqlCommand("UPDATE edom_pertanyaan SET nomor = @n WHERE id = @id", connection, tx)
            cmd.Parameters.Add("@n", MySqlDbType.Int32)
            cmd.Parameters.Add("@id", MySqlDbType.Int32)
            For i As Integer = 0 To urut.Count - 1
                cmd.Parameters("@n").Value = i + 1
                cmd.Parameters("@id").Value = urut(i).Id
                cmd.ExecuteNonQuery()
            Next
        End Using
    End Sub

    ' ---------- Helpers ----------

    Private Sub Execute(query As String, ParamArray parameters() As (Name As String, Value As Object))
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            EnsureSchema(connection)

            Using command As New MySqlCommand(query, connection)
                For Each p In parameters
                    command.Parameters.AddWithValue(p.Name, p.Value)
                Next

                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Function NullIfEmpty(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If

        Return value.Trim()
    End Function

End Module

Public Class UserProfilItem
    Public Property Username As String
    Public Property Nama As String
    Public Property Kelas As String
    Public Property Role As String
End Class

Public Class ProgresMataKuliah
    Public Property Id As Integer
    Public Property Nama As String
    Public Property Prodi As String
    Public Property Kelas As String
    Public Property Dosen As String
    Public Property Sudah As Integer
    Public Property TotalMahasiswaKelas As Integer
End Class

Public Class ProgresProdiSummary
    Public Property TotalMahasiswa As Integer
    Public Property MahasiswaSelesai As Integer
End Class

Public Class RingkasanProgres
    Public Property TotalMahasiswa As Integer
    Public Property MahasiswaSelesai As Integer
    Public Property PerProdi As New Dictionary(Of String, ProgresProdiSummary)(StringComparer.OrdinalIgnoreCase)
    Public Property PerMataKuliah As New List(Of ProgresMataKuliah)
End Class

Public Class RekapSkorDosenItem
    Public Property DosenId As Integer
    Public Property DosenNama As String
    Public Property DosenNidn As String
    Public Property ProdiList As String
    Public Property JumlahKelas As Integer
    Public Property TotalMahasiswa As Integer
    Public Property SudahMengisi As Integer
    Public Property SkorPedagogik As Double
    Public Property SkorProfesional As Double
    Public Property SkorKepribadian As Double
    Public Property SkorSosial As Double
    Public Property RataRataSkor As Double
    Public Property NilaiFuzzy As Double
    Public Property PredikatFuzzy As String = "Belum Ada Nilai"
End Class

Public Class AkunAdminItem
    Public Property Id As Integer
    Public Property Username As String
    Public Property Nama As String
    Public Property Role As String
    Public Property Kelas As String
    Public Property DosenId As Integer?
    Public Property DosenNama As String
End Class

Public Class DosenItem
    Public Property Id As Integer
    Public Property Nidn As String
    Public Property Nama As String

    Public Overrides Function ToString() As String
        Return If(String.IsNullOrWhiteSpace(Nidn), Nama, $"{Nama} ({Nidn})")
    End Function
End Class

Public Class PeriodeOption
    Public ReadOnly Property Kode As String
    Public ReadOnly Property Label As String

    Public Sub New(kode As String, label As String)
        Me.Kode = If(kode, "").Trim()
        Me.Label = If(label, "")
    End Sub

    Public Overrides Function ToString() As String
        Return Label
    End Function
End Class

Public Class MataKuliahItem
    Public Property Id As Integer
    Public Property Nama As String
    Public Property Prodi As String
    Public Property Kelas As String
    Public Property Periode As String = DatabaseHelper.PeriodeGanjilDefault
    Public Property Ruang As String
    Public Property DosenId As Integer
    Public Property DosenNama As String

    Public Overrides Function ToString() As String
        Return If(String.IsNullOrWhiteSpace(Kelas), Nama, $"{Nama} ({Kelas})")
    End Function
End Class

Public Class DosenMkStatistik
    Public Property Id As Integer
    Public Property Nama As String
    Public Property Kelas As String
    Public Property Ruang As String
    Public Property TotalMahasiswa As Integer
    Public Property Sudah As Integer
    Public Property Belum As Integer
    Public Property Persentase As Double
    Public Property RataRataSkor As Double
    Public Property Status As String
End Class

Public Class EdomFeedbackItem
    Public Property Id As Integer
    Public Property Username As String
    Public Property Kelas As String
    Public Property MataKuliah As String
    Public Property DiisiPada As DateTime
    Public Property NilaiRataRata As Double
    Public Property SkorPedagogik As Double
    Public Property SkorProfesional As Double
    Public Property SkorKepribadian As Double
    Public Property SkorSosial As Double
    Public Property Saran As String
End Class

Public Class FuzzyInputKompetensi
    Public Property Nama As String
    Public Property Skor As Double
    Public Property MuKurang As Double
    Public Property MuCukup As Double
    Public Property MuBaik As Double
End Class

Public Class FuzzyAturanAktif
    Public Property Nomor As Integer
    Public Property KondisiSingkat As String
    Public Property KondisiLengkap As String
    Public Property Kesimpulan As String
    Public Property Alpha As Double
    Public Property Z As Double
End Class

Public Class FuzzyTsukamotoDetail
    Public Property HasData As Boolean
    Public Property Inputs As New List(Of FuzzyInputKompetensi)
    Public Property AturanAktif As New List(Of FuzzyAturanAktif)
    Public Property TotalAlpha As Double
    Public Property TotalAlphaZ As Double
    Public Property NilaiZ As Double
    Public Property Predikat As String = "Belum Ada Nilai"
End Class

Public Class DosenEdomStatistik
    Public Property TotalMahasiswa As Integer
    Public Property JumlahMahasiswaUnik As Integer
    Public Property SudahMengisi As Integer
    Public Property BelumMengisi As Integer
    Public Property Persentase As Double
    Public Property RataRataSkor As Double
    Public Property SkorPedagogik As Double
    Public Property SkorProfesional As Double
    Public Property SkorKepribadian As Double
    Public Property SkorSosial As Double
    Public Property NilaiFuzzy As Double
    Public Property PredikatFuzzy As String = "Belum Ada Nilai"
    Public Property DetailFuzzy As New FuzzyTsukamotoDetail
    Public Property PerMataKuliah As New List(Of DosenMkStatistik)
    Public Property DaftarFeedback As New List(Of EdomFeedbackItem)
End Class

Public Class PertanyaanEdomItem
    Public Property Id As Integer
    Public Property Nomor As Integer
    Public Property Kompetensi As String
    Public Property Pertanyaan As String
End Class

Public Class PertanyaanAdminItem
    Public Property Id As Integer
    Public Property Nomor As Integer
    Public Property Kompetensi As String
    Public Property Pertanyaan As String
    Public Property Aktif As Boolean
    Public Property JumlahJawaban As Integer
End Class

Public Class RataRataButirItem
    Public Property PertanyaanId As Integer
    Public Property Nomor As Integer
    Public Property Kompetensi As String
    Public Property Pertanyaan As String
    Public Property Responden As Integer
    Public Property RataRata As Double
End Class

Public Class EdomMahasiswaItem
    Public Property DosenId As Integer
    Public Property DosenNama As String
    Public Property DosenNidn As String
    Public Property MataKuliahId As Integer?
    Public Property MataKuliahNama As String
    Public Property Ruang As String
    Public Property SudahDievaluasi As Boolean
    Public Property NilaiRataRata As Double
    Public Property SkorPedagogik As Double
    Public Property SkorProfesional As Double
    Public Property SkorKepribadian As Double
    Public Property SkorSosial As Double
    Public Property DiisiPada As DateTime?
    Public Property Saran As String
End Class