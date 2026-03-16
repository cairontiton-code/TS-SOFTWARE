Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

'=========================================================
' ENUM - TIPO APERTURA ANTA
'=========================================================
Public Enum AntaOpeningType
    Fisso = 0
    Battente = 1
    DK = 2
    Vasistas = 3
    Scorrevole = 4
End Enum

'=========================================================
' ENUM - LATO CERNIERE
'=========================================================
Public Enum AntaHingeSide
    None = 0
    Left = 1
    Right = 2
    Top = 3
    Bottom = 4
End Enum

'=========================================================
' ENUM - PARTE DELL'ANTA (per hover/click futuri)
'=========================================================
Public Enum AntaPartType
    None = 0
    Anta = 1
    Vetro = 2
    Fermavetro = 3
    Maniglia = 4
    ScambioBattuta = 5
End Enum


' NUOVO ENUM
Public Enum AntaLatoHover
    None = 0
    Top = 1
    Right = 2
    Bottom = 3
    Left = 4
End Enum
'=========================================================
' ENUM - FORMA / TIPO PROFILO ANTA
'---------------------------------------------------------
' 1 = 45° tutti i lati
' 2 = 90° tutti i lati + montanti lunghi
' 3 = 90° tutti i lati + traversi lunghi
'=========================================================
Public Enum AntaFrameType
    Anta45TuttiLati = 1
    Anta90MontantiLunghi = 2
    Anta90TraversiLunghi = 3
End Enum

'=========================================================
' ENUM - SIMBOLO APERTURA DA DISEGNARE DENTRO L'ANTA
'=========================================================
Public Enum SimboloAperturaType
    None = 0
    Battente = 1
    DK = 2
    Vasistas = 3
    Scorrevole = 4
    Traslante = 5
    AlzanteScorrevole = 6
    Bilico = 7
    Sporgere = 8
End Enum


'=========================================================
' INPUT ANTA
'---------------------------------------------------------
' SCOPO:
' - contiene i dati minimi per costruire e disegnare una anta
' - RectHostWorld = rettangolo host in WORLD/mm
'=========================================================
Public Class AntaInput

    Public Property TelaioTopPresente As Boolean = True
    Public Property TelaioRightPresente As Boolean = True
    Public Property TelaioBottomPresente As Boolean = True
    Public Property TelaioLeftPresente As Boolean = True

    Public Property SormontoAntaMM As Integer   ' colonna I
    Public Property RientroAntaMM As Integer    ' colonna J
    Public Property ProfiloAntaId As Integer

    Public Property ProfiloScambioBattutaId As Integer
    Public Property SpessoreEsternoScambioMM As Integer
    Public Property SpessoreInternoScambioMM As Integer
    Public Property SpazioScambioMM As Integer


    '=========================================================
    ' RETTANGOLO HOST in WORLD/mm
    ' - è la zona dentro cui va disegnata l’anta
    ' - normalmente sarà la cella oppure una sotto-zona della cella
    '=========================================================
    Public Property RectHostWorld As RectangleF
    Public Property HCavaMM As Integer
    ' K del profilo anta
    ' usato per il calcolo vetro:
    ' Anta - (A x 2) + K
    Public Property KAntaMM As Integer

    '=========================================================
    ' TIPO APERTURA
    '=========================================================
    Public Property OpeningType As AntaOpeningType = AntaOpeningType.Battente

    '=========================================================
    ' LATO CERNIERE
    '=========================================================
    Public Property HingeSide As AntaHingeSide = AntaHingeSide.Left

    '=========================================================
    ' MANIGLIA
    ' - per ora non usata nel render
    '=========================================================
    Public Property HasHandle As Boolean = True
    Public Property HandleId As Integer
    Public Property HandleColorId As Integer
    Public Property HandleHeightMM As Integer
    Public Property ConnStr As String = ""
    Public Property HandlePassante As Boolean = False


    '=========================================================
    ' CONTESTO DENTRO LA CELLA
    ' - utile quando nella stessa cella ci sono 2 o più ante
    '=========================================================
    Public Property AntaCountInCell As Integer = 1
    Public Property AntaIndexInCell As Integer = 0
    Public Property InnerCells As List(Of TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec)

    '=========================================================
    ' RUOLO ANTA
    ' - principale / secondaria
    '=========================================================
    Public Property IsMainSash As Boolean = True

    Public Property Vista As TipoVista

    '=========================================================
    ' SCAMBIO BATTUTA
    ' - per ora non usato nel render
    '=========================================================
    Public Property HasScambioBattuta As Boolean = False

    '=========================================================
    ' SPESSORI PROFILO ANTA
    '=========================================================
    Public Property SpessoreInternoAntaMM As Integer
    Public Property SpessoreEsternoAntaMM As Integer

    Public Property CavaFerramentaLarghezzaMM As Integer
    Public Property CavaFerramentaAltezzaMM As Integer

    Public Property FerramentaMarchioId As Integer
    Public Property FerramentaModelloId As Integer
    Public Property SchemaFerramentaId As Integer

    '=========================================================
    ' COLORI ANTA
    ' - arrivano dal telaio in base alla vista
    '=========================================================
    Public Property FillAnta As Color = Color.WhiteSmoke
    Public Property BorderAnta As Color = Color.Black

    '=========================================================
    ' TIPO PROFILO ANTA
    '=========================================================
    Public Property FrameTypeAnta As AntaFrameType = AntaFrameType.Anta45TuttiLati

    Public Property HoverPart As AntaPartType = AntaPartType.None
    Public Property HoverLato As AntaLatoHover = AntaLatoHover.None
    Public Property HoverFermavetroLato As Integer = 0
    Public Property CellIndex As Integer = -1
    Public Property FrameCtx As FrameGeometryContext


End Class

