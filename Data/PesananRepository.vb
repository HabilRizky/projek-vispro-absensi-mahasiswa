Imports System.Globalization
Imports Microsoft.Data.SqlClient

''' <summary>
''' Repository transaksi pesanan. Seluruh query berparameter dan memakai DatabaseHelper.
''' GetAll menggabungkan Pesanan, Pelanggan, dan Layanan dengan INNER JOIN.
''' </summary>
Public NotInheritable Class PesananRepository
    Private Sub New()
    End Sub

    Public Shared ReadOnly StatusList As String() = {"Antre", "Proses", "Selesai", "Diambil"}

    ''' <summary>
    ''' Menampilkan pesanan beserta Nama Pelanggan dan Nama Layanan, dengan pencarian, filter status, dan rentang tanggal masuk.
    ''' </summary>
    Public Shared Function GetAll(Optional keyword As String = "",
                                  Optional status As String = "Semua",
                                  Optional tglDari As DateTime? = Nothing,
                                  Optional tglSampai As DateTime? = Nothing) As DataTable
        Dim sql As New System.Text.StringBuilder()
        sql.Append("SELECT p.IdPesanan, p.KodePesanan, p.IdPelanggan, pl.Nama AS NamaPelanggan, ")
        sql.Append("p.IdLayanan, l.NamaLayanan, l.Satuan, p.BeratJumlah, p.TotalHarga, ")
        sql.Append("p.TanggalMasuk, p.EstimasiSelesai, p.StatusPengerjaan, p.Catatan ")
        sql.Append("FROM dbo.Pesanan p ")
        sql.Append("INNER JOIN dbo.Pelanggan pl ON p.IdPelanggan = pl.IdPelanggan ")
        sql.Append("INNER JOIN dbo.Layanan l ON p.IdLayanan = l.IdLayanan ")
        sql.Append("WHERE 1 = 1 ")

        Dim params As New List(Of SqlParameter)()

        If Not String.IsNullOrWhiteSpace(keyword) Then
            sql.Append("AND (p.KodePesanan LIKE @Keyword OR pl.Nama LIKE @Keyword) ")
            params.Add(New SqlParameter("@Keyword", "%" & keyword.Trim() & "%"))
        End If

        If Not String.IsNullOrWhiteSpace(status) AndAlso Not status.Equals("Semua", StringComparison.OrdinalIgnoreCase) Then
            sql.Append("AND p.StatusPengerjaan = @Status ")
            params.Add(New SqlParameter("@Status", status))
        End If

        If tglDari.HasValue Then
            sql.Append("AND p.TanggalMasuk >= @TglDari ")
            params.Add(New SqlParameter("@TglDari", tglDari.Value.Date))
        End If

        If tglSampai.HasValue Then
            sql.Append("AND p.TanggalMasuk < @TglSampai ")
            params.Add(New SqlParameter("@TglSampai", tglSampai.Value.Date.AddDays(1)))
        End If

        sql.Append("ORDER BY p.TanggalMasuk DESC, p.IdPesanan DESC")
        Return DatabaseHelper.ExecuteQuery(sql.ToString(), params.ToArray())
    End Function

    ''' <summary>
    ''' Membuat kode unik berformat LDR-yyyyMMdd-NNN (nomor urut naik per hari).
    ''' </summary>
    Public Shared Function GenerateKodePesanan() As String
        Dim prefix As String = "LDR-" & DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture) & "-"
        Dim result As Object = DatabaseHelper.ExecuteScalar(
            "SELECT MAX(KodePesanan) FROM dbo.Pesanan WHERE KodePesanan LIKE @Prefix",
            {New SqlParameter("@Prefix", prefix & "%")})

        Dim nextNumber As Integer = 1
        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
            Dim lastCode As String = Convert.ToString(result)
            Dim lastNumber As Integer
            If Integer.TryParse(lastCode.Substring(prefix.Length), lastNumber) Then
                nextNumber = lastNumber + 1
            End If
        End If

        Return prefix & nextNumber.ToString("000", CultureInfo.InvariantCulture)
    End Function

    Public Shared Function Insert(pesanan As Pesanan) As Boolean
        Const sql As String =
            "INSERT INTO dbo.Pesanan (KodePesanan, IdPelanggan, IdLayanan, BeratJumlah, TotalHarga, TanggalMasuk, EstimasiSelesai, StatusPengerjaan, Catatan) " &
            "VALUES (@Kode, @IdPelanggan, @IdLayanan, @Berat, @Total, @Masuk, @Estimasi, @Status, @Catatan)"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(pesanan, includeId:=False)) > 0
    End Function

    Public Shared Function Update(pesanan As Pesanan) As Boolean
        Const sql As String =
            "UPDATE dbo.Pesanan SET IdPelanggan = @IdPelanggan, IdLayanan = @IdLayanan, BeratJumlah = @Berat, " &
            "TotalHarga = @Total, TanggalMasuk = @Masuk, EstimasiSelesai = @Estimasi, " &
            "StatusPengerjaan = @Status, Catatan = @Catatan WHERE IdPesanan = @IdPesanan"
        Return DatabaseHelper.ExecuteNonQuery(sql, BuildParams(pesanan, includeId:=True)) > 0
    End Function

    Public Shared Function UpdateStatus(idPesanan As Integer, statusBaru As String) As Boolean
        Const sql As String = "UPDATE dbo.Pesanan SET StatusPengerjaan = @Status WHERE IdPesanan = @IdPesanan"
        Return DatabaseHelper.ExecuteNonQuery(sql, {
            New SqlParameter("@Status", statusBaru),
            New SqlParameter("@IdPesanan", idPesanan)}) > 0
    End Function

    Public Shared Function Delete(idPesanan As Integer) As Boolean
        Return DatabaseHelper.ExecuteNonQuery(
            "DELETE FROM dbo.Pesanan WHERE IdPesanan = @IdPesanan",
            {New SqlParameter("@IdPesanan", idPesanan)}) > 0
    End Function

    ''' <summary>
    ''' Jumlah pesanan per status (tanpa filter) untuk kartu ringkasan di atas form.
    ''' </summary>
    Public Shared Function GetStatusCounts() As Dictionary(Of String, Integer)
        Dim counts As New Dictionary(Of String, Integer)()
        For Each s As String In StatusList
            counts(s) = 0
        Next

        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(
            "SELECT StatusPengerjaan, COUNT(*) AS Jumlah FROM dbo.Pesanan GROUP BY StatusPengerjaan")
        For Each row As DataRow In dt.Rows
            counts(Convert.ToString(row("StatusPengerjaan"))) = Convert.ToInt32(row("Jumlah"))
        Next
        Return counts
    End Function

    ''' <summary>
    ''' Data pelanggan untuk cmbPelanggan (IdPelanggan, Nama, NoHp).
    ''' </summary>
    Public Shared Function GetPelangganLookup() As DataTable
        Return DatabaseHelper.ExecuteQuery("SELECT IdPelanggan, Nama, NoHp FROM dbo.Pelanggan ORDER BY Nama")
    End Function

    ''' <summary>
    ''' Data layanan untuk cmbLayanan beserta tarif dan estimasi hari.
    ''' </summary>
    Public Shared Function GetLayananLookup() As DataTable
        Return DatabaseHelper.ExecuteQuery(
            "SELECT IdLayanan, NamaLayanan, Satuan, HargaPerSatuan, EstimasiHari FROM dbo.Layanan ORDER BY NamaLayanan")
    End Function

    Private Shared Function BuildParams(p As Pesanan, includeId As Boolean) As SqlParameter()
        Dim list As New List(Of SqlParameter) From {
            New SqlParameter("@IdPelanggan", p.IdPelanggan),
            New SqlParameter("@IdLayanan", p.IdLayanan),
            New SqlParameter("@Berat", p.BeratJumlah),
            New SqlParameter("@Total", p.TotalHarga),
            New SqlParameter("@Masuk", p.TanggalMasuk),
            New SqlParameter("@Estimasi", p.EstimasiSelesai),
            New SqlParameter("@Status", p.StatusPengerjaan),
            New SqlParameter("@Catatan", If(String.IsNullOrWhiteSpace(p.Catatan), DBNull.Value, CObj(p.Catatan.Trim())))
        }
        If includeId Then
            list.Add(New SqlParameter("@IdPesanan", p.IdPesanan))
        Else
            list.Add(New SqlParameter("@Kode", p.KodePesanan))
        End If
        Return list.ToArray()
    End Function
End Class
