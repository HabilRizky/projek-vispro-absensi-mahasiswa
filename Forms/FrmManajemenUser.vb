''' <summary>
''' Form Manajemen Pengguna (Khusus Admin) — kelola akun Admin, Dosen, dan Mahasiswa serta reset password.
''' </summary>
Public Class FrmManajemenUser
    Inherits Form

    Private ReadOnly _repo As New UserRepository()
    Private _selectedId As Integer = 0
    Private _selectedRole As String = String.Empty

    Private pnlFormCard As Panel
    Private txtUsername As TextBox
    Private txtNamaLengkap As TextBox
    Private cmbRole As ComboBox
    Private txtPassword As TextBox
    Private btnTambah As Button
    Private btnUbah As Button
    Private btnHapus As Button
    Private btnBersihkan As Button

    Private pnlGridCard As Panel
    Private txtCari As TextBox
    Private cmbFilterRole As ComboBox
    Private lblJumlah As Label
    Private dgvUsers As DataGridView

    Public Sub New()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiHelper.BackgroundColor
        Me.ClientSize = New Size(905, 576)
        Me.Name = "FrmManajemenUser"
        Me.Text = "Manajemen Pengguna"

        pnlFormCard = New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Top, .Size = New Size(905, 186)}

        Dim lblTitle As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(16, 12), .Text = "Kelola Akun Pengguna & Hak Akses (Role-Based Access Control)", .UseMnemonic = False}

        Dim lblUser As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(16, 40), .Text = "Username"}
        txtUsername = New TextBox() With {.Font = New Font("Segoe UI", 9.5F), .Location = New Point(16, 58), .Size = New Size(190, 24), .PlaceholderText = "min. 4 karakter, tanpa spasi"}

        Dim lblNama As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(220, 40), .Text = "Nama Lengkap"}
        txtNamaLengkap = New TextBox() With {.Font = New Font("Segoe UI", 9.5F), .Location = New Point(220, 58), .Size = New Size(265, 24), .PlaceholderText = "Nama lengkap pengguna"}

        Dim lblRole As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(498, 40), .Text = "Role / Hak Akses"}
        cmbRole = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.5F), .Location = New Point(498, 58), .Size = New Size(145, 24)}
        cmbRole.Items.AddRange(UserRepository.RoleList)

        Dim lblPw As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(656, 40), .Text = "Password (Opsional saat Ubah)"}
        txtPassword = New TextBox() With {.Font = New Font("Segoe UI", 9.5F), .Location = New Point(656, 58), .Size = New Size(225, 24), .UseSystemPasswordChar = True, .PlaceholderText = "Min. 6 karakter"}

        Dim lblNote As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.25F, FontStyle.Italic), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(16, 92), .Text = "Catatan: Admin memiliki akses penuh; Dosen mengelola data & absensi; Mahasiswa hanya melihat jadwal & rekap.", .UseMnemonic = False}

        btnTambah = UiHelper.CreateFlatButton("Tambah Akun", UiHelper.PrimaryColor, Color.White, 118, 32)
        btnTambah.Location = New Point(16, 134)
        btnUbah = UiHelper.CreateFlatButton("Ubah / Reset PW", UiHelper.WarningColor, Color.White, 132, 32)
        btnUbah.Location = New Point(144, 134)
        btnHapus = UiHelper.CreateFlatButton("Hapus Akun", UiHelper.DangerColor, Color.White, 108, 32)
        btnHapus.Location = New Point(286, 134)
        btnBersihkan = UiHelper.CreateFlatButton("Bersihkan", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), 104, 32)
        btnBersihkan.Location = New Point(404, 134)

        pnlFormCard.Controls.AddRange({lblTitle, lblUser, txtUsername, lblNama, txtNamaLengkap, lblRole, cmbRole, lblPw, txtPassword, lblNote, btnTambah, btnUbah, btnHapus, btnBersihkan})

        pnlGridCard = New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Fill, .Padding = New Padding(16)}
        Dim pnlSearch As New Panel() With {.Dock = DockStyle.Top, .Size = New Size(873, 42)}

        Dim lblCari As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(0, 10), .Text = "Cari:"}
        txtCari = New TextBox() With {.Font = New Font("Segoe UI", 9.25F), .Location = New Point(40, 6), .Size = New Size(240, 24), .PlaceholderText = "Username atau nama lengkap..."}

        Dim lblFRole As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(296, 10), .Text = "Role:"}
        cmbFilterRole = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(340, 6), .Size = New Size(135, 24)}
        cmbFilterRole.Items.Add("Semua")
        cmbFilterRole.Items.AddRange(UserRepository.RoleList)

        lblJumlah = New Label() With {.Anchor = AnchorStyles.Top Or AnchorStyles.Right, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(645, 10), .Size = New Size(225, 18), .Text = "Total: 0 akun", .TextAlign = ContentAlignment.MiddleRight}

        pnlSearch.Controls.AddRange({lblCari, txtCari, lblFRole, cmbFilterRole, lblJumlah})

        dgvUsers = New DataGridView() With {.Dock = DockStyle.Fill, .Name = "dgvUsers"}
        pnlGridCard.Controls.Add(dgvUsers)
        pnlGridCard.Controls.Add(pnlSearch)

        Me.Controls.Add(pnlGridCard)
        Me.Controls.Add(New Panel() With {.Dock = DockStyle.Top, .Height = 10, .BackColor = UiHelper.BackgroundColor})
        Me.Controls.Add(pnlFormCard)

        AddHandler Me.Load, AddressOf FrmManajemenUser_Load
        AddHandler btnTambah.Click, AddressOf btnTambah_Click
        AddHandler btnUbah.Click, AddressOf btnUbah_Click
        AddHandler btnHapus.Click, AddressOf btnHapus_Click
        AddHandler btnBersihkan.Click, Sub(s, e) ResetForm()
        AddHandler txtCari.TextChanged, Sub(s, e) LoadData()
        AddHandler cmbFilterRole.SelectedIndexChanged, Sub(s, e) LoadData()
        AddHandler dgvUsers.CellClick, AddressOf dgvUsers_CellClick
        AddHandler dgvUsers.CellFormatting, AddressOf dgvUsers_CellFormatting
    End Sub

    Private Sub FrmManajemenUser_Load(sender As Object, e As EventArgs)
        UiHelper.StyleDataGridView(dgvUsers)
        cmbRole.SelectedIndex = 1
        cmbFilterRole.SelectedIndex = 0
        ResetForm()
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim roleFilter As String = If(cmbFilterRole.SelectedItem IsNot Nothing, cmbFilterRole.SelectedItem.ToString(), "Semua")
            Dim dt As DataTable = _repo.GetAll(txtCari.Text, roleFilter)
            dgvUsers.DataSource = dt

            If dgvUsers.Columns.Contains("IdUser") Then dgvUsers.Columns("IdUser").Visible = False
            If dgvUsers.Columns.Contains("Username") Then dgvUsers.Columns("Username").FillWeight = 110
            If dgvUsers.Columns.Contains("NamaLengkap") Then dgvUsers.Columns("NamaLengkap").HeaderText = "Nama Lengkap" : dgvUsers.Columns("NamaLengkap").FillWeight = 180
            If dgvUsers.Columns.Contains("Role") Then
                dgvUsers.Columns("Role").HeaderText = "Hak Akses"
                dgvUsers.Columns("Role").FillWeight = 80
                dgvUsers.Columns("Role").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            lblJumlah.Text = $"Total: {dt.Rows.Count} akun pengguna"
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat data pengguna: {ex.Message}")
        End Try
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        _selectedRole = String.Empty
        txtUsername.Clear()
        txtNamaLengkap.Clear()
        txtPassword.Clear()
        cmbRole.SelectedIndex = 1
        dgvUsers.ClearSelection()
    End Sub

    Private Function ValidateInput(isUpdate As Boolean) As Boolean
        Dim err As String = String.Empty
        If Not ValidationHelper.ValidateRequired(txtUsername, "Username", err) Then
            UiHelper.ShowWarning(err, "Validasi Pengguna")
            Return False
        End If
        Dim username As String = txtUsername.Text.Trim()
        If username.Length < 4 OrElse username.Contains(" "c) Then
            UiHelper.ShowWarning("Username minimal 4 karakter dan tanpa spasi.", "Validasi Pengguna")
            Return False
        End If
        If Not ValidationHelper.ValidateRequired(txtNamaLengkap, "Nama Lengkap", err) Then
            UiHelper.ShowWarning(err, "Validasi Pengguna")
            Return False
        End If
        If Not isUpdate AndAlso txtPassword.Text.Length < 6 Then
            UiHelper.ShowWarning("Password wajib diisi minimal 6 karakter untuk akun baru.", "Validasi Pengguna")
            Return False
        End If
        If isUpdate AndAlso Not String.IsNullOrEmpty(txtPassword.Text) AndAlso txtPassword.Text.Length < 6 Then
            UiHelper.ShowWarning("Password baru minimal 6 karakter (atau kosongkan jika tidak ingin mengubah).", "Validasi Pengguna")
            Return False
        End If
        Dim excludeId As Integer = If(isUpdate, _selectedId, 0)
        If _repo.IsUsernameExists(username, excludeId) Then
            UiHelper.ShowWarning("Username sudah dipakai oleh pengguna lain.", "Duplikasi Username")
            Return False
        End If
        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs)
        If Not ValidateInput(isUpdate:=False) Then Return
        Try
            Dim u As New UserAccount() With {
                .Username = txtUsername.Text.Trim(),
                .Password = txtPassword.Text,
                .NamaLengkap = txtNamaLengkap.Text.Trim(),
                .Role = cmbRole.SelectedItem.ToString()
            }
            If _repo.Insert(u) Then
                DatabaseHelper.LogActivity("Manajemen User", "Tambah", $"Akun baru '{u.Username}' ({u.Role}) ditambahkan.")
                UiHelper.ShowInfo("Akun pengguna berhasil ditambahkan.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menambah akun: {ex.Message}")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs)
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih akun pada tabel terlebih dahulu.", "Pilih Data")
            Return
        End If
        If Not ValidateInput(isUpdate:=True) Then Return

        Dim newRole As String = cmbRole.SelectedItem.ToString()
        If String.Equals(_selectedRole, "Admin", StringComparison.OrdinalIgnoreCase) AndAlso
           Not String.Equals(newRole, "Admin", StringComparison.OrdinalIgnoreCase) AndAlso
           _repo.CountAdmins() <= 1 Then
            UiHelper.ShowWarning("Tidak dapat mengubah role Admin terakhir di sistem.", "Proteksi Admin")
            Return
        End If

        Try
            Dim u As New UserAccount() With {
                .IdUser = _selectedId,
                .Username = txtUsername.Text.Trim(),
                .Password = txtPassword.Text,
                .NamaLengkap = txtNamaLengkap.Text.Trim(),
                .Role = newRole
            }
            Dim changePw As Boolean = Not String.IsNullOrEmpty(txtPassword.Text)
            If _repo.Update(u, changePw) Then
                DatabaseHelper.LogActivity("Manajemen User", "Ubah", $"Akun '{u.Username}' ({u.Role}) diperbarui" & If(changePw, " + reset password.", "."))
                UiHelper.ShowInfo("Akun pengguna berhasil diperbarui.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal mengubah akun: {ex.Message}")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs)
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih akun yang akan dihapus.", "Pilih Data")
            Return
        End If
        If _selectedId = SessionContext.IdUser Then
            UiHelper.ShowWarning("Anda tidak dapat menghapus akun yang sedang digunakan untuk login.", "Proteksi Akun")
            Return
        End If
        If String.Equals(_selectedRole, "Admin", StringComparison.OrdinalIgnoreCase) AndAlso _repo.CountAdmins() <= 1 Then
            UiHelper.ShowWarning("Admin terakhir tidak dapat dihapus.", "Proteksi Admin")
            Return
        End If
        If Not UiHelper.ConfirmDelete($"akun '{txtUsername.Text.Trim()}'") Then Return
        Try
            If _repo.Delete(_selectedId) Then
                DatabaseHelper.LogActivity("Manajemen User", "Hapus", $"Akun '{txtUsername.Text.Trim()}' dihapus.")
                UiHelper.ShowInfo("Akun pengguna berhasil dihapus.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menghapus akun: {ex.Message}")
        End Try
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvUsers.Rows.Count Then Return
        Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
        _selectedId = Convert.ToInt32(row.Cells("IdUser").Value)
        _selectedRole = Convert.ToString(row.Cells("Role").Value)
        txtUsername.Text = Convert.ToString(row.Cells("Username").Value)
        txtNamaLengkap.Text = Convert.ToString(row.Cells("NamaLengkap").Value)
        cmbRole.SelectedItem = _selectedRole
        txtPassword.Clear()
    End Sub

    Private Sub dgvUsers_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvUsers.Columns(e.ColumnIndex).Name = "Role" Then
            UiHelper.ApplyStatusBadgeCellStyle(e.CellStyle, Convert.ToString(e.Value))
        End If
    End Sub
End Class
