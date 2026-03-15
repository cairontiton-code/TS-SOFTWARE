Option Strict On

Imports System.IO
Imports System.Runtime.Serialization
Imports System.Runtime.Serialization.Json
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace TS_SOFTWARE.CellsJsonV2

    '=========================================================
    ' ENUM BASE
    '=========================================================
    Public Enum CellKindV2 As Integer
        NONE = 0
        FISSO = 1
        ANTA = 2
        PANNELLO = 3
        SCHEMA = 4
    End Enum

    Public Enum CellMaterialKindV2 As Integer
        NONE = 0
        PVC = 1
        ALLUMINIO = 2
        LEGNO = 3
        MISTO = 4
    End Enum

    Public Enum SchemaTypeV2 As Integer
        NONE = 0
        ANTE = 1
        MODULARE = 2
        SCORREVOLE = 3
        MISTO = 4
    End Enum

    Public Enum LayoutModeV2 As Integer
        NONE = 0
        VERTICAL_SPLIT = 1
        HORIZONTAL_SPLIT = 2
        GRID = 3
        FREE = 4
    End Enum

    Public Enum ModuleRoleV2 As Integer
        NONE = 0
        FISSO = 1
        ANTA = 2
        PANNELLO = 3
        SCORREVOLE = 4
    End Enum

    Public Enum SizeModeV2 As Integer
        AUTO = 0
        RATIO = 1
        FIXED_MM = 2
    End Enum

    Public Enum OpeningTypeV2 As Integer
        NONE = 0
        BATTENTE = 1
        DK = 2
        VASISTAS = 3
        SCORREVOLE = 4
        FISSO = 5
    End Enum

    Public Enum HingeSideV2 As Integer
        NONE = 0
        LEFT = 1
        RIGHT = 2
        TOP = 3
        BOTTOM = 4
    End Enum

    Public Enum HandleSideV2 As Integer
        NONE = 0
        LEFT = 1
        RIGHT = 2
        TOP = 3
        BOTTOM = 4
    End Enum

    Public Enum OpeningDirectionV2 As Integer
        NONE = 0
        INTERNAL = 1
        EXTERNAL = 2
    End Enum

    Public Enum ProfileRoleV2 As Integer
        NONE = 0
        ANTA = 1
        SCAMBIO_BATTUTA = 2
        FERMAVETRO = 3
        GUARNIZIONE_INTERNA = 4
        GUARNIZIONE_ESTERNA = 5
        RINFORZO = 6
        ACCESSORIO = 7
    End Enum

    Public Enum MeasureModeV2 As Integer
        AUTO_DB = 0
        SNAPSHOT_ONLY = 1
        DB_THEN_SNAPSHOT = 2
    End Enum

    Public Enum ModuleSideV2 As Integer
        NONE = 0
        LEFT = 1
        RIGHT = 2
        TOP = 3
        BOTTOM = 4
    End Enum

    Public Enum FillKindV2 As Integer
        NONE = 0
        VETRO = 1
        PANNELLO_CIECO = 2
    End Enum

    '=========================================================
    ' ROOT JSON CELLE V2
    '=========================================================
    <DataContract>
    Public Class CellsRoot

        <DataMember(Name:="Version")>
        Public Property Version As Integer = 2

        <DataMember(Name:="Unit")>
        Public Property Unit As String = "mm"

        <DataMember(Name:="Items")>
        Public Property Items As List(Of CellItem)

        Public Sub New()
            Items = New List(Of CellItem)()
        End Sub

    End Class

    '=========================================================
    ' CELLA
    '=========================================================
    <DataContract>
    Public Class CellItem

        <DataMember(Name:="CellIndex")>
        Public Property CellIndex As Integer

        <DataMember(Name:="CellGuid")>
        Public Property CellGuid As String = ""

        <DataMember(Name:="Kind")>
        Public Property Kind As Integer = CInt(CellKindV2.NONE)

        <DataMember(Name:="Material")>
        Public Property Material As Integer = CInt(CellMaterialKindV2.NONE)

        <DataMember(Name:="Enabled")>
        Public Property Enabled As Boolean = True

        <DataMember(Name:="ElementType")>
        Public Property ElementType As String = ""

        <DataMember(Name:="Meta")>
        Public Property Meta As CellMeta

        <DataMember(Name:="Schema")>
        Public Property Schema As CellSchema

        Public Sub New()
            Meta = New CellMeta()
            Schema = New CellSchema()
        End Sub

    End Class

    '=========================================================
    ' META CELLA
    '=========================================================
    <DataContract>
    Public Class CellMeta

        <DataMember(Name:="Nome")>
        Public Property Nome As String = ""

        <DataMember(Name:="Descrizione")>
        Public Property Descrizione As String = ""

        <DataMember(Name:="Note")>
        Public Property Note As String = ""

    End Class

    '=========================================================
    ' SCHEMA CELLA
    '=========================================================
    <DataContract>
    Public Class CellSchema

        <DataMember(Name:="SchemaType")>
        Public Property SchemaType As Integer = CInt(SchemaTypeV2.NONE)

        <DataMember(Name:="LayoutMode")>
        Public Property LayoutMode As Integer = CInt(LayoutModeV2.NONE)

        <DataMember(Name:="ModuleCount")>
        Public Property ModuleCount As Integer = 0

        <DataMember(Name:="EqualSize")>
        Public Property EqualSize As Boolean = True

        <DataMember(Name:="Modules")>
        Public Property Modules As List(Of CellModule)

        Public Sub New()
            Modules = New List(Of CellModule)()
        End Sub

    End Class

    '=========================================================
    ' MODULO CELLA
    '=========================================================
    <DataContract>
    Public Class CellModule

        <DataMember(Name:="ModuleId")>
        Public Property ModuleId As String = ""

        <DataMember(Name:="ModuleIndex")>
        Public Property ModuleIndex As Integer

        <DataMember(Name:="Enabled")>
        Public Property Enabled As Boolean = True

        <DataMember(Name:="Role")>
        Public Property Role As Integer = CInt(ModuleRoleV2.NONE)

        <DataMember(Name:="IsPrimary")>
        Public Property IsPrimary As Boolean = False

        <DataMember(Name:="IsSecondary")>
        Public Property IsSecondary As Boolean = False

        <DataMember(Name:="Split")>
        Public Property Split As ModuleSplitSpec

        <DataMember(Name:="Opening")>
        Public Property Opening As ModuleOpeningSpec

        <DataMember(Name:="Profiles")>
        Public Property Profiles As ModuleProfilesSpec

        <DataMember(Name:="Hardware")>
        Public Property Hardware As ModuleHardwareSpec

        <DataMember(Name:="Features")>
        Public Property Features As ModuleFeaturesSpec

        <DataMember(Name:="Fill")>
        Public Property Fill As ModuleFillSpec

        <DataMember(Name:="Snapshot")>
        Public Property Snapshot As ModuleSnapshotSpec

        <DataMember(Name:="InnerCells")>
        Public Property InnerCells As List(Of ModuleInnerCellSpec)


        Public Sub New()
            Split = New ModuleSplitSpec()
            Opening = New ModuleOpeningSpec()
            Profiles = New ModuleProfilesSpec()
            Hardware = New ModuleHardwareSpec()
            Features = New ModuleFeaturesSpec()
            Fill = New ModuleFillSpec()
            Snapshot = New ModuleSnapshotSpec()
        End Sub

    End Class

    '=========================================================
    ' SPLIT MODULO
    '=========================================================
    <DataContract>
    Public Class ModuleSplitSpec

        <DataMember(Name:="SizeMode")>
        Public Property SizeMode As Integer = CInt(SizeModeV2.AUTO)

        <DataMember(Name:="Ratio")>
        Public Property Ratio As Double = 0

        <DataMember(Name:="WidthMM")>
        Public Property WidthMM As Integer = 0

        <DataMember(Name:="HeightMM")>
        Public Property HeightMM As Integer = 0

    End Class

    '=========================================================
    ' APERTURA MODULO
    '=========================================================
    <DataContract>
    Public Class ModuleOpeningSpec

        <DataMember(Name:="Type")>
        Public Property Type As Integer = CInt(OpeningTypeV2.NONE)

        <DataMember(Name:="SubType")>
        Public Property SubType As Integer = 0

        <DataMember(Name:="ManoDestra")>
        Public Property ManoDestra As Boolean = False

        <DataMember(Name:="HingeSide")>
        Public Property HingeSide As Integer = CInt(HingeSideV2.NONE)

        <DataMember(Name:="HandleSide")>
        Public Property HandleSide As Integer = CInt(HandleSideV2.NONE)

        <DataMember(Name:="OpeningDirection")>
        Public Property OpeningDirection As Integer = CInt(OpeningDirectionV2.NONE)

        <DataMember(Name:="OpeningInside")>
        Public Property OpeningInside As Boolean = True

    End Class

    '=========================================================
    ' PROFILI MODULO
    '=========================================================
    <DataContract>
    Public Class ModuleProfilesSpec

        <DataMember(Name:="Anta")>
        Public Property Anta As ModuleProfileRef

        <DataMember(Name:="ScambioBattuta")>
        Public Property ScambioBattuta As ModuleProfileRef

        <DataMember(Name:="Fermavetro")>
        Public Property Fermavetro As ModuleProfileRef

        <DataMember(Name:="GuarnizioneInterna")>
        Public Property GuarnizioneInterna As ModuleProfileRef

        <DataMember(Name:="GuarnizioneEsterna")>
        Public Property GuarnizioneEsterna As ModuleProfileRef

        <DataMember(Name:="Rinforzo")>
        Public Property Rinforzo As ModuleProfileRef

        <DataMember(Name:="Accessori")>
        Public Property Accessori As List(Of ModuleProfileRef)

        Public Sub New()
            Anta = New ModuleProfileRef()
            ScambioBattuta = New ModuleProfileRef()
            Fermavetro = New ModuleProfileRef()
            GuarnizioneInterna = New ModuleProfileRef()
            GuarnizioneEsterna = New ModuleProfileRef()
            Rinforzo = New ModuleProfileRef()
            Accessori = New List(Of ModuleProfileRef)()
        End Sub

    End Class

    '=========================================================
    ' PROFILO SINGOLO
    '=========================================================
    <DataContract>
    Public Class ModuleProfileRef

        <DataMember(Name:="Enabled")>
        Public Property Enabled As Boolean = False

        <DataMember(Name:="ProfiloId")>
        Public Property ProfiloId As Integer = 0

        <DataMember(Name:="ProfileRole")>
        Public Property ProfileRole As Integer = CInt(ProfileRoleV2.NONE)

        <DataMember(Name:="MeasureMode")>
        Public Property MeasureMode As Integer = CInt(MeasureModeV2.AUTO_DB)

        <DataMember(Name:="Side")>
        Public Property Side As Integer = CInt(ModuleSideV2.NONE)

        <DataMember(Name:="SourceTable")>
        Public Property SourceTable As String = ""

        <DataMember(Name:="CodiceManualeSnapshot")>
        Public Property CodiceManualeSnapshot As String = ""

        <DataMember(Name:="DescrizioneSnapshot")>
        Public Property DescrizioneSnapshot As String = ""

        <DataMember(Name:="Taglio")>
        Public Property Taglio As ModuleCutSpec

        <DataMember(Name:="LenMM")>
        Public Property LenMM As Integer = 0

        <DataMember(Name:="WidthCutMM")>
        Public Property WidthCutMM As Integer = 0

        <DataMember(Name:="HeightCutMM")>
        Public Property HeightCutMM As Integer = 0

        Public Sub New()
            Taglio = New ModuleCutSpec()
        End Sub

    End Class

    '=========================================================
    ' TAGLI
    '=========================================================
    <DataContract>
    Public Class ModuleCutSpec

        <DataMember(Name:="Top")>
        Public Property Top As Integer = 0

        <DataMember(Name:="Right")>
        Public Property Right As Integer = 0

        <DataMember(Name:="Bottom")>
        Public Property Bottom As Integer = 0

        <DataMember(Name:="Left")>
        Public Property Left As Integer = 0

    End Class

    '=========================================================
    ' HARDWARE
    '=========================================================
    <DataContract>
    Public Class ModuleHardwareSpec

        <DataMember(Name:="FerramentaMarchioId")>
        Public Property FerramentaMarchioId As Integer = 0

        <DataMember(Name:="FerramentaModelloId")>
        Public Property FerramentaModelloId As Integer = 0

        <DataMember(Name:="SchemaFerramentaId")>
        Public Property SchemaFerramentaId As Integer = 0

        <DataMember(Name:="HandleId")>
        Public Property HandleId As Integer = 0

        <DataMember(Name:="HandleColorId")>
        Public Property HandleColorId As Integer = 0

        <DataMember(Name:="HandleHeightMM")>
        Public Property HandleHeightMM As Integer = 0

        <DataMember(Name:="CerniereCount")>
        Public Property CerniereCount As Integer = 0

        <DataMember(Name:="CerniereItems")>
        Public Property CerniereItems As List(Of HingeItemSpec)

        <DataMember(Name:="AccessoriItems")>
        Public Property AccessoriItems As List(Of HardwareAccessorySpec)

        Public Sub New()
            CerniereItems = New List(Of HingeItemSpec)()
            AccessoriItems = New List(Of HardwareAccessorySpec)()
        End Sub

    End Class

    '=========================================================
    ' CERNIERA SINGOLA
    '=========================================================
    <DataContract>
    Public Class HingeItemSpec

        <DataMember(Name:="PositionMM")>
        Public Property PositionMM As Integer = 0

        <DataMember(Name:="Tipo")>
        Public Property Tipo As String = ""

    End Class

    '=========================================================
    ' ACCESSORIO HARDWARE
    '=========================================================
    <DataContract>
    Public Class HardwareAccessorySpec

        <DataMember(Name:="AccessoryId")>
        Public Property AccessoryId As Integer = 0

        <DataMember(Name:="Tipo")>
        Public Property Tipo As String = ""

        <DataMember(Name:="PositionMM")>
        Public Property PositionMM As Integer = 0

        <DataMember(Name:="Note")>
        Public Property Note As String = ""

    End Class

    '=========================================================
    ' FEATURES
    '=========================================================
    <DataContract>
    Public Class ModuleFeaturesSpec

        <DataMember(Name:="HasScambioBattuta")>
        Public Property HasScambioBattuta As Boolean = False

        <DataMember(Name:="InglesinaEnabled")>
        Public Property InglesinaEnabled As Boolean = False

        <DataMember(Name:="InglesinaId")>
        Public Property InglesinaId As Integer = 0

        <DataMember(Name:="DKEnabled")>
        Public Property DKEnabled As Boolean = False

        <DataMember(Name:="VasistasEnabled")>
        Public Property VasistasEnabled As Boolean = False

        <DataMember(Name:="ScorrevoleEnabled")>
        Public Property ScorrevoleEnabled As Boolean = False

        <DataMember(Name:="Microventilazione")>
        Public Property Microventilazione As Boolean = False

        <DataMember(Name:="AntaRibalta")>
        Public Property AntaRibalta As Boolean = False

    End Class

    '=========================================================
    ' FILL
    '=========================================================
    <DataContract>
    Public Class ModuleFillSpec

        <DataMember(Name:="Kind")>
        Public Property Kind As Integer = CInt(FillKindV2.NONE)

        <DataMember(Name:="VetroId")>
        Public Property VetroId As Integer = 0

        <DataMember(Name:="FermavetroId")>
        Public Property FermavetroId As Integer = 0

        <DataMember(Name:="GuarnizioneId")>
        Public Property GuarnizioneId As Integer = 0

        <DataMember(Name:="PannelloId")>
        Public Property PannelloId As Integer = 0

        <DataMember(Name:="SpessorePannelloMM")>
        Public Property SpessorePannelloMM As Integer = 0

        <DataMember(Name:="HasFermavetro")>
        Public Property HasFermavetro As Boolean = False

    End Class

    '=========================================================
    ' SNAPSHOT
    '=========================================================
    <DataContract>
    Public Class ModuleSnapshotSpec

        <DataMember(Name:="ModuleWidthMM")>
        Public Property ModuleWidthMM As Integer = 0

        <DataMember(Name:="ModuleHeightMM")>
        Public Property ModuleHeightMM As Integer = 0

        <DataMember(Name:="AntaWidthMM")>
        Public Property AntaWidthMM As Integer = 0

        <DataMember(Name:="AntaHeightMM")>
        Public Property AntaHeightMM As Integer = 0

        <DataMember(Name:="LightWidthMM")>
        Public Property LightWidthMM As Integer = 0

        <DataMember(Name:="LightHeightMM")>
        Public Property LightHeightMM As Integer = 0

        <DataMember(Name:="GlassWidthMM")>
        Public Property GlassWidthMM As Integer = 0

        <DataMember(Name:="GlassHeightMM")>
        Public Property GlassHeightMM As Integer = 0

    End Class

    '=========================================================
    ' CELLA INTERNA MODULO
    ' - rappresenta il vano interno cliccabile dell'anta
    '=========================================================
    <DataContract>
    Public Class ModuleInnerCellSpec

        <DataMember(Name:="InnerCellId")>
        Public Property InnerCellId As String = ""

        <DataMember(Name:="InnerCellIndex")>
        Public Property InnerCellIndex As Integer = 0

        <DataMember(Name:="Enabled")>
        Public Property Enabled As Boolean = True

        <DataMember(Name:="Fill")>
        Public Property Fill As ModuleFillSpec

        <DataMember(Name:="Snapshot")>
        Public Property Snapshot As ModuleSnapshotSpec

        Public Sub New()
            Fill = New ModuleFillSpec()
            Snapshot = New ModuleSnapshotSpec()
        End Sub

    End Class

    '=========================================================
    ' HELPER JSON CELLE V2
    '=========================================================
    Public NotInheritable Class JsonCellsContentV2

        Private Sub New()
        End Sub

        '=====================================================
        ' JSON -> ROOT
        '=====================================================
        Public Shared Function FromJson(json As String) As CellsRoot

            If String.IsNullOrWhiteSpace(json) Then
                Return New CellsRoot()
            End If

            Try
                Dim opt As New JsonSerializerOptions()
                opt.PropertyNameCaseInsensitive = True

                Dim root As CellsRoot = JsonSerializer.Deserialize(Of CellsRoot)(json, opt)

                If root Is Nothing Then
                    root = New CellsRoot()
                End If

                NormalizeRoot(root)
                Return root

            Catch ex As Exception
                Debug.WriteLine("FromJson V2 ERROR: " & ex.Message)
                Return New CellsRoot()
            End Try

        End Function

        '=====================================================
        ' ROOT -> JSON
        '=====================================================
        Public Shared Function ToJson(root As CellsRoot) As String

            If root Is Nothing Then
                root = New CellsRoot()
            End If

            NormalizeRoot(root)

            Try
                Dim opt As New JsonSerializerOptions()
                opt.WriteIndented = False

                Return JsonSerializer.Serialize(root, opt)

            Catch ex As Exception
                Debug.WriteLine("ToJson V2 ERROR: " & ex.Message)
                Return "{""Version"":2,""Unit"":""mm"",""Items"":[]}"
            End Try

        End Function

        '=====================================================
        ' CERCA CELLA PER INDEX
        '=====================================================
        Public Shared Function GetCell(json As String, cellIndex As Integer) As CellItem

            Dim root As CellsRoot = FromJson(json)
            If root Is Nothing OrElse root.Items Is Nothing OrElse root.Items.Count = 0 Then
                Return Nothing
            End If

            For Each it As CellItem In root.Items
                If it IsNot Nothing AndAlso it.CellIndex = cellIndex Then
                    NormalizeCell(it)
                    Return it
                End If
            Next

            Return Nothing

        End Function

        '=====================================================
        ' CERCA CELLA PER GUID
        '=====================================================
        Public Shared Function GetCellByGuid(json As String, cellGuid As String) As CellItem

            If String.IsNullOrWhiteSpace(cellGuid) Then Return Nothing

            Dim root As CellsRoot = FromJson(json)
            If root Is Nothing OrElse root.Items Is Nothing OrElse root.Items.Count = 0 Then
                Return Nothing
            End If

            For Each it As CellItem In root.Items
                If it IsNot Nothing AndAlso
                   String.Equals(it.CellGuid, cellGuid, StringComparison.OrdinalIgnoreCase) Then
                    NormalizeCell(it)
                    Return it
                End If
            Next

            Return Nothing

        End Function

        '=====================================================
        ' CREA ROOT VUOTO
        '=====================================================
        Public Shared Function CreateEmpty() As CellsRoot
            Return New CellsRoot()
        End Function

        '=====================================================
        ' CREA CELLA BASE
        '=====================================================
        Public Shared Function CreateDefaultCell(cellIndex As Integer) As CellItem

            Dim it As New CellItem()

            it.CellIndex = cellIndex
            it.CellGuid = "CELL-" & cellIndex.ToString("0000")
            it.Kind = CInt(CellKindV2.SCHEMA)
            it.Material = CInt(CellMaterialKindV2.NONE)
            it.Enabled = True

            it.Meta = New CellMeta()
            it.Schema = New CellSchema()

            it.Schema.SchemaType = CInt(SchemaTypeV2.ANTE)
            it.Schema.LayoutMode = CInt(LayoutModeV2.VERTICAL_SPLIT)
            it.Schema.ModuleCount = 1
            it.Schema.EqualSize = True

            Dim m As CellModule = CreateDefaultModule(0)
            it.Schema.Modules.Add(m)

            NormalizeCell(it)
            Return it

        End Function

        '=====================================================
        ' CREA MODULO BASE
        '=====================================================
        Public Shared Function CreateDefaultModule(moduleIndex As Integer) As CellModule

            Dim m As New CellModule()

            m.ModuleId = "MOD-" & moduleIndex.ToString("0000")
            m.ModuleIndex = moduleIndex
            m.Enabled = True
            m.Role = CInt(ModuleRoleV2.ANTA)
            m.IsPrimary = (moduleIndex = 0)
            m.IsSecondary = (moduleIndex > 0)

            m.Split.SizeMode = CInt(SizeModeV2.RATIO)
            m.Split.Ratio = 1.0R
            m.Split.WidthMM = 0
            m.Split.HeightMM = 0

            m.Opening.Type = CInt(OpeningTypeV2.BATTENTE)
            m.Opening.SubType = 0
            m.Opening.ManoDestra = False
            m.Opening.HingeSide = CInt(HingeSideV2.LEFT)
            m.Opening.HandleSide = CInt(HandleSideV2.RIGHT)
            m.Opening.OpeningDirection = CInt(OpeningDirectionV2.INTERNAL)
            m.Opening.OpeningInside = True

            m.Profiles.Anta.Enabled = True
            m.Profiles.Anta.ProfileRole = CInt(ProfileRoleV2.ANTA)
            m.Profiles.Anta.MeasureMode = CInt(MeasureModeV2.AUTO_DB)
            m.Profiles.Anta.SourceTable = "ProfiliTecnici_Misure"
            m.Profiles.Anta.Taglio.Top = 45
            m.Profiles.Anta.Taglio.Right = 45
            m.Profiles.Anta.Taglio.Bottom = 45
            m.Profiles.Anta.Taglio.Left = 45

            m.Profiles.ScambioBattuta.ProfileRole = CInt(ProfileRoleV2.SCAMBIO_BATTUTA)
            m.Profiles.ScambioBattuta.MeasureMode = CInt(MeasureModeV2.AUTO_DB)
            m.Profiles.ScambioBattuta.SourceTable = "ProfiliTecnici_Misure"

            m.Profiles.Fermavetro.ProfileRole = CInt(ProfileRoleV2.FERMAVETRO)
            m.Profiles.Fermavetro.MeasureMode = CInt(MeasureModeV2.AUTO_DB)
            m.Profiles.Fermavetro.SourceTable = "ProfiliTecnici_Misure"

            m.Profiles.GuarnizioneInterna.ProfileRole = CInt(ProfileRoleV2.GUARNIZIONE_INTERNA)
            m.Profiles.GuarnizioneInterna.MeasureMode = CInt(MeasureModeV2.AUTO_DB)
            m.Profiles.GuarnizioneInterna.SourceTable = "ProfiliTecnici_Misure"

            m.Profiles.GuarnizioneEsterna.ProfileRole = CInt(ProfileRoleV2.GUARNIZIONE_ESTERNA)
            m.Profiles.GuarnizioneEsterna.MeasureMode = CInt(MeasureModeV2.AUTO_DB)
            m.Profiles.GuarnizioneEsterna.SourceTable = "ProfiliTecnici_Misure"

            m.Profiles.Rinforzo.ProfileRole = CInt(ProfileRoleV2.RINFORZO)
            m.Profiles.Rinforzo.MeasureMode = CInt(MeasureModeV2.AUTO_DB)
            m.Profiles.Rinforzo.SourceTable = "ProfiliTecnici_Misure"
            m.Profiles.Rinforzo.Taglio.Top = 90
            m.Profiles.Rinforzo.Taglio.Right = 90
            m.Profiles.Rinforzo.Taglio.Bottom = 90
            m.Profiles.Rinforzo.Taglio.Left = 90

            m.Hardware.HandleHeightMM = 0
            m.Hardware.CerniereCount = 0

            m.Features.HasScambioBattuta = False
            m.Features.InglesinaEnabled = False
            m.Features.InglesinaId = 0
            m.Features.DKEnabled = False
            m.Features.VasistasEnabled = False
            m.Features.ScorrevoleEnabled = False
            m.Features.Microventilazione = False
            m.Features.AntaRibalta = False

            m.Fill.Kind = CInt(FillKindV2.NONE)
            m.Fill.VetroId = 0
            m.Fill.FermavetroId = 0
            m.Fill.GuarnizioneId = 0
            m.Fill.PannelloId = 0
            m.Fill.SpessorePannelloMM = 0
            m.Fill.HasFermavetro = False

            '=====================================================
            ' CREA CELLA INTERNA MODULO (vetro / pannello)
            '=====================================================
            If m.InnerCells Is Nothing Then
                m.InnerCells = New List(Of ModuleInnerCellSpec)()
            End If

            If m.InnerCells.Count = 0 Then

                Dim inner As New ModuleInnerCellSpec()

                inner.InnerCellIndex = 0
                inner.InnerCellId = "ICELL-" & moduleIndex.ToString("0000")
                inner.Enabled = True

                m.InnerCells.Add(inner)

            End If

            NormalizeModule(m)
            Return m

        End Function

        '=====================================================
        ' AGGIUNGE O SOSTITUISCE CELLA
        '=====================================================
        Public Shared Function UpsertCell(json As String, cell As CellItem) As String

            Dim root As CellsRoot = FromJson(json)
            If root Is Nothing Then root = New CellsRoot()
            If root.Items Is Nothing Then root.Items = New List(Of CellItem)()
            If cell Is Nothing Then Return ToJson(root)

            NormalizeCell(cell)

            For i As Integer = 0 To root.Items.Count - 1
                Dim it As CellItem = root.Items(i)
                If it IsNot Nothing AndAlso it.CellIndex = cell.CellIndex Then
                    root.Items(i) = cell
                    Return ToJson(root)
                End If
            Next

            root.Items.Add(cell)
            Return ToJson(root)

        End Function

        '=====================================================
        ' RIMUOVE CELLA PER INDEX
        '=====================================================
        Public Shared Function RemoveCell(json As String, cellIndex As Integer) As String

            Dim root As CellsRoot = FromJson(json)
            If root Is Nothing OrElse root.Items Is Nothing Then
                Return ToJson(New CellsRoot())
            End If

            For i As Integer = root.Items.Count - 1 To 0 Step -1
                Dim it As CellItem = root.Items(i)
                If it IsNot Nothing AndAlso it.CellIndex = cellIndex Then
                    root.Items.RemoveAt(i)
                End If
            Next

            Return ToJson(root)

        End Function

        '=====================================================
        ' NORMALIZZA ROOT
        '=====================================================
        Public Shared Sub NormalizeRoot(root As CellsRoot)

            If root Is Nothing Then Exit Sub

            If root.Version <= 0 Then root.Version = 2
            If String.IsNullOrWhiteSpace(root.Unit) Then root.Unit = "mm"

            If root.Items Is Nothing Then
                root.Items = New List(Of CellItem)()
            End If

            For Each it As CellItem In root.Items
                NormalizeCell(it)
            Next

        End Sub

        '=====================================================
        ' NORMALIZZA CELLA
        '=====================================================
        Public Shared Sub NormalizeCell(it As CellItem)

            If it Is Nothing Then Exit Sub

            it.Enabled = True

            If it.ElementType Is Nothing Then it.ElementType = ""

            If it.Meta Is Nothing Then it.Meta = New CellMeta()
            If it.Schema Is Nothing Then it.Schema = New CellSchema()

            If String.IsNullOrWhiteSpace(it.CellGuid) Then
                it.CellGuid = "CELL-" & it.CellIndex.ToString("0000")
            End If

            If it.Schema.Modules Is Nothing Then
                it.Schema.Modules = New List(Of CellModule)()
            End If

            If it.Schema.ModuleCount < 0 Then it.Schema.ModuleCount = 0

            For i As Integer = 0 To it.Schema.Modules.Count - 1
                Dim m As CellModule = it.Schema.Modules(i)

                If m Is Nothing Then
                    m = CreateDefaultModule(i)
                    it.Schema.Modules(i) = m
                End If

                NormalizeModule(m)

                If m.ModuleIndex < 0 Then m.ModuleIndex = i

                If String.IsNullOrWhiteSpace(m.ModuleId) Then
                    m.ModuleId = "MOD-" & i.ToString("0000")
                End If
            Next

            If it.Schema.ModuleCount = 0 Then
                it.Schema.ModuleCount = it.Schema.Modules.Count
            End If

        End Sub

        '=====================================================
        ' NORMALIZZA MODULO
        '=====================================================
        Public Shared Sub NormalizeModule(m As CellModule)

            If m Is Nothing Then Exit Sub

            '=====================================================
            ' Per ora tutti i moduli devono essere attivi
            '=====================================================
            m.Enabled = True

            If m.Split Is Nothing Then m.Split = New ModuleSplitSpec()
            If m.Opening Is Nothing Then m.Opening = New ModuleOpeningSpec()
            If m.Profiles Is Nothing Then m.Profiles = New ModuleProfilesSpec()
            If m.Hardware Is Nothing Then m.Hardware = New ModuleHardwareSpec()
            If m.Features Is Nothing Then m.Features = New ModuleFeaturesSpec()
            If m.Fill Is Nothing Then m.Fill = New ModuleFillSpec()
            If m.Snapshot Is Nothing Then m.Snapshot = New ModuleSnapshotSpec()

            '=====================================================
            ' InnerCells
            '=====================================================
            If m.InnerCells Is Nothing Then
                m.InnerCells = New List(Of ModuleInnerCellSpec)()
            End If

            If m.Profiles.Anta Is Nothing Then m.Profiles.Anta = New ModuleProfileRef()
            If m.Profiles.ScambioBattuta Is Nothing Then m.Profiles.ScambioBattuta = New ModuleProfileRef()
            If m.Profiles.Fermavetro Is Nothing Then m.Profiles.Fermavetro = New ModuleProfileRef()
            If m.Profiles.GuarnizioneInterna Is Nothing Then m.Profiles.GuarnizioneInterna = New ModuleProfileRef()
            If m.Profiles.GuarnizioneEsterna Is Nothing Then m.Profiles.GuarnizioneEsterna = New ModuleProfileRef()
            If m.Profiles.Rinforzo Is Nothing Then m.Profiles.Rinforzo = New ModuleProfileRef()
            If m.Profiles.Accessori Is Nothing Then m.Profiles.Accessori = New List(Of ModuleProfileRef)()

            NormalizeProfileRef(m.Profiles.Anta, CInt(ProfileRoleV2.ANTA))
            NormalizeProfileRef(m.Profiles.ScambioBattuta, CInt(ProfileRoleV2.SCAMBIO_BATTUTA))
            NormalizeProfileRef(m.Profiles.Fermavetro, CInt(ProfileRoleV2.FERMAVETRO))
            NormalizeProfileRef(m.Profiles.GuarnizioneInterna, CInt(ProfileRoleV2.GUARNIZIONE_INTERNA))
            NormalizeProfileRef(m.Profiles.GuarnizioneEsterna, CInt(ProfileRoleV2.GUARNIZIONE_ESTERNA))
            NormalizeProfileRef(m.Profiles.Rinforzo, CInt(ProfileRoleV2.RINFORZO))

            If m.Hardware.CerniereItems Is Nothing Then
                m.Hardware.CerniereItems = New List(Of HingeItemSpec)()
            End If

            If m.Hardware.AccessoriItems Is Nothing Then
                m.Hardware.AccessoriItems = New List(Of HardwareAccessorySpec)()
            End If

        End Sub

        '=====================================================
        ' NORMALIZZA PROFILO
        '=====================================================
        Public Shared Sub NormalizeProfileRef(p As ModuleProfileRef, profileRole As Integer)

            If p Is Nothing Then Exit Sub

            If p.Taglio Is Nothing Then p.Taglio = New ModuleCutSpec()

            If p.ProfileRole <= 0 Then p.ProfileRole = profileRole
            If p.MeasureMode < 0 Then p.MeasureMode = CInt(MeasureModeV2.AUTO_DB)

        End Sub
        '=====================================================
        ' CREA SCHEMA ANTE SU UNA CELLA
        ' - anta singola o doppia
        '=====================================================
        Public Shared Function SetCellAsAnteSchema(json As String,
                                                   cellIndex As Integer,
                                                   moduleCount As Integer) As String

            Dim root As CellsRoot = FromJson(json)
            If root Is Nothing Then root = New CellsRoot()

            Dim cell As CellItem = Nothing

            For Each it As CellItem In root.Items
                If it IsNot Nothing AndAlso it.CellIndex = cellIndex Then
                    cell = it
                    Exit For
                End If
            Next

            If cell Is Nothing Then
                cell = CreateDefaultCell(cellIndex)
                root.Items.Add(cell)
            End If

            NormalizeCell(cell)

            cell.Kind = CInt(CellKindV2.SCHEMA)
            cell.Enabled = True

            If cell.Schema Is Nothing Then
                cell.Schema = New CellSchema()
            End If

            cell.Schema.SchemaType = CInt(SchemaTypeV2.ANTE)
            cell.Schema.LayoutMode = CInt(LayoutModeV2.VERTICAL_SPLIT)
            cell.Schema.EqualSize = True
            cell.Schema.ModuleCount = Math.Max(1, moduleCount)

            cell.Schema.Modules.Clear()

            For i As Integer = 0 To cell.Schema.ModuleCount - 1

                Dim m As CellModule = CreateDefaultModule(i)

                m.Role = CInt(ModuleRoleV2.ANTA)
                m.IsPrimary = (i = 0)
                m.IsSecondary = (i > 0)

                m.Split.SizeMode = CInt(SizeModeV2.RATIO)
                m.Split.Ratio = 1.0R

                '---------------------------------------------
                ' Apertura base
                '---------------------------------------------
                m.Opening.Type = CInt(OpeningTypeV2.DK)
                m.Opening.OpeningDirection = CInt(OpeningDirectionV2.INTERNAL)
                m.Opening.OpeningInside = True

                If moduleCount = 1 Then
                    m.Opening.HingeSide = CInt(HingeSideV2.RIGHT)
                    m.Opening.HandleSide = CInt(HandleSideV2.LEFT)
                    m.Opening.ManoDestra = True
                    m.Features.HasScambioBattuta = False

                ElseIf moduleCount = 2 Then
                    If i = 0 Then
                        ' anta sinistra
                        m.Opening.HingeSide = CInt(HingeSideV2.LEFT)
                        m.Opening.HandleSide = CInt(HandleSideV2.RIGHT)
                        m.Opening.ManoDestra = False
                        m.Features.HasScambioBattuta = False
                    Else
                        ' anta destra
                        m.Opening.HingeSide = CInt(HingeSideV2.RIGHT)
                        m.Opening.HandleSide = CInt(HandleSideV2.LEFT)
                        m.Opening.ManoDestra = True
                        m.Features.HasScambioBattuta = True
                    End If
                End If

                '---------------------------------------------
                ' Fill del modulo
                ' - qui nascerà poi il vetro cliccabile
                '---------------------------------------------
                m.Fill.Kind = CInt(FillKindV2.NONE)
                m.Fill.VetroId = 0
                m.Fill.FermavetroId = 0
                m.Fill.GuarnizioneId = 0
                m.Fill.PannelloId = 0
                m.Fill.SpessorePannelloMM = 0
                m.Fill.HasFermavetro = False

                NormalizeModule(m)
                cell.Schema.Modules.Add(m)
            Next

            NormalizeRoot(root)
            Return ToJson(root)

        End Function

    End Class

End Namespace