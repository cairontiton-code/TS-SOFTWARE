Imports System.Data.SQLite
Imports System.Collections.Generic
Imports System.Globalization

Public Class FrmAgente

    Private _agenteId As Integer = 0
    Private _ultimoAgenteCaricatoId As Integer = 0
    Public Property AgenteIdDaAprire As Integer = 0

    Private ReadOnly _capTimer As New Timer()
    Private _stoCaricando As Boolean = False

    ' ------------------------------------------------------------
    ' Connessione
    ' ------------------------------------------------------------
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    Private Sub FrmAgente_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Permessi: Admin oppure Anagrafe oppure Commerciale
        If Not SessioneUtente.IsAdmin AndAlso
           Not SessioneUtente.HaRuolo("ANAGRAFE") AndAlso
           Not SessioneUtente.HaRuolo("COMMERCIALE") Then

            MessageBox.Show("Accesso negato.", "Permessi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        ' Combo Città
        cmbCitta.DropDownStyle = ComboBoxStyle.DropDownList

        ' Timer lookup CAP
        _capTimer.Interval = 350
        AddHandler _capTimer.Tick, AddressOf CapTimer_Tick

        ' Apri record oppure nuovo
        If AgenteIdDaAprire > 0 Then
            CaricaAgenteById(AgenteIdDaAprire)
        Else
            NuovoAgente()
        End If

    End Sub

    ' ------------------------------------------------------------
    ' TOOLSTRIP
    ' ------------------------------------------------------------
    Private Sub tsbNuovo_Click(sender As Object, e As EventArgs) Handles tsbNuovo.Click
        NuovoAgente()
    End Sub

    Private Sub tsbSalva_Click(sender As Object, e As EventArgs) Handles tsbSalva.Click
        SalvaAgente()
    End Sub

    Private Sub tsbAnnulla_Click(sender As Object, e As EventArgs) Handles tsbAnnulla.Click
        If _ultimoAgenteCaricatoId > 0 Then
            CaricaAgenteById(_ultimoAgenteCaricatoId)
        Else
            NuovoAgente()
        End If
    End Sub

    Private Sub tsbElimina_Click(sender As Object, e As EventArgs) Handles tsbElimina.Click
        EliminaAgenteSoft()
    End Sub

    Private Sub tsbEsci_Click(sender As Object, e As EventArgs) Handles tsbEsci.Click
        Me.Close()
    End Sub

    Private Sub tsbRicerca_Click(sender As Object, e As EventArgs) Handles tsbRicerca.Click

        Dim cfg As New RicercaConfig With {
        .Titolo = "Ricerca Agenti",
        .SqlBase =
            "SELECT id, codice, " &
            "TRIM(IFNULL(cognome,'') || ' ' || IFNULL(nome,'')) AS nominativo, " &
            "IFNULL(ragione_sociale,'') AS ragione_sociale, " &
            "IFNULL(piva,'') AS piva, " &
            "IFNULL(area_regione,'') AS area_regione " &
            "FROM Agenti WHERE is_active=1",
        .CampoId = "id",
        .CampiRicerca = New List(Of String) From {
            "codice", "nominativo", "ragione_sociale", "piva", "area_regione"
        },
        .CampiVisibili = New Dictionary(Of String, String) From {
            {"codice", "Codice"},
            {"nominativo", "Nominativo"},
            {"ragione_sociale", "Rag. Sociale"},
            {"piva", "P.IVA"},
            {"area_regione", "Area Regione"}
        },
        .OrderBy = "nominativo"
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg
            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then
                CaricaAgenteById(f.SelectedId)
            End If
        End Using

    End Sub


    ' ------------------------------------------------------------
    ' NUOVO / PULISCI
    ' ------------------------------------------------------------
    Private Sub NuovoAgente()
        _agenteId = 0
        _ultimoAgenteCaricatoId = 0

        PulisciCampi()
        txtCodice.Text = GeneraNuovoCodiceAgente()

        AuditLogger.Registra("NEW", "AGENTI", Nothing, "Aperta scheda Nuovo Agente")
    End Sub

    Private Sub PulisciCampi()
        _stoCaricando = True
        _capTimer.Stop()

        txtCodice.Clear()

        If txtRagioneSociale IsNot Nothing Then txtRagioneSociale.Clear()
        txtNome.Clear()
        txtCognome.Clear()
        txtCodiceFiscale.Clear()
        txtPiva.Clear()

        txtTelefono.Clear()
        txtCellulare.Clear()
        txtEmail.Clear()

        If txtSDI IsNot Nothing Then txtSDI.Clear()
        If txtPEC IsNot Nothing Then txtPEC.Clear()

        If cmbPagamento IsNot Nothing Then
            cmbPagamento.SelectedIndex = -1
            cmbPagamento.Text = ""
        End If

        If txtSconto IsNot Nothing Then txtSconto.Clear()
        txtProvvigione.Clear()
        txtAreaRegione.Clear()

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

        _stoCaricando = False
    End Sub

    Private Function GeneraNuovoCodiceAgente() As String
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT IFNULL(MAX(CAST(SUBSTR(codice, 5) AS INTEGER)), 0) " &
                    "FROM Agenti WHERE codice LIKE 'AGT-%';"

                Using cmd As New SQLiteCommand(sql, conn)
                    Dim maxNum As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return "AGT-" & (maxNum + 1).ToString("000000")
                End Using
            End Using
        Catch
            Return "AGT-000001"
        End Try
    End Function

    ' ------------------------------------------------------------
    ' SALVA
    ' ------------------------------------------------------------
    Private Sub SalvaAgente()
        Try
            Dim codice As String = txtCodice.Text.Trim()

            If String.IsNullOrWhiteSpace(codice) Then
                MessageBox.Show("Codice agente mancante.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.IsNullOrWhiteSpace(txtNome.Text) OrElse String.IsNullOrWhiteSpace(txtCognome.Text) Then
                MessageBox.Show("Inserisci Nome e Cognome.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim nowIso As String = DateTime.Now.ToString("s")
            Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

            Dim cittaVal As String = If(cmbCitta.SelectedItem, cmbCitta.Text).ToString().Trim()

            ' Provvigione: accetta 10 / 10,5 / 10.5 / 10%
            Dim provv As Double = ParsePercentOrNumber(txtProvvigione.Text)

            ' Sconto: accetta 5 / 5,5 / 5.5 / 5%
            Dim sconto As Double = ParsePercentOrNumber(If(txtSconto Is Nothing, "", txtSconto.Text))

            Dim pagamento As String = ""
            If cmbPagamento IsNot Nothing Then
                pagamento = cmbPagamento.Text.Trim()
            End If

            Dim areaRegione As String = If(txtAreaRegione Is Nothing, "", txtAreaRegione.Text.Trim())

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                If _agenteId = 0 Then

                    Dim sqlIns As String =
    "INSERT INTO Agenti (" &
    "codice, ragione_sociale, nome, cognome, codice_fiscale, piva, " &
    "telefono, cellulare, email, sdi, pec, " &
    "pagamento, sconto, provvigione, " &
    "indirizzo, civico, cap, citta, provincia, nazione, regione, area_regione, " &
    "note, is_active, created_at, created_by" &
    ") VALUES (" &
    "@codice, @rs, @nome, @cognome, @cf, @piva, " &
    "@tel, @cell, @email, @sdi, @pec, " &
    "@pagamento, @sconto, @provvigione, " &
    "@indirizzo, @civico, @cap, @citta, @provincia, @nazione, @regione, @area_regione, " &
    "@note, 1, @cat, @cby" &
    ");"


                    Using cmd As New SQLiteCommand(sqlIns, conn)
                        cmd.Parameters.AddWithValue("@codice", codice)
                        cmd.Parameters.AddWithValue("@rs", If(txtRagioneSociale Is Nothing, "", txtRagioneSociale.Text.Trim()))
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                        cmd.Parameters.AddWithValue("@cognome", txtCognome.Text.Trim())
                        cmd.Parameters.AddWithValue("@cf", txtCodiceFiscale.Text.Trim())
                        cmd.Parameters.AddWithValue("@piva", txtPiva.Text.Trim())

                        cmd.Parameters.AddWithValue("@tel", txtTelefono.Text.Trim())
                        cmd.Parameters.AddWithValue("@cell", txtCellulare.Text.Trim())
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                        cmd.Parameters.AddWithValue("@sdi", If(txtSDI Is Nothing, "", txtSDI.Text.Trim()))
                        cmd.Parameters.AddWithValue("@pec", If(txtPEC Is Nothing, "", txtPEC.Text.Trim()))

                        cmd.Parameters.AddWithValue("@pagamento", pagamento)
                        cmd.Parameters.AddWithValue("@sconto", sconto)
                        cmd.Parameters.AddWithValue("@provvigione", provv)
                        cmd.Parameters.AddWithValue("@area_regione", areaRegione)

                        cmd.Parameters.AddWithValue("@indirizzo", txtIndirizzo.Text.Trim())
                        cmd.Parameters.AddWithValue("@civico", txtCivico.Text.Trim())
                        cmd.Parameters.AddWithValue("@cap", txtCAP.Text.Trim())
                        cmd.Parameters.AddWithValue("@citta", cittaVal)
                        cmd.Parameters.AddWithValue("@provincia", txtProvincia.Text.Trim())
                        cmd.Parameters.AddWithValue("@nazione", txtNazione.Text.Trim())
                        cmd.Parameters.AddWithValue("@regione", If(txtRegione Is Nothing, "", txtRegione.Text.Trim()))

                        cmd.Parameters.AddWithValue("@note", If(txtNote Is Nothing, "", txtNote.Text.Trim()))
                        cmd.Parameters.AddWithValue("@cat", nowIso)
                        cmd.Parameters.AddWithValue("@cby", user)

                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmdId As New SQLiteCommand("SELECT id FROM Agenti WHERE codice=@c;", conn)
                        cmdId.Parameters.AddWithValue("@c", codice)
                        _agenteId = Convert.ToInt32(cmdId.ExecuteScalar())
                    End Using

                    _ultimoAgenteCaricatoId = _agenteId
                    AuditLogger.Registra("CREATE", "AGENTI", _agenteId, $"Creato agente {codice}")
                    MessageBox.Show("Agente creato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Else

                    Dim sqlUpd As String =
    "UPDATE Agenti SET " &
    "ragione_sociale=@rs, nome=@nome, cognome=@cognome, codice_fiscale=@cf, piva=@piva, " &
    "telefono=@tel, cellulare=@cell, email=@email, sdi=@sdi, pec=@pec, " &
    "pagamento=@pagamento, sconto=@sconto, provvigione=@provvigione, " &
    "indirizzo=@indirizzo, civico=@civico, cap=@cap, citta=@citta, provincia=@provincia, nazione=@nazione, regione=@regione, area_regione=@area_regione, " &
    "note=@note, updated_at=@uat, updated_by=@uby " &
    "WHERE id=@id;"

                    Using cmd As New SQLiteCommand(sqlUpd, conn)
                        cmd.Parameters.AddWithValue("@rs", If(txtRagioneSociale Is Nothing, "", txtRagioneSociale.Text.Trim()))
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                        cmd.Parameters.AddWithValue("@cognome", txtCognome.Text.Trim())
                        cmd.Parameters.AddWithValue("@cf", txtCodiceFiscale.Text.Trim())
                        cmd.Parameters.AddWithValue("@piva", txtPiva.Text.Trim())

                        cmd.Parameters.AddWithValue("@tel", txtTelefono.Text.Trim())
                        cmd.Parameters.AddWithValue("@cell", txtCellulare.Text.Trim())
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                        cmd.Parameters.AddWithValue("@sdi", If(txtSDI Is Nothing, "", txtSDI.Text.Trim()))
                        cmd.Parameters.AddWithValue("@pec", If(txtPEC Is Nothing, "", txtPEC.Text.Trim()))

                        cmd.Parameters.AddWithValue("@pagamento", pagamento)
                        cmd.Parameters.AddWithValue("@sconto", sconto)
                        cmd.Parameters.AddWithValue("@provvigione", provv)
                        cmd.Parameters.AddWithValue("@area_regione", areaRegione)

                        cmd.Parameters.AddWithValue("@indirizzo", txtIndirizzo.Text.Trim())
                        cmd.Parameters.AddWithValue("@civico", txtCivico.Text.Trim())
                        cmd.Parameters.AddWithValue("@cap", txtCAP.Text.Trim())
                        cmd.Parameters.AddWithValue("@citta", cittaVal)
                        cmd.Parameters.AddWithValue("@provincia", txtProvincia.Text.Trim())
                        cmd.Parameters.AddWithValue("@nazione", txtNazione.Text.Trim())
                        cmd.Parameters.AddWithValue("@regione", If(txtRegione Is Nothing, "", txtRegione.Text.Trim()))

                        cmd.Parameters.AddWithValue("@note", If(txtNote Is Nothing, "", txtNote.Text.Trim()))

                        cmd.Parameters.AddWithValue("@uat", nowIso)
                        cmd.Parameters.AddWithValue("@uby", user)
                        cmd.Parameters.AddWithValue("@id", _agenteId)

                        cmd.ExecuteNonQuery()
                    End Using

                    _ultimoAgenteCaricatoId = _agenteId
                    AuditLogger.Registra("UPDATE", "AGENTI", _agenteId, $"Aggiornato agente {codice}")
                    MessageBox.Show("Agente aggiornato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio agente:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------
    ' CARICA
    ' ------------------------------------------------------------
    Private Sub CaricaAgenteById(id As Integer)
        Try
            _stoCaricando = True
            _capTimer.Stop()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand("SELECT * FROM Agenti WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Agente non trovato.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        _agenteId = id
                        _ultimoAgenteCaricatoId = id

                        ' --- Anagrafica base ---
                        txtCodice.Text = rd("codice").ToString()

                        If txtRagioneSociale IsNot Nothing Then
                            txtRagioneSociale.Text = rd("ragione_sociale").ToString()
                        End If

                        txtNome.Text = rd("nome").ToString()
                        txtCognome.Text = rd("cognome").ToString()
                        txtCodiceFiscale.Text = rd("codice_fiscale").ToString()
                        txtPiva.Text = rd("piva").ToString()

                        ' --- Contatti ---
                        txtTelefono.Text = rd("telefono").ToString()
                        txtCellulare.Text = rd("cellulare").ToString()
                        txtEmail.Text = rd("email").ToString()

                        If txtSDI IsNot Nothing Then txtSDI.Text = rd("sdi").ToString()
                        If txtPEC IsNot Nothing Then txtPEC.Text = rd("pec").ToString()

                        ' --- Pagamento / Sconti ---
                        If cmbPagamento IsNot Nothing Then
                            cmbPagamento.Text = rd("pagamento").ToString()
                        End If

                        If txtSconto IsNot Nothing Then
                            txtSconto.Text = rd("sconto").ToString()
                        End If

                        txtProvvigione.Text = rd("provvigione").ToString()

                        ' --- Indirizzo ---
                        txtIndirizzo.Text = rd("indirizzo").ToString()
                        txtCivico.Text = rd("civico").ToString()

                        SetCapSilenzioso(rd("cap").ToString())
                        SetCittaSilenziosa(rd("citta").ToString())

                        txtProvincia.Text = rd("provincia").ToString()
                        txtNazione.Text = rd("nazione").ToString()

                        If txtRegione IsNot Nothing Then
                            txtRegione.Text = rd("regione").ToString()
                        End If

                        ' ✅ Area Regione (nuovo campo)
                        If txtAreaRegione IsNot Nothing Then
                            If Not IsDBNull(rd("area_regione")) Then
                                txtAreaRegione.Text = rd("area_regione").ToString()
                            Else
                                txtAreaRegione.Clear()
                            End If
                        End If

                        ' --- Note ---
                        If txtNote IsNot Nothing Then
                            txtNote.Text = rd("note").ToString()
                        End If
                    End Using
                End Using
            End Using

            AuditLogger.Registra("OPEN", "AGENTI", id, $"Aperto agente {txtCodice.Text}")

        Catch ex As Exception
            MessageBox.Show("Errore caricamento agente:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricando = False
        End Try
    End Sub


    ' ------------------------------------------------------------
    ' ELIMINA SOFT
    ' ------------------------------------------------------------
    Private Sub EliminaAgenteSoft()
        Try
            If _agenteId = 0 Then
                MessageBox.Show("Nessun agente da eliminare.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim codice As String = txtCodice.Text.Trim()
            Dim ris = MessageBox.Show($"Vuoi disattivare l'agente {codice}?",
                                      "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If ris <> DialogResult.Yes Then Return

            Dim nowIso As String = DateTime.Now.ToString("s")
            Dim user As String = If(String.IsNullOrWhiteSpace(SessioneUtente.Username), "?", SessioneUtente.Username)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using cmd As New SQLiteCommand(
                    "UPDATE Agenti SET is_active=0, updated_at=@uat, updated_by=@uby WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@uat", nowIso)
                    cmd.Parameters.AddWithValue("@uby", user)
                    cmd.Parameters.AddWithValue("@id", _agenteId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            AuditLogger.Registra("DELETE", "AGENTI", _agenteId, $"Disattivato agente {codice}")
            MessageBox.Show("Agente disattivato.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

            NuovoAgente()

        Catch ex As Exception
            MessageBox.Show("Errore eliminazione agente:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------
    ' CAP / COMUNE
    ' ------------------------------------------------------------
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

    Private Sub txtCAP_Leave(sender As Object, e As EventArgs) Handles txtCAP.Leave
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
            MessageBox.Show("Errore lookup CAP: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    ' ------------------------------------------------------------
    ' PARSER % (Provvigione / Sconto)
    ' ------------------------------------------------------------
    Private Function ParsePercentOrNumber(input As String) As Double
        Dim s As String = If(input, "").Trim()
        If s = "" Then Return 0
        s = s.Replace("%", "").Trim()
        s = s.Replace(",", ".")
        Dim val As Double = 0
        Double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, val)
        Return val
    End Function

End Class
