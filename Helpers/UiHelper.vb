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
    ''' Membungkus form autentikasi (Login / Daftar) menjadi tata letak Split-Screen modern:
    ''' Panel kiri berisi ilustrasi akademik &amp; branding PRESENSIKU yang mengisi layar saat di-maximize,
    ''' sedangkan panel kanan berisi form yang tetap ringkas &amp; proporsional.
    ''' </summary>
    Public Shared Function WrapInSplitAuthLayout(
        frm As Form,
        cardSize As Size,
        heroHeading As String,
        heroSubheading As String,
        Optional rightPaneWidth As Integer = 490
    ) As Panel
        frm.FormBorderStyle = FormBorderStyle.Sizable
        frm.MaximizeBox = True
        frm.MinimizeBox = True
        frm.BackColor = Color.White

        ' Ambil kontrol existing form untuk dipindah ke kartu kanan
        Dim existing As New List(Of Control)()
        For Each c As Control In frm.Controls
            existing.Add(c)
        Next
        frm.Controls.Clear()

        ' Panel Kanan (lebar tetap nyaman, tidak ikut membesar berlebihan saat full-screen)
        Dim pnlRight As New Panel() With {
            .BackColor = Color.White,
            .Dock = DockStyle.Right,
            .Width = rightPaneWidth
        }

        AddHandler pnlRight.Paint, Sub(s, e)
                                       Using sepPen As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                                           e.Graphics.DrawLine(sepPen, 0, 0, 0, pnlRight.Height)
                                       End Using
                                   End Sub

        Dim card As New Panel() With {
            .BackColor = Color.White,
            .Size = cardSize
        }
        For Each c As Control In existing
            card.Controls.Add(c)
        Next
        pnlRight.Controls.Add(card)

        Dim centerCard As Action = Sub()
                                       Dim x As Integer = Math.Max(12, (pnlRight.ClientSize.Width - card.Width) \ 2)
                                       Dim y As Integer = Math.Max(12, (pnlRight.ClientSize.Height - card.Height) \ 2)
                                       card.Location = New Point(x, y)
                                   End Sub
        AddHandler pnlRight.Resize, Sub(s, e) centerCard()

        ' Panel Kiri (Hero Ilustrasi + Branding)
        Dim pnlHero As New Panel() With {
            .BackColor = SidebarColor,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(36, 30, 36, 30)
        }
        Dim heroImage As Image = LoadEmbeddedAuthHeroImage()

        AddHandler pnlHero.Paint, Sub(s, e)
                                      Dim g As Graphics = e.Graphics
                                      g.SmoothingMode = SmoothingMode.AntiAlias
                                      g.InterpolationMode = InterpolationMode.HighQualityBicubic
                                      Dim rect As Rectangle = pnlHero.ClientRectangle
                                      If rect.Width <= 0 OrElse rect.Height <= 0 Then Return

                                      Using bgBrush As New LinearGradientBrush(rect, Color.FromArgb(16, 22, 38), Color.FromArgb(24, 28, 56), 135.0F)
                                          g.FillRectangle(bgBrush, rect)
                                      End Using

                                      ' Efek cahaya geometris halus di sudut
                                      Using glow1 As New SolidBrush(Color.FromArgb(28, 79, 70, 229))
                                          g.FillEllipse(glow1, -80, -80, 320, 320)
                                      End Using
                                      Using glow2 As New SolidBrush(Color.FromArgb(22, 56, 189, 248))
                                          g.FillEllipse(glow2, rect.Width - 220, rect.Height - 220, 300, 300)
                                      End Using

                                      ' Header branding kiri atas
                                      Dim padX As Integer = Math.Max(28, Math.Min(64, rect.Width \ 12))
                                      Dim topY As Integer = Math.Max(26, Math.Min(56, rect.Height \ 14))

                                      Using badgeBrush As New SolidBrush(Color.FromArgb(79, 70, 229)),
                                            badgeFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
                                            titleFont As New Font("Segoe UI", 20.0F, FontStyle.Bold),
                                            subFont As New Font("Segoe UI", 10.0F, FontStyle.Regular),
                                            featFont As New Font("Segoe UI", 9.0F, FontStyle.Bold),
                                            mutedBrush As New SolidBrush(Color.FromArgb(203, 213, 225)),
                                            greenBrush As New SolidBrush(Color.FromArgb(74, 222, 128))

                                          ' Pill badge PRESENSIKU
                                          g.FillRectangle(badgeBrush, padX, topY, 118, 24)
                                          g.DrawString("PRESENSIKU", badgeFont, Brushes.White, padX + 16, topY + 4)

                                          ' Judul & subjudul hero
                                          g.DrawString(heroHeading, titleFont, Brushes.White, padX, topY + 34)
                                          Dim subRect As New RectangleF(padX, topY + 72, Math.Max(200, rect.Width - (padX * 2)), 44)
                                          g.DrawString(heroSubheading, subFont, mutedBrush, subRect)

                                          ' Ilustrasi utama di tengah panel kiri
                                          Dim imgTop As Integer = topY + 124
                                          Dim footerH As Integer = 74
                                          Dim availW As Integer = Math.Max(140, rect.Width - (padX * 2))
                                          Dim availH As Integer = Math.Max(120, rect.Height - imgTop - footerH - 18)

                                          If heroImage IsNot Nothing Then
                                              Dim ratio As Double = Math.Min(availW / CDbl(heroImage.Width), availH / CDbl(heroImage.Height))
                                              Dim drawW As Integer = CInt(Math.Round(heroImage.Width * ratio))
                                              Dim drawH As Integer = CInt(Math.Round(heroImage.Height * ratio))
                                              Dim drawX As Integer = padX + (availW - drawW) \ 2
                                              Dim drawY As Integer = imgTop + (availH - drawH) \ 2
                                              g.DrawImage(heroImage, drawX, drawY, drawW, drawH)
                                          End If

                                          ' Footer poin keunggulan di kiri bawah
                                          Dim footY As Integer = rect.Height - footerH
                                          Dim features As String() = {
                                              "•  Absensi Massal Per Kelas & Anti-Duplikat Harian",
                                              "•  Analitik Grafik & Deteksi Kelayakan UAS (< 75%)",
                                              "•  Sinkron Database Online (Neon/Supabase) & Lokal"
                                          }
                                          For i As Integer = 0 To features.Length - 1
                                              g.DrawString(features(i), featFont, If(i = 0, Brushes.White, If(i = 1, greenBrush, mutedBrush)), padX, footY + (i * 20))
                                          Next
                                      End Using
                                  End Sub
        AddHandler pnlHero.Resize, Sub(s, e) pnlHero.Invalidate()

        frm.Controls.Add(pnlHero)
        frm.Controls.Add(pnlRight)
        centerCard()
        Return card
    End Function

    Private Shared Function LoadEmbeddedAuthHeroImage() As Image
        Try
            Dim asm = Reflection.Assembly.GetExecutingAssembly()
            Dim resName As String = asm.GetManifestResourceNames().FirstOrDefault(Function(n) n.EndsWith("auth_hero.png", StringComparison.OrdinalIgnoreCase))
            If Not String.IsNullOrEmpty(resName) Then
                Using stream = asm.GetManifestResourceStream(resName)
                    If stream IsNot Nothing Then
                        Using tmp As Image = Image.FromStream(stream)
                            Return New Bitmap(tmp)
                        End Using
                    End If
                End Using
            End If
        Catch
        End Try
        Return Nothing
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

