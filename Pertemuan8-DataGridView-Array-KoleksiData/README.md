# DataGridView, Array & Koleksi Data

## 1. Mengenal DataGridView
**`DataGridView`** (prefix `dgv`, tersedia di *Toolbox* grup **Data**) adalah kontrol untuk menampilkan dan mengelola data dalam bentuk baris (*Row*) dan kolom (*Column*) layaknya lembar kerja Excel. Komponen ini jauh lebih rapi dan terstruktur dibandingkan menampilkan banyak kolom data di dalam `ListBox`.

* **Struktur Elemen:** Terdiri dari *Column Header*, *Row Header*, *Row*, *Column*, dan *Cell*.
* **Pengaksesan Sel:** Setiap sel diakses menggunakan indeks baris dan kolom yang dimulai dari **`0`**, misalnya: `dgvMahasiswa.Rows(1).Cells(2).Value` (baris indeks 1, kolom indeks 2).

### Dua Cara Mengisi DataGridView
1. **Manual (*Unbound*):** Kolom dibuat sendiri melalui Designer atau kode, lalu baris ditambahkan satu per satu menggunakan `Rows.Add`. Data disimpan langsung di dalam grid. Cocok untuk data sedikit dan statis.
2. **Lewat `DataSource` (*Bound*):** Grid mengikuti isi sumber data (`List(Of T)` atau `DataTable`) dan kolom dibuat secara otomatis. Cocok untuk sebagian besar kebutuhan aplikasi nyata.

> **Penting:** Kedua cara di atas tidak boleh dicampur. Setelah properti `DataSource` diisi, pemanggilan `Rows.Add` akan memicu `InvalidOperationException`.

---

## 2. Mengisi Grid dari Array 2 Dimensi
Pengisian dari Array 2D dilakukan menggunakan perulangan bersarang (*nested loop*), di mana perulangan luar (`i`) mewakili indeks baris dan perulangan dalam (`j`) mewakili indeks kolom.

```vbnet
Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
    dgvMahasiswa.Rows.Clear() ' Mencegah data ganda saat tombol diklik ulang

    For i As Integer = 0 To dataMahasiswa.GetUpperBound(0) ' Baris
        Dim indeksBaris As Integer = dgvMahasiswa.Rows.Add()
        For j As Integer = 0 To dataMahasiswa.GetUpperBound(1) ' Kolom
            dgvMahasiswa.Rows(indeksBaris).Cells(j).Value = dataMahasiswa(i, j)
        Next
    Next

    lblJumlah.Text = "Jumlah data: " & dgvMahasiswa.Rows.Count.ToString()
End Sub
```

### Keterbatasan Array 2D untuk DataGridView
* Semua nilai bertipe sama (misalnya `String`), sehingga angka seperti IPK tidak bisa langsung dihitung tanpa konversi.
* Ukuran tetap (*statis*); `ReDim Preserve` hanya mengubah dimensi terakhir, sedangkan yang perlu ditambah biasanya adalah baris.
* Data disalin ke grid secara terpisah; jika array diubah, tampilan grid tidak otomatis ikut berubah.
* Pengaksesan menggunakan nomor indeks kolom (`dataMahasiswa(i, 3)`) mudah tertukar dan sulit dibaca.

---

## 3. `List(Of T)`, `DataTable`, dan `BindingSource`

### A. `BindingSource` sebagai Perantara
**`BindingSource`** (prefix `bs`, diambil dari *Toolbox* grup **Data** dan tampil di *component tray*) berperan sebagai perantara antara sumber data (`List(Of T)` atau `DataTable`) dengan `DataGridView`. Dengan pola **`Sumber Data` $\rightarrow$ `BindingSource` $\rightarrow$ `DataGridView`**, operasi penyaringan (*Filter*), pengurutan (*Sort*), penghitungan (`Count`), dan penambahan data (`Add`) cukup dikelola melalui `BindingSource`.

### B. Menggunakan `Class` dan `List(Of T)`
Setiap objek yang dibuat dari sebuah `Class` merepresentasikan **satu baris** di grid, dan setiap `Public Property` otomatis menjadi **kolom**.

