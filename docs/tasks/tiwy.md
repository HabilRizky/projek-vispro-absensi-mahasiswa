# Instruksi Tugas Mandiri: TIWY (Transaksi Absensi, Rekap Kehadiran & Laporan Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Tiwy
- **Peran:** Transaksi Absensi, Rekap Kehadiran & Laporan Developer
- **Branch Resmi:** `feature/tiwy-absensi`
- **Tanggung Jawab Utama:**
  - Mengembangkan kelas entitas transaksi absensi (`Models/Absensi.vb`) dan repository relasional (`Data/AbsensiRepository.vb`) yang menggabungkan tabel `Absensi`, `Mahasiswa`, dan `MataKuliah` menggunakan `INNER JOIN`.
  - Mendesain dan mengimplementasikan antarmuka Windows Forms untuk pencatatan absensi dan rekap kehadiran (`Forms/FrmAbsensi.*`) lengkap dengan 4 kartu ringkasan status klikable (`Hadir`, `Izin`, `Sakit`, `Alpa`) dan lencana warna status pada `DataGridView`.
  - Menerapkan validasi anti-duplikat harian (mencegah pencatatan absensi ganda untuk mahasiswa, mata kuliah, dan tanggal yang sama), filter multi-kriteria (pencarian, Mata Kuliah, Status, dan Rentang Tanggal), serta konfirmasi `MessageBox` saat menghapus data.
  - Mengimplementasikan fitur bonus **Ekspor Rekap CSV** (`sep=;` ramah Microsoft Excel + proteksi CSV formula injection).
  - Mengoordinasikan penyusunan **Laporan Akhir Proyek UAS (PDF)** (`laporan/Laporan-Proyek-UAS-Absensi-Mahasiswa.pdf`) bersama Habil, Annisa, dan Sultan.

---

## 2. Tujuan Pekerjaan
Menyediakan modul inti operasional sistem absensi yang menghubungkan data master **Mahasiswa** dan **Mata Kuliah** menjadi catatan kehadiran persisten per tanggal & pertemuan, mempermudah pemantauan kehadiran melalui kartu status dan filter multi-kriteria, serta memungkinkan ekspor rekap absensi ke file CSV.

---

## 3. Daftar Tugas Terperinci
1. **Model Entitas (`Models/Absensi.vb`):**
   - Mendefinisikan properti: `IdAbsensi As Integer`, `IdMahasiswa As Integer`, `IdMataKuliah As Integer`, `Tanggal As DateTime`, `PertemuanKe As Integer`, `StatusKehadiran As String` (`Hadir`, `Izin`, `Sakit`, `Alpa`), dan `Keterangan As String`.
2. **Repository Relasional (`Data/AbsensiRepository.vb`):**
   - `GetAll(keyword, idMataKuliah, status, tglDari, tglSampai) As DataTable` — menggunakan `INNER JOIN` ke `Mahasiswa` dan `MataKuliah` agar `DataGridView` menampilkan NIM, Nama Mahasiswa, Kode MK, dan Nama Mata Kuliah secara informatif.
   - `IsDuplicate(idMahasiswa, idMataKuliah, tanggal, Optional excludeId = 0) As Boolean` — mencegah duplikasi catatan absensi per hari.
   - `Insert(absensi As Absensi) As Boolean`, `Update(absensi As Absensi) As Boolean`, `Delete(idAbsensi As Integer) As Boolean`.
   - `GetStatusCounts() As Dictionary(Of String, Integer)` — menghitung jumlah total catatan untuk setiap status (`Hadir`, `Izin`, `Sakit`, `Alpa`) guna memperbarui 4 kartu ringkasan.
