Imports System.Data.SQLite
Imports System.Windows.Forms.VisualStyles

' Questa classe serve per creare le tabelle base del database al primo avvio
' e per garantire che le colonne nuove vengano aggiunte se mancano (idempotente).
Public Class DatabaseInitializer

    Public Shared Sub InizializzaDatabase(dbPath As String)

        Dim connString As String = $"Data Source={dbPath};Version=3;"

        Using conn As New SQLiteConnection(connString)
            conn.Open()

            ' ✅ Abilita foreign keys
            Using cmdFk As New SQLiteCommand("PRAGMA foreign_keys = ON;", conn)
                cmdFk.ExecuteNonQuery()
            End Using

            ' =========================================================
            ' 1) USERS
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS Users (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "username TEXT UNIQUE NOT NULL," &
                "pin TEXT NOT NULL," &
                "is_active INTEGER DEFAULT 1" &
                ");")

            ' =========================================================
            ' 2) ROLES
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS Roles (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "name TEXT UNIQUE NOT NULL" &
                ");")

            ' =========================================================
            ' 3) USERROLES
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS UserRoles (" &
                "user_id INTEGER NOT NULL," &
                "role_id INTEGER NOT NULL," &
                "PRIMARY KEY (user_id, role_id)," &
                "FOREIGN KEY(user_id) REFERENCES Users(id) ON DELETE CASCADE," &
                "FOREIGN KEY(role_id) REFERENCES Roles(id) ON DELETE CASCADE" &
                ");")

            ' =========================================================
            ' 4) AUDITLOG
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS AuditLog (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "timestamp TEXT NOT NULL," &
                "username TEXT NOT NULL," &
                "azione TEXT NOT NULL," &
                "modulo TEXT NOT NULL," &
                "record_id INTEGER," &
                "dettagli TEXT" &
                ");")

            ' =========================================================
            ' 5) RUOLI BASE
            ' =========================================================
            Dim ruoliBase() As String = {"ADMIN", "COMMERCIALE", "TECNICO", "ANAGRAFE", "PRODUZIONE"}
            For Each r As String In ruoliBase
                Using cmd As New SQLiteCommand("INSERT OR IGNORE INTO Roles (name) VALUES (@n);", conn)
                    cmd.Parameters.AddWithValue("@n", r)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            ' =========================================================
            ' 6) CREA ADMIN
            ' =========================================================
            ExecNonQuery(conn,
                "INSERT OR IGNORE INTO Users (username,pin,is_active) VALUES ('admin','1234',1);")

            ExecNonQuery(conn,
                "INSERT OR IGNORE INTO UserRoles (user_id, role_id) " &
                "SELECT u.id, r.id FROM Users u, Roles r " &
                "WHERE u.username='admin' AND r.name='ADMIN';")


            ' =========================================================
            ' 7) CLIENTI
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS Clienti (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "codice TEXT UNIQUE NOT NULL," &
                "tipo_cliente TEXT NOT NULL," &
                "ragione_sociale TEXT," &
                "nome TEXT," &
                "cognome TEXT," &
                "piva TEXT," &
                "codice_fiscale TEXT," &
                "sdi TEXT," &
                "pec TEXT," &                         ' ✅ PEC Clienti
                "telefono TEXT," &
                "cellulare TEXT," &
                "email TEXT," &
                "referente TEXT," &
                "agente_id INTEGER," &
                "pagamento TEXT," &
                "sconto REAL DEFAULT 0," &
                "note TEXT," &
                "is_active INTEGER DEFAULT 1," &
                "created_at TEXT," &
                "created_by TEXT," &
                "updated_at TEXT," &
                "updated_by TEXT" &
                ");")

            If TableExists(conn, "Clienti") Then
                EnsureColumns(conn, "Clienti", New Dictionary(Of String, String) From {
                    {"indirizzo", "TEXT"},
                    {"civico", "TEXT"},
                    {"cap", "TEXT"},
                    {"citta", "TEXT"},
                    {"provincia", "TEXT"},
                    {"regione", "TEXT"},
                    {"nazione", "TEXT"},
                    {"pec", "TEXT"} ' sicurezza DB vecchi
                })
            End If


            ' =========================================================
            ' 8) AGENTI
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS Agenti (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "codice TEXT UNIQUE NOT NULL," &
                "nome TEXT," &
                "cognome TEXT," &
                "ragione_sociale TEXT," &
                "codice_fiscale TEXT," &
                "piva TEXT," &
                "sdi TEXT," &
                "telefono TEXT," &
                "cellulare TEXT," &
                "email TEXT," &
                "pec TEXT," &
                "area_regione TEXT," & ' ✅ PEC Agenti
                "provvigione REAL DEFAULT 0," &
                "pagamento TEXT," &
                "sconto REAL DEFAULT 0," &
                "note TEXT," &
                "is_active INTEGER DEFAULT 1," &
                "created_at TEXT," &
                "created_by TEXT," &
                "updated_at TEXT," &
                "updated_by TEXT" &
                ");")

            If TableExists(conn, "Agenti") Then
                EnsureColumns(conn, "Agenti", New Dictionary(Of String, String) From {
                    {"indirizzo", "TEXT"},
                    {"civico", "TEXT"},
                    {"cap", "TEXT"},
                    {"citta", "TEXT"},
                    {"provincia", "TEXT"},
                    {"regione", "TEXT"},
                    {"nazione", "TEXT"},
                    {"pec", "TEXT"},
                    {"provvigione", "REAL DEFAULT 0"}
                })
            End If


            ' =========================================================
            ' 9) DESTINAZIONI CLIENTI
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS ClientiDestinazioni (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "cliente_id INTEGER NOT NULL," &
                "nome_cantiere TEXT NOT NULL," &
                "indirizzo TEXT," &
                "cap TEXT," &
                "citta TEXT," &
                "provincia TEXT," &
                "nazione TEXT," &
                "regione TEXT," &
                "note TEXT," &
                "is_default INTEGER DEFAULT 0," &
                "FOREIGN KEY(cliente_id) REFERENCES Clienti(id) ON DELETE CASCADE" &
                ");")


            ' =========================================================
            ' 10) CAP ITALIA
            ' =========================================================
            ExecNonQuery(conn,
                "CREATE TABLE IF NOT EXISTS CapItalia (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "cap TEXT NOT NULL," &
                "comune TEXT NOT NULL," &
                "provincia TEXT," &
                "regione TEXT," &
                "UNIQUE(cap, comune, provincia)" &
                ");")



        End Using

    End Sub


    ' =========================================================
    ' FUNZIONI DI SUPPORTO SICURE
    ' =========================================================

    ' Esegue SQL senza ritorno
    Private Shared Sub ExecNonQuery(conn As SQLiteConnection, sql As String)
        Using cmd As New SQLiteCommand(sql, conn)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Controlla se una tabella esiste davvero
    Private Shared Function TableExists(conn As SQLiteConnection, tableName As String) As Boolean
        Using cmd As New SQLiteCommand(
            "SELECT 1 FROM sqlite_master WHERE type='table' AND name=@t LIMIT 1;", conn)

            cmd.Parameters.AddWithValue("@t", tableName)
            Dim o = cmd.ExecuteScalar()
            Return (o IsNot Nothing)
        End Using
    End Function

    ' Aggiunge colonne solo se mancano (ALTER TABLE sicuro)
    Private Shared Sub EnsureColumns(conn As SQLiteConnection, tableName As String,
                                    cols As Dictionary(Of String, String))

        Dim existing As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Using cmd As New SQLiteCommand($"PRAGMA table_info({tableName});", conn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    existing.Add(rd("name").ToString())
                End While
            End Using
        End Using

        For Each kv In cols
            If Not existing.Contains(kv.Key) Then
                ExecNonQuery(conn, $"ALTER TABLE {tableName} ADD COLUMN {kv.Key} {kv.Value};")
            End If
        Next

    End Sub

End Class
