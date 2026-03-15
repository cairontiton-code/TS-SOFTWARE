Imports netDxf
Imports netDxf.Entities
Imports netDxf.Entities.HatchBoundaryPath
Imports System.Drawing.Drawing2D

Public Class FrmDxfSemplice

    Private dxfDoc As DxfDocument = Nothing

    Private Sub btnApriDxf_Click(sender As Object, e As EventArgs) Handles btnApriDxf.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "DXF (*.dxf)|*.dxf"
            ofd.Title = "Seleziona un file DXF (AutoCAD 2007 va bene)"
            If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub

            Try
                dxfDoc = DxfDocument.Load(ofd.FileName)

                ' Commento: diagnostica rapida per capire cosa contiene il DXF
                Dim info As String =
                    $"Lines: {dxfDoc.Entities.Lines.Count}  " &
                    $"Circles: {dxfDoc.Entities.Circles.Count}  " &
                    $"Arcs: {dxfDoc.Entities.Arcs.Count}  " &
                    $"Polylines: {dxfDoc.Entities.Polylines.Count}  " &
                    $"Inserts: {dxfDoc.Entities.Inserts.Count}"
                Me.Text = "FrmDxfSemplice - " & info

                picDxf.Invalidate()
            Catch ex As Exception
                MessageBox.Show("Errore caricando il DXF: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub picDxf_Paint(sender As Object, e As PaintEventArgs) Handles picDxf.Paint
        e.Graphics.Clear(Color.White)

        If dxfDoc Is Nothing Then
            Using f As New Font("Segoe UI", 12, FontStyle.Italic)
                e.Graphics.DrawString("Apri un DXF con il pulsante sopra.", f, Brushes.Gray, 10, 10)
            End Using
            Exit Sub
        End If

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' === 1) Bounding box (Lines + Circles + Arcs + Polylines) ===
        Dim minX As Double = Double.MaxValue, minY As Double = Double.MaxValue
        Dim maxX As Double = Double.MinValue, maxY As Double = Double.MinValue

        ' Lines
        For Each ln As Line In dxfDoc.Entities.Lines
            minX = Math.Min(minX, Math.Min(ln.StartPoint.X, ln.EndPoint.X))
            minY = Math.Min(minY, Math.Min(ln.StartPoint.Y, ln.EndPoint.Y))
            maxX = Math.Max(maxX, Math.Max(ln.StartPoint.X, ln.EndPoint.X))
            maxY = Math.Max(maxY, Math.Max(ln.StartPoint.Y, ln.EndPoint.Y))
        Next

        ' Circles
        For Each c As Circle In dxfDoc.Entities.Circles
            minX = Math.Min(minX, c.Center.X - c.Radius)
            minY = Math.Min(minY, c.Center.Y - c.Radius)
            maxX = Math.Max(maxX, c.Center.X + c.Radius)
            maxY = Math.Max(maxY, c.Center.Y + c.Radius)
        Next

        ' Arcs (bounding semplice: box del cerchio completo)
        For Each a As Arc In dxfDoc.Entities.Arcs
            minX = Math.Min(minX, a.Center.X - a.Radius)
            minY = Math.Min(minY, a.Center.Y - a.Radius)
            maxX = Math.Max(maxX, a.Center.X + a.Radius)
            maxY = Math.Max(maxY, a.Center.Y + a.Radius)
        Next

        ' Polylines: nella tua versione i vertici sono Vector3 => v.X / v.Y
        For Each pl As Polyline In dxfDoc.Entities.Polylines
            For Each v As netDxf.Vector3 In pl.Vertexes
                minX = Math.Min(minX, v.X) : minY = Math.Min(minY, v.Y)
                maxX = Math.Max(maxX, v.X) : maxY = Math.Max(maxY, v.Y)
            Next
        Next

        If minX = Double.MaxValue Then
            Using f As New Font("Segoe UI", 10, FontStyle.Italic)
                e.Graphics.DrawString("DXF caricato, ma nessuna entità gestita trovata." &
                                      vbCrLf &
                                      "Se in titolo vedi Inserts > 0, il disegno è dentro BLOCCO (INSERT).",
                                      f, Brushes.Gray, 10, 10)
            End Using
            Exit Sub
        End If

        ' === 2) Scala e centratura ===
        Dim w As Double = Math.Max(1, maxX - minX)
        Dim h As Double = Math.Max(1, maxY - minY)

        Dim margin As Integer = 20
        Dim scaleX As Single = CSng((picDxf.Width - margin * 2) / w)
        Dim scaleY As Single = CSng((picDxf.Height - margin * 2) / h)
        Dim scale As Single = Math.Min(scaleX, scaleY)

        e.Graphics.TranslateTransform(picDxf.Width / 2.0F, picDxf.Height / 2.0F)
        e.Graphics.ScaleTransform(scale, -scale)

        Dim centerX As Single = CSng((minX + maxX) / 2.0)
        Dim centerY As Single = CSng((minY + maxY) / 2.0)
        e.Graphics.TranslateTransform(-centerX, -centerY)

        ' === 3) Disegno entità ===
        Using pen As New Pen(Color.Black, 0)

            ' Lines
            For Each ln As Line In dxfDoc.Entities.Lines
                e.Graphics.DrawLine(pen,
                    CSng(ln.StartPoint.X), CSng(ln.StartPoint.Y),
                    CSng(ln.EndPoint.X), CSng(ln.EndPoint.Y))
            Next

            ' Circles
            For Each c As Circle In dxfDoc.Entities.Circles
                Dim r As Single = CSng(c.Radius)
                Dim x As Single = CSng(c.Center.X - r)
                Dim y As Single = CSng(c.Center.Y - r)
                e.Graphics.DrawEllipse(pen, x, y, r * 2, r * 2)
            Next

            ' Arcs
            For Each a As Arc In dxfDoc.Entities.Arcs
                Dim r As Single = CSng(a.Radius)
                Dim x As Single = CSng(a.Center.X - r)
                Dim y As Single = CSng(a.Center.Y - r)

                Dim startAngle As Single = CSng(-a.StartAngle)
                Dim sweep As Single = CSng(-(a.EndAngle - a.StartAngle))

                e.Graphics.DrawArc(pen, x, y, r * 2, r * 2, startAngle, sweep)
            Next

            ' Polylines: VERTICI Vector3 => v.X / v.Y (NON v.Position)
            For Each pl As Polyline In dxfDoc.Entities.Polylines
                If pl.Vertexes.Count < 2 Then Continue For

                Dim pts As New List(Of PointF)
                For Each v As netDxf.Vector3 In pl.Vertexes
                    pts.Add(New PointF(CSng(v.X), CSng(v.Y)))
                Next

                If pl.IsClosed Then pts.Add(pts(0))

                For i As Integer = 0 To pts.Count - 2
                    e.Graphics.DrawLine(pen, pts(i), pts(i + 1))
                Next
            Next

        End Using
    End Sub

End Class
