''' <summary>
''' Form Manajemen Jadwal Perkuliahan — CRUD jadwal, deteksi bentrok ruangan otomatis, dan tombol mulai absensi massal.
''' </summary>
Public Class FrmJadwalKuliah
    Inherits Form

    Public Event OpenAbsensiMassalRequested(idMataKuliah As Integer)

    Private ReadOnly _repo As New JadwalKuliahRepository()
    Private ReadOnly _mkRepo As New MataKuliahRepository()
    Private _selectedId As Integer = 0
    Private _selectedIdMk As Integer = 0

    Private pnlFormCard As Panel
    Private cmbMataKuliah As ComboBox
    Private cmbHari As ComboBox
    Private dtpJamMulai As DateTimePicker
    Private dtpJamSelesai As DateTimePicker
    Private txtRuangan As TextBox
    Private txtKelas As TextBox
    Private btnTambah As Button
    Private btnUbah As Button
    Private btnHapus As Button
    Private btnBersihkan As Button
    Private btnMulaiAbsen As Button
    Private btnExportCsv As Button

    Private pnlGridCard As Panel
    Private txtCari As TextBox
    Private cmbFilterHari As ComboBox
    Private btnResetFilter As Button
    Private lblJumlah As Label
    Private dgvJadwal As DataGridView

    Public Sub New()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiHelper.BackgroundColor
        Me.ClientSize = New Size(905, 576)
        Me.Name = "FrmJadwalKuliah"
        Me.Text = "Jadwal Perkuliahan"

        pnlFormCard = New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Top, .Size = New Size(905, 194)}

        Dim lblTitle As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(16, 12), .Text = "Input & Kelola Jadwal Perkuliahan", .UseMnemonic = False}

        Dim lblMk As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(16, 40), .Text = "Mata Kuliah"}
        cmbMataKuliah = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.5F), .Location = New Point(16, 58), .Size = New Size(305, 24)}

        Dim lblHari As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(335, 40), .Text = "Hari"}
        cmbHari = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.5F), .Location = New Point(335, 58), .Size = New Size(115, 24)}
        cmbHari.Items.AddRange(JadwalKuliahRepository.HariList)

        Dim lblMulai As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(464, 40), .Text = "Jam Mulai"}
        dtpJamMulai = New DateTimePicker() With {.Font = New Font("Segoe UI", 9.5F), .Format = DateTimePickerFormat.Custom, .CustomFormat = "HH:mm", .ShowUpDown = True, .Location = New Point(464, 58), .Size = New Size(92, 24)}

        Dim lblSelesai As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(570, 40), .Text = "Jam Selesai"}
        dtpJamSelesai = New DateTimePicker() With {.Font = New Font("Segoe UI", 9.5F), .Format = DateTimePickerFormat.Custom, .CustomFormat = "HH:mm", .ShowUpDown = True, .Location = New Point(570, 58), .Size = New Size(92, 24)}

        Dim lblKelas As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(676, 40), .Text = "Kelas"}
        txtKelas = New TextBox() With {.Font = New Font("Segoe UI", 9.5F), .Location = New Point(676, 58), .Size = New Size(115, 24), .PlaceholderText = "TI-5A"}

        Dim lblRuang As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Location = New Point(16, 92), .Text = "Ruangan / Laboratorium"}
        txtRuangan = New TextBox() With {.Font = New Font("Segoe UI", 9.5F), .Location = New Point(16, 110), .Size = New Size(305, 24), .PlaceholderText = "Contoh: Lab Komputer 1 / Ruang 302"}

        btnTambah = UiHelper.CreateFlatButton("Tambah", UiHelper.PrimaryColor, Color.White, 102, 32)
        btnTambah.Location = New Point(16, 148)
        btnUbah = UiHelper.CreateFlatButton("Ubah", UiHelper.WarningColor, Color.White, 92, 32)
        btnUbah.Location = New Point(126, 148)
        btnHapus = UiHelper.CreateFlatButton("Hapus", UiHelper.DangerColor, Color.White, 92, 32)
        btnHapus.Location = New Point(226, 148)
        btnBersihkan = UiHelper.CreateFlatButton("Bersihkan", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), 98, 32)
        btnBersihkan.Location = New Point(326, 148)

        btnMulaiAbsen = UiHelper.CreateFlatButton("Mulai Absensi Kelas", UiHelper.SuccessColor, Color.White, 162, 32)
        btnMulaiAbsen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnMulaiAbsen.Location = New Point(608, 148)

        btnExportCsv = UiHelper.CreateFlatButton("Ekspor CSV", UiHelper.SidebarColor, Color.White, 108, 32)
        btnExportCsv.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportCsv.Location = New Point(778, 148)

        pnlFormCard.Controls.AddRange({lblTitle, lblMk, cmbMataKuliah, lblHari, cmbHari, lblMulai, dtpJamMulai, lblSelesai, dtpJamSelesai, lblKelas, txtKelas, lblRuang, txtRuangan, btnTambah, btnUbah, btnHapus, btnBersihkan, btnMulaiAbsen, btnExportCsv})

        ' Grid Card
        pnlGridCard = New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Fill, .Padding = New Padding(16)}
        Dim pnlSearch As New Panel() With {.Dock = DockStyle.Top, .Size = New Size(873, 42)}

        Dim lblCari As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(0, 10), .Text = "Cari:"}
        txtCari = New TextBox() With {.Font = New Font("Segoe UI", 9.25F), .Location = New Point(40, 6), .Size = New Size(245, 24), .PlaceholderText = "Kode MK, mata kuliah, dosen, ruangan..."}

        Dim lblFHari As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(300, 10), .Text = "Hari:"}
        cmbFilterHari = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(342, 6), .Size = New Size(118, 24)}
        cmbFilterHari.Items.Add("Semua")
        cmbFilterHari.Items.AddRange(JadwalKuliahRepository.HariList)

        btnResetFilter = New Button() With {.BackColor = Color.FromArgb(241, 245, 249), .Cursor = Cursors.Hand, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 8.75F), .Location = New Point(470, 5), .Size = New Size(72, 26), .Text = "Reset"}

        lblJumlah = New Label() With {.Anchor = AnchorStyles.Top Or AnchorStyles.Right, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(645, 10), .Size = New Size(225, 18), .Text = "Total: 0 jadwal", .TextAlign = ContentAlignment.MiddleRight}

        pnlSearch.Controls.AddRange({lblCari, txtCari, lblFHari, cmbFilterHari, btnResetFilter, lblJumlah})

        dgvJadwal = New DataGridView() With {.Dock = DockStyle.Fill, .Name = "dgvJadwal"}
        pnlGridCard.Controls.Add(dgvJadwal)
        pnlGridCard.Controls.Add(pnlSearch)

        Me.Controls.Add(pnlGridCard)
        Me.Controls.Add(New Panel() With {.Dock = DockStyle.Top, .Height = 10, .BackColor = UiHelper.BackgroundColor})
        Me.Controls.Add(pnlFormCard)

        AddHandler Me.Load, AddressOf FrmJadwalKuliah_Load
        AddHandler btnTambah.Click, AddressOf btnTambah_Click
        AddHandler btnUbah.Click, AddressOf btnUbah_Click
        AddHandler btnHapus.Click, AddressOf btnHapus_Click
        AddHandler btnBersihkan.Click, Sub(s, e) ResetForm()
        AddHandler btnMulaiAbsen.Click, AddressOf btnMulaiAbsen_Click
        AddHandler btnExportCsv.Click, AddressOf btnExportCsv_Click
        AddHandler txtCari.TextChanged, Sub(s, e) LoadData()
        AddHandler cmbFilterHari.SelectedIndexChanged, Sub(s, e) LoadData()
        AddHandler btnResetFilter.Click, Sub(s, e)
                                             txtCari.Clear()
                                             cmbFilterHari.SelectedIndex = 0
                                             LoadData()
                                         End Sub
        AddHandler dgvJadwal.CellClick, AddressOf dgvJadwal_CellClick
    End Sub

    Private Sub FrmJadwalKuliah_Load(sender As Object, e As EventArgs)
        UiHelper.StyleDataGridView(dgvJadwal)
        Dim dtMk As DataTable = _mkRepo.GetAll()
        dtMk.Columns.Add("LabelMk", GetType(String), "KodeMk + ' - ' + NamaMk")
        cmbMataKuliah.DisplayMember = "LabelMk"
        cmbMataKuliah.ValueMember = "IdMataKuliah"
        cmbMataKuliah.DataSource = dtMk

        cmbHari.SelectedIndex = 0
        cmbFilterHari.SelectedIndex = 0
        ApplyRolePermissions()
        ResetForm()
        LoadData()
    End Sub

    Private Sub ApplyRolePermissions()
        Dim canEdit As Boolean = SessionContext.CanManageMasterData
        btnTambah.Enabled = canEdit
        btnUbah.Enabled = canEdit
        btnHapus.Enabled = canEdit
        btnMulaiAbsen.Visible = canEdit
        If Not canEdit Then
            pnlFormCard.Height = 62
            btnTambah.Visible = False
            btnUbah.Visible = False
            btnHapus.Visible = False
            btnBersihkan.Visible = False
            btnExportCsv.Location = New Point(778, 14)
        End If
    End Sub

    Private Sub LoadData()
        Try
            Dim hari As String = If(cmbFilterHari.SelectedItem IsNot Nothing, cmbFilterHari.SelectedItem.ToString(), "Semua")
            Dim dt As DataTable = _repo.GetAll(txtCari.Text, hari)
            dgvJadwal.DataSource = dt

            For Each hidden As String In {"IdJadwal", "IdMataKuliah"}
                If dgvJadwal.Columns.Contains(hidden) Then dgvJadwal.Columns(hidden).Visible = False
            Next
            If dgvJadwal.Columns.Contains("Hari") Then dgvJadwal.Columns("Hari").FillWeight = 66
            If dgvJadwal.Columns.Contains("JamMulai") Then dgvJadwal.Columns("JamMulai").HeaderText = "Mulai" : dgvJadwal.Columns("JamMulai").FillWeight = 55 : dgvJadwal.Columns("JamMulai").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            If dgvJadwal.Columns.Contains("JamSelesai") Then dgvJadwal.Columns("JamSelesai").HeaderText = "Selesai" : dgvJadwal.Columns("JamSelesai").FillWeight = 55 : dgvJadwal.Columns("JamSelesai").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            If dgvJadwal.Columns.Contains("KodeMk") Then dgvJadwal.Columns("KodeMk").HeaderText = "Kode" : dgvJadwal.Columns("KodeMk").FillWeight = 62
            If dgvJadwal.Columns.Contains("NamaMk") Then dgvJadwal.Columns("NamaMk").HeaderText = "Mata Kuliah" : dgvJadwal.Columns("NamaMk").FillWeight = 145
            If dgvJadwal.Columns.Contains("DosenPengampu") Then dgvJadwal.Columns("DosenPengampu").HeaderText = "Dosen Pengampu" : dgvJadwal.Columns("DosenPengampu").FillWeight = 135
            If dgvJadwal.Columns.Contains("Ruangan") Then dgvJadwal.Columns("Ruangan").FillWeight = 100
            If dgvJadwal.Columns.Contains("Kelas") Then dgvJadwal.Columns("Kelas").FillWeight = 58 : dgvJadwal.Columns("Kelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            lblJumlah.Text = $"Total: {dt.Rows.Count} jadwal kuliah"
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat jadwal kuliah: {ex.Message}")
        End Try
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        _selectedIdMk = 0
        If cmbMataKuliah.Items.Count > 0 Then cmbMataKuliah.SelectedIndex = 0
        If cmbHari.Items.Count > 0 Then cmbHari.SelectedIndex = 0
        dtpJamMulai.Value = DateTime.Today.AddHours(8)
        dtpJamSelesai.Value = DateTime.Today.AddHours(10).AddMinutes(30)
        txtRuangan.Clear()
        txtKelas.Text = "TI-5A"
        dgvJadwal.ClearSelection()
    End Sub

    Private Function ValidateInput(isUpdate As Boolean) As Boolean
        If cmbMataKuliah.SelectedValue Is Nothing Then
            UiHelper.ShowWarning("Mata kuliah wajib dipilih.", "Validasi Jadwal")
            Return False
        End If
        Dim err As String = String.Empty
        If Not ValidationHelper.ValidateRequired(txtRuangan, "Ruangan", err) Then
            UiHelper.ShowWarning(err, "Validasi Jadwal")
            Return False
        End If
        If Not ValidationHelper.ValidateRequired(txtKelas, "Kelas", err) Then
            UiHelper.ShowWarning(err, "Validasi Jadwal")
            Return False
        End If

        Dim mulai As String = dtpJamMulai.Value.ToString("HH:mm")
        Dim selesai As String = dtpJamSelesai.Value.ToString("HH:mm")
        If String.Compare(selesai, mulai, StringComparison.Ordinal) <= 0 Then
            UiHelper.ShowWarning("Jam selesai harus lebih besar daripada jam mulai.", "Validasi Waktu")
            Return False
        End If

        Dim hari As String = cmbHari.SelectedItem.ToString()
        Dim excludeId As Integer = If(isUpdate, _selectedId, 0)
        If _repo.HasRoomConflict(hari, txtRuangan.Text, mulai, selesai, excludeId) Then
            UiHelper.ShowWarning($"Terjadi bentrok jadwal pada ruangan '{txtRuangan.Text.Trim()}' di hari {hari} ({mulai}–{selesai}).", "Deteksi Bentrok Ruangan")
            Return False
        End If
        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs)
        If Not ValidateInput(isUpdate:=False) Then Return
        Try
            Dim j As New JadwalKuliah() With {
                .IdMataKuliah = Convert.ToInt32(cmbMataKuliah.SelectedValue),
                .Hari = cmbHari.SelectedItem.ToString(),
                .JamMulai = dtpJamMulai.Value.ToString("HH:mm"),
                .JamSelesai = dtpJamSelesai.Value.ToString("HH:mm"),
                .Ruangan = txtRuangan.Text.Trim(),
                .Kelas = txtKelas.Text.Trim()
            }
            If _repo.Insert(j) Then
                DatabaseHelper.LogActivity("Jadwal Kuliah", "Tambah", $"MK={cmbMataKuliah.Text}, {j.Hari} {j.JamMulai}-{j.JamSelesai}, {j.Ruangan}")
                UiHelper.ShowInfo("Jadwal kuliah berhasil ditambahkan.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menambah jadwal: {ex.Message}")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs)
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih jadwal pada tabel terlebih dahulu.", "Pilih Data")
            Return
        End If
        If Not ValidateInput(isUpdate:=True) Then Return
        Try
            Dim j As New JadwalKuliah() With {
                .IdJadwal = _selectedId,
                .IdMataKuliah = Convert.ToInt32(cmbMataKuliah.SelectedValue),
                .Hari = cmbHari.SelectedItem.ToString(),
                .JamMulai = dtpJamMulai.Value.ToString("HH:mm"),
                .JamSelesai = dtpJamSelesai.Value.ToString("HH:mm"),
                .Ruangan = txtRuangan.Text.Trim(),
                .Kelas = txtKelas.Text.Trim()
            }
            If _repo.Update(j) Then
                DatabaseHelper.LogActivity("Jadwal Kuliah", "Ubah", $"IdJadwal={j.IdJadwal}, {j.Hari} {j.JamMulai}-{j.JamSelesai}, {j.Ruangan}")
                UiHelper.ShowInfo("Jadwal kuliah berhasil diperbarui.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal mengubah jadwal: {ex.Message}")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs)
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih jadwal yang akan dihapus.", "Pilih Data")
            Return
        End If
        If Not UiHelper.ConfirmDelete($"jadwal '{cmbMataKuliah.Text}' ({cmbHari.Text})") Then Return
        Try
            If _repo.Delete(_selectedId) Then
                DatabaseHelper.LogActivity("Jadwal Kuliah", "Hapus", $"IdJadwal={_selectedId} dihapus.")
                UiHelper.ShowInfo("Jadwal kuliah berhasil dihapus.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menghapus jadwal: {ex.Message}")
        End Try
    End Sub

    Private Sub btnMulaiAbsen_Click(sender As Object, e As EventArgs)
        Dim targetIdMk As Integer = If(_selectedIdMk > 0, _selectedIdMk, If(cmbMataKuliah.SelectedValue IsNot Nothing, Convert.ToInt32(cmbMataKuliah.SelectedValue), 0))
        RaiseEvent OpenAbsensiMassalRequested(targetIdMk)
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs)
        If dgvJadwal.Rows.Count = 0 Then Return
        Using sfd As New SaveFileDialog() With {.Filter = "CSV Files (*.csv)|*.csv", .FileName = $"Jadwal_Kuliah_{DateTime.Now:yyyyMMdd}.csv"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            ReportHelper.ExportDataGridViewToCsv(dgvJadwal, sfd.FileName)
            DatabaseHelper.LogActivity("Jadwal Kuliah", "Ekspor CSV", $"Ekspor jadwal ke {sfd.FileName}")
            UiHelper.ShowInfo($"Jadwal berhasil diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor Berhasil")
        End Using
    End Sub

    Private Sub dgvJadwal_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvJadwal.Rows.Count Then Return
        Dim row As DataGridViewRow = dgvJadwal.Rows(e.RowIndex)
        _selectedId = Convert.ToInt32(row.Cells("IdJadwal").Value)
        _selectedIdMk = Convert.ToInt32(row.Cells("IdMataKuliah").Value)
        cmbMataKuliah.SelectedValue = _selectedIdMk
        cmbHari.SelectedItem = Convert.ToString(row.Cells("Hari").Value)
        txtRuangan.Text = Convert.ToString(row.Cells("Ruangan").Value)
        txtKelas.Text = Convert.ToString(row.Cells("Kelas").Value)

        Dim tsMulai As TimeSpan
        If TimeSpan.TryParse(Convert.ToString(row.Cells("JamMulai").Value), tsMulai) Then
            dtpJamMulai.Value = DateTime.Today.Add(tsMulai)
        End If
        Dim tsSelesai As TimeSpan
        If TimeSpan.TryParse(Convert.ToString(row.Cells("JamSelesai").Value), tsSelesai) Then
            dtpJamSelesai.Value = DateTime.Today.Add(tsSelesai)
        End If
    End Sub
End Class
