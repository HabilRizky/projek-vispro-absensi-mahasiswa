''' <summary>
''' Dialog Ganti Password untuk pengguna yang sedang aktif login.
''' </summary>
Public Class FrmUbahPassword
    Inherits Form

    Private txtLama As TextBox
    Private txtBaru As TextBox
    Private txtKonfirmasi As TextBox
    Private chkShow As CheckBox
    Private btnSimpan As Button
    Private btnBatal As Button

    Public Sub New()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = Color.White
        Me.ClientSize = New Size(410, 322)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Ubah Password Akun"

        Dim pnlHead As New Panel() With {.BackColor = UiHelper.SidebarColor, .Dock = DockStyle.Top, .Height = 56}
        Dim lblHead As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(18, 16), .Text = $"Ubah Password — {SessionContext.Username}"}
        pnlHead.Controls.Add(lblHead)

        Dim lbl1 As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold), .Location = New Point(22, 74), .Text = "Password Lama"}
        txtLama = New TextBox() With {.Font = New Font("Segoe UI", 10.0F), .Location = New Point(22, 94), .Size = New Size(364, 26), .UseSystemPasswordChar = True}

        Dim lbl2 As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold), .Location = New Point(22, 130), .Text = "Password Baru (minimal 6 karakter)"}
        txtBaru = New TextBox() With {.Font = New Font("Segoe UI", 10.0F), .Location = New Point(22, 150), .Size = New Size(364, 26), .UseSystemPasswordChar = True}

        Dim lbl3 As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold), .Location = New Point(22, 186), .Text = "Konfirmasi Password Baru"}
        txtKonfirmasi = New TextBox() With {.Font = New Font("Segoe UI", 10.0F), .Location = New Point(22, 206), .Size = New Size(364, 26), .UseSystemPasswordChar = True}

        chkShow = New CheckBox() With {.AutoSize = True, .Visible = False}

        btnSimpan = UiHelper.CreateFlatButton("Simpan Password", UiHelper.PrimaryColor, Color.White, 150, 34)
        btnSimpan.Location = New Point(22, 254)

        btnBatal = UiHelper.CreateFlatButton("Batal", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), 100, 34)
        btnBatal.Location = New Point(182, 254)

        Me.ClientSize = New Size(410, 306)
        Me.Controls.AddRange({pnlHead, lbl1, txtLama, lbl2, txtBaru, lbl3, txtKonfirmasi, chkShow, btnSimpan, btnBatal})
        UiHelper.AttachPasswordEyeToggle(txtLama)
        UiHelper.AttachPasswordEyeToggle(txtBaru)
        UiHelper.AttachPasswordEyeToggle(txtKonfirmasi)
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal

        AddHandler chkShow.CheckedChanged, Sub(s, e)
                                               Dim hidePw As Boolean = Not chkShow.Checked
                                               txtLama.UseSystemPasswordChar = hidePw
                                               txtBaru.UseSystemPasswordChar = hidePw
                                               txtKonfirmasi.UseSystemPasswordChar = hidePw
                                           End Sub
        AddHandler btnSimpan.Click, AddressOf btnSimpan_Click
        AddHandler btnBatal.Click, Sub(s, e)
                                       Me.DialogResult = DialogResult.Cancel
                                       Me.Close()
                                   End Sub
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(txtLama.Text) Then
            UiHelper.ShowWarning("Password lama wajib diisi.", "Validasi")
            txtLama.Focus()
            Return
        End If
        If txtBaru.Text.Length < 6 Then
            UiHelper.ShowWarning("Password baru minimal 6 karakter.", "Validasi")
            txtBaru.Focus()
            Return
        End If
        If txtBaru.Text <> txtKonfirmasi.Text Then
            UiHelper.ShowWarning("Konfirmasi password baru tidak cocok.", "Validasi")
            txtKonfirmasi.Focus()
            Return
        End If

        Dim err As String = String.Empty
        If DatabaseHelper.ChangePassword(SessionContext.IdUser, txtLama.Text, txtBaru.Text, err) Then
            UiHelper.ShowInfo("Password berhasil diperbarui.", "Berhasil")
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            UiHelper.ShowError(err, "Gagal Mengubah Password")
        End If
    End Sub
End Class

