<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPesanan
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
        Me.pnlRight = New System.Windows.Forms.Panel()
        Me.pnlForm = New System.Windows.Forms.Panel()
        Me.pnlStats = New System.Windows.Forms.Panel()
        Me.tlpStats = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlCardAntre = New System.Windows.Forms.Panel()
        Me.lblCountAntre = New System.Windows.Forms.Label()
        Me.lblCapAntre = New System.Windows.Forms.Label()
        Me.pnlAccentAntre = New System.Windows.Forms.Panel()
        Me.pnlCardProses = New System.Windows.Forms.Panel()
        Me.lblCountProses = New System.Windows.Forms.Label()
        Me.lblCapProses = New System.Windows.Forms.Label()
        Me.pnlAccentProses = New System.Windows.Forms.Panel()
        Me.pnlCardSelesai = New System.Windows.Forms.Panel()
        Me.lblCountSelesai = New System.Windows.Forms.Label()
        Me.lblCapSelesai = New System.Windows.Forms.Label()
        Me.pnlAccentSelesai = New System.Windows.Forms.Panel()
        Me.pnlCardDiambil = New System.Windows.Forms.Panel()
        Me.lblCountDiambil = New System.Windows.Forms.Label()
        Me.lblCapDiambil = New System.Windows.Forms.Label()
        Me.pnlAccentDiambil = New System.Windows.Forms.Panel()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvPesanan = New System.Windows.Forms.DataGridView()
        Me.pnlGridHeader = New System.Windows.Forms.Panel()
        Me.lblDaftarTitle = New System.Windows.Forms.Label()
        Me.lblRingkasan = New System.Windows.Forms.Label()
        Me.btnLanjutStatus = New System.Windows.Forms.Button()
        Me.pnlGap = New System.Windows.Forms.Panel()
        Me.pnlFilter = New System.Windows.Forms.Panel()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
        Me.btnExportCsv = New System.Windows.Forms.Button()
        Me.chkFilterTanggal = New System.Windows.Forms.CheckBox()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.btnResetFilter = New System.Windows.Forms.Button()
        Me.pnlFormFields = New System.Windows.Forms.Panel()
        Me.pnlFormActions = New System.Windows.Forms.Panel()
        Me.pnlFormAccent = New System.Windows.Forms.Panel()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblFormMode = New System.Windows.Forms.Label()
        Me.lblKode = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblPelanggan = New System.Windows.Forms.Label()
        Me.lblLayanan = New System.Windows.Forms.Label()
        Me.lblInfoLayanan = New System.Windows.Forms.Label()
        Me.lblBerat = New System.Windows.Forms.Label()
        Me.lblTanggalMasuk = New System.Windows.Forms.Label()
        Me.lblEstimasi = New System.Windows.Forms.Label()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.txtKodePesanan = New System.Windows.Forms.TextBox()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.cmbPelanggan = New System.Windows.Forms.ComboBox()
        Me.cmbLayanan = New System.Windows.Forms.ComboBox()
        Me.numBeratJumlah = New System.Windows.Forms.NumericUpDown()
        Me.dtpTanggalMasuk = New System.Windows.Forms.DateTimePicker()
        Me.dtpEstimasiSelesai = New System.Windows.Forms.DateTimePicker()
        Me.pnlTotal = New System.Windows.Forms.Panel()
        Me.lblTotalHarga = New System.Windows.Forms.Label()
        Me.lblTotalCaption = New System.Windows.Forms.Label()
        Me.txtCatatan = New System.Windows.Forms.TextBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numBeratJumlah, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRight.SuspendLayout()
        Me.pnlForm.SuspendLayout()
        Me.pnlStats.SuspendLayout()
        Me.tlpStats.SuspendLayout()
        Me.pnlCardAntre.SuspendLayout()
        Me.pnlCardProses.SuspendLayout()
        Me.pnlCardSelesai.SuspendLayout()
        Me.pnlCardDiambil.SuspendLayout()
        Me.pnlGridCard.SuspendLayout()
        Me.pnlGridHeader.SuspendLayout()
        Me.pnlFilter.SuspendLayout()
        Me.pnlFormFields.SuspendLayout()
        Me.pnlFormActions.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlRight
        '
        Me.pnlRight.Controls.Add(Me.pnlGridCard)
        Me.pnlRight.Controls.Add(Me.pnlGap)
        Me.pnlRight.Controls.Add(Me.pnlFilter)
        Me.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRight.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.pnlRight.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.pnlRight.Name = "pnlRight"
        Me.pnlRight.TabIndex = 0
        '
        'pnlForm
        '
        Me.pnlForm.Controls.Add(Me.pnlFormFields)
        Me.pnlForm.Controls.Add(Me.pnlFormActions)
        Me.pnlForm.Controls.Add(Me.pnlFormAccent)
        Me.pnlForm.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlForm.Size = New System.Drawing.Size(320, 540)
        Me.pnlForm.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlForm.Name = "pnlForm"
        Me.pnlForm.TabIndex = 1
        '
        'pnlStats
        '
        Me.pnlStats.Controls.Add(Me.tlpStats)
        Me.pnlStats.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlStats.Size = New System.Drawing.Size(909, 84)
        Me.pnlStats.Padding = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.pnlStats.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.pnlStats.Name = "pnlStats"
        Me.pnlStats.TabIndex = 2
        '
        'tlpStats
        '
        Me.tlpStats.ColumnCount = 4
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.RowCount = 1
        Me.tlpStats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpStats.Controls.Add(Me.pnlCardAntre, 0, 0)
        Me.tlpStats.Controls.Add(Me.pnlCardProses, 1, 0)
        Me.tlpStats.Controls.Add(Me.pnlCardSelesai, 2, 0)
        Me.tlpStats.Controls.Add(Me.pnlCardDiambil, 3, 0)
        Me.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpStats.Name = "tlpStats"
        Me.tlpStats.TabIndex = 0
        '
        'pnlCardAntre
        '
        Me.pnlCardAntre.Controls.Add(Me.lblCountAntre)
        Me.pnlCardAntre.Controls.Add(Me.lblCapAntre)
        Me.pnlCardAntre.Controls.Add(Me.pnlAccentAntre)
        Me.pnlCardAntre.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlCardAntre.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardAntre.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardAntre.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlCardAntre.Tag = "Antre"
        Me.pnlCardAntre.Name = "pnlCardAntre"
        Me.pnlCardAntre.TabIndex = 0
        '
        'lblCountAntre
        '
        Me.lblCountAntre.AutoSize = True
        Me.lblCountAntre.Font = New System.Drawing.Font("Segoe UI", 18!, System.Drawing.FontStyle.Bold)
        Me.lblCountAntre.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountAntre.Location = New System.Drawing.Point(18, 26)
        Me.lblCountAntre.Text = "0"
        Me.lblCountAntre.Tag = "Antre"
        Me.lblCountAntre.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCountAntre.Name = "lblCountAntre"
        Me.lblCountAntre.TabIndex = 0
        '
        'lblCapAntre
        '
        Me.lblCapAntre.AutoSize = True
        Me.lblCapAntre.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCapAntre.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapAntre.Location = New System.Drawing.Point(19, 8)
        Me.lblCapAntre.Text = "ANTRE"
        Me.lblCapAntre.Tag = "Antre"
        Me.lblCapAntre.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCapAntre.Name = "lblCapAntre"
        Me.lblCapAntre.TabIndex = 1
        '
        'pnlAccentAntre
        '
        Me.pnlAccentAntre.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.pnlAccentAntre.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentAntre.Size = New System.Drawing.Size(5, 72)
        Me.pnlAccentAntre.Tag = "Antre"
        Me.pnlAccentAntre.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlAccentAntre.Name = "pnlAccentAntre"
        Me.pnlAccentAntre.TabIndex = 2
        '
        'pnlCardProses
        '
        Me.pnlCardProses.Controls.Add(Me.lblCountProses)
        Me.pnlCardProses.Controls.Add(Me.lblCapProses)
        Me.pnlCardProses.Controls.Add(Me.pnlAccentProses)
        Me.pnlCardProses.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlCardProses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardProses.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardProses.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlCardProses.Tag = "Proses"
        Me.pnlCardProses.Name = "pnlCardProses"
        Me.pnlCardProses.TabIndex = 1
        '
        'lblCountProses
        '
        Me.lblCountProses.AutoSize = True
        Me.lblCountProses.Font = New System.Drawing.Font("Segoe UI", 18!, System.Drawing.FontStyle.Bold)
        Me.lblCountProses.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountProses.Location = New System.Drawing.Point(18, 26)
        Me.lblCountProses.Text = "0"
        Me.lblCountProses.Tag = "Proses"
        Me.lblCountProses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCountProses.Name = "lblCountProses"
        Me.lblCountProses.TabIndex = 0
        '
        'lblCapProses
        '
        Me.lblCapProses.AutoSize = True
        Me.lblCapProses.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCapProses.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapProses.Location = New System.Drawing.Point(19, 8)
        Me.lblCapProses.Text = "PROSES"
        Me.lblCapProses.Tag = "Proses"
        Me.lblCapProses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCapProses.Name = "lblCapProses"
        Me.lblCapProses.TabIndex = 1
        '
        'pnlAccentProses
        '
        Me.pnlAccentProses.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.pnlAccentProses.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentProses.Size = New System.Drawing.Size(5, 72)
        Me.pnlAccentProses.Tag = "Proses"
        Me.pnlAccentProses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlAccentProses.Name = "pnlAccentProses"
        Me.pnlAccentProses.TabIndex = 2
        '
        'pnlCardSelesai
        '
        Me.pnlCardSelesai.Controls.Add(Me.lblCountSelesai)
        Me.pnlCardSelesai.Controls.Add(Me.lblCapSelesai)
        Me.pnlCardSelesai.Controls.Add(Me.pnlAccentSelesai)
        Me.pnlCardSelesai.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlCardSelesai.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardSelesai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardSelesai.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlCardSelesai.Tag = "Selesai"
        Me.pnlCardSelesai.Name = "pnlCardSelesai"
        Me.pnlCardSelesai.TabIndex = 2
        '
        'lblCountSelesai
        '
        Me.lblCountSelesai.AutoSize = True
        Me.lblCountSelesai.Font = New System.Drawing.Font("Segoe UI", 18!, System.Drawing.FontStyle.Bold)
        Me.lblCountSelesai.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountSelesai.Location = New System.Drawing.Point(18, 26)
        Me.lblCountSelesai.Text = "0"
        Me.lblCountSelesai.Tag = "Selesai"
        Me.lblCountSelesai.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCountSelesai.Name = "lblCountSelesai"
        Me.lblCountSelesai.TabIndex = 0
        '
        'lblCapSelesai
        '
        Me.lblCapSelesai.AutoSize = True
        Me.lblCapSelesai.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCapSelesai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapSelesai.Location = New System.Drawing.Point(19, 8)
        Me.lblCapSelesai.Text = "SELESAI"
        Me.lblCapSelesai.Tag = "Selesai"
        Me.lblCapSelesai.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCapSelesai.Name = "lblCapSelesai"
        Me.lblCapSelesai.TabIndex = 1
        '
        'pnlAccentSelesai
        '
        Me.pnlAccentSelesai.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.pnlAccentSelesai.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentSelesai.Size = New System.Drawing.Size(5, 72)
        Me.pnlAccentSelesai.Tag = "Selesai"
        Me.pnlAccentSelesai.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlAccentSelesai.Name = "pnlAccentSelesai"
        Me.pnlAccentSelesai.TabIndex = 2
        '
        'pnlCardDiambil
        '
        Me.pnlCardDiambil.Controls.Add(Me.lblCountDiambil)
        Me.pnlCardDiambil.Controls.Add(Me.lblCapDiambil)
        Me.pnlCardDiambil.Controls.Add(Me.pnlAccentDiambil)
        Me.pnlCardDiambil.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlCardDiambil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardDiambil.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardDiambil.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.pnlCardDiambil.Tag = "Diambil"
        Me.pnlCardDiambil.Name = "pnlCardDiambil"
        Me.pnlCardDiambil.TabIndex = 3
        '
        'lblCountDiambil
        '
        Me.lblCountDiambil.AutoSize = True
        Me.lblCountDiambil.Font = New System.Drawing.Font("Segoe UI", 18!, System.Drawing.FontStyle.Bold)
        Me.lblCountDiambil.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountDiambil.Location = New System.Drawing.Point(18, 26)
        Me.lblCountDiambil.Text = "0"
        Me.lblCountDiambil.Tag = "Diambil"
        Me.lblCountDiambil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCountDiambil.Name = "lblCountDiambil"
        Me.lblCountDiambil.TabIndex = 0
        '
        'lblCapDiambil
        '
        Me.lblCapDiambil.AutoSize = True
        Me.lblCapDiambil.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblCapDiambil.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapDiambil.Location = New System.Drawing.Point(19, 8)
        Me.lblCapDiambil.Text = "DIAMBIL"
        Me.lblCapDiambil.Tag = "Diambil"
        Me.lblCapDiambil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblCapDiambil.Name = "lblCapDiambil"
        Me.lblCapDiambil.TabIndex = 1
        '
        'pnlAccentDiambil
        '
        Me.pnlAccentDiambil.BackColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.pnlAccentDiambil.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccentDiambil.Size = New System.Drawing.Size(5, 72)
        Me.pnlAccentDiambil.Tag = "Diambil"
        Me.pnlAccentDiambil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlAccentDiambil.Name = "pnlAccentDiambil"
        Me.pnlAccentDiambil.TabIndex = 2
        '
        'pnlGridCard
        '
        Me.pnlGridCard.Controls.Add(Me.dgvPesanan)
        Me.pnlGridCard.Controls.Add(Me.pnlGridHeader)
        Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.TabIndex = 0
        '
        'dgvPesanan
        '
        Me.dgvPesanan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPesanan.Location = New System.Drawing.Point(0, 52)
        Me.dgvPesanan.Size = New System.Drawing.Size(577, 300)
        Me.dgvPesanan.AllowUserToAddRows = False
        Me.dgvPesanan.AllowUserToDeleteRows = False
        Me.dgvPesanan.ReadOnly = True
        Me.dgvPesanan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvPesanan.Name = "dgvPesanan"
        Me.dgvPesanan.TabIndex = 0
        '
        'pnlGridHeader
        '
        Me.pnlGridHeader.Controls.Add(Me.lblDaftarTitle)
        Me.pnlGridHeader.Controls.Add(Me.lblRingkasan)
        Me.pnlGridHeader.Controls.Add(Me.btnLanjutStatus)
        Me.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGridHeader.Size = New System.Drawing.Size(577, 52)
        Me.pnlGridHeader.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlGridHeader.Name = "pnlGridHeader"
        Me.pnlGridHeader.TabIndex = 1
        '
        'lblDaftarTitle
        '
        Me.lblDaftarTitle.AutoSize = True
        Me.lblDaftarTitle.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold)
        Me.lblDaftarTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblDaftarTitle.Location = New System.Drawing.Point(16, 7)
        Me.lblDaftarTitle.Text = "Daftar Pesanan"
        Me.lblDaftarTitle.Name = "lblDaftarTitle"
        Me.lblDaftarTitle.TabIndex = 0
        '
        'lblRingkasan
        '
        Me.lblRingkasan.AutoSize = True
        Me.lblRingkasan.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblRingkasan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblRingkasan.Location = New System.Drawing.Point(17, 30)
        Me.lblRingkasan.Text = "0 pesanan"
        Me.lblRingkasan.Name = "lblRingkasan"
        Me.lblRingkasan.TabIndex = 1
        '
        'btnLanjutStatus
        '
        Me.btnLanjutStatus.FlatAppearance.BorderSize = 0
        Me.btnLanjutStatus.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.btnLanjutStatus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLanjutStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLanjutStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnLanjutStatus.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnLanjutStatus.Location = New System.Drawing.Point(385, 11)
        Me.btnLanjutStatus.Size = New System.Drawing.Size(176, 30)
        Me.btnLanjutStatus.Text = "Lanjutkan Status"
        Me.btnLanjutStatus.UseVisualStyleBackColor = False
        Me.btnLanjutStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLanjutStatus.Name = "btnLanjutStatus"
        Me.btnLanjutStatus.TabIndex = 2
        '
        'pnlGap
        '
        Me.pnlGap.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGap.Size = New System.Drawing.Size(577, 12)
        Me.pnlGap.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.pnlGap.Name = "pnlGap"
        Me.pnlGap.TabIndex = 1
        '
        'pnlFilter
        '
        Me.pnlFilter.Controls.Add(Me.txtCari)
        Me.pnlFilter.Controls.Add(Me.cmbFilterStatus)
        Me.pnlFilter.Controls.Add(Me.btnExportCsv)
        Me.pnlFilter.Controls.Add(Me.chkFilterTanggal)
        Me.pnlFilter.Controls.Add(Me.dtpDari)
        Me.pnlFilter.Controls.Add(Me.lblSampai)
        Me.pnlFilter.Controls.Add(Me.dtpSampai)
        Me.pnlFilter.Controls.Add(Me.btnResetFilter)
        Me.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFilter.Size = New System.Drawing.Size(577, 92)
        Me.pnlFilter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.TabIndex = 2
        '
        'txtCari
        '
        Me.txtCari.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCari.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCari.Location = New System.Drawing.Point(16, 14)
        Me.txtCari.Size = New System.Drawing.Size(300, 29)
        Me.txtCari.PlaceholderText = "Cari kode pesanan atau nama pelanggan..."
        Me.txtCari.Name = "txtCari"
        Me.txtCari.TabIndex = 0
        '
        'cmbFilterStatus
        '
        Me.cmbFilterStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbFilterStatus.Location = New System.Drawing.Point(326, 14)
        Me.cmbFilterStatus.Size = New System.Drawing.Size(112, 29)
        Me.cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Antre", "Proses", "Selesai", "Diambil"})
        Me.cmbFilterStatus.FormattingEnabled = True
        Me.cmbFilterStatus.Name = "cmbFilterStatus"
        Me.cmbFilterStatus.TabIndex = 1
        '
        'btnExportCsv
        '
        Me.btnExportCsv.FlatAppearance.BorderSize = 0
        Me.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportCsv.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnExportCsv.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnExportCsv.Location = New System.Drawing.Point(448, 13)
        Me.btnExportCsv.Size = New System.Drawing.Size(113, 30)
        Me.btnExportCsv.Text = "Ekspor CSV"
        Me.btnExportCsv.UseVisualStyleBackColor = False
        Me.btnExportCsv.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExportCsv.Name = "btnExportCsv"
        Me.btnExportCsv.TabIndex = 2
        '
        'chkFilterTanggal
        '
        Me.chkFilterTanggal.AutoSize = True
        Me.chkFilterTanggal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkFilterTanggal.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chkFilterTanggal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.chkFilterTanggal.Location = New System.Drawing.Point(16, 55)
        Me.chkFilterTanggal.Text = "Rentang tanggal"
        Me.chkFilterTanggal.Name = "chkFilterTanggal"
        Me.chkFilterTanggal.TabIndex = 3
        '
        'dtpDari
        '
        Me.dtpDari.CustomFormat = "dd/MM/yyyy"
        Me.dtpDari.Enabled = False
        Me.dtpDari.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDari.Location = New System.Drawing.Point(142, 52)
        Me.dtpDari.Size = New System.Drawing.Size(112, 29)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.TabIndex = 4
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblSampai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblSampai.Location = New System.Drawing.Point(262, 57)
        Me.lblSampai.Text = "s/d"
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.TabIndex = 5
        '
        'dtpSampai
        '
        Me.dtpSampai.CustomFormat = "dd/MM/yyyy"
        Me.dtpSampai.Enabled = False
        Me.dtpSampai.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSampai.Location = New System.Drawing.Point(290, 52)
        Me.dtpSampai.Size = New System.Drawing.Size(112, 29)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.TabIndex = 6
        '
        'btnResetFilter
        '
        Me.btnResetFilter.FlatAppearance.BorderSize = 0
        Me.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetFilter.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnResetFilter.Location = New System.Drawing.Point(414, 51)
        Me.btnResetFilter.Size = New System.Drawing.Size(100, 30)
        Me.btnResetFilter.Text = "Reset Filter"
        Me.btnResetFilter.UseVisualStyleBackColor = False
        Me.btnResetFilter.Name = "btnResetFilter"
        Me.btnResetFilter.TabIndex = 7
        '
        'pnlFormFields
        '
        Me.pnlFormFields.Controls.Add(Me.lblFormTitle)
        Me.pnlFormFields.Controls.Add(Me.lblFormMode)
        Me.pnlFormFields.Controls.Add(Me.lblKode)
        Me.pnlFormFields.Controls.Add(Me.lblStatus)
        Me.pnlFormFields.Controls.Add(Me.lblPelanggan)
        Me.pnlFormFields.Controls.Add(Me.lblLayanan)
        Me.pnlFormFields.Controls.Add(Me.lblInfoLayanan)
        Me.pnlFormFields.Controls.Add(Me.lblBerat)
        Me.pnlFormFields.Controls.Add(Me.lblTanggalMasuk)
        Me.pnlFormFields.Controls.Add(Me.lblEstimasi)
        Me.pnlFormFields.Controls.Add(Me.lblCatatan)
        Me.pnlFormFields.Controls.Add(Me.txtKodePesanan)
        Me.pnlFormFields.Controls.Add(Me.cmbStatus)
        Me.pnlFormFields.Controls.Add(Me.cmbPelanggan)
        Me.pnlFormFields.Controls.Add(Me.cmbLayanan)
        Me.pnlFormFields.Controls.Add(Me.numBeratJumlah)
        Me.pnlFormFields.Controls.Add(Me.dtpTanggalMasuk)
        Me.pnlFormFields.Controls.Add(Me.dtpEstimasiSelesai)
        Me.pnlFormFields.Controls.Add(Me.pnlTotal)
        Me.pnlFormFields.Controls.Add(Me.txtCatatan)
        Me.pnlFormFields.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFormFields.AutoScroll = True
        Me.pnlFormFields.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlFormFields.Name = "pnlFormFields"
        Me.pnlFormFields.TabIndex = 0
        '
        'pnlFormActions
        '
        Me.pnlFormActions.Controls.Add(Me.btnTambah)
        Me.pnlFormActions.Controls.Add(Me.btnUbah)
        Me.pnlFormActions.Controls.Add(Me.btnHapus)
        Me.pnlFormActions.Controls.Add(Me.btnBersihkan)
        Me.pnlFormActions.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFormActions.Size = New System.Drawing.Size(320, 100)
        Me.pnlFormActions.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlFormActions.Name = "pnlFormActions"
        Me.pnlFormActions.TabIndex = 1
        '
        'pnlFormAccent
        '
        Me.pnlFormAccent.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFormAccent.Size = New System.Drawing.Size(320, 4)
        Me.pnlFormAccent.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.pnlFormAccent.Name = "pnlFormAccent"
        Me.pnlFormAccent.TabIndex = 2
        '
        'lblFormTitle
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblFormTitle.Location = New System.Drawing.Point(22, 14)
        Me.lblFormTitle.Text = "Detail Pesanan"
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.TabIndex = 0
        '
        'lblFormMode
        '
        Me.lblFormMode.AutoSize = True
        Me.lblFormMode.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblFormMode.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblFormMode.Location = New System.Drawing.Point(23, 38)
        Me.lblFormMode.Text = "Pesanan baru - isi data lalu klik Tambah"
        Me.lblFormMode.Name = "lblFormMode"
        Me.lblFormMode.TabIndex = 1
        '
        'lblKode
        '
        Me.lblKode.AutoSize = True
        Me.lblKode.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblKode.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblKode.Location = New System.Drawing.Point(22, 66)
        Me.lblKode.Text = "KODE PESANAN"
        Me.lblKode.Name = "lblKode"
        Me.lblKode.TabIndex = 2
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblStatus.Location = New System.Drawing.Point(166, 66)
        Me.lblStatus.Text = "STATUS PENGERJAAN"
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.TabIndex = 3
        '
        'lblPelanggan
        '
        Me.lblPelanggan.AutoSize = True
        Me.lblPelanggan.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblPelanggan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblPelanggan.Location = New System.Drawing.Point(22, 116)
        Me.lblPelanggan.Text = "PELANGGAN"
        Me.lblPelanggan.Name = "lblPelanggan"
        Me.lblPelanggan.TabIndex = 4
        '
        'lblLayanan
        '
        Me.lblLayanan.AutoSize = True
        Me.lblLayanan.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblLayanan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblLayanan.Location = New System.Drawing.Point(22, 166)
        Me.lblLayanan.Text = "LAYANAN"
        Me.lblLayanan.Name = "lblLayanan"
        Me.lblLayanan.TabIndex = 5
        '
        'lblInfoLayanan
        '
        Me.lblInfoLayanan.AutoSize = True
        Me.lblInfoLayanan.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblInfoLayanan.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.lblInfoLayanan.Location = New System.Drawing.Point(23, 212)
        Me.lblInfoLayanan.Text = "Pilih layanan untuk melihat tarif"
        Me.lblInfoLayanan.Name = "lblInfoLayanan"
        Me.lblInfoLayanan.TabIndex = 6
        '
        'lblBerat
        '
        Me.lblBerat.AutoSize = True
        Me.lblBerat.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblBerat.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblBerat.Location = New System.Drawing.Point(22, 236)
        Me.lblBerat.Text = "BERAT / JUMLAH"
        Me.lblBerat.Name = "lblBerat"
        Me.lblBerat.TabIndex = 7
        '
        'lblTanggalMasuk
        '
        Me.lblTanggalMasuk.AutoSize = True
        Me.lblTanggalMasuk.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblTanggalMasuk.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblTanggalMasuk.Location = New System.Drawing.Point(166, 236)
        Me.lblTanggalMasuk.Text = "TANGGAL MASUK"
        Me.lblTanggalMasuk.Name = "lblTanggalMasuk"
        Me.lblTanggalMasuk.TabIndex = 8
        '
        'lblEstimasi
        '
        Me.lblEstimasi.AutoSize = True
        Me.lblEstimasi.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblEstimasi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblEstimasi.Location = New System.Drawing.Point(22, 286)
        Me.lblEstimasi.Text = "ESTIMASI SELESAI"
        Me.lblEstimasi.Name = "lblEstimasi"
        Me.lblEstimasi.TabIndex = 9
        '
        'lblCatatan
        '
        Me.lblCatatan.AutoSize = True
        Me.lblCatatan.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCatatan.Location = New System.Drawing.Point(22, 408)
        Me.lblCatatan.Text = "CATATAN (OPSIONAL)"
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.TabIndex = 10
        '
        'txtKodePesanan
        '
        Me.txtKodePesanan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.txtKodePesanan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKodePesanan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.txtKodePesanan.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.txtKodePesanan.Location = New System.Drawing.Point(22, 82)
        Me.txtKodePesanan.ReadOnly = True
        Me.txtKodePesanan.Size = New System.Drawing.Size(132, 29)
        Me.txtKodePesanan.TabStop = False
        Me.txtKodePesanan.Name = "txtKodePesanan"
        Me.txtKodePesanan.TabIndex = 11
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbStatus.Location = New System.Drawing.Point(166, 82)
        Me.cmbStatus.Size = New System.Drawing.Size(132, 29)
        Me.cmbStatus.Items.AddRange(New Object() {"Antre", "Proses", "Selesai", "Diambil"})
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.TabIndex = 6
        '
        'cmbPelanggan
        '
        Me.cmbPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPelanggan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbPelanggan.Location = New System.Drawing.Point(22, 132)
        Me.cmbPelanggan.Size = New System.Drawing.Size(276, 29)
        Me.cmbPelanggan.FormattingEnabled = True
        Me.cmbPelanggan.Name = "cmbPelanggan"
        Me.cmbPelanggan.TabIndex = 1
        '
        'cmbLayanan
        '
        Me.cmbLayanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLayanan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbLayanan.Location = New System.Drawing.Point(22, 182)
        Me.cmbLayanan.Size = New System.Drawing.Size(276, 29)
        Me.cmbLayanan.FormattingEnabled = True
        Me.cmbLayanan.Name = "cmbLayanan"
        Me.cmbLayanan.TabIndex = 2
        '
        'numBeratJumlah
        '
        Me.numBeratJumlah.DecimalPlaces = 2
        Me.numBeratJumlah.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.numBeratJumlah.Location = New System.Drawing.Point(22, 252)
        Me.numBeratJumlah.Size = New System.Drawing.Size(132, 29)
        Me.numBeratJumlah.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.numBeratJumlah.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.numBeratJumlah.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numBeratJumlah.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numBeratJumlah.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.numBeratJumlah.Name = "numBeratJumlah"
        Me.numBeratJumlah.TabIndex = 3
        '
        'dtpTanggalMasuk
        '
        Me.dtpTanggalMasuk.CustomFormat = "dd MMM yyyy"
        Me.dtpTanggalMasuk.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpTanggalMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTanggalMasuk.Location = New System.Drawing.Point(166, 252)
        Me.dtpTanggalMasuk.Size = New System.Drawing.Size(132, 29)
        Me.dtpTanggalMasuk.Name = "dtpTanggalMasuk"
        Me.dtpTanggalMasuk.TabIndex = 4
        '
        'dtpEstimasiSelesai
        '
        Me.dtpEstimasiSelesai.CustomFormat = "dddd, dd MMM yyyy"
        Me.dtpEstimasiSelesai.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpEstimasiSelesai.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEstimasiSelesai.Location = New System.Drawing.Point(22, 302)
        Me.dtpEstimasiSelesai.Size = New System.Drawing.Size(276, 29)
        Me.dtpEstimasiSelesai.Name = "dtpEstimasiSelesai"
        Me.dtpEstimasiSelesai.TabIndex = 5
        '
        'pnlTotal
        '
        Me.pnlTotal.Controls.Add(Me.lblTotalHarga)
        Me.pnlTotal.Controls.Add(Me.lblTotalCaption)
        Me.pnlTotal.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.pnlTotal.Location = New System.Drawing.Point(22, 344)
        Me.pnlTotal.Size = New System.Drawing.Size(276, 58)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.TabIndex = 18
        '
        'lblTotalHarga
        '
        Me.lblTotalHarga.AutoSize = True
        Me.lblTotalHarga.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold)
        Me.lblTotalHarga.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblTotalHarga.Location = New System.Drawing.Point(14, 23)
        Me.lblTotalHarga.Text = "Rp 0"
        Me.lblTotalHarga.Name = "lblTotalHarga"
        Me.lblTotalHarga.TabIndex = 0
        '
        'lblTotalCaption
        '
        Me.lblTotalCaption.AutoSize = True
        Me.lblTotalCaption.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold)
        Me.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254)
        Me.lblTotalCaption.Location = New System.Drawing.Point(15, 7)
        Me.lblTotalCaption.Text = "TOTAL HARGA (OTOMATIS)"
        Me.lblTotalCaption.Name = "lblTotalCaption"
        Me.lblTotalCaption.TabIndex = 1
        '
        'txtCatatan
        '
        Me.txtCatatan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCatatan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCatatan.Location = New System.Drawing.Point(22, 424)
        Me.txtCatatan.MaxLength = 255
        Me.txtCatatan.Multiline = True
        Me.txtCatatan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtCatatan.Size = New System.Drawing.Size(276, 48)
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.TabIndex = 7
        '
        'btnTambah
        '
        Me.btnTambah.FlatAppearance.BorderSize = 0
        Me.btnTambah.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnTambah.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnTambah.Location = New System.Drawing.Point(22, 10)
        Me.btnTambah.Size = New System.Drawing.Size(132, 34)
        Me.btnTambah.Text = "Tambah"
        Me.btnTambah.UseVisualStyleBackColor = False
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.TabIndex = 0
        '
        'btnUbah
        '
        Me.btnUbah.FlatAppearance.BorderSize = 0
        Me.btnUbah.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.btnUbah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnUbah.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnUbah.Location = New System.Drawing.Point(166, 10)
        Me.btnUbah.Size = New System.Drawing.Size(132, 34)
        Me.btnUbah.Text = "Ubah"
        Me.btnUbah.UseVisualStyleBackColor = False
        Me.btnUbah.Name = "btnUbah"
        Me.btnUbah.TabIndex = 1
        '
        'btnHapus
        '
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.BackColor = System.Drawing.Color.FromArgb(220, 38, 38)
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnHapus.Location = New System.Drawing.Point(22, 52)
        Me.btnHapus.Size = New System.Drawing.Size(132, 34)
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.TabIndex = 2
        '
        'btnBersihkan
        '
        Me.btnBersihkan.FlatAppearance.BorderSize = 0
        Me.btnBersihkan.BackColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.btnBersihkan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnBersihkan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnBersihkan.Location = New System.Drawing.Point(166, 52)
        Me.btnBersihkan.Size = New System.Drawing.Size(132, 34)
        Me.btnBersihkan.Text = "Bersihkan"
        Me.btnBersihkan.UseVisualStyleBackColor = False
        Me.btnBersihkan.Name = "btnBersihkan"
        Me.btnBersihkan.TabIndex = 3
        '
        'FrmPesanan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.ClientSize = New System.Drawing.Size(945, 616)
        Me.Controls.Add(Me.pnlRight)
        Me.Controls.Add(Me.pnlForm)
        Me.Controls.Add(Me.pnlStats)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.Name = "FrmPesanan"
        Me.Padding = New System.Windows.Forms.Padding(18, 16, 18, 16)
        Me.Text = "Transaksi Pesanan & Status Pengerjaan"
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlTotal.PerformLayout()
        Me.pnlFormActions.ResumeLayout(False)
        Me.pnlFormFields.ResumeLayout(False)
        Me.pnlFormFields.PerformLayout()
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.pnlGridHeader.ResumeLayout(False)
        Me.pnlGridHeader.PerformLayout()
        Me.pnlGridCard.ResumeLayout(False)
        Me.pnlCardDiambil.ResumeLayout(False)
        Me.pnlCardDiambil.PerformLayout()
        Me.pnlCardSelesai.ResumeLayout(False)
        Me.pnlCardSelesai.PerformLayout()
        Me.pnlCardProses.ResumeLayout(False)
        Me.pnlCardProses.PerformLayout()
        Me.pnlCardAntre.ResumeLayout(False)
        Me.pnlCardAntre.PerformLayout()
        Me.tlpStats.ResumeLayout(False)
        Me.pnlStats.ResumeLayout(False)
        Me.pnlForm.ResumeLayout(False)
        Me.pnlRight.ResumeLayout(False)
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numBeratJumlah, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlRight As Panel
    Friend WithEvents pnlForm As Panel
    Friend WithEvents pnlStats As Panel
    Friend WithEvents tlpStats As TableLayoutPanel
    Friend WithEvents pnlCardAntre As Panel
    Friend WithEvents lblCountAntre As Label
    Friend WithEvents lblCapAntre As Label
    Friend WithEvents pnlAccentAntre As Panel
    Friend WithEvents pnlCardProses As Panel
    Friend WithEvents lblCountProses As Label
    Friend WithEvents lblCapProses As Label
    Friend WithEvents pnlAccentProses As Panel
    Friend WithEvents pnlCardSelesai As Panel
    Friend WithEvents lblCountSelesai As Label
    Friend WithEvents lblCapSelesai As Label
    Friend WithEvents pnlAccentSelesai As Panel
    Friend WithEvents pnlCardDiambil As Panel
    Friend WithEvents lblCountDiambil As Label
    Friend WithEvents lblCapDiambil As Label
    Friend WithEvents pnlAccentDiambil As Panel
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents dgvPesanan As DataGridView
    Friend WithEvents pnlGridHeader As Panel
    Friend WithEvents lblDaftarTitle As Label
    Friend WithEvents lblRingkasan As Label
    Friend WithEvents btnLanjutStatus As Button
    Friend WithEvents pnlGap As Panel
    Friend WithEvents pnlFilter As Panel
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents chkFilterTanggal As CheckBox
    Friend WithEvents dtpDari As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpSampai As DateTimePicker
    Friend WithEvents btnResetFilter As Button
    Friend WithEvents pnlFormFields As Panel
    Friend WithEvents pnlFormActions As Panel
    Friend WithEvents pnlFormAccent As Panel
    Friend WithEvents lblFormTitle As Label
    Friend WithEvents lblFormMode As Label
    Friend WithEvents lblKode As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblPelanggan As Label
    Friend WithEvents lblLayanan As Label
    Friend WithEvents lblInfoLayanan As Label
    Friend WithEvents lblBerat As Label
    Friend WithEvents lblTanggalMasuk As Label
    Friend WithEvents lblEstimasi As Label
    Friend WithEvents lblCatatan As Label
    Friend WithEvents txtKodePesanan As TextBox
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents cmbPelanggan As ComboBox
    Friend WithEvents cmbLayanan As ComboBox
    Friend WithEvents numBeratJumlah As NumericUpDown
    Friend WithEvents dtpTanggalMasuk As DateTimePicker
    Friend WithEvents dtpEstimasiSelesai As DateTimePicker
    Friend WithEvents pnlTotal As Panel
    Friend WithEvents lblTotalHarga As Label
    Friend WithEvents lblTotalCaption As Label
    Friend WithEvents txtCatatan As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
End Class
