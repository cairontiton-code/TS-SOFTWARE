Imports System.Data.SQLite
Imports System.Drawing
Imports System.Drawing.Drawing2D

'=============================================================================
' FermavetroEngine
' Disegna il profilo fermavetro intorno al vetro.
'
' Logica:
'   - Posizione : intorno a rVetro (rect vetro già calcolato in px world)
'   - Spessore  : colonna A del profilo fermavetro in mm, convertita in px
'   - Taglio    : segue il padre -> 45° (mitra) oppure 90° (battuta)
'   - HoverLato : 0=None, 1=Top, 2=Right, 3=Bottom, 4=Left
'=============================================================================

Public Class FermavetroEngine

    Public Const LATO_NONE As Integer = 0
    Public Const LATO_TOP As Integer = 1
    Public Const LATO_RIGHT As Integer = 2
    Public Const LATO_BOTTOM As Integer = 3
    Public Const LATO_LEFT As Integer = 4

    '=========================================================================
    ' INPUT
    '=========================================================================
    Public Class FermavetroInput

        ''' <summary>Rettangolo vetro in pixel (world coordinates).</summary>
        Public Property RectVetro As RectangleF

        ''' <summary>ID profilo fermavetro (ProfiliTecnici.id). 0 = nessuno.</summary>
        Public Property FermavetroId As Integer = 0

        ''' <summary>Connessione DB.</summary>
        Public Property ConnStr As String = ""

        ''' <summary>Scala mm->px già applicata (usata per convertire misure mm in px).</summary>
        Public Property ScaleMmToPx As Single = 1.0F

        ''' <summary>Tipo taglio padre (anta o telaio) -> determina angolo smusso.</summary>
        Public Property FrameType As AntaFrameType = AntaFrameType.Anta45TuttiLati

        ''' <summary>True = vista esterna (fermavetro sul lato esterno del vetro).</summary>
        Public Property IsVistaEsterna As Boolean = False

        ''' <summary>Colore di riempimento del profilo padre (telaio/anta). Empty = usa grigio default.</summary>
        Public Property ProfileFillColor As Color = Color.Empty

        ''' <summary>True = mouse sopra (hover highlight).</summary>
        Public Property IsHover As Boolean = False

        ''' <summary>Lato hover: 0=None, 1=Top, 2=Right, 3=Bottom, 4=Left.</summary>
        Public Property HoverLato As Integer = 0

        ''' <summary>Profondità rebate in px: distanza dalla faccia interna profilo al bordo vetro.
        ''' Se > 0 il fermavetro parte dal bordo profilo e copre rebate + colonna A.</summary>
        Public Property RebateDepthPx As Single = 0

    End Class

    '=========================================================================
    ' DISEGNA FERMAVETRO
    '=========================================================================
    Public Shared Sub Draw(g As Graphics, input As FermavetroInput)

        If g Is Nothing OrElse input Is Nothing Then Return
        If input.FermavetroId <= 0 Then Return
        If input.RectVetro.Width <= 2 OrElse input.RectVetro.Height <= 2 Then Return

        Dim cMm As Single = LeggiSpessoreC(input.FermavetroId, input.ConnStr)
        If cMm <= 0 Then cMm = 8.0F

        Dim cPx As Single
        If input.ScaleMmToPx > 0.001F Then
            cPx = cMm * input.ScaleMmToPx
        Else
            cPx = Math.Min(input.RectVetro.Width, input.RectVetro.Height) * 0.08F
        End If
        Dim maxC As Single = Math.Min(input.RectVetro.Width, input.RectVetro.Height) * 0.2F
        cPx = Math.Max(3.0F, Math.Min(cPx, maxC))

        If input.RebateDepthPx > 0.1F Then
            cPx = input.RebateDepthPx + cPx
        End If
        maxC = Math.Min(input.RectVetro.Width, input.RectVetro.Height) * 0.5F
        cPx = Math.Max(3.0F, Math.Min(cPx, maxC))

        Dim r As RectangleF = input.RectVetro

        Dim baseColor As Color = If(input.ProfileFillColor.IsEmpty OrElse input.ProfileFillColor.A = 0,
                                    Color.Gainsboro,
                                    input.ProfileFillColor)
        Dim normalFill As Color = ControlPaint.Light(baseColor, 0.15F)
        Dim normalBorder As Color = ControlPaint.Dark(baseColor, 0.25F)
        Dim hoverFill As Color = Color.FromArgb(220, 255, 140, 0)
        Dim hoverBorder As Color = Color.FromArgb(255, 200, 80, 0)

        Dim is45 As Boolean = (input.FrameType = AntaFrameType.Anta45TuttiLati)

        If is45 Then
            DisegnaMitra45(g, r, cPx, normalFill, normalBorder, hoverFill, hoverBorder,
                           If(input.IsHover, input.HoverLato, LATO_NONE))
        Else
            DisegnaBattuta90(g, r, cPx, normalFill, normalBorder, hoverFill, hoverBorder,
                             If(input.IsHover, input.HoverLato, LATO_NONE))
        End If

    End Sub

    '-------------------------------------------------------------------------
    ' TAGLIO 45° - MITRA
    '-------------------------------------------------------------------------
    Private Shared Sub DisegnaMitra45(g As Graphics, r As RectangleF, c As Single,
                                      normalFill As Color, normalBorder As Color,
                                      hoverFill As Color, hoverBorder As Color,
                                      hoverLato As Integer)

        ' TOP
        DrawSide45(g, New PointF() {
            New PointF(r.Left, r.Top),
            New PointF(r.Right, r.Top),
            New PointF(r.Right - c, r.Top + c),
            New PointF(r.Left + c, r.Top + c)
        }, LATO_TOP, hoverLato, normalFill, normalBorder, hoverFill, hoverBorder)

        ' BOTTOM
        DrawSide45(g, New PointF() {
            New PointF(r.Left + c, r.Bottom - c),
            New PointF(r.Right - c, r.Bottom - c),
            New PointF(r.Right, r.Bottom),
            New PointF(r.Left, r.Bottom)
        }, LATO_BOTTOM, hoverLato, normalFill, normalBorder, hoverFill, hoverBorder)

        ' LEFT
        DrawSide45(g, New PointF() {
            New PointF(r.Left, r.Top),
            New PointF(r.Left + c, r.Top + c),
            New PointF(r.Left + c, r.Bottom - c),
            New PointF(r.Left, r.Bottom)
        }, LATO_LEFT, hoverLato, normalFill, normalBorder, hoverFill, hoverBorder)

        ' RIGHT
        DrawSide45(g, New PointF() {
            New PointF(r.Right - c, r.Top + c),
            New PointF(r.Right, r.Top),
            New PointF(r.Right, r.Bottom),
            New PointF(r.Right - c, r.Bottom - c)
        }, LATO_RIGHT, hoverLato, normalFill, normalBorder, hoverFill, hoverBorder)

    End Sub

    Private Shared Sub DrawSide45(g As Graphics, pts As PointF(),
                                  lato As Integer, hoverLato As Integer,
                                  normalFill As Color, normalBorder As Color,
                                  hoverFill As Color, hoverBorder As Color)
        Dim isHov As Boolean = (hoverLato <> LATO_NONE AndAlso lato = hoverLato)
        Dim fill As Color = If(isHov, hoverFill, normalFill)
        Dim border As Color = If(isHov, hoverBorder, normalBorder)
        Using path As New GraphicsPath()
            path.AddPolygon(pts)
            Using br As New SolidBrush(fill)
                g.FillPath(br, path)
            End Using
            Using pn As New Pen(border, If(isHov, 1.2F, 0.8F))
                g.DrawPath(pn, path)
            End Using
        End Using
    End Sub

    '-------------------------------------------------------------------------
    ' TAGLIO 90° - BATTUTA RETTA
    '-------------------------------------------------------------------------
    Private Shared Sub DisegnaBattuta90(g As Graphics, r As RectangleF, c As Single,
                                        normalFill As Color, normalBorder As Color,
                                        hoverFill As Color, hoverBorder As Color,
                                        hoverLato As Integer)

        Dim sides() As (lato As Integer, rect As RectangleF) = {
            (LATO_LEFT, New RectangleF(r.Left, r.Top, c, r.Height)),
            (LATO_RIGHT, New RectangleF(r.Right - c, r.Top, c, r.Height)),
            (LATO_TOP, New RectangleF(r.Left + c, r.Top, r.Width - 2 * c, c)),
            (LATO_BOTTOM, New RectangleF(r.Left + c, r.Bottom - c, r.Width - 2 * c, c))
        }

        For Each s In sides
            If s.rect.Width <= 0 OrElse s.rect.Height <= 0 Then Continue For
            Dim isHov As Boolean = (hoverLato <> LATO_NONE AndAlso s.lato = hoverLato)
            Dim fill As Color = If(isHov, hoverFill, normalFill)
            Dim border As Color = If(isHov, hoverBorder, normalBorder)
            Using br As New SolidBrush(fill)
                g.FillRectangle(br, s.rect)
            End Using
            Using pn As New Pen(border, If(isHov, 1.2F, 0.8F))
                g.DrawRectangle(pn, s.rect.X, s.rect.Y, s.rect.Width, s.rect.Height)
            End Using
        Next

    End Sub

    '=========================================================================
    ' LEGGI SPESSORE COLONNA A dal DB
    '=========================================================================
    Private Shared Function LeggiSpessoreC(fermavetroId As Integer, connStr As String) As Single

        If fermavetroId <= 0 OrElse String.IsNullOrEmpty(connStr) Then Return 0

        Try
            Using cn As New SQLiteConnection(connStr)
                cn.Open()
                Using cmd As New SQLiteCommand(
                    "SELECT COALESCE(A, 0) FROM ProfiliTecnici_Misure WHERE profilo_id=@pid LIMIT 1;", cn)
                    cmd.Parameters.AddWithValue("@pid", fermavetroId)
                    Dim obj = cmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                        Dim v As Single = 0
                        Single.TryParse(obj.ToString(),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, v)
                        Return v
                    End If
                End Using
            End Using
        Catch
        End Try

        Return 0
    End Function

End Class
