-- ============================================================================
-- Sistem Absensi Mahasiswa - Data Contoh Awal (Seed Data)
-- Aman dijalankan berulang kali (Idempotent)
-- ============================================================================

USE AbsensiMahasiswaDB;
GO

-- 1. Seed Users
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
    INSERT INTO dbo.Users (Username, Password, NamaLengkap, Role)
    VALUES (N'admin', N'admin123', N'Habil Rizky', N'Admin');

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'dosen')
    INSERT INTO dbo.Users (Username, Password, NamaLengkap, Role)
    VALUES (N'dosen', N'dosen123', N'Dr. Hendra Wijaya, M.Kom', N'Dosen');
GO

-- 2. Seed Mahasiswa (6 Data Contoh)
IF NOT EXISTS (SELECT 1 FROM dbo.Mahasiswa WHERE Nim = N'230101001')
    INSERT INTO dbo.Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp)
    VALUES (N'230101001', N'Habil Rizky', N'Teknik Informatika', 2023, N'habil.rizky@kampus.ac.id', N'081234560001');

IF NOT EXISTS (SELECT 1 FROM dbo.Mahasiswa WHERE Nim = N'230101002')
    INSERT INTO dbo.Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp)
    VALUES (N'230101002', N'Annisa Putri', N'Teknik Informatika', 2023, N'annisa.putri@kampus.ac.id', N'081234560002');

IF NOT EXISTS (SELECT 1 FROM dbo.Mahasiswa WHERE Nim = N'230101003')
    INSERT INTO dbo.Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp)
    VALUES (N'230101003', N'Sultan Pratama', N'Sistem Informasi', 2023, N'sultan.pratama@kampus.ac.id', N'081234560003');

IF NOT EXISTS (SELECT 1 FROM dbo.Mahasiswa WHERE Nim = N'230101004')
    INSERT INTO dbo.Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp)
    VALUES (N'230101004', N'Tiwy Rahmadani', N'Sistem Informasi', 2023, N'tiwy.rahmadani@kampus.ac.id', N'081234560004');

IF NOT EXISTS (SELECT 1 FROM dbo.Mahasiswa WHERE Nim = N'240101005')
    INSERT INTO dbo.Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp)
    VALUES (N'240101005', N'Raka Saputra', N'Teknik Informatika', 2024, N'raka.saputra@kampus.ac.id', N'081234560005');

IF NOT EXISTS (SELECT 1 FROM dbo.Mahasiswa WHERE Nim = N'240101006')
    INSERT INTO dbo.Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp)
    VALUES (N'240101006', N'Nadia Kusuma', N'Ilmu Komputer', 2024, N'nadia.kusuma@kampus.ac.id', N'081234560006');
GO

-- 3. Seed MataKuliah (5 Mata Kuliah Contoh)
IF NOT EXISTS (SELECT 1 FROM dbo.MataKuliah WHERE KodeMk = N'IF301')
    INSERT INTO dbo.MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu)
    VALUES (N'IF301', N'Pemrograman Visual', 3, 5, N'Dr. Hendra Wijaya, M.Kom');

IF NOT EXISTS (SELECT 1 FROM dbo.MataKuliah WHERE KodeMk = N'IF302')
    INSERT INTO dbo.MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu)
    VALUES (N'IF302', N'Basis Data Lanjut', 3, 5, N'Rina Marlina, M.T');

IF NOT EXISTS (SELECT 1 FROM dbo.MataKuliah WHERE KodeMk = N'SI303')
    INSERT INTO dbo.MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu)
    VALUES (N'SI303', N'Rekayasa Perangkat Lunak', 3, 5, N'Bambang Santoso, M.Kom');

IF NOT EXISTS (SELECT 1 FROM dbo.MataKuliah WHERE KodeMk = N'IF204')
    INSERT INTO dbo.MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu)
    VALUES (N'IF204', N'Struktur Data & Algoritma', 4, 3, N'Dian Anggraini, M.Cs');

IF NOT EXISTS (SELECT 1 FROM dbo.MataKuliah WHERE KodeMk = N'SI205')
    INSERT INTO dbo.MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu)
    VALUES (N'SI205', N'Jaringan Komputer', 3, 4, N'Fajar Nugroho, M.T');
GO

-- 4. Seed Absensi (8 Catatan Kehadiran Lintas Status)
DECLARE @M1 INT = (SELECT IdMahasiswa FROM dbo.Mahasiswa WHERE Nim = N'230101001');
DECLARE @M2 INT = (SELECT IdMahasiswa FROM dbo.Mahasiswa WHERE Nim = N'230101002');
DECLARE @M3 INT = (SELECT IdMahasiswa FROM dbo.Mahasiswa WHERE Nim = N'230101003');
DECLARE @M4 INT = (SELECT IdMahasiswa FROM dbo.Mahasiswa WHERE Nim = N'230101004');
DECLARE @M5 INT = (SELECT IdMahasiswa FROM dbo.Mahasiswa WHERE Nim = N'240101005');
DECLARE @M6 INT = (SELECT IdMahasiswa FROM dbo.Mahasiswa WHERE Nim = N'240101006');

DECLARE @MK1 INT = (SELECT IdMataKuliah FROM dbo.MataKuliah WHERE KodeMk = N'IF301');
DECLARE @MK2 INT = (SELECT IdMataKuliah FROM dbo.MataKuliah WHERE KodeMk = N'IF302');
DECLARE @MK3 INT = (SELECT IdMataKuliah FROM dbo.MataKuliah WHERE KodeMk = N'SI303');

DECLARE @TglHariIni DATE = CAST(GETDATE() AS DATE);
DECLARE @TglKemarin DATE = DATEADD(DAY, -1, @TglHariIni);
DECLARE @Tgl2Hari   DATE = DATEADD(DAY, -2, @TglHariIni);

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M1 AND IdMataKuliah = @MK1 AND Tanggal = @TglHariIni)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M1, @MK1, @TglHariIni, 14, N'Hadir', N'Tepat waktu');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M2 AND IdMataKuliah = @MK1 AND Tanggal = @TglHariIni)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M2, @MK1, @TglHariIni, 14, N'Hadir', N'Aktif diskusi');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M3 AND IdMataKuliah = @MK1 AND Tanggal = @TglHariIni)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M3, @MK1, @TglHariIni, 14, N'Izin', N'Izin kegiatan himpunan');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M4 AND IdMataKuliah = @MK1 AND Tanggal = @TglHariIni)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M4, @MK1, @TglHariIni, 14, N'Hadir', N'Tepat waktu');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M5 AND IdMataKuliah = @MK2 AND Tanggal = @TglKemarin)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M5, @MK2, @TglKemarin, 13, N'Sakit', N'Surat dokter terlampir');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M6 AND IdMataKuliah = @MK2 AND Tanggal = @TglKemarin)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M6, @MK2, @TglKemarin, 13, N'Alpa', N'Tanpa keterangan');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M1 AND IdMataKuliah = @MK3 AND Tanggal = @Tgl2Hari)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M1, @MK3, @Tgl2Hari, 12, N'Hadir', N'Presentasi kelompok');

IF NOT EXISTS (SELECT 1 FROM dbo.Absensi WHERE IdMahasiswa = @M2 AND IdMataKuliah = @MK3 AND Tanggal = @Tgl2Hari)
    INSERT INTO dbo.Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan)
    VALUES (@M2, @MK3, @Tgl2Hari, 12, N'Hadir', N'Presentasi kelompok');
GO

