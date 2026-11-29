# Ketentuan Tugas Anggota: ANNISA (Master Data Mahasiswa Developer)

- **Branch Resmi:** `feature/annisa-mahasiswa`
- **Tanggung Jawab:**
  1. Membuat entitas `Models/Mahasiswa.vb` (`IdMahasiswa`, `Nim`, `Nama`, `ProgramStudi`, `Angkatan`, `Email`, `NoHp`).
  2. Membuat `Data/MahasiswaRepository.vb` (`GetAll` dengan pencarian & filter prodi, `Insert`, `Update`, `Delete`, `IsNimExists`, `HasAbsensi`).
  3. Mendesain dan mengimplementasikan `Forms/FrmMahasiswa` dengan CRUD lengkap, `DataGridView`, validasi NIM wajib/unik/angka, validasi email & No. HP, pencarian real-time, filter Program Studi, konfirmasi `MessageBox` hapus, serta proteksi Foreign Key.
  4. Menyiapkan dokumentasi desain GUI, skenario uji, dan screenshot modul Mahasiswa untuk laporan PDF.
- **File Tanggung Jawab:** `Models/Mahasiswa.vb`, `Data/MahasiswaRepository.vb`, `Forms/FrmMahasiswa.*`.
- **Status:** `[x]` Selesai & terverifikasi.