3. **Desain & Logika Antarmuka (`Forms/FrmAbsensi.vb` & `Forms/FrmAbsensi.Designer.vb`):**
   - **4 Kartu Statistik Status Klikable** (`pnlCardHadir`, `pnlCardIzin`, `pnlCardSakit`, `pnlCardAlpa`) di bagian atas — mengklik kartu langsung memfilter tabel berdasarkan status tersebut (klik ulang untuk kembali ke `Semua`).
   - **Form Input Kehadiran:** `cmbMahasiswa` (format `NIM - Nama`), `cmbMataKuliah` (format `KodeMK - NamaMK`), `dtpTanggal`, `numPertemuan` (`1`–`16`), `cmbStatus` (`Hadir`, `Izin`, `Sakit`, `Alpa`), dan `txtKeterangan`.
   - **Tombol Aksi:** `btnTambah` (*Simpan Absen*), `btnUbah`, `btnHapus`, `btnBersihkan`, dan `btnExportCsv` (*Ekspor CSV*).
   - **Bar Pencarian & Filter:** `txtCari`, `cmbFilterMk`, `cmbFilterStatus`, `chkFilterTanggal` + `dtpDari` & `dtpSampai`, serta `btnResetFilter`.
   - **Tabel `dgvAbsensi`:** menerapkan lencana warna otomatis pada `CellFormatting` (Hijau = `Hadir`, Biru = `Izin`, Kuning/Amber = `Sakit`, Merah = `Alpa`).
4. **Fitur Bonus Ekspor CSV & Koordinasi Laporan PDF:**
   - Menulis metode `ExportDataGridViewToCsv()` yang mengekspor seluruh kolom terlihat sesuai filter aktif dengan header `sep=;` dan sanitasi karakter awalan formula (`=`, `+`, `-`, `@`).
   - Mengompilasi laporan akhir PDF lengkap (identitas, tujuan, kebutuhan fitur, rancangan GUI, ERD/desain database, 6 screenshot asli, hasil pengujian, pembagian tugas, petunjuk menjalankan, dan kesimpulan).

---

## 4. Folder yang Menjadi Tanggung Jawab
- `Models/Absensi.vb`
- `Data/AbsensiRepository.vb`
- `Forms/FrmAbsensi.*`
- `laporan/Laporan-Proyek-UAS-Absensi-Mahasiswa.pdf`

---

