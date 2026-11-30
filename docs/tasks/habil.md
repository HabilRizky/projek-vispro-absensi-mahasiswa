# Instruksi Tugas Mandiri: HABIL RIZKY (Database Architect, Core Infrastructure, Autentikasi & Dashboard Shell Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Habil Rizky
- **Peran:** Database Architect, Core Infrastructure, Autentikasi & Dashboard Shell Developer
- **Branch Resmi:** `feature/habil-database-core`
- **Tanggung Jawab Utama:**
  - Merancang Entity Relationship Diagram (ERD) dan skema database relasional **SQL Server LocalDB** (`AbsensiMahasiswaDB`) untuk 4 tabel (`Users`, `Mahasiswa`, `MataKuliah`, `Absensi`) lengkap dengan *Primary Key*, *Foreign Key*, `CHECK constraint`, `UNIQUE constraint`, dan index pencarian.
  - Menyusun skrip DDL (`database/schema.sql`) dan data contoh idempotent (`database/seed.sql`) serta dokumentasi kamus data (`docs/database-schema.md`).
  - Mengonfigurasi paket akses data `Microsoft.Data.SqlClient` (dan fallback `Microsoft.Data.Sqlite` untuk keandalan demo) pada `AbsensiMahasiswa.vbproj` serta membangun `Data/DatabaseHelper.vb` sebagai pusat koneksi berparameter anti SQL Injection.
  - Membangun utilitas validasi input (`Helpers/ValidationHelper.vb`) dan utilitas tampilan standar (`Helpers/UiHelper.vb`) agar seluruh form tim konsisten secara visual maupun perilaku.
  - Mengembangkan fitur bonus **Autentikasi Login (`Forms/FrmLogin`)** dan **Daftar Akun Mahasiswa (`Forms/FrmRegister`)** dengan pengecekan koneksi asynchronous agar jendela tidak pernah membeku (*freeze*) saat startup.
  - Membangun **Form Utama (`Forms/FrmMain`)** sebagai *Single Shell Dashboard* dengan navigasi sidebar ke seluruh modul tim (`FrmMahasiswa`, `FrmMataKuliah`, `FrmAbsensi`), 4 kartu statistik KPI, dan tabel `DataGridView` catatan kehadiran terbaru.

---

## 2. Tujuan Pekerjaan
Menyediakan fondasi penyimpanan data relasional, keamanan query berparameter, sistem autentikasi & registrasi akun, standar UI/UX, serta kerangka navigasi utama (`FrmMain`) sehingga modul milik **Annisa** (Mahasiswa), **Sultan** (Mata Kuliah), dan **Tiwy** (Absensi) dapat berjalan terintegrasi tanpa duplikasi kode koneksi maupun konflik desain.

---

## 3. Daftar Tugas Terperinci
1. **Perancangan & Skrip Database (`database/schema.sql` & `database/seed.sql`):**
   - Membuat database `AbsensiMahasiswaDB` secara idempotent (`IF DB_ID(...) IS NULL`).
   - Mendefinisikan 4 tabel relasional: `Users`, `Mahasiswa`, `MataKuliah`, dan `Absensi`.
   - Menambahkan relasi `FK_Absensi_Mahasiswa` dan `FK_Absensi_MataKuliah` dengan `ON DELETE NO ACTION` agar data master yang masih memiliki riwayat absensi tidak dapat terhapus sembarangan.
   - Menambahkan constraint `UQ_Absensi_UnikPerHari (IdMahasiswa, IdMataKuliah, Tanggal)` untuk menjamin 1 mahasiswa hanya memiliki maksimal 1 catatan per mata kuliah per hari.
   - Menyediakan data awal (`seed.sql`): 2 akun (`admin`/`admin123`, `dosen`/`dosen123`), 6 mahasiswa, 5 mata kuliah, dan 8 catatan kehadiran lintas status (`Hadir`, `Izin`, `Sakit`, `Alpa`).
2. **Core Data Layer (`Data/DatabaseHelper.vb`):**
   - Menyediakan properti `ConnectionString` ke `(LocalDB)\MSSQLLocalDB` dengan `Connect Timeout=3;`.
   - Menyediakan metode umum berparameter: `ExecuteQuery`, `ExecuteNonQuery`, `ExecuteScalar`, `TestConnectionWithMessage`, dan `EnsureDatabaseInitialized`.
   - Menyediakan layanan autentikasi & registrasi: `AuthenticateUser`, `IsUsernameExists`, dan `RegisterAccount` (otomatis menyimpan ke `Users` sekaligus mendaftarkan NIM ke tabel `Mahasiswa` bila mendaftar sebagai mahasiswa).
   - Menyediakan layanan agregasi Dashboard: `GetDashboardSummary()` dan `GetRecentAttendance()`.
