# Ketentuan Tugas Anggota: SULTAN (Master Data Mata Kuliah Developer)

- **Branch Resmi:** `feature/sultan-matakuliah`
- **Tanggung Jawab:**
  1. Membuat entitas `Models/MataKuliah.vb` (`IdMataKuliah`, `KodeMk`, `NamaMk`, `Sks`, `Semester`, `DosenPengampu`).
  2. Membuat `Data/MataKuliahRepository.vb` (`GetAll` dengan pencarian & filter semester, `Insert`, `Update`, `Delete`, `IsKodeMkExists`, `HasAbsensi`).
  3. Mendesain dan mengimplementasikan `Forms/FrmMataKuliah` dengan CRUD lengkap, `DataGridView`, validasi Kode MK unik, rentang SKS (1–6) & Semester (1–8), pencarian real-time, filter Semester, konfirmasi `MessageBox` hapus, serta proteksi Foreign Key.
  4. Menyiapkan dokumentasi rancangan fitur, skenario uji, dan screenshot modul Mata Kuliah untuk laporan PDF.
- **File Tanggung Jawab:** `Models/MataKuliah.vb`, `Data/MataKuliahRepository.vb`, `Forms/FrmMataKuliah.*`.
- **Status:** `[x]` Selesai & terverifikasi.

