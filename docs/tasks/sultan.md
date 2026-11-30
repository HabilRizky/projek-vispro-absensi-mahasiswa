# Instruksi Tugas Mandiri: SULTAN (Master Data Mata Kuliah Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Sultan
- **Peran:** Master Data Mata Kuliah Developer
- **Branch Resmi:** `feature/sultan-matakuliah`
- **Tanggung Jawab Utama:**
  - Mengembangkan kelas entitas data mata kuliah (`Models/MataKuliah.vb`) sesuai struktur kolom tabel `MataKuliah` pada SQL Server LocalDB.
  - Mengembangkan layer repository CRUD berparameter (`Data/MataKuliahRepository.vb`) termasuk pencarian multi-kolom, filter Semester, pengecekan duplikasi Kode MK, dan pengecekan relasi Foreign Key pada tabel `Absensi`.
  - Mendesain dan mengimplementasikan antarmuka Windows Forms untuk pengelolaan katalog mata kuliah (`Forms/FrmMataKuliah.*`).
  - Menerapkan validasi Kode MK, bobot SKS (1–6), Semester (1–8), nama dosen pengampu, konfirmasi `MessageBox` saat hapus, dan proteksi relasi data.
  - Menyiapkan dokumentasi rancangan fitur, hasil uji, dan screenshot modul Mata Kuliah untuk laporan akhir PDF.

---

## 2. Tujuan Pekerjaan
Menyediakan katalog master mata kuliah yang rapi, tervalidasi, dan persisten di SQL Server LocalDB agar seluruh daftar mata kuliah aktif beserta kode dan dosennya dapat langsung digunakan oleh modul **Pencatatan Absensi (`FrmAbsensi`)** milik **Tiwy**.

---

## 3. Daftar Tugas Terperinci
1. **Model Entitas (`Models/MataKuliah.vb`):**
   - Mendefinisikan properti: `IdMataKuliah As Integer`, `KodeMk As String`, `NamaMk As String`, `Sks As Integer`, `Semester As Integer`, dan `DosenPengampu As String`.
2. **Repository CRUD (`Data/MataKuliahRepository.vb`):**
   - `GetAll(Optional keyword As String = "", Optional semesterFilter As Integer = 0) As DataTable` — membaca daftar mata kuliah terurut berdasarkan `Semester ASC, KodeMk ASC`, mendukung pencarian pada `KodeMk`, `NamaMk`, `DosenPengampu`, serta filter Semester (`1`–`8`).
   - `Insert(mk As MataKuliah) As Boolean` — menambahkan mata kuliah baru (otomatis menormalisasi `KodeMk` menjadi huruf kapital).
   - `Update(mk As MataKuliah) As Boolean` — memperbarui data mata kuliah berdasarkan `IdMataKuliah`.
   - `Delete(idMataKuliah As Integer) As Boolean` — menghapus mata kuliah berdasarkan `IdMataKuliah`.
   - `IsKodeMkExists(kodeMk As String, Optional excludeId As Integer = 0) As Boolean` — mencegah Kode MK ganda.
   - `HasAbsensi(idMataKuliah As Integer) As Boolean` — memeriksa apakah mata kuliah sudah digunakan pada tabel `Absensi`.
3. **Desain & Logika Antarmuka (`Forms/FrmMataKuliah.vb` & `Forms/FrmMataKuliah.Designer.vb`):**
   - Panel input dengan kontrol: `txtKodeMk`, `txtNamaMk`, `numSks` (`1`–`6`), `numSemester` (`1`–`8`), dan `txtDosen`.
   - Tombol aksi: `btnTambah`, `btnUbah`, `btnHapus`, dan `btnBersihkan`.
   - Panel pencarian & filter: `txtCari`, `cmbFilterSemester` (`Semua`, `1`–`8`), tombol `btnResetCari`, serta label `lblJumlahData`.
   - Tabel `dgvMataKuliah` bergaya `UiHelper.StyleDataGridView` dengan rata tengah untuk kolom `SKS` dan `Semester`.
4. **Validasi & Konfirmasi:**
   - Wajib isi: `Kode MK`, `Nama Mata Kuliah`, dan `Dosen Pengampu`.
   - Format `Kode MK`: 3–20 karakter huruf/angka/tanda hubung (`ValidationHelper.IsValidKodeMk`) dan unik.
   - Rentang `SKS` wajib `1–6` dan `Semester` wajib `1–8`.
   - Konfirmasi `UiHelper.ConfirmDelete` sebelum hapus serta larangan penghapusan bila `HasAbsensi()` bernilai `True`.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `Models/MataKuliah.vb`
- `Data/MataKuliahRepository.vb`
- `Forms/FrmMataKuliah.*`

---

## 5. File yang Harus Dibuat / Diubah
- `Models/MataKuliah.vb`
- `Data/MataKuliahRepository.vb`
- `Forms/FrmMataKuliah.vb`
- `Forms/FrmMataKuliah.Designer.vb`
- `Forms/FrmMataKuliah.resx`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmLogin.*`, `Forms/FrmRegister.*`, `Forms/FrmMain.*` (Milik **Habil Rizky**).
- `Models/Mahasiswa.vb`, `Data/MahasiswaRepository.vb`, `Forms/FrmMahasiswa.*` (Milik **Annisa**).
- `Models/Absensi.vb`, `Data/AbsensiRepository.vb`, `Forms/FrmAbsensi.*` (Milik **Tiwy**).

---

## 7. Dependensi Modul & Integrasi Antar Anggota
- **Bergantung pada Habil:** Menggunakan `DatabaseHelper`, `ValidationHelper`, `UiHelper`, serta definisi tabel `MataKuliah` di `database/schema.sql`.
- **Digunakan oleh Tiwy:** `FrmAbsensi` memanggil `MataKuliahRepository.GetAll()` untuk mengisi `cmbMataKuliah` (input absensi) sekaligus `cmbFilterMk` (filter tabel absensi). Pastikan kolom `IdMataKuliah`, `KodeMk`, dan `NamaMk` selalu tersedia.

---

## 8. Kontrak Tabel & Method Repository
Mengacu pada tabel `MataKuliah` di `AbsensiMahasiswaDB`:

| Kolom | Tipe SQL | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdMataKuliah` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID otomatis |
| `KodeMk` | `NVARCHAR(20)` | `NOT NULL, UNIQUE` | Kode unik mata kuliah (mis. `IF301`) |
| `NamaMk` | `NVARCHAR(120)` | `NOT NULL` | Nama lengkap mata kuliah |
| `Sks` | `INT` | `NOT NULL, CHECK (1..6)` | Jumlah bobot SKS |
| `Semester` | `INT` | `NOT NULL, CHECK (1..8)` | Semester penyelenggaraan |
| `DosenPengampu` | `NVARCHAR(100)` | `NOT NULL` | Nama dosen pengampu |

---

## 9. Data Contoh (Seed) yang Tersedia
Database awal memuat 5 mata kuliah lintas semester (`3`, `4`, dan `5`): `IF301` Pemrograman Visual, `IF302` Basis Data Lanjut, `SI303` Rekayasa Perangkat Lunak, `IF204` Struktur Data & Algoritma, dan `SI205` Jaringan Komputer.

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
1. **Test Tampil Data:** Buka menu **Data Mata Kuliah**, pastikan 5 mata kuliah seed tampil terurut berdasarkan semester dan kode MK.
2. **Test Validasi Input:**
   - Klik `Tambah` saat Kode MK / Nama MK / Dosen kosong → ditolak dengan peringatan.
   - Masukkan Kode MK yang sudah terdaftar (`IF301`) → ditolak dengan pesan `Duplikasi Kode MK`.
3. **Test Tambah & Persistensi:** Tambah mata kuliah baru (`IF401`, *Kecerdasan Buatan*, `3` SKS, Semester `7`) → tutup dan buka ulang aplikasi → data tetap tersimpan di LocalDB.
4. **Test Ubah Data:** Pilih baris di `dgvMataKuliah`, ubah nama dosen atau bobot SKS, klik `Ubah` → perubahan tersimpan di database dan langsung terlihat di tabel.
5. **Test Pencarian & Filter Semester:** Cari `"Visual"` pada `txtCari`, lalu ubah `cmbFilterSemester` ke `"5"` → tabel hanya menampilkan mata kuliah semester 5 yang cocok.
6. **Test Hapus & Proteksi Foreign Key:**
   - Coba hapus `IF301` (yang sudah memiliki catatan absensi) → ditolak dengan peringatan `Proteksi Relasi Data`.
   - Hapus mata kuliah baru yang belum dipakai di absensi → muncul konfirmasi `MessageBox`, klik `Yes` → data terhapus.

---

## 12. Checklist Pekerjaan
- [x] Membuat `Models/MataKuliah.vb`.
- [x] Membuat `Data/MataKuliahRepository.vb` (`GetAll`, `Insert`, `Update`, `Delete`, `IsKodeMkExists`, `HasAbsensi`).
- [x] Mendesain & mengimplementasikan `Forms/FrmMataKuliah` dengan kontrol input lengkap dan `DataGridView`.
- [x] Menerapkan validasi Kode MK unik, SKS, Semester, dan Dosen Pengampu.
- [x] Menerapkan pencarian real-time dan filter Semester.
- [x] Menerapkan konfirmasi `MessageBox` saat hapus dan proteksi Foreign Key.
- [x] Menyiapkan screenshot halaman Mata Kuliah dan catatan uji untuk laporan PDF.

---

## 13. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/sultan-matakuliah`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout feature/sultan-matakuliah
  ```
- **Commit & Push:**
  ```powershell
  dotnet build AbsensiMahasiswa.vbproj
  git status
  git add Models/MataKuliah.vb Data/MataKuliahRepository.vb Forms/FrmMataKuliah.*
  git commit -m "feat(matakuliah): implementasi CRUD, validasi kode MK, dan filter semester"
  git push -u origin feature/sultan-matakuliah
  ```
- **Pull Request:** Buat PR dari `feature/sultan-matakuliah` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-absensi-mahasiswa`.
