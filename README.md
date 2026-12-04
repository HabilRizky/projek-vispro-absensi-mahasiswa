# Sistem Absensi Mahasiswa (VB.NET Windows Forms)

Aplikasi desktop **Sistem Absensi Mahasiswa** berbasis **Visual Basic .NET (VB.NET)**, **Windows Forms (.NET 10)**, dan **SQL Server LocalDB** untuk memenuhi **Proyek Kelompok UAS Pemrograman Visual**.

---

## 1. Deskripsi Proyek

**Sistem Absensi Mahasiswa** memudahkan pengelolaan data mahasiswa, daftar mata kuliah, pencatatan kehadiran per pertemuan dan tanggal, hingga pemantauan persentase kehadiran dan ekspor rekap absensi secara persisten pada database relasional **SQL Server LocalDB**.

### Fitur Utama
- **Autentikasi, Registrasi, RBAC & Ubah Password (`FrmLogin`, `FrmRegister`, `FrmUbahPassword`):** Login multi-role (`Admin`, `Dosen`, `Mahasiswa`) dengan kontrol hak akses otomatis (Role-Based Access Control), pendaftaran akun mahasiswa baru, dan dialog ganti password mandiri.
- **Dashboard Analitik & Aksi Cepat (`FrmMain`):** Navigasi sidebar terpadu, jam & tanggal real-time, pintasan keyboard (`Ctrl+1..7`, `F5`), 4 kartu statistik KPI, **grafik distribusi status kehadiran**, indikator **peringatan kelayakan UAS (<75%)**, panel **Aksi Cepat**, dan tabel absensi terbaru ber-badge warna.
- **Manajemen Data Mahasiswa (`FrmMahasiswa` & `FrmDetailMahasiswa`):** CRUD lengkap (`NIM`, `Nama`, `ProgramStudi`, `Angkatan`, `Email`, `NoHp`), validasi input & duplikasi NIM, pencarian real-time, filter Program Studi & **Angkatan**, **Impor CSV massal**, **Ekspor CSV**, **kartu riwayat kehadiran per mahasiswa (double-click / tombol Riwayat Absen)**, serta proteksi Foreign Key.
- **Manajemen Mata Kuliah (`FrmMataKuliah`):** CRUD lengkap (`KodeMk`, `NamaMk`, `Sks`, `Semester`, `DosenPengampu`), validasi kode unik, pencarian real-time, filter Semester, perhitungan **Total SKS**, **Ekspor CSV**, dan proteksi Foreign Key.
- **Jadwal Perkuliahan (`FrmJadwalKuliah`):** CRUD jadwal per hari, jam mulai–selesai, ruangan, dan kelas; **deteksi bentrok ruangan & waktu otomatis**; ekspor CSV; serta tombol **Mulai Absensi Kelas** yang langsung membuka absensi massal untuk mata kuliah tersebut.
- **Pencatatan Absensi Individual (`FrmAbsensi`):** CRUD transaksi kehadiran (`Hadir`, `Izin`, `Sakit`, `Alpa`) berelasi `INNER JOIN`, validasi anti-duplikat harian, 4 kartu status klikable, filter MK/Status/**Pertemuan Ke**/Rentang Tanggal, **Pratinjau & Cetak Laporan**, pintasan Absensi Massal, dan **Ekspor CSV**.
- **Absensi Massal Per Kelas (`FrmAbsensiMassal`):** Pencatatan kehadiran seluruh mahasiswa satu kelas dalam satu layar dengan tombol cepat (`Semua Hadir`, `Semua Izin`, `Semua Alpa`), pra-isi data tersimpan (auto insert/update), filter Prodi, dan penghitung status real-time.
- **Rekap, Analitik Grafik & Kelayakan UAS (`FrmRekapLaporan`):**
  - Rekap persentase kehadiran per mahasiswa dengan deteksi otomatis status **Memenuhi UAS (>=75%)** vs **Peringatan (<75%)**.
  - Tab **Analitik & Grafik Per Mata Kuliah** dengan grafik batang GDI+ dan garis batas UAS 75%.
  - **Pratinjau & Cetak Laporan (`PrintPreviewDialog`)**, **Ekspor CSV**, serta **Ekspor Laporan HTML Siap Cetak**.
