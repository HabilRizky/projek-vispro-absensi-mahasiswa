Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository CRUD Jadwal Perkuliahan dengan JOIN MataKuliah dan deteksi bentrok ruangan/waktu.
''' </summary>
Public Class JadwalKuliahRepository
    Public Shared ReadOnly HariList As String() = {"Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu"}

    Public Function GetAll(Optional keyword As String = "", Optional hariFilter As String = "Semua") As DataTable
        Dim sql As String =
            "SELECT j.IdJadwal, j.IdMataKuliah, mk.KodeMk, mk.NamaMk, mk.DosenPengampu, " &
            "j.Hari, j.JamMulai, j.JamSelesai, j.Ruangan, j.Kelas " &
            "FROM JadwalKuliah j " &
            "INNER JOIN MataKuliah mk ON j.IdMataKuliah = mk.IdMataKuliah " &
            "WHERE 1=1 "

        Dim params As New List(Of SqlParameter)()
        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql &= "AND (mk.KodeMk LIKE @Keyword OR mk.NamaMk LIKE @Keyword OR mk.DosenPengampu LIKE @Keyword OR j.Ruangan LIKE @Keyword OR j.Kelas LIKE @Keyword) "
            params.Add(New SqlParameter("@Keyword", $"%{keyword.Trim()}%"))
        End If

        If Not String.IsNullOrWhiteSpace(hariFilter) AndAlso Not String.Equals(hariFilter, "Semua", StringComparison.OrdinalIgnoreCase) Then
            sql &= "AND j.Hari = @Hari "
            params.Add(New SqlParameter("@Hari", hariFilter.Trim()))
        End If

        sql &= "ORDER BY CASE j.Hari " &
               "WHEN 'Senin' THEN 1 WHEN 'Selasa' THEN 2 WHEN 'Rabu' THEN 3 " &
               "WHEN 'Kamis' THEN 4 WHEN 'Jumat' THEN 5 WHEN 'Sabtu' THEN 6 ELSE 7 END, j.JamMulai ASC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    ''' <summary>
    ''' Memeriksa bentrok jadwal pada hari dan ruangan yang sama (rentang jam saling tumpang tindih).
    ''' </summary>
    Public Function HasRoomConflict(hari As String, ruangan As String, jamMulai As String, jamSelesai As String, Optional excludeId As Integer = 0) As Boolean
        Const sql As String =
            "SELECT COUNT(*) FROM JadwalKuliah " &
            "WHERE Hari = @Hari AND LOWER(Ruangan) = LOWER(@Ruangan) AND IdJadwal <> @ExcludeId " &
            "AND JamMulai < @JamSelesai AND JamSelesai > @JamMulai"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {
            New SqlParameter("@Hari", hari.Trim()),
            New SqlParameter("@Ruangan", ruangan.Trim()),
            New SqlParameter("@ExcludeId", excludeId),
            New SqlParameter("@JamMulai", jamMulai.Trim()),
            New SqlParameter("@JamSelesai", jamSelesai.Trim())
        })
        Return Convert.ToInt32(obj) > 0
    End Function

    Public Function Insert(j As JadwalKuliah) As Boolean
        Const sql As String =
            "INSERT INTO JadwalKuliah (IdMataKuliah, Hari, JamMulai, JamSelesai, Ruangan, Kelas) " &
            "VALUES (@IdMk, @Hari, @JamMulai, @JamSelesai, @Ruangan, @Kelas)"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(j, includeId:=False)) > 0
    End Function

    Public Function Update(j As JadwalKuliah) As Boolean
        Const sql As String =
            "UPDATE JadwalKuliah SET IdMataKuliah = @IdMk, Hari = @Hari, JamMulai = @JamMulai, " &
            "JamSelesai = @JamSelesai, Ruangan = @Ruangan, Kelas = @Kelas WHERE IdJadwal = @IdJadwal"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(j, includeId:=True)) > 0
    End Function

    Public Function Delete(idJadwal As Integer) As Boolean
        Const sql As String = "DELETE FROM JadwalKuliah WHERE IdJadwal = @IdJadwal"
        Return DatabaseHelper.ExecuteNonQuery(sql, {New SqlParameter("@IdJadwal", idJadwal)}) > 0
    End Function

    Private Shared Function BuildParams(j As JadwalKuliah, includeId As Boolean) As SqlParameter()
        Dim list As New List(Of SqlParameter) From {
            New SqlParameter("@IdMk", j.IdMataKuliah),
            New SqlParameter("@Hari", j.Hari.Trim()),
            New SqlParameter("@JamMulai", j.JamMulai.Trim()),
            New SqlParameter("@JamSelesai", j.JamSelesai.Trim()),
            New SqlParameter("@Ruangan", j.Ruangan.Trim()),
            New SqlParameter("@Kelas", j.Kelas.Trim().ToUpperInvariant())
        }
        If includeId Then list.Add(New SqlParameter("@IdJadwal", j.IdJadwal))
        Return list.ToArray()
    End Function
End Class

