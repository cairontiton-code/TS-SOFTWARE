<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMateriePrime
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMateriePrime))
        Me.tsAzioni = New System.Windows.Forms.ToolStrip()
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
        Me.tsbCerca = New System.Windows.Forms.ToolStripButton()
        Me.chkAttivo = New System.Windows.Forms.CheckBox()
        Me.scMain = New System.Windows.Forms.SplitContainer()
        Me.pnlCercaMP = New System.Windows.Forms.Panel()
        Me.lblCercaMP = New System.Windows.Forms.Label()
        Me.txtCercaMP = New System.Windows.Forms.TextBox()
        Me.dgvMateriePrime = New System.Windows.Forms.DataGridView()
        Me.colCodice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDescrizione = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tsAzioni.SuspendLayout()
        CType(Me.scMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.scMain.Panel1.SuspendLayout()
        Me.scMain.SuspendLayout()
        Me.pnlCercaMP.SuspendLayout()
        CType(Me.dgvMateriePrime, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsAzioni
        '
        Me.tsAzioni.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsAzioni.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuovo, Me.ToolStripSeparator1, Me.btnSalva, Me.ToolStripSeparator2, Me.btnElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbCerca})
        Me.tsAzioni.Location = New System.Drawing.Point(0, 0)
        Me.tsAzioni.Name = "tsAzioni"
        Me.tsAzioni.Size = New System.Drawing.Size(921, 31)
        Me.tsAzioni.TabIndex = 1
        Me.tsAzioni.Text = "ToolStrip1"
        '
        'btnNuovo
        '
        Me.btnNuovo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnNuovo.Image = CType(resources.GetObject("btnNuovo.Image"), System.Drawing.Image)
        Me.btnNuovo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(29, 28)
        Me.btnNuovo.Text = "Nuovo"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'btnSalva
        '
        Me.btnSalva.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalva.Image = CType(resources.GetObject("btnSalva.Image"), System.Drawing.Image)
        Me.btnSalva.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(29, 28)
        Me.btnSalva.Text = "Salva"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'btnElimina
        '
        Me.btnElimina.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnElimina.Image = CType(resources.GetObject("btnElimina.Image"), System.Drawing.Image)
        Me.btnElimina.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(29, 28)
        Me.btnElimina.Text = "Elimina"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 31)
        '
        'tsbAnnulla
        '
        Me.tsbAnnulla.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbAnnulla.Image = CType(resources.GetObject("tsbAnnulla.Image"), System.Drawing.Image)
        Me.tsbAnnulla.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbAnnulla.Name = "tsbAnnulla"
        Me.tsbAnnulla.Size = New System.Drawing.Size(29, 28)
        Me.tsbAnnulla.Text = "Annulla"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 31)
        '
        'tsbEsci
        '
        Me.tsbEsci.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbEsci.Image = CType(resources.GetObject("tsbEsci.Image"), System.Drawing.Image)
        Me.tsbEsci.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbEsci.Name = "tsbEsci"
        Me.tsbEsci.Size = New System.Drawing.Size(29, 28)
        Me.tsbEsci.Text = "Esci"
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 31)
        '
        'tsbCerca
        '
        Me.tsbCerca.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbCerca.Image = CType(resources.GetObject("tsbCerca.Image"), System.Drawing.Image)
        Me.tsbCerca.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbCerca.Name = "tsbCerca"
        Me.tsbCerca.Size = New System.Drawing.Size(29, 28)
        Me.tsbCerca.Text = "Ricerca"
        '
        'chkAttivo
        '
        Me.chkAttivo.AutoSize = True
        Me.chkAttivo.Location = New System.Drawing.Point(847, 11)
        Me.chkAttivo.Name = "chkAttivo"
        Me.chkAttivo.Size = New System.Drawing.Size(62, 20)
        Me.chkAttivo.TabIndex = 2
        Me.chkAttivo.Text = "Attivo"
        Me.chkAttivo.UseVisualStyleBackColor = True
        '
        'scMain
        '
        Me.scMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.scMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.scMain.Location = New System.Drawing.Point(0, 31)
        Me.scMain.Name = "scMain"
        '
        'scMain.Panel1
        '
        Me.scMain.Panel1.Controls.Add(Me.dgvMateriePrime)
        Me.scMain.Panel1.Controls.Add(Me.pnlCercaMP)
        Me.scMain.Size = New System.Drawing.Size(921, 584)
        Me.scMain.SplitterDistance = 360
        Me.scMain.TabIndex = 3
        '
        'pnlCercaMP
        '
        Me.pnlCercaMP.Controls.Add(Me.txtCercaMP)
        Me.pnlCercaMP.Controls.Add(Me.lblCercaMP)
        Me.pnlCercaMP.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCercaMP.Location = New System.Drawing.Point(0, 0)
        Me.pnlCercaMP.Name = "pnlCercaMP"
        Me.pnlCercaMP.Size = New System.Drawing.Size(360, 36)
        Me.pnlCercaMP.TabIndex = 0
        '
        'lblCercaMP
        '
        Me.lblCercaMP.AutoSize = True
        Me.lblCercaMP.Location = New System.Drawing.Point(10, 10)
        Me.lblCercaMP.Name = "lblCercaMP"
        Me.lblCercaMP.Size = New System.Drawing.Size(46, 16)
        Me.lblCercaMP.TabIndex = 0
        Me.lblCercaMP.Text = "Cerca:"
        '
        'txtCercaMP
        '
        Me.txtCercaMP.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCercaMP.Location = New System.Drawing.Point(62, 7)
        Me.txtCercaMP.Name = "txtCercaMP"
        Me.txtCercaMP.Size = New System.Drawing.Size(295, 22)
        Me.txtCercaMP.TabIndex = 1
        '
        'dgvMateriePrime
        '
        Me.dgvMateriePrime.AllowUserToAddRows = False
        Me.dgvMateriePrime.AllowUserToDeleteRows = False
        Me.dgvMateriePrime.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMateriePrime.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMateriePrime.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colCodice, Me.colDescrizione})
        Me.dgvMateriePrime.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvMateriePrime.Location = New System.Drawing.Point(0, 36)
        Me.dgvMateriePrime.MultiSelect = False
        Me.dgvMateriePrime.Name = "dgvMateriePrime"
        Me.dgvMateriePrime.ReadOnly = True
        Me.dgvMateriePrime.RowHeadersVisible = False
        Me.dgvMateriePrime.RowHeadersWidth = 51
        Me.dgvMateriePrime.RowTemplate.Height = 24
        Me.dgvMateriePrime.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMateriePrime.Size = New System.Drawing.Size(360, 548)
        Me.dgvMateriePrime.TabIndex = 1
        '
        'colCodice
        '
        Me.colCodice.FillWeight = 30.0!
        Me.colCodice.HeaderText = "Codice"
        Me.colCodice.MinimumWidth = 6
        Me.colCodice.Name = "colCodice"
        Me.colCodice.ReadOnly = True
        '
        'colDescrizione
        '
        Me.colDescrizione.HeaderText = "Descrizione"
        Me.colDescrizione.MinimumWidth = 6
        Me.colDescrizione.Name = "colDescrizione"
        Me.colDescrizione.ReadOnly = True
        '
        'FrmMateriePrime
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(921, 615)
        Me.Controls.Add(Me.scMain)
        Me.Controls.Add(Me.chkAttivo)
        Me.Controls.Add(Me.tsAzioni)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMateriePrime"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Anagrafe Materie Prime"
        Me.tsAzioni.ResumeLayout(False)
        Me.tsAzioni.PerformLayout()
        Me.scMain.Panel1.ResumeLayout(False)
        CType(Me.scMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.scMain.ResumeLayout(False)
        Me.pnlCercaMP.ResumeLayout(False)
        Me.pnlCercaMP.PerformLayout()
        CType(Me.dgvMateriePrime, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsAzioni As ToolStrip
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
    Friend WithEvents tsbCerca As ToolStripButton
    Friend WithEvents chkAttivo As CheckBox
    Friend WithEvents scMain As SplitContainer
    Friend WithEvents pnlCercaMP As Panel
    Friend WithEvents dgvMateriePrime As DataGridView
    Friend WithEvents txtCercaMP As TextBox
    Friend WithEvents lblCercaMP As Label

    Private Sub dgvMateriePrime_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMateriePrime.CellContentClick

    End Sub

    Friend WithEvents colCodice As DataGridViewTextBoxColumn
    Friend WithEvents colDescrizione As DataGridViewTextBoxColumn
End Class
