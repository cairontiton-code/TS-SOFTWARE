<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDxfSemplice
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnApriDxf = New System.Windows.Forms.Button()
        Me.picDxf = New System.Windows.Forms.PictureBox()
        CType(Me.picDxf, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnApriDxf
        '
        Me.btnApriDxf.Location = New System.Drawing.Point(108, 47)
        Me.btnApriDxf.Name = "btnApriDxf"
        Me.btnApriDxf.Size = New System.Drawing.Size(148, 94)
        Me.btnApriDxf.TabIndex = 1
        Me.btnApriDxf.Text = "Button2"
        Me.btnApriDxf.UseVisualStyleBackColor = True
        '
        'picDxf
        '
        Me.picDxf.Location = New System.Drawing.Point(408, 79)
        Me.picDxf.Name = "picDxf"
        Me.picDxf.Size = New System.Drawing.Size(493, 447)
        Me.picDxf.TabIndex = 2
        Me.picDxf.TabStop = False
        '
        'FrmDxfSemplice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(968, 607)
        Me.Controls.Add(Me.picDxf)
        Me.Controls.Add(Me.btnApriDxf)
        Me.Name = "FrmDxfSemplice"
        Me.Text = "FrmDxfSemplice"
        CType(Me.picDxf, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnApriDxf As Button
    Friend WithEvents picDxf As PictureBox
End Class
