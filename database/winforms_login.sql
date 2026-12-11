-- Database schema untuk project WinFormsApp1 (MySQL / MariaDB)
-- Jalankan file ini melalui Laragon / phpMyAdmin / MySQL CLI.
-- Catatan: Jika file ini dibuka di tab Visual Studio, tutup tab .sql atau ubah
-- filter Error List dari "Build + IntelliSense" ke "Build Only" karena editor
-- bawaan Visual Studio memeriksa file .sql menggunakan dialek SQL Server (T-SQL), bukan MySQL.

CREATE DATABASE IF NOT EXISTS winforms_login
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE winforms_login;

-- 1. Tabel Dosen
CREATE TABLE IF NOT EXISTS dosen (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    nidn VARCHAR(30) NULL,
    nama VARCHAR(100) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_dosen_nidn (nidn)
) ENGINE=InnoDB;

ALTER TABLE dosen MODIFY COLUMN nidn VARCHAR(30) NULL;

-- 2. Tabel Users (Mendukung role mahasiswa, admin, dosen, nama lengkap, dan kelas)
CREATE TABLE IF NOT EXISTS users (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    username VARCHAR(50) NOT NULL,
    nama VARCHAR(100) NULL,
    password VARCHAR(255) NOT NULL,
    role ENUM('mahasiswa', 'admin', 'dosen') NOT NULL DEFAULT 'mahasiswa',
    kelas VARCHAR(30) NULL,
    dosen_id INT UNSIGNED NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_users_username (username),
    KEY idx_users_dosen_id (dosen_id),
    CONSTRAINT fk_users_dosen
        FOREIGN KEY (dosen_id) REFERENCES dosen (id)
        ON UPDATE CASCADE
        ON DELETE SET NULL
) ENGINE=InnoDB;

