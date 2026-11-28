-- ============================================================================
-- Sistem Manajemen Laundry - Data Contoh Awal (Seed Data)
-- Disusun oleh: Habil (Database Architect, Core Infrastructure & Main Shell)
-- Aman dijalankan berulang kali (Idempotent)
-- ============================================================================

USE ManajemenLaundryDB;
GO

-- 1. Seed Users (Akun Demo Login)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
    INSERT INTO dbo.Users (Username, Password, NamaLengkap, Role)
    VALUES (N'admin', N'admin123', N'Habil Rizky (Admin)', N'Admin');

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'kasir')
    INSERT INTO dbo.Users (Username, Password, NamaLengkap, Role)
    VALUES (N'kasir', N'kasir123', N'Petugas Kasir Laundry', N'Kasir');
GO

-- 2. Seed Pelanggan (5 Data Contoh)
IF NOT EXISTS (SELECT 1 FROM dbo.Pelanggan WHERE NoHp = N'081234567801')
    INSERT INTO dbo.Pelanggan (Nama, NoHp, Alamat, TanggalDaftar)
    VALUES (N'Budi Santoso', N'081234567801', N'Jl. Merdeka No. 12, Jakarta', DATEADD(DAY, -14, GETDATE()));

IF NOT EXISTS (SELECT 1 FROM dbo.Pelanggan WHERE NoHp = N'081234567802')
    INSERT INTO dbo.Pelanggan (Nama, NoHp, Alamat, TanggalDaftar)
    VALUES (N'Siti Rahmawati', N'081234567802', N'Jl. Sudirman No. 45, Jakarta', DATEADD(DAY, -10, GETDATE()));

IF NOT EXISTS (SELECT 1 FROM dbo.Pelanggan WHERE NoHp = N'081234567803')
    INSERT INTO dbo.Pelanggan (Nama, NoHp, Alamat, TanggalDaftar)
    VALUES (N'Andi Wijaya', N'081234567803', N'Jl. Diponegoro No. 8, Bandung', DATEADD(DAY, -7, GETDATE()));

IF NOT EXISTS (SELECT 1 FROM dbo.Pelanggan WHERE NoHp = N'081234567804')
    INSERT INTO dbo.Pelanggan (Nama, NoHp, Alamat, TanggalDaftar)
    VALUES (N'Dewi Lestari', N'081234567804', N'Jl. Ahmad Yani No. 21, Depok', DATEADD(DAY, -5, GETDATE()));

IF NOT EXISTS (SELECT 1 FROM dbo.Pelanggan WHERE NoHp = N'081234567805')
    INSERT INTO dbo.Pelanggan (Nama, NoHp, Alamat, TanggalDaftar)
    VALUES (N'Rizky Pratama', N'081234567805', N'Jl. Gatot Subroto No. 33, Bekasi', DATEADD(DAY, -2, GETDATE()));
GO

