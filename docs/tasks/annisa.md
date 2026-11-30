# Instruksi Tugas Mandiri: ANNISA (Master Data Mahasiswa Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Annisa
- **Peran:** Master Data Mahasiswa Developer
- **Branch Resmi:** `feature/annisa-mahasiswa`
- **Tanggung Jawab Utama:**
  - Mengembangkan kelas entitas data mahasiswa (`Models/Mahasiswa.vb`) sesuai struktur kolom tabel `Mahasiswa` di SQL Server LocalDB.
  - Mengembangkan layer repository CRUD berparameter (`Data/MahasiswaRepository.vb`) yang mencakup tampil data, pencarian real-time, filter Program Studi, tambah, ubah, hapus, pengecekan duplikasi NIM, serta pengecekan ketergantungan Foreign Key pada tabel `Absensi`.
  - Mendesain dan mengimplementasikan antarmuka Windows Forms untuk pengelolaan data mahasiswa (`Forms/FrmMahasiswa.*`) dengan tata letak rapi, label jelas, dan `DataGridView`.
  - Menerapkan validasi input lengkap, konfirmasi `MessageBox` saat operasi hapus, dan proteksi integritas relasi data.
  - Menyiapkan dokumentasi rancangan GUI, skenario pengujian, dan screenshot halaman Mahasiswa untuk laporan akhir PDF.

---

## 2. Tujuan Pekerjaan
Menyediakan modul pengelolaan data master mahasiswa yang terstruktur, tervalidasi, mudah dicari/difilter, dan tersimpan secara persisten di SQL Server LocalDB sehingga daftar mahasiswa siap dipilih pada modul **Pencatatan Absensi (`FrmAbsensi`)** milik **Tiwy**.

---

## 3. Daftar Tugas Terperinci
1. **Model Entitas (`Models/Mahasiswa.vb`):**
   - Mendefinisikan properti: `IdMahasiswa As Integer`, `Nim As String`, `Nama As String`, `ProgramStudi As String`, `Angkatan As Integer`, `Email As String`, dan `NoHp As String`.
2. **Repository CRUD (`Data/MahasiswaRepository.vb`):**
   - `GetAll(Optional keyword As String = "", Optional programStudi As String = "Semua") As DataTable` — membaca daftar mahasiswa terurut berdasarkan `Nim ASC`, mendukung pencarian lintas kolom (`Nim`, `Nama`, `Email`) serta filter `ProgramStudi`.
   - `Insert(mhs As Mahasiswa) As Boolean` — menambahkan data mahasiswa baru menggunakan `SqlParameter`.
   - `Update(mhs As Mahasiswa) As Boolean` — memperbarui data mahasiswa berdasarkan `IdMahasiswa`.
   - `Delete(idMahasiswa As Integer) As Boolean` — menghapus data mahasiswa berdasarkan `IdMahasiswa`.
   - `IsNimExists(nim As String, Optional excludeId As Integer = 0) As Boolean` — mencegah penyimpanan NIM ganda baik saat Tambah maupun Ubah.
   - `HasAbsensi(idMahasiswa As Integer) As Boolean` — memeriksa apakah mahasiswa sudah tercatat pada tabel `Absensi` sebelum diizinkan dihapus.
3. **Desain & Logika Antarmuka (`Forms/FrmMahasiswa.vb` & `Forms/FrmMahasiswa.Designer.vb`):**
   - Panel input dengan kontrol: `txtNim`, `txtNama`, `cmbProdi` (`Teknik Informatika`, `Sistem Informasi`, `Ilmu Komputer`, `Teknik Komputer`), `numAngkatan` (`2015`–`2035`), `txtEmail`, dan `txtNoHp`.
   - Tombol aksi terstandar: `btnTambah`, `btnUbah`, `btnHapus`, dan `btnBersihkan`.
   - Panel pencarian & filter: `txtCari` (pencarian otomatis saat mengetik), `cmbFilterProdi` (`Semua` + daftar prodi), tombol `btnResetCari`, serta label penghitung jumlah baris `lblJumlahData`.
   - Tabel `dgvMahasiswa` bergaya `UiHelper.StyleDataGridView` (`FullRowSelect`, read-only) dengan event `CellClick` untuk memuat baris terpilih ke form input.
4. **Validasi & Konfirmasi:**
   - Wajib isi: `NIM` dan `Nama Mahasiswa`.
   - Format `NIM`: 6–20 karakter alfanumerik (`ValidationHelper.IsValidNim`) dan tidak boleh duplikat.
   - Format `Email` (jika diisi): valid sesuai pola email (`ValidationHelper.IsValidEmail`).
   - Format `No. HP` (jika diisi): 10–15 digit angka (`ValidationHelper.IsValidPhoneNumber`).
   - Konfirmasi `UiHelper.ConfirmDelete` sebelum hapus dan blokir penghapusan bila `HasAbsensi()` bernilai `True`.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `Models/Mahasiswa.vb`
- `Data/MahasiswaRepository.vb`
- `Forms/FrmMahasiswa.*`

---

