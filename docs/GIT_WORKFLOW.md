# Panduan Git Workflow — Proyek Absensi Mahasiswa

| Anggota | Peran | Branch Resmi |
| :--- | :--- | :--- |
| **Habil Rizky** | Database Architect, Core Infrastructure, Auth & Dashboard Shell | `feature/habil-database-core` |
| **Annisa** | Master Data Mahasiswa Developer | `feature/annisa-mahasiswa` |
| **Sultan** | Master Data Mata Kuliah Developer | `feature/sultan-matakuliah` |
| **Tiwy** | Transaksi Absensi, Rekap Kehadiran & Laporan Developer | `feature/tiwy-absensi` |

## Alur Kerja Standar
1. Ambil branch utama terbaru: `git checkout main && git pull origin main`
2. Bekerja pada branch masing-masing: `git checkout -b feature/<nama-branch>`
3. Pastikan `dotnet build` lulus dengan `0 Error` sebelum commit.
4. Commit hanya file tanggung jawab masing-masing, push ke origin, lalu buat Pull Request ke `main`.

