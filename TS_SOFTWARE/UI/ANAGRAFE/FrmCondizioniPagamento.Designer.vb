<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCondizioniPagamento
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.tsClienti = New System.Windows.Forms.ToolStrip()
        Me.btnNuovo = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSalva = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnElimina = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbAnnulla = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.txtCodice = New System.Windows.Forms.TextBox()
        Me.txtDescrizione = New System.Windows.Forms.TextBox()
        Me.chkAttivo = New System.Windows.Forms.CheckBox()
        Me.dgvRate = New System.Windows.Forms.DataGridView()
        Me.btnAggiungiRata = New System.Windows.Forms.Button()
        Me.btnRimuoviRata = New System.Windows.Forms.Button()
        Me.tsClienti.SuspendLayout()
        CType(Me.dgvRate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuovo, Me.ToolStripSeparator1, Me.btnSalva, Me.ToolStripSeparator2, Me.btnElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(800, 27)
        Me.tsClienti.TabIndex = 2
        Me.tsClienti.Text = "ToolStrip1"
        '
        'btnNuovo
        '
        Me.btnNuovo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnNuovo.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.btnNuovo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(29, 24)
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'btnSalva
        '
        Me.btnSalva.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalva.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_salva_48__1_
        Me.btnSalva.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(29, 24)
        Me.btnSalva.Text = "Salva"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'btnElimina
        '
        Me.btnElimina.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnElimina.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_rimuovi_48
        Me.btnElimina.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(29, 24)
        Me.btnElimina.Text = "Elimina"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'tsbAnnulla
        '
        Me.tsbAnnulla.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbAnnulla.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_annulla_48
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
        Me.tsbEsci.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_uscita_40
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
        Me.tsbRicerca.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.tsbRicerca.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbRicerca.Name = "tsbRicerca"
        Me.tsbRicerca.Size = New System.Drawing.Size(29, 24)
        Me.tsbRicerca.Text = "Ricerca"
        '
        'txtCodice
        '
        Me.txtCodice.Location = New System.Drawing.Point(49, 81)
        Me.txtCodice.Name = "txtCodice"
        Me.txtCodice.Size = New System.Drawing.Size(83, 22)
        Me.txtCodice.TabIndex = 3
        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location = New System.Drawing.Point(158, 81)
        Me.txtDescrizione.Name = "txtDescrizione"
        Me.txtDescrizione.Size = New System.Drawing.Size(380, 22)
        Me.txtDescrizione.TabIndex = 4
        '
        'chkAttivo
        '
        Me.chkAttivo.AutoSize = True
        Me.chkAttivo.Checked = True
        Me.chkAttivo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAttivo.Location = New System.Drawing.Point(282, 63)
        Me.chkAttivo.Name = "chkAttivo"
        Me.chkAttivo.Size = New System.Drawing.Size(97, 20)
        Me.chkAttivo.TabIndex = 5
        Me.chkAttivo.Text = "CheckBox1"
        Me.chkAttivo.UseVisualStyleBackColor = True
        '
        'dgvRate
        '
        Me.dgvRate.AllowUserToAddRows = False
        Me.dgvRate.AllowUserToDeleteRows = False
        Me.dgvRate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRate.Location = New System.Drawing.Point(57, 141)
        Me.dgvRate.MultiSelect = False
        Me.dgvRate.Name = "dgvRate"
        Me.dgvRate.RowHeadersWidth = 51
        Me.dgvRate.RowTemplate.Height = 24
        Me.dgvRate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRate.Size = New System.Drawing.Size(613, 196)
        Me.dgvRate.TabIndex = 6
        '
        'btnAggiungiRata
        '
        Me.btnAggiungiRata.Location = New System.Drawing.Point(707, 142)
        Me.btnAggiungiRata.Name = "btnAggiungiRata"
        Me.btnAggiungiRata.Size = New System.Drawing.Size(63, 32)
        Me.btnAggiungiRata.TabIndex = 7
        Me.btnAggiungiRata.Text = "+ Rata"
        Me.btnAggiungiRata.UseVisualStyleBackColor = True
        '
        'btnRimuoviRata
        '
        Me.btnRimuoviRata.Location = New System.Drawing.Point(707, 180)
        Me.btnRimuoviRata.Name = "btnRimuoviRata"
        Me.btnRimuoviRata.Size = New System.Drawing.Size(63, 32)
        Me.btnRimuoviRata.TabIndex = 8
        Me.btnRimuoviRata.Text = "- Rata"
        Me.btnRimuoviRata.UseVisualStyleBackColor = True
        '
        'FrmCondizioniPagamento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnRimuoviRata)
        Me.Controls.Add(Me.btnAggiungiRata)
        Me.Controls.Add(Me.dgvRate)
        Me.Controls.Add(Me.chkAttivo)
        Me.Controls.Add(Me.txtDescrizione)
        Me.Controls.Add(Me.txtCodice)
        Me.Controls.Add(Me.tsClienti)
        Me.Name = "FrmCondizioniPagamento"
        Me.Text = "FrmCondizioniPagamento"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        CType(Me.dgvRate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsClienti As ToolStrip
    Friend WithEvents btnNuovo As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnSalva As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbAnnulla As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents txtCodice As TextBox
    Friend WithEvents txtDescrizione As TextBox
    Friend WithEvents chkAttivo As CheckBox
    Friend WithEvents dgvRate As DataGridView
    Friend WithEvents btnAggiungiRata As Button
    Friend WithEvents btnRimuoviRata As Button
End Class
