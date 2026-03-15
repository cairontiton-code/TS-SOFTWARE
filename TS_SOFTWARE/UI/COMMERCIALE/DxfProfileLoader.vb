Option Strict On

Imports System.IO
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports netDxf
Imports netDxf.Entities
Imports netDxf.Entities.HatchBoundaryPath

' Carica e disegna un profilo DXF partendo dal "codice manuale"
Public Class DxfProfileLoader

    Private _doc As DxfDocument = Nothing
    Private _renderEntities As List(Of EntityObject) = Nothing

    Private _minX As Double
    Private _minY As Double
    Private _maxX As Double
    Private _maxY As Double
    Private _hasBounds As Boolean = False

    Public ReadOnly Property HasBounds As Boolean
        Get
            Return _hasBounds
        End Get
    End Property

    Public ReadOnly Property RenderEntities As List(Of EntityObject)
        Get
            Return _renderEntities
        End Get
    End Property

    Public ReadOnly Property MinX As Double
        Get
            Return _minX
        End Get
    End Property

    Public ReadOnly Property MinY As Double
        Get
            Return _minY
        End Get
    End Property

    Public ReadOnly Property MaxX As Double
        Get
            Return _maxX
        End Get
    End Property

    Public ReadOnly Property MaxY As Double
        Get
            Return _maxY
        End Get
    End Property

    ' Pulisce tutto
    Public Sub Clear()
        _doc = Nothing
        _renderEntities = Nothing
        _hasBounds = False
    End Sub

    ' Carica da "codice manuale" usando la tua regola cartelle:
    ' AppConfig.LeggiPercorsoArchivi()\DXF\<codice>.dxf
    Public Function LoadFromCodiceManuale(codiceManuale As String) As Boolean
        Clear()

        Dim codice As String = If(codiceManuale, "").Trim()
        If String.IsNullOrWhiteSpace(codice) Then Return False

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Return False

        Dim cartellaDxf As String = Path.Combine(baseArchivi, "DXF")
        If Not Directory.Exists(cartellaDxf) Then Return False

        Dim fileDxf As String = Path.Combine(cartellaDxf, codice & ".dxf")
        If Not File.Exists(fileDxf) Then Return False

        Try
            _doc = DxfDocument.Load(fileDxf)

            ' 1) Lista render “reale” (INSERT esplosi) -> usa la tua funzione
            _renderEntities = EstraiEntitaPerRender(_doc)

            ' 2) Bounds SOLO sulla lista render -> usa la tua funzione
            _minX = Double.PositiveInfinity
            _minY = Double.PositiveInfinity
            _maxX = Double.NegativeInfinity
            _maxY = Double.NegativeInfinity

            CalcolaBoundsDaLista(_renderEntities, _minX, _minY, _maxX, _maxY)

            _hasBounds =
                (_renderEntities IsNot Nothing AndAlso _renderEntities.Count > 0 AndAlso
                 Not Double.IsInfinity(_minX) AndAlso Not Double.IsInfinity(_minY) AndAlso
                 _maxX > _minX AndAlso _maxY > _minY)

            Return _hasBounds

        Catch
            Clear()
            Return False
        End Try
    End Function

    ' Disegna nel PictureBox (scalando per stare dentro)
    Public Sub Draw(g As Graphics, targetRect As Rectangle, Optional paddingPx As Integer = 15)
        If g Is Nothing Then Return

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        If Not _hasBounds OrElse _renderEntities Is Nothing Then Return

        Dim content As Rectangle = Rectangle.Inflate(targetRect, -paddingPx, -paddingPx)
        If content.Width <= 5 OrElse content.Height <= 5 Then Return

        Dim wWorld As Double = (_maxX - _minX)
        Dim hWorld As Double = (_maxY - _minY)
        If wWorld <= 0 OrElse hWorld <= 0 Then Return

        Dim scaleX As Double = content.Width / wWorld
        Dim scaleY As Double = content.Height / hWorld
        Dim s As Double = Math.Min(scaleX, scaleY)

        ' centro del mondo -> centro area
        Dim cxWorld As Double = (_minX + _maxX) / 2.0
        Dim cyWorld As Double = (_minY + _maxY) / 2.0
        Dim cxScr As Double = content.Left + content.Width / 2.0
        Dim cyScr As Double = content.Top + content.Height / 2.0

        Dim st = g.Save()
        Try
            ' Trasformazione:
            ' 1) porta centro schermo
            g.TranslateTransform(CSng(cxScr), CSng(cyScr))
            ' 2) scala (Y invertita per DXF->GDI)
            g.ScaleTransform(CSng(s), CSng(-s))
            ' 3) porta centro mondo
            g.TranslateTransform(CSng(-cxWorld), CSng(-cyWorld))

            ' Disegno entità (qui sotto è volutamente "base": LINE, LWPOLYLINE, CIRCLE, ARC)
            Using pen As New Pen(Color.Black, 0F)
                For Each ent In _renderEntities
                    If ent Is Nothing Then Continue For

                    If TypeOf ent Is Line Then
                        Dim ln = DirectCast(ent, Line)
                        g.DrawLine(pen, CSng(ln.StartPoint.X), CSng(ln.StartPoint.Y), CSng(ln.EndPoint.X), CSng(ln.EndPoint.Y))
                    ElseIf TypeOf ent Is LwPolyline Then
                        Dim pl = DirectCast(ent, LwPolyline)
                        If pl.Vertexes IsNot Nothing AndAlso pl.Vertexes.Count >= 2 Then
                            Dim pts(pl.Vertexes.Count - 1) As PointF
                            For i As Integer = 0 To pl.Vertexes.Count - 1
                                pts(i) = New PointF(CSng(pl.Vertexes(i).Position.X), CSng(pl.Vertexes(i).Position.Y))
                            Next
                            If pl.IsClosed Then
                                g.DrawPolygon(pen, pts)
                            Else
                                g.DrawLines(pen, pts)
                            End If
                        End If

                    ElseIf TypeOf ent Is Circle Then
                        Dim c = DirectCast(ent, Circle)
                        Dim r As Single = CSng(c.Radius)
                        g.DrawEllipse(pen, CSng(c.Center.X - r), CSng(c.Center.Y - r), r * 2.0F, r * 2.0F)

                    ElseIf TypeOf ent Is Arc Then
                        Dim a = DirectCast(ent, Arc)
                        Dim r As Single = CSng(a.Radius)
                        Dim x As Single = CSng(a.Center.X - r)
                        Dim y As Single = CSng(a.Center.Y - r)
                        Dim d As Single = r * 2.0F
                        ' netDxf angoli in gradi; GDI usa gradi, sweep in senso orario con Y invertita -> il ScaleTransform(-Y) gestisce già
                        Dim startAngle As Single = CSng(a.StartAngle)
                        Dim sweep As Single = CSng(a.EndAngle - a.StartAngle)
                        g.DrawArc(pen, x, y, d, d, startAngle, sweep)
                    End If
                Next
            End Using
        Finally
            g.Restore(st)
        End Try
    End Sub

End Class
