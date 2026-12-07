Imports System.IO
Imports System.Text

''' <summary>
''' Form Transaksi Absensi &amp; Rekap Kehadiran — Modul Tiwy (CRUD JOIN, anti-duplikat harian, kartu status klikable, filter MK/Status/Pertemuan/Tanggal, Cetak, Absensi Massal, ekspor CSV).
''' </summary>
Public Class FrmAbsensi
    Public Event OpenAbsensiMassalRequested()

    Private ReadOnly _absensiRepo As New AbsensiRepository()
    Private ReadOnly _mhsRepo As New MahasiswaRepository()
    Private ReadOnly _mkRepo As New MataKuliahRepository()
    Private ReadOnly _badgeFont As New Font("Segoe UI", 9.0F, FontStyle.Bold)

    Private _selectedId As Integer = 0
    Private _isInitializing As Boolean = True

    Private lblFilterPertemuan As Label
    Private cmbFilterPertemuan As ComboBox
    Private btnAbsensiMassal As Button
    Private btnCetak As Button

    Private Sub FrmAbsensi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isInitializing = True
        UiHelper.StyleDataGridView(dgvAbsensi)
        InitializeExtraControls()
        WireStatusCards()

        cmbStatus.SelectedIndex = 0
        cmbFilterStatus.SelectedIndex = 0
        cmbFilterPertemuan.SelectedIndex = 0
        dtpDari.Value = DateTime.Today.AddDays(-7)
        dtpSampai.Value = DateTime.Today

        LoadLookupSources()
        ApplyRolePermissions()
        _isInitializing = False

        ResetForm()
        LoadData()
    End Sub

    Private Sub InitializeExtraControls()
        ' Tambah tombol Absensi Massal & Cetak Laporan di sebelah kanan pnlFormCard
        btnExportCsv.Size = New Size(112, 32)
        btnExportCsv.Location = New Point(774, 144)

        btnCetak = UiHelper.CreateFlatButton("Cetak", UiHelper.SidebarColor, Color.White, 82, 32)
        btnCetak.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCetak.Location = New Point(684, 144)

        btnAbsensiMassal = UiHelper.CreateFlatButton("Absensi Massal", UiHelper.InfoColor, Color.White, 128, 32)
        btnAbsensiMassal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnAbsensiMassal.Location = New Point(548, 144)

        pnlFormCard.Controls.AddRange({btnAbsensiMassal, btnCetak})

        ' Rapikan search bar untuk menambah Filter Pertemuan Ke
        txtCari.Size = New Size(104, 23)
        lblFilterMk.Location = New Point(146, 10)
        cmbFilterMk.Location = New Point(174, 6)
        cmbFilterMk.Size = New Size(128, 23)
        lblFilterStatus.Location = New Point(308, 10)
        cmbFilterStatus.Location = New Point(352, 6)
        cmbFilterStatus.Size = New Size(74, 23)

        lblFilterPertemuan = New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .Location = New Point(432, 10),
            .Text = "Ptm:"
        }
        cmbFilterPertemuan = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .Location = New Point(464, 6),
            .Size = New Size(66, 23)
        }
        cmbFilterPertemuan.Items.Add("Semua")
        For i As Integer = 1 To 16
            cmbFilterPertemuan.Items.Add(i.ToString())
        Next

        chkFilterTanggal.Location = New Point(536, 9)
        dtpDari.Location = New Point(580, 6)
        dtpDari.Size = New Size(94, 23)
        dtpSampai.Location = New Point(678, 6)
        dtpSampai.Size = New Size(94, 23)
        btnResetFilter.Location = New Point(778, 5)
        btnResetFilter.Size = New Size(64, 25)

        pnlSearchBar.Controls.AddRange({lblFilterPertemuan, cmbFilterPertemuan})

        AddHandler cmbFilterPertemuan.SelectedIndexChanged, Sub(s, e)
                                                                If Not _isInitializing Then LoadData()
                                                            End Sub
        AddHandler btnAbsensiMassal.Click, Sub(s, e) RaiseEvent OpenAbsensiMassalRequested()
        AddHandler btnCetak.Click, AddressOf btnCetak_Click
    End Sub

    Private Sub ApplyRolePermissions()
        If SessionContext.IsMahasiswa Then
            pnlFormCard.Visible = False
        End If
    End Sub

    Private Sub WireStatusCards()
        For Each key As String In AbsensiRepository.StatusList
            For Each ctrl As Control In {
                Controls.Find("pnlCard" & key, True).FirstOrDefault(),
                Controls.Find("lblCount" & key, True).FirstOrDefault(),
                Controls.Find("lblCap" & key, True).FirstOrDefault(),
                Controls.Find("pnlAcc" & key, True).FirstOrDefault()
            }
                If ctrl IsNot Nothing Then AddHandler ctrl.Click, AddressOf StatusCard_Click
            Next
        Next
    End Sub

    Private Sub StatusCard_Click(sender As Object, e As EventArgs)
        Dim ctrl As Control = TryCast(sender, Control)
        If ctrl Is Nothing OrElse ctrl.Tag Is Nothing Then Return
        Dim key As String = ctrl.Tag.ToString()
        Dim current As String = If(cmbFilterStatus.SelectedItem IsNot Nothing, cmbFilterStatus.SelectedItem.ToString(), "Semua")
        cmbFilterStatus.SelectedItem = If(current = key, "Semua", key)
    End Sub

    Private Sub LoadLookupSources()
        Dim dtMhs As DataTable = _mhsRepo.GetAll()
        dtMhs.Columns.Add("LabelMhs", GetType(String), "Nim + ' - ' + Nama")
        cmbMahasiswa.DisplayMember = "LabelMhs"
        cmbMahasiswa.ValueMember = "IdMahasiswa"
        cmbMahasiswa.DataSource = dtMhs

        Dim dtMk As DataTable = _mkRepo.GetAll()
        dtMk.Columns.Add("LabelMk", GetType(String), "KodeMk + ' - ' + NamaMk")
        cmbMataKuliah.DisplayMember = "LabelMk"
        cmbMataKuliah.ValueMember = "IdMataKuliah"
        cmbMataKuliah.DataSource = dtMk

        Dim dtMkFilter As New DataTable()
        dtMkFilter.Columns.Add("IdMataKuliah", GetType(Integer))
        dtMkFilter.Columns.Add("NamaMk", GetType(String))
        dtMkFilter.Rows.Add(0, "Semua Mata Kuliah")
        For Each r As DataRow In dtMk.Rows
            dtMkFilter.Rows.Add(Convert.ToInt32(r("IdMataKuliah")), Convert.ToString(r("NamaMk")))
        Next
        cmbFilterMk.DisplayMember = "NamaMk"
        cmbFilterMk.ValueMember = "IdMataKuliah"
        cmbFilterMk.DataSource = dtMkFilter
        cmbFilterMk.SelectedIndex = 0
    End Sub

    Private Sub LoadData()
        If _isInitializing Then Return
        Try
            Dim idMkFilter As Integer = 0
            If cmbFilterMk.SelectedValue IsNot Nothing Then
                Integer.TryParse(Convert.ToString(cmbFilterMk.SelectedValue), idMkFilter)
            End If
            Dim statusFilter As String = If(cmbFilterStatus.SelectedItem IsNot Nothing, cmbFilterStatus.SelectedItem.ToString(), "Semua")
            Dim tglDari As DateTime? = If(chkFilterTanggal.Checked, dtpDari.Value.Date, CType(Nothing, DateTime?))
            Dim tglSampai As DateTime? = If(chkFilterTanggal.Checked, dtpSampai.Value.Date, CType(Nothing, DateTime?))
            Dim ptmFilter As Integer = 0
            If cmbFilterPertemuan IsNot Nothing AndAlso cmbFilterPertemuan.SelectedIndex > 0 Then
                Integer.TryParse(cmbFilterPertemuan.SelectedItem.ToString(), ptmFilter)
            End If

            Dim dt As DataTable = _absensiRepo.GetAll(txtCari.Text, idMkFilter, statusFilter, tglDari, tglSampai, ptmFilter)
            dgvAbsensi.DataSource = dt

            For Each hidden As String In {"IdAbsensi", "IdMahasiswa", "IdMataKuliah"}
                If dgvAbsensi.Columns.Contains(hidden) Then dgvAbsensi.Columns(hidden).Visible = False
            Next

            If dgvAbsensi.Columns.Contains("Tanggal") Then
                dgvAbsensi.Columns("Tanggal").HeaderText = "Tanggal"
                dgvAbsensi.Columns("Tanggal").DefaultCellStyle.Format = "dd/MM/yyyy"
                dgvAbsensi.Columns("Tanggal").FillWeight = 78
            End If
            If dgvAbsensi.Columns.Contains("PertemuanKe") Then
                dgvAbsensi.Columns("PertemuanKe").HeaderText = "Ptm"
                dgvAbsensi.Columns("PertemuanKe").FillWeight = 42
                dgvAbsensi.Columns("PertemuanKe").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvAbsensi.Columns.Contains("Nim") Then
                dgvAbsensi.Columns("Nim").HeaderText = "NIM"
                dgvAbsensi.Columns("Nim").FillWeight = 82
            End If
            If dgvAbsensi.Columns.Contains("NamaMahasiswa") Then
                dgvAbsensi.Columns("NamaMahasiswa").HeaderText = "Mahasiswa"
                dgvAbsensi.Columns("NamaMahasiswa").FillWeight = 115
            End If
            If dgvAbsensi.Columns.Contains("KodeMk") Then
                dgvAbsensi.Columns("KodeMk").HeaderText = "Kode"
                dgvAbsensi.Columns("KodeMk").FillWeight = 55
            End If
            If dgvAbsensi.Columns.Contains("NamaMk") Then
                dgvAbsensi.Columns("NamaMk").HeaderText = "Mata Kuliah"
                dgvAbsensi.Columns("NamaMk").FillWeight = 135
            End If
            If dgvAbsensi.Columns.Contains("StatusKehadiran") Then
                dgvAbsensi.Columns("StatusKehadiran").HeaderText = "Status"
                dgvAbsensi.Columns("StatusKehadiran").FillWeight = 62
                dgvAbsensi.Columns("StatusKehadiran").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvAbsensi.Columns.Contains("Keterangan") Then
                dgvAbsensi.Columns("Keterangan").HeaderText = "Keterangan"
                dgvAbsensi.Columns("Keterangan").FillWeight = 115
            End If

            UpdateStatusCards()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat data absensi: {ex.Message}")
        End Try
    End Sub

    Private Sub UpdateStatusCards()
        Dim counts As Dictionary(Of String, Integer) = _absensiRepo.GetStatusCounts()
        lblCountHadir.Text = counts("Hadir").ToString()
        lblCountIzin.Text = counts("Izin").ToString()
        lblCountSakit.Text = counts("Sakit").ToString()
        lblCountAlpa.Text = counts("Alpa").ToString()
    End Sub

    Private Sub dgvAbsensi_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvAbsensi.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvAbsensi.Columns(e.ColumnIndex).Name <> "StatusKehadiran" OrElse e.Value Is Nothing Then Return

        Select Case Convert.ToString(e.Value)
            Case "Hadir"
                e.CellStyle.BackColor = Color.FromArgb(220, 252, 231)
                e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61)
            Case "Izin"
                e.CellStyle.BackColor = Color.FromArgb(219, 234, 254)
                e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175)
            Case "Sakit"
                e.CellStyle.BackColor = Color.FromArgb(254, 243, 199)
                e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9)
            Case "Alpa"
                e.CellStyle.BackColor = Color.FromArgb(254, 226, 226)
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28)
        End Select
        e.CellStyle.Font = _badgeFont
    End Sub

    Private Sub ResetForm()
        _selectedId = 0
        If cmbMahasiswa.Items.Count > 0 Then cmbMahasiswa.SelectedIndex = 0
        If cmbMataKuliah.Items.Count > 0 Then cmbMataKuliah.SelectedIndex = 0
        dtpTanggal.Value = DateTime.Today
        numPertemuan.Value = 14
        cmbStatus.SelectedIndex = 0
        txtKeterangan.Clear()
        dgvAbsensi.ClearSelection()
    End Sub

    Private Function ValidateInput(isUpdate As Boolean) As Boolean
        If cmbMahasiswa.SelectedValue Is Nothing Then
            UiHelper.ShowWarning("Mahasiswa wajib dipilih.", "Validasi Absensi")
            Return False
        End If
        If cmbMataKuliah.SelectedValue Is Nothing Then
            UiHelper.ShowWarning("Mata kuliah wajib dipilih.", "Validasi Absensi")
            Return False
        End If
        If cmbStatus.SelectedIndex < 0 Then
            UiHelper.ShowWarning("Status kehadiran wajib dipilih.", "Validasi Absensi")
            Return False
        End If

        Dim idMhs As Integer = Convert.ToInt32(cmbMahasiswa.SelectedValue)
        Dim idMk As Integer = Convert.ToInt32(cmbMataKuliah.SelectedValue)
        Dim excludeId As Integer = If(isUpdate, _selectedId, 0)
        If _absensiRepo.IsDuplicate(idMhs, idMk, dtpTanggal.Value.Date, excludeId) Then
            UiHelper.ShowWarning("Mahasiswa tersebut sudah tercatat absensinya pada mata kuliah & tanggal yang sama.", "Duplikasi Absensi")
            Return False
        End If
        Return True
    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidateInput(isUpdate:=False) Then Return
        Try
            Dim item As New Absensi() With {
                .IdMahasiswa = Convert.ToInt32(cmbMahasiswa.SelectedValue),
                .IdMataKuliah = Convert.ToInt32(cmbMataKuliah.SelectedValue),
                .Tanggal = dtpTanggal.Value.Date,
                .PertemuanKe = CInt(numPertemuan.Value),
                .StatusKehadiran = cmbStatus.SelectedItem.ToString(),
                .Keterangan = txtKeterangan.Text.Trim()
            }
            If _absensiRepo.Insert(item) Then
                DatabaseHelper.LogActivity("Absensi", "Tambah", $"Mhs={cmbMahasiswa.Text}, MK={cmbMataKuliah.Text}, Status={item.StatusKehadiran}, Ptm={item.PertemuanKe}")
                UiHelper.ShowInfo("Data absensi berhasil disimpan.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menyimpan absensi: {ex.Message}")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih baris absensi pada tabel terlebih dahulu.", "Pilih Data")
            Return
        End If
        If Not ValidateInput(isUpdate:=True) Then Return
        Try
            Dim item As New Absensi() With {
                .IdAbsensi = _selectedId,
                .IdMahasiswa = Convert.ToInt32(cmbMahasiswa.SelectedValue),
                .IdMataKuliah = Convert.ToInt32(cmbMataKuliah.SelectedValue),
                .Tanggal = dtpTanggal.Value.Date,
                .PertemuanKe = CInt(numPertemuan.Value),
                .StatusKehadiran = cmbStatus.SelectedItem.ToString(),
                .Keterangan = txtKeterangan.Text.Trim()
            }
            If _absensiRepo.Update(item) Then
                DatabaseHelper.LogActivity("Absensi", "Ubah", $"IdAbsensi={item.IdAbsensi}, Status={item.StatusKehadiran}, Ptm={item.PertemuanKe}")
                UiHelper.ShowInfo("Data absensi berhasil diperbarui.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal mengubah absensi: {ex.Message}")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId <= 0 Then
            UiHelper.ShowWarning("Pilih catatan absensi yang akan dihapus.", "Pilih Data")
            Return
        End If
        If Not UiHelper.ConfirmDelete("catatan absensi terpilih") Then Return
        Try
            If _absensiRepo.Delete(_selectedId) Then
                DatabaseHelper.LogActivity("Absensi", "Hapus", $"IdAbsensi={_selectedId} dihapus.")
                UiHelper.ShowInfo("Catatan absensi berhasil dihapus.")
                LoadData()
                ResetForm()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menghapus absensi: {ex.Message}")
        End Try
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        ResetForm()
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        If dgvAbsensi.Rows.Count = 0 Then
            UiHelper.ShowWarning("Tidak ada data absensi untuk diekspor.", "Ekspor CSV")
            Return
        End If
        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV Files (*.csv)|*.csv"
            sfd.FileName = $"Rekap_Absensi_Mahasiswa_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                ExportDataGridViewToCsv(dgvAbsensi, sfd.FileName)
                DatabaseHelper.LogActivity("Absensi", "Ekspor CSV", $"Ekspor rekap absensi ke {sfd.FileName}")
                UiHelper.ShowInfo($"Rekap absensi berhasil diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor Berhasil")
            Catch ex As Exception
                UiHelper.ShowError($"Gagal mengekspor CSV: {ex.Message}")
            End Try
        End Using
    End Sub

    Public Shared Sub ExportDataGridViewToCsv(dgv As DataGridView, filePath As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("sep=;")
        Dim visibleCols As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Visible Then visibleCols.Add(col)
        Next
        sb.AppendLine(String.Join(";", visibleCols.Select(Function(c) EscapeCsv(c.HeaderText))))
        For Each row As DataGridViewRow In dgv.Rows
            If row.IsNewRow Then Continue For
            Dim vals As New List(Of String)()
            For Each col As DataGridViewColumn In visibleCols
                vals.Add(EscapeCsv(Convert.ToString(row.Cells(col.Index).Value)))
            Next
            sb.AppendLine(String.Join(";", vals))
        Next
        File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(True))
    End Sub

    Private Shared Function EscapeCsv(value As String) As String
        If String.IsNullOrEmpty(value) Then Return """"""
        Dim text As String = value
        If "=+-@".IndexOf(text(0)) >= 0 Then text = "'" & text
        Return $"""{text.Replace("""", """""")}"""
    End Function

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadData()
    End Sub

    Private Sub cmbFilterMk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterMk.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub cmbFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterStatus.SelectedIndexChanged
        LoadData()
    End Sub

    Private Sub chkFilterTanggal_CheckedChanged(sender As Object, e As EventArgs) Handles chkFilterTanggal.CheckedChanged
        dtpDari.Enabled = chkFilterTanggal.Checked
        dtpSampai.Enabled = chkFilterTanggal.Checked
        LoadData()
    End Sub

    Private Sub dtpDari_ValueChanged(sender As Object, e As EventArgs) Handles dtpDari.ValueChanged
        If chkFilterTanggal.Checked Then LoadData()
    End Sub

    Private Sub dtpSampai_ValueChanged(sender As Object, e As EventArgs) Handles dtpSampai.ValueChanged
        If chkFilterTanggal.Checked Then LoadData()
    End Sub

    Private Sub btnCetak_Click(sender As Object, e As EventArgs)
        Dim subTitle As String = $"MK: {cmbFilterMk.Text} | Status: {cmbFilterStatus.Text} | Pertemuan: {cmbFilterPertemuan.Text}"
        ReportHelper.ShowPrintPreview(Me, dgvAbsensi, "Laporan Catatan Absensi Mahasiswa", subTitle)
    End Sub

    Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
        txtCari.Clear()
        cmbFilterMk.SelectedIndex = 0
        cmbFilterStatus.SelectedIndex = 0
        If cmbFilterPertemuan IsNot Nothing AndAlso cmbFilterPertemuan.Items.Count > 0 Then cmbFilterPertemuan.SelectedIndex = 0
        chkFilterTanggal.Checked = False
        LoadData()
    End Sub

    Private Sub dgvAbsensi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAbsensi.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvAbsensi.Rows.Count Then Return
        Dim row As DataGridViewRow = dgvAbsensi.Rows(e.RowIndex)
        _selectedId = Convert.ToInt32(row.Cells("IdAbsensi").Value)
        cmbMahasiswa.SelectedValue = row.Cells("IdMahasiswa").Value
        cmbMataKuliah.SelectedValue = row.Cells("IdMataKuliah").Value

        Dim tgl As DateTime
        If DateTime.TryParse(Convert.ToString(row.Cells("Tanggal").Value), tgl) Then
            dtpTanggal.Value = tgl
        End If
        numPertemuan.Value = Math.Max(numPertemuan.Minimum, Math.Min(numPertemuan.Maximum, Convert.ToInt32(row.Cells("PertemuanKe").Value)))
        cmbStatus.SelectedItem = Convert.ToString(row.Cells("StatusKehadiran").Value)
        txtKeterangan.Text = Convert.ToString(row.Cells("Keterangan").Value)
    End Sub

    Private Sub FrmAbsensi_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _badgeFont.Dispose()
    End Sub
End Class

