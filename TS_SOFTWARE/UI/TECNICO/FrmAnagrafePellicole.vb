Option Strict On
Imports System.Data
Imports System.Data.SQLite
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Public Class FrmAnagrafePellicole
    '========================================================
    ' IMMAGINE: selezione temporanea per NUOVA pellicola
    '========================================================
    Private _imgSorgenteSelezionata As String = ""   ' percorso file scelto dall'utente
    Private _imgFileSalvato As String = ""           ' nome file salvato in PELLICOLE (es: 117900_ABC123.png)
    Private _newFornitoreCreato As Boolean = False
    ' True SOLO quando stai creando una nuova pellicola

    '========================================================
    ' CHIAVE riga selezionata in dgvChiUtilizza (per UPDATE sicuro)
    '========================================================
    Private _selMarcaId As Integer = 0
    Private _selCodComm As String = ""
    Private _selPellicolaId As Integer = 0

    ' Nome file immagine già salvato in \PELLICOLE\ (es: 123_ABC.png)


    '========================================================
    ' DATI in memoria (Pellicole)
    '========================================================
    Private _dtPellicole As DataTable = Nothing
    Private _dvPellicole As DataView = Nothing

    '========================================================
    ' DATI in memoria (ChiUtilizza)
    '========================================================
    Private _dtChiUtilizza As DataTable = Nothing
    Private _dvChiUtilizza As DataView = Nothing

    ' Evita eventi durante Load / cambio DataSource
    Private _isLoading As Boolean = False

    ' Estensioni immagini ammesse
    Private ReadOnly _extImg() As String = {".png", ".jpg", ".jpeg", ".bmp"}

    '========================================================
    ' Voce stabile per ComboBox / CheckedListBox
    ' (visualizza Nome, salva Id)
    '========================================================
    Private Class VoceIdNome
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

    '========================================================
    ' DB
    '========================================================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    '========================================================
    ' LOAD
    '========================================================
    Private Sub FrmAnagrafePellicole_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isLoading = True

        '========================================================
        ' SETUP GRIGLIE
        '========================================================
        SetupGrigliaPellicole()
        SetupGrigliaChiUtilizza()

        '========================================================
        ' EVENTI
        '========================================================
        ' NON SERVONO AddHandler se le Sub hanno già "Handles ..."
        ' (evita chiamate doppie)
        '
        'AddHandler txtCercaPellicola.TextChanged, AddressOf txtCercaPellicola_TextChanged
        'AddHandler txtCercaChiUtilizza.TextChanged, AddressOf txtCercaChiUtilizza_TextChanged
        'AddHandler dgFornitorePellicole.SelectionChanged, AddressOf dgFornitorePellicole_SelectionChanged
        'AddHandler dgvChiUtilizza.CellClick, AddressOf dgvChiUtilizza_CellClick
        'AddHandler cmbMarcaProfilo.SelectedIndexChanged, AddressOf cmbMarcaProfilo_SelectedIndexChanged
        'AddHandler cmbFornitorePellicola.Validating, AddressOf cmbFornitorePellicola_Validating
        'AddHandler cmbFornitorePellicola.SelectedIndexChanged, AddressOf cmbFornitorePellicola_SelectedIndexChanged

        '========================================================
        ' CARICAMENTO COMBO
        '========================================================
        CaricaFornitoriPellicola()
        CaricaComboMarcaProfilo_TutteMarche()
        CaricaComboBaseCorpo()
        CaricaComboGuarnizione()

        '========================================================
        ' PULIZIA EDITOR
        '========================================================
        PulisciEditorAssociazione()

        '========================================================
        ' CARICAMENTO DATI PRINCIPALI
        '========================================================
        CaricaGrigliaPellicoleCatalogo()
        SelezionaPrimaRigaSicura()

        _isLoading = False
    End Sub



    '========================================================
    ' Setup griglia pellicole (dgFornitorePellicole)
    '========================================================
    Private Sub SetupGrigliaPellicole()
        With dgFornitorePellicole
            .AutoGenerateColumns = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .RowHeadersVisible = False
            .AllowUserToResizeColumns = True
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .Columns.Clear()

            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "id", .DataPropertyName = "id", .Visible = False})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "fornitore", .DataPropertyName = "fornitore", .HeaderText = "Marchio", .Width = 110})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "codice_catalogo", .DataPropertyName = "codice_catalogo", .HeaderText = "Codice", .Width = 90})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "codice_6cifre", .DataPropertyName = "codice_6cifre", .Visible = False})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "nome", .DataPropertyName = "nome", .HeaderText = "Descrizione", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "finitura", .DataPropertyName = "finitura", .HeaderText = "Finitura", .Width = 110})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "immagine", .DataPropertyName = "immagine", .Visible = False})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "marchio_id", .DataPropertyName = "marchio_id", .Visible = False})

            ' >>>> COLORI per disegno (nascosti)
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "hex", .DataPropertyName = "hex", .Visible = False})

            ' FIX: usare SEMPRE lo stesso nome del DB -> color_border
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "color_border", .DataPropertyName = "color_border", .Visible = False})

            .Columns.Add(New DataGridViewCheckBoxColumn() With {
                .Name = "is_active",
                .DataPropertyName = "is_active",
                .HeaderText = "Attivo",
                .Width = 60,
                .ReadOnly = True,
                .TrueValue = 1,
                .FalseValue = 0,
                .IndeterminateValue = 0
            })
        End With
    End Sub


    '========================================================
    ' Setup griglia ChiUtilizza (DataGridView = dgvChiUtilizza)
    '========================================================
    Private Sub SetupGrigliaChiUtilizza()
        With dgvChiUtilizza
            .AutoGenerateColumns = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .RowHeadersVisible = False
            .AllowUserToResizeColumns = True
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .Columns.Clear()

            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "marca_gruppo_id", .DataPropertyName = "marca_gruppo_id", .Visible = False})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "sistema_id", .DataPropertyName = "sistema_id", .Visible = False})

            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "marca_gruppo_nome", .DataPropertyName = "marca_gruppo_nome", .HeaderText = "Marchio", .Width = 140})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "codice_commerciale", .DataPropertyName = "codice_commerciale", .HeaderText = "Cod. Comm.", .Width = 110})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "codice_profilo_num", .DataPropertyName = "codice_profilo_num", .HeaderText = "Cod. Num.", .Width = 90})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "descrizione_marca", .DataPropertyName = "descrizione_marca", .HeaderText = "Descrizione", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "corpo_base_id", .DataPropertyName = "corpo_base_id", .Visible = False})
            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "guarnizione_id", .DataPropertyName = "guarnizione_id", .Visible = False})

            .Columns.Add(New DataGridViewCheckBoxColumn() With {
                    .Name = "is_valid",
                    .DataPropertyName = "is_valid",
                    .HeaderText = "Valido",
                    .Width = 60,
                    .ReadOnly = True,
                    .TrueValue = 1,
                    .FalseValue = 0,
                    .IndeterminateValue = 0
                })

            .Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "tipo_rivestimento", .DataPropertyName = "tipo_rivestimento", .HeaderText = "Riv.", .Width = 60})
        End With
    End Sub

    '========================================================
    ' Carica griglia PellicoleCatalogo
    ' (INCLUDE hex + color_border per disegno)
    '========================================================
    Private Sub CaricaGrigliaPellicoleCatalogo()
        Dim dt As New DataTable()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
            "SELECT " &
            " pc.id, " &
            " pc.marchio_id AS marchio_id, " &
            " fp.nome AS fornitore, " &
            " pc.codice_catalogo AS codice_catalogo, " &
            " IFNULL(pc.codice_6cifre,'') AS codice_6cifre, " &   ' IMPORTANTISSIMO
            " pc.nome AS nome, " &
            " IFNULL(pc.finitura,'') AS finitura, " &
            " IFNULL(pc.immagine,'') AS immagine, " &
            " IFNULL(pc.is_active,0) AS is_active, " &
            " IFNULL(pc.hex,'') AS hex, " &
            " IFNULL(pc.color_border,'') AS color_border " &      ' FIX: alias uguale al DB
            "FROM PellicoleCatalogo pc " &
            "LEFT JOIN FornitoriPellicola fp ON fp.id = pc.marchio_id " &
            "ORDER BY fp.nome, pc.codice_catalogo;"

            Using da As New SQLiteDataAdapter(sql, conn)
                da.Fill(dt)
            End Using
        End Using

        _dtPellicole = dt
        _dvPellicole = New DataView(_dtPellicole)
        dgFornitorePellicole.DataSource = _dvPellicole
    End Sub



    '========================================================
    ' SelectionChanged pellicole -> dettaglio + carica ChiUtilizza
    '========================================================
    Private Sub dgFornitorePellicole_SelectionChanged(sender As Object, e As EventArgs) _
    Handles dgFornitorePellicole.SelectionChanged
        If _isLoading Then Return
        If dgFornitorePellicole.Rows.Count = 0 Then Return
        If dgFornitorePellicole.CurrentRow Is Nothing Then Return
        If dgFornitorePellicole.CurrentRow.IsNewRow Then Return

        AggiornaDettaglioDaRiga(dgFornitorePellicole.CurrentRow)

        Dim idPellicola As Integer = GetPellicolaIdSelezionata()
        If idPellicola > 0 Then
            CaricaChiUtilizzaPerPellicolaId(idPellicola)
        Else
            _dtChiUtilizza = Nothing
            _dvChiUtilizza = Nothing
            dgvChiUtilizza.DataSource = Nothing
        End If

        PulisciEditorAssociazione()
    End Sub

    '========================================================
    ' Carica ChiUtilizza per pellicola_id
    '========================================================
    Private Sub CaricaChiUtilizzaPerPellicolaId(pellicolaId As Integer)
        Dim dt As New DataTable()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
    "SELECT " &
    "  cpm.marca_gruppo_id, " &
    "  IFNULL(cpm.sistema_id,'') AS sistema_id, " &
    "  gp.nome AS marca_gruppo_nome, " &
    "  cpm.codice_commerciale, " &
    "  cpm.codice_profilo_num, " &
    "  cpm.descrizione_marca, " &
    "  IFNULL(cpm.is_valid,0) AS is_valid, " &
    "  IFNULL(cpm.tipo_rivestimento,0) AS tipo_rivestimento, " &
    "  IFNULL(cpm.corpo_base_id,0) AS corpo_base_id, " &
    "  IFNULL(cpm.guarnizione_id,0) AS guarnizione_id " &
    "FROM ColoriPerMarcaProfilo cpm " &
    "LEFT JOIN GruppiProfili gp ON gp.id = cpm.marca_gruppo_id " &
    "WHERE cpm.pellicola_id = @id " &
    "ORDER BY gp.nome, cpm.codice_commerciale;"


            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", pellicolaId)
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        _dtChiUtilizza = dt
        _dvChiUtilizza = New DataView(_dtChiUtilizza)

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True
        dgvChiUtilizza.DataSource = Nothing
        dgvChiUtilizza.DataSource = _dvChiUtilizza
        _isLoading = oldLoading

        If txtCercaChiUtilizza IsNot Nothing Then txtCercaChiUtilizza.Text = ""
        PulisciEditorAssociazione()
    End Sub

    '========================================================
    ' CLICK su ChiUtilizza -> carica editor controlli
    '========================================================
    Private Sub dgvChiUtilizza_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
    Handles dgvChiUtilizza.CellClick
        If e.RowIndex < 0 Then Return
        If dgvChiUtilizza.Rows.Count = 0 Then Return

        Dim row As DataGridViewRow = dgvChiUtilizza.Rows(e.RowIndex)
        If row Is Nothing OrElse row.IsNewRow Then Return

        CaricaEditorDaRigaChiUtilizza(row)
    End Sub

    '========================================================
    ' Ricerca pellicole
    '========================================================
    Private Sub txtCercaPellicola_TextChanged(sender As Object, e As EventArgs) _
    Handles txtCercaPellicola.TextChanged
        If _dvPellicole Is Nothing Then Return

        Dim testo As String = txtCercaPellicola.Text.Trim().Replace("'", "''")

        If testo = "" Then
            _dvPellicole.RowFilter = ""
        Else
            _dvPellicole.RowFilter =
                    $"Convert(fornitore,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(codice_catalogo,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(nome,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(finitura,'System.String') LIKE '%{testo}%'"
        End If

        SelezionaPrimaRigaSicura()
    End Sub

    '========================================================
    ' Ricerca ChiUtilizza
    '========================================================
    Private Sub txtCercaChiUtilizza_TextChanged(sender As Object, e As EventArgs) _
    Handles txtCercaChiUtilizza.TextChanged
        If _dvChiUtilizza Is Nothing Then Return

        Dim testo As String = txtCercaChiUtilizza.Text.Trim().Replace("'", "''")

        If testo = "" Then
            _dvChiUtilizza.RowFilter = ""
        Else
            _dvChiUtilizza.RowFilter =
                    $"Convert(marca_gruppo_nome,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(codice_commerciale,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(codice_profilo_num,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(descrizione_marca,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(tipo_rivestimento,'System.String') LIKE '%{testo}%' OR " &
                    $"Convert(sistema_id,'System.String') LIKE '%{testo}%'"
        End If
    End Sub

    '========================================================
    ' Seleziona prima riga pellicole
    '========================================================
    Private Sub SelezionaPrimaRigaSicura()
        If dgFornitorePellicole.Rows.Count = 0 Then
            chkAttivoPellicola.Checked = False
            PulisciImmagine()
            dgvChiUtilizza.DataSource = Nothing
            If picColore IsNot Nothing Then picColore.Image = Nothing
            Return
        End If

        dgFornitorePellicole.ClearSelection()
        dgFornitorePellicole.Rows(0).Selected = True
        dgFornitorePellicole.CurrentCell = dgFornitorePellicole.Rows(0).Cells("fornitore")

        AggiornaDettaglioDaRiga(dgFornitorePellicole.Rows(0))

        Dim idPellicola As Integer = GetPellicolaIdSelezionata()
        If idPellicola > 0 Then
            CaricaChiUtilizzaPerPellicolaId(idPellicola)
        Else
            dgvChiUtilizza.DataSource = Nothing
        End If
    End Sub

    '========================================================
    ' Legge pellicola_id selezionata
    '========================================================
    Private Function GetPellicolaIdSelezionata() As Integer
        If dgFornitorePellicole Is Nothing Then Return 0
        If dgFornitorePellicole.CurrentRow Is Nothing Then Return 0
        If dgFornitorePellicole.CurrentRow.IsNewRow Then Return 0

        Dim idPellicola As Integer = 0
        Dim vId = dgFornitorePellicole.CurrentRow.Cells("id").Value
        If vId IsNot Nothing AndAlso Not IsDBNull(vId) Then Integer.TryParse(vId.ToString(), idPellicola)
        Return idPellicola
    End Function

    '========================================================
    ' Dettaglio immagine + check + COMBO + TEXTBOX + DISEGNO COLORE
    '========================================================
    Private Sub AggiornaDettaglioDaRiga(row As DataGridViewRow)
        If row Is Nothing Then Return

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True  ' blocca eventi mentre aggiorni i controlli

        '<<< IMPORTANTISSIMO: se sto guardando una riga esistente, NON sono in "nuovo"
        _nuovaPellicolaMode = False

        Try
            '==============================
            ' 1) cmbFornitorePellicola (marchio_id)
            '==============================
            Dim marchioId As Integer = 0
            If row.DataGridView IsNot Nothing AndAlso row.DataGridView.Columns.Contains("marchio_id") Then
                Dim vMarchio = row.Cells("marchio_id").Value
                If vMarchio IsNot Nothing AndAlso Not IsDBNull(vMarchio) Then
                    Integer.TryParse(vMarchio.ToString(), marchioId)
                End If
            End If

            If cmbFornitorePellicola IsNot Nothing Then
                If marchioId > 0 Then
                    cmbFornitorePellicola.SelectedValue = marchioId
                Else
                    cmbFornitorePellicola.SelectedIndex = -1
                    cmbFornitorePellicola.Text = ""
                End If
            End If

            '==============================
            ' 2) chkAttivoPellicola (is_active)
            '==============================
            Dim attivo As Integer = 0
            If row.DataGridView.Columns.Contains("is_active") Then
                Dim vAtt = row.Cells("is_active").Value
                If vAtt IsNot Nothing AndAlso Not IsDBNull(vAtt) Then
                    If TypeOf vAtt Is Boolean Then
                        attivo = If(CBool(vAtt), 1, 0)
                    Else
                        Integer.TryParse(vAtt.ToString(), attivo)
                    End If
                End If
            End If
            If chkAttivoPellicola IsNot Nothing Then chkAttivoPellicola.Checked = (attivo = 1)

            '==============================
            ' 3) TextBox: Codice / 6 cifre / Nome / Finitura
            '==============================
            If txtCodiceCatalogo IsNot Nothing Then
                txtCodiceCatalogo.Text = If(row.Cells("codice_catalogo").Value, "").ToString()
            End If

            If txtCodice6cifre IsNot Nothing Then
                If row.DataGridView.Columns.Contains("codice_6cifre") Then
                    txtCodice6cifre.Text = If(row.Cells("codice_6cifre").Value, "").ToString()
                Else
                    txtCodice6cifre.Text = ""
                End If
            End If

            If txtNomePellicola IsNot Nothing Then
                txtNomePellicola.Text = If(row.Cells("nome").Value, "").ToString()
            End If

            If txtFinituraPellicola IsNot Nothing Then
                txtFinituraPellicola.Text = If(row.Cells("finitura").Value, "").ToString()
            End If

            '==============================
            ' 4) Immagine grande (opzionale)
            '==============================
            Dim nomeImg As String = If(row.Cells("immagine").Value, "").ToString().Trim()
            CaricaImmaginePellicola(nomeImg)

            '==============================
            ' 5) Preview colore (picColore)
            '==============================
            Dim hexTelaio As String = If(row.Cells("hex").Value, "").ToString().Trim()

            Dim hexBordo As String = ""
            If row.DataGridView.Columns.Contains("color_border") Then
                hexBordo = If(row.Cells("color_border").Value, "").ToString().Trim()
            End If

            Dim colTelaio As Color = ParseHexColor(hexTelaio, Color.Black)
            Dim colBordo As Color = ParseHexColor(hexBordo, Color.Black)

            If picColore IsNot Nothing Then
                DisegnaTelaioEVetro(picColore, colTelaio, colBordo)
            End If

        Catch ex As Exception
            MessageBox.Show("Errore AggiornaDettaglioDaRiga: " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = oldLoading
        End Try
    End Sub




    Private Sub TrySetTextBox(nome As String, valore As String)
        Dim found = Controls.Find(nome, True)
        If found IsNot Nothing AndAlso found.Length > 0 AndAlso TypeOf found(0) Is TextBox Then
            DirectCast(found(0), TextBox).Text = valore
        End If
    End Sub

    '========================================================
    ' Converte "#RRGGBB" in Color
    '========================================================
    Private Function ParseHexColor(hex As String, fallback As Color) As Color
        Try
            If String.IsNullOrWhiteSpace(hex) Then Return fallback
            hex = hex.Trim()

            If hex.StartsWith("#") Then hex = hex.Substring(1)
            If hex.Length <> 6 Then Return fallback

            Dim r As Integer = Convert.ToInt32(hex.Substring(0, 2), 16)
            Dim g As Integer = Convert.ToInt32(hex.Substring(2, 2), 16)
            Dim b As Integer = Convert.ToInt32(hex.Substring(4, 2), 16)

            Return Color.FromArgb(r, g, b)
        Catch
            Return fallback
        End Try
    End Function


    '========================================================
    ' Immagine
    '========================================================
    Private Sub PulisciImmagine()
        If picPellicola Is Nothing Then Return
        If picPellicola.Image IsNot Nothing Then
            Dim oldImg = picPellicola.Image
            picPellicola.Image = Nothing
            oldImg.Dispose()
        End If
    End Sub

    Private Sub CaricaImmaginePellicola(nomeFile As String)
        If picPellicola Is Nothing Then Return

        PulisciImmagine()
        If String.IsNullOrWhiteSpace(nomeFile) Then Return

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Return

        Dim cartella As String = Path.Combine(baseArchivi, "PELLICOLE")
        If Not Directory.Exists(cartella) Then Return

        Dim fullPath As String = Path.Combine(cartella, nomeFile)

        If Not File.Exists(fullPath) Then
            Dim nomeSenzaExt As String = Path.GetFileNameWithoutExtension(nomeFile)
            For Each ext In _extImg
                Dim p As String = Path.Combine(cartella, nomeSenzaExt & ext)
                If File.Exists(p) Then
                    fullPath = p
                    Exit For
                End If
            Next
        End If

        If Not File.Exists(fullPath) Then Return

        Dim bytes = File.ReadAllBytes(fullPath)
        Using ms As New MemoryStream(bytes)
            picPellicola.Image = Image.FromStream(ms)
        End Using
    End Sub

    '========================================================
    ' Editor: carica riga ChiUtilizza in controlli
    '========================================================
    Private Sub CaricaEditorDaRigaChiUtilizza(row As DataGridViewRow)
        If row Is Nothing Then Return

        Dim marcaId As Integer = 0
        Dim vMarca = row.Cells("marca_gruppo_id").Value
        If vMarca IsNot Nothing AndAlso Not IsDBNull(vMarca) Then Integer.TryParse(vMarca.ToString(), marcaId)

        CaricaComboMarcaProfiloSoloMarca(marcaId)

        txtCodiceCommerciale.Text = If(row.Cells("codice_commerciale").Value, "").ToString()
        txtCodiceProfiloNum.Text = If(row.Cells("codice_profilo_num").Value, "").ToString()
        txtDescrizioneMarca.Text = If(row.Cells("descrizione_marca").Value, "").ToString()

        Dim tipo As Integer = 0
        Dim vTipo = row.Cells("tipo_rivestimento").Value
        If vTipo IsNot Nothing AndAlso Not IsDBNull(vTipo) Then Integer.TryParse(vTipo.ToString(), tipo)

        rdbIntEst.Checked = (tipo = 1)
        rdbSoloEst.Checked = (tipo = 2)
        rdbSoloInt.Checked = (tipo = 3)

        CaricaSistemiFigliDelMarchio(marcaId)

        Dim sistemiStr As String = If(row.Cells("sistema_id").Value, "").ToString().Trim()
        SpuntaSistemiDaStringa(sistemiStr)
        '========================================================
        ' NUOVE COMBO: carica selezione da DB (id salvati)
        '========================================================
        Dim corpoBaseId As Integer = 0
        Dim guarnizioneId As Integer = 0

        Dim vCorpo = row.Cells("corpo_base_id").Value
        If vCorpo IsNot Nothing AndAlso Not IsDBNull(vCorpo) Then Integer.TryParse(vCorpo.ToString(), corpoBaseId)

        Dim vGua = row.Cells("guarnizione_id").Value
        If vGua IsNot Nothing AndAlso Not IsDBNull(vGua) Then Integer.TryParse(vGua.ToString(), guarnizioneId)

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True
        Try
            If cmbBaseCorpo IsNot Nothing Then
                If corpoBaseId > 0 Then
                    cmbBaseCorpo.SelectedValue = corpoBaseId
                Else
                    cmbBaseCorpo.SelectedIndex = -1
                    cmbBaseCorpo.Text = ""
                End If
            End If

            If cmbGuarnizione IsNot Nothing Then
                If guarnizioneId > 0 Then
                    cmbGuarnizione.SelectedValue = guarnizioneId
                Else
                    cmbGuarnizione.SelectedIndex = -1
                    cmbGuarnizione.Text = ""
                End If
            End If
        Finally
            _isLoading = oldLoading
        End Try
        '========================================================
        ' Salvo chiave selezione (serve per UPDATE sicuro)
        '========================================================
        _selPellicolaId = GetPellicolaIdSelezionata()

        _selMarcaId = 0
        Dim vM = row.Cells("marca_gruppo_id").Value
        If vM IsNot Nothing AndAlso Not IsDBNull(vM) Then Integer.TryParse(vM.ToString(), _selMarcaId)

        _selCodComm = If(row.Cells("codice_commerciale").Value, "").ToString().Trim()
        '========================================================
        ' Checkbox esterno: stato validità
        '========================================================
        Dim isValid As Integer = 0
        Dim vVal = row.Cells("is_valid").Value
        If vVal IsNot Nothing AndAlso Not IsDBNull(vVal) Then
            Integer.TryParse(vVal.ToString(), isValid)
        End If

        chkAssociazioneValida.Checked = (isValid = 1)

    End Sub

    '========================================================
    ' Editor: pulizia completa
    '========================================================
    '========================================================
    ' Editor: pulizia completa
    '========================================================
    Private Sub PulisciEditorAssociazione()
        '--------------------------------
        ' 0) Reset chiave selezione (UPDATE sicuro)
        '--------------------------------
        _selMarcaId = 0
        _selCodComm = ""
        _selPellicolaId = 0

        '--------------------------------
        ' 1) TextBox
        '--------------------------------
        If txtCodiceCommerciale IsNot Nothing Then txtCodiceCommerciale.Text = ""
        If txtCodiceProfiloNum IsNot Nothing Then txtCodiceProfiloNum.Text = ""
        If txtDescrizioneMarca IsNot Nothing Then txtDescrizioneMarca.Text = ""

        '--------------------------------
        ' 2) Radio
        '--------------------------------
        If rdbIntEst IsNot Nothing Then rdbIntEst.Checked = False
        If rdbSoloEst IsNot Nothing Then rdbSoloEst.Checked = False
        If rdbSoloInt IsNot Nothing Then rdbSoloInt.Checked = False

        '--------------------------------
        ' 3) Checkbox esterno (DEFAULT)
        '--------------------------------
        If chkAssociazioneValida IsNot Nothing Then
            chkAssociazioneValida.Checked = True   ' default: valido quando creo nuovo
        End If

        '--------------------------------
        ' 4) Combo nuove
        '--------------------------------
        If cmbBaseCorpo IsNot Nothing Then
            cmbBaseCorpo.SelectedIndex = -1
            cmbBaseCorpo.Text = ""
        End If

        If cmbGuarnizione IsNot Nothing Then
            cmbGuarnizione.SelectedIndex = -1
            cmbGuarnizione.Text = ""
        End If

        '--------------------------------
        ' 5) Sistemi: svuoto lista (poi si ricarica quando scegli Marca)
        '--------------------------------
        If clbSistemi IsNot Nothing Then clbSistemi.Items.Clear()

        '--------------------------------
        ' 6) Deseleziona riga griglia ChiUtilizza (ed evita CurrentCell “fantasma”)
        '--------------------------------
        If dgvChiUtilizza IsNot Nothing Then
            dgvChiUtilizza.ClearSelection()
            dgvChiUtilizza.CurrentCell = Nothing
        End If
    End Sub


    '========================================================
    ' Combo Marca
    '========================================================
    Private Sub PulisciComboMarca()
        If cmbMarcaProfilo Is Nothing Then Return
        cmbMarcaProfilo.DataSource = Nothing
        cmbMarcaProfilo.Items.Clear()
        cmbMarcaProfilo.Text = ""
        cmbMarcaProfilo.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub CaricaComboMarcaProfiloSoloMarca(marcaId As Integer)
        If cmbMarcaProfilo Is Nothing Then Return

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True

        cmbMarcaProfilo.DataSource = Nothing
        cmbMarcaProfilo.Items.Clear()

        Dim lista As New List(Of VoceIdNome)()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                    "SELECT id, nome " &
                    "FROM GruppiProfili " &
                    "WHERE UPPER(TRIM(IFNULL(tipo,'')))='MARCA' " &
                    "  AND IFNULL(is_active,1)=1 " &
                    "ORDER BY nome;"

            Using cmd As New SQLiteCommand(sql, conn)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        lista.Add(New VoceIdNome(Convert.ToInt32(r("id")), r("nome").ToString()))
                    End While
                End Using
            End Using
        End Using

        cmbMarcaProfilo.DisplayMember = "Nome"
        cmbMarcaProfilo.ValueMember = "Id"
        cmbMarcaProfilo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMarcaProfilo.DataSource = lista

        If marcaId > 0 Then
            cmbMarcaProfilo.SelectedValue = marcaId
        Else
            cmbMarcaProfilo.SelectedIndex = -1
        End If

        _isLoading = oldLoading
    End Sub

    '========================================================
    ' Cambio marca -> ricarica sistemi figli
    '========================================================
    Private Sub cmbMarcaProfilo_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles cmbMarcaProfilo.SelectedIndexChanged
        If _isLoading Then Return
        If cmbMarcaProfilo Is Nothing Then Return

        Dim marchioId As Integer = 0
        Dim voce = TryCast(cmbMarcaProfilo.SelectedItem, VoceIdNome)
        If voce IsNot Nothing Then
            marchioId = voce.Id
        Else
            Dim v = cmbMarcaProfilo.SelectedValue
            If v IsNot Nothing AndAlso Not IsDBNull(v) Then Integer.TryParse(v.ToString(), marchioId)
        End If

        If clbSistemi Is Nothing Then Return
        clbSistemi.Items.Clear()

        If marchioId > 0 Then
            CaricaSistemiFigliDelMarchio(marchioId)
        End If

        For i As Integer = 0 To clbSistemi.Items.Count - 1
            clbSistemi.SetItemChecked(i, False)
        Next
    End Sub

    '========================================================
    ' Sistemi figli del marchio
    '========================================================
    Private Sub CaricaSistemiFigliDelMarchio(marchioId As Integer)
        If clbSistemi Is Nothing Then Return
        clbSistemi.Items.Clear()
        If marchioId <= 0 Then Return

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                    "SELECT id, nome " &
                    "FROM GruppiProfili " &
                    "WHERE padre_id = @padre AND IFNULL(is_active,1)=1 " &
                    "ORDER BY ordine, nome;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@padre", marchioId)

                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim id As Integer = Convert.ToInt32(r("id"))
                        Dim nome As String = r("nome").ToString()
                        clbSistemi.Items.Add(New VoceIdNome(id, nome), False)
                    End While
                End Using
            End Using
        End Using
    End Sub

    '========================================================
    ' Spunta sistemi da stringa "1;2;3"
    '========================================================
    Private Sub SpuntaSistemiDaStringa(sistemiStr As String)
        If clbSistemi Is Nothing Then Return

        For i As Integer = 0 To clbSistemi.Items.Count - 1
            clbSistemi.SetItemChecked(i, False)
        Next

        If String.IsNullOrWhiteSpace(sistemiStr) Then Return

        Dim ids As New HashSet(Of Integer)()
        For Each p In sistemiStr.Split(";"c)
            Dim s As String = p.Trim()
            If s = "" Then Continue For
            Dim id As Integer
            If Integer.TryParse(s, id) Then ids.Add(id)
        Next

        For i As Integer = 0 To clbSistemi.Items.Count - 1
            Dim it = TryCast(clbSistemi.Items(i), VoceIdNome)
            If it IsNot Nothing AndAlso ids.Contains(it.Id) Then
                clbSistemi.SetItemChecked(i, True)
            End If
        Next
    End Sub
    '========================================================
    ' Disegno: bordo esterno bianco (spesso) + telaio (hex) + bordo telaio (color_border)
    ' Vetro ATTACCATO al telaio (nessun margine extra)
    '========================================================
    Private Sub DisegnaTelaioEVetro(pic As PictureBox, coloreTelaio As Color, coloreBordoTelaio As Color)
        If pic Is Nothing Then Exit Sub
        If pic.Width <= 0 OrElse pic.Height <= 0 Then Exit Sub

        Dim bmp As New Bitmap(pic.Width, pic.Height)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.White)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            '==============================
            ' MISURE (regola qui come vuoi)
            '==============================
            Dim margine As Integer = 14

            Dim spBordoEsternoBianco As Single = 18.0F   ' bordo esterno bianco più spesso
            Dim spTelaio As Single = 22.0F               ' telaio più spesso
            Dim spBordoTelaio As Single = 5.0F           ' bordo telaio (color_border) più evidente

            Dim w As Integer = pic.Width - margine * 2
            Dim h As Integer = pic.Height - margine * 2
            If w <= 20 OrElse h <= 20 Then Exit Sub

            ' Rettangolo esterno (dove disegno il bordo bianco)
            Dim rOut As New Rectangle(margine, margine, w, h)

            '==============================
            ' 1) BORDO ESTERNO BIANCO (spesso)
            '==============================
            Using pnWhite As New Pen(Color.White, spBordoEsternoBianco)
                pnWhite.Alignment = Drawing2D.PenAlignment.Inset
                g.DrawRectangle(pnWhite, rOut)
            End Using

            ' Rettangolo interno dopo il bordo bianco
            Dim insetWhite As Integer = CInt(Math.Ceiling(spBordoEsternoBianco))
            Dim rTelaio As New Rectangle(
                rOut.Left + insetWhite,
                rOut.Top + insetWhite,
                rOut.Width - insetWhite * 2,
                rOut.Height - insetWhite * 2
            )
            If rTelaio.Width <= 20 OrElse rTelaio.Height <= 20 Then Exit Sub

            '==============================
            ' 2) TELAIO (colore HEX) - spesso
            '==============================
            Using pnTelaio As New Pen(coloreTelaio, spTelaio)
                pnTelaio.Alignment = Drawing2D.PenAlignment.Inset
                g.DrawRectangle(pnTelaio, rTelaio)
            End Using

            '==============================
            ' 3) BORDO DEL TELAIO (color_border) - sopra al telaio
            '==============================
            Using pnBordo As New Pen(coloreBordoTelaio, spBordoTelaio)
                pnBordo.Alignment = Drawing2D.PenAlignment.Inset
                g.DrawRectangle(pnBordo, rTelaio)
            End Using

            '==============================
            ' 4) VETRO ATTACCATO AL TELAIO (nessun margine extra)
            '==============================
            Dim insetTelaio As Integer = CInt(Math.Ceiling(spTelaio))
            Dim rVetro As New Rectangle(
                rTelaio.Left + insetTelaio,
                rTelaio.Top + insetTelaio,
                rTelaio.Width - insetTelaio * 2,
                rTelaio.Height - insetTelaio * 2
            )

            If rVetro.Width > 5 AndAlso rVetro.Height > 5 Then
                ' riempimento azzurro chiaro
                Using brVetro As New SolidBrush(Color.FromArgb(170, 170, 210, 255))
                    g.FillRectangle(brVetro, rVetro)
                End Using

                ' bordo vetro azzurro chiaro "come il telaio" (qui uso proprio il coloreTelaio)
                Using pnVetro As New Pen(coloreTelaio, 3.0F)
                    pnVetro.Alignment = Drawing2D.PenAlignment.Inset
                    g.DrawRectangle(pnVetro, rVetro)
                End Using
            End If
        End Using

        ' assegna immagine in modo sicuro
        If pic.Image IsNot Nothing Then
            Dim old = pic.Image
            pic.Image = Nothing
            old.Dispose()
        End If
        pic.Image = bmp
    End Sub



    Private Function ColoreDaHex(hex As String) As Color
        Return ColorTranslator.FromHtml(hex)
    End Function

    Private Function ColoreBordoAutomatico(coloreBase As Color) As Color
        Dim luminanza As Integer =
            CInt(coloreBase.R * 0.299 + coloreBase.G * 0.587 + coloreBase.B * 0.114)

        ' chiaro → bordo scuro | scuro → bordo chiaro
        If luminanza > 140 Then
            Return Color.FromArgb(80, 80, 80)     ' quasi nero
        Else
            Return Color.FromArgb(230, 230, 230)  ' quasi bianco
        End If
    End Function

    '========================================================
    ' STEP 1 - Carica ComboBox Fornitore Pellicola (da tabella FornitoriPellicola)
    ' - Mostra Nome
    ' - Salva Id
    ' - Include solo is_active=1 (puoi cambiare se vuoi vedere anche i disattivi)
    '========================================================
    Private Sub CaricaFornitoriPellicola()
        If cmbFornitorePellicola Is Nothing Then Return

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True

        Try
            Dim lista As New List(Of VoceIdNome)()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                        "SELECT id, nome " &
                        "FROM FornitoriPellicola " &
                        "WHERE IFNULL(is_active,1)=1 " &
                        "ORDER BY nome;"

                Using cmd As New SQLiteCommand(sql, conn)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            Dim id As Integer = Convert.ToInt32(r("id"))
                            Dim nome As String = r("nome").ToString()
                            lista.Add(New VoceIdNome(id, nome))
                        End While
                    End Using
                End Using
            End Using

            cmbFornitorePellicola.DataSource = Nothing
            cmbFornitorePellicola.Items.Clear()

            cmbFornitorePellicola.DisplayMember = "Nome"
            cmbFornitorePellicola.ValueMember = "Id"
            cmbFornitorePellicola.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFornitorePellicola.DataSource = lista

            If lista.Count > 0 Then
                cmbFornitorePellicola.SelectedIndex = 0
            Else
                cmbFornitorePellicola.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show("Errore caricamento fornitori pellicola: " & ex.Message,
                                "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = oldLoading
        End Try
        cmbFornitorePellicola.DropDownStyle = ComboBoxStyle.DropDown
        cmbFornitorePellicola.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbFornitorePellicola.AutoCompleteSource = AutoCompleteSource.ListItems

    End Sub
    Private Sub cmbFornitorePellicola_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) _
     Handles cmbFornitorePellicola.Validating


        If _isLoading Then Return
        If cmbFornitorePellicola Is Nothing Then Return

        Dim nome As String = cmbFornitorePellicola.Text.Trim()
        If nome = "" Then Return

        ' Se l'utente sta scrivendo a mano, può restare un SelectedItem "vecchio"
        If cmbFornitorePellicola.DropDownStyle = ComboBoxStyle.DropDown Then
            If cmbFornitorePellicola.SelectedItem IsNot Nothing AndAlso
           String.Equals(cmbFornitorePellicola.Text.Trim(),
                         TryCast(cmbFornitorePellicola.SelectedItem, VoceIdNome)?.Nome,
                         StringComparison.OrdinalIgnoreCase) = False Then
                cmbFornitorePellicola.SelectedIndex = -1
            End If
        End If

        If cmbFornitorePellicola.SelectedItem IsNot Nothing Then Return

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim existingId As Integer = 0
            Dim sqlFind As String =
            "SELECT id FROM FornitoriPellicola " &
            "WHERE UPPER(TRIM(nome)) = UPPER(TRIM(@nome)) " &
            "LIMIT 1;"

            Using cmd As New SQLiteCommand(sqlFind, conn)
                cmd.Parameters.AddWithValue("@nome", nome)
                Dim obj = cmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    Integer.TryParse(obj.ToString(), existingId)
                End If
            End Using

            If existingId > 0 Then
                Dim oldLoading As Boolean = _isLoading
                _isLoading = True
                CaricaFornitoriPellicola()
                cmbFornitorePellicola.SelectedValue = existingId
                _isLoading = oldLoading

                If txtCodice6cifre IsNot Nothing Then txtCodice6cifre.Clear()
                If txtNomePellicola IsNot Nothing Then txtNomePellicola.Clear()
                If txtFinituraPellicola IsNot Nothing Then txtFinituraPellicola.Clear()
                If txtCodiceCatalogo IsNot Nothing Then txtCodiceCatalogo.Clear()
                Return
            End If

            Dim ris As DialogResult = MessageBox.Show(
            $"Il fornitore '{nome}' non esiste." & Environment.NewLine &
            "Vuoi aggiungerlo?",
            "Nuovo fornitore",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

            If ris = DialogResult.No Then Return

            Dim newId As Integer = 0
            Dim sqlIns As String =
            "INSERT INTO FornitoriPellicola(nome, is_active) VALUES (@nome, 1);" &
            "SELECT last_insert_rowid();"

            Using cmdIns As New SQLiteCommand(sqlIns, conn)
                cmdIns.Parameters.AddWithValue("@nome", nome)
                Dim newIdObj = cmdIns.ExecuteScalar()
                If newIdObj IsNot Nothing AndAlso Not IsDBNull(newIdObj) Then
                    Integer.TryParse(newIdObj.ToString(), newId)
                End If
            End Using

            Dim old As Boolean = _isLoading
            _isLoading = True
            CaricaFornitoriPellicola()
            If newId > 0 Then cmbFornitorePellicola.SelectedValue = newId
            _isLoading = old

            If txtCodice6cifre IsNot Nothing Then txtCodice6cifre.Clear()
            If txtNomePellicola IsNot Nothing Then txtNomePellicola.Clear()
            If txtFinituraPellicola IsNot Nothing Then txtFinituraPellicola.Clear()
            If txtCodiceCatalogo IsNot Nothing Then txtCodiceCatalogo.Clear()
        End Using
    End Sub

    '========================================================
    ' Evento: cambio fornitore -> se nuova pellicola, propone codice
    '========================================================
    Private Sub cmbFornitorePellicola_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles cmbFornitorePellicola.SelectedIndexChanged

        If _isLoading Then Return
        AssegnaNextCodiceCatalogoSeNuovo()
    End Sub



    Private Sub btnSalvaPellicola_Click(sender As Object, e As EventArgs) Handles btnSalvaPellicola.Click
        If _isLoading Then Return

        '========================================================
        ' 1) FORNITORE (solo esistente: qui NON creo nuovi fornitori)
        '========================================================
        Dim fornitoreId As Integer = 0
        Dim voce = TryCast(cmbFornitorePellicola.SelectedItem, VoceIdNome)
        If voce IsNot Nothing Then fornitoreId = voce.Id

        If fornitoreId <= 0 Then
            MessageBox.Show("Seleziona un fornitore pellicola.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '========================================================
        ' 2) DATI (codice_6cifre è TESTO)
        '========================================================
        Dim codiceCatalogo As String = If(txtCodiceCatalogo IsNot Nothing, txtCodiceCatalogo.Text.Trim(), "")
        Dim codice6 As String = If(txtCodice6cifre IsNot Nothing, txtCodice6cifre.Text.Trim(), "")
        Dim nome As String = If(txtNomePellicola IsNot Nothing, txtNomePellicola.Text.Trim(), "")
        Dim finitura As String = If(txtFinituraPellicola IsNot Nothing, txtFinituraPellicola.Text.Trim(), "")
        Dim isActive As Integer = If(chkAttivoPellicola IsNot Nothing AndAlso chkAttivoPellicola.Checked, 1, 0)

        If codiceCatalogo = "" OrElse codice6 = "" OrElse nome = "" Then
            MessageBox.Show("Compila tutti i campi obbligatori (Codice, 6 cifre/testo, Descrizione).",
                            "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '========================================================
        ' 3) IMMAGINE: DEVE essere già stata scelta col bottone immagine
        '========================================================
        If String.IsNullOrWhiteSpace(_pendingImageFileName) Then
            MessageBox.Show("Seleziona prima l'immagine (pulsante Immagine).", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then
            MessageBox.Show("Percorso archivi non configurato (AppConfig.LeggiPercorsoArchivi).",
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim cartellaDest As String = Path.Combine(baseArchivi, "PELLICOLE")
        If Not Directory.Exists(cartellaDest) Then Directory.CreateDirectory(cartellaDest)

        Dim fullImg As String = Path.Combine(cartellaDest, _pendingImageFileName)
        If Not File.Exists(fullImg) Then
            MessageBox.Show("Immagine non trovata: " & fullImg, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        '========================================================
        ' 4) HEX + COLOR_BORDER automatici dall’immagine
        '========================================================
        Dim colHex As Color = CalcolaColoreMedioDaImmagine(fullImg)
        Dim colBorder As Color = CalcolaBordoContrasto(colHex)

        Dim hexStr As String = ToHex(colHex)       ' "#RRGGBB"
        Dim borderStr As String = ToHex(colBorder) ' "#RRGGBB"

        '========================================================
        ' 5) CAPISCO SE UPDATE o INSERT (pellicola selezionata a sinistra)
        '========================================================
        Dim pellicolaId As Integer = GetPellicolaIdSelezionata()
        Dim isUpdate As Boolean = (pellicolaId > 0)

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            '--------------------------------------------------------
            ' DUPLICATI: SOLO PER INSERT
            ' (per UPDATE, se vuoi anche lì, poi facciamo lo step)
            '--------------------------------------------------------
            If Not isUpdate Then
                Dim dup As Integer = 0
                Dim sqlDup As String =
                    "SELECT COUNT(1) FROM PellicoleCatalogo " &
                    "WHERE marchio_id=@m AND codice_catalogo=@c AND codice_6cifre=@c6;"

                Using cmdDup As New SQLiteCommand(sqlDup, conn)
                    cmdDup.Parameters.AddWithValue("@m", fornitoreId)
                    cmdDup.Parameters.AddWithValue("@c", codiceCatalogo)
                    cmdDup.Parameters.AddWithValue("@c6", codice6)
                    dup = Convert.ToInt32(cmdDup.ExecuteScalar())
                End Using

                If dup > 0 Then
                    MessageBox.Show("Esiste già una pellicola con gli stessi Codici per questo fornitore.",
                                    "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            If isUpdate Then
                '==============================
                ' UPDATE
                '==============================
                Dim sqlUp As String =
                    "UPDATE PellicoleCatalogo SET " &
                    " marchio_id=@marchio, " &
                    " codice_catalogo=@codice, " &
                    " codice_6cifre=@cod6, " &
                    " nome=@nome, " &
                    " finitura=@finitura, " &
                    " immagine=@immagine, " &
                    " is_active=@attivo, " &
                    " hex=@hex, " &
                    " color_border=@border " &
                    "WHERE id=@id;"

                Using cmd As New SQLiteCommand(sqlUp, conn)
                    cmd.Parameters.AddWithValue("@marchio", fornitoreId)
                    cmd.Parameters.AddWithValue("@codice", codiceCatalogo)
                    cmd.Parameters.AddWithValue("@cod6", codice6)
                    cmd.Parameters.AddWithValue("@nome", nome)
                    cmd.Parameters.AddWithValue("@finitura", finitura)
                    cmd.Parameters.AddWithValue("@immagine", _pendingImageFileName)
                    cmd.Parameters.AddWithValue("@attivo", isActive)
                    cmd.Parameters.AddWithValue("@hex", hexStr)
                    cmd.Parameters.AddWithValue("@border", borderStr)
                    cmd.Parameters.AddWithValue("@id", pellicolaId)
                    cmd.ExecuteNonQuery()
                End Using

            Else
                '==============================
                ' INSERT (NUOVA PELLICOLA)
                '==============================
                Dim sqlIns As String =
                    "INSERT INTO PellicoleCatalogo " &
                    "(marchio_id, codice_catalogo, codice_6cifre, nome, finitura, immagine, is_active, hex, color_border) " &
                    "VALUES (@marchio, @codice, @cod6, @nome, @finitura, @immagine, @attivo, @hex, @border);"

                Using cmd As New SQLiteCommand(sqlIns, conn)
                    cmd.Parameters.AddWithValue("@marchio", fornitoreId)
                    cmd.Parameters.AddWithValue("@codice", codiceCatalogo)
                    cmd.Parameters.AddWithValue("@cod6", codice6)
                    cmd.Parameters.AddWithValue("@nome", nome)
                    cmd.Parameters.AddWithValue("@finitura", finitura)
                    cmd.Parameters.AddWithValue("@immagine", _pendingImageFileName)
                    cmd.Parameters.AddWithValue("@attivo", isActive)
                    cmd.Parameters.AddWithValue("@hex", hexStr)
                    cmd.Parameters.AddWithValue("@border", borderStr)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        End Using

        '========================================================
        ' 6) Refresh UI
        '========================================================
        CaricaGrigliaPellicoleCatalogo()
        SelezionaPrimaRigaSicura()

        ' reset immagine pending per la prossima pellicola
        _pendingImageFileName = ""

        MessageBox.Show(
            If(isUpdate,
               $"Pellicola aggiornata correttamente.{Environment.NewLine}HEX={hexStr}  BORDER={borderStr}",
               $"Pellicola salvata correttamente.{Environment.NewLine}HEX={hexStr}  BORDER={borderStr}"),
            "OK",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub




    '========================================================
    ' IMG PELLICOLA - nome file scelto (da salvare poi nel DB)
    '========================================================
    Private _pendingImageFileName As String = ""

    '========================================================
    ' CLICK: immagine pellicola
    ' - SE negli appunti c'è un'immagine (copiata da Internet / screenshot) -> salva direttamente
    ' - ALTRIMENTI -> usa OpenFileDialog come prima
    ' Salva in \PELLICOLE con nome: <codice_catalogo>_<codice6cifre>.png
    '========================================================
    Private Sub btnImmaginePellicola_Click(sender As Object, e As EventArgs) Handles btnImmaginePellicola.Click
        If _isLoading Then Return

        Dim codiceCatalogo As String = txtCodiceCatalogo.Text.Trim()
        Dim codice6 As String = txtCodice6cifre.Text.Trim()

        If codiceCatalogo = "" OrElse codice6 = "" Then
            MessageBox.Show("Prima compila Codice catalogo e Codice 6 cifre.", "Attenzione")
            Return
        End If

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then
            MessageBox.Show("Percorso archivi non configurato (AppConfig.LeggiPercorsoArchivi).", "Attenzione")
            Return
        End If

        Dim cartellaDest As String = Path.Combine(baseArchivi, "PELLICOLE")
        If Not Directory.Exists(cartellaDest) Then Directory.CreateDirectory(cartellaDest)

        ' Nome file standard: PNG (così è sempre ok)
        Dim outName As String = $"{PulisciNomeFile(codiceCatalogo)}_{PulisciNomeFile(codice6)}.png"
        Dim dstPath As String = Path.Combine(cartellaDest, outName)

        '========================================================
        ' 1) PRIORITÀ: Clipboard (immagine da Internet / screenshot)
        '========================================================
        If Clipboard.ContainsImage() Then
            Dim img As Image = Clipboard.GetImage()
            If img Is Nothing Then
                MessageBox.Show("Immagine negli appunti non valida.", "Attenzione")
                Return
            End If

            ' Se esiste già: chiedo se sovrascrivere
            If File.Exists(dstPath) Then
                Dim ris = MessageBox.Show(
                    $"Esiste già un file immagine con lo stesso nome:{Environment.NewLine}{outName}{Environment.NewLine}{Environment.NewLine}Vuoi SOVRASCRIVERLO?",
                    "Immagine già presente",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
                If ris = DialogResult.No Then Return
            End If

            ' Salvo sempre PNG
            Using bmp As New Bitmap(img)
                bmp.Save(dstPath, Imaging.ImageFormat.Png)
            End Using

            _pendingImageFileName = outName
            CaricaImmaginePellicola(_pendingImageFileName)

            MessageBox.Show("Immagine presa dagli appunti e salvata correttamente.", "OK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        '========================================================
        ' 2) Fallback: OpenFileDialog (se non hai copiato nulla)
        '========================================================
        Using ofd As New OpenFileDialog()
            ofd.Title = "Seleziona immagine pellicola (oppure copia da Internet e ripremi il bottone)"
            ofd.Filter = "Immagini (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            ofd.Multiselect = False

            If ofd.ShowDialog() <> DialogResult.OK Then Return

            Dim srcPath As String = ofd.FileName
            Dim ext As String = Path.GetExtension(srcPath).ToLowerInvariant()

            If Not _extImg.Contains(ext) Then
                MessageBox.Show("Formato immagine non supportato.", "Attenzione")
                Return
            End If

            ' Copio il file selezionato ma lo salvo come PNG con nome standard
            ' (così il nome resta sempre uguale e non dipende dall’estensione originale)
            If File.Exists(dstPath) Then
                Dim ris = MessageBox.Show(
                    $"Esiste già un file immagine con lo stesso nome:{Environment.NewLine}{outName}{Environment.NewLine}{Environment.NewLine}Vuoi SOVRASCRIVERLO?",
                    "Immagine già presente",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
                If ris = DialogResult.No Then Return
            End If

            Using bmpSrc As New Bitmap(srcPath)
                bmpSrc.Save(dstPath, Imaging.ImageFormat.Png)
            End Using

            _pendingImageFileName = outName
            CaricaImmaginePellicola(_pendingImageFileName)
        End Using
    End Sub


    '========================================================
    ' Utility: pulisce per nome file
    '========================================================
    Private Function PulisciNomeFile(s As String) As String
        If String.IsNullOrWhiteSpace(s) Then Return ""
        For Each c In Path.GetInvalidFileNameChars()
            s = s.Replace(c, "_"c)
        Next
        Return s.Trim()
    End Function
    '========================================================
    ' STEP IMMAGINE (solo NUOVA pellicola):
    ' - chiede file immagine
    ' - copia in ...\PELLICOLE\
    ' - rinomina in "codiceCatalogo_codice6cifre.ext"
    ' - ritorna il SOLO nome file da salvare nel DB
    '========================================================
    Private Function SelezionaECopiaImmaginePellicola(codiceCatalogo As String, codice6 As String) As String
        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then
            MessageBox.Show("Percorso archivi non configurato (AppConfig.LeggiPercorsoArchivi).", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End If

        Dim cartellaDest As String = Path.Combine(baseArchivi, "PELLICOLE")
        If Not Directory.Exists(cartellaDest) Then
            Directory.CreateDirectory(cartellaDest)
        End If

        Using ofd As New OpenFileDialog()
            ofd.Title = "Seleziona immagine pellicola"
            ofd.Filter = "Immagini (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            ofd.Multiselect = False

            If ofd.ShowDialog() <> DialogResult.OK Then
                Return "" ' annullato
            End If

            _imgSorgenteSelezionata = ofd.FileName

            Dim ext As String = Path.GetExtension(_imgSorgenteSelezionata).ToLowerInvariant()
            If Not _extImg.Contains(ext) Then
                MessageBox.Show("Estensione immagine non valida.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return ""
            End If

            ' Nome file finale: "codiceCatalogo_codice6cifre.ext"
            Dim safeCod As String = codiceCatalogo.Trim()
            Dim safe6 As String = codice6.Trim()

            ' (opzionale) pulizia caratteri che possono dare problemi nel nome file
            For Each ch As Char In Path.GetInvalidFileNameChars()
                safeCod = safeCod.Replace(ch, "_"c)
                safe6 = safe6.Replace(ch, "_"c)
            Next

            Dim nomeFileFinale As String = $"{safeCod}_{safe6}{ext}"
            Dim fullDest As String = Path.Combine(cartellaDest, nomeFileFinale)

            ' Se esiste già: chiedo se sovrascrivere
            If File.Exists(fullDest) Then
                Dim ris = MessageBox.Show(
                    $"Esiste già un file immagine con lo stesso nome:{Environment.NewLine}{nomeFileFinale}{Environment.NewLine}{Environment.NewLine}Vuoi SOVRASCRIVERLO?",
                    "Immagine già presente",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )
                If ris = DialogResult.No Then Return ""
            End If

            File.Copy(_imgSorgenteSelezionata, fullDest, True)

            _imgFileSalvato = nomeFileFinale
            Return nomeFileFinale
        End Using
    End Function
    '========================================================
    ' Calcola colore medio (campionato) da un'immagine
    '========================================================
    Private Function CalcolaColoreMedioDaImmagine(fullPath As String) As Color
        Using bmpOriginal As New Bitmap(fullPath)
            ' Campiono riducendo: velocissimo
            Dim w As Integer = Math.Min(80, bmpOriginal.Width)
            Dim h As Integer = Math.Min(80, bmpOriginal.Height)

            Using bmp As New Bitmap(bmpOriginal, New Size(w, h))
                Dim sumR As Long = 0, sumG As Long = 0, sumB As Long = 0
                Dim count As Long = 0

                For y As Integer = 0 To bmp.Height - 1
                    For x As Integer = 0 To bmp.Width - 1
                        Dim c As Color = bmp.GetPixel(x, y)

                        ' ignora pixel quasi trasparenti
                        If c.A < 20 Then Continue For

                        sumR += c.R
                        sumG += c.G
                        sumB += c.B
                        count += 1
                    Next
                Next

                If count = 0 Then Return Color.Gray
                Dim r As Integer = CInt(sumR \ count)
                Dim g As Integer = CInt(sumG \ count)
                Dim b As Integer = CInt(sumB \ count)

                Return Color.FromArgb(r, g, b)
            End Using
        End Using
    End Function

    '========================================================
    ' Bordo automatico in contrasto (chiaro -> scuro, scuro -> chiaro)
    '========================================================
    Private Function CalcolaBordoContrasto(baseColor As Color) As Color
        Dim luminanza As Integer = CInt(baseColor.R * 0.299 + baseColor.G * 0.587 + baseColor.B * 0.114)

        If luminanza >= 140 Then
            ' base chiara -> bordo scuro
            Return Color.FromArgb(70, 70, 70)
        Else
            ' base scura -> bordo chiaro
            Return Color.FromArgb(235, 235, 235)
        End If
    End Function

    '========================================================
    ' Color -> "#RRGGBB"
    '========================================================
    Private Function ToHex(c As Color) As String
        Return $"#{c.R:X2}{c.G:X2}{c.B:X2}"
    End Function

    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        If _isLoading Then Return

        Dim old As Boolean = _isLoading
        _isLoading = True

        Try
            '--------------------------------
            ' 1) Deseleziona riga ChiUtilizza
            '    (IMPORTANTE: azzera anche CurrentCell)
            '--------------------------------
            If dgvChiUtilizza IsNot Nothing Then
                dgvChiUtilizza.ClearSelection()
                dgvChiUtilizza.CurrentCell = Nothing ' ✅ evita che resti una riga "corrente" e poi faccia UPDATE
            End If

            '--------------------------------
            ' 1b) Reset chiave selezione (UPDATE sicuro)
            '--------------------------------
            _selMarcaId = 0
            _selCodComm = ""
            _selPellicolaId = 0



            '--------------------------------
            ' 2) Pulisce editor classico (TextBox + Radio + Combo + ecc.)
            '--------------------------------
            PulisciEditorAssociazione()

            '--------------------------------
            ' 3) Reset radio tipo rivestimento
            '--------------------------------
            If rdbIntEst IsNot Nothing Then rdbIntEst.Checked = True
            If rdbSoloEst IsNot Nothing Then rdbSoloEst.Checked = False
            If rdbSoloInt IsNot Nothing Then rdbSoloInt.Checked = False

            '--------------------------------
            ' 4) RESET COMBO NUOVE
            '--------------------------------
            If cmbBaseCorpo IsNot Nothing Then
                cmbBaseCorpo.SelectedIndex = -1
                cmbBaseCorpo.Text = ""
            End If

            If cmbGuarnizione IsNot Nothing Then
                cmbGuarnizione.SelectedIndex = -1
                cmbGuarnizione.Text = ""
            End If

            '--------------------------------
            ' 5) Sistemi: deseleziona tutto
            '--------------------------------
            If clbSistemi IsNot Nothing AndAlso clbSistemi.Items.Count > 0 Then
                For i As Integer = 0 To clbSistemi.Items.Count - 1
                    clbSistemi.SetItemChecked(i, False)
                Next
            End If

            '--------------------------------
            ' 6) (Opzionale) mette is_valid a 1 anche in griglia (solo UI)
            '    Se la colonna esiste e vuoi vedere subito il check nella riga corrente:
            '    (qui NON serve perché non c'è riga selezionata)
            '--------------------------------

            '--------------------------------
            ' 7) Focus iniziale
            '--------------------------------
            If txtCodiceCommerciale IsNot Nothing Then
                txtCodiceCommerciale.Focus()
            End If

        Finally
            _isLoading = old
        End Try
    End Sub


    Private Sub btnSalvaAssociazione_Click(sender As Object, e As EventArgs) Handles btnSalvaAssociazione.Click
        If _isLoading Then Return

        '==============================
        ' 1) Pellicola selezionata
        '==============================
        Dim pellicolaId As Integer = GetPellicolaIdSelezionata()
        If pellicolaId <= 0 Then
            MessageBox.Show("Seleziona prima una pellicola dalla lista a sinistra.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '==============================
        ' 2) Marca (GruppiProfili)
        '==============================
        Dim marcaId As Integer = 0
        Dim voceMarca = TryCast(cmbMarcaProfilo.SelectedItem, VoceIdNome)
        If voceMarca IsNot Nothing Then
            marcaId = voceMarca.Id
        Else
            Dim v = cmbMarcaProfilo.SelectedValue
            If v IsNot Nothing AndAlso Not IsDBNull(v) Then Integer.TryParse(v.ToString(), marcaId)
        End If

        If marcaId <= 0 Then
            MessageBox.Show("Seleziona una Marca.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '==============================
        ' 3) Corpo base + Guarnizione
        '==============================
        Dim corpoBaseId As Integer = 0
        Dim guarnizioneId As Integer = 0

        Dim vCorpo = TryCast(cmbBaseCorpo?.SelectedItem, VoceIdNome)
        If vCorpo IsNot Nothing Then corpoBaseId = vCorpo.Id

        Dim vGua = TryCast(cmbGuarnizione?.SelectedItem, VoceIdNome)
        If vGua IsNot Nothing Then guarnizioneId = vGua.Id

        If corpoBaseId <= 0 Then
            MessageBox.Show("Seleziona il Corpo base profilo.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If guarnizioneId <= 0 Then
            MessageBox.Show("Seleziona la Guarnizione.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '==============================
        ' 4) Campi editor
        '==============================
        Dim codComm As String = If(txtCodiceCommerciale IsNot Nothing, txtCodiceCommerciale.Text.Trim(), "")
        Dim codNum As String = If(txtCodiceProfiloNum IsNot Nothing, txtCodiceProfiloNum.Text.Trim(), "")
        Dim descr As String = If(txtDescrizioneMarca IsNot Nothing, txtDescrizioneMarca.Text.Trim(), "")

        If codComm = "" Then
            MessageBox.Show("Inserisci il Codice Commerciale.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '==============================
        ' 5) Tipo rivestimento (1/2/3)
        '==============================
        Dim tipoRiv As Integer = 0
        If rdbIntEst IsNot Nothing AndAlso rdbIntEst.Checked Then tipoRiv = 1
        If rdbSoloEst IsNot Nothing AndAlso rdbSoloEst.Checked Then tipoRiv = 2
        If rdbSoloInt IsNot Nothing AndAlso rdbSoloInt.Checked Then tipoRiv = 3

        If tipoRiv = 0 Then
            MessageBox.Show("Seleziona il tipo di rivestimento.", "Attenzione",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        '==============================
        ' 6) Sistemi spuntati -> "1;2;3"
        '==============================
        Dim sistemiStr As String = ""
        If clbSistemi IsNot Nothing AndAlso clbSistemi.Items.Count > 0 Then
            Dim ids As New List(Of String)()
            For i As Integer = 0 To clbSistemi.Items.Count - 1
                If clbSistemi.GetItemChecked(i) Then
                    Dim it = TryCast(clbSistemi.Items(i), VoceIdNome)
                    If it IsNot Nothing Then ids.Add(it.Id.ToString())
                End If
            Next
            sistemiStr = String.Join(";", ids)
        End If

        '==============================
        ' 6b) Checkbox esterno: is_valid
        '==============================
        Dim isValid As Integer = 1
        If chkAssociazioneValida IsNot Nothing Then
            isValid = If(chkAssociazioneValida.Checked, 1, 0)
        End If

        '========================================================
        ' 7) UPDATE o INSERT (SICURO: NON usa CurrentRow)
        '========================================================
        Dim isUpdate As Boolean =
        (_selPellicolaId = pellicolaId AndAlso _selMarcaId > 0 AndAlso _selCodComm <> "")

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            If isUpdate Then
                '==============================
                ' UPDATE (chiave riga selezionata)
                '==============================
                Dim sqlUp As String =
                "UPDATE ColoriPerMarcaProfilo SET " &
                " marca_gruppo_id=@marcaNew, " &
                " codice_commerciale=@codComm, " &
                " codice_profilo_num=@codNum, " &
                " descrizione_marca=@descr, " &
                " sistema_id=@sistemi, " &
                " tipo_rivestimento=@tipo, " &
                " corpo_base_id=@corpoBaseId, " &
                " guarnizione_id=@guarnizioneId, " &
                " is_valid=@valid " &
                "WHERE pellicola_id=@pel AND marca_gruppo_id=@marcaOld AND codice_commerciale=@codCommOld;"

                Using cmd As New SQLiteCommand(sqlUp, conn)
                    cmd.Parameters.AddWithValue("@marcaNew", marcaId)
                    cmd.Parameters.AddWithValue("@codComm", codComm)
                    cmd.Parameters.AddWithValue("@codNum", codNum)
                    cmd.Parameters.AddWithValue("@descr", descr)
                    cmd.Parameters.AddWithValue("@sistemi", sistemiStr)
                    cmd.Parameters.AddWithValue("@tipo", tipoRiv)
                    cmd.Parameters.AddWithValue("@corpoBaseId", corpoBaseId)
                    cmd.Parameters.AddWithValue("@guarnizioneId", guarnizioneId)
                    cmd.Parameters.AddWithValue("@valid", isValid)

                    cmd.Parameters.AddWithValue("@pel", pellicolaId)
                    cmd.Parameters.AddWithValue("@marcaOld", _selMarcaId)
                    cmd.Parameters.AddWithValue("@codCommOld", _selCodComm)

                    cmd.ExecuteNonQuery()
                End Using

            Else
                '==============================
                ' INSERT (con controllo duplicato)
                '==============================
                Dim dup As Integer = 0
                Dim sqlDup As String =
                "SELECT COUNT(1) FROM ColoriPerMarcaProfilo " &
                "WHERE pellicola_id=@pel AND marca_gruppo_id=@marca AND codice_commerciale=@codComm;"

                Using cmdDup As New SQLiteCommand(sqlDup, conn)
                    cmdDup.Parameters.AddWithValue("@pel", pellicolaId)
                    cmdDup.Parameters.AddWithValue("@marca", marcaId)
                    cmdDup.Parameters.AddWithValue("@codComm", codComm)
                    dup = Convert.ToInt32(cmdDup.ExecuteScalar())
                End Using

                If dup > 0 Then
                    MessageBox.Show("Esiste già un'associazione con stessa Marca e Codice Commerciale per questa pellicola.",
                                "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim sqlIns As String =
                "INSERT INTO ColoriPerMarcaProfilo " &
                "(pellicola_id, marca_gruppo_id, sistema_id, codice_commerciale, codice_profilo_num, descrizione_marca, is_valid, tipo_rivestimento, corpo_base_id, guarnizione_id) " &
                "VALUES (@pel, @marca, @sistemi, @codComm, @codNum, @descr, @valid, @tipo, @corpoBaseId, @guarnizioneId);"

                Using cmd As New SQLiteCommand(sqlIns, conn)
                    cmd.Parameters.AddWithValue("@pel", pellicolaId)
                    cmd.Parameters.AddWithValue("@marca", marcaId)
                    cmd.Parameters.AddWithValue("@sistemi", sistemiStr)
                    cmd.Parameters.AddWithValue("@codComm", codComm)
                    cmd.Parameters.AddWithValue("@codNum", codNum)
                    cmd.Parameters.AddWithValue("@descr", descr)
                    cmd.Parameters.AddWithValue("@valid", isValid)
                    cmd.Parameters.AddWithValue("@tipo", tipoRiv)
                    cmd.Parameters.AddWithValue("@corpoBaseId", corpoBaseId)
                    cmd.Parameters.AddWithValue("@guarnizioneId", guarnizioneId)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        End Using

        '==============================
        ' Refresh griglia "Chi utilizza"
        '==============================
        CaricaChiUtilizzaPerPellicolaId(pellicolaId)

        '========================================================
        ' Reset chiave selezionata (evita update accidentali dopo refresh)
        '========================================================
        _selMarcaId = 0
        _selCodComm = ""
        _selPellicolaId = 0

        MessageBox.Show(If(isUpdate, "Associazione aggiornata.", "Associazione salvata."),
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub



    '========================================================
    ' Carica SEMPRE tutte le MARCHE in cmbMarcaProfilo
    ' (GruppiProfili dove tipo='MARCA')
    '========================================================
    Private Sub CaricaComboMarcaProfilo_TutteMarche()
        If cmbMarcaProfilo Is Nothing Then Return

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True

        Try
            Dim lista As New List(Of VoceIdNome)()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT id, nome " &
                    "FROM GruppiProfili " &
                    "WHERE UPPER(TRIM(IFNULL(tipo,'')))='MARCA' " &
                    "  AND IFNULL(is_active,1)=1 " &
                    "ORDER BY nome;"

                Using cmd As New SQLiteCommand(sql, conn)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            lista.Add(New VoceIdNome(Convert.ToInt32(r("id")), r("nome").ToString()))
                        End While
                    End Using
                End Using
            End Using

            cmbMarcaProfilo.DataSource = Nothing
            cmbMarcaProfilo.Items.Clear()

            cmbMarcaProfilo.DisplayMember = "Nome"
            cmbMarcaProfilo.ValueMember = "Id"
            cmbMarcaProfilo.DropDownStyle = ComboBoxStyle.DropDownList
            cmbMarcaProfilo.DataSource = lista

            cmbMarcaProfilo.SelectedIndex = If(lista.Count > 0, 0, -1)

        Catch ex As Exception
            MessageBox.Show("Errore caricamento Marche: " & ex.Message, "Errore",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = oldLoading
        End Try
    End Sub
    '========================================================
    ' Carica Combo Corpo Base Profilo (id_marca=2)
    ' Tabella: corpo_base_profilo (id, id_marca, codice_colore, descrizione)
    ' Mostra: "codice - descrizione"
    ' Salva: id
    '========================================================
    Private Sub CaricaComboBaseCorpo()
        If cmbBaseCorpo Is Nothing Then Return

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True

        Try
            Dim lista As New List(Of VoceIdNome)()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT id, codice_colore, descrizione " &
                    "FROM corpo_base_profilo " &
                    "WHERE id_marca = 2 " &
                    "ORDER BY codice_colore;"

                Using cmd As New SQLiteCommand(sql, conn)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            Dim id As Integer = Convert.ToInt32(r("id"))
                            Dim cod As Integer = Convert.ToInt32(r("codice_colore"))
                            Dim desc As String = r("descrizione").ToString()
                            lista.Add(New VoceIdNome(id, $"{cod} - {desc}"))
                        End While
                    End Using
                End Using
            End Using

            cmbBaseCorpo.DataSource = Nothing
            cmbBaseCorpo.Items.Clear()
            cmbBaseCorpo.DisplayMember = "Nome"
            cmbBaseCorpo.ValueMember = "Id"
            cmbBaseCorpo.DropDownStyle = ComboBoxStyle.DropDownList
            cmbBaseCorpo.DataSource = lista
            cmbBaseCorpo.SelectedIndex = If(lista.Count > 0, 0, -1)

        Catch ex As Exception
            MessageBox.Show("Errore CaricaComboBaseCorpo: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = oldLoading
        End Try
    End Sub


    '========================================================
    ' Carica Combo Guarnizione (id_marca=2)
    ' Tabella: Guarnizione (id, id_marca, descrizione, id_codice_profilo)
    ' Mostra: "tipo - descrizione"
    ' Salva: id
    '========================================================
    Private Sub CaricaComboGuarnizione()
        If cmbGuarnizione Is Nothing Then Return

        Dim oldLoading As Boolean = _isLoading
        _isLoading = True

        Try
            Dim lista As New List(Of VoceIdNome)()

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                Dim sql As String =
                    "SELECT id, id_codice_profilo, descrizione " &
                    "FROM Guarnizione " &
                    "WHERE id_marca = 2 " &
                    "ORDER BY id_codice_profilo, descrizione;"

                Using cmd As New SQLiteCommand(sql, conn)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            Dim id As Integer = Convert.ToInt32(r("id"))
                            Dim tipo As Integer = Convert.ToInt32(r("id_codice_profilo"))
                            Dim desc As String = r("descrizione").ToString()

                            Dim tipoTxt As String = ""
                            Select Case tipo
                                Case 1 : tipoTxt = "Fermavetro"
                                Case 2 : tipoTxt = "Profilo aggiuntivo"
                                Case 3 : tipoTxt = "Principale guarnizione nera"
                                Case 4 : tipoTxt = "Principale guarnizione grigia"
                                Case Else : tipoTxt = "Tipo " & tipo.ToString()
                            End Select

                            lista.Add(New VoceIdNome(id, $"{tipo} - {tipoTxt} | {desc}"))
                        End While
                    End Using
                End Using
            End Using

            cmbGuarnizione.DataSource = Nothing
            cmbGuarnizione.Items.Clear()
            cmbGuarnizione.DisplayMember = "Nome"
            cmbGuarnizione.ValueMember = "Id"
            cmbGuarnizione.DropDownStyle = ComboBoxStyle.DropDownList
            cmbGuarnizione.DataSource = lista
            cmbGuarnizione.SelectedIndex = If(lista.Count > 0, 0, -1)

        Catch ex As Exception
            MessageBox.Show("Errore CaricaComboGuarnizione: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = oldLoading
        End Try
    End Sub
    '========================================================
    ' CONTATORE codice_catalogo PER FORNITORE
    '========================================================
    Private _nuovaPellicolaMode As Boolean = False  ' True solo quando stai creando una nuova pellicola


    '========================================================
    ' Ritorna ID fornitore selezionato in cmbFornitorePellicola
    '========================================================
    Private Function GetFornitorePellicolaIdSelezionato() As Integer
        Dim id As Integer = 0

        Dim voce = TryCast(cmbFornitorePellicola?.SelectedItem, VoceIdNome)
        If voce IsNot Nothing Then Return voce.Id

        Dim v = cmbFornitorePellicola?.SelectedValue
        If v IsNot Nothing AndAlso Not IsDBNull(v) Then Integer.TryParse(v.ToString(), id)

        Return id
    End Function

    '========================================================
    ' Calcola il prossimo codice catalogo (numerico) per il fornitore
    ' Nota: legge MAX(codice_catalogo numerico) e fa +1
    '========================================================
    Private Function GetNextCodiceCatalogoPerFornitore(fornitoreId As Integer) As Integer
        If fornitoreId <= 0 Then Return 1

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "SELECT IFNULL(MAX(CAST(codice_catalogo AS INTEGER)), 0) " &
                "FROM PellicoleCatalogo " &
                "WHERE marchio_id = @m " &
                "  AND TRIM(IFNULL(codice_catalogo,'')) <> '' " &
                "  AND TRIM(codice_catalogo) GLOB '[0-9]*';"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@m", fornitoreId)
                Dim maxVal As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return maxVal + 1
            End Using
        End Using
    End Function

    '========================================================
    ' Se siamo in modalità "nuova pellicola", propone il prossimo codice
    '========================================================
    Private Sub AssegnaNextCodiceCatalogoSeNuovo()
        If Not _nuovaPellicolaMode Then Return
        If _isLoading Then Return

        If txtCodiceCatalogo Is Nothing Then Return
        If txtCodiceCatalogo.Text.Trim() <> "" Then Return ' non sovrascrivo se l'utente ha già scritto

        Dim fornitoreId As Integer = GetFornitorePellicolaIdSelezionato()
        If fornitoreId <= 0 Then Return

        Dim nextNum As Integer = GetNextCodiceCatalogoPerFornitore(fornitoreId)

        ' aiuto semplice: numero senza padding
        txtCodiceCatalogo.Text = nextNum.ToString()
    End Sub

    Private Sub btnNuovaPellicola_Click(sender As Object, e As EventArgs) Handles btnNuovaPellicola.Click
        If _isLoading Then Return

        Dim old As Boolean = _isLoading
        _isLoading = True

        Try
            '------------------------------------------------
            ' MODALITÀ NUOVA PELLICOLA: attiva contatore codice
            '------------------------------------------------
            _nuovaPellicolaMode = True

            ' Deseleziono la griglia (così non faccio UPDATE per sbaglio)
            If dgFornitorePellicole IsNot Nothing Then
                dgFornitorePellicole.ClearSelection()
                dgFornitorePellicole.CurrentCell = Nothing
            End If

            ' Pulisco campi pellicola
            If txtCodiceCatalogo IsNot Nothing Then txtCodiceCatalogo.Clear()
            If txtCodice6cifre IsNot Nothing Then txtCodice6cifre.Clear()
            If txtNomePellicola IsNot Nothing Then txtNomePellicola.Clear()
            If txtFinituraPellicola IsNot Nothing Then txtFinituraPellicola.Clear()
            If chkAttivoPellicola IsNot Nothing Then chkAttivoPellicola.Checked = True

            ' Reset immagine pending
            _pendingImageFileName = ""
            PulisciImmagine()

            ' Reset tabelle a destra (chi utilizza)
            _dtChiUtilizza = Nothing
            _dvChiUtilizza = Nothing
            If dgvChiUtilizza IsNot Nothing Then dgvChiUtilizza.DataSource = Nothing
            PulisciEditorAssociazione()

            ' Propone subito il prossimo codice catalogo per il fornitore selezionato
            ' (ma SOLO se txtCodiceCatalogo è vuoto)
            _isLoading = False
            AssegnaNextCodiceCatalogoSeNuovo()
            _isLoading = True

            ' Focus: codice 6 cifre (di solito lo scrivi subito)
            If txtCodice6cifre IsNot Nothing Then txtCodice6cifre.Focus()

        Finally
            _isLoading = old
        End Try
    End Sub

    '========================================================
    ' STEP 4 - Entra in modalità NUOVA PELLICOLA
    ' - NON deve modificare righe esistenti
    ' - pulisce campi
    ' - propone codice catalogo automatico per fornitore
    '========================================================
    Private Sub EntraNuovaPellicolaMode()
        Dim old As Boolean = _isLoading
        _isLoading = True

        Try
            _nuovaPellicolaMode = True

            '------------------------------------------------
            ' 1) Deseleziono la griglia a sinistra (così NON è update)
            '------------------------------------------------
            If dgFornitorePellicole IsNot Nothing Then
                dgFornitorePellicole.ClearSelection()
                dgFornitorePellicole.CurrentCell = Nothing
            End If

            '------------------------------------------------
            ' 2) Reset campi pellicola
            '------------------------------------------------
            If txtCodiceCatalogo IsNot Nothing Then txtCodiceCatalogo.Clear()
            If txtCodice6cifre IsNot Nothing Then txtCodice6cifre.Clear()
            If txtNomePellicola IsNot Nothing Then txtNomePellicola.Clear()
            If txtFinituraPellicola IsNot Nothing Then txtFinituraPellicola.Clear()

            ' Attivo di default
            If chkAttivoPellicola IsNot Nothing Then chkAttivoPellicola.Checked = True

            '------------------------------------------------
            ' 3) Reset immagine “pending”
            '------------------------------------------------
            _pendingImageFileName = ""
            PulisciImmagine()

            '------------------------------------------------
            ' 4) Reset chi utilizza (opzionale: io lo svuoto perché non ha senso su nuova pellicola)
            '------------------------------------------------
            _dtChiUtilizza = Nothing
            _dvChiUtilizza = Nothing
            If dgvChiUtilizza IsNot Nothing Then dgvChiUtilizza.DataSource = Nothing
            PulisciEditorAssociazione()

            '------------------------------------------------
            ' 5) Suggerisco prossimo codice catalogo (solo se fornitore già selezionato)
            '------------------------------------------------
            _isLoading = False ' IMPORTANTISSIMO: serve per far funzionare AssegnaNextCodiceCatalogoSeNuovo
            AssegnaNextCodiceCatalogoSeNuovo()
            _isLoading = True

            '------------------------------------------------
            ' 6) Focus
            '------------------------------------------------
            If txtCodice6cifre IsNot Nothing Then txtCodice6cifre.Focus()

        Finally
            _isLoading = old
        End Try
    End Sub

End Class
