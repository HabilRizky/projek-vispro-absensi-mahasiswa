Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository CRUD untuk tabel MataKuliah (Modul Sultan).
''' </summary>
Public Class MataKuliahRepository
    Public Function GetAll(Optional keyword As String = "", Optional semesterFilter As Integer = 0) As DataTable
        Dim sql As String =
            "SELECT IdMataKuliah, KodeMk, NamaMk, Sks, Semester, DosenPengampu " &
            "FROM MataKuliah WHERE 1=1 "

        Dim params As New List(Of SqlParameter)()
        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql &= "AND (KodeMk LIKE @Keyword OR NamaMk LIKE @Keyword OR DosenPengampu LIKE @Keyword) "
            params.Add(New SqlParameter("@Keyword", $"%{keyword.Trim()}%"))
        End If

        If semesterFilter > 0 Then
            sql &= "AND Semester = @Semester "
            params.Add(New SqlParameter("@Semester", semesterFilter))
        End If

        sql &= "ORDER BY Semester ASC, KodeMk ASC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    Public Function Insert(mk As MataKuliah) As Boolean
        Const sql As String =
            "INSERT INTO MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu) " &
            "VALUES (@KodeMk, @NamaMk, @Sks, @Semester, @Dosen)"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(mk, includeId:=False)) > 0
    End Function

    Public Function Update(mk As MataKuliah) As Boolean
        Const sql As String =
            "UPDATE MataKuliah SET KodeMk = @KodeMk, NamaMk = @NamaMk, Sks = @Sks, " &
            "Semester = @Semester, DosenPengampu = @Dosen WHERE IdMataKuliah = @IdMataKuliah"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(mk, includeId:=True)) > 0
    End Function

    Public Function Delete(idMataKuliah As Integer) As Boolean
        Const sql As String = "DELETE FROM MataKuliah WHERE IdMataKuliah = @IdMataKuliah"
        Return DatabaseHelper.ExecuteNonQuery(sql, {New SqlParameter("@IdMataKuliah", idMataKuliah)}) > 0
    End Function

    Public Function IsKodeMkExists(kodeMk As String, Optional excludeId As Integer = 0) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM MataKuliah WHERE KodeMk = @KodeMk AND IdMataKuliah <> @ExcludeId"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {
            New SqlParameter("@KodeMk", kodeMk.Trim().ToUpperInvariant()),
            New SqlParameter("@ExcludeId", excludeId)
        })
        Return Convert.ToInt32(obj) > 0
    End Function

    Public Function HasAbsensi(idMataKuliah As Integer) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM Absensi WHERE IdMataKuliah = @IdMataKuliah"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {New SqlParameter("@IdMataKuliah", idMataKuliah)})
        Return Convert.ToInt32(obj) > 0
    End Function

    Private Shared Function BuildParams(mk As MataKuliah, includeId As Boolean) As SqlParameter()
        Dim list As New List(Of SqlParameter) From {
            New SqlParameter("@KodeMk", mk.KodeMk.Trim().ToUpperInvariant()),
            New SqlParameter("@NamaMk", mk.NamaMk.Trim()),
            New SqlParameter("@Sks", mk.Sks),
            New SqlParameter("@Semester", mk.Semester),
            New SqlParameter("@Dosen", mk.DosenPengampu.Trim())
        }
        If includeId Then list.Add(New SqlParameter("@IdMataKuliah", mk.IdMataKuliah))
        Return list.ToArray()
    End Function
End Class