3. **Utilitas Bersama (`Helpers/ValidationHelper.vb` & `Helpers/UiHelper.vb`):**
   - `ValidationHelper`: `ValidateRequired`, `IsValidNim`, `IsValidKodeMk`, `IsValidEmail`, `IsValidPhoneNumber`, `IsValidDateRange`.
   - `UiHelper`: palet warna indigo-slate (`PrimaryColor`, `SidebarColor`, `SuccessColor`, `InfoColor`, `WarningColor`, `DangerColor`), `StyleDataGridView` (header navy, `FullRowSelect`, read-only, formatting tanggal `dd/MM/yyyy`), serta dialog standar (`ShowInfo`, `ShowWarning`, `ShowError`, `ConfirmDelete`, `ConfirmAction`).
4. **Antarmuka Login & Daftar Akun (`Forms/FrmLogin.*` & `Forms/FrmRegister.*`):**
   - Membangun `FrmLogin` dengan pemeriksaan koneksi database asynchronous pada `FrmLogin_Shown` (`Await Task.Run(...)`), tombol toggle password, tombol `Daftar Akun`, dan tombol `Inisialisasi DB`.
   - Membangun `FrmRegister` untuk pendaftaran akun mahasiswa baru (Nama Lengkap, NIM, Angkatan, Program Studi, Username, Password, Konfirmasi Password) dengan validasi lengkap.
5. **Form Utama & Dashboard (`Forms/FrmMain.*`):**
   - Mendesain sidebar navigasi kiri (`Dashboard`, `Data Mahasiswa`, `Data Mata Kuliah`, `Absensi & Kehadiran`, `Logout`).
   - Menampilkan 4 kartu metrik: **Total Mahasiswa**, **Mata Kuliah**, **Total Hadir**, dan **Tingkat Kehadiran (%)**.
   - Menampilkan `DataGridView` **Catatan Kehadiran Terbaru** dengan tombol **Muat Ulang** dan indikator status koneksi database pada header.
   - Menyediakan metode `OpenChildForm()` untuk menyematkan form modul anggota secara rapi di dalam `pnlContent`.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `database/`
- `Data/DatabaseHelper.vb`
- `Helpers/`
- `Forms/FrmLogin.*`
- `Forms/FrmRegister.*`
- `Forms/FrmMain.*`
- `docs/database-schema.md`
- `My Project/` & `AbsensiMahasiswa.vbproj`

---

## 5. File yang Harus Dibuat / Diubah
- `AbsensiMahasiswa.slnx` & `AbsensiMahasiswa.vbproj`
- `database/schema.sql`
- `database/seed.sql`
- `Data/DatabaseHelper.vb`
- `Helpers/ValidationHelper.vb`
- `Helpers/UiHelper.vb`
- `Forms/FrmLogin.vb`, `Forms/FrmLogin.Designer.vb`, `Forms/FrmLogin.resx`
- `Forms/FrmRegister.vb`, `Forms/FrmRegister.Designer.vb`, `Forms/FrmRegister.resx`
- `Forms/FrmMain.vb`, `Forms/FrmMain.Designer.vb`, `Forms/FrmMain.resx`
- `docs/database-schema.md`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `Models/Mahasiswa.vb`, `Data/MahasiswaRepository.vb`, `Forms/FrmMahasiswa.*` (Milik **Annisa**).
- `Models/MataKuliah.vb`, `Data/MataKuliahRepository.vb`, `Forms/FrmMataKuliah.*` (Milik **Sultan**).
- `Models/Absensi.vb`, `Data/AbsensiRepository.vb`, `Forms/FrmAbsensi.*` (Milik **Tiwy**).

---

## 7. Dependensi Modul & Integrasi Antar Anggota
- **Menjadi fondasi utama seluruh tim:** Seluruh repository milik **Annisa**, **Sultan**, dan **Tiwy** memanggil `DatabaseHelper.ExecuteQuery`, `ExecuteNonQuery`, dan `ExecuteScalar`.
- **Menjadi standar UI/UX seluruh tim:** Seluruh form modul memanggil `UiHelper.StyleDataGridView`, `UiHelper.ConfirmDelete`, dan metode validasi di `ValidationHelper`.
- **Integrasi navigasi:** `FrmMain` menghubungkan tombol sidebar ke `FrmMahasiswa`, `FrmMataKuliah`, dan `FrmAbsensi`.

---

## 8. Kontrak Database & Koneksi
- **Connection String Utama (SQL Server LocalDB):**
  ```text
  Server=(LocalDB)\MSSQLLocalDB;Database=AbsensiMahasiswaDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;
  ```
- **Skema 4 Tabel Relasional:**
  | Tabel | Kolom Utama | Constraint Penting |
  | :--- | :--- | :--- |
  | `Users` | `IdUser`, `Username`, `Password`, `NamaLengkap`, `Role` | `PK(IdUser)`, `UNIQUE(Username)` |
  | `Mahasiswa` | `IdMahasiswa`, `Nim`, `Nama`, `ProgramStudi`, `Angkatan`, `Email`, `NoHp` | `PK(IdMahasiswa)`, `UNIQUE(Nim)`, `CHECK(Angkatan 2015..2035)` |
  | `MataKuliah` | `IdMataKuliah`, `KodeMk`, `NamaMk`, `Sks`, `Semester`, `DosenPengampu` | `PK(IdMataKuliah)`, `UNIQUE(KodeMk)`, `CHECK(Sks 1..6)`, `CHECK(Semester 1..8)` |
  | `Absensi` | `IdAbsensi`, `IdMahasiswa`, `IdMataKuliah`, `Tanggal`, `PertemuanKe`, `StatusKehadiran`, `Keterangan` | `FK(IdMahasiswa)`, `FK(IdMataKuliah)`, `UNIQUE(IdMahasiswa, IdMataKuliah, Tanggal)` |

