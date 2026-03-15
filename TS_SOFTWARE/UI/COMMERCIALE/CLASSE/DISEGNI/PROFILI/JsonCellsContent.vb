Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace TS_SOFTWARE.CellsJson

    '=========================================================
    ' CELLS JSON (vendibile / scalabile)
    '---------------------------------------------------------
    ' SCOPO:
    ' - Salvare PER OGNI CELLA (CellIndex) cosa contiene:
    '   NONE / FISSO / ANTA / PANNELLO
    ' - E i dettagli tecnici (vetro, fermavetro, apertura, ferramenta, ecc.)
    '
    ' NOTE ARCHITETTURA:
    ' - DivisioniJson gestisce SOLO montanti/traversi (geometria)
    ' - CellsJson gestisce SOLO il "contenuto" delle celle
    ' - Il collegamento è CellIndex
    '=========================================================
    Public NotInheritable Class JsonCellsContent

        Private Sub New()
        End Sub

        '=========================
        ' ENUM principali
        '=========================
        Public Enum CellKind
            NONE = 0
            FISSO = 1
            ANTA = 2
            PANNELLO = 3
            SCHEMA = 4
        End Enum

        '-------------------------
        ' Tipo apertura (solo se ANTA)
        '-------------------------
        Public Enum AperturaKind
            NONE = 0
            BATTENTE = 1
            DK = 2
            RIBALTA = 3
            SCORREVOLE = 4
            BILICO = 5
            VASISTAS = 6
        End Enum

        '-------------------------
        ' Materiale/tecnologia
        '-------------------------
        Public Enum MaterialKind
            UNKNOWN = 0
            PVC = 1
            ALLUMINIO = 2
            FERRO = 3
            LEGNO = 4
            LEGNO_ALLUMINIO = 5
        End Enum

        '-------------------------
        ' Tipo riempimento
        '-------------------------
        Public Enum FillKind
            NONE = 0
            VETRO = 1
            PANNELLO_CIECO = 2
        End Enum

        '=========================
        ' ROOT JSON
        '=========================
        Public Class Root
            Public Property Version As Integer = 1
            Public Property Unit As String = "mm"
            Public Property Items As List(Of CellItem) = New List(Of CellItem)()
        End Class

        '=========================================================
        ' 1 record = 1 cella (CellIndex) con contenuto completo
        '=========================================================
        Public Class CellItem

            '---------------------------------------------
            ' Identità cella
            '---------------------------------------------
            Public Property CellIndex As Integer = 0
            Public Property Kind As CellKind = CellKind.NONE

            '---------------------------------------------
            ' Contesto
            '---------------------------------------------
            Public Property Material As MaterialKind = MaterialKind.UNKNOWN

            '---------------------------------------------
            ' Riempimento (vetro o pannello)
            '---------------------------------------------
            Public Property Fill As FillSpec = New FillSpec()

            '---------------------------------------------
            ' Compatibilità vecchia struttura:
            ' 1 sola anta
            '---------------------------------------------
            Public Property Anta As AntaSpec = New AntaSpec()

            '---------------------------------------------
            ' Nuova struttura:
            ' lista ante nella stessa cella
            '---------------------------------------------
            Public Property Ante As List(Of AntaSpec) = New List(Of AntaSpec)()

            '---------------------------------------------
            ' Note / audit
            '---------------------------------------------
            Public Property Note As String = ""
            Public Property UpdatedUtc As String = ""
        End Class

        '=========================================================
        ' Riempimento: VETRO o PANNELLO
        '=========================================================
        Public Class FillSpec
            Public Property Kind As FillKind = FillKind.NONE

            '--- se VETRO
            Public Property VetroId As Integer = 0
            Public Property FermavetroId As Integer = 0
            Public Property GuarnizioneId As Integer = 0

            '--- se PANNELLO_CIECO
            Public Property PannelloId As Integer = 0
            Public Property SpessorePannelloMM As Integer = 0

            Public ReadOnly Property HasFermavetro As Boolean
                Get
                    Return FermavetroId > 0
                End Get
            End Property
        End Class

        '=========================================================
        ' Specifica ANTA (solo se Kind=ANTA)
        '=========================================================
        Public Class AntaSpec

            '=====================================================
            ' Tipo apertura
            '=====================================================
            Public Property Apertura As AperturaKind = AperturaKind.NONE

            '=====================================================
            ' Mano
            ' False = mano sinistra
            ' True  = mano destra
            '=====================================================
            Public Property ManoDestra As Boolean = False

            '=====================================================
            ' Ferramenta / maniglia
            '=====================================================
            Public Property FerramentaMarchioId As Integer = 0
            Public Property FerramentaModelloId As Integer = 0
            Public Property ManigliaId As Integer = 0
            Public Property ManigliaColoreId As Integer = 0

            '=====================================================
            ' Inglesina interna anta
            '=====================================================
            Public Property InglesinaEnabled As Boolean = False
            Public Property InglesinaId As Integer = 0

            '=====================================================
            ' Campi per più ante nella stessa cella
            '=====================================================
            Public Property SashCount As Integer = 1
            Public Property SashIndex As Integer = 0
            Public Property IsPrimary As Boolean = True
            Public Property HasScambioBattuta As Boolean = False

        End Class

        '=========================
        ' JSON OPTIONS
        '=========================
        Private Shared ReadOnly _opt As New JsonSerializerOptions With {
            .PropertyNamingPolicy = Nothing,
            .WriteIndented = False,
            .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        }

        '=========================================================
        ' LOAD ROOT (safe)
        '=========================================================
        Public Shared Function LoadRoot(json As String) As Root
            If String.IsNullOrWhiteSpace(json) Then Return New Root()

            Try
                Dim r As Root = JsonSerializer.Deserialize(Of Root)(json, _opt)
                If r Is Nothing Then Return New Root()
                If r.Items Is Nothing Then r.Items = New List(Of CellItem)()

                r.Items = r.Items.
                    Where(Function(x) x IsNot Nothing AndAlso x.CellIndex >= 0).
                    GroupBy(Function(x) x.CellIndex).
                    Select(Function(g) g.OrderByDescending(Function(i) i.UpdatedUtc).First()).
                    OrderBy(Function(x) x.CellIndex).
                    ToList()

                For Each it In r.Items
                    If it.Fill Is Nothing Then it.Fill = New FillSpec()
                    If it.Anta Is Nothing Then it.Anta = New AntaSpec()
                    If it.Ante Is Nothing Then it.Ante = New List(Of AntaSpec)()
                    If it.UpdatedUtc Is Nothing Then it.UpdatedUtc = ""
                    If it.Note Is Nothing Then it.Note = ""
                Next

                Return r
            Catch
                Return New Root()
            End Try
        End Function

        '=========================================================
        ' SAVE ROOT
        '=========================================================
        Public Shared Function SaveRoot(r As Root) As String
            If r Is Nothing Then Return ""
            If r.Items Is Nothing Then r.Items = New List(Of CellItem)()

            If r.Items.Count = 0 Then Return ""

            Return JsonSerializer.Serialize(r, _opt)
        End Function

        '=========================================================
        ' GET cella
        '=========================================================
        Public Shared Function GetCell(existingJson As String, cellIndex As Integer) As CellItem
            If cellIndex < 0 Then Return Nothing
            Dim r As Root = LoadRoot(existingJson)
            Return r.Items.FirstOrDefault(Function(x) x IsNot Nothing AndAlso x.CellIndex = cellIndex)
        End Function

        '=========================================================
        ' SET cella (UPSERT)
        '=========================================================
        Public Shared Function SetCell(existingJson As String, item As CellItem) As String
            If item Is Nothing Then Return existingJson
            If item.CellIndex < 0 Then Return existingJson

            Dim r As Root = LoadRoot(existingJson)

            If item.Fill Is Nothing Then item.Fill = New FillSpec()
            If item.Anta Is Nothing Then item.Anta = New AntaSpec()
            If item.Ante Is Nothing Then item.Ante = New List(Of AntaSpec)()
            If item.Note Is Nothing Then item.Note = ""
            item.UpdatedUtc = DateTime.UtcNow.ToString("o")

            NormalizeItem(item)

            Dim idx As Integer = r.Items.FindIndex(Function(x) x IsNot Nothing AndAlso x.CellIndex = item.CellIndex)
            If idx >= 0 Then
                r.Items(idx) = item
            Else
                r.Items.Add(item)
            End If

            r.Items = r.Items.OrderBy(Function(x) x.CellIndex).ToList()
            Return SaveRoot(r)
        End Function

        '=========================================================
        ' REMOVE cella
        '=========================================================
        Public Shared Function RemoveCell(existingJson As String, cellIndex As Integer) As String
            If cellIndex < 0 Then Return existingJson
            Dim r As Root = LoadRoot(existingJson)
            r.Items.RemoveAll(Function(x) x IsNot Nothing AndAlso x.CellIndex = cellIndex)
            Return SaveRoot(r)
        End Function

        '=========================================================
        ' NORMALIZZA item (regole di coerenza)
        '=========================================================
        Private Shared Sub NormalizeItem(it As CellItem)
            If it Is Nothing Then Exit Sub

            If it.Fill Is Nothing Then it.Fill = New FillSpec()
            If it.Anta Is Nothing Then it.Anta = New AntaSpec()
            If it.Ante Is Nothing Then it.Ante = New List(Of AntaSpec)()
            If it.Note Is Nothing Then it.Note = ""

            ' Se NON è ANTA, azzero dettagli anta e lista ante
            If it.Kind <> CellKind.ANTA Then
                it.Anta = New AntaSpec()
                it.Ante.Clear()
            End If

            ' Default riempimento per pannello
            If it.Kind = CellKind.PANNELLO AndAlso it.Fill.Kind = FillKind.NONE Then
                it.Fill.Kind = FillKind.PANNELLO_CIECO
            End If

            ' Default riempimento per fisso
            If it.Kind = CellKind.FISSO AndAlso it.Fill.Kind = FillKind.NONE Then
                it.Fill.Kind = FillKind.VETRO
            End If

            ' Se FillKind non è vetro -> pulizia dati vetro
            If it.Fill.Kind <> FillKind.VETRO Then
                it.Fill.VetroId = 0
                it.Fill.FermavetroId = 0
                it.Fill.GuarnizioneId = 0
            End If

            ' Se FillKind non è pannello -> pulizia dati pannello
            If it.Fill.Kind <> FillKind.PANNELLO_CIECO Then
                it.Fill.PannelloId = 0
                it.Fill.SpessorePannelloMM = 0
            End If

            ' Normalizzazione base anta
            If it.Kind = CellKind.ANTA Then

                If it.Anta IsNot Nothing Then
                    If it.Anta.SashCount <= 0 Then it.Anta.SashCount = 1
                    If it.Anta.SashIndex < 0 Then it.Anta.SashIndex = 0
                End If

                For Each a In it.Ante
                    If a Is Nothing Then Continue For
                    If a.SashCount <= 0 Then a.SashCount = 1
                    If a.SashIndex < 0 Then a.SashIndex = 0
                Next

                ' Compatibilità: se lista vuota ma Anta singola presente, copio nella lista
                If it.Ante.Count = 0 AndAlso it.Anta IsNot Nothing Then
                    it.Ante.Add(CloneAnta(it.Anta))
                End If

            End If

            If it.CellIndex < 0 Then it.CellIndex = 0
        End Sub

        '=========================================================
        ' Clone semplice anta
        '=========================================================
        Private Shared Function CloneAnta(src As AntaSpec) As AntaSpec
            If src Is Nothing Then Return New AntaSpec()

            Return New AntaSpec With {
                .Apertura = src.Apertura,
                .ManoDestra = src.ManoDestra,
                .FerramentaMarchioId = src.FerramentaMarchioId,
                .FerramentaModelloId = src.FerramentaModelloId,
                .ManigliaId = src.ManigliaId,
                .ManigliaColoreId = src.ManigliaColoreId,
                .InglesinaEnabled = src.InglesinaEnabled,
                .InglesinaId = src.InglesinaId,
                .SashCount = src.SashCount,
                .SashIndex = src.SashIndex,
                .IsPrimary = src.IsPrimary,
                .HasScambioBattuta = src.HasScambioBattuta
            }
        End Function

    End Class

End Namespace