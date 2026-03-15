Option Strict On

Imports netDxf
Imports netDxf.Entities
Imports netDxf.Blocks
Imports System.Drawing.Drawing2D
Imports System.IO

Public Class FrmTestDxfZero

    Private topDoc As DxfDocument
    Private accDoc As DxfDocument

    Private topBlock As Block
    Private accBlock As Block

    ' "Insert virtuali" (anche se nel DXF non esiste INSERT, lo creiamo noi per disegnare come blocco)
    Private topIns As Insert
    Private accIns As Insert

    Private Sub FrmTestDxfZero_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim pathTop As String = "C:\Users\cairo\Desktop\SynologyDrive\SOFTWARE\DATI_TS\DXF\160X07.dxf"
            Dim pathAcc As String = "C:\Users\cairo\Desktop\SynologyDrive\SOFTWARE\DATI_TS\DXF\160X41.dxf"

            topDoc = CaricaDoc(pathTop)
            accDoc = CaricaDoc(pathAcc)

            ' Ricavo BLOCCO + INSERT (o creo Insert virtuale in 0,0)
            topBlock = TrovaBloccoPrincipale(topDoc, topIns)
            accBlock = TrovaBloccoPrincipale(accDoc, accIns)

            ' === PROVA: stesso ZERO POINT ===
            ' metto entrambi gli insert in (0,0) così devono sovrapporsi se i blocchi sono coerenti
            topIns.Position = New netDxf.Vector3(0, 0, 0)
            topIns.Rotation = 0

            accIns.Position = New netDxf.Vector3(0, -43, 0) ' X +20, Y +43
            accIns.Rotation = 0

            pic.Invalidate()

        Catch ex As Exception
            MessageBox.Show("Errore in Load:" & Environment.NewLine & ex.ToString(),
                            "FrmTestDxfZero", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function CaricaDoc(path As String) As DxfDocument
        If Not File.Exists(path) Then Throw New FileNotFoundException("File DXF non trovato: " & path)
        Return DxfDocument.Load(path)
    End Function

    ' Trova:
    ' - se c'è un INSERT nel ModelSpace: uso quello (quindi blocco + posizione + rotazione ecc.)
    ' - altrimenti: prendo un blocco "normale" e creo un INSERT virtuale in (0,0)
    Private Function TrovaBloccoPrincipale(doc As DxfDocument, ByRef insOut As Insert) As Block
        ' 1) Provo con INSERT reale
        For Each ent As EntityObject In doc.Entities.All
            If TypeOf ent Is Insert Then
                Dim ins As Insert = DirectCast(ent, Insert)
                Dim blk As Block = doc.Blocks(ins.Block.Name)
                If blk IsNot Nothing Then
                    insOut = ins
                    Return blk
                End If
            End If
        Next

        ' 2) Fallback: primo blocco non speciale
        For Each blk As Block In doc.Blocks
            If blk IsNot Nothing AndAlso
               Not blk.Name.StartsWith("*"c) AndAlso
               blk.Name.ToUpperInvariant() <> "$MODEL_SPACE" AndAlso
               blk.Name.ToUpperInvariant() <> "$PAPER_SPACE" Then

                insOut = New Insert(blk)
                insOut.Position = New netDxf.Vector3(0, 0, 0)
                insOut.Rotation = 0
                Return blk
            End If
        Next

        Throw New Exception("Nessun blocco valido trovato nel DXF.")
    End Function

    Private Sub pic_Paint(sender As Object, e As PaintEventArgs) Handles pic.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(Color.White)

        If topBlock Is Nothing OrElse accBlock Is Nothing Then Exit Sub

        ' 1) Calcolo bounds COMBINATI (TOP + ACC) già "inseriti" (quindi con trasformazioni)
        Dim minX As Double, minY As Double, maxX As Double, maxY As Double
        CalcolaBoundsInsert(topBlock, topIns, minX, minY, maxX, maxY)

        Dim minX2 As Double, minY2 As Double, maxX2 As Double, maxY2 As Double
        CalcolaBoundsInsert(accBlock, accIns, minX2, minY2, maxX2, maxY2)

        minX = Math.Min(minX, minX2) : minY = Math.Min(minY, minY2)
        maxX = Math.Max(maxX, maxX2) : maxY = Math.Max(maxY, maxY2)

        Dim wMm As Single = CSng(maxX - minX)
        Dim hMm As Single = CSng(maxY - minY)
        If wMm <= 0 OrElse hMm <= 0 Then Exit Sub

        ' 2) Scala + centratura
        Dim marginPx As Single = 40.0F
        Dim sx As Single = (pic.Width - marginPx) / wMm
        Dim sy As Single = (pic.Height - marginPx) / hMm
        Dim scale As Single = Math.Min(sx, sy)
        If scale <= 0 Then Exit Sub

        Dim cx As Single = pic.Width / 2.0F
        Dim cy As Single = pic.Height / 2.0F

        Dim centerX As Single = CSng((minX + maxX) / 2.0)
        Dim centerY As Single = CSng((minY + maxY) / 2.0)

        Dim ox As Single = cx - (centerX * scale)
        Dim oy As Single = cy + (centerY * scale)

        ' Croce in (0,0) del mondo (per prova)
        Using p0 As New Pen(Color.Red, 2)
            Dim zx As Single = ox + 0 * scale
            Dim zy As Single = oy - 0 * scale
            e.Graphics.DrawLine(p0, zx - 10, zy, zx + 10, zy)
            e.Graphics.DrawLine(p0, zx, zy - 10, zx, zy + 10)
        End Using

        ' 3) Disegno BLOCCO TOP e BLOCCO ACC (come blocchi)
        DisegnaInsert(e.Graphics, topBlock, topIns, scale, ox, oy, Pens.Black)
        DisegnaInsert(e.Graphics, accBlock, accIns, scale, ox, oy, Pens.Blue)
    End Sub

    ' ======= BLOCCO: bounds con trasformazioni insert (origin+position+rotation+scale) =======
    Private Sub CalcolaBoundsInsert(blk As Block, ins As Insert,
                                   ByRef minX As Double, ByRef minY As Double,
                                   ByRef maxX As Double, ByRef maxY As Double)

        minX = Double.MaxValue : minY = Double.MaxValue
        maxX = Double.MinValue : maxY = Double.MinValue

        For Each ent As EntityObject In blk.Entities
            If TypeOf ent Is Line Then
                Dim l = DirectCast(ent, Line)
                Dim p1 = TrasformaPuntoBlocco(l.StartPoint.X, l.StartPoint.Y, blk.Origin, ins)
                Dim p2 = TrasformaPuntoBlocco(l.EndPoint.X, l.EndPoint.Y, blk.Origin, ins)
                Aggiorna(minX, minY, maxX, maxY, p1.X, p1.Y)
                Aggiorna(minX, minY, maxX, maxY, p2.X, p2.Y)

            ElseIf TypeOf ent Is Polyline2D Then
                Dim pl = DirectCast(ent, Polyline2D)
                For Each v In pl.Vertexes
                    Dim p = TrasformaPuntoBlocco(v.Position.X, v.Position.Y, blk.Origin, ins)
                    Aggiorna(minX, minY, maxX, maxY, p.X, p.Y)
                Next
            End If
        Next

        If minX = Double.MaxValue Then
            minX = 0 : minY = 0 : maxX = 0 : maxY = 0
        End If
    End Sub

    Private Sub Aggiorna(ByRef minX As Double, ByRef minY As Double, ByRef maxX As Double, ByRef maxY As Double, x As Double, y As Double)
        If x < minX Then minX = x
        If y < minY Then minY = y
        If x > maxX Then maxX = x
        If y > maxY Then maxY = y
    End Sub

    ' Trasformo punto entità in coordinate "mondo" applicando:
    ' - sottrazione Origin del blocco
    ' - scala (Insert.Scale)
    ' - rotazione (Insert.Rotation)
    ' - traslazione (Insert.Position)
    Private Function TrasformaPuntoBlocco(x As Double, y As Double, blkOrigin As netDxf.Vector3, ins As Insert) As netDxf.Vector3
        Dim lx As Double = x - blkOrigin.X
        Dim ly As Double = y - blkOrigin.Y

        ' scala insert
        Dim sx As Double = If(ins.Scale.X = 0, 1, ins.Scale.X)
        Dim sy As Double = If(ins.Scale.Y = 0, 1, ins.Scale.Y)
        lx *= sx
        ly *= sy

        ' rotazione (gradi)
        Dim ang As Double = ins.Rotation * Math.PI / 180.0
        Dim cosA As Double = Math.Cos(ang)
        Dim sinA As Double = Math.Sin(ang)

        Dim rx As Double = lx * cosA - ly * sinA
        Dim ry As Double = lx * sinA + ly * cosA

        ' traslazione insert
        Dim wx As Double = rx + ins.Position.X
        Dim wy As Double = ry + ins.Position.Y

        Return New netDxf.Vector3(wx, wy, 0)
    End Function

    ' ======= BLOCCO: disegno come blocco (Linee + Polilinee + Cerchi + Archi) =======
    Private Sub DisegnaInsert(
        g As Graphics,
        blk As Block,
        ins As Insert,
        scale As Single,
        ox As Single,
        oy As Single,
        p As Pen)

        For Each ent As EntityObject In blk.Entities

            ' ---------- LINE ----------
            If TypeOf ent Is Line Then
                Dim l = DirectCast(ent, Line)

                Dim p1 = TrasformaPuntoBlocco(l.StartPoint.X, l.StartPoint.Y, blk.Origin, ins)
                Dim p2 = TrasformaPuntoBlocco(l.EndPoint.X, l.EndPoint.Y, blk.Origin, ins)

                g.DrawLine(p,
                    ox + CSng(p1.X * scale),
                    oy - CSng(p1.Y * scale),
                    ox + CSng(p2.X * scale),
                    oy - CSng(p2.Y * scale))

                ' ---------- POLYLINE ----------
            ElseIf TypeOf ent Is Polyline2D Then
                Dim pl = DirectCast(ent, Polyline2D)

                If pl.Vertexes.Count >= 2 Then
                    For i As Integer = 0 To pl.Vertexes.Count - 2
                        Dim a = TrasformaPuntoBlocco(pl.Vertexes(i).Position.X, pl.Vertexes(i).Position.Y, blk.Origin, ins)
                        Dim b = TrasformaPuntoBlocco(pl.Vertexes(i + 1).Position.X, pl.Vertexes(i + 1).Position.Y, blk.Origin, ins)

                        g.DrawLine(p,
                            ox + CSng(a.X * scale), oy - CSng(a.Y * scale),
                            ox + CSng(b.X * scale), oy - CSng(b.Y * scale))
                    Next

                    If pl.IsClosed AndAlso pl.Vertexes.Count > 2 Then
                        Dim a = TrasformaPuntoBlocco(pl.Vertexes(pl.Vertexes.Count - 1).Position.X,
                                                     pl.Vertexes(pl.Vertexes.Count - 1).Position.Y, blk.Origin, ins)
                        Dim b = TrasformaPuntoBlocco(pl.Vertexes(0).Position.X,
                                                     pl.Vertexes(0).Position.Y, blk.Origin, ins)

                        g.DrawLine(p,
                            ox + CSng(a.X * scale), oy - CSng(a.Y * scale),
                            ox + CSng(b.X * scale), oy - CSng(b.Y * scale))
                    End If
                End If

                ' ---------- CIRCLE ----------
            ElseIf TypeOf ent Is Circle Then
                Dim c = DirectCast(ent, Circle)

                Dim cc = TrasformaPuntoBlocco(c.Center.X, c.Center.Y, blk.Origin, ins)

                ' Se l'Insert ha scale diverse, il cerchio diventa un'ELLISSE
                Dim sx As Double = If(ins.Scale.X = 0, 1, ins.Scale.X)
                Dim sy As Double = If(ins.Scale.Y = 0, 1, ins.Scale.Y)

                Dim rx As Double = c.Radius * Math.Abs(sx)
                Dim ry As Double = c.Radius * Math.Abs(sy)

                Dim left As Single = ox + CSng((cc.X - rx) * scale)
                Dim top As Single = oy - CSng((cc.Y + ry) * scale)
                Dim w As Single = CSng((2.0 * rx) * scale)
                Dim h As Single = CSng((2.0 * ry) * scale)

                g.DrawEllipse(p, left, top, w, h)


                ' ---------- ARC ----------
            ElseIf TypeOf ent Is Arc Then
                Dim a = DirectCast(ent, Arc)

                Dim ca = TrasformaPuntoBlocco(a.Center.X, a.Center.Y, blk.Origin, ins)

                ' raggio con scala (uso X; se vuoi anche Y, dimmelo e lo facciamo ellittico)
                Dim sx As Double = If(ins.Scale.X = 0, 1, ins.Scale.X)
                Dim r As Double = a.Radius * Math.Abs(sx)

                Dim left As Single = ox + CSng((ca.X - r) * scale)
                Dim top As Single = oy - CSng((ca.Y + r) * scale)
                Dim diam As Single = CSng(2 * r * scale)

                ' --- NORMALIZZA gli angoli ---
                ' netDxf: StartAngle / EndAngle in gradi (CCW da +X)
                ' Se End < Start, l'arco attraversa 0° → aggiungo 360
                Dim startCAD As Double = a.StartAngle
                Dim endCAD As Double = a.EndAngle

                Dim delta As Double = endCAD - startCAD
                If delta <= 0 Then delta += 360.0
                If Math.Abs(delta) < 0.000001 Then delta = 360.0

                ' Schermo: Y verso il basso (noi già lo invertiamo nei punti) → cambio il segno
                Dim startGDI As Single = CSng(-startCAD)
                Dim sweepGDI As Single = CSng(-delta)

                g.DrawArc(p, left, top, diam, diam, startGDI, sweepGDI)
            End If


        Next
    End Sub

    Private Sub pic_Click(sender As Object, e As EventArgs) Handles pic.Click

    End Sub
End Class
