# Instruksi Tugas Mandiri: HABIL (Database Architect, Core Infrastructure & Main Shell Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Habil
- **Peran:** Database Architect, Core Infrastructure & Main Shell Developer
- **Branch Resmi:** `feature/habil-database-core`
- **Tanggung Jawab Utama:**
  - Merancang ERD dan skema database relasional SQL Server LocalDB (`ManajemenLaundryDB`) untuk 4 tabel (`Users`, `Pelanggan`, `Layanan`, `Pesanan`) beserta *Primary Key*, *Foreign Key*, *constraints*, dan data contoh (*seed*).
  - Menambahkan paket NuGet `Microsoft.Data.SqlClient` ke `ManajemenLaundry.vbproj` serta membangun `Data/DatabaseHelper.vb` sebagai pusat koneksi & eksekusi query berparameter.
  - Menyediakan utilitas bersama di `Helpers/ValidationHelper.vb` dan `Helpers/UiHelper.vb` agar validasi, pesan konfirmasi `MessageBox`, dan gaya `DataGridView` konsisten di seluruh form.
  - Membangun Form Utama (`Forms/FrmMain.vb`) lengkap dengan navigasi antar-form (Pelanggan, Layanan, Pesanan) dan **Dashboard Ringkasan** (total pelanggan, pesanan aktif, pesanan selesai, total pendapatan).
  - Membangun fitur bonus **Login Sederhana** (`Forms/FrmLogin.vb`) dan menyusun dokumentasi database (`docs/database-schema.md`).

---

## 2. Tujuan Pekerjaan
Menyediakan fondasi database SQL Server LocalDB, layer koneksi ADO.NET yang aman dari SQL Injection, utilitas validasi/UI terstandar, serta kerangka navigasi utama (`FrmMain`) sehingga modul milik **Annisa**, **Sultan**, dan **Tiwy** dapat terintegrasi dengan mulus tanpa duplikasi kode koneksi.

---

## 3. Daftar Tugas Terperinci
1. Buat skrip DDL `database/schema.sql` untuk membuat database `ManajemenLaundryDB` serta tabel `Users`, `Pelanggan`, `Layanan`, dan `Pesanan` lengkap dengan relasi `FOREIGN KEY` (`Pesanan.IdPelanggan -> Pelanggan.IdPelanggan` dan `Pesanan.IdLayanan -> Layanan.IdLayanan`).
2. Buat skrip DML `database/seed.sql` berisi minimal 1 akun admin (`admin`/`admin123`), 5 data pelanggan contoh, 5 paket layanan laundry (mis. Cuci Kering, Cuci Setrika, Setrika Saja, Express 6 Jam, Bed Cover), dan 5 transaksi pesanan dengan variasi status (`Antre`, `Proses`, `Selesai`, `Diambil`).
3. Tambahkan referensi NuGet `Microsoft.Data.SqlClient` pada `ManajemenLaundry.vbproj` dan implementasikan `Data/DatabaseHelper.vb` dengan metode:
   - `GetConnection() As SqlConnection`
   - `ExecuteQuery(sql As String, Optional params As SqlParameter() = Nothing) As DataTable`
   - `ExecuteNonQuery(sql As String, Optional params As SqlParameter() = Nothing) As Integer`
   - `ExecuteScalar(sql As String, Optional params As SqlParameter() = Nothing) As Object`
   - `TestConnection() As Boolean`
4. Implementasikan `Helpers/ValidationHelper.vb` (cek kosong, validasi angka/desimal positif, validasi nomor HP) dan `Helpers/UiHelper.vb` (konfirmasi hapus `MessageBox`, styling standar `DataGridView`, format Rupiah `Rp`).
5. Rancang `Forms/FrmMain.vb` (sidebar/menu navigasi ke `FrmPelanggan`, `FrmLayanan`, `FrmPesanan`, tombol Logout, serta kartu ringkasan Dashboard yang membaca data agregat dari database).
6. Implementasikan `Forms/FrmLogin.vb` (fitur bonus login sederhana menggunakan tabel `Users`) dan integrasikan saat startup aplikasi.
7. Susun dokumentasi `docs/database-schema.md` (ERD teks/mermaid, kamus data, dan panduan menjalankan skrip LocalDB) untuk bahan laporan akhir PDF.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `database/`
- `Data/DatabaseHelper.vb`
- `Helpers/ValidationHelper.vb`
- `Helpers/UiHelper.vb`
- `Forms/FrmMain.*`
- `Forms/FrmLogin.*`
- `docs/database-schema.md`

---

