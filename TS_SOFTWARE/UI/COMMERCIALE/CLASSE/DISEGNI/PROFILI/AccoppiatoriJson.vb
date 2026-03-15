Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.Json
Imports System.Text.Json.Serialization

'=========================================================
' AccoppiatoriJson
' - Gestisce la CATENA accoppiatori in JSON (per lato)
' - Serve per: aggiungere, leggere, cancellare
' - ✅ Supporta LenMM (misura reale per LISTA TAGLIO)
'=========================================================
Public NotInheritable Class AccoppiatoriJson

    Private Sub New()
    End Sub

    '=========================================================
    ' Nodo accoppiatore (1 pezzo nella catena)
    '=========================================================
    Public Class AccNode
        Public Property NodeId As Integer
        Public Property ProfiloId As Integer

        '-----------------------------------------------------
        ' Sporgenza "storica" (compatibilità)
        ' - Se LenMM = 0 o assente, useremo questa
        '-----------------------------------------------------
        Public Property SporgenzaMM As Integer

        ' ✅ Ordine nella catena:
        ' 1 = vicino al telaio, 2 = secondo, ... (più esterno)
        Public Property Ordine As Integer
        Public Property CreatedUtc As String

        '=====================================================
        ' SNAPSHOT (BLOCCO SPAN)
        ' - TOP/BOTTOM: SnapL/SnapR = totali LEFT/RIGHT al momento inserimento
        ' - LEFT/RIGHT: SnapT/SnapB = totali TOP/BOTTOM al momento inserimento
        '=====================================================
        Public Property SnapL As Integer?
        Public Property SnapR As Integer?
        Public Property SnapT As Integer?
        Public Property SnapB As Integer?

        '=====================================================
        ' ✅ NUOVO: lunghezza reale barra (taglio)
        ' - Questa è la MISURA che userai in LISTA TAGLIO
        ' - Se 0 => fallback su SporgenzaMM
        '=====================================================
        Public Property LenMM As Integer

        ' ✅ opzionale debug/audit
        Public Property LenUpdatedUtc As String
    End Class

    Private Shared ReadOnly _jsonOpt As New JsonSerializerOptions With {
        .PropertyNamingPolicy = Nothing,
        .WriteIndented = False,
        .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    }

    '=========================================================
    ' Legge lista da JSON (fallback lista vuota)
    ' - Ritorna SEMPRE lista ordinata (Ordine crescente)
    '=========================================================
    Public Shared Function LoadList(json As String) As List(Of AccNode)
        If String.IsNullOrWhiteSpace(json) Then Return New List(Of AccNode)()

        Try
            Dim lst As List(Of AccNode) = JsonSerializer.Deserialize(Of List(Of AccNode))(json, _jsonOpt)
            If lst Is Nothing Then Return New List(Of AccNode)()

            ' ✅ pulizia + ordinamento robusto
            Return NormalizeAndSort(lst)

        Catch
            Return New List(Of AccNode)()
        End Try
    End Function

    '=========================================================
    ' Salva lista -> JSON
    '=========================================================
    Public Shared Function SaveList(lst As List(Of AccNode)) As String
        If lst Is Nothing OrElse lst.Count = 0 Then Return ""
        Dim clean As List(Of AccNode) = NormalizeAndSort(lst)
        Return JsonSerializer.Serialize(clean, _jsonOpt)
    End Function

    '=========================================================
    ' Aggiunge 1 nodo in CODA (append)
    ' - Ordine = last+1
    ' - ✅ LenMM (se non lo passi) resta 0 (fallback su SporgenzaMM)
    '=========================================================
    Public Shared Function AppendNode(existingJson As String,
                                     ByRef seqCounter As Integer,
                                     profiloId As Integer,
                                     sporgenzaMM As Integer) As String

        Dim lst As List(Of AccNode) = LoadList(existingJson)

        Dim nextOrd As Integer = 1
        If lst.Count > 0 Then
            Dim maxOrd As Integer = lst.Max(Function(x) If(x Is Nothing, 0, x.Ordine))
            If maxOrd > 0 Then nextOrd = maxOrd + 1 Else nextOrd = lst.Count + 1
        End If

        seqCounter += 1

        Dim n As New AccNode With {
            .NodeId = seqCounter,
            .ProfiloId = profiloId,
            .SporgenzaMM = Math.Max(0, sporgenzaMM),
            .Ordine = nextOrd,
            .CreatedUtc = DateTime.UtcNow.ToString("o"),
            .LenMM = 0,
            .LenUpdatedUtc = Nothing
        }

        lst.Add(n)
        Return SaveList(lst)
    End Function

    '=========================================================
    ' Aggiunge 1 nodo in CODA (append) + salva SNAPSHOT
    '=========================================================
    Public Shared Function AppendNodeWithSnap(existingJson As String,
                                             ByRef seqCounter As Integer,
                                             profiloId As Integer,
                                             sporgenzaMM As Integer,
                                             snapL As Integer?,
                                             snapR As Integer?,
                                             snapT As Integer?,
                                             snapB As Integer?) As String

        Dim lst As List(Of AccNode) = LoadList(existingJson)

        Dim nextOrd As Integer = 1
        If lst.Count > 0 Then
            Dim maxOrd As Integer = lst.Max(Function(x) If(x Is Nothing, 0, x.Ordine))
            If maxOrd > 0 Then nextOrd = maxOrd + 1 Else nextOrd = lst.Count + 1
        End If

        seqCounter += 1

        Dim n As New AccNode With {
            .NodeId = seqCounter,
            .ProfiloId = profiloId,
            .SporgenzaMM = Math.Max(0, sporgenzaMM),
            .Ordine = nextOrd,
            .CreatedUtc = DateTime.UtcNow.ToString("o"),
            .SnapL = snapL,
            .SnapR = snapR,
            .SnapT = snapT,
            .SnapB = snapB,
            .LenMM = 0,                 ' ✅ per ora 0, lo aggiorni dopo
            .LenUpdatedUtc = Nothing
        }

        lst.Add(n)
        Return SaveList(lst)
    End Function

    '=========================================================
    ' ✅ Aggiorna LenMM su UN nodo (per NodeId)
    ' - Ritorna JSON aggiornato
    '=========================================================
    Public Shared Function UpdateLenByNodeId(existingJson As String,
                                            nodeId As Integer,
                                            newLenMM As Integer) As String

        Dim lst As List(Of AccNode) = LoadList(existingJson)
        If lst Is Nothing OrElse lst.Count = 0 Then Return ""

        Dim n As AccNode = lst.FirstOrDefault(Function(x) x IsNot Nothing AndAlso x.NodeId = nodeId)
        If n Is Nothing Then Return SaveList(lst)

        n.LenMM = Math.Max(0, newLenMM)
        n.LenUpdatedUtc = DateTime.UtcNow.ToString("o")

        Return SaveList(lst)
    End Function

    '=========================================================
    ' ✅ Aggiorna LenMM su TUTTI i nodi (utile dopo rebuild ctx)
    ' - lenResolver: Function(AccNode) As Integer
    '=========================================================
    Public Shared Function UpdateAllLens(existingJson As String,
                                        lenResolver As Func(Of AccNode, Integer)) As String

        Dim lst As List(Of AccNode) = LoadList(existingJson)
        If lst Is Nothing OrElse lst.Count = 0 Then Return ""

        If lenResolver Is Nothing Then Return SaveList(lst)

        Dim nowIso As String = DateTime.UtcNow.ToString("o")

        For Each n In lst
            If n Is Nothing Then Continue For
            Dim v As Integer = 0
            Try
                v = lenResolver(n)
            Catch
                v = 0
            End Try
            n.LenMM = Math.Max(0, v)
            n.LenUpdatedUtc = nowIso
        Next

        Return SaveList(lst)
    End Function

    '=========================================================
    ' Rimuove 1 nodo per NodeId (cancellazione "pulita")
    ' - Dopo la rimozione riassegna Ordine 1..n
    '=========================================================
    Public Shared Function RemoveById(existingJson As String, nodeId As Integer) As String
        Dim lst As List(Of AccNode) = LoadList(existingJson)
        If lst.Count = 0 Then Return ""

        lst.RemoveAll(Function(x) x IsNot Nothing AndAlso x.NodeId = nodeId)
        If lst.Count = 0 Then Return ""

        Dim i As Integer = 1
        For Each n In lst
            If n IsNot Nothing Then
                n.Ordine = i
                i += 1
            End If
        Next

        Return SaveList(lst)
    End Function

    '=========================================================
    ' Rimuove DAL nodo (NodeId) in poi (da lui verso l'esterno)
    '=========================================================
    Public Shared Function RemoveFromIdAndAfter(existingJson As String, nodeId As Integer) As String

        Dim lst As List(Of AccNode) = LoadList(existingJson)
        If lst Is Nothing OrElse lst.Count = 0 Then Return ""

        Dim target As AccNode = lst.FirstOrDefault(Function(x) x IsNot Nothing AndAlso x.NodeId = nodeId)
        If target Is Nothing Then Return SaveList(lst)

        Dim ordTarget As Integer = target.Ordine
        lst.RemoveAll(Function(x) x IsNot Nothing AndAlso x.Ordine >= ordTarget)

        If lst.Count = 0 Then Return ""

        Dim i As Integer = 1
        For Each n In lst.OrderBy(Function(x) x.Ordine)
            n.Ordine = i
            i += 1
        Next

        Return SaveList(lst)
    End Function

    '=========================================================
    ' Utility: somma sporgenze totali (compat)
    '=========================================================
    Public Shared Function SumMM(existingJson As String) As Integer
        Dim lst As List(Of AccNode) = LoadList(existingJson)
        Dim tot As Integer = 0
        For Each n In lst
            If n IsNot Nothing Then tot += Math.Max(0, n.SporgenzaMM)
        Next
        Return tot
    End Function

    '=========================================================
    ' ✅ Utility: somma LenMM (taglio) con fallback
    '=========================================================
    Public Shared Function SumLenMM(existingJson As String) As Integer
        Dim lst As List(Of AccNode) = LoadList(existingJson)
        Dim tot As Integer = 0
        For Each n In lst
            If n Is Nothing Then Continue For
            tot += GetLenForCut(n)
        Next
        Return tot
    End Function

    '=========================================================
    ' Utility: ultimo ProfiloId (quello più esterno)
    '=========================================================
    Public Shared Function LastProfiloId(existingJson As String) As Integer
        Dim lst As List(Of AccNode) = LoadList(existingJson)
        If lst.Count = 0 Then Return 0
        Dim last As AccNode = lst(lst.Count - 1)
        If last Is Nothing Then Return 0
        Return last.ProfiloId
    End Function

    '=========================================================
    ' STEP 1: ritorna la lista nodi
    '=========================================================
    Public Shared Function GetNodes(existingJson As String) As List(Of AccNode)
        Return LoadList(existingJson)
    End Function

    '=========================================================
    ' ✅ MISURA PER LISTA TAGLIO (LEN)
    ' - se LenMM > 0 => usa LenMM
    ' - altrimenti fallback su SporgenzaMM
    '=========================================================
    Public Shared Function GetLenForCut(n As AccNode) As Integer
        If n Is Nothing Then Return 0
        If n.LenMM > 0 Then Return Math.Max(0, n.LenMM)
        Return Math.Max(0, n.SporgenzaMM)
    End Function

    '=========================================================
    ' NORMALIZZA + ORDINA
    '=========================================================
    Private Shared Function NormalizeAndSort(lst As List(Of AccNode)) As List(Of AccNode)

        If lst Is Nothing Then Return New List(Of AccNode)()

        Dim clean As List(Of AccNode) = lst.Where(Function(x) x IsNot Nothing).ToList()
        If clean.Count = 0 Then Return New List(Of AccNode)()

        Dim hasZero As Boolean = clean.Any(Function(x) x.Ordine <= 0)
        If hasZero Then
            Dim k As Integer = 1
            For Each n In clean
                n.Ordine = k
                k += 1
            Next
        End If

        clean = clean.OrderBy(Function(x) x.Ordine).ToList()

        Dim i As Integer = 1
        For Each n In clean
            n.Ordine = i
            i += 1
        Next

        Return clean
    End Function

End Class