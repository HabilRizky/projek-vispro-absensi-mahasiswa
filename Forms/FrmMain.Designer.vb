<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMain
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnNavPesanan = New System.Windows.Forms.Button()
        Me.btnNavLayanan = New System.Windows.Forms.Button()
        Me.btnNavPelanggan = New System.Windows.Forms.Button()
        Me.btnNavDashboard = New System.Windows.Forms.Button()
        Me.pnlBrand = New System.Windows.Forms.Panel()
        Me.lblBrandSub = New System.Windows.Forms.Label()
        Me.lblBrandTitle = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDbStatus = New System.Windows.Forms.Label()
        Me.lblUserInfo = New System.Windows.Forms.Label()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlDashboard = New System.Windows.Forms.Panel()
        Me.pnlGridContainer = New System.Windows.Forms.Panel()
        Me.dgvPesananTerbaru = New System.Windows.Forms.DataGridView()
        Me.pnlGridHeader = New System.Windows.Forms.Panel()
        Me.btnRefreshDashboard = New System.Windows.Forms.Button()
        Me.lblRecentTitle = New System.Windows.Forms.Label()
        Me.tlpSummaryCards = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlCardPelanggan = New System.Windows.Forms.Panel()
        Me.lblTotalPelanggan = New System.Windows.Forms.Label()
        Me.lblCapPelanggan = New System.Windows.Forms.Label()
        Me.pnlAccentPelanggan = New System.Windows.Forms.Panel()
        Me.pnlCardAktif = New System.Windows.Forms.Panel()
        Me.lblPesananAktif = New System.Windows.Forms.Label()
        Me.lblCapAktif = New System.Windows.Forms.Label()
        Me.pnlAccentAktif = New System.Windows.Forms.Panel()
        Me.pnlCardSelesai = New System.Windows.Forms.Panel()
        Me.lblPesananSelesai = New System.Windows.Forms.Label()
        Me.lblCapSelesai = New System.Windows.Forms.Label()
        Me.pnlAccentSelesai = New System.Windows.Forms.Panel()
        Me.pnlCardPendapatan = New System.Windows.Forms.Panel()
        Me.lblTotalPendapatan = New System.Windows.Forms.Label()
        Me.lblCapPendapatan = New System.Windows.Forms.Label()
        Me.pnlAccentPendapatan = New System.Windows.Forms.Panel()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlBrand.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.pnlDashboard.SuspendLayout()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvPesananTerbaru, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridHeader.SuspendLayout()
        Me.tlpSummaryCards.SuspendLayout()
        Me.pnlCardPelanggan.SuspendLayout()
        Me.pnlCardAktif.SuspendLayout()
        Me.pnlCardSelesai.SuspendLayout()
        Me.pnlCardPendapatan.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnNavPesanan)
        Me.pnlSidebar.Controls.Add(Me.btnNavLayanan)
        Me.pnlSidebar.Controls.Add(Me.btnNavPelanggan)
        Me.pnlSidebar.Controls.Add(Me.btnNavDashboard)
        Me.pnlSidebar.Controls.Add(Me.pnlBrand)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(235, 680)
        Me.pnlSidebar.TabIndex = 0
        '
        'pnlBrand
        '
        Me.pnlBrand.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.pnlBrand.Controls.Add(Me.lblBrandSub)
        Me.pnlBrand.Controls.Add(Me.lblBrandTitle)
        Me.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBrand.Location = New System.Drawing.Point(0, 0)
        Me.pnlBrand.Name = "pnlBrand"
        Me.pnlBrand.Size = New System.Drawing.Size(235, 84)
        Me.pnlBrand.TabIndex = 0
        '
        'lblBrandTitle
        '
        Me.lblBrandTitle.AutoSize = True
        Me.lblBrandTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrandTitle.ForeColor = System.Drawing.Color.White
        Me.lblBrandTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblBrandTitle.Name = "lblBrandTitle"
        Me.lblBrandTitle.Size = New System.Drawing.Size(142, 25)
        Me.lblBrandTitle.TabIndex = 0
        Me.lblBrandTitle.Text = "LAUNDRY PRO"
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = True
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblBrandSub.Location = New System.Drawing.Point(21, 46)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New System.Drawing.Size(156, 15)
        Me.lblBrandSub.TabIndex = 1
        Me.lblBrandSub.Text = "Sistem Manajemen Laundry"
        '
        'btnNavDashboard
        '
        Me.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavDashboard.FlatAppearance.BorderSize = 0
        Me.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavDashboard.ForeColor = System.Drawing.Color.White
        Me.btnNavDashboard.Location = New System.Drawing.Point(0, 84)
        Me.btnNavDashboard.Name = "btnNavDashboard"
        Me.btnNavDashboard.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavDashboard.Size = New System.Drawing.Size(235, 48)
        Me.btnNavDashboard.TabIndex = 1
        Me.btnNavDashboard.Text = "Dashboard"
        Me.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavDashboard.UseVisualStyleBackColor = False
        '
        'btnNavPelanggan
        '
        Me.btnNavPelanggan.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnNavPelanggan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavPelanggan.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavPelanggan.FlatAppearance.BorderSize = 0
        Me.btnNavPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavPelanggan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnNavPelanggan.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnNavPelanggan.Location = New System.Drawing.Point(0, 132)
        Me.btnNavPelanggan.Name = "btnNavPelanggan"
        Me.btnNavPelanggan.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavPelanggan.Size = New System.Drawing.Size(235, 48)
        Me.btnNavPelanggan.TabIndex = 2
        Me.btnNavPelanggan.Text = "Data Pelanggan"
        Me.btnNavPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavPelanggan.UseVisualStyleBackColor = False
        '
        'btnNavLayanan
        '
        Me.btnNavLayanan.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnNavLayanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavLayanan.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavLayanan.FlatAppearance.BorderSize = 0
        Me.btnNavLayanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavLayanan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnNavLayanan.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnNavLayanan.Location = New System.Drawing.Point(0, 180)
        Me.btnNavLayanan.Name = "btnNavLayanan"
        Me.btnNavLayanan.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavLayanan.Size = New System.Drawing.Size(235, 48)
        Me.btnNavLayanan.TabIndex = 3
        Me.btnNavLayanan.Text = "Data Layanan"
        Me.btnNavLayanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavLayanan.UseVisualStyleBackColor = False
        '
        'btnNavPesanan
        '
        Me.btnNavPesanan.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnNavPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavPesanan.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavPesanan.FlatAppearance.BorderSize = 0
        Me.btnNavPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnNavPesanan.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnNavPesanan.Location = New System.Drawing.Point(0, 228)
        Me.btnNavPesanan.Name = "btnNavPesanan"
        Me.btnNavPesanan.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavPesanan.Size = New System.Drawing.Size(235, 48)
        Me.btnNavPesanan.TabIndex = 4
        Me.btnNavPesanan.Text = "Transaksi Pesanan"
        Me.btnNavPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavPesanan.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(153, 27, 27)
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(0, 632)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnLogout.Size = New System.Drawing.Size(235, 48)
        Me.btnLogout.TabIndex = 5
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.lblDbStatus)
        Me.pnlHeader.Controls.Add(Me.lblUserInfo)
        Me.pnlHeader.Controls.Add(Me.lblPageTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(235, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(945, 64)
        Me.pnlHeader.TabIndex = 1
        '
        'lblPageTitle
        '
        Me.lblPageTitle.AutoSize = True
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPageTitle.Location = New System.Drawing.Point(24, 19)
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Size = New System.Drawing.Size(198, 25)
        Me.lblPageTitle.TabIndex = 0
        Me.lblPageTitle.Text = "Dashboard Ringkasan"
        '
        'lblUserInfo
        '
        Me.lblUserInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUserInfo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblUserInfo.Location = New System.Drawing.Point(580, 12)
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Size = New System.Drawing.Size(340, 20)
        Me.lblUserInfo.TabIndex = 1
        Me.lblUserInfo.Text = "Petugas: -"
        Me.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblDbStatus
        '
        Me.lblDbStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDbStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.lblDbStatus.Location = New System.Drawing.Point(580, 34)
        Me.lblDbStatus.Name = "lblDbStatus"
        Me.lblDbStatus.Size = New System.Drawing.Size(340, 18)
        Me.lblDbStatus.TabIndex = 2
        Me.lblDbStatus.Text = "SQL Server LocalDB: Terhubung"
        Me.lblDbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.pnlContent.Controls.Add(Me.pnlDashboard)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(235, 64)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlContent.Size = New System.Drawing.Size(945, 616)
        Me.pnlContent.TabIndex = 2
        '
        'pnlDashboard
        '
        Me.pnlDashboard.Controls.Add(Me.pnlGridContainer)
        Me.pnlDashboard.Controls.Add(Me.tlpSummaryCards)
        Me.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDashboard.Location = New System.Drawing.Point(20, 20)
        Me.pnlDashboard.Name = "pnlDashboard"
        Me.pnlDashboard.Size = New System.Drawing.Size(905, 576)
        Me.pnlDashboard.TabIndex = 0
        '
        'tlpSummaryCards
        '
        Me.tlpSummaryCards.ColumnCount = 4
        Me.tlpSummaryCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpSummaryCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpSummaryCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpSummaryCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardPelanggan, 0, 0)
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardAktif, 1, 0)
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardSelesai, 2, 0)
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardPendapatan, 3, 0)
        Me.tlpSummaryCards.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpSummaryCards.Location = New System.Drawing.Point(0, 0)
        Me.tlpSummaryCards.Name = "tlpSummaryCards"
        Me.tlpSummaryCards.RowCount = 1
        Me.tlpSummaryCards.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpSummaryCards.Size = New System.Drawing.Size(905, 118)
        Me.tlpSummaryCards.TabIndex = 0
        '
        'pnlCardPelanggan
        '
        Me.pnlCardPelanggan.BackColor = System.Drawing.Color.White
        Me.pnlCardPelanggan.Controls.Add(Me.lblTotalPelanggan)
        Me.pnlCardPelanggan.Controls.Add(Me.lblCapPelanggan)
        Me.pnlCardPelanggan.Controls.Add(Me.pnlAccentPelanggan)
        Me.pnlCardPelanggan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardPelanggan.Location = New System.Drawing.Point(0, 0)
        Me.pnlCardPelanggan.Margin = New System.Windows.Forms.Padding(0, 0, 12, 12)
        Me.pnlCardPelanggan.Name = "pnlCardPelanggan"
        Me.pnlCardPelanggan.Size = New System.Drawing.Size(214, 106)
        Me.pnlCardPelanggan.TabIndex = 0
        '
        'pnlAccentPelanggan
        '
        Me.pnlAccentPelanggan.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.pnlAccentPelanggan.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentPelanggan.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentPelanggan.Name = "pnlAccentPelanggan"
        Me.pnlAccentPelanggan.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentPelanggan.TabIndex = 0
        '
        'lblCapPelanggan
        '
        Me.lblCapPelanggan.AutoSize = True
        Me.lblCapPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapPelanggan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapPelanggan.Location = New System.Drawing.Point(20, 18)
        Me.lblCapPelanggan.Name = "lblCapPelanggan"
        Me.lblCapPelanggan.Size = New System.Drawing.Size(111, 15)
        Me.lblCapPelanggan.TabIndex = 1
        Me.lblCapPelanggan.Text = "TOTAL PELANGGAN"
        '
        'lblTotalPelanggan
        '
        Me.lblTotalPelanggan.AutoSize = True
        Me.lblTotalPelanggan.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPelanggan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTotalPelanggan.Location = New System.Drawing.Point(18, 44)
        Me.lblTotalPelanggan.Name = "lblTotalPelanggan"
        Me.lblTotalPelanggan.Size = New System.Drawing.Size(34, 40)
        Me.lblTotalPelanggan.TabIndex = 2
        Me.lblTotalPelanggan.Text = "0"
        '
        'pnlCardAktif
        '
        Me.pnlCardAktif.BackColor = System.Drawing.Color.White
        Me.pnlCardAktif.Controls.Add(Me.lblPesananAktif)
        Me.pnlCardAktif.Controls.Add(Me.lblCapAktif)
        Me.pnlCardAktif.Controls.Add(Me.pnlAccentAktif)
        Me.pnlCardAktif.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardAktif.Location = New System.Drawing.Point(226, 0)
        Me.pnlCardAktif.Margin = New System.Windows.Forms.Padding(0, 0, 12, 12)
        Me.pnlCardAktif.Name = "pnlCardAktif"
        Me.pnlCardAktif.Size = New System.Drawing.Size(214, 106)
        Me.pnlCardAktif.TabIndex = 1
        '
        'pnlAccentAktif
        '
        Me.pnlAccentAktif.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.pnlAccentAktif.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentAktif.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentAktif.Name = "pnlAccentAktif"
        Me.pnlAccentAktif.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentAktif.TabIndex = 0
        '
        'lblCapAktif
        '
        Me.lblCapAktif.AutoSize = True
        Me.lblCapAktif.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapAktif.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapAktif.Location = New System.Drawing.Point(20, 18)
        Me.lblCapAktif.Name = "lblCapAktif"
        Me.lblCapAktif.Size = New System.Drawing.Size(102, 15)
        Me.lblCapAktif.TabIndex = 1
        Me.lblCapAktif.Text = "PESANAN AKTIF"
        '
        'lblPesananAktif
        '
        Me.lblPesananAktif.AutoSize = True
        Me.lblPesananAktif.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblPesananAktif.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPesananAktif.Location = New System.Drawing.Point(18, 44)
        Me.lblPesananAktif.Name = "lblPesananAktif"
        Me.lblPesananAktif.Size = New System.Drawing.Size(34, 40)
        Me.lblPesananAktif.TabIndex = 2
        Me.lblPesananAktif.Text = "0"
        '
        'pnlCardSelesai
        '
        Me.pnlCardSelesai.BackColor = System.Drawing.Color.White
        Me.pnlCardSelesai.Controls.Add(Me.lblPesananSelesai)
        Me.pnlCardSelesai.Controls.Add(Me.lblCapSelesai)
        Me.pnlCardSelesai.Controls.Add(Me.pnlAccentSelesai)
        Me.pnlCardSelesai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardSelesai.Location = New System.Drawing.Point(452, 0)
        Me.pnlCardSelesai.Margin = New System.Windows.Forms.Padding(0, 0, 12, 12)
        Me.pnlCardSelesai.Name = "pnlCardSelesai"
        Me.pnlCardSelesai.Size = New System.Drawing.Size(214, 106)
        Me.pnlCardSelesai.TabIndex = 2
        '
        'pnlAccentSelesai
        '
        Me.pnlAccentSelesai.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.pnlAccentSelesai.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentSelesai.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentSelesai.Name = "pnlAccentSelesai"
        Me.pnlAccentSelesai.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentSelesai.TabIndex = 0
        '
        'lblCapSelesai
        '
        Me.lblCapSelesai.AutoSize = True
        Me.lblCapSelesai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapSelesai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapSelesai.Location = New System.Drawing.Point(20, 18)
        Me.lblCapSelesai.Name = "lblCapSelesai"
        Me.lblCapSelesai.Size = New System.Drawing.Size(113, 15)
        Me.lblCapSelesai.TabIndex = 1
        Me.lblCapSelesai.Text = "PESANAN SELESAI"
        '
        'lblPesananSelesai
        '
        Me.lblPesananSelesai.AutoSize = True
        Me.lblPesananSelesai.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblPesananSelesai.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPesananSelesai.Location = New System.Drawing.Point(18, 44)
        Me.lblPesananSelesai.Name = "lblPesananSelesai"
        Me.lblPesananSelesai.Size = New System.Drawing.Size(34, 40)
        Me.lblPesananSelesai.TabIndex = 2
        Me.lblPesananSelesai.Text = "0"
        '
        'pnlCardPendapatan
        '
        Me.pnlCardPendapatan.BackColor = System.Drawing.Color.White
        Me.pnlCardPendapatan.Controls.Add(Me.lblTotalPendapatan)
        Me.pnlCardPendapatan.Controls.Add(Me.lblCapPendapatan)
        Me.pnlCardPendapatan.Controls.Add(Me.pnlAccentPendapatan)
        Me.pnlCardPendapatan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardPendapatan.Location = New System.Drawing.Point(678, 0)
        Me.pnlCardPendapatan.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.pnlCardPendapatan.Name = "pnlCardPendapatan"
        Me.pnlCardPendapatan.Size = New System.Drawing.Size(227, 106)
        Me.pnlCardPendapatan.TabIndex = 3
        '
        'pnlAccentPendapatan
        '
        Me.pnlAccentPendapatan.BackColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.pnlAccentPendapatan.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentPendapatan.Location = New System.Drawing.Point(0, 0)
        Me.pnlAccentPendapatan.Name = "pnlAccentPendapatan"
        Me.pnlAccentPendapatan.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentPendapatan.TabIndex = 0
        '
        'lblCapPendapatan
        '
        Me.lblCapPendapatan.AutoSize = True
        Me.lblCapPendapatan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapPendapatan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapPendapatan.Location = New System.Drawing.Point(20, 18)
        Me.lblCapPendapatan.Name = "lblCapPendapatan"
        Me.lblCapPendapatan.Size = New System.Drawing.Size(124, 15)
        Me.lblCapPendapatan.TabIndex = 1
        Me.lblCapPendapatan.Text = "TOTAL PENDAPATAN"
        '
        'lblTotalPendapatan
        '
        Me.lblTotalPendapatan.AutoSize = True
        Me.lblTotalPendapatan.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPendapatan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTotalPendapatan.Location = New System.Drawing.Point(18, 48)
        Me.lblTotalPendapatan.Name = "lblTotalPendapatan"
        Me.lblTotalPendapatan.Size = New System.Drawing.Size(60, 30)
        Me.lblTotalPendapatan.TabIndex = 2
        Me.lblTotalPendapatan.Text = "Rp 0"
        '
        'pnlGridContainer
        '
        Me.pnlGridContainer.BackColor = System.Drawing.Color.White
        Me.pnlGridContainer.Controls.Add(Me.dgvPesananTerbaru)
        Me.pnlGridContainer.Controls.Add(Me.pnlGridHeader)
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Location = New System.Drawing.Point(0, 118)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlGridContainer.Size = New System.Drawing.Size(905, 458)
        Me.pnlGridContainer.TabIndex = 1
        '
        'pnlGridHeader
        '
        Me.pnlGridHeader.Controls.Add(Me.btnRefreshDashboard)
        Me.pnlGridHeader.Controls.Add(Me.lblRecentTitle)
        Me.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGridHeader.Location = New System.Drawing.Point(16, 16)
        Me.pnlGridHeader.Name = "pnlGridHeader"
        Me.pnlGridHeader.Size = New System.Drawing.Size(873, 44)
        Me.pnlGridHeader.TabIndex = 0
        '
        'lblRecentTitle
        '
        Me.lblRecentTitle.AutoSize = True
        Me.lblRecentTitle.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblRecentTitle.Location = New System.Drawing.Point(0, 8)
        Me.lblRecentTitle.Name = "lblRecentTitle"
        Me.lblRecentTitle.Size = New System.Drawing.Size(218, 21)
        Me.lblRecentTitle.TabIndex = 0
        Me.lblRecentTitle.Text = "Daftar Pesanan Terbaru"
        '
        'btnRefreshDashboard
        '
        Me.btnRefreshDashboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefreshDashboard.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.btnRefreshDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshDashboard.FlatAppearance.BorderSize = 0
        Me.btnRefreshDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshDashboard.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshDashboard.ForeColor = System.Drawing.Color.White
        Me.btnRefreshDashboard.Location = New System.Drawing.Point(745, 4)
        Me.btnRefreshDashboard.Name = "btnRefreshDashboard"
        Me.btnRefreshDashboard.Size = New System.Drawing.Size(128, 32)
        Me.btnRefreshDashboard.TabIndex = 1
        Me.btnRefreshDashboard.Text = "Muat Ulang"
        Me.btnRefreshDashboard.UseVisualStyleBackColor = False
        '
        'dgvPesananTerbaru
        '
        Me.dgvPesananTerbaru.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPesananTerbaru.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPesananTerbaru.Location = New System.Drawing.Point(16, 60)
        Me.dgvPesananTerbaru.Name = "dgvPesananTerbaru"
        Me.dgvPesananTerbaru.Size = New System.Drawing.Size(873, 382)
        Me.dgvPesananTerbaru.TabIndex = 1
        '
        'FrmMain
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 680)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.MinimumSize = New System.Drawing.Size(960, 600)
        Me.Name = "FrmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistem Manajemen Laundry"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlBrand.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlContent.ResumeLayout(False)
        Me.pnlDashboard.ResumeLayout(False)
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvPesananTerbaru, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridHeader.ResumeLayout(False)
        Me.pnlGridHeader.PerformLayout()
        Me.tlpSummaryCards.ResumeLayout(False)
        Me.pnlCardPelanggan.ResumeLayout(False)
        Me.pnlCardPelanggan.PerformLayout()
        Me.pnlCardAktif.ResumeLayout(False)
        Me.pnlCardAktif.PerformLayout()
        Me.pnlCardSelesai.ResumeLayout(False)
        Me.pnlCardSelesai.PerformLayout()
        Me.pnlCardPendapatan.ResumeLayout(False)
        Me.pnlCardPendapatan.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents lblBrandTitle As Label
    Friend WithEvents lblBrandSub As Label
    Friend WithEvents btnNavDashboard As Button
    Friend WithEvents btnNavPelanggan As Button
    Friend WithEvents btnNavLayanan As Button
    Friend WithEvents btnNavPesanan As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblUserInfo As Label
    Friend WithEvents lblDbStatus As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlDashboard As Panel
    Friend WithEvents tlpSummaryCards As TableLayoutPanel
    Friend WithEvents pnlCardPelanggan As Panel
    Friend WithEvents pnlAccentPelanggan As Panel
    Friend WithEvents lblCapPelanggan As Label
    Friend WithEvents lblTotalPelanggan As Label
    Friend WithEvents pnlCardAktif As Panel
    Friend WithEvents pnlAccentAktif As Panel
    Friend WithEvents lblCapAktif As Label
    Friend WithEvents lblPesananAktif As Label
    Friend WithEvents pnlCardSelesai As Panel
    Friend WithEvents pnlAccentSelesai As Panel
    Friend WithEvents lblCapSelesai As Label
    Friend WithEvents lblPesananSelesai As Label
    Friend WithEvents pnlCardPendapatan As Panel
    Friend WithEvents pnlAccentPendapatan As Panel
    Friend WithEvents lblCapPendapatan As Label
    Friend WithEvents lblTotalPendapatan As Label
    Friend WithEvents pnlGridContainer As Panel
    Friend WithEvents pnlGridHeader As Panel
    Friend WithEvents lblRecentTitle As Label
    Friend WithEvents btnRefreshDashboard As Button
    Friend WithEvents dgvPesananTerbaru As DataGridView
End Class
