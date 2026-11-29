# Sistem Absensi Mahasiswa (VB.NET Windows Forms)

Aplikasi desktop **Sistem Absensi Mahasiswa** berbasis **Visual Basic .NET (VB.NET)**, **Windows Forms (.NET 10)**, dan **SQL Server LocalDB** untuk memenuhi **Proyek Kelompok UAS Pemrograman Visual**.

---

## 1. Deskripsi Proyek

**Sistem Absensi Mahasiswa** memudahkan pengelolaan data mahasiswa, daftar mata kuliah, pencatatan kehadiran per pertemuan dan tanggal, hingga pemantauan persentase kehadiran dan ekspor rekap absensi secara persisten pada database relasional **SQL Server LocalDB**.

### Fitur Utama
- **Autentikasi & Registrasi Akun (`FrmLogin` & `FrmRegister` — Fitur Bonus):** Login petugas/dosen/mahasiswa beserta pendaftaran akun baru yang tersimpan ke database.
- **Dashboard Ringkasan (`FrmMain`):** Navigasi sidebar multi-form terpadu, 4 kartu statistik (Total Mahasiswa, Total Mata Kuliah, Total Kehadiran Hadir, Tingkat Kehadiran `%`), dan tabel absensi terbaru.
- **Manajemen Data Mahasiswa (`FrmMahasiswa`):** CRUD lengkap (`NIM`, `Nama`, `ProgramStudi`, `Angkatan`, `Email`, `NoHp`), validasi input & duplikasi NIM, pencarian real-time, filter Program Studi, konfirmasi `MessageBox`, serta proteksi Foreign Key.
- **Manajemen Mata Kuliah (`FrmMataKuliah`):** CRUD lengkap (`KodeMk`, `NamaMk`, `Sks`, `Semester`, `DosenPengampu`), validasi kode unik, SKS & semester, pencarian real-time, filter Semester, dan proteksi Foreign Key.
- **Pencatatan & Rekap Absensi (`FrmAbsensi`):** CRUD transaksi kehadiran (`Hadir`, `Izin`, `Sakit`, `Alpa`) berelasi `INNER JOIN` dengan Mahasiswa dan Mata Kuliah, validasi anti-duplikat absensi per hari, 4 kartu ringkasan status klikable, filter Mata Kuliah/Status/Rentang Tanggal, serta fitur bonus **Ekspor CSV**.

---

## 2. Teknologi

| Komponen | Teknologi |
| :--- | :--- |
| Bahasa Pemrograman | Visual Basic .NET (VB.NET) |
| Framework GUI | Windows Forms (.NET 10 Windows) |
| IDE | Microsoft Visual Studio |
| Database Utama | SQL Server Express LocalDB (`(LocalDB)\MSSQLLocalDB`) |
| Fallback Demo Lokal | SQLite Persisten (`localdata/AbsensiMahasiswa.db`) bila LocalDB belum terpasang |
| Akses Data | ADO.NET (`Microsoft.Data.SqlClient` + `Microsoft.Data.Sqlite`) |

---

## 3. Cara Menjalankan Aplikasi
1. Buka `AbsensiMahasiswa.slnx` di Visual Studio dan tekan **F5** (atau jalankan `dotnet run`).
2. Database `AbsensiMahasiswaDB` beserta 4 tabel dan data contoh otomatis dibuat saat pertama kali dibuka (atau jalankan manual `database/schema.sql` dan `database/seed.sql` di `(LocalDB)\MSSQLLocalDB`).
3. Login dengan akun demo:
   - **Admin:** `admin` / `admin123`
   - **Dosen:** `dosen` / `dosen123`
   - Atau klik **Daftar Akun** untuk membuat akun mahasiswa baru.

---

## 4. Dokumentasi & Pembagian Tugas Tim
- Panduan Git Workflow: [`docs/GIT_WORKFLOW.md`](docs/GIT_WORKFLOW.md)
- Desain Database & ERD: [`docs/database-schema.md`](docs/database-schema.md)
- Ketentuan tugas masing-masing anggota:
  - [`docs/tasks/habil.md`](docs/tasks/habil.md)
  - [`docs/tasks/annisa.md`](docs/tasks/annisa.md)
  - [`docs/tasks/sultan.md`](docs/tasks/sultan.md)
  - [`docs/tasks/tiwy.md`](docs/tasks/tiwy.md)

