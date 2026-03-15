Option Strict On
Imports System.Data
Imports System.Data.SQLite
Imports System.IO
Imports System.Drawing
Imports System.Text
Imports ZXing
Imports ZXing.Common
Imports ZXing.Rendering


Public Class FrmMateriaPrima
    Private _fornitoreRiferimentoId As Integer = 0
    Private _stoCaricandoRiferimento As Boolean = False
    '--- RIFERIMENTO (come Profili) ---
    Private _testoChkOriginale As String = ""
    Private _stoAggiornandoChk As Boolean = False

    '=========================================================
    ' STATO FORM
    '=========================================================
    Private _mpId As Integer = 0
    Private _dtRicerca As DataTable = Nothing
    Private _isLoading As Boolean = False

    ' Fornitore selezionato dalla ricerca
    Private _fornitoreSelId As Integer = 0

    '=========================================================
    ' TREE CATEGORIE - autosalvataggio (debounce)
    '=========================================================
    Private _timerSaveCat As Timer = Nothing
    Private _saveCatPending As Boolean = False


    '=========================================================
    ' HELPER CLASSE LISTBOX (ID + TESTO)
    '=========================================================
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

    '=========================================================
    ' DB
    '=========================================================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    '=========================================================
    ' LOAD
    '=========================================================
    Private Sub FrmMateriaPrima_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            '=========================================================
            ' 1) INIZIALIZZAZIONE DB
            '    - Creo/migro tutte le tabelle e colonne necessarie
            '    - Così evito errori "no such table/column" all'avvio
            '=========================================================

            ' Tabella ponte MP <-> Fornitori + eventuali colonne mancanti
            AssicuraTabellaMateriaPrimaFornitori()

            AssicuraTabellaMateriaPrima()          '✅ prima crea la tabella
            ' Migrazione colonne della tabella MateriaPrima
            AssicuraColonneMateriaPrima()

            ' Tabelle categorie (gerarchia + ponte MP<->Categorie)
            AssicuraTabellaCategorieMP()
            AssicuraTabellaMateriaPrimaCategorie()

            ' Tabelle compatibilità (gerarchia + ponte MP<->Compatibilità)
            AssicuraTabellaCompatibilitaMP()
            AssicuraTabellaMateriaPrimaCompatibilita()

            '=========================================================
            ' 2) SEED DATI BASE (solo se necessario)
            '=========================================================
            ' Inserisce categorie base (solo se tabella vuota)
            SeedCategorieMP_Base()

            ' Inserisce demo (solo se tabella ancora vuota)
            InserisciCategorieDemoSeVuota()

            '=========================================================
            ' 3) SETUP UI (controlli, grid, tree, timer, ecc.)
            '=========================================================
            SetupUI()

            ' Imposto stato iniziale: tutto bloccato tranne ciò che serve
            BloccaUI_Iniziale()

            '=========================================================
            ' 4) CARICAMENTO TREE (DOPO SetupUI)
            '=========================================================
            ' Carico albero categorie (serve che twCategoriaMP sia pronto)
            CaricaTreeCategoria()

            ' Carico albero compatibilità (serve che twCompatibilita sia pronto)
            CaricaTreeCompatibilita()

            '=========================================================
            ' 5) CARICAMENTO COMBO + LISTA RICERCA
            '=========================================================
            AssicuraTabellaCentriCosto()   '✅ prima di CaricaComboCentriCosto()
            CaricaComboUM()
            CaricaComboCentriCosto()
            CaricaListaRicercaMP()

            '=========================================================
            ' 6) RECORD INIZIALE (nuovo)
            '=========================================================
            NuovoRecord()

            ' Modalità: bloccata in lettura (si attiva modifica con tsbModificare)
            ImpostaModalitaBloccata()

            '=========================================================
            ' 7) LISTBOX FORNITORI: owner draw per evidenziare il riferimento
            '=========================================================
            If lstFornitori IsNot Nothing Then
                lstFornitori.DrawMode = DrawMode.OwnerDrawFixed
                lstFornitori.ItemHeight = 20
                lstFornitori.BorderStyle = BorderStyle.FixedSingle
            End If

            '=========================================================
            ' 8) TESTO ORIGINALE CHECKBOX (serve per aggiornare testo dinamico)
            '=========================================================
            If chkPrezzoRiferimento IsNot Nothing Then
                _testoChkOriginale = chkPrezzoRiferimento.Text
            End If

        Catch ex As Exception
            MessageBox.Show("Errore avvio form: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InserisciCategorieDemoSeVuota()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim cnt As Integer
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM CategorieMP;", conn)
                cnt = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
            If cnt > 0 Then Exit Sub

            Using tr = conn.BeginTransaction()

                ' PADRI
                Dim idProfili As Integer
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Profili',0); SELECT last_insert_rowid();", conn, tr)
                    idProfili = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                Dim idAccessori As Integer
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Accessori',0); SELECT last_insert_rowid();", conn, tr)
                    idAccessori = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                Dim idFerramenta As Integer
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Ferramenta',0); SELECT last_insert_rowid();", conn, tr)
                    idFerramenta = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                ' FIGLI
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Telaio'," & idProfili & ");", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Anta'," & idProfili & ");", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Guarnizioni'," & idAccessori & ");", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome,padre_id) VALUES('Viti'," & idFerramenta & ");", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using

                tr.Commit()
            End Using
        End Using
    End Sub



    '=========================================================
    ' TABELLA: CategorieMP (gerarchia Padre/Figlio)
    '=========================================================
    Private Sub AssicuraTabellaCategorieMP()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) Crea tabella se non esiste (struttura base)
            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS CategorieMP (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT," &
            "padre_id INTEGER," &
            "nome TEXT NOT NULL," &
            "ordine INTEGER NOT NULL DEFAULT 0," &
            "is_active INTEGER NOT NULL DEFAULT 1" &
            ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) Migrazione colonne mancanti
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SQLiteCommand("PRAGMA table_info(CategorieMP);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            If Not cols.Contains("ordine") Then
                Using cmd As New SQLiteCommand("ALTER TABLE CategorieMP ADD COLUMN ordine INTEGER NOT NULL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("is_active") Then
                Using cmd As New SQLiteCommand("ALTER TABLE CategorieMP ADD COLUMN is_active INTEGER NOT NULL DEFAULT 1;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("padre_id") Then
                Using cmd As New SQLiteCommand("ALTER TABLE CategorieMP ADD COLUMN padre_id INTEGER;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' Fix valori NULL (sicurezza)
            Using cmd As New SQLiteCommand("UPDATE CategorieMP SET ordine=0 WHERE ordine IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New SQLiteCommand("UPDATE CategorieMP SET is_active=1 WHERE is_active IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    '=========================================================
    ' SEED: categorie base (solo se tabella vuota)
    '=========================================================
    Private Sub SeedCategorieMP_Base()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim cnt As Integer
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM CategorieMP;", conn)
                cnt = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
            If cnt > 0 Then Exit Sub

            Using tr = conn.BeginTransaction()

                ' Padri
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome, padre_id, ordine) VALUES('PROFILI', NULL, 1);", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SQLiteCommand("INSERT INTO CategorieMP(nome, padre_id, ordine) VALUES('ACCESSORI', NULL, 2);", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using

                ' Figli (esempio)
                Using cmd As New SQLiteCommand(
                "INSERT INTO CategorieMP(nome, padre_id, ordine) " &
                "VALUES('TELAI', (SELECT id FROM CategorieMP WHERE nome='PROFILI' AND padre_id IS NULL LIMIT 1), 1);", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New SQLiteCommand(
                "INSERT INTO CategorieMP(nome, padre_id, ordine) " &
                "VALUES('ANTE', (SELECT id FROM CategorieMP WHERE nome='PROFILI' AND padre_id IS NULL LIMIT 1), 2);", conn, tr)
                    cmd.ExecuteNonQuery()
                End Using

                tr.Commit()
            End Using
        End Using
    End Sub


    Private Sub DebugColonneTabellaPonte()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Dim sb As New StringBuilder()
            Using cmd As New SQLiteCommand("PRAGMA table_info(MateriaPrima_Fornitori);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        sb.AppendLine(rd("name").ToString())
                    End While
                End Using
            End Using
            MessageBox.Show(sb.ToString(), "Colonne MateriaPrima_Fornitori")
        End Using
    End Sub

    '=========================================================
    ' SETUP UI
    '=========================================================
    Private Sub SetupUI()

        If dtRicercaMP IsNot Nothing Then
            dtRicercaMP.ReadOnly = True
            dtRicercaMP.AllowUserToAddRows = False
            dtRicercaMP.AllowUserToDeleteRows = False
            dtRicercaMP.MultiSelect = False
            dtRicercaMP.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dtRicercaMP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dtRicercaMP.RowHeadersVisible = False
        End If

        If numPeso IsNot Nothing Then
            numPeso.DecimalPlaces = 3
            numPeso.Minimum = 0D
            numPeso.Maximum = 1000000D
        End If

        If numMinAcquisto IsNot Nothing Then
            numMinAcquisto.DecimalPlaces = 2
            numMinAcquisto.Minimum = 0D
            numMinAcquisto.Maximum = 1000000D
        End If

        If numBancaleScatola IsNot Nothing Then
            numBancaleScatola.DecimalPlaces = 2
            numBancaleScatola.Minimum = 0D
            numBancaleScatola.Maximum = 1000000D
        End If

        If numGiacenza IsNot Nothing Then
            numGiacenza.DecimalPlaces = 2
            numGiacenza.Minimum = 0D
            numGiacenza.Maximum = 100000000D
        End If

        If numPrezzoStandard IsNot Nothing Then
            numPrezzoStandard.DecimalPlaces = 2
            numPrezzoStandard.Minimum = 0D
            numPrezzoStandard.Maximum = 1000000D
        End If

        If picMP IsNot Nothing Then
            picMP.SizeMode = PictureBoxSizeMode.Zoom
            picMP.BorderStyle = BorderStyle.FixedSingle
        End If

        If picBarcode IsNot Nothing Then
            picBarcode.SizeMode = PictureBoxSizeMode.Zoom
            picBarcode.BorderStyle = BorderStyle.FixedSingle
        End If

        If twCategoriaMP IsNot Nothing Then
            twCategoriaMP.HideSelection = False
            twCategoriaMP.CheckBoxes = True
        End If

        If twCompatibilita IsNot Nothing Then
            twCompatibilita.HideSelection = False
            twCompatibilita.CheckBoxes = True
        End If

        '✅ Timer per autosalvataggio categorie (debounce)
        If _timerSaveCat Is Nothing Then
            _timerSaveCat = New Timer()
            _timerSaveCat.Interval = 400 'ms (puoi aumentare a 700 se vuoi più “calmo”)
            AddHandler _timerSaveCat.Tick, AddressOf TimerSaveCategorie_Tick
        End If

    End Sub

    '=========================================================
    ' COMBO UM
    '=========================================================
    Private Sub CaricaComboUM()
        If cmbUM Is Nothing Then Exit Sub
        If cmbUM.Items.Count = 0 Then
            cmbUM.DropDownStyle = ComboBoxStyle.DropDownList
            cmbUM.Items.AddRange(New Object() {"MT", "PZ", "KG"})
        End If
        If cmbUM.SelectedIndex < 0 Then cmbUM.SelectedIndex = 0
    End Sub

    '=========================================================
    ' COMBO CENTRO COSTI
    '=========================================================
    Private Sub CaricaComboCentriCosto()

        cmbCentroCosti.Items.Clear()
        cmbCentroCosti.DropDownStyle = ComboBoxStyle.DropDownList

        cmbCentroCosti.Items.Add(New VoceCentroCosto(0, ""))

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
            "SELECT id, codice, nome FROM CentriCosto WHERE is_active=1 ORDER BY nome;"

            Using cmd As New SQLiteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim id As Integer = CInt(rd("id"))
                        Dim testo As String = rd("codice").ToString() & " - " & rd("nome").ToString()

                        cmbCentroCosti.Items.Add(New VoceCentroCosto(id, testo))
                    End While
                End Using
            End Using
        End Using

        cmbCentroCosti.SelectedIndex = 0
    End Sub
    Private Function IdCentroCostoSelezionato() As Integer
        Dim v = TryCast(cmbCentroCosti.SelectedItem, VoceCentroCosto)
        If v Is Nothing Then Return 0
        Return v.Id
    End Function


    '=========================================================
    ' GENERA CODICE MP-00001
    '=========================================================
    Private Function GeneraCodiceAutomatico() As String
        Dim nuovoNumero As Integer = 1

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand("SELECT MAX(id) FROM MateriaPrima;", conn)
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not IsDBNull(res) Then
                    nuovoNumero = Convert.ToInt32(res) + 1
                End If
            End Using
        End Using

        Return "MP-" & nuovoNumero.ToString("00000")
    End Function

    '=========================================================
    ' LISTA RICERCA MP
    '=========================================================
    Private Sub CaricaListaRicercaMP()
        _dtRicerca = New DataTable()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '✅ MOSTRO TUTTO: se vuoi filtrare solo attivi, rimetti WHERE
            Dim sql As String =
                "SELECT id, IFNULL(codice,'') AS codice, IFNULL(descrizione,'') AS descrizione, IFNULL(is_active,1) AS is_active " &
                "FROM MateriaPrima " &
                "ORDER BY descrizione;"

            Using da As New SQLiteDataAdapter(sql, conn)
                da.Fill(_dtRicerca)
            End Using
        End Using

        dtRicercaMP.DataSource = _dtRicerca

        If dtRicercaMP.Columns.Contains("id") Then dtRicercaMP.Columns("id").Visible = False
        If dtRicercaMP.Columns.Contains("is_active") Then dtRicercaMP.Columns("is_active").Visible = False
    End Sub

    '=========================================================
    ' FILTRO RICERCA
    '=========================================================
    Private Sub txtCercaMP_TextChanged(sender As Object, e As EventArgs) Handles txtCercaMP.TextChanged
        If _dtRicerca Is Nothing Then Exit Sub

        Dim f As String = txtCercaMP.Text.Trim().Replace("'", "''")

        If String.IsNullOrWhiteSpace(f) Then
            _dtRicerca.DefaultView.RowFilter = ""
        Else
            _dtRicerca.DefaultView.RowFilter = $"codice LIKE '%{f}%' OR descrizione LIKE '%{f}%'"
        End If
    End Sub

    Private Sub btnCercaMP_Click(sender As Object, e As EventArgs) Handles btnCercaMP.Click
        txtCercaMP.Focus()
        txtCercaMP.SelectAll()
    End Sub

    '=========================================================
    ' CLICK RICERCA -> CARICA MP
    '=========================================================
    Private Sub dtRicercaMP_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtRicercaMP.CellClick
        If e.RowIndex < 0 Then Return
        If _isLoading Then Return

        Dim idObj = dtRicercaMP.Rows(e.RowIndex).Cells("id").Value
        If idObj Is Nothing OrElse IsDBNull(idObj) Then Return

        CaricaMateriaPrimaById(Convert.ToInt32(idObj))
    End Sub

    '=========================================================
    ' CARICA MP
    '=========================================================
    Private Sub CaricaMateriaPrimaById(id As Integer)
        Try
            _isLoading = True

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                "SELECT " &
                "id, IFNULL(codice,'') AS codice, " &
                "IFNULL(cod_fornitore,'') AS cod_fornitore, " &
                "IFNULL(descrizione,'') AS descrizione, " &
                "IFNULL(desc_fornitore,'') AS desc_fornitore, " &
                "IFNULL(um,'') AS um, " &
                "IFNULL(peso,0) AS peso, " &
                "IFNULL(min_acquisto,0) AS min_acquisto, " &
                "IFNULL(bancale_scatola,0) AS bancale_scatola, " &
                "IFNULL(giacenza,0) AS giacenza, " &
                "IFNULL(note,'') AS note, " &
                "IFNULL(is_active,1) AS is_active, " &
                "IFNULL(centro_costo_id,0) AS centro_costo_id " &
                "FROM MateriaPrima WHERE id=@id;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Materia prima non trovata.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If

                        _mpId = Convert.ToInt32(rd("id"))

                        txtCodice.Text = rd("codice").ToString()
                        txtCodFornitore.Text = rd("cod_fornitore").ToString()
                        txtDescrizione.Text = rd("descrizione").ToString()
                        txtDescFornitore.Text = rd("desc_fornitore").ToString()

                        Dim um As String = rd("um").ToString()
                        If Not String.IsNullOrWhiteSpace(um) Then cmbUM.Text = um

                        numPeso.Value = Convert.ToDecimal(rd("peso"))
                        numMinAcquisto.Value = Convert.ToDecimal(rd("min_acquisto"))
                        numBancaleScatola.Value = Convert.ToDecimal(rd("bancale_scatola"))
                        numGiacenza.Value = Convert.ToDecimal(rd("giacenza"))

                        txtNote.Text = rd("note").ToString()
                        chkAttivo.Checked = (Convert.ToInt32(rd("is_active")) = 1)

                        '✅ seleziona il centro costo nella combo
                        SelezionaCentroCostoById(Convert.ToInt32(rd("centro_costo_id")))
                    End Using
                End Using
            End Using
            ' Dopo aver caricato la MP: resto in modalità bloccata,
            ' ma abilito il tasto "Modificare"
            AggiornaTsbModificare()
            ImpostaModalitaBloccata()
            '✅ Immagini
            CaricaImmagineMP()
            CaricaBarcodeMP()

            '✅ Fornitori
            CaricaFornitoriMP()

            '✅ Categorie: carico albero + spunte (una sola volta)
            _isLoading = True
            Try
                CaricaTreeCategoria()
                ApplicaSpunteCategorieDaDb()
            Finally
                _isLoading = False
            End Try

            '✅ Compatibilità

            CaricaTreeCompatibilita()
            ApplicaSpunteCompatibilitaDaDb()

        Catch ex As Exception
            MessageBox.Show("Errore caricamento MP: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = False
        End Try
    End Sub

    '=========================================================
    ' TREE: salva compatibilità selezionate per MP
    '=========================================================
    Private Sub SalvaCompatibilitaSelezionate()
        If twCompatibilita Is Nothing Then Exit Sub
        If _mpId <= 0 Then Exit Sub

        Dim selezionate As New List(Of Integer)
        RaccogliCompatChecked(twCompatibilita.Nodes, selezionate)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using tr = conn.BeginTransaction()

                Using cmdDel As New SQLiteCommand(
                "DELETE FROM MateriaPrima_Compatibilita WHERE mp_id=@mp;", conn, tr)
                    cmdDel.Parameters.AddWithValue("@mp", _mpId)
                    cmdDel.ExecuteNonQuery()
                End Using

                Using cmdIns As New SQLiteCommand(
                "INSERT OR IGNORE INTO MateriaPrima_Compatibilita(mp_id, compatibilita_id) VALUES(@mp,@id);",
                conn, tr)

                    Dim pMp = cmdIns.Parameters.Add("@mp", DbType.Int32)
                    Dim pId = cmdIns.Parameters.Add("@id", DbType.Int32)

                    For Each idComp In selezionate
                        pMp.Value = _mpId
                        pId.Value = idComp
                        cmdIns.ExecuteNonQuery()
                    Next
                End Using

                tr.Commit()
            End Using
        End Using
    End Sub

    Private Sub RaccogliCompatChecked(nodes As TreeNodeCollection, outList As List(Of Integer))
        For Each n As TreeNode In nodes
            If n.Checked AndAlso n.Tag IsNot Nothing Then
                outList.Add(Convert.ToInt32(n.Tag))
            End If
            If n.Nodes.Count > 0 Then
                RaccogliCompatChecked(n.Nodes, outList)
            End If
        Next
    End Sub


    '=========================================================
    ' TREE: spunte categorie per MP
    '=========================================================
    Private Sub ApplicaSpunteCategorieDaDb()
        If twCategoriaMP Is Nothing Then Exit Sub
        If _mpId <= 0 Then Exit Sub

        ' 1) Leggo tutte le categorie collegate alla MP
        Dim setCat As New HashSet(Of Integer)()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
            "SELECT categoria_id FROM MateriaPrima_Categorie WHERE mp_id=@mp;", conn)
                cmd.Parameters.AddWithValue("@mp", _mpId)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        setCat.Add(Convert.ToInt32(rd("categoria_id")))
                    End While
                End Using
            End Using
        End Using

        ' 2) Applico check ai nodi
        _isLoading = True
        Try
            SetCheckRicorsivo(twCategoriaMP.Nodes, setCat)
        Finally
            _isLoading = False
        End Try
    End Sub

    Private Sub SetCheckRicorsivo(nodes As TreeNodeCollection, setCat As HashSet(Of Integer))
        For Each n As TreeNode In nodes
            Dim id As Integer = If(n.Tag Is Nothing, 0, Convert.ToInt32(n.Tag))
            n.Checked = (id > 0 AndAlso setCat.Contains(id))

            If n.Nodes.Count > 0 Then
                SetCheckRicorsivo(n.Nodes, setCat)
            End If
        Next
    End Sub

    Private Sub SelezionaCentroCostoById(id As Integer)
        If cmbCentroCosti Is Nothing Then Exit Sub

        For i As Integer = 0 To cmbCentroCosti.Items.Count - 1
            Dim v = TryCast(cmbCentroCosti.Items(i), VoceCentroCosto)
            If v IsNot Nothing AndAlso v.Id = id Then
                cmbCentroCosti.SelectedIndex = i
                Exit Sub
            End If
        Next

        cmbCentroCosti.SelectedIndex = 0
    End Sub


    '=========================================================
    ' NUOVO RECORD
    '=========================================================
    Private Sub NuovoRecord()
        _mpId = 0
        _fornitoreSelId = 0

        txtCodice.Text = GeneraCodiceAutomatico()
        txtCodice.ReadOnly = True

        txtCodFornitore.Text = ""
        txtDescrizione.Text = ""
        txtDescFornitore.Text = ""
        If cmbUM.Items.Count > 0 Then cmbUM.SelectedIndex = 0

        numPeso.Value = 0D
        numMinAcquisto.Value = 0D
        numBancaleScatola.Value = 0D
        numGiacenza.Value = 0D
        txtNote.Text = ""

        chkAttivo.Checked = True

        PulisciPicture(picMP)
        PulisciPicture(picBarcode)

        If lstFornitori IsNot Nothing Then lstFornitori.Items.Clear()
        If txtFornitoreSel IsNot Nothing Then txtFornitoreSel.Text = ""
        If numPrezzoStandard IsNot Nothing Then numPrezzoStandard.Value = 0D
    End Sub

    Private Sub PulisciPicture(pb As PictureBox)
        If pb Is Nothing Then Exit Sub
        If pb.Image IsNot Nothing Then
            pb.Image.Dispose()
            pb.Image = Nothing
        End If
    End Sub

    '=========================================================
    ' SALVA MP (INSERT/UPDATE)
    '=========================================================
    Private Function SalvaMateriaPrima_Silenzioso() As Boolean
        Dim centroId As Integer = IdCentroCostoSelezionato()

        '✅ Variante senza MessageBox: serve per auto-salvataggio quando aggiungi fornitore
        Try
            Dim descr As String = txtDescrizione.Text.Trim()
            If String.IsNullOrWhiteSpace(descr) Then
                MessageBox.Show("Inserisci la descrizione.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                If _mpId = 0 Then
                    Dim sqlIns As String =
    "INSERT INTO MateriaPrima(" &
    "codice, cod_fornitore, descrizione, desc_fornitore, um, " &
    "peso, min_acquisto, bancale_scatola, giacenza, note, is_active, centro_costo_id" &
    ") VALUES (" &
    "@cod,@cf,@des,@df,@um," &
    "@peso,@min,@ban,@gia,@note,@act,@cc" &
    ");"

                    Using cmd As New SQLiteCommand(sqlIns, conn)
                        cmd.Parameters.AddWithValue("@cod", txtCodice.Text.Trim())
                        cmd.Parameters.AddWithValue("@cf", txtCodFornitore.Text.Trim())
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@df", txtDescFornitore.Text.Trim())
                        cmd.Parameters.AddWithValue("@um", cmbUM.Text)

                        cmd.Parameters.AddWithValue("@peso", Convert.ToDouble(numPeso.Value))
                        cmd.Parameters.AddWithValue("@min", Convert.ToDouble(numMinAcquisto.Value))
                        cmd.Parameters.AddWithValue("@ban", Convert.ToDouble(numBancaleScatola.Value))
                        cmd.Parameters.AddWithValue("@gia", Convert.ToDouble(numGiacenza.Value))

                        cmd.Parameters.AddWithValue("@note", txtNote.Text.Trim())
                        cmd.Parameters.AddWithValue("@act", If(chkAttivo.Checked, 1, 0))
                        cmd.Parameters.AddWithValue("@cc", centroId)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn)
                        _mpId = Convert.ToInt32(cmdId.ExecuteScalar())
                    End Using

                Else
                    Dim sqlUpd As String =
    "UPDATE MateriaPrima SET " &
    "codice=@cod, cod_fornitore=@cf, descrizione=@des, desc_fornitore=@df, um=@um, " &
    "peso=@peso, min_acquisto=@min, bancale_scatola=@ban, giacenza=@gia, note=@note, is_active=@act, " &
    "centro_costo_id=@cc " &
    "WHERE id=@id;"

                    Using cmd As New SQLiteCommand(sqlUpd, conn)
                        cmd.Parameters.AddWithValue("@cod", txtCodice.Text.Trim())
                        cmd.Parameters.AddWithValue("@cf", txtCodFornitore.Text.Trim())
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@df", txtDescFornitore.Text.Trim())
                        cmd.Parameters.AddWithValue("@um", cmbUM.Text)

                        cmd.Parameters.AddWithValue("@peso", Convert.ToDouble(numPeso.Value))
                        cmd.Parameters.AddWithValue("@min", Convert.ToDouble(numMinAcquisto.Value))
                        cmd.Parameters.AddWithValue("@ban", Convert.ToDouble(numBancaleScatola.Value))
                        cmd.Parameters.AddWithValue("@gia", Convert.ToDouble(numGiacenza.Value))

                        cmd.Parameters.AddWithValue("@note", txtNote.Text.Trim())
                        cmd.Parameters.AddWithValue("@act", If(chkAttivo.Checked, 1, 0))
                        cmd.Parameters.AddWithValue("@id", _mpId)
                        cmd.Parameters.AddWithValue("@cc", centroId)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            CaricaListaRicercaMP()
            Return True

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio MP: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    '=========================================================
    ' TREE: salva categorie selezionate per MP
    '=========================================================
    Private Sub SalvaCategorieSelezionate()
        If twCategoriaMP Is Nothing Then Exit Sub
        If _mpId <= 0 Then Exit Sub

        Dim selezionate As New List(Of Integer)
        RaccogliCategorieChecked(twCategoriaMP.Nodes, selezionate)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using tr = conn.BeginTransaction()

                ' 1) svuoto le categorie della MP
                Using cmdDel As New SQLiteCommand(
                "DELETE FROM MateriaPrima_Categorie WHERE mp_id=@mp;", conn, tr)
                    cmdDel.Parameters.AddWithValue("@mp", _mpId)
                    cmdDel.ExecuteNonQuery()
                End Using

                ' 2) reinserisco solo le checked
                Using cmdIns As New SQLiteCommand(
                "INSERT OR IGNORE INTO MateriaPrima_Categorie(mp_id, categoria_id) VALUES(@mp,@cat);",
                conn, tr)

                    Dim pMp = cmdIns.Parameters.Add("@mp", DbType.Int32)
                    Dim pCat = cmdIns.Parameters.Add("@cat", DbType.Int32)

                    For Each idCat In selezionate
                        pMp.Value = _mpId
                        pCat.Value = idCat
                        cmdIns.ExecuteNonQuery()
                    Next
                End Using

                tr.Commit()
            End Using
        End Using
    End Sub
    Private Sub twCategoriaMP_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles twCategoriaMP.AfterCheck
        '✅ evita loop quando spunti da codice (caricamento / ricorsione)
        If _isLoading Then Exit Sub

        _isLoading = True
        Try
            '✅ Propaga la spunta ai figli
            SetCheckChildren(e.Node, e.Node.Checked)

            '✅ (opzionale) Se vuoi: se spunti un figlio -> spunta i padri
            If e.Node.Checked Then SpuntaPadri(e.Node)

        Finally
            _isLoading = False
        End Try

        '✅ Autosalvataggio (solo se MP salvata)
        PianificaSalvataggioCategorie()
    End Sub
    '---------------------------------------------------------
    ' Spunta tutti i padri quando un figlio viene spuntato
    '---------------------------------------------------------
    Private Sub SpuntaPadri(n As TreeNode)
        Dim p = n.Parent
        While p IsNot Nothing
            If Not p.Checked Then p.Checked = True
            p = p.Parent
        End While
    End Sub

    '---------------------------------------------------------
    ' Pianifica salvataggio categorie con debounce
    '---------------------------------------------------------
    Private Sub PianificaSalvataggioCategorie()
        '✅ Non salvare se MP non ancora salvata
        If _mpId <= 0 Then Exit Sub

        _saveCatPending = True
        _timerSaveCat.Stop()
        _timerSaveCat.Start()
    End Sub

    Private Sub TimerSaveCategorie_Tick(sender As Object, e As EventArgs)
        _timerSaveCat.Stop()

        If Not _saveCatPending Then Exit Sub
        _saveCatPending = False

        '✅ Salvo su DB le categorie selezionate
        SalvaCategorieSelezionate()
    End Sub


    Private Sub SetCheckChildren(node As TreeNode, value As Boolean)
        For Each ch As TreeNode In node.Nodes
            ch.Checked = value
            If ch.Nodes.Count > 0 Then SetCheckChildren(ch, value)
        Next
    End Sub

    Private Sub RaccogliCategorieChecked(nodes As TreeNodeCollection, outList As List(Of Integer))
        For Each n As TreeNode In nodes
            If n.Checked AndAlso n.Tag IsNot Nothing Then
                outList.Add(Convert.ToInt32(n.Tag))
            End If
            If n.Nodes.Count > 0 Then
                RaccogliCategorieChecked(n.Nodes, outList)
            End If
        Next
    End Sub


    Private Sub SalvaMateriaPrima()

        BloccaUI_DuranteSalvataggio()

        Try
            If SalvaMateriaPrima_Silenzioso() Then
                MessageBox.Show("Materia Prima salvata!", "OK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)

                CaricaFornitoriMP()
                AssicuraBarcodeMP()
            End If

            SalvaCategorieSelezionate()
            SalvaCompatibilitaSelezionate()

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio: " & ex.Message,
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            ImpostaModalitaBloccata()
        End Try

    End Sub

    Private Sub BloccaUI_DuranteSalvataggio()
        Me.Cursor = Cursors.WaitCursor

        ' Disabilita tutti i controlli
        For Each ctrl As Control In Me.Controls
            If ctrl Is Nothing Then Continue For
            ctrl.Enabled = False
        Next

        ' Disabilita anche tutta la ToolStrip
        Dim ts As ToolStrip = If(tsbNuovo IsNot Nothing, tsbNuovo.GetCurrentParent(), Nothing)
        If ts IsNot Nothing Then
            For Each it As ToolStripItem In ts.Items
                If it Is Nothing Then Continue For
                it.Enabled = False
            Next
        End If

        Application.DoEvents()
    End Sub


    '=========================================================
    ' ELIMINA MP (SOFT)
    '=========================================================
    Private Sub EliminaMateriaPrima()
        If _mpId <= 0 Then Return

        If MessageBox.Show("Vuoi eliminare (disattivare) questa materia prima?", "Conferma",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using cmd As New SQLiteCommand("UPDATE MateriaPrima SET is_active=0 WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@id", _mpId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Materia prima disattivata.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CaricaListaRicercaMP()
            NuovoRecord()

        Catch ex As Exception
            MessageBox.Show("Errore eliminazione MP: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub tsbElimina_Click(sender As Object, e As EventArgs) Handles tsbElimina.Click
        EliminaMateriaPrima()
    End Sub

    Private Sub tsbNuovo_Click(sender As Object, e As EventArgs) Handles tsbNuovo.Click
        SbloccaUI_Completa()
        NuovoRecord()
    End Sub

    '=========================================================
    ' IMMAGINE MP
    '=========================================================
    Private Sub CaricaImmagineMP()
        If picMP Is Nothing Then Exit Sub
        PulisciPicture(picMP)

        Dim cod As String = txtCodice.Text.Trim()
        If String.IsNullOrWhiteSpace(cod) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim folder As String = Path.Combine(baseArchivi, "MP")
        If Not Directory.Exists(folder) Then Exit Sub

        Dim exts() As String = {".png", ".jpg", ".jpeg", ".bmp"}
        For Each ext In exts
            Dim f As String = Path.Combine(folder, cod & ext)
            If File.Exists(f) Then
                Dim bytes = File.ReadAllBytes(f)
                Using ms As New MemoryStream(bytes)
                    picMP.Image = Image.FromStream(ms)
                End Using
                Exit For
            End If
        Next
    End Sub

    Private Sub CaricaBarcodeMP()
        If picBarcode Is Nothing Then Exit Sub
        PulisciPicture(picBarcode)

        Dim cod As String = txtCodice.Text.Trim()
        If String.IsNullOrWhiteSpace(cod) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim folder As String = Path.Combine(baseArchivi, "BARCODE")
        If Not Directory.Exists(folder) Then Exit Sub

        Dim f As String = Path.Combine(folder, cod & ".png")
        If File.Exists(f) Then
            Dim bytes = File.ReadAllBytes(f)
            Using ms As New MemoryStream(bytes)
                picBarcode.Image = Image.FromStream(ms)
            End Using
        End If
    End Sub

    '=========================================================
    ' FORNITORI MP (LISTA)
    '=========================================================
    Private Sub CaricaFornitoriMP()
        If lstFornitori Is Nothing Then Exit Sub
        If lstFornitori.DataSource IsNot Nothing Then lstFornitori.DataSource = Nothing

        lstFornitori.BeginUpdate()
        Try
            lstFornitori.Items.Clear()

            ' blocco eventi checkbox per evitare loop
            _stoCaricandoRiferimento = True
            Try
                chkPrezzoRiferimento.Enabled = False
                chkPrezzoRiferimento.Checked = False
                If Not String.IsNullOrWhiteSpace(_testoChkOriginale) Then
                    chkPrezzoRiferimento.Text = _testoChkOriginale
                End If
            Finally
                _stoCaricandoRiferimento = False
            End Try

            _fornitoreRiferimentoId = 0
            If _mpId <= 0 Then Exit Sub

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                "SELECT f.id, IFNULL(f.codice,'') AS codice, IFNULL(f.ragione_sociale,'') AS ragione_sociale, " &
                "IFNULL(mf.is_riferimento,0) AS is_riferimento " &
                "FROM MateriaPrima_Fornitori mf " &
                "JOIN Fornitori f ON f.id = mf.fornitore_id " &
                "WHERE mf.mp_id=@mp AND IFNULL(mf.is_active,1)=1 AND IFNULL(f.is_active,1)=1 " &
                "ORDER BY f.ragione_sociale;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@mp", _mpId)

                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            Dim id As Integer = CInt(rd("id"))
                            Dim testo As String = rd("codice").ToString() & " - " & rd("ragione_sociale").ToString()
                            lstFornitori.Items.Add(New VoceCombo(id, testo))

                            If Convert.ToInt32(rd("is_riferimento")) = 1 Then
                                _fornitoreRiferimentoId = id
                            End If
                        End While
                    End Using
                End Using
            End Using

            ' selezione: riferimento se esiste, altrimenti primo
            If lstFornitori.Items.Count > 0 Then
                Dim idx As Integer = 0
                If _fornitoreRiferimentoId > 0 Then
                    For i As Integer = 0 To lstFornitori.Items.Count - 1
                        Dim v = TryCast(lstFornitori.Items(i), VoceCombo)
                        If v IsNot Nothing AndAlso v.Id = _fornitoreRiferimentoId Then
                            idx = i
                            Exit For
                        End If
                    Next
                End If
                lstFornitori.SelectedIndex = idx
                chkPrezzoRiferimento.Enabled = True
            End If

        Finally
            lstFornitori.EndUpdate()
            lstFornitori.Invalidate() ' ridisegna verde
        End Try
    End Sub



    Private Sub lstFornitori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstFornitori.SelectedIndexChanged
        If _isLoading Then Return
        CaricaPrezzoDelFornitoreSelezionatoDaLista()
        AggiornaStatoChkPrezzoRiferimentoDaLista()
        AggiornaTestoChkPrezzoRiferimento()
        lstFornitori.Invalidate()
    End Sub
    Private Sub CaricaPrezzoDelFornitoreSelezionatoDaLista()
        If _mpId <= 0 Then Exit Sub

        Dim sel = TryCast(lstFornitori.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
    "SELECT IFNULL(prezzo,0) AS prezzo, IFNULL(codice_profilo,'') AS codice_profilo " &
    "FROM MateriaPrima_Fornitori " &
    "WHERE mp_id=@mp AND fornitore_id=@f AND IFNULL(is_active,1)=1 LIMIT 1;", conn)

                cmd.Parameters.AddWithValue("@mp", _mpId)
                cmd.Parameters.AddWithValue("@f", sel.Id)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        numPrezzoStandard.Value = Convert.ToDecimal(rd("prezzo"))
                        txtCodiceProfilo.Text = rd("codice_profilo").ToString()
                    Else
                        numPrezzoStandard.Value = 0D
                        txtCodiceProfilo.Text = ""
                    End If
                End Using
            End Using
        End Using

        ' aggiorno anche la textbox sopra (facoltativo)
        If txtFornitoreSel IsNot Nothing Then txtFornitoreSel.Text = sel.Nome
        _fornitoreSelId = sel.Id
    End Sub


    Private Sub AggiornaStatoChkPrezzoRiferimentoDaLista()
        If chkPrezzoRiferimento Is Nothing Then Exit Sub

        Dim sel = TryCast(lstFornitori.SelectedItem, VoceCombo)
        _stoCaricandoRiferimento = True
        Try
            If _mpId <= 0 OrElse sel Is Nothing Then
                chkPrezzoRiferimento.Checked = False
                chkPrezzoRiferimento.Enabled = False
                Exit Sub
            End If

            chkPrezzoRiferimento.Enabled = True
            chkPrezzoRiferimento.Checked = (sel.Id = _fornitoreRiferimentoId)
        Finally
            _stoCaricandoRiferimento = False
        End Try
    End Sub

    Private Sub FixIsActiveFornitoriNull()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand("UPDATE Fornitori SET is_active=1 WHERE is_active IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using
            Using cmd As New SQLiteCommand("UPDATE MateriaPrima_Fornitori SET is_active=1 WHERE is_active IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub


    '=========================================================
    ' RICERCA FORNITORE
    '=========================================================
    Private Sub btnFornCerca_Click(sender As Object, e As EventArgs) Handles btnFornCerca.Click

        Dim cfg As New RicercaConfig With {
            .Titolo = "Ricerca Fornitori",
            .SqlBase = "SELECT id, codice, ragione_sociale, piva, email FROM Fornitori WHERE is_active=1",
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

    Private Sub CaricaFornitoreSelezionato(id As Integer)
        _fornitoreSelId = 0
        If txtFornitoreSel IsNot Nothing Then txtFornitoreSel.Text = ""
        If numPrezzoStandard IsNot Nothing Then numPrezzoStandard.Value = 0D

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sqlF As String =
                "SELECT id, IFNULL(codice,'') AS codice, IFNULL(ragione_sociale,'') AS ragione_sociale " &
                "FROM Fornitori WHERE id=@id;"

            Using cmd As New SQLiteCommand(sqlF, conn)
                cmd.Parameters.AddWithValue("@id", id)
                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        _fornitoreSelId = Convert.ToInt32(rd("id"))
                        If txtFornitoreSel IsNot Nothing Then
                            txtFornitoreSel.Text = rd("codice").ToString() & " - " & rd("ragione_sociale").ToString()
                        End If
                    End If
                End Using
            End Using

            ' Se MP salvata -> carico prezzo già inserito
            If _mpId > 0 AndAlso _fornitoreSelId > 0 Then
                Dim sqlP As String =
                    "SELECT IFNULL(prezzo,0) FROM MateriaPrima_Fornitori " &
                    "WHERE mp_id=@mp AND fornitore_id=@f AND is_active=1 LIMIT 1;"

                Using cmd As New SQLiteCommand(sqlP, conn)
                    cmd.Parameters.AddWithValue("@mp", _mpId)
                    cmd.Parameters.AddWithValue("@f", _fornitoreSelId)
                    Dim o = cmd.ExecuteScalar()
                    If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                        numPrezzoStandard.Value = Convert.ToDecimal(o)
                    End If
                End Using
            End If
        End Using
    End Sub

    '=========================================================
    ' ADD FORNITORE (AUTO-SALVA MP SE NUOVA)
    '=========================================================
    Private Sub btnFornAdd_Click(sender As Object, e As EventArgs) Handles btnFornAdd.Click

        '-----------------------------------------
        ' 1) Deve esserci un fornitore selezionato
        '-----------------------------------------
        If _fornitoreSelId <= 0 Then
            MessageBox.Show("Seleziona prima un fornitore con la ricerca.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        '-----------------------------------------
        ' 2) Se MP è nuova -> la salvo prima
        '-----------------------------------------
        If _mpId <= 0 Then
            If Not SalvaMateriaPrima_Silenzioso() Then Exit Sub
        End If

        '-----------------------------------------
        ' 3) Inserisco/riattivo record in tabella ponte
        '-----------------------------------------
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' Evita lock momentanei
                Using pragma As New SQLiteCommand("PRAGMA busy_timeout=5000;", conn)
                    pragma.ExecuteNonQuery()
                End Using

                Using tr = conn.BeginTransaction()

                    ' 3a) Creo la riga se non esiste (is_active=1)
                    Using cmdIns As New SQLiteCommand(
                    "INSERT OR IGNORE INTO MateriaPrima_Fornitori(mp_id, fornitore_id, prezzo, is_active) " &
                    "VALUES(@mp,@f,@pz,1);", conn, tr)

                        cmdIns.Parameters.AddWithValue("@mp", _mpId)
                        cmdIns.Parameters.AddWithValue("@f", _fornitoreSelId)
                        cmdIns.Parameters.AddWithValue("@pz", Convert.ToDouble(numPrezzoStandard.Value))
                        cmdIns.ExecuteNonQuery()
                    End Using

                    ' 3b) Se esisteva già (anche disattiva) -> la riattivo e aggiorno prezzo
                    Using cmdUpd As New SQLiteCommand(
                    "UPDATE MateriaPrima_Fornitori " &
                    "SET is_active=1, prezzo=@pz " &
                    "WHERE mp_id=@mp AND fornitore_id=@f;", conn, tr)

                        cmdUpd.Parameters.AddWithValue("@mp", _mpId)
                        cmdUpd.Parameters.AddWithValue("@f", _fornitoreSelId)
                        cmdUpd.Parameters.AddWithValue("@pz", Convert.ToDouble(numPrezzoStandard.Value))
                        cmdUpd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using

                '-----------------------------------------
                ' 4) DEBUG: verifico che la riga esista davvero
                '    (se qui torna 0 -> tabella ponte "vecchia" o colonne sbagliate)
                '-----------------------------------------
                Using cmdChk As New SQLiteCommand(
                "SELECT COUNT(*) FROM MateriaPrima_Fornitori WHERE mp_id=@mp AND fornitore_id=@f AND IFNULL(is_active,1)=1;", conn)

                    cmdChk.Parameters.AddWithValue("@mp", _mpId)
                    cmdChk.Parameters.AddWithValue("@f", _fornitoreSelId)

                    Dim cnt As Integer = Convert.ToInt32(cmdChk.ExecuteScalar())

                    If cnt = 0 Then
                        MessageBox.Show("ATTENZIONE: il record non risulta salvato nella tabella ponte." & vbCrLf &
                                    "Probabile tabella MateriaPrima_Fornitori creata male in passato." & vbCrLf &
                                    "Serve ricrearla correttamente.",
                                    "Debug", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using

            End Using

            '-----------------------------------------
            ' 5) Aggiorno lista fornitori a video
            '-----------------------------------------
            CaricaFornitoriMP()
            CaricaFornitoreRiferimentoDaDb()
            AggiornaStatoChkPrezzoRiferimentoDaLista()
            ' Se vuoi, seleziono automaticamente il fornitore appena aggiunto in lista
            SelezionaFornitoreInLista(_fornitoreSelId)

            MessageBox.Show("Fornitore aggiunto.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore aggiunta fornitore: " & ex.Message, "Errore",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    '------------------------------------------------------------
    ' Seleziona in lstFornitori il fornitore con quell'ID
    '------------------------------------------------------------
    Private Sub SelezionaFornitoreInLista(fornitoreId As Integer)
        If lstFornitori Is Nothing Then Exit Sub
        If lstFornitori.Items.Count = 0 Then Exit Sub

        For i As Integer = 0 To lstFornitori.Items.Count - 1
            Dim v = TryCast(lstFornitori.Items(i), VoceCombo)
            If v IsNot Nothing AndAlso v.Id = fornitoreId Then
                lstFornitori.SelectedIndex = i
                Exit Sub
            End If
        Next
    End Sub

    Private Sub RicreaTabellaMateriaPrimaFornitori()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) Creo tabella nuova corretta
            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS MateriaPrima_Fornitori_NEW (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT," &
            "mp_id INTEGER NOT NULL," &
            "fornitore_id INTEGER NOT NULL," &
            "prezzo REAL DEFAULT 0," &
            "is_active INTEGER NOT NULL DEFAULT 1," &
            "UNIQUE(mp_id, fornitore_id)" &
            ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) Copio i dati dalla vecchia (se esiste)
            Dim esiste As Boolean = False
            Using cmd As New SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name='MateriaPrima_Fornitori';", conn)
                esiste = (cmd.ExecuteScalar() IsNot Nothing)
            End Using

            If esiste Then
                ' Copia solo le colonne che esistono davvero
                Using cmd As New SQLiteCommand(
                "INSERT OR IGNORE INTO MateriaPrima_Fornitori_NEW(mp_id, fornitore_id, prezzo, is_active) " &
                "SELECT IFNULL(mp_id,0), IFNULL(fornitore_id,0), IFNULL(prezzo,0), IFNULL(is_active,1) " &
                "FROM MateriaPrima_Fornitori;", conn)
                    cmd.ExecuteNonQuery()
                End Using

                ' 3) Elimino la vecchia e rinomino la nuova
                Using cmd As New SQLiteCommand("DROP TABLE MateriaPrima_Fornitori;", conn)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori_NEW RENAME TO MateriaPrima_Fornitori;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                ' se non esiste, rinomino comunque la NEW
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori_NEW RENAME TO MateriaPrima_Fornitori;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        End Using
    End Sub

    '=========================================================
    ' REMOVE FORNITORE
    '=========================================================
    Private Sub btnFornRemove_Click(sender As Object, e As EventArgs) Handles btnFornRemove.Click

        If _mpId <= 0 Then Return

        Dim sel = TryCast(lstFornitori.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            MessageBox.Show("Seleziona un fornitore dalla lista.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Vuoi rimuovere questo fornitore?", "Conferma",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand(
                    "UPDATE MateriaPrima_Fornitori SET is_active=0 " &
                    "WHERE mp_id=@mp AND fornitore_id=@f;", conn)

                    cmd.Parameters.AddWithValue("@mp", _mpId)
                    cmd.Parameters.AddWithValue("@f", sel.Id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            CaricaFornitoriMP()
            lstFornitori.Refresh()
            Application.DoEvents()

            MessageBox.Show("Fornitore rimosso.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore rimozione fornitore: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '=========================================================
    ' SALVA PREZZO FORNITORE (UPDATE)
    '=========================================================
    Private Sub btnSalvaPrezzo_Click(sender As Object, e As EventArgs) Handles btnSalvaPrezzo.Click

        If _mpId <= 0 Then
            MessageBox.Show("Prima salva o carica una Materia Prima.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If _fornitoreSelId <= 0 Then
            MessageBox.Show("Seleziona prima un fornitore con la ricerca.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' Evita lock brevi
                Using pragma As New SQLiteCommand("PRAGMA busy_timeout=5000;", conn)
                    pragma.ExecuteNonQuery()
                End Using

                Using tr = conn.BeginTransaction()

                    ' 1) INSERT se non esiste
                    Using cmdIns As New SQLiteCommand(
                    "INSERT OR IGNORE INTO MateriaPrima_Fornitori " &
                    "(mp_id, fornitore_id, prezzo, codice_profilo, is_active, is_riferimento) " &
                    "VALUES(@mp,@f,@p,@cp,1,0);", conn, tr)

                        cmdIns.Parameters.AddWithValue("@mp", _mpId)
                        cmdIns.Parameters.AddWithValue("@f", _fornitoreSelId)
                        cmdIns.Parameters.AddWithValue("@p", Convert.ToDouble(numPrezzoStandard.Value))
                        cmdIns.Parameters.AddWithValue("@cp", txtCodiceProfilo.Text.Trim())
                        cmdIns.ExecuteNonQuery()
                    End Using

                    ' 2) UPDATE sempre (prezzo + codice nello stesso processo)
                    Using cmdUpd As New SQLiteCommand(
                    "UPDATE MateriaPrima_Fornitori " &
                    "SET prezzo=@p, codice_profilo=@cp, is_active=1 " &
                    "WHERE mp_id=@mp AND fornitore_id=@f;", conn, tr)

                        cmdUpd.Parameters.AddWithValue("@p", Convert.ToDouble(numPrezzoStandard.Value))
                        cmdUpd.Parameters.AddWithValue("@cp", txtCodiceProfilo.Text.Trim())
                        cmdUpd.Parameters.AddWithValue("@mp", _mpId)
                        cmdUpd.Parameters.AddWithValue("@f", _fornitoreSelId)
                        cmdUpd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            MessageBox.Show("Prezzo + Codice profilo salvati!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' ricarico lista
            CaricaFornitoriMP()

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio prezzo: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    '=========================================================
    ' STUB TREE
    '=========================================================

    '=========================================================
    ' TREE: carica CompatibilitaMP dentro twCompatibilita
    '=========================================================
    Private Sub CaricaTreeCompatibilita()
        If twCompatibilita Is Nothing Then Exit Sub

        twCompatibilita.BeginUpdate()
        Try
            twCompatibilita.Nodes.Clear()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim dt As New DataTable()
                Using da As New SQLiteDataAdapter(
                "SELECT id, nome, padre_id, ordine " &
                "FROM CompatibilitaMP " &
                "WHERE IFNULL(is_active,1)=1 " &
                "ORDER BY padre_id, ordine, nome;", conn)
                    da.Fill(dt)
                End Using

                ' padri: padre_id IS NULL
                Dim righePadri = dt.Select("padre_id IS NULL")
                For Each r As DataRow In righePadri
                    Dim nodo As New TreeNode(r("nome").ToString())
                    nodo.Tag = Convert.ToInt32(r("id"))
                    twCompatibilita.Nodes.Add(nodo)

                    AggiungiFigliCompatibilita(nodo, dt)
                Next
            End Using

            twCompatibilita.ExpandAll()

        Finally
            twCompatibilita.EndUpdate()
        End Try
    End Sub

    Private Sub AggiungiFigliCompatibilita(nodoPadre As TreeNode, dt As DataTable)
        Dim padreId As Integer = Convert.ToInt32(nodoPadre.Tag)

        Dim figli = dt.Select("padre_id = " & padreId.ToString())
        For Each r As DataRow In figli
            Dim n As New TreeNode(r("nome").ToString())
            n.Tag = Convert.ToInt32(r("id"))
            nodoPadre.Nodes.Add(n)

            AggiungiFigliCompatibilita(n, dt)
        Next
    End Sub
    '=========================================================
    ' TREE: spunte compatibilità per MP
    '=========================================================
    Private Sub ApplicaSpunteCompatibilitaDaDb()
        If twCompatibilita Is Nothing Then Exit Sub
        If _mpId <= 0 Then Exit Sub

        Dim setComp As New HashSet(Of Integer)()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
            "SELECT compatibilita_id FROM MateriaPrima_Compatibilita WHERE mp_id=@mp;", conn)
                cmd.Parameters.AddWithValue("@mp", _mpId)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        setComp.Add(Convert.ToInt32(rd("compatibilita_id")))
                    End While
                End Using
            End Using
        End Using

        _isLoading = True
        Try
            SetCheckRicorsivoCompat(twCompatibilita.Nodes, setComp)
        Finally
            _isLoading = False
        End Try
    End Sub

    Private Sub SetCheckRicorsivoCompat(nodes As TreeNodeCollection, setComp As HashSet(Of Integer))
        For Each n As TreeNode In nodes
            Dim id As Integer = If(n.Tag Is Nothing, 0, Convert.ToInt32(n.Tag))
            n.Checked = (id > 0 AndAlso setComp.Contains(id))

            If n.Nodes.Count > 0 Then
                SetCheckRicorsivoCompat(n.Nodes, setComp)
            End If
        Next
    End Sub


    '=========================================================
    ' MIGRAZIONE: COLONNE MateriaPrima
    '=========================================================
    Private Sub AssicuraColonneMateriaPrima()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SQLiteCommand("PRAGMA table_info(MateriaPrima);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            If Not cols.Contains("is_active") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN is_active INTEGER DEFAULT 1;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("cod_fornitore") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN cod_fornitore TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("desc_fornitore") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN desc_fornitore TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("um") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN um TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("peso") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN peso REAL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("min_acquisto") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN min_acquisto REAL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("bancale_scatola") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN bancale_scatola REAL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("giacenza") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN giacenza REAL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("note") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN note TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("codice") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN codice TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("descrizione") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN descrizione TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If
            If Not cols.Contains("centro_costo_id") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima ADD COLUMN centro_costo_id INTEGER DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            '✅ FIX IMPORTANTISSIMO: record vecchi con is_active NULL => 1
            Using cmdFix As New SQLiteCommand("UPDATE MateriaPrima SET is_active=1 WHERE is_active IS NULL;", conn)
                cmdFix.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    Private Class VoceCentroCosto
        Public Property Id As Integer
        Public Property Testo As String

        Public Sub New(id As Integer, testo As String)
            Me.Id = id
            Me.Testo = testo
        End Sub

        Public Overrides Function ToString() As String
            Return Testo
        End Function
    End Class


    '=========================================================
    ' TABELLA PONTE MateriaPrima_Fornitori
    '=========================================================
    Private Sub AssicuraTabellaMateriaPrimaFornitori()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS MateriaPrima_Fornitori (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "mp_id INTEGER NOT NULL," &
                "fornitore_id INTEGER NOT NULL," &
                "prezzo REAL DEFAULT 0," &
                "is_active INTEGER NOT NULL DEFAULT 1," &
                "UNIQUE(mp_id, fornitore_id)" &
                ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SQLiteCommand("PRAGMA table_info(MateriaPrima_Fornitori);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            If Not cols.Contains("mp_id") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori ADD COLUMN mp_id INTEGER;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("fornitore_id") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori ADD COLUMN fornitore_id INTEGER;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("prezzo") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori ADD COLUMN prezzo REAL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("is_active") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori ADD COLUMN is_active INTEGER DEFAULT 1;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If
            If Not cols.Contains("is_riferimento") Then
                Using cmd As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori ADD COLUMN is_riferimento INTEGER NOT NULL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If
            If Not cols.Contains("codice_profilo") Then
                Using cmd2 As New SQLiteCommand("ALTER TABLE MateriaPrima_Fornitori ADD COLUMN codice_profilo TEXT;", conn)
                    cmd2.ExecuteNonQuery()
                End Using
            End If

            Using cmdFix2 As New SQLiteCommand("UPDATE MateriaPrima_Fornitori SET codice_profilo='' WHERE codice_profilo IS NULL;", conn)
                cmdFix2.ExecuteNonQuery()
            End Using

            Using cmdFix As New SQLiteCommand("UPDATE MateriaPrima_Fornitori SET is_riferimento=0 WHERE is_riferimento IS NULL;", conn)
                cmdFix.ExecuteNonQuery()
            End Using

        End Using
    End Sub
    '=========================================================
    ' TABELLA PONTE: MateriaPrima_Categorie
    '=========================================================
    Private Sub AssicuraTabellaMateriaPrimaCategorie()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' ✅ Creo tabella ponte se non esiste
            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS MateriaPrima_Categorie (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT," &
            "mp_id INTEGER NOT NULL," &
            "categoria_id INTEGER NOT NULL," &
            "is_active INTEGER NOT NULL DEFAULT 1," &
            "UNIQUE(mp_id, categoria_id)" &
            ");", conn)

                cmd.ExecuteNonQuery()
            End Using

        End Using

    End Sub

    Private Sub CaricaFornitoreRiferimentoDaDb()
        _fornitoreRiferimentoId = 0
        If _mpId <= 0 Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
                "SELECT fornitore_id " &
                "FROM MateriaPrima_Fornitori " &
                "WHERE mp_id=@mp AND IFNULL(is_active,1)=1 AND IFNULL(is_riferimento,0)=1 " &
                "LIMIT 1;", conn)
                cmd.Parameters.AddWithValue("@mp", _mpId)
                Dim o = cmd.ExecuteScalar()
                If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                    _fornitoreRiferimentoId = Convert.ToInt32(o)
                End If
            End Using
        End Using
    End Sub


    Private Sub SalvaFornitoreRiferimento(fornitoreId As Integer, isRif As Boolean)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using pragma As New SQLiteCommand("PRAGMA busy_timeout=5000;", conn)
                pragma.ExecuteNonQuery()
            End Using

            Using tr = conn.BeginTransaction()

                ' Se lo imposto come riferimento -> azzero tutti gli altri di questa MP
                If isRif Then
                    Using cmdOff As New SQLiteCommand(
                    "UPDATE MateriaPrima_Fornitori SET is_riferimento=0 " &
                    "WHERE mp_id=@mp;", conn, tr)
                        cmdOff.Parameters.AddWithValue("@mp", _mpId)
                        cmdOff.ExecuteNonQuery()
                    End Using
                End If

                ' Setto il valore sul fornitore selezionato
                Using cmdOn As New SQLiteCommand(
                "UPDATE MateriaPrima_Fornitori " &
                "SET is_riferimento=@v " &
                "WHERE mp_id=@mp AND fornitore_id=@f;", conn, tr)
                    cmdOn.Parameters.AddWithValue("@v", If(isRif, 1, 0))
                    cmdOn.Parameters.AddWithValue("@mp", _mpId)
                    cmdOn.Parameters.AddWithValue("@f", fornitoreId)
                    cmdOn.ExecuteNonQuery()
                End Using

                tr.Commit()
            End Using
        End Using

        ' aggiorno stato in memoria + UI
        _fornitoreRiferimentoId = If(isRif, fornitoreId, 0)
        AggiornaStatoChkPrezzoRiferimentoDaLista()

    End Sub

    Private Sub chkPrezzoRiferimento_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrezzoRiferimento.CheckedChanged
        ' evita loop quando la checkbox viene cambiata da codice
        If _stoCaricandoRiferimento Then Exit Sub
        If _isLoading Then Exit Sub
        If _mpId <= 0 Then Exit Sub

        Dim sel = TryCast(lstFornitori.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then Exit Sub

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using tr = conn.BeginTransaction()

                    If chkPrezzoRiferimento.Checked Then
                        Using cmdOff As New SQLiteCommand(
                            "UPDATE MateriaPrima_Fornitori SET is_riferimento=0 WHERE mp_id=@mp;", conn, tr)
                            cmdOff.Parameters.AddWithValue("@mp", _mpId)
                            cmdOff.ExecuteNonQuery()
                        End Using
                    End If

                    Using cmdOn As New SQLiteCommand(
                        "UPDATE MateriaPrima_Fornitori SET is_riferimento=@v WHERE mp_id=@mp AND fornitore_id=@f;", conn, tr)
                        cmdOn.Parameters.AddWithValue("@v", If(chkPrezzoRiferimento.Checked, 1, 0))
                        cmdOn.Parameters.AddWithValue("@mp", _mpId)
                        cmdOn.Parameters.AddWithValue("@f", sel.Id)
                        cmdOn.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            ' aggiorno cache id riferimento
            _fornitoreRiferimentoId = If(chkPrezzoRiferimento.Checked, sel.Id, 0)

        Catch ex As Exception
            MessageBox.Show("Errore riferimento: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' ricarico lista senza far riesplodere CheckedChanged
        CaricaFornitoriMP()
    End Sub

    Private Sub lstFornitori_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstFornitori.DrawItem
        If e.Index < 0 Then Exit Sub

        Dim item = TryCast(lstFornitori.Items(e.Index), VoceCombo)
        If item Is Nothing Then Exit Sub

        Dim backColor As Color = Color.White
        Dim foreColor As Color = Color.Black

        ' Se è riferimento -> verde
        If item.Id = _fornitoreRiferimentoId Then
            backColor = Color.LightGreen
        End If

        Dim fontToUse As Font = e.Font
        If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
            fontToUse = New Font(e.Font, FontStyle.Bold)
        End If

        Using bg As New SolidBrush(backColor)
            e.Graphics.FillRectangle(bg, e.Bounds)
        End Using

        Using fg As New SolidBrush(foreColor)
            e.Graphics.DrawString(item.Nome, fontToUse, fg, e.Bounds.Left + 4, e.Bounds.Top + 2)
        End Using
    End Sub
    Private Sub AggiornaTestoChkPrezzoRiferimento()
        If chkPrezzoRiferimento Is Nothing Then Return
        If String.IsNullOrWhiteSpace(_testoChkOriginale) Then _testoChkOriginale = chkPrezzoRiferimento.Text

        Dim sel = TryCast(lstFornitori.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse _mpId <= 0 Then
            chkPrezzoRiferimento.Text = _testoChkOriginale
            Return
        End If

        If chkPrezzoRiferimento.Checked Then
            chkPrezzoRiferimento.Text = $"Fornitore {sel.Nome} come principale"
        Else
            chkPrezzoRiferimento.Text = $"Fornitore {sel.Nome} come principale?"
        End If
    End Sub

    Private Sub btnCompSelezionaTutto_Click(sender As Object, e As EventArgs) Handles btnCompSelezionaTutto.Click
        If twCompatibilita Is Nothing Then Exit Sub

        _isLoading = True
        Try
            CheckAllNodes(twCompatibilita.Nodes, True)
        Finally
            _isLoading = False
        End Try

        If _mpId > 0 Then SalvaCompatibilitaSelezionate()
    End Sub

    Private Sub btnCompPulisci_Click(sender As Object, e As EventArgs) Handles btnCompPulisci.Click
        If twCompatibilita Is Nothing Then Exit Sub

        _isLoading = True
        Try
            CheckAllNodes(twCompatibilita.Nodes, False)
        Finally
            _isLoading = False
        End Try

        If _mpId > 0 Then SalvaCompatibilitaSelezionate()
    End Sub
    Private Sub btnCompAdd_Click(sender As Object, e As EventArgs) Handles btnCompAdd.Click
        If twCompatibilita Is Nothing Then Exit Sub

        Dim nome As String = InputBox("Nome nuova compatibilità:", "Aggiungi compatibilità").Trim()
        If String.IsNullOrWhiteSpace(nome) Then Exit Sub

        Dim padreId As Object = DBNull.Value
        If twCompatibilita.SelectedNode IsNot Nothing AndAlso twCompatibilita.SelectedNode.Tag IsNot Nothing Then
            padreId = Convert.ToInt32(twCompatibilita.SelectedNode.Tag)
        End If

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using tr = conn.BeginTransaction()

                    Dim ordine As Integer = GetNextOrdineCompat(padreId, conn, tr)

                    Using cmd As New SQLiteCommand(
                    "INSERT INTO CompatibilitaMP(nome, padre_id, ordine, is_active) VALUES(@n, @p, @o, 1);",
                    conn, tr)
                        cmd.Parameters.AddWithValue("@n", nome)
                        If padreId Is DBNull.Value Then
                            cmd.Parameters.AddWithValue("@p", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@p", Convert.ToInt32(padreId))
                        End If
                        cmd.Parameters.AddWithValue("@o", ordine)
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            CaricaTreeCompatibilita()

        Catch ex As Exception
            MessageBox.Show("Errore aggiunta compatibilità: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetNextOrdineCompat(padreId As Object, conn As SQLiteConnection, tr As SQLiteTransaction) As Integer
        Dim sql As String =
        "SELECT IFNULL(MAX(ordine),0)+1 FROM CompatibilitaMP WHERE " &
        If(padreId Is DBNull.Value, "padre_id IS NULL", "padre_id=@p") & ";"

        Using cmd As New SQLiteCommand(sql, conn, tr)
            If padreId IsNot DBNull.Value Then cmd.Parameters.AddWithValue("@p", Convert.ToInt32(padreId))
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Private Sub btnCompRemove_Click(sender As Object, e As EventArgs) Handles btnCompRemove.Click
        If twCompatibilita Is Nothing Then Exit Sub
        If twCompatibilita.SelectedNode Is Nothing OrElse twCompatibilita.SelectedNode.Tag Is Nothing Then
            MessageBox.Show("Seleziona una compatibilità nel TreeView.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idComp As Integer = Convert.ToInt32(twCompatibilita.SelectedNode.Tag)
        Dim nome As String = twCompatibilita.SelectedNode.Text

        If MessageBox.Show($"Vuoi rimuovere '{nome}'?", "Conferma",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using tr = conn.BeginTransaction()

                    Using cmd As New SQLiteCommand("UPDATE CompatibilitaMP SET is_active=0 WHERE id=@id;", conn, tr)
                        cmd.Parameters.AddWithValue("@id", idComp)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New SQLiteCommand("DELETE FROM MateriaPrima_Compatibilita WHERE compatibilita_id=@id;", conn, tr)
                        cmd.Parameters.AddWithValue("@id", idComp)
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            CaricaTreeCompatibilita()
            If _mpId > 0 Then ApplicaSpunteCompatibilitaDaDb()

        Catch ex As Exception
            MessageBox.Show("Errore rimozione compatibilità: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnCaricaImg_Click(sender As Object, e As EventArgs) Handles btnCaricaImg.Click

        '✅ STEP 0 — MP deve essere salvata prima
        If _mpId <= 0 Then
            MessageBox.Show("Prima devi salvare la Materia Prima prima di caricare un'immagine.",
                        "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        '✅ STEP 1 — Controllo codice MP
        Dim cod As String = txtCodice.Text.Trim()
        If String.IsNullOrWhiteSpace(cod) Then
            MessageBox.Show("Codice MP mancante.", "Errore")
            Exit Sub
        End If

        '✅ STEP 2 — Scelta file immagine
        Using ofd As New OpenFileDialog()
            ofd.Title = "Seleziona immagine Materia Prima"
            ofd.Filter = "Immagini|*.png;*.jpg;*.jpeg;*.bmp"

            If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub

            Try
                '✅ STEP 3 — Cartella Archivi\MP
                Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
                Dim folder As String = Path.Combine(baseArchivi, "MP")

                If Not Directory.Exists(folder) Then
                    Directory.CreateDirectory(folder)
                End If

                '✅ STEP 4 — File destinazione
                Dim destFile As String = Path.Combine(folder, cod & ".png")

                '✅ STEP 5 — Copia (sovrascrive se già esiste)
                File.Copy(ofd.FileName, destFile, True)

                '✅ STEP 6 — Mostro subito l’immagine
                CaricaImmagineMP()

                MessageBox.Show("Immagine caricata e salvata!", "OK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Errore caricamento immagine: " & ex.Message)
            End Try

        End Using
    End Sub



    Private Sub btnRimuoviImg_Click(sender As Object, e As EventArgs) Handles btnRimuoviImg.Click
        Dim cod As String = txtCodice.Text.Trim()
        If String.IsNullOrWhiteSpace(cod) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim folder As String = Path.Combine(baseArchivi, "MP")
        Dim f As String = Path.Combine(folder, cod & ".png")

        Try
            PulisciPicture(picMP)

            If File.Exists(f) Then File.Delete(f)

            MessageBox.Show("Immagine rimossa.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Errore rimozione immagine: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GeneraBarcodeMP_Salva()
        '✅ MP deve essere salvata prima
        If _mpId <= 0 Then
            MessageBox.Show("Prima devi salvare la Materia Prima prima di generare il barcode.",
                        "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim cod As String = txtCodice.Text.Trim()
        If String.IsNullOrWhiteSpace(cod) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then
            MessageBox.Show("Percorso archivi non configurato.", "Errore",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim folder As String = Path.Combine(baseArchivi, "BARCODE")
        If Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)

        Dim fileOut As String = Path.Combine(folder, cod & ".png")

        '✅ Generatore barcode Code128
        Dim writer As New BarcodeWriter()
        writer.Format = BarcodeFormat.CODE_128
        writer.Options = New EncodingOptions With {
        .Width = 400,
        .Height = 120,
        .Margin = 5,
        .PureBarcode = True
    }

        Dim bmp As Bitmap = writer.Write(cod)

        '✅ Salvo su disco
        bmp.Save(fileOut, Imaging.ImageFormat.Png)
        bmp.Dispose()

        '✅ Ricarico in PictureBox
        CaricaBarcodeMP()
    End Sub

    Private Sub AssicuraBarcodeMP()
        ' Non genero se MP non è salvata
        If _mpId <= 0 Then Exit Sub

        Dim cod As String = txtCodice.Text.Trim()
        If String.IsNullOrWhiteSpace(cod) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim folder As String = Path.Combine(baseArchivi, "BARCODE")
        If Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)

        Dim fileOut As String = Path.Combine(folder, cod & ".png")

        ' Se esiste già, basta ricaricarlo
        If File.Exists(fileOut) Then
            CaricaBarcodeMP()
            Exit Sub
        End If

        ' Generazione CODE_128 con ZXing
        Dim writer As New BarcodeWriter() With {
            .Format = BarcodeFormat.CODE_128,
            .Options = New EncodingOptions With {
                .Width = 400,
                .Height = 120,
                .Margin = 5,
                .PureBarcode = True
            },
            .Renderer = New BitmapRenderer()
        }

        Using bmp As Bitmap = writer.Write(cod)
            bmp.Save(fileOut, Imaging.ImageFormat.Png)
        End Using

        ' Ricarico in PictureBox
        CaricaBarcodeMP()
    End Sub


    '=========================================================
    ' TREE: Carica categorie
    '=========================================================

    '=========================================================
    ' TREE: carica CategorieMP dentro twCategoriaMP (Padre/Figlio)
    '=========================================================
    Private Sub CaricaTreeCategoria()

        If twCategoriaMP Is Nothing Then Exit Sub

        twCategoriaMP.BeginUpdate()
        Try
            twCategoriaMP.Nodes.Clear()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' 1) Leggo tutte le categorie attive
                Dim dt As New DataTable()
                Using da As New SQLiteDataAdapter(
                "SELECT id, nome, padre_id, ordine " &
                "FROM CategorieMP " &
                "WHERE IFNULL(is_active,1)=1 " &
                "ORDER BY padre_id, ordine, nome;", conn)
                    da.Fill(dt)
                End Using

                ' 2) Creo i nodi padre (padre_id NULL)
                Dim righePadri = dt.Select("padre_id IS NULL OR padre_id=0")
                For Each r As DataRow In righePadri
                    Dim nodo As New TreeNode(r("nome").ToString())
                    nodo.Tag = Convert.ToInt32(r("id")) ' salvo ID categoria nel Tag
                    twCategoriaMP.Nodes.Add(nodo)

                    ' 3) Aggiungo figli ricorsivamente
                    AggiungiFigliCategorie(nodo, dt)
                Next
            End Using

            twCategoriaMP.ExpandAll()

        Finally
            twCategoriaMP.EndUpdate()
        End Try

    End Sub

    '=========================================================
    ' HELPERS TREE CHECK
    '=========================================================
    Private Sub CheckAllNodes(nodes As TreeNodeCollection, value As Boolean)
        For Each n As TreeNode In nodes
            n.Checked = value
            If n.Nodes.Count > 0 Then
                CheckAllNodes(n.Nodes, value)
            End If
        Next
    End Sub

    Private Function GetSelectedCategoriaId() As Integer
        If twCategoriaMP Is Nothing Then Return 0
        If twCategoriaMP.SelectedNode Is Nothing Then Return 0
        If twCategoriaMP.SelectedNode.Tag Is Nothing Then Return 0
        Return Convert.ToInt32(twCategoriaMP.SelectedNode.Tag)
    End Function

    Private Function GetSelectedPadreIdForInsert() As Object
        ' Se ho un nodo selezionato -> inserisco come FIGLIO di quel nodo
        ' Se nulla selezionato -> inserisco come PADRE (padre_id = NULL)
        Dim idSel As Integer = GetSelectedCategoriaId()
        If idSel > 0 Then Return idSel
        Return DBNull.Value
    End Function

    Private Function GetNextOrdine(padreId As Object, conn As SQLiteConnection, tr As SQLiteTransaction) As Integer
        Dim sql As String =
        "SELECT IFNULL(MAX(ordine),0)+1 " &
        "FROM CategorieMP " &
        "WHERE " &
        If(padreId Is DBNull.Value, "padre_id IS NULL", "padre_id=@p") & ";"

        Using cmd As New SQLiteCommand(sql, conn, tr)
            If padreId IsNot DBNull.Value Then cmd.Parameters.AddWithValue("@p", Convert.ToInt32(padreId))
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    Private Sub btnCatSelezionaTutto_Click(sender As Object, e As EventArgs) Handles btnCatSelezionaTutto.Click
        If twCategoriaMP Is Nothing Then Exit Sub

        _isLoading = True
        Try
            CheckAllNodes(twCategoriaMP.Nodes, True)
        Finally
            _isLoading = False
        End Try

        ' Se vuoi salvare subito (solo se MP salvata)
        If _mpId > 0 Then
            SalvaCategorieSelezionate()
        End If
    End Sub

    Private Sub btnCatPulisci_Click(sender As Object, e As EventArgs) Handles btnCatPulisci.Click
        If twCategoriaMP Is Nothing Then Exit Sub

        _isLoading = True
        Try
            CheckAllNodes(twCategoriaMP.Nodes, False)
        Finally
            _isLoading = False
        End Try

        ' Se vuoi salvare subito (solo se MP salvata)
        If _mpId > 0 Then
            SalvaCategorieSelezionate()
        End If
    End Sub


    Private Sub btnCatAdd_Click(sender As Object, e As EventArgs) Handles btnCatAdd.Click
        If twCategoriaMP Is Nothing Then Exit Sub

        Dim nome As String = InputBox("Nome nuova categoria:", "Aggiungi categoria").Trim()
        If String.IsNullOrWhiteSpace(nome) Then Exit Sub

        Dim padreId As Object = GetSelectedPadreIdForInsert()

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using tr = conn.BeginTransaction()

                    Dim ordine As Integer = GetNextOrdine(padreId, conn, tr)

                    Using cmd As New SQLiteCommand(
                    "INSERT INTO CategorieMP(nome, padre_id, ordine, is_active) VALUES(@n, @p, @o, 1);",
                    conn, tr)

                        cmd.Parameters.AddWithValue("@n", nome)
                        If padreId Is DBNull.Value Then
                            cmd.Parameters.AddWithValue("@p", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@p", Convert.ToInt32(padreId))
                        End If
                        cmd.Parameters.AddWithValue("@o", ordine)

                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            ' ricarico tree e lo espando
            CaricaTreeCategoria()

        Catch ex As Exception
            MessageBox.Show("Errore aggiunta categoria: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnCatRemove_Click(sender As Object, e As EventArgs) Handles btnCatRemove.Click
        If twCategoriaMP Is Nothing Then Exit Sub

        Dim idCat As Integer = GetSelectedCategoriaId()
        If idCat <= 0 Then
            MessageBox.Show("Seleziona prima una categoria dal TreeView.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim nomeCat As String = twCategoriaMP.SelectedNode.Text

        If MessageBox.Show($"Vuoi rimuovere la categoria '{nomeCat}'?",
                       "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using tr = conn.BeginTransaction()

                    ' 1) Disattivo categoria
                    Using cmd As New SQLiteCommand("UPDATE CategorieMP SET is_active=0 WHERE id=@id;", conn, tr)
                        cmd.Parameters.AddWithValue("@id", idCat)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 2) Elimino collegamenti (opzionale ma consigliato)
                    Using cmd As New SQLiteCommand("DELETE FROM MateriaPrima_Categorie WHERE categoria_id=@id;", conn, tr)
                        cmd.Parameters.AddWithValue("@id", idCat)
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            CaricaTreeCategoria()

            ' se stai lavorando su una MP già caricata, riapplico le spunte
            If _mpId > 0 Then
                ApplicaSpunteCategorieDaDb()
            End If

        Catch ex As Exception
            MessageBox.Show("Errore rimozione categoria: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '---------------------------------------------------------
    ' Aggiunge ricorsivamente i figli (padre_id = nodo.Tag)
    '---------------------------------------------------------
    Private Sub AggiungiFigliCategorie(nodoPadre As TreeNode, dt As DataTable)

        Dim padreId As Integer = Convert.ToInt32(nodoPadre.Tag)

        Dim figli = dt.Select("padre_id = " & padreId.ToString())
        For Each r As DataRow In figli
            Dim n As New TreeNode(r("nome").ToString())
            n.Tag = Convert.ToInt32(r("id"))
            nodoPadre.Nodes.Add(n)

            ' ricorsione
            AggiungiFigliCategorie(n, dt)
        Next

    End Sub
    '=========================================================
    ' BLOCCO/SBLOCCO UI: all'apertura disabilito tutto tranne:
    ' - GroupBox1
    ' - tsbNuovo
    ' - tsbEsci
    '=========================================================
    Private Sub BloccaUI_Iniziale()
        ' Disabilito TUTTO il form
        Me.Enabled = False

        ' Riabilito solo ciò che deve restare utilizzabile
        If GroupBox1 IsNot Nothing Then GroupBox1.Enabled = True
        If tsbNuovo IsNot Nothing Then tsbNuovo.Enabled = True
        If tsbEsci IsNot Nothing Then tsbEsci.Enabled = True

        ' Riabilito il form per non "grigiare" la finestra,
        ' ma lascio disabilitati tutti gli altri controlli.
        Me.Enabled = True

        ' Ora disabilito tutti i controlli figli eccetto gli esclusi
        For Each ctrl As Control In Me.Controls
            If ctrl Is Nothing Then Continue For
            If ctrl Is GroupBox1 Then Continue For
            ctrl.Enabled = False
        Next

        ' ToolStrip: disabilito tutti i pulsanti tranne Nuovo ed Esci
        Dim ts As ToolStrip = Nothing
        If tsbNuovo IsNot Nothing Then ts = tsbNuovo.GetCurrentParent()
        If ts IsNot Nothing Then
            For Each it As ToolStripItem In ts.Items
                If it Is Nothing Then Continue For
                If it Is tsbNuovo OrElse it Is tsbEsci Then
                    it.Enabled = True
                Else
                    it.Enabled = False
                End If
            Next
        End If
    End Sub

    ' (Opzionale) quando vuoi riattivare tutto dopo aver premuto "Nuovo" o caricato una MP
    Private Sub SbloccaUI_Completa()
        ' riabilito tutti i controlli
        For Each ctrl As Control In Me.Controls
            If ctrl Is Nothing Then Continue For
            ctrl.Enabled = True
        Next

        ' ToolStrip: riabilito tutti gli item
        Dim ts As ToolStrip = Nothing
        If tsbNuovo IsNot Nothing Then ts = tsbNuovo.GetCurrentParent()
        If ts IsNot Nothing Then
            For Each it As ToolStripItem In ts.Items
                If it Is Nothing Then Continue For
                it.Enabled = True
            Next
        End If
    End Sub
    '=========================================================
    ' MODALITA' FORM: BLOCCATO (lettura) / MODIFICA (tutto abilitato)
    '=========================================================
    Private Sub ImpostaModalitaBloccata()

        '-------------------------------------------------
        ' 1) Disabilito tutti i controlli tranne GroupBox1
        '    (ma NON la ToolStrip, altrimenti i tasti non si accendono)
        '-------------------------------------------------
        For Each ctrl As Control In Me.Controls
            If ctrl Is Nothing Then Continue For

            If ctrl Is GroupBox1 Then
                ctrl.Enabled = True
            ElseIf TypeOf ctrl Is ToolStrip Then
                ctrl.Enabled = True   '✅ IMPORTANTE: ToolStrip deve restare attiva
            Else
                ctrl.Enabled = False
            End If
        Next

        '-------------------------------------------------
        ' 2) ToolStrip: spengo tutti i pulsanti
        '-------------------------------------------------
        Dim ts As ToolStrip = If(tsbNuovo IsNot Nothing, tsbNuovo.GetCurrentParent(), Nothing)
        If ts IsNot Nothing Then
            ts.Enabled = True '✅ sicurezza

            For Each it As ToolStripItem In ts.Items
                If it Is Nothing Then Continue For
                it.Enabled = False
            Next
        End If

        '-------------------------------------------------
        ' 3) Riaccendo solo quelli consentiti
        '-------------------------------------------------
        If tsbNuovo IsNot Nothing Then tsbNuovo.Enabled = True
        If tsbEsci IsNot Nothing Then tsbEsci.Enabled = True
        If tsbModificare IsNot Nothing Then tsbModificare.Enabled = (_mpId > 0)

        Me.Cursor = Cursors.Default

    End Sub




    Private Sub ImpostaModalitaModifica()
        ' Abilito tutti i controlli
        For Each ctrl As Control In Me.Controls
            If ctrl Is Nothing Then Continue For
            ctrl.Enabled = True
        Next

        ' ToolStrip: abilito tutto (puoi personalizzare)
        Dim ts As ToolStrip = Nothing
        If tsbNuovo IsNot Nothing Then ts = tsbNuovo.GetCurrentParent()

        If ts IsNot Nothing Then
            For Each it As ToolStripItem In ts.Items
                If it Is Nothing Then Continue For
                it.Enabled = True
            Next
        End If
    End Sub

    Private Sub AggiornaTsbModificare()
        If tsbModificare Is Nothing Then Exit Sub
        tsbModificare.Enabled = (_mpId > 0)
    End Sub

    Private Sub tsbModificare_Click(sender As Object, e As EventArgs) Handles tsbModificare.Click
        If _mpId <= 0 Then Exit Sub
        ImpostaModalitaModifica()
    End Sub

    '=========================================================
    ' TABELLA: CompatibilitaMP (gerarchia)
    '=========================================================
    Private Sub AssicuraTabellaCompatibilitaMP()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '=========================================================
            ' 1) Creo tabella compatibilità se non esiste
            '=========================================================
            Using cmd As New SQLiteCommand(
        "CREATE TABLE IF NOT EXISTS CompatibilitaMP (" &
        "id INTEGER PRIMARY KEY AUTOINCREMENT," &
        "padre_id INTEGER NULL," &
        "nome TEXT NOT NULL," &
        "ordine INTEGER NOT NULL DEFAULT 0," &
        "is_active INTEGER NOT NULL DEFAULT 1" &
        ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            '=========================================================
            ' 2) Controllo colonne esistenti (migrazione DB vecchi)
            '=========================================================
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using cmd As New SQLiteCommand("PRAGMA table_info(CompatibilitaMP);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            '=========================================================
            ' 3) Aggiungo eventuali colonne mancanti
            '=========================================================
            If Not cols.Contains("padre_id") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE CompatibilitaMP ADD COLUMN padre_id INTEGER;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("ordine") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE CompatibilitaMP ADD COLUMN ordine INTEGER NOT NULL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("is_active") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE CompatibilitaMP ADD COLUMN is_active INTEGER NOT NULL DEFAULT 1;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            '=========================================================
            ' 4) Fix valori NULL di sicurezza
            '=========================================================
            Using cmd As New SQLiteCommand(
            "UPDATE CompatibilitaMP SET ordine=0 WHERE ordine IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New SQLiteCommand(
            "UPDATE CompatibilitaMP SET is_active=1 WHERE is_active IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using

        End Using
    End Sub


    '=========================================================
    ' TABELLA PONTE: MateriaPrima_Compatibilita
    '=========================================================
    Private Sub AssicuraTabellaMateriaPrimaCompatibilita()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '=========================================================
            ' 1) Creo tabella ponte se non esiste
            '=========================================================
            Using cmd As New SQLiteCommand(
        "CREATE TABLE IF NOT EXISTS MateriaPrima_Compatibilita (" &
        "id INTEGER PRIMARY KEY AUTOINCREMENT," &
        "mp_id INTEGER NOT NULL," &
        "compatibilita_id INTEGER NOT NULL," &
        "UNIQUE(mp_id, compatibilita_id)" &
        ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            '=========================================================
            ' 2) Controllo colonne (migrazione DB vecchi)
            '=========================================================
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Using cmd As New SQLiteCommand("PRAGMA table_info(MateriaPrima_Compatibilita);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            '=========================================================
            ' 3) Aggiungo colonne mancanti
            '=========================================================
            If Not cols.Contains("mp_id") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE MateriaPrima_Compatibilita ADD COLUMN mp_id INTEGER;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("compatibilita_id") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE MateriaPrima_Compatibilita ADD COLUMN compatibilita_id INTEGER;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

        End Using

    End Sub

    Private Sub twCompatibilita_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles twCompatibilita.AfterCheck

        '✅ Evita loop quando spunti da codice (caricamento)
        If _isLoading Then Exit Sub

        _isLoading = True
        Try
            '✅ Propaga check ai figli
            SetCheckChildrenCompat(e.Node, e.Node.Checked)

        Finally
            _isLoading = False
        End Try

        '✅ Salvataggio automatico compatibilità selezionate
        If _mpId > 0 Then
            SalvaCompatibilitaSelezionate()
        End If

    End Sub


    Private Sub SetCheckChildrenCompat(node As TreeNode, value As Boolean)
        For Each ch As TreeNode In node.Nodes
            ch.Checked = value
            If ch.Nodes.Count > 0 Then SetCheckChildrenCompat(ch, value)
        Next
    End Sub

    Private Sub tsbSalva_Click(sender As Object, e As EventArgs) Handles tsbSalva.Click
        SalvaMateriaPrima()
    End Sub
    '=========================================================
    ' TABELLA: MateriaPrima (base)
    '=========================================================
    Private Sub AssicuraTabellaMateriaPrima()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '✅ Crea la tabella base se non esiste
            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS MateriaPrima (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT," &
            "codice TEXT," &
            "descrizione TEXT," &
            "is_active INTEGER NOT NULL DEFAULT 1" &
            ");", conn)

                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    '=========================================================
    ' TABELLA: CentriCosto
    ' Serve per popolare la ComboBox dei centri di costo
    '=========================================================
    Private Sub AssicuraTabellaCentriCosto()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS CentriCosto (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT," &
            "codice TEXT," &
            "nome TEXT NOT NULL," &
            "is_active INTEGER NOT NULL DEFAULT 1" &
            ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            ' Migrazione colonne (se DB vecchio)
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SQLiteCommand("PRAGMA table_info(CentriCosto);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            If Not cols.Contains("codice") Then
                Using cmd As New SQLiteCommand("ALTER TABLE CentriCosto ADD COLUMN codice TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("nome") Then
                Using cmd As New SQLiteCommand("ALTER TABLE CentriCosto ADD COLUMN nome TEXT;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not cols.Contains("is_active") Then
                Using cmd As New SQLiteCommand("ALTER TABLE CentriCosto ADD COLUMN is_active INTEGER NOT NULL DEFAULT 1;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' Fix sicurezza
            Using cmd As New SQLiteCommand("UPDATE CentriCosto SET is_active=1 WHERE is_active IS NULL;", conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class
