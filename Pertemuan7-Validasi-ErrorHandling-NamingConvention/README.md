# Validasi Input, Error Handling & Naming Convention

## 1. Naming Convention Kontrol
Visual Studio secara otomatis memberikan nama *default* seperti `Button1`, `TextBox1`, dan `TextBox2`. Pada form dengan banyak komponen, nama default menyulitkan pembacaan kode sehingga perlu diubah melalui properti **`(Name)`** di jendela **Properties** (bukan properti `Text`).

### Pola Penamaan
* **Format:** `prefix` (3 huruf kecil sesuai jenis kontrol) + `NamaFungsi` (setiap kata diawali huruf besar / *PascalCase*).
* **Aturan:** Tanpa spasi, tidak diawali angka, dan diterapkan pada **semua kontrol** termasuk `Label` yang tidak dipanggil di kode.

### Daftar Prefix Kontrol

| Kontrol | Prefix | Contoh | Kontrol | Prefix | Contoh |
| :--- | :---: | :--- | :--- | :---: | :--- |
| **Form** | `frm` | `frmPendaftaran` | **CheckBox** | `chk` | `chkSetuju` |
| **Label** | `lbl` | `lblJudul` | **RadioButton** | `rdo` | `rdoLakiLaki` |
| **TextBox** | `txt` | `txtNama` | **GroupBox** | `grp` | `grpDataDiri` |
| **Button** | `btn` | `btnSimpan` | **DataGridView** | `dgv` | `dgvData` |
| **ComboBox** | `cbo` | `cboJurusan` | **DateTimePicker** | `dtp` | `dtpTanggalLahir` |
| **ListBox** | `lst` | `lstMahasiswa` | **ErrorProvider** | `err` | `errInput` |

### Kesalahan Umum Penamaan
1. Mengganti `(Name)` **setelah** melakukan *double-click* pada kontrol, sehingga nama prosedur tetap `Button1_Click`. Biasakan mengubah `(Name)` terlebih dahulu sebelum membuat *event*.
2. Mengubah properti `Text` namun mengira sudah mengubah `(Name)`.
3. Menggunakan prefix yang keliru dengan jenis kontrolnya (misalnya `txtJurusan` untuk `ComboBox`).
4. Mencampur bahasa penamaan dalam satu form (misalnya `btnSave` dan `btnHapus`).

---

## 2. Jenis Error dan Exception

| Jenis Error | Penjelasan & Contoh | Cara Penanganan |
| :--- | :--- | :--- |
| **Syntax Error** | Kesalahan penulisan kode (misalnya `Dim x As Integr`). Ditandai garis merah dan program tidak bisa dijalankan. | Diperbaiki langsung di editor sebelum program dijalankan. |
| **Runtime Error (*Exception*)** | Muncul saat program berjalan (misalnya `CInt("abc")`). Program berhenti mendadak jika tidak ditangani. | Ditangkap menggunakan blok **`Try...Catch`** atau dicegah dengan validasi. |
| **Logic Error** | Program berjalan normal tanpa crash, tetapi hasil keluaran keliru (misalnya rumus rata-rata salah). | Diuji menggunakan skenario data yang hasilnya sudah diketahui. |

### Exception yang Sering Muncul

