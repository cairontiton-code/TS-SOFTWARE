Option Strict On

Imports System
Imports System.Data
Imports System.Data.SQLite
Imports TS_SOFTWARE.TS_SOFTWARE.CellsJson
Imports System.Text.Json
Imports System.Text.Json.Serialization

'=========================================================
' CutListStagingService
'---------------------------------------------------------
' SCOPO:
' - Un UNICO posto per gestire le LISTE TAGLIO PROVVISORIE (staging)
'   Vetri (ORA), Barre PVC / Rinforzi / ecc (DOPO)
'
' REGOLE:
' - Dati staging comandati da UserId
' - Alla chiusura form: ClearAllForUser(UserId)
' - Rebuild = DELETE + INSERT (staging, sempre rigenerato)
'=========================================================
Public NotInheritable Class CutListStagingService

    Private ReadOnly _connStr As String

    Public Sub New(connStr As String)
        If String.IsNullOrWhiteSpace(connStr) Then Throw New ArgumentException("connStr mancante.")
        _connStr = connStr
    End Sub
    '=========================================================
    ' DTO MINIMI per leggere modello.DivisioniJson
    '=========================================================
    Private Class DivJsonRoot
        Public Property Version As Integer
        Public Property Unit As String
        Public Property Frame As DivJsonFrame
        Public Property Divisioni As DivJsonDivisioni
    End Class

    Private Class DivJsonFrame
        Public Property RootRef As String
        Public Property W As Integer
        Public Property H As Integer
    End Class

    Private Class DivJsonDivisioni
        Public Property Enabled As Boolean
        Public Property Items As List(Of DivJsonItem)
    End Class

    Private Class DivJsonItem
        Public Property NodeId As Integer
        Public Property Type As Integer
        Public Property Enabled As Boolean
        Public Property Pos As DivJsonPos
        Public Property Sezione As DivJsonSezione
        Public Property CellIndex As Integer

        ' ✅ AGGIUNGI QUESTA (così Deserialize prende LenMM dal JSON)
        Public Property LenMM As Integer
    End Class

    Private Class DivJsonPos
        Public Property Axis As String
        Public Property Ratio As Double
        Public Property OffsetMM As Double
        Public Property Lock As Integer
    End Class

    Private Class DivJsonSezione
        Public Property AMM As Integer
        Public Property BMM As Integer
        Public Property Profilo As DivJsonProfilo

        ' ✅ AGGIUNGI QUESTA
        Public Property Rinforzo As DivJsonRinforzo
    End Class

    Private Class DivJsonRinforzo
        Public Property Enabled As Boolean
        Public Property ProfiloId As Integer
    End Class

    Private Class DivJsonProfilo
        Public Property ProfiloId As Integer
    End Class


    '=========================================================
    ' DTO MINIMI per leggere AccoppiatoriJson (TOP/RIGHT/BOTTOM/LEFT)
    '=========================================================
    Private Class AccJsonNode
        Public Property NodeId As Integer
        Public Property ProfiloId As Integer
        Public Property SporgenzaMM As Integer
        Public Property Ordine As Integer

        ' snap possibili (dipende dal lato)
        Public Property SnapL As Integer
        Public Property SnapR As Integer
        Public Property SnapT As Integer
        Public Property SnapB As Integer

        ' misura già calcolata
        Public Property LenMM As Integer
    End Class

    Private Function ParseAccNodes(json As String) As List(Of AccJsonNode)

        Dim res As New List(Of AccJsonNode)()

        If String.IsNullOrWhiteSpace(json) Then
            Return res
        End If

        Try
            Dim opt As New JsonSerializerOptions With {
            .PropertyNameCaseInsensitive = True
        }

            Dim lst As List(Of AccJsonNode) =
            JsonSerializer.Deserialize(Of List(Of AccJsonNode))(json, opt)

            If lst Is Nothing Then
                Return res
            End If

            For Each n In lst
                If n Is Nothing Then Continue For
                If n.NodeId <= 0 Then Continue For
                If n.ProfiloId <= 0 Then Continue For

                res.Add(n)
            Next

        Catch
            Return New List(Of AccJsonNode)()
        End Try

        Return res

    End Function
    '=========================================================
    ' PUBLIC: inizializza schema (Vetri + Barre)
    '=========================================================
    Public Sub EnsureSchema()
        EnsureSchema_Vetri()
        EnsureSchema_Barre()
        EnsureSchema_Fermavetro()
    End Sub

    '=========================================================
    ' PUBLIC: pulizia totale staging per utente (quando esci dal form)
    '=========================================================
    Public Sub ClearAllForUser(userId As String)
        If String.IsNullOrWhiteSpace(userId) Then Exit Sub

        ClearVetriForUser(userId)
        ClearBarreForUser(userId)
        ClearAnteForUser(userId)
        ClearFermavetroForUser(userId)
    End Sub

