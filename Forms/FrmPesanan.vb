Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' Modul Transaksi Pesanan &amp; Status Pengerjaan (Tiwy).
''' Desain mengikuti palet UiHelper (navy / biru / putih, Segoe UI) agar senada dengan FrmMain,
''' ditambah kartu status, lencana status berwarna, dan kartu Total Harga otomatis.
''' </summary>
Public Class FrmPesanan
    Private Shared ReadOnly IdCulture As New CultureInfo("id-ID")
    Private Shared ReadOnly StatusList As String() = PesananRepository.StatusList

    Private _isLoading As Boolean = False
    Private _selectedId As Integer = 0
    Private _selectedStatus As String = String.Empty
    Private _layananTable As DataTable
    Private _currentData As DataTable

    Private ReadOnly _btnColors As New Dictionary(Of Button, Color)()
    Private ReadOnly _badgeFont As New Font("Segoe UI", 9.0F, FontStyle.Bold)
    Private ReadOnly _overdueFont As New Font("Segoe UI", 9.5F, FontStyle.Bold)

    Private Shared ReadOnly DisabledButtonColor As Color = Color.FromArgb(226, 232, 240)

#Region "Inisialisasi"

    Private Sub FrmPesanan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return

        _isLoading = True
        Try
            UiHelper.StyleDataGridView(dgvPesanan)
            dgvPesanan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            RegisterButtons()
            WireStatusCards()

            cmbFilterStatus.SelectedIndex = 0
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today

            LoadLookups()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat data pelanggan/layanan.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        Finally
            _isLoading = False
        End Try

        LoadData()
        ResetForm()
    End Sub

    Private Sub LoadLookups()
        Dim pelanggan As DataTable = PesananRepository.GetPelangganLookup()
        pelanggan.Columns.Add("Tampil", GetType(String), "Nama + '  (' + NoHp + ')'")
        cmbPelanggan.DisplayMember = "Tampil"
        cmbPelanggan.ValueMember = "IdPelanggan"
        cmbPelanggan.DataSource = pelanggan
        cmbPelanggan.SelectedIndex = -1

        _layananTable = PesananRepository.GetLayananLookup()
        cmbLayanan.DisplayMember = "NamaLayanan"
        cmbLayanan.ValueMember = "IdLayanan"
        cmbLayanan.DataSource = _layananTable
        cmbLayanan.SelectedIndex = -1
    End Sub

    ''' <summary>
    ''' Mencatat warna asli tombol (untuk efek hover dan status nonaktif).
    ''' </summary>
    Private Sub RegisterButtons()
        For Each btn As Button In {btnTambah, btnUbah, btnHapus, btnBersihkan, btnExportCsv, btnResetFilter, btnLanjutStatus}
            Dim target As Button = btn
            _btnColors(target) = target.BackColor

            AddHandler target.MouseEnter,
                Sub(s As Object, ev As EventArgs)
                    If target.Enabled Then target.BackColor = Darken(_btnColors(target))
                End Sub
            AddHandler target.MouseLeave,
                Sub(s As Object, ev As EventArgs)
                    If target.Enabled Then target.BackColor = _btnColors(target)
                End Sub
        Next
    End Sub

    Private Sub WireStatusCards()
        For Each key As String In StatusList
            Dim controlsToWire As Control() = {
                Controls.Find("pnlCard" & key, True).FirstOrDefault(),
                Controls.Find("lblCount" & key, True).FirstOrDefault(),
                Controls.Find("lblCap" & key, True).FirstOrDefault(),
                Controls.Find("pnlAccent" & key, True).FirstOrDefault()
            }
            For Each c As Control In controlsToWire
                If c IsNot Nothing Then AddHandler c.Click, AddressOf StatusCard_Click
            Next
        Next
    End Sub

    Private Shared Function Darken(c As Color) As Color
        Return Color.FromArgb(CInt(c.R * 0.88), CInt(c.G * 0.88), CInt(c.B * 0.88))
    End Function

    Private Sub SetButtonEnabled(btn As Button, enabled As Boolean)
        btn.Enabled = enabled
        btn.BackColor = If(enabled, _btnColors(btn), DisabledButtonColor)
        btn.Cursor = If(enabled, Cursors.Hand, Cursors.Default)
    End Sub

#End Region

