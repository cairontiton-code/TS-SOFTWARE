Imports System.Data.SQLite
Imports System.Globalization

Public Class FrmCondizioniPagamento

    Private _condizioneId As Integer = 0
    Private _ultimoIdCaricato As Integer = 0
    Public Property CondizioneIdDaAprire As Integer = 0

    ' Tabella in memoria per la griglia Rate
    Private _dtRate As New DataTable()

    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    Private Sub FrmCondizioniPagamento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1) Prepara griglia
        PreparaGrigliaRate()

        ' 2) Apri record o nuovo
        If CondizioneIdDaAprire > 0 Then
            CaricaCondizioneById(CondizioneIdDaAprire)
        Else
            NuovaCondizione()
        End If
    End Sub

    ' ------------------------------------------------------------
    ' PREPARA DGV
    ' ------------------------------------------------------------
    Private Sub PreparaGrigliaRate()
        dgvRate.AllowUserToAddRows = False
        dgvRate.AllowUserToDeleteRows = False
        dgvRate.AutoGenerateColumns = False
        dgvRate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRate.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRate.MultiSelect = False

        dgvRate.Columns.Clear()

        ' Colonna Giorni
        Dim colG As New DataGridViewTextBoxColumn()
        colG.Name = "giorni"
        colG.HeaderText = "Giorni"
        colG.DataPropertyName = "giorni"
        dgvRate.Columns.Add(colG)

        ' Colonna Percentuale
        Dim colP As New DataGridViewTextBoxColumn()
        colP.Name = "percentuale"
        colP.HeaderText = "Percentuale"
        colP.DataPropertyName = "percentuale"
        dgvRate.Columns.Add(colP)

        ' DataTable per binding
        _dtRate = New DataTable()
        _dtRate.Columns.Add("giorni", GetType(Integer))
        _dtRate.Columns.Add("percentuale", GetType(Double))

        dgvRate.DataSource = _dtRate
    End Sub

    ' ------------------------------------------------------------
    ' NUOVO / PULISCI
    ' ------------------------------------------------------------
    Private Sub NuovaCondizione()
        _condizioneId = 0
        _ultimoIdCaricato = 0

        txtCodice.Clear()
        txtDescrizione.Clear()
        chkAttivo.Checked = True

        _dtRate.Rows.Clear()

        ' Default: 1 rata 100% a 0 giorni? (meglio vuota)
        ' Qui la lascio vuota così scegli tu.
    End Sub

    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        NuovaCondizione()
    End Sub

    ' ------------------------------------------------------------
    ' AGGIUNGI / RIMUOVI RATA
    ' ------------------------------------------------------------
    Private Sub btnAggiungiRata_Click(sender As Object, e As EventArgs) Handles btnAggiungiRata.Click
        _dtRate.Rows.Add(30, 100) ' valore base
    End Sub

    Private Sub btnRimuoviRata_Click(sender As Object, e As EventArgs) Handles btnRimuoviRata.Click
        If dgvRate.CurrentRow Is Nothing Then Return
        dgvRate.Rows.Remove(dgvRate.CurrentRow)
    End Sub

    ' ------------------------------------------------------------
    ' VALIDAZIONI
    ' ------------------------------------------------------------
    Private Function Valida() As Boolean
        Dim codice As String = txtCodice.Text.Trim()
        Dim descr As String = txtDescrizione.Text.Trim()

        If codice = "" Then
            MessageBox.Show("Inserisci il codice.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If descr = "" Then
            MessageBox.Show("Inserisci la descrizione.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If _dtRate.Rows.Count = 0 Then
            MessageBox.Show("Inserisci almeno una rata.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim somma As Double = 0

        For i As Integer = 0 To _dtRate.Rows.Count - 1
            Dim g As Integer = Convert.ToInt32(_dtRate.Rows(i)("giorni"))
            Dim p As Double = Convert.ToDouble(_dtRate.Rows(i)("percentuale"))

            If g <= 0 Then
                MessageBox.Show($"Rata {i + 1}: Giorni deve essere > 0.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            If p <= 0 Then
                MessageBox.Show($"Rata {i + 1}: Percentuale deve essere > 0.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            somma += p
        Next

        ' tolleranza per decimali
        If Math.Abs(somma - 100) > 0.01 Then
            MessageBox.Show($"La somma delle percentuali deve essere 100. Attuale: {somma.ToString("0.##", CultureInfo.InvariantCulture)}",
                            "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    ' ------------------------------------------------------------
    ' SALVA (INSERT/UPDATE)
    ' ------------------------------------------------------------
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        Salva()
    End Sub

    Private Sub Salva()
        If Not Valida() Then Exit Sub

        Dim codice As String = txtCodice.Text.Trim()
        Dim descr As String = txtDescrizione.Text.Trim()
        Dim attivo As Integer = If(chkAttivo.Checked, 1, 0)

        Dim nowIso As String = DateTime.Now.ToString("s")
        Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using tr = conn.BeginTransaction()

                If _condizioneId = 0 Then
                    ' INSERT testata
                    Dim sqlIns As String =
                        "INSERT INTO CondizioniPagamento (codice, descrizione, is_active, created_at, created_by) " &
                        "VALUES (@cod, @des, @act, @cat, @cby);"

                    Using cmd As New SQLiteCommand(sqlIns, conn, tr)
                        cmd.Parameters.AddWithValue("@cod", codice)
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@act", attivo)
                        cmd.Parameters.AddWithValue("@cat", nowIso)
                        cmd.Parameters.AddWithValue("@cby", user)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn, tr)
                        _condizioneId = Convert.ToInt32(cmdId.ExecuteScalar())
                    End Using

                Else
                    ' UPDATE testata
                    Dim sqlUpd As String =
                        "UPDATE CondizioniPagamento SET " &
                        "codice=@cod, descrizione=@des, is_active=@act, " &
                        "updated_at=@uat, updated_by=@uby " &
                        "WHERE id=@id;"

                    Using cmd As New SQLiteCommand(sqlUpd, conn, tr)
                        cmd.Parameters.AddWithValue("@cod", codice)
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@act", attivo)
                        cmd.Parameters.AddWithValue("@uat", nowIso)
                        cmd.Parameters.AddWithValue("@uby", user)
                        cmd.Parameters.AddWithValue("@id", _condizioneId)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Elimina rate vecchie e reinserisce
                    Using cmdDel As New SQLiteCommand("DELETE FROM CondizioniPagamentoRate WHERE condizione_id=@id;", conn, tr)
                        cmdDel.Parameters.AddWithValue("@id", _condizioneId)
                        cmdDel.ExecuteNonQuery()
                    End Using
                End If

                ' INSERT rate
                Dim sqlRate As String =
                    "INSERT INTO CondizioniPagamentoRate (condizione_id, giorni, percentuale, ordine) " &
                    "VALUES (@cid, @g, @p, @ord);"

                For i As Integer = 0 To _dtRate.Rows.Count - 1
                    Using cmdR As New SQLiteCommand(sqlRate, conn, tr)
                        cmdR.Parameters.AddWithValue("@cid", _condizioneId)
                        cmdR.Parameters.AddWithValue("@g", Convert.ToInt32(_dtRate.Rows(i)("giorni")))
                        cmdR.Parameters.AddWithValue("@p", Convert.ToDouble(_dtRate.Rows(i)("percentuale")))
                        cmdR.Parameters.AddWithValue("@ord", i + 1)
                        cmdR.ExecuteNonQuery()
                    End Using
                Next

                tr.Commit()
            End Using
        End Using

        _ultimoIdCaricato = _condizioneId
        MessageBox.Show("Salvato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ------------------------------------------------------------
    ' CARICA
    ' ------------------------------------------------------------
    Public Sub CaricaCondizioneById(id As Integer)
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' Testata
                Using cmd As New SQLiteCommand("SELECT * FROM CondizioniPagamento WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Record non trovato.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        _condizioneId = id
                        _ultimoIdCaricato = id

                        txtCodice.Text = rd("codice").ToString()
                        txtDescrizione.Text = rd("descrizione").ToString()
                        chkAttivo.Checked = (Convert.ToInt32(rd("is_active")) = 1)
                    End Using
                End Using

                ' Rate
                _dtRate.Rows.Clear()
                Using cmdR As New SQLiteCommand(
                    "SELECT giorni, percentuale FROM CondizioniPagamentoRate WHERE condizione_id=@id ORDER BY ordine;", conn)
                    cmdR.Parameters.AddWithValue("@id", id)
                    Using rd = cmdR.ExecuteReader()
                        While rd.Read()
                            Dim g As Integer = Convert.ToInt32(rd("giorni"))
                            Dim p As Double = Convert.ToDouble(rd("percentuale"))
                            _dtRate.Rows.Add(g, p)
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore caricamento:" & vbCrLf & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------
    ' ELIMINA (soft)
    ' ------------------------------------------------------------
    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If _condizioneId = 0 Then Return

        Dim ris = MessageBox.Show("Vuoi disattivare questa condizione?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ris <> DialogResult.Yes Then Return

        Dim nowIso As String = DateTime.Now.ToString("s")
        Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
                "UPDATE CondizioniPagamento SET is_active=0, updated_at=@uat, updated_by=@uby WHERE id=@id;", conn)
                cmd.Parameters.AddWithValue("@uat", nowIso)
                cmd.Parameters.AddWithValue("@uby", user)
                cmd.Parameters.AddWithValue("@id", _condizioneId)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Condizione disattivata.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
        NuovaCondizione()
    End Sub

End Class
