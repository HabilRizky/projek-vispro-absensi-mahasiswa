''' <summary>
''' Form Manajemen Data Mahasiswa — Modul Annisa (CRUD, Validasi NIM, Pencarian, Filter Prodi, Proteksi FK).
''' </summary>
Public Class FrmMahasiswa
    Private ReadOnly _repo As New MahasiswaRepository()
    Private _selectedId As Integer = 0

    Private Sub FrmMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiHelper.StyleDataGridView(dgvMahasiswa)
        cmbProdi.SelectedIndex = 0
        cmbFilterProdi.SelectedIndex = 0
        LoadData()
        ResetForm()
    End Sub

    Private Sub LoadData()
        Try
            Dim prodiFilter As String = If(cmbFilterProdi.SelectedItem IsNot Nothing, cmbFilterProdi.SelectedItem.ToString(), "Semua")
            Dim dt As DataTable = _repo.GetAll(txtCari.Text, prodiFilter)
            dgvMahasiswa.DataSource = dt

            If dgvMahasiswa.Columns.Contains("IdMahasiswa") Then dgvMahasiswa.Columns("IdMahasiswa").Visible = False
            If dgvMahasiswa.Columns.Contains("Nim") Then
                dgvMahasiswa.Columns("Nim").HeaderText = "NIM"
                dgvMahasiswa.Columns("Nim").FillWeight = 78
            End If
            If dgvMahasiswa.Columns.Contains("Nama") Then
                dgvMahasiswa.Columns("Nama").HeaderText = "Nama Mahasiswa"
                dgvMahasiswa.Columns("Nama").FillWeight = 115
            End If
            If dgvMahasiswa.Columns.Contains("ProgramStudi") Then
                dgvMahasiswa.Columns("ProgramStudi").HeaderText = "Program Studi"
                dgvMahasiswa.Columns("ProgramStudi").FillWeight = 115
            End If
            If dgvMahasiswa.Columns.Contains("Angkatan") Then
                dgvMahasiswa.Columns("Angkatan").HeaderText = "Angkatan"
                dgvMahasiswa.Columns("Angkatan").FillWeight = 62
                dgvMahasiswa.Columns("Angkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvMahasiswa.Columns.Contains("Email") Then
                dgvMahasiswa.Columns("Email").HeaderText = "Email"
                dgvMahasiswa.Columns("Email").FillWeight = 135
            End If
            If dgvMahasiswa.Columns.Contains("NoHp") Then
                dgvMahasiswa.Columns("NoHp").HeaderText = "No. HP"
                dgvMahasiswa.Columns("NoHp").FillWeight = 88
            End If

            lblJumlahData.Text = $"Total: {dt.Rows.Count} mahasiswa"
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat data mahasiswa: {ex.Message}")
        End Try
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        txtNim.Clear()
        txtNama.Clear()
        cmbProdi.SelectedIndex = 0
        numAngkatan.Value = 2024
        txtEmail.Clear()
        txtNoHp.Clear()
        dgvMahasiswa.ClearSelection()
        txtNim.Focus()
    End Sub

    Private Function ValidateInput(isUpdate As Boolean) As Boolean
        Dim err As String = String.Empty
        If Not ValidationHelper.ValidateRequired(txtNim, "NIM", err) Then
            UiHelper.ShowWarning(err, "Validasi Mahasiswa")
            Return False
        End If
        If Not ValidationHelper.IsValidNim(txtNim.Text) Then
            UiHelper.ShowWarning("Format NIM tidak valid (6–20 karakter huruf/angka).", "Validasi Mahasiswa")
            txtNim.Focus()
            Return False
        End If
        If Not ValidationHelper.ValidateRequired(txtNama, "Nama Mahasiswa", err) Then
            UiHelper.ShowWarning(err, "Validasi Mahasiswa")
            Return False
        End If
        If Not ValidationHelper.IsValidEmail(txtEmail.Text) Then
            UiHelper.ShowWarning("Format email tidak valid.", "Validasi Mahasiswa")
            txtEmail.Focus()
            Return False
        End If
        If Not ValidationHelper.IsValidPhoneNumber(txtNoHp.Text, allowEmpty:=True) Then
            UiHelper.ShowWarning("Format No. HP harus berupa 10–15 digit angka.", "Validasi Mahasiswa")
            txtNoHp.Focus()
            Return False
        End If

        Dim excludeId As Integer = If(isUpdate, _selectedId, 0)
        If _repo.IsNimExists(txtNim.Text, excludeId) Then
            UiHelper.ShowWarning("NIM tersebut sudah terdaftar pada mahasiswa lain.", "Duplikasi NIM")
            txtNim.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidateInput(isUpdate:=False) Then Return
        Try
            Dim mhs As New Mahasiswa() With {
                .Nim = txtNim.Text.Trim(),
                .Nama = txtNama.Text.Trim(),
                .ProgramStudi = cmbProdi.SelectedItem.ToString(),
                .Angkatan = CInt(numAngkatan.Value),
                .Email = txtEmail.Text.Trim(),
                .NoHp = txtNoHp.Text.Trim()
            }
            If _repo.Insert(mhs) Then
                UiHelper.ShowInfo("Data mahasiswa berhasil ditambahkan.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menambah mahasiswa: {ex.Message}")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih baris mahasiswa pada tabel terlebih dahulu.", "Pilih Data")
            Return
        End If
        If Not ValidateInput(isUpdate:=True) Then Return
        Try
            Dim mhs As New Mahasiswa() With {
                .IdMahasiswa = _selectedId,
                .Nim = txtNim.Text.Trim(),
                .Nama = txtNama.Text.Trim(),
                .ProgramStudi = cmbProdi.SelectedItem.ToString(),
                .Angkatan = CInt(numAngkatan.Value),
                .Email = txtEmail.Text.Trim(),
                .NoHp = txtNoHp.Text.Trim()
            }
            If _repo.Update(mhs) Then
                UiHelper.ShowInfo("Data mahasiswa berhasil diperbarui.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal mengubah mahasiswa: {ex.Message}")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih mahasiswa yang akan dihapus pada tabel.", "Pilih Data")
            Return
        End If
        Try
            If _repo.HasAbsensi(_selectedId) Then
                UiHelper.ShowWarning("Mahasiswa ini tidak dapat dihapus karena masih memiliki riwayat absensi.", "Proteksi Relasi Data")
                Return
            End If
            If Not UiHelper.ConfirmDelete($"mahasiswa '{txtNama.Text.Trim()}' ({txtNim.Text.Trim()})") Then Return
            If _repo.Delete(_selectedId) Then
                UiHelper.ShowInfo("Data mahasiswa berhasil dihapus.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menghapus mahasiswa: {ex.Message}")
        End Try
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        ResetForm()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub cmbFilterProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterProdi.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub btnResetCari_Click(sender As Object, e As EventArgs) Handles btnResetCari.Click
        txtCari.Clear()
        cmbFilterProdi.SelectedIndex = 0
        LoadData()
    End Sub

    Private Sub dgvMahasiswa_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMahasiswa.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvMahasiswa.Rows.Count Then Return
        Dim row As DataGridViewRow = dgvMahasiswa.Rows(e.RowIndex)
        _selectedId = Convert.ToInt32(row.Cells("IdMahasiswa").Value)
        txtNim.Text = Convert.ToString(row.Cells("Nim").Value)
        txtNama.Text = Convert.ToString(row.Cells("Nama").Value)
        cmbProdi.SelectedItem = Convert.ToString(row.Cells("ProgramStudi").Value)
        numAngkatan.Value = Math.Max(numAngkatan.Minimum, Math.Min(numAngkatan.Maximum, Convert.ToInt32(row.Cells("Angkatan").Value)))
        txtEmail.Text = Convert.ToString(row.Cells("Email").Value)
        txtNoHp.Text = Convert.ToString(row.Cells("NoHp").Value)
    End Sub
End Class

