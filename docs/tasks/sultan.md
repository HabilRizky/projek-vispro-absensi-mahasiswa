# Instruksi Tugas Mandiri: SULTAN (Master Data Layanan Laundry Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Sultan
- **Peran:** Master Data Layanan Laundry Developer
- **Branch Resmi:** `feature/sultan-layanan`
- **Tanggung Jawab Utama:**
  - Mengembangkan model data (`Models/Layanan.vb`) dan repository CRUD (`Data/LayananRepository.vb`) yang terhubung ke tabel `Layanan` di SQL Server LocalDB.
  - Mendesain dan mengimplementasikan antarmuka Windows Forms untuk manajemen layanan laundry (`Forms/FrmLayanan.vb`).
  - Menerapkan validasi harga, satuan (`Kg`/`Pcs`), estimasi hari pengerjaan, pencarian nama layanan, filter berdasarkan satuan, serta konfirmasi `MessageBox` untuk operasi hapus.
  - Menyiapkan dokumentasi rancangan fitur, pengujian, dan screenshot modul Layanan untuk laporan akhir PDF.

---

## 2. Tujuan Pekerjaan
Menyediakan katalog layanan laundry yang terstruktur (jenis layanan, satuan, tarif, dan estimasi hari) serta tersimpan permanen di SQL Server LocalDB agar dapat dipilih dan dihitung otomatis pada modul Transaksi Pesanan milik **Tiwy**.

---

## 3. Daftar Tugas Terperinci
1. Buat kelas entitas `Models/Layanan.vb` dengan properti:
   - `IdLayanan As Integer`
   - `NamaLayanan As String`
   - `Satuan As String` *(pilihan: `"Kg"` atau `"Pcs"`)*
   - `HargaPerSatuan As Decimal`
   - `EstimasiHari As Integer`
   - `Deskripsi As String`
2. Buat `Data/LayananRepository.vb` menggunakan `DatabaseHelper` (parameterized query) dengan method:
   - `GetAll(Optional keyword As String = "", Optional satuan As String = "Semua") As DataTable` — menampilkan semua layanan dengan dukungan pencarian nama dan filter satuan.
   - `GetById(idLayanan As Integer) As Layanan` — mengambil detail tarif & estimasi hari untuk satu layanan (dipakai modul Pesanan).
   - `Insert(layanan As Layanan) As Boolean` — menambah layanan baru.
   - `Update(layanan As Layanan) As Boolean` — memperbarui layanan berdasarkan `IdLayanan`.
   - `Delete(idLayanan As Integer) As Boolean` — menghapus layanan berdasarkan `IdLayanan`.
   - `IsNamaLayananExists(nama As String, Optional excludeId As Integer = 0) As Boolean` — mencegah nama layanan ganda.
   - `IsUsedInPesanan(idLayanan As Integer) As Boolean` — mengecek apakah layanan masih digunakan pada tabel `Pesanan`.
3. Desain dan implementasikan `Forms/FrmLayanan.vb` dengan kontrol Windows Forms:
   - Input: `txtNamaLayanan`, `cmbSatuan` (`Kg`, `Pcs`), `numHarga` (`NumericUpDown` atau `txtHarga`), `numEstimasiHari` (`NumericUpDown`), `txtDeskripsi`.
   - Pencarian & Filter: `txtCari` (cari nama layanan) + `cmbFilterSatuan` (`Semua`, `Kg`, `Pcs`).
   - Tombol aksi: `btnTambah`, `btnUbah`, `btnHapus`, `btnBersihkan`.
   - Tampilan tabel: `dgvLayanan` (`DataGridView` dengan format harga Rupiah, read-only, `FullRowSelect`).
4. Terapkan validasi lengkap sebelum Tambah/Ubah:
   - Nama layanan tidak boleh kosong dan tidak boleh duplikat.
   - Satuan wajib dipilih (`Kg` atau `Pcs`).
   - Harga per satuan wajib lebih besar dari `0`.
   - Estimasi hari pengerjaan minimal `1` hari.
5. Terapkan konfirmasi `MessageBox` saat menghapus data, serta cegah penghapusan jika layanan sudah pernah digunakan pada transaksi `Pesanan`.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `Models/Layanan.vb`
- `Data/LayananRepository.vb`
- `Forms/FrmLayanan.*`

---

