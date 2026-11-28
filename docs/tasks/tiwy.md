# Instruksi Tugas Mandiri: TIWY (Transaksi Pesanan, Status Pengerjaan & Laporan Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Tiwy
- **Peran:** Transaksi Pesanan, Status Pengerjaan & Laporan Developer
- **Branch Resmi:** `feature/tiwy-pesanan-status`
- **Tanggung Jawab Utama:**
  - Mengembangkan model data (`Models/Pesanan.vb`) dan repository transaksi relasional (`Data/PesananRepository.vb`) yang menghubungkan tabel `Pesanan`, `Pelanggan`, dan `Layanan` menggunakan `INNER JOIN`.
  - Mendesain dan mengimplementasikan antarmuka Windows Forms untuk transaksi pesanan dan pembaruan status pengerjaan (`Forms/FrmPesanan.vb`).
  - Menerapkan kalkulasi otomatis Total Harga (`Berat/Jumlah × Harga Layanan`), penentuan otomatis Estimasi Selesai, pencarian pesanan, filter berdasarkan Status Pengerjaan & rentang tanggal, serta fitur bonus **Ekspor Laporan ke CSV**.
  - Mengoordinasikan kompilasi dokumen **Laporan Akhir Proyek (PDF)** bersama seluruh anggota kelompok.

---

## 2. Tujuan Pekerjaan
Menyediakan modul inti operasional laundry yang menggabungkan data pelanggan dan layanan menjadi transaksi pesanan persisten, memungkinkan pemantauan siklus status pengerjaan (`Antre` → `Proses` → `Selesai` → `Diambil`), serta mendukung ekspor data transaksi ke CSV.

---

## 3. Daftar Tugas Terperinci
1. Buat kelas entitas `Models/Pesanan.vb` dengan properti:
   - `IdPesanan As Integer`
   - `KodePesanan As String` *(format otomatis mis. `LDR-20261128-001`)*
   - `IdPelanggan As Integer`
   - `IdLayanan As Integer`
   - `BeratJumlah As Decimal`
   - `TotalHarga As Decimal`
   - `TanggalMasuk As DateTime`
   - `EstimasiSelesai As DateTime`
   - `StatusPengerjaan As String` *(`Antre`, `Proses`, `Selesai`, `Diambil`)*
   - `Catatan As String`
2. Buat `Data/PesananRepository.vb` menggunakan `DatabaseHelper` dengan method:
   - `GetAll(Optional keyword As String = "", Optional status As String = "Semua", Optional tglDari As DateTime? = Nothing, Optional tglSampai As DateTime? = Nothing) As DataTable` — menggunakan `INNER JOIN` ke `Pelanggan` dan `Layanan` agar `DataGridView` menampilkan Nama Pelanggan dan Nama Layanan.
   - `GenerateKodePesanan() As String` — membuat kode pesanan unik secara otomatis.
   - `Insert(pesanan As Pesanan) As Boolean` — menyimpan transaksi pesanan baru.
   - `Update(pesanan As Pesanan) As Boolean` — memperbarui data pesanan dan status pengerjaan.
   - `UpdateStatus(idPesanan As Integer, statusBaru As String) As Boolean` — pembaruan cepat status pengerjaan.
   - `Delete(idPesanan As Integer) As Boolean` — menghapus pesanan berdasarkan `IdPesanan`.
3. Desain dan implementasikan `Forms/FrmPesanan.vb` dengan kontrol Windows Forms:
   - Input: `txtKodePesanan` (auto-generate, read-only), `cmbPelanggan`, `cmbLayanan`, `numBeratJumlah` (`NumericUpDown` desimal, min `0.5`), `lblTotalHarga` / `txtTotalHarga` (hitung otomatis saat layanan atau berat berubah), `dtpTanggalMasuk`, `dtpEstimasiSelesai` (otomatis ditambah `EstimasiHari` layanan), `cmbStatus` (`Antre`, `Proses`, `Selesai`, `Diambil`), `txtCatatan`.
   - Pencarian & Filter: `txtCari` (cari kode pesanan atau nama pelanggan), `cmbFilterStatus` (`Semua`, `Antre`, `Proses`, `Selesai`, `Diambil`), serta filter rentang tanggal (`chkFilterTanggal`, `dtpDari`, `dtpSampai`).
   - Tombol aksi: `btnTambah`, `btnUbah`, `btnHapus`, `btnBersihkan`, dan `btnExportCsv` (fitur bonus).
   - Tampilan tabel: `dgvPesanan` (`DataGridView` dengan format mata uang dan penanda status yang jelas).
4. Terapkan validasi lengkap:
   - Pelanggan dan Layanan wajib dipilih.
   - Berat/Jumlah harus lebih besar dari `0`.
   - Estimasi Selesai tidak boleh lebih awal dari Tanggal Masuk.
5. Terapkan konfirmasi `MessageBox` saat menghapus pesanan atau mengubah status menjadi `Diambil`.
6. Implementasikan fitur bonus **Ekspor CSV** (`SaveFileDialog` + `StreamWriter`) untuk mengekspor data yang sedang ditampilkan pada `dgvPesanan` ke file `.csv`.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `Models/Pesanan.vb`
- `Data/PesananRepository.vb`
- `Forms/FrmPesanan.*`

---