| Tipe Exception | Penyebab Umum |
| :--- | :--- |
| **`FormatException`** | `Integer.Parse("abc")`: format teks bukan angka yang valid. |
| **`InvalidCastException`** | `CInt("abc")`: konversi tipe data gaya VB gagal dilakukan. |
| **`OverflowException`** | Nilai angka melebihi batas kapasitas tipe data (misalnya terlalu besar untuk `Integer`). |
| **`DivideByZeroException`** | Pembagian bilangan bulat dengan angka nol (operator `\` atau `Mod`). |
| **`IndexOutOfRangeException`** | Mengakses indeks array di luar batas panjang array. |
| **`NullReferenceException`** | Mengakses objek yang masih bernilai `Nothing` (belum diinstansiasi dengan `New`). |
| **`IOException`** | File sedang dipakai oleh program lain atau tidak memiliki izin tulis. |

---

## 3. Penanganan Error dengan `Try...Catch...Finally`

Prinsip utama: **Cegah dengan validasi apa yang bisa dicegah. Tangkap dengan `Try...Catch` apa yang tidak bisa dicegah** (seperti akses file, koneksi database, atau jaringan).

### A. `Try...Catch` Dasar
```vbnet
Private Sub btnTryCatch_Click(sender As Object, e As EventArgs) Handles btnTryCatch.Click
    Try
        Dim angka As Integer = Integer.Parse(txtInput.Text)
        lblHasil.Text = "Berhasil dikonversi: " & angka.ToString()
    Catch ex As Exception
        lblHasil.Text = "Konversi gagal, program tetap berjalan."
        MessageBox.Show("Input harus bilangan bulat, misalnya 25." & vbCrLf &
                        "Detail: " & ex.Message, "Input Tidak Valid",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Try
End Sub
```

### B. `Catch` Bertingkat
Blok `Catch` diperiksa dari atas ke bawah. Letakkan tipe exception yang paling **spesifik di bagian atas**, dan `Exception` umum di paling bawah.

```vbnet
Private Sub btnCatchBertingkat_Click(sender As Object, e As EventArgs) Handles btnCatchBertingkat.Click
    Try
        Dim angka As Integer = Integer.Parse(txtInput.Text)
        Dim hasil As Integer = 1000 \ angka
        lblHasil.Text = "1000 \ " & angka.ToString() & " = " & hasil.ToString()
    Catch ex As FormatException
        lblHasil.Text = "Format salah: input bukan bilangan bulat."
    Catch ex As OverflowException
        lblHasil.Text = "Angka terlalu besar untuk tipe Integer."
    Catch ex As DivideByZeroException
        lblHasil.Text = "Pembagian dengan nol tidak diperbolehkan."
    Catch ex As Exception
        lblHasil.Text = "Error lain: " & ex.Message
    End Try
End Sub
```

### C. Blok `Finally`
Blok **`Finally`** selalu dijalankan baik terjadi error maupun tidak. Digunakan untuk membersihkan sumber daya seperti menutup file (`StreamWriter.Close()`), menutup koneksi database, atau mengaktifkan kembali tombol.

```vbnet
Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
    Dim penulis As StreamWriter = Nothing
    Try
        penulis = New StreamWriter(lokasiEkspor)
        For Each baris As Object In lstMahasiswa.Items
            penulis.WriteLine(baris.ToString().Replace(" | ", ";"))
        Next
        lblStatus.Text = "Data diekspor ke " & lokasiEkspor
    Catch ex As IOException
        MessageBox.Show("File sedang dipakai program lain atau tidak bisa ditulis." &
                        vbCrLf & ex.Message, "Ekspor Gagal")
    Finally
        If penulis IsNot Nothing Then penulis.Close()
    End Try
End Sub
```

---

## 4. Validasi Input dengan `TryParse`

### Perbandingan `CInt`, `Val`, dan `Integer.TryParse`

| Input | `CInt(teks)` | `Val(teks)` | `Integer.TryParse` |
| :--- | :---: | :---: | :---: |
| `"abc"` | `InvalidCastException` | `0` | `False` |
| `"12abc"` | `InvalidCastException` | `12` | `False` |
| `"3,5"` | `35` atau `4` *(tergantung regional Windows)* | `3` | `False` |
| `"99999999999"` | `OverflowException` | `99999999999` | `False` |
| `""` *(kosong)* | `InvalidCastException` | `0` | `False` |

* Jangan gunakan `Val()` untuk validasi karena tidak memunculkan error dan meloloskan input salah seperti `"12abc"` menjadi `12`.
* Gunakan **`TryParse`** (`Integer.TryParse`, `Decimal.TryParse`, `Double.TryParse`, `Date.TryParse`) karena mengembalikan `True` atau `False` tanpa melemparkan exception.

### Contoh Penggunaan `Integer.TryParse`
```vbnet
Private Sub btnTryParse_Click(sender As Object, e As EventArgs) Handles btnTryParse.Click
    Dim angka As Integer
    If Integer.TryParse(txtInput.Text, angka) Then
        lblHasil.Text = "Valid. Nilai angka = " & angka.ToString()
    Else
        lblHasil.Text = "Bukan bilangan bulat yang valid. Tidak ada exception."
    End If
End Sub
```

### Penanganan Desimal (Koma dan Titik)
Windows berbahasa Indonesia memakai koma (`,`) sebagai pemisah desimal sehingga `Decimal.TryParse("3.75")` dapat terbaca menjadi `375`. Solusinya adalah mengganti tanda koma menjadi titik lalu mem-parsing menggunakan `CultureInfo.InvariantCulture`:

```vbnet
Public Function CobaDesimal(teks As String, ByRef hasil As Decimal) As Boolean
    Dim teksTitik As String = teks.Trim().Replace(",", ".")
    Return Decimal.TryParse(teksTitik, NumberStyles.AllowDecimalPoint,
                            CultureInfo.InvariantCulture, hasil)
End Function
```

---

## 5. ErrorProvider dan Pola Validasi Form

**`ErrorProvider`** menampilkan ikon tanda seru merah di samping kontrol yang inputnya salah beserta *tooltip* pesan kesalahan saat kursor diarahkan. Komponen ini muncul di *component tray* bagian bawah Designer.

### Fungsi `ValidasiInput()`
```vbnet
Private Function ValidasiInput() As Boolean
    errInput.Clear() ' Hapus semua tanda error lama
    Dim valid As Boolean = True

    If Kosong(txtNama.Text) Then
        errInput.SetError(txtNama, "Nama wajib diisi.")
        valid = False
    End If

    Dim angkatan As Integer
    If Not Integer.TryParse(txtAngkatan.Text, angkatan) OrElse
       angkatan < 2015 OrElse angkatan > Date.Today.Year Then
        errInput.SetError(txtAngkatan, "Angkatan harus angka 2015 s.d. tahun ini.")
        valid = False
    End If

    Return valid
End Function
```

### Validasi pada Event `Validating`
Berjalan otomatis saat fokus berpindah meninggalkan kontrol. Hindari penggunaan `e.Cancel = True` agar pengguna tidak terkunci pada satu kotak input.

```vbnet
Private Sub txtNim_Validating(sender As Object, e As CancelEventArgs) Handles txtNim.Validating
    If txtNim.Text = "" Then Return
    If SemuaDigit(txtNim.Text, 9) Then
        errInput.SetError(txtNim, "")
    Else
        errInput.SetError(txtNim, "NIM harus 9 digit angka.")
    End If
End Sub
```

### Penerapan pada Tombol Simpan (`btnSimpan`)
```vbnet
Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
    If Not ValidasiInput() Then
        lblStatus.Text = "Periksa isian yang bertanda merah."
        Return
    End If

    ' Semua isian sudah valid, konversi pasti berhasil
    Dim ipk As Decimal
    CobaDesimal(txtIpk.Text, ipk)

    lstMahasiswa.Items.Add(txtNim.Text & " | " & txtNama.Text.Trim() & " | " &
                           cboJurusan.Text & " | " & txtAngkatan.Text & " | " & ipk.ToString("0.00"))
    daftarNim.Add(txtNim.Text)

    lblStatus.Text = "Data " & txtNama.Text.Trim() & " tersimpan."
    BersihkanForm()
End Sub
```
````[cite: 74, 75, 76, 77, 78, 79, 81, 83, 84, 85, 86, 88, 89, 90, 91, 92, 93, 95]
