''' <summary>
''' Entitas transaksi Absensi Mahasiswa (Tabel Absensi).
''' Status kehadiran: Hadir, Izin, Sakit, Alpa.
''' </summary>
Public Class Absensi
    Public Property IdAbsensi As Integer
    Public Property IdMahasiswa As Integer
    Public Property IdMataKuliah As Integer
    Public Property Tanggal As DateTime = DateTime.Today
    Public Property PertemuanKe As Integer = 1
    Public Property StatusKehadiran As String = "Hadir"
    Public Property Keterangan As String = String.Empty
End Class

