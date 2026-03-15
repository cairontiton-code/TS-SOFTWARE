Imports System.Data
Imports System.Data.SQLite

Public Class UC_TaglioComponenti

    ' ------------------------------------------------------------
    ' Connessione (come FrmAgente)
    ' ------------------------------------------------------------
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    ' ------------------------------------------------------------
    ' BLOCCO EVENTI mentre applico dati (evita override)
    ' ------------------------------------------------------------
    Private _isApplying As Boolean = False

    ' ============================================================
    ' ✅ METODO CHE DEVI CHIAMARE QUANDO CAMBI TAB (STEP 2)
    ' ============================================================
    Public Sub CaricaDaDb_Debug(taglioId As Integer)

        ' MessageBox.Show("UC_TaglioComponenti -> INIZIO CARICA" & vbCrLf &
        '"taglioId = " & taglioId,
        '"DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Information)

        If taglioId <= 0 Then
            MessageBox.Show("taglioId NON valido (<=0) -> svuoto campi", "DEBUG",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            SvuotaCampi()
            Exit Sub
        End If

        Dim d As Dictionary(Of String, String) = Nothing

        Try
            d = LeggiSetupDaDb(taglioId)
        Catch ex As Exception
            MessageBox.Show("ERRORE LeggiSetupDaDb: " & ex.Message, "DEBUG",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        If d Is Nothing OrElse d.Count = 0 Then
            MessageBox.Show("Nessun record trovato in ProfiliTecnici_ComposizioneTaglioSetupKV" & vbCrLf &
                            "per taglioId = " & taglioId & vbCrLf &
                            "-> Svuoto campi",
                            "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Information)
            SvuotaCampi()
            Exit Sub
        End If

        ' Mostro un riepilogo di cosa ho letto
        Dim preview As String = ""
        Dim i As Integer = 0
        For Each kv In d
            i += 1
            preview &= $"{kv.Key} = {kv.Value}" & vbCrLf
            If i >= 10 Then Exit For
        Next

        'MessageBox.Show("Trovati " & d.Count & " valori KV dal DB." & vbCrLf & vbCrLf &
        ' "PRIME 10 CHIAVI:" & vbCrLf & preview,
        '"DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Applico davvero ai controlli
        Try
            ApplicaDatiConDipendenze_Debug(d)
        Catch ex As Exception
            MessageBox.Show("ERRORE ApplicaDati: " & ex.Message, "DEBUG",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        'MessageBox.Show("UC_TaglioComponenti -> FINE CARICA", "DEBUG",
        'ns.OK, MessageBoxIcon.Information)

    End Sub

    ' ------------------------------------------------------------
    ' Legge i KV dal DB per taglioId
    ' ------------------------------------------------------------
    Private Function LeggiSetupDaDb(taglioId As Integer) As Dictionary(Of String, String)

        Dim d As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
"SELECT chiave, IFNULL(valore,'') AS valore
 FROM ProfiliTecnici_ComposizioneTaglioSetupKV
 WHERE taglio_id = @tid;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@tid", taglioId)

                Using r As SQLiteDataReader = cmd.ExecuteReader()
                    While r.Read()
                        Dim k As String = If(r("chiave"), "").ToString().Trim()
                        Dim v As String = If(r("valore"), "").ToString()

                        If Not String.IsNullOrWhiteSpace(k) Then
                            d(k) = v
                        End If
                    End While
                End Using
            End Using
        End Using

        Return d

    End Function

    ' ------------------------------------------------------------
    ' Applica dati con gestione dipendenze (Riparto -> Troncatrice)
    ' e MsgBox se qualcosa non si imposta
    ' ------------------------------------------------------------
    Private Sub ApplicaDatiConDipendenze_Debug(d As Dictionary(Of String, String))

        If d Is Nothing Then Exit Sub

        _isApplying = True
        Try
            ' 1) RIPARTO: prima di tutto (perché troncatrice dipende da questo)
            If d.ContainsKey("cmbRipartoTaglio") Then
                Dim ripartoVal As String = d("cmbRipartoTaglio").Trim()
                SetComboSelectedValueDebug(cmbRipartoTaglio, ripartoVal, "cmbRipartoTaglio")
            Else
                MessageBox.Show("Manca chiave cmbRipartoTaglio nel DB", "DEBUG",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            ' 2) Ricarico troncatrici in base al riparto scelto (senza far scattare override)
            CaricaCmbTroncatrice()

            ' 3) ORA posso impostare la troncatrice dal DB
            If d.ContainsKey("cmbTroncatrice") Then
                Dim troncaVal As String = d("cmbTroncatrice").Trim()
                SetComboSelectedValueDebug(cmbTroncatrice, troncaVal, "cmbTroncatrice")
            End If

            ' 4) Regole (non dipendono da riparto)
            If d.ContainsKey("cmbRegoleOrizzontale") Then
                SetComboSelectedValueDebug(cmbRegoleOrizzontale, d("cmbRegoleOrizzontale").Trim(), "cmbRegoleOrizzontale")
            End If
            If d.ContainsKey("cmbRegoleVerticale") Then
                SetComboSelectedValueDebug(cmbRegoleVerticale, d("cmbRegoleVerticale").Trim(), "cmbRegoleVerticale")
            End If

            ' 5) Ora applico tutto il resto (TextBox / NumericUpDown ecc.)
            ApplicaDati(d)

        Finally
            _isApplying = False
        End Try

    End Sub

    ' ------------------------------------------------------------
    ' Imposta SelectedValue in modo robusto + MsgBox se fallisce
    ' ------------------------------------------------------------
    Private Sub SetComboSelectedValueDebug(cb As ComboBox, valueStr As String, nomeLogico As String)

        If cb Is Nothing Then
            MessageBox.Show($"Combo NULL: {nomeLogico}", "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If cb.DataSource Is Nothing OrElse String.IsNullOrWhiteSpace(cb.ValueMember) Then
            MessageBox.Show($"Combo {nomeLogico} NON è bindata (DataSource/ValueMember mancanti). " &
                            $"Value='{valueStr}'", "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idVal As Integer = 0
        If Not Integer.TryParse(valueStr, idVal) OrElse idVal <= 0 Then
            ' Valore non valido -> reset
            cb.SelectedIndex = -1
            cb.Text = ""
            MessageBox.Show($"Combo {nomeLogico}: valore DB non valido '{valueStr}' -> reset selezione",
                            "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Provo ad assegnare
        cb.SelectedValue = idVal

        ' Verifica se ha preso davvero
        Dim ok As Boolean = False
        If cb.SelectedValue IsNot Nothing Then
            Dim nowId As Integer = 0
            If Integer.TryParse(cb.SelectedValue.ToString(), nowId) Then
                ok = (nowId = idVal)
            End If
        End If

        If Not ok Then
            ' fallback: cerco manualmente nella lista
            Dim foundIndex As Integer = -1
            For i As Integer = 0 To cb.Items.Count - 1
                Dim drv As DataRowView = TryCast(cb.Items(i), DataRowView)
                If drv IsNot Nothing AndAlso drv.Row.Table.Columns.Contains(cb.ValueMember) Then
                    Dim o As Object = drv(cb.ValueMember)
                    If o IsNot Nothing AndAlso Not IsDBNull(o) Then
                        Dim tmp As Integer = 0
                        If Integer.TryParse(o.ToString(), tmp) AndAlso tmp = idVal Then
                            foundIndex = i
                            Exit For
                        End If
                    End If
                End If
            Next

            If foundIndex >= 0 Then
                cb.SelectedIndex = foundIndex
                MessageBox.Show($"Combo {nomeLogico}: SelectedValue non agganciava, ma trovato indice {foundIndex}.",
                                "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show($"❌ Combo {nomeLogico}: NON trovo l'ID '{idVal}' nei suoi items. " &
                                $"Probabile filtro diverso o tabella non coerente.",
                                "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show($"✅ Combo {nomeLogico}: impostato ID={idVal} | testo='{cb.Text}'",
                            "DEBUG", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    ' ------------------------------------------------------------
    ' Estrae automaticamente i valori dei controlli della UC
    ' ------------------------------------------------------------
    Public Function EstraiDati() As Dictionary(Of String, String)

        Dim d As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        For Each ctrl As Control In GetAllControls(Me)

            If String.IsNullOrWhiteSpace(ctrl.Name) Then Continue For

            If TypeOf ctrl Is TextBox Then
                Dim t As String = DirectCast(ctrl, TextBox).Text.Trim()
                d(ctrl.Name) = If(t = "", "0", t)

            ElseIf TypeOf ctrl Is ComboBox Then
                Dim cb As ComboBox = DirectCast(ctrl, ComboBox)

                If cb.DataSource IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cb.ValueMember) Then
                    Dim id As String = GetComboIdSafe(cb)
                    d(ctrl.Name) = If(String.IsNullOrWhiteSpace(id), "0", id)
                Else
                    Dim t As String = cb.Text.Trim()
                    d(ctrl.Name) = If(t = "", "0", t)
                End If

            ElseIf TypeOf ctrl Is NumericUpDown Then
                d(ctrl.Name) = DirectCast(ctrl, NumericUpDown).Value.ToString()

            ElseIf TypeOf ctrl Is CheckBox Then
                d(ctrl.Name) = DirectCast(ctrl, CheckBox).Checked.ToString()

            ElseIf TypeOf ctrl Is RadioButton Then
                d(ctrl.Name) = DirectCast(ctrl, RadioButton).Checked.ToString()

            ElseIf TypeOf ctrl Is DateTimePicker Then
                d(ctrl.Name) = DirectCast(ctrl, DateTimePicker).Value.ToString("o")
            End If

        Next

        Return d

    End Function

    ' ------------------------------------------------------------
    ' Applica automaticamente i valori ai controlli della UC
    ' (NOTA: qui non faccio logiche di dipendenza, quelle stanno sopra)
    ' ------------------------------------------------------------
    Public Sub ApplicaDati(d As Dictionary(Of String, String))

        If d Is Nothing Then Exit Sub

        For Each ctrl As Control In GetAllControls(Me)

            If String.IsNullOrWhiteSpace(ctrl.Name) Then Continue For
            If Not d.ContainsKey(ctrl.Name) Then Continue For

            Dim v As String = If(d(ctrl.Name), "")
            If v Is Nothing Then v = ""
            v = v.Trim()

            If TypeOf ctrl Is TextBox Then

                DirectCast(ctrl, TextBox).Text = If(v = "", "0", v)

            ElseIf TypeOf ctrl Is ComboBox Then

                Dim cb As ComboBox = DirectCast(ctrl, ComboBox)

                If cb.DataSource IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cb.ValueMember) Then

                    Dim idVal As Integer = 0
                    If Integer.TryParse(v, idVal) AndAlso idVal > 0 Then
                        cb.SelectedValue = idVal
                    Else
                        cb.SelectedIndex = -1
                        cb.Text = ""
                    End If

                Else
                    cb.Text = If(v = "", "0", v)
                End If

            ElseIf TypeOf ctrl Is NumericUpDown Then

                Dim n As Decimal = 0D
                Decimal.TryParse(v, n)
                DirectCast(ctrl, NumericUpDown).Value =
                    LimitaNumericUpDown(DirectCast(ctrl, NumericUpDown), n)

            ElseIf TypeOf ctrl Is CheckBox Then

                Dim b As Boolean = False
                Boolean.TryParse(v, b)
                DirectCast(ctrl, CheckBox).Checked = b

            ElseIf TypeOf ctrl Is RadioButton Then

                Dim b As Boolean = False
                Boolean.TryParse(v, b)
                DirectCast(ctrl, RadioButton).Checked = b

            ElseIf TypeOf ctrl Is DateTimePicker Then

                Dim dt As DateTime
                If DateTime.TryParse(v, dt) Then
                    DirectCast(ctrl, DateTimePicker).Value = dt
                End If

            End If

        Next

    End Sub

    ' ------------------------------------------------------------
    ' Svuota i controlli della UC
    ' ------------------------------------------------------------
    Public Sub SvuotaCampi()

        For Each ctrl As Control In GetAllControls(Me)

            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Clear()

            ElseIf TypeOf ctrl Is ComboBox Then
                DirectCast(ctrl, ComboBox).SelectedIndex = -1
                DirectCast(ctrl, ComboBox).Text = ""

            ElseIf TypeOf ctrl Is NumericUpDown Then
                DirectCast(ctrl, NumericUpDown).Value = DirectCast(ctrl, NumericUpDown).Minimum

            ElseIf TypeOf ctrl Is CheckBox Then
                DirectCast(ctrl, CheckBox).Checked = False

            ElseIf TypeOf ctrl Is RadioButton Then
                DirectCast(ctrl, RadioButton).Checked = False

            ElseIf TypeOf ctrl Is DateTimePicker Then
                DirectCast(ctrl, DateTimePicker).Value = DateTime.Today
            End If

        Next

    End Sub

    ' ------------------------------------------------------------
    ' Restituisce tutti i controlli anche dentro contenitori annidati
    ' ------------------------------------------------------------
    Private Function GetAllControls(parent As Control) As List(Of Control)

        Dim result As New List(Of Control)

        For Each c As Control In parent.Controls
            result.Add(c)
            If c.HasChildren Then result.AddRange(GetAllControls(c))
        Next

        Return result

    End Function

    ' ------------------------------------------------------------
    ' Evita errore se valore letto è fuori dal range del NumericUpDown
    ' ------------------------------------------------------------
    Private Function LimitaNumericUpDown(nud As NumericUpDown, valore As Decimal) As Decimal
        If valore < nud.Minimum Then Return nud.Minimum
        If valore > nud.Maximum Then Return nud.Maximum
        Return valore
    End Function

    ' ------------------------------------------------------------
    ' LOAD: carica le combo base
    ' ------------------------------------------------------------
    Private Sub UC_TaglioComponenti_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            CaricaCmbRipartoTaglio()
        Catch ex As Exception
            MessageBox.Show("Errore cmbRipartoTaglio: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Try
            CaricaCmbTroncatrice()
        Catch ex As Exception
            MessageBox.Show("Errore CaricaCmbTroncatrice: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Try
            CaricaCmbRegoleTaglio(cmbRegoleOrizzontale)
        Catch ex As Exception
            MessageBox.Show("Errore CaricaCmbRegoleTaglio(cmbRegoleOrizzontale): " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Try
            CaricaCmbRegoleTaglio(cmbRegoleVerticale)
        Catch ex As Exception
            MessageBox.Show("Errore CaricaCmbRegoleTaglio(cmbRegoleVerticale): " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    '========================================================
    ' Carica cmbRipartoTaglio
    '========================================================
    Private Sub CaricaCmbRipartoTaglio()

        If cmbRipartoTaglio Is Nothing Then Exit Sub

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
"SELECT id, IFNULL(nome,'') AS nome
 FROM RipartoTaglio
 WHERE IFNULL(attivo,1)=1
 ORDER BY IFNULL(ordine,1), nome;"

            Dim dt As New DataTable()

            Using da As New SQLiteDataAdapter(sql, cn)
                da.Fill(dt)
            End Using

            cmbRipartoTaglio.DataSource = Nothing
            cmbRipartoTaglio.DisplayMember = "nome"
            cmbRipartoTaglio.ValueMember = "id"
            cmbRipartoTaglio.DataSource = dt

            If cmbRipartoTaglio.Items.Count > 0 AndAlso cmbRipartoTaglio.SelectedIndex < 0 Then
                cmbRipartoTaglio.SelectedIndex = 0
            End If

        End Using

    End Sub

    '========================================================
    ' EVENTO: se sto applicando dal DB -> non ricaricare troncatrici
    '========================================================
    Private Sub cmbRipartoTaglio_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles cmbRipartoTaglio.SelectedIndexChanged

        If _isApplying Then Exit Sub

        CaricaCmbTroncatrice()

    End Sub

    Private Function GetRipartoIdSelezionato() As Integer
        If cmbRipartoTaglio Is Nothing Then Return 0
        If cmbRipartoTaglio.SelectedValue Is Nothing Then Return 0

        Dim id As Integer = 0
        If Integer.TryParse(cmbRipartoTaglio.SelectedValue.ToString(), id) Then
            Return id
        End If

        Return 0
    End Function

    '========================================================
    ' Carica cmbTroncatrice filtrata per riparto
    '========================================================
    Private Sub CaricaCmbTroncatrice()

        If cmbTroncatrice Is Nothing Then Exit Sub

        Dim ripartoId As Integer = GetRipartoIdSelezionato()

        If ripartoId <= 0 Then
            cmbTroncatrice.DataSource = Nothing
            cmbTroncatrice.Items.Clear()
            cmbTroncatrice.Text = ""
            Exit Sub
        End If

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
"SELECT id, IFNULL(nome,'') AS nome
 FROM Troncatrici
 WHERE riparto_taglio_id=@rid
   AND IFNULL(attiva,1)=1
 ORDER BY nome;"

            Dim dt As New DataTable()
            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@rid", ripartoId)
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            cmbTroncatrice.DataSource = Nothing
            cmbTroncatrice.DisplayMember = "nome"
            cmbTroncatrice.ValueMember = "id"
            cmbTroncatrice.DataSource = dt

            If cmbTroncatrice.Items.Count > 0 Then
                cmbTroncatrice.SelectedIndex = 0
            Else
                cmbTroncatrice.Text = ""
            End If

        End Using

    End Sub

    '========================================================
    ' Carica regole taglio
    '========================================================
    Private Sub CaricaCmbRegoleTaglio(cmb As ComboBox)

        If cmb Is Nothing Then Exit Sub

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim dt As New DataTable()

            Dim sql As String =
"SELECT id, IFNULL(nome,'') AS nome
 FROM RegoleTaglio
 WHERE IFNULL(attiva,1)=1
 ORDER BY IFNULL(ordine,1), nome;"

            Using da As New SQLiteDataAdapter(sql, cn)
                da.Fill(dt)
            End Using

            cmb.DataSource = Nothing
            cmb.DisplayMember = "nome"
            cmb.ValueMember = "id"
            cmb.DataSource = dt

            If cmb.Items.Count > 0 AndAlso cmb.SelectedIndex < 0 Then
                cmb.SelectedIndex = 0
            End If

        End Using

    End Sub

    ' ------------------------------------------------------------
    ' CLICK Info Vista Taglio (tuo codice originale)
    ' ------------------------------------------------------------
    Private Sub picInfoVistaTaglio_Click(sender As Object, e As EventArgs) Handles picInfoVistaTaglio.Click

        Dim codice As String = ""

        Dim frm As FrmComposizioneProfilo = TryCast(Me.FindForm(), FrmComposizioneProfilo)
        If frm IsNot Nothing AndAlso frm.dtComponentiTaglio IsNot Nothing Then
            If frm.dtComponentiTaglio.CurrentRow IsNot Nothing Then
                Dim v As Object = frm.dtComponentiTaglio.CurrentRow.Cells("colCodice").Value
                If v IsNot Nothing Then codice = v.ToString().Trim()
            End If
        End If

        If String.IsNullOrWhiteSpace(codice) Then
            MessageBox.Show("Codice profilo mancante nella griglia (colCodice).", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim vistaIniziale As String = ""
        If txtVistaTaglio IsNot Nothing Then vistaIniziale = txtVistaTaglio.Text.Trim()

        ' Using f As New FrmVistaTagliTroncatrice()
        'f.CodiceDxf = codice
        'VistaInizialeTesto = vistaIniziale
        '
        ' If f.ShowDialog(Me) = DialogResult.OK Then
        'If txtVistaTaglio IsNot Nothing Then
        'txtVistaTaglio.Text = (If(f.VistaSceltaTesto, "")).Trim()
        ' End If
        'End If
        '  End Using

    End Sub

    ' ------------------------------------------------------------
    ' SelectedValue Safe
    ' ------------------------------------------------------------
    Private Function GetComboIdSafe(cb As ComboBox) As String
        If cb Is Nothing Then Return ""
        If cb.SelectedIndex < 0 Then Return ""
        If cb.SelectedValue Is Nothing Then Return ""

        If TypeOf cb.SelectedValue Is DataRowView Then
            Dim drv As DataRowView = DirectCast(cb.SelectedValue, DataRowView)

            If Not String.IsNullOrWhiteSpace(cb.ValueMember) AndAlso
               drv.Row.Table.Columns.Contains(cb.ValueMember) Then

                Dim o As Object = drv(cb.ValueMember)
                If o IsNot Nothing AndAlso Not IsDBNull(o) Then
                    Return o.ToString()
                End If
            End If

            Return ""
        End If

        Return cb.SelectedValue.ToString()
    End Function

End Class
