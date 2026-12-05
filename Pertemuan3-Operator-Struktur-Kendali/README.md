---

### 3. Pertemuan 3 (`Pertemuan3-Operator-dan-Struktur-Pengendalian/README.md`)

```markdown
# Operator dan Struktur Pengendalian

## 1. Pengertian Operator
**Operator** adalah simbol khusus yang digunakan untuk melakukan operasi tertentu pada satu atau lebih nilai yang disebut *operand*. Jenis-jenis operator terbagi menjadi lima kategori utama:

### A. Operator Aritmatika
Digunakan untuk melakukan operasi matematika dasar pada nilai numerik atau variabel.

| Simbol | Nama Operator | Deskripsi | Contoh |
| :---: | :--- | :--- | :--- |
| `+` | Penjumlahan | Menjumlahkan dua nilai | `5 + 3 = 8` |
| `-` | Pengurangan | Mengurangi nilai satu dengan nilai lain | `7 - 4 = 3` |
| `*` | Perkalian | Mengalikan dua nilai | `6 * 2 = 12` |
| `/` | Pembagian | Membagi nilai satu dengan nilai lain | `10 / 2 = 5` |
| `%` / `Mod` | Modulus (Sisa Bagi) | Menghasilkan sisa hasil pembagian | `10 % 3 = 1` |

### B. Operator Penugasan (*Assignment*)
Digunakan untuk memberikan atau memperbarui nilai ke dalam sebuah variabel.

| Simbol | Nama Operator | Deskripsi | Ekuivalen | Contoh |
| :---: | :--- | :--- | :--- | :--- |
| `=` | Penugasan sederhana | Memberikan nilai ke variabel | `a = b` | `x = 10` |
| `+=` | Tambah dan tugas | Menambahkan nilai ke variabel | `a = a + b` | `x += 5` |
| `-=` | Kurang dan tugas | Mengurangi nilai dari variabel | `a = a - b` | `x -= 3` |
| `*=` | Kali dan tugas | Mengalikan nilai dengan variabel | `a = a * b` | `x *= 2` |
| `/=` | Bagi dan tugas | Membagi nilai dengan variabel | `a = a / b` | `x /= 4` |
| `%=` | Modulus dan tugas | Mengambil sisa bagi ke variabel | `a = a % b` | `x %= 3` |

### C. Operator Perbandingan
Digunakan untuk membandingkan dua nilai (angka atau teks) dan menghasilkan nilai boolean (`True` atau `False`).

| Simbol | Nama Operator | Deskripsi | Contoh |
| :---: | :--- | :--- | :--- |
| `=` / `==` | Sama dengan | Mengecek apakah dua nilai sama | `5 = 5` $\rightarrow$ `True` |
| `<>` / `!=` | Tidak sama dengan | Mengecek apakah dua nilai tidak sama | `5 <> 3` $\rightarrow$ `True` |
| `>` | Lebih besar dari | Mengecek apakah nilai kiri lebih besar dari kanan | `7 > 3` $\rightarrow$ `True` |
| `<` | Lebih kecil dari | Mengecek apakah nilai kiri lebih kecil dari kanan | `2 < 4` $\rightarrow$ `True` |
| `>=` | Lebih besar atau sama dengan | Mengecek apakah nilai kiri lebih besar atau sama dengan kanan | `5 >= 5` $\rightarrow$ `True` |
| `<=` | Lebih kecil atau sama dengan | Mengecek apakah nilai kiri lebih kecil atau sama dengan kanan | `3 <= 7` $\rightarrow$ `True` |

### D. Operator Logika
Menghubungkan beberapa ekspresi boolean untuk menghasilkan satu nilai kebenaran akhir.

| Operator | Nama Operator | Deskripsi |
| :---: | :--- | :--- |
| `And` | Dan (AND) | Menghasilkan `True` hanya jika kedua kondisi bernilai `True`. |
| `Or` | Atau (OR) | Menghasilkan `True` jika salah satu atau kedua kondisi bernilai `True`. |
| `Not` | Bukan (NOT) | Membalikkan nilai logika (`True` menjadi `False`, dan sebaliknya). |
| `Xor` | Eksklusif Atau (XOR) | Menghasilkan `True` jika hanya salah satu kondisi bernilai `True` (tidak keduanya). |
| `Not (A Or B)` | Bukan Atau (NOR) | Kebalikan dari OR; menghasilkan `True` hanya jika kedua kondisi bernilai `False`. |
| `Not (A And B)` | Bukan Dan (NAND) | Kebalikan dari AND; menghasilkan `True` kecuali jika kedua kondisi bernilai `True`. |

### E. Operator Increment & Decrement
Digunakan untuk menambah (`+1`) atau mengurangi (`-1`) nilai variabel sebanyak satu satuan.

| Kategori | Operator | Nama Operator | Deskripsi | Contoh |
| :--- | :---: | :--- | :--- | :--- |
| **Increment (+1)** | `++x` | Pre-increment | Menambah nilai variabel terlebih dahulu, lalu digunakan | `x = ++x` |
| **Increment (+1)** | `x++` | Post-increment | Menggunakan nilai variabel dahulu, lalu menambah nilainya | `x = x++` |
| **Increment (+1)** | `x += 1` | Increment singkatan | Menambah nilai variabel sebesar 1 (umum di VB.NET) | `x += 1` |
| **Decrement (-1)** | `--x` | Pre-decrement | Mengurangi nilai variabel terlebih dahulu, lalu digunakan | `x = --x` |
| **Decrement (-1)** | `x--` | Post-decrement | Menggunakan nilai variabel dahulu, lalu mengurangi nilainya | `x = x--` |
| **Decrement (-1)** | `x -= 1` | Decrement singkatan | Mengurangi nilai variabel sebesar 1 (umum di VB.NET) | `x -= 1` |

---

## 2. Ekspresi
**Ekspresi** adalah kombinasi dari nilai, variabel, operator, dan pemanggilan metode yang dievaluasi menjadi satu nilai tunggal. Potongan kode ini menghasilkan suatu nilai ketika dijalankan dan dapat digunakan di mana pun nilai dibutuhkan.

---

## 3. Struktur Pengendalian: Percabangan
**Percabangan** adalah struktur kontrol alur program yang menentukan jalannya eksekusi kode berdasarkan kondisi tertentu (`True` atau `False`).

### Jenis-Jenis Percabangan
1. **`If` Statement:** Percabangan yang hanya memiliki satu blok pilihan aksi ketika kondisi bernilai benar.
2. **`If - Else` Statement:** Menjalankan satu blok kode jika kondisi benar, dan menjalankan blok kode alternatif jika kondisi salah.
3. **`If - ElseIf` Statement:** Digunakan ketika terdapat beberapa kondisi berurutan yang harus diperiksa.
4. **`Switch` Statement (`Select Case`):** Alternatif dari `If...Else` bertingkat agar lebih rapi saat memilih aksi berdasarkan kecocokan nilai suatu variabel.
5. **Operator Ternary:** Bentuk percabangan singkat dalam satu baris sebagai pengganti `If...Else` sederhana.

### Contoh Kode di VB.NET

**Select Case (Switch Statement):**
```vbnet
Select Case nilai
    Case 1
        hasil = "Sangat Baik"
    Case 2
        hasil = "Baik"
    Case 3
        hasil = "Cukup"
    Case Else
        hasil = "Kurang"
End Select
