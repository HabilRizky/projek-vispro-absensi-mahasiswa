<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRegister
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
        Me.pnlBanner = New System.Windows.Forms.Panel()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.txtNamaLengkap = New System.Windows.Forms.TextBox()
        Me.lblNim = New System.Windows.Forms.Label()
        Me.txtNim = New System.Windows.Forms.TextBox()
        Me.lblProdi = New System.Windows.Forms.Label()
        Me.cmbProdi = New System.Windows.Forms.ComboBox()
        Me.lblAngkatan = New System.Windows.Forms.Label()
        Me.numAngkatan = New System.Windows.Forms.NumericUpDown()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblKonfirmasi = New System.Windows.Forms.Label()
        Me.txtKonfirmasiPassword = New System.Windows.Forms.TextBox()
        Me.chkShowPassword = New System.Windows.Forms.CheckBox()
        Me.btnDaftar = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.pnlBanner.SuspendLayout()
        CType(Me.numAngkatan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlBanner
        '
        Me.pnlBanner.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.pnlBanner.Controls.Add(Me.lblSubtitle)
        Me.pnlBanner.Controls.Add(Me.lblTitle)
        Me.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBanner.Location = New System.Drawing.Point(0, 0)
        Me.pnlBanner.Name = "pnlBanner"
        Me.pnlBanner.Size = New System.Drawing.Size(454, 82)
        Me.pnlBanner.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.5!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(24, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(256, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "DAFTAR AKUN MAHASISWA"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblSubtitle.Location = New System.Drawing.Point(25, 46)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(330, 15)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Buat akun login sekaligus mendaftar pada data mahasiswa"
        '
        'lblNama
        '
        Me.lblNama.AutoSize = True
        Me.lblNama.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNama.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblNama.Location = New System.Drawing.Point(26, 98)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(92, 15)
        Me.lblNama.TabIndex = 1
        Me.lblNama.Text = "Nama Lengkap"
        '
        'txtNamaLengkap
        '
        Me.txtNamaLengkap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNamaLengkap.Location = New System.Drawing.Point(26, 118)
        Me.txtNamaLengkap.Name = "txtNamaLengkap"
        Me.txtNamaLengkap.PlaceholderText = "Masukkan nama lengkap mahasiswa"
        Me.txtNamaLengkap.Size = New System.Drawing.Size(400, 25)
        Me.txtNamaLengkap.TabIndex = 2
        '
        'lblNim
        '
        Me.lblNim.AutoSize = True
        Me.lblNim.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNim.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblNim.Location = New System.Drawing.Point(26, 154)
        Me.lblNim.Name = "lblNim"
        Me.lblNim.Size = New System.Drawing.Size(32, 15)
        Me.lblNim.TabIndex = 3
        Me.lblNim.Text = "NIM"
        '
        'txtNim
        '
        Me.txtNim.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNim.Location = New System.Drawing.Point(26, 174)
        Me.txtNim.Name = "txtNim"
        Me.txtNim.PlaceholderText = "Contoh: 240101010"
        Me.txtNim.Size = New System.Drawing.Size(192, 25)
        Me.txtNim.TabIndex = 4
        '
        'lblAngkatan
        '
        Me.lblAngkatan.AutoSize = True
        Me.lblAngkatan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblAngkatan.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblAngkatan.Location = New System.Drawing.Point(234, 154)
        Me.lblAngkatan.Name = "lblAngkatan"
        Me.lblAngkatan.Size = New System.Drawing.Size(64, 15)
        Me.lblAngkatan.TabIndex = 5
        Me.lblAngkatan.Text = "Angkatan"
        '
        'numAngkatan
        '
        Me.numAngkatan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.numAngkatan.Location = New System.Drawing.Point(234, 174)
        Me.numAngkatan.Maximum = New Decimal(New Integer() {2035, 0, 0, 0})
        Me.numAngkatan.Minimum = New Decimal(New Integer() {2015, 0, 0, 0})
        Me.numAngkatan.Name = "numAngkatan"
        Me.numAngkatan.Size = New System.Drawing.Size(192, 25)
        Me.numAngkatan.TabIndex = 6
        Me.numAngkatan.Value = New Decimal(New Integer() {2024, 0, 0, 0})
        '
        'lblProdi
        '
        Me.lblProdi.AutoSize = True
        Me.lblProdi.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblProdi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblProdi.Location = New System.Drawing.Point(26, 210)
        Me.lblProdi.Name = "lblProdi"
        Me.lblProdi.Size = New System.Drawing.Size(88, 15)
        Me.lblProdi.TabIndex = 7
        Me.lblProdi.Text = "Program Studi"
        '
        'cmbProdi
        '
        Me.cmbProdi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProdi.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbProdi.FormattingEnabled = True
        Me.cmbProdi.Items.AddRange(New Object() {"Teknik Informatika", "Sistem Informasi", "Ilmu Komputer", "Teknik Komputer"})
        Me.cmbProdi.Location = New System.Drawing.Point(26, 230)
        Me.cmbProdi.Name = "cmbProdi"
        Me.cmbProdi.Size = New System.Drawing.Size(400, 25)
        Me.cmbProdi.TabIndex = 8
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblUsername.Location = New System.Drawing.Point(26, 266)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(66, 15)
        Me.lblUsername.TabIndex = 9
        Me.lblUsername.Text = "Username"
        '
        'txtUsername
        '
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtUsername.Location = New System.Drawing.Point(26, 286)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PlaceholderText = "Minimal 4 karakter tanpa spasi"
        Me.txtUsername.Size = New System.Drawing.Size(400, 25)
        Me.txtUsername.TabIndex = 10
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblPassword.Location = New System.Drawing.Point(26, 322)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(62, 15)
        Me.lblPassword.TabIndex = 11
        Me.lblPassword.Text = "Password"
        '
        'txtPassword
        '
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPassword.Location = New System.Drawing.Point(26, 342)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PlaceholderText = "Minimal 6 karakter"
        Me.txtPassword.Size = New System.Drawing.Size(192, 25)
        Me.txtPassword.TabIndex = 12
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'lblKonfirmasi
        '
        Me.lblKonfirmasi.AutoSize = True
        Me.lblKonfirmasi.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblKonfirmasi.Location = New System.Drawing.Point(234, 322)
        Me.lblKonfirmasi.Name = "lblKonfirmasi"
        Me.lblKonfirmasi.Size = New System.Drawing.Size(128, 15)
        Me.lblKonfirmasi.TabIndex = 13
        Me.lblKonfirmasi.Text = "Konfirmasi Password"
        '
        'txtKonfirmasiPassword
        '
        Me.txtKonfirmasiPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtKonfirmasiPassword.Location = New System.Drawing.Point(234, 342)
        Me.txtKonfirmasiPassword.Name = "txtKonfirmasiPassword"
        Me.txtKonfirmasiPassword.PlaceholderText = "Ulangi password"
        Me.txtKonfirmasiPassword.Size = New System.Drawing.Size(192, 25)
        Me.txtKonfirmasiPassword.TabIndex = 14
        Me.txtKonfirmasiPassword.UseSystemPasswordChar = True
        '
        'chkShowPassword
        '
        Me.chkShowPassword.AutoSize = True
        Me.chkShowPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105)
        Me.chkShowPassword.Location = New System.Drawing.Point(26, 376)
        Me.chkShowPassword.Name = "chkShowPassword"
        Me.chkShowPassword.Size = New System.Drawing.Size(134, 19)
        Me.chkShowPassword.TabIndex = 15
        Me.chkShowPassword.Text = "Tampilkan Password"
        Me.chkShowPassword.UseVisualStyleBackColor = True
        '
        'btnDaftar
        '
        Me.btnDaftar.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.btnDaftar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDaftar.FlatAppearance.BorderSize = 0
        Me.btnDaftar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaftar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDaftar.ForeColor = System.Drawing.Color.White
        Me.btnDaftar.Location = New System.Drawing.Point(26, 410)
        Me.btnDaftar.Name = "btnDaftar"
        Me.btnDaftar.Size = New System.Drawing.Size(270, 38)
        Me.btnDaftar.TabIndex = 16
        Me.btnDaftar.Text = "Daftar Sekarang"
        Me.btnDaftar.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.BackColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.btnBatal.Location = New System.Drawing.Point(306, 410)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(120, 38)
        Me.btnBatal.TabIndex = 17
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'FrmRegister
        '
        Me.AcceptButton = Me.btnDaftar
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btnBatal
        Me.ClientSize = New System.Drawing.Size(454, 470)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnDaftar)
        Me.Controls.Add(Me.chkShowPassword)
        Me.Controls.Add(Me.txtKonfirmasiPassword)
        Me.Controls.Add(Me.lblKonfirmasi)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.cmbProdi)
        Me.Controls.Add(Me.lblProdi)
        Me.Controls.Add(Me.numAngkatan)
        Me.Controls.Add(Me.lblAngkatan)
        Me.Controls.Add(Me.txtNim)
        Me.Controls.Add(Me.lblNim)
        Me.Controls.Add(Me.txtNamaLengkap)
        Me.Controls.Add(Me.lblNama)
        Me.Controls.Add(Me.pnlBanner)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Daftar Akun Mahasiswa — Sistem Absensi Mahasiswa"
        Me.pnlBanner.ResumeLayout(False)
        Me.pnlBanner.PerformLayout()
        CType(Me.numAngkatan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlBanner As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNamaLengkap As TextBox
    Friend WithEvents lblNim As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents lblProdi As Label
    Friend WithEvents cmbProdi As ComboBox
    Friend WithEvents lblAngkatan As Label
    Friend WithEvents numAngkatan As NumericUpDown
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblKonfirmasi As Label
    Friend WithEvents txtKonfirmasiPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnDaftar As Button
    Friend WithEvents btnBatal As Button
End Class

