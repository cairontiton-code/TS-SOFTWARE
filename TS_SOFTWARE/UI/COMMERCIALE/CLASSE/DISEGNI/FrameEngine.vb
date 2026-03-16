Option Strict On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports TS_SOFTWARE.TS_SOFTWARE.DivisioniJson
Imports TS_SOFTWARE.TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso
Imports TS_SOFTWARE.FrameGeometryContext
Imports TS_SOFTWARE.AntaEngine

'=========================================================
' TS_SOFTWARE - STRUTTURA COMPLETA (SKELETON) DISEGNO TELAIO
'---------------------------------------------------------
' SCOPO:
' - MODEL (dati) -> INPUT (pulito) -> GEOMETRIA (mm) -> RENDER (pixel)
' - Supporta oggi: 5 TelaiTipi (preset) + domani trapezio/arco ecc.
' - Lati indipendenti: Top/Bottom/Left/Right con Mode + ProfiloId
' - Profili: spessore interno + spessore esterno + zeta (dal DB)
' - Colori: fill/border interno + fill/border esterno (dal DB)
' - Rettangoli base:
'   1) RectRootInterno
'   2) RectTelaioNominale
'   3) RectTelaioConZeta
'   4) RectIngombroTotale
'   5) RectLimiteQuote
'=========================================================

'=========================
' VIEW: interna / esterna
'=========================
Public Enum TipoVista
    Interna = 0
    Esterna = 1
End Enum

'=========================
' LATO telaio
'=========================
Public Enum LatoTelaio
    Top = 0
    Right = 1
    Bottom = 2
    Left = 3
End Enum

'=========================================================
' FRAME TYPE (PRESET) - coerente con tabella TelaiTipi.id
'=========================================================
Public Enum FrameType
    TF01_STD45 = 1
    TF02_45_INT90 = 2
    TF03_45_EST90 = 3
    TF04_90_TRAV_INT = 4
    TF05_90_MON_INT = 5
End Enum
'=========================
' SMUSSO / GIUNZIONE AGLI ANGOLI
'=========================
Public Enum CornerCut
    Mitra45 = 0      ' taglio a 45°
    Battuta90 = 1    ' taglio a 90° (butt joint)
End Enum

'=========================================================
' SIDE MODE (lavorazione di UN LATO)
'=========================================================
Public Enum SideMode
    Taglio45 = 0
    Taglio90Interno = 1
    Taglio90Esterno = 2
    Soglia90Interna = 3
    Soglia90Esterna = 4
End Enum

'=========================================================
' INPUT MINIMO per costruire geometria (derivato da ModelloElemento)
'=========================================================
Public Class FrameInput
    Public Property LarghezzaMM As Integer
    Public Property AltezzaMM As Integer

    ' Preset telaio (FK -> TelaiTipi.id)
    Public Property FrameTypeId As Integer

    ' Lati (mode + profilo)
    Public Property TopMode As SideMode
    Public Property TopProfiloId As Integer

    Public Property RightMode As SideMode
    Public Property RightProfiloId As Integer

    Public Property BottomMode As SideMode
    Public Property BottomProfiloId As Integer

    Public Property LeftMode As SideMode
    Public Property LeftProfiloId As Integer

    ' Colori selezionati (due facce)
    Public Property ColoreInternoId As Integer
    Public Property ColoreEsternoId As Integer

    ' Sporgenza totale accoppiatori per lato (somma catena) - WORLD/mm
    Public Property AccTopMM As Integer
    Public Property AccRightMM As Integer
    Public Property AccBottomMM As Integer
    Public Property AccLeftMM As Integer

    ' Ordine inserimento accoppiatori (0 = non presente)
    Public Property AccTopOrd As Integer
    Public Property AccRightOrd As Integer
    Public Property AccBottomOrd As Integer
    Public Property AccLeftOrd As Integer
    '========================================================
    ' Accoppiatori: ID profilo selezionato per lato
    '========================================================
    Public Property AccTopProfiloId As Integer
    Public Property AccRightProfiloId As Integer
    Public Property AccBottomProfiloId As Integer
    Public Property AccLeftProfiloId As Integer
    Public Property AccTopJson As String
    Public Property AccRightJson As String
    Public Property AccBottomJson As String
    Public Property AccLeftJson As String

    '========================================================
    ' Divisioni (Montanti/Traversi) - JSON
    '========================================================
    Public Property DivisioniJson As String


End Class

'=========================================================
' MISURE PROFILO (lette dal DB)
'=========================================================
Public Class ProfiloMisure

    Public Property ProfiloId As Integer

    Public Property SpessoreEsternoMM As Integer
    Public Property SpessoreInternoMM As Integer

    Public Property HasZeta As Boolean
    Public Property ZetaMM As Integer

    Public Property I As Integer
    Public Property J As Integer
    Public Property K As Integer

End Class

'=========================================================
' STILE COLORE (interno/esterno) - dal DB
'=========================================================
Public Class FrameColorStyle
    Public Property BorderInterno As Color
    Public Property FillInterno As Color
    Public Property BorderEsterno As Color
    Public Property FillEsterno As Color
End Class

'=========================================================
' SETTINGS DI VISTA (non geometria)
'=========================================================
Public Class FrameViewSettings
    Public Property HoverAntaCellIndex As Integer = -1
    Public Property HoverAntaModuleIndex As Integer = -1
    Public Property HoverAntaLato As AntaLatoHover = AntaLatoHover.None
    Public Property HoverVetroCellIndex As Integer = -1
    Public Property HoverAntaVetroCellIndex As Integer = -1
    Public Property HoverAntaVetroModuleIndex As Integer = -1
    Public Property HoverAntaFermavetroCell As Integer = -1
    Public Property HoverAntaFermavetroModule As Integer = -1
    Public Property HoverAntaFermavetroLato As Integer = 0
    Public Property HoverFermavetroCell As Integer = -1
    Public Property HoverFermavetroLato As Integer = 0
    Public Property MouseScreenPt As Point = Point.Empty

    Public Property HoverManigliaCellIndex As Integer = -1
    Public Property HoverManigliaModuleIndex As Integer = -1

    Public Property HoverScambioCellIndex As Integer = -1
    Public Property HoverScambioModuleIndex As Integer = -1


    '========================================================
    ' TAGLIO ZETA (mm) - usato dal renderer per disegnare il taglio
    '========================================================
    Public Property TaglioZetaTopMM As Integer = -1
    Public Property TaglioZetaRightMM As Integer = -1
    Public Property TaglioZetaBottomMM As Integer = -1
    Public Property TaglioZetaLeftMM As Integer = -1
    ' Indice quota sotto mouse (-1 = nessuna) - usato dal renderer (quote box)
    Public Property HoverQuoteIndex As Integer = -1


    ' Lato selezionato con click (Nothing = nessuno)
    Public Property SelectedLato As Nullable(Of LatoTelaio) = Nothing

    ' Lato attualmente in hover (Nothing = nessun hover)
    Public Property HoverLato As Nullable(Of LatoTelaio) = Nothing

    ' Accoppiatore in hover (Nothing = nessun hover)
    Public Property HoverAccLato As Nullable(Of LatoTelaio) = Nothing

    ' Accoppiatore selezionato (click) - opzionale
    Public Property SelectedAccLato As Nullable(Of LatoTelaio) = Nothing

    Public Property Vista As TipoVista = TipoVista.Interna

    ' Zoom/Pan (WORLD -> SCREEN)
    Public Property Zoom As Single = 1.0F
    Public Property PanWorldX As Single = 0.0F
    Public Property PanWorldY As Single = 0.0F

    ' Spessore penna (pixel) per rendering
    Public Property SpessoreBordoPx As Single = 1.2F

    ' Stile colori già risolto (dal DB) - pronto all'uso
    Public Property Colori As FrameColorStyle = New FrameColorStyle()

    ' True quando il mouse è sopra la ROOT (zona interna)
    Public Property HoverRoot As Boolean = False
    ' Accoppiatore in hover: indice nodo ( -1 = nessuno )
    Public Property HoverAccNodeIndex As Integer = -1

    ' Accoppiatore selezionato: indice nodo ( -1 = nessuno )
    Public Property SelectedAccNodeIndex As Integer = -1
    ' Divisioni in hover: indice nodo (-1 = nessuno)
    Public Property HoverDivNodeIndex As Integer = -1

    ' Divisione selezionata: indice nodo (-1 = nessuna)
    Public Property SelectedDivNodeIndex As Integer = -1
    ' Cella in hover: indice in ctx.Celle (-1 = nessuna)
    Public Property HoverCellIndex As Integer = -1

    ' Indice della cella selezionata con click (per inserire traversi/montanti)
    Public Property SelectedCellIndex As Integer = -1


End Class


'=========================================================
' LATO RISOLTO (mode + profilo + misure) - utile al builder
'=========================================================
Public Class FrameSideResolved

    Public Property Lato As LatoTelaio
    Public Property Mode As SideMode
    Public Property ProfiloId As Integer
    Public Property Misure As ProfiloMisure

    ' Smussi del lato (ai due estremi)
    Public Property CutStart As CornerCut
    Public Property CutEnd As CornerCut

    '=====================================================
    ' COMODITÀ:
    ' A = spessore esterno (vista esterna)
    ' B = spessore interno (vista interna)
    '=====================================================
    Public ReadOnly Property A As Integer
        Get
            If Misure Is Nothing Then Return 0
            Return Misure.SpessoreEsternoMM
        End Get
    End Property

    Public ReadOnly Property B As Integer
        Get
            If Misure Is Nothing Then Return 0
            Return Misure.SpessoreInternoMM
        End Get
    End Property

End Class


'=========================================================
' CONTEXTO GEOMETRICO (tutto in WORLD/mm)
'=========================================================
Public Class FrameGeometryContext
    '=========================================================
    ' ANTE DA DISEGNARE
    '=========================================================
    Public Property AnteInputs As List(Of AntaInput)
    Public Property HoverVetroIndex As Integer = -1
    Public Property HoverFermavetroIndex As Integer = -1
    Public Property HoverFermavetroLato As Integer = 0

    '=========================================
    ' QUOTE HIT (SCREEN) - per hover/click
    '=========================================
    Public Enum QuoteKind
        NominaleLarghezza
        NominaleAltezza
        TotaleLarghezza   ' include Zeta/Acc (ingombro)
        TotaleAltezza

        '--- NUOVI (step 1): quote divisioni
        Montante
        Traverso

        '--- Larghezza singola anta (lane 0 quando >= 2 ante)
        AntaLarghezza
    End Enum
    Public Class AntaVetroHit
        Public Property CellIndex As Integer
        Public Property ModuleIndex As Integer
        Public Property RectScreen As RectangleF
        Public Property VetroId As Integer
        Public Property CellWMm As Integer
        Public Property CellHMm As Integer
        Public Property ConnStr As String = ""
    End Class
    Public Class AntaScambioHit
        Public Property CellIndex As Integer
        Public Property ModuleIndex As Integer
        Public Property RectScreen As RectangleF
    End Class

    Public Property AntaScambioHits As List(Of AntaScambioHit)


    Public Property AntaVetroHits As List(Of AntaVetroHit)
    Public Class AntaFermavetroHit
        Public Property CellIndex As Integer
        Public Property ModuleIndex As Integer
        Public Property Lato As Integer
        Public Property RectScreen As RectangleF
    End Class
    Public Property AntaFermavetroHits As List(Of AntaFermavetroHit)
    Public Class HandleHit
        Public Property CellIndex As Integer
        Public Property ModuleIndex As Integer
        Public Property RectScreen As RectangleF
    End Class

    Public Property HandleHits As List(Of HandleHit)

    Public Class QuoteHit
        Public Property BoundsScreen As RectangleF
        Public Property Kind As QuoteKind
        Public Property ValueMM As Integer

        '--- NUOVO (per Montante / Traverso)
        Public Property TargetDivNodeId As Integer   ' 0 = quote telaio

        '--- NUOVO (per AntaLarghezza)
        Public Property CellIndex As Integer = -1
        Public Property ModuleIndex As Integer = -1
    End Class


    ' Lista hit completa (non solo rect)
    Public Property QuoteHits As New List(Of QuoteHit)()

    ' Indice quota sotto mouse (-1 = nessuna)


    ' Accoppiatore totale per lato (STEP 1) - per hit test
    Public Property PathAccTop As GraphicsPath
    Public Property PathAccRight As GraphicsPath
    Public Property PathAccBottom As GraphicsPath
    Public Property PathAccLeft As GraphicsPath

    ' FrameType che ha generato la geometria (serve al renderer)
    Public Property FrameTypeId As Integer

    ' 5 rettangoli base
    Public Property RectRootInterno As RectangleF
    Public Property RectTelaioNominale As RectangleF
    Public Property RectTelaioConZeta As RectangleF
    Public Property PathZetaRing As GraphicsPath

    Public Property RectIngombroTotale As RectangleF
    Public Property RectLimiteQuote As RectangleF

    Public Property RectRootEsterno As RectangleF

    ' PATH PRINCIPALI (anelli)
    Public Property PathTelaioNominale As GraphicsPath
    Public Property PathTelaioNominaleEsterno As GraphicsPath

    Public Property PathTelaioConZeta As GraphicsPath
    Public Property PathAccoppiatori As GraphicsPath

    ' LATI (hit-test / hover / click / quote)
    Public Property PathSideTop As GraphicsPath
    Public Property PathSideRight As GraphicsPath
    Public Property PathSideBottom As GraphicsPath
    Public Property PathSideLeft As GraphicsPath

    Public Property PathSideTopEsterno As GraphicsPath
    Public Property PathSideRightEsterno As GraphicsPath
    Public Property PathSideBottomEsterno As GraphicsPath
    Public Property PathSideLeftEsterno As GraphicsPath

    '=========================================================
    ' TRAVERSO - PATH SEPARATI (per Vista Interna / Vista Esterna)
    '=========================================================
    Public Property PathTraversoInterno As GraphicsPath
    Public Property PathTraversoEsterno As GraphicsPath


    ' Accoppiatori per lato (placeholder)
    Public Property AccTop As New List(Of GraphicsPath)
    Public Property AccRight As New List(Of GraphicsPath)
    Public Property AccBottom As New List(Of GraphicsPath)
    Public Property AccLeft As New List(Of GraphicsPath)

    '=====================================================
    ' DivisioniJson - copia del JSON usato dal builder
    ' (serve al renderer per debug/test e per hit-test)
    '=====================================================
    Public Property DivisioniJson As String = ""

    ' Divisioni (Montanti/Traversi) - hover/click
    Public Property HoverDivNodeIndex As Integer = -1
    Public Property SelectedDivNodeIndex As Integer = -1
    Public Property PathCelleEsterno As GraphicsPath

    ' Cache lati risolti
    Public Property Lati As New Dictionary(Of LatoTelaio, FrameSideResolved)

    '=====================================================
    ' Nodo grafico accoppiatore (per hit test + ID)
    '=====================================================
    Public Class AccoppiatoreRenderNode
        Public Property Lato As LatoTelaio
        Public Property ProfiloId As Integer
        Public Property Path As GraphicsPath
        ' ✅ AGGIUNGI QUESTA RIGA
        Public Property NodeId As Integer
    End Class

    '=====================================================
    ' DIVISIONI: geometria separata per Interna / Esterna
    '=====================================================
    Public Property DivNodesInterno As New List(Of DivisioneRenderNode)
    Public Property DivNodesEsterno As New List(Of DivisioneRenderNode)

    Public Property PathDivisioniInterno As GraphicsPath
    Public Property PathDivisioniEsterno As GraphicsPath


    Public Property CelleInterno As New List(Of CellaRenderNode)
    Public Property CelleEsterno As New List(Of CellaRenderNode)
    ' Tiene i rettangoli (screen) dei box testo quota, per hover/click
    Public Property QuoteHitRects As New List(Of RectangleF)()
    '=========================================================
    ' HIT TEST VETRO (SCREEN px)
    '=========================================================
    Public Class VetroHit
        Public Property CellIndex As Integer
        Public Property RectScreen As RectangleF
        Public Property VetroId As Integer
        Public Property CellWMm As Integer
        Public Property CellHMm As Integer
        Public Property ConnStr As String
    End Class

    Public Property VetroHits As New List(Of VetroHit)()
    Public Class FermavetroHit
        Public Property CellIndex As Integer
        Public Property Lato As Integer
        Public Property RectScreen As RectangleF
    End Class
    Public Property FermavetroHits As New List(Of FermavetroHit)()

    ' Indice quota sotto mouse (-1 = nessuna)
    Public Property HoverQuoteIndex As Integer = -1




    '=====================================================
    ' Divisioni (Montanti/Traversi) - cache per hit-test + render
    '=====================================================
    Public Class DivisioneRenderNode
        Public Property NodeId As Integer
        'Public Property Type As DivType
        Public Property Enabled As Boolean
        Public Property ProfiloId As Integer
        Public Property BMM As Integer                 ' spessore (mm) usato per disegno
        Public Property Ratio As Double                ' 0..1
        Public Property OffsetMM As Integer
        Public Property Path As GraphicsPath
        Public Property CellIndex As Integer
        ' Dentro la tua classe DivisioneRenderNode (quella che finisce in ctx.DivNodes)
        Public Property Source As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivNode

    End Class

    ' Lista nodi divisioni (tutti) per hit-test/hover/click
    Public Property DivNodes As New List(Of DivisioneRenderNode)

    ' Path totale (opzionale) se vuoi anche fill in un colpo
    Public Property PathDivisioni As GraphicsPath
    Public Property VetriStagingDone As Boolean = False

    '=====================================================
    ' CELLE (risultato della divisione della ROOT)
    '=====================================================
    Public Class CellaRenderNode
        Public Property CellId As Integer
        Public Property Rect As RectangleF
        Public Property Path As GraphicsPath
    End Class

    Public Property Celle As New List(Of CellaRenderNode)
    Public Property PathCelle As GraphicsPath


    ' ✅ QUESTA è la parte che ti manca
    Public Property AccNodes As New List(Of AccoppiatoreRenderNode)
    Public Class AntaInnerHit
        Public Property CellIndex As Integer
        Public Property ModuleIndex As Integer
        Public Property InnerCellIndex As Integer
        Public Property RectScreen As RectangleF
    End Class

    Public Property AntaInnerHits As List(Of AntaInnerHit)


End Class



'=========================================================
' PROVIDER MISURE PROFILI (DB/CACHE)
'=========================================================
Public Interface IProfiliMisureProvider
    Function GetMisure(profiloId As Integer) As ProfiloMisure
End Interface

'=========================================================
' PROVIDER COLORI (DB/CACHE)
'=========================================================
Public Interface IColoriProvider
    Function GetColorStyle(coloreInternoId As Integer, coloreEsternoId As Integer) As FrameColorStyle
End Interface

'=========================================================
' BUILDER GEOMETRIA (mm)
' - Qui vivono Select Case, preset FrameType, calcoli rettangoli
'=========================================================
Public Class FrameGeometryBuilder



    Private ReadOnly _profili As IProfiliMisureProvider

    Public Sub New(profiliProvider As IProfiliMisureProvider)
        _profili = profiliProvider
    End Sub
    Public Function Build(input As FrameInput) As FrameGeometryContext
        If input Is Nothing Then Throw New ArgumentNullException(NameOf(input))
#If DEBUG Then
        Debug.WriteLine("******** BUILD CALLED ********")
#End If

        Dim ctx As New FrameGeometryContext()
        ctx.FrameTypeId = input.FrameTypeId
        '=====================================================
        ' STAGING: reset flag lista taglio vetri
        ' Ogni volta che ricostruiamo il ctx,
        ' la lista vetri deve poter essere rigenerata.
        '=====================================================
        ctx.VetriStagingDone = False
        '=====================================================
        ' 0) Nominale (sempre)
        '=====================================================
        CalcolaRectTelaioNominale(ctx, input)

        '=====================================================
        ' 1) Preset FrameType -> riempie Top/Bottom/Left/Right ProfiloId e Mode
        '=====================================================
        ApplicaPresetFrameType(input)

        '=====================================================
        ' 2) Risolvi i 4 lati (mode + profiloId + misure dal Provider)
        ' - REGOLA:
        '   SpessoreInternoMM = B
        '   SpessoreEsternoMM = A
        '=====================================================
        Dim topR As FrameSideResolved = RisolviLato(LatoTelaio.Top, input.TopMode, input.TopProfiloId)
        Dim rightR As FrameSideResolved = RisolviLato(LatoTelaio.Right, input.RightMode, input.RightProfiloId)
        Dim bottomR As FrameSideResolved = RisolviLato(LatoTelaio.Bottom, input.BottomMode, input.BottomProfiloId)
        Dim leftR As FrameSideResolved = RisolviLato(LatoTelaio.Left, input.LeftMode, input.LeftProfiloId)

        ctx.Lati(LatoTelaio.Top) = topR
        ctx.Lati(LatoTelaio.Right) = rightR
        ctx.Lati(LatoTelaio.Bottom) = bottomR
        ctx.Lati(LatoTelaio.Left) = leftR

#If DEBUG Then
        Debug.WriteLine("=== [FrameGeometryBuilder] MISURE PROFILI RISOLTE ===")
        Debug.WriteLine($"TOP    pid={topR.ProfiloId}    B(Int)={topR.Misure.SpessoreInternoMM}  A(Est)={topR.Misure.SpessoreEsternoMM}  Zeta={topR.Misure.HasZeta}/{topR.Misure.ZetaMM}")
        Debug.WriteLine($"RIGHT  pid={rightR.ProfiloId}  B(Int)={rightR.Misure.SpessoreInternoMM}  A(Est)={rightR.Misure.SpessoreEsternoMM}  Zeta={rightR.Misure.HasZeta}/{rightR.Misure.ZetaMM}")
        Debug.WriteLine($"BOTTOM pid={bottomR.ProfiloId} B(Int)={bottomR.Misure.SpessoreInternoMM}  A(Est)={bottomR.Misure.SpessoreEsternoMM}  Zeta={bottomR.Misure.HasZeta}/{bottomR.Misure.ZetaMM}")
        Debug.WriteLine($"LEFT   pid={leftR.ProfiloId}   B(Int)={leftR.Misure.SpessoreInternoMM}  A(Est)={leftR.Misure.SpessoreEsternoMM}  Zeta={leftR.Misure.HasZeta}/{leftR.Misure.ZetaMM}")
