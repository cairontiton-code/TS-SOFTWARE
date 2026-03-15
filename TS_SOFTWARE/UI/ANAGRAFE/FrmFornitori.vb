Imports System.Data.SQLite
Imports System.Collections.Generic
Imports System.Globalization

Public Class FrmFornitori

    ' =========================
    ' NOTE IMPORTANTI
    ' =========================
    ' Tabella: Fornitori
    ' Soft delete: is_active = 0
    ' Lookup CAP: tabella CapItalia (cap, comune, provincia, regione)
    ' Pagamenti: tabella MetodiPagamento (id, nome, is_active)
    ' Agenti: tabella Agenti (id, nome, cognome, ragione_sociale, is_active)
    ' Salva l'agente selezionato in Fornitori.agente_id

    Private _fornitoreId As Integer = 0
    Private _ultimoFornitoreCaricatoId As Integer = 0
    Public Property FornitoreIdDaAprire As Integer = 0

    Private ReadOnly _capTimer As New Timer()
    Private _stoCaricando As Boolean = False

    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    ' =========================
    ' LOAD
    ' =========================
    Private Sub FrmFornitori_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AssicuraTabelleFornitori()
        ' Permessi: Admin oppure Anagrafe oppure Acquisti
        If Not SessioneUtente.IsAdmin AndAlso
           Not SessioneUtente.HaRuolo("ANAGRAFE") AndAlso
           Not SessioneUtente.HaRuolo("ACQUISTI") Then
            MessageBox.Show("Accesso negato.", "Permessi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        ' Combo Tipo Fornitore
        cmbTipoFornitore.DropDownStyle = ComboBoxStyle.DropDownList
        If cmbTipoFornitore.Items.Count = 0 Then
            cmbTipoFornitore.Items.AddRange(New Object() {"AZIENDA", "PRIVATO", "ESTERO"})
        End If
        If cmbTipoFornitore.SelectedIndex < 0 Then cmbTipoFornitore.SelectedIndex = 0

        ' Combo città
        cmbCitta.DropDownStyle = ComboBoxStyle.DropDownList

        ' Combo agente
        If cmbAgente IsNot Nothing Then cmbAgente.DropDownStyle = ComboBoxStyle.DropDownList

        ' Combo pagamento
        If cmbPagamento IsNot Nothing Then cmbPagamento.DropDownStyle = ComboBoxStyle.DropDownList

        AggiornaCampiPerTipo()

        ' Timer CAP
        _capTimer.Interval = 350
        AddHandler _capTimer.Tick, AddressOf CapTimer_Tick

        ' Apri record o nuovo
        If FornitoreIdDaAprire > 0 Then
            CaricaFornitoreById(FornitoreIdDaAprire)
        Else
            NuovoFornitore()
        End If

    End Sub

    Private Sub cmbTipoFornitore_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoFornitore.SelectedIndexChanged
        AggiornaCampiPerTipo()
    End Sub

    Private Sub AggiornaCampiPerTipo()
        Dim tipo As String = If(cmbTipoFornitore.SelectedItem, "").ToString().Trim().ToUpper()

        Dim isPrivato As Boolean = (tipo = "PRIVATO")
        Dim isAzienda As Boolean = (tipo = "AZIENDA")

        txtNome.Enabled = isPrivato
        txtCognome.Enabled = isPrivato

        txtRagioneSociale.Enabled = isAzienda
        txtPiva.Enabled = isAzienda
        txtReferente.Enabled = isAzienda

        txtCodiceFiscale.Enabled = True

        Dim isEstero As Boolean = (tipo = "ESTERO")
        txtSDI.Enabled = Not isEstero
        txtPEC.Enabled = Not isEstero
    End Sub

    ' =========================
    ' TOOLSTRIP
    ' =========================
    Private Sub tsbNuovo_Click(sender As Object, e As EventArgs) Handles tsbNuovo.Click
        NuovoFornitore()
    End Sub

    Private Sub tsbSalva_Click(sender As Object, e As EventArgs) Handles tsbSalva.Click
        SalvaFornitore()
    End Sub

    Private Sub tsbAnnulla_Click(sender As Object, e As EventArgs) Handles tsbAnnulla.Click
        If _ultimoFornitoreCaricatoId > 0 Then
            CaricaFornitoreById(_ultimoFornitoreCaricatoId)
        Else
            NuovoFornitore()
        End If
    End Sub

    Private Sub tsbElimina_Click(sender As Object, e As EventArgs) Handles tsbElimina.Click
        EliminaFornitoreSoft()
    End Sub

    Private Sub tsbEsci_Click(sender As Object, e As EventArgs) Handles tsbEsci.Click
        Me.Close()
    End Sub

    Private Sub tsbRicerca_Click(sender As Object, e As EventArgs) Handles tsbRicerca.Click
        Dim cfg As New RicercaConfig With {
            .Titolo = "Ricerca Fornitori",
            .SqlBase =
                "SELECT id, codice, tipo_fornitore, " &
                "CASE WHEN tipo_fornitore='AZIENDA' THEN IFNULL(ragione_sociale,'') " &
                "ELSE TRIM(IFNULL(cognome,'') || ' ' || IFNULL(nome,'')) END AS nominativo, " &
                "IFNULL(piva,'') AS piva, IFNULL(codice_fiscale,'') AS codice_fiscale, IFNULL(email,'') AS email " &
                "FROM Fornitori WHERE is_active=1",
            .CampoId = "id",
            .CampiRicerca = New List(Of String) From {
                "codice", "ragione_sociale", "nome", "cognome",
                "piva", "codice_fiscale", "email"
            },
            .CampiVisibili = New Dictionary(Of String, String) From {
                {"codice", "Codice"},
                {"ragione_sociale", "Ragione Sociale"},
                {"nome", "Nome"},
                {"cognome", "Cognome"},
                {"piva", "Partita IVA"},
                {"codice_fiscale", "Codice Fiscale"},
                {"email", "Email"}
            },
            .OrderBy = "nominativo"
        }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then
                CaricaFornitoreById(f.SelectedId)
            End If
        End Using
    End Sub

    ' =========================
    ' LOGICA
    ' =========================
    Private Sub NuovoFornitore()
        _fornitoreId = 0
        _ultimoFornitoreCaricatoId = 0

        PulisciCampi()
        txtCodice.Text = GeneraNuovoCodiceFornitore()

        ' Default combo
        CaricaAgentiInCombo()
        SetAgenteSilenzioso(0)

        CaricaPagamentiInCombo()
        SetPagamentoIdSilenzioso(0)
        SetScontoSilenzioso("")

        AuditLogger.Registra("NEW", "FORNITORI", Nothing, "Aperta scheda Nuovo Fornitore")
    End Sub

    Private Sub PulisciCampi()
        _stoCaricando = True
        _capTimer.Stop()

        cmbTipoFornitore.SelectedIndex = 0

        txtRagioneSociale.Clear()
        txtNome.Clear()
        txtCognome.Clear()

        txtPiva.Clear()
        txtCodiceFiscale.Clear()
        txtSDI.Clear()
        txtPEC.Clear()

        txtTelefono.Clear()
        txtCellulare.Clear()
        txtEmail.Clear()
        txtReferente.Clear()

        txtIndirizzo.Clear()
        txtCivico.Clear()
        txtCAP.Clear()

        cmbCitta.Items.Clear()
        cmbCitta.Tag = Nothing
        cmbCitta.Text = ""

        txtProvincia.Clear()
        txtNazione.Clear()
        If txtRegione IsNot Nothing Then txtRegione.Clear()
        If txtNote IsNot Nothing Then txtNote.Clear()

        ' reset combo
        If cmbAgente IsNot Nothing Then
            CaricaAgentiInCombo()
            SetAgenteSilenzioso(0)
        End If

        If cmbPagamento IsNot Nothing Then
            CaricaPagamentiInCombo()
            SetPagamentoIdSilenzioso(0)
        End If

        If txtSconto IsNot Nothing Then SetScontoSilenzioso("")

        _stoCaricando = False
    End Sub

    Private Function GeneraNuovoCodiceFornitore() As String
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Dim sql As String =
                    "SELECT IFNULL(MAX(CAST(SUBSTR(codice, 5) AS INTEGER)), 0) " &
                    "FROM Fornitori WHERE codice LIKE 'FOR-%';"
                Using cmd As New SQLiteCommand(sql, conn)
                    Dim maxNum As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Dim nextNum As Integer = maxNum + 1
                    Return "FOR-" & nextNum.ToString("000000")
                End Using
            End Using
        Catch
            Return "FOR-000001"
        End Try
    End Function

    Private Sub SalvaFornitore()
        Try
            Dim tipo As String = If(cmbTipoFornitore.SelectedItem, "").ToString().Trim().ToUpper()
            Dim codice As String = txtCodice.Text.Trim()

            If String.IsNullOrWhiteSpace(codice) Then
                MessageBox.Show("Codice fornitore mancante.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If tipo = "AZIENDA" Then
                If String.IsNullOrWhiteSpace(txtRagioneSociale.Text) Then
                    MessageBox.Show("Inserisci la Ragione Sociale.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            ElseIf tipo = "PRIVATO" Then
                If String.IsNullOrWhiteSpace(txtNome.Text) OrElse String.IsNullOrWhiteSpace(txtCognome.Text) Then
                    MessageBox.Show("Inserisci Nome e Cognome.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' ✅ Agente selezionato (0 = vuoto)
            Dim agenteId As Integer = 0
            If cmbAgente IsNot Nothing Then
                Dim va = TryCast(cmbAgente.SelectedItem, VoceAgente)
                If va IsNot Nothing Then agenteId = va.Id
            End If

            ' Pagamento selezionato
            Dim pagamentoId As Integer = 0
            If cmbPagamento IsNot Nothing Then
                Dim vp = TryCast(cmbPagamento.SelectedItem, VocePagamento)
                If vp IsNot Nothing Then pagamentoId = vp.Id
            End If

            ' Sconto
            Dim scontoVal As Decimal = 0D
            If txtSconto IsNot Nothing Then
                Decimal.TryParse(txtSconto.Text.Trim().Replace(",", "."),
                                 NumberStyles.Any,
                                 CultureInfo.InvariantCulture,
                                 scontoVal)
            End If

            Dim nowIso As String = DateTime.Now.ToString("s")
            Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)
            Dim cittaVal As String = If(cmbCitta.SelectedItem, cmbCitta.Text).ToString().Trim()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                If _fornitoreId = 0 Then

                    Dim sqlIns As String =
                        "INSERT INTO Fornitori (" &
                        "codice, tipo_fornitore, ragione_sociale, nome, cognome, piva, codice_fiscale, sdi, pec, " &
                        "telefono, cellulare, email, referente, " &
                        "indirizzo, civico, cap, citta, provincia, nazione, regione, " &
                        "pagamento_id, sconto, " &
                        "note, agente_id, is_active, created_at, created_by" &
                        ") VALUES (" &
                        "@codice, @tipo, @rs, @nome, @cognome, @piva, @cf, @sdi, @pec, " &
                        "@tel, @cell, @email, @ref, " &
                        "@indirizzo, @civico, @cap, @citta, @provincia, @nazione, @regione, " &
                        "@pagamento_id, @sconto, " &
                        "@note, @agente_id, 1, @cat, @cby" &
                        ");"

                    Using cmd As New SQLiteCommand(sqlIns, conn)
                        cmd.Parameters.AddWithValue("@codice", codice)
                        cmd.Parameters.AddWithValue("@tipo", tipo)
                        cmd.Parameters.AddWithValue("@rs", txtRagioneSociale.Text.Trim())
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                        cmd.Parameters.AddWithValue("@cognome", txtCognome.Text.Trim())
                        cmd.Parameters.AddWithValue("@piva", txtPiva.Text.Trim())
                        cmd.Parameters.AddWithValue("@cf", txtCodiceFiscale.Text.Trim())
                        cmd.Parameters.AddWithValue("@sdi", txtSDI.Text.Trim())
                        cmd.Parameters.AddWithValue("@pec", txtPEC.Text.Trim())

                        cmd.Parameters.AddWithValue("@tel", txtTelefono.Text.Trim())
                        cmd.Parameters.AddWithValue("@cell", txtCellulare.Text.Trim())
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                        cmd.Parameters.AddWithValue("@ref", txtReferente.Text.Trim())

                        cmd.Parameters.AddWithValue("@indirizzo", txtIndirizzo.Text.Trim())
                        cmd.Parameters.AddWithValue("@civico", txtCivico.Text.Trim())
                        cmd.Parameters.AddWithValue("@cap", txtCAP.Text.Trim())
                        cmd.Parameters.AddWithValue("@citta", cittaVal)
                        cmd.Parameters.AddWithValue("@provincia", txtProvincia.Text.Trim())
                        cmd.Parameters.AddWithValue("@nazione", txtNazione.Text.Trim())
                        cmd.Parameters.AddWithValue("@regione", If(txtRegione Is Nothing, "", txtRegione.Text.Trim()))

                        If pagamentoId <= 0 Then
                            cmd.Parameters.AddWithValue("@pagamento_id", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@pagamento_id", pagamentoId)
                        End If

                        cmd.Parameters.AddWithValue("@sconto", scontoVal)

                        Dim noteVal As String = If(txtNote Is Nothing, "", txtNote.Text.Trim())
                        cmd.Parameters.AddWithValue("@note", noteVal)

                        ' ✅ agente_id (NULL se 0)
                        If agenteId <= 0 Then
                            cmd.Parameters.AddWithValue("@agente_id", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@agente_id", agenteId)
                        End If

                        cmd.Parameters.AddWithValue("@cat", nowIso)
                        cmd.Parameters.AddWithValue("@cby", user)

                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn)
                        _fornitoreId = Convert.ToInt32(cmdId.ExecuteScalar())
                    End Using

                    _ultimoFornitoreCaricatoId = _fornitoreId
                    AuditLogger.Registra("CREATE", "FORNITORI", _fornitoreId, $"Creato fornitore {codice}")
                    MessageBox.Show("Fornitore creato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    Dim sqlUpd As String =
                        "UPDATE Fornitori SET " &
                        "tipo_fornitore=@tipo, ragione_sociale=@rs, nome=@nome, cognome=@cognome, " &
                        "piva=@piva, codice_fiscale=@cf, sdi=@sdi, pec=@pec, " &
                        "telefono=@tel, cellulare=@cell, email=@email, referente=@ref, " &
                        "indirizzo=@indirizzo, civico=@civico, cap=@cap, citta=@citta, provincia=@provincia, nazione=@nazione, regione=@regione, " &
                        "pagamento_id=@pagamento_id, sconto=@sconto, " &
                        "note=@note, agente_id=@agente_id, updated_at=@uat, updated_by=@uby " &
                        "WHERE id=@id;"

                    Using cmd As New SQLiteCommand(sqlUpd, conn)
                        cmd.Parameters.AddWithValue("@tipo", tipo)
                        cmd.Parameters.AddWithValue("@rs", txtRagioneSociale.Text.Trim())
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                        cmd.Parameters.AddWithValue("@cognome", txtCognome.Text.Trim())
                        cmd.Parameters.AddWithValue("@piva", txtPiva.Text.Trim())
                        cmd.Parameters.AddWithValue("@cf", txtCodiceFiscale.Text.Trim())
                        cmd.Parameters.AddWithValue("@sdi", txtSDI.Text.Trim())
                        cmd.Parameters.AddWithValue("@pec", txtPEC.Text.Trim())

                        cmd.Parameters.AddWithValue("@tel", txtTelefono.Text.Trim())
                        cmd.Parameters.AddWithValue("@cell", txtCellulare.Text.Trim())
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                        cmd.Parameters.AddWithValue("@ref", txtReferente.Text.Trim())

                        cmd.Parameters.AddWithValue("@indirizzo", txtIndirizzo.Text.Trim())
                        cmd.Parameters.AddWithValue("@civico", txtCivico.Text.Trim())
                        cmd.Parameters.AddWithValue("@cap", txtCAP.Text.Trim())
                        cmd.Parameters.AddWithValue("@citta", cittaVal)
                        cmd.Parameters.AddWithValue("@provincia", txtProvincia.Text.Trim())
                        cmd.Parameters.AddWithValue("@nazione", txtNazione.Text.Trim())
                        cmd.Parameters.AddWithValue("@regione", If(txtRegione Is Nothing, "", txtRegione.Text.Trim()))

                        If pagamentoId <= 0 Then
                            cmd.Parameters.AddWithValue("@pagamento_id", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@pagamento_id", pagamentoId)
                        End If

                        cmd.Parameters.AddWithValue("@sconto", scontoVal)

                        Dim noteVal As String = If(txtNote Is Nothing, "", txtNote.Text.Trim())
                        cmd.Parameters.AddWithValue("@note", noteVal)

                        ' ✅ agente_id (NULL se 0)
                        If agenteId <= 0 Then
                            cmd.Parameters.AddWithValue("@agente_id", DBNull.Value)
                        Else
                            cmd.Parameters.AddWithValue("@agente_id", agenteId)
                        End If

                        cmd.Parameters.AddWithValue("@uat", nowIso)
                        cmd.Parameters.AddWithValue("@uby", user)
                        cmd.Parameters.AddWithValue("@id", _fornitoreId)

                        cmd.ExecuteNonQuery()
                    End Using

                    _ultimoFornitoreCaricatoId = _fornitoreId
                    AuditLogger.Registra("UPDATE", "FORNITORI", _fornitoreId, $"Aggiornato fornitore {codice}")
                    MessageBox.Show("Fornitore aggiornato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio fornitore:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CaricaFornitoreById(id As Integer)
        Try
            _stoCaricando = True
            _capTimer.Stop()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand("SELECT * FROM Fornitori WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Fornitore non trovato.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        _fornitoreId = id
                        _ultimoFornitoreCaricatoId = id

                        ' ✅ AGENTI: carica combo e seleziona agente_id
                        CaricaAgentiInCombo()
                        Dim agenteId As Integer = 0
                        Try
                            If Not IsDBNull(rd("agente_id")) Then Integer.TryParse(rd("agente_id").ToString(), agenteId)
                        Catch
                            agenteId = 0
                        End Try
                        SetAgenteSilenzioso(agenteId)

                        txtCodice.Text = rd("codice").ToString()

                        Dim tipo As String = rd("tipo_fornitore").ToString()
                        If cmbTipoFornitore.Items.Contains(tipo) Then
                            cmbTipoFornitore.SelectedItem = tipo
                        Else
                            cmbTipoFornitore.SelectedIndex = 0
                        End If

                        txtRagioneSociale.Text = rd("ragione_sociale").ToString()
                        txtNome.Text = rd("nome").ToString()
                        txtCognome.Text = rd("cognome").ToString()

                        txtPiva.Text = rd("piva").ToString()
                        txtCodiceFiscale.Text = rd("codice_fiscale").ToString()
                        txtSDI.Text = rd("sdi").ToString()
                        txtPEC.Text = rd("pec").ToString()

                        txtTelefono.Text = rd("telefono").ToString()
                        txtCellulare.Text = rd("cellulare").ToString()
                        txtEmail.Text = rd("email").ToString()
                        txtReferente.Text = rd("referente").ToString()

                        txtIndirizzo.Text = rd("indirizzo").ToString()
                        txtCivico.Text = rd("civico").ToString()

                        SetCapSilenzioso(rd("cap").ToString())
                        SetCittaSilenziosa(rd("citta").ToString())

                        txtProvincia.Text = rd("provincia").ToString()
                        txtNazione.Text = rd("nazione").ToString()
                        If txtRegione IsNot Nothing Then txtRegione.Text = rd("regione").ToString()
                        If txtNote IsNot Nothing Then txtNote.Text = rd("note").ToString()

                        ' Pagamento
                        CaricaPagamentiInCombo()
                        Dim pid As Integer = 0
                        If Not IsDBNull(rd("pagamento_id")) Then Integer.TryParse(rd("pagamento_id").ToString(), pid)
                        SetPagamentoIdSilenzioso(pid)

                        ' Sconto
                        SetScontoSilenzioso(If(IsDBNull(rd("sconto")), "", rd("sconto").ToString()))
                    End Using
                End Using
            End Using

            AggiornaCampiPerTipo()
            AuditLogger.Registra("OPEN", "FORNITORI", id, $"Aperto fornitore {txtCodice.Text}")

        Catch ex As Exception
            MessageBox.Show("Errore caricamento fornitore:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricando = False
        End Try
    End Sub

    ' =========================
    ' CAP / CITTA
    ' =========================
    Private Sub SetCapSilenzioso(valoreCap As String)
        Dim cap As String = If(valoreCap, "").Trim().Replace(" ", "")
        If txtCAP.Text = cap Then Return

        Dim old As Boolean = _stoCaricando
        _stoCaricando = True
        _capTimer.Stop()
        txtCAP.Text = cap
        _stoCaricando = old
    End Sub

    Private Sub SetCittaSilenziosa(valoreCitta As String)
        Dim old As Boolean = _stoCaricando
        _stoCaricando = True

        cmbCitta.Items.Clear()
        cmbCitta.Tag = Nothing

        Dim c As String = If(valoreCitta, "").Trim()
        If c <> "" Then
            cmbCitta.Items.Add(c)
            cmbCitta.SelectedIndex = 0
        Else
            cmbCitta.Text = ""
        End If

        _stoCaricando = old
    End Sub

    Private Sub txtCAP_Leave(sender As Object, e As EventArgs) Handles txtCAP.Leave
        If _stoCaricando Then Exit Sub
        AutocompilaDaCap()
    End Sub

    Private Sub txtCAP_TextChanged(sender As Object, e As EventArgs) Handles txtCAP.TextChanged
        If _stoCaricando Then Exit Sub
        _capTimer.Stop()
        _capTimer.Start()
    End Sub

    Private Sub CapTimer_Tick(sender As Object, e As EventArgs)
        _capTimer.Stop()
        If _stoCaricando Then Exit Sub
        AutocompilaDaCap()
    End Sub

    Private Sub AutocompilaDaCap()
        If _stoCaricando Then Exit Sub

        Dim cap As String = txtCAP.Text.Trim().Replace(" ", "")
        If cap = "" OrElse cap.Length < 5 Then Return

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT comune, provincia, regione " &
                    "FROM CapItalia WHERE cap=@cap ORDER BY comune;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@cap", cap)

                    Using rd = cmd.ExecuteReader()
                        Dim risultati As New List(Of Tuple(Of String, String, String))()

                        While rd.Read()
                            risultati.Add(Tuple.Create(
                                rd("comune").ToString(),
                                rd("provincia").ToString(),
                                rd("regione").ToString()
                            ))
                        End While

                        If risultati.Count = 0 Then Return

                        Dim old As Boolean = _stoCaricando
                        _stoCaricando = True

                        cmbCitta.Items.Clear()
                        For Each r In risultati
                            cmbCitta.Items.Add(r.Item1)
                        Next

                        cmbCitta.Tag = risultati
                        cmbCitta.SelectedIndex = 0

                        txtProvincia.Text = risultati(0).Item2
                        If txtRegione IsNot Nothing Then txtRegione.Text = risultati(0).Item3

                        _stoCaricando = old
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore lookup CAP: " & ex.Message, "Errore",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbCitta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCitta.SelectedIndexChanged
        If _stoCaricando Then Exit Sub
        If cmbCitta.Tag Is Nothing Then Exit Sub

        Dim lista = CType(cmbCitta.Tag, List(Of Tuple(Of String, String, String)))
        Dim idx As Integer = cmbCitta.SelectedIndex
        If idx < 0 OrElse idx >= lista.Count Then Exit Sub

        txtProvincia.Text = lista(idx).Item2
        If txtRegione IsNot Nothing Then txtRegione.Text = lista(idx).Item3
    End Sub

    ' =========================
    ' DELETE (SOFT)
    ' =========================
    Private Sub EliminaFornitoreSoft()
        Try
            If _fornitoreId = 0 Then
                MessageBox.Show("Nessun fornitore da eliminare.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim codice As String = txtCodice.Text.Trim()
            Dim ris = MessageBox.Show($"Vuoi disattivare il fornitore {codice}?",
                                      "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If ris <> DialogResult.Yes Then Return

            Dim nowIso As String = DateTime.Now.ToString("s")
            Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using cmd As New SQLiteCommand(
                    "UPDATE Fornitori SET is_active=0, updated_at=@uat, updated_by=@uby WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@uat", nowIso)
                    cmd.Parameters.AddWithValue("@uby", user)
                    cmd.Parameters.AddWithValue("@id", _fornitoreId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            AuditLogger.Registra("DELETE", "FORNITORI", _fornitoreId, $"Disattivato fornitore {codice}")
            MessageBox.Show("Fornitore disattivato.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

            NuovoFornitore()

        Catch ex As Exception
            MessageBox.Show("Errore eliminazione fornitore:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================
    ' PAGAMENTO / SCONTO
    ' =========================
    Private Class VocePagamento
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

    Private Sub CaricaPagamentiInCombo()
        If cmbPagamento Is Nothing Then Exit Sub

        Try
            Dim old As Boolean = _stoCaricando
            _stoCaricando = True

            cmbPagamento.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPagamento.Items.Clear()
            cmbPagamento.Items.Add(New VocePagamento(0, ""))

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Dim sql As String =
                    "SELECT id, nome FROM MetodiPagamento WHERE is_active=1 ORDER BY nome;"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            cmbPagamento.Items.Add(New VocePagamento(Convert.ToInt32(rd("id")), rd("nome").ToString()))
                        End While
                    End Using
                End Using
            End Using

            If cmbPagamento.Items.Count > 0 Then cmbPagamento.SelectedIndex = 0

            _stoCaricando = old

        Catch ex As Exception
            MessageBox.Show("Errore caricamento pagamenti: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetPagamentoIdSilenzioso(pagamentoId As Integer)
        If cmbPagamento Is Nothing Then Exit Sub

        Dim old As Boolean = _stoCaricando
        _stoCaricando = True

        If pagamentoId <= 0 Then
            If cmbPagamento.Items.Count > 0 Then cmbPagamento.SelectedIndex = 0
            _stoCaricando = old
            Exit Sub
        End If

        For i As Integer = 0 To cmbPagamento.Items.Count - 1
            Dim v = TryCast(cmbPagamento.Items(i), VocePagamento)
            If v IsNot Nothing AndAlso v.Id = pagamentoId Then
                cmbPagamento.SelectedIndex = i
                _stoCaricando = old
                Exit Sub
            End If
        Next

        If cmbPagamento.Items.Count > 0 Then cmbPagamento.SelectedIndex = 0
        _stoCaricando = old
    End Sub

    Private Sub SetScontoSilenzioso(valore As String)
        If txtSconto Is Nothing Then Exit Sub
        Dim old As Boolean = _stoCaricando
        _stoCaricando = True
        txtSconto.Text = If(valore, "").Trim()
        _stoCaricando = old
    End Sub

    Private Sub PictureBoxPagamento_Click(sender As Object, e As EventArgs) Handles PictureBoxPagamento.Click
        Dim f As New FrmMetodiPagamento()
        f.ShowDialog()
        CaricaPagamentiInCombo()
    End Sub

    ' =========================
    ' AGENTI
    ' =========================
    Private Class VoceAgente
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

    Private Sub CaricaAgentiInCombo()
        Try
            Dim old As Boolean = _stoCaricando
            _stoCaricando = True

            If cmbAgente Is Nothing Then Exit Sub

            cmbAgente.DropDownStyle = ComboBoxStyle.DropDownList
            cmbAgente.Items.Clear()
            cmbAgente.Items.Add(New VoceAgente(0, ""))

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT id, IFNULL(nome,'') AS nome, IFNULL(cognome,'') AS cognome, IFNULL(ragione_sociale,'') AS ragione_sociale " &
                    "FROM Agenti WHERE is_active=1 ORDER BY cognome, nome;"

                Using cmd As New SQLiteCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            Dim id As Integer = Convert.ToInt32(rd("id"))
                            Dim nome As String = rd("nome").ToString().Trim()
                            Dim cognome As String = rd("cognome").ToString().Trim()
                            Dim rs As String = rd("ragione_sociale").ToString().Trim()

                            Dim descr As String = (nome & " " & cognome).Trim()
                            If rs <> "" Then descr &= " - " & rs

                            cmbAgente.Items.Add(New VoceAgente(id, descr))
                        End While
                    End Using
                End Using
            End Using

            If cmbAgente.Items.Count > 0 Then cmbAgente.SelectedIndex = 0

            _stoCaricando = old

        Catch ex As Exception
            MessageBox.Show("Errore caricamento agenti: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetAgenteSilenzioso(agenteId As Integer)
        If cmbAgente Is Nothing Then Exit Sub

        Dim old As Boolean = _stoCaricando
        _stoCaricando = True

        If agenteId <= 0 Then
            If cmbAgente.Items.Count > 0 Then cmbAgente.SelectedIndex = 0
            _stoCaricando = old
            Exit Sub
        End If

        For i As Integer = 0 To cmbAgente.Items.Count - 1
            Dim v = TryCast(cmbAgente.Items(i), VoceAgente)
            If v IsNot Nothing AndAlso v.Id = agenteId Then
                cmbAgente.SelectedIndex = i
                _stoCaricando = old
                Exit Sub
            End If
        Next

        If cmbAgente.Items.Count > 0 Then cmbAgente.SelectedIndex = 0
        _stoCaricando = old
    End Sub
    ' Aggiunge una colonna se non esiste già nella tabella
    Private Sub EnsureColumn(conn As SQLiteConnection, tableName As String, colName As String, colDefSql As String)

        Dim exists As Boolean = False

        Using cmd As New SQLiteCommand($"PRAGMA table_info({tableName});", conn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    If String.Equals(rd("name").ToString(), colName, StringComparison.OrdinalIgnoreCase) Then
                        exists = True
                        Exit While
                    End If
                End While
            End Using
        End Using

        If Not exists Then
            Using cmdAdd As New SQLiteCommand($"ALTER TABLE {tableName} ADD COLUMN {colName} {colDefSql};", conn)
                cmdAdd.ExecuteNonQuery()
            End Using
        End If

    End Sub
    ' ------------------------------------------------------------
    ' ASSICURA TABELLE DB (Fornitori + dipendenze)
    ' ------------------------------------------------------------
    Private Sub AssicuraTabelleFornitori()
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand(conn)

                    ' 1) Crea tabelle se non esistono
                    cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS Fornitori (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,

                    codice TEXT NOT NULL,
                    tipo_fornitore TEXT NOT NULL,

                    ragione_sociale TEXT,
                    nome TEXT,
                    cognome TEXT,

                    piva TEXT,
                    codice_fiscale TEXT,
                    sdi TEXT,
                    pec TEXT,

                    telefono TEXT,
                    cellulare TEXT,
                    email TEXT,
                    referente TEXT,

                    indirizzo TEXT,
                    civico TEXT,
                    cap TEXT,
                    citta TEXT,
                    provincia TEXT,
                    nazione TEXT,
                    regione TEXT,

                    note TEXT,

                    is_active INTEGER DEFAULT 1,
                    created_at TEXT,
                    created_by TEXT,
                    updated_at TEXT,
                    updated_by TEXT
                );"
                    cmd.ExecuteNonQuery()

                    ' Dipendenze: Agenti (per combo) e CapItalia (lookup CAP)
                    cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS Agenti (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nome TEXT,
                    cognome TEXT,
                    ragione_sociale TEXT,
                    is_active INTEGER DEFAULT 1,
                    created_at TEXT,
                    created_by TEXT,
                    updated_at TEXT,
                    updated_by TEXT
                );"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS CapItalia (
                    cap TEXT NOT NULL,
                    comune TEXT NOT NULL,
                    provincia TEXT,
                    regione TEXT
                );"
                    cmd.ExecuteNonQuery()

                    ' 2) ✅ Se Fornitori esiste già, aggiunge colonne nuove mancanti
                    EnsureColumn(conn, "Fornitori", "pagamento_id", "INTEGER")
                    EnsureColumn(conn, "Fornitori", "sconto", "REAL DEFAULT 0")
                    EnsureColumn(conn, "Fornitori", "agente_id", "INTEGER")

                    ' 3) Indici (solo dopo le colonne)
                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_fornitori_codice ON Fornitori(codice);"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_fornitori_pagamento ON Fornitori(pagamento_id);"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_fornitori_agente ON Fornitori(agente_id);"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_capitalia_cap ON CapItalia(cap);"
                    cmd.ExecuteNonQuery()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore creazione tabelle (Fornitori):" & vbCrLf & ex.Message,
                        "Errore DB", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
