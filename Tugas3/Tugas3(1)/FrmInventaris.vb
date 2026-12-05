Option Strict On
Imports System.Text.RegularExpressions

Public Class FrmInventaris
    ' Membuat DataTable di memori
    Private tabelBuku As New DataTable()

    Private Sub FrmInventaris_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set default ComboBox filter & kategori
        cboKategori.SelectedIndex = 0
        cboFilterKategori.SelectedIndex = 0

        ' Inisialisasi struktur tabel di memori
        InisialisasiTabelBuku()

        ' Buat kolom DataGridView secara manual (colKodeBuku, colJudul, dll.)
        BuatKolomGrid()

        ' Hubungkan BindingSource dan DataGridView
        bsBuku.DataSource = tabelBuku
        dgvBuku.DataSource = bsBuku

        ' Perbarui ringkasan hasil di awal (akan menampilkan 0 buku)
        PerbaruiRingkasan()
    End Sub

    ''' <summary>
    ''' Membuat struktur kolom pada DataTable tabelBuku
    ''' </summary>
    Private Sub InisialisasiTabelBuku()
        tabelBuku.Columns.Add("KodeBuku", GetType(String))
        tabelBuku.Columns.Add("Judul", GetType(String))
        tabelBuku.Columns.Add("Penulis", GetType(String))
        tabelBuku.Columns.Add("Kategori", GetType(String))
        tabelBuku.Columns.Add("Tahun", GetType(Integer))
        tabelBuku.Columns.Add("Stok", GetType(Integer))
    End Sub

    ''' <summary>
    ''' Membuat dan mengonfigurasi kolom dgvBuku secara manual (dengan nama colKodeBuku, colJudul, dll.)
    ''' </summary>
    Private Sub BuatKolomGrid()
        ' Matikan pembuatan kolom otomatis agar tidak berdekatan/duplikat
        dgvBuku.AutoGenerateColumns = False
        dgvBuku.Columns.Clear()

        ' 1. Kolom Kode Buku
        Dim colKodeBuku As New DataGridViewTextBoxColumn()
        colKodeBuku.Name = "colKodeBuku"
        colKodeBuku.HeaderText = "Kode Buku"
        colKodeBuku.DataPropertyName = "KodeBuku"
        dgvBuku.Columns.Add(colKodeBuku)

        ' 2. Kolom Judul (dibuat lebih lebar dengan FillWeight)
        Dim colJudul As New DataGridViewTextBoxColumn()
        colJudul.Name = "colJudul"
        colJudul.HeaderText = "Judul"
        colJudul.DataPropertyName = "Judul"
        colJudul.FillWeight = 200
        dgvBuku.Columns.Add(colJudul)

        ' 3. Kolom Penulis
        Dim colPenulis As New DataGridViewTextBoxColumn()
        colPenulis.Name = "colPenulis"
        colPenulis.HeaderText = "Penulis"
        colPenulis.DataPropertyName = "Penulis"
        dgvBuku.Columns.Add(colPenulis)

        ' 4. Kolom Kategori
        Dim colKategori As New DataGridViewTextBoxColumn()
        colKategori.Name = "colKategori"
        colKategori.HeaderText = "Kategori"
        colKategori.DataPropertyName = "Kategori"
        dgvBuku.Columns.Add(colKategori)

        ' 5. Kolom Tahun (Rata Tengah)
        Dim colTahun As New DataGridViewTextBoxColumn()
        colTahun.Name = "colTahun"
        colTahun.HeaderText = "Tahun"
        colTahun.DataPropertyName = "Tahun"
        colTahun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns.Add(colTahun)

        ' 6. Kolom Stok (Rata Tengah)
        Dim colStok As New DataGridViewTextBoxColumn()
        colStok.Name = "colStok"
        colStok.HeaderText = "Stok"
        colStok.DataPropertyName = "Stok"
        colStok.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns.Add(colStok)

        ' Atur mode autosize ke Fill agar memenuhi seluruh lebar grid
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ''' <summary>
    ''' Mengamankan karakter khusus single quote agar filter tidak error
    ''' </summary>
    Private Function AmankanTeks(input As String) As String
        Return input.Replace("'", "''")
    End Function

    ''' <summary>
    ''' Melakukan pencarian dan penyaringan data secara simultan pada bsBuku
    ''' </summary>
    Private Sub TerapkanFilter()
        Dim syaratFilter As New List(Of String)()
        Dim kataKunci As String = AmankanTeks(txtCari.Text.Trim())
        Dim kategori As String = cboFilterKategori.Text

        ' Syarat Pencarian Teks (Judul atau Penulis)
        If Not String.IsNullOrEmpty(kataKunci) Then
            syaratFilter.Add($"(Judul LIKE '%{kataKunci}%' OR Penulis LIKE '%{kataKunci}%')")
        End If

        ' Syarat Filter Kategori
        If kategori <> "Semua" AndAlso Not String.IsNullOrEmpty(kategori) Then
            syaratFilter.Add($"Kategori = '{kategori}'")
        End If

        ' Gabungkan seluruh syarat dengan operator AND
        If syaratFilter.Count > 0 Then
            bsBuku.Filter = String.Join(" AND ", syaratFilter)
        Else
            bsBuku.Filter = ""
        End If

        PerbaruiRingkasan()
    End Sub

    ''' <summary>
    ''' Memperbarui jumlah buku yang tampil dan total stok dari baris grid yang sedang aktif
    ''' </summary>
    Private Sub PerbaruiRingkasan()
        Dim jumlahTampil As Integer = dgvBuku.Rows.Count
        Dim jumlahTotal As Integer = tabelBuku.Rows.Count
        Dim totalStok As Integer = 0

        ' Hitung total stok dari baris yang sedang tampil di GridView
        For Each row As DataGridViewRow In dgvBuku.Rows
            If Not row.IsNewRow Then
                totalStok += CInt(row.Cells("colStok").Value)
            End If
        Next

        lblJumlah.Text = $"Menampilkan {jumlahTampil} dari {jumlahTotal} buku"
        lblTotalStok.Text = $"Total Stok: {totalStok}"
    End Sub

    ''' <summary>
    ''' Validasi input form sebelum penambahan buku (mendukung pengetikan huruf kecil pada kode buku)
    ''' </summary>
    Private Function ValidasiInput() As Boolean
        Dim isValid As Boolean = True
        errBuku.Clear()

        Dim kode As String = txtKodeBuku.Text.Trim()
        Dim tahun As Integer
        Dim stok As Integer

        ' Validasi Kode Buku (Format BK + 4 angka, menerima huruf kecil/kapital)
        If Not Regex.IsMatch(kode, "^BK\d{4}$", RegexOptions.IgnoreCase) Then
            errBuku.SetError(txtKodeBuku, "Kode buku harus diawali 'BK' diikuti 4 digit angka (misal: bk0011 atau BK0011).")
            isValid = False
        Else
            ' Cek keunikan di tabelBuku (pembanding diubah ke ToUpper)
            For Each row As DataRow In tabelBuku.Rows
                If row("KodeBuku").ToString().ToUpper() = kode.ToUpper() Then
                    errBuku.SetError(txtKodeBuku, "Kode buku sudah terdaftar dalam inventaris!")
                    isValid = False
                    Exit For
                End If
            Next
        End If

        ' Validasi Judul
        If String.IsNullOrWhiteSpace(txtJudul.Text) Then
            errBuku.SetError(txtJudul, "Judul buku tidak boleh kosong.")
            isValid = False
        End If

        ' Validasi Penulis
        If String.IsNullOrWhiteSpace(txtPenulis.Text) Then
            errBuku.SetError(txtPenulis, "Penulis buku tidak boleh kosong.")
            isValid = False
        End If

        ' Validasi Tahun (1900 - Tahun saat ini)
        Dim tahunIni As Integer = Date.Today.Year
        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) OrElse tahun < 1900 OrElse tahun > tahunIni Then
            errBuku.SetError(txtTahun, $"Tahun harus berupa angka dari 1900 sampai {tahunIni}.")
            isValid = False
        End If

        ' Validasi Stok (>= 0)
        If Not Integer.TryParse(txtStok.Text.Trim(), stok) OrElse stok < 0 Then
            errBuku.SetError(txtStok, "Stok harus berupa bilangan bulat 0 atau lebih.")
            isValid = False
        End If

        Return isValid
    End Function

    ' --- EVENT HANDLERS ---

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If ValidasiInput() Then
            ' Tambahkan data baru ke DataTable (Kode buku dikonversi ke kapital otomatis)
            tabelBuku.Rows.Add(
                txtKodeBuku.Text.Trim().ToUpper(),
                txtJudul.Text.Trim(),
                txtPenulis.Text.Trim(),
                cboKategori.Text,
                CInt(txtTahun.Text.Trim()),
                CInt(txtStok.Text.Trim())
            )

            ' Bersihkan form input setelah berhasil memasukkan data
            BersihkanInput()

            ' Perbarui ringkasan tampilan
            PerbaruiRingkasan()
        End If
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanInput()
    End Sub

    Private Sub BersihkanInput()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        txtTahun.Clear()
        txtStok.Clear()
        cboKategori.SelectedIndex = 0
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TerapkanFilter()
    End Sub

    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        TerapkanFilter()
    End Sub
End Class