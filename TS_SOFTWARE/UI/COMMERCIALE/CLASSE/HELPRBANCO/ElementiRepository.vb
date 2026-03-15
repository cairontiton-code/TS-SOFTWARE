Option Strict On
Imports System.Data.SQLite
Imports System.Globalization

'=========================================================
' CLASSE: ElementiRepository
'---------------------------------------------------------
' SCOPO:
' - Carica/Salva ModelloElemento nella tabella ElementiInLavorazione
' - 1 riga per UTENTE (id_usuario) + elemento_id
' - UI non fa SQL
'=========================================================
Public Class ElementiRepository

    Private ReadOnly _connStr As String

    Public Sub New(connStr As String)
        _connStr = connStr
    End Sub

    '=========================================================
    ' SALVA (UPSERT)
    '---------------------------------------------------------
    ' REGOLA:
    ' - Chiave = (id_usuario, elemento_id)
    ' - updated_at aggiornato sempre a datetime('now')
    '
    ' IMPORTANTISSIMO:
    ' - Prima di salvare: normalizza il modello
    '   così le variabili sono già "giuste" in RAM
    '=========================================================
    Public Sub Salva(idUsuario As String, m As ModelloElemento)

        If String.IsNullOrWhiteSpace(idUsuario) Then Throw New ArgumentException("idUsuario mancante.", NameOf(idUsuario))
        If m Is Nothing Then Throw New ArgumentNullException(NameOf(m))
        If String.IsNullOrWhiteSpace(m.ElementoId) Then Throw New ArgumentException("ElementoId mancante.", NameOf(m))

        ' STEP 1: aggiorna/normalizza le variabili IN MEMORIA
        NormalizzaPrimaDiSalvare(m)

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
    INSERT INTO ElementiInLavorazione (
        id_usuario, elemento_id,

        classe_id, classe_nome,
        forma_id, forma_nome,

        codice_elemento, descrizione,
        posizione, stato, versione,

        larghezza_mm, altezza_mm, quantita,

        marchio_profilo_id, sistema_id, telaio_profilo_id, anta_profilo_id,
        forma_type_anta,
        top_profilo_anta_id, right_profilo_anta_id, bottom_profilo_anta_id, left_profilo_anta_id,
        scambio_battuta_profilo_id,
        frame_type,

        top_mode, top_profilo_id,
        bottom_mode, bottom_profilo_id,
        left_mode, left_profilo_id,
        right_mode, right_profilo_id,

        taglio_zeta_top_mm, taglio_zeta_right_mm,
        taglio_zeta_bottom_mm, taglio_zeta_left_mm,

        colore_interno_id, colore_esterno_id, finitura_id, guarnizione_id,

        vetro_default_id,
        ferramenta_marchio_id, ferramenta_modello_id,
        maniglia_id, maniglia_colore_id,

        shape_json, cells_json,

        note_tecniche, note_commerciali,
        prezzo_base, sconto_percento,

        updated_at
    )
    VALUES (
        @usr, @eid,

        @cid, @cn,
        @fid, @fn,

        @cod, @desc,
        @pos, @st, @ver,

        @L, @H, @q,

        @mar, @sis, @tel, @ant,
        @fta,
        @tpai, @rpai, @bpai, @lpai,
        @sbpid,
        @ftid,

        @tm, @tpid,
        @bm, @bpid,
        @lm, @lpid,
        @rm, @rpid,

        @tzt, @tzr,
        @tzb, @tzl,

        @ci, @ce, @fin, @gua,

        @vd,
        @fm, @fmod,
        @mid, @mcol,

        @sj, @cj,

        @nt, @nc,
        @pb, @sp,

        datetime('now')
    )
    ON CONFLICT(id_usuario, elemento_id) DO UPDATE SET

        classe_id = excluded.classe_id,
        classe_nome = excluded.classe_nome,
        forma_id = excluded.forma_id,
        forma_nome = excluded.forma_nome,

        codice_elemento = excluded.codice_elemento,
        descrizione = excluded.descrizione,
        posizione = excluded.posizione,
        stato = excluded.stato,
        versione = excluded.versione,

        larghezza_mm = excluded.larghezza_mm,
        altezza_mm = excluded.altezza_mm,
        quantita = excluded.quantita,

        marchio_profilo_id = excluded.marchio_profilo_id,
        sistema_id = excluded.sistema_id,
        telaio_profilo_id = excluded.telaio_profilo_id,
        anta_profilo_id = excluded.anta_profilo_id,
        forma_type_anta = excluded.forma_type_anta,
        top_profilo_anta_id = excluded.top_profilo_anta_id,
        right_profilo_anta_id = excluded.right_profilo_anta_id,
        bottom_profilo_anta_id = excluded.bottom_profilo_anta_id,
        left_profilo_anta_id = excluded.left_profilo_anta_id,
        scambio_battuta_profilo_id = excluded.scambio_battuta_profilo_id,
        frame_type = excluded.frame_type,

        top_mode = excluded.top_mode,
        top_profilo_id = excluded.top_profilo_id,
        bottom_mode = excluded.bottom_mode,
        bottom_profilo_id = excluded.bottom_profilo_id,
        left_mode = excluded.left_mode,
        left_profilo_id = excluded.left_profilo_id,
        right_mode = excluded.right_mode,
        right_profilo_id = excluded.right_profilo_id,

        taglio_zeta_top_mm = excluded.taglio_zeta_top_mm,
        taglio_zeta_right_mm = excluded.taglio_zeta_right_mm,
        taglio_zeta_bottom_mm = excluded.taglio_zeta_bottom_mm,
        taglio_zeta_left_mm = excluded.taglio_zeta_left_mm,

        colore_interno_id = excluded.colore_interno_id,
        colore_esterno_id = excluded.colore_esterno_id,
        finitura_id = excluded.finitura_id,
        guarnizione_id = excluded.guarnizione_id,

        vetro_default_id = excluded.vetro_default_id,
        ferramenta_marchio_id = excluded.ferramenta_marchio_id,
        ferramenta_modello_id = excluded.ferramenta_modello_id,
        maniglia_id = excluded.maniglia_id,
        maniglia_colore_id = excluded.maniglia_colore_id,

        shape_json = excluded.shape_json,
        cells_json = excluded.cells_json,

        note_tecniche = excluded.note_tecniche,
        note_commerciali = excluded.note_commerciali,
        prezzo_base = excluded.prezzo_base,
        sconto_percento = excluded.sconto_percento,

        updated_at = datetime('now');", conn)

                '========================
                ' CHIAVI
                '========================
                cmd.Parameters.AddWithValue("@usr", idUsuario)
                cmd.Parameters.AddWithValue("@eid", m.ElementoId)

                '========================
                ' CLASSE / FORMA
                '========================
                cmd.Parameters.AddWithValue("@cid", m.ClasseId)
                cmd.Parameters.AddWithValue("@cn", If(m.ClasseNome, ""))

                cmd.Parameters.AddWithValue("@fid", m.FormaId)
                cmd.Parameters.AddWithValue("@fn", If(m.TipoNome, "")) ' nel modello = TipoNome, nel DB = forma_nome

                '========================
                ' DESCRITTIVI
                '========================
                cmd.Parameters.AddWithValue("@cod", If(m.CodiceElemento, ""))
                cmd.Parameters.AddWithValue("@desc", If(m.Descrizione, ""))
                cmd.Parameters.AddWithValue("@pos", m.Posizione)
                cmd.Parameters.AddWithValue("@st", If(String.IsNullOrWhiteSpace(m.Stato), "BOZZA", m.Stato))
                cmd.Parameters.AddWithValue("@ver", If(m.Versione <= 0, 1, m.Versione))

                '========================
                ' MISURE
                '========================
                cmd.Parameters.AddWithValue("@L", m.LarghezzaMM)
                cmd.Parameters.AddWithValue("@H", m.AltezzaMM)
                cmd.Parameters.AddWithValue("@q", Math.Max(1, m.Quantita))

                '========================
                ' SISTEMA / PROFILI
                '========================
                cmd.Parameters.AddWithValue("@mar", m.MarchioProfiloId)
                cmd.Parameters.AddWithValue("@sis", m.SistemaId)
                cmd.Parameters.AddWithValue("@tel", m.TelaioProfiloId)

                '========================
                ' ANTA
                '========================
                cmd.Parameters.AddWithValue("@ant", m.AntaProfiloId)
                cmd.Parameters.AddWithValue("@fta", m.FormaTypeAnta)
                cmd.Parameters.AddWithValue("@tpai", m.TopProfiloAntaId)
                cmd.Parameters.AddWithValue("@rpai", m.RightProfiloAntaId)
                cmd.Parameters.AddWithValue("@bpai", m.BottomProfiloAntaId)
                cmd.Parameters.AddWithValue("@lpai", m.LeftProfiloAntaId)
                cmd.Parameters.AddWithValue("@sbpid", m.ScambioBattutaProfiloId)

                cmd.Parameters.AddWithValue("@ftid", m.FrameTypeId)

                '========================
                ' LATI TELAIO
                '========================
                cmd.Parameters.AddWithValue("@tm", m.TopMode)
                cmd.Parameters.AddWithValue("@tpid", m.TopProfiloId)
                cmd.Parameters.AddWithValue("@bm", m.BottomMode)
                cmd.Parameters.AddWithValue("@bpid", m.BottomProfiloId)
                cmd.Parameters.AddWithValue("@lm", m.LeftMode)
                cmd.Parameters.AddWithValue("@lpid", m.LeftProfiloId)
                cmd.Parameters.AddWithValue("@rm", m.RightMode)
                cmd.Parameters.AddWithValue("@rpid", m.RightProfiloId)

                '========================
                ' TAGLIO ZETA (mm)
                '========================
                cmd.Parameters.AddWithValue("@tzt", m.TaglioZetaTopMM)
                cmd.Parameters.AddWithValue("@tzr", m.TaglioZetaRightMM)
                cmd.Parameters.AddWithValue("@tzb", m.TaglioZetaBottomMM)
                cmd.Parameters.AddWithValue("@tzl", m.TaglioZetaLeftMM)

                '========================
                ' COLORI / FINITURE
                '========================
                cmd.Parameters.AddWithValue("@ci", m.ColoreInternoId)
                cmd.Parameters.AddWithValue("@ce", m.ColoreEsternoId)
                cmd.Parameters.AddWithValue("@fin", m.FinituraId)
                cmd.Parameters.AddWithValue("@gua", m.GuarnizioneId)

                '========================
                ' VETRO / FERRAMENTA / MANIGLIA
                '========================
                cmd.Parameters.AddWithValue("@vd", m.VetroDefaultId)
                cmd.Parameters.AddWithValue("@fm", m.FerramentaMarchioId)
                cmd.Parameters.AddWithValue("@fmod", m.FerramentaModelloId)
                cmd.Parameters.AddWithValue("@mid", m.ManigliaId)
                cmd.Parameters.AddWithValue("@mcol", m.ManigliaColoreId)

                '========================
                ' JSON
                '========================
                cmd.Parameters.AddWithValue("@sj", If(String.IsNullOrWhiteSpace(m.ShapeJson), "{}", m.ShapeJson))
                cmd.Parameters.AddWithValue("@cj", If(String.IsNullOrWhiteSpace(m.CellsJson), "", m.CellsJson))

                '========================
                ' NOTE / PREZZI
                '========================
                cmd.Parameters.AddWithValue("@nt", If(m.NoteTecniche, ""))
                cmd.Parameters.AddWithValue("@nc", If(m.NoteCommerciali, ""))
                cmd.Parameters.AddWithValue("@pb", m.PrezzoBase)
                cmd.Parameters.AddWithValue("@sp", m.ScontoPercento)

                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub

    '=========================================================
    ' CARICA
    '---------------------------------------------------------
    ' Carica la riga dell'utente (id_usuario) per elemento_id
    '=========================================================
    Public Function Carica(idUsuario As String, elementoId As String) As ModelloElemento

        If String.IsNullOrWhiteSpace(idUsuario) Then Return Nothing
        If String.IsNullOrWhiteSpace(elementoId) Then Return Nothing

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
                SELECT *
                FROM ElementiInLavorazione
                WHERE id_usuario = @usr AND elemento_id = @id
                LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@usr", idUsuario)
                cmd.Parameters.AddWithValue("@id", elementoId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return Nothing

                    Dim m As New ModelloElemento()

                    m.ElementoId = NzStr(rd("elemento_id"))
                    m.CodiceElemento = NzStr(rd("codice_elemento"))
                    m.Descrizione = NzStr(rd("descrizione"))
                    m.Posizione = NzInt(rd("posizione"))
                    m.Stato = NzStr(rd("stato"))
                    m.Versione = NzInt(rd("versione"))

                    m.ClasseId = NzInt(rd("classe_id"))
                    m.ClasseNome = NzStr(rd("classe_nome"))
                    m.FormaId = NzInt(rd("forma_id"))
                    m.TipoNome = NzStr(rd("forma_nome"))

                    m.LarghezzaMM = NzInt(rd("larghezza_mm"))
                    m.AltezzaMM = NzInt(rd("altezza_mm"))
                    m.Quantita = Math.Max(1, NzInt(rd("quantita")))

                    m.MarchioProfiloId = NzInt(rd("marchio_profilo_id"))
                    m.SistemaId = NzInt(rd("sistema_id"))
                    m.TelaioProfiloId = NzInt(rd("telaio_profilo_id"))

                    '=========================
                    ' ANTA
                    '=========================
                    m.AntaProfiloId = NzInt(rd("anta_profilo_id"))
                    m.FormaTypeAnta = NzInt(rd("forma_type_anta"))
                    m.TopProfiloAntaId = NzInt(rd("top_profilo_anta_id"))
                    m.RightProfiloAntaId = NzInt(rd("right_profilo_anta_id"))
                    m.BottomProfiloAntaId = NzInt(rd("bottom_profilo_anta_id"))
                    m.LeftProfiloAntaId = NzInt(rd("left_profilo_anta_id"))
                    m.ScambioBattutaProfiloId = NzInt(rd("scambio_battuta_profilo_id"))

                    m.FrameTypeId = NzInt(rd("frame_type"))

                    m.TopMode = NzInt(rd("top_mode"))
                    m.TopProfiloId = NzInt(rd("top_profilo_id"))
                    m.BottomMode = NzInt(rd("bottom_mode"))
                    m.BottomProfiloId = NzInt(rd("bottom_profilo_id"))
                    m.LeftMode = NzInt(rd("left_mode"))
                    m.LeftProfiloId = NzInt(rd("left_profilo_id"))
                    m.RightMode = NzInt(rd("right_mode"))
                    m.RightProfiloId = NzInt(rd("right_profilo_id"))

                    '=========================
                    ' TAGLIO ZETA (mm)
                    '=========================
                    m.TaglioZetaTopMM = NzIntDefault(rd("taglio_zeta_top_mm"), -1)
                    m.TaglioZetaRightMM = NzIntDefault(rd("taglio_zeta_right_mm"), -1)
                    m.TaglioZetaBottomMM = NzIntDefault(rd("taglio_zeta_bottom_mm"), -1)
                    m.TaglioZetaLeftMM = NzIntDefault(rd("taglio_zeta_left_mm"), -1)

                    m.ColoreInternoId = NzInt(rd("colore_interno_id"))
                    m.ColoreEsternoId = NzInt(rd("colore_esterno_id"))
                    m.FinituraId = NzInt(rd("finitura_id"))
                    m.GuarnizioneId = NzInt(rd("guarnizione_id"))

                    m.VetroDefaultId = NzInt(rd("vetro_default_id"))
                    m.FerramentaMarchioId = NzInt(rd("ferramenta_marchio_id"))
                    m.FerramentaModelloId = NzInt(rd("ferramenta_modello_id"))
                    m.ManigliaId = NzInt(rd("maniglia_id"))
                    m.ManigliaColoreId = NzInt(rd("maniglia_colore_id"))

                    m.ShapeJson = NzStr(rd("shape_json"))
                    m.CellsJson = NzStr(rd("cells_json"))

                    m.NoteTecniche = NzStr(rd("note_tecniche"))
                    m.NoteCommerciali = NzStr(rd("note_commerciali"))
                    m.PrezzoBase = NzDecimal(rd("prezzo_base"))
                    m.ScontoPercento = NzDecimal(rd("sconto_percento"))

                    If String.IsNullOrWhiteSpace(m.ShapeJson) Then m.ShapeJson = "{}"
                    If String.IsNullOrWhiteSpace(m.CellsJson) Then m.CellsJson = ""

                    Return m
                End Using
            End Using
        End Using

    End Function

    '=========================================================
    ' ESISTE (per utente + elemento)
    '=========================================================
    Public Function Esiste(idUsuario As String, elementoId As String) As Boolean

        If String.IsNullOrWhiteSpace(idUsuario) Then Return False
        If String.IsNullOrWhiteSpace(elementoId) Then Return False

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()
            Using cmd As New SQLiteCommand("
                SELECT 1
                FROM ElementiInLavorazione
                WHERE id_usuario=@usr AND elemento_id=@id
                LIMIT 1;", conn)
                cmd.Parameters.AddWithValue("@usr", idUsuario)
                cmd.Parameters.AddWithValue("@id", elementoId)
                Dim o As Object = cmd.ExecuteScalar()
                Return (o IsNot Nothing AndAlso o IsNot DBNull.Value)
            End Using
        End Using

    End Function

    '=========================================================
    ' NORMALIZZAZIONE (aggiorna il modello in RAM)
    '=========================================================
    Private Sub NormalizzaPrimaDiSalvare(m As ModelloElemento)

        If m Is Nothing Then Exit Sub

        If String.IsNullOrWhiteSpace(m.Stato) Then m.Stato = "BOZZA"
        If m.Versione <= 0 Then m.Versione = 1
        If m.Quantita <= 0 Then m.Quantita = 1

        If m.FrameTypeId <= 0 Then m.FrameTypeId = 1

        If String.IsNullOrWhiteSpace(m.ShapeJson) Then m.ShapeJson = "{}"
        If String.IsNullOrWhiteSpace(m.CellsJson) Then m.CellsJson = "{}"

        If m.PrezzoBase < 0D Then m.PrezzoBase = 0D
        If m.ScontoPercento < 0D Then m.ScontoPercento = 0D

        '========================
        ' ANTA - fallback lati
        ' Se i lati anta sono 0, usa anta_profilo_id
        '========================
        If m.TopProfiloAntaId <= 0 Then m.TopProfiloAntaId = m.AntaProfiloId
        If m.RightProfiloAntaId <= 0 Then m.RightProfiloAntaId = m.AntaProfiloId
        If m.BottomProfiloAntaId <= 0 Then m.BottomProfiloAntaId = m.AntaProfiloId
        If m.LeftProfiloAntaId <= 0 Then m.LeftProfiloAntaId = m.AntaProfiloId

        If m.ScambioBattutaProfiloId < 0 Then m.ScambioBattutaProfiloId = 0

        '========================
        ' TAGLIO ZETA: valori ammessi
        ' -1 = default
        '  0 = non disegna
        ' >0 = mm
        '========================
        If m.TaglioZetaTopMM < -1 Then m.TaglioZetaTopMM = -1
        If m.TaglioZetaRightMM < -1 Then m.TaglioZetaRightMM = -1
        If m.TaglioZetaBottomMM < -1 Then m.TaglioZetaBottomMM = -1
        If m.TaglioZetaLeftMM < -1 Then m.TaglioZetaLeftMM = -1

    End Sub

    '========================
    ' HELPERS DBNull-safe
    '========================
    Private Function NzInt(v As Object) As Integer
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0
        Dim s = Convert.ToString(v, CultureInfo.InvariantCulture)
        If String.IsNullOrWhiteSpace(s) Then Return 0
        Dim n As Integer
        If Integer.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, n) Then Return n
        Return 0
    End Function

    '=========================================================
    ' NZ INT con default personalizzato (es: -1)
    '=========================================================
    Private Function NzIntDefault(v As Object, defaultValue As Integer) As Integer
        If v Is Nothing OrElse v Is DBNull.Value Then Return defaultValue
        Dim s = Convert.ToString(v, CultureInfo.InvariantCulture)
        If String.IsNullOrWhiteSpace(s) Then Return defaultValue
        Dim n As Integer
        If Integer.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, n) Then Return n
        Return defaultValue
    End Function

    Private Function NzDecimal(v As Object) As Decimal
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0D
        Dim s = Convert.ToString(v, CultureInfo.InvariantCulture)
        If String.IsNullOrWhiteSpace(s) Then Return 0D
        Dim d As Decimal
        If Decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, d) Then Return d
        Return 0D
    End Function

    Private Function NzStr(v As Object) As String
        If v Is Nothing OrElse v Is DBNull.Value Then Return ""
        Return Convert.ToString(v, CultureInfo.InvariantCulture)
    End Function

End Class