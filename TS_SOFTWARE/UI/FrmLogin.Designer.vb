<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLogin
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.pin = New System.Windows.Forms.Label()
        Me.txtPin = New System.Windows.Forms.TextBox()
        Me.btnAccedi = New System.Windows.Forms.Button()
        Me.lblEsito = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(58, 53)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "UTENTE:"
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(130, 47)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(133, 22)
        Me.txtUsername.TabIndex = 1
        '
        'pin
        '
        Me.pin.AutoSize = True
        Me.pin.Location = New System.Drawing.Point(92, 78)
        Me.pin.Name = "pin"
        Me.pin.Size = New System.Drawing.Size(32, 16)
        Me.pin.TabIndex = 2
        Me.pin.Text = "PIN:"
        '
        'txtPin
        '
        Me.txtPin.Location = New System.Drawing.Point(130, 75)
        Me.txtPin.Name = "txtPin"
        Me.txtPin.Size = New System.Drawing.Size(133, 22)
        Me.txtPin.TabIndex = 3
        Me.txtPin.UseSystemPasswordChar = True
        '
        'btnAccedi
        '
        Me.btnAccedi.Location = New System.Drawing.Point(288, 53)
        Me.btnAccedi.Name = "btnAccedi"
        Me.btnAccedi.Size = New System.Drawing.Size(98, 42)
        Me.btnAccedi.TabIndex = 4
        Me.btnAccedi.Text = "Accedi"
        Me.btnAccedi.UseVisualStyleBackColor = True
        '
        'lblEsito
        '
        Me.lblEsito.AutoSize = True
        Me.lblEsito.ForeColor = System.Drawing.Color.Red
        Me.lblEsito.Location = New System.Drawing.Point(127, 113)
        Me.lblEsito.Name = "lblEsito"
        Me.lblEsito.Size = New System.Drawing.Size(0, 16)
        Me.lblEsito.TabIndex = 5
        '
        'FrmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(479, 188)
        Me.Controls.Add(Me.lblEsito)
        Me.Controls.Add(Me.btnAccedi)
        Me.Controls.Add(Me.txtPin)
        Me.Controls.Add(Me.pin)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "TS - Login"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents pin As Label
    Friend WithEvents txtPin As TextBox
    Friend WithEvents btnAccedi As Button
    Friend WithEvents lblEsito As Label
End Class
