''' <summary>
''' Form Manajemen Data Mahasiswa — Modul Annisa (CRUD, Validasi NIM, Pencarian, Filter Prodi/Angkatan, Impor/Ekspor CSV, Riwayat Kehadiran, Proteksi FK).
''' </summary>
Public Class FrmMahasiswa
    Private ReadOnly _repo As New MahasiswaRepository()
    Private _selectedId As Integer = 0
    Private _isInitializing As Boolean = True

    Private lblFilterAngkatan As Label
    Private cmbFilterAngkatan As ComboBox
    Private btnRiwayat As Button
    Private btnImportCsv As Button
    Private btnExportCsv As Button

    Private Sub FrmMahasiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True
        UiHelper.StyleDataGridView(dgvMahasiswa)
        InitializeExtraControls()
        cmbProdi.SelectedIndex = 0
        cmbFilterProdi.SelectedIndex = 0
        LoadAngkatanFilter()
        _isInitializing = False
        LoadData()
        ResetForm()
    End Sub

    Private Sub InitializeExtraControls()
        ' Rapikan ukuran tombol CRUD agar ada ruang lega untuk tombol fitur tambahan
        btnTambah.Size = New Size(100, 32)
        btnTambah.Location = New Point(16, 152)
        btnUbah.Size = New Size(96, 32)
        btnUbah.Location = New Point(124, 152)
        btnHapus.Size = New Size(96, 32)
        btnHapus.Location = New Point(228, 152)
        btnBersihkan.Size = New Size(100, 32)
        btnBersihkan.Location = New Point(332, 152)

        ' Tombol tambahan di pnlFormCard (kanan)
        btnRiwayat = UiHelper.CreateFlatButton("Riwayat Absen", UiHelper.InfoColor, Color.White, 120, 32)
        btnRiwayat.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRiwayat.Location = New Point(pnlFormCard.Width - 368, 152)

        btnImportCsv = UiHelper.CreateFlatButton("Impor CSV", UiHelper.SidebarColor, Color.White, 110, 32)
        btnImportCsv.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnImportCsv.Location = New Point(pnlFormCard.Width - 240, 152)

        btnExportCsv = UiHelper.CreateFlatButton("Ekspor CSV", UiHelper.SuccessColor, Color.White, 110, 32)
        btnExportCsv.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportCsv.Location = New Point(pnlFormCard.Width - 122, 152)

        pnlFormCard.Controls.AddRange({btnRiwayat, btnImportCsv, btnExportCsv})

        ' Rapikan search bar untuk menambah Filter Angkatan
        txtCari.Size = New Size(190, 24)
        lblFilterProdi.Location = New Point(242, 10)
        cmbFilterProdi.Location = New Point(288, 6)
        cmbFilterProdi.Size = New Size(155, 24)

        lblFilterAngkatan = New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Location = New Point(453, 10),
            .Text = "Angk:"
        }
        cmbFilterAngkatan = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(496, 6),
            .Size = New Size(82, 24)
        }
        btnResetCari.Location = New Point(588, 5)
        btnResetCari.Size = New Size(66, 26)
        pnlSearchBar.Controls.AddRange({lblFilterAngkatan, cmbFilterAngkatan})

        AddHandler cmbFilterAngkatan.SelectedIndexChanged, Sub(s, e)
                                                               If Not _isInitializing Then LoadData()
                                                           End Sub
        AddHandler btnRiwayat.Click, AddressOf btnRiwayat_Click
        AddHandler btnImportCsv.Click, AddressOf btnImportCsv_Click
        AddHandler btnExportCsv.Click, AddressOf btnExportCsv_Click
        AddHandler dgvMahasiswa.CellDoubleClick, AddressOf dgvMahasiswa_CellDoubleClick
    End Sub

    Private Sub LoadAngkatanFilter()
        Dim prev As String = If(cmbFilterAngkatan.SelectedItem IsNot Nothing, cmbFilterAngkatan.SelectedItem.ToString(), "Semua")
        cmbFilterAngkatan.Items.Clear()
        cmbFilterAngkatan.Items.Add("Semua")
        For Each thn As Integer In _repo.GetDistinctAngkatan()
            cmbFilterAngkatan.Items.Add(thn.ToString())
        Next
        If cmbFilterAngkatan.Items.Contains(prev) Then
            cmbFilterAngkatan.SelectedItem = prev
        Else
            cmbFilterAngkatan.SelectedIndex = 0
        End If
    End Sub

    Private Sub LoadData()
        If _isInitializing Then Return
        Try
            Dim prodiFilter As String = If(cmbFilterProdi.SelectedItem IsNot Nothing, cmbFilterProdi.SelectedItem.ToString(), "Semua")
            Dim angkatanFilter As Integer = 0
            If cmbFilterAngkatan IsNot Nothing AndAlso cmbFilterAngkatan.SelectedIndex > 0 Then
                Integer.TryParse(cmbFilterAngkatan.SelectedItem.ToString(), angkatanFilter)
            End If
            Dim dt As DataTable = _repo.GetAll(txtCari.Text, prodiFilter, angkatanFilter)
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
                DatabaseHelper.LogActivity("Mahasiswa", "Tambah", $"Menambah mahasiswa {mhs.Nim} - {mhs.Nama}")
                UiHelper.ShowInfo("Data mahasiswa berhasil ditambahkan.")
                LoadAngkatanFilter()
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
                DatabaseHelper.LogActivity("Mahasiswa", "Ubah", $"Memperbarui mahasiswa {mhs.Nim} - {mhs.Nama}")
                UiHelper.ShowInfo("Data mahasiswa berhasil diperbarui.")
                LoadAngkatanFilter()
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
                DatabaseHelper.LogActivity("Mahasiswa", "Hapus", $"Menghapus mahasiswa {txtNim.Text.Trim()} - {txtNama.Text.Trim()}")
                UiHelper.ShowInfo("Data mahasiswa berhasil dihapus.")
                LoadAngkatanFilter()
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
        If cmbFilterAngkatan IsNot Nothing AndAlso cmbFilterAngkatan.Items.Count > 0 Then cmbFilterAngkatan.SelectedIndex = 0
        LoadData()
    End Sub

    Private Sub btnRiwayat_Click(sender As Object, e As EventArgs)
        OpenSelectedStudentDetail()
    End Sub

    Private Sub dgvMahasiswa_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        dgvMahasiswa_CellClick(sender, e)
        OpenSelectedStudentDetail()
    End Sub

    Private Sub OpenSelectedStudentDetail()
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih salah satu mahasiswa pada tabel untuk melihat riwayat kehadirannya.", "Riwayat Kehadiran")
            Return
        End If
        Dim mhs As New Mahasiswa() With {
            .IdMahasiswa = _selectedId,
            .Nim = txtNim.Text.Trim(),
            .Nama = txtNama.Text.Trim(),
            .ProgramStudi = If(cmbProdi.SelectedItem IsNot Nothing, cmbProdi.SelectedItem.ToString(), ""),
            .Angkatan = CInt(numAngkatan.Value),
            .Email = txtEmail.Text.Trim(),
            .NoHp = txtNoHp.Text.Trim()
        }
        Using dlg As New FrmDetailMahasiswa(mhs)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnImportCsv_Click(sender As Object, e As EventArgs)
        Using ofd As New OpenFileDialog() With {
            .Filter = "CSV Files (*.csv)|*.csv",
            .Title = "Impor Data Mahasiswa (Kolom: NIM, Nama, ProgramStudi, Angkatan, Email, NoHp)"
        }
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim items As List(Of Mahasiswa) = ReportHelper.ParseMahasiswaCsv(ofd.FileName)
                Dim skipped As Integer = 0
                Dim inserted As Integer = _repo.BulkInsertOrSkip(items, skipped)
                DatabaseHelper.LogActivity("Mahasiswa", "Impor CSV", $"Impor CSV: {inserted} berhasil, {skipped} dilewati (duplikat/tidak valid).")
                UiHelper.ShowInfo($"Impor CSV selesai!{Environment.NewLine}Berhasil ditambahkan: {inserted} mahasiswa{Environment.NewLine}Dilewati (duplikat/kosong): {skipped}", "Impor CSV Mahasiswa")
                LoadAngkatanFilter()
                LoadData()
            Catch ex As Exception
                UiHelper.ShowError($"Gagal mengimpor CSV: {ex.Message}", "Kesalahan Impor")
            End Try
        End Using
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs)
        If dgvMahasiswa.Rows.Count = 0 Then
            UiHelper.ShowWarning("Tidak ada data mahasiswa untuk diekspor.", "Ekspor CSV")
            Return
        End If
        Using sfd As New SaveFileDialog() With {.Filter = "CSV Files (*.csv)|*.csv", .FileName = $"Data_Mahasiswa_{DateTime.Now:yyyyMMdd_HHmm}.csv"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            ReportHelper.ExportDataGridViewToCsv(dgvMahasiswa, sfd.FileName)
            DatabaseHelper.LogActivity("Mahasiswa", "Ekspor CSV", $"Ekspor data mahasiswa ke {sfd.FileName}")
            UiHelper.ShowInfo($"Data mahasiswa berhasil diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor Berhasil")
        End Using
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