#Region "Warna status (lencana)"

    Private Shared Function StatusBack(status As String) As Color
        Select Case status
            Case "Antre" : Return Color.FromArgb(254, 243, 199)
            Case "Proses" : Return Color.FromArgb(219, 234, 254)
            Case "Selesai" : Return Color.FromArgb(220, 252, 231)
            Case Else : Return Color.FromArgb(226, 232, 240)
        End Select
    End Function

    Private Shared Function StatusFore(status As String) As Color
        Select Case status
            Case "Antre" : Return Color.FromArgb(180, 83, 9)
            Case "Proses" : Return Color.FromArgb(30, 64, 175)
            Case "Selesai" : Return Color.FromArgb(21, 128, 61)
            Case Else : Return Color.FromArgb(71, 85, 105)
        End Select
    End Function

    Private Shared Function StatusStrong(status As String) As Color
        Select Case status
            Case "Antre" : Return UiHelper.WarningColor
            Case "Proses" : Return UiHelper.PrimaryColor
            Case "Selesai" : Return UiHelper.SuccessColor
            Case Else : Return Color.FromArgb(71, 85, 105)
        End Select
    End Function

#End Region

#Region "Muat data & tampilan tabel"

    Private Sub LoadData()
        Dim keyword As String = txtCari.Text.Trim()
        Dim status As String = If(cmbFilterStatus.SelectedItem IsNot Nothing, cmbFilterStatus.SelectedItem.ToString(), "Semua")

        Dim dari As DateTime? = Nothing
        Dim sampai As DateTime? = Nothing
        If chkFilterTanggal.Checked Then
            If dtpDari.Value.Date > dtpSampai.Value.Date Then
                UiHelper.ShowWarning("Tanggal awal tidak boleh lebih besar dari tanggal akhir.", "Validasi Filter")
                Return
            End If
            dari = dtpDari.Value.Date
            sampai = dtpSampai.Value.Date
        End If

        Dim previousLoading As Boolean = _isLoading
        _isLoading = True
        Try
            _currentData = PesananRepository.GetAll(keyword, status, dari, sampai)
            dgvPesanan.DataSource = _currentData
            ConfigureGridColumns()
            dgvPesanan.ClearSelection()
            If _selectedId <> 0 Then SelectRowById(_selectedId)

            UpdateRingkasan()
            UpdateStatusCards()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat data pesanan dari database.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        Finally
            _isLoading = previousLoading
        End Try
    End Sub

    Private Sub ConfigureGridColumns()
        For Each hidden As String In {"IdPesanan", "IdPelanggan", "IdLayanan", "Catatan"}
            If dgvPesanan.Columns.Contains(hidden) Then dgvPesanan.Columns(hidden).Visible = False
        Next

        SetColumn("KodePesanan", "Kode Pesanan", 100, 95)
        SetColumn("NamaPelanggan", "Pelanggan", 110, 80)
        SetColumn("NamaLayanan", "Layanan", 100, 80)
        SetColumn("Satuan", "Satuan", 38, 48)
        SetColumn("BeratJumlah", "Berat/Jml", 52, 55)
        SetColumn("TotalHarga", "Total Harga", 85, 80)
        SetColumn("TanggalMasuk", "Tgl Masuk", 72, 78)
        SetColumn("EstimasiSelesai", "Estimasi Selesai", 78, 78)
        SetColumn("StatusPengerjaan", "Status", 70, 78)

        If dgvPesanan.Columns.Contains("BeratJumlah") Then
            With dgvPesanan.Columns("BeratJumlah").DefaultCellStyle
                .Format = "N2"
                .FormatProvider = IdCulture
                .Alignment = DataGridViewContentAlignment.MiddleRight
            End With
        End If
        If dgvPesanan.Columns.Contains("TotalHarga") Then
            With dgvPesanan.Columns("TotalHarga").DefaultCellStyle
                .Format = "Rp #,##0"
                .FormatProvider = IdCulture
                .Alignment = DataGridViewContentAlignment.MiddleRight
            End With
            dgvPesanan.Columns("TotalHarga").HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
        For Each dateCol As String In {"TanggalMasuk", "EstimasiSelesai"}
            If dgvPesanan.Columns.Contains(dateCol) Then dgvPesanan.Columns(dateCol).DefaultCellStyle.Format = "dd/MM/yyyy"
        Next
        If dgvPesanan.Columns.Contains("StatusPengerjaan") Then
            dgvPesanan.Columns("StatusPengerjaan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvPesanan.Columns("StatusPengerjaan").HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
    End Sub

    Private Sub SetColumn(name As String, header As String, fillWeight As Single, minWidth As Integer)
        If Not dgvPesanan.Columns.Contains(name) Then Return
        With dgvPesanan.Columns(name)
            .HeaderText = header
            .FillWeight = fillWeight
            .MinimumWidth = minWidth
        End With
    End Sub

    Private Sub dgvPesanan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPesanan.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim colName As String = dgvPesanan.Columns(e.ColumnIndex).Name

        If colName = "StatusPengerjaan" AndAlso e.Value IsNot Nothing Then
            Dim status As String = Convert.ToString(e.Value)
            e.CellStyle.BackColor = StatusBack(status)
            e.CellStyle.ForeColor = StatusFore(status)
            e.CellStyle.SelectionBackColor = StatusBack(status)
            e.CellStyle.SelectionForeColor = StatusFore(status)
            e.CellStyle.Font = _badgeFont
        ElseIf colName = "EstimasiSelesai" AndAlso e.Value IsNot Nothing AndAlso Not IsDBNull(e.Value) Then
            Dim row As DataGridViewRow = dgvPesanan.Rows(e.RowIndex)
            Dim status As String = Convert.ToString(row.Cells("StatusPengerjaan").Value)
            If (status = "Antre" OrElse status = "Proses") AndAlso Convert.ToDateTime(e.Value).Date < Date.Today Then
                e.CellStyle.ForeColor = UiHelper.DangerColor
                e.CellStyle.Font = _overdueFont
            End If
        End If
    End Sub

    Private Sub UpdateRingkasan()
        Dim count As Integer = If(_currentData IsNot Nothing, _currentData.Rows.Count, 0)
        Dim total As Decimal = 0D
        If count > 0 Then
            Dim sumObj As Object = _currentData.Compute("SUM(TotalHarga)", String.Empty)
            If sumObj IsNot Nothing AndAlso Not IsDBNull(sumObj) Then total = Convert.ToDecimal(sumObj)
        End If
        lblRingkasan.Text = $"{count} pesanan ditampilkan   |   Total nilai {UiHelper.FormatRupiah(total)}"
    End Sub

    Private Sub UpdateStatusCards()
        Dim counts As Dictionary(Of String, Integer) = PesananRepository.GetStatusCounts()
        Dim activeFilter As String = If(cmbFilterStatus.SelectedItem IsNot Nothing, cmbFilterStatus.SelectedItem.ToString(), "Semua")

        For Each key As String In StatusList
            Dim lbl As Control = Controls.Find("lblCount" & key, True).FirstOrDefault()
            Dim card As Control = Controls.Find("pnlCard" & key, True).FirstOrDefault()
            If lbl IsNot Nothing Then lbl.Text = counts(key).ToString()
            If card IsNot Nothing Then
                card.BackColor = If(activeFilter = key, StatusBack(key), Color.White)
            End If
        Next
    End Sub

    Private Sub SelectRowById(idPesanan As Integer)
        For Each row As DataGridViewRow In dgvPesanan.Rows
            Dim drv As DataRowView = TryCast(row.DataBoundItem, DataRowView)
            If drv IsNot Nothing AndAlso Convert.ToInt32(drv("IdPesanan")) = idPesanan Then
                row.Selected = True
                Try
                    dgvPesanan.FirstDisplayedScrollingRowIndex = row.Index
                Catch ex As InvalidOperationException
                    ' Baris belum dapat digulir (mis. grid belum tampil) - abaikan.
                End Try
                Return
            End If
        Next
    End Sub

#End Region

#Region "Kalkulasi otomatis"

    Private Function GetSelectedLayanan() As DataRowView
        Return TryCast(cmbLayanan.SelectedItem, DataRowView)
    End Function

    Private Function ComputeTotal() As Decimal
        Dim layanan As DataRowView = GetSelectedLayanan()
        If layanan Is Nothing Then Return 0D
        Return Math.Round(numBeratJumlah.Value * Convert.ToDecimal(layanan("HargaPerSatuan")), 2)
    End Function

    Private Sub RecalculateTotal()
        lblTotalHarga.Text = UiHelper.FormatRupiah(ComputeTotal())
    End Sub

    Private Sub UpdateEstimasi()
        Dim layanan As DataRowView = GetSelectedLayanan()
        If layanan Is Nothing Then Return
        dtpEstimasiSelesai.Value = dtpTanggalMasuk.Value.Date.AddDays(Convert.ToInt32(layanan("EstimasiHari")))
    End Sub

    Private Sub UpdateLayananInfo()
        Dim layanan As DataRowView = GetSelectedLayanan()
        If layanan Is Nothing Then
            lblInfoLayanan.Text = "Pilih layanan untuk melihat tarif"
            lblBerat.Text = "BERAT / JUMLAH"
            Return
        End If

        Dim satuan As String = Convert.ToString(layanan("Satuan"))
        Dim harga As Decimal = Convert.ToDecimal(layanan("HargaPerSatuan"))
        Dim hari As Integer = Convert.ToInt32(layanan("EstimasiHari"))
        lblInfoLayanan.Text = $"{UiHelper.FormatRupiah(harga)} / {satuan}   |   estimasi {hari} hari"
        lblBerat.Text = $"BERAT / JUMLAH ({satuan.ToUpperInvariant()})"
    End Sub

    Private Sub cmbLayanan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLayanan.SelectedIndexChanged
        If _isLoading Then Return
        UpdateLayananInfo()
        UpdateEstimasi()
        RecalculateTotal()
    End Sub

    Private Sub numBeratJumlah_ValueChanged(sender As Object, e As EventArgs) Handles numBeratJumlah.ValueChanged
        If _isLoading Then Return
        RecalculateTotal()
    End Sub

    Private Sub dtpTanggalMasuk_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggalMasuk.ValueChanged
        If _isLoading Then Return
        UpdateEstimasi()
    End Sub

#End Region

#Region "Form input"

    Private Sub ResetForm()
        _isLoading = True
        Try
            _selectedId = 0
            _selectedStatus = String.Empty

            Try
                txtKodePesanan.Text = PesananRepository.GenerateKodePesanan()
            Catch
                txtKodePesanan.Text = "(otomatis)"
            End Try

            cmbPelanggan.SelectedIndex = -1
            cmbLayanan.SelectedIndex = -1
            numBeratJumlah.Value = 1D
            dtpTanggalMasuk.Value = Date.Today
            dtpEstimasiSelesai.Value = Date.Today
            cmbStatus.SelectedIndex = 0
            txtCatatan.Clear()
            dgvPesanan.ClearSelection()
        Finally
            _isLoading = False
        End Try

        UpdateLayananInfo()
        RecalculateTotal()
        RefreshFormMode()
    End Sub

    Private Sub PopulateForm(row As DataRow)
        _isLoading = True
        Try
            _selectedId = Convert.ToInt32(row("IdPesanan"))
            _selectedStatus = Convert.ToString(row("StatusPengerjaan"))

            txtKodePesanan.Text = Convert.ToString(row("KodePesanan"))
            cmbPelanggan.SelectedValue = Convert.ToInt32(row("IdPelanggan"))
            cmbLayanan.SelectedValue = Convert.ToInt32(row("IdLayanan"))
            numBeratJumlah.Value = Math.Min(numBeratJumlah.Maximum, Math.Max(numBeratJumlah.Minimum, Convert.ToDecimal(row("BeratJumlah"))))
            dtpTanggalMasuk.Value = Convert.ToDateTime(row("TanggalMasuk")).Date
            dtpEstimasiSelesai.Value = Convert.ToDateTime(row("EstimasiSelesai")).Date
            cmbStatus.SelectedItem = _selectedStatus
            txtCatatan.Text = If(IsDBNull(row("Catatan")), String.Empty, Convert.ToString(row("Catatan")))
        Finally
            _isLoading = False
        End Try

        UpdateLayananInfo()
        lblTotalHarga.Text = UiHelper.FormatRupiah(Convert.ToDecimal(row("TotalHarga")))
        RefreshFormMode()
    End Sub

    ''' <summary>
    ''' Menyesuaikan teks mode, tombol aktif, dan tombol "Lanjutkan Status" sesuai ada/tidaknya pesanan terpilih.
    ''' </summary>
    Private Sub RefreshFormMode()
        Dim isEditing As Boolean = _selectedId <> 0

        If isEditing Then
            lblFormMode.Text = $"Mengubah {txtKodePesanan.Text} - klik Ubah untuk menyimpan"
        Else
            lblFormMode.Text = "Pesanan baru - isi data lalu klik Tambah"
        End If

        SetButtonEnabled(btnUbah, isEditing)
        SetButtonEnabled(btnHapus, isEditing)
        UpdateNextStatusButton()
    End Sub

    Private Sub UpdateNextStatusButton()
        Dim idx As Integer = Array.IndexOf(StatusList, _selectedStatus)

        If _selectedId = 0 OrElse idx < 0 Then
            btnLanjutStatus.Text = "Lanjutkan Status"
            _btnColors(btnLanjutStatus) = UiHelper.PrimaryColor
            SetButtonEnabled(btnLanjutStatus, False)
        ElseIf idx >= StatusList.Length - 1 Then
            btnLanjutStatus.Text = "Sudah Diambil"
            _btnColors(btnLanjutStatus) = UiHelper.PrimaryColor
            SetButtonEnabled(btnLanjutStatus, False)
        Else
            Dim nextStatus As String = StatusList(idx + 1)
            btnLanjutStatus.Text = $"Lanjut ke {nextStatus}"
            _btnColors(btnLanjutStatus) = StatusStrong(nextStatus)
            SetButtonEnabled(btnLanjutStatus, True)
        End If
    End Sub

    Private Sub dgvPesanan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPesanan.SelectionChanged
        If _isLoading OrElse dgvPesanan.SelectedRows.Count = 0 Then Return

        Dim drv As DataRowView = TryCast(dgvPesanan.SelectedRows(0).DataBoundItem, DataRowView)
        If drv Is Nothing Then Return
        PopulateForm(drv.Row)
    End Sub

#End Region

#Region "Validasi"

    Private Function TryBuildPesanan(ByRef pesanan As Pesanan) As Boolean
        Dim errorMessage As String = String.Empty

        If Not ValidationHelper.ValidateRequired(cmbPelanggan, "Pelanggan", errorMessage) Then
            UiHelper.ShowWarning(errorMessage, "Validasi Pesanan")
            Return False
        End If

        If Not ValidationHelper.ValidateRequired(cmbLayanan, "Layanan", errorMessage) Then
            UiHelper.ShowWarning(errorMessage, "Validasi Pesanan")
            Return False
        End If

        If Not ValidationHelper.IsPositiveDecimal(numBeratJumlah.Value) Then
            UiHelper.ShowWarning("Berat/Jumlah harus lebih besar dari 0.", "Validasi Pesanan")
            numBeratJumlah.Focus()
            Return False
        End If

        If Not ValidationHelper.IsValidDateRange(dtpTanggalMasuk.Value, dtpEstimasiSelesai.Value) Then
            UiHelper.ShowWarning("Estimasi Selesai tidak boleh lebih awal dari Tanggal Masuk.", "Validasi Pesanan")
            dtpEstimasiSelesai.Focus()
            Return False
        End If

        If cmbStatus.SelectedIndex < 0 Then
            UiHelper.ShowWarning("Status Pengerjaan wajib dipilih.", "Validasi Pesanan")
            cmbStatus.Focus()
            Return False
        End If

        pesanan = New Pesanan() With {
            .IdPesanan = _selectedId,
            .KodePesanan = txtKodePesanan.Text,
            .IdPelanggan = Convert.ToInt32(cmbPelanggan.SelectedValue),
            .IdLayanan = Convert.ToInt32(cmbLayanan.SelectedValue),
            .BeratJumlah = numBeratJumlah.Value,
            .TotalHarga = ComputeTotal(),
            .TanggalMasuk = dtpTanggalMasuk.Value.Date,
            .EstimasiSelesai = dtpEstimasiSelesai.Value.Date,
            .StatusPengerjaan = cmbStatus.SelectedItem.ToString(),
            .Catatan = txtCatatan.Text.Trim()
        }
        Return True
    End Function

#End Region

#Region "Aksi CRUD & status"

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Dim pesanan As Pesanan = Nothing
        If Not TryBuildPesanan(pesanan) Then Return

        If pesanan.StatusPengerjaan = "Diambil" Then
            If Not UiHelper.ConfirmAction("Pesanan baru akan langsung disimpan dengan status 'Diambil'. Lanjutkan?", "Konfirmasi Status") Then Return
        End If

        Try
            pesanan.IdPesanan = 0
            pesanan.KodePesanan = PesananRepository.GenerateKodePesanan()
            If PesananRepository.Insert(pesanan) Then
                UiHelper.ShowInfo($"Pesanan {pesanan.KodePesanan} berhasil disimpan." & Environment.NewLine &
                                  $"Total: {UiHelper.FormatRupiah(pesanan.TotalHarga)}", "Berhasil")
                ResetForm()
                LoadData()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menyimpan pesanan.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If _selectedId = 0 Then
            UiHelper.ShowWarning("Pilih pesanan pada tabel terlebih dahulu.", "Ubah Pesanan")
            Return
        End If

        Dim pesanan As Pesanan = Nothing
        If Not TryBuildPesanan(pesanan) Then Return

        If pesanan.StatusPengerjaan = "Diambil" AndAlso _selectedStatus <> "Diambil" Then
            If Not ConfirmDiambil(pesanan.KodePesanan) Then Return
        End If

        Try
            If PesananRepository.Update(pesanan) Then
                UiHelper.ShowInfo($"Pesanan {pesanan.KodePesanan} berhasil diperbarui.", "Berhasil")
                _selectedStatus = pesanan.StatusPengerjaan
                LoadData()
                RefreshFormMode()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memperbarui pesanan.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If _selectedId = 0 Then
            UiHelper.ShowWarning("Pilih pesanan pada tabel terlebih dahulu.", "Hapus Pesanan")
            Return
        End If

        If Not UiHelper.ConfirmDelete($"pesanan {txtKodePesanan.Text}") Then Return

        Try
            If PesananRepository.Delete(_selectedId) Then
                UiHelper.ShowInfo("Pesanan berhasil dihapus.", "Berhasil")
                ResetForm()
                LoadData()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menghapus pesanan.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        End Try
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        ResetForm()
    End Sub

    Private Sub btnLanjutStatus_Click(sender As Object, e As EventArgs) Handles btnLanjutStatus.Click
        Dim idx As Integer = Array.IndexOf(StatusList, _selectedStatus)
        If _selectedId = 0 OrElse idx < 0 OrElse idx >= StatusList.Length - 1 Then Return

        Dim nextStatus As String = StatusList(idx + 1)
        If nextStatus = "Diambil" AndAlso Not ConfirmDiambil(txtKodePesanan.Text) Then Return

        Try
            If PesananRepository.UpdateStatus(_selectedId, nextStatus) Then
                _selectedStatus = nextStatus
                _isLoading = True
                cmbStatus.SelectedItem = nextStatus
                _isLoading = False
                LoadData()
                RefreshFormMode()
            End If
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memperbarui status.{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Database")
        End Try
    End Sub

    Private Shared Function ConfirmDiambil(kode As String) As Boolean
        Return UiHelper.ConfirmAction(
            $"Ubah status pesanan {kode} menjadi 'Diambil'?" & Environment.NewLine &
            "Pastikan cucian sudah diserahkan kepada pelanggan.",
            "Konfirmasi Pengambilan")
    End Function

#End Region

#Region "Pencarian & filter"

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If _isLoading Then Return
        LoadData()
    End Sub

    Private Sub cmbFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterStatus.SelectedIndexChanged
        If _isLoading Then Return
        LoadData()
    End Sub

    Private Sub chkFilterTanggal_CheckedChanged(sender As Object, e As EventArgs) Handles chkFilterTanggal.CheckedChanged
        dtpDari.Enabled = chkFilterTanggal.Checked
        dtpSampai.Enabled = chkFilterTanggal.Checked
        If _isLoading Then Return
        LoadData()
    End Sub

    Private Sub dtpDari_ValueChanged(sender As Object, e As EventArgs) Handles dtpDari.ValueChanged
        If _isLoading OrElse Not chkFilterTanggal.Checked Then Return
        LoadData()
    End Sub

    Private Sub dtpSampai_ValueChanged(sender As Object, e As EventArgs) Handles dtpSampai.ValueChanged
        If _isLoading OrElse Not chkFilterTanggal.Checked Then Return
        LoadData()
    End Sub

    Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
        _isLoading = True
        Try
            txtCari.Clear()
            cmbFilterStatus.SelectedIndex = 0
            chkFilterTanggal.Checked = False
            dtpDari.Value = Date.Today.AddDays(-30)
            dtpSampai.Value = Date.Today
        Finally
            _isLoading = False
        End Try
        LoadData()
    End Sub

    ''' <summary>
    ''' Klik kartu status = filter cepat; klik lagi pada kartu yang sama untuk kembali ke "Semua".
    ''' </summary>
    Private Sub StatusCard_Click(sender As Object, e As EventArgs)
        Dim ctl As Control = TryCast(sender, Control)
        If ctl Is Nothing OrElse ctl.Tag Is Nothing Then Return

        Dim key As String = ctl.Tag.ToString()
        Dim current As String = If(cmbFilterStatus.SelectedItem IsNot Nothing, cmbFilterStatus.SelectedItem.ToString(), "Semua")
        cmbFilterStatus.SelectedItem = If(current = key, "Semua", key)
    End Sub

#End Region

#Region "Ekspor CSV (bonus)"

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        If dgvPesanan.Rows.Count = 0 Then
            UiHelper.ShowInfo("Tidak ada data pada tabel untuk diekspor.", "Ekspor CSV")
            Return
        End If

        Using dlg As New SaveFileDialog()
            dlg.Title = "Ekspor Laporan Pesanan"
            dlg.Filter = "File CSV (*.csv)|*.csv"
            dlg.DefaultExt = "csv"
            dlg.AddExtension = True
            dlg.OverwritePrompt = True
            dlg.FileName = "Laporan-Pesanan-" & DateTime.Now.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture) & ".csv"

            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                ExportGridToCsv(dlg.FileName)
                UiHelper.ShowInfo($"{dgvPesanan.Rows.Count} baris berhasil diekspor ke:{Environment.NewLine}{dlg.FileName}", "Ekspor Berhasil")
            Catch ex As Exception
                UiHelper.ShowError($"Gagal mengekspor file CSV (pastikan file tidak sedang dibuka di Excel).{Environment.NewLine}Detail: {ex.Message}", "Kesalahan Ekspor")
            End Try
        End Using
    End Sub

    ''' <summary>
    ''' Mengekspor kolom yang tampil pada dgvPesanan (sesuai pencarian/filter aktif).
    ''' Pemisah titik koma + baris "sep=;" agar Excel (lokal Indonesia maupun lainnya) membaca kolom dengan rapi.
    ''' </summary>
    Private Sub ExportGridToCsv(path As String)
        Dim visibleColumns As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In dgvPesanan.Columns
            If col.Visible Then visibleColumns.Add(col)
        Next
        visibleColumns.Sort(Function(a, b) a.DisplayIndex.CompareTo(b.DisplayIndex))

        Using writer As New StreamWriter(path, False, New UTF8Encoding(True))
            writer.WriteLine("sep=;")
            writer.WriteLine(String.Join(";", visibleColumns.Select(Function(c) CsvEscape(c.HeaderText))))

            For Each row As DataGridViewRow In dgvPesanan.Rows
                Dim cells As New List(Of String)()
                For Each col As DataGridViewColumn In visibleColumns
                    cells.Add(CsvEscape(FormatCsvValue(col.Name, row.Cells(col.Index).Value)))
                Next
                writer.WriteLine(String.Join(";", cells))
            Next
        End Using
    End Sub

    Private Shared Function FormatCsvValue(columnName As String, value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return String.Empty

        Select Case columnName
            Case "TotalHarga", "BeratJumlah"
                Return Convert.ToDecimal(value).ToString("0.##", IdCulture)
            Case "TanggalMasuk", "EstimasiSelesai"
                Return Convert.ToDateTime(value).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            Case Else
                Dim text As String = Convert.ToString(value)
                ' Cegah teks yang diawali karakter rumus dibaca sebagai formula oleh Excel
                If text.Length > 0 AndAlso "=+-@".IndexOf(text(0)) >= 0 Then text = "'" & text
                Return text
        End Select
    End Function

    Private Shared Function CsvEscape(value As String) As String
        If value Is Nothing Then Return String.Empty
        If value.IndexOfAny({";"c, ","c, """"c, ControlChars.Cr, ControlChars.Lf}) >= 0 Then
            Return """" & value.Replace("""", """""") & """"
        End If
        Return value
    End Function

#End Region

    Private Sub FrmPesanan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _badgeFont.Dispose()
        _overdueFont.Dispose()
    End Sub

End Class
