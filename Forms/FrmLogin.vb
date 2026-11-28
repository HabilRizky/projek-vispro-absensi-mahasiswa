Imports System.ComponentModel

''' <summary>
''' Form Login sederhana (Fitur Bonus) menggunakan tabel Users pada SQL Server LocalDB.
''' </summary>
Public Class FrmLogin
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInUsername As String = String.Empty

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInNamaLengkap As String = String.Empty

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property LoggedInRole As String = String.Empty

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CheckAndInitializeDatabase(showDialogOnError:=False)
        txtUsername.Focus()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim validationError As String = String.Empty

        If Not ValidationHelper.ValidateRequired(txtUsername, "Username", validationError) Then
            UiHelper.ShowWarning(validationError, "Validasi Login")
            Return
        End If

        If Not ValidationHelper.ValidateRequired(txtPassword, "Password", validationError) Then
            UiHelper.ShowWarning(validationError, "Validasi Login")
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

            LoggedInUsername = Convert.ToString(userRow("Username"))
            LoggedInNamaLengkap = Convert.ToString(userRow("NamaLengkap"))
            LoggedInRole = Convert.ToString(userRow("Role"))

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            UiHelper.ShowError(
                "Gagal terhubung ke database SQL Server LocalDB." & Environment.NewLine &
                "Pastikan instance (LocalDB)\MSSQLLocalDB aktif dan klik tombol 'Inisialisasi DB'." & Environment.NewLine & Environment.NewLine &
                $"Detail: {ex.Message}",
                "Kesalahan Koneksi Database")
        End Try
    End Sub

    Private Sub btnInitDb_Click(sender As Object, e As EventArgs) Handles btnInitDb.Click
        CheckAndInitializeDatabase(showDialogOnError:=True)
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub CheckAndInitializeDatabase(showDialogOnError As Boolean)
        Dim dbError As String = String.Empty

        If DatabaseHelper.TestConnectionWithMessage(dbError) Then
            lblDbStatus.Text = "Status DB: Terhubung (LocalDB)"
            lblDbStatus.ForeColor = UiHelper.SuccessColor
            btnInitDb.Visible = False
            Return
        End If

        If DatabaseHelper.EnsureDatabaseInitialized(dbError) Then
            lblDbStatus.Text = "Status DB: Siap & Terhubung (LocalDB)"
            lblDbStatus.ForeColor = UiHelper.SuccessColor
            btnInitDb.Visible = False
            If showDialogOnError Then
                UiHelper.ShowInfo("Database ManajemenLaundryDB berhasil diinisialisasi beserta data contoh.", "Inisialisasi Berhasil")
            End If
        Else
            lblDbStatus.Text = "Status DB: Belum terhubung"
            lblDbStatus.ForeColor = UiHelper.DangerColor
            btnInitDb.Visible = True
            If showDialogOnError Then
                UiHelper.ShowError(
                    "Tidak dapat menginisialisasi SQL Server LocalDB." & Environment.NewLine &
                    "Pastikan SQL Server Express LocalDB sudah terpasang pada Visual Studio." & Environment.NewLine & Environment.NewLine &
                    $"Detail: {dbError}",
                    "Inisialisasi Database Gagal")
            End If
        End If
    End Sub
End Class