#Region "========================= VETRI (GIÀ OK) ========================="

    '---------------------------------------------------------
    ' Crea tabella Vetri staging + colonne costo (€/mq)
    '---------------------------------------------------------
    Public Sub EnsureSchema_Vetri()

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using cmd As New SQLiteCommand("
CREATE TABLE IF NOT EXISTS ElementiInLavorazioneVetro (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId        TEXT    NOT NULL,
    ElementoGuid  TEXT    NOT NULL,
    Origine       TEXT    NOT NULL DEFAULT 'CATALOGO',
    OfferItemId   INTEGER NULL,
    Vista         INTEGER NOT NULL DEFAULT 0,
    CellIndex     INTEGER NOT NULL,
    VetroId       INTEGER NOT NULL,
    W_mm          INTEGER NOT NULL,
    H_mm          INTEGER NOT NULL,
    Quantita      INTEGER NOT NULL DEFAULT 1,
    FornitoreId   INTEGER NULL,
    PrezzoMq      REAL    NOT NULL DEFAULT 0,
    AreaMq        REAL    NOT NULL DEFAULT 0,
    CostoTot      REAL    NOT NULL DEFAULT 0,
    UpdatedUtc    TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
);", cn)
                cmd.ExecuteNonQuery()
            End Using

            EnsureColumnExists(cn, "ElementiInLavorazioneVetro", "FornitoreId", "INTEGER NULL")
            EnsureColumnExists(cn, "ElementiInLavorazioneVetro", "PrezzoMq", "REAL NOT NULL DEFAULT 0")
            EnsureColumnExists(cn, "ElementiInLavorazioneVetro", "AreaMq", "REAL NOT NULL DEFAULT 0")
            EnsureColumnExists(cn, "ElementiInLavorazioneVetro", "CostoTot", "REAL NOT NULL DEFAULT 0")

            Using cmd As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS IX_EILV_User_Elemento
ON ElementiInLavorazioneVetro (UserId, ElementoGuid);", cn)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New SQLiteCommand("
CREATE UNIQUE INDEX IF NOT EXISTS UX_EILV_UniqueCell
ON ElementiInLavorazioneVetro (UserId, ElementoGuid, Vista, CellIndex);", cn)
                cmd.ExecuteNonQuery()
            End Using

        End Using
    End Sub

    Public Sub ClearVetriForUser(userId As String)
        If String.IsNullOrWhiteSpace(userId) Then Exit Sub

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()
            Using cmd As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneVetro
WHERE UserId = @u;", cn)
                cmd.Parameters.AddWithValue("@u", userId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub RebuildVetri(userId As String,
                        elementoGuid As String,
                        origine As String,
                        offerItemId As Integer?,
                        vista As Integer,
                        ctx As FrameGeometryContext,
                        modello As ModelloElemento)

        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub
        If ctx Is Nothing OrElse modello Is Nothing Then Exit Sub

        '====================================================
        ' REGOLA:
        ' - per il calcolo e salvataggio vetri usiamo sempre
        '   la geometria delle celle interne
        ' - così la misura vetro NON cambia tra vista interna
        '   ed esterna
        '====================================================
        Dim listaCelle = ctx.CelleInterno
        If listaCelle Is Nothing OrElse listaCelle.Count = 0 Then Exit Sub

        Dim cellsJson As String = If(modello.CellsJson, "")
        Dim origineSafe As String = If(String.IsNullOrWhiteSpace(origine), "CATALOGO", origine.Trim())

        Dim profiloLeftId As Integer = 0
        Try
            profiloLeftId = modello.LeftProfiloId
        Catch
            profiloLeftId = 0
        End Try

        Dim offsetTelaioMm As Integer = GetOffsetVetroMm(profiloLeftId)

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using tr = cn.BeginTransaction()

                Using cmdDel As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneVetro
WHERE UserId = @u;", cn, tr)

                    cmdDel.Parameters.AddWithValue("@u", userId)
                    cmdDel.ExecuteNonQuery()
                End Using

                Using cmdIns As New SQLiteCommand("
INSERT INTO ElementiInLavorazioneVetro
(UserId, ElementoGuid, Origine, OfferItemId, Vista, CellIndex, VetroId, W_mm, H_mm, Quantita, FornitoreId, PrezzoMq, AreaMq, CostoTot, UpdatedUtc)
VALUES
(@u, @eg, @or, @oi, @v, @ci, @vid, @w, @h, @q, @fid, @pmq, @amq, @ctot, strftime('%Y-%m-%dT%H:%M:%fZ','now'));", cn, tr)

                    cmdIns.Parameters.Add("@u", DbType.String)
                    cmdIns.Parameters.Add("@eg", DbType.String)
                    cmdIns.Parameters.Add("@or", DbType.String)
                    cmdIns.Parameters.Add("@oi", DbType.Int32)
                    cmdIns.Parameters.Add("@v", DbType.Int32)
                    cmdIns.Parameters.Add("@ci", DbType.Int32)
                    cmdIns.Parameters.Add("@vid", DbType.Int32)
                    cmdIns.Parameters.Add("@w", DbType.Int32)
                    cmdIns.Parameters.Add("@h", DbType.Int32)
                    cmdIns.Parameters.Add("@q", DbType.Int32)
                    cmdIns.Parameters.Add("@fid", DbType.Int32)
                    cmdIns.Parameters.Add("@pmq", DbType.Double)
                    cmdIns.Parameters.Add("@amq", DbType.Double)
                    cmdIns.Parameters.Add("@ctot", DbType.Double)

                    For i As Integer = 0 To listaCelle.Count - 1

                        Dim c = listaCelle(i)
                        If c Is Nothing Then Continue For
                        If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For

                        Dim itV2 As TS_SOFTWARE.CellsJsonV2.CellItem =
                        TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(cellsJson, i)

                        If itV2 Is Nothing Then Continue For
                        If Not itV2.Enabled Then Continue For
                        If itV2.Schema Is Nothing Then Continue For
                        If itV2.Schema.Modules Is Nothing OrElse itV2.Schema.Modules.Count = 0 Then Continue For

                        Dim wCellMm As Integer = CInt(Math.Round(c.Rect.Width))
                        Dim hCellMm As Integer = CInt(Math.Round(c.Rect.Height))

                        For m As Integer = 0 To itV2.Schema.Modules.Count - 1

                            Dim modV2 As TS_SOFTWARE.CellsJsonV2.CellModule = itV2.Schema.Modules(m)
                            If modV2 Is Nothing Then Continue For
                            If Not modV2.Enabled Then Continue For

                            Dim ratio As Double = 1.0R
                            If modV2.Split IsNot Nothing AndAlso modV2.Split.Ratio > 0 Then
                                ratio = modV2.Split.Ratio
                            End If

                            Dim wModuloMm As Integer = wCellMm
                            Dim hModuloMm As Integer = hCellMm

                            If itV2.Schema.Modules.Count > 1 Then
                                wModuloMm = CInt(Math.Round(wCellMm * ratio))
                            End If

                            If wModuloMm <= 0 Then wModuloMm = wCellMm
                            If hModuloMm <= 0 Then hModuloMm = hCellMm

                            '====================================================
                            ' CASO 1: VETRO DIRETTO DEL MODULO (FISSO ROOT / MODULO)
                            ' REGOLA:
                            ' - usa sempre la cella interna
                            '====================================================
                            If modV2.Fill IsNot Nothing AndAlso
                           modV2.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) AndAlso
                           modV2.Fill.VetroId > 0 Then

                                Dim vetroId As Integer = modV2.Fill.VetroId
                                Dim wFinal As Integer = Math.Max(1, wModuloMm - (2 * offsetTelaioMm))
                                Dim hFinal As Integer = Math.Max(1, hModuloMm - (2 * offsetTelaioMm))

                                InsertStagingVetro(
                                cmdIns:=cmdIns,
                                cn:=cn,
                                tr:=tr,
                                userId:=userId,
                                elementoGuid:=elementoGuid,
                                origineSafe:=origineSafe,
                                offerItemId:=offerItemId,
                                vista:=vista,
                                cellIndexStaging:=GetCellIndexModulo(i, m, itV2.Schema.Modules.Count),
                                vetroId:=vetroId,
                                wFinal:=wFinal,
                                hFinal:=hFinal
                            )
                            End If

                            '====================================================
                            ' CASO 2: VETRI DENTRO ANTA
                            ' REGOLA:
                            ' - calcolo sempre basato sulla geometria interna
                            '====================================================
                            If modV2.Role = CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA) Then

                                Dim profiloAntaId As Integer = modello.AntaProfiloId

                                If modV2.Profiles IsNot Nothing AndAlso
                               modV2.Profiles.Anta IsNot Nothing AndAlso
                               modV2.Profiles.Anta.ProfiloId > 0 Then

                                    profiloAntaId = modV2.Profiles.Anta.ProfiloId
                                End If

                                Dim offsetAntaMm As Integer = GetOffsetVetroMm(profiloAntaId)

                                Dim spInt As Integer = 40
                                Dim sormontoI As Integer = 0
                                Dim rientroJ As Integer = 0

                                If profiloAntaId > 0 Then
                                    Dim repo As New ProfiliRepository(_connStr)
                                    Dim mis = repo.GetMisure(profiloAntaId)

                                    If mis IsNot Nothing Then
                                        If mis.SpessoreInternoMM > 0 Then spInt = mis.SpessoreInternoMM
                                        If mis.I > 0 Then sormontoI = mis.I
                                        If mis.J > 0 Then rientroJ = mis.J
                                    End If
                                End If

                                '====================================================
                                ' REGOLA TEMPORANEA:
                                ' - finché non gestiamo fermavetro / sede vetro
                                ' - il calcolo vetro deve usare sempre la stessa
                                '   geometria interna
                                '====================================================
                                Dim spAnta As Integer = spInt

                                Dim telaioLeftPresente As Boolean = (modello.LeftProfiloId > 0)
                                Dim telaioRightPresente As Boolean = (modello.RightProfiloId > 0)
                                Dim telaioTopPresente As Boolean = (modello.TopProfiloId > 0)
                                Dim telaioBottomPresente As Boolean = (modello.BottomProfiloId > 0)

                                If itV2.Schema.Modules.Count = 2 Then
                                    If m = 0 Then
                                        telaioRightPresente = False
                                    ElseIf m = 1 Then
                                        telaioLeftPresente = False
                                    End If
                                End If

                                '====================================================
                                ' ESTENSIONI REALI ANTA
                                ' - lato telaio presente  -> sormonto I
                                ' - lato telaio assente   -> rientro J
                                '====================================================
                                Dim extLeft As Integer
                                Dim extRight As Integer
                                Dim extTop As Integer
                                Dim extBottom As Integer

                                If telaioLeftPresente Then
                                    extLeft = sormontoI
                                Else
                                    extLeft = -rientroJ
                                End If

                                If telaioRightPresente Then
                                    extRight = sormontoI
                                Else
                                    extRight = -rientroJ
                                End If

                                If telaioTopPresente Then
                                    extTop = sormontoI
                                Else
                                    extTop = -rientroJ
                                End If

                                If telaioBottomPresente Then
                                    extBottom = sormontoI
                                Else
                                    extBottom = -rientroJ
                                End If

                                Dim wAntaReale As Integer = wModuloMm + extLeft + extRight
                                Dim hAntaReale As Integer = hModuloMm + extTop + extBottom

                                If wAntaReale < 1 Then wAntaReale = 1
                                If hAntaReale < 1 Then hAntaReale = 1

                                Dim wInnerLight As Integer = wAntaReale - (2 * spAnta)
                                Dim hInnerLight As Integer = hAntaReale - (2 * spAnta)

                                If wInnerLight < 1 Then wInnerLight = 1
                                If hInnerLight < 1 Then hInnerLight = 1

                                If modV2.InnerCells IsNot Nothing AndAlso modV2.InnerCells.Count > 0 Then
                                    For innerIdx As Integer = 0 To modV2.InnerCells.Count - 1

                                        Dim inner = modV2.InnerCells(innerIdx)
                                        If inner Is Nothing Then Continue For
                                        If Not inner.Enabled Then Continue For
                                        If inner.Fill Is Nothing Then Continue For
                                        If inner.Fill.Kind <> CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) Then Continue For
                                        If inner.Fill.VetroId <= 0 Then Continue For

                                        Dim vetroId As Integer = inner.Fill.VetroId

                                        ' caso base attuale: una inner cell = tutta la luce anta
                                        Dim wInnerCellMm As Integer = wInnerLight
                                        Dim hInnerCellMm As Integer = hInnerLight

                                        Dim wFinal As Integer = Math.Max(1, wInnerCellMm - (2 * offsetAntaMm))
                                        Dim hFinal As Integer = Math.Max(1, hInnerCellMm - (2 * offsetAntaMm))

                                        InsertStagingVetro(
                                        cmdIns:=cmdIns,
                                        cn:=cn,
                                        tr:=tr,
                                        userId:=userId,
                                        elementoGuid:=elementoGuid,
                                        origineSafe:=origineSafe,
                                        offerItemId:=offerItemId,
                                        vista:=vista,
                                        cellIndexStaging:=GetCellIndexAntaInner(i, m, innerIdx),
                                        vetroId:=vetroId,
                                        wFinal:=wFinal,
                                        hFinal:=hFinal
                                    )

                                    Next
                                End If
                            End If

                        Next
                    Next
                End Using

                tr.Commit()
            End Using
        End Using
    End Sub

    Private Function GetCellIndexModulo(cellIndex As Integer, moduleIndex As Integer, modulesCount As Integer) As Integer
        Dim res As Integer = cellIndex
        If modulesCount > 1 Then
            res = (cellIndex * 100) + moduleIndex
        End If
        Return res
    End Function

    Private Function GetCellIndexAntaInner(cellIndex As Integer, moduleIndex As Integer, innerIndex As Integer) As Integer
        Return (cellIndex * 10000) + (moduleIndex * 100) + innerIndex
    End Function

    Private Sub InsertStagingVetro(cmdIns As SQLiteCommand,
                               cn As SQLiteConnection,
                               tr As SQLiteTransaction,
                               userId As String,
                               elementoGuid As String,
                               origineSafe As String,
                               offerItemId As Integer?,
                               vista As Integer,
                               cellIndexStaging As Integer,
                               vetroId As Integer,
                               wFinal As Integer,
                               hFinal As Integer)

        Dim qta As Integer = 1

        Dim fornitoreId As Integer = 0
        Dim prezzoMq As Double = GetPrezzoMqVetro(vetroId, fornitoreId, cn, tr)

        Dim areaMq As Double = (CDbl(wFinal) * CDbl(hFinal)) / 1000000.0R
        Dim costoTot As Double = prezzoMq * areaMq * CDbl(qta)

        costoTot = Math.Round(costoTot, 2, MidpointRounding.AwayFromZero)
        prezzoMq = Math.Round(prezzoMq, 4, MidpointRounding.AwayFromZero)
        areaMq = Math.Round(areaMq, 6, MidpointRounding.AwayFromZero)

        cmdIns.Parameters("@u").Value = userId
        cmdIns.Parameters("@eg").Value = elementoGuid
        cmdIns.Parameters("@or").Value = origineSafe

        If offerItemId.HasValue Then
            cmdIns.Parameters("@oi").Value = offerItemId.Value
        Else
            cmdIns.Parameters("@oi").Value = DBNull.Value
        End If

        cmdIns.Parameters("@v").Value = vista
        cmdIns.Parameters("@ci").Value = cellIndexStaging
        cmdIns.Parameters("@vid").Value = vetroId
        cmdIns.Parameters("@w").Value = wFinal
        cmdIns.Parameters("@h").Value = hFinal
        cmdIns.Parameters("@q").Value = qta

        If fornitoreId > 0 Then
            cmdIns.Parameters("@fid").Value = fornitoreId
        Else
            cmdIns.Parameters("@fid").Value = DBNull.Value
        End If

        cmdIns.Parameters("@pmq").Value = prezzoMq
        cmdIns.Parameters("@amq").Value = areaMq
        cmdIns.Parameters("@ctot").Value = costoTot

        cmdIns.ExecuteNonQuery()
    End Sub

    Private Function GetOffsetVetroMm(profiloId As Integer) As Integer
        If profiloId <= 0 Then Return 0

        Try
            Using cn As New SQLiteConnection(_connStr)
                cn.Open()

                Using cmd As New SQLiteCommand("
SELECT A, B, K
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn)

                    cmd.Parameters.AddWithValue("@id", profiloId)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then Return 0

                        Dim aVal As Integer = 0
                        Dim bVal As Integer = 0
                        Dim kVal As Integer = 0

                        If Not IsDBNull(rd("A")) Then aVal = CInt(Math.Round(Convert.ToDouble(rd("A"))))
                        If Not IsDBNull(rd("B")) Then bVal = CInt(Math.Round(Convert.ToDouble(rd("B"))))
                        If Not IsDBNull(rd("K")) Then kVal = CInt(Math.Round(Convert.ToDouble(rd("K"))))

                        Dim off As Integer = aVal - (bVal + kVal)
                        If off < 0 Then off = 0
                        Return off
                    End Using
                End Using
            End Using
        Catch
            Return 0
        End Try
    End Function

    Private Function GetPrezzoMqVetro(vetroId As Integer,
                                  ByRef fornitoreId As Integer,
                                  cn As SQLiteConnection,
                                  tr As SQLiteTransaction) As Double

        fornitoreId = 0
        If vetroId <= 0 Then Return 0.0R
        If cn Is Nothing Then Return 0.0R

        Try
            Using cmd As New SQLiteCommand("
SELECT FornitoreId, PrezzoBase
FROM Vetri_Fornitori
WHERE VetroId = @vid
  AND IsRiferimento = 1
  AND IsAttivo = 1
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@vid", vetroId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return 0.0R

                    If Not IsDBNull(rd("FornitoreId")) Then fornitoreId = CInt(rd("FornitoreId"))
                    If IsDBNull(rd("PrezzoBase")) Then Return 0.0R

                    Dim p As Double = Convert.ToDouble(rd("PrezzoBase"))
                    If p < 0 Then p = 0
                    Return p
                End Using
            End Using
        Catch
            fornitoreId = 0
            Return 0.0R
        End Try
    End Function
#End Region

#Region "========================= BARRE (NUOVO) ========================="

    Public Sub EnsureSchema_Barre()

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            '=========================================================
            ' 1) CREATE TABLE (se non esiste)
            '=========================================================
            Using cmd As New SQLiteCommand("
CREATE TABLE IF NOT EXISTS ElementiInLavorazioneBarre (
    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId           TEXT    NOT NULL,
    ElementoGuid     TEXT    NOT NULL,

    CodiceArticolo   TEXT    NULL,

    Origine          TEXT    NOT NULL DEFAULT 'CATALOGO',
    OfferItemId      INTEGER NULL,
    Vista            INTEGER NOT NULL DEFAULT 0,

    Parte            INTEGER NOT NULL,
    Lato             INTEGER NOT NULL,
    Orientamento     INTEGER NOT NULL,

    ProfiloId        INTEGER NOT NULL DEFAULT 0,
    Descrizione      TEXT    NOT NULL DEFAULT '',

    LunghezzaMM      INTEGER NOT NULL DEFAULT 0,
    Quantita         INTEGER NOT NULL DEFAULT 1,

    Angolo1          INTEGER NOT NULL DEFAULT 45,
    Angolo2          INTEGER NOT NULL DEFAULT 45,

    ColoreInternoId  INTEGER NOT NULL DEFAULT 0,
    ColoreEsternoId  INTEGER NOT NULL DEFAULT 0,
    PellicolaLati    INTEGER NOT NULL DEFAULT 0,

    FornitoreId      INTEGER NULL,
    PrezzoML         REAL    NOT NULL DEFAULT 0,
    Metri            REAL    NOT NULL DEFAULT 0,
    CostoTot         REAL    NOT NULL DEFAULT 0,

    ParentBarraId    INTEGER NULL,
    DivNodeId        INTEGER NOT NULL DEFAULT -1,
    CellIndex        INTEGER NOT NULL DEFAULT -1,

    ZetaRefilataMM   INTEGER NOT NULL DEFAULT 0,

    Note             TEXT    NULL,
    UpdatedUtc       TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
);", cn)
                cmd.ExecuteNonQuery()
            End Using

            '=========================================================
            ' 2) MIGRAZIONI (colonne aggiunte dopo)
            '=========================================================
            EnsureColumnExists(cn, "ElementiInLavorazioneBarre", "CodiceArticolo", "TEXT NULL")
            EnsureColumnExists(cn, "ElementiInLavorazioneBarre", "Angolo1", "INTEGER NOT NULL DEFAULT 45")
            EnsureColumnExists(cn, "ElementiInLavorazioneBarre", "Angolo2", "INTEGER NOT NULL DEFAULT 45")
            EnsureColumnExists(cn, "ElementiInLavorazioneBarre", "Note", "TEXT NULL")
            EnsureColumnExists(cn, "ElementiInLavorazioneBarre", "ZetaRefilataMM", "INTEGER NOT NULL DEFAULT 0")

            '=========================================================
            ' 3) INDEX base
            '=========================================================
            Using cmd As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS IX_EILB_User_Elemento
ON ElementiInLavorazioneBarre (UserId, ElementoGuid);", cn)
                cmd.ExecuteNonQuery()
            End Using

            '=========================================================
            ' 4) UNIQUE SOLO DIV (Parte=2)
            ' REGOLA (TUA): 1 riga = 1 DivNodeId
            ' ✅ MA: deve valere SOLO per il PADRE del DIV,
            '    altrimenti non puoi inserire FIGLI/RINFORZI sullo stesso DivNodeId
            '=========================================================

            ' elimina qualsiasi versione vecchia
            Using cmd As New SQLiteCommand("
DROP INDEX IF EXISTS UX_EILB_DIV_UniquePiece;", cn)
                cmd.ExecuteNonQuery()
            End Using

            ' ricrea indice unico corretto (solo PADRE DIV)
            Using cmd As New SQLiteCommand("
CREATE UNIQUE INDEX IF NOT EXISTS UX_EILB_DIV_UniquePiece
ON ElementiInLavorazioneBarre (UserId, ElementoGuid, Vista, Parte, DivNodeId)
WHERE Parte = 2 AND ParentBarraId IS NULL;", cn)
                cmd.ExecuteNonQuery()
            End Using

        End Using

    End Sub

    Public Sub ClearBarreForUser(userId As String)
        If String.IsNullOrWhiteSpace(userId) Then Exit Sub

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()
            Using cmd As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u;", cn)
                cmd.Parameters.AddWithValue("@u", userId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    Public Sub RebuildBarre_TelaioOnly(userId As String,
                                  elementoGuid As String,
                                  origine As String,
                                  offerItemId As Integer?,
                                  vista As Integer,
                                  ctx As FrameGeometryContext,
                                  modello As ModelloElemento)

        '========================================================
        ' SCOPO:
        ' - Rigenera SOLO le barre TELAIO (Parte=1) nello staging
        ' - DELETE + INSERT 4 lati
        ' - FIGLI: inseriti dentro InsertBarraTelaio (STEP 2)
        '
        ' REGOLA UFFICIALE:
        ' - LUNGHEZZE TELAIO = SEMPRE NOMINALI (mai ingombro: né ZETA né ACC)
        ' - ZetaRefilataMM è solo un campo, NON cambia LunghezzaMM telaio
        '========================================================

        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub
        If ctx Is Nothing OrElse modello Is Nothing Then Exit Sub

        Dim vistaSafe As Integer = vista
        If vistaSafe <> CInt(TipoVista.Interna) AndAlso vistaSafe <> CInt(TipoVista.Esterna) Then
            vistaSafe = CInt(TipoVista.Interna)
        End If

        Dim origineSafe As String = If(String.IsNullOrWhiteSpace(origine), "CATALOGO", origine.Trim())

        '========================================================
        ' LUNGHEZZE TELAIO:
        ' - SEMPRE NOMINALI
        '========================================================
        Dim wMm As Integer = Math.Max(1, modello.LarghezzaMM)
        Dim hMm As Integer = Math.Max(1, modello.AltezzaMM)

        Try
            If ctx IsNot Nothing AndAlso ctx.RectTelaioNominale.Width > 0 AndAlso ctx.RectTelaioNominale.Height > 0 Then
                wMm = Math.Max(1, CInt(Math.Round(ctx.RectTelaioNominale.Width)))
                hMm = Math.Max(1, CInt(Math.Round(ctx.RectTelaioNominale.Height)))
            End If
        Catch
            ' fallback: resta su modello
        End Try

#If DEBUG Then
        Debug.WriteLine($"[TELAIO-ONLY] wMm/hMm NOMINALI={wMm}/{hMm} | RectTelaioNominale={ctx.RectTelaioNominale.Width}/{ctx.RectTelaioNominale.Height} | RectIngombroTot={ctx.RectIngombroTotale.Width}/{ctx.RectIngombroTotale.Height}")
#End If

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using tr = cn.BeginTransaction()

                '========================================================
                ' PELLICOLA (DB-aware):
                ' - IsStandard=1 non conta come pellicola
                ' - 1=entrambi, 2=solo esterno, 3=solo interno, 0=nessuna
                '========================================================
                Dim pellicola As Integer =
                CalcPellicolaLati_DB(modello.ColoreInternoId, modello.ColoreEsternoId, cn, tr)

                '========================================================
                ' DELETE SOLO TELAIO (Parte=1) per questo elemento/vista
                '========================================================
                Using cmdDel As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u
  AND ElementoGuid = @eg
  AND Vista = @v
  AND Parte = 1;", cn, tr)

                    cmdDel.Parameters.AddWithValue("@u", userId)
                    cmdDel.Parameters.AddWithValue("@eg", elementoGuid)
                    cmdDel.Parameters.AddWithValue("@v", vistaSafe)
                    cmdDel.ExecuteNonQuery()
                End Using

                '========================================================
                ' INSERT PADRE+FIGLI (ParentBarraId parametrico)
                ' - PADRE: @parentId = NULL
                ' - FIGLI: @parentId = Id del padre
                '========================================================
                Using cmdIns As New SQLiteCommand("
INSERT INTO ElementiInLavorazioneBarre
(UserId, ElementoGuid, CodiceArticolo, Origine, OfferItemId, Vista,
 Parte, Lato, Orientamento, ProfiloId, Descrizione,
 LunghezzaMM, Quantita, Angolo1, Angolo2,
 ColoreInternoId, ColoreEsternoId, PellicolaLati,
 FornitoreId, PrezzoML, Metri, CostoTot,
 ParentBarraId, DivNodeId, CellIndex, ZetaRefilataMM, Note, UpdatedUtc)
VALUES
(@u, @eg, @cod, @or, @oi, @v,
 @parte, @lato, @ori, @pid, @des,
 @len, @qta, @a1, @a2,
 @ci, @ce, @pel,
 @fid, @pml, @m, @ct,
 @parentId, -1, -1, @zeta, @note, strftime('%Y-%m-%dT%H:%M:%fZ','now'));", cn, tr)

                    ' base
                    cmdIns.Parameters.Add("@u", DbType.String)
                    cmdIns.Parameters.Add("@eg", DbType.String)
                    cmdIns.Parameters.Add("@cod", DbType.String)
                    cmdIns.Parameters.Add("@or", DbType.String)
                    cmdIns.Parameters.Add("@oi", DbType.Int32)
                    cmdIns.Parameters.Add("@v", DbType.Int32)

                    cmdIns.Parameters.Add("@parte", DbType.Int32)
                    cmdIns.Parameters.Add("@lato", DbType.Int32)
                    cmdIns.Parameters.Add("@ori", DbType.Int32)
                    cmdIns.Parameters.Add("@pid", DbType.Int32)
                    cmdIns.Parameters.Add("@des", DbType.String)

                    cmdIns.Parameters.Add("@len", DbType.Int32)
                    cmdIns.Parameters.Add("@qta", DbType.Int32)
                    cmdIns.Parameters.Add("@a1", DbType.Int32)
                    cmdIns.Parameters.Add("@a2", DbType.Int32)

                    cmdIns.Parameters.Add("@ci", DbType.Int32)
                    cmdIns.Parameters.Add("@ce", DbType.Int32)
                    cmdIns.Parameters.Add("@pel", DbType.Int32)

                    cmdIns.Parameters.Add("@fid", DbType.Int32)
                    cmdIns.Parameters.Add("@pml", DbType.Double)
                    cmdIns.Parameters.Add("@m", DbType.Double)
                    cmdIns.Parameters.Add("@ct", DbType.Double)

                    cmdIns.Parameters.Add("@parentId", DbType.Int64) ' NULL per PADRE, valorizzato per FIGLI
                    cmdIns.Parameters.Add("@zeta", DbType.Int32)
                    cmdIns.Parameters.Add("@note", DbType.String)

                    Const PARTE_TELAIO As Integer = 1

                    '========================================================
                    ' TELAIO - 4 LATI (InsertBarraTelaio inserisce PADRE + FIGLI)
                    '========================================================
                    InsertBarraTelaio(cmdIns, cn, tr,
                                  userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                  PARTE_TELAIO, 0, 2,
                                  modello.TopProfiloId, "Telaio TOP",
                                  wMm, 1,
                                  modello.ColoreInternoId, modello.ColoreEsternoId, pellicola,
                                  Math.Max(0, modello.TaglioZetaTopMM),
                                  modello)

                    InsertBarraTelaio(cmdIns, cn, tr,
                                  userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                  PARTE_TELAIO, 1, 1,
                                  modello.RightProfiloId, "Telaio RIGHT",
                                  hMm, 1,
                                  modello.ColoreInternoId, modello.ColoreEsternoId, pellicola,
                                  Math.Max(0, modello.TaglioZetaRightMM),
                                  modello)

                    InsertBarraTelaio(cmdIns, cn, tr,
                                  userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                  PARTE_TELAIO, 2, 2,
                                  modello.BottomProfiloId, "Telaio BOTTOM",
                                  wMm, 1,
                                  modello.ColoreInternoId, modello.ColoreEsternoId, pellicola,
                                  Math.Max(0, modello.TaglioZetaBottomMM),
                                  modello)

                    InsertBarraTelaio(cmdIns, cn, tr,
                                  userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                  PARTE_TELAIO, 3, 1,
                                  modello.LeftProfiloId, "Telaio LEFT",
                                  hMm, 1,
                                  modello.ColoreInternoId, modello.ColoreEsternoId, pellicola,
                                  Math.Max(0, modello.TaglioZetaLeftMM),
                                  modello)

                End Using ' cmdIns

                tr.Commit()
            End Using ' tr
        End Using ' cn

    End Sub
    Private Sub InsertBarraTelaio(cmdIns As SQLiteCommand, cn As SQLiteConnection, tr As SQLiteTransaction,
                              userId As String, elementoGuid As String, origine As String, offerItemId As Integer?,
                              vista As Integer, parte As Integer, lato As Integer, orientamento As Integer,
                              profiloId As Integer, descrizione As String, lunghezzaMm As Integer, quantita As Integer,
                              coloreInternoId As Integer, coloreEsternoId As Integer, pellicolaLati As Integer,
                              zetaRefilataMm As Integer,
                              modello As ModelloElemento)

        '=====================================================
        ' SCOPO:
        ' - Inserisce 1 riga PADRE (telaio) nello staging
        ' - Poi inserisce eventuali FIGLI dal DB (rif='FIGLIO')
        '
        ' FIGLI (STEP 2 - per ora SOLO MISURA):
        ' - LunghezzaMM:
        '   TOP/BOTTOM => modello.LarghezzaMM
        '   LEFT/RIGHT => modello.AltezzaMM
        ' - CodiceArticolo = pct.codice
        ' - ParentBarraId = Id PADRE
        ' - Angoli = 0/0
        ' - Costi = 0
        '
        ' AGGIUNTA (NUOVA REGOLA):
        ' - Se ProfiliTecnici_Misure.F > 0 (ZETA)
        '   aggiungo F SOLO sugli estremi con angolo <> 90
        '=====================================================

        If cmdIns Is Nothing Then Exit Sub
        If cn Is Nothing Then Exit Sub
        If tr Is Nothing Then Exit Sub
        If modello Is Nothing Then Exit Sub

        '--------------------------------------------------
        ' Helper locale: leggo F (ZETA) da ProfiliTecnici_Misure
        '--------------------------------------------------
        Dim GetZetaF_MM_Local As Func(Of Integer, Integer) =
        Function(ptId As Integer) As Integer
            If ptId <= 0 Then Return 0
            Try
                Using cmdF As New SQLiteCommand("
SELECT COALESCE(F, 0)
FROM ProfiliTecnici_Misure
WHERE profilo_id = @id
LIMIT 1;", cn, tr)

                    cmdF.Parameters.AddWithValue("@id", ptId)
                    Dim obj = cmdF.ExecuteScalar()
                    If obj Is Nothing OrElse obj Is DBNull.Value Then Return 0

                    Dim v As Integer = 0
                    Integer.TryParse(obj.ToString(), v)
                    Return Math.Max(0, v)
                End Using
            Catch
                Return 0
            End Try
        End Function

        Dim qtaSafe As Integer = Math.Max(1, quantita)
        Dim lenSafe As Integer = Math.Max(0, lunghezzaMm)

        '========================
        ' 1) Prezzo + costo PADRE
        '========================
        Dim fornitoreId As Integer = 0
        Dim prezzoMl As Double = GetPrezzoMLProfilo_DaProfiloTecnico(profiloId, pellicolaLati, fornitoreId, cn, tr)

        Dim metri As Double = (CDbl(lenSafe) / 1000.0R) * CDbl(qtaSafe)
        Dim costoTot As Double = prezzoMl * metri

        prezzoMl = Math.Round(prezzoMl, 4, MidpointRounding.AwayFromZero)
        metri = Math.Round(metri, 6, MidpointRounding.AwayFromZero)
        costoTot = Math.Round(costoTot, 2, MidpointRounding.AwayFromZero)

        '========================
        ' 2) CODICE ARTICOLO PADRE
        '========================
        Dim codiceArticolo As String =
        BuildCodiceArticolo_DB(
            profiloTecnicoId:=profiloId,
            marcaId:=modello.MarchioProfiloId,
            serieId:=modello.SistemaId,
            coloreInternoId:=coloreInternoId,
            coloreEsternoId:=coloreEsternoId,
            guarnizioneCode:="X",
            cn:=cn,
            tr:=tr)

        ' angoli telaio (come tua regola)
        Dim ang = GetAngoliTelaio(modello.FrameTypeId, lato)
        Dim ang1 As Integer = ang.Item1
        Dim ang2 As Integer = ang.Item2

        '========================================================
        ' ✅ AGGIUNTA: ZETA-F sul PADRE (solo se angolo <> 90)
        '========================================================
        Dim zetaF As Integer = GetZetaF_MM_Local(profiloId)
        If zetaF > 0 Then
            Dim addZ1 As Integer = If(ang1 <> 90, zetaF, 0)
            Dim addZ2 As Integer = If(ang2 <> 90, zetaF, 0)
            lenSafe = Math.Max(0, lenSafe + addZ1 + addZ2)

        End If

        '========================================================
        ' ✅ (per ora lascio la tua regola EXTRA sul PADRE)
        '========================================================
        Dim extra1 As Integer = GetExtraTaglioMM(profiloId, orientamento, ang1, cn, tr)
        Dim extra2 As Integer = GetExtraTaglioMM(profiloId, orientamento, ang2, cn, tr)
        lenSafe = Math.Max(0, lenSafe + extra1 + extra2)

        ' ricalcolo metri/costo sul PADRE
        metri = (CDbl(lenSafe) / 1000.0R) * CDbl(qtaSafe)
        costoTot = prezzoMl * metri
        metri = Math.Round(metri, 6, MidpointRounding.AwayFromZero)
        costoTot = Math.Round(costoTot, 2, MidpointRounding.AwayFromZero)

        '========================
        ' 3) INSERT PADRE
        '========================
        cmdIns.Parameters("@u").Value = userId
        cmdIns.Parameters("@eg").Value = elementoGuid
        cmdIns.Parameters("@or").Value = origine

        If offerItemId.HasValue Then
            cmdIns.Parameters("@oi").Value = offerItemId.Value
        Else
            cmdIns.Parameters("@oi").Value = DBNull.Value
        End If

        cmdIns.Parameters("@v").Value = vista

        cmdIns.Parameters("@parte").Value = parte
        cmdIns.Parameters("@lato").Value = lato
        cmdIns.Parameters("@ori").Value = orientamento
        cmdIns.Parameters("@pid").Value = Math.Max(0, profiloId)
        cmdIns.Parameters("@des").Value = If(descrizione, "")

        cmdIns.Parameters("@len").Value = lenSafe
        cmdIns.Parameters("@qta").Value = qtaSafe
        cmdIns.Parameters("@a1").Value = ang1
        cmdIns.Parameters("@a2").Value = ang2

        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

        If fornitoreId > 0 Then
            cmdIns.Parameters("@fid").Value = fornitoreId
        Else
            cmdIns.Parameters("@fid").Value = DBNull.Value
        End If

        cmdIns.Parameters("@pml").Value = prezzoMl
        cmdIns.Parameters("@m").Value = metri
        cmdIns.Parameters("@ct").Value = costoTot

        cmdIns.Parameters("@cod").Value = codiceArticolo
        cmdIns.Parameters("@zeta").Value = Math.Max(0, zetaRefilataMm)
        cmdIns.Parameters("@note").Value = If(descrizione, "")

        ' PADRE: ParentBarraId = NULL
        cmdIns.Parameters("@parentId").Value = DBNull.Value

        cmdIns.ExecuteNonQuery()

        ' recupero Id PADRE inserito
        Dim parentId As Long = 0
        Using cmdLast As New SQLiteCommand("SELECT last_insert_rowid();", cn, tr)
            parentId = CLng(cmdLast.ExecuteScalar())
        End Using
        If parentId <= 0 Then Exit Sub

        '=====================================================
        ' 4) FIGLI dal DB (rif='FIGLIO') - SOLO MISURA (STEP 2)
        '=====================================================
        Dim lenChild As Integer =
        If(lato = 0 OrElse lato = 2,
           Math.Max(1, modello.LarghezzaMM),
           Math.Max(1, modello.AltezzaMM))

        Try
            Using cmdFigli As New SQLiteCommand("
SELECT id AS taglio_id, codice, descrizione, COALESCE(quantita, 1) AS qta
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND rif = 'FIGLIO'
  AND is_active = 1
ORDER BY ordine ASC;", cn, tr)

                cmdFigli.Parameters.AddWithValue("@ptid", profiloId)

                Using rd = cmdFigli.ExecuteReader()
                    While rd.Read()

                        Dim cod As String = If(IsDBNull(rd("codice")), "", rd("codice").ToString().Trim())
                        Dim des As String = If(IsDBNull(rd("descrizione")), "FIGLIO", rd("descrizione").ToString().Trim())

                        Dim qFiglio As Integer = 1
                        If Not IsDBNull(rd("qta")) Then
                            Integer.TryParse(rd("qta").ToString(), qFiglio)
                        End If
                        qFiglio = Math.Max(1, qFiglio)

                        If String.IsNullOrWhiteSpace(cod) Then Continue While

                        ' ---- inserisco FIGLIO nello staging ----
                        cmdIns.Parameters("@u").Value = userId
                        cmdIns.Parameters("@eg").Value = elementoGuid
                        cmdIns.Parameters("@or").Value = origine
                        If offerItemId.HasValue Then
                            cmdIns.Parameters("@oi").Value = offerItemId.Value
                        Else
                            cmdIns.Parameters("@oi").Value = DBNull.Value
                        End If
                        cmdIns.Parameters("@v").Value = vista

                        cmdIns.Parameters("@parte").Value = parte
                        cmdIns.Parameters("@lato").Value = lato
                        cmdIns.Parameters("@ori").Value = orientamento

                        cmdIns.Parameters("@pid").Value = Math.Max(0, profiloId)
                        cmdIns.Parameters("@des").Value = des

                        '--------------------------------------------------
                        ' MISURA FIGLIO (NON TOCCATA)
                        '--------------------------------------------------
                        Dim taglioIdFiglio As Integer = 0
                        If Not IsDBNull(rd("taglio_id")) Then
                            Integer.TryParse(rd("taglio_id").ToString(), taglioIdFiglio)
                        End If

                        Dim baseLen As Integer = lenChild

                        Const angFiglio1 As Integer = 45
                        Const angFiglio2 As Integer = 45

                        Dim extraF1 As Integer =
                        GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orientamento, angFiglio1, cn, tr)

                        Dim extraF2 As Integer =
                        GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orientamento, angFiglio2, cn, tr)

                        Dim lenFinalFiglio As Integer =
                        Math.Max(0, baseLen + extraF1 + extraF2)

                        cmdIns.Parameters("@len").Value = lenFinalFiglio
                        cmdIns.Parameters("@qta").Value = qFiglio

                        '--------------------------------------------------
                        ' SOLO ANGOLI (NUOVO)
                        ' - NON influiscono sulla misura
                        '--------------------------------------------------
                        Dim regola As Integer =
                        GetRegolaAngoli_ByTaglioId(taglioIdFiglio, orientamento, cn, tr)

                        ' ang1 / ang2 sono quelli del PADRE (già calcolati sopra)
                        Dim a1Figlio As Integer = ApplyRegolaAngolo(ang1, regola)
                        Dim a2Figlio As Integer = ApplyRegolaAngolo(ang2, regola)

                        cmdIns.Parameters("@a1").Value = a1Figlio
                        cmdIns.Parameters("@a2").Value = a2Figlio

                        '--------------------------------------------------
                        ' resto invariato
                        '--------------------------------------------------
                        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
                        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
                        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

                        '------------------------------------------
                        ' COSTO FIGLIO (solo prezzo_base)
                        '------------------------------------------
                        Dim fornFiglio As Integer = 0
                        Dim prezzoBaseML As Double =
                        GetPrezzoBaseML_ByTaglioId(taglioIdFiglio, fornFiglio, cn, tr)

                        Dim metriFiglio As Double =
                        (CDbl(lenFinalFiglio) / 1000.0R) * CDbl(qFiglio)

                        Dim costoTotFiglio As Double =
                        prezzoBaseML * metriFiglio

                        prezzoBaseML = Math.Round(prezzoBaseML, 4, MidpointRounding.AwayFromZero)
                        metriFiglio = Math.Round(metriFiglio, 6, MidpointRounding.AwayFromZero)
                        costoTotFiglio = Math.Round(costoTotFiglio, 2, MidpointRounding.AwayFromZero)

                        If fornFiglio > 0 Then
                            cmdIns.Parameters("@fid").Value = fornFiglio
                        Else
                            cmdIns.Parameters("@fid").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@pml").Value = prezzoBaseML
                        cmdIns.Parameters("@m").Value = metriFiglio
                        cmdIns.Parameters("@ct").Value = costoTotFiglio

                        cmdIns.Parameters("@cod").Value = cod
                        cmdIns.Parameters("@parentId").Value = parentId
                        cmdIns.Parameters("@zeta").Value = 0
                        cmdIns.Parameters("@note").Value = "FIGLIO (MISURA)"

                        cmdIns.ExecuteNonQuery()

                    End While
                End Using
            End Using
        Catch
            ' se fallisce lettura figli non blocco il padre
        End Try

    End Sub

    ' pellicolaLati: 0 nessuna, 1 mono, 2 bi
    Private Function CalcPellicolaLati(coloreInternoId As Integer, coloreEsternoId As Integer) As Integer
        Dim hasInt As Boolean = (coloreInternoId >= 1)
        Dim hasEst As Boolean = (coloreEsternoId >= 1)

        If hasInt AndAlso hasEst Then Return 2
        If hasInt Xor hasEst Then Return 1
        Return 0
    End Function

    '---------------------------------------------------------
    ' Prezzo profilo €/ml da ProfiliBase_Fornitori (riferimento)
    ' Regola: IsRiferimento=1 AND IsAttivo=1
    ' Colonne attese:
    ' - PrezzoBase
    ' - Prezzo1Lato
    ' - PrezzoBicolore
    '---------------------------------------------------------
    Private Function GetPrezzoMLProfilo(profiloId As Integer,
                                        pellicolaLati As Integer,
                                        ByRef fornitoreId As Integer,
                                        cn As SQLiteConnection,
                                        tr As SQLiteTransaction) As Double

        fornitoreId = 0
        If profiloId <= 0 Then Return 0.0R
        If cn Is Nothing Then Return 0.0R

        Try
            Using cmd As New SQLiteCommand("
SELECT FornitoreId, PrezzoBase, Prezzo1Lato, PrezzoBicolore
FROM ProfiliBase_Fornitori
WHERE ProfiloId = @pid
  AND IsRiferimento = 1
  AND IsAttivo = 1
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@pid", profiloId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return 0.0R

                    If Not IsDBNull(rd("FornitoreId")) Then fornitoreId = CInt(rd("FornitoreId"))

                    Dim p0 As Double = If(IsDBNull(rd("PrezzoBase")), 0.0R, Convert.ToDouble(rd("PrezzoBase")))
                    Dim p1 As Double = If(IsDBNull(rd("Prezzo1Lato")), 0.0R, Convert.ToDouble(rd("Prezzo1Lato")))
                    Dim p2 As Double = If(IsDBNull(rd("PrezzoBicolore")), 0.0R, Convert.ToDouble(rd("PrezzoBicolore")))

                    If p0 < 0 Then p0 = 0
                    If p1 < 0 Then p1 = 0
                    If p2 < 0 Then p2 = 0

                    Select Case pellicolaLati
                        Case 2 : Return p2
                        Case 1 : Return p1
                        Case Else : Return p0
                    End Select

                End Using
            End Using
        Catch
            fornitoreId = 0
            Return 0.0R
        End Try

    End Function


    '=========================================================
    ' InsertBarraDivSegment (CORRETTA)
    '---------------------------------------------------------
    ' SCOPO:
    ' - Inserisce 1 riga PADRE per il DIV (Montante/Traverso)
    ' - Inserisce (opzionale) RINFORZO come FIGLIO
    ' - Inserisce FIGLI da ProfiliTecnici_ComposizioneTaglio (rif='FIGLIO')
    '
    ' REGOLA MISURE:
    ' - PADRE: lenSafe = lunghezzaMm (già calcolata a monte, con extra DIV se tu gliela passi così)
    ' - RINFORZO: base = lenSafe  (✅ FIX) + extraR1 + extraR2 (del rinforzo)
    ' - FIGLI: base = lenSafe + extraF1 + extraF2 (da taglio_id figlio)
    '
    ' NOTE:
    ' - ParentBarraId:
    '   * PADRE: NULL
    '   * RINFORZO/FIGLI: parentId del PADRE
    '=========================================================
    Private Sub InsertBarraDivSegment(cmdIns As SQLiteCommand,
                                 userId As String,
                                 elementoGuid As String,
                                 origine As String,
                                 offerItemId As Integer?,
                                 vista As Integer,
                                 parte As Integer,
                                 orientamento As Integer,
                                 profiloId As Integer,
                                 descrizione As String,
                                 divNodeId As Integer,
                                 cellIndex As Integer,
                                 lunghezzaMm As Integer,
                                 baseLenNoExtraMm As Integer, ' ✅ NUOVO: lunghezza pulita (prima degli extra)
                                 coloreInternoId As Integer,
                                 coloreEsternoId As Integer,
                                 pellicolaLati As Integer,
                                 modello As ModelloElemento,
                                 Optional rinforzoProfiloId As Integer = 0)

        If cmdIns Is Nothing Then Exit Sub
        If modello Is Nothing Then Exit Sub

        Dim cn As SQLiteConnection = TryCast(cmdIns.Connection, SQLiteConnection)
        Dim tr As SQLiteTransaction = TryCast(cmdIns.Transaction, SQLiteTransaction)
        If cn Is Nothing Then Exit Sub

        '========================
        ' PADRE: misura reale
        '========================
        Dim quantita As Integer = 1
        Dim lenSafe As Integer = Math.Max(0, lunghezzaMm)
        If lenSafe <= 0 Then Exit Sub

        '========================
        ' PADRE: prezzo/costo
        '========================
        Dim fornitoreId As Integer = 0
        Dim prezzoMl As Double = GetPrezzoMLProfilo_DaProfiloTecnico(profiloId, pellicolaLati, fornitoreId, cn, tr)

        Dim metri As Double = (CDbl(lenSafe) / 1000.0R) * CDbl(Math.Max(1, quantita))
        Dim costoTot As Double = prezzoMl * metri

        prezzoMl = Math.Round(prezzoMl, 4, MidpointRounding.AwayFromZero)
        metri = Math.Round(metri, 6, MidpointRounding.AwayFromZero)
        costoTot = Math.Round(costoTot, 2, MidpointRounding.AwayFromZero)

        '========================
        ' PADRE: CodiceArticolo (data-driven)
        '========================
        Dim codiceArticolo As String =
        BuildCodiceArticolo_DB(
            profiloTecnicoId:=profiloId,
            marcaId:=modello.MarchioProfiloId,
            serieId:=modello.SistemaId,
            coloreInternoId:=coloreInternoId,
            coloreEsternoId:=coloreEsternoId,
            guarnizioneCode:="X",
            cn:=cn,
            tr:=tr)

        '========================
        ' PADRE: parametri insert
        '========================
        cmdIns.Parameters("@u").Value = userId
        cmdIns.Parameters("@eg").Value = elementoGuid
        cmdIns.Parameters("@or").Value = origine

        If offerItemId.HasValue Then
            cmdIns.Parameters("@oi").Value = offerItemId.Value
        Else
            cmdIns.Parameters("@oi").Value = DBNull.Value
        End If

        cmdIns.Parameters("@v").Value = vista

        cmdIns.Parameters("@parte").Value = parte
        cmdIns.Parameters("@lato").Value = -1
        cmdIns.Parameters("@ori").Value = orientamento
        cmdIns.Parameters("@pid").Value = Math.Max(0, profiloId)
        cmdIns.Parameters("@des").Value = If(descrizione, "")

        cmdIns.Parameters("@len").Value = lenSafe
        cmdIns.Parameters("@qta").Value = quantita

        ' angoli DIV (tua regola attuale)
        Dim ang1Padre As Integer = 90
        Dim ang2Padre As Integer = 90
        cmdIns.Parameters("@a1").Value = ang1Padre
        cmdIns.Parameters("@a2").Value = ang2Padre

        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

        If fornitoreId > 0 Then
            cmdIns.Parameters("@fid").Value = fornitoreId
        Else
            cmdIns.Parameters("@fid").Value = DBNull.Value
        End If

        cmdIns.Parameters("@pml").Value = prezzoMl
        cmdIns.Parameters("@m").Value = metri
        cmdIns.Parameters("@ct").Value = costoTot

        cmdIns.Parameters("@divId").Value = divNodeId
        cmdIns.Parameters("@cellIdx").Value = cellIndex

        cmdIns.Parameters("@zeta").Value = 0
        cmdIns.Parameters("@cod").Value = codiceArticolo
        cmdIns.Parameters("@note").Value = "DIV reale"

        ' ✅ PADRE: ParentBarraId = NULL
        cmdIns.Parameters("@parentId").Value = DBNull.Value

        '========================
        ' INSERT PADRE
        '========================
        cmdIns.ExecuteNonQuery()

        ' recupero Id PADRE
        Dim parentId As Long = 0
        Using cmdLast As New SQLiteCommand("SELECT last_insert_rowid();", cn, tr)
            parentId = CLng(cmdLast.ExecuteScalar())
        End Using
        If parentId <= 0 Then Exit Sub

        '=====================================================
        ' ✅ RINFORZO DIV (FIGLIO)
        ' - CODICE + profilo_base_id: li prendo dal FIGLIO dentro il DIV (come fai già)
        ' - EXTRA: li prendo dal PADRE del PROFILO TECNICO RINFORZO (rinforzoProfiloId)  ✅ FIX
        '=====================================================
        If rinforzoProfiloId > 0 Then
            Try
                '--------------------------------------------
                ' A) Trovo la riga FIGLIO "rinforzo" nella composizione del DIV
                '     (serve per codiceR + profiloBaseR + prezzo_base)
                '--------------------------------------------
                Dim taglioIdFiglioR As Integer = 0
                Dim codiceR As String = ""
                Dim descrR As String = ""
                Dim profiloBaseR As Integer = 0

                Using cmdR As New SQLiteCommand("
SELECT id AS taglio_id, codice, descrizione, profilo_base_id
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND rif = 'FIGLIO'
  AND is_active = 1
  AND (UPPER(descrizione) LIKE '%RINFORZO%' OR UPPER(codice) LIKE '%RINFORZO%')
ORDER BY ordine ASC
LIMIT 1;", cn, tr)

                    cmdR.Parameters.AddWithValue("@ptid", profiloId) ' profilo tecnico del DIV

                    Using rd = cmdR.ExecuteReader()
                        If rd.Read() Then
                            If Not IsDBNull(rd("taglio_id")) Then taglioIdFiglioR = CInt(rd("taglio_id"))
                            If Not IsDBNull(rd("codice")) Then codiceR = rd("codice").ToString().Trim()
                            If Not IsDBNull(rd("descrizione")) Then descrR = rd("descrizione").ToString().Trim()
                            If Not IsDBNull(rd("profilo_base_id")) Then profiloBaseR = CInt(rd("profilo_base_id"))
                        End If
                    End Using
                End Using

                If taglioIdFiglioR <= 0 OrElse profiloBaseR <= 0 Then
                    Debug.WriteLine($"[RINFORZO] FIGLIO NON TROVATO NEL DIV: profilo_tecnico_div={profiloId}")
                Else
                    '--------------------------------------------
                    ' B) ✅ FIX: prendo il TAGLIO_ID PADRE del PROFILO TECNICO RINFORZO
                    '     (serve SOLO per leggere i KV extra)
                    '--------------------------------------------
                    Dim taglioIdPadreRinforzo As Integer = 0

                    Using cmdPad As New SQLiteCommand("
SELECT id
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @rid
  AND rif = 'PADRE'
  AND is_active = 1
ORDER BY ordine ASC
LIMIT 1;", cn, tr)

                        cmdPad.Parameters.AddWithValue("@rid", rinforzoProfiloId) ' ✅ profilo tecnico rinforzo dal JSON
                        Dim obj = cmdPad.ExecuteScalar()
                        If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                            Integer.TryParse(obj.ToString(), taglioIdPadreRinforzo)
                        End If
                    End Using

                    '--------------------------------------------
                    ' C) Lunghezza rinforzo = AMM pulita + extraR1 + extraR2
                    '--------------------------------------------
                    Dim baseR As Integer = Math.Max(0, baseLenNoExtraMm)

                    Dim extraR1 As Integer = 0
                    Dim extraR2 As Integer = 0

                    If taglioIdFiglioR > 0 Then
                        extraR1 = GetExtraTaglioMM_ByTaglioId(taglioIdFiglioR, orientamento, 90, cn, tr)
                        extraR2 = GetExtraTaglioMM_ByTaglioId(taglioIdFiglioR, orientamento, 90, cn, tr)
                    End If

                    Dim lenR As Integer = Math.Max(0, baseR + extraR1 + extraR2)

                    '--------------------------------------------
                    ' D) Prezzo rinforzo = prezzo_base del FIGLIO (taglioIdFiglioR)
                    '--------------------------------------------
                    Dim fornR As Integer = 0

                    ' Rinforzo: di solito NON ha pellicola -> forzo 0
                    Dim prezzoMlR As Double = GetPrezzoMLProfilo(profiloBaseR, 0, fornR, cn, tr)

                    prezzoMlR = Math.Round(prezzoMlR, 4, MidpointRounding.AwayFromZero)
                    Dim metriR As Double = (CDbl(lenR) / 1000.0R)
                    Dim costoTotR As Double = prezzoMlR * metriR

                    '--------------------------------------------
                    ' E) INSERT rinforzo come FIGLIO del DIV
                    '--------------------------------------------
                    cmdIns.Parameters("@u").Value = userId
                    cmdIns.Parameters("@eg").Value = elementoGuid
                    cmdIns.Parameters("@or").Value = origine
                    If offerItemId.HasValue Then cmdIns.Parameters("@oi").Value = offerItemId.Value Else cmdIns.Parameters("@oi").Value = DBNull.Value
                    cmdIns.Parameters("@v").Value = vista

                    cmdIns.Parameters("@parte").Value = parte
                    cmdIns.Parameters("@lato").Value = -1
                    cmdIns.Parameters("@ori").Value = orientamento

                    cmdIns.Parameters("@pid").Value = profiloBaseR
                    cmdIns.Parameters("@des").Value = "Rinforzo " & descrR

                    cmdIns.Parameters("@len").Value = lenR
                    cmdIns.Parameters("@qta").Value = 1
                    cmdIns.Parameters("@a1").Value = 90
                    cmdIns.Parameters("@a2").Value = 90

                    cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
                    cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
                    cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

                    If fornR > 0 Then cmdIns.Parameters("@fid").Value = fornR Else cmdIns.Parameters("@fid").Value = DBNull.Value
                    cmdIns.Parameters("@pml").Value = Math.Round(prezzoMlR, 4, MidpointRounding.AwayFromZero)
                    cmdIns.Parameters("@m").Value = Math.Round(metriR, 6, MidpointRounding.AwayFromZero)
                    cmdIns.Parameters("@ct").Value = Math.Round(costoTotR, 2, MidpointRounding.AwayFromZero)

                    cmdIns.Parameters("@divId").Value = divNodeId
                    cmdIns.Parameters("@cellIdx").Value = cellIndex

                    cmdIns.Parameters("@zeta").Value = 0
                    cmdIns.Parameters("@cod").Value = codiceR
                    cmdIns.Parameters("@note").Value = "RINFORZO DIV"
                    cmdIns.Parameters("@parentId").Value = parentId

                    Debug.WriteLine($"[RINFORZO OK] rinfPT={rinforzoProfiloId} taglioPadreR={taglioIdPadreRinforzo} taglioFiglioR={taglioIdFiglioR} base={baseR} extra=({extraR1},{extraR2}) len={lenR} codice={codiceR}")

                    cmdIns.ExecuteNonQuery()
                End If

            Catch ex As Exception
                Debug.WriteLine("[RINFORZO DIV ERROR] " & ex.Message)
            End Try
        End If

        '=====================================================
        ' FIGLI per DIV (rif='FIGLIO') -> ParentBarraId = parentId
        '=====================================================
        Try
            Using cmdFigli As New SQLiteCommand("
SELECT id AS taglio_id, codice, descrizione, COALESCE(quantita, 1) AS qta
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND rif = 'FIGLIO'
  AND is_active = 1
ORDER BY ordine ASC;", cn, tr)

                cmdFigli.Parameters.AddWithValue("@ptid", profiloId)

                Using rd = cmdFigli.ExecuteReader()
                    While rd.Read()

                        Dim taglioIdFiglio As Integer = 0
                        If Not IsDBNull(rd("taglio_id")) Then Integer.TryParse(rd("taglio_id").ToString(), taglioIdFiglio)
                        If taglioIdFiglio <= 0 Then Continue While

                        Dim cod As String = If(IsDBNull(rd("codice")), "", rd("codice").ToString().Trim())
                        If String.IsNullOrWhiteSpace(cod) Then Continue While

                        Dim des As String = If(IsDBNull(rd("descrizione")), "FIGLIO", rd("descrizione").ToString().Trim())

                        Dim qFiglio As Integer = 1
                        If Not IsDBNull(rd("qta")) Then Integer.TryParse(rd("qta").ToString(), qFiglio)
                        qFiglio = Math.Max(1, qFiglio)
                        ' ✅ MISURA FIGLIO: base = AMM pulita (dal JSON) + extraF1 + extraF2
                        Dim baseLen As Integer = Math.Max(0, baseLenNoExtraMm)

                        Const angFiglio1 As Integer = 90
                        Const angFiglio2 As Integer = 90

                        Dim extraF1 As Integer = GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orientamento, angFiglio1, cn, tr)
                        Dim extraF2 As Integer = GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orientamento, angFiglio2, cn, tr)

                        Dim lenFinalFiglio As Integer = Math.Max(0, baseLen + extraF1 + extraF2)

                        ' ANGOLI FIGLIO da regola su angoli PADRE
                        Dim regola As Integer = GetRegolaAngoli_ByTaglioId(taglioIdFiglio, orientamento, cn, tr)
                        Dim a1Figlio As Integer = ApplyRegolaAngolo(ang1Padre, regola)
                        Dim a2Figlio As Integer = ApplyRegolaAngolo(ang2Padre, regola)

                        ' COSTO FIGLIO = prezzo_base
                        Dim fornFiglio As Integer = 0
                        Dim prezzoBaseML As Double = GetPrezzoBaseML_ByTaglioId(taglioIdFiglio, fornFiglio, cn, tr)

                        Dim metriFiglio As Double = (CDbl(lenFinalFiglio) / 1000.0R) * CDbl(qFiglio)
                        Dim costoTotFiglio As Double = prezzoBaseML * metriFiglio

                        prezzoBaseML = Math.Round(prezzoBaseML, 4, MidpointRounding.AwayFromZero)
                        metriFiglio = Math.Round(metriFiglio, 6, MidpointRounding.AwayFromZero)
                        costoTotFiglio = Math.Round(costoTotFiglio, 2, MidpointRounding.AwayFromZero)

                        ' INSERT FIGLIO
                        cmdIns.Parameters("@u").Value = userId
                        cmdIns.Parameters("@eg").Value = elementoGuid
                        cmdIns.Parameters("@or").Value = origine

                        If offerItemId.HasValue Then
                            cmdIns.Parameters("@oi").Value = offerItemId.Value
                        Else
                            cmdIns.Parameters("@oi").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@v").Value = vista

                        cmdIns.Parameters("@parte").Value = parte
                        cmdIns.Parameters("@lato").Value = -1
                        cmdIns.Parameters("@ori").Value = orientamento

                        ' (qui lascio la tua convenzione: ProfiloId = profiloId del DIV)
                        cmdIns.Parameters("@pid").Value = Math.Max(0, profiloId)
                        cmdIns.Parameters("@des").Value = des

                        cmdIns.Parameters("@len").Value = lenFinalFiglio
                        cmdIns.Parameters("@qta").Value = qFiglio

                        cmdIns.Parameters("@a1").Value = a1Figlio
                        cmdIns.Parameters("@a2").Value = a2Figlio

                        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
                        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
                        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

                        If fornFiglio > 0 Then
                            cmdIns.Parameters("@fid").Value = fornFiglio
                        Else
                            cmdIns.Parameters("@fid").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@pml").Value = prezzoBaseML
                        cmdIns.Parameters("@m").Value = metriFiglio
                        cmdIns.Parameters("@ct").Value = costoTotFiglio

                        cmdIns.Parameters("@divId").Value = divNodeId
                        cmdIns.Parameters("@cellIdx").Value = cellIndex

                        cmdIns.Parameters("@zeta").Value = 0
                        cmdIns.Parameters("@cod").Value = cod
                        cmdIns.Parameters("@note").Value = "FIGLIO DIV"

                        cmdIns.Parameters("@parentId").Value = parentId

                        cmdIns.ExecuteNonQuery()

                    End While
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("[FIGLI DIV ERROR] " & ex.Message)
        End Try

    End Sub
    '=========================================================
    ' SEGMENTI REALI DIVISIONI (da CELLE "cleaned")
    ' - un segmento = intersezione linea div con 1 cella
    '=========================================================
    Private NotInheritable Class DivSegment
        Public Property CellIndex As Integer
        Public Property LengthMM As Integer
    End Class

    Private Function GetCellsByVista(ctx As FrameGeometryContext, vista As Integer) As List(Of FrameGeometryContext.CellaRenderNode)
        ' ⚠️ Usa il tuo tipo reale per le celle.
        ' Qui assumo che ctx.CelleInterno / ctx.CelleEsterno siano liste di oggetti con .Rect (RectangleF)
        If ctx Is Nothing Then Return Nothing
        If vista = CInt(TipoVista.Interna) Then
            Return ctx.CelleInterno
        Else
            Return ctx.CelleEsterno
        End If
    End Function

    Private Function GetRootByVista(ctx As FrameGeometryContext, vista As Integer) As RectangleF
        If ctx Is Nothing Then Return RectangleF.Empty
        If vista = CInt(TipoVista.Interna) Then
            Return ctx.RectRootInterno
        Else
            Return ctx.RectRootEsterno
        End If
    End Function

    '---------------------------------------------------------
    ' Calcola X/Y linea divisione (mm) usando Root + Ratio + Offset
    ' NB: Ratio lo consideriamo 0..1 sul Root "cleaned" della vista
    '---------------------------------------------------------
    Private Function GetDivisionLineCoordMM(dn As FrameGeometryContext.DivisioneRenderNode,
                                        root As RectangleF,
                                        isMontante As Boolean) As Single
        If dn Is Nothing Then Return 0.0F
        If root.Width <= 0 OrElse root.Height <= 0 Then Return 0.0F

        Dim ratio As Single = CSng(dn.Ratio)
        If ratio < 0.0F Then ratio = 0.0F
        If ratio > 1.0F Then ratio = 1.0F

        Dim off As Single = CSng(dn.OffsetMM)

        If isMontante Then
            ' linea verticale: X
            Return root.Left + (root.Width * ratio) + off
        Else
            ' linea orizzontale: Y
            Return root.Top + (root.Height * ratio) + off
        End If
    End Function

    '=========================================================
    ' Trova la cella che contiene un punto (WORLD mm)
    ' RITORNA:
    ' - 0..N-1 : indice cella (leaf) trovata
    ' - -1     : nessuna cella (ROOT / fuori)
    ' NOTE:
    ' - Usa una piccola tolleranza per i bordi (evita "buchi" sui confini)
    '=========================================================
    Private Function FindCellIndexAtPoint(cells As List(Of FrameGeometryContext.CellaRenderNode),
                                      p As PointF) As Integer

        If cells Is Nothing OrElse cells.Count = 0 Then Return -1

        ' tolleranza per includere punti sui bordi (in mm)
        Const EPS As Single = 0.001F

        For i As Integer = 0 To cells.Count - 1

            Dim c = cells(i)
            If c Is Nothing Then Continue For

            Dim r As RectangleF = c.Rect
            If r.Width <= 0 OrElse r.Height <= 0 Then Continue For

            ' Rettangolo "allargato" di pochissimo per gestire i bordi
            Dim rr As New RectangleF(r.Left - EPS, r.Top - EPS, r.Width + (2 * EPS), r.Height + (2 * EPS))

            ' Rect è WORLD(mm) -> Contains usa lo stesso sistema
            If rr.Contains(p) Then
                Return i
            End If

        Next

        Return -1
    End Function
    Private Function BuildSegmentsFromCells(ctx As FrameGeometryContext,
                                        vista As Integer,
                                        dn As FrameGeometryContext.DivisioneRenderNode) As List(Of DivSegment)

        Dim res As New List(Of DivSegment)()

        If ctx Is Nothing Then Return res
        If dn Is Nothing Then Return res
        If dn.Path Is Nothing OrElse dn.Path.PointCount < 2 Then Return res
        If dn.Source Is Nothing Then Return res

        Dim isMontante As Boolean =
        (dn.Source.Type = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

        ' 🔵 Lunghezza reale SOLO dal PATH
        Dim lenMm As Integer = GetAxisLengthFromPathMM(dn.Path, isMontante)
        If lenMm <= 0 Then Return res

        ' 🔵 1 DivNode = 1 pezzo reale
        res.Add(New DivSegment With {
        .CellIndex = -1,
        .LengthMM = lenMm
    })

        Return res

    End Function

    '=========================================================
    ' Lunghezza asse da GraphicsPath:
    ' - Montante => somma |dy|
    ' - Traverso => somma |dx|
    ' (ignora i segmenti non-lineari)
    '=========================================================
    Private Function GetAxisLengthFromPathMM(p As Drawing2D.GraphicsPath, isMontante As Boolean) As Integer
        If p Is Nothing OrElse p.PointCount < 2 Then Return 0

        Dim pts() As PointF = p.PathPoints
        Dim types() As Byte = p.PathTypes
        If pts Is Nothing OrElse types Is Nothing Then Return 0

        Dim sum As Double = 0.0
        Dim prev As PointF = pts(0)

        For i As Integer = 1 To pts.Length - 1

            Dim t As Integer = (types(i) And &H7) ' mask tipo (Start/Line/Bezier)

            If t = Drawing2D.PathPointType.Line Then
                Dim dx As Double = Math.Abs(CDbl(pts(i).X) - CDbl(prev.X))
                Dim dy As Double = Math.Abs(CDbl(pts(i).Y) - CDbl(prev.Y))

                sum += If(isMontante, dy, dx)
            End If

            prev = pts(i)
        Next

        Dim mm As Integer = CInt(Math.Round(sum))
        If mm < 0 Then mm = 0
        Return mm
    End Function
    '=========================================================
    ' DEBUG: stampa segmenti divisioni (NO DB)
    ' - usa SEMPRE ctx.DivNodes (lista completa)
    ' - deduplica NodeId
    '=========================================================
    Public Sub DebugPrintDivSegments(ctx As FrameGeometryContext, vista As Integer)

        If ctx Is Nothing Then Exit Sub

        Dim listaDiv As List(Of FrameGeometryContext.DivisioneRenderNode) = ctx.DivNodes
        If listaDiv Is Nothing OrElse listaDiv.Count = 0 Then Exit Sub

        Dim seen As New HashSet(Of Integer)()



        For Each dn In listaDiv

            If dn Is Nothing Then Continue For
            If Not dn.Enabled Then Continue For
            If dn.Source Is Nothing Then Continue For
            If dn.NodeId <= 0 Then Continue For

            ' evita doppioni
            If Not seen.Add(dn.NodeId) Then Continue For

            Dim axis As String = ""
            Dim srcCellIdx As Integer = -999

            Try
                axis = If(dn.Source.Pos IsNot Nothing, dn.Source.Pos.Axis, "")
            Catch
                axis = ""
            End Try

            Try
                srcCellIdx = dn.Source.CellIndex
            Catch
                srcCellIdx = -999
            End Try

            Dim isMontante As Boolean = String.Equals(axis, "X", StringComparison.OrdinalIgnoreCase)
            Dim tipoTxt As String = If(isMontante, "MONT", "TRAV")

            Dim segs As List(Of DivSegment) = Nothing
            Try
                segs = BuildSegmentsFromCells(ctx, vista, dn)
            Catch ex As Exception
                Debug.WriteLine($"[DIV] NodeId={dn.NodeId} {tipoTxt} Axis={axis} SrcCell={srcCellIdx} -> ERROR: {ex.Message}")
                Continue For
            End Try

            Dim segCount As Integer = If(segs IsNot Nothing, segs.Count, 0)

            Debug.WriteLine($"[DIV] NodeId={dn.NodeId} Type={tipoTxt} Axis={axis} SrcCell={srcCellIdx} SegCount={segCount}")

            If segs Is Nothing OrElse segs.Count = 0 Then Continue For

            For Each s In segs
                Debug.WriteLine($"      -> CellIndex={s.CellIndex} LenMM={s.LengthMM}")
            Next
        Next

    End Sub
    Public Sub RebuildBarre_TelaioPlusDiv(userId As String,
                                     elementoGuid As String,
                                     origine As String,
                                     offerItemId As Integer?,
                                     vista As Integer,
                                     ctx As FrameGeometryContext,
                                     modello As ModelloElemento)

        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub
        If ctx Is Nothing OrElse modello Is Nothing Then Exit Sub

        Dim vistaSafe As Integer = vista
        If vistaSafe <> CInt(TipoVista.Interna) AndAlso vistaSafe <> CInt(TipoVista.Esterna) Then
            vistaSafe = CInt(TipoVista.Interna)
        End If

        Dim origineSafe As String = If(String.IsNullOrWhiteSpace(origine), "CATALOGO", origine.Trim())
        Dim pellicola As Integer = CalcPellicolaLati(modello.ColoreInternoId, modello.ColoreEsternoId)

        '========================================================
        ' LUNGHEZZE TELAIO (BASE NOMINALE):
        ' - DEVONO essere SEMPRE le nominali del telaio
        ' - NON usare RectIngombroTotale (accoppiatori) per la lista taglio telaio
        '========================================================
        Dim wMm As Integer = 0
        Dim hMm As Integer = 0

        Try
            If ctx IsNot Nothing AndAlso ctx.RectTelaioNominale.Width > 0 AndAlso ctx.RectTelaioNominale.Height > 0 Then
                wMm = Math.Max(1, CInt(Math.Round(ctx.RectTelaioNominale.Width)))
                hMm = Math.Max(1, CInt(Math.Round(ctx.RectTelaioNominale.Height)))
            End If
        Catch
            wMm = 0
            hMm = 0
        End Try

        If wMm <= 0 Then wMm = Math.Max(1, modello.LarghezzaMM)
        If hMm <= 0 Then hMm = Math.Max(1, modello.AltezzaMM)


        '========================================================
        ' ✅ DIV: PRENDO SEMPRE DAL JSON (NON dal render)
        '========================================================
        Dim divItems As List(Of DivJsonItem) = ParseDivItemsFromJson(If(modello.DivisioniJson, ""))

        '========================================================
        ' STEP 1: mappa NodeId -> LenMM reale (dal PATH in ctx.DivNodes)
        '========================================================
        Dim lenByNodeId As New Dictionary(Of Integer, Integer)()
        If ctx.DivNodes IsNot Nothing Then
            For Each dn In ctx.DivNodes
                If dn Is Nothing Then Continue For
                If Not dn.Enabled Then Continue For
                If dn.NodeId <= 0 Then Continue For
                If dn.Path Is Nothing OrElse dn.Path.PointCount < 2 Then Continue For
                If dn.Source Is Nothing Then Continue For

                Dim isMont As Boolean =
                (dn.Source.Type = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

                Dim l As Integer = GetAxisLengthFromPathMM(dn.Path, isMont)
                If l > 0 AndAlso Not lenByNodeId.ContainsKey(dn.NodeId) Then
                    lenByNodeId.Add(dn.NodeId, l)
                End If
            Next
        End If

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using tr = cn.BeginTransaction()

                Const PARTE_TELAIO As Integer = 1
                Const PARTE_DIV As Integer = 2
                Const PARTE_ACC As Integer = 3

                '====================================================
                ' 0) DELETE SOLO DIV
                '====================================================
                Using cmdDel As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u
  AND ElementoGuid = @eg
  AND Vista = @v
  AND Parte = @parteDiv;", cn, tr)

                    cmdDel.Parameters.AddWithValue("@u", userId)
                    cmdDel.Parameters.AddWithValue("@eg", elementoGuid)
                    cmdDel.Parameters.AddWithValue("@v", vistaSafe)
                    cmdDel.Parameters.AddWithValue("@parteDiv", PARTE_DIV)
                    cmdDel.ExecuteNonQuery()
                End Using

                '====================================================
                ' 0B) DELETE SOLO ACC
                '====================================================
                Using cmdDelAcc As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u
  AND ElementoGuid = @eg
  AND Vista = @v
  AND Parte = @parteAcc;", cn, tr)

                    cmdDelAcc.Parameters.AddWithValue("@u", userId)
                    cmdDelAcc.Parameters.AddWithValue("@eg", elementoGuid)
                    cmdDelAcc.Parameters.AddWithValue("@v", vistaSafe)
                    cmdDelAcc.Parameters.AddWithValue("@parteAcc", PARTE_ACC)
                    cmdDelAcc.ExecuteNonQuery()
                End Using

                '====================================================
                ' 1) INSERT (unico comando) + UPDATE ZETA TELAIO
                '====================================================
                Using cmdIns As New SQLiteCommand("
INSERT INTO ElementiInLavorazioneBarre
(UserId, ElementoGuid, CodiceArticolo, Origine, OfferItemId, Vista,
 Parte, Lato, Orientamento, ProfiloId, Descrizione,
 LunghezzaMM, Quantita, Angolo1, Angolo2,
 ColoreInternoId, ColoreEsternoId, PellicolaLati,
 FornitoreId, PrezzoML, Metri, CostoTot,
 ParentBarraId, DivNodeId, CellIndex, ZetaRefilataMM, Note, UpdatedUtc)
VALUES
(@u, @eg, @cod, @or, @oi, @v,
 @parte, @lato, @ori, @pid, @des,
 @len, @qta, @a1, @a2,
 @ci, @ce, @pel,
 @fid, @pml, @m, @ct,
 @parentId, @divId, @cellIdx, @zeta, @note, strftime('%Y-%m-%dT%H:%M:%fZ','now'));", cn, tr)

                    ' parametri base
                    cmdIns.Parameters.Add("@u", DbType.String)
                    cmdIns.Parameters.Add("@eg", DbType.String)
                    cmdIns.Parameters.Add("@cod", DbType.String)
                    cmdIns.Parameters.Add("@or", DbType.String)
                    cmdIns.Parameters.Add("@oi", DbType.Int32)
                    cmdIns.Parameters.Add("@v", DbType.Int32)

                    cmdIns.Parameters.Add("@parte", DbType.Int32)
                    cmdIns.Parameters.Add("@lato", DbType.Int32)
                    cmdIns.Parameters.Add("@ori", DbType.Int32)
                    cmdIns.Parameters.Add("@pid", DbType.Int32)
                    cmdIns.Parameters.Add("@des", DbType.String)

                    cmdIns.Parameters.Add("@len", DbType.Int32)
                    cmdIns.Parameters.Add("@qta", DbType.Int32)
                    cmdIns.Parameters.Add("@a1", DbType.Int32)
                    cmdIns.Parameters.Add("@a2", DbType.Int32)

                    cmdIns.Parameters.Add("@ci", DbType.Int32)
                    cmdIns.Parameters.Add("@ce", DbType.Int32)
                    cmdIns.Parameters.Add("@pel", DbType.Int32)

                    cmdIns.Parameters.Add("@fid", DbType.Int32)
                    cmdIns.Parameters.Add("@pml", DbType.Double)
                    cmdIns.Parameters.Add("@m", DbType.Double)
                    cmdIns.Parameters.Add("@ct", DbType.Double)

                    cmdIns.Parameters.Add("@divId", DbType.Int32)
                    cmdIns.Parameters.Add("@cellIdx", DbType.Int32)

                    cmdIns.Parameters.Add("@zeta", DbType.Int32)
                    cmdIns.Parameters.Add("@note", DbType.String)

                    ' parent parametrico (NULL per PADRE, valorizzato per FIGLI)
                    cmdIns.Parameters.Add("@parentId", DbType.Int64)

                    '====================================================
                    ' 1A) ASSICURO CHE ESISTANO LE 4 RIGHE TELAIO (PARTE=1)
                    ' ✅ FIX: conto SOLO i PADRI (ParentBarraId IS NULL)
                    '====================================================
                    Dim telaioCount As Integer = 0
                    Using cmdChk As New SQLiteCommand("
SELECT COUNT(1)
FROM ElementiInLavorazioneBarre
WHERE UserId=@u AND ElementoGuid=@eg AND Vista=@v AND Parte=@p
  AND ParentBarraId IS NULL;", cn, tr)

                        cmdChk.Parameters.AddWithValue("@u", userId)
                        cmdChk.Parameters.AddWithValue("@eg", elementoGuid)
                        cmdChk.Parameters.AddWithValue("@v", vistaSafe)
                        cmdChk.Parameters.AddWithValue("@p", PARTE_TELAIO)
                        telaioCount = CInt(cmdChk.ExecuteScalar())
                    End Using

                    If telaioCount < 4 Then

                        Dim pidTop As Integer = modello.TopProfiloId
                        Dim pidRight As Integer = modello.RightProfiloId
                        Dim pidBottom As Integer = modello.BottomProfiloId
                        Dim pidLeft As Integer = modello.LeftProfiloId

                        Const a1Telaio As Integer = 45
                        Const a2Telaio As Integer = 45

                        '========================================================
                        ' ✅ FIX: EXTRA TELAIO su 45/45 (nominale + extra1 + extra2)
                        '========================================================
                        Dim lenTop As Integer = wMm + GetExtraTaglioMM(pidTop, 2, a1Telaio, cn, tr) + GetExtraTaglioMM(pidTop, 2, a2Telaio, cn, tr)
                        Dim lenBottom As Integer = wMm + GetExtraTaglioMM(pidBottom, 2, a1Telaio, cn, tr) + GetExtraTaglioMM(pidBottom, 2, a2Telaio, cn, tr)
                        Dim lenRight As Integer = hMm + GetExtraTaglioMM(pidRight, 1, a1Telaio, cn, tr) + GetExtraTaglioMM(pidRight, 1, a2Telaio, cn, tr)
                        Dim lenLeft As Integer = hMm + GetExtraTaglioMM(pidLeft, 1, a1Telaio, cn, tr) + GetExtraTaglioMM(pidLeft, 1, a2Telaio, cn, tr)

                        lenTop = Math.Max(1, lenTop)
                        lenBottom = Math.Max(1, lenBottom)
                        lenRight = Math.Max(1, lenRight)
                        lenLeft = Math.Max(1, lenLeft)


                        ' TOP
                        cmdIns.Parameters("@u").Value = userId
                        cmdIns.Parameters("@eg").Value = elementoGuid
                        cmdIns.Parameters("@cod").Value = ""
                        cmdIns.Parameters("@or").Value = origineSafe
                        cmdIns.Parameters("@oi").Value = If(offerItemId.HasValue, offerItemId.Value, CType(DBNull.Value, Object))
                        cmdIns.Parameters("@v").Value = vistaSafe

                        cmdIns.Parameters("@parte").Value = PARTE_TELAIO
                        cmdIns.Parameters("@lato").Value = 0
                        cmdIns.Parameters("@ori").Value = 2
                        cmdIns.Parameters("@pid").Value = pidTop
                        cmdIns.Parameters("@des").Value = "Telaio TOP"

                        cmdIns.Parameters("@len").Value = lenTop
                        cmdIns.Parameters("@qta").Value = 1
                        cmdIns.Parameters("@a1").Value = a1Telaio
                        cmdIns.Parameters("@a2").Value = a2Telaio

                        cmdIns.Parameters("@ci").Value = modello.ColoreInternoId
                        cmdIns.Parameters("@ce").Value = modello.ColoreEsternoId
                        cmdIns.Parameters("@pel").Value = pellicola

                        cmdIns.Parameters("@fid").Value = 0
                        cmdIns.Parameters("@pml").Value = 0.0
                        cmdIns.Parameters("@m").Value = 0.0
                        cmdIns.Parameters("@ct").Value = 0.0

                        cmdIns.Parameters("@parentId").Value = CType(DBNull.Value, Object)
                        cmdIns.Parameters("@divId").Value = 0
                        cmdIns.Parameters("@cellIdx").Value = -1
                        cmdIns.Parameters("@zeta").Value = Math.Max(0, modello.TaglioZetaTopMM)
                        cmdIns.Parameters("@note").Value = ""
                        cmdIns.ExecuteNonQuery()

                        ' RIGHT
                        cmdIns.Parameters("@lato").Value = 1
                        cmdIns.Parameters("@ori").Value = 1
                        cmdIns.Parameters("@pid").Value = pidRight
                        cmdIns.Parameters("@des").Value = "Telaio RIGHT"
                        cmdIns.Parameters("@len").Value = lenRight
                        cmdIns.Parameters("@zeta").Value = Math.Max(0, modello.TaglioZetaRightMM)
                        cmdIns.ExecuteNonQuery()

                        ' BOTTOM
                        cmdIns.Parameters("@lato").Value = 2
                        cmdIns.Parameters("@ori").Value = 2
                        cmdIns.Parameters("@pid").Value = pidBottom
                        cmdIns.Parameters("@des").Value = "Telaio BOTTOM"
                        cmdIns.Parameters("@len").Value = lenBottom
                        cmdIns.Parameters("@zeta").Value = Math.Max(0, modello.TaglioZetaBottomMM)
                        cmdIns.ExecuteNonQuery()

                        ' LEFT
                        cmdIns.Parameters("@lato").Value = 3
                        cmdIns.Parameters("@ori").Value = 1
                        cmdIns.Parameters("@pid").Value = pidLeft
                        cmdIns.Parameters("@des").Value = "Telaio LEFT"
                        cmdIns.Parameters("@len").Value = lenLeft
                        cmdIns.Parameters("@zeta").Value = Math.Max(0, modello.TaglioZetaLeftMM)
                        cmdIns.ExecuteNonQuery()
                    End If

                    '====================================================
                    ' 1A-bis) UPDATE ZETA REFILATA SUL TELAIO (PARTE=1)
                    ' ✅ FIX: aggiorno SOLO i PADRI
                    '====================================================
                    Using cmdUpdZeta As New SQLiteCommand("
UPDATE ElementiInLavorazioneBarre
SET ZetaRefilataMM=@mm,
    UpdatedUtc=strftime('%Y-%m-%dT%H:%M:%fZ','now')
WHERE UserId=@u AND ElementoGuid=@eg AND Vista=@v AND Parte=@parteTelaio AND Lato=@lato
  AND ParentBarraId IS NULL;", cn, tr)

                        cmdUpdZeta.Parameters.AddWithValue("@u", userId)
                        cmdUpdZeta.Parameters.AddWithValue("@eg", elementoGuid)
                        cmdUpdZeta.Parameters.AddWithValue("@v", vistaSafe)
                        cmdUpdZeta.Parameters.AddWithValue("@parteTelaio", PARTE_TELAIO)
                        cmdUpdZeta.Parameters.Add("@lato", DbType.Int32)
                        cmdUpdZeta.Parameters.Add("@mm", DbType.Int32)

                        Dim rowsTop As Integer
                        Dim rowsRight As Integer
                        Dim rowsBottom As Integer
                        Dim rowsLeft As Integer

                        cmdUpdZeta.Parameters("@lato").Value = 0
                        cmdUpdZeta.Parameters("@mm").Value = Math.Max(0, modello.TaglioZetaTopMM)
                        rowsTop = cmdUpdZeta.ExecuteNonQuery()

                        cmdUpdZeta.Parameters("@lato").Value = 1
                        cmdUpdZeta.Parameters("@mm").Value = Math.Max(0, modello.TaglioZetaRightMM)
                        rowsRight = cmdUpdZeta.ExecuteNonQuery()

                        cmdUpdZeta.Parameters("@lato").Value = 2
                        cmdUpdZeta.Parameters("@mm").Value = Math.Max(0, modello.TaglioZetaBottomMM)
                        rowsBottom = cmdUpdZeta.ExecuteNonQuery()

                        cmdUpdZeta.Parameters("@lato").Value = 3
                        cmdUpdZeta.Parameters("@mm").Value = Math.Max(0, modello.TaglioZetaLeftMM)
                        rowsLeft = cmdUpdZeta.ExecuteNonQuery()


                    End Using

                    '========================================================
                    ' 1B) DIV (Parte=2) DA JSON
                    '========================================================
                    Dim seen As New HashSet(Of Integer)()

                    If divItems IsNot Nothing AndAlso divItems.Count > 0 Then
                        For Each it In divItems

                            If it Is Nothing Then Continue For
                            If Not it.Enabled Then Continue For
                            If it.NodeId <= 0 Then Continue For
                            If Not seen.Add(it.NodeId) Then Continue For

                            Dim isMontante As Boolean = (it.Type = 2)
                            Dim orient As Integer = If(isMontante, 1, 2)
                            Dim descr As String = If(isMontante, "Montante", "Traverso")

                            Dim profId As Integer = 0
                            If it.Sezione IsNot Nothing AndAlso it.Sezione.Profilo IsNot Nothing Then
                                profId = it.Sezione.Profilo.ProfiloId
                            End If
                            If profId <= 0 Then Continue For

                            '================================================
                            ' LUNGHEZZA DIV REALE DAL JSON (LenMM)
                            '================================================
                            Dim baseLenMm As Integer = Math.Max(0, it.LenMM)
                            If baseLenMm <= 0 Then Continue For

                            Const aDiv1 As Integer = 90
                            Const aDiv2 As Integer = 90

                            Dim extra1 As Integer = GetExtraTaglioMM(profId, orient, aDiv1, cn, tr)
                            Dim extra2 As Integer = GetExtraTaglioMM(profId, orient, aDiv2, cn, tr)

                            Dim lenMm As Integer = Math.Max(0, baseLenMm + extra1 + extra2)
                            If lenMm <= 0 Then Continue For

                            Dim rinforzoId As Integer = 0
                            If it.Sezione IsNot Nothing AndAlso it.Sezione.Rinforzo IsNot Nothing Then
                                If it.Sezione.Rinforzo.Enabled AndAlso it.Sezione.Rinforzo.ProfiloId > 0 Then
                                    rinforzoId = it.Sezione.Rinforzo.ProfiloId
                                End If
                            End If

                            If rinforzoId > 0 Then
                                Dim exR1 As Integer = GetExtraTaglioMM(rinforzoId, orient, 90, cn, tr)
                                Dim exR2 As Integer = GetExtraTaglioMM(rinforzoId, orient, 90, cn, tr)
                                Debug.WriteLine($"[DIV/RIN] NodeId={it.NodeId} LenMM={baseLenMm} extraDIV=({extra1},{extra2}) DIVfinal={lenMm} RinforzoId={rinforzoId} extraR=({exR1},{exR2})")
                            End If

                            cmdIns.Parameters("@zeta").Value = 0

                            InsertBarraDivSegment(cmdIns,
        userId:=userId,
        elementoGuid:=elementoGuid,
        origine:=origineSafe,
        offerItemId:=offerItemId,
        vista:=vistaSafe,
        parte:=PARTE_DIV,
        orientamento:=orient,
        profiloId:=profId,
        descrizione:=descr,
        divNodeId:=it.NodeId,
        cellIndex:=-1,
        lunghezzaMm:=lenMm,
        baseLenNoExtraMm:=baseLenMm,
        coloreInternoId:=modello.ColoreInternoId,
        coloreEsternoId:=modello.ColoreEsternoId,
        pellicolaLati:=pellicola,
        modello:=modello,
        rinforzoProfiloId:=rinforzoId)

                        Next
                    End If

                    '========================================================
                    ' 1C) ACCOPPIATORI (Parte=3) DA JSON
                    ' - LenMM arriva dal JSON
                    ' - ✅ FIX: fallback (se LenMM=0) usa SEMPRE le NOMINALI wMm/hMm
                    '========================================================
                    cmdIns.Parameters("@zeta").Value = 0

                    InsertAccoppiatoriLato(cmdIns, userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                       0, If(modello.AccTopJson, ""), modello, pellicola, wMm, hMm)

                    InsertAccoppiatoriLato(cmdIns, userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                       1, If(modello.AccRightJson, ""), modello, pellicola, wMm, hMm)

                    InsertAccoppiatoriLato(cmdIns, userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                       2, If(modello.AccBottomJson, ""), modello, pellicola, wMm, hMm)

                    InsertAccoppiatoriLato(cmdIns, userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                       3, If(modello.AccLeftJson, ""), modello, pellicola, wMm, hMm)

                End Using ' cmdIns

                tr.Commit()

            End Using ' tr
        End Using ' cn

    End Sub
    '=========================================================
    ' ACCOPPIATORI (Parte=3) - inserisce la CATENA del lato
    '---------------------------------------------------------
    ' FIX:
    ' - MAI usare modello.LarghezzaMM/AltezzaMM come fallback
    ' - fallback SOLO su misure NOMINALI passate (wNomMm/hNomMm)
    '=========================================================
    Private Sub InsertAccoppiatoriLato(cmdIns As SQLiteCommand,
                                  userId As String,
                                  elementoGuid As String,
                                  origine As String,
                                  offerItemId As Integer?,
                                  vista As Integer,
                                  lato As Integer,
                                  json As String,
                                  modello As ModelloElemento,
                                  pellicolaLati As Integer,
                                  wNomMm As Integer,
                                  hNomMm As Integer)

        If cmdIns Is Nothing Then Exit Sub
        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub
        If modello Is Nothing Then Exit Sub

        Dim cn As SQLiteConnection = TryCast(cmdIns.Connection, SQLiteConnection)
        Dim tr As SQLiteTransaction = TryCast(cmdIns.Transaction, SQLiteTransaction)
        If cn Is Nothing Then Exit Sub

        Const PARTE_ACC As Integer = 3

        ' lato: 0=TOP 1=RIGHT 2=BOTTOM 3=LEFT
        If lato < 0 OrElse lato > 3 Then Exit Sub

        ' Orientamento: TOP/BOTTOM=orizzontale(2)  RIGHT/LEFT=verticale(1)
        Dim orient As Integer = If(lato = 0 OrElse lato = 2, 2, 1)

        Dim nodes As List(Of AccJsonNode) = ParseAccNodes(json)
        If nodes Is Nothing OrElse nodes.Count = 0 Then Exit Sub

        ' ordine stabile
        nodes = nodes _
        .OrderBy(Function(n) n.Ordine) _
        .ThenBy(Function(n) n.NodeId) _
        .ToList()

        Dim prevId As Long = 0 ' catena ParentBarraId (root->child->child)

        For Each n In nodes

            If n Is Nothing Then Continue For
            If n.NodeId <= 0 Then Continue For
            If n.ProfiloId <= 0 Then Continue For

            '----------------------------
            ' REGOLA UFFICIALE ACC:
            ' LenFinal = LenBasePulita + Extra1 + Extra2
            '----------------------------
            Dim lenBasePulita As Integer = Math.Max(0, n.LenMM)

            ' ✅ FIX: fallback SOLO su NOMINALI (NON modello)
            If lenBasePulita <= 0 Then
                Dim wSafe As Integer = Math.Max(1, wNomMm)
                Dim hSafe As Integer = Math.Max(1, hNomMm)
                lenBasePulita = If(orient = 2, wSafe, hSafe)
            End If

            Const ang1Acc As Integer = 90
            Const ang2Acc As Integer = 90

            Dim extra1 As Integer = GetExtraTaglioMM(n.ProfiloId, orient, ang1Acc, cn, tr)
            Dim extra2 As Integer = GetExtraTaglioMM(n.ProfiloId, orient, ang2Acc, cn, tr)

            Dim lenFinal As Integer = Math.Max(0, lenBasePulita + extra1 + extra2)
            If lenFinal <= 0 Then Continue For

            '----------------------------
            ' Prezzo/costo (come telaio/div)
            '----------------------------
            Dim fornId As Integer = 0
            Dim prezzoMl As Double = GetPrezzoMLProfilo_DaProfiloTecnico(n.ProfiloId, pellicolaLati, fornId, cn, tr)

            Dim qta As Integer = 1
            Dim metri As Double = (CDbl(lenFinal) / 1000.0R) * CDbl(qta)
            Dim costoTot As Double = prezzoMl * metri

            prezzoMl = Math.Round(prezzoMl, 4, MidpointRounding.AwayFromZero)
            metri = Math.Round(metri, 6, MidpointRounding.AwayFromZero)
            costoTot = Math.Round(costoTot, 2, MidpointRounding.AwayFromZero)

            '----------------------------
            ' Codice articolo (data-driven)
            '----------------------------
            Dim codiceArticolo As String =
            BuildCodiceArticolo_DB(
                profiloTecnicoId:=n.ProfiloId,
                marcaId:=modello.MarchioProfiloId,
                serieId:=modello.SistemaId,
                coloreInternoId:=modello.ColoreInternoId,
                coloreEsternoId:=modello.ColoreEsternoId,
                guarnizioneCode:="X",
                cn:=cn,
                tr:=tr)

            '----------------------------
            ' Descrizione + note
            '----------------------------
            Dim sideTxt As String = If(lato = 0, "TOP",
                          If(lato = 1, "RIGHT",
                          If(lato = 2, "BOTTOM", "LEFT")))

            Dim descr As String = $"Accoppiatore {sideTxt} (Ord={n.Ordine})"

            Dim note As String =
            $"ACC {sideTxt} NodeId={n.NodeId} Sporg={n.SporgenzaMM} " &
            $"SnapL={n.SnapL} SnapR={n.SnapR} SnapT={n.SnapT} SnapB={n.SnapB} " &
            $"LenBase={lenBasePulita} Extra=({extra1},{extra2})"

            '----------------------------
            ' INSERT riga ACC
            '----------------------------
            cmdIns.Parameters("@u").Value = userId
            cmdIns.Parameters("@eg").Value = elementoGuid
            cmdIns.Parameters("@or").Value = origine

            If offerItemId.HasValue Then
                cmdIns.Parameters("@oi").Value = offerItemId.Value
            Else
                cmdIns.Parameters("@oi").Value = DBNull.Value
            End If

            cmdIns.Parameters("@v").Value = vista

            cmdIns.Parameters("@parte").Value = PARTE_ACC
            cmdIns.Parameters("@lato").Value = lato
            cmdIns.Parameters("@ori").Value = orient

            cmdIns.Parameters("@pid").Value = n.ProfiloId
            cmdIns.Parameters("@des").Value = descr

            cmdIns.Parameters("@len").Value = lenFinal
            cmdIns.Parameters("@qta").Value = qta

            cmdIns.Parameters("@a1").Value = 90
            cmdIns.Parameters("@a2").Value = 90

            cmdIns.Parameters("@ci").Value = Math.Max(0, modello.ColoreInternoId)
            cmdIns.Parameters("@ce").Value = Math.Max(0, modello.ColoreEsternoId)
            cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

            If fornId > 0 Then
                cmdIns.Parameters("@fid").Value = fornId
            Else
                cmdIns.Parameters("@fid").Value = DBNull.Value
            End If

            cmdIns.Parameters("@pml").Value = prezzoMl
            cmdIns.Parameters("@m").Value = metri
            cmdIns.Parameters("@ct").Value = costoTot

            cmdIns.Parameters("@divId").Value = -1
            cmdIns.Parameters("@cellIdx").Value = -1

            cmdIns.Parameters("@zeta").Value = 0
            cmdIns.Parameters("@cod").Value = If(codiceArticolo, "")
            cmdIns.Parameters("@note").Value = note

            ' catena: root=NULL, poi parent=prevId
            If prevId > 0 Then
                cmdIns.Parameters("@parentId").Value = prevId
            Else
                cmdIns.Parameters("@parentId").Value = DBNull.Value
            End If

            cmdIns.ExecuteNonQuery()

            '----------------------------
            ' last_insert_rowid (ACC id)
            '----------------------------
            Dim accId As Long = 0
            Using cmdLastAcc As New SQLiteCommand("SELECT last_insert_rowid();", cn, tr)
                Dim objAcc = cmdLastAcc.ExecuteScalar()
                If objAcc IsNot Nothing AndAlso objAcc IsNot DBNull.Value Then
                    Long.TryParse(objAcc.ToString(), accId)
                End If
            End Using

            '----------------------------
            ' FIGLI ACC (rif='FIGLIO')
            ' base = lenBasePulita (prima degli extra)
            ' parent = accId
            '----------------------------
            If accId > 0 Then
                InsertFigliAccoppiatore(cmdIns,
                                    userId:=userId,
                                    elementoGuid:=elementoGuid,
                                    origine:=origine,
                                    offerItemId:=offerItemId,
                                    vista:=vista,
                                    lato:=lato,
                                    orient:=orient,
                                    accProfiloTecnicoId:=n.ProfiloId,
                                    accParentId:=accId,
                                    baseLenNoExtraMm:=lenBasePulita,
                                    coloreInternoId:=modello.ColoreInternoId,
                                    coloreEsternoId:=modello.ColoreEsternoId,
                                    pellicolaLati:=pellicolaLati,
                                    modello:=modello)

                prevId = accId
            End If

        Next

    End Sub
    '=========================================================
    ' HELPER: lunghezza DIV calcolata dal JSON + celle
    ' - MONTANTE: SEMPRE Root.H (continuo, non si spezza mai)
    ' - TRAVERSO:
    '     - se CellIndex >= 0 => larghezza cella (leaf 0-based)
    '     - se CellIndex < 0  => Root.W (ROOT)
    '=========================================================
    Private Function GetDivLenFromJson(ctx As FrameGeometryContext,
                                   vista As Integer,
                                   dn As FrameGeometryContext.DivisioneRenderNode) As Integer

        If ctx Is Nothing OrElse dn Is Nothing OrElse dn.Source Is Nothing Then Return 0

        Dim root As RectangleF = GetRootByVista(ctx, vista)
        If root.Width <= 0 OrElse root.Height <= 0 Then Return 0

        Dim cells As List(Of FrameGeometryContext.CellaRenderNode) = GetCellsByVista(ctx, vista)

        Dim isMontante As Boolean =
        (dn.Source.Type = TS_SOFTWARE.DivisioniJson.JsonMontanteTraverso.DivType.MONTANTE)

        Dim cellIdx As Integer = -1
        Try
            cellIdx = dn.Source.CellIndex
        Catch
            cellIdx = -1
        End Try

        '========================
        ' MONTANTE: continuo sempre
        '========================
        If isMontante Then
            Return Math.Max(1, CInt(Math.Round(root.Height)))
        End If

        '========================
        ' TRAVERSO:
        ' - locale: usa larghezza cella (0..N-1)
        ' - root: usa larghezza root (-1)
        '========================
        If cellIdx >= 0 AndAlso cells IsNot Nothing AndAlso cellIdx < cells.Count Then

            Dim c = cells(cellIdx)
            If c IsNot Nothing AndAlso c.Rect.Width > 0 Then
                Dim wCell As Integer = CInt(Math.Round(c.Rect.Width))
                Return Math.Max(1, wCell)
            End If

        End If

        ' ROOT (cellIdx < 0) oppure cellIdx fuori range
        Return Math.Max(1, CInt(Math.Round(root.Width)))

    End Function
    Private Function ParseDivItemsFromJson(divisioniJson As String) As List(Of DivJsonItem)

        Dim res As New List(Of DivJsonItem)()
        If String.IsNullOrWhiteSpace(divisioniJson) Then Return res

        Try
            Dim opt As New JsonSerializerOptions With {
            .PropertyNameCaseInsensitive = True
        }

            Dim root As DivJsonRoot = JsonSerializer.Deserialize(Of DivJsonRoot)(divisioniJson, opt)
            If root Is Nothing OrElse root.Divisioni Is Nothing OrElse root.Divisioni.Items Is Nothing Then Return res
            If Not root.Divisioni.Enabled Then Return res

            ' solo enabled + NodeId validi
            For Each it In root.Divisioni.Items
                If it Is Nothing Then Continue For
                If Not it.Enabled Then Continue For
                If it.NodeId <= 0 Then Continue For
                res.Add(it)
            Next

        Catch
            ' se json non parseabile -> torna lista vuota (non crash)
            Return New List(Of DivJsonItem)()
        End Try

        Return res
    End Function


    '========================================================
    ' Angoli telaio in base al FrameType
    ' - Angolo1 = taglio "inizio barra"
    ' - Angolo2 = taglio "fine barra"
    ' Convenzione:
    '   TOP/BOTTOM : A1=sinistra, A2=destra
    '   LEFT/RIGHT : A1=alto,     A2=basso
    '========================================================
    Private Function GetAngoliTelaio(frameTypeId As Integer, lato As Integer) As (Integer, Integer)

        ' default: telaio classico a 45°
        Dim a1 As Integer = 45
        Dim a2 As Integer = 45

        ' T2/T3: BOTTOM a 90°, verticali con piede a 90°
        If frameTypeId = CInt(FrameType.TF02_45_INT90) OrElse
       frameTypeId = CInt(FrameType.TF03_45_EST90) Then

            Select Case lato
                Case 0 ' TOP
                    a1 = 45 : a2 = 45
                Case 2 ' BOTTOM
                    a1 = 90 : a2 = 90
                Case 1 ' RIGHT
                    a1 = 45 : a2 = 90
                Case 3 ' LEFT
                    a1 = 90 : a2 = 45
            End Select
        End If

        Return (a1, a2)
    End Function

    '========================================================
    ' EXTRA TAGLIO (mm) da DB:
    ' 1) ProfiliTecnici_ComposizioneTaglio  (profilo_tecnico_id -> id = taglio_id)
    ' 2) ProfiliTecnici_ComposizioneTaglioSetupKV (taglio_id + chiave -> valore)
    '
    ' Regola chiavi:
    ' - orientamento = 2 (orizzontale) -> numTaglioOrizzontale45 / numTaglioOrizzontale90
    ' - orientamento = 1 (verticale)   -> numTaglioVerticale45   / numTaglioVerticale90
    ' - angolo = 45 oppure 90
    '========================================================
    Private Function GetExtraTaglioMM(profiloTecnicoId As Integer,
                                 orientamento As Integer,
                                 angolo As Integer,
                                 cn As SQLiteConnection,
                                 tr As SQLiteTransaction) As Integer

        If profiloTecnicoId <= 0 Then Return 0
        If cn Is Nothing Then Return 0
        If angolo <> 45 AndAlso angolo <> 90 Then Return 0

        ' 1) scelgo la chiave
        Dim chiave As String = ""
        If orientamento = 2 Then
            chiave = If(angolo = 45, "numTaglioOrizzontale45", "numTaglioOrizzontale90")
        ElseIf orientamento = 1 Then
            chiave = If(angolo = 45, "numTaglioVerticale45", "numTaglioVerticale90")
        Else
            Return 0
        End If

        Try
            ' 2) trovo taglio_id (id composizione taglio) partendo dal profilo tecnico
            Dim taglioId As Integer = 0
            Using cmdTaglio As New SQLiteCommand("
SELECT id
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @pid
  AND rif = 'PADRE'
LIMIT 1;", cn, tr)

                cmdTaglio.Parameters.AddWithValue("@pid", profiloTecnicoId)

                Dim objTaglio As Object = cmdTaglio.ExecuteScalar()
                If objTaglio Is Nothing OrElse objTaglio Is DBNull.Value Then Return 0
                If Not Integer.TryParse(objTaglio.ToString(), taglioId) Then Return 0
                If taglioId <= 0 Then Return 0
            End Using

            ' 3) leggo valore (anche negativo!)
            Using cmd As New SQLiteCommand("
SELECT valore
FROM ProfiliTecnici_ComposizioneTaglioSetupKV
WHERE taglio_id = @tid
  AND chiave = @k
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@tid", taglioId)
                cmd.Parameters.AddWithValue("@k", chiave)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return 0

                Dim v As Integer
                If Integer.TryParse(obj.ToString(), v) Then
                    Return v ' <-- può essere negativo
                End If

                Dim d As Double
                If Double.TryParse(obj.ToString(),
                               Globalization.NumberStyles.Any,
                               Globalization.CultureInfo.InvariantCulture, d) Then
                    Return CInt(Math.Round(d)) ' <-- può essere negativo
                End If

                Return 0
            End Using

        Catch
            Return 0
        End Try
    End Function

    '========================================================
    ' CODICE ARTICOLO (DATA-DRIVEN) - Template decide separatori
    ' Placeholder:
    '   {MARCA} {SERIE} {NUCLEO} {GUARN} {CODTEC} {PEL_RULE} {PEL_EST} {PEL_INT}
    '
    ' REGOLA GUARN:
    ' - se ESTERNO è STANDARD => master = ESTERNO
    ' - altrimenti            => master = INTERNO
    '
    ' REGOLA PEL (NUOVA):
    ' - i colori STANDARD (IsStandard=1 oppure codice_colore="S") NON contano come pellicola
    ' - se nessuna pellicola -> PEL vuoto
    ' - se bicolore -> "1" + 4 cifre EST + " " + 4 cifre INT  (✅ spazio richiesto)
    ' - se solo esterno -> "2" + 4 cifre EST
    ' - se solo interno -> "3" + 4 cifre INT
    '========================================================
    Private Function BuildCodiceArticolo_DB(profiloTecnicoId As Integer,
                                       marcaId As Integer,
                                       serieId As Integer,
                                       coloreInternoId As Integer,
                                       coloreEsternoId As Integer,
                                       guarnizioneCode As String, ' ignorato (GUARN da DB)
                                       cn As SQLiteConnection,
                                       tr As SQLiteTransaction) As String

        If profiloTecnicoId <= 0 Then Return ""
        If cn Is Nothing Then Return ""

        '=====================================================
        ' 1) Template
        '=====================================================
        Dim template As String = ""
        GetTemplateCodifica_NoSep(marcaId, serieId, template, cn, tr)

        If String.IsNullOrWhiteSpace(template) Then
            template = "{MARCA}{SERIE}{NUCLEO}{GUARN}{CODTEC}{PEL_RULE}{PEL_EST}{PEL_INT}"
        End If

        '=====================================================
        ' 2) MARCA / SERIE
        '=====================================================
        Dim codMarca As String = GetCodiceStampaGruppo(marcaId, cn, tr)
        Dim codSerie As String = GetCodiceStampaGruppo(serieId, cn, tr)

        If String.IsNullOrWhiteSpace(codMarca) Then codMarca = "0"
        If String.IsNullOrWhiteSpace(codSerie) Then codSerie = "0"

        '=====================================================
        ' 3) NUCLEO (master colore per base/guarn)
        '=====================================================
        Dim masterColorId As Integer = GetMasterColorIdForBaseGuarn(coloreInternoId, coloreEsternoId, cn, tr)

        Dim nucleo As String = GetCodiceNucleo(masterColorId, cn, tr)
        If String.IsNullOrWhiteSpace(nucleo) Then nucleo = "0"

        '=====================================================
        ' 4) Controllo "standard" (ESTERNO = "S")
        '=====================================================
        Dim codColEst As String = GetCodiceColoreBaseFromColoreId(coloreEsternoId, cn, tr)
        Dim esternoIsStandardS As Boolean = String.Equals(codColEst, "S", StringComparison.OrdinalIgnoreCase)
        ' (nota: variabile mantenuta perché già nel tuo codice; qui non cambia la logica)

        '=====================================================
        ' 5) GUARN
        '=====================================================
        Dim guarn As String = GetGuarnCodeFromColori(coloreInternoId, coloreEsternoId, cn, tr)
        If String.IsNullOrWhiteSpace(guarn) Then guarn = "0"

        '=====================================================
        ' 6) CODTEC
        '=====================================================
        Dim codTec As String = GetCodiceTecnicoDaProfiloTecnico(profiloTecnicoId, cn, tr)
        If String.IsNullOrWhiteSpace(codTec) Then codTec = "00"

        '=====================================================
        ' 7) PEL (con IsStandard)
        '=====================================================
        Dim pelRule As String = ""
        Dim pelEst As String = ""
        Dim pelInt As String = ""

        Dim intCounts As Boolean = (coloreInternoId > 0 AndAlso Not IsColoreStandard(coloreInternoId, cn, tr))
        Dim estCounts As Boolean = (coloreEsternoId > 0 AndAlso Not IsColoreStandard(coloreEsternoId, cn, tr))

        If Not intCounts AndAlso Not estCounts Then
            pelRule = ""
            pelEst = ""
            pelInt = ""
        ElseIf estCounts AndAlso intCounts Then
            pelRule = "1"
            pelEst = GetCodiceProfiloNum4(coloreEsternoId, cn, tr)
            pelInt = " " & GetCodiceProfiloNum4(coloreInternoId, cn, tr) ' ✅ spazio tra EST e INT
        ElseIf estCounts Then
            pelRule = "2"
            pelEst = GetCodiceProfiloNum4(coloreEsternoId, cn, tr)
            pelInt = ""
        Else
            pelRule = "3"
            pelEst = ""
            pelInt = GetCodiceProfiloNum4(coloreInternoId, cn, tr)
        End If

        '=====================================================
        ' 8) Replace
        '=====================================================
        Dim res As String = template

        res = res.Replace("{MARCA}", codMarca.Trim())
        res = res.Replace("{SERIE}", codSerie.Trim())
        res = res.Replace("{NUCLEO}", nucleo.Trim())
        res = res.Replace("{GUARN}", guarn.Trim())
        res = res.Replace("{CODTEC}", codTec.Trim())

        '========================================
        ' BLOCCO PEL CON SPAZI COMPLETI
        '========================================
        Dim pelBlock As String = ""

        If Not String.IsNullOrWhiteSpace(pelRule) Then

            pelBlock = pelRule

            If Not String.IsNullOrWhiteSpace(pelEst) Then
                pelBlock &= " " & pelEst
            End If

            If Not String.IsNullOrWhiteSpace(pelInt) Then
                pelBlock &= " " & pelInt
            End If

            ' ✅ spazio PRIMA del blocco PEL
            pelBlock = " " & pelBlock

        End If

        ' rimpiazzo
        res = res.Replace("{PEL_RULE}", pelBlock)
        res = res.Replace("{PEL_EST}", "")
        res = res.Replace("{PEL_INT}", "")

        ' rimpiazzo tutto insieme
        res = res.Replace("{PEL_RULE}", pelBlock)
        res = res.Replace("{PEL_EST}", "")
        res = res.Replace("{PEL_INT}", "")

        '=====================================================
        ' 9) Pulizia finale (toglie separatori orfani/doppi)
        '=====================================================
        res = NormalizeCodiceArticolo(res)

        Return res.Trim()
    End Function

    '--------------------------------------------------------
    ' Pulisce il codice dopo Replace:
    ' - elimina doppi separatori e spazi
    ' - elimina separatori finali/iniziali rimasti "orfani"
    '--------------------------------------------------------
    Private Function NormalizeCodiceArticolo(s As String) As String
        If String.IsNullOrWhiteSpace(s) Then Return ""

        Dim x As String = s.Trim()

        ' collassa spazi multipli
        While x.Contains("  ")
            x = x.Replace("  ", " ")
        End While

        ' collassa separatori doppi comuni
        While x.Contains("--") : x = x.Replace("--", "-") : End While
        While x.Contains("//") : x = x.Replace("//", "/") : End While
        While x.Contains("__") : x = x.Replace("__", "_") : End While

        ' elimina combinazioni tipo "-/" "/-" ecc (capita quando PEL è vuoto nel mezzo)
        x = x.Replace("-/", "/").Replace("/-", "/")
        x = x.Replace("_/", "/").Replace("/_", "/")
        x = x.Replace("-_", "-").Replace("_-", "-")

        ' trim separatori ai bordi
        x = x.Trim(" "c, "-"c, "/"c, "_"c)

        Return x
    End Function



    '--------------------------------------------------------
    ' Template codifica per marca/serie (SENZA separatore)
    ' - prima prova: (marca_id + serie_id)
    ' - poi fallback: (marca_id + serie_id IS NULL)
    ' Tabella: CodificaProfiloTemplate
    ' Colonne attese: template, is_active, marca_id, serie_id
    '--------------------------------------------------------
    Private Sub GetTemplateCodifica_NoSep(marcaId As Integer,
                                     serieId As Integer,
                                     ByRef template As String,
                                     cn As SQLiteConnection,
                                     tr As SQLiteTransaction)

        template = ""
        If marcaId <= 0 OrElse cn Is Nothing Then Exit Sub

        Try
            Using cmd As New SQLiteCommand("
SELECT template
FROM CodificaProfiloTemplate
WHERE is_active = 1
  AND marca_id = @m
  AND (serie_id = @s OR serie_id IS NULL)
ORDER BY CASE WHEN serie_id = @s THEN 0 ELSE 1 END
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@m", marcaId)
                cmd.Parameters.AddWithValue("@s", serieId)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then
                    template = ""
                Else
                    template = obj.ToString()
                End If
            End Using
        Catch
            template = ""
        End Try

    End Sub

    '--------------------------------------------------------
    ' Template codifica per marca/serie
    ' - prima prova: (marca_id + serie_id)
    ' - poi fallback: (marca_id + serie_id IS NULL)
    '--------------------------------------------------------
    Private Sub GetTemplateCodifica(marcaId As Integer,
                               serieId As Integer,
                               ByRef template As String,
                               ByRef separatore As String,
                               cn As SQLiteConnection,
                               tr As SQLiteTransaction)

        template = ""
        separatore = "/"
        If marcaId <= 0 OrElse cn Is Nothing Then Exit Sub

        Try
            Using cmd As New SQLiteCommand("
SELECT template, separatore
FROM CodificaProfiloTemplate
WHERE is_active = 1
  AND marca_id = @m
  AND (serie_id = @s OR serie_id IS NULL)
ORDER BY CASE WHEN serie_id = @s THEN 0 ELSE 1 END
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@m", marcaId)
                cmd.Parameters.AddWithValue("@s", serieId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        If Not IsDBNull(rd("template")) Then template = rd("template").ToString()
                        If Not IsDBNull(rd("separatore")) Then separatore = rd("separatore").ToString()
                    End If
                End Using
            End Using
        Catch
            template = ""
            separatore = "/"
        End Try
    End Sub

    '--------------------------------------------------------
    ' GruppiProfili.codiceStampa
    '--------------------------------------------------------
    Private Function GetCodiceStampaGruppo(gruppoId As Integer,
                                      cn As SQLiteConnection,
                                      tr As SQLiteTransaction) As String
        If gruppoId <= 0 OrElse cn Is Nothing Then Return ""

        Try
            Using cmd As New SQLiteCommand("
SELECT CodiceStampa
FROM GruppiProfili
WHERE id = @id
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@id", gruppoId)
                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return ""
                Return obj.ToString()
            End Using
        Catch
            Return ""
        End Try
    End Function

    '--------------------------------------------------------
    ' NUCLEO:
    ' - se colore interno <=0 => "0"
    ' - altrimenti:
    '   ColoriPerMarcaProfilo.id = coloreInternoId -> corpo_base_id
    '   Corpo_base_profilo.id = corpo_base_id -> codice_colore
    '--------------------------------------------------------
    Private Function GetCodiceNucleo(coloreInternoId As Integer,
                                cn As SQLiteConnection,
                                tr As SQLiteTransaction) As String

        If coloreInternoId <= 0 Then Return "0"
        If cn Is Nothing Then Return "0"

        Try
            Using cmd As New SQLiteCommand("
SELECT cb.codice_colore
FROM ColoriPerMarcaProfilo c
JOIN Corpo_base_profilo cb ON cb.id = c.corpo_base_id
WHERE c.id = @cid
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@cid", coloreInternoId)
                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return "0"
                Return obj.ToString()
            End Using
        Catch
            Return "0"
        End Try
    End Function

    '--------------------------------------------------------
    ' CODTEC:
    ' ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id) -> profilo_base_id
    ' ProfiliBase(id) -> codice_tecnico
    ' NB: usa rif='PADRE'
    '--------------------------------------------------------
    Private Function GetCodiceTecnicoDaProfiloTecnico(profiloTecnicoId As Integer,
                                                 cn As SQLiteConnection,
                                                 tr As SQLiteTransaction) As String
        If profiloTecnicoId <= 0 OrElse cn Is Nothing Then Return ""

        Try
            Using cmd As New SQLiteCommand("
SELECT pb.codice_tecnico
FROM ProfiliTecnici_ComposizioneTaglio pct
JOIN ProfiliBase pb ON pb.id = pct.profilo_base_id
WHERE pct.profilo_tecnico_id = @ptid
  AND pct.rif = 'PADRE'
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@ptid", profiloTecnicoId)
                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return ""
                Return obj.ToString()
            End Using
        Catch
            Return ""
        End Try
    End Function

    '--------------------------------------------------------
    ' Pellicola 4 cifre:
    ' - se id<=0 => "0000"
    ' - altrimenti ColoriPerMarcaProfilo.codice_profilo_num (pad left 4)
    '--------------------------------------------------------
    Private Function GetCodiceProfiloNum4(coloreId As Integer,
                                     cn As SQLiteConnection,
                                     tr As SQLiteTransaction) As String
        If coloreId <= 0 OrElse cn Is Nothing Then Return "0000"

        Try
            Using cmd As New SQLiteCommand("
SELECT codice_profilo_num
FROM ColoriPerMarcaProfilo
WHERE id = @id
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@id", coloreId)
                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return "0000"

                Dim s As String = obj.ToString().Trim()
                ' normalizza a 4 cifre (es: "57" -> "0057")
                Dim n As Integer = 0
                If Integer.TryParse(s, n) Then
                    Return n.ToString("0000")
                End If

                ' se già stringa, pad a sinistra
                If s.Length >= 4 Then Return s.Substring(0, 4)
                Return s.PadLeft(4, "0"c)
            End Using
        Catch
            Return "0000"
        End Try
    End Function

    '=========================================================
    ' {GUARN} - REGOLA:
    ' - se ESTERNO è STANDARD => comanda ESTERNO
    ' - altrimenti            => comanda INTERNO
    '=========================================================
    Private Function GetGuarnCodeFromColori(coloreInternoId As Integer,
                                       coloreEsternoId As Integer,
                                       cn As SQLiteConnection,
                                       tr As SQLiteTransaction) As String

        If cn Is Nothing Then Return "0"

        Dim masterId As Integer = GetMasterColorIdForBaseGuarn(coloreInternoId, coloreEsternoId, cn, tr)
        Return GetGuarnCodeFromColoreId(masterId, cn, tr)

    End Function
    '=========================================================
    ' Lookup GUARN da DB:
    ' ColoriPerMarcaProfilo(id=coloreId) -> guarnizione_id
    ' Guarnizione(id=guarnizione_id) -> id_codice_profilo
    ' - se manca -> "0"
    '=========================================================
    Private Function GetGuarnCodeFromColoreId(coloreId As Integer,
                                         cn As SQLiteConnection,
                                         tr As SQLiteTransaction) As String

        If cn Is Nothing Then Return "0"

        ' se coloreId < 0 non esiste: normalizzo a 0
        If coloreId < 0 Then coloreId = 0

        Try
            Using cmd As New SQLiteCommand("
SELECT COALESCE(g.id_codice_profilo, 0) AS CodGuarn
FROM ColoriPerMarcaProfilo c
LEFT JOIN Guarnizione g ON g.id = c.guarnizione_id
WHERE c.id = @cid
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@cid", coloreId)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return "0"

                Dim s As String = obj.ToString().Trim()
                If String.IsNullOrWhiteSpace(s) Then Return "0"

                ' se numerico, normalizzo
                Dim n As Integer
                If Integer.TryParse(s, n) Then
                    If n <= 0 Then Return "0"
                    Return n.ToString()
                End If

                Return s
            End Using

        Catch
            Return "0"
        End Try

    End Function

    Private Function GetCodiceColoreBaseFromColoreId(coloreId As Integer,
                                                cn As SQLiteConnection,
                                                tr As SQLiteTransaction) As String
        If cn Is Nothing Then Return ""
        If coloreId <= 0 Then Return ""

        Try
            Using cmd As New SQLiteCommand("
SELECT cb.codice_colore
FROM ColoriPerMarcaProfilo c
JOIN Corpo_base_profilo cb ON cb.id = c.corpo_base_id
WHERE c.id = @cid
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@cid", coloreId)
                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return ""
                Return obj.ToString().Trim()
            End Using
        Catch
            Return ""
        End Try
    End Function
    '=========================================================
    ' STANDARD:
    ' - TRUE se:
    '   a) id <= 0 (assenza)  -> trattalo come standard (non pellicola)
    '   b) ColoriPerMarcaProfilo.IsStandard = 1
    '   c) oppure il codice_colore della base è "S"
    '=========================================================
    Private Function IsColoreStandard(coloreId As Integer,
                                  cn As SQLiteConnection,
                                  tr As SQLiteTransaction) As Boolean

        If cn Is Nothing Then Return False
        If coloreId <= 0 Then Return True

        Try
            Using cmd As New SQLiteCommand("
SELECT
  COALESCE(c.IsStandard, 0) AS IsStandard,
  COALESCE(cb.codice_colore, '') AS CodCol
FROM ColoriPerMarcaProfilo c
LEFT JOIN Corpo_base_profilo cb ON cb.id = c.corpo_base_id
WHERE c.id = @id
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@id", coloreId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return False

                    Dim isStd As Integer = 0
                    If Not IsDBNull(rd("IsStandard")) Then Integer.TryParse(rd("IsStandard").ToString(), isStd)

                    Dim codCol As String = ""
                    If Not IsDBNull(rd("CodCol")) Then codCol = rd("CodCol").ToString().Trim()

                    If isStd = 1 Then Return True
                    If String.Equals(codCol, "S", StringComparison.OrdinalIgnoreCase) Then Return True

                    Return False
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function
    '=========================================================
    ' PellicolaLati ufficiale:
    ' 0 = nessuna
    ' 1 = entrambi
    ' 2 = solo esterno
    ' 3 = solo interno
    '
    ' Un colore conta SOLO se:
    '   coloreId > 0 AND IsStandard = 0
    '=========================================================
    Private Function CalcPellicolaLati_DB(coloreInternoId As Integer,
                                      coloreEsternoId As Integer,
                                      cn As SQLiteConnection,
                                      tr As SQLiteTransaction) As Integer

        Dim intCounts As Boolean =
        (coloreInternoId > 0 AndAlso Not IsColoreStandard(coloreInternoId, cn, tr))

        Dim estCounts As Boolean =
        (coloreEsternoId > 0 AndAlso Not IsColoreStandard(coloreEsternoId, cn, tr))

        If intCounts AndAlso estCounts Then Return 1
        If estCounts AndAlso Not intCounts Then Return 2
        If intCounts AndAlso Not estCounts Then Return 3

        Return 0
    End Function
    '=========================================================
    ' COLORE MASTER per BASE/NUCLEO + GUARN
    ' REGOLA:
    ' - se ESTERNO è STANDARD => master = ESTERNO
    ' - altrimenti            => master = INTERNO
    ' fallback: se master <=0 prova l'altro, poi 0
    '=========================================================
    Private Function GetMasterColorIdForBaseGuarn(coloreInternoId As Integer,
                                             coloreEsternoId As Integer,
                                             cn As SQLiteConnection,
                                             tr As SQLiteTransaction) As Integer

        Dim estIsStd As Boolean = (coloreEsternoId > 0 AndAlso IsColoreStandard(coloreEsternoId, cn, tr))

        Dim master As Integer = If(estIsStd, coloreEsternoId, coloreInternoId)

        If master <= 0 Then
            master = If(estIsStd, coloreInternoId, coloreEsternoId)
        End If

        If master < 0 Then master = 0
        Return master
    End Function
    '=========================================================
    ' Prezzo profilo €/ml (DA PROFILO TECNICO -> PROFILO BASE)
    '
    ' REGOLA:
    ' 1) ProfiliTecnici_ComposizioneTaglio:
    '    - cerco riga PADRE (rif = 'PADRE' oppure rif = 0)
    '    - leggo profilo_base_id
    '
    ' 2) ProfiliBase_Fornitori:
    '    - cerco profilo_id = profilo_base_id
    '    - is_riferimento = 1
    '    - is_active = 1
    '
    ' 3) Scelta colonna prezzo:
    '    - PellicolaLati = 0  -> prezzo_base
    '    - PellicolaLati = 2 o 3 -> prezzo_1lato
    '    - PellicolaLati = 1  -> prezzo_bicolore
    '=========================================================
    Private Function GetPrezzoMLProfilo_DaProfiloTecnico(profiloTecnicoId As Integer,
                                                    pellicolaLati As Integer,
                                                    ByRef fornitoreId As Integer,
                                                    cn As SQLiteConnection,
                                                    tr As SQLiteTransaction) As Double

        fornitoreId = 0
        If profiloTecnicoId <= 0 Then Return 0.0R
        If cn Is Nothing Then Return 0.0R

        '-----------------------------------------------------
        ' 1) PROFILO BASE ID dal PADRE
        '-----------------------------------------------------
        Dim profiloBaseId As Integer = 0

        Try
            Using cmd As New SQLiteCommand("
SELECT profilo_base_id
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND (
        rif = 'PADRE'
        OR rif = 0
      )
  AND is_active = 1
ORDER BY ordine ASC
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@ptid", profiloTecnicoId)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return 0.0R
                If Not Integer.TryParse(obj.ToString(), profiloBaseId) Then Return 0.0R
                If profiloBaseId <= 0 Then Return 0.0R
            End Using
        Catch
            Return 0.0R
        End Try

        '-----------------------------------------------------
        ' 2) Prezzi dal fornitore di riferimento (BASE)
        '-----------------------------------------------------
        Try
            Using cmd As New SQLiteCommand("
SELECT fornitore_id, prezzo_base, prezzo_1lato, prezzo_bicolore
FROM ProfiliBase_Fornitori
WHERE profilo_id = @pbid
  AND is_riferimento = 1
  AND is_active = 1
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@pbid", profiloBaseId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return 0.0R

                    If Not IsDBNull(rd("fornitore_id")) Then
                        fornitoreId = CInt(rd("fornitore_id"))
                    End If

                    Dim pBase As Double = If(IsDBNull(rd("prezzo_base")), 0.0R, Convert.ToDouble(rd("prezzo_base")))
                    Dim p1Lato As Double = If(IsDBNull(rd("prezzo_1lato")), 0.0R, Convert.ToDouble(rd("prezzo_1lato")))
                    Dim pBi As Double = If(IsDBNull(rd("prezzo_bicolore")), 0.0R, Convert.ToDouble(rd("prezzo_bicolore")))

                    If pBase < 0 Then pBase = 0
                    If p1Lato < 0 Then p1Lato = 0
                    If pBi < 0 Then pBi = 0

                    '-------------------------------------------------
                    ' 3) Scelta prezzo in base a PellicolaLati
                    ' (la TUA regola)
                    '-------------------------------------------------
                    Select Case pellicolaLati
                        Case 1
                            Return pBi
                        Case 2, 3
                            Return p1Lato
                        Case Else
                            Return pBase
                    End Select
                End Using
            End Using

        Catch
            fornitoreId = 0
            Return 0.0R
        End Try

    End Function
    '=========================================================
    ' DEBUG helper: restituisce ProfiliBaseId dal ProfiloTecnicoId
    ' (PADRE = rif='PADRE' oppure rif=0)
    '=========================================================
    Private Function GetProfiloBaseId_DaProfiloTecnico(profiloTecnicoId As Integer,
                                                  cn As SQLiteConnection,
                                                  tr As SQLiteTransaction) As Integer
        If profiloTecnicoId <= 0 OrElse cn Is Nothing Then Return 0

        Try
            Using cmd As New SQLiteCommand("
SELECT profilo_base_id
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND (rif = 'PADRE' OR rif = 0)
  AND is_active = 1
ORDER BY ordine ASC
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@ptid", profiloTecnicoId)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return 0

                Dim id As Integer = 0
                If Integer.TryParse(obj.ToString(), id) Then Return Math.Max(0, id)
                Return 0
            End Using
        Catch
            Return 0
        End Try
    End Function

    '========================================================
    ' EXTRA TAGLIO (mm) da DB MA con taglio_id già noto
    ' (per i FIGLI: taglio_id = ProfiliTecnici_ComposizioneTaglio.id)
    '========================================================
    Private Function GetExtraTaglioMM_ByTaglioId(taglioId As Integer,
                                            orientamento As Integer,
                                            angolo As Integer,
                                            cn As SQLiteConnection,
                                            tr As SQLiteTransaction) As Integer

        If taglioId <= 0 Then Return 0
        If cn Is Nothing Then Return 0
        If angolo <> 45 AndAlso angolo <> 90 Then Return 0

        Dim chiave As String = ""
        If orientamento = 2 Then
            chiave = If(angolo = 45, "numTaglioOrizzontale45", "numTaglioOrizzontale90")
        ElseIf orientamento = 1 Then
            chiave = If(angolo = 45, "numTaglioVerticale45", "numTaglioVerticale90")
        Else
            Return 0
        End If

        Try
            Using cmd As New SQLiteCommand("
SELECT valore
FROM ProfiliTecnici_ComposizioneTaglioSetupKV
WHERE taglio_id = @tid
  AND chiave = @k
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@tid", taglioId)
                cmd.Parameters.AddWithValue("@k", chiave)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return 0

                Dim v As Integer
                If Integer.TryParse(obj.ToString(), v) Then Return v

                Dim d As Double
                If Double.TryParse(obj.ToString(),
                               Globalization.NumberStyles.Any,
                               Globalization.CultureInfo.InvariantCulture, d) Then
                    Return CInt(Math.Round(d))
                End If

                Return 0
            End Using
        Catch
            Return 0
        End Try

    End Function


    '========================================================
    ' Legge regola angoli FIGLIO da KV (taglio_id = pct.id)
    ' - chiave diversa per orientamento
    ' - default = 1 (non cambia)
    '========================================================
    Private Function GetRegolaAngoli_ByTaglioId(taglioId As Integer,
                                           orientamento As Integer,
                                           cn As SQLiteConnection,
                                           tr As SQLiteTransaction) As Integer

        If taglioId <= 0 Then Return 1
        If cn Is Nothing Then Return 1

        Dim chiave As String = ""
        If orientamento = 1 Then
            chiave = "cmbRegoleVerticale"
        ElseIf orientamento = 2 Then
            chiave = "cmbRegoleOrizzontale"
        Else
            Return 1
        End If

        Try
            Using cmd As New SQLiteCommand("
SELECT valore
FROM ProfiliTecnici_ComposizioneTaglioSetupKV
WHERE taglio_id = @tid
  AND chiave = @k
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@tid", taglioId)
                cmd.Parameters.AddWithValue("@k", chiave)

                Dim obj As Object = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return 1

                Dim r As Integer = 1
                If Integer.TryParse(obj.ToString(), r) Then
                    If r <> 1 AndAlso r <> 2 AndAlso r <> 3 Then Return 1
                    Return r
                End If

                Return 1
            End Using
        Catch
            Return 1
        End Try

    End Function

    '========================================================
    ' Applica regola al singolo angolo del PADRE
    '========================================================
    Private Function ApplyRegolaAngolo(angPadre As Integer, regola As Integer) As Integer
        Select Case regola
            Case 1
                Return angPadre
            Case 2
                ' 45 -> 90 (se è già 90 resta 90)
                If angPadre = 45 Then Return 90
                Return angPadre
            Case 3
                ' 90 -> 45 (se è già 45 resta 45)
                If angPadre = 90 Then Return 45
                Return angPadre
            Case Else
                Return angPadre
        End Select
    End Function

    '=========================================================
    ' FIGLI ACCOPPIATORE (rif='FIGLIO')
    ' - baseLenNoExtraMm = LenBasePulita dell'ACC (prima degli extra)
    ' - lenFinalFiglio = baseLenNoExtraMm + extra1 + extra2 (come FIGLI DIV)
    ' - ParentBarraId = accParentId (Id riga ACC appena inserita)
    '=========================================================
    Private Sub InsertFigliAccoppiatore(cmdIns As SQLiteCommand,
                                   userId As String,
                                   elementoGuid As String,
                                   origine As String,
                                   offerItemId As Integer?,
                                   vista As Integer,
                                   lato As Integer,
                                   orient As Integer,
                                   accProfiloTecnicoId As Integer,
                                   accParentId As Long,
                                   baseLenNoExtraMm As Integer,
                                   coloreInternoId As Integer,
                                   coloreEsternoId As Integer,
                                   pellicolaLati As Integer,
                                   modello As ModelloElemento)

        If cmdIns Is Nothing Then Exit Sub
        If accParentId <= 0 Then Exit Sub
        If baseLenNoExtraMm <= 0 Then Exit Sub
        If accProfiloTecnicoId <= 0 Then Exit Sub
        If modello Is Nothing Then Exit Sub

        Dim cn As SQLiteConnection = TryCast(cmdIns.Connection, SQLiteConnection)
        Dim tr As SQLiteTransaction = TryCast(cmdIns.Transaction, SQLiteTransaction)
        If cn Is Nothing Then Exit Sub

        Const PARTE_ACC As Integer = 3

        Try
            Using cmdFigli As New SQLiteCommand("
SELECT id AS taglio_id, codice, descrizione, COALESCE(quantita, 1) AS qta
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND rif = 'FIGLIO'
  AND is_active = 1
ORDER BY ordine ASC;", cn, tr)

                cmdFigli.Parameters.AddWithValue("@ptid", accProfiloTecnicoId)

                Using rd = cmdFigli.ExecuteReader()
                    While rd.Read()

                        Dim taglioIdFiglio As Integer = 0
                        If Not IsDBNull(rd("taglio_id")) Then Integer.TryParse(rd("taglio_id").ToString(), taglioIdFiglio)
                        If taglioIdFiglio <= 0 Then Continue While

                        Dim cod As String = If(IsDBNull(rd("codice")), "", rd("codice").ToString().Trim())
                        If String.IsNullOrWhiteSpace(cod) Then Continue While

                        Dim des As String = If(IsDBNull(rd("descrizione")), "FIGLIO", rd("descrizione").ToString().Trim())

                        Dim qFiglio As Integer = 1
                        If Not IsDBNull(rd("qta")) Then Integer.TryParse(rd("qta").ToString(), qFiglio)
                        qFiglio = Math.Max(1, qFiglio)

                        '========================
                        ' MISURA FIGLIO = BASE (LenBasePulita) + Extra1 + Extra2
                        '========================
                        Const a1 As Integer = 90
                        Const a2 As Integer = 90

                        Dim extraF1 As Integer = GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orient, a1, cn, tr)
                        Dim extraF2 As Integer = GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orient, a2, cn, tr)

                        Dim lenFinalFiglio As Integer = Math.Max(0, baseLenNoExtraMm + extraF1 + extraF2)
                        If lenFinalFiglio <= 0 Then Continue While

                        '========================
                        ' COSTO FIGLIO (prezzo_base del taglio_id)
                        '========================
                        Dim fornFiglio As Integer = 0
                        Dim prezzoBaseML As Double = GetPrezzoBaseML_ByTaglioId(taglioIdFiglio, fornFiglio, cn, tr)

                        Dim metriFiglio As Double = (CDbl(lenFinalFiglio) / 1000.0R) * CDbl(qFiglio)
                        Dim costoTotFiglio As Double = prezzoBaseML * metriFiglio

                        prezzoBaseML = Math.Round(prezzoBaseML, 4, MidpointRounding.AwayFromZero)
                        metriFiglio = Math.Round(metriFiglio, 6, MidpointRounding.AwayFromZero)
                        costoTotFiglio = Math.Round(costoTotFiglio, 2, MidpointRounding.AwayFromZero)

                        '========================
                        ' INSERT FIGLIO (sotto ACC)
                        '========================
                        cmdIns.Parameters("@u").Value = userId
                        cmdIns.Parameters("@eg").Value = elementoGuid
                        cmdIns.Parameters("@or").Value = origine

                        If offerItemId.HasValue Then
                            cmdIns.Parameters("@oi").Value = offerItemId.Value
                        Else
                            cmdIns.Parameters("@oi").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@v").Value = vista

                        cmdIns.Parameters("@parte").Value = PARTE_ACC
                        cmdIns.Parameters("@lato").Value = lato
                        cmdIns.Parameters("@ori").Value = orient

                        ' come tua convenzione: ProfiloId del FIGLIO = accProfiloTecnicoId (profilo tecnico ACC)
                        cmdIns.Parameters("@pid").Value = Math.Max(0, accProfiloTecnicoId)
                        cmdIns.Parameters("@des").Value = des

                        cmdIns.Parameters("@len").Value = lenFinalFiglio
                        cmdIns.Parameters("@qta").Value = qFiglio

                        cmdIns.Parameters("@a1").Value = a1
                        cmdIns.Parameters("@a2").Value = a2

                        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
                        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
                        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

                        If fornFiglio > 0 Then
                            cmdIns.Parameters("@fid").Value = fornFiglio
                        Else
                            cmdIns.Parameters("@fid").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@pml").Value = prezzoBaseML
                        cmdIns.Parameters("@m").Value = metriFiglio
                        cmdIns.Parameters("@ct").Value = costoTotFiglio

                        cmdIns.Parameters("@divId").Value = -1
                        cmdIns.Parameters("@cellIdx").Value = -1

                        cmdIns.Parameters("@zeta").Value = 0
                        cmdIns.Parameters("@cod").Value = cod
                        cmdIns.Parameters("@note").Value = "FIGLIO ACC"

                        ' ✅ PARENT = riga ACC
                        cmdIns.Parameters("@parentId").Value = accParentId

                        cmdIns.ExecuteNonQuery()

                    End While
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("[FIGLI ACC ERROR] " & ex.Message)
        End Try

    End Sub
#End Region

#Region "========================= ANTE (PARTE=4) ========================="

    Public Sub ClearAnteForUser(userId As String)
        If String.IsNullOrWhiteSpace(userId) Then Exit Sub

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()
            Using cmd As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u
  AND Parte = 4;", cn)
                cmd.Parameters.AddWithValue("@u", userId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    '=========================================================
    ' RebuildBarre_Ante
    '---------------------------------------------------------
    ' Inserisce i profili anta (Parte=4) per ogni modulo ANTA
    ' nella cella JSON del modello.
    ' Struttura per riga:
    '   Lato 0=TOP  1=RIGHT  2=BOTTOM  3=LEFT  4=ScambioBattuta
    '   DivNodeId = moduleIndex (riutilizzato per ANTA)
    '   CellIndex = cellIndex
    '=========================================================
    Public Sub RebuildBarre_Ante(userId As String,
                                 elementoGuid As String,
                                 origine As String,
                                 offerItemId As Integer?,
                                 vista As Integer,
                                 ctx As FrameGeometryContext,
                                 modello As ModelloElemento)

        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub
        If ctx Is Nothing OrElse modello Is Nothing Then Exit Sub

        Dim vistaSafe As Integer = vista
        If vistaSafe <> CInt(TipoVista.Interna) AndAlso vistaSafe <> CInt(TipoVista.Esterna) Then
            vistaSafe = CInt(TipoVista.Interna)
        End If

        Dim listaCelle = ctx.CelleInterno
        If listaCelle Is Nothing OrElse listaCelle.Count = 0 Then Exit Sub

        Dim cellsJson As String = If(modello.CellsJson, "")
        Dim origineSafe As String = If(String.IsNullOrWhiteSpace(origine), "CATALOGO", origine.Trim())
        Dim pellicola As Integer = CalcPellicolaLati(modello.ColoreInternoId, modello.ColoreEsternoId)

        Const PARTE_ANTA As Integer = 4

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()

            Using tr = cn.BeginTransaction()

                '====================================================
                ' DELETE Parte=4 per questo elemento
                '====================================================
                Using cmdDel As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u
  AND ElementoGuid = @eg
  AND Vista = @v
  AND Parte = @p;", cn, tr)
                    cmdDel.Parameters.AddWithValue("@u", userId)
                    cmdDel.Parameters.AddWithValue("@eg", elementoGuid)
                    cmdDel.Parameters.AddWithValue("@v", vistaSafe)
                    cmdDel.Parameters.AddWithValue("@p", PARTE_ANTA)
                    cmdDel.ExecuteNonQuery()
                End Using

                '====================================================
                ' INSERT command riutilizzabile
                '====================================================
                Using cmdIns As New SQLiteCommand("
INSERT INTO ElementiInLavorazioneBarre
(UserId, ElementoGuid, CodiceArticolo, Origine, OfferItemId, Vista,
 Parte, Lato, Orientamento, ProfiloId, Descrizione,
 LunghezzaMM, Quantita, Angolo1, Angolo2,
 ColoreInternoId, ColoreEsternoId, PellicolaLati,
 FornitoreId, PrezzoML, Metri, CostoTot,
 ParentBarraId, DivNodeId, CellIndex, ZetaRefilataMM, Note, UpdatedUtc)
VALUES
(@u, @eg, @cod, @or, @oi, @v,
 @parte, @lato, @ori, @pid, @des,
 @len, @qta, @a1, @a2,
 @ci, @ce, @pel,
 @fid, @pml, @m, @ct,
 @parentId, @divId, @cellIdx, @zeta, @note, strftime('%Y-%m-%dT%H:%M:%fZ','now'));", cn, tr)

                    cmdIns.Parameters.Add("@u", DbType.String)
                    cmdIns.Parameters.Add("@eg", DbType.String)
                    cmdIns.Parameters.Add("@cod", DbType.String)
                    cmdIns.Parameters.Add("@or", DbType.String)
                    cmdIns.Parameters.Add("@oi", DbType.Int32)
                    cmdIns.Parameters.Add("@v", DbType.Int32)
                    cmdIns.Parameters.Add("@parte", DbType.Int32)
                    cmdIns.Parameters.Add("@lato", DbType.Int32)
                    cmdIns.Parameters.Add("@ori", DbType.Int32)
                    cmdIns.Parameters.Add("@pid", DbType.Int32)
                    cmdIns.Parameters.Add("@des", DbType.String)
                    cmdIns.Parameters.Add("@len", DbType.Int32)
                    cmdIns.Parameters.Add("@qta", DbType.Int32)
                    cmdIns.Parameters.Add("@a1", DbType.Int32)
                    cmdIns.Parameters.Add("@a2", DbType.Int32)
                    cmdIns.Parameters.Add("@ci", DbType.Int32)
                    cmdIns.Parameters.Add("@ce", DbType.Int32)
                    cmdIns.Parameters.Add("@pel", DbType.Int32)
                    cmdIns.Parameters.Add("@fid", DbType.Int32)
                    cmdIns.Parameters.Add("@pml", DbType.Double)
                    cmdIns.Parameters.Add("@m", DbType.Double)
                    cmdIns.Parameters.Add("@ct", DbType.Double)
                    cmdIns.Parameters.Add("@parentId", DbType.Int64)
                    cmdIns.Parameters.Add("@divId", DbType.Int32)
                    cmdIns.Parameters.Add("@cellIdx", DbType.Int32)
                    cmdIns.Parameters.Add("@zeta", DbType.Int32)
                    cmdIns.Parameters.Add("@note", DbType.String)

                    '====================================================
                    ' Loop celle
                    '====================================================
                    For i As Integer = 0 To listaCelle.Count - 1

                        Dim c = listaCelle(i)
                        If c Is Nothing Then Continue For
                        If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For

                        Dim itV2 As TS_SOFTWARE.CellsJsonV2.CellItem =
                            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(cellsJson, i)

                        If itV2 Is Nothing Then Continue For
                        If Not itV2.Enabled Then Continue For
                        If itV2.Schema Is Nothing Then Continue For
                        If itV2.Schema.Modules Is Nothing OrElse itV2.Schema.Modules.Count = 0 Then Continue For

                        Dim wCellMm As Integer = CInt(Math.Round(c.Rect.Width))
                        Dim hCellMm As Integer = CInt(Math.Round(c.Rect.Height))

                        For m As Integer = 0 To itV2.Schema.Modules.Count - 1

                            Dim modV2 As TS_SOFTWARE.CellsJsonV2.CellModule = itV2.Schema.Modules(m)
                            If modV2 Is Nothing Then Continue For
                            If Not modV2.Enabled Then Continue For
                            If modV2.Role <> CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA) Then Continue For

                            '============================================
                            ' Profilo anta e misure
                            '============================================
                            Dim profiloAntaId As Integer = modello.AntaProfiloId

                            If modV2.Profiles IsNot Nothing AndAlso
                               modV2.Profiles.Anta IsNot Nothing AndAlso
                               modV2.Profiles.Anta.ProfiloId > 0 Then
                                profiloAntaId = modV2.Profiles.Anta.ProfiloId
                            End If

                            If profiloAntaId <= 0 Then Continue For

                            '============================================
                            ' Angoli taglio da JSON (default 45)
                            '============================================
                            Dim taglioTop As Integer = 45
                            Dim taglioRight As Integer = 45
                            Dim taglioBottom As Integer = 45
                            Dim taglioLeft As Integer = 45

                            Try
                                If modV2.Profiles IsNot Nothing AndAlso
                                   modV2.Profiles.Anta IsNot Nothing AndAlso
                                   modV2.Profiles.Anta.Taglio IsNot Nothing Then

                                    Dim tg = modV2.Profiles.Anta.Taglio
                                    If tg.Top > 0 Then taglioTop = tg.Top
                                    If tg.Right > 0 Then taglioRight = tg.Right
                                    If tg.Bottom > 0 Then taglioBottom = tg.Bottom
                                    If tg.Left > 0 Then taglioLeft = tg.Left
                                End If
                            Catch
                            End Try

                            '============================================
                            ' Dimensioni modulo (rapporto split)
                            '============================================
                            Dim ratio As Double = 1.0R
                            If modV2.Split IsNot Nothing AndAlso modV2.Split.Ratio > 0 Then
                                ratio = modV2.Split.Ratio
                            End If

                            Dim wModuloMm As Integer = wCellMm
                            Dim hModuloMm As Integer = hCellMm

                            If itV2.Schema.Modules.Count > 1 Then
                                wModuloMm = CInt(Math.Round(wCellMm * ratio))
                            End If
                            If wModuloMm <= 0 Then wModuloMm = wCellMm
                            If hModuloMm <= 0 Then hModuloMm = hCellMm

                            '============================================
                            ' Calcolo dimensioni reali anta (sormonto/rientro)
                            '============================================
                            Dim spInt As Integer = 40
                            Dim sormontoI As Integer = 0
                            Dim rientroJ As Integer = 0

                            If profiloAntaId > 0 Then
                                Try
                                    Dim repo As New ProfiliRepository(_connStr)
                                    Dim mis = repo.GetMisure(profiloAntaId)
                                    If mis IsNot Nothing Then
                                        If mis.SpessoreInternoMM > 0 Then spInt = mis.SpessoreInternoMM
                                        If mis.I > 0 Then sormontoI = mis.I
                                        If mis.J > 0 Then rientroJ = mis.J
                                    End If
                                Catch
                                End Try
                            End If

                            Dim telaioLeftPresente As Boolean = (modello.LeftProfiloId > 0)
                            Dim telaioRightPresente As Boolean = (modello.RightProfiloId > 0)
                            Dim telaioTopPresente As Boolean = (modello.TopProfiloId > 0)
                            Dim telaioBottomPresente As Boolean = (modello.BottomProfiloId > 0)

                            If itV2.Schema.Modules.Count = 2 Then
                                If m = 0 Then
                                    telaioRightPresente = False
                                ElseIf m = 1 Then
                                    telaioLeftPresente = False
                                End If
                            End If

                            Dim extLeft As Integer = If(telaioLeftPresente, sormontoI, -rientroJ)
                            Dim extRight As Integer = If(telaioRightPresente, sormontoI, -rientroJ)
                            Dim extTop As Integer = If(telaioTopPresente, sormontoI, -rientroJ)
                            Dim extBottom As Integer = If(telaioBottomPresente, sormontoI, -rientroJ)

                            Dim wAntaReale As Integer = Math.Max(1, wModuloMm + extLeft + extRight)
                            Dim hAntaReale As Integer = Math.Max(1, hModuloMm + extTop + extBottom)

                            '============================================
                            ' Inserimento 4 profili anta perimetrali
                            '============================================
                            ' TOP (orizzontale): A1=TaglioLeft, A2=TaglioRight
                            InsertBarraAnta(cmdIns, cn, tr,
                                userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                PARTE_ANTA, lato:=0, orientamento:=2,
                                profiloId:=profiloAntaId,
                                descrizione:=$"Anta TOP (Cell={i} Mod={m})",
                                cellIndex:=i, moduleIndex:=m,
                                baseLenMm:=wAntaReale,
                                angolo1:=taglioLeft, angolo2:=taglioRight,
                                coloreInternoId:=modello.ColoreInternoId,
                                coloreEsternoId:=modello.ColoreEsternoId,
                                pellicolaLati:=pellicola,
                                modello:=modello)

                            ' BOTTOM (orizzontale): A1=TaglioLeft, A2=TaglioRight
                            InsertBarraAnta(cmdIns, cn, tr,
                                userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                PARTE_ANTA, lato:=2, orientamento:=2,
                                profiloId:=profiloAntaId,
                                descrizione:=$"Anta BOTTOM (Cell={i} Mod={m})",
                                cellIndex:=i, moduleIndex:=m,
                                baseLenMm:=wAntaReale,
                                angolo1:=taglioLeft, angolo2:=taglioRight,
                                coloreInternoId:=modello.ColoreInternoId,
                                coloreEsternoId:=modello.ColoreEsternoId,
                                pellicolaLati:=pellicola,
                                modello:=modello)

                            ' LEFT (verticale): A1=TaglioTop, A2=TaglioBottom
                            InsertBarraAnta(cmdIns, cn, tr,
                                userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                PARTE_ANTA, lato:=3, orientamento:=1,
                                profiloId:=profiloAntaId,
                                descrizione:=$"Anta LEFT (Cell={i} Mod={m})",
                                cellIndex:=i, moduleIndex:=m,
                                baseLenMm:=hAntaReale,
                                angolo1:=taglioTop, angolo2:=taglioBottom,
                                coloreInternoId:=modello.ColoreInternoId,
                                coloreEsternoId:=modello.ColoreEsternoId,
                                pellicolaLati:=pellicola,
                                modello:=modello)

                            ' RIGHT (verticale): A1=TaglioTop, A2=TaglioBottom
                            InsertBarraAnta(cmdIns, cn, tr,
                                userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                PARTE_ANTA, lato:=1, orientamento:=1,
                                profiloId:=profiloAntaId,
                                descrizione:=$"Anta RIGHT (Cell={i} Mod={m})",
                                cellIndex:=i, moduleIndex:=m,
                                baseLenMm:=hAntaReale,
                                angolo1:=taglioTop, angolo2:=taglioBottom,
                                coloreInternoId:=modello.ColoreInternoId,
                                coloreEsternoId:=modello.ColoreEsternoId,
                                pellicolaLati:=pellicola,
                                modello:=modello)

                            '============================================
                            ' ScambioBattuta (se abilitato)
                            '============================================
                            If modV2.Profiles IsNot Nothing AndAlso
                               modV2.Profiles.ScambioBattuta IsNot Nothing AndAlso
                               modV2.Profiles.ScambioBattuta.Enabled AndAlso
                               modV2.Profiles.ScambioBattuta.ProfiloId > 0 Then

                                Dim pidScambio As Integer = modV2.Profiles.ScambioBattuta.ProfiloId
                                Dim lenScambio As Integer = hAntaReale

                                InsertBarraAnta(cmdIns, cn, tr,
                                    userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                    PARTE_ANTA, lato:=4, orientamento:=1,
                                    profiloId:=pidScambio,
                                    descrizione:=$"ScambioBattuta (Cell={i} Mod={m})",
                                    cellIndex:=i, moduleIndex:=m,
                                    baseLenMm:=lenScambio,
                                    angolo1:=90, angolo2:=90,
                                    coloreInternoId:=modello.ColoreInternoId,
                                    coloreEsternoId:=modello.ColoreEsternoId,
                                    pellicolaLati:=pellicola,
                                    modello:=modello)
                            End If

                        Next ' moduli
                    Next ' celle

                End Using ' cmdIns

                tr.Commit()

            End Using ' tr
        End Using ' cn

    End Sub

    '=========================================================
    ' InsertBarraAnta - inserisce 1 profilo anta + figli DB
    '=========================================================
    Private Sub InsertBarraAnta(cmdIns As SQLiteCommand,
                                cn As SQLiteConnection,
                                tr As SQLiteTransaction,
                                userId As String,
                                elementoGuid As String,
                                origine As String,
                                offerItemId As Integer?,
                                vista As Integer,
                                parte As Integer,
                                lato As Integer,
                                orientamento As Integer,
                                profiloId As Integer,
                                descrizione As String,
                                cellIndex As Integer,
                                moduleIndex As Integer,
                                baseLenMm As Integer,
                                angolo1 As Integer,
                                angolo2 As Integer,
                                coloreInternoId As Integer,
                                coloreEsternoId As Integer,
                                pellicolaLati As Integer,
                                modello As ModelloElemento)

        If cmdIns Is Nothing OrElse modello Is Nothing Then Exit Sub
        If profiloId <= 0 Then Exit Sub
        If baseLenMm <= 0 Then Exit Sub

        '====================================================
        ' Lunghezza finale = base + extra taglio A1 + extra A2
        '====================================================
        Dim extra1 As Integer = GetExtraTaglioMM(profiloId, orientamento, angolo1, cn, tr)
        Dim extra2 As Integer = GetExtraTaglioMM(profiloId, orientamento, angolo2, cn, tr)
        Dim lenFinal As Integer = Math.Max(1, baseLenMm + extra1 + extra2)

        '====================================================
        ' Prezzo / costo
        '====================================================
        Dim fornitoreId As Integer = 0
        Dim prezzoMl As Double = GetPrezzoMLProfilo_DaProfiloTecnico(profiloId, pellicolaLati, fornitoreId, cn, tr)

        Dim qta As Integer = 1
        Dim metri As Double = Math.Round((CDbl(lenFinal) / 1000.0R) * CDbl(qta), 6, MidpointRounding.AwayFromZero)
        Dim costoTot As Double = Math.Round(prezzoMl * metri, 2, MidpointRounding.AwayFromZero)
        prezzoMl = Math.Round(prezzoMl, 4, MidpointRounding.AwayFromZero)

        '====================================================
        ' Codice articolo
        '====================================================
        Dim codiceArticolo As String =
            BuildCodiceArticolo_DB(
                profiloTecnicoId:=profiloId,
                marcaId:=modello.MarchioProfiloId,
                serieId:=modello.SistemaId,
                coloreInternoId:=coloreInternoId,
                coloreEsternoId:=coloreEsternoId,
                guarnizioneCode:="X",
                cn:=cn,
                tr:=tr)

        '====================================================
        ' INSERT PADRE
        '====================================================
        cmdIns.Parameters("@u").Value = userId
        cmdIns.Parameters("@eg").Value = elementoGuid
        cmdIns.Parameters("@cod").Value = If(codiceArticolo, "")
        cmdIns.Parameters("@or").Value = origine

        If offerItemId.HasValue Then
            cmdIns.Parameters("@oi").Value = offerItemId.Value
        Else
            cmdIns.Parameters("@oi").Value = DBNull.Value
        End If

        cmdIns.Parameters("@v").Value = vista
        cmdIns.Parameters("@parte").Value = parte
        cmdIns.Parameters("@lato").Value = lato
        cmdIns.Parameters("@ori").Value = orientamento
        cmdIns.Parameters("@pid").Value = profiloId
        cmdIns.Parameters("@des").Value = If(descrizione, "")
        cmdIns.Parameters("@len").Value = lenFinal
        cmdIns.Parameters("@qta").Value = qta
        cmdIns.Parameters("@a1").Value = angolo1
        cmdIns.Parameters("@a2").Value = angolo2
        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

        If fornitoreId > 0 Then
            cmdIns.Parameters("@fid").Value = fornitoreId
        Else
            cmdIns.Parameters("@fid").Value = DBNull.Value
        End If

        cmdIns.Parameters("@pml").Value = prezzoMl
        cmdIns.Parameters("@m").Value = metri
        cmdIns.Parameters("@ct").Value = costoTot
        cmdIns.Parameters("@parentId").Value = DBNull.Value
        cmdIns.Parameters("@divId").Value = moduleIndex
        cmdIns.Parameters("@cellIdx").Value = cellIndex
        cmdIns.Parameters("@zeta").Value = 0
        cmdIns.Parameters("@note").Value = $"ANTA base={baseLenMm} ext=({extra1},{extra2})"

        cmdIns.ExecuteNonQuery()

        Dim parentId As Long = 0
        Using cmdLast As New SQLiteCommand("SELECT last_insert_rowid();", cn, tr)
            Dim obj = cmdLast.ExecuteScalar()
            If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                Long.TryParse(obj.ToString(), parentId)
            End If
        End Using

        If parentId <= 0 Then Exit Sub

        '====================================================
        ' FIGLI (rinforzi / composizioni) da DB
        '====================================================
        InsertFigliAnta(cmdIns, cn, tr,
            userId, elementoGuid, origine, offerItemId, vista,
            parte, lato, orientamento,
            profiloId, parentId, baseLenMm,
            angolo1, angolo2,
            coloreInternoId, coloreEsternoId, pellicolaLati, modello)

    End Sub

    '=========================================================
    ' InsertFigliAnta - inserisce righe FIGLIO da ProfiliTecnici_ComposizioneTaglio
    '   ang1Padre / ang2Padre = angoli del profilo padre (es. 45/45 per anta)
    '=========================================================
    Private Sub InsertFigliAnta(cmdIns As SQLiteCommand,
                                cn As SQLiteConnection,
                                tr As SQLiteTransaction,
                                userId As String,
                                elementoGuid As String,
                                origine As String,
                                offerItemId As Integer?,
                                vista As Integer,
                                parte As Integer,
                                lato As Integer,
                                orientamento As Integer,
                                profiloTecnicoId As Integer,
                                parentId As Long,
                                baseLenNoExtraMm As Integer,
                                ang1Padre As Integer,
                                ang2Padre As Integer,
                                coloreInternoId As Integer,
                                coloreEsternoId As Integer,
                                pellicolaLati As Integer,
                                modello As ModelloElemento)

        If cmdIns Is Nothing OrElse parentId <= 0 Then Exit Sub
        If profiloTecnicoId <= 0 Then Exit Sub

        Try
            Using cmdFigli As New SQLiteCommand("
SELECT id AS taglio_id, codice, descrizione, COALESCE(quantita, 1) AS qta
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @ptid
  AND rif = 'FIGLIO'
  AND is_active = 1
ORDER BY ordine ASC;", cn, tr)

                cmdFigli.Parameters.AddWithValue("@ptid", profiloTecnicoId)

                Using rd = cmdFigli.ExecuteReader()
                    While rd.Read()

                        Dim taglioIdFiglio As Integer = 0
                        If Not IsDBNull(rd("taglio_id")) Then Integer.TryParse(rd("taglio_id").ToString(), taglioIdFiglio)
                        If taglioIdFiglio <= 0 Then Continue While

                        Dim cod As String = If(IsDBNull(rd("codice")), "", rd("codice").ToString().Trim())
                        If String.IsNullOrWhiteSpace(cod) Then Continue While

                        Dim des As String = If(IsDBNull(rd("descrizione")), "FIGLIO", rd("descrizione").ToString().Trim())

                        Dim qFiglio As Integer = 1
                        If Not IsDBNull(rd("qta")) Then Integer.TryParse(rd("qta").ToString(), qFiglio)
                        qFiglio = Math.Max(1, qFiglio)

                        '--------------------------------------------
                        ' Angoli figlio: regola da DB + angoli padre
                        '--------------------------------------------
                        Dim regola As Integer = GetRegolaAngoli_ByTaglioId(taglioIdFiglio, orientamento, cn, tr)
                        Dim a1F As Integer = ApplyRegolaAngolo(ang1Padre, regola)
                        Dim a2F As Integer = ApplyRegolaAngolo(ang2Padre, regola)

                        '--------------------------------------------
                        ' Lunghezza figlio = base + extra (con angoli figlio)
                        '--------------------------------------------
                        Dim extraF1 As Integer = GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orientamento, a1F, cn, tr)
                        Dim extraF2 As Integer = GetExtraTaglioMM_ByTaglioId(taglioIdFiglio, orientamento, a2F, cn, tr)

                        Dim lenFiglio As Integer = Math.Max(0, baseLenNoExtraMm + extraF1 + extraF2)
                        If lenFiglio <= 0 Then Continue While

                        Dim fornFiglio As Integer = 0
                        Dim prezzoBaseML As Double = GetPrezzoBaseML_ByTaglioId(taglioIdFiglio, fornFiglio, cn, tr)

                        Dim metriFiglio As Double = Math.Round((CDbl(lenFiglio) / 1000.0R) * CDbl(qFiglio), 6, MidpointRounding.AwayFromZero)
                        Dim costoTotFiglio As Double = Math.Round(prezzoBaseML * metriFiglio, 2, MidpointRounding.AwayFromZero)
                        prezzoBaseML = Math.Round(prezzoBaseML, 4, MidpointRounding.AwayFromZero)

                        cmdIns.Parameters("@u").Value = userId
                        cmdIns.Parameters("@eg").Value = elementoGuid
                        cmdIns.Parameters("@cod").Value = cod
                        cmdIns.Parameters("@or").Value = origine

                        If offerItemId.HasValue Then
                            cmdIns.Parameters("@oi").Value = offerItemId.Value
                        Else
                            cmdIns.Parameters("@oi").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@v").Value = vista
                        cmdIns.Parameters("@parte").Value = parte
                        cmdIns.Parameters("@lato").Value = lato
                        cmdIns.Parameters("@ori").Value = orientamento
                        cmdIns.Parameters("@pid").Value = Math.Max(0, profiloTecnicoId)
                        cmdIns.Parameters("@des").Value = des
                        cmdIns.Parameters("@len").Value = lenFiglio
                        cmdIns.Parameters("@qta").Value = qFiglio
                        cmdIns.Parameters("@a1").Value = a1F
                        cmdIns.Parameters("@a2").Value = a2F
                        cmdIns.Parameters("@ci").Value = Math.Max(0, coloreInternoId)
                        cmdIns.Parameters("@ce").Value = Math.Max(0, coloreEsternoId)
                        cmdIns.Parameters("@pel").Value = Math.Max(0, pellicolaLati)

                        If fornFiglio > 0 Then
                            cmdIns.Parameters("@fid").Value = fornFiglio
                        Else
                            cmdIns.Parameters("@fid").Value = DBNull.Value
                        End If

                        cmdIns.Parameters("@pml").Value = prezzoBaseML
                        cmdIns.Parameters("@m").Value = metriFiglio
                        cmdIns.Parameters("@ct").Value = costoTotFiglio
                        cmdIns.Parameters("@parentId").Value = parentId
                        cmdIns.Parameters("@divId").Value = -1
                        cmdIns.Parameters("@cellIdx").Value = -1
                        cmdIns.Parameters("@zeta").Value = 0
                        cmdIns.Parameters("@note").Value = "FIGLIO ANTA"

                        cmdIns.ExecuteNonQuery()

                    End While
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("[FIGLI ANTA ERROR] " & ex.Message)
        End Try

    End Sub

#End Region

#Region "========================= MIGRAZIONE HELPER ========================="

    '---------------------------------------------------------
    ' Helper MIGRAZIONE: aggiunge colonna se manca
    '---------------------------------------------------------
    Private Sub EnsureColumnExists(cn As SQLiteConnection, tableName As String, colName As String, colDef As String)
        If cn Is Nothing Then Exit Sub
        If String.IsNullOrWhiteSpace(tableName) Then Exit Sub
        If String.IsNullOrWhiteSpace(colName) Then Exit Sub
        If String.IsNullOrWhiteSpace(colDef) Then Exit Sub

        Try
            Dim exists As Boolean = False

            Using cmd As New SQLiteCommand($"PRAGMA table_info({tableName});", cn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim name As String = ""
                        If Not IsDBNull(rd("name")) Then name = rd("name").ToString()
                        If String.Equals(name, colName, StringComparison.OrdinalIgnoreCase) Then
                            exists = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If exists Then Exit Sub

            If exists Then
                Debug.WriteLine($"[DB] Colonna già presente: {tableName}.{colName}")
                Exit Sub
            End If

            Using cmdAlter As New SQLiteCommand($"ALTER TABLE {tableName} ADD COLUMN {colName} {colDef};", cn)
                cmdAlter.ExecuteNonQuery()
            End Using

            Debug.WriteLine($"[DB] Colonna aggiunta: {tableName}.{colName}")

        Catch
            ' non bloccare l'app per errori migrazione
        End Try
    End Sub


    Private Function GetPrezzoBaseML_ByTaglioId(taglioId As Integer,
                                            ByRef fornitoreId As Integer,
                                            cn As SQLiteConnection,
                                            tr As SQLiteTransaction) As Double

        fornitoreId = 0
        If taglioId <= 0 OrElse cn Is Nothing Then Return 0.0R

        Try
            ' 1) profilo_base_id del FIGLIO
            Dim profiloBaseId As Integer = 0

            Using cmd As New SQLiteCommand("
SELECT profilo_base_id
FROM ProfiliTecnici_ComposizioneTaglio
WHERE id = @tid
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@tid", taglioId)

                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse obj Is DBNull.Value Then Return 0.0R
                If Not Integer.TryParse(obj.ToString(), profiloBaseId) Then Return 0.0R
                If profiloBaseId <= 0 Then Return 0.0R
            End Using

            ' 2) prezzo_base dal fornitore riferimento
            Using cmd As New SQLiteCommand("
SELECT fornitore_id, prezzo_base
FROM ProfiliBase_Fornitori
WHERE profilo_id = @pbid
  AND is_riferimento = 1
  AND is_active = 1
LIMIT 1;", cn, tr)

                cmd.Parameters.AddWithValue("@pbid", profiloBaseId)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return 0.0R

                    If Not IsDBNull(rd("fornitore_id")) Then
                        fornitoreId = CInt(rd("fornitore_id"))
                    End If

                    If IsDBNull(rd("prezzo_base")) Then Return 0.0R

                    Dim p As Double = Convert.ToDouble(rd("prezzo_base"))
                    If p < 0 Then p = 0
                    Return p
                End Using
            End Using

        Catch
            fornitoreId = 0
            Return 0.0R
        End Try

    End Function
#End Region

#Region "========================= FERMAVETRO ========================="

    '=========================================================
    ' Fermavetri: salvati in ElementiInLavorazioneBarre con Parte=5
    '=========================================================
    Public Const PARTE_FERMAVETRO As Integer = 5

    Public Sub EnsureSchema_Fermavetro()
        ' I fermavetri usano ElementiInLavorazioneBarre (già creata da EnsureSchema_Barre)
        ' Nessuna tabella aggiuntiva necessaria.
    End Sub

    Public Sub ClearFermavetroForUser(userId As String)
        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        Using cn As New SQLiteConnection(_connStr)
            cn.Open()
            Using cmd As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u AND Parte = @p;", cn)
                cmd.Parameters.AddWithValue("@u", userId)
                cmd.Parameters.AddWithValue("@p", PARTE_FERMAVETRO)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    '=========================================================
    ' RebuildFermavetro
    ' Rigenera i fermavetri in ElementiInLavorazioneBarre (Parte=5).
    '
    ' Lato:  0=Top, 1=Right, 2=Bottom, 3=Left (stesso schema barre)
    ' CodiceArticolo: codice_tecnico ProfiliBase + ColoreId + pellicola "2" (solo interno)
    '=========================================================
    Public Sub RebuildFermavetro(userId As String,
                                 elementoGuid As String,
                                 origine As String,
                                 offerItemId As Integer?,
                                 vista As Integer,
                                 ctx As FrameGeometryContext,
                                 modello As ModelloElemento)

        If String.IsNullOrWhiteSpace(userId) Then Exit Sub
        If String.IsNullOrWhiteSpace(elementoGuid) Then Exit Sub
        If ctx Is Nothing OrElse modello Is Nothing Then Exit Sub

        Dim listaCelle = ctx.CelleInterno
        If listaCelle Is Nothing OrElse listaCelle.Count = 0 Then Exit Sub

        Dim cellsJson As String = If(modello.CellsJson, "")
        Dim origineSafe As String = If(String.IsNullOrWhiteSpace(origine), "CATALOGO", origine.Trim())

        Dim vistaSafe As Integer = vista
        If vistaSafe <> CInt(TipoVista.Interna) AndAlso vistaSafe <> CInt(TipoVista.Esterna) Then
            vistaSafe = CInt(TipoVista.Interna)
        End If

        Const PELLICOLA_SOLO_INTERNO As Integer = 2

        Using cn As New SQLiteConnection(_connStr)
            cn.Open()
            Using tr = cn.BeginTransaction()

                ' DELETE Parte=5 per questo elemento/vista
                Using cmdDel As New SQLiteCommand("
DELETE FROM ElementiInLavorazioneBarre
WHERE UserId = @u AND ElementoGuid = @eg AND Vista = @v AND Parte = @p;", cn, tr)
                    cmdDel.Parameters.AddWithValue("@u", userId)
                    cmdDel.Parameters.AddWithValue("@eg", elementoGuid)
                    cmdDel.Parameters.AddWithValue("@v", vistaSafe)
                    cmdDel.Parameters.AddWithValue("@p", PARTE_FERMAVETRO)
                    cmdDel.ExecuteNonQuery()
                End Using

                Using cmdIns As New SQLiteCommand("
INSERT INTO ElementiInLavorazioneBarre
(UserId, ElementoGuid, CodiceArticolo, Origine, OfferItemId, Vista,
 Parte, Lato, Orientamento, ProfiloId, Descrizione,
 LunghezzaMM, Quantita, Angolo1, Angolo2,
 ColoreInternoId, ColoreEsternoId, PellicolaLati,
 FornitoreId, PrezzoML, Metri, CostoTot,
 ParentBarraId, DivNodeId, CellIndex, ZetaRefilataMM, Note, UpdatedUtc)
VALUES
(@u, @eg, @cod, @or, @oi, @v,
 @parte, @lato, @ori, @pid, @des,
 @len, 1, @a1, @a2,
 @ci, @ce, @pel,
 @fid, @pml, @mt, @ctot,
 NULL, -1, @cellIdx, 0, NULL, strftime('%Y-%m-%dT%H:%M:%fZ','now'));", cn, tr)

                    cmdIns.Parameters.Add("@u", DbType.String)
                    cmdIns.Parameters.Add("@eg", DbType.String)
                    cmdIns.Parameters.Add("@cod", DbType.String)
                    cmdIns.Parameters.Add("@or", DbType.String)
                    cmdIns.Parameters.Add("@oi", DbType.Int32)
                    cmdIns.Parameters.Add("@v", DbType.Int32)
                    cmdIns.Parameters.Add("@parte", DbType.Int32)
                    cmdIns.Parameters.Add("@lato", DbType.Int32)
                    cmdIns.Parameters.Add("@ori", DbType.Int32)
                    cmdIns.Parameters.Add("@pid", DbType.Int32)
                    cmdIns.Parameters.Add("@des", DbType.String)
                    cmdIns.Parameters.Add("@len", DbType.Int32)
                    cmdIns.Parameters.Add("@a1", DbType.Int32)
                    cmdIns.Parameters.Add("@a2", DbType.Int32)
                    cmdIns.Parameters.Add("@ci", DbType.Int32)
                    cmdIns.Parameters.Add("@ce", DbType.Int32)
                    cmdIns.Parameters.Add("@pel", DbType.Int32)
                    cmdIns.Parameters.Add("@fid", DbType.Int32)
                    cmdIns.Parameters.Add("@pml", DbType.Double)
                    cmdIns.Parameters.Add("@mt", DbType.Double)
                    cmdIns.Parameters.Add("@ctot", DbType.Double)
                    cmdIns.Parameters.Add("@cellIdx", DbType.Int32)

                    For i As Integer = 0 To listaCelle.Count - 1
                        Dim c = listaCelle(i)
                        If c Is Nothing Then Continue For
                        If c.Rect.Width <= 0 OrElse c.Rect.Height <= 0 Then Continue For

                        Dim itV2 As TS_SOFTWARE.CellsJsonV2.CellItem =
                            TS_SOFTWARE.CellsJsonV2.JsonCellsContentV2.GetCell(cellsJson, i)
                        If itV2 Is Nothing Then Continue For
                        If Not itV2.Enabled Then Continue For
                        If itV2.Schema Is Nothing Then Continue For
                        If itV2.Schema.Modules Is Nothing OrElse itV2.Schema.Modules.Count = 0 Then Continue For

                        Dim wCellMm As Integer = CInt(Math.Round(c.Rect.Width))
                        Dim hCellMm As Integer = CInt(Math.Round(c.Rect.Height))

                        For m As Integer = 0 To itV2.Schema.Modules.Count - 1
                            Dim modV2 As TS_SOFTWARE.CellsJsonV2.CellModule = itV2.Schema.Modules(m)
                            If modV2 Is Nothing Then Continue For
                            If Not modV2.Enabled Then Continue For

                            Dim ratio As Double = 1.0R
                            If modV2.Split IsNot Nothing AndAlso modV2.Split.Ratio > 0 Then
                                ratio = modV2.Split.Ratio
                            End If

                            Dim wModuloMm As Integer = wCellMm
                            Dim hModuloMm As Integer = hCellMm
                            If itV2.Schema.Modules.Count > 1 Then
                                wModuloMm = CInt(Math.Round(wCellMm * ratio))
                            End If
                            If wModuloMm <= 0 Then wModuloMm = wCellMm

                            '====================================================
                            ' CASO A: modulo FISSO con vetro e fermavetro
                            '====================================================
                            If modV2.Role <> CInt(TS_SOFTWARE.CellsJsonV2.ModuleRoleV2.ANTA) Then
                                If modV2.Fill IsNot Nothing AndAlso
                                   modV2.Fill.Kind = CInt(TS_SOFTWARE.CellsJsonV2.FillKindV2.VETRO) AndAlso
                                   modV2.Fill.VetroId > 0 AndAlso
                                   modV2.Fill.FermavetroId > 0 Then

                                    Dim fvId As Integer = modV2.Fill.FermavetroId
                                    Dim offsetMm As Integer = GetOffsetVetroMm(modello.LeftProfiloId)
                                    Dim wVetroMm As Integer = Math.Max(1, wModuloMm - 2 * offsetMm)
                                    Dim hVetroMm As Integer = Math.Max(1, hModuloMm - 2 * offsetMm)
                                    Dim taglio As Integer = 45

                                    InsertFermavetro4Lati(cmdIns, cn, tr,
                                        userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                        i, fvId, wVetroMm, hVetroMm, taglio,
                                        modello.ColoreInternoId, modello.ColoreEsternoId,
                                        PELLICOLA_SOLO_INTERNO)
                                End If

                            Else
                                '====================================================
                                ' CASO B: modulo ANTA - legge fermavetro da InnerCells
                                '====================================================
                                Dim fvIdAnta As Integer = 0

                                If modV2.Profiles IsNot Nothing AndAlso
                                   modV2.Profiles.Fermavetro IsNot Nothing AndAlso
                                   modV2.Profiles.Fermavetro.ProfiloId > 0 Then
                                    fvIdAnta = modV2.Profiles.Fermavetro.ProfiloId
                                End If

                                If fvIdAnta <= 0 AndAlso modV2.InnerCells IsNot Nothing Then
                                    For Each ic In modV2.InnerCells
                                        If ic IsNot Nothing AndAlso ic.Fill IsNot Nothing AndAlso
                                           ic.Fill.FermavetroId > 0 Then
                                            fvIdAnta = ic.Fill.FermavetroId
                                            Exit For
                                        End If
                                    Next
                                End If

                                If fvIdAnta > 0 Then
                                    Dim profiloAntaId As Integer = modello.AntaProfiloId
                                    If modV2.Profiles IsNot Nothing AndAlso
                                       modV2.Profiles.Anta IsNot Nothing AndAlso
                                       modV2.Profiles.Anta.ProfiloId > 0 Then
                                        profiloAntaId = modV2.Profiles.Anta.ProfiloId
                                    End If

                                    Dim spInt As Integer = 40
                                    Dim sormontoI As Integer = 0
                                    Dim rientroJ As Integer = 0
                                    If profiloAntaId > 0 Then
                                        Try
                                            Dim repo As New ProfiliRepository(_connStr)
                                            Dim mis = repo.GetMisure(profiloAntaId)
                                            If mis IsNot Nothing Then
                                                If mis.SpessoreInternoMM > 0 Then spInt = mis.SpessoreInternoMM
                                                If mis.I > 0 Then sormontoI = mis.I
                                                If mis.J > 0 Then rientroJ = mis.J
                                            End If
                                        Catch
                                        End Try
                                    End If

                                    Dim telaioL As Boolean = (modello.LeftProfiloId > 0)
                                    Dim telaioR As Boolean = (modello.RightProfiloId > 0)
                                    Dim telaioT As Boolean = (modello.TopProfiloId > 0)
                                    Dim telaioB As Boolean = (modello.BottomProfiloId > 0)
                                    If itV2.Schema.Modules.Count = 2 Then
                                        If m = 0 Then telaioR = False
                                        If m = 1 Then telaioL = False
                                    End If

                                    Dim extL As Integer = If(telaioL, sormontoI, -rientroJ)
                                    Dim extR As Integer = If(telaioR, sormontoI, -rientroJ)
                                    Dim extT As Integer = If(telaioT, sormontoI, -rientroJ)
                                    Dim extB As Integer = If(telaioB, sormontoI, -rientroJ)

                                    Dim wAntaReale As Integer = Math.Max(1, wModuloMm + extL + extR)
                                    Dim hAntaReale As Integer = Math.Max(1, hModuloMm + extT + extB)
                                    Dim wInnerLight As Integer = Math.Max(1, wAntaReale - 2 * spInt)
                                    Dim hInnerLight As Integer = Math.Max(1, hAntaReale - 2 * spInt)

                                    InsertFermavetro4Lati(cmdIns, cn, tr,
                                        userId, elementoGuid, origineSafe, offerItemId, vistaSafe,
                                        i, fvIdAnta, wInnerLight, hInnerLight, taglio:=45,
                                        modello.ColoreInternoId, modello.ColoreEsternoId,
                                        PELLICOLA_SOLO_INTERNO)
                                End If
                            End If

                        Next ' moduli
                    Next ' celle

                End Using ' cmdIns
                tr.Commit()
            End Using
        End Using
    End Sub

    Private Sub InsertFermavetro4Lati(cmdIns As SQLiteCommand,
                                      cn As SQLiteConnection,
                                      tr As SQLiteTransaction,
                                      userId As String,
                                      elementoGuid As String,
                                      origine As String,
                                      offerItemId As Integer?,
                                      vista As Integer,
                                      cellIndex As Integer,
                                      fermavetroId As Integer,
                                      wVetroMm As Integer,
                                      hVetroMm As Integer,
                                      taglio As Integer,
                                      coloreInternoId As Integer,
                                      coloreEsternoId As Integer,
                                      pellicolaLati As Integer)

        If fermavetroId <= 0 Then Exit Sub

        Dim codice As String =
            BuildCodiceFermavetro_DB(
                fermavetroId:=fermavetroId,
                coloreInternoId:=coloreInternoId,
                cn:=cn,
                tr:=tr)

        '====================================================
        ' REGOLA PELLICOLA FERMAVETRO:
        ' apertura verso interno → solo colore interno conta
        ' passiamo coloreEsternoId=0 per ignorare esterno
        '====================================================
        Dim pelFermavetro As Integer = CalcPellicolaLati_DB(coloreInternoId, 0, cn, tr)

        '====================================================
        ' PREZZO €/ml basato sulla pellicola solo interno
        '====================================================
        Dim fornitoreId As Integer = 0
        Dim prezzoMl As Double = GetPrezzoMLProfilo_DaProfiloTecnico(fermavetroId, pelFermavetro, fornitoreId, cn, tr)
        prezzoMl = Math.Round(prezzoMl, 4, MidpointRounding.AwayFromZero)

        ' Lato 0=Top (orizzontale), 1=Right (verticale), 2=Bottom (orizzontale), 3=Left (verticale)
        InsertFermavetroRiga(cmdIns, userId, elementoGuid, origine, offerItemId, vista,
            cellIndex, lato:=0, orientamento:=2, profiloId:=fermavetroId,
            codice:=codice, lunghezzaMm:=wVetroMm, angolo1:=taglio, angolo2:=taglio,
            ci:=coloreInternoId, ce:=0, pel:=pelFermavetro,
            prezzoMl:=prezzoMl, fornitoreId:=fornitoreId, descSuffix:="TOP")

        InsertFermavetroRiga(cmdIns, userId, elementoGuid, origine, offerItemId, vista,
            cellIndex, lato:=1, orientamento:=1, profiloId:=fermavetroId,
            codice:=codice, lunghezzaMm:=hVetroMm, angolo1:=taglio, angolo2:=taglio,
            ci:=coloreInternoId, ce:=0, pel:=pelFermavetro,
            prezzoMl:=prezzoMl, fornitoreId:=fornitoreId, descSuffix:="RIGHT")

        InsertFermavetroRiga(cmdIns, userId, elementoGuid, origine, offerItemId, vista,
            cellIndex, lato:=2, orientamento:=2, profiloId:=fermavetroId,
            codice:=codice, lunghezzaMm:=wVetroMm, angolo1:=taglio, angolo2:=taglio,
            ci:=coloreInternoId, ce:=0, pel:=pelFermavetro,
            prezzoMl:=prezzoMl, fornitoreId:=fornitoreId, descSuffix:="BOTTOM")

        InsertFermavetroRiga(cmdIns, userId, elementoGuid, origine, offerItemId, vista,
            cellIndex, lato:=3, orientamento:=1, profiloId:=fermavetroId,
            codice:=codice, lunghezzaMm:=hVetroMm, angolo1:=taglio, angolo2:=taglio,
            ci:=coloreInternoId, ce:=0, pel:=pelFermavetro,
            prezzoMl:=prezzoMl, fornitoreId:=fornitoreId, descSuffix:="LEFT")
    End Sub

    Private Sub InsertFermavetroRiga(cmdIns As SQLiteCommand,
                                     userId As String,
                                     elementoGuid As String,
                                     origine As String,
                                     offerItemId As Integer?,
                                     vista As Integer,
                                     cellIndex As Integer,
                                     lato As Integer,
                                     orientamento As Integer,
                                     profiloId As Integer,
                                     codice As String,
                                     lunghezzaMm As Integer,
                                     angolo1 As Integer,
                                     angolo2 As Integer,
                                     ci As Integer,
                                     ce As Integer,
                                     pel As Integer,
                                     prezzoMl As Double,
                                     fornitoreId As Integer,
                                     descSuffix As String)

        Dim lenSafe As Integer = Math.Max(1, lunghezzaMm)
        Dim metri As Double = Math.Round(CDbl(lenSafe) / 1000.0R, 6, MidpointRounding.AwayFromZero)
        Dim costoTot As Double = Math.Round(prezzoMl * metri, 2, MidpointRounding.AwayFromZero)

        cmdIns.Parameters("@u").Value = userId
        cmdIns.Parameters("@eg").Value = elementoGuid
        cmdIns.Parameters("@cod").Value = If(codice, "")
        cmdIns.Parameters("@or").Value = origine
        If offerItemId.HasValue Then
            cmdIns.Parameters("@oi").Value = offerItemId.Value
        Else
            cmdIns.Parameters("@oi").Value = DBNull.Value
        End If
        cmdIns.Parameters("@v").Value = vista
        cmdIns.Parameters("@parte").Value = PARTE_FERMAVETRO
        cmdIns.Parameters("@lato").Value = lato
        cmdIns.Parameters("@ori").Value = orientamento
        cmdIns.Parameters("@pid").Value = profiloId
        cmdIns.Parameters("@des").Value = $"Fermavetro {descSuffix} (Cell={cellIndex})"
        cmdIns.Parameters("@len").Value = lenSafe
        cmdIns.Parameters("@a1").Value = angolo1
        cmdIns.Parameters("@a2").Value = angolo2
        cmdIns.Parameters("@ci").Value = Math.Max(0, ci)
        cmdIns.Parameters("@ce").Value = 0
        cmdIns.Parameters("@pel").Value = Math.Max(0, pel)
        If fornitoreId > 0 Then
            cmdIns.Parameters("@fid").Value = fornitoreId
        Else
            cmdIns.Parameters("@fid").Value = DBNull.Value
        End If
        cmdIns.Parameters("@pml").Value = prezzoMl
        cmdIns.Parameters("@mt").Value = metri
        cmdIns.Parameters("@ctot").Value = costoTot
        cmdIns.Parameters("@cellIdx").Value = cellIndex
        cmdIns.ExecuteNonQuery()
    End Sub


    '=========================================================
    ' BuildCodiceFermavetro_DB
    '
    ' REGOLA:
    ' - Se codice_tecnico è vuoto  → usa codice_commerciale direttamente (nessuna sostituzione)
    ' - Se codice_tecnico presente → applica SOLO {PEL_RULE}:
    '     PellicolaLati = 1 (solo interno) → regola "3" + cod4 interno
    '     PellicolaLati = 3 (bicolore)     → niente (fermavetri non pellicola esterno per ora)
    '   Tutti gli altri placeholder ({MARCA} {SERIE} {NUCLEO} {GUARN} {CODTEC} {PEL_EST} {PEL_INT})
    '   vengono rimossi (sostituiti con "")
    '=========================================================
    Private Function BuildCodiceFermavetro_DB(fermavetroId As Integer,
                                              coloreInternoId As Integer,
                                              cn As SQLiteConnection,
                                              tr As SQLiteTransaction) As String

        If fermavetroId <= 0 Then Return ""
        If cn Is Nothing Then Return ""

        Dim codTec As String = GetCodiceTecnicoDaProfiloTecnico(fermavetroId, cn, tr)

        If String.IsNullOrWhiteSpace(codTec) Then Return ""
        Return codTec
    End Function

#End Region

End Class