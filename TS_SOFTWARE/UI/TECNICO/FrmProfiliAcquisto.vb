Option Strict On
Imports System.Data.SQLite
Imports System.IO
Imports System.Drawing

Public Class FrmProfiliAcquisto
    Private _stoCaricandoListinoFornitore As Boolean = False

    Private _chkPrezzoRiferimentoTestoBase As String = ""

    Private _testoChkOriginale As String = ""
    Private _stoAggiornandoChk As Boolean = False
    Private _stoCaricandoFornitore As Boolean = False
    ' Fornitore che è “prezzo riferimento” per questo profilo
    Private _fornitoreRiferimentoId As Integer = 0

    ' Evita loop quando aggiorno il checkbox da codice
    Private _stoCaricandoRiferimento As Boolean = False

    '=====================================
    ' STATO
    '=====================================
    Private _profiloBaseId As Integer = 0
    Private _stoCaricandoGruppi As Boolean = False

    ' Fornitore selezionato via ricerca
    Private _fornitoreSelId As Integer = 0

    '=====================================
    ' NOTE CONTROLLI (DEVONO ESISTERE NEL FORM)
    '=====================================
    ' NumericUpDown STANDARD: numPrezzoBase, numPrezzo1Lato, numPrezzoBicolore
    ' TextBox STANDARD:       txtCodBase, txtCod1Lato, txtCodBicolore
    '
    ' NumericUpDown FORNITORE: numF_PrezzoBase, numF_Prezzo1Lato, numF_PrezzoBicolore
    ' TextBox FORNITORE:       txtF_CodBase, txtF_Cod1Lato, txtF_CodBicolore
    '
    ' Se i nomi sono diversi, sostituiscili nel codice.

    '=====================================
    ' CLASSI HELPER
    '=====================================
    Private Class VoceGruppo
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

    '=====================================
    ' DB
    '=====================================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    '=====================================
    ' HELPERS DB (tabelle / colonne)
    '=====================================
    ' Controlla se una tabella esiste in SQLite
    Private Function TabellaEsiste(conn As SQLiteConnection, tableName As String) As Boolean
        Using cmd As New SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name=@t;", conn)
            cmd.Parameters.AddWithValue("@t", tableName)
            Dim o = cmd.ExecuteScalar()
            Return (o IsNot Nothing AndAlso o IsNot DBNull.Value)
        End Using
    End Function

    ' Legge elenco colonne di una tabella
    Private Function LeggiColonne(conn As SQLiteConnection, tableName As String) As HashSet(Of String)
        Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using cmd As New SQLiteCommand($"PRAGMA table_info({tableName});", conn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    cols.Add(rd("name").ToString())
                End While
            End Using
        End Using
        Return cols
    End Function

    ' Aggiunge una colonna se manca (colDef è: "Tabella ADD COLUMN NomeTipo")
    Private Sub AddColonnaSeManca(conn As SQLiteConnection, cols As HashSet(Of String), colName As String, colDef As String)
        If cols.Contains(colName) Then Exit Sub
        Using cmd As New SQLiteCommand($"ALTER TABLE {colDef};", conn)
            cmd.ExecuteNonQuery()
        End Using
        cols.Add(colName)
    End Sub

    '=====================================
    ' LOAD
    '=====================================
    Private Sub FrmProfiliAcquisto_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '=====================================
        ' RESET UI FORNITORI
        '=====================================
        lstFornitoriProfilo.Items.Clear()
        txtFornitoreSel.Text = ""
        _fornitoreSelId = 0

        '=====================================
        ' DB: CREA TABELLE + COLONNE (ORDINE CORRETTO)
        '=====================================
        AssicuraTabellaProfiliBase()                 '✅ crea tabella base
        AssicuraColonneProfiliBase()                 '✅ crea/aggiunge colonne mancanti

        AssicuraTabellaProfiliBaseFornitori()        '✅ (MANCAVA) crea tabella fornitori
        AssicuraColonneProfiliBaseFornitori()        '✅ aggiunge colonne mancanti

        AssicuraTabellaCentriCosto()                 '✅ (come hai già aggiunto)

        '=====================================
        ' SETUP COMBO GRUPPI G1-G4
        '=====================================
        SetupComboGruppi()

        ' Carica G1 root
        CaricaLivello(cmbG1, Nothing)

        ' Pulisci livelli successivi
        PulisciCombo(cmbG2)
        PulisciCombo(cmbG3)
        PulisciCombo(cmbG4)

        '=====================================
        ' UM
        '=====================================
        If cmbUM.Items.Count = 0 Then
            cmbUM.Items.AddRange(New Object() {"MT", "PZ", "KG"})
        End If
        If cmbUM.SelectedIndex < 0 Then cmbUM.SelectedIndex = 0

        '=====================================
        ' PICTUREBOX
        '=====================================
        If picProfilo IsNot Nothing Then
            picProfilo.SizeMode = PictureBoxSizeMode.Zoom
            picProfilo.BorderStyle = BorderStyle.FixedSingle
        End If

        '=====================================
        ' NUMERIC: GENERICI
        '=====================================
        If numMinimoAcquisto IsNot Nothing Then
            numMinimoAcquisto.DecimalPlaces = 2
            numMinimoAcquisto.Minimum = 0
            numMinimoAcquisto.Maximum = 1000000D
        End If

        If numBancale IsNot Nothing Then
            numBancale.DecimalPlaces = 0
            numBancale.Minimum = 0
            numBancale.Maximum = 100000D
        End If

        '=====================================
        ' NUMERIC: LISTINO FORNITORE
        '=====================================
        If numF_PrezzoBase IsNot Nothing Then
            numF_PrezzoBase.DecimalPlaces = 2
            numF_PrezzoBase.Minimum = 0
            numF_PrezzoBase.Maximum = 1000000D
        End If

        If numF_Prezzo1Lato IsNot Nothing Then
            numF_Prezzo1Lato.DecimalPlaces = 2
            numF_Prezzo1Lato.Minimum = 0
            numF_Prezzo1Lato.Maximum = 1000000D
        End If

        If numF_PrezzoBicolore IsNot Nothing Then
            numF_PrezzoBicolore.DecimalPlaces = 2
            numF_PrezzoBicolore.Minimum = 0
            numF_PrezzoBicolore.Maximum = 1000000D
        End If

        If txtF_CodBase IsNot Nothing Then txtF_CodBase.MaxLength = 50
        If txtF_Cod1Lato IsNot Nothing Then txtF_Cod1Lato.MaxLength = 50
        If txtF_CodBicolore IsNot Nothing Then txtF_CodBicolore.MaxLength = 50

        '=====================================
        ' CENTRO COSTO
        '=====================================
        CaricaComboCentriCosto()

        '=====================================
        ' IMMAGINE
        '=====================================
        CaricaImmagineProfilo()

        '=====================================
        ' LISTINO FORNITORE: PULIZIA + LISTBOX STYLE
        '=====================================
        PulisciCampiListinoFornitore()

        lstFornitoriProfilo.DrawMode = DrawMode.OwnerDrawFixed
        lstFornitoriProfilo.ItemHeight = 20
        lstFornitoriProfilo.BorderStyle = BorderStyle.FixedSingle

        If chkPrezzoRiferimento IsNot Nothing Then
            _testoChkOriginale = chkPrezzoRiferimento.Text
            chkPrezzoRiferimento.Enabled = False
            chkPrezzoRiferimento.Checked = False
        End If

    End Sub

    '=========================================================
    ' TABELLA: ProfiliBase_Fornitori
    ' Serve per salvare il listino prezzi/codici per fornitore
    '=========================================================
    Private Sub AssicuraTabellaProfiliBaseFornitori()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
            "CREATE TABLE IF NOT EXISTS ProfiliBase_Fornitori (" &
            "id INTEGER PRIMARY KEY AUTOINCREMENT," &
            "profilo_id INTEGER NOT NULL," &
            "fornitore_id INTEGER NOT NULL," &
            "is_active INTEGER NOT NULL DEFAULT 1," &
            "prezzo_base REAL," &
            "prezzo_1lato REAL," &
            "prezzo_bicolore REAL," &
            "codice_base_txt TEXT," &
            "codice_1lato_txt TEXT," &
            "codice_bicolore_txt TEXT," &
            "is_riferimento INTEGER NOT NULL DEFAULT 0," &
            "UNIQUE(profilo_id, fornitore_id)" &
            ");", conn)

                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    '=====================================
    ' SETUP COMBO GRUPPI
    '=====================================
    Private Sub SetupComboGruppi()
        cmbG1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbG2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbG3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbG4.DropDownStyle = ComboBoxStyle.DropDownList

        ' Rimuovo eventuali handler duplicati (per sicurezza)
        RemoveHandler cmbG1.SelectedIndexChanged, AddressOf cmbG1_SelectedIndexChanged
        RemoveHandler cmbG2.SelectedIndexChanged, AddressOf cmbG2_SelectedIndexChanged
        RemoveHandler cmbG3.SelectedIndexChanged, AddressOf cmbG3_SelectedIndexChanged

        ' Aggancio handler
        AddHandler cmbG1.SelectedIndexChanged, AddressOf cmbG1_SelectedIndexChanged
        AddHandler cmbG2.SelectedIndexChanged, AddressOf cmbG2_SelectedIndexChanged
        AddHandler cmbG3.SelectedIndexChanged, AddressOf cmbG3_SelectedIndexChanged
    End Sub

    Private Sub PulisciCombo(cmb As ComboBox)
        cmb.Items.Clear()
        cmb.Items.Add(New VoceGruppo(0, ""))
        cmb.SelectedIndex = 0
        cmb.Enabled = False
    End Sub

    Private Sub CaricaLivello(cmb As ComboBox, padreId As Integer?)
        Try
            _stoCaricandoGruppi = True

            cmb.Items.Clear()
            cmb.Items.Add(New VoceGruppo(0, ""))

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String
                If padreId.HasValue Then
                    sql = "SELECT id, nome FROM GruppiProfili WHERE is_active=1 AND padre_id=@pid ORDER BY ordine, nome;"
                Else
                    sql = "SELECT id, nome FROM GruppiProfili WHERE is_active=1 AND padre_id IS NULL ORDER BY ordine, nome;"
                End If

                Using cmd As New SQLiteCommand(sql, conn)
                    If padreId.HasValue Then cmd.Parameters.AddWithValue("@pid", padreId.Value)

                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            cmb.Items.Add(New VoceGruppo(CInt(rd("id")), rd("nome").ToString()))
                        End While
                    End Using
                End Using
            End Using

            cmb.Enabled = (cmb.Items.Count > 1)

            ' Se c'è almeno un gruppo, seleziono il primo valido
            If cmb.Items.Count > 1 Then
                cmb.SelectedIndex = 1
            Else
                cmb.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Errore caricamento gruppi: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricandoGruppi = False
        End Try
    End Sub

    Private Function IdSelezionato(cmb As ComboBox) As Integer
        Dim v = TryCast(cmb.SelectedItem, VoceGruppo)
        If v Is Nothing Then Return 0
        Return v.Id
    End Function

    Private Sub cmbG1_SelectedIndexChanged(sender As Object, e As EventArgs)
        If _stoCaricandoGruppi Then Return

        Dim id1 As Integer = IdSelezionato(cmbG1)

        PulisciCombo(cmbG2)
        PulisciCombo(cmbG3)
        PulisciCombo(cmbG4)

        If id1 > 0 Then CaricaLivello(cmbG2, id1)
    End Sub

    Private Sub cmbG2_SelectedIndexChanged(sender As Object, e As EventArgs)
        If _stoCaricandoGruppi Then Return

        Dim id2 As Integer = IdSelezionato(cmbG2)

        PulisciCombo(cmbG3)
        PulisciCombo(cmbG4)

        If id2 > 0 Then CaricaLivello(cmbG3, id2)
    End Sub

    Private Sub cmbG3_SelectedIndexChanged(sender As Object, e As EventArgs)
        If _stoCaricandoGruppi Then Return

        Dim id3 As Integer = IdSelezionato(cmbG3)

        PulisciCombo(cmbG4)

        If id3 > 0 Then CaricaLivello(cmbG4, id3)
    End Sub

    Private Function GetGruppoSelezionatoId() As Integer
        Dim id4 = IdSelezionato(cmbG4) : If id4 > 0 Then Return id4
        Dim id3 = IdSelezionato(cmbG3) : If id3 > 0 Then Return id3
        Dim id2 = IdSelezionato(cmbG2) : If id2 > 0 Then Return id2
        Dim id1 = IdSelezionato(cmbG1) : If id1 > 0 Then Return id1
        Return 0
    End Function

    '=====================================
    ' CENTRO COSTO (COMBO)
    '=====================================
    Private Function IdCentroCostoSelezionato() As Integer
        Dim v = TryCast(cmbCentroCosto.SelectedItem, VoceCentroCosto)
        If v Is Nothing Then Return 0
        Return v.Id
    End Function

    Private Sub SelezionaCentroCostoById(id As Integer)
        For i As Integer = 0 To cmbCentroCosto.Items.Count - 1
            Dim v = TryCast(cmbCentroCosto.Items(i), VoceCentroCosto)
            If v IsNot Nothing AndAlso v.Id = id Then
                cmbCentroCosto.SelectedIndex = i
                Exit Sub
            End If
        Next
        cmbCentroCosto.SelectedIndex = 0
    End Sub

    Private Sub CaricaComboCentriCosto()
        cmbCentroCosto.Items.Clear()
        cmbCentroCosto.DropDownStyle = ComboBoxStyle.DropDownList

        cmbCentroCosto.Items.Add(New VoceCentroCosto(0, ""))

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Dim sql As String = "SELECT id, codice, nome FROM CentriCosto WHERE is_active=1 ORDER BY nome;"
            Using cmd As New SQLiteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim id As Integer = CInt(rd("id"))
                        Dim testo As String = rd("codice").ToString() & " - " & rd("nome").ToString()
                        cmbCentroCosto.Items.Add(New VoceCentroCosto(id, testo))
                    End While
                End Using
            End Using
        End Using

        cmbCentroCosto.SelectedIndex = 0
    End Sub

    '=====================================
    ' PREZZI STANDARD - HELPERS
    '=====================================


    '=====================================
    ' SALVA PROFILO
    '=====================================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        Try
            Dim gruppoId As Integer = GetGruppoSelezionatoId()
            If gruppoId <= 0 Then
                MessageBox.Show("Seleziona almeno il gruppo principale (G1).", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim codTec As String = txtCodiceTecnico.Text.Trim()
            Dim codCom As String = txtCodiceCommerciale.Text.Trim()
            Dim descr As String = txtDescrizione.Text.Trim()

            If String.IsNullOrWhiteSpace(descr) Then
                MessageBox.Show("Inserisci una descrizione.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim minimo As Double = Convert.ToDouble(numMinimoAcquisto.Value)
            Dim bancale As Integer = Convert.ToInt32(numBancale.Value)
            Dim centroId As Integer = IdCentroCostoSelezionato()



            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                If _profiloBaseId = 0 Then

                    Dim sqlIns As String =
                        "INSERT INTO ProfiliBase (" &
                        "gruppo_id, codice_tecnico, codice_commerciale, descrizione, um, metri_per_conf, peso_kg_m, minimo_acquisto, bancale, centro_costo_id" &
                        ") VALUES (" &
                        "@gid,@ct,@cc,@des,@um,@mc,@peso,@min,@ban,@ccid" &
                        ");"

                    Using cmd As New SQLiteCommand(sqlIns, conn)
                        cmd.Parameters.AddWithValue("@gid", gruppoId)
                        cmd.Parameters.AddWithValue("@ct", codTec)
                        cmd.Parameters.AddWithValue("@cc", codCom)
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@um", cmbUM.Text)
                        cmd.Parameters.AddWithValue("@mc", Convert.ToDouble(numMetriConf.Value))
                        cmd.Parameters.AddWithValue("@peso", Convert.ToDouble(numPesoKgM.Value))
                        cmd.Parameters.AddWithValue("@min", minimo)
                        cmd.Parameters.AddWithValue("@ban", bancale)
                        cmd.Parameters.AddWithValue("@ccid", centroId)

                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn)
                        _profiloBaseId = CInt(cmdId.ExecuteScalar())
                    End Using

                    MessageBox.Show("Creato profilo!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    Dim sqlUpd As String =
                        "UPDATE ProfiliBase SET " &
                        "gruppo_id=@gid, codice_tecnico=@ct, codice_commerciale=@cc, descrizione=@des, " &
                        "um=@um, metri_per_conf=@mc, peso_kg_m=@peso, minimo_acquisto=@min, bancale=@ban, centro_costo_id=@ccid " &
                        "WHERE id=@id;"

                    Using cmd As New SQLiteCommand(sqlUpd, conn)
                        cmd.Parameters.AddWithValue("@gid", gruppoId)
                        cmd.Parameters.AddWithValue("@ct", codTec)
                        cmd.Parameters.AddWithValue("@cc", codCom)
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@um", cmbUM.Text)
                        cmd.Parameters.AddWithValue("@mc", Convert.ToDouble(numMetriConf.Value))
                        cmd.Parameters.AddWithValue("@peso", Convert.ToDouble(numPesoKgM.Value))
                        cmd.Parameters.AddWithValue("@min", minimo)
                        cmd.Parameters.AddWithValue("@ban", bancale)
                        cmd.Parameters.AddWithValue("@ccid", centroId)

                        cmd.Parameters.AddWithValue("@id", _profiloBaseId)
                        cmd.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Aggiornato profilo!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If

            End Using

            ' Aggiorno UI collegata
            CaricaImmagineProfilo()
            AggiornaListaFornitoriProfilo()

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio profilo: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '=====================================
    ' COLONNE DB (AGGIUNTE NUOVE COLONNE)
    '=====================================
    Private Sub AssicuraColonneProfiliBase()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            If Not TabellaEsiste(conn, "ProfiliBase") Then
                MessageBox.Show("La tabella ProfiliBase non esiste. Creala prima o aggiungi la routine di creazione.", "Errore",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim cols = LeggiColonne(conn, "ProfiliBase")

            AddColonnaSeManca(conn, cols, "gruppo_id", "ProfiliBase ADD COLUMN gruppo_id INTEGER")
            AddColonnaSeManca(conn, cols, "minimo_acquisto", "ProfiliBase ADD COLUMN minimo_acquisto REAL")
            AddColonnaSeManca(conn, cols, "bancale", "ProfiliBase ADD COLUMN bancale INTEGER")
            AddColonnaSeManca(conn, cols, "centro_costo_id", "ProfiliBase ADD COLUMN centro_costo_id INTEGER")

            ' Prezzi standard
            AddColonnaSeManca(conn, cols, "prezzo_base", "ProfiliBase ADD COLUMN prezzo_base REAL")
            AddColonnaSeManca(conn, cols, "prezzo_1lato", "ProfiliBase ADD COLUMN prezzo_1lato REAL")
            AddColonnaSeManca(conn, cols, "prezzo_bicolore", "ProfiliBase ADD COLUMN prezzo_bicolore REAL")

            ' Codici standard (testo libero)
            AddColonnaSeManca(conn, cols, "codice_base_txt", "ProfiliBase ADD COLUMN codice_base_txt TEXT")
            AddColonnaSeManca(conn, cols, "codice_1lato_txt", "ProfiliBase ADD COLUMN codice_1lato_txt TEXT")
            AddColonnaSeManca(conn, cols, "codice_bicolore_txt", "ProfiliBase ADD COLUMN codice_bicolore_txt TEXT")
        End Using
    End Sub

    Private Sub AssicuraColonneProfiliBaseFornitori()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            If Not TabellaEsiste(conn, "ProfiliBase_Fornitori") Then
                MessageBox.Show("La tabella ProfiliBase_Fornitori non esiste. Creala prima o aggiungi la routine di creazione.", "Errore",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim cols = LeggiColonne(conn, "ProfiliBase_Fornitori")

            ' Prezzi per fornitore
            AddColonnaSeManca(conn, cols, "prezzo_base", "ProfiliBase_Fornitori ADD COLUMN prezzo_base REAL")
            AddColonnaSeManca(conn, cols, "prezzo_1lato", "ProfiliBase_Fornitori ADD COLUMN prezzo_1lato REAL")
            AddColonnaSeManca(conn, cols, "prezzo_bicolore", "ProfiliBase_Fornitori ADD COLUMN prezzo_bicolore REAL")

            ' Codici per fornitore
            AddColonnaSeManca(conn, cols, "codice_base_txt", "ProfiliBase_Fornitori ADD COLUMN codice_base_txt TEXT")
            AddColonnaSeManca(conn, cols, "codice_1lato_txt", "ProfiliBase_Fornitori ADD COLUMN codice_1lato_txt TEXT")
            AddColonnaSeManca(conn, cols, "codice_bicolore_txt", "ProfiliBase_Fornitori ADD COLUMN codice_bicolore_txt TEXT")
            ' Dentro AssicuraColonneProfiliBaseFornitori()

            If Not cols.Contains("is_riferimento") Then
                Using cmd As New SQLiteCommand("ALTER TABLE ProfiliBase_Fornitori ADD COLUMN is_riferimento INTEGER NOT NULL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If


        End Using

    End Sub

    '=====================================
    ' IMMAGINE PROFILO (ARCHIVI\BMP)
    '=====================================
    Private Sub CaricaImmagineProfilo()
        If picProfilo Is Nothing Then Exit Sub

        ' Pulisco immagine precedente (evita file lock e memory leak)
        If picProfilo.Image IsNot Nothing Then
            picProfilo.Image.Dispose()
            picProfilo.Image = Nothing
        End If

        Dim codice As String = txtCodiceCommerciale.Text.Trim()
        If String.IsNullOrWhiteSpace(codice) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim cartellaBmp As String = Path.Combine(baseArchivi, "BMP")
        If Not Directory.Exists(cartellaBmp) Then Exit Sub

        Dim estensioni() As String = {".bmp", ".png", ".jpg", ".jpeg"}

        For Each ext In estensioni
            Dim f As String = Path.Combine(cartellaBmp, codice & ext)
            If File.Exists(f) Then
                ' Leggo bytes per non bloccare file sul disco
                Dim bytes = File.ReadAllBytes(f)
                Using ms As New MemoryStream(bytes)
                    picProfilo.Image = Image.FromStream(ms)
                End Using
                Exit For
            End If
        Next
    End Sub

    Private Sub txtCodiceCommerciale_TextChanged(sender As Object, e As EventArgs) Handles txtCodiceCommerciale.TextChanged
        CaricaImmagineProfilo()
    End Sub

    '=====================================
    ' RICERCA PROFILI
    '=====================================
    Private Sub tsbRicerca_Click(sender As Object, e As EventArgs) Handles tsbRicerca.Click

        Dim cfg As New RicercaConfig With {
            .Titolo = "Ricerca Profili",
            .SqlBase =
                "SELECT id, codice_commerciale, codice_tecnico, descrizione, um, " &
                "IFNULL(minimo_acquisto,0) AS minimo_acquisto, IFNULL(bancale,0) AS bancale " &
                "FROM ProfiliBase ",
            .CampoId = "id",
            .CampiRicerca = New List(Of String) From {"codice_commerciale", "codice_tecnico", "descrizione", "um"},
            .CampiVisibili = New Dictionary(Of String, String) From {
                {"codice_commerciale", "Codice Comm."},
                {"codice_tecnico", "Codice Tecnico"},
                {"descrizione", "Descrizione"},
                {"um", "UM"},
                {"minimo_acquisto", "Min. Acquisto"},
                {"bancale", "Bancale"}
            },
            .OrderBy = "descrizione"
        }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then
                CaricaProfiloById(f.SelectedId)
            End If
        End Using

    End Sub

    '=====================================
    ' CARICA PROFILO
    '=====================================
    Private Sub CaricaProfiloById(id As Integer)
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT id, gruppo_id, codice_tecnico, codice_commerciale, descrizione, um, " &
                    "IFNULL(metri_per_conf,0) AS metri_per_conf, IFNULL(peso_kg_m,0) AS peso_kg_m, " &
                    "IFNULL(minimo_acquisto,0) AS minimo_acquisto, IFNULL(bancale,0) AS bancale, " &
                    "IFNULL(centro_costo_id,0) AS centro_costo_id, " &
                    "IFNULL(prezzo_base,0) AS prezzo_base, " &
                    "IFNULL(prezzo_1lato,0) AS prezzo_1lato, " &
                    "IFNULL(prezzo_bicolore,0) AS prezzo_bicolore, " &
                    "IFNULL(codice_base_txt,'') AS codice_base_txt, " &
                    "IFNULL(codice_1lato_txt,'') AS codice_1lato_txt, " &
                    "IFNULL(codice_bicolore_txt,'') AS codice_bicolore_txt " &
                    "FROM ProfiliBase WHERE id=@id;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Profilo non trovato.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If

                        _profiloBaseId = CInt(rd("id"))

                        txtCodiceTecnico.Text = rd("codice_tecnico").ToString()
                        txtCodiceCommerciale.Text = rd("codice_commerciale").ToString()
                        txtDescrizione.Text = rd("descrizione").ToString()

                        Dim um As String = rd("um").ToString()
                        If Not String.IsNullOrWhiteSpace(um) Then cmbUM.Text = um

                        numMetriConf.Value = Convert.ToDecimal(rd("metri_per_conf"))
                        numPesoKgM.Value = Convert.ToDecimal(rd("peso_kg_m"))
                        numMinimoAcquisto.Value = Convert.ToDecimal(rd("minimo_acquisto"))
                        numBancale.Value = Convert.ToDecimal(rd("bancale"))

                        Dim ccid As Integer = Convert.ToInt32(rd("centro_costo_id"))
                        SelezionaCentroCostoById(ccid)



                        ' Gruppi
                        Dim gruppoId As Integer = 0
                        If Not IsDBNull(rd("gruppo_id")) Then gruppoId = Convert.ToInt32(rd("gruppo_id"))
                        If gruppoId > 0 Then SelezionaGerarchiaGruppi(gruppoId)
                    End Using
                End Using
            End Using

            CaricaImmagineProfilo()
            AggiornaListaFornitoriProfilo()

        Catch ex As Exception
            MessageBox.Show("Errore caricamento profilo: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SelezionaGerarchiaGruppi(gruppoId As Integer)
        Try
            _stoCaricandoGruppi = True

            Dim percorso As New List(Of Integer)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim currentId As Integer = gruppoId
                While currentId > 0
                    percorso.Add(currentId)

                    Using cmd As New SQLiteCommand("SELECT padre_id FROM GruppiProfili WHERE id=@id;", conn)
                        cmd.Parameters.AddWithValue("@id", currentId)
                        Dim padreObj = cmd.ExecuteScalar()
                        If padreObj Is Nothing OrElse IsDBNull(padreObj) Then Exit While
                        currentId = Convert.ToInt32(padreObj)
                    End Using
                End While
            End Using

            percorso.Reverse()

            CaricaLivello(cmbG1, Nothing)
            SelezionaComboPerId(cmbG1, percorso, 0)

            PulisciCombo(cmbG2) : PulisciCombo(cmbG3) : PulisciCombo(cmbG4)

            If percorso.Count > 1 Then
                CaricaLivello(cmbG2, IdSelezionato(cmbG1))
                SelezionaComboPerId(cmbG2, percorso, 1)
            End If

            If percorso.Count > 2 Then
                CaricaLivello(cmbG3, IdSelezionato(cmbG2))
                SelezionaComboPerId(cmbG3, percorso, 2)
            End If

            If percorso.Count > 3 Then
                CaricaLivello(cmbG4, IdSelezionato(cmbG3))
                SelezionaComboPerId(cmbG4, percorso, 3)
            End If

        Finally
            _stoCaricandoGruppi = False
        End Try
    End Sub

    Private Sub SelezionaComboPerId(cmb As ComboBox, percorso As List(Of Integer), index As Integer)
        If index < 0 OrElse index >= percorso.Count Then Exit Sub

        Dim targetId As Integer = percorso(index)

        For i As Integer = 0 To cmb.Items.Count - 1
            Dim v = TryCast(cmb.Items(i), VoceGruppo)
            If v IsNot Nothing AndAlso v.Id = targetId Then
                cmb.SelectedIndex = i
                Exit For
            End If
        Next
    End Sub

    '=====================================
    ' FORNITORI PROFILO (RICERCA + ADD/REMOVE)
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

    Private Sub CaricaFornitoreSelezionato(id As Integer)
        _fornitoreSelId = 0
        txtFornitoreSel.Text = ""

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "SELECT id, IFNULL(codice,'') AS codice, IFNULL(ragione_sociale,'') AS ragione_sociale " &
                "FROM Fornitori WHERE id=@id;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", id)
                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        _fornitoreSelId = Convert.ToInt32(rd("id"))
                        txtFornitoreSel.Text = rd("codice").ToString() & " - " & rd("ragione_sociale").ToString()
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnAddFornitore_Click(sender As Object, e As EventArgs) Handles btnAddFornitore.Click

        If _profiloBaseId <= 0 Then
            MessageBox.Show("Prima salva o carica un profilo, poi puoi aggiungere fornitori.", "Attenzione",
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

            ' Creo link (se non esiste) e lo attivo
            Using cmd As New SQLiteCommand(
                "INSERT OR IGNORE INTO ProfiliBase_Fornitori(profilo_id, fornitore_id, is_active) VALUES(@p,@f,1);", conn)
                cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                cmd.Parameters.AddWithValue("@f", _fornitoreSelId)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New SQLiteCommand(
                "UPDATE ProfiliBase_Fornitori SET is_active=1 WHERE profilo_id=@p AND fornitore_id=@f;", conn)
                cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                cmd.Parameters.AddWithValue("@f", _fornitoreSelId)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        AggiornaListaFornitoriProfilo()
    End Sub

    Private Sub btnRemoveFornitore_Click(sender As Object, e As EventArgs) Handles btnRemoveFornitore.Click

        If _profiloBaseId <= 0 Then Return

        Dim sel = TryCast(lstFornitoriProfilo.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            MessageBox.Show("Seleziona un fornitore dalla lista per rimuoverlo.", "Attenzione",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Vuoi rimuovere questo fornitore dal profilo?", "Conferma",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
                "UPDATE ProfiliBase_Fornitori SET is_active=0 WHERE profilo_id=@p AND fornitore_id=@f;", conn)
                cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                cmd.Parameters.AddWithValue("@f", sel.Id)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        AggiornaListaFornitoriProfilo()
    End Sub

    Private Sub AggiornaListaFornitoriProfilo()

        lstFornitoriProfilo.Items.Clear()

        If _profiloBaseId <= 0 Then
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "SELECT f.id, IFNULL(f.codice,'') AS codice, IFNULL(f.ragione_sociale,'') AS ragione_sociale " &
                "FROM ProfiliBase_Fornitori pf " &
                "JOIN Fornitori f ON f.id = pf.fornitore_id " &
                "WHERE pf.profilo_id=@p AND pf.is_active=1 AND f.is_active=1 " &
                "ORDER BY f.ragione_sociale;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim id As Integer = Convert.ToInt32(rd("id"))
                        Dim testo As String = rd("codice").ToString() & " - " & rd("ragione_sociale").ToString()
                        lstFornitoriProfilo.Items.Add(New VoceCombo(id, testo))
                    End While
                End Using
            End Using
        End Using

        If lstFornitoriProfilo.Items.Count = 0 Then
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        ' Carico da DB chi è il riferimento
        CaricaFornitoreRiferimentoDaDb()

        ' Provo a selezionare il fornitore riferimento
        Dim indexRif As Integer = -1
        If _fornitoreRiferimentoId > 0 Then
            For i As Integer = 0 To lstFornitoriProfilo.Items.Count - 1
                Dim v = TryCast(lstFornitoriProfilo.Items(i), VoceCombo)
                If v IsNot Nothing AndAlso v.Id = _fornitoreRiferimentoId Then
                    indexRif = i
                    Exit For
                End If
            Next
        End If

        ' Se trovato → seleziono quello, altrimenti il primo
        If indexRif >= 0 Then
            lstFornitoriProfilo.SelectedIndex = indexRif
        Else
            lstFornitoriProfilo.SelectedIndex = 0
        End If

        ' Ridisegno (verde)
        lstFornitoriProfilo.Invalidate()

        CaricaFornitoreRiferimentoDaDb()
        lstFornitoriProfilo.Invalidate()
    End Sub

    '=====================================
    ' EVENTI: selezione fornitore lista -> carico listino
    '=====================================
    Private Sub lstFornitoriProfilo_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles lstFornitoriProfilo.SelectedIndexChanged
        CaricaListinoFornitoreSelezionato()
        AggiornaTestoChkPrezzoRiferimento()
    End Sub

    '=====================================
    ' CARICA LISTINO FORNITORE SELEZIONATO
    '=====================================
    Private Sub CaricaListinoFornitoreSelezionato()

        ' Se non c’è profilo o non c’è fornitore selezionato, pulisco
        If _profiloBaseId <= 0 Then
            PulisciCampiListinoFornitore()
            chkPrezzoRiferimento.Enabled = False
            If Not String.IsNullOrWhiteSpace(_chkPrezzoRiferimentoTestoBase) Then
                chkPrezzoRiferimento.Text = _chkPrezzoRiferimentoTestoBase
            End If
            Exit Sub
        End If

        Dim sel = TryCast(lstFornitoriProfilo.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            PulisciCampiListinoFornitore()
            chkPrezzoRiferimento.Enabled = False
            If Not String.IsNullOrWhiteSpace(_chkPrezzoRiferimentoTestoBase) Then
                chkPrezzoRiferimento.Text = _chkPrezzoRiferimentoTestoBase
            End If
            Exit Sub
        End If

        Dim fornitoreId As Integer = sel.Id
        Dim nomeFornitore As String = sel.Nome ' es: "FOR-000001 - TITON ..."

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
            "SELECT " &
            "IFNULL(prezzo_base,0) AS prezzo_base, " &
            "IFNULL(prezzo_1lato,0) AS prezzo_1lato, " &
            "IFNULL(prezzo_bicolore,0) AS prezzo_bicolore, " &
            "IFNULL(codice_base_txt,'') AS codice_base_txt, " &
            "IFNULL(codice_1lato_txt,'') AS codice_1lato_txt, " &
            "IFNULL(codice_bicolore_txt,'') AS codice_bicolore_txt, " &
            "IFNULL(is_riferimento,0) AS is_riferimento " &
            "FROM ProfiliBase_Fornitori " &
            "WHERE profilo_id=@p AND fornitore_id=@f AND is_active=1;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                cmd.Parameters.AddWithValue("@f", fornitoreId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then

                        '=========================
                        ' PREZZI
                        '=========================
                        Dim pb As Decimal = Convert.ToDecimal(rd("prezzo_base"))
                        Dim p1 As Decimal = Convert.ToDecimal(rd("prezzo_1lato"))
                        Dim pbi As Decimal = Convert.ToDecimal(rd("prezzo_bicolore"))

                        numF_PrezzoBase.Value = pb
                        numF_Prezzo1Lato.Value = p1
                        numF_PrezzoBicolore.Value = pbi

                        '=========================
                        ' CODICI
                        '=========================
                        txtF_CodBase.Text = rd("codice_base_txt").ToString()
                        txtF_Cod1Lato.Text = rd("codice_1lato_txt").ToString()
                        txtF_CodBicolore.Text = rd("codice_bicolore_txt").ToString()

                        '=========================
                        ' RIFERIMENTO (NO EVENTO!)
                        '=========================
                        Dim rif As Integer = Convert.ToInt32(rd("is_riferimento"))

                        _stoCaricandoListinoFornitore = True
                        Try
                            chkPrezzoRiferimento.Enabled = True
                            chkPrezzoRiferimento.Checked = (rif = 1)
                            AggiornaTestoChkPrezzoRiferimento()
                        Finally
                            _stoCaricandoListinoFornitore = False
                        End Try

                        '=========================
                        ' TESTO CHECKBOX (solo se NON è principale)
                        '=========================
                        If String.IsNullOrWhiteSpace(_chkPrezzoRiferimentoTestoBase) Then
                            _chkPrezzoRiferimentoTestoBase = chkPrezzoRiferimento.Text
                        End If

                        If rif = 1 Then
                            chkPrezzoRiferimento.Text = _chkPrezzoRiferimentoTestoBase
                        Else
                            chkPrezzoRiferimento.Text = "CAMBIA IL FORNITORE PRINCIPALE PER " & nomeFornitore
                        End If

                    Else
                        ' Non c'è record: pulisco campi e disabilito checkbox
                        PulisciCampiListinoFornitore()

                        _stoCaricandoListinoFornitore = True
                        Try
                            chkPrezzoRiferimento.Checked = False
                            chkPrezzoRiferimento.Enabled = False
                        Finally
                            _stoCaricandoListinoFornitore = False
                        End Try

                        If Not String.IsNullOrWhiteSpace(_chkPrezzoRiferimentoTestoBase) Then
                            chkPrezzoRiferimento.Text = _chkPrezzoRiferimentoTestoBase
                        End If
                    End If
                End Using
            End Using
        End Using

    End Sub


    '=====================================
    ' PULIZIA / COPIA LISTINO FORNITORE
    '=====================================
    Private Sub PulisciCampiListinoFornitore()
        If numF_PrezzoBase IsNot Nothing Then numF_PrezzoBase.Value = 0D
        If numF_Prezzo1Lato IsNot Nothing Then numF_Prezzo1Lato.Value = 0D
        If numF_PrezzoBicolore IsNot Nothing Then numF_PrezzoBicolore.Value = 0D

        If txtF_CodBase IsNot Nothing Then txtF_CodBase.Text = ""
        If txtF_Cod1Lato IsNot Nothing Then txtF_Cod1Lato.Text = ""
        If txtF_CodBicolore IsNot Nothing Then txtF_CodBicolore.Text = ""
    End Sub



    '=====================================
    ' SALVA LISTINO FORNITORE
    '=====================================
    Private Sub btnSalvaPrezziFornitore_Click(sender As Object, e As EventArgs) Handles btnSalvaPrezziFornitore.Click

        If _profiloBaseId <= 0 Then
            MessageBox.Show("Prima salva o carica un profilo.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sel = TryCast(lstFornitoriProfilo.SelectedItem, VoceCombo)
        If sel Is Nothing OrElse sel.Id <= 0 Then
            MessageBox.Show("Seleziona un fornitore dalla lista.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim fornitoreId As Integer = sel.Id
        Dim selectedFornitoreId As Integer = fornitoreId
        Dim isRif As Integer = If(chkPrezzoRiferimento.Checked, 1, 0)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()


            ' Aiuta a evitare lock brevi
            Using pragma As New SQLiteCommand("PRAGMA busy_timeout=5000;", conn)
                pragma.ExecuteNonQuery()
            End Using

            Using tr = conn.BeginTransaction()

                ' 1) Se metto questo come riferimento => spengo tutti gli altri dello stesso profilo
                If isRif = 1 Then
                    Using cmdOff As New SQLiteCommand(
                    "UPDATE ProfiliBase_Fornitori SET is_riferimento=0 WHERE profilo_id=@p;", conn, tr)
                        cmdOff.Parameters.AddWithValue("@p", _profiloBaseId)
                        cmdOff.ExecuteNonQuery()
                    End Using
                End If

                ' 2) Provo UPDATE (salvo anche is_riferimento)
                Dim sqlUpd As String =
                "UPDATE ProfiliBase_Fornitori SET " &
                "prezzo_base=@pb, prezzo_1lato=@p1, prezzo_bicolore=@pbi, " &
                "codice_base_txt=@cb, codice_1lato_txt=@c1, codice_bicolore_txt=@cbi, " &
                "is_riferimento=@rif " &
                "WHERE profilo_id=@p AND fornitore_id=@f;"

                Dim cb = txtF_CodBase.Text.Trim()
                Dim c1 = txtF_Cod1Lato.Text.Trim()
                Dim cbi = txtF_CodBicolore.Text.Trim()

                Dim righe As Integer
                Using cmd As New SQLiteCommand(sqlUpd, conn, tr)
                    cmd.Parameters.AddWithValue("@pb", Convert.ToDouble(numF_PrezzoBase.Value))
                    cmd.Parameters.AddWithValue("@p1", Convert.ToDouble(numF_Prezzo1Lato.Value))
                    cmd.Parameters.AddWithValue("@pbi", Convert.ToDouble(numF_PrezzoBicolore.Value))

                    cmd.Parameters.AddWithValue("@cb", If(String.IsNullOrWhiteSpace(cb), CType(DBNull.Value, Object), cb))
                    cmd.Parameters.AddWithValue("@c1", If(String.IsNullOrWhiteSpace(c1), CType(DBNull.Value, Object), c1))
                    cmd.Parameters.AddWithValue("@cbi", If(String.IsNullOrWhiteSpace(cbi), CType(DBNull.Value, Object), cbi))

                    cmd.Parameters.AddWithValue("@rif", isRif)
                    cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                    cmd.Parameters.AddWithValue("@f", fornitoreId)

                    righe = cmd.ExecuteNonQuery()
                End Using

                ' 3) Se non esiste la riga => INSERT (salvo anche is_riferimento)
                If righe = 0 Then
                    Dim sqlIns As String =
                    "INSERT INTO ProfiliBase_Fornitori(" &
                    "profilo_id, fornitore_id, is_active, " &
                    "prezzo_base, prezzo_1lato, prezzo_bicolore, " &
                    "codice_base_txt, codice_1lato_txt, codice_bicolore_txt, " &
                    "is_riferimento) " &
                    "VALUES(@p,@f,1,@pb,@p1,@pbi,@cb,@c1,@cbi,@rif);"

                    Using cmd2 As New SQLiteCommand(sqlIns, conn, tr)
                        cmd2.Parameters.AddWithValue("@p", _profiloBaseId)
                        cmd2.Parameters.AddWithValue("@f", fornitoreId)

                        cmd2.Parameters.AddWithValue("@pb", Convert.ToDouble(numF_PrezzoBase.Value))
                        cmd2.Parameters.AddWithValue("@p1", Convert.ToDouble(numF_Prezzo1Lato.Value))
                        cmd2.Parameters.AddWithValue("@pbi", Convert.ToDouble(numF_PrezzoBicolore.Value))

                        cmd2.Parameters.AddWithValue("@cb", If(String.IsNullOrWhiteSpace(cb), CType(DBNull.Value, Object), cb))
                        cmd2.Parameters.AddWithValue("@c1", If(String.IsNullOrWhiteSpace(c1), CType(DBNull.Value, Object), c1))
                        cmd2.Parameters.AddWithValue("@cbi", If(String.IsNullOrWhiteSpace(cbi), CType(DBNull.Value, Object), cbi))

                        cmd2.Parameters.AddWithValue("@rif", isRif)

                        cmd2.ExecuteNonQuery()
                    End Using
                End If

                tr.Commit()
            End Using
        End Using

        MessageBox.Show("Listino fornitore salvato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
        AggiornaListaFornitoriProfiloESeleziona(selectedFornitoreId)
    End Sub





    Private Sub SalvaFornitoreRiferimento(fornitoreId As Integer, isRif As Boolean)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using tr = conn.BeginTransaction()

                ' Se sto mettendo riferimento = True,
                ' prima azzero tutti gli altri fornitori dello stesso profilo
                If isRif Then
                    Using cmdOff As New SQLiteCommand(
                    "UPDATE ProfiliBase_Fornitori " &
                    "SET is_riferimento=0 " &
                    "WHERE profilo_id=@p;", conn, tr)

                        cmdOff.Parameters.AddWithValue("@p", _profiloBaseId)
                        cmdOff.ExecuteNonQuery()
                    End Using
                End If

                ' Poi setto il valore sul fornitore selezionato
                Using cmdOn As New SQLiteCommand(
                "UPDATE ProfiliBase_Fornitori " &
                "SET is_riferimento=@v " &
                "WHERE profilo_id=@p AND fornitore_id=@f;", conn, tr)

                    cmdOn.Parameters.AddWithValue("@v", If(isRif, 1, 0))
                    cmdOn.Parameters.AddWithValue("@p", _profiloBaseId)
                    cmdOn.Parameters.AddWithValue("@f", fornitoreId)
                    cmdOn.ExecuteNonQuery()
                End Using

                tr.Commit()
            End Using
        End Using

        '========================================
        ' ✅ STEP 4 — AGGIORNO IL FORNITORE VERDE
        '========================================

        If isRif Then
            _fornitoreRiferimentoId = fornitoreId
        Else
            _fornitoreRiferimentoId = 0
        End If

        ' Ridisegna subito la lista (verde aggiornato)
        lstFornitoriProfilo.Invalidate()

    End Sub

    Private Sub lstFornitoriProfilo_DrawItem(sender As Object, e As DrawItemEventArgs) _
    Handles lstFornitoriProfilo.DrawItem

        If e.Index < 0 Then Exit Sub

        Dim item = TryCast(lstFornitoriProfilo.Items(e.Index), VoceCombo)
        If item Is Nothing Then Exit Sub

        Dim testo As String = item.Nome

        '========================
        ' COLORI BASE (NO BLU)
        '========================
        Dim backColor As Color = Color.White
        Dim foreColor As Color = Color.Black

        '========================
        ' SE È RIFERIMENTO → VERDE (ma testo normale)
        '========================
        If item.Id = _fornitoreRiferimentoId Then
            backColor = Color.LightGreen
        End If

        '========================
        ' SE È SELEZIONATO → TESTO BOLD (ma sfondo resta quello sopra)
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



    Private Sub CaricaFornitoreRiferimentoDaDb()
        _fornitoreRiferimentoId = 0
        If _profiloBaseId <= 0 Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
            "SELECT fornitore_id FROM ProfiliBase_Fornitori WHERE profilo_id=@p AND is_active=1 AND IFNULL(is_riferimento,0)=1 LIMIT 1;", conn)
                cmd.Parameters.AddWithValue("@p", _profiloBaseId)
                Dim o = cmd.ExecuteScalar()
                If o IsNot Nothing AndAlso o IsNot DBNull.Value Then
                    _fornitoreRiferimentoId = Convert.ToInt32(o)
                End If
            End Using
        End Using
    End Sub
    Private Sub AggiornaTestoChkPrezzoRiferimento()
        If chkPrezzoRiferimento Is Nothing Then Return

        ' Salvo il testo originale una volta sola
        If String.IsNullOrWhiteSpace(_testoChkOriginale) Then
            _testoChkOriginale = chkPrezzoRiferimento.Text
        End If

        Dim sel = TryCast(lstFornitoriProfilo.SelectedItem, VoceCombo)
        If sel Is Nothing Then
            chkPrezzoRiferimento.Text = _testoChkOriginale
            Return
        End If

        ' ✅ Testo richiesto:
        ' - Se NON è principale -> proposta di cambio
        ' - Se è principale -> conferma che è principale
        If chkPrezzoRiferimento.Checked = False Then
            chkPrezzoRiferimento.Text = $"Fornitore {sel.Nome} come principale?"
        Else
            chkPrezzoRiferimento.Text = $"Fornitore {sel.Nome} come principale"
        End If
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub lblCodiceTecnico_Click(sender As Object, e As EventArgs) Handles lblCodiceTecnico.Click

    End Sub

    '=====================================
    ' REFRESH LISTA FORNITORI + RISELEZIONE
    '=====================================
    Private Sub AggiornaListaFornitoriProfiloESeleziona(fornitoreIdDaSelezionare As Integer)

        If _profiloBaseId <= 0 Then
            lstFornitoriProfilo.Items.Clear()
            PulisciCampiListinoFornitore()
            Exit Sub
        End If

        ' Ricarico lista (la tua routine)
        AggiornaListaFornitoriProfilo()

        ' Provo a riselezionare lo stesso fornitore
        If fornitoreIdDaSelezionare > 0 AndAlso lstFornitoriProfilo.Items.Count > 0 Then
            For i As Integer = 0 To lstFornitoriProfilo.Items.Count - 1
                Dim v = TryCast(lstFornitoriProfilo.Items(i), VoceCombo)
                If v IsNot Nothing AndAlso v.Id = fornitoreIdDaSelezionare Then
                    lstFornitoriProfilo.SelectedIndex = i
                    Exit For
                End If
            Next
        End If

        ' Ridisegno lista (serve per verde)
        lstFornitoriProfilo.Invalidate()

    End Sub

    '=========================================================
    ' TABELLA: ProfiliBase (base)
    ' Serve per salvare i profili di acquisto (anagrafica profilo).
    '=========================================================
    Private Sub AssicuraTabellaProfiliBase()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS ProfiliBase (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "gruppo_id INTEGER," &
                "codice_tecnico TEXT," &
                "codice_commerciale TEXT," &
                "descrizione TEXT NOT NULL," &
                "um TEXT," &
                "metri_per_conf REAL," &
                "peso_kg_m REAL," &
                "minimo_acquisto REAL," &
                "bancale INTEGER," &
                "centro_costo_id INTEGER," &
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
    '=========================================================
    ' TABELLA: ProfiliBase_Fornitori
    ' Serve per salvare il listino prezzi/codici per fornitore
    '=========================================================


End Class
