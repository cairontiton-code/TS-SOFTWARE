<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProfiliAcquisto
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProfiliAcquisto))
        Me.tsClienti = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.gbProfiloBase = New System.Windows.Forms.GroupBox()
        Me.numBancale = New System.Windows.Forms.NumericUpDown()
        Me.numMinimoAcquisto = New System.Windows.Forms.NumericUpDown()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbG4 = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbG3 = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbG2 = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbG1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.numPesoKgM = New System.Windows.Forms.NumericUpDown()
        Me.lblPeso = New System.Windows.Forms.Label()
        Me.numMetriConf = New System.Windows.Forms.NumericUpDown()
        Me.lblMetriConf = New System.Windows.Forms.Label()
        Me.cmbUM = New System.Windows.Forms.ComboBox()
        Me.lblUM = New System.Windows.Forms.Label()
        Me.txtDescrizione = New System.Windows.Forms.TextBox()
        Me.lblDescrizione = New System.Windows.Forms.Label()
        Me.txtCodiceCommerciale = New System.Windows.Forms.TextBox()
        Me.lblCodiceCommerciale = New System.Windows.Forms.Label()
        Me.txtCodiceTecnico = New System.Windows.Forms.TextBox()
        Me.lblCodiceTecnico = New System.Windows.Forms.Label()
        Me.lstFornitoriProfilo = New System.Windows.Forms.ListBox()
        Me.btnRemoveFornitore = New System.Windows.Forms.Button()
        Me.btnAddFornitore = New System.Windows.Forms.Button()
        Me.btnCercaFornitore = New System.Windows.Forms.Button()
        Me.txtFornitoreSel = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.chkPrezzoRiferimento = New System.Windows.Forms.CheckBox()
        Me.cmbCentroCosto = New System.Windows.Forms.ComboBox()
        Me.btnSalvaPrezziFornitore = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.numF_Prezzo1Lato = New System.Windows.Forms.NumericUpDown()
        Me.txtF_CodBicolore = New System.Windows.Forms.TextBox()
        Me.numF_PrezzoBase = New System.Windows.Forms.NumericUpDown()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.numF_PrezzoBicolore = New System.Windows.Forms.NumericUpDown()
        Me.txtF_CodBase = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtF_Cod1Lato = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.picProfilo = New System.Windows.Forms.PictureBox()
        Me.btnNuovo = New System.Windows.Forms.ToolStripButton()
        Me.btnSalva = New System.Windows.Forms.ToolStripButton()
        Me.tsbElimina = New System.Windows.Forms.ToolStripButton()
        Me.tsbAnnulla = New System.Windows.Forms.ToolStripButton()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.tsClienti.SuspendLayout()
        Me.gbProfiloBase.SuspendLayout()
        CType(Me.numBancale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numMinimoAcquisto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numPesoKgM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numMetriConf, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.numF_Prezzo1Lato, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numF_PrezzoBase, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numF_PrezzoBicolore, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProfilo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnNuovo, Me.ToolStripSeparator1, Me.btnSalva, Me.ToolStripSeparator2, Me.tsbElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(1014, 27)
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
        'gbProfiloBase
        '
        Me.gbProfiloBase.Controls.Add(Me.numBancale)
        Me.gbProfiloBase.Controls.Add(Me.numMinimoAcquisto)
        Me.gbProfiloBase.Controls.Add(Me.Label6)
        Me.gbProfiloBase.Controls.Add(Me.Label5)
        Me.gbProfiloBase.Controls.Add(Me.cmbG4)
        Me.gbProfiloBase.Controls.Add(Me.Label4)
        Me.gbProfiloBase.Controls.Add(Me.cmbG3)
        Me.gbProfiloBase.Controls.Add(Me.Label3)
        Me.gbProfiloBase.Controls.Add(Me.cmbG2)
        Me.gbProfiloBase.Controls.Add(Me.Label2)
        Me.gbProfiloBase.Controls.Add(Me.cmbG1)
        Me.gbProfiloBase.Controls.Add(Me.Label1)
        Me.gbProfiloBase.Controls.Add(Me.numPesoKgM)
        Me.gbProfiloBase.Controls.Add(Me.lblPeso)
        Me.gbProfiloBase.Controls.Add(Me.numMetriConf)
        Me.gbProfiloBase.Controls.Add(Me.lblMetriConf)
        Me.gbProfiloBase.Controls.Add(Me.cmbUM)
        Me.gbProfiloBase.Controls.Add(Me.lblUM)
        Me.gbProfiloBase.Controls.Add(Me.txtDescrizione)
        Me.gbProfiloBase.Controls.Add(Me.lblDescrizione)
        Me.gbProfiloBase.Controls.Add(Me.txtCodiceCommerciale)
        Me.gbProfiloBase.Controls.Add(Me.lblCodiceCommerciale)
        Me.gbProfiloBase.Controls.Add(Me.txtCodiceTecnico)
        Me.gbProfiloBase.Controls.Add(Me.lblCodiceTecnico)
        Me.gbProfiloBase.Location = New System.Drawing.Point(5, 34)
        Me.gbProfiloBase.Name = "gbProfiloBase"
        Me.gbProfiloBase.Size = New System.Drawing.Size(695, 188)
        Me.gbProfiloBase.TabIndex = 2
        Me.gbProfiloBase.TabStop = False
        Me.gbProfiloBase.Text = "Profilo (Anagrafica)"
        '
        'numBancale
        '
        Me.numBancale.Location = New System.Drawing.Point(510, 154)
        Me.numBancale.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numBancale.Name = "numBancale"
        Me.numBancale.Size = New System.Drawing.Size(120, 22)
        Me.numBancale.TabIndex = 30
        Me.numBancale.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'numMinimoAcquisto
        '
        Me.numMinimoAcquisto.Location = New System.Drawing.Point(384, 154)
        Me.numMinimoAcquisto.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numMinimoAcquisto.Name = "numMinimoAcquisto"
        Me.numMinimoAcquisto.Size = New System.Drawing.Size(120, 22)
        Me.numMinimoAcquisto.TabIndex = 29
        Me.numMinimoAcquisto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(507, 133)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(57, 16)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "Bancale"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(381, 133)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(105, 16)
        Me.Label5.TabIndex = 26
        Me.Label5.Text = "Minimo Acquisto"
        '
        'cmbG4
        '
        Me.cmbG4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG4.FormattingEnabled = True
        Me.cmbG4.Location = New System.Drawing.Point(498, 96)
        Me.cmbG4.Name = "cmbG4"
        Me.cmbG4.Size = New System.Drawing.Size(155, 24)
        Me.cmbG4.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(495, 77)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 16)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = "Famiglia / Tipo"
        '
        'cmbG3
        '
        Me.cmbG3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG3.FormattingEnabled = True
        Me.cmbG3.Location = New System.Drawing.Point(337, 96)
        Me.cmbG3.Name = "cmbG3"
        Me.cmbG3.Size = New System.Drawing.Size(155, 24)
        Me.cmbG3.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(334, 77)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 16)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Serie"
        '
        'cmbG2
        '
        Me.cmbG2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG2.FormattingEnabled = True
        Me.cmbG2.Location = New System.Drawing.Point(176, 96)
        Me.cmbG2.Name = "cmbG2"
        Me.cmbG2.Size = New System.Drawing.Size(155, 24)
        Me.cmbG2.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(173, 77)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 16)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "Marca"
        '
        'cmbG1
        '
        Me.cmbG1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG1.FormattingEnabled = True
        Me.cmbG1.Location = New System.Drawing.Point(12, 96)
        Me.cmbG1.Name = "cmbG1"
        Me.cmbG1.Size = New System.Drawing.Size(155, 24)
        Me.cmbG1.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 77)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 16)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Materiale"
        '
        'numPesoKgM
        '
        Me.numPesoKgM.DecimalPlaces = 3
        Me.numPesoKgM.Location = New System.Drawing.Point(258, 154)
        Me.numPesoKgM.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numPesoKgM.Name = "numPesoKgM"
        Me.numPesoKgM.Size = New System.Drawing.Size(120, 22)
        Me.numPesoKgM.TabIndex = 10
        '
        'lblPeso
        '
        Me.lblPeso.AutoSize = True
        Me.lblPeso.Location = New System.Drawing.Point(255, 133)
        Me.lblPeso.Name = "lblPeso"
        Me.lblPeso.Size = New System.Drawing.Size(73, 16)
        Me.lblPeso.TabIndex = 16
        Me.lblPeso.Text = "Peso Kg/m"
        '
        'numMetriConf
        '
        Me.numMetriConf.DecimalPlaces = 2
        Me.numMetriConf.Location = New System.Drawing.Point(132, 154)
        Me.numMetriConf.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numMetriConf.Name = "numMetriConf"
        Me.numMetriConf.Size = New System.Drawing.Size(120, 22)
        Me.numMetriConf.TabIndex = 9
        Me.numMetriConf.Value = New Decimal(New Integer() {6, 0, 0, 0})
        '
        'lblMetriConf
        '
        Me.lblMetriConf.AutoSize = True
        Me.lblMetriConf.Location = New System.Drawing.Point(131, 133)
        Me.lblMetriConf.Name = "lblMetriConf"
        Me.lblMetriConf.Size = New System.Drawing.Size(67, 16)
        Me.lblMetriConf.TabIndex = 14
        Me.lblMetriConf.Text = "Metri/Conf"
        '
        'cmbUM
        '
        Me.cmbUM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbUM.FormattingEnabled = True
        Me.cmbUM.Location = New System.Drawing.Point(12, 152)
        Me.cmbUM.Name = "cmbUM"
        Me.cmbUM.Size = New System.Drawing.Size(114, 24)
        Me.cmbUM.TabIndex = 8
        '
        'lblUM
        '
        Me.lblUM.AutoSize = True
        Me.lblUM.Location = New System.Drawing.Point(10, 132)
        Me.lblUM.Name = "lblUM"
        Me.lblUM.Size = New System.Drawing.Size(34, 16)
        Me.lblUM.TabIndex = 12
        Me.lblUM.Text = "U.M."
        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location = New System.Drawing.Point(256, 48)
        Me.txtDescrizione.Name = "txtDescrizione"
        Me.txtDescrizione.Size = New System.Drawing.Size(397, 22)
        Me.txtDescrizione.TabIndex = 7
        '
        'lblDescrizione
        '
        Me.lblDescrizione.AutoSize = True
        Me.lblDescrizione.Location = New System.Drawing.Point(253, 29)
        Me.lblDescrizione.Name = "lblDescrizione"
        Me.lblDescrizione.Size = New System.Drawing.Size(78, 16)
        Me.lblDescrizione.TabIndex = 10
        Me.lblDescrizione.Text = "Descrizione"
        '
        'txtCodiceCommerciale
        '
        Me.txtCodiceCommerciale.Location = New System.Drawing.Point(10, 48)
        Me.txtCodiceCommerciale.Name = "txtCodiceCommerciale"
        Me.txtCodiceCommerciale.Size = New System.Drawing.Size(128, 22)
        Me.txtCodiceCommerciale.TabIndex = 6
        '
        'lblCodiceCommerciale
        '
        Me.lblCodiceCommerciale.AutoSize = True
        Me.lblCodiceCommerciale.Location = New System.Drawing.Point(10, 29)
        Me.lblCodiceCommerciale.Name = "lblCodiceCommerciale"
        Me.lblCodiceCommerciale.Size = New System.Drawing.Size(131, 16)
        Me.lblCodiceCommerciale.TabIndex = 8
        Me.lblCodiceCommerciale.Text = "Codice commerciale"
        '
        'txtCodiceTecnico
        '
        Me.txtCodiceTecnico.Location = New System.Drawing.Point(150, 48)
        Me.txtCodiceTecnico.Name = "txtCodiceTecnico"
        Me.txtCodiceTecnico.Size = New System.Drawing.Size(100, 22)
        Me.txtCodiceTecnico.TabIndex = 5
        '
        'lblCodiceTecnico
        '
        Me.lblCodiceTecnico.AutoSize = True
        Me.lblCodiceTecnico.Location = New System.Drawing.Point(147, 29)
        Me.lblCodiceTecnico.Name = "lblCodiceTecnico"
        Me.lblCodiceTecnico.Size = New System.Drawing.Size(87, 16)
        Me.lblCodiceTecnico.TabIndex = 6
        Me.lblCodiceTecnico.Text = "Cod. Tecnico"
        '
        'lstFornitoriProfilo
        '
        Me.lstFornitoriProfilo.FormattingEnabled = True
        Me.lstFornitoriProfilo.ItemHeight = 16
        Me.lstFornitoriProfilo.Location = New System.Drawing.Point(15, 71)
        Me.lstFornitoriProfilo.Name = "lstFornitoriProfilo"
        Me.lstFornitoriProfilo.Size = New System.Drawing.Size(589, 100)
        Me.lstFornitoriProfilo.TabIndex = 37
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
        'btnAddFornitore
        '
        Me.btnAddFornitore.Location = New System.Drawing.Point(606, 70)
        Me.btnAddFornitore.Name = "btnAddFornitore"
        Me.btnAddFornitore.Size = New System.Drawing.Size(23, 22)
        Me.btnAddFornitore.TabIndex = 35
        Me.btnAddFornitore.Text = "+"
        Me.btnAddFornitore.UseVisualStyleBackColor = True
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
        'txtFornitoreSel
        '
        Me.txtFornitoreSel.Location = New System.Drawing.Point(10, 42)
        Me.txtFornitoreSel.Name = "txtFornitoreSel"
        Me.txtFornitoreSel.ReadOnly = True
        Me.txtFornitoreSel.Size = New System.Drawing.Size(591, 22)
        Me.txtFornitoreSel.TabIndex = 33
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 20)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(63, 16)
        Me.Label7.TabIndex = 32
        Me.Label7.Text = "Fornitore:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstFornitoriProfilo)
        Me.GroupBox1.Controls.Add(Me.chkPrezzoRiferimento)
        Me.GroupBox1.Controls.Add(Me.btnRemoveFornitore)
        Me.GroupBox1.Controls.Add(Me.cmbCentroCosto)
        Me.GroupBox1.Controls.Add(Me.btnAddFornitore)
        Me.GroupBox1.Controls.Add(Me.btnSalvaPrezziFornitore)
        Me.GroupBox1.Controls.Add(Me.btnCercaFornitore)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtFornitoreSel)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.numF_Prezzo1Lato)
        Me.GroupBox1.Controls.Add(Me.txtF_CodBicolore)
        Me.GroupBox1.Controls.Add(Me.numF_PrezzoBase)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Controls.Add(Me.numF_PrezzoBicolore)
        Me.GroupBox1.Controls.Add(Me.txtF_CodBase)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.Label19)
        Me.GroupBox1.Controls.Add(Me.txtF_Cod1Lato)
        Me.GroupBox1.Controls.Add(Me.Label18)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 228)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(695, 380)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Costi"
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
        'cmbCentroCosto
        '
        Me.cmbCentroCosto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCentroCosto.FormattingEnabled = True
        Me.cmbCentroCosto.Location = New System.Drawing.Point(15, 189)
        Me.cmbCentroCosto.Name = "cmbCentroCosto"
        Me.cmbCentroCosto.Size = New System.Drawing.Size(230, 24)
        Me.cmbCentroCosto.TabIndex = 1
        '
        'btnSalvaPrezziFornitore
        '
        Me.btnSalvaPrezziFornitore.Location = New System.Drawing.Point(526, 189)
        Me.btnSalvaPrezziFornitore.Name = "btnSalvaPrezziFornitore"
        Me.btnSalvaPrezziFornitore.Size = New System.Drawing.Size(76, 174)
        Me.btnSalvaPrezziFornitore.TabIndex = 14
        Me.btnSalvaPrezziFornitore.Text = "Salva Prezzo fornitore"
        Me.btnSalvaPrezziFornitore.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 170)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(96, 16)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Centro di costo"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(361, 320)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(94, 16)
        Me.Label15.TabIndex = 13
        Me.Label15.Text = "Codice Profilo:"
        '
        'numF_Prezzo1Lato
        '
        Me.numF_Prezzo1Lato.DecimalPlaces = 2
        Me.numF_Prezzo1Lato.Location = New System.Drawing.Point(187, 295)
        Me.numF_Prezzo1Lato.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numF_Prezzo1Lato.Name = "numF_Prezzo1Lato"
        Me.numF_Prezzo1Lato.Size = New System.Drawing.Size(120, 22)
        Me.numF_Prezzo1Lato.TabIndex = 6
        '
        'txtF_CodBicolore
        '
        Me.txtF_CodBicolore.Location = New System.Drawing.Point(364, 341)
        Me.txtF_CodBicolore.Name = "txtF_CodBicolore"
        Me.txtF_CodBicolore.Size = New System.Drawing.Size(120, 22)
        Me.txtF_CodBicolore.TabIndex = 12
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
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(361, 274)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(123, 16)
        Me.Label16.TabIndex = 11
        Me.Label16.Text = "Prezzo 02 Pellicole:"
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
        'numF_PrezzoBicolore
        '
        Me.numF_PrezzoBicolore.DecimalPlaces = 2
        Me.numF_PrezzoBicolore.Location = New System.Drawing.Point(364, 295)
        Me.numF_PrezzoBicolore.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numF_PrezzoBicolore.Name = "numF_PrezzoBicolore"
        Me.numF_PrezzoBicolore.Size = New System.Drawing.Size(120, 22)
        Me.numF_PrezzoBicolore.TabIndex = 10
        '
        'txtF_CodBase
        '
        Me.txtF_CodBase.Location = New System.Drawing.Point(15, 341)
        Me.txtF_CodBase.Name = "txtF_CodBase"
        Me.txtF_CodBase.Size = New System.Drawing.Size(118, 22)
        Me.txtF_CodBase.TabIndex = 4
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(184, 320)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(94, 16)
        Me.Label17.TabIndex = 9
        Me.Label17.Text = "Codice Profilo:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(12, 320)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(94, 16)
        Me.Label19.TabIndex = 5
        Me.Label19.Text = "Codice Profilo:"
        '
        'txtF_Cod1Lato
        '
        Me.txtF_Cod1Lato.Location = New System.Drawing.Point(187, 341)
        Me.txtF_Cod1Lato.Name = "txtF_Cod1Lato"
        Me.txtF_Cod1Lato.Size = New System.Drawing.Size(120, 22)
        Me.txtF_Cod1Lato.TabIndex = 8
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(184, 274)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(123, 16)
        Me.Label18.TabIndex = 7
        Me.Label18.Text = "Prezzo 01 Pellicola:"
        '
        'picProfilo
        '
        Me.picProfilo.BackColor = System.Drawing.Color.White
        Me.picProfilo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picProfilo.Location = New System.Drawing.Point(701, 41)
        Me.picProfilo.Name = "picProfilo"
        Me.picProfilo.Size = New System.Drawing.Size(300, 300)
        Me.picProfilo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picProfilo.TabIndex = 3
        Me.picProfilo.TabStop = False
        '
        'btnNuovo
        '
        Me.btnNuovo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnNuovo.Image = CType(resources.GetObject("btnNuovo.Image"), System.Drawing.Image)
        Me.btnNuovo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(29, 24)
        Me.btnNuovo.Text = "Nuovo"
        '
        'btnSalva
        '
        Me.btnSalva.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnSalva.Image = CType(resources.GetObject("btnSalva.Image"), System.Drawing.Image)
        Me.btnSalva.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(29, 24)
        Me.btnSalva.Text = "Salva"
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
        'FrmProfiliAcquisto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1014, 615)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.picProfilo)
        Me.Controls.Add(Me.gbProfiloBase)
        Me.Controls.Add(Me.tsClienti)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProfiliAcquisto"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "S"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        Me.gbProfiloBase.ResumeLayout(False)
        Me.gbProfiloBase.PerformLayout()
        CType(Me.numBancale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numMinimoAcquisto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numPesoKgM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numMetriConf, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.numF_Prezzo1Lato, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numF_PrezzoBase, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numF_PrezzoBicolore, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProfilo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsClienti As ToolStrip
    Friend WithEvents btnNuovo As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents btnSalva As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents tsbElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbAnnulla As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents gbProfiloBase As GroupBox
    Friend WithEvents lblDescrizione As Label
    Friend WithEvents txtCodiceCommerciale As TextBox
    Friend WithEvents lblCodiceCommerciale As Label
    Friend WithEvents txtCodiceTecnico As TextBox
    Friend WithEvents lblCodiceTecnico As Label
    Friend WithEvents numPesoKgM As NumericUpDown
    Friend WithEvents lblPeso As Label
    Friend WithEvents numMetriConf As NumericUpDown
    Friend WithEvents lblMetriConf As Label
    Friend WithEvents cmbUM As ComboBox
    Friend WithEvents lblUM As Label
    Friend WithEvents txtDescrizione As TextBox
    Friend WithEvents cmbG2 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbG1 As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbG4 As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbG3 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents picProfilo As PictureBox
    Friend WithEvents numBancale As NumericUpDown
    Friend WithEvents numMinimoAcquisto As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents btnCercaFornitore As Button
    Friend WithEvents txtFornitoreSel As TextBox
    Friend WithEvents lstFornitoriProfilo As ListBox
    Friend WithEvents btnRemoveFornitore As Button
    Friend WithEvents btnAddFornitore As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmbCentroCosto As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnSalvaPrezziFornitore As Button
    Friend WithEvents Label15 As Label
    Friend WithEvents txtF_CodBicolore As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents numF_PrezzoBicolore As NumericUpDown
    Friend WithEvents Label17 As Label
    Friend WithEvents txtF_Cod1Lato As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents numF_Prezzo1Lato As NumericUpDown
    Friend WithEvents Label19 As Label
    Friend WithEvents txtF_CodBase As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents numF_PrezzoBase As NumericUpDown
    Friend WithEvents chkPrezzoRiferimento As CheckBox
End Class
