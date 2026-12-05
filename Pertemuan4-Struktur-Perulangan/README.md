# Struktur Perulangan (Looping)

## 1. Pengertian Perulangan
**Perulangan (*Looping*)** adalah struktur kontrol yang menjalankan sebuah blok instruksi secara berulang kali selama kondisi tertentu terpenuhi (`Boolean True`) atau sebanyak jumlah pengulangan yang telah ditetapkan. Tujuan utamanya adalah untuk mengautomasi tugas berulang, memproses koleksi data (*array* atau *list*), dan mengurangi duplikasi kode program.

---

## 2. Fungsi dan Manfaat Perulangan
* **Mempermudah dan Mempercepat Pekerjaan Berulang:** Eksekusi instruksi yang sama berjalan otomatis tanpa intervensi manual.
* **Menghindari Penulisan Kode Manual:** Mengurangi baris kode yang ditulis berulang kali dan meminimalkan risiko *human error*.
* **Pengolahan Data dalam Jumlah Besar:** Memungkinkan pemrosesan ratusan hingga ribuan data secara efisien.
* **Meningkatkan Struktur dan Pemeliharaan Kode:** Kode program menjadi lebih ringkas, terstruktur, dan mudah diperbarui.
* **Fleksibilitas:** Jumlah iterasi maupun kondisi berhenti dapat diatur secara dinamis sesuai kebutuhan logika aplikasi.

---

## 3. Tipe Perulangan

| Tipe Perulangan | Karakteristik | Contoh Struktur |
| :--- | :--- | :--- |
| **Counted Loop** | Jumlah pengulangan sudah diketahui atau terhitung dengan jelas karena memiliki batas nilai awal dan nilai akhir tertentu. | `For - Next` |
| **Uncounted Loop** | Jumlah pengulangan tidak diketahui di awal; perulangan terus dijalankan selama kondisi tertentu yang diuji bernilai benar (`True`). | `While`, `Do - Loop` |

---

## 4. Jenis-Jenis Perulangan dan Contoh Kode (VB.NET)

### A. `For - Next`
`For - Next` digunakan untuk mengulang perintah dengan jumlah pengulangan yang sudah pasti atau telah ditentukan di awal. Blok kode di dalamnya dieksekusi secara sistematis sebanyak jumlah iterasi yang diinginkan tanpa perlu menuliskan pemeriksaan kondisi secara eksplisit di dalam blok perulangan.

```vbnet
For i As Integer = 1 To 5
    ListBox1.Items.Add(i)
Next
```

**Hasil Output:**
```text
1
2
3
4
5
```

#### Penggunaan Variabel Pengontrol (`Step`)
Variabel pengontrol mengatur jumlah pengulangan berdasarkan **nilai awal**, **nilai akhir**, dan **langkah perulangan (`Step`)**:

* **Perulangan Naik (`Step 1`):** Nilai awal `1` sampai `10` dengan penambahan `1` pada setiap iterasi.
  ```vbnet
  For i As Integer = 1 To 10
      ' perintah yang diulang
  Next
  ```

* **Perulangan Turun (`Step -1`):** Nilai awal `10` sampai `1` dengan pengurangan `1` pada setiap iterasi.
  ```vbnet
  For i As Integer = 10 To 1 Step -1
      ' perintah yang diulang
  Next
  ```

---

### B. `Do - Loop`
`Do - Loop` digunakan untuk kasus perulangan dengan jumlah iterasi yang tidak diketahui sebelumnya. Blok perintah akan terus diulang selama kondisi bernilai `True` dan berhenti ketika kondisi bernilai `False`.

```vbnet
Do
    ' perintah yang diulang
    ' misalnya menambah nilai
Loop While kondisi
```

**Contoh Output:**
```text
1
2
3
4
5
```

---

### C. `While - End While` (Kondisi Dicek di Awal)
Pada struktur `While`, kondisi diperiksa di awal sebelum blok perintah dijalankan. Perulangan hanya dieksekusi apabila kondisi awal bernilai `True`; jika sejak awal kondisi bernilai `False`, perulangan tidak akan dijalankan sama sekali.

```vbnet
Dim i As Integer = 1
While i <= 10
    ListBox1.Items.Add(i)
    i = i + 1
End While
```

**Contoh Output:**
```text
1
2
3
4
5
6
7
8
9
10
```

---

### D. `Do While ... Loop`
Struktur `Do While` menjalankan blok perintah di dalamnya secara berulang kali selama kondisi yang diuji bernilai `True` dan berhenti saat kondisi menjadi `False`.

```vbnet
Do While kondisi
    ' perintah yang diulang
    ' misalnya menambah nilai
    ' update variabel
Loop
```

**Contoh Output:**
```text
1
2
3
4
5
```

---

### E. `Nested Loop` (Perulangan Bersarang)
**Nested Loop** adalah struktur perulangan yang terdapat di dalam perulangan lainnya. Perulangan dalam (*inner loop*) akan dijalankan secara lengkap dari awal hingga selesai untuk setiap satu kali iterasi pada perulangan luar (*outer loop*).

```vbnet
For i As Integer = 1 To 3
    For j As Integer = 1 To 3
        ListBox1.Items.Add(i & "-" & j)
    Next
Next
```

**Hasil Output:**
```text
1-1
1-2
1-3
2-1
2-2
2-3
3-1
3-2
3-3
```
````[cite: 39, 41, 42, 43, 44, 45, 46, 47, 48, 49]
