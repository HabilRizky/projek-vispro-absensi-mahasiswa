Imports System.ComponentModel
Imports System.Threading.Tasks

''' <summary>
''' Form Login (Fitur Bonus) dengan inisialisasi database asynchronous dan navigasi ke FrmRegister.
''' </summary>
Public Class FrmLogin
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInIdUser As Integer = 0

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInUsername As String = String.Empty

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInNamaLengkap As String = String.Empty

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInRole As String = String.Empty

    Private btnDbSettings As Button
    Private btnEyePassword As Button
    Private _layoutUpgraded As Boolean = False

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not _layoutUpgraded Then
            _layoutUpgraded = True

            ' Hapus tulisan akun demo & checkbox lama, ganti dengan ikon mata di sebelah kolom password
            lblDemoHint.Visible = False
            chkShowPassword.Visible = False
            btnEyePassword = UiHelper.AttachPasswordEyeToggle(txtPassword)

            ' Rapikan jarak vertikal setelah elemen lama dihilangkan
            btnLogin.Location = New Point(28, 246)
            btnDaftarAkun.Location = New Point(186, 246)
            btnKeluar.Location = New Point(326, 246)
            lblDbStatus.Location = New Point(28, 308)
            lblDbStatus.AutoSize = False
            lblDbStatus.Size = New Size(268, 22)

            btnDbSettings = New Button() With {
                .BackColor = Color.FromArgb(241, 245, 249),
                .Cursor = Cursors.Hand,
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
                .ForeColor = UiHelper.TextPrimaryColor,
                .Location = New Point(304, 302),
                .Name = "btnDbSettings",
                .Size = New Size(112, 28),
                .Text = "Pengaturan DB",
                .UseVisualStyleBackColor = False
            }
            btnDbSettings.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225)
            AddHandler btnDbSettings.Click, AddressOf btnDbSettings_Click
            Me.Controls.Add(btnDbSettings)
            btnDbSettings.BringToFront()

            ' Izinkan full-size (maximize / resize) dengan kartu putih rapi di tengah
            UiHelper.WrapInCenteredAuthCard(Me, New Size(444, 352))
            Me.ClientSize = New Size(500, 410)
            Me.MinimumSize = New Size(476, 404)
        End If

        lblDbStatus.Text = "Status DB: Memeriksa koneksi..."
        lblDbStatus.ForeColor = UiHelper.TextMutedColor
        btnInitDb.Visible = False
        txtUsername.Focus()
    End Sub

    Private Async Sub btnDbSettings_Click(sender As Object, e As EventArgs)
        Using dlg As New FrmDbSettings()
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                Await CheckAndInitializeDatabaseAsync(showDialogOnError:=False)
            End If
        End Using
    End Sub

    Private Async Sub FrmLogin_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Await CheckAndInitializeDatabaseAsync(showDialogOnError:=False)
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim err As String = String.Empty
        If Not ValidationHelper.ValidateRequired(txtUsername, "Username", err) Then
            UiHelper.ShowWarning(err, "Validasi Login")
            Return
        End If
        If Not ValidationHelper.ValidateRequired(txtPassword, "Password", err) Then
            UiHelper.ShowWarning(err, "Validasi Login")
            Return
        End If

        Try
            Dim userRow As DataRow = DatabaseHelper.AuthenticateUser(txtUsername.Text, txtPassword.Text)
            If userRow Is Nothing Then
                UiHelper.ShowError("Username atau password salah. Silakan periksa kembali.", "Login Gagal")
                txtPassword.Clear()
                txtPassword.Focus()
                Return
            End If

            LoggedInIdUser = Convert.ToInt32(userRow("IdUser"))
            LoggedInUsername = Convert.ToString(userRow("Username"))
            LoggedInNamaLengkap = Convert.ToString(userRow("NamaLengkap"))
            LoggedInRole = Convert.ToString(userRow("Role"))
            SessionContext.SetSession(LoggedInIdUser, LoggedInUsername, LoggedInNamaLengkap, LoggedInRole)
            DatabaseHelper.LogActivity("Autentikasi", "Login", $"Pengguna '{LoggedInUsername}' ({LoggedInRole}) masuk ke sistem.")

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal terhubung ke database.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        End Try
    End Sub

    Private Sub btnDaftarAkun_Click(sender As Object, e As EventArgs) Handles btnDaftarAkun.Click
        Using regForm As New FrmRegister()
            If regForm.ShowDialog(Me) = DialogResult.OK Then
                txtUsername.Text = regForm.RegisteredUsername
                txtPassword.Clear()
                txtPassword.Focus()
            End If
        End Using
    End Sub

    Private Async Sub btnInitDb_Click(sender As Object, e As EventArgs) Handles btnInitDb.Click
        Await CheckAndInitializeDatabaseAsync(showDialogOnError:=True)
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Async Function CheckAndInitializeDatabaseAsync(showDialogOnError As Boolean) As Task
        lblDbStatus.Text = "Status DB: Memeriksa koneksi..."
        lblDbStatus.ForeColor = UiHelper.TextMutedColor
        btnLogin.Enabled = False
        btnDaftarAkun.Enabled = False
        btnInitDb.Enabled = False

        Dim result = Await Task.Run(
            Function()
                Dim dbError As String = String.Empty
                If DatabaseHelper.ReloadConfigurationAndInitialize(dbError) Then
                    Return (Success:=True, LabelText:=$"DB: {DatabaseHelper.ActiveEngineLabel}", ErrorText:=String.Empty)
                End If
                Return (Success:=False, LabelText:="DB: Belum terhubung (cek Pengaturan DB)", ErrorText:=dbError)
            End Function)

        If Me.IsDisposed Then Return

        btnLogin.Enabled = True
        btnDaftarAkun.Enabled = True
        btnInitDb.Enabled = True
        If btnDbSettings IsNot Nothing Then btnDbSettings.Enabled = True

        If result.Success Then
            lblDbStatus.Text = result.LabelText
            lblDbStatus.ForeColor = UiHelper.SuccessColor
            btnInitDb.Visible = False
        Else
            lblDbStatus.Text = result.LabelText
            lblDbStatus.ForeColor = UiHelper.DangerColor
            btnInitDb.Visible = False
            If showDialogOnError Then
                UiHelper.ShowError($"Inisialisasi database gagal: {result.ErrorText}", "Kesalahan Database")
            End If
        End If
    End Function
End Class

