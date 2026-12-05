<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        lblJudul = New Label()
        pnlTimer = New Panel()
        lblSisa = New Label()
        Label1 = New Label()
        pnlTimer.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(12, 9)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(308, 46)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Asisten Presentasi"
        ' 
        ' pnlTimer
        ' 
        pnlTimer.BackColor = Color.Black
        pnlTimer.Controls.Add(Label1)
        pnlTimer.Controls.Add(lblSisa)
        pnlTimer.Location = New Point(12, 72)
        pnlTimer.Name = "pnlTimer"
        pnlTimer.Size = New Size(589, 201)
        pnlTimer.TabIndex = 1
        ' 
        ' lblSisa
        ' 
        lblSisa.AutoSize = True
        lblSisa.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblSisa.ForeColor = SystemColors.ControlLight
        lblSisa.Location = New Point(252, 67)
        lblSisa.Name = "lblSisa"
        lblSisa.Size = New Size(94, 41)
        lblSisa.TabIndex = 0
        lblSisa.Text = "00:00"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Silver
        Label1.Location = New Point(262, 14)
        Label1.Name = "Label1"
        Label1.Size = New Size(63, 25)
        Label1.TabIndex = 1
        Label1.Text = "Label1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(613, 493)
        Controls.Add(pnlTimer)
        Controls.Add(lblJudul)
        Name = "Form1"
        Text = "Form1"
        pnlTimer.ResumeLayout(False)
        pnlTimer.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents pnlTimer As Panel
    Friend WithEvents lblSisa As Label
    Friend WithEvents Label1 As Label

End Class
