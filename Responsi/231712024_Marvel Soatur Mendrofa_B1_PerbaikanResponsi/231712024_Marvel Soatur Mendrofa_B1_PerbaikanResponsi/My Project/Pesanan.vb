Public Class Pesanan
    Public Property Layanan As String
    Public Property Jumlah As Integer
    Public Property Harga As Decimal
    Public Property Diskon As Decimal
    Public Property Subtotal As Decimal

    Public Sub New(layanan As String, jumlah As Integer)
        Me.Layanan = layanan
        Me.Jumlah = jumlah
        Hitung()
    End Sub

    Public Sub Hitung()
        Me.Harga = ModTarif.HargaSatuan(Me.Layanan)
        Dim totalHarga As Decimal = Me.Harga * Me.Jumlah

        If Me.Jumlah >= 100 Then
            Me.Diskon = totalHarga * 0.1D
        Else
            Me.Diskon = 0
        End If

        Me.Subtotal = totalHarga - Me.Diskon
    End Sub
End Class