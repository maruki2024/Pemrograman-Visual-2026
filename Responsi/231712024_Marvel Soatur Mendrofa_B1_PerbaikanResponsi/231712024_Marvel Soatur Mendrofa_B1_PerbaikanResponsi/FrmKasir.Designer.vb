<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmKasir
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
        lblJudul = New Label()
        lblLayanan = New Label()
        cboLayanan = New ComboBox()
        btnTambah = New Button()
        btnBaru = New Button()
        lblJumlah = New Label()
        txtJumlah = New TextBox()
        dgvPesanan = New DataGridView()
        lblTotal = New Label()
        errInput = New ErrorProvider(components)
        bsPesanan = New BindingSource(components)
        colLayanan = New DataGridViewTextBoxColumn()
        colJumlah = New DataGridViewTextBoxColumn()
        colHarga = New DataGridViewTextBoxColumn()
        colDiskon = New DataGridViewTextBoxColumn()
        colSubtotal = New DataGridViewTextBoxColumn()
        CType(dgvPesanan, ComponentModel.ISupportInitialize).BeginInit()
        CType(errInput, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsPesanan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(12, 9)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(170, 31)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Kasir Fotokopi"
        ' 
        ' lblLayanan
        ' 
        lblLayanan.AutoSize = True
        lblLayanan.Location = New Point(12, 66)
        lblLayanan.Name = "lblLayanan"
        lblLayanan.Size = New Size(63, 20)
        lblLayanan.TabIndex = 1
        lblLayanan.Text = "Layanan"
        ' 
        ' cboLayanan
        ' 
        cboLayanan.DropDownStyle = ComboBoxStyle.DropDownList
        cboLayanan.FormattingEnabled = True
        cboLayanan.Items.AddRange(New Object() {"Fotokopi", "Print Hitam Putih", "Print Warna", "Jilid"})
        cboLayanan.Location = New Point(81, 66)
        cboLayanan.Name = "cboLayanan"
        cboLayanan.Size = New Size(298, 28)
        cboLayanan.TabIndex = 2
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(440, 66)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(112, 29)
        btnTambah.TabIndex = 3
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnBaru
        ' 
        btnBaru.Location = New Point(575, 66)
        btnBaru.Name = "btnBaru"
        btnBaru.Size = New Size(112, 29)
        btnBaru.TabIndex = 4
        btnBaru.Text = "Transaksi Baru"
        btnBaru.UseVisualStyleBackColor = True
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(12, 130)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(116, 20)
        lblJumlah.TabIndex = 5
        lblJumlah.Text = "Jumlah (lembar)"
        ' 
        ' txtJumlah
        ' 
        txtJumlah.Location = New Point(134, 123)
        txtJumlah.Name = "txtJumlah"
        txtJumlah.Size = New Size(245, 27)
        txtJumlah.TabIndex = 6
        ' 
        ' dgvPesanan
        ' 
        dgvPesanan.AllowUserToAddRows = False
        dgvPesanan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPesanan.Columns.AddRange(New DataGridViewColumn() {colLayanan, colJumlah, colHarga, colDiskon, colSubtotal})
        dgvPesanan.Location = New Point(12, 177)
        dgvPesanan.MultiSelect = False
        dgvPesanan.Name = "dgvPesanan"
        dgvPesanan.ReadOnly = True
        dgvPesanan.RowHeadersWidth = 51
        dgvPesanan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPesanan.Size = New Size(675, 314)
        dgvPesanan.TabIndex = 7
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(575, 528)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(28, 20)
        lblTotal.TabIndex = 8
        lblTotal.Text = "Rp"
        ' 
        ' errInput
        ' 
        errInput.ContainerControl = Me
        ' 
        ' colLayanan
        ' 
        colLayanan.HeaderText = "Layanan"
        colLayanan.MinimumWidth = 6
        colLayanan.Name = "colLayanan"
        colLayanan.ReadOnly = True
        colLayanan.Width = 125
        ' 
        ' colJumlah
        ' 
        colJumlah.HeaderText = "Jumlah"
        colJumlah.MinimumWidth = 6
        colJumlah.Name = "colJumlah"
        colJumlah.ReadOnly = True
        colJumlah.Width = 125
        ' 
        ' colHarga
        ' 
        colHarga.HeaderText = "Harga Satuan"
        colHarga.MinimumWidth = 6
        colHarga.Name = "colHarga"
        colHarga.ReadOnly = True
        colHarga.Width = 125
        ' 
        ' colDiskon
        ' 
        colDiskon.HeaderText = "Diskon"
        colDiskon.MinimumWidth = 6
        colDiskon.Name = "colDiskon"
        colDiskon.ReadOnly = True
        colDiskon.Width = 125
        ' 
        ' colSubtotal
        ' 
        colSubtotal.HeaderText = "Subtotal"
        colSubtotal.MinimumWidth = 6
        colSubtotal.Name = "colSubtotal"
        colSubtotal.ReadOnly = True
        colSubtotal.Width = 125
        ' 
        ' FrmKasir
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(700, 574)
        Controls.Add(lblTotal)
        Controls.Add(dgvPesanan)
        Controls.Add(txtJumlah)
        Controls.Add(lblJumlah)
        Controls.Add(btnBaru)
        Controls.Add(btnTambah)
        Controls.Add(cboLayanan)
        Controls.Add(lblLayanan)
        Controls.Add(lblJudul)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FrmKasir"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Kasir Fotokopi"
        CType(dgvPesanan, ComponentModel.ISupportInitialize).EndInit()
        CType(errInput, ComponentModel.ISupportInitialize).EndInit()
        CType(bsPesanan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblLayanan As Label
    Friend WithEvents cboLayanan As ComboBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBaru As Button
    Friend WithEvents lblJumlah As Label
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents dgvPesanan As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents errInput As ErrorProvider
    Friend WithEvents bsPesanan As BindingSource
    Friend WithEvents colLayanan As DataGridViewTextBoxColumn
    Friend WithEvents colJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colHarga As DataGridViewTextBoxColumn
    Friend WithEvents colDiskon As DataGridViewTextBoxColumn
    Friend WithEvents colSubtotal As DataGridViewTextBoxColumn

End Class
