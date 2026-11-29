-- ============================================================================
-- Sistem Absensi Mahasiswa - Skema Database Relasional (SQL Server LocalDB)
-- Disusun oleh: Habil Rizky (Database Architect, Core Infrastructure & Shell)
-- Target Engine: SQL Server Express LocalDB ((LocalDB)\MSSQLLocalDB)
-- ============================================================================

IF DB_ID(N'AbsensiMahasiswaDB') IS NULL
BEGIN
    CREATE DATABASE AbsensiMahasiswaDB;
END
GO

USE AbsensiMahasiswaDB;
GO

-- 1. Tabel Users (Autentikasi Login & Registrasi Akun)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        IdUser      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username    NVARCHAR(50)      NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        Password    NVARCHAR(100)     NOT NULL,
        NamaLengkap NVARCHAR(100)     NOT NULL,
        Role        NVARCHAR(30)      NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'Dosen')
    );
END
GO

-- 2. Tabel Mahasiswa (Master Data Mahasiswa - Modul Annisa)
IF OBJECT_ID(N'dbo.Mahasiswa', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mahasiswa (
        IdMahasiswa  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Mahasiswa PRIMARY KEY,
        Nim          NVARCHAR(20)      NOT NULL CONSTRAINT UQ_Mahasiswa_Nim UNIQUE,
        Nama         NVARCHAR(100)     NOT NULL,
        ProgramStudi NVARCHAR(80)      NOT NULL,
        Angkatan     INT               NOT NULL CONSTRAINT CK_Mahasiswa_Angkatan CHECK (Angkatan BETWEEN 2015 AND 2035),
        Email        NVARCHAR(120)     NULL,
        NoHp         NVARCHAR(20)      NULL
    );
END
GO

-- 3. Tabel MataKuliah (Master Data Mata Kuliah - Modul Sultan)
IF OBJECT_ID(N'dbo.MataKuliah', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MataKuliah (
        IdMataKuliah  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MataKuliah PRIMARY KEY,
        KodeMk        NVARCHAR(20)      NOT NULL CONSTRAINT UQ_MataKuliah_KodeMk UNIQUE,
        NamaMk        NVARCHAR(120)     NOT NULL,
        Sks           INT               NOT NULL CONSTRAINT CK_MataKuliah_Sks CHECK (Sks BETWEEN 1 AND 6),
        Semester      INT               NOT NULL CONSTRAINT CK_MataKuliah_Semester CHECK (Semester BETWEEN 1 AND 8),
        DosenPengampu NVARCHAR(100)     NOT NULL
    );
END
GO

-- 4. Tabel Absensi (Transaksi Kehadiran Mahasiswa - Modul Tiwy)
IF OBJECT_ID(N'dbo.Absensi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Absensi (
        IdAbsensi       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Absensi PRIMARY KEY,
        IdMahasiswa     INT               NOT NULL,
        IdMataKuliah    INT               NOT NULL,
        Tanggal         DATE              NOT NULL,
        PertemuanKe     INT               NOT NULL CONSTRAINT CK_Absensi_Pertemuan CHECK (PertemuanKe BETWEEN 1 AND 16),
        StatusKehadiran NVARCHAR(20)      NOT NULL CONSTRAINT CK_Absensi_Status CHECK (StatusKehadiran IN (N'Hadir', N'Izin', N'Sakit', N'Alpa')),
        Keterangan      NVARCHAR(255)     NULL,

        CONSTRAINT FK_Absensi_Mahasiswa FOREIGN KEY (IdMahasiswa)
            REFERENCES dbo.Mahasiswa(IdMahasiswa) ON DELETE NO ACTION,
        CONSTRAINT FK_Absensi_MataKuliah FOREIGN KEY (IdMataKuliah)
            REFERENCES dbo.MataKuliah(IdMataKuliah) ON DELETE NO ACTION,
        CONSTRAINT UQ_Absensi_UnikPerHari UNIQUE (IdMahasiswa, IdMataKuliah, Tanggal)
    );
END
GO

-- Index pencarian & filter DataGridView
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Mahasiswa_Nama' AND object_id = OBJECT_ID(N'dbo.Mahasiswa'))
    CREATE INDEX IX_Mahasiswa_Nama ON dbo.Mahasiswa(Nama);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_MataKuliah_Semester' AND object_id = OBJECT_ID(N'dbo.MataKuliah'))
    CREATE INDEX IX_MataKuliah_Semester ON dbo.MataKuliah(Semester);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Absensi_Tanggal_Status' AND object_id = OBJECT_ID(N'dbo.Absensi'))
    CREATE INDEX IX_Absensi_Tanggal_Status ON dbo.Absensi(Tanggal DESC, StatusKehadiran);
GO

