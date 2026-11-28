# Desain Database Relasional — Sistem Manajemen Laundry

Dokumen ini menjelaskan struktur database **SQL Server LocalDB** (`ManajemenLaundryDB`) yang menjadi fondasi bersama bagi seluruh modul aplikasi **Manajemen Laundry**.

---

## 1. Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    USERS {
        int IdUser PK
        nvarchar Username UK
        nvarchar Password
        nvarchar NamaLengkap
        nvarchar Role
    }

    PELANGGAN {
        int IdPelanggan PK
        nvarchar Nama
        nvarchar NoHp UK
        nvarchar Alamat
        datetime TanggalDaftar
    }

    LAYANAN {
        int IdLayanan PK
        nvarchar NamaLayanan UK
        nvarchar Satuan
        decimal HargaPerSatuan
        int EstimasiHari
        nvarchar Deskripsi
    }

    PESANAN {
        int IdPesanan PK
        nvarchar KodePesanan UK
        int IdPelanggan FK
        int IdLayanan FK
        decimal BeratJumlah
        decimal TotalHarga
        datetime TanggalMasuk
        datetime EstimasiSelesai
        nvarchar StatusPengerjaan
        nvarchar Catatan
    }

    PELANGGAN ||--o{ PESANAN : "memiliki"
    LAYANAN ||--o{ PESANAN : "digunakan pada"
```

---

## 2. Kamus Data (Data Dictionary)

### A. Tabel `Users`
Menyimpan akun petugas untuk fitur bonus login sederhana (`FrmLogin`).

| Kolom | Tipe Data | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdUser` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID unik pengguna |
| `Username` | `NVARCHAR(50)` | `NOT NULL, UNIQUE` | Nama pengguna untuk login |
| `Password` | `NVARCHAR(100)` | `NOT NULL` | Kata sandi akun |
| `NamaLengkap` | `NVARCHAR(100)` | `NOT NULL` | Nama tampilan di header `FrmMain` |
| `Role` | `NVARCHAR(30)` | `NOT NULL, DEFAULT 'Kasir'` | Peran petugas (`Admin`, `Kasir`) |

### B. Tabel `Pelanggan`
Menyimpan data master pelanggan laundry (dikelola oleh modul `FrmPelanggan` — Annisa).

| Kolom | Tipe Data | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdPelanggan` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID unik pelanggan |
| `Nama` | `NVARCHAR(100)` | `NOT NULL` | Nama lengkap pelanggan |
| `NoHp` | `NVARCHAR(20)` | `NOT NULL, UNIQUE` | Nomor telepon/WhatsApp (unik) |
| `Alamat` | `NVARCHAR(255)` | `NULL` | Alamat domisili pelanggan |
| `TanggalDaftar` | `DATETIME` | `NOT NULL, DEFAULT GETDATE()` | Waktu pendaftaran pelanggan |

### C. Tabel `Layanan`
Menyimpan katalog jenis layanan dan tarif laundry (dikelola oleh modul `FrmLayanan` — Sultan).

| Kolom | Tipe Data | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdLayanan` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID unik layanan |
| `NamaLayanan` | `NVARCHAR(100)` | `NOT NULL, UNIQUE` | Nama paket layanan |
| `Satuan` | `NVARCHAR(20)` | `NOT NULL, CHECK ('Kg','Pcs')` | Satuan perhitungan tarif |
| `HargaPerSatuan` | `DECIMAL(12,2)` | `NOT NULL, CHECK (> 0)` | Harga per Kg atau per Pcs |
| `EstimasiHari` | `INT` | `NOT NULL, CHECK (>= 1)` | Lama pengerjaan dalam hari |
| `Deskripsi` | `NVARCHAR(255)` | `NULL` | Keterangan tambahan layanan |

### D. Tabel `Pesanan`
Menyimpan transaksi pesanan laundry dan status pengerjaan (dikelola oleh modul `FrmPesanan` — Tiwy).

| Kolom | Tipe Data | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdPesanan` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID unik pesanan |
| `KodePesanan` | `NVARCHAR(30)` | `NOT NULL, UNIQUE` | Kode transaksi (mis. `LDR-20261128-001`) |
| `IdPelanggan` | `INT` | `NOT NULL, FOREIGN KEY` | Merujuk ke `Pelanggan(IdPelanggan)` |
| `IdLayanan` | `INT` | `NOT NULL, FOREIGN KEY` | Merujuk ke `Layanan(IdLayanan)` |
| `BeratJumlah` | `DECIMAL(8,2)` | `NOT NULL, CHECK (> 0)` | Berat (Kg) atau jumlah (Pcs) |
| `TotalHarga` | `DECIMAL(12,2)` | `NOT NULL, CHECK (>= 0)` | Total biaya (`BeratJumlah * HargaPerSatuan`) |
| `TanggalMasuk` | `DATETIME` | `NOT NULL, DEFAULT GETDATE()` | Tanggal pesanan diterima |
| `EstimasiSelesai` | `DATETIME` | `NOT NULL, CHECK (>= TanggalMasuk)` | Perkiraan selesai |
| `StatusPengerjaan` | `NVARCHAR(20)` | `NOT NULL, CHECK ('Antre','Proses','Selesai','Diambil')` | Status progres pengerjaan |
| `Catatan` | `NVARCHAR(255)` | `NULL` | Catatan khusus pelanggan |

---

## 3. Relasi & Integritas Referensial
- **1 Pelanggan → Banyak Pesanan** (`FK_Pesanan_Pelanggan`, `ON DELETE NO ACTION`): Mencegah penghapusan pelanggan yang masih memiliki riwayat transaksi pesanan.
- **1 Layanan → Banyak Pesanan** (`FK_Pesanan_Layanan`, `ON DELETE NO ACTION`): Mencegah penghapusan layanan yang sudah digunakan pada transaksi pesanan.

---

## 4. Connection String & Cara Menjalankan Skrip LocalDB

### Connection String Standar
```text
Server=(LocalDB)\MSSQLLocalDB;Database=ManajemenLaundryDB;Integrated Security=True;TrustServerCertificate=True;
```

### Cara Menyiapkan Database
1. **Otomatis saat aplikasi dijalankan:** `DatabaseHelper.EnsureDatabaseInitialized()` akan otomatis memeriksa dan membuat database, tabel, serta data contoh apabila `(LocalDB)\MSSQLLocalDB` tersedia dan database belum ada.
2. **Manual melalui `sqlcmd` (PowerShell / CMD):**
   ```powershell
   sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\schema.sql
   sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\seed.sql
   ```
3. **Manual melalui Visual Studio (SQL Server Object Explorer):**
   - Buka menu **View → SQL Server Object Explorer**.
   - Sambungkan ke `(localdb)\MSSQLLocalDB`.
   - Klik kanan **Databases → New Query**, jalankan isi [`database/schema.sql`](../database/schema.sql), lalu jalankan [`database/seed.sql`](../database/seed.sql).

### Akun Login Demo (dari `seed.sql`)
| Username | Password | Role |
| :--- | :--- | :--- |
| `admin` | `admin123` | Admin |
| `kasir` | `kasir123` | Kasir |
