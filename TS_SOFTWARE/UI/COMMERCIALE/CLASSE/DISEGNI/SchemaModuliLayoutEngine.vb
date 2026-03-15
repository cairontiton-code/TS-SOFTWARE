'=========================================================
' SchemaModuliLayoutEngine
'---------------------------------------------------------
' SCOPO:
' Divide un rettangolo cella in più moduli usando ratio.
'
' NON disegna nulla.
' Restituisce solo i rettangoli dei moduli.
'=========================================================
Public Class SchemaModuliLayoutEngine

    Public Class ModuloLayout
        Public Property Rect As RectangleF
        Public Property Index As Integer
    End Class

    '=====================================================
    ' Divide la cella in N moduli
    '=====================================================
    Public Shared Function BuildLayout(cellRect As RectangleF,
                                       ratios As List(Of Single)) _
                                       As List(Of ModuloLayout)

        Dim result As New List(Of ModuloLayout)

        If ratios Is Nothing OrElse ratios.Count = 0 Then
            Return result
        End If

        Dim totalRatio As Single = ratios.Sum()

        If totalRatio <= 0 Then
            Return result
        End If

        Dim x As Single = cellRect.Left

        For i As Integer = 0 To ratios.Count - 1

            Dim ratio As Single = ratios(i)

            Dim w As Single = cellRect.Width * (ratio / totalRatio)

            ' ultimo modulo prende il resto
            If i = ratios.Count - 1 Then
                w = cellRect.Right - x
            End If

            Dim r As New RectangleF(x, cellRect.Top, w, cellRect.Height)

            result.Add(New ModuloLayout With {
                .Rect = r,
                .Index = i
            })

            x += w

        Next

        Return result

    End Function

End Class