## 5. File yang Harus Dibuat / Diubah
- `Models/Layanan.vb`
- `Data/LayananRepository.vb`
- `Forms/FrmLayanan.vb`
- `Forms/FrmLayanan.Designer.vb`
- `Forms/FrmLayanan.resx`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmMain.*`, `Forms/FrmLogin.*` (Milik **Habil**).
- `Models/Pelanggan.vb`, `Data/PelangganRepository.vb`, `Forms/FrmPelanggan.*` (Milik **Annisa**).
- `Models/Pesanan.vb`, `Data/PesananRepository.vb`, `Forms/FrmPesanan.*` (Milik **Tiwy**).

---

## 7. Dependensi Modul
- **Bergantung pada Habil:** Menggunakan `Data/DatabaseHelper.vb`, `Helpers/ValidationHelper.vb`, `Helpers/UiHelper.vb`, serta tabel `Layanan` dari `database/schema.sql`.
- **Digunakan oleh Tiwy:** `FrmPesanan` akan memanggil `LayananRepository.GetAll()` untuk mengisi `ComboBox` layanan dan `LayananRepository.GetById()` untuk mengambil `HargaPerSatuan` serta `EstimasiHari` guna menghitung total biaya & tanggal estimasi selesai otomatis.

---

## 8. Kontrak Tabel & Model
Mengacu pada tabel `Layanan` di SQL Server LocalDB:

| Kolom | Tipe SQL | Keterangan |
| :--- | :--- | :--- |
| `IdLayanan` | `INT IDENTITY(1,1) PRIMARY KEY` | ID otomatis |
| `NamaLayanan` | `NVARCHAR(100) NOT NULL UNIQUE` | Nama paket layanan |
| `Satuan` | `NVARCHAR(20) NOT NULL` | `Kg` atau `Pcs` |
| `HargaPerSatuan` | `DECIMAL(12,2) NOT NULL` | Harga per Kg/Pcs (`> 0`) |
| `EstimasiHari` | `INT NOT NULL` | Durasi pengerjaan dalam hari (`>= 1`) |
| `Deskripsi` | `NVARCHAR(255) NULL` | Keterangan singkat layanan |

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
1. **Test Tampil Data:** Buka `FrmLayanan`, pastikan daftar layanan contoh dari database tampil di `DataGridView` dengan format harga yang rapi.
2. **Test Validasi Input:** Coba simpan dengan nama kosong, harga `0`/negatif, atau estimasi `0` → ditolak dengan pesan `MessageBox`.
3. **Test Tambah & Persistensi:** Tambahkan layanan baru (mis. *Cuci Karpet*, `Pcs`, `Rp 35.000`, `3 hari`) → tutup aplikasi lalu buka kembali → data tetap tersimpan.
4. **Test Ubah Data:** Pilih layanan di `DataGridView`, ubah harga, klik Ubah → harga terbarui di database dan tabel.
5. **Test Pencarian & Filter Satuan:** Cari `"Express"` pada `txtCari` dan ubah `cmbFilterSatuan` ke `Kg` / `Pcs` → tabel menyaring data secara akurat.
6. **Test Hapus & Proteksi Relasi:**
   - Hapus layanan yang belum dipakai di pesanan → konfirmasi `MessageBox`, klik Yes → data terhapus.
   - Hapus layanan yang masih dipakai di pesanan → muncul peringatan bahwa layanan tidak dapat dihapus.

---

## 11. Checklist Pekerjaan
- [ ] Membuat `Models/Layanan.vb`.
- [ ] Membuat `Data/LayananRepository.vb` (GetAll, GetById, Insert, Update, Delete, IsNamaLayananExists, IsUsedInPesanan).
- [ ] Mendesain `Forms/FrmLayanan` dengan kontrol input lengkap dan `DataGridView`.
- [ ] Menerapkan validasi nama, satuan, harga > 0, dan estimasi hari >= 1.
- [ ] Menerapkan fitur pencarian nama dan filter satuan (`Semua`, `Kg`, `Pcs`).
- [ ] Menerapkan konfirmasi `MessageBox` untuk hapus dan proteksi Foreign Key.
- [ ] Menyiapkan screenshot halaman Layanan dan dokumentasi pengujian untuk laporan PDF.

---

## 12. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/sultan-layanan`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout -b feature/sultan-layanan
  ```
- **Commit & Push:**
  ```powershell
  dotnet build
  git status
  git add Models/Layanan.vb Data/LayananRepository.vb Forms/FrmLayanan.*
  git commit -m "feat(layanan): implementasi CRUD, validasi tarif, dan filter layanan"
  git push -u origin feature/sultan-layanan
  ```
- **Pull Request:** Buat PR dari `feature/sultan-layanan` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-manajemen-laundry`.

