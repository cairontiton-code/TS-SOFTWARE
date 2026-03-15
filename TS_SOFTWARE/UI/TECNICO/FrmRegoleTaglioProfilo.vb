Option Strict On
Imports System.Globalization
Imports System.Linq

Public Class FrmRegoleTaglioProfilo

    '========================================================
    ' INPUT/OUTPUT tra dtComposizioneTaglio e questa form
    '========================================================

    ' Stringa con ID regole già associate (es: "1;5;9")
    Public Property RegoleIdsIniziali As String = ""

    ' Stringa con ID regole dopo la modifica (es: "1;9")
    Public Property RegoleIdsFinali As String = ""

    ' ID del ProfiloBase (origine) per cui stiamo gestendo le regole
    Public Property OrigineId As Integer = 0

    ' Lista ID regole associate (interno form)
    Private ReadOnly _regoleIds As New List(Of Integer)

    '========================================================
    ' LOAD
    '========================================================
    Private Sub FrmRegoleTaglioProfilo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If OrigineId <= 0 Then
            MessageBox.Show("OrigineId non valido.", "Errore",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Me.Text = $"Regole Taglio Profilo (ID={OrigineId})"

        InizializzaTipoRegola()
        InizializzaDtRegole()

        ' Carico regole iniziali dentro lista interna
        _regoleIds.Clear()
        AggiungiIdsDaStringa(RegoleIdsIniziali, _regoleIds)
        RiempiGrigliaDaLista()

        RegoleIdsFinali = RegoleIdsIniziali

    End Sub

    '========================================================
    ' INIT UI
    '========================================================
    Private Sub InizializzaTipoRegola()
        ' Evita errori se non esiste
        If cmbTipoRegola Is Nothing Then Exit Sub

        cmbTipoRegola.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoRegola.Items.Clear()
        cmbTipoRegola.Items.Add("Quantità")
        cmbTipoRegola.Items.Add("Taglio")
        cmbTipoRegola.Items.Add("Esclusione")
        cmbTipoRegola.SelectedIndex = 0
    End Sub

    Private Sub InizializzaDtRegole()
        If dtRegole Is Nothing Then Exit Sub

        With dtRegole
            .DataSource = Nothing
            .AutoGenerateColumns = False
            .Columns.Clear()

            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False

            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .ReadOnly = True
        End With

        ' ID (nascosto)
        dtRegole.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colRegolaId",
            .HeaderText = "ID",
            .Visible = False
        })

        ' Nome regola (per ora finto)
        dtRegole.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colNomeRegola",
            .HeaderText = "Nome Regola",
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        ' Elimina
        dtRegole.Columns.Add(New DataGridViewButtonColumn With {
            .Name = "colElimina",
            .HeaderText = "",
            .Width = 40,
            .Text = "🗑",
            .UseColumnTextForButtonValue = True
        })

        For Each c As DataGridViewColumn In dtRegole.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    '========================================================
    ' PARSER "1;5;9" -> List(Of Integer)
    '========================================================
    Private Sub AggiungiIdsDaStringa(idsStr As String, target As List(Of Integer))
        If target Is Nothing Then Exit Sub
        If String.IsNullOrWhiteSpace(idsStr) Then Exit Sub

        Dim parts() As String = idsStr.Split(";"c)
        For Each p In parts
            Dim s As String = p.Trim()
            If s = "" Then Continue For

            Dim n As Integer
            If Integer.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, n) Then
                If n > 0 AndAlso Not target.Contains(n) Then
                    target.Add(n)
                End If
            End If
        Next
    End Sub

    Private Function ListaToString(ids As List(Of Integer)) As String
        If ids Is Nothing OrElse ids.Count = 0 Then Return ""
        ids.Sort()
        Return String.Join(";", ids)
    End Function

    '========================================================
    ' GRIGLIA
    '========================================================
    Private Sub RiempiGrigliaDaLista()
        If dtRegole Is Nothing Then Exit Sub

        dtRegole.Rows.Clear()

        For Each id As Integer In _regoleIds.OrderBy(Function(x) x)
            Dim idx As Integer = dtRegole.Rows.Add()
            dtRegole.Rows(idx).Cells("colRegolaId").Value = id
            dtRegole.Rows(idx).Cells("colNomeRegola").Value = $"Regola #{id}" ' per ora finto
        Next
    End Sub

    Private Sub dtRegole_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dtRegole.CellContentClick

        If e.RowIndex < 0 Then Exit Sub

        Dim nomeCol As String = dtRegole.Columns(e.ColumnIndex).Name
        If nomeCol <> "colElimina" Then Exit Sub

        Dim idObj = dtRegole.Rows(e.RowIndex).Cells("colRegolaId").Value
        If idObj Is Nothing OrElse IsDBNull(idObj) Then Exit Sub

        Dim id As Integer = Convert.ToInt32(idObj)

        Dim ris = MessageBox.Show($"Eliminare la regola {id}?", "Conferma",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ris <> DialogResult.Yes Then Exit Sub

        _regoleIds.Remove(id)
        RiempiGrigliaDaLista()
    End Sub

    '========================================================
    ' + AGGIUNGI REGOLA (per ora InputBox con ID)
    '========================================================
    Private Sub btnAggiungiRegola_Click(sender As Object, e As EventArgs) Handles btnAggiungiRegola.Click

        Dim s As String = Microsoft.VisualBasic.Interaction.InputBox(
            "Inserisci ID regola (numero):", "Aggiungi Regola", "")

        s = s.Trim()
        If s = "" Then Exit Sub

        Dim id As Integer
        If Not Integer.TryParse(s, id) OrElse id <= 0 Then
            MessageBox.Show("ID non valido.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If _regoleIds.Contains(id) Then
            MessageBox.Show("Regola già presente.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        _regoleIds.Add(id)
        RiempiGrigliaDaLista()
    End Sub

    '========================================================
    ' SALVA / ANNULLA
    '========================================================
    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub btnSalva_Click(sender As Object, e As EventArgs) Handles btnSalva.Click
        ' Ritorno la stringa aggiornata
        RegoleIdsFinali = ListaToString(_regoleIds)

        DialogResult = DialogResult.OK
        Close()
    End Sub

End Class
