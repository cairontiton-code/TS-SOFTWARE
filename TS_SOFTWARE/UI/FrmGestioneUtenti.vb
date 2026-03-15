Imports System.Data.SQLite

Public Class FrmGestioneUtenti

    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    Private Sub FrmGestioneUtenti_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' BLOCCO: se non sei Admin, chiudi subito la form
        If Not SessioneUtente.IsAdmin Then
            MessageBox.Show("Accesso negato. Solo Admin può entrare qui.",
                        "Permessi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        ' Se è Admin → carica utenti
        CaricaUtenti()
        CaricaRuoliDisponibili()

    End Sub


    Private Sub CaricaUtenti()
        ' Carica gli utenti dal DB nella DataGridView.
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
    "SELECT u.id, u.username, u.is_active, " &
    "IFNULL((SELECT GROUP_CONCAT(r.name, ';') " &
    "        FROM UserRoles ur " &
    "        JOIN Roles r ON r.id = ur.role_id " &
    "        WHERE ur.user_id = u.id), '') AS ruoli " &
    "FROM Users u " &
    "ORDER BY u.username;"


                Using cmd As New SQLiteCommand(sql, conn)
                    Using da As New SQLiteDataAdapter(cmd)
                        Dim dt As New DataTable()
                        da.Fill(dt)
                        dgvUtenti.DataSource = dt
                    End Using
                End Using
            End Using

            If dgvUtenti.Columns.Count > 0 Then
                dgvUtenti.Columns("id").HeaderText = "ID"
                dgvUtenti.Columns("username").HeaderText = "Utente"
                dgvUtenti.Columns("is_active").HeaderText = "Attivo (1/0)"
                dgvUtenti.Columns("ruoli").HeaderText = "Ruoli"

                dgvUtenti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                ' Facoltativo: nasconde ID
                dgvUtenti.Columns("id").Visible = False
            End If

        Catch ex As Exception
            MessageBox.Show("Errore caricamento utenti:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnRicarica_Click(sender As Object, e As EventArgs) Handles btnRicarica.Click
        CaricaUtenti()
    End Sub

    Private Sub btnCreaUtente_Click(sender As Object, e As EventArgs) Handles btnCreaUtente.Click
        ' Crea un nuovo utente con username + PIN e (opzionale) assegna un ruolo iniziale.
        Try
            Dim u As String = txtNewUser.Text.Trim()
            Dim p As String = txtNewPin.Text.Trim()

            Dim ruoloIniziale As String = ""
            If cmbRuoliDisponibili.SelectedItem IsNot Nothing Then
                ruoloIniziale = cmbRuoliDisponibili.SelectedItem.ToString().Trim()
            End If

            If u = "" OrElse p = "" Then
                MessageBox.Show("Inserisci Username e PIN.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim newUserId As Integer = 0

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' 1) Controllo duplicato username
                Dim sqlCheck As String = "SELECT COUNT(*) FROM Users WHERE username=@u;"
                Using cmdCheck As New SQLiteCommand(sqlCheck, conn)
                    cmdCheck.Parameters.AddWithValue("@u", u)
                    Dim esiste As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                    If esiste > 0 Then
                        MessageBox.Show("Username già esistente.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' 2) Inserimento nuovo utente (attivo di default)
                Dim sqlIns As String = "INSERT INTO Users (username, pin, is_active) VALUES (@u, @p, 1);"
                Using cmdIns As New SQLiteCommand(sqlIns, conn)
                    cmdIns.Parameters.AddWithValue("@u", u)
                    cmdIns.Parameters.AddWithValue("@p", p)
                    cmdIns.ExecuteNonQuery()
                End Using

                ' 3) Recupera ID del nuovo utente
                Using cmdId As New SQLiteCommand("SELECT id FROM Users WHERE username=@u;", conn)
                    cmdId.Parameters.AddWithValue("@u", u)
                    newUserId = Convert.ToInt32(cmdId.ExecuteScalar())
                End Using

                ' 4) Audit creazione utente (con recordId vero)
                AuditLogger.Registra("CREATE", "UTENTI", newUserId, $"Creato nuovo utente '{u}'")

                ' 5) Assegna ruolo iniziale (se selezionato)
                If ruoloIniziale <> "" Then
                    Dim sqlRole As String =
                    "INSERT INTO UserRoles (user_id, role_id) " &
                    "SELECT @uid, r.id " &
                    "FROM Roles r " &
                    "WHERE r.name=@role " &
                    "AND NOT EXISTS (" &
                    "   SELECT 1 FROM UserRoles ur " &
                    "   WHERE ur.user_id=@uid AND ur.role_id=r.id" &
                    ");"

                    Using cmdRole As New SQLiteCommand(sqlRole, conn)
                        cmdRole.Parameters.AddWithValue("@uid", newUserId)
                        cmdRole.Parameters.AddWithValue("@role", ruoloIniziale)
                        cmdRole.ExecuteNonQuery()
                    End Using

                    AuditLogger.Registra("ROLE_ADD", "UTENTI", newUserId, $"Assegnato ruolo iniziale '{ruoloIniziale}' a '{u}'")
                End If
            End Using

            MessageBox.Show("Utente creato!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

            txtNewUser.Clear()
            txtNewPin.Clear()

            ' Aggiorna griglia (include colonna Ruoli)
            CaricaUtenti()

            ' Se vuoi, aggiorna anche i ruoli dell'utente selezionato (seleziona l'ultima riga non è garantito)
            CaricaRuoliUtenteSelezionato()

        Catch ex As Exception
            MessageBox.Show("Errore creazione utente:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnToggleAttivo_Click(sender As Object, e As EventArgs) Handles btnToggleAttivo.Click
        ' Attiva/Disattiva l'utente selezionato.
        Try
            If dgvUtenti.CurrentRow Is Nothing Then
                MessageBox.Show("Seleziona un utente nella griglia.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim id As Integer = Convert.ToInt32(dgvUtenti.CurrentRow.Cells("id").Value)
            Dim username As String = dgvUtenti.CurrentRow.Cells("username").Value.ToString()
            Dim attivo As Integer = Convert.ToInt32(dgvUtenti.CurrentRow.Cells("is_active").Value)

            ' Evitiamo di disattivare admin (per sicurezza)
            If username.ToLower() = "admin" Then
                MessageBox.Show("L'utente admin non può essere disattivato.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim nuovoValore As Integer = If(attivo = 1, 0, 1)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String = "UPDATE Users SET is_active=@a WHERE id=@id;"
                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@a", nuovoValore)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                    AuditLogger.Registra(
    azione:="UPDATE",
    modulo:="UTENTI",
    recordId:=id,
    dettagli:=$"Cambio is_active per '{username}' da {attivo} a {nuovoValore}"
)

                End Using
            End Using

            CaricaUtenti()

        Catch ex As Exception
            MessageBox.Show("Errore aggiornamento utente:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnResetPin_Click(sender As Object, e As EventArgs) Handles btnResetPin.Click
        ' Reset del PIN dell'utente selezionato
        Try
            If dgvUtenti.CurrentRow Is Nothing Then
                MessageBox.Show("Seleziona un utente nella griglia.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim id As Integer = Convert.ToInt32(dgvUtenti.CurrentRow.Cells("id").Value)
            Dim username As String = dgvUtenti.CurrentRow.Cells("username").Value.ToString()

            ' Per sicurezza, chiediamo il nuovo PIN
            Dim nuovoPin As String = InputBox("Inserisci il nuovo PIN per l'utente: " & username, "Reset PIN")

            nuovoPin = nuovoPin.Trim()

            If nuovoPin = "" Then
                MessageBox.Show("Reset annullato.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String = "UPDATE Users SET pin=@p WHERE id=@id;"
                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@p", nuovoPin)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                    AuditLogger.Registra(
    azione:="RESET_PIN",
    modulo:="UTENTI",
    recordId:=id,
    dettagli:=$"Reset PIN per '{username}'"
)

                End Using
            End Using

            MessageBox.Show("PIN aggiornato per " & username, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

            CaricaUtenti()

        Catch ex As Exception
            MessageBox.Show("Errore reset PIN:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ' Carica tutti i ruoli presenti in tabella Roles dentro la ComboBox.
    Private Sub CaricaRuoliDisponibili()
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String = "SELECT name FROM Roles ORDER BY name;"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()

                        cmbRuoliDisponibili.Items.Clear()

                        While rd.Read()
                            cmbRuoliDisponibili.Items.Add(rd.GetString(0))
                        End While

                    End Using
                End Using
            End Using

            If cmbRuoliDisponibili.Items.Count > 0 Then
                cmbRuoliDisponibili.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Errore caricamento ruoli disponibili:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ' Carica i ruoli dell'utente selezionato nella griglia e li mostra nella ListBox.
    Private Sub CaricaRuoliUtenteSelezionato()
        Try
            lstRuoliUtente.Items.Clear()

            If dgvUtenti.CurrentRow Is Nothing Then Return

            Dim userId As Integer = Convert.ToInt32(dgvUtenti.CurrentRow.Cells("id").Value)

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                "SELECT r.name " &
                "FROM UserRoles ur " &
                "JOIN Roles r ON r.id = ur.role_id " &
                "WHERE ur.user_id = @uid " &
                "ORDER BY r.name;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@uid", userId)

                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            lstRuoliUtente.Items.Add(rd.GetString(0))
                        End While
                    End Using
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Errore caricamento ruoli utente:" & vbCrLf & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvUtenti_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUtenti.SelectionChanged
        CaricaRuoliUtenteSelezionato()
    End Sub

    Private Sub btnAssegnaRuolo_Click(sender As Object, e As EventArgs) Handles btnAssegnaRuolo.Click
        Try
            If dgvUtenti.CurrentRow Is Nothing Then
                MessageBox.Show("Seleziona un utente nella griglia.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If cmbRuoliDisponibili.SelectedItem Is Nothing Then
                MessageBox.Show("Seleziona un ruolo da assegnare.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim userId As Integer = Convert.ToInt32(dgvUtenti.CurrentRow.Cells("id").Value)
            Dim username As String = dgvUtenti.CurrentRow.Cells("username").Value.ToString()
            Dim ruolo As String = cmbRuoliDisponibili.SelectedItem.ToString()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' Inserisce il ruolo solo se non esiste già per quell'utente
                Dim sql As String =
                    "INSERT INTO UserRoles (user_id, role_id) " &
                    "SELECT @uid, r.id " &
                    "FROM Roles r " &
                    "WHERE r.name = @role " &
                    "AND NOT EXISTS (" &
                    "   SELECT 1 FROM UserRoles ur " &
                    "   WHERE ur.user_id = @uid AND ur.role_id = r.id" &
                    ");"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@uid", userId)
                    cmd.Parameters.AddWithValue("@role", ruolo)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Audit
            AuditLogger.Registra("ROLE_ADD", "UTENTI", userId, $"Assegnato ruolo '{ruolo}' a '{username}'")

            ' Aggiorna UI
            CaricaRuoliUtenteSelezionato()
            CaricaUtenti()

        Catch ex As Exception
            MessageBox.Show("Errore assegnazione ruolo:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRimuoviRuolo_Click(sender As Object, e As EventArgs) Handles btnRimuoviRuolo.Click
        Try
            If dgvUtenti.CurrentRow Is Nothing Then
                MessageBox.Show("Seleziona un utente nella griglia.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If lstRuoliUtente.SelectedItem Is Nothing Then
                MessageBox.Show("Seleziona un ruolo da rimuovere nella lista.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim userId As Integer = Convert.ToInt32(dgvUtenti.CurrentRow.Cells("id").Value)
            Dim username As String = dgvUtenti.CurrentRow.Cells("username").Value.ToString()
            Dim ruolo As String = lstRuoliUtente.SelectedItem.ToString()

            ' Sicurezza: non permettere di togliere ADMIN all'utente admin
            If username.Trim().ToLower() = "admin" AndAlso ruolo.Trim().ToUpper() = "ADMIN" Then
                MessageBox.Show("Non puoi rimuovere il ruolo ADMIN dall'utente admin.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "DELETE FROM UserRoles " &
                    "WHERE user_id=@uid " &
                    "AND role_id = (SELECT id FROM Roles WHERE name=@role);"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@uid", userId)
                    cmd.Parameters.AddWithValue("@role", ruolo)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Audit
            AuditLogger.Registra("ROLE_REMOVE", "UTENTI", userId, $"Rimosso ruolo '{ruolo}' da '{username}'")

            ' Aggiorna UI
            CaricaRuoliUtenteSelezionato()
            CaricaUtenti()

        Catch ex As Exception
            MessageBox.Show("Errore rimozione ruolo:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
