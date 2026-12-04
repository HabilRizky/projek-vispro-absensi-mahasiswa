Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository Manajemen Pengguna (Admin-only CRUD, ganti role, reset password, proteksi admin terakhir).
''' </summary>
Public Class UserRepository
    Public Shared ReadOnly RoleList As String() = {"Admin", "Dosen", "Mahasiswa"}

    Public Function GetAll(Optional keyword As String = "", Optional roleFilter As String = "Semua") As DataTable
        Dim sql As String =
            "SELECT IdUser, Username, NamaLengkap, Role FROM Users WHERE 1=1 "
        Dim params As New List(Of SqlParameter)()

        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql &= "AND (Username LIKE @Keyword OR NamaLengkap LIKE @Keyword) "
            params.Add(New SqlParameter("@Keyword", $"%{keyword.Trim()}%"))
        End If

        If Not String.IsNullOrWhiteSpace(roleFilter) AndAlso Not String.Equals(roleFilter, "Semua", StringComparison.OrdinalIgnoreCase) Then
            sql &= "AND Role = @Role "
            params.Add(New SqlParameter("@Role", roleFilter.Trim()))
        End If

        sql &= "ORDER BY CASE Role WHEN 'Admin' THEN 1 WHEN 'Dosen' THEN 2 ELSE 3 END, Username ASC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    Public Function IsUsernameExists(username As String, Optional excludeId As Integer = 0) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND IdUser <> @ExcludeId"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {
            New SqlParameter("@Username", username.Trim()),
            New SqlParameter("@ExcludeId", excludeId)
        })
        Return Convert.ToInt32(obj) > 0
    End Function

    Public Function CountAdmins() As Integer
        Dim obj As Object = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Role = 'Admin'")
        Return Convert.ToInt32(obj)
    End Function

    Public Function Insert(u As UserAccount) As Boolean
        Const sql As String =
            "INSERT INTO Users (Username, Password, NamaLengkap, Role) " &
            "VALUES (@Username, @Password, @NamaLengkap, @Role)"
        Return DatabaseHelper.ExecuteNonQuery(sql, {
            New SqlParameter("@Username", u.Username.Trim()),
            New SqlParameter("@Password", u.Password),
            New SqlParameter("@NamaLengkap", u.NamaLengkap.Trim()),
            New SqlParameter("@Role", u.Role.Trim())
        }) > 0
    End Function

    Public Function Update(u As UserAccount, updatePassword As Boolean) As Boolean
        If updatePassword AndAlso Not String.IsNullOrWhiteSpace(u.Password) Then
            Const sqlWithPw As String =
                "UPDATE Users SET Username = @Username, Password = @Password, NamaLengkap = @NamaLengkap, Role = @Role WHERE IdUser = @IdUser"
            Return DatabaseHelper.ExecuteNonQuery(sqlWithPw, {
                New SqlParameter("@Username", u.Username.Trim()),
                New SqlParameter("@Password", u.Password),
                New SqlParameter("@NamaLengkap", u.NamaLengkap.Trim()),
                New SqlParameter("@Role", u.Role.Trim()),
                New SqlParameter("@IdUser", u.IdUser)
            }) > 0
        End If

        Const sql As String =
            "UPDATE Users SET Username = @Username, NamaLengkap = @NamaLengkap, Role = @Role WHERE IdUser = @IdUser"
        Return DatabaseHelper.ExecuteNonQuery(sql, {
            New SqlParameter("@Username", u.Username.Trim()),
            New SqlParameter("@NamaLengkap", u.NamaLengkap.Trim()),
            New SqlParameter("@Role", u.Role.Trim()),
            New SqlParameter("@IdUser", u.IdUser)
        }) > 0
    End Function

    Public Function Delete(idUser As Integer) As Boolean
        Const sql As String = "DELETE FROM Users WHERE IdUser = @IdUser"
        Return DatabaseHelper.ExecuteNonQuery(sql, {New SqlParameter("@IdUser", idUser)}) > 0
    End Function
End Class

