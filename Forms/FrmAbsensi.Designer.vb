<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAbsensi
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.tlpStats = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlCardHadir = New System.Windows.Forms.Panel()
        Me.lblCountHadir = New System.Windows.Forms.Label()
        Me.lblCapHadir = New System.Windows.Forms.Label()
        Me.pnlAccHadir = New System.Windows.Forms.Panel()
        Me.pnlCardIzin = New System.Windows.Forms.Panel()
        Me.lblCountIzin = New System.Windows.Forms.Label()
        Me.lblCapIzin = New System.Windows.Forms.Label()
        Me.pnlAccIzin = New System.Windows.Forms.Panel()
        Me.pnlCardSakit = New System.Windows.Forms.Panel()
        Me.lblCountSakit = New System.Windows.Forms.Label()
        Me.lblCapSakit = New System.Windows.Forms.Label()
        Me.pnlAccSakit = New System.Windows.Forms.Panel()
        Me.pnlCardAlpa = New System.Windows.Forms.Panel()
        Me.lblCountAlpa = New System.Windows.Forms.Label()
        Me.lblCapAlpa = New System.Windows.Forms.Label()
        Me.pnlAccAlpa = New System.Windows.Forms.Panel()
        Me.pnlFormCard = New System.Windows.Forms.Panel()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblMahasiswa = New System.Windows.Forms.Label()
        Me.cmbMahasiswa = New System.Windows.Forms.ComboBox()
        Me.lblMataKuliah = New System.Windows.Forms.Label()
        Me.cmbMataKuliah = New System.Windows.Forms.ComboBox()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblPertemuan = New System.Windows.Forms.Label()
        Me.numPertemuan = New System.Windows.Forms.NumericUpDown()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.lblKeterangan = New System.Windows.Forms.Label()
        Me.txtKeterangan = New System.Windows.Forms.TextBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.btnExportCsv = New System.Windows.Forms.Button()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvAbsensi = New System.Windows.Forms.DataGridView()
        Me.pnlSearchBar = New System.Windows.Forms.Panel()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblFilterMk = New System.Windows.Forms.Label()
        Me.cmbFilterMk = New System.Windows.Forms.ComboBox()
        Me.lblFilterStatus = New System.Windows.Forms.Label()
        Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
        Me.chkFilterTanggal = New System.Windows.Forms.CheckBox()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.btnResetFilter = New System.Windows.Forms.Button()
        Me.tlpStats.SuspendLayout()
        Me.pnlCardHadir.SuspendLayout()
        Me.pnlCardIzin.SuspendLayout()
        Me.pnlCardSakit.SuspendLayout()
        Me.pnlCardAlpa.SuspendLayout()
        Me.pnlFormCard.SuspendLayout()
        CType(Me.numPertemuan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvAbsensi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlSearchBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpStats
        '
        Me.tlpStats.ColumnCount = 4
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpStats.Controls.Add(Me.pnlCardHadir, 0, 0)
        Me.tlpStats.Controls.Add(Me.pnlCardIzin, 1, 0)
        Me.tlpStats.Controls.Add(Me.pnlCardSakit, 2, 0)
        Me.tlpStats.Controls.Add(Me.pnlCardAlpa, 3, 0)
        Me.tlpStats.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpStats.RowCount = 1
        Me.tlpStats.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpStats.Size = New System.Drawing.Size(905, 76)
        Me.tlpStats.Name = "tlpStats"
        '
        'pnlCardHadir
        '
        Me.pnlCardHadir.BackColor = System.Drawing.Color.White
        Me.pnlCardHadir.Controls.Add(Me.lblCountHadir)
        Me.pnlCardHadir.Controls.Add(Me.lblCapHadir)
        Me.pnlCardHadir.Controls.Add(Me.pnlAccHadir)
        Me.pnlCardHadir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardHadir.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardHadir.Margin = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.pnlCardHadir.Tag = "Hadir"
        Me.pnlCardHadir.Name = "pnlCardHadir"
        '
        Me.pnlAccHadir.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.pnlAccHadir.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccHadir.Size = New System.Drawing.Size(5, 66)
        Me.pnlAccHadir.Tag = "Hadir"
        Me.pnlAccHadir.Name = "pnlAccHadir"
        '
        Me.lblCapHadir.AutoSize = True
        Me.lblCapHadir.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblCapHadir.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapHadir.Location = New System.Drawing.Point(16, 8)
        Me.lblCapHadir.Text = "HADIR"
        Me.lblCapHadir.Tag = "Hadir"
        Me.lblCapHadir.Name = "lblCapHadir"
        '
        Me.lblCountHadir.AutoSize = True
        Me.lblCountHadir.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblCountHadir.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountHadir.Location = New System.Drawing.Point(15, 26)
        Me.lblCountHadir.Text = "0"
        Me.lblCountHadir.Tag = "Hadir"
        Me.lblCountHadir.Name = "lblCountHadir"
        '
        'pnlCardIzin
        '
        Me.pnlCardIzin.BackColor = System.Drawing.Color.White
        Me.pnlCardIzin.Controls.Add(Me.lblCountIzin)
        Me.pnlCardIzin.Controls.Add(Me.lblCapIzin)
        Me.pnlCardIzin.Controls.Add(Me.pnlAccIzin)
        Me.pnlCardIzin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardIzin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardIzin.Margin = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.pnlCardIzin.Tag = "Izin"
        Me.pnlCardIzin.Name = "pnlCardIzin"
        '
        Me.pnlAccIzin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
        Me.pnlAccIzin.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccIzin.Size = New System.Drawing.Size(5, 66)
        Me.pnlAccIzin.Tag = "Izin"
        Me.pnlAccIzin.Name = "pnlAccIzin"
        '
        Me.lblCapIzin.AutoSize = True
        Me.lblCapIzin.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblCapIzin.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapIzin.Location = New System.Drawing.Point(16, 8)
        Me.lblCapIzin.Text = "IZIN"
        Me.lblCapIzin.Tag = "Izin"
        Me.lblCapIzin.Name = "lblCapIzin"
        '
        Me.lblCountIzin.AutoSize = True
        Me.lblCountIzin.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblCountIzin.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountIzin.Location = New System.Drawing.Point(15, 26)
        Me.lblCountIzin.Text = "0"
        Me.lblCountIzin.Tag = "Izin"
        Me.lblCountIzin.Name = "lblCountIzin"
        '
        'pnlCardSakit
        '
        Me.pnlCardSakit.BackColor = System.Drawing.Color.White
        Me.pnlCardSakit.Controls.Add(Me.lblCountSakit)
        Me.pnlCardSakit.Controls.Add(Me.lblCapSakit)
        Me.pnlCardSakit.Controls.Add(Me.pnlAccSakit)
        Me.pnlCardSakit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardSakit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardSakit.Margin = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.pnlCardSakit.Tag = "Sakit"
        Me.pnlCardSakit.Name = "pnlCardSakit"
        '
        Me.pnlAccSakit.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.pnlAccSakit.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccSakit.Size = New System.Drawing.Size(5, 66)
        Me.pnlAccSakit.Tag = "Sakit"
        Me.pnlAccSakit.Name = "pnlAccSakit"
        '
        Me.lblCapSakit.AutoSize = True
        Me.lblCapSakit.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblCapSakit.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapSakit.Location = New System.Drawing.Point(16, 8)
        Me.lblCapSakit.Text = "SAKIT"
        Me.lblCapSakit.Tag = "Sakit"
        Me.lblCapSakit.Name = "lblCapSakit"
        '
        Me.lblCountSakit.AutoSize = True
        Me.lblCountSakit.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblCountSakit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountSakit.Location = New System.Drawing.Point(15, 26)
        Me.lblCountSakit.Text = "0"
        Me.lblCountSakit.Tag = "Sakit"
        Me.lblCountSakit.Name = "lblCountSakit"
        '
        'pnlCardAlpa
        '
        Me.pnlCardAlpa.BackColor = System.Drawing.Color.White
        Me.pnlCardAlpa.Controls.Add(Me.lblCountAlpa)
        Me.pnlCardAlpa.Controls.Add(Me.lblCapAlpa)
        Me.pnlCardAlpa.Controls.Add(Me.pnlAccAlpa)
        Me.pnlCardAlpa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pnlCardAlpa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCardAlpa.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.pnlCardAlpa.Tag = "Alpa"
        Me.pnlCardAlpa.Name = "pnlCardAlpa"
        '
        Me.pnlAccAlpa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38)
        Me.pnlAccAlpa.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAccAlpa.Size = New System.Drawing.Size(5, 66)
        Me.pnlAccAlpa.Tag = "Alpa"
        Me.pnlAccAlpa.Name = "pnlAccAlpa"
        '
        Me.lblCapAlpa.AutoSize = True
        Me.lblCapAlpa.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblCapAlpa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCapAlpa.Location = New System.Drawing.Point(16, 8)
        Me.lblCapAlpa.Text = "ALPA"
        Me.lblCapAlpa.Tag = "Alpa"
        Me.lblCapAlpa.Name = "lblCapAlpa"
        '
        Me.lblCountAlpa.AutoSize = True
        Me.lblCountAlpa.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblCountAlpa.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCountAlpa.Location = New System.Drawing.Point(15, 26)
        Me.lblCountAlpa.Text = "0"
        Me.lblCountAlpa.Tag = "Alpa"
        Me.lblCountAlpa.Name = "lblCountAlpa"
        '
        'pnlFormCard
        '
        Me.pnlFormCard.BackColor = System.Drawing.Color.White
        Me.pnlFormCard.Controls.Add(Me.btnExportCsv)
        Me.pnlFormCard.Controls.Add(Me.btnBersihkan)
        Me.pnlFormCard.Controls.Add(Me.btnHapus)
        Me.pnlFormCard.Controls.Add(Me.btnUbah)
        Me.pnlFormCard.Controls.Add(Me.btnTambah)
        Me.pnlFormCard.Controls.Add(Me.txtKeterangan)
        Me.pnlFormCard.Controls.Add(Me.lblKeterangan)
        Me.pnlFormCard.Controls.Add(Me.cmbStatus)
        Me.pnlFormCard.Controls.Add(Me.lblStatus)
        Me.pnlFormCard.Controls.Add(Me.numPertemuan)
        Me.pnlFormCard.Controls.Add(Me.lblPertemuan)
        Me.pnlFormCard.Controls.Add(Me.dtpTanggal)
        Me.pnlFormCard.Controls.Add(Me.lblTanggal)
        Me.pnlFormCard.Controls.Add(Me.cmbMataKuliah)
        Me.pnlFormCard.Controls.Add(Me.lblMataKuliah)
        Me.pnlFormCard.Controls.Add(Me.cmbMahasiswa)
        Me.pnlFormCard.Controls.Add(Me.lblMahasiswa)
        Me.pnlFormCard.Controls.Add(Me.lblFormTitle)
        Me.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFormCard.Size = New System.Drawing.Size(905, 190)
        Me.pnlFormCard.Name = "pnlFormCard"
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblFormTitle.Location = New System.Drawing.Point(16, 10)
        Me.lblFormTitle.Text = "Form Input Kehadiran Mahasiswa"
        Me.lblFormTitle.Name = "lblFormTitle"
        '
        Me.lblMahasiswa.AutoSize = True
        Me.lblMahasiswa.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblMahasiswa.Location = New System.Drawing.Point(16, 36)
        Me.lblMahasiswa.Text = "Mahasiswa"
        Me.lblMahasiswa.Name = "lblMahasiswa"
        '
        Me.cmbMahasiswa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMahasiswa.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbMahasiswa.Location = New System.Drawing.Point(16, 54)
        Me.cmbMahasiswa.Size = New System.Drawing.Size(260, 24)
        Me.cmbMahasiswa.Name = "cmbMahasiswa"
        '
        Me.lblMataKuliah.AutoSize = True
        Me.lblMataKuliah.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblMataKuliah.Location = New System.Drawing.Point(290, 36)
        Me.lblMataKuliah.Text = "Mata Kuliah"
        Me.lblMataKuliah.Name = "lblMataKuliah"
        '
        Me.cmbMataKuliah.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMataKuliah.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbMataKuliah.Location = New System.Drawing.Point(290, 54)
        Me.cmbMataKuliah.Size = New System.Drawing.Size(250, 24)
        Me.cmbMataKuliah.Name = "cmbMataKuliah"
        '
        Me.lblTanggal.AutoSize = True
        Me.lblTanggal.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblTanggal.Location = New System.Drawing.Point(554, 36)
        Me.lblTanggal.Text = "Tanggal"
        Me.lblTanggal.Name = "lblTanggal"
        '
        Me.dtpTanggal.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpTanggal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggal.Location = New System.Drawing.Point(554, 54)
        Me.dtpTanggal.Size = New System.Drawing.Size(130, 24)
        Me.dtpTanggal.Name = "dtpTanggal"
        '
        Me.lblPertemuan.AutoSize = True
        Me.lblPertemuan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblPertemuan.Location = New System.Drawing.Point(698, 36)
        Me.lblPertemuan.Text = "Pertemuan"
        Me.lblPertemuan.Name = "lblPertemuan"
        '
        Me.numPertemuan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.numPertemuan.Location = New System.Drawing.Point(698, 54)
        Me.numPertemuan.Maximum = New Decimal(New Integer() {16, 0, 0, 0})
        Me.numPertemuan.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numPertemuan.Size = New System.Drawing.Size(75, 24)
        Me.numPertemuan.Value = New Decimal(New Integer() {14, 0, 0, 0})
        Me.numPertemuan.Name = "numPertemuan"
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(786, 36)
        Me.lblStatus.Text = "Status"
        Me.lblStatus.Name = "lblStatus"
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbStatus.Items.AddRange(New Object() {"Hadir", "Izin", "Sakit", "Alpa"})
        Me.cmbStatus.Location = New System.Drawing.Point(786, 54)
        Me.cmbStatus.Size = New System.Drawing.Size(100, 24)
        Me.cmbStatus.Name = "cmbStatus"
        '
        Me.lblKeterangan.AutoSize = True
        Me.lblKeterangan.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblKeterangan.Location = New System.Drawing.Point(16, 88)
        Me.lblKeterangan.Text = "Keterangan (Opsional)"
        Me.lblKeterangan.Name = "lblKeterangan"
        '
        Me.txtKeterangan.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtKeterangan.Location = New System.Drawing.Point(16, 106)
        Me.txtKeterangan.PlaceholderText = "Catatan kehadiran (contoh: surat izin, terlambat 10 menit)"
        Me.txtKeterangan.Size = New System.Drawing.Size(870, 24)
        Me.txtKeterangan.Name = "txtKeterangan"
        '
        Me.btnTambah.BackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambah.FlatAppearance.BorderSize = 0
        Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambah.ForeColor = System.Drawing.Color.White
        Me.btnTambah.Location = New System.Drawing.Point(16, 144)
        Me.btnTambah.Size = New System.Drawing.Size(120, 32)
        Me.btnTambah.Text = "Simpan Absen"
        Me.btnTambah.UseVisualStyleBackColor = False
        Me.btnTambah.Name = "btnTambah"
        '
        Me.btnUbah.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.btnUbah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUbah.FlatAppearance.BorderSize = 0
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUbah.ForeColor = System.Drawing.Color.White
        Me.btnUbah.Location = New System.Drawing.Point(146, 144)
        Me.btnUbah.Size = New System.Drawing.Size(110, 32)
        Me.btnUbah.Text = "Ubah"
        Me.btnUbah.UseVisualStyleBackColor = False
        Me.btnUbah.Name = "btnUbah"
        '
        Me.btnHapus.BackColor = System.Drawing.Color.FromArgb(220, 38, 38)
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.ForeColor = System.Drawing.Color.White
        Me.btnHapus.Location = New System.Drawing.Point(266, 144)
        Me.btnHapus.Size = New System.Drawing.Size(105, 32)
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        Me.btnHapus.Name = "btnHapus"
        '
        Me.btnBersihkan.BackColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.btnBersihkan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBersihkan.FlatAppearance.BorderSize = 0
        Me.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBersihkan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.btnBersihkan.Location = New System.Drawing.Point(381, 144)
        Me.btnBersihkan.Size = New System.Drawing.Size(105, 32)
        Me.btnBersihkan.Text = "Bersihkan"
        Me.btnBersihkan.UseVisualStyleBackColor = False
        Me.btnBersihkan.Name = "btnBersihkan"
        '
        Me.btnExportCsv.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportCsv.FlatAppearance.BorderSize = 0
        Me.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportCsv.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnExportCsv.ForeColor = System.Drawing.Color.White
        Me.btnExportCsv.Location = New System.Drawing.Point(751, 144)
        Me.btnExportCsv.Size = New System.Drawing.Size(135, 32)
        Me.btnExportCsv.Text = "Ekspor CSV"
        Me.btnExportCsv.UseVisualStyleBackColor = False
        Me.btnExportCsv.Name = "btnExportCsv"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvAbsensi)
        Me.pnlGridCard.Controls.Add(Me.pnlSearchBar)
        Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridCard.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlGridCard.Name = "pnlGridCard"
        '
        'pnlSearchBar
        '
        Me.pnlSearchBar.Controls.Add(Me.btnResetFilter)
        Me.pnlSearchBar.Controls.Add(Me.dtpSampai)
        Me.pnlSearchBar.Controls.Add(Me.dtpDari)
        Me.pnlSearchBar.Controls.Add(Me.chkFilterTanggal)
        Me.pnlSearchBar.Controls.Add(Me.cmbFilterStatus)
        Me.pnlSearchBar.Controls.Add(Me.lblFilterStatus)
        Me.pnlSearchBar.Controls.Add(Me.cmbFilterMk)
        Me.pnlSearchBar.Controls.Add(Me.lblFilterMk)
        Me.pnlSearchBar.Controls.Add(Me.txtCari)
        Me.pnlSearchBar.Controls.Add(Me.lblCari)
        Me.pnlSearchBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchBar.Size = New System.Drawing.Size(877, 42)
        Me.pnlSearchBar.Name = "pnlSearchBar"
        '
        Me.lblCari.AutoSize = True
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblCari.Location = New System.Drawing.Point(0, 10)
        Me.lblCari.Text = "Cari:"
        Me.lblCari.Name = "lblCari"
        '
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCari.Location = New System.Drawing.Point(36, 6)
        Me.txtCari.PlaceholderText = "NIM / Nama / MK..."
        Me.txtCari.Size = New System.Drawing.Size(150, 23)
        Me.txtCari.Name = "txtCari"
        '
        Me.lblFilterMk.AutoSize = True
        Me.lblFilterMk.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblFilterMk.Location = New System.Drawing.Point(194, 10)
        Me.lblFilterMk.Text = "MK:"
        Me.lblFilterMk.Name = "lblFilterMk"
        '
        Me.cmbFilterMk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterMk.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterMk.Location = New System.Drawing.Point(224, 6)
        Me.cmbFilterMk.Size = New System.Drawing.Size(150, 23)
        Me.cmbFilterMk.Name = "cmbFilterMk"
        '
        Me.lblFilterStatus.AutoSize = True
        Me.lblFilterStatus.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblFilterStatus.Location = New System.Drawing.Point(382, 10)
        Me.lblFilterStatus.Text = "Status:"
        Me.lblFilterStatus.Name = "lblFilterStatus"
        '
        Me.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Hadir", "Izin", "Sakit", "Alpa"})
        Me.cmbFilterStatus.Location = New System.Drawing.Point(428, 6)
        Me.cmbFilterStatus.Size = New System.Drawing.Size(86, 23)
        Me.cmbFilterStatus.Name = "cmbFilterStatus"
        '
        Me.chkFilterTanggal.AutoSize = True
        Me.chkFilterTanggal.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chkFilterTanggal.Location = New System.Drawing.Point(522, 9)
        Me.chkFilterTanggal.Text = "Tgl:"
        Me.chkFilterTanggal.Name = "chkFilterTanggal"
        '
        Me.dtpDari.Enabled = False
        Me.dtpDari.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDari.Location = New System.Drawing.Point(568, 6)
        Me.dtpDari.Size = New System.Drawing.Size(102, 23)
        Me.dtpDari.Name = "dtpDari"
        '
        Me.dtpSampai.Enabled = False
        Me.dtpSampai.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpSampai.Location = New System.Drawing.Point(676, 6)
        Me.dtpSampai.Size = New System.Drawing.Size(102, 23)
        Me.dtpSampai.Name = "dtpSampai"
        '
        Me.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetFilter.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.btnResetFilter.Location = New System.Drawing.Point(786, 5)
        Me.btnResetFilter.Size = New System.Drawing.Size(66, 25)
        Me.btnResetFilter.Text = "Reset"
        Me.btnResetFilter.UseVisualStyleBackColor = False
        Me.btnResetFilter.Name = "btnResetFilter"
        '
        'dgvAbsensi
        '
        Me.dgvAbsensi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvAbsensi.Name = "dgvAbsensi"
        '
        'FrmAbsensi
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.ClientSize = New System.Drawing.Size(905, 576)
        Me.Controls.Add(Me.pnlGridCard)
        Me.Controls.Add(Me.pnlFormCard)
        Me.Controls.Add(Me.tlpStats)
        Me.Name = "FrmAbsensi"
        Me.Text = "Pencatatan Absensi & Rekap Kehadiran"
        Me.tlpStats.ResumeLayout(False)
        Me.pnlCardHadir.ResumeLayout(False)
        Me.pnlCardHadir.PerformLayout()
        Me.pnlCardIzin.ResumeLayout(False)
        Me.pnlCardIzin.PerformLayout()
        Me.pnlCardSakit.ResumeLayout(False)
        Me.pnlCardSakit.PerformLayout()
        Me.pnlCardAlpa.ResumeLayout(False)
        Me.pnlCardAlpa.PerformLayout()
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        CType(Me.numPertemuan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridCard.ResumeLayout(False)
        CType(Me.dgvAbsensi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlSearchBar.ResumeLayout(False)
        Me.pnlSearchBar.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tlpStats As TableLayoutPanel
    Friend WithEvents pnlCardHadir As Panel
    Friend WithEvents pnlAccHadir As Panel
    Friend WithEvents lblCapHadir As Label
    Friend WithEvents lblCountHadir As Label
    Friend WithEvents pnlCardIzin As Panel
    Friend WithEvents pnlAccIzin As Panel
    Friend WithEvents lblCapIzin As Label
    Friend WithEvents lblCountIzin As Label
    Friend WithEvents pnlCardSakit As Panel
    Friend WithEvents pnlAccSakit As Panel
    Friend WithEvents lblCapSakit As Label
    Friend WithEvents lblCountSakit As Label
    Friend WithEvents pnlCardAlpa As Panel
    Friend WithEvents pnlAccAlpa As Panel
    Friend WithEvents lblCapAlpa As Label
    Friend WithEvents lblCountAlpa As Label
    Friend WithEvents pnlFormCard As Panel
    Friend WithEvents lblFormTitle As Label
    Friend WithEvents lblMahasiswa As Label
    Friend WithEvents cmbMahasiswa As ComboBox
    Friend WithEvents lblMataKuliah As Label
    Friend WithEvents cmbMataKuliah As ComboBox
    Friend WithEvents lblTanggal As Label
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents lblPertemuan As Label
    Friend WithEvents numPertemuan As NumericUpDown
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents txtKeterangan As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents pnlSearchBar As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterMk As Label
    Friend WithEvents cmbFilterMk As ComboBox
    Friend WithEvents lblFilterStatus As Label
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents chkFilterTanggal As CheckBox
    Friend WithEvents dtpDari As DateTimePicker
    Friend WithEvents dtpSampai As DateTimePicker
    Friend WithEvents btnResetFilter As Button
    Friend WithEvents dgvAbsensi As DataGridView
End Class

