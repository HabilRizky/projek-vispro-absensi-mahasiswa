# Instruksi Tugas Mandiri: ANNISA (Master Data Pelanggan Developer)

---

## 1. Identitas dan Tanggung Jawab Anggota
- **Nama Anggota:** Annisa
- **Peran:** Master Data Pelanggan Developer
- **Branch Resmi:** `feature/annisa-pelanggan`
- **Tanggung Jawab Utama:**
  - Mengembangkan model data (`Models/Pelanggan.vb`) dan repository CRUD (`Data/PelangganRepository.vb`) yang terhubung ke tabel `Pelanggan` di SQL Server LocalDB.
  - Mendesain dan mengimplementasikan antarmuka Windows Forms untuk manajemen pelanggan (`Forms/FrmPelanggan.vb`).
  - Menerapkan validasi input pelanggan, pencarian/filter data secara langsung pada `DataGridView`, serta konfirmasi `MessageBox` untuk operasi penting (khususnya hapus data).
  - Menyiapkan dokumentasi desain GUI, skenario uji, dan screenshot modul Pelanggan untuk laporan akhir PDF.

---

## 2. Tujuan Pekerjaan
Menyediakan modul pengelolaan data master pelanggan yang lengkap, rapi, tervalidasi, dan persisten di database SQL Server LocalDB sehingga data pelanggan dapat langsung digunakan oleh modul Transaksi Pesanan milik **Tiwy**.

---

## 3. Daftar Tugas Terperinci
1. Buat kelas entitas `Models/Pelanggan.vb` dengan properti:
   - `IdPelanggan As Integer`
   - `Nama As String`
   - `NoHp As String`
   - `Alamat As String`
   - `TanggalDaftar As DateTime`
2. Buat `Data/PelangganRepository.vb` menggunakan `DatabaseHelper` (parameterized query) dengan method:
   - `GetAll(Optional keyword As String = "") As DataTable` — menampilkan semua pelanggan atau memfilter berdasarkan `Nama` / `NoHp`.
   - `Insert(pelanggan As Pelanggan) As Boolean` — menambah pelanggan baru.
   - `Update(pelanggan As Pelanggan) As Boolean` — mengubah data pelanggan berdasarkan `IdPelanggan`.
   - `Delete(idPelanggan As Integer) As Boolean` — menghapus pelanggan berdasarkan `IdPelanggan`.
   - `IsNoHpExists(noHp As String, Optional excludeId As Integer = 0) As Boolean` — mencegah duplikasi nomor HP.
   - `HasPesanan(idPelanggan As Integer) As Boolean` — memeriksa apakah pelanggan masih memiliki riwayat pesanan sebelum dihapus.
3. Desain dan implementasikan `Forms/FrmPelanggan.vb` dengan kontrol Windows Forms:
   - Input: `txtNama`, `txtNoHp`, `txtAlamat`, `dtpTanggalDaftar`.
   - Pencarian: `txtCari` (filter otomatis saat mengetik atau tombol Cari) + tombol Reset pencarian.
   - Tombol aksi: `btnTambah`, `btnUbah`, `btnHapus`, `btnBersihkan`.
   - Tampilan tabel: `dgvPelanggan` (`DataGridView` read-only, `FullRowSelect`, klik baris mengisi form input otomatis).
4. Terapkan validasi lengkap sebelum Tambah/Ubah:
   - Nama dan No. HP tidak boleh kosong.
   - No. HP hanya boleh berisi angka dengan panjang 10–15 digit.
   - Tolak jika No. HP sudah terdaftar pada pelanggan lain.
5. Terapkan konfirmasi `MessageBox` (`MessageBoxButtons.YesNo`, `MessageBoxIcon.Warning`) saat menghapus pelanggan, serta tampilkan pesan informatif apabila pelanggan tidak dapat dihapus karena masih terhubung dengan data `Pesanan`.

---

## 4. Folder yang Menjadi Tanggung Jawab
- `Models/Pelanggan.vb`
- `Data/PelangganRepository.vb`
- `Forms/FrmPelanggan.*`

---

## 5. File yang Harus Dibuat / Diubah
- `Models/Pelanggan.vb`
- `Data/PelangganRepository.vb`
- `Forms/FrmPelanggan.vb`
- `Forms/FrmPelanggan.Designer.vb`
- `Forms/FrmPelanggan.resx`

---

## 6. Batas File yang Tidak Boleh Diubah Tanpa Koordinasi
- `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmMain.*`, `Forms/FrmLogin.*` (Milik **Habil**).
- `Models/Layanan.vb`, `Data/LayananRepository.vb`, `Forms/FrmLayanan.*` (Milik **Sultan**).
- `Models/Pesanan.vb`, `Data/PesananRepository.vb`, `Forms/FrmPesanan.*` (Milik **Tiwy**).

