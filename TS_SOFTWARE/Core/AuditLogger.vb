Imports System.Data.SQLite

' Questa classe registra gli eventi (audit) nel DB.
Public Class AuditLogger

    Public Shared Sub Registra(azione As String, modulo As String, recordId As Integer?, dettagli As String)

        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Dim connString As String = $"Data Source={dbPath};Version=3;"

        Using conn As New SQLiteConnection(connString)
            conn.Open()

            Dim sql As String =
                "INSERT INTO AuditLog (timestamp, username, azione, modulo, record_id, dettagli) " &
                "VALUES (@ts, @user, @az, @mod, @rid, @det);"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ts", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                cmd.Parameters.AddWithValue("@user", SessioneUtente.Username)
                cmd.Parameters.AddWithValue("@az", azione)
                cmd.Parameters.AddWithValue("@mod", modulo)
                cmd.Parameters.AddWithValue("@rid", If(recordId.HasValue, recordId.Value, CType(DBNull.Value, Object)))
                cmd.Parameters.AddWithValue("@det", dettagli)
                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub

End Class
