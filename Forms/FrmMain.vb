''' <summary>
''' Form Utama (Main Shell) Sistem Absensi Mahasiswa dengan navigasi multi-form &amp; Dashboard ringkasan.
''' </summary>
Public Class FrmMain
    Private _activeChildForm As Form = Nothing
    Private _currentUserName As String = String.Empty
    Private _currentUserRole As String = String.Empty
    Friend SkipLoginForDemoCapture As Boolean = False

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiHelper.StyleDataGridView(dgvAbsensiTerbaru)

        If SkipLoginForDemoCapture Then
            _currentUserName = "Habil Rizky"
            _currentUserRole = "Admin"
            lblUserInfo.Text = $"Pengguna: {_currentUserName} ({_currentUserRole})"
            ShowDashboard()
            Return
        End If

        If Not PerformLogin() Then
            Me.Close()
            Return
        End If

        ShowDashboard()
    End Sub

    Friend Sub ShowModuleForDemo(moduleKey As String)
        Select Case moduleKey
            Case "dashboard" : ShowDashboard()
            Case "mahasiswa" : OpenChildForm(New FrmMahasiswa(), "Manajemen Data Mahasiswa", btnNavMahasiswa)
            Case "matakuliah" : OpenChildForm(New FrmMataKuliah(), "Manajemen Data Mata Kuliah", btnNavMataKuliah)
            Case "absensi" : OpenChildForm(New FrmAbsensi(), "Pencatatan Absensi & Rekap Kehadiran", btnNavAbsensi)
        End Select
    End Sub

    Private Function PerformLogin() As Boolean
        Using loginForm As New FrmLogin()
            If loginForm.ShowDialog(Me) <> DialogResult.OK Then Return False
            _currentUserName = loginForm.LoggedInNamaLengkap
            _currentUserRole = loginForm.LoggedInRole
            lblUserInfo.Text = $"Pengguna: {_currentUserName} ({_currentUserRole})"
            Return True
        End Using
    End Function

    Private Sub SetActiveNavButton(targetButton As Button)
        For Each btn As Button In {btnNavDashboard, btnNavMahasiswa, btnNavMataKuliah, btnNavAbsensi}
            btn.BackColor = UiHelper.SidebarColor
            btn.ForeColor = Color.FromArgb(203, 213, 225)
            btn.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        Next
        If targetButton IsNot Nothing Then
            targetButton.BackColor = UiHelper.SidebarActiveColor
            targetButton.ForeColor = Color.White
            targetButton.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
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
            lblTotalMhs.Text = summary.TotalMahasiswa.ToString()
            lblTotalMk.Text = summary.TotalMataKuliah.ToString()
            lblTotalHadir.Text = $"{summary.TotalHadir} / {summary.TotalAbsensi}"
            lblPersenHadir.Text = $"{summary.PersentaseHadir:0.0}%"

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
                dgvAbsensiTerbaru.Columns("Status").FillWeight = 65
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
        OpenChildForm(New FrmAbsensi(), "Pencatatan Absensi & Rekap Kehadiran", btnNavAbsensi)
    End Sub

    Private Sub btnRefreshDashboard_Click(sender As Object, e As EventArgs) Handles btnRefreshDashboard.Click
        LoadDashboardData()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If Not UiHelper.ConfirmAction("Apakah Anda yakin ingin logout?", "Konfirmasi Logout") Then Return
        CloseActiveChildForm()
        Me.Hide()
        If PerformLogin() Then
            Me.Show()
            ShowDashboard()
        Else
            Me.Close()
        End If
    End Sub
End Class