-- 3. Tabel Mata Kuliah
CREATE TABLE IF NOT EXISTS mata_kuliah (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    nama VARCHAR(120) NOT NULL,
    prodi VARCHAR(10) NULL DEFAULT NULL,
    kelas VARCHAR(30) NULL DEFAULT NULL,
    periode VARCHAR(30) NOT NULL DEFAULT '2026/2027 Ganjil',
    ruang VARCHAR(20) NULL,
    dosen_id INT UNSIGNED NOT NULL,
    PRIMARY KEY (id),
    KEY idx_mata_kuliah_dosen_id (dosen_id),
    CONSTRAINT fk_mata_kuliah_dosen
        FOREIGN KEY (dosen_id) REFERENCES dosen (id)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- Pastikan kolom periode tersedia bila database lama sudah memiliki tabel mata_kuliah
SET @col_periode_exists := (
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'mata_kuliah'
      AND COLUMN_NAME = 'periode'
);
SET @sql_add_periode := IF(
    @col_periode_exists = 0,
    'ALTER TABLE mata_kuliah ADD COLUMN periode VARCHAR(30) NOT NULL DEFAULT ''2026/2027 Ganjil'' AFTER kelas',
    'SELECT 1'
);
PREPARE stmt_add_periode FROM @sql_add_periode;
EXECUTE stmt_add_periode;
DEALLOCATE PREPARE stmt_add_periode;
UPDATE mata_kuliah SET periode = '2026/2027 Ganjil' WHERE periode IS NULL OR TRIM(periode) = '';

-- 4. Tabel Hasil Pengisian EDOM
CREATE TABLE IF NOT EXISTS edom_pengisian (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    username VARCHAR(50) NOT NULL,
    mata_kuliah_id INT UNSIGNED NOT NULL,
    skor_pedagogik DECIMAL(3,2) NULL DEFAULT 4.50,
    skor_profesional DECIMAL(3,2) NULL DEFAULT 4.50,
    skor_kepribadian DECIMAL(3,2) NULL DEFAULT 4.50,
    skor_sosial DECIMAL(3,2) NULL DEFAULT 4.50,
    nilai_rata_rata DECIMAL(3,2) NULL DEFAULT 4.50,
    saran TEXT NULL,
    diisi_pada TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_pengisian (username, mata_kuliah_id),
    KEY idx_pengisian_mata_kuliah_id (mata_kuliah_id),
    CONSTRAINT fk_pengisian_mata_kuliah
        FOREIGN KEY (mata_kuliah_id) REFERENCES mata_kuliah (id)
        ON UPDATE CASCADE
        ON DELETE CASCADE
) ENGINE=InnoDB;

-- 5. Tabel Butir Pertanyaan EDOM (INSTRUMEN EDOM 2023, skala 1-5)
CREATE TABLE IF NOT EXISTS edom_pertanyaan (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    nomor INT NOT NULL,
    kompetensi VARCHAR(20) NOT NULL COMMENT 'pedagogik | profesional | kepribadian | sosial',
    pertanyaan VARCHAR(255) NOT NULL,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    UNIQUE KEY uq_pertanyaan_nomor (nomor)
) ENGINE=InnoDB;

-- 6. Tabel Jawaban per Butir
CREATE TABLE IF NOT EXISTS edom_jawaban (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    pengisian_id INT UNSIGNED NOT NULL,
    pertanyaan_id INT UNSIGNED NOT NULL,
    nilai TINYINT NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_jawaban (pengisian_id, pertanyaan_id),
    KEY idx_jawaban_pertanyaan_id (pertanyaan_id),
    CONSTRAINT fk_jawaban_pengisian
        FOREIGN KEY (pengisian_id) REFERENCES edom_pengisian (id)
        ON DELETE CASCADE,
    CONSTRAINT fk_jawaban_pertanyaan
        FOREIGN KEY (pertanyaan_id) REFERENCES edom_pertanyaan (id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================================
-- NORMALISASI & PEMBERSIHAN DATA LAMA / DUPLIKAT
-- ============================================================================
UPDATE dosen SET nama = 'Asep Taufik Muharram' WHERE LOWER(TRIM(nama)) IN ('asep taufik, m.kom.', 'asep taufik');
UPDATE dosen SET nama = 'Risna Sari' WHERE LOWER(TRIM(nama)) = 'risna sari, m.kom.';
UPDATE dosen SET nama = TRIM(nama);

UPDATE mata_kuliah
SET nama = TRIM(SUBSTRING_INDEX(nama, ' - ', -1)), prodi = 'TI'
WHERE nama LIKE 'TIK3__ - %';

UPDATE mata_kuliah
SET nama = TRIM(nama), kelas = TRIM(kelas)
WHERE kelas IS NOT NULL;

-- Hapus data dummy lama yang bukan bagian jadwal resmi
UPDATE users
SET dosen_id = NULL
WHERE dosen_id IN (
    SELECT id FROM dosen
    WHERE nama IN ('Bagus Wijaya, M.Kom.', 'Bagus Wijaya', 'Dr. Hendra Pratama, M.T.', 'Hendra Pratama')
);

DELETE FROM mata_kuliah
WHERE dosen_id IN (
    SELECT id FROM dosen
    WHERE nama IN ('Bagus Wijaya, M.Kom.', 'Bagus Wijaya', 'Dr. Hendra Pratama, M.T.', 'Hendra Pratama')
);

DELETE FROM dosen
WHERE nama IN ('Bagus Wijaya, M.Kom.', 'Bagus Wijaya', 'Dr. Hendra Pratama, M.T.', 'Hendra Pratama');

DELETE FROM mata_kuliah
WHERE nama IN ('Workshop Aplikasi Enterprise', 'Administrasi Basis Data', 'Analisis Sistem');

DELETE FROM mata_kuliah
WHERE nama IN ('Pemrograman Berorientasi Objek', 'Rekayasa Perangkat Lunak') AND kelas LIKE 'TI%';

-- Gabungkan baris dosen yang namanya duplikat ke satu ID kanonik
UPDATE users
SET dosen_id = (
    SELECT keep_id FROM (
        SELECT d2.id AS dup_id, MIN(d1.id) AS keep_id
        FROM dosen d1
        INNER JOIN dosen d2 ON LOWER(TRIM(d1.nama)) = LOWER(TRIM(d2.nama))
        GROUP BY d2.id
    ) AS map_dosen
    WHERE map_dosen.dup_id = users.dosen_id
)
WHERE dosen_id IS NOT NULL;

UPDATE mata_kuliah
SET dosen_id = (
    SELECT keep_id FROM (
        SELECT d2.id AS dup_id, MIN(d1.id) AS keep_id
        FROM dosen d1
        INNER JOIN dosen d2 ON LOWER(TRIM(d1.nama)) = LOWER(TRIM(d2.nama))
        GROUP BY d2.id
    ) AS map_dosen
    WHERE map_dosen.dup_id = mata_kuliah.dosen_id
);

DELETE FROM dosen
WHERE id NOT IN (
    SELECT keep_id FROM (
        SELECT MIN(id) AS keep_id
        FROM dosen
        GROUP BY LOWER(TRIM(nama))
    ) AS canonical_dosen
);

-- ============================================================================
-- DATA DOSEN JTK (TI, TMD, TMJ, RKS) - 2026/2027 Ganjil (Tanpa membuat akun baru)
-- ============================================================================
INSERT INTO dosen (nidn, nama)
SELECT s.nidn, s.nama
FROM (
    SELECT '198410232014041001' AS nidn, 'Hata Maulana' AS nama
    UNION ALL SELECT '198010272023212008', 'Euis Oktavianti'
    UNION ALL SELECT '198411292020121002', 'Bambang Warsuta'
    UNION ALL SELECT '198605222023212032', 'Susana Dwi Yulianti'
    UNION ALL SELECT '198701072022032004', 'Mira Rosalina'
    UNION ALL SELECT '199408202022031009', 'Iik Muhamad Malik Matin'
    UNION ALL SELECT '199201302019032018', 'Rizki Elisa Nalawati'
    UNION ALL SELECT '197509152003122003', 'Maria Agustin'
    UNION ALL SELECT '197908032003122003', 'Anita Hidayati'
    UNION ALL SELECT '198111162005012004', 'Dewi Yanti Liliana'
    UNION ALL SELECT '197904282005012002', 'Mera Kartika Delimayanti'
    UNION ALL SELECT '198502272015042001', 'Risna Sari'
    UNION ALL SELECT '198606072019031011', 'Anggi Mardiyono'
    UNION ALL SELECT '198410282019031005', 'Asep Taufik Muharram'
    UNION ALL SELECT '198807122018032001', 'Iklima Ermis Ismail'
    UNION ALL SELECT '198709122022032005', 'Ayres Pradiptyas'
    UNION ALL SELECT '199209092025061007', 'Mauli Denil'
    UNION ALL SELECT '198909092025061002', 'Fajar Septian'
    UNION ALL SELECT '199708172025061006', 'Chairul Fikri'
    UNION ALL SELECT '197910062003122001', 'Prihatin Oktivasari'
    UNION ALL SELECT '198112012015041001', 'Defiana Arnaldy'
    UNION ALL SELECT '198910112018032002', 'Ayu Rosyida Zain'
    UNION ALL SELECT '198703132019031012', 'Indra Hermawan'
    UNION ALL SELECT '199109262019031012', 'Asep Kurniawan'
    UNION ALL SELECT '198501292010121003', 'Ariawan Andi Suhandana'
    UNION ALL SELECT '198211282024211009', 'Chandra Wirawan'
    UNION ALL SELECT '199106202025062002', 'Dwi Ermawati'
    UNION ALL SELECT '199206052022032008', 'Ratna Widya Iswara'
    UNION ALL SELECT '199403102022032016', 'Dinda Kadarwati'
    UNION ALL SELECT '197605302008121002', 'Iwan Sonjaya'
    UNION ALL SELECT '199303022019032022', 'Noorlela Marcheta'
    UNION ALL SELECT '199007252020122012', 'Ade Rahma Yuly'
    UNION ALL SELECT '199110042019032024', 'Malisa Huzaifa'
    UNION ALL SELECT '197011061998021001', 'Yoyok Sabar Waluyo'
    UNION ALL SELECT '198905102022032006', 'Fitria Nugrahani'
    UNION ALL SELECT '199302012022032010', 'Sinantya Feranti Anindya'
    UNION ALL SELECT '9202017012019840513', 'Fachroni Arbi Murad'
    UNION ALL SELECT '199108142025061008', 'Andika Riyadi Jasril'
    UNION ALL SELECT '520000000000000588', 'Agus Setiawan'
    UNION ALL SELECT '520000000000000226', 'Muhammad Abdul Hadi'
    UNION ALL SELECT '520000000000000676', 'Aryajaya Alamsyah'
    UNION ALL SELECT '520000000000000658', 'Asep Erlan Maulana'
    UNION ALL SELECT '520000000000000745', 'Budiarto'
    UNION ALL SELECT '520000000000000021', 'Feri Fahrianto'
    UNION ALL SELECT '520000000000000746', 'Ikbal Maulana'
    UNION ALL SELECT '520000000000000302', 'Indah Sari Mukarrahmah'
    UNION ALL SELECT '520000000000000233', 'Mahbubul Wathoni'
    UNION ALL SELECT '520000000000000771', 'Oscar Rachman'
    UNION ALL SELECT '520000000000000696', 'Rahmatia Ayu Widyaningrum'
    UNION ALL SELECT '59152016040119890406', 'Syamsi Dwi Cahya'
    UNION ALL SELECT NULL, 'Kusnar Budi Handaka'
    UNION ALL SELECT NULL, 'Ali'
    UNION ALL SELECT NULL, 'Ismah'
    UNION ALL SELECT NULL, 'Adi Arman'
    UNION ALL SELECT NULL, 'Dicky Kurniawan'
    UNION ALL SELECT NULL, 'Hidayat'
    UNION ALL SELECT NULL, 'Ibnu Mulyana'
    UNION ALL SELECT NULL, 'Melisa'
    UNION ALL SELECT NULL, 'Nur Fauzi'
    UNION ALL SELECT NULL, 'Yogi Widiawati'
    UNION ALL SELECT NULL, 'Yulianto Hadiprawiro'
) AS s
WHERE NOT EXISTS (
    SELECT 1 FROM dosen d
    WHERE LOWER(TRIM(d.nama)) = LOWER(TRIM(s.nama))
       OR (s.nidn IS NOT NULL AND d.nidn = s.nidn)
);

-- Lengkapi NIP/NIDN pada baris dosen lama yang sebelumnya masih NULL atau dummy
UPDATE dosen SET nidn = '198606072019031011' WHERE LOWER(TRIM(nama)) = 'anggi mardiyono';
UPDATE dosen SET nidn = '197908032003122003' WHERE LOWER(TRIM(nama)) = 'anita hidayati';
UPDATE dosen SET nidn = '198410282019031005' WHERE LOWER(TRIM(nama)) = 'asep taufik muharram';
UPDATE dosen SET nidn = '198411292020121002' WHERE LOWER(TRIM(nama)) = 'bambang warsuta';
UPDATE dosen SET nidn = '199708172025061006' WHERE LOWER(TRIM(nama)) = 'chairul fikri';
UPDATE dosen SET nidn = '198112012015041001' WHERE LOWER(TRIM(nama)) = 'defiana arnaldy';
UPDATE dosen SET nidn = '198909092025061002' WHERE LOWER(TRIM(nama)) = 'fajar septian';
UPDATE dosen SET nidn = '197605302008121002' WHERE LOWER(TRIM(nama)) = 'iwan sonjaya';
UPDATE dosen SET nidn = '198502272015042001' WHERE LOWER(TRIM(nama)) = 'risna sari';
UPDATE dosen SET nidn = '199201302019032018' WHERE LOWER(TRIM(nama)) = 'rizki elisa nalawati';

-- ============================================================================
-- DATA MATA KULIAH & KELAS (TI, TMD, TMJ, RKS) - 2026/2027 Ganjil
-- ============================================================================
INSERT INTO mata_kuliah (nama, prodi, kelas, ruang, dosen_id)
SELECT s.nama, s.prodi, s.kelas, NULL, d.id
FROM (
    -- Hata Maulana
    SELECT 'Hata Maulana' AS dosen_nama, 'TMD' AS prodi, 'Matematika Diskrit' AS nama, 'TMD-CCIT 1A' AS kelas
    UNION ALL SELECT 'Hata Maulana', 'TMD', 'Matematika Diskrit', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Hata Maulana', 'TMD', 'Sistem Operasi', 'TMD 3A'
    UNION ALL SELECT 'Hata Maulana', 'TMD', 'Sistem Operasi', 'TMD 3B'
    UNION ALL SELECT 'Hata Maulana', 'TMD', 'Sistem Operasi', 'TMD-CCIT 3A'
    UNION ALL SELECT 'Hata Maulana', 'TMD', 'Produksi', 'TMD 5A'
    -- Euis Oktavianti
    UNION ALL SELECT 'Euis Oktavianti', 'TI', 'Matematika Diskrit', 'TI 1A'
    UNION ALL SELECT 'Euis Oktavianti', 'TI', 'Metode Numerik', 'TI 3A'
    UNION ALL SELECT 'Euis Oktavianti', 'TI', 'Metode Numerik', 'TI 3B'
    UNION ALL SELECT 'Euis Oktavianti', 'TI', 'Metode Numerik', 'TI-CCIT 3A'
    UNION ALL SELECT 'Euis Oktavianti', 'TI', 'Requirement Engineering', 'TI 5C'
    UNION ALL SELECT 'Euis Oktavianti', 'TI', 'Komunikasi Profesional', 'TI-CCIT 5A'
    -- Bambang Warsuta
    UNION ALL SELECT 'Bambang Warsuta', 'TI', 'Manajemen Proyek TIK', 'TI 3A'
    UNION ALL SELECT 'Bambang Warsuta', 'TI', 'Manajemen Proyek TIK', 'TI 3C'
    UNION ALL SELECT 'Bambang Warsuta', 'TI', 'Desain UI/UX', 'TI-CCIT 3A'
    UNION ALL SELECT 'Bambang Warsuta', 'TI', 'Dokumentasi Sistem', 'TI 5B'
    UNION ALL SELECT 'Bambang Warsuta', 'TI', 'Dokumentasi Sistem', 'TI 5C'
    UNION ALL SELECT 'Bambang Warsuta', 'TI', 'Etika Profesional', 'TI-CCIT 5A'
    UNION ALL SELECT 'Bambang Warsuta', 'TMD', 'Hukum dan Etika', 'TMD 3A'
    -- Susana Dwi Yulianti
    UNION ALL SELECT 'Susana Dwi Yulianti', 'TMJ', 'Matematika Diskrit', 'TMJ-CCIT 1A'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'TMJ', 'Rekayasa Perangkat Lunak', 'TMJ 3B'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'TMJ', 'Pemrograman web (Front, Back End)', 'TMJ 3C'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'TMJ', 'Pemrograman web (Front, Back End)', 'TMJ-CCIT 3A'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'TMJ', 'Etika Profesional', 'TMJ 5A'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'TMJ', 'Etika Profesional', 'TMJ 5B'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'RKS', 'Matematika Diskrit', 'RKS 1A'
    UNION ALL SELECT 'Susana Dwi Yulianti', 'RKS', 'Matematika Diskrit', 'RKS 1B'
    -- Mira Rosalina
    UNION ALL SELECT 'Mira Rosalina', 'TMD', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Mira Rosalina', 'TMD', 'Pemodelan 3D', 'TMD 3A'
    UNION ALL SELECT 'Mira Rosalina', 'TMD', 'Pengujian dan Evaluasi', 'TMD 5A'
    UNION ALL SELECT 'Mira Rosalina', 'TMD', 'Pasca Produksi', 'TMD 5C'
    UNION ALL SELECT 'Mira Rosalina', 'TMD', 'Pasca Produksi', 'TMD-CCIT 5A'
    -- Iik Muhamad Malik Matin
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'TMJ', 'Infrastruktur Jaringan/ perutean dan penyambungan', 'TMJ 3A'
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'TMJ', 'Infrastruktur Jaringan/ perutean dan penyambungan', 'TMJ 3B'
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'TMJ', 'Infrastruktur Jaringan/ perutean dan penyambungan', 'TMJ 3C'
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'TMJ', 'Infrastruktur Jaringan/ perutean dan penyambungan', 'TMJ-CCIT 3A'
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'TMJ', 'Pemodelan Jaringan', 'TMJ 5A'
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'TMJ', 'Pemodelan Jaringan', 'TMJ-CCIT 5A'
    UNION ALL SELECT 'Iik Muhamad Malik Matin', 'RKS', 'Pengantar Teknologi Informasi dan Komunikasi', 'RKS 1A'
    -- Rizki Elisa Nalawati
    UNION ALL SELECT 'Rizki Elisa Nalawati', 'TI', 'Matematika Diskrit', 'TI-MSU 1A'
    UNION ALL SELECT 'Rizki Elisa Nalawati', 'TI', 'Kecerdasan Buatan', 'TI 3B'
    UNION ALL SELECT 'Rizki Elisa Nalawati', 'TI', 'Kecerdasan Buatan', 'TI 3C'
    UNION ALL SELECT 'Rizki Elisa Nalawati', 'TI', 'Kecerdasan Buatan', 'TI-CCIT 3A'
    UNION ALL SELECT 'Rizki Elisa Nalawati', 'TI', 'Pemodelan Sistem', 'TI 5A'
    UNION ALL SELECT 'Rizki Elisa Nalawati', 'TI', 'Pemodelan Sistem', 'TI 5C'
    -- Maria Agustin
    UNION ALL SELECT 'Maria Agustin', 'TI', 'Matematika Diskrit', 'TI-CCIT 1A'
    UNION ALL SELECT 'Maria Agustin', 'TMJ', 'Rekayasa Perangkat Lunak', 'TMJ 3A'
    UNION ALL SELECT 'Maria Agustin', 'TMJ', 'Rekayasa Perangkat Lunak', 'TMJ 3C'
    UNION ALL SELECT 'Maria Agustin', 'TMJ', 'Etika Profesional', 'TMJ 5C'
    UNION ALL SELECT 'Maria Agustin', 'TMJ', 'Etika Profesional', 'TMJ-CCIT 5A'
    -- Anita Hidayati
    UNION ALL SELECT 'Anita Hidayati', 'TI', 'Analisis dan Desain Sistem Informasi', 'TI 3A'
    UNION ALL SELECT 'Anita Hidayati', 'TI', 'Analisis dan Desain Sistem Informasi', 'TI 3B'
    UNION ALL SELECT 'Anita Hidayati', 'TI', 'Analisis dan Desain Sistem Informasi', 'TI 3C'
    UNION ALL SELECT 'Anita Hidayati', 'TI', 'Requirement Engineering', 'TI 5A'
    UNION ALL SELECT 'Anita Hidayati', 'TI', 'Requirement Engineering', 'TI 5B'
    UNION ALL SELECT 'Anita Hidayati', 'TI', 'Requirement Engineering', 'TI-CCIT 5A'
    UNION ALL SELECT 'Anita Hidayati', 'TMJ', 'Rekayasa Perangkat Lunak', 'TMJ-CCIT 3A'
    -- Dewi Yanti Liliana
    UNION ALL SELECT 'Dewi Yanti Liliana', 'TI', 'Algoritma & Pemrograman', 'TI-LZPU 1A'
    UNION ALL SELECT 'Dewi Yanti Liliana', 'TI', 'Kecerdasan Buatan', 'TI 3A'
    UNION ALL SELECT 'Dewi Yanti Liliana', 'TI', 'Perencanaan Sistem', 'TI 5A'
    UNION ALL SELECT 'Dewi Yanti Liliana', 'TI', 'Perencanaan Sistem', 'TI 5C'
    UNION ALL SELECT 'Dewi Yanti Liliana', 'TMJ', 'Algoritma dan Pemrograman', 'TMJ 1B'
    -- Mera Kartika Delimayanti
    UNION ALL SELECT 'Mera Kartika Delimayanti', 'TI', 'Matematika Diskrit', 'TI-CCIT 1B'
    UNION ALL SELECT 'Mera Kartika Delimayanti', 'TI', 'Pemodelan Sistem', 'TI 5B'
    UNION ALL SELECT 'Mera Kartika Delimayanti', 'TI', 'Pemodelan Sistem', 'TI-CCIT 5A'
    -- Risna Sari
    UNION ALL SELECT 'Risna Sari', 'TI', 'Pemrograman Basis Data', 'TI 3A'
    UNION ALL SELECT 'Risna Sari', 'TI', 'Pemrograman Basis Data', 'TI 3B'
    UNION ALL SELECT 'Risna Sari', 'TI', 'Pemrograman Basis Data', 'TI 3C'
    UNION ALL SELECT 'Risna Sari', 'TI', 'Analisis dan Desain Sistem Informasi', 'TI-CCIT 3A'
    UNION ALL SELECT 'Risna Sari', 'TI', 'Perencanaan Sistem', 'TI 5B'
    UNION ALL SELECT 'Risna Sari', 'TI', 'Perencanaan Sistem', 'TI 5C'
    UNION ALL SELECT 'Risna Sari', 'TI', 'Perencanaan Sistem', 'TI-CCIT 5A'
    -- Anggi Mardiyono
    UNION ALL SELECT 'Anggi Mardiyono', 'TI', 'Sistem Operasi', 'TI 1A'
    UNION ALL SELECT 'Anggi Mardiyono', 'TI', 'Sistem Operasi', 'TI-LZPU 1A'
    UNION ALL SELECT 'Anggi Mardiyono', 'TI', 'Grafika Komputer', 'TI 3C'
    UNION ALL SELECT 'Anggi Mardiyono', 'TI', 'Implementasi Sistem', 'TI 5A'
    UNION ALL SELECT 'Anggi Mardiyono', 'TI', 'Implementasi Sistem', 'TI 5B'
    UNION ALL SELECT 'Anggi Mardiyono', 'TMD', 'Sistem Operasi', 'TMD 3C'
    UNION ALL SELECT 'Anggi Mardiyono', 'TMJ', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMJ 1B'
    -- Asep Taufik Muharram
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Organisasi & Arsitektur Komputer', 'TI 1A'
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Organisasi & Arsitektur Komputer', 'TI 1B'
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Organisasi & Arsitektur Komputer', 'TI-MSU 1A'
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Desain UI/UX', 'TI 3B'
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Pemrograman Web Lanjut', 'TI 3C'
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Implementasi Sistem', 'TI 5C'
    UNION ALL SELECT 'Asep Taufik Muharram', 'TI', 'Implementasi Sistem', 'TI-CCIT 5A'
    -- Iklima Ermis Ismail
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TI', 'Algoritma & Pemrograman', 'TI 1B'
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TI', 'Algoritma & Pemrograman', 'TI 1C'
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TI', 'Algoritma & Pemrograman', 'TI-MSU 1A'
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TI', 'Dokumentasi Sistem', 'TI 5A'
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TI', 'Dokumentasi Sistem', 'TI-CCIT 5A'
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TMD', 'Matematika Diskrit', 'TMD 1C'
    UNION ALL SELECT 'Iklima Ermis Ismail', 'TMJ', 'Algoritma dan Pemrograman', 'TMJ 1A'
    -- Ayres Pradiptyas
    UNION ALL SELECT 'Ayres Pradiptyas', 'TI', 'Pancasila', 'TI 1A'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TI', 'Pancasila', 'TI-CCIT 1A'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TI', 'Pancasila', 'TI-CCIT 1B'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TI', 'Pancasila', 'TI-MSU 1A'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TI', 'Etika Profesional', 'TI 5B'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TI', 'Komunikasi Profesional', 'TI 5C'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TMD', 'Pancasila', 'TMD 1A'
    UNION ALL SELECT 'Ayres Pradiptyas', 'TMD', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMD 1B'
    -- Mauli Denil
    UNION ALL SELECT 'Mauli Denil', 'TI', 'Bahasa Inggris untuk TIK', 'TI 1A'
    UNION ALL SELECT 'Mauli Denil', 'TI', 'Bahasa Inggris untuk TIK', 'TI 1C'
    UNION ALL SELECT 'Mauli Denil', 'TI', 'Bahasa Inggris untuk TIK', 'TI-CCIT 1A'
    UNION ALL SELECT 'Mauli Denil', 'TI', 'Bahasa Inggris untuk TIK', 'TI-CCIT 1B'
    UNION ALL SELECT 'Mauli Denil', 'TI', 'Komunikasi Profesional', 'TI 5A'
    UNION ALL SELECT 'Mauli Denil', 'TI', 'Komunikasi Profesional', 'TI 5B'
    UNION ALL SELECT 'Mauli Denil', 'TMD', 'Bahasa Inggris untuk TIK', 'TMD 1B'
    -- Fajar Septian
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Organisasi & Arsitektur Komputer', 'TI-LZPU 1A'
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Grafika Komputer', 'TI 3A'
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Grafika Komputer', 'TI 3B'
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Metode Numerik', 'TI 3C'
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Grafika Komputer', 'TI-CCIT 3A'
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Etika Profesional', 'TI 5A'
    UNION ALL SELECT 'Fajar Septian', 'TI', 'Etika Profesional', 'TI 5C'
    UNION ALL SELECT 'Fajar Septian', 'TMD', 'Algoritma dan Pemrograman', 'TMD 1B'
    UNION ALL SELECT 'Fajar Septian', 'TMD', 'Algoritma dan Pemrograman', 'TMD 1C'
    -- Chairul Fikri
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Matematika Diskrit', 'TI 1B'
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Organisasi & Arsitektur Komputer', 'TI 1C'
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Sistem Operasi', 'TI-MSU 1A'
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Pemrograman Visual', 'TI 3A'
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Pemrograman Visual', 'TI 3B'
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Pemrograman Visual', 'TI 3C'
    UNION ALL SELECT 'Chairul Fikri', 'TI', 'Pemrograman Visual', 'TI-CCIT 3A'
    UNION ALL SELECT 'Chairul Fikri', 'TMJ', 'Matematika Diskrit', 'TMJ 1C'
    -- Prihatin Oktivasari
    UNION ALL SELECT 'Prihatin Oktivasari', 'TMJ', 'Dokumentasi Jaringan', 'TMJ 5A'
    UNION ALL SELECT 'Prihatin Oktivasari', 'TMJ', 'Dokumentasi Jaringan', 'TMJ 5B'
    UNION ALL SELECT 'Prihatin Oktivasari', 'TMJ', 'Dokumentasi Jaringan', 'TMJ-CCIT 5A'
    UNION ALL SELECT 'Prihatin Oktivasari', 'RKS', 'Fisika Dasar', 'RKS 1A'
    UNION ALL SELECT 'Prihatin Oktivasari', 'RKS', 'Fisika Dasar', 'RKS 1B'
    -- Defiana Arnaldy
    UNION ALL SELECT 'Defiana Arnaldy', 'TI', 'Sistem Operasi', 'TI 1B'
    UNION ALL SELECT 'Defiana Arnaldy', 'TI', 'Sistem Terdistribusi', 'TI 3C'
    UNION ALL SELECT 'Defiana Arnaldy', 'TMJ', 'Analisis Permintaan Jaringan', 'TMJ 5A'
    UNION ALL SELECT 'Defiana Arnaldy', 'TMJ', 'Analisis Permintaan Jaringan', 'TMJ 5B'
    UNION ALL SELECT 'Defiana Arnaldy', 'TMJ', 'Analisis Permintaan Jaringan', 'TMJ 5C'
    UNION ALL SELECT 'Defiana Arnaldy', 'TMJ', 'Analisis Permintaan Jaringan', 'TMJ-CCIT 5A'
    UNION ALL SELECT 'Defiana Arnaldy', 'RKS', 'Sistem Operasi', 'RKS 1B'
    -- Ayu Rosyida Zain
    UNION ALL SELECT 'Ayu Rosyida Zain', 'TI', 'Sistem Operasi', 'TI 1C'
    UNION ALL SELECT 'Ayu Rosyida Zain', 'TMJ', 'Matematika Diskrit', 'TMJ 1B'
    UNION ALL SELECT 'Ayu Rosyida Zain', 'TMJ', 'Metode Numerik', 'TMJ-CCIT 3A'
    UNION ALL SELECT 'Ayu Rosyida Zain', 'TMJ', 'Pemodelan Jaringan', 'TMJ 5B'
    UNION ALL SELECT 'Ayu Rosyida Zain', 'TMJ', 'Pemodelan Jaringan', 'TMJ 5C'
    UNION ALL SELECT 'Ayu Rosyida Zain', 'RKS', 'Sistem Operasi', 'RKS 1A'
    -- Indra Hermawan
    UNION ALL SELECT 'Indra Hermawan', 'TMD', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMD 1C'
    UNION ALL SELECT 'Indra Hermawan', 'TMD', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMD-CCIT 1A'
    UNION ALL SELECT 'Indra Hermawan', 'TMJ', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMJ 1A'
    UNION ALL SELECT 'Indra Hermawan', 'TMJ', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMJ 1C'
    UNION ALL SELECT 'Indra Hermawan', 'TMJ', 'Komunikasi Profesional', 'TMJ 5A'
    UNION ALL SELECT 'Indra Hermawan', 'TMJ', 'Komunikasi Profesional', 'TMJ 5B'
    UNION ALL SELECT 'Indra Hermawan', 'TMJ', 'Komunikasi Profesional', 'TMJ 5C'
    UNION ALL SELECT 'Indra Hermawan', 'TMJ', 'Komunikasi Profesional', 'TMJ-CCIT 5A'
    -- Asep Kurniawan
    UNION ALL SELECT 'Asep Kurniawan', 'TMJ', 'Jaringan Komputer', 'TMJ 1C'
    UNION ALL SELECT 'Asep Kurniawan', 'TMJ', 'Keamanan Komputer', 'TMJ 3C'
    UNION ALL SELECT 'Asep Kurniawan', 'TMJ', 'Perencanaan Jaringan', 'TMJ 5A'
    UNION ALL SELECT 'Asep Kurniawan', 'TMJ', 'Perencanaan Jaringan', 'TMJ 5B'
    UNION ALL SELECT 'Asep Kurniawan', 'TMJ', 'Perencanaan Jaringan', 'TMJ 5C'
    UNION ALL SELECT 'Asep Kurniawan', 'TMJ', 'Perencanaan Jaringan', 'TMJ-CCIT 5A'
    UNION ALL SELECT 'Asep Kurniawan', 'RKS', 'Jaringan Komputer', 'RKS 1B'
    -- Ariawan Andi Suhandana
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'TI', 'Algoritma & Pemrograman', 'TI 1A'
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'TMJ', 'Algoritma dan Pemrograman', 'TMJ 1C'
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'TMJ', 'Algoritma dan Pemrograman', 'TMJ-CCIT 1A'
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'TMJ', 'Pemrograman Berorientasi Objek', 'TMJ 3A'
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'TMJ', 'Pemrograman Berorientasi Objek', 'TMJ 3B'
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'TMJ', 'Pemrograman Berorientasi Objek', 'TMJ 3C'
    UNION ALL SELECT 'Ariawan Andi Suhandana', 'RKS', 'Algoritma dan Pemrograman Dasar', 'RKS 1A'
    -- Chandra Wirawan
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Piranti Komputer', 'TMJ 1A'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Piranti Komputer', 'TMJ 1B'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Piranti Komputer', 'TMJ 1C'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Piranti Komputer', 'TMJ-CCIT 1A'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Pemrograman web (Front, Back End)', 'TMJ 3A'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Pemrograman web (Front, Back End)', 'TMJ 3B'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Implementasi Jaringan', 'TMJ 5B'
    UNION ALL SELECT 'Chandra Wirawan', 'TMJ', 'Dokumentasi Jaringan', 'TMJ 5C'
    -- Dwi Ermawati
    UNION ALL SELECT 'Dwi Ermawati', 'TMJ', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMJ 1A'
    UNION ALL SELECT 'Dwi Ermawati', 'TMJ', 'Sistem Operasi', 'TMJ 1B'
    UNION ALL SELECT 'Dwi Ermawati', 'TMJ', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMJ 1C'
    UNION ALL SELECT 'Dwi Ermawati', 'TMJ', 'Implementasi Jaringan', 'TMJ 5A'
    UNION ALL SELECT 'Dwi Ermawati', 'TMJ', 'Implementasi Jaringan', 'TMJ 5B'
    UNION ALL SELECT 'Dwi Ermawati', 'TMJ', 'Dokumentasi Jaringan', 'TMJ 5C'
    -- Ratna Widya Iswara
    UNION ALL SELECT 'Ratna Widya Iswara', 'TI', 'Bahasa Inggris untuk TIK', 'TI 1B'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMD', 'Bahasa Inggris untuk TIK', 'TMD 1A'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMD', 'Pancasila', 'TMD 1C'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMD', 'Bahasa Mandarin', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMJ', 'Bahasa Inggris untuk TIK', 'TMJ-CCIT 1A'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMJ', 'English for IT Professional', 'TMJ 3A'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMJ', 'English for IT Professional', 'TMJ 3B'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMJ', 'English for IT Professional', 'TMJ 3C'
    UNION ALL SELECT 'Ratna Widya Iswara', 'TMJ', 'English for IT Professional', 'TMJ-CCIT 3A'
    -- Dinda Kadarwati
    UNION ALL SELECT 'Dinda Kadarwati', 'TMD', 'Pancasila', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Dinda Kadarwati', 'TMD', 'Kewarganegaraan', 'TMD 3B'
    UNION ALL SELECT 'Dinda Kadarwati', 'TMD', 'Bahasa Indonesia', 'TMD 3C'
    UNION ALL SELECT 'Dinda Kadarwati', 'TMJ', 'Bahasa Indonesia', 'TMJ 1A'
    UNION ALL SELECT 'Dinda Kadarwati', 'TMJ', 'Bahasa Indonesia', 'TMJ 1B'
    UNION ALL SELECT 'Dinda Kadarwati', 'TMJ', 'Bahasa Indonesia', 'TMJ 1C'
    UNION ALL SELECT 'Dinda Kadarwati', 'TMJ', 'Bahasa Indonesia', 'TMJ-CCIT 1A'
    UNION ALL SELECT 'Dinda Kadarwati', 'RKS', 'Pancasila', 'RKS 1A'
    UNION ALL SELECT 'Dinda Kadarwati', 'RKS', 'Pancasila', 'RKS 1B'
    -- Iwan Sonjaya
    UNION ALL SELECT 'Iwan Sonjaya', 'TI', 'Desain UI/UX', 'TI 3A'
    UNION ALL SELECT 'Iwan Sonjaya', 'TI', 'Desain UI/UX', 'TI 3C'
    UNION ALL SELECT 'Iwan Sonjaya', 'TMD', 'Perancangan dan Pengembangan Game', 'TMD 3A'
    UNION ALL SELECT 'Iwan Sonjaya', 'TMD', 'Perancangan dan Pengembangan Game', 'TMD 3B'
    UNION ALL SELECT 'Iwan Sonjaya', 'TMD', 'Perancangan dan Pengembangan Game', 'TMD 3C'
    UNION ALL SELECT 'Iwan Sonjaya', 'TMD', 'Perancangan dan Pengembangan Game', 'TMD-CCIT 3A'
    UNION ALL SELECT 'Iwan Sonjaya', 'TMD', 'Pengujian dan Evaluasi', 'TMD 5C'
    UNION ALL SELECT 'Iwan Sonjaya', 'TMD', 'Pengujian dan Evaluasi', 'TMD-CCIT 5A'
    -- Noorlela Marcheta
    UNION ALL SELECT 'Noorlela Marcheta', 'TMD', 'Pengantar Multimedia', 'TMD 1A'
    UNION ALL SELECT 'Noorlela Marcheta', 'TMD', 'Pengantar Multimedia', 'TMD 1B'
    UNION ALL SELECT 'Noorlela Marcheta', 'TMD', 'Pengantar Multimedia', 'TMD 1C'
    UNION ALL SELECT 'Noorlela Marcheta', 'TMD', 'Pengantar Multimedia', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Noorlela Marcheta', 'TMD', 'Rekayasa Perangkat Lunak Multimedia', 'TMD 3A'
    UNION ALL SELECT 'Noorlela Marcheta', 'TMD', 'Dokumentasi Produk', 'TMD-CCIT 5A'
    -- Ade Rahma Yuly
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Pengantar Desain Komunikasi Visual', 'TMD 1A'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Pengantar Desain Komunikasi Visual', 'TMD 1B'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Pengantar Desain Komunikasi Visual', 'TMD 1C'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Pengantar Desain Komunikasi Visual', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Desain Web', 'TMD 3A'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Pra Produksi', 'TMD 5B'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Pra Produksi', 'TMD 5C'
    UNION ALL SELECT 'Ade Rahma Yuly', 'TMD', 'Produksi', 'TMD-CCIT 5A'
    -- Malisa Huzaifa
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Algoritma dan Pemrograman', 'TMD 1A'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Algoritma dan Pemrograman', 'TMD-CCIT 1A'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Algoritma dan Pemrograman', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Pemrograman Berbasis Objek', 'TMD 3A'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Pemrograman Berbasis Objek', 'TMD-CCIT 3A'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Pasca Produksi', 'TMD 5A'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Pasca Produksi', 'TMD 5B'
    UNION ALL SELECT 'Malisa Huzaifa', 'TMD', 'Dokumentasi Produk', 'TMD 5C'
    -- Yoyok Sabar Waluyo
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Bahasa Inggris untuk TIK', 'TMD 1C'
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Hukum dan Etika', 'TMD 3B'
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Kewarganegaraan', 'TMD-CCIT 3A'
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Etika Profesi', 'TMD 5A'
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Etika Profesi', 'TMD 5B'
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Etika Profesi', 'TMD 5C'
    UNION ALL SELECT 'Yoyok Sabar Waluyo', 'TMD', 'Etika Profesi', 'TMD-CCIT 5A'
    -- Fitria Nugrahani
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Pancasila', 'TMD-CCIT 1A'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Kewarganegaraan', 'TMD 3A'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Hukum dan Etika', 'TMD 3C'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Komunikasi Profesional', 'TMD 5A'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Komunikasi Profesional', 'TMD 5B'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Komunikasi Profesional', 'TMD 5C'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMD', 'Komunikasi Profesional', 'TMD-CCIT 5A'
    UNION ALL SELECT 'Fitria Nugrahani', 'TMJ', 'Kewarganegaraan', 'TMJ-CCIT 1A'
    -- Sinantya Feranti Anindya
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Pengantar Teknologi Informasi dan Komunikasi', 'TMD 1A'
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Grafika Komputer', 'TMD 3A'
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Grafika Komputer', 'TMD-CCIT 3A'
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Pra Produksi', 'TMD 5A'
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Produksi', 'TMD 5B'
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Produksi', 'TMD 5C'
    UNION ALL SELECT 'Sinantya Feranti Anindya', 'TMD', 'Pra Produksi', 'TMD-CCIT 5A'
    -- Fachroni Arbi Murad
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TI', 'Sistem Terdistribusi', 'TI 3A'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TI', 'Sistem Terdistribusi', 'TI 3B'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TMJ', 'Jaringan Komputer', 'TMJ 1A'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TMJ', 'Jaringan Komputer', 'TMJ 1B'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TMJ', 'Organisasi & Arsitektur Komputer', 'TMJ 3C'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TMJ', 'Implementasi Jaringan', 'TMJ 5C'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'TMJ', 'Implementasi Jaringan', 'TMJ-CCIT 5A'
    UNION ALL SELECT 'Fachroni Arbi Murad', 'RKS', 'Jaringan Komputer', 'RKS 1A'
    -- Andika Riyadi Jasril
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Sistem Operasi', 'TMJ 1A'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Sistem Operasi', 'TMJ 1B'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Sistem Operasi', 'TMJ 1C'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Jaringan Komputer', 'TMJ-CCIT 1A'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Keamanan Komputer', 'TMJ 3A'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Keamanan Komputer', 'TMJ 3B'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'TMJ', 'Implementasi Jaringan', 'TMJ 5A'
    UNION ALL SELECT 'Andika Riyadi Jasril', 'RKS', 'Pengantar Teknologi Informasi dan Komunikasi', 'RKS 1B'
    -- Agus Setiawan
    UNION ALL SELECT 'Agus Setiawan', 'TMD', 'Matematika Diskrit', 'TMD 1A'
    UNION ALL SELECT 'Agus Setiawan', 'TMD', 'Matematika Diskrit', 'TMD 1B'
    UNION ALL SELECT 'Agus Setiawan', 'TMJ', 'Metode Numerik', 'TMJ 3A'
    UNION ALL SELECT 'Agus Setiawan', 'TMJ', 'Metode Numerik', 'TMJ 3B'
    UNION ALL SELECT 'Agus Setiawan', 'TMJ', 'Metode Numerik', 'TMJ 3C'
    -- Muhammad Abdul Hadi
    UNION ALL SELECT 'Muhammad Abdul Hadi', 'TI', 'Manajemen Proyek TIK', 'TI 3B'
    UNION ALL SELECT 'Muhammad Abdul Hadi', 'TMD', 'Rekayasa Perangkat Lunak Multimedia', 'TMD 3B'
    UNION ALL SELECT 'Muhammad Abdul Hadi', 'TMD', 'Rekayasa Perangkat Lunak Multimedia', 'TMD 3C'
    -- Aryajaya Alamsyah
    UNION ALL SELECT 'Aryajaya Alamsyah', 'TMD', 'Pemrograman Berbasis Objek', 'TMD 3B'
    UNION ALL SELECT 'Aryajaya Alamsyah', 'TMD', 'Pemrograman Berbasis Objek', 'TMD 3C'
    -- Asep Erlan Maulana
    UNION ALL SELECT 'Asep Erlan Maulana', 'TMD', 'Desain Web', 'TMD 3B'
    UNION ALL SELECT 'Asep Erlan Maulana', 'TMD', 'Desain Web', 'TMD 3C'
    UNION ALL SELECT 'Asep Erlan Maulana', 'TMD', 'Desain Web', 'TMD-CCIT 3A'
    -- Budiarto
    UNION ALL SELECT 'Budiarto', 'TMJ', 'Organisasi & Arsitektur Komputer', 'TMJ 3A'
    UNION ALL SELECT 'Budiarto', 'TMJ', 'Organisasi & Arsitektur Komputer', 'TMJ 3B'
    -- Feri Fahrianto
    UNION ALL SELECT 'Feri Fahrianto', 'RKS', 'Algoritma dan Pemrograman Dasar', 'RKS 1B'
    -- Ikbal Maulana
    UNION ALL SELECT 'Ikbal Maulana', 'TI', 'Pemrograman Web Lanjut', 'TI 3A'
    UNION ALL SELECT 'Ikbal Maulana', 'TI', 'Pemrograman Web Lanjut', 'TI 3B'
    -- Indah Sari Mukarrahmah
    UNION ALL SELECT 'Indah Sari Mukarrahmah', 'TMD', 'Pemodelan 3D', 'TMD 3B'
    UNION ALL SELECT 'Indah Sari Mukarrahmah', 'TMD', 'Pemodelan 3D', 'TMD 3C'
    UNION ALL SELECT 'Indah Sari Mukarrahmah', 'TMD', 'Pengujian dan Evaluasi', 'TMD 5B'
    -- Mahbubul Wathoni
    UNION ALL SELECT 'Mahbubul Wathoni', 'TMD', 'Grafika Komputer', 'TMD 3B'
    UNION ALL SELECT 'Mahbubul Wathoni', 'TMD', 'Grafika Komputer', 'TMD 3C'
    -- Oscar Rachman
    UNION ALL SELECT 'Oscar Rachman', 'TMJ', 'Sistem Embedded', 'TMJ 3C'
    -- Rahmatia Ayu Widyaningrum
    UNION ALL SELECT 'Rahmatia Ayu Widyaningrum', 'TMD', 'Bahasa Indonesia', 'TMD 3A'
    UNION ALL SELECT 'Rahmatia Ayu Widyaningrum', 'TMD', 'Bahasa Indonesia', 'TMD 3B'
    UNION ALL SELECT 'Rahmatia Ayu Widyaningrum', 'TMD', 'Bahasa Indonesia', 'TMD-CCIT 3A'
    -- Syamsi Dwi Cahya
    UNION ALL SELECT 'Syamsi Dwi Cahya', 'TMD', 'Dokumentasi Produk', 'TMD 5A'
    UNION ALL SELECT 'Syamsi Dwi Cahya', 'TMD', 'Dokumentasi Produk', 'TMD 5B'
    -- Kusnar Budi Handaka
    UNION ALL SELECT 'Kusnar Budi Handaka', 'TI', 'Pancasila', 'TI 1B'
    UNION ALL SELECT 'Kusnar Budi Handaka', 'TI', 'Pancasila', 'TI 1C'
    UNION ALL SELECT 'Kusnar Budi Handaka', 'TI', 'Pancasila', 'TI-LZPU 1A'
    UNION ALL SELECT 'Kusnar Budi Handaka', 'TI', 'Pancasila', 'TI-CCIT 1B'
    UNION ALL SELECT 'Kusnar Budi Handaka', 'TMD', 'Pancasila', 'TMD 1B'
    UNION ALL SELECT 'Kusnar Budi Handaka', 'TMD', 'Kewarganegaraan', 'TMD 3C'
    -- Ali
    UNION ALL SELECT 'Ali', 'TI', 'Pendidikan Agama', 'TI 1A'
    UNION ALL SELECT 'Ali', 'TI', 'Pendidikan Agama', 'TI 1C'
    UNION ALL SELECT 'Ali', 'TI', 'Pendidikan Agama', 'TI-CCIT 1B'
    UNION ALL SELECT 'Ali', 'TI', 'Pendidikan Agama', 'TI-LZPU 1A'
    UNION ALL SELECT 'Ali', 'TI', 'Pendidikan Agama', 'TI-MSU 1A'
    -- Ismah
    UNION ALL SELECT 'Ismah', 'TI', 'Matematika Diskrit', 'TI 1C'
    UNION ALL SELECT 'Ismah', 'TI', 'Matematika Diskrit', 'TI-CCIT 1C'
    UNION ALL SELECT 'Ismah', 'TI', 'Matematika Diskrit', 'TI-LZPU 1A'
    -- Adi Arman
    UNION ALL SELECT 'Adi Arman', 'RKS', 'Pendidikan Agama', 'RKS 1A'
    UNION ALL SELECT 'Adi Arman', 'RKS', 'Pendidikan Agama', 'RKS 1B'
    -- Dicky Kurniawan
    UNION ALL SELECT 'Dicky Kurniawan', 'TMJ', 'Sistem Embedded', 'TMJ-CCIT 3A'
    -- Hidayat
    UNION ALL SELECT 'Hidayat', 'TI', 'Pendidikan Agama', 'TI 1B'
    UNION ALL SELECT 'Hidayat', 'TI', 'Pendidikan Agama', 'TI-CCIT 1A'
    UNION ALL SELECT 'Hidayat', 'TMD', 'Pendidikan Agama', 'TMD 1C'
    UNION ALL SELECT 'Hidayat', 'TMD', 'Pendidikan Agama', 'TMD-LZPU 1A'
    UNION ALL SELECT 'Hidayat', 'TMJ', 'Pendidikan Agama', 'TMJ 1C'
    -- Ibnu Mulyana
    UNION ALL SELECT 'Ibnu Mulyana', 'TMD', 'Menggambar', 'TMD 1A'
    UNION ALL SELECT 'Ibnu Mulyana', 'TMD', 'Menggambar', 'TMD 1C'
    UNION ALL SELECT 'Ibnu Mulyana', 'TMD', 'Menggambar', 'TMD-LZPU 1A'
    -- Melisa
    UNION ALL SELECT 'Melisa', 'TMD', 'Pendidikan Agama', 'TMD 1A'
    UNION ALL SELECT 'Melisa', 'TMD', 'Pendidikan Agama', 'TMD 1B'
    UNION ALL SELECT 'Melisa', 'TMD', 'Pendidikan Agama', 'TMD-CCIT 1A'
    UNION ALL SELECT 'Melisa', 'TMJ', 'Pendidikan Agama', 'TMJ 1A'
    UNION ALL SELECT 'Melisa', 'TMJ', 'Pendidikan Agama', 'TMJ 1B'
    -- Nur Fauzi
    UNION ALL SELECT 'Nur Fauzi', 'TMJ', 'Sistem Embedded', 'TMJ 3A'
    UNION ALL SELECT 'Nur Fauzi', 'TMJ', 'Sistem Embedded', 'TMJ 3B'
    -- Yogi Widiawati
    UNION ALL SELECT 'Yogi Widiawati', 'TI', 'Bahasa Inggris untuk TIK', 'TI-LZPU 1A'
    UNION ALL SELECT 'Yogi Widiawati', 'TI', 'Bahasa Inggris untuk TIK', 'TI-MSU 1A'
    -- Yulianto Hadiprawiro
    UNION ALL SELECT 'Yulianto Hadiprawiro', 'TMD', 'Menggambar', 'TMD 1B'
) AS s
INNER JOIN dosen d ON LOWER(TRIM(d.nama)) = LOWER(TRIM(s.dosen_nama))
WHERE NOT EXISTS (
    SELECT 1 FROM mata_kuliah mk
    WHERE LOWER(TRIM(mk.nama)) = LOWER(TRIM(s.nama))
      AND LOWER(TRIM(COALESCE(mk.kelas, ''))) = LOWER(TRIM(s.kelas))
      AND mk.dosen_id = d.id
);

UPDATE mata_kuliah SET prodi = 'TMD' WHERE kelas LIKE 'TMD%';
UPDATE mata_kuliah SET prodi = 'TMJ' WHERE kelas LIKE 'TMJ%';
UPDATE mata_kuliah SET prodi = 'RKS' WHERE kelas LIKE 'RKS%';
UPDATE mata_kuliah SET prodi = 'TI' WHERE kelas LIKE 'TI%' OR prodi IS NULL OR prodi = '';

-- Gabungkan baris mata_kuliah yang duplikat pada kombinasi (nama, kelas, dosen_id)
DELETE FROM edom_pengisian
WHERE id IN (
    SELECT del_id FROM (
        SELECT ep_dup.id AS del_id
        FROM edom_pengisian ep_dup
        INNER JOIN (
            SELECT m2.id AS dup_id, MIN(m1.id) AS keep_id
            FROM mata_kuliah m1
            INNER JOIN mata_kuliah m2
                ON LOWER(TRIM(m1.nama)) = LOWER(TRIM(m2.nama))
               AND LOWER(TRIM(COALESCE(m1.kelas, ''))) = LOWER(TRIM(COALESCE(m2.kelas, '')))
               AND m1.dosen_id = m2.dosen_id
            GROUP BY m2.id
            HAVING m2.id <> MIN(m1.id)
        ) AS mk_map ON ep_dup.mata_kuliah_id = mk_map.dup_id
        INNER JOIN edom_pengisian ep_keep
            ON ep_keep.mata_kuliah_id = mk_map.keep_id
           AND ep_keep.username = ep_dup.username
    ) AS dup_ep
);

UPDATE edom_pengisian
SET mata_kuliah_id = (
    SELECT keep_id FROM (
        SELECT m2.id AS dup_id, MIN(m1.id) AS keep_id
        FROM mata_kuliah m1
        INNER JOIN mata_kuliah m2
            ON LOWER(TRIM(m1.nama)) = LOWER(TRIM(m2.nama))
           AND LOWER(TRIM(COALESCE(m1.kelas, ''))) = LOWER(TRIM(COALESCE(m2.kelas, '')))
           AND m1.dosen_id = m2.dosen_id
        GROUP BY m2.id
    ) AS mk_map
    WHERE mk_map.dup_id = edom_pengisian.mata_kuliah_id
);

DELETE FROM mata_kuliah
WHERE id NOT IN (
    SELECT keep_id FROM (
        SELECT MIN(id) AS keep_id
        FROM mata_kuliah
        GROUP BY LOWER(TRIM(nama)), LOWER(TRIM(COALESCE(kelas, ''))), dosen_id
    ) AS canonical_mk
);

-- ============================================================================
-- BUTIR PERTANYAAN EDOM (sesuai INSTRUMEN EDOM 2023)
-- Skala: 1 (Sangat Kurang), 2 (Kurang), 3 (Cukup), 4 (Baik), 5 (Sangat Baik)
-- Hanya diisi jika tabel masih kosong agar perubahan admin tidak tertimpa.
-- ============================================================================
INSERT INTO edom_pertanyaan (nomor, kompetensi, pertanyaan)
SELECT s.nomor, s.kompetensi, s.pertanyaan
FROM (
    -- A. Kompetensi Pedagogik
    SELECT 1 AS nomor, 'pedagogik' AS kompetensi, 'Kesiapan memberikan kuliah dan/atau praktek/praktikum' AS pertanyaan
    UNION ALL SELECT 2,  'pedagogik',   'Keteraturan dan ketertiban penyelenggaraan perkuliahan'
    UNION ALL SELECT 3,  'pedagogik',   'Kemampuan menghidupkan suasana kelas'
    UNION ALL SELECT 4,  'pedagogik',   'Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas'
    UNION ALL SELECT 5,  'pedagogik',   'Pemanfaatan media dan teknologi pembelajaran'
    UNION ALL SELECT 6,  'pedagogik',   'Keanekaragaman cara pengukuran/penilaian hasil belajar'
    UNION ALL SELECT 7,  'pedagogik',   'Pemberian umpan balik terhadap tugas/penilaian'
    UNION ALL SELECT 8,  'pedagogik',   'Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah'
    UNION ALL SELECT 9,  'pedagogik',   'Kesesuaian nilai yang diberikan dengan hasil belajar'
    -- B. Kompetensi Profesional
    UNION ALL SELECT 10, 'profesional', 'Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)'
    UNION ALL SELECT 11, 'profesional', 'Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi'
    UNION ALL SELECT 12, 'profesional', 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain'
    UNION ALL SELECT 13, 'profesional', 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan'
    UNION ALL SELECT 14, 'profesional', 'Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)'
    UNION ALL SELECT 15, 'profesional', 'Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan'
    UNION ALL SELECT 16, 'profesional', 'Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen'
    UNION ALL SELECT 17, 'profesional', 'Kemampuan menggunakan beragam teknologi komunikasi'
    -- C. Kompetensi Kepribadian
    UNION ALL SELECT 18, 'kepribadian', 'Kewibawaan sebagai pribadi dosen'
    UNION ALL SELECT 19, 'kepribadian', 'Kearifan dalam mengambil keputusan'
    UNION ALL SELECT 20, 'kepribadian', 'Menjadi contoh dalam bersikap dan berperilaku'
    UNION ALL SELECT 21, 'kepribadian', 'Satu kata dan tindakan'
    UNION ALL SELECT 22, 'kepribadian', 'Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi'
    UNION ALL SELECT 23, 'kepribadian', 'Adil dalam memperlakukan mahasiswa'
    -- D. Kompetensi Sosial
    UNION ALL SELECT 24, 'sosial',      'Kemampuan menyampaikan pendapat'
    UNION ALL SELECT 25, 'sosial',      'Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa'
    UNION ALL SELECT 26, 'sosial',      'Mengenal dengan baik mahasiswa yang mengikuti kuliahnya'
    UNION ALL SELECT 27, 'sosial',      'Toleransi terhadap keberagaman mahasiswa'
) AS s
WHERE NOT EXISTS (SELECT 1 FROM edom_pertanyaan);

-- ============================================================================
-- DATA AKUN PENGGUNA (Admin, 5 Mahasiswa TI 3C, dan 10 Akun NIP Dosen)
-- Password default: admin123 (admin), 12345 (semua mahasiswa), dosen123 (dosen)
-- ============================================================================
INSERT INTO users (username, nama, password, role, kelas, dosen_id)
VALUES ('admin', 'Administrator', 'admin123', 'admin', NULL, NULL)
ON DUPLICATE KEY UPDATE nama = VALUES(nama), role = VALUES(role);

INSERT INTO users (username, nama, password, role, kelas, dosen_id)
VALUES
    ('2507411027', 'Arya Dwi Prasetyo',       '12345', 'mahasiswa', 'TI 3C', NULL),
    ('2507411086', 'Arraya Andika',           '12345', 'mahasiswa', 'TI 3C', NULL),
    ('2507411026', 'Deni Dwi Prasetya',       '12345', 'mahasiswa', 'TI 3C', NULL),
    ('2507411023', 'Faadhila Ravid Baladewa', '12345', 'mahasiswa', 'TI 3C', NULL),
    ('2507411029', 'Raja Arya Darma Putra',   '12345', 'mahasiswa', 'TI 3C', NULL)
ON DUPLICATE KEY UPDATE
    nama = VALUES(nama),
    password = VALUES(password),
    role = VALUES(role),
    kelas = VALUES(kelas);

-- 1 akun mahasiswa per kelas di luar TI 3C (username: mahasiswa+<kelas tanpa spasi>, nama: mahasiswa <kelas>, password: 12345)
DELETE u1 FROM users u1
INNER JOIN users u2 ON LOWER(TRIM(u1.username)) = LOWER(TRIM(u2.username)) AND u1.id > u2.id;

INSERT INTO users (username, nama, password, role, kelas, dosen_id)
SELECT k.uname, k.nama_mhs, '12345', 'mahasiswa', k.kelas, NULL
FROM (
    SELECT
        CONCAT('mahasiswa', LOWER(REPLACE(TRIM(mk.kelas), ' ', ''))) AS uname,
        CONCAT('mahasiswa ', LOWER(TRIM(mk.kelas))) AS nama_mhs,
        MIN(TRIM(mk.kelas)) AS kelas
    FROM mata_kuliah mk
    WHERE mk.kelas IS NOT NULL
      AND TRIM(mk.kelas) <> ''
      AND UPPER(TRIM(mk.kelas)) <> 'TI 3C'
    GROUP BY LOWER(REPLACE(TRIM(mk.kelas), ' ', ''))
) AS k
WHERE NOT EXISTS (
    SELECT 1 FROM users u WHERE LOWER(TRIM(u.username)) = LOWER(TRIM(k.uname))
);

-- Perbarui gelar lengkap pada 10 dosen pengampu kelas TI 3C
UPDATE dosen SET nama = 'Rizki Elisa Nalawati, S.T., M.T.'     WHERE TRIM(nidn) = '199201302019032018';
UPDATE dosen SET nama = 'Risna Sari, S.Kom., M.T.I.'           WHERE TRIM(nidn) = '198502272015042001';
UPDATE dosen SET nama = 'Anggi Mardiyono, S.Kom., M.Kom.'      WHERE TRIM(nidn) = '198606072019031011';
UPDATE dosen SET nama = 'Asep Taufik Muharram, S.Kom., M.Kom.' WHERE TRIM(nidn) = '198410282019031005';
UPDATE dosen SET nama = 'Fajar Septian, M.Kom.'                WHERE TRIM(nidn) = '198909092025061002';
UPDATE dosen SET nama = 'Chairul Fikri, M.Kom'                 WHERE TRIM(nidn) = '199708172025061006';
UPDATE dosen SET nama = 'Defiana Arnaldy, S.Tp., M.Si.'        WHERE TRIM(nidn) = '198112012015041001';
UPDATE dosen SET nama = 'Iwan Sonjaya, S.T., M.T.'             WHERE TRIM(nidn) = '197605302008121002';
UPDATE dosen SET nama = 'Dr. Anita Hidayati, S.Kom., M.Kom.'   WHERE TRIM(nidn) = '197908032003122003';
UPDATE dosen SET nama = 'Bambang Warsuta, S.Kom., M.T.I.'      WHERE TRIM(nidn) = '198411292020121002';

-- 10 Akun Login Dosen berbasis NIP (Password sama: dosen123)
INSERT INTO users (username, nama, password, role, kelas, dosen_id)
SELECT TRIM(d.nidn), d.nama, 'dosen123', 'dosen', NULL, d.id
FROM dosen d
WHERE TRIM(d.nidn) IN (
    '199201302019032018',
    '198502272015042001',
    '198606072019031011',
    '198410282019031005',
    '198909092025061002',
    '199708172025061006',
    '198112012015041001',
    '197605302008121002',
    '197908032003122003',
    '198411292020121002'
)
ON DUPLICATE KEY UPDATE
    nama = VALUES(nama),
    password = VALUES(password),
    role = VALUES(role),
    dosen_id = VALUES(dosen_id);

-- Hapus akun lama 'dosen' karena login Pak Asep (Asep Taufik Muharram) menggunakan NIP 198410282019031005
DELETE FROM users WHERE username = 'dosen' AND role = 'dosen';

-- ============================================================================
-- DATA CONTOH HASIL PENGISIAN EDOM (Sinkron dengan 27 jawaban di edom_jawaban)
-- ============================================================================
INSERT INTO edom_pengisian (username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada)
SELECT '2507411026', MIN(mk.id), 4.78, 4.88, 5.00, 4.75, 4.85, 'Penyampaian materi sangat interaktif dan mudah dipahami. Contoh coding langsung relevan dengan industri.', NOW() - INTERVAL 3 DAY
FROM mata_kuliah mk WHERE mk.nama = 'Pemrograman Web Lanjut' AND mk.kelas = 'TI 3C'
HAVING MIN(mk.id) IS NOT NULL
ON DUPLICATE KEY UPDATE
    skor_pedagogik = VALUES(skor_pedagogik),
    skor_profesional = VALUES(skor_profesional),
    skor_kepribadian = VALUES(skor_kepribadian),
    skor_sosial = VALUES(skor_sosial),
    nilai_rata_rata = VALUES(nilai_rata_rata);

INSERT INTO edom_pengisian (username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada)
SELECT '2507411027', MIN(mk.id), 4.56, 4.50, 4.67, 4.50, 4.56, 'Dosen sangat ramah dan sabar membimbing saat mahasiswa mengalami error saat praktikum.', NOW() - INTERVAL 2 DAY
FROM mata_kuliah mk WHERE mk.nama = 'Pemrograman Web Lanjut' AND mk.kelas = 'TI 3C'
HAVING MIN(mk.id) IS NOT NULL
ON DUPLICATE KEY UPDATE
    skor_pedagogik = VALUES(skor_pedagogik),
    skor_profesional = VALUES(skor_profesional),
    skor_kepribadian = VALUES(skor_kepribadian),
    skor_sosial = VALUES(skor_sosial),
    nilai_rata_rata = VALUES(nilai_rata_rata);

INSERT INTO edom_pengisian (username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada)
SELECT '2507411029', MIN(mk.id), 4.56, 4.75, 4.83, 4.50, 4.67, 'Modul dan slide presentasi lengkap, penjelasan tugas terstruktur dengan baik.', NOW() - INTERVAL 1 DAY
FROM mata_kuliah mk WHERE mk.nama = 'Pemrograman Web Lanjut' AND mk.kelas = 'TI 3C'
HAVING MIN(mk.id) IS NOT NULL
ON DUPLICATE KEY UPDATE
    skor_pedagogik = VALUES(skor_pedagogik),
    skor_profesional = VALUES(skor_profesional),
    skor_kepribadian = VALUES(skor_kepribadian),
    skor_sosial = VALUES(skor_sosial),
    nilai_rata_rata = VALUES(nilai_rata_rata);

INSERT INTO edom_pengisian (username, mata_kuliah_id, skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, nilai_rata_rata, saran, diisi_pada)
SELECT '2507411026', MIN(mk.id), 4.67, 4.75, 4.67, 4.75, 4.70, 'Latihan query SQL dan normalisasi dijelaskan tahap demi tahap.', NOW() - INTERVAL 2 DAY
FROM mata_kuliah mk WHERE mk.nama = 'Pemrograman Basis Data' AND mk.kelas = 'TI 3C'
HAVING MIN(mk.id) IS NOT NULL
ON DUPLICATE KEY UPDATE
    skor_pedagogik = VALUES(skor_pedagogik),
    skor_profesional = VALUES(skor_profesional),
    skor_kepribadian = VALUES(skor_kepribadian),
    skor_sosial = VALUES(skor_sosial),
    nilai_rata_rata = VALUES(nilai_rata_rata);

-- Jawaban per butir (1-27) untuk 4 data contoh EDOM di atas
INSERT IGNORE INTO edom_jawaban (pengisian_id, pertanyaan_id, nilai)
SELECT p.id, q.id, s.nilai
FROM (
    -- 2507411026 - Pemrograman Web Lanjut (Ped: 4.78, Prof: 4.88, Kep: 5.00, Sos: 4.75, Avg: 4.85)
    SELECT '2507411026' AS username, 'Pemrograman Web Lanjut' AS mk_nama, 1 AS nomor, 5 AS nilai
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 2,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 3,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 4,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 5,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 6,  4
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 7,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 8,  4
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 9,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 10, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 11, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 12, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 13, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 14, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 15, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 16, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 17, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 18, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 19, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 20, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 21, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 22, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 23, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 24, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 25, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 26, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Web Lanjut', 27, 5
    -- 2507411027 - Pemrograman Web Lanjut (Ped: 4.56, Prof: 4.50, Kep: 4.67, Sos: 4.50, Avg: 4.56)
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 1,  5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 2,  4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 3,  5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 4,  5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 5,  4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 6,  4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 7,  5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 8,  4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 9,  5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 10, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 11, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 12, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 13, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 14, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 15, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 16, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 17, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 18, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 19, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 20, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 21, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 22, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 23, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 24, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 25, 5
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 26, 4
    UNION ALL SELECT '2507411027', 'Pemrograman Web Lanjut', 27, 4
    -- 2507411029 - Pemrograman Web Lanjut (Ped: 4.56, Prof: 4.75, Kep: 4.83, Sos: 4.50, Avg: 4.67)
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 1,  5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 2,  5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 3,  4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 4,  5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 5,  5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 6,  4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 7,  4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 8,  5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 9,  4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 10, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 11, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 12, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 13, 4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 14, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 15, 4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 16, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 17, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 18, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 19, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 20, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 21, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 22, 4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 23, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 24, 4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 25, 5
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 26, 4
    UNION ALL SELECT '2507411029', 'Pemrograman Web Lanjut', 27, 5
    -- 2507411026 - Pemrograman Basis Data (Ped: 4.67, Prof: 4.75, Kep: 4.67, Sos: 4.75, Avg: 4.70)
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 1,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 2,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 3,  4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 4,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 5,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 6,  4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 7,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 8,  5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 9,  4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 10, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 11, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 12, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 13, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 14, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 15, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 16, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 17, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 18, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 19, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 20, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 21, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 22, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 23, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 24, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 25, 5
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 26, 4
    UNION ALL SELECT '2507411026', 'Pemrograman Basis Data', 27, 5
) AS s
INNER JOIN mata_kuliah mk ON mk.nama = s.mk_nama AND mk.kelas = 'TI 3C'
INNER JOIN edom_pengisian p ON p.username = s.username AND p.mata_kuliah_id = mk.id
INNER JOIN edom_pertanyaan q ON q.nomor = s.nomor;
