Imports System.Data.SQLite
Imports System.IO

' Questa classe salva/legge le impostazioni in un file di config.
Public Class AppConfig

    ' File config nella cartella dell'app (Debug/Release).
    Private Shared ReadOnly ConfigFile As String =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.txt")

    ' ------------------------------------------------------------
    ' ✅ LETTURA GENERICA (pubblica) Key=Value
    '    Serve quando altre classi vogliono leggere una chiave
    ' ------------------------------------------------------------
    Public Shared Function LeggiValore(chiave As String) As String
        Return LeggiChiave(chiave)
    End Function

    ' ------------------------------------------------------------
    ' ✅ DB PRINCIPALE
    ' ------------------------------------------------------------
    Public Shared Function LeggiPercorsoDb() As String
        Return LeggiChiave("DB_PATH")
    End Function

    Public Shared Sub SalvaPercorsoDb(percorsoDb As String)
        SalvaChiave("DB_PATH", percorsoDb)
    End Sub

    Public Shared Function DbValido() As Boolean
        Dim p As String = LeggiPercorsoDb()
        If String.IsNullOrWhiteSpace(p) Then Return False
        Return File.Exists(p)
    End Function

    ' ------------------------------------------------------------
    ' ✅ ARCHIVI GENERICI (DXF/BMP/IMG ecc.)
    ' ------------------------------------------------------------
    Public Shared Function LeggiPercorsoArchivi() As String
        Return LeggiChiave("ARCHIVI_PATH")
    End Function

    Public Shared Sub SalvaPercorsoArchivi(percorsoArchivi As String)
        SalvaChiave("ARCHIVI_PATH", percorsoArchivi)
    End Sub

    Public Shared Function ArchiviValidi() As Boolean
        Dim p As String = LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(p) Then Return False
        Return Directory.Exists(p)
    End Function

    ' ------------------------------------------------------------
    ' ✅ ARCHIVI OFFERTE (cartella dove stanno le offerte)
    ' ------------------------------------------------------------
    Public Shared Function LeggiPercorsoOfferte() As String
        Return LeggiChiave("ARCHIVI_OFFERTE")
    End Function

    Public Shared Sub SalvaPercorsoOfferte(percorsoOfferte As String)
        SalvaChiave("ARCHIVI_OFFERTE", percorsoOfferte)
    End Sub

    Public Shared Function OfferteValide() As Boolean
        Dim p As String = LeggiPercorsoOfferte()
        If String.IsNullOrWhiteSpace(p) Then Return False
        Return Directory.Exists(p)
    End Function

    ' ✅ Ritorna la cartella OFFERTE e la crea se non esiste
    Public Shared Function GetCartellaOfferte() As String
        Dim p As String = LeggiPercorsoOfferte()
        If String.IsNullOrWhiteSpace(p) Then Return ""

        If Not Directory.Exists(p) Then
            Directory.CreateDirectory(p)
        End If

        Return p
    End Function

    ' ------------------------------------------------------------
    ' ✅ DB MODELLO OFFERTA (template)
    ' ------------------------------------------------------------
    Public Shared Function LeggiPercorsoModelloOfferta() As String
        Return LeggiChiave("MODELLO_OFFERTA")
    End Function

    Public Shared Sub SalvaPercorsoModelloOfferta(percorsoDbModello As String)
        SalvaChiave("MODELLO_OFFERTA", percorsoDbModello)
    End Sub

    Public Shared Function ModelloOffertaValido() As Boolean
        Dim p As String = LeggiPercorsoModelloOfferta()
        If String.IsNullOrWhiteSpace(p) Then Return False
        Return File.Exists(p)
    End Function

    ' ------------------------------------------------------------
    ' ✅ METODI INTERNI (Key=Value)
    ' ------------------------------------------------------------
    Private Shared Function LeggiChiave(chiave As String) As String
        If Not File.Exists(ConfigFile) Then Return ""

        For Each riga In File.ReadAllLines(ConfigFile)
            If riga.StartsWith(chiave & "=", StringComparison.OrdinalIgnoreCase) Then
                Return riga.Substring(chiave.Length + 1).Trim()
            End If
        Next

        Return ""
    End Function

    Private Shared Sub SalvaChiave(chiave As String, valore As String)
        Dim righe As New List(Of String)

        If File.Exists(ConfigFile) Then
            righe.AddRange(File.ReadAllLines(ConfigFile))
        End If

        Dim trovata As Boolean = False
        For i As Integer = 0 To righe.Count - 1
            If righe(i).StartsWith(chiave & "=", StringComparison.OrdinalIgnoreCase) Then
                righe(i) = chiave & "=" & valore.Trim()
                trovata = True
                Exit For
            End If
        Next

        If Not trovata Then
            righe.Add(chiave & "=" & valore.Trim())
        End If

        File.WriteAllLines(ConfigFile, righe)
    End Sub

    ' ------------------------------------------------------------
    ' ✅ Seed ruoli base (come già avevi)
    ' ------------------------------------------------------------
    Public Shared Sub SeedRuoliBase(conn As SQLiteConnection)

        Dim ruoli() As String = {"ADMIN", "COMMERCIALE", "TECNICO", "ANAGRAFE", "PRODUZIONE"}

        For Each r In ruoli
            Dim sql As String = "INSERT OR IGNORE INTO Roles(name) VALUES(@n);"
            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@n", r)
                cmd.ExecuteNonQuery()
            End Using
        Next

    End Sub

End Class
