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

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblDbStatus.Text = "Status DB: Memeriksa koneksi..."
        lblDbStatus.ForeColor = UiHelper.TextMutedColor
        btnInitDb.Visible = False
        txtUsername.Focus()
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
                If DatabaseHelper.EnsureDatabaseInitialized(dbError) Then
                    Return (Success:=True, LabelText:=$"Status DB: Terhubung ({DatabaseHelper.ActiveEngineLabel})", ErrorText:=String.Empty)
                End If
                Return (Success:=False, LabelText:="Status DB: Belum terhubung", ErrorText:=dbError)
            End Function)

        If Me.IsDisposed Then Return

        btnLogin.Enabled = True
        btnDaftarAkun.Enabled = True
        btnInitDb.Enabled = True

        If result.Success Then
            lblDbStatus.Text = result.LabelText
            lblDbStatus.ForeColor = UiHelper.SuccessColor
            btnInitDb.Visible = False
        Else
            lblDbStatus.Text = result.LabelText
            lblDbStatus.ForeColor = UiHelper.DangerColor
            btnInitDb.Visible = True
            If showDialogOnError Then
                UiHelper.ShowError($"Inisialisasi database gagal: {result.ErrorText}", "Kesalahan Database")
            End If
        End If
    End Function
End Class

