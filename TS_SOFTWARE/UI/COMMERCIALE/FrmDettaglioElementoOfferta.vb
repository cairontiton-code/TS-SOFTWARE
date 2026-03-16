Option Strict On

Imports System
Imports System.Data.SQLite
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports TS_SOFTWARE.AccoppiatoriJson
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Diagnostics
Imports TS_SOFTWARE.TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso
Imports TS_SOFTWARE.TS_SOFTWARE.DivisioniJson
Imports TS_SOFTWARE.CellsJsonV2

Public Class FrmDettaglioElementoOfferta
    ' True = dopo la prossima ricostruzione ctx in Paint devo aggiornare la lista taglio
    Private _pendingStagingRebuild As Boolean = False
    Private _hoverAntaLato As AntaLatoHover = AntaLatoHover.None
    ' Hover vetro (priorità sopra la cella)
    Private _hoverVetroIndex As Integer = -1
    Private _hoverFermavetroIndex As Integer = -1
    Private _hoverFermavetroLato As Integer = 0
    Private _lastMousePt As Point = Point.Empty

    Private _hoverAntaCellIndex As Integer = -1
    Private _hoverAntaModuleIndex As Integer = -1
    Private _hoverAntaVetroCellIndex As Integer = -1
    Private _hoverAntaVetroModuleIndex As Integer = -1
    Private _hoverAntaFermavetroCell As Integer = -1
    Private _hoverAntaFermavetroModule As Integer = -1
    Private _hoverAntaFermavetroLato As Integer = 0
    Private _hoverScambioCellIndex As Integer = -1
    Private _hoverScambioModuleIndex As Integer = -1


    Private _hoverManigliaCellIndex As Integer = -1
    Private _hoverManigliaModuleIndex As Integer = -1


    '========================================
    ' CELLS - last clicked
    '========================================
    Private _lastClickedCellIndex As Integer = -1

    '=========================================================
    ' QUOTE ESTERNE - HIT TEST BOX TESTO (SCREEN PX)
    '=========================================================
    '========================================
    ' QUOTE TESTO – HIT (SCREEN)
    '========================================
    '========================================
    ' QUOTE ESTERNE - HOVER/HIT (SCREEN SPACE)
    '========================================
    Public Class QuoteBoxHit
        Public Property BoundsScreen As RectangleF
        Public Property ValueMM As Integer
    End Class

    Private ReadOnly _quoteExtHits As New List(Of QuoteBoxHit)()
    Private _hoverQuoteExtIndex As Integer = -1

    '========================
    ' CTRL multi-select quote (STEP 1)
    '========================
    Private _ctrlActive As Boolean = False
    Private _ctrlKind As Nullable(Of FrameGeometryContext.QuoteKind) = Nothing
    Private ReadOnly _ctrlSelectedDivIds As New List(Of Integer)()


    '========================================
    ' QUOTE (runtime)
    '========================================

    ' Rettangoli clickabili per ogni quota (per step 5)
    Private Class QuoteHit
        Public Property BoundsWorld As RectangleF
        Public Property TargetDivNodeId As Integer
        Public Property ValueMM As Integer
    End Class

    Private _hoverQuoteIndex As Integer = -1

    Private _quoteHitsMontanti As New List(Of QuoteHit)()



    ' ========================
    ' MODELLO / ORCHESTRATOR
    ' ========================
    Private ReadOnly _modello As ModelloElemento
    Private ReadOnly _orchestrator As FrameDrawingOrchestrator

    ' Lato selezionato con click (Nothing = nessuno)
    Private _selectedLato As Nullable(Of LatoTelaio) = Nothing



    ' ========================
    ' ZOOM / PAN
    ' ========================
    Private _zoomFactor As Single = 1.0F
    Private _panWorldX As Single = 0.0F
    Private _panWorldY As Single = 0.0F
    Private _autoZoomDone As Boolean = False

    ' Hover lato telaio (Nothing = nessun lato)
    Private _hoverLato As Nullable(Of LatoTelaio) = Nothing

    ' Cache ultimo ctx disegnato (WORLD/mm) per hit-test coerente col Paint
    Private _ctxLast As FrameGeometryContext = Nothing

    ' Hover sul ROOT (rettangolo interno)
    Private _hoverRoot As Boolean = False

    ' ✅ Hover su ACCOPPIATORE (nuovo)  (se nel progetto lo usi ancora separato)
    Private _hoverAcc As Nullable(Of LatoTelaio) = Nothing

    '------------------------------------------
    ' HOVER / SELECT per ACCOPPIATORI (separati)
    '------------------------------------------
    Private _hoverAccLato As Nullable(Of LatoTelaio) = Nothing
    Private _selectedAccLato As Nullable(Of LatoTelaio) = Nothing
    ' Hover ACCOPPIATORE: indice del nodo (pezzo) sotto al mouse
    Private _hoverAccNodeIndex As Integer = -1

    ' Hover montante / traverso
    Private _hoverDivNodeIndex As Integer = -1
    Private _hoverCellIndex As Integer = -1
    '========================
    ' SELEZIONE (CLICK)
    '========================
    Private _selectedAccNodeIndex As Integer = -1
    Private _selectedDivNodeIndex As Integer = -1
    ' Cella selezionata dall’utente (persistente tra i click)
    Private _selectedCellIndex As Integer = -1
    '========================================
    ' CELLE runtime (non JSON)
    '========================================
    Private _cellsTree As New TS_SOFTWARE.DivisioniJson.DivisioniCellsTree()

    ' Rettangoli BOX quota in SCREEN (pixel)


    ' Index del box quota sotto al mouse (-1 = nessuno)
    Private _hoverQuoteBoxIndex As Integer = -1



    '=========================================================
    ' COSTRUTTORE PRINCIPALE (runtime)
    '=========================================================
    Public Sub New(modello As ModelloElemento)
        InitializeComponent()

        If modello Is Nothing Then Throw New ArgumentNullException(NameOf(modello))

        _modello = modello

        Dim connStr As String = GetConnString()
        _orchestrator = CreaOrchestratorReale(connStr) ' ✅ reale DB
    End Sub

    '=========================================================
    ' COSTRUTTORE DESIGNER (Visual Studio)
    '=========================================================
    Public Sub New()
        InitializeComponent()

        _modello = New ModelloElemento()
        _orchestrator = CreaOrchestratorMock() ' ✅ per evitare errore ReadOnly
    End Sub

    '=========================================================
    ' MOCK PROFILI
    '=========================================================
    Private Class MockProfiliProvider
        Implements IProfiliMisureProvider

        Public Function GetMisure(profiloId As Integer) As ProfiloMisure _
            Implements IProfiliMisureProvider.GetMisure

            Return New ProfiloMisure With {
                .ProfiloId = profiloId,
                .SpessoreInternoMM = 50,
                .SpessoreEsternoMM = 30,
                .HasZeta = True,
                .ZetaMM = 20
            }
        End Function
    End Class

    '=========================================================
    ' MOCK COLORI
    '=========================================================
    Private Class MockColoriProvider
        Implements IColoriProvider

        Public Function GetColorStyle(coloreInternoId As Integer, coloreEsternoId As Integer) As FrameColorStyle _
            Implements IColoriProvider.GetColorStyle

            Return New FrameColorStyle With {
                .BorderInterno = Color.Black,
                .FillInterno = Color.LightGray,
                .BorderEsterno = Color.DarkGray,
                .FillEsterno = Color.LightBlue
            }
        End Function
    End Class

    '=========================================================
    ' CREAZIONE ORCHESTRATOR REALE (DB)
    '=========================================================
    Private Function CreaOrchestratorReale(connStr As String) As FrameDrawingOrchestrator

        ' Provider profili (DB + cache)
        Dim profiliProvider As IProfiliMisureProvider = New ProfiliRepository(connStr)

        ' Builder geometria usa SOLO IProfiliMisureProvider
        Dim builder As New FrameGeometryBuilder(profiliProvider)

        ' Renderer
        Dim renderer As New FrameRenderer()

        ' Colori
        Dim coloriProvider As IColoriProvider = New SqliteColoriProvider(connStr)

        Return New FrameDrawingOrchestrator(builder, renderer, coloriProvider)
    End Function

    '=========================================================
    ' CREAZIONE ORCHESTRATOR (mock per test disegno)
    '=========================================================
    Private Function CreaOrchestratorMock() As FrameDrawingOrchestrator

        Dim profiliProvider As IProfiliMisureProvider = New MockProfiliProvider()
        Dim builder As New FrameGeometryBuilder(profiliProvider)

        Dim renderer As New FrameRenderer()

        Dim coloriProvider As IColoriProvider = New MockColoriProvider()

        Return New FrameDrawingOrchestrator(builder, renderer, coloriProvider)
    End Function

    '=========================================================
    ' LOAD
    '=========================================================
    Private Sub FrmDettaglioElementoOfferta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True

        Try
            '=========================================================
            ' 0) Connessione DB
            '=========================================================
            Dim connStr As String = GetConnString()
            If String.IsNullOrWhiteSpace(connStr) Then
                MessageBox.Show("Connessione DB non valida.",
                            "Errore",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            '=========================================================
            ' 1) PULIZIA STAGING ALL'APERTURA (come FormClosed)
            ' NON deve MAI bloccare l'apertura
            '=========================================================
            Try
                Dim userId As String = ""
                Try
                    userId = SessioneUtente.UserId.ToString()
                Catch
                    userId = ""
                End Try

                If Not String.IsNullOrWhiteSpace(userId) Then
                    Dim svcClear As New CutListStagingService(connStr)
                    svcClear.ClearAllForUser(userId)
                End If
            Catch
                ' NON bloccare apertura
            End Try

            '=========================================================
            ' 2) ENSURE SCHEMA STAGING (Vetri + Barre)
            '=========================================================
            Dim svc As New CutListStagingService(connStr)
            svc.EnsureSchema()

            '=========================================================
            ' 3) ENSURE SCHEMA TABELLE PRINCIPALI
            '=========================================================
            DbSchemaManager.AssicuraTabellaElementiInLavorazione(connStr)
            DbSchemaManager.AssicuraTabellaFormeCatalogo(connStr)
            DbSchemaManager.AssicuraTabellaAccoppiatoriUtente(connStr)

            '=========================================================
            ' 4) FLUSSO IN BASE ALL'ORIGINE
            '=========================================================
            Select Case _modello.Origine
                Case TS_SOFTWARE.OrigineApertura.DaCatalogo
                    InizializzaDaCatalogo()

                Case TS_SOFTWARE.OrigineApertura.DaOffertaEsistente
                    CaricaDaOffertaEsistente()

                Case TS_SOFTWARE.OrigineApertura.CreatorCatalogo
                    AvviaCreatorCatalogo()

                Case Else
                    MessageBox.Show("Origine non valida. Impossibile aprire l'elemento.",
                                "Errore",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
                    Me.Close()
                    Return
            End Select

            '=========================================================
            ' 5) STAGING BARRE (solo telaio) - UNA sola volta
            '=========================================================
            RebuildAllStaging()

            '=========================================================
            ' 6) Sync accoppiatori legacy per disegno
            '=========================================================
            Dim vista As TipoVista =
            If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)

            SyncAccLegacyFromJson(LatoTelaio.Top, vista)
            SyncAccLegacyFromJson(LatoTelaio.Right, vista)
            SyncAccLegacyFromJson(LatoTelaio.Bottom, vista)
            SyncAccLegacyFromJson(LatoTelaio.Left, vista)

            '=========================================================
            ' 7) UI
            '=========================================================
            Me.Text = $"Dettaglio - {_modello.ClasseNome} / {_modello.TipoNome} ({_modello.Origine})"

            '=========================================================
            ' 8) REDRAW
            '=========================================================
            _autoZoomDone = False
            picVistaInternaEsterna.Invalidate()

        Catch ex As Exception
            MessageBox.Show("Errore in apertura elemento: " & ex.Message,
                        "Errore",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub InizializzaDaCatalogo()

        If _modello Is Nothing Then
            MessageBox.Show("Modello mancante.", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim idUtente As String = SessioneUtente.UserId.ToString()
        Dim classeId As Integer = _modello.ClasseId
        Dim formaId As Integer = _modello.FormaId

        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Dim connStr As String = $"Data Source={dbPath};Version=3;"

        '=====================================================
        ' 1) Trova elemento_id template
        '=====================================================
        Dim elementoIdTemplate As String = ""

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT elemento_id
FROM FormeCatalogo
WHERE classe_id=@cid AND forma_id=@fid
ORDER BY versione DESC
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@cid", classeId)
                cmd.Parameters.AddWithValue("@fid", formaId)

                Dim o As Object = cmd.ExecuteScalar()

                If o Is Nothing OrElse o Is DBNull.Value Then
                    MessageBox.Show("Template non trovato.", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                elementoIdTemplate = o.ToString()

            End Using
        End Using

        '=====================================================
        ' 2) Carica template COMPLETO
        '=====================================================
        Dim catRepo As New CatalogoRepository(connStr)
        Dim modelloTemplate As ModelloElemento = catRepo.CaricaTemplateDaElementoId(elementoIdTemplate)

        If modelloTemplate Is Nothing Then
            MessageBox.Show("Template non caricabile.", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        '=====================================================
        ' 3) Copia nel modello runtime (_modello)
        '=====================================================
        _modello.LarghezzaMM = modelloTemplate.LarghezzaMM
        _modello.AltezzaMM = modelloTemplate.AltezzaMM
        _modello.Quantita = modelloTemplate.Quantita

        _modello.ClasseId = modelloTemplate.ClasseId
        _modello.FormaId = modelloTemplate.FormaId
        _modello.ClasseNome = modelloTemplate.ClasseNome
        _modello.TipoNome = modelloTemplate.TipoNome

        _modello.MarchioProfiloId = modelloTemplate.MarchioProfiloId
        _modello.SistemaId = modelloTemplate.SistemaId
        _modello.TelaioProfiloId = modelloTemplate.TelaioProfiloId
        _modello.AntaProfiloId = modelloTemplate.AntaProfiloId
        _modello.FormaTypeAnta =
    If(modelloTemplate.FormaTypeAnta > 0,
       modelloTemplate.FormaTypeAnta,
       1)
        _modello.ScambioBattutaProfiloId = modelloTemplate.ScambioBattutaProfiloId

        _modello.FrameTypeId =
    If(modelloTemplate.FrameTypeId > 0,
       modelloTemplate.FrameTypeId,
       CInt(FrameType.TF01_STD45))

        _modello.TopMode = modelloTemplate.TopMode
        _modello.TopProfiloId = modelloTemplate.TopProfiloId
        _modello.RightMode = modelloTemplate.RightMode
        _modello.RightProfiloId = modelloTemplate.RightProfiloId
        _modello.BottomMode = modelloTemplate.BottomMode
        _modello.BottomProfiloId = modelloTemplate.BottomProfiloId
        _modello.LeftMode = modelloTemplate.LeftMode
        _modello.LeftProfiloId = modelloTemplate.LeftProfiloId

        _modello.TaglioZetaTopMM = modelloTemplate.TaglioZetaTopMM
        _modello.TaglioZetaRightMM = modelloTemplate.TaglioZetaRightMM
        _modello.TaglioZetaBottomMM = modelloTemplate.TaglioZetaBottomMM
        _modello.TaglioZetaLeftMM = modelloTemplate.TaglioZetaLeftMM

        _modello.ColoreInternoId = modelloTemplate.ColoreInternoId
        _modello.ColoreEsternoId = modelloTemplate.ColoreEsternoId
        _modello.FinituraId = modelloTemplate.FinituraId
        _modello.GuarnizioneId = modelloTemplate.GuarnizioneId

        _modello.VetroDefaultId = modelloTemplate.VetroDefaultId
        _modello.FerramentaMarchioId = modelloTemplate.FerramentaMarchioId
        _modello.FerramentaModelloId = modelloTemplate.FerramentaModelloId
        _modello.ManigliaId = modelloTemplate.ManigliaId
        _modello.ManigliaColoreId = modelloTemplate.ManigliaColoreId

        '=====================================================
        ' JSON CORE
        '=====================================================
        _modello.ShapeJson = If(modelloTemplate.ShapeJson, "{}")
        _modello.DivisioniJson = If(modelloTemplate.DivisioniJson, "")
        Debug.WriteLine("=== INIT DEBUG DIVISIONI ===")
        Debug.WriteLine("modelloTemplate.DivisioniJson = " & If(modelloTemplate.DivisioniJson, "NULL"))
        Debug.WriteLine("_modello.DivisioniJson = " & If(_modello.DivisioniJson, "NULL"))
        Debug.WriteLine("=== LOAD DIVISIONI JSON RAW ===")
        Debug.WriteLine(If(_modello.DivisioniJson, "NULL"))

        Dim divNodesTest = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.GetNodes(_modello.DivisioniJson)

        If divNodesTest Is Nothing Then
            Debug.WriteLine("divNodesTest = Nothing")
        Else
            Debug.WriteLine("divNodesTest.Count = " & divNodesTest.Count.ToString())
            For Each n In divNodesTest
                If n Is Nothing Then Continue For
                Debug.WriteLine("NodeId=" & n.NodeId.ToString() &
                        " Type=" & n.Type.ToString() &
                        " Axis=" & n.Pos.Axis &
                        " CellIndex=" & n.CellIndex.ToString() &
                        " LenMM=" & n.LenMM.ToString())
            Next
        End If
        '=====================================================
        ' ✅ FIX: inizializza contatore Divisioni
        '=====================================================
        Dim maxDivId As Integer = 0

        Dim divNodes = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.GetNodes(_modello.DivisioniJson)

        If divNodes IsNot Nothing Then
            For Each n In divNodes
                If n Is Nothing Then Continue For
                If n.NodeId > maxDivId Then maxDivId = n.NodeId
            Next
        End If

        _modello.DivSeqCounter = maxDivId
        '=====================================================
        ' CELLE JSON V2
        ' - se la JSON è vuota => root vuota
        ' - se la JSON è parsabile => la tengo
        ' - NON richiedo Modules.Count > 0
        '=====================================================
        _modello.CellsJson = If(modelloTemplate.CellsJson, "")

        Debug.WriteLine("=== LOAD CELLS JSON RAW ===")
        Debug.WriteLine(_modello.CellsJson)

        Dim jsonValidaV2 As Boolean = False

        If Not String.IsNullOrWhiteSpace(_modello.CellsJson) Then
            Try
                Dim rootTest = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.FromJson(_modello.CellsJson)
                If rootTest IsNot Nothing Then
                    jsonValidaV2 = True
                End If
            Catch
                jsonValidaV2 = False
            End Try
        End If

        If Not jsonValidaV2 Then
            Debug.WriteLine("=== CELLS JSON ASSENTE / NON VALIDA -> CREO ROOT V2 VUOTA ===")

            Dim rootV2 As New TS_SOFTWARE.CellsJsonV2.CellsRoot()
            _modello.CellsJson = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.ToJson(rootV2)
        End If

        Debug.WriteLine("=== LOAD CELLS JSON FINAL ===")
        Debug.WriteLine(_modello.CellsJson)



        '=====================================================
        ' ACCOPPIATORI
        '=====================================================
        _modello.AccTopJson = If(modelloTemplate.AccTopJson, "")
        _modello.AccRightJson = If(modelloTemplate.AccRightJson, "")
        _modello.AccBottomJson = If(modelloTemplate.AccBottomJson, "")
        _modello.AccLeftJson = If(modelloTemplate.AccLeftJson, "")

        Dim maxId As Integer = 0
        Dim allLists As New List(Of List(Of AccoppiatoriJson.AccNode)) From {
        AccoppiatoriJson.LoadList(_modello.AccTopJson),
        AccoppiatoriJson.LoadList(_modello.AccRightJson),
        AccoppiatoriJson.LoadList(_modello.AccBottomJson),
        AccoppiatoriJson.LoadList(_modello.AccLeftJson)
    }

        For Each lst In allLists
            If lst Is Nothing Then Continue For
            For Each n In lst
                If n Is Nothing Then Continue For
                If n.NodeId > maxId Then maxId = n.NodeId
            Next
        Next

        _modello.AccSeqCounter = maxId

        '=====================================================
        ' 4) Imposta ID WORK runtime
        ' - uso lo stesso elemento_id del template catalogo
        ' - NON creo un nuovo Guid
        '=====================================================
        _modello.ElementoId = modelloTemplate.ElementoId

        '=====================================================
        ' 5) Salva modello runtime
        '=====================================================
        Dim elemRepo As New ElementiRepository(connStr)
        elemRepo.Salva(idUtente, _modello)
        Debug.WriteLine("=== DOPO SALVA RUNTIME ===")
        Debug.WriteLine("_modello.DivisioniJson = " & If(_modello.DivisioniJson, "NULL"))
        '=====================================================
        ' 6) Debug UI + Redraw
        '=====================================================
        CaricaDebugListBox(ListBox1, _modello)

        _autoZoomDone = False
        picVistaInternaEsterna.Invalidate()

    End Sub

    '=========================================================
    ' Legge cells_json dalla tabella ElementiInLavorazione
    ' (1 riga per id_usuario)
    '=========================================================
    Private Function CaricaCellsJsonDaDb(connStr As String, idUtente As String) As String

        If String.IsNullOrWhiteSpace(connStr) Then Return ""
        If String.IsNullOrWhiteSpace(idUtente) Then Return ""

        Try
            Using conn As New SQLiteConnection(connStr)
                conn.Open()

                Using cmd As New SQLiteCommand("
SELECT cells_json
FROM ElementiInLavorazione
WHERE id_usuario = @idu
LIMIT 1;", conn)

                    cmd.Parameters.AddWithValue("@idu", idUtente)

                    Dim o As Object = cmd.ExecuteScalar()
                    If o Is Nothing OrElse o Is DBNull.Value Then Return ""
                    Return o.ToString()
                End Using
            End Using
        Catch
            Return ""
        End Try

    End Function


    '=========================================================
    ' CARICA DA OFFERTA ESISTENTE
    '=========================================================
    Private Sub CaricaDaOffertaEsistente()
        ' TODO:
        ' 1) leggere dal DB tramite elemento_id
        ' 2) assegnare tutte le proprietà a _modello
        ' 3) aggiornare UI e disegno
    End Sub

    '=========================================================
    ' CREATOR CATALOGO
    '=========================================================
    Private Sub AvviaCreatorCatalogo()
        ' TODO: tua logica per creare/modificare template
    End Sub

    '=========================================================
    ' GET CONNSTRING
    '=========================================================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    Private Function GetVetroSpessore(vetroId As Integer) As Double
        If vetroId <= 0 Then Return 0
        Try
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()
                Using cmd As New SQLiteCommand(
                    "SELECT COALESCE(SpessoreTotMM,0) FROM Vetri WHERE Id=@id LIMIT 1;", cn)
                    cmd.Parameters.AddWithValue("@id", vetroId)
                    Dim obj = cmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                        Dim v As Double = 0
                        Double.TryParse(obj.ToString(), v)
                        Return v
                    End If
                End Using
            End Using
        Catch
        End Try
        Return 0
    End Function
    '=========================================================
    ' PAINT - SOLO ORCHESTRATOR/RENDERER
    ' (le quote le fa FrameRenderer.Render)
    '=========================================================
    Private Sub picVistaInternaEsterna_Paint(sender As Object, e As PaintEventArgs) _
    Handles picVistaInternaEsterna.Paint

        If _modello Is Nothing OrElse _orchestrator Is Nothing Then Return
        If picVistaInternaEsterna.Width <= 10 OrElse picVistaInternaEsterna.Height <= 10 Then Return

        ' 0) Reset grafica
        e.Graphics.ResetTransform()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(Color.White)

        ' 1) Map modello -> input
        Dim input As FrameInput = _orchestrator.MapToInputPub(_modello)
        If input Is Nothing Then Return

        ' 2) Build geometria WORLD (mm)
        _ctxLast = _orchestrator.Builder.Build(input)
        If _ctxLast Is Nothing Then Return

        EnsureCellsTree(_ctxLast)

        Dim vistaNow As TipoVista = If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)
        ApplyDivisionToCells(_ctxLast, vistaNow)

        ' 3) Bounds WORLD per auto-fit
        Dim boundsWorld As RectangleF = _ctxLast.RectLimiteQuote
        If boundsWorld.Width <= 0 OrElse boundsWorld.Height <= 0 Then Return

        ' 4) Auto-fit una sola volta
        If Not _autoZoomDone Then
            Dim scaleX As Single = CSng(picVistaInternaEsterna.Width) / boundsWorld.Width
            Dim scaleY As Single = CSng(picVistaInternaEsterna.Height) / boundsWorld.Height

            _zoomFactor = Math.Max(0.0001F, Math.Min(scaleX, scaleY) * 0.9F)
            _panWorldX = 0.0F
            _panWorldY = 0.0F
            _autoZoomDone = True
        End If

        ' 5) View settings
        Dim view As FrameViewSettings = GetViewSettingsCorrente()

        '-----------------------------------------------------
        ' PASSO TUTTI GLI HOVER CORRENTI AL RENDERER
        '-----------------------------------------------------
        view.HoverAntaCellIndex = _hoverAntaCellIndex
        view.HoverAntaModuleIndex = _hoverAntaModuleIndex
        view.HoverScambioCellIndex = _hoverScambioCellIndex
        view.HoverScambioModuleIndex = _hoverScambioModuleIndex

        view.HoverAntaLato = _hoverAntaLato
        view.HoverAntaVetroCellIndex = _hoverAntaVetroCellIndex
        view.HoverAntaVetroModuleIndex = _hoverAntaVetroModuleIndex
        view.HoverAntaFermavetroCell = _hoverAntaFermavetroCell
        view.HoverAntaFermavetroModule = _hoverAntaFermavetroModule
        view.HoverAntaFermavetroLato = _hoverAntaFermavetroLato
        view.HoverVetroCellIndex = _hoverVetroIndex
        view.HoverFermavetroCell = _hoverFermavetroIndex
        view.HoverFermavetroLato = _hoverFermavetroLato
        view.MouseScreenPt = _lastMousePt
        view.HoverCellIndex = _hoverCellIndex
        view.HoverDivNodeIndex = _hoverDivNodeIndex
        view.HoverAccNodeIndex = _hoverAccNodeIndex
        view.HoverLato = _hoverLato
        view.HoverRoot = _hoverRoot
        view.HoverQuoteIndex = _hoverQuoteBoxIndex

        ' 6) Applico transform WORLD->SCREEN
        ApplyWorldToScreenTransform(
        e.Graphics,
        _ctxLast.RectLimiteQuote,
        view,
        picVistaInternaEsterna.ClientSize
    )

        ' 7) Disegno tutto via renderer
        _orchestrator.DisegnaConCtx(
        e.Graphics,
        _modello,
        view,
        picVistaInternaEsterna.Size,
        _ctxLast
    )

        '=========================================================
        ' POST-PAINT: rebuild staging DOPO che ctx/celle/div sono aggiornati
        ' (qui NON devo salvare JSON o cambiare modello)
        '=========================================================
        If _pendingStagingRebuild Then
            _pendingStagingRebuild = False
            RebuildAllStaging()
        End If

    End Sub

    '========================================================
    ' MOUSE MOVE - Hover con priorità:
    ' 1) Accoppiatori (nodo)
    ' 2) Divisioni (montanti / traversi)
    ' 2.5) VETRO (prima della cella)
    ' 3) Celle (root divisa)
    ' 3.5) Quote (box testo)
    ' 4) Lati telaio
    ' 5) Root
    '========================================================
    Private Sub picVistaInternaEsterna_MouseMove(sender As Object, e As MouseEventArgs) _
Handles picVistaInternaEsterna.MouseMove

        If _orchestrator Is Nothing OrElse _modello Is Nothing Then Return
        If _ctxLast Is Nothing Then Return

        _lastMousePt = e.Location

        Dim view As FrameViewSettings = GetViewSettingsCorrente()

        '------------------------------------------------
        ' SCREEN -> WORLD (mm) (coerente col Paint)
        '------------------------------------------------
        Dim ptWorld As PointF =
        ScreenToWorld(e.Location, _ctxLast.RectLimiteQuote, view, picVistaInternaEsterna.ClientSize)

        Dim ptWorldLogic As PointF = ptWorld

        '================================================
        ' STEP 1: cella leaf SOTTO IL MOUSE
        '================================================
        Dim cellIdxFromMouse As Integer = HitTestCellIndexFromTree(ptWorldLogic)

        '================================================
        ' BLOCCO HOVER ROOT/CELLA SE LA CELLA CONTIENE GIA' UNA ANTA
        '================================================
        Dim hoverSuCellaConAnta As Boolean = False

        If cellIdxFromMouse >= 0 Then
            Try
                Dim itV2Hover As TS_SOFTWARE.CellsJsonV2.CellItem =
                TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(If(_modello.CellsJson, ""), cellIdxFromMouse)

                If itV2Hover IsNot Nothing AndAlso
               itV2Hover.Schema IsNot Nothing AndAlso
               itV2Hover.Schema.Modules IsNot Nothing AndAlso
               itV2Hover.Schema.Modules.Count > 0 Then

                    Dim m0 As TS_SOFTWARE.CellsJsonV2.CellModule = itV2Hover.Schema.Modules(0)

                    If m0 IsNot Nothing AndAlso
                   m0.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA) Then

                        hoverSuCellaConAnta = True
                    End If
                End If

            Catch
                hoverSuCellaConAnta = False
            End Try
        End If

        ' opzionale: aggiorna selezione persistente se NON sto sopra una cella con anta
        If cellIdxFromMouse >= 0 AndAlso Not hoverSuCellaConAnta Then
            _selectedCellIndex = cellIdxFromMouse
        End If

        '------------------------------------------------
        ' 1) HIT TEST ACCOPPIATORI (priorità massima)
        '------------------------------------------------
        Dim nuovoHoverAcc As Nullable(Of LatoTelaio) = Nothing
        Dim nuovoHoverAccNodeIndex As Integer = -1

        nuovoHoverAccNodeIndex = HitTestAccNodeIndex(_ctxLast, ptWorld)

        If nuovoHoverAccNodeIndex >= 0 AndAlso
       _ctxLast.AccNodes IsNot Nothing AndAlso
       nuovoHoverAccNodeIndex < _ctxLast.AccNodes.Count Then

            nuovoHoverAcc = _ctxLast.AccNodes(nuovoHoverAccNodeIndex).Lato
        End If

        '------------------------------------------------
        ' 2) HIT TEST DIVISIONI
        '------------------------------------------------
        Dim nuovoHoverDivIndex As Integer = -1

        If Not nuovoHoverAcc.HasValue Then
            nuovoHoverDivIndex = HitTestDivNodeIndex(_ctxLast, view, ptWorldLogic)
        End If

        '------------------------------------------------
        ' 2.5) HIT TEST VETRO (prima della cella)
        '   usa SCREEN (e.Location) perché VetroHits.RectScreen è in PX
        '------------------------------------------------
        Dim nuovoHoverVetroIndex As Integer = -1
        Dim nuovoHoverFermavetroIndex As Integer = -1
        Dim nuovoHoverFermavetroLato As Integer = 0

        If Not nuovoHoverAcc.HasValue AndAlso nuovoHoverDivIndex < 0 Then
            If _ctxLast.VetroHits IsNot Nothing AndAlso _ctxLast.VetroHits.Count > 0 Then
                For i As Integer = 0 To _ctxLast.VetroHits.Count - 1
                    If _ctxLast.VetroHits(i).RectScreen.Contains(e.Location) Then
                        nuovoHoverVetroIndex = _ctxLast.VetroHits(i).CellIndex
                        Exit For
                    End If
                Next
            End If
            ' Fermavetro fisso: solo se NON è già sul vetro
            If nuovoHoverVetroIndex < 0 Then
                If _ctxLast.FermavetroHits IsNot Nothing AndAlso _ctxLast.FermavetroHits.Count > 0 Then
                    For i As Integer = 0 To _ctxLast.FermavetroHits.Count - 1
                        If _ctxLast.FermavetroHits(i).RectScreen.Contains(e.Location) Then
                            nuovoHoverFermavetroIndex = _ctxLast.FermavetroHits(i).CellIndex
                            nuovoHoverFermavetroLato = _ctxLast.FermavetroHits(i).Lato
                            Exit For
                        End If
                    Next
                End If
            End If
        End If

        '------------------------------------------------
        ' 2.6) HIT TEST AREA ANTA INTERNA (SCREEN)
        '------------------------------------------------
        Dim nuovoHoverAntaCellIndex As Integer = -1
        Dim nuovoHoverAntaModuleIndex As Integer = -1

        Dim nuovoHoverAntaVetroCellIndex As Integer = -1
        Dim nuovoHoverAntaVetroModuleIndex As Integer = -1
        Dim nuovoHoverAntaFermavetroCell As Integer = -1
        Dim nuovoHoverAntaFermavetroModule As Integer = -1
        Dim nuovoHoverAntaFermavetroLato As Integer = 0

        Dim nuovoHoverManigliaCellIndex As Integer = -1
        Dim nuovoHoverManigliaModuleIndex As Integer = -1

        Dim nuovoHoverScambioCellIndex As Integer = -1
        Dim nuovoHoverScambioModuleIndex As Integer = -1



        If Not nuovoHoverAcc.HasValue AndAlso
    nuovoHoverDivIndex < 0 AndAlso
    nuovoHoverVetroIndex < 0 Then

            '----------------------------------------
            ' HIT TEST MANIGLIA
            '----------------------------------------
            If _ctxLast.HandleHits IsNot Nothing AndAlso _ctxLast.HandleHits.Count > 0 Then

                For i As Integer = 0 To _ctxLast.HandleHits.Count - 1

                    Dim h = _ctxLast.HandleHits(i)

                    ' DEBUG per verificare se il mouse entra nella maniglia
                    If h.RectScreen.Contains(ptWorldLogic) Then


                        nuovoHoverManigliaCellIndex = h.CellIndex
                        nuovoHoverManigliaModuleIndex = h.ModuleIndex

                        ' la maniglia appartiene comunque all'anta
                        nuovoHoverAntaCellIndex = h.CellIndex
                        nuovoHoverAntaModuleIndex = h.ModuleIndex

                        Exit For

                    End If

                Next

            End If

            '----------------------------------------
            ' HIT TEST SCAMBIO BATTUTA
            '----------------------------------------
            If _ctxLast.AntaScambioHits IsNot Nothing AndAlso _ctxLast.AntaScambioHits.Count > 0 Then

                For i As Integer = 0 To _ctxLast.AntaScambioHits.Count - 1

                    If _ctxLast.AntaScambioHits(i).RectScreen.Contains(e.Location) Then

                        nuovoHoverScambioCellIndex = _ctxLast.AntaScambioHits(i).CellIndex
                        nuovoHoverScambioModuleIndex = _ctxLast.AntaScambioHits(i).ModuleIndex

                        ' spegne hover anta
                        nuovoHoverAntaCellIndex = -1
                        nuovoHoverAntaModuleIndex = -1

                        Exit For

                    End If

                Next

            End If





            '----------------------------------------
            ' HIT TEST VETRO ANTA
            '----------------------------------------
            If _ctxLast.AntaVetroHits IsNot Nothing AndAlso _ctxLast.AntaVetroHits.Count > 0 Then

                For i As Integer = 0 To _ctxLast.AntaVetroHits.Count - 1

                    If _ctxLast.AntaVetroHits(i).RectScreen.Contains(e.Location) Then

                        nuovoHoverAntaVetroCellIndex = _ctxLast.AntaVetroHits(i).CellIndex
                        nuovoHoverAntaVetroModuleIndex = _ctxLast.AntaVetroHits(i).ModuleIndex

                        Exit For

                    End If

                Next

            End If

            '----------------------------------------
            ' HIT TEST FERMAVETRO ANTA (solo se NON è già sul vetro)
            '----------------------------------------
            If nuovoHoverAntaVetroCellIndex < 0 Then
                If _ctxLast.AntaFermavetroHits IsNot Nothing AndAlso _ctxLast.AntaFermavetroHits.Count > 0 Then
                    For i As Integer = 0 To _ctxLast.AntaFermavetroHits.Count - 1
                        If _ctxLast.AntaFermavetroHits(i).RectScreen.Contains(e.Location) Then
                            nuovoHoverAntaFermavetroCell = _ctxLast.AntaFermavetroHits(i).CellIndex
                            nuovoHoverAntaFermavetroModule = _ctxLast.AntaFermavetroHits(i).ModuleIndex
                            nuovoHoverAntaFermavetroLato = _ctxLast.AntaFermavetroHits(i).Lato
                            Exit For
                        End If
                    Next
                End If
            End If
            '----------------------------------------
            ' PRIORITA' TELAIO ESTERNO SU ANTA
            '----------------------------------------
            Dim mouseSuTelaioEsterno As Boolean = False

            If view.Vista = TipoVista.Esterna Then
                If _ctxLast.PathSideTopEsterno IsNot Nothing AndAlso _ctxLast.PathSideTopEsterno.PointCount > 0 AndAlso _ctxLast.PathSideTopEsterno.IsVisible(ptWorldLogic) Then
                    mouseSuTelaioEsterno = True
                ElseIf _ctxLast.PathSideRightEsterno IsNot Nothing AndAlso _ctxLast.PathSideRightEsterno.PointCount > 0 AndAlso _ctxLast.PathSideRightEsterno.IsVisible(ptWorldLogic) Then
                    mouseSuTelaioEsterno = True
                ElseIf _ctxLast.PathSideBottomEsterno IsNot Nothing AndAlso _ctxLast.PathSideBottomEsterno.PointCount > 0 AndAlso _ctxLast.PathSideBottomEsterno.IsVisible(ptWorldLogic) Then
                    mouseSuTelaioEsterno = True
                ElseIf _ctxLast.PathSideLeftEsterno IsNot Nothing AndAlso _ctxLast.PathSideLeftEsterno.PointCount > 0 AndAlso _ctxLast.PathSideLeftEsterno.IsVisible(ptWorldLogic) Then
                    mouseSuTelaioEsterno = True
                End If
            End If
            '----------------------------------------
            ' HIT TEST AREA ANTA
            ' - INTERNA: area anta interna
            ' - ESTERNA: solo profili anta visibili
            '----------------------------------------
            If nuovoHoverAntaVetroCellIndex < 0 AndAlso
   nuovoHoverScambioCellIndex < 0 AndAlso
   nuovoHoverManigliaCellIndex < 0 AndAlso
   (view.Vista <> TipoVista.Esterna OrElse Not mouseSuTelaioEsterno) Then

                If _ctxLast.AnteInputs IsNot Nothing AndAlso _ctxLast.AnteInputs.Count > 0 Then

                    For i As Integer = 0 To _ctxLast.AnteInputs.Count - 1

                        Dim ai As AntaInput = _ctxLast.AnteInputs(i)
                        If ai Is Nothing Then Continue For

                        Dim ctxAntaHit As AntaGeometryContext = (New AntaGeometryBuilder()).Build(ai)
                        If ctxAntaHit Is Nothing Then Continue For

                        If view.Vista = TipoVista.Esterna Then

                            Dim hitProfiloAnta As Boolean = False

                            If ctxAntaHit.PathAntaTop IsNot Nothing AndAlso ctxAntaHit.PathAntaTop.PointCount > 0 AndAlso ctxAntaHit.PathAntaTop.IsVisible(ptWorldLogic) Then
                                hitProfiloAnta = True
                            ElseIf ctxAntaHit.PathAntaRight IsNot Nothing AndAlso ctxAntaHit.PathAntaRight.PointCount > 0 AndAlso ctxAntaHit.PathAntaRight.IsVisible(ptWorldLogic) Then
                                hitProfiloAnta = True
                            ElseIf ctxAntaHit.PathAntaBottom IsNot Nothing AndAlso ctxAntaHit.PathAntaBottom.PointCount > 0 AndAlso ctxAntaHit.PathAntaBottom.IsVisible(ptWorldLogic) Then
                                hitProfiloAnta = True
                            ElseIf ctxAntaHit.PathAntaLeft IsNot Nothing AndAlso ctxAntaHit.PathAntaLeft.PointCount > 0 AndAlso ctxAntaHit.PathAntaLeft.IsVisible(ptWorldLogic) Then
                                hitProfiloAnta = True
                            End If

                            If hitProfiloAnta Then
                                nuovoHoverAntaCellIndex = ai.CellIndex
                                nuovoHoverAntaModuleIndex = ai.AntaIndexInCell
                                Exit For
                            End If

                        Else

                            If _ctxLast.AntaInnerHits IsNot Nothing AndAlso _ctxLast.AntaInnerHits.Count > 0 Then
                                For j As Integer = 0 To _ctxLast.AntaInnerHits.Count - 1
                                    If _ctxLast.AntaInnerHits(j).CellIndex = ai.CellIndex AndAlso
                           _ctxLast.AntaInnerHits(j).ModuleIndex = ai.AntaIndexInCell AndAlso
                           _ctxLast.AntaInnerHits(j).RectScreen.Contains(e.Location) Then

                                        nuovoHoverAntaCellIndex = ai.CellIndex
                                        nuovoHoverAntaModuleIndex = ai.AntaIndexInCell
                                        Exit For
                                    End If
                                Next
                            End If

                            If nuovoHoverAntaCellIndex >= 0 Then Exit For

                        End If

                    Next

                End If

            End If

        End If


        '------------------------------------------------
        ' 2.7) HIT TEST LATO ANTA (SCREEN)
        '------------------------------------------------
        Dim nuovoHoverAntaLato As AntaLatoHover = AntaLatoHover.None

        If nuovoHoverAntaCellIndex >= 0 AndAlso nuovoHoverAntaModuleIndex >= 0 Then

            If _ctxLast.AntaInnerHits IsNot Nothing AndAlso _ctxLast.AntaInnerHits.Count > 0 Then
                For i As Integer = 0 To _ctxLast.AntaInnerHits.Count - 1

                    Dim h As FrameGeometryContext.AntaInnerHit = _ctxLast.AntaInnerHits(i)

                    If h.CellIndex = nuovoHoverAntaCellIndex AndAlso
               h.ModuleIndex = nuovoHoverAntaModuleIndex Then

                        Dim r As RectangleF = h.RectScreen
                        Dim toll As Single = 18.0F

                        Dim dTop As Single = Math.Abs(CSng(e.Location.Y) - r.Top)
                        Dim dRight As Single = Math.Abs(CSng(e.Location.X) - r.Right)
                        Dim dBottom As Single = Math.Abs(CSng(e.Location.Y) - r.Bottom)
                        Dim dLeft As Single = Math.Abs(CSng(e.Location.X) - r.Left)

                        Dim dMin As Single = Math.Min(Math.Min(dTop, dRight), Math.Min(dBottom, dLeft))

                        If dMin <= toll Then
                            If dMin = dTop Then
                                nuovoHoverAntaLato = AntaLatoHover.Top
                            ElseIf dMin = dRight Then
                                nuovoHoverAntaLato = AntaLatoHover.Right
                            ElseIf dMin = dBottom Then
                                nuovoHoverAntaLato = AntaLatoHover.Bottom
                            ElseIf dMin = dLeft Then
                                nuovoHoverAntaLato = AntaLatoHover.Left
                            End If

                            If view.Vista = TipoVista.Esterna Then
                                If nuovoHoverAntaLato = AntaLatoHover.Left Then
                                    nuovoHoverAntaLato = AntaLatoHover.Right
                                ElseIf nuovoHoverAntaLato = AntaLatoHover.Right Then
                                    nuovoHoverAntaLato = AntaLatoHover.Left
                                End If
                            End If
                        End If

                        Exit For
                    End If

                Next
            End If

        End If
        '------------------------------------------------
        ' 3) HIT TEST CELLE (solo se NON acc, NON div, NON vetro, NON anta già presente)
        '------------------------------------------------
        Dim nuovoHoverCellIndex As Integer = -1

        If Not nuovoHoverAcc.HasValue AndAlso
   nuovoHoverDivIndex < 0 AndAlso
   nuovoHoverVetroIndex < 0 AndAlso
   nuovoHoverAntaCellIndex < 0 AndAlso
   Not hoverSuCellaConAnta Then

            Dim celle As List(Of FrameGeometryContext.CellaRenderNode) =
        If(view.Vista = TipoVista.Esterna, _ctxLast.CelleEsterno, _ctxLast.CelleInterno)

                If celle IsNot Nothing AndAlso celle.Count > 1 Then

                    Dim rRoot As RectangleF = _ctxLast.RectRootInterno

                    If rRoot.Width > 0 AndAlso rRoot.Height > 0 AndAlso rRoot.Contains(ptWorldLogic) Then

                        For i As Integer = 0 To celle.Count - 1
                            Dim c As FrameGeometryContext.CellaRenderNode = celle(i)

                            If c Is Nothing Then Continue For
                            If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For
                            If Not c.Rect.Contains(ptWorldLogic) Then Continue For

                            If c.Path IsNot Nothing AndAlso c.Path.PointCount > 0 Then
                                If c.Path.IsVisible(ptWorldLogic) Then
                                    nuovoHoverCellIndex = i
                                    Exit For
                                End If
                            Else
                                nuovoHoverCellIndex = i
                                Exit For
                            End If
                        Next

                    End If
                End If

        End If

        '------------------------------------------------
        ' 3.5) HIT TEST QUOTE (BOX TESTO) - SCREEN SPACE
        '   solo se NON acc, NON div, NON vetro, NON cella
        '------------------------------------------------
        Dim nuovoHoverQuoteIndex As Integer = -1

        If Not nuovoHoverAcc.HasValue AndAlso
       nuovoHoverDivIndex < 0 AndAlso
       nuovoHoverVetroIndex < 0 AndAlso
       nuovoHoverCellIndex < 0 Then

            Dim ptS As Point = e.Location

            If _ctxLast.QuoteHitRects IsNot Nothing AndAlso _ctxLast.QuoteHitRects.Count > 0 Then
                For i As Integer = 0 To _ctxLast.QuoteHitRects.Count - 1
                    If _ctxLast.QuoteHitRects(i).Contains(ptS) Then
                        nuovoHoverQuoteIndex = i
                        Exit For
                    End If
                Next
            End If

        End If

        '------------------------------------------------
        ' 4) HIT TEST LATI TELAIO
        '------------------------------------------------
        Dim nuovoHoverLato As Nullable(Of LatoTelaio) = Nothing

        If Not nuovoHoverAcc.HasValue AndAlso
   nuovoHoverDivIndex < 0 AndAlso
   nuovoHoverManigliaCellIndex < 0 AndAlso
   nuovoHoverScambioCellIndex < 0 AndAlso
   nuovoHoverAntaVetroCellIndex < 0 AndAlso
   nuovoHoverAntaCellIndex < 0 AndAlso
   nuovoHoverCellIndex < 0 AndAlso
   nuovoHoverQuoteIndex < 0 Then

            If view.Vista = TipoVista.Interna Then

                If _ctxLast.PathSideTop IsNot Nothing AndAlso _ctxLast.PathSideTop.PointCount > 0 AndAlso _ctxLast.PathSideTop.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Top
                ElseIf _ctxLast.PathSideRight IsNot Nothing AndAlso _ctxLast.PathSideRight.PointCount > 0 AndAlso _ctxLast.PathSideRight.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Right
                ElseIf _ctxLast.PathSideBottom IsNot Nothing AndAlso _ctxLast.PathSideBottom.PointCount > 0 AndAlso _ctxLast.PathSideBottom.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Bottom
                ElseIf _ctxLast.PathSideLeft IsNot Nothing AndAlso _ctxLast.PathSideLeft.PointCount > 0 AndAlso _ctxLast.PathSideLeft.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Left
                End If

            Else

                If _ctxLast.PathSideTopEsterno IsNot Nothing AndAlso _ctxLast.PathSideTopEsterno.PointCount > 0 AndAlso _ctxLast.PathSideTopEsterno.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Top
                ElseIf _ctxLast.PathSideRightEsterno IsNot Nothing AndAlso _ctxLast.PathSideRightEsterno.PointCount > 0 AndAlso _ctxLast.PathSideRightEsterno.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Right
                ElseIf _ctxLast.PathSideBottomEsterno IsNot Nothing AndAlso _ctxLast.PathSideBottomEsterno.PointCount > 0 AndAlso _ctxLast.PathSideBottomEsterno.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Bottom
                ElseIf _ctxLast.PathSideLeftEsterno IsNot Nothing AndAlso _ctxLast.PathSideLeftEsterno.PointCount > 0 AndAlso _ctxLast.PathSideLeftEsterno.IsVisible(ptWorld) Then
                    nuovoHoverLato = LatoTelaio.Left
                End If

            End If

        End If

        '------------------------------------------------
        ' 5) HIT TEST ROOT (solo se niente sopra, incluso vetro, e NON anta già presente)
        '------------------------------------------------
        Dim nuovoHoverRoot As Boolean = False

        If Not nuovoHoverAcc.HasValue AndAlso
       nuovoHoverDivIndex < 0 AndAlso
       nuovoHoverVetroIndex < 0 AndAlso
       nuovoHoverAntaCellIndex < 0 AndAlso
       nuovoHoverCellIndex < 0 AndAlso
       nuovoHoverQuoteIndex < 0 AndAlso
       Not nuovoHoverLato.HasValue AndAlso
       Not hoverSuCellaConAnta AndAlso
       (_ctxLast.CelleInterno Is Nothing OrElse _ctxLast.CelleInterno.Count <= 1) Then

            Dim rRootLogic As RectangleF = _ctxLast.RectRootInterno
            If rRootLogic.Width > 0 AndAlso rRootLogic.Height > 0 Then
                nuovoHoverRoot = rRootLogic.Contains(ptWorldLogic)
            End If

        End If

        '------------------------------------------------
        ' 6) APPLICA CAMBI + INVALIDATE (solo se serve)
        '------------------------------------------------
        Dim changed As Boolean = False

        If _hoverAccLato.HasValue <> nuovoHoverAcc.HasValue OrElse
   (_hoverAccLato.HasValue AndAlso nuovoHoverAcc.HasValue AndAlso _hoverAccLato.Value <> nuovoHoverAcc.Value) Then
            _hoverAccLato = nuovoHoverAcc
            changed = True
        End If

        If _hoverAccNodeIndex <> nuovoHoverAccNodeIndex Then
            _hoverAccNodeIndex = nuovoHoverAccNodeIndex
            changed = True
        End If

        If _hoverDivNodeIndex <> nuovoHoverDivIndex Then
            _hoverDivNodeIndex = nuovoHoverDivIndex
            changed = True
        End If

        If _hoverVetroIndex <> nuovoHoverVetroIndex Then
            _hoverVetroIndex = nuovoHoverVetroIndex
            changed = True
        End If

        If _hoverFermavetroIndex <> nuovoHoverFermavetroIndex OrElse _hoverFermavetroLato <> nuovoHoverFermavetroLato Then
            _hoverFermavetroIndex = nuovoHoverFermavetroIndex
            _hoverFermavetroLato = nuovoHoverFermavetroLato
            changed = True
        End If

        _ctxLast.HoverVetroIndex = _hoverVetroIndex
        _ctxLast.HoverFermavetroIndex = _hoverFermavetroIndex
        _ctxLast.HoverFermavetroLato = _hoverFermavetroLato

        If _hoverAntaCellIndex <> nuovoHoverAntaCellIndex Then
            _hoverAntaCellIndex = nuovoHoverAntaCellIndex
            changed = True
        End If

        If _hoverAntaModuleIndex <> nuovoHoverAntaModuleIndex Then
            _hoverAntaModuleIndex = nuovoHoverAntaModuleIndex
            changed = True
        End If

        If _hoverAntaVetroCellIndex <> nuovoHoverAntaVetroCellIndex Then
            _hoverAntaVetroCellIndex = nuovoHoverAntaVetroCellIndex
            changed = True
        End If

        If _hoverAntaVetroModuleIndex <> nuovoHoverAntaVetroModuleIndex Then
            _hoverAntaVetroModuleIndex = nuovoHoverAntaVetroModuleIndex
            changed = True
        End If

        If _hoverAntaFermavetroCell <> nuovoHoverAntaFermavetroCell OrElse
           _hoverAntaFermavetroModule <> nuovoHoverAntaFermavetroModule OrElse
           _hoverAntaFermavetroLato <> nuovoHoverAntaFermavetroLato Then
            _hoverAntaFermavetroCell = nuovoHoverAntaFermavetroCell
            _hoverAntaFermavetroModule = nuovoHoverAntaFermavetroModule
            _hoverAntaFermavetroLato = nuovoHoverAntaFermavetroLato
            changed = True
        End If

        If _hoverManigliaCellIndex <> nuovoHoverManigliaCellIndex Then
            _hoverManigliaCellIndex = nuovoHoverManigliaCellIndex
            changed = True
        End If

        If _hoverScambioCellIndex <> nuovoHoverScambioCellIndex Then
            _hoverScambioCellIndex = nuovoHoverScambioCellIndex
            changed = True
        End If

        If _hoverScambioModuleIndex <> nuovoHoverScambioModuleIndex Then
            _hoverScambioModuleIndex = nuovoHoverScambioModuleIndex
            changed = True
        End If


        If _hoverManigliaModuleIndex <> nuovoHoverManigliaModuleIndex Then
            _hoverManigliaModuleIndex = nuovoHoverManigliaModuleIndex
            changed = True
        End If


        If _hoverAntaLato <> nuovoHoverAntaLato Then
            _hoverAntaLato = nuovoHoverAntaLato
            changed = True
        End If

        If _hoverCellIndex <> nuovoHoverCellIndex Then
            _hoverCellIndex = nuovoHoverCellIndex
            changed = True
        End If

        If _hoverQuoteBoxIndex <> nuovoHoverQuoteIndex Then
            _hoverQuoteBoxIndex = nuovoHoverQuoteIndex
            changed = True
        End If

        If _hoverLato.HasValue <> nuovoHoverLato.HasValue OrElse
   (_hoverLato.HasValue AndAlso nuovoHoverLato.HasValue AndAlso _hoverLato.Value <> nuovoHoverLato.Value) Then
            _hoverLato = nuovoHoverLato
            changed = True
        End If

        If _hoverRoot <> nuovoHoverRoot Then
            _hoverRoot = nuovoHoverRoot
            changed = True
        End If

        If changed Then
            picVistaInternaEsterna.Invalidate()
        End If

    End Sub

    '=========================================================
    ' ACC - ricalcola LenMM per tutti i nodi ACC e salva su DB
    ' - chiamala dopo cambio LarghezzaMM/AltezzaMM
    '=========================================================
    Private Sub RecalcAccLenAllSides_AndSaveDb()
        If _modello Is Nothing Then Exit Sub

        Try
            ' Base misure telaio (nominali)
            Dim baseW As Integer = Math.Max(0, _modello.LarghezzaMM)
            Dim baseH As Integer = Math.Max(0, _modello.AltezzaMM)

            ' Somme spessori catene (mm)
            Dim totT As Integer = AccoppiatoriJson.SumMM(_modello.AccTopJson)
            Dim totB As Integer = AccoppiatoriJson.SumMM(_modello.AccBottomJson)
            Dim totL As Integer = AccoppiatoriJson.SumMM(_modello.AccLeftJson)
            Dim totR As Integer = AccoppiatoriJson.SumMM(_modello.AccRightJson)

            ' Len taglio: TOP/BOTTOM dipende da larghezza + left+right
            Dim lenTB As Integer = Math.Max(0, baseW + totL + totR)
            ' Len taglio: LEFT/RIGHT dipende da altezza + top+bottom
            Dim lenLR As Integer = Math.Max(0, baseH + totT + totB)

            ' Aggiorno tutti i nodi nei 4 JSON
            _modello.AccTopJson = UpdateAllAccNodesLen(_modello.AccTopJson, lenTB)
            _modello.AccBottomJson = UpdateAllAccNodesLen(_modello.AccBottomJson, lenTB)
            _modello.AccLeftJson = UpdateAllAccNodesLen(_modello.AccLeftJson, lenLR)
            _modello.AccRightJson = UpdateAllAccNodesLen(_modello.AccRightJson, lenLR)

            ' Salvo su DB (tabella accoppiatori utente / elemento)
            SalvaAccoppiatoriSuDb()

        Catch
            ' non bloccare mai
        End Try
    End Sub

    '=========================================================
    ' Helper: set LenMM uguale per ogni nodo presente in quel lato
    ' (usa UpdateLenByNodeId per restare coerente col tuo JSON)
    '=========================================================
    Private Function UpdateAllAccNodesLen(json As String, newLen As Integer) As String
        Dim j As String = If(json, "")
        Dim lst As List(Of AccNode) = AccoppiatoriJson.LoadList(j)
        If lst Is Nothing OrElse lst.Count = 0 Then Return j

        For Each n In lst
            If n Is Nothing Then Continue For
            If n.NodeId <= 0 Then Continue For
            j = AccoppiatoriJson.UpdateLenByNodeId(j, n.NodeId, newLen)
        Next

        Return j
    End Function

    '=========================================================
    ' DIV - aggiorna LenMM reale nel DivisioniJson (da geometria ctx) e salva
    ' - chiamala dopo cambio misure telaio / rebuild geometria
    '=========================================================
    Private Sub UpdateDivLenJson_FromCtx_AndSaveDb()

        If _modello Is Nothing OrElse _orchestrator Is Nothing Then Exit Sub

        Try
            ' 1) Build ctx aggiornato (WORLD mm)
            Dim input As FrameInput = _orchestrator.MapToInputPub(_modello)
            If input Is Nothing Then Exit Sub

            Dim ctx As FrameGeometryContext = _orchestrator.Builder.Build(input)
            If ctx Is Nothing Then Exit Sub

            If ctx.DivNodes Is Nothing OrElse ctx.DivNodes.Count = 0 Then Exit Sub
            If String.IsNullOrWhiteSpace(_modello.DivisioniJson) Then Exit Sub

            Dim json As String = _modello.DivisioniJson

            ' 2) Per ogni DivNode renderizzato, calcolo lunghezza reale e la scrivo nel JSON
            For Each dn In ctx.DivNodes
                If dn Is Nothing Then Continue For
                If dn.NodeId <= 0 Then Continue For

                Dim lenMm As Integer = 0

                ' --- modo più affidabile: se nel tuo dn hai già una proprietà LenMM/LengthMM usala
                ' (se non esiste, fallback con bounds)
                Try
                    ' fallback: bounds del path
                    If dn.Path IsNot Nothing AndAlso dn.Path.PointCount > 0 Then
                        Dim b As RectangleF = dn.Path.GetBounds()
                        Dim isMontante As Boolean =
                        (dn.Source IsNot Nothing AndAlso dn.Source.Type = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

                        lenMm = If(isMontante,
                               CInt(Math.Round(b.Height)),
                               CInt(Math.Round(b.Width)))
                    End If
                Catch
                    lenMm = 0
                End Try

                If lenMm <= 0 Then Continue For

                ' 3) Scrivo nel JSON sul nodo corrispondente
                '    (devi avere una funzione tipo UpdateLenByNodeId nel tuo JsonMontanteTraverso)
                json = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.UpdateLenByNodeId(json, dn.NodeId, lenMm)
            Next

            ' 4) salvo in modello + DB
            _modello.DivisioniJson = json
            SalvaDivisioniSuDb()

        Catch
            ' non bloccare
        End Try

    End Sub


    '========================================================
    ' MOUSE DOWN - priorità click:
    ' 0) QUOTE TELAIO (box testo)        -> apre FrmModificaMisure e aggiorna misure
    ' 1) DIVISIONE (montante/traverso)   -> apre dettaglio DIV
    ' 2) CELLA                           -> seleziona cella (persistente)
    ' 3) ACCOPPIATORE (area lato)        -> apre dettaglio ACC (catena)
    ' 4) LATO TELAIO                     -> apre dettaglio LATO
    ' 5) ROOT                            -> apre form e aggiunge DIV nel JSON (con cellIndex)
    '========================================================
    Private Sub picVistaInternaEsterna_MouseDown(sender As Object, e As MouseEventArgs) _
Handles picVistaInternaEsterna.MouseDown

        '=========================
        ' GUARD
        '=========================
        If _ctxLast Is Nothing Then Return
        If _orchestrator Is Nothing OrElse _modello Is Nothing Then Return

        Dim view As FrameViewSettings = GetViewSettingsCorrente()
        '================================================
        ' 0) HIT TEST QUOTE (BOX TESTO) - SCREEN SPACE
        '    PRIORITÀ: prima TELAIO, poi DIV
        '================================================
        If e.Button = MouseButtons.Left Then

            '--------------------------------------------
            ' 0A) QUOTE TELAIO (larghezza/altezza)
            '--------------------------------------------
            If _ctxLast.QuoteHitRects IsNot Nothing AndAlso _ctxLast.QuoteHitRects.Count > 0 Then

                Dim hitQuoteIndex As Integer = -1
                For i As Integer = 0 To _ctxLast.QuoteHitRects.Count - 1
                    If _ctxLast.QuoteHitRects(i).Contains(e.Location) Then
                        hitQuoteIndex = i
                        Exit For
                    End If
                Next

                If hitQuoteIndex >= 0 Then

                    '--- INTERCETTA quote AntaLarghezza prima di TryGetQuoteTelaio
                    If _ctxLast.QuoteHits IsNot Nothing AndAlso hitQuoteIndex < _ctxLast.QuoteHits.Count Then
                        Dim qh As FrameGeometryContext.QuoteHit = _ctxLast.QuoteHits(hitQuoteIndex)
                        If qh IsNot Nothing AndAlso qh.Kind = FrameGeometryContext.QuoteKind.AntaLarghezza Then
                            Dim anteHit As List(Of FrameGeometryContext.QuoteHit) =
                                _ctxLast.QuoteHits.
                                    Where(Function(q) q IsNot Nothing AndAlso q.Kind = FrameGeometryContext.QuoteKind.AntaLarghezza).
                                    ToList()
                            If anteHit IsNot Nothing AndAlso anteHit.Count >= 2 Then
                                If (Control.ModifierKeys And Keys.Control) = Keys.Control Then
                                    Dim risposta As DialogResult = MessageBox.Show(
                                        "Vuoi rendere simmetriche le ante?",
                                        "Ante simmetriche",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question)
                                    If risposta = DialogResult.Yes Then
                                        RenderAnteSimmetriche(qh, anteHit)
                                    End If
                                Else
                                    Using fMis As New FrmModificaMisure()
                                        fMis.ValoreMM = qh.ValueMM
                                        If fMis.ShowDialog(Me) = DialogResult.OK Then
                                            Dim newW As Integer = fMis.ValoreMM
                                            If newW > 0 Then AggiornaRatioAnta(qh, anteHit, newW)
                                        End If
                                    End Using
                                End If
                            End If
                            Return
                        End If
                    End If

                    '--- se la quota è Montante o Traverso -> salta a 0B
                    If _ctxLast.QuoteHits IsNot Nothing AndAlso hitQuoteIndex < _ctxLast.QuoteHits.Count Then
                        Dim qhKind As FrameGeometryContext.QuoteHit = _ctxLast.QuoteHits(hitQuoteIndex)
                        If qhKind IsNot Nothing AndAlso
                           (qhKind.Kind = FrameGeometryContext.QuoteKind.Montante OrElse
                            qhKind.Kind = FrameGeometryContext.QuoteKind.Traverso) Then
                            GoTo HandleDivQuote
                        End If
                    End If

                    Dim kind As QuoteTelaioKind
                    Dim oldValue As Integer

                    '--- offset: salta le quote AntaLarghezza in testa alla lista
                    Dim anteOffset As Integer = 0
                    If _ctxLast.QuoteHits IsNot Nothing Then
                        For Each qCheck As FrameGeometryContext.QuoteHit In _ctxLast.QuoteHits
                            If qCheck IsNot Nothing AndAlso qCheck.Kind = FrameGeometryContext.QuoteKind.AntaLarghezza Then
                                anteOffset += 1
                            Else
                                Exit For
                            End If
                        Next
                    End If
                    Dim adjustedIndex As Integer = hitQuoteIndex - anteOffset

                    If TryGetQuoteTelaioByIndex(_ctxLast, adjustedIndex, kind, oldValue) Then

                        Using f As New FrmModificaMisure()
                            f.ValoreMM = oldValue

                            If f.ShowDialog(Me) = DialogResult.OK Then

                                Dim newValue As Integer = f.ValoreMM
                                If newValue > 0 Then

                                    Dim rNom As RectangleF = _ctxLast.RectTelaioNominale
                                    Dim rIng As RectangleF = _ctxLast.RectIngombroTotale

                                    Dim deltaW As Integer = CInt(Math.Round(rIng.Width - rNom.Width))
                                    Dim deltaH As Integer = CInt(Math.Round(rIng.Height - rNom.Height))

                                    Select Case kind
                                        Case QuoteTelaioKind.LarghezzaNominale
                                            _modello.LarghezzaMM = newValue

                                        Case QuoteTelaioKind.LarghezzaIngombro
                                            Dim newNom As Integer = newValue - deltaW
                                            If newNom > 0 Then _modello.LarghezzaMM = newNom

                                        Case QuoteTelaioKind.AltezzaNominale
                                            _modello.AltezzaMM = newValue

                                        Case QuoteTelaioKind.AltezzaIngombro
                                            Dim newNom As Integer = newValue - deltaH
                                            If newNom > 0 Then _modello.AltezzaMM = newNom
                                    End Select

                                    '=========================================================
                                    ' 1) SALVA MISURE TELAIO SU DB
                                    '=========================================================
                                    SalvaMisureTelaioSuDb()
                                    ' aggiorna la lunghezza reale dei DIV nel JSON (montanti/traversi) e salva
                                    UpdateDivLenJson_FromCtx_AndSaveDb()
                                    '=========================================================
                                    ' 2) AGGIORNA JSON ACCOPPIATORI (LenMM)
                                    '=========================================================
                                    RecalcAccLenAllSides_AndSaveDb()

                                    '=========================================================
                                    ' 3) REBUILD STAGING COMPLETO
                                    '=========================================================
                                    RebuildAllStaging()

                                    '=========================================================
                                    ' 4) SYNC ACC LEGACY
                                    '=========================================================
                                    Dim vistaNow As TipoVista =
                            If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)

                                    SyncAccLegacyFromJson(LatoTelaio.Top, vistaNow)
                                    SyncAccLegacyFromJson(LatoTelaio.Right, vistaNow)
                                    SyncAccLegacyFromJson(LatoTelaio.Bottom, vistaNow)
                                    SyncAccLegacyFromJson(LatoTelaio.Left, vistaNow)

                                    '=========================================================
                                    ' 5) REDRAW
                                    '=========================================================
                                    _autoZoomDone = False
                                    picVistaInternaEsterna.Invalidate()
                                End If
                            End If
                        End Using

                        Return
                    End If
                End If
            End If


            '--------------------------------------------
            ' 0B) QUOTE DIV (montanti/traversi)
            ' - CTRL+click: multi-selezione (solo montanti o solo traversi)
            ' - click normale: FrmModificaMisure + UPDATE JSON (con ultima quota "chiusura")
            '--------------------------------------------
HandleDivQuote:
            If _ctxLast.QuoteHits IsNot Nothing AndAlso _ctxLast.QuoteHits.Count > 0 Then

                '========================
                ' Prima: capisco quale QuoteHit ho cliccato
                '========================
                Dim hitDiv As FrameGeometryContext.QuoteHit = Nothing

                For Each h In _ctxLast.QuoteHits
                    If h Is Nothing Then Continue For
                    If h.BoundsScreen.Contains(e.Location) Then
                        hitDiv = h
                        Exit For
                    End If
                Next

                '============================================================
                ' AntaLarghezza: modifica larghezza singola anta (asimmetria)
                '============================================================
                If hitDiv IsNot Nothing AndAlso hitDiv.Kind = FrameGeometryContext.QuoteKind.AntaLarghezza Then

                    Dim anteHit As List(Of FrameGeometryContext.QuoteHit) =
                        _ctxLast.QuoteHits.
                            Where(Function(q) q IsNot Nothing AndAlso q.Kind = FrameGeometryContext.QuoteKind.AntaLarghezza).
                            ToList()

                    If anteHit IsNot Nothing AndAlso anteHit.Count >= 2 Then
                        Using fMis As New FrmModificaMisure()
                            fMis.ValoreMM = hitDiv.ValueMM
                            If fMis.ShowDialog(Me) = DialogResult.OK Then
                                Dim newW As Integer = fMis.ValoreMM
                                If newW > 0 Then
                                    AggiornaRatioAnta(hitDiv, anteHit, newW)
                                End If
                            End If
                        End Using
                    End If
                    Return
                End If

                If hitDiv IsNot Nothing AndAlso
       (hitDiv.Kind = FrameGeometryContext.QuoteKind.Montante OrElse hitDiv.Kind = FrameGeometryContext.QuoteKind.Traverso) Then

                    '========================
                    ' CTRL + CLICK => multi-select (toggle)
                    '========================
                    If (Control.ModifierKeys And Keys.Control) = Keys.Control Then

                        '--- chiedi prima se rendere simmetrici
                        Dim tipoLabel As String = If(hitDiv.Kind = FrameGeometryContext.QuoteKind.Traverso, "traversi", "montanti")
                        Dim risposta As DialogResult = MessageBox.Show(
                            $"Vuoi rendere simmetrici i {tipoLabel}?",
                            "Simmetria",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question)
                        If risposta = DialogResult.Yes Then
                            RenderDivisioniSimmetriche(hitDiv.Kind)
                            Return
                        End If

                        _ctrlActive = True

                        ' prima selezione: fisso il tipo (solo montanti o solo traversi)
                        If Not _ctrlKind.HasValue Then
                            _ctrlKind = hitDiv.Kind
                        End If

                        ' se clicchi tipo diverso -> ignoro
                        If hitDiv.Kind <> _ctrlKind.Value Then
                            Return
                        End If

                        ' toggle (solo se TargetDivNodeId valido)
                        If hitDiv.TargetDivNodeId > 0 Then
                            If _ctrlSelectedDivIds.Contains(hitDiv.TargetDivNodeId) Then
                                _ctrlSelectedDivIds.Remove(hitDiv.TargetDivNodeId)
                            Else
                                _ctrlSelectedDivIds.Add(hitDiv.TargetDivNodeId)
                            End If
                        End If

                        picVistaInternaEsterna.Invalidate()
                        Return ' ✅ con CTRL non apro FrmModificaMisure
                    End If

                    '========================
                    ' CLICK NORMALE => modifica singola quota
                    '========================

                    '--- lista quote dello stesso tipo (ordine già coerente col renderer)
                    Dim sameKind As List(Of FrameGeometryContext.QuoteHit) =
            _ctxLast.QuoteHits.
                Where(Function(q) q IsNot Nothing AndAlso q.Kind = hitDiv.Kind).
                ToList()

                    If sameKind Is Nothing OrElse sameKind.Count = 0 Then Return

                    '--- capisco se ho cliccato l'ULTIMA quota (chiusura)
                    Dim isLastClosure As Boolean = False
                    Dim lastQ As FrameGeometryContext.QuoteHit = sameKind(sameKind.Count - 1)

                    If Object.ReferenceEquals(hitDiv, lastQ) OrElse lastQ.BoundsScreen = hitDiv.BoundsScreen Then
                        isLastClosure = True
                    ElseIf hitDiv.TargetDivNodeId <= 0 Then
                        isLastClosure = True
                    End If

                    Dim oldValueForForm As Integer
                    Dim targetToMove As FrameGeometryContext.QuoteHit = hitDiv

                    If isLastClosure AndAlso sameKind.Count >= 2 Then
                        oldValueForForm = lastQ.ValueMM
                        targetToMove = sameKind(sameKind.Count - 2) ' penultima (ultima utile)
                    Else
                        oldValueForForm = hitDiv.ValueMM
                        targetToMove = hitDiv
                    End If

                    If targetToMove Is Nothing OrElse targetToMove.TargetDivNodeId <= 0 Then
                        Return
                    End If

                    Using f As New FrmModificaMisure()
                        f.ValoreMM = oldValueForForm

                        If f.ShowDialog(Me) = DialogResult.OK Then

                            Dim newValue As Integer = f.ValoreMM
                            If newValue > 0 Then

                                Dim delta As Integer = newValue - oldValueForForm

                                ' se sto modificando l'ULTIMA quota, la penultima si muove al contrario
                                If isLastClosure Then
                                    delta = -delta
                                End If

                                If delta <> 0 Then

                                    Dim deltaOffset As Integer = delta
                                    If targetToMove.Kind = FrameGeometryContext.QuoteKind.Traverso Then
                                        deltaOffset = -delta
                                    End If

                                    '---------------------------------------------
                                    ' BLOCCO: se non c'è spazio dopo lo spostamento
                                    '---------------------------------------------
                                    Dim reason As String = ""
                                    If Not HaSpazioPerSpostamentoDiv(targetToMove.TargetDivNodeId, deltaOffset, reason) Then
                                        MessageBox.Show(
                                "Non c'è spazio sufficiente per spostare la divisione selezionata." & vbCrLf &
                                "Riduci la misura oppure modifica/rimuovi altre divisioni esistenti." & vbCrLf & vbCrLf &
                                reason,
                                "Divisione - Spazio insufficiente",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            )
                                        Return
                                    End If

                                    '---------------------------------------------
                                    ' OK -> aggiorno JSON
                                    '---------------------------------------------
                                    _modello.DivisioniJson =
                            UpdateDivOffsetInJson(_modello.DivisioniJson, targetToMove.TargetDivNodeId, deltaOffset)

                                    '=========================================
                                    ' 1) Salvo JSON DIV
                                    '=========================================
                                    SalvaDivisioniSuDb()

                                    '=========================================
                                    ' 2) CHIEDO REBUILD DOPO IL PAINT
                                    '    (Paint ricostruisce ctx + celle + div)
                                    '=========================================
                                    _pendingStagingRebuild = True

                                    '=========================================
                                    ' 3) REDRAW
                                    '=========================================
                                    _autoZoomDone = False
                                    picVistaInternaEsterna.Invalidate()
                                    Return



                                    Dim vistaNow As TipoVista =
                            If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)

                                    SyncAccLegacyFromJson(LatoTelaio.Top, vistaNow)
                                    SyncAccLegacyFromJson(LatoTelaio.Right, vistaNow)
                                    SyncAccLegacyFromJson(LatoTelaio.Bottom, vistaNow)
                                    SyncAccLegacyFromJson(LatoTelaio.Left, vistaNow)

                                    _autoZoomDone = False
                                    picVistaInternaEsterna.Invalidate()
                                End If

                            End If
                        End If
                    End Using

                    Return ' ✅ se era quota DIV, fine
                End If

            End If

            '================================================
            ' 0C) CLICK VETRO (priorità sopra CELLA)
            '================================================
            If e.Button = MouseButtons.Left Then

                Dim vetroCellIdx As Integer = -1

                If _ctxLast.VetroHits IsNot Nothing AndAlso _ctxLast.VetroHits.Count > 0 Then
                    For Each vh In _ctxLast.VetroHits
                        If vh Is Nothing Then Continue For
                        If vh.RectScreen.Contains(e.Location) Then
                            vetroCellIdx = vh.CellIndex
                            Exit For
                        End If
                    Next
                End If

                If vetroCellIdx >= 0 Then

                    Try
                        Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

                        Using f As New FrmDettaglioElemento(
                            isRootClick:=False,
                            latoSelezionato:=Nothing,
                            profiloIdLato:=0,
                            openAtScreenPoint:=ptScreen,
                            marchioId:=_modello.MarchioProfiloId,
                            sistemaId:=_modello.SistemaId,
                            connStr:=GetConnString(),
                            accPresenteId:=0
                        )
                            f.IsVetroClick = True
                            f.ClickedVetroCellIndex = vetroCellIdx
                            f.ClickedVetroModuleIndex = 0
                            f.ProfiloLeftCellaId = _modello.LeftProfiloId

                            ' Legge spessore vetro fisso dalla cella JSON
                            Try
                                Dim jsonFisso As String = If(_modello.CellsJson, "")
                                Dim itFisso As TS_SOFTWARE.CellsJsonV2.CellItem =
                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(jsonFisso, vetroCellIdx)
                                If itFisso IsNot Nothing AndAlso
                                   itFisso.Schema IsNot Nothing AndAlso
                                   itFisso.Schema.Modules IsNot Nothing AndAlso
                                   itFisso.Schema.Modules.Count > 0 Then
                                    Dim fillFisso = itFisso.Schema.Modules(0).Fill
                                    If fillFisso IsNot Nothing AndAlso fillFisso.VetroId > 0 Then
                                        f.VetroSpessoreMM = GetVetroSpessore(fillFisso.VetroId)
                                    End If
                                End If
                            Catch
                            End Try

                            If f.ShowDialog(Me) = DialogResult.OK Then

                                If f.RichiestaEliminaVetro Then
                                    '================================================
                                    ' RIMUOVI VETRO FISSO dalla cella
                                    '================================================
                                    Dim json As String = If(_modello.CellsJson, "")
                                    Dim it As TS_SOFTWARE.CellsJsonV2.CellItem =
                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(json, vetroCellIdx)

                                    If it IsNot Nothing AndAlso
                                       it.Schema IsNot Nothing AndAlso
                                       it.Schema.Modules IsNot Nothing AndAlso
                                       it.Schema.Modules.Count > 0 Then

                                        Dim modIdx As Integer = Math.Max(0, f.ClickedVetroModuleIndex)
                                        If modIdx < it.Schema.Modules.Count Then
                                            Dim mod0 As TS_SOFTWARE.CellsJsonV2.CellModule = it.Schema.Modules(modIdx)
                                            If mod0 IsNot Nothing Then
                                                If mod0.Fill Is Nothing Then
                                                    mod0.Fill = New TS_SOFTWARE.CellsJsonV2.ModuleFillSpec()
                                                End If
                                                mod0.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.NONE)
                                                mod0.Fill.VetroId = 0
                                            End If
                                        End If

                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeCell(it)
                                        _modello.CellsJson =
                                            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.UpsertCell(json, it)

                                        SalvaCellsJsonSuDb()
                                        RebuildAllStaging()

                                        _autoZoomDone = False
                                        picVistaInternaEsterna.Invalidate()
                                    End If

                                ElseIf f.SelectedFermaVetroId > 0 Then
                                    '================================================
                                    ' SALVA FERMAVETRO sul vetro fisso
                                    '================================================
                                    Dim json As String = If(_modello.CellsJson, "")
                                    Dim it As TS_SOFTWARE.CellsJsonV2.CellItem =
                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(json, vetroCellIdx)

                                    If it IsNot Nothing AndAlso
                                       it.Schema IsNot Nothing AndAlso
                                       it.Schema.Modules IsNot Nothing AndAlso
                                       it.Schema.Modules.Count > 0 Then

                                        Dim modIdx As Integer = Math.Max(0, f.ClickedVetroModuleIndex)
                                        If modIdx < it.Schema.Modules.Count Then
                                            Dim mod0 As TS_SOFTWARE.CellsJsonV2.CellModule = it.Schema.Modules(modIdx)
                                            If mod0 IsNot Nothing Then
                                                If mod0.Fill Is Nothing Then
                                                    mod0.Fill = New TS_SOFTWARE.CellsJsonV2.ModuleFillSpec()
                                                End If
                                                mod0.Fill.FermavetroId = f.SelectedFermaVetroId
                                            End If
                                        End If

                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeCell(it)
                                        _modello.CellsJson =
                                            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.UpsertCell(json, it)

                                        SalvaCellsJsonSuDb()
                                        RebuildAllStaging()

                                        _autoZoomDone = False
                                        picVistaInternaEsterna.Invalidate()
                                    End If

                                End If ' ElseIf SelectedFermaVetroId
                            End If ' ShowDialog
                        End Using

                    Catch ex As Exception
                        MessageBox.Show("Errore apertura FrmDettaglioElemento (VETRO): " & ex.Message,
                                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try

                    Return ' ✅ IMPORTANTISSIMO: non deve passare a cella/div/root
                End If

            End If
        End If

        '================================================
        ' 0C2) CLICK VETRO ANTA (solo se il modulo HA GIA' un vetro)
        ' - apre form con IsVetroClick=True + picEscludere
        ' - se no vetro: lascia passare a 0D per l'inserimento
        '================================================
        If e.Button = MouseButtons.Left Then

            Dim avCellIdx As Integer = -1
            Dim avModuleIdx As Integer = -1
            Dim avInnerIdx As Integer = 0

            If _ctxLast.AntaVetroHits IsNot Nothing AndAlso _ctxLast.AntaVetroHits.Count > 0 Then
                For Each av In _ctxLast.AntaVetroHits
                    If av Is Nothing Then Continue For
                    If av.RectScreen.Contains(e.Location) Then
                        avCellIdx = av.CellIndex
                        avModuleIdx = av.ModuleIndex
                        Exit For
                    End If
                Next
            End If

            '----------------------------------------------
            ' Verifica che il modulo abbia davvero un vetro
            ' nella InnerCell — altrimenti lascia passare a 0D
            '----------------------------------------------
            If avCellIdx >= 0 Then
                Dim hasGlass As Boolean = False
                Try
                    Dim chkJson As String = If(_modello.CellsJson, "")
                    Dim chkIt As TS_SOFTWARE.CellsJsonV2.CellItem =
                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(chkJson, avCellIdx)

                    If chkIt IsNot Nothing AndAlso
                       chkIt.Schema IsNot Nothing AndAlso
                       chkIt.Schema.Modules IsNot Nothing AndAlso
                       avModuleIdx < chkIt.Schema.Modules.Count Then

                        Dim chkMod = chkIt.Schema.Modules(avModuleIdx)
                        If chkMod IsNot Nothing AndAlso
                           chkMod.InnerCells IsNot Nothing Then
                            For Each ic In chkMod.InnerCells
                                If ic IsNot Nothing AndAlso
                                   ic.Fill IsNot Nothing AndAlso
                                   ic.Fill.Kind > 0 AndAlso
                                   ic.Fill.VetroId > 0 Then
                                    hasGlass = True
                                    avInnerIdx = ic.InnerCellIndex
                                    Exit For
                                End If
                            Next
                        End If
                    End If
                Catch
                End Try

                If Not hasGlass Then
                    avCellIdx = -1
                End If
            End If

            If avCellIdx >= 0 Then

                Try
                    Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

                    Using f As New FrmDettaglioElemento(
                        isRootClick:=False,
                        latoSelezionato:=Nothing,
                        profiloIdLato:=0,
                        openAtScreenPoint:=ptScreen,
                        marchioId:=_modello.MarchioProfiloId,
                        sistemaId:=_modello.SistemaId,
                        connStr:=GetConnString(),
                        accPresenteId:=0
                    )
                        f.IsVetroClick = True
                        f.ClickedVetroCellIndex = avCellIdx
                        f.ClickedVetroModuleIndex = avModuleIdx
                        f.ClickedVetroInnerCellIndex = avInnerIdx
                        f.ProfiloLeftCellaId = _modello.LeftProfiloId

                        ' Legge spessore vetro anta dalla InnerCell JSON
                        Try
                            Dim jsonAnta As String = If(_modello.CellsJson, "")
                            Dim itAnta As TS_SOFTWARE.CellsJsonV2.CellItem =
                                TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(jsonAnta, avCellIdx)
                            If itAnta IsNot Nothing AndAlso
                               itAnta.Schema IsNot Nothing AndAlso
                               itAnta.Schema.Modules IsNot Nothing AndAlso
                               avModuleIdx < itAnta.Schema.Modules.Count Then
                                Dim modAnta = itAnta.Schema.Modules(avModuleIdx)
                                If modAnta IsNot Nothing AndAlso
                                   modAnta.InnerCells IsNot Nothing AndAlso
                                   avInnerIdx < modAnta.InnerCells.Count Then
                                    Dim fillAnta = modAnta.InnerCells(avInnerIdx).Fill
                                    If fillAnta IsNot Nothing AndAlso fillAnta.VetroId > 0 Then
                                        f.VetroSpessoreMM = GetVetroSpessore(fillAnta.VetroId)
                                    End If
                                End If
                            End If
                        Catch
                        End Try

                        If f.ShowDialog(Me) = DialogResult.OK Then

                            If f.RichiestaEliminaVetro Then

                                Dim json As String = If(_modello.CellsJson, "")
                                Dim it As TS_SOFTWARE.CellsJsonV2.CellItem =
                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(json, avCellIdx)

                                If it IsNot Nothing AndAlso
                                   it.Schema IsNot Nothing AndAlso
                                   it.Schema.Modules IsNot Nothing AndAlso
                                   avModuleIdx < it.Schema.Modules.Count Then

                                    Dim mod0 As TS_SOFTWARE.CellsJsonV2.CellModule = it.Schema.Modules(avModuleIdx)

                                    If mod0 IsNot Nothing AndAlso
                                       mod0.InnerCells IsNot Nothing AndAlso
                                       avInnerIdx < mod0.InnerCells.Count Then

                                        If mod0.InnerCells(avInnerIdx).Fill Is Nothing Then
                                            mod0.InnerCells(avInnerIdx).Fill = New TS_SOFTWARE.CellsJsonV2.ModuleFillSpec()
                                        End If
                                        mod0.InnerCells(avInnerIdx).Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.NONE)
                                        mod0.InnerCells(avInnerIdx).Fill.VetroId = 0
                                    End If

                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeCell(it)
                                    _modello.CellsJson =
                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.UpsertCell(json, it)

                                    SalvaCellsJsonSuDb()
                                    RebuildAllStaging()

                                    _autoZoomDone = False
                                    picVistaInternaEsterna.Invalidate()
                                End If

                            ElseIf f.SelectedFermaVetroId > 0 Then
                                '================================================
                                ' SALVA FERMAVETRO sul vetro anta
                                '================================================
                                Dim json As String = If(_modello.CellsJson, "")
                                Dim it As TS_SOFTWARE.CellsJsonV2.CellItem =
                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(json, avCellIdx)

                                If it IsNot Nothing AndAlso
                                   it.Schema IsNot Nothing AndAlso
                                   it.Schema.Modules IsNot Nothing AndAlso
                                   avModuleIdx < it.Schema.Modules.Count Then

                                    Dim mod0 As TS_SOFTWARE.CellsJsonV2.CellModule = it.Schema.Modules(avModuleIdx)

                                    If mod0 IsNot Nothing AndAlso
                                       mod0.InnerCells IsNot Nothing AndAlso
                                       avInnerIdx < mod0.InnerCells.Count Then

                                        If mod0.InnerCells(avInnerIdx).Fill Is Nothing Then
                                            mod0.InnerCells(avInnerIdx).Fill = New TS_SOFTWARE.CellsJsonV2.ModuleFillSpec()
                                        End If
                                        mod0.InnerCells(avInnerIdx).Fill.FermavetroId = f.SelectedFermaVetroId
                                    End If

                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeCell(it)
                                    _modello.CellsJson =
                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.UpsertCell(json, it)

                                    SalvaCellsJsonSuDb()
                                    RebuildAllStaging()

                                    _autoZoomDone = False
                                    picVistaInternaEsterna.Invalidate()
                                End If

                            End If

                        End If
                    End Using

                Catch ex As Exception
                    Debug.WriteLine("[CLICK VETRO ANTA] " & ex.Message)
                End Try

                Return
            End If

        End If

        '================================================
        ' 0D) CLICK ANTA INNER / RETTANGOLO ANTA
        ' - apre FrmDettaglioElemento per scegliere il vetro
        ' - salva il vetro nella InnerCell corretta del modulo cliccato
        '================================================
        If e.Button = MouseButtons.Left Then

            Dim antaCellIdx As Integer = -1
            Dim antaModuleIdx As Integer = -1
            Dim antaInnerIdx As Integer = -1

            If _ctxLast.AntaInnerHits IsNot Nothing AndAlso _ctxLast.AntaInnerHits.Count > 0 Then
                For Each ah In _ctxLast.AntaInnerHits
                    If ah Is Nothing Then Continue For

                    If ah.RectScreen.Contains(e.Location) Then
                        antaCellIdx = ah.CellIndex
                        antaModuleIdx = ah.ModuleIndex
                        antaInnerIdx = ah.InnerCellIndex
                        Exit For
                    End If
                Next
            End If

            If antaCellIdx >= 0 Then

                Try
                    Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

                    Using f As New FrmDettaglioElemento(
                isRootClick:=False,
                latoSelezionato:=Nothing,
                profiloIdLato:=0,
                openAtScreenPoint:=ptScreen,
                marchioId:=_modello.MarchioProfiloId,
                sistemaId:=_modello.SistemaId,
                connStr:=GetConnString(),
                accPresenteId:=0
            )

                        f.IsCellClick = True
                        f.ClickedCellIndex = antaCellIdx
                        f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA
                        f.ProfiloLeftCellaId = _modello.LeftProfiloId

                        If f.ShowDialog(Me) = DialogResult.OK Then

                            Try
                                Dim vetroId As Integer = f.CellVetroId

                                If vetroId > 0 Then

                                    Dim json As String = If(_modello.CellsJson, "")

                                    Dim it As TS_SOFTWARE.CellsJsonV2.CellItem =
                                TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(json, antaCellIdx)

                                    If it IsNot Nothing AndAlso
                               it.Schema IsNot Nothing AndAlso
                               it.Schema.Modules IsNot Nothing AndAlso
                               it.Schema.Modules.Count > 0 Then

                                        If antaModuleIdx < 0 OrElse antaModuleIdx >= it.Schema.Modules.Count Then
                                            Return
                                        End If

                                        Dim mod0 As TS_SOFTWARE.CellsJsonV2.CellModule = it.Schema.Modules(antaModuleIdx)

                                        If mod0 IsNot Nothing Then

                                            If mod0.InnerCells Is Nothing Then
                                                mod0.InnerCells = New List(Of TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec)()
                                            End If

                                            If mod0.InnerCells.Count = 0 Then
                                                Dim inner As New TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec()
                                                inner.InnerCellIndex = 0
                                                inner.InnerCellId = mod0.ModuleId & "-ICELL-0000"
                                                inner.Enabled = True
                                                mod0.InnerCells.Add(inner)
                                            End If

                                            If antaInnerIdx < 0 Then antaInnerIdx = 0
                                            If antaInnerIdx >= mod0.InnerCells.Count Then Return

                                            If mod0.InnerCells(antaInnerIdx).Fill Is Nothing Then
                                                mod0.InnerCells(antaInnerIdx).Fill = New TS_SOFTWARE.CellsJsonV2.ModuleFillSpec()
                                            End If

                                            mod0.InnerCells(antaInnerIdx).Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO)
                                            mod0.InnerCells(antaInnerIdx).Fill.VetroId = vetroId

                                            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeCell(it)

                                            _modello.CellsJson =
                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.UpsertCell(
                                            If(_modello.CellsJson, ""),
                                            it
                                        )

                                            SalvaCellsJsonSuDb()
                                            RebuildAllStaging()
                                        End If
                                    End If
                                End If

                            Catch ex As Exception
                                MessageBox.Show("Errore salvataggio vetro anta: " & ex.Message,
                                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try

                            _autoZoomDone = False
                            picVistaInternaEsterna.Invalidate()
                        End If

                    End Using

                Catch ex As Exception
                    MessageBox.Show("Errore apertura FrmDettaglioElemento (ANTA): " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

                Return
            End If

        End If

        '------------------------------------------------
        ' SCREEN -> WORLD (coerente con Paint)
        ' NOTA: ScreenToWorld gestisce già il mirror in Vista Esterna
        '------------------------------------------------
        Dim ptWorld As PointF =
        ScreenToWorld(e.Location, _ctxLast.RectLimiteQuote, view, picVistaInternaEsterna.ClientSize)

        '------------------------------------------------
        ' WORLD LOGICO per CELLE/DIV/ROOT
        ' (qui ptWorld va benissimo, perché è già coerente col mirror)
        '------------------------------------------------
        Dim ptWorldLogic As PointF = ptWorld

        '================================================
        ' 1) HIT TEST DIVISIONI (MONTANTE/TRAVERSO)
        '================================================
        Dim hitDivIndex As Integer = HitTestDivNodeIndex(_ctxLast, view, ptWorldLogic)

        If hitDivIndex >= 0 AndAlso _ctxLast.DivNodes IsNot Nothing AndAlso hitDivIndex < _ctxLast.DivNodes.Count Then

            Dim divNode = _ctxLast.DivNodes(hitDivIndex)
            _selectedDivNodeIndex = hitDivIndex

            Try
                Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

                Using f As New FrmDettaglioElemento(
                isRootClick:=False,
                latoSelezionato:=Nothing,
                profiloIdLato:=0,
                openAtScreenPoint:=ptScreen,
                marchioId:=_modello.MarchioProfiloId,
                sistemaId:=_modello.SistemaId,
                connStr:=GetConnString(),
                accPresenteId:=0
            )

                    '========================================================
                    ' PASSO ID DIVISIONE CLICCATA ALLA FORM
                    '========================================================
                    f.ClickedDivNodeId = divNode.NodeId

                    If f.ShowDialog(Me) = DialogResult.OK Then

                        '========================================================
                        ' ELIMINA DIVISIONE
                        '========================================================
                        If f.RichiestaEliminaDiv AndAlso f.EliminaDivNodeId > 0 Then

                            Dim jsonPrima As String = If(_modello.DivisioniJson, "")

                            '----------------------------------------------------
                            ' (A) Se sto eliminando il "padre di tutti" => azzero tutto
                            '----------------------------------------------------
                            If IsRootDivisionNode(jsonPrima, f.EliminaDivNodeId) Then

                                _modello.DivisioniJson = ""          ' ✅ ROOT = svuota
                                SalvaDivisioniSuDb()

                                ' ✅ rebuild DOPO Paint (così ctx/celle sono aggiornati)
                                _pendingStagingRebuild = True

                                _autoZoomDone = False
                                picVistaInternaEsterna.Invalidate()
                                Return
                            End If

                            '----------------------------------------------------
                            ' (B) Altrimenti: elimina SOLO il nodo cliccato (safe)
                            '----------------------------------------------------
                            Dim removedCount As Integer = 0
                            Dim jsonDopo As String =
        TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.RemoveNodeAndChildren(
            existingJson:=jsonPrima,
            nodeIdToRemove:=f.EliminaDivNodeId,
            removedCount:=removedCount
        )



                            _modello.DivisioniJson = jsonDopo
                            SalvaDivisioniSuDb()

                            ' ✅ rebuild DOPO Paint (coerente con la tua logica)
                            _pendingStagingRebuild = True

                            _autoZoomDone = False
                            picVistaInternaEsterna.Invalidate()
                            Return
                        End If

                        ' (in futuro: modifica quota/ratio ecc -> qui)

                    End If

                End Using

            Catch ex As Exception
                MessageBox.Show("Errore apertura FrmDettaglioElemento (DIV): " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            picVistaInternaEsterna.Invalidate()
            Return
        End If

        '================================================
        ' 2) HIT TEST CELLA (leaf)
        ' - ✅ ORA: quando clicco una CELLA posso:
        '   A) scegliere contenuto cella (Anta/Vetro/Pannello)
        '   B) oppure inserire Montante/Traverso sulla cella selezionata
        '================================================
        If e.Button = MouseButtons.Left Then

            Dim cellIdxClick As Integer = HitTestCellIndexFromTree(ptWorldLogic)

            If cellIdxClick >= 0 Then

                '========================================================
                ' BLOCCO CLICK ROOT SE LA CELLA CONTIENE GIA' UNA ANTA
                '========================================================
                Dim bloccaClickRootPerAnta As Boolean = False

                Try
                    Dim itV2Check As TS_SOFTWARE.CellsJsonV2.CellItem =
                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(If(_modello.CellsJson, ""), cellIdxClick)

                    If itV2Check IsNot Nothing AndAlso
                       itV2Check.Schema IsNot Nothing AndAlso
                       itV2Check.Schema.Modules IsNot Nothing AndAlso
                       itV2Check.Schema.Modules.Count > 0 Then

                        Dim m0 As TS_SOFTWARE.CellsJsonV2.CellModule = itV2Check.Schema.Modules(0)

                        If m0 IsNot Nothing AndAlso
                           m0.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA) Then

                            bloccaClickRootPerAnta = True
                        End If
                    End If

                Catch
                    bloccaClickRootPerAnta = False
                End Try

                If bloccaClickRootPerAnta Then
                    Return
                End If

                ' selezione persistente
                _selectedCellIndex = cellIdxClick
                picVistaInternaEsterna.Invalidate()

                '========================================================
                ' CALCOLO RETTANGOLO CELLA TARGET (INTERNO + ESTERNO) in WORLD/MM
                '========================================================
                Dim rectInt As RectangleF = RectangleF.Empty
                Dim rectEst As RectangleF = RectangleF.Empty

                Try
                    Dim leaves = _cellsTree.GetLeafCells()
                    If leaves Is Nothing OrElse leaves.Count = 0 Then Return
                    If cellIdxClick < 0 OrElse cellIdxClick >= leaves.Count Then Return

                    Dim leaf = leaves(cellIdxClick)

                    ' Rettangolo INTERNO
                    rectInt = leaf.RectMM

                    ' Rettangolo ESTERNO: proiezione coerente con RectRootEsterno
                    If _ctxLast.RectRootInterno.Width > 0 AndAlso _ctxLast.RectRootInterno.Height > 0 AndAlso
                       _ctxLast.RectRootEsterno.Width > 0 AndAlso _ctxLast.RectRootEsterno.Height > 0 Then

                        Dim nx As Single = (rectInt.X - _ctxLast.RectRootInterno.X) / _ctxLast.RectRootInterno.Width
                        Dim ny As Single = (rectInt.Y - _ctxLast.RectRootInterno.Y) / _ctxLast.RectRootInterno.Height
                        Dim nw As Single = rectInt.Width / _ctxLast.RectRootInterno.Width
                        Dim nh As Single = rectInt.Height / _ctxLast.RectRootInterno.Height

                        rectEst = New RectangleF(
                            _ctxLast.RectRootEsterno.X + nx * _ctxLast.RectRootEsterno.Width,
                            _ctxLast.RectRootEsterno.Y + ny * _ctxLast.RectRootEsterno.Height,
                            nw * _ctxLast.RectRootEsterno.Width,
                            nh * _ctxLast.RectRootEsterno.Height
                        )
                    Else
                        rectEst = rectInt ' fallback
                    End If

                Catch
                    rectInt = RectangleF.Empty
                    rectEst = RectangleF.Empty
                End Try

                '---------------------------------------------------------
                ' apro dettaglio CELLA/ROOT vicino al mouse
                '   ✅ isRootClick:=True  -> mostra picSplitMontante/Traverso
                '   ✅ IsCellClick:=True  -> mostra PicAnta/PicVetro/PicPanello
                '---------------------------------------------------------
                Try
                    Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

                    Using f As New FrmDettaglioElemento(
                        isRootClick:=True,
                        latoSelezionato:=Nothing,
                        profiloIdLato:=0,
                        openAtScreenPoint:=ptScreen,
                        marchioId:=_modello.MarchioProfiloId,
                        sistemaId:=_modello.SistemaId,
                        connStr:=GetConnString(),
                        accPresenteId:=0
                    )



                        ' ✅ modalità CELLA
                        f.IsCellClick = True
                        f.ClickedCellIndex = cellIdxClick

                        '========================================================
                        ' STEP 2: passo alla form il profilo LEFT da usare per regola vetro
                        '========================================================
                        Dim profiloLeftRuleId As Integer

                        ' Per ora: SEMPRE left del telaio (regola temporanea)
                        ' (poi quando avrai i profili anta, qui cambiamo)
                        profiloLeftRuleId = _modello.LeftProfiloId

                        f.ProfiloLeftCellaId = profiloLeftRuleId

                        ' ✅ passo cella target (serve per check spazio divisioni)
                        f.CellaTargetInternoMM = rectInt
                        f.CellaTargetEsternoMM = rectEst

                        '========================================================
                        ' CELLS JSON V2
                        ' - leggo la cella V2
                        ' - se non esiste, la creo SOLO IN MEMORIA
                        ' - NON salvo nulla prima della scelta utente
                        '========================================================
                        Dim itV2 As TS_SOFTWARE.CellsJsonV2.CellItem =
    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(If(_modello.CellsJson, ""), cellIdxClick)

                        If itV2 Is Nothing Then
                            itV2 = New TS_SOFTWARE.CellsJsonV2.CellItem()
                            itV2.CellIndex = cellIdxClick
                            itV2.CellGuid = "CELL-" & cellIdxClick.ToString("0000")
                            itV2.Kind = CInt(TS_SOFTWARE.CellsJsonV2.CellKindV2.NONE)
                            itV2.Enabled = True
                            itV2.Meta = New TS_SOFTWARE.CellsJsonV2.CellMeta()
                            itV2.Schema = New TS_SOFTWARE.CellsJsonV2.CellSchema()
                            itV2.Schema.SchemaType = CInt(TS_SOFTWARE.CellsJsonV2.SchemaTypeV2.NONE)
                            itV2.Schema.LayoutMode = CInt(TS_SOFTWARE.CellsJsonV2.LayoutModeV2.VERTICAL_SPLIT)
                            itV2.Schema.ModuleCount = 0
                            itV2.Schema.EqualSize = True
                            itV2.Schema.Modules = New List(Of TS_SOFTWARE.CellsJsonV2.CellModule)()
                        End If

                        '========================================================
                        ' PRESELEZIONE FORM DA JSON V2
                        '========================================================
                        Dim modulo0 As TS_SOFTWARE.CellsJsonV2.CellModule = Nothing

                        If itV2.Schema IsNot Nothing AndAlso
   itV2.Schema.Modules IsNot Nothing AndAlso
   itV2.Schema.Modules.Count > 0 Then
                            modulo0 = itV2.Schema.Modules(0)
                        End If

                        Dim isCellaAnta As Boolean =
    (itV2 IsNot Nothing AndAlso
     itV2.Kind = CInt(TS_SOFTWARE.CellsJsonV2.CellKindV2.SCHEMA) AndAlso
     modulo0 IsNot Nothing AndAlso
     modulo0.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA))

                        '========================================================
                        ' MAPPING V2 -> FORM ATTUALE
                        ' REGOLA:
                        ' - la cella V2 è sempre uno SCHEMA
                        ' - il tipo reale lo decide il primo modulo
                        '========================================================
                        f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.SCHEMA
                        f.CellFillKind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.NONE
                        f.CellVetroId = 0
                        f.CellPannelloId = 0
                        f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE
                        f.CellManoDestra = False
                        f.CellNumeroAnte = 1

                        '========================================================
                        ' TIPO ELEMENTO CELLA
                        '========================================================
                        f.CellTipoElemento = If(itV2.ElementType, "").Trim()
                        If String.IsNullOrWhiteSpace(f.CellTipoElemento) Then
                            f.CellTipoElemento = "FINESTRA"
                        End If

                        If modulo0 IsNot Nothing Then

                            '----------------------------------------
                            ' TIPO CELLA in base al ruolo del modulo
                            '----------------------------------------
                            Select Case modulo0.Role
                                Case CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA)
                                    f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA

                                Case CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.FISSO)
                                    f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.FISSO

                                Case CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.PANNELLO)
                                    f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.PANNELLO

                                Case Else
                                    f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.SCHEMA
                            End Select

                            '----------------------------------------
                            ' FILL modulo
                            '----------------------------------------
                            If modulo0.Fill IsNot Nothing Then
                                Select Case modulo0.Fill.Kind
                                    Case CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO)
                                        f.CellFillKind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.VETRO

                                    Case CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.PANNELLO_CIECO)
                                        f.CellFillKind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.PANNELLO_CIECO

                                    Case Else
                                        f.CellFillKind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.NONE
                                End Select

                                f.CellVetroId = modulo0.Fill.VetroId
                                f.CellPannelloId = modulo0.Fill.PannelloId
                            End If

                            '----------------------------------------
                            ' APERTURA
                            ' solo se il modulo è ANTA
                            '----------------------------------------
                            If f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA Then

                                If modulo0.Opening IsNot Nothing Then
                                    Select Case modulo0.Opening.Type
                                        Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.BATTENTE)
                                            f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE

                                        Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.DK)
                                            f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.DK

                                        Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.VASISTAS)
                                            f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.VASISTAS

                                        Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.SCORREVOLE)
                                            f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.SCORREVOLE

                                        Case Else
                                            f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE
                                    End Select

                                    f.CellManoDestra = modulo0.Opening.ManoDestra
                                End If

                                If itV2.Schema IsNot Nothing AndAlso itV2.Schema.ModuleCount > 0 Then
                                    f.CellNumeroAnte = itV2.Schema.ModuleCount
                                ElseIf itV2.Schema IsNot Nothing AndAlso itV2.Schema.Modules IsNot Nothing Then
                                    f.CellNumeroAnte = Math.Max(1, itV2.Schema.Modules.Count)
                                Else
                                    f.CellNumeroAnte = 1
                                End If

                            Else
                                ' Fisso / Pannello = sempre 1 modulo
                                f.CellNumeroAnte = 1
                                f.CellManoDestra = False
                            End If

                        Else
                            ' Nessun modulo: cella vuota
                            f.CellKind = TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.SCHEMA
                            f.CellFillKind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.NONE
                            f.CellVetroId = 0
                            f.CellPannelloId = 0
                            f.CellApertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE
                            f.CellManoDestra = False
                            f.CellNumeroAnte = 1
                        End If

                        If f.ShowDialog(Me) = DialogResult.OK Then
                            '========================================================
                            ' (A) Se ha scelto MONTANTE/TRAVERSO -> inserisco DIV sulla CELLA
                            '========================================================
                            If f.RootDivisioneRichiesta <> FrmDettaglioElemento.TipoDivisioneRichiesta.Nessuna AndAlso
       f.DivisioneProfiloId > 0 Then

                                Dim tipo As FrmDettaglioElemento.TipoDivisioneRichiesta = f.RootDivisioneRichiesta
                                Dim profId As Integer = f.DivisioneProfiloId

                                '-----------------------------------
                                ' Recupero la cella target
                                '-----------------------------------
                                Dim leaves = _cellsTree.GetLeafCells()
                                If leaves Is Nothing OrElse cellIdxClick < 0 OrElse cellIdxClick >= leaves.Count Then
                                    MessageBox.Show("Cella non valida.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    Return
                                End If

                                Dim cellLeaf = leaves(cellIdxClick)

                                '-----------------------------------
                                ' Calcolo lunghezza reale basata sulla cella
                                ' Traverso = larghezza, Montante = altezza
                                '-----------------------------------
                                Dim lunghezzaMM As Integer
                                If tipo = FrmDettaglioElemento.TipoDivisioneRichiesta.Traverso Then
                                    lunghezzaMM = CInt(Math.Round(cellLeaf.RectMM.Width))
                                Else
                                    lunghezzaMM = CInt(Math.Round(cellLeaf.RectMM.Height))
                                End If

                                '-----------------------------------
                                ' Tipo JSON
                                '-----------------------------------
                                Dim tJson As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType =
            If(tipo = FrmDettaglioElemento.TipoDivisioneRichiesta.Traverso,
               TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.TRAVERSO,
               TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

                                '-----------------------------------
                                ' A/B dal DB (A=Esterno, B=Interno)
                                '-----------------------------------
                                Dim repo As New ProfiliRepository(GetConnString())
                                Dim mis As ProfiloMisure = repo.GetMisure(profId)

                                Dim aMM As Integer = 0
                                Dim bMM As Integer = 0

                                If mis IsNot Nothing Then
                                    aMM = CInt(Math.Round(mis.SpessoreEsternoMM))
                                    bMM = CInt(Math.Round(mis.SpessoreInternoMM))
                                Else
                                    bMM = CInt(Math.Round(f.DivisioneB_Interna))
                                    aMM = bMM
                                End If

                                '-----------------------------------
                                ' Pre-check spazio prima di modificare JSON
                                '-----------------------------------
                                Dim reason As String = ""
                                If Not CanInsertDivisionBothRoots(_ctxLast, tJson, 0.5F, aMM, bMM, cellIdxClick, reason) Then
                                    MessageBox.Show(
                "NON posso inserire la divisione." & vbCrLf & reason,
                "Spazio insufficiente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
                                    Return
                                End If

                                '-----------------------------------
                                ' Append JSON corretto
                                '-----------------------------------
                                _modello.DivisioniJson =
            TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.AppendNode(
                existingJson:=If(_modello.DivisioniJson, ""),
                seqCounter:=_modello.DivSeqCounter,
                t:=tJson,
                ratio:=0.5,
                aMM:=aMM,
                bMM:=bMM,
                profiloId:=profId,
                codiceManuale:="",
                defaultAngolo:=90,
                cellIndex:=cellIdxClick,
                lenMM:=lunghezzaMM
            )

                                SalvaDivisioniSuDb()

                                _pendingStagingRebuild = True

                                _autoZoomDone = False
                                picVistaInternaEsterna.Invalidate()
                                Return
                            End If

                            '========================================================
                            ' (B) SALVO CONTENUTO CELLA SU JSON V2
                            ' REGOLA:
                            ' - la cella salva SEMPRE uno SCHEMA
                            ' - poi dentro lo schema salvo 1 o più moduli:
                            '   * FISSO
                            '   * ANTA
                            '   * PANNELLO
                            '========================================================
                            If itV2 Is Nothing Then
                                itV2 = New TS_SOFTWARE.CellsJsonV2.CellItem()
                                itV2.CellIndex = cellIdxClick
                                itV2.CellGuid = "CELL-" & cellIdxClick.ToString("0000")
                                itV2.Enabled = True
                                itV2.Meta = New TS_SOFTWARE.CellsJsonV2.CellMeta()
                                itV2.Schema = New TS_SOFTWARE.CellsJsonV2.CellSchema()
                                itV2.Schema.Modules = New List(Of TS_SOFTWARE.CellsJsonV2.CellModule)()
                            End If

                            If itV2.Meta Is Nothing Then itV2.Meta = New TS_SOFTWARE.CellsJsonV2.CellMeta()
                            If itV2.Schema Is Nothing Then itV2.Schema = New TS_SOFTWARE.CellsJsonV2.CellSchema()
                            If itV2.Schema.Modules Is Nothing Then itV2.Schema.Modules = New List(Of TS_SOFTWARE.CellsJsonV2.CellModule)()

                            '====================================================
                            ' TIPO ELEMENTO CELLA
                            '====================================================
                            itV2.ElementType = If(f.CellTipoElemento, "").Trim()

                            itV2.Kind = CInt(TS_SOFTWARE.CellsJsonV2.CellKindV2.SCHEMA)
                            itV2.Enabled = True
                            itV2.Schema.LayoutMode = CInt(TS_SOFTWARE.CellsJsonV2.LayoutModeV2.VERTICAL_SPLIT)
                            itV2.Schema.EqualSize = True
                            itV2.Schema.Modules.Clear()

                            Select Case f.CellKind

                                                         '====================================================
                            ' ANTA
                            '====================================================
                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.ANTA

                                    itV2.Schema.SchemaType = CInt(TS_SOFTWARE.CellsJsonV2.SchemaTypeV2.ANTE)

                                    Dim nAnte As Integer = Math.Max(1, f.CellNumeroAnte)
                                    Dim primariaDestra As Boolean = f.CellAntaPrincipaleDestra

                                    For k As Integer = 0 To nAnte - 1

                                        Dim m As TS_SOFTWARE.CellsJsonV2.CellModule =
                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.CreateDefaultModule(k)

                                        m.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA)
                                        m.Enabled = True

                                        '---------------------------------------------
                                        ' PRIMARIA / SECONDARIA
                                        '---------------------------------------------
                                        If nAnte = 1 Then

                                            m.IsPrimary = True
                                            m.IsSecondary = False

                                        ElseIf nAnte = 2 Then

                                            If primariaDestra Then
                                                m.IsPrimary = (k = 1)
                                                m.IsSecondary = (k = 0)
                                            Else
                                                m.IsPrimary = (k = 0)
                                                m.IsSecondary = (k = 1)
                                            End If

                                        Else
                                            m.IsPrimary = (k = 0)
                                            m.IsSecondary = (k > 0)
                                        End If

                                        '---------------------------------------------
                                        ' Split modulo
                                        '---------------------------------------------
                                        m.Split.SizeMode = CInt(TS_SOFTWARE.CellsJsonV2.SizeModeV2.RATIO)
                                        m.Split.Ratio = 1.0R / CDbl(nAnte)

                                        '---------------------------------------------
                                        ' Profilo anta
                                        '---------------------------------------------
                                        m.Profiles.Anta.Enabled = True
                                        m.Profiles.Anta.ProfiloId = _modello.AntaProfiloId
                                        m.Profiles.Anta.ProfileRole = CInt(TS_SOFTWARE.CellsJsonV2.ProfileRoleV2.ANTA)
                                        m.Profiles.Anta.MeasureMode = CInt(TS_SOFTWARE.CellsJsonV2.MeasureModeV2.AUTO_DB)
                                        m.Profiles.Anta.SourceTable = "ProfiliTecnici_Misure"

                                        '---------------------------------------------
                                        ' Tipo apertura
                                        ' REGOLA:
                                        ' - primaria = apertura scelta utente
                                        ' - secondaria (con scambio battuta) = sempre BATTENTE
                                        '---------------------------------------------
                                        If m.IsSecondary Then

                                            ' secondaria sempre battente
                                            m.Opening.Type = CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.BATTENTE)

                                        Else

                                            ' primaria usa apertura scelta utente
                                            Select Case f.CellApertura

                                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.BATTENTE
                                                    m.Opening.Type = CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.BATTENTE)

                                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.DK
                                                    m.Opening.Type = CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.DK)

                                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.VASISTAS
                                                    m.Opening.Type = CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.VASISTAS)

                                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.SCORREVOLE
                                                    m.Opening.Type = CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.SCORREVOLE)

                                                Case Else
                                                    m.Opening.Type = CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.BATTENTE)

                                            End Select

                                        End If

                                        '---------------------------------------------
                                        ' Mano / cerniere / lato maniglia
                                        ' REGOLA:
                                        ' - 1 anta: prende la mano scelta utente
                                        ' - 2 ante: modulo sinistro = ManoDestra False
                                        '           modulo destro   = ManoDestra True
                                        ' - oltre 2 ante: per ora lascio logica semplice
                                        '---------------------------------------------
                                        If nAnte = 1 Then

                                            m.Opening.ManoDestra = f.CellManoDestra

                                        ElseIf nAnte = 2 Then

                                            If k = 0 Then
                                                ' modulo sinistro
                                                m.Opening.ManoDestra = False
                                            Else
                                                ' modulo destro
                                                m.Opening.ManoDestra = True
                                            End If

                                        Else
                                            m.Opening.ManoDestra = (k > 0)
                                        End If

                                        If m.Opening.ManoDestra Then
                                            m.Opening.HingeSide = CInt(TS_SOFTWARE.CellsJsonV2.HingeSideV2.RIGHT)
                                            m.Opening.HandleSide = CInt(TS_SOFTWARE.CellsJsonV2.HandleSideV2.LEFT)
                                        Else
                                            m.Opening.HingeSide = CInt(TS_SOFTWARE.CellsJsonV2.HingeSideV2.LEFT)
                                            m.Opening.HandleSide = CInt(TS_SOFTWARE.CellsJsonV2.HandleSideV2.RIGHT)
                                        End If

                                        m.Opening.OpeningDirection = CInt(TS_SOFTWARE.CellsJsonV2.OpeningDirectionV2.INTERNAL)
                                        m.Opening.OpeningInside = True
                                        '---------------------------------------------
                                        ' HARDWARE / MANIGLIA
                                        ' - maniglia solo sulla primaria
                                        '---------------------------------------------
                                        m.Hardware.FerramentaMarchioId = f.CellFerramentaMarchioId
                                        m.Hardware.FerramentaModelloId = f.CellFerramentaModelloId
                                        m.Hardware.SchemaFerramentaId = f.CellSchemaFerramentaId

                                        If m.IsPrimary Then
                                            m.Hardware.HandleId = f.CellHandleId
                                            m.Hardware.HandleColorId = f.CellHandleColorId
                                        Else
                                            m.Hardware.HandleId = 0
                                            m.Hardware.HandleColorId = 0
                                        End If

                                        If m.Hardware.HandleHeightMM <= 0 Then
                                            m.Hardware.HandleHeightMM = 0
                                        End If

                                        '---------------------------------------------
                                        ' Fill modulo
                                        '---------------------------------------------
                                        Select Case f.CellFillKind
                                            Case TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.VETRO
                                                m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO)

                                            Case TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.PANNELLO_CIECO
                                                m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.PANNELLO_CIECO)

                                            Case Else
                                                m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.NONE)
                                        End Select

                                        m.Fill.VetroId = f.CellVetroId
                                        m.Fill.PannelloId = f.CellPannelloId

                                        '---------------------------------------------
                                        ' Scambio battuta
                                        ' - solo sulla secondaria
                                        '---------------------------------------------
                                        m.Features.HasScambioBattuta = False
                                        m.Profiles.ScambioBattuta.Enabled = False
                                        m.Profiles.ScambioBattuta.ProfiloId = 0

                                        If nAnte = 2 AndAlso m.IsSecondary Then
                                            m.Features.HasScambioBattuta = True
                                            m.Profiles.ScambioBattuta.Enabled = True
                                            m.Profiles.ScambioBattuta.ProfiloId = f.CellProfiloScambioBattutaId
                                            m.Profiles.ScambioBattuta.ProfileRole = CInt(TS_SOFTWARE.CellsJsonV2.ProfileRoleV2.SCAMBIO_BATTUTA)
                                            m.Profiles.ScambioBattuta.MeasureMode = CInt(TS_SOFTWARE.CellsJsonV2.MeasureModeV2.AUTO_DB)
                                            m.Profiles.ScambioBattuta.SourceTable = "ProfiliTecnici_Misure"
                                        End If

                                        '---------------------------------------------
                                        ' CELLA INTERNA DELL'ANTA
                                        ' - per ora 1 sola inner cell per ogni modulo
                                        '---------------------------------------------
                                        If m.InnerCells Is Nothing Then
                                            m.InnerCells = New List(Of TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec)()
                                        End If

                                        m.InnerCells.Clear()

                                        Dim inner As New TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec()
                                        inner.InnerCellIndex = 0
                                        inner.InnerCellId = m.ModuleId & "-ICELL-0000"
                                        inner.Enabled = True

                                        ' per ora il fill interno segue il fill del modulo
                                        inner.Fill.Kind = m.Fill.Kind
                                        inner.Fill.VetroId = m.Fill.VetroId
                                        inner.Fill.FermavetroId = m.Fill.FermavetroId
                                        inner.Fill.GuarnizioneId = m.Fill.GuarnizioneId
                                        inner.Fill.PannelloId = m.Fill.PannelloId
                                        inner.Fill.SpessorePannelloMM = m.Fill.SpessorePannelloMM
                                        inner.Fill.HasFermavetro = m.Fill.HasFermavetro

                                        '---------------------------------------------
                                        ' Snapshot iniziale inner cell
                                        ' - per ora uguale al modulo
                                        '---------------------------------------------
                                        inner.Snapshot.ModuleWidthMM = m.Snapshot.ModuleWidthMM
                                        inner.Snapshot.ModuleHeightMM = m.Snapshot.ModuleHeightMM
                                        inner.Snapshot.AntaWidthMM = m.Snapshot.AntaWidthMM
                                        inner.Snapshot.AntaHeightMM = m.Snapshot.AntaHeightMM
                                        inner.Snapshot.LightWidthMM = m.Snapshot.LightWidthMM
                                        inner.Snapshot.LightHeightMM = m.Snapshot.LightHeightMM
                                        inner.Snapshot.GlassWidthMM = m.Snapshot.GlassWidthMM
                                        inner.Snapshot.GlassHeightMM = m.Snapshot.GlassHeightMM

                                        m.InnerCells.Add(inner)

                                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeModule(m)
                                        itV2.Schema.Modules.Add(m)

                                    Next
                            '====================================================
                            ' FISSO / VETRO NEL TELAIO
                            '====================================================
                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.FISSO

                                    itV2.Schema.SchemaType = CInt(TS_SOFTWARE.CellsJsonV2.SchemaTypeV2.ANTE)

                                    Dim m As TS_SOFTWARE.CellsJsonV2.CellModule =
                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.CreateDefaultModule(0)

                                    m.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.FISSO)
                                    m.Enabled = True
                                    m.IsPrimary = True
                                    m.IsSecondary = False
                                    m.Split.SizeMode = CInt(TS_SOFTWARE.CellsJsonV2.SizeModeV2.RATIO)
                                    m.Split.Ratio = 1.0R

                                    Select Case f.CellFillKind
                                        Case TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.VETRO
                                            m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO)

                                        Case TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.PANNELLO_CIECO
                                            m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.PANNELLO_CIECO)

                                        Case Else
                                            m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.NONE)
                                    End Select

                                    m.Fill.VetroId = f.CellVetroId
                                    m.Fill.PannelloId = f.CellPannelloId

                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeModule(m)
                                    itV2.Schema.Modules.Add(m)

                            '====================================================
                            ' PANNELLO NEL TELAIO
                            '====================================================
                                Case TS_SOFTWARE.CellsJson.JsonCellsContent.CellKind.PANNELLO

                                    itV2.Schema.SchemaType = CInt(TS_SOFTWARE.CellsJsonV2.SchemaTypeV2.ANTE)

                                    Dim m As TS_SOFTWARE.CellsJsonV2.CellModule =
                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.CreateDefaultModule(0)

                                    m.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.PANNELLO)
                                    m.Enabled = True
                                    m.IsPrimary = True
                                    m.IsSecondary = False
                                    m.Split.SizeMode = CInt(TS_SOFTWARE.CellsJsonV2.SizeModeV2.RATIO)
                                    m.Split.Ratio = 1.0R
                                    m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.PANNELLO_CIECO)
                                    m.Fill.PannelloId = f.CellPannelloId

                                    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeModule(m)
                                    itV2.Schema.Modules.Add(m)

                                    '====================================================
                                    ' RESET / CELLA VUOTA
                                    '====================================================
                                Case Else

                                    itV2.Schema.SchemaType = CInt(TS_SOFTWARE.CellsJsonV2.SchemaTypeV2.NONE)
                                    itV2.Schema.Modules.Clear()

                            End Select

                            itV2.Schema.ModuleCount = itV2.Schema.Modules.Count

                            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.NormalizeCell(itV2)

                            _modello.CellsJson =
    TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.UpsertCell(
        If(_modello.CellsJson, ""),
        itV2
    )

                            SalvaCellsJsonSuDb()
                            RebuildAllStaging()

                            _autoZoomDone = False
                            picVistaInternaEsterna.Invalidate()
                            Return
                        End If

                    End Using

                Catch ex As Exception
                    MessageBox.Show("Errore apertura FrmDettaglioElemento (CELLA): " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

                Return

            Else
                _selectedCellIndex = -1
            End If

        End If

        '================================================
        ' 3) HIT TEST ACC (area generale per lato)
        '   ✅ FIX: usa ptWorld (già corretto in esterna)
        '================================================
        Dim hitAcc As LatoTelaio? = Nothing

        If _ctxLast.PathAccTop IsNot Nothing AndAlso _ctxLast.PathAccTop.PointCount > 0 AndAlso _ctxLast.PathAccTop.IsVisible(ptWorld) Then
            hitAcc = LatoTelaio.Top
        ElseIf _ctxLast.PathAccRight IsNot Nothing AndAlso _ctxLast.PathAccRight.PointCount > 0 AndAlso _ctxLast.PathAccRight.IsVisible(ptWorld) Then
            hitAcc = LatoTelaio.Right
        ElseIf _ctxLast.PathAccBottom IsNot Nothing AndAlso _ctxLast.PathAccBottom.PointCount > 0 AndAlso _ctxLast.PathAccBottom.IsVisible(ptWorld) Then
            hitAcc = LatoTelaio.Bottom
        ElseIf _ctxLast.PathAccLeft IsNot Nothing AndAlso _ctxLast.PathAccLeft.PointCount > 0 AndAlso _ctxLast.PathAccLeft.IsVisible(ptWorld) Then
            hitAcc = LatoTelaio.Left
        End If

        '================================================
        ' 4) HIT TEST LATI (solo se non ho preso ACC)
        '================================================
        Dim hitSide As LatoTelaio? = Nothing

        If Not hitAcc.HasValue Then

            If view.Vista = TipoVista.Interna Then
                If _ctxLast.PathSideTop IsNot Nothing AndAlso _ctxLast.PathSideTop.PointCount > 0 AndAlso _ctxLast.PathSideTop.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Top
                ElseIf _ctxLast.PathSideRight IsNot Nothing AndAlso _ctxLast.PathSideRight.PointCount > 0 AndAlso _ctxLast.PathSideRight.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Right
                ElseIf _ctxLast.PathSideBottom IsNot Nothing AndAlso _ctxLast.PathSideBottom.PointCount > 0 AndAlso _ctxLast.PathSideBottom.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Bottom
                ElseIf _ctxLast.PathSideLeft IsNot Nothing AndAlso _ctxLast.PathSideLeft.PointCount > 0 AndAlso _ctxLast.PathSideLeft.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Left
                End If
            Else
                If _ctxLast.PathSideTopEsterno IsNot Nothing AndAlso _ctxLast.PathSideTopEsterno.PointCount > 0 AndAlso _ctxLast.PathSideTopEsterno.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Top
                ElseIf _ctxLast.PathSideRightEsterno IsNot Nothing AndAlso _ctxLast.PathSideRightEsterno.PointCount > 0 AndAlso _ctxLast.PathSideRightEsterno.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Right
                ElseIf _ctxLast.PathSideBottomEsterno IsNot Nothing AndAlso _ctxLast.PathSideBottomEsterno.PointCount > 0 AndAlso _ctxLast.PathSideBottomEsterno.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Bottom
                ElseIf _ctxLast.PathSideLeftEsterno IsNot Nothing AndAlso _ctxLast.PathSideLeftEsterno.PointCount > 0 AndAlso _ctxLast.PathSideLeftEsterno.IsVisible(ptWorld) Then
                    hitSide = LatoTelaio.Left
                End If
            End If

        End If

        '================================================
        ' 5) ROOT (solo se NON ho preso ACC/LATO)
        '================================================
        Dim hitRoot As Boolean = False

        If Not hitAcc.HasValue AndAlso Not hitSide.HasValue Then

            Dim rRoot As RectangleF =
            If(view.Vista = TipoVista.Interna, _ctxLast.RectRootInterno, _ctxLast.RectRootEsterno)

            If rRoot.Width > 0 AndAlso rRoot.Height > 0 Then
                hitRoot = rRoot.Contains(ptWorldLogic)
            End If

            If Not hitRoot Then Return
        End If

        '================================================
        ' 6) SE HO ROOT -> apro form ROOT e salvo 1 nodo
        '================================================
        If hitRoot Then

            '========================
            ' ✅ CELL INDEX = CELLA SOTTO IL MOUSE (NON più persistente)
            '========================
            Dim cellIdx As Integer = HitTestCellIndexFromTree(ptWorldLogic)

            If cellIdx < 0 Then
                MessageBox.Show("Clicca dentro una cella (leaf) per inserire la divisione.",
                    "Divisioni",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
                Return
            End If

            ' aggiorno anche la selezione persistente (coerenza UI)
            _selectedCellIndex = cellIdx

            '========================================================
            ' CALCOLO RETTANGOLO CELLA TARGET (INTERNO + ESTERNO) in WORLD/MM
            '========================================================
            Dim rectInt As RectangleF = RectangleF.Empty
            Dim rectEst As RectangleF = RectangleF.Empty

            Try
                Dim leaves = _cellsTree.GetLeafCells()
                If leaves Is Nothing OrElse leaves.Count = 0 Then Return
                If cellIdx < 0 OrElse cellIdx >= leaves.Count Then Return

                Dim leaf = leaves(cellIdx)

                ' Rettangolo INTERNO (WORLD/MM)
                rectInt = leaf.RectMM

                ' Rettangolo ESTERNO: proiezione coerente con RectRootEsterno
                If _ctxLast.RectRootInterno.Width > 0 AndAlso _ctxLast.RectRootInterno.Height > 0 AndAlso
               _ctxLast.RectRootEsterno.Width > 0 AndAlso _ctxLast.RectRootEsterno.Height > 0 Then

                    Dim nx As Single = (rectInt.X - _ctxLast.RectRootInterno.X) / _ctxLast.RectRootInterno.Width
                    Dim ny As Single = (rectInt.Y - _ctxLast.RectRootInterno.Y) / _ctxLast.RectRootInterno.Height
                    Dim nw As Single = rectInt.Width / _ctxLast.RectRootInterno.Width
                    Dim nh As Single = rectInt.Height / _ctxLast.RectRootInterno.Height

                    rectEst = New RectangleF(
                    _ctxLast.RectRootEsterno.X + nx * _ctxLast.RectRootEsterno.Width,
                    _ctxLast.RectRootEsterno.Y + ny * _ctxLast.RectRootEsterno.Height,
                    nw * _ctxLast.RectRootEsterno.Width,
                    nh * _ctxLast.RectRootEsterno.Height
                )
                Else
                    rectEst = rectInt ' fallback
                End If

            Catch
                rectInt = RectangleF.Empty
                rectEst = RectangleF.Empty
            End Try

            Try
                Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

                Using f As New FrmDettaglioElemento(
                isRootClick:=True,
                latoSelezionato:=Nothing,
                profiloIdLato:=0,
                openAtScreenPoint:=ptScreen,
                marchioId:=_modello.MarchioProfiloId,
                sistemaId:=_modello.SistemaId,
                connStr:=GetConnString(),
                accPresenteId:=0
            )

                    '========================================================
                    ' PASSO LA CELLA TARGET ALLA FORM (serve per bloccare i click)
                    '========================================================
                    f.CellaTargetInternoMM = rectInt
                    f.CellaTargetEsternoMM = rectEst

                    If f.ShowDialog(Me) = DialogResult.OK Then

                        '========================================================
                        ' GUARD: se non ha scelto nulla -> NON tocco JSON
                        '========================================================
                        If f.RootDivisioneRichiesta = FrmDettaglioElemento.TipoDivisioneRichiesta.Nessuna Then
                            MessageBox.Show("Nessuna divisione selezionata. Operazione annullata.", "Divisioni", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        If f.DivisioneProfiloId <= 0 Then
                            MessageBox.Show("Profilo non selezionato. Operazione annullata.", "Divisioni", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        Dim tipo As FrmDettaglioElemento.TipoDivisioneRichiesta = f.RootDivisioneRichiesta
                        Dim profId As Integer = f.DivisioneProfiloId

                        '========================================
                        ' A/B dal DB (A=Esterno, B=Interno)
                        '========================================
                        Dim repo As New ProfiliRepository(GetConnString())
                        Dim mis As ProfiloMisure = repo.GetMisure(profId)

                        Dim aMM As Integer = 0
                        Dim bMM As Integer = 0

                        If mis IsNot Nothing Then
                            aMM = CInt(Math.Round(mis.SpessoreEsternoMM))  ' A = esterno
                            bMM = CInt(Math.Round(mis.SpessoreInternoMM))  ' B = interno
                        Else
                            ' fallback: se non trova il profilo
                            bMM = CInt(Math.Round(f.DivisioneB_Interna))
                            aMM = bMM
                        End If

                        Debug.Print($"[DIV-DBG] profId={profId} aMM(est)={aMM} bMM(int)={bMM} cellIdx={cellIdx}")

                        Dim tJson As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType =
                        If(tipo = FrmDettaglioElemento.TipoDivisioneRichiesta.Traverso,
                           TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.TRAVERSO,
                           TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

                        '========================================================
                        ' PRE-CHECK SPAZIO (INTERNO + ESTERNO) PRIMA DI MODIFICARE JSON
                        '========================================================
                        Dim reason As String = ""
                        If Not CanInsertDivisionBothRoots(
                        ctx:=_ctxLast,
                        divType:=tJson,
                        ratio:=0.5F,
                        aMM:=aMM,
                        bMM:=bMM,
                        cellIndex:=cellIdx,
                        reason:=reason
                    ) Then

                            MessageBox.Show(
                            "NON posso inserire la divisione." & vbCrLf & reason,
                            "Spazio insufficiente",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        )
                            Return
                        End If

                        '========================================================
                        ' Calcolo LenMM reale sulla cella target:
                        ' - Traverso = larghezza cella
                        ' - Montante = altezza cella
                        '========================================================
                        Dim lenMM As Integer = 0

                        If tipo = FrmDettaglioElemento.TipoDivisioneRichiesta.Traverso Then
                            lenMM = CInt(Math.Round(rectInt.Width))
                        Else
                            lenMM = CInt(Math.Round(rectInt.Height))
                        End If

                        Debug.Print($"[DIV-ROOT] profId={profId} aMM(est)={aMM} bMM(int)={bMM} lenMM={lenMM} cellIdx={cellIdx}")

                        '========================================================
                        ' OK -> APPEND JSON (SOLO QUI)
                        '========================================================
                        _modello.DivisioniJson =
TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.AppendNode(
    existingJson:=If(_modello.DivisioniJson, ""),
    seqCounter:=_modello.DivSeqCounter,
    t:=tJson,
    ratio:=0.5,
    aMM:=aMM,     ' ESTERNO
    bMM:=bMM,     ' INTERNO
    profiloId:=profId,
    codiceManuale:="",
    defaultAngolo:=90,
    cellIndex:=cellIdx,
    lenMM:=lenMM
)

                        SalvaDivisioniSuDb()

                        ' ✅ STAGING: rigenera dopo inserimento divisione
                        RebuildAllStaging()

                        _autoZoomDone = False
                        picVistaInternaEsterna.Invalidate()

                    End If

                End Using

            Catch ex As Exception
                MessageBox.Show("Errore ROOT divisione: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            Return
        End If

        '================================================
        ' 7) DA QUI: ho cliccato ACC o LATO (non ROOT)
        '================================================
        Dim latoLogico As LatoTelaio
        Dim isAcc As Boolean

        If hitAcc.HasValue Then
            latoLogico = hitAcc.Value
            isAcc = True
        ElseIf hitSide.HasValue Then
            latoLogico = hitSide.Value
            isAcc = False
        Else
            Return
        End If

        ' ProfiloId lato telaio
        Dim profiloIdLato As Integer
        Select Case latoLogico
            Case LatoTelaio.Top : profiloIdLato = _modello.TopProfiloId
            Case LatoTelaio.Right : profiloIdLato = _modello.RightProfiloId
            Case LatoTelaio.Bottom : profiloIdLato = _modello.BottomProfiloId
            Case LatoTelaio.Left : profiloIdLato = _modello.LeftProfiloId
            Case Else : profiloIdLato = 0
        End Select

        ' Ultimo acc presente sul lato (solo per mostrare in form)
        Dim accPresenteId As Integer = 0
        If isAcc Then
            Dim jsonAcc As String = GetAccJsonByLato(_modello, latoLogico)
            Dim lstAcc As List(Of AccNode) = AccoppiatoriJson.LoadList(jsonAcc)
            If lstAcc IsNot Nothing AndAlso lstAcc.Count > 0 Then
                accPresenteId = lstAcc(lstAcc.Count - 1).ProfiloId
            End If
        End If

        ' NodeId del pezzo acc cliccato (per ESCLUDERE)
        Dim clickedAccNodeId As Integer = 0
        If isAcc Then
            Dim idxAcc As Integer = HitTestAccNodeIndex(_ctxLast, ptWorld)

            If idxAcc >= 0 AndAlso _ctxLast.AccNodes IsNot Nothing AndAlso idxAcc < _ctxLast.AccNodes.Count Then
                clickedAccNodeId = _ctxLast.AccNodes(idxAcc).NodeId
            End If
        End If

        ' Azzero selezioni (solo hover)
        _selectedLato = Nothing
        _selectedAccLato = Nothing
        _selectedAccNodeIndex = -1
        _selectedDivNodeIndex = -1
        picVistaInternaEsterna.Invalidate()

        '================================================
        ' 8) Apro FrmDettaglioElemento vicino al mouse (ACC/LATO)
        '================================================
        Try
            Dim ptScreen As Point = picVistaInternaEsterna.PointToScreen(e.Location)

            Using f As New FrmDettaglioElemento(
        latoLogico,
        profiloIdLato,
        ptScreen,
        _modello.MarchioProfiloId,
        _modello.SistemaId,
        GetConnString(),
        accPresenteId
    )

                f.ClickedAccNodeId = clickedAccNodeId

                Dim clickedAccProfiloId As Integer = 0
                If clickedAccNodeId > 0 Then
                    Dim idxAcc As Integer = HitTestAccNodeIndex(_ctxLast, ptWorld)

                    If idxAcc >= 0 AndAlso _ctxLast.AccNodes IsNot Nothing AndAlso idxAcc < _ctxLast.AccNodes.Count Then
                        clickedAccProfiloId = _ctxLast.AccNodes(idxAcc).ProfiloId
                    End If
                End If

                f.ClickedAccProfiloId = clickedAccProfiloId

                If f.ShowDialog(Me) = DialogResult.OK Then

                    '========================================================
                    ' ✅ TAGLIO ZETA (ritorno dal dettaglio)
                    ' - Se l'utente ha fatto OK su FrmTagliaZeta dal dettaglio,
                    '   salvo il mm sul lato corrispondente, SALVO SU DB e ridisegno.
                    '========================================================
                    If f.RichiestaTagliaZeta Then

                        Dim mm As Integer = Math.Max(0, f.TaglioZetaMM)

                        Select Case latoLogico
                            Case LatoTelaio.Top
                                _modello.TaglioZetaTopMM = mm

                            Case LatoTelaio.Right
                                _modello.TaglioZetaRightMM = mm

                            Case LatoTelaio.Bottom
                                _modello.TaglioZetaBottomMM = mm

                            Case LatoTelaio.Left
                                _modello.TaglioZetaLeftMM = mm
                        End Select
                        SalvaTaglioZetaSuDb()

                        ' ✅ STAGING: rigenera dopo modifica Zeta
                        RebuildAllStaging()

                        _autoZoomDone = False
                        picVistaInternaEsterna.Invalidate()
                        Return
                    End If
                    '========================================================
                    ' ESCLUDI ACCOPPIATORE
                    '========================================================
                    If f.RichiestaEscludiAcc Then

                        Dim nodeIdDaEscludere As Integer = f.EscludiDaNodeId

                        Dim jsonPrima As String = GetAccJsonByLato(_modello, latoLogico)
                        Dim jsonDopo As String = AccoppiatoriJson.RemoveFromIdAndAfter(jsonPrima, nodeIdDaEscludere)

                        SetAccJsonByLato(_modello, latoLogico, jsonDopo)
                        SalvaAccoppiatoriSuDb()

                        ' ✅ STAGING: rigenera DOPO exclude ACC
                        RebuildAllStaging()

                        SyncAccLegacyFromJson(latoLogico, view.Vista)

                        _autoZoomDone = False
                        picVistaInternaEsterna.Invalidate()
                        Return
                    End If

                    Dim accId As Integer = f.AccoppiatoreProfiloId
                    Dim accA As Single = f.AccoppiatoreA_Esterna
                    Dim accB As Single = f.AccoppiatoreB_Interna

                    If accId <= 0 Then Return

                    Dim jsonOldAppend As String = GetAccJsonByLato(_modello, latoLogico)

                    Dim spMM As Integer =
                        If(view.Vista = TipoVista.Esterna, CInt(Math.Round(accA)), CInt(Math.Round(accB)))

                    '========================================================
                    ' APPEND ACC + SNAP + (SUBITO DOPO) SALVO LenMM nel JSON
                    '========================================================
                    Dim jsonNewAppend As String = ""

                    Select Case latoLogico

                        Case LatoTelaio.Top, LatoTelaio.Bottom

                            Dim totL As Integer = AccoppiatoriJson.SumMM(_modello.AccLeftJson)
                            Dim totR As Integer = AccoppiatoriJson.SumMM(_modello.AccRightJson)

                            jsonNewAppend = AccoppiatoriJson.AppendNodeWithSnap(
                                jsonOldAppend, _modello.AccSeqCounter, accId, spMM,
                                totL, totR, Nothing, Nothing
                            )

                            '✅ LenMM taglio per il NUOVO nodo appena creato
                            Dim newNodeId As Integer = _modello.AccSeqCounter 'Append ha già incrementato ByRef
                            Dim lenForCut As Integer = Math.Max(0, _modello.LarghezzaMM + totL + totR)

                            jsonNewAppend = AccoppiatoriJson.UpdateLenByNodeId(jsonNewAppend, newNodeId, lenForCut)

#If DEBUG Then
                            Debug.WriteLine($"[ACC LEN SET] lato={latoLogico} newNodeId={newNodeId} lenForCut={lenForCut}")
                            Debug.WriteLine($"[ACC JSON AFTER LEN] {jsonNewAppend}")
#End If

                        Case LatoTelaio.Left, LatoTelaio.Right

                            Dim totT As Integer = AccoppiatoriJson.SumMM(_modello.AccTopJson)
                            Dim totB As Integer = AccoppiatoriJson.SumMM(_modello.AccBottomJson)

                            jsonNewAppend = AccoppiatoriJson.AppendNodeWithSnap(
                                jsonOldAppend, _modello.AccSeqCounter, accId, spMM,
                                Nothing, Nothing, totT, totB
                            )

                            '✅ LenMM taglio per il NUOVO nodo appena creato
                            Dim newNodeId As Integer = _modello.AccSeqCounter 'Append ha già incrementato ByRef
                            Dim lenForCut As Integer = Math.Max(0, _modello.AltezzaMM + totT + totB)

                            jsonNewAppend = AccoppiatoriJson.UpdateLenByNodeId(jsonNewAppend, newNodeId, lenForCut)

#If DEBUG Then
                            Debug.WriteLine($"[ACC LEN SET] lato={latoLogico} newNodeId={newNodeId} lenForCut={lenForCut}")
                            Debug.WriteLine($"[ACC JSON AFTER LEN] {jsonNewAppend}")
#End If

                        Case Else

                            jsonNewAppend = AccoppiatoriJson.AppendNode(jsonOldAppend, _modello.AccSeqCounter, accId, spMM)

                            '✅ LenMM taglio per il NUOVO nodo appena creato (fallback)
                            Dim newNodeId As Integer = _modello.AccSeqCounter
                            jsonNewAppend = AccoppiatoriJson.UpdateLenByNodeId(jsonNewAppend, newNodeId, 0)

                    End Select

                    SetAccJsonByLato(_modello, latoLogico, jsonNewAppend)
                    SalvaAccoppiatoriSuDb()

                    ' ✅ STAGING: rigenera DOPO add ACC
                    RebuildAllStaging()

                    SyncAccLegacyFromJson(latoLogico, view.Vista)

                    _autoZoomDone = False
                    picVistaInternaEsterna.Invalidate()
                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Errore apertura FrmDettaglioElemento: " & ex.Message,
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub






    Private Sub picVistaInternaEsterna_MouseLeave(sender As Object, e As EventArgs) _
    Handles picVistaInternaEsterna.MouseLeave

        _hoverLato = Nothing
        _hoverAccLato = Nothing
        _hoverAccNodeIndex = -1
        _hoverDivNodeIndex = -1
        _hoverCellIndex = -1
        _hoverQuoteBoxIndex = -1

        _hoverRoot = False

        picVistaInternaEsterna.Invalidate()
    End Sub


    Private Function GetViewSettingsCorrente() As FrameViewSettings

        Dim v As New FrameViewSettings()

        '--------------------------------------------------------
        ' 1) Vista
        '--------------------------------------------------------
        v.Vista = If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)

        '--------------------------------------------------------
        ' 2) Zoom / Pan
        '--------------------------------------------------------
        v.Zoom = _zoomFactor
        v.PanWorldX = _panWorldX
        v.PanWorldY = _panWorldY

        '--------------------------------------------------------
        ' 3) Telaio (lati)
        '--------------------------------------------------------
        v.HoverLato = _hoverLato
        v.SelectedLato = _selectedLato

        '--------------------------------------------------------
        ' 4) Accoppiatori (lato + nodo)
        '--------------------------------------------------------
        v.HoverAccLato = _hoverAccLato
        v.SelectedAccLato = _selectedAccLato
        v.HoverAccNodeIndex = _hoverAccNodeIndex
        v.SelectedAccNodeIndex = _selectedAccNodeIndex

        '--------------------------------------------------------
        ' 5) Divisioni (montanti/traversi) - NODO
        '--------------------------------------------------------
        v.HoverDivNodeIndex = _hoverDivNodeIndex
        v.SelectedDivNodeIndex = _selectedDivNodeIndex

        '--------------------------------------------------------
        ' 6) Celle (root divisa)
        '--------------------------------------------------------
        v.HoverCellIndex = _hoverCellIndex
        v.SelectedCellIndex = _selectedCellIndex
        v.HoverVetroCellIndex = _hoverVetroIndex
        v.HoverFermavetroCell = _hoverFermavetroIndex
        v.HoverFermavetroLato = _hoverFermavetroLato
        v.MouseScreenPt = _lastMousePt

        '--------------------------------------------------------
        ' 6B) Ante / Vetro anta / Maniglia
        '--------------------------------------------------------
        v.HoverAntaCellIndex = _hoverAntaCellIndex
        v.HoverAntaModuleIndex = _hoverAntaModuleIndex
        v.HoverAntaLato = _hoverAntaLato

        v.HoverAntaVetroCellIndex = _hoverAntaVetroCellIndex
        v.HoverAntaVetroModuleIndex = _hoverAntaVetroModuleIndex
        v.HoverAntaFermavetroCell = _hoverAntaFermavetroCell
        v.HoverAntaFermavetroModule = _hoverAntaFermavetroModule
        v.HoverAntaFermavetroLato = _hoverAntaFermavetroLato

        v.HoverManigliaCellIndex = _hoverManigliaCellIndex
        v.HoverManigliaModuleIndex = _hoverManigliaModuleIndex

        '--------------------------------------------------------
        ' 7) Quote (BOX TESTO) - SCREEN
        '--------------------------------------------------------
        v.HoverQuoteIndex = _hoverQuoteBoxIndex


        '--------------------------------------------------------
        ' 8) Root
        '--------------------------------------------------------
        v.HoverRoot = _hoverRoot

        '--------------------------------------------------------
        ' 9) Stile
        '--------------------------------------------------------
        v.SpessoreBordoPx = 1.2F

        '========================================================
        ' 10) SANITIZE coerente con la priorità:
        ' ACC > DIV > CELLA > QUOTE > LATO > ROOT
        '========================================================

        ' Root mai hover se c'è qualcos'altro sopra
        If v.HoverAccNodeIndex >= 0 OrElse
       v.HoverDivNodeIndex >= 0 OrElse
       v.HoverCellIndex >= 0 OrElse
       v.HoverQuoteIndex >= 0 OrElse
       v.HoverLato.HasValue Then
            v.HoverRoot = False
        End If

        ' Root mai hover se il frame ha celle/ante/divisioni
        If _ctxLast IsNot Nothing Then
            If (_ctxLast.CelleInterno IsNot Nothing AndAlso _ctxLast.CelleInterno.Count > 1) OrElse
               (_ctxLast.AnteInputs IsNot Nothing AndAlso _ctxLast.AnteInputs.Count > 0) Then
                v.HoverRoot = False
            End If
        End If

        ' Lato non deve hoverare se sei sopra quote (o sopra elementi più prioritari)
        If v.HoverAccNodeIndex >= 0 OrElse
       v.HoverDivNodeIndex >= 0 OrElse
       v.HoverCellIndex >= 0 OrElse
       v.HoverQuoteIndex >= 0 Then
            v.HoverLato = Nothing
        End If

        If v.HoverAccNodeIndex >= 0 OrElse
           v.HoverDivNodeIndex >= 0 OrElse
           v.HoverCellIndex >= 0 Then
            v.HoverQuoteIndex = -1
        End If

        '--------------------------------------------------------
        ' 11) TAGLIO ZETA (passo dal Modello al View)
        '--------------------------------------------------------
        If _modello IsNot Nothing Then
            v.TaglioZetaTopMM = _modello.TaglioZetaTopMM
            v.TaglioZetaRightMM = _modello.TaglioZetaRightMM
            v.TaglioZetaBottomMM = _modello.TaglioZetaBottomMM
            v.TaglioZetaLeftMM = _modello.TaglioZetaLeftMM
        Else
            v.TaglioZetaTopMM = 0
            v.TaglioZetaRightMM = 0
            v.TaglioZetaBottomMM = 0
            v.TaglioZetaLeftMM = 0
        End If

        Return v

    End Function




    '========================================================
    ' NormalizzaLatoPerVista
    ' - In VISTA INTERNA: lato invariato
    ' - In VISTA ESTERNA: il disegno è specchiato => LEFT/RIGHT si scambiano
    '   (Top e Bottom restano uguali)
    '========================================================
    Private Function NormalizzaLatoPerVista(latoHit As LatoTelaio, vista As TipoVista) As LatoTelaio
        If vista = TipoVista.Esterna Then
            Select Case latoHit
                Case LatoTelaio.Left : Return LatoTelaio.Right
                Case LatoTelaio.Right : Return LatoTelaio.Left
                Case Else : Return latoHit ' Top/Bottom invariati
            End Select
        End If

        Return latoHit
    End Function


    Private Function ScreenToWorld(ptScreen As Point,
                               rectWorld As RectangleF,
                               view As FrameViewSettings,
                               canvasSize As Size) As PointF

        If view Is Nothing Then Return PointF.Empty

        Using mx As New Matrix()

            '=========================================================
            ' DEV'ESSERE IDENTICA A BuildViewMatrix(...)
            ' poi invertita.
            '=========================================================

            ' 1) Porta rectWorld a origine (0,0)
            mx.Translate(-rectWorld.X, -rectWorld.Y, MatrixOrder.Append)

            ' 2) Zoom
            mx.Scale(view.Zoom, view.Zoom, MatrixOrder.Append)

            ' 3) Dimensioni world visibili in PIXEL (dopo zoom)
            Dim worldWpx As Single = rectWorld.Width * view.Zoom
            Dim worldHpx As Single = rectWorld.Height * view.Zoom

            ' 4) VISTA ESTERNA: mirror orizzontale stabile (stesso del renderer)
            If view.Vista = TipoVista.Esterna Then
                mx.Scale(-1.0F, 1.0F, MatrixOrder.Append)
                mx.Translate(worldWpx, 0.0F, MatrixOrder.Append)
            End If

            ' 5) Centratura nel canvas
            Dim offsetX As Single = (canvasSize.Width - worldWpx) / 2.0F
            Dim offsetY As Single = (canvasSize.Height - worldHpx) / 2.0F

            ' 6) Pan (WORLD -> SCREEN)
            offsetX += view.PanWorldX * view.Zoom
            offsetY += view.PanWorldY * view.Zoom

            mx.Translate(offsetX, offsetY, MatrixOrder.Append)

            '=========================================================
            ' INVERT: SCREEN -> WORLD
            '=========================================================
            mx.Invert()

            Dim pts() As PointF = {New PointF(ptScreen.X, ptScreen.Y)}
            mx.TransformPoints(pts)
            Return pts(0)

        End Using

    End Function




    '=========================================================
    ' DEBUG LISTBOX
    '=========================================================
    Private Sub CaricaDebugListBox(lst As ListBox, m As ModelloElemento)

        If lst Is Nothing OrElse m Is Nothing Then Exit Sub

        lst.Items.Clear()

        '=========================
        ' JSON ACCOPPIATORI (DEBUG IN TESTA)
        '=========================
        lst.Items.Add("=== ACCOPPIATORI JSON ===")
        lst.Items.Add("TopJson: " & If(String.IsNullOrWhiteSpace(m.AccTopJson), "(vuoto)", m.AccTopJson))
        lst.Items.Add("RightJson: " & If(String.IsNullOrWhiteSpace(m.AccRightJson), "(vuoto)", m.AccRightJson))
        lst.Items.Add("BottomJson: " & If(String.IsNullOrWhiteSpace(m.AccBottomJson), "(vuoto)", m.AccBottomJson))
        lst.Items.Add("LeftJson: " & If(String.IsNullOrWhiteSpace(m.AccLeftJson), "(vuoto)", m.AccLeftJson))
        lst.Items.Add("")


        lst.Items.Add("=== IDENTITÀ ===")
        lst.Items.Add("ElementoId: " & m.ElementoId)
        lst.Items.Add("CodiceElemento: " & m.CodiceElemento)
        lst.Items.Add("Descrizione: " & m.Descrizione)
        lst.Items.Add("Posizione: " & m.Posizione)
        lst.Items.Add("Stato: " & m.Stato)
        lst.Items.Add("Versione: " & m.Versione)
        lst.Items.Add("")

        lst.Items.Add("=== ORIGINE ===")
        lst.Items.Add("Origine: " & m.Origine.ToString())
        lst.Items.Add("")

        lst.Items.Add("=== CLASSE / FORMA ===")
        lst.Items.Add("ClasseId: " & m.ClasseId)
        lst.Items.Add("FormaId: " & m.FormaId)
        lst.Items.Add("ClasseNome: " & m.ClasseNome)
        lst.Items.Add("TipoNome: " & m.TipoNome)
        lst.Items.Add("")

        lst.Items.Add("=== MISURE ===")
        lst.Items.Add("LarghezzaMM: " & m.LarghezzaMM)
        lst.Items.Add("AltezzaMM: " & m.AltezzaMM)
        lst.Items.Add("Quantita: " & m.Quantita)
        lst.Items.Add("")

        lst.Items.Add("=== SISTEMA ===")
        lst.Items.Add("MarchioProfiloId: " & m.MarchioProfiloId)
        lst.Items.Add("SistemaId: " & m.SistemaId)
        lst.Items.Add("TelaioProfiloId: " & m.TelaioProfiloId)
        lst.Items.Add("AntaProfiloId: " & m.AntaProfiloId)
        lst.Items.Add("")

        lst.Items.Add("=== TELAIO ===")
        lst.Items.Add("FrameTypeId: " & m.FrameTypeId.ToString())
        lst.Items.Add("TopMode: " & m.TopMode)
        lst.Items.Add("TopProfiloId: " & m.TopProfiloId)
        lst.Items.Add("BottomMode: " & m.BottomMode)
        lst.Items.Add("BottomProfiloId: " & m.BottomProfiloId)
        lst.Items.Add("LeftMode: " & m.LeftMode)
        lst.Items.Add("LeftProfiloId: " & m.LeftProfiloId)
        lst.Items.Add("RightMode: " & m.RightMode)
        lst.Items.Add("RightProfiloId: " & m.RightProfiloId)
        lst.Items.Add("")

        lst.Items.Add("=== COLORI ===")
        lst.Items.Add("ColoreInternoId: " & m.ColoreInternoId)
        lst.Items.Add("ColoreEsternoId: " & m.ColoreEsternoId)
        lst.Items.Add("FinituraId: " & m.FinituraId)
        lst.Items.Add("GuarnizioneId: " & m.GuarnizioneId)
        lst.Items.Add("")

        lst.Items.Add("=== VETRO / FERRAMENTA ===")
        lst.Items.Add("VetroDefaultId: " & m.VetroDefaultId)
        lst.Items.Add("FerramentaMarchioId: " & m.FerramentaMarchioId)
        lst.Items.Add("FerramentaModelloId: " & m.FerramentaModelloId)
        lst.Items.Add("ManigliaId: " & m.ManigliaId)
        lst.Items.Add("ManigliaColoreId: " & m.ManigliaColoreId)
        lst.Items.Add("")

        lst.Items.Add("=== JSON ===")
        lst.Items.Add("ShapeJson: " & m.ShapeJson)
        lst.Items.Add("CellsJson: " & m.CellsJson)
        lst.Items.Add("")

        lst.Items.Add("=== COMMERCIALE ===")
        lst.Items.Add("NoteTecniche: " & m.NoteTecniche)
        lst.Items.Add("NoteCommerciali: " & m.NoteCommerciali)
        lst.Items.Add("PrezzoBase: " & m.PrezzoBase)
        lst.Items.Add("ScontoPercento: " & m.ScontoPercento)

    End Sub

    '========================================================
    ' Cambio vista (RadioButton) -> FORZA REDRAW
    '========================================================
    Private Sub rbVista_CheckedChanged(sender As Object, e As EventArgs) _
        Handles rbVistaEsterna.CheckedChanged, rbVistaInterna.CheckedChanged

        _hoverLato = Nothing
        picVistaInternaEsterna.Invalidate()
    End Sub

    Private Sub picVistaInternaEsterna_Click(sender As Object, e As EventArgs) Handles picVistaInternaEsterna.Click
        ' (vuoto)
    End Sub



    '========================================================
    ' ACC - Get JSON by lato (dal ModelloElemento)
    '========================================================
    Private Function GetAccJsonByLato(m As ModelloElemento, lato As LatoTelaio) As String
        If m Is Nothing Then Return ""

        Select Case lato
            Case LatoTelaio.Top : Return If(m.AccTopJson, "")
            Case LatoTelaio.Right : Return If(m.AccRightJson, "")
            Case LatoTelaio.Bottom : Return If(m.AccBottomJson, "")
            Case LatoTelaio.Left : Return If(m.AccLeftJson, "")
            Case Else : Return ""
        End Select
    End Function

    '========================================================
    ' ACC - Set JSON by lato (nel ModelloElemento)
    '========================================================
    Private Sub SetAccJsonByLato(m As ModelloElemento, lato As LatoTelaio, json As String)
        If m Is Nothing Then Exit Sub

        Select Case lato
            Case LatoTelaio.Top : m.AccTopJson = If(json, "")
            Case LatoTelaio.Right : m.AccRightJson = If(json, "")
            Case LatoTelaio.Bottom : m.AccBottomJson = If(json, "")
            Case LatoTelaio.Left : m.AccLeftJson = If(json, "")
        End Select
    End Sub

    '========================================================
    ' SYNC Legacy da JSON
    ' - Acc*MM = somma catena (SporgenzaMM)
    ' - Acc*ProfiloId = ultimo nodo
    '========================================================
    Private Sub SyncAccLegacyFromJson(lato As LatoTelaio, vista As TipoVista)
        If _modello Is Nothing Then Exit Sub

        Dim jsonAcc As String = GetAccJsonByLato(_modello, lato)
        Dim lst As List(Of AccNode) = AccoppiatoriJson.LoadList(jsonAcc)

        Dim totaleMM As Integer = 0
        Dim lastId As Integer = 0

        If lst IsNot Nothing AndAlso lst.Count > 0 Then
            For Each n As AccNode In lst
                totaleMM += n.SporgenzaMM
            Next
            lastId = lst(lst.Count - 1).ProfiloId
        End If

        Select Case lato
            Case LatoTelaio.Top
                _modello.AccTopMM = totaleMM
                _modello.AccTopProfiloId = lastId

            Case LatoTelaio.Right
                _modello.AccRightMM = totaleMM
                _modello.AccRightProfiloId = lastId

            Case LatoTelaio.Bottom
                _modello.AccBottomMM = totaleMM
                _modello.AccBottomProfiloId = lastId

            Case LatoTelaio.Left
                _modello.AccLeftMM = totaleMM
                _modello.AccLeftProfiloId = lastId
        End Select
    End Sub
    '========================================================
    ' HIT TEST ACCOPPIATORE (NODO) - ritorna index in ctx.AccNodes, oppure -1
    ' PRIORITÀ: ultimo disegnato vince (top-most) => loop al contrario
    '========================================================
    Private Function HitTestAccNode(ptScreen As Point,
                                ctx As FrameGeometryContext,
                                view As FrameViewSettings,
                                canvasSize As Size) As Integer

        If ctx Is Nothing OrElse view Is Nothing Then Return -1
        If ctx.AccNodes Is Nothing OrElse ctx.AccNodes.Count = 0 Then Return -1

        ' stessa rect usata nel renderer
        Dim rectWorld As RectangleF = ctx.RectLimiteQuote

        ' 1) Screen -> World (mm)
        Dim ptWorld As PointF = ScreenToWorld(ptScreen, rectWorld, view, canvasSize)

        ' 2) Check nodi (reverse: ultimo sopra)
        For i As Integer = ctx.AccNodes.Count - 1 To 0 Step -1
            Dim n = ctx.AccNodes(i)
            If n Is Nothing OrElse n.Path Is Nothing Then Continue For
            If n.Path.PointCount <= 0 Then Continue For

            If n.Path.IsVisible(ptWorld) Then
                Return i
            End If
        Next

        Return -1
    End Function

    '========================================================
    ' HIT TEST ACCOPPIATORI: ritorna indice nodo sotto al mouse
    ' -1 = nessuno
    ' FIX: se più Path sono visibili (sovrapposti/nidificati),
    '      scegliamo quello con area più piccola (più "specifico")
    '========================================================
    Private Function HitTestAccNodeIndex(ctx As FrameGeometryContext, ptWorld As PointF) As Integer
        If ctx Is Nothing OrElse ctx.AccNodes Is Nothing OrElse ctx.AccNodes.Count = 0 Then Return -1

        Dim bestIndex As Integer = -1
        Dim bestArea As Single = Single.MaxValue

        For i As Integer = 0 To ctx.AccNodes.Count - 1
            Dim n = ctx.AccNodes(i)
            If n Is Nothing OrElse n.Path Is Nothing OrElse n.Path.PointCount = 0 Then Continue For

            If n.Path.IsVisible(ptWorld) Then

                ' Bounds del path (world/mm) -> area
                Dim b As RectangleF = n.Path.GetBounds()
                Dim area As Single = Math.Abs(b.Width * b.Height)

                If area > 0 AndAlso area < bestArea Then
                    bestArea = area
                    bestIndex = i
                End If

            End If
        Next

        Return bestIndex
    End Function


    Private Sub SalvaAccoppiatoriSuDb()

        If _modello Is Nothing Then Exit Sub

        Dim idUtente As String = SessioneUtente.UserId.ToString()
        If String.IsNullOrWhiteSpace(idUtente) Then Exit Sub

        Dim connStr As String = GetConnString()

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
UPDATE ElementiInLavorazione
SET acc_top_json=@t,
    acc_right_json=@r,
    acc_bottom_json=@b,
    acc_left_json=@l,
    updated_at=@u
WHERE id_usuario=@idu;", conn)

                cmd.Parameters.AddWithValue("@t", If(_modello.AccTopJson, ""))
                cmd.Parameters.AddWithValue("@r", If(_modello.AccRightJson, ""))
                cmd.Parameters.AddWithValue("@b", If(_modello.AccBottomJson, ""))
                cmd.Parameters.AddWithValue("@l", If(_modello.AccLeftJson, ""))

                cmd.Parameters.AddWithValue("@u", DateTime.UtcNow.ToString("o"))
                cmd.Parameters.AddWithValue("@idu", idUtente)

                cmd.ExecuteNonQuery()

            End Using
        End Using

    End Sub

    Private Sub SalvaDivisioniSuDb()

        If _modello Is Nothing Then Exit Sub

        Dim idUtente As String = SessioneUtente.UserId.ToString()
        If String.IsNullOrWhiteSpace(idUtente) Then Exit Sub

        If String.IsNullOrWhiteSpace(_modello.ElementoId) Then Exit Sub ' ✅ NON toccare/creare qui

        Dim connStr As String = GetConnString()

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
UPDATE ElementiInLavorazione
SET shape_json = @shape,
    updated_at = @u
WHERE id_usuario = @idu
  AND elemento_id = @eid;", conn)

                cmd.Parameters.AddWithValue("@shape", If(_modello.DivisioniJson, ""))
                cmd.Parameters.AddWithValue("@u", DateTime.UtcNow.ToString("o"))

                cmd.Parameters.AddWithValue("@idu", idUtente)
                cmd.Parameters.AddWithValue("@eid", _modello.ElementoId)

                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub

    Private Sub RenderDivisioniSimmetriche(kind As FrameGeometryContext.QuoteKind)

        Dim targetType As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType =
            If(kind = FrameGeometryContext.QuoteKind.Traverso,
               TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.TRAVERSO,
               TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

        Dim root As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.Root =
            TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.LoadRoot(If(_modello.DivisioniJson, ""))

        If root Is Nothing OrElse root.Divisioni Is Nothing OrElse root.Divisioni.Items Is Nothing Then Exit Sub

        Dim nodi As List(Of TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivNode) =
            root.Divisioni.Items.
                Where(Function(n) n IsNot Nothing AndAlso n.Enabled AndAlso n.Type = targetType).
                OrderBy(Function(n) n.Pos.Ratio).
                ToList()

        Dim count As Integer = nodi.Count
        If count < 1 Then Exit Sub

        ' N divisori creano N+1 celle -> ratio (i+1)/(N+1) rende tutte le celle uguali
        For i As Integer = 0 To count - 1
            nodi(i).Pos.Ratio = CDbl(i + 1) / CDbl(count + 1)
            nodi(i).Pos.OffsetMM = 0
            nodi(i).Pos.Lock = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.LockMode.RATIO
        Next

        _modello.DivisioniJson = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.SaveRoot(root)
        SalvaDivisioniSuDb()
        _pendingStagingRebuild = True
        _autoZoomDone = False
        picVistaInternaEsterna.Invalidate()

    End Sub

    Private Sub RenderAnteSimmetriche(hitDiv As FrameGeometryContext.QuoteHit,
                                       anteHit As List(Of FrameGeometryContext.QuoteHit))

        If hitDiv Is Nothing OrElse anteHit Is Nothing OrElse anteHit.Count < 2 Then Exit Sub

        Dim cellIdx As Integer = hitDiv.CellIndex

        Dim parsed As TS_SOFTWARE.CellsJsonV2.CellsRoot = Nothing
        Try
            parsed = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.FromJson(_modello.CellsJson)
        Catch
        End Try
        If parsed Is Nothing Then Exit Sub

        Dim targetCell As TS_SOFTWARE.CellsJsonV2.CellItem = Nothing
        For Each ci As TS_SOFTWARE.CellsJsonV2.CellItem In parsed.Items
            If ci IsNot Nothing AndAlso ci.CellIndex = cellIdx Then
                targetCell = ci
                Exit For
            End If
        Next
        If targetCell Is Nothing OrElse targetCell.Schema Is Nothing Then Exit Sub

        Dim mods As List(Of TS_SOFTWARE.CellsJsonV2.CellModule) = targetCell.Schema.Modules
        If mods Is Nothing Then Exit Sub

        Dim anteModuli As List(Of TS_SOFTWARE.CellsJsonV2.CellModule) =
            mods.Where(Function(mm) mm IsNot Nothing AndAlso
                       mm.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA)).ToList()
        If anteModuli Is Nothing OrElse anteModuli.Count < 2 Then Exit Sub

        Dim ratioUguale As Double = 1.0R / CDbl(anteModuli.Count)
        For Each mm As TS_SOFTWARE.CellsJsonV2.CellModule In anteModuli
            If mm.Split Is Nothing Then mm.Split = New TS_SOFTWARE.CellsJsonV2.ModuleSplitSpec()
            mm.Split.SizeMode = CInt(TS_SOFTWARE.CellsJsonV2.SizeModeV2.RATIO)
            mm.Split.Ratio = ratioUguale
        Next

        _modello.CellsJson = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.ToJson(parsed)
        SalvaCellsJsonSuDb()
        _pendingStagingRebuild = True
        _autoZoomDone = False
        picVistaInternaEsterna.Invalidate()

    End Sub

    Private Sub AggiornaRatioAnta(hitDiv As FrameGeometryContext.QuoteHit,
                                   anteHit As List(Of FrameGeometryContext.QuoteHit),
                                   newW As Integer)

        If hitDiv Is Nothing OrElse anteHit Is Nothing OrElse anteHit.Count < 2 Then Exit Sub

        Dim totalW As Double = anteHit.Sum(Function(q) CDbl(q.ValueMM))
        If totalW <= 0 Then Exit Sub

        Dim cellIdx As Integer = hitDiv.CellIndex
        Dim modIdx As Integer = hitDiv.ModuleIndex

        Dim parsed As TS_SOFTWARE.CellsJsonV2.CellsRoot = Nothing
        Try
            parsed = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.FromJson(_modello.CellsJson)
        Catch
        End Try
        If parsed Is Nothing Then Exit Sub

        Dim targetCell As TS_SOFTWARE.CellsJsonV2.CellItem = Nothing
        For Each ci As TS_SOFTWARE.CellsJsonV2.CellItem In parsed.Items
            If ci IsNot Nothing AndAlso ci.CellIndex = cellIdx Then
                targetCell = ci
                Exit For
            End If
        Next
        If targetCell Is Nothing OrElse targetCell.Schema Is Nothing Then Exit Sub

        Dim mods As List(Of TS_SOFTWARE.CellsJsonV2.CellModule) = targetCell.Schema.Modules
        If mods Is Nothing OrElse mods.Count < 2 Then Exit Sub

        Dim anteModuli As List(Of TS_SOFTWARE.CellsJsonV2.CellModule) =
            mods.Where(Function(mm) mm IsNot Nothing AndAlso
                       mm.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA)).ToList()
        If anteModuli Is Nothing OrElse anteModuli.Count < 2 Then Exit Sub

        Dim targetMod As TS_SOFTWARE.CellsJsonV2.CellModule = Nothing
        If modIdx >= 0 AndAlso modIdx < anteModuli.Count Then
            targetMod = anteModuli(modIdx)
        End If
        If targetMod Is Nothing Then Exit Sub

        Dim newRatio As Double = CDbl(newW) / totalW
        Dim remaining As Double = 1.0R - newRatio
        Dim otherSum As Double = anteModuli.
            Where(Function(mm) mm IsNot targetMod).
            Sum(Function(mm) If(mm.Split?.Ratio > 0, mm.Split.Ratio, 1.0R))

        For Each mm As TS_SOFTWARE.CellsJsonV2.CellModule In anteModuli

            If mm.Split Is Nothing Then mm.Split = New TS_SOFTWARE.CellsJsonV2.ModuleSplitSpec()
            mm.Split.SizeMode = CInt(TS_SOFTWARE.CellsJsonV2.SizeModeV2.RATIO)
            If mm Is targetMod Then
                mm.Split.Ratio = newRatio
            Else
                Dim oldR As Double = If(mm.Split.Ratio > 0, mm.Split.Ratio, 1.0R / CDbl(anteModuli.Count))
                mm.Split.Ratio = (oldR / otherSum) * remaining
            End If
        Next

        _modello.CellsJson = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.ToJson(parsed)
        SalvaCellsJsonSuDb()
        _pendingStagingRebuild = True
        _autoZoomDone = False
        picVistaInternaEsterna.Invalidate()

    End Sub

    Private Sub SalvaCellsJsonSuDb()

        If _modello Is Nothing Then Exit Sub

        Dim idUtente As String = SessioneUtente.UserId.ToString()
        If String.IsNullOrWhiteSpace(idUtente) Then Exit Sub

        If String.IsNullOrWhiteSpace(_modello.ElementoId) Then Exit Sub ' ✅ non inventare qui

        Dim connStr As String = GetConnString()

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
UPDATE ElementiInLavorazione
SET cells_json = @cells,
    updated_at = @u
WHERE id_usuario = @idu
  AND elemento_id = @eid;", conn)

                cmd.Parameters.AddWithValue("@cells", If(_modello.CellsJson, ""))
                cmd.Parameters.AddWithValue("@u", DateTime.UtcNow.ToString("o"))
                cmd.Parameters.AddWithValue("@idu", idUtente)
                cmd.Parameters.AddWithValue("@eid", _modello.ElementoId)

                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub

    Private Function HitTestDivNodeIndex(ctx As FrameGeometryContext,
                                     view As FrameViewSettings,
                                     ptWorld As PointF) As Integer

        If ctx Is Nothing OrElse view Is Nothing Then Return -1

        Dim nodes = If(view.Vista = TipoVista.Esterna, ctx.DivNodesEsterno, ctx.DivNodesInterno)
        If nodes Is Nothing OrElse nodes.Count = 0 Then Return -1

        For i As Integer = 0 To nodes.Count - 1
            Dim n = nodes(i)
            If n Is Nothing OrElse n.Path Is Nothing OrElse n.Path.PointCount = 0 Then Continue For
            If n.Path.IsVisible(ptWorld) Then Return i
        Next

        Return -1
    End Function


    Private Function HitTestCellIndex(ctx As FrameGeometryContext, ptWorld As PointF) As Integer
        If ctx Is Nothing OrElse ctx.Celle Is Nothing OrElse ctx.Celle.Count = 0 Then Return -1

        For i As Integer = 0 To ctx.Celle.Count - 1
            Dim c = ctx.Celle(i)
            If c Is Nothing Then Continue For

            If c.Path IsNot Nothing AndAlso c.Path.PointCount > 0 Then
                If c.Path.IsVisible(ptWorld) Then Return i
            Else
                If c.Rect.Contains(ptWorld) Then Return i
            End If
        Next

        Return -1
    End Function

    Private Sub DebugCelleClick(ptWorld As PointF)

        If _ctxLast Is Nothing OrElse _ctxLast.Celle Is Nothing Then
            MessageBox.Show("Celle = NOTHING", "DEBUG CELLE", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim sb As New System.Text.StringBuilder()

        sb.AppendLine($"ptWorld = {ptWorld.X:0.0}, {ptWorld.Y:0.0}")
        sb.AppendLine($"Celle.Count = {_ctxLast.Celle.Count}")
        sb.AppendLine("----")

        Dim hit As Integer = -1

        For i As Integer = 0 To _ctxLast.Celle.Count - 1
            Dim c = _ctxLast.Celle(i)
            If c Is Nothing Then
                sb.AppendLine($"{i}) NULL")
                Continue For
            End If

            Dim inside As Boolean = c.Rect.Contains(ptWorld)

            ' se hai Path della cella, controllo anche quello
            Dim insidePath As Boolean = False
            If c.Path IsNot Nothing AndAlso c.Path.PointCount > 0 Then
                insidePath = c.Path.IsVisible(ptWorld)
            End If

            sb.AppendLine($"{i}) Rect=({c.Rect.X:0},{c.Rect.Y:0},{c.Rect.Width:0},{c.Rect.Height:0})  RectHit={inside}  PathHit={insidePath}")

            If hit < 0 Then
                If insidePath OrElse inside Then hit = i
            End If
        Next

        sb.AppendLine("----")
        sb.AppendLine($"HIT INDEX = {hit}")

        MessageBox.Show(sb.ToString(), "DEBUG CELLE", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    '========================================================
    ' HIT TEST CELLE (WORLD/mm)
    ' - Ritorna indice cella (0..n-1) oppure -1 se nessuna
    ' - Usa Path se presente, altrimenti Rect.Contains
    '========================================================
    Private Function HitTestCellIndex(ctx As FrameGeometryContext,
                                  vista As TipoVista,
                                  ptWorld As PointF) As Integer
        If ctx Is Nothing Then Return -1

        Dim celle = ctx.CelleInterno   ' LOGICA celle sempre interna (non mirror)

        If celle Is Nothing OrElse celle.Count = 0 Then Return -1

        For i As Integer = 0 To celle.Count - 1
            Dim c = celle(i)
            If c Is Nothing Then Continue For

            ' Priorità: Path (più preciso)
            If c.Path IsNot Nothing AndAlso c.Path.PointCount > 0 Then
                If c.Path.IsVisible(ptWorld) Then Return i
            Else
                ' Fallback: Rect
                If c.Rect.Contains(ptWorld) Then Return i
            End If
        Next

        Return -1
    End Function
    '========================================
    ' EnsureCellsTree: 1 cella ROOT = RectRootInterno
    ' (per ora solo reset, poi nello step dopo faremo gli split reali)
    '========================================
    Private Sub EnsureCellsTree(ctx As FrameGeometryContext)
        If ctx Is Nothing Then Exit Sub
        _cellsTree.Reset(ctx.RectRootInterno)
    End Sub

    Private Sub ApplyDivisionToCells(ctx As FrameGeometryContext, vista As TipoVista)

        If ctx Is Nothing Then Exit Sub
        If _modello Is Nothing Then Exit Sub
        If _cellsTree Is Nothing Then Exit Sub

        '========================================================
        ' 0) ✅ SALVO SEMPRE NEL JSON LA SIZE DEL ROOT INTERNO (W/H)
        '    - Così nel DB hai sempre Frame.W / Frame.H coerenti
        '========================================================
        _modello.DivisioniJson = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.SetFrameRootSize(
        If(_modello.DivisioniJson, ""),
        ctx.RectRootInterno
    )

        '========================================================
        ' 1) Leggo divisioni dal JSON
        '========================================================
        Dim divJsonList As List(Of TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivNode) =
        TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.GetNodes(If(_modello.DivisioniJson, ""))

        '========================================================
        ' 2) Reset tree interno (1 leaf = RectRootInterno)
        '========================================================
        _cellsTree.Reset(ctx.RectRootInterno)

        '========================================================
        ' 2B) Reset "celle esterne" PARALLELE (1 leaf = RectRootEsterno)
        '     (se non valido, fallback: stesso interno)
        '========================================================
        Dim leavesExt As New List(Of RectangleF)()
        If ctx.RectRootEsterno.Width > 0 AndAlso ctx.RectRootEsterno.Height > 0 Then
            leavesExt.Add(ctx.RectRootEsterno)
        Else
            leavesExt.Add(ctx.RectRootInterno)
        End If

        '========================================================
        ' 3) Reset DivNodes runtime
        '========================================================
        If ctx.DivNodesInterno Is Nothing Then
            ctx.DivNodesInterno = New List(Of FrameGeometryContext.DivisioneRenderNode)()
        Else
            ctx.DivNodesInterno.Clear()
        End If

        If ctx.DivNodesEsterno Is Nothing Then
            ctx.DivNodesEsterno = New List(Of FrameGeometryContext.DivisioneRenderNode)()
        Else
            ctx.DivNodesEsterno.Clear()
        End If

        ' ctx.DivNodes segue vista
        ctx.DivNodes = If(vista = TipoVista.Esterna, ctx.DivNodesEsterno, ctx.DivNodesInterno)

        '========================================================
        ' Se non ci sono divisioni: ricostruisco 1 cella interna + 1 esterna
        '========================================================
        If divJsonList Is Nothing OrElse divJsonList.Count = 0 Then

            ' Interno da tree
            RebuildCelleInternoFromTree(ctx)
            ctx.Celle = ctx.CelleInterno

            ' Esterno: 1 sola cella = RectRootEsterno (o fallback)
            If ctx.CelleEsterno Is Nothing Then
                ctx.CelleEsterno = New List(Of FrameGeometryContext.CellaRenderNode)()
            Else
                ctx.CelleEsterno.Clear()
            End If

            Dim rr As RectangleF = leavesExt(0)

            Dim cOut As New FrameGeometryContext.CellaRenderNode()
            cOut.Rect = rr
            cOut.Path = New GraphicsPath(FillMode.Winding)
            cOut.Path.AddRectangle(rr)
            ctx.CelleEsterno.Add(cOut)

            Exit Sub
        End If

        '========================================================
        ' 1B) Ordine stabile dopo reload
        '========================================================
        divJsonList = divJsonList _
        .Where(Function(d) d IsNot Nothing AndAlso d.Enabled) _
        .OrderBy(Function(d)
                     Dim dt As DateTime
                     If Not String.IsNullOrWhiteSpace(d.CreatedUtc) AndAlso DateTime.TryParse(d.CreatedUtc, dt) Then
                         Return dt
                     End If
                     Return DateTime.MinValue
                 End Function) _
        .ThenBy(Function(d) d.NodeId) _
        .ToList()

        '========================================================
        ' Repository profili (DB) per A/B
        '========================================================
        Dim repo As New ProfiliRepository(GetConnString())

        '========================================================
        ' 4) Applico divisioni in ordine
        '========================================================
        For Each div In divJsonList

            If div Is Nothing OrElse Not div.Enabled Then Continue For
            If div.Pos Is Nothing Then Continue For
            If div.Sezione Is Nothing Then Continue For

            '--------------------------------------------
            ' Foglie interne correnti (ordine stabile)
            '--------------------------------------------
            Dim leavesInt As List(Of TS_SOFTWARE.DivisioniJson.DivCell) = _cellsTree.GetLeafCells()
            If leavesInt Is Nothing OrElse leavesInt.Count = 0 Then Exit For

            '--------------------------------------------
            ' CellIndex valido? (DEVE valere su entrambe)
            '--------------------------------------------
            Dim idx As Integer = div.CellIndex
            If idx < 0 OrElse idx >= leavesInt.Count Then Continue For
            If idx < 0 OrElse idx >= leavesExt.Count Then Continue For

            Dim leafInt As TS_SOFTWARE.DivisioniJson.DivCell = leavesInt(idx)
            If leafInt Is Nothing OrElse Not leafInt.IsLeaf() Then Continue For

            Dim rInt As RectangleF = leafInt.RectMM
            If rInt.Width <= 0 OrElse rInt.Height <= 0 Then Continue For

            Dim rExt As RectangleF = leavesExt(idx)
            If rExt.Width <= 0 OrElse rExt.Height <= 0 Then
                rExt = rInt ' fallback sicuro
            End If

            Debug.WriteLine(
            $"[APPLY] NodeId={div.NodeId} Type={div.Type} CellIndex={div.CellIndex} " &
            $"LeavesInt={leavesInt.Count} LeavesExt={leavesExt.Count} " &
            $"rInt=({rInt.X:0.0},{rInt.Y:0.0},{rInt.Width:0.0},{rInt.Height:0.0}) " &
            $"ratio={div.Pos.Ratio:0.000} off={div.Pos.OffsetMM} " &
            $"Ajson={div.Sezione.AMM} Bjson={div.Sezione.BMM}"
        )

            '--------------------------------------------
            ' Tipo + asse
            '--------------------------------------------
            Dim t As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType = div.Type
            Dim axisX As Boolean = (t = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

            '--------------------------------------------
            ' Ratio + Offset
            '--------------------------------------------
            Dim ratio As Single = CSng(Math.Max(0.0, Math.Min(1.0, div.Pos.Ratio)))
            Dim offsetMM As Single = CSng(div.Pos.OffsetMM)

            '--------------------------------------------
            ' A/B da DB (se manca fallback dal JSON)
            '--------------------------------------------
            Dim profId As Integer = 0
            If div.Sezione.Profilo IsNot Nothing Then
                profId = div.Sezione.Profilo.ProfiloId
            End If

            Dim aExtMM As Single = 0.0F
            Dim bIntMM As Single = 0.0F

            If profId > 0 Then
                Dim mis As ProfiloMisure = repo.GetMisure(profId)
                If mis IsNot Nothing Then
                    aExtMM = CSng(Math.Max(2, Math.Round(mis.SpessoreEsternoMM)))
                    bIntMM = CSng(Math.Max(2, Math.Round(mis.SpessoreInternoMM)))
                End If
            End If

            If aExtMM <= 0 OrElse bIntMM <= 0 Then
                bIntMM = CSng(Math.Max(2, div.Sezione.BMM))
                aExtMM = CSng(Math.Max(2, div.Sezione.AMM))
            End If

            '--------------------------------------------
            ' POSIZIONE interna (per PATH interno + split tree)
            '--------------------------------------------
            Dim posInt As Single
            If axisX Then
                posInt = rInt.Left + (rInt.Width * ratio) + offsetMM
                posInt = Math.Max(rInt.Left + 1.0F, Math.Min(rInt.Right - 1.0F, posInt))
            Else
                posInt = rInt.Top + (rInt.Height * ratio) + offsetMM
                posInt = Math.Max(rInt.Top + 1.0F, Math.Min(rInt.Bottom - 1.0F, posInt))
            End If

            Dim ratioLocale As Single
            If axisX Then
                If rInt.Width <= 2.0F Then Continue For
                ratioLocale = (posInt - rInt.Left) / rInt.Width
            Else
                If rInt.Height <= 2.0F Then Continue For
                ratioLocale = (posInt - rInt.Top) / rInt.Height
            End If
            ratioLocale = CSng(Math.Max(0.01F, Math.Min(0.99F, ratioLocale)))

            '--------------------------------------------
            ' POSIZIONE esterna (per PATH esterno + split leavesExt con A)
            '--------------------------------------------
            Dim posExt As Single
            If axisX Then
                posExt = rExt.Left + (rExt.Width * ratio) + offsetMM
                posExt = Math.Max(rExt.Left + 1.0F, Math.Min(rExt.Right - 1.0F, posExt))
            Else
                posExt = rExt.Top + (rExt.Height * ratio) + offsetMM
                posExt = Math.Max(rExt.Top + 1.0F, Math.Min(rExt.Bottom - 1.0F, posExt))
            End If

            '===================================================
            ' PATH INTERNO (B) dentro rInt
            '===================================================
            Dim gpInt As New GraphicsPath(FillMode.Winding)
            If axisX Then
                Dim x As Single = posInt - (bIntMM / 2.0F)
                gpInt.AddRectangle(New RectangleF(x, rInt.Top, bIntMM, rInt.Height))
            Else
                Dim y As Single = posInt - (bIntMM / 2.0F)
                gpInt.AddRectangle(New RectangleF(rInt.Left, y, rInt.Width, bIntMM))
            End If

            ctx.DivNodesInterno.Add(New FrameGeometryContext.DivisioneRenderNode With {
            .NodeId = div.NodeId,
            .Path = gpInt
        })

            '===================================================
            ' PATH ESTERNO (A) dentro rExt
            '===================================================
            Dim gpExt As New GraphicsPath(FillMode.Winding)
            If axisX Then
                Dim x As Single = posExt - (aExtMM / 2.0F)
                gpExt.AddRectangle(New RectangleF(x, rExt.Top, aExtMM, rExt.Height))
            Else
                Dim y As Single = posExt - (aExtMM / 2.0F)
                gpExt.AddRectangle(New RectangleF(rExt.Left, y, rExt.Width, aExtMM))
            End If

            ctx.DivNodesEsterno.Add(New FrameGeometryContext.DivisioneRenderNode With {
            .NodeId = div.NodeId,
            .Path = gpExt
        })

            '===================================================
            ' SPLIT CELLE INTERNE (tree) con B
            '===================================================
            _cellsTree.SplitCellByDivision(leafInt, t, ratioLocale, bIntMM)

            '===================================================
            ' SPLIT CELLE ESTERNE (lista) con A
            '===================================================
            If axisX Then
                Dim xCenter As Single = posExt
                Dim xLeft As Single = xCenter - (aExtMM / 2.0F)
                Dim rightX As Single = xCenter + (aExtMM / 2.0F)

                Dim leftW As Single = xLeft - rExt.Left
                Dim rightW As Single = rExt.Right - rightX

                If leftW >= 5 AndAlso rightW >= 5 Then
                    Dim rLeft As New RectangleF(rExt.Left, rExt.Top, leftW, rExt.Height)
                    Dim rRight As New RectangleF(rightX, rExt.Top, rightW, rExt.Height)

                    leavesExt(idx) = rLeft
                    leavesExt.Insert(idx + 1, rRight)
                End If
            Else
                Dim yCenter As Single = posExt
                Dim yTop As Single = yCenter - (aExtMM / 2.0F)
                Dim botY As Single = yCenter + (aExtMM / 2.0F)

                Dim topH As Single = yTop - rExt.Top
                Dim botH As Single = rExt.Bottom - botY

                If topH >= 5 AndAlso botH >= 5 Then
                    Dim rTop As New RectangleF(rExt.Left, rExt.Top, rExt.Width, topH)
                    Dim rBot As New RectangleF(rExt.Left, botY, rExt.Width, botH)

                    leavesExt(idx) = rTop
                    leavesExt.Insert(idx + 1, rBot)
                End If
            End If

        Next

        '========================================================
        ' 5) Ricostruisco CELLE INTERNE (da tree)
        '========================================================
        RebuildCelleInternoFromTree(ctx)

        '========================================================
        ' 6) Ricostruisco CELLE ESTERNE (da leavesExt con A)
        '========================================================
        If ctx.CelleEsterno Is Nothing Then
            ctx.CelleEsterno = New List(Of FrameGeometryContext.CellaRenderNode)()
        Else
            ctx.CelleEsterno.Clear()
        End If

        For Each rr In leavesExt
            If rr.Width <= 0 OrElse rr.Height <= 0 Then Continue For

            Dim cOut As New FrameGeometryContext.CellaRenderNode()
            cOut.Rect = rr
            cOut.Path = New GraphicsPath(FillMode.Winding)
            cOut.Path.AddRectangle(rr)
            ctx.CelleEsterno.Add(cOut)
        Next

        ' Legacy
        ctx.Celle = ctx.CelleInterno

        ' DivNodes coerente con vista
        ctx.DivNodes = If(vista = TipoVista.Esterna, ctx.DivNodesEsterno, ctx.DivNodesInterno)

    End Sub




    Private Sub RebuildCelleInternoFromTree(ctx As FrameGeometryContext)

        If ctx Is Nothing Then Exit Sub
        If _cellsTree Is Nothing OrElse _cellsTree.Root Is Nothing Then Exit Sub

        Dim leaves As List(Of TS_SOFTWARE.DivisioniJson.DivCell) = _cellsTree.GetLeafCells()
        If leaves Is Nothing Then Exit Sub

        '========================================================
        ' 1) CELLE INTERNO = leaf RectMM (sempre su RectRootInterno)
        '========================================================
        If ctx.CelleInterno Is Nothing Then
            ctx.CelleInterno = New List(Of FrameGeometryContext.CellaRenderNode)()
        Else
            ctx.CelleInterno.Clear()
        End If

        Dim leafIdx As Integer = 0
        For Each leaf In leaves
            If leaf Is Nothing Then Continue For

            Dim rr As RectangleF = leaf.RectMM
            If rr.Width <= 0 OrElse rr.Height <= 0 Then Continue For

            Dim c As New FrameGeometryContext.CellaRenderNode()
            c.CellId = leafIdx
            c.Rect = rr
            c.Path = New GraphicsPath(FillMode.Winding)
            c.Path.AddRectangle(rr)

            ctx.CelleInterno.Add(c)
            leafIdx += 1
        Next

        '========================================================
        ' 2) CELLE ESTERNO = MAPPATURA interno -> RectRootEsterno
        ' (stesso layout, ma proiettato nel root esterno)
        '========================================================
        If ctx.CelleEsterno Is Nothing Then
            ctx.CelleEsterno = New List(Of FrameGeometryContext.CellaRenderNode)()
        Else
            ctx.CelleEsterno.Clear()
        End If

        Dim rIn As RectangleF = ctx.RectRootInterno
        Dim rOut As RectangleF = ctx.RectRootEsterno

        ' Se non ho un root esterno valido, fallback: clone (ma almeno non crasha)
        If rIn.Width <= 0 OrElse rIn.Height <= 0 OrElse rOut.Width <= 0 OrElse rOut.Height <= 0 Then
            For Each cIn In ctx.CelleInterno
                Dim cOut As New FrameGeometryContext.CellaRenderNode()
                cOut.Rect = cIn.Rect
                cOut.Path = CType(cIn.Path.Clone(), GraphicsPath)
                ctx.CelleEsterno.Add(cOut)
            Next
            Exit Sub
        End If

        For Each cIn In ctx.CelleInterno

            Dim rr As RectangleF = cIn.Rect

            ' Normalizzo rispetto al root interno (0..1)
            Dim nx As Single = (rr.X - rIn.X) / rIn.Width
            Dim ny As Single = (rr.Y - rIn.Y) / rIn.Height
            Dim nw As Single = rr.Width / rIn.Width
            Dim nh As Single = rr.Height / rIn.Height

            ' Proietto nel root esterno
            Dim outRect As New RectangleF(
            rOut.X + nx * rOut.Width,
            rOut.Y + ny * rOut.Height,
            nw * rOut.Width,
            nh * rOut.Height
        )

            Dim cOut As New FrameGeometryContext.CellaRenderNode()
            cOut.Rect = outRect
            cOut.Path = New GraphicsPath(FillMode.Winding)
            cOut.Path.AddRectangle(outRect)

            ctx.CelleEsterno.Add(cOut)
        Next

    End Sub



    '========================================================
    ' Helper: converte Region -> GraphicsPath (approssimazione)
    '========================================================
    Private Function RegionToPath(rg As Region) As GraphicsPath
        Dim gp As New GraphicsPath(FillMode.Winding)
        Using m As New Matrix()
            Dim rects() As RectangleF = rg.GetRegionScans(m)
            For Each rc As RectangleF In rects
                gp.AddRectangle(rc)
            Next
        End Using
        Return gp
    End Function







    '========================================================
    ' Confronto RectangleF con tolleranza (anti errori float)
    '========================================================
    Private Function RectNearlyEqual(a As RectangleF, b As RectangleF, eps As Single) As Boolean
        Return Math.Abs(a.X - b.X) <= eps AndAlso
           Math.Abs(a.Y - b.Y) <= eps AndAlso
           Math.Abs(a.Width - b.Width) <= eps AndAlso
           Math.Abs(a.Height - b.Height) <= eps
    End Function

    '========================================================
    ' HIT TEST CELLA usando il CELLS TREE (ordine stabile!)
    ' - Ritorna l'indice nella lista leaves = _cellsTree.GetLeafCells()
    '========================================================
    Private Function HitTestCellIndexFromTree(ptWorldLogic As PointF) As Integer
        If _cellsTree Is Nothing OrElse _cellsTree.Root Is Nothing Then Return -1

        Dim leaves = _cellsTree.GetLeafCells()  ' <-- ORDINE STABILE (TOP poi LEFT)
        If leaves Is Nothing OrElse leaves.Count = 0 Then Return -1

        For i As Integer = 0 To leaves.Count - 1
            Dim c = leaves(i)
            If c Is Nothing Then Continue For

            ' per ora basta RectMM (poi, se vuoi, possiamo aggiungere Path)
            If c.RectMM.Contains(ptWorldLogic) Then
                Return i
            End If
        Next

        Return -1
    End Function




    '=========================================================
    ' Valida su UNA root (interno o esterno)
    '=========================================================
    Private Function CanInsertOnOneRoot(rootIsEsterno As Boolean,
                                   cells As List(Of FrameGeometryContext.CellaRenderNode),
                                   existingDivNodes As List(Of FrameGeometryContext.DivisioneRenderNode),
                                   div As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivNode,
                                   ratio As Double,
                                   off As Single,
                                   spMM As Single,
                                   minResto As Single,
                                   eps As Single,
                                   ByRef reason As String) As Boolean

        reason = ""

        If cells Is Nothing OrElse cells.Count = 0 Then
            reason = "Celle non disponibili (calcolo celle non pronto)."
            Return False
        End If

        Dim idx As Integer = div.CellIndex
        If idx < 0 OrElse idx >= cells.Count Then idx = 0

        Dim target = cells(idx)
        If target Is Nothing Then
            reason = $"Cella target nulla (CellIndex={idx})."
            Return False
        End If

        Dim r As RectangleF = target.Rect
        If r.Width <= 0 OrElse r.Height <= 0 Then
            reason = $"Cella target invalida (CellIndex={idx})."
            Return False
        End If

        '-----------------------------------------
        ' Calcolo rettangolo candidato
        '-----------------------------------------
        Dim candidate As RectangleF

        If div.Type = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.TRAVERSO Then

            Dim yCenter As Single = r.Top + CSng(r.Height * ratio) + off
            Dim y As Single = yCenter - (spMM / 2.0F)
            candidate = New RectangleF(r.Left, y, r.Width, spMM)

            ' Deve restare spazio sopra e sotto dentro la cella
            Dim topH As Single = (yCenter - (spMM / 2.0F)) - r.Top
            Dim botY As Single = yCenter + (spMM / 2.0F)
            Dim botH As Single = r.Bottom - botY

            If topH < minResto OrElse botH < minResto Then
                reason = $"Non c'è spazio sufficiente nella cella (top={topH:0.0}mm, bottom={botH:0.0}mm)."
                Return False
            End If

        ElseIf div.Type = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE Then

            Dim xCenter As Single = r.Left + CSng(r.Width * ratio) + off
            Dim x As Single = xCenter - (spMM / 2.0F)
            candidate = New RectangleF(x, r.Top, spMM, r.Height)

            ' Deve restare spazio a sinistra e destra dentro la cella
            Dim leftW As Single = (xCenter - (spMM / 2.0F)) - r.Left
            Dim rightX As Single = xCenter + (spMM / 2.0F)
            Dim rightW As Single = r.Right - rightX

            If leftW < minResto OrElse rightW < minResto Then
                reason = $"Non c'è spazio sufficiente nella cella (left={leftW:0.0}mm, right={rightW:0.0}mm)."
                Return False
            End If

        Else
            reason = "Tipo divisione non riconosciuto."
            Return False
        End If

        '-----------------------------------------
        ' Safety: deve stare dentro la cella (anti “mangia telaio”)
        '-----------------------------------------
        If Not RectInside(candidate, r, eps) Then
            reason = "La divisione uscirebbe dalla cella/root (tocca telaio o esce fuori)."
            Return False
        End If

        '-----------------------------------------
        ' NO OVERLAP con divisioni già esistenti (stessa root)
        ' (rettangoli: usiamo bounds delle path)
        '-----------------------------------------
        If existingDivNodes IsNot Nothing AndAlso existingDivNodes.Count > 0 Then

            For Each prev In existingDivNodes
                If prev Is Nothing OrElse prev.Path Is Nothing OrElse prev.Path.PointCount = 0 Then Continue For

                Dim bPrev As RectangleF = GetPathBounds(prev.Path)

                If RectsOverlap(candidate, bPrev, eps) Then
                    reason = $"Sovrapposizione con divisione esistente (NodeId={prev.NodeId})."
                    Return False
                End If
            Next

        End If

        Return True
    End Function

    '=========================================================
    ' Helper: candidate dentro container con tolleranza
    '=========================================================
    Private Function RectInside(a As RectangleF, container As RectangleF, eps As Single) As Boolean
        Return (a.Left >= container.Left - eps) AndAlso
           (a.Top >= container.Top - eps) AndAlso
           (a.Right <= container.Right + eps) AndAlso
           (a.Bottom <= container.Bottom + eps)
    End Function

    '=========================================================
    ' Helper: overlap rettangoli con tolleranza
    '=========================================================
    Private Function RectsOverlap(a As RectangleF, b As RectangleF, eps As Single) As Boolean
        Dim aa As RectangleF = a : aa.Inflate(-eps, -eps)
        Dim bb As RectangleF = b : bb.Inflate(-eps, -eps)
        Return aa.IntersectsWith(bb)
    End Function

    '=========================================================
    ' Helper: bounds path (senza Graphics esterno)
    '=========================================================
    Private Function GetPathBounds(p As GraphicsPath) As RectangleF
        If p Is Nothing OrElse p.PointCount = 0 Then Return RectangleF.Empty

        Using bmp As New Bitmap(1, 1)
            Using g As Graphics = Graphics.FromImage(bmp)
                Return p.GetBounds(Nothing, Nothing)
            End Using
        End Using
    End Function
    Private Function CanInsertDivisionBothRoots(ctx As FrameGeometryContext,
                                           divType As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType,
                                           ratio As Single,
                                           aMM As Integer,
                                           bMM As Integer,
                                           cellIndex As Integer,
                                           ByRef reason As String) As Boolean
        reason = ""
        ' TODO: qui faremo i check: spazio in cella interna + esterna, no overlap con altre divisioni/telaio
        Return True
    End Function
    Private Function IsRootDivisionNode(existingJson As String, nodeId As Integer) As Boolean

        Dim lst = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.GetNodes(If(existingJson, ""))
        If lst Is Nothing OrElse lst.Count = 0 Then Return False

        Dim root = lst _
        .Where(Function(d) d IsNot Nothing AndAlso d.Enabled) _
        .OrderBy(Function(d)
                     Dim dt As DateTime
                     If Not String.IsNullOrWhiteSpace(d.CreatedUtc) AndAlso DateTime.TryParse(d.CreatedUtc, dt) Then
                         Return dt
                     End If
                     Return DateTime.MinValue
                 End Function) _
        .ThenBy(Function(d) d.NodeId) _
        .FirstOrDefault()

        If root Is Nothing Then Return False
        Return (root.NodeId = nodeId)

    End Function



    '=========================================================
    ' Helper: recupera la posizione X (mm) del montante
    ' IMPORTANTISSIMO:
    ' Qui devi SOLO ADATTARE IL NOME della proprietà al tuo DivNode.
    ' Se compila subito = perfetto.
    ' Se non compila, rinomina "PosMM" con il tuo campo reale.
    '=========================================================
    Private Function GetPosMM(n As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivNode) As Single
        ' PROVA 1 (la più probabile):
        Return CSng(n.Pos.OffsetMM)


        ' Se NON compila, sostituisci sopra con UNO dei tuoi nomi, ad esempio:
        ' Return CSng(n.OffsetMM)
        ' Return CSng(n.Xmm)
        ' Return CSng(n.PosizioneMM)
    End Function
    Private Sub ApplyWorldToScreenTransform(g As Graphics,
                                        rectWorld As RectangleF,
                                        view As FrameViewSettings,
                                        canvasSize As Size)

        g.ResetTransform()

        ' Porta rectWorld a origine
        g.TranslateTransform(-rectWorld.X, -rectWorld.Y)

        ' Zoom
        g.ScaleTransform(view.Zoom, view.Zoom)

        Dim worldWpx As Single = rectWorld.Width * view.Zoom
        Dim worldHpx As Single = rectWorld.Height * view.Zoom

        ' Mirror vista esterna
        If view.Vista = TipoVista.Esterna Then
            g.ScaleTransform(-1.0F, 1.0F)
            g.TranslateTransform(worldWpx, 0.0F)
        End If

        ' Centratura
        Dim offsetX As Single = (canvasSize.Width - worldWpx) / 2.0F
        Dim offsetY As Single = (canvasSize.Height - worldHpx) / 2.0F

        offsetX += view.PanWorldX * view.Zoom
        offsetY += view.PanWorldY * view.Zoom

        g.TranslateTransform(offsetX, offsetY)
    End Sub
    '========================================================
    ' QUOTE KIND (ordine stabile come DisegnaQuoteEsterne)
    '========================================================
    Private Enum QuoteTelaioKind
        LarghezzaNominale
        LarghezzaIngombro
        AltezzaNominale
        AltezzaIngombro
    End Enum

    Private Function TryGetQuoteTelaioByIndex(ctx As FrameGeometryContext,
                                         quoteIndex As Integer,
                                         ByRef kind As QuoteTelaioKind,
                                         ByRef valueMM As Integer) As Boolean

        valueMM = 0
        kind = QuoteTelaioKind.LarghezzaNominale

        If ctx Is Nothing Then Return False
        If quoteIndex < 0 Then Return False

        Dim rNom As RectangleF = ctx.RectTelaioNominale
        Dim rIng As RectangleF = ctx.RectIngombroTotale

        Const eps As Single = 0.01F
        Dim showIngombro As Boolean =
        (Math.Abs(rIng.Width - rNom.Width) > eps) OrElse
        (Math.Abs(rIng.Height - rNom.Height) > eps) OrElse
        (Math.Abs(rIng.X - rNom.X) > eps) OrElse
        (Math.Abs(rIng.Y - rNom.Y) > eps)

        ' Ordine identico a DisegnaQuoteEsterne:
        ' 0: Larghezza Nominale
        ' 1: (opz) Larghezza Ingombro
        ' poi:
        ' 2: Altezza Nominale  (se showIngombro=False)
        ' 3: (opz) Altezza Ingombro
        If Not showIngombro Then
            Select Case quoteIndex
                Case 0
                    kind = QuoteTelaioKind.LarghezzaNominale
                    valueMM = CInt(Math.Round(rNom.Width))
                    Return True
                Case 1
                    kind = QuoteTelaioKind.AltezzaNominale
                    valueMM = CInt(Math.Round(rNom.Height))
                    Return True
                Case Else
                    Return False
            End Select
        Else
            Select Case quoteIndex
                Case 0
                    kind = QuoteTelaioKind.LarghezzaNominale
                    valueMM = CInt(Math.Round(rNom.Width))
                    Return True
                Case 1
                    kind = QuoteTelaioKind.LarghezzaIngombro
                    valueMM = CInt(Math.Round(rIng.Width))
                    Return True
                Case 2
                    kind = QuoteTelaioKind.AltezzaNominale
                    valueMM = CInt(Math.Round(rNom.Height))
                    Return True
                Case 3
                    kind = QuoteTelaioKind.AltezzaIngombro
                    valueMM = CInt(Math.Round(rIng.Height))
                    Return True
                Case Else
                    Return False
            End Select
        End If
    End Function
    Private Sub SalvaMisureTelaioSuDb()
        If _modello Is Nothing Then Exit Sub

        Dim idUtente As String = SessioneUtente.UserId.ToString()
        If String.IsNullOrWhiteSpace(idUtente) Then Exit Sub

        If String.IsNullOrWhiteSpace(_modello.ElementoId) Then Exit Sub

        Dim connStr As String = GetConnString()

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
UPDATE ElementiInLavorazione
SET larghezza_mm = @w,
    altezza_mm   = @h,
    updated_at   = datetime('now')
WHERE id_usuario = @idu
  AND elemento_id = @eid;", conn)

                cmd.Parameters.AddWithValue("@w", _modello.LarghezzaMM)
                cmd.Parameters.AddWithValue("@h", _modello.AltezzaMM)
                cmd.Parameters.AddWithValue("@idu", idUtente)
                cmd.Parameters.AddWithValue("@eid", _modello.ElementoId)

                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    Private Sub SalvaTaglioZetaSuDb()

        If _modello Is Nothing Then Exit Sub

        Dim idUtente As String = SessioneUtente.UserId.ToString()
        If String.IsNullOrWhiteSpace(idUtente) Then Exit Sub

        If String.IsNullOrWhiteSpace(_modello.ElementoId) Then Exit Sub

        Dim connStr As String = GetConnString()

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            '=========================================================
            ' 1) SALVA TAGLIO ZETA NELLA TABELLA PRINCIPALE ELEMENTO
            '=========================================================
            Using cmd As New SQLiteCommand("
UPDATE ElementiInLavorazione
SET taglio_zeta_top_mm    = @tzt,
    taglio_zeta_right_mm  = @tzr,
    taglio_zeta_bottom_mm = @tzb,
    taglio_zeta_left_mm   = @tzl,
    updated_at = datetime('now')
WHERE id_usuario = @idu
  AND elemento_id = @eid;", conn)

                cmd.Parameters.AddWithValue("@tzt", _modello.TaglioZetaTopMM)
                cmd.Parameters.AddWithValue("@tzr", _modello.TaglioZetaRightMM)
                cmd.Parameters.AddWithValue("@tzb", _modello.TaglioZetaBottomMM)
                cmd.Parameters.AddWithValue("@tzl", _modello.TaglioZetaLeftMM)

                cmd.Parameters.AddWithValue("@idu", idUtente)
                cmd.Parameters.AddWithValue("@eid", _modello.ElementoId)

                cmd.ExecuteNonQuery()
            End Using


            '=========================================================
            ' 2) AGGIORNA STAGING LISTA TAGLIO BARRE (SOLO TELAIO)
            '    Aggiorna la colonna ZetaRefilataMM in base al lato
            '=========================================================
            Using cmd2 As New SQLiteCommand("
UPDATE ElementiInLavorazioneBarre
SET ZetaRefilataMM =
    CASE Lato
        WHEN 0 THEN @tzt   -- TOP
        WHEN 1 THEN @tzr   -- RIGHT
        WHEN 2 THEN @tzb   -- BOTTOM
        WHEN 3 THEN @tzl   -- LEFT
        ELSE ZetaRefilataMM
    END,
    UpdatedUtc = (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
WHERE UserId = @idu
  AND ElementoGuid = @eid
  AND Parte = 1
  AND Lato IN (0,1,2,3);", conn)

                cmd2.Parameters.AddWithValue("@tzt", _modello.TaglioZetaTopMM)
                cmd2.Parameters.AddWithValue("@tzr", _modello.TaglioZetaRightMM)
                cmd2.Parameters.AddWithValue("@tzb", _modello.TaglioZetaBottomMM)
                cmd2.Parameters.AddWithValue("@tzl", _modello.TaglioZetaLeftMM)

                cmd2.Parameters.AddWithValue("@idu", idUtente)
                cmd2.Parameters.AddWithValue("@eid", _modello.ElementoId)

                cmd2.ExecuteNonQuery()
            End Using

        End Using

    End Sub
    '========================================================
    ' Aggiorna OffsetMM di un DivNode nel JSON (NodeId)
    ' - deltaMM: quanto spostare (+/-)
    '========================================================
    Private Function UpdateDivOffsetInJson(existingJson As String,
                                           targetNodeId As Integer,
                                           deltaMM As Integer) As String

        If String.IsNullOrWhiteSpace(existingJson) Then Return existingJson
        If targetNodeId <= 0 OrElse deltaMM = 0 Then Return existingJson

        ' 1) Carico ROOT
        Dim root As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.Root =
            TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.LoadRoot(existingJson)

        If root Is Nothing OrElse
           root.Divisioni Is Nothing OrElse
           root.Divisioni.Items Is Nothing OrElse
           root.Divisioni.Items.Count = 0 Then
            Return existingJson
        End If

        ' 2) Trovo il nodo
        Dim node =
            root.Divisioni.Items.
            FirstOrDefault(Function(n) n IsNot Nothing AndAlso n.NodeId = targetNodeId)

        If node Is Nothing Then Return existingJson

        ' 3) Aggiorno Offset
        If node.Pos Is Nothing Then
            node.Pos = New TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivPos()
        End If

        node.Pos.OffsetMM += deltaMM

        ' 4) Salvo ROOT
        Return TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.SaveRoot(root)

    End Function
    '========================================================
    ' CTRL state
    '========================================================
    Private Sub FrmDettaglioElementoOfferta_KeyDown(sender As Object, e As KeyEventArgs) _
    Handles Me.KeyDown
        If e.KeyCode = Keys.ControlKey Then _ctrlActive = True
    End Sub

    Private Sub FrmDettaglioElementoOfferta_KeyUp(sender As Object, e As KeyEventArgs) _
    Handles Me.KeyUp

        If e.KeyCode <> Keys.ControlKey Then Return
        If Not _ctrlActive Then Return

        If _ctrlSelectedDivIds Is Nothing OrElse _ctrlSelectedDivIds.Count = 0 Then
            ResetCtrlState()
            Return
        End If

        Dim res = MessageBox.Show(
            "Vuoi rendere uguali le celle?",
            "Celle uguali",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If res = DialogResult.Yes Then
            If _ctrlKind = FrameGeometryContext.QuoteKind.Traverso Then
                EqualizzaSelezionati(JsonMontanteTraverso.DivType.TRAVERSO)
            ElseIf _ctrlKind = FrameGeometryContext.QuoteKind.Montante Then
                EqualizzaSelezionati(JsonMontanteTraverso.DivType.MONTANTE)
            End If
        End If

        ResetCtrlState()

    End Sub

    Private Sub ResetCtrlState()
        _ctrlActive = False
        _ctrlKind = Nothing
        If _ctrlSelectedDivIds IsNot Nothing Then _ctrlSelectedDivIds.Clear()
        picVistaInternaEsterna.Invalidate()
    End Sub
    Private Sub EqualizzaSelezionati(t As JsonMontanteTraverso.DivType)

        If _modello Is Nothing Then Exit Sub
        If _ctxLast Is Nothing Then Exit Sub

        Dim rootRect As RectangleF = _ctxLast.RectRootInterno
        If rootRect.Width <= 0 OrElse rootRect.Height <= 0 Then Exit Sub

        Dim root As JsonMontanteTraverso.Root = JsonMontanteTraverso.LoadRoot(_modello.DivisioniJson)
        If root Is Nothing OrElse root.Divisioni Is Nothing OrElse root.Divisioni.Items Is Nothing Then Exit Sub

        Dim axisX As Boolean = (t = JsonMontanteTraverso.DivType.MONTANTE)

        '========================================================
        ' 1) prendo SOLO selezionati di quel tipo
        '========================================================
        Dim selected As List(Of JsonMontanteTraverso.DivNode) =
        root.Divisioni.Items.
        Where(Function(n) n IsNot Nothing AndAlso
                          n.Enabled AndAlso
                          n.Type = t AndAlso
                          n.Pos IsNot Nothing AndAlso
                          _ctrlSelectedDivIds.Contains(n.NodeId)).
        ToList()

        If selected.Count < 2 Then Exit Sub

        '========================================================
        ' 2) bounds ROOT
        '========================================================
        Dim rootMin As Single = If(axisX, rootRect.Left, rootRect.Top)
        Dim rootMax As Single = If(axisX, rootRect.Right, rootRect.Bottom)
        Dim span As Single = rootMax - rootMin
        If span <= 0 Then Exit Sub

        '========================================================
        ' 3) helper: centro corrente sul ROOT (ratio+offset)
        '========================================================
        Dim GetCenter As Func(Of JsonMontanteTraverso.DivNode, Single) =
        Function(n)
            If axisX Then
                Return rootRect.Left + (rootRect.Width * CSng(n.Pos.Ratio)) + CSng(n.Pos.OffsetMM)
            Else
                Return rootRect.Top + (rootRect.Height * CSng(n.Pos.Ratio)) + CSng(n.Pos.OffsetMM)
            End If
        End Function

        '========================================================
        ' 4) ✅ FIX CHIAVE:
        '    Equalizza GLOBALE = tutti su ROOT:
        '    - CellIndex=0
        '    - Ratio ricalcolata sul ROOT usando il centro attuale
        '    - Offset azzerato
        '========================================================
        For Each n In selected
            Dim centerNow As Single = GetCenter(n)

            Dim ratioGlobal As Single = (centerNow - rootMin) / span
            ratioGlobal = CSng(Math.Max(0.01F, Math.Min(0.99F, ratioGlobal)))

            n.CellIndex = 0
            n.Pos.Ratio = ratioGlobal
            n.Pos.OffsetMM = 0
            n.Pos.Lock = JsonMontanteTraverso.LockMode.RATIO
            n.Pos.Axis = If(axisX, "X", "Y")
        Next

        '========================================================
        ' 5) gap = BMM (interno)
        '========================================================
        Dim GetGap As Func(Of JsonMontanteTraverso.DivNode, Single) =
        Function(n)
            If n Is Nothing OrElse n.Sezione Is Nothing Then Return 0.0F
            Return CSng(Math.Max(0, n.Sezione.BMM))
        End Function

        ' Ordine stabile (dopo conversione globale)
        selected = selected.OrderBy(Function(n) GetCenter(n)).ToList()

        '========================================================
        ' 6) celle uguali considerando i gap
        '========================================================
        Dim cellsCount As Integer = selected.Count + 1

        Dim totalGap As Single = 0.0F
        For Each n In selected
            totalGap += GetGap(n)
        Next

        Dim usable As Single = span - totalGap
        If usable <= 0 Then Exit Sub

        Dim cellLen As Single = usable / CSng(cellsCount)
        If cellLen < 5.0F Then Exit Sub

        '========================================================
        ' 7) nuovi centri: targetCenter = rootMin + i*cellLen + gapBefore + gap/2
        '    poi li trasformo in Ratio sul ROOT (Offset resta 0)
        '========================================================
        Dim accumGapBefore As Single = 0.0F

        For i As Integer = 0 To selected.Count - 1

            Dim n = selected(i)
            Dim gapI As Single = GetGap(n)
            Dim half As Single = gapI / 2.0F

            Dim targetCenter As Single =
            rootMin + (cellLen * CSng(i + 1)) + accumGapBefore + half

            ' clamp in base al mezzo spessore
            targetCenter = Math.Max(rootMin + half + 1.0F, Math.Min(rootMax - half - 1.0F, targetCenter))

            Dim ratioNew As Single = (targetCenter - rootMin) / span
            ratioNew = CSng(Math.Max(0.01F, Math.Min(0.99F, ratioNew)))

            n.Pos.Ratio = ratioNew
            n.Pos.OffsetMM = 0

            accumGapBefore += gapI
        Next

        ''========================================================
        ' 8) salvo UNA VOLTA
        '========================================================
        _modello.DivisioniJson = JsonMontanteTraverso.SaveRoot(root)

        SalvaDivisioniSuDb()

        ' ✅ STEP 1: serve la view (FrameViewSettings) in questo punto
        Dim view As FrameViewSettings = GetViewSettingsCorrente()

        ' ✅ STEP 1: debug segmenti reali (NO DB)
        Dim svc As New CutListStagingService(GetConnString())
        svc.DebugPrintDivSegments(_ctxLast, CInt(view.Vista))

        _autoZoomDone = False
        picVistaInternaEsterna.Invalidate()

    End Sub

    Private Function UpdateDivCellIndexInJson(existingJson As String,
                                          targetNodeId As Integer,
                                          newCellIndex As Integer) As String

        Dim r = JsonMontanteTraverso.LoadRoot(existingJson)
        If r Is Nothing OrElse r.Divisioni Is Nothing OrElse r.Divisioni.Items Is Nothing Then
            Return existingJson
        End If

        Dim n = r.Divisioni.Items.
        FirstOrDefault(Function(x) x IsNot Nothing AndAlso x.NodeId = targetNodeId)

        If n Is Nothing Then Return existingJson

        n.CellIndex = Math.Max(0, newCellIndex)

        Return JsonMontanteTraverso.SaveRoot(r)

    End Function
    '========================================================
    ' HaSpazioPerSpostamentoDiv (V3.1 - micro gap 0,005mm)
    ' - Simula lo spostamento nel JSON (OffsetMM)
    ' - Ricostruisce le leaf interne (B) + leaf esterne (A) in parallelo
    ' - Verifica lo spazio RESIDUO nella cella target (sx/dx o su/giu)
    '   sia su interno che su esterno
    '
    ' NOTE:
    ' - Centro divisione calcolato su rInt/rExt (CELLA), NON su RectRoot*
    '   pos = r.Left + r.Width*ratio + offset
    '========================================================
    Private Function HaSpazioPerSpostamentoDiv(divNodeId As Integer,
                                          deltaOffsetMM As Integer,
                                          ByRef reason As String) As Boolean
        reason = ""

        If _ctxLast Is Nothing Then
            reason = "Contesto non disponibile."
            Return False
        End If
        If divNodeId <= 0 Then
            reason = "Divisione non valida."
            Return False
        End If
        If deltaOffsetMM = 0 Then Return True

        '-------------------------
        ' PARAMETRI BLOCCO
        '-------------------------
        Const epsClamp As Single = 0.005F      ' ✅ micro sicurezza
        Const margineMinMM As Single = 0.005F  ' ✅ permette quasi contatto (non 10mm!)
        Const eps As Single = 0.0001F          ' eps tecnico per split esterno

        '-------------------------
        ' 1) Simula JSON spostato
        '-------------------------
        Dim jsonOld As String = If(_modello.DivisioniJson, "")
        Dim jsonSim As String = UpdateDivOffsetInJson(jsonOld, divNodeId, deltaOffsetMM)

        Try
            '========================================================
            ' 2) Leggo nodi dal JSON (ordine STABILE come ApplyDivisionToCells)
            '========================================================
            Dim nodes As List(Of DivNode) = JsonMontanteTraverso.GetNodes(If(jsonSim, ""))
            If nodes Is Nothing Then nodes = New List(Of DivNode)()

            nodes = nodes.
            Where(Function(d) d IsNot Nothing AndAlso d.Enabled AndAlso d.Pos IsNot Nothing AndAlso d.Sezione IsNot Nothing).
            OrderBy(Function(d)
                        Dim dt As DateTime
                        If Not String.IsNullOrWhiteSpace(d.CreatedUtc) AndAlso DateTime.TryParse(d.CreatedUtc, dt) Then
                            Return dt
                        End If
                        Return DateTime.MinValue
                    End Function).
            ThenBy(Function(d) d.NodeId).
            ToList()

            '========================================================
            ' 3) Setup: tree interno + lista foglie esterne parallela
            '========================================================
            Dim tmpTree As New DivisioniCellsTree()
            tmpTree.Reset(_ctxLast.RectRootInterno)

            Dim leavesExt As New List(Of RectangleF)()
            If _ctxLast.RectRootEsterno.Width > 0 AndAlso _ctxLast.RectRootEsterno.Height > 0 Then
                leavesExt.Add(_ctxLast.RectRootEsterno)
            Else
                leavesExt.Add(_ctxLast.RectRootInterno) ' fallback
            End If

            ' Provider spessori reali A/B
            Dim repo As New ProfiliRepository(GetConnString())

            '========================================================
            ' 4) Applico split in sequenza e quando incontro divNodeId controllo lo SPAZIO
            '========================================================
            For Each n In nodes

                Dim leavesInt As List(Of DivCell) = tmpTree.GetLeafCells()
                If leavesInt Is Nothing OrElse leavesInt.Count = 0 Then
                    reason = "Leaf interne non disponibili."
                    Return False
                End If

                Dim idx As Integer = n.CellIndex
                If idx < 0 OrElse idx >= leavesInt.Count Then
                    reason = $"CellIndex fuori range (NodeId={n.NodeId}, CellIndex={n.CellIndex}, LeavesInt={leavesInt.Count})."
                    Return False
                End If
                If idx < 0 OrElse idx >= leavesExt.Count Then
                    reason = $"CellIndex fuori range su esterno (NodeId={n.NodeId}, CellIndex={n.CellIndex}, LeavesExt={leavesExt.Count})."
                    Return False
                End If

                Dim leafInt As DivCell = leavesInt(idx)
                If leafInt Is Nothing OrElse Not leafInt.IsLeaf() Then
                    reason = $"Leaf interna non valida (NodeId={n.NodeId})."
                    Return False
                End If

                Dim rInt As RectangleF = leafInt.RectMM
                If rInt.Width <= 0 OrElse rInt.Height <= 0 Then
                    reason = $"Rect interno invalido (NodeId={n.NodeId})."
                    Return False
                End If

                Dim rExt As RectangleF = leavesExt(idx)
                If rExt.Width <= 0 OrElse rExt.Height <= 0 Then rExt = rInt ' fallback sicuro

                Dim isMontante As Boolean = (n.Type = JsonMontanteTraverso.DivType.MONTANTE)

                '-------------------------
                ' Spessori A/B REALI (DB) con fallback JSON
                '-------------------------
                Dim profId As Integer = 0
                If n.Sezione IsNot Nothing AndAlso n.Sezione.Profilo IsNot Nothing Then
                    profId = n.Sezione.Profilo.ProfiloId
                End If

                Dim aExt As Single = 0.0F  ' A = esterno
                Dim bInt As Single = 0.0F  ' B = interno

                If profId > 0 Then
                    Dim mis As ProfiloMisure = repo.GetMisure(profId)
                    If mis IsNot Nothing Then
                        aExt = CSng(Math.Max(2, Math.Round(mis.SpessoreEsternoMM)))
                        bInt = CSng(Math.Max(2, Math.Round(mis.SpessoreInternoMM)))
                    End If
                End If

                If aExt <= 0 OrElse bInt <= 0 Then
                    aExt = CSng(Math.Max(2, n.Sezione.AMM))
                    bInt = CSng(Math.Max(2, n.Sezione.BMM))
                End If

                '========================================================
                ' ✅ CENTRO COERENTE con ApplyDivisionToCells: SU CELLA TARGET
                '   pos = r.Left + r.Width*ratio + offset
                '========================================================
                Dim ratioCell As Single = CSng(n.Pos.Ratio)
                Dim off As Single = CSng(n.Pos.OffsetMM)

                Dim centerInt As Single
                Dim centerExt As Single

                If isMontante Then
                    centerInt = rInt.Left + (rInt.Width * ratioCell) + off
                    centerExt = rExt.Left + (rExt.Width * ratioCell) + off
                Else
                    centerInt = rInt.Top + (rInt.Height * ratioCell) + off
                    centerExt = rExt.Top + (rExt.Height * ratioCell) + off
                End If

                '========================================================
                ' ✅ CLAMP MICRO (0,005 mm) basato su metà spessore (A/B)
                ' - evita uscita dal bordo
                ' - elimina il "blocco 1mm"
                '========================================================
                If isMontante Then
                    Dim minInt As Single = rInt.Left + (bInt / 2.0F) + epsClamp
                    Dim maxInt As Single = rInt.Right - (bInt / 2.0F) - epsClamp
                    centerInt = Math.Max(minInt, Math.Min(maxInt, centerInt))

                    Dim minExt As Single = rExt.Left + (aExt / 2.0F) + epsClamp
                    Dim maxExt As Single = rExt.Right - (aExt / 2.0F) - epsClamp
                    centerExt = Math.Max(minExt, Math.Min(maxExt, centerExt))
                Else
                    Dim minInt As Single = rInt.Top + (bInt / 2.0F) + epsClamp
                    Dim maxInt As Single = rInt.Bottom - (bInt / 2.0F) - epsClamp
                    centerInt = Math.Max(minInt, Math.Min(maxInt, centerInt))

                    Dim minExt As Single = rExt.Top + (aExt / 2.0F) + epsClamp
                    Dim maxExt As Single = rExt.Bottom - (aExt / 2.0F) - epsClamp
                    centerExt = Math.Max(minExt, Math.Min(maxExt, centerExt))
                End If

                '========================================================
                ' ✅ CHECK SPAZIO SOLO per il nodo che stai spostando
                '========================================================
                If n.NodeId = divNodeId Then

                    If isMontante Then
                        Dim leftInt As Single = (centerInt - (bInt / 2.0F)) - rInt.Left
                        Dim rightInt As Single = rInt.Right - (centerInt + (bInt / 2.0F))

                        Dim leftExt As Single = (centerExt - (aExt / 2.0F)) - rExt.Left
                        Dim rightExt As Single = rExt.Right - (centerExt + (aExt / 2.0F))

                        If leftInt < margineMinMM OrElse rightInt < margineMinMM OrElse leftExt < margineMinMM OrElse rightExt < margineMinMM Then
                            reason =
                            $"Spazio insufficiente per MONTANTE (NodeId={divNodeId})." & vbCrLf &
                            $"Interno: left={leftInt:0.000} right={rightInt:0.000} (B={bInt:0})" & vbCrLf &
                            $"Esterno: left={leftExt:0.000} right={rightExt:0.000} (A={aExt:0})"
                            Return False
                        End If
                    Else
                        Dim topInt As Single = (centerInt - (bInt / 2.0F)) - rInt.Top
                        Dim botInt As Single = rInt.Bottom - (centerInt + (bInt / 2.0F))

                        Dim topExt As Single = (centerExt - (aExt / 2.0F)) - rExt.Top
                        Dim botExt As Single = rExt.Bottom - (centerExt + (aExt / 2.0F))

                        If topInt < margineMinMM OrElse botInt < margineMinMM OrElse topExt < margineMinMM OrElse botExt < margineMinMM Then
                            reason =
                            $"Spazio insufficiente per TRAVERSO (NodeId={divNodeId})." & vbCrLf &
                            $"Interno: top={topInt:0.000} bottom={botInt:0.000} (B={bInt:0})" & vbCrLf &
                            $"Esterno: top={topExt:0.000} bottom={botExt:0.000} (A={aExt:0})"
                            Return False
                        End If
                    End If

                End If

                '========================================================
                ' 5) Split INTERNO (tree) con B (locale su leaf)
                '========================================================
                Dim localRatio As Single
                If isMontante Then
                    localRatio = (centerInt - rInt.Left) / Math.Max(1.0F, rInt.Width)
                Else
                    localRatio = (centerInt - rInt.Top) / Math.Max(1.0F, rInt.Height)
                End If
                localRatio = CSng(Math.Max(0.0001F, Math.Min(0.9999F, localRatio)))

                tmpTree.SplitCellByDivision(leafInt, n.Type, localRatio, bInt)

                '========================================================
                ' 6) Split ESTERNO (lista) con A (coerente con ApplyDivisionToCells)
                '========================================================
                If isMontante Then
                    Dim xLeft As Single = centerExt - (aExt / 2.0F)
                    Dim xRight As Single = centerExt + (aExt / 2.0F)

                    Dim leftW As Single = xLeft - rExt.Left
                    Dim rightW As Single = rExt.Right - xRight

                    If leftW > eps AndAlso rightW > eps Then
                        Dim rL As New RectangleF(rExt.Left, rExt.Top, leftW, rExt.Height)
                        Dim rR As New RectangleF(xRight, rExt.Top, rightW, rExt.Height)
                        leavesExt(idx) = rL
                        leavesExt.Insert(idx + 1, rR)
                    End If
                Else
                    Dim yTop As Single = centerExt - (aExt / 2.0F)
                    Dim yBot As Single = centerExt + (aExt / 2.0F)

                    Dim topH As Single = yTop - rExt.Top
                    Dim botH As Single = rExt.Bottom - yBot

                    If topH > eps AndAlso botH > eps Then
                        Dim rT As New RectangleF(rExt.Left, rExt.Top, rExt.Width, topH)
                        Dim rB As New RectangleF(rExt.Left, yBot, rExt.Width, botH)
                        leavesExt(idx) = rT
                        leavesExt.Insert(idx + 1, rB)
                    End If
                End If

            Next

            Return True

        Catch ex As Exception
            reason = "Errore nella simulazione: " & ex.Message
            Return False
        End Try
    End Function

    '========================================================
    ' STEP 1: evita NullReference su CellsJson
    ' - garantisce che Fill e Anta esistano sempre
    '========================================================
    Private Sub EnsureCellItemDefaults(ByVal it As TS_SOFTWARE.CellsJson.JsonCellsContent.CellItem)

        If it Is Nothing Then Exit Sub

        If it.Fill Is Nothing Then
            it.Fill = New TS_SOFTWARE.CellsJson.JsonCellsContent.FillSpec With {
                .Kind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.NONE,
                .VetroId = 0,
                .FermavetroId = 0,
                .GuarnizioneId = 0,
                .PannelloId = 0,
                .SpessorePannelloMM = 0
            }
        End If

        If it.Anta Is Nothing Then
            it.Anta = New TS_SOFTWARE.CellsJson.JsonCellsContent.AntaSpec With {
                .Apertura = TS_SOFTWARE.CellsJson.JsonCellsContent.AperturaKind.NONE,
                .ManoDestra = True,
                .FerramentaMarchioId = 0,
                .FerramentaModelloId = 0,
                .ManigliaId = 0,
                .ManigliaColoreId = 0,
                .InglesinaEnabled = False,
                .InglesinaId = 0
            }
        End If

    End Sub
    '=========================================================
    ' FORM CLOSED
    ' - Pulizia completa staging (Vetri + Barre)
    ' - NON deve mai bloccare la chiusura del form
    '=========================================================
    Private Sub FrmDettaglioElementoOfferta_FormClosed(
    sender As Object,
    e As FormClosedEventArgs) _
Handles Me.FormClosed

        Try
            Dim connStr As String = GetConnString()

            If String.IsNullOrWhiteSpace(connStr) Then Exit Sub

            Dim svc As New CutListStagingService(connStr)

            Dim userId As String = ""
            Try
                userId = SessioneUtente.UserId.ToString()
            Catch
                userId = ""
            End Try

            If Not String.IsNullOrWhiteSpace(userId) Then
                svc.ClearAllForUser(userId)
            End If

        Catch
            ' IMPORTANTE:
            ' Non deve MAI bloccare la chiusura del form
            ' anche se DB non disponibile
        End Try

    End Sub

    '=========================================================
    ' STAGING BARRE - solo telaio (4 lati)
    ' - chiamata UNA volta in Load (non nel Paint)
    '=========================================================
    '=========================================================
    ' REBUILD ALL STAGING
    ' Punto unico che aggiorna TUTTO: vetri + barre telaio +
    ' divisioni + ante. Chiamare ogni volta che cambia
    ' qualcosa (quote, JSON celle, vetro, anta, div, acc).
    '=========================================================
    Private Sub RebuildAllStaging()

        If _modello Is Nothing OrElse _orchestrator Is Nothing Then Exit Sub

        Try
            Dim connStr As String = GetConnString()
            If String.IsNullOrWhiteSpace(connStr) Then Exit Sub

            Dim svc As New CutListStagingService(connStr)

            '================================================
            ' Build ctx con celle + div (come nel Paint)
            '================================================
            Dim input As FrameInput = _orchestrator.MapToInputPub(_modello)
            If input Is Nothing Then Exit Sub

            Dim ctx As FrameGeometryContext = _orchestrator.Builder.Build(input)
            If ctx Is Nothing Then Exit Sub

            EnsureCellsTree(ctx)
            Dim vistaNow As TipoVista = If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)
            ApplyDivisionToCells(ctx, vistaNow)
            _ctxLast = ctx

            '================================================
            ' Parametri comuni
            '================================================
            Dim userId As String = ""
            Try : userId = SessioneUtente.UserId.ToString() : Catch : End Try
            If String.IsNullOrWhiteSpace(userId) Then Exit Sub

            Dim elementoGuid As String = If(_modello.ElementoId, "")
            If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub

            Dim origine As String = "CATALOGO"
            Try : origine = _modello.Origine.ToString() : Catch : End Try

            Dim offerItemId As Integer? = Nothing
            Dim vista As Integer = If(rbVistaEsterna.Checked, 1, 0)

            '================================================
            ' 1) VETRI
            '================================================
            svc.RebuildVetri(userId, elementoGuid, origine, offerItemId, vista, ctx, _modello)

            '================================================
            ' 2) BARRE TELAIO + DIVISIONI (montanti/traversi)
            '================================================
            svc.RebuildBarre_TelaioOnly(userId, elementoGuid, origine, offerItemId, vista, ctx, _modello)
            svc.RebuildBarre_TelaioPlusDiv(userId, elementoGuid, origine, offerItemId, vista, ctx, _modello)

            '================================================
            ' 3) PROFILI ANTE
            '================================================
            svc.RebuildBarre_Ante(userId, elementoGuid, origine, offerItemId, vista, ctx, _modello)

            '================================================
            ' 4) FERMAVETRI
            '================================================
            svc.RebuildFermavetro(userId, elementoGuid, origine, offerItemId, vista, ctx, _modello)

        Catch ex As Exception
            Debug.WriteLine("[RebuildAllStaging ERROR] " & ex.Message)
        End Try

    End Sub

    Private Sub RebuildStagingBarre_Telaio()

        If _modello Is Nothing OrElse _orchestrator Is Nothing Then Exit Sub

        Try
            Dim connStr As String = GetConnString()
            Dim svc As New CutListStagingService(connStr)

            ' 1) Map modello -> input
            Dim input As FrameInput = _orchestrator.MapToInputPub(_modello)
            If input Is Nothing Then Exit Sub

            ' 2) Build ctx (WORLD mm) - solo calcolo
            Dim ctx As FrameGeometryContext = _orchestrator.Builder.Build(input)
            If ctx Is Nothing Then Exit Sub

            ' 3) Parametri base
            Dim userId As String = SessioneUtente.UserId.ToString()

            ' ElementoGuid: usa ElementoId (nel tuo progetto è la chiave runtime)
            Dim elementoGuid As String = If(_modello.ElementoId, "")
            If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub

            Dim origine As String = "CATALOGO"
            Try
                ' se Origine è enum, lo trasformo in testo
                origine = _modello.Origine.ToString()
            Catch
                origine = "CATALOGO"
            End Try

            Dim offerItemId As Integer? = Nothing  ' per ora non usato
            Dim vista As Integer = If(rbVistaEsterna.Checked, 1, 0)

            ' 4) Rigenera SOLO 4 barre telaio nello staging
            svc.RebuildBarre_TelaioOnly(
            userId:=userId,
            elementoGuid:=elementoGuid,
            origine:=origine,
            offerItemId:=offerItemId,
            vista:=vista,
            ctx:=ctx,
            modello:=_modello
        )

        Catch ex As Exception
            MessageBox.Show("Errore staging barre (telaio): " & ex.Message,
                        "Staging Barre",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try

    End Sub
    '=========================================================
    ' STAGING BARRE - telaio + montanti/traversi (reali)
    ' - chiamala dopo INSERT/UPDATE/DELETE divisioni
    ' - ✅ ORA: prima costruisce CELLE+DIV nel ctx (come nel Paint)
    '=========================================================
    Private Sub RebuildStagingBarre_TelaioPlusDiv()

        If _modello Is Nothing OrElse _orchestrator Is Nothing Then Exit Sub

        Try
            Dim connStr As String = GetConnString()
            If String.IsNullOrWhiteSpace(connStr) Then Exit Sub

            Dim svc As New CutListStagingService(connStr)

            ' 1) Map modello -> input
            Dim input As FrameInput = _orchestrator.MapToInputPub(_modello)
            If input Is Nothing Then Exit Sub

            ' 2) Build ctx (WORLD mm)
            Dim ctx As FrameGeometryContext = _orchestrator.Builder.Build(input)
            If ctx Is Nothing Then Exit Sub

            '=====================================================
            ' ✅ FONDAMENTALE:
            ' prima dello staging devo costruire CELLE + DIV nel ctx,
            ' come fai nel Paint, altrimenti le geometrie/len DIV non esistono.
            '=====================================================
            EnsureCellsTree(ctx)

            Dim vistaNow As TipoVista = If(rbVistaEsterna.Checked, TipoVista.Esterna, TipoVista.Interna)
            ApplyDivisionToCells(ctx, vistaNow)

            ' (opzionale) tengo allineato anche il ctx globale
            _ctxLast = ctx

            ' 3) Parametri base
            Dim userId As String = ""
            Try : userId = SessioneUtente.UserId.ToString() : Catch : userId = "" : End Try
            If String.IsNullOrWhiteSpace(userId) Then Exit Sub

            Dim elementoGuid As String = If(_modello.ElementoId, "")
            If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub

            Dim origine As String = "CATALOGO"
            Try : origine = _modello.Origine.ToString() : Catch : origine = "CATALOGO" : End Try

            Dim offerItemId As Integer? = Nothing
            Dim vista As Integer = If(rbVistaEsterna.Checked, 1, 0)

            '=====================================================
            ' ✅ STEP A: aggiorna SEMPRE le 4 barre del TELAIO
            '=====================================================
            svc.RebuildBarre_TelaioOnly(
            userId:=userId,
            elementoGuid:=elementoGuid,
            origine:=origine,
            offerItemId:=offerItemId,
            vista:=vista,
            ctx:=ctx,
            modello:=_modello
        )

            '=====================================================
            ' ✅ STEP B: aggiorna DIV (montanti/traversi)
            ' (questa routine deve cancellare e reinserire SOLO le righe DIV)
            '=====================================================
            svc.RebuildBarre_TelaioPlusDiv(
            userId:=userId,
            elementoGuid:=elementoGuid,
            origine:=origine,
            offerItemId:=offerItemId,
            vista:=vista,
            ctx:=ctx,
            modello:=_modello
        )

            '=====================================================
            ' STEP C: profili ante (Parte=4)
            '=====================================================
            svc.RebuildBarre_Ante(
            userId:=userId,
            elementoGuid:=elementoGuid,
            origine:=origine,
            offerItemId:=offerItemId,
            vista:=vista,
            ctx:=ctx,
            modello:=_modello
        )

            '=====================================================
            ' STEP D: fermavetri
            '=====================================================
            svc.RebuildFermavetro(
            userId:=userId,
            elementoGuid:=elementoGuid,
            origine:=origine,
            offerItemId:=offerItemId,
            vista:=vista,
            ctx:=ctx,
            modello:=_modello
        )

        Catch ex As Exception
            MessageBox.Show("Errore staging barre (telaio+div): " & ex.Message,
                        "Staging Barre",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub TableLayoutPanel1_Paint(sender As Object, e As PaintEventArgs) Handles TableLayoutPanel1.Paint

    End Sub
End Class
