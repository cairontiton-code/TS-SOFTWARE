Option Strict On
Imports System.Data.SQLite
Imports System.Globalization

'=========================================================
' CLASSE: CatalogoRepository
'---------------------------------------------------------
' SCOPO:
' - Legge i TEMPLATE dalla tabella FormeCatalogo
' - Restituisce un ModelloElemento COMPLETO
'=========================================================
Public Class CatalogoRepository

    Private ReadOnly _connStr As String

    Public Sub New(connStr As String)
        _connStr = connStr
    End Sub

    Public Function CaricaTemplateDaElementoId(elementoId As String) As ModelloElemento

        If String.IsNullOrWhiteSpace(elementoId) Then Return Nothing

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT *
FROM FormeCatalogo
WHERE elemento_id = @id
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@id", elementoId)

                Using rd As SQLiteDataReader = cmd.ExecuteReader()
                    If Not rd.Read() Then Return Nothing

                    Dim m As New ModelloElemento()

                    '=========================
                    ' IDENTITÀ / META
                    '=========================
                    m.ElementoId = NzStr(GetValueSafe(rd, "elemento_id"))
                    m.CodiceElemento = NzStr(GetValueSafe(rd, "codice_elemento"))
                    m.Descrizione = NzStr(GetValueSafe(rd, "descrizione"))
                    m.Posizione = NzInt(GetValueSafe(rd, "posizione"))
                    m.Stato = NzStr(GetValueSafe(rd, "stato"))
                    m.Versione = NzInt(GetValueSafe(rd, "versione"))

                    '=========================
                    ' CLASSE / FORMA
                    '=========================
                    m.ClasseId = NzInt(GetValueSafe(rd, "classe_id"))
                    m.FormaId = NzInt(GetValueSafe(rd, "forma_id"))
                    m.ClasseNome = NzStr(GetValueSafe(rd, "classe_nome"))
                    m.TipoNome = NzStr(GetValueSafe(rd, "forma_nome"))

                    '=========================
                    ' MISURE BASE
                    '=========================
                    m.LarghezzaMM = NzInt(GetValueSafe(rd, "larghezza_mm"))
                    m.AltezzaMM = NzInt(GetValueSafe(rd, "altezza_mm"))
                    m.Quantita = Math.Max(1, NzInt(GetValueSafe(rd, "quantita")))

                    '=========================
                    ' SISTEMA / PROFILI
                    '=========================
                    m.MarchioProfiloId = NzInt(GetValueSafe(rd, "marchio_profilo_id"))
                    m.SistemaId = NzInt(GetValueSafe(rd, "sistema_id"))
                    m.TelaioProfiloId = NzInt(GetValueSafe(rd, "telaio_profilo_id"))

                    '-------------------------------------------------
                    ' ANTA: profilo generale + tipo anta + lati anta
                    '-------------------------------------------------
                    m.AntaProfiloId = NzInt(GetValueSafe(rd, "anta_profilo_id"))
                    m.FormaTypeAnta = NzInt(GetValueSafe(rd, "forma_type_anta"))
                    m.TopProfiloAntaId = NzInt(GetValueSafe(rd, "top_profilo_anta_id"))
                    m.RightProfiloAntaId = NzInt(GetValueSafe(rd, "right_profilo_anta_id"))
                    m.BottomProfiloAntaId = NzInt(GetValueSafe(rd, "bottom_profilo_anta_id"))
                    m.LeftProfiloAntaId = NzInt(GetValueSafe(rd, "left_profilo_anta_id"))

                    '-------------------------------------------------
                    ' SCAMBIO BATTUTA
                    '-------------------------------------------------
                    m.ScambioBattutaProfiloId = NzInt(GetValueSafe(rd, "scambio_battuta_profilo_id"))
                    m.ScambioBattutaFormaType = NzInt(GetValueSafe(rd, "scambio_battuta_forma_type"))

                    '-------------------------------------------------
                    ' FRAME TYPE
                    '-------------------------------------------------
                    m.FrameTypeId = NzInt(GetValueSafe(rd, "frame_type"))

                    '=========================
                    ' PROFILI TELAIO PER LATO
                    '=========================
                    m.TopMode = NzInt(GetValueSafe(rd, "top_mode"))
                    m.TopProfiloId = NzInt(GetValueSafe(rd, "top_profilo_id"))

                    m.BottomMode = NzInt(GetValueSafe(rd, "bottom_mode"))
                    m.BottomProfiloId = NzInt(GetValueSafe(rd, "bottom_profilo_id"))

                    m.LeftMode = NzInt(GetValueSafe(rd, "left_mode"))
                    m.LeftProfiloId = NzInt(GetValueSafe(rd, "left_profilo_id"))

                    m.RightMode = NzInt(GetValueSafe(rd, "right_mode"))
                    m.RightProfiloId = NzInt(GetValueSafe(rd, "right_profilo_id"))

                    '=========================
                    ' TAGLIO ZETA (mm) - TEMPLATE
                    '=========================
                    m.TaglioZetaTopMM = NzIntDefault(GetValueSafe(rd, "taglio_zeta_top_mm"), -1)
                    m.TaglioZetaRightMM = NzIntDefault(GetValueSafe(rd, "taglio_zeta_right_mm"), -1)
                    m.TaglioZetaBottomMM = NzIntDefault(GetValueSafe(rd, "taglio_zeta_bottom_mm"), -1)
                    m.TaglioZetaLeftMM = NzIntDefault(GetValueSafe(rd, "taglio_zeta_left_mm"), -1)

                    '=========================
                    ' COLORI / FINITURE
                    '=========================
                    m.ColoreInternoId = NzInt(GetValueSafe(rd, "colore_interno_id"))
                    m.ColoreEsternoId = NzInt(GetValueSafe(rd, "colore_esterno_id"))
                    m.FinituraId = NzInt(GetValueSafe(rd, "finitura_id"))
                    m.GuarnizioneId = NzInt(GetValueSafe(rd, "guarnizione_id"))

                    '=========================
                    ' VETRO / FERRAMENTA
                    '=========================
                    m.VetroDefaultId = NzInt(GetValueSafe(rd, "vetro_default_id"))
                    m.FerramentaMarchioId = NzInt(GetValueSafe(rd, "ferramenta_marchio_id"))
                    m.FerramentaModelloId = NzInt(GetValueSafe(rd, "ferramenta_modello_id"))
                    m.ManigliaId = NzInt(GetValueSafe(rd, "maniglia_id"))
                    m.ManigliaColoreId = NzInt(GetValueSafe(rd, "maniglia_colore_id"))

                    '=========================
                    ' JSON ACCOPPIATORI (template)
                    '=========================
                    m.AccTopJson = NzStr(GetValueSafe(rd, "acc_top_json"))
                    m.AccRightJson = NzStr(GetValueSafe(rd, "acc_right_json"))
                    m.AccBottomJson = NzStr(GetValueSafe(rd, "acc_bottom_json"))
                    m.AccLeftJson = NzStr(GetValueSafe(rd, "acc_left_json"))

                    '=========================
                    ' JSON SHAPE / DIVISIONI / CELLE
                    ' IMPORTANTISSIMO:
                    ' - nel tuo DB le divisioni sono dentro shape_json
                    ' - quindi DivisioniJson prende shape_json
                    '=========================
                    Dim shape As String = NzStr(GetValueSafe(rd, "shape_json"))
                    Dim cells As String = NzStr(GetValueSafe(rd, "cells_json"))

                    If String.IsNullOrWhiteSpace(shape) Then shape = "{}"
                    If cells Is Nothing Then cells = ""

                    '=====================================================
                    ' FIX TS_SOFTWARE
                    ' nel DB le divisioni sono salvate in shape_json
                    '=====================================================
                    m.ShapeJson = shape
                    m.DivisioniJson = shape

                    m.CellsJson = cells
                    '=========================
                    ' EXTRA
                    '=========================
                    m.NoteTecniche = NzStr(GetValueSafe(rd, "note_tecniche"))
                    m.NoteCommerciali = NzStr(GetValueSafe(rd, "note_commerciali"))
                    m.PrezzoBase = NzDecimal(GetValueSafe(rd, "prezzo_base"))
                    m.ScontoPercento = NzDecimal(GetValueSafe(rd, "sconto_percento"))

                    '=========================
                    ' FALLBACK DI SICUREZZA
                    '=========================
                    If String.IsNullOrWhiteSpace(m.ShapeJson) Then m.ShapeJson = "{}"
                    If String.IsNullOrWhiteSpace(m.DivisioniJson) Then m.DivisioniJson = ""
                    If m.CellsJson Is Nothing Then m.CellsJson = ""

                    If m.FormaTypeAnta <= 0 Then m.FormaTypeAnta = 1
                    If m.ScambioBattutaFormaType <= 0 Then m.ScambioBattutaFormaType = 1

                    Return m
                End Using
            End Using
        End Using

    End Function

    '=========================================================
    ' SAFE ACCESS: colonna può mancare / essere NULL
    '=========================================================
    Private Function GetValueSafe(rd As SQLiteDataReader, colName As String) As Object
        Dim idx As Integer = GetOrdinalSafe(rd, colName)
        If idx < 0 Then Return Nothing
        If rd.IsDBNull(idx) Then Return Nothing
        Return rd.GetValue(idx)
    End Function

    Private Function GetOrdinalSafe(rd As SQLiteDataReader, colName As String) As Integer
        For i As Integer = 0 To rd.FieldCount - 1
            If String.Equals(rd.GetName(i), colName, StringComparison.OrdinalIgnoreCase) Then
                Return i
            End If
        Next
        Return -1
    End Function

    '=========================================================
    ' HELPERS "NZ"
    '=========================================================
    Private Function NzInt(v As Object) As Integer
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0
        Dim s As String = Convert.ToString(v, CultureInfo.InvariantCulture)
        If String.IsNullOrWhiteSpace(s) Then Return 0
        Dim n As Integer
        If Integer.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, n) Then Return n
        Return 0
    End Function

    '=========================================================
    ' NZ INT con default personalizzato
    '=========================================================
    Private Function NzIntDefault(v As Object, defaultValue As Integer) As Integer
        If v Is Nothing OrElse v Is DBNull.Value Then Return defaultValue
        Dim s As String = Convert.ToString(v, CultureInfo.InvariantCulture)
        If String.IsNullOrWhiteSpace(s) Then Return defaultValue
        Dim n As Integer
        If Integer.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, n) Then Return n
        Return defaultValue
    End Function

    Private Function NzStr(v As Object) As String
        If v Is Nothing OrElse v Is DBNull.Value Then Return ""
        Return Convert.ToString(v, CultureInfo.InvariantCulture)
    End Function

    Private Function NzDecimal(v As Object) As Decimal
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0D
        Dim s As String = Convert.ToString(v, CultureInfo.InvariantCulture)
        If String.IsNullOrWhiteSpace(s) Then Return 0D
        Dim d As Decimal
        If Decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, d) Then Return d
        Return 0D
    End Function

End Class