## 5. File yang Harus Dibuat / Diubah
- `Models/Absensi.vb`
- `Data/AbsensiRepository.vb`
- `Forms/FrmAbsensi.vb`
- `Forms/FrmAbsensi.Designer.vb`
- `Forms/FrmAbsensi.resx`
- `laporan/Laporan-Proyek-UAS-Absensi-Mahasiswa.pdf`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmLogin.*`, `Forms/FrmRegister.*`, `Forms/FrmMain.*` (Milik **Habil Rizky**).
- `Models/Mahasiswa.vb`, `Data/MahasiswaRepository.vb`, `Forms/FrmMahasiswa.*` (Milik **Annisa**).
- `Models/MataKuliah.vb`, `Data/MataKuliahRepository.vb`, `Forms/FrmMataKuliah.*` (Milik **Sultan**).

---

## 7. Dependensi Modul & Integrasi Antar Anggota
- **Bergantung pada Habil:** Menggunakan `DatabaseHelper`, `UiHelper`, dan tabel `Absensi` di `database/schema.sql`.
- **Bergantung pada Annisa:** Memanggil `MahasiswaRepository.GetAll()` untuk mengisi `cmbMahasiswa`.
- **Bergantung pada Sultan:** Memanggil `MataKuliahRepository.GetAll()` untuk mengisi `cmbMataKuliah` dan `cmbFilterMk`.

---

## 8. Kontrak Tabel & Relasi JOIN
Mengacu pada tabel `Absensi` di `AbsensiMahasiswaDB`:

| Kolom | Tipe SQL | Constraint | Keterangan |
| :--- | :--- | :--- | :--- |
| `IdAbsensi` | `INT IDENTITY(1,1)` | `PRIMARY KEY` | ID otomatis |
| `IdMahasiswa` | `INT` | `NOT NULL, FK -> Mahasiswa` | Relasi ke master mahasiswa |
| `IdMataKuliah` | `INT` | `NOT NULL, FK -> MataKuliah` | Relasi ke master mata kuliah |
| `Tanggal` | `DATE` | `NOT NULL` | Tanggal perkuliahan |
| `PertemuanKe` | `INT` | `NOT NULL, CHECK (1..16)` | Nomor pertemuan kuliah |
| `StatusKehadiran` | `NVARCHAR(20)` | `NOT NULL, CHECK ('Hadir','Izin','Sakit','Alpa')` | Status kehadiran |
| `Keterangan` | `NVARCHAR(255)` | `NULL` | Catatan opsional |

---

## 9. Data Contoh (Seed) yang Tersedia
Database awal memuat 8 catatan absensi across 3 mata kuliah (`IF301`, `IF302`, `SI303`) dan 3 tanggal berbeda dengan distribusi `5 Hadir`, `1 Izin`, `1 Sakit`, dan `1 Alpa`.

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
1. **Test Tampil Relasi JOIN & Lencana Warna:** Buka menu **Absensi & Kehadiran**, pastikan tabel menampilkan NIM, Nama Mahasiswa, Kode MK, Nama Mata Kuliah (bukan angka ID), dan kolom `Status` berwarna sesuai kategorinya.
2. **Test Simpan & Anti-Duplikat Harian:**
   - Catat absensi baru untuk mahasiswa + mata kuliah + tanggal baru → berhasil tersimpan dan 4 kartu status langsung bertambah.
   - Coba simpan lagi kombinasi mahasiswa + mata kuliah + tanggal yang sama → ditolak dengan peringatan `Duplikasi Absensi`.
3. **Test Ubah Status & Persistensi:** Klik baris di tabel, ubah status (mis. `Hadir → Izin`) dan tambahkan keterangan, klik `Ubah` → tutup dan buka ulang aplikasi → perubahan tetap tersimpan di LocalDB.
4. **Test Filter Multi-Kriteria & Kartu Klikable:**
   - Klik kartu `Sakit` → tabel hanya menampilkan baris berstatus `Sakit`; klik lagi untuk kembali ke `Semua`.
   - Uji filter berdasarkan Mata Kuliah (`Pemrograman Visual`), kata kunci NIM/Nama, dan centang filter rentang tanggal.
5. **Test Konfirmasi Hapus:** Pilih catatan absensi, klik `Hapus` → muncul konfirmasi `MessageBox (Yes/No)`, klik `Yes` → catatan terhapus.
6. **Test Ekspor CSV:** Klik tombol hijau `Ekspor CSV`, simpan file `.csv`, lalu buka di Microsoft Excel / teks editor dan pastikan semua baris sesuai filter terbaca rapi.

---

## 12. Checklist Pekerjaan
- [x] Membuat `Models/Absensi.vb`.
- [x] Membuat `Data/AbsensiRepository.vb` (`INNER JOIN`, anti-duplikat harian, statistik status, filter multi-kriteria).
- [x] Mendesain & mengimplementasikan `Forms/FrmAbsensi` dengan 4 kartu status klikable dan lencana warna.
- [x] Menerapkan validasi anti-duplikat dan konfirmasi `MessageBox` saat hapus.
- [x] Mengimplementasikan fitur bonus **Ekspor CSV**.
- [x] Menyusun dan memverifikasi **Laporan Akhir Proyek UAS (PDF)** lengkap dengan 6 screenshot asli.

---

## 13. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/tiwy-absensi`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout feature/tiwy-absensi
  ```
- **Commit & Push:**
  ```powershell
  dotnet build AbsensiMahasiswa.vbproj
  git status
  git add Models/Absensi.vb Data/AbsensiRepository.vb Forms/FrmAbsensi.* laporan/
  git commit -m "feat(absensi): implementasi pencatatan absensi, kartu status, filter, dan ekspor CSV"
  git push -u origin feature/tiwy-absensi
  ```
- **Pull Request:** Buat PR dari `feature/tiwy-absensi` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-absensi-mahasiswa`.
