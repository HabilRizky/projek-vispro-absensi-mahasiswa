Imports System.Reflection

''' <summary>
''' Form Utama (Main Shell) dengan Sidebar Navigasi dan Dashboard Ringkasan.
''' Mendukung pemuatan modul child form (FrmPelanggan, FrmLayanan, FrmPesanan) secara dinamis.
''' </summary>
Public Class FrmMain
    Private _activeChildForm As Form = Nothing
    Private _activeNavButton As Button = Nothing
    Private _currentUserName As String = String.Empty
    Private _currentUserRole As String = String.Empty

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiHelper.StyleDataGridView(dgvPesananTerbaru)

        If Not PerformLogin() Then
            Me.Close()
            Return
        End If

        ShowDashboard()
    End Sub

    Private Function PerformLogin() As Boolean
        Using loginForm As New FrmLogin()
            If loginForm.ShowDialog(Me) <> DialogResult.OK Then
                Return False
            End If

            _currentUserName = loginForm.LoggedInNamaLengkap
            _currentUserRole = loginForm.LoggedInRole
            lblUserInfo.Text = $"Petugas: {_currentUserName} ({_currentUserRole})"
            Return True
        End Using
    End Function

    Private Sub SetActiveNavButton(targetButton As Button)
        Dim navButtons As Button() = {btnNavDashboard, btnNavPelanggan, btnNavLayanan, btnNavPesanan}
        For Each btn As Button In navButtons
            btn.BackColor = UiHelper.SidebarColor
            btn.ForeColor = Color.FromArgb(203, 213, 225)
            btn.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        Next

        If targetButton IsNot Nothing Then
            targetButton.BackColor = UiHelper.SidebarActiveColor
            targetButton.ForeColor = Color.White
            targetButton.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            _activeNavButton = targetButton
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
        lblPageTitle.Text = "Dashboard Ringkasan"
        pnlDashboard.Visible = True
        pnlDashboard.BringToFront()
        LoadDashboardData()
    End Sub

    ''' <summary>
    ''' Membuka form modul anak di dalam area konten utama (pnlContent).
    ''' </summary>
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

    ''' <summary>
    ''' Memuat form modul anggota berdasarkan nama kelas (FrmPelanggan, FrmLayanan, FrmPesanan).
    ''' Otomatis aktif setelah masing-masing anggota menyelesaikan modulnya tanpa konflik di FrmMain.
    ''' </summary>
    Private Sub OpenModuleByClassName(className As String, pageTitle As String, navButton As Button, ownerName As String, branchName As String)
        Dim currentAssembly As Assembly = Assembly.GetExecutingAssembly()
        Dim fullTypeName As String = $"{Me.GetType().Namespace}.{className}"
        Dim formType As Type = currentAssembly.GetType(fullTypeName, throwOnError:=False, ignoreCase:=True)

        If formType Is Nothing OrElse Not GetType(Form).IsAssignableFrom(formType) Then
            UiHelper.ShowInfo(
                $"Modul {pageTitle} ({className}) belum digabungkan ke branch ini." & Environment.NewLine &
                $"Penanggung jawab: {ownerName} (branch: {branchName}).",
                "Modul Dalam Pengembangan")
            Return
        End If

        Try
            Dim childInstance As Form = DirectCast(Activator.CreateInstance(formType), Form)
            OpenChildForm(childInstance, pageTitle, navButton)
        Catch ex As Exception
            UiHelper.ShowError($"Gagal membuka modul {pageTitle}: {ex.Message}", "Kesalahan Modul")
        End Try
    End Sub

    Private Sub LoadDashboardData()
        Try
            Dim summary As DashboardSummary = DatabaseHelper.GetDashboardSummary()
            lblTotalPelanggan.Text = summary.TotalPelanggan.ToString()
            lblPesananAktif.Text = summary.PesananAktif.ToString()
            lblPesananSelesai.Text = summary.PesananSelesai.ToString()
            lblTotalPendapatan.Text = UiHelper.FormatRupiah(summary.TotalPendapatan)

            Dim recentOrders As DataTable = DatabaseHelper.GetRecentOrders(15)
            dgvPesananTerbaru.DataSource = recentOrders

            If dgvPesananTerbaru.Columns.Contains("Total Harga") Then
                dgvPesananTerbaru.Columns("Total Harga").DefaultCellStyle.Format = "Rp #,##0"
                dgvPesananTerbaru.Columns("Total Harga").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If dgvPesananTerbaru.Columns.Contains("Tgl Masuk") Then
                dgvPesananTerbaru.Columns("Tgl Masuk").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
            If dgvPesananTerbaru.Columns.Contains("Estimasi Selesai") Then
                dgvPesananTerbaru.Columns("Estimasi Selesai").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If

            lblDbStatus.Text = "SQL Server LocalDB: Terhubung"
            lblDbStatus.ForeColor = UiHelper.SuccessColor
        Catch ex As Exception
            lblDbStatus.Text = "SQL Server LocalDB: Terputus"
            lblDbStatus.ForeColor = UiHelper.DangerColor
            UiHelper.ShowWarning(
                $"Gagal memuat ringkasan dashboard dari database LocalDB.{Environment.NewLine}Detail: {ex.Message}",
                "Peringatan Dashboard")
        End Try
    End Sub

    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        ShowDashboard()
    End Sub

    Private Sub btnNavPelanggan_Click(sender As Object, e As EventArgs) Handles btnNavPelanggan.Click
        OpenModuleByClassName("FrmPelanggan", "Manajemen Data Pelanggan", btnNavPelanggan, "Annisa", "feature/annisa-pelanggan")
    End Sub

    Private Sub btnNavLayanan_Click(sender As Object, e As EventArgs) Handles btnNavLayanan.Click
        OpenModuleByClassName("FrmLayanan", "Manajemen Layanan Laundry", btnNavLayanan, "Sultan", "feature/sultan-layanan")
    End Sub

    Private Sub btnNavPesanan_Click(sender As Object, e As EventArgs) Handles btnNavPesanan.Click
        OpenModuleByClassName("FrmPesanan", "Transaksi Pesanan & Status Pengerjaan", btnNavPesanan, "Tiwy", "feature/tiwy-pesanan-status")
    End Sub

    Private Sub btnRefreshDashboard_Click(sender As Object, e As EventArgs) Handles btnRefreshDashboard.Click
        LoadDashboardData()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If Not UiHelper.ConfirmAction("Apakah Anda yakin ingin logout dari sesi ini?", "Konfirmasi Logout") Then
            Return
        End If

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
