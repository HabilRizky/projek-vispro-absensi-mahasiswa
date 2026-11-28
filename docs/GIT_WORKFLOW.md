# Panduan Git Workflow — Proyek Manajemen Laundry

Dokumen ini mengatur alur kerja kolaborasi Git agar seluruh anggota tim (**Habil, Annisa, Sultan, dan Tiwy**) dapat bekerja secara paralel tanpa konflik (*merge conflict*).

---

## 1. Daftar Branch Resmi

Setiap anggota **wajib** bekerja di branch masing-masing dan **tidak melakukan push langsung ke `main`**:

| Anggota | Peran | Nama Branch Resmi |
| :--- | :--- | :--- |
| **Habil** | Database Architect, Core Infrastructure & Main Shell | `feature/habil-database-core` |
| **Annisa** | Master Data Pelanggan Developer | `feature/annisa-pelanggan` |
| **Sultan** | Master Data Layanan Laundry Developer | `feature/sultan-layanan` |
| **Tiwy** | Transaksi Pesanan, Status Pengerjaan & Laporan | `feature/tiwy-pesanan-status` |

---

## 2. Persiapan Awal (Clone & Buat Branch)

```powershell
# 1. Clone repository
git clone https://github.com/HabilRizky/projek-vispro-manajemen-laundry.git
cd projek-vispro-manajemen-laundry

# 2. Pastikan berada di main terbaru
git checkout main
git pull origin main

# 3. Buat dan pindah ke branch masing-masing (contoh: Annisa)
git checkout -b feature/annisa-pelanggan
```

---

## 3. Menyimpan & Mengunggah Perubahan

Sebelum melakukan `commit`, pastikan proyek **berhasil di-build tanpa error** (`dotnet build` atau *Build Solution* di Visual Studio).

```powershell
# Cek file yang berubah
git status

# Tambahkan hanya file yang menjadi tanggung jawab Anda
git add Models/ Data/ Forms/

# Buat commit dengan pesan yang jelas
git commit -m "feat(pelanggan): implementasi CRUD dan pencarian data pelanggan"

# Push ke branch Anda di GitHub
git push -u origin feature/annisa-pelanggan
```

### Konvensi Pesan Commit
- `feat(<modul>): ...` — Penambahan fitur baru (contoh: `feat(layanan): tambah filter satuan Kg dan Pcs`)
- `fix(<modul>): ...` — Perbaikan bug (contoh: `fix(pesanan): perbaiki hitung total harga desimal`)
- `docs(<modul>): ...` — Perubahan dokumentasi/SQL/laporan
- `refactor(<modul>): ...` — Perapian kode tanpa mengubah perilaku

---

## 4. Sinkronisasi dengan `main`

Setiap kali ada pembaruan baru yang sudah di-merge ke `main` (misalnya `DatabaseHelper.vb` atau `schema.sql`), lakukan sinkronisasi pada branch Anda:

```powershell
git fetch origin
git checkout feature/<nama-branch-anda>
git merge origin/main
```

---

## 5. Membuat Pull Request (PR) ke `main`

1. Buka repository di GitHub: `https://github.com/HabilRizky/projek-vispro-manajemen-laundry`.
2. Klik tombol **`Compare & pull request`** pada branch Anda.
3. Pastikan **base:** `main` dan **compare:** `feature/<nama-branch-anda>`.
4. Isi deskripsi PR dengan:
   - Ringkasan fitur yang dikerjakan.
   - Daftar file yang dibuat/diubah.
   - Hasil uji coba (build sukses & fitur berjalan di Visual Studio).
5. Klik **`Create pull request`** dan konfirmasikan ke tim untuk proses review dan merge.

---

## 6. Aturan Penting
- **Jangan** commit folder `bin/`, `obj/`, `.vs/`, atau file `*.user` (sudah diabaikan oleh `.gitignore`).
- **Jangan** ubah file milik anggota lain tanpa koordinasi terlebih dahulu di grup.
- Perubahan pada `ManajemenLaundry.vbproj` (seperti penambahan NuGet package `Microsoft.Data.SqlClient`) dikoordinasikan melalui **Habil** agar tidak menimbulkan konflik proyek.