#End If

        '=====================================================
        ' 3) Smussi da FrameType (usa CutStart/CutEnd già in ctx.Lati)
        '=====================================================
        ApplicaSmussiDaFrameType(ctx, input)

        '=====================================================
        ' 4) Root interno / esterno
        ' - RootInterno = luce netta -> usa SEMPRE B (interno)
        ' - RootEsterno = espansione verso fuori -> usa A (esterno)
        '=====================================================
        CalcolaRectRootInterno(ctx, input, topR, rightR, bottomR, leftR)
        CalcolaRectRootEsterno(ctx, topR.A, rightR.A, bottomR.A, leftR.A)



        '=====================================================
        ' 5) Con Zeta (asimmetrico)
        '=====================================================
        CalcolaRectTelaioConZeta(ctx, input, topR, rightR, bottomR, leftR)

        '=====================================================
        ' 6) Ingombro totale (nominale + zeta + accoppiatori)
        '=====================================================
        CalcolaRectIngombroTotale(ctx, input)

        '=====================================================
        ' 7) Limite quote (solo grafico)
        '=====================================================
        CalcolaRectLimiteQuote(ctx, input)

        '=====================================================
        ' 8) Paths (telaio/zeta) + ring nominale (interno/esterno)
        '=====================================================
        CostruisciPaths_Top_InternoEsterno_HoverUnico(ctx, input)
        CostruisciPaths_Bottom_InternoEsterno_HoverUnico(ctx, input)
        CostruisciPaths_Left_InternoEsterno_HoverUnico(ctx, input)
        CostruisciPaths_Right_InternoEsterno_HoverUnico(ctx, input)

        CostruisciRingNominaleInternoDaLati(ctx)
        CostruisciRingNominaleEsternoDaLati(ctx)

        '=====================================================
        ' 9) Accoppiatori (STEP 1) - sporgenza totale per lato
        '=====================================================
        CostruisciPaths_AccoppiatoriTotali(ctx, input)

        '=====================================================
        ' 10) DivisioniJson (raw)
        '=====================================================
        ctx.DivisioniJson = If(input.DivisioniJson, "")

        '---------------------------
        ' INTERNO (B)
        '---------------------------
        If ctx.PathCelle IsNot Nothing Then
            ctx.PathCelle.Dispose()
            ctx.PathCelle = Nothing
        End If

        ctx.PathCelle = New GraphicsPath(FillMode.Winding)

        CostruisciCelleDaDivisioniSuRoot(
    ctx,
    input,
    ctx.RectRootInterno,
    ctx.CelleInterno,
    ctx.PathCelle
)

        '---------------------------
        ' ESTERNO (A)
        ' 1) Se NON ti serve conservarlo (solo calcolo celle esterne):
        '---------------------------
        Using pCelleEst As New GraphicsPath(FillMode.Winding)
            CostruisciCelleDaDivisioniSuRoot(
        ctx,
        input,
        ctx.RectRootEsterno,
        ctx.CelleEsterno,
        pCelleEst
    )
        End Using
        '=====================================================
        ' 11) Assicura le PATH divisioni (necessario: outPath è ByVal)
        '=====================================================
        If ctx.PathDivisioniInterno Is Nothing Then
            ctx.PathDivisioniInterno = New GraphicsPath(FillMode.Winding)
        Else
            ctx.PathDivisioniInterno.Reset()
        End If

        If ctx.PathDivisioniEsterno Is Nothing Then
            ctx.PathDivisioniEsterno = New GraphicsPath(FillMode.Winding)
        Else
            ctx.PathDivisioniEsterno.Reset()
        End If


        '=====================================================
        ' 12) DIVISIONI
        '=====================================================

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

        CostruisciPaths_DivisioniSuRoot(ctx, input, ctx.RectRootInterno, ctx.DivNodesInterno, ctx.PathDivisioniInterno)
        CostruisciPaths_DivisioniSuRoot(ctx, input, ctx.RectRootEsterno, ctx.DivNodesEsterno, ctx.PathDivisioniEsterno)

        ' vista corrente
        ctx.DivNodes = ctx.DivNodesInterno
        Return ctx
    End Function

    '=====================================================
    ' Crea PathTelaioNominale (interno) unendo i 4 lati interni
    '=====================================================
    Private Sub CostruisciRingNominaleInternoDaLati(ctx As FrameGeometryContext)
        If ctx Is Nothing Then Exit Sub

        Dim pNomInt As New GraphicsPath(FillMode.Alternate)

        Dim pOuter As New GraphicsPath()
        If ctx.PathSideTop IsNot Nothing AndAlso ctx.PathSideTop.PointCount > 0 Then pOuter.AddPath(ctx.PathSideTop, False)
        If ctx.PathSideBottom IsNot Nothing AndAlso ctx.PathSideBottom.PointCount > 0 Then pOuter.AddPath(ctx.PathSideBottom, False)
        If ctx.PathSideLeft IsNot Nothing AndAlso ctx.PathSideLeft.PointCount > 0 Then pOuter.AddPath(ctx.PathSideLeft, False)
        If ctx.PathSideRight IsNot Nothing AndAlso ctx.PathSideRight.PointCount > 0 Then pOuter.AddPath(ctx.PathSideRight, False)
        pOuter.CloseAllFigures()

        Dim pHole As New GraphicsPath()
        If ctx.RectRootInterno.Width > 0 AndAlso ctx.RectRootInterno.Height > 0 Then
            pHole.AddRectangle(ctx.RectRootInterno)
        End If

        If pOuter.PointCount > 0 AndAlso pHole.PointCount > 0 Then
            pNomInt.AddPath(pOuter, False)
            pNomInt.AddPath(pHole, False)
        Else
            ' fallback sicuro
            pNomInt.Reset()
            pNomInt.FillMode = FillMode.Alternate
            pNomInt.AddRectangle(ctx.RectTelaioNominale)
            pNomInt.AddRectangle(ctx.RectRootInterno)
        End If

        ctx.PathTelaioNominale = pNomInt
    End Sub

    '=====================================================
    ' Crea PathTelaioNominaleEsterno (esterno) unendo i 4 lati esterni
    '=====================================================
    Private Sub CostruisciRingNominaleEsternoDaLati(ctx As FrameGeometryContext)
        If ctx Is Nothing Then Exit Sub

        Dim pNomEst As New GraphicsPath(FillMode.Alternate)

        Dim pOuter As New GraphicsPath()
        If ctx.PathSideTopEsterno IsNot Nothing AndAlso ctx.PathSideTopEsterno.PointCount > 0 Then pOuter.AddPath(ctx.PathSideTopEsterno, False)
        If ctx.PathSideBottomEsterno IsNot Nothing AndAlso ctx.PathSideBottomEsterno.PointCount > 0 Then pOuter.AddPath(ctx.PathSideBottomEsterno, False)
        If ctx.PathSideLeftEsterno IsNot Nothing AndAlso ctx.PathSideLeftEsterno.PointCount > 0 Then pOuter.AddPath(ctx.PathSideLeftEsterno, False)
        If ctx.PathSideRightEsterno IsNot Nothing AndAlso ctx.PathSideRightEsterno.PointCount > 0 Then pOuter.AddPath(ctx.PathSideRightEsterno, False)
        pOuter.CloseAllFigures()

        Dim pHole As New GraphicsPath()
        If ctx.RectRootEsterno.Width > 0 AndAlso ctx.RectRootEsterno.Height > 0 Then
            pHole.AddRectangle(ctx.RectRootEsterno)
        End If

        If pOuter.PointCount > 0 AndAlso pHole.PointCount > 0 Then
            pNomEst.AddPath(pOuter, False)
            pNomEst.AddPath(pHole, False)
        Else
            ' fallback sicuro
            pNomEst.Reset()
            pNomEst.FillMode = FillMode.Alternate
            pNomEst.AddRectangle(ctx.RectTelaioNominale)
            pNomEst.AddRectangle(ctx.RectRootEsterno)
        End If

        ctx.PathTelaioNominaleEsterno = pNomEst
    End Sub

    Private Sub CostruisciPaths_DivisioniSuRoot(ctx As FrameGeometryContext,
                                           input As FrameInput,
                                           rootRect As RectangleF,
                                           outNodes As List(Of FrameGeometryContext.DivisioneRenderNode),
                                           outPath As GraphicsPath)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub
        If rootRect.Width <= 0 OrElse rootRect.Height <= 0 Then Exit Sub

        Dim json As String = If(input.DivisioniJson, "")
        If String.IsNullOrWhiteSpace(json) Then Exit Sub
        If outNodes Is Nothing OrElse outPath Is Nothing Then Exit Sub

        '------------------------------------------------
        ' Reset nodi precedenti
        '------------------------------------------------
        For Each n In outNodes
            If n IsNot Nothing AndAlso n.Path IsNot Nothing Then
                n.Path.Dispose()
            End If
        Next
        outNodes.Clear()

        outPath.Reset()
        outPath.FillMode = FillMode.Winding

        '------------------------------------------------
        ' Parse JSON
        '------------------------------------------------
        Dim root As JsonMontanteTraverso.Root = Nothing
        Try
            root = JsonMontanteTraverso.LoadRoot(json)
        Catch
            Exit Sub
        End Try

        If root Is Nothing OrElse root.Divisioni Is Nothing OrElse root.Divisioni.Items Is Nothing Then Exit Sub

        Dim nodi = root.Divisioni.Items _
        .Where(Function(d) d IsNot Nothing AndAlso d.Enabled) _
        .ToList()

        If nodi Is Nothing OrElse nodi.Count = 0 Then Exit Sub

        '------------------------------------------------
        ' ✅ CELLE REALI già calcolate (coerenti con CellIndex JSON)
        ' - se rootRect = RectRootInterno -> uso CelleInterno
        ' - altrimenti -> CelleEsterno
        '------------------------------------------------
        Dim celleVista As List(Of FrameGeometryContext.CellaRenderNode) =
        If(AreRectsSame(rootRect, ctx.RectRootInterno), ctx.CelleInterno, ctx.CelleEsterno)

        Using occupied As New Region()
            occupied.MakeEmpty()

            For Each d In nodi

                '=============================
                ' ✅ r = rettangolo della CELLA indicata dal JSON
                '=============================
                Dim idx As Integer = d.CellIndex
                Dim r As RectangleF = rootRect ' fallback

                If celleVista IsNot Nothing AndAlso idx >= 0 AndAlso idx < celleVista.Count Then
                    Dim c = celleVista(idx)
                    If c IsNot Nothing AndAlso c.Rect.Width > 0 AndAlso c.Rect.Height > 0 Then
                        r = c.Rect
                    End If
                Else
                    ' Se CellIndex non valido: resta sul root (ma NON forzare idx=0 a tutti)
                    ' idx resta quello originale del JSON
                End If

                If r.Width <= 0 OrElse r.Height <= 0 Then Continue For

                Dim spMM As Single = GetSpessoreDivisioneMM(d, False)
                If spMM <= 0 Then Continue For

                Dim ratio As Double = d.Pos.Ratio
                If Double.IsNaN(ratio) OrElse Double.IsInfinity(ratio) Then ratio = 0.5
                ratio = Math.Max(0.0, Math.Min(1.0, ratio))

                Dim off As Single = CSng(d.Pos.OffsetMM)

                Dim pathDiv As New GraphicsPath(FillMode.Winding)

                If d.Type = JsonMontanteTraverso.DivType.TRAVERSO Then

                    Dim yCenter As Single = r.Top + CSng(r.Height * ratio) + off
                    Dim y As Single = yCenter - (spMM / 2.0F)
                    pathDiv.AddRectangle(New RectangleF(r.Left, y, r.Width, spMM))

                ElseIf d.Type = JsonMontanteTraverso.DivType.MONTANTE Then

                    Dim xCenter As Single = r.Left + CSng(r.Width * ratio) + off
                    Dim x As Single = xCenter - (spMM / 2.0F)
                    pathDiv.AddRectangle(New RectangleF(x, r.Top, spMM, r.Height))

                End If

                If pathDiv.PointCount = 0 Then
                    pathDiv.Dispose()
                    Continue For
                End If

                pathDiv.CloseAllFigures()

                '----------------------------------------
                ' Sottrai zone già occupate
                '----------------------------------------
                Dim cleanPath As GraphicsPath = Nothing

                Using candidate As New Region(pathDiv)
                    candidate.Exclude(occupied)
                    cleanPath = RegionToPathRectangles(candidate)
                End Using

                pathDiv.Dispose()

                If cleanPath Is Nothing OrElse cleanPath.PointCount = 0 Then
                    If cleanPath IsNot Nothing Then cleanPath.Dispose()
                    Continue For
                End If

                cleanPath.CloseAllFigures()

                outNodes.Add(New FrameGeometryContext.DivisioneRenderNode With {
                .NodeId = d.NodeId,
                .Enabled = d.Enabled,
                .ProfiloId = d.Sezione.Profilo.ProfiloId,
                .BMM = CInt(Math.Round(spMM)),
                .Ratio = d.Pos.Ratio,
                .OffsetMM = d.Pos.OffsetMM,
                .CellIndex = idx,  '✅ tengo il CellIndex vero del JSON
                .Path = cleanPath,
                .Source = d
            })

                outPath.AddPath(cleanPath, False)

                Using addR As New Region(cleanPath)
                    occupied.Union(addR)
                End Using

            Next
        End Using

        outPath.CloseAllFigures()

    End Sub

    '---------------------------------------------------------
    ' Helper: confronto “tollerante” tra rettangoli (float)
    '---------------------------------------------------------
    Private Function AreRectsSame(a As RectangleF, b As RectangleF, Optional eps As Single = 0.01F) As Boolean
        Return Math.Abs(a.X - b.X) <= eps AndAlso
           Math.Abs(a.Y - b.Y) <= eps AndAlso
           Math.Abs(a.Width - b.Width) <= eps AndAlso
           Math.Abs(a.Height - b.Height) <= eps
    End Function
    '=========================================================
    ' RegionToPathRectangles
    ' - Trasforma una Region (dopo Exclude/Union) in GraphicsPath
    ' - Usa GetRegionScans() => perfetto per forme rettangolari
    '=========================================================
    Private Function RegionToPathRectangles(r As Region) As GraphicsPath
        If r Is Nothing Then Return Nothing

        Dim p As New GraphicsPath(FillMode.Winding)

        Using m As New Matrix()
            Dim rects As RectangleF() = r.GetRegionScans(m)
            If rects Is Nothing OrElse rects.Length = 0 Then
                p.Dispose()
                Return Nothing
            End If

            For Each rf In rects
                If rf.Width > 0 AndAlso rf.Height > 0 Then
                    p.AddRectangle(rf)
                End If
            Next
        End Using

        If p.PointCount = 0 Then
            p.Dispose()
            Return Nothing
        End If

        p.CloseAllFigures()
        Return p
    End Function



    '=========================================================
    ' CLIP di un GraphicsPath dentro un rettangolo
    ' (qui funziona benissimo perché pathDiv è un rettangolo)
    '=========================================================
    Private Function ClipPathToRect(src As GraphicsPath, rect As RectangleF) As GraphicsPath
        Dim result As New GraphicsPath(FillMode.Winding)

        If src Is Nothing OrElse src.PointCount = 0 Then Return result
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Return result

        Using reg As New Region(src)
            reg.Intersect(rect)

            ' GetRegionScans richiede un Graphics per alcuni casi:
            Using bmp As New Bitmap(1, 1)
                Using g As Graphics = Graphics.FromImage(bmp)
                    Dim scans() As RectangleF = reg.GetRegionScans(New Matrix())

                    For Each rf As RectangleF In scans
                        If rf.Width > 0 AndAlso rf.Height > 0 Then
                            result.AddRectangle(rf)
                        End If
                    Next
                End Using
            End Using
        End Using

        Return result
    End Function

    '=========================================================
    ' Helper: verifica se due GraphicsPath si intersecano
    '=========================================================
    Private Function PathsIntersect(a As GraphicsPath, b As GraphicsPath) As Boolean
        If a Is Nothing OrElse b Is Nothing Then Return False
        If a.PointCount = 0 OrElse b.PointCount = 0 Then Return False

        Using ra As New Region(a)
            ra.Intersect(b)
            Using bmp As New Bitmap(1, 1)
                Using g As Graphics = Graphics.FromImage(bmp)
                    Dim r As RectangleF = ra.GetBounds(g)
                    Return (r.Width > 0.0001F AndAlso r.Height > 0.0001F)
                End Using
            End Using
        End Using
    End Function





    Private Sub CostruisciPaths_Right_InternoEsterno_HoverUnico(ctx As FrameGeometryContext, input As FrameInput)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub
        If ctx.Lati Is Nothing Then Exit Sub

        Dim rn As RectangleF = ctx.RectTelaioNominale
        Dim rz As RectangleF = ctx.RectTelaioConZeta
        Dim ri As RectangleF = ctx.RectRootInterno
        Dim re As RectangleF = ctx.RectRootEsterno

        Dim ft As Integer = input.FrameTypeId
        Dim isTF02 As Boolean = (ft = CInt(FrameType.TF02_45_INT90))
        Dim isTF03 As Boolean = (ft = CInt(FrameType.TF03_45_EST90))
        Dim isTF04 As Boolean = (ft = CInt(FrameType.TF04_90_TRAV_INT))
        Dim isTF05 As Boolean = (ft = CInt(FrameType.TF05_90_MON_INT))

        '=====================================================
        ' REGOLE ZETA
        ' - sui MONTANTI: solo TF01/TF02/TF03
        ' - sui TRAVERSI (TOP/BOTTOM): può esistere anche TF04/TF05
        '=====================================================
        Dim zetaMontanti As Boolean = (Not isTF04 AndAlso Not isTF05)

        Dim hasZetaRight As Boolean = zetaMontanti AndAlso (Math.Abs(rz.Right - rn.Right) > 0.001F)
        Dim hasZetaTop As Boolean = (Math.Abs(rz.Top - rn.Top) > 0.001F)
        Dim hasZetaBottom As Boolean = (Math.Abs(rz.Bottom - rn.Bottom) > 0.001F)

        Dim outerRightX As Single = If(hasZetaRight, rz.Right, rn.Right)
        Dim outerTopY As Single = If(hasZetaTop, rz.Top, rn.Top)

        ' Per TF02/TF03: NON usare zeta sotto (si lavora sul nominale)
        Dim outerBottomY As Single
        If (isTF02 OrElse isTF03) Then
            outerBottomY = rn.Bottom
        Else
            outerBottomY = If(hasZetaBottom, rz.Bottom, rn.Bottom)
        End If

        '=====================================================
        ' Spessori esterni (A) ricavati dal RootEsterno
        ' aB = spessore soglia in basso (serve per TF02 con zeta)
        '=====================================================
        Dim aT As Single = re.Top - rn.Top
        Dim aB As Single = rn.Bottom - re.Bottom
        If aT < 0 Then aT = 0
        If aB < 0 Then aB = 0

        '=====================================================
        ' 1) RIGHT INTERNO  (Outer = outerRightX, Inner = ri.Right)
        '=====================================================
        Dim wI As Single = outerRightX - ri.Right
        If wI < 0.01F Then
            ctx.PathSideRight = New GraphicsPath()
        Else

            Dim yStartI As Single
            Dim yEndI As Single

            If isTF05 Then
                ' TF05: corto
                yStartI = ri.Top
                yEndI = ri.Bottom
            ElseIf isTF04 Then
                ' TF04: lungo
                yStartI = outerTopY
                yEndI = outerBottomY
            ElseIf isTF03 Then
                ' TF03: interno lo lasciamo fino a ri.Bottom
                yStartI = outerTopY
                yEndI = ri.Bottom
            Else
                ' TF01 / TF02 / default
                yStartI = outerTopY
                yEndI = outerBottomY
            End If

            If yEndI < yStartI Then yEndI = yStartI
            Dim hI As Single = (yEndI - yStartI)
            If hI < 0.01F Then
                ctx.PathSideRight = New GraphicsPath()
            Else

                Dim cutTopI As Single = 0.0F
                Dim cutBotI As Single = 0.0F

                ' TF04/TF05: sempre 90/90
                If Not (isTF04 OrElse isTF05) Then
                    If ctx.Lati.ContainsKey(LatoTelaio.Right) Then
                        Dim sideR = ctx.Lati(LatoTelaio.Right)

                        ' sopra: mitra se impostato
                        If sideR.CutStart = CornerCut.Mitra45 Then cutTopI = Math.Min(wI, hI)

                        ' sotto: TF02/TF03 => 90° sempre
                        If Not (isTF02 OrElse isTF03) Then
                            If sideR.CutEnd = CornerCut.Mitra45 Then cutBotI = Math.Min(wI, hI)
                        End If
                    End If
                End If

                Dim xOut As Single = outerRightX
                Dim xIn As Single = outerRightX - wI

                Dim pRightI As New GraphicsPath()

                If (cutTopI = 0.0F AndAlso cutBotI = 0.0F) OrElse isTF04 OrElse isTF05 Then
                    pRightI.AddRectangle(New RectangleF(xIn, yStartI, wI, hI))
                Else
                    ' trapezio: sotto 90° per TF02/TF03 perché cutBotI = 0
                    Dim ptsI() As PointF = {
                    New PointF(xOut, yStartI),                 ' outer top
                    New PointF(xOut, yStartI + hI),            ' outer bottom
                    New PointF(xIn, yStartI + hI - cutBotI),  ' inner bottom
                    New PointF(xIn, yStartI + cutTopI)        ' inner top
                }
                    pRightI.AddPolygon(ptsI)
                End If

                ctx.PathSideRight = pRightI
            End If
        End If

        '=====================================================
        ' 2) RIGHT ESTERNO  (Outer = outerRightX, Inner = re.Right)
        '=====================================================
        Dim wE As Single = outerRightX - re.Right
        If wE < 0.01F Then
            ctx.PathSideRightEsterno = New GraphicsPath()
        Else

            Dim yStartE As Single
            Dim yEndE As Single

            If isTF05 Then
                ' TF05: corto
                yStartE = re.Top
                yEndE = re.Bottom

            ElseIf isTF04 Then
                ' TF04: lungo
                yStartE = outerTopY
                yEndE = outerBottomY

            ElseIf isTF03 Then
                ' TF03: stop sopra soglia (rn.Bottom - aB)
                yStartE = outerTopY
                yEndE = rn.Bottom - aB

            ElseIf isTF02 Then
                ' TF02: arriva a terra
                yStartE = outerTopY

                ' ✅ FIX RICHIESTO:
                ' se c'è ZETA sul montante destro (T2), deve scendere sotto di aB (spessore soglia)
                If hasZetaRight AndAlso aB > 0 Then
                    yEndE = rn.Bottom + aB
                Else
                    yEndE = rn.Bottom
                End If

            Else
                ' TF01 / default
                yStartE = outerTopY
                yEndE = outerBottomY
            End If

            If yEndE < yStartE Then yEndE = yStartE
            Dim hE As Single = (yEndE - yStartE)
            If hE < 0.01F Then
                ctx.PathSideRightEsterno = New GraphicsPath()
            Else

                Dim cutTopE As Single = 0.0F
                Dim cutBotE As Single = 0.0F

                ' TF04/TF05: sempre 90/90
                If Not (isTF04 OrElse isTF05) Then
                    If ctx.Lati.ContainsKey(LatoTelaio.Right) Then
                        Dim sideR = ctx.Lati(LatoTelaio.Right)

                        ' sopra: mitra se impostato
                        If sideR.CutStart = CornerCut.Mitra45 Then cutTopE = Math.Min(wE, hE)

                        ' sotto: TF02/TF03 => 90° sempre
                        If Not (isTF02 OrElse isTF03) Then
                            If sideR.CutEnd = CornerCut.Mitra45 Then cutBotE = Math.Min(wE, hE)
                        End If
                    End If
                End If

                Dim xOut As Single = outerRightX
                Dim xIn As Single = outerRightX - wE

                Dim pRightE As New GraphicsPath()

                If (cutTopE = 0.0F AndAlso cutBotE = 0.0F) OrElse isTF04 OrElse isTF05 Then
                    pRightE.AddRectangle(New RectangleF(xIn, yStartE, wE, hE))
                Else
                    ' ✅ sotto 90° per TF02/TF03 perché cutBotE = 0
                    Dim ptsE() As PointF = {
                    New PointF(xOut, yStartE),                 ' outer top
                    New PointF(xOut, yStartE + hE),            ' outer bottom
                    New PointF(xIn, yStartE + hE - cutBotE),  ' inner bottom
                    New PointF(xIn, yStartE + cutTopE)        ' inner top
                }
                    pRightE.AddPolygon(ptsE)
                End If

                ctx.PathSideRightEsterno = pRightE
            End If
        End If

    End Sub







    Private Sub CostruisciPaths_Left_InternoEsterno_HoverUnico(ctx As FrameGeometryContext, input As FrameInput)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub
        If ctx.Lati Is Nothing Then Exit Sub

        Dim rn As RectangleF = ctx.RectTelaioNominale
        Dim rz As RectangleF = ctx.RectTelaioConZeta
        Dim ri As RectangleF = ctx.RectRootInterno
        Dim re As RectangleF = ctx.RectRootEsterno

        Dim isTF02 As Boolean = (input.FrameTypeId = CInt(FrameType.TF02_45_INT90))
        Dim isTF03 As Boolean = (input.FrameTypeId = CInt(FrameType.TF03_45_EST90))
        Dim isTF04 As Boolean = (input.FrameTypeId = CInt(FrameType.TF04_90_TRAV_INT))
        Dim isTF05 As Boolean = (input.FrameTypeId = CInt(FrameType.TF05_90_MON_INT))

        ' ZETA presente?
        Dim hasZeta As Boolean =
        (Math.Abs(rz.Top - rn.Top) > 0.001F) OrElse
        (Math.Abs(rz.Left - rn.Left) > 0.001F) OrElse
        (Math.Abs(rz.Right - rn.Right) > 0.001F) OrElse
        (Math.Abs(rz.Bottom - rn.Bottom) > 0.001F)

        ' LEFT: outer X (se zeta => usa RectTelaioConZeta)
        Dim outerLeftX As Single = If(hasZeta, rz.Left, rn.Left)

        ' Altezza esterna del montante:
        ' - TF02/TF03: sotto 90 e niente zeta sotto => bottom = rn.Bottom
        ' - altri: se zeta => bottom = rz.Bottom
        Dim outerTopY As Single = If(hasZeta, rz.Top, rn.Top)
        Dim outerBottomY As Single
        If hasZeta AndAlso (isTF02 OrElse isTF03) Then
            outerBottomY = rn.Bottom
        Else
            outerBottomY = If(hasZeta, rz.Bottom, rn.Bottom)
        End If

        '=====================================================
        ' 1) LEFT INTERNO  (Outer = Rect (Zeta o Nominale), Inner = RootInterno)
        '=====================================================
        Dim wI As Single = ri.Left - outerLeftX
        If wI < 0.01F Then
            ctx.PathSideLeft = New GraphicsPath()
        Else
            Dim yStartI As Single
            Dim yEndI As Single

            If isTF05 Then
                yStartI = ri.Top
                yEndI = ri.Bottom
            ElseIf isTF04 Then
                yStartI = outerTopY
                yEndI = outerBottomY
            ElseIf isTF03 Then
                ' TF03: sotto si ferma sopra il bottom esterno (rn.Bottom - aB) a livello esterno,
                ' ma lato interno lo lasciamo fino a ri.Bottom (taglio sotto è gestito dal 90°)
                yStartI = outerTopY
                yEndI = ri.Bottom
            Else
                yStartI = outerTopY
                yEndI = outerBottomY
            End If

            If yEndI < yStartI Then yEndI = yStartI
            Dim hI As Single = (yEndI - yStartI)
            If hI < 0.01F Then
                ctx.PathSideLeft = New GraphicsPath()
            Else
                Dim cutTopI As Single = 0.0F
                Dim cutBotI As Single = 0.0F

                ' TF04/TF05: sempre 90/90
                If Not (isTF04 OrElse isTF05) Then
                    ' sopra: mitra solo se impostato
                    If ctx.Lati.ContainsKey(LatoTelaio.Left) Then
                        Dim sideL = ctx.Lati(LatoTelaio.Left)
                        If sideL.CutStart = CornerCut.Mitra45 Then cutTopI = Math.Min(wI, hI)
                        ' sotto: TF02/TF03 => 90° sempre
                        If Not (isTF02 OrElse isTF03) Then
                            If sideL.CutEnd = CornerCut.Mitra45 Then cutBotI = Math.Min(wI, hI)
                        End If
                    End If
                End If

                Dim xOutI As Single = outerLeftX
                Dim xInI As Single = outerLeftX + wI

                Dim pLeftI As New GraphicsPath()

                If (cutTopI = 0.0F AndAlso cutBotI = 0.0F) OrElse isTF04 OrElse isTF05 Then
                    pLeftI.AddRectangle(New RectangleF(xOutI, yStartI, wI, hI))
                Else
                    ' trapezio: sotto 90° per TF02/TF03 perché cutBotI = 0
                    Dim ptsI() As PointF = {
                    New PointF(xOutI, yStartI),
                    New PointF(xOutI, yStartI + hI),
                    New PointF(xInI, yStartI + hI - cutBotI),
                    New PointF(xInI, yStartI + cutTopI)
                }
                    ' Se TF02/TF03 => cutBotI=0 => punto inner bottom = yEnd (90°)
                    pLeftI.AddPolygon(ptsI)
                End If

                ctx.PathSideLeft = pLeftI
            End If
        End If

        '=====================================================
        ' 2) LEFT ESTERNO  (Outer = (Zeta o Nominale), Inner = RootEsterno)
        '=====================================================
        Dim wE As Single = re.Left - outerLeftX
        If wE < 0.01F Then
            ctx.PathSideLeftEsterno = New GraphicsPath()
        Else
            Dim yStartE As Single
            Dim yEndE As Single

            If isTF05 Then
                ' TF05: corto
                yStartE = re.Top
                yEndE = re.Bottom
            ElseIf isTF04 Then
                ' TF04: lungo
                yStartE = outerTopY
                yEndE = outerBottomY
            ElseIf isTF03 Then
                ' TF03: lungo ma stop sopra bottom esterno
                Dim aB As Single = (rn.Bottom - re.Bottom)
                If aB < 0 Then aB = 0
                yStartE = outerTopY
                yEndE = rn.Bottom - aB
            Else
                ' TF01 / TF02 / default: lungo fino a terra
                yStartE = outerTopY
                yEndE = outerBottomY
            End If

            If yEndE < yStartE Then yEndE = yStartE
            Dim hE As Single = (yEndE - yStartE)
            If hE < 0.01F Then
                ctx.PathSideLeftEsterno = New GraphicsPath()
            Else
                Dim cutTopE As Single = 0.0F
                Dim cutBotE As Single = 0.0F

                ' TF04/TF05: sempre 90/90
                If Not (isTF04 OrElse isTF05) Then
                    ' sopra: mitra se impostato
                    If ctx.Lati.ContainsKey(LatoTelaio.Left) Then
                        Dim sideL = ctx.Lati(LatoTelaio.Left)
                        If sideL.CutStart = CornerCut.Mitra45 Then cutTopE = Math.Min(wE, hE)
                        ' sotto: TF02/TF03 => 90° sempre
                        If Not (isTF02 OrElse isTF03) Then
                            If sideL.CutEnd = CornerCut.Mitra45 Then cutBotE = Math.Min(wE, hE)
                        End If
                    End If
                End If

                Dim xOutE As Single = outerLeftX
                Dim xInE As Single = outerLeftX + wE

                Dim pLeftE As New GraphicsPath()

                If (cutTopE = 0.0F AndAlso cutBotE = 0.0F) OrElse isTF04 OrElse isTF05 Then
                    pLeftE.AddRectangle(New RectangleF(xOutE, yStartE, wE, hE))
                Else
                    ' ✅ sotto 90° per TF02/TF03 perché cutBotE = 0
                    Dim ptsE() As PointF = {
                    New PointF(xOutE, yStartE),
                    New PointF(xOutE, yStartE + hE),
                    New PointF(xInE, yStartE + hE - cutBotE),
                    New PointF(xInE, yStartE + cutTopE)
                }
                    pLeftE.AddPolygon(ptsE)
                End If

                ctx.PathSideLeftEsterno = pLeftE
            End If
        End If

    End Sub




    Private Sub CostruisciPaths_Bottom_InternoEsterno_HoverUnico(ctx As FrameGeometryContext, input As FrameInput)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub
        If ctx.Lati Is Nothing Then Exit Sub

        '=====================================================
        ' Se il bottom non ha profilo, non disegnare nulla
        '=====================================================
        If ctx.Lati.ContainsKey(LatoTelaio.Bottom) Then
            If ctx.Lati(LatoTelaio.Bottom).ProfiloId <= 0 Then
                ctx.PathSideBottom = New GraphicsPath()
                ctx.PathSideBottomEsterno = New GraphicsPath()
                Exit Sub
            End If
        End If

        Dim rn As RectangleF = ctx.RectTelaioNominale
        Dim rz As RectangleF = ctx.RectTelaioConZeta
        Dim ri As RectangleF = ctx.RectRootInterno
        Dim re As RectangleF = ctx.RectRootEsterno

        '--- frame types
        Dim isTF02 As Boolean = (input.FrameTypeId = CInt(FrameType.TF02_45_INT90))
        Dim isTF03 As Boolean = (input.FrameTypeId = CInt(FrameType.TF03_45_EST90))
        Dim isTF04 As Boolean = (input.FrameTypeId = CInt(FrameType.TF04_90_TRAV_INT))
        Dim isTF05 As Boolean = (input.FrameTypeId = CInt(FrameType.TF05_90_MON_INT))

        '--- zeta presente?
        Dim hasZeta As Boolean =
        (Math.Abs(rz.Top - rn.Top) > 0.001F) OrElse
        (Math.Abs(rz.Left - rn.Left) > 0.001F) OrElse
        (Math.Abs(rz.Right - rn.Right) > 0.001F) OrElse
        (Math.Abs(rz.Bottom - rn.Bottom) > 0.001F)

        '✅ regola tua: TF02/TF03 -> NO ZETA sul bottom
        Dim outerRect As RectangleF = rn
        If hasZeta AndAlso Not (isTF02 OrElse isTF03) Then outerRect = rz

        Dim outerBottomY As Single = outerRect.Bottom

        '=====================================================
        ' 1) BOTTOM INTERNO (Inner = RectRootInterno)
        '=====================================================
        Dim thI As Single = outerBottomY - ri.Bottom
        If thI < 0.01F Then
            ctx.PathSideBottom = New GraphicsPath()
        Else
            Dim bottomCortoI As Boolean = (isTF02 OrElse isTF04)
            Dim xL_I As Single = If(bottomCortoI, ri.Left, outerRect.Left)
            Dim xR_I As Single = If(bottomCortoI, ri.Right, outerRect.Right)

            Dim cutSX_I As Single = 0.0F
            Dim cutDX_I As Single = 0.0F

            'TF03/TF04/TF05 => 90/90 (rettangolo)
            Dim force90_I As Boolean = (isTF03 OrElse isTF04 OrElse isTF05)

            If Not force90_I AndAlso ctx.Lati.ContainsKey(LatoTelaio.Bottom) Then
                Dim bottomSide = ctx.Lati(LatoTelaio.Bottom)
                If bottomSide.CutStart = CornerCut.Mitra45 Then cutSX_I = thI
                If bottomSide.CutEnd = CornerCut.Mitra45 Then cutDX_I = thI
            End If

            Dim pBottomI As New GraphicsPath()

            If force90_I OrElse (cutSX_I = 0.0F AndAlso cutDX_I = 0.0F) Then
                pBottomI.AddRectangle(New RectangleF(xL_I, ri.Bottom, (xR_I - xL_I), thI))
            Else
                Dim ptsI() As PointF = {
                New PointF(xL_I + cutSX_I, ri.Bottom),
                New PointF(xR_I - cutDX_I, ri.Bottom),
                New PointF(xR_I, outerBottomY),
                New PointF(xL_I, outerBottomY)
            }
                pBottomI.AddPolygon(ptsI)
            End If

            ctx.PathSideBottom = pBottomI
        End If

        '=====================================================
        ' 2) BOTTOM ESTERNO (Inner = RectRootEsterno)
        '=====================================================
        Dim thE As Single = outerBottomY - re.Bottom
        If thE < 0.01F Then
            ctx.PathSideBottomEsterno = New GraphicsPath()
        Else
            Dim bottomCortoE As Boolean = (isTF02 OrElse isTF04)
            Dim xL_E As Single = If(bottomCortoE, re.Left, outerRect.Left)
            Dim xR_E As Single = If(bottomCortoE, re.Right, outerRect.Right)

            Dim cutSX_E As Single = 0.0F
            Dim cutDX_E As Single = 0.0F

            'TF03/TF04/TF05 => 90/90 (rettangolo)
            Dim force90_E As Boolean = (isTF03 OrElse isTF04 OrElse isTF05)

            If Not force90_E AndAlso ctx.Lati.ContainsKey(LatoTelaio.Bottom) Then
                Dim bottomSide = ctx.Lati(LatoTelaio.Bottom)
                If bottomSide.CutStart = CornerCut.Mitra45 Then cutSX_E = thE
                If bottomSide.CutEnd = CornerCut.Mitra45 Then cutDX_E = thE
            End If

            Dim pBottomE As New GraphicsPath()

            If force90_E OrElse (cutSX_E = 0.0F AndAlso cutDX_E = 0.0F) Then
                pBottomE.AddRectangle(New RectangleF(xL_E, re.Bottom, (xR_E - xL_E), thE))
            Else
                Dim ptsE() As PointF = {
                New PointF(xL_E + cutSX_E, re.Bottom),
                New PointF(xR_E - cutDX_E, re.Bottom),
                New PointF(xR_E, outerBottomY),
                New PointF(xL_E, outerBottomY)
            }
                pBottomE.AddPolygon(ptsE)
            End If

            ctx.PathSideBottomEsterno = pBottomE
        End If

    End Sub


    Private Sub CostruisciPaths_Top_InternoEsterno_HoverUnico(ctx As FrameGeometryContext, input As FrameInput)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub
        If ctx.Lati Is Nothing Then Exit Sub

        Dim rn As RectangleF = ctx.RectTelaioNominale
        Dim rz As RectangleF = ctx.RectTelaioConZeta
        Dim ri As RectangleF = ctx.RectRootInterno
        Dim re As RectangleF = ctx.RectRootEsterno

        '-----------------------------
        ' Flag frame type (solo TOP)
        '-----------------------------
        Dim isTF04 As Boolean = (input.FrameTypeId = CInt(FrameType.TF04_90_TRAV_INT))
        Dim isTF05 As Boolean = (input.FrameTypeId = CInt(FrameType.TF05_90_MON_INT))

        '-----------------------------
        ' ZETA presente?
        '-----------------------------
        Dim hasZeta As Boolean =
        (Math.Abs(rz.Top - rn.Top) > 0.001F) OrElse
        (Math.Abs(rz.Left - rn.Left) > 0.001F) OrElse
        (Math.Abs(rz.Right - rn.Right) > 0.001F) OrElse
        (Math.Abs(rz.Bottom - rn.Bottom) > 0.001F)

        ' ✅ OUTER corretto (con o senza ZETA)
        Dim outerRect As RectangleF = If(hasZeta, rz, rn)

        ' quota TOP esterna
        Dim outerTopY As Single = outerRect.Top

        '=====================================================
        ' 1) TOP INTERNO  (Inner = RootInterno)
        '=====================================================
        Dim thI As Single = ri.Top - outerTopY
        If thI < 0.01F Then
            ctx.PathSideTop = New GraphicsPath()
        Else
            ' ✅ LARGHEZZA: TF04 corto, altrimenti LUNGO su outerRect (Zeta se presente)
            Dim xL_I As Single = If(isTF04, ri.Left, outerRect.Left)
            Dim xR_I As Single = If(isTF04, ri.Right, outerRect.Right)

            Dim cutSX_I As Single = 0.0F
            Dim cutDX_I As Single = 0.0F

            If Not (isTF04 OrElse isTF05) AndAlso ctx.Lati.ContainsKey(LatoTelaio.Top) Then
                Dim topSide = ctx.Lati(LatoTelaio.Top)
                If topSide.CutStart = CornerCut.Mitra45 Then cutSX_I = thI
                If topSide.CutEnd = CornerCut.Mitra45 Then cutDX_I = thI
            End If

            Dim pTopI As New GraphicsPath()

            If isTF04 OrElse isTF05 OrElse (cutSX_I = 0.0F AndAlso cutDX_I = 0.0F) Then
                pTopI.AddRectangle(New RectangleF(xL_I, outerTopY, (xR_I - xL_I), thI))
            Else
                Dim ptsI() As PointF = {
                New PointF(xL_I, outerTopY),
                New PointF(xR_I, outerTopY),
                New PointF(xR_I - cutDX_I, ri.Top),
                New PointF(xL_I + cutSX_I, ri.Top)
            }
                pTopI.AddPolygon(ptsI)
            End If

            ctx.PathSideTop = pTopI
        End If

        '=====================================================
        ' 2) TOP ESTERNO  (Inner = RootEsterno)
        '=====================================================
        Dim thE As Single = re.Top - outerTopY
        If thE < 0.01F Then
            ctx.PathSideTopEsterno = New GraphicsPath()
        Else
            ' Regola: TF04 corto, TF05 lungo, altri normale
            Dim topCorto As Boolean = isTF04
            If isTF05 Then topCorto = False

            ' ✅ LARGHEZZA: se corto -> re, se lungo -> outerRect (Zeta se presente)
            Dim xL_E As Single = If(topCorto, re.Left, outerRect.Left)
            Dim xR_E As Single = If(topCorto, re.Right, outerRect.Right)

            Dim cutSX_E As Single = 0.0F
            Dim cutDX_E As Single = 0.0F

            If Not (isTF04 OrElse isTF05) AndAlso ctx.Lati.ContainsKey(LatoTelaio.Top) Then
                Dim topSide = ctx.Lati(LatoTelaio.Top)
                If topSide.CutStart = CornerCut.Mitra45 Then cutSX_E = thE
                If topSide.CutEnd = CornerCut.Mitra45 Then cutDX_E = thE
            End If

            Dim pTopE As New GraphicsPath()

            If isTF04 OrElse isTF05 OrElse (cutSX_E = 0.0F AndAlso cutDX_E = 0.0F) Then
                pTopE.AddRectangle(New RectangleF(xL_E, outerTopY, (xR_E - xL_E), thE))
            Else
                Dim ptsE() As PointF = {
                New PointF(xL_E, outerTopY),
                New PointF(xR_E, outerTopY),
                New PointF(xR_E - cutDX_E, re.Top),
                New PointF(xL_E + cutSX_E, re.Top)
            }
                pTopE.AddPolygon(ptsE)
            End If

            ctx.PathSideTopEsterno = pTopE
        End If

    End Sub
    '=====================================================
    ' CELLE: costruisce le celle su UNA root specifica
    ' - rootRect: la root su cui dividere (interno o esterno)
    ' - outCelle: lista celle da riempire (CelleInterno / CelleEsterno)
    ' - outPath : path totale (unione di tutte le celle)
    '=====================================================
    Private Sub CostruisciCelleDaDivisioniSuRoot(ctx As FrameGeometryContext,
                                            input As FrameInput,
                                            rootRect As RectangleF,
                                            outCelle As List(Of FrameGeometryContext.CellaRenderNode),
                                            outPath As GraphicsPath)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub
        If rootRect.Width <= 0 OrElse rootRect.Height <= 0 Then Exit Sub
        If outCelle Is Nothing OrElse outPath Is Nothing Then Exit Sub

        '-------------------------
        ' RESET SOLO DELL'OUTPUT
        '-------------------------
        For Each c In outCelle
            If c IsNot Nothing AndAlso c.Path IsNot Nothing Then
                c.Path.Dispose()
                c.Path = Nothing
            End If
        Next
        outCelle.Clear()

        outPath.Reset()
        outPath.FillMode = FillMode.Winding

        '-------------------------
        ' Cella iniziale
        '-------------------------
        outCelle.Add(New FrameGeometryContext.CellaRenderNode With {
        .CellId = 0,
        .Rect = rootRect,
        .Path = RectToPath(rootRect)
    })

        ' Se non ho JSON, fine
        Dim json As String = If(input.DivisioniJson, "")
        If String.IsNullOrWhiteSpace(json) Then
            outPath.AddPath(outCelle(0).Path, False)
            Exit Sub
        End If

        ' Parse JSON
        Dim root As JsonMontanteTraverso.Root = Nothing
        Try
            root = JsonMontanteTraverso.LoadRoot(json)
        Catch
            root = Nothing
        End Try

        If root Is Nothing OrElse root.Divisioni Is Nothing OrElse root.Divisioni.Items Is Nothing Then
            outPath.AddPath(outCelle(0).Path, False)
            Exit Sub
        End If

        '=====================================================
        ' ✅ STEP 3: capire se questa Sub sta lavorando su ROOT ESTERNO
        ' Se rootRect == ctx.RectRootEsterno => usa AMM, altrimenti BMM
        '=====================================================
        Dim eps As Single = 0.001F
        Dim isRootEsterno As Boolean =
        (Math.Abs(rootRect.X - ctx.RectRootEsterno.X) < eps) AndAlso
        (Math.Abs(rootRect.Y - ctx.RectRootEsterno.Y) < eps) AndAlso
        (Math.Abs(rootRect.Width - ctx.RectRootEsterno.Width) < eps) AndAlso
        (Math.Abs(rootRect.Height - ctx.RectRootEsterno.Height) < eps)

        ' IMPORTANTE: ordine inserimento (NON OrderBy NodeId)
        Dim nodi = root.Divisioni.Items.
        Where(Function(d) d IsNot Nothing AndAlso d.Enabled).
        ToList()

        For Each d In nodi

            Dim idx As Integer = d.CellIndex
            If idx < 0 OrElse idx >= outCelle.Count Then idx = 0

            Dim target = outCelle(idx)
            Dim r As RectangleF = target.Rect
            If r.Width <= 0 OrElse r.Height <= 0 Then Continue For

            '=====================================================
            ' ✅ STEP 3: spessore divisione coerente con la root
            ' - Interno  -> BMM
            ' - Esterno  -> AMM
            '=====================================================
            '=====================================================
            ' ✅ SPESSORE DA DB (non dal JSON)
            '=====================================================
            Dim b As Single = GetSpessoreDivisioneMM(d, isRootEsterno)


            Dim ratio As Double = d.Pos.Ratio
            If Double.IsNaN(ratio) OrElse Double.IsInfinity(ratio) Then ratio = 0.5R
            ratio = Math.Max(0.0R, Math.Min(1.0R, ratio))
            Dim off As Single = CSng(d.Pos.OffsetMM)

            If d.Type = JsonMontanteTraverso.DivType.TRAVERSO Then

                Dim yCenter As Single = r.Top + CSng(r.Height * ratio) + off

                Dim topH As Single = (yCenter - (b / 2.0F)) - r.Top
                Dim botY As Single = yCenter + (b / 2.0F)
                Dim botH As Single = r.Bottom - botY

                If topH < 5 OrElse botH < 5 Then Continue For

                Dim rTop As New RectangleF(r.Left, r.Top, r.Width, topH)
                Dim rBot As New RectangleF(r.Left, botY, r.Width, botH)

                ' sostituisco idx e inserisco idx+1
                outCelle(idx) = New FrameGeometryContext.CellaRenderNode With {
                .CellId = idx,
                .Rect = rTop,
                .Path = RectToPath(rTop)
            }
                outCelle.Insert(idx + 1, New FrameGeometryContext.CellaRenderNode With {
                .CellId = idx + 1,
                .Rect = rBot,
                .Path = RectToPath(rBot)
            })

            ElseIf d.Type = JsonMontanteTraverso.DivType.MONTANTE Then

                Dim xCenter As Single = r.Left + CSng(r.Width * ratio) + off

                Dim leftW As Single = (xCenter - (b / 2.0F)) - r.Left
                Dim rightX As Single = xCenter + (b / 2.0F)
                Dim rightW As Single = r.Right - rightX

                If leftW < 5 OrElse rightW < 5 Then Continue For

                Dim rLeft As New RectangleF(r.Left, r.Top, leftW, r.Height)
                Dim rRight As New RectangleF(rightX, r.Top, rightW, r.Height)

                outCelle(idx) = New FrameGeometryContext.CellaRenderNode With {
                .CellId = idx,
                .Rect = rLeft,
                .Path = RectToPath(rLeft)
            }
                outCelle.Insert(idx + 1, New FrameGeometryContext.CellaRenderNode With {
                .CellId = idx + 1,
                .Rect = rRight,
                .Path = RectToPath(rRight)
            })

            End If

            ' riallineo CellId = indice reale
            For i As Integer = 0 To outCelle.Count - 1
                outCelle(i).CellId = i
            Next

        Next

        ' Path totale celle
        For Each c In outCelle
            If c IsNot Nothing AndAlso c.Path IsNot Nothing AndAlso c.Path.PointCount > 0 Then
                outPath.AddPath(c.Path, False)
            End If
        Next

    End Sub



    ' helper: rettangolo -> path
    Private Function RectToPath(r As RectangleF) As GraphicsPath
        Dim p As New GraphicsPath()
        p.AddRectangle(r)
        Return p
    End Function


    Private Function MergeNear(values As List(Of Single), eps As Single) As List(Of Single)
        Dim out As New List(Of Single)()
        For Each v In values
            If out.Count = 0 Then
                out.Add(v)
            Else
                If Math.Abs(v - out(out.Count - 1)) > eps Then
                    out.Add(v)
                End If
            End If
        Next
        Return out
    End Function


    Private Sub ApplicaSmussiDaFrameType(ctx As FrameGeometryContext, input As FrameInput)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub

        Select Case input.FrameTypeId

        '=====================================================
        ' TF01 - TUTTO 45°
        '=====================================================
            Case CInt(FrameType.TF01_STD45)

                ImpostaSmusso(ctx, LatoTelaio.Top, CornerCut.Mitra45, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Right, CornerCut.Mitra45, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Bottom, CornerCut.Mitra45, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Left, CornerCut.Mitra45, CornerCut.Mitra45)


        '=====================================================
        ' TF02 - 45° sopra, 90° sotto (interno)
        '
        ' TOP    = 45 / 45
        ' LEFT   = 45 sopra / 90 sotto
        ' RIGHT  = 45 sopra / 90 sotto
        ' BOTTOM = 90 / 90
        '=====================================================
            Case CInt(FrameType.TF02_45_INT90)

                ImpostaSmusso(ctx, LatoTelaio.Top, CornerCut.Mitra45, CornerCut.Mitra45)

                ImpostaSmusso(ctx, LatoTelaio.Left, CornerCut.Mitra45, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Right, CornerCut.Mitra45, CornerCut.Battuta90)

                ImpostaSmusso(ctx, LatoTelaio.Bottom, CornerCut.Battuta90, CornerCut.Battuta90)


        '=====================================================
        ' TF03 - 45° sotto, 90° sopra (esterno)
        '
        ' TOP    = 90 / 90
        ' LEFT   = 90 sopra / 45 sotto
        ' RIGHT  = 90 sopra / 45 sotto
        ' BOTTOM = 45 / 45
        '=====================================================
            Case CInt(FrameType.TF03_45_EST90)

                ImpostaSmusso(ctx, LatoTelaio.Top, CornerCut.Battuta90, CornerCut.Battuta90)

                ImpostaSmusso(ctx, LatoTelaio.Left, CornerCut.Battuta90, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Right, CornerCut.Battuta90, CornerCut.Mitra45)

                ImpostaSmusso(ctx, LatoTelaio.Bottom, CornerCut.Mitra45, CornerCut.Mitra45)


        '=====================================================
        ' TF04 - 90° TRAVERSI INTERNI
        ' Tutto 90°
        '=====================================================
            Case CInt(FrameType.TF04_90_TRAV_INT)

                ImpostaSmusso(ctx, LatoTelaio.Top, CornerCut.Battuta90, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Right, CornerCut.Battuta90, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Bottom, CornerCut.Battuta90, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Left, CornerCut.Battuta90, CornerCut.Battuta90)


        '=====================================================
        ' TF05 - 90° MONTANTI INTERNI
        ' Tutto 90°
        '=====================================================
            Case CInt(FrameType.TF05_90_MON_INT)

                ImpostaSmusso(ctx, LatoTelaio.Top, CornerCut.Battuta90, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Right, CornerCut.Battuta90, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Bottom, CornerCut.Battuta90, CornerCut.Battuta90)
                ImpostaSmusso(ctx, LatoTelaio.Left, CornerCut.Battuta90, CornerCut.Battuta90)


                '=====================================================
                ' DEFAULT SICURO
                '=====================================================
            Case Else

                ImpostaSmusso(ctx, LatoTelaio.Top, CornerCut.Mitra45, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Right, CornerCut.Mitra45, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Bottom, CornerCut.Mitra45, CornerCut.Mitra45)
                ImpostaSmusso(ctx, LatoTelaio.Left, CornerCut.Mitra45, CornerCut.Mitra45)

        End Select

    End Sub


    Private Sub ImpostaSmusso(ctx As FrameGeometryContext, lato As LatoTelaio, startCut As CornerCut, endCut As CornerCut)
        If Not ctx.Lati.ContainsKey(lato) Then Exit Sub
        ctx.Lati(lato).CutStart = startCut
        ctx.Lati(lato).CutEnd = endCut
    End Sub

    Private Sub ApplicaPresetFrameType(input As FrameInput)

        If input Is Nothing Then Exit Sub

        Select Case input.FrameTypeId

            Case CInt(FrameType.TF01_STD45)

                '=====================================================
                ' TF01_STD45 = TELAIO STANDARD 45° su tutti i lati
                ' REGOLA:
                ' - Top/Right/Left = Taglio45
                ' - Bottom = solo se BottomProfiloId > 0
                '=====================================================

                Dim defaultProfiloId As Integer = input.TopProfiloId
                If defaultProfiloId <= 0 Then defaultProfiloId = 1 ' TODO: metti il tuo ID reale telaio

                SetSideIfEmpty(input, LatoTelaio.Top, SideMode.Taglio45, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Right, SideMode.Taglio45, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Left, SideMode.Taglio45, defaultProfiloId)

                If input.BottomProfiloId > 0 Then
                    SetSideIfEmpty(input, LatoTelaio.Bottom, SideMode.Taglio45, input.BottomProfiloId)
                End If

            Case CInt(FrameType.TF02_45_INT90)

                'MsgBox("ENTRATO in TF02_45_INT90 (FrameTypeId=" & input.FrameTypeId & ")", MsgBoxStyle.Information, "DEBUG")

                Dim defaultProfiloId As Integer = input.TopProfiloId
                If defaultProfiloId <= 0 Then defaultProfiloId = 1

                SetSideIfEmpty(input, LatoTelaio.Top, SideMode.Taglio45, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Left, SideMode.Taglio90Interno, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Right, SideMode.Taglio90Interno, defaultProfiloId)

                If input.BottomProfiloId > 0 Then
                    SetSideIfEmpty(input, LatoTelaio.Bottom, SideMode.Taglio45, input.BottomProfiloId)
                End If

            Case CInt(FrameType.TF03_45_EST90)

                ' TF03:
                ' TOP    = 45 / 45
                ' LEFT   = 90 sopra / 45 sotto   (lo faremo nei CUT con ctx, NON qui)
                ' RIGHT  = 90 sopra / 45 sotto
                ' BOTTOM = full width solo se BottomProfiloId > 0

                Dim defaultProfiloId As Integer = input.TopProfiloId
                If defaultProfiloId <= 0 Then defaultProfiloId = 1 ' TODO: tuo ID reale

                SetSideIfEmpty(input, LatoTelaio.Top, SideMode.Taglio45, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Right, SideMode.Taglio90Esterno, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Left, SideMode.Taglio90Esterno, defaultProfiloId)

                If input.BottomProfiloId > 0 Then
                    SetSideIfEmpty(input, LatoTelaio.Bottom, SideMode.Taglio45, input.BottomProfiloId)
                End If

            Case CInt(FrameType.TF04_90_TRAV_INT)

                Dim defaultProfiloId As Integer = input.TopProfiloId
                If defaultProfiloId <= 0 Then defaultProfiloId = 1 ' TODO tuo ID reale

                SetSideIfEmpty(input, LatoTelaio.Top, SideMode.Taglio90Interno, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Right, SideMode.Taglio90Interno, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Left, SideMode.Taglio90Interno, defaultProfiloId)

                If input.BottomProfiloId > 0 Then
                    SetSideIfEmpty(input, LatoTelaio.Bottom, SideMode.Taglio90Interno, input.BottomProfiloId)
                End If

            Case CInt(FrameType.TF05_90_MON_INT)
                ' TF05: tutto 90° (montanti interni lo gestiamo nei PATH, non qui)

                Dim defaultProfiloId As Integer = input.TopProfiloId
                If defaultProfiloId <= 0 Then defaultProfiloId = 1 ' TODO: tuo ID reale

                SetSideIfEmpty(input, LatoTelaio.Top, SideMode.Taglio90Interno, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Right, SideMode.Taglio90Interno, defaultProfiloId)
                SetSideIfEmpty(input, LatoTelaio.Left, SideMode.Taglio90Interno, defaultProfiloId)

                If input.BottomProfiloId > 0 Then
                    SetSideIfEmpty(input, LatoTelaio.Bottom, SideMode.Taglio90Interno, input.BottomProfiloId)
                End If

            Case Else
                ' niente MsgBox: qui al massimo lanci eccezione o lasci stare
                Debug.WriteLine("[FrameType] NON riconosciuto: " & input.FrameTypeId)

        End Select

    End Sub

    '=====================================================
    ' Root esterno (luce netta vista esterna) -> usa SEMPRE A (esterno)
    '=====================================================
    Private Sub CalcolaRectRootEsterno(ctx As FrameGeometryContext,
                                  bTop As Integer,
                                  bRight As Integer,
                                  bBottom As Integer,
                                  bLeft As Integer)

        Dim x As Single = ctx.RectTelaioNominale.X + bLeft
        Dim y As Single = ctx.RectTelaioNominale.Y + bTop
        Dim w As Single = ctx.RectTelaioNominale.Width - (bLeft + bRight)
        Dim h As Single = ctx.RectTelaioNominale.Height - (bTop + bBottom)

        If w < 0 Then w = 0
        If h < 0 Then h = 0

        ctx.RectRootEsterno = New RectangleF(x, y, w, h)
    End Sub




    Private Function RisolviLato(lato As LatoTelaio, mode As SideMode, profiloId As Integer) As FrameSideResolved

        '=====================================================
        ' LATO ASSENTE
        ' - Se ProfiloId = 0, non devo andare in errore
        ' - Ritorno un lato "vuoto" con misure tutte a zero
        '=====================================================
        If profiloId <= 0 Then
            Return New FrameSideResolved With {
            .Lato = lato,
            .Mode = mode,
            .ProfiloId = 0,
            .Misure = New ProfiloMisure With {
                .ProfiloId = 0,
                .SpessoreEsternoMM = 0,
                .SpessoreInternoMM = 0,
                .HasZeta = False,
                .ZetaMM = 0,
                .I = 0,
                .J = 0
            }
        }
        End If

        Dim mis As ProfiloMisure = _profili.GetMisure(profiloId)
        If mis Is Nothing Then
            Throw New ApplicationException($"Misure profilo non trovate: profiloId={profiloId} lato={lato}")
        End If

        Debug.WriteLine($"[GEOMETRY] Lato={lato}  pid={mis.ProfiloId}  HasZeta={mis.HasZeta}  ZetaMM={mis.ZetaMM}")

        Return New FrameSideResolved With {
        .Lato = lato,
        .Mode = mode,
        .ProfiloId = profiloId,
        .Misure = mis
    }

    End Function


    '-------------------------
    ' STEP 1
    ' Calcolo Rettangolo Telaio Nominale (WORLD / mm)
    '-------------------------
    Private Sub CalcolaRectTelaioNominale(ctx As FrameGeometryContext,
                                      input As FrameInput)

        ' Protezione
        If ctx Is Nothing Then Exit Sub
        If input Is Nothing Then Exit Sub

        ' DEBUG - valori in ingresso
        Debug.WriteLine(
        $"[Nominale][IN] LarghezzaMM={input.LarghezzaMM}  AltezzaMM={input.AltezzaMM}"
    )

        ' REGOLA ASSOLUTA:
        ' - il rettangolo nominale nasce SEMPRE da LarghezzaMM / AltezzaMM
        ' - origine WORLD = (0,0)
        ctx.RectTelaioNominale = New RectangleF(
        0.0F,
        0.0F,
        CSng(input.LarghezzaMM),
        CSng(input.AltezzaMM)
    )

        ' DEBUG - risultato
        Debug.WriteLine(
        $"[Nominale][OUT] Rect={ctx.RectTelaioNominale.X},{ctx.RectTelaioNominale.Y}  {ctx.RectTelaioNominale.Width}x{ctx.RectTelaioNominale.Height}"
    )

    End Sub




    Private Sub CalcolaRectRootInterno(ctx As FrameGeometryContext,
                                  input As FrameInput,
                                  topR As FrameSideResolved,
                                  rightR As FrameSideResolved,
                                  bottomR As FrameSideResolved,
                                  leftR As FrameSideResolved)

        ' STEP 2 — Rettangolo Root Interno (luce netta) in WORLD/mm
        ' REGOLA: usa SEMPRE lo spessore INTERNO dei 4 lati

        Dim sx As Single = CSng(leftR.Misure.SpessoreInternoMM)
        Dim dx As Single = CSng(rightR.Misure.SpessoreInternoMM)
        Dim su As Single = CSng(topR.Misure.SpessoreInternoMM)
        Dim giu As Single = CSng(bottomR.Misure.SpessoreInternoMM)

        Dim x As Single = ctx.RectTelaioNominale.X + sx
        Dim y As Single = ctx.RectTelaioNominale.Y + su
        Dim w As Single = ctx.RectTelaioNominale.Width - (sx + dx)
        Dim h As Single = ctx.RectTelaioNominale.Height - (su + giu)

        If w < 0 Then w = 0
        If h < 0 Then h = 0

        ctx.RectRootInterno = New RectangleF(x, y, w, h)

    End Sub


    Private Sub CalcolaRectTelaioConZeta(ctx As FrameGeometryContext,
                                    input As FrameInput,
                                    topR As FrameSideResolved,
                                    rightR As FrameSideResolved,
                                    bottomR As FrameSideResolved,
                                    leftR As FrameSideResolved)

        ' STEP 3 — Rettangolo Nominale + Zeta (WORLD/mm)
        ' Zeta sporge verso l'esterno: Left/Top spostano l'origine, Right/Bottom allungano

        Dim zL As Single = If(leftR.Misure.HasZeta, CSng(leftR.Misure.ZetaMM), 0.0F)
        Dim zT As Single = If(topR.Misure.HasZeta, CSng(topR.Misure.ZetaMM), 0.0F)
        Dim zR As Single = If(rightR.Misure.HasZeta, CSng(rightR.Misure.ZetaMM), 0.0F)
        Dim zB As Single = If(bottomR.Misure.HasZeta, CSng(bottomR.Misure.ZetaMM), 0.0F)

        Dim x As Single = ctx.RectTelaioNominale.X - zL
        Dim y As Single = ctx.RectTelaioNominale.Y - zT
        Dim w As Single = ctx.RectTelaioNominale.Width + zL + zR
        Dim h As Single = ctx.RectTelaioNominale.Height + zT + zB

        ctx.RectTelaioConZeta = New RectangleF(x, y, w, h)

    End Sub


    Private Sub CalcolaRectIngombroTotale(ctx As FrameGeometryContext, input As FrameInput)

        ' STEP 4C — Ingombro totale (WORLD/mm)
        ' = Telaio con Zeta + sporgenze accoppiatori per lato

        Dim aL As Single = CSng(input.AccLeftMM)
        Dim aT As Single = CSng(input.AccTopMM)
        Dim aR As Single = CSng(input.AccRightMM)
        Dim aB As Single = CSng(input.AccBottomMM)

        Dim x As Single = ctx.RectTelaioConZeta.X - aL
        Dim y As Single = ctx.RectTelaioConZeta.Y - aT
        Dim w As Single = ctx.RectTelaioConZeta.Width + aL + aR
        Dim h As Single = ctx.RectTelaioConZeta.Height + aT + aB

        ctx.RectIngombroTotale = New RectangleF(x, y, w, h)

    End Sub


    Private Sub CalcolaRectLimiteQuote(ctx As FrameGeometryContext, input As FrameInput)

        '=========================================================
        ' STEP 5 — Limite quote (WORLD/mm)
        ' SCOPO:
        ' - Questo rettangolo viene usato dal BuildViewMatrix() per
        '   centratura/zoom del disegno.
        ' - Deve includere spazio per TUTTE le quote:
        '   * Montanti (sopra)   -> TOP
        '   * Traversi (sinistra)-> LEFT
        '   * Nominale/Ingombro  -> BOTTOM + RIGHT
        '=========================================================

        If ctx Is Nothing Then Exit Sub

        Dim r As RectangleF = ctx.RectIngombroTotale
        If r.Width <= 0 OrElse r.Height <= 0 Then
            ctx.RectLimiteQuote = r
            Exit Sub
        End If

        '---------------------------------------------------------
        ' Margini in WORLD (mm) riservati alle quote.
        ' NOTA: valori volutamente "abbondanti" per farle comparire subito.
        '       Se poi vuoi, li calcoliamo dinamici (step successivo).
        '---------------------------------------------------------
        Const MLeft As Single = 180.0F    ' quote TRAVERSI a sinistra
        Const MTop As Single = 180.0F     ' quote MONTANTI sopra
        Const MRight As Single = 220.0F   ' quote esterne a destra
        Const MBottom As Single = 220.0F  ' quote esterne sotto

        ctx.RectLimiteQuote = New RectangleF(
        r.Left - MLeft,
        r.Top - MTop,
        r.Width + MLeft + MRight,
        r.Height + MTop + MBottom
    )

    End Sub





    '=========================================================
    ' Helper: assegna il lato solo se non è già valorizzato
    ' (così domani puoi override da DB o da UI)
    '=========================================================
    '=========================================================
    ' Helper: assegna il lato solo se non è già valorizzato
    '=========================================================
    Private Sub SetSideIfEmpty(input As FrameInput,
                              lato As LatoTelaio,
                              mode As SideMode,
                              profiloId As Integer)

        If input Is Nothing Then Exit Sub
        If profiloId <= 0 Then Exit Sub ' <-- FIX: evita profiloId=0

        Select Case lato
            Case LatoTelaio.Top
                If input.TopProfiloId <= 0 Then
                    input.TopMode = mode
                    input.TopProfiloId = profiloId
                End If

            Case LatoTelaio.Right
                If input.RightProfiloId <= 0 Then
                    input.RightMode = mode
                    input.RightProfiloId = profiloId
                End If

            Case LatoTelaio.Bottom
                If input.BottomProfiloId <= 0 Then
                    input.BottomMode = mode
                    input.BottomProfiloId = profiloId
                End If

            Case LatoTelaio.Left
                If input.LeftProfiloId <= 0 Then
                    input.LeftMode = mode
                    input.LeftProfiloId = profiloId
                End If
        End Select

    End Sub
    '=========================================================
    ' Spessore divisione (TRAVERSO/MONTANTE) - SEMPRE DA DB
    ' - Interno  -> B (SpessoreInternoMM)
    ' - Esterno  -> A (SpessoreEsternoMM)
    ' Fallback: se DB non trova, usa JSON (vecchia compatibilità)
    '=========================================================
    Private Function GetSpessoreDivisioneMM(d As JsonMontanteTraverso.DivNode, isRootEsterno As Boolean) As Single
        If d Is Nothing OrElse d.Sezione Is Nothing OrElse d.Sezione.Profilo Is Nothing Then
            Return 1.0F
        End If

        Dim pid As Integer = d.Sezione.Profilo.ProfiloId
        If pid > 0 Then
            Dim mis As ProfiloMisure = Nothing
            Try
                mis = _profili.GetMisure(pid)
            Catch
                mis = Nothing
            End Try

            If mis IsNot Nothing Then
                Dim sp As Integer = If(isRootEsterno, mis.SpessoreEsternoMM, mis.SpessoreInternoMM)
                Return CSng(Math.Max(1, sp))
            End If
        End If

        '----------------------------
        ' FALLBACK (JSON vecchi)
        '----------------------------
        If isRootEsterno Then
            Return CSng(Math.Max(1, d.Sezione.AMM))
        Else
            Return CSng(Math.Max(1, d.Sezione.BMM))
        End If
    End Function

    '=====================================================
    ' ACCOPPIATORI (STEP 2) - 1 PEZZO PER OGNI NODO
    ' - 1 rettangolo per ogni nodo (NON un rettangolo unico)
    ' - BLOCCO: ogni nodo mantiene lo "span" (lunghezza/altezza) che aveva
    '   al momento dell'inserimento usando Snap* salvati nel JSON.
    ' - TOP/BOTTOM: usano SnapL/SnapR (totali L/R al momento inserimento)
    ' - LEFT/RIGHT: usano SnapT/SnapB (totali T/B al momento inserimento)
    ' - Fallback: se Snap* = Nothing (vecchi JSON), usa i totali finali correnti.
    '=====================================================
    Private Sub CostruisciPaths_AccoppiatoriTotali(ctx As FrameGeometryContext, input As FrameInput)

        If ctx Is Nothing OrElse input Is Nothing Then Exit Sub

        '------------------------------------------------
        ' Reset
        '------------------------------------------------
        ctx.PathAccTop = Nothing
        ctx.PathAccRight = Nothing
        ctx.PathAccBottom = Nothing
        ctx.PathAccLeft = Nothing

        ctx.AccTop.Clear()
        ctx.AccRight.Clear()
        ctx.AccBottom.Clear()
        ctx.AccLeft.Clear()

        If ctx.AccNodes Is Nothing Then
            ctx.AccNodes = New List(Of FrameGeometryContext.AccoppiatoreRenderNode)()
        Else
            ctx.AccNodes.Clear()
        End If

        ctx.PathAccoppiatori = New GraphicsPath(FillMode.Winding)

        ' Base: sempre su telaio con Zeta
        Dim baseR As RectangleF = ctx.RectTelaioConZeta
        If baseR.Width <= 0 OrElse baseR.Height <= 0 Then Exit Sub

        '------------------------------------------------
        ' Leggi le LISTE NODI (uno per accoppiatore)
        ' - ordine: vicino al telaio -> più esterno (ordine JSON)
        '------------------------------------------------
        Dim nodesTop As List(Of AccoppiatoriJson.AccNode) = AccoppiatoriJson.LoadList(input.AccTopJson)
        Dim nodesRight As List(Of AccoppiatoriJson.AccNode) = AccoppiatoriJson.LoadList(input.AccRightJson)
        Dim nodesBottom As List(Of AccoppiatoriJson.AccNode) = AccoppiatoriJson.LoadList(input.AccBottomJson)
        Dim nodesLeft As List(Of AccoppiatoriJson.AccNode) = AccoppiatoriJson.LoadList(input.AccLeftJson)

        '------------------------------------------------
        ' TOTALI FINALI (solo fallback per nodi vecchi senza Snap)
        '------------------------------------------------
        Dim accT As Integer = CInt(nodesTop.Sum(Function(n) Math.Max(0, If(n Is Nothing, 0, n.SporgenzaMM))))
        Dim accR As Integer = CInt(nodesRight.Sum(Function(n) Math.Max(0, If(n Is Nothing, 0, n.SporgenzaMM))))
        Dim accB As Integer = CInt(nodesBottom.Sum(Function(n) Math.Max(0, If(n Is Nothing, 0, n.SporgenzaMM))))
        Dim accL As Integer = CInt(nodesLeft.Sum(Function(n) Math.Max(0, If(n Is Nothing, 0, n.SporgenzaMM))))

        ' Nessun accoppiatore => fine
        If accL <= 0 AndAlso accT <= 0 AndAlso accR <= 0 AndAlso accB <= 0 Then Exit Sub

        '------------------------------------------------
        ' Ordine di disegno dei LATI (solo layering/estetica)
        '------------------------------------------------
        Dim ordL As Integer = input.AccLeftOrd
        Dim ordT As Integer = input.AccTopOrd
        Dim ordR As Integer = input.AccRightOrd
        Dim ordB As Integer = input.AccBottomOrd

        Dim keyTop As Integer = If(ordT > 0, ordT, 100 + CInt(LatoTelaio.Top))
        Dim keyRight As Integer = If(ordR > 0, ordR, 100 + CInt(LatoTelaio.Right))
        Dim keyBottom As Integer = If(ordB > 0, ordB, 100 + CInt(LatoTelaio.Bottom))
        Dim keyLeft As Integer = If(ordL > 0, ordL, 100 + CInt(LatoTelaio.Left))

        Dim items As New List(Of Tuple(Of LatoTelaio, Integer))()
        If accT > 0 Then items.Add(Tuple.Create(LatoTelaio.Top, keyTop))
        If accR > 0 Then items.Add(Tuple.Create(LatoTelaio.Right, keyRight))
        If accB > 0 Then items.Add(Tuple.Create(LatoTelaio.Bottom, keyBottom))
        If accL > 0 Then items.Add(Tuple.Create(LatoTelaio.Left, keyLeft))
        items.Sort(Function(a, b) a.Item2.CompareTo(b.Item2))

        '------------------------------------------------
        ' Disegno in ordine lati (solo per sovrapposizione)
        '------------------------------------------------
        For Each it In items

            Select Case it.Item1

            '=========================
            ' TOP (span bloccato da SnapL/SnapR)
            '=========================
                Case LatoTelaio.Top

                    Dim cum As Single = 0.0F

                    For Each n In nodesTop
                        If n Is Nothing Then Continue For

                        Dim sp As Single = CSng(Math.Max(0, n.SporgenzaMM))
                        If sp <= 0 Then Continue For

                        ' ✅ usa SNAP se presente, altrimenti fallback ai totali finali
                        Dim useL As Single = CSng(If(n.SnapL.HasValue, n.SnapL.Value, accL))
                        Dim useR As Single = CSng(If(n.SnapR.HasValue, n.SnapR.Value, accR))

                        Dim r As New RectangleF(
                        baseR.X - useL,
                        baseR.Y - (cum + sp),
                        baseR.Width + useL + useR,
                        sp
                    )

                        Dim p As New GraphicsPath()
                        p.AddRectangle(r)

                        ctx.AccTop.Add(CType(p.Clone(), GraphicsPath))
                        ctx.PathAccoppiatori.AddPath(p, False)

                        ctx.AccNodes.Add(New FrameGeometryContext.AccoppiatoreRenderNode With {
    .Lato = LatoTelaio.Top,
    .ProfiloId = n.ProfiloId,
    .NodeId = n.NodeId, ' ✅ IMPORTANTISSIMO
    .Path = CType(p.Clone(), GraphicsPath)
})

                        cum += sp
                    Next

                    If ctx.AccTop.Count > 0 Then
                        Dim pTot As New GraphicsPath()
                        For Each pp In ctx.AccTop : pTot.AddPath(pp, False) : Next
                        ctx.PathAccTop = pTot
                    End If

            '=========================
            ' BOTTOM (span bloccato da SnapL/SnapR)
            '=========================
                Case LatoTelaio.Bottom

                    Dim cum As Single = 0.0F

                    For Each n In nodesBottom
                        If n Is Nothing Then Continue For

                        Dim sp As Single = CSng(Math.Max(0, n.SporgenzaMM))
                        If sp <= 0 Then Continue For

                        Dim useL As Single = CSng(If(n.SnapL.HasValue, n.SnapL.Value, accL))
                        Dim useR As Single = CSng(If(n.SnapR.HasValue, n.SnapR.Value, accR))

                        Dim r As New RectangleF(
                        baseR.X - useL,
                        baseR.Bottom + cum,
                        baseR.Width + useL + useR,
                        sp
                    )

                        Dim p As New GraphicsPath()
                        p.AddRectangle(r)

                        ctx.AccBottom.Add(CType(p.Clone(), GraphicsPath))
                        ctx.PathAccoppiatori.AddPath(p, False)

                        ctx.AccNodes.Add(New FrameGeometryContext.AccoppiatoreRenderNode With {
    .Lato = LatoTelaio.Bottom,
    .ProfiloId = n.ProfiloId,
    .NodeId = n.NodeId,
    .Path = CType(p.Clone(), GraphicsPath)
})


                        cum += sp
                    Next

                    If ctx.AccBottom.Count > 0 Then
                        Dim pTot As New GraphicsPath()
                        For Each pp In ctx.AccBottom : pTot.AddPath(pp, False) : Next
                        ctx.PathAccBottom = pTot
                    End If

            '=========================
            ' LEFT (span bloccato da SnapT/SnapB)
            '=========================
                Case LatoTelaio.Left

                    Dim cum As Single = 0.0F

                    For Each n In nodesLeft
                        If n Is Nothing Then Continue For

                        Dim sp As Single = CSng(Math.Max(0, n.SporgenzaMM))
                        If sp <= 0 Then Continue For

                        Dim useT As Single = CSng(If(n.SnapT.HasValue, n.SnapT.Value, accT))
                        Dim useB As Single = CSng(If(n.SnapB.HasValue, n.SnapB.Value, accB))

                        Dim r As New RectangleF(
                        baseR.X - (cum + sp),
                        baseR.Y - useT,
                        sp,
                        baseR.Height + useT + useB
                    )

                        Dim p As New GraphicsPath()
                        p.AddRectangle(r)

                        ctx.AccLeft.Add(CType(p.Clone(), GraphicsPath))
                        ctx.PathAccoppiatori.AddPath(p, False)

                        ctx.AccNodes.Add(New FrameGeometryContext.AccoppiatoreRenderNode With {
    .Lato = LatoTelaio.Left,
    .ProfiloId = n.ProfiloId,
    .NodeId = n.NodeId,
    .Path = CType(p.Clone(), GraphicsPath)
})


                        cum += sp
                    Next

                    If ctx.AccLeft.Count > 0 Then
                        Dim pTot As New GraphicsPath()
                        For Each pp In ctx.AccLeft : pTot.AddPath(pp, False) : Next
                        ctx.PathAccLeft = pTot
                    End If

            '=========================
            ' RIGHT (span bloccato da SnapT/SnapB)
            '=========================
                Case LatoTelaio.Right

                    Dim cum As Single = 0.0F

                    For Each n In nodesRight
                        If n Is Nothing Then Continue For

                        Dim sp As Single = CSng(Math.Max(0, n.SporgenzaMM))
                        If sp <= 0 Then Continue For

                        Dim useT As Single = CSng(If(n.SnapT.HasValue, n.SnapT.Value, accT))
                        Dim useB As Single = CSng(If(n.SnapB.HasValue, n.SnapB.Value, accB))

                        Dim r As New RectangleF(
                        baseR.Right + cum,
                        baseR.Y - useT,
                        sp,
                        baseR.Height + useT + useB
                    )

                        Dim p As New GraphicsPath()
                        p.AddRectangle(r)

                        ctx.AccRight.Add(CType(p.Clone(), GraphicsPath))
                        ctx.PathAccoppiatori.AddPath(p, False)

                        ctx.AccNodes.Add(New FrameGeometryContext.AccoppiatoreRenderNode With {
    .Lato = LatoTelaio.Right,
    .ProfiloId = n.ProfiloId,
    .NodeId = n.NodeId,
    .Path = CType(p.Clone(), GraphicsPath)
})


                        cum += sp
                    Next

                    If ctx.AccRight.Count > 0 Then
                        Dim pTot As New GraphicsPath()
                        For Each pp In ctx.AccRight : pTot.AddPath(pp, False) : Next
                        ctx.PathAccRight = pTot
                    End If

            End Select

        Next

        ctx.PathAccoppiatori.CloseAllFigures()

    End Sub








