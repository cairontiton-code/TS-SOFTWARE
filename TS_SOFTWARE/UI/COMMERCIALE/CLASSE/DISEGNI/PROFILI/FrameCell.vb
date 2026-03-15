Option Strict On

Imports System.Drawing
Imports System.Drawing.Drawing2D

Namespace TS_SOFTWARE   ' <-- oppure TS_SOFTWARE.Disegni, uguale al tuo FrameEngine/Context

    '=========================================================
    ' FrameCell
    ' - Cella runtime usata da FrameGeometryContext.Celle
    '=========================================================
    Public Class FrameCell
        Public Property Rect As RectangleF
        Public Property Path As GraphicsPath
    End Class

End Namespace
