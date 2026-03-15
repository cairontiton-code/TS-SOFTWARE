Option Strict On

Imports System.Drawing
Imports TS_SOFTWARE.CellsJsonV2
Imports TS_SOFTWARE.TS_SOFTWARE.CellsJsonV2

'=========================================================
' AntaLayoutEngine
'---------------------------------------------------------
' SCOPO:
' - Trasforma una CellItem V2 + Rect cella WORLD(mm)
'   in una lista di nodi layout anta/modulo
' - NON disegna
' - NON legge il DB
' - NON calcola vetro/ferramenta
' - Decide solo:
'   * quanti moduli
'   * rettangolo host di ogni modulo
'   * ruolo modulo
'   * primaria/secondaria
'   * scambio battuta
'   * apertura / mano
'=========================================================
Public NotInheritable Class AntaLayoutEngine

    Private Sub New()
    End Sub

    '=====================================================
    ' Nodo layout modulo
    '=====================================================
    Public Class AntaLayoutNode
        Public Property ModuleIndex As Integer
        Public Property ModuleId As String = ""
        Public Property Role As Integer = CInt(ModuleRoleV2.NONE)

        Public Property RectHostWorld As RectangleF

        Public Property IsPrimary As Boolean
        Public Property IsSecondary As Boolean

        Public Property HasScambioBattuta As Boolean
        Public Property ManoDestra As Boolean

        Public Property OpeningType As Integer = CInt(OpeningTypeV2.NONE)

        Public Property ProfiloAntaId As Integer
        Public Property ProfiloScambioBattutaId As Integer

        Public Property WidthRatio As Single = 1.0F
        Public Property InnerCells As List(Of ModuleInnerCellSpec)
    End Class

    '=====================================================
    ' Build layout da CellItem V2
    '=====================================================
    Public Shared Function BuildFromCellV2(cellRectWorld As RectangleF,
                                       item As CellItem) As List(Of AntaLayoutNode)

        Dim result As New List(Of AntaLayoutNode)()

        If item Is Nothing Then Return result
        If Not item.Enabled Then Return result
        If item.Schema Is Nothing Then Return result
        If item.Schema.Modules Is Nothing OrElse item.Schema.Modules.Count = 0 Then Return result
        If cellRectWorld.Width <= 0 OrElse cellRectWorld.Height <= 0 Then Return result

        '=================================================
        ' 1) Raccolgo ratio moduli
        '=================================================
        Dim ratios As New List(Of Single)()

        For Each m As CellModule In item.Schema.Modules
            If m Is Nothing Then Continue For

            Dim rr As Single = 1.0F

            If m.Split IsNot Nothing AndAlso m.Split.Ratio > 0 Then
                rr = CSng(m.Split.Ratio)
            End If

            ratios.Add(rr)
        Next

        If ratios.Count = 0 Then
            ratios.Add(1.0F)
        End If

        '=================================================
        ' 2) Calcolo layout moduli su cella
        '=================================================
        Dim mods = SchemaModuliLayoutEngine.BuildLayout(cellRectWorld, ratios)
        If mods Is Nothing OrElse mods.Count = 0 Then Return result

        '=================================================
        ' 3) Creo nodi layout
        '=================================================
        For i As Integer = 0 To mods.Count - 1

            If i >= item.Schema.Modules.Count Then Exit For

            Dim m As CellModule = item.Schema.Modules(i)
            If m Is Nothing Then Continue For
            If Not m.Enabled Then Continue For

            Dim node As New AntaLayoutNode()

            node.ModuleIndex = i
            node.ModuleId = m.ModuleId
            node.Role = m.Role
            node.RectHostWorld = mods(i).Rect

            node.IsPrimary = m.IsPrimary
            node.IsSecondary = m.IsSecondary

            node.HasScambioBattuta = False
            If m.Features IsNot Nothing Then
                node.HasScambioBattuta = m.Features.HasScambioBattuta
            End If

            node.ManoDestra = False
            node.OpeningType = CInt(OpeningTypeV2.NONE)

            If m.Opening IsNot Nothing Then
                node.ManoDestra = m.Opening.ManoDestra
                node.OpeningType = m.Opening.Type
            End If

            node.ProfiloAntaId = 0
            node.ProfiloScambioBattutaId = 0

            If m.Profiles IsNot Nothing Then
                If m.Profiles.Anta IsNot Nothing Then
                    node.ProfiloAntaId = m.Profiles.Anta.ProfiloId
                End If

                If m.Profiles.ScambioBattuta IsNot Nothing Then
                    node.ProfiloScambioBattutaId = m.Profiles.ScambioBattuta.ProfiloId
                End If
            End If

            node.WidthRatio = 1.0F
            If m.Split IsNot Nothing AndAlso m.Split.Ratio > 0 Then
                node.WidthRatio = CSng(m.Split.Ratio)
            End If

            '=================================================
            ' CELLE INTERNE DEL MODULO
            '=================================================
            If m.InnerCells IsNot Nothing Then
                node.InnerCells = m.InnerCells
            Else
                node.InnerCells = New List(Of ModuleInnerCellSpec)()
            End If

            result.Add(node)
        Next

        Return result

    End Function

End Class