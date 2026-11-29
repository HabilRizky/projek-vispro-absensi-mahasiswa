Imports System.Text.RegularExpressions

''' <summary>
''' Utilitas validasi input bersama agar seluruh form konsisten mencegah data kosong atau tidak valid.
''' </summary>
Public NotInheritable Class ValidationHelper
    Private Sub New()
    End Sub

    Public Shared Function IsNotEmpty(value As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(value)
    End Function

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

    Public Shared Function IsValidNim(nim As String) As Boolean
        If String.IsNullOrWhiteSpace(nim) Then Return False
        Return Regex.IsMatch(nim.Trim(), "^[A-Za-z0-9]{6,20}$")
    End Function

    Public Shared Function IsValidKodeMk(kodeMk As String) As Boolean
        If String.IsNullOrWhiteSpace(kodeMk) Then Return False
        Return Regex.IsMatch(kodeMk.Trim(), "^[A-Za-z0-9\-]{3,20}$")
    End Function

    Public Shared Function IsValidEmail(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return True
        Return Regex.IsMatch(email.Trim(), "^[^@\s]+@[^@\s]+\.[^@\s]+$")
    End Function

    Public Shared Function IsValidPhoneNumber(noHp As String, Optional allowEmpty As Boolean = True) As Boolean
        If String.IsNullOrWhiteSpace(noHp) Then Return allowEmpty
        Return Regex.IsMatch(noHp.Trim(), "^\+?[0-9]{10,15}$")
    End Function

    Public Shared Function IsValidDateRange(startDate As DateTime, endDate As DateTime) As Boolean
        Return endDate.Date >= startDate.Date
    End Function
End Class

