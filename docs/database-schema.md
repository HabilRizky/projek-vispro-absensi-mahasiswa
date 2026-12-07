# Desain Database Relasional — Sistem Absensi Mahasiswa

Database relasional **PRESENSIKU** mendukung **Supabase PostgreSQL Online** (`https://zaibffnciydfqiihdxxw.supabase.co`), **SQL Server LocalDB** (`AbsensiMahasiswaDB`), dan fallback **SQLite** lokal, terdiri dari 6 tabel relasional:

1. **`Users`** (`IdUser PK`, `Username UNIQUE`, `Password`, `NamaLengkap`, `Role`)
2. **`Mahasiswa`** (`IdMahasiswa PK`, `Nim UNIQUE`, `Nama`, `ProgramStudi`, `Angkatan`, `Email`, `NoHp`)
3. **`MataKuliah`** (`IdMataKuliah PK`, `KodeMk UNIQUE`, `NamaMk`, `Sks`, `Semester`, `DosenPengampu`)
4. **`Absensi`** (`IdAbsensi PK`, `IdMahasiswa FK -> Mahasiswa`, `IdMataKuliah FK -> MataKuliah`, `Tanggal`, `PertemuanKe`, `StatusKehadiran`, `Keterangan`, `UNIQUE(IdMahasiswa, IdMataKuliah, Tanggal)`)
5. **`JadwalKuliah`** (`IdJadwal PK`, `IdMataKuliah FK -> MataKuliah`, `Hari`, `JamMulai`, `JamSelesai`, `Ruangan`, `Kelas`)
6. **`AuditLog`** (`IdLog PK`, `Waktu`, `Username`, `Role`, `Modul`, `Aksi`, `Detail`)

## Relasi & Integritas
- **Mahasiswa (1) → Absensi (N):** `FK_Absensi_Mahasiswa` (`ON DELETE NO ACTION`) mencegah penghapusan mahasiswa yang sudah memiliki riwayat kehadiran.
- **MataKuliah (1) → Absensi (N):** `FK_Absensi_MataKuliah` (`ON DELETE NO ACTION`) mencegah penghapusan mata kuliah yang sudah dipakai pada pencatatan absensi.
- **MataKuliah (1) → JadwalKuliah (N):** `FK_Jadwal_MataKuliah` (`ON DELETE CASCADE`) menghubungkan jadwal perkuliahan dengan mata kuliah terkait, dilengkapi validasi anti-bentrok ruangan & jam di lapisan repository.
- **Anti-Duplikat Harian:** `UQ_Absensi_UnikPerHari` menjamin 1 mahasiswa hanya memiliki maksimal 1 catatan kehadiran per mata kuliah pada tanggal yang sama.
- **Rekam Jejak (Audit Trail):** Setiap login, perubahan master data, pencatatan absensi, ekspor laporan, hingga backup sistem dicatat otomatis ke tabel `AuditLog`.

## Menjalankan Skrip Manual di LocalDB
```powershell
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\schema.sql
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\seed.sql
```

