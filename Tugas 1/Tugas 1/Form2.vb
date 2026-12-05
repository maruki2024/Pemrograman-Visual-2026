Public Class Form2
    Private hasil As Integer

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblLimaJuta.Click

    End Sub

    Private Sub txtPendapatan_TextChanged(sender As Object, e As EventArgs) Handles txtPendapatan.TextChanged

    End Sub

    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        Dim Pendapatan As Integer

        If Not Integer.TryParse(txtPendapatan.Text, Pendapatan) Then
            MessageBox.Show("Masukan dalam bentuk angka")
            txtPendapatan.Focus()
            Return
        End If

        If Pendapatan <= 5000000 Then
            MessageBox.Show("Pajak anda Rp 0")
        ElseIf Pendapatan <= 30000000 Then
            hasil = Pendapatan * 0.1
            MessageBox.Show("Pajak anda Rp " & hasil)
        ElseIf Pendapatan <= 100000000 Then
            hasil = Pendapatan * 0.2
            MessageBox.Show("Pajak anda Rp " & hasil)
        Else
            hasil = Pendapatan * 0.3
            MessageBox.Show("Pajak anda Rp " & hasil)

        End If
    End Sub
End Class