'=========================================================
' CONTEXT GEOMETRICO ANTA
'---------------------------------------------------------
' SCOPO:
' - contiene la geometria calcolata dell’anta in WORLD/mm
'=========================================================
Public Class AntaGeometryContext

    '=========================================================
    ' COLORI ANTA
    '=========================================================
    Public Property Vista As TipoVista
    Public Property FillAnta As Color = Color.WhiteSmoke
    Public Property BorderAnta As Color = Color.Black

    Public Property SpessoreScambioMM As Single
    Public Property RectScambioBattuta As RectangleF
    Public Property PathScambioBattuta As GraphicsPath

    Public Property CavaFerramentaLarghezzaMM As Integer
    Public Property CavaFerramentaAltezzaMM As Integer

    Public Property FerramentaMarchioId As Integer
    Public Property FerramentaModelloId As Integer
    Public Property SchemaFerramentaId As Integer

    '=========================================================
    ' TIPO PROFILO ANTA
    '=========================================================
    Public Property FrameTypeAnta As AntaFrameType = AntaFrameType.Anta45TuttiLati
    Public Property ProfiloAntaId As Integer

    Public Property OpeningType As AntaOpeningType = AntaOpeningType.Battente

    '=========================================================
    ' RETTANGOLI WORLD/mm
    '=========================================================
    Public Property RectAnta As RectangleF
    Public Property RectAntaTop As RectangleF
    Public Property RectAntaRight As RectangleF
    Public Property RectAntaBottom As RectangleF
    Public Property RectAntaLeft As RectangleF
    Public Property RectInnerLight As RectangleF
    Public Property RectVetro As RectangleF
    Public Property RebateAntaPx As Single = 0.0F

    '=========================================================
    ' PATH WORLD/mm
    '=========================================================
    Public Property PathAnta As GraphicsPath
    Public Property PathAntaTop As GraphicsPath
    Public Property PathAntaRight As GraphicsPath
    Public Property PathAntaBottom As GraphicsPath
    Public Property PathAntaLeft As GraphicsPath

    Public Property HandleId As Integer
    Public Property HandleColorId As Integer
    Public Property HandleHeightMM As Integer
    Public Property ConnStr As String
    Public Property HingeSide As AntaHingeSide
    Public Property InnerCells As List(Of TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec)
    Public Property HasHandle As Boolean = True
    Public Property HandlePassante As Boolean = False
    Public Property CellIndex As Integer = -1
    Public Property ModuleIndex As Integer = -1


    Public Property HCavaMM As Integer
    '=========================================================
    ' HOVER / SELEZIONE
    '=========================================================
    Public Property HoverPart As AntaPartType = AntaPartType.None
    Public Property HoverLato As AntaLatoHover = AntaLatoHover.None
    Public Property HoverFermavetroLato As Integer = 0
    Public Property SelectedPart As AntaPartType = AntaPartType.None

    Public Property FrameCtx As FrameGeometryContext


End Class

