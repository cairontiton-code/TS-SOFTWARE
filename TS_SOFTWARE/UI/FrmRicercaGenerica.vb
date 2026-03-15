Imports System.Data.SQLite
Imports System.Collections.Generic

Public Class FrmRicercaGenerica
    Public Property ConnStrOverride As String = ""

    Public Property Config As RicercaConfig
    Public Property SelectedId As Integer = 0

    Private ReadOnly _timer As New Timer()
    ' Area testo quota traversi/montanti
    Private _rectTestoQuotaHover As RectangleF = RectangleF.Empty
    Private _hoverTestoQuota As Boolean = False

    Private Function GetConnString() As String
        If Not String.IsNullOrWhiteSpace(ConnStrOverride) Then
            Return ConnStrOverride
        End If

        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function


    Private Sub FrmRicercaGenerica_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If Config Is Nothing Then
            MessageBox.Show("Config mancante per la ricerca.", "Errore",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        Me.Text = Config.Titolo

        ' Impostazioni griglia
        dgvRisultati.ReadOnly = True
        dgvRisultati.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRisultati.MultiSelect = False
        dgvRisultati.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Popola ComboBox "campo ricerca"
        PopolaComboCampoRicerca()

        ' Timer: ricerca mentre scrivi (debounce)
        _timer.Interval = 350
        AddHandler _timer.Tick, AddressOf Timer_Tick

        ' Primo caricamento (senza filtro)
        CaricaRisultati("")
    End Sub

    Private Sub PopolaComboCampoRicerca()
        cmbCampoRicerca.Items.Clear()
        cmbCampoRicerca.Items.Add("TUTTI")

        If Config.CampiVisibili IsNot Nothing AndAlso Config.CampiVisibili.Count > 0 Then
            For Each kv In Config.CampiVisibili
                cmbCampoRicerca.Items.Add(kv.Value) ' etichetta bella
            Next
        End If

        cmbCampoRicerca.SelectedIndex = 0
        cmbCampoRicerca.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub txtCerca_TextChanged(sender As Object, e As EventArgs) Handles txtCerca.TextChanged
        _timer.Stop()
        _timer.Start()
    End Sub

    Private Sub txtCerca_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCerca.KeyDown
        If e.KeyCode = Keys.Enter Then
            _timer.Stop()
            CaricaRisultati(txtCerca.Text)
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnCerca_Click(sender As Object, e As EventArgs) Handles btnCerca.Click
        _timer.Stop()
        CaricaRisultati(txtCerca.Text)
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        _timer.Stop()
        CaricaRisultati(txtCerca.Text)
    End Sub

    Private Sub dgvRisultati_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRisultati.CellDoubleClick
        ApriSelezionato()
    End Sub

    Private Sub btnApri_Click(sender As Object, e As EventArgs) Handles btnApri.Click
        ApriSelezionato()
    End Sub

    Private Sub btnChiudi_Click(sender As Object, e As EventArgs) Handles btnChiudi.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub ApriSelezionato()
        If dgvRisultati.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona una riga.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If Not dgvRisultati.Columns.Contains(Config.CampoId) Then
            MessageBox.Show($"Colonna ID '{Config.CampoId}' non trovata nei risultati.", "Errore",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        SelectedId = Convert.ToInt32(dgvRisultati.CurrentRow.Cells(Config.CampoId).Value)

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub CaricaRisultati(filtro As String)
        Try
            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String = Config.SqlBase.Trim()

                ' Applica filtro in base alla ComboBox
                If Not String.IsNullOrWhiteSpace(filtro) Then

                    Dim scelta As String = If(cmbCampoRicerca.SelectedItem, "TUTTI").ToString()

                    If scelta = "TUTTI" Then
                        ' Cerca su tutti i campi definiti in CampiRicerca
                        If Config.CampiRicerca IsNot Nothing AndAlso Config.CampiRicerca.Count > 0 Then
                            sql &= " AND ("
                            For i As Integer = 0 To Config.CampiRicerca.Count - 1
                                If i > 0 Then sql &= " OR "
                                sql &= $"{Config.CampiRicerca(i)} LIKE @f"
                            Next
                            sql &= ") "
                        End If
                    Else
                        ' Cerca su un campo singolo scelto
                        Dim campoSql As String = TrovaCampoSqlDaEtichetta(scelta)
                        If campoSql <> "" Then
                            sql &= $" AND {campoSql} LIKE @f "
                        End If
                    End If
                End If

                ' ORDER BY (facoltativo)
                If Not String.IsNullOrWhiteSpace(Config.OrderBy) Then
                    sql &= " ORDER BY " & Config.OrderBy
                End If

                Using cmd As New SQLiteCommand(sql, conn)
                    If Not String.IsNullOrWhiteSpace(filtro) AndAlso sql.Contains("@f") Then
                        cmd.Parameters.AddWithValue("@f", "%" & filtro.Trim() & "%")
                    End If

                    Using da As New SQLiteDataAdapter(cmd)
                        Dim dt As New DataTable()
                        da.Fill(dt)
                        dgvRisultati.DataSource = dt
                    End Using
                End Using
            End Using

            ' Nascondi ID
            If dgvRisultati.Columns.Contains(Config.CampoId) Then
                dgvRisultati.Columns(Config.CampoId).Visible = False
            End If

        Catch ex As Exception
            MessageBox.Show("Errore ricerca:" & vbCrLf & ex.Message,
                                "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function TrovaCampoSqlDaEtichetta(etichetta As String) As String
        If Config.CampiVisibili Is Nothing Then Return ""

        For Each kv In Config.CampiVisibili
            If kv.Value = etichetta Then
                Return kv.Key ' nome campo SQL
            End If
        Next

        Return ""
    End Function

End Class