## 5. File yang Harus Dibuat / Diubah
- `ManajemenLaundry.vbproj` *(penambahan paket `Microsoft.Data.SqlClient`)*
- `database/schema.sql`
- `database/seed.sql`
- `Data/DatabaseHelper.vb`
- `Helpers/ValidationHelper.vb`
- `Helpers/UiHelper.vb`
- `Forms/FrmMain.vb`, `Forms/FrmMain.Designer.vb`, `Forms/FrmMain.resx`
- `Forms/FrmLogin.vb`, `Forms/FrmLogin.Designer.vb`, `Forms/FrmLogin.resx`
- `docs/database-schema.md`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `Models/Pelanggan.vb`, `Data/PelangganRepository.vb`, `Forms/FrmPelanggan.*` (Milik **Annisa**).
- `Models/Layanan.vb`, `Data/LayananRepository.vb`, `Forms/FrmLayanan.*` (Milik **Sultan**).
- `Models/Pesanan.vb`, `Data/PesananRepository.vb`, `Forms/FrmPesanan.*` (Milik **Tiwy**).

---

## 7. Dependensi Modul
- **Menjadi fondasi utama:** `database/schema.sql`, `Data/DatabaseHelper.vb`, dan `Helpers/` harus selesai dan di-merge ke `main` paling awal agar Annisa, Sultan, dan Tiwy dapat langsung mengembangkan repository dan form masing-masing.
- **Tahap integrasi akhir:** Menghubungkan tombol menu pada `FrmMain` untuk membuka `FrmPelanggan`, `FrmLayanan`, dan `FrmPesanan` setelah seluruh PR anggota di-merge.

---

## 8. Kontrak Database & Koneksi
- **Connection String LocalDB:**
  ```text
  Server=(LocalDB)\MSSQLLocalDB;Database=ManajemenLaundryDB;Integrated Security=True;TrustServerCertificate=True;
  ```
- **Skema Tabel Acuan:**
  - `Users(IdUser PK, Username UNIQUE, Password, NamaLengkap, Role)`
  - `Pelanggan(IdPelanggan PK, Nama, NoHp UNIQUE, Alamat, TanggalDaftar)`
  - `Layanan(IdLayanan PK, NamaLayanan UNIQUE, Satuan, HargaPerSatuan, EstimasiHari, Deskripsi)`
  - `Pesanan(IdPesanan PK, KodePesanan UNIQUE, IdPelanggan FK, IdLayanan FK, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan)`

---

## 9. Cara Menjalankan & Pengujian
```powershell
# 1. Jalankan skrip database di SQL Server LocalDB
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\schema.sql
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\seed.sql

# 2. Build dan jalankan aplikasi
dotnet build
dotnet run
```

---

## 10. Skenario Pengujian
1. **Test Eksekusi SQL:** Jalankan `schema.sql` dan `seed.sql` pada `(LocalDB)\MSSQLLocalDB`, pastikan 4 tabel terbentuk dengan relasi Foreign Key aktif dan data contoh berhasil masuk tanpa error.
2. **Test Koneksi Database:** Panggil `DatabaseHelper.TestConnection()` dan pastikan mengembalikan `True`.
3. **Test Login (`FrmLogin`):**
   - Login dengan input kosong → muncul peringatan validasi.
   - Login dengan username/password salah → muncul pesan error `MessageBox`.
   - Login dengan akun valid (`admin`/`admin123`) → berhasil masuk ke `FrmMain`.
4. **Test Dashboard & Navigasi (`FrmMain`):** Pastikan angka ringkasan (jumlah pelanggan, pesanan aktif, pesanan selesai, total pendapatan) sesuai dengan isi database dan tombol navigasi membuka masing-masing form dengan rapi.

---

## 11. Checklist Pekerjaan
- [x] Membuat `database/schema.sql` dengan 4 tabel berelasi dan constraint lengkap.
- [x] Membuat `database/seed.sql` berisi data contoh untuk pengujian & demo UAS.
- [x] Menambahkan `Microsoft.Data.SqlClient` dan membuat `Data/DatabaseHelper.vb`.
- [x] Membuat `Helpers/ValidationHelper.vb` dan `Helpers/UiHelper.vb`.
- [x] Membuat `Forms/FrmLogin` (fitur bonus login).
- [x] Mendesain & mengimplementasikan `Forms/FrmMain` beserta Dashboard Ringkasan.
- [x] Menulis `docs/database-schema.md` dan menyiapkan integrasi dinamis untuk seluruh form tim.

---

## 12. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/habil-database-core`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout -b feature/habil-database-core
  ```
- **Commit & Push:**
  ```powershell
  dotnet build
  git status
  git add ManajemenLaundry.vbproj database/ Data/DatabaseHelper.vb Helpers/ Forms/FrmMain.* Forms/FrmLogin.* docs/database-schema.md
  git commit -m "feat(core): tambah skema LocalDB, DatabaseHelper, FrmLogin, dan FrmMain"
  git push -u origin feature/habil-database-core
  ```
- **Pull Request:** Buat PR dari `feature/habil-database-core` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-manajemen-laundry`.

