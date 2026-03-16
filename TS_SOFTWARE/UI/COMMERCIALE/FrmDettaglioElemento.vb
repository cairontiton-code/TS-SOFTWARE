Option Strict On

Imports System
Imports System.Data.SQLite
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Collections.Generic
Imports System.Diagnostics

Public Class FrmDettaglioElemento
    '=========================================================
    ' RITORNO SCELTA ANTA PROVVISORIA
    '=========================================================
    Public Property CellNumeroAnte As Integer = 1
    Public Property CellTipoElemento As String = "FINESTRA"
    Public Property CellFerramentaMarchioId As Integer = 0
    Public Property CellFerramentaModelloId As Integer = 0
    Public Property CellSchemaFerramentaId As Integer = 0
    Public Property CellHandleId As Integer = 0
    Public Property CellHandleColorId As Integer = 0
    Public Property CellAntaPrincipaleDestra As Boolean = False
    Public Property CellProfiloScambioBattutaId As Integer = 0


    '========================================================
    ' INPUT: modalità click VETRO (priorità sopra cella)
    '========================================================
    Public Property IsVetroClick As Boolean = False
    Public Property ClickedVetroCellIndex As Integer = -1
    Public Property ClickedVetroModuleIndex As Integer = 0
    Public Property ClickedVetroInnerCellIndex As Integer = 0

    '========================================================
    ' OUTPUT: ELIMINA VETRO (usato quando IsVetroClick=True e picEscludere cliccato)
    '========================================================
    Public Property RichiestaEliminaVetro As Boolean = False

    '========================================================
    ' OUTPUT: FERMAVETRO selezionato
    '========================================================
    Public Property SelectedFermaVetroId As Integer = 0

    '========================================================
    ' INPUT: profilo LEFT da usare per regola vetro (Misure.C)
    '========================================================
    Public Property ProfiloLeftCellaId As Integer = 0

    '========================================================
    ' INPUT: spessore del vetro già inserito nella cella (mm)
    '========================================================
    Public Property VetroSpessoreMM As Double = 0

    '========================================================
    ' CELLA UI: selezione grafica
    '========================================================
    Private _cellSelected As String = "" ' "ANTA" / "VETRO" / "PANNELLO"
    '========================================================
    ' OUTPUT: TAGLIO ZETA
    '========================================================
    Public Property RichiestaTagliaZeta As Boolean = False
    Public Property TaglioZetaMM As Integer = 0
    Public Property ZetaTotaleMM As Integer = 0
    Public Property TaglioZetaLato As LatoTelaio? = Nothing

    '--- modalità click cella
    Public Property IsCellClick As Boolean = False
    Public Property ClickedCellIndex As Integer = -1

    '--- dati cella (input/output)
    Public Property CellKind As TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind
    Public Property CellFillKind As TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind
    Public Property CellVetroId As Integer
    Public Property CellPannelloId As Integer
    Public Property CellApertura As TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind
    Public Property CellManoDestra As Boolean



    '=========================================================
    ' INPUT (passati dal chiamante)
    '=========================================================
    Public Property LatoSelezionato As LatoTelaio
    Public Property ProfiloIdLato As Integer
    '========================================================
    ' INPUT: profilo ID del pezzo accoppiatore cliccato (per label)
    '========================================================
    Public Property ClickedAccProfiloId As Integer = 0
    '=========================================================
    ' INPUT: modalità apertura
    '=========================================================
    Public Property IsRootClick As Boolean = False

    '=========================================================
    ' OUTPUT (risultato selezione accoppiatore)
    '=========================================================
    Public Property AccoppiatoreProfiloId As Integer = 0
    Public Property AccoppiatoreA_Esterna As Single = 0.0F
    Public Property AccoppiatoreB_Interna As Single = 0.0F

    '========================================================
    ' ACCOPPIATORI - RICHIESTA ESCLUSIONE (ritorno al chiamante)
    '========================================================
    ' Questo valore viene impostato dal chiamante quando l’utente clicca un nodo accoppiatore
    Public Property ClickedAccNodeId As Integer = 0

    ' Backing fields (servono perché le property sono ReadOnly)
    Private _richiestaEscludiAcc As Boolean = False
    Private _escludiDaNodeId As Integer = 0

    Public Property ClickedDivNodeId As Integer

    '=========================================================
    ' OUTPUT ROOT: profilo scelto per la divisione
    '=========================================================
    '=========================================================
    ' OUTPUT DIVISIONE (montante/traverso) - ritorno al chiamante
    '=========================================================
    Public Property DivisioneProfiloId As Integer = 0
    Public Property DivisioneA_Esterna As Single = 0.0F
    Public Property DivisioneB_Interna As Single = 0.0F

    '=========================================================
    ' INPUT: cella target (leaf selezionata) in WORLD/mm
    '=========================================================
    Public Property CellaTargetInternoMM As RectangleF
    Public Property CellaTargetEsternoMM As RectangleF

    '========================================================
    ' OUTPUT: richiesta eliminazione DIVISIONE (Montante/Traverso)
    '========================================================
    Public Property RichiestaEliminaDiv As Boolean = False
    Public Property EliminaDivNodeId As Integer = 0





    '=========================================================
    ' OUTPUT ROOT: richiesta inserimento divisione (montante/traverso)
    '=========================================================
    Public Enum TipoDivisioneRichiesta
        Nessuna = 0
        Montante = 1
        Traverso = 2
    End Enum

    Public Property RootDivisioneRichiesta As TipoDivisioneRichiesta = TipoDivisioneRichiesta.Nessuna


    ' Risultato che il chiamante leggerà dopo ShowDialog()
    Public ReadOnly Property RichiestaEscludiAcc As Boolean
        Get
            Return _richiestaEscludiAcc
        End Get
    End Property

    Public ReadOnly Property EscludiDaNodeId As Integer
        Get
            Return _escludiDaNodeId
        End Get
    End Property

    '=========================================================
    ' RUNTIME (parametri infrastruttura)
    '=========================================================
    Private ReadOnly _marchioId As Integer
    Private ReadOnly _sistemaId As Integer
    Private ReadOnly _connStr As String
    Private ReadOnly _openAtScreenPoint As Point?

    '=========================================================
    ' DESIGNER
    '=========================================================
    Public Sub New()
        InitializeComponent()
    End Sub

    '=========================================================
    ' COSTRUTTORE "NORMALE" (click su lato / accoppiatore)
    '=========================================================
    Public Sub New(lato As LatoTelaio,
                   profiloId As Integer,
                   screenPoint As Point,
                   marchioId As Integer,
                   sistemaId As Integer,
                   connStr As String,
                   Optional accPresenteId As Integer = 0)

        Me.New() ' IMPORTANTISSIMO: una sola InitializeComponent()

        Me.IsRootClick = False
        Me.LatoSelezionato = lato
        Me.ProfiloIdLato = profiloId

        _openAtScreenPoint = screenPoint
        _marchioId = marchioId
        _sistemaId = sistemaId
        _connStr = connStr

        ' Se clicco su accoppiatore già esistente, salvo l’ID
        If accPresenteId > 0 Then
            Me.AccoppiatoreProfiloId = accPresenteId
        End If

        Me.Text = $"Dettaglio Lato: {lato}"
    End Sub
    Public Sub New(isRootClick As Boolean,
               latoSelezionato As Nullable(Of LatoTelaio),
               profiloIdLato As Integer,
               openAtScreenPoint As Point,
               marchioId As Integer,
               sistemaId As Integer,
               connStr As String,
               accPresenteId As Integer)

        Me.New() ' IMPORTANTISSIMO: una sola InitializeComponent()

        Me.IsRootClick = isRootClick

        ' In ROOT non serve un lato, ma se vuoi lo memorizzo “safe”
        If latoSelezionato.HasValue Then
            Me.LatoSelezionato = latoSelezionato.Value
        End If

        Me.ProfiloIdLato = profiloIdLato
        Me.AccoppiatoreProfiloId = accPresenteId

        _openAtScreenPoint = openAtScreenPoint
        _marchioId = marchioId
        _sistemaId = sistemaId
        _connStr = connStr

        Me.Text = If(isRootClick, "Dettaglio (ROOT)", "Dettaglio")
    End Sub

    '=========================================================
    ' LOAD
    '=========================================================
    Private Sub FrmDettaglioElemento_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '-----------------------------------------------------
        ' 0) Sicurezza controllo essenziale
        '-----------------------------------------------------
        If picProfiloSuplementare Is Nothing Then
            MessageBox.Show("ERRORE: picProfiloSuplementare non esiste nel Designer.",
                            "Errore",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Return
        End If

        '-----------------------------------------------------
        ' 1) DEBUG INGRESSO DATI
        '-----------------------------------------------------
        Debug.WriteLine("======================================")
        Debug.WriteLine("[FrmDettaglioElemento_Load]")
        Debug.WriteLine($"IsRootClick     = {IsRootClick}")
        Debug.WriteLine($"LatoSelezionato = {LatoSelezionato}")
        Debug.WriteLine($"ProfiloIdLato   = {ProfiloIdLato}")
        Debug.WriteLine($"AccPresenteId   = {AccoppiatoreProfiloId}")
        Debug.WriteLine($"MarchioId       = {_marchioId}")
        Debug.WriteLine($"SistemaId       = {_sistemaId}")
        Debug.WriteLine("======================================")

        '-----------------------------------------------------
        ' 2) Aggiorna Label Info (MOSTRA ID PROFILO CORRETTO)
        '-----------------------------------------------------
        Dim ctrlArr As Control() = Me.Controls.Find("lblElemento", True)

        If ctrlArr Is Nothing OrElse ctrlArr.Length = 0 Then
            Debug.WriteLine("ERRORE: lblElemento NON trovato")
        ElseIf Not TypeOf ctrlArr(0) Is Label Then
            Debug.WriteLine("ERRORE: ctrlArr(0) NON è una Label")
        Else

            ' Testo lato (in ROOT non abbiamo un lato “vero”)
            Dim latoTxt As String = If(IsRootClick, "ROOT", LatoSelezionato.ToString())

            ' ID profilo del lato (telaio) passato dal chiamante
            Dim profiloLatoTxt As String = If(ProfiloIdLato > 0, ProfiloIdLato.ToString(), "-")

            ' ID profilo accoppiatore cliccato (pezzo sotto al mouse)
            ' Se non c’è un pezzo cliccato, mostro l’ultimo acc presente (AccoppiatoreProfiloId) se c’è
            Dim profiloAccTxt As String =
        If(ClickedAccProfiloId > 0,
           ClickedAccProfiloId.ToString(),
           If(AccoppiatoreProfiloId > 0, AccoppiatoreProfiloId.ToString(), "-"))

            DirectCast(ctrlArr(0), Label).Text =
        $"Lato: {latoTxt}  |  " &
        $"Profilo Lato: {profiloLatoTxt}  |  " &
        $"Profilo Acc: {profiloAccTxt}  |  " &
        $"Marchio: {_marchioId}  |  " &
        $"Sistema: {_sistemaId}"

        End If

        '-----------------------------------------------------
        ' 3) MODALITÀ VETRO: SOLO 4 pulsanti (taglio / escludere / fermavetro)
        '-----------------------------------------------------
        If IsVetroClick Then
            ApplicaModalitaVetroUI()
            Return
        End If


        '-----------------------------------------------------
        ' 3A) MODALITÀ ROOT + CELLA (click su CELLA ma voglio anche split)
        '-----------------------------------------------------
        If IsRootClick AndAlso IsCellClick Then
            ApplicaModalitaCellaUI()   ' già include anche picSplitMontante/Traverso
            PreSelezionaCellaUI()
            Return
        End If

        '-----------------------------------------------------
        ' 3) MODALITÀ ROOT: SOLO picSplitMontante e picSplitTraverso
        '-----------------------------------------------------
        If IsRootClick Then
            ApplicaModalitaRootUI()
            Return
        End If

        '-----------------------------------------------------
        ' 3B) MODALITÀ CELLA: solo contenuti cella (+ split già dentro ApplicaModalitaCellaUI)
        '-----------------------------------------------------
        If IsCellClick Then
            ApplicaModalitaCellaUI()
            PreSelezionaCellaUI()
            Return
        End If
        '-----------------------------------------------------
        ' 3C) MODALITÀ TELAIO/ACC: nasconde controlli non pertinenti
        '-----------------------------------------------------
        ApplicaModalitaTelaioUI()

        '-----------------------------------------------------
        ' 4) Regola visibilità / UI accoppiatore (NON ROOT)
        '-----------------------------------------------------
        Dim idDaControllare As Integer =
            If(AccoppiatoreProfiloId > 0, AccoppiatoreProfiloId, ProfiloIdLato)

        Debug.WriteLine($"[LOAD] idDaControllare={idDaControllare}")

        AggiornaUIAccoppiatore(idDaControllare)
        '-----------------------------------------------------
        ' 5) Regola visibilità TAGLIO ZETA (NON ROOT)
        '-----------------------------------------------------
        AggiornaUITagliaZeta(ProfiloIdLato)

    End Sub
    '========================================================
    ' SAFE default per strutture CellsJson (se non esistono già)
    '========================================================
    Private Sub EnsureCellDefaults()
        ' Se nel tuo JsonCellsContent queste cose esistono già, NON duplicare.
        ' Qui serve solo per evitare NullReference se Fill/Anta sono Nothing.
    End Sub
    '=========================================================
    ' Modalità TELAIO/ACC: nasconde i controlli non pertinenti
    ' (split, anta, vetro, pannello, fermavetro)
    '=========================================================
    Private Sub ApplicaModalitaTelaioUI()
        If picSplitMontante IsNot Nothing Then picSplitMontante.Visible = False
        If picSplitTraverso IsNot Nothing Then picSplitTraverso.Visible = False
        If PicAnta IsNot Nothing Then PicAnta.Visible = False
        If PicVetro IsNot Nothing Then PicVetro.Visible = False
        If PicPanello IsNot Nothing Then PicPanello.Visible = False
        If PicFermaVetro IsNot Nothing Then PicFermaVetro.Visible = False
    End Sub

    '=========================================================
    ' Modalità CELLA: mostra PicAnta/PicVetro/PicPanello
    ' + (FIX) mostra anche picSplitMontante/picSplitTraverso
    '=========================================================
    Private Sub ApplicaModalitaCellaUI()

        NascondiTuttiControlliRicorsivo(Me)

        If PicAnta IsNot Nothing Then RendiVisibileConPadri(PicAnta)
        If PicVetro IsNot Nothing Then RendiVisibileConPadri(PicVetro)
        If PicPanello IsNot Nothing Then RendiVisibileConPadri(PicPanello)

        ' ✅ FIX: voglio poter inserire divisioni anche da cella
        If picSplitMontante IsNot Nothing Then RendiVisibileConPadri(picSplitMontante)
        If picSplitTraverso IsNot Nothing Then RendiVisibileConPadri(picSplitTraverso)

        Me.Text = $"Dettaglio Cella #{ClickedCellIndex}"
    End Sub

    '=========================================================
    ' Modalità ROOT: nascondo tutto e riattivo solo i 2 pulsanti
    ' (ATTENZIONE: usa RendiVisibileConPadri per riaccendere i parent)
    '=========================================================
    Private Sub ApplicaModalitaRootUI()

        ' Nascondo tutto (anche dentro Panel/Tab/GroupBox ecc.)
        NascondiTuttiControlliRicorsivo(Me)

        ' Riattivo SOLO questi due + TUTTI i loro genitori
        If picSplitMontante IsNot Nothing Then
            RendiVisibileConPadri(picSplitMontante)
        End If

        If picSplitTraverso IsNot Nothing Then
            RendiVisibileConPadri(picSplitTraverso)
        End If

    End Sub


    Private Sub NascondiTuttiControlliRicorsivo(parent As Control)
        If parent Is Nothing Then Exit Sub

        For Each c As Control In parent.Controls
            c.Visible = False
            If c.HasChildren Then
                NascondiTuttiControlliRicorsivo(c)
            End If
        Next
    End Sub


    '=========================================================
    ' POSIZIONAMENTO vicino al punto di click
    '=========================================================
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)

        If Not _openAtScreenPoint.HasValue Then Return

        Dim desired As New Point(_openAtScreenPoint.Value.X + 10, _openAtScreenPoint.Value.Y + 10)

        Dim scr As Screen = Screen.FromPoint(_openAtScreenPoint.Value)
        Dim wa As Rectangle = scr.WorkingArea

        Dim x As Integer = desired.X
        Dim y As Integer = desired.Y

        If x + Me.Width > wa.Right Then x = wa.Right - Me.Width
        If y + Me.Height > wa.Bottom Then y = wa.Bottom - Me.Height
        If x < wa.Left Then x = wa.Left
        If y < wa.Top Then y = wa.Top

        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point(x, y)
    End Sub

    '=========================================================
    ' AggiornaUIAccoppiatore
    ' - Mostra/abilita picProfiloSuplementare SOLO se:
    '   ProfiliTecnici.riceve_prof_accopiatore (o fallback) = 1
    '=========================================================
    Private Sub AggiornaUIAccoppiatore(profiloIdSelezionato As Integer)

        If picProfiloSuplementare Is Nothing Then Return

        ' Default: nascosta/disabilitata
        picProfiloSuplementare.Visible = False
        picProfiloSuplementare.Enabled = False
        picProfiloSuplementare.Cursor = Cursors.Default

        ' Se non ho un ID valido esco
        If profiloIdSelezionato <= 0 Then
            Debug.WriteLine($"[AggiornaUIAccoppiatore] Skip: profiloIdSelezionato<=0 ({profiloIdSelezionato})")
            Exit Sub
        End If

        Try
            Using cn As New SQLiteConnection(_connStr)
                cn.Open()

                ' 1) Trovo la colonna giusta nel DB
                Dim colName As String = Nothing

                If ColonnaEsiste(cn, "ProfiliTecnici", "riceve_prof_accopiatore") Then
                    colName = "riceve_prof_accopiatore"      ' UNA P
                ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "riceve_prof_accoppiatore") Then
                    colName = "riceve_prof_accoppiatore"     ' DUE P (fallback)
                Else
                    Debug.WriteLine("[AggiornaUIAccoppiatore] ERROR: Colonna non trovata (riceve_prof_accopiatore / riceve_prof_accoppiatore)")
                    Exit Sub
                End If

                ' 2) Leggo valore
                Dim sql As String = $"SELECT COALESCE({colName},0) FROM ProfiliTecnici WHERE id=@id LIMIT 1;"

                Using cmd As New SQLiteCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@id", profiloIdSelezionato)

                    Dim v As Object = cmd.ExecuteScalar()
                    Dim raw As String = If(v Is Nothing OrElse v Is DBNull.Value, "NULL", v.ToString().Trim())

                    Debug.WriteLine($"[AggiornaUIAccoppiatore] id={profiloIdSelezionato} col={colName} raw={raw}")

                    ' 3) Converto in Boolean (1 / SI)
                    Dim riceve As Boolean = False

                    If v IsNot Nothing AndAlso v IsNot DBNull.Value Then
                        Dim n As Integer
                        If Integer.TryParse(raw, n) Then
                            riceve = (n = 1)
                        Else
                            riceve =
                                raw.Equals("SI", StringComparison.OrdinalIgnoreCase) OrElse
                                raw.Equals("SÌ", StringComparison.OrdinalIgnoreCase)
                        End If
                    End If

                    Debug.WriteLine($"[AggiornaUIAccoppiatore] -> riceve={riceve}")

                    ' 4) Applico UI
                    picProfiloSuplementare.Visible = riceve
                    picProfiloSuplementare.Enabled = riceve
                    picProfiloSuplementare.Cursor = If(riceve, Cursors.Hand, Cursors.Default)

                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("[AggiornaUIAccoppiatore] EX: " & ex.Message)
        End Try

    End Sub

    '=========================================================
    ' Verifica colonna presente
    '=========================================================
    Private Function ColonnaEsiste(cn As SQLiteConnection, tableName As String, columnName As String) As Boolean
        Using cmd As New SQLiteCommand($"PRAGMA table_info({tableName});", cn)
            Using rd As SQLiteDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim nome As String = rd("name").ToString()
                    If String.Equals(nome, columnName, StringComparison.OrdinalIgnoreCase) Then
                        Return True
                    End If
                End While
            End Using
        End Using
        Return False
    End Function

    '=========================================================
    ' CLICK: seleziona accoppiatore -> ritorna OK al chiamante
    '=========================================================
    Private Sub picProfiloSuplementare_Click(sender As Object, e As EventArgs) Handles picProfiloSuplementare.Click

        ' In modalità ROOT non deve fare nulla
        If IsRootClick Then Return

        ' Sicurezza: deve essere visibile e abilitata
        If picProfiloSuplementare Is Nothing Then Return
        If Not picProfiloSuplementare.Visible OrElse Not picProfiloSuplementare.Enabled Then Return

        ' 1) Ricerca accoppiatore
        Dim idSelezionato As Integer = ApriRicercaAccoppiatori(_marchioId, _sistemaId)
        If idSelezionato <= 0 Then Return

        ' 2) Leggo misure A/B
        Dim aEsterna As Single = 0.0F
        Dim bInterna As Single = 0.0F

        Try
            CaricaMisureABAccoppiatore(idSelezionato, aEsterna, bInterna)
        Catch ex As Exception
            MessageBox.Show("Errore lettura misure accoppiatore: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' 3) OUTPUT
        AccoppiatoreProfiloId = idSelezionato
        AccoppiatoreA_Esterna = aEsterna
        AccoppiatoreB_Interna = bInterna

        ' 4) OK + chiusura
        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub

    '---------------------------------------------------------
    ' Wrapper ricerca accoppiatori (USA FrmRicercaGenerica)
    ' - SOLO ProfiliTecnici
    ' - Ritorna ProfiliTecnici.id
    ' - Filtra per marchio/sistema usando g2_id / g3_id
    ' - Filtra accoppiatore usando la colonna che esiste
    '---------------------------------------------------------
    Private Function ApriRicercaAccoppiatori(marchioId As Integer, sistemaId As Integer) As Integer

        Dim colAcc As String = Nothing
        Dim colMarchio As String = Nothing
        Dim colSistema As String = Nothing

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            ' Colonna che identifica "accoppiatore"
            If ColonnaEsiste(cn, "ProfiliTecnici", "accopia") Then
                colAcc = "accopia"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "accoppiatore") Then
                colAcc = "accoppiatore"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "is_accoppiatore") Then
                colAcc = "is_accoppiatore"
            Else
                MessageBox.Show("ProfiliTecnici: manca la colonna accoppiatore (accopia/accoppiatore/is_accoppiatore).",
                                "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End If

            ' Colonne marchio/sistema
            If ColonnaEsiste(cn, "ProfiliTecnici", "g2_id") Then
                colMarchio = "g2_id"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "g2") Then
                colMarchio = "g2"
            Else
                MessageBox.Show("ProfiliTecnici: manca la colonna marchio (g2_id/g2).",
                                "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End If

            If ColonnaEsiste(cn, "ProfiliTecnici", "g3_id") Then
                colSistema = "g3_id"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "g3") Then
                colSistema = "g3"
            Else
                MessageBox.Show("ProfiliTecnici: manca la colonna sistema (g3_id/g3).",
                                "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End If
        End Using

        Dim cfg As New RicercaConfig()
        cfg.Titolo = "Seleziona Accoppiatore"
        cfg.CampoId = "id"

        ' FrmRicercaGenerica aggiunge AND ... quindi metto WHERE 1=1
        cfg.SqlBase =
            "SELECT id, codice, descrizione " &
            "FROM ProfiliTecnici " &
            "WHERE 1=1 " &
            "  AND COALESCE(" & colAcc & ",0)=1 " &
            "  AND " & colMarchio & "=" & marchioId.ToString() &
            "  AND " & colSistema & "=" & sistemaId.ToString()

        cfg.OrderBy = "codice"
        cfg.CampiRicerca = New List(Of String) From {"codice", "descrizione"}
        cfg.CampiVisibili = New Dictionary(Of String, String) From {
            {"codice", "Codice"},
            {"descrizione", "Descrizione"}
        }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            If f.ShowDialog(Me) = DialogResult.OK Then
                Return f.SelectedId
            End If
        End Using

        Return 0
    End Function

    '=========================================================
    ' Legge A/B da ProfiliTecnici_Misure
    '=========================================================
    Private Sub CaricaMisureABAccoppiatore(profiloId As Integer,
                                          ByRef aEsterna As Single,
                                          ByRef bInterna As Single)

        aEsterna = 0.0F
        bInterna = 0.0F

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using cmd As New SQLiteCommand("
SELECT COALESCE(A,0), COALESCE(B,0)
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                cmd.Parameters.AddWithValue("@id", profiloId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        Single.TryParse(rd(0).ToString(), aEsterna)
                        Single.TryParse(rd(1).ToString(), bInterna)
                    End If
                End Using
            End Using
        End Using

    End Sub

    '=========================================================
    ' CLICK: ESCLUDERE / ELIMINARE (ACCOPPIATORE oppure DIVISIONE)
    ' - PRIORITÀ: se ho ClickedDivNodeId => DIVISIONI (montante/traverso)
    '             altrimenti se ho ClickedAccNodeId => ACCOPPIATORI
    '=========================================================
    Private Sub picEscludere_Click(sender As Object, e As EventArgs) Handles picEscludere.Click

        '=====================================================
        ' 0) CASO VETRO: rimuove il vetro dalla cella/modulo
        '=====================================================
        If IsVetroClick Then

            Dim r As DialogResult = MessageBox.Show(
                "Vuoi RIMUOVERE il vetro da questa cella?",
                "Conferma rimozione vetro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If r = DialogResult.Yes Then
                RichiestaEliminaVetro = True
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If

            Return
        End If

        '=====================================================
        ' 1) CASO DIVISIONI (MONTANTE/TRAVERSO)
        '=====================================================
        If ClickedDivNodeId > 0 Then

            Dim r As DialogResult = MessageBox.Show(
            "Vuoi ELIMINARE questo montante/traverso e TUTTI i suoi figli?",
            "Conferma eliminazione",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

            If r = DialogResult.Yes Then
                ' OUTPUT verso chiamante
                RichiestaEliminaDiv = True
                EliminaDivNodeId = ClickedDivNodeId

                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If

            Return
        End If

        '=====================================================
        ' 2) CASO ACCOPPIATORI (GIÀ ESISTENTE)
        '=====================================================
        If ClickedAccNodeId > 0 Then

            Dim r As DialogResult = MessageBox.Show(
            "Vuoi ESCLUDERE l'accoppiatore da questo punto in poi?" & vbCrLf &
            "• Se è il padre: elimina tutti i figli" & vbCrLf &
            "• Se è l'ultimo: elimina solo l'ultimo" & vbCrLf &
            "• Se è in mezzo: elimina da lui in poi",
            "Conferma esclusione",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

            If r = DialogResult.Yes Then
                _richiestaEscludiAcc = True
                _escludiDaNodeId = ClickedAccNodeId

                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If

            Return
        End If

        '=====================================================
        ' 3) NIENTE SELEZIONATO
        '=====================================================
        MessageBox.Show(
        "Prima devi cliccare su un montante/traverso oppure su un accoppiatore.",
        "Escludere",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    )

    End Sub

    '=========================================================
    ' Rende visibile un controllo E TUTTI i suoi genitori
    ' (se è dentro TabPage, seleziona anche la tab)
    '=========================================================
    Private Sub RendiVisibileConPadri(ctrl As Control)

        If ctrl Is Nothing Then Exit Sub

        Dim cur As Control = ctrl

        While cur IsNot Nothing

            cur.Visible = True
            cur.Enabled = True

            ' Se il controllo sta in una TabPage, devo rendere visibile e selezionare la Tab
            If TypeOf cur Is TabPage Then
                Dim tp As TabPage = DirectCast(cur, TabPage)
                Dim tc As TabControl = TryCast(tp.Parent, TabControl)
                If tc IsNot Nothing Then
                    tc.Visible = True
                    tc.Enabled = True
                    tc.SelectedTab = tp
                End If
            End If

            cur = cur.Parent
        End While

        ctrl.BringToFront()
    End Sub

    '---------------------------------------------------------
    ' Ricerca profili DIVISIONE (Montante / Traverso) usando g4_id
    ' - NON usa COALESCE(accoppiatore...)=1
    ' - Ritorna ProfiliTecnici.id
    '---------------------------------------------------------
    Private Function ApriRicercaDivisione(marchioId As Integer,
                                      sistemaId As Integer,
                                      tipo As TipoDivisioneRichiesta) As Integer

        ' 1) decido g4_id in base al tipo (MODIFICA QUI se i tuoi ID sono diversi)
        Dim g4Id As Integer
        Dim titolo As String

        Select Case tipo
            Case TipoDivisioneRichiesta.Montante
                g4Id = 19
                titolo = "Seleziona Montante"
            Case TipoDivisioneRichiesta.Traverso
                g4Id = 19
                titolo = "Seleziona Traverso"
            Case Else
                Return 0
        End Select

        Dim colMarchio As String = Nothing
        Dim colSistema As String = Nothing
        Dim colG4 As String = Nothing

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            ' g2 (marchio)
            If ColonnaEsiste(cn, "ProfiliTecnici", "g2_id") Then
                colMarchio = "g2_id"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "g2") Then
                colMarchio = "g2"
            Else
                MessageBox.Show("ProfiliTecnici: manca la colonna marchio (g2_id/g2).",
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End If

            ' g3 (sistema)
            If ColonnaEsiste(cn, "ProfiliTecnici", "g3_id") Then
                colSistema = "g3_id"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "g3") Then
                colSistema = "g3"
            Else
                MessageBox.Show("ProfiliTecnici: manca la colonna sistema (g3_id/g3).",
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End If

            ' g4 (categoria)
            If ColonnaEsiste(cn, "ProfiliTecnici", "g4_id") Then
                colG4 = "g4_id"
            ElseIf ColonnaEsiste(cn, "ProfiliTecnici", "g4") Then
                colG4 = "g4"
            Else
                MessageBox.Show("ProfiliTecnici: manca la colonna g4 (g4_id/g4).",
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return 0
            End If
        End Using

        Dim cfg As New RicercaConfig()
        cfg.Titolo = titolo
        cfg.CampoId = "id"

        cfg.SqlBase =
        "SELECT id, codice, descrizione " &
        "FROM ProfiliTecnici " &
        "WHERE 1=1 " &
        "  AND COALESCE(attivo,1)=1 " &
        "  AND " & colMarchio & "=" & marchioId.ToString() &
        "  AND " & colSistema & "=" & sistemaId.ToString() &
        "  AND " & colG4 & "=" & g4Id.ToString()

        cfg.OrderBy = "codice"
        cfg.CampiRicerca = New List(Of String) From {"codice", "descrizione"}
        cfg.CampiVisibili = New Dictionary(Of String, String) From {
        {"codice", "Codice"},
        {"descrizione", "Descrizione"}
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            If f.ShowDialog(Me) = DialogResult.OK Then
                Return f.SelectedId
            End If
        End Using

        Return 0
    End Function



    '=========================================================
    ' CLICK: Inserisci MONTANTE (da ROOT o da CELLA)
    '=========================================================
    Private Sub picSplitMontante_Click(sender As Object, e As EventArgs) Handles picSplitMontante.Click

        ' ✅ Permetto sia ROOT che CELLA
        If Not (IsRootClick OrElse IsCellClick) Then Return

        Dim idSel As Integer = ApriRicercaDivisione(_marchioId, _sistemaId, TipoDivisioneRichiesta.Montante)
        If idSel <= 0 Then Return

        Dim aE As Single = 0.0F
        Dim bI As Single = 0.0F
        CaricaMisureABAccoppiatore(idSel, aE, bI) ' A = esterno, B = interno

        '---------------------------------------------
        ' BLOCCO: se non c'è spazio nella cella target
        ' (funziona SOLO se il chiamante ti ha passato CellaTarget...)
        '---------------------------------------------
        If Not HaSpazioPerDivisione(TipoDivisioneRichiesta.Montante, spessoreInternoB:=bI, spessoreEsternoA:=aE) Then
            MessageBox.Show(
            "Non c'è spazio sufficiente nella cella selezionata per inserire un MONTANTE." & vbCrLf &
            "Seleziona un'altra cella oppure rimuovi/modifica una divisione esistente.",
            "Divisione - Spazio insufficiente",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
            Return
        End If

        ' OUTPUT divisione
        RootDivisioneRichiesta = TipoDivisioneRichiesta.Montante
        DivisioneProfiloId = idSel
        DivisioneA_Esterna = aE
        DivisioneB_Interna = bI

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub


    '=========================================================
    ' CLICK: Inserisci TRAVERSO (da ROOT o da CELLA)
    '=========================================================
    Private Sub picSplitTraverso_Click(sender As Object, e As EventArgs) Handles picSplitTraverso.Click

        ' ✅ Permetto sia ROOT che CELLA
        If Not (IsRootClick OrElse IsCellClick) Then Return

        Dim idSel As Integer = ApriRicercaDivisione(_marchioId, _sistemaId, TipoDivisioneRichiesta.Traverso)
        If idSel <= 0 Then Return

        Dim aE As Single = 0.0F
        Dim bI As Single = 0.0F
        CaricaMisureABAccoppiatore(idSel, aE, bI) ' A = esterno, B = interno

        '---------------------------------------------
        ' BLOCCO: se non c'è spazio nella cella target
        '---------------------------------------------
        If Not HaSpazioPerDivisione(TipoDivisioneRichiesta.Traverso, spessoreInternoB:=bI, spessoreEsternoA:=aE) Then
            MessageBox.Show(
            "Non c'è spazio sufficiente nella cella selezionata per inserire un TRAVERSO." & vbCrLf &
            "Seleziona un'altra cella oppure rimuovi/modifica una divisione esistente.",
            "Divisione - Spazio insufficiente",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
            Return
        End If

        ' OUTPUT divisione
        RootDivisioneRichiesta = TipoDivisioneRichiesta.Traverso
        DivisioneProfiloId = idSel
        DivisioneA_Esterna = aE
        DivisioneB_Interna = bI

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub


    '=========================================================
    ' FUNZIONE: c'è spazio nella CELLA target per inserire
    '           MONTANTE / TRAVERSO (sia interno B che esterno A)
    '=========================================================
    Private Function HaSpazioPerDivisione(tipo As TipoDivisioneRichiesta,
                                          spessoreInternoB As Single,
                                          spessoreEsternoA As Single) As Boolean

        Const margineMinMM As Single = 10.0F ' buffer minimo per non "toccare" (puoi cambiarlo)

        ' Se per qualche motivo le celle non sono valorizzate, NON blocco qui
        If CellaTargetInternoMM.Width <= 0 OrElse CellaTargetInternoMM.Height <= 0 Then Return True
        If CellaTargetEsternoMM.Width <= 0 OrElse CellaTargetEsternoMM.Height <= 0 Then Return True

        ' Spessore "peggiore" (serve per garantire che NON tocchi né interno né esterno)
        Dim spessoreMax As Single = Math.Max(spessoreInternoB, spessoreEsternoA)

        Select Case tipo

            Case TipoDivisioneRichiesta.Montante
                ' devo avere spazio in LARGHEZZA
                Dim okInt As Boolean = (CellaTargetInternoMM.Width > (spessoreMax + margineMinMM))
                Dim okEst As Boolean = (CellaTargetEsternoMM.Width > (spessoreMax + margineMinMM))
                Return okInt AndAlso okEst

            Case TipoDivisioneRichiesta.Traverso
                ' devo avere spazio in ALTEZZA
                Dim okInt As Boolean = (CellaTargetInternoMM.Height > (spessoreMax + margineMinMM))
                Dim okEst As Boolean = (CellaTargetEsternoMM.Height > (spessoreMax + margineMinMM))
                Return okInt AndAlso okEst

            Case Else
                Return True
        End Select

    End Function
    '=========================================================
    ' AggiornaUITagliaZeta
    ' - ✅ REGOLA TUO DB: ProfiliTecnici_Misure.F > 0 => ZETA SI
    ' - Mostra/abilita picTagliaZeta SOLO se il profilo è ZETA
    ' - Salva ZetaTotaleMM per riempire la combo nel form taglio
    '=========================================================
    Private Sub AggiornaUITagliaZeta(profiloIdSelezionato As Integer)

        '-----------------------------------------------------
        ' 0) Sicurezze
        '-----------------------------------------------------
        If picTagliaZeta Is Nothing Then Return

        '-----------------------------------------------------
        ' 1) Default: nascosta/disabilitata
        '-----------------------------------------------------
        picTagliaZeta.Visible = False
        picTagliaZeta.Enabled = False
        picTagliaZeta.Cursor = Cursors.Default
        ZetaTotaleMM = 0

        If profiloIdSelezionato <= 0 Then
            Debug.WriteLine($"[AggiornaUITagliaZeta] Skip: profiloIdSelezionato<=0 ({profiloIdSelezionato})")
            Exit Sub
        End If

        '-----------------------------------------------------
        ' 2) DEBUG: vedo che ID arriva davvero
        '-----------------------------------------------------
        Debug.WriteLine($"[ZETA-UI] ProfiloIdSelezionato={profiloIdSelezionato}  IsRootClick={IsRootClick}  AccPresenteId={AccoppiatoreProfiloId}  ClickedAccProfiloId={ClickedAccProfiloId}")

        '-----------------------------------------------------
        ' 3) Chiedo al DB se è ZETA e quanti mm
        '-----------------------------------------------------
        Dim zetaMM As Integer = 0
        Dim isZeta As Boolean = TryGetZetaMMFromDb(profiloIdSelezionato, zetaMM)

        Debug.WriteLine($"[AggiornaUITagliaZeta] id={profiloIdSelezionato} isZeta={isZeta} zetaMM={zetaMM}")

        '-----------------------------------------------------
        ' 4) Applico UI
        '-----------------------------------------------------
        If isZeta AndAlso zetaMM > 0 Then
            ZetaTotaleMM = zetaMM
            picTagliaZeta.Visible = True
            picTagliaZeta.Enabled = True
            picTagliaZeta.Cursor = Cursors.Hand
        End If

    End Sub
    '=========================================================
    ' TryGetZetaMMFromDb
    ' - ✅ REGOLA TUO DB: ProfiliTecnici_Misure.F > 0 => ZETA SI
    ' - Fallback: ProfiliTecnici (zeta + g_zeta) / cadProfiTecnico (zeta + g_zeta)
    '=========================================================
    Private Function TryGetZetaMMFromDb(profiloId As Integer, ByRef zetaMM As Integer) As Boolean

        zetaMM = 0

        Try
            Using cn As New SQLiteConnection(_connStr)
                cn.Open()

                '=====================================================
                ' 0) ✅ PRIMA: ProfiliTecnici_Misure (ZETA = colonna F)
                '=====================================================
                If TabellaEsiste(cn, "ProfiliTecnici_Misure") AndAlso ColonnaEsiste(cn, "ProfiliTecnici_Misure", "F") Then

                    Using cmd As New SQLiteCommand("
SELECT COALESCE(F,0)
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                        cmd.Parameters.AddWithValue("@id", profiloId)

                        Dim o As Object = cmd.ExecuteScalar()
                        Dim fVal As Integer = 0
                        If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                            Integer.TryParse(o.ToString(), fVal)
                        End If

                        Debug.WriteLine($"[TryGetZetaMMFromDb] Misure.F (ZETA) profilo_id={profiloId} -> {fVal}")

                        If fVal > 0 Then
                            zetaMM = fVal
                            Return True
                        End If
                    End Using
                End If

                '=====================================================
                ' 1) FALLBACK: tabella ProfiliTecnici (zeta + g_zeta)
                '=====================================================
                If TabellaEsiste(cn, "ProfiliTecnici") Then

                    Dim colZeta As String = Nothing
                    Dim colGZeta As String = Nothing

                    If ColonnaEsiste(cn, "ProfiliTecnici", "zeta") Then colZeta = "zeta"
                    If ColonnaEsiste(cn, "ProfiliTecnici", "g_zeta") Then colGZeta = "g_zeta"

                    If colZeta IsNot Nothing AndAlso colGZeta IsNot Nothing Then
                        Using cmd As New SQLiteCommand(
                        $"SELECT COALESCE({colZeta},'NO'), COALESCE({colGZeta},0)
                          FROM ProfiliTecnici
                          WHERE id=@id
                          LIMIT 1;", cn)

                            cmd.Parameters.AddWithValue("@id", profiloId)

                            Using rd = cmd.ExecuteReader()
                                If rd.Read() Then
                                    Dim z As String = rd(0).ToString().Trim()
                                    Dim g As Integer = 0
                                    Integer.TryParse(rd(1).ToString(), g)

                                    Dim isZ As Boolean =
                                    z.Equals("SI", StringComparison.OrdinalIgnoreCase) OrElse
                                    z.Equals("SÌ", StringComparison.OrdinalIgnoreCase) OrElse
                                    z.Equals("1")

                                    Debug.WriteLine($"[TryGetZetaMMFromDb] ProfiliTecnici zeta={z} g_zeta={g}")

                                    If isZ AndAlso g > 0 Then
                                        zetaMM = g
                                        Return True
                                    End If
                                End If
                            End Using
                        End Using
                    End If
                End If

                '=====================================================
                ' 2) FALLBACK: tabella cadProfiTecnico (zeta + g_zeta)
                '=====================================================
                If TabellaEsiste(cn, "cadProfiTecnico") Then

                    Dim colZeta As String = Nothing
                    Dim colGZeta As String = Nothing

                    If ColonnaEsiste(cn, "cadProfiTecnico", "zeta") Then colZeta = "zeta"
                    If ColonnaEsiste(cn, "cadProfiTecnico", "g_zeta") Then colGZeta = "g_zeta"

                    ' chiave: profilo_id (se esiste) altrimenti id
                    Dim whereKey As String = "id"
                    If ColonnaEsiste(cn, "cadProfiTecnico", "profilo_id") Then whereKey = "profilo_id"

                    If colZeta IsNot Nothing AndAlso colGZeta IsNot Nothing Then
                        Using cmd As New SQLiteCommand(
                        $"SELECT COALESCE({colZeta},'NO'), COALESCE({colGZeta},0)
                          FROM cadProfiTecnico
                          WHERE {whereKey}=@id
                          LIMIT 1;", cn)

                            cmd.Parameters.AddWithValue("@id", profiloId)

                            Using rd = cmd.ExecuteReader()
                                If rd.Read() Then
                                    Dim z As String = rd(0).ToString().Trim()
                                    Dim g As Integer = 0
                                    Integer.TryParse(rd(1).ToString(), g)

                                    Dim isZ As Boolean =
                                    z.Equals("SI", StringComparison.OrdinalIgnoreCase) OrElse
                                    z.Equals("SÌ", StringComparison.OrdinalIgnoreCase) OrElse
                                    z.Equals("1")

                                    Debug.WriteLine($"[TryGetZetaMMFromDb] cadProfiTecnico zeta={z} g_zeta={g}")

                                    If isZ AndAlso g > 0 Then
                                        zetaMM = g
                                        Return True
                                    End If
                                End If
                            End Using
                        End Using
                    End If
                End If

            End Using

        Catch ex As Exception
            Debug.WriteLine("[TryGetZetaMMFromDb] EX: " & ex.Message)
        End Try

        Return False
    End Function


    '=========================================================
    ' Utility: TabellaEsiste
    '=========================================================
    Private Function TabellaEsiste(cn As SQLiteConnection, tableName As String) As Boolean
        Using cmd As New SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name=@t LIMIT 1;", cn)
            cmd.Parameters.AddWithValue("@t", tableName)
            Dim o = cmd.ExecuteScalar()
            Return o IsNot Nothing AndAlso o IsNot DBNull.Value
        End Using
    End Function

    Private Sub picTagliaZeta_Click(sender As Object, e As EventArgs) Handles picTagliaZeta.Click

        If IsRootClick Then Return

        If picTagliaZeta Is Nothing Then Return
        If Not picTagliaZeta.Visible OrElse Not picTagliaZeta.Enabled Then Return

        If ZetaTotaleMM <= 0 Then Return

        Using f As New FrmTagliaZeta()
            f.ZetaTotaleMM = ZetaTotaleMM

            If f.ShowDialog(Me) = DialogResult.OK Then

                ' OUTPUT verso chiamante
                RichiestaTagliaZeta = True
                TaglioZetaMM = f.TaglioSelezionatoMM

                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        End Using

    End Sub
    Private Sub PicAnta_Click(sender As Object, e As EventArgs) Handles PicAnta.Click

        Using f As New FrmSceltaAntaProvvisoria()

            '=====================================================
            ' PRESELEZIONE VALORI GIÀ PRESENTI
            '=====================================================
            f.NumeroAnte = CellNumeroAnte
            f.TipoElemento = If(CellTipoElemento, "FINESTRA").Trim()
            f.ManoDestra = CellManoDestra
            f.AntaPrincipaleDestra = CellAntaPrincipaleDestra
            f.ProfiloScambioBattutaId = CellProfiloScambioBattutaId

            f.FerramentaMarchioId = CellFerramentaMarchioId
            f.FerramentaModelloId = CellFerramentaModelloId
            f.SchemaFerramentaId = CellSchemaFerramentaId
            f.HandleId = CellHandleId
            f.HandleColorId = CellHandleColorId

            Select Case CellApertura
                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE
                    f.TipoApertura = "BATTENTE"

                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.DK
                    f.TipoApertura = "DK"

                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.VASISTAS
                    f.TipoApertura = "VASISTAS"

                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.SCORREVOLE
                    f.TipoApertura = "SCORREVOLE"

                Case Else
                    f.TipoApertura = "BATTENTE"
            End Select

            If f.ShowDialog(Me) <> DialogResult.OK Then Exit Sub

            '=====================================================
            ' TIPO CELLA
            '=====================================================
            CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA

            '=====================================================
            ' DATI GENERALI CELLA
            '=====================================================
            CellNumeroAnte = f.NumeroAnte
            CellTipoElemento = If(f.TipoElemento, "").Trim()
            CellManoDestra = f.ManoDestra

            '=====================================================
            ' LOGICA ANTE
            '=====================================================
            CellAntaPrincipaleDestra = f.AntaPrincipaleDestra
            CellProfiloScambioBattutaId = f.ProfiloScambioBattutaId

            '=====================================================
            ' HARDWARE / MANIGLIA
            '=====================================================
            CellFerramentaMarchioId = f.FerramentaMarchioId
            CellFerramentaModelloId = f.FerramentaModelloId
            CellSchemaFerramentaId = f.SchemaFerramentaId
            CellHandleId = f.HandleId
            CellHandleColorId = f.HandleColorId

            '=====================================================
            ' TIPO APERTURA CELLA
            '=====================================================
            Select Case If(f.TipoApertura, "").Trim().ToUpperInvariant()

                Case "BATTENTE"
                    CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE

                Case "DK"
                    CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.DK

                Case "VASISTAS"
                    CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.VASISTAS

                Case "SCORREVOLE"
                    CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.SCORREVOLE

                Case Else
                    CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE

            End Select

            Me.DialogResult = DialogResult.OK
            Me.Close()

        End Using

    End Sub

    Private Sub PicVetro_Click(sender As Object, e As EventArgs) Handles PicVetro.Click

        If Not IsCellClick Then Return

        SetSelezioneCella("VETRO")

        '=====================================================
        ' se non è ANTA, considero il click come FISSO
        '=====================================================
        If CellKind <> TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA Then
            CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.FISSO
        End If

        CellFillKind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.VETRO
        CellPannelloId = 0

        '=====================================================
        ' 1) RICERCA VETRO
        '=====================================================
        Dim idSel As Integer = ApriRicercaVetro()
        If idSel <= 0 Then Return

        '=====================================================
        ' 2) REGOLA: spessore vetro <= C del profilo LEFT cella
        '=====================================================
        Dim profiloLeftId As Integer = GetProfiloLeftCellaCorrente()
        If profiloLeftId <= 0 Then
            MessageBox.Show("Profilo LEFT della cella non disponibile (profiloLeftId=0).",
                        "Vetro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim spVetro As Integer = GetSpessoreVetroTotMM(idSel)
        If spVetro <= 0 Then
            MessageBox.Show("Spessore vetro non valido o non trovato.",
                        "Vetro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim limiteC As Integer = GetLimiteProfiloC(profiloLeftId)
        If limiteC <= 0 Then
            MessageBox.Show("Limite profilo (Misure.C) non trovato per il profilo LEFT.",
                        "Vetro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If spVetro > limiteC Then
            MessageBox.Show(
            $"Vetro NON compatibile." & vbCrLf &
            $"Spessore vetro = {spVetro} mm" & vbCrLf &
            $"Limite profilo (C) = {limiteC} mm" & vbCrLf & vbCrLf &
            "Scegli un vetro più sottile.",
            "Vetro - Spessore troppo grande",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
            Return
        End If

        '=====================================================
        ' 3) OK: salvo e chiudo
        '=====================================================
        CellVetroId = idSel

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub
    '---------------------------------------------------------
    ' PROFILO LEFT cella (REGOLA TEMPORANEA)
    ' - Se arrivo da click su CELLA, uso ProfiloLeftCellaId (passato dal chiamante)
    ' - Altrimenti fallback su ProfiloIdLato (click lato/acc)
    '---------------------------------------------------------
    Private Function GetProfiloLeftCellaCorrente() As Integer

        If ProfiloLeftCellaId > 0 Then
            Return ProfiloLeftCellaId
        End If

        Return ProfiloIdLato

    End Function

    Private Function GetSpessoreVetroTotMM(vetroId As Integer) As Integer

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using cmd As New SQLiteCommand("
SELECT COALESCE(SpessoreTotMM,0)
FROM Vetri
WHERE Id=@id
LIMIT 1;", cn)

                cmd.Parameters.AddWithValue("@id", vetroId)

                Dim o As Object = cmd.ExecuteScalar()
                Dim v As Integer = 0
                If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                    Integer.TryParse(o.ToString(), v)
                End If
                Return v
            End Using
        End Using

    End Function
    '---------------------------------------------------------
    ' Ricerca VETRI usando FrmRicercaGenerica
    ' - Mostra: Gruppo (VetroGruppi.Nome), Descrizione, SpessoreTotMM
    ' - Ritorna: Vetri.Id
    '---------------------------------------------------------
    Private Function ApriRicercaVetro() As Integer

        Dim cfg As New RicercaConfig()
        cfg.Titolo = "Seleziona Vetro"
        cfg.CampoId = "Id"

        '=====================================================
        ' NOTA IMPORTANTE:
        ' FrmRicercaGenerica aggiunge "AND ..." al SqlBase
        ' quindi qui ci deve essere "WHERE 1=1"
        '=====================================================
        cfg.SqlBase =
        "SELECT " &
        "  v.Id AS Id, " &
        "  vg.Nome AS Gruppo, " &
        "  v.Descrizione AS Descrizione, " &
        "  v.SpessoreTotMM AS SpessoreTotMM " &
        "FROM Vetri v " &
        "LEFT JOIN VetroGruppi vg ON vg.Id = v.GruppoId " &
        "WHERE 1=1 " &
        "  AND IFNULL(v.IsAttivo,1)=1 "

        cfg.OrderBy = "vg.Ordine, vg.Nome, v.Descrizione"

        '=====================================================
        ' 🔴 QUI È IL FIX che ti serve:
        ' non usare gli alias (Gruppo/Descrizione) nei filtri,
        ' usa i campi reali (vg.Nome, v.Descrizione, v.SpessoreTotMM)
        '=====================================================
        cfg.CampiRicerca = New List(Of String) From {
        "vg.Nome",
        "v.Descrizione",
        "CAST(v.SpessoreTotMM AS TEXT)"
    }

        cfg.CampiVisibili = New Dictionary(Of String, String) From {
        {"vg.Nome", "Gruppo"},
        {"v.Descrizione", "Descrizione"},
        {"CAST(v.SpessoreTotMM AS TEXT)", "SpessoreTot (mm)"}
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            f.ConnStrOverride = _connStr   ' ✅ usa lo stesso DB di FrmDettaglioElemento
            If f.ShowDialog(Me) = DialogResult.OK Then
                Return f.SelectedId
            End If
        End Using

        Return 0
    End Function

    Private Sub PicPanello_Click(sender As Object, e As EventArgs) Handles PicPanello.Click

        If Not IsCellClick Then Return

        SetSelezioneCella("PANNELLO")

        ' OUTPUT: FillKind gestisce il riempimento
        CellFillKind = ResolveFillKind("PANNELLO", "Pannello", "PANELLO", "Panello", "PANEL")

        ' Se vuoi forzare a "Fisso", scommenta e metti il NOME GIUSTO della tua enum:
        ' CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.Fisso

        CellVetroId = 0
        If CellPannelloId < 0 Then CellPannelloId = 0

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub


    '========================================================
    ' ENUM SAFE: risolve FillKind per nome (evita errori compile)
    '========================================================
    Private Function ResolveFillKind(ParamArray names() As String) As TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind

        Dim fk As TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind

        For Each n In names
            If String.IsNullOrWhiteSpace(n) Then Continue For

            If [Enum].TryParse(Of TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind)(n, True, fk) Then
                Return fk
            End If
        Next

        ' fallback: primo valore dell'enum (di solito 0)
        Dim vals = [Enum].GetValues(GetType(TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind))
        Return DirectCast(vals.GetValue(0), TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind)

    End Function
    Private Sub ResetBordiCella()
        If PicAnta IsNot Nothing Then PicAnta.BorderStyle = BorderStyle.None
        If PicVetro IsNot Nothing Then PicVetro.BorderStyle = BorderStyle.None
        If PicPanello IsNot Nothing Then PicPanello.BorderStyle = BorderStyle.None
    End Sub

    Private Sub SetSelezioneCella(sel As String)

        _cellSelected = sel

        ResetBordiCella()

        Select Case sel
            Case "ANTA"
                If PicAnta IsNot Nothing Then PicAnta.BorderStyle = BorderStyle.FixedSingle
            Case "VETRO"
                If PicVetro IsNot Nothing Then PicVetro.BorderStyle = BorderStyle.FixedSingle
            Case "PANNELLO"
                If PicPanello IsNot Nothing Then PicPanello.BorderStyle = BorderStyle.FixedSingle
        End Select

    End Sub

    Private Sub PreSelezionaCellaUI()

        Try
            If CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA Then
                SetSelezioneCella("ANTA")
                Exit Sub
            End If

            Dim fkVetro As TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind =
            ResolveFillKind("VETRO", "Vetro", "GLASS")

            Dim fkPannello As TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind =
            ResolveFillKind("PANNELLO", "Pannello", "PANELLO", "Panello", "PANEL")

            If CellFillKind.Equals(fkVetro) Then
                SetSelezioneCella("VETRO")
            ElseIf CellFillKind.Equals(fkPannello) Then
                SetSelezioneCella("PANNELLO")
            Else
                SetSelezioneCella("VETRO")
            End If

        Catch
            SetSelezioneCella("VETRO")
        End Try

    End Sub
    '=========================================================
    ' Limite vetro = ProfiliTecnici_Misure.C del profilo (profilo_id)
    ' (SENZA variante)
    '=========================================================
    Private Function GetLimiteProfiloC(profiloId As Integer) As Integer

        If profiloId <= 0 Then Return 0

        Try
            Using cn As New SQLiteConnection(_connStr)
                cn.Open()

                Using cmd As New SQLiteCommand("
SELECT COALESCE(C,0)
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", profiloId)

                    Dim o As Object = cmd.ExecuteScalar()
                    Dim v As Integer = 0

                    If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                        Integer.TryParse(o.ToString(), v)
                    End If

                    Debug.WriteLine($"[GetLimiteProfiloC] profilo_id={profiloId} -> C={v}")
                    Return v
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("[GetLimiteProfiloC] EX: " & ex.Message)
            Return 0
        End Try

    End Function

    Private Sub ApplicaModalitaVetroUI()
        NascondiTuttiControlliRicorsivo(Me)

        If picTaglioSingolo IsNot Nothing Then RendiVisibileConPadri(picTaglioSingolo)
        If PicTaglioCompleto IsNot Nothing Then RendiVisibileConPadri(PicTaglioCompleto)
        If picEscludere IsNot Nothing Then RendiVisibileConPadri(picEscludere)
        If PicFermaVetro IsNot Nothing Then RendiVisibileConPadri(PicFermaVetro)

        '=====================================================
        ' ✅ ORDINE (Z-ORDER): ultimo BringToFront = più sopra
        ' scegli TU la priorità
        '=====================================================


        If picEscludere IsNot Nothing Then picEscludere.BringToFront()
        If PicFermaVetro IsNot Nothing Then PicFermaVetro.BringToFront()
        If picTaglioSingolo IsNot Nothing Then picTaglioSingolo.BringToFront()
        If PicTaglioCompleto IsNot Nothing Then PicTaglioCompleto.BringToFront()

        Me.Text = $"Dettaglio Vetro (Cella #{ClickedVetroCellIndex})"

    End Sub

    '=========================================================
    ' Ricerca FERMAVETRO usando FrmRicercaGenerica
    ' - Filtra: g2_id = _marchioId (stesso marchio del profilo)
    '           g3 nome LIKE 'FERMAVET%' (FERMAVETRO/FERMAVETRI)
    ' - Ritorna: ProfiliTecnici.id
    '=========================================================
    Private Function ApriRicercaFermaVetro() As Integer

        Dim g3Filter As String = ""
        Dim spessoreFilter As String = ""

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            ' Trova g3_id del gruppo FERMAVETRO/FERMAVETRI
            Dim sqlG3 As String =
                "SELECT id FROM GruppiProfili WHERE UPPER(nome) LIKE 'FERMAVET%' LIMIT 1;"
            Using cmd As New SQLiteCommand(sqlG3, cn)
                Dim obj = cmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                    g3Filter = "  AND g3_id=" & Convert.ToInt32(obj).ToString()
                Else
                    g3Filter = "  AND EXISTS(SELECT 1 FROM GruppiProfili gp WHERE gp.id=g3_id AND UPPER(gp.nome) LIKE 'FERMAVET%')"
                End If
            End Using

            ' Calcola valore target C del fermavetro:
            ' target = profiloLeft.C - profiloLeft.C1 - VetroSpessoreMM
            ' Filtra fermavetri dove ProfiliTecnici_Misure.C ~= target +-1mm
            If ProfiloLeftCellaId > 0 AndAlso VetroSpessoreMM > 0 Then
                Dim cVal As Double = 0
                Dim c1Val As Double = 0
                Dim sqlMis As String =
                    "SELECT COALESCE(C,0), COALESCE(C1,0) FROM ProfiliTecnici_Misure WHERE profilo_id=@pid LIMIT 1;"
                Using cmd As New SQLiteCommand(sqlMis, cn)
                    cmd.Parameters.AddWithValue("@pid", ProfiloLeftCellaId)
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            Double.TryParse(rd(0).ToString(), cVal)
                            Double.TryParse(rd(1).ToString(), c1Val)
                        End If
                    End Using
                End Using

                Dim target As Double = cVal - c1Val - VetroSpessoreMM
                If target > 0 Then
                    Dim tLow As String = (target - 1).ToString("0.##", Globalization.CultureInfo.InvariantCulture)
                    Dim tHigh As String = (target + 1).ToString("0.##", Globalization.CultureInfo.InvariantCulture)
                    spessoreFilter =
                        "  AND EXISTS(SELECT 1 FROM ProfiliTecnici_Misure pm2 " &
                        "             WHERE pm2.profilo_id=ProfiliTecnici.id " &
                        "               AND COALESCE(pm2.C,0) >= " & tLow &
                        "               AND COALESCE(pm2.C,0) <= " & tHigh & ")"
                End If
            End If
        End Using

        Dim cfg As New RicercaConfig()
        cfg.Titolo = "Seleziona Fermavetro"
        cfg.CampoId = "id"
        cfg.SqlBase =
            "SELECT " &
            "  pt.id AS id, " &
            "  pt.codice AS codice, " &
            "  COALESCE(pt.codice_manual,'') AS codice_manual, " &
            "  pt.descrizione AS descrizione, " &
            "  COALESCE(pm.C1, 0) AS C1, " &
            "  CASE COALESCE(pt.guarnizione_id, 0) " &
            "    WHEN 3 THEN 'NERA' " &
            "    WHEN 4 THEN 'GRIGIA' " &
            "    ELSE '' " &
            "  END AS guarnizione " &
            "FROM ProfiliTecnici pt " &
            "LEFT JOIN ProfiliTecnici_Misure pm ON pm.profilo_id = pt.id " &
            "WHERE 1=1 " &
            "  AND IFNULL(pt.attivo,1)=1 " &
            If(_marchioId > 0, "  AND pt.g2_id=" & _marchioId.ToString(), "") &
            g3Filter.Replace("g3_id", "pt.g3_id").Replace("gp.id=g3_id", "gp.id=pt.g3_id") &
            spessoreFilter.Replace("ProfiliTecnici.id", "pt.id")
        cfg.OrderBy = "pt.codice"
        cfg.CampiRicerca = New List(Of String) From {"pt.codice", "pt.codice_manual", "pt.descrizione"}
        cfg.CampiVisibili = New Dictionary(Of String, String) From {
            {"codice", "Codice"},
            {"codice_manual", "Cod. Manuale"},
            {"descrizione", "Descrizione"},
            {"C1", "C1 (mm)"},
            {"guarnizione", "Guarnizione"}
        }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            f.ConnStrOverride = _connStr
            If f.ShowDialog(Me) = DialogResult.OK Then
                Return f.SelectedId
            End If
        End Using

        Return 0
    End Function

    Private Sub PicFermaVetro_Click(sender As Object, e As EventArgs) Handles PicFermaVetro.Click

        If Not IsVetroClick Then Return

        Dim idSel As Integer = ApriRicercaFermaVetro()
        If idSel > 0 Then
            SelectedFermaVetroId = idSel
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If

    End Sub

End Class
