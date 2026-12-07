''' <summary>
''' Form Absensi Massal (Presensi Per Kelas Sekaligus) — input kehadiran seluruh mahasiswa dalam satu sesi pertemuan.
''' </summary>
Public Class FrmAbsensiMassal
    Inherits Form

    Private ReadOnly _absensiRepo As New AbsensiRepository()
    Private ReadOnly _mhsRepo As New MahasiswaRepository()
    Private ReadOnly _mkRepo As New MataKuliahRepository()
    Private ReadOnly _initialIdMk As Integer

    Private _isInitializing As Boolean = True

    Private pnlConfig As Panel
    Private lblMk As Label
    Private cmbMataKuliah As ComboBox
    Private lblTanggal As Label
    Private dtpTanggal As DateTimePicker
    Private lblPertemuan As Label
    Private numPertemuan As NumericUpDown
    Private lblProdi As Label
    Private cmbProdi As ComboBox
    Private btnMuatKelas As Button

    Private pnlActions As Panel
    Private btnSemuaHadir As Button
    Private btnSemuaIzin As Button
    Private btnSemuaAlpa As Button
    Private lblRingkasan As Label
    Private btnSimpanKelas As Button

    Private pnlGridCard As Panel
    Private dgvMassal As DataGridView

    Public Sub New(Optional initialIdMk As Integer = 0)
        _initialIdMk = initialIdMk
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiHelper.BackgroundColor
        Me.ClientSize = New Size(905, 576)
        Me.Name = "FrmAbsensiMassal"
        Me.Text = "Absensi Massal Per Kelas"

        pnlConfig = New Panel() With {
            .BackColor = Color.White,
            .Dock = DockStyle.Top,
            .Size = New Size(905, 132)
        }

        Dim lblTitle As New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = UiHelper.TextPrimaryColor,
            .Location = New Point(16, 10),
            .Text = "Pengaturan Sesi Presensi Kelas (Absensi Massal)"
        }

        lblMk = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Color.FromArgb(51, 65, 85), .Location = New Point(16, 36), .Text = "Mata Kuliah"}
        cmbMataKuliah = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.5F), .Location = New Point(16, 54), .Size = New Size(280, 24)}

        lblTanggal = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Color.FromArgb(51, 65, 85), .Location = New Point(310, 36), .Text = "Tanggal"}
        dtpTanggal = New DateTimePicker() With {.Font = New Font("Segoe UI", 9.5F), .Format = DateTimePickerFormat.Short, .Location = New Point(310, 54), .Size = New Size(125, 24)}

        lblPertemuan = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Color.FromArgb(51, 65, 85), .Location = New Point(448, 36), .Text = "Pertemuan"}
        numPertemuan = New NumericUpDown() With {.Font = New Font("Segoe UI", 9.5F), .Location = New Point(448, 54), .Minimum = 1, .Maximum = 16, .Value = 14, .Size = New Size(72, 24)}

        lblProdi = New Label() With {.AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Color.FromArgb(51, 65, 85), .Location = New Point(534, 36), .Text = "Filter Prodi"}
        cmbProdi = New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.5F), .Location = New Point(534, 54), .Size = New Size(185, 24)}
        cmbProdi.Items.AddRange(New Object() {"Semua", "Teknik Informatika", "Sistem Informasi", "Ilmu Komputer", "Teknik Komputer"})

        btnMuatKelas = UiHelper.CreateFlatButton("Muat Kelas", UiHelper.SidebarColor, Color.White, 118, 28)
        btnMuatKelas.Location = New Point(732, 52)

        pnlActions = New Panel() With {
            .Dock = DockStyle.Bottom,
            .Size = New Size(905, 44),
            .BackColor = Color.FromArgb(248, 250, 252)
        }

        btnSemuaHadir = UiHelper.CreateFlatButton("Semua Hadir", UiHelper.SuccessColor, Color.White, 114, 30)
        btnSemuaHadir.Location = New Point(16, 7)

        btnSemuaIzin = UiHelper.CreateFlatButton("Semua Izin", UiHelper.InfoColor, Color.White, 102, 30)
        btnSemuaIzin.Location = New Point(138, 7)

        btnSemuaAlpa = UiHelper.CreateFlatButton("Semua Alpa", UiHelper.DangerColor, Color.White, 102, 30)
        btnSemuaAlpa.Location = New Point(248, 7)

        lblRingkasan = New Label() With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = UiHelper.TextPrimaryColor,
            .Location = New Point(362, 13),
            .Text = "Hadir: 0 | Izin: 0 | Sakit: 0 | Alpa: 0"
        }

        btnSimpanKelas = UiHelper.CreateFlatButton("Simpan Absensi Kelas", UiHelper.PrimaryColor, Color.White, 184, 32)
        btnSimpanKelas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSimpanKelas.Location = New Point(705, 6)

        pnlActions.Controls.AddRange({btnSemuaHadir, btnSemuaIzin, btnSemuaAlpa, lblRingkasan, btnSimpanKelas})
        pnlConfig.Controls.AddRange({lblTitle, lblMk, cmbMataKuliah, lblTanggal, dtpTanggal, lblPertemuan, numPertemuan, lblProdi, cmbProdi, btnMuatKelas, pnlActions})

        pnlGridCard = New Panel() With {
            .BackColor = Color.White,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(16, 12, 16, 14)
        }

        dgvMassal = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .Name = "dgvMassal"
        }
        pnlGridCard.Controls.Add(dgvMassal)

        Me.Controls.Add(pnlGridCard)
        Me.Controls.Add(New Panel() With {.Dock = DockStyle.Top, .Height = 10, .BackColor = UiHelper.BackgroundColor})
        Me.Controls.Add(pnlConfig)

        AddHandler Me.Load, AddressOf FrmAbsensiMassal_Load
        AddHandler btnMuatKelas.Click, AddressOf btnMuatKelas_Click
        AddHandler btnSemuaHadir.Click, Sub(s, e) SetAllStatus("Hadir")
        AddHandler btnSemuaIzin.Click, Sub(s, e) SetAllStatus("Izin")
        AddHandler btnSemuaAlpa.Click, Sub(s, e) SetAllStatus("Alpa")
        AddHandler btnSimpanKelas.Click, AddressOf btnSimpanKelas_Click
        AddHandler cmbMataKuliah.SelectedIndexChanged, AddressOf FilterChanged
        AddHandler dtpTanggal.ValueChanged, AddressOf FilterChanged
        AddHandler cmbProdi.SelectedIndexChanged, AddressOf FilterChanged
        AddHandler dgvMassal.CurrentCellDirtyStateChanged, AddressOf dgvMassal_CurrentCellDirtyStateChanged
        AddHandler dgvMassal.CellValueChanged, AddressOf dgvMassal_CellValueChanged
        AddHandler dgvMassal.CellFormatting, AddressOf dgvMassal_CellFormatting
    End Sub

    Private Sub FrmAbsensiMassal_Load(sender As Object, e As EventArgs)
        _isInitializing = True
        UiHelper.StyleDataGridView(dgvMassal)
        dgvMassal.ReadOnly = False
        dgvMassal.EditMode = DataGridViewEditMode.EditOnEnter
        SetupColumns()

        Dim dtMk As DataTable = _mkRepo.GetAll()
        dtMk.Columns.Add("LabelMk", GetType(String), "KodeMk + ' - ' + NamaMk")
        cmbMataKuliah.DisplayMember = "LabelMk"
        cmbMataKuliah.ValueMember = "IdMataKuliah"
        cmbMataKuliah.DataSource = dtMk
        If _initialIdMk > 0 Then
            cmbMataKuliah.SelectedValue = _initialIdMk
        ElseIf cmbMataKuliah.Items.Count > 0 Then
            cmbMataKuliah.SelectedIndex = 0
        End If

        cmbProdi.SelectedIndex = 0
        dtpTanggal.Value = DateTime.Today
        _isInitializing = False

        LoadClassRoster()
    End Sub

    Private Sub SetupColumns()
        dgvMassal.Columns.Clear()
        dgvMassal.AutoGenerateColumns = False

        Dim colId As New DataGridViewTextBoxColumn() With {.Name = "IdMahasiswa", .HeaderText = "ID", .Visible = False, .ReadOnly = True}
        Dim colNim As New DataGridViewTextBoxColumn() With {.Name = "Nim", .HeaderText = "NIM", .ReadOnly = True, .FillWeight = 82}
        Dim colNama As New DataGridViewTextBoxColumn() With {.Name = "Nama", .HeaderText = "Nama Mahasiswa", .ReadOnly = True, .FillWeight = 135}
        Dim colProdi As New DataGridViewTextBoxColumn() With {.Name = "ProgramStudi", .HeaderText = "Program Studi", .ReadOnly = True, .FillWeight = 115}
        Dim colAngk As New DataGridViewTextBoxColumn() With {.Name = "Angkatan", .HeaderText = "Angk", .ReadOnly = True, .FillWeight = 48}
        colAngk.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        Dim colStatus As New DataGridViewComboBoxColumn() With {
            .Name = "StatusKehadiran",
            .HeaderText = "Status Kehadiran",
            .FillWeight = 85,
            .FlatStyle = FlatStyle.Flat
        }
        colStatus.Items.AddRange(New Object() {"Hadir", "Izin", "Sakit", "Alpa"})

        Dim colKet As New DataGridViewTextBoxColumn() With {.Name = "Keterangan", .HeaderText = "Keterangan (Klik untuk isi)", .ReadOnly = False, .FillWeight = 135}
        Dim colState As New DataGridViewTextBoxColumn() With {.Name = "StateRecord", .HeaderText = "Info", .ReadOnly = True, .FillWeight = 62}
        colState.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgvMassal.Columns.AddRange({colId, colNim, colNama, colProdi, colAngk, colStatus, colKet, colState})
    End Sub

    Private Sub FilterChanged(sender As Object, e As EventArgs)
        If _isInitializing Then Return
        LoadClassRoster()
    End Sub

    Private Sub btnMuatKelas_Click(sender As Object, e As EventArgs)
        LoadClassRoster()
    End Sub

    Public Sub LoadClassRoster()
        If cmbMataKuliah.SelectedValue Is Nothing Then Return
        Try
            Dim idMk As Integer = Convert.ToInt32(cmbMataKuliah.SelectedValue)
            Dim prodi As String = If(cmbProdi.SelectedItem IsNot Nothing, cmbProdi.SelectedItem.ToString(), "Semua")
            Dim dtMhs As DataTable = _mhsRepo.GetAll(String.Empty, prodi)
            Dim existing = _absensiRepo.GetAbsensiByKelasTanggal(idMk, dtpTanggal.Value.Date)

            dgvMassal.Rows.Clear()
            Dim detectedPertemuan As Integer = 0
            For Each row As DataRow In dtMhs.Rows
                Dim idMhs As Integer = Convert.ToInt32(row("IdMahasiswa"))
                Dim status As String = "Hadir"
                Dim ket As String = String.Empty
                Dim stateLabel As String = "Baru"

                If existing.ContainsKey(idMhs) Then
                    status = existing(idMhs).Status
                    ket = existing(idMhs).Keterangan
                    stateLabel = "Tersimpan"
                    If detectedPertemuan = 0 Then detectedPertemuan = existing(idMhs).PertemuanKe
                End If

                dgvMassal.Rows.Add(
                    idMhs,
                    Convert.ToString(row("Nim")),
                    Convert.ToString(row("Nama")),
                    Convert.ToString(row("ProgramStudi")),
                    Convert.ToInt32(row("Angkatan")),
                    status,
                    ket,
                    stateLabel)
            Next

            If detectedPertemuan >= numPertemuan.Minimum AndAlso detectedPertemuan <= numPertemuan.Maximum Then
                numPertemuan.Value = detectedPertemuan
            End If
            UpdateSummaryCounters()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal memuat daftar kelas: {ex.Message}")
        End Try
    End Sub

    Private Sub SetAllStatus(targetStatus As String)
        For Each row As DataGridViewRow In dgvMassal.Rows
            If Not row.IsNewRow Then
                row.Cells("StatusKehadiran").Value = targetStatus
            End If
        Next
        dgvMassal.Refresh()
        UpdateSummaryCounters()
    End Sub

    Private Sub UpdateSummaryCounters()
        Dim h As Integer = 0, iz As Integer = 0, sk As Integer = 0, al As Integer = 0
        For Each row As DataGridViewRow In dgvMassal.Rows
            If row.IsNewRow Then Continue For
            Select Case Convert.ToString(row.Cells("StatusKehadiran").Value)
                Case "Hadir" : h += 1
                Case "Izin" : iz += 1
                Case "Sakit" : sk += 1
                Case "Alpa" : al += 1
            End Select
        Next
        lblRingkasan.Text = $"Hadir: {h}  |  Izin: {iz}  |  Sakit: {sk}  |  Alpa: {al}"
    End Sub

    Private Sub dgvMassal_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvMassal.IsCurrentCellDirty AndAlso TypeOf dgvMassal.CurrentCell Is DataGridViewComboBoxCell Then
            dgvMassal.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub dgvMassal_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 AndAlso dgvMassal.Columns(e.ColumnIndex).Name = "StatusKehadiran" Then
            UpdateSummaryCounters()
            dgvMassal.InvalidateCell(e.ColumnIndex, e.RowIndex)
        End If
    End Sub

    Private Sub dgvMassal_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim colName As String = dgvMassal.Columns(e.ColumnIndex).Name
        If colName = "StatusKehadiran" AndAlso e.Value IsNot Nothing Then
            UiHelper.ApplyStatusBadgeCellStyle(e.CellStyle, Convert.ToString(e.Value))
        ElseIf colName = "StateRecord" AndAlso e.Value IsNot Nothing Then
            If Convert.ToString(e.Value) = "Tersimpan" Then
                e.CellStyle.ForeColor = UiHelper.InfoColor
                e.CellStyle.Font = UiHelper.BadgeFont
            Else
                e.CellStyle.ForeColor = UiHelper.TextMutedColor
            End If
        End If
    End Sub

    Private Sub btnSimpanKelas_Click(sender As Object, e As EventArgs)
        If cmbMataKuliah.SelectedValue Is Nothing OrElse dgvMassal.Rows.Count = 0 Then
            UiHelper.ShowWarning("Pilih mata kuliah dan pastikan daftar mahasiswa tersedia.", "Absensi Massal")
            Return
        End If

        dgvMassal.EndEdit()
        Dim idMk As Integer = Convert.ToInt32(cmbMataKuliah.SelectedValue)
        Dim items As New List(Of Absensi)()

        For Each row As DataGridViewRow In dgvMassal.Rows
            If row.IsNewRow Then Continue For
            items.Add(New Absensi() With {
                .IdMahasiswa = Convert.ToInt32(row.Cells("IdMahasiswa").Value),
                .IdMataKuliah = idMk,
                .Tanggal = dtpTanggal.Value.Date,
                .PertemuanKe = CInt(numPertemuan.Value),
                .StatusKehadiran = Convert.ToString(row.Cells("StatusKehadiran").Value),
                .Keterangan = Convert.ToString(row.Cells("Keterangan").Value)
            })
        Next

        Try
            Dim insCount As Integer = 0
            Dim updCount As Integer = 0
            _absensiRepo.UpsertBulk(items, insCount, updCount)
            DatabaseHelper.LogActivity("Absensi Massal", "Simpan Kelas", $"MK={cmbMataKuliah.Text}, Tgl={dtpTanggal.Value:dd/MM/yyyy}, Ptm={numPertemuan.Value}, Baru={insCount}, Diperbarui={updCount}")
            UiHelper.ShowInfo($"Absensi kelas berhasil disimpan!{Environment.NewLine}Data baru: {insCount}{Environment.NewLine}Data diperbarui: {updCount}", "Absensi Massal Berhasil")
            LoadClassRoster()
        Catch ex As Exception
            UiHelper.ShowError($"Gagal menyimpan absensi kelas: {ex.Message}")
        End Try
    End Sub
End Class
