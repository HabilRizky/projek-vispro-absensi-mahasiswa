Imports System.Threading.Tasks

''' <summary>
''' Dialog Pengaturan Koneksi Database — memilih mode Lokal (LocalDB/SQLite) atau Database Online (PostgreSQL Neon/Supabase &amp; SQL Server Online).
''' Konfigurasi disimpan di dbconfig.json di sebelah file .exe agar mudah dibagikan ke tim.
''' </summary>
Public Class FrmDbSettings
    Inherits Form

    Private cmbProvider As ComboBox
    Private txtConnString As TextBox
    Private lblGuide As Label
    Private lblTestStatus As Label
    Private btnTesKoneksi As Button
    Private btnSimpan As Button
    Private btnResetLokal As Button
    Private btnBatal As Button

    Public Sub New()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = Color.White
        Me.ClientSize = New Size(560, 415)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Pengaturan Koneksi Database (Lokal / Online)"

        Dim pnlHead As New Panel() With {.BackColor = UiHelper.SidebarColor, .Dock = DockStyle.Top, .Size = New Size(560, 62)}
        Dim lblHead As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 12.5F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(20, 12), .Text = "Pengaturan Koneksi Database"}
        Dim lblSub As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F), .ForeColor = Color.FromArgb(148, 163, 184), .Location = New Point(21, 37), .Text = "Hubungkan ke DB Online (Neon/Supabase/SQL Server) agar data sinkron di semua laptop."}
        pnlHead.Controls.AddRange({lblHead, lblSub})

        Dim lblMode As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(20, 76), .Text = "Mode Database"}
        cmbProvider = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.5F), .Location = New Point(20, 96), .Size = New Size(520, 26)}
        cmbProvider.Items.AddRange(New Object() {
            "Otomatis Lokal (SQL Server LocalDB / Fallback SQLite Offline)",
            "PostgreSQL Online (Neon.tech / Supabase / Aiven)",
            "SQL Server Online (MonsterASP / Somee / Azure SQL)"
        })

        Dim lblConn As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(20, 134), .Text = "Connection String / URI Database Online"}
        txtConnString = New TextBox() With {
            .Font = New Font("Consolas", 9.0F),
            .Location = New Point(20, 154),
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Size = New Size(520, 82),
            .PlaceholderText = "Tempel URI postgresql://user:pass@host/db?sslmode=require atau Connection String SQL Server..."
        }

        lblGuide = New Label() With {
            .AutoSize = False,
            .Font = New Font("Segoe UI", 8.25F),
            .ForeColor = UiHelper.TextMutedColor,
            .Location = New Point(20, 244),
            .Size = New Size(520, 58),
            .Text = ""
        }

        lblTestStatus = New Label() With {
            .AutoSize = False,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .ForeColor = UiHelper.TextMutedColor,
            .Location = New Point(20, 308),
            .Size = New Size(520, 34),
            .Text = "Status: Belum diuji."
        }

        btnTesKoneksi = UiHelper.CreateFlatButton("Tes & Inisialisasi DB", UiHelper.InfoColor, Color.White, 155, 34)
        btnTesKoneksi.Location = New Point(20, 358)

        btnSimpan = UiHelper.CreateFlatButton("Simpan & Terapkan", UiHelper.PrimaryColor, Color.White, 145, 34)
        btnSimpan.Location = New Point(185, 358)

        btnResetLokal = UiHelper.CreateFlatButton("Mode Lokal", Color.FromArgb(241, 245, 249), Color.FromArgb(51, 65, 85), 102, 34)
        btnResetLokal.Location = New Point(340, 358)

        btnBatal = UiHelper.CreateFlatButton("Batal", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), 88, 34)
        btnBatal.Location = New Point(452, 358)

        Me.Controls.AddRange({pnlHead, lblMode, cmbProvider, lblConn, txtConnString, lblGuide, lblTestStatus, btnTesKoneksi, btnSimpan, btnResetLokal, btnBatal})
        Me.CancelButton = btnBatal

        AddHandler Me.Load, AddressOf FrmDbSettings_Load
        AddHandler cmbProvider.SelectedIndexChanged, AddressOf cmbProvider_SelectedIndexChanged
        AddHandler btnTesKoneksi.Click, AddressOf btnTesKoneksi_Click
        AddHandler btnSimpan.Click, AddressOf btnSimpan_Click
        AddHandler btnResetLokal.Click, AddressOf btnResetLokal_Click
        AddHandler btnBatal.Click, Sub(s, e)
                                       Me.DialogResult = DialogResult.Cancel
                                       Me.Close()
                                   End Sub
    End Sub

    Private Sub FrmDbSettings_Load(sender As Object, e As EventArgs)
        Dim cfg As DbConfig = DbConfig.Load()
        If String.Equals(cfg.Provider, "PostgreSql", StringComparison.OrdinalIgnoreCase) Then
            cmbProvider.SelectedIndex = 1
        ElseIf String.Equals(cfg.Provider, "SqlServer", StringComparison.OrdinalIgnoreCase) Then
            cmbProvider.SelectedIndex = 2
        Else
            cmbProvider.SelectedIndex = 0
        End If
        txtConnString.Text = cfg.ConnectionString
        UpdateProviderHint()
    End Sub

    Private Function GetSelectedProviderKey() As String
        Select Case cmbProvider.SelectedIndex
            Case 1 : Return "PostgreSql"
            Case 2 : Return "SqlServer"
            Case Else : Return "Auto"
        End Select
    End Function

    Private Sub cmbProvider_SelectedIndexChanged(sender As Object, e As EventArgs)
        UpdateProviderHint()
    End Sub

    Private Sub UpdateProviderHint()
        Select Case cmbProvider.SelectedIndex
            Case 1
                txtConnString.Enabled = True
                lblGuide.Text =
                    "Tips PostgreSQL Online (Gratis di Neon.tech / Supabase):" & Environment.NewLine &
                    "• Buat proyek gratis di neon.tech atau supabase.com, lalu salin Connection String URI:" & Environment.NewLine &
                    "  postgresql://user:password@ep-xxx.aws.neon.tech/neondb?sslmode=require"
            Case 2
                txtConnString.Enabled = True
                lblGuide.Text =
                    "Tips SQL Server Online (MonsterASP.NET / Somee / Azure SQL):" & Environment.NewLine &
                    "• Masukkan Connection String lengkap dengan Server, Database, User ID, Password:" & Environment.NewLine &
                    "  Server=dbxxx.monsterasp.net;Database=dbxxx;User Id=dbxxx;Password=xxx;TrustServerCertificate=True;"
            Case Else
                txtConnString.Enabled = False
                lblGuide.Text =
                    "Mode Otomatis Lokal (Offline):" & Environment.NewLine &
                    "• Aplikasi otomatis memakai SQL Server LocalDB jika terpasang, atau fallback ke SQLite lokal" & Environment.NewLine &
                    "  (localdata/AbsensiMahasiswa.db) sehingga langsung bisa dijalankan tanpa internet."
        End Select
    End Sub

    Private Async Sub btnTesKoneksi_Click(sender As Object, e As EventArgs)
        Dim provider As String = GetSelectedProviderKey()
        Dim connStr As String = txtConnString.Text.Trim()

        If provider <> "Auto" AndAlso String.IsNullOrWhiteSpace(connStr) Then
            UiHelper.ShowWarning("Silakan masukkan Connection String / URI database terlebih dahulu.", "Validasi")
            txtConnString.Focus()
            Return
        End If

        SetBusy(True, "Sedang menguji koneksi & memeriksa 6 tabel database...")
        Dim result = Await Task.Run(
            Function()
                Dim err As String = String.Empty
                Dim ok As Boolean = DatabaseHelper.TestCustomConnection(provider, connStr, initializeTables:=True, errorMessage:=err)
                Return (Success:=ok, ErrorText:=err)
            End Function)

        If Me.IsDisposed Then Return
        SetBusy(False)

        If result.Success Then
            lblTestStatus.Text = "Status: Koneksi BERHASIL! Seluruh 6 tabel & data awal sudah siap."
            lblTestStatus.ForeColor = UiHelper.SuccessColor
        Else
            lblTestStatus.Text = $"Status: Gagal — {result.ErrorText}"
            lblTestStatus.ForeColor = UiHelper.DangerColor
        End If
    End Sub

    Private Async Sub btnSimpan_Click(sender As Object, e As EventArgs)
        Dim provider As String = GetSelectedProviderKey()
        Dim connStr As String = txtConnString.Text.Trim()

        If provider <> "Auto" AndAlso String.IsNullOrWhiteSpace(connStr) Then
            UiHelper.ShowWarning("Connection String wajib diisi untuk mode Database Online.", "Validasi")
            txtConnString.Focus()
            Return
        End If

        SetBusy(True, "Menyimpan konfigurasi & menghubungkan database...")
        Dim result = Await Task.Run(
            Function()
                Dim cfg As New DbConfig() With {
                    .Provider = provider,
                    .ConnectionString = If(provider = "Auto", String.Empty, connStr)
                }
                cfg.Save()
                Dim err As String = String.Empty
                Dim ok As Boolean = DatabaseHelper.ReloadConfigurationAndInitialize(err)
                Return (Success:=ok, ErrorText:=err)
            End Function)

        If Me.IsDisposed Then Return
        SetBusy(False)

        If result.Success Then
            UiHelper.ShowInfo(
                $"Konfigurasi database berhasil disimpan ({DatabaseHelper.ActiveEngineLabel})." & Environment.NewLine &
                $"File pengaturan tersimpan di:{Environment.NewLine}{DbConfig.ConfigFilePath}",
                "Database Terhubung")
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            lblTestStatus.Text = $"Status: Gagal terhubung — {result.ErrorText}"
            lblTestStatus.ForeColor = UiHelper.DangerColor
            UiHelper.ShowError($"Konfigurasi tersimpan tetapi koneksi gagal:{Environment.NewLine}{result.ErrorText}", "Koneksi Gagal")
        End If
    End Sub

    Private Sub btnResetLokal_Click(sender As Object, e As EventArgs)
        cmbProvider.SelectedIndex = 0
        txtConnString.Clear()
        DbConfig.ResetToLocal()
        Dim err As String = String.Empty
        DatabaseHelper.ReloadConfigurationAndInitialize(err)
        lblTestStatus.Text = $"Status: Kembali ke Mode Lokal ({DatabaseHelper.ActiveEngineLabel})."
        lblTestStatus.ForeColor = UiHelper.SuccessColor
    End Sub

    Private Sub SetBusy(busy As Boolean, Optional statusText As String = "")
        btnTesKoneksi.Enabled = Not busy
        btnSimpan.Enabled = Not busy
        btnResetLokal.Enabled = Not busy
        cmbProvider.Enabled = Not busy
        txtConnString.Enabled = Not busy AndAlso cmbProvider.SelectedIndex > 0
        If Not String.IsNullOrEmpty(statusText) Then
            lblTestStatus.Text = statusText
            lblTestStatus.ForeColor = UiHelper.TextMutedColor
        End If
    End Sub
End Class

