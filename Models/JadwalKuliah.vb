''' <summary>
''' Entitas Jadwal Perkuliahan (Tabel JadwalKuliah).
''' </summary>
Public Class JadwalKuliah
    Public Property IdJadwal As Integer
    Public Property IdMataKuliah As Integer
    Public Property Hari As String = "Senin"
    Public Property JamMulai As String = "08:00"
    Public Property JamSelesai As String = "10:30"
    Public Property Ruangan As String = String.Empty
    Public Property Kelas As String = "A"
End Class

