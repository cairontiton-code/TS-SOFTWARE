Option Strict On

Imports System
Imports System.IO
Imports System.Data.SQLite
Imports System.Windows.Forms

Module DatabaseHelper

    '====================================================
    ' Connessione DB principale (banco principale)
    ' - usa AppConfig.LeggiPercorsoDb() come nel FrmAgente
    ' - se il percorso non è valido, chiede all'utente di selezionare il DB
    '====================================================
    Public Function GetConnString() As String

        Dim dbPath As String = AppConfig.LeggiPercorsoDb()

        If String.IsNullOrWhiteSpace(dbPath) OrElse Not File.Exists(dbPath) Then

            Using ofd As New OpenFileDialog()
                ofd.Title = "Seleziona il database SQLite (banco principale)"
                ofd.Filter = "SQLite DB (*.sqlite;*.db)|*.sqlite;*.db|Tutti i file (*.*)|*.*"
                ofd.Multiselect = False

                If ofd.ShowDialog() <> DialogResult.OK Then
                    Throw New Exception("DB non selezionato. Configura il percorso in AppConfig.")
                End If

                dbPath = ofd.FileName

                ' Commento: salviamo il percorso DB nel tuo AppConfig, così non lo richiede più
                AppConfig.SalvaPercorsoDb(dbPath)
            End Using

        End If

        Return $"Data Source={dbPath};Version=3;"
    End Function

    '====================================================
    ' STEP 2 — Crea elemento di lavoro da forma predefinita
    ' - Legge la riga da FormePredefinite
    ' - Copia i dati in ElementiLavoro
    ' - Ritorna l'ID appena creato
    '====================================================
    Public Function CreaElementoLavoroDaForma(idFormaPredefinita As Integer) As Integer

        If idFormaPredefinita <= 0 Then
            Throw New ArgumentException("idFormaPredefinita non valido.")
        End If

        Dim newId As Integer

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '------------------------------------------------
            ' 1) Leggo FormePredefinite
            '------------------------------------------------
            Dim larghezza As Integer = 0
            Dim altezza As Integer = 0
            Dim divisioniJson As String = Nothing

            Dim sqlRead As String =
                "SELECT larghezza_mm, altezza_mm, divisioni_json " &
                "FROM FormePredefinite WHERE id = @id LIMIT 1;"

            Using cmdRead As New SQLiteCommand(sqlRead, conn)
                cmdRead.Parameters.AddWithValue("@id", idFormaPredefinita)

                Using rd = cmdRead.ExecuteReader()
                    If Not rd.Read() Then
                        Throw New Exception("FormaPredefinita non trovata. id=" & idFormaPredefinita)
                    End If

                    If Not IsDBNull(rd("larghezza_mm")) Then
                        Integer.TryParse(rd("larghezza_mm").ToString(), larghezza)
                    End If

                    If Not IsDBNull(rd("altezza_mm")) Then
                        Integer.TryParse(rd("altezza_mm").ToString(), altezza)
                    End If

                    If Not IsDBNull(rd("divisioni_json")) Then
                        divisioniJson = rd("divisioni_json").ToString()
                    End If
                End Using
            End Using

            '------------------------------------------------
            ' 2) Inserisco in ElementiLavoro
            '------------------------------------------------
            Dim sqlInsert As String =
                "INSERT INTO ElementiLavoro (forma_predefinita_id, larghezza_mm, altezza_mm, divisioni_json) " &
                "VALUES (@fid, @w, @h, @json); " &
                "SELECT last_insert_rowid();"

            Using cmdIns As New SQLiteCommand(sqlInsert, conn)
                cmdIns.Parameters.AddWithValue("@fid", idFormaPredefinita)
                cmdIns.Parameters.AddWithValue("@w", larghezza)
                cmdIns.Parameters.AddWithValue("@h", altezza)
                ' Commento: con Option Strict On, gestiamo DBNull come Object
                Dim jsonParam As Object = If(String.IsNullOrWhiteSpace(divisioniJson),
                             CType(DBNull.Value, Object),
                             CType(divisioniJson, Object))

                cmdIns.Parameters.AddWithValue("@json", jsonParam)


                newId = Convert.ToInt32(cmdIns.ExecuteScalar())
            End Using

        End Using

        Return newId
    End Function

End Module
