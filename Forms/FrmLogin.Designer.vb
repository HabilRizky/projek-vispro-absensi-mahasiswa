<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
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
        Me.lblAppSubtitle = New System.Windows.Forms.Label()
        Me.lblAppTitle = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.chkShowPassword = New System.Windows.Forms.CheckBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.btnDaftarAkun = New System.Windows.Forms.Button()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.lblDemoHint = New System.Windows.Forms.Label()
        Me.lblDbStatus = New System.Windows.Forms.Label()
        Me.btnInitDb = New System.Windows.Forms.Button()
        Me.pnlBanner.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlBanner
        '
        Me.pnlBanner.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.pnlBanner.Controls.Add(Me.lblAppSubtitle)
        Me.pnlBanner.Controls.Add(Me.lblAppTitle)
        Me.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBanner.Location = New System.Drawing.Point(0, 0)
        Me.pnlBanner.Name = "pnlBanner"
        Me.pnlBanner.Size = New System.Drawing.Size(444, 92)
        Me.pnlBanner.TabIndex = 0
        '
        'lblAppTitle
        '
        Me.lblAppTitle.AutoSize = True
        Me.lblAppTitle.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblAppTitle.ForeColor = System.Drawing.Color.White
        Me.lblAppTitle.Location = New System.Drawing.Point(24, 20)
        Me.lblAppTitle.Name = "lblAppTitle"
        Me.lblAppTitle.Size = New System.Drawing.Size(296, 25)
        Me.lblAppTitle.TabIndex = 0
        Me.lblAppTitle.Text = "SISTEM ABSENSI MAHASISWA"
        '
        'lblAppSubtitle
        '
        Me.lblAppSubtitle.AutoSize = True
        Me.lblAppSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblAppSubtitle.Location = New System.Drawing.Point(25, 52)
        Me.lblAppSubtitle.Name = "lblAppSubtitle"
        Me.lblAppSubtitle.Size = New System.Drawing.Size(276, 17)
        Me.lblAppSubtitle.TabIndex = 1
        Me.lblAppSubtitle.Text = "Masuk untuk mengelola kehadiran perkuliahan"
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblUsername.Location = New System.Drawing.Point(28, 114)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(72, 17)
        Me.lblUsername.TabIndex = 1
        Me.lblUsername.Text = "Username"
        '
        'txtUsername
        '
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtUsername.Location = New System.Drawing.Point(28, 136)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PlaceholderText = "Masukkan username (contoh: admin)"
        Me.txtUsername.Size = New System.Drawing.Size(388, 26)
        Me.txtUsername.TabIndex = 2
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
        Me.lblPassword.Location = New System.Drawing.Point(28, 178)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(68, 17)
        Me.lblPassword.TabIndex = 3
        Me.lblPassword.Text = "Password"
        '
        'txtPassword
        '
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPassword.Location = New System.Drawing.Point(28, 200)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PlaceholderText = "Masukkan password"
        Me.txtPassword.Size = New System.Drawing.Size(388, 26)
        Me.txtPassword.TabIndex = 4
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'chkShowPassword
        '
        Me.chkShowPassword.AutoSize = True
        Me.chkShowPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105)
        Me.chkShowPassword.Location = New System.Drawing.Point(28, 234)
        Me.chkShowPassword.Name = "chkShowPassword"
        Me.chkShowPassword.Size = New System.Drawing.Size(134, 19)
        Me.chkShowPassword.TabIndex = 5
        Me.chkShowPassword.Text = "Tampilkan Password"
        Me.chkShowPassword.UseVisualStyleBackColor = True
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(79, 70, 229)
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.Location = New System.Drawing.Point(28, 270)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(148, 38)
        Me.btnLogin.TabIndex = 6
        Me.btnLogin.Text = "Masuk"
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'btnDaftarAkun
        '
        Me.btnDaftarAkun.BackColor = System.Drawing.Color.FromArgb(22, 163, 74)
        Me.btnDaftarAkun.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDaftarAkun.FlatAppearance.BorderSize = 0
        Me.btnDaftarAkun.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaftarAkun.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDaftarAkun.ForeColor = System.Drawing.Color.White
        Me.btnDaftarAkun.Location = New System.Drawing.Point(186, 270)
        Me.btnDaftarAkun.Name = "btnDaftarAkun"
        Me.btnDaftarAkun.Size = New System.Drawing.Size(130, 38)
        Me.btnDaftarAkun.TabIndex = 7
        Me.btnDaftarAkun.Text = "Daftar Akun"
        Me.btnDaftarAkun.UseVisualStyleBackColor = False
        '
        'btnKeluar
        '
        Me.btnKeluar.BackColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKeluar.FlatAppearance.BorderSize = 0
        Me.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeluar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnKeluar.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        Me.btnKeluar.Location = New System.Drawing.Point(326, 270)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(90, 38)
        Me.btnKeluar.TabIndex = 8
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.UseVisualStyleBackColor = False
        '
        'lblDemoHint
        '
        Me.lblDemoHint.AutoSize = True
        Me.lblDemoHint.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Italic)
        Me.lblDemoHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblDemoHint.Location = New System.Drawing.Point(28, 322)
        Me.lblDemoHint.Name = "lblDemoHint"
        Me.lblDemoHint.Size = New System.Drawing.Size(291, 15)
        Me.lblDemoHint.TabIndex = 9
        Me.lblDemoHint.Text = "Akun demo: admin / admin123  atau  dosen / dosen123"
        '
        'lblDbStatus
        '
        Me.lblDbStatus.AutoSize = True
        Me.lblDbStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblDbStatus.Location = New System.Drawing.Point(28, 354)
        Me.lblDbStatus.Name = "lblDbStatus"
        Me.lblDbStatus.Size = New System.Drawing.Size(185, 15)
        Me.lblDbStatus.TabIndex = 10
        Me.lblDbStatus.Text = "Status DB: Memeriksa koneksi..."
        '
        'btnInitDb
        '
        Me.btnInitDb.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnInitDb.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInitDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInitDb.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.btnInitDb.Location = New System.Drawing.Point(306, 347)
        Me.btnInitDb.Name = "btnInitDb"
        Me.btnInitDb.Size = New System.Drawing.Size(110, 28)
        Me.btnInitDb.TabIndex = 11
        Me.btnInitDb.Text = "Inisialisasi DB"
        Me.btnInitDb.UseVisualStyleBackColor = False
        '
        'FrmLogin
        '
        Me.AcceptButton = Me.btnLogin
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btnKeluar
        Me.ClientSize = New System.Drawing.Size(444, 392)
        Me.Controls.Add(Me.btnInitDb)
        Me.Controls.Add(Me.lblDbStatus)
        Me.Controls.Add(Me.lblDemoHint)
        Me.Controls.Add(Me.btnKeluar)
        Me.Controls.Add(Me.btnDaftarAkun)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.chkShowPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.pnlBanner)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login — Sistem Absensi Mahasiswa"
        Me.pnlBanner.ResumeLayout(False)
        Me.pnlBanner.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlBanner As Panel
    Friend WithEvents lblAppTitle As Label
    Friend WithEvents lblAppSubtitle As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnDaftarAkun As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents lblDemoHint As Label
    Friend WithEvents lblDbStatus As Label
    Friend WithEvents btnInitDb As Button
End Class

