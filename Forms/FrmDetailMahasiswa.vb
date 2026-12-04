''' <summary>
''' Dialog Detail Profil &amp; Riwayat Kehadiran Lengkap Satu Mahasiswa.
''' </summary>
Public Class FrmDetailMahasiswa
    Inherits Form

    Private ReadOnly _absensiRepo As New AbsensiRepository()
    Private ReadOnly _mhs As Mahasiswa

    Private lblValTotal As Label
    Private lblValHadir As Label
    Private lblValPersen As Label
    Private lblValUas As Label
    Private dgvRiwayat As DataGridView

    Public Sub New(mhs As Mahasiswa)
        _mhs = mhs
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiHelper.BackgroundColor
        Me.ClientSize = New Size(780, 515)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = $"Riwayat Kehadiran — {_mhs.Nama} ({_mhs.Nim})"

        ' Header profil
        Dim pnlProfile As New Panel() With {.BackColor = UiHelper.SidebarColor, .Dock = DockStyle.Top, .Height = 82, .Padding = New Padding(20, 14, 20, 12)}
        Dim lblNama As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(20, 14), .Text = $"{_mhs.Nama}  ({_mhs.Nim})"}
        Dim lblInfo As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F), .ForeColor = Color.FromArgb(203, 213, 225), .Location = New Point(20, 46), .Text = $"Prodi: {_mhs.ProgramStudi}  •  Angkatan: {_mhs.Angkatan}  •  Email: {If(String.IsNullOrWhiteSpace(_mhs.Email), "-", _mhs.Email)}  •  HP: {If(String.IsNullOrWhiteSpace(_mhs.NoHp), "-", _mhs.NoHp)}"}
        pnlProfile.Controls.AddRange({lblNama, lblInfo})

        ' KPI Strip
        Dim tlp As New TableLayoutPanel() With {.ColumnCount = 4, .RowCount = 1, .Dock = DockStyle.Top, .Height = 82, .Padding = New Padding(14, 12, 14, 4)}
        For i As Integer = 0 To 3
            tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlp.Controls.Add(CreateCard("TOTAL PERTEMUAN", UiHelper.PrimaryColor, lblValTotal, New Padding(0, 0, 8, 6)), 0, 0)
        tlp.Controls.Add(CreateCard("HADIR / TIDAK HADIR", UiHelper.SuccessColor, lblValHadir, New Padding(0, 0, 8, 6)), 1, 0)
        tlp.Controls.Add(CreateCard("PERSENTASE HADIR", UiHelper.InfoColor, lblValPersen, New Padding(0, 0, 8, 6)), 2, 0)
        tlp.Controls.Add(CreateCard("KELAYAKAN UAS", UiHelper.WarningColor, lblValUas, New Padding(0, 0, 0, 6)), 3, 0)

        ' Grid Container
        Dim pnlGrid As New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Fill, .Padding = New Padding(14)}
        dgvRiwayat = New DataGridView() With {.Dock = DockStyle.Fill}
        pnlGrid.Controls.Add(dgvRiwayat)

        ' Footer Actions
        Dim pnlFooter As New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Bottom, .Height = 48}
        Dim btnCetak As Button = UiHelper.CreateFlatButton("Cetak Riwayat", UiHelper.PrimaryColor, Color.White, 128, 32)
        btnCetak.Location = New Point(14, 8)
        Dim btnTutup As Button = UiHelper.CreateFlatButton("Tutup", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), 96, 32)
        btnTutup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnTutup.Location = New Point(670, 8)
        pnlFooter.Controls.AddRange({btnCetak, btnTutup})

        Me.Controls.Add(pnlGrid)
        Me.Controls.Add(pnlFooter)
        Me.Controls.Add(tlp)
        Me.Controls.Add(pnlProfile)

        AddHandler Me.Load, AddressOf FrmDetailMahasiswa_Load
        AddHandler btnCetak.Click, Sub(s, e) ReportHelper.ShowPrintPreview(Me, dgvRiwayat, $"Kartu Riwayat Absensi — {_mhs.Nama}", $"NIM: {_mhs.Nim} | Prodi: {_mhs.ProgramStudi} | Angkatan: {_mhs.Angkatan}")
        AddHandler btnTutup.Click, Sub(s, e) Me.Close()
        AddHandler dgvRiwayat.CellFormatting, AddressOf dgvRiwayat_CellFormatting
    End Sub

    Private Function CreateCard(cap As String, acc As Color, ByRef lblVal As Label, margin As Padding) As Panel
        Dim p As New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Fill, .Margin = margin}
        Dim bar As New Panel() With {.BackColor = acc, .Dock = DockStyle.Left, .Width = 5}
        Dim lCap As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 7.75F, FontStyle.Bold), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(13, 8), .Text = cap}
        lblVal = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(12, 26), .Text = "-"}
        p.Controls.AddRange({lblVal, lCap, bar})
        Return p
    End Function

    Private Sub FrmDetailMahasiswa_Load(sender As Object, e As EventArgs)
        UiHelper.StyleDataGridView(dgvRiwayat)
        Dim dt As DataTable = _absensiRepo.GetRiwayatMahasiswa(_mhs.IdMahasiswa)
        dgvRiwayat.DataSource = dt

        If dgvRiwayat.Columns.Contains("Tanggal") Then dgvRiwayat.Columns("Tanggal").DefaultCellStyle.Format = "dd/MM/yyyy" : dgvRiwayat.Columns("Tanggal").FillWeight = 85
        If dgvRiwayat.Columns.Contains("PertemuanKe") Then dgvRiwayat.Columns("PertemuanKe").HeaderText = "Ptm" : dgvRiwayat.Columns("PertemuanKe").FillWeight = 45 : dgvRiwayat.Columns("PertemuanKe").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        If dgvRiwayat.Columns.Contains("KodeMk") Then dgvRiwayat.Columns("KodeMk").HeaderText = "Kode" : dgvRiwayat.Columns("KodeMk").FillWeight = 62
        If dgvRiwayat.Columns.Contains("NamaMk") Then dgvRiwayat.Columns("NamaMk").HeaderText = "Mata Kuliah" : dgvRiwayat.Columns("NamaMk").FillWeight = 150
        If dgvRiwayat.Columns.Contains("StatusKehadiran") Then dgvRiwayat.Columns("StatusKehadiran").HeaderText = "Status" : dgvRiwayat.Columns("StatusKehadiran").FillWeight = 68 : dgvRiwayat.Columns("StatusKehadiran").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        If dgvRiwayat.Columns.Contains("Keterangan") Then dgvRiwayat.Columns("Keterangan").FillWeight = 140

        Dim total As Integer = dt.Rows.Count
        Dim hadir As Integer = 0
        For Each r As DataRow In dt.Rows
            If Convert.ToString(r("StatusKehadiran")) = "Hadir" Then hadir += 1
        Next
        Dim pct As Double = If(total > 0, Math.Round((hadir * 100.0) / total, 1), 0.0)

        lblValTotal.Text = $"{total} sesi"
        lblValHadir.Text = $"{hadir} / {total - hadir}"
        lblValPersen.Text = $"{pct:0.0}%"
        If total = 0 Then
            lblValUas.Text = "Belum Ada"
            lblValUas.ForeColor = UiHelper.WarningColor
        ElseIf pct >= 75.0 Then
            lblValUas.Text = "Memenuhi"
            lblValUas.ForeColor = UiHelper.SuccessColor
        Else
            lblValUas.Text = "Peringatan"
            lblValUas.ForeColor = UiHelper.DangerColor
        End If
    End Sub

    Private Sub dgvRiwayat_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvRiwayat.Columns(e.ColumnIndex).Name = "StatusKehadiran" Then
            UiHelper.ApplyStatusBadgeCellStyle(e.CellStyle, Convert.ToString(e.Value))
        End If
    End Sub
End Class

