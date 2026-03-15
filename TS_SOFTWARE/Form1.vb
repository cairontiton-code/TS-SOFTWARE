Public Class Form1

    ' True = Form1 lavora come "router" all'avvio dell'app (decide Setup/Login).
    ' False = Form1 lavora come Home/Menu dopo il login.
    Private isRouter As Boolean = True

    ' Serve solo per test: mostra il MessageBox una sola volta
    Private giaMostratoTestOra As Boolean = False

    ' Costruttore standard: usato quando l'app avvia Form1 (router).
    Public Sub New()
        InitializeComponent()
        isRouter = True
    End Sub


    ' Costruttore per usare Form1 come Home/Menu dopo login.
    ' Esempio: New Form1(True) => homeMode = True => isRouter = False
    Public Sub New(homeMode As Boolean)
        InitializeComponent()
        isRouter = Not homeMode
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        ' Se Form1 NON è router, non fa redirect e resta come Home/Menu.
        If Not isRouter Then
            Me.Text = "TS_SOFTWARE - Home"

            ImpostaStatusStripHome()

            tmrOra.Interval = 1000
            tmrOra.Enabled = True
            tmrOra.Start()
            ' SOLO ADMIN vede il menu Gestione Utenti
            mnuGestioneUtenti.Visible = SessioneUtente.IsAdmin

            mnuTecnico.Visible = SessioneUtente.HaRuolo("TECNICO")
            mnuProduzione.Visible = SessioneUtente.HaRuolo("PRODUZIONE")
            mnuCommerciale.Visible = SessioneUtente.HaRuolo("COMMERCIALE")
            mnuAnagrafe.Visible = SessioneUtente.HaRuolo("ANAGRAFE")

            Return
        End If


        ' Router: nasconde Form1 e decide cosa aprire.
        Me.Hide()

        If AppConfig.DbValido() Then
            Dim f As New FrmLogin()
            f.Show()
        Else
            Dim f As New FrmSetupDatabase()
            f.Show()
        End If

    End Sub


    Private Sub tmrOra_Tick(sender As Object, e As EventArgs) Handles tmrOra.Tick
        If lblDataOra IsNot Nothing Then
            lblDataOra.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        End If
    End Sub

    ' Ricrea gli elementi della StatusStrip in modo sicuro (utente a sinistra, ora a destra)
    Private Sub ImpostaStatusStripHome()

        ' Forza un layout più stabile
        StatusStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow

        ' Pulisce e ricrea gli elementi (così non dipende dal Designer)
        StatusStrip1.Items.Clear()

        ' Label UTENTE (si prende lo spazio)
        lblUtente = New ToolStripStatusLabel()
        lblUtente.Name = "lblUtente"
        lblUtente.Text = "Utente: " & SessioneUtente.Username
        lblUtente.Spring = True
        lblUtente.TextAlign = ContentAlignment.MiddleLeft

        ' Label ORA (allineata a destra)
        lblDataOra = New ToolStripStatusLabel()
        lblDataOra.Name = "lblDataOra"
        lblDataOra.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        lblDataOra.Spring = False
        lblDataOra.Alignment = ToolStripItemAlignment.Right
        lblDataOra.TextAlign = ContentAlignment.MiddleRight

        StatusStrip1.Items.Add(lblUtente)
        StatusStrip1.Items.Add(lblDataOra)
    End Sub

    Private Sub mnuGestioneUtenti_Click(sender As Object, e As EventArgs) Handles mnuGestioneUtenti.Click
        Dim f As New FrmGestioneUtenti()
        f.ShowDialog()
    End Sub

    Private Sub mnuEsci_Click(sender As Object, e As EventArgs) Handles mnuEsci.Click
        AuditLogger.Registra(
    azione:="LOGOUT",
    modulo:="SISTEMA",
    recordId:=Nothing,
    dettagli:=$"Uscita programma da '{SessioneUtente.Username}'"
)

        Application.Exit()
    End Sub



    Private Sub ProfiliToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles mnuProfili.Click
        Dim f As New FrmProfiliAcquisto()
        f.ShowDialog()
    End Sub

    Private Sub mnuCambiaUtente_Click(sender As Object, e As EventArgs) Handles mnuCambiaUtente.Click

        ' Audit logout (se c'è un utente)
        If Not String.IsNullOrWhiteSpace(SessioneUtente.Username) Then
            AuditLogger.Registra("LOGOUT", "SISTEMA", Nothing, $"Logout utente '{SessioneUtente.Username}' (Cambia utente)")
        End If

        ' Pulisce sessione
        SessioneUtente.Reset()

        ' Mostra login e chiude Home
        Dim f As New FrmLogin()
        f.Show()

        Me.Close()

    End Sub

    Private Sub ClienteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClienteToolStripMenuItem.Click
        Dim f As New FrmClienti()
        f.ShowDialog()
    End Sub

    Private Sub mnuAnagrafe_Click(sender As Object, e As EventArgs) Handles mnuAnagrafe.Click

    End Sub

    Private Sub AgenteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AgenteToolStripMenuItem.Click

        Dim f As New FrmAgente()
        f.ShowDialog()

    End Sub

    Private Sub PagamentiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PagamentiToolStripMenuItem.Click
        Dim f As New FrmMetodiPagamento()
        f.ShowDialog()

    End Sub

    Private Sub FornitoreToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FornitoreToolStripMenuItem.Click
        Dim f As New FrmFornitori()
        f.ShowDialog()

    End Sub

    Private Sub GruppiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GruppiToolStripMenuItem.Click
        Dim f As New FrmGruppiProfili()
        f.ShowDialog()

    End Sub

    Private Sub BancoDatiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BancoDatiToolStripMenuItem.Click
        Dim f As New FrmSetupDatabase()
        f.ShowDialog()
    End Sub

    Private Sub ColoreToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ColoreToolStripMenuItem.Click
        Dim f As New FrmAnagrafeColori()
        f.ShowDialog()

    End Sub

    Private Sub MateriaPrimaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MateriaPrimaToolStripMenuItem.Click
        Dim f As New FrmMateriaPrima()
        f.ShowDialog()

    End Sub

    Private Sub ProfiloTecnicoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProfiloTecnicoToolStripMenuItem.Click
        Dim f As New FrmComposizioneProfilo()
        f.ShowDialog()
    End Sub





    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub PreventiviToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PreventiviToolStripMenuItem.Click

    End Sub

    Private Sub PianificazioneToolStripMenuItem_Click(sender As Object, e As EventArgs) _
