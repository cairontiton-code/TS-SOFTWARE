<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProfili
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProfili))
        Me.tsClienti = New System.Windows.Forms.ToolStrip()
        Me.tsbNuovo = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbSalva = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbElimina = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbAnnulla = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.tsClienti.SuspendLayout()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbNuovo, Me.ToolStripSeparator1, Me.tsbSalva, Me.ToolStripSeparator2, Me.tsbElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(966, 27)
        Me.tsClienti.TabIndex = 1
        Me.tsClienti.Text = "ToolStrip1"
        '
        'tsbNuovo
        '
        Me.tsbNuovo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbNuovo.Image = CType(resources.GetObject("tsbNuovo.Image"), System.Drawing.Image)
        Me.tsbNuovo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbNuovo.Name = "tsbNuovo"
        Me.tsbNuovo.Size = New System.Drawing.Size(29, 24)
        Me.tsbNuovo.Text = "Nuovo"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'tsbSalva
        '
        Me.tsbSalva.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbSalva.Image = CType(resources.GetObject("tsbSalva.Image"), System.Drawing.Image)
        Me.tsbSalva.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbSalva.Name = "tsbSalva"
        Me.tsbSalva.Size = New System.Drawing.Size(29, 24)
        Me.tsbSalva.Text = "Salva"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'tsbElimina
        '
        Me.tsbElimina.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbElimina.Image = CType(resources.GetObject("tsbElimina.Image"), System.Drawing.Image)
        Me.tsbElimina.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbElimina.Name = "tsbElimina"
        Me.tsbElimina.Size = New System.Drawing.Size(29, 24)
        Me.tsbElimina.Text = "Elimina"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'tsbAnnulla
        '
        Me.tsbAnnulla.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbAnnulla.Image = CType(resources.GetObject("tsbAnnulla.Image"), System.Drawing.Image)
        Me.tsbAnnulla.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbAnnulla.Name = "tsbAnnulla"
        Me.tsbAnnulla.Size = New System.Drawing.Size(29, 24)
        Me.tsbAnnulla.Text = "Annulla"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'tsbEsci
        '
        Me.tsbEsci.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbEsci.Image = CType(resources.GetObject("tsbEsci.Image"), System.Drawing.Image)
        Me.tsbEsci.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbEsci.Name = "tsbEsci"
        Me.tsbEsci.Size = New System.Drawing.Size(29, 24)
        Me.tsbEsci.Text = "Esci"
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 27)
        '
        'tsbRicerca
        '
        Me.tsbRicerca.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbRicerca.Image = CType(resources.GetObject("tsbRicerca.Image"), System.Drawing.Image)
        Me.tsbRicerca.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbRicerca.Name = "tsbRicerca"
        Me.tsbRicerca.Size = New System.Drawing.Size(29, 24)
        Me.tsbRicerca.Text = "Ricerca"
        '
        'FrmProfili
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(966, 718)
        Me.Controls.Add(Me.tsClienti)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProfili"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Profili"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsClienti As ToolStrip
    Friend WithEvents tsbNuovo As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsbSalva As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents tsbElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbAnnulla As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
End Class
