Option Strict On
Imports System.Globalization

Public Module ModValidasi

    Public Function Kosong(teks As String) As Boolean
        Return teks.Trim() = ""
    End Function

    Public Function SemuaDigit(teks As String, panjang As Integer) As Boolean
        If teks.Length <> panjang Then Return False
        For Each karakter As Char In teks
            If karakter < "0"c OrElse karakter > "9"c Then Return False
        Next
        Return True
    End Function

    Public Function KodeBukuValid(kode As String) As Boolean
        Dim teksBersih As String = kode.Trim().ToUpper()

        If teksBersih.Length <> 6 OrElse Not teksBersih.StartsWith("BK") Then
            Return False
        End If

        Dim bagianDigit As String = teksBersih.Substring(2)
        Return SemuaDigit(bagianDigit, 4)
    End Function

End Module