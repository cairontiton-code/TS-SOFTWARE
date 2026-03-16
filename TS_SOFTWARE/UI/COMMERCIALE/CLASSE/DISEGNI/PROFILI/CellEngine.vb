Option Strict On

Imports System.Data.SQLite
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports TS_SOFTWARE.TS_SOFTWARE.CellsJson
Imports TS_SOFTWARE.CellsJsonV2
Imports System.Data
Imports System.Windows.Forms

'=========================================================
' CellEngine
'---------------------------------------------------------
' SCOPO:
' - Disegna il CONTENUTO della singola cella (ANTA/FISSO/PANNELLO)
' - Input: rectCellPx già in PIXEL (screen) + CellItem dal CellsJson
' - Output: disegno su Graphics
'=========================================================
Public NotInheritable Class CellEngine

    '========================
    ' GLOBALE: offset vetro (mm) calcolato da profilo
    '========================
    Private Shared _offsetVetroMM As Integer = 0

    Private Sub New()
    End Sub

    '========================
    ' STILE (puoi cambiare qui)
    '========================
    Private Const StrokeMain As Single = 2.0F
    Private Const StrokeThin As Single = 1.2F

    Private Shared ReadOnly PnMain As Pen = New Pen(Color.Black, StrokeMain)
    Private Shared ReadOnly PnThin As Pen = New Pen(Color.Black, StrokeThin)
    Private Shared ReadOnly BrGlass As Brush = New SolidBrush(Color.FromArgb(30, 0, 120, 255)) ' leggero (facoltativo)
    Private Shared ReadOnly BrPanelCore As Brush = New SolidBrush(Color.FromArgb(25, 0, 0, 0)) ' ombra core
    Private Shared ReadOnly BrWhite As Brush = New SolidBrush(Color.White)

    '=========================================================
    ' API principale: disegna una cella
    '=========================================================
    Public Shared Sub DrawCellContent(g As Graphics, rectCellPx As RectangleF, item As JsonCellsContent.CellItem)
        If g Is Nothing Then Exit Sub
        If item Is Nothing Then Exit Sub
        If rectCellPx.Width <= 1 OrElse rectCellPx.Height <= 1 Then Exit Sub
        If item.Kind = JsonCellsContent.CellKind.NONE Then Exit Sub

        Dim st As GraphicsState = g.Save()
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Try
            Select Case item.Kind
                Case JsonCellsContent.CellKind.ANTA
                    DrawAnta(g, rectCellPx, item)

                Case JsonCellsContent.CellKind.FISSO
                    DrawFisso(g, rectCellPx, item)

                Case JsonCellsContent.CellKind.PANNELLO
                    DrawPannello(g, rectCellPx, item)
            End Select

        Finally
            g.Restore(st)
        End Try
    End Sub

    '=========================================================
    ' Disegna contenuti di TUTTE le celle
    '=========================================================
    Public Shared Sub DrawCellsContent(g As Graphics,
                                      ctx As FrameGeometryContext,
                                      modello As ModelloElemento,
                                      view As FrameViewSettings)

        If g Is Nothing OrElse ctx Is Nothing OrElse modello Is Nothing OrElse view Is Nothing Then Exit Sub

        Dim celle = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
        If celle Is Nothing OrElse celle.Count = 0 Then Exit Sub

        Dim json As String = If(modello.CellsJson, "")

        For i As Integer = 0 To celle.Count - 1
            Dim c = celle(i)
            If c Is Nothing Then Continue For
            If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For

            Dim it As JsonCellsContent.CellItem = JsonCellsContent.GetCell(json, i)
            If it Is Nothing Then Continue For

            DrawCellContent(g, c.Rect, it)
        Next
    End Sub

    '=========================================================
    ' ANTA
    '---------------------------------------------------------
    ' Disegna una o più ante nella stessa cella
    ' - usa item.Ante se presente
    ' - fallback su item.Anta
    '=========================================================
    Private Shared Sub DrawAnta(g As Graphics, rectCellPx As RectangleF, item As JsonCellsContent.CellItem)

        If g Is Nothing Then Exit Sub
        If item Is Nothing Then Exit Sub
        If rectCellPx.Width <= 1 OrElse rectCellPx.Height <= 1 Then Exit Sub

        '=====================================================
        ' 1) Costruisco lista ante da disegnare
        '=====================================================
        Dim listaAnte As New List(Of JsonCellsContent.AntaSpec)()

        If item.Ante IsNot Nothing AndAlso item.Ante.Count > 0 Then
            For Each a In item.Ante
                If a IsNot Nothing Then listaAnte.Add(a)
            Next
        End If

        If listaAnte.Count = 0 AndAlso item.Anta IsNot Nothing Then
            listaAnte.Add(item.Anta)
        End If

        If listaAnte.Count = 0 Then Exit Sub

        '=====================================================
        ' 2) Numero ante
        '=====================================================
        Dim nAnte As Integer = listaAnte.Count
        If nAnte <= 0 Then nAnte = 1

        '=====================================================
        ' 3) Rettangolo host interno alla cella
        '=====================================================
        Dim rHost As RectangleF = InflateRect(rectCellPx, -2.0F)
        If rHost.Width <= 2 OrElse rHost.Height <= 2 Then Exit Sub

        '=====================================================
        ' 4) Suddivido la cella in ante affiancate
        '=====================================================
        Dim wSash As Single = rHost.Width / CSng(nAnte)

        For i As Integer = 0 To nAnte - 1

            Dim spec As JsonCellsContent.AntaSpec = listaAnte(i)
            If spec Is Nothing Then Continue For

            Dim x As Single = rHost.Left + (i * wSash)
            Dim w As Single = wSash

            ' ultima anta: chiusura precisa a destra
            If i = nAnte - 1 Then
                w = rHost.Right - x
            End If

            Dim rSashHost As New RectangleF(x, rHost.Top, w, rHost.Height)
            If rSashHost.Width <= 2 OrElse rSashHost.Height <= 2 Then Continue For

            '-------------------------------------------------
            ' Bordo anta
            '-------------------------------------------------
            Dim rAnta As RectangleF = InflateRect(rSashHost, -6.0F)
            If rAnta.Width <= 2 OrElse rAnta.Height <= 2 Then Continue For

            g.DrawRectangle(PnMain, rAnta.X, rAnta.Y, rAnta.Width, rAnta.Height)

            '-------------------------------------------------
            ' Fill interno anta
            '-------------------------------------------------
            If item.Fill IsNot Nothing Then
                Select Case item.Fill.Kind
                    Case JsonCellsContent.FillKind.VETRO
                        DrawVetro(g, rAnta, item.Fill)
                        DrawFermavetro(g, rAnta, item.Fill)

                    Case JsonCellsContent.FillKind.PANNELLO_CIECO
                        DrawPannelloInterno(g, rAnta, item.Fill)
                        DrawFermavetro(g, rAnta, item.Fill)
                End Select
            End If

            '-------------------------------------------------
            ' Ferramenta e simboli della singola anta
            '-------------------------------------------------
            DrawCerniere(g, rAnta, spec.ManoDestra)
            DrawManiglia(g, rAnta, spec.ManoDestra)

            Select Case spec.Apertura
                Case JsonCellsContent.AperturaKind.DK
                    DrawSimboloDK(g, rAnta, spec.ManoDestra)

                Case Else
                    ' altri simboli dopo
            End Select

        Next

    End Sub

    '=========================================================
    ' FISSO
    '=========================================================
    Private Shared Sub DrawFisso(g As Graphics, rectCellPx As RectangleF, item As JsonCellsContent.CellItem)

        Dim r As RectangleF = InflateRect(rectCellPx, -3.0F)
        g.DrawRectangle(PnMain, r.X, r.Y, r.Width, r.Height)

        If item.Fill IsNot Nothing Then
            Select Case item.Fill.Kind
                Case JsonCellsContent.FillKind.VETRO
                    DrawVetro(g, r, item.Fill)
                    DrawFermavetro(g, r, item.Fill)

                Case JsonCellsContent.FillKind.PANNELLO_CIECO
                    DrawPannelloInterno(g, r, item.Fill)
                    DrawFermavetro(g, r, item.Fill)
            End Select
        End If
    End Sub

    '=========================================================
    ' PANNELLO (cella piena)
    '=========================================================
    Private Shared Sub DrawPannello(g As Graphics, rectCellPx As RectangleF, item As JsonCellsContent.CellItem)

        Dim r As RectangleF = InflateRect(rectCellPx, -3.0F)
        g.DrawRectangle(PnMain, r.X, r.Y, r.Width, r.Height)

        ' Pannello "sandwich" anche senza Fill (così si vede sempre diverso dal vetro)
        DrawPannelloSandwich(g, r)

        ' Se vuoi fermavetro anche sul pannello (dipende dal tuo modello)
        If item.Fill IsNot Nothing Then
            DrawFermavetro(g, r, item.Fill)
        End If
    End Sub

    '=========================================================
    ' ConnString DB (uguale logica a FrmClienti)
    '=========================================================
    Private Shared Function GetConnStringDb() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function
    '=========================================================
    ' VETRO (cartoon pulito) + HIT TEST (priorità sopra cella)
    ' - ✅ legge Vetri.TestoVetro dal DB con fill.VetroId
    ' - ✅ disegna TestoVetro al centro del vetro
    '=========================================================
    Private Shared Sub DrawVetro(
    g As Graphics,
    rHost As RectangleF,
    fill As JsonCellsContent.FillSpec,
    Optional insetPx As Single = 10.0F,
    Optional profiloLeftId As Integer = 0,
    Optional pxPerMm As Single = 0.0F,
    Optional connStr As String = Nothing,
    Optional cellWMm As Integer = 0,
    Optional cellHMm As Integer = 0,
    Optional ctx As FrameGeometryContext = Nothing,
    Optional cellIndex As Integer = -1,
    Optional vista As TipoVista = TipoVista.Interna
)

        '=====================================================
        ' 1) controlli minimi
        '=====================================================
        If g Is Nothing Then Exit Sub
        If fill Is Nothing Then Exit Sub
        If rHost.Width <= 2 OrElse rHost.Height <= 2 Then Exit Sub

        '=====================================================
        ' 2) se connStr non arriva dall'esterno, la ricavo io
        '=====================================================
        If String.IsNullOrWhiteSpace(connStr) Then
            connStr = GetConnStringDb()
        End If

        '=====================================================
        ' 3) calcolo offset da DB: salva in _offsetVetroMM
        '=====================================================
        CalcolaOffsetVetroDaProfilo(profiloLeftId, connStr)

        Dim offMm As Integer = _offsetVetroMM
        If offMm < 0 Then offMm = 0

        '=====================================================
        ' 4) Inset in PX: se ho offMm e pxPerMm valido -> uso quello
        '=====================================================
        Dim insetFinalPx As Single = insetPx

        If offMm > 0 AndAlso pxPerMm > 0.0001F Then
            insetFinalPx = CSng(offMm) * pxPerMm
        End If

        If insetFinalPx <= 0.1F Then insetFinalPx = 10.0F

        '=====================================================
        ' 5) Rettangolo vetro = rHost rientrato su 4 lati
        '=====================================================
        Dim rV As RectangleF = InflateRect(rHost, insetFinalPx)
        If rV.Width <= 6 OrElse rV.Height <= 6 Then Exit Sub

        '=====================================================
        ' 5.1) SALVO HIT VETRO (SCREEN) per hover/click
        '=====================================================
        If ctx IsNot Nothing AndAlso cellIndex >= 0 Then
            If ctx.VetroHits Is Nothing Then ctx.VetroHits = New List(Of FrameGeometryContext.VetroHit)()
            ctx.VetroHits.Add(New FrameGeometryContext.VetroHit With {
            .CellIndex = cellIndex,
            .RectScreen = rV,
            .VetroId = If(fill IsNot Nothing, fill.VetroId, 0),
            .CellWMm = cellWMm,
            .CellHMm = cellHMm,
            .ConnStr = If(Not String.IsNullOrWhiteSpace(connStr), connStr, "")
        })
            ' Fermavetro hit: 4 band rects (rHost ring, NON overlap con rV)
            If fill IsNot Nothing AndAlso fill.FermavetroId > 0 Then
                If ctx.FermavetroHits Is Nothing Then ctx.FermavetroHits = New List(Of FrameGeometryContext.FermavetroHit)()
                Dim bandW As Single = Math.Max(2, (rHost.Width - rV.Width) / 2.0F)
                Dim bandH As Single = Math.Max(2, (rHost.Height - rV.Height) / 2.0F)
                Dim sides() As (lato As Integer, r As RectangleF) = {
                    (FermavetroEngine.LATO_TOP, New RectangleF(rHost.Left, rHost.Top, rHost.Width, bandH)),
                    (FermavetroEngine.LATO_BOTTOM, New RectangleF(rHost.Left, rHost.Bottom - bandH, rHost.Width, bandH)),
                    (FermavetroEngine.LATO_LEFT, New RectangleF(rHost.Left, rHost.Top + bandH, bandW, rHost.Height - 2 * bandH)),
                    (FermavetroEngine.LATO_RIGHT, New RectangleF(rHost.Right - bandW, rHost.Top + bandH, bandW, rHost.Height - 2 * bandH))
                }
                For Each s In sides
                    ctx.FermavetroHits.Add(New FrameGeometryContext.FermavetroHit With {
                        .CellIndex = cellIndex,
                        .Lato = s.lato,
                        .RectScreen = s.r
                    })
                Next
            End If
        End If

        '=====================================================
        ' 6) Disegno vetro (cartoon)
        '=====================================================
        Using pn As New Pen(Color.Gray, 0.6F)
            g.DrawRectangle(pn, rV.X, rV.Y, rV.Width, rV.Height)
        End Using

        Dim rV2 As RectangleF = InflateRect(rV, 3.0F)
        If rV2.Width > 2 AndAlso rV2.Height > 2 Then
            Using pn2 As New Pen(Color.Silver, 0.5F)
                g.DrawRectangle(pn2, rV2.X, rV2.Y, rV2.Width, rV2.Height)
            End Using
        End If

        Dim isHover As Boolean = False
        If ctx IsNot Nothing AndAlso cellIndex >= 0 Then
            If cellIndex = ctx.HoverVetroIndex Then isHover = True
        End If

        '=====================================================
        ' ✅ MODIFICA: colore vetro da DB (Vetri.ColoreRalId -> ColoriRal.Hex)
        ' - se NULL/0 => blu standard
        '=====================================================
        Dim ralId As Integer = LeggiColoreRalIdDaDb(fill.VetroId, connStr)
        Dim hex As String = If(ralId > 0, LeggiHexRalDaDb(ralId, connStr), "")

        Dim baseColor As Color
        If ralId > 0 AndAlso Not String.IsNullOrWhiteSpace(hex) Then
            baseColor = ColorFromHex(hex, 35) ' alpha vetro
            If baseColor = Color.Empty Then
                baseColor = Color.FromArgb(18, 0, 120, 255) ' fallback
            End If
        Else
            baseColor = Color.FromArgb(18, 0, 120, 255) ' standard blu
        End If

        Dim fillColor As Color = baseColor

        '=====================================================
        ' SFONDO PULITO - garantisce colore vetro identico
        ' indipendentemente da cosa c'è sotto (cella, root, ecc.)
        '=====================================================
        Using brClean As New SolidBrush(Color.White)
            g.FillRectangle(brClean, rV)
        End Using

        If vista = TipoVista.Esterna Then
            Using brSeat As New SolidBrush(Color.FromArgb(20, Color.Black))
                g.FillRectangle(brSeat, rV)
            End Using
            Using pnSeat As New Pen(Color.FromArgb(110, 110, 110), 1.0F)
                g.DrawRectangle(pnSeat, rV.X, rV.Y, rV.Width, rV.Height)
            End Using
        End If

        Using br As New SolidBrush(fillColor)
            g.FillRectangle(br, rV)
        End Using

        Using pnFx As New Pen(Color.Black, 1.0F)
            pnFx.DashStyle = DashStyle.Solid

            Dim x1 As Single = rV.Left + (rV.Width * 0.18F)
            Dim y1 As Single = rV.Top + (rV.Height * 0.25F)
            Dim x2 As Single = rV.Left + (rV.Width * 0.55F)
            Dim y2 As Single = rV.Top + (rV.Height * 0.05F)

            g.DrawLine(pnFx, x1, y1, x2, y2)

            Dim off As Single = 6.0F
            g.DrawLine(pnFx, x1 + off, y1 + off, x2 + off, y2 + off)
        End Using

        '=====================================================
        ' TESTO VETRO dal DB -> centro del vetro
        ' - stile tecnico uguale al vetro anta
        '=====================================================
        Dim testoVetro As String = LeggiTestoVetroDaDb(fill.VetroId, connStr)

        If Not String.IsNullOrWhiteSpace(testoVetro) Then

            Dim fontSizeCentro As Single = Math.Max(10.0F, Math.Min(24.0F, rV.Width / 18.0F))
            Using fnt As New Font("Consolas", fontSizeCentro, FontStyle.Bold, GraphicsUnit.Point),
          brTxt As New SolidBrush(Color.Black)

                Dim szT As SizeF = g.MeasureString(testoVetro, fnt)

                Dim xC As Single = rV.Left + (rV.Width - szT.Width) / 2.0F
                Dim yC As Single = rV.Top + (rV.Height - szT.Height) / 2.0F

                g.DrawString(testoVetro, fnt, brTxt, xC, yC)

            End Using

        End If

        '=====================================================
        ' TESTO MISURE (mm) = MISURE FINITE (dopo offset)
        ' - stile tecnico uguale al vetro anta
        '=====================================================
        Dim wFinalMmCalc As Integer = 0
        Dim hFinalMmCalc As Integer = 0

        If cellWMm > 0 AndAlso cellHMm > 0 Then
            wFinalMmCalc = Math.Max(1, cellWMm - (2 * offMm))
            hFinalMmCalc = Math.Max(1, cellHMm - (2 * offMm))
        ElseIf pxPerMm > 0.0001F Then
            wFinalMmCalc = Math.Max(1, CInt(Math.Round(rV.Width / pxPerMm)))
            hFinalMmCalc = Math.Max(1, CInt(Math.Round(rV.Height / pxPerMm)))
        End If

        If wFinalMmCalc > 0 AndAlso hFinalMmCalc > 0 Then
            Dim txt As String = $"{wFinalMmCalc} x {hFinalMmCalc}"

            Dim fontSizeMisura As Single = Math.Max(8.0F, Math.Min(14.0F, rV.Width / 28.0F))
            Using fnt As New Font("Consolas", fontSizeMisura, FontStyle.Bold, GraphicsUnit.Point),
          brTxt As New SolidBrush(Color.Black)

                Dim sz As SizeF = g.MeasureString(txt, fnt)

                Dim xTxt As Single = rV.Right - sz.Width - 16.0F
                Dim yTxt As Single = rV.Bottom - sz.Height - 14.0F

                g.DrawString(txt, fnt, brTxt, xTxt, yTxt)

            End Using
        End If

    End Sub
    '=========================================================
    ' VETRO IN AREA GENERICA (ANTA / INNER LIGHT)
    '---------------------------------------------------------
    ' SCOPO:
    ' - riutilizza la stessa logica grafica del vetro
    ' - NON dipende dal telaio/cella
    ' - riceve già il rettangolo vetro finale da fuori
    ' - la misura reale NON cambia tra interno/esterno
    '=========================================================
    Public Shared Sub DrawVetroInArea(
    g As Graphics,
    rV As RectangleF,
    vetroId As Integer,
    Optional connStr As String = Nothing,
    Optional wFinalMm As Integer = 0,
    Optional hFinalMm As Integer = 0,
    Optional isHover As Boolean = False,
    Optional vista As TipoVista = TipoVista.Interna,
    Optional suppressText As Boolean = False,
    Optional screenScale As Single = 1.0F
)

        If g Is Nothing Then Exit Sub
        If vetroId <= 0 Then Exit Sub
        If rV.Width <= 6 OrElse rV.Height <= 6 Then Exit Sub

        If String.IsNullOrWhiteSpace(connStr) Then
            connStr = GetConnStringDb()
        End If

        '=====================================================
        ' RETTANGOLO VISIVO
        ' REGOLA:
        ' - il vetro NON deve cambiare misura tra interno/esterno
        '=====================================================
        Dim rVVisual As RectangleF = rV

        '=====================================================
        ' Colore vetro da DB
        '=====================================================
        Dim ralId As Integer = LeggiColoreRalIdDaDb(vetroId, connStr)
        Dim hex As String = If(ralId > 0, LeggiHexRalDaDb(ralId, connStr), "")

        Dim baseColor As Color
        If ralId > 0 AndAlso Not String.IsNullOrWhiteSpace(hex) Then
            baseColor = ColorFromHex(hex, 35)
            If baseColor = Color.Empty Then
                baseColor = Color.FromArgb(18, 0, 120, 255)
            End If
        Else
            baseColor = Color.FromArgb(18, 0, 120, 255)
        End If

        Dim fillColor As Color =
        If(isHover,
           Color.Orange,
           baseColor)

        '=====================================================
        ' SFONDO PULITO - garantisce colore vetro identico
        ' indipendentemente da cosa c'è sotto (cella, root, ecc.)
        '=====================================================
        Using brClean As New SolidBrush(Color.White)
            g.FillRectangle(brClean, rVVisual)
        End Using

        '=====================================================
        ' EFFETTO ESTERNA
        '=====================================================
        If vista = TipoVista.Esterna Then
            Using brSeat As New SolidBrush(Color.FromArgb(20, Color.Black))
                g.FillRectangle(brSeat, rV)
            End Using
            Using pnSeat As New Pen(Color.FromArgb(110, 110, 110), 1.0F)
                g.DrawRectangle(pnSeat, rV.X, rV.Y, rV.Width, rV.Height)
            End Using
        End If

        '=====================================================
        ' RIEMPIMENTO VETRO
        '=====================================================
        Using br As New SolidBrush(fillColor)
            g.FillRectangle(br, rVVisual)
        End Using

        '=====================================================
        ' BORDI VETRO
        '=====================================================
        Using pn As New Pen(Color.Gray, 0.6F)
            g.DrawRectangle(pn, rVVisual.X, rVVisual.Y, rVVisual.Width, rVVisual.Height)
        End Using

        Dim rV2 As RectangleF = InflateRect(rVVisual, 3.0F)
        If rV2.Width > 2 AndAlso rV2.Height > 2 Then
            Using pn2 As New Pen(Color.Silver, 0.5F)
                g.DrawRectangle(pn2, rV2.X, rV2.Y, rV2.Width, rV2.Height)
            End Using
        End If

        '=====================================================
        ' RIFLESSI
        '=====================================================
        Using pnFx As New Pen(Color.Black, 1.0F)
            pnFx.DashStyle = DashStyle.Solid

            Dim x1 As Single = rVVisual.Left + (rVVisual.Width * 0.18F)
            Dim y1 As Single = rVVisual.Top + (rVVisual.Height * 0.25F)
            Dim x2 As Single = rVVisual.Left + (rVVisual.Width * 0.55F)
            Dim y2 As Single = rVVisual.Top + (rVVisual.Height * 0.05F)

            g.DrawLine(pnFx, x1, y1, x2, y2)

            Dim off As Single = 6.0F
            g.DrawLine(pnFx, x1 + off, y1 + off, x2 + off, y2 + off)
        End Using

        If Not suppressText Then

            Dim testoVetro As String = LeggiTestoVetroDaDb(vetroId, connStr)

            If Not String.IsNullOrWhiteSpace(testoVetro) Then

                If vista = TipoVista.Esterna Then
                    Dim elems() As Single = g.Transform.Elements
                    Dim zoom As Single = Math.Abs(elems(3)) * screenScale

                    Dim corners() As PointF = {
                        New PointF(rVVisual.Left, rVVisual.Top),
                        New PointF(rVVisual.Right, rVVisual.Bottom)
                    }
                    Dim mxE As Matrix = g.Transform.Clone()
                    mxE.TransformPoints(corners)
                    mxE.Dispose()
                    Dim rScr As New RectangleF(
                        Math.Min(corners(0).X, corners(1).X),
                        Math.Min(corners(0).Y, corners(1).Y),
                        Math.Abs(corners(1).X - corners(0).X),
                        Math.Abs(corners(1).Y - corners(0).Y))

                    Dim fsE As Single = Math.Max(4.0F, Math.Max(14.0F, Math.Min(40.0F, rVVisual.Width / 10.0F)) * zoom)
                    Dim stTE As System.Drawing.Drawing2D.GraphicsState = g.Save()
                    Try
                        g.ResetTransform()
                        Using fntE As New Font("Consolas", fsE, FontStyle.Bold, GraphicsUnit.Point),
                              brE As New SolidBrush(Color.Black)
                            Dim szE As SizeF = g.MeasureString(testoVetro, fntE)
                            g.DrawString(testoVetro, fntE, brE,
                                rScr.Left + (rScr.Width - szE.Width) / 2.0F,
                                rScr.Top + (rScr.Height - szE.Height) / 2.0F)
                        End Using
                    Finally
                        g.Restore(stTE)
                    End Try
                Else
                    Dim fontSizeCentro As Single = Math.Max(14.0F, Math.Min(40.0F, rVVisual.Width / 10.0F)) * screenScale
                    Using fnt As New Font("Consolas", Math.Max(4.0F, fontSizeCentro), FontStyle.Bold, GraphicsUnit.Point),
                          brTxt As New SolidBrush(Color.Black)
                        Dim szT As SizeF = g.MeasureString(testoVetro, fnt)
                        Dim xC As Single = rVVisual.Left + (rVVisual.Width - szT.Width) / 2.0F
                        Dim yC As Single = rVVisual.Top + (rVVisual.Height - szT.Height) / 2.0F
                        g.DrawString(testoVetro, fnt, brTxt, xC, yC)
                    End Using
                End If

            End If

        End If

        If Not suppressText AndAlso wFinalMm > 0 AndAlso hFinalMm > 0 Then

            Dim txt As String = $"{wFinalMm} x {hFinalMm}"

            If vista = TipoVista.Esterna Then
                Dim elemsM() As Single = g.Transform.Elements
                Dim zoomM As Single = Math.Abs(elemsM(3)) * screenScale

                Dim cornersM() As PointF = {
                    New PointF(rVVisual.Left, rVVisual.Top),
                    New PointF(rVVisual.Right, rVVisual.Bottom)
                }
                Dim mxM As Matrix = g.Transform.Clone()
                mxM.TransformPoints(cornersM)
                mxM.Dispose()
                Dim rScrM As New RectangleF(
                    Math.Min(cornersM(0).X, cornersM(1).X),
                    Math.Min(cornersM(0).Y, cornersM(1).Y),
                    Math.Abs(cornersM(1).X - cornersM(0).X),
                    Math.Abs(cornersM(1).Y - cornersM(0).Y))

                Dim fsMsE As Single = Math.Max(4.0F, 24.0F * zoomM)
                Dim stME As System.Drawing.Drawing2D.GraphicsState = g.Save()
                Try
                    g.ResetTransform()
                    Using fntME As New Font("Consolas", fsMsE, FontStyle.Bold, GraphicsUnit.Point),
                          brME As New SolidBrush(Color.Black)
                        Dim szME As SizeF = g.MeasureString(txt, fntME)
                        g.DrawString(txt, fntME, brME,
                            rScrM.Right - szME.Width - 16.0F,
                            rScrM.Bottom - szME.Height - 14.0F)
                    End Using
                Finally
                    g.Restore(stME)
                End Try
            Else
                Using fnt As New Font("Consolas", Math.Max(4.0F, 24.0F * screenScale), FontStyle.Bold, GraphicsUnit.Point)
                    Dim sz As SizeF = g.MeasureString(txt, fnt)
                    Dim xTxt As Single = rVVisual.Right - sz.Width - 16.0F
                    Dim yTxt As Single = rVVisual.Bottom - sz.Height - 14.0F
                    Using brTxt As New SolidBrush(Color.Black)
                        g.DrawString(txt, fnt, brTxt, xTxt, yTxt)
                    End Using
                End Using
            End If

        End If

    End Sub
    '=========================================================
    ' Calcola OFFSET VETRO:
    ' offsetMM = A - (B + K)
    ' Salva in _offsetVetroMM
    ' + MsgBox prima di uscire (come richiesto)
    '=========================================================
    Private Shared Sub CalcolaOffsetVetroDaProfilo(profiloId As Integer, connStr As String)

        _offsetVetroMM = 0

        Dim found As Boolean = False
        Dim aVal As Integer = 0
        Dim bVal As Integer = 0
        Dim kVal As Integer = 0

        If profiloId <= 0 OrElse String.IsNullOrWhiteSpace(connStr) Then
            MessageBox.Show(
            "ProfiloId non valido o ConnStr mancante." & Environment.NewLine &
            "profiloId = " & profiloId & Environment.NewLine &
            "connStr = [" & If(connStr, "") & "]" & Environment.NewLine &
            "offsetVetroMM = " & _offsetVetroMM & " mm",
            "DEBUG OFFSET VETRO",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
            Exit Sub
        End If

        Try
            Using cn As New SQLiteConnection(connStr)
                cn.Open()

                Using cmd As New SQLiteCommand("
SELECT A, B, K
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                    cmd.Parameters.Add("@id", DbType.Int32).Value = profiloId

                    Using rd As SQLiteDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            found = True

                            If Not IsDBNull(rd("A")) Then aVal = CInt(Math.Round(Convert.ToDouble(rd("A"))))
                            If Not IsDBNull(rd("B")) Then bVal = CInt(Math.Round(Convert.ToDouble(rd("B"))))
                            If Not IsDBNull(rd("K")) Then kVal = CInt(Math.Round(Convert.ToDouble(rd("K"))))

                            Dim offset As Integer = aVal - (bVal + kVal)
                            If offset < 0 Then offset = 0

                            _offsetVetroMM = offset
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            found = False
            _offsetVetroMM = 0
        End Try



    End Sub

    '=========================================================
    ' Legge dal DB il TestoVetro per un VetroId
    '=========================================================
    Private Shared Function LeggiTestoVetroDaDb(vetroId As Integer, connStr As String) As String

        If vetroId <= 0 Then Return ""
        If String.IsNullOrWhiteSpace(connStr) Then Return ""

        Try
            Using cn As New SQLiteConnection(connStr)
                cn.Open()

                Using cmd As New SQLiteCommand("
SELECT IFNULL(TestoVetro,'') 
FROM Vetri
WHERE Id = @id
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", vetroId)

                    Dim o = cmd.ExecuteScalar()
                    If o Is Nothing OrElse o Is DBNull.Value Then Return ""
                    Return o.ToString().Trim()
                End Using
            End Using

        Catch
            Return ""
        End Try

    End Function

    '=========================================================
    ' FERMAVETRO (4 lati) dentro al rHost
    ' - qui lo facciamo "cartoon": 4 cornici sottili
    '=========================================================
    Private Shared Sub DrawFermavetro(g As Graphics, rHost As RectangleF, fill As JsonCellsContent.FillSpec)

        ' Se non hai ancora lo spessore nel JSON, metti un default.
        ' In futuro: fill.FermavetroId -> tabella -> spessore mm -> qui in px.
        Dim sp As Single = 6.0F

        Dim rInner As RectangleF = InflateRect(rHost, -10.0F)
        If rInner.Width <= sp * 2 OrElse rInner.Height <= sp * 2 Then Exit Sub

        Using pn As New Pen(Color.Black, 1.4F)
            ' lato alto
            g.DrawRectangle(pn, rInner.Left, rInner.Top, rInner.Width, sp)
            ' lato basso
            g.DrawRectangle(pn, rInner.Left, rInner.Bottom - sp, rInner.Width, sp)
            ' lato sinistra
            g.DrawRectangle(pn, rInner.Left, rInner.Top, sp, rInner.Height)
            ' lato destra
            g.DrawRectangle(pn, rInner.Right - sp, rInner.Top, sp, rInner.Height)
        End Using
    End Sub

    '=========================================================
    ' PANNELLO interno (quando FillKind = PANNELLO)
    '=========================================================
    Private Shared Sub DrawPannelloInterno(g As Graphics, rHost As RectangleF, fill As JsonCellsContent.FillSpec)
        Dim rP As RectangleF = InflateRect(rHost, -10.0F)
        If rP.Width <= 2 OrElse rP.Height <= 2 Then Exit Sub

        DrawPannelloSandwich(g, rP)
    End Sub

    '=========================================================
    ' PANNELLO "sandwich" (3 strati)
    '=========================================================
    Private Shared Sub DrawPannelloSandwich(g As Graphics, r As RectangleF)

        ' 1) pelle esterna
        Dim r1 As RectangleF = InflateRect(r, -1.5F)
        g.DrawRectangle(PnThin, r1.X, r1.Y, r1.Width, r1.Height)

        ' 2) core (ombra centrale)
        Dim rCore As RectangleF = InflateRect(r, -10.0F)
        If rCore.Width > 2 AndAlso rCore.Height > 2 Then
            g.FillRectangle(BrPanelCore, rCore)
            g.DrawRectangle(PnThin, rCore.X, rCore.Y, rCore.Width, rCore.Height)
        End If

        ' 3) dettaglio diagonale leggero (per far capire “coibentato”)
        Using pn As New Pen(Color.Black, 1.0F)
            g.DrawLine(pn, r.Left + 6, r.Top + 6, r.Right - 6, r.Bottom - 6)
        End Using
    End Sub

    '=========================================================
    ' CERNIERE (semplici): 3 blocchetti sul lato cerniere
    '=========================================================
    Private Shared Sub DrawCerniere(g As Graphics, rAnta As RectangleF, manoDestra As Boolean)

        Dim x As Single = If(manoDestra, rAnta.Right - 5.0F, rAnta.Left - 5.0F)
        Dim w As Single = 8.0F
        Dim h As Single = 14.0F

        Dim ys() As Single = {
            rAnta.Top + 18.0F,
            rAnta.Top + (rAnta.Height * 0.5F) - (h * 0.5F),
            rAnta.Bottom - 18.0F - h
        }

        Using pn As New Pen(Color.Black, 1.8F)
            For Each y In ys
                Dim rH As New RectangleF(If(manoDestra, x - w, x), y, w, h)
                g.DrawRectangle(pn, rH.X, rH.Y, rH.Width, rH.Height)
            Next
        End Using
    End Sub

    '=========================================================
    ' MANIGLIA (semplice) - lato opposto cerniere
    '=========================================================
    Private Shared Sub DrawManiglia(g As Graphics, rAnta As RectangleF, manoDestra As Boolean)

        ' Convenzione:
        ' - manoDestra=True => cerniere a destra, maniglia a sinistra
        Dim x As Single
        If manoDestra Then
            x = rAnta.Left + 14.0F
        Else
            x = rAnta.Right - 14.0F
        End If

        Dim y As Single = rAnta.Top + (rAnta.Height * 0.55F)
        Dim rH As New RectangleF(x - 3.0F, y - 12.0F, 6.0F, 24.0F)

        Using pn As New Pen(Color.Black, 2.0F)
            g.DrawRectangle(pn, rH.X, rH.Y, rH.Width, rH.Height)

            ' becco
            If manoDestra Then
                g.DrawLine(pn, rH.Left, y, rH.Left - 10.0F, y)
            Else
                g.DrawLine(pn, rH.Right, y, rH.Right + 10.0F, y)
            End If
        End Using
    End Sub

    '=========================================================
    ' SIMBOLO DK (cartoon semplice)
    '=========================================================
    Private Shared Sub DrawSimboloDK(g As Graphics, rAnta As RectangleF, manoDestra As Boolean)

        Dim cx As Single = rAnta.Left + (rAnta.Width / 2.0F)
        Dim cy As Single = rAnta.Top + (rAnta.Height / 2.0F)

        Using pn As New Pen(Color.Black, 1.5F)

            ' ribalta: triangolo alto
            Dim topY As Single = rAnta.Top + 14.0F
            g.DrawLine(pn, cx - 10.0F, topY, cx, topY - 10.0F)
            g.DrawLine(pn, cx, topY - 10.0F, cx + 10.0F, topY)
            g.DrawLine(pn, cx + 10.0F, topY, cx - 10.0F, topY)

            ' battente: diagonale verso lato maniglia (opposto alle cerniere)
            If manoDestra Then
                ' maniglia a sinistra
                g.DrawLine(pn, cx, cy, rAnta.Left + 18.0F, cy + 18.0F)
            Else
                g.DrawLine(pn, cx, cy, rAnta.Right - 18.0F, cy + 18.0F)
            End If
        End Using
    End Sub

    '=========================================================
    ' Utility: Inflate rect
    '=========================================================
    Private Shared Function InflateRect(r As RectangleF, delta As Single) As RectangleF
        Return New RectangleF(r.X + delta, r.Y + delta, r.Width - (delta * 2.0F), r.Height - (delta * 2.0F))
    End Function
    '=========================================================
    ' ✅ Disegna contenuti celle in SCREEN (px) - JSON V2
    ' - Celle ANTA: prepara AntaInput e lo salva in ctx.AnteInputs
    ' - Celle FISSO/PANNELLO: disegno diretto in SCREEN/px
    ' - Legge SOLO da CellsJsonV2
    '=========================================================
    Public Shared Sub DrawCellsContent_Screen(g As Graphics,
                  ctx As FrameGeometryContext,
                  modello As ModelloElemento,
                  view As FrameViewSettings,
                  mxWorldToScreen As Matrix,
                  Optional connStr As String = Nothing)

        If g Is Nothing OrElse ctx Is Nothing OrElse modello Is Nothing OrElse view Is Nothing Then Exit Sub
        If mxWorldToScreen Is Nothing Then Exit Sub

        '=====================================================
        ' RESET LISTA ANTE DA DISEGNARE NEL FRAME RENDERER
        '=====================================================
        If ctx.AnteInputs Is Nothing Then
            ctx.AnteInputs = New List(Of AntaInput)()
        Else
            ctx.AnteInputs.Clear()
        End If

        '=====================================================
        ' RESET HIT AREE INTERNE ANTA
        '=====================================================
        If ctx.AntaVetroHits Is Nothing Then
            ctx.AntaVetroHits = New List(Of FrameGeometryContext.AntaVetroHit)()
        Else
            ctx.AntaVetroHits.Clear()
        End If

        Dim celle = If(view.Vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)
        If celle Is Nothing OrElse celle.Count = 0 Then Exit Sub

        Dim json As String = If(modello.CellsJson, "")

        '=====================================================
        ' STAGING VETRI UNA SOLA VOLTA
        '=====================================================
        If ctx IsNot Nothing AndAlso Not ctx.VetriStagingDone Then

            If String.IsNullOrWhiteSpace(connStr) Then
                connStr = GetConnStringDb()
            End If

            Dim svc As New CutListStagingService(connStr)

            Dim userId As String = SessioneUtente.UserId.ToString()
            Dim elementoGuid As String = If(String.IsNullOrWhiteSpace(modello.ElementoId), "", modello.ElementoId)

            Dim origine As String = "CATALOGO"
            Try
                origine = modello.Origine.ToString()
            Catch
                origine = "CATALOGO"
            End Try

            Dim offerItemId As Integer? = Nothing
            Dim vistaInt As Integer = If(view.Vista = TipoVista.Esterna, 1, 0)

            svc.RebuildVetri(userId, elementoGuid, origine, offerItemId, vistaInt, ctx, modello)

            ctx.VetriStagingDone = True
        End If

        '=====================================================
        ' pxPerMm da Matrix
        '=====================================================
        Dim el() As Single = mxWorldToScreen.Elements
        Dim pxPerMm As Single = CSng(Math.Sqrt(el(0) * el(0) + el(1) * el(1)))
        If pxPerMm <= 0.0001F Then pxPerMm = 0.0001F

        '=====================================================
        ' PROFILO LEFT provvisorio per offset vetro
        '=====================================================
        Dim profiloLeftId As Integer = 0
        Try
            profiloLeftId = modello.LeftProfiloId
        Catch
            profiloLeftId = 0
        End Try

        If String.IsNullOrWhiteSpace(connStr) Then
            connStr = GetConnStringDb()
        End If

        For i As Integer = 0 To celle.Count - 1

            Dim c = celle(i)
            If c Is Nothing Then Continue For

            '--------------------------------------------
            ' 1) Rect cella in WORLD (mm)
            '--------------------------------------------
            Dim rW As RectangleF = c.Rect
            If rW.Width <= 0 OrElse rW.Height <= 0 Then Continue For

            '--------------------------------------------
            ' 2) Leggo CellItem V2 dal JSON
            '--------------------------------------------
            Dim itV2 As TS_SOFTWARE.CellsJsonV2.CellItem =
            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(json, i)

            If itV2 Is Nothing Then Continue For
            If Not itV2.Enabled Then Continue For
            If itV2.Schema Is Nothing Then Continue For
            If itV2.Schema.Modules Is Nothing OrElse itV2.Schema.Modules.Count = 0 Then Continue For

            '--------------------------------------------
            ' 3) WORLD -> SCREEN (px)
            '--------------------------------------------
            Dim rPx As RectangleF = WorldRectToScreenRect(rW, mxWorldToScreen)
            If rPx.Width <= 2 OrElse rPx.Height <= 2 Then Continue For

            If rPx.Width < 0 Then
                rPx.X += rPx.Width
                rPx.Width = Math.Abs(rPx.Width)
            End If

            If rPx.Height < 0 Then
                rPx.Y += rPx.Height
                rPx.Height = Math.Abs(rPx.Height)
            End If

            '--------------------------------------------
            ' 4) Inset di sicurezza SCREEN
            '--------------------------------------------
            Const inset As Single = 2.0F
            Dim rInside As RectangleF = RectangleF.Inflate(rPx, -inset, -inset)
            If rInside.Width <= 1 OrElse rInside.Height <= 1 Then Continue For

            Dim st As GraphicsState = g.Save()

            Try
                g.SetClip(rInside)

                '=================================================
                ' MODULI V2
                ' - ogni modulo = 1 anta / 1 fisso / 1 pannello
                '=================================================
                Dim modsCount As Integer = itV2.Schema.Modules.Count
                If modsCount <= 0 Then Continue For

                Dim ratios As New List(Of Single)

                For Each mV2 As TS_SOFTWARE.CellsJsonV2.CellModule In itV2.Schema.Modules
                    If mV2 Is Nothing Then Continue For

                    Dim rr As Single = 1.0F
                    If mV2.Split IsNot Nothing AndAlso mV2.Split.Ratio > 0 Then
                        rr = CSng(mV2.Split.Ratio)
                    End If
                    ratios.Add(rr)
                Next

                If ratios.Count = 0 Then
                    ratios.Add(1.0F)
                End If

                '=================================================
                ' LAYOUT MODULI
                ' - usa direttamente la cella corrente rW
                '=================================================
                Dim mods = SchemaModuliLayoutEngine.BuildLayout(rW, ratios)

                For m As Integer = 0 To mods.Count - 1

                    If m >= itV2.Schema.Modules.Count Then Exit For

                    Dim modV2 As TS_SOFTWARE.CellsJsonV2.CellModule = itV2.Schema.Modules(m)
                    If modV2 Is Nothing Then Continue For
                    If Not modV2.Enabled Then Continue For

                    Dim rModuloW As RectangleF = mods(m).Rect
                    If rModuloW.Width <= 1 OrElse rModuloW.Height <= 1 Then Continue For

                    Select Case modV2.Role

                '=================================================
                ' ANTA
                '=================================================
                        Case CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA)

                            Dim ai As New AntaInput()
                            ai.CellIndex = i
                            ai.FrameCtx = ctx

                            '-------------------------------------------------
                            ' CONNESSIONE DB
                            '-------------------------------------------------
                            ai.ConnStr = connStr

                            '-------------------------------------------------
                            ' HOST / VISTA
                            ' - l'anta deve usare SEMPRE il modulo interno
                            '-------------------------------------------------
                            Dim rModuloHostW As RectangleF = rModuloW

                            If ctx.CelleInterno IsNot Nothing Then
                                If i >= 0 AndAlso i < ctx.CelleInterno.Count Then
                                    If ctx.CelleInterno(i) IsNot Nothing Then
                                        If ctx.CelleInterno(i).Rect.Width > 0 AndAlso ctx.CelleInterno(i).Rect.Height > 0 Then

                                            Dim modsInt = SchemaModuliLayoutEngine.BuildLayout(ctx.CelleInterno(i).Rect, ratios)

                                            If modsInt IsNot Nothing Then
                                                If m >= 0 AndAlso m < modsInt.Count Then
                                                    rModuloHostW = modsInt(m).Rect
                                                End If
                                            End If

                                        End If
                                    End If
                                End If
                            End If

                            ai.RectHostWorld = rModuloHostW
                            ai.Vista = view.Vista

                            '-------------------------------------------------
                            ' PRESENZA TELAIO
                            '-------------------------------------------------
                            ai.TelaioLeftPresente = (modello.LeftProfiloId > 0)
                            ai.TelaioRightPresente = (modello.RightProfiloId > 0)
                            ai.TelaioTopPresente = (modello.TopProfiloId > 0)
                            ai.TelaioBottomPresente = (modello.BottomProfiloId > 0)

                            '-------------------------------------------------
                            ' PROFILO ANTA da modulo V2
                            ' fallback = modello.AntaProfiloId
                            '-------------------------------------------------
                            ai.ProfiloAntaId = modello.AntaProfiloId

                            If modV2.Profiles IsNot Nothing AndAlso
       modV2.Profiles.Anta IsNot Nothing AndAlso
       modV2.Profiles.Anta.ProfiloId > 0 Then

                                ai.ProfiloAntaId = modV2.Profiles.Anta.ProfiloId
                            End If

                            '-------------------------------------------------
                            ' HARDWARE (MANIGLIA)
                            '-------------------------------------------------
                            If modV2.Hardware IsNot Nothing Then
                                ai.HandleId = modV2.Hardware.HandleId
                                ai.HandleColorId = modV2.Hardware.HandleColorId
                                ai.HandleHeightMM = modV2.Hardware.HandleHeightMM

                                ai.FerramentaMarchioId = modV2.Hardware.FerramentaMarchioId
                                ai.FerramentaModelloId = modV2.Hardware.FerramentaModelloId
                                ai.SchemaFerramentaId = modV2.Hardware.SchemaFerramentaId
                            End If
                            ai.HandlePassante = False

                            If ai.HandleId > 0 Then
                                Dim repoMan As New ManiglieRepository(connStr)
                                Dim manInfo = repoMan.GetManigliaById(ai.HandleId)
                                If manInfo IsNot Nothing Then
                                    ai.HandlePassante = manInfo.Passante
                                End If
                            End If

                            '-------------------------------------------------
                            ' TIPO TELAIO ANTA
                            '-------------------------------------------------
                            ai.FrameTypeAnta = CType(modello.FormaTypeAnta, AntaFrameType)

                            '-------------------------------------------------
                            ' COLORI ANTA
                            '-------------------------------------------------
                            ai.FillAnta = If(view.Vista = TipoVista.Interna,
                     view.Colori.FillInterno,
                     view.Colori.FillEsterno)

                            If view.Vista = TipoVista.Interna Then
                                ai.BorderAnta = ControlPaint.DarkDark(ai.FillAnta)
                            Else
                                ai.BorderAnta = view.Colori.BorderEsterno
                            End If

                            '-----------------------------------------
                            ' MISURE PROFILO ANTA DAL DB
                            '-----------------------------------------
                            Dim spInt As Integer = 0
                            Dim spEst As Integer = 0
                            Dim sormontoI As Integer = 0
                            Dim rientroJ As Integer = 0
                            Dim kAnta As Integer = 0

                            If ai.ProfiloAntaId > 0 Then
                                Dim repo As New ProfiliRepository(connStr)
                                Dim mis = repo.GetMisure(ai.ProfiloAntaId)

                                If mis IsNot Nothing Then
                                    spInt = mis.SpessoreInternoMM
                                    spEst = mis.SpessoreEsternoMM
                                    sormontoI = mis.I
                                    rientroJ = mis.J
                                    kAnta = mis.K
                                End If
                            End If

                            ai.SpessoreInternoAntaMM = spInt
                            ai.SpessoreEsternoAntaMM = spEst
                            ai.SormontoAntaMM = sormontoI
                            ai.RientroAntaMM = rientroJ
                            ai.KAntaMM = kAnta

                            '-----------------------------------------
                            ' INFO MODULO
                            '-----------------------------------------
                            ai.AntaCountInCell = modsCount
                            ai.AntaIndexInCell = m
                            ai.IsMainSash = modV2.IsPrimary
                            ai.InnerCells = modV2.InnerCells

                            ai.HasHandle = modV2.IsPrimary AndAlso ai.HandleId > 0

                            '-----------------------------------------
                            ' APERTURA / MANO
                            '-----------------------------------------
                            If modV2.Opening IsNot Nothing AndAlso modV2.Opening.ManoDestra Then
                                ai.HingeSide = AntaHingeSide.Right
                            Else
                                ai.HingeSide = AntaHingeSide.Left
                            End If

                            If modV2.Opening IsNot Nothing Then
                                Select Case modV2.Opening.Type
                                    Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.BATTENTE)
                                        ai.OpeningType = AntaOpeningType.Battente
                                    Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.DK)
                                        ai.OpeningType = AntaOpeningType.DK
                                    Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.VASISTAS)
                                        ai.OpeningType = AntaOpeningType.Vasistas
                                    Case CInt(TS_SOFTWARE.CellsJsonV2.OpeningTypeV2.SCORREVOLE)
                                        ai.OpeningType = AntaOpeningType.Scorrevole
                                    Case Else
                                        ai.OpeningType = AntaOpeningType.Battente
                                End Select
                            Else
                                ai.OpeningType = AntaOpeningType.Battente
                            End If

                            '-----------------------------------------
                            ' Lati telaio reali per ante affiancate
                            '-----------------------------------------
                            If modsCount = 2 Then
                                If m = 0 Then
                                    ai.TelaioRightPresente = False
                                ElseIf m = 1 Then
                                    ai.TelaioLeftPresente = False
                                End If
                            End If

                            '-----------------------------------------
                            ' SCAMBIO BATTUTA
                            '-----------------------------------------
                            ai.HasScambioBattuta = False
                            ai.ProfiloScambioBattutaId = 0
                            ai.SpessoreInternoScambioMM = 0
                            ai.SpessoreEsternoScambioMM = 0
                            ai.SpazioScambioMM = 0

                            If modV2.Features IsNot Nothing Then
                                ai.HasScambioBattuta = modV2.Features.HasScambioBattuta
                            End If

                            If modV2.Profiles IsNot Nothing AndAlso
       modV2.Profiles.ScambioBattuta IsNot Nothing AndAlso
       modV2.Profiles.ScambioBattuta.Enabled AndAlso
       modV2.Profiles.ScambioBattuta.ProfiloId > 0 Then

                                ai.ProfiloScambioBattutaId = modV2.Profiles.ScambioBattuta.ProfiloId

                                Dim repoSc As New ProfiliRepository(connStr)
                                Dim misSc = repoSc.GetMisure(ai.ProfiloScambioBattutaId)

                                If misSc IsNot Nothing Then
                                    ai.SpessoreInternoScambioMM = misSc.SpessoreInternoMM
                                    ai.SpessoreEsternoScambioMM = misSc.SpessoreEsternoMM
                                    ai.SpazioScambioMM = misSc.I
                                End If
                            End If

                            '=====================================================
                            ' HIT AREA DEL RETTANGOLO ROSSO ANTA
                            '=====================================================
                            Dim rModuloPx As RectangleF = WorldRectToScreenRect(rModuloHostW, mxWorldToScreen)
                            If rModuloPx.Width > 2 AndAlso rModuloPx.Height > 2 Then

                                Dim rHit As RectangleF = InflateRect(rModuloPx, -3.0F)

                                If ctx.AntaInnerHits Is Nothing Then
                                    ctx.AntaInnerHits = New List(Of FrameGeometryContext.AntaInnerHit)()
                                End If

                                ctx.AntaInnerHits.Add(New FrameGeometryContext.AntaInnerHit With {
            .CellIndex = i,
            .ModuleIndex = m,
            .InnerCellIndex = 0,
            .RectScreen = rHit
        })
                            End If

                            ctx.AnteInputs.Add(ai)

                    '=================================================
                    ' FISSO
                    '=================================================
                        Case CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.FISSO)

                            Dim rModuloPx As RectangleF = WorldRectToScreenRect(rModuloW, mxWorldToScreen)
                            If rModuloPx.Width <= 2 OrElse rModuloPx.Height <= 2 Then Continue For

                            Dim r As RectangleF = InflateRect(rModuloPx, -3.0F)
                            g.DrawRectangle(PnMain, r.X, r.Y, r.Width, r.Height)

                            If modV2.Fill IsNot Nothing Then
                                Select Case modV2.Fill.Kind
                                    Case CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO)

                                        Dim fillOld As New TS_SOFTWARE.CellsJson.JsonCellsContent.FillSpec()
                                        fillOld.Kind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.VETRO
                                        fillOld.VetroId = modV2.Fill.VetroId
                                        fillOld.FermavetroId = modV2.Fill.FermavetroId
                                        fillOld.GuarnizioneId = modV2.Fill.GuarnizioneId
                                        fillOld.PannelloId = modV2.Fill.PannelloId
                                        fillOld.SpessorePannelloMM = modV2.Fill.SpessorePannelloMM

                                        ' Misure reali: usa SEMPRE CelleInterno (come fa l'anta)
                                        Dim rModuloIntW As RectangleF = rModuloW
                                        If ctx.CelleInterno IsNot Nothing AndAlso
                                           i >= 0 AndAlso i < ctx.CelleInterno.Count AndAlso
                                           ctx.CelleInterno(i) IsNot Nothing AndAlso
                                           ctx.CelleInterno(i).Rect.Width > 0 Then
                                            Dim modsIntF = SchemaModuliLayoutEngine.BuildLayout(ctx.CelleInterno(i).Rect, ratios)
                                            If modsIntF IsNot Nothing AndAlso m < modsIntF.Count Then
                                                rModuloIntW = modsIntF(m).Rect
                                            End If
                                        End If

                                        ' Host vetro: sempre da rModuloIntW (misura interna comanda)
                                        Dim rIntPx As RectangleF = WorldRectToScreenRect(rModuloIntW, mxWorldToScreen)
                                        Dim rVetroHost As RectangleF = If(rIntPx.Width > 2 AndAlso rIntPx.Height > 2, InflateRect(rIntPx, -3.0F), r)

                                        ' Disegna vetro fisso con DrawVetro (testo, colore, misure identici a prima)
                                        DrawVetro(g, rVetroHost, fillOld,
                                            insetPx:=10.0F,
                                            profiloLeftId:=profiloLeftId,
                                            pxPerMm:=pxPerMm,
                                            connStr:=connStr,
                                            cellWMm:=CInt(Math.Round(rModuloIntW.Width)),
                                            cellHMm:=CInt(Math.Round(rModuloIntW.Height)),
                                            ctx:=ctx,
                                            cellIndex:=i,
                                            vista:=view.Vista)

                                        ' Fermavetro V2: parte da rVetroHost, cPx = rebate + colonna_A
                                        ' cosi copre zona rebate + si sovrappone al bordo vetro
                                        If fillOld.FermavetroId > 0 Then
                                            Dim offMmFv As Integer = Math.Max(0, _offsetVetroMM)
                                            Dim insetFvPx As Single = 10.0F
                                            If offMmFv > 0 AndAlso pxPerMm > 0.0001F Then
                                                insetFvPx = CSng(offMmFv) * pxPerMm
                                            End If
                                            If insetFvPx <= 0.1F Then insetFvPx = 10.0F

                                            Dim profColor As Color = If(view.Vista = TipoVista.Esterna,
                                                                        view.Colori.FillEsterno,
                                                                        view.Colori.FillInterno)
                                            FermavetroEngine.Draw(g, New FermavetroEngine.FermavetroInput() With {
                                                .RectVetro = rVetroHost,
                                                .FermavetroId = fillOld.FermavetroId,
                                                .ConnStr = connStr,
                                                .ScaleMmToPx = pxPerMm,
                                                .FrameType = AntaFrameType.Anta45TuttiLati,
                                                .IsVistaEsterna = (view.Vista = TipoVista.Esterna),
                                                .ProfileFillColor = profColor,
                                                .IsHover = (ctx IsNot Nothing AndAlso ctx.HoverFermavetroIndex = i),
                                                .HoverLato = If(ctx IsNot Nothing AndAlso ctx.HoverFermavetroIndex = i, ctx.HoverFermavetroLato, 0),
                                                .RebateDepthPx = insetFvPx
                                            })
                                        Else
                                            DrawFermavetro(g, r, fillOld)
                                        End If

                                    Case CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.PANNELLO_CIECO)

                                        Dim fillOld As New TS_SOFTWARE.CellsJson.JsonCellsContent.FillSpec()
                                        fillOld.Kind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.PANNELLO_CIECO
                                        fillOld.PannelloId = modV2.Fill.PannelloId
                                        fillOld.FermavetroId = modV2.Fill.FermavetroId
                                        fillOld.GuarnizioneId = modV2.Fill.GuarnizioneId
                                        fillOld.SpessorePannelloMM = modV2.Fill.SpessorePannelloMM

                                        DrawPannelloInterno(g, r, fillOld)
                                        DrawFermavetro(g, r, fillOld)
                                End Select
                            End If

                    '=================================================
                    ' PANNELLO
                    '=================================================
                        Case CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.PANNELLO)

                            Dim rModuloPx As RectangleF = WorldRectToScreenRect(rModuloW, mxWorldToScreen)
                            If rModuloPx.Width <= 2 OrElse rModuloPx.Height <= 2 Then Continue For

                            Dim r As RectangleF = InflateRect(rModuloPx, -3.0F)
                            g.DrawRectangle(PnMain, r.X, r.Y, r.Width, r.Height)
                            DrawPannelloSandwich(g, r)

                            If modV2.Fill IsNot Nothing Then
                                Dim fillOld As New TS_SOFTWARE.CellsJson.JsonCellsContent.FillSpec()
                                fillOld.Kind = TS_SOFTWARE.CellsJson.JsonCellsContent.FillKind.PANNELLO_CIECO
                                fillOld.PannelloId = modV2.Fill.PannelloId
                                fillOld.FermavetroId = modV2.Fill.FermavetroId
                                fillOld.GuarnizioneId = modV2.Fill.GuarnizioneId
                                fillOld.SpessorePannelloMM = modV2.Fill.SpessorePannelloMM

                                DrawFermavetro(g, r, fillOld)
                            End If

                    End Select

                Next

            Finally
                g.Restore(st)
            End Try

        Next

    End Sub
    '=========================================================
    ' Helper: RectangleF WORLD -> RectangleF SCREEN
    ' (usa TransformPoints sulla Matrix)
    '=========================================================
    Private Shared Function WorldRectToScreenRect(rW As RectangleF, mx As Matrix) As RectangleF

        If rW.Width <= 0 OrElse rW.Height <= 0 Then Return RectangleF.Empty

        Dim pts() As PointF = {
            New PointF(rW.Left, rW.Top),
            New PointF(rW.Right, rW.Bottom)
        }

        mx.TransformPoints(pts)

        Dim x1 As Single = Math.Min(pts(0).X, pts(1).X)
        Dim y1 As Single = Math.Min(pts(0).Y, pts(1).Y)
        Dim x2 As Single = Math.Max(pts(0).X, pts(1).X)
        Dim y2 As Single = Math.Max(pts(0).Y, pts(1).Y)

        Return New RectangleF(x1, y1, x2 - x1, y2 - y1)

    End Function
    '=========================================================
    ' Legge dal DB ColoreRalId per un VetroId
    '=========================================================
    Private Shared Function LeggiColoreRalIdDaDb(vetroId As Integer, connStr As String) As Integer
        If vetroId <= 0 Then Return 0
        If String.IsNullOrWhiteSpace(connStr) Then Return 0

        Try
            Using cn As New SQLiteConnection(connStr)
                cn.Open()
                Using cmd As New SQLiteCommand("
SELECT IFNULL(ColoreRalId,0)
FROM Vetri
WHERE Id=@id
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", vetroId)

                    Dim o = cmd.ExecuteScalar()
                    If o Is Nothing OrElse o Is DBNull.Value Then Return 0

                    Dim v As Integer = 0
                    Integer.TryParse(o.ToString(), v)
                    Return v
                End Using
            End Using
        Catch
            Return 0
        End Try
    End Function

    '=========================================================
    ' Legge da ColoriRal il colore HEX (tipo: #RRGGBB o RRGGBB)
    '=========================================================
    Private Shared Function LeggiHexRalDaDb(ralId As Integer, connStr As String) As String
        If ralId <= 0 Then Return ""
        If String.IsNullOrWhiteSpace(connStr) Then Return ""

        Try
            Using cn As New SQLiteConnection(connStr)
                cn.Open()
                Using cmd As New SQLiteCommand("
SELECT IFNULL(Hex,'')
FROM ColoriRal
WHERE Id=@id AND IsAttivo=1
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", ralId)

                    Dim o = cmd.ExecuteScalar()
                    If o Is Nothing OrElse o Is DBNull.Value Then Return ""
                    Return o.ToString().Trim()
                End Using
            End Using
        Catch
            Return ""
        End Try
    End Function

    '=========================================================
    ' Converte HEX -> Color
    ' Accetta "#RRGGBB" oppure "RRGGBB"
    '=========================================================
    Private Shared Function ColorFromHex(hex As String, alpha As Integer) As Color
        If String.IsNullOrWhiteSpace(hex) Then Return Color.Empty

        Dim h As String = hex.Trim()
        If h.StartsWith("#") Then h = h.Substring(1)
        If h.Length <> 6 Then Return Color.Empty

        Try
            Dim r As Integer = Convert.ToInt32(h.Substring(0, 2), 16)
            Dim g As Integer = Convert.ToInt32(h.Substring(2, 2), 16)
            Dim b As Integer = Convert.ToInt32(h.Substring(4, 2), 16)
            If alpha < 0 Then alpha = 0
            If alpha > 255 Then alpha = 255
            Return Color.FromArgb(alpha, r, g, b)
        Catch
            Return Color.Empty
        End Try
    End Function

End Class