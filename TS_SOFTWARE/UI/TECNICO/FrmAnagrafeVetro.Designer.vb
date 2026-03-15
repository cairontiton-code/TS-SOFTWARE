<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAnagrafeVetro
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAnagrafeVetro))
        Me.tsClienti = New System.Windows.Forms.ToolStrip()
        Me.btnNuovoVetro = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSalvaVetro = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnElimina = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbAnnulla = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtVetri = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCercaVetro = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtSpessoreTot = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lstFornitoriVetro = New System.Windows.Forms.ListBox()
        Me.chkPrezzoRiferimento = New System.Windows.Forms.CheckBox()
        Me.btnRemoveFornitore = New System.Windows.Forms.Button()
        Me.cbCentroCosto = New System.Windows.Forms.ComboBox()
        Me.btnAddFornitore = New System.Windows.Forms.Button()
        Me.btnSalvaPrezziFornitore = New System.Windows.Forms.Button()
        Me.btnCercaFornitore = New System.Windows.Forms.Button()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtFornitoreSel = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.numF_PrezzoBase = New System.Windows.Forms.NumericUpDown()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.picSpostaGiuStrato = New System.Windows.Forms.PictureBox()
        Me.picSpostaSuStrato = New System.Windows.Forms.PictureBox()
        Me.picEliminaStrato = New System.Windows.Forms.PictureBox()
        Me.picAggiungiStrato = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPsi = New System.Windows.Forms.TextBox()
        Me.txtEnergiaTotale = New System.Windows.Forms.TextBox()
        Me.txtTrasmittanzaLuminosa = New System.Windows.Forms.TextBox()
        Me.txtRw = New System.Windows.Forms.TextBox()
        Me.txtUg = New System.Windows.Forms.TextBox()
        Me.cbVetroGruppi = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dtVetroComposizione = New System.Windows.Forms.DataGridView()
        Me.txtDescrizioneVetro = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtTestoVetro = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.cbColoreRal = New System.Windows.Forms.ComboBox()
        Me.tsClienti.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dtVetri, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.numF_PrezzoBase, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picSpostaGiuStrato, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picSpostaSuStrato, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picEliminaStrato, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picAggiungiStrato, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtVetroComposizione, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuovoVetro, Me.ToolStripSeparator1, Me.btnSalvaVetro, Me.ToolStripSeparator2, Me.btnElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(1526, 27)
        Me.tsClienti.TabIndex = 2
        Me.tsClienti.Text = "ToolStrip1"
        '
        'btnNuovoVetro
        '
        Me.btnNuovoVetro.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnNuovoVetro.Image = CType(resources.GetObject("btnNuovoVetro.Image"), System.Drawing.Image)
        Me.btnNuovoVetro.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNuovoVetro.Name = "btnNuovoVetro"
        Me.btnNuovoVetro.Size = New System.Drawing.Size(29, 24)
        Me.btnNuovoVetro.Text = "Nuovo"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'btnSalvaVetro
        '
        Me.btnSalvaVetro.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalvaVetro.Image = CType(resources.GetObject("btnSalvaVetro.Image"), System.Drawing.Image)
        Me.btnSalvaVetro.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalvaVetro.Name = "btnSalvaVetro"
        Me.btnSalvaVetro.Size = New System.Drawing.Size(29, 24)
        Me.btnSalvaVetro.Text = "Salva"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'btnElimina
        '
        Me.btnElimina.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnElimina.Image = CType(resources.GetObject("btnElimina.Image"), System.Drawing.Image)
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
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(594, 1022)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtVetri)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtCercaVetro)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(594, 1022)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'dtVetri
        '
        Me.dtVetri.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtVetri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtVetri.Location = New System.Drawing.Point(6, 55)
        Me.dtVetri.Name = "dtVetri"
        Me.dtVetri.RowHeadersWidth = 51
        Me.dtVetri.RowTemplate.Height = 24
        Me.dtVetri.Size = New System.Drawing.Size(582, 961)
        Me.dtVetri.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Cerca:"
        '
        'txtCercaVetro
        '
        Me.txtCercaVetro.Location = New System.Drawing.Point(58, 27)
        Me.txtCercaVetro.Name = "txtCercaVetro"
        Me.txtCercaVetro.Size = New System.Drawing.Size(530, 22)
        Me.txtCercaVetro.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 600.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Panel1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel2, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 27)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1526, 1028)
        Me.TableLayoutPanel1.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(603, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(920, 1022)
        Me.Panel2.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cbColoreRal)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.txtTestoVetro)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.txtSpessoreTot)
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Controls.Add(Me.picSpostaGiuStrato)
        Me.GroupBox2.Controls.Add(Me.picSpostaSuStrato)
        Me.GroupBox2.Controls.Add(Me.picEliminaStrato)
        Me.GroupBox2.Controls.Add(Me.picAggiungiStrato)
        Me.GroupBox2.Controls.Add(Me.PictureBox1)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtPsi)
        Me.GroupBox2.Controls.Add(Me.txtEnergiaTotale)
        Me.GroupBox2.Controls.Add(Me.txtTrasmittanzaLuminosa)
        Me.GroupBox2.Controls.Add(Me.txtRw)
        Me.GroupBox2.Controls.Add(Me.txtUg)
        Me.GroupBox2.Controls.Add(Me.cbVetroGruppi)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.dtVetroComposizione)
        Me.GroupBox2.Controls.Add(Me.txtDescrizioneVetro)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(920, 1022)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "GroupBox2"
        '
        'txtSpessoreTot
        '
        Me.txtSpessoreTot.Location = New System.Drawing.Point(639, 30)
        Me.txtSpessoreTot.Name = "txtSpessoreTot"
        Me.txtSpessoreTot.ReadOnly = True
        Me.txtSpessoreTot.Size = New System.Drawing.Size(81, 22)
        Me.txtSpessoreTot.TabIndex = 62
        Me.txtSpessoreTot.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lstFornitoriVetro)
        Me.GroupBox3.Controls.Add(Me.chkPrezzoRiferimento)
        Me.GroupBox3.Controls.Add(Me.btnRemoveFornitore)
        Me.GroupBox3.Controls.Add(Me.cbCentroCosto)
        Me.GroupBox3.Controls.Add(Me.btnAddFornitore)
        Me.GroupBox3.Controls.Add(Me.btnSalvaPrezziFornitore)
        Me.GroupBox3.Controls.Add(Me.btnCercaFornitore)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.txtFornitoreSel)
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.numF_PrezzoBase)
        Me.GroupBox3.Controls.Add(Me.Label20)
        Me.GroupBox3.Location = New System.Drawing.Point(9, 481)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(695, 327)
        Me.GroupBox3.TabIndex = 61
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Costi"
        '
        'lstFornitoriVetro
        '
        Me.lstFornitoriVetro.FormattingEnabled = True
        Me.lstFornitoriVetro.ItemHeight = 16
        Me.lstFornitoriVetro.Location = New System.Drawing.Point(15, 71)
        Me.lstFornitoriVetro.Name = "lstFornitoriVetro"
        Me.lstFornitoriVetro.Size = New System.Drawing.Size(589, 100)
        Me.lstFornitoriVetro.TabIndex = 37
        '
        'chkPrezzoRiferimento
        '
        Me.chkPrezzoRiferimento.AutoSize = True
        Me.chkPrezzoRiferimento.Location = New System.Drawing.Point(16, 233)
        Me.chkPrezzoRiferimento.Name = "chkPrezzoRiferimento"
        Me.chkPrezzoRiferimento.Size = New System.Drawing.Size(308, 20)
        Me.chkPrezzoRiferimento.TabIndex = 15
        Me.chkPrezzoRiferimento.Text = "Usa questo fornitore come prezzo di riferimento"
        Me.chkPrezzoRiferimento.UseVisualStyleBackColor = True
        '
        'btnRemoveFornitore
        '
        Me.btnRemoveFornitore.Location = New System.Drawing.Point(606, 98)
        Me.btnRemoveFornitore.Name = "btnRemoveFornitore"
        Me.btnRemoveFornitore.Size = New System.Drawing.Size(23, 22)
        Me.btnRemoveFornitore.TabIndex = 36
        Me.btnRemoveFornitore.Text = "-"
        Me.btnRemoveFornitore.UseVisualStyleBackColor = True
        '
        'cbCentroCosto
        '
        Me.cbCentroCosto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbCentroCosto.FormattingEnabled = True
        Me.cbCentroCosto.Location = New System.Drawing.Point(15, 189)
        Me.cbCentroCosto.Name = "cbCentroCosto"
        Me.cbCentroCosto.Size = New System.Drawing.Size(230, 24)
        Me.cbCentroCosto.TabIndex = 1
        '
        'btnAddFornitore
        '
        Me.btnAddFornitore.Location = New System.Drawing.Point(606, 70)
        Me.btnAddFornitore.Name = "btnAddFornitore"
        Me.btnAddFornitore.Size = New System.Drawing.Size(23, 22)
        Me.btnAddFornitore.TabIndex = 35
        Me.btnAddFornitore.Text = "+"
        Me.btnAddFornitore.UseVisualStyleBackColor = True
        '
        'btnSalvaPrezziFornitore
        '
        Me.btnSalvaPrezziFornitore.Location = New System.Drawing.Point(526, 189)
        Me.btnSalvaPrezziFornitore.Name = "btnSalvaPrezziFornitore"
        Me.btnSalvaPrezziFornitore.Size = New System.Drawing.Size(76, 101)
        Me.btnSalvaPrezziFornitore.TabIndex = 14
        Me.btnSalvaPrezziFornitore.Text = "Salva Prezzo fornitore"
        Me.btnSalvaPrezziFornitore.UseVisualStyleBackColor = True
        '
        'btnCercaFornitore
        '
        Me.btnCercaFornitore.Location = New System.Drawing.Point(607, 42)
        Me.btnCercaFornitore.Name = "btnCercaFornitore"
        Me.btnCercaFornitore.Size = New System.Drawing.Size(23, 22)
        Me.btnCercaFornitore.TabIndex = 34
        Me.btnCercaFornitore.Text = "🔍"
        Me.btnCercaFornitore.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(12, 170)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(96, 16)
        Me.Label14.TabIndex = 0
        Me.Label14.Text = "Centro di costo"
        '
        'txtFornitoreSel
        '
        Me.txtFornitoreSel.Location = New System.Drawing.Point(10, 42)
        Me.txtFornitoreSel.Name = "txtFornitoreSel"
        Me.txtFornitoreSel.ReadOnly = True
        Me.txtFornitoreSel.Size = New System.Drawing.Size(591, 22)
        Me.txtFornitoreSel.TabIndex = 33
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(8, 20)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(63, 16)
        Me.Label15.TabIndex = 32
        Me.Label15.Text = "Fornitore:"
        '
        'numF_PrezzoBase
        '
        Me.numF_PrezzoBase.DecimalPlaces = 2
        Me.numF_PrezzoBase.Location = New System.Drawing.Point(13, 295)
        Me.numF_PrezzoBase.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numF_PrezzoBase.Name = "numF_PrezzoBase"
        Me.numF_PrezzoBase.Size = New System.Drawing.Size(120, 22)
        Me.numF_PrezzoBase.TabIndex = 2
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(10, 274)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(109, 16)
        Me.Label20.TabIndex = 3
        Me.Label20.Text = "Prezzo Standard:"
        '
        'picSpostaGiuStrato
        '
        Me.picSpostaGiuStrato.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picSpostaGiuStrato.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_freccia_espandi_64
        Me.picSpostaGiuStrato.InitialImage = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.picSpostaGiuStrato.Location = New System.Drawing.Point(879, 284)
        Me.picSpostaGiuStrato.Name = "picSpostaGiuStrato"
        Me.picSpostaGiuStrato.Size = New System.Drawing.Size(32, 24)
        Me.picSpostaGiuStrato.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSpostaGiuStrato.TabIndex = 60
        Me.picSpostaGiuStrato.TabStop = False
        '
        'picSpostaSuStrato
        '
        Me.picSpostaSuStrato.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picSpostaSuStrato.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_freccia_comprimi_64
        Me.picSpostaSuStrato.InitialImage = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.picSpostaSuStrato.Location = New System.Drawing.Point(879, 254)
        Me.picSpostaSuStrato.Name = "picSpostaSuStrato"
        Me.picSpostaSuStrato.Size = New System.Drawing.Size(32, 24)
        Me.picSpostaSuStrato.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSpostaSuStrato.TabIndex = 59
        Me.picSpostaSuStrato.TabStop = False
        '
        'picEliminaStrato
        '
        Me.picEliminaStrato.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picEliminaStrato.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_rimuovi_48
        Me.picEliminaStrato.InitialImage = Global.TS_SOFTWARE.My.Resources.Resources.icons8_rimuovi_48
        Me.picEliminaStrato.Location = New System.Drawing.Point(879, 224)
        Me.picEliminaStrato.Name = "picEliminaStrato"
        Me.picEliminaStrato.Size = New System.Drawing.Size(32, 24)
        Me.picEliminaStrato.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picEliminaStrato.TabIndex = 58
        Me.picEliminaStrato.TabStop = False
        '
        'picAggiungiStrato
        '
        Me.picAggiungiStrato.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picAggiungiStrato.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.picAggiungiStrato.InitialImage = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.picAggiungiStrato.Location = New System.Drawing.Point(879, 194)
        Me.picAggiungiStrato.Name = "picAggiungiStrato"
        Me.picAggiungiStrato.Size = New System.Drawing.Size(32, 24)
        Me.picAggiungiStrato.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picAggiungiStrato.TabIndex = 57
        Me.picAggiungiStrato.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.PictureBox1.Location = New System.Drawing.Point(479, 58)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(24, 24)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 56
        Me.PictureBox1.TabStop = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(67, 105)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(83, 16)
        Me.Label13.TabIndex = 19
        Me.Label13.Text = "Standard Ug"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(67, 168)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(83, 16)
        Me.Label12.TabIndex = 18
        Me.Label12.Text = "Standard psi"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(2, 133)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(148, 16)
        Me.Label11.TabIndex = 17
        Me.Label11.Text = "Trasmittanza Luminosa:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(339, 130)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(173, 16)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Energia Totale Trasmitanza"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(482, 102)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(26, 16)
        Me.Label9.TabIndex = 15
        Me.Label9.Text = "Rw"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(243, 165)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(43, 16)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "W/mK"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(243, 130)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(19, 16)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "%"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(601, 127)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(19, 16)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "%"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(601, 99)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(24, 16)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "dB"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(243, 102)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 16)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "W/m²K"
        '
        'txtPsi
        '
        Me.txtPsi.Location = New System.Drawing.Point(156, 162)
        Me.txtPsi.Name = "txtPsi"
        Me.txtPsi.Size = New System.Drawing.Size(81, 22)
        Me.txtPsi.TabIndex = 9
        '
        'txtEnergiaTotale
        '
        Me.txtEnergiaTotale.Location = New System.Drawing.Point(514, 124)
        Me.txtEnergiaTotale.Name = "txtEnergiaTotale"
        Me.txtEnergiaTotale.Size = New System.Drawing.Size(81, 22)
        Me.txtEnergiaTotale.TabIndex = 8
        '
        'txtTrasmittanzaLuminosa
        '
        Me.txtTrasmittanzaLuminosa.Location = New System.Drawing.Point(156, 127)
        Me.txtTrasmittanzaLuminosa.Name = "txtTrasmittanzaLuminosa"
        Me.txtTrasmittanzaLuminosa.Size = New System.Drawing.Size(81, 22)
        Me.txtTrasmittanzaLuminosa.TabIndex = 7
        '
        'txtRw
        '
        Me.txtRw.Location = New System.Drawing.Point(514, 96)
        Me.txtRw.Name = "txtRw"
        Me.txtRw.Size = New System.Drawing.Size(81, 22)
        Me.txtRw.TabIndex = 6
        '
        'txtUg
        '
        Me.txtUg.Location = New System.Drawing.Point(156, 99)
        Me.txtUg.Name = "txtUg"
        Me.txtUg.Size = New System.Drawing.Size(81, 22)
        Me.txtUg.TabIndex = 5
        '
        'cbVetroGruppi
        '
        Me.cbVetroGruppi.FormattingEnabled = True
        Me.cbVetroGruppi.Location = New System.Drawing.Point(93, 58)
        Me.cbVetroGruppi.Name = "cbVetroGruppi"
        Me.cbVetroGruppi.Size = New System.Drawing.Size(380, 24)
        Me.cbVetroGruppi.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(49, 66)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 16)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Tipo:"
        '
        'dtVetroComposizione
        '
        Me.dtVetroComposizione.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtVetroComposizione.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtVetroComposizione.Location = New System.Drawing.Point(9, 192)
        Me.dtVetroComposizione.Name = "dtVetroComposizione"
        Me.dtVetroComposizione.RowHeadersWidth = 51
        Me.dtVetroComposizione.RowTemplate.Height = 24
        Me.dtVetroComposizione.Size = New System.Drawing.Size(864, 283)
        Me.dtVetroComposizione.TabIndex = 2
        '
        'txtDescrizioneVetro
        '
        Me.txtDescrizioneVetro.Location = New System.Drawing.Point(93, 27)
        Me.txtDescrizioneVetro.Name = "txtDescrizioneVetro"
        Me.txtDescrizioneVetro.Size = New System.Drawing.Size(540, 22)
        Me.txtDescrizioneVetro.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 16)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Descrizione:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(385, 165)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(82, 16)
        Me.Label16.TabIndex = 64
        Me.Label16.Text = "Colore Vetro"
        '
        'txtTestoVetro
        '
        Me.txtTestoVetro.Location = New System.Drawing.Point(620, 58)
        Me.txtTestoVetro.Name = "txtTestoVetro"
        Me.txtTestoVetro.Size = New System.Drawing.Size(226, 22)
        Me.txtTestoVetro.TabIndex = 65
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(516, 66)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(98, 16)
        Me.Label17.TabIndex = 66
        Me.Label17.Text = "Testo nel Vetro"
        '
        'cbColoreRal
        '
        Me.cbColoreRal.FormattingEnabled = True
        Me.cbColoreRal.Location = New System.Drawing.Point(473, 157)
        Me.cbColoreRal.Name = "cbColoreRal"
        Me.cbColoreRal.Size = New System.Drawing.Size(391, 24)
        Me.cbColoreRal.TabIndex = 67
        '
        'FrmAnagrafeVetro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1526, 1055)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.tsClienti)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAnagrafeVetro"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FrmAnagrafeVetro"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dtVetri, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.numF_PrezzoBase, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picSpostaGiuStrato, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picSpostaSuStrato, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picEliminaStrato, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picAggiungiStrato, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtVetroComposizione, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsClienti As ToolStrip
    Friend WithEvents btnNuovoVetro As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnSalvaVetro As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbAnnulla As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtCercaVetro As TextBox
    Friend WithEvents dtVetri As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDescrizioneVetro As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPsi As TextBox
    Friend WithEvents txtEnergiaTotale As TextBox
    Friend WithEvents txtTrasmittanzaLuminosa As TextBox
    Friend WithEvents txtRw As TextBox
    Friend WithEvents txtUg As TextBox
    Friend WithEvents cbVetroGruppi As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents dtVetroComposizione As DataGridView
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents picAggiungiStrato As PictureBox
    Friend WithEvents picSpostaGiuStrato As PictureBox
    Friend WithEvents picSpostaSuStrato As PictureBox
    Friend WithEvents picEliminaStrato As PictureBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lstFornitoriVetro As ListBox
    Friend WithEvents chkPrezzoRiferimento As CheckBox
    Friend WithEvents btnRemoveFornitore As Button
    Friend WithEvents cbCentroCosto As ComboBox
    Friend WithEvents btnAddFornitore As Button
    Friend WithEvents btnSalvaPrezziFornitore As Button
    Friend WithEvents btnCercaFornitore As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents txtFornitoreSel As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents numF_PrezzoBase As NumericUpDown
    Friend WithEvents Label20 As Label
    Friend WithEvents txtSpessoreTot As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtTestoVetro As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents cbColoreRal As ComboBox
End Class
