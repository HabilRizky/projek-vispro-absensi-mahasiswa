Imports System.IO
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient

''' <summary>
''' Ringkasan metrik operasional untuk Dashboard FrmMain.
''' </summary>
Public Class DashboardSummary
    Public Property TotalPelanggan As Integer
    Public Property TotalLayanan As Integer
    Public Property PesananAktif As Integer
    Public Property PesananSelesai As Integer
    Public Property TotalPendapatan As Decimal
End Class

''' <summary>
''' Pusat koneksi dan eksekusi query berparameter untuk SQL Server LocalDB.
''' Digunakan bersama oleh seluruh modul (Habil, Annisa, Sultan, dan Tiwy).
''' </summary>
Public NotInheritable Class DatabaseHelper
    Private Sub New()
    End Sub

    Public Const DatabaseName As String = "ManajemenLaundryDB"

    Public Shared ReadOnly Property ConnectionString As String
        Get
            Return $"Server=(LocalDB)\MSSQLLocalDB;Database={DatabaseName};Integrated Security=True;TrustServerCertificate=True;"
        End Get
    End Property

    Public Shared ReadOnly Property MasterConnectionString As String
        Get
            Return "Server=(LocalDB)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;"
        End Get
    End Property

    ''' <summary>
    ''' Membuat instance SqlConnection baru menuju ManajemenLaundryDB.
    ''' </summary>
    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function

    ''' <summary>
    ''' Menguji apakah koneksi ke ManajemenLaundryDB berhasil dibuka.
    ''' </summary>
    Public Shared Function TestConnection() As Boolean
        Dim err As String = String.Empty
        Return TestConnectionWithMessage(err)
    End Function

    ''' <summary>
    ''' Menguji koneksi ke ManajemenLaundryDB sekaligus mengembalikan pesan error jika gagal.
    ''' </summary>
    Public Shared Function TestConnectionWithMessage(ByRef errorMessage As String) As Boolean
        errorMessage = String.Empty
        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Menjalankan query SELECT berparameter dan mengembalikan hasil sebagai DataTable.
    ''' </summary>
    Public Shared Function ExecuteQuery(sql As String, Optional params As SqlParameter() = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(sql, conn)
                AttachParameters(cmd, params)
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Menjalankan query INSERT, UPDATE, atau DELETE berparameter dan mengembalikan jumlah baris terdampak.
    ''' </summary>
    Public Shared Function ExecuteNonQuery(sql As String, Optional params As SqlParameter() = Nothing) As Integer
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                AttachParameters(cmd, params)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Menjalankan query agregat/skalar (COUNT, SUM, MAX, dll.) dan mengembalikan nilai pertama.
    ''' </summary>
    Public Shared Function ExecuteScalar(sql As String, Optional params As SqlParameter() = Nothing) As Object
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                AttachParameters(cmd, params)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Memastikan database dan seluruh tabel sudah terbentuk pada SQL Server LocalDB.
    ''' Jika file database\schema.sql dan database\seed.sql ditemukan, skrip dijalankan secara idempotent.
    ''' </summary>
    Public Shared Function EnsureDatabaseInitialized(ByRef errorMessage As String) As Boolean
        errorMessage = String.Empty
        Try
            Using masterConn As New SqlConnection(MasterConnectionString)
                masterConn.Open()

                Dim schemaPath As String = ResolveScriptPath("schema.sql")
                If Not String.IsNullOrEmpty(schemaPath) Then
                    ExecuteSqlScriptBatches(masterConn, File.ReadAllText(schemaPath))
                Else
                    ExecuteSqlScriptBatches(masterConn, GetFallbackSchemaSql())
                End If

                Dim seedPath As String = ResolveScriptPath("seed.sql")
                If Not String.IsNullOrEmpty(seedPath) Then
                    ExecuteSqlScriptBatches(masterConn, File.ReadAllText(seedPath))
                Else
                    ExecuteSqlScriptBatches(masterConn, GetFallbackSeedSql())
                End If
            End Using

            Return TestConnectionWithMessage(errorMessage)
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Memverifikasi kredensial login petugas dari tabel Users.
    ''' Mengembalikan DataRow jika valid, atau Nothing jika tidak cocok.
    ''' </summary>
    Public Shared Function AuthenticateUser(username As String, password As String) As DataRow
        Const sql As String = "SELECT IdUser, Username, NamaLengkap, Role FROM dbo.Users WHERE Username = @Username AND Password = @Password"
        Dim params As SqlParameter() = {
            New SqlParameter("@Username", username.Trim()),
            New SqlParameter("@Password", password)
        }
        Dim dt As DataTable = ExecuteQuery(sql, params)
        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)
        End If
        Return Nothing
    End Function

    ''' <summary>
    ''' Mengambil ringkasan data operasional untuk kartu Dashboard pada FrmMain.
    ''' </summary>
    Public Shared Function GetDashboardSummary() As DashboardSummary
        Dim summary As New DashboardSummary()

        Dim totalPelangganObj As Object = ExecuteScalar("SELECT COUNT(*) FROM dbo.Pelanggan")
        Dim totalLayananObj As Object = ExecuteScalar("SELECT COUNT(*) FROM dbo.Layanan")
        Dim pesananAktifObj As Object = ExecuteScalar("SELECT COUNT(*) FROM dbo.Pesanan WHERE StatusPengerjaan IN (N'Antre', N'Proses')")
        Dim pesananSelesaiObj As Object = ExecuteScalar("SELECT COUNT(*) FROM dbo.Pesanan WHERE StatusPengerjaan IN (N'Selesai', N'Diambil')")
        Dim totalPendapatanObj As Object = ExecuteScalar("SELECT ISNULL(SUM(TotalHarga), 0) FROM dbo.Pesanan")

        summary.TotalPelanggan = If(totalPelangganObj IsNot Nothing AndAlso Not IsDBNull(totalPelangganObj), Convert.ToInt32(totalPelangganObj), 0)
        summary.TotalLayanan = If(totalLayananObj IsNot Nothing AndAlso Not IsDBNull(totalLayananObj), Convert.ToInt32(totalLayananObj), 0)
        summary.PesananAktif = If(pesananAktifObj IsNot Nothing AndAlso Not IsDBNull(pesananAktifObj), Convert.ToInt32(pesananAktifObj), 0)
        summary.PesananSelesai = If(pesananSelesaiObj IsNot Nothing AndAlso Not IsDBNull(pesananSelesaiObj), Convert.ToInt32(pesananSelesaiObj), 0)
        summary.TotalPendapatan = If(totalPendapatanObj IsNot Nothing AndAlso Not IsDBNull(totalPendapatanObj), Convert.ToDecimal(totalPendapatanObj), 0D)

        Return summary
    End Function

    ''' <summary>
    ''' Mengambil daftar pesanan terbaru (JOIN Pelanggan dan Layanan) untuk tampilan ringkasan Dashboard.
    ''' </summary>
    Public Shared Function GetRecentOrders(Optional topCount As Integer = 10) As DataTable
        Dim safeTop As Integer = Math.Max(1, Math.Min(topCount, 100))
        Dim sql As String =
            $"SELECT TOP ({safeTop}) " &
            "p.KodePesanan AS [Kode Pesanan], " &
            "pl.Nama AS [Pelanggan], " &
            "l.NamaLayanan AS [Layanan], " &
            "CONCAT(CAST(p.BeratJumlah AS NVARCHAR(20)), N' ', l.Satuan) AS [Jumlah], " &
            "p.TotalHarga AS [Total Harga], " &
            "p.TanggalMasuk AS [Tgl Masuk], " &
            "p.EstimasiSelesai AS [Estimasi Selesai], " &
            "p.StatusPengerjaan AS [Status] " &
            "FROM dbo.Pesanan p " &
            "INNER JOIN dbo.Pelanggan pl ON p.IdPelanggan = pl.IdPelanggan " &
            "INNER JOIN dbo.Layanan l ON p.IdLayanan = l.IdLayanan " &
            "ORDER BY p.TanggalMasuk DESC, p.IdPesanan DESC"

        Return ExecuteQuery(sql)
    End Function

    Private Shared Sub AttachParameters(cmd As SqlCommand, params As SqlParameter())
        If params Is Nothing Then Return
        For Each p As SqlParameter In params
            If p IsNot Nothing Then
                cmd.Parameters.Add(p)
            End If
        Next
    End Sub

    Private Shared Sub ExecuteSqlScriptBatches(conn As SqlConnection, scriptContent As String)
        Dim batches As String() = Regex.Split(scriptContent, "^\s*GO\s*$", RegexOptions.Multiline Or RegexOptions.IgnoreCase)
        For Each batch As String In batches
            Dim trimmed As String = batch.Trim()
            If String.IsNullOrWhiteSpace(trimmed) Then Continue For
            Using cmd As New SqlCommand(trimmed, conn)
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    Private Shared Function ResolveScriptPath(fileName As String) As String
        Dim dir As New DirectoryInfo(AppContext.BaseDirectory)
        For i As Integer = 0 To 5
            If dir Is Nothing Then Exit For
            Dim candidate As String = Path.Combine(dir.FullName, "database", fileName)
            If File.Exists(candidate) Then
                Return candidate
            End If
            dir = dir.Parent
        Next
        Return String.Empty
    End Function

    Private Shared Function GetFallbackSchemaSql() As String
        Return "
IF DB_ID(N'ManajemenLaundryDB') IS NULL
    CREATE DATABASE ManajemenLaundryDB;
GO
USE ManajemenLaundryDB;
GO
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
    CREATE TABLE dbo.Users (
        IdUser INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        NamaLengkap NVARCHAR(100) NOT NULL,
        Role NVARCHAR(30) NOT NULL DEFAULT N'Kasir'
    );
GO
IF OBJECT_ID(N'dbo.Pelanggan', N'U') IS NULL
    CREATE TABLE dbo.Pelanggan (
        IdPelanggan INT IDENTITY(1,1) PRIMARY KEY,
        Nama NVARCHAR(100) NOT NULL,
        NoHp NVARCHAR(20) NOT NULL UNIQUE,
        Alamat NVARCHAR(255) NULL,
        TanggalDaftar DATETIME NOT NULL DEFAULT GETDATE()
    );
GO
IF OBJECT_ID(N'dbo.Layanan', N'U') IS NULL
    CREATE TABLE dbo.Layanan (
        IdLayanan INT IDENTITY(1,1) PRIMARY KEY,
        NamaLayanan NVARCHAR(100) NOT NULL UNIQUE,
        Satuan NVARCHAR(20) NOT NULL CHECK (Satuan IN (N'Kg', N'Pcs')),
        HargaPerSatuan DECIMAL(12,2) NOT NULL CHECK (HargaPerSatuan > 0),
        EstimasiHari INT NOT NULL CHECK (EstimasiHari >= 1),
        Deskripsi NVARCHAR(255) NULL
    );
GO
IF OBJECT_ID(N'dbo.Pesanan', N'U') IS NULL
    CREATE TABLE dbo.Pesanan (
        IdPesanan INT IDENTITY(1,1) PRIMARY KEY,
        KodePesanan NVARCHAR(30) NOT NULL UNIQUE,
        IdPelanggan INT NOT NULL FOREIGN KEY REFERENCES dbo.Pelanggan(IdPelanggan),
        IdLayanan INT NOT NULL FOREIGN KEY REFERENCES dbo.Layanan(IdLayanan),
        BeratJumlah DECIMAL(8,2) NOT NULL CHECK (BeratJumlah > 0),
        TotalHarga DECIMAL(12,2) NOT NULL CHECK (TotalHarga >= 0),
        TanggalMasuk DATETIME NOT NULL DEFAULT GETDATE(),
        EstimasiSelesai DATETIME NOT NULL,
        StatusPengerjaan NVARCHAR(20) NOT NULL DEFAULT N'Antre' CHECK (StatusPengerjaan IN (N'Antre', N'Proses', N'Selesai', N'Diambil')),
        Catatan NVARCHAR(255) NULL
    );
GO"
    End Function

    Private Shared Function GetFallbackSeedSql() As String
        Return "
USE ManajemenLaundryDB;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
    INSERT INTO dbo.Users (Username, Password, NamaLengkap, Role)
    VALUES (N'admin', N'admin123', N'Habil Rizky (Admin)', N'Admin');
GO"
    End Function
End Class
