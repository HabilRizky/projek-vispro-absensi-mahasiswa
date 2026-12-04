Imports System.Drawing.Drawing2D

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

    ''' <summary>
    ''' Menambahkan tombol ikon mata (Show/Hide Password) berbasis vektor GDI+ tepat di sisi kanan TextBox password.
    ''' </summary>
    Public Shared Function AttachPasswordEyeToggle(targetTextBox As TextBox) As Button
        If targetTextBox Is Nothing OrElse targetTextBox.Parent Is Nothing Then Return Nothing

        Const btnWidth As Integer = 34
        targetTextBox.Width = Math.Max(80, targetTextBox.Width - btnWidth + 1)

        Dim btnEye As New Button() With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .Cursor = Cursors.Hand,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(targetTextBox.Right - 1, targetTextBox.Top),
            .Size = New Size(btnWidth, targetTextBox.Height),
            .TabStop = False,
            .Text = String.Empty,
            .UseVisualStyleBackColor = False
        }
        btnEye.FlatAppearance.BorderSize = 1
        btnEye.FlatAppearance.BorderColor = Color.FromArgb(180, 190, 204)
        btnEye.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255)

        Dim tip As New ToolTip()
        tip.SetToolTip(btnEye, "Tampilkan / Sembunyikan Password")

        AddHandler btnEye.Click, Sub(s, e)
                                     targetTextBox.UseSystemPasswordChar = Not targetTextBox.UseSystemPasswordChar
                                     btnEye.Invalidate()
                                     targetTextBox.Focus()
                                     targetTextBox.SelectionStart = targetTextBox.TextLength
                                 End Sub

        AddHandler btnEye.Paint, Sub(s, e)
                                     Dim g As Graphics = e.Graphics
                                     g.SmoothingMode = SmoothingMode.AntiAlias
                                     Dim isShown As Boolean = Not targetTextBox.UseSystemPasswordChar
                                     Dim iconColor As Color = If(isShown, PrimaryColor, Color.FromArgb(71, 85, 105))

                                     Dim cx As Single = btnEye.Width / 2.0F
                                     Dim cy As Single = btnEye.Height / 2.0F

                                     Using p As New Pen(iconColor, 1.7F), b As New SolidBrush(iconColor)
                                         ' Kontur kelopak mata (atas & bawah)
                                         Using path As New GraphicsPath()
                                             path.AddBezier(cx - 9.0F, cy, cx - 4.5F, cy - 6.2F, cx + 4.5F, cy - 6.2F, cx + 9.0F, cy)
                                             path.AddBezier(cx + 9.0F, cy, cx + 4.5F, cy + 6.2F, cx - 4.5F, cy + 6.2F, cx - 9.0F, cy)
                                             g.DrawPath(p, path)
                                         End Using
                                         ' Pupil mata
                                         g.FillEllipse(b, cx - 2.6F, cy - 2.6F, 5.2F, 5.2F)

                                         ' Garis coret diagonal ketika password sedang ditampilkan (klik untuk sembunyikan)
                                         If isShown Then
                                             Using slashPen As New Pen(iconColor, 1.8F)
                                                 g.DrawLine(slashPen, cx - 7.5F, cy + 6.0F, cx + 7.5F, cy - 6.0F)
                                             End Using
                                         End If
                                     End Using
                                 End Sub

        targetTextBox.Parent.Controls.Add(btnEye)
        btnEye.BringToFront()
        Return btnEye
    End Function

    ''' <summary>
    ''' Membungkus seluruh kontrol form ke dalam kartu putih terpusat agar tampil rapi saat di-resize atau di-maximize (full size).
    ''' </summary>
    Public Shared Function WrapInCenteredAuthCard(frm As Form, cardSize As Size) As Panel
        frm.FormBorderStyle = FormBorderStyle.Sizable
        frm.MaximizeBox = True
        frm.MinimizeBox = True
        frm.BackColor = BackgroundColor

        Dim card As New Panel() With {
            .BackColor = Color.White,
            .Size = cardSize
        }

        AddHandler card.Paint, Sub(s, e)
                                   Using borderPen As New Pen(Color.FromArgb(203, 213, 225), 1.0F)
                                       e.Graphics.DrawRectangle(borderPen, 0, 0, card.Width - 1, card.Height - 1)
                                   End Using
                               End Sub

        Dim existing As New List(Of Control)()
        For Each c As Control In frm.Controls
            existing.Add(c)
        Next
        frm.Controls.Clear()
        For Each c As Control In existing
            card.Controls.Add(c)
        Next
        frm.Controls.Add(card)

        Dim centerCard As Action = Sub()
                                       Dim x As Integer = Math.Max(0, (frm.ClientSize.Width - card.Width) \ 2)
                                       Dim y As Integer = Math.Max(0, (frm.ClientSize.Height - card.Height) \ 2)
                                       card.Location = New Point(x, y)
                                   End Sub

        AddHandler frm.Resize, Sub(s, e) centerCard()
        centerCard()
        Return card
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