## 5. File yang Harus Dibuat / Diubah
- `Models/Pesanan.vb`
- `Data/PesananRepository.vb`
- `Forms/FrmPesanan.vb`
- `Forms/FrmPesanan.Designer.vb`
- `Forms/FrmPesanan.resx`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmMain.*`, `Forms/FrmLogin.*` (Milik **Habil**).
- `Models/Pelanggan.vb`, `Data/PelangganRepository.vb`, `Forms/FrmPelanggan.*` (Milik **Annisa**).
- `Models/Layanan.vb`, `Data/LayananRepository.vb`, `Forms/FrmLayanan.*` (Milik **Sultan**).

---

## 7. Dependensi Modul
- **Bergantung pada Habil:** Menggunakan `Data/DatabaseHelper.vb`, `Helpers/ValidationHelper.vb`, `Helpers/UiHelper.vb`, dan tabel `Pesanan` di `database/schema.sql`.
- **Bergantung pada Annisa:** Memanggil `PelangganRepository.GetAll()` untuk mengisi `cmbPelanggan`.
- **Bergantung pada Sultan:** Memanggil `LayananRepository.GetAll()` dan `LayananRepository.GetById()` untuk mengisi `cmbLayanan` serta membaca `HargaPerSatuan` & `EstimasiHari`.

---

## 8. Kontrak Tabel & Model
Mengacu pada tabel `Pesanan` di SQL Server LocalDB:

| Kolom | Tipe SQL | Keterangan |
| :--- | :--- | :--- |
| `IdPesanan` | `INT IDENTITY(1,1) PRIMARY KEY` | ID otomatis |
| `KodePesanan` | `NVARCHAR(30) NOT NULL UNIQUE` | Kode unik transaksi |
| `IdPelanggan` | `INT NOT NULL FOREIGN KEY` | Relasi ke `Pelanggan(IdPelanggan)` |
| `IdLayanan` | `INT NOT NULL FOREIGN KEY` | Relasi ke `Layanan(IdLayanan)` |
| `BeratJumlah` | `DECIMAL(8,2) NOT NULL` | Berat (Kg) atau jumlah (Pcs) |
| `TotalHarga` | `DECIMAL(12,2) NOT NULL` | Hasil `BeratJumlah * HargaPerSatuan` |
| `TanggalMasuk` | `DATETIME NOT NULL` | Tanggal pesanan diterima |
| `EstimasiSelesai` | `DATETIME NOT NULL` | Estimasi tanggal selesai |
| `StatusPengerjaan` | `NVARCHAR(20) NOT NULL` | `Antre`, `Proses`, `Selesai`, `Diambil` |
| `Catatan` | `NVARCHAR(255) NULL` | Catatan khusus (opsional) |

---

## 9. Cara Menjalankan & Pengujian
```powershell
# Pastikan sudah sinkron dengan main
git fetch origin
git merge origin/main

# Build dan jalankan aplikasi
dotnet build
dotnet run
```

---

## 10. Skenario Pengujian
1. **Test Tampil Relasi JOIN:** Buka `FrmPesanan`, pastikan `DataGridView` menampilkan **Nama Pelanggan** dan **Nama Layanan** (bukan hanya angka ID).
2. **Test Kalkulasi Otomatis:** Pilih layanan dengan harga `Rp 8.000/Kg` dan masukkan berat `2.5` → Total Harga otomatis tampil `Rp 20.000` dan Estimasi Selesai otomatis menyesuaikan `EstimasiHari`.
3. **Test Validasi Input:** Coba simpan tanpa memilih pelanggan/layanan atau dengan berat `0` → ditolak dengan pesan `MessageBox`.
4. **Test Tambah, Ubah Status & Persistensi:** Buat pesanan baru (`Antre`), lalu ubah statusnya menjadi `Proses` → `Selesai` → `Diambil`, tutup dan buka ulang aplikasi → perubahan tetap tersimpan di LocalDB.
5. **Test Pencarian & Filter:** Cari berdasarkan kode pesanan/nama pelanggan, filter berdasarkan status (`Selesai`), dan filter berdasarkan rentang tanggal.
6. **Test Ekspor CSV & Hapus:** Klik `btnExportCsv` dan pastikan file `.csv` terbaca rapi di Excel; uji tombol Hapus dan pastikan muncul konfirmasi `MessageBox` sebelum data terhapus.

---

## 11. Checklist Pekerjaan
- [ ] Membuat `Models/Pesanan.vb`.
- [ ] Membuat `Data/PesananRepository.vb` dengan query `INNER JOIN` dan filter lengkap.
- [ ] Mendesain `Forms/FrmPesanan` dengan kalkulasi otomatis Total Harga & Estimasi Selesai.
- [ ] Menerapkan validasi input transaksi dan konfirmasi `MessageBox` saat hapus/update status.
- [ ] Menerapkan pencarian pesanan, filter status pengerjaan, dan filter rentang tanggal.
- [ ] Mengimplementasikan fitur bonus Ekspor CSV.
- [ ] Mengoordinasikan penyusunan Laporan Akhir PDF bersama Habil, Annisa, dan Sultan.

---

## 12. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/tiwy-pesanan-status`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout -b feature/tiwy-pesanan-status
  ```
- **Commit & Push:**
  ```powershell
  dotnet build
  git status
  git add Models/Pesanan.vb Data/PesananRepository.vb Forms/FrmPesanan.*
  git commit -m "feat(pesanan): implementasi transaksi pesanan, status pengerjaan, dan ekspor CSV"
  git push -u origin feature/tiwy-pesanan-status
  ```
- **Pull Request:** Buat PR dari `feature/tiwy-pesanan-status` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-manajemen-laundry`.

