Public Class FrmArray

    Private Sub txtPanjang_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPanjang.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtLebar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLebar.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnTampil_Click(sender As Object, e As EventArgs) Handles btnTampil.Click
        Dim Panjang As Integer
        Dim Lebar As Integer

        If Not Integer.TryParse(txtPanjang.Text, Panjang) Then
            MessageBox.Show("Masukkan dalam bentuk angka")
            txtPanjang.Focus()
            Return
        End If

        If Not Integer.TryParse(txtLebar.Text, Lebar) Then
            MessageBox.Show("Masukkan dalam bentuk angka")
            txtLebar.Focus()
            Return
        End If

        'MessageBox.Show(Hitung(Panjang, Lebar)
        'For i As Integer = 0 To nilai.Length - 1
        'lstNilai.Items.Add(nilai(i))
        'Next


    End Sub

    Private Sub lstNilai_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNilai.SelectedIndexChanged
        For i As Integer = 0 To nilai.Length - 1
            lstNilai.Items.Add(nilai(i))
        Next
    End Sub
End Class
