<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTagliaZeta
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
        Me.cmbTaglioMM = New System.Windows.Forms.ComboBox()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'cmbTaglioMM
        '
        Me.cmbTaglioMM.FormattingEnabled = True
        Me.cmbTaglioMM.Location = New System.Drawing.Point(82, 41)
        Me.cmbTaglioMM.Name = "cmbTaglioMM"
        Me.cmbTaglioMM.Size = New System.Drawing.Size(121, 24)
        Me.cmbTaglioMM.TabIndex = 0
        '
        'btnOK
        '
        Me.btnOK.Location = New System.Drawing.Point(90, 104)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(77, 44)
        Me.btnOK.TabIndex = 1
        Me.btnOK.Text = "taglia"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Location = New System.Drawing.Point(201, 104)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(77, 44)
        Me.btnAnnulla.TabIndex = 2
        Me.btnAnnulla.Text = "cancela"
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'FrmTagliaZeta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(391, 186)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.cmbTaglioMM)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmTagliaZeta"
        Me.Text = "FrmTagliaZeta"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cmbTaglioMM As ComboBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnAnnulla As Button
End Class