---

## 7. Dependensi Modul
- **Bergantung pada Habil:** Menggunakan `Data/DatabaseHelper.vb`, `Helpers/ValidationHelper.vb`, `Helpers/UiHelper.vb`, serta tabel `Pelanggan` dari `database/schema.sql`.
- **Digunakan oleh Tiwy:** Method `PelangganRepository.GetAll()` akan dipanggil oleh `FrmPesanan` untuk mengisi daftar pilihan pelanggan pada `ComboBox`. Pastikan kolom `IdPelanggan` dan `Nama` selalu tersedia pada hasil `DataTable`.

---

## 8. Kontrak Tabel & Model
Mengacu pada tabel `Pelanggan` di SQL Server LocalDB:

| Kolom | Tipe SQL | Keterangan |
| :--- | :--- | :--- |
| `IdPelanggan` | `INT IDENTITY(1,1) PRIMARY KEY` | ID otomatis |
| `Nama` | `NVARCHAR(100) NOT NULL` | Nama lengkap pelanggan |
| `NoHp` | `NVARCHAR(20) NOT NULL UNIQUE` | Nomor telepon/WhatsApp |
| `Alamat` | `NVARCHAR(255) NULL` | Alamat pelanggan |
| `TanggalDaftar` | `DATETIME NOT NULL DEFAULT GETDATE()` | Tanggal pendaftaran |

---

## 9. Cara Menjalankan & Pengujian
```powershell
# Pastikan sudah sinkron dengan main (untuk mendapat DatabaseHelper & schema.sql)
git fetch origin
git merge origin/main

# Build dan jalankan aplikasi
dotnet build
dotnet run
```

---

## 10. Skenario Pengujian
1. **Test Tampil Data:** Buka `FrmPelanggan`, pastikan data pelanggan dari database tampil rapi di `DataGridView`.
2. **Test Validasi Input:** Klik Tambah saat nama/No. HP kosong atau No. HP berisi huruf → data ditolak dan muncul pesan `MessageBox`.
3. **Test Tambah & Persistensi:** Tambah pelanggan baru → muncul di `DataGridView` → tutup dan buka ulang aplikasi → data tetap tersimpan di LocalDB.
4. **Test Ubah Data:** Pilih baris di `DataGridView`, ubah alamat/No. HP, klik Ubah → data terbarui di database dan tabel.
5. **Test Pencarian:** Ketik sebagian nama atau nomor HP pada `txtCari` → `DataGridView` hanya menampilkan baris yang cocok.
6. **Test Hapus & Proteksi Relasi:**
   - Hapus pelanggan yang belum punya pesanan → muncul konfirmasi `MessageBox`, klik Yes → data terhapus.
   - Hapus pelanggan yang masih punya pesanan → muncul pesan peringatan bahwa pelanggan masih memiliki riwayat transaksi.

---

## 11. Checklist Pekerjaan
- [ ] Membuat `Models/Pelanggan.vb`.
- [ ] Membuat `Data/PelangganRepository.vb` (GetAll, Insert, Update, Delete, IsNoHpExists, HasPesanan).
- [ ] Mendesain `Forms/FrmPelanggan` dengan tata letak rapi, label jelas, dan `DataGridView`.
- [ ] Menerapkan validasi input & pengecekan duplikat No. HP.
- [ ] Menerapkan fitur pencarian real-time berdasarkan nama/No. HP.
- [ ] Menerapkan konfirmasi `MessageBox` untuk hapus dan proteksi Foreign Key.
- [ ] Menyiapkan screenshot halaman Pelanggan dan catatan pengujian untuk laporan PDF.

---

## 12. Git Branch Assignment & Workflow

Lihat panduan lengkap Git di [`docs/GIT_WORKFLOW.md`](../GIT_WORKFLOW.md).

- **Branch Resmi:** `feature/annisa-pelanggan`
- **Langkah Kerja:**
  ```powershell
  git fetch origin
  git checkout main
  git pull origin main
  git checkout -b feature/annisa-pelanggan
  ```
- **Commit & Push:**
  ```powershell
  dotnet build
  git status
  git add Models/Pelanggan.vb Data/PelangganRepository.vb Forms/FrmPelanggan.*
  git commit -m "feat(pelanggan): implementasi CRUD, validasi, dan pencarian pelanggan"
  git push -u origin feature/annisa-pelanggan
  ```
- **Pull Request:** Buat PR dari `feature/annisa-pelanggan` ke `main` pada repository `https://github.com/HabilRizky/projek-vispro-manajemen-laundry`.