-- 3. Seed Layanan (5 Paket Layanan Laundry)
IF NOT EXISTS (SELECT 1 FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Kering')
    INSERT INTO dbo.Layanan (NamaLayanan, Satuan, HargaPerSatuan, EstimasiHari, Deskripsi)
    VALUES (N'Cuci Kering', N'Kg', 6000.00, 2, N'Cuci bersih dan kering lipat rapi tanpa setrika');

IF NOT EXISTS (SELECT 1 FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Setrika')
    INSERT INTO dbo.Layanan (NamaLayanan, Satuan, HargaPerSatuan, EstimasiHari, Deskripsi)
    VALUES (N'Cuci Setrika', N'Kg', 8000.00, 2, N'Cuci bersih, pengeringan, setrika uap, dan parfum');

IF NOT EXISTS (SELECT 1 FROM dbo.Layanan WHERE NamaLayanan = N'Setrika Saja')
    INSERT INTO dbo.Layanan (NamaLayanan, Satuan, HargaPerSatuan, EstimasiHari, Deskripsi)
    VALUES (N'Setrika Saja', N'Kg', 5000.00, 1, N'Layanan setrika uap rapi dengan pewangi pilihan');

IF NOT EXISTS (SELECT 1 FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Express')
    INSERT INTO dbo.Layanan (NamaLayanan, Satuan, HargaPerSatuan, EstimasiHari, Deskripsi)
    VALUES (N'Cuci Express', N'Kg', 15000.00, 1, N'Layanan kilat cuci setrika selesai dalam 1 hari');

IF NOT EXISTS (SELECT 1 FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Bed Cover')
    INSERT INTO dbo.Layanan (NamaLayanan, Satuan, HargaPerSatuan, EstimasiHari, Deskripsi)
    VALUES (N'Cuci Bed Cover', N'Pcs', 25000.00, 3, N'Cuci khusus bed cover ukuran standar hingga king');
GO

-- 4. Seed Pesanan (5 Transaksi dengan Variasi Status)
DECLARE @IdBudi  INT = (SELECT IdPelanggan FROM dbo.Pelanggan WHERE NoHp = N'081234567801');
DECLARE @IdSiti  INT = (SELECT IdPelanggan FROM dbo.Pelanggan WHERE NoHp = N'081234567802');
DECLARE @IdAndi  INT = (SELECT IdPelanggan FROM dbo.Pelanggan WHERE NoHp = N'081234567803');
DECLARE @IdDewi  INT = (SELECT IdPelanggan FROM dbo.Pelanggan WHERE NoHp = N'081234567804');
DECLARE @IdRizky INT = (SELECT IdPelanggan FROM dbo.Pelanggan WHERE NoHp = N'081234567805');

DECLARE @LynCuciKering  INT = (SELECT IdLayanan FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Kering');
DECLARE @LynCuciSetrika INT = (SELECT IdLayanan FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Setrika');
DECLARE @LynSetrika     INT = (SELECT IdLayanan FROM dbo.Layanan WHERE NamaLayanan = N'Setrika Saja');
DECLARE @LynExpress     INT = (SELECT IdLayanan FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Express');
DECLARE @LynBedCover    INT = (SELECT IdLayanan FROM dbo.Layanan WHERE NamaLayanan = N'Cuci Bed Cover');

IF NOT EXISTS (SELECT 1 FROM dbo.Pesanan WHERE KodePesanan = N'LDR-20261124-001')
    INSERT INTO dbo.Pesanan (KodePesanan, IdPelanggan, IdLayanan, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan)
    VALUES (N'LDR-20261124-001', @IdBudi, @LynCuciSetrika, 3.50, 28000.00, DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -2, GETDATE()), N'Diambil', N'Pisahkan pakaian putih');

IF NOT EXISTS (SELECT 1 FROM dbo.Pesanan WHERE KodePesanan = N'LDR-20261125-002')
    INSERT INTO dbo.Pesanan (KodePesanan, IdPelanggan, IdLayanan, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan)
    VALUES (N'LDR-20261125-002', @IdSiti, @LynBedCover, 2.00, 50000.00, DATEADD(DAY, -3, GETDATE()), GETDATE(), N'Selesai', N'Parfum lavender');

IF NOT EXISTS (SELECT 1 FROM dbo.Pesanan WHERE KodePesanan = N'LDR-20261126-003')
    INSERT INTO dbo.Pesanan (KodePesanan, IdPelanggan, IdLayanan, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan)
    VALUES (N'LDR-20261126-003', @IdAndi, @LynCuciKering, 4.00, 24000.00, DATEADD(DAY, -2, GETDATE()), GETDATE(), N'Proses', N'Tanpa pelembut');

IF NOT EXISTS (SELECT 1 FROM dbo.Pesanan WHERE KodePesanan = N'LDR-20261127-004')
    INSERT INTO dbo.Pesanan (KodePesanan, IdPelanggan, IdLayanan, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan)
    VALUES (N'LDR-20261127-004', @IdDewi, @LynExpress, 2.50, 37500.00, DATEADD(DAY, -1, GETDATE()), GETDATE(), N'Proses', N'Ambil sore jam 17.00');

IF NOT EXISTS (SELECT 1 FROM dbo.Pesanan WHERE KodePesanan = N'LDR-20261128-005')
    INSERT INTO dbo.Pesanan (KodePesanan, IdPelanggan, IdLayanan, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan)
    VALUES (N'LDR-20261128-005', @IdRizky, @LynSetrika, 3.00, 15000.00, GETDATE(), DATEADD(DAY, 1, GETDATE()), N'Antre', N'Kemeja kerja digantung');
GO
