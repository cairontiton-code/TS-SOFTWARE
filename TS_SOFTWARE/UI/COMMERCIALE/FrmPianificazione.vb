Imports System.Collections.Generic
Imports System.Data.SQLite

Public Class FrmPianificazione

    ' =========================================================
    ' VARIABILI PRINCIPALI
    ' =========================================================

    ' Tiene il nome della classe selezionata (solo testo)
    Private _classeSelezionata As String = ""

    ' Tiene il nome della forma selezionata (solo testo)
    Private _formaSelezionata As String = ""

    ' ID “interno” della classe (1..8 dalla mappa)
    Private _classeIdSelezionata As Integer = 0

    ' ID “interno” della forma (1..N dalla mappa per quella classe)
    Private _formaIdSelezionata As Integer = 0

    ' ✅ UN SOLO NUMERO (ID_FormePredefinite LOGICO, senza DB)
    Private _idFormaPredefinita As Integer = 0

    ' ✅ Il form chiamante leggerà questo valore
    Public ReadOnly Property IdFormaPredefinitaScelta As Integer
        Get
            Return _idFormaPredefinita
        End Get
    End Property



    ' =========================================================
    ' LOAD
    ' =========================================================
    Private Sub FrmPianificazione_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AssicuraTabellaFormePredefinite()
        ' ✅ OK disabilitato finché non scelgo una forma
        btnOK.Enabled = False

        ' ✅ pulisco i contenitori
        flpClasse.Controls.Clear()
        flpForma.Controls.Clear()

        ' ✅ carico le classi
        CaricaClassi()

    End Sub

    Private Sub CaricaClassi()

        flpClasse.Controls.Clear()

        Dim dirImg As String = GetImgDirClasseForma()
        If Not IO.Directory.Exists(dirImg) Then Exit Sub

        ' Prendo SOLO i file classe: "1_*.png" , "2_*.png" ecc (NO "1.1_*.png")
        Dim files = IO.Directory.GetFiles(dirImg, "*_*.png")

        Dim lista As New List(Of String)()

        For Each f In files
            Dim nameOnly As String = IO.Path.GetFileNameWithoutExtension(f)

            ' classe = prima parte prima di "_"
            Dim partsUnd = nameOnly.Split("_"c)
            If partsUnd.Length < 2 Then Continue For

            ' scarto le forme tipo "1.1_..."
            If partsUnd(0).Contains("."c) Then Continue For

            ' deve essere un numero (classeId)
            Dim id As Integer = 0
            If Integer.TryParse(partsUnd(0), id) AndAlso id > 0 Then
                lista.Add(f)
            End If
        Next

        ' Ordino per classeId
        lista.Sort(Function(a, b)
                       Dim ida As Integer = Integer.Parse(IO.Path.GetFileNameWithoutExtension(a).Split("_"c)(0))
                       Dim idb As Integer = Integer.Parse(IO.Path.GetFileNameWithoutExtension(b).Split("_"c)(0))
                       Return ida.CompareTo(idb)
                   End Function)

        ' Creo i tile classe partendo dai FILE, non dai nomi
        For Each filePath In lista
            AggiungiTileClasseDaFile(filePath)
        Next

    End Sub
    '=========================================================
    ' TILE CLASSE (più piccola della FORMA)
    '=========================================================
    Private Const SEL_BAR_H As Integer = 25 ' ✅ striscia rossa uguale per tutti

    Private Sub AggiungiTileClasseDaFile(filePath As String)

        Dim nameOnly As String = IO.Path.GetFileNameWithoutExtension(filePath)
        Dim parts = nameOnly.Split("_"c)
        If parts.Length < 2 Then Exit Sub

        Dim classeId As Integer = Integer.Parse(parts(0))
        Dim testo As String = parts(1)

        ' ✅ CLASSE più piccola
        Dim pnl As New Panel With {
        .Width = 170,
        .Height = 190,
        .BackColor = Color.White,
        .BorderStyle = BorderStyle.FixedSingle,
        .Cursor = Cursors.Hand,
        .Tag = classeId,
        .Margin = New Padding(6)
    }

        Dim pic As New PictureBox With {
    .Dock = DockStyle.Top,
    .Height = 145,
    .SizeMode = PictureBoxSizeMode.Zoom,
    .BackColor = Color.White,
    .Margin = New Padding(0, 25, 0, 0), ' 🔽 prima era 14 → ora 25 (scende di più)
    .Image = LoadPngNoLock(filePath)
}

        Dim lbl As New Label With {
    .Text = testo,
    .Dock = DockStyle.Bottom,
    .TextAlign = ContentAlignment.MiddleCenter,
    .Height = 18 ' 🔽 prima 22 → ora più compatta
}

        ' ✅ striscia selezione (uguale anche per FORMA)
        Dim pnlSel As New Panel With {
        .Name = "pnlSel",
        .Dock = DockStyle.Bottom,
        .Height = SEL_BAR_H,
        .BackColor = Color.Transparent
    }

        AddHandler pnl.Click, AddressOf Classe_Click
        AddHandler pic.Click, AddressOf Classe_Click
        AddHandler lbl.Click, AddressOf Classe_Click

        pnl.Controls.Add(pic)
        pnl.Controls.Add(lbl)
        pnl.Controls.Add(pnlSel)

        flpClasse.Controls.Add(pnl)
    End Sub



    '=========================================================
    ' CLICK CLASSE (selezione solo striscia rossa)
    '=========================================================
    Private Sub Classe_Click(sender As Object, e As EventArgs)

        ' 1) reset selezione CLASSE
        For Each c As Control In flpClasse.Controls
            Dim p As Panel = TryCast(c, Panel)
            If p Is Nothing Then Continue For

            Dim sel As Control = p.Controls("pnlSel")
            If sel IsNot Nothing Then sel.BackColor = Color.Transparent
        Next

        ' 2) panel cliccato
        Dim pnl As Panel =
        If(TypeOf sender Is Panel,
           DirectCast(sender, Panel),
           TryCast(DirectCast(sender, Control).Parent, Panel))

        If pnl Is Nothing Then Exit Sub

        ' 3) evidenzio solo barra
        Dim selPnl As Control = pnl.Controls("pnlSel")
        If selPnl IsNot Nothing Then selPnl.BackColor = Color.LightCoral

        ' 4) leggo ID classe
        _classeIdSelezionata = 0
        If pnl.Tag IsNot Nothing Then Integer.TryParse(pnl.Tag.ToString(), _classeIdSelezionata)
        If _classeIdSelezionata <= 0 Then Exit Sub

        ' 5) reset forma + ok
        _classeSelezionata = ""
        _formaSelezionata = ""
        _formaIdSelezionata = 0
        _idFormaPredefinita = 0
        btnOK.Enabled = False

        ' 6) carico forme
        flpForma.Controls.Clear()
        CaricaForme()
    End Sub

    ' =========================================================
    ' CARICA FORME (solo da PNG: es. 1.1_Nome.png, 1.2_Nome.png)
    ' =========================================================
    Private Sub CaricaForme()

        flpForma.Controls.Clear()

        If _classeIdSelezionata <= 0 Then Exit Sub

        Dim dirImg As String = GetImgDirClasseForma()
        If Not IO.Directory.Exists(dirImg) Then Exit Sub

        ' prende solo i file forma della classe selezionata: "1.1_*.png"
        Dim files = IO.Directory.GetFiles(dirImg, $"{_classeIdSelezionata}.*_*.png")

        Dim lista As New List(Of String)()

        For Each f In files
            Dim nameOnly As String = IO.Path.GetFileNameWithoutExtension(f)

            ' esempio: "1.2_ANTA_DK"
            Dim partsUnd = nameOnly.Split("_"c)
            If partsUnd.Length < 2 Then Continue For

            Dim cod As String = partsUnd(0) ' "1.2"
            If Not cod.Contains("."c) Then Continue For

            Dim partsDot = cod.Split("."c)
            If partsDot.Length <> 2 Then Continue For

            Dim classId As Integer = 0
            Dim formaId As Integer = 0
            If Not Integer.TryParse(partsDot(0), classId) Then Continue For
            If Not Integer.TryParse(partsDot(1), formaId) Then Continue For

            If classId <> _classeIdSelezionata Then Continue For

            lista.Add(f)
        Next

        ' ordino per formaId (1,2,3...)
        lista.Sort(Function(a, b)
                       Dim ca = IO.Path.GetFileNameWithoutExtension(a).Split("_"c)(0) ' "1.2"
                       Dim cb = IO.Path.GetFileNameWithoutExtension(b).Split("_"c)(0)
                       Dim fa As Integer = Integer.Parse(ca.Split("."c)(1))
                       Dim fb As Integer = Integer.Parse(cb.Split("."c)(1))
                       Return fa.CompareTo(fb)
                   End Function)

        ' creo i tile forma partendo dai file
        For Each filePath In lista
            AggiungiTileFormaDaFile(filePath)
        Next

    End Sub
    '=========================================================
    ' TILE FORMA (più grande della CLASSE)
    '=========================================================
    Private Sub AggiungiTileFormaDaFile(filePath As String)

        Dim nameOnly As String = IO.Path.GetFileNameWithoutExtension(filePath)
        Dim partsUnd = nameOnly.Split("_"c)
        If partsUnd.Length < 2 Then Exit Sub

        Dim cod As String = partsUnd(0) ' es: 1.2
        Dim partsDot = cod.Split("."c)
        If partsDot.Length <> 2 Then Exit Sub

        Dim classId As Integer
        Dim formaId As Integer
        If Not Integer.TryParse(partsDot(0), classId) Then Exit Sub
        If Not Integer.TryParse(partsDot(1), formaId) Then Exit Sub
        If classId <> _classeIdSelezionata Then Exit Sub

        Dim testo As String = partsUnd(1)

        ' ✅ FORMA più grande
        Dim pnl As New Panel With {
        .Width = 190,
        .Height = 205,
        .BackColor = Color.White,
        .BorderStyle = BorderStyle.FixedSingle,
        .Cursor = Cursors.Hand,
        .Tag = formaId,
        .Margin = New Padding(6)
    }

        Dim pic As New PictureBox With {
    .Dock = DockStyle.Top,
    .Height = 155,
    .SizeMode = PictureBoxSizeMode.Zoom,
    .BackColor = Color.White,
    .Margin = New Padding(0, 25, 0, 0), ' 🔽 scende di più
    .Image = LoadPngNoLock(filePath)
}

        Dim lbl As New Label With {
    .Text = testo,
    .Dock = DockStyle.Bottom,
    .TextAlign = ContentAlignment.MiddleCenter,
    .Height = 18
}

        ' ✅ striscia selezione uguale alla CLASSE
        Dim pnlSel As New Panel With {
        .Name = "pnlSel",
        .Dock = DockStyle.Bottom,
        .Height = SEL_BAR_H,
        .BackColor = Color.Transparent
    }

        AddHandler pnl.Click, AddressOf Forma_Click
        AddHandler pic.Click, AddressOf Forma_Click
        AddHandler lbl.Click, AddressOf Forma_Click

        pnl.Controls.Add(pic)
        pnl.Controls.Add(lbl)
        pnl.Controls.Add(pnlSel)

        flpForma.Controls.Add(pnl)
    End Sub

    '=========================================================
    ' CLICK FORMA (selezione solo striscia rossa)
    '=========================================================
    Private Sub Forma_Click(sender As Object, e As EventArgs)

        If _classeIdSelezionata <= 0 Then Exit Sub

        ' 1) reset selezione FORME
        For Each c As Control In flpForma.Controls
            Dim p As Panel = TryCast(c, Panel)
            If p Is Nothing Then Continue For

            Dim sel As Control = p.Controls("pnlSel")
            If sel IsNot Nothing Then sel.BackColor = Color.Transparent
        Next

        ' 2) panel cliccato
        Dim pnl As Panel =
        If(TypeOf sender Is Panel,
           DirectCast(sender, Panel),
           TryCast(DirectCast(sender, Control).Parent, Panel))

        If pnl Is Nothing Then Exit Sub

        ' 3) evidenzio solo barra
        Dim selPnl As Control = pnl.Controls("pnlSel")
        If selPnl IsNot Nothing Then selPnl.BackColor = Color.LightCoral

        ' 4) leggo ID forma
        _formaIdSelezionata = 0
        If pnl.Tag IsNot Nothing Then Integer.TryParse(pnl.Tag.ToString(), _formaIdSelezionata)
        If _formaIdSelezionata <= 0 Then Exit Sub

        _formaSelezionata = ""

        _idFormaPredefinita = (_classeIdSelezionata * 100) + _formaIdSelezionata
        btnOK.Enabled = (_idFormaPredefinita > 0)
    End Sub

    ' =========================================================
    ' OK
    ' =========================================================
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        ' ✅ ritorno OK al chiamante
        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub

    Public ReadOnly Property ClasseIdScelta As Integer
        Get
            Return _classeIdSelezionata
        End Get
    End Property

    Public ReadOnly Property FormaIdScelta As Integer
        Get
            Return _formaIdSelezionata
        End Get
    End Property

    '=========================================================
    ' SCOPO:
    ' - Evita errore: no such table: FormePredefinite
    ' - Per ora contiene SOLO la colonna ID
    '=========================================================
    Private Sub AssicuraTabellaFormePredefinite()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) tabella base
            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS FormePredefinite (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT" &
            ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) colonne esistenti
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SQLiteCommand("PRAGMA table_info(FormePredefinite);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            ' 3) aggiungi colonne mancanti (quelle usate in SELECT)
            AddCol(conn, cols, "classe_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "forma_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "larghezza_mm", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "altezza_mm", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "marchio_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "sistema_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "telaio_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "anta_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "scambio_battuta_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "traverso_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "inglesina_id", "INTEGER NOT NULL DEFAULT 0")

            AddCol(conn, cols, "colore_interno_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "colore_esterno_id", "INTEGER NOT NULL DEFAULT 0")
            AddCol(conn, cols, "vetro_id", "INTEGER NOT NULL DEFAULT 0")

            ' (consigliato) indice unico per (classe_id, forma_id)
            Using cmd As New SQLiteCommand(
            "CREATE UNIQUE INDEX IF NOT EXISTS ux_forme_classe_forma ON FormePredefinite(classe_id, forma_id);", conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub AddCol(conn As SQLiteConnection, cols As HashSet(Of String), nome As String, ddl As String)
        If cols.Contains(nome) Then Exit Sub
        Using cmd As New SQLiteCommand($"ALTER TABLE FormePredefinite ADD COLUMN {nome} {ddl};", conn)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    '=========================================================
    ' SCOPO:
    ' - Legge il DB dal config.txt (DB_PATH)
    ' - Ritorna la connection string SQLite
    '=========================================================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()

        If String.IsNullOrWhiteSpace(dbPath) Then
            Throw New Exception("DB_PATH mancante nel config.txt")
        End If

        Return $"Data Source={dbPath};Version=3;"
    End Function
    '=========================================================
    ' SCOPO:
    ' - Ritorna il testo della classe selezionata (es. "Finestra")
    '=========================================================
    Public ReadOnly Property ClasseNomeScelta As String
        Get
            Return _classeSelezionata
        End Get
    End Property

    '=========================================================
    ' SCOPO:
    ' - Ritorna il testo del tipo selezionato (es. "Ribalta (DK)")
    '=========================================================
    Public ReadOnly Property TipoNomeScelto As String
        Get
            Return _formaSelezionata
        End Get
    End Property
    '=========================================================
    ' SCOPO:
    ' - Ritorna la cartella dove stanno i PNG:
    '   \bin\Debug\IMG\CLASSE_FORMA\
    '=========================================================
    Private Function GetImgDirClasseForma() As String
        Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
        Return IO.Path.Combine(baseDir, "IMG", "CLASSE_FORMA")
    End Function
    '=========================================================
    ' SCOPO:
    ' - Carica un PNG senza bloccare il file (no file-lock)
    '=========================================================
    Private Function LoadPngNoLock(pathPng As String) As Image
        If String.IsNullOrWhiteSpace(pathPng) Then Return Nothing
        If Not IO.File.Exists(pathPng) Then Return Nothing

        Using tmp As New Bitmap(pathPng)
            Return New Bitmap(tmp)
        End Using
    End Function
End Class