## 5. File yang Harus Dibuat / Diubah
- `Models/Mahasiswa.vb`
- `Data/MahasiswaRepository.vb`
- `Forms/FrmMahasiswa.vb`
- `Forms/FrmMahasiswa.Designer.vb`
- `Forms/FrmMahasiswa.resx`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmLogin.*`, `Forms/FrmRegister.*`, `Forms/FrmMain.*` (Milik **Habil Rizky**).
- `Models/MataKuliah.vb`, `Data/MataKuliahRepository.vb`, `Forms/FrmMataKuliah.*` (Milik **Sultan**).
- `Models/Absensi.vb`, `Data/AbsensiRepository.vb`, `Forms/FrmAbsensi.*` (Milik **Tiwy**).

---

## 7. Dependensi Modul & Integrasi Antar Anggota
- **Bergantung pada Habil:** Menggunakan `DatabaseHelper`, `ValidationHelper`, `UiHelper`, serta definisi tabel `Mahasiswa` di `database/schema.sql`.
- **Digunakan oleh Tiwy:** `FrmAbsensi` memanggil `MahasiswaRepository.GetAll()` untuk mengisi `cmbMahasiswa` (menampilkan format `NIM - Nama`). Pastikan kolom `IdMahasiswa`, `Nim`, dan `Nama` selalu dikembalikan oleh `GetAll()`.

---

## 8. Kontrak Tabel & Method Repository
Mengacu pada tabel `Mahasiswa` di `AbsensiMahasiswaDB`:

| Kolom | Tipe SQL | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdMahasiswa` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID otomatis |
| `Nim` | `NVARCHAR(20)` | `NOT NULL, UNIQUE` | Nomor Induk Mahasiswa |
| `Nama` | `NVARCHAR(100)` | `NOT NULL` | Nama lengkap mahasiswa |
| `ProgramStudi` | `NVARCHAR(80)` | `NOT NULL` | Nama program studi |
| `Angkatan` | `INT` | `NOT NULL, CHECK (2015..2035)` | Tahun masuk |
| `Email` | `NVARCHAR(120)` | `NULL` | Alamat email kampus |
| `NoHp` | `NVARCHAR(20)` | `NULL` | Nomor telepon/WhatsApp |

---

## 9. Data Contoh (Seed) yang Tersedia
Database awal memuat 6 mahasiswa lintas 3 Program Studi (`Teknik Informatika`, `Sistem Informasi`, `Ilmu Komputer`) dan 2 angkatan (`2023`, `2024`) untuk langsung menguji tampilan tabel, pencarian, dan filter.

---

## 10. Cara Menjalankan & Pengujian
```powershell
git fetch origin
git merge origin/main
dotnet build AbsensiMahasiswa.vbproj
dotnet run --project AbsensiMahasiswa.vbproj
```

---

## 11. Skenario Pengujian Mendetail
1. **Test Tampil Data:** Buka menu **Data Mahasiswa**, pastikan seluruh 6 mahasiswa seed tampil rapi di `dgvMahasiswa` tanpa menampilkan kolom teknis `IdMahasiswa`.
2. **Test Validasi Input:**
   - Klik `Tambah` dengan NIM/Nama kosong → ditolak dengan peringatan `Validasi Mahasiswa`.
   - Masukkan NIM `< 6` karakter atau email tanpa `@` atau No. HP berisi huruf → ditolak.
   - Masukkan NIM yang sudah ada (`230101001`) → ditolak dengan pesan `Duplikasi NIM`.
3. **Test Tambah & Persistensi:** Tambah mahasiswa baru (`240999001`, *Uji Mahasiswa*) → tutup dan buka ulang aplikasi → data tetap tersimpan di LocalDB.
4. **Test Ubah Data:** Klik baris mahasiswa di tabel, ubah nama/prodi/email, klik `Ubah` → data terbarui pada database dan tabel.
5. **Test Pencarian & Filter Prodi:** Ketik `"Annisa"` atau `"230101"` pada `txtCari`, lalu ubah `cmbFilterProdi` ke `"Sistem Informasi"` → tabel menyaring hasil secara akurat dan `lblJumlahData` ikut berubah.
6. **Test Hapus & Proteksi Foreign Key:**
   - Coba hapus mahasiswa yang sudah memiliki catatan absensi (mis. `230101001`) → muncul peringatan `Proteksi Relasi Data` dan penghapusan dibatalkan.
   - Hapus mahasiswa baru yang belum punya absensi → muncul konfirmasi `MessageBox (Yes/No)`, klik `Yes` → data terhapus.

---

## 12. Checklist Pekerjaan
- [x] Membuat `Models/Mahasiswa.vb`.
- [x] Membuat `Data/MahasiswaRepository.vb` (`GetAll`, `Insert`, `Update`, `Delete`, `IsNimExists`, `HasAbsensi`).
- [x] Mendesain & mengimplementasikan `Forms/FrmMahasiswa` dengan tata letak rapi dan `DataGridView`.
- [x] Menerapkan validasi NIM unik, format email, dan format No. HP.
- [x] Menerapkan pencarian real-time dan filter Program Studi.
- [x] Menerapkan konfirmasi `MessageBox` saat hapus dan proteksi Foreign Key.
- [x] Menyiapkan screenshot halaman Mahasiswa dan hasil pengujian untuk laporan PDF.

---

## 13. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/annisa-mahasiswa`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout feature/annisa-mahasiswa
  ```
- **Commit & Push:**
  ```powershell
  dotnet build AbsensiMahasiswa.vbproj
  git status
  git add Models/Mahasiswa.vb Data/MahasiswaRepository.vb Forms/FrmMahasiswa.*
  git commit -m "feat(mahasiswa): implementasi CRUD, validasi NIM, pencarian, dan filter prodi"
  git push -u origin feature/annisa-mahasiswa
  ```
- **Pull Request:** Buat PR dari `feature/annisa-mahasiswa` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-absensi-mahasiswa`.
