Option Strict On

Imports System.Drawing

'=========================================================
' FILE: FrameSegmentsCalculator.vb
' POSIZIONE: DISEGNI\FrameSegmentsCalculator.vb
'---------------------------------------------------------
' SCOPO:
' - SOLO matematica (WORLD/mm)
' - Dato un RectangleF (RectTelaioNominale) calcola i 4 segmenti:
'   Top / Right / Bottom / Left
' - Nessun Graphics, nessun DXF, nessun DB
'=========================================================

'=========================================================
' Segmento 2D (WORLD/mm)
'=========================================================
Public Structure Segment2D
    Public ReadOnly A As PointF
    Public ReadOnly B As PointF

    Public Sub New(p1 As PointF, p2 As PointF)
        A = p1
        B = p2
    End Sub

    Public ReadOnly Property Dx As Single
        Get
            Return B.X - A.X
        End Get
    End Property

    Public ReadOnly Property Dy As Single
        Get
            Return B.Y - A.Y
        End Get
    End Property

    Public ReadOnly Property Length As Single
        Get
            Return CSng(Math.Sqrt((Dx * Dx) + (Dy * Dy)))
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return $"({A.X},{A.Y}) -> ({B.X},{B.Y})"
    End Function
End Structure

'=========================================================
' Calcolatore segmenti del telaio (WORLD/mm)
'=========================================================
Public NotInheritable Class FrameSegmentsCalculator

    Private Sub New()
        ' Utility statica: niente istanze
    End Sub

    '=========================================================
    ' Ritorna il segmento di un lato sul rettangolo dato
    '=========================================================
    Public Shared Function GetSide(rectNominale As RectangleF, lato As LatoTelaio) As Segment2D

        ' Protezione: se rettangolo vuoto, ritorno segmento nullo
        If rectNominale.Width <= 0 OrElse rectNominale.Height <= 0 Then
            Return New Segment2D(New PointF(0, 0), New PointF(0, 0))
        End If

        Dim x1 As Single = rectNominale.Left
        Dim x2 As Single = rectNominale.Right
        Dim y1 As Single = rectNominale.Top
        Dim y2 As Single = rectNominale.Bottom

        Select Case lato

            Case LatoTelaio.Top
                ' Top: da sinistra a destra
                Return New Segment2D(New PointF(x1, y1), New PointF(x2, y1))

            Case LatoTelaio.Right
                ' Right: dall'alto al basso
                Return New Segment2D(New PointF(x2, y1), New PointF(x2, y2))

            Case LatoTelaio.Bottom
                ' Bottom: da sinistra a destra
                Return New Segment2D(New PointF(x1, y2), New PointF(x2, y2))

            Case LatoTelaio.Left
                ' Left: dall'alto al basso
                Return New Segment2D(New PointF(x1, y1), New PointF(x1, y2))

            Case Else
                Return New Segment2D(New PointF(0, 0), New PointF(0, 0))

        End Select

    End Function

    '=========================================================
    ' Ritorna TUTTI i segmenti (Top/Right/Bottom/Left)
    '=========================================================
    Public Shared Function GetAllSides(rectNominale As RectangleF) As Dictionary(Of LatoTelaio, Segment2D)

        Dim d As New Dictionary(Of LatoTelaio, Segment2D) From {
            {LatoTelaio.Top, GetSide(rectNominale, LatoTelaio.Top)},
            {LatoTelaio.Right, GetSide(rectNominale, LatoTelaio.Right)},
            {LatoTelaio.Bottom, GetSide(rectNominale, LatoTelaio.Bottom)},
            {LatoTelaio.Left, GetSide(rectNominale, LatoTelaio.Left)}
        }

        Return d
    End Function

End Class
