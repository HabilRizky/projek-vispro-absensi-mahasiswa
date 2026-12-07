Imports System.Drawing.Drawing2D

''' <summary>
''' Form Utama (Main Shell) Sistem Absensi Mahasiswa dengan navigasi multi-form, RBAC, Dashboard Analitik, Aksi Cepat, dan Jam Real-Time.
''' </summary>
Public Class FrmMain
    Private _activeChildForm As Form = Nothing
    Private _currentUserName As String = String.Empty
    Private _currentUserRole As String = String.Empty
    Private _lastSummary As DashboardSummary = New DashboardSummary()
    Friend SkipLoginForDemoCapture As Boolean = False

    ' Tombol navigasi baru
    Private btnNavJadwal As Button
    Private btnNavMassal As Button
    Private btnNavRekap As Button
    Private btnNavUsers As Button
    Private btnNavLog As Button
    Private btnUbahPassword As Button
    Private _allNavButtons As Button()

    ' Elemen tambahan Dashboard & Header
    Private pnlAnalyticsStrip As Panel
    Private pnlDistribusiChart As Panel
    Private lblWarningUas As Label
    Private lblClock As Label
    Private _clockTimer As Timer
    Private btnQuickMassal As Button
    Private btnQuickRekap As Button
    Private btnQuickJadwal As Button
    Private btnQuickBackup As Button

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        UiHelper.StyleDataGridView(dgvAbsensiTerbaru)
        InitializeExpandedSidebar()
        InitializeHeaderClock()
        InitializeDashboardAnalytics()

        AddHandler dgvAbsensiTerbaru.CellFormatting, AddressOf dgvAbsensiTerbaru_CellFormatting

        If SkipLoginForDemoCapture Then
            _currentUserName = "Habil Rizky"
            _currentUserRole = "Admin"
            SessionContext.SetSession(1, "admin", _currentUserName, _currentUserRole)
            UpdateUserHeader()
            ApplyRolePermissions()
            ShowDashboard()
            Return
        End If

        If Not PerformLogin() Then
            Me.Close()
            Return
        End If

        ApplyRolePermissions()
        ShowDashboard()
    End Sub

    Private Sub InitializeExpandedSidebar()
        btnNavJadwal = CreateSidebarButton("Jadwal Kuliah")
        btnNavMassal = CreateSidebarButton("Absensi Massal")
        btnNavRekap = CreateSidebarButton("Rekap & Laporan")
        btnNavUsers = CreateSidebarButton("Manajemen Pengguna")
        btnNavLog = CreateSidebarButton("Log & Backup")

        ' Samakan tinggi seluruh tombol navigasi agar pas & proporsional
        For Each b As Button In {btnNavDashboard, btnNavMahasiswa, btnNavMataKuliah, btnNavJadwal, btnNavAbsensi, btnNavMassal, btnNavRekap, btnNavUsers, btnNavLog}
            b.Height = 42
            b.UseMnemonic = False
        Next
        pnlBrand.Height = 78

        btnUbahPassword = New Button() With {
            .BackColor = Color.FromArgb(30, 41, 59),
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Bottom,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(226, 232, 240),
            .Height = 40,
            .Padding = New Padding(22, 0, 0, 0),
            .Text = "Ubah Password",
            .TextAlign = ContentAlignment.MiddleLeft,
            .UseVisualStyleBackColor = False
        }
        btnUbahPassword.FlatAppearance.BorderSize = 0
        btnLogout.Height = 44

        ' Susun ulang kontrol sidebar dalam urutan visual yang pasti
        pnlSidebar.SuspendLayout()
        pnlSidebar.Controls.Clear()

        ' Bottom-docked: terakhir ditambahkan berada paling dekat tepi bawah
        pnlSidebar.Controls.Add(btnUbahPassword)
        pnlSidebar.Controls.Add(btnLogout)

        ' Top-docked: terakhir ditambahkan berada paling atas
        pnlSidebar.Controls.Add(btnNavLog)
        pnlSidebar.Controls.Add(btnNavUsers)
        pnlSidebar.Controls.Add(btnNavRekap)
        pnlSidebar.Controls.Add(btnNavMassal)
        pnlSidebar.Controls.Add(btnNavAbsensi)
        pnlSidebar.Controls.Add(btnNavJadwal)
        pnlSidebar.Controls.Add(btnNavMataKuliah)
        pnlSidebar.Controls.Add(btnNavMahasiswa)
        pnlSidebar.Controls.Add(btnNavDashboard)
        pnlSidebar.Controls.Add(pnlBrand)
        pnlSidebar.ResumeLayout(True)

        _allNavButtons = {btnNavDashboard, btnNavMahasiswa, btnNavMataKuliah, btnNavJadwal, btnNavAbsensi, btnNavMassal, btnNavRekap, btnNavUsers, btnNavLog}

        AddHandler btnNavJadwal.Click, Sub(s, e) OpenJadwalForm()
        AddHandler btnNavMassal.Click, Sub(s, e) OpenMassalForm(0)
        AddHandler btnNavRekap.Click, Sub(s, e) OpenChildForm(New FrmRekapLaporan(), "Rekap, Analitik & Kelayakan UAS", btnNavRekap)
        AddHandler btnNavUsers.Click, Sub(s, e) OpenChildForm(New FrmManajemenUser(), "Manajemen Pengguna & Hak Akses", btnNavUsers)
        AddHandler btnNavLog.Click, Sub(s, e) OpenChildForm(New FrmLogAktivitas(), "Log Aktivitas & Backup Sistem", btnNavLog)
        AddHandler btnUbahPassword.Click, AddressOf btnUbahPassword_Click
    End Sub

    Private Function CreateSidebarButton(text As String) As Button
        Dim btn As New Button() With {
            .BackColor = UiHelper.SidebarColor,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Top,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.75F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(203, 213, 225),
            .Height = 42,
            .Padding = New Padding(22, 0, 0, 0),
            .Text = text,
            .TextAlign = ContentAlignment.MiddleLeft,
            .UseMnemonic = False,
            .UseVisualStyleBackColor = False
        }
        btn.FlatAppearance.BorderSize = 0
        Return btn
    End Function

    Private Sub InitializeHeaderClock()
        lblUserInfo.Location = New Point(lblUserInfo.Location.X, 10)
        lblUserInfo.Height = 24
        lblDbStatus.Location = New Point(lblDbStatus.Location.X, 36)
        lblDbStatus.Height = 20

        lblClock = New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = UiHelper.TextMutedColor,
            .Location = New Point(26, 44),
            .Text = DateTime.Now.ToString("dddd, dd MMM yyyy • HH:mm")
        }
        lblPageTitle.Location = New Point(24, 12)
        pnlHeader.Controls.Add(lblClock)

        _clockTimer = New Timer() With {.Interval = 15000}
        AddHandler _clockTimer.Tick, Sub(s, e)
                                         lblClock.Text = DateTime.Now.ToString("dddd, dd MMM yyyy • HH:mm")
                                     End Sub
        _clockTimer.Start()
    End Sub

    Private Sub InitializeDashboardAnalytics()
        tlpSummaryCards.Height = 104

        pnlAnalyticsStrip = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 126,
            .Padding = New Padding(0, 0, 0, 12)
        }

        Dim tlpAnalytic As New TableLayoutPanel() With {
            .ColumnCount = 2,
            .RowCount = 1,
            .Dock = DockStyle.Fill
        }
        tlpAnalytic.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62.0F))
        tlpAnalytic.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0F))
        tlpAnalytic.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        ' Kartu Kiri: Grafik Distribusi Status + Peringatan UAS
        Dim pnlLeftCard As New Panel() With {
            .BackColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 0, 12, 0),
            .Padding = New Padding(14, 10, 14, 10)
        }
        Dim pnlLeftTop As New Panel() With {.Dock = DockStyle.Top, .Size = New Size(520, 24)}
        Dim lblDistTitle As New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = UiHelper.TextPrimaryColor,
            .Location = New Point(0, 2),
            .Text = "Distribusi Status Kehadiran",
            .UseMnemonic = False
        }
        lblWarningUas = New Label() With {
            .Dock = DockStyle.Right,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = UiHelper.DangerColor,
            .Padding = New Padding(0, 3, 2, 0),
            .Text = "Peringatan UAS (<75%): 0 mhs",
            .TextAlign = ContentAlignment.MiddleRight
        }
        pnlLeftTop.Controls.AddRange({lblDistTitle, lblWarningUas})

        pnlDistribusiChart = New Panel() With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        AddHandler pnlDistribusiChart.Paint, AddressOf pnlDistribusiChart_Paint
        AddHandler pnlDistribusiChart.Resize, Sub(s, e) pnlDistribusiChart.Invalidate()

        pnlLeftCard.Controls.Add(pnlDistribusiChart)
        pnlLeftCard.Controls.Add(pnlLeftTop)

        ' Kartu Kanan: Aksi Cepat 2x2
        Dim pnlRightCard As New Panel() With {
            .BackColor = Color.White,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0),
            .Padding = New Padding(14, 10, 14, 10)
        }
        Dim lblQuickTitle As New Label() With {
            .AutoSize = True,
            .Dock = DockStyle.Top,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = UiHelper.TextPrimaryColor,
            .Text = "Aksi Cepat"
        }
        Dim tlpQuick As New TableLayoutPanel() With {
            .ColumnCount = 2,
            .RowCount = 2,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(0, 6, 0, 0)
        }
        tlpQuick.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpQuick.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpQuick.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpQuick.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        btnQuickMassal = CreateQuickButton("Absensi Massal", UiHelper.PrimaryColor)
        btnQuickRekap = CreateQuickButton("Rekap & Cetak", UiHelper.SuccessColor)
        btnQuickJadwal = CreateQuickButton("Jadwal Kuliah", UiHelper.InfoColor)
        btnQuickBackup = CreateQuickButton("Log & Backup", UiHelper.SidebarColor)

        tlpQuick.Controls.Add(btnQuickMassal, 0, 0)
        tlpQuick.Controls.Add(btnQuickRekap, 1, 0)
        tlpQuick.Controls.Add(btnQuickJadwal, 0, 1)
        tlpQuick.Controls.Add(btnQuickBackup, 1, 1)

        pnlRightCard.Controls.Add(tlpQuick)
        pnlRightCard.Controls.Add(lblQuickTitle)

        tlpAnalytic.Controls.Add(pnlLeftCard, 0, 0)
        tlpAnalytic.Controls.Add(pnlRightCard, 1, 0)
        pnlAnalyticsStrip.Controls.Add(tlpAnalytic)

        ' Masukkan pnlAnalyticsStrip tepat di antara tlpSummaryCards dan pnlGridContainer
        pnlDashboard.SuspendLayout()
        pnlDashboard.Controls.Clear()
        pnlDashboard.Controls.Add(pnlGridContainer)
        pnlDashboard.Controls.Add(pnlAnalyticsStrip)
        pnlDashboard.Controls.Add(tlpSummaryCards)
        pnlDashboard.ResumeLayout(True)

        AddHandler btnQuickMassal.Click, Sub(s, e) OpenMassalForm(0)
        AddHandler btnQuickRekap.Click, Sub(s, e) OpenChildForm(New FrmRekapLaporan(), "Rekap, Analitik & Kelayakan UAS", btnNavRekap)
        AddHandler btnQuickJadwal.Click, Sub(s, e) OpenJadwalForm()
        AddHandler btnQuickBackup.Click, Sub(s, e) OpenChildForm(New FrmLogAktivitas(), "Log Aktivitas & Backup Sistem", btnNavLog)
    End Sub

    Private Function CreateQuickButton(text As String, backColor As Color) As Button
        Dim b As New Button() With {
            .Text = text,
            .BackColor = backColor,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 0, 6, 4),
            .UseMnemonic = False,
            .UseVisualStyleBackColor = False
        }
        b.FlatAppearance.BorderSize = 0
        Return b
    End Function

    Private Sub pnlDistribusiChart_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        Dim w As Integer = Math.Max(80, pnlDistribusiChart.Width - 4)
        Dim barY As Integer = 8
        Dim barH As Integer = 22
        Dim total As Integer = Math.Max(0, _lastSummary.TotalAbsensi)

        Using trackBrush As New SolidBrush(Color.FromArgb(226, 232, 240))
            g.FillRectangle(trackBrush, 0, barY, w, barH)
        End Using

        Dim segments As (Label As String, Count As Integer, Color As Color)() = {
            ("Hadir", _lastSummary.TotalHadir, UiHelper.SuccessColor),
            ("Izin", _lastSummary.TotalIzin, UiHelper.InfoColor),
            ("Sakit", _lastSummary.TotalSakit, UiHelper.WarningColor),
            ("Alpa", _lastSummary.TotalAlpa, UiHelper.DangerColor)
        }

        If total > 0 Then
            Dim curX As Integer = 0
            For idx As Integer = 0 To segments.Length - 1
                Dim seg = segments(idx)
                If seg.Count <= 0 Then Continue For
                Dim segW As Integer = If(idx = segments.Length - 1, w - curX, CInt(Math.Round((seg.Count / CDbl(total)) * w)))
                If segW > 0 Then
                    Using b As New SolidBrush(seg.Color)
                        g.FillRectangle(b, curX, barY, Math.Min(segW, w - curX), barH)
                    End Using
                    curX += segW
                End If
            Next
        End If

        ' Legenda rapi di bawah batang
        Dim legY As Integer = barY + barH + 10
        Dim colW As Integer = Math.Max(85, w \ 4)
        Using legFont As New Font("Segoe UI", 8.25F, FontStyle.Bold),
              textBrush As New SolidBrush(UiHelper.TextPrimaryColor)
            For i As Integer = 0 To segments.Length - 1
                Dim seg = segments(i)
                Dim lx As Integer = i * colW
                Using dotBrush As New SolidBrush(seg.Color)
                    g.FillRectangle(dotBrush, lx, legY + 3, 10, 10)
                End Using
                Dim pct As Double = If(total > 0, Math.Round((seg.Count * 100.0) / total, 0), 0)
                g.DrawString($"{seg.Label}: {seg.Count} ({pct:0}%)", legFont, textBrush, lx + 14, legY)
            Next
        End Using
    End Sub

    Private Sub ApplyRolePermissions()
        Dim isAdmin As Boolean = SessionContext.IsAdmin
        Dim canManage As Boolean = SessionContext.CanManageMasterData

        btnNavMahasiswa.Visible = canManage
        btnNavMataKuliah.Visible = canManage
        btnNavMassal.Visible = canManage
        btnNavUsers.Visible = isAdmin
        btnNavLog.Visible = canManage

        btnQuickMassal.Enabled = canManage
        btnQuickBackup.Enabled = canManage
    End Sub

    Private Sub UpdateUserHeader()
        lblUserInfo.Text = $"Pengguna: {_currentUserName} ({_currentUserRole})"
    End Sub

    Friend Sub ShowModuleForDemo(moduleKey As String)
        Select Case moduleKey
            Case "dashboard" : ShowDashboard()
            Case "mahasiswa" : OpenChildForm(New FrmMahasiswa(), "Manajemen Data Mahasiswa", btnNavMahasiswa)
            Case "matakuliah" : OpenChildForm(New FrmMataKuliah(), "Manajemen Data Mata Kuliah", btnNavMataKuliah)
            Case "jadwal" : OpenJadwalForm()
            Case "absensi" : OpenAbsensiForm()
            Case "massal" : OpenMassalForm(0)
            Case "rekap" : OpenChildForm(New FrmRekapLaporan(), "Rekap, Analitik & Kelayakan UAS", btnNavRekap)
            Case "users" : OpenChildForm(New FrmManajemenUser(), "Manajemen Pengguna & Hak Akses", btnNavUsers)
            Case "log" : OpenChildForm(New FrmLogAktivitas(), "Log Aktivitas & Backup Sistem", btnNavLog)
        End Select
    End Sub

    Private Sub OpenJadwalForm()
        Dim frm As New FrmJadwalKuliah()
        AddHandler frm.OpenAbsensiMassalRequested, Sub(idMk) OpenMassalForm(idMk)
        OpenChildForm(frm, "Jadwal Perkuliahan & Deteksi Bentrok", btnNavJadwal)
    End Sub

    Private Sub OpenAbsensiForm()
        Dim frm As New FrmAbsensi()
        AddHandler frm.OpenAbsensiMassalRequested, Sub() OpenMassalForm(0)
        OpenChildForm(frm, "Pencatatan Absensi & Rekap Kehadiran", btnNavAbsensi)
    End Sub

    Private Sub OpenMassalForm(idMk As Integer)
        OpenChildForm(New FrmAbsensiMassal(idMk), "Absensi Massal Per Kelas", btnNavMassal)
    End Sub

    Private Function PerformLogin() As Boolean
        Using loginForm As New FrmLogin()
            If loginForm.ShowDialog(Me) <> DialogResult.OK Then Return False
            _currentUserName = loginForm.LoggedInNamaLengkap
            _currentUserRole = loginForm.LoggedInRole
            UpdateUserHeader()
            Return True
        End Using
    End Function

    Private Sub SetActiveNavButton(targetButton As Button)
        If _allNavButtons Is Nothing Then Return
        For Each btn As Button In _allNavButtons
            btn.BackColor = UiHelper.SidebarColor
            btn.ForeColor = Color.FromArgb(203, 213, 225)
            btn.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular)
        Next
        If targetButton IsNot Nothing Then
            targetButton.BackColor = UiHelper.SidebarActiveColor
            targetButton.ForeColor = Color.White
            targetButton.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        End If
    End Sub

    Private Sub CloseActiveChildForm()
        If _activeChildForm IsNot Nothing Then
            _activeChildForm.Close()
            _activeChildForm.Dispose()
            _activeChildForm = Nothing
        End If
    End Sub

    Private Sub ShowDashboard()
        CloseActiveChildForm()
        SetActiveNavButton(btnNavDashboard)
        lblPageTitle.Text = "Dashboard Kehadiran"
        pnlDashboard.Visible = True
        pnlDashboard.BringToFront()
        LoadDashboardData()
    End Sub

    Public Sub OpenChildForm(childForm As Form, pageTitle As String, navButton As Button)
        If childForm Is Nothing Then Return
        CloseActiveChildForm()
        SetActiveNavButton(navButton)
        lblPageTitle.Text = pageTitle
        pnlDashboard.Visible = False

        _activeChildForm = childForm
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        pnlContent.Controls.Add(childForm)
        childForm.BringToFront()
        childForm.Show()
    End Sub

    Private Sub LoadDashboardData()
        Try
            Dim summary As DashboardSummary = DatabaseHelper.GetDashboardSummary()
            _lastSummary = summary
            lblTotalMhs.Text = summary.TotalMahasiswa.ToString()
            lblTotalMk.Text = summary.TotalMataKuliah.ToString()
            lblTotalHadir.Text = $"{summary.TotalHadir} / {summary.TotalAbsensi}"
            lblPersenHadir.Text = $"{summary.PersentaseHadir:0.0}%"

            If summary.JumlahPeringatanUas > 0 Then
                lblWarningUas.Text = $"Peringatan UAS (<75%): {summary.JumlahPeringatanUas} mhs"
                lblWarningUas.ForeColor = UiHelper.DangerColor
            Else
                lblWarningUas.Text = "Semua mahasiswa memenuhi UAS (>=75%)"
                lblWarningUas.ForeColor = UiHelper.SuccessColor
            End If
            pnlDistribusiChart.Invalidate()

            dgvAbsensiTerbaru.DataSource = DatabaseHelper.GetRecentAttendance(15)
            If dgvAbsensiTerbaru.Columns.Contains("Tanggal") Then
                dgvAbsensiTerbaru.Columns("Tanggal").DefaultCellStyle.Format = "dd/MM/yyyy"
                dgvAbsensiTerbaru.Columns("Tanggal").FillWeight = 85
            End If
            If dgvAbsensiTerbaru.Columns.Contains("Pertemuan") Then
                dgvAbsensiTerbaru.Columns("Pertemuan").HeaderText = "Ptm"
                dgvAbsensiTerbaru.Columns("Pertemuan").FillWeight = 55
                dgvAbsensiTerbaru.Columns("Pertemuan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If
            If dgvAbsensiTerbaru.Columns.Contains("NIM") Then dgvAbsensiTerbaru.Columns("NIM").FillWeight = 85
            If dgvAbsensiTerbaru.Columns.Contains("Mahasiswa") Then dgvAbsensiTerbaru.Columns("Mahasiswa").FillWeight = 115
            If dgvAbsensiTerbaru.Columns.Contains("Kode MK") Then dgvAbsensiTerbaru.Columns("Kode MK").FillWeight = 62
            If dgvAbsensiTerbaru.Columns.Contains("Mata Kuliah") Then dgvAbsensiTerbaru.Columns("Mata Kuliah").FillWeight = 135
            If dgvAbsensiTerbaru.Columns.Contains("Status") Then
                dgvAbsensiTerbaru.Columns("Status").FillWeight = 68
                dgvAbsensiTerbaru.Columns("Status").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If

            lblDbStatus.Text = $"DB: {DatabaseHelper.ActiveEngineLabel} (Terhubung)"
            lblDbStatus.ForeColor = UiHelper.SuccessColor
        Catch ex As Exception
            lblDbStatus.Text = "DB: Terputus"
            lblDbStatus.ForeColor = UiHelper.DangerColor
            UiHelper.ShowWarning($"Gagal memuat dashboard: {ex.Message}")
        End Try
    End Sub

    Private Sub dgvAbsensiTerbaru_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvAbsensiTerbaru.Columns(e.ColumnIndex).Name = "Status" Then
            UiHelper.ApplyStatusBadgeCellStyle(e.CellStyle, Convert.ToString(e.Value))
        End If
    End Sub

    Private Sub FrmMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F5 AndAlso pnlDashboard.Visible Then
            LoadDashboardData()
            e.Handled = True
        ElseIf e.Control Then
            Select Case e.KeyCode
                Case Keys.D1 : ShowDashboard() : e.Handled = True
                Case Keys.D2 : If btnNavMahasiswa.Visible Then OpenChildForm(New FrmMahasiswa(), "Manajemen Data Mahasiswa", btnNavMahasiswa) : e.Handled = True
                Case Keys.D3 : If btnNavMataKuliah.Visible Then OpenChildForm(New FrmMataKuliah(), "Manajemen Data Mata Kuliah", btnNavMataKuliah) : e.Handled = True
                Case Keys.D4 : OpenJadwalForm() : e.Handled = True
                Case Keys.D5 : OpenAbsensiForm() : e.Handled = True
                Case Keys.D6 : If btnNavMassal.Visible Then OpenMassalForm(0) : e.Handled = True
                Case Keys.D7 : OpenChildForm(New FrmRekapLaporan(), "Rekap, Analitik & Kelayakan UAS", btnNavRekap) : e.Handled = True
            End Select
        End If
    End Sub

    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        ShowDashboard()
    End Sub

    Private Sub btnNavMahasiswa_Click(sender As Object, e As EventArgs) Handles btnNavMahasiswa.Click
        OpenChildForm(New FrmMahasiswa(), "Manajemen Data Mahasiswa", btnNavMahasiswa)
    End Sub

    Private Sub btnNavMataKuliah_Click(sender As Object, e As EventArgs) Handles btnNavMataKuliah.Click
        OpenChildForm(New FrmMataKuliah(), "Manajemen Data Mata Kuliah", btnNavMataKuliah)
    End Sub

    Private Sub btnNavAbsensi_Click(sender As Object, e As EventArgs) Handles btnNavAbsensi.Click
        OpenAbsensiForm()
    End Sub

    Private Sub btnRefreshDashboard_Click(sender As Object, e As EventArgs) Handles btnRefreshDashboard.Click
        LoadDashboardData()
    End Sub

    Private Sub btnUbahPassword_Click(sender As Object, e As EventArgs)
        Using dlg As New FrmUbahPassword()
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If Not UiHelper.ConfirmAction("Apakah Anda yakin ingin logout?", "Konfirmasi Logout") Then Return
        DatabaseHelper.LogActivity("Autentikasi", "Logout", $"Pengguna '{SessionContext.Username}' keluar dari sistem.")
        SessionContext.Clear()
        CloseActiveChildForm()
        Me.Hide()
        If PerformLogin() Then
            ApplyRolePermissions()
            Me.Show()
            ShowDashboard()
        Else
            Me.Close()
        End If
    End Sub

    Private Sub FrmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _clockTimer IsNot Nothing Then
            _clockTimer.Stop()
            _clockTimer.Dispose()
        End If
    End Sub
End Class
