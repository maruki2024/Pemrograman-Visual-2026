Module ModArray
    Public Sub TampilkanPesan(nama As String)
        MessageBox.Show("Halo " & nama)
    End Sub

    Function Hitung(Panjang As Integer, Lebar As Integer) As Integer
        If Panjang > 50 Then
            Return Panjang * Lebar
        Else
            Return 2 * (Panjang + Lebar)
        End If
    End Function

    Public nilai() As Integer = {50, 60, 70, 80, 90}
    Public nilai2D(,) As Integer = {
    {55, 58, 65},
    {70, 75, 82},
    {84, 86, 90}
    }
End Module
