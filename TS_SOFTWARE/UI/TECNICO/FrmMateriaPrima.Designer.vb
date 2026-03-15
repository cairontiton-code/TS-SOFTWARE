<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMateriaPrima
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMateriaPrima))
        Me.tsMP = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtRicercaMP = New System.Windows.Forms.DataGridView()
        Me.btnCercaMP = New System.Windows.Forms.Button()
        Me.txtCercaMP = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmbCentroCosti = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.chkPrezzoRiferimento = New System.Windows.Forms.CheckBox()
        Me.btnSalvaPrezzo = New System.Windows.Forms.Button()
        Me.numPrezzoStandard = New System.Windows.Forms.NumericUpDown()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtCodiceProfilo = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.lstFornitori = New System.Windows.Forms.ListBox()
        Me.btnFornRemove = New System.Windows.Forms.Button()
        Me.btnFornAdd = New System.Windows.Forms.Button()
        Me.btnFornCerca = New System.Windows.Forms.Button()
        Me.txtFornitoreSel = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.btnRimuoviImg = New System.Windows.Forms.Button()
        Me.chkAttivo = New System.Windows.Forms.CheckBox()
        Me.numGiacenza = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.btnCompPulisci = New System.Windows.Forms.Button()
        Me.btnCompSelezionaTutto = New System.Windows.Forms.Button()
        Me.btnCompRemove = New System.Windows.Forms.Button()
        Me.btnCompAdd = New System.Windows.Forms.Button()
        Me.btnCompCerca = New System.Windows.Forms.Button()
        Me.twCompatibilita = New System.Windows.Forms.TreeView()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.btnCatPulisci = New System.Windows.Forms.Button()
        Me.btnCatSelezionaTutto = New System.Windows.Forms.Button()
        Me.btnCatRemove = New System.Windows.Forms.Button()
        Me.btnCatAdd = New System.Windows.Forms.Button()
        Me.btnCatCerca = New System.Windows.Forms.Button()
        Me.twCategoriaMP = New System.Windows.Forms.TreeView()
        Me.btnCaricaImg = New System.Windows.Forms.Button()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtNote = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.numBancaleScatola = New System.Windows.Forms.NumericUpDown()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.numMinAcquisto = New System.Windows.Forms.NumericUpDown()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.numPeso = New System.Windows.Forms.NumericUpDown()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmbUM = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtDescFornitore = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDescrizione = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtCodFornitore = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCodice = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.picBarcode = New System.Windows.Forms.PictureBox()
        Me.picMP = New System.Windows.Forms.PictureBox()
        Me.tsbNuovo = New System.Windows.Forms.ToolStripButton()
        Me.tsbSalva = New System.Windows.Forms.ToolStripButton()
        Me.tsbElimina = New System.Windows.Forms.ToolStripButton()
        Me.tsbModificare = New System.Windows.Forms.ToolStripButton()
        Me.tsbEsci = New System.Windows.Forms.ToolStripButton()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.tsMP.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dtRicercaMP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.numPrezzoStandard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.numGiacenza, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.numBancaleScatola, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numMinAcquisto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numPeso, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBarcode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picMP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsMP
        '
        Me.tsMP.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsMP.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbNuovo, Me.ToolStripSeparator1, Me.tsbSalva, Me.ToolStripSeparator2, Me.tsbElimina, Me.ToolStripSeparator3, Me.tsbModificare, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsMP.Location = New System.Drawing.Point(0, 0)
        Me.tsMP.Name = "tsMP"
        Me.tsMP.Size = New System.Drawing.Size(1114, 27)
        Me.tsMP.TabIndex = 1
        Me.tsMP.Text = "ToolStrip1"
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtRicercaMP)
        Me.GroupBox1.Controls.Add(Me.btnCercaMP)
        Me.GroupBox1.Controls.Add(Me.txtCercaMP)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 39)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(390, 328)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ricerca MP"
        '
        'dtRicercaMP
        '
        Me.dtRicercaMP.AllowUserToAddRows = False
        Me.dtRicercaMP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtRicercaMP.Location = New System.Drawing.Point(6, 49)
        Me.dtRicercaMP.MultiSelect = False
        Me.dtRicercaMP.Name = "dtRicercaMP"
        Me.dtRicercaMP.ReadOnly = True
        Me.dtRicercaMP.RowHeadersVisible = False
        Me.dtRicercaMP.RowHeadersWidth = 51
        Me.dtRicercaMP.RowTemplate.Height = 24
        Me.dtRicercaMP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtRicercaMP.Size = New System.Drawing.Size(378, 273)
        Me.dtRicercaMP.TabIndex = 36
        '
        'btnCercaMP
        '
        Me.btnCercaMP.Location = New System.Drawing.Point(361, 21)
        Me.btnCercaMP.Name = "btnCercaMP"
        Me.btnCercaMP.Size = New System.Drawing.Size(23, 22)
        Me.btnCercaMP.TabIndex = 35
        Me.btnCercaMP.Text = "🔍"
        Me.btnCercaMP.UseVisualStyleBackColor = True
        '
        'txtCercaMP
        '
        Me.txtCercaMP.Location = New System.Drawing.Point(6, 21)
        Me.txtCercaMP.Name = "txtCercaMP"
        Me.txtCercaMP.Size = New System.Drawing.Size(349, 22)
        Me.txtCercaMP.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmbCentroCosti)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.chkPrezzoRiferimento)
        Me.GroupBox2.Controls.Add(Me.btnSalvaPrezzo)
        Me.GroupBox2.Controls.Add(Me.numPrezzoStandard)
        Me.GroupBox2.Controls.Add(Me.Label20)
        Me.GroupBox2.Controls.Add(Me.txtCodiceProfilo)
        Me.GroupBox2.Controls.Add(Me.Label19)
        Me.GroupBox2.Controls.Add(Me.lstFornitori)
        Me.GroupBox2.Controls.Add(Me.btnFornRemove)
        Me.GroupBox2.Controls.Add(Me.btnFornAdd)
        Me.GroupBox2.Controls.Add(Me.btnFornCerca)
        Me.GroupBox2.Controls.Add(Me.txtFornitoreSel)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 373)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(390, 256)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Fornitore"
        '
        'cmbCentroCosti
        '
        Me.cmbCentroCosti.FormattingEnabled = True
        Me.cmbCentroCosti.Location = New System.Drawing.Point(108, 223)
        Me.cmbCentroCosti.Name = "cmbCentroCosti"
        Me.cmbCentroCosti.Size = New System.Drawing.Size(203, 24)
        Me.cmbCentroCosti.TabIndex = 50
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(6, 231)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(96, 16)
        Me.Label10.TabIndex = 49
        Me.Label10.Text = "Centro di Costi:"
        '
        'chkPrezzoRiferimento
        '
        Me.chkPrezzoRiferimento.AutoSize = True
        Me.chkPrezzoRiferimento.Location = New System.Drawing.Point(9, 197)
        Me.chkPrezzoRiferimento.Name = "chkPrezzoRiferimento"
        Me.chkPrezzoRiferimento.Size = New System.Drawing.Size(308, 20)
        Me.chkPrezzoRiferimento.TabIndex = 48
        Me.chkPrezzoRiferimento.Text = "Usa questo fornitore come prezzo di riferimento"
        Me.chkPrezzoRiferimento.UseVisualStyleBackColor = True
        '
        'btnSalvaPrezzo
        '
        Me.btnSalvaPrezzo.Location = New System.Drawing.Point(261, 161)
        Me.btnSalvaPrezzo.Name = "btnSalvaPrezzo"
        Me.btnSalvaPrezzo.Size = New System.Drawing.Size(123, 22)
        Me.btnSalvaPrezzo.TabIndex = 47
        Me.btnSalvaPrezzo.Text = "Salva Prezzo fornitore"
        Me.btnSalvaPrezzo.UseVisualStyleBackColor = True
        '
        'numPrezzoStandard
        '
        Me.numPrezzoStandard.DecimalPlaces = 2
        Me.numPrezzoStandard.Location = New System.Drawing.Point(9, 161)
        Me.numPrezzoStandard.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numPrezzoStandard.Name = "numPrezzoStandard"
        Me.numPrezzoStandard.Size = New System.Drawing.Size(120, 22)
        Me.numPrezzoStandard.TabIndex = 43
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(6, 142)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(109, 16)
        Me.Label20.TabIndex = 44
        Me.Label20.Text = "Prezzo Standard:"
        '
        'txtCodiceProfilo
        '
        Me.txtCodiceProfilo.Location = New System.Drawing.Point(135, 161)
        Me.txtCodiceProfilo.Name = "txtCodiceProfilo"
        Me.txtCodiceProfilo.Size = New System.Drawing.Size(118, 22)
        Me.txtCodiceProfilo.TabIndex = 45
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(135, 142)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(94, 16)
        Me.Label19.TabIndex = 46
        Me.Label19.Text = "Codice Profilo:"
        '
        'lstFornitori
        '
        Me.lstFornitori.FormattingEnabled = True
        Me.lstFornitori.ItemHeight = 16
        Me.lstFornitori.Location = New System.Drawing.Point(6, 49)
        Me.lstFornitori.Name = "lstFornitori"
        Me.lstFornitori.Size = New System.Drawing.Size(349, 84)
        Me.lstFornitori.TabIndex = 42
        '
        'btnFornRemove
        '
        Me.btnFornRemove.Location = New System.Drawing.Point(361, 105)
        Me.btnFornRemove.Name = "btnFornRemove"
        Me.btnFornRemove.Size = New System.Drawing.Size(23, 22)
        Me.btnFornRemove.TabIndex = 41
        Me.btnFornRemove.Text = "-"
        Me.btnFornRemove.UseVisualStyleBackColor = True
        '
        'btnFornAdd
        '
        Me.btnFornAdd.Location = New System.Drawing.Point(361, 77)
        Me.btnFornAdd.Name = "btnFornAdd"
        Me.btnFornAdd.Size = New System.Drawing.Size(23, 22)
        Me.btnFornAdd.TabIndex = 40
        Me.btnFornAdd.Text = "+"
        Me.btnFornAdd.UseVisualStyleBackColor = True
        '
        'btnFornCerca
        '
        Me.btnFornCerca.Location = New System.Drawing.Point(361, 49)
        Me.btnFornCerca.Name = "btnFornCerca"
        Me.btnFornCerca.Size = New System.Drawing.Size(23, 22)
        Me.btnFornCerca.TabIndex = 39
        Me.btnFornCerca.Text = "🔍"
        Me.btnFornCerca.UseVisualStyleBackColor = True
        '
        'txtFornitoreSel
        '
        Me.txtFornitoreSel.Location = New System.Drawing.Point(6, 21)
        Me.txtFornitoreSel.Name = "txtFornitoreSel"
        Me.txtFornitoreSel.ReadOnly = True
        Me.txtFornitoreSel.Size = New System.Drawing.Size(377, 22)
        Me.txtFornitoreSel.TabIndex = 38
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnRimuoviImg)
        Me.GroupBox3.Controls.Add(Me.chkAttivo)
        Me.GroupBox3.Controls.Add(Me.numGiacenza)
        Me.GroupBox3.Controls.Add(Me.GroupBox5)
        Me.GroupBox3.Controls.Add(Me.GroupBox4)
        Me.GroupBox3.Controls.Add(Me.picBarcode)
        Me.GroupBox3.Controls.Add(Me.btnCaricaImg)
        Me.GroupBox3.Controls.Add(Me.picMP)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.txtNote)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.numBancaleScatola)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.numMinAcquisto)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.numPeso)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.cmbUM)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.txtDescFornitore)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.txtDescrizione)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.txtCodFornitore)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.txtCodice)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Location = New System.Drawing.Point(408, 39)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(701, 590)
        Me.GroupBox3.TabIndex = 4
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Anagrafe Materia Prima"
        '
        'btnRimuoviImg
        '
        Me.btnRimuoviImg.Location = New System.Drawing.Point(461, 48)
        Me.btnRimuoviImg.Name = "btnRimuoviImg"
        Me.btnRimuoviImg.Size = New System.Drawing.Size(23, 22)
        Me.btnRimuoviImg.TabIndex = 63
        Me.btnRimuoviImg.Text = "...."
        Me.btnRimuoviImg.UseVisualStyleBackColor = True
        '
        'chkAttivo
        '
        Me.chkAttivo.AutoSize = True
        Me.chkAttivo.Location = New System.Drawing.Point(334, 20)
        Me.chkAttivo.Name = "chkAttivo"
        Me.chkAttivo.Size = New System.Drawing.Size(62, 20)
        Me.chkAttivo.TabIndex = 62
        Me.chkAttivo.Text = "Attivo"
        Me.chkAttivo.UseVisualStyleBackColor = True
        '
        'numGiacenza
        '
        Me.numGiacenza.DecimalPlaces = 2
        Me.numGiacenza.Location = New System.Drawing.Point(122, 190)
        Me.numGiacenza.Name = "numGiacenza"
        Me.numGiacenza.Size = New System.Drawing.Size(105, 22)
        Me.numGiacenza.TabIndex = 61
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.btnCompPulisci)
        Me.GroupBox5.Controls.Add(Me.btnCompSelezionaTutto)
        Me.GroupBox5.Controls.Add(Me.btnCompRemove)
        Me.GroupBox5.Controls.Add(Me.btnCompAdd)
        Me.GroupBox5.Controls.Add(Me.btnCompCerca)
        Me.GroupBox5.Controls.Add(Me.twCompatibilita)
        Me.GroupBox5.Location = New System.Drawing.Point(353, 334)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(339, 251)
        Me.GroupBox5.TabIndex = 60
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Compatibilità"
        '
        'btnCompPulisci
        '
        Me.btnCompPulisci.Location = New System.Drawing.Point(180, 223)
        Me.btnCompPulisci.Name = "btnCompPulisci"
        Me.btnCompPulisci.Size = New System.Drawing.Size(124, 24)
        Me.btnCompPulisci.TabIndex = 52
        Me.btnCompPulisci.Text = "Pulisci"
        Me.btnCompPulisci.UseVisualStyleBackColor = True
        '
        'btnCompSelezionaTutto
        '
        Me.btnCompSelezionaTutto.Location = New System.Drawing.Point(6, 223)
        Me.btnCompSelezionaTutto.Name = "btnCompSelezionaTutto"
        Me.btnCompSelezionaTutto.Size = New System.Drawing.Size(124, 24)
        Me.btnCompSelezionaTutto.TabIndex = 51
        Me.btnCompSelezionaTutto.Text = "Seleziona Tutto "
        Me.btnCompSelezionaTutto.UseVisualStyleBackColor = True
        '
        'btnCompRemove
        '
        Me.btnCompRemove.Location = New System.Drawing.Point(310, 76)
        Me.btnCompRemove.Name = "btnCompRemove"
        Me.btnCompRemove.Size = New System.Drawing.Size(23, 22)
        Me.btnCompRemove.TabIndex = 50
        Me.btnCompRemove.Text = "-"
        Me.btnCompRemove.UseVisualStyleBackColor = True
        '
        'btnCompAdd
        '
        Me.btnCompAdd.Location = New System.Drawing.Point(310, 48)
        Me.btnCompAdd.Name = "btnCompAdd"
        Me.btnCompAdd.Size = New System.Drawing.Size(23, 22)
        Me.btnCompAdd.TabIndex = 49
        Me.btnCompAdd.Text = "+"
        Me.btnCompAdd.UseVisualStyleBackColor = True
        '
        'btnCompCerca
        '
        Me.btnCompCerca.Location = New System.Drawing.Point(310, 20)
        Me.btnCompCerca.Name = "btnCompCerca"
        Me.btnCompCerca.Size = New System.Drawing.Size(23, 22)
        Me.btnCompCerca.TabIndex = 48
        Me.btnCompCerca.Text = "🔍"
        Me.btnCompCerca.UseVisualStyleBackColor = True
        '
        'twCompatibilita
        '
        Me.twCompatibilita.Location = New System.Drawing.Point(6, 21)
        Me.twCompatibilita.Name = "twCompatibilita"
        Me.twCompatibilita.Size = New System.Drawing.Size(298, 196)
        Me.twCompatibilita.TabIndex = 47
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.btnCatPulisci)
        Me.GroupBox4.Controls.Add(Me.btnCatSelezionaTutto)
        Me.GroupBox4.Controls.Add(Me.btnCatRemove)
        Me.GroupBox4.Controls.Add(Me.btnCatAdd)
        Me.GroupBox4.Controls.Add(Me.btnCatCerca)
        Me.GroupBox4.Controls.Add(Me.twCategoriaMP)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 333)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(339, 251)
        Me.GroupBox4.TabIndex = 59
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Categoria MP"
        '
        'btnCatPulisci
        '
        Me.btnCatPulisci.Location = New System.Drawing.Point(180, 224)
        Me.btnCatPulisci.Name = "btnCatPulisci"
        Me.btnCatPulisci.Size = New System.Drawing.Size(124, 24)
        Me.btnCatPulisci.TabIndex = 46
        Me.btnCatPulisci.Text = "Pulisci"
        Me.btnCatPulisci.UseVisualStyleBackColor = True
        '
        'btnCatSelezionaTutto
        '
        Me.btnCatSelezionaTutto.Location = New System.Drawing.Point(6, 224)
        Me.btnCatSelezionaTutto.Name = "btnCatSelezionaTutto"
        Me.btnCatSelezionaTutto.Size = New System.Drawing.Size(124, 24)
        Me.btnCatSelezionaTutto.TabIndex = 45
        Me.btnCatSelezionaTutto.Text = "Seleziona Tutto "
        Me.btnCatSelezionaTutto.UseVisualStyleBackColor = True
        '
        'btnCatRemove
        '
        Me.btnCatRemove.Location = New System.Drawing.Point(310, 77)
        Me.btnCatRemove.Name = "btnCatRemove"
        Me.btnCatRemove.Size = New System.Drawing.Size(23, 22)
        Me.btnCatRemove.TabIndex = 44
        Me.btnCatRemove.Text = "-"
        Me.btnCatRemove.UseVisualStyleBackColor = True
        '
        'btnCatAdd
        '
        Me.btnCatAdd.Location = New System.Drawing.Point(310, 49)
        Me.btnCatAdd.Name = "btnCatAdd"
        Me.btnCatAdd.Size = New System.Drawing.Size(23, 22)
        Me.btnCatAdd.TabIndex = 43
        Me.btnCatAdd.Text = "+"
        Me.btnCatAdd.UseVisualStyleBackColor = True
        '
        'btnCatCerca
        '
        Me.btnCatCerca.Location = New System.Drawing.Point(310, 21)
        Me.btnCatCerca.Name = "btnCatCerca"
        Me.btnCatCerca.Size = New System.Drawing.Size(23, 22)
        Me.btnCatCerca.TabIndex = 42
        Me.btnCatCerca.Text = "🔍"
        Me.btnCatCerca.UseVisualStyleBackColor = True
        '
        'twCategoriaMP
        '
        Me.twCategoriaMP.CheckBoxes = True
        Me.twCategoriaMP.Location = New System.Drawing.Point(6, 22)
        Me.twCategoriaMP.Name = "twCategoriaMP"
        Me.twCategoriaMP.Size = New System.Drawing.Size(298, 196)
        Me.twCategoriaMP.TabIndex = 0
        '
        'btnCaricaImg
        '
        Me.btnCaricaImg.Location = New System.Drawing.Point(461, 20)
        Me.btnCaricaImg.Name = "btnCaricaImg"
        Me.btnCaricaImg.Size = New System.Drawing.Size(23, 22)
        Me.btnCaricaImg.TabIndex = 57
        Me.btnCaricaImg.Text = "...."
        Me.btnCaricaImg.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(49, 196)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(67, 16)
        Me.Label11.TabIndex = 54
        Me.Label11.Text = "Giacenza:"
        '
        'txtNote
        '
        Me.txtNote.Location = New System.Drawing.Point(122, 218)
        Me.txtNote.Multiline = True
        Me.txtNote.Name = "txtNote"
        Me.txtNote.Size = New System.Drawing.Size(319, 76)
        Me.txtNote.TabIndex = 53
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(77, 218)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(39, 16)
        Me.Label9.TabIndex = 52
        Me.Label9.Text = "Note:"
        '
        'numBancaleScatola
        '
        Me.numBancaleScatola.DecimalPlaces = 2
        Me.numBancaleScatola.Location = New System.Drawing.Point(353, 162)
        Me.numBancaleScatola.Name = "numBancaleScatola"
        Me.numBancaleScatola.Size = New System.Drawing.Size(131, 22)
        Me.numBancaleScatola.TabIndex = 51
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(235, 168)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(110, 16)
        Me.Label8.TabIndex = 50
        Me.Label8.Text = "Bancale/Scatola:"
        '
        'numMinAcquisto
        '
        Me.numMinAcquisto.DecimalPlaces = 2
        Me.numMinAcquisto.Location = New System.Drawing.Point(122, 162)
        Me.numMinAcquisto.Name = "numMinAcquisto"
        Me.numMinAcquisto.Size = New System.Drawing.Size(105, 22)
        Me.numMinAcquisto.TabIndex = 49
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(28, 168)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(88, 16)
        Me.Label7.TabIndex = 48
        Me.Label7.Text = "Min. acquisto:"
        '
        'numPeso
        '
        Me.numPeso.DecimalPlaces = 3
        Me.numPeso.Location = New System.Drawing.Point(353, 132)
        Me.numPeso.Name = "numPeso"
        Me.numPeso.Size = New System.Drawing.Size(131, 22)
        Me.numPeso.TabIndex = 47
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(303, 138)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(42, 16)
        Me.Label6.TabIndex = 46
        Me.Label6.Text = "Peso:"
        '
        'cmbUM
        '
        Me.cmbUM.FormattingEnabled = True
        Me.cmbUM.Location = New System.Drawing.Point(122, 132)
        Me.cmbUM.Name = "cmbUM"
        Me.cmbUM.Size = New System.Drawing.Size(131, 24)
        Me.cmbUM.TabIndex = 45
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(85, 140)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(31, 16)
        Me.Label5.TabIndex = 44
        Me.Label5.Text = "UM:"
        '
        'txtDescFornitore
        '
        Me.txtDescFornitore.Location = New System.Drawing.Point(122, 104)
        Me.txtDescFornitore.Name = "txtDescFornitore"
        Me.txtDescFornitore.Size = New System.Drawing.Size(362, 22)
        Me.txtDescFornitore.TabIndex = 43
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(15, 110)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(101, 16)
        Me.Label4.TabIndex = 42
        Me.Label4.Text = "Desc. Fornitore:"
        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location = New System.Drawing.Point(122, 76)
        Me.txtDescrizione.Name = "txtDescrizione"
        Me.txtDescrizione.Size = New System.Drawing.Size(362, 22)
        Me.txtDescrizione.TabIndex = 41
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(35, 82)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 16)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "Descrizione:"
        '
        'txtCodFornitore
        '
        Me.txtCodFornitore.Location = New System.Drawing.Point(122, 48)
        Me.txtCodFornitore.Name = "txtCodFornitore"
        Me.txtCodFornitore.Size = New System.Drawing.Size(97, 22)
        Me.txtCodFornitore.TabIndex = 39
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(22, 54)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(94, 16)
        Me.Label2.TabIndex = 38
        Me.Label2.Text = "Cod. Fornitore:"
        '
        'txtCodice
        '
        Me.txtCodice.Location = New System.Drawing.Point(122, 20)
        Me.txtCodice.Name = "txtCodice"
        Me.txtCodice.ReadOnly = True
        Me.txtCodice.Size = New System.Drawing.Size(97, 22)
        Me.txtCodice.TabIndex = 37
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(63, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Codice:"
        '
        'picBarcode
        '
        Me.picBarcode.BackColor = System.Drawing.Color.White
        Me.picBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picBarcode.Location = New System.Drawing.Point(490, 218)
        Me.picBarcode.Name = "picBarcode"
        Me.picBarcode.Size = New System.Drawing.Size(205, 76)
        Me.picBarcode.TabIndex = 58
        Me.picBarcode.TabStop = False
        '
        'picMP
        '
        Me.picMP.BackColor = System.Drawing.Color.White
        Me.picMP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picMP.Location = New System.Drawing.Point(490, 20)
        Me.picMP.Name = "picMP"
        Me.picMP.Size = New System.Drawing.Size(205, 192)
        Me.picMP.TabIndex = 56
        Me.picMP.TabStop = False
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
        'tsbSalva
        '
        Me.tsbSalva.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbSalva.Image = CType(resources.GetObject("tsbSalva.Image"), System.Drawing.Image)
        Me.tsbSalva.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbSalva.Name = "tsbSalva"
        Me.tsbSalva.Size = New System.Drawing.Size(29, 24)
        Me.tsbSalva.Text = "Salva"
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
        'tsbModificare
        '
        Me.tsbModificare.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbModificare.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_modificare_48
        Me.tsbModificare.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbModificare.Name = "tsbModificare"
        Me.tsbModificare.Size = New System.Drawing.Size(29, 24)
        Me.tsbModificare.Text = "Modificare"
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
        'FrmMateriaPrima
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1114, 634)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.tsMP)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMateriaPrima"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Anagrafe Materia Prima"
        Me.tsMP.ResumeLayout(False)
        Me.tsMP.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dtRicercaMP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.numPrezzoStandard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.numGiacenza, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.numBancaleScatola, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numMinAcquisto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numPeso, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBarcode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picMP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsMP As ToolStrip
    Friend WithEvents tsbNuovo As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsbSalva As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents tsbElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents tsbModificare As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tsbEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCercaMP As TextBox
    Friend WithEvents dtRicercaMP As DataGridView
    Friend WithEvents btnCercaMP As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstFornitori As ListBox
    Friend WithEvents btnFornRemove As Button
    Friend WithEvents btnFornAdd As Button
    Friend WithEvents btnFornCerca As Button
    Friend WithEvents txtFornitoreSel As TextBox
    Friend WithEvents chkPrezzoRiferimento As CheckBox
    Friend WithEvents btnSalvaPrezzo As Button
    Friend WithEvents numPrezzoStandard As NumericUpDown
    Friend WithEvents Label20 As Label
    Friend WithEvents txtCodiceProfilo As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtDescFornitore As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDescrizione As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCodFornitore As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCodice As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbCentroCosti As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtNote As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents numBancaleScatola As NumericUpDown
    Friend WithEvents Label8 As Label
    Friend WithEvents numMinAcquisto As NumericUpDown
    Friend WithEvents Label7 As Label
    Friend WithEvents numPeso As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbUM As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents picBarcode As PictureBox
    Friend WithEvents btnCaricaImg As Button
    Friend WithEvents picMP As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents btnCatPulisci As Button
    Friend WithEvents btnCatSelezionaTutto As Button
    Friend WithEvents btnCatRemove As Button
    Friend WithEvents btnCatAdd As Button
    Friend WithEvents btnCatCerca As Button
    Friend WithEvents twCategoriaMP As TreeView
    Friend WithEvents btnCompPulisci As Button
    Friend WithEvents btnCompSelezionaTutto As Button
    Friend WithEvents btnCompRemove As Button
    Friend WithEvents btnCompAdd As Button
    Friend WithEvents btnCompCerca As Button
    Friend WithEvents twCompatibilita As TreeView
    Friend WithEvents numGiacenza As NumericUpDown
    Friend WithEvents chkAttivo As CheckBox
    Friend WithEvents btnRimuoviImg As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
End Class
