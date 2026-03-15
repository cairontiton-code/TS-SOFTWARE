Option Strict On

Imports System.Drawing
Imports System.Drawing.Drawing2D

'=========================================================
' CLASSE: ManigliaEngine
'---------------------------------------------------------
' SCOPO:
' - disegnare la maniglia sull'anta
' - leggere il disegno dal database
' - scalare correttamente il modello
'=========================================================
Public Class ManigliaEngine

    Private ReadOnly _repo As ManiglieRepository

    Public Sub New(repo As ManiglieRepository)
        _repo = repo
    End Sub


    '=========================================================
    ' DISEGNA MANIGLIA
    '=========================================================
    Public Sub DisegnaManiglia(
        g As Graphics,
        rectAnta As RectangleF,
        hingeSide As AntaHingeSide,
        vista As TipoVista,
        handleId As Integer,
        handleColorId As Integer,
        handleHeightMM As Integer,
        handleOffsetMM As Integer,
        isHover As Boolean,
        ctx As FrameGeometryContext,
        cellIndex As Integer,
        moduleIndex As Integer)

        If g Is Nothing Then Exit Sub
        If handleId <= 0 Then Exit Sub

        Dim maniglia = _repo.GetManigliaById(handleId)
        If maniglia Is Nothing Then Exit Sub

        '-----------------------------------------------------
        ' Colori
        '-----------------------------------------------------
        Dim fillColor As Color = Color.Silver
        Dim borderColor As Color = Color.DimGray

        If handleColorId > 0 Then
            Dim colore = _repo.GetColoreById(handleColorId)
            If colore IsNot Nothing Then
                If Not String.IsNullOrWhiteSpace(colore.FillColor) Then
                    fillColor = ColorTranslator.FromHtml(colore.FillColor)
                End If

                If Not String.IsNullOrWhiteSpace(colore.BorderColor) Then
                    borderColor = ColorTranslator.FromHtml(colore.BorderColor)
                End If
            End If
        End If

        If isHover Then
            fillColor = Color.Orange
            borderColor = Color.DarkOrange
        End If

        '-----------------------------------------------------
        ' Disegno maniglia dal database
        '-----------------------------------------------------
        Dim parti = _repo.GetPartiDisegno(maniglia.DisegnoId)
        If parti Is Nothing OrElse parti.Count = 0 Then Exit Sub

        '-----------------------------------------------------
        ' Dimensioni base modello maniglia
        '-----------------------------------------------------
        Dim baseWidth As Single = 20.0F
        Dim baseHeight As Single = 120.0F

        Dim altezzaManigliaPx As Single = rectAnta.Height * 0.25F
        Dim scale As Single = altezzaManigliaPx / baseHeight

        ' larghezza reale disegno
        Dim drawingWidth As Single = baseWidth * scale

        '-----------------------------------------------------
        ' POSIZIONE ORIZZONTALE
        ' handleOffsetMM = quota cava ferramenta verso interno
        ' questa quota rappresenta l'ASSE maniglia
        '-----------------------------------------------------
        If handleOffsetMM <= 0 Then handleOffsetMM = 15

        Dim asseX As Single

        If hingeSide = AntaHingeSide.Left Then
            ' maniglia lato destro
            asseX = rectAnta.Right - handleOffsetMM
        Else
            ' maniglia lato sinistro
            asseX = rectAnta.Left + handleOffsetMM
        End If

        ' centro disegno sulla quota tecnica
        Dim posX As Single = asseX - (drawingWidth / 2.0F)

        '-----------------------------------------------------
        ' POSIZIONE VERTICALE
        '-----------------------------------------------------
        Dim posY As Single

        If handleHeightMM > 0 Then
            posY = rectAnta.Bottom - handleHeightMM
        Else
            posY = rectAnta.Top + (rectAnta.Height / 2.0F)
        End If

        '-----------------------------------------------------
        ' HIT RECT MANIGLIA
        '-----------------------------------------------------
        If ctx IsNot Nothing Then

            Dim rHandleScreen As New RectangleF(
                posX,
                posY,
                drawingWidth,
                altezzaManigliaPx
            )

            ctx.HandleHits.Add(New FrameGeometryContext.HandleHit With {
                .CellIndex = cellIndex,
                .ModuleIndex = moduleIndex,
                .RectScreen = rHandleScreen
            })

        End If

        '-----------------------------------------------------
        ' DISEGNO MANIGLIA
        '-----------------------------------------------------
        Using br As New SolidBrush(fillColor),
              pn As New Pen(borderColor, 1.5F)

            For Each parte In parti

                Dim x As Single = posX + (parte.X * scale)
                Dim y As Single = posY + (parte.Y * scale)
                Dim w As Single = parte.Width * scale
                Dim h As Single = parte.Height * scale

                Select Case parte.Tipo.ToLower()

                    Case "rect"
                        Dim r As New RectangleF(x, y, w, h)
                        If parte.FillMode Then g.FillRectangle(br, r)
                        If parte.BorderMode Then g.DrawRectangle(pn, r.X, r.Y, r.Width, r.Height)

                    Case "roundrect"

                        Using path As New GraphicsPath()

                            Dim radius As Single = parte.Radius * scale

                            path.AddArc(x, y, radius, radius, 180, 90)
                            path.AddArc(x + w - radius, y, radius, radius, 270, 90)
                            path.AddArc(x + w - radius, y + h - radius, radius, radius, 0, 90)
                            path.AddArc(x, y + h - radius, radius, radius, 90, 90)

                            path.CloseFigure()

                            If parte.FillMode Then g.FillPath(br, path)
                            If parte.BorderMode Then g.DrawPath(pn, path)

                        End Using

                    Case "ellipse"

                        Dim r As New RectangleF(x, y, w, h)

                        If parte.FillMode Then g.FillEllipse(br, r)
                        If parte.BorderMode Then g.DrawEllipse(pn, r)

                    Case "line"

                        Dim x2 As Single = posX + (parte.X2 * scale)
                        Dim y2 As Single = posY + (parte.Y2 * scale)

                        pn.Width = Math.Max(1.0F, parte.Thickness * scale)
                        g.DrawLine(pn, x, y, x2, y2)

                        pn.Width = 1.5F

                End Select

            Next

            '-----------------------------------------------------
            ' TESTO MISURA MANIGLIA
            '-----------------------------------------------------
            Dim testoMisura As String =
                handleHeightMM.ToString() &
                " / " &
                handleOffsetMM.ToString()

            Using fnt As New Font("Arial", 22.0F, FontStyle.Bold),
                  brTxt As New SolidBrush(Color.Red),
                  brBg As New SolidBrush(Color.FromArgb(240, Color.White)),
                  pnBg As New Pen(Color.DarkRed, 1.5F)

                Dim sz As SizeF = g.MeasureString(testoMisura, fnt)

                Dim textX As Single = posX + 30
                Dim textY As Single = posY - (sz.Height / 2.0F)

                Dim rBg As New RectangleF(
                    textX - 6,
                    textY - 4,
                    sz.Width + 12,
                    sz.Height + 8)

                g.FillRectangle(brBg, rBg)
                g.DrawRectangle(pnBg, rBg.X, rBg.Y, rBg.Width, rBg.Height)

                g.DrawString(testoMisura, fnt, brTxt, textX, textY)

            End Using

        End Using

    End Sub



End Class