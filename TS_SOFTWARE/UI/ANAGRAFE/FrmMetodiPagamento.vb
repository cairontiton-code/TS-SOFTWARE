Imports System.Data.SQLite
Imports System.Globalization

Public Class FrmMetodiPagamento

    ' ID corrente (0 = nuovo)
    Private _metodoId As Integer = 0
    Private _ultimoMetodoCaricatoId As Integer = 0
    Public Property MetodoIdDaAprire As Integer = 0

    Private _stoCaricando As Boolean = False

    ' ------------------------------------------------------------
    ' Connessione DB
    ' ------------------------------------------------------------
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    ' ------------------------------------------------------------
    ' LOAD Form
    ' ------------------------------------------------------------
    Private Sub FrmMetodiPagamento_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ✅ 0) Assicura che le tabelle esistano
        AssicuraTabelleMetodiPagamento()

        ' ✅ 1) Setup griglia scaglioni
        SetupDgvScaglioni()

        ' ✅ 2) Carica lista metodi nella griglia principale
        RicaricaListaMetodi()

        ' ✅ 3) Modalità pagamento (hard-coded per ora)
        If cmbModalita.Items.Count = 0 Then
            cmbModalita.Items.AddRange(New Object() {"CONTANTI", "BONIFICO", "RIBA", "ASSEGNO"})
        End If
        cmbModalita.DropDownStyle = ComboBoxStyle.DropDownList

        ' ✅ 4) Se devo aprire un metodo già esistente
        If MetodoIdDaAprire > 0 Then
            CaricaMetodoById(MetodoIdDaAprire)
        Else
            ' ✅ Altrimenti nuovo metodo vuoto
            NuovoMetodo()
        End If

    End Sub


    ' ------------------------------------------------------------
    ' BUTTONS (Nuovo / Salva / Elimina)
    ' ------------------------------------------------------------
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        NuovoMetodo()
    End Sub

    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        SalvaMetodo()
    End Sub

    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        EliminaMetodoSoft()
    End Sub

    ' ------------------------------------------------------------
    ' UI: Scadenza (Immediata / Scaglioni)
    ' ------------------------------------------------------------
    Private Sub rdoScaglioni_CheckedChanged(sender As Object, e As EventArgs) Handles rdoScaglioni.CheckedChanged
        AggiornaUI_Scadenza()
    End Sub

    Private Sub rdoImmediata_CheckedChanged(sender As Object, e As EventArgs) Handles rdoImmediata.CheckedChanged
        AggiornaUI_Scadenza()
    End Sub

    ' Abilita/disabilita la griglia in base alla scelta scadenza
    Private Sub AggiornaUI_Scadenza()
        Dim isScaglioni As Boolean = rdoScaglioni.Checked
        dgvScaglioni.Enabled = isScaglioni
        dgvScaglioni.DefaultCellStyle.BackColor = If(isScaglioni, Color.White, Color.LightGray)
    End Sub

    ' ------------------------------------------------------------
    ' NUOVO / PULISCI
    ' ------------------------------------------------------------
    Private Sub NuovoMetodo()
        _metodoId = 0
        _ultimoMetodoCaricatoId = 0

        PulisciCampi()

        ' Default UI
        If cmbModalita.Items.Count > 0 Then cmbModalita.SelectedIndex = 0
        rdoImmediata.Checked = True
        chkGiaSaldato.Checked = False

        AggiornaUI_Scadenza()
    End Sub

    Private Sub PulisciCampi()
        _stoCaricando = True

        txtNomePagamento.Clear()
        cmbModalita.SelectedIndex = -1
        chkGiaSaldato.Checked = False
        rdoImmediata.Checked = True

        dgvScaglioni.Rows.Clear()

        _stoCaricando = False
    End Sub

    ' ------------------------------------------------------------
    ' SALVA (INSERT/UPDATE + SCAGLIONI)
    ' ------------------------------------------------------------
    Private Sub SalvaMetodo()
        Try
            Dim nome As String = txtNomePagamento.Text.Trim()
            If nome = "" Then
                MessageBox.Show("Inserisci il Nome del metodo pagamento.")
                Return
            End If

            Dim modalita As String = cmbModalita.Text.Trim()
            If modalita = "" Then
                MessageBox.Show("Seleziona la Modalità.")
                Return
            End If

            Dim scadenzaTipo As String = If(rdoScaglioni.Checked, "SCAGLIONI", "IMMEDIATA")
            Dim giaSaldato As Integer = If(chkGiaSaldato.Checked, 1, 0)

            ' Se SCAGLIONI: validazione righe + somma % = 100
            If scadenzaTipo = "SCAGLIONI" Then

                Dim somma As Double = 0
                Dim righeValide As Integer = 0

                For Each row As DataGridViewRow In dgvScaglioni.Rows
                    If row.IsNewRow Then Continue For

                    Dim giorniTxt = If(row.Cells("colGiorni").Value, "").ToString().Trim()
                    Dim percTxt = If(row.Cells("colPercTotale").Value, "").ToString().Trim()

                    ' Se riga vuota totale, la ignoriamo
                    If giorniTxt = "" AndAlso percTxt = "" Then Continue For

                    ' Se parziale, errore
                    If giorniTxt = "" OrElse percTxt = "" Then
                        MessageBox.Show("Negli scaglioni, Giorni e % del Totale non possono essere vuoti.")
                        Return
                    End If

                    Dim giorni As Integer
                    If Not Integer.TryParse(giorniTxt, giorni) OrElse giorni < 0 Then
                        MessageBox.Show("Giorni non valido.")
                        Return
                    End If

                    percTxt = percTxt.Replace(",", ".")
                    Dim perc As Double
                    If Not Double.TryParse(percTxt, NumberStyles.Any, CultureInfo.InvariantCulture, perc) OrElse perc < 0 Then
                        MessageBox.Show("% del Totale non valida.")
                        Return
                    End If

                    somma += perc
                    righeValide += 1
                Next

                If righeValide = 0 Then
                    MessageBox.Show("Inserisci almeno uno scaglione valido.")
                    Return
                End If

                If Math.Abs(somma - 100) > 0.01 Then
                    MessageBox.Show($"La somma delle % deve essere 100. Ora è {somma}.")
                    Return
                End If
            End If

            Dim nowIso As String = DateTime.Now.ToString("s")
            Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using tr = conn.BeginTransaction()
                    Try
                        ' 1) Inserisci / aggiorna testata
                        If _metodoId = 0 Then
                            Dim sqlIns As String =
                                "INSERT INTO MetodiPagamento (nome, modalita, scadenza_tipo, gia_saldato, predefinito, is_active, created_at, created_by) " &
                                "VALUES (@nome, @modalita, @scad, @gs, 0, 1, @cat, @cby);"

                            Using cmd As New SQLiteCommand(sqlIns, conn, tr)
                                cmd.Parameters.AddWithValue("@nome", nome)
                                cmd.Parameters.AddWithValue("@modalita", modalita)
                                cmd.Parameters.AddWithValue("@scad", scadenzaTipo)
                                cmd.Parameters.AddWithValue("@gs", giaSaldato)
                                cmd.Parameters.AddWithValue("@cat", nowIso)
                                cmd.Parameters.AddWithValue("@cby", user)
                                cmd.ExecuteNonQuery()
                            End Using

                            Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn, tr)
                                _metodoId = Convert.ToInt32(cmdId.ExecuteScalar())
                            End Using
                        Else
                            Dim sqlUpd As String =
                                "UPDATE MetodiPagamento SET " &
                                "nome=@nome, modalita=@modalita, scadenza_tipo=@scad, gia_saldato=@gs, " &
                                "updated_at=@uat, updated_by=@uby " &
                                "WHERE id=@id;"

                            Using cmd As New SQLiteCommand(sqlUpd, conn, tr)
                                cmd.Parameters.AddWithValue("@nome", nome)
                                cmd.Parameters.AddWithValue("@modalita", modalita)
                                cmd.Parameters.AddWithValue("@scad", scadenzaTipo)
                                cmd.Parameters.AddWithValue("@gs", giaSaldato)
                                cmd.Parameters.AddWithValue("@uat", nowIso)
                                cmd.Parameters.AddWithValue("@uby", user)
                                cmd.Parameters.AddWithValue("@id", _metodoId)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If

                        ' 2) Sempre: cancella scaglioni vecchi
                        Using cmdDel As New SQLiteCommand("DELETE FROM MetodiPagamento_Scaglioni WHERE metodo_id=@id;", conn, tr)
                            cmdDel.Parameters.AddWithValue("@id", _metodoId)
                            cmdDel.ExecuteNonQuery()
                        End Using

                        ' 3) Se SCAGLIONI: reinserisci scaglioni
                        If scadenzaTipo = "SCAGLIONI" Then

                            ' ✅ IMPORTANTE: qui usiamo "percento" (NOT NULL nel tuo DB)
                            Dim sqlSca As String =
                                "INSERT INTO MetodiPagamento_Scaglioni (metodo_id, giorni, percento, fine_mese, ordine) " &
                                "VALUES (@mid, @g, @p, @fm, @ord);"

                            Dim ordine As Integer = 1

                            For Each row As DataGridViewRow In dgvScaglioni.Rows
                                If row.IsNewRow Then Continue For

                                Dim giorniTxt = If(row.Cells("colGiorni").Value, "").ToString().Trim()
                                Dim percTxt = If(row.Cells("colPercTotale").Value, "").ToString().Trim()

                                ' ignora righe completamente vuote
                                If giorniTxt = "" AndAlso percTxt = "" Then Continue For

                                Dim giorni As Integer = Convert.ToInt32(row.Cells("colGiorni").Value)

                                percTxt = percTxt.Replace(",", ".")
                                Dim perc As Double = Double.Parse(percTxt, CultureInfo.InvariantCulture)

                                Dim fmBool As Boolean = False
                                If row.Cells("colFineMese").Value IsNot Nothing AndAlso row.Cells("colFineMese").Value IsNot DBNull.Value Then
                                    fmBool = Convert.ToBoolean(row.Cells("colFineMese").Value)
                                End If
                                Dim fm As Integer = If(fmBool, 1, 0)

                                Using cmd As New SQLiteCommand(sqlSca, conn, tr)
                                    cmd.Parameters.AddWithValue("@mid", _metodoId)
                                    cmd.Parameters.AddWithValue("@g", giorni)
                                    cmd.Parameters.AddWithValue("@p", perc)      ' <-- percento NOT NULL
                                    cmd.Parameters.AddWithValue("@fm", fm)
                                    cmd.Parameters.AddWithValue("@ord", ordine)
                                    cmd.ExecuteNonQuery()
                                End Using

                                ordine += 1
                            Next
                        End If

                        tr.Commit()
                        RicaricaListaMetodi(_metodoId)

                        _ultimoMetodoCaricatoId = _metodoId
                        MessageBox.Show("Salvato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch
                        tr.Rollback()
                        Throw
                    End Try
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio:" & vbCrLf & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------
    ' CARICA (testata + scaglioni)
    ' ------------------------------------------------------------
    Private Sub CaricaMetodoById(id As Integer)
        Try
            _stoCaricando = True

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' 1) testata
                Using cmd As New SQLiteCommand("SELECT * FROM MetodiPagamento WHERE id=@id AND is_active=1;", conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Metodo non trovato.", "Info")
                            Return
                        End If

                        _metodoId = id
                        _ultimoMetodoCaricatoId = id

                        txtNomePagamento.Text = rd("nome").ToString()
                        cmbModalita.Text = rd("modalita").ToString()
                        chkGiaSaldato.Checked = (Convert.ToInt32(rd("gia_saldato")) = 1)

                        Dim scad As String = rd("scadenza_tipo").ToString().ToUpper()
                        rdoScaglioni.Checked = (scad = "SCAGLIONI")
                        rdoImmediata.Checked = (scad <> "SCAGLIONI")
                    End Using
                End Using

                ' 2) scaglioni
                dgvScaglioni.Rows.Clear()

                ' ✅ IMPORTANTE: leggiamo "percento" (quello che esiste sicuro nel tuo DB)
                Using cmd As New SQLiteCommand(
                    "SELECT giorni, percento, fine_mese FROM MetodiPagamento_Scaglioni WHERE metodo_id=@id ORDER BY ordine, giorni;", conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            Dim g As Integer = Convert.ToInt32(rd("giorni"))
                            Dim p As Double = Convert.ToDouble(rd("percento"))
                            Dim fm As Boolean = (Convert.ToInt32(rd("fine_mese")) = 1)
                            dgvScaglioni.Rows.Add(g, p, fm)
                        End While
                    End Using
                End Using
            End Using

            AggiornaUI_Scadenza()

        Catch ex As Exception
            MessageBox.Show("Errore caricamento:" & vbCrLf & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricando = False
        End Try
    End Sub

    ' ------------------------------------------------------------
    ' ELIMINA (soft delete)
    ' ------------------------------------------------------------
    Private Sub EliminaMetodoSoft()
        Try
            If _metodoId = 0 Then
                MessageBox.Show("Nessun metodo da eliminare.")
                Return
            End If

            Dim ris = MessageBox.Show("Vuoi disattivare questo metodo pagamento?",
                                      "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If ris <> DialogResult.Yes Then Return

            Dim nowIso As String = DateTime.Now.ToString("s")
            Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand("UPDATE MetodiPagamento SET is_active=0, updated_at=@uat, updated_by=@uby WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@uat", nowIso)
                    cmd.Parameters.AddWithValue("@uby", user)
                    cmd.Parameters.AddWithValue("@id", _metodoId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            RicaricaListaMetodi()
            MessageBox.Show("Metodo disattivato.")
            NuovoMetodo()

        Catch ex As Exception
            MessageBox.Show("Errore eliminazione:" & vbCrLf & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------
    ' DGV Setup + Validazione
    ' ------------------------------------------------------------
    Private Sub SetupDgvScaglioni()
        dgvScaglioni.AutoGenerateColumns = False
        dgvScaglioni.Columns.Clear()

        dgvScaglioni.RowHeadersVisible = False
        dgvScaglioni.SelectionMode = DataGridViewSelectionMode.CellSelect
        dgvScaglioni.MultiSelect = False
        dgvScaglioni.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvScaglioni.AllowUserToAddRows = True
        dgvScaglioni.AllowUserToDeleteRows = True

        ' Colonna Giorni
        Dim colGiorni As New DataGridViewTextBoxColumn With {
            .Name = "colGiorni",
            .HeaderText = "Giorni",
            .ValueType = GetType(Integer),
            .FillWeight = 30
        }
        dgvScaglioni.Columns.Add(colGiorni)

        ' Colonna % del totale
        Dim colPerc As New DataGridViewTextBoxColumn With {
            .Name = "colPercTotale",
            .HeaderText = "% del Totale",
            .ValueType = GetType(Double),
            .FillWeight = 40
        }
        dgvScaglioni.Columns.Add(colPerc)

        ' Colonna Fine mese
        Dim colFM As New DataGridViewCheckBoxColumn With {
            .Name = "colFineMese",
            .HeaderText = "Fine Mese?",
            .FillWeight = 30
        }
        dgvScaglioni.Columns.Add(colFM)

        dgvScaglioni.Columns("colFineMese").DefaultCellStyle.NullValue = False
    End Sub

    Private Sub dgvScaglioni_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles dgvScaglioni.CellValidating
        If dgvScaglioni.CurrentCell Is Nothing Then Exit Sub

        Dim colName = dgvScaglioni.Columns(dgvScaglioni.CurrentCell.ColumnIndex).Name
        Dim txt = If(e.FormattedValue, "").ToString().Trim()

        If colName = "colGiorni" AndAlso txt <> "" Then
            Dim v As Integer
            If Not Integer.TryParse(txt, v) OrElse v < 0 Then
                e.Cancel = True
                MessageBox.Show("Inserisci un numero valido per i Giorni (>= 0).")
            End If
        End If

        If colName = "colPercTotale" AndAlso txt <> "" Then
            txt = txt.Replace(",", ".")
            Dim v As Double
            If Not Double.TryParse(txt, NumberStyles.Any, CultureInfo.InvariantCulture, v) OrElse v < 0 Then
                e.Cancel = True
                MessageBox.Show("Inserisci un numero valido per % del Totale (>= 0).")
            End If
        End If
    End Sub

    Private Sub RicaricaListaMetodi(Optional selezionaId As Integer = 0)
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                "SELECT id, nome, predefinito " &
                "FROM MetodiPagamento " &
                "WHERE is_active = 1 " &
                "ORDER BY nome;"

                Using da As New SQLiteDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    dgvMetodi.AutoGenerateColumns = True
                    dgvMetodi.DataSource = dt
                End Using
            End Using

            ' Nascondi ID se vuoi
            If dgvMetodi.Columns.Contains("id") Then
                dgvMetodi.Columns("id").Visible = False
            End If

            ' (opzionale) migliora intestazioni
            If dgvMetodi.Columns.Contains("nome") Then dgvMetodi.Columns("nome").HeaderText = "Nome"
            If dgvMetodi.Columns.Contains("predefinito") Then dgvMetodi.Columns("predefinito").HeaderText = "Predef."

            ' Se richiesto, riseleziona la riga appena salvata
            If selezionaId > 0 AndAlso dgvMetodi.Columns.Contains("id") Then
                For Each r As DataGridViewRow In dgvMetodi.Rows
                    If r.IsNewRow Then Continue For
                    If Convert.ToInt32(r.Cells("id").Value) = selezionaId Then
                        dgvMetodi.ClearSelection()
                        r.Selected = True
                        dgvMetodi.CurrentCell = r.Cells("nome")
                        Exit For
                    End If
                Next
            End If

        Catch ex As Exception
            MessageBox.Show("Errore aggiornamento lista:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvMetodi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMetodi.CellClick
        If e.RowIndex < 0 Then Return
        If dgvMetodi.Rows(e.RowIndex).IsNewRow Then Return

        Dim id As Integer = Convert.ToInt32(dgvMetodi.Rows(e.RowIndex).Cells("id").Value)
        CaricaMetodoById(id)
    End Sub
    ' ------------------------------------------------------------
    ' ASSICURA TABELLE DB (se non esistono le crea)
    ' ------------------------------------------------------------
    Private Sub AssicuraTabelleMetodiPagamento()

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand(conn)

                    ' ✅ Tabella principale MetodiPagamento
                    cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS MetodiPagamento (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nome TEXT NOT NULL,
                    modalita TEXT NOT NULL,
                    scadenza_tipo TEXT NOT NULL,
                    gia_saldato INTEGER DEFAULT 0,
                    predefinito INTEGER DEFAULT 0,
                    is_active INTEGER DEFAULT 1,
                    created_at TEXT,
                    created_by TEXT,
                    updated_at TEXT,
                    updated_by TEXT
                );"
                    cmd.ExecuteNonQuery()

                    ' ✅ Tabella scaglioni collegati
                    cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS MetodiPagamento_Scaglioni (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    metodo_id INTEGER NOT NULL,
                    giorni INTEGER NOT NULL,
                    percento REAL NOT NULL,
                    fine_mese INTEGER DEFAULT 0,
                    ordine INTEGER DEFAULT 1,

                    FOREIGN KEY(metodo_id)
                        REFERENCES MetodiPagamento(id)
                        ON DELETE CASCADE
                );"
                    cmd.ExecuteNonQuery()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore creazione tabelle:" & vbCrLf & ex.Message,
                        "Errore DB", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

End Class
