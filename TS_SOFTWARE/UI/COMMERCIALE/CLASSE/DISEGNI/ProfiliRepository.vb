Option Strict On
Imports System.Data.SQLite
Imports System.Collections.Generic
Imports System.Diagnostics

'=========================================================
' CLASSE: ProfiliRepository
'---------------------------------------------------------
' SCOPO:
' - Carica dati tecnici dei profili dal DB (SQLite)
' - Espone anche IProfiliMisureProvider per il FrameGeometryBuilder
'
' REGOLE:
' - A = ESTERNO  -> SpessoreEsternoMM
' - B = INTERNO  -> SpessoreInternoMM
' - F = ZETA
' - I = SORMONTO ANTA
' - J = RIENTRO ANTA
'
' NOTE:
' - Cache in memoria per evitare query ripetute durante il disegno
'=========================================================
Public Class ProfiliRepository
    Implements IProfiliMisureProvider

    Private ReadOnly _connStr As String

    ' Cache ProfiloMisure (profilo_id -> misure)
    Private ReadOnly _cacheMisure As New Dictionary(Of Integer, ProfiloMisure)()

    Public Sub New(connStr As String)
        _connStr = connStr
    End Sub

    '=========================================================
    ' IMPLEMENTAZIONE IProfiliMisureProvider
    '=========================================================
    Public Function GetMisure(profiloId As Integer) As ProfiloMisure Implements IProfiliMisureProvider.GetMisure
        Return CaricaProfiloMisure(profiloId)
    End Function

    '=========================================================
    ' FUNZIONE (compatibilità):
    ' - Legge A, B, I, J da ProfiliTecnici_Misure
    ' - Ritorna MisureProfilo (vecchio DTO)
    '=========================================================
    Public Function CaricaMisureAB(profiloId As Integer) As MisureProfilo
        If profiloId <= 0 Then Return Nothing

        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
                SELECT A, B, I, J
                FROM ProfiliTecnici_Misure
                WHERE profilo_id = @pid
                LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@pid", profiloId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return Nothing

                    Dim m As New MisureProfilo()
                    m.ProfiloId = profiloId
                    m.A = NzInt(rd("A")) ' esterno
                    m.B = NzInt(rd("B")) ' interno
                    m.I = NzInt(rd("I")) ' sormonto anta
                    m.J = NzInt(rd("J")) ' rientro anta
                    Return m
                End Using
            End Using
        End Using
    End Function

    '=========================================================
    ' CARICA MISURE PROFILO COMPLETE
    ' - A = esterno
    ' - B = interno
    ' - F = zeta
    ' - I = sormonto anta
    ' - J = rientro anta
    '=========================================================
    Public Function CaricaProfiloMisure(profiloId As Integer) As ProfiloMisure
        If profiloId <= 0 Then Return Nothing

        '-----------------------------------------------------
        ' 0) CACHE
        '-----------------------------------------------------
        If _cacheMisure.ContainsKey(profiloId) Then
            Return _cacheMisure(profiloId)
        End If

        '-----------------------------------------------------
        ' 1) DB READ
        '-----------------------------------------------------
        Using conn As New SQLiteConnection(_connStr)
            conn.Open()

            Using cmd As New SQLiteCommand("
                SELECT A, B, F, I, J, K
                FROM ProfiliTecnici_Misure
                WHERE profilo_id = @pid
                LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@pid", profiloId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return Nothing

                    Dim aEst As Integer = NzInt(rd("A")) ' A = esterno
                    Dim bInt As Integer = NzInt(rd("B")) ' B = interno

                    ' ZETA
                    Dim fZeta As Integer = NzInt(rd("F"))
                    Dim hasZ As Boolean = (fZeta > 0)

                    ' ANTA
                    Dim iSormonto As Integer = NzInt(rd("I"))
                    Dim jRientro As Integer = NzInt(rd("J"))
                    Dim kVetro As Integer = NzInt(rd("K"))

#If DEBUG Then
                    Debug.WriteLine($"[ProfiliRepository] pid={profiloId} A={aEst} B={bInt} F={fZeta} I={iSormonto} J={jRientro} HasZeta={hasZ}")
#End If

                    Dim m As New ProfiloMisure With {
    .ProfiloId = profiloId,
    .SpessoreEsternoMM = aEst,
    .SpessoreInternoMM = bInt,
    .HasZeta = hasZ,
    .ZetaMM = If(hasZ, fZeta, 0),
    .I = iSormonto,
    .J = jRientro,
    .K = kVetro
}

                    _cacheMisure(profiloId) = m
                    Return m
                End Using
            End Using
        End Using
    End Function

    '=========================================================
    ' FUNZIONE UTILE:
    ' - Svuota cache (se cambi DB o aggiorni misure)
    '=========================================================
    Public Sub ClearCache()
        _cacheMisure.Clear()
    End Sub

    '=========================================================
    ' HELPER DBNull-safe
    '=========================================================
    Private Shared Function NzInt(v As Object) As Integer
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0
        Dim n As Integer
        If Integer.TryParse(v.ToString(), n) Then Return n
        Return 0
    End Function

End Class