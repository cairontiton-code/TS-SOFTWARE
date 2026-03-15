Imports System.Data.SQLite

Public Class FrmGruppiProfili

    Private _stoCaricando As Boolean = False

    ' Rappresenta un nodo del DB agganciato al TreeView
    Private Class NodoGruppo
        Public Property Id As Integer
        Public Property PadreId As Integer?
        Public Property Tipo As String
        Public Property Nome As String
        Public Property CodiceStampa As String   ' <<< AGGIUNGI
        Public Property IsActive As Boolean
    End Class

    Private Sub FrmGruppiProfili_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AssicuraTabellaGruppiProfili()

        ' Carica tipi nella Combo
        cmbTipoNodo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoNodo.Items.Clear()
        cmbTipoNodo.Items.AddRange(New Object() {"MATERIALE", "MARCA", "SERIE", "FAMIGLIA"})
        cmbTipoNodo.SelectedIndex = 0

        ' Carica tree dal DB
        CaricaAlberoDaDb()

    End Sub


    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    ' =========================
    ' TREEVIEW - SELECT
    ' =========================
    Private Sub twGruppi_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles twGruppi.AfterSelect
        If _stoCaricando Then Exit Sub
        If twGruppi.SelectedNode Is Nothing Then Exit Sub

        Dim n = TryCast(twGruppi.SelectedNode.Tag, NodoGruppo)
        If n Is Nothing Then Exit Sub

        txtNomeGruppo.Text = n.Nome
        txtCodiceStampa.Text = n.CodiceStampa
        chkAttivo.Checked = n.IsActive


        Dim idx = cmbTipoNodo.FindStringExact(n.Tipo)
        If idx >= 0 Then cmbTipoNodo.SelectedIndex = idx
    End Sub

    ' =========================
    ' LOAD TREE FROM DB
    ' - Carica tutti i nodi da GruppiProfili
    ' - Aggancia ogni record al TreeNode.Tag (NodoGruppo)
    ' - Gestisce gerarchia con padre_id
    ' - Colora in grigio i nodi non attivi
    ' - ✅ Carica anche CodiceStampa
    ' =========================
    Private Sub CaricaAlberoDaDb()
        Try
            _stoCaricando = True
            twGruppi.Nodes.Clear()

            Dim lista As New List(Of NodoGruppo)()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                ' Query completa (include CodiceStampa)
                Dim sql As String =
                "SELECT id, padre_id, tipo, nome, CodiceStampa, is_active, ordine " &
                "FROM GruppiProfili " &
                "ORDER BY IFNULL(padre_id, 0), ordine, nome;"

                Using cmd As New SQLiteCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()

                            ' Costruisco record NodoGruppo dal DB
                            Dim n As New NodoGruppo With {
                            .Id = Convert.ToInt32(rd("id")),
                            .Tipo = rd("tipo").ToString(),
                            .Nome = rd("nome").ToString(),
                            .CodiceStampa = If(IsDBNull(rd("CodiceStampa")), "", rd("CodiceStampa").ToString()),
                            .IsActive = (Convert.ToInt32(rd("is_active")) = 1)
                        }

                            ' padre_id può essere NULL
                            If IsDBNull(rd("padre_id")) Then
                                n.PadreId = Nothing
                            Else
                                n.PadreId = Convert.ToInt32(rd("padre_id"))
                            End If

                            lista.Add(n)
                        End While
                    End Using
                End Using
            End Using

            ' Mappa id -> TreeNode (serve per collegare i figli ai padri)
            Dim map As New Dictionary(Of Integer, TreeNode)()

            ' 1) Creo tutti i TreeNode
            For Each n In lista
                Dim tn As New TreeNode(n.Nome) With {.Tag = n}

                ' Se non attivo lo mostro grigio
                If Not n.IsActive Then tn.ForeColor = Color.Gray

                map(n.Id) = tn
            Next

            ' 2) Aggancio figli ai padri usando padre_id
            For Each n In lista
                Dim tn = map(n.Id)

                If n.PadreId.HasValue AndAlso map.ContainsKey(n.PadreId.Value) Then
                    map(n.PadreId.Value).Nodes.Add(tn)
                Else
                    twGruppi.Nodes.Add(tn)
                End If
            Next

            twGruppi.ExpandAll()

        Catch ex As Exception
            MessageBox.Show("Errore caricamento gruppi profili: " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricando = False
        End Try
    End Sub

    ' =========================
    ' INSERT DB
    ' =========================
    Private Function InserisciGruppoDb(padreId As Integer?, tipo As String, nome As String) As Integer
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "INSERT INTO GruppiProfili (padre_id, tipo, nome, is_active, ordine) " &
                "VALUES (@padre_id, @tipo, @nome, 1, 0);"

            Using cmd As New SQLiteCommand(sql, conn)
                If padreId.HasValue Then
                    cmd.Parameters.AddWithValue("@padre_id", padreId.Value)
                Else
                    cmd.Parameters.AddWithValue("@padre_id", DBNull.Value)
                End If

                cmd.Parameters.AddWithValue("@tipo", tipo)
                cmd.Parameters.AddWithValue("@nome", nome.Trim())
                cmd.ExecuteNonQuery()
            End Using

            Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn)
                Return Convert.ToInt32(cmdId.ExecuteScalar())
            End Using
        End Using
    End Function

    ' =========================
    ' BUTTONS
    ' =========================
    Private Sub btnNuovoPadre_Click(sender As Object, e As EventArgs) Handles btnNuovoPadre.Click
        Try
            Dim tipo As String = cmbTipoNodo.SelectedItem.ToString()
            Dim nome As String = "NUOVO GRUPPO"

            Dim newId As Integer = InserisciGruppoDb(Nothing, tipo, nome)

            Dim rec As New NodoGruppo With {.Id = newId, .PadreId = Nothing, .Tipo = tipo, .Nome = nome, .IsActive = True}
            Dim tn As New TreeNode(nome) With {.Tag = rec}

            twGruppi.Nodes.Add(tn)
            twGruppi.SelectedNode = tn
            txtNomeGruppo.Focus()

        Catch ex As Exception
            MessageBox.Show("Errore nuovo padre: " & ex.Message)
        End Try
    End Sub

    Private Sub btnNuovoFiglio_Click(sender As Object, e As EventArgs) Handles btnNuovoFiglio.Click
        If twGruppi.SelectedNode Is Nothing Then
            MessageBox.Show("Seleziona un nodo padre prima.", "Attenzione")
            Exit Sub
        End If

        Dim padreRec = TryCast(twGruppi.SelectedNode.Tag, NodoGruppo)
        If padreRec Is Nothing Then Exit Sub

        Try
            Dim tipo As String = cmbTipoNodo.SelectedItem.ToString()
            Dim nome As String = "NUOVO FIGLIO"

            Dim newId As Integer = InserisciGruppoDb(padreRec.Id, tipo, nome)

            Dim rec As New NodoGruppo With {.Id = newId, .PadreId = padreRec.Id, .Tipo = tipo, .Nome = nome, .IsActive = True}
            Dim tn As New TreeNode(nome) With {.Tag = rec}

            twGruppi.SelectedNode.Nodes.Add(tn)
            twGruppi.SelectedNode.Expand()
            twGruppi.SelectedNode = tn
            txtNomeGruppo.Focus()

        Catch ex As Exception
            MessageBox.Show("Errore nuovo figlio: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' SAVE (UPDATE DB)
    ' - aggiorna: tipo, nome, CodiceStampa, is_active
    ' - aggiorna anche l'oggetto in memoria (Tag) e il TreeNode
    ' =========================
    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click

        If twGruppi.SelectedNode Is Nothing Then Exit Sub

        Dim rec = TryCast(twGruppi.SelectedNode.Tag, NodoGruppo)
        If rec Is Nothing Then Exit Sub

        ' -------------------------
        ' Validazioni
        ' -------------------------
        Dim nomeNew As String = txtNomeGruppo.Text.Trim()
        If nomeNew = "" Then
            MessageBox.Show("Inserisci un nome.", "Attenzione")
            Exit Sub
        End If

        Dim tipoNew As String = cmbTipoNodo.SelectedItem.ToString()
        Dim attivoNew As Boolean = chkAttivo.Checked
        Dim codiceStampaNew As String = txtCodiceStampa.Text.Trim()

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                "UPDATE GruppiProfili " &
                "SET tipo=@tipo, " &
                "    nome=@nome, " &
                "    CodiceStampa=@CodiceStampa, " &
                "    is_active=@attivo " &
                "WHERE id=@id;"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@tipo", tipoNew)
                    cmd.Parameters.AddWithValue("@nome", nomeNew)
                    cmd.Parameters.AddWithValue("@CodiceStampa", codiceStampaNew)
                    cmd.Parameters.AddWithValue("@attivo", If(attivoNew, 1, 0))
                    cmd.Parameters.AddWithValue("@id", rec.Id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' -------------------------
            ' Aggiorna oggetto in memoria
            ' -------------------------
            rec.Nome = nomeNew
            rec.Tipo = tipoNew
            rec.CodiceStampa = codiceStampaNew
            rec.IsActive = attivoNew

            ' -------------------------
            ' Aggiorna TreeNode visivamente
            ' (qui mostriamo solo il Nome)
            ' -------------------------
            twGruppi.SelectedNode.Text = nomeNew
            twGruppi.SelectedNode.ForeColor = If(attivoNew, Color.Black, Color.Gray)

            MessageBox.Show("Salvato.", "OK")

        Catch ex As Exception
            MessageBox.Show("Errore salvataggio: " & ex.Message)
        End Try

    End Sub

    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click
        If twGruppi.SelectedNode Is Nothing Then Exit Sub

        Dim rec = TryCast(twGruppi.SelectedNode.Tag, NodoGruppo)
        If rec Is Nothing Then Exit Sub

        Dim ris = MessageBox.Show("Vuoi disattivare questo gruppo?", "Conferma", MessageBoxButtons.YesNo)
        If ris <> DialogResult.Yes Then Exit Sub

        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()
                Using cmd As New SQLiteCommand("UPDATE GruppiProfili SET is_active=0 WHERE id=@id;", conn)
                    cmd.Parameters.AddWithValue("@id", rec.Id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            rec.IsActive = False
            chkAttivo.Checked = False
            twGruppi.SelectedNode.ForeColor = Color.Gray

            MessageBox.Show("Gruppo disattivato.", "OK")

        Catch ex As Exception
            MessageBox.Show("Errore disattivazione: " & ex.Message)
        End Try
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
    ' ASSICURA TABELLA DB: GruppiProfili
    ' ------------------------------------------------------------
    Private Sub AssicuraTabellaGruppiProfili()
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Using cmd As New SQLiteCommand(conn)

                    ' 1) Crea tabella se non esiste
                    cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS GruppiProfili (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    padre_id INTEGER NULL,
                    tipo TEXT NOT NULL,
                    nome TEXT NOT NULL,
                    CodiceStampa TEXT DEFAULT '',
                    is_active INTEGER DEFAULT 1,
                    ordine INTEGER DEFAULT 0
                );"
                    cmd.ExecuteNonQuery()

                    ' 2) Se la tabella esiste già, assicura le colonne (versioni vecchie DB)
                    EnsureColumn(conn, "GruppiProfili", "padre_id", "INTEGER NULL")
                    EnsureColumn(conn, "GruppiProfili", "tipo", "TEXT NOT NULL DEFAULT ''")
                    EnsureColumn(conn, "GruppiProfili", "nome", "TEXT NOT NULL DEFAULT ''")
                    EnsureColumn(conn, "GruppiProfili", "CodiceStampa", "TEXT DEFAULT ''") ' <<< NUOVA COLONNA
                    EnsureColumn(conn, "GruppiProfili", "is_active", "INTEGER DEFAULT 1")
                    EnsureColumn(conn, "GruppiProfili", "ordine", "INTEGER DEFAULT 0")

                    ' 3) Indici utili
                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_gruppiprofili_padre ON GruppiProfili(padre_id);"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_gruppiprofili_tipo ON GruppiProfili(tipo);"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "CREATE INDEX IF NOT EXISTS idx_gruppiprofili_active ON GruppiProfili(is_active);"
                    cmd.ExecuteNonQuery()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Errore creazione tabella (GruppiProfili):" & vbCrLf & ex.Message,
                        "Errore DB", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub tsbSalva_Click(sender As Object, e As EventArgs) Handles tsbSalva.Click

    End Sub
End Class
