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
        Optional tglSampai As DateTime? = Nothing,
        Optional pertemuanKe As Integer = 0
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

        If pertemuanKe > 0 Then
            sql &= "AND a.PertemuanKe = @PertemuanKe "
            params.Add(New SqlParameter("@PertemuanKe", pertemuanKe))
        End If

        sql &= "ORDER BY a.Tanggal DESC, a.PertemuanKe DESC, m.Nim ASC"
        Return DatabaseHelper.ExecuteQuery(sql, params.ToArray())
    End Function

    ''' <summary>
    ''' Mengambil absensi tersimpan pada mata kuliah &amp; tanggal tertentu (untuk pra-isi Absensi Massal).
    ''' </summary>
    Public Function GetAbsensiByKelasTanggal(idMataKuliah As Integer, tanggal As DateTime) As Dictionary(Of Integer, (Status As String, Keterangan As String, PertemuanKe As Integer))
        Dim result As New Dictionary(Of Integer, (Status As String, Keterangan As String, PertemuanKe As Integer))()
        Const sql As String =
            "SELECT IdMahasiswa, StatusKehadiran, Keterangan, PertemuanKe FROM Absensi " &
            "WHERE IdMataKuliah = @IdMk AND Tanggal = @Tanggal"
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(sql, {
            New SqlParameter("@IdMk", idMataKuliah),
            New SqlParameter("@Tanggal", tanggal.Date)
        })
        For Each row As DataRow In dt.Rows
            result(Convert.ToInt32(row("IdMahasiswa"))) = (
                Convert.ToString(row("StatusKehadiran")),
                Convert.ToString(row("Keterangan")),
                Convert.ToInt32(row("PertemuanKe"))
            )
        Next
        Return result
    End Function

    ''' <summary>
    ''' Simpan massal satu kelas sekaligus (otomatis INSERT jika belum ada, UPDATE jika sudah tercatat pada tanggal yang sama).
    ''' </summary>
    Public Function UpsertBulk(items As IEnumerable(Of Absensi), ByRef insertedCount As Integer, ByRef updatedCount As Integer) As Integer
        insertedCount = 0
        updatedCount = 0
        For Each item As Absensi In items
            Const findSql As String =
                "SELECT IdAbsensi FROM Absensi WHERE IdMahasiswa = @IdMhs AND IdMataKuliah = @IdMk AND Tanggal = @Tanggal"
            Dim existingObj As Object = DatabaseHelper.ExecuteScalar(findSql, {
                New SqlParameter("@IdMhs", item.IdMahasiswa),
                New SqlParameter("@IdMk", item.IdMataKuliah),
                New SqlParameter("@Tanggal", item.Tanggal.Date)
            })
            If existingObj IsNot Nothing AndAlso Not IsDBNull(existingObj) Then
                item.IdAbsensi = Convert.ToInt32(existingObj)
                If Update(item) Then updatedCount += 1
            Else
                If Insert(item) Then insertedCount += 1
            End If
        Next
        Return insertedCount + updatedCount
    End Function

    ''' <summary>
    ''' Rekap persentase kehadiran per mahasiswa beserta status kelayakan UAS (&gt;= 75%).
    ''' </summary>
    Public Function GetRekapPerMahasiswa(Optional idMataKuliah As Integer = 0, Optional prodiFilter As String = "Semua", Optional hanyaPeringatan As Boolean = False) As DataTable
        Dim sql As String =
            "SELECT m.IdMahasiswa, m.Nim, m.Nama, m.ProgramStudi, m.Angkatan, " &
            "COUNT(a.IdAbsensi) AS TotalSesi, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Hadir' THEN 1 ELSE 0 END) AS Hadir, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Izin' THEN 1 ELSE 0 END) AS Izin, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Sakit' THEN 1 ELSE 0 END) AS Sakit, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Alpa' THEN 1 ELSE 0 END) AS Alpa " &
            "FROM Mahasiswa m " &
            "LEFT JOIN Absensi a ON m.IdMahasiswa = a.IdMahasiswa "

        Dim params As New List(Of SqlParameter)()
        If idMataKuliah > 0 Then
            sql &= "AND a.IdMataKuliah = @IdMk "
            params.Add(New SqlParameter("@IdMk", idMataKuliah))
        End If

        sql &= "WHERE 1=1 "
        If Not String.IsNullOrWhiteSpace(prodiFilter) AndAlso Not String.Equals(prodiFilter, "Semua", StringComparison.OrdinalIgnoreCase) Then
            sql &= "AND m.ProgramStudi = @Prodi "
            params.Add(New SqlParameter("@Prodi", prodiFilter.Trim()))
        End If

        sql &= "GROUP BY m.IdMahasiswa, m.Nim, m.Nama, m.ProgramStudi, m.Angkatan ORDER BY m.Nim ASC"

        Dim raw As DataTable = DatabaseHelper.ExecuteQuery(sql, params.ToArray())
        Dim dt As New DataTable()
        dt.Columns.Add("IdMahasiswa", GetType(Integer))
        dt.Columns.Add("Nim", GetType(String))
        dt.Columns.Add("Nama", GetType(String))
        dt.Columns.Add("ProgramStudi", GetType(String))
        dt.Columns.Add("TotalSesi", GetType(Integer))
        dt.Columns.Add("Hadir", GetType(Integer))
        dt.Columns.Add("Izin", GetType(Integer))
        dt.Columns.Add("Sakit", GetType(Integer))
        dt.Columns.Add("Alpa", GetType(Integer))
        dt.Columns.Add("Persentase", GetType(Double))
        dt.Columns.Add("StatusUAS", GetType(String))

        For Each r As DataRow In raw.Rows
            Dim total As Integer = If(IsDBNull(r("TotalSesi")), 0, Convert.ToInt32(r("TotalSesi")))
            Dim hadir As Integer = If(IsDBNull(r("Hadir")), 0, Convert.ToInt32(r("Hadir")))
            Dim izin As Integer = If(IsDBNull(r("Izin")), 0, Convert.ToInt32(r("Izin")))
            Dim sakit As Integer = If(IsDBNull(r("Sakit")), 0, Convert.ToInt32(r("Sakit")))
            Dim alpa As Integer = If(IsDBNull(r("Alpa")), 0, Convert.ToInt32(r("Alpa")))
            Dim persen As Double = If(total > 0, Math.Round((hadir * 100.0) / total, 1), 0.0)
            Dim statusUas As String = If(total = 0, "Belum Ada Data", If(persen >= 75.0, "Memenuhi UAS", "Peringatan (<75%)"))

            If hanyaPeringatan AndAlso Not (total > 0 AndAlso persen < 75.0) Then Continue For

            dt.Rows.Add(
                Convert.ToInt32(r("IdMahasiswa")),
                Convert.ToString(r("Nim")),
                Convert.ToString(r("Nama")),
                Convert.ToString(r("ProgramStudi")),
                total, hadir, izin, sakit, alpa, persen, statusUas)
        Next
        Return dt
    End Function

    ''' <summary>
    ''' Rekap statistik kehadiran per mata kuliah (untuk analitik &amp; grafik).
    ''' </summary>
    Public Function GetRekapPerMataKuliah() As DataTable
        Const sql As String =
            "SELECT mk.IdMataKuliah, mk.KodeMk, mk.NamaMk, mk.DosenPengampu, " &
            "COUNT(a.IdAbsensi) AS TotalSesi, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Hadir' THEN 1 ELSE 0 END) AS Hadir, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Izin' THEN 1 ELSE 0 END) AS Izin, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Sakit' THEN 1 ELSE 0 END) AS Sakit, " &
            "SUM(CASE WHEN a.StatusKehadiran = 'Alpa' THEN 1 ELSE 0 END) AS Alpa " &
            "FROM MataKuliah mk " &
            "LEFT JOIN Absensi a ON mk.IdMataKuliah = a.IdMataKuliah " &
            "GROUP BY mk.IdMataKuliah, mk.KodeMk, mk.NamaMk, mk.DosenPengampu " &
            "ORDER BY mk.KodeMk ASC"

        Dim raw As DataTable = DatabaseHelper.ExecuteQuery(sql)
        Dim dt As New DataTable()
        dt.Columns.Add("KodeMk", GetType(String))
        dt.Columns.Add("NamaMk", GetType(String))
        dt.Columns.Add("DosenPengampu", GetType(String))
        dt.Columns.Add("TotalSesi", GetType(Integer))
        dt.Columns.Add("Hadir", GetType(Integer))
        dt.Columns.Add("Izin", GetType(Integer))
        dt.Columns.Add("Sakit", GetType(Integer))
        dt.Columns.Add("Alpa", GetType(Integer))
        dt.Columns.Add("Persentase", GetType(Double))

        For Each r As DataRow In raw.Rows
            Dim total As Integer = If(IsDBNull(r("TotalSesi")), 0, Convert.ToInt32(r("TotalSesi")))
            Dim hadir As Integer = If(IsDBNull(r("Hadir")), 0, Convert.ToInt32(r("Hadir")))
            Dim izin As Integer = If(IsDBNull(r("Izin")), 0, Convert.ToInt32(r("Izin")))
            Dim sakit As Integer = If(IsDBNull(r("Sakit")), 0, Convert.ToInt32(r("Sakit")))
            Dim alpa As Integer = If(IsDBNull(r("Alpa")), 0, Convert.ToInt32(r("Alpa")))
            Dim persen As Double = If(total > 0, Math.Round((hadir * 100.0) / total, 1), 0.0)
            dt.Rows.Add(
                Convert.ToString(r("KodeMk")),
                Convert.ToString(r("NamaMk")),
                Convert.ToString(r("DosenPengampu")),
                total, hadir, izin, sakit, alpa, persen)
        Next
        Return dt
    End Function

    ''' <summary>
    ''' Mengambil riwayat absensi lengkap satu mahasiswa tertentu.
    ''' </summary>
    Public Function GetRiwayatMahasiswa(idMahasiswa As Integer) As DataTable
        Const sql As String =
            "SELECT a.Tanggal, a.PertemuanKe, mk.KodeMk, mk.NamaMk, a.StatusKehadiran, a.Keterangan " &
            "FROM Absensi a " &
            "INNER JOIN MataKuliah mk ON a.IdMataKuliah = mk.IdMataKuliah " &
            "WHERE a.IdMahasiswa = @IdMhs " &
            "ORDER BY a.Tanggal DESC, a.PertemuanKe DESC"
        Return DatabaseHelper.ExecuteQuery(sql, {New SqlParameter("@IdMhs", idMahasiswa)})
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

