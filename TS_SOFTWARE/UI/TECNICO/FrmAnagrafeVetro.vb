Option Strict On
Imports System.Data
Imports System.Data.SQLite
Imports System.Collections.Generic
Imports System.Globalization


Public Class FrmAnagrafeVetro
    Private _dtVetriTable As DataTable
    Private _vetroIdSelezionato As Integer = 0

    '========================================================
    ' STATO FORNITORI (come profilo)
    '========================================================
    Private _fornitoreSelId As Integer = 0
    Private _fornitoreRiferimentoId As Integer = 0
    Private _stoCaricandoListinoFornitore As Boolean = False

    Private Class VoceCombo
        Public Property Id As Integer
        Public Property Nome As String
        Public Sub New(id As Integer, nome As String)
            Me.Id = id
            Me.Nome = nome
        End Sub
        Public Overrides Function ToString() As String
            Return Nome
        End Function
    End Class
    ' ------------------------------------------------------------
    ' Connessione
    ' ------------------------------------------------------------
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    ' ------------------------------------------------------------
    ' LOAD
    ' ------------------------------------------------------------
    Private Sub FrmAnagrafeVetro_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '========================================================
        ' STEP 0:
        ' - assicura la tabella di struttura vetro (solo schema)
        '========================================================
        AssicuraTabellaMateriaStrutturaVetro()
        AssicuraTabellaVetroGruppi()
        AssicuraTabellaVetri()
        AssicuraTabellaVetroComposizione()
        AssicuraTabellaCentriCosto()
        AssicuraTabellaVetriFornitori()
        CaricaComboCentriCosto()
        CaricaComboVetroGruppi()
        CaricaVetriInGriglia()
        CaricaComboColoreVetro()
        '=====================================
        ' LISTBOX FORNITORI VETRO - stile (verde riferimento)
        '=====================================
        If lstFornitoriVetro IsNot Nothing Then
            lstFornitoriVetro.DrawMode = DrawMode.OwnerDrawFixed
            lstFornitoriVetro.ItemHeight = 20
            lstFornitoriVetro.BorderStyle = BorderStyle.FixedSingle
        End If

    End Sub

    '=========================================================
    ' ✅ Assicura tabella + colonne (NO valori)
    ' Tabella: MateriaStrutturaVetro
    ' Scopo:
    ' - Ogni record = 1 STRATO della composizione vetro (4/16/4 ecc.)
    ' - VetroId raggruppa gli strati appartenenti allo stesso vetro
    ' - Ordine = 1..N (sequenza strati)
    '=========================================================
    Private Sub AssicuraTabellaMateriaStrutturaVetro()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '========================================================
            ' 1) CREA TABELLA BASE (se non esiste)
            '========================================================
            Using cmd As New SQLiteCommand("
                CREATE TABLE IF NOT EXISTS MateriaStrutturaVetro (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT
                );", conn)
                cmd.ExecuteNonQuery()
            End Using

            '========================================================
            ' 2) Legge colonne esistenti
            '========================================================
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using cmdCols As New SQLiteCommand("PRAGMA table_info(MateriaStrutturaVetro);", conn)
                Using rd As SQLiteDataReader = cmdCols.ExecuteReader()
                    While rd.Read()
                        Dim nomeCol As String = rd("name").ToString()
                        If Not String.IsNullOrWhiteSpace(nomeCol) Then cols.Add(nomeCol)
                    End While
                End Using
            End Using

            '========================================================
            ' 3) Aggiunge colonne mancanti (solo ALTER)
            '========================================================
            Dim alterCmds As New List(Of String)()

            '--- chiavi logiche
            If Not cols.Contains("VetroId") Then alterCmds.Add("ALTER TABLE MateriaStrutturaVetro ADD COLUMN VetroId INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("Ordine") Then alterCmds.Add("ALTER TABLE MateriaStrutturaVetro ADD COLUMN Ordine INTEGER NOT NULL DEFAULT 0;")

            '--- dati strato
            If Not cols.Contains("MaterialeId") Then alterCmds.Add("ALTER TABLE MateriaStrutturaVetro ADD COLUMN MaterialeId INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("SpessoreMM") Then alterCmds.Add("ALTER TABLE MateriaStrutturaVetro ADD COLUMN SpessoreMM REAL NOT NULL DEFAULT 0;")

            '--- extra (opzionali)
            If Not cols.Contains("Note") Then alterCmds.Add("ALTER TABLE MateriaStrutturaVetro ADD COLUMN Note TEXT;")
            If Not cols.Contains("IsAttivo") Then alterCmds.Add("ALTER TABLE MateriaStrutturaVetro ADD COLUMN IsAttivo INTEGER NOT NULL DEFAULT 1;")

            For Each sql As String In alterCmds
                Using cmdAlt As New SQLiteCommand(sql, conn)
                    cmdAlt.ExecuteNonQuery()
                End Using
            Next

            '========================================================
            ' 4) Indice utile (schema only)
            '========================================================
            Using cmdIdx As New SQLiteCommand("
                CREATE INDEX IF NOT EXISTS idx_MateriaStrutturaVetro_VetroId_Ordine
                ON MateriaStrutturaVetro (VetroId, Ordine);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

        End Using

    End Sub
    '=========================================================
    ' ✅ Assicura tabella + colonne (NO valori)
    ' Tabella: VetroGruppi
    ' Scopo:
    ' - contiene i "gruppi" della vetratura (lista a sinistra)
    '=========================================================
    Private Sub AssicuraTabellaVetroGruppi()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) CREA TABELLA BASE (se non esiste)
            Using cmd As New SQLiteCommand("
            CREATE TABLE IF NOT EXISTS VetroGruppi (
                Id INTEGER PRIMARY KEY AUTOINCREMENT
            );", conn)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) Legge colonne esistenti
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using cmdCols As New SQLiteCommand("PRAGMA table_info(VetroGruppi);", conn)
                Using rd As SQLiteDataReader = cmdCols.ExecuteReader()
                    While rd.Read()
                        Dim nomeCol As String = rd("name").ToString()
                        If Not String.IsNullOrWhiteSpace(nomeCol) Then cols.Add(nomeCol)
                    End While
                End Using
            End Using

            ' 3) Aggiunge colonne mancanti (solo ALTER)
            Dim alterCmds As New List(Of String)()

            '--- dati gruppo
            If Not cols.Contains("Nome") Then alterCmds.Add("ALTER TABLE VetroGruppi ADD COLUMN Nome TEXT NOT NULL DEFAULT '';")
            If Not cols.Contains("Descrizione") Then alterCmds.Add("ALTER TABLE VetroGruppi ADD COLUMN Descrizione TEXT;")

            '--- ordine e stato
            If Not cols.Contains("Ordine") Then alterCmds.Add("ALTER TABLE VetroGruppi ADD COLUMN Ordine INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("IsAttivo") Then alterCmds.Add("ALTER TABLE VetroGruppi ADD COLUMN IsAttivo INTEGER NOT NULL DEFAULT 1;")

            For Each sql As String In alterCmds
                Using cmdAlt As New SQLiteCommand(sql, conn)
                    cmdAlt.ExecuteNonQuery()
                End Using
            Next

            ' 4) Indici utili (schema only)
            Using cmdIdx As New SQLiteCommand("
            CREATE INDEX IF NOT EXISTS idx_VetroGruppi_Ordine
            ON VetroGruppi (Ordine);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

            Using cmdIdx2 As New SQLiteCommand("
            CREATE UNIQUE INDEX IF NOT EXISTS ux_VetroGruppi_Nome
            ON VetroGruppi (Nome);", conn)
                cmdIdx2.ExecuteNonQuery()
            End Using

        End Using

    End Sub
    '=========================================================
    ' Carica ComboBox cbVetroGruppi
    ' - Prima riga vuota
    ' - Mostra Nome
    '=========================================================
    Private Sub CaricaComboVetroGruppi()

        If cbVetroGruppi Is Nothing Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim dt As New DataTable()

            Using cmd As New SQLiteCommand("
            SELECT Id, Nome
            FROM VetroGruppi
            WHERE IsAttivo = 1
            ORDER BY Ordine, Nome;", conn)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            ' --- riga vuota sempre in prima posizione
            Dim rowVuota As DataRow = dt.NewRow()
            rowVuota("Id") = 0
            rowVuota("Nome") = ""
            dt.Rows.InsertAt(rowVuota, 0)

            cbVetroGruppi.DataSource = dt
            cbVetroGruppi.DisplayMember = "Nome"
            cbVetroGruppi.ValueMember = "Id"
            cbVetroGruppi.SelectedIndex = 0

        End Using

    End Sub
    Private Sub AssicuraTabellaVetri()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '========================================================
            ' 1) CREA TABELLA BASE (se non esiste)
            '========================================================
            Using cmd As New SQLiteCommand("
CREATE TABLE IF NOT EXISTS Vetri (
    Id INTEGER PRIMARY KEY AUTOINCREMENT
);", conn)
                cmd.ExecuteNonQuery()
            End Using

            '========================================================
            ' 2) Legge colonne esistenti
            '========================================================
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using cmdCols As New SQLiteCommand("PRAGMA table_info(Vetri);", conn)
                Using rd As SQLiteDataReader = cmdCols.ExecuteReader()
                    While rd.Read()
                        Dim nomeCol As String = rd("name").ToString()
                        If Not String.IsNullOrWhiteSpace(nomeCol) Then cols.Add(nomeCol)
                    End While
                End Using
            End Using

            '========================================================
            ' 3) Aggiunge colonne mancanti (solo ALTER)
            '========================================================
            Dim alterCmds As New List(Of String)()

            '--- base
            If Not cols.Contains("GruppoId") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN GruppoId INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("Descrizione") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN Descrizione TEXT NOT NULL DEFAULT '';")
            If Not cols.Contains("Tipo") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN Tipo TEXT NOT NULL DEFAULT '';")

            '--- prestazioni
            If Not cols.Contains("Ug") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN Ug REAL NOT NULL DEFAULT 0;")
            If Not cols.Contains("Rw") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN Rw REAL NOT NULL DEFAULT 0;")
            If Not cols.Contains("TrasmittenzaLuminosa") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN TrasmittenzaLuminosa REAL NOT NULL DEFAULT 0;")
            If Not cols.Contains("EnergiaTotaleTrasmittenza") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN EnergiaTotaleTrasmittenza REAL NOT NULL DEFAULT 0;")
            If Not cols.Contains("Psi") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN Psi REAL NOT NULL DEFAULT 0;")

            '--- nuovi campi richiesti
            If Not cols.Contains("PrezzoBase") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN PrezzoBase REAL NOT NULL DEFAULT 0;")
            If Not cols.Contains("CentroCostoId") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN CentroCostoId INTEGER NOT NULL DEFAULT 0;")

            '--- spessore totale (calcolato dalla composizione: 4/16/4 = 24)
            If Not cols.Contains("SpessoreTotMM") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN SpessoreTotMM REAL NOT NULL DEFAULT 0;")

            '--- resa/colore grafico legacy (testo)
            If Not cols.Contains("ColoreVetro") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN ColoreVetro TEXT NOT NULL DEFAULT 'TRASPARENTE';")

            '--- testo opzionale visibile nel vetro
            If Not cols.Contains("TestoVetro") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN TestoVetro TEXT NOT NULL DEFAULT '';")

            '--- ✅ NUOVO: collegamento tabella RAL (ID)
            If Not cols.Contains("ColoreRalId") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN ColoreRalId INTEGER NOT NULL DEFAULT 0;")

            '--- extra
            If Not cols.Contains("Note") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN Note TEXT;")
            If Not cols.Contains("IsAttivo") Then alterCmds.Add("ALTER TABLE Vetri ADD COLUMN IsAttivo INTEGER NOT NULL DEFAULT 1;")

            For Each sql As String In alterCmds
                Using cmdAlt As New SQLiteCommand(sql, conn)
                    cmdAlt.ExecuteNonQuery()
                End Using
            Next

            '========================================================
            ' 4) Indici utili (schema only)
            '========================================================
            Using cmdIdx As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS idx_Vetri_GruppoId
ON Vetri (GruppoId);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

            Using cmdIdx2 As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS idx_Vetri_CentroCostoId
ON Vetri (CentroCostoId);", conn)
                cmdIdx2.ExecuteNonQuery()
            End Using

            ' (opzionale ma consigliato) indice su ColoreRalId
            Using cmdIdx3 As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS idx_Vetri_ColoreRalId
ON Vetri (ColoreRalId);", conn)
                cmdIdx3.ExecuteNonQuery()
            End Using

        End Using

    End Sub
    Private Sub AssicuraTabellaVetroComposizione()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand("
            CREATE TABLE IF NOT EXISTS VetroComposizione (
                Id INTEGER PRIMARY KEY AUTOINCREMENT
            );", conn)
                cmd.ExecuteNonQuery()
            End Using

            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmdCols As New SQLiteCommand("PRAGMA table_info(VetroComposizione);", conn)
                Using rd As SQLiteDataReader = cmdCols.ExecuteReader()
                    While rd.Read()
                        Dim nomeCol As String = rd("name").ToString()
                        If Not String.IsNullOrWhiteSpace(nomeCol) Then cols.Add(nomeCol)
                    End While
                End Using
            End Using

            Dim alterCmds As New List(Of String)()

            If Not cols.Contains("VetroId") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN VetroId INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("Ordine") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN Ordine INTEGER NOT NULL DEFAULT 0;")

            If Not cols.Contains("Materiale") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN Materiale TEXT NOT NULL DEFAULT '';")
            If Not cols.Contains("SpessoreMM") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN SpessoreMM REAL NOT NULL DEFAULT 0;")

            If Not cols.Contains("Emissivita") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN Emissivita REAL NOT NULL DEFAULT 0;")
            If Not cols.Contains("ConducibilitaTermica") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN ConducibilitaTermica REAL NOT NULL DEFAULT 0;")

            If Not cols.Contains("Note") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN Note TEXT;")
            If Not cols.Contains("IsAttivo") Then alterCmds.Add("ALTER TABLE VetroComposizione ADD COLUMN IsAttivo INTEGER NOT NULL DEFAULT 1;")

            For Each sql As String In alterCmds
                Using cmdAlt As New SQLiteCommand(sql, conn)
                    cmdAlt.ExecuteNonQuery()
                End Using
            Next

            Using cmdIdx As New SQLiteCommand("
            CREATE INDEX IF NOT EXISTS idx_VetroComposizione_VetroId_Ordine
            ON VetroComposizione (VetroId, Ordine);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

        End Using

    End Sub
    Private Sub CaricaVetriInGriglia()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim dt As New DataTable()

            Using cmd As New SQLiteCommand("
SELECT 
    v.Id AS VetroId,
    g.Nome AS Gruppo,
    v.Descrizione AS Vetro,
    IFNULL(v.SpessoreTotMM,0) AS SpessoreMM
FROM Vetri v
LEFT JOIN VetroGruppi g ON g.Id = v.GruppoId
WHERE v.IsAttivo = 1
ORDER BY g.Ordine, v.Descrizione;", conn)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            '=================================================
            ' ✅ Salvo DataTable in memoria per la ricerca
            '=================================================
            _dtVetriTable = dt
            dtVetri.DataSource = _dtVetriTable

            '=================================================
            ' ✅ UI griglia
            '=================================================
            dtVetri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            dtVetri.AllowUserToAddRows = False
            dtVetri.ReadOnly = True
            dtVetri.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dtVetri.MultiSelect = False

            ' Nascondo ID
            If dtVetri.Columns.Contains("VetroId") Then
                dtVetri.Columns("VetroId").Visible = False
            End If

            ' Gruppo
            If dtVetri.Columns.Contains("Gruppo") Then
                dtVetri.Columns("Gruppo").Width = 140
            End If

            ' Vetro (riempie spazio)
            If dtVetri.Columns.Contains("Vetro") Then
                dtVetri.Columns("Vetro").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            End If

            '========================
            ' SP mm
            '========================
            If dtVetri.Columns.Contains("SpessoreMM") Then

                Dim col = dtVetri.Columns("SpessoreMM")

                col.HeaderText = "SP mm"
                col.Width = 40
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            End If

        End Using

    End Sub
    Private Sub txtCercaVetro_TextChanged(sender As Object, e As EventArgs) _
Handles txtCercaVetro.TextChanged

        If _dtVetriTable Is Nothing Then Exit Sub

        Dim filtro As String = txtCercaVetro.Text.Replace("'", "''")

        If String.IsNullOrWhiteSpace(filtro) Then
            _dtVetriTable.DefaultView.RowFilter = ""
        Else
            _dtVetriTable.DefaultView.RowFilter =
            $"Gruppo LIKE '%{filtro}%' OR Vetro LIKE '%{filtro}%'"
        End If

    End Sub
    Private Sub dtVetri_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) _
Handles dtVetri.CellDoubleClick

        If e.RowIndex < 0 Then Exit Sub
        If Not dtVetri.Columns.Contains("VetroId") Then Exit Sub

        Dim vetroId As Integer = CInt(dtVetri.Rows(e.RowIndex).Cells("VetroId").Value)

        CaricaTestataVetro(vetroId)
        CaricaComposizioneVetro(vetroId)

        ' ✅ AGGIUNGI SOLO QUESTA RIGA
        AggiornaListaFornitoriVetro()

    End Sub
    Private Sub CaricaTestataVetro(vetroId As Integer)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT 
    GruppoId, Descrizione, Ug, Rw, TrasmittenzaLuminosa, EnergiaTotaleTrasmittenza, Psi,
    CentroCostoId,
    TestoVetro,
    ColoreRalId
FROM Vetri
WHERE Id = @Id;", conn)

                cmd.Parameters.AddWithValue("@Id", vetroId)

                Using rd As SQLiteDataReader = cmd.ExecuteReader()
                    If Not rd.Read() Then Exit Sub

                    txtDescrizioneVetro.Text = rd("Descrizione").ToString()

                    txtUg.Text = If(IsDBNull(rd("Ug")), "", rd("Ug").ToString())
                    txtRw.Text = If(IsDBNull(rd("Rw")), "", rd("Rw").ToString())
                    txtTrasmittanzaLuminosa.Text = If(IsDBNull(rd("TrasmittenzaLuminosa")), "", rd("TrasmittenzaLuminosa").ToString())
                    txtEnergiaTotale.Text = If(IsDBNull(rd("EnergiaTotaleTrasmittenza")), "", rd("EnergiaTotaleTrasmittenza").ToString())
                    txtPsi.Text = If(IsDBNull(rd("Psi")), "", rd("Psi").ToString())

                    ' seleziona il gruppo
                    Dim grpId As Integer = 0
                    If Not IsDBNull(rd("GruppoId")) Then grpId = CInt(rd("GruppoId"))
                    cbVetroGruppi.SelectedValue = grpId

                    ' Centro costo
                    Dim ccId As Integer = 0
                    If Not IsDBNull(rd("CentroCostoId")) Then ccId = CInt(rd("CentroCostoId"))
                    If cbCentroCosto IsNot Nothing Then
                        cbCentroCosto.SelectedValue = ccId
                    End If

                    '=====================================================
                    ' ✅ NUOVO: TestoVetro
                    ' (metti qui la tua TextBox: es. txtTestoVetro)
                    '=====================================================
                    If txtTestoVetro IsNot Nothing Then
                        txtTestoVetro.Text = If(IsDBNull(rd("TestoVetro")), "", rd("TestoVetro").ToString())
                    End If

                    '=====================================================
                    ' ✅ NUOVO: Colore RAL (ID)
                    ' (metti qui la tua Combo: es. cbColoreRal)
                    '=====================================================
                    Dim ralId As Integer = 0
                    If Not IsDBNull(rd("ColoreRalId")) Then ralId = CInt(rd("ColoreRalId"))
                    If cbColoreRal IsNot Nothing Then
                        cbColoreRal.SelectedValue = ralId
                    End If

                    ' memorizza selezione
                    _vetroIdSelezionato = vetroId
                End Using

            End Using
        End Using

    End Sub
    Private Sub CaricaComposizioneVetro(vetroId As Integer)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim dt As New DataTable()

            Using cmd As New SQLiteCommand("
            SELECT 
                Id,
                Ordine,
                Materiale,
                SpessoreMM,
                Emissivita,
                ConducibilitaTermica
            FROM VetroComposizione
            WHERE VetroId = @Id
            ORDER BY Ordine;", conn)

                cmd.Parameters.AddWithValue("@Id", vetroId)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dtVetroComposizione.DataSource = dt

            '--- griglia editabile
            dtVetroComposizione.AllowUserToAddRows = False
            dtVetroComposizione.ReadOnly = False
            dtVetroComposizione.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dtVetroComposizione.MultiSelect = False

            '--- nascondo colonne tecniche
            If dtVetroComposizione.Columns.Contains("Id") Then dtVetroComposizione.Columns("Id").Visible = False
            If dtVetroComposizione.Columns.Contains("Ordine") Then dtVetroComposizione.Columns("Ordine").Visible = False

            '--- layout colonne come tabella Aluplast
            If dtVetroComposizione.Columns.Contains("Materiale") Then
                dtVetroComposizione.Columns("Materiale").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            End If
            If dtVetroComposizione.Columns.Contains("SpessoreMM") Then
                dtVetroComposizione.Columns("SpessoreMM").Width = 90
            End If
            If dtVetroComposizione.Columns.Contains("Emissivita") Then
                dtVetroComposizione.Columns("Emissivita").Width = 90
            End If
            If dtVetroComposizione.Columns.Contains("ConducibilitaTermica") Then
                dtVetroComposizione.Columns("ConducibilitaTermica").Width = 140
            End If
            SetupComboMaterialeColonna()
            AggiornaSpessoreTotUIeDB()
        End Using

    End Sub

    Private Sub picSpostaGiuStrato_Click(sender As Object, e As EventArgs) Handles picSpostaGiuStrato.Click

        If dtVetroComposizione.CurrentRow Is Nothing Then Exit Sub

        Dim dt As DataTable = TryCast(dtVetroComposizione.DataSource, DataTable)
        If dt Is Nothing Then Exit Sub

        Dim i As Integer = dtVetroComposizione.CurrentRow.Index
        If i >= dt.Rows.Count - 1 Then Exit Sub ' già in fondo

        ScambiaCampiStrato(dt.Rows(i), dt.Rows(i + 1))
        RicalcolaOrdine(dt)

        dtVetroComposizione.ClearSelection()
        dtVetroComposizione.Rows(i + 1).Selected = True
        dtVetroComposizione.CurrentCell = dtVetroComposizione.Rows(i + 1).Cells("Materiale")
        AggiornaSpessoreTotUIeDB()
    End Sub
    Private Sub picEliminaStrato_Click(sender As Object, e As EventArgs) Handles picEliminaStrato.Click

        If dtVetroComposizione.CurrentRow Is Nothing Then Exit Sub

        Dim dt As DataTable = TryCast(dtVetroComposizione.DataSource, DataTable)
        If dt Is Nothing Then Exit Sub

        Dim i As Integer = dtVetroComposizione.CurrentRow.Index
        If i < 0 OrElse i >= dt.Rows.Count Then Exit Sub

        ' (opzionale) conferma
        Dim res As DialogResult = MessageBox.Show(
        "Vuoi eliminare lo strato selezionato?",
        "Elimina strato",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If res <> DialogResult.Yes Then Exit Sub

        ' Elimina riga
        dt.Rows(i).Delete()

        ' Applica la delete nel DataTable
        dt.AcceptChanges()

        ' Ricalcola ordine progressivo (1..N)
        RicalcolaOrdine(dt)

        ' Riposiziona selezione
        If dtVetroComposizione.Rows.Count = 0 Then Exit Sub

        Dim newIndex As Integer = i
        If newIndex >= dtVetroComposizione.Rows.Count Then newIndex = dtVetroComposizione.Rows.Count - 1
        If newIndex < 0 Then newIndex = 0

        dtVetroComposizione.ClearSelection()
        dtVetroComposizione.Rows(newIndex).Selected = True

        If dtVetroComposizione.Columns.Contains("Materiale") Then
            dtVetroComposizione.CurrentCell = dtVetroComposizione.Rows(newIndex).Cells("Materiale")
        Else
            dtVetroComposizione.CurrentCell = dtVetroComposizione.Rows(newIndex).Cells(0)
        End If
        AggiornaSpessoreTotUIeDB()
    End Sub


    Private Sub ScambiaCampiStrato(r1 As DataRow, r2 As DataRow)

        ' NOTA: non tocco Id e Ordine
        Dim m As Object = r1("Materiale")
        Dim s As Object = r1("SpessoreMM")
        Dim e As Object = r1("Emissivita")
        Dim c As Object = r1("ConducibilitaTermica")
        r1("Materiale") = r2("Materiale")
        r1("SpessoreMM") = r2("SpessoreMM")
        r1("Emissivita") = r2("Emissivita")
        r1("ConducibilitaTermica") = r2("ConducibilitaTermica")

        r2("Materiale") = m
        r2("SpessoreMM") = s
        r2("Emissivita") = e
        r2("ConducibilitaTermica") = c
    End Sub

    Private Sub RicalcolaOrdine(dt As DataTable)
        For k As Integer = 0 To dt.Rows.Count - 1
            dt.Rows(k)("Ordine") = k + 1
        Next
    End Sub
    Private Sub SetupComboMaterialeColonna()

        If dtVetroComposizione.DataSource Is Nothing Then Exit Sub
        If Not dtVetroComposizione.Columns.Contains("Materiale") Then Exit Sub

        ' Se è già una ComboBoxColumn, non rifare tutto
        If TypeOf dtVetroComposizione.Columns("Materiale") Is DataGridViewComboBoxColumn Then Exit Sub

        '========================================================
        ' 1) Carico lista materiali:
        '    - da VetroMateriali (attivi)
        '    - + materiali già usati in VetroComposizione
        '========================================================
        Dim dtMat As New DataTable()
        dtMat.Columns.Add("Nome", GetType(String))

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand("
            SELECT DISTINCT Nome AS Nome
            FROM VetroMateriali
            WHERE IsAttivo = 1

            UNION

            SELECT DISTINCT Materiale AS Nome
            FROM VetroComposizione
            WHERE IFNULL(Materiale,'') <> ''

            ORDER BY Nome;", conn)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dtMat)
                End Using
            End Using
        End Using

        '========================================================
        ' 2) Creo colonna Combo che rimpiazza "Materiale"
        '    NOTA: Nome colonna = "Materiale" (così il resto del codice continua a funzionare)
        '========================================================
        Dim colCombo As New DataGridViewComboBoxColumn()
        colCombo.Name = "Materiale"
        colCombo.HeaderText = "Materiale"
        colCombo.DataPropertyName = "Materiale"    ' collega al DataTable principale
        colCombo.DataSource = dtMat
        colCombo.DisplayMember = "Nome"
        colCombo.ValueMember = "Nome"
        colCombo.FlatStyle = FlatStyle.Flat
        colCombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox

        ' layout
        colCombo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        '========================================================
        ' 3) Sostituisco la colonna "Materiale" originale mantenendo posizione
        '========================================================
        Dim idx As Integer = dtVetroComposizione.Columns("Materiale").Index
        dtVetroComposizione.Columns.Remove("Materiale")
        dtVetroComposizione.Columns.Insert(idx, colCombo)

    End Sub

    '========================================================
    ' DATAERROR (IMPORTANTISSIMO)
    ' - Evita il popup quando il ComboBox trova un valore
    '   non presente nella lista (Materiale non in VetroMateriali)
    '========================================================
    Private Sub dtVetroComposizione_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) _
    Handles dtVetroComposizione.DataError

        ' blocca il dialog predefinito
        e.ThrowException = False
        e.Cancel = True

        ' (opzionale) per debug:
        'Debug.WriteLine($"[DataError] Row={e.RowIndex} Col={e.ColumnIndex} Err={e.Exception?.Message}")
    End Sub
    '========================================================
    ' Default materiale per nuova riga
    ' - prende il primo valore disponibile nella Combo "Materiale"
    ' - se non trova nulla ritorna "Vetro"
    '========================================================
    Private Function GetMaterialeDefault() As String

        ' Se la colonna "Materiale" è già Combo e ha DataSource, prendo il primo valore
        If dtVetroComposizione IsNot Nothing AndAlso dtVetroComposizione.Columns.Contains("Materiale") Then

            Dim col As DataGridViewColumn = dtVetroComposizione.Columns("Materiale")

            If TypeOf col Is DataGridViewComboBoxColumn Then
                Dim c As DataGridViewComboBoxColumn = DirectCast(col, DataGridViewComboBoxColumn)

                Dim dt As DataTable = TryCast(c.DataSource, DataTable)
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim v As String = dt.Rows(0)("Nome").ToString()
                    If Not String.IsNullOrWhiteSpace(v) Then Return v
                End If
            End If
        End If

        ' fallback sicuro
        Return "Vetro"
    End Function

    Private Sub picAggiungiStrato_Click(sender As Object, e As EventArgs) Handles picAggiungiStrato.Click

        If dtVetroComposizione.DataSource Is Nothing Then Exit Sub

        Dim dt As DataTable = TryCast(dtVetroComposizione.DataSource, DataTable)
        If dt Is Nothing Then Exit Sub

        ' Assicura che la colonna Materiale sia ComboBox
        SetupComboMaterialeColonna()

        '========================================================
        ' 1) Calcolo posizione inserimento
        '========================================================
        Dim insertIndex As Integer = dt.Rows.Count

        If dtVetroComposizione.CurrentRow IsNot Nothing Then
            insertIndex = dtVetroComposizione.CurrentRow.Index + 1

            If insertIndex < 0 Then insertIndex = 0
            If insertIndex > dt.Rows.Count Then insertIndex = dt.Rows.Count
        End If

        '========================================================
        ' 2) Crea nuova riga
        '========================================================
        Dim newRow As DataRow = dt.NewRow()

        newRow("Id") = 0
        newRow("Ordine") = 0

        ' materiale valido
        newRow("Materiale") = GetMaterialeDefault()

        newRow("SpessoreMM") = 0
        newRow("Emissivita") = 0
        newRow("ConducibilitaTermica") = 0

        dt.Rows.InsertAt(newRow, insertIndex)

        '========================================================
        ' 3) Ricalcola ordine progressivo
        '========================================================
        RicalcolaOrdine(dt)

        '========================================================
        ' 4) Seleziona nuova riga e apre edit su Materiale
        '========================================================
        dtVetroComposizione.ClearSelection()

        If insertIndex >= 0 AndAlso insertIndex < dtVetroComposizione.Rows.Count Then
            dtVetroComposizione.Rows(insertIndex).Selected = True
            dtVetroComposizione.CurrentCell =
            dtVetroComposizione.Rows(insertIndex).Cells("Materiale")

            dtVetroComposizione.BeginEdit(True)
        End If
        AggiornaSpessoreTotUIeDB()
    End Sub

    Private Sub picSpostaSuStrato_Click(sender As Object, e As EventArgs) Handles picSpostaSuStrato.Click

        If dtVetroComposizione.CurrentRow Is Nothing Then Exit Sub

        Dim dt As DataTable = TryCast(dtVetroComposizione.DataSource, DataTable)
        If dt Is Nothing Then Exit Sub

        Dim i As Integer = dtVetroComposizione.CurrentRow.Index
        If i <= 0 Then Exit Sub ' già in cima

        ' Scambia SOLO i campi (non Id/Ordine)
        ScambiaCampiStrato(dt.Rows(i), dt.Rows(i - 1))

        ' Ricalcola ordine progressivo
        RicalcolaOrdine(dt)

        ' Riposiziono selezione
        dtVetroComposizione.ClearSelection()
        dtVetroComposizione.Rows(i - 1).Selected = True
        dtVetroComposizione.CurrentCell = dtVetroComposizione.Rows(i - 1).Cells("Materiale")
        AggiornaSpessoreTotUIeDB()
    End Sub


    '-----------------------------------------
    ' Parse sicuro REAL (accetta virgola/punto)
    '-----------------------------------------
    Private Function ParseRealOrZero(txt As String) As Double
        If String.IsNullOrWhiteSpace(txt) Then Return 0R

        Dim s As String = txt.Trim()

        ' Provo con cultura corrente
        Dim v As Double
        If Double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, v) Then Return v

        ' Provo Invariant (punto)
        If Double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, v) Then Return v

        ' Ultimo tentativo: sostituisco virgola/punto
        s = s.Replace(",", ".")
        If Double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, v) Then Return v

        Return 0R
    End Function

    '-----------------------------------------
    ' DataTable vuoto per la griglia composizione
    '-----------------------------------------
    Private Function CreaComposizioneVuota() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Id", GetType(Integer))
        dt.Columns.Add("Ordine", GetType(Integer))
        dt.Columns.Add("Materiale", GetType(String))
        dt.Columns.Add("SpessoreMM", GetType(Double))
        dt.Columns.Add("Emissivita", GetType(Double))
        dt.Columns.Add("ConducibilitaTermica", GetType(Double))
        Return dt
    End Function
    Private Sub btnNuovoVetro_Click(sender As Object, e As EventArgs) Handles btnNuovoVetro.Click

        '========================================
        ' 1) reset ID selezionato
        '========================================
        _vetroIdSelezionato = 0

        '========================================
        ' 2) pulizia testata
        '========================================
        txtDescrizioneVetro.Text = ""
        txtUg.Text = ""
        txtRw.Text = ""
        txtTrasmittanzaLuminosa.Text = ""
        txtEnergiaTotale.Text = ""
        txtPsi.Text = ""

        ' gruppo -> prima riga vuota
        If cbVetroGruppi IsNot Nothing Then
            CaricaComboVetroGruppi()
            cbVetroGruppi.SelectedIndex = 0
        End If

        '========================================
        ' 3) griglia composizione -> vuota ma con colonne giuste
        '========================================
        Dim dtVuota As New DataTable()
        dtVuota.Columns.Add("Id", GetType(Integer))
        dtVuota.Columns.Add("Ordine", GetType(Integer))
        dtVuota.Columns.Add("Materiale", GetType(String))
        dtVuota.Columns.Add("SpessoreMM", GetType(Double))
        dtVuota.Columns.Add("Emissivita", GetType(Double))
        dtVuota.Columns.Add("ConducibilitaTermica", GetType(Double))

        dtVetroComposizione.DataSource = dtVuota
        SetupComboMaterialeColonna()

        '========================================
        ' 4) FORNITORI -> pulizia
        '========================================
        If lstFornitoriVetro IsNot Nothing Then lstFornitoriVetro.Items.Clear()
        If txtFornitoreSel IsNot Nothing Then txtFornitoreSel.Text = ""
        _fornitoreSelId = 0
        _fornitoreRiferimentoId = 0
        PulisciCampiListinoFornitore()

    End Sub
    Private Sub btnSalvaVetro_Click(sender As Object, e As EventArgs) Handles btnSalvaVetro.Click

        Try
            '========================================================
            ' 0) Validazioni minime (come logica base)
            '========================================================
            Dim descr As String = txtDescrizioneVetro.Text.Trim()
            If String.IsNullOrWhiteSpace(descr) Then
                MessageBox.Show("Inserisci la descrizione del vetro.", "Attenzione",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim gruppoId As Integer = 0
            If cbVetroGruppi IsNot Nothing AndAlso cbVetroGruppi.SelectedValue IsNot Nothing Then
                Integer.TryParse(cbVetroGruppi.SelectedValue.ToString(), gruppoId)
            End If

            '========================================================
            ' ✅ CENTRO COSTO - solo lettura id dalla Combo
            '========================================================
            Dim centroCostoId As Integer = 0
            If cbCentroCosto IsNot Nothing AndAlso cbCentroCosto.SelectedValue IsNot Nothing Then
                Integer.TryParse(cbCentroCosto.SelectedValue.ToString(), centroCostoId)
            End If

            '========================================================
            ' 1) Leggo numerici (con fallback sicuro)
            '========================================================
            Dim ug As Double = 0R : Double.TryParse(txtUg.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, ug)
            Dim rw As Double = 0R : Double.TryParse(txtRw.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, rw)
            Dim tl As Double = 0R : Double.TryParse(txtTrasmittanzaLuminosa.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, tl)
            Dim et As Double = 0R : Double.TryParse(txtEnergiaTotale.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, et)
            Dim psi As Double = 0R : Double.TryParse(txtPsi.Text.Replace(",", "."), Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, psi)

            '========================================================
            ' ✅ NUOVI CAMPI: TestoVetro + ColoreRalId (NO cbColoreVetro)
            '========================================================
            Dim testoVetro As String = ""
            If txtTestoVetro IsNot Nothing Then
                testoVetro = txtTestoVetro.Text.Trim()
            End If

            Dim coloreRalId As Integer = 0
            If cbColoreRal IsNot Nothing AndAlso cbColoreRal.SelectedValue IsNot Nothing Then
                Integer.TryParse(cbColoreRal.SelectedValue.ToString(), coloreRalId)
            End If

            '========================================================
            ' 2) DataTable composizione da griglia
            '========================================================
            Dim dtComp As DataTable = TryCast(dtVetroComposizione.DataSource, DataTable)
            If dtComp Is Nothing Then
                MessageBox.Show("Composizione non valida (dtVetroComposizione vuota).", "Attenzione",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            '========================================================
            ' 2B) Fornitore selezionato (per prezzo/codice)
            '========================================================
            Dim fornitoreId As Integer = 0
            Dim selF = TryCast(lstFornitoriVetro.SelectedItem, VoceCombo)
            If selF IsNot Nothing AndAlso selF.Id > 0 Then
                fornitoreId = selF.Id
            End If

            Dim prezzoBase As Double = 0R
            If numF_PrezzoBase IsNot Nothing Then
                prezzoBase = Convert.ToDouble(numF_PrezzoBase.Value)
            End If

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' evita lock brevi
                Using pragma As New SQLiteCommand("PRAGMA busy_timeout=5000;", conn)
                    pragma.ExecuteNonQuery()
                End Using

                Using tr = conn.BeginTransaction()

                    '========================================================
                    ' 3) INSERT / UPDATE TESTATA VETRO
                    '========================================================
                    If _vetroIdSelezionato = 0 Then

                        Using cmdIns As New SQLiteCommand("
INSERT INTO Vetri(
    GruppoId, Descrizione, Ug, Rw, TrasmittenzaLuminosa, EnergiaTotaleTrasmittenza, Psi,
    CentroCostoId,
    TestoVetro, ColoreRalId,
    IsAttivo
) VALUES(
    @gid, @des, @ug, @rw, @tl, @et, @psi,
    @ccid,
    @txt, @ral,
    1
);", conn, tr)

                            cmdIns.Parameters.AddWithValue("@gid", gruppoId)
                            cmdIns.Parameters.AddWithValue("@des", descr)
                            cmdIns.Parameters.AddWithValue("@ug", ug)
                            cmdIns.Parameters.AddWithValue("@rw", rw)
                            cmdIns.Parameters.AddWithValue("@tl", tl)
                            cmdIns.Parameters.AddWithValue("@et", et)
                            cmdIns.Parameters.AddWithValue("@psi", psi)
                            cmdIns.Parameters.AddWithValue("@ccid", centroCostoId)

                            cmdIns.Parameters.AddWithValue("@txt", If(String.IsNullOrWhiteSpace(testoVetro), CType(DBNull.Value, Object), testoVetro))
                            cmdIns.Parameters.AddWithValue("@ral", coloreRalId)

                            cmdIns.ExecuteNonQuery()
                        End Using

                        Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn, tr)
                            _vetroIdSelezionato = Convert.ToInt32(cmdId.ExecuteScalar())
                        End Using

                    Else

                        Using cmdUp As New SQLiteCommand("
UPDATE Vetri SET
    GruppoId=@gid,
    Descrizione=@des,
    Ug=@ug,
    Rw=@rw,
    TrasmittenzaLuminosa=@tl,
    EnergiaTotaleTrasmittenza=@et,
    Psi=@psi,
    CentroCostoId=@ccid,
    TestoVetro=@txt,
    ColoreRalId=@ral
WHERE Id=@id;", conn, tr)

                            cmdUp.Parameters.AddWithValue("@gid", gruppoId)
                            cmdUp.Parameters.AddWithValue("@des", descr)
                            cmdUp.Parameters.AddWithValue("@ug", ug)
                            cmdUp.Parameters.AddWithValue("@rw", rw)
                            cmdUp.Parameters.AddWithValue("@tl", tl)
                            cmdUp.Parameters.AddWithValue("@et", et)
                            cmdUp.Parameters.AddWithValue("@psi", psi)
                            cmdUp.Parameters.AddWithValue("@ccid", centroCostoId)

                            cmdUp.Parameters.AddWithValue("@txt", If(String.IsNullOrWhiteSpace(testoVetro), CType(DBNull.Value, Object), testoVetro))
                            cmdUp.Parameters.AddWithValue("@ral", coloreRalId)

                            cmdUp.Parameters.AddWithValue("@id", _vetroIdSelezionato)
                            cmdUp.ExecuteNonQuery()
                        End Using

                    End If

                    '========================================================
                    ' 4) SALVO COMPOSIZIONE (delete + insert)
                    '========================================================
                    Using cmdDel As New SQLiteCommand("
DELETE FROM VetroComposizione
WHERE VetroId=@id;", conn, tr)
                        cmdDel.Parameters.AddWithValue("@id", _vetroIdSelezionato)
                        cmdDel.ExecuteNonQuery()
                    End Using

                    Dim ordine As Integer = 1

                    For Each r As DataRow In dtComp.Rows
                        If r.RowState = DataRowState.Deleted Then Continue For

                        Dim materiale As String = ""
                        If dtComp.Columns.Contains("Materiale") AndAlso Not IsDBNull(r("Materiale")) Then
                            materiale = r("Materiale").ToString()
                        End If

                        Dim sp As Double = 0R
                        If dtComp.Columns.Contains("SpessoreMM") AndAlso Not IsDBNull(r("SpessoreMM")) Then
                            Double.TryParse(r("SpessoreMM").ToString().Replace(",", "."),
                            Globalization.NumberStyles.Any,
                            Globalization.CultureInfo.InvariantCulture,
                            sp)
                        End If

                        Dim em As Double = 0R
                        If dtComp.Columns.Contains("Emissivita") AndAlso Not IsDBNull(r("Emissivita")) Then
                            Double.TryParse(r("Emissivita").ToString().Replace(",", "."),
                            Globalization.NumberStyles.Any,
                            Globalization.CultureInfo.InvariantCulture,
                            em)
                        End If

                        Dim ct As Double = 0R
                        If dtComp.Columns.Contains("ConducibilitaTermica") AndAlso Not IsDBNull(r("ConducibilitaTermica")) Then
                            Double.TryParse(r("ConducibilitaTermica").ToString().Replace(",", "."),
                            Globalization.NumberStyles.Any,
                            Globalization.CultureInfo.InvariantCulture,
                            ct)
                        End If

                        Using cmdInsRow As New SQLiteCommand("
INSERT INTO VetroComposizione(
    VetroId, Ordine, Materiale, SpessoreMM, Emissivita, ConducibilitaTermica, IsAttivo
) VALUES(
    @id, @ord, @mat, @sp, @em, @ct, 1
);", conn, tr)

                            cmdInsRow.Parameters.AddWithValue("@id", _vetroIdSelezionato)
                            cmdInsRow.Parameters.AddWithValue("@ord", ordine)
                            cmdInsRow.Parameters.AddWithValue("@mat", materiale)
                            cmdInsRow.Parameters.AddWithValue("@sp", sp)
                            cmdInsRow.Parameters.AddWithValue("@em", em)
                            cmdInsRow.Parameters.AddWithValue("@ct", ct)

                            cmdInsRow.ExecuteNonQuery()
                        End Using

                        ordine += 1
                    Next

                    '========================================================
                    ' ✅ 5) SALVA LISTINO PER FORNITORE (se selezionato)
                    '========================================================
                    If fornitoreId > 0 Then

                        ' 5A) creo riga se non esiste (attiva)
                        Using cmdInsLink As New SQLiteCommand("
INSERT OR IGNORE INTO Vetri_Fornitori(VetroId, FornitoreId, IsAttivo)
VALUES(@v, @f, 1);", conn, tr)
                            cmdInsLink.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                            cmdInsLink.Parameters.AddWithValue("@f", fornitoreId)
                            cmdInsLink.ExecuteNonQuery()
                        End Using

                        ' 5B) aggiorno prezzo (e opzionale codice fornitore)
                        Dim codiceFornitoreTxt As String = "" ' <- se poi aggiungi una TextBox la leggi qui

                        Using cmdUpList As New SQLiteCommand("
UPDATE Vetri_Fornitori SET
    IsAttivo = 1,
    PrezzoBase = @pb,
    CodiceFornitoreTxt = @cf
WHERE VetroId=@v AND FornitoreId=@f;", conn, tr)

                            cmdUpList.Parameters.AddWithValue("@pb", prezzoBase)
                            cmdUpList.Parameters.AddWithValue("@cf", If(String.IsNullOrWhiteSpace(codiceFornitoreTxt), CType(DBNull.Value, Object), codiceFornitoreTxt))
                            cmdUpList.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                            cmdUpList.Parameters.AddWithValue("@f", fornitoreId)

                            cmdUpList.ExecuteNonQuery()
                        End Using

                    End If

                    tr.Commit()
                End Using
            End Using

            '========================================================
            ' C) Refresh UI
            '========================================================
            CaricaVetriInGriglia()
            CaricaComposizioneVetro(_vetroIdSelezionato)

            MessageBox.Show("Vetro salvato correttamente.", "OK",
            MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio vetro: " & ex.Message, "Errore",
            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub dtVetroComposizione_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) _
Handles dtVetroComposizione.CurrentCellDirtyStateChanged
        If dtVetroComposizione.IsCurrentCellDirty Then
            dtVetroComposizione.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub
    Private Function CalcolaSpessoreTotaleDaGrid() As Double

        Dim dt As DataTable = TryCast(dtVetroComposizione.DataSource, DataTable)
        If dt Is Nothing Then Return 0R

        Dim somma As Double = 0R

        For Each r As DataRow In dt.Rows
            If r.RowState = DataRowState.Deleted Then Continue For

            If dt.Columns.Contains("SpessoreMM") AndAlso Not IsDBNull(r("SpessoreMM")) Then
                Dim v As Double
                If Double.TryParse(r("SpessoreMM").ToString(), v) Then
                    somma += v
                End If
            End If
        Next

        Return somma
    End Function

    Private Sub AggiornaSpessoreTotUIeDB()

        Dim spTot As Double = CalcolaSpessoreTotaleDaGrid()

        ' UI
        If txtSpessoreTot IsNot Nothing Then
            txtSpessoreTot.Text = spTot.ToString("0.##")
        End If

        ' DB (solo se vetro già esistente)
        If _vetroIdSelezionato <= 0 Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand("
UPDATE Vetri
SET SpessoreTotMM = @s
WHERE Id = @id;", conn)
                cmd.Parameters.AddWithValue("@s", spTot)
                cmd.Parameters.AddWithValue("@id", _vetroIdSelezionato)
                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub
    ' Quando finisci di modificare una cella
    Private Sub dtVetroComposizione_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) _
    Handles dtVetroComposizione.CellEndEdit
        AggiornaSpessoreTotUIeDB()
    End Sub
    Private Sub AssicuraTabellaCentriCosto()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand("
CREATE TABLE IF NOT EXISTS CentriCosto (
    Id INTEGER PRIMARY KEY AUTOINCREMENT
);", conn)
                cmd.ExecuteNonQuery()
            End Using

            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using cmdCols As New SQLiteCommand("PRAGMA table_info(CentriCosto);", conn)
                Using rd As SQLiteDataReader = cmdCols.ExecuteReader()
                    While rd.Read()
                        Dim nomeCol As String = rd("name").ToString()
                        If Not String.IsNullOrWhiteSpace(nomeCol) Then cols.Add(nomeCol)
                    End While
                End Using
            End Using

            Dim alterCmds As New List(Of String)()

            If Not cols.Contains("Codice") Then alterCmds.Add("ALTER TABLE CentriCosto ADD COLUMN Codice TEXT NOT NULL DEFAULT '';")
            If Not cols.Contains("Nome") Then alterCmds.Add("ALTER TABLE CentriCosto ADD COLUMN Nome TEXT NOT NULL DEFAULT '';")
            If Not cols.Contains("IsAttivo") Then alterCmds.Add("ALTER TABLE CentriCosto ADD COLUMN IsAttivo INTEGER NOT NULL DEFAULT 1;")
            If Not cols.Contains("Ordine") Then alterCmds.Add("ALTER TABLE CentriCosto ADD COLUMN Ordine INTEGER NOT NULL DEFAULT 0;")

            For Each sql As String In alterCmds
                Using cmdAlt As New SQLiteCommand(sql, conn)
                    cmdAlt.ExecuteNonQuery()
                End Using
            Next

            Using cmdIdx As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS idx_CentriCosto_Ordine
ON CentriCosto (Ordine);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

        End Using

    End Sub

    Private Sub CaricaComboCentriCosto()

        If cbCentroCosto Is Nothing Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim dt As New DataTable()

            Using cmd As New SQLiteCommand("
SELECT Id,
       (Codice || ' - ' || Nome) AS Testo
FROM CentriCosto
WHERE IsAttivo = 1
ORDER BY Ordine, Nome;", conn)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            ' riga vuota in testa
            Dim r As DataRow = dt.NewRow()
            r("Id") = 0
            r("Testo") = ""
            dt.Rows.InsertAt(r, 0)

            cbCentroCosto.DataSource = dt
            cbCentroCosto.DisplayMember = "Testo"
            cbCentroCosto.ValueMember = "Id"
            cbCentroCosto.SelectedIndex = 0

        End Using

    End Sub

    '=========================================================
    ' ✅ TABELLA: Vetri_Fornitori
    ' Scopo:
    ' - salva il prezzo_base del vetro per ogni fornitore
    ' - (opzionale) salva anche un codice fornitore e chi è "riferimento"
    '=========================================================
    Private Sub AssicuraTabellaVetriFornitori()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) CREA TABELLA BASE (se non esiste)
            Using cmd As New SQLiteCommand("
CREATE TABLE IF NOT EXISTS Vetri_Fornitori (
    Id INTEGER PRIMARY KEY AUTOINCREMENT
);", conn)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) Legge colonne esistenti
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmdCols As New SQLiteCommand("PRAGMA table_info(Vetri_Fornitori);", conn)
                Using rd As SQLiteDataReader = cmdCols.ExecuteReader()
                    While rd.Read()
                        Dim nomeCol As String = rd("name").ToString()
                        If Not String.IsNullOrWhiteSpace(nomeCol) Then cols.Add(nomeCol)
                    End While
                End Using
            End Using

            ' 3) Aggiunge colonne mancanti
            Dim alterCmds As New List(Of String)()

            If Not cols.Contains("VetroId") Then alterCmds.Add("ALTER TABLE Vetri_Fornitori ADD COLUMN VetroId INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("FornitoreId") Then alterCmds.Add("ALTER TABLE Vetri_Fornitori ADD COLUMN FornitoreId INTEGER NOT NULL DEFAULT 0;")

            ' ✅ prezzo unico (come richiesto)
            If Not cols.Contains("PrezzoBase") Then alterCmds.Add("ALTER TABLE Vetri_Fornitori ADD COLUMN PrezzoBase REAL NOT NULL DEFAULT 0;")

            ' opzionali (stile profilo)
            If Not cols.Contains("CodiceFornitoreTxt") Then alterCmds.Add("ALTER TABLE Vetri_Fornitori ADD COLUMN CodiceFornitoreTxt TEXT;")
            If Not cols.Contains("IsRiferimento") Then alterCmds.Add("ALTER TABLE Vetri_Fornitori ADD COLUMN IsRiferimento INTEGER NOT NULL DEFAULT 0;")
            If Not cols.Contains("IsAttivo") Then alterCmds.Add("ALTER TABLE Vetri_Fornitori ADD COLUMN IsAttivo INTEGER NOT NULL DEFAULT 1;")

            For Each sql As String In alterCmds
                Using cmdAlt As New SQLiteCommand(sql, conn)
                    cmdAlt.ExecuteNonQuery()
                End Using
            Next

            ' 4) Indici + UNIQUE (1 riga per vetro+fornitore)
            Using cmdIdx As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS idx_Vetri_Fornitori_VetroId
ON Vetri_Fornitori (VetroId);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

            Using cmdIdx2 As New SQLiteCommand("
CREATE INDEX IF NOT EXISTS idx_Vetri_Fornitori_FornitoreId
ON Vetri_Fornitori (FornitoreId);", conn)
                cmdIdx2.ExecuteNonQuery()
            End Using

            Using cmdUx As New SQLiteCommand("
CREATE UNIQUE INDEX IF NOT EXISTS ux_Vetri_Fornitori_Vetro_Fornitore
ON Vetri_Fornitori (VetroId, FornitoreId);", conn)
                cmdUx.ExecuteNonQuery()
            End Using

        End Using

    End Sub
    Private Sub PulisciCampiListinoFornitore()
        If numF_PrezzoBase IsNot Nothing Then numF_PrezzoBase.Value = 0D

        If chkPrezzoRiferimento IsNot Nothing Then
            _stoCaricandoListinoFornitore = True
            Try
                chkPrezzoRiferimento.Checked = False
                chkPrezzoRiferimento.Enabled = False
            Finally
                _stoCaricandoListinoFornitore = False
            End Try
        End If
    End Sub
    Private Sub AggiornaListaFornitoriVetro()

        lstFornitoriVetro.Items.Clear()
        _fornitoreRiferimentoId = 0

        If _vetroIdSelezionato <= 0 Then
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
    "SELECT f.id,
        IFNULL(f.codice,'') || ' - ' || IFNULL(f.ragione_sociale,'') AS nome
 FROM Vetri_Fornitori vf
 JOIN Fornitori f ON f.id = vf.FornitoreId
 WHERE vf.VetroId=@v AND vf.IsAttivo=1 AND f.is_active=1
 ORDER BY f.ragione_sociale;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@v", _vetroIdSelezionato)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim id As Integer = Convert.ToInt32(rd("id"))
                        Dim testo As String = rd("nome").ToString()
                        lstFornitoriVetro.Items.Add(New VoceCombo(id, testo))
                    End While
                End Using
            End Using

            ' leggo chi è riferimento
            Using cmdRif As New SQLiteCommand("
SELECT IFNULL(FornitoreId,0)
FROM Vetri_Fornitori
WHERE VetroId=@v AND IsAttivo=1 AND IFNULL(IsRiferimento,0)=1
LIMIT 1;", conn)
                cmdRif.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                Dim o = cmdRif.ExecuteScalar()
                If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                    _fornitoreRiferimentoId = Convert.ToInt32(o)
                End If
            End Using
        End Using

        If lstFornitoriVetro.Items.Count = 0 Then
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        ' seleziona riferimento se c'è
        Dim idx As Integer = 0
        If _fornitoreRiferimentoId > 0 Then
            For i As Integer = 0 To lstFornitoriVetro.Items.Count - 1
                Dim v = TryCast(lstFornitoriVetro.Items(i), VoceCombo)
                If v IsNot Nothing AndAlso v.Id = _fornitoreRiferimentoId Then
                    idx = i
                    Exit For
                End If
            Next
        End If

        lstFornitoriVetro.SelectedIndex = idx
        ' forza ridisegno (verde riferimento)
        lstFornitoriVetro.Invalidate()
    End Sub
    Private Sub CaricaListinoFornitoreSelezionato()

        If _vetroIdSelezionato <= 0 Then
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        Dim sel = TryCast(lstFornitoriVetro.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT IFNULL(PrezzoBase,0) AS PrezzoBase,
       IFNULL(CodiceFornitoreTxt,'') AS CodiceFornitoreTxt,
       IFNULL(IsRiferimento,0) AS IsRiferimento
FROM Vetri_Fornitori
WHERE VetroId=@v AND FornitoreId=@f AND IsAttivo=1
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                cmd.Parameters.AddWithValue("@f", sel.Id)

                Using rd = cmd.ExecuteReader()
                    _stoCaricandoListinoFornitore = True
                    Try
                        If rd.Read() Then
                            numF_PrezzoBase.Value = Convert.ToDecimal(rd("PrezzoBase"))



                            Dim isRif As Boolean = (Convert.ToInt32(rd("IsRiferimento")) = 1)

                            If isRif Then
                                _fornitoreRiferimentoId = sel.Id
                            End If

                            If chkPrezzoRiferimento IsNot Nothing Then
                                chkPrezzoRiferimento.Enabled = True
                                chkPrezzoRiferimento.Checked = isRif
                            End If

                            ' forza ridisegno (verde)
                            If lstFornitoriVetro IsNot Nothing Then lstFornitoriVetro.Invalidate()
                        Else
                            PulisciCampiListinoFornitore()
                        End If
                    Finally
                        _stoCaricandoListinoFornitore = False
                    End Try
                End Using
            End Using
        End Using

    End Sub
    Private Sub lstFornitoriVetro_SelectedIndexChanged(sender As Object, e As EventArgs) _
Handles lstFornitoriVetro.SelectedIndexChanged

        If _stoCaricandoListinoFornitore Then Return
        CaricaListinoFornitoreSelezionato()

    End Sub

    '=====================================
    ' FORNITORI VETRO (RICERCA)
    '=====================================
    Private Sub btnCercaFornitore_Click(sender As Object, e As EventArgs) Handles btnCercaFornitore.Click

        Dim cfg As New RicercaConfig With {
        .Titolo = "Ricerca Fornitori",
        .SqlBase =
            "SELECT id, codice, ragione_sociale, piva, email " &
            "FROM Fornitori WHERE is_active=1",
        .CampoId = "id",
        .CampiRicerca = New List(Of String) From {"codice", "ragione_sociale", "piva", "email"},
        .CampiVisibili = New Dictionary(Of String, String) From {
            {"codice", "Codice"},
            {"ragione_sociale", "Ragione Sociale"},
            {"piva", "P.IVA"},
            {"email", "Email"}
        },
        .OrderBy = "ragione_sociale"
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then
                CaricaFornitoreSelezionato(f.SelectedId)
            End If
        End Using

    End Sub
    '========================================================
    ' CARICA FORNITORE SELEZIONATO (FORM VETRO)
    ' - imposta _fornitoreSelId
    ' - mostra testo in txtFornitoreSel
    '========================================================
    Private Sub CaricaFornitoreSelezionato(id As Integer)

        ' reset
        _fornitoreSelId = 0
        If txtFornitoreSel IsNot Nothing Then txtFornitoreSel.Text = ""

        If id <= 0 Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand("
SELECT id,
       IFNULL(codice,'') AS codice,
       IFNULL(ragione_sociale,'') AS ragione_sociale
FROM Fornitori
WHERE id=@id
LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@id", id)

                Using rd As SQLiteDataReader = cmd.ExecuteReader()
                    If rd.Read() Then
                        _fornitoreSelId = Convert.ToInt32(rd("id"))

                        Dim testo As String =
                            rd("codice").ToString() & " - " & rd("ragione_sociale").ToString()

                        If txtFornitoreSel IsNot Nothing Then
                            txtFornitoreSel.Text = testo
                        End If
                    End If
                End Using
            End Using
        End Using

    End Sub
    '========================================================
    ' ADD FORNITORE al VETRO (link attivo)
    '========================================================
    Private Sub btnAddFornitore_Click(sender As Object, e As EventArgs) Handles btnAddFornitore.Click

        If _vetroIdSelezionato <= 0 Then
            MessageBox.Show("Prima salva o carica un vetro, poi puoi aggiungere fornitori.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If _fornitoreSelId <= 0 Then
            MessageBox.Show("Seleziona prima un fornitore con la ricerca.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) Creo link se non esiste
            Using cmd As New SQLiteCommand(
            "INSERT OR IGNORE INTO Vetri_Fornitori(VetroId, FornitoreId, IsAttivo) VALUES(@v,@f,1);", conn)
                cmd.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                cmd.Parameters.AddWithValue("@f", _fornitoreSelId)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) Se esiste ma era disattivo, lo riattivo
            Using cmd As New SQLiteCommand(
            "UPDATE Vetri_Fornitori SET IsAttivo=1 WHERE VetroId=@v AND FornitoreId=@f;", conn)
                cmd.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                cmd.Parameters.AddWithValue("@f", _fornitoreSelId)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        AggiornaListaFornitoriVetro()

    End Sub

    '========================================================
    ' REMOVE FORNITORE dal VETRO (soft delete)
    '========================================================
    Private Sub btnRemoveFornitore_Click(sender As Object, e As EventArgs) Handles btnRemoveFornitore.Click

        If _vetroIdSelezionato <= 0 Then Return

        Dim sel = TryCast(lstFornitoriVetro.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            MessageBox.Show("Seleziona un fornitore dalla lista per rimuoverlo.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Vuoi rimuovere questo fornitore dal vetro?", "Conferma",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
            "UPDATE Vetri_Fornitori SET IsAttivo=0 WHERE VetroId=@v AND FornitoreId=@f;", conn)
                cmd.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                cmd.Parameters.AddWithValue("@f", sel.Id)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        AggiornaListaFornitoriVetro()

    End Sub

    '=====================================
    ' SALVA LISTINO FORNITORE (VETRO)
    ' - salva PrezzoBase
    ' - gestisce IsRiferimento (solo uno per vetro)
    '=====================================
    Private Sub btnSalvaPrezziFornitore_Click(sender As Object, e As EventArgs) Handles btnSalvaPrezziFornitore.Click

        If _vetroIdSelezionato <= 0 Then
            MessageBox.Show("Prima salva o carica un vetro.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sel = TryCast(lstFornitoriVetro.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            MessageBox.Show("Seleziona un fornitore dalla lista.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim fornitoreId As Integer = sel.Id
        Dim selectedFornitoreId As Integer = fornitoreId
        Dim isRif As Integer = If(chkPrezzoRiferimento IsNot Nothing AndAlso chkPrezzoRiferimento.Checked, 1, 0)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' evita lock brevi
            Using pragma As New SQLiteCommand("PRAGMA busy_timeout=5000;", conn)
                pragma.ExecuteNonQuery()
            End Using

            Using tr = conn.BeginTransaction()

                ' 1) Se metto questo come riferimento => spengo tutti gli altri dello stesso vetro
                If isRif = 1 Then
                    Using cmdOff As New SQLiteCommand(
                    "UPDATE Vetri_Fornitori SET IsRiferimento=0 WHERE VetroId=@v;", conn, tr)
                        cmdOff.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                        cmdOff.ExecuteNonQuery()
                    End Using
                End If

                ' 2) Provo UPDATE
                Dim righe As Integer = 0

                Using cmdUp As New SQLiteCommand(
                "UPDATE Vetri_Fornitori SET " &
                "IsAttivo=1, PrezzoBase=@pb, IsRiferimento=@rif " &
                "WHERE VetroId=@v AND FornitoreId=@f;", conn, tr)

                    cmdUp.Parameters.AddWithValue("@pb", Convert.ToDouble(numF_PrezzoBase.Value))
                    cmdUp.Parameters.AddWithValue("@rif", isRif)
                    cmdUp.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                    cmdUp.Parameters.AddWithValue("@f", fornitoreId)

                    righe = cmdUp.ExecuteNonQuery()
                End Using

                ' 3) Se non esiste => INSERT
                If righe = 0 Then
                    Using cmdIns As New SQLiteCommand(
                    "INSERT INTO Vetri_Fornitori(" &
                    "VetroId, FornitoreId, IsAttivo, PrezzoBase, IsRiferimento" &
                    ") VALUES(" &
                    "@v,@f,1,@pb,@rif" &
                    ");", conn, tr)

                        cmdIns.Parameters.AddWithValue("@v", _vetroIdSelezionato)
                        cmdIns.Parameters.AddWithValue("@f", fornitoreId)
                        cmdIns.Parameters.AddWithValue("@pb", Convert.ToDouble(numF_PrezzoBase.Value))
                        cmdIns.Parameters.AddWithValue("@rif", isRif)

                        cmdIns.ExecuteNonQuery()
                    End Using
                End If

                tr.Commit()
            End Using
        End Using

        MessageBox.Show("Listino fornitore salvato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Refresh + riselezione dello stesso fornitore
        AggiornaListaFornitoriVetroESeleziona(selectedFornitoreId)

    End Sub

    '=====================================
    ' REFRESH LISTA FORNITORI VETRO + RISELEZIONE
    '=====================================
    Private Sub AggiornaListaFornitoriVetroESeleziona(fornitoreIdDaSelezionare As Integer)

        If _vetroIdSelezionato <= 0 Then
            lstFornitoriVetro.Items.Clear()
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        ' ricarico lista (la tua routine)
        AggiornaListaFornitoriVetro()

        ' riseleziono lo stesso fornitore
        If fornitoreIdDaSelezionare > 0 AndAlso lstFornitoriVetro.Items.Count > 0 Then
            For i As Integer = 0 To lstFornitoriVetro.Items.Count - 1
                Dim v = TryCast(lstFornitoriVetro.Items(i), VoceCombo)
                If v IsNot Nothing AndAlso v.Id = fornitoreIdDaSelezionare Then
                    lstFornitoriVetro.SelectedIndex = i
                    Exit For
                End If
            Next
        End If

        lstFornitoriVetro.Invalidate()

    End Sub
    '=====================================
    ' LISTBOX FORNITORI VETRO - DRAW (verde se riferimento)
    '=====================================
    Private Sub lstFornitoriVetro_DrawItem(sender As Object, e As DrawItemEventArgs) _
    Handles lstFornitoriVetro.DrawItem

        If e.Index < 0 Then Exit Sub

        Dim item = TryCast(lstFornitoriVetro.Items(e.Index), VoceCombo)
        If item Is Nothing Then Exit Sub

        Dim testo As String = item.Nome

        '========================
        ' COLORI BASE
        '========================
        Dim backColor As Color = Color.White
        Dim foreColor As Color = Color.Black

        '========================
        ' SE È RIFERIMENTO → VERDE
        '========================
        If item.Id = _fornitoreRiferimentoId Then
            backColor = Color.LightGreen
        End If

        '========================
        ' SE È SELEZIONATO → BOLD (sfondo resta quello sopra)
        '========================
        Dim fontToUse As Font = e.Font
        If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
            fontToUse = New Font(e.Font, FontStyle.Bold)
        End If

        ' Disegno sfondo
        Using bg As New SolidBrush(backColor)
            e.Graphics.FillRectangle(bg, e.Bounds)
        End Using

        ' Disegno testo
        Using fg As New SolidBrush(foreColor)
            e.Graphics.DrawString(testo, fontToUse, fg, e.Bounds.Left + 4, e.Bounds.Top + 2)
        End Using

    End Sub
    Private Sub CaricaComboColoreVetro()

        '========================================================
        ' Carica Combo RAL dalla tabella ColoriRal
        ' - Prima riga vuota = trasparente (Id = 0)
        '========================================================
        If cbColoreRal Is Nothing Then Exit Sub

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand("
SELECT 
    Id,
    RalCode,
    Nome
FROM ColoriRal
WHERE IsAttivo = 1
ORDER BY RalCode;", conn)

                    Dim dt As New DataTable()

                    Using da As New SQLiteDataAdapter(cmd)
                        da.Fill(dt)
                    End Using

                    ' Colonna Display combinata
                    dt.Columns.Add("Display", GetType(String))

                    For Each r As DataRow In dt.Rows
                        Dim cod As String = If(IsDBNull(r("RalCode")), "", r("RalCode").ToString())
                        Dim nome As String = If(IsDBNull(r("Nome")), "", r("Nome").ToString())
                        r("Display") = $"{cod} - {nome}".Trim()
                    Next

                    '====================================================
                    ' ✅ AGGIUNGO PRIMA RIGA VUOTA (Trasparente)
                    '====================================================
                    Dim rBlank As DataRow = dt.NewRow()
                    rBlank("Id") = 0
                    rBlank("Display") = ""   ' vuoto = trasparente
                    dt.Rows.InsertAt(rBlank, 0)

                    cbColoreRal.DataSource = dt
                    cbColoreRal.DisplayMember = "Display"
                    cbColoreRal.ValueMember = "Id"
                    cbColoreRal.DropDownStyle = ComboBoxStyle.DropDownList

                    cbColoreRal.SelectedIndex = 0   ' parte vuoto

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore caricamento Colori RAL: " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub
End Class