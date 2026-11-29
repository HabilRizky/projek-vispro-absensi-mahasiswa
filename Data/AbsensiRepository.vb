Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository CRUD &amp; relasi INNER JOIN untuk tabel Absensi, Mahasiswa, dan MataKuliah (Modul Tiwy).
''' </summary>
Public Class AbsensiRepository
    Public Shared ReadOnly StatusList As String() = {"Hadir", "Izin", "Sakit", "Alpa"}

    Public Function GetAll(
        Optional keyword As String = "",
        Optional idMataKuliah As Integer = 0,
        Optional status As String = "Semua",
        Optional tglDari As DateTime? = Nothing,
        Optional tglSampai As DateTime? = Nothing
    ) As DataTable
        Dim sql As String =
            "SELECT " &
            "a.IdAbsensi, a.IdMahasiswa, m.Nim, m.Nama AS NamaMahasiswa, " &
            "a.IdMataKuliah, mk.KodeMk, mk.NamaMk, " &
            "a.Tanggal, a.PertemuanKe, a.StatusKehadiran, a.Keterangan " &
            "FROM Absensi a " &
            "INNER JOIN Mahasiswa m ON a.IdMahasiswa = m.IdMahasiswa " &
            "INNER JOIN MataKuliah mk ON a.IdMataKuliah = mk.IdMataKuliah " &
            "WHERE 1=1 "

        Dim params As New List(Of SqlParameter)()

        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql &= "AND (m.Nim LIKE @Keyword OR m.Nama LIKE @Keyword OR mk.KodeMk LIKE @Keyword OR mk.NamaMk LIKE @Keyword) "
            params.Add(New SqlParameter("@Keyword", $"%{keyword.Trim()}%"))
        End If

        If idMataKuliah > 0 Then
            sql &= "AND a.IdMataKuliah = @IdMk "
            params.Add(New SqlParameter("@IdMk", idMataKuliah))
        End If

        If Not String.IsNullOrWhiteSpace(status) AndAlso Not String.Equals(status, "Semua", StringComparison.OrdinalIgnoreCase) Then
            sql &= "AND a.StatusKehadiran = @Status "
            params.Add(New SqlParameter("@Status", status.Trim()))
        End If

        If tglDari.HasValue Then
            sql &= "AND a.Tanggal >= @TglDari "
            params.Add(New SqlParameter("@TglDari", tglDari.Value.Date))
        End If

        If tglSampai.HasValue Then
            sql &= "AND a.Tanggal <= @TglSampai "
            params.Add(New SqlParameter("@TglSampai", tglSampai.Value.Date))
        End If

        sql &= "ORDER BY a.Tanggal DESC, a.PertemuanKe DESC, m.Nim ASC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    Public Function IsDuplicate(idMahasiswa As Integer, idMataKuliah As Integer, tanggal As DateTime, Optional excludeId As Integer = 0) As Boolean
        Const sql As String =
            "SELECT COUNT(*) FROM Absensi " &
            "WHERE IdMahasiswa = @IdMhs AND IdMataKuliah = @IdMk AND Tanggal = @Tanggal AND IdAbsensi <> @ExcludeId"
        Dim obj As Object = DatabaseHelper.ExecuteScalar(sql, {
            New SqlParameter("@IdMhs", idMahasiswa),
            New SqlParameter("@IdMk", idMataKuliah),
            New SqlParameter("@Tanggal", tanggal.Date),
            New SqlParameter("@ExcludeId", excludeId)
        })
        Return Convert.ToInt32(obj) > 0
    End Function

    Public Function Insert(absensi As Absensi) As Boolean
        Const sql As String =
            "INSERT INTO Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan) " &
            "VALUES (@IdMhs, @IdMk, @Tanggal, @Pertemuan, @Status, @Ket)"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(absensi, includeId:=False)) > 0
    End Function

    Public Function Update(absensi As Absensi) As Boolean
        Const sql As String =
            "UPDATE Absensi SET IdMahasiswa = @IdMhs, IdMataKuliah = @IdMk, Tanggal = @Tanggal, " &
            "PertemuanKe = @Pertemuan, StatusKehadiran = @Status, Keterangan = @Ket WHERE IdAbsensi = @IdAbsensi"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(absensi, includeId:=True)) > 0
    End Function

    Public Function Delete(idAbsensi As Integer) As Boolean
        Const sql As String = "DELETE FROM Absensi WHERE IdAbsensi = @IdAbsensi"
        Return DatabaseHelper.ExecuteNonQuery(sql, {New SqlParameter("@IdAbsensi", idAbsensi)}) > 0
    End Function

    Public Function GetStatusCounts() As Dictionary(Of String, Integer)
        Dim counts As New Dictionary(Of String, Integer)()
        For Each s As String In StatusList
            counts(s) = 0
        Next

        Dim dt As DataTable = DatabaseHelper.ExecuteQuery("SELECT StatusKehadiran, COUNT(*) AS Jumlah FROM Absensi GROUP BY StatusKehadiran")
        For Each row As DataRow In dt.Rows
            counts(Convert.ToString(row("StatusKehadiran"))) = Convert.ToInt32(row("Jumlah"))
        Next
        Return counts
    End Function

    Private Shared Function BuildParams(a As Absensi, includeId As Boolean) As SqlParameter()
        Dim list As New List(Of SqlParameter) From {
            New SqlParameter("@IdMhs", a.IdMahasiswa),
            New SqlParameter("@IdMk", a.IdMataKuliah),
            New SqlParameter("@Tanggal", a.Tanggal.Date),
            New SqlParameter("@Pertemuan", a.PertemuanKe),
            New SqlParameter("@Status", a.StatusKehadiran.Trim()),
            New SqlParameter("@Ket", If(String.IsNullOrWhiteSpace(a.Keterangan), String.Empty, a.Keterangan.Trim()))
        }
        If includeId Then list.Add(New SqlParameter("@IdAbsensi", a.IdAbsensi))
        Return list.ToArray()
    End Function
End Class

