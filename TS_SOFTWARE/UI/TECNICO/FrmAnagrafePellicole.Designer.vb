<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAnagrafePellicole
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAnagrafePellicole))
        Me.tsPellicole = New System.Windows.Forms.ToolStrip()
        Me.btnNuovaPellicola = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSalvaPellicola = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbElimina = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbAnnulla = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.gbElenco = New System.Windows.Forms.GroupBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnImmaginePellicola = New System.Windows.Forms.Button()
        Me.txtCodice6cifre = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbFornitorePellicola = New System.Windows.Forms.ComboBox()
        Me.lblFornitore = New System.Windows.Forms.Label()
        Me.txtCodiceCatalogo = New System.Windows.Forms.TextBox()
        Me.picPellicola = New System.Windows.Forms.PictureBox()
        Me.dgFornitorePellicole = New System.Windows.Forms.DataGridView()
        Me.txtCercaPellicola = New System.Windows.Forms.TextBox()
        Me.chkAttivoPellicola = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCodiceCatalogo = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtFinituraPellicola = New System.Windows.Forms.TextBox()
        Me.txtNomePellicola = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtCercaChiUtilizza = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dgvChiUtilizza = New System.Windows.Forms.DataGridView()
        Me.gbAssociazione = New System.Windows.Forms.GroupBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.cmbGuarnizione = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbBaseCorpo = New System.Windows.Forms.ComboBox()
        Me.picColore = New System.Windows.Forms.PictureBox()
        Me.gbSistemi = New System.Windows.Forms.GroupBox()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.btnSalvaAssociazione = New System.Windows.Forms.Button()
        Me.clbSistemi = New System.Windows.Forms.CheckedListBox()
        Me.gbRivestimento = New System.Windows.Forms.GroupBox()
        Me.rdbSoloInt = New System.Windows.Forms.RadioButton()
        Me.rdbSoloEst = New System.Windows.Forms.RadioButton()
        Me.rdbIntEst = New System.Windows.Forms.RadioButton()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtDescrizioneMarca = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtCodiceProfiloNum = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtCodiceCommerciale = New System.Windows.Forms.TextBox()
        Me.cmbMarcaProfilo = New System.Windows.Forms.ComboBox()
        Me.chkAssociazioneValida = New System.Windows.Forms.CheckBox()
        Me.tsPellicole.SuspendLayout()
        Me.gbElenco.SuspendLayout()
        CType(Me.picPellicola, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgFornitorePellicole, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvChiUtilizza, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbAssociazione.SuspendLayout()
        CType(Me.picColore, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbSistemi.SuspendLayout()
        Me.gbRivestimento.SuspendLayout()
        Me.SuspendLayout()
        '
        'tsPellicole
        '
        Me.tsPellicole.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsPellicole.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuovaPellicola, Me.ToolStripSeparator1, Me.btnSalvaPellicola, Me.ToolStripSeparator2, Me.tsbElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsPellicole.Location = New System.Drawing.Point(0, 0)
        Me.tsPellicole.Name = "tsPellicole"
        Me.tsPellicole.Size = New System.Drawing.Size(1682, 31)
        Me.tsPellicole.TabIndex = 2
        Me.tsPellicole.Text = "ToolStrip1"
        '
        'btnNuovaPellicola
        '
        Me.btnNuovaPellicola.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnNuovaPellicola.Image = CType(resources.GetObject("btnNuovaPellicola.Image"), System.Drawing.Image)
        Me.btnNuovaPellicola.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNuovaPellicola.Name = "btnNuovaPellicola"
        Me.btnNuovaPellicola.Size = New System.Drawing.Size(29, 28)
        Me.btnNuovaPellicola.Text = "Nuovo"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'btnSalvaPellicola
        '
        Me.btnSalvaPellicola.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalvaPellicola.Image = CType(resources.GetObject("btnSalvaPellicola.Image"), System.Drawing.Image)
        Me.btnSalvaPellicola.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalvaPellicola.Name = "btnSalvaPellicola"
        Me.btnSalvaPellicola.Size = New System.Drawing.Size(29, 28)
        Me.btnSalvaPellicola.Text = "Salva"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 31)
        '
        'tsbElimina
        '
        Me.tsbElimina.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbElimina.Image = CType(resources.GetObject("tsbElimina.Image"), System.Drawing.Image)
        Me.tsbElimina.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbElimina.Name = "tsbElimina"
        Me.tsbElimina.Size = New System.Drawing.Size(29, 28)
        Me.tsbElimina.Text = "Elimina"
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
        'tsbRicerca
        '
        Me.tsbRicerca.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbRicerca.Image = CType(resources.GetObject("tsbRicerca.Image"), System.Drawing.Image)
        Me.tsbRicerca.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbRicerca.Name = "tsbRicerca"
        Me.tsbRicerca.Size = New System.Drawing.Size(29, 28)
        Me.tsbRicerca.Text = "Ricerca"
        '
        'gbElenco
        '
        Me.gbElenco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.gbElenco.Controls.Add(Me.Label10)
        Me.gbElenco.Controls.Add(Me.btnImmaginePellicola)
        Me.gbElenco.Controls.Add(Me.txtCodice6cifre)
        Me.gbElenco.Controls.Add(Me.Label2)
        Me.gbElenco.Controls.Add(Me.cmbFornitorePellicola)
        Me.gbElenco.Controls.Add(Me.lblFornitore)
        Me.gbElenco.Controls.Add(Me.txtCodiceCatalogo)
        Me.gbElenco.Controls.Add(Me.picPellicola)
        Me.gbElenco.Controls.Add(Me.dgFornitorePellicole)
        Me.gbElenco.Controls.Add(Me.txtCercaPellicola)
        Me.gbElenco.Controls.Add(Me.chkAttivoPellicola)
        Me.gbElenco.Controls.Add(Me.Label1)
        Me.gbElenco.Controls.Add(Me.lblCodiceCatalogo)
        Me.gbElenco.Controls.Add(Me.Label4)
        Me.gbElenco.Controls.Add(Me.txtFinituraPellicola)
        Me.gbElenco.Controls.Add(Me.txtNomePellicola)
        Me.gbElenco.Controls.Add(Me.Label3)
        Me.gbElenco.Location = New System.Drawing.Point(12, 30)
        Me.gbElenco.Name = "gbElenco"
        Me.gbElenco.Size = New System.Drawing.Size(791, 811)
        Me.gbElenco.TabIndex = 3
        Me.gbElenco.TabStop = False
        Me.gbElenco.Text = "Elenco colori"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(66, 195)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(53, 16)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Finitura:"
        '
        'btnImmaginePellicola
        '
        Me.btnImmaginePellicola.Location = New System.Drawing.Point(134, 185)
        Me.btnImmaginePellicola.Name = "btnImmaginePellicola"
        Me.btnImmaginePellicola.Size = New System.Drawing.Size(61, 37)
        Me.btnImmaginePellicola.TabIndex = 17
        Me.btnImmaginePellicola.Text = "Button1"
        Me.btnImmaginePellicola.UseVisualStyleBackColor = True
        '
        'txtCodice6cifre
        '
        Me.txtCodice6cifre.Location = New System.Drawing.Point(134, 97)
        Me.txtCodice6cifre.Name = "txtCodice6cifre"
        Me.txtCodice6cifre.Size = New System.Drawing.Size(264, 22)
        Me.txtCodice6cifre.TabIndex = 16
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(33, 97)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 16)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Codice Cifre::"
        '
        'cmbFornitorePellicola
        '
        Me.cmbFornitorePellicola.FormattingEnabled = True
        Me.cmbFornitorePellicola.Location = New System.Drawing.Point(134, 31)
        Me.cmbFornitorePellicola.Name = "cmbFornitorePellicola"
        Me.cmbFornitorePellicola.Size = New System.Drawing.Size(264, 24)
        Me.cmbFornitorePellicola.TabIndex = 14
        '
        'lblFornitore
        '
        Me.lblFornitore.AutoSize = True
        Me.lblFornitore.Location = New System.Drawing.Point(10, 36)
        Me.lblFornitore.Name = "lblFornitore"
        Me.lblFornitore.Size = New System.Drawing.Size(118, 16)
        Me.lblFornitore.TabIndex = 13
        Me.lblFornitore.Text = "Fornitore Pellicola:"
        '
        'txtCodiceCatalogo
        '
        Me.txtCodiceCatalogo.Location = New System.Drawing.Point(134, 61)
        Me.txtCodiceCatalogo.Name = "txtCodiceCatalogo"
        Me.txtCodiceCatalogo.Size = New System.Drawing.Size(264, 22)
        Me.txtCodiceCatalogo.TabIndex = 12
        '
        'picPellicola
        '
        Me.picPellicola.Location = New System.Drawing.Point(504, 21)
        Me.picPellicola.Name = "picPellicola"
        Me.picPellicola.Size = New System.Drawing.Size(281, 261)
        Me.picPellicola.TabIndex = 11
        Me.picPellicola.TabStop = False
        '
        'dgFornitorePellicole
        '
        Me.dgFornitorePellicole.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgFornitorePellicole.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgFornitorePellicole.Location = New System.Drawing.Point(3, 292)
        Me.dgFornitorePellicole.Name = "dgFornitorePellicole"
        Me.dgFornitorePellicole.RowHeadersWidth = 51
        Me.dgFornitorePellicole.RowTemplate.Height = 24
        Me.dgFornitorePellicole.Size = New System.Drawing.Size(785, 516)
        Me.dgFornitorePellicole.TabIndex = 2
        '
        'txtCercaPellicola
        '
        Me.txtCercaPellicola.Location = New System.Drawing.Point(52, 260)
        Me.txtCercaPellicola.Name = "txtCercaPellicola"
        Me.txtCercaPellicola.Size = New System.Drawing.Size(446, 22)
        Me.txtCercaPellicola.TabIndex = 1
        '
        'chkAttivoPellicola
        '
        Me.chkAttivoPellicola.AutoSize = True
        Me.chkAttivoPellicola.Location = New System.Drawing.Point(415, 35)
        Me.chkAttivoPellicola.Name = "chkAttivoPellicola"
        Me.chkAttivoPellicola.Size = New System.Drawing.Size(62, 20)
        Me.chkAttivoPellicola.TabIndex = 9
        Me.chkAttivoPellicola.Text = "Attivo"
        Me.chkAttivoPellicola.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 263)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Cerca:"
        '
        'lblCodiceCatalogo
        '
        Me.lblCodiceCatalogo.AutoSize = True
        Me.lblCodiceCatalogo.Location = New System.Drawing.Point(10, 70)
        Me.lblCodiceCatalogo.Name = "lblCodiceCatalogo"
        Me.lblCodiceCatalogo.Size = New System.Drawing.Size(109, 16)
        Me.lblCodiceCatalogo.TabIndex = 3
        Me.lblCodiceCatalogo.Text = "Codice catalogo:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(61, 157)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(53, 16)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Finitura:"
        '
        'txtFinituraPellicola
        '
        Me.txtFinituraPellicola.Location = New System.Drawing.Point(134, 157)
        Me.txtFinituraPellicola.Name = "txtFinituraPellicola"
        Me.txtFinituraPellicola.Size = New System.Drawing.Size(364, 22)
        Me.txtFinituraPellicola.TabIndex = 5
        '
        'txtNomePellicola
        '
        Me.txtNomePellicola.Location = New System.Drawing.Point(134, 126)
        Me.txtNomePellicola.Name = "txtNomePellicola"
        Me.txtNomePellicola.Size = New System.Drawing.Size(364, 22)
        Me.txtNomePellicola.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(33, 126)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Descrizione:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtCercaChiUtilizza)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.dgvChiUtilizza)
        Me.GroupBox1.Location = New System.Drawing.Point(809, 34)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(861, 197)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'txtCercaChiUtilizza
        '
        Me.txtCercaChiUtilizza.Location = New System.Drawing.Point(63, 32)
        Me.txtCercaChiUtilizza.Name = "txtCercaChiUtilizza"
        Me.txtCercaChiUtilizza.Size = New System.Drawing.Size(446, 22)
        Me.txtCercaChiUtilizza.TabIndex = 3
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 35)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(46, 16)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Cerca:"
        '
        'dgvChiUtilizza
        '
        Me.dgvChiUtilizza.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvChiUtilizza.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvChiUtilizza.Location = New System.Drawing.Point(6, 60)
        Me.dgvChiUtilizza.Name = "dgvChiUtilizza"
        Me.dgvChiUtilizza.RowHeadersWidth = 51
        Me.dgvChiUtilizza.RowTemplate.Height = 24
        Me.dgvChiUtilizza.Size = New System.Drawing.Size(849, 121)
        Me.dgvChiUtilizza.TabIndex = 0
        '
        'gbAssociazione
        '
        Me.gbAssociazione.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbAssociazione.Controls.Add(Me.chkAssociazioneValida)
        Me.gbAssociazione.Controls.Add(Me.Label12)
        Me.gbAssociazione.Controls.Add(Me.cmbGuarnizione)
        Me.gbAssociazione.Controls.Add(Me.Label5)
        Me.gbAssociazione.Controls.Add(Me.cmbBaseCorpo)
        Me.gbAssociazione.Controls.Add(Me.picColore)
        Me.gbAssociazione.Controls.Add(Me.gbSistemi)
        Me.gbAssociazione.Controls.Add(Me.gbRivestimento)
        Me.gbAssociazione.Controls.Add(Me.Label9)
        Me.gbAssociazione.Controls.Add(Me.txtDescrizioneMarca)
        Me.gbAssociazione.Controls.Add(Me.Label8)
        Me.gbAssociazione.Controls.Add(Me.txtCodiceProfiloNum)
        Me.gbAssociazione.Controls.Add(Me.Label7)
        Me.gbAssociazione.Controls.Add(Me.Label11)
        Me.gbAssociazione.Controls.Add(Me.txtCodiceCommerciale)
        Me.gbAssociazione.Controls.Add(Me.cmbMarcaProfilo)
        Me.gbAssociazione.Location = New System.Drawing.Point(809, 237)
        Me.gbAssociazione.Name = "gbAssociazione"
        Me.gbAssociazione.Size = New System.Drawing.Size(841, 507)
        Me.gbAssociazione.TabIndex = 5
        Me.gbAssociazione.TabStop = False
        Me.gbAssociazione.Text = "Codici colore per fornitore profilo"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(73, 173)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(77, 16)
        Me.Label12.TabIndex = 22
        Me.Label12.Text = "Guanizione:"
        '
        'cmbGuarnizione
        '
        Me.cmbGuarnizione.FormattingEnabled = True
        Me.cmbGuarnizione.Location = New System.Drawing.Point(162, 165)
        Me.cmbGuarnizione.Name = "cmbGuarnizione"
        Me.cmbGuarnizione.Size = New System.Drawing.Size(347, 24)
        Me.cmbGuarnizione.TabIndex = 21
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(108, 143)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(42, 16)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "Base:"
        '
        'cmbBaseCorpo
        '
        Me.cmbBaseCorpo.FormattingEnabled = True
        Me.cmbBaseCorpo.Location = New System.Drawing.Point(162, 135)
        Me.cmbBaseCorpo.Name = "cmbBaseCorpo"
        Me.cmbBaseCorpo.Size = New System.Drawing.Size(347, 24)
        Me.cmbBaseCorpo.TabIndex = 19
        '
        'picColore
        '
        Me.picColore.Location = New System.Drawing.Point(529, 21)
        Me.picColore.Name = "picColore"
        Me.picColore.Size = New System.Drawing.Size(283, 401)
        Me.picColore.TabIndex = 18
        Me.picColore.TabStop = False
        '
        'gbSistemi
        '
        Me.gbSistemi.Controls.Add(Me.btnNuovo)
        Me.gbSistemi.Controls.Add(Me.btnSalvaAssociazione)
        Me.gbSistemi.Controls.Add(Me.clbSistemi)
        Me.gbSistemi.Location = New System.Drawing.Point(11, 262)
        Me.gbSistemi.Name = "gbSistemi"
        Me.gbSistemi.Size = New System.Drawing.Size(456, 227)
        Me.gbSistemi.TabIndex = 17
        Me.gbSistemi.TabStop = False
        Me.gbSistemi.Text = "Sistemi abilitati"
        '
        'btnNuovo
        '
        Me.btnNuovo.Location = New System.Drawing.Point(280, 21)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(155, 94)
        Me.btnNuovo.TabIndex = 18
        Me.btnNuovo.Text = "nuovo"
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'btnSalvaAssociazione
        '
        Me.btnSalvaAssociazione.Location = New System.Drawing.Point(280, 121)
        Me.btnSalvaAssociazione.Name = "btnSalvaAssociazione"
        Me.btnSalvaAssociazione.Size = New System.Drawing.Size(155, 90)
        Me.btnSalvaAssociazione.TabIndex = 1
        Me.btnSalvaAssociazione.Text = "Salva associazione"
        Me.btnSalvaAssociazione.UseVisualStyleBackColor = True
        '
        'clbSistemi
        '
        Me.clbSistemi.FormattingEnabled = True
        Me.clbSistemi.Location = New System.Drawing.Point(7, 19)
        Me.clbSistemi.Name = "clbSistemi"
        Me.clbSistemi.Size = New System.Drawing.Size(267, 191)
        Me.clbSistemi.TabIndex = 0
        '
        'gbRivestimento
        '
        Me.gbRivestimento.Controls.Add(Me.rdbSoloInt)
        Me.gbRivestimento.Controls.Add(Me.rdbSoloEst)
        Me.gbRivestimento.Controls.Add(Me.rdbIntEst)
        Me.gbRivestimento.Location = New System.Drawing.Point(11, 202)
        Me.gbRivestimento.Name = "gbRivestimento"
        Me.gbRivestimento.Size = New System.Drawing.Size(456, 54)
        Me.gbRivestimento.TabIndex = 16
        Me.gbRivestimento.TabStop = False
        Me.gbRivestimento.Text = "Rivestimento"
        '
        'rdbSoloInt
        '
        Me.rdbSoloInt.AutoSize = True
        Me.rdbSoloInt.Location = New System.Drawing.Point(279, 21)
        Me.rdbSoloInt.Name = "rdbSoloInt"
        Me.rdbSoloInt.Size = New System.Drawing.Size(99, 20)
        Me.rdbSoloInt.TabIndex = 2
        Me.rdbSoloInt.Text = "Solo Interno"
        Me.rdbSoloInt.UseVisualStyleBackColor = True
        '
        'rdbSoloEst
        '
        Me.rdbSoloEst.AutoSize = True
        Me.rdbSoloEst.Location = New System.Drawing.Point(151, 21)
        Me.rdbSoloEst.Name = "rdbSoloEst"
        Me.rdbSoloEst.Size = New System.Drawing.Size(105, 20)
        Me.rdbSoloEst.TabIndex = 1
        Me.rdbSoloEst.Text = "Solo Esterno"
        Me.rdbSoloEst.UseVisualStyleBackColor = True
        '
        'rdbIntEst
        '
        Me.rdbIntEst.AutoSize = True
        Me.rdbIntEst.Checked = True
        Me.rdbIntEst.Location = New System.Drawing.Point(6, 21)
        Me.rdbIntEst.Name = "rdbIntEst"
        Me.rdbIntEst.Size = New System.Drawing.Size(127, 20)
        Me.rdbIntEst.TabIndex = 0
        Me.rdbIntEst.TabStop = True
        Me.rdbIntEst.Text = "Interno + Esterno"
        Me.rdbIntEst.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(69, 113)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(81, 16)
        Me.Label9.TabIndex = 15
        Me.Label9.Text = "Descrizione:"
        '
        'txtDescrizioneMarca
        '
        Me.txtDescrizioneMarca.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescrizioneMarca.Location = New System.Drawing.Point(162, 107)
        Me.txtDescrizioneMarca.Name = "txtDescrizioneMarca"
        Me.txtDescrizioneMarca.Size = New System.Drawing.Size(347, 22)
        Me.txtDescrizioneMarca.TabIndex = 14
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(8, 85)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(144, 16)
        Me.Label8.TabIndex = 13
        Me.Label8.Text = "Codice Numerico Prof.:"
        '
        'txtCodiceProfiloNum
        '
        Me.txtCodiceProfiloNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodiceProfiloNum.Location = New System.Drawing.Point(162, 79)
        Me.txtCodiceProfiloNum.Name = "txtCodiceProfiloNum"
        Me.txtCodiceProfiloNum.Size = New System.Drawing.Size(190, 22)
        Me.txtCodiceProfiloNum.TabIndex = 12
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(22, 57)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(130, 16)
        Me.Label7.TabIndex = 11
        Me.Label7.Text = "Codice Com. Colore:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(48, 29)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(104, 16)
        Me.Label11.TabIndex = 5
        Me.Label11.Text = "Fornitore Profilo:"
        '
        'txtCodiceCommerciale
        '
        Me.txtCodiceCommerciale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodiceCommerciale.Location = New System.Drawing.Point(162, 51)
        Me.txtCodiceCommerciale.Name = "txtCodiceCommerciale"
        Me.txtCodiceCommerciale.Size = New System.Drawing.Size(190, 22)
        Me.txtCodiceCommerciale.TabIndex = 10
        '
        'cmbMarcaProfilo
        '
        Me.cmbMarcaProfilo.FormattingEnabled = True
        Me.cmbMarcaProfilo.Location = New System.Drawing.Point(162, 21)
        Me.cmbMarcaProfilo.Name = "cmbMarcaProfilo"
        Me.cmbMarcaProfilo.Size = New System.Drawing.Size(190, 24)
        Me.cmbMarcaProfilo.TabIndex = 4
        '
        'chkAssociazioneValida
        '
        Me.chkAssociazioneValida.AutoSize = True
        Me.chkAssociazioneValida.Checked = True
        Me.chkAssociazioneValida.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAssociazioneValida.Location = New System.Drawing.Point(388, 24)
        Me.chkAssociazioneValida.Name = "chkAssociazioneValida"
        Me.chkAssociazioneValida.Size = New System.Drawing.Size(62, 20)
        Me.chkAssociazioneValida.TabIndex = 23
        Me.chkAssociazioneValida.Text = "Attivo"
        Me.chkAssociazioneValida.UseVisualStyleBackColor = True
        '
        'FrmAnagrafePellicole
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1682, 853)
        Me.Controls.Add(Me.gbAssociazione)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.gbElenco)
        Me.Controls.Add(Me.tsPellicole)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAnagrafePellicole"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FrmAnagrafePellicole"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tsPellicole.ResumeLayout(False)
        Me.tsPellicole.PerformLayout()
        Me.gbElenco.ResumeLayout(False)
        Me.gbElenco.PerformLayout()
        CType(Me.picPellicola, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgFornitorePellicole, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvChiUtilizza, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbAssociazione.ResumeLayout(False)
        Me.gbAssociazione.PerformLayout()
        CType(Me.picColore, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbSistemi.ResumeLayout(False)
        Me.gbRivestimento.ResumeLayout(False)
        Me.gbRivestimento.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsPellicole As ToolStrip
    Friend WithEvents btnNuovaPellicola As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnSalvaPellicola As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents tsbElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbAnnulla As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents gbElenco As GroupBox
    Friend WithEvents txtCodiceCatalogo As TextBox
    Friend WithEvents picPellicola As PictureBox
    Friend WithEvents dgFornitorePellicole As DataGridView
    Friend WithEvents txtCercaPellicola As TextBox
    Friend WithEvents chkAttivoPellicola As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCodiceCatalogo As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFinituraPellicola As TextBox
    Friend WithEvents txtNomePellicola As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvChiUtilizza As DataGridView
    Friend WithEvents txtCercaChiUtilizza As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents gbAssociazione As GroupBox
    Friend WithEvents gbSistemi As GroupBox
    Friend WithEvents btnSalvaAssociazione As Button
    Friend WithEvents clbSistemi As CheckedListBox
    Friend WithEvents gbRivestimento As GroupBox
    Friend WithEvents rdbSoloInt As RadioButton
    Friend WithEvents rdbSoloEst As RadioButton
    Friend WithEvents rdbIntEst As RadioButton
    Friend WithEvents Label9 As Label
    Friend WithEvents txtDescrizioneMarca As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCodiceProfiloNum As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtCodiceCommerciale As TextBox
    Friend WithEvents cmbMarcaProfilo As ComboBox
    Friend WithEvents btnNuovo As Button
    Friend WithEvents picColore As PictureBox
    Friend WithEvents lblFornitore As Label
    Friend WithEvents cmbFornitorePellicola As ComboBox
    Friend WithEvents txtCodice6cifre As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents btnImmaginePellicola As Button
    Friend WithEvents Label12 As Label
    Friend WithEvents cmbGuarnizione As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbBaseCorpo As ComboBox
    Friend WithEvents chkAssociazioneValida As CheckBox
End Class
