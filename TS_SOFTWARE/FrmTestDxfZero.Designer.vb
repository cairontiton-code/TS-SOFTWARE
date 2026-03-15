<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTestDxfZero
    Inherits System.Windows.Forms.Form

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pic = New System.Windows.Forms.PictureBox()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.btnApri = New System.Windows.Forms.Button()
        CType(Me.pic, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTop.SuspendLayout()
        Me.SuspendLayout()
        '
        'pic
        '
        Me.pic.BackColor = System.Drawing.Color.White
        Me.pic.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pic.Location = New System.Drawing.Point(0, 40)
        Me.pic.Name = "pic"
        Me.pic.Size = New System.Drawing.Size(1200, 760)
        Me.pic.TabIndex = 0
        Me.pic.TabStop = False
        '
        'pnlTop
        '
        Me.pnlTop.Controls.Add(Me.lblInfo)
        Me.pnlTop.Controls.Add(Me.btnApri)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(1200, 40)
        Me.pnlTop.TabIndex = 1
        '
        'lblInfo
        '
        Me.lblInfo.AutoSize = True
        Me.lblInfo.Location = New System.Drawing.Point(150, 12)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(37, 16)
        Me.lblInfo.TabIndex = 1
        Me.lblInfo.Text = "Info..."
        '
        'btnApri
        '
        Me.btnApri.Location = New System.Drawing.Point(12, 8)
        Me.btnApri.Name = "btnApri"
        Me.btnApri.Size = New System.Drawing.Size(120, 24)
        Me.btnApri.TabIndex = 0
        Me.btnApri.Text = "Apri DXF..."
        Me.btnApri.UseVisualStyleBackColor = True
        '
        'FrmTestDxfZero
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 800)
        Me.Controls.Add(Me.pic)
        Me.Controls.Add(Me.pnlTop)
        Me.Name = "FrmTestDxfZero"
        Me.Text = "FrmTestDxfZero - DXF Origin (0,0)"
        CType(Me.pic, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pic As PictureBox
    Friend WithEvents pnlTop As Panel
    Friend WithEvents btnApri As Button
    Friend WithEvents lblInfo As Label
End Class
