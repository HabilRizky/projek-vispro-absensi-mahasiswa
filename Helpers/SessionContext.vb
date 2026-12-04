''' <summary>
''' Konteks sesi pengguna yang sedang login untuk RBAC dan pencatatan Audit Log.
''' </summary>
Public NotInheritable Class SessionContext
    Private Sub New()
    End Sub

    Public Shared Property IdUser As Integer = 0
    Public Shared Property Username As String = "system"
    Public Shared Property NamaLengkap As String = "Administrator"
    Public Shared Property Role As String = "Admin"

    Public Shared ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property IsDosen As Boolean
        Get
            Return String.Equals(Role, "Dosen", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property IsMahasiswa As Boolean
        Get
            Return String.Equals(Role, "Mahasiswa", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Shared ReadOnly Property CanManageMasterData As Boolean
        Get
            Return IsAdmin OrElse IsDosen
        End Get
    End Property

    Public Shared Sub SetSession(id As Integer, user As String, nama As String, userRole As String)
        IdUser = id
        Username = If(String.IsNullOrWhiteSpace(user), "system", user.Trim())
        NamaLengkap = If(String.IsNullOrWhiteSpace(nama), Username, nama.Trim())
        Role = If(String.IsNullOrWhiteSpace(userRole), "Dosen", userRole.Trim())
    End Sub

    Public Shared Sub Clear()
        IdUser = 0
        Username = "system"
        NamaLengkap = String.Empty
        Role = String.Empty
    End Sub
End Class

