Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository CRUD untuk tabel Mahasiswa (Modul Annisa).
''' </summary>
Public Class MahasiswaRepository
    Public Function GetAll(Optional keyword As String = "", Optional programStudi As String = "Semua", Optional angkatanFilter As Integer = 0) As DataTable
        Dim sql As String =
            "SELECT IdMahasiswa, Nim, Nama, ProgramStudi, Angkatan, Email, NoHp " &
            "FROM Mahasiswa WHERE 1=1 "

        Dim params As New List(Of SqlParameter)()
        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql &= "AND (Nim LIKE @Keyword OR Nama LIKE @Keyword OR Email LIKE @Keyword) "
            params.Add(New SqlParameter("@Keyword", $"%{keyword.Trim()}%"))
        End If

        If Not String.IsNullOrWhiteSpace(programStudi) AndAlso Not String.Equals(programStudi, "Semua", StringComparison.OrdinalIgnoreCase) Then
            sql &= "AND ProgramStudi = @Prodi "
            params.Add(New SqlParameter("@Prodi", programStudi.Trim()))
        End If

        If angkatanFilter > 0 Then
            sql &= "AND Angkatan = @Angkatan "
            params.Add(New SqlParameter("@Angkatan", angkatanFilter))
        End If

        sql &= "ORDER BY Nim ASC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    Public Function GetDistinctAngkatan() As List(Of Integer)
        Dim list As New List(Of Integer)()
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Angkatan FROM Mahasiswa ORDER BY Angkatan DESC")
        For Each row As DataRow In dt.Rows
            list.Add(Convert.ToInt32(row("Angkatan")))
        Next
        Return list
    End Function

    Public Function BulkInsertOrSkip(items As IEnumerable(Of Mahasiswa), ByRef skippedCount As Integer) As Integer
        Dim inserted As Integer = 0
        skippedCount = 0
        For Each m As Mahasiswa In items
            If String.IsNullOrWhiteSpace(m.Nim) OrElse String.IsNullOrWhiteSpace(m.Nama) Then
                skippedCount += 1
                Continue For
            End If
            If IsNimExists(m.Nim, 0) Then
                skippedCount += 1
                Continue For
            End If
            If Insert(m) Then
                inserted += 1
            Else
                skippedCount += 1
            End If
        Next
        Return inserted
    End Function

    Public Function Insert(mhs As Mahasiswa) As Boolean
        Const sql As String =
            "INSERT INTO Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp) " &
            "VALUES (@Nim, @Nama, @Prodi, @Angkatan, @Email, @NoHp)"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(mhs, includeId:=False)) > 0
    End Function

    Public Function Update(mhs As Mahasiswa) As Boolean
        Const sql As String =
            "UPDATE Mahasiswa SET Nim = @Nim, Nama = @Nama, ProgramStudi = @Prodi, " &
            "Angkatan = @Angkatan, Email = @Email, NoHp = @NoHp WHERE IdMahasiswa = @IdMahasiswa"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(mhs, includeId:=True)) > 0
    End Function

    Public Function Delete(idMahasiswa As Integer) As Boolean
        Const sql As String = "DELETE FROM Mahasiswa WHERE IdMahasiswa = @IdMahasiswa"
        Return DatabaseHelper.ExecuteNonQuery(sql, {New SqlParameter("@IdMahasiswa", idMahasiswa)}) > 0
    End Function

    Public Function IsNimExists(nim As String, Optional excludeId As Integer = 0) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM Mahasiswa WHERE Nim = @Nim AND IdMahasiswa <> @ExcludeId"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {
            New SqlParameter("@Nim", nim.Trim()),
            New SqlParameter("@ExcludeId", excludeId)
        })
        Return Convert.ToInt32(obj) > 0
    End Function

    Public Function HasAbsensi(idMahasiswa As Integer) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM Absensi WHERE IdMahasiswa = @IdMahasiswa"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {New SqlParameter("@IdMahasiswa", idMahasiswa)})
        Return Convert.ToInt32(obj) > 0
    End Function

    Private Shared Function BuildParams(mhs As Mahasiswa, includeId As Boolean) As SqlParameter()
        Dim list As New List(Of SqlParameter) From {
            New SqlParameter("@Nim", mhs.Nim.Trim()),
            New SqlParameter("@Nama", mhs.Nama.Trim()),
            New SqlParameter("@Prodi", mhs.ProgramStudi.Trim()),
            New SqlParameter("@Angkatan", mhs.Angkatan),
            New SqlParameter("@Email", If(String.IsNullOrWhiteSpace(mhs.Email), String.Empty, mhs.Email.Trim())),
            New SqlParameter("@NoHp", If(String.IsNullOrWhiteSpace(mhs.NoHp), String.Empty, mhs.NoHp.Trim()))
        }
        If includeId Then list.Add(New SqlParameter("@IdMahasiswa", mhs.IdMahasiswa))
        Return list.ToArray()
    End Function
End Class

