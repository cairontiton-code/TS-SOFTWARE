<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGruppiProfili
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGruppiProfili))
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
        Me.twGruppi = New System.Windows.Forms.TreeView()
        Me.gbDettaglio = New System.Windows.Forms.GroupBox()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovoFiglio = New System.Windows.Forms.Button()
        Me.btnNuovoPadre = New System.Windows.Forms.Button()
        Me.chkAttivo = New System.Windows.Forms.CheckBox()
        Me.cmbTipoNodo = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNomeGruppo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCodiceStampa = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tsClienti.SuspendLayout()
        Me.gbDettaglio.SuspendLayout()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbNuovo, Me.ToolStripSeparator1, Me.tsbSalva, Me.ToolStripSeparator2, Me.tsbElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(813, 27)
        Me.tsClienti.TabIndex = 2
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
        'twGruppi
        '
        Me.twGruppi.Location = New System.Drawing.Point(0, 34)
        Me.twGruppi.Name = "twGruppi"
        Me.twGruppi.Size = New System.Drawing.Size(300, 500)
        Me.twGruppi.TabIndex = 3
        '
        'gbDettaglio
        '
        Me.gbDettaglio.Controls.Add(Me.Label3)
        Me.gbDettaglio.Controls.Add(Me.txtCodiceStampa)
        Me.gbDettaglio.Controls.Add(Me.btnElimina)
        Me.gbDettaglio.Controls.Add(Me.btnSalva)
        Me.gbDettaglio.Controls.Add(Me.btnNuovoFiglio)
        Me.gbDettaglio.Controls.Add(Me.btnNuovoPadre)
        Me.gbDettaglio.Controls.Add(Me.chkAttivo)
        Me.gbDettaglio.Controls.Add(Me.cmbTipoNodo)
        Me.gbDettaglio.Controls.Add(Me.Label2)
        Me.gbDettaglio.Controls.Add(Me.txtNomeGruppo)
        Me.gbDettaglio.Controls.Add(Me.Label1)
        Me.gbDettaglio.Location = New System.Drawing.Point(306, 34)
        Me.gbDettaglio.Name = "gbDettaglio"
        Me.gbDettaglio.Size = New System.Drawing.Size(495, 432)
        Me.gbDettaglio.TabIndex = 4
        Me.gbDettaglio.TabStop = False
        Me.gbDettaglio.Text = "Dettaglio Gruppo"
        '
        'btnElimina
        '
        Me.btnElimina.Location = New System.Drawing.Point(369, 198)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(114, 36)
        Me.btnElimina.TabIndex = 8
        Me.btnElimina.Text = "🗑 Disattiva"
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Location = New System.Drawing.Point(249, 198)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(114, 36)
        Me.btnSalva.TabIndex = 7
        Me.btnSalva.Text = "💾 Salva"
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovoFiglio
        '
        Me.btnNuovoFiglio.Location = New System.Drawing.Point(129, 198)
        Me.btnNuovoFiglio.Name = "btnNuovoFiglio"
        Me.btnNuovoFiglio.Size = New System.Drawing.Size(114, 36)
        Me.btnNuovoFiglio.TabIndex = 6
        Me.btnNuovoFiglio.Text = "+ Nuovo Figlio"
        Me.btnNuovoFiglio.UseVisualStyleBackColor = True
        '
        'btnNuovoPadre
        '
        Me.btnNuovoPadre.Location = New System.Drawing.Point(9, 198)
        Me.btnNuovoPadre.Name = "btnNuovoPadre"
        Me.btnNuovoPadre.Size = New System.Drawing.Size(114, 36)
        Me.btnNuovoPadre.TabIndex = 5
        Me.btnNuovoPadre.Text = "+ Nuovo Padre"
        Me.btnNuovoPadre.UseVisualStyleBackColor = True
        '
        'chkAttivo
        '
        Me.chkAttivo.AutoSize = True
        Me.chkAttivo.Location = New System.Drawing.Point(9, 172)
        Me.chkAttivo.Name = "chkAttivo"
        Me.chkAttivo.Size = New System.Drawing.Size(109, 20)
        Me.chkAttivo.TabIndex = 4
        Me.chkAttivo.Text = "Gruppo attivo"
        Me.chkAttivo.UseVisualStyleBackColor = True
        '
        'cmbTipoNodo
        '
        Me.cmbTipoNodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoNodo.FormattingEnabled = True
        Me.cmbTipoNodo.Items.AddRange(New Object() {"MATERIALE", "", "", "MARCA", "", "", "SERIE", "", "", "FAMIGLIA"})
        Me.cmbTipoNodo.Location = New System.Drawing.Point(9, 95)
        Me.cmbTipoNodo.Name = "cmbTipoNodo"
        Me.cmbTipoNodo.Size = New System.Drawing.Size(449, 24)
        Me.cmbTipoNodo.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 76)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Tipo:"
        '
        'txtNomeGruppo
        '
        Me.txtNomeGruppo.Location = New System.Drawing.Point(9, 51)
        Me.txtNomeGruppo.Name = "txtNomeGruppo"
        Me.txtNomeGruppo.Size = New System.Drawing.Size(449, 22)
        Me.txtNomeGruppo.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nome Gruppo:"
        '
        'txtCodiceStampa
        '
        Me.txtCodiceStampa.Location = New System.Drawing.Point(138, 135)
        Me.txtCodiceStampa.Name = "txtCodiceStampa"
        Me.txtCodiceStampa.Size = New System.Drawing.Size(147, 22)
        Me.txtCodiceStampa.TabIndex = 9
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 141)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 16)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "Codice per Stampa:"
        '
        'FrmGruppiProfili
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(813, 544)
        Me.Controls.Add(Me.gbDettaglio)
        Me.Controls.Add(Me.twGruppi)
        Me.Controls.Add(Me.tsClienti)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGruppiProfili"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Gestione Gruppi Profili"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        Me.gbDettaglio.ResumeLayout(False)
        Me.gbDettaglio.PerformLayout()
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
    Friend WithEvents twGruppi As TreeView
    Friend WithEvents gbDettaglio As GroupBox
    Friend WithEvents cmbTipoNodo As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNomeGruppo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents chkAttivo As CheckBox
    Friend WithEvents btnNuovoFiglio As Button
    Friend WithEvents btnNuovoPadre As Button
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCodiceStampa As TextBox
End Class
