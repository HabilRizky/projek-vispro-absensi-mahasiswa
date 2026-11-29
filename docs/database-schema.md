# Desain Database Relasional — Sistem Absensi Mahasiswa

Database **SQL Server LocalDB** (`AbsensiMahasiswaDB`) terdiri dari 4 tabel relasional:

1. **`Users`** (`IdUser PK`, `Username UNIQUE`, `Password`, `NamaLengkap`, `Role`)
2. **`Mahasiswa`** (`IdMahasiswa PK`, `Nim UNIQUE`, `Nama`, `ProgramStudi`, `Angkatan`, `Email`, `NoHp`)
3. **`MataKuliah`** (`IdMataKuliah PK`, `KodeMk UNIQUE`, `NamaMk`, `Sks`, `Semester`, `DosenPengampu`)
4. **`Absensi`** (`IdAbsensi PK`, `IdMahasiswa FK -> Mahasiswa`, `IdMataKuliah FK -> MataKuliah`, `Tanggal`, `PertemuanKe`, `StatusKehadiran`, `Keterangan`, `UNIQUE(IdMahasiswa, IdMataKuliah, Tanggal)`)

## Relasi & Integritas
- **Mahasiswa (1) → Absensi (N):** `FK_Absensi_Mahasiswa` (`ON DELETE NO ACTION`) mencegah penghapusan mahasiswa yang sudah memiliki riwayat kehadiran.
- **MataKuliah (1) → Absensi (N):** `FK_Absensi_MataKuliah` (`ON DELETE NO ACTION`) mencegah penghapusan mata kuliah yang sudah dipakai pada pencatatan absensi.
- **Anti-Duplikat Harian:** `UQ_Absensi_UnikPerHari` menjamin 1 mahasiswa hanya memiliki maksimal 1 catatan kehadiran per mata kuliah pada tanggal yang sama.

## Menjalankan Skrip Manual di LocalDB
```powershell
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\schema.sql
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i database\seed.sql
```

