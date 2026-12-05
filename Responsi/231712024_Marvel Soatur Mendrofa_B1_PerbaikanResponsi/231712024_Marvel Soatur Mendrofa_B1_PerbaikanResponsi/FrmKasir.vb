Imports System.ComponentModel

Public Class FrmKasir
    Private daftarPesanan As New List(Of Pesanan)()

    Private Sub FrmKasir_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cboLayanan.Items.Clear()
        For Each item As String In ModTarif.LayananList
            cboLayanan.Items.Add(item)
        Next
        cboLayanan.DropDownStyle = ComboBoxStyle.DropDownList
        cboLayanan.SelectedIndex = -1

        dgvPesanan.AutoGenerateColumns = False
        dgvPesanan.ReadOnly = True

        If dgvPesanan.Columns.Contains("colLayanan") Then dgvPesanan.Columns("colLayanan").DataPropertyName = "Layanan"
        If dgvPesanan.Columns.Contains("colJumlah") Then dgvPesanan.Columns("colJumlah").DataPropertyName = "Jumlah"
        If dgvPesanan.Columns.Contains("colHarga") Then dgvPesanan.Columns("colHarga").DataPropertyName = "Harga"
        If dgvPesanan.Columns.Contains("colDiskon") Then dgvPesanan.Columns("colDiskon").DataPropertyName = "Diskon"
        If dgvPesanan.Columns.Contains("colSubtotal") Then dgvPesanan.Columns("colSubtotal").DataPropertyName = "Subtotal"

        bsPesanan.DataSource = daftarPesanan
        dgvPesanan.DataSource = bsPesanan

        FormatGridColumns()

        HitungTotalBayar()
    End Sub

    Private Sub FormatGridColumns()

        If dgvPesanan.Columns.Contains("colHarga") Then
            dgvPesanan.Columns("colHarga").HeaderText = "Harga Satuan"
            dgvPesanan.Columns("colHarga").DefaultCellStyle.Format = "N0"
            dgvPesanan.Columns("colHarga").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If

        If dgvPesanan.Columns.Contains("colJumlah") Then
            dgvPesanan.Columns("colJumlah").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If

        If dgvPesanan.Columns.Contains("colDiskon") Then
            dgvPesanan.Columns("colDiskon").DefaultCellStyle.Format = "N0"
            dgvPesanan.Columns("colDiskon").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If

        If dgvPesanan.Columns.Contains("colSubtotal") Then
            dgvPesanan.Columns("colSubtotal").DefaultCellStyle.Format = "N0"
            dgvPesanan.Columns("colSubtotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Try

            errInput.SetError(cboLayanan, "")
            errInput.SetError(txtJumlah, "")

            Dim isValid As Boolean = True

            If cboLayanan.SelectedIndex = -1 Then
                errInput.SetError(cboLayanan, "Layanan belum dipilih!")
                isValid = False
            End If

            Dim jumlahInput As Integer
            If String.IsNullOrWhiteSpace(txtJumlah.Text) OrElse
               Not Integer.TryParse(txtJumlah.Text, jumlahInput) OrElse
               jumlahInput < 1 OrElse jumlahInput > 1000 Then
                errInput.SetError(txtJumlah, "Jumlah harus berupa angka bulat antara 1 dan 1000!")
                isValid = False
            End If

            If Not isValid Then Return

            Dim layananSelected As String = cboLayanan.SelectedItem.ToString()

            Dim itemAda As Pesanan = daftarPesanan.FirstOrDefault(Function(p) p.Layanan = layananSelected)

            If itemAda IsNot Nothing Then
                Dim jumlahGabungan As Integer = itemAda.Jumlah + jumlahInput

                If jumlahGabungan > 1000 Then
                    errInput.SetError(txtJumlah, "Jumlah gabungan melebihi batas maksimum (1000 lembar)!")
                    Return
                End If

                itemAda.Jumlah = jumlahGabungan
                itemAda.Hitung()

                bsPesanan.ResetBindings(False)
            Else

                Dim itemBaru As New Pesanan(layananSelected, jumlahInput)
                bsPesanan.Add(itemBaru)
            End If

            cboLayanan.SelectedIndex = -1
            txtJumlah.Clear()
            errInput.SetError(cboLayanan, "")
            errInput.SetError(txtJumlah, "")

            HitungTotalBayar()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        Dim jawaban As DialogResult = MessageBox.Show(
            "Hapus semua pesanan dan mulai transaksi baru?", "Transaksi Baru",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If jawaban = DialogResult.Yes Then
            daftarPesanan.Clear()
            bsPesanan.ResetBindings(False)
            cboLayanan.SelectedIndex = -1
            txtJumlah.Clear()
            errInput.SetError(cboLayanan, "")
            errInput.SetError(txtJumlah, "")
            HitungTotalBayar()
        End If
    End Sub

    Private Sub HitungTotalBayar()
        Dim totalBayar As Decimal = 0

        For Each item As Pesanan In daftarPesanan
            totalBayar += item.Subtotal
        Next

        lblTotal.Text = "Rp " & totalBayar.ToString("N0")
    End Sub
End Class