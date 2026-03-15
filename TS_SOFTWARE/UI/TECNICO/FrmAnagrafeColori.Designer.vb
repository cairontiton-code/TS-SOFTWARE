<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAnagrafeColori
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAnagrafeColori))
        Me.tsClienti = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.gbElenco = New System.Windows.Forms.GroupBox()
        Me.dgColori = New System.Windows.Forms.DataGridView()
        Me.txtFinitura = New System.Windows.Forms.TextBox()
        Me.txtCerca = New System.Windows.Forms.TextBox()
        Me.chkAttivo = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbFornitorePellicola = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDescrizioneNeutra = New System.Windows.Forms.TextBox()
        Me.txtCodicePellicola = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.gbAssociazione = New System.Windows.Forms.GroupBox()
        Me.cmbCartellaColore = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.gbSistemi = New System.Windows.Forms.GroupBox()
        Me.btnSalvaAssociazione = New System.Windows.Forms.Button()
        Me.clbSistemi = New System.Windows.Forms.CheckedListBox()
        Me.gbRivestimento = New System.Windows.Forms.GroupBox()
        Me.rdbSoloInt = New System.Windows.Forms.RadioButton()
        Me.rdbSoloEst = New System.Windows.Forms.RadioButton()
        Me.rdbIntEst = New System.Windows.Forms.RadioButton()
        Me.chkValidoMarca = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtDescrizioneMarca = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtCodiceProfiloNum = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCodiceCommerciale = New System.Windows.Forms.TextBox()
        Me.cmbMarcaProfilo = New System.Windows.Forms.ComboBox()
        Me.gbNeutro = New System.Windows.Forms.GroupBox()
        Me.cmbFamiglia = New System.Windows.Forms.ComboBox()
        Me.picPellicola = New System.Windows.Forms.PictureBox()
        Me.picEsempio = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnNuovo = New System.Windows.Forms.ToolStripButton()
        Me.btnSalvaColore = New System.Windows.Forms.ToolStripButton()
        Me.btnElimina = New System.Windows.Forms.ToolStripButton()
        Me.tsbAnnulla = New System.Windows.Forms.ToolStripButton()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.tsClienti.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.gbElenco.SuspendLayout()
        CType(Me.dgColori, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbAssociazione.SuspendLayout()
        Me.gbSistemi.SuspendLayout()
        Me.gbRivestimento.SuspendLayout()
        Me.gbNeutro.SuspendLayout()
        CType(Me.picPellicola, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picEsempio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuovo, Me.ToolStripSeparator1, Me.btnSalvaColore, Me.ToolStripSeparator2, Me.btnElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(1782, 31)
        Me.tsClienti.TabIndex = 1
        Me.tsClienti.Text = "ToolStrip1"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 27)
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 31)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.gbElenco)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.gbAssociazione)
        Me.SplitContainer1.Panel2.Controls.Add(Me.gbNeutro)
        Me.SplitContainer1.Size = New System.Drawing.Size(1782, 684)
        Me.SplitContainer1.SplitterDistance = 931
        Me.SplitContainer1.TabIndex = 2
        '
        'gbElenco
        '
        Me.gbElenco.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbElenco.Controls.Add(Me.picPellicola)
        Me.gbElenco.Controls.Add(Me.dgColori)
        Me.gbElenco.Controls.Add(Me.txtFinitura)
        Me.gbElenco.Controls.Add(Me.txtCerca)
        Me.gbElenco.Controls.Add(Me.chkAttivo)
        Me.gbElenco.Controls.Add(Me.Label1)
        Me.gbElenco.Controls.Add(Me.Label5)
        Me.gbElenco.Controls.Add(Me.cmbFornitorePellicola)
        Me.gbElenco.Controls.Add(Me.Label2)
        Me.gbElenco.Controls.Add(Me.Label4)
        Me.gbElenco.Controls.Add(Me.txtDescrizioneNeutra)
        Me.gbElenco.Controls.Add(Me.txtCodicePellicola)
        Me.gbElenco.Controls.Add(Me.Label3)
        Me.gbElenco.Location = New System.Drawing.Point(3, 3)
        Me.gbElenco.Name = "gbElenco"
        Me.gbElenco.Size = New System.Drawing.Size(920, 678)
        Me.gbElenco.TabIndex = 0
        Me.gbElenco.TabStop = False
        Me.gbElenco.Text = "Elenco colori"
        '
        'dgColori
        '
        Me.dgColori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgColori.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgColori.Location = New System.Drawing.Point(3, 188)
        Me.dgColori.Name = "dgColori"
        Me.dgColori.RowHeadersWidth = 51
        Me.dgColori.RowTemplate.Height = 24
        Me.dgColori.Size = New System.Drawing.Size(914, 487)
        Me.dgColori.TabIndex = 2
        '
        'txtFinitura
        '
        Me.txtFinitura.Location = New System.Drawing.Point(140, 145)
        Me.txtFinitura.Name = "txtFinitura"
        Me.txtFinitura.Size = New System.Drawing.Size(190, 22)
        Me.txtFinitura.TabIndex = 10
        '
        'txtCerca
        '
        Me.txtCerca.Location = New System.Drawing.Point(61, 23)
        Me.txtCerca.Name = "txtCerca"
        Me.txtCerca.Size = New System.Drawing.Size(446, 22)
        Me.txtCerca.TabIndex = 1
        '
        'chkAttivo
        '
        Me.chkAttivo.AutoSize = True
        Me.chkAttivo.Location = New System.Drawing.Point(140, 173)
        Me.chkAttivo.Name = "chkAttivo"
        Me.chkAttivo.Size = New System.Drawing.Size(62, 20)
        Me.chkAttivo.TabIndex = 9
        Me.chkAttivo.Text = "Attivo"
        Me.chkAttivo.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Cerca:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(75, 151)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Finitura:"
        '
        'cmbFornitorePellicola
        '
        Me.cmbFornitorePellicola.FormattingEnabled = True
        Me.cmbFornitorePellicola.Location = New System.Drawing.Point(140, 57)
        Me.cmbFornitorePellicola.Name = "cmbFornitorePellicola"
        Me.cmbFornitorePellicola.Size = New System.Drawing.Size(190, 24)
        Me.cmbFornitorePellicola.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Fornitore Pellicola:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(49, 121)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 16)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Descrizione:"
        '
        'txtDescrizioneNeutra
        '
        Me.txtDescrizioneNeutra.Location = New System.Drawing.Point(140, 115)
        Me.txtDescrizioneNeutra.Name = "txtDescrizioneNeutra"
        Me.txtDescrizioneNeutra.Size = New System.Drawing.Size(190, 22)
        Me.txtDescrizioneNeutra.TabIndex = 5
        '
        'txtCodicePellicola
        '
        Me.txtCodicePellicola.Location = New System.Drawing.Point(140, 87)
        Me.txtCodicePellicola.Name = "txtCodicePellicola"
        Me.txtCodicePellicola.Size = New System.Drawing.Size(190, 22)
        Me.txtCodicePellicola.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(22, 93)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Codice Pellicola:"
        '
        'gbAssociazione
        '
        Me.gbAssociazione.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbAssociazione.Controls.Add(Me.picEsempio)
        Me.gbAssociazione.Controls.Add(Me.PictureBox1)
        Me.gbAssociazione.Controls.Add(Me.cmbCartellaColore)
        Me.gbAssociazione.Controls.Add(Me.Label10)
        Me.gbAssociazione.Controls.Add(Me.gbSistemi)
        Me.gbAssociazione.Controls.Add(Me.gbRivestimento)
        Me.gbAssociazione.Controls.Add(Me.chkValidoMarca)
        Me.gbAssociazione.Controls.Add(Me.Label9)
        Me.gbAssociazione.Controls.Add(Me.txtDescrizioneMarca)
        Me.gbAssociazione.Controls.Add(Me.Label8)
        Me.gbAssociazione.Controls.Add(Me.txtCodiceProfiloNum)
        Me.gbAssociazione.Controls.Add(Me.Label7)
        Me.gbAssociazione.Controls.Add(Me.Label6)
        Me.gbAssociazione.Controls.Add(Me.txtCodiceCommerciale)
        Me.gbAssociazione.Controls.Add(Me.cmbMarcaProfilo)
        Me.gbAssociazione.Location = New System.Drawing.Point(3, 174)
        Me.gbAssociazione.Name = "gbAssociazione"
        Me.gbAssociazione.Size = New System.Drawing.Size(841, 507)
        Me.gbAssociazione.TabIndex = 1
        Me.gbAssociazione.TabStop = False
        Me.gbAssociazione.Text = "Codici colore per fornitore profilo"
        '
        'cmbCartellaColore
        '
        Me.cmbCartellaColore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCartellaColore.FormattingEnabled = True
        Me.cmbCartellaColore.Location = New System.Drawing.Point(162, 135)
        Me.cmbCartellaColore.Name = "cmbCartellaColore"
        Me.cmbCartellaColore.Size = New System.Drawing.Size(297, 24)
        Me.cmbCartellaColore.TabIndex = 19
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(50, 143)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(100, 16)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Colore Stampa:"
        '
        'gbSistemi
        '
        Me.gbSistemi.Controls.Add(Me.btnSalvaAssociazione)
        Me.gbSistemi.Controls.Add(Me.clbSistemi)
        Me.gbSistemi.Location = New System.Drawing.Point(11, 251)
        Me.gbSistemi.Name = "gbSistemi"
        Me.gbSistemi.Size = New System.Drawing.Size(456, 254)
        Me.gbSistemi.TabIndex = 17
        Me.gbSistemi.TabStop = False
        Me.gbSistemi.Text = "Sistemi abilitati"
        '
        'btnSalvaAssociazione
        '
        Me.btnSalvaAssociazione.Location = New System.Drawing.Point(384, 21)
        Me.btnSalvaAssociazione.Name = "btnSalvaAssociazione"
        Me.btnSalvaAssociazione.Size = New System.Drawing.Size(66, 225)
        Me.btnSalvaAssociazione.TabIndex = 1
        Me.btnSalvaAssociazione.Text = "Salva associazione"
        Me.btnSalvaAssociazione.UseVisualStyleBackColor = True
        '
        'clbSistemi
        '
        Me.clbSistemi.FormattingEnabled = True
        Me.clbSistemi.Location = New System.Drawing.Point(6, 21)
        Me.clbSistemi.Name = "clbSistemi"
        Me.clbSistemi.Size = New System.Drawing.Size(372, 225)
        Me.clbSistemi.TabIndex = 0
        '
        'gbRivestimento
        '
        Me.gbRivestimento.Controls.Add(Me.rdbSoloInt)
        Me.gbRivestimento.Controls.Add(Me.rdbSoloEst)
        Me.gbRivestimento.Controls.Add(Me.rdbIntEst)
        Me.gbRivestimento.Location = New System.Drawing.Point(11, 191)
        Me.gbRivestimento.Name = "gbRivestimento"
        Me.gbRivestimento.Size = New System.Drawing.Size(456, 54)
        Me.gbRivestimento.TabIndex = 16
        Me.gbRivestimento.TabStop = False
        Me.gbRivestimento.Text = "Rivestimento"
        '
        'rdbSoloInt
        '
        Me.rdbSoloInt.AutoSize = True
        Me.rdbSoloInt.Location = New System.Drawing.Point(250, 21)
        Me.rdbSoloInt.Name = "rdbSoloInt"
        Me.rdbSoloInt.Size = New System.Drawing.Size(99, 20)
        Me.rdbSoloInt.TabIndex = 2
        Me.rdbSoloInt.Text = "Solo Interno"
        Me.rdbSoloInt.UseVisualStyleBackColor = True
        '
        'rdbSoloEst
        '
        Me.rdbSoloEst.AutoSize = True
        Me.rdbSoloEst.Location = New System.Drawing.Point(139, 21)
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
        'chkValidoMarca
        '
        Me.chkValidoMarca.AutoSize = True
        Me.chkValidoMarca.Location = New System.Drawing.Point(162, 173)
        Me.chkValidoMarca.Name = "chkValidoMarca"
        Me.chkValidoMarca.Size = New System.Drawing.Size(186, 20)
        Me.chkValidoMarca.TabIndex = 10
        Me.chkValidoMarca.Text = "Valido per questo fonritore"
        Me.chkValidoMarca.UseVisualStyleBackColor = True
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
        Me.txtDescrizioneMarca.Size = New System.Drawing.Size(190, 22)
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
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(48, 29)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(104, 16)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Fornitore Profilo:"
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
        'gbNeutro
        '
        Me.gbNeutro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbNeutro.Controls.Add(Me.cmbFamiglia)
        Me.gbNeutro.Location = New System.Drawing.Point(3, 3)
        Me.gbNeutro.Name = "gbNeutro"
        Me.gbNeutro.Size = New System.Drawing.Size(841, 165)
        Me.gbNeutro.TabIndex = 0
        Me.gbNeutro.TabStop = False
        Me.gbNeutro.Text = "Dettaglio colore (Neutro)"
        '
        'cmbFamiglia
        '
        Me.cmbFamiglia.FormattingEnabled = True
        Me.cmbFamiglia.Location = New System.Drawing.Point(386, 23)
        Me.cmbFamiglia.Name = "cmbFamiglia"
        Me.cmbFamiglia.Size = New System.Drawing.Size(190, 24)
        Me.cmbFamiglia.TabIndex = 7
        '
        'picPellicola
        '
        Me.picPellicola.Location = New System.Drawing.Point(525, 21)
        Me.picPellicola.Name = "picPellicola"
        Me.picPellicola.Size = New System.Drawing.Size(171, 165)
        Me.picPellicola.TabIndex = 11
        Me.picPellicola.TabStop = False
        '
        'picEsempio
        '
        Me.picEsempio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picEsempio.Location = New System.Drawing.Point(373, 38)
        Me.picEsempio.Name = "picEsempio"
        Me.picEsempio.Size = New System.Drawing.Size(73, 63)
        Me.picEsempio.TabIndex = 22
        Me.picEsempio.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.White
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(358, 21)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(104, 96)
        Me.PictureBox1.TabIndex = 21
        Me.PictureBox1.TabStop = False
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
        'btnSalvaColore
        '
        Me.btnSalvaColore.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalvaColore.Image = CType(resources.GetObject("btnSalvaColore.Image"), System.Drawing.Image)
        Me.btnSalvaColore.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalvaColore.Name = "btnSalvaColore"
        Me.btnSalvaColore.Size = New System.Drawing.Size(29, 24)
        Me.btnSalvaColore.Text = "Salva"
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
        'tsbAnnulla
        '
        Me.tsbAnnulla.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbAnnulla.Image = CType(resources.GetObject("tsbAnnulla.Image"), System.Drawing.Image)
        Me.tsbAnnulla.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbAnnulla.Name = "tsbAnnulla"
        Me.tsbAnnulla.Size = New System.Drawing.Size(29, 24)
        Me.tsbAnnulla.Text = "Annulla"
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
        'tsbRicerca
        '
        Me.tsbRicerca.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbRicerca.Image = CType(resources.GetObject("tsbRicerca.Image"), System.Drawing.Image)
        Me.tsbRicerca.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbRicerca.Name = "tsbRicerca"
        Me.tsbRicerca.Size = New System.Drawing.Size(29, 24)
        Me.tsbRicerca.Text = "Ricerca"
        '
        'FrmAnagrafeColori
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1782, 715)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Controls.Add(Me.tsClienti)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAnagrafeColori"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Anagrafe Colore"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.gbElenco.ResumeLayout(False)
        Me.gbElenco.PerformLayout()
        CType(Me.dgColori, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbAssociazione.ResumeLayout(False)
        Me.gbAssociazione.PerformLayout()
        Me.gbSistemi.ResumeLayout(False)
        Me.gbRivestimento.ResumeLayout(False)
        Me.gbRivestimento.PerformLayout()
        Me.gbNeutro.ResumeLayout(False)
        CType(Me.picPellicola, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picEsempio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsClienti As ToolStrip
    Friend WithEvents btnNuovo As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnSalvaColore As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbAnnulla As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents gbElenco As GroupBox
    Friend WithEvents dgColori As DataGridView
    Friend WithEvents txtCerca As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents gbNeutro As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbFornitorePellicola As ComboBox
    Friend WithEvents gbAssociazione As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbMarcaProfilo As ComboBox
    Friend WithEvents chkAttivo As CheckBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbFamiglia As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDescrizioneNeutra As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCodicePellicola As TextBox
    Friend WithEvents gbRivestimento As GroupBox
    Friend WithEvents chkValidoMarca As CheckBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtDescrizioneMarca As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtCodiceProfiloNum As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCodiceCommerciale As TextBox
    Friend WithEvents gbSistemi As GroupBox
    Friend WithEvents clbSistemi As CheckedListBox
    Friend WithEvents rdbSoloInt As RadioButton
    Friend WithEvents rdbSoloEst As RadioButton
    Friend WithEvents rdbIntEst As RadioButton
    Friend WithEvents btnSalvaAssociazione As Button
    Friend WithEvents cmbCartellaColore As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents picEsempio As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtFinitura As TextBox
    Friend WithEvents picPellicola As PictureBox
End Class
