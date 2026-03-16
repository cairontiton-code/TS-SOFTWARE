<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmComposizioneProfilo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmComposizioneProfilo))
        Me.tsMP = New System.Windows.Forms.ToolStrip()
        Me.tsbNuovo = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbSalva = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnElimina = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnModifica = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnEsci = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbRicerca = New System.Windows.Forms.ToolStripButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtLista = New System.Windows.Forms.DataGridView()
        Me.txtCerca = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.tabProfilo = New System.Windows.Forms.TabControl()
        Me.tpDatiBase = New System.Windows.Forms.TabPage()
        Me.tlpDatiBase = New System.Windows.Forms.TableLayoutPanel()
        Me.pDatiBaseTop = New System.Windows.Forms.Panel()
        Me.picDxf = New System.Windows.Forms.PictureBox()
        Me.picProfilo = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNomeCertificato = New System.Windows.Forms.TextBox()
        Me.btnCertificato = New System.Windows.Forms.Button()
        Me.txtTrasmittanza = New System.Windows.Forms.TextBox()
        Me.lblTrasmittanza = New System.Windows.Forms.Label()
        Me.txtCodiceManuale = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbG4 = New System.Windows.Forms.ComboBox()
        Me.cmbG3 = New System.Windows.Forms.ComboBox()
        Me.cmbG2 = New System.Windows.Forms.ComboBox()
        Me.chkAttivo = New System.Windows.Forms.CheckBox()
        Me.cmbG1 = New System.Windows.Forms.ComboBox()
        Me.lblGruppo = New System.Windows.Forms.Label()
        Me.txtDescrizione = New System.Windows.Forms.TextBox()
        Me.lblDescrizione = New System.Windows.Forms.Label()
        Me.txtCodice = New System.Windows.Forms.TextBox()
        Me.lblId = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.chkAccopia = New System.Windows.Forms.CheckBox()
        Me.chkRiceveProfAccopiatore = New System.Windows.Forms.CheckBox()
        Me.tpMisureTecniche = New System.Windows.Forms.TabPage()
        Me.lblODesc = New System.Windows.Forms.Label()
        Me.numO = New System.Windows.Forms.NumericUpDown()
        Me.lblO = New System.Windows.Forms.Label()
        Me.lblNDesc = New System.Windows.Forms.Label()
        Me.numN = New System.Windows.Forms.NumericUpDown()
        Me.lblN = New System.Windows.Forms.Label()
        Me.lblMDesc = New System.Windows.Forms.Label()
        Me.numM = New System.Windows.Forms.NumericUpDown()
        Me.lblM = New System.Windows.Forms.Label()
        Me.lblLDesc = New System.Windows.Forms.Label()
        Me.numL = New System.Windows.Forms.NumericUpDown()
        Me.lblL = New System.Windows.Forms.Label()
        Me.lblKDesc = New System.Windows.Forms.Label()
        Me.numK = New System.Windows.Forms.NumericUpDown()
        Me.lblK = New System.Windows.Forms.Label()
        Me.lblJDesc = New System.Windows.Forms.Label()
        Me.numJ = New System.Windows.Forms.NumericUpDown()
        Me.lblJ = New System.Windows.Forms.Label()
        Me.lblIDesc = New System.Windows.Forms.Label()
        Me.numI = New System.Windows.Forms.NumericUpDown()
        Me.lblI = New System.Windows.Forms.Label()
        Me.lblHDesc = New System.Windows.Forms.Label()
        Me.numH = New System.Windows.Forms.NumericUpDown()
        Me.lblH = New System.Windows.Forms.Label()
        Me.lblD1Desc = New System.Windows.Forms.Label()
        Me.numD1 = New System.Windows.Forms.NumericUpDown()
        Me.lblD1 = New System.Windows.Forms.Label()
        Me.cmbTipoTelaioMisure = New System.Windows.Forms.ComboBox()
        Me.lblTipoTelaio = New System.Windows.Forms.Label()
        Me.lblGDesc = New System.Windows.Forms.Label()
        Me.lblFDesc = New System.Windows.Forms.Label()
        Me.lblEDesc = New System.Windows.Forms.Label()
        Me.lblDDesc = New System.Windows.Forms.Label()
        Me.lblCDesc = New System.Windows.Forms.Label()
        Me.lblBDesc = New System.Windows.Forms.Label()
        Me.lblADesc = New System.Windows.Forms.Label()
        Me.numG = New System.Windows.Forms.NumericUpDown()
        Me.lblG = New System.Windows.Forms.Label()
        Me.numF = New System.Windows.Forms.NumericUpDown()
        Me.lblF = New System.Windows.Forms.Label()
        Me.numE = New System.Windows.Forms.NumericUpDown()
        Me.lblE = New System.Windows.Forms.Label()
        Me.numD = New System.Windows.Forms.NumericUpDown()
        Me.lblD = New System.Windows.Forms.Label()
        Me.numC = New System.Windows.Forms.NumericUpDown()
        Me.lblC = New System.Windows.Forms.Label()
        Me.numB = New System.Windows.Forms.NumericUpDown()
        Me.lblB = New System.Windows.Forms.Label()
        Me.numA = New System.Windows.Forms.NumericUpDown()
        Me.lblA = New System.Windows.Forms.Label()
        Me.picSezione = New System.Windows.Forms.PictureBox()
        Me.tpComposizioneProfilo = New System.Windows.Forms.TabPage()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSalvaTuttoTaglio = New System.Windows.Forms.Button()
        Me.TabTaglioComponenti = New System.Windows.Forms.TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.TabPage6 = New System.Windows.Forms.TabPage()
        Me.TabPage7 = New System.Windows.Forms.TabPage()
        Me.TabPage8 = New System.Windows.Forms.TabPage()
        Me.TabPage9 = New System.Windows.Forms.TabPage()
        Me.TabPage10 = New System.Windows.Forms.TabPage()
        Me.TabPage11 = New System.Windows.Forms.TabPage()
        Me.TabPage12 = New System.Windows.Forms.TabPage()
        Me.TabPage13 = New System.Windows.Forms.TabPage()
        Me.TabPage14 = New System.Windows.Forms.TabPage()
        Me.TabPage15 = New System.Windows.Forms.TabPage()
        Me.tsbSalvacomp = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.dtComponentiTaglio = New System.Windows.Forms.DataGridView()
        Me.picRimuovereProfiloInGriglia = New System.Windows.Forms.PictureBox()
        Me.picAggiungiProfiloInGriglia = New System.Windows.Forms.PictureBox()
        Me.picRicercaProfiloBase = New System.Windows.Forms.PictureBox()
        Me.txtProfiloBaseSel = New System.Windows.Forms.TextBox()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.GroupBox15 = New System.Windows.Forms.GroupBox()
        Me.btnSalvaMP = New System.Windows.Forms.Button()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.dtComposizioneMP = New System.Windows.Forms.DataGridView()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnAddMP = New System.Windows.Forms.PictureBox()
        Me.btnCercaMP = New System.Windows.Forms.PictureBox()
        Me.txtMPadd = New System.Windows.Forms.TextBox()
        Me.tpLavorazioni = New System.Windows.Forms.TabPage()
        Me.GroupBox16 = New System.Windows.Forms.GroupBox()
        Me.btnSalvaLav = New System.Windows.Forms.Button()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.dtComposizioneLav = New System.Windows.Forms.DataGridView()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnAddLav = New System.Windows.Forms.PictureBox()
        Me.btnCercaLav = New System.Windows.Forms.PictureBox()
        Me.txtLavAdd = New System.Windows.Forms.TextBox()
        Me.Guarnizione = New System.Windows.Forms.Label()
        Me.numC1 = New System.Windows.Forms.NumericUpDown()
        Me.lblC1 = New System.Windows.Forms.Label()
        Me.cmbGuarnizione = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tsMP.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dtLista, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.tabProfilo.SuspendLayout()
        Me.tpDatiBase.SuspendLayout()
        Me.tlpDatiBase.SuspendLayout()
        Me.pDatiBaseTop.SuspendLayout()
        CType(Me.picDxf, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProfilo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.tpMisureTecniche.SuspendLayout()
        CType(Me.numO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numK, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numJ, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numD1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numF, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numB, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picSezione, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tpComposizioneProfilo.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.TabTaglioComponenti.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        CType(Me.dtComponentiTaglio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRimuovereProfiloInGriglia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picAggiungiProfiloInGriglia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRicercaProfiloBase, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox15.SuspendLayout()
        CType(Me.dtComposizioneMP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddMP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCercaMP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tpLavorazioni.SuspendLayout()
        Me.GroupBox16.SuspendLayout()
        CType(Me.dtComposizioneLav, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddLav, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCercaLav, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numC1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsMP
        '
        Me.tsMP.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsMP.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbNuovo, Me.ToolStripSeparator1, Me.tsbSalva, Me.ToolStripSeparator2, Me.btnElimina, Me.ToolStripSeparator3, Me.btnModifica, Me.ToolStripSeparator4, Me.btnEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsMP.Location = New System.Drawing.Point(0, 0)
        Me.tsMP.Name = "tsMP"
        Me.tsMP.Size = New System.Drawing.Size(1924, 27)
        Me.tsMP.TabIndex = 2
        Me.tsMP.Text = "ToolStrip1"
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
        'btnModifica
        '
        Me.btnModifica.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnModifica.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_modificare_48
        Me.btnModifica.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnModifica.Name = "btnModifica"
        Me.btnModifica.Size = New System.Drawing.Size(29, 24)
        Me.btnModifica.Text = "Modificare"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 27)
        '
        'btnEsci
        '
        Me.btnEsci.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.btnEsci.Image = CType(resources.GetObject("btnEsci.Image"), System.Drawing.Image)
        Me.btnEsci.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEsci.Name = "btnEsci"
        Me.btnEsci.Size = New System.Drawing.Size(29, 24)
        Me.btnEsci.Text = "Esci"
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtLista)
        Me.GroupBox1.Controls.Add(Me.txtCerca)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(694, 1022)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Cerca"
        '
        'dtLista
        '
        Me.dtLista.AllowUserToAddRows = False
        Me.dtLista.AllowUserToDeleteRows = False
        Me.dtLista.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dtLista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtLista.Location = New System.Drawing.Point(3, 55)
        Me.dtLista.MultiSelect = False
        Me.dtLista.Name = "dtLista"
        Me.dtLista.ReadOnly = True
        Me.dtLista.RowHeadersVisible = False
        Me.dtLista.RowHeadersWidth = 51
        Me.dtLista.RowTemplate.Height = 24
        Me.dtLista.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtLista.Size = New System.Drawing.Size(688, 964)
        Me.dtLista.TabIndex = 2
        '
        'txtCerca
        '
        Me.txtCerca.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCerca.Location = New System.Drawing.Point(6, 21)
        Me.txtCerca.Name = "txtCerca"
        Me.txtCerca.Size = New System.Drawing.Size(682, 22)
        Me.txtCerca.TabIndex = 1
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 700.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.GroupBox2, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 27)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1924, 1028)
        Me.TableLayoutPanel1.TabIndex = 5
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.tabProfilo)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(703, 3)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1218, 1022)
        Me.GroupBox2.TabIndex = 4
        Me.GroupBox2.TabStop = False
        '
        'tabProfilo
        '
        Me.tabProfilo.Controls.Add(Me.tpDatiBase)
        Me.tabProfilo.Controls.Add(Me.tpMisureTecniche)
        Me.tabProfilo.Controls.Add(Me.tpComposizioneProfilo)
        Me.tabProfilo.Controls.Add(Me.TabPage1)
        Me.tabProfilo.Controls.Add(Me.tpLavorazioni)
        Me.tabProfilo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabProfilo.Location = New System.Drawing.Point(3, 18)
        Me.tabProfilo.Name = "tabProfilo"
        Me.tabProfilo.SelectedIndex = 0
        Me.tabProfilo.Size = New System.Drawing.Size(1212, 1001)
        Me.tabProfilo.TabIndex = 2
        '
        'tpDatiBase
        '
        Me.tpDatiBase.Controls.Add(Me.tlpDatiBase)
        Me.tpDatiBase.Location = New System.Drawing.Point(4, 25)
        Me.tpDatiBase.Name = "tpDatiBase"
        Me.tpDatiBase.Padding = New System.Windows.Forms.Padding(3)
        Me.tpDatiBase.Size = New System.Drawing.Size(1204, 972)
        Me.tpDatiBase.TabIndex = 0
        Me.tpDatiBase.Text = "Dati Base"
        Me.tpDatiBase.UseVisualStyleBackColor = True
        '
        'tlpDatiBase
        '
        Me.tlpDatiBase.ColumnCount = 1
        Me.tlpDatiBase.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDatiBase.Controls.Add(Me.pDatiBaseTop, 0, 0)
        Me.tlpDatiBase.Controls.Add(Me.GroupBox3, 0, 1)
        Me.tlpDatiBase.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDatiBase.Location = New System.Drawing.Point(3, 3)
        Me.tlpDatiBase.Name = "tlpDatiBase"
        Me.tlpDatiBase.RowCount = 2
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpDatiBase.Size = New System.Drawing.Size(1198, 966)
        Me.tlpDatiBase.TabIndex = 0
        '
        'pDatiBaseTop
        '
        Me.pDatiBaseTop.Controls.Add(Me.cmbGuarnizione)
        Me.pDatiBaseTop.Controls.Add(Me.Label3)
        Me.pDatiBaseTop.Controls.Add(Me.picDxf)
        Me.pDatiBaseTop.Controls.Add(Me.picProfilo)
        Me.pDatiBaseTop.Controls.Add(Me.Label2)
        Me.pDatiBaseTop.Controls.Add(Me.txtNomeCertificato)
        Me.pDatiBaseTop.Controls.Add(Me.btnCertificato)
        Me.pDatiBaseTop.Controls.Add(Me.txtTrasmittanza)
        Me.pDatiBaseTop.Controls.Add(Me.lblTrasmittanza)
        Me.pDatiBaseTop.Controls.Add(Me.txtCodiceManuale)
        Me.pDatiBaseTop.Controls.Add(Me.Label1)
        Me.pDatiBaseTop.Controls.Add(Me.cmbG4)
        Me.pDatiBaseTop.Controls.Add(Me.cmbG3)
        Me.pDatiBaseTop.Controls.Add(Me.cmbG2)
        Me.pDatiBaseTop.Controls.Add(Me.chkAttivo)
        Me.pDatiBaseTop.Controls.Add(Me.cmbG1)
        Me.pDatiBaseTop.Controls.Add(Me.lblGruppo)
        Me.pDatiBaseTop.Controls.Add(Me.txtDescrizione)
        Me.pDatiBaseTop.Controls.Add(Me.lblDescrizione)
        Me.pDatiBaseTop.Controls.Add(Me.txtCodice)
        Me.pDatiBaseTop.Controls.Add(Me.lblId)
        Me.pDatiBaseTop.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pDatiBaseTop.Location = New System.Drawing.Point(3, 3)
        Me.pDatiBaseTop.Name = "pDatiBaseTop"
        Me.pDatiBaseTop.Padding = New System.Windows.Forms.Padding(10)
        Me.pDatiBaseTop.Size = New System.Drawing.Size(1192, 214)
        Me.pDatiBaseTop.TabIndex = 0
        '
        'picDxf
        '
        Me.picDxf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picDxf.Location = New System.Drawing.Point(1092, 6)
        Me.picDxf.Name = "picDxf"
        Me.picDxf.Size = New System.Drawing.Size(200, 200)
        Me.picDxf.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picDxf.TabIndex = 25
        Me.picDxf.TabStop = False
        '
        'picProfilo
        '
        Me.picProfilo.Location = New System.Drawing.Point(847, 6)
        Me.picProfilo.Name = "picProfilo"
        Me.picProfilo.Size = New System.Drawing.Size(200, 200)
        Me.picProfilo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picProfilo.TabIndex = 24
        Me.picProfilo.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(166, 125)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 16)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = " (W/m²K):"
        '
        'txtNomeCertificato
        '
        Me.txtNomeCertificato.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtNomeCertificato.Location = New System.Drawing.Point(384, 121)
        Me.txtNomeCertificato.Name = "txtNomeCertificato"
        Me.txtNomeCertificato.ReadOnly = True
        Me.txtNomeCertificato.Size = New System.Drawing.Size(448, 22)
        Me.txtNomeCertificato.TabIndex = 22
        '
        'btnCertificato
        '
        Me.btnCertificato.Location = New System.Drawing.Point(236, 121)
        Me.btnCertificato.Name = "btnCertificato"
        Me.btnCertificato.Size = New System.Drawing.Size(142, 23)
        Me.btnCertificato.TabIndex = 21
        Me.btnCertificato.Text = "Carica certificato..."
        Me.btnCertificato.UseVisualStyleBackColor = True
        '
        'txtTrasmittanza
        '
        Me.txtTrasmittanza.Location = New System.Drawing.Point(97, 122)
        Me.txtTrasmittanza.Name = "txtTrasmittanza"
        Me.txtTrasmittanza.Size = New System.Drawing.Size(63, 22)
        Me.txtTrasmittanza.TabIndex = 20
        '
        'lblTrasmittanza
        '
        Me.lblTrasmittanza.AutoSize = True
        Me.lblTrasmittanza.Location = New System.Drawing.Point(4, 124)
        Me.lblTrasmittanza.Name = "lblTrasmittanza"
        Me.lblTrasmittanza.Size = New System.Drawing.Size(87, 16)
        Me.lblTrasmittanza.TabIndex = 19
        Me.lblTrasmittanza.Text = "Trasmittanza:"
        '
        'txtCodiceManuale
        '
        Me.txtCodiceManuale.Location = New System.Drawing.Point(97, 30)
        Me.txtCodiceManuale.Name = "txtCodiceManuale"
        Me.txtCodiceManuale.Size = New System.Drawing.Size(168, 22)
        Me.txtCodiceManuale.TabIndex = 18
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 16)
        Me.Label1.TabIndex = 17
        Me.Label1.Text = "Codice:"
        '
        'cmbG4
        '
        Me.cmbG4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG4.FormattingEnabled = True
        Me.cmbG4.Location = New System.Drawing.Point(575, 88)
        Me.cmbG4.Name = "cmbG4"
        Me.cmbG4.Size = New System.Drawing.Size(257, 24)
        Me.cmbG4.TabIndex = 15
        '
        'cmbG3
        '
        Me.cmbG3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG3.FormattingEnabled = True
        Me.cmbG3.Location = New System.Drawing.Point(409, 88)
        Me.cmbG3.Name = "cmbG3"
        Me.cmbG3.Size = New System.Drawing.Size(160, 24)
        Me.cmbG3.TabIndex = 14
        '
        'cmbG2
        '
        Me.cmbG2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG2.FormattingEnabled = True
        Me.cmbG2.Location = New System.Drawing.Point(263, 88)
        Me.cmbG2.Name = "cmbG2"
        Me.cmbG2.Size = New System.Drawing.Size(140, 24)
        Me.cmbG2.TabIndex = 13
        '
        'chkAttivo
        '
        Me.chkAttivo.AutoSize = True
        Me.chkAttivo.Checked = True
        Me.chkAttivo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAttivo.Location = New System.Drawing.Point(662, 2)
        Me.chkAttivo.Name = "chkAttivo"
        Me.chkAttivo.Size = New System.Drawing.Size(65, 20)
        Me.chkAttivo.TabIndex = 12
        Me.chkAttivo.Text = "Attivo:"
        Me.chkAttivo.UseVisualStyleBackColor = True
        '
        'cmbG1
        '
        Me.cmbG1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbG1.FormattingEnabled = True
        Me.cmbG1.Location = New System.Drawing.Point(97, 88)
        Me.cmbG1.Name = "cmbG1"
        Me.cmbG1.Size = New System.Drawing.Size(160, 24)
        Me.cmbG1.TabIndex = 7
        '
        'lblGruppo
        '
        Me.lblGruppo.AutoSize = True
        Me.lblGruppo.Location = New System.Drawing.Point(36, 91)
        Me.lblGruppo.Name = "lblGruppo"
        Me.lblGruppo.Size = New System.Drawing.Size(55, 16)
        Me.lblGruppo.TabIndex = 6
        Me.lblGruppo.Text = "Gruppo:"
        '
        'txtDescrizione
        '
        Me.txtDescrizione.Location = New System.Drawing.Point(97, 60)
        Me.txtDescrizione.Name = "txtDescrizione"
        Me.txtDescrizione.Size = New System.Drawing.Size(537, 22)
        Me.txtDescrizione.TabIndex = 5
        '
        'lblDescrizione
        '
        Me.lblDescrizione.AutoSize = True
        Me.lblDescrizione.Location = New System.Drawing.Point(10, 63)
        Me.lblDescrizione.Name = "lblDescrizione"
        Me.lblDescrizione.Size = New System.Drawing.Size(81, 16)
        Me.lblDescrizione.TabIndex = 4
        Me.lblDescrizione.Text = "Descrizione:"
        '
        'txtCodice
        '
        Me.txtCodice.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCodice.Location = New System.Drawing.Point(97, 0)
        Me.txtCodice.Name = "txtCodice"
        Me.txtCodice.Size = New System.Drawing.Size(100, 22)
        Me.txtCodice.TabIndex = 3
        '
        'lblId
        '
        Me.lblId.AutoSize = True
        Me.lblId.Location = New System.Drawing.Point(68, 6)
        Me.lblId.Name = "lblId"
        Me.lblId.Size = New System.Drawing.Size(23, 16)
        Me.lblId.TabIndex = 0
        Me.lblId.Text = "ID:"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkAccopia)
        Me.GroupBox3.Controls.Add(Me.chkRiceveProfAccopiatore)
        Me.GroupBox3.Location = New System.Drawing.Point(3, 223)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(569, 190)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "altri info"
        '
        'chkAccopia
        '
        Me.chkAccopia.AutoSize = True
        Me.chkAccopia.Location = New System.Drawing.Point(263, 36)
        Me.chkAccopia.Name = "chkAccopia"
        Me.chkAccopia.Size = New System.Drawing.Size(226, 20)
        Me.chkAccopia.TabIndex = 1
        Me.chkAccopia.Text = "è UN PROFILO ACCOPIATORE?"
        Me.chkAccopia.UseVisualStyleBackColor = True
        '
        'chkRiceveProfAccopiatore
        '
        Me.chkRiceveProfAccopiatore.AutoSize = True
        Me.chkRiceveProfAccopiatore.Location = New System.Drawing.Point(16, 36)
        Me.chkRiceveProfAccopiatore.Name = "chkRiceveProfAccopiatore"
        Me.chkRiceveProfAccopiatore.Size = New System.Drawing.Size(190, 20)
        Me.chkRiceveProfAccopiatore.TabIndex = 0
        Me.chkRiceveProfAccopiatore.Text = "Riceve Profili accopiatore?"
        Me.chkRiceveProfAccopiatore.UseVisualStyleBackColor = True
        '
        'tpMisureTecniche
        '
        Me.tpMisureTecniche.Controls.Add(Me.Guarnizione)
        Me.tpMisureTecniche.Controls.Add(Me.numC1)
        Me.tpMisureTecniche.Controls.Add(Me.lblC1)
        Me.tpMisureTecniche.Controls.Add(Me.lblODesc)
        Me.tpMisureTecniche.Controls.Add(Me.numO)
        Me.tpMisureTecniche.Controls.Add(Me.lblO)
        Me.tpMisureTecniche.Controls.Add(Me.lblNDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numN)
        Me.tpMisureTecniche.Controls.Add(Me.lblN)
        Me.tpMisureTecniche.Controls.Add(Me.lblMDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numM)
        Me.tpMisureTecniche.Controls.Add(Me.lblM)
        Me.tpMisureTecniche.Controls.Add(Me.lblLDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numL)
        Me.tpMisureTecniche.Controls.Add(Me.lblL)
        Me.tpMisureTecniche.Controls.Add(Me.lblKDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numK)
        Me.tpMisureTecniche.Controls.Add(Me.lblK)
        Me.tpMisureTecniche.Controls.Add(Me.lblJDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numJ)
        Me.tpMisureTecniche.Controls.Add(Me.lblJ)
        Me.tpMisureTecniche.Controls.Add(Me.lblIDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numI)
        Me.tpMisureTecniche.Controls.Add(Me.lblI)
        Me.tpMisureTecniche.Controls.Add(Me.lblHDesc)
        Me.tpMisureTecniche.Controls.Add(Me.numH)
        Me.tpMisureTecniche.Controls.Add(Me.lblH)
        Me.tpMisureTecniche.Controls.Add(Me.lblD1Desc)
        Me.tpMisureTecniche.Controls.Add(Me.numD1)
        Me.tpMisureTecniche.Controls.Add(Me.lblD1)
        Me.tpMisureTecniche.Controls.Add(Me.cmbTipoTelaioMisure)
        Me.tpMisureTecniche.Controls.Add(Me.lblTipoTelaio)
        Me.tpMisureTecniche.Controls.Add(Me.lblGDesc)
        Me.tpMisureTecniche.Controls.Add(Me.lblFDesc)
        Me.tpMisureTecniche.Controls.Add(Me.lblEDesc)
        Me.tpMisureTecniche.Controls.Add(Me.lblDDesc)
        Me.tpMisureTecniche.Controls.Add(Me.lblCDesc)
        Me.tpMisureTecniche.Controls.Add(Me.lblBDesc)
        Me.tpMisureTecniche.Controls.Add(Me.lblADesc)
        Me.tpMisureTecniche.Controls.Add(Me.numG)
        Me.tpMisureTecniche.Controls.Add(Me.lblG)
        Me.tpMisureTecniche.Controls.Add(Me.numF)
        Me.tpMisureTecniche.Controls.Add(Me.lblF)
        Me.tpMisureTecniche.Controls.Add(Me.numE)
        Me.tpMisureTecniche.Controls.Add(Me.lblE)
        Me.tpMisureTecniche.Controls.Add(Me.numD)
        Me.tpMisureTecniche.Controls.Add(Me.lblD)
        Me.tpMisureTecniche.Controls.Add(Me.numC)
        Me.tpMisureTecniche.Controls.Add(Me.lblC)
        Me.tpMisureTecniche.Controls.Add(Me.numB)
        Me.tpMisureTecniche.Controls.Add(Me.lblB)
        Me.tpMisureTecniche.Controls.Add(Me.numA)
        Me.tpMisureTecniche.Controls.Add(Me.lblA)
        Me.tpMisureTecniche.Controls.Add(Me.picSezione)
        Me.tpMisureTecniche.Location = New System.Drawing.Point(4, 25)
        Me.tpMisureTecniche.Name = "tpMisureTecniche"
        Me.tpMisureTecniche.Padding = New System.Windows.Forms.Padding(3)
        Me.tpMisureTecniche.Size = New System.Drawing.Size(1204, 972)
        Me.tpMisureTecniche.TabIndex = 1
        Me.tpMisureTecniche.Text = "Misure Tecniche"
        Me.tpMisureTecniche.UseVisualStyleBackColor = True
        '
        'lblODesc
        '
        Me.lblODesc.AutoSize = True
        Me.lblODesc.Location = New System.Drawing.Point(536, 667)
        Me.lblODesc.Name = "lblODesc"
        Me.lblODesc.Size = New System.Drawing.Size(115, 16)
        Me.lblODesc.TabIndex = 77
        Me.lblODesc.Text = "Sostamento telaio"
        Me.lblODesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numO
        '
        Me.numO.Location = New System.Drawing.Point(410, 665)
        Me.numO.Name = "numO"
        Me.numO.Size = New System.Drawing.Size(120, 22)
        Me.numO.TabIndex = 76
        '
        'lblO
        '
        Me.lblO.AutoSize = True
        Me.lblO.Location = New System.Drawing.Point(388, 667)
        Me.lblO.Name = "lblO"
        Me.lblO.Size = New System.Drawing.Size(17, 16)
        Me.lblO.TabIndex = 75
        Me.lblO.Text = "O"
        Me.lblO.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblNDesc
        '
        Me.lblNDesc.AutoSize = True
        Me.lblNDesc.Location = New System.Drawing.Point(536, 639)
        Me.lblNDesc.Name = "lblNDesc"
        Me.lblNDesc.Size = New System.Drawing.Size(120, 16)
        Me.lblNDesc.TabIndex = 74
        Me.lblNDesc.Text = "Partenza del Vetro "
        Me.lblNDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numN
        '
        Me.numN.Location = New System.Drawing.Point(410, 637)
        Me.numN.Name = "numN"
        Me.numN.Size = New System.Drawing.Size(120, 22)
        Me.numN.TabIndex = 73
        '
        'lblN
        '
        Me.lblN.AutoSize = True
        Me.lblN.Location = New System.Drawing.Point(388, 639)
        Me.lblN.Name = "lblN"
        Me.lblN.Size = New System.Drawing.Size(17, 16)
        Me.lblN.TabIndex = 72
        Me.lblN.Text = "N"
        Me.lblN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblMDesc
        '
        Me.lblMDesc.AutoSize = True
        Me.lblMDesc.Location = New System.Drawing.Point(536, 611)
        Me.lblMDesc.Name = "lblMDesc"
        Me.lblMDesc.Size = New System.Drawing.Size(115, 16)
        Me.lblMDesc.TabIndex = 71
        Me.lblMDesc.Text = "Area senza soglia"
        Me.lblMDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numM
        '
        Me.numM.Location = New System.Drawing.Point(410, 609)
        Me.numM.Name = "numM"
        Me.numM.Size = New System.Drawing.Size(120, 22)
        Me.numM.TabIndex = 70
        '
        'lblM
        '
        Me.lblM.AutoSize = True
        Me.lblM.Location = New System.Drawing.Point(388, 611)
        Me.lblM.Name = "lblM"
        Me.lblM.Size = New System.Drawing.Size(18, 16)
        Me.lblM.TabIndex = 69
        Me.lblM.Text = "M"
        Me.lblM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblLDesc
        '
        Me.lblLDesc.AutoSize = True
        Me.lblLDesc.Location = New System.Drawing.Point(536, 414)
        Me.lblLDesc.Name = "lblLDesc"
        Me.lblLDesc.Size = New System.Drawing.Size(115, 16)
        Me.lblLDesc.TabIndex = 68
        Me.lblLDesc.Text = "Sostamento telaio"
        Me.lblLDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numL
        '
        Me.numL.Location = New System.Drawing.Point(410, 412)
        Me.numL.Name = "numL"
        Me.numL.Size = New System.Drawing.Size(120, 22)
        Me.numL.TabIndex = 67
        '
        'lblL
        '
        Me.lblL.AutoSize = True
        Me.lblL.Location = New System.Drawing.Point(388, 414)
        Me.lblL.Name = "lblL"
        Me.lblL.Size = New System.Drawing.Size(14, 16)
        Me.lblL.TabIndex = 66
        Me.lblL.Text = "L"
        Me.lblL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblKDesc
        '
        Me.lblKDesc.AutoSize = True
        Me.lblKDesc.Location = New System.Drawing.Point(536, 386)
        Me.lblKDesc.Name = "lblKDesc"
        Me.lblKDesc.Size = New System.Drawing.Size(120, 16)
        Me.lblKDesc.TabIndex = 65
        Me.lblKDesc.Text = "Partenza del Vetro "
        Me.lblKDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numK
        '
        Me.numK.Location = New System.Drawing.Point(410, 384)
        Me.numK.Name = "numK"
        Me.numK.Size = New System.Drawing.Size(120, 22)
        Me.numK.TabIndex = 64
        '
        'lblK
        '
        Me.lblK.AutoSize = True
        Me.lblK.Location = New System.Drawing.Point(388, 386)
        Me.lblK.Name = "lblK"
        Me.lblK.Size = New System.Drawing.Size(15, 16)
        Me.lblK.TabIndex = 63
        Me.lblK.Text = "K"
        Me.lblK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJDesc
        '
        Me.lblJDesc.AutoSize = True
        Me.lblJDesc.Location = New System.Drawing.Point(536, 358)
        Me.lblJDesc.Name = "lblJDesc"
        Me.lblJDesc.Size = New System.Drawing.Size(115, 16)
        Me.lblJDesc.TabIndex = 62
        Me.lblJDesc.Text = "Area senza soglia"
        Me.lblJDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numJ
        '
        Me.numJ.Location = New System.Drawing.Point(410, 356)
        Me.numJ.Name = "numJ"
        Me.numJ.Size = New System.Drawing.Size(120, 22)
        Me.numJ.TabIndex = 61
        '
        'lblJ
        '
        Me.lblJ.AutoSize = True
        Me.lblJ.Location = New System.Drawing.Point(388, 358)
        Me.lblJ.Name = "lblJ"
        Me.lblJ.Size = New System.Drawing.Size(14, 16)
        Me.lblJ.TabIndex = 60
        Me.lblJ.Text = "J"
        Me.lblJ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblIDesc
        '
        Me.lblIDesc.AutoSize = True
        Me.lblIDesc.Location = New System.Drawing.Point(535, 330)
        Me.lblIDesc.Name = "lblIDesc"
        Me.lblIDesc.Size = New System.Drawing.Size(128, 16)
        Me.lblIDesc.TabIndex = 59
        Me.lblIDesc.Text = "Sormonto nel Telaio"
        Me.lblIDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numI
        '
        Me.numI.Location = New System.Drawing.Point(409, 328)
        Me.numI.Name = "numI"
        Me.numI.Size = New System.Drawing.Size(120, 22)
        Me.numI.TabIndex = 58
        '
        'lblI
        '
        Me.lblI.AutoSize = True
        Me.lblI.Location = New System.Drawing.Point(387, 330)
        Me.lblI.Name = "lblI"
        Me.lblI.Size = New System.Drawing.Size(10, 16)
        Me.lblI.TabIndex = 57
        Me.lblI.Text = "I"
        Me.lblI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblHDesc
        '
        Me.lblHDesc.AutoSize = True
        Me.lblHDesc.Location = New System.Drawing.Point(535, 302)
        Me.lblHDesc.Name = "lblHDesc"
        Me.lblHDesc.Size = New System.Drawing.Size(144, 16)
        Me.lblHDesc.TabIndex = 56
        Me.lblHDesc.Text = "Inizio Cava Ferramenta"
        Me.lblHDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numH
        '
        Me.numH.Location = New System.Drawing.Point(409, 300)
        Me.numH.Name = "numH"
        Me.numH.Size = New System.Drawing.Size(120, 22)
        Me.numH.TabIndex = 55
        '
        'lblH
        '
        Me.lblH.AutoSize = True
        Me.lblH.Location = New System.Drawing.Point(387, 302)
        Me.lblH.Name = "lblH"
        Me.lblH.Size = New System.Drawing.Size(17, 16)
        Me.lblH.TabIndex = 54
        Me.lblH.Text = "H"
        Me.lblH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblD1Desc
        '
        Me.lblD1Desc.AutoSize = True
        Me.lblD1Desc.Location = New System.Drawing.Point(535, 190)
        Me.lblD1Desc.Name = "lblD1Desc"
        Me.lblD1Desc.Size = New System.Drawing.Size(75, 16)
        Me.lblD1Desc.TabIndex = 53
        Me.lblD1Desc.Text = "Battuta utile"
        Me.lblD1Desc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numD1
        '
        Me.numD1.Location = New System.Drawing.Point(409, 188)
        Me.numD1.Name = "numD1"
        Me.numD1.Size = New System.Drawing.Size(120, 22)
        Me.numD1.TabIndex = 52
        '
        'lblD1
        '
        Me.lblD1.AutoSize = True
        Me.lblD1.Location = New System.Drawing.Point(379, 190)
        Me.lblD1.Name = "lblD1"
        Me.lblD1.Size = New System.Drawing.Size(24, 16)
        Me.lblD1.TabIndex = 51
        Me.lblD1.Text = "D1"
        Me.lblD1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbTipoTelaioMisure
        '
        Me.cmbTipoTelaioMisure.FormattingEnabled = True
        Me.cmbTipoTelaioMisure.Items.AddRange(New Object() {"Telaio L", "Telaio Zeta"})
        Me.cmbTipoTelaioMisure.Location = New System.Drawing.Point(408, 18)
        Me.cmbTipoTelaioMisure.Name = "cmbTipoTelaioMisure"
        Me.cmbTipoTelaioMisure.Size = New System.Drawing.Size(121, 24)
        Me.cmbTipoTelaioMisure.TabIndex = 50
        '
        'lblTipoTelaio
        '
        Me.lblTipoTelaio.AutoSize = True
        Me.lblTipoTelaio.Location = New System.Drawing.Point(535, 21)
        Me.lblTipoTelaio.Name = "lblTipoTelaio"
        Me.lblTipoTelaio.Size = New System.Drawing.Size(102, 16)
        Me.lblTipoTelaio.TabIndex = 49
        Me.lblTipoTelaio.Text = "Variante Telaio:"
        '
        'lblGDesc
        '
        Me.lblGDesc.AutoSize = True
        Me.lblGDesc.Location = New System.Drawing.Point(534, 274)
        Me.lblGDesc.Name = "lblGDesc"
        Me.lblGDesc.Size = New System.Drawing.Size(99, 16)
        Me.lblGDesc.TabIndex = 48
        Me.lblGDesc.Text = "Aletta Zeta sup."
        Me.lblGDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblFDesc
        '
        Me.lblFDesc.AutoSize = True
        Me.lblFDesc.Location = New System.Drawing.Point(534, 246)
        Me.lblFDesc.Name = "lblFDesc"
        Me.lblFDesc.Size = New System.Drawing.Size(90, 16)
        Me.lblFDesc.TabIndex = 47
        Me.lblFDesc.Text = "Aletta Zeta inf."
        Me.lblFDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblEDesc
        '
        Me.lblEDesc.AutoSize = True
        Me.lblEDesc.Location = New System.Drawing.Point(534, 218)
        Me.lblEDesc.Name = "lblEDesc"
        Me.lblEDesc.Size = New System.Drawing.Size(69, 16)
        Me.lblEDesc.TabIndex = 46
        Me.lblEDesc.Text = "Larghezza"
        Me.lblEDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDDesc
        '
        Me.lblDDesc.AutoSize = True
        Me.lblDDesc.Location = New System.Drawing.Point(534, 162)
        Me.lblDDesc.Name = "lblDDesc"
        Me.lblDDesc.Size = New System.Drawing.Size(48, 16)
        Me.lblDDesc.TabIndex = 45
        Me.lblDDesc.Text = "Battuta"
        Me.lblDDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblCDesc
        '
        Me.lblCDesc.AutoSize = True
        Me.lblCDesc.Location = New System.Drawing.Point(534, 106)
        Me.lblCDesc.Name = "lblCDesc"
        Me.lblCDesc.Size = New System.Drawing.Size(109, 16)
        Me.lblCDesc.TabIndex = 44
        Me.lblCDesc.Text = "Base Posa Vetro"
        Me.lblCDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBDesc
        '
        Me.lblBDesc.AutoSize = True
        Me.lblBDesc.Location = New System.Drawing.Point(534, 78)
        Me.lblBDesc.Name = "lblBDesc"
        Me.lblBDesc.Size = New System.Drawing.Size(77, 16)
        Me.lblBDesc.TabIndex = 43
        Me.lblBDesc.Text = "Altezza utile"
        Me.lblBDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblADesc
        '
        Me.lblADesc.AutoSize = True
        Me.lblADesc.Location = New System.Drawing.Point(534, 50)
        Me.lblADesc.Name = "lblADesc"
        Me.lblADesc.Size = New System.Drawing.Size(86, 16)
        Me.lblADesc.TabIndex = 42
        Me.lblADesc.Text = "Altezza totale"
        Me.lblADesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numG
        '
        Me.numG.Location = New System.Drawing.Point(408, 272)
        Me.numG.Name = "numG"
        Me.numG.Size = New System.Drawing.Size(120, 22)
        Me.numG.TabIndex = 41
        '
        'lblG
        '
        Me.lblG.AutoSize = True
        Me.lblG.Location = New System.Drawing.Point(386, 274)
        Me.lblG.Name = "lblG"
        Me.lblG.Size = New System.Drawing.Size(17, 16)
        Me.lblG.TabIndex = 40
        Me.lblG.Text = "G"
        Me.lblG.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numF
        '
        Me.numF.Location = New System.Drawing.Point(408, 244)
        Me.numF.Name = "numF"
        Me.numF.Size = New System.Drawing.Size(120, 22)
        Me.numF.TabIndex = 39
        '
        'lblF
        '
        Me.lblF.AutoSize = True
        Me.lblF.Location = New System.Drawing.Point(386, 246)
        Me.lblF.Name = "lblF"
        Me.lblF.Size = New System.Drawing.Size(15, 16)
        Me.lblF.TabIndex = 38
        Me.lblF.Text = "F"
        Me.lblF.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numE
        '
        Me.numE.Location = New System.Drawing.Point(408, 216)
        Me.numE.Name = "numE"
        Me.numE.Size = New System.Drawing.Size(120, 22)
        Me.numE.TabIndex = 37
        '
        'lblE
        '
        Me.lblE.AutoSize = True
        Me.lblE.Location = New System.Drawing.Point(386, 218)
        Me.lblE.Name = "lblE"
        Me.lblE.Size = New System.Drawing.Size(16, 16)
        Me.lblE.TabIndex = 36
        Me.lblE.Text = "E"
        Me.lblE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numD
        '
        Me.numD.Location = New System.Drawing.Point(408, 160)
        Me.numD.Name = "numD"
        Me.numD.Size = New System.Drawing.Size(120, 22)
        Me.numD.TabIndex = 35
        '
        'lblD
        '
        Me.lblD.AutoSize = True
        Me.lblD.Location = New System.Drawing.Point(386, 162)
        Me.lblD.Name = "lblD"
        Me.lblD.Size = New System.Drawing.Size(17, 16)
        Me.lblD.TabIndex = 34
        Me.lblD.Text = "D"
        Me.lblD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numC
        '
        Me.numC.Location = New System.Drawing.Point(408, 104)
        Me.numC.Name = "numC"
        Me.numC.Size = New System.Drawing.Size(120, 22)
        Me.numC.TabIndex = 33
        '
        'lblC
        '
        Me.lblC.AutoSize = True
        Me.lblC.Location = New System.Drawing.Point(386, 106)
        Me.lblC.Name = "lblC"
        Me.lblC.Size = New System.Drawing.Size(16, 16)
        Me.lblC.TabIndex = 32
        Me.lblC.Text = "C"
        Me.lblC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numB
        '
        Me.numB.Location = New System.Drawing.Point(408, 76)
        Me.numB.Name = "numB"
        Me.numB.Size = New System.Drawing.Size(120, 22)
        Me.numB.TabIndex = 31
        '
        'lblB
        '
        Me.lblB.AutoSize = True
        Me.lblB.Location = New System.Drawing.Point(386, 78)
        Me.lblB.Name = "lblB"
        Me.lblB.Size = New System.Drawing.Size(16, 16)
        Me.lblB.TabIndex = 30
        Me.lblB.Text = "B"
        Me.lblB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numA
        '
        Me.numA.Location = New System.Drawing.Point(408, 48)
        Me.numA.Name = "numA"
        Me.numA.Size = New System.Drawing.Size(120, 22)
        Me.numA.TabIndex = 29
        '
        'lblA
        '
        Me.lblA.AutoSize = True
        Me.lblA.Location = New System.Drawing.Point(386, 50)
        Me.lblA.Name = "lblA"
        Me.lblA.Size = New System.Drawing.Size(16, 16)
        Me.lblA.TabIndex = 28
        Me.lblA.Text = "A"
        Me.lblA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'picSezione
        '
        Me.picSezione.BackColor = System.Drawing.Color.White
        Me.picSezione.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picSezione.Location = New System.Drawing.Point(18, 18)
        Me.picSezione.Name = "picSezione"
        Me.picSezione.Size = New System.Drawing.Size(350, 350)
        Me.picSezione.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSezione.TabIndex = 1
        Me.picSezione.TabStop = False
        '
        'tpComposizioneProfilo
        '
        Me.tpComposizioneProfilo.Controls.Add(Me.TableLayoutPanel3)
        Me.tpComposizioneProfilo.Location = New System.Drawing.Point(4, 25)
        Me.tpComposizioneProfilo.Name = "tpComposizioneProfilo"
        Me.tpComposizioneProfilo.Size = New System.Drawing.Size(1204, 972)
        Me.tpComposizioneProfilo.TabIndex = 4
        Me.tpComposizioneProfilo.Text = "Composizione Profilo"
        Me.tpComposizioneProfilo.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 1
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1204.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.Panel1, 0, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(1204, 972)
        Me.TableLayoutPanel3.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSalvaTuttoTaglio)
        Me.Panel1.Controls.Add(Me.TabTaglioComponenti)
        Me.Panel1.Controls.Add(Me.tsbSalvacomp)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.GroupBox7)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1198, 966)
        Me.Panel1.TabIndex = 3
        '
        'btnSalvaTuttoTaglio
        '
        Me.btnSalvaTuttoTaglio.Location = New System.Drawing.Point(644, 288)
        Me.btnSalvaTuttoTaglio.Name = "btnSalvaTuttoTaglio"
        Me.btnSalvaTuttoTaglio.Size = New System.Drawing.Size(77, 26)
        Me.btnSalvaTuttoTaglio.TabIndex = 13
        Me.btnSalvaTuttoTaglio.Text = "Button1"
        Me.btnSalvaTuttoTaglio.UseVisualStyleBackColor = True
        '
        'TabTaglioComponenti
        '
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage2)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage3)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage4)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage5)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage6)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage7)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage8)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage9)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage10)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage11)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage12)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage13)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage14)
        Me.TabTaglioComponenti.Controls.Add(Me.TabPage15)
        Me.TabTaglioComponenti.Location = New System.Drawing.Point(9, 317)
        Me.TabTaglioComponenti.Name = "TabTaglioComponenti"
        Me.TabTaglioComponenti.SelectedIndex = 0
        Me.TabTaglioComponenti.Size = New System.Drawing.Size(1060, 652)
        Me.TabTaglioComponenti.TabIndex = 12
        '
        'TabPage2
        '
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage2.TabIndex = 0
        Me.TabPage2.Text = "TabPage2"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'TabPage3
        '
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage3.TabIndex = 1
        Me.TabPage3.Text = "TabPage3"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'TabPage4
        '
        Me.TabPage4.Location = New System.Drawing.Point(4, 25)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage4.TabIndex = 2
        Me.TabPage4.Text = "TabPage4"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'TabPage5
        '
        Me.TabPage5.Location = New System.Drawing.Point(4, 25)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage5.TabIndex = 3
        Me.TabPage5.Text = "TabPage5"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'TabPage6
        '
        Me.TabPage6.Location = New System.Drawing.Point(4, 25)
        Me.TabPage6.Name = "TabPage6"
        Me.TabPage6.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage6.TabIndex = 4
        Me.TabPage6.Text = "TabPage6"
        Me.TabPage6.UseVisualStyleBackColor = True
        '
        'TabPage7
        '
        Me.TabPage7.Location = New System.Drawing.Point(4, 25)
        Me.TabPage7.Name = "TabPage7"
        Me.TabPage7.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage7.TabIndex = 5
        Me.TabPage7.Text = "TabPage7"
        Me.TabPage7.UseVisualStyleBackColor = True
        '
        'TabPage8
        '
        Me.TabPage8.Location = New System.Drawing.Point(4, 25)
        Me.TabPage8.Name = "TabPage8"
        Me.TabPage8.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage8.TabIndex = 6
        Me.TabPage8.Text = "TabPage8"
        Me.TabPage8.UseVisualStyleBackColor = True
        '
        'TabPage9
        '
        Me.TabPage9.Location = New System.Drawing.Point(4, 25)
        Me.TabPage9.Name = "TabPage9"
        Me.TabPage9.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage9.TabIndex = 7
        Me.TabPage9.Text = "TabPage9"
        Me.TabPage9.UseVisualStyleBackColor = True
        '
        'TabPage10
        '
        Me.TabPage10.Location = New System.Drawing.Point(4, 25)
        Me.TabPage10.Name = "TabPage10"
        Me.TabPage10.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage10.TabIndex = 8
        Me.TabPage10.Text = "TabPage10"
        Me.TabPage10.UseVisualStyleBackColor = True
        '
        'TabPage11
        '
        Me.TabPage11.Location = New System.Drawing.Point(4, 25)
        Me.TabPage11.Name = "TabPage11"
        Me.TabPage11.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage11.TabIndex = 9
        Me.TabPage11.Text = "TabPage11"
        Me.TabPage11.UseVisualStyleBackColor = True
        '
        'TabPage12
        '
        Me.TabPage12.Location = New System.Drawing.Point(4, 25)
        Me.TabPage12.Name = "TabPage12"
        Me.TabPage12.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage12.TabIndex = 10
        Me.TabPage12.Text = "TabPage12"
        Me.TabPage12.UseVisualStyleBackColor = True
        '
        'TabPage13
        '
        Me.TabPage13.Location = New System.Drawing.Point(4, 25)
        Me.TabPage13.Name = "TabPage13"
        Me.TabPage13.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage13.TabIndex = 11
        Me.TabPage13.Text = "TabPage13"
        Me.TabPage13.UseVisualStyleBackColor = True
        '
        'TabPage14
        '
        Me.TabPage14.Location = New System.Drawing.Point(4, 25)
        Me.TabPage14.Name = "TabPage14"
        Me.TabPage14.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage14.TabIndex = 12
        Me.TabPage14.Text = "TabPage14"
        Me.TabPage14.UseVisualStyleBackColor = True
        '
        'TabPage15
        '
        Me.TabPage15.Location = New System.Drawing.Point(4, 25)
        Me.TabPage15.Name = "TabPage15"
        Me.TabPage15.Size = New System.Drawing.Size(1052, 623)
        Me.TabPage15.TabIndex = 13
        Me.TabPage15.Text = "TabPage15"
        Me.TabPage15.UseVisualStyleBackColor = True
        '
        'tsbSalvacomp
        '
        Me.tsbSalvacomp.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_salva_48__1_
        Me.tsbSalvacomp.Location = New System.Drawing.Point(626, 687)
        Me.tsbSalvacomp.Name = "tsbSalvacomp"
        Me.tsbSalvacomp.Size = New System.Drawing.Size(65, 54)
        Me.tsbSalvacomp.TabIndex = 11
        Me.tsbSalvacomp.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 291)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(423, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "* Queste regole valgono per ongi componente con lo stesso CutGroup"
        '
        'GroupBox7
        '
        Me.GroupBox7.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox7.Controls.Add(Me.dtComponentiTaglio)
        Me.GroupBox7.Controls.Add(Me.picRimuovereProfiloInGriglia)
        Me.GroupBox7.Controls.Add(Me.picAggiungiProfiloInGriglia)
        Me.GroupBox7.Controls.Add(Me.picRicercaProfiloBase)
        Me.GroupBox7.Controls.Add(Me.txtProfiloBaseSel)
        Me.GroupBox7.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(1192, 285)
        Me.GroupBox7.TabIndex = 2
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = " Componenti / Taglio"
        '
        'dtComponentiTaglio
        '
        Me.dtComponentiTaglio.AllowUserToAddRows = False
        Me.dtComponentiTaglio.AllowUserToDeleteRows = False
        Me.dtComponentiTaglio.AllowUserToResizeColumns = False
        Me.dtComponentiTaglio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtComponentiTaglio.BackgroundColor = System.Drawing.Color.White
        Me.dtComponentiTaglio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtComponentiTaglio.EnableHeadersVisualStyles = False
        Me.dtComponentiTaglio.Location = New System.Drawing.Point(6, 54)
        Me.dtComponentiTaglio.MultiSelect = False
        Me.dtComponentiTaglio.Name = "dtComponentiTaglio"
        Me.dtComponentiTaglio.ReadOnly = True
        Me.dtComponentiTaglio.RowHeadersWidth = 51
        Me.dtComponentiTaglio.RowTemplate.Height = 24
        Me.dtComponentiTaglio.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtComponentiTaglio.Size = New System.Drawing.Size(1186, 225)
        Me.dtComponentiTaglio.TabIndex = 10
        '
        'picRimuovereProfiloInGriglia
        '
        Me.picRimuovereProfiloInGriglia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picRimuovereProfiloInGriglia.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_rimuovi_48
        Me.picRimuovereProfiloInGriglia.Location = New System.Drawing.Point(694, 18)
        Me.picRimuovereProfiloInGriglia.Name = "picRimuovereProfiloInGriglia"
        Me.picRimuovereProfiloInGriglia.Size = New System.Drawing.Size(25, 25)
        Me.picRimuovereProfiloInGriglia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picRimuovereProfiloInGriglia.TabIndex = 3
        Me.picRimuovereProfiloInGriglia.TabStop = False
        '
        'picAggiungiProfiloInGriglia
        '
        Me.picAggiungiProfiloInGriglia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picAggiungiProfiloInGriglia.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.picAggiungiProfiloInGriglia.Location = New System.Drawing.Point(663, 18)
        Me.picAggiungiProfiloInGriglia.Name = "picAggiungiProfiloInGriglia"
        Me.picAggiungiProfiloInGriglia.Size = New System.Drawing.Size(25, 25)
        Me.picAggiungiProfiloInGriglia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picAggiungiProfiloInGriglia.TabIndex = 2
        Me.picAggiungiProfiloInGriglia.TabStop = False
        '
        'picRicercaProfiloBase
        '
        Me.picRicercaProfiloBase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picRicercaProfiloBase.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.picRicercaProfiloBase.Location = New System.Drawing.Point(632, 18)
        Me.picRicercaProfiloBase.Name = "picRicercaProfiloBase"
        Me.picRicercaProfiloBase.Size = New System.Drawing.Size(25, 25)
        Me.picRicercaProfiloBase.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picRicercaProfiloBase.TabIndex = 1
        Me.picRicercaProfiloBase.TabStop = False
        '
        'txtProfiloBaseSel
        '
        Me.txtProfiloBaseSel.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtProfiloBaseSel.Location = New System.Drawing.Point(6, 21)
        Me.txtProfiloBaseSel.Name = "txtProfiloBaseSel"
        Me.txtProfiloBaseSel.ReadOnly = True
        Me.txtProfiloBaseSel.Size = New System.Drawing.Size(620, 22)
        Me.txtProfiloBaseSel.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupBox15)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Size = New System.Drawing.Size(1204, 972)
        Me.TabPage1.TabIndex = 5
        Me.TabPage1.Text = "Matria Prima"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'GroupBox15
        '
        Me.GroupBox15.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox15.Controls.Add(Me.btnSalvaMP)
        Me.GroupBox15.Controls.Add(Me.Label21)
        Me.GroupBox15.Controls.Add(Me.dtComposizioneMP)
        Me.GroupBox15.Controls.Add(Me.PictureBox1)
        Me.GroupBox15.Controls.Add(Me.btnAddMP)
        Me.GroupBox15.Controls.Add(Me.btnCercaMP)
        Me.GroupBox15.Controls.Add(Me.txtMPadd)
        Me.GroupBox15.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox15.Name = "GroupBox15"
        Me.GroupBox15.Size = New System.Drawing.Size(1198, 472)
        Me.GroupBox15.TabIndex = 0
        Me.GroupBox15.TabStop = False
        Me.GroupBox15.Text = "MP"
        '
        'btnSalvaMP
        '
        Me.btnSalvaMP.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_salva_48__1_
        Me.btnSalvaMP.Location = New System.Drawing.Point(1127, 412)
        Me.btnSalvaMP.Name = "btnSalvaMP"
        Me.btnSalvaMP.Size = New System.Drawing.Size(65, 54)
        Me.btnSalvaMP.TabIndex = 10
        Me.btnSalvaMP.UseVisualStyleBackColor = True
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(6, 412)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(668, 32)
        Me.Label21.TabIndex = 1
        Me.Label21.Text = "Aggiungi materie prime specifiche per questo profilo." & Global.Microsoft.VisualBasic.ChrW(10) & "Configura le regole per def" &
    "inire quando e come queste materie prime devono essere utilizzate nella produzio" &
    "ne."
        '
        'dtComposizioneMP
        '
        Me.dtComposizioneMP.AllowUserToAddRows = False
        Me.dtComposizioneMP.AllowUserToDeleteRows = False
        Me.dtComposizioneMP.AllowUserToResizeColumns = False
        Me.dtComposizioneMP.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtComposizioneMP.BackgroundColor = System.Drawing.Color.White
        Me.dtComposizioneMP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtComposizioneMP.EnableHeadersVisualStyles = False
        Me.dtComposizioneMP.Location = New System.Drawing.Point(6, 49)
        Me.dtComposizioneMP.MultiSelect = False
        Me.dtComposizioneMP.Name = "dtComposizioneMP"
        Me.dtComposizioneMP.ReadOnly = True
        Me.dtComposizioneMP.RowHeadersWidth = 51
        Me.dtComposizioneMP.RowTemplate.Height = 24
        Me.dtComposizioneMP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtComposizioneMP.Size = New System.Drawing.Size(1186, 360)
        Me.dtComposizioneMP.TabIndex = 9
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_rimuovi_48
        Me.PictureBox1.Location = New System.Drawing.Point(694, 21)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'btnAddMP
        '
        Me.btnAddMP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btnAddMP.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.btnAddMP.Location = New System.Drawing.Point(663, 21)
        Me.btnAddMP.Name = "btnAddMP"
        Me.btnAddMP.Size = New System.Drawing.Size(25, 25)
        Me.btnAddMP.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnAddMP.TabIndex = 7
        Me.btnAddMP.TabStop = False
        '
        'btnCercaMP
        '
        Me.btnCercaMP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btnCercaMP.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.btnCercaMP.Location = New System.Drawing.Point(632, 21)
        Me.btnCercaMP.Name = "btnCercaMP"
        Me.btnCercaMP.Size = New System.Drawing.Size(25, 25)
        Me.btnCercaMP.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnCercaMP.TabIndex = 6
        Me.btnCercaMP.TabStop = False
        '
        'txtMPadd
        '
        Me.txtMPadd.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtMPadd.Location = New System.Drawing.Point(6, 21)
        Me.txtMPadd.Name = "txtMPadd"
        Me.txtMPadd.ReadOnly = True
        Me.txtMPadd.Size = New System.Drawing.Size(620, 22)
        Me.txtMPadd.TabIndex = 5
        '
        'tpLavorazioni
        '
        Me.tpLavorazioni.Controls.Add(Me.GroupBox16)
        Me.tpLavorazioni.Location = New System.Drawing.Point(4, 25)
        Me.tpLavorazioni.Name = "tpLavorazioni"
        Me.tpLavorazioni.Size = New System.Drawing.Size(1204, 972)
        Me.tpLavorazioni.TabIndex = 3
        Me.tpLavorazioni.Text = "Lavorazioni"
        Me.tpLavorazioni.UseVisualStyleBackColor = True
        '
        'GroupBox16
        '
        Me.GroupBox16.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox16.Controls.Add(Me.btnSalvaLav)
        Me.GroupBox16.Controls.Add(Me.Label27)
        Me.GroupBox16.Controls.Add(Me.dtComposizioneLav)
        Me.GroupBox16.Controls.Add(Me.PictureBox2)
        Me.GroupBox16.Controls.Add(Me.btnAddLav)
        Me.GroupBox16.Controls.Add(Me.btnCercaLav)
        Me.GroupBox16.Controls.Add(Me.txtLavAdd)
        Me.GroupBox16.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox16.Name = "GroupBox16"
        Me.GroupBox16.Size = New System.Drawing.Size(1196, 472)
        Me.GroupBox16.TabIndex = 1
        Me.GroupBox16.TabStop = False
        Me.GroupBox16.Text = "MP"
        '
        'btnSalvaLav
        '
        Me.btnSalvaLav.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_salva_48__1_
        Me.btnSalvaLav.Location = New System.Drawing.Point(1127, 412)
        Me.btnSalvaLav.Name = "btnSalvaLav"
        Me.btnSalvaLav.Size = New System.Drawing.Size(65, 54)
        Me.btnSalvaLav.TabIndex = 10
        Me.btnSalvaLav.UseVisualStyleBackColor = True
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(6, 412)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(668, 32)
        Me.Label27.TabIndex = 1
        Me.Label27.Text = "Aggiungi materie prime specifiche per questo profilo." & Global.Microsoft.VisualBasic.ChrW(10) & "Configura le regole per def" &
    "inire quando e come queste materie prime devono essere utilizzate nella produzio" &
    "ne."
        '
        'dtComposizioneLav
        '
        Me.dtComposizioneLav.AllowUserToAddRows = False
        Me.dtComposizioneLav.AllowUserToDeleteRows = False
        Me.dtComposizioneLav.AllowUserToResizeColumns = False
        Me.dtComposizioneLav.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtComposizioneLav.BackgroundColor = System.Drawing.Color.White
        Me.dtComposizioneLav.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtComposizioneLav.EnableHeadersVisualStyles = False
        Me.dtComposizioneLav.Location = New System.Drawing.Point(6, 49)
        Me.dtComposizioneLav.MultiSelect = False
        Me.dtComposizioneLav.Name = "dtComposizioneLav"
        Me.dtComposizioneLav.ReadOnly = True
        Me.dtComposizioneLav.RowHeadersWidth = 51
        Me.dtComposizioneLav.RowTemplate.Height = 24
        Me.dtComposizioneLav.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtComposizioneLav.Size = New System.Drawing.Size(1184, 360)
        Me.dtComposizioneLav.TabIndex = 9
        '
        'PictureBox2
        '
        Me.PictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox2.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_rimuovi_48
        Me.PictureBox2.Location = New System.Drawing.Point(694, 21)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 8
        Me.PictureBox2.TabStop = False
        '
        'btnAddLav
        '
        Me.btnAddLav.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btnAddLav.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.btnAddLav.Location = New System.Drawing.Point(663, 21)
        Me.btnAddLav.Name = "btnAddLav"
        Me.btnAddLav.Size = New System.Drawing.Size(25, 25)
        Me.btnAddLav.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnAddLav.TabIndex = 7
        Me.btnAddLav.TabStop = False
        '
        'btnCercaLav
        '
        Me.btnCercaLav.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.btnCercaLav.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.btnCercaLav.Location = New System.Drawing.Point(632, 21)
        Me.btnCercaLav.Name = "btnCercaLav"
        Me.btnCercaLav.Size = New System.Drawing.Size(25, 25)
        Me.btnCercaLav.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnCercaLav.TabIndex = 6
        Me.btnCercaLav.TabStop = False
        '
        'txtLavAdd
        '
        Me.txtLavAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtLavAdd.Location = New System.Drawing.Point(6, 21)
        Me.txtLavAdd.Name = "txtLavAdd"
        Me.txtLavAdd.ReadOnly = True
        Me.txtLavAdd.Size = New System.Drawing.Size(620, 22)
        Me.txtLavAdd.TabIndex = 5
        '
        'Guarnizione
        '
        Me.Guarnizione.AutoSize = True
        Me.Guarnizione.Location = New System.Drawing.Point(534, 134)
        Me.Guarnizione.Name = "Guarnizione"
        Me.Guarnizione.Size = New System.Drawing.Size(71, 16)
        Me.Guarnizione.TabIndex = 80
        Me.Guarnizione.Text = "Garnizione"
        Me.Guarnizione.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'numC1
        '
        Me.numC1.Location = New System.Drawing.Point(408, 132)
        Me.numC1.Name = "numC1"
        Me.numC1.Size = New System.Drawing.Size(120, 22)
        Me.numC1.TabIndex = 79
        '
        'lblC1
        '
        Me.lblC1.AutoSize = True
        Me.lblC1.Location = New System.Drawing.Point(378, 134)
        Me.lblC1.Name = "lblC1"
        Me.lblC1.Size = New System.Drawing.Size(23, 16)
        Me.lblC1.TabIndex = 78
        Me.lblC1.Text = "C1"
        Me.lblC1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbGuarnizione
        '
        Me.cmbGuarnizione.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGuarnizione.FormattingEnabled = True
        Me.cmbGuarnizione.Location = New System.Drawing.Point(97, 150)
        Me.cmbGuarnizione.Name = "cmbGuarnizione"
        Me.cmbGuarnizione.Size = New System.Drawing.Size(189, 24)
        Me.cmbGuarnizione.TabIndex = 27
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 153)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 16)
        Me.Label3.TabIndex = 26
        Me.Label3.Text = "Guazrnizione:"
        '
        'FrmComposizioneProfilo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 1055)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.tsMP)
        Me.MinimizeBox = False
        Me.Name = "FrmComposizioneProfilo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FrmComposizioneProfilo"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tsMP.ResumeLayout(False)
        Me.tsMP.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dtLista, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.tabProfilo.ResumeLayout(False)
        Me.tpDatiBase.ResumeLayout(False)
        Me.tlpDatiBase.ResumeLayout(False)
        Me.pDatiBaseTop.ResumeLayout(False)
        Me.pDatiBaseTop.PerformLayout()
        CType(Me.picDxf, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProfilo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.tpMisureTecniche.ResumeLayout(False)
        Me.tpMisureTecniche.PerformLayout()
        CType(Me.numO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numK, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numJ, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numD1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numF, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numB, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picSezione, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tpComposizioneProfilo.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TabTaglioComponenti.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        CType(Me.dtComponentiTaglio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRimuovereProfiloInGriglia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picAggiungiProfiloInGriglia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRicercaProfiloBase, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage1.ResumeLayout(False)
        Me.GroupBox15.ResumeLayout(False)
        Me.GroupBox15.PerformLayout()
        CType(Me.dtComposizioneMP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddMP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCercaMP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tpLavorazioni.ResumeLayout(False)
        Me.GroupBox16.ResumeLayout(False)
        Me.GroupBox16.PerformLayout()
        CType(Me.dtComposizioneLav, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddLav, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCercaLav, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numC1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsMP As ToolStrip
    Friend WithEvents tsbNuovo As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsbSalva As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents btnElimina As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents btnModifica As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents btnEsci As ToolStripButton
    Friend WithEvents ToolStripSeparator5 As ToolStripSeparator
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCerca As TextBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents dtLista As DataGridView
    Friend WithEvents tabProfilo As TabControl
    Friend WithEvents tpDatiBase As TabPage
    Friend WithEvents tlpDatiBase As TableLayoutPanel
    Friend WithEvents pDatiBaseTop As Panel
    Friend WithEvents picDxf As PictureBox
    Friend WithEvents picProfilo As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNomeCertificato As TextBox
    Friend WithEvents btnCertificato As Button
    Friend WithEvents txtTrasmittanza As TextBox
    Friend WithEvents lblTrasmittanza As Label
    Friend WithEvents txtCodiceManuale As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbG4 As ComboBox
    Friend WithEvents cmbG3 As ComboBox
    Friend WithEvents cmbG2 As ComboBox
    Friend WithEvents chkAttivo As CheckBox
    Friend WithEvents cmbG1 As ComboBox
    Friend WithEvents lblGruppo As Label
    Friend WithEvents txtDescrizione As TextBox
    Friend WithEvents lblDescrizione As Label
    Friend WithEvents txtCodice As TextBox
    Friend WithEvents lblId As Label
    Friend WithEvents tpMisureTecniche As TabPage
    Friend WithEvents tpLavorazioni As TabPage
    Friend WithEvents lblD1Desc As Label
    Friend WithEvents numD1 As NumericUpDown
    Friend WithEvents lblD1 As Label
    Friend WithEvents cmbTipoTelaioMisure As ComboBox
    Friend WithEvents lblTipoTelaio As Label
    Friend WithEvents lblGDesc As Label
    Friend WithEvents lblFDesc As Label
    Friend WithEvents lblEDesc As Label
    Friend WithEvents lblDDesc As Label
    Friend WithEvents lblCDesc As Label
    Friend WithEvents lblBDesc As Label
    Friend WithEvents lblADesc As Label
    Friend WithEvents numG As NumericUpDown
    Friend WithEvents lblG As Label
    Friend WithEvents numF As NumericUpDown
    Friend WithEvents lblF As Label
    Friend WithEvents numE As NumericUpDown
    Friend WithEvents lblE As Label
    Friend WithEvents numD As NumericUpDown
    Friend WithEvents lblD As Label
    Friend WithEvents numC As NumericUpDown
    Friend WithEvents lblC As Label
    Friend WithEvents numB As NumericUpDown
    Friend WithEvents lblB As Label
    Friend WithEvents numA As NumericUpDown
    Friend WithEvents lblA As Label
    Friend WithEvents picSezione As PictureBox
    Friend WithEvents tpComposizioneProfilo As TabPage
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents GroupBox15 As GroupBox
    Friend WithEvents Label21 As Label
    Friend WithEvents dtComposizioneMP As DataGridView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnAddMP As PictureBox
    Friend WithEvents btnCercaMP As PictureBox
    Friend WithEvents txtMPadd As TextBox
    Friend WithEvents btnSalvaMP As Button
    Friend WithEvents GroupBox16 As GroupBox
    Friend WithEvents btnSalvaLav As Button
    Friend WithEvents Label27 As Label
    Friend WithEvents dtComposizioneLav As DataGridView
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnAddLav As PictureBox
    Friend WithEvents btnCercaLav As PictureBox
    Friend WithEvents txtLavAdd As TextBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents picRimuovereProfiloInGriglia As PictureBox
    Friend WithEvents picAggiungiProfiloInGriglia As PictureBox
    Friend WithEvents picRicercaProfiloBase As PictureBox
    Friend WithEvents txtProfiloBaseSel As TextBox
    Friend WithEvents tsbSalvacomp As Button
    Friend WithEvents dtComponentiTaglio As DataGridView
    Friend WithEvents TabTaglioComponenti As TabControl
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents TabPage6 As TabPage
    Friend WithEvents TabPage7 As TabPage
    Friend WithEvents TabPage8 As TabPage
    Friend WithEvents TabPage9 As TabPage
    Friend WithEvents TabPage10 As TabPage
    Friend WithEvents TabPage11 As TabPage
    Friend WithEvents TabPage12 As TabPage
    Friend WithEvents TabPage13 As TabPage
    Friend WithEvents TabPage14 As TabPage
    Friend WithEvents TabPage15 As TabPage
    Friend WithEvents btnSalvaTuttoTaglio As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents chkRiceveProfAccopiatore As CheckBox
    Friend WithEvents lblHDesc As Label
    Friend WithEvents numH As NumericUpDown
    Friend WithEvents lblH As Label
    Friend WithEvents chkAccopia As CheckBox
    Friend WithEvents lblKDesc As Label
    Friend WithEvents numK As NumericUpDown
    Friend WithEvents lblK As Label
    Friend WithEvents lblJDesc As Label
    Friend WithEvents numJ As NumericUpDown
    Friend WithEvents lblJ As Label
    Friend WithEvents lblIDesc As Label
    Friend WithEvents numI As NumericUpDown
    Friend WithEvents lblI As Label
    Friend WithEvents lblLDesc As Label
    Friend WithEvents numL As NumericUpDown
    Friend WithEvents lblL As Label
    Friend WithEvents lblODesc As Label
    Friend WithEvents numO As NumericUpDown
    Friend WithEvents lblO As Label
    Friend WithEvents lblNDesc As Label
    Friend WithEvents numN As NumericUpDown
    Friend WithEvents lblN As Label
    Friend WithEvents lblMDesc As Label
    Friend WithEvents numM As NumericUpDown
    Friend WithEvents lblM As Label
    Friend WithEvents Guarnizione As Label
    Friend WithEvents numC1 As NumericUpDown
    Friend WithEvents lblC1 As Label
    Friend WithEvents cmbGuarnizione As ComboBox
    Friend WithEvents Label3 As Label
End Class
