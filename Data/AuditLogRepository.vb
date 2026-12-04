Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository Audit Log (Rekam Jejak Aktivitas Pengguna).
''' </summary>
Public Class AuditLogRepository
    Public Function GetAll(Optional keyword As String = "", Optional modulFilter As String = "Semua") As DataTable
        Dim sql As String =
            "SELECT IdLog, Waktu, Username, Role, Modul, Aksi, Detail FROM AuditLog WHERE 1=1 "
        Dim params As New List(Of SqlParameter)()

        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql &= "AND (Username LIKE @Keyword OR Aksi LIKE @Keyword OR Detail LIKE @Keyword OR Modul LIKE @Keyword) "
            params.Add(New SqlParameter("@Keyword", $"%{keyword.Trim()}%"))
        End If

        If Not String.IsNullOrWhiteSpace(modulFilter) AndAlso Not String.Equals(modulFilter, "Semua", StringComparison.OrdinalIgnoreCase) Then
            sql &= "AND Modul = @Modul "
            params.Add(New SqlParameter("@Modul", modulFilter.Trim()))
        End If

        sql &= "ORDER BY IdLog DESC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    Public Function GetDistinctModules() As List(Of String)
        Dim list As New List(Of String) From {"Semua"}
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Modul FROM AuditLog ORDER BY Modul ASC")
        For Each row As DataRow In dt.Rows
            Dim m As String = Convert.ToString(row("Modul"))
            If Not String.IsNullOrWhiteSpace(m) AndAlso Not list.Contains(m) Then list.Add(m)
        Next
        Return list
    End Function
End Class

