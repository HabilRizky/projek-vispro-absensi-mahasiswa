-- ============================================================================
-- Sistem Manajemen Laundry - Skema Database Relasional (SQL Server LocalDB)
-- Disusun oleh: Habil (Database Architect, Core Infrastructure & Main Shell)
-- Target Engine: SQL Server Express LocalDB ((LocalDB)\MSSQLLocalDB)
-- ============================================================================

IF DB_ID(N'ManajemenLaundryDB') IS NULL
BEGIN
    CREATE DATABASE ManajemenLaundryDB;
END
GO

USE ManajemenLaundryDB;
GO

-- 1. Tabel Users (Fitur Bonus: Autentikasi Sederhana)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        IdUser      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username    NVARCHAR(50)      NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        Password    NVARCHAR(100)     NOT NULL,
        NamaLengkap NVARCHAR(100)     NOT NULL,
        Role        NVARCHAR(30)      NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'Kasir')
    );
END
GO

-- 2. Tabel Pelanggan (Master Data Pelanggan - Modul Annisa)
IF OBJECT_ID(N'dbo.Pelanggan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pelanggan (
        IdPelanggan   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pelanggan PRIMARY KEY,
        Nama          NVARCHAR(100)     NOT NULL,
        NoHp          NVARCHAR(20)      NOT NULL CONSTRAINT UQ_Pelanggan_NoHp UNIQUE,
        Alamat        NVARCHAR(255)     NULL,
        TanggalDaftar DATETIME          NOT NULL CONSTRAINT DF_Pelanggan_TanggalDaftar DEFAULT (GETDATE())
    );
END
GO

-- 3. Tabel Layanan (Master Data Layanan Laundry - Modul Sultan)
IF OBJECT_ID(N'dbo.Layanan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Layanan (
        IdLayanan      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Layanan PRIMARY KEY,
        NamaLayanan    NVARCHAR(100)     NOT NULL CONSTRAINT UQ_Layanan_NamaLayanan UNIQUE,
        Satuan         NVARCHAR(20)      NOT NULL CONSTRAINT CK_Layanan_Satuan CHECK (Satuan IN (N'Kg', N'Pcs')),
        HargaPerSatuan DECIMAL(12,2)     NOT NULL CONSTRAINT CK_Layanan_Harga CHECK (HargaPerSatuan > 0),
        EstimasiHari   INT               NOT NULL CONSTRAINT CK_Layanan_EstimasiHari CHECK (EstimasiHari >= 1),
        Deskripsi      NVARCHAR(255)     NULL
    );
END
GO

-- 4. Tabel Pesanan (Transaksi Pesanan & Status Pengerjaan - Modul Tiwy)
IF OBJECT_ID(N'dbo.Pesanan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pesanan (
        IdPesanan        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pesanan PRIMARY KEY,
        KodePesanan      NVARCHAR(30)      NOT NULL CONSTRAINT UQ_Pesanan_KodePesanan UNIQUE,
        IdPelanggan      INT               NOT NULL,
        IdLayanan        INT               NOT NULL,
        BeratJumlah      DECIMAL(8,2)      NOT NULL CONSTRAINT CK_Pesanan_BeratJumlah CHECK (BeratJumlah > 0),
        TotalHarga       DECIMAL(12,2)     NOT NULL CONSTRAINT CK_Pesanan_TotalHarga CHECK (TotalHarga >= 0),
        TanggalMasuk     DATETIME          NOT NULL CONSTRAINT DF_Pesanan_TanggalMasuk DEFAULT (GETDATE()),
        EstimasiSelesai  DATETIME          NOT NULL,
        StatusPengerjaan NVARCHAR(20)      NOT NULL CONSTRAINT DF_Pesanan_Status DEFAULT (N'Antre')
                                                    CONSTRAINT CK_Pesanan_Status CHECK (StatusPengerjaan IN (N'Antre', N'Proses', N'Selesai', N'Diambil')),
        Catatan          NVARCHAR(255)     NULL,

        CONSTRAINT FK_Pesanan_Pelanggan FOREIGN KEY (IdPelanggan)
            REFERENCES dbo.Pelanggan(IdPelanggan) ON DELETE NO ACTION,
        CONSTRAINT FK_Pesanan_Layanan FOREIGN KEY (IdLayanan)
            REFERENCES dbo.Layanan(IdLayanan) ON DELETE NO ACTION,
        CONSTRAINT CK_Pesanan_Tanggal CHECK (EstimasiSelesai >= TanggalMasuk)
    );
END
GO

-- Index untuk mempercepat pencarian dan filter pada DataGridView
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pelanggan_Nama' AND object_id = OBJECT_ID(N'dbo.Pelanggan'))
    CREATE INDEX IX_Pelanggan_Nama ON dbo.Pelanggan(Nama);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Layanan_Satuan' AND object_id = OBJECT_ID(N'dbo.Layanan'))
    CREATE INDEX IX_Layanan_Satuan ON dbo.Layanan(Satuan);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pesanan_IdPelanggan' AND object_id = OBJECT_ID(N'dbo.Pesanan'))
    CREATE INDEX IX_Pesanan_IdPelanggan ON dbo.Pesanan(IdPelanggan);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pesanan_IdLayanan' AND object_id = OBJECT_ID(N'dbo.Pesanan'))
    CREATE INDEX IX_Pesanan_IdLayanan ON dbo.Pesanan(IdLayanan);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pesanan_Status_Tanggal' AND object_id = OBJECT_ID(N'dbo.Pesanan'))
    CREATE INDEX IX_Pesanan_Status_Tanggal ON dbo.Pesanan(StatusPengerjaan, TanggalMasuk DESC);
GO
