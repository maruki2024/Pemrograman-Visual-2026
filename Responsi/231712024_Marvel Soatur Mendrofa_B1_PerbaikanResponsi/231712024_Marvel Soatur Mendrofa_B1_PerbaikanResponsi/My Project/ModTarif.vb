Public Module ModTarif

    Public LayananList As String() = {"Fotokopi", "Print Hitam Putih", "Print Warna", "Jilid"}

    Public Function HargaSatuan(layanan As String) As Decimal
        Select Case layanan
            Case "Fotokopi"
                Return 300
            Case "Print Hitam Putih"
                Return 500
            Case "Print Warna"
                Return 1500
            Case "Jilid"
                Return 5000
            Case Else
                Return 0
        End Select
    End Function
End Module