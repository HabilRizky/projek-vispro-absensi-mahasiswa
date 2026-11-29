''' <summary>
''' Entitas data Master Mahasiswa (Tabel Mahasiswa).
''' </summary>
Public Class Mahasiswa
    Public Property IdMahasiswa As Integer
    Public Property Nim As String = String.Empty
    Public Property Nama As String = String.Empty
    Public Property ProgramStudi As String = "Teknik Informatika"
    Public Property Angkatan As Integer = DateTime.Now.Year
    Public Property Email As String = String.Empty
    Public Property NoHp As String = String.Empty
End Class

