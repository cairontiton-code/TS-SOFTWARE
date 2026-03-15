<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.lblUtente = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblDataOra = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tmrOra = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuSistema = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestioneUtenti = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCambiaUtente = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuEsci = New System.Windows.Forms.ToolStripMenuItem()
        Me.JSDNJSDLNSNDToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAnagrafe = New System.Windows.Forms.ToolStripMenuItem()
        Me.AgenteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FornitoreToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PagamentiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCommerciale = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PreventiviToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PianificazioneToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuProduzione = New System.Windows.Forms.ToolStripMenuItem()
        Me.OrdiniToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TaglioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTecnico = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuProfili = New System.Windows.Forms.ToolStripMenuItem()
        Me.SistemiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GruppiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ColoreToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MateriaPrimaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProfiloTecnicoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PellicoleToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ImpostazioneToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BancoDatiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TroncatriceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VetroToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblUtente, Me.lblDataOra})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 498)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1109, 26)
        Me.StatusStrip1.TabIndex = 0
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'lblUtente
        '
        Me.lblUtente.Name = "lblUtente"
        Me.lblUtente.Size = New System.Drawing.Size(66, 20)
        Me.lblUtente.Text = "Utente: -"
        '
        'lblDataOra
        '
        Me.lblDataOra.Name = "lblDataOra"
        Me.lblDataOra.Size = New System.Drawing.Size(1028, 20)
        Me.lblDataOra.Spring = True
        Me.lblDataOra.Text = "--/--/---- --:--:--"
        Me.lblDataOra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblDataOra.Visible = False
        '
        'tmrOra
        '
        Me.tmrOra.Enabled = True
        Me.tmrOra.Interval = 1000
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuSistema, Me.mnuAnagrafe, Me.mnuCommerciale, Me.mnuProduzione, Me.mnuTecnico, Me.ImpostazioneToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1109, 28)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mnuSistema
        '
        Me.mnuSistema.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGestioneUtenti, Me.mnuCambiaUtente, Me.mnuEsci, Me.JSDNJSDLNSNDToolStripMenuItem})
        Me.mnuSistema.Name = "mnuSistema"
        Me.mnuSistema.Size = New System.Drawing.Size(75, 24)
        Me.mnuSistema.Text = "Sistema"
        '
        'mnuGestioneUtenti
        '
        Me.mnuGestioneUtenti.Name = "mnuGestioneUtenti"
        Me.mnuGestioneUtenti.Size = New System.Drawing.Size(199, 26)
        Me.mnuGestioneUtenti.Text = "Gestione Utenti"
        '
        'mnuCambiaUtente
        '
        Me.mnuCambiaUtente.Name = "mnuCambiaUtente"
        Me.mnuCambiaUtente.Size = New System.Drawing.Size(199, 26)
        Me.mnuCambiaUtente.Text = "Cambia utente"
        '
        'mnuEsci
        '
        Me.mnuEsci.Name = "mnuEsci"
        Me.mnuEsci.Size = New System.Drawing.Size(199, 26)
        Me.mnuEsci.Text = "Esci"
        '
        'JSDNJSDLNSNDToolStripMenuItem
        '
        Me.JSDNJSDLNSNDToolStripMenuItem.Name = "JSDNJSDLNSNDToolStripMenuItem"
        Me.JSDNJSDLNSNDToolStripMenuItem.Size = New System.Drawing.Size(199, 26)
        Me.JSDNJSDLNSNDToolStripMenuItem.Text = "JSDNJSDLNSND"
        '
        'mnuAnagrafe
        '
        Me.mnuAnagrafe.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AgenteToolStripMenuItem, Me.ClienteToolStripMenuItem, Me.FornitoreToolStripMenuItem, Me.PagamentiToolStripMenuItem})
        Me.mnuAnagrafe.Name = "mnuAnagrafe"
        Me.mnuAnagrafe.Size = New System.Drawing.Size(84, 24)
        Me.mnuAnagrafe.Text = "&Anagrafe"
        '
        'AgenteToolStripMenuItem
        '
        Me.AgenteToolStripMenuItem.Name = "AgenteToolStripMenuItem"
        Me.AgenteToolStripMenuItem.Size = New System.Drawing.Size(162, 26)
        Me.AgenteToolStripMenuItem.Text = "Agente"
        '
        'ClienteToolStripMenuItem
        '
        Me.ClienteToolStripMenuItem.Name = "ClienteToolStripMenuItem"
        Me.ClienteToolStripMenuItem.Size = New System.Drawing.Size(162, 26)
        Me.ClienteToolStripMenuItem.Text = "Cliente"
        '
        'FornitoreToolStripMenuItem
        '
        Me.FornitoreToolStripMenuItem.Name = "FornitoreToolStripMenuItem"
        Me.FornitoreToolStripMenuItem.Size = New System.Drawing.Size(162, 26)
        Me.FornitoreToolStripMenuItem.Text = "Fornitore"
        '
        'PagamentiToolStripMenuItem
        '
        Me.PagamentiToolStripMenuItem.Name = "PagamentiToolStripMenuItem"
        Me.PagamentiToolStripMenuItem.Size = New System.Drawing.Size(162, 26)
        Me.PagamentiToolStripMenuItem.Text = "Pagamenti"
        '
        'mnuCommerciale
        '
        Me.mnuCommerciale.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClientiToolStripMenuItem, Me.PreventiviToolStripMenuItem, Me.PianificazioneToolStripMenuItem})
        Me.mnuCommerciale.Name = "mnuCommerciale"
        Me.mnuCommerciale.Size = New System.Drawing.Size(111, 24)
        Me.mnuCommerciale.Text = "Commerciale"
        '
        'ClientiToolStripMenuItem
        '
        Me.ClientiToolStripMenuItem.Name = "ClientiToolStripMenuItem"
        Me.ClientiToolStripMenuItem.Size = New System.Drawing.Size(184, 26)
        Me.ClientiToolStripMenuItem.Text = "Clienti"
        '
        'PreventiviToolStripMenuItem
        '
        Me.PreventiviToolStripMenuItem.Name = "PreventiviToolStripMenuItem"
        Me.PreventiviToolStripMenuItem.Size = New System.Drawing.Size(184, 26)
        Me.PreventiviToolStripMenuItem.Text = "Preventivi"
        '
        'PianificazioneToolStripMenuItem
        '
        Me.PianificazioneToolStripMenuItem.Name = "PianificazioneToolStripMenuItem"
        Me.PianificazioneToolStripMenuItem.Size = New System.Drawing.Size(184, 26)
        Me.PianificazioneToolStripMenuItem.Text = "Pianificazione"
        '
        'mnuProduzione
        '
        Me.mnuProduzione.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OrdiniToolStripMenuItem, Me.TaglioToolStripMenuItem})
        Me.mnuProduzione.Name = "mnuProduzione"
        Me.mnuProduzione.Size = New System.Drawing.Size(98, 24)
        Me.mnuProduzione.Text = "Produzione"
        '
        'OrdiniToolStripMenuItem
        '
        Me.OrdiniToolStripMenuItem.Name = "OrdiniToolStripMenuItem"
        Me.OrdiniToolStripMenuItem.Size = New System.Drawing.Size(133, 26)
        Me.OrdiniToolStripMenuItem.Text = "Ordini"
        '
        'TaglioToolStripMenuItem
        '
        Me.TaglioToolStripMenuItem.Name = "TaglioToolStripMenuItem"
        Me.TaglioToolStripMenuItem.Size = New System.Drawing.Size(133, 26)
        Me.TaglioToolStripMenuItem.Text = "Taglio"
        '
        'mnuTecnico
        '
        Me.mnuTecnico.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuProfili, Me.SistemiToolStripMenuItem, Me.GruppiToolStripMenuItem, Me.ColoreToolStripMenuItem, Me.MateriaPrimaToolStripMenuItem, Me.ProfiloTecnicoToolStripMenuItem, Me.PellicoleToolStripMenuItem, Me.VetroToolStripMenuItem})
        Me.mnuTecnico.Name = "mnuTecnico"
        Me.mnuTecnico.Size = New System.Drawing.Size(73, 24)
        Me.mnuTecnico.Text = "Tecnico"
        '
        'mnuProfili
        '
        Me.mnuProfili.Name = "mnuProfili"
        Me.mnuProfili.Size = New System.Drawing.Size(224, 26)
        Me.mnuProfili.Text = "Profili"
        '
        'SistemiToolStripMenuItem
        '
        Me.SistemiToolStripMenuItem.Name = "SistemiToolStripMenuItem"
        Me.SistemiToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.SistemiToolStripMenuItem.Text = "Sistemi"
        '
        'GruppiToolStripMenuItem
        '
        Me.GruppiToolStripMenuItem.Name = "GruppiToolStripMenuItem"
        Me.GruppiToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.GruppiToolStripMenuItem.Text = "Gruppi"
        '
        'ColoreToolStripMenuItem
        '
        Me.ColoreToolStripMenuItem.Name = "ColoreToolStripMenuItem"
        Me.ColoreToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.ColoreToolStripMenuItem.Text = "Colore"
        '
        'MateriaPrimaToolStripMenuItem
        '
        Me.MateriaPrimaToolStripMenuItem.Name = "MateriaPrimaToolStripMenuItem"
        Me.MateriaPrimaToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.MateriaPrimaToolStripMenuItem.Text = "Materia Prima"
        '
        'ProfiloTecnicoToolStripMenuItem
        '
        Me.ProfiloTecnicoToolStripMenuItem.Name = "ProfiloTecnicoToolStripMenuItem"
        Me.ProfiloTecnicoToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.ProfiloTecnicoToolStripMenuItem.Text = "Profilo Tecnico"
        '
        'PellicoleToolStripMenuItem
        '
        Me.PellicoleToolStripMenuItem.Name = "PellicoleToolStripMenuItem"
        Me.PellicoleToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.PellicoleToolStripMenuItem.Text = "Pellicole"
        '
        'ImpostazioneToolStripMenuItem
        '
        Me.ImpostazioneToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BancoDatiToolStripMenuItem, Me.TroncatriceToolStripMenuItem})
        Me.ImpostazioneToolStripMenuItem.Name = "ImpostazioneToolStripMenuItem"
        Me.ImpostazioneToolStripMenuItem.Size = New System.Drawing.Size(113, 24)
        Me.ImpostazioneToolStripMenuItem.Text = "Impostazione"
        '
        'BancoDatiToolStripMenuItem
        '
        Me.BancoDatiToolStripMenuItem.Name = "BancoDatiToolStripMenuItem"
        Me.BancoDatiToolStripMenuItem.Size = New System.Drawing.Size(169, 26)
        Me.BancoDatiToolStripMenuItem.Text = "Banco Dati "
        '
        'TroncatriceToolStripMenuItem
        '
        Me.TroncatriceToolStripMenuItem.Name = "TroncatriceToolStripMenuItem"
        Me.TroncatriceToolStripMenuItem.Size = New System.Drawing.Size(169, 26)
        Me.TroncatriceToolStripMenuItem.Text = "Troncatrice"
        '
        'VetroToolStripMenuItem
        '
        Me.VetroToolStripMenuItem.Name = "VetroToolStripMenuItem"
        Me.VetroToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.VetroToolStripMenuItem.Text = "Vetro"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1109, 524)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents lblUtente As ToolStripStatusLabel
    Friend WithEvents lblDataOra As ToolStripStatusLabel
    Friend WithEvents tmrOra As Timer
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuSistema As ToolStripMenuItem
    Friend WithEvents mnuGestioneUtenti As ToolStripMenuItem
    Friend WithEvents mnuEsci As ToolStripMenuItem
    Friend WithEvents mnuTecnico As ToolStripMenuItem
    Friend WithEvents mnuProfili As ToolStripMenuItem
    Friend WithEvents SistemiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuProduzione As ToolStripMenuItem
    Friend WithEvents OrdiniToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TaglioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuCommerciale As ToolStripMenuItem
    Friend WithEvents ClientiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PreventiviToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuCambiaUtente As ToolStripMenuItem
    Friend WithEvents mnuAnagrafe As ToolStripMenuItem
    Friend WithEvents ClienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FornitoreToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AgenteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PagamentiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GruppiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ImpostazioneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BancoDatiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ColoreToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MateriaPrimaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProfiloTecnicoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TroncatriceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PianificazioneToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents JSDNJSDLNSNDToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PellicoleToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VetroToolStripMenuItem As ToolStripMenuItem
End Class