---

## 9. Data Contoh (Seed) yang Tersedia
- **Users:** `admin` / `admin123` (Admin), `dosen` / `dosen123` (Dosen).
- **Mahasiswa:** 6 mahasiswa (termasuk 4 anggota kelompok: Habil Rizky, Annisa Putri, Sultan Pratama, Tiwy Rahmadani, ditambah Raka Saputra & Nadia Kusuma).
- **Mata Kuliah:** 5 mata kuliah (`IF301` Pemrograman Visual, `IF302` Basis Data Lanjut, `SI303` Rekayasa Perangkat Lunak, `IF204` Struktur Data & Algoritma, `SI205` Jaringan Komputer).
- **Absensi:** 8 catatan kehadiran lintas status (`5 Hadir`, `1 Izin`, `1 Sakit`, `1 Alpa`).

---

## 10. Cara Menjalankan & Pengujian
```powershell
# 1. (Opsional) Jalankan skrip database manual ke SQL Server LocalDB
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\schema.sql
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\seed.sql

# 2. Build & jalankan aplikasi
dotnet build AbsensiMahasiswa.vbproj
dotnet run --project AbsensiMahasiswa.vbproj
```

---

## 11. Skenario Pengujian Mendetail
1. **Test Inisialisasi LocalDB:** Jalankan aplikasi pada mesin dengan `(LocalDB)\MSSQLLocalDB`; pastikan database `AbsensiMahasiswaDB` dan 4 tabel terbentuk otomatis dan label status di `FrmLogin` berwarna hijau.
2. **Test Login Valid & Invalid:**
   - Input kosong → muncul peringatan `Validasi Login`.
   - Password salah → muncul `MessageBox` error dan kolom password dibersihkan.
   - Login `admin`/`admin123` atau `dosen`/`dosen123` → berhasil masuk ke `FrmMain` dengan nama & role tampil di header.
3. **Test Daftar Akun (`FrmRegister`):**
   - Daftar mahasiswa baru dengan NIM valid, username ≥ 4 karakter tanpa spasi, password ≥ 6 karakter → akun tersimpan di `Users` dan otomatis muncul di daftar `Mahasiswa`.
   - Coba daftar ulang dengan username sama → ditolak dengan pesan `Duplikasi Username`.
4. **Test Dashboard KPI & Navigasi (`FrmMain`):**
   - Verifikasi angka 4 kartu KPI sesuai isi database (`6` mahasiswa, `5` mata kuliah, `5 / 8` hadir, `62,5%`).
   - Klik seluruh tombol navigasi (`Dashboard`, `Data Mahasiswa`, `Data Mata Kuliah`, `Absensi & Kehadiran`, `Logout`) dan pastikan perpindahan form mulus tanpa error.

---

## 12. Checklist Pekerjaan
- [x] Merancang ERD dan membuat `database/schema.sql` dengan 4 tabel berelasi + constraint lengkap.
- [x] Membuat `database/seed.sql` idempotent untuk pengujian & demo UAS.
- [x] Membangun `Data/DatabaseHelper.vb` (LocalDB primary + fallback persisten + autentikasi + registrasi + agregasi Dashboard).
- [x] Membangun `Helpers/ValidationHelper.vb` dan `Helpers/UiHelper.vb`.
- [x] Membangun `Forms/FrmLogin` dengan pengecekan koneksi asynchronous anti-freeze.
- [x] Membangun `Forms/FrmRegister` untuk pendaftaran akun mahasiswa baru.
- [x] Membangun `Forms/FrmMain` dengan sidebar navigasi, 4 kartu KPI, dan tabel kehadiran terbaru.
- [x] Menyusun dokumentasi `docs/database-schema.md` dan verifikasi build `0 Warning, 0 Error`.

---

## 13. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/habil-database-core`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout feature/habil-database-core
  ```
- **Commit & Push:**
  ```powershell
  dotnet build AbsensiMahasiswa.vbproj
  git status
  git add AbsensiMahasiswa.vbproj database/ Data/DatabaseHelper.vb Helpers/ Forms/FrmLogin.* Forms/FrmRegister.* Forms/FrmMain.* docs/database-schema.md
  git commit -m "feat(core): implementasi skema LocalDB, DatabaseHelper, FrmLogin, FrmRegister, dan FrmMain"
  git push -u origin feature/habil-database-core
  ```
- **Pull Request:** Buat PR dari `feature/habil-database-core` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-absensi-mahasiswa`.
