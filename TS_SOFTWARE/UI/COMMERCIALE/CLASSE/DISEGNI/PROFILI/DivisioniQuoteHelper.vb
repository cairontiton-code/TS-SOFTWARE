Option Strict On

Imports System
Imports System.Linq
Imports TS_SOFTWARE.TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso

Public Module DivisioniQuoteHelper

    '========================================================
    ' AggiornaOffsetDaQuota
    ' SCOPO:
    ' - Quando clicchi una QUOTA e inserisci un nuovo valore (mm),
    '   aggiorna SOLO OffsetMM del nodo divisione (montante/traverso).
    '
    ' REGOLA:
    ' - Montante: quota = mm da SINISTRA (root) alla centerline
    ' - Traverso: quota = mm da BASSO (root) alla centerline
    '
    ' INPUT:
    ' - ctx: FrameGeometryContext già costruito (contiene CelleInterno/Esterno e Root)
    ' - vista: Interna/Esterna (sceglie root e celle coerenti)
    ' - targetNodeId: NodeId della divisione agganciata alla quota cliccata
    ' - newQuotaMM: valore quota (mm) inserito dall'utente
    '
    ' OUTPUT:
    ' - updatedJson: JSON aggiornato (da salvare in m.DivisioniJson)
    '========================================================
    Public Function AggiornaOffsetDaQuota(ctx As FrameGeometryContext,
                                         vista As TipoVista,
                                         divisioniJson As String,
                                         targetNodeId As Integer,
                                         newQuotaMM As Integer) As String

        If ctx Is Nothing Then Return divisioniJson
        If String.IsNullOrWhiteSpace(divisioniJson) Then Return divisioniJson
        If targetNodeId <= 0 Then Return divisioniJson

        '-----------------------------
        ' Carico JSON
        '-----------------------------
        Dim rootDoc As Root = Nothing
        Try
            rootDoc = LoadRoot(divisioniJson)
        Catch
            Return divisioniJson
        End Try

        If rootDoc Is Nothing OrElse rootDoc.Divisioni Is Nothing OrElse rootDoc.Divisioni.Items Is Nothing Then
            Return divisioniJson
        End If

        '-----------------------------
        ' Trovo il nodo
        '-----------------------------
        Dim d As DivNode = rootDoc.Divisioni.Items.FirstOrDefault(Function(x) x IsNot Nothing AndAlso x.NodeId = targetNodeId)
        If d Is Nothing OrElse d.Pos Is Nothing Then Return divisioniJson

        '-----------------------------
        ' Seleziono ROOT e CELLE coerenti con la vista
        '-----------------------------
        Dim rootRect As Drawing.RectangleF =
            If(vista = TipoVista.Esterna, ctx.RectRootEsterno, ctx.RectRootInterno)

        Dim celle =
            If(vista = TipoVista.Esterna, ctx.CelleEsterno, ctx.CelleInterno)

        If celle Is Nothing OrElse celle.Count = 0 Then Return divisioniJson
        If rootRect.Width <= 0 OrElse rootRect.Height <= 0 Then Return divisioniJson

        '-----------------------------
        ' Ricavo rect cella target (d.CellIndex)
        ' (se fuori range -> 0)
        '-----------------------------
        Dim idx As Integer = d.CellIndex
        If idx < 0 OrElse idx >= celle.Count Then idx = 0

        Dim cellRect As Drawing.RectangleF = celle(idx).Rect
        If cellRect.Width <= 0 OrElse cellRect.Height <= 0 Then Return divisioniJson

        '-----------------------------
        ' Ratio robusto 0..1
        '-----------------------------
        Dim ratio As Double = d.Pos.Ratio
        If Double.IsNaN(ratio) OrElse Double.IsInfinity(ratio) Then ratio = 0.5R
        ratio = Math.Max(0.0R, Math.Min(1.0R, ratio))

        '========================================================
        ' Calcolo nuovo OffsetMM
        ' - base = posizione data da Ratio dentro la cella
        ' - newCenter = posizione voluta (da quota) in WORLD/mm
        ' - OffsetMM = newCenter - base
        '========================================================
        If d.Type = DivType.MONTANTE Then

            ' centerline voluta in world: root.Left + quota
            Dim newX As Single = rootRect.Left + CSng(newQuotaMM)

            ' base da ratio nella cella
            Dim baseX As Single = cellRect.Left + CSng(cellRect.Width * ratio)

            Dim newOffset As Integer = CInt(Math.Round(newX - baseX))
            d.Pos.OffsetMM = newOffset

        ElseIf d.Type = DivType.TRAVERSO Then

            ' centerline voluta in world: root.Bottom - quota (basso->alto)
            Dim newY As Single = rootRect.Bottom - CSng(newQuotaMM)

            ' base da ratio nella cella
            Dim baseY As Single = cellRect.Top + CSng(cellRect.Height * ratio)

            Dim newOffset As Integer = CInt(Math.Round(newY - baseY))
            d.Pos.OffsetMM = newOffset

        Else
            ' tipo non gestito
            Return divisioniJson
        End If

        '-----------------------------
        ' Riserializzo JSON aggiornato
        '-----------------------------
        Try
            Return SaveRoot(rootDoc)
        Catch
            Return divisioniJson
        End Try

    End Function

End Module
