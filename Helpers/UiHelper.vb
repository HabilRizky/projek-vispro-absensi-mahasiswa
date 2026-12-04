''' <summary>
''' Utilitas tampilan, palet warna akademik modern, styling DataGridView, dan MessageBox standar.
''' </summary>
Public NotInheritable Class UiHelper
    Private Sub New()
    End Sub

    Public Shared ReadOnly PrimaryColor As Color = Color.FromArgb(79, 70, 229)        ' Indigo utama (#4F46E5)
    Public Shared ReadOnly SidebarColor As Color = Color.FromArgb(15, 23, 42)         ' Slate navy (#0F172A)
    Public Shared ReadOnly SidebarActiveColor As Color = Color.FromArgb(79, 70, 229)  ' Indigo aktif
    Public Shared ReadOnly BackgroundColor As Color = Color.FromArgb(241, 245, 249)   ' Abu terang (#F1F5F9)
    Public Shared ReadOnly SuccessColor As Color = Color.FromArgb(22, 163, 74)        ' Hijau Hadir
    Public Shared ReadOnly InfoColor As Color = Color.FromArgb(37, 99, 235)           ' Biru Izin
    Public Shared ReadOnly WarningColor As Color = Color.FromArgb(217, 119, 6)        ' Amber Sakit
    Public Shared ReadOnly DangerColor As Color = Color.FromArgb(220, 38, 38)         ' Merah Alpa
    Public Shared ReadOnly TextPrimaryColor As Color = Color.FromArgb(15, 23, 42)
    Public Shared ReadOnly TextMutedColor As Color = Color.FromArgb(100, 116, 139)
    Public Shared ReadOnly BadgeFont As New Font("Segoe UI", 9.0F, FontStyle.Bold)

    Public Shared Sub ApplyStatusBadgeCellStyle(cellStyle As DataGridViewCellStyle, statusText As String)
        If cellStyle Is Nothing Then Return
        Select Case statusText
            Case "Hadir", "Memenuhi UAS", "Mahasiswa"
                cellStyle.BackColor = Color.FromArgb(220, 252, 231)
                cellStyle.ForeColor = Color.FromArgb(21, 128, 61)
                cellStyle.Font = BadgeFont
            Case "Izin", "Dosen"
                cellStyle.BackColor = Color.FromArgb(219, 234, 254)
                cellStyle.ForeColor = Color.FromArgb(30, 64, 175)
                cellStyle.Font = BadgeFont
            Case "Sakit", "Belum Ada Data"
                cellStyle.BackColor = Color.FromArgb(254, 243, 199)
                cellStyle.ForeColor = Color.FromArgb(180, 83, 9)
                cellStyle.Font = BadgeFont
            Case "Alpa", "Peringatan (<75%)"
                cellStyle.BackColor = Color.FromArgb(254, 226, 226)
                cellStyle.ForeColor = Color.FromArgb(185, 28, 28)
                cellStyle.Font = BadgeFont
            Case "Admin"
                cellStyle.BackColor = Color.FromArgb(237, 233, 254)
                cellStyle.ForeColor = Color.FromArgb(109, 40, 217)
                cellStyle.Font = BadgeFont
        End Select
    End Sub

    Public Shared Function CreateFlatButton(text As String, backColor As Color, foreColor As Color, width As Integer, Optional height As Integer = 32) As Button
        Dim btn As New Button() With {
            .Text = text,
            .BackColor = backColor,
            .ForeColor = foreColor,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand,
            .Size = New Size(width, height),
            .UseMnemonic = False,
            .UseVisualStyleBackColor = False
        }
        btn.FlatAppearance.BorderSize = 0
        Return btn
    End Function

    Public Shared Sub ShowInfo(message As String, Optional title As String = "Informasi")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Shared Sub ShowWarning(message As String, Optional title As String = "Peringatan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Shared Sub ShowError(message As String, Optional title As String = "Kesalahan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Shared Function ConfirmDelete(itemDescription As String) As Boolean
        Dim result As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus {itemDescription}?" & Environment.NewLine &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2)
        Return result = DialogResult.Yes
    End Function

    Public Shared Function ConfirmAction(message As String, Optional title As String = "Konfirmasi") As Boolean
        Dim result As DialogResult = MessageBox.Show(
            message,
            title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)
        Return result = DialogResult.Yes
    End Function

    Public Shared Sub StyleDataGridView(dgv As DataGridView)
        If dgv Is Nothing Then Return

        dgv.BorderStyle = BorderStyle.None
        dgv.BackgroundColor = Color.White
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.FromArgb(226, 232, 240)
        dgv.EnableHeadersVisualStyles = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.RowHeadersVisible = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.RowTemplate.Height = 34

        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersHeight = 38
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarColor
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 8, 0)

        dgv.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        dgv.DefaultCellStyle.ForeColor = TextPrimaryColor
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255)
        dgv.DefaultCellStyle.SelectionForeColor = TextPrimaryColor
        dgv.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)

        AddHandler dgv.CellFormatting, Sub(s, e)
                                           If e.Value Is Nothing OrElse IsDBNull(e.Value) Then Return
                                           Dim fmt As String = dgv.Columns(e.ColumnIndex).DefaultCellStyle.Format
                                           If String.Equals(fmt, "dd/MM/yyyy", StringComparison.OrdinalIgnoreCase) Then
                                               If TypeOf e.Value Is String Then
                                                   Dim parsed As DateTime
                                                   If DateTime.TryParse(DirectCast(e.Value, String), parsed) Then
                                                       e.Value = parsed.ToString("dd/MM/yyyy")
                                                       e.FormattingApplied = True
                                                   End If
                                               ElseIf TypeOf e.Value Is DateOnly Then
                                                   e.Value = DirectCast(e.Value, DateOnly).ToString("dd/MM/yyyy")
                                                   e.FormattingApplied = True
                                               End If
                                           End If
                                       End Sub
    End Sub
End Class

