Option Strict On
Imports System.Data.SQLite
Imports System.Text

'=========================================================
' CLASSE: DbSchemaManager
'---------------------------------------------------------
' SCOPO:
' - Centralizza creazione/aggiornamento schema DB
' - Mai eliminare colonne: solo CREATE e ADD COLUMN se mancanti
' - Eccezione: migrazione controllata SOLO se serve cambiare PK
'=========================================================
Public NotInheritable Class DbSchemaManager

    Private Sub New()
        ' Utility class: niente istanze
    End Sub

    '=========================================================
    ' ASSICURA: ElementiInLavorazione (istanze per utente)
    '=========================================================
    Public Shared Sub AssicuraTabellaElementiInLavorazione(connStr As String)

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            ' 0) PK composta (id_usuario, elemento_id) senza perdere dati
            AssicuraPKElementiInLavorazionePerUtente(conn)

            ' 1) Colonne esistenti
            Dim cols As HashSet(Of String) = LeggiColonne(conn, "ElementiInLavorazione")

            ' 2) Aggiunge colonne mancanti
            AddCol(conn, cols, "ElementiInLavorazione", "id_usuario", "TEXT NOT NULL DEFAULT ''")
            AddCol(conn, cols, "ElementiInLavorazione", "elemento_id", "TEXT NOT NULL DEFAULT ''")

            AddCol(conn, cols, "ElementiInLavorazione", "forma_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "forma_nome", "TEXT")
            AddCol(conn, cols, "ElementiInLavorazione", "classe_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "classe_nome", "TEXT")

            AddCol(conn, cols, "ElementiInLavorazione", "codice_elemento", "TEXT")
            AddCol(conn, cols, "ElementiInLavorazione", "descrizione", "TEXT")
            AddCol(conn, cols, "ElementiInLavorazione", "posizione", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "stato", "TEXT NOT NULL DEFAULT 'BOZZA'")
            AddCol(conn, cols, "ElementiInLavorazione", "versione", "INTEGER NOT NULL DEFAULT 1")

            ' ✅ SQLite non accetta ALTER TABLE con DEFAULT datetime('now')
            AddCol(conn, cols, "ElementiInLavorazione", "created_at", "TEXT")
            AddCol(conn, cols, "ElementiInLavorazione", "updated_at", "TEXT")

            AddCol(conn, cols, "ElementiInLavorazione", "larghezza_mm", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "altezza_mm", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "quantita", "INTEGER NOT NULL DEFAULT 1")

            AddCol(conn, cols, "ElementiInLavorazione", "tipo_telaio_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "ElementiInLavorazione", "marchio_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "sistema_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "telaio_profilo_id", "INTEGER NOT NULL DEFAULT 0")

            '---------------------------------------------------------
            ' ANTA: profilo generale + tipo forma anta + override lato
            '---------------------------------------------------------
            AddCol(conn, cols, "ElementiInLavorazione", "anta_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "forma_type_anta", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "top_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "right_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "bottom_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "left_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")

            '---------------------------------------------------------
            ' SCAMBIO BATTUTA (profilo centrale tra 2 ante)
            '---------------------------------------------------------
            AddCol(conn, cols, "ElementiInLavorazione", "scambio_battuta_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "frame_type", "INTEGER NOT NULL DEFAULT 1")

            AddCol(conn, cols, "ElementiInLavorazione", "top_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "top_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "bottom_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "bottom_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "left_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "left_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "right_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "right_profilo_id", "INTEGER NOT NULL DEFAULT 0")

            '========================================================
            ' TAGLIO ZETA (mm) per lato
            ' -1 = default (non disegna)
            '  0 = NON disegna
            ' >0 = disegna (taglio mm)
            '========================================================
            AddCol(conn, cols, "ElementiInLavorazione", "taglio_zeta_top_mm", "INTEGER NOT NULL DEFAULT -1")
            AddCol(conn, cols, "ElementiInLavorazione", "taglio_zeta_right_mm", "INTEGER NOT NULL DEFAULT -1")
            AddCol(conn, cols, "ElementiInLavorazione", "taglio_zeta_bottom_mm", "INTEGER NOT NULL DEFAULT -1")
            AddCol(conn, cols, "ElementiInLavorazione", "taglio_zeta_left_mm", "INTEGER NOT NULL DEFAULT -1")

            AddCol(conn, cols, "ElementiInLavorazione", "colore_interno_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "colore_esterno_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "finitura_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "guarnizione_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "ElementiInLavorazione", "vetro_default_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "ferramenta_marchio_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "ferramenta_modello_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "maniglia_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "maniglia_colore_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "ElementiInLavorazione", "shape_json", "TEXT NOT NULL DEFAULT '{}'")
            AddCol(conn, cols, "ElementiInLavorazione", "cells_json", "TEXT NOT NULL DEFAULT '{}'")

            AddCol(conn, cols, "ElementiInLavorazione", "note_tecniche", "TEXT")
            AddCol(conn, cols, "ElementiInLavorazione", "note_commerciali", "TEXT")
            AddCol(conn, cols, "ElementiInLavorazione", "prezzo_base", "REAL NOT NULL DEFAULT 0")
            AddCol(conn, cols, "ElementiInLavorazione", "sconto_percento", "REAL NOT NULL DEFAULT 0")

            ' 3) Indici
            AssicuraIndiciElementiInLavorazione(conn)
        End Using

    End Sub

    '=========================================================
    ' ASSICURA: FormeCatalogo (template)
    '=========================================================
    Public Shared Sub AssicuraTabellaFormeCatalogo(connStr As String)

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            ' Tabella base (PK su elemento_id)
            EseguiNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS FormeCatalogo (" &
                " elemento_id TEXT NOT NULL PRIMARY KEY" &
                ");")

            Dim cols As HashSet(Of String) = LeggiColonne(conn, "FormeCatalogo")

            AddCol(conn, cols, "FormeCatalogo", "classe_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "forma_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "forma_nome", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "classe_nome", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "tipo_telaio_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "FormeCatalogo", "codice_elemento", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "descrizione", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "posizione", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "stato", "TEXT NOT NULL DEFAULT 'TEMPLATE'")
            AddCol(conn, cols, "FormeCatalogo", "versione", "INTEGER NOT NULL DEFAULT 1")

            ' ✅ SQLite non accetta ALTER TABLE con DEFAULT datetime('now')
            AddCol(conn, cols, "FormeCatalogo", "created_at", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "updated_at", "TEXT")

            AddCol(conn, cols, "FormeCatalogo", "larghezza_mm", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "altezza_mm", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "quantita", "INTEGER NOT NULL DEFAULT 1")

            AddCol(conn, cols, "FormeCatalogo", "marchio_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "sistema_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "telaio_profilo_id", "INTEGER NOT NULL DEFAULT 0")

            '---------------------------------------------------------
            ' ANTA: profilo generale + tipo forma anta + override lato
            '---------------------------------------------------------
            AddCol(conn, cols, "FormeCatalogo", "anta_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "forma_type_anta", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "top_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "right_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "bottom_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "left_profilo_anta_id", "INTEGER NOT NULL DEFAULT 0")

            '---------------------------------------------------------
            ' SCAMBIO BATTUTA (profilo centrale tra 2 ante)
            '---------------------------------------------------------
            AddCol(conn, cols, "FormeCatalogo", "scambio_battuta_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "frame_type", "INTEGER NOT NULL DEFAULT 1")

            AddCol(conn, cols, "FormeCatalogo", "top_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "top_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "bottom_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "bottom_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "left_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "left_profilo_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "right_mode", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "right_profilo_id", "INTEGER NOT NULL DEFAULT 0")

            '========================================================
            ' TAGLIO ZETA (mm) per lato (template)
            '========================================================
            AddCol(conn, cols, "FormeCatalogo", "taglio_zeta_top_mm", "INTEGER NOT NULL DEFAULT -1")
            AddCol(conn, cols, "FormeCatalogo", "taglio_zeta_right_mm", "INTEGER NOT NULL DEFAULT -1")
            AddCol(conn, cols, "FormeCatalogo", "taglio_zeta_bottom_mm", "INTEGER NOT NULL DEFAULT -1")
            AddCol(conn, cols, "FormeCatalogo", "taglio_zeta_left_mm", "INTEGER NOT NULL DEFAULT -1")

            AddCol(conn, cols, "FormeCatalogo", "colore_interno_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "colore_esterno_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "finitura_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "guarnizione_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "FormeCatalogo", "vetro_default_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "ferramenta_marchio_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "ferramenta_modello_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "maniglia_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "maniglia_colore_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "FormeCatalogo", "shape_json", "TEXT NOT NULL DEFAULT '{}'")
            AddCol(conn, cols, "FormeCatalogo", "cells_json", "TEXT NOT NULL DEFAULT '{}'")

            AddCol(conn, cols, "FormeCatalogo", "note_tecniche", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "note_commerciali", "TEXT")
            AddCol(conn, cols, "FormeCatalogo", "prezzo_base", "REAL NOT NULL DEFAULT 0")
            AddCol(conn, cols, "FormeCatalogo", "sconto_percento", "REAL NOT NULL DEFAULT 0")

            AddCol(conn, cols, "FormeCatalogo", "thumb_path", "TEXT")
        End Using

    End Sub

    '=========================================================
    ' MIGRAZIONE PK: ElementiInLavorazione
    ' - Deve permettere più righe stesso elemento_id (utenti diversi)
    ' - PK composta (id_usuario, elemento_id)
    ' - MIGRAZIONE SENZA PERDERE COLONNE:
    '   crea tabella nuova con schema completo + copia tutte le colonne possibili
    '=========================================================
    Private Shared Sub AssicuraPKElementiInLavorazionePerUtente(conn As SQLiteConnection)

        If Not TabellaEsiste(conn, "ElementiInLavorazione") Then
            ' Se non esiste: creiamo subito la tabella già corretta (minima),
            ' poi la funzione principale aggiungerà tutte le altre colonne.
            EseguiNonQuery(conn,
                "CREATE TABLE ElementiInLavorazione (" &
                " id_usuario  TEXT NOT NULL," &
                " elemento_id TEXT NOT NULL," &
                " PRIMARY KEY (id_usuario, elemento_id)" &
                ");")
            Exit Sub
        End If

        ' Leggo PK attuale
        Dim pkCols As New List(Of String)
        Using cmd As New SQLiteCommand("PRAGMA table_info(ElementiInLavorazione);", conn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    Dim isPk As Integer = Convert.ToInt32(rd("pk"))
                    If isPk > 0 Then pkCols.Add(rd("name").ToString())
                End While
            End Using
        End Using

        Dim hasCompositePk As Boolean =
            pkCols.Count = 2 AndAlso
            pkCols.Exists(Function(x) x.Equals("id_usuario", StringComparison.OrdinalIgnoreCase)) AndAlso
            pkCols.Exists(Function(x) x.Equals("elemento_id", StringComparison.OrdinalIgnoreCase))

        If hasCompositePk Then Exit Sub

        '-----------------------------------------------------
        ' MIGRAZIONE:
        ' 1) crea ElementiInLavorazione_new con schema completo + PK composta
        ' 2) copia tutte le colonne comuni (intersection)
        ' 3) rinomina old -> _old_backup, new -> ElementiInLavorazione
        '-----------------------------------------------------
        Using tr = conn.BeginTransaction()

            ' 1) crea nuova tabella con schema completo aggiornato
            EseguiNonQuery(conn, tr,
                "CREATE TABLE IF NOT EXISTS ElementiInLavorazione_new (" &
                " id_usuario TEXT NOT NULL," &
                " elemento_id TEXT NOT NULL," &
                " forma_id INTEGER NOT NULL DEFAULT 0," &
                " forma_nome TEXT," &
                " classe_id INTEGER NOT NULL DEFAULT 0," &
                " classe_nome TEXT," &
                " codice_elemento TEXT," &
                " descrizione TEXT," &
                " posizione INTEGER NOT NULL DEFAULT 0," &
                " stato TEXT NOT NULL DEFAULT 'BOZZA'," &
                " versione INTEGER NOT NULL DEFAULT 1," &
                " created_at TEXT," &
                " updated_at TEXT," &
                " larghezza_mm INTEGER NOT NULL DEFAULT 0," &
                " altezza_mm INTEGER NOT NULL DEFAULT 0," &
                " quantita INTEGER NOT NULL DEFAULT 1," &
                " tipo_telaio_id INTEGER NOT NULL DEFAULT 0," &
                " marchio_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " sistema_id INTEGER NOT NULL DEFAULT 0," &
                " telaio_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " anta_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " forma_type_anta INTEGER NOT NULL DEFAULT 0," &
                " top_profilo_anta_id INTEGER NOT NULL DEFAULT 0," &
                " right_profilo_anta_id INTEGER NOT NULL DEFAULT 0," &
                " bottom_profilo_anta_id INTEGER NOT NULL DEFAULT 0," &
                " left_profilo_anta_id INTEGER NOT NULL DEFAULT 0," &
                " frame_type INTEGER NOT NULL DEFAULT 1," &
                " top_mode INTEGER NOT NULL DEFAULT 0," &
                " top_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " bottom_mode INTEGER NOT NULL DEFAULT 0," &
                " bottom_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " left_mode INTEGER NOT NULL DEFAULT 0," &
                " left_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " right_mode INTEGER NOT NULL DEFAULT 0," &
                " right_profilo_id INTEGER NOT NULL DEFAULT 0," &
                " taglio_zeta_top_mm INTEGER NOT NULL DEFAULT -1," &
                " taglio_zeta_right_mm INTEGER NOT NULL DEFAULT -1," &
                " taglio_zeta_bottom_mm INTEGER NOT NULL DEFAULT -1," &
                " taglio_zeta_left_mm INTEGER NOT NULL DEFAULT -1," &
                " colore_interno_id INTEGER NOT NULL DEFAULT 0," &
                " colore_esterno_id INTEGER NOT NULL DEFAULT 0," &
                " finitura_id INTEGER NOT NULL DEFAULT 0," &
                " guarnizione_id INTEGER NOT NULL DEFAULT 0," &
                " vetro_default_id INTEGER NOT NULL DEFAULT 0," &
                " ferramenta_marchio_id INTEGER NOT NULL DEFAULT 0," &
                " ferramenta_modello_id INTEGER NOT NULL DEFAULT 0," &
                " maniglia_id INTEGER NOT NULL DEFAULT 0," &
                " maniglia_colore_id INTEGER NOT NULL DEFAULT 0," &
                " shape_json TEXT NOT NULL DEFAULT '{}'," &
                " cells_json TEXT NOT NULL DEFAULT '{}'," &
                " note_tecniche TEXT," &
                " note_commerciali TEXT," &
                " prezzo_base REAL NOT NULL DEFAULT 0," &
                " sconto_percento REAL NOT NULL DEFAULT 0," &
                " PRIMARY KEY (id_usuario, elemento_id)" &
                ");")

            ' 2) Copia colonne comuni
            Dim oldCols As HashSet(Of String) = LeggiColonne(conn, "ElementiInLavorazione")
            Dim newCols As HashSet(Of String) = LeggiColonne(conn, "ElementiInLavorazione_new")

            Dim colsToCopy As New List(Of String)
            For Each c In newCols
                If oldCols.Contains(c) Then
                    colsToCopy.Add(c)
                End If
            Next

            Dim insertCols As New List(Of String)(colsToCopy)
            Dim selectCols As New List(Of String)

            For Each c In colsToCopy
                If c.Equals("id_usuario", StringComparison.OrdinalIgnoreCase) AndAlso Not oldCols.Contains("id_usuario") Then
                    selectCols.Add("'' AS id_usuario")
                Else
                    selectCols.Add(c)
                End If
            Next

            If Not oldCols.Contains("elemento_id") Then
                Throw New Exception("Migrazione impossibile: nella vecchia ElementiInLavorazione manca la colonna elemento_id.")
            End If

            Dim sqlCopy As String =
                "INSERT OR IGNORE INTO ElementiInLavorazione_new (" & String.Join(",", insertCols) & ") " &
                "SELECT " & String.Join(",", selectCols) & " FROM ElementiInLavorazione;"

            EseguiNonQuery(conn, tr, sqlCopy)

            ' 3) Rinomina
            If Not TabellaEsiste(conn, "ElementiInLavorazione_old_backup") Then
                EseguiNonQuery(conn, tr, "ALTER TABLE ElementiInLavorazione RENAME TO ElementiInLavorazione_old_backup;")
            End If

            EseguiNonQuery(conn, tr, "ALTER TABLE ElementiInLavorazione_new RENAME TO ElementiInLavorazione;")

            tr.Commit()
        End Using

    End Sub

    '=========================================================
    ' INDICI: ElementiInLavorazione
    '=========================================================
    Private Shared Sub AssicuraIndiciElementiInLavorazione(conn As SQLiteConnection)

        EseguiNonQuery(conn,
            "CREATE INDEX IF NOT EXISTS idx_ElementiInLavorazione_posizione " &
            "ON ElementiInLavorazione(posizione);")

        EseguiNonQuery(conn,
            "CREATE INDEX IF NOT EXISTS idx_ElementiInLavorazione_stato " &
            "ON ElementiInLavorazione(stato);")

        EseguiNonQuery(conn,
            "CREATE INDEX IF NOT EXISTS idx_ElementiInLavorazione_updated_at " &
            "ON ElementiInLavorazione(updated_at);")

    End Sub

    '======================== HELPERS ========================

    Private Shared Function TabellaEsiste(conn As SQLiteConnection, tabella As String) As Boolean
        Using cmd As New SQLiteCommand(
            "SELECT 1 FROM sqlite_master WHERE type='table' AND name=@n LIMIT 1;", conn)
            cmd.Parameters.AddWithValue("@n", tabella)
            Dim o = cmd.ExecuteScalar()
            Return (o IsNot Nothing AndAlso o IsNot DBNull.Value)
        End Using
    End Function

    Private Shared Sub EseguiNonQuery(conn As SQLiteConnection, sql As String)
        Using cmd As New SQLiteCommand(sql, conn)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Shared Sub EseguiNonQuery(conn As SQLiteConnection, tr As SQLiteTransaction, sql As String)
        Using cmd As New SQLiteCommand(sql, conn, tr)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Shared Function LeggiColonne(conn As SQLiteConnection, tabella As String) As HashSet(Of String)
        Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using cmd As New SQLiteCommand("PRAGMA table_info(" & tabella & ");", conn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    cols.Add(rd("name").ToString())
                End While
            End Using
        End Using
        Return cols
    End Function

    '---------------------------------------------------------
    ' Aggiunge colonna se manca senza rompere i dati esistenti
    '---------------------------------------------------------
    Private Shared Sub AddCol(conn As SQLiteConnection, cols As HashSet(Of String), tabella As String, nome As String, ddl As String)
        If cols.Contains(nome) Then Exit Sub
        Using cmd As New SQLiteCommand("ALTER TABLE " & tabella & " ADD COLUMN " & nome & " " & ddl & ";", conn)
            cmd.ExecuteNonQuery()
        End Using
        cols.Add(nome)
    End Sub

    '=========================================================
    ' ASSICURA: AccoppiatoriUtente (1 riga per utente)
    ' - Qui salvi SOLO i JSON accoppiatori per id_usuario
    '=========================================================
    Public Shared Sub AssicuraTabellaAccoppiatoriUtente(connStr As String)

        Using conn As New SQLiteConnection(connStr)
            conn.Open()

            EseguiNonQuery(conn,
            "CREATE TABLE IF NOT EXISTS AccoppiatoriUtente (" &
            " id_usuario TEXT NOT NULL PRIMARY KEY," &
            " acc_top_json    TEXT NOT NULL DEFAULT ''," &
            " acc_right_json  TEXT NOT NULL DEFAULT ''," &
            " acc_bottom_json TEXT NOT NULL DEFAULT ''," &
            " acc_left_json   TEXT NOT NULL DEFAULT ''," &
            " created_at TEXT," &
            " updated_at TEXT" &
            ");")

            Dim cols As HashSet(Of String) = LeggiColonne(conn, "AccoppiatoriUtente")

            AddCol(conn, cols, "AccoppiatoriUtente", "acc_top_json", "TEXT NOT NULL DEFAULT ''")
            AddCol(conn, cols, "AccoppiatoriUtente", "acc_right_json", "TEXT NOT NULL DEFAULT ''")
            AddCol(conn, cols, "AccoppiatoriUtente", "acc_bottom_json", "TEXT NOT NULL DEFAULT ''")
            AddCol(conn, cols, "AccoppiatoriUtente", "acc_left_json", "TEXT NOT NULL DEFAULT ''")
            AddCol(conn, cols, "AccoppiatoriUtente", "created_at", "TEXT")
            AddCol(conn, cols, "AccoppiatoriUtente", "updated_at", "TEXT")

        End Using

    End Sub

End Class