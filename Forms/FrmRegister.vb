Imports System.ComponentModel

''' <summary>
''' Form Pendaftaran Akun Mahasiswa baru (menyimpan ke Users &amp; otomatis ke tabel Mahasiswa).
''' </summary>
Public Class FrmRegister
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property RegisteredUsername As String = String.Empty

    Private _layoutUpgraded As Boolean = False

    Private Sub FrmRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not _layoutUpgraded Then
            _layoutUpgraded = True
            chkShowPassword.Visible = False
            UiHelper.AttachPasswordEyeToggle(txtPassword)
            UiHelper.AttachPasswordEyeToggle(txtKonfirmasiPassword)

            ' Rapikan posisi tombol daftar/batal setelah checkbox lama dihilangkan
            btnDaftar.Location = New Point(26, 386)
            btnBatal.Location = New Point(306, 386)

            ' Izinkan full-size (maximize / resize) dengan kartu putih rapi di tengah
            UiHelper.WrapInCenteredAuthCard(Me, New Size(454, 446))
            Me.ClientSize = New Size(510, 502)
            Me.MinimumSize = New Size(486, 496)
        End If

        If cmbProdi.Items.Count > 0 Then cmbProdi.SelectedIndex = 0
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        Dim hideChar As Boolean = Not chkShowPassword.Checked
        txtPassword.UseSystemPasswordChar = hideChar
        txtKonfirmasiPassword.UseSystemPasswordChar = hideChar
    End Sub

    Private Sub btnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click
        Dim err As String = String.Empty
        If Not ValidationHelper.ValidateRequired(txtNamaLengkap, "Nama Lengkap", err) Then
            UiHelper.ShowWarning(err, "Validasi Pendaftaran")
            Return
        End If
        If Not ValidationHelper.ValidateRequired(txtNim, "NIM", err) Then
            UiHelper.ShowWarning(err, "Validasi Pendaftaran")
            Return
        End If
        If Not ValidationHelper.IsValidNim(txtNim.Text) Then
            UiHelper.ShowWarning("Format NIM tidak valid (6–20 karakter huruf/angka).", "Validasi Pendaftaran")
            txtNim.Focus()
            Return
        End If
        If Not ValidationHelper.ValidateRequired(txtUsername, "Username", err) Then
            UiHelper.ShowWarning(err, "Validasi Pendaftaran")
            Return
        End If

        Dim username As String = txtUsername.Text.Trim()
        If username.Length < 4 OrElse username.Contains(" "c) Then
            UiHelper.ShowWarning("Username minimal 4 karakter dan tanpa spasi.", "Validasi Pendaftaran")
            txtUsername.Focus()
            Return
        End If
        If txtPassword.Text.Length < 6 Then
            UiHelper.ShowWarning("Password minimal 6 karakter.", "Validasi Pendaftaran")
            txtPassword.Focus()
            Return
        End If
        If txtPassword.Text <> txtKonfirmasiPassword.Text Then
            UiHelper.ShowWarning("Konfirmasi password tidak cocok.", "Validasi Pendaftaran")
            txtKonfirmasiPassword.Focus()
            Return
        End If

        Try
            If DatabaseHelper.IsUsernameExists(username) Then
                UiHelper.ShowWarning("Username sudah terdaftar. Gunakan username lain.", "Duplikasi Username")
                txtUsername.Focus()
                Return
            End If

            Dim prodi As String = If(cmbProdi.SelectedItem IsNot Nothing, cmbProdi.SelectedItem.ToString(), "Teknik Informatika")
            If DatabaseHelper.RegisterAccount(username, txtPassword.Text, txtNamaLengkap.Text, "Mahasiswa", txtNim.Text, prodi, CInt(numAngkatan.Value)) Then
                RegisteredUsername = username
                DatabaseHelper.LogActivity("Autentikasi", "Registrasi", $"Akun mahasiswa baru '{username}' (NIM {txtNim.Text.Trim()}) didaftarkan.")
                UiHelper.ShowInfo($"Akun '{username}' berhasil didaftarkan! Silakan login.", "Pendaftaran Berhasil")
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal mendaftarkan akun: {ex.Message}", "Kesalahan Database")
        End Try
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class

