''' <summary>
''' Entitas transaksi pesanan laundry (tabel dbo.Pesanan).
''' Status pengerjaan mengikuti siklus: Antre -> Proses -> Selesai -> Diambil.
''' </summary>
Public Class Pesanan
    Public Property IdPesanan As Integer
    Public Property KodePesanan As String = String.Empty
    Public Property IdPelanggan As Integer
    Public Property IdLayanan As Integer
    Public Property BeratJumlah As Decimal
    Public Property TotalHarga As Decimal
    Public Property TanggalMasuk As DateTime = DateTime.Today
    Public Property EstimasiSelesai As DateTime = DateTime.Today
    Public Property StatusPengerjaan As String = "Antre"
    Public Property Catatan As String = String.Empty
End Class
