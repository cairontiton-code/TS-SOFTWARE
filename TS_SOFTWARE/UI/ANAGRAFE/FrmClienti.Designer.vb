<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmClienti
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmClienti))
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
        Me.lblCodice = New System.Windows.Forms.Label()
        Me.txtCodice = New System.Windows.Forms.TextBox()
        Me.txtNome = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCognome = New System.Windows.Forms.TextBox()
        Me.lblCognome = New System.Windows.Forms.Label()
        Me.txtRagioneSociale = New System.Windows.Forms.TextBox()
        Me.lblRaggioneSociale = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPiva = New System.Windows.Forms.TextBox()
        Me.lblPiva = New System.Windows.Forms.Label()
        Me.txtCodiceFiscale = New System.Windows.Forms.TextBox()
        Me.lblCF = New System.Windows.Forms.Label()
        Me.txtSDI = New System.Windows.Forms.TextBox()
        Me.lblSDI = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtPEC = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtCellulare = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtReferente = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtSconto = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtNote = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.cmbTipoCliente = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.cmbAgente = New System.Windows.Forms.ComboBox()
        Me.cmbPagamento = New System.Windows.Forms.ComboBox()
        Me.txtIndirizzo = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtCivico = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtCAP = New System.Windows.Forms.TextBox()
        Me.asas = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtProvincia = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtNazione = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtRegione = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.cmbCitta = New System.Windows.Forms.ComboBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.tsClienti.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tsClienti
        '
        Me.tsClienti.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.tsClienti.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbNuovo, Me.ToolStripSeparator1, Me.tsbSalva, Me.ToolStripSeparator2, Me.tsbElimina, Me.ToolStripSeparator3, Me.tsbAnnulla, Me.ToolStripSeparator4, Me.tsbEsci, Me.ToolStripSeparator5, Me.tsbRicerca})
        Me.tsClienti.Location = New System.Drawing.Point(0, 0)
        Me.tsClienti.Name = "tsClienti"
        Me.tsClienti.Size = New System.Drawing.Size(996, 31)
        Me.tsClienti.TabIndex = 0
        Me.tsClienti.Text = "ToolStrip1"
        '
        'tsbNuovo
        '
        Me.tsbNuovo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.tsbNuovo.Image = CType(resources.GetObject("tsbNuovo.Image"), System.Drawing.Image)
        Me.tsbNuovo.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbNuovo.Name = "tsbNuovo"
        Me.tsbNuovo.Size = New System.Drawing.Size(29, 28)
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
        'lblCodice
        '
        Me.lblCodice.AutoSize = True
        Me.lblCodice.Location = New System.Drawing.Point(47, 53)
        Me.lblCodice.Name = "lblCodice"
        Me.lblCodice.Size = New System.Drawing.Size(53, 16)
        Me.lblCodice.TabIndex = 1
        Me.lblCodice.Text = "Codice:"
        '
        'txtCodice
        '
        Me.txtCodice.BackColor = System.Drawing.Color.Silver
        Me.txtCodice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodice.Enabled = False
        Me.txtCodice.Location = New System.Drawing.Point(106, 47)
        Me.txtCodice.Name = "txtCodice"
        Me.txtCodice.ReadOnly = True
        Me.txtCodice.Size = New System.Drawing.Size(107, 22)
        Me.txtCodice.TabIndex = 2
        '
        'txtNome
        '
        Me.txtNome.Location = New System.Drawing.Point(408, 82)
        Me.txtNome.Name = "txtNome"
        Me.txtNome.Size = New System.Drawing.Size(184, 22)
        Me.txtNome.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(355, 85)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Nome:"
        '
        'txtCognome
        '
        Me.txtCognome.Location = New System.Drawing.Point(106, 80)
        Me.txtCognome.Name = "txtCognome"
        Me.txtCognome.Size = New System.Drawing.Size(240, 22)
        Me.txtCognome.TabIndex = 2
        '
        'lblCognome
        '
        Me.lblCognome.AutoSize = True
        Me.lblCognome.Location = New System.Drawing.Point(31, 83)
        Me.lblCognome.Name = "lblCognome"
        Me.lblCognome.Size = New System.Drawing.Size(69, 16)
        Me.lblCognome.TabIndex = 5
        Me.lblCognome.Text = "Cognome:"
        '
        'txtRagioneSociale
        '
        Me.txtRagioneSociale.Location = New System.Drawing.Point(106, 108)
        Me.txtRagioneSociale.Name = "txtRagioneSociale"
        Me.txtRagioneSociale.Size = New System.Drawing.Size(486, 22)
        Me.txtRagioneSociale.TabIndex = 54
        '
        'lblRaggioneSociale
        '
        Me.lblRaggioneSociale.AutoSize = True
        Me.lblRaggioneSociale.Location = New System.Drawing.Point(12, 111)
        Me.lblRaggioneSociale.Name = "lblRaggioneSociale"
        Me.lblRaggioneSociale.Size = New System.Drawing.Size(88, 16)
        Me.lblRaggioneSociale.TabIndex = 10
        Me.lblRaggioneSociale.Text = "Rag. Sociale:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(47, 435)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Agente:"
        '
        'txtPiva
        '
        Me.txtPiva.Location = New System.Drawing.Point(106, 136)
        Me.txtPiva.Name = "txtPiva"
        Me.txtPiva.Size = New System.Drawing.Size(205, 22)
        Me.txtPiva.TabIndex = 5
        '
        'lblPiva
        '
        Me.lblPiva.AutoSize = True
        Me.lblPiva.Location = New System.Drawing.Point(57, 142)
        Me.lblPiva.Name = "lblPiva"
        Me.lblPiva.Size = New System.Drawing.Size(43, 16)
        Me.lblPiva.TabIndex = 14
        Me.lblPiva.Text = "P.IVA:"
        '
        'txtCodiceFiscale
        '
        Me.txtCodiceFiscale.Location = New System.Drawing.Point(408, 136)
        Me.txtCodiceFiscale.Name = "txtCodiceFiscale"
        Me.txtCodiceFiscale.Size = New System.Drawing.Size(184, 22)
        Me.txtCodiceFiscale.TabIndex = 6
        '
        'lblCF
        '
        Me.lblCF.AutoSize = True
        Me.lblCF.Location = New System.Drawing.Point(317, 142)
        Me.lblCF.Name = "lblCF"
        Me.lblCF.Size = New System.Drawing.Size(85, 16)
        Me.lblCF.TabIndex = 16
        Me.lblCF.Text = "Cod. Fiscale:"
        '
        'txtSDI
        '
        Me.txtSDI.Location = New System.Drawing.Point(105, 164)
        Me.txtSDI.Name = "txtSDI"
        Me.txtSDI.Size = New System.Drawing.Size(155, 22)
        Me.txtSDI.TabIndex = 7
        '
        'lblSDI
        '
        Me.lblSDI.AutoSize = True
        Me.lblSDI.Location = New System.Drawing.Point(68, 170)
        Me.lblSDI.Name = "lblSDI"
        Me.lblSDI.Size = New System.Drawing.Size(32, 16)
        Me.lblSDI.TabIndex = 18
        Me.lblSDI.Text = "SDI:"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(106, 284)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(254, 22)
        Me.txtEmail.TabIndex = 15
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(56, 290)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(44, 16)
        Me.lblEmail.TabIndex = 20
        Me.lblEmail.Text = "Email:"
        '
        'txtPEC
        '
        Me.txtPEC.Location = New System.Drawing.Point(106, 312)
        Me.txtPEC.Name = "txtPEC"
        Me.txtPEC.Size = New System.Drawing.Size(254, 22)
        Me.txtPEC.TabIndex = 16
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(63, 318)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(37, 16)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "PEC:"
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(106, 373)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(254, 22)
        Me.txtTelefono.TabIndex = 18
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(36, 379)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 16)
        Me.Label4.TabIndex = 26
        Me.Label4.Text = "Telefono:"
        '
        'txtCellulare
        '
        Me.txtCellulare.Location = New System.Drawing.Point(106, 340)
        Me.txtCellulare.Name = "txtCellulare"
        Me.txtCellulare.Size = New System.Drawing.Size(254, 22)
        Me.txtCellulare.TabIndex = 17
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(37, 346)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 16)
        Me.Label5.TabIndex = 24
        Me.Label5.Text = "Cellulare:"
        '
        'txtReferente
        '
        Me.txtReferente.Location = New System.Drawing.Point(106, 401)
        Me.txtReferente.Name = "txtReferente"
        Me.txtReferente.Size = New System.Drawing.Size(254, 22)
        Me.txtReferente.TabIndex = 19
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(31, 407)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 16)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "Referente:"
        '
        'txtSconto
        '
        Me.txtSconto.Location = New System.Drawing.Point(106, 489)
        Me.txtSconto.Name = "txtSconto"
        Me.txtSconto.Size = New System.Drawing.Size(254, 22)
        Me.txtSconto.TabIndex = 22
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(20, 467)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(80, 16)
        Me.Label7.TabIndex = 32
        Me.Label7.Text = "Pagamento:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(47, 495)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 16)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "Sconto:"
        '
        'txtNote
        '
        Me.txtNote.Location = New System.Drawing.Point(106, 517)
        Me.txtNote.Multiline = True
        Me.txtNote.Name = "txtNote"
        Me.txtNote.Size = New System.Drawing.Size(486, 196)
        Me.txtNote.TabIndex = 23
        Me.txtNote.UseSystemPasswordChar = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(61, 520)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(39, 16)
        Me.Label9.TabIndex = 35
        Me.Label9.Text = "Note:"
        '
        'cmbTipoCliente
        '
        Me.cmbTipoCliente.FormattingEnabled = True
        Me.cmbTipoCliente.Items.AddRange(New Object() {"AZIENDA", "PRIVATO", "PA", "ESTERO"})
        Me.cmbTipoCliente.Location = New System.Drawing.Point(408, 50)
        Me.cmbTipoCliente.Name = "cmbTipoCliente"
        Me.cmbTipoCliente.Size = New System.Drawing.Size(184, 24)
        Me.cmbTipoCliente.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(320, 58)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(82, 16)
        Me.Label10.TabIndex = 38
        Me.Label10.Text = "Tipo Cliente:"
        '
        'cmbAgente
        '
        Me.cmbAgente.FormattingEnabled = True
        Me.cmbAgente.Location = New System.Drawing.Point(106, 429)
        Me.cmbAgente.Name = "cmbAgente"
        Me.cmbAgente.Size = New System.Drawing.Size(486, 24)
        Me.cmbAgente.TabIndex = 20
        '
        'cmbPagamento
        '
        Me.cmbPagamento.FormattingEnabled = True
        Me.cmbPagamento.Location = New System.Drawing.Point(106, 459)
        Me.cmbPagamento.Name = "cmbPagamento"
        Me.cmbPagamento.Size = New System.Drawing.Size(254, 24)
        Me.cmbPagamento.TabIndex = 21
        '
        'txtIndirizzo
        '
        Me.txtIndirizzo.Location = New System.Drawing.Point(106, 197)
        Me.txtIndirizzo.Name = "txtIndirizzo"
        Me.txtIndirizzo.Size = New System.Drawing.Size(369, 22)
        Me.txtIndirizzo.TabIndex = 8
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(41, 203)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(58, 16)
        Me.Label11.TabIndex = 40
        Me.Label11.Text = "Indirizzo:"
        '
        'txtCivico
        '
        Me.txtCivico.Location = New System.Drawing.Point(534, 194)
        Me.txtCivico.Name = "txtCivico"
        Me.txtCivico.Size = New System.Drawing.Size(58, 22)
        Me.txtCivico.TabIndex = 9
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(481, 200)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(47, 16)
        Me.Label12.TabIndex = 42
        Me.Label12.Text = "Civico:"
        '
        'txtCAP
        '
        Me.txtCAP.Location = New System.Drawing.Point(106, 225)
        Me.txtCAP.Name = "txtCAP"
        Me.txtCAP.Size = New System.Drawing.Size(58, 22)
        Me.txtCAP.TabIndex = 10
        '
        'asas
        '
        Me.asas.AutoSize = True
        Me.asas.Location = New System.Drawing.Point(61, 231)
        Me.asas.Name = "asas"
        Me.asas.Size = New System.Drawing.Size(37, 16)
        Me.asas.TabIndex = 44
        Me.asas.Text = "CAP:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(170, 231)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(36, 16)
        Me.Label13.TabIndex = 46
        Me.Label13.Text = "Citta:"
        '
        'txtProvincia
        '
        Me.txtProvincia.Location = New System.Drawing.Point(321, 253)
        Me.txtProvincia.Name = "txtProvincia"
        Me.txtProvincia.Size = New System.Drawing.Size(65, 22)
        Me.txtProvincia.TabIndex = 13
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(249, 259)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(66, 16)
        Me.Label14.TabIndex = 48
        Me.Label14.Text = "Provincia:"
        '
        'txtNazione
        '
        Me.txtNazione.Location = New System.Drawing.Point(458, 253)
        Me.txtNazione.Name = "txtNazione"
        Me.txtNazione.Size = New System.Drawing.Size(134, 22)
        Me.txtNazione.TabIndex = 14
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(392, 259)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(60, 16)
        Me.Label15.TabIndex = 50
        Me.Label15.Text = "Nazione:"
        '
        'txtRegione
        '
        Me.txtRegione.Location = New System.Drawing.Point(105, 253)
        Me.txtRegione.Name = "txtRegione"
        Me.txtRegione.Size = New System.Drawing.Size(138, 22)
        Me.txtRegione.TabIndex = 12
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(39, 259)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(62, 16)
        Me.Label16.TabIndex = 52
        Me.Label16.Text = "Regione:"
        '
        'cmbCitta
        '
        Me.cmbCitta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCitta.FormattingEnabled = True
        Me.cmbCitta.Location = New System.Drawing.Point(212, 223)
        Me.cmbCitta.Name = "cmbCitta"
        Me.cmbCitta.Size = New System.Drawing.Size(263, 24)
        Me.cmbCitta.TabIndex = 11
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_più_48
        Me.PictureBox1.Location = New System.Drawing.Point(366, 459)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(24, 24)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 55
        Me.PictureBox1.TabStop = False
        '
        'FrmClienti
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(996, 725)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.cmbCitta)
        Me.Controls.Add(Me.txtRegione)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.txtNazione)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtProvincia)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtCAP)
        Me.Controls.Add(Me.asas)
        Me.Controls.Add(Me.txtCivico)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtIndirizzo)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.cmbPagamento)
        Me.Controls.Add(Me.cmbAgente)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.cmbTipoCliente)
        Me.Controls.Add(Me.txtNote)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtSconto)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtReferente)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtTelefono)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtCellulare)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtPEC)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.txtSDI)
        Me.Controls.Add(Me.lblSDI)
        Me.Controls.Add(Me.txtCodiceFiscale)
        Me.Controls.Add(Me.lblCF)
        Me.Controls.Add(Me.txtPiva)
        Me.Controls.Add(Me.lblPiva)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtRagioneSociale)
        Me.Controls.Add(Me.lblRaggioneSociale)
        Me.Controls.Add(Me.txtCognome)
        Me.Controls.Add(Me.lblCognome)
        Me.Controls.Add(Me.txtNome)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCodice)
        Me.Controls.Add(Me.lblCodice)
        Me.Controls.Add(Me.tsClienti)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmClienti"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FrmClienti"
        Me.tsClienti.ResumeLayout(False)
        Me.tsClienti.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents lblCodice As Label
    Friend WithEvents txtCodice As TextBox
    Friend WithEvents txtNome As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCognome As TextBox
    Friend WithEvents lblCognome As Label
    Friend WithEvents txtRagioneSociale As TextBox
    Friend WithEvents lblRaggioneSociale As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPiva As TextBox
    Friend WithEvents lblPiva As Label
    Friend WithEvents txtCodiceFiscale As TextBox
    Friend WithEvents lblCF As Label
    Friend WithEvents txtSDI As TextBox
    Friend WithEvents lblSDI As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtPEC As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCellulare As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtReferente As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSconto As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNote As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents tsbRicerca As ToolStripButton
    Friend WithEvents cmbTipoCliente As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents cmbAgente As ComboBox
    Friend WithEvents cmbPagamento As ComboBox
    Friend WithEvents txtIndirizzo As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtCivico As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtCAP As TextBox
    Friend WithEvents asas As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtProvincia As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtNazione As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtRegione As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents cmbCitta As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
