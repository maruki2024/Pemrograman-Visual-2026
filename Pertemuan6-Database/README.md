# Database dalam Pemrograman Visual

## 1. Pengertian Database
**Database** adalah kumpulan data terstruktur yang disimpan secara sistematis agar dapat diakses, dikelola, dan dimanipulasi oleh aplikasi. Dalam pengembangan perangkat lunak, database berperan menyimpan informasi penting sehingga aplikasi mampu menyajikan, mengubah, dan menjaga konsistensi data.

---

## 2. Teknologi Database yang Digunakan

### A. PostgreSQL
**PostgreSQL** (sering disebut *Postgres*) adalah sistem manajemen basis data relasional-objek (*Object-Relational Database Management System* / ORDBMS) kelas atas yang bersifat sumber terbuka (*open-source*). Sistem ini menggunakan dan memperluas bahasa SQL untuk menyimpan, mengelola, dan mengambil data secara aman serta efisien.

### B. Supabase
**Supabase** adalah platform *Backend-as-a-Service* (BaaS) yang membungkus PostgreSQL menjadi solusi *cloud* siap pakai. Jika PostgreSQL diibaratkan sebagai "mesin" utamanya, Supabase adalah "pabrik" lengkap dengan panel kendali (API, *Authentication*, dan *Dashboard*) sehingga aplikasi dapat langsung dikembangkan tanpa harus membangun infrastruktur server dari nol.

### C. Npgsql
**Npgsql** adalah *data provider* ADO.NET sumber terbuka (*open-source*) yang berfungsi sebagai "jembatan" penghubung utama antara aplikasi berbasis **.NET** (seperti VB.NET, C#, dan F#) dengan database **PostgreSQL**.

---

## 3. Komponen Utama Npgsql di VB.NET

| Nama Komponen | Fungsi dan Peran |
| :--- | :--- |
| **`NpgsqlConnection`** | Membuat, membuka, dan mengelola jalur koneksi fisik (sesi) antara aplikasi .NET dengan database PostgreSQL. |
| **`NpgsqlCommand`** | Mendefinisikan dan mengeksekusi perintah kueri teks SQL (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) atau *stored procedure* terhadap database melalui jalur koneksi yang aktif. |
| **`NpgsqlDataAdapter`** | Bertindak sebagai perantara yang mengambil kumpulan data dari PostgreSQL untuk disimpan ke memori aplikasi (`DataTable` atau `DataSet`), serta mengirimkan kembali perubahan data dari memori ke database. |
| **`NpgsqlCommandBuilder`** | Utilitas yang secara otomatis menghasilkan kueri `INSERT`, `UPDATE`, dan `DELETE` untuk `NpgsqlDataAdapter` berdasarkan kueri `SELECT`, sehingga pengembang tidak perlu menulis kueri modifikasi secara manual. |
```[cite: 65, 66, 67, 68, 69, 70]
