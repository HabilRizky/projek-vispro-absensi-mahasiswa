Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient
Imports Microsoft.Data.Sqlite

''' <summary>
''' Ringkasan statistik kehadiran untuk Dashboard FrmMain.
''' </summary>
Public Class DashboardSummary
    Public Property TotalMahasiswa As Integer
    Public Property TotalMataKuliah As Integer
    Public Property TotalAbsensi As Integer
    Public Property TotalHadir As Integer
    Public Property TotalIzin As Integer
    Public Property TotalSakit As Integer
    Public Property TotalAlpa As Integer
    Public Property PersentaseHadir As Double
    Public Property JumlahPeringatanUas As Integer
    Public Property TotalJadwal As Integer
End Class

''' <summary>
''' Pusat koneksi dan eksekusi query berparameter.
''' Prioritas utama: SQL Server LocalDB ((LocalDB)\MSSQLLocalDB).
''' Fallback otomatis: SQLite persisten lokal (AbsensiMahasiswa.db) bila LocalDB belum terpasang.
''' </summary>
Public NotInheritable Class DatabaseHelper
    Private Sub New()
    End Sub

    Public Const DatabaseName As String = "AbsensiMahasiswaDB"
    Private Shared _useSqliteFallback As Boolean = False
    Private Shared _initialized As Boolean = False

    Public Shared ReadOnly Property IsUsingLocalDb As Boolean
        Get
            Return Not _useSqliteFallback
        End Get
    End Property

    Public Shared ReadOnly Property ActiveEngineLabel As String
        Get
            If _useSqliteFallback Then
                Return "Local Persistent DB (Fallback SQLite)"
            End If
            Return "SQL Server LocalDB"
        End Get
    End Property

    Public Shared ReadOnly Property ConnectionString As String
        Get
            Return $"Server=(LocalDB)\MSSQLLocalDB;Database={DatabaseName};Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;"
        End Get
    End Property

    Public Shared ReadOnly Property MasterConnectionString As String
        Get
            Return "Server=(LocalDB)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;"
        End Get
    End Property

    Public Shared ReadOnly Property SqliteFilePath As String
        Get
            Dim dir As String = Path.Combine(AppContext.BaseDirectory, "localdata")
            If Not Directory.Exists(dir) Then Directory.CreateDirectory(dir)
            Return Path.Combine(dir, "AbsensiMahasiswa.db")
        End Get
    End Property

    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function

    Private Shared Function GetSqliteConnection() As SqliteConnection
        Dim conn As New SqliteConnection($"Data Source={SqliteFilePath}")
        conn.Open()
        Using pragmaCmd As New SqliteCommand("PRAGMA foreign_keys = ON;", conn)
            pragmaCmd.ExecuteNonQuery()
        End Using
        Return conn
    End Function

    Public Shared Function TestConnectionWithMessage(ByRef errorMessage As String) As Boolean
        errorMessage = String.Empty
        If _useSqliteFallback Then
            Try
                Using conn As SqliteConnection = GetSqliteConnection()
                    Return True
                End Using
            Catch ex As Exception
                errorMessage = ex.Message
                Return False
            End Try
        End If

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

    Public Shared Function ExecuteQuery(sql As String, Optional params As SqlParameter() = Nothing) As DataTable
        EnsureReadyInternal()
        Dim dt As New DataTable()

        If _useSqliteFallback Then
            Using conn As SqliteConnection = GetSqliteConnection()
                Using cmd As New SqliteCommand(sql, conn)
                    AttachSqliteParameters(cmd, params)
                    Using reader As SqliteDataReader = cmd.ExecuteReader()
                        dt.Load(reader)
                    End Using
                End Using
            End Using
            Return dt
        End If

        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(sql, conn)
                AttachSqlParameters(cmd, params)
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Shared Function ExecuteNonQuery(sql As String, Optional params As SqlParameter() = Nothing) As Integer
        EnsureReadyInternal()

        If _useSqliteFallback Then
            Using conn As SqliteConnection = GetSqliteConnection()
                Using cmd As New SqliteCommand(sql, conn)
                    AttachSqliteParameters(cmd, params)
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        End If

        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                AttachSqlParameters(cmd, params)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Shared Function ExecuteScalar(sql As String, Optional params As SqlParameter() = Nothing) As Object
        EnsureReadyInternal()

        If _useSqliteFallback Then
            Using conn As SqliteConnection = GetSqliteConnection()
                Using cmd As New SqliteCommand(sql, conn)
                    AttachSqliteParameters(cmd, params)
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        End If

        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                AttachSqlParameters(cmd, params)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Shared Function EnsureDatabaseInitialized(ByRef errorMessage As String) As Boolean
        errorMessage = String.Empty

        ' 1. Coba SQL Server LocalDB (Primary)
        Try
            Using masterConn As New SqlConnection(MasterConnectionString)
                masterConn.Open()

                Dim schemaPath As String = ResolveScriptPath("schema.sql")
                If Not String.IsNullOrEmpty(schemaPath) Then
                    ExecuteSqlServerScriptBatches(masterConn, File.ReadAllText(schemaPath))
                End If

                Dim seedPath As String = ResolveScriptPath("seed.sql")
                If Not String.IsNullOrEmpty(seedPath) Then
                    ExecuteSqlServerScriptBatches(masterConn, File.ReadAllText(seedPath))
                End If
            End Using

            _useSqliteFallback = False
            _initialized = True
            Return TestConnectionWithMessage(errorMessage)
        Catch
            ' LocalDB tidak terpasang -> fallback ke SQLite persisten lokal
        End Try

        ' 2. Fallback SQLite persisten lokal
        Try
            InitializeSqliteSchemaAndSeed()
            _useSqliteFallback = True
            _initialized = True
            Return True
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Shared Function AuthenticateUser(username As String, password As String) As DataRow
        Const sql As String = "SELECT IdUser, Username, NamaLengkap, Role FROM Users WHERE Username = @Username AND Password = @Password"
        Dim dt As DataTable = ExecuteQuery(sql, {
            New SqlParameter("@Username", username.Trim()),
            New SqlParameter("@Password", password)
        })
        If dt.Rows.Count > 0 Then Return dt.Rows(0)
        Return Nothing
    End Function

    Public Shared Function IsUsernameExists(username As String) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM Users WHERE Username = @Username"
        Dim obj As Object = ExecuteScalar(sql, {New SqlParameter("@Username", username.Trim())})
        Return obj IsNot Nothing AndAlso Not IsDBNull(obj) AndAlso Convert.ToInt32(obj) > 0
    End Function

    ''' <summary>
    ''' Mendaftarkan akun baru (Mahasiswa / Dosen) ke tabel Users.
    ''' Jika Role = Mahasiswa dan NIM diisi, otomatis menambahkan data ke tabel Mahasiswa bila NIM belum ada.
    ''' </summary>
    Public Shared Function RegisterAccount(
        username As String,
        password As String,
        namaLengkap As String,
        role As String,
        Optional nim As String = "",
        Optional programStudi As String = "Teknik Informatika",
        Optional angkatan As Integer = 2024
    ) As Boolean
        EnsureReadyInternal()

        Const insertUserSql As String =
            "INSERT INTO Users (Username, Password, NamaLengkap, Role) " &
            "VALUES (@Username, @Password, @NamaLengkap, @Role)"

        Dim rows As Integer = ExecuteNonQuery(insertUserSql, {
            New SqlParameter("@Username", username.Trim()),
            New SqlParameter("@Password", password),
            New SqlParameter("@NamaLengkap", namaLengkap.Trim()),
            New SqlParameter("@Role", role.Trim())
        })

        If rows > 0 AndAlso String.Equals(role.Trim(), "Mahasiswa", StringComparison.OrdinalIgnoreCase) AndAlso Not String.IsNullOrWhiteSpace(nim) Then
            Dim existsObj As Object = ExecuteScalar("SELECT COUNT(*) FROM Mahasiswa WHERE Nim = @Nim", {New SqlParameter("@Nim", nim.Trim())})
            If Convert.ToInt32(existsObj) = 0 Then
                ExecuteNonQuery(
                    "INSERT INTO Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp) VALUES (@Nim, @Nama, @Prodi, @Angkatan, @Email, @NoHp)",
                    {
                        New SqlParameter("@Nim", nim.Trim()),
                        New SqlParameter("@Nama", namaLengkap.Trim()),
                        New SqlParameter("@Prodi", programStudi.Trim()),
                        New SqlParameter("@Angkatan", angkatan),
                        New SqlParameter("@Email", String.Empty),
                        New SqlParameter("@NoHp", String.Empty)
                    })
            End If
        End If

        Return rows > 0
    End Function

    Public Shared Function GetDashboardSummary() As DashboardSummary
        Dim summary As New DashboardSummary()
        summary.TotalMahasiswa = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Mahasiswa"))
        summary.TotalMataKuliah = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM MataKuliah"))
        summary.TotalAbsensi = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Absensi"))
        summary.TotalHadir = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Absensi WHERE StatusKehadiran = 'Hadir'"))
        summary.TotalIzin = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Absensi WHERE StatusKehadiran = 'Izin'"))
        summary.TotalSakit = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Absensi WHERE StatusKehadiran = 'Sakit'"))
        summary.TotalAlpa = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Absensi WHERE StatusKehadiran = 'Alpa'"))
        summary.PersentaseHadir = If(summary.TotalAbsensi > 0, Math.Round((summary.TotalHadir * 100.0) / summary.TotalAbsensi, 1), 0.0)
        summary.TotalJadwal = Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM JadwalKuliah"))

        Dim dtPerMhs As DataTable = ExecuteQuery(
            "SELECT IdMahasiswa, COUNT(*) AS Total, " &
            "SUM(CASE WHEN StatusKehadiran = 'Hadir' THEN 1 ELSE 0 END) AS Hadir " &
            "FROM Absensi GROUP BY IdMahasiswa")
        Dim warnCount As Integer = 0
        For Each row As DataRow In dtPerMhs.Rows
            Dim tot As Integer = Convert.ToInt32(row("Total"))
            Dim hdr As Integer = Convert.ToInt32(row("Hadir"))
            If tot > 0 AndAlso ((hdr * 100.0) / tot) < 75.0 Then
                warnCount += 1
            End If
        Next
        summary.JumlahPeringatanUas = warnCount
        Return summary
    End Function

    Public Shared Sub LogActivity(modul As String, aksi As String, detail As String)
        Try
            EnsureReadyInternal()
            Const sql As String =
                "INSERT INTO AuditLog (Waktu, Username, Role, Modul, Aksi, Detail) " &
                "VALUES (@Waktu, @Username, @Role, @Modul, @Aksi, @Detail)"
            ExecuteNonQuery(sql, {
                New SqlParameter("@Waktu", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                New SqlParameter("@Username", If(String.IsNullOrWhiteSpace(SessionContext.Username), "system", SessionContext.Username)),
                New SqlParameter("@Role", If(String.IsNullOrWhiteSpace(SessionContext.Role), "System", SessionContext.Role)),
                New SqlParameter("@Modul", If(String.IsNullOrWhiteSpace(modul), "Sistem", modul.Trim())),
                New SqlParameter("@Aksi", If(String.IsNullOrWhiteSpace(aksi), "Aksi", aksi.Trim())),
                New SqlParameter("@Detail", If(String.IsNullOrWhiteSpace(detail), String.Empty, detail.Trim()))
            })
        Catch
            ' Jangan sampai gagal mencatat log mengganggu transaksi utama
        End Try
    End Sub

    Public Shared Function ChangePassword(idUser As Integer, oldPassword As String, newPassword As String, ByRef errorMessage As String) As Boolean
        errorMessage = String.Empty
        Dim matchCount As Integer = Convert.ToInt32(ExecuteScalar(
            "SELECT COUNT(*) FROM Users WHERE IdUser = @IdUser AND Password = @OldPassword",
            {
                New SqlParameter("@IdUser", idUser),
                New SqlParameter("@OldPassword", oldPassword)
            }))
        If matchCount = 0 Then
            errorMessage = "Password lama tidak sesuai."
            Return False
        End If

        Dim updated As Integer = ExecuteNonQuery(
            "UPDATE Users SET Password = @NewPassword WHERE IdUser = @IdUser",
            {
                New SqlParameter("@NewPassword", newPassword),
                New SqlParameter("@IdUser", idUser)
            })
        If updated > 0 Then
            LogActivity("Keamanan", "Ganti Password", $"Pengguna '{SessionContext.Username}' mengganti password.")
            Return True
        End If
        errorMessage = "Gagal memperbarui password."
        Return False
    End Function

    Public Shared Function BackupDatabaseToFolder(baseFolder As String, ByRef createdBackupFolder As String) As Boolean
        EnsureReadyInternal()
        Dim folderName As String = $"Backup_Presensiku_{DateTime.Now:yyyyMMdd_HHmmss}"
        createdBackupFolder = Path.Combine(baseFolder, folderName)
        Directory.CreateDirectory(createdBackupFolder)

        Dim tables As (Name As String, Sql As String)() = {
            ("Users", "SELECT IdUser, Username, NamaLengkap, Role FROM Users ORDER BY IdUser"),
            ("Mahasiswa", "SELECT IdMahasiswa, Nim, Nama, ProgramStudi, Angkatan, Email, NoHp FROM Mahasiswa ORDER BY IdMahasiswa"),
            ("MataKuliah", "SELECT IdMataKuliah, KodeMk, NamaMk, Sks, Semester, DosenPengampu FROM MataKuliah ORDER BY IdMataKuliah"),
            ("JadwalKuliah", "SELECT IdJadwal, IdMataKuliah, Hari, JamMulai, JamSelesai, Ruangan, Kelas FROM JadwalKuliah ORDER BY IdJadwal"),
            ("Absensi", "SELECT IdAbsensi, IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan FROM Absensi ORDER BY IdAbsensi"),
            ("AuditLog", "SELECT IdLog, Waktu, Username, Role, Modul, Aksi, Detail FROM AuditLog ORDER BY IdLog DESC")
        }

        For Each tbl In tables
            Dim dt As DataTable = ExecuteQuery(tbl.Sql)
            ExportDataTableToCsvFile(dt, Path.Combine(createdBackupFolder, $"{tbl.Name}.csv"))
        Next

        If _useSqliteFallback AndAlso File.Exists(SqliteFilePath) Then
            File.Copy(SqliteFilePath, Path.Combine(createdBackupFolder, "AbsensiMahasiswa.db"), overwrite:=True)
        End If

        Dim infoText As String =
            $"Backup Sistem Absensi Mahasiswa (PRESENSIKU){Environment.NewLine}" &
            $"Waktu Backup : {DateTime.Now:dd/MM/yyyy HH:mm:ss}{Environment.NewLine}" &
            $"Engine DB    : {ActiveEngineLabel}{Environment.NewLine}" &
            $"Operator     : {SessionContext.NamaLengkap} ({SessionContext.Role}){Environment.NewLine}"
        File.WriteAllText(Path.Combine(createdBackupFolder, "backup_info.txt"), infoText, New UTF8Encoding(True))

        LogActivity("Sistem", "Backup Data", $"Backup berhasil disimpan ke {createdBackupFolder}")
        Return True
    End Function

    Private Shared Sub ExportDataTableToCsvFile(dt As DataTable, filePath As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("sep=;")
        Dim headers As New List(Of String)()
        For Each col As DataColumn In dt.Columns
            headers.Add($"""{col.ColumnName.Replace("""", """""")}""")
        Next
        sb.AppendLine(String.Join(";", headers))
        For Each row As DataRow In dt.Rows
            Dim vals As New List(Of String)()
            For Each col As DataColumn In dt.Columns
                Dim txt As String = Convert.ToString(row(col))
                vals.Add($"""{txt.Replace("""", """""")}""")
            Next
            sb.AppendLine(String.Join(";", vals))
        Next
        File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(True))
    End Sub

    Public Shared Function GetRecentAttendance(Optional topCount As Integer = 12) As DataTable
        EnsureReadyInternal()
        Dim safeTop As Integer = Math.Max(1, Math.Min(topCount, 100))

        Dim sql As String
        If _useSqliteFallback Then
            sql =
                "SELECT " &
                "a.Tanggal AS [Tanggal], " &
                "('P-' || CAST(a.PertemuanKe AS TEXT)) AS [Pertemuan], " &
                "m.Nim AS [NIM], " &
                "m.Nama AS [Mahasiswa], " &
                "mk.KodeMk AS [Kode MK], " &
                "mk.NamaMk AS [Mata Kuliah], " &
                "a.StatusKehadiran AS [Status], " &
                "a.Keterangan AS [Keterangan] " &
                "FROM Absensi a " &
                "INNER JOIN Mahasiswa m ON a.IdMahasiswa = m.IdMahasiswa " &
                "INNER JOIN MataKuliah mk ON a.IdMataKuliah = mk.IdMataKuliah " &
                $"ORDER BY a.Tanggal DESC, a.IdAbsensi DESC LIMIT {safeTop}"
        Else
            sql =
                $"SELECT TOP ({safeTop}) " &
                "a.Tanggal AS [Tanggal], " &
                "CONCAT(N'P-', CAST(a.PertemuanKe AS NVARCHAR(10))) AS [Pertemuan], " &
                "m.Nim AS [NIM], " &
                "m.Nama AS [Mahasiswa], " &
                "mk.KodeMk AS [Kode MK], " &
                "mk.NamaMk AS [Mata Kuliah], " &
                "a.StatusKehadiran AS [Status], " &
                "a.Keterangan AS [Keterangan] " &
                "FROM Absensi a " &
                "INNER JOIN Mahasiswa m ON a.IdMahasiswa = m.IdMahasiswa " &
                "INNER JOIN MataKuliah mk ON a.IdMataKuliah = mk.IdMataKuliah " &
                "ORDER BY a.Tanggal DESC, a.IdAbsensi DESC"
        End If

        Return ExecuteQuery(sql)
    End Function

    Private Shared Sub EnsureReadyInternal()
        If _initialized Then Return
        Dim err As String = String.Empty
        EnsureDatabaseInitialized(err)
    End Sub

    Private Shared Sub AttachSqlParameters(cmd As SqlCommand, params As SqlParameter())
        If params Is Nothing Then Return
        For Each p As SqlParameter In params
            If p IsNot Nothing Then
                cmd.Parameters.Add(New SqlParameter(p.ParameterName, If(p.Value, DBNull.Value)))
            End If
        Next
    End Sub

    Private Shared Sub AttachSqliteParameters(cmd As SqliteCommand, params As SqlParameter())
        If params Is Nothing Then Return
        For Each p As SqlParameter In params
            If p IsNot Nothing Then
                Dim val As Object = If(p.Value, DBNull.Value)
                If TypeOf val Is DateTime Then
                    val = DirectCast(val, DateTime).ToString("yyyy-MM-dd")
                End If
                cmd.Parameters.AddWithValue(p.ParameterName, val)
            End If
        Next
    End Sub

    Private Shared Sub ExecuteSqlServerScriptBatches(conn As SqlConnection, scriptContent As String)
        Dim batches As String() = Regex.Split(scriptContent, "^\s*GO\s*$", RegexOptions.Multiline Or RegexOptions.IgnoreCase)
        For Each batch As String In batches
            Dim trimmed As String = batch.Trim()
            If String.IsNullOrWhiteSpace(trimmed) Then Continue For
            Using cmd As New SqlCommand(trimmed, conn)
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    Private Shared Sub InitializeSqliteSchemaAndSeed()
        Using conn As SqliteConnection = GetSqliteConnection()
            Dim ddl As String = "
CREATE TABLE IF NOT EXISTS Users (
    IdUser INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    NamaLengkap TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Dosen'
);

CREATE TABLE IF NOT EXISTS Mahasiswa (
    IdMahasiswa INTEGER PRIMARY KEY AUTOINCREMENT,
    Nim TEXT NOT NULL UNIQUE,
    Nama TEXT NOT NULL,
    ProgramStudi TEXT NOT NULL,
    Angkatan INTEGER NOT NULL CHECK (Angkatan BETWEEN 2015 AND 2035),
    Email TEXT NULL,
    NoHp TEXT NULL
);

CREATE TABLE IF NOT EXISTS MataKuliah (
    IdMataKuliah INTEGER PRIMARY KEY AUTOINCREMENT,
    KodeMk TEXT NOT NULL UNIQUE,
    NamaMk TEXT NOT NULL,
    Sks INTEGER NOT NULL CHECK (Sks BETWEEN 1 AND 6),
    Semester INTEGER NOT NULL CHECK (Semester BETWEEN 1 AND 8),
    DosenPengampu TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Absensi (
    IdAbsensi INTEGER PRIMARY KEY AUTOINCREMENT,
    IdMahasiswa INTEGER NOT NULL,
    IdMataKuliah INTEGER NOT NULL,
    Tanggal TEXT NOT NULL,
    PertemuanKe INTEGER NOT NULL CHECK (PertemuanKe BETWEEN 1 AND 16),
    StatusKehadiran TEXT NOT NULL CHECK (StatusKehadiran IN ('Hadir', 'Izin', 'Sakit', 'Alpa')),
    Keterangan TEXT NULL,
    FOREIGN KEY (IdMahasiswa) REFERENCES Mahasiswa(IdMahasiswa) ON DELETE RESTRICT,
    FOREIGN KEY (IdMataKuliah) REFERENCES MataKuliah(IdMataKuliah) ON DELETE RESTRICT,
    UNIQUE (IdMahasiswa, IdMataKuliah, Tanggal)
);

CREATE TABLE IF NOT EXISTS JadwalKuliah (
    IdJadwal INTEGER PRIMARY KEY AUTOINCREMENT,
    IdMataKuliah INTEGER NOT NULL,
    Hari TEXT NOT NULL CHECK (Hari IN ('Senin', 'Selasa', 'Rabu', 'Kamis', 'Jumat', 'Sabtu')),
    JamMulai TEXT NOT NULL,
    JamSelesai TEXT NOT NULL,
    Ruangan TEXT NOT NULL,
    Kelas TEXT NOT NULL DEFAULT 'A',
    FOREIGN KEY (IdMataKuliah) REFERENCES MataKuliah(IdMataKuliah) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS AuditLog (
    IdLog INTEGER PRIMARY KEY AUTOINCREMENT,
    Waktu TEXT NOT NULL,
    Username TEXT NOT NULL,
    Role TEXT NOT NULL,
    Modul TEXT NOT NULL,
    Aksi TEXT NOT NULL,
    Detail TEXT NULL
);"
            Using cmd As New SqliteCommand(ddl, conn)
                cmd.ExecuteNonQuery()
            End Using

            If CLng(New SqliteCommand("SELECT COUNT(*) FROM Users", conn).ExecuteScalar()) = 0 Then
                Using cmd As New SqliteCommand("
INSERT INTO Users (Username, Password, NamaLengkap, Role) VALUES
('admin', 'admin123', 'Habil Rizky', 'Admin'),
('dosen', 'dosen123', 'Dr. Hendra Wijaya, M.Kom', 'Dosen');", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If CLng(New SqliteCommand("SELECT COUNT(*) FROM Mahasiswa", conn).ExecuteScalar()) = 0 Then
                Using cmd As New SqliteCommand("
INSERT INTO Mahasiswa (Nim, Nama, ProgramStudi, Angkatan, Email, NoHp) VALUES
('230101001', 'Habil Rizky', 'Teknik Informatika', 2023, 'habil.rizky@kampus.ac.id', '081234560001'),
('230101002', 'Annisa Putri', 'Teknik Informatika', 2023, 'annisa.putri@kampus.ac.id', '081234560002'),
('230101003', 'Sultan Pratama', 'Sistem Informasi', 2023, 'sultan.pratama@kampus.ac.id', '081234560003'),
('230101004', 'Tiwy Rahmadani', 'Sistem Informasi', 2023, 'tiwy.rahmadani@kampus.ac.id', '081234560004'),
('240101005', 'Raka Saputra', 'Teknik Informatika', 2024, 'raka.saputra@kampus.ac.id', '081234560005'),
('240101006', 'Nadia Kusuma', 'Ilmu Komputer', 2024, 'nadia.kusuma@kampus.ac.id', '081234560006');", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If CLng(New SqliteCommand("SELECT COUNT(*) FROM MataKuliah", conn).ExecuteScalar()) = 0 Then
                Using cmd As New SqliteCommand("
INSERT INTO MataKuliah (KodeMk, NamaMk, Sks, Semester, DosenPengampu) VALUES
('IF301', 'Pemrograman Visual', 3, 5, 'Dr. Hendra Wijaya, M.Kom'),
('IF302', 'Basis Data Lanjut', 3, 5, 'Rina Marlina, M.T'),
('SI303', 'Rekayasa Perangkat Lunak', 3, 5, 'Bambang Santoso, M.Kom'),
('IF204', 'Struktur Data & Algoritma', 4, 3, 'Dian Anggraini, M.Cs'),
('SI205', 'Jaringan Komputer', 3, 4, 'Fajar Nugroho, M.T');", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If CLng(New SqliteCommand("SELECT COUNT(*) FROM Absensi", conn).ExecuteScalar()) = 0 Then
                Dim t0 As String = DateTime.Today.ToString("yyyy-MM-dd")
                Dim t1 As String = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd")
                Dim t2 As String = DateTime.Today.AddDays(-2).ToString("yyyy-MM-dd")
                Using cmd As New SqliteCommand($"
INSERT INTO Absensi (IdMahasiswa, IdMataKuliah, Tanggal, PertemuanKe, StatusKehadiran, Keterangan) VALUES
(1, 1, '{t0}', 14, 'Hadir', 'Tepat waktu'),
(2, 1, '{t0}', 14, 'Hadir', 'Aktif diskusi'),
(3, 1, '{t0}', 14, 'Izin', 'Izin kegiatan himpunan'),
(4, 1, '{t0}', 14, 'Hadir', 'Tepat waktu'),
(5, 2, '{t1}', 13, 'Sakit', 'Surat dokter terlampir'),
(6, 2, '{t1}', 13, 'Alpa', 'Tanpa keterangan'),
(1, 3, '{t2}', 12, 'Hadir', 'Presentasi kelompok'),
(2, 3, '{t2}', 12, 'Hadir', 'Presentasi kelompok');", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If CLng(New SqliteCommand("SELECT COUNT(*) FROM JadwalKuliah", conn).ExecuteScalar()) = 0 Then
                Using cmd As New SqliteCommand("
INSERT INTO JadwalKuliah (IdMataKuliah, Hari, JamMulai, JamSelesai, Ruangan, Kelas) VALUES
(1, 'Senin', '08:00', '10:30', 'Lab Komputer 1', 'TI-5A'),
(2, 'Selasa', '10:30', '13:00', 'Lab Basis Data', 'TI-5A'),
(3, 'Rabu', '08:00', '10:30', 'Ruang 302', 'SI-5B'),
(4, 'Kamis', '13:00', '16:00', 'Lab Pemrograman 2', 'TI-3A'),
(5, 'Jumat', '09:00', '11:30', 'Lab Jaringan', 'SI-4A');", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If CLng(New SqliteCommand("SELECT COUNT(*) FROM AuditLog", conn).ExecuteScalar()) = 0 Then
                Dim nowStr As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                Using cmd As New SqliteCommand($"
INSERT INTO AuditLog (Waktu, Username, Role, Modul, Aksi, Detail) VALUES
('{nowStr}', 'admin', 'Admin', 'Sistem', 'Inisialisasi', 'Database awal dan data contoh berhasil dimuat.'),
('{nowStr}', 'dosen', 'Dosen', 'Absensi', 'Simpan Massal', 'Mencatat kehadiran pertemuan ke-14 mata kuliah IF301.');", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        End Using
    End Sub

    Private Shared Function ResolveScriptPath(fileName As String) As String
        Dim dir As New DirectoryInfo(AppContext.BaseDirectory)
        For i As Integer = 0 To 5
            If dir Is Nothing Then Exit For
            Dim candidate As String = Path.Combine(dir.FullName, "database", fileName)
            If File.Exists(candidate) Then Return candidate
            dir = dir.Parent
        Next
        Return String.Empty
    End Function
End Class

