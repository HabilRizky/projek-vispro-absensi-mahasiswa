Imports System.Globalization

''' <summary>
''' Utilitas tampilan, palet warna, format Rupiah, DataGridView styling, dan MessageBox standar aplikasi.
''' </summary>
Public NotInheritable Class UiHelper
    Private Sub New()
    End Sub

    ' Palet warna konsisten untuk seluruh Form aplikasi Manajemen Laundry
    Public Shared ReadOnly PrimaryColor As Color = Color.FromArgb(37, 99, 235)        ' Biru utama (#2563EB)
    Public Shared ReadOnly SidebarColor As Color = Color.FromArgb(15, 23, 42)         ' Navy gelap (#0F172A)
    Public Shared ReadOnly SidebarHoverColor As Color = Color.FromArgb(30, 41, 59)    ' Navy sedang (#1E293B)
    Public Shared ReadOnly SidebarActiveColor As Color = Color.FromArgb(37, 99, 235)  ' Biru aktif
    Public Shared ReadOnly BackgroundColor As Color = Color.FromArgb(241, 245, 249)   ' Abu terang (#F1F5F9)
    Public Shared ReadOnly CardBackgroundColor As Color = Color.White
    Public Shared ReadOnly SuccessColor As Color = Color.FromArgb(22, 163, 74)        ' Hijau (#16A34A)
    Public Shared ReadOnly WarningColor As Color = Color.FromArgb(217, 119, 6)        ' Amber (#D97706)
    Public Shared ReadOnly DangerColor As Color = Color.FromArgb(220, 38, 38)         ' Merah (#DC2626)
    Public Shared ReadOnly TextPrimaryColor As Color = Color.FromArgb(15, 23, 42)
    Public Shared ReadOnly TextMutedColor As Color = Color.FromArgb(100, 116, 139)

    Private Shared ReadOnly IdCulture As New CultureInfo("id-ID")

    ''' <summary>
    ''' Memformat nilai angka ke format mata uang Rupiah (contoh: Rp 25.000).
    ''' </summary>
    Public Shared Function FormatRupiah(amount As Decimal) As String
        Return String.Format(IdCulture, "Rp {0:N0}", amount)
    End Function

    Public Shared Sub ShowInfo(message As String, Optional title As String = "Informasi")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Shared Sub ShowWarning(message As String, Optional title As String = "Peringatan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Shared Sub ShowError(message As String, Optional title As String = "Kesalahan")
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>
    ''' Menampilkan dialog konfirmasi sebelum menghapus data.
    ''' </summary>
    Public Shared Function ConfirmDelete(itemDescription As String) As Boolean
        Dim result As DialogResult = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus {itemDescription}?" & Environment.NewLine &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2)
        Return result = DialogResult.Yes
    End Function

    ''' <summary>
    ''' Menampilkan dialog konfirmasi umum untuk operasi penting.
    ''' </summary>
    Public Shared Function ConfirmAction(message As String, Optional title As String = "Konfirmasi") As Boolean
        Dim result As DialogResult = MessageBox.Show(
            message,
            title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)
        Return result = DialogResult.Yes
    End Function

    ''' <summary>
    ''' Menerapkan gaya tampilan modern dan konsisten pada kontrol DataGridView.
    ''' </summary>
    Public Shared Sub StyleDataGridView(dgv As DataGridView)
        If dgv Is Nothing Then Return

        dgv.BorderStyle = BorderStyle.None
        dgv.BackgroundColor = Color.White
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.FromArgb(226, 232, 240)
        dgv.EnableHeadersVisualStyles = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.RowHeadersVisible = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.RowTemplate.Height = 34

        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersHeight = 38
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarColor
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 8, 0)

        dgv.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        dgv.DefaultCellStyle.ForeColor = TextPrimaryColor
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254)
        dgv.DefaultCellStyle.SelectionForeColor = TextPrimaryColor
        dgv.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
    End Sub
End Class
