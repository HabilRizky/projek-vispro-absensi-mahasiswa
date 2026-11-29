# Ketentuan Tugas Anggota: HABIL RIZKY (Database Architect, Core Infrastructure, Auth & Dashboard Shell)

- **Branch Resmi:** `feature/habil-database-core`
- **Tanggung Jawab:**
  1. Merancang ERD dan skrip SQL Server LocalDB (`database/schema.sql`, `database/seed.sql`, `docs/database-schema.md`) untuk 4 tabel relasional (`Users`, `Mahasiswa`, `MataKuliah`, `Absensi`).
  2. Membangun `Data/DatabaseHelper.vb` (koneksi berparameter anti SQL Injection, auto-inisialisasi LocalDB + fallback persisten lokal SQLite untuk demo, autentikasi, registrasi akun, dan agregasi Dashboard).
  3. Membangun `Helpers/ValidationHelper.vb` dan `Helpers/UiHelper.vb` (palet warna seragam, styling `DataGridView`, validasi NIM/Email/NoHP, dan `MessageBox` konfirmasi).
  4. Membangun `Forms/FrmLogin`, `Forms/FrmRegister` (pendaftaran akun baru), dan `Forms/FrmMain` (sidebar navigasi multi-form + 4 kartu ringkasan KPI + tabel absensi terbaru).
- **File Tanggung Jawab:** `database/*`, `Data/DatabaseHelper.vb`, `Helpers/*`, `Forms/FrmLogin.*`, `Forms/FrmRegister.*`, `Forms/FrmMain.*`, `docs/database-schema.md`.
- **Status:** `[x]` Selesai & terverifikasi.