- **Manajemen Pengguna (`FrmManajemenUser` — Khusus Admin):** Tambah/ubah akun Admin, Dosen, dan Mahasiswa, reset password, serta proteksi agar Admin terakhir dan akun aktif tidak dapat dihapus.
- **Log Aktivitas & Backup Data Sistem (`FrmLogAktivitas`):** Audit trail otomatis seluruh aktivitas pengguna (login, CRUD, ekspor, backup) beserta filter modul, ekspor log CSV, dan **Backup Data Sistem** (mencadangkan seluruh tabel ke folder lokal).

---

## 2. Teknologi

| Komponen | Teknologi |
| :--- | :--- |
| Bahasa Pemrograman | Visual Basic .NET (VB.NET) |
| Framework GUI | Windows Forms (.NET 10 Windows) |
| IDE | Microsoft Visual Studio |
| Database Online (Multi-Laptop) | **PostgreSQL Online** (Neon.tech / Supabase / Aiven) & **SQL Server Online** (MonsterASP / Somee / Azure) via `dbconfig.json` / tombol **Pengaturan DB** |
| Database Lokal Utama | SQL Server Express LocalDB (`(LocalDB)\MSSQLLocalDB`) |
| Fallback Offline Lokal | SQLite Persisten (`localdata/AbsensiMahasiswa.db`) bila LocalDB belum terpasang |
| Akses Data | ADO.NET (`Microsoft.Data.SqlClient` + `Npgsql` + `Microsoft.Data.Sqlite`) |

---

## 3. Cara Menjalankan Aplikasi
1. Buka `AbsensiMahasiswa.slnx` di Visual Studio dan tekan **F5** (atau jalankan `dotnet run`), atau klik 2x file standalone `AbsensiMahasiswa.exe`.
2. Database beserta 6 tabel dan data contoh otomatis dibuat saat pertama kali dibuka.
3. **Untuk memakai Database Online bersama tim (beda laptop, data sinkron real-time):**
   - Buat database PostgreSQL gratis di [neon.tech](https://neon.tech) atau [supabase.com](https://supabase.com) (tanpa kartu kredit), lalu salin Connection URI (`postgresql://...`).
   - Di layar Login, klik **Pengaturan DB** → pilih **PostgreSQL Online** → tempel URI → klik **Tes & Inisialisasi DB** → **Simpan & Terapkan**.
   - File `dbconfig.json` otomatis tersimpan di sebelah `AbsensiMahasiswa.exe` dan bisa langsung dibagikan bersama `.exe` ke anggota tim lain.
4. Login dengan akun demo:
   - **Admin:** `admin` / `admin123`
   - **Dosen:** `dosen` / `dosen123`
   - Atau klik **Daftar Akun** untuk membuat akun mahasiswa baru.

### Build Standalone `.exe` (Tanpa Install .NET / Visual Studio)
```powershell
dotnet publish AbsensiMahasiswa.vbproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o publish\PRESENSIKU-Portable
```

---

## 4. Dokumentasi & Pembagian Tugas Tim
- Panduan Git Workflow: [`docs/GIT_WORKFLOW.md`](docs/GIT_WORKFLOW.md)
- Desain Database & ERD: [`docs/database-schema.md`](docs/database-schema.md)
- Ketentuan tugas masing-masing anggota:
  - [`docs/tasks/habil.md`](docs/tasks/habil.md)
  - [`docs/tasks/annisa.md`](docs/tasks/annisa.md)
  - [`docs/tasks/sultan.md`](docs/tasks/sultan.md)
  - [`docs/tasks/tiwy.md`](docs/tasks/tiwy.md)