Handles PianificazioneToolStripMenuItem.Click

        Using f As New FrmPianificazione()

            If f.ShowDialog() = DialogResult.OK Then

                '=========================================================
                ' Creo il modello partendo dalla scelta del catalogo
                '=========================================================
                Dim m As New ModelloElemento() With {
    .Origine = TS_SOFTWARE.OrigineApertura.DaCatalogo,
    .ClasseId = f.ClasseIdScelta,
    .FormaId = f.FormaIdScelta,
    .ClasseNome = f.ClasseNomeScelta,
    .TipoNome = f.TipoNomeScelto
}




                '=========================================================
                ' Apro la form dettaglio passando il modello
                '=========================================================
                Using det As New FrmDettaglioElementoOfferta(m)
                    det.ShowDialog()
                End Using

            End If


        End Using
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub JSDNJSDLNSNDToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles JSDNJSDLNSNDToolStripMenuItem.Click
        Dim f As New FrmTestDxfZero()
        f.ShowDialog()
    End Sub

    Private Sub PellicoleToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PellicoleToolStripMenuItem.Click
        Dim f As New FrmAnagrafePellicole()
        f.ShowDialog()
    End Sub

    Private Sub VetroToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VetroToolStripMenuItem.Click
        Dim f As New FrmAnagrafeVetro()
        f.ShowDialog()
    End Sub
End Class
