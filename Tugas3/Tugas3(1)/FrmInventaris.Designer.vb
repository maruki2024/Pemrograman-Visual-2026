<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInventaris
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        dgvBuku = New DataGridView()
        colKodeBuku = New DataGridViewTextBoxColumn()
        colJudul = New DataGridViewTextBoxColumn()
        colPenulis = New DataGridViewTextBoxColumn()
        colKategori = New DataGridViewTextBoxColumn()
        colTahun = New DataGridViewTextBoxColumn()
        colStok = New DataGridViewTextBoxColumn()
        cboFilterKategori = New ComboBox()
        lblFilter = New Label()
        txtCari = New TextBox()
        lblCari = New Label()
        txtStok = New TextBox()
        lblStok = New Label()
        txtTahun = New TextBox()
        lblTahun = New Label()
        cboKategori = New ComboBox()
        lblKategori = New Label()
        txtPenulis = New TextBox()
        lblPenulis = New Label()
        txtJudul = New TextBox()
        lblJudul = New Label()
        txtKodeBuku = New TextBox()
        lblKodeBuku = New Label()
        lblJudulForm = New Label()
        btnTambah = New Button()
        btnBersihkan = New Button()
        lblJumlah = New Label()
        lblTotalStok = New Label()
        errBuku = New ErrorProvider(components)
        bsBuku = New BindingSource(components)
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(errBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Columns.AddRange(New DataGridViewColumn() {colKodeBuku, colJudul, colPenulis, colKategori, colTahun, colStok})
        dgvBuku.Location = New Point(422, 153)
        dgvBuku.MultiSelect = False
        dgvBuku.Name = "dgvBuku"
        dgvBuku.ReadOnly = True
        dgvBuku.RowHeadersWidth = 51
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.Size = New Size(803, 521)
        dgvBuku.TabIndex = 35
        ' 
        ' colKodeBuku
        ' 
        colKodeBuku.HeaderText = "Kode Buku"
        colKodeBuku.MinimumWidth = 6
        colKodeBuku.Name = "colKodeBuku"
        colKodeBuku.ReadOnly = True
        colKodeBuku.Width = 125
        ' 
        ' colJudul
        ' 
        colJudul.HeaderText = "Judul"
        colJudul.MinimumWidth = 6
        colJudul.Name = "colJudul"
        colJudul.ReadOnly = True
        colJudul.Width = 125
        ' 
        ' colPenulis
        ' 
        colPenulis.HeaderText = "Penulis"
        colPenulis.MinimumWidth = 6
        colPenulis.Name = "colPenulis"
        colPenulis.ReadOnly = True
        colPenulis.Width = 125
        ' 
        ' colKategori
        ' 
        colKategori.HeaderText = "Kategori"
        colKategori.MinimumWidth = 6
        colKategori.Name = "colKategori"
        colKategori.ReadOnly = True
        colKategori.Width = 125
        ' 
        ' colTahun
        ' 
        colTahun.HeaderText = "Tahun"
        colTahun.MinimumWidth = 6
        colTahun.Name = "colTahun"
        colTahun.ReadOnly = True
        colTahun.Width = 125
        ' 
        ' colStok
        ' 
        colStok.HeaderText = "Stok"
        colStok.MinimumWidth = 6
        colStok.Name = "colStok"
        colStok.ReadOnly = True
        colStok.Width = 125
        ' 
        ' cboFilterKategori
        ' 
        cboFilterKategori.FormattingEnabled = True
        cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboFilterKategori.Location = New Point(785, 99)
        cboFilterKategori.Name = "cboFilterKategori"
        cboFilterKategori.Size = New Size(332, 28)
        cboFilterKategori.TabIndex = 34
        ' 
        ' lblFilter
        ' 
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(785, 64)
        lblFilter.Name = "lblFilter"
        lblFilter.Size = New Size(103, 20)
        lblFilter.TabIndex = 33
        lblFilter.Text = "Filter Kategori"
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(422, 99)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(332, 27)
        txtCari.TabIndex = 32
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(422, 64)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(124, 20)
        lblCari.TabIndex = 31
        lblCari.Text = "Cari Judul/Penulis"
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(13, 560)
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(331, 27)
        txtStok.TabIndex = 30
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(12, 525)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(38, 20)
        lblStok.TabIndex = 29
        lblStok.Text = "Stok"
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(12, 473)
        txtTahun.Name = "txtTahun"
        txtTahun.Size = New Size(332, 27)
        txtTahun.TabIndex = 28
        ' 
        ' lblTahun
        ' 
        lblTahun.AutoSize = True
        lblTahun.Location = New Point(12, 436)
        lblTahun.Name = "lblTahun"
        lblTahun.Size = New Size(89, 20)
        lblTahun.TabIndex = 27
        lblTahun.Text = "Tahun Terbit"
        ' 
        ' cboKategori
        ' 
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(13, 383)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(331, 28)
        cboKategori.TabIndex = 26
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(13, 348)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(66, 20)
        lblKategori.TabIndex = 25
        lblKategori.Text = "Kategori"
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Location = New Point(13, 287)
        txtPenulis.Name = "txtPenulis"
        txtPenulis.Size = New Size(331, 27)
        txtPenulis.TabIndex = 24
        ' 
        ' lblPenulis
        ' 
        lblPenulis.AutoSize = True
        lblPenulis.Location = New Point(13, 255)
        lblPenulis.Name = "lblPenulis"
        lblPenulis.Size = New Size(54, 20)
        lblPenulis.TabIndex = 23
        lblPenulis.Text = "Penulis"
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(13, 193)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(331, 27)
        txtJudul.TabIndex = 22
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(13, 153)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(79, 20)
        lblJudul.TabIndex = 21
        lblJudul.Text = "Judul Buku"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(12, 99)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(332, 27)
        txtKodeBuku.TabIndex = 20
        ' 
        ' lblKodeBuku
        ' 
        lblKodeBuku.AutoSize = True
        lblKodeBuku.Location = New Point(12, 64)
        lblKodeBuku.Name = "lblKodeBuku"
        lblKodeBuku.Size = New Size(80, 20)
        lblKodeBuku.TabIndex = 19
        lblKodeBuku.Text = "Kode Buku"
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(12, 9)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(332, 31)
        lblJudulForm.TabIndex = 18
        lblJudulForm.Text = "Inventaris Buku Perpustakaan"
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(13, 593)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(112, 39)
        btnTambah.TabIndex = 36
        btnTambah.Text = "Tambah Buku"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Location = New Point(232, 593)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(112, 39)
        btnBersihkan.TabIndex = 37
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(422, 687)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(190, 20)
        lblJumlah.TabIndex = 38
        lblJumlah.Text = "Menampilkan X dari Y buku"
        ' 
        ' lblTotalStok
        ' 
        lblTotalStok.AutoSize = True
        lblTotalStok.Location = New Point(422, 719)
        lblTotalStok.Name = "lblTotalStok"
        lblTotalStok.Size = New Size(159, 20)
        lblTotalStok.TabIndex = 39
        lblTotalStok.Text = "Total stok yang tampil:"
        ' 
        ' errBuku
        ' 
        errBuku.ContainerControl = Me
        ' 
        ' FrmInventaris
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1240, 761)
        Controls.Add(lblTotalStok)
        Controls.Add(lblJumlah)
        Controls.Add(btnBersihkan)
        Controls.Add(btnTambah)
        Controls.Add(dgvBuku)
        Controls.Add(cboFilterKategori)
        Controls.Add(lblFilter)
        Controls.Add(txtCari)
        Controls.Add(lblCari)
        Controls.Add(txtStok)
        Controls.Add(lblStok)
        Controls.Add(txtTahun)
        Controls.Add(lblTahun)
        Controls.Add(cboKategori)
        Controls.Add(lblKategori)
        Controls.Add(txtPenulis)
        Controls.Add(lblPenulis)
        Controls.Add(txtJudul)
        Controls.Add(lblJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblKodeBuku)
        Controls.Add(lblJudulForm)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FrmInventaris"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventaris Buku Perpustakaan"
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(errBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents colKodeBuku As DataGridViewTextBoxColumn
    Friend WithEvents colJudul As DataGridViewTextBoxColumn
    Friend WithEvents colPenulis As DataGridViewTextBoxColumn
    Friend WithEvents colKategori As DataGridViewTextBoxColumn
    Friend WithEvents colTahun As DataGridViewTextBoxColumn
    Friend WithEvents colStok As DataGridViewTextBoxColumn
    Friend WithEvents cboFilterKategori As ComboBox
    Friend WithEvents lblFilter As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents lblCari As Label
    Friend WithEvents txtStok As TextBox
    Friend WithEvents lblStok As Label
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents lblTahun As Label
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents lblKategori As Label
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents lblPenulis As Label
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents lblJudul As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents lblKodeBuku As Label
    Friend WithEvents lblJudulForm As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents lblJumlah As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents errBuku As ErrorProvider
    Friend WithEvents bsBuku As BindingSource

End Class
