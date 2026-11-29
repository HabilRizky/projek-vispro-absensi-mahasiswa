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
        Me.btnNavAbsensi = New System.Windows.Forms.Button()
        Me.btnNavMataKuliah = New System.Windows.Forms.Button()
        Me.btnNavMahasiswa = New System.Windows.Forms.Button()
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
        Me.dgvAbsensiTerbaru = New System.Windows.Forms.DataGridView()
        Me.pnlGridHeader = New System.Windows.Forms.Panel()
        Me.btnRefreshDashboard = New System.Windows.Forms.Button()
        Me.lblRecentTitle = New System.Windows.Forms.Label()
        Me.tlpSummaryCards = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlCardMhs = New System.Windows.Forms.Panel()
        Me.lblTotalMhs = New System.Windows.Forms.Label()
        Me.lblCapMhs = New System.Windows.Forms.Label()
        Me.pnlAccentMhs = New System.Windows.Forms.Panel()
        Me.pnlCardMk = New System.Windows.Forms.Panel()
        Me.lblTotalMk = New System.Windows.Forms.Label()
        Me.lblCapMk = New System.Windows.Forms.Label()
        Me.pnlAccentMk = New System.Windows.Forms.Panel()
        Me.pnlCardHadir = New System.Windows.Forms.Panel()
        Me.lblTotalHadir = New System.Windows.Forms.Label()
        Me.lblCapHadir = New System.Windows.Forms.Label()
        Me.pnlAccentHadir = New System.Windows.Forms.Panel()
        Me.pnlCardPersen = New System.Windows.Forms.Panel()
        Me.lblPersenHadir = New System.Windows.Forms.Label()
        Me.lblCapPersen = New System.Windows.Forms.Label()
        Me.pnlAccentPersen = New System.Windows.Forms.Panel()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlBrand.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.pnlDashboard.SuspendLayout()
        Me.pnlGridContainer.SuspendLayout()
        CType(Me.dgvAbsensiTerbaru, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridHeader.SuspendLayout()
        Me.tlpSummaryCards.SuspendLayout()
        Me.pnlCardMhs.SuspendLayout()
        Me.pnlCardMk.SuspendLayout()
        Me.pnlCardHadir.SuspendLayout()
        Me.pnlCardPersen.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnNavAbsensi)
        Me.pnlSidebar.Controls.Add(Me.btnNavMataKuliah)
        Me.pnlSidebar.Controls.Add(Me.btnNavMahasiswa)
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
        Me.lblBrandTitle.Text = "PRESENSIKU"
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
        Me.lblBrandSub.Text = "Sistem Absensi Mahasiswa"
        '
        'btnNavDashboard
        '
        Me.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(79, 70, 229)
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
        'btnNavMahasiswa
        '
        Me.btnNavMahasiswa.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnNavMahasiswa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavMahasiswa.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavMahasiswa.FlatAppearance.BorderSize = 0
        Me.btnNavMahasiswa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavMahasiswa.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnNavMahasiswa.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnNavMahasiswa.Location = New System.Drawing.Point(0, 132)
        Me.btnNavMahasiswa.Name = "btnNavMahasiswa"
        Me.btnNavMahasiswa.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavMahasiswa.Size = New System.Drawing.Size(235, 48)
        Me.btnNavMahasiswa.TabIndex = 2
        Me.btnNavMahasiswa.Text = "Data Mahasiswa"
        Me.btnNavMahasiswa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavMahasiswa.UseVisualStyleBackColor = False
        '
        'btnNavMataKuliah
        '
        Me.btnNavMataKuliah.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnNavMataKuliah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavMataKuliah.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavMataKuliah.FlatAppearance.BorderSize = 0
        Me.btnNavMataKuliah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavMataKuliah.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnNavMataKuliah.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnNavMataKuliah.Location = New System.Drawing.Point(0, 180)
        Me.btnNavMataKuliah.Name = "btnNavMataKuliah"
        Me.btnNavMataKuliah.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavMataKuliah.Size = New System.Drawing.Size(235, 48)
        Me.btnNavMataKuliah.TabIndex = 3
        Me.btnNavMataKuliah.Text = "Data Mata Kuliah"
        Me.btnNavMataKuliah.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavMataKuliah.UseVisualStyleBackColor = False
        '
        'btnNavAbsensi
        '
        Me.btnNavAbsensi.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnNavAbsensi.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavAbsensi.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNavAbsensi.FlatAppearance.BorderSize = 0
        Me.btnNavAbsensi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavAbsensi.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnNavAbsensi.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnNavAbsensi.Location = New System.Drawing.Point(0, 228)
        Me.btnNavAbsensi.Name = "btnNavAbsensi"
        Me.btnNavAbsensi.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.btnNavAbsensi.Size = New System.Drawing.Size(235, 48)
        Me.btnNavAbsensi.TabIndex = 4
        Me.btnNavAbsensi.Text = "Absensi & Kehadiran"
        Me.btnNavAbsensi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavAbsensi.UseMnemonic = False
        Me.btnNavAbsensi.UseVisualStyleBackColor = False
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
        Me.lblPageTitle.Size = New System.Drawing.Size(220, 25)
        Me.lblPageTitle.TabIndex = 0
        Me.lblPageTitle.Text = "Dashboard Kehadiran"
        Me.lblPageTitle.UseMnemonic = False
        '
        'lblUserInfo
        '
        Me.lblUserInfo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUserInfo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblUserInfo.Location = New System.Drawing.Point(560, 12)
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Size = New System.Drawing.Size(360, 20)
        Me.lblUserInfo.TabIndex = 1
        Me.lblUserInfo.Text = "Pengguna: -"
        Me.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblDbStatus
        '
        Me.lblDbStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDbStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.lblDbStatus.Location = New System.Drawing.Point(560, 34)
        Me.lblDbStatus.Name = "lblDbStatus"
        Me.lblDbStatus.Size = New System.Drawing.Size(360, 18)
        Me.lblDbStatus.TabIndex = 2
        Me.lblDbStatus.Text = "DB: Terhubung"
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
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardMhs, 0, 0)
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardMk, 1, 0)
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardHadir, 2, 0)
        Me.tlpSummaryCards.Controls.Add(Me.pnlCardPersen, 3, 0)
        Me.tlpSummaryCards.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpSummaryCards.Location = New System.Drawing.Point(0, 0)
        Me.tlpSummaryCards.Name = "tlpSummaryCards"
        Me.tlpSummaryCards.RowCount = 1
        Me.tlpSummaryCards.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpSummaryCards.Size = New System.Drawing.Size(905, 118)
        Me.tlpSummaryCards.TabIndex = 0
        '
        'pnlCardMhs
        '
        Me.pnlCardMhs.BackColor = System.Drawing.Color.White
        Me.pnlCardMhs.Controls.Add(Me.lblTotalMhs)
        Me.pnlCardMhs.Controls.Add(Me.lblCapMhs)
        Me.pnlCardMhs.Controls.Add(Me.pnlAccentMhs)
        Me.pnlCardMhs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardMhs.Margin = New System.Windows.Forms.Padding(0, 0, 12, 12)
        Me.pnlCardMhs.Name = "pnlCardMhs"
        Me.pnlCardMhs.TabIndex = 0
        '
        'pnlAccentMhs
        '
        Me.pnlAccentMhs.BackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.pnlAccentMhs.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentMhs.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentMhs.Name = "pnlAccentMhs"
        '
        'lblCapMhs
        '
        Me.lblCapMhs.AutoSize = True
        Me.lblCapMhs.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapMhs.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapMhs.Location = New System.Drawing.Point(20, 18)
        Me.lblCapMhs.Text = "TOTAL MAHASISWA"
        Me.lblCapMhs.Name = "lblCapMhs"
        '
        'lblTotalMhs
        '
        Me.lblTotalMhs.AutoSize = True
        Me.lblTotalMhs.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMhs.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTotalMhs.Location = New System.Drawing.Point(18, 44)
        Me.lblTotalMhs.Text = "0"
        Me.lblTotalMhs.Name = "lblTotalMhs"
        '
        'pnlCardMk
        '
        Me.pnlCardMk.BackColor = System.Drawing.Color.White
        Me.pnlCardMk.Controls.Add(Me.lblTotalMk)
        Me.pnlCardMk.Controls.Add(Me.lblCapMk)
        Me.pnlCardMk.Controls.Add(Me.pnlAccentMk)
        Me.pnlCardMk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardMk.Margin = New System.Windows.Forms.Padding(0, 0, 12, 12)
        Me.pnlCardMk.Name = "pnlCardMk"
        Me.pnlCardMk.TabIndex = 1
        '
        'pnlAccentMk
        '
        Me.pnlAccentMk.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.pnlAccentMk.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentMk.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentMk.Name = "pnlAccentMk"
        '
        'lblCapMk
        '
        Me.lblCapMk.AutoSize = True
        Me.lblCapMk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapMk.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapMk.Location = New System.Drawing.Point(20, 18)
        Me.lblCapMk.Text = "MATA KULIAH"
        Me.lblCapMk.Name = "lblCapMk"
        '
        'lblTotalMk
        '
        Me.lblTotalMk.AutoSize = True
        Me.lblTotalMk.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMk.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTotalMk.Location = New System.Drawing.Point(18, 44)
        Me.lblTotalMk.Text = "0"
        Me.lblTotalMk.Name = "lblTotalMk"
        '
        'pnlCardHadir
        '
        Me.pnlCardHadir.BackColor = System.Drawing.Color.White
        Me.pnlCardHadir.Controls.Add(Me.lblTotalHadir)
        Me.pnlCardHadir.Controls.Add(Me.lblCapHadir)
        Me.pnlCardHadir.Controls.Add(Me.pnlAccentHadir)
        Me.pnlCardHadir.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardHadir.Margin = New System.Windows.Forms.Padding(0, 0, 12, 12)
        Me.pnlCardHadir.Name = "pnlCardHadir"
        Me.pnlCardHadir.TabIndex = 2
        '
        'pnlAccentHadir
        '
        Me.pnlAccentHadir.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.pnlAccentHadir.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentHadir.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentHadir.Name = "pnlAccentHadir"
        '
        'lblCapHadir
        '
        Me.lblCapHadir.AutoSize = True
        Me.lblCapHadir.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapHadir.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapHadir.Location = New System.Drawing.Point(20, 18)
        Me.lblCapHadir.Text = "TOTAL HADIR"
        Me.lblCapHadir.Name = "lblCapHadir"
        '
        'lblTotalHadir
        '
        Me.lblTotalHadir.AutoSize = True
        Me.lblTotalHadir.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalHadir.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTotalHadir.Location = New System.Drawing.Point(18, 44)
        Me.lblTotalHadir.Text = "0"
        Me.lblTotalHadir.Name = "lblTotalHadir"
        '
        'pnlCardPersen
        '
        Me.pnlCardPersen.BackColor = System.Drawing.Color.White
        Me.pnlCardPersen.Controls.Add(Me.lblPersenHadir)
        Me.pnlCardPersen.Controls.Add(Me.lblCapPersen)
        Me.pnlCardPersen.Controls.Add(Me.pnlAccentPersen)
        Me.pnlCardPersen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardPersen.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.pnlCardPersen.Name = "pnlCardPersen"
        Me.pnlCardPersen.TabIndex = 3
        '
        'pnlAccentPersen
        '
        Me.pnlAccentPersen.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.pnlAccentPersen.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentPersen.Size = New System.Drawing.Size(6, 106)
        Me.pnlAccentPersen.Name = "pnlAccentPersen"
        '
        'lblCapPersen
        '
        Me.lblCapPersen.AutoSize = True
        Me.lblCapPersen.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapPersen.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapPersen.Location = New System.Drawing.Point(20, 18)
        Me.lblCapPersen.Text = "TINGKAT KEHADIRAN"
        Me.lblCapPersen.Name = "lblCapPersen"
        '
        'lblPersenHadir
        '
        Me.lblPersenHadir.AutoSize = True
        Me.lblPersenHadir.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblPersenHadir.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPersenHadir.Location = New System.Drawing.Point(18, 46)
        Me.lblPersenHadir.Text = "0%"
        Me.lblPersenHadir.Name = "lblPersenHadir"
        '
        'pnlGridContainer
        '
        Me.pnlGridContainer.BackColor = System.Drawing.Color.White
        Me.pnlGridContainer.Controls.Add(Me.dgvAbsensiTerbaru)
        Me.pnlGridContainer.Controls.Add(Me.pnlGridHeader)
        Me.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridContainer.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlGridContainer.Name = "pnlGridContainer"
        Me.pnlGridContainer.TabIndex = 1
        '
        'pnlGridHeader
        '
        Me.pnlGridHeader.Controls.Add(Me.btnRefreshDashboard)
        Me.pnlGridHeader.Controls.Add(Me.lblRecentTitle)
        Me.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGridHeader.Size = New System.Drawing.Size(873, 44)
        Me.pnlGridHeader.Name = "pnlGridHeader"
        '
        'lblRecentTitle
        '
        Me.lblRecentTitle.AutoSize = True
        Me.lblRecentTitle.Font = New System.Drawing.Font("Segoe UI", 11.5!, System.Drawing.FontStyle.Bold)
        Me.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblRecentTitle.Location = New System.Drawing.Point(0, 8)
        Me.lblRecentTitle.Text = "Catatan Kehadiran Terbaru"
        Me.lblRecentTitle.Name = "lblRecentTitle"
        '
        'btnRefreshDashboard
        '
        Me.btnRefreshDashboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefreshDashboard.BackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnRefreshDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshDashboard.FlatAppearance.BorderSize = 0
        Me.btnRefreshDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshDashboard.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshDashboard.ForeColor = System.Drawing.Color.White
        Me.btnRefreshDashboard.Location = New System.Drawing.Point(745, 4)
        Me.btnRefreshDashboard.Size = New System.Drawing.Size(128, 32)
        Me.btnRefreshDashboard.Text = "Muat Ulang"
        Me.btnRefreshDashboard.UseVisualStyleBackColor = False
        Me.btnRefreshDashboard.Name = "btnRefreshDashboard"
        '
        'dgvAbsensiTerbaru
        '
        Me.dgvAbsensiTerbaru.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvAbsensiTerbaru.Name = "dgvAbsensiTerbaru"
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
        Me.Text = "Sistem Absensi Mahasiswa"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlBrand.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlContent.ResumeLayout(False)
        Me.pnlDashboard.ResumeLayout(False)
        Me.pnlGridContainer.ResumeLayout(False)
        CType(Me.dgvAbsensiTerbaru, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridHeader.ResumeLayout(False)
        Me.pnlGridHeader.PerformLayout()
        Me.tlpSummaryCards.ResumeLayout(False)
        Me.pnlCardMhs.ResumeLayout(False)
        Me.pnlCardMhs.PerformLayout()
        Me.pnlCardMk.ResumeLayout(False)
        Me.pnlCardMk.PerformLayout()
        Me.pnlCardHadir.ResumeLayout(False)
        Me.pnlCardHadir.PerformLayout()
        Me.pnlCardPersen.ResumeLayout(False)
        Me.pnlCardPersen.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents lblBrandTitle As Label
    Friend WithEvents lblBrandSub As Label
    Friend WithEvents btnNavDashboard As Button
    Friend WithEvents btnNavMahasiswa As Button
    Friend WithEvents btnNavMataKuliah As Button
    Friend WithEvents btnNavAbsensi As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblUserInfo As Label
    Friend WithEvents lblDbStatus As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlDashboard As Panel
    Friend WithEvents tlpSummaryCards As TableLayoutPanel
    Friend WithEvents pnlCardMhs As Panel
    Friend WithEvents pnlAccentMhs As Panel
    Friend WithEvents lblCapMhs As Label
    Friend WithEvents lblTotalMhs As Label
    Friend WithEvents pnlCardMk As Panel
    Friend WithEvents pnlAccentMk As Panel
    Friend WithEvents lblCapMk As Label
    Friend WithEvents lblTotalMk As Label
    Friend WithEvents pnlCardHadir As Panel
    Friend WithEvents pnlAccentHadir As Panel
    Friend WithEvents lblCapHadir As Label
    Friend WithEvents lblTotalHadir As Label
    Friend WithEvents pnlCardPersen As Panel
    Friend WithEvents pnlAccentPersen As Panel
    Friend WithEvents lblCapPersen As Label
    Friend WithEvents lblPersenHadir As Label
    Friend WithEvents pnlGridContainer As Panel
    Friend WithEvents pnlGridHeader As Panel
    Friend WithEvents lblRecentTitle As Label
    Friend WithEvents btnRefreshDashboard As Button
    Friend WithEvents dgvAbsensiTerbaru As DataGridView
End Class

