# Ketentuan Tugas Anggota: TIWY (Transaksi Absensi, Rekap Kehadiran & Laporan Developer)

- **Branch Resmi:** `feature/tiwy-absensi`
- **Tanggung Jawab:**
  1. Membuat entitas `Models/Absensi.vb` (`IdAbsensi`, `IdMahasiswa`, `IdMataKuliah`, `Tanggal`, `PertemuanKe`, `StatusKehadiran`, `Keterangan`).
  2. Membuat `Data/AbsensiRepository.vb` dengan query `INNER JOIN` ke tabel `Mahasiswa` dan `MataKuliah`, pengecekan anti-duplikat harian (`IsDuplicate`), statistik jumlah per status (`GetStatusCounts`), serta filter lengkap (keyword, mata kuliah, status, rentang tanggal).
  3. Mendesain dan mengimplementasikan `Forms/FrmAbsensi` dengan 4 kartu status klikable (`Hadir`, `Izin`, `Sakit`, `Alpa`), lencana warna status pada `DataGridView`, validasi lengkap, konfirmasi `MessageBox`, serta fitur bonus **Ekspor Rekap CSV**.
  4. Mengoordinasikan penyusunan Laporan Akhir Proyek (PDF) bersama Habil, Annisa, dan Sultan.
- **File Tanggung Jawab:** `Models/Absensi.vb`, `Data/AbsensiRepository.vb`, `Forms/FrmAbsensi.*`.
- **Status:** `[x]` Selesai & terverifikasi.

