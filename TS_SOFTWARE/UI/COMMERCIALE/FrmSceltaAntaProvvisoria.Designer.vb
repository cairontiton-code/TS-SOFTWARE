<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSceltaAntaProvvisoria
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
        Me.cmbNumeroAnte = New System.Windows.Forms.ComboBox()
        Me.cmbApertura = New System.Windows.Forms.ComboBox()
        Me.cmbTipoElemento = New System.Windows.Forms.ComboBox()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        Me.cmbMano = New System.Windows.Forms.ComboBox()
        Me.cmbFerramentaMarchio = New System.Windows.Forms.ComboBox()
        Me.cmbManiglia = New System.Windows.Forms.ComboBox()
        Me.cmbSchemaFerramenta = New System.Windows.Forms.ComboBox()
        Me.cmbFerramentaModello = New System.Windows.Forms.ComboBox()
        Me.cmbColoreManiglia = New System.Windows.Forms.ComboBox()
        Me.cmbProfiloScambioBattuta = New System.Windows.Forms.ComboBox()
        Me.cmbAntaPrincipale = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'cmbNumeroAnte
        '
        Me.cmbNumeroAnte.FormattingEnabled = True
        Me.cmbNumeroAnte.Items.AddRange(New Object() {"1", "2", "3"})
        Me.cmbNumeroAnte.Location = New System.Drawing.Point(38, 82)
        Me.cmbNumeroAnte.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbNumeroAnte.Name = "cmbNumeroAnte"
        Me.cmbNumeroAnte.Size = New System.Drawing.Size(92, 21)
        Me.cmbNumeroAnte.TabIndex = 0
        '
        'cmbApertura
        '
        Me.cmbApertura.FormattingEnabled = True
        Me.cmbApertura.Items.AddRange(New Object() {"BATTENTE", "", "", "DK", "", "", "VASISTAS", "", "", "SCORREVOLE"})
        Me.cmbApertura.Location = New System.Drawing.Point(142, 82)
        Me.cmbApertura.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbApertura.Name = "cmbApertura"
        Me.cmbApertura.Size = New System.Drawing.Size(92, 21)
        Me.cmbApertura.TabIndex = 1
        '
        'cmbTipoElemento
        '
        Me.cmbTipoElemento.FormattingEnabled = True
        Me.cmbTipoElemento.Items.AddRange(New Object() {"FINESTRA", "PORTA_FINESTRA", "", "", "PORTONCINO"})
        Me.cmbTipoElemento.Location = New System.Drawing.Point(245, 82)
        Me.cmbTipoElemento.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbTipoElemento.Name = "cmbTipoElemento"
        Me.cmbTipoElemento.Size = New System.Drawing.Size(92, 21)
        Me.cmbTipoElemento.TabIndex = 2
        '
        'btnOK
        '
        Me.btnOK.Location = New System.Drawing.Point(378, 87)
        Me.btnOK.Margin = New System.Windows.Forms.Padding(2)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(56, 19)
        Me.btnOK.TabIndex = 3
        Me.btnOK.Text = "ok"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Location = New System.Drawing.Point(439, 87)
        Me.btnAnnulla.Margin = New System.Windows.Forms.Padding(2)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(56, 19)
        Me.btnAnnulla.TabIndex = 4
        Me.btnAnnulla.Text = "anulla"
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'cmbMano
        '
        Me.cmbMano.FormattingEnabled = True
        Me.cmbMano.Items.AddRange(New Object() {"1", "2", "3"})
        Me.cmbMano.Location = New System.Drawing.Point(38, 45)
        Me.cmbMano.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbMano.Name = "cmbMano"
        Me.cmbMano.Size = New System.Drawing.Size(92, 21)
        Me.cmbMano.TabIndex = 5
        '
        'cmbFerramentaMarchio
        '
        Me.cmbFerramentaMarchio.FormattingEnabled = True
        Me.cmbFerramentaMarchio.Items.AddRange(New Object() {"1", "2", "3"})
        Me.cmbFerramentaMarchio.Location = New System.Drawing.Point(151, 154)
        Me.cmbFerramentaMarchio.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbFerramentaMarchio.Name = "cmbFerramentaMarchio"
        Me.cmbFerramentaMarchio.Size = New System.Drawing.Size(92, 21)
        Me.cmbFerramentaMarchio.TabIndex = 9
        '
        'cmbManiglia
        '
        Me.cmbManiglia.FormattingEnabled = True
        Me.cmbManiglia.Items.AddRange(New Object() {"FINESTRA", "PORTA_FINESTRA", "", "", "PORTONCINO"})
        Me.cmbManiglia.Location = New System.Drawing.Point(358, 191)
        Me.cmbManiglia.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbManiglia.Name = "cmbManiglia"
        Me.cmbManiglia.Size = New System.Drawing.Size(92, 21)
        Me.cmbManiglia.TabIndex = 8
        '
        'cmbSchemaFerramenta
        '
        Me.cmbSchemaFerramenta.FormattingEnabled = True
        Me.cmbSchemaFerramenta.Items.AddRange(New Object() {"BATTENTE", "", "", "DK", "", "", "VASISTAS", "", "", "SCORREVOLE"})
        Me.cmbSchemaFerramenta.Location = New System.Drawing.Point(255, 191)
        Me.cmbSchemaFerramenta.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbSchemaFerramenta.Name = "cmbSchemaFerramenta"
        Me.cmbSchemaFerramenta.Size = New System.Drawing.Size(92, 21)
        Me.cmbSchemaFerramenta.TabIndex = 7
        '
        'cmbFerramentaModello
        '
        Me.cmbFerramentaModello.FormattingEnabled = True
        Me.cmbFerramentaModello.Items.AddRange(New Object() {"1", "2", "3"})
        Me.cmbFerramentaModello.Location = New System.Drawing.Point(151, 191)
        Me.cmbFerramentaModello.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbFerramentaModello.Name = "cmbFerramentaModello"
        Me.cmbFerramentaModello.Size = New System.Drawing.Size(92, 21)
        Me.cmbFerramentaModello.TabIndex = 6
        '
        'cmbColoreManiglia
        '
        Me.cmbColoreManiglia.FormattingEnabled = True
        Me.cmbColoreManiglia.Items.AddRange(New Object() {"FINESTRA", "PORTA_FINESTRA", "", "", "PORTONCINO"})
        Me.cmbColoreManiglia.Location = New System.Drawing.Point(358, 236)
        Me.cmbColoreManiglia.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbColoreManiglia.Name = "cmbColoreManiglia"
        Me.cmbColoreManiglia.Size = New System.Drawing.Size(92, 21)
        Me.cmbColoreManiglia.TabIndex = 10
        '
        'cmbProfiloScambioBattuta
        '
        Me.cmbProfiloScambioBattuta.FormattingEnabled = True
        Me.cmbProfiloScambioBattuta.Items.AddRange(New Object() {"FINESTRA", "PORTA_FINESTRA", "", "", "PORTONCINO"})
        Me.cmbProfiloScambioBattuta.Location = New System.Drawing.Point(358, 281)
        Me.cmbProfiloScambioBattuta.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbProfiloScambioBattuta.Name = "cmbProfiloScambioBattuta"
        Me.cmbProfiloScambioBattuta.Size = New System.Drawing.Size(92, 21)
        Me.cmbProfiloScambioBattuta.TabIndex = 11
        '
        'cmbAntaPrincipale
        '
        Me.cmbAntaPrincipale.FormattingEnabled = True
        Me.cmbAntaPrincipale.Items.AddRange(New Object() {"1", "2", "3"})
        Me.cmbAntaPrincipale.Location = New System.Drawing.Point(142, 107)
        Me.cmbAntaPrincipale.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbAntaPrincipale.Name = "cmbAntaPrincipale"
        Me.cmbAntaPrincipale.Size = New System.Drawing.Size(92, 21)
        Me.cmbAntaPrincipale.TabIndex = 12
        '
        'FrmSceltaAntaProvvisoria
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 366)
        Me.Controls.Add(Me.cmbAntaPrincipale)
        Me.Controls.Add(Me.cmbProfiloScambioBattuta)
        Me.Controls.Add(Me.cmbColoreManiglia)
        Me.Controls.Add(Me.cmbFerramentaMarchio)
        Me.Controls.Add(Me.cmbManiglia)
        Me.Controls.Add(Me.cmbSchemaFerramenta)
        Me.Controls.Add(Me.cmbFerramentaModello)
        Me.Controls.Add(Me.cmbMano)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.cmbTipoElemento)
        Me.Controls.Add(Me.cmbApertura)
        Me.Controls.Add(Me.cmbNumeroAnte)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FrmSceltaAntaProvvisoria"
        Me.Text = "FrmSceltaAntaProvvisoria"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cmbNumeroAnte As ComboBox
    Friend WithEvents cmbApertura As ComboBox
    Friend WithEvents cmbTipoElemento As ComboBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnAnnulla As Button
    Friend WithEvents cmbMano As ComboBox
    Friend WithEvents cmbFerramentaMarchio As ComboBox
    Friend WithEvents cmbManiglia As ComboBox
    Friend WithEvents cmbSchemaFerramenta As ComboBox
    Friend WithEvents cmbFerramentaModello As ComboBox
    Friend WithEvents cmbColoreManiglia As ComboBox
    Friend WithEvents cmbProfiloScambioBattuta As ComboBox
    Friend WithEvents cmbAntaPrincipale As ComboBox
End Class
