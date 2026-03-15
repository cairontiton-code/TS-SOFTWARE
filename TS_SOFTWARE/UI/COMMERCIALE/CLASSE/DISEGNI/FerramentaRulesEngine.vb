Option Strict On

Imports System.Data.SQLite

Public Class FerramentaRulesResult
    Public Property HandleHeightMM As Integer
    Public Property HandleOffsetMM As Integer
End Class

Public Class FerramentaRulesEngine

    Private ReadOnly _connStr As String

    Public Sub New(connStr As String)
        _connStr = connStr
    End Sub

    Public Function ResolveHandleRule(
        schemaId As Integer,
        aperturaTipo As Integer,
        ruoloAnta As Integer,
        manoDx As Integer,
        cavaAltezzaMM As Integer,
        cavaLarghezzaMM As Integer
    ) As FerramentaRulesResult

        Dim result As New FerramentaRulesResult()

        If String.IsNullOrWhiteSpace(_connStr) Then Return result
        If schemaId <= 0 Then Return result

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT
    handle_height_mm,
    handle_offset_mm
FROM FerramentaRegole
WHERE attiva = 1
  AND schema_id = @schema_id
  AND apertura_tipo = @apertura_tipo
  AND ruolo_anta = @ruolo_anta
  AND (mano_dx = 0 OR mano_dx = @mano_dx)
  AND @cava_h BETWEEN cava_min_mm AND cava_max_mm
  AND (
        larghezza_min_mm = 0
        OR larghezza_max_mm = 0
        OR @cava_w BETWEEN larghezza_min_mm AND larghezza_max_mm
      )
ORDER BY priorita ASC, id ASC
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@schema_id", schemaId)
                cmd.Parameters.AddWithValue("@apertura_tipo", aperturaTipo)
                cmd.Parameters.AddWithValue("@ruolo_anta", ruoloAnta)
                cmd.Parameters.AddWithValue("@mano_dx", manoDx)
                cmd.Parameters.AddWithValue("@cava_h", cavaAltezzaMM)
                cmd.Parameters.AddWithValue("@cava_w", cavaLarghezzaMM)

                Using rd As SQLiteDataReader = cmd.ExecuteReader()
                    If rd.Read() Then
                        result.HandleHeightMM = NzInt(rd("handle_height_mm"))
                        result.HandleOffsetMM = NzInt(rd("handle_offset_mm"))
                    End If
                End Using
            End Using
        End Using

        Return result
    End Function

    Private Function NzInt(value As Object) As Integer
        If value Is Nothing OrElse IsDBNull(value) Then Return 0
        Dim n As Integer = 0
        Integer.TryParse(value.ToString(), n)
        Return n
    End Function

End Class