**1. Membuat Class Model (`Mahasiswa.vb`):**
```vbnet
Public Class Mahasiswa
    Public Property Nim As String
    Public Property Nama As String
    Public Property Jurusan As String
    Public Property Angkatan As Integer
    Public Property Ipk As Decimal

    Public Sub New(nim As String, nama As String, jurusan As String, angkatan As Integer, ipk As Decimal)
        Me.Nim = nim
        Me.Nama = nama
        Me.Jurusan = jurusan
        Me.Angkatan = angkatan
        Me.Ipk = ipk
    End Sub
End Class
```

**2. Menampilkan `List(Of Mahasiswa)` ke Grid (`FrmDariList.vb`):**
```vbnet
Private ReadOnly daftarMahasiswa As New List(Of Mahasiswa)

Private Sub FrmDariList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    daftarMahasiswa.Add(New Mahasiswa("231712001", "Andi Pratama", "Teknik Informatika", 2023, 3.45D))
    daftarMahasiswa.Add(New Mahasiswa("231712002", "Sari Wulandari", "Sistem Informasi", 2023, 3.8D))
    daftarMahasiswa.Add(New Mahasiswa("221712015", "Budi Santoso", "Teknik Informatika", 2022, 3.12D))
    daftarMahasiswa.Add(New Mahasiswa("241712007", "Dimas Siregar", "Teknik Komputer", 2024, 2.95D))

    bsMahasiswa.DataSource = daftarMahasiswa
    dgvMahasiswa.DataSource = bsMahasiswa
    lblJumlah.Text = "Jumlah data: " & bsMahasiswa.Count.ToString()
End Sub
```

**3. Menambah Data Baru ke `List(Of T)` melalui `BindingSource`:**
```vbnet
Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
    If Not ValidasiInput() Then Return

    Dim ipk As Decimal
    CobaDesimal(txtIpk.Text, ipk)

    Dim baru As New Mahasiswa(txtNim.Text, txtNama.Text.Trim(), cboJurusan.Text,
                              Integer.Parse(txtAngkatan.Text), ipk)

    ' Tambah lewat BindingSource agar grid otomatis diperbarui
    bsMahasiswa.Add(baru)
    lblJumlah.Text = "Jumlah data: " & bsMahasiswa.Count.ToString()
    BersihkanInput()
End Sub
```
*(Catatan: Jika terlanjur menambahkan data langsung ke `daftarMahasiswa.Add(...)`, panggil `bsMahasiswa.ResetBindings(False)` agar tampilan grid diperbarui.)*

### C. Menggunakan `DataTable`
**`DataTable`** adalah tabel data di dalam memori yang mendukung fitur pengurutan (`Sort`) dan penyaringan (`Filter`) bawaan pada `BindingSource`.

```vbnet
Private Function BuatTabelMahasiswa() As DataTable
    Dim tabel As New DataTable("Mahasiswa")

    ' Mendefinisikan kolom beserta tipe datanya
    tabel.Columns.Add("Nim", GetType(String))
    tabel.Columns.Add("Nama", GetType(String))
    tabel.Columns.Add("Jurusan", GetType(String))
    tabel.Columns.Add("Angkatan", GetType(Integer))
    tabel.Columns.Add("Ipk", GetType(Decimal))

    ' Menambahkan baris sesuai urutan kolom
    tabel.Rows.Add("231712001", "Andi Pratama", "Teknik Informatika", 2023, 3.45D)
    tabel.Rows.Add("231712002", "Sari Wulandari", "Sistem Informasi", 2023, 3.8D)
    tabel.Rows.Add("221712015", "Budi Santoso", "Teknik Informatika", 2022, 3.12D)

    Return tabel
End Function
```

### Perbandingan Sumber Data

