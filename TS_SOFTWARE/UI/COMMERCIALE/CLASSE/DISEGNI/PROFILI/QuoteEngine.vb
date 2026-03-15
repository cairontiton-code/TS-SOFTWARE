Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D

'=========================================================
' TS_SOFTWARE - QUOTE ENGINE (BASE)
'---------------------------------------------------------
' SCOPO:
' - Centralizzare il disegno delle quote (montanti/traversi, ecc.)
' - Restituire/aggiornare hit-test (BoundsScreen) per hover/click
'
' NOTE:
' - Per ora è SOLO uno scheletro che non rompe nulla.
' - Nel prossimo step ci mettiamo dentro le quote Montanti/Traversi
'   con terminali a 45° e i QuoteHit collegati al NodeId.
'=========================================================
Namespace TS_SOFTWARE.TS_SOFTWARE

    Public Class QuoteEngine

        Public Sub New()
            ' Costruttore vuoto: pronto per future dipendenze (provider, settings, ecc.)
        End Sub

        '=========================================================
        ' ENTRYPOINT (per ora NON disegna nulla)
        ' - Qui entreremo con Montanti/Traversi come priorità
        '=========================================================
        Public Sub DrawDivisionQuotes(
            g As Graphics,
            ctx As FrameGeometryContext,
            view As FrameViewSettings,
            mxWorldToScreen As Matrix,
            canvasSize As Size
        )
            ' Protezioni base
            If g Is Nothing OrElse ctx Is Nothing OrElse view Is Nothing OrElse mxWorldToScreen Is Nothing Then Exit Sub

            ' Per ora: nessuna logica, nessun side-effect.
            ' Nel prossimo step riempiamo ctx.QuoteHits con:
            ' - Kind = Montante / Traverso
            ' - ValueMM
            ' - TargetDivNodeId
            ' - BoundsScreen per hover/click
        End Sub

    End Class

End Namespace
