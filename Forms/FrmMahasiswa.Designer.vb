<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMahasiswa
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
        Me.lblNim = New System.Windows.Forms.Label()
        Me.txtNim = New System.Windows.Forms.TextBox()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.lblProdi = New System.Windows.Forms.Label()
        Me.cmbProdi = New System.Windows.Forms.ComboBox()
        Me.lblAngkatan = New System.Windows.Forms.Label()
        Me.numAngkatan = New System.Windows.Forms.NumericUpDown()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblNoHp = New System.Windows.Forms.Label()
        Me.txtNoHp = New System.Windows.Forms.TextBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnUbah = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvMahasiswa = New System.Windows.Forms.DataGridView()
        Me.pnlSearchBar = New System.Windows.Forms.Panel()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblFilterProdi = New System.Windows.Forms.Label()
        Me.cmbFilterProdi = New System.Windows.Forms.ComboBox()
        Me.btnResetCari = New System.Windows.Forms.Button()
        Me.lblJumlahData = New System.Windows.Forms.Label()
        Me.pnlFormCard.SuspendLayout()
        CType(Me.numAngkatan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvMahasiswa, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlFormCard.Controls.Add(Me.txtNoHp)
        Me.pnlFormCard.Controls.Add(Me.lblNoHp)
        Me.pnlFormCard.Controls.Add(Me.txtEmail)
        Me.pnlFormCard.Controls.Add(Me.lblEmail)
        Me.pnlFormCard.Controls.Add(Me.numAngkatan)
        Me.pnlFormCard.Controls.Add(Me.lblAngkatan)
        Me.pnlFormCard.Controls.Add(Me.cmbProdi)
        Me.pnlFormCard.Controls.Add(Me.lblProdi)
        Me.pnlFormCard.Controls.Add(Me.txtNama)
        Me.pnlFormCard.Controls.Add(Me.lblNama)
        Me.pnlFormCard.Controls.Add(Me.txtNim)
        Me.pnlFormCard.Controls.Add(Me.lblNim)
        Me.pnlFormCard.Controls.Add(Me.lblFormTitle)
        Me.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFormCard.Size = New System.Drawing.Size(905, 200)
        Me.pnlFormCard.Name = "pnlFormCard"
        '
        'lblFormTitle
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblFormTitle.Location = New System.Drawing.Point(16, 12)
        Me.lblFormTitle.Text = "Input Data Mahasiswa"
        Me.lblFormTitle.Name = "lblFormTitle"
        '
        'lblNim
        '
        Me.lblNim.AutoSize = True
        Me.lblNim.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNim.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblNim.Location = New System.Drawing.Point(16, 42)
        Me.lblNim.Text = "NIM"
        Me.lblNim.Name = "lblNim"
        '
        'txtNim
        '
        Me.txtNim.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtNim.Location = New System.Drawing.Point(16, 60)
        Me.txtNim.PlaceholderText = "Contoh: 230101001"
        Me.txtNim.Size = New System.Drawing.Size(170, 25)
        Me.txtNim.Name = "txtNim"
        '
        'lblNama
        '
        Me.lblNama.AutoSize = True
        Me.lblNama.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNama.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblNama.Location = New System.Drawing.Point(200, 42)
        Me.lblNama.Text = "Nama Lengkap"
        Me.lblNama.Name = "lblNama"
        '
        'txtNama
        '
        Me.txtNama.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtNama.Location = New System.Drawing.Point(200, 60)
        Me.txtNama.PlaceholderText = "Masukkan nama mahasiswa"
        Me.txtNama.Size = New System.Drawing.Size(260, 25)
        Me.txtNama.Name = "txtNama"
        '
        'lblProdi
        '
        Me.lblProdi.AutoSize = True
        Me.lblProdi.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblProdi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblProdi.Location = New System.Drawing.Point(474, 42)
        Me.lblProdi.Text = "Program Studi"
        Me.lblProdi.Name = "lblProdi"
        '
        'cmbProdi
        '
        Me.cmbProdi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProdi.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.cmbProdi.Items.AddRange(New Object() {"Teknik Informatika", "Sistem Informasi", "Ilmu Komputer", "Teknik Komputer"})
        Me.cmbProdi.Location = New System.Drawing.Point(474, 60)
        Me.cmbProdi.Size = New System.Drawing.Size(210, 25)
        Me.cmbProdi.Name = "cmbProdi"
        '
        'lblAngkatan
        '
        Me.lblAngkatan.AutoSize = True
        Me.lblAngkatan.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblAngkatan.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblAngkatan.Location = New System.Drawing.Point(698, 42)
        Me.lblAngkatan.Text = "Angkatan"
        Me.lblAngkatan.Name = "lblAngkatan"
        '
        'numAngkatan
        '
        Me.numAngkatan.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.numAngkatan.Location = New System.Drawing.Point(698, 60)
        Me.numAngkatan.Maximum = New Decimal(New Integer() {2035, 0, 0, 0})
        Me.numAngkatan.Minimum = New Decimal(New Integer() {2015, 0, 0, 0})
        Me.numAngkatan.Size = New System.Drawing.Size(110, 25)
        Me.numAngkatan.Value = New Decimal(New Integer() {2024, 0, 0, 0})
        Me.numAngkatan.Name = "numAngkatan"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblEmail.Location = New System.Drawing.Point(16, 95)
        Me.lblEmail.Text = "Email Kampus"
        Me.lblEmail.Name = "lblEmail"
        '
        'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtEmail.Location = New System.Drawing.Point(16, 113)
        Me.txtEmail.PlaceholderText = "nama@kampus.ac.id"
        Me.txtEmail.Size = New System.Drawing.Size(340, 25)
        Me.txtEmail.Name = "txtEmail"
        '
        'lblNoHp
        '
        Me.lblNoHp.AutoSize = True
        Me.lblNoHp.Font = New System.Drawing.Font("Segoe UI", 8.75!, System.Drawing.FontStyle.Bold)
        Me.lblNoHp.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.lblNoHp.Location = New System.Drawing.Point(370, 95)
        Me.lblNoHp.Text = "No. HP / WhatsApp"
        Me.lblNoHp.Name = "lblNoHp"
        '
        'txtNoHp
        '
        Me.txtNoHp.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtNoHp.Location = New System.Drawing.Point(370, 113)
        Me.txtNoHp.PlaceholderText = "Contoh: 081234567890"
        Me.txtNoHp.Size = New System.Drawing.Size(250, 25)
        Me.txtNoHp.Name = "txtNoHp"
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
        Me.pnlGridCard.Controls.Add(Me.dgvMahasiswa)
        Me.pnlGridCard.Controls.Add(Me.pnlSearchBar)
        Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGridCard.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlGridCard.Name = "pnlGridCard"
        '
        'pnlSearchBar
        '
        Me.pnlSearchBar.Controls.Add(Me.lblJumlahData)
        Me.pnlSearchBar.Controls.Add(Me.btnResetCari)
        Me.pnlSearchBar.Controls.Add(Me.cmbFilterProdi)
        Me.pnlSearchBar.Controls.Add(Me.lblFilterProdi)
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
        Me.lblCari.Text = "Cari:"
        Me.lblCari.Name = "lblCari"
        '
        'txtCari
        '
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCari.Location = New System.Drawing.Point(42, 6)
        Me.txtCari.PlaceholderText = "NIM, nama, atau email..."
        Me.txtCari.Size = New System.Drawing.Size(240, 24)
        Me.txtCari.Name = "txtCari"
        '
        'lblFilterProdi
        '
        Me.lblFilterProdi.AutoSize = True
        Me.lblFilterProdi.Font = New System.Drawing.Font("Segoe UI", 9.25!, System.Drawing.FontStyle.Bold)
        Me.lblFilterProdi.Location = New System.Drawing.Point(296, 10)
        Me.lblFilterProdi.Text = "Prodi:"
        Me.lblFilterProdi.Name = "lblFilterProdi"
        '
        'cmbFilterProdi
        '
        Me.cmbFilterProdi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterProdi.Font = New System.Drawing.Font("Segoe UI", 9.25!)
        Me.cmbFilterProdi.Items.AddRange(New Object() {"Semua", "Teknik Informatika", "Sistem Informasi", "Ilmu Komputer", "Teknik Komputer"})
        Me.cmbFilterProdi.Location = New System.Drawing.Point(344, 6)
        Me.cmbFilterProdi.Size = New System.Drawing.Size(175, 24)
        Me.cmbFilterProdi.Name = "cmbFilterProdi"
        '
        'btnResetCari
        '
        Me.btnResetCari.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnResetCari.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResetCari.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetCari.Font = New System.Drawing.Font("Segoe UI", 8.75!)
        Me.btnResetCari.Location = New System.Drawing.Point(530, 5)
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
        Me.lblJumlahData.Text = "Total: 0 mahasiswa"
        Me.lblJumlahData.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblJumlahData.Name = "lblJumlahData"
        '
        'dgvMahasiswa
        '
        Me.dgvMahasiswa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvMahasiswa.Name = "dgvMahasiswa"
        '
        'FrmMahasiswa
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.ClientSize = New System.Drawing.Size(905, 576)
        Me.Controls.Add(Me.pnlGridCard)
        Me.Controls.Add(Me.pnlFormCard)
        Me.Name = "FrmMahasiswa"
        Me.Text = "Manajemen Data Mahasiswa"
        Me.pnlFormCard.ResumeLayout(False)
        Me.pnlFormCard.PerformLayout()
        CType(Me.numAngkatan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlGridCard.ResumeLayout(False)
        CType(Me.dgvMahasiswa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlSearchBar.ResumeLayout(False)
        Me.pnlSearchBar.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlFormCard As Panel
    Friend WithEvents lblFormTitle As Label
    Friend WithEvents lblNim As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblAngkatan As Label
    Friend WithEvents numAngkatan As NumericUpDown
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblNoHp As Label
    Friend WithEvents txtNoHp As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents pnlSearchBar As Panel
    Friend WithEvents lblCari As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblFilterProdi As Label
    Friend WithEvents cmbFilterProdi As ComboBox
    Friend WithEvents btnResetCari As Button
    Friend WithEvents lblJumlahData As Label
    Friend WithEvents dgvMahasiswa As DataGridView
End Class

