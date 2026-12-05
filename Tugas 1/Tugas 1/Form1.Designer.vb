<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        PicImage = New PictureBox()
        lblRole = New Label()
        lblNama = New Label()
        lblNIM = New Label()
        CmbRole = New ComboBox()
        txtNama = New TextBox()
        txtNIM = New TextBox()
        btnLogin = New Button()
        CType(PicImage, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PicImage
        ' 
        PicImage.Location = New Point(206, 67)
        PicImage.Name = "PicImage"
        PicImage.Size = New Size(184, 111)
        PicImage.TabIndex = 0
        PicImage.TabStop = False
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(60, 253)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(58, 20)
        lblRole.TabIndex = 1
        lblRole.Text = "Role    :"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(60, 304)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(56, 20)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama :"
        ' 
        ' lblNIM
        ' 
        lblNIM.AutoSize = True
        lblNIM.Location = New Point(60, 354)
        lblNIM.Name = "lblNIM"
        lblNIM.Size = New Size(56, 20)
        lblNIM.TabIndex = 3
        lblNIM.Text = "NIM    :"
        ' 
        ' CmbRole
        ' 
        CmbRole.FormattingEnabled = True
        CmbRole.Location = New Point(132, 253)
        CmbRole.Name = "CmbRole"
        CmbRole.Size = New Size(151, 28)
        CmbRole.TabIndex = 4
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(130, 297)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(153, 27)
        txtNama.TabIndex = 5
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(132, 347)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(151, 27)
        txtNIM.TabIndex = 6
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(243, 407)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(94, 29)
        btnLogin.TabIndex = 7
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' FormLogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(577, 519)
        Controls.Add(btnLogin)
        Controls.Add(txtNIM)
        Controls.Add(txtNama)
        Controls.Add(CmbRole)
        Controls.Add(lblNIM)
        Controls.Add(lblNama)
        Controls.Add(lblRole)
        Controls.Add(PicImage)
        Name = "FormLogin"
        Text = "Login"
        CType(PicImage, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PicImage As PictureBox
    Friend WithEvents lblRole As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblNIM As Label
    Friend WithEvents CmbRole As ComboBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents btnLogin As Button

End Class