End Class

'=========================================================
' RENDERER (pixel) - usa ctx (mm) + view (stile)
'=========================================================
Public Class FrameRenderer
    Public Sub Render(g As Graphics,
                  ctx As FrameGeometryContext,
                  view As FrameViewSettings,
                  canvasSize As Size,
                  modello As ModelloElemento)

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing Then Exit Sub

        '---------------------------------------------------------
        ' Salva stato grafico originale
        '---------------------------------------------------------
        Dim oldSM As SmoothingMode = g.SmoothingMode
        Dim oldPM As PixelOffsetMode = g.PixelOffsetMode
        Dim oldIA As InterpolationMode = g.InterpolationMode

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.InterpolationMode = InterpolationMode.HighQualityBicubic

        Using mx As Matrix = BuildViewMatrix(ctx.RectLimiteQuote, view, canvasSize)

            '---------------------------------------------------------
            ' Trasformazione WORLD(mm) -> SCREEN(px)
            '---------------------------------------------------------
            g.Transform = mx

            '---------------------------------------------------------
            ' Colori base telaio / vista
            '---------------------------------------------------------
            Dim border As Color
            Dim fill As Color

            If view.Vista = TipoVista.Interna Then
                fill = view.Colori.FillInterno
                border = view.Colori.BorderInterno
            Else
                fill = view.Colori.FillEsterno
                border = view.Colori.BorderEsterno
            End If

            If fill.IsEmpty OrElse fill.A = 0 Then fill = Color.Gainsboro
            If border.IsEmpty OrElse border.A = 0 Then border = ControlPaint.DarkDark(fill)

            ' In vista interna manteniamo sempre il bordo un po’ più scuro
            If view.Vista = TipoVista.Interna Then
                border = ControlPaint.DarkDark(fill)
            End If

            Using divPenNormal As New Pen(Color.FromArgb(70, 70, 70), 1.2F),
              divPenHover As New Pen(Color.Orange, 2.4F)

                divPenNormal.LineJoin = LineJoin.Miter
                divPenNormal.MiterLimit = 2.0F
                divPenHover.LineJoin = LineJoin.Miter
                divPenHover.MiterLimit = 2.0F

                Using pn As New Pen(border, view.SpessoreBordoPx),
                  br As New SolidBrush(fill)

                    pn.LineJoin = LineJoin.Miter
                    pn.MiterLimit = 2.0F

                    '---------------------------------------------------------
                    ' Path telaio in base alla vista corrente
                    '---------------------------------------------------------
                    Dim pTelaio As GraphicsPath =
                    If(view.Vista = TipoVista.Interna, ctx.PathTelaioNominale, ctx.PathTelaioNominaleEsterno)

                    '=========================================================
                    ' 1) TELAIO INIZIALE
                    ' - Vista interna: il telaio viene disegnato subito
                    ' - Vista esterna: il telaio viene ridisegnato più tardi
                    '   per gestire bene le sovrapposizioni
                    '=========================================================
                    If view.Vista = TipoVista.Interna Then

                        If pTelaio IsNot Nothing AndAlso pTelaio.PointCount > 0 Then
                            g.FillPath(br, pTelaio)
                            g.DrawPath(pn, pTelaio)
                        End If

                        Using brAcc As New SolidBrush(fill),
                          pnAcc As New Pen(border, view.SpessoreBordoPx)

                            pnAcc.LineJoin = LineJoin.Miter
                            pnAcc.MiterLimit = 2.0F
                            pnAcc.StartCap = LineCap.Square
                            pnAcc.EndCap = LineCap.Square

                            If ctx.PathAccTop IsNot Nothing AndAlso ctx.PathAccTop.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccTop)
                            If ctx.PathAccRight IsNot Nothing AndAlso ctx.PathAccRight.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccRight)
                            If ctx.PathAccBottom IsNot Nothing AndAlso ctx.PathAccBottom.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccBottom)
                            If ctx.PathAccLeft IsNot Nothing AndAlso ctx.PathAccLeft.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccLeft)

                            If ctx.PathAccTop IsNot Nothing AndAlso ctx.PathAccTop.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccTop)
                            If ctx.PathAccRight IsNot Nothing AndAlso ctx.PathAccRight.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccRight)
                            If ctx.PathAccBottom IsNot Nothing AndAlso ctx.PathAccBottom.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccBottom)
                            If ctx.PathAccLeft IsNot Nothing AndAlso ctx.PathAccLeft.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccLeft)

                        End Using

                    End If

                    '=========================================================
                    ' 2) ROOT
                    ' - Interna: RectRootInterno
                    ' - Esterna: RectRootEsterno
                    '=========================================================
                    Dim rRoot As RectangleF =
                    If(view.Vista = TipoVista.Interna, ctx.RectRootInterno, ctx.RectRootEsterno)

                    If rRoot.Width > 0 AndAlso rRoot.Height > 0 Then

                        ' Mostra root solo se non ci sono celle/divisioni e la root non ha contenuto
                        ' CelleInterno ha sempre almeno 1 elemento (root CellId=0)
                        ' Count > 1 significa che ci sono divisioni/celle reali
                        Dim csJsonRoot As String = If(modello IsNot Nothing, modello.CellsJson, "")
                        Dim rootHaCelle As Boolean =
                            (ctx.CelleInterno IsNot Nothing AndAlso ctx.CelleInterno.Count > 1) OrElse
                            (ctx.CelleEsterno IsNot Nothing AndAlso ctx.CelleEsterno.Count > 1) OrElse
                            (ctx.AnteInputs IsNot Nothing AndAlso ctx.AnteInputs.Count > 0) OrElse
                            CellHasGlass(csJsonRoot, 0) OrElse
                            CellHasAnta(csJsonRoot, 0)

                        If Not rootHaCelle Then
                            Dim hoverRootEffettivo As Boolean =
                            view.HoverRoot AndAlso
                            view.HoverAccNodeIndex < 0 AndAlso
                            view.HoverDivNodeIndex < 0 AndAlso
                            view.HoverAntaCellIndex < 0 AndAlso
                            view.HoverCellIndex < 0 AndAlso
                            Not view.HoverLato.HasValue

                            Dim rootFill As Color = Color.Cornsilk
                            If hoverRootEffettivo Then rootFill = Color.Orange

                            Using brRoot As New SolidBrush(rootFill)
                                g.FillRectangle(brRoot, rRoot)
                            End Using
                        End If

                    End If

                    '=========================================================
                    '=========================================================
                    ' 4) RESET HIT TEST VETRO TELAIO
                    '=========================================================
                    If ctx.VetroHits Is Nothing Then
                        ctx.VetroHits = New List(Of FrameGeometryContext.VetroHit)()
                    Else
                        ctx.VetroHits.Clear()
                    End If

                    '=========================================================
                    ' 5) CONTENUTI CELLE (vetro/anta/pannello)
                    '=========================================================
                    Dim stCells As GraphicsState = g.Save()
                    Try
                        g.ResetTransform()
                        ctx.HoverVetroIndex = view.HoverVetroCellIndex
                        ctx.HoverFermavetroIndex = view.HoverFermavetroCell
                        ctx.HoverFermavetroLato = view.HoverFermavetroLato
                        CellEngine.DrawCellsContent_Screen(g, ctx, modello, view, mx)
                    Finally
                        g.Restore(stCells)
                    End Try

                    '=========================================================
                    ' 5B) CELLE VUOTE: Cornsilk/Orange DOPO CellEngine
                    ' Solo celle senza vetro e senza anta (celle da traversi)
                    '=========================================================
                    Dim stCellsFill As GraphicsState = g.Save()
                    Try
                        g.ResetTransform()
                        Dim celleFill = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
                        If celleFill IsNot Nothing AndAlso celleFill.Count > 1 Then
                            Dim csJson As String = If(modello IsNot Nothing, modello.CellsJson, "")
                            For i As Integer = 0 To celleFill.Count - 1
                                Dim cb = celleFill(i)
                                If cb Is Nothing OrElse cb.Rect.Width <= 0 OrElse cb.Rect.Height <= 0 Then Continue For
                                If CellHasGlass(csJson, cb.CellId) Then Continue For
                                If CellHasAnta(csJson, cb.CellId) Then Continue For
                                Dim isHov As Boolean = (view.HoverCellIndex = i)
                                Dim pts() As PointF = {New PointF(cb.Rect.Left, cb.Rect.Top),
                                                       New PointF(cb.Rect.Right, cb.Rect.Bottom)}
                                mx.TransformPoints(pts)
                                Dim x1 As Single = Math.Min(pts(0).X, pts(1).X)
                                Dim y1 As Single = Math.Min(pts(0).Y, pts(1).Y)
                                Dim x2 As Single = Math.Max(pts(0).X, pts(1).X)
                                Dim y2 As Single = Math.Max(pts(0).Y, pts(1).Y)
                                Dim rFill As New RectangleF(x1, y1, x2 - x1, y2 - y1)
                                If rFill.Width <= 0 OrElse rFill.Height <= 0 Then Continue For
                                Using brFill As New SolidBrush(If(isHov, Color.Orange, Color.Cornsilk))
                                    g.FillRectangle(brFill, rFill)
                                End Using
                            Next
                        End If
                    Finally
                        g.Restore(stCellsFill)
                    End Try

                    '=========================================================
                    ' 6) DIVISIONI (montanti / traversi)
                    '=========================================================
                    Dim nodesDiv As List(Of FrameGeometryContext.DivisioneRenderNode) = ctx.DivNodes
                    Dim pathDivFallback = If(view.Vista = TipoVista.Esterna, ctx.PathDivisioniEsterno, ctx.PathDivisioniInterno)

                    If nodesDiv IsNot Nothing AndAlso nodesDiv.Count > 0 Then

                        Using brDiv As New SolidBrush(fill)

                            For i As Integer = 0 To nodesDiv.Count - 1

                                Dim n = nodesDiv(i)
                                If n Is Nothing OrElse n.Path Is Nothing OrElse n.Path.PointCount = 0 Then Continue For

                                Dim isHover As Boolean = (view.HoverDivNodeIndex = i)

                                If isHover Then
                                    Using brHover As New SolidBrush(Color.Orange)
                                        g.FillPath(brHover, n.Path)
                                    End Using
                                    g.DrawPath(divPenHover, n.Path)
                                Else
                                    g.FillPath(brDiv, n.Path)
                                    g.DrawPath(divPenNormal, n.Path)
                                End If

                            Next

                        End Using

                    Else

                        If pathDivFallback IsNot Nothing AndAlso pathDivFallback.PointCount > 0 Then
                            Using brDiv2 As New SolidBrush(fill)
                                g.FillPath(brDiv2, pathDivFallback)
                            End Using
                            g.DrawPath(divPenNormal, pathDivFallback)
                        End If

                    End If

                    '=========================================================
                    ' 7) Override BOTTOM speciale T2 / T3
                    '=========================================================
                    If ctx.FrameTypeId = CInt(FrameType.TF02_45_INT90) OrElse
                   ctx.FrameTypeId = CInt(FrameType.TF03_45_EST90) Then
                        DisegnaBottomSpecialeT2T3(g, ctx, view)
                    End If

                    '=========================================================
                    ' 8) Taglio Zeta
                    '=========================================================
                    DisegnaTaglioZeta(g, ctx, view)

                    '=========================================================
                    ' 9) Selezione lato telaio
                    '=========================================================
                    If view.SelectedLato.HasValue Then
                        DisegnaSelectedLato(g, ctx, view, view.SelectedLato.Value)
                    End If

                    '=========================================================
                    ' 10) ANTE
                    ' - Disegno normale ante
                    ' - I relativi HIT SCREEN vengono rigenerati qui
                    ' - Nessuna inversione Left/Right in vista esterna:
                    '   lo specchio deve già essere coerente nei dati/hit test
                    '=========================================================
                    If ctx.HandleHits Is Nothing Then
                        ctx.HandleHits = New List(Of FrameGeometryContext.HandleHit)()
                    Else
                        ctx.HandleHits.Clear()
                    End If

                    If ctx.AntaVetroHits Is Nothing Then
                        ctx.AntaVetroHits = New List(Of FrameGeometryContext.AntaVetroHit)()
                    Else
                        ctx.AntaVetroHits.Clear()
                    End If

                    If ctx.AntaFermavetroHits Is Nothing Then
                        ctx.AntaFermavetroHits = New List(Of FrameGeometryContext.AntaFermavetroHit)()
                    Else
                        ctx.AntaFermavetroHits.Clear()
                    End If

                    If ctx.AntaScambioHits Is Nothing Then
                        ctx.AntaScambioHits = New List(Of FrameGeometryContext.AntaScambioHit)()
                    Else
                        ctx.AntaScambioHits.Clear()
                    End If

                    If ctx.AnteInputs IsNot Nothing AndAlso ctx.AnteInputs.Count > 0 Then

                        Dim antaEngine As New AntaEngine()

                        If view.Vista = TipoVista.Esterna Then

                            For i As Integer = ctx.AnteInputs.Count - 1 To 0 Step -1

                                Dim antaInput As AntaInput = ctx.AnteInputs(i)
                                If antaInput Is Nothing Then Continue For

                                If antaInput.CellIndex = view.HoverManigliaCellIndex AndAlso
                               antaInput.AntaIndexInCell = view.HoverManigliaModuleIndex Then

                                    antaInput.HoverPart = AntaPartType.Maniglia
                                    antaInput.HoverLato = AntaLatoHover.None

                                ElseIf antaInput.CellIndex = view.HoverScambioCellIndex AndAlso
                                   antaInput.AntaIndexInCell = view.HoverScambioModuleIndex Then

                                    antaInput.HoverPart = AntaPartType.ScambioBattuta
                                    antaInput.HoverLato = AntaLatoHover.None

                                ElseIf antaInput.CellIndex = view.HoverAntaCellIndex AndAlso
                                   antaInput.AntaIndexInCell = view.HoverAntaModuleIndex Then

                                    antaInput.HoverPart = AntaPartType.Anta
                                    antaInput.HoverLato = view.HoverAntaLato

                                ElseIf antaInput.CellIndex = view.HoverAntaFermavetroCell AndAlso
                                   antaInput.AntaIndexInCell = view.HoverAntaFermavetroModule Then

                                    antaInput.HoverPart = AntaPartType.Fermavetro
                                    antaInput.HoverLato = AntaLatoHover.None
                                    antaInput.HoverFermavetroLato = view.HoverAntaFermavetroLato

                                Else
                                    antaInput.HoverPart = AntaPartType.None
                                    antaInput.HoverLato = AntaLatoHover.None
                                End If

                                ' Vetro hover: NON impostare HoverPart.Vetro qui - il colore arancione lo gestisce solo LAST2
                                ' (se impostiamo Vetro, DisegnaAnta colorerebbe tutta l'anta in arancione)

                                Dim ctxAntaHit As AntaGeometryContext = (New AntaGeometryBuilder()).Build(antaInput)

                                If ctxAntaHit IsNot Nothing Then

                                    If ctxAntaHit.RectVetro.Width > 0 AndAlso ctxAntaHit.RectVetro.Height > 0 Then

                                        Dim p1() As PointF = {New PointF(ctxAntaHit.RectVetro.Left, ctxAntaHit.RectVetro.Top)}
                                        Dim p2() As PointF = {New PointF(ctxAntaHit.RectVetro.Right, ctxAntaHit.RectVetro.Bottom)}

                                        mx.TransformPoints(p1)
                                        mx.TransformPoints(p2)

                                        Dim rVetroScreen As New RectangleF(
                                        Math.Min(p1(0).X, p2(0).X),
                                        Math.Min(p1(0).Y, p2(0).Y),
                                        Math.Abs(p2(0).X - p1(0).X),
                                        Math.Abs(p2(0).Y - p1(0).Y)
                                    )

                                        ctx.AntaVetroHits.Add(New FrameGeometryContext.AntaVetroHit With {
                                        .CellIndex = antaInput.CellIndex,
                                        .ModuleIndex = antaInput.AntaIndexInCell,
                                        .RectScreen = rVetroScreen,
                                        .VetroId = If(antaInput.InnerCells IsNot Nothing AndAlso antaInput.InnerCells.Count > 0 AndAlso antaInput.InnerCells(0).Fill IsNot Nothing, antaInput.InnerCells(0).Fill.VetroId, 0),
                                        .CellWMm = CInt(Math.Round(ctxAntaHit.RectVetro.Width)),
                                        .CellHMm = CInt(Math.Round(ctxAntaHit.RectVetro.Height)),
                                        .ConnStr = If(antaInput.ConnStr IsNot Nothing, antaInput.ConnStr, "")
                                    })

                                        ' Fermavetro hit: 4 lati (solo se fermavetro presente)
                                        Dim fvId As Integer = If(antaInput.InnerCells IsNot Nothing AndAlso antaInput.InnerCells.Count > 0 AndAlso antaInput.InnerCells(0).Fill IsNot Nothing, antaInput.InnerCells(0).Fill.FermavetroId, 0)
                                        If fvId > 0 Then
                                            Dim kA As Single = ctxAntaHit.RebateAntaPx
                                            ' Rects espansi di kAnta per i 4 lati
                                            Dim rFvE As New RectangleF(ctxAntaHit.RectVetro.Left - kA, ctxAntaHit.RectVetro.Top - kA, ctxAntaHit.RectVetro.Width + 2 * kA, ctxAntaHit.RectVetro.Height + 2 * kA)
                                            Dim rv As RectangleF = ctxAntaHit.RectVetro
                                            ' 4 band rects in world coords
                                            Dim sideRects() As (lato As Integer, wr As RectangleF) = {
                                                (FermavetroEngine.LATO_TOP, New RectangleF(rFvE.Left, rFvE.Top, rFvE.Width, kA)),
                                                (FermavetroEngine.LATO_BOTTOM, New RectangleF(rFvE.Left, rv.Bottom, rFvE.Width, kA)),
                                                (FermavetroEngine.LATO_LEFT, New RectangleF(rFvE.Left, rv.Top, kA, rv.Height)),
                                                (FermavetroEngine.LATO_RIGHT, New RectangleF(rv.Right, rv.Top, kA, rv.Height))
                                            }
                                            For Each sr In sideRects
                                                Dim fv1() As PointF = {New PointF(sr.wr.Left, sr.wr.Top)}
                                                Dim fv2() As PointF = {New PointF(sr.wr.Right, sr.wr.Bottom)}
                                                mx.TransformPoints(fv1)
                                                mx.TransformPoints(fv2)
                                                Dim rSc As New RectangleF(Math.Min(fv1(0).X, fv2(0).X), Math.Min(fv1(0).Y, fv2(0).Y), Math.Abs(fv2(0).X - fv1(0).X), Math.Abs(fv2(0).Y - fv1(0).Y))
                                                ctx.AntaFermavetroHits.Add(New FrameGeometryContext.AntaFermavetroHit With {
                                                    .CellIndex = antaInput.CellIndex,
                                                    .ModuleIndex = antaInput.AntaIndexInCell,
                                                    .Lato = sr.lato,
                                                    .RectScreen = rSc
                                                })
                                            Next
                                        End If

                                    End If

                                    If ctxAntaHit.PathScambioBattuta IsNot Nothing AndAlso
                                   ctxAntaHit.PathScambioBattuta.PointCount > 0 Then

                                        Dim rScambio As RectangleF = ctxAntaHit.PathScambioBattuta.GetBounds()

                                        Dim s1() As PointF = {New PointF(rScambio.Left, rScambio.Top)}
                                        Dim s2() As PointF = {New PointF(rScambio.Right, rScambio.Bottom)}

                                        mx.TransformPoints(s1)
                                        mx.TransformPoints(s2)

                                        Dim rScambioScreen As New RectangleF(
                                        Math.Min(s1(0).X, s2(0).X),
                                        Math.Min(s1(0).Y, s2(0).Y),
                                        Math.Abs(s2(0).X - s1(0).X),
                                        Math.Abs(s2(0).Y - s1(0).Y)
                                    )

                                        ctx.AntaScambioHits.Add(New FrameGeometryContext.AntaScambioHit With {
                                        .CellIndex = antaInput.CellIndex,
                                        .ModuleIndex = antaInput.AntaIndexInCell,
                                        .RectScreen = rScambioScreen
                                    })

                                    End If

                                End If

                                antaEngine.DisegnaAnta(g, antaInput)

                                Dim _antaHasGlass As Boolean = False
                                If antaInput.InnerCells IsNot Nothing Then
                                    For Each _ic As TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec In antaInput.InnerCells
                                        If _ic IsNot Nothing AndAlso _ic.Fill IsNot Nothing AndAlso
                                           _ic.Fill.Kind = 1 AndAlso _ic.Fill.VetroId > 0 Then
                                            _antaHasGlass = True : Exit For
                                        End If
                                    Next
                                End If
                                If Not _antaHasGlass AndAlso ctxAntaHit IsNot Nothing Then
                                    Dim _rSym As RectangleF = ctxAntaHit.RectInnerLight
                                    If _rSym.Width <= 0 OrElse _rSym.Height <= 0 Then
                                        _rSym = ctxAntaHit.RectAnta
                                        Dim _mS As Single = Math.Min(_rSym.Width, _rSym.Height) * 0.15F
                                        If _mS > 0 Then _rSym = New RectangleF(_rSym.Left + _mS, _rSym.Top + _mS, _rSym.Width - _mS * 2, _rSym.Height - _mS * 2)
                                    End If
                                    If _rSym.Width > 4 AndAlso _rSym.Height > 4 Then
                                        Using _brY As New SolidBrush(Color.FromArgb(255, 255, 252, 200))
                                            g.FillRectangle(_brY, _rSym)
                                        End Using
                                        Dim _mg As Single = Math.Min(_rSym.Width, _rSym.Height) * 0.05F
                                        Using _pSym As New Pen(Color.FromArgb(40, 40, 40), 3.0F)
                                            _pSym.DashStyle = Drawing2D.DashStyle.Dash
                                            _pSym.DashPattern = New Single() {6.0F, 4.0F}
                                            Dim _hL As Boolean = (antaInput.HingeSide = AntaHingeSide.Left OrElse antaInput.HingeSide = AntaHingeSide.None)
                                            Dim _sP As PointF, _mP As PointF, _eP As PointF
                                            If _hL Then
                                                _sP = New PointF(_rSym.Left + _mg, _rSym.Top + _mg)
                                                _mP = New PointF(_rSym.Right - _mg, _rSym.Top + _rSym.Height / 2.0F)
                                                _eP = New PointF(_rSym.Left + _mg, _rSym.Bottom - _mg)
                                            Else
                                                _sP = New PointF(_rSym.Right - _mg, _rSym.Top + _mg)
                                                _mP = New PointF(_rSym.Left + _mg, _rSym.Top + _rSym.Height / 2.0F)
                                                _eP = New PointF(_rSym.Right - _mg, _rSym.Bottom - _mg)
                                            End If
                                            g.DrawLine(_pSym, _sP, _mP)
                                            g.DrawLine(_pSym, _mP, _eP)
                                        End Using
                                    End If
                                End If

                            Next

                        Else

                            For Each antaInput As AntaInput In ctx.AnteInputs

                                If antaInput Is Nothing Then Continue For

                                If antaInput.CellIndex = view.HoverManigliaCellIndex AndAlso
                               antaInput.AntaIndexInCell = view.HoverManigliaModuleIndex Then

                                    antaInput.HoverPart = AntaPartType.Maniglia
                                    antaInput.HoverLato = AntaLatoHover.None

                                ElseIf antaInput.CellIndex = view.HoverScambioCellIndex AndAlso
                                   antaInput.AntaIndexInCell = view.HoverScambioModuleIndex Then

                                    antaInput.HoverPart = AntaPartType.ScambioBattuta
                                    antaInput.HoverLato = AntaLatoHover.None

                                ElseIf antaInput.CellIndex = view.HoverAntaCellIndex AndAlso
                                   antaInput.AntaIndexInCell = view.HoverAntaModuleIndex Then

                                    antaInput.HoverPart = AntaPartType.Anta
                                    antaInput.HoverLato = view.HoverAntaLato

                                ElseIf antaInput.CellIndex = view.HoverAntaFermavetroCell AndAlso
                                   antaInput.AntaIndexInCell = view.HoverAntaFermavetroModule Then

                                    antaInput.HoverPart = AntaPartType.Fermavetro
                                    antaInput.HoverLato = AntaLatoHover.None
                                    antaInput.HoverFermavetroLato = view.HoverAntaFermavetroLato

                                Else
                                    antaInput.HoverPart = AntaPartType.None
                                    antaInput.HoverLato = AntaLatoHover.None
                                End If

                                ' Vetro hover: NON impostare HoverPart.Vetro - lo gestisce LAST2

                                Dim ctxAntaHit As AntaGeometryContext = (New AntaGeometryBuilder()).Build(antaInput)

                                If ctxAntaHit IsNot Nothing Then

                                    If ctxAntaHit.RectVetro.Width > 0 AndAlso
                                   ctxAntaHit.RectVetro.Height > 0 Then

                                        Dim p1() As PointF = {New PointF(ctxAntaHit.RectVetro.Left, ctxAntaHit.RectVetro.Top)}
                                        Dim p2() As PointF = {New PointF(ctxAntaHit.RectVetro.Right, ctxAntaHit.RectVetro.Bottom)}

                                        mx.TransformPoints(p1)
                                        mx.TransformPoints(p2)

                                        Dim rVetroScreen As New RectangleF(
                                        Math.Min(p1(0).X, p2(0).X),
                                        Math.Min(p1(0).Y, p2(0).Y),
                                        Math.Abs(p2(0).X - p1(0).X),
                                        Math.Abs(p2(0).Y - p1(0).Y)
                                    )

                                        ctx.AntaVetroHits.Add(New FrameGeometryContext.AntaVetroHit With {
                                        .CellIndex = antaInput.CellIndex,
                                        .ModuleIndex = antaInput.AntaIndexInCell,
                                        .RectScreen = rVetroScreen,
                                        .VetroId = If(antaInput.InnerCells IsNot Nothing AndAlso antaInput.InnerCells.Count > 0 AndAlso antaInput.InnerCells(0).Fill IsNot Nothing, antaInput.InnerCells(0).Fill.VetroId, 0),
                                        .CellWMm = CInt(Math.Round(ctxAntaHit.RectVetro.Width)),
                                        .CellHMm = CInt(Math.Round(ctxAntaHit.RectVetro.Height)),
                                        .ConnStr = If(antaInput.ConnStr IsNot Nothing, antaInput.ConnStr, "")
                                    })

                                        ' Fermavetro hit: 4 lati (solo se fermavetro presente)
                                        Dim fvId2 As Integer = If(antaInput.InnerCells IsNot Nothing AndAlso antaInput.InnerCells.Count > 0 AndAlso antaInput.InnerCells(0).Fill IsNot Nothing, antaInput.InnerCells(0).Fill.FermavetroId, 0)
                                        If fvId2 > 0 Then
                                            Dim kA2 As Single = ctxAntaHit.RebateAntaPx
                                            Dim rFvI As New RectangleF(ctxAntaHit.RectVetro.Left - kA2, ctxAntaHit.RectVetro.Top - kA2, ctxAntaHit.RectVetro.Width + 2 * kA2, ctxAntaHit.RectVetro.Height + 2 * kA2)
                                            Dim rv2 As RectangleF = ctxAntaHit.RectVetro
                                            Dim sideRects2() As (lato As Integer, wr As RectangleF) = {
                                                (FermavetroEngine.LATO_TOP, New RectangleF(rFvI.Left, rFvI.Top, rFvI.Width, kA2)),
                                                (FermavetroEngine.LATO_BOTTOM, New RectangleF(rFvI.Left, rv2.Bottom, rFvI.Width, kA2)),
                                                (FermavetroEngine.LATO_LEFT, New RectangleF(rFvI.Left, rv2.Top, kA2, rv2.Height)),
                                                (FermavetroEngine.LATO_RIGHT, New RectangleF(rv2.Right, rv2.Top, kA2, rv2.Height))
                                            }
                                            For Each sr2 In sideRects2
                                                Dim fvi1() As PointF = {New PointF(sr2.wr.Left, sr2.wr.Top)}
                                                Dim fvi2() As PointF = {New PointF(sr2.wr.Right, sr2.wr.Bottom)}
                                                mx.TransformPoints(fvi1)
                                                mx.TransformPoints(fvi2)
                                                Dim rSc2 As New RectangleF(Math.Min(fvi1(0).X, fvi2(0).X), Math.Min(fvi1(0).Y, fvi2(0).Y), Math.Abs(fvi2(0).X - fvi1(0).X), Math.Abs(fvi2(0).Y - fvi1(0).Y))
                                                ctx.AntaFermavetroHits.Add(New FrameGeometryContext.AntaFermavetroHit With {
                                                    .CellIndex = antaInput.CellIndex,
                                                    .ModuleIndex = antaInput.AntaIndexInCell,
                                                    .Lato = sr2.lato,
                                                    .RectScreen = rSc2
                                                })
                                            Next
                                        End If

                                    End If

                                    If ctxAntaHit.PathScambioBattuta IsNot Nothing AndAlso
                                   ctxAntaHit.PathScambioBattuta.PointCount > 0 Then

                                        Dim rScambio As RectangleF = ctxAntaHit.PathScambioBattuta.GetBounds()

                                        Dim p1() As PointF = {New PointF(rScambio.Left, rScambio.Top)}
                                        Dim p2() As PointF = {New PointF(rScambio.Right, rScambio.Bottom)}

                                        mx.TransformPoints(p1)
                                        mx.TransformPoints(p2)

                                        Dim rScambioScreen As New RectangleF(
                                        Math.Min(p1(0).X, p2(0).X),
                                        Math.Min(p1(0).Y, p2(0).Y),
                                        Math.Abs(p2(0).X - p1(0).X),
                                        Math.Abs(p2(0).Y - p1(0).Y)
                                    )

                                        ctx.AntaScambioHits.Add(New FrameGeometryContext.AntaScambioHit With {
                                        .CellIndex = antaInput.CellIndex,
                                        .ModuleIndex = antaInput.AntaIndexInCell,
                                        .RectScreen = rScambioScreen
                                    })

                                    End If

                                End If

                                antaEngine.DisegnaAnta(g, antaInput)

                                Dim _antaHasGlass As Boolean = False
                                If antaInput.InnerCells IsNot Nothing Then
                                    For Each _ic As TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec In antaInput.InnerCells
                                        If _ic IsNot Nothing AndAlso _ic.Fill IsNot Nothing AndAlso
                                           _ic.Fill.Kind = 1 AndAlso _ic.Fill.VetroId > 0 Then
                                            _antaHasGlass = True : Exit For
                                        End If
                                    Next
                                End If
                                If Not _antaHasGlass AndAlso ctxAntaHit IsNot Nothing Then
                                    Dim _rSym As RectangleF = ctxAntaHit.RectInnerLight
                                    If _rSym.Width <= 0 OrElse _rSym.Height <= 0 Then
                                        _rSym = ctxAntaHit.RectAnta
                                        Dim _mS As Single = Math.Min(_rSym.Width, _rSym.Height) * 0.15F
                                        If _mS > 0 Then _rSym = New RectangleF(_rSym.Left + _mS, _rSym.Top + _mS, _rSym.Width - _mS * 2, _rSym.Height - _mS * 2)
                                    End If
                                    If _rSym.Width > 4 AndAlso _rSym.Height > 4 Then
                                        Using _brY As New SolidBrush(Color.FromArgb(255, 255, 252, 200))
                                            g.FillRectangle(_brY, _rSym)
                                        End Using
                                        Dim _mg As Single = Math.Min(_rSym.Width, _rSym.Height) * 0.05F
                                        Using _pSym As New Pen(Color.FromArgb(40, 40, 40), 3.0F)
                                            _pSym.DashStyle = Drawing2D.DashStyle.Dash
                                            _pSym.DashPattern = New Single() {6.0F, 4.0F}
                                            Dim _hL As Boolean = (antaInput.HingeSide = AntaHingeSide.Left OrElse antaInput.HingeSide = AntaHingeSide.None)
                                            Dim _sP As PointF, _mP As PointF, _eP As PointF
                                            If _hL Then
                                                _sP = New PointF(_rSym.Left + _mg, _rSym.Top + _mg)
                                                _mP = New PointF(_rSym.Right - _mg, _rSym.Top + _rSym.Height / 2.0F)
                                                _eP = New PointF(_rSym.Left + _mg, _rSym.Bottom - _mg)
                                            Else
                                                _sP = New PointF(_rSym.Right - _mg, _rSym.Top + _mg)
                                                _mP = New PointF(_rSym.Left + _mg, _rSym.Top + _rSym.Height / 2.0F)
                                                _eP = New PointF(_rSym.Right - _mg, _rSym.Bottom - _mg)
                                            End If
                                            g.DrawLine(_pSym, _sP, _mP)
                                            g.DrawLine(_pSym, _mP, _eP)
                                        End Using
                                    End If
                                End If

                            Next

                        End If

                    End If

                    '=========================================================
                    ' 11) SCAMBIO BATTUTA
                    '=========================================================
                    If ctx.AnteInputs IsNot Nothing AndAlso ctx.AnteInputs.Count > 0 Then

                        Using pnSc As New Pen(border, view.SpessoreBordoPx)

                            pnSc.LineJoin = LineJoin.Miter
                            pnSc.MiterLimit = 2.0F

                            For Each antaInput As AntaInput In ctx.AnteInputs

                                If antaInput Is Nothing Then Continue For
                                If Not antaInput.HasScambioBattuta Then Continue For

                                Dim ctxAnta As AntaGeometryContext = (New AntaGeometryBuilder()).Build(antaInput)
                                If ctxAnta Is Nothing Then Continue For

                                If ctxAnta.PathScambioBattuta IsNot Nothing AndAlso
                               ctxAnta.PathScambioBattuta.PointCount > 0 Then

                                    Dim fillScambio As Color = fill

                                    If antaInput.CellIndex = view.HoverScambioCellIndex AndAlso
                                   antaInput.AntaIndexInCell = view.HoverScambioModuleIndex Then
                                        fillScambio = Color.Orange
                                    End If

                                    Using brSc As New SolidBrush(fillScambio)
                                        g.FillPath(brSc, ctxAnta.PathScambioBattuta)
                                    End Using

                                    g.DrawPath(pnSc, ctxAnta.PathScambioBattuta)

                                End If

                            Next

                        End Using

                    End If

                    '=========================================================
                    ' 12) TELAIO + ACCOPPIATORI FINALI SOLO IN ESTERNA
                    ' - Ridisegnati dopo le ante per mantenere la lettura corretta
                    '=========================================================
                    If view.Vista = TipoVista.Esterna Then

                        Dim stTelaioExt As GraphicsState = g.Save()
                        Try
                            ' Gestisci il clipping per evitare che il telaio venga disegnato sopra altri elementi
                            If ctx.RectRootEsterno.Width > 0 AndAlso ctx.RectRootEsterno.Height > 0 Then
                                Dim rClip As Rectangle = Rectangle.Truncate(ctx.RectRootEsterno)
                                If rClip.Width > 0 AndAlso rClip.Height > 0 Then
                                    g.ExcludeClip(rClip)
                                End If
                            End If

                            ' Disegna il rettangolo di base per il telaio
                            If pTelaio IsNot Nothing AndAlso pTelaio.PointCount > 0 Then
                                Dim rBoundsTelaio As RectangleF = pTelaio.GetBounds()
                                g.FillRectangle(br, rBoundsTelaio)
                            End If
                        Finally
                            g.Restore(stTelaioExt)
                        End Try

                        ' Disegna il contorno del telaio
                        If pTelaio IsNot Nothing AndAlso pTelaio.PointCount > 0 Then
                            g.DrawPath(pn, pTelaio)
                        End If

                        ' Gestione accoppiatori e parti speciali del telaio
                        Using brAcc As New SolidBrush(fill),
          pnAcc As New Pen(border, view.SpessoreBordoPx)

                            pnAcc.LineJoin = LineJoin.Miter
                            pnAcc.MiterLimit = 2.0F
                            pnAcc.StartCap = LineCap.Square
                            pnAcc.EndCap = LineCap.Square

                            ' Disegna gli accoppiatori (top, right, bottom, left) solo se sono presenti
                            If ctx.PathAccTop IsNot Nothing AndAlso ctx.PathAccTop.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccTop)
                            If ctx.PathAccRight IsNot Nothing AndAlso ctx.PathAccRight.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccRight)
                            If ctx.PathAccBottom IsNot Nothing AndAlso ctx.PathAccBottom.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccBottom)
                            If ctx.PathAccLeft IsNot Nothing AndAlso ctx.PathAccLeft.PointCount > 0 Then g.FillPath(brAcc, ctx.PathAccLeft)

                            ' Disegna i bordi degli accoppiatori
                            If ctx.PathAccTop IsNot Nothing AndAlso ctx.PathAccTop.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccTop)
                            If ctx.PathAccRight IsNot Nothing AndAlso ctx.PathAccRight.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccRight)
                            If ctx.PathAccBottom IsNot Nothing AndAlso ctx.PathAccBottom.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccBottom)
                            If ctx.PathAccLeft IsNot Nothing AndAlso ctx.PathAccLeft.PointCount > 0 Then g.DrawPath(pnAcc, ctx.PathAccLeft)
                        End Using

                        ' Gestisci l'hover sugli accoppiatori o altri componenti
                        '=========================================================
                        ' Se il mouse è sopra l'accoppiatore, coloralo con un colore di hover
                        If view.HoverAccNodeIndex >= 0 AndAlso ctx.AccNodes IsNot Nothing AndAlso
       view.HoverAccNodeIndex < ctx.AccNodes.Count Then

                            Dim n = ctx.AccNodes(view.HoverAccNodeIndex)
                            If n IsNot Nothing AndAlso n.Path IsNot Nothing AndAlso n.Path.PointCount > 0 Then
                                Using brHoverAcc As New SolidBrush(Color.Orange),
                  pnHoverAcc As New Pen(Color.DarkOrange, Math.Max(2.0F, view.SpessoreBordoPx + 1.2F))

                                    pnHoverAcc.LineJoin = LineJoin.Miter
                                    pnHoverAcc.MiterLimit = 2.0F

                                    ' Disegna l'accoppiatore con il colore di hover
                                    g.FillPath(brHoverAcc, n.Path)
                                    g.DrawPath(pnHoverAcc, n.Path)
                                End Using
                            End If
                        End If

                        ' Gestisci l'hover del lato specifico (sinistro, destro, superiore, inferiore)
                        ' - Colora solo il lato corretto (non l'opposto)
                        If view.HoverLato.HasValue Then
                            Select Case view.HoverLato.Value
                                Case LatoTelaio.Left
                                    If ctx.PathAccLeft IsNot Nothing AndAlso ctx.PathAccLeft.PointCount > 0 Then g.FillPath(New SolidBrush(Color.Orange), ctx.PathAccLeft)
                                Case LatoTelaio.Right
                                    If ctx.PathAccRight IsNot Nothing AndAlso ctx.PathAccRight.PointCount > 0 Then g.FillPath(New SolidBrush(Color.Orange), ctx.PathAccRight)
                                Case LatoTelaio.Top
                                    If ctx.PathAccTop IsNot Nothing AndAlso ctx.PathAccTop.PointCount > 0 Then g.FillPath(New SolidBrush(Color.Orange), ctx.PathAccTop)
                                Case LatoTelaio.Bottom
                                    If ctx.PathAccBottom IsNot Nothing AndAlso ctx.PathAccBottom.PointCount > 0 Then g.FillPath(New SolidBrush(Color.Orange), ctx.PathAccBottom)
                            End Select
                        End If
                    End If

                    '=========================================================
                    ' 13) OVERLAY HOVER FINALE
                    ' - Qualsiasi geometria hoverata viene ridisegnata per ultima
                    ' - Così resta sempre sopra tutto sia in vista interna che esterna
                    ' - FUTURO FERMAVETRO:
                    '   quando avremo PathFermaVetroTop/Right/Bottom/Left
                    '   andrà aggiunto qui un overlay dedicato come per l’anta
                    '=========================================================

                    '---------------------------------------------------------
                    ' 13A) Hover lato telaio
                    '---------------------------------------------------------
                    If view.HoverLato.HasValue AndAlso
                   view.HoverAccNodeIndex < 0 AndAlso
                   view.HoverDivNodeIndex < 0 AndAlso
                   view.HoverCellIndex < 0 AndAlso
                   view.HoverAntaCellIndex < 0 AndAlso
                   view.HoverAntaVetroCellIndex < 0 AndAlso
                   view.HoverManigliaCellIndex < 0 AndAlso
                   view.HoverScambioCellIndex < 0 Then

                        DisegnaHoverLato(g, ctx, view, view.HoverLato.Value)

                    End If

                    '---------------------------------------------------------
                    ' 13B) Hover accoppiatore
                    '---------------------------------------------------------
                    If view.HoverAccNodeIndex >= 0 AndAlso
                   ctx.AccNodes IsNot Nothing AndAlso
                   view.HoverAccNodeIndex < ctx.AccNodes.Count Then

                        Dim n = ctx.AccNodes(view.HoverAccNodeIndex)
                        If n IsNot Nothing AndAlso n.Path IsNot Nothing AndAlso n.Path.PointCount > 0 Then
                            Using brHoverAcc As New SolidBrush(Color.Orange),
                              pnHoverAcc As New Pen(Color.DarkOrange, Math.Max(2.0F, view.SpessoreBordoPx + 1.2F))

                                pnHoverAcc.LineJoin = LineJoin.Miter
                                pnHoverAcc.MiterLimit = 2.0F

                                g.FillPath(brHoverAcc, n.Path)
                                g.DrawPath(pnHoverAcc, n.Path)
                            End Using
                        End If

                    End If

                    '---------------------------------------------------------
                    ' 13C) Hover anta / lato anta / vetro anta / maniglia / scambio
                    ' - Ridisegniamo SOLO l’anta target
                    ' - Se HoverAntaLato è valorizzato si colora solo quel profilo
                    '---------------------------------------------------------
                    If ctx.AnteInputs IsNot Nothing AndAlso ctx.AnteInputs.Count > 0 Then

                        Dim antaEngineFinal As New AntaEngine()

                        For Each antaInput As AntaInput In ctx.AnteInputs

                            If antaInput Is Nothing Then Continue For

                            Dim isTarget As Boolean = False
                            antaInput.HoverPart = AntaPartType.None
                            antaInput.HoverLato = AntaLatoHover.None

                            If antaInput.CellIndex = view.HoverManigliaCellIndex AndAlso
                           antaInput.AntaIndexInCell = view.HoverManigliaModuleIndex Then

                                antaInput.HoverPart = AntaPartType.Maniglia
                                isTarget = True

                            ElseIf antaInput.CellIndex = view.HoverScambioCellIndex AndAlso
                               antaInput.AntaIndexInCell = view.HoverScambioModuleIndex Then

                                Dim ctxSc As AntaGeometryContext = (New AntaGeometryBuilder()).Build(antaInput)
                                If ctxSc IsNot Nothing AndAlso
                                   ctxSc.PathScambioBattuta IsNot Nothing AndAlso
                                   ctxSc.PathScambioBattuta.PointCount > 0 Then
                                    Using brSc As New SolidBrush(Color.Orange),
                                          pnSc As New Pen(Color.DarkOrange, 3.0F)
                                        pnSc.LineJoin = LineJoin.Miter
                                        pnSc.MiterLimit = 2.0F
                                        g.FillPath(brSc, ctxSc.PathScambioBattuta)
                                        g.DrawPath(pnSc, ctxSc.PathScambioBattuta)
                                    End Using
                                End If
                                Exit For

                            ElseIf antaInput.CellIndex = view.HoverAntaVetroCellIndex AndAlso
                               antaInput.AntaIndexInCell = view.HoverAntaVetroModuleIndex Then

                                ' Hover vetro: colore arancione gestito da LAST2 (AntaVetroHits)
                                ' NON ridisegnare l'anta qui - i profili restano grigi, solo il vetro diventa arancione
                                isTarget = False

                            ElseIf antaInput.CellIndex = view.HoverAntaCellIndex AndAlso
                               antaInput.AntaIndexInCell = view.HoverAntaModuleIndex Then

                                If view.HoverAntaLato <> AntaLatoHover.None Then

                                    ' Disegna SOLO il profilo specifico sopra tutto (senza ridisegnare l'anta intera)
                                    Dim ctxLato As AntaGeometryContext = (New AntaGeometryBuilder()).Build(antaInput)
                                    If ctxLato IsNot Nothing Then
                                        Dim pathLato As GraphicsPath = Nothing
                                        Select Case view.HoverAntaLato
                                            Case AntaLatoHover.Top : pathLato = ctxLato.PathAntaTop
                                            Case AntaLatoHover.Bottom : pathLato = ctxLato.PathAntaBottom
                                            Case AntaLatoHover.Left : pathLato = ctxLato.PathAntaLeft
                                            Case AntaLatoHover.Right : pathLato = ctxLato.PathAntaRight
                                        End Select
                                        If pathLato IsNot Nothing AndAlso pathLato.PointCount > 0 Then
                                            Using brH As New SolidBrush(Color.Orange),
                                                  pnH As New Pen(Color.DarkOrange, 3.0F)
                                                pnH.LineJoin = LineJoin.Miter
                                                pnH.MiterLimit = 2.0F
                                                g.FillPath(brH, pathLato)
                                                g.DrawPath(pnH, pathLato)
                                            End Using
                                        End If
                                    End If
                                    Exit For

                                Else
                                    antaInput.HoverPart = AntaPartType.Anta
                                    antaInput.HoverLato = AntaLatoHover.None
                                    isTarget = True
                                End If

                            End If

                            If isTarget Then
                                antaEngineFinal.DisegnaAnta(g, antaInput)
                                Exit For
                            End If

                        Next

                    End If

                End Using
            End Using

            '=========================================================
            ' QUOTE in SCREEN
            '=========================================================
            g.ResetTransform()

            If ctx.QuoteHitRects Is Nothing Then
                ctx.QuoteHitRects = New List(Of RectangleF)()
            Else
                ctx.QuoteHitRects.Clear()
            End If

            If ctx.QuoteHits Is Nothing Then
                ctx.QuoteHits = New List(Of FrameGeometryContext.QuoteHit)()
            Else
                ctx.QuoteHits.Clear()
            End If

            ctx.HoverQuoteIndex = view.HoverQuoteIndex

            Dim W2S As Func(Of PointF, PointF) =
            Function(pw As PointF) As PointF
                Dim arr() As PointF = {pw}
                mx.TransformPoints(arr)
                Return arr(0)
            End Function

            Dim ToScreenRect As Func(Of RectangleF, RectangleF) =
            Function(rw As RectangleF) As RectangleF
                If rw.Width <= 0 OrElse rw.Height <= 0 Then Return RectangleF.Empty
                Dim p1 As PointF = W2S(New PointF(rw.Left, rw.Top))
                Dim p2 As PointF = W2S(New PointF(rw.Right, rw.Bottom))
                Dim lx As Single = Math.Min(p1.X, p2.X)
                Dim rx As Single = Math.Max(p1.X, p2.X)
                Dim ty As Single = Math.Min(p1.Y, p2.Y)
                Dim by As Single = Math.Max(p1.Y, p2.Y)
                Return New RectangleF(lx, ty, rx - lx, by - ty)
            End Function

            Dim rIngS As RectangleF = ToScreenRect(ctx.RectIngombroTotale)

            Dim idx As Integer = 0

            idx = DisegnaQuoteEsterne(
            g:=g,
            ctx:=ctx,
            view:=view,
            mxWorldToScreen:=mx,
            canvasSize:=canvasSize,
            hoverIndex:=view.HoverQuoteIndex,
            startIndex:=idx
        )

            '=========================================================
            ' LAST) Celle vuote Cornsilk/Orange - ultimo passo (nulla può coprirle)
            '=========================================================
            Dim stLast As GraphicsState = g.Save()
            Try
                g.ResetTransform()
                Dim celleLast = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
                If celleLast IsNot Nothing AndAlso celleLast.Count > 1 Then
                    Dim csJsonLast As String = If(modello IsNot Nothing, modello.CellsJson, "")
                    For i As Integer = 0 To celleLast.Count - 1
                        Dim cb = celleLast(i)
                        If cb Is Nothing OrElse cb.Rect.Width <= 0 OrElse cb.Rect.Height <= 0 Then Continue For
                        If CellHasGlass(csJsonLast, cb.CellId) Then Continue For
                        If CellHasAnta(csJsonLast, cb.CellId) Then Continue For
                        Dim pts() As PointF = {New PointF(cb.Rect.Left, cb.Rect.Top),
                                                       New PointF(cb.Rect.Right, cb.Rect.Bottom)}
                        mx.TransformPoints(pts)
                        Dim x1L As Single = Math.Min(pts(0).X, pts(1).X)
                        Dim y1L As Single = Math.Min(pts(0).Y, pts(1).Y)
                        Dim x2L As Single = Math.Max(pts(0).X, pts(1).X)
                        Dim y2L As Single = Math.Max(pts(0).Y, pts(1).Y)
                        If x2L - x1L <= 0 OrElse y2L - y1L <= 0 Then Continue For
                        Dim rL As New RectangleF(x1L, y1L, x2L - x1L, y2L - y1L)
                        Dim isHovL As Boolean = (view.HoverCellIndex = i)
                        Using brL As New SolidBrush(If(isHovL, Color.Orange, Color.Cornsilk))
                            g.FillRectangle(brL, rL)
                        End Using
                    Next
                End If
            Finally
                g.Restore(stLast)
            End Try

            idx = DisegnaQuoteDivisioni_Screen(
            g:=g,
            ctx:=ctx,
            view:=view,
            mxWorldToScreen:=mx,
            rIngS:=rIngS,
            hoverIndex:=view.HoverQuoteIndex,
            startIndex:=idx
        )

            '=========================================================
            ' LAST) Celle vuote Cornsilk/Orange - DOPO TUTTO
            '=========================================================
            Dim stFin As GraphicsState = g.Save()
            Try
                g.ResetTransform()
                Dim celleFin = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
                If celleFin IsNot Nothing AndAlso celleFin.Count > 1 Then
                    Dim csJsonFin As String = If(modello IsNot Nothing, modello.CellsJson, "")
                    For i As Integer = 0 To celleFin.Count - 1
                        Dim cb = celleFin(i)
                        If cb Is Nothing OrElse cb.Rect.Width <= 0 OrElse cb.Rect.Height <= 0 Then Continue For
                        If CellHasGlass(csJsonFin, cb.CellId) Then Continue For
                        If CellHasAnta(csJsonFin, cb.CellId) Then Continue For
                        Dim pts() As PointF = {New PointF(cb.Rect.Left, cb.Rect.Top),
                                                       New PointF(cb.Rect.Right, cb.Rect.Bottom)}
                        mx.TransformPoints(pts)
                        Dim x1F As Single = Math.Min(pts(0).X, pts(1).X)
                        Dim y1F As Single = Math.Min(pts(0).Y, pts(1).Y)
                        Dim x2F As Single = Math.Max(pts(0).X, pts(1).X)
                        Dim y2F As Single = Math.Max(pts(0).Y, pts(1).Y)
                        If x2F - x1F <= 0 OrElse y2F - y1F <= 0 Then Continue For
                        Dim rF As New RectangleF(x1F, y1F, x2F - x1F, y2F - y1F)
                        Dim isHovF As Boolean = (view.HoverCellIndex = i)
                        Using brF As New SolidBrush(If(isHovF, Color.Orange, Color.Cornsilk))
                            g.FillRectangle(brF, rF)
                        End Using
                    Next
                End If
            Finally
                g.Restore(stFin)
            End Try

            '=========================================================
            ' LAST2) Slot vetro anta - Cornsilk/Orange DOPO TUTTO
            '=========================================================
            Dim stAv As GraphicsState = g.Save()
            Try
                g.ResetTransform()
                If ctx.AntaVetroHits IsNot Nothing AndAlso ctx.AntaVetroHits.Count > 0 Then
                    Dim csJsonAv As String = If(modello IsNot Nothing, modello.CellsJson, "")
                    For Each avh In ctx.AntaVetroHits
                        If avh Is Nothing Then Continue For
                        Dim isHovAv As Boolean =
                                    (avh.CellIndex = view.HoverAntaVetroCellIndex AndAlso avh.ModuleIndex = view.HoverAntaVetroModuleIndex) OrElse
                                    (avh.CellIndex = view.HoverAntaCellIndex AndAlso avh.ModuleIndex = view.HoverAntaModuleIndex AndAlso view.HoverAntaLato = AntaLatoHover.None)
                        ' Se il MODULO ha già il vetro inserito: mostra arancione solo al hover, altrimenti salta
                        If ModuleHasGlass(csJsonAv, avh.CellIndex, avh.ModuleIndex) Then
                            If isHovAv Then
                                Using brAv As New SolidBrush(Color.FromArgb(120, 255, 140, 0))
                                    g.FillRectangle(brAv, avh.RectScreen)
                                End Using
                            End If
                            Continue For
                        End If
                        ' Senza vetro: Cornsilk (idle) o Orange (hover)
                        If isHovAv Then
                            Using brAv As New SolidBrush(Color.Orange)
                                g.FillRectangle(brAv, avh.RectScreen)
                            End Using
                        Else
                            Using brAv As New SolidBrush(Color.Cornsilk)
                                g.FillRectangle(brAv, avh.RectScreen)
                            End Using
                        End If
                    Next
                End If
            Finally
                g.Restore(stAv)
            End Try

            '=========================================================
            ' LAST3) Hover vetro FISSO - solo overlay arancione (identico LAST2)
            '=========================================================
            If view.HoverVetroCellIndex >= 0 AndAlso
               ctx.VetroHits IsNot Nothing AndAlso ctx.VetroHits.Count > 0 Then

                Dim stVf As GraphicsState = g.Save()
                Try
                    g.ResetTransform()
                    For Each vh In ctx.VetroHits
                        If vh Is Nothing Then Continue For
                        If vh.CellIndex <> view.HoverVetroCellIndex Then Continue For
                        If vh.RectScreen.Width <= 0 OrElse vh.RectScreen.Height <= 0 Then Continue For
                        Using brVf As New SolidBrush(Color.FromArgb(120, 255, 140, 0))
                            g.FillRectangle(brVf, vh.RectScreen)
                        End Using
                    Next
                Finally
                    g.Restore(stVf)
                End Try

            End If

            '=========================================================
            ' LAST4) Hover fermavetro FISSO - controllo diretto mouse
            '=========================================================
            If Not view.MouseScreenPt.IsEmpty AndAlso
               ctx.FermavetroHits IsNot Nothing AndAlso ctx.FermavetroHits.Count > 0 Then

                Dim bestFv As FrameGeometryContext.FermavetroHit = Nothing
                For Each fh In ctx.FermavetroHits
                    If fh Is Nothing Then Continue For
                    If fh.RectScreen.Width <= 0 OrElse fh.RectScreen.Height <= 0 Then Continue For
                    If fh.RectScreen.Contains(view.MouseScreenPt) Then
                        bestFv = fh
                        Exit For
                    End If
                Next

                If bestFv IsNot Nothing Then
                    Dim stFv As GraphicsState = g.Save()
                    Try
                        g.ResetTransform()
                        Using brFh As New SolidBrush(Color.FromArgb(220, 255, 140, 0))
                            g.FillRectangle(brFh, bestFv.RectScreen)
                        End Using
                        Using pnFh As New Pen(Color.FromArgb(255, 200, 80, 0), 1.2F)
                            g.DrawRectangle(pnFh, bestFv.RectScreen.X, bestFv.RectScreen.Y, bestFv.RectScreen.Width, bestFv.RectScreen.Height)
                        End Using
                    Finally
                        g.Restore(stFv)
                    End Try
                End If

            End If

            '=========================================================
            ' LAST5) Hover fermavetro ANTA - controllo diretto mouse
            '=========================================================
            If Not view.MouseScreenPt.IsEmpty AndAlso
               ctx.AntaFermavetroHits IsNot Nothing AndAlso ctx.AntaFermavetroHits.Count > 0 Then

                Dim bestAf As FrameGeometryContext.AntaFermavetroHit = Nothing
                For Each afh In ctx.AntaFermavetroHits
                    If afh Is Nothing Then Continue For
                    If afh.RectScreen.Width <= 0 OrElse afh.RectScreen.Height <= 0 Then Continue For
                    If afh.RectScreen.Contains(view.MouseScreenPt) Then
                        bestAf = afh
                        Exit For
                    End If
                Next

                If bestAf IsNot Nothing Then
                    Dim stFva As GraphicsState = g.Save()
                    Try
                        g.ResetTransform()
                        Using brAf As New SolidBrush(Color.FromArgb(220, 255, 140, 0))
                            g.FillRectangle(brAf, bestAf.RectScreen)
                        End Using
                        Using pnAf As New Pen(Color.FromArgb(255, 200, 80, 0), 1.2F)
                            g.DrawRectangle(pnAf, bestAf.RectScreen.X, bestAf.RectScreen.Y, bestAf.RectScreen.Width, bestAf.RectScreen.Height)
                        End Using
                    Finally
                        g.Restore(stFva)
                    End Try
                End If

            End If

        End Using

        g.ResetTransform()
        g.SmoothingMode = oldSM
        g.PixelOffsetMode = oldPM
        g.InterpolationMode = oldIA

    End Sub

    Private Sub DisegnaTaglioZeta(g As Graphics, ctx As FrameGeometryContext, view As FrameViewSettings)

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing Then Exit Sub
        If ctx.RectTelaioConZeta.Width <= 0 OrElse ctx.RectTelaioConZeta.Height <= 0 Then Exit Sub
        If ctx.RectTelaioNominale.Width <= 0 OrElse ctx.RectTelaioNominale.Height <= 0 Then Exit Sub

        '========================================================
        ' LOGICA DEFINITIVA:
        ' -1 = default (non disegna)
        '  0 = NON disegna
        ' >0 = disegna
        '========================================================
        Dim cutTop As Integer = view.TaglioZetaTopMM
        Dim cutRight As Integer = view.TaglioZetaRightMM
        Dim cutBottom As Integer = view.TaglioZetaBottomMM
        Dim cutLeft As Integer = view.TaglioZetaLeftMM

        ' Se tutti <= 0 → niente
        If cutTop <= 0 AndAlso cutRight <= 0 AndAlso cutBottom <= 0 AndAlso cutLeft <= 0 Then Exit Sub

        '========================================================
        ' Zeta totale ricavata dai rettangoli
        '========================================================
        Dim zTotLeft As Single = ctx.RectTelaioNominale.Left - ctx.RectTelaioConZeta.Left
        Dim zTotRight As Single = ctx.RectTelaioConZeta.Right - ctx.RectTelaioNominale.Right
        Dim zTotTop As Single = ctx.RectTelaioNominale.Top - ctx.RectTelaioConZeta.Top
        Dim zTotBottom As Single = ctx.RectTelaioConZeta.Bottom - ctx.RectTelaioNominale.Bottom

        If zTotLeft < 0 Then zTotLeft = 0
        If zTotRight < 0 Then zTotRight = 0
        If zTotTop < 0 Then zTotTop = 0
        If zTotBottom < 0 Then zTotBottom = 0

        '========================================================
        ' scala WORLD->SCREEN per spessore costante
        '========================================================
        Dim el() As Single = g.Transform.Elements
        Dim scaleX As Single = CSng(Math.Sqrt(el(0) * el(0) + el(1) * el(1)))
        If scaleX <= 0.0001F Then scaleX = 0.0001F
        Dim penWWorld As Single = CSng(2.0F / scaleX)

        Dim zExtLeft As Single = ctx.RectTelaioConZeta.Left
        Dim zExtRight As Single = ctx.RectTelaioConZeta.Right
        Dim zExtTop As Single = ctx.RectTelaioConZeta.Top
        Dim zExtBottom As Single = ctx.RectTelaioConZeta.Bottom

        Const forbiciPx As Single = 18.0F

        Using pn As New Pen(Color.Red, penWWorld)

            '========================
            ' LINEA TRATTEGGIATA
            '========================
            pn.DashStyle = Drawing2D.DashStyle.Dash
            pn.DashCap = Drawing2D.DashCap.Round
            pn.StartCap = Drawing2D.LineCap.Round
            pn.EndCap = Drawing2D.LineCap.Round

            ' LEFT
            If cutLeft > 0 AndAlso zTotLeft > 0 Then
                Dim c As Single = CSng(Math.Min(cutLeft, zTotLeft))
                Dim xLine As Single = zExtLeft + c
                g.DrawLine(pn, xLine, zExtTop, xLine, zExtBottom)

                ' forbici all'inizio (in alto)

            End If

            ' RIGHT
            If cutRight > 0 AndAlso zTotRight > 0 Then
                Dim c As Single = CSng(Math.Min(cutRight, zTotRight))
                Dim xLine As Single = zExtRight - c
                g.DrawLine(pn, xLine, zExtTop, xLine, zExtBottom)


            End If

            ' TOP
            If cutTop > 0 AndAlso zTotTop > 0 Then
                Dim c As Single = CSng(Math.Min(cutTop, zTotTop))
                Dim yLine As Single = zExtTop + c
                g.DrawLine(pn, zExtLeft, yLine, zExtRight, yLine)


            End If

            ' BOTTOM
            If cutBottom > 0 AndAlso zTotBottom > 0 Then
                Dim c As Single = CSng(Math.Min(cutBottom, zTotBottom))
                Dim yLine As Single = zExtBottom - c
                g.DrawLine(pn, zExtLeft, yLine, zExtRight, yLine)

            End If

        End Using

    End Sub




    '=========================================================
    ' NUMERO CELLE (SCREEN space)
    ' - Scrive l'indice della cella in alto a destra
    ' - Usa la matrice mx (WORLD->SCREEN) così zoom/pan funzionano
    ' - SOLO numero, senza rettangolo dietro
    '=========================================================
    Private Sub DisegnaNumeriCelle_Screen(g As Graphics,
                                 ctx As FrameGeometryContext,
                                 view As FrameViewSettings,
                                 mxWorldToScreen As Matrix)

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing OrElse mxWorldToScreen Is Nothing Then Exit Sub

        Dim celle = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
        If celle Is Nothing OrElse celle.Count = 0 Then Exit Sub

        '--- helper: WORLD point -> SCREEN point
        Dim W2S As Func(Of PointF, PointF) =
    Function(pw As PointF) As PointF
        Dim arr() As PointF = {pw}
        mxWorldToScreen.TransformPoints(arr)
        Return arr(0)
    End Function

        Using fnt As New Font("Segoe UI", 14.0F, FontStyle.Bold, GraphicsUnit.Pixel),
          brTxt As New SolidBrush(Color.FromArgb(170, Color.Black))

            For i As Integer = 0 To celle.Count - 1
                Dim c = celle(i)
                If c Is Nothing Then Continue For
                If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For

                Dim txt As String = i.ToString()
                Dim sz As SizeF = g.MeasureString(txt, fnt)

                '--- punto alto-destra in WORLD -> SCREEN
                Dim pTopRight As PointF = W2S(New PointF(c.Rect.Right, c.Rect.Top))

                '--- margine interno
                Dim x As Single = pTopRight.X - sz.Width - 10.0F
                Dim y As Single = pTopRight.Y + 10.0F

                g.DrawString(txt, fnt, brTxt, x, y)
            Next

        End Using

    End Sub


    '=================================================
    ' TEST: Disegna le divisioni dal JSON (linee ROSSE)
    ' - TRAVERSO  (Axis="Y") -> linea orizzontale
    ' - MONTANTE (Axis="X") -> linea verticale
    ' - Usa RectRoot (interno/esterno) come base
    '=================================================
    Private Sub DrawDivisioniTest(g As Graphics,
                              ctx As FrameGeometryContext,
                              view As FrameViewSettings,
                              json As String)

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing Then Exit Sub
        If String.IsNullOrWhiteSpace(json) Then Exit Sub

        Dim rRoot As RectangleF = If(view.Vista = TipoVista.Interna, ctx.RectRootInterno, ctx.RectRootEsterno)
        If rRoot.Width <= 0 OrElse rRoot.Height <= 0 Then Exit Sub

        Dim doc As TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.Root = Nothing

        Try
            doc = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.LoadRoot(json)
        Catch ex As Exception
            ' JSON non valido: in test non faccio nulla (evito crash)
            Exit Sub
        End Try

        If doc Is Nothing OrElse doc.Divisioni Is Nothing OrElse doc.Divisioni.Items Is Nothing Then Exit Sub

        Dim w As Single = Math.Max(1.6F, CSng(Math.Max(1.0F, view.SpessoreBordoPx))) ' spessore visibile in debug

        Using pn As New Pen(Color.Red, w)
            pn.StartCap = LineCap.Square
            pn.EndCap = LineCap.Square
            pn.LineJoin = LineJoin.Miter
            pn.MiterLimit = 2.0F

            For Each it In doc.Divisioni.Items
                If it Is Nothing OrElse Not it.Enabled Then Continue For
                If it.Pos Is Nothing OrElse String.IsNullOrWhiteSpace(it.Pos.Axis) Then Continue For

                Dim axis As String = it.Pos.Axis.Trim().ToUpperInvariant()

                ' Ratio robusto + clamp 0..1
                Dim ratio As Single
                Try
                    ratio = CSng(it.Pos.Ratio)
                Catch
                    Continue For
                End Try
                If Single.IsNaN(ratio) OrElse Single.IsInfinity(ratio) Then Continue For
                ratio = Math.Max(0.0F, Math.Min(1.0F, ratio))

                If axis = "Y" Then
                    ' TRAVERSO: linea orizzontale dentro Root
                    Dim y As Single = rRoot.Top + rRoot.Height * ratio
                    g.DrawLine(pn, rRoot.Left, y, rRoot.Right, y)

                ElseIf axis = "X" Then
                    ' MONTANTE: linea verticale dentro Root
                    Dim x As Single = rRoot.Left + rRoot.Width * ratio
                    g.DrawLine(pn, x, rRoot.Top, x, rRoot.Bottom)
                End If
            Next
        End Using

    End Sub
    Private Sub DisegnaCelle(g As Graphics,
                         ctx As FrameGeometryContext,
                         view As FrameViewSettings,
                         cellsJson As String)

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing Then Exit Sub

        Dim celle = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
        If celle Is Nothing OrElse celle.Count = 0 Then Exit Sub

        Dim csJson As String = If(cellsJson, "")

        For i As Integer = 0 To celle.Count - 1
            Dim c = celle(i)
            If c Is Nothing Then Continue For
            If c.CellId = 0 AndAlso celle.Count > 1 Then Continue For
            If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For

            If CellHasGlass(csJson, c.CellId) Then Continue For

            Dim isHover As Boolean = (i = view.HoverCellIndex) OrElse
                (c.CellId = view.HoverAntaCellIndex AndAlso view.HoverAntaLato = AntaLatoHover.None)
            Dim fillColor As Color = If(isHover, Color.Orange, Color.Cornsilk)

            Dim p As GraphicsPath = If(c.Path IsNot Nothing AndAlso c.Path.PointCount > 0,
                                      CType(c.Path.Clone(), GraphicsPath),
                                      New GraphicsPath(FillMode.Winding))
            If p.PointCount = 0 Then p.AddRectangle(c.Rect)

            Using p
                Using brFill As New SolidBrush(fillColor)
                    g.FillPath(brFill, p)
                End Using
            End Using
        Next

    End Sub

    Private Function CellHasAnta(cellsJson As String, cellIdx As Integer) As Boolean
        If String.IsNullOrWhiteSpace(cellsJson) Then Return False
        Try
            Dim itV2 = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(cellsJson, cellIdx)
            If itV2 Is Nothing OrElse itV2.Schema Is Nothing OrElse itV2.Schema.Modules Is Nothing Then Return False
            For Each m As TS_SOFTWARE.CellsJsonV2.CellModule In itV2.Schema.Modules
                If m IsNot Nothing AndAlso m.Enabled AndAlso
                   m.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA) Then Return True
            Next
            Return False
        Catch
            Return False
        End Try
    End Function

    Private Function CellHasGlass(cellsJson As String, cellIdx As Integer) As Boolean
        If String.IsNullOrWhiteSpace(cellsJson) Then Return False
        Try
            Dim itV2 = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(cellsJson, cellIdx)
            If itV2 Is Nothing OrElse itV2.Schema Is Nothing OrElse itV2.Schema.Modules Is Nothing Then
                Return False
            End If
            For Each m As TS_SOFTWARE.CellsJsonV2.CellModule In itV2.Schema.Modules
                If m IsNot Nothing Then
                    If m.Fill IsNot Nothing AndAlso
                       m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) Then
                        Return True
                    End If
                    If m.InnerCells IsNot Nothing Then
                        For Each ic As TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec In m.InnerCells
                            If ic IsNot Nothing AndAlso ic.Fill IsNot Nothing AndAlso
                               ic.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) AndAlso
                               ic.Fill.VetroId > 0 Then
                                Return True
                            End If
                        Next
                    End If
                End If
            Next
            Return False
        Catch
            Return False
        End Try
    End Function

    Private Function ModuleHasGlass(cellsJson As String, cellIdx As Integer, moduleIdx As Integer) As Boolean
        If String.IsNullOrWhiteSpace(cellsJson) Then Return False
        Try
            Dim itV2 = TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(cellsJson, cellIdx)
            If itV2 Is Nothing OrElse itV2.Schema Is Nothing OrElse itV2.Schema.Modules Is Nothing Then
                Return False
            End If
            If moduleIdx < 0 OrElse moduleIdx >= itV2.Schema.Modules.Count Then Return False
            Dim m As TS_SOFTWARE.CellsJsonV2.CellModule = itV2.Schema.Modules(moduleIdx)
            If m Is Nothing Then Return False
            If m.Fill IsNot Nothing AndAlso
               m.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) Then
                Return True
            End If
            If m.InnerCells IsNot Nothing Then
                For Each ic As TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec In m.InnerCells
                    If ic IsNot Nothing AndAlso ic.Fill IsNot Nothing AndAlso
                       ic.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) AndAlso
                       ic.Fill.VetroId > 0 Then
                        Return True
                    End If
                Next
            End If
            Return False
        Catch
            Return False
        End Try
    End Function



    '-----------------------------------------------------
    ' SOLO T2/T3: colora il BOTTOM grigio + bordo nero
    ' (sia vista interna che esterna)
    '-----------------------------------------------------
    Private Sub DisegnaBottomSpecialeT2T3(g As Graphics,
                                     ctx As FrameGeometryContext,
                                     view As FrameViewSettings)

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing Then Exit Sub

        Dim pBottom As GraphicsPath = Nothing

        If view.Vista = TipoVista.Esterna Then
            pBottom = ctx.PathSideBottomEsterno
        Else
            pBottom = ctx.PathSideBottom
        End If

        If pBottom Is Nothing OrElse pBottom.PointCount = 0 Then Exit Sub

        Using br As New SolidBrush(Color.LightGray),
          pn As New Pen(Color.Black, Math.Max(1.6F, view.SpessoreBordoPx))

            pn.LineJoin = LineJoin.Miter
            pn.MiterLimit = 2.0F

            g.FillPath(br, pBottom)
            g.DrawPath(pn, pBottom)
        End Using

    End Sub


    '-----------------------------------------------------
    ' Disegno lato selezionato (CLICK) - ROSSO (fill leggero + bordo)
    '-----------------------------------------------------
    Private Sub DisegnaSelectedLato(g As Graphics,
                               ctx As FrameGeometryContext,
                               view As FrameViewSettings,
                               lato As LatoTelaio)

        Dim p As GraphicsPath = Nothing

        If view.Vista = TipoVista.Esterna Then
            Select Case lato
                Case LatoTelaio.Top : p = ctx.PathSideTopEsterno
                Case LatoTelaio.Right : p = ctx.PathSideRightEsterno
                Case LatoTelaio.Bottom : p = ctx.PathSideBottomEsterno
                Case LatoTelaio.Left : p = ctx.PathSideLeftEsterno
            End Select
        Else
            Select Case lato
                Case LatoTelaio.Top : p = ctx.PathSideTop
                Case LatoTelaio.Right : p = ctx.PathSideRight
                Case LatoTelaio.Bottom : p = ctx.PathSideBottom
                Case LatoTelaio.Left : p = ctx.PathSideLeft
            End Select
        End If

        If p Is Nothing OrElse p.PointCount = 0 Then Exit Sub

        Using br As New SolidBrush(Color.FromArgb(70, Color.Red)),
          pn As New Pen(Color.Red, Math.Max(2.4F, view.SpessoreBordoPx + 1.5F))

            pn.LineJoin = LineJoin.Miter
            pn.MiterLimit = 2.0F

            g.FillPath(br, p)
            g.DrawPath(pn, p)
        End Using

    End Sub

    '-----------------------------------------------------
    ' Disegno lato hover (MOUSE) - ARANCIONE (uguale accoppiatore)
    '-----------------------------------------------------
    Private Sub DisegnaHoverLato(g As Graphics,
                            ctx As FrameGeometryContext,
                            view As FrameViewSettings,
                            lato As LatoTelaio)

        Dim p As GraphicsPath = Nothing

        If view.Vista = TipoVista.Esterna Then
            Select Case lato
                Case LatoTelaio.Top : p = ctx.PathSideTopEsterno
                Case LatoTelaio.Right : p = ctx.PathSideRightEsterno
                Case LatoTelaio.Bottom : p = ctx.PathSideBottomEsterno
                Case LatoTelaio.Left : p = ctx.PathSideLeftEsterno
            End Select
        Else
            Select Case lato
                Case LatoTelaio.Top : p = ctx.PathSideTop
                Case LatoTelaio.Right : p = ctx.PathSideRight
                Case LatoTelaio.Bottom : p = ctx.PathSideBottom
                Case LatoTelaio.Left : p = ctx.PathSideLeft
            End Select
        End If

        If p Is Nothing OrElse p.PointCount = 0 Then Exit Sub

        Using br As New SolidBrush(Color.Orange),
          pn As New Pen(Color.DarkOrange, Math.Max(2.0F, view.SpessoreBordoPx + 1.2F))

            pn.LineJoin = LineJoin.Miter
            pn.MiterLimit = 2.0F

            g.FillPath(br, p)
            g.DrawPath(pn, p)
        End Using

    End Sub

    '=========================================================
    ' QUOTE ESTERNE stile Aluplast (SCREEN space)
    ' - Terminali a 45° (NO frecce)
    ' - Testo in rettangolo bianco sopra la linea quota
    ' - Altezza: testo ruotato (lettura dal basso verso l'alto)
    ' - Hover/Hit: rettangoli BOX testo in SCREEN (px) -> ctx.QuoteHitRects
    '
    ' ORDINE (gestito dall'orchestrator):
    '   1) Montanti
    '   2) Traversi
    '   3) Telaio (Nominale)
    '   4) Ingombro (solo se cambia)
    '
    ' Qui disegniamo SOLO (3) e (4).
    ' startIndex = indice iniziale dopo montanti+traversi
    ' Ritorna nextIndex = indice dopo le quote disegnate qui
    '=========================================================
    Private Function DisegnaQuoteEsterne(
    g As Graphics,
    ctx As FrameGeometryContext,
    view As FrameViewSettings,
    mxWorldToScreen As Matrix,
    canvasSize As Size,
    hoverIndex As Integer,
    startIndex As Integer
) As Integer

        If g Is Nothing OrElse ctx Is Nothing OrElse mxWorldToScreen Is Nothing Then Return startIndex

        '=========================================================
        ' HIT RECTS / HITS (SCREEN) -> inizializzati UNA VOLTA dall'orchestrator
        ' Qui NON li resetto più, così l'ordine resta: montanti->traversi->telaio->ingombro
        '=========================================================
        If ctx.QuoteHitRects Is Nothing Then ctx.QuoteHitRects = New List(Of RectangleF)()
        If ctx.QuoteHits Is Nothing Then ctx.QuoteHits = New List(Of QuoteHit)()
        ctx.HoverQuoteIndex = hoverIndex

        '---------------------------------------------------------
        ' helper: world(mm) -> screen(px)
        '---------------------------------------------------------
        Dim W2S As Func(Of PointF, PointF) =
    Function(pw As PointF) As PointF
        Dim arr() As PointF = {pw}
        mxWorldToScreen.TransformPoints(arr)
        Return arr(0)
    End Function

        '---------------------------------------------------------
        ' helper: WORLD rect -> SCREEN rect NORMALIZZATO
        '---------------------------------------------------------
        Dim ToScreenRect As Func(Of RectangleF, RectangleF) =
    Function(rw As RectangleF) As RectangleF
        If rw.Width <= 0 OrElse rw.Height <= 0 Then Return RectangleF.Empty

        Dim p1 As PointF = W2S(New PointF(rw.Left, rw.Top))
        Dim p2 As PointF = W2S(New PointF(rw.Right, rw.Bottom))

        Dim lx As Single = Math.Min(p1.X, p2.X)
        Dim rx As Single = Math.Max(p1.X, p2.X)
        Dim ty As Single = Math.Min(p1.Y, p2.Y)
        Dim by As Single = Math.Max(p1.Y, p2.Y)

        Return New RectangleF(lx, ty, rx - lx, by - ty)
    End Function

        Const gapLane As Single = 28.0F
        Const offBase As Single = 18.0F
        Const eps As Single = 0.01F

        Using pn As New Pen(Color.Black, 1.2F),
          brTxt As New SolidBrush(Color.Black),
          fnt As New Font("Segoe UI", 15.0F, FontStyle.Regular, GraphicsUnit.Pixel)

            pn.LineJoin = LineJoin.Miter
            pn.MiterLimit = 2.0F

            ' WORLD rect (misure reali)
            Dim rNomW As RectangleF = ctx.RectTelaioNominale
            Dim rIngW As RectangleF = ctx.RectIngombroTotale

            ' SCREEN rect (posizionamento)
            Dim rNomS As RectangleF = ToScreenRect(rNomW)
            Dim rIngS As RectangleF = ToScreenRect(rIngW)

            If rNomS.IsEmpty OrElse rIngS.IsEmpty Then Return startIndex

            ' Ingombro visibile solo se cambia la misura sul relativo asse
            Dim showIngombroW As Boolean = (Math.Abs(rIngW.Width - rNomW.Width) > eps)
            Dim showIngombroH As Boolean = (Math.Abs(rIngW.Height - rNomW.Height) > eps)

            Dim qIndex As Integer = startIndex

            '=================================================
            ' (3) TELAIO NOMINALE + (4) INGOMBRO -> LARGHEZZA (basso)
            '=================================================
            Dim yBaseW As Single = rIngS.Bottom + offBase

            '--- controlla se ci sono 2+ ante: in quel caso Lane 0 = ante, Lane 1 = Nominale, Lane 2 = Ingombro
            Dim anteList As List(Of AntaInput) = Nothing
            If ctx.AnteInputs IsNot Nothing Then
                anteList = ctx.AnteInputs.Where(Function(a) a IsNot Nothing AndAlso a.RectHostWorld.Width > 0).ToList()
            End If
            Dim hasMultiAnte As Boolean = (anteList IsNot Nothing AndAlso anteList.Count >= 2)

            Dim laneNomW As Single = If(hasMultiAnte, 1.0F, 0.0F)
            Dim laneIngW As Single = If(hasMultiAnte, 2.0F, 1.0F)

            ' Lane 0 (se 2+ ante): una quota per ogni anta
            If hasMultiAnte Then
                '--- ordina per X crescente
                Dim anteOrd As List(Of AntaInput) = anteList.OrderBy(Function(a) a.RectHostWorld.Left).ToList()
                For Each ai As AntaInput In anteOrd
                    Dim p1S As PointF = W2S(New PointF(ai.RectHostWorld.Left, ai.RectHostWorld.Top))
                    Dim p2S As PointF = W2S(New PointF(ai.RectHostWorld.Right, ai.RectHostWorld.Top))
                    Dim xA1 As Single = Math.Min(p1S.X, p2S.X)
                    Dim xA2 As Single = Math.Max(p1S.X, p2S.X)
                    If xA2 - xA1 < 2.0F Then Continue For

                    DisegnaQuotaOrizzScreen(g, pn, brTxt, fnt,
                        xA1, xA2,
                        yBaseW + (0.0F * gapLane),
                        CInt(Math.Round(ai.RectHostWorld.Width)),
                        kind:=QuoteKind.AntaLarghezza,
                        ctx:=ctx,
                        myIndex:=qIndex,
                        hoverIndex:=hoverIndex,
                        hitRects:=ctx.QuoteHitRects)

                    ctx.QuoteHits(ctx.QuoteHits.Count - 1).CellIndex = ai.CellIndex
                    ctx.QuoteHits(ctx.QuoteHits.Count - 1).ModuleIndex = ai.AntaIndexInCell

                    qIndex += 1
                Next
            End If

            ' Lane Nominale: NOMINALE (estremi rNom)
            DisegnaQuotaOrizzScreen(g, pn, brTxt, fnt,
            rNomS.Left, rNomS.Right,
            yBaseW + (laneNomW * gapLane),
            CInt(Math.Round(rNomW.Width)),
            kind:=QuoteKind.NominaleLarghezza,
            ctx:=ctx,
            myIndex:=qIndex,
            hoverIndex:=hoverIndex,
            hitRects:=ctx.QuoteHitRects)
            qIndex += 1

            ' Lane Ingombro: INGOMBRO (solo se cambia)
            If showIngombroW Then
                DisegnaQuotaOrizzScreen(g, pn, brTxt, fnt,
                rIngS.Left, rIngS.Right,
                yBaseW + (laneIngW * gapLane),
                CInt(Math.Round(rIngW.Width)),
                kind:=QuoteKind.TotaleLarghezza,
                ctx:=ctx,
                myIndex:=qIndex,
                hoverIndex:=hoverIndex,
                hitRects:=ctx.QuoteHitRects)
                qIndex += 1
            End If

            '=================================================
            ' (3) TELAIO NOMINALE + (4) INGOMBRO -> ALTEZZA (destra)
            '=================================================
            Dim xBaseH As Single = rIngS.Right + offBase

            ' Lane 0: NOMINALE (estremi rNom)
            DisegnaQuotaVertScreen(g, pn, brTxt, fnt,
            xBaseH + (0.0F * gapLane),
            rNomS.Top, rNomS.Bottom,
            CInt(Math.Round(rNomW.Height)),
            kind:=QuoteKind.NominaleAltezza,
            ctx:=ctx,
            myIndex:=qIndex,
            hoverIndex:=hoverIndex,
            hitRects:=ctx.QuoteHitRects)
            qIndex += 1

            ' Lane 1: INGOMBRO (solo se cambia)
            If showIngombroH Then
                DisegnaQuotaVertScreen(g, pn, brTxt, fnt,
                xBaseH + (1.0F * gapLane),
                rIngS.Top, rIngS.Bottom,
                CInt(Math.Round(rIngW.Height)),
                kind:=QuoteKind.TotaleAltezza,
                ctx:=ctx,
                myIndex:=qIndex,
                hoverIndex:=hoverIndex,
                hitRects:=ctx.QuoteHitRects)
                qIndex += 1
            End If

            Return qIndex
        End Using
    End Function

    '=========================================================
    ' QUOTE DIVISIONI (SCREEN space)
    ' - Montanti: quote orizzontali TOP (sinistra -> destra)
    ' - Traversi: quote verticali LEFT (basso -> alto)
    ' - Numero quote = numero divisioni + 1
    ' - TargetDivNodeId: la quota i governa il nodo i; l'ultima è chiusura (0)
    '
    ' VERSIONE: quote da ESTERNO TELAIO (RectTelaioNominale)
    '=========================================================
    Private Function DisegnaQuoteDivisioni_Screen(
    g As Graphics,
    ctx As FrameGeometryContext,
    view As FrameViewSettings,
    mxWorldToScreen As Matrix,
    rIngS As RectangleF,
    hoverIndex As Integer,
    startIndex As Integer
) As Integer

        If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing OrElse mxWorldToScreen Is Nothing Then Return startIndex

        '--- helper W2S
        Dim W2S As Func(Of PointF, PointF) =
    Function(pw As PointF) As PointF
        Dim arr() As PointF = {pw}
        mxWorldToScreen.TransformPoints(arr)
        Return arr(0)
    End Function

        '--- root rect (WORLD) (serve ancora per capire l'area interna)
        Dim rRootW As RectangleF = If(view.Vista = TipoVista.Esterna, ctx.RectRootEsterno, ctx.RectRootInterno)
        If rRootW.Width <= 0 OrElse rRootW.Height <= 0 Then Return startIndex

        '--- ESTERNO TELAIO (WORLD) => base quote richiesta da te
        Dim rNomW As RectangleF = ctx.RectTelaioNominale
        If rNomW.Width <= 0 OrElse rNomW.Height <= 0 Then Return startIndex

        '--- division nodes (interno/esterno)
        Dim nodesDiv = If(view.Vista = TipoVista.Esterna, ctx.DivNodesEsterno, ctx.DivNodesInterno)
        If nodesDiv Is Nothing OrElse nodesDiv.Count = 0 Then Return startIndex

        Const gapLane As Single = 26.0F
        Const offBase As Single = 18.0F

        Using pn As New Pen(Color.Black, 1.2F),
          brTxt As New SolidBrush(Color.Black),
          fnt As New Font("Segoe UI", 15.0F, FontStyle.Regular, GraphicsUnit.Pixel)

            pn.LineJoin = LineJoin.Miter
            pn.MiterLimit = 2.0F

            Dim qIndex As Integer = startIndex

            '=================================================
            ' 1) MONTANTI (verticali) -> quote ORIZZ TOP
            '    Base: ESTERNO TELAIO (rNomW.Left -> rNomW.Right)
            '=================================================
            Dim montanti = nodesDiv.
            Where(Function(n) n IsNot Nothing AndAlso n.Path IsNot Nothing AndAlso n.Path.PointCount > 0).
            Select(Function(n)
                       Dim bW As RectangleF = n.Path.GetBounds() ' WORLD
                       Dim isVertical As Boolean = (bW.Height >= bW.Width)
                       Dim xW As Single = bW.Left + (bW.Width / 2.0F) ' centro in WORLD
                       Return New With {.IsVertical = isVertical, .XW = xW, .NodeId = n.NodeId}
                   End Function).
            Where(Function(t) t.IsVertical).
            OrderBy(Function(t) t.XW).
            ToList()

            If montanti.Count > 0 Then

                ' punti WORLD: esterno sinistro, ogni centro montante, esterno destro
                Dim xsW As New List(Of Single)()
                Dim ids As New List(Of Integer)()

                xsW.Add(rNomW.Left)
                For Each m In montanti
                    xsW.Add(m.XW)
                    ids.Add(m.NodeId)
                Next
                xsW.Add(rNomW.Right)

                ' base Y in screen (sopra al serramento, usando ingombro)
                Dim yBase As Single = rIngS.Top - offBase

                For i As Integer = 0 To xsW.Count - 2

                    Dim x1W As Single = xsW(i)
                    Dim x2W As Single = xsW(i + 1)

                    ' uso rNomW.Top per coerenza col bordo esterno
                    Dim x1S As Single = W2S(New PointF(x1W, rNomW.Top)).X
                    Dim x2S As Single = W2S(New PointF(x2W, rNomW.Top)).X

                    Dim valueMM As Integer = CInt(Math.Round(Math.Abs(x2W - x1W)))

                    Dim targetId As Integer = 0
                    If i < ids.Count Then targetId = ids(i) ' quota i governa montante i, ultima = 0

                    DisegnaQuotaOrizzScreen_Div(
                    g, pn, brTxt, fnt,
                    x1S, x2S,
                    yBase - (0.0F * gapLane),
                    valueMM,
                    FrameGeometryContext.QuoteKind.Montante,
                    ctx,
                    qIndex,
                    hoverIndex,
                    targetId
                )

                    qIndex += 1
                Next
            End If

            '=================================================
            ' 2) TRAVERSI (orizzontali) -> quote VERT LEFT
            '    Base: ESTERNO TELAIO (rNomW.Bottom -> rNomW.Top)
            '=================================================
            Dim traversi = nodesDiv.
            Where(Function(n) n IsNot Nothing AndAlso n.Path IsNot Nothing AndAlso n.Path.PointCount > 0).
            Select(Function(n)
                       Dim bW As RectangleF = n.Path.GetBounds() ' WORLD
                       Dim isHorizontal As Boolean = (bW.Width > bW.Height)
                       Dim yW As Single = bW.Top + (bW.Height / 2.0F) ' centro in WORLD
                       Return New With {.IsHorizontal = isHorizontal, .YW = yW, .NodeId = n.NodeId}
                   End Function).
            Where(Function(t) t.IsHorizontal).
            OrderByDescending(Function(t) t.YW). ' basso->alto (WORLD Y cresce verso il basso)
            ToList()

            If traversi.Count > 0 Then

                ' punti WORLD: esterno basso, ogni centro traverso, esterno alto
                Dim ysW As New List(Of Single)()
                Dim ids As New List(Of Integer)()

                ysW.Add(rNomW.Bottom)
                For Each t In traversi
                    ysW.Add(t.YW)
                    ids.Add(t.NodeId)
                Next
                ysW.Add(rNomW.Top)

                ' base X in screen (a sinistra del serramento, usando ingombro)
                Dim xBase As Single = rIngS.Left - offBase

                For i As Integer = 0 To ysW.Count - 2

                    Dim y1W As Single = ysW(i)
                    Dim y2W As Single = ysW(i + 1)

                    ' uso rNomW.Left per coerenza col bordo esterno
                    Dim y1S As Single = W2S(New PointF(rNomW.Left, y1W)).Y
                    Dim y2S As Single = W2S(New PointF(rNomW.Left, y2W)).Y

                    Dim valueMM As Integer = CInt(Math.Round(Math.Abs(y2W - y1W)))

                    Dim targetId As Integer = 0
                    If i < ids.Count Then targetId = ids(i) ' quota i governa traverso i, ultima = 0

                    DisegnaQuotaVertScreen_Div(
                    g, pn, brTxt, fnt,
                    xBase - (0.0F * gapLane),
                    y1S, y2S,
                    valueMM,
                    FrameGeometryContext.QuoteKind.Traverso,
                    ctx,
                    qIndex,
                    hoverIndex,
                    targetId
                )

                    qIndex += 1
                Next
            End If

            Return qIndex
        End Using

    End Function



    '=========================================================
    ' Variante ORIZZ che salva QuoteHit con TargetDivNodeId
    ' + salva anche QuoteHitRects (ordine stabile)
    '=========================================================
    Private Sub DisegnaQuotaOrizzScreen_Div(
    g As Graphics,
    pn As Pen,
    brTxt As Brush,
    fnt As Font,
    x1 As Single, x2 As Single,
    y As Single,
    valoreMM As Integer,
    kind As FrameGeometryContext.QuoteKind,
    ctx As FrameGeometryContext,
    myIndex As Integer,
    hoverIndex As Integer,
    targetDivNodeId As Integer
)
        If g Is Nothing OrElse pn Is Nothing OrElse fnt Is Nothing OrElse ctx Is Nothing Then Exit Sub

        '========================================================
        ' NORMALIZZA estremi (screen)
        '========================================================
        If x2 < x1 Then
            Dim t As Single = x1 : x1 = x2 : x2 = t
        End If

        '========================================================
        ' 1) LINEA QUOTA
        '========================================================
        g.DrawLine(pn, x1, y, x2, y)

        '========================================================
        ' 2) TERMINALI 45°
        '========================================================
        DisegnaTerminale45Orizz(g, pn, New PointF(x1, y), True)
        DisegnaTerminale45Orizz(g, pn, New PointF(x2, y), False)

        '========================================================
        ' 3) TESTO + BOX
        '========================================================
        Dim txt As String = valoreMM.ToString()
        Dim sz As SizeF = g.MeasureString(txt, fnt)

        Const padX As Single = 6.0F
        Const padY As Single = 2.0F

        Dim boxW As Single = sz.Width + (padX * 2.0F)
        Dim boxH As Single = sz.Height + (padY * 2.0F)

        Dim cx As Single = (x1 + x2) / 2.0F
        Dim boxX As Single = cx - (boxW / 2.0F)
        Dim boxY As Single = y - (boxH / 2.0F)

        Dim boxRect As New RectangleF(boxX, boxY, boxW, boxH)

        '========================================================
        ' HIT RECTS + HIT INFO (ordine stabile)
        '========================================================
        If ctx.QuoteHitRects Is Nothing Then ctx.QuoteHitRects = New List(Of RectangleF)()
        ctx.QuoteHitRects.Add(boxRect)

        If ctx.QuoteHits Is Nothing Then ctx.QuoteHits = New List(Of FrameGeometryContext.QuoteHit)()
        ctx.QuoteHits.Add(New FrameGeometryContext.QuoteHit With {
        .BoundsScreen = boxRect,
        .Kind = kind,
        .ValueMM = valoreMM,
        .TargetDivNodeId = targetDivNodeId
    })

        '========================================================
        ' HOVER (colora box)
        '========================================================
        Dim isHover As Boolean = (myIndex = hoverIndex)

        Using brBack As New SolidBrush(If(isHover, Color.Orange, Color.White))
            g.FillRectangle(brBack, boxRect)
        End Using

        If isHover Then
            Using pnHover As New Pen(Color.DarkOrange, 1.2F)
                g.DrawRectangle(pnHover, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            End Using
        End If

        '========================================================
        ' TESTO
        '========================================================
        g.DrawString(txt, fnt, brTxt, boxX + padX, boxY + padY)

    End Sub


    '=========================================================
    ' Variante VERT che salva QuoteHit con TargetDivNodeId
    ' + salva anche QuoteHitRects (ordine stabile)
    '=========================================================
    Private Sub DisegnaQuotaVertScreen_Div(
    g As Graphics,
    pn As Pen,
    brTxt As Brush,
    fnt As Font,
    x As Single,
    y1 As Single, y2 As Single,
    valoreMM As Integer,
    kind As FrameGeometryContext.QuoteKind,
    ctx As FrameGeometryContext,
    myIndex As Integer,
    hoverIndex As Integer,
    targetDivNodeId As Integer
)
        If g Is Nothing OrElse pn Is Nothing OrElse fnt Is Nothing OrElse ctx Is Nothing Then Exit Sub

        '========================================================
        ' NORMALIZZA estremi (screen)
        '========================================================
        If y2 < y1 Then
            Dim t As Single = y1 : y1 = y2 : y2 = t
        End If

        '========================================================
        ' 1) LINEA QUOTA
        '========================================================
        g.DrawLine(pn, x, y1, x, y2)

        '========================================================
        ' 2) TERMINALI 45°
        '========================================================
        DisegnaTerminale45Vert(g, pn, New PointF(x, y1), True)
        DisegnaTerminale45Vert(g, pn, New PointF(x, y2), False)

        '========================================================
        ' 3) TESTO + BOX (ruotato)
        '========================================================
        Dim txt As String = valoreMM.ToString()
        Dim sz As SizeF = g.MeasureString(txt, fnt)

        Const padX As Single = 2.0F
        Const padY As Single = 2.0F

        ' Nota: qui il box è dimensionato per il testo ruotato -90
        Dim boxW As Single = sz.Height + (padX * 2.0F)
        Dim boxH As Single = sz.Width + (padY * 2.0F)

        Dim cy As Single = (y1 + y2) / 2.0F
        Dim boxX As Single = x - (boxW / 2.0F)
        Dim boxY As Single = cy - (boxH / 2.0F)

        Dim boxRect As New RectangleF(boxX, boxY, boxW, boxH)

        '========================================================
        ' HIT RECTS + HIT INFO (ordine stabile)
        '========================================================
        If ctx.QuoteHitRects Is Nothing Then ctx.QuoteHitRects = New List(Of RectangleF)()
        ctx.QuoteHitRects.Add(boxRect)

        If ctx.QuoteHits Is Nothing Then ctx.QuoteHits = New List(Of FrameGeometryContext.QuoteHit)()
        ctx.QuoteHits.Add(New FrameGeometryContext.QuoteHit With {
        .BoundsScreen = boxRect,
        .Kind = kind,
        .ValueMM = valoreMM,
        .TargetDivNodeId = targetDivNodeId
    })

        '========================================================
        ' HOVER (colora box)
        '========================================================
        Dim isHover As Boolean = (myIndex = hoverIndex)

        Using brBack As New SolidBrush(If(isHover, Color.Orange, Color.White))
            g.FillRectangle(brBack, boxRect)
        End Using

        If isHover Then
            Using pnHover As New Pen(Color.DarkOrange, 1.2F)
                g.DrawRectangle(pnHover, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            End Using
        End If

        '========================================================
        ' TESTO ruotato (lettura basso->alto)
        '========================================================
        Dim oldState = g.Save()
        g.TranslateTransform(boxRect.X + (boxRect.Width / 2.0F), boxRect.Y + (boxRect.Height / 2.0F))
        g.RotateTransform(-90.0F)
        g.TranslateTransform(-(sz.Width / 2.0F), -(sz.Height / 2.0F))
        g.DrawString(txt, fnt, brTxt, 0.0F, 0.0F)
        g.Restore(oldState)

    End Sub


    Private Sub DisegnaQuotaOrizzScreen(g As Graphics,
                                pn As Pen,
                                brTxt As Brush,
                                fnt As Font,
                                x1 As Single, x2 As Single,
                                y As Single,
                                valoreMM As Integer,
                                kind As QuoteKind,
                                ctx As FrameGeometryContext,
                                myIndex As Integer,
                                hoverIndex As Integer,
                                ByRef hitRects As List(Of RectangleF))

        If g Is Nothing Then Exit Sub

        '========================================================
        ' NORMALIZZA estremi (in screen) per sicurezza
        '========================================================
        If x2 < x1 Then
            Dim t As Single = x1 : x1 = x2 : x2 = t
        End If

        '========================================================
        ' 1) LINEA QUOTA
        '========================================================
        g.DrawLine(pn, x1, y, x2, y)

        '========================================================
        ' 2) TERMINALI A 45° (stile Aluplast)
        '========================================================
        DisegnaTerminale45Orizz(g, pn, New PointF(x1, y), True)
        DisegnaTerminale45Orizz(g, pn, New PointF(x2, y), False)

        '========================================================
        ' 3) TESTO + BOX (screen)
        '========================================================
        Dim txt As String = valoreMM.ToString()
        Dim sz As SizeF = g.MeasureString(txt, fnt)

        Const padX As Single = 6.0F
        Const padY As Single = 2.0F

        Dim boxW As Single = sz.Width + (padX * 2.0F)
        Dim boxH As Single = sz.Height + (padY * 2.0F)

        Dim cx As Single = (x1 + x2) / 2.0F
        Dim boxX As Single = cx - (boxW / 2.0F)
        Dim boxY As Single = y - (boxH / 2.0F)

        Dim boxRect As New RectangleF(boxX, boxY, boxW, boxH)

        '========================================================
        ' HIT RECT: lista semplice (ordine stabile, coincide con QuoteHits)
        '========================================================
        If hitRects IsNot Nothing Then
            hitRects.Add(boxRect)
        End If

        '========================================================
        ' HIT INFO COMPLETO: Kind + ValueMM (stesso ordine dei rect)
        '========================================================
        If ctx IsNot Nothing Then
            If ctx.QuoteHits Is Nothing Then
                ctx.QuoteHits = New List(Of QuoteHit)()
            End If

            ctx.QuoteHits.Add(New QuoteHit With {
            .BoundsScreen = boxRect,
            .Kind = kind,
            .ValueMM = valoreMM
        })
        End If

        '========================================================
        ' HOVER (colora box)
        '========================================================
        Dim isHover As Boolean = (myIndex = hoverIndex)

        Using brBack As New SolidBrush(If(isHover, Color.Orange, Color.White))
            g.FillRectangle(brBack, boxRect)
        End Using

        If isHover Then
            Using pnHover As New Pen(Color.DarkOrange, 1.2F)
                g.DrawRectangle(pnHover, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            End Using
        End If

        '========================================================
        ' TESTO
        '========================================================
        g.DrawString(txt, fnt, brTxt, boxX + padX, boxY + padY)

    End Sub


    Private Sub DisegnaQuotaVertScreen(g As Graphics,
                               pn As Pen,
                               brTxt As Brush,
                               fnt As Font,
                               x As Single,
                               y1 As Single, y2 As Single,
                               valoreMM As Integer,
                               kind As QuoteKind,
                               ctx As FrameGeometryContext,
                               myIndex As Integer,
                               hoverIndex As Integer,
                               ByRef hitRects As List(Of RectangleF))

        If g Is Nothing Then Exit Sub
        If y2 < y1 Then
            Dim t As Single = y1 : y1 = y2 : y2 = t
        End If

        ' 1) Linea quota
        g.DrawLine(pn, x, y1, x, y2)

        ' 2) Terminali 45°
        DisegnaTerminale45Vert(g, pn, New PointF(x, y1), True)
        DisegnaTerminale45Vert(g, pn, New PointF(x, y2), False)

        ' 3) Testo + box (ruotato)
        Dim txt As String = valoreMM.ToString()
        Dim sz As SizeF = g.MeasureString(txt, fnt)

        Const padX As Single = 2.0F
        Const padY As Single = 2.0F

        Dim boxW As Single = sz.Height + (padX * 2.0F) ' larghezza (orizzontale) su schermo
        Dim boxH As Single = sz.Width + (padY * 2.0F)  ' altezza (verticale) su schermo

        Dim cy As Single = (y1 + y2) / 2.0F
        Dim boxX As Single = x - (boxW / 2.0F)
        Dim boxY As Single = cy - (boxH / 2.0F)

        Dim boxRect As New RectangleF(boxX, boxY, boxW, boxH)

        ' HIT RECT (ordine stabile)
        If hitRects IsNot Nothing Then hitRects.Add(boxRect)

        ' ✅ NUOVO: salva anche i dettagli (Kind + Value) per il click
        If ctx IsNot Nothing Then
            If ctx.QuoteHits Is Nothing Then
                ctx.QuoteHits = New List(Of QuoteHit)()
            End If

            ctx.QuoteHits.Add(New QuoteHit With {
            .BoundsScreen = boxRect,
            .Kind = kind,
            .ValueMM = valoreMM
        })
        End If

        Dim isHover As Boolean = (myIndex = hoverIndex)

        Using brBack As New SolidBrush(If(isHover, Color.Orange, Color.White))
            g.FillRectangle(brBack, boxRect)
        End Using

        If isHover Then
            Using pnHover As New Pen(Color.DarkOrange, 1.2F)
                g.DrawRectangle(pnHover, boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
            End Using
        End If

        ' testo ruotato (lettura basso->alto)
        Dim oldState = g.Save()
        g.TranslateTransform(boxRect.X + (boxRect.Width / 2.0F), boxRect.Y + (boxRect.Height / 2.0F))
        g.RotateTransform(-90.0F)
        g.TranslateTransform(-(sz.Width / 2.0F), -(sz.Height / 2.0F))
        g.DrawString(txt, fnt, brTxt, 0.0F, 0.0F)
        g.Restore(oldState)

    End Sub







    '=========================================================
    ' BOX testo bianco SENZA bordo
    '=========================================================
    Private Sub DrawTextBoxNoBorder(g As Graphics,
                               text As String,
                               fnt As Font,
                               brTxt As Brush,
                               x As Single, y As Single,
                               w As Single, h As Single,
                               padX As Single, padY As Single)

        If g Is Nothing Then Exit Sub

        Using brBack As New SolidBrush(Color.White)
            g.FillRectangle(brBack, x, y, w, h)
        End Using

        g.DrawString(text, fnt, brTxt, x + padX, y + padY)
    End Sub

    Private Sub DisegnaTerminale45Orizz(g As Graphics,
                                   pn As Pen,
                                   p As PointF,
                                   isLeft As Boolean)

        Const L As Single = 10.0F   ' lunghezza linea 45°

        ' Centro del segmento = (p.X, p.Y)
        Dim x0 As Single = p.X - (L / 2.0F)
        Dim y0 As Single = p.Y + (L / 2.0F)

        ' Sempre stesso verso: /
        g.DrawLine(pn, x0, y0, x0 + L, y0 - L)

    End Sub


    '=========================================================
    ' TERMINALI stile Aluplast - VERTICALE
    ' - UNA SOLA linea a 45°
    ' - STESSO IDENTICO SENSO sopra e sotto
    ' - CENTRO del segmento = punto quota (p.X, p.Y)
    '=========================================================
    Private Sub DisegnaTerminale45Vert(g As Graphics,
                                  pn As Pen,
                                  p As PointF,
                                  isTop As Boolean)

        Const L As Single = 10.0F   ' lunghezza linea 45°

        ' Centro geometrico del segmento = (p.X, p.Y)
        Dim x0 As Single = p.X - (L / 2.0F)
        Dim y0 As Single = p.Y - (L / 2.0F)

        ' Sempre stesso verso: \
        g.DrawLine(pn, x0, y0, x0 + L, y0 + L)

    End Sub



    '-----------------------------------------------------
    ' Debug Draw: disegna tutti i 5 rettangoli base
    ' Solo contorni, colori diversi per riconoscere
    ' NOTA: spessore in WORLD/mm -> con lo zoom diventa enorme
    '       quindi usiamo 0.2F per restare “sottile” a schermo
    '-----------------------------------------------------
    Private Sub DebugDrawRects(g As Graphics, ctx As FrameGeometryContext)

        If g Is Nothing OrElse ctx Is Nothing Then Exit Sub

        Using pnNom As New Pen(Color.Black, 0.2F),       ' Nominale
          pnRootInt As New Pen(Color.Green, 0.2F),   ' Root interno (B)
          pnRootEst As New Pen(Color.Purple, 0.2F),  ' Root esterno (A)
          pnZeta As New Pen(Color.Blue, 0.2F),       ' Telaio + Zeta
          pnIng As New Pen(Color.Red, 0.2F),         ' Ingombro totale
          pnQ As New Pen(Color.Gray, 0.2F)           ' Limite quote

            ' Nominale
            g.DrawRectangle(pnNom, Rectangle.Round(ctx.RectTelaioNominale))

            ' Root interno (usa B)
            g.DrawRectangle(pnRootInt, Rectangle.Round(ctx.RectRootInterno))

            ' Root esterno (usa A)
            g.DrawRectangle(pnRootEst, Rectangle.Round(ctx.RectRootEsterno))

            ' Con Zeta
            g.DrawRectangle(pnZeta, Rectangle.Round(ctx.RectTelaioConZeta))

            ' Ingombro totale
            g.DrawRectangle(pnIng, Rectangle.Round(ctx.RectIngombroTotale))

            ' Limite quote
            g.DrawRectangle(pnQ, Rectangle.Round(ctx.RectLimiteQuote))

        End Using

    End Sub
    Private Function BuildViewMatrix(rectWorld As RectangleF,
                                     view As FrameViewSettings,
                                     canvasSize As Size) As Matrix

        Dim mx As New Matrix()

        ' 1) Porta rectWorld a origine (0,0)
        mx.Translate(-rectWorld.X, -rectWorld.Y, MatrixOrder.Append)

        ' 2) Zoom
        mx.Scale(view.Zoom, view.Zoom, MatrixOrder.Append)

        ' 3) Dimensioni world visibili in PIXEL (dopo zoom)
        Dim worldWpx As Single = rectWorld.Width * view.Zoom
        Dim worldHpx As Single = rectWorld.Height * view.Zoom

        ' 4) ✅ VISTA ESTERNA: mirror orizzontale STABILE (x' = -x + worldWpx)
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

        Return mx
    End Function


    Private Function NormalizzaLatoPerVista(lato As LatoTelaio, vista As TipoVista) As LatoTelaio
        If vista <> TipoVista.Esterna Then Return lato

        ' In esterna il disegno è specchiato orizzontalmente:
        ' quello che vedi a sinistra è il RIGHT fisico e viceversa.
        Select Case lato
            Case LatoTelaio.Left : Return LatoTelaio.Right
            Case LatoTelaio.Right : Return LatoTelaio.Left
            Case Else : Return lato ' Top/Bottom restano uguali
        End Select
    End Function





End Class

'=========================================================
' ORCHESTRATOR - entry point unico per il FORM
'=========================================================
Public Class FrameDrawingOrchestrator

    Private ReadOnly _builder As FrameGeometryBuilder
    Private ReadOnly _renderer As FrameRenderer
    Private ReadOnly _colori As IColoriProvider

    '==============================
    ' COLORI SPECIALI T2 / T3
    '==============================
    Private Shared ReadOnly _fillT2T3 As Color = Color.LightGray
    Private Shared ReadOnly _borderT2T3 As Color = Color.Black

    Public Sub New(builder As FrameGeometryBuilder,
                   renderer As FrameRenderer,
                   coloriProvider As IColoriProvider)

        _builder = builder
        _renderer = renderer
        _colori = coloriProvider

    End Sub

    '=========================================================
    ' SCOPO:
    ' - Espone il Builder alla Form
    ' - Serve per calcolare bounds/ingombro prima del render
    '   (centratura, auto-zoom, debug)
    '=========================================================
    Public ReadOnly Property Builder As FrameGeometryBuilder
        Get
            Return _builder
        End Get
    End Property

    '=========================================================
    ' SCOPO:
    ' - Espone la mappatura ModelloElemento -> FrameInput
    ' - Serve alla Form per calcolare ctx e bounds (ingombro)
    '=========================================================
    Public Function MapToInputPub(m As ModelloElemento) As FrameInput
        Return MapToInput(m)
    End Function

    '=========================================================
    ' ENTRY POINT DISEGNO
    '=========================================================
    Public Sub Disegna(g As Graphics,
               m As ModelloElemento,
               view As FrameViewSettings,
               canvasSize As Size)

        If g Is Nothing OrElse m Is Nothing OrElse view Is Nothing Then Exit Sub

        '-----------------------------------------------------
        ' 1) MAP MODELLO -> INPUT
        '-----------------------------------------------------
        Dim input As FrameInput = MapToInput(m)

        '-----------------------------------------------------
        ' 2) COLORI (interno / esterno)
        '-----------------------------------------------------
        view.Colori = _colori.GetColorStyle(input.ColoreInternoId,
                                        input.ColoreEsternoId)

        '-----------------------------------------------------
        ' 3) COSTRUZIONE GEOMETRIA (WORLD / mm)
        '-----------------------------------------------------
        Dim ctx As FrameGeometryContext = _builder.Build(input)

        '-----------------------------------------------------
        ' ✅ 3B) ACCOPPIATORI: aggiorna LenMM nel JSON (lista taglio)
        '     - misura reale = esterno telaio nominale + sporgenze totali sugli altri lati
        '     - TOP/BOTTOM: widthNominale + accLeft + accRight
        '     - LEFT/RIGHT: heightNominale + accTop  + accBottom
        '-----------------------------------------------------
        Dim wTelaioLen As Integer = 0
        Dim hTelaioLen As Integer = 0

        If ctx IsNot Nothing AndAlso ctx.RectTelaioNominale.Width > 0 Then
            wTelaioLen = CInt(Math.Round(ctx.RectTelaioNominale.Width))
        Else
            wTelaioLen = Math.Max(0, input.LarghezzaMM) ' fallback
        End If

        If ctx IsNot Nothing AndAlso ctx.RectTelaioNominale.Height > 0 Then
            hTelaioLen = CInt(Math.Round(ctx.RectTelaioNominale.Height))
        Else
            hTelaioLen = Math.Max(0, input.AltezzaMM) ' fallback
        End If

        Dim accTopTot As Integer = Math.Max(0, input.AccTopMM)
        Dim accRightTot As Integer = Math.Max(0, input.AccRightMM)
        Dim accBottomTot As Integer = Math.Max(0, input.AccBottomMM)
        Dim accLeftTot As Integer = Math.Max(0, input.AccLeftMM)

        Dim lenTopBottom As Integer = Math.Max(0, wTelaioLen + accLeftTot + accRightTot)
        Dim lenLeftRight As Integer = Math.Max(0, hTelaioLen + accTopTot + accBottomTot)

        ' TOP
        If Not String.IsNullOrWhiteSpace(m.AccTopJson) Then
            m.AccTopJson = AccoppiatoriJson.UpdateAllLens(
            m.AccTopJson,
            Function(n) lenTopBottom
        )
        End If

        ' BOTTOM
        If Not String.IsNullOrWhiteSpace(m.AccBottomJson) Then
            m.AccBottomJson = AccoppiatoriJson.UpdateAllLens(
            m.AccBottomJson,
            Function(n) lenTopBottom
        )
        End If

        ' LEFT
        If Not String.IsNullOrWhiteSpace(m.AccLeftJson) Then
            m.AccLeftJson = AccoppiatoriJson.UpdateAllLens(
            m.AccLeftJson,
            Function(n) lenLeftRight
        )
        End If

        ' RIGHT
        If Not String.IsNullOrWhiteSpace(m.AccRightJson) Then
            m.AccRightJson = AccoppiatoriJson.UpdateAllLens(
            m.AccRightJson,
            Function(n) lenLeftRight
        )
        End If


        '-----------------------------------------------------
        ' 4) RENDER (SCREEN / pixel)
        '-----------------------------------------------------
        _renderer.Render(g, ctx, view, canvasSize, m)

    End Sub

    Private Function MapToInput(m As ModelloElemento) As FrameInput
        If m Is Nothing Then Return Nothing

        '=====================================================
        ' ACCOPPIATORI: calcola da JSON (catena)
        ' - MM = somma di tutti i nodi
        ' - ProfiloId = ultimo nodo (più esterno)
        '=====================================================
        Dim accTopJson As String = If(m.AccTopJson, "")
        Dim accRightJson As String = If(m.AccRightJson, "")
        Dim accBottomJson As String = If(m.AccBottomJson, "")
        Dim accLeftJson As String = If(m.AccLeftJson, "")

        Dim accTopMM As Integer = AccoppiatoriJson.SumMM(accTopJson)
        Dim accRightMM As Integer = AccoppiatoriJson.SumMM(accRightJson)
        Dim accBottomMM As Integer = AccoppiatoriJson.SumMM(accBottomJson)
        Dim accLeftMM As Integer = AccoppiatoriJson.SumMM(accLeftJson)

        Dim accTopPid As Integer = AccoppiatoriJson.LastProfiloId(accTopJson)
        Dim accRightPid As Integer = AccoppiatoriJson.LastProfiloId(accRightJson)
        Dim accBottomPid As Integer = AccoppiatoriJson.LastProfiloId(accBottomJson)
        Dim accLeftPid As Integer = AccoppiatoriJson.LastProfiloId(accLeftJson)

        Dim i As New FrameInput With {
        .LarghezzaMM = m.LarghezzaMM,
        .AltezzaMM = m.AltezzaMM,
        .FrameTypeId = m.FrameTypeId,
        .TopMode = CType(m.TopMode, SideMode),
        .TopProfiloId = m.TopProfiloId,
        .RightMode = CType(m.RightMode, SideMode),
        .RightProfiloId = m.RightProfiloId,
        .BottomMode = CType(m.BottomMode, SideMode),
        .BottomProfiloId = m.BottomProfiloId,
        .LeftMode = CType(m.LeftMode, SideMode),
        .LeftProfiloId = m.LeftProfiloId,
        .ColoreInternoId = m.ColoreInternoId,
        .ColoreEsternoId = m.ColoreEsternoId,
        .AccTopMM = accTopMM,
        .AccRightMM = accRightMM,
        .AccBottomMM = accBottomMM,
        .AccLeftMM = accLeftMM,
        .AccTopOrd = m.AccTopOrd,
        .AccRightOrd = m.AccRightOrd,
        .AccBottomOrd = m.AccBottomOrd,
        .AccLeftOrd = m.AccLeftOrd,
        .AccTopProfiloId = accTopPid,
        .AccRightProfiloId = accRightPid,
        .AccBottomProfiloId = accBottomPid,
        .AccLeftProfiloId = accLeftPid,
        .AccTopJson = accTopJson,
        .AccRightJson = accRightJson,
        .AccBottomJson = accBottomJson,
        .AccLeftJson = accLeftJson,
        .DivisioniJson = If(m.DivisioniJson, "")
    }

        Return i
    End Function




    '=========================================================
    ' ENTRY POINT DISEGNO (usa ctx già calcolato)
    '=========================================================
    Public Sub DisegnaConCtx(g As Graphics,
                         m As ModelloElemento,
                         view As FrameViewSettings,
                         canvasSize As Size,
                         ctx As FrameGeometryContext)

        If g Is Nothing OrElse m Is Nothing OrElse view Is Nothing OrElse ctx Is Nothing Then Exit Sub

        ' Colori: li risolvo comunque qui (dipende dalla Vista)
        Dim input As FrameInput = MapToInput(m)
        view.Colori = _colori.GetColorStyle(input.ColoreInternoId, input.ColoreEsternoId)

        _renderer.Render(g, ctx, view, canvasSize, m)
    End Sub

End Class

'=========================================================
' (placeholder) FrameEngine - lo userai più avanti
'=========================================================
Public Class FrameEngine
End Class

