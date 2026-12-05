Imports System.ComponentModel
Imports System.IO

Public Class FrmPeminjaman
    ' Menyimpan daftar kode buku yang sedang dipinjam (mencegah peminjaman ganda)
    Private ReadOnly listKodeDipinjam As New List(Of String)

    ' File CSV disimpan di folder Documents milik pengguna
    Private ReadOnly lokasiEkspor As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "peminjaman.csv")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboKategori.Items.Clear()
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        lblStatus.Text = "Jumlah peminjaman: 0"
        btnBersihkan.CausesValidation = False
    End Sub

    ''' <summary>
    ''' Memeriksa semua isian form sekaligus memakai ErrorProvider.
    ''' </summary>
    Private Function ValidasiInput() As Boolean
        errPinjam.Clear()
        Dim valid As Boolean = True

        ' 1. Validasi Kode Buku
        Dim kodeInput As String = txtKodeBuku.Text.Trim().ToUpper()
        If Kosong(txtKodeBuku.Text) Then
            errPinjam.SetError(txtKodeBuku, "Kode buku wajib diisi.")
            valid = False
        ElseIf Not KodeBukuValid(txtKodeBuku.Text) Then
            errPinjam.SetError(txtKodeBuku, "Format kode harus 'BK' diikuti 4 digit (contoh: BK0012).")
            valid = False
        ElseIf listKodeDipinjam.Contains(kodeInput) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
            valid = False
        End If

        ' 2. Validasi Judul Buku
        If Kosong(txtJudul.Text) Then
            errPinjam.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        ' 3. Validasi Kategori Buku
        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Kategori wajib dipilih.")
            valid = False
        End If

        ' 4. Validasi Nama Peminjam (min. 3 karakter tanpa spasi awal/akhir)
        If txtNamaPeminjam.Text.Trim().Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama peminjam minimal 3 karakter.")
            valid = False
        End If

        ' 5. Validasi Lama Pinjam (Integer.TryParse, 1 s.d. 14)
        Dim lamaPinjam As Integer
        If Not Integer.TryParse(txtLamaPinjam.Text.Trim(), lamaPinjam) OrElse lamaPinjam < 1 OrElse lamaPinjam > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus angka bulat 1 s.d. 14 hari.")
            valid = False
        End If

        Return valid
    End Function

    ''' <summary>
    ''' Mengosongkan form dan menghapus indikator ErrorProvider.
    ''' </summary>
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
    End Sub

    ''' <summary>
    ''' Tombol Pinjam: Mencatat peminjaman ke ListBox.
    ''' </summary>
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If Not ValidasiInput() Then Return

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()
        Dim judul As String = txtJudul.Text.Trim()
        Dim kategori As String = cboKategori.Text
        Dim nama As String = txtNamaPeminjam.Text.Trim()
        Dim lamaPinjam As Integer = Integer.Parse(txtLamaPinjam.Text.Trim())

        ' Hitung tanggal kembali: hari ini + lama pinjam
        Dim tglKembali As String = Date.Today.AddDays(lamaPinjam).ToString("dd/MM/yyyy")

        ' Format tampilan ke ListBox
        Dim itemText As String = $"{kode} | {judul} | {kategori} | {nama} | {lamaPinjam} hari | kembali {tglKembali}"
        lstPeminjaman.Items.Add(itemText)

        ' Catat kode agar tidak dipinjam dua kali
        listKodeDipinjam.Add(kode)

        lblStatus.Text = "Jumlah peminjaman: " & lstPeminjaman.Items.Count.ToString()
        BersihkanForm()
    End Sub

    ''' <summary>
    ''' Tombol Bersihkan.
    ''' </summary>
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ''' <summary>
    ''' Tombol Ekspor: Menyimpan daftar peminjaman ke file CSV di Documents.
    ''' </summary>
    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If lstPeminjaman.Items.Count = 0 Then
            MessageBox.Show("Daftar peminjaman masih kosong. Tidak ada data yang diekspor.",
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim writer As StreamWriter = Nothing

        Try
            writer = New StreamWriter(lokasiEkspor, False)
            writer.WriteLine("Kode Buku;Judul Buku;Kategori;Nama Peminjam;Lama Pinjam;Tanggal Kembali")

            For Each item As Object In lstPeminjaman.Items
                Dim parts() As String = item.ToString().Split("|"c)
                If parts.Length = 6 Then
                    Dim baris As String = $"{parts(0).Trim()};{parts(1).Trim()};{parts(2).Trim()};{parts(3).Trim()};{parts(4).Trim()};{parts(5).Trim().Replace("kembali ", "")}"
                    writer.WriteLine(baris)
                End If
            Next

            MessageBox.Show("Data berhasil diekspor ke Documents\peminjaman.csv",
                            "Ekspor Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As IOException
            MessageBox.Show("File 'peminjaman.csv' kemungkinan sedang dibuka di aplikasi lain (seperti MS Excel)." & vbCrLf &
                            "Silakan tutup file tersebut dan coba klik Ekspor kembali.",
                            "Gagal Ekspor", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Aplikasi tidak memiliki izin untuk menulis ke folder Documents." & vbCrLf &
                            "Silakan periksa hak akses folder Anda.",
                            "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            If writer IsNot Nothing Then
                writer.Close()
            End If
        End Try
    End Sub

    ''' <summary>
    ''' Validasi real-time saat fokus berpindah dari txtKodeBuku.
    ''' (Menjawab Tantangan Tambahan 1)
    ''' </summary>
    Private Sub txtKodeBuku_Validating(sender As Object, e As CancelEventArgs) Handles txtKodeBuku.Validating
        Dim kodeInput As String = txtKodeBuku.Text.Trim().ToUpper()

        If txtKodeBuku.Text.Length > 0 AndAlso Not KodeBukuValid(txtKodeBuku.Text) Then
            errPinjam.SetError(txtKodeBuku, "Format kode harus 'BK' diikuti 4 digit (contoh: BK0012).")
        ElseIf listKodeDipinjam.Contains(kodeInput) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
        Else
            errPinjam.SetError(txtKodeBuku, String.Empty)
        End If
    End Sub

End Class