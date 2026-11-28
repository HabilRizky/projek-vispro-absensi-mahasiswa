# Sistem Manajemen Laundry (VB.NET Windows Forms)

Aplikasi desktop **Manajemen Laundry** berbasis **Visual Basic .NET (VB.NET)**, **Windows Forms (.NET)**, dan **SQL Server LocalDB** yang dibangun untuk memenuhi **Proyek Kelompok UAS Pemrograman Visual**.

---

## 1. Deskripsi Proyek

**Sistem Manajemen Laundry** membantu operasional usaha laundry mengelola data pelanggan, katalog layanan, pencatatan transaksi pesanan, hingga pemantauan status pengerjaan secara terstruktur dan persisten menggunakan database relasional **SQL Server LocalDB**.

### Fitur Utama
- **Navigasi Multi-Form Terpadu:** Form utama (`FrmMain`) dengan menu navigasi menuju seluruh modul serta ringkasan dashboard operasional.
- **Manajemen Data Pelanggan (`FrmPelanggan`):** Operasi CRUD lengkap (Tambah, Tampil via `DataGridView`, Ubah, Hapus), validasi input, pencarian/filter data, serta konfirmasi `MessageBox`.
- **Manajemen Layanan Laundry (`FrmLayanan`):** Operasi CRUD paket/jenis layanan laundry (satuan `Kg`/`Pcs`, harga per satuan, estimasi durasi), validasi harga & estimasi, pencarian serta filter satuan.
- **Transaksi Pesanan & Status Pengerjaan (`FrmPesanan`):** Pencatatan pesanan yang berelasi dengan `Pelanggan` dan `Layanan`, kalkulasi total biaya otomatis, pembaruan status pengerjaan (`Antre` → `Proses` → `Selesai` → `Diambil`), pencarian & filter status/tanggal, serta ekspor laporan ke CSV.
- **Autentikasi Sederhana (`FrmLogin` — Bonus):** Gerbang masuk petugas kasir/admin sebelum mengakses form utama.

---

## 2. Teknologi yang Digunakan

| Komponen | Teknologi |
| :--- | :--- |
| Bahasa Pemrograman | Visual Basic .NET (VB.NET) |
| Framework GUI | Windows Forms (.NET 10 Windows) |
| IDE | Microsoft Visual Studio |
| Database | SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`) |
| Akses Data | ADO.NET (`Microsoft.Data.SqlClient`) |

---

## 3. Struktur Folder Proyek

```text
projek-vispro-manajemen-laundry/
├── ManajemenLaundry.slnx          # File solusi Visual Studio
├── ManajemenLaundry.vbproj        # Konfigurasi proyek VB.NET WinForms
├── ApplicationEvents.vb           # Event siklus hidup aplikasi
├── My Project/                    # Konfigurasi startup Windows Forms
├── Forms/                         # Seluruh Windows Forms (.vb, .Designer.vb, .resx)
│   └── FrmMain.vb                 # Form utama & navigasi
├── Models/                        # Kelas entitas data (Pelanggan, Layanan, Pesanan)
├── Data/                          # Koneksi database (DatabaseHelper) & Repository CRUD
├── Helpers/                       # Utilitas validasi input, UI, dan ekspor CSV
├── database/                      # Skrip SQL pembuatan tabel & data contoh (LocalDB)
└── docs/                          # Dokumentasi proyek, Git workflow, dan panduan tugas
    ├── GIT_WORKFLOW.md
    └── tasks/                     # Dokumen panduan tugas mandiri masing-masing anggota
```

---

## 4. Desain Database Relasional (Ringkas)

Database menggunakan **SQL Server LocalDB** (`ManajemenLaundryDB`) dengan 4 tabel utama:
1. `Users` — Akun petugas/admin aplikasi (fitur bonus login).
2. `Pelanggan` — Data master pelanggan laundry (`IdPelanggan` PK).
3. `Layanan` — Data master layanan dan tarif laundry (`IdLayanan` PK).
4. `Pesanan` — Data transaksi pesanan (`IdPesanan` PK) yang memiliki *Foreign Key* ke `Pelanggan(IdPelanggan)` dan `Layanan(IdLayanan)`, lengkap dengan kolom `BeratJumlah`, `TotalHarga`, `TanggalMasuk`, `EstimasiSelesai`, dan `StatusPengerjaan`.

---

## 5. Persyaratan & Cara Menjalankan Aplikasi

### Prasyarat
1. **Windows 10 / 11**
2. **Visual Studio 2022 / 2026** dengan workload *.NET desktop development* (mendukung VB.NET Windows Forms).
3. **SQL Server Express LocalDB** (`(LocalDB)\MSSQLLocalDB`) — biasanya sudah terpasang bersama Visual Studio.

### Langkah Menjalankan
1. **Clone repository:**
   ```powershell
   git clone https://github.com/HabilRizky/projek-vispro-manajemen-laundry.git
   cd projek-vispro-manajemen-laundry
   ```
2. **Siapkan database LocalDB:**
   - Buka **SQL Server Object Explorer** di Visual Studio atau jalankan melalui `sqlcmd`.
   - Eksekusi `database/schema.sql` lalu `database/seed.sql` (setelah tersedia di branch utama).
3. **Build dan Jalankan:**
   - Buka `ManajemenLaundry.slnx` di Visual Studio, lalu tekan **F5** (*Start Debugging*), atau jalankan lewat terminal:
   ```powershell
   dotnet build
   dotnet run
   ```

---

## 6. Dokumentasi Tim & Alur Kerja

- Panduan alur Git & Pull Request: [`docs/GIT_WORKFLOW.md`](docs/GIT_WORKFLOW.md)
- Panduan tugas mandiri setiap anggota kelompok tersedia pada direktori [`docs/tasks/`](docs/tasks/):
  - [`docs/tasks/habil.md`](docs/tasks/habil.md)
  - [`docs/tasks/annisa.md`](docs/tasks/annisa.md)
  - [`docs/tasks/sultan.md`](docs/tasks/sultan.md)
  - [`docs/tasks/tiwy.md`](docs/tasks/tiwy.md)

