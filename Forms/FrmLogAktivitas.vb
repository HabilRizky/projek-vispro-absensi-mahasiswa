''' <summary>
''' Form Log Aktivitas (Audit Trail) &amp; Utilitas Backup Data Sistem.
''' </summary>
Public Class FrmLogAktivitas
    Inherits Form

    Private ReadOnly _repo As New AuditLogRepository()

    Private pnlTopCard As Panel
    Private txtCari As TextBox
    Private cmbModul As ComboBox
    Private btnRefresh As Button
    Private btnExportCsv As Button
    Private btnBackupDb As Button
    Private lblJumlah As Label

    Private pnlGridCard As Panel
    Private dgvLogs As DataGridView

    Public Sub New()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiHelper.BackgroundColor
        Me.ClientSize = New Size(905, 576)
        Me.Name = "FrmLogAktivitas"
        Me.Text = "Log Aktivitas & Backup Sistem"

        pnlTopCard = New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Top, .Size = New Size(905, 104)}

        Dim lblTitle As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold), .ForeColor = UiHelper.TextPrimaryColor, .Location = New Point(16, 12), .Text = "Rekam Jejak Aktivitas Pengguna (Audit Trail) & Utilitas Backup", .UseMnemonic = False}
        Dim lblSub As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(16, 34), .Text = "Memantau seluruh perubahan data akademik, login, ekspor laporan, serta mencadangkan seluruh tabel database ke folder lokal."}

        Dim lblCari As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(16, 66), .Text = "Cari:"}
        txtCari = New TextBox() With {.Font = New Font("Segoe UI", 9.25F), .Location = New Point(58, 62), .Size = New Size(214, 24), .PlaceholderText = "User, aksi, atau detail..."}

        Dim lblMod As New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Location = New Point(284, 66), .Text = "Modul:"}
        cmbModul = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Location = New Point(342, 62), .Size = New Size(134, 24)}

        btnRefresh = UiHelper.CreateFlatButton("Muat Ulang", Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), 104, 30)
        btnRefresh.Location = New Point(486, 59)

        btnExportCsv = UiHelper.CreateFlatButton("Ekspor Log CSV", UiHelper.SuccessColor, Color.White, 128, 30)
        btnExportCsv.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportCsv.Location = New Point(596, 59)

        btnBackupDb = UiHelper.CreateFlatButton("Backup Data Sistem", UiHelper.PrimaryColor, Color.White, 158, 30)
        btnBackupDb.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBackupDb.Location = New Point(732, 59)

        pnlTopCard.Controls.AddRange({lblTitle, lblSub, lblCari, txtCari, lblMod, cmbModul, btnRefresh, btnExportCsv, btnBackupDb})

        pnlGridCard = New Panel() With {.BackColor = Color.White, .Dock = DockStyle.Fill, .Padding = New Padding(16)}

        Dim pnlInfo As New Panel() With {.Dock = DockStyle.Top, .Height = 28}
        lblJumlah = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .ForeColor = UiHelper.TextMutedColor, .Location = New Point(0, 4), .Text = "Total: 0 log aktivitas"}
        pnlInfo.Controls.Add(lblJumlah)

        dgvLogs = New DataGridView() With {.Dock = DockStyle.Fill, .Name = "dgvLogs"}
        pnlGridCard.Controls.Add(dgvLogs)
        pnlGridCard.Controls.Add(pnlInfo)

        Me.Controls.Add(pnlGridCard)
        Me.Controls.Add(New Panel() With {.Dock = DockStyle.Top, .Height = 10, .BackColor = UiHelper.BackgroundColor})
        Me.Controls.Add(pnlTopCard)

        AddHandler Me.Load, AddressOf FrmLogAktivitas_Load
        AddHandler txtCari.TextChanged, Sub(s, e) LoadData()
        AddHandler cmbModul.SelectedIndexChanged, Sub(s, e) LoadData()
        AddHandler btnRefresh.Click, Sub(s, e)
                                         LoadModules()
                                         LoadData()
                                     End Sub
        AddHandler btnExportCsv.Click, AddressOf btnExportCsv_Click
        AddHandler btnBackupDb.Click, AddressOf btnBackupDb_Click
        AddHandler dgvLogs.CellFormatting, AddressOf dgvLogs_CellFormatting
    End Sub

    Private Sub FrmLogAktivitas_Load(sender As Object, e As EventArgs)
        UiHelper.StyleDataGridView(dgvLogs)
        LoadModules()
        LoadData()
    End Sub

    Private Sub LoadModules()
        Dim prev As String = If(cmbModul.SelectedItem IsNot Nothing, cmbModul.SelectedItem.ToString(), "Semua")
        cmbModul.Items.Clear()
        For Each m As String In _repo.GetDistinctModules()
            cmbModul.Items.Add(m)
        Next
        If cmbModul.Items.Contains(prev) Then
            cmbModul.SelectedItem = prev
        ElseIf cmbModul.Items.Count > 0 Then
            cmbModul.SelectedIndex = 0
        End If
    End Sub

    Private Sub LoadData()
        Try
            Dim modul As String = If(cmbModul.SelectedItem IsNot Nothing, cmbModul.SelectedItem.ToString(), "Semua")
            Dim dt As DataTable = _repo.GetAll(txtCari.Text, modul)
            dgvLogs.DataSource = dt

            If dgvLogs.Columns.Contains("IdLog") Then dgvLogs.Columns("IdLog").Visible = False
            If dgvLogs.Columns.Contains("Waktu") Then dgvLogs.Columns("Waktu").FillWeight = 115
            If dgvLogs.Columns.Contains("Username") Then dgvLogs.Columns("Username").FillWeight = 78
            If dgvLogs.Columns.Contains("Role") Then
                dgvLogs.Columns("Role").FillWeight = 66
                dgvLogs.Columns("Role").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvLogs.Columns.Contains("Modul") Then dgvLogs.Columns("Modul").FillWeight = 95
            If dgvLogs.Columns.Contains("Aksi") Then dgvLogs.Columns("Aksi").FillWeight = 85
            If dgvLogs.Columns.Contains("Detail") Then dgvLogs.Columns("Detail").FillWeight = 220

            lblJumlah.Text = $"Total: {dt.Rows.Count} catatan aktivitas tercatat"
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat log aktivitas: {ex.Message}")
        End Try
    End Sub

    Private Sub dgvLogs_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvLogs.Columns(e.ColumnIndex).Name = "Role" Then
            UiHelper.ApplyStatusBadgeCellStyle(e.CellStyle, Convert.ToString(e.Value))
        End If
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs)
        If dgvLogs.Rows.Count = 0 Then Return
        Using sfd As New SaveFileDialog() With {.Filter = "CSV Files (*.csv)|*.csv", .FileName = $"Audit_Log_Presensiku_{DateTime.Now:yyyyMMdd_HHmm}.csv"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            ReportHelper.ExportDataGridViewToCsv(dgvLogs, sfd.FileName)
            UiHelper.ShowInfo($"Log aktivitas berhasil diekspor ke:{Environment.NewLine}{sfd.FileName}", "Ekspor Log Berhasil")
        End Using
    End Sub

    Private Sub btnBackupDb_Click(sender As Object, e As EventArgs)
        Using fbd As New FolderBrowserDialog() With {.Description = "Pilih folder tujuan penyimpanan Backup Data Sistem PRESENSIKU"}
            If fbd.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim createdFolder As String = String.Empty
                If DatabaseHelper.BackupDatabaseToFolder(fbd.SelectedPath, createdFolder) Then
                    UiHelper.ShowInfo($"Seluruh data sistem berhasil dicadangkan ke:{Environment.NewLine}{createdFolder}", "Backup Berhasil")
                    LoadModules()
                    LoadData()
                End If
            Catch ex As Exception
                UiHelper.ShowError($"Gagal mencadangkan data: {ex.Message}", "Kesalahan Backup")
            End Try
        End Using
    End Sub
End Class
