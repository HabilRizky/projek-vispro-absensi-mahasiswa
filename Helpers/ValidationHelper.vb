Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>
''' Utilitas validasi input bersama agar seluruh form memiliki aturan validasi yang konsisten.
''' </summary>
Public NotInheritable Class ValidationHelper
    Private Sub New()
    End Sub

    ''' <summary>
    ''' Memeriksa apakah string tidak kosong dan bukan hanya spasi.
    ''' </summary>
    Public Shared Function IsNotEmpty(value As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(value)
    End Function

    ''' <summary>
    ''' Memvalidasi kontrol input wajib (TextBox / ComboBox). Mengembalikan False dan mengisi pesan jika kosong.
    ''' </summary>
    Public Shared Function ValidateRequired(control As Control, fieldName As String, ByRef errorMessage As String) As Boolean
        errorMessage = String.Empty

        If control Is Nothing Then
            errorMessage = $"{fieldName} tidak ditemukan."
            Return False
        End If

        If TypeOf control Is ComboBox Then
            Dim cmb As ComboBox = DirectCast(control, ComboBox)
            If cmb.SelectedIndex < 0 AndAlso String.IsNullOrWhiteSpace(cmb.Text) Then
                errorMessage = $"{fieldName} wajib dipilih."
                cmb.Focus()
                Return False
            End If
            Return True
        End If

        If String.IsNullOrWhiteSpace(control.Text) Then
            errorMessage = $"{fieldName} tidak boleh kosong."
            control.Focus()
            Return False
        End If

        Return True
    End Function

    ''' <summary>
    ''' Memvalidasi nomor HP Indonesia: hanya angka (opsional awalan +) dengan panjang 10-15 digit.
    ''' </summary>
    Public Shared Function IsValidPhoneNumber(noHp As String) As Boolean
        If String.IsNullOrWhiteSpace(noHp) Then Return False
        Dim cleaned As String = noHp.Trim()
        Return Regex.IsMatch(cleaned, "^\+?[0-9]{10,15}$")
    End Function

    ''' <summary>
    ''' Memeriksa apakah nilai desimal lebih besar dari nol.
    ''' </summary>
    Public Shared Function IsPositiveDecimal(value As Decimal) As Boolean
        Return value > 0D
    End Function

    ''' <summary>
    ''' Mengonversi teks menjadi Decimal positif (mendukung format lokal maupun titik/koma).
    ''' </summary>
    Public Shared Function TryParsePositiveDecimal(text As String, ByRef result As Decimal) As Boolean
        result = 0D
        If String.IsNullOrWhiteSpace(text) Then Return False

        Dim cleaned As String = text.Trim().Replace("Rp", "").Replace("rp", "").Trim()
        If Decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, result) AndAlso result > 0D Then
            Return True
        End If
        If Decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, result) AndAlso result > 0D Then
            Return True
        End If
        Return False
    End Function

    ''' <summary>
    ''' Memeriksa apakah nilai bilangan bulat lebih besar dari nol.
    ''' </summary>
    Public Shared Function IsPositiveInteger(value As Integer) As Boolean
        Return value > 0
    End Function

    ''' <summary>
    ''' Memeriksa apakah tanggal akhir sama dengan atau lebih lambat dari tanggal awal.
    ''' </summary>
    Public Shared Function IsValidDateRange(startDate As DateTime, endDate As DateTime) As Boolean
        Return endDate.Date >= startDate.Date
    End Function
End Class
