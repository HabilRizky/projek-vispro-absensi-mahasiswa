''' <summary>
''' Form Manajemen Mata Kuliah — Modul Sultan (CRUD, Validasi Kode MK, Filter Semester, Total SKS, Ekspor CSV, Proteksi FK).
''' </summary>
Public Class FrmMataKuliah
    Private ReadOnly _repo As New MataKuliahRepository()
    Private _selectedId As Integer = 0
    Private btnExportCsv As Button

    Private Sub FrmMataKuliah_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiHelper.StyleDataGridView(dgvMataKuliah)
        btnExportCsv = UiHelper.CreateFlatButton("Ekspor CSV", UiHelper.SuccessColor, Color.White, 125, 32)
        btnExportCsv.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportCsv.Location = New Point(760, 152)
        pnlFormCard.Controls.Add(btnExportCsv)
        AddHandler btnExportCsv.Click, AddressOf btnExportCsv_Click

        cmbFilterSemester.SelectedIndex = 0
        LoadData()
        ResetForm()
    End Sub

    Private Sub LoadData()
        Try
            Dim semFilter As Integer = 0
            If cmbFilterSemester.SelectedIndex > 0 Then
                Integer.TryParse(cmbFilterSemester.SelectedItem.ToString(), semFilter)
            End If

            Dim dt As DataTable = _repo.GetAll(txtCari.Text, semFilter)
            dgvMataKuliah.DataSource = dt

            If dgvMataKuliah.Columns.Contains("IdMataKuliah") Then dgvMataKuliah.Columns("IdMataKuliah").Visible = False
            If dgvMataKuliah.Columns.Contains("KodeMk") Then
                dgvMataKuliah.Columns("KodeMk").HeaderText = "Kode MK"
                dgvMataKuliah.Columns("KodeMk").FillWeight = 70
            End If
            If dgvMataKuliah.Columns.Contains("NamaMk") Then
                dgvMataKuliah.Columns("NamaMk").HeaderText = "Nama Mata Kuliah"
                dgvMataKuliah.Columns("NamaMk").FillWeight = 160
            End If
            If dgvMataKuliah.Columns.Contains("Sks") Then
                dgvMataKuliah.Columns("Sks").HeaderText = "SKS"
                dgvMataKuliah.Columns("Sks").FillWeight = 48
                dgvMataKuliah.Columns("Sks").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvMataKuliah.Columns.Contains("Semester") Then
                dgvMataKuliah.Columns("Semester").HeaderText = "Semester"
                dgvMataKuliah.Columns("Semester").FillWeight = 62
                dgvMataKuliah.Columns("Semester").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvMataKuliah.Columns.Contains("DosenPengampu") Then
                dgvMataKuliah.Columns("DosenPengampu").HeaderText = "Dosen Pengampu"
                dgvMataKuliah.Columns("DosenPengampu").FillWeight = 155
            End If

            Dim totalSks As Integer = 0
            For Each r As DataRow In dt.Rows
                totalSks += Convert.ToInt32(r("Sks"))
            Next
            lblJumlahData.Text = $"Total: {dt.Rows.Count} MK | {totalSks} SKS"
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat data mata kuliah: {ex.Message}")
        End Try
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        txtKodeMk.Clear()
        txtNamaMk.Clear()
        numSks.Value = 3
        numSemester.Value = 5
        txtDosen.Clear()
        dgvMataKuliah.ClearSelection()
        txtKodeMk.Focus()
    End Sub

    Private Function ValidateInput(isUpdate As Boolean) As Boolean
        Dim err As String = String.Empty
        If Not ValidationHelper.ValidateRequired(txtKodeMk, "Kode MK", err) Then
            UiHelper.ShowWarning(err, "Validasi Mata Kuliah")
            Return False
        End If
        If Not ValidationHelper.IsValidKodeMk(txtKodeMk.Text) Then
            UiHelper.ShowWarning("Format Kode MK tidak valid (3–20 huruf/angka, contoh: IF301).", "Validasi Mata Kuliah")
            txtKodeMk.Focus()
            Return False
        End If
        If Not ValidationHelper.ValidateRequired(txtNamaMk, "Nama Mata Kuliah", err) Then
            UiHelper.ShowWarning(err, "Validasi Mata Kuliah")
            Return False
        End If
        If Not ValidationHelper.ValidateRequired(txtDosen, "Dosen Pengampu", err) Then
            UiHelper.ShowWarning(err, "Validasi Mata Kuliah")
            Return False
        End If

        Dim excludeId As Integer = If(isUpdate, _selectedId, 0)
        If _repo.IsKodeMkExists(txtKodeMk.Text, excludeId) Then
            UiHelper.ShowWarning("Kode Mata Kuliah tersebut sudah terdaftar.", "Duplikasi Kode MK")
            txtKodeMk.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidateInput(isUpdate:=False) Then Return
        Try
            Dim mk As New MataKuliah() With {
                .KodeMk = txtKodeMk.Text.Trim().ToUpperInvariant(),
                .NamaMk = txtNamaMk.Text.Trim(),
                .Sks = CInt(numSks.Value),
                .Semester = CInt(numSemester.Value),
                .DosenPengampu = txtDosen.Text.Trim()
            }
            If _repo.Insert(mk) Then
                DatabaseHelper.LogActivity("Mata Kuliah", "Tambah", $"Menambah MK {mk.KodeMk} - {mk.NamaMk} ({mk.Sks} SKS)")
                UiHelper.ShowInfo("Data mata kuliah berhasil ditambahkan.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menambah mata kuliah: {ex.Message}")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih mata kuliah pada tabel terlebih dahulu.", "Pilih Data")
            Return
        End If
        If Not ValidateInput(isUpdate:=True) Then Return
        Try
            Dim mk As New MataKuliah() With {
                .IdMataKuliah = _selectedId,
                .KodeMk = txtKodeMk.Text.Trim().ToUpperInvariant(),
                .NamaMk = txtNamaMk.Text.Trim(),
                .Sks = CInt(numSks.Value),
                .Semester = CInt(numSemester.Value),
                .DosenPengampu = txtDosen.Text.Trim()
            }
            If _repo.Update(mk) Then
                DatabaseHelper.LogActivity("Mata Kuliah", "Ubah", $"Memperbarui MK {mk.KodeMk} - {mk.NamaMk}")
                UiHelper.ShowInfo("Data mata kuliah berhasil diperbarui.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal mengubah mata kuliah: {ex.Message}")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih mata kuliah yang akan dihapus.", "Pilih Data")
            Return
        End If
        Try
            If _repo.HasAbsensi(_selectedId) Then
                UiHelper.ShowWarning("Mata kuliah ini tidak dapat dihapus karena masih dipakai pada riwayat absensi.", "Proteksi Relasi Data")
                Return
            End If
            If Not UiHelper.ConfirmDelete($"mata kuliah '{txtNamaMk.Text.Trim()}' ({txtKodeMk.Text.Trim()})") Then Return
            If _repo.Delete(_selectedId) Then
                DatabaseHelper.LogActivity("Mata Kuliah", "Hapus", $"Menghapus MK {txtKodeMk.Text.Trim()} - {txtNamaMk.Text.Trim()}")
                UiHelper.ShowInfo("Data mata kuliah berhasil dihapus.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menghapus mata kuliah: {ex.Message}")
        End Try
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        ResetForm()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub cmbFilterSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterSemester.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub btnResetCari_Click(sender As Object, e As EventArgs) Handles btnResetCari.Click
        txtCari.Clear()
        cmbFilterSemester.SelectedIndex = 0
        LoadData()
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs)
        If dgvMataKuliah.Rows.Count = 0 Then
            UiHelper.ShowWarning("Tidak ada data mata kuliah untuk diekspor.", "Ekspor CSV")
            Return
        End If
        Using sfd As New SaveFileDialog() With {.Filter = "CSV Files (*.csv)|*.csv", .FileName = $"Data_MataKuliah_{DateTime.Now:yyyyMMdd_HHmm}.csv"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            ReportHelper.ExportDataGridViewToCsv(dgvMataKuliah, sfd.FileName)
            DatabaseHelper.LogActivity("Mata Kuliah", "Ekspor CSV", $"Ekspor data mata kuliah ke {sfd.FileName}")
            UiHelper.ShowInfo($"Data mata kuliah berhasil diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor Berhasil")
        End Using
    End Sub

    Private Sub dgvMataKuliah_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMataKuliah.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvMataKuliah.Rows.Count Then Return
        Dim row As DataGridViewRow = dgvMataKuliah.Rows(e.RowIndex)
        _selectedId = Convert.ToInt32(row.Cells("IdMataKuliah").Value)
        txtKodeMk.Text = Convert.ToString(row.Cells("KodeMk").Value)
        txtNamaMk.Text = Convert.ToString(row.Cells("NamaMk").Value)
        numSks.Value = Math.Max(numSks.Minimum, Math.Min(numSks.Maximum, Convert.ToInt32(row.Cells("Sks").Value)))
        numSemester.Value = Math.Max(numSemester.Minimum, Math.Min(numSemester.Maximum, Convert.ToInt32(row.Cells("Semester").Value)))
        txtDosen.Text = Convert.ToString(row.Cells("DosenPengampu").Value)
    End Sub
End Class

