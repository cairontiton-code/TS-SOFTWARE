<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_TaglioComponenti
    Inherits System.Windows.Forms.UserControl

    'UserControl esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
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
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.numPezziUguali = New System.Windows.Forms.NumericUpDown()
        Me.numAltezzaXPiuPezzi = New System.Windows.Forms.NumericUpDown()
        Me.numSfridoPerc = New System.Windows.Forms.NumericUpDown()
        Me.txtVistaTaglio = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtCodiceDriver = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.picInfoVistaTaglio = New System.Windows.Forms.PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.picRicercaTroncatrice = New System.Windows.Forms.PictureBox()
        Me.cmbTroncatrice = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.picRicercaRipartoTaglio = New System.Windows.Forms.PictureBox()
        Me.cmbRipartoTaglio = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.numMaxTaglioAssieme = New System.Windows.Forms.NumericUpDown()
        Me.numPerditaXTaglio = New System.Windows.Forms.NumericUpDown()
        Me.numMaxRottamare = New System.Windows.Forms.NumericUpDown()
        Me.numMinRiutilizzo = New System.Windows.Forms.NumericUpDown()
        Me.numTaglioIntestatura = New System.Windows.Forms.NumericUpDown()
        Me.numLunghezzaBarra = New System.Windows.Forms.NumericUpDown()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.PictureBox8 = New System.Windows.Forms.PictureBox()
        Me.GroupBox10 = New System.Windows.Forms.GroupBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.btnSalvaDatiTagli = New System.Windows.Forms.Button()
        Me.GroupBox13 = New System.Windows.Forms.GroupBox()
        Me.lblRegoleVerticale = New System.Windows.Forms.Label()
        Me.cmbRegoleVerticale = New System.Windows.Forms.ComboBox()
        Me.numTaglioVerticale90 = New System.Windows.Forms.NumericUpDown()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.numTaglioVerticale45 = New System.Windows.Forms.NumericUpDown()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.GroupBox11 = New System.Windows.Forms.GroupBox()
        Me.lblRegoleOrizontale = New System.Windows.Forms.Label()
        Me.cmbRegoleOrizzontale = New System.Windows.Forms.ComboBox()
        Me.numTaglioOrizzontale90 = New System.Windows.Forms.NumericUpDown()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.numTaglioOrizzontale45 = New System.Windows.Forms.NumericUpDown()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.GroupBox8.SuspendLayout()
        CType(Me.numPezziUguali, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numAltezzaXPiuPezzi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numSfridoPerc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picInfoVistaTaglio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRicercaTroncatrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRicercaRipartoTaglio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox9.SuspendLayout()
        CType(Me.numMaxTaglioAssieme, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numPerditaXTaglio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numMaxRottamare, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numMinRiutilizzo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numTaglioIntestatura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numLunghezzaBarra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox10.SuspendLayout()
        Me.GroupBox13.SuspendLayout()
        CType(Me.numTaglioVerticale90, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numTaglioVerticale45, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox11.SuspendLayout()
        CType(Me.numTaglioOrizzontale90, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numTaglioOrizzontale45, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox8
        '
        Me.GroupBox8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox8.Controls.Add(Me.numPezziUguali)
        Me.GroupBox8.Controls.Add(Me.numAltezzaXPiuPezzi)
        Me.GroupBox8.Controls.Add(Me.numSfridoPerc)
        Me.GroupBox8.Controls.Add(Me.txtVistaTaglio)
        Me.GroupBox8.Controls.Add(Me.Label11)
        Me.GroupBox8.Controls.Add(Me.Label10)
        Me.GroupBox8.Controls.Add(Me.Label9)
        Me.GroupBox8.Controls.Add(Me.txtCodiceDriver)
        Me.GroupBox8.Controls.Add(Me.Label8)
        Me.GroupBox8.Controls.Add(Me.picInfoVistaTaglio)
        Me.GroupBox8.Controls.Add(Me.Label7)
        Me.GroupBox8.Controls.Add(Me.picRicercaTroncatrice)
        Me.GroupBox8.Controls.Add(Me.cmbTroncatrice)
        Me.GroupBox8.Controls.Add(Me.Label6)
        Me.GroupBox8.Controls.Add(Me.picRicercaRipartoTaglio)
        Me.GroupBox8.Controls.Add(Me.cmbRipartoTaglio)
        Me.GroupBox8.Controls.Add(Me.Label5)
        Me.GroupBox8.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(959, 129)
        Me.GroupBox8.TabIndex = 5
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Dati Taglio"
        '
        'numPezziUguali
        '
        Me.numPezziUguali.Location = New System.Drawing.Point(446, 95)
        Me.numPezziUguali.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numPezziUguali.Name = "numPezziUguali"
        Me.numPezziUguali.Size = New System.Drawing.Size(108, 22)
        Me.numPezziUguali.TabIndex = 20
        '
        'numAltezzaXPiuPezzi
        '
        Me.numAltezzaXPiuPezzi.Location = New System.Drawing.Point(567, 95)
        Me.numAltezzaXPiuPezzi.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numAltezzaXPiuPezzi.Name = "numAltezzaXPiuPezzi"
        Me.numAltezzaXPiuPezzi.Size = New System.Drawing.Size(108, 22)
        Me.numAltezzaXPiuPezzi.TabIndex = 19
        '
        'numSfridoPerc
        '
        Me.numSfridoPerc.Location = New System.Drawing.Point(9, 95)
        Me.numSfridoPerc.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numSfridoPerc.Name = "numSfridoPerc"
        Me.numSfridoPerc.Size = New System.Drawing.Size(108, 22)
        Me.numSfridoPerc.TabIndex = 19
        '
        'txtVistaTaglio
        '
        Me.txtVistaTaglio.Location = New System.Drawing.Point(446, 48)
        Me.txtVistaTaglio.Name = "txtVistaTaglio"
        Me.txtVistaTaglio.ReadOnly = True
        Me.txtVistaTaglio.Size = New System.Drawing.Size(205, 22)
        Me.txtVistaTaglio.TabIndex = 18
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(564, 76)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(118, 16)
        Me.Label11.TabIndex = 16
        Me.Label11.Text = "Altezza x piu Pezzi:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(443, 75)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(84, 16)
        Me.Label10.TabIndex = 14
        Me.Label10.Text = "Pezzi Uguali:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(6, 75)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(63, 16)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = " Sfrido %:"
        '
        'txtCodiceDriver
        '
        Me.txtCodiceDriver.Location = New System.Drawing.Point(226, 94)
        Me.txtCodiceDriver.Name = "txtCodiceDriver"
        Me.txtCodiceDriver.Size = New System.Drawing.Size(180, 22)
        Me.txtCodiceDriver.TabIndex = 11
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(223, 75)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(101, 16)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "Codice x Driver:"
        '
        'picInfoVistaTaglio
        '
        Me.picInfoVistaTaglio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picInfoVistaTaglio.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.picInfoVistaTaglio.Location = New System.Drawing.Point(657, 48)
        Me.picInfoVistaTaglio.Name = "picInfoVistaTaglio"
        Me.picInfoVistaTaglio.Size = New System.Drawing.Size(25, 25)
        Me.picInfoVistaTaglio.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picInfoVistaTaglio.TabIndex = 8
        Me.picInfoVistaTaglio.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(443, 29)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(82, 16)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Vista Taglio:"
        '
        'picRicercaTroncatrice
        '
        Me.picRicercaTroncatrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picRicercaTroncatrice.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.picRicercaTroncatrice.Location = New System.Drawing.Point(412, 48)
        Me.picRicercaTroncatrice.Name = "picRicercaTroncatrice"
        Me.picRicercaTroncatrice.Size = New System.Drawing.Size(25, 25)
        Me.picRicercaTroncatrice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picRicercaTroncatrice.TabIndex = 5
        Me.picRicercaTroncatrice.TabStop = False
        '
        'cmbTroncatrice
        '
        Me.cmbTroncatrice.FormattingEnabled = True
        Me.cmbTroncatrice.Items.AddRange(New Object() {"1 - PVC", "2 - ALLUMINIO"})
        Me.cmbTroncatrice.Location = New System.Drawing.Point(226, 48)
        Me.cmbTroncatrice.Name = "cmbTroncatrice"
        Me.cmbTroncatrice.Size = New System.Drawing.Size(180, 24)
        Me.cmbTroncatrice.TabIndex = 4
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(223, 29)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(71, 16)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "Trocatrice:"
        '
        'picRicercaRipartoTaglio
        '
        Me.picRicercaRipartoTaglio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picRicercaRipartoTaglio.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_ricerca_48
        Me.picRicercaRipartoTaglio.Location = New System.Drawing.Point(195, 48)
        Me.picRicercaRipartoTaglio.Name = "picRicercaRipartoTaglio"
        Me.picRicercaRipartoTaglio.Size = New System.Drawing.Size(25, 25)
        Me.picRicercaRipartoTaglio.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picRicercaRipartoTaglio.TabIndex = 2
        Me.picRicercaRipartoTaglio.TabStop = False
        '
        'cmbRipartoTaglio
        '
        Me.cmbRipartoTaglio.FormattingEnabled = True
        Me.cmbRipartoTaglio.Items.AddRange(New Object() {"1 - PVC", "2 - ALLUMINIO"})
        Me.cmbRipartoTaglio.Location = New System.Drawing.Point(9, 48)
        Me.cmbRipartoTaglio.Name = "cmbRipartoTaglio"
        Me.cmbRipartoTaglio.Size = New System.Drawing.Size(180, 24)
        Me.cmbRipartoTaglio.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 29)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(93, 16)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "RipartoTaglio:"
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.Label20)
        Me.GroupBox9.Controls.Add(Me.numMaxTaglioAssieme)
        Me.GroupBox9.Controls.Add(Me.numPerditaXTaglio)
        Me.GroupBox9.Controls.Add(Me.numMaxRottamare)
        Me.GroupBox9.Controls.Add(Me.numMinRiutilizzo)
        Me.GroupBox9.Controls.Add(Me.numTaglioIntestatura)
        Me.GroupBox9.Controls.Add(Me.numLunghezzaBarra)
        Me.GroupBox9.Controls.Add(Me.Label17)
        Me.GroupBox9.Controls.Add(Me.Label16)
        Me.GroupBox9.Controls.Add(Me.Label15)
        Me.GroupBox9.Controls.Add(Me.Label14)
        Me.GroupBox9.Controls.Add(Me.Label13)
        Me.GroupBox9.Controls.Add(Me.Label12)
        Me.GroupBox9.Controls.Add(Me.PictureBox8)
        Me.GroupBox9.Location = New System.Drawing.Point(3, 138)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(688, 221)
        Me.GroupBox9.TabIndex = 6
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Ottimizazzione della barra"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(15, 29)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(277, 16)
        Me.Label20.TabIndex = 18
        Me.Label20.Text = "* Tutte le misure sono in mm (milimetri)."
        '
        'numMaxTaglioAssieme
        '
        Me.numMaxTaglioAssieme.Location = New System.Drawing.Point(612, 186)
        Me.numMaxTaglioAssieme.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numMaxTaglioAssieme.Name = "numMaxTaglioAssieme"
        Me.numMaxTaglioAssieme.Size = New System.Drawing.Size(61, 22)
        Me.numMaxTaglioAssieme.TabIndex = 17
        '
        'numPerditaXTaglio
        '
        Me.numPerditaXTaglio.Location = New System.Drawing.Point(612, 158)
        Me.numPerditaXTaglio.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numPerditaXTaglio.Name = "numPerditaXTaglio"
        Me.numPerditaXTaglio.Size = New System.Drawing.Size(61, 22)
        Me.numPerditaXTaglio.TabIndex = 16
        '
        'numMaxRottamare
        '
        Me.numMaxRottamare.Location = New System.Drawing.Point(256, 153)
        Me.numMaxRottamare.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numMaxRottamare.Name = "numMaxRottamare"
        Me.numMaxRottamare.Size = New System.Drawing.Size(84, 22)
        Me.numMaxRottamare.TabIndex = 15
        '
        'numMinRiutilizzo
        '
        Me.numMinRiutilizzo.Location = New System.Drawing.Point(67, 154)
        Me.numMinRiutilizzo.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numMinRiutilizzo.Name = "numMinRiutilizzo"
        Me.numMinRiutilizzo.Size = New System.Drawing.Size(84, 22)
        Me.numMinRiutilizzo.TabIndex = 14
        '
        'numTaglioIntestatura
        '
        Me.numTaglioIntestatura.Location = New System.Drawing.Point(601, 71)
        Me.numTaglioIntestatura.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numTaglioIntestatura.Name = "numTaglioIntestatura"
        Me.numTaglioIntestatura.Size = New System.Drawing.Size(64, 22)
        Me.numTaglioIntestatura.TabIndex = 13
        '
        'numLunghezzaBarra
        '
        Me.numLunghezzaBarra.Location = New System.Drawing.Point(266, 71)
        Me.numLunghezzaBarra.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.numLunghezzaBarra.Name = "numLunghezzaBarra"
        Me.numLunghezzaBarra.Size = New System.Drawing.Size(108, 22)
        Me.numLunghezzaBarra.TabIndex = 8
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(443, 188)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(163, 16)
        Me.Label17.TabIndex = 12
        Me.Label17.Text = "Massimo Taglio Assieme:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(508, 160)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(98, 16)
        Me.Label16.TabIndex = 10
        Me.Label16.Text = "Perdita x taglio:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(52, 134)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(116, 16)
        Me.Label15.TabIndex = 8
        Me.Label15.Text = "Minimo per riutilizo"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(223, 134)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(151, 16)
        Me.Label14.TabIndex = 7
        Me.Label14.Text = "Massimo per Rottamare"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(572, 52)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(110, 16)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "Taglio intestatura"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(250, 52)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(136, 16)
        Me.Label12.TabIndex = 5
        Me.Label12.Text = "Lunghezza della Bara"
        '
        'PictureBox8
        '
        Me.PictureBox8.Image = Global.TS_SOFTWARE.My.Resources.Resources.BARRA_TAGLIO2
        Me.PictureBox8.Location = New System.Drawing.Point(6, 21)
        Me.PictureBox8.Name = "PictureBox8"
        Me.PictureBox8.Size = New System.Drawing.Size(676, 193)
        Me.PictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox8.TabIndex = 0
        Me.PictureBox8.TabStop = False
        '
        'GroupBox10
        '
        Me.GroupBox10.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox10.Controls.Add(Me.Button2)
        Me.GroupBox10.Controls.Add(Me.btnSalvaDatiTagli)
        Me.GroupBox10.Controls.Add(Me.GroupBox13)
        Me.GroupBox10.Controls.Add(Me.GroupBox11)
        Me.GroupBox10.Location = New System.Drawing.Point(3, 365)
        Me.GroupBox10.Name = "GroupBox10"
        Me.GroupBox10.Size = New System.Drawing.Size(1155, 140)
        Me.GroupBox10.TabIndex = 8
        Me.GroupBox10.TabStop = False
        Me.GroupBox10.Text = "Regole per tagli profili"
        '
        'Button2
        '
        Me.Button2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button2.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_modificare_48
        Me.Button2.Location = New System.Drawing.Point(1032, -478)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(58, 57)
        Me.Button2.TabIndex = 1
        Me.Button2.UseVisualStyleBackColor = True
        '
        'btnSalvaDatiTagli
        '
        Me.btnSalvaDatiTagli.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSalvaDatiTagli.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_salva_48__1_
        Me.btnSalvaDatiTagli.Location = New System.Drawing.Point(1096, -478)
        Me.btnSalvaDatiTagli.Name = "btnSalvaDatiTagli"
        Me.btnSalvaDatiTagli.Size = New System.Drawing.Size(58, 57)
        Me.btnSalvaDatiTagli.TabIndex = 0
        Me.btnSalvaDatiTagli.UseVisualStyleBackColor = True
        '
        'GroupBox13
        '
        Me.GroupBox13.Controls.Add(Me.lblRegoleVerticale)
        Me.GroupBox13.Controls.Add(Me.cmbRegoleVerticale)
        Me.GroupBox13.Controls.Add(Me.numTaglioVerticale90)
        Me.GroupBox13.Controls.Add(Me.Label22)
        Me.GroupBox13.Controls.Add(Me.numTaglioVerticale45)
        Me.GroupBox13.Controls.Add(Me.Label23)
        Me.GroupBox13.Location = New System.Drawing.Point(533, 31)
        Me.GroupBox13.Name = "GroupBox13"
        Me.GroupBox13.Size = New System.Drawing.Size(610, 100)
        Me.GroupBox13.TabIndex = 6
        Me.GroupBox13.TabStop = False
        Me.GroupBox13.Text = "Tagli Verticale"
        '
        'lblRegoleVerticale
        '
        Me.lblRegoleVerticale.AutoSize = True
        Me.lblRegoleVerticale.Location = New System.Drawing.Point(255, 27)
        Me.lblRegoleVerticale.Name = "lblRegoleVerticale"
        Me.lblRegoleVerticale.Size = New System.Drawing.Size(109, 16)
        Me.lblRegoleVerticale.TabIndex = 5
        Me.lblRegoleVerticale.Text = "Regole per figlio:"
        '
        'cmbRegoleVerticale
        '
        Me.cmbRegoleVerticale.FormattingEnabled = True
        Me.cmbRegoleVerticale.Items.AddRange(New Object() {"1 - NON CAMBIA NIENTE", "2 - CAMBIA DA 45º A 90º", "3 - CAMBIA DA 90º A 45º"})
        Me.cmbRegoleVerticale.Location = New System.Drawing.Point(255, 49)
        Me.cmbRegoleVerticale.Name = "cmbRegoleVerticale"
        Me.cmbRegoleVerticale.Size = New System.Drawing.Size(242, 24)
        Me.cmbRegoleVerticale.TabIndex = 4
        '
        'numTaglioVerticale90
        '
        Me.numTaglioVerticale90.Location = New System.Drawing.Point(160, 50)
        Me.numTaglioVerticale90.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numTaglioVerticale90.Minimum = New Decimal(New Integer() {999, 0, 0, -2147483648})
        Me.numTaglioVerticale90.Name = "numTaglioVerticale90"
        Me.numTaglioVerticale90.Size = New System.Drawing.Size(77, 22)
        Me.numTaglioVerticale90.TabIndex = 3
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(128, 52)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(26, 16)
        Me.Label22.TabIndex = 2
        Me.Label22.Text = "90º"
        '
        'numTaglioVerticale45
        '
        Me.numTaglioVerticale45.Location = New System.Drawing.Point(38, 50)
        Me.numTaglioVerticale45.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numTaglioVerticale45.Minimum = New Decimal(New Integer() {999, 0, 0, -2147483648})
        Me.numTaglioVerticale45.Name = "numTaglioVerticale45"
        Me.numTaglioVerticale45.Size = New System.Drawing.Size(77, 22)
        Me.numTaglioVerticale45.TabIndex = 1
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(6, 52)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(26, 16)
        Me.Label23.TabIndex = 0
        Me.Label23.Text = "45º"
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.lblRegoleOrizontale)
        Me.GroupBox11.Controls.Add(Me.cmbRegoleOrizzontale)
        Me.GroupBox11.Controls.Add(Me.numTaglioOrizzontale90)
        Me.GroupBox11.Controls.Add(Me.Label19)
        Me.GroupBox11.Controls.Add(Me.numTaglioOrizzontale45)
        Me.GroupBox11.Controls.Add(Me.Label18)
        Me.GroupBox11.Location = New System.Drawing.Point(4, 31)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Size = New System.Drawing.Size(523, 100)
        Me.GroupBox11.TabIndex = 0
        Me.GroupBox11.TabStop = False
        Me.GroupBox11.Text = "Tagli Orizontale"
        '
        'lblRegoleOrizontale
        '
        Me.lblRegoleOrizontale.AutoSize = True
        Me.lblRegoleOrizontale.Location = New System.Drawing.Point(255, 27)
        Me.lblRegoleOrizontale.Name = "lblRegoleOrizontale"
        Me.lblRegoleOrizontale.Size = New System.Drawing.Size(109, 16)
        Me.lblRegoleOrizontale.TabIndex = 5
        Me.lblRegoleOrizontale.Text = "Regole per figlio:"
        '
        'cmbRegoleOrizzontale
        '
        Me.cmbRegoleOrizzontale.FormattingEnabled = True
        Me.cmbRegoleOrizzontale.Items.AddRange(New Object() {"1 - NON CAMBIA NIENTE", "2 - CAMBIA DA 45º A 90º", "3 - CAMBIA DA 90º A 45º"})
        Me.cmbRegoleOrizzontale.Location = New System.Drawing.Point(255, 49)
        Me.cmbRegoleOrizzontale.Name = "cmbRegoleOrizzontale"
        Me.cmbRegoleOrizzontale.Size = New System.Drawing.Size(242, 24)
        Me.cmbRegoleOrizzontale.TabIndex = 4
        '
        'numTaglioOrizzontale90
        '
        Me.numTaglioOrizzontale90.Location = New System.Drawing.Point(160, 50)
        Me.numTaglioOrizzontale90.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numTaglioOrizzontale90.Minimum = New Decimal(New Integer() {999, 0, 0, -2147483648})
        Me.numTaglioOrizzontale90.Name = "numTaglioOrizzontale90"
        Me.numTaglioOrizzontale90.Size = New System.Drawing.Size(77, 22)
        Me.numTaglioOrizzontale90.TabIndex = 3
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(128, 52)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(26, 16)
        Me.Label19.TabIndex = 2
        Me.Label19.Text = "90º"
        '
        'numTaglioOrizzontale45
        '
        Me.numTaglioOrizzontale45.Location = New System.Drawing.Point(38, 50)
        Me.numTaglioOrizzontale45.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        Me.numTaglioOrizzontale45.Minimum = New Decimal(New Integer() {999, 0, 0, -2147483648})
        Me.numTaglioOrizzontale45.Name = "numTaglioOrizzontale45"
        Me.numTaglioOrizzontale45.Size = New System.Drawing.Size(60, 22)
        Me.numTaglioOrizzontale45.TabIndex = 1
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(6, 52)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(26, 16)
        Me.Label18.TabIndex = 0
        Me.Label18.Text = "45º"
        '
        'UC_TaglioComponenti
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupBox10)
        Me.Controls.Add(Me.GroupBox9)
        Me.Controls.Add(Me.GroupBox8)
        Me.Name = "UC_TaglioComponenti"
        Me.Size = New System.Drawing.Size(1174, 661)
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        CType(Me.numPezziUguali, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numAltezzaXPiuPezzi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numSfridoPerc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picInfoVistaTaglio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRicercaTroncatrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRicercaRipartoTaglio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        CType(Me.numMaxTaglioAssieme, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numPerditaXTaglio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numMaxRottamare, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numMinRiutilizzo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numTaglioIntestatura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numLunghezzaBarra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox10.ResumeLayout(False)
        Me.GroupBox13.ResumeLayout(False)
        Me.GroupBox13.PerformLayout()
        CType(Me.numTaglioVerticale90, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numTaglioVerticale45, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox11.ResumeLayout(False)
        Me.GroupBox11.PerformLayout()
        CType(Me.numTaglioOrizzontale90, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numTaglioOrizzontale45, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents numPezziUguali As NumericUpDown
    Friend WithEvents numAltezzaXPiuPezzi As NumericUpDown
    Friend WithEvents numSfridoPerc As NumericUpDown
    Friend WithEvents txtVistaTaglio As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCodiceDriver As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents picInfoVistaTaglio As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents picRicercaTroncatrice As PictureBox
    Friend WithEvents cmbTroncatrice As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents picRicercaRipartoTaglio As PictureBox
    Friend WithEvents cmbRipartoTaglio As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents Label20 As Label
    Friend WithEvents numMaxTaglioAssieme As NumericUpDown
    Friend WithEvents numPerditaXTaglio As NumericUpDown
    Friend WithEvents numMaxRottamare As NumericUpDown
    Friend WithEvents numMinRiutilizzo As NumericUpDown
    Friend WithEvents numTaglioIntestatura As NumericUpDown
    Friend WithEvents numLunghezzaBarra As NumericUpDown
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents GroupBox10 As GroupBox
    Friend WithEvents Button2 As Button
    Friend WithEvents btnSalvaDatiTagli As Button
    Friend WithEvents GroupBox13 As GroupBox
    Friend WithEvents lblRegoleVerticale As Label
    Friend WithEvents cmbRegoleVerticale As ComboBox
    Friend WithEvents numTaglioVerticale90 As NumericUpDown
    Friend WithEvents Label22 As Label
    Friend WithEvents numTaglioVerticale45 As NumericUpDown
    Friend WithEvents Label23 As Label
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents lblRegoleOrizontale As Label
    Friend WithEvents cmbRegoleOrizzontale As ComboBox
    Friend WithEvents numTaglioOrizzontale90 As NumericUpDown
    Friend WithEvents Label19 As Label
    Friend WithEvents numTaglioOrizzontale45 As NumericUpDown
    Friend WithEvents Label18 As Label
End Class