| Aspek | Array 2D | `List(Of T)` + `Class` | `DataTable` |
| :--- | :---: | :---: | :---: |
| **Ukuran** | Tetap | Dinamis | Dinamis |
| **Tipe per Kolom** | Satu tipe seragam | Sesuai tipe `Property` | Sesuai tipe kolom |
| **Cara Mengisi Grid** | `Rows.Add` (Manual) | `DataSource` | `DataSource` |
| **Pembuatan Kolom** | Dibuat sendiri | Otomatis | Otomatis |
| **Urut lewat Header** | Ya *(sebagai teks)* | Tidak | Ya |
| **`BindingSource.Filter`** | Tidak | Tidak *(diabaikan)* | Ya |
| **Cocok Untuk** | Data kecil & statis | Data yang diolah sebagai objek di kode | Data yang butuh fitur *filter* dan *sort* |

---

## 4. Merapikan Tampilan Kolom
Pengaturan umum grid seperti `ReadOnly`, `SelectionMode`, dan `AllowUserToAddRows = False` diatur di jendela **Properties (Designer)**. Sementara pengaturan kolom otomatis ditulis dalam kode **setelah `DataSource` diisi**:

```vbnet
Private Sub AturKolom()
    dgvMahasiswa.Columns("Nim").HeaderText = "NIM"
    dgvMahasiswa.Columns("Ipk").HeaderText = "IPK"
    dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Format = "N2" ' Menampilkan 2 angka desimal (misal 3,80)
    dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    dgvMahasiswa.Columns("Angkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    dgvMahasiswa.Columns("Nama").FillWeight = 200
    dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
End Sub
```

---

## 5. Pencarian Data

### Cara 1: `BindingSource.Filter` (Khusus `DataTable`)
Menyaring baris di memori menggunakan ekspresi mirip SQL tanpa mengubah data asli. Karakter khusus seperti tanda kutip tunggal (`'`) harus diamankan terlebih dahulu agar input seperti `Ma'ruf` tidak memicu error.

```vbnet
Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
    Dim kata As String = AmankanTeksFilter(txtCari.Text.Trim())
    If kata = "" Then
        bsMahasiswa.RemoveFilter()
    Else
        bsMahasiswa.Filter = "Nama LIKE '%" & kata & "%' OR Nim LIKE '%" & kata & "%'"
    End If
    PerbaruiJumlah()
End Sub
```

### Cara 2: Perulangan `For Each` (Khusus `List(Of T)`)
Karena `List(Of T)` tidak mendukung `BindingSource.Filter`, pencarian dilakukan dengan mengumpulkan objek yang cocok ke dalam `List` sementara:

```vbnet
Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
    Dim kata As String = txtCari.Text.Trim().ToLower()
    Dim hasil As New List(Of Mahasiswa)

    For Each mhs As Mahasiswa In daftarMahasiswa
        If mhs.Nama.ToLower().Contains(kata) OrElse mhs.Nim.Contains(kata) Then
            hasil.Add(mhs)
        End If
    Next

    bsMahasiswa.DataSource = hasil
    lblJumlah.Text = "Menampilkan " & hasil.Count.ToString() & " dari " &
                     daftarMahasiswa.Count.ToString() & " data"
End Sub
```

---

## 6. Kesalahan Umum yang Harus Dihindari
1. Memanggil `Rows.Add` pada `DataGridView` yang sudah menggunakan `DataSource` (`InvalidOperationException`).
2. Memanggil `Rows.Add` pada `DataGridView` yang belum memiliki kolom (`InvalidOperationException`).
3. Mengatur `dgvMahasiswa.Columns("...")` sebelum `DataSource` diisi (`NullReferenceException`).
4. Menambah data ke `List` lewat `daftar.Add(...)` tanpa `bsMahasiswa.Add(...)` atau `ResetBindings`, sehingga grid tidak ikut berubah.
5. Menggunakan `BindingSource.Filter` ketika sumber datanya adalah `List(Of T)` (filter diabaikan tanpa pesan error).
6. Tidak mengamankan karakter tanda kutip tunggal (`'`) pada ekspresi `Filter` saat mencari nama seperti `Ma'ruf`.
7. Mengisi `List(Of String)` langsung sebagai `DataSource`, sehingga kolom yang muncul hanya kolom `Length`.
8. Membiarkan properti `AllowUserToAddRows` bernilai `True`, sehingga baris kosong bertanda `*` di bagian bawah grid ikut terhitung.
````[cite: 100, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 117, 118]
