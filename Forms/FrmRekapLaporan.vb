Imports System.Drawing.Drawing2D

''' <summary>
''' Form Rekap, Analitik Grafik &amp; Cetak Laporan — memantau kelayakan UAS (&gt;= 75%) per mahasiswa &amp; grafik kehadiran per MK.
''' </summary>
Public Class FrmRekapLaporan
    Inherits Form

    Private ReadOnly _absensiRepo As New AbsensiRepository()
    Private ReadOnly _mkRepo As New MataKuliahRepository()
    Private _isInitializing As Boolean = True
    Private _dtRekapMk As DataTable = Nothing

    Private tlpKpi As TableLayoutPanel
    Private lblValTotalMhs As Label
    Private lblValMemenuhi As Label
    Private lblValPeringatan As Label
    Private lblValRataRata As Label

    Private tabControl As TabControl
    Private tabMahasiswa As TabPage
    Private tabMataKuliah As TabPage

    Private cmbFilterMk As ComboBox
    Private cmbFilterProdi As ComboBox
    Private chkHanyaPeringatan As CheckBox
    Private btnPrintMhs As Button
    Private btnExportCsvMhs As Button
    Private btnExportHtmlMhs As Button
    Private dgvRekapMhs As DataGridView

    Private pnlChartMk As Panel
    Private btnPrintMk As Button
    Private btnExportCsvMk As Button
    Private dgvRekapMk As DataGridView

    Friend ReadOnly Property GridRekapMahasiswa As DataGridView
        Get
            Return dgvRekapMhs
        End Get
    End Property

    Friend Sub SelectChartTab()
        If tabControl IsNot Nothing AndAlso tabControl.TabPages.Count > 1 Then
            tabControl.SelectedIndex = 1
            pnlChartMk.Invalidate()
        End If
    End Sub

    Public Sub New()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiHelper.BackgroundColor
        Me.ClientSize = New Size(905, 576)
        Me.Name = "FrmRekapLaporan"
        Me.Text = "Rekap & Analitik Kehadiran"

        ' KPI Cards Strip
        tlpKpi = New TableLayoutPanel() With {
            .ColumnCount = 4,
            .RowCount = 1,
            .Dock = DockStyle.Top,
            .Height = 76
        }
        For i As Integer = 0 To 3
            tlpKpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        tlpKpi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        tlpKpi.Controls.Add(CreateKpiCard("MAHASISWA TERDATA", UiHelper.PrimaryColor, lblValTotalMhs, New Padding(0, 0, 10, 10)), 0, 0)
        tlpKpi.Controls.Add(CreateKpiCard("MEMENUHI UAS (>=75%)", UiHelper.SuccessColor, lblValMemenuhi, New Padding(0, 0, 10, 10)), 1, 0)
        tlpKpi.Controls.Add(CreateKpiCard("PERINGATAN (<75%)", UiHelper.DangerColor, lblValPeringatan, New Padding(0, 0, 10, 10)), 2, 0)
        tlpKpi.Controls.Add(CreateKpiCard("RATA-RATA KEHADIRAN", UiHelper.InfoColor, lblValRataRata, New Padding(0, 0, 0, 10)), 3, 0)

        ' Tabs
        tabControl = New TabControl() With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        }

        ' === Tab 1: Rekap Per Mahasiswa ===
        tabMahasiswa = New TabPage("Rekap Per Mahasiswa & Kelayakan UAS") With {.BackColor = Color.White, .Padding = New Padding(12)}
        Dim pnlFilterMhs As New Panel() With {.Dock = DockStyle.Top, .Size = New Size(873, 44)}

        Dim lblMk As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold), .Location = New Point(0, 11), .Text = "MK:"}
        cmbFilterMk = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(32, 7), .Size = New Size(175, 24)}

        Dim lblProdi As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold), .Location = New Point(216, 11), .Text = "Prodi:"}
        cmbFilterProdi = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(260, 7), .Size = New Size(145, 24)}
        cmbFilterProdi.Items.AddRange(New Object() {"Semua", "Teknik Informatika", "Sistem Informasi", "Ilmu Komputer", "Teknik Komputer"})

        chkHanyaPeringatan = New CheckBox() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold), .ForeColor = UiHelper.DangerColor, .Location = New Point(414, 10), .Text = "Hanya <75%"}

        btnPrintMhs = UiHelper.CreateFlatButton("Cetak", UiHelper.PrimaryColor, Color.White, 78, 28)
        btnPrintMhs.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPrintMhs.Location = New Point(595, 5)

        btnExportCsvMhs = UiHelper.CreateFlatButton("CSV", UiHelper.SuccessColor, Color.White, 72, 28)
        btnExportCsvMhs.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportCsvMhs.Location = New Point(681, 5)

        btnExportHtmlMhs = UiHelper.CreateFlatButton("Laporan HTML", UiHelper.SidebarColor, Color.White, 112, 28)
        btnExportHtmlMhs.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportHtmlMhs.Location = New Point(761, 5)

        pnlFilterMhs.Controls.AddRange({lblMk, cmbFilterMk, lblProdi, cmbFilterProdi, chkHanyaPeringatan, btnPrintMhs, btnExportCsvMhs, btnExportHtmlMhs})

        dgvRekapMhs = New DataGridView() With {.Dock = DockStyle.Fill, .Name = "dgvRekapMhs"}
        tabMahasiswa.Controls.Add(dgvRekapMhs)
        tabMahasiswa.Controls.Add(pnlFilterMhs)

        ' === Tab 2: Analitik & Grafik Per Mata Kuliah ===
        tabMataKuliah = New TabPage("Analitik & Grafik Per Mata Kuliah") With {.BackColor = Color.White, .Padding = New Padding(12)}

        Dim pnlMkHeader As New Panel() With {.Dock = DockStyle.Top, .Size = New Size(873, 38)}
        Dim lblChartCap As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(0, 8), .Text = "Grafik Persentase Kehadiran per Mata Kuliah (Garis Batas UAS = 75%)"}
        btnPrintMk = UiHelper.CreateFlatButton("Cetak MK", UiHelper.PrimaryColor, Color.White, 92, 28)
        btnPrintMk.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnPrintMk.Location = New Point(677, 4)
        btnExportCsvMk = UiHelper.CreateFlatButton("Ekspor CSV", UiHelper.SuccessColor, Color.White, 96, 28)
        btnExportCsvMk.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportCsvMk.Location = New Point(777, 4)
        pnlMkHeader.Controls.AddRange({lblChartCap, btnPrintMk, btnExportCsvMk})

        pnlChartMk = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 205,
            .BackColor = Color.FromArgb(248, 250, 252)
        }

        dgvRekapMk = New DataGridView() With {.Dock = DockStyle.Fill, .Name = "dgvRekapMk"}

        tabMataKuliah.Controls.Add(dgvRekapMk)
        tabMataKuliah.Controls.Add(New Panel() With {.Dock = DockStyle.Top, .Height = 10, .BackColor = Color.White})
        tabMataKuliah.Controls.Add(pnlChartMk)
        tabMataKuliah.Controls.Add(pnlMkHeader)

        tabControl.TabPages.Add(tabMahasiswa)
        tabControl.TabPages.Add(tabMataKuliah)

        Me.Controls.Add(tabControl)
        Me.Controls.Add(tlpKpi)

        AddHandler Me.Load, AddressOf FrmRekapLaporan_Load
        AddHandler cmbFilterMk.SelectedIndexChanged, AddressOf FilterMhsChanged
        AddHandler cmbFilterProdi.SelectedIndexChanged, AddressOf FilterMhsChanged
        AddHandler chkHanyaPeringatan.CheckedChanged, AddressOf FilterMhsChanged
        AddHandler dgvRekapMhs.CellFormatting, AddressOf dgvRekapMhs_CellFormatting
        AddHandler pnlChartMk.Paint, AddressOf pnlChartMk_Paint
        AddHandler pnlChartMk.Resize, Sub(s, e) pnlChartMk.Invalidate()
        AddHandler btnPrintMhs.Click, AddressOf btnPrintMhs_Click
        AddHandler btnExportCsvMhs.Click, AddressOf btnExportCsvMhs_Click
        AddHandler btnExportHtmlMhs.Click, AddressOf btnExportHtmlMhs_Click
        AddHandler btnPrintMk.Click, AddressOf btnPrintMk_Click
        AddHandler btnExportCsvMk.Click, AddressOf btnExportCsvMk_Click
    End Sub

    Private Function CreateKpiCard(caption As String, accentColor As Color, ByRef valLabel As Label, margin As Padding) As Panel
        Dim card As New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Fill, .Margin = margin}
        Dim acc As New Panel() With {.BackColor = accentColor, .Dock = DockStyle.Left, .Width = 5}
        Dim lblCap As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(15, 8), .Text = caption}
        valLabel = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(14, 26), .Text = "0"}
        card.Controls.AddRange({valLabel, lblCap, acc})
        Return card
    End Function

    Private Sub FrmRekapLaporan_Load(sender As Object, e As EventArgs)
        _isInitializing = True
        UiHelper.StyleDataGridView(dgvRekapMhs)
        UiHelper.StyleDataGridView(dgvRekapMk)

        Dim dtMkRaw As DataTable = _mkRepo.GetAll()
        Dim dtMkFilter As New DataTable()
        dtMkFilter.Columns.Add("IdMataKuliah", GetType(Integer))
        dtMkFilter.Columns.Add("NamaMk", GetType(String))
        dtMkFilter.Rows.Add(0, "Semua Mata Kuliah")
        For Each r As DataRow In dtMkRaw.Rows
            dtMkFilter.Rows.Add(Convert.ToInt32(r("IdMataKuliah")), Convert.ToString(r("NamaMk")))
        Next
        cmbFilterMk.DisplayMember = "NamaMk"
        cmbFilterMk.ValueMember = "IdMataKuliah"
        cmbFilterMk.DataSource = dtMkFilter
        cmbFilterMk.SelectedIndex = 0
        cmbFilterProdi.SelectedIndex = 0

        _isInitializing = False
        LoadAllReports()
    End Sub

    Private Sub FilterMhsChanged(sender As Object, e As EventArgs)
        If _isInitializing Then Return
        LoadRekapMahasiswa()
    End Sub

    Public Sub LoadAllReports()
        LoadRekapMahasiswa()
        LoadRekapMataKuliah()
    End Sub

    Private Sub LoadRekapMahasiswa()
        Try
            Dim idMk As Integer = 0
            If cmbFilterMk.SelectedValue IsNot Nothing Then
                Integer.TryParse(Convert.ToString(cmbFilterMk.SelectedValue), idMk)
            End If
            Dim prodi As String = If(cmbFilterProdi.SelectedItem IsNot Nothing, cmbFilterProdi.SelectedItem.ToString(), "Semua")

            ' Ambil data penuh untuk KPI
            Dim dtAll As DataTable = _absensiRepo.GetRekapPerMahasiswa(idMk, prodi, False)
            Dim memenuhi As Integer = 0
            Dim peringatan As Integer = 0
            Dim totalPersen As Double = 0.0
            Dim countedMhs As Integer = 0

            For Each r As DataRow In dtAll.Rows
                Dim sesi As Integer = Convert.ToInt32(r("TotalSesi"))
                Dim pct As Double = Convert.ToDouble(r("Persentase"))
                If sesi > 0 Then
                    totalPersen += pct
                    countedMhs += 1
                    If pct >= 75.0 Then
                        memenuhi += 1
                    Else
                        peringatan += 1
                    End If
                End If
            Next

            lblValTotalMhs.Text = dtAll.Rows.Count.ToString()
            lblValMemenuhi.Text = memenuhi.ToString()
            lblValPeringatan.Text = peringatan.ToString()
            lblValRataRata.Text = If(countedMhs > 0, $"{Math.Round(totalPersen / countedMhs, 1):0.0}%", "0.0%")

            Dim dtView As DataTable = If(chkHanyaPeringatan.Checked, _absensiRepo.GetRekapPerMahasiswa(idMk, prodi, True), dtAll)
            dgvRekapMhs.DataSource = dtView

            If dgvRekapMhs.Columns.Contains("IdMahasiswa") Then dgvRekapMhs.Columns("IdMahasiswa").Visible = False
            ConfigureMhsColumn("Nim", "NIM", 85)
            ConfigureMhsColumn("Nama", "Nama Mahasiswa", 128)
            ConfigureMhsColumn("ProgramStudi", "Prodi", 112)
            ConfigureMhsColumn("TotalSesi", "Sesi", 46, True)
            ConfigureMhsColumn("Hadir", "H", 38, True)
            ConfigureMhsColumn("Izin", "I", 36, True)
            ConfigureMhsColumn("Sakit", "S", 36, True)
            ConfigureMhsColumn("Alpa", "A", 36, True)
            If dgvRekapMhs.Columns.Contains("Persentase") Then
                dgvRekapMhs.Columns("Persentase").HeaderText = "Hadir %"
                dgvRekapMhs.Columns("Persentase").FillWeight = 62
                dgvRekapMhs.Columns("Persentase").DefaultCellStyle.Format = "0.0'%'"
                dgvRekapMhs.Columns("Persentase").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            ConfigureMhsColumn("StatusUAS", "Kelayakan UAS", 105, True)
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat rekap mahasiswa: {ex.Message}")
        End Try
    End Sub

    Private Sub ConfigureMhsColumn(name As String, header As String, weight As Single, Optional center As Boolean = False)
        If Not dgvRekapMhs.Columns.Contains(name) Then Return
        dgvRekapMhs.Columns(name).HeaderText = header
        dgvRekapMhs.Columns(name).FillWeight = weight
        If center Then dgvRekapMhs.Columns(name).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Private Sub LoadRekapMataKuliah()
        Try
            _dtRekapMk = _absensiRepo.GetRekapPerMataKuliah()
            dgvRekapMk.DataSource = _dtRekapMk

            If dgvRekapMk.Columns.Contains("KodeMk") Then dgvRekapMk.Columns("KodeMk").HeaderText = "Kode" : dgvRekapMk.Columns("KodeMk").FillWeight = 60
            If dgvRekapMk.Columns.Contains("NamaMk") Then dgvRekapMk.Columns("NamaMk").HeaderText = "Mata Kuliah" : dgvRekapMk.Columns("NamaMk").FillWeight = 145
            If dgvRekapMk.Columns.Contains("DosenPengampu") Then dgvRekapMk.Columns("DosenPengampu").HeaderText = "Dosen Pengampu" : dgvRekapMk.Columns("DosenPengampu").FillWeight = 135
            For Each c As (Col As String, Hdr As String, W As Single) In {("TotalSesi", "Sesi", 46.0F), ("Hadir", "Hadir", 46.0F), ("Izin", "Izin", 42.0F), ("Sakit", "Sakit", 42.0F), ("Alpa", "Alpa", 42.0F)}
                If dgvRekapMk.Columns.Contains(c.Col) Then
                    dgvRekapMk.Columns(c.Col).HeaderText = c.Hdr
                    dgvRekapMk.Columns(c.Col).FillWeight = c.W
                    dgvRekapMk.Columns(c.Col).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                End If
            Next
            If dgvRekapMk.Columns.Contains("Persentase") Then
                dgvRekapMk.Columns("Persentase").HeaderText = "Hadir %"
                dgvRekapMk.Columns("Persentase").FillWeight = 68
                dgvRekapMk.Columns("Persentase").DefaultCellStyle.Format = "0.0'%'"
                dgvRekapMk.Columns("Persentase").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If

            pnlChartMk.Invalidate()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat rekap mata kuliah: {ex.Message}")
        End Try
    End Sub

    Private Sub dgvRekapMhs_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvRekapMhs.Columns(e.ColumnIndex).Name = "StatusUAS" Then
            UiHelper.ApplyStatusBadgeCellStyle(e.CellStyle, Convert.ToString(e.Value))
        End If
    End Sub

    Private Sub pnlChartMk_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.FromArgb(248, 250, 252))

        Using borderPen As New Pen(Color.FromArgb(226, 232, 240))
            g.DrawRectangle(borderPen, 0, 0, pnlChartMk.Width - 1, pnlChartMk.Height - 1)
        End Using

        If _dtRekapMk Is Nothing OrElse _dtRekapMk.Rows.Count = 0 Then Return

        Dim labelWidth As Integer = 220
        Dim rightPad As Integer = 70
        Dim barAreaWidth As Integer = Math.Max(120, pnlChartMk.Width - labelWidth - rightPad - 20)
        Dim maxRows As Integer = Math.Min(6, _dtRekapMk.Rows.Count)
        Dim rowH As Integer = Math.Max(26, (pnlChartMk.Height - 28) \ maxRows)

        ' Garis referensi batas minimal UAS 75%
        Dim refX As Integer = labelWidth + CInt(barAreaWidth * 0.75)
        Using dashPen As New Pen(UiHelper.DangerColor, 1.3F) With {.DashStyle = DashStyle.Dash},
              refFont As New Font("Segoe UI", 7.5F, FontStyle.Bold),
              lblFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              valFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              trackBrush As New SolidBrush(Color.FromArgb(226, 232, 240)),
              textBrush As New SolidBrush(UiHelper.TextPrimaryColor),
              mutedBrush As New SolidBrush(UiHelper.TextMutedColor)

            g.DrawLine(dashPen, refX, 16, refX, pnlChartMk.Height - 10)
            g.DrawString("Batas 75%", refFont, New SolidBrush(UiHelper.DangerColor), refX - 24, 2)

            For i As Integer = 0 To maxRows - 1
                Dim r As DataRow = _dtRekapMk.Rows(i)
                Dim kode As String = Convert.ToString(r("KodeMk"))
                Dim nama As String = Convert.ToString(r("NamaMk"))
                Dim pct As Double = Convert.ToDouble(r("Persentase"))
                Dim sesi As Integer = Convert.ToInt32(r("TotalSesi"))

                Dim y As Integer = 20 + (i * rowH)
                Dim barH As Integer = Math.Min(18, rowH - 8)
                Dim labelText As String = $"{kode} - {nama}"
                If labelText.Length > 28 Then labelText = labelText.Substring(0, 27) & "..."

                g.DrawString(labelText, lblFont, textBrush, 12, y + 1)
                g.FillRectangle(trackBrush, labelWidth, y + 2, barAreaWidth, barH)

                Dim fillW As Integer = CInt(Math.Round((Math.Min(100.0, Math.Max(0.0, pct)) / 100.0) * barAreaWidth))
                Dim barColor As Color = If(sesi = 0, Color.FromArgb(148, 163, 184), If(pct >= 75.0, UiHelper.SuccessColor, If(pct >= 50.0, UiHelper.WarningColor, UiHelper.DangerColor)))
                If fillW > 0 Then
                    Using barBrush As New SolidBrush(barColor)
                        g.FillRectangle(barBrush, labelWidth, y + 2, fillW, barH)
                    End Using
                End If

                Dim pctText As String = If(sesi = 0, "0% (0)", $"{pct:0.0}% ({sesi})")
                g.DrawString(pctText, valFont, If(sesi = 0, mutedBrush, textBrush), labelWidth + barAreaWidth + 8, y + 1)
            Next
        End Using
    End Sub

    Private Sub btnPrintMhs_Click(sender As Object, e As EventArgs)
        Dim subTitle As String = $"Mata Kuliah: {cmbFilterMk.Text} | Prodi: {cmbFilterProdi.Text}"
        ReportHelper.ShowPrintPreview(Me, dgvRekapMhs, "Rekap Kehadiran Mahasiswa & Kelayakan UAS", subTitle)
    End Sub

    Private Sub btnExportCsvMhs_Click(sender As Object, e As EventArgs)
        If dgvRekapMhs.Rows.Count = 0 Then
            UiHelper.ShowWarning("Tidak ada data rekap untuk diekspor.", "Ekspor CSV")
            Return
        End If
        Using sfd As New SaveFileDialog() With {.Filter = "CSV Files (*.csv)|*.csv", .FileName = $"Rekap_Kelayakan_UAS_{DateTime.Now:yyyyMMdd_HHmm}.csv"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            ReportHelper.ExportDataGridViewToCsv(dgvRekapMhs, sfd.FileName)
            DatabaseHelper.LogActivity("Rekap & Laporan", "Ekspor CSV", $"Ekspor rekap mahasiswa ke {sfd.FileName}")
            UiHelper.ShowInfo($"Rekap berhasil diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor CSV Berhasil")
        End Using
    End Sub

    Private Sub btnExportHtmlMhs_Click(sender As Object, e As EventArgs)
        If dgvRekapMhs.Rows.Count = 0 Then
            UiHelper.ShowWarning("Tidak ada data rekap untuk diekspor.", "Ekspor HTML")
            Return
        End If
        Using sfd As New SaveFileDialog() With {.Filter = "HTML Report (*.html)|*.html", .FileName = $"Laporan_Kehadiran_UAS_{DateTime.Now:yyyyMMdd_HHmm}.html"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim subTitle As String = $"Mata Kuliah: {cmbFilterMk.Text} | Prodi: {cmbFilterProdi.Text}"
            ReportHelper.ExportDataGridViewToHtmlReport(dgvRekapMhs, sfd.FileName, "Rekap Kehadiran Mahasiswa & Kelayakan UAS", subTitle)
            DatabaseHelper.LogActivity("Rekap & Laporan", "Ekspor HTML", $"Ekspor laporan HTML ke {sfd.FileName}")
            UiHelper.ShowInfo($"Laporan HTML siap cetak berhasil disimpan:{Environment.NewLine}{sfd.FileName}", "Ekspor Laporan Berhasil")
        End Using
    End Sub

    Private Sub btnPrintMk_Click(sender As Object, e As EventArgs)
        ReportHelper.ShowPrintPreview(Me, dgvRekapMk, "Rekap Statistik Kehadiran Per Mata Kuliah", "Seluruh Mata Kuliah Aktif")
    End Sub

    Private Sub btnExportCsvMk_Click(sender As Object, e As EventArgs)
        If dgvRekapMk.Rows.Count = 0 Then Return
        Using sfd As New SaveFileDialog() With {.Filter = "CSV Files (*.csv)|*.csv", .FileName = $"Rekap_Per_MataKuliah_{DateTime.Now:yyyyMMdd_HHmm}.csv"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            ReportHelper.ExportDataGridViewToCsv(dgvRekapMk, sfd.FileName)
            DatabaseHelper.LogActivity("Rekap & Laporan", "Ekspor CSV", $"Ekspor rekap per MK ke {sfd.FileName}")
            UiHelper.ShowInfo($"Rekap per mata kuliah diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor CSV Berhasil")
        End Using
    End Sub
End Class
