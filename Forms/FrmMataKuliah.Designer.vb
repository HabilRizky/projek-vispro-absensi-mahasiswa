<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMataKuliah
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
        Me.pnlFormCard = New System.Windows.Forms.Panel()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblKodeMk = New System.Windows.Forms.Label()
        Me.txtKodeMk = New System.Windows.Forms.TextBox()
        Me.lblNamaMk = New System.Windows.Forms.Label()
        Me.txtNamaMk = New System.Windows.Forms.TextBox()
        Me.lblSks = New System.Windows.Forms.Label()
        Me.numSks = New System.Windows.Forms.NumericUpDown()
        Me.lblSemester = New System.Windows.Forms.Label()
        Me.numSemester = New System.Windows.Forms.NumericUpDown()
        Me.lblDosen = New System.Windows.Forms.Label()
        Me.txtDosen = New System.Windows.Forms.TextBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvMataKuliah = New System.Windows.Forms.DataGridView()
        Me.pnlSearchBar = New System.Windows.Forms.Panel()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblFilterSem = New System.Windows.Forms.Label()
        Me.cmbFilterSemester = New System.Windows.Forms.ComboBox()
        Me.btnResetCari = New System.Windows.Forms.Button()
        Me.lblJumlahData = New System.Windows.Forms.Label()
        Me.pnlFormCard.SuspendLayout()
        CType(Me.numSks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numSemester, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvMataKuliah, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlSearchBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlFormCard
        '
        Me.pnlFormCard.BackColor = System.Drawing.Color.White
        Me.pnlFormCard.Controls.Add(Me.btnBersihkan)
        Me.pnlFormCard.Controls.Add(Me.btnHapus)
        Me.pnlFormCard.Controls.Add(Me.btnUbah)
        Me.pnlFormCard.Controls.Add(Me.btnTambah)
        Me.pnlFormCard.Controls.Add(Me.txtDosen)
        Me.pnlFormCard.Controls.Add(Me.lblDosen)
        Me.pnlFormCard.Controls.Add(Me.numSemester)
        Me.pnlFormCard.Controls.Add(Me.lblSemester)
        Me.pnlFormCard.Controls.Add(Me.numSks)
        Me.pnlFormCard.Controls.Add(Me.lblSks)
        Me.pnlFormCard.Controls.Add(Me.txtNamaMk)
        Me.pnlFormCard.Controls.Add(Me.lblNamaMk)
        Me.pnlFormCard.Controls.Add(Me.txtKodeMk)
        Me.pnlFormCard.Controls.Add(Me.lblKodeMk)
        Me.pnlFormCard.Controls.Add(Me.lblFormTitle)
        Me.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFormCard.Size = New System.Drawing.Size(905, 198)
        Me.pnlFormCard.Name = "pnlFormCard"
        '
        'lblFormTitle
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblFormTitle.Location = New System.Drawing.Point(16, 12)
        Me.lblFormTitle.Text = "Input Data Mata Kuliah"
        Me.lblFormTitle.Name = "lblFormTitle"
        '
        'lblKodeMk
        '
        Me.lblKodeMk.AutoSize = True
        Me.lblKodeMk.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblKodeMk.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblKodeMk.Location = New System.Drawing.Point(16, 42)
        Me.lblKodeMk.Text = "Kode MK"
        Me.lblKodeMk.Name = "lblKodeMk"
        '
        'txtKodeMk
        '
        Me.txtKodeMk.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtKodeMk.Location = New System.Drawing.Point(16, 60)
        Me.txtKodeMk.PlaceholderText = "Contoh: IF301"
        Me.txtKodeMk.Size = New System.Drawing.Size(145, 25)
        Me.txtKodeMk.Name = "txtKodeMk"
        '
        'lblNamaMk
        '
        Me.lblNamaMk.AutoSize = True
        Me.lblNamaMk.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNamaMk.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblNamaMk.Location = New System.Drawing.Point(176, 42)
        Me.lblNamaMk.Text = "Nama Mata Kuliah"
        Me.lblNamaMk.Name = "lblNamaMk"
        '
        'txtNamaMk
        '
        Me.txtNamaMk.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtNamaMk.Location = New System.Drawing.Point(176, 60)
        Me.txtNamaMk.PlaceholderText = "Contoh: Pemrograman Visual"
        Me.txtNamaMk.Size = New System.Drawing.Size(340, 25)
        Me.txtNamaMk.Name = "txtNamaMk"
        '
        'lblSks
        '
        Me.lblSks.AutoSize = True
        Me.lblSks.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblSks.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblSks.Location = New System.Drawing.Point(532, 42)
        Me.lblSks.Text = "SKS"
        Me.lblSks.Name = "lblSks"
        '
        'numSks
        '
        Me.numSks.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.numSks.Location = New System.Drawing.Point(532, 60)
        Me.numSks.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        Me.numSks.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numSks.Size = New System.Drawing.Size(90, 25)
        Me.numSks.Value = New Decimal(New Integer() {3, 0, 0, 0})
        Me.numSks.Name = "numSks"
        '
        'lblSemester
        '
        Me.lblSemester.AutoSize = True
        Me.lblSemester.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblSemester.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblSemester.Location = New System.Drawing.Point(638, 42)
        Me.lblSemester.Text = "Semester"
        Me.lblSemester.Name = "lblSemester"
        '
        'numSemester
        '
        Me.numSemester.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.numSemester.Location = New System.Drawing.Point(638, 60)
        Me.numSemester.Maximum = New Decimal(New Integer() {8, 0, 0, 0})
        Me.numSemester.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numSemester.Size = New System.Drawing.Size(95, 25)
        Me.numSemester.Value = New Decimal(New Integer() {5, 0, 0, 0})
        Me.numSemester.Name = "numSemester"
        '
        'lblDosen
        '
        Me.lblDosen.AutoSize = True
        Me.lblDosen.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblDosen.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblDosen.Location = New System.Drawing.Point(16, 95)
        Me.lblDosen.Text = "Dosen Pengampu"
        Me.lblDosen.Name = "lblDosen"
        '
        'txtDosen
        '
        Me.txtDosen.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtDosen.Location = New System.Drawing.Point(16, 113)
        Me.txtDosen.PlaceholderText = "Nama lengkap dosen beserta gelar"
        Me.txtDosen.Size = New System.Drawing.Size(500, 25)
        Me.txtDosen.Name = "txtDosen"
        '
        'btnTambah
        '
        Me.btnTambah.BackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambah.FlatAppearance.BorderSize = 0
        Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambah.ForeColor = System.Drawing.Color.White
        Me.btnTambah.Location = New System.Drawing.Point(16, 152)
        Me.btnTambah.Size = New System.Drawing.Size(115, 32)
        Me.btnTambah.Text = "Tambah"
        Me.btnTambah.UseVisualStyleBackColor = False
        Me.btnTambah.Name = "btnTambah"
        '
        'btnUbah
        '
        Me.btnUbah.BackColor = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.btnUbah.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUbah.FlatAppearance.BorderSize = 0
        Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUbah.ForeColor = System.Drawing.Color.White
        Me.btnUbah.Location = New System.Drawing.Point(141, 152)
        Me.btnUbah.Size = New System.Drawing.Size(115, 32)
        Me.btnUbah.Text = "Ubah"
        Me.btnUbah.UseVisualStyleBackColor = False
        Me.btnUbah.Name = "btnUbah"
        '
        'btnHapus
        '
        Me.btnHapus.BackColor = System.Drawing.Color.FromArgb(220, 38, 38)
        Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapus.ForeColor = System.Drawing.Color.White
        Me.btnHapus.Location = New System.Drawing.Point(266, 152)
        Me.btnHapus.Size = New System.Drawing.Size(115, 32)
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        Me.btnHapus.Name = "btnHapus"
        '
        'btnBersihkan
        '
        Me.btnBersihkan.BackColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.btnBersihkan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBersihkan.FlatAppearance.BorderSize = 0
        Me.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBersihkan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.btnBersihkan.Location = New System.Drawing.Point(391, 152)
        Me.btnBersihkan.Size = New System.Drawing.Size(115, 32)
        Me.btnBersihkan.Text = "Bersihkan"
        Me.btnBersihkan.UseVisualStyleBackColor = False
        Me.btnBersihkan.Name = "btnBersihkan"
        '
        'pnlGridCard
        '
        Me.pnlGridCard.BackColor = System.Drawing.Color.White
        Me.pnlGridCard.Controls.Add(Me.dgvMataKuliah)
        Me.pnlGridCard.Controls.Add(Me.pnlSearchBar)
        Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridCard.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlGridCard.Name = "pnlGridCard"
        '
        'pnlSearchBar
        '
        Me.pnlSearchBar.Controls.Add(Me.lblJumlahData)
        Me.pnlSearchBar.Controls.Add(Me.btnResetCari)
        Me.pnlSearchBar.Controls.Add(Me.cmbFilterSemester)
        Me.pnlSearchBar.Controls.Add(Me.lblFilterSem)
        Me.pnlSearchBar.Controls.Add(Me.txtCari)
        Me.pnlSearchBar.Controls.Add(Me.lblCari)
        Me.pnlSearchBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlSearchBar.Size = New System.Drawing.Size(873, 44)
        Me.pnlSearchBar.Name = "pnlSearchBar"
        '
        'lblCari
        '
        Me.lblCari.AutoSize = True
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 9.25!, System.Drawing.FontStyle.Bold)
        Me.lblCari.Location = New System.Drawing.Point(0, 10)
        Me.lblCari.Text = "Cari MK:"
        Me.lblCari.Name = "lblCari"
        '
        'txtCari
        '
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCari.Location = New System.Drawing.Point(64, 6)
        Me.txtCari.PlaceholderText = "Kode, nama mata kuliah, atau dosen..."
        Me.txtCari.Size = New System.Drawing.Size(260, 24)
        Me.txtCari.Name = "txtCari"
        '
        'lblFilterSem
        '
        Me.lblFilterSem.AutoSize = True
        Me.lblFilterSem.Font = New System.Drawing.Font("Segoe UI", 9.25!, System.Drawing.FontStyle.Bold)
        Me.lblFilterSem.Location = New System.Drawing.Point(338, 10)
        Me.lblFilterSem.Text = "Semester:"
        Me.lblFilterSem.Name = "lblFilterSem"
        '
        'cmbFilterSemester
        '
        Me.cmbFilterSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterSemester.Font = New System.Drawing.Font("Segoe UI", 9.25!)
        Me.cmbFilterSemester.Items.AddRange(New Object() {"Semua", "1", "2", "3", "4", "5", "6", "7", "8"})
        Me.cmbFilterSemester.Location = New System.Drawing.Point(412, 6)
        Me.cmbFilterSemester.Size = New System.Drawing.Size(95, 24)
        Me.cmbFilterSemester.Name = "cmbFilterSemester"
        '
        'btnResetCari
        '
        Me.btnResetCari.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnResetCari.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResetCari.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetCari.Font = New System.Drawing.Font("Segoe UI", 8.75!)
        Me.btnResetCari.Location = New System.Drawing.Point(518, 5)
        Me.btnResetCari.Size = New System.Drawing.Size(75, 26)
        Me.btnResetCari.Text = "Reset"
        Me.btnResetCari.UseVisualStyleBackColor = False
        Me.btnResetCari.Name = "btnResetCari"
        '
        'lblJumlahData
        '
        Me.lblJumlahData.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJumlahData.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahData.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblJumlahData.Location = New System.Drawing.Point(650, 10)
        Me.lblJumlahData.Size = New System.Drawing.Size(220, 18)
        Me.lblJumlahData.Text = "Total: 0 mata kuliah"
        Me.lblJumlahData.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblJumlahData.Name = "lblJumlahData"
        '
        'dgvMataKuliah
        '
        Me.dgvMataKuliah.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvMataKuliah.Name = "dgvMataKuliah"
        '
        'FrmMataKuliah
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.ClientSize = New System.Drawing.Size(905, 576)
        Me.Controls.Add(Me.pnlGridCard)
        Me.Controls.Add(Me.pnlFormCard)
        Me.Name = "FrmMataKuliah"
        Me.Text = "Manajemen Data Mata Kuliah"
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        CType(Me.numSks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numSemester, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridCard.ResumeLayout(False)
        CType(Me.dgvMataKuliah, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlSearchBar.ResumeLayout(False)
        Me.pnlSearchBar.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlFormCard As Panel
    Friend WithEvents lblFormTitle As Label
    Friend WithEvents lblKodeMk As Label
    Friend WithEvents txtKodeMk As TextBox
    Friend WithEvents lblNamaMk As Label
    Friend WithEvents txtNamaMk As TextBox
    Friend WithEvents lblSks As Label
    Friend WithEvents numSks As NumericUpDown
    Friend WithEvents lblSemester As Label
    Friend WithEvents numSemester As NumericUpDown
    Friend WithEvents lblDosen As Label
    Friend WithEvents txtDosen As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents pnlSearchBar As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterSem As Label
    Friend WithEvents cmbFilterSemester As ComboBox
    Friend WithEvents btnResetCari As Button
    Friend WithEvents lblJumlahData As Label
    Friend WithEvents dgvMataKuliah As DataGridView
End Class