'=========================================================
' BUILDER GEOMETRIA ANTA
'---------------------------------------------------------
' SCOPO:
' - costruisce la geometria dell’anta in WORLD/mm
'=========================================================
Public Class AntaGeometryBuilder

    '=========================================================
    ' COSTRUISCE LA GEOMETRIA DELL'ANTA (WORLD/mm)
    '=========================================================
    Public Function Build(input As AntaInput) As AntaGeometryContext

        If input Is Nothing Then Return Nothing

        Dim ctx As New AntaGeometryContext()

        ctx.OpeningType = input.OpeningType
        ctx.HingeSide = input.HingeSide
        ctx.FillAnta = input.FillAnta
        ctx.BorderAnta = input.BorderAnta
        ctx.FrameTypeAnta = input.FrameTypeAnta
        ctx.Vista = input.Vista
        ctx.HandleId = input.HandleId
        ctx.HandleColorId = input.HandleColorId
        ctx.HandleHeightMM = input.HandleHeightMM
        ctx.HasHandle = input.HasHandle
        ctx.HandlePassante = input.HandlePassante
        ctx.ConnStr = input.ConnStr
        ctx.InnerCells = input.InnerCells
        ctx.HoverPart = input.HoverPart
        ctx.HoverLato = input.HoverLato
        ctx.FerramentaMarchioId = input.FerramentaMarchioId
        ctx.FerramentaModelloId = input.FerramentaModelloId
        ctx.SchemaFerramentaId = input.SchemaFerramentaId
        ctx.HCavaMM = input.HCavaMM
        ctx.ProfiloAntaId = input.ProfiloAntaId
        ctx.CellIndex = input.CellIndex
        ctx.ModuleIndex = input.AntaIndexInCell
        ctx.FrameCtx = input.FrameCtx

        Dim rHost As RectangleF = input.RectHostWorld
        If rHost.Width <= 0 OrElse rHost.Height <= 0 Then Return ctx

        '=====================================================
        ' 1) MISURE ANTA
        ' - usa prima i valori già caricati in AntaInput
        ' - fallback al DB solo se mancanti
        '=====================================================
        Dim aAnta As Single = 0.0F
        Dim bAnta As Single = 0.0F
        Dim kAnta As Single = 0.0F

        If input.SpessoreEsternoAntaMM > 0 Then aAnta = CSng(input.SpessoreEsternoAntaMM)
        If input.SpessoreInternoAntaMM > 0 Then bAnta = CSng(input.SpessoreInternoAntaMM)
        If input.KAntaMM > 0 Then kAnta = CSng(input.KAntaMM)

        If (aAnta <= 0 OrElse bAnta <= 0) AndAlso
   input.ProfiloAntaId > 0 AndAlso
   Not String.IsNullOrWhiteSpace(input.ConnStr) Then

            Dim repo As New ProfiliRepository(input.ConnStr)
            Dim mis = repo.GetMisure(input.ProfiloAntaId)

            If mis IsNot Nothing Then
                If aAnta <= 0 Then aAnta = CSng(mis.SpessoreEsternoMM)
                If bAnta <= 0 Then bAnta = CSng(mis.SpessoreInternoMM)
                If kAnta <= 0 Then kAnta = CSng(mis.K)
            End If
        End If

        If aAnta <= 0 Then
            ctx.RectAnta = rHost
            ctx.RectInnerLight = RectangleF.Empty
            ctx.RectVetro = RectangleF.Empty
            Return ctx
        End If
        '=====================================================
        ' 2) SPESSORE DISEGNO ANTA
        ' - vista esterna usa A
        ' - vista interna usa B se presente, altrimenti A
        '=====================================================
        Dim spAntaDisegno As Single = aAnta

        If input.Vista = TipoVista.Interna AndAlso bAnta > 0 Then
            spAntaDisegno = bAnta
        End If

        If spAntaDisegno <= 0 Then spAntaDisegno = aAnta

        '=====================================================
        ' 3) SPESSORE SCAMBIO in base alla vista
        '=====================================================
        Dim spScambio As Single = 0.0F

        If input.Vista = TipoVista.Esterna Then
            If input.SpessoreEsternoScambioMM > 0 Then
                spScambio = CSng(input.SpessoreEsternoScambioMM)
            End If
        Else
            If input.SpessoreInternoScambioMM > 0 Then
                spScambio = CSng(input.SpessoreInternoScambioMM)
            End If
        End If
        '=====================================================
        ' 4) RETTANGOLO REALE ANTA
        '=====================================================
        Dim extLeft As Single
        Dim extRight As Single
        Dim extTop As Single
        Dim extBottom As Single

        If input.TelaioLeftPresente Then
            extLeft = CSng(input.SormontoAntaMM)
        Else
            extLeft = -CSng(input.RientroAntaMM)
        End If

        If input.TelaioRightPresente Then
            extRight = CSng(input.SormontoAntaMM)
        Else
            extRight = -CSng(input.RientroAntaMM)
        End If

        If input.TelaioTopPresente Then
            extTop = CSng(input.SormontoAntaMM)
        Else
            extTop = -CSng(input.RientroAntaMM)
        End If

        If input.TelaioBottomPresente Then
            extBottom = CSng(input.SormontoAntaMM)
        Else
            extBottom = -CSng(input.RientroAntaMM)
        End If

        Dim rAntaReale As New RectangleF(
    rHost.Left - extLeft,
    rHost.Top - extTop,
    rHost.Width + extLeft + extRight,
    rHost.Height + extTop + extBottom
)


        If rAntaReale.Width <= 0 OrElse rAntaReale.Height <= 0 Then Return ctx

        ctx.RectAnta = rAntaReale
        ctx.SpessoreScambioMM = spScambio

        '=====================================================
        ' 5) RETTANGOLO VETRO
        ' REGOLA:
        ' Vetro = Anta - (2 * A_anta) + (2 * K_anta)
        '=====================================================
        Dim rVetro As New RectangleF(
    rAntaReale.Left + aAnta - kAnta,
    rAntaReale.Top + aAnta - kAnta,
    rAntaReale.Width - (2.0F * aAnta) + (2.0F * kAnta),
    rAntaReale.Height - (2.0F * aAnta) + (2.0F * kAnta)
)



        If rVetro.Width > 0 AndAlso rVetro.Height > 0 Then
            ctx.RectInnerLight = rVetro
            ctx.RectVetro = rVetro
            ctx.RebateAntaPx = Math.Max(0.0F, kAnta)
        Else
            ctx.RectInnerLight = RectangleF.Empty
            ctx.RectVetro = RectangleF.Empty
            ctx.RebateAntaPx = 0.0F
        End If
        '=====================================================
        ' 6) CAVA FERRAMENTA
        '=====================================================
        Dim hCava As Integer = 0
        If input.HCavaMM > 0 Then
            hCava = input.HCavaMM
        End If

        Dim cavaLarghezza As Integer = CInt(Math.Round(rAntaReale.Width - (2 * hCava)))
        Dim cavaAltezza As Integer = CInt(Math.Round(rAntaReale.Height - (2 * hCava)))

        If cavaLarghezza < 0 Then cavaLarghezza = 0
        If cavaAltezza < 0 Then cavaAltezza = 0

        ctx.CavaFerramentaLarghezzaMM = cavaLarghezza
        ctx.CavaFerramentaAltezzaMM = cavaAltezza

        '=====================================================
        ' 7) LATI ANTA in base al tipo profilo
        '=====================================================
        Select Case input.FrameTypeAnta

            Case AntaFrameType.Anta45TuttiLati

                ctx.RectAntaTop = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top,
                rAntaReale.Width,
                spAntaDisegno
            )

                ctx.RectAntaBottom = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Bottom - spAntaDisegno,
                rAntaReale.Width,
                spAntaDisegno
            )

                ctx.RectAntaLeft = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top,
                spAntaDisegno,
                rAntaReale.Height
            )

                ctx.RectAntaRight = New RectangleF(
                rAntaReale.Right - spAntaDisegno,
                rAntaReale.Top,
                spAntaDisegno,
                rAntaReale.Height
            )

            Case AntaFrameType.Anta90MontantiLunghi

                ctx.RectAntaLeft = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top,
                spAntaDisegno,
                rAntaReale.Height
            )

                ctx.RectAntaRight = New RectangleF(
                rAntaReale.Right - spAntaDisegno,
                rAntaReale.Top,
                spAntaDisegno,
                rAntaReale.Height
            )

                ctx.RectAntaTop = New RectangleF(
                rAntaReale.Left + spAntaDisegno,
                rAntaReale.Top,
                Math.Max(0, rAntaReale.Width - (spAntaDisegno * 2.0F)),
                spAntaDisegno
            )

                ctx.RectAntaBottom = New RectangleF(
                rAntaReale.Left + spAntaDisegno,
                rAntaReale.Bottom - spAntaDisegno,
                Math.Max(0, rAntaReale.Width - (spAntaDisegno * 2.0F)),
                spAntaDisegno
            )

            Case AntaFrameType.Anta90TraversiLunghi

                ctx.RectAntaTop = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top,
                rAntaReale.Width,
                spAntaDisegno
            )

                ctx.RectAntaBottom = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Bottom - spAntaDisegno,
                rAntaReale.Width,
                spAntaDisegno
            )

                ctx.RectAntaLeft = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top + spAntaDisegno,
                spAntaDisegno,
                Math.Max(0, rAntaReale.Height - (spAntaDisegno * 2.0F))
            )

                ctx.RectAntaRight = New RectangleF(
                rAntaReale.Right - spAntaDisegno,
                rAntaReale.Top + spAntaDisegno,
                spAntaDisegno,
                Math.Max(0, rAntaReale.Height - (spAntaDisegno * 2.0F))
            )

            Case Else

                ctx.RectAntaTop = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top,
                rAntaReale.Width,
                spAntaDisegno
            )

                ctx.RectAntaBottom = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Bottom - spAntaDisegno,
                rAntaReale.Width,
                spAntaDisegno
            )

                ctx.RectAntaLeft = New RectangleF(
                rAntaReale.Left,
                rAntaReale.Top + spAntaDisegno,
                spAntaDisegno,
                Math.Max(0, rAntaReale.Height - (spAntaDisegno * 2.0F))
            )

                ctx.RectAntaRight = New RectangleF(
                rAntaReale.Right - spAntaDisegno,
                rAntaReale.Top + spAntaDisegno,
                spAntaDisegno,
                Math.Max(0, rAntaReale.Height - (spAntaDisegno * 2.0F))
            )

        End Select

        '=====================================================
        ' 8) RETTANGOLO SCAMBIO BATTUTA
        '=====================================================
        If input.HasScambioBattuta AndAlso spScambio > 0 Then

            If input.HingeSide = AntaHingeSide.Left Then
                ctx.RectScambioBattuta = New RectangleF(
                input.RectHostWorld.Right - (spScambio / 2.0F),
                ctx.RectAnta.Top,
                spScambio,
                ctx.RectAnta.Height
            )

            ElseIf input.HingeSide = AntaHingeSide.Right Then
                ctx.RectScambioBattuta = New RectangleF(
                input.RectHostWorld.Left - (spScambio / 2.0F),
                ctx.RectAnta.Top,
                spScambio,
                ctx.RectAnta.Height
            )
            End If

        End If

        If ctx.RectScambioBattuta.Width > 0 AndAlso ctx.RectScambioBattuta.Height > 0 Then
            ctx.PathScambioBattuta = New GraphicsPath()
            ctx.PathScambioBattuta.AddRectangle(ctx.RectScambioBattuta)
        End If

        '=====================================================
        ' 9) PATH LATI ANTA
        '=====================================================
        ctx.PathAntaTop = New GraphicsPath()
        ctx.PathAntaBottom = New GraphicsPath()
        ctx.PathAntaLeft = New GraphicsPath()
        ctx.PathAntaRight = New GraphicsPath()

        If input.FrameTypeAnta = AntaFrameType.Anta45TuttiLati Then

            Dim L As Single = rAntaReale.Left
            Dim T As Single = rAntaReale.Top
            Dim R As Single = rAntaReale.Right
            Dim B As Single = rAntaReale.Bottom
            Dim S As Single = spAntaDisegno

            Dim ptsTop() As PointF = {
            New PointF(L, T),
            New PointF(R, T),
            New PointF(R - S, T + S),
            New PointF(L + S, T + S)
        }
            ctx.PathAntaTop.AddPolygon(ptsTop)

            Dim ptsBottom() As PointF = {
            New PointF(L + S, B - S),
            New PointF(R - S, B - S),
            New PointF(R, B),
            New PointF(L, B)
        }
            ctx.PathAntaBottom.AddPolygon(ptsBottom)

            Dim ptsLeft() As PointF = {
            New PointF(L, T),
            New PointF(L + S, T + S),
            New PointF(L + S, B - S),
            New PointF(L, B)
        }
            ctx.PathAntaLeft.AddPolygon(ptsLeft)

            Dim ptsRight() As PointF = {
            New PointF(R - S, T + S),
            New PointF(R, T),
            New PointF(R, B),
            New PointF(R - S, B - S)
        }
            ctx.PathAntaRight.AddPolygon(ptsRight)

        Else

            If ctx.RectAntaTop.Width > 0 AndAlso ctx.RectAntaTop.Height > 0 Then
                ctx.PathAntaTop.AddRectangle(ctx.RectAntaTop)
            End If

            If ctx.RectAntaBottom.Width > 0 AndAlso ctx.RectAntaBottom.Height > 0 Then
                ctx.PathAntaBottom.AddRectangle(ctx.RectAntaBottom)
            End If

            If ctx.RectAntaLeft.Width > 0 AndAlso ctx.RectAntaLeft.Height > 0 Then
                ctx.PathAntaLeft.AddRectangle(ctx.RectAntaLeft)
            End If

            If ctx.RectAntaRight.Width > 0 AndAlso ctx.RectAntaRight.Height > 0 Then
                ctx.PathAntaRight.AddRectangle(ctx.RectAntaRight)
            End If

        End If

        '=====================================================
        ' 10) PATH ANTA GENERALE
        '=====================================================
        ctx.PathAnta = New GraphicsPath()
        If ctx.RectAnta.Width > 0 AndAlso ctx.RectAnta.Height > 0 Then
            ctx.PathAnta.AddRectangle(ctx.RectAnta)
        End If

        Return ctx

    End Function
    Private Function GetOffsetVetroMmDaProfilo(profiloId As Integer, connStr As String) As Integer

        If profiloId <= 0 Then Return 0
        If String.IsNullOrWhiteSpace(connStr) Then Return 0

        Try
            Using cn As New SQLite.SQLiteConnection(connStr)
                cn.Open()

                Using cmd As New SQLite.SQLiteCommand("
SELECT A, B, K
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", profiloId)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then Return 0

                        Dim aVal As Integer = 0
                        Dim bVal As Integer = 0
                        Dim kVal As Integer = 0

                        If Not IsDBNull(rd("A")) Then aVal = CInt(Math.Round(Convert.ToDouble(rd("A"))))
                        If Not IsDBNull(rd("B")) Then bVal = CInt(Math.Round(Convert.ToDouble(rd("B"))))
                        If Not IsDBNull(rd("K")) Then kVal = CInt(Math.Round(Convert.ToDouble(rd("K"))))

                        Dim off As Integer = aVal - (bVal + kVal)
                        If off < 0 Then off = 0

                        Return off
                    End Using
                End Using
            End Using
        Catch
            Return 0
        End Try

    End Function
End Class

'=========================================================
' RENDERER ANTA
'---------------------------------------------------------
' SCOPO:
' - disegna l’anta usando la geometria già calcolata
' - per ora SOLO profilo anta
'=========================================================
Public Class AntaRenderer

    '=========================================================
    ' DISEGNA L'ANTA
    '=========================================================
    Public Sub Render(g As Graphics, ctx As AntaGeometryContext)

        If g Is Nothing OrElse ctx Is Nothing Then Exit Sub

        '-----------------------------------------------------
        ' 1) COLORI ANTA
        '-----------------------------------------------------
        Dim fillAnta As Color = ctx.FillAnta
        Dim borderAnta As Color = ctx.BorderAnta

        If fillAnta.IsEmpty OrElse fillAnta.A = 0 Then fillAnta = Color.Gainsboro
        If borderAnta.IsEmpty OrElse borderAnta.A = 0 Then borderAnta = ControlPaint.DarkDark(fillAnta)

        '-----------------------------------------------------
        ' 2) DATI CONTENUTO INTERNO
        '-----------------------------------------------------
        Dim hasVetro As Boolean = False
        Dim hasPannello As Boolean = False
        Dim inner0 As TS_SOFTWARE.CellsJsonV2.ModuleInnerCellSpec = Nothing

        If ctx.InnerCells IsNot Nothing AndAlso ctx.InnerCells.Count > 0 Then
            inner0 = ctx.InnerCells(0)

            If inner0 IsNot Nothing AndAlso inner0.Enabled AndAlso inner0.Fill IsNot Nothing Then
                hasVetro = (inner0.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) AndAlso inner0.Fill.VetroId > 0)
                hasPannello = (inner0.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.PANNELLO_CIECO) AndAlso inner0.Fill.PannelloId > 0)
            End If
        End If

        '-----------------------------------------------------
        ' 3) VETRO ESTERNO PRIMA DEI LATI ANTA
        '-----------------------------------------------------
        If ctx.Vista = TipoVista.Esterna Then
            If hasVetro AndAlso inner0 IsNot Nothing Then

                Dim rVetro As RectangleF = ctx.RectVetro

                If rVetro.Width > 2 AndAlso rVetro.Height > 2 Then
                    Dim wFinalMm As Integer = Math.Max(1, CInt(Math.Round(rVetro.Width)))
                    Dim hFinalMm As Integer = Math.Max(1, CInt(Math.Round(rVetro.Height)))

                    CellEngine.DrawVetroInArea(
                    g:=g,
                    rV:=rVetro,
                    vetroId:=inner0.Fill.VetroId,
                    connStr:=ctx.ConnStr,
                    wFinalMm:=wFinalMm,
                    hFinalMm:=hFinalMm,
                    isHover:=(ctx.HoverPart = AntaPartType.Vetro),
                    vista:=ctx.Vista
                )

                    ' ---- FERMAVETRO VISTA ESTERNA ----
                    If inner0.Fill.FermavetroId > 0 Then
                        Dim rFvEst As New RectangleF(
                            ctx.RectVetro.Left - ctx.RebateAntaPx,
                            ctx.RectVetro.Top - ctx.RebateAntaPx,
                            ctx.RectVetro.Width + 2 * ctx.RebateAntaPx,
                            ctx.RectVetro.Height + 2 * ctx.RebateAntaPx)
                        FermavetroEngine.Draw(g, New FermavetroEngine.FermavetroInput() With {
                            .RectVetro = rFvEst,
                            .FermavetroId = inner0.Fill.FermavetroId,
                            .ConnStr = ctx.ConnStr,
                            .ScaleMmToPx = 1.0F,
                            .FrameType = ctx.FrameTypeAnta,
                            .ProfileFillColor = fillAnta,
                            .IsVistaEsterna = True,
                            .IsHover = (ctx.HoverPart = AntaPartType.Fermavetro),
                            .HoverLato = If(ctx.HoverPart = AntaPartType.Fermavetro, ctx.HoverFermavetroLato, 0)
                        })
                    End If

                End If

            End If
        End If

        '-----------------------------------------------------
        ' 4) LATI ANTA
        '-----------------------------------------------------
        Using pnAnta As New Pen(borderAnta, 3.0F)

            pnAnta.LineJoin = LineJoin.Miter
            pnAnta.MiterLimit = 2.0F

            Dim fillTop As Color = fillAnta
            Dim fillRight As Color = fillAnta
            Dim fillBottom As Color = fillAnta
            Dim fillLeft As Color = fillAnta

            If ctx.HoverLato = AntaLatoHover.Top Then fillTop = Color.Orange
            If ctx.HoverLato = AntaLatoHover.Right Then fillRight = Color.Orange
            If ctx.HoverLato = AntaLatoHover.Bottom Then fillBottom = Color.Orange
            If ctx.HoverLato = AntaLatoHover.Left Then fillLeft = Color.Orange

            If ctx.PathAntaTop IsNot Nothing AndAlso ctx.PathAntaTop.PointCount > 0 Then
                Using brTop As New SolidBrush(fillTop)
                    g.FillPath(brTop, ctx.PathAntaTop)
                End Using
                g.DrawPath(pnAnta, ctx.PathAntaTop)
            End If

            If ctx.PathAntaBottom IsNot Nothing AndAlso ctx.PathAntaBottom.PointCount > 0 Then
                Using brBottom As New SolidBrush(fillBottom)
                    g.FillPath(brBottom, ctx.PathAntaBottom)
                End Using
                g.DrawPath(pnAnta, ctx.PathAntaBottom)
            End If

            If ctx.PathAntaLeft IsNot Nothing AndAlso ctx.PathAntaLeft.PointCount > 0 Then
                Using brLeft As New SolidBrush(fillLeft)
                    g.FillPath(brLeft, ctx.PathAntaLeft)
                End Using
                g.DrawPath(pnAnta, ctx.PathAntaLeft)
            End If

            If ctx.PathAntaRight IsNot Nothing AndAlso ctx.PathAntaRight.PointCount > 0 Then
                Using brRight As New SolidBrush(fillRight)
                    g.FillPath(brRight, ctx.PathAntaRight)
                End Using
                g.DrawPath(pnAnta, ctx.PathAntaRight)
            End If

        End Using

        '-----------------------------------------------------
        ' 5) CELLA INTERNA ANTA
        ' - se vuota = giallino
        ' - se contiene vetro/pannello = trasparente
        '-----------------------------------------------------
        If ctx.RectInnerLight.Width > 0 AndAlso ctx.RectInnerLight.Height > 0 Then

            Dim hasContent As Boolean = hasVetro OrElse hasPannello

            Dim fillInner As Color = Color.Transparent
            Dim borderInner As Color = Color.Transparent

            If Not hasContent Then
                If ctx.HoverPart = AntaPartType.Vetro Then
                    fillInner = Color.FromArgb(200, 255, 165, 0)
                Else
                    fillInner = Color.FromArgb(255, 255, 252, 200)
                End If
                borderInner = Color.Transparent
            Else
                If ctx.HoverPart = AntaPartType.Vetro Then
                    fillInner = Color.Transparent
                    borderInner = Color.Transparent
                End If
            End If

            If fillInner.A > 0 Then
                Using brInner As New SolidBrush(fillInner)
                    g.FillRectangle(brInner,
                    ctx.RectInnerLight.X,
                    ctx.RectInnerLight.Y,
                    ctx.RectInnerLight.Width,
                    ctx.RectInnerLight.Height)
                End Using
            End If

            If borderInner.A > 0 Then
                Using pnInner As New Pen(borderInner, 1.2F)
                    g.DrawRectangle(pnInner,
                    ctx.RectInnerLight.X,
                    ctx.RectInnerLight.Y,
                    ctx.RectInnerLight.Width,
                    ctx.RectInnerLight.Height)
                End Using
            End If

            '-------------------------------------------------
            ' VETRO INTERNO
            ' - solo in vista interna
            '-------------------------------------------------
            If hasVetro AndAlso inner0 IsNot Nothing Then

                Dim rVetro As RectangleF = ctx.RectVetro

                If rVetro.Width > 2 AndAlso rVetro.Height > 2 Then

                    If ctx.Vista = TipoVista.Interna Then
                        Dim wFinalMm As Integer = Math.Max(1, CInt(Math.Round(rVetro.Width)))
                        Dim hFinalMm As Integer = Math.Max(1, CInt(Math.Round(rVetro.Height)))

                        CellEngine.DrawVetroInArea(
                        g:=g,
                        rV:=rVetro,
                        vetroId:=inner0.Fill.VetroId,
                        connStr:=ctx.ConnStr,
                        wFinalMm:=wFinalMm,
                        hFinalMm:=hFinalMm,
                        isHover:=(ctx.HoverPart = AntaPartType.Vetro),
                        vista:=ctx.Vista
                    )

                        ' ---- FERMAVETRO VISTA INTERNA ----
                        If inner0.Fill.FermavetroId > 0 Then
                            Dim rFvInt As New RectangleF(
                                ctx.RectVetro.Left - ctx.RebateAntaPx,
                                ctx.RectVetro.Top - ctx.RebateAntaPx,
                                ctx.RectVetro.Width + 2 * ctx.RebateAntaPx,
                                ctx.RectVetro.Height + 2 * ctx.RebateAntaPx)
                            FermavetroEngine.Draw(g, New FermavetroEngine.FermavetroInput() With {
                                .RectVetro = rFvInt,
                                .FermavetroId = inner0.Fill.FermavetroId,
                                .ConnStr = ctx.ConnStr,
                                .ScaleMmToPx = 1.0F,
                                .FrameType = ctx.FrameTypeAnta,
                                .ProfileFillColor = fillAnta,
                                .IsVistaEsterna = False,
                                .IsHover = (ctx.HoverPart = AntaPartType.Fermavetro),
                                .HoverLato = If(ctx.HoverPart = AntaPartType.Fermavetro, ctx.HoverFermavetroLato, 0)
                            })
                        End If
                    End If

                Else
                    ctx.RectVetro = RectangleF.Empty
                End If

            Else
                ctx.RectVetro = RectangleF.Empty
            End If

        End If

        DisegnaSimboloApertura(g, ctx)

        '-----------------------------------------------------
        ' 6) MANIGLIA
        '-----------------------------------------------------
        If ctx.HasHandle AndAlso ctx.HandleId > 0 AndAlso Not String.IsNullOrWhiteSpace(ctx.ConnStr) Then

            If ctx.Vista = TipoVista.Esterna AndAlso Not ctx.HandlePassante Then
                Exit Sub
            End If

            Dim repo As New ManiglieRepository(ctx.ConnStr)
            Dim manigliaEngine As New ManigliaEngine(repo)

            Dim handleHeightFinale As Integer = ctx.HandleHeightMM
            Dim handleOffsetFinale As Integer = 10

            Dim rulesEngine As New FerramentaRulesEngine(ctx.ConnStr)

            Dim aperturaTipo As Integer = 2
            Dim ruoloAnta As Integer = 1
            Dim manoDx As Integer = If(ctx.HingeSide = AntaHingeSide.Right, 1, 2)

            Dim rule As FerramentaRulesResult = rulesEngine.ResolveHandleRule(
            ctx.SchemaFerramentaId,
            aperturaTipo,
            ruoloAnta,
            manoDx,
            ctx.CavaFerramentaAltezzaMM,
            ctx.CavaFerramentaLarghezzaMM
        )

            If rule IsNot Nothing Then

                If rule.HandleHeightMM > 0 Then
                    handleHeightFinale = rule.HandleHeightMM + ctx.HCavaMM
                End If

                If rule.HandleOffsetMM > 0 Then
                    handleOffsetFinale = rule.HandleOffsetMM + ctx.HCavaMM
                End If

            ElseIf handleHeightFinale <= 0 Then

                handleHeightFinale = ctx.CavaFerramentaAltezzaMM \ 2

            End If

            manigliaEngine.DisegnaManiglia(
            g,
            ctx.RectAnta,
            ctx.HingeSide,
            ctx.Vista,
            ctx.HandleId,
            ctx.HandleColorId,
            handleHeightFinale,
            handleOffsetFinale,
            ctx.HoverPart = AntaPartType.Maniglia,
            ctx.FrameCtx,
            ctx.CellIndex,
            ctx.ModuleIndex
        )

        End If

    End Sub



    Private Function GetOffsetVetroMm(connStr As String, profiloId As Integer) As Integer

        If String.IsNullOrWhiteSpace(connStr) Then Return 0
        If profiloId <= 0 Then Return 0

        Try
            Using cn As New SQLite.SQLiteConnection(connStr)
                cn.Open()

                Using cmd As New SQLite.SQLiteCommand("
SELECT A, B, K
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", profiloId)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then Return 0

                        Dim aVal As Integer = 0
                        Dim bVal As Integer = 0
                        Dim kVal As Integer = 0

                        If Not IsDBNull(rd("A")) Then aVal = CInt(Math.Round(Convert.ToDouble(rd("A"))))
                        If Not IsDBNull(rd("B")) Then bVal = CInt(Math.Round(Convert.ToDouble(rd("B"))))
                        If Not IsDBNull(rd("K")) Then kVal = CInt(Math.Round(Convert.ToDouble(rd("K"))))

                        Dim off As Integer = aVal - (bVal + kVal)
                        If off < 0 Then off = 0

                        Return off
                    End Using
                End Using
            End Using
        Catch
            Return 0
        End Try

    End Function

    '=========================================================
    ' DISEGNA SIMBOLO APERTURA DENTRO L'ANTA
    '=========================================================
    Private Sub DisegnaSimboloApertura(g As Graphics, ctx As AntaGeometryContext)

        If g Is Nothing OrElse ctx Is Nothing Then Exit Sub

        Dim r As RectangleF
        Dim usedFallback As Boolean = False
        If ctx.RectInnerLight.Width > 0 AndAlso ctx.RectInnerLight.Height > 0 Then
            r = ctx.RectInnerLight
        ElseIf ctx.RectAnta.Width > 0 AndAlso ctx.RectAnta.Height > 0 Then
            Dim mFallback As Single = Math.Min(ctx.RectAnta.Width, ctx.RectAnta.Height) * 0.15F
            r = New RectangleF(
                ctx.RectAnta.Left + mFallback,
                ctx.RectAnta.Top + mFallback,
                Math.Max(1, ctx.RectAnta.Width - mFallback * 2),
                Math.Max(1, ctx.RectAnta.Height - mFallback * 2)
            )
            usedFallback = True
        Else
            Exit Sub
        End If

        If r.Width <= 0 OrElse r.Height <= 0 Then Exit Sub

        If usedFallback Then
            Using brFill As New SolidBrush(Color.FromArgb(180, 255, 252, 200))
                g.FillRectangle(brFill, r)
            End Using
        End If

        Dim cx As Single = r.Left + r.Width / 2.0F
        Dim cy As Single = r.Top + r.Height / 2.0F
        Dim size As Single = Math.Min(r.Width, r.Height) * 0.28F
        If size <= 0 Then Exit Sub

        '-----------------------------------------------------
        ' Pen principale simboli apertura
        ' grigio scuro + tratteggio
        '-----------------------------------------------------
        Using pn As New Pen(Color.FromArgb(40, 40, 40), 3.0F)

            pn.LineJoin = LineJoin.Round
            pn.StartCap = LineCap.Round
            pn.EndCap = LineCap.Round
            pn.DashStyle = DashStyle.Dash
            pn.DashPattern = New Single() {6.0F, 4.0F}

            '=================================================
            ' Determina il tipo apertura
            '=================================================
            Dim tipo As SimboloAperturaType = SimboloAperturaType.None

            Select Case ctx.OpeningType
                Case AntaOpeningType.Battente
                    tipo = SimboloAperturaType.Battente
                Case AntaOpeningType.DK
                    tipo = SimboloAperturaType.DK
                Case AntaOpeningType.Vasistas
                    tipo = SimboloAperturaType.Vasistas
                Case AntaOpeningType.Scorrevole
                    tipo = SimboloAperturaType.Scorrevole
                Case Else
                    tipo = SimboloAperturaType.None
            End Select

            '=================================================
            ' Disegna in base al tipo
            '=================================================
            Select Case tipo

                Case SimboloAperturaType.Battente
                    '-------------------------------------------------
                    ' Battente stile serramentista
                    '-------------------------------------------------
                    Dim hingeLeft As Boolean = (ctx.HingeSide = AntaHingeSide.Left)
                    Dim hingeRight As Boolean = (ctx.HingeSide = AntaHingeSide.Right)
                    Dim hingeTop As Boolean = (ctx.HingeSide = AntaHingeSide.Top)

                    Dim margin As Single = Math.Min(r.Width, r.Height) * 0.05F

                    Dim startPt As PointF
                    Dim midPt As PointF
                    Dim endPt As PointF

                    If hingeLeft Then
                        startPt = New PointF(r.Left + margin, r.Top + margin)
                        midPt = New PointF(r.Right - margin, r.Top + r.Height / 2.0F)
                        endPt = New PointF(r.Left + margin, r.Bottom - margin)

                    ElseIf hingeRight Then
                        startPt = New PointF(r.Right - margin, r.Top + margin)
                        midPt = New PointF(r.Left + margin, r.Top + r.Height / 2.0F)
                        endPt = New PointF(r.Right - margin, r.Bottom - margin)

                    ElseIf hingeTop Then
                        startPt = New PointF(r.Left + margin, r.Top + margin)
                        midPt = New PointF(r.Left + r.Width / 2.0F, r.Bottom - margin)
                        endPt = New PointF(r.Right - margin, r.Top + margin)

                    Else
                        ' Bottom o default
                        startPt = New PointF(r.Left + margin, r.Bottom - margin)
                        midPt = New PointF(r.Left + r.Width / 2.0F, r.Top + margin)
                        endPt = New PointF(r.Right - margin, r.Bottom - margin)
                    End If

                    g.DrawLine(pn, startPt, midPt)
                    g.DrawLine(pn, midPt, endPt)


                Case SimboloAperturaType.DK
                    '-------------------------------------------------
                    ' DK:
                    ' 1) simbolo battente
                    ' 2) due linee dal basso sx/dx verso il centro alto
                    '-------------------------------------------------
                    Dim rectDK As RectangleF = ctx.RectInnerLight
                    If rectDK.Width <= 0 OrElse rectDK.Height <= 0 Then Exit Select

                    Dim margin As Single = Math.Min(rectDK.Width, rectDK.Height) * 0.05F

                    Dim hingeLeft As Boolean = (ctx.HingeSide = AntaHingeSide.Left)
                    Dim hingeRight As Boolean = (ctx.HingeSide = AntaHingeSide.Right)
                    Dim hingeTop As Boolean = (ctx.HingeSide = AntaHingeSide.Top)

                    '-----------------------------
                    ' Parte battente
                    '-----------------------------
                    Dim startPt As PointF
                    Dim midPt As PointF
                    Dim endPt As PointF

                    If hingeLeft Then
                        startPt = New PointF(rectDK.Left + margin, rectDK.Top + margin)
                        midPt = New PointF(rectDK.Right - margin, rectDK.Top + rectDK.Height / 2.0F)
                        endPt = New PointF(rectDK.Left + margin, rectDK.Bottom - margin)

                    ElseIf hingeRight Then
                        startPt = New PointF(rectDK.Right - margin, rectDK.Top + margin)
                        midPt = New PointF(rectDK.Left + margin, rectDK.Top + rectDK.Height / 2.0F)
                        endPt = New PointF(rectDK.Right - margin, rectDK.Bottom - margin)

                    ElseIf hingeTop Then
                        startPt = New PointF(rectDK.Left + margin, rectDK.Top + margin)
                        midPt = New PointF(rectDK.Left + rectDK.Width / 2.0F, rectDK.Bottom - margin)
                        endPt = New PointF(rectDK.Right - margin, rectDK.Top + margin)

                    Else
                        ' Bottom o default
                        startPt = New PointF(rectDK.Left + margin, rectDK.Bottom - margin)
                        midPt = New PointF(rectDK.Left + rectDK.Width / 2.0F, rectDK.Top + margin)
                        endPt = New PointF(rectDK.Right - margin, rectDK.Bottom - margin)
                    End If

                    ' Disegno battente
                    g.DrawLine(pn, startPt, midPt)
                    g.DrawLine(pn, midPt, endPt)

                    '-----------------------------
                    ' Parte vasistas della DK
                    ' due linee dal basso verso il centro alto
                    '-----------------------------
                    Dim topCenter As New PointF(rectDK.Left + rectDK.Width / 2.0F, rectDK.Top + margin)
                    Dim dkStart1 As New PointF(rectDK.Left + margin, rectDK.Bottom - margin)
                    Dim dkStart2 As New PointF(rectDK.Right - margin, rectDK.Bottom - margin)

                    g.DrawLine(pn, dkStart1, topCenter)
                    g.DrawLine(pn, dkStart2, topCenter)


                Case SimboloAperturaType.Vasistas
                    '-------------------------------------------------
                    ' Vasistas
                    '-------------------------------------------------
                    g.DrawLine(pn,
                               r.Left + size * 0.1F, r.Top + size * 0.9F,
                               r.Right - size * 0.1F, r.Top + size * 0.1F)


                Case SimboloAperturaType.Scorrevole, SimboloAperturaType.Traslante
                    '-------------------------------------------------
                    ' Scorrevole / Traslante
                    '-------------------------------------------------
                    g.DrawRectangle(pn, cx - size * 0.5F, cy - size * 0.15F, size, size * 0.3F)
                    g.DrawLine(pn, cx + size * 0.5F, cy, cx + size * 0.65F, cy)
                    g.DrawLine(pn, cx + size * 0.65F, cy, cx + size * 0.55F, cy - size * 0.1F)
                    g.DrawLine(pn, cx + size * 0.65F, cy, cx + size * 0.55F, cy + size * 0.1F)


                Case SimboloAperturaType.AlzanteScorrevole
                    '-------------------------------------------------
                    ' Alzante scorrevole
                    '-------------------------------------------------
                    g.DrawRectangle(pn, cx - size * 0.15F, cy - size * 0.5F, size * 0.3F, size)
                    g.DrawLine(pn, cx, cy - size * 0.5F, cx, cy - size * 0.65F)
                    g.DrawLine(pn, cx, cy - size * 0.65F, cx - size * 0.1F, cy - size * 0.55F)
                    g.DrawLine(pn, cx, cy - size * 0.65F, cx + size * 0.1F, cy - size * 0.55F)


                Case SimboloAperturaType.Bilico
                    '-------------------------------------------------
                    ' Bilico
                    '-------------------------------------------------
                    g.DrawArc(pn, cx - size, cy - size, size * 2, size * 2, 200, 140)
                    g.DrawLine(pn, cx, cy - size * 0.7F, cx + size * 0.1F, cy - size * 0.6F)
                    g.DrawLine(pn, cx, cy - size * 0.7F, cx - size * 0.1F, cy - size * 0.6F)


                Case SimboloAperturaType.Sporgere
                    '-------------------------------------------------
                    ' Sporgere
                    '-------------------------------------------------
                    g.DrawLine(pn, cx, cy - size * 0.3F, cx, cy + size * 0.3F)
                    g.DrawLine(pn, cx, cy - size * 0.3F, cx + size * 0.2F, cy - size * 0.2F)
                    g.DrawLine(pn, cx, cy - size * 0.3F, cx - size * 0.2F, cy - size * 0.2F)

                Case Else
                    '-------------------------------------------------
                    ' None / tipo non configurato: disegna X tratteggiata
                    ' per indicare che c'è un'anta ma senza apertura definita
                    '-------------------------------------------------
                    Dim mX As Single = Math.Min(r.Width, r.Height) * 0.1F
                    g.DrawLine(pn, r.Left + mX, r.Top + mX, r.Right - mX, r.Bottom - mX)
                    g.DrawLine(pn, r.Right - mX, r.Top + mX, r.Left + mX, r.Bottom - mX)

            End Select

        End Using

    End Sub





End Class

'=========================================================
' ENGINE ANTA
'---------------------------------------------------------
' SCOPO:
' - collega Builder + Renderer
' - è il punto di ingresso da chiamare dal FrameRenderer
'=========================================================
Public Class AntaEngine

    Private ReadOnly _builder As New AntaGeometryBuilder()
    Private ReadOnly _renderer As New AntaRenderer()

    '=========================================================
    ' ENTRY POINT
    '=========================================================
    Public Sub DisegnaAnta(g As Graphics, input As AntaInput)

        If g Is Nothing OrElse input Is Nothing Then Exit Sub

        '-----------------------------------------------------
        ' 1) COSTRUZIONE GEOMETRIA
        '-----------------------------------------------------
        If input.HCavaMM <= 0 Then input.HCavaMM = GetHCavaProfilo(input.ConnStr, input.ProfiloAntaId)
        Dim ctx As AntaGeometryContext = _builder.Build(input)
        If ctx Is Nothing Then Exit Sub

        '-----------------------------------------------------
        ' 2) RENDER
        '-----------------------------------------------------
        _renderer.Render(g, ctx)

    End Sub

    Private Function GetHCavaProfilo(connStr As String, profiloId As Integer) As Integer

        If String.IsNullOrWhiteSpace(connStr) Then Return 0
        If profiloId <= 0 Then Return 0

        Using conn As New SQLite.SQLiteConnection(connStr)
            conn.Open()

            Using cmd As New SQLite.SQLiteCommand("
SELECT H
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@id", profiloId)

                Dim o As Object = cmd.ExecuteScalar()

                If o Is Nothing OrElse IsDBNull(o) Then Return 0

                Dim n As Integer = 0
                Integer.TryParse(o.ToString(), n)

                Debug.WriteLine("H letto da DB = " & n.ToString())

                Return n

            End Using
        End Using

    End Function

End Class