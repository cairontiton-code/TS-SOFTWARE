Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Data.SQLite
Imports System.Drawing
Imports System.Windows.Forms
'=========================================================
' SqliteColoriProvider
'---------------------------------------------------------
' SCOPO:
' - Dato ColoreInternoId/ColoreEsternoId (ID in ColoriPerMarcaProfilo)
'   risale a pellicola_id
' - Poi legge PellicoleCatalogo.hex (fill) e PellicoleCatalogo.color_border (border)
' - Ritorna FrameColorStyle pronto per il renderer
' - Cache per evitare query ad ogni Paint
'=========================================================
Public Class SqliteColoriProvider
    Implements IColoriProvider

    Private ReadOnly _connStr As String

    ' Cache: chiave = "intId|estId"
    Private ReadOnly _cache As New Dictionary(Of String, FrameColorStyle)(StringComparer.Ordinal)

    Public Sub New(connStr As String)
        _connStr = connStr
    End Sub

    Public Function GetColorStyle(coloreInternoId As Integer, coloreEsternoId As Integer) As FrameColorStyle _
        Implements IColoriProvider.GetColorStyle

        Dim key As String = $"{coloreInternoId}|{coloreEsternoId}"
        If _cache.ContainsKey(key) Then Return _cache(key)

        ' Fallback sicuro
        Dim style As New FrameColorStyle With {
            .FillInterno = Color.Gainsboro,
            .BorderInterno = Color.DimGray,
            .FillEsterno = Color.LightGray,
            .BorderEsterno = Color.DimGray
        }

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            ' 1) interno: ColoriPerMarcaProfilo.id -> pellicola_id
            Dim pelInt As Integer = GetPellicolaIdDaColoreMarca(conn, coloreInternoId)
            If pelInt > 0 Then
                Dim fillI As Color, borderI As Color
                GetColoriDaPellicola(conn, pelInt, fillI, borderI)
                style.FillInterno = fillI
                style.BorderInterno = borderI
            End If

            ' 2) esterno: ColoriPerMarcaProfilo.id -> pellicola_id
            Dim pelEst As Integer = GetPellicolaIdDaColoreMarca(conn, coloreEsternoId)
            If pelEst > 0 Then
                Dim fillE As Color, borderE As Color
                GetColoriDaPellicola(conn, pelEst, fillE, borderE)
                style.FillEsterno = fillE
                style.BorderEsterno = borderE
            End If
        End Using

        _cache(key) = style
        Return style

    End Function

    '---------------------------------------------------------
    ' Legge pellicola_id da ColoriPerMarcaProfilo
    '---------------------------------------------------------
    Private Function GetPellicolaIdDaColoreMarca(conn As SQLiteConnection, coloreMarcaId As Integer) As Integer

        If coloreMarcaId <= 0 Then Return 0

        Using cmd As New SQLiteCommand("
            SELECT pellicola_id
            FROM ColoriPerMarcaProfilo
            WHERE id = @id
            LIMIT 1;", conn)

            cmd.Parameters.AddWithValue("@id", coloreMarcaId)

            Dim o As Object = cmd.ExecuteScalar()
            If o Is Nothing OrElse o Is DBNull.Value Then Return 0

            Dim v As Integer
            If Integer.TryParse(o.ToString(), v) Then Return v
            Return 0
        End Using

    End Function

    '---------------------------------------------------------
    ' Legge hex + color_border da PellicoleCatalogo
    '---------------------------------------------------------
    Private Sub GetColoriDaPellicola(conn As SQLiteConnection,
                                    pellicolaId As Integer,
                                    ByRef fill As Color,
                                    ByRef border As Color)

        fill = Color.Gainsboro
        border = Color.DimGray

        If pellicolaId <= 0 Then Exit Sub

        Using cmd As New SQLiteCommand("
            SELECT hex, color_border
            FROM PellicoleCatalogo
            WHERE id = @id
            LIMIT 1;", conn)

            cmd.Parameters.AddWithValue("@id", pellicolaId)

            Using rd As SQLiteDataReader = cmd.ExecuteReader()
                If Not rd.Read() Then Exit Sub

                Dim hexFill As String = If(rd("hex") Is DBNull.Value, "", rd("hex").ToString())
                Dim hexBorder As String = If(rd("color_border") Is DBNull.Value, "", rd("color_border").ToString())

                ' Fill
                Dim cFill As Color = ParseHexColor(hexFill, Color.Gainsboro)
                fill = cFill

                ' Border: se vuoto uso un DarkDark del fill (bello leggibile)
                If String.IsNullOrWhiteSpace(hexBorder) Then
                    border = ControlPaint.DarkDark(cFill)
                Else
                    border = ParseHexColor(hexBorder, ControlPaint.DarkDark(cFill))
                End If

            End Using
        End Using

    End Sub

    '---------------------------------------------------------
    ' Parser HEX robusto: "#RRGGBB" o "#AARRGGBB"
    '---------------------------------------------------------
    Private Function ParseHexColor(hex As String, fallback As Color) As Color

        If String.IsNullOrWhiteSpace(hex) Then Return fallback

        Dim s As String = hex.Trim()
        If s.StartsWith("#"c) Then s = s.Substring(1)

        Try
            If s.Length = 6 Then
                Dim r As Integer = Convert.ToInt32(s.Substring(0, 2), 16)
                Dim g As Integer = Convert.ToInt32(s.Substring(2, 2), 16)
                Dim b As Integer = Convert.ToInt32(s.Substring(4, 2), 16)
                Return Color.FromArgb(255, r, g, b)

            ElseIf s.Length = 8 Then
                Dim a As Integer = Convert.ToInt32(s.Substring(0, 2), 16)
                Dim r As Integer = Convert.ToInt32(s.Substring(2, 2), 16)
                Dim g As Integer = Convert.ToInt32(s.Substring(4, 2), 16)
                Dim b As Integer = Convert.ToInt32(s.Substring(6, 2), 16)
                Return Color.FromArgb(a, r, g, b)
            End If

        Catch
            ' se fallisce torno fallback
        End Try

        Return fallback
    End Function

    ' (opzionale) se cambi colori durante runtime e vuoi ricaricare
    Public Sub ClearCache()
        _cache.Clear()
    End Sub

End Class
