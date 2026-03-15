Option Strict On

Imports System.Data.SQLite

'=========================================================
' CLASSE: ManiglieRepository
'---------------------------------------------------------
' SCOPO:
' - gestire lettura dati maniglie dal database
' - caricare:
'   * maniglia
'   * colori
'   * parti del disegno
'=========================================================
Public Class ManiglieRepository

    Private ReadOnly _connStr As String

    Public Sub New(connStr As String)
        _connStr = connStr
    End Sub

    '=========================================================
    ' CARICA MANIGLIA
    '=========================================================
    Public Function GetManigliaById(id As Integer) As ManigliaInfo

        If id <= 0 Then Return Nothing

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT *
FROM Maniglie
WHERE id=@id
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@id", id)

                Using rd = cmd.ExecuteReader()

                    If Not rd.Read() Then Return Nothing

                    Dim m As New ManigliaInfo()

                    m.Id = Convert.ToInt32(rd("id"))
                    m.Codice = rd("codice").ToString()
                    m.Descrizione = rd("descrizione").ToString()
                    m.Marchio = rd("marchio").ToString()
                    m.Modello = rd("modello").ToString()
                    m.TipoManiglia = rd("tipo_maniglia").ToString()
                    m.DisegnoId = Convert.ToInt32(rd("disegno_id"))
                    m.Attiva = Convert.ToInt32(rd("attiva")) = 1

                    '=====================================================
                    ' NUOVO CAMPO: passante
                    ' - 0 = non passante
                    ' - 1 = passante
                    '=====================================================
                    If HasColumn(rd, "passante") AndAlso Not IsDBNull(rd("passante")) Then
                        m.Passante = (Convert.ToInt32(rd("passante")) = 1)
                    Else
                        m.Passante = False
                    End If

                    Return m

                End Using

            End Using
        End Using

    End Function

    '=========================================================
    ' CARICA COLORE MANIGLIA
    '=========================================================
    Public Function GetColoreById(id As Integer) As ManigliaColoreInfo

        If id <= 0 Then Return Nothing

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT *
FROM ManiglieColori
WHERE id=@id
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@id", id)

                Using rd = cmd.ExecuteReader()

                    If Not rd.Read() Then Return Nothing

                    Dim c As New ManigliaColoreInfo()

                    c.Id = Convert.ToInt32(rd("id"))
                    c.ManigliaId = Convert.ToInt32(rd("maniglia_id"))
                    c.NomeColore = rd("nome_colore").ToString()
                    c.FillColor = rd("fill_color").ToString()
                    c.BorderColor = rd("border_color").ToString()
                    c.Attiva = Convert.ToInt32(rd("attiva")) = 1

                    Return c

                End Using

            End Using
        End Using

    End Function

    '=========================================================
    ' CARICA PARTI DISEGNO MANIGLIA
    '=========================================================
    Public Function GetPartiDisegno(disegnoId As Integer) As List(Of ManigliaDisegnoParte)

        Dim lista As New List(Of ManigliaDisegnoParte)

        If disegnoId <= 0 Then Return lista

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT *
FROM ManiglieDisegnoParti
WHERE disegno_id=@id
ORDER BY ordine;", conn)

                cmd.Parameters.AddWithValue("@id", disegnoId)

                Using rd = cmd.ExecuteReader()

                    While rd.Read()

                        Dim p As New ManigliaDisegnoParte()

                        p.Id = Convert.ToInt32(rd("id"))
                        p.DisegnoId = Convert.ToInt32(rd("disegno_id"))
                        p.Ordine = Convert.ToInt32(rd("ordine"))
                        p.Tipo = rd("tipo").ToString()

                        p.X = Convert.ToSingle(rd("x"))
                        p.Y = Convert.ToSingle(rd("y"))
                        p.Width = Convert.ToSingle(rd("width"))
                        p.Height = Convert.ToSingle(rd("height"))

                        p.X2 = Convert.ToSingle(rd("x2"))
                        p.Y2 = Convert.ToSingle(rd("y2"))

                        p.Thickness = Convert.ToSingle(rd("thickness"))

                        p.FillMode = Convert.ToInt32(rd("fill_mode")) = 1
                        p.BorderMode = Convert.ToInt32(rd("border_mode")) = 1

                        p.Radius = Convert.ToSingle(rd("radius"))

                        lista.Add(p)

                    End While

                End Using

            End Using
        End Using

        Return lista

    End Function

    '=========================================================
    ' HELPER: verifica se il DataReader contiene una colonna
    '=========================================================
    Private Function HasColumn(rd As SQLiteDataReader, columnName As String) As Boolean

        For i As Integer = 0 To rd.FieldCount - 1
            If String.Equals(rd.GetName(i), columnName, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next

        Return False

    End Function

End Class