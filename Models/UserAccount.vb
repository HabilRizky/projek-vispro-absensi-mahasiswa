''' <summary>
''' Entitas Akun Pengguna Aplikasi (Tabel Users).
''' </summary>
Public Class UserAccount
    Public Property IdUser As Integer
    Public Property Username As String = String.Empty
    Public Property Password As String = String.Empty
    Public Property NamaLengkap As String = String.Empty
    Public Property Role As String = "Dosen"
End Class

