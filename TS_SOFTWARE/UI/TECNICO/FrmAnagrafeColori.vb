Option Strict On
Imports System.Data
Imports System.Data.SQLite
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Public Class FrmAnagrafeColori

    '=========================================================
    ' IMMAGINI PELLICOLE (cartella: ARCHIVI\PELLICOLE)
    '=========================================================
    Private ReadOnly _extImg() As String = {".png", ".jpg", ".jpeg", ".bmp"}

    '=========================================================
    ' SCOPO (VERSIONE CORRETTA):
    ' - A sinistra: griglia PELLICOLE (PellicoleCatalogo) filtrate per fornitore/marchio pellicola
    ' - Quando selezioni una riga: salvo _pellicolaIdSelezionata e carico immagine + campi
    ' - A destra: associazione per MARCA PROFILO (G2) + SISTEMI (G3)
    ' - cmbCartellaColore legge da CartelleColori (fill + bordo)
    ' - Salva associazione in:
    '   1) ColoriPerMarcaProfilo (pellicola_id + marca_gruppo_id)
    '   2) ColoriPerMarcaProfilo_Sistemi (colore_marca_id + sistemi checked)
    '
    ' NOTA IMPORTANTE:
    ' - cartella_colore_id NON deve mai essere NULL (per evitare constraint failed)
    '   -> se non selezionato: 0
    '=========================================================

    '========================
    ' Stato form
    '========================
    Private _pellicolaIdSelezionata As Integer = 0  ' <-- ID di PellicoleCatalogo selezionata in griglia
    Private _stoCaricando As Boolean = False

    '========================
    ' Helper ComboBox generico (id + nome)
    '========================
    Private Class VoceCombo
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

    '========================
    ' Helper ComboBox CartelleColori (id + RGB fill + RGB bordo)
    '========================
    Private Class VoceColore
        Public Property Id As Integer
        Public Property Codice As String          ' "R;G;B" (fill)
        Public Property Descrizione As String
        Public Property FillRgb As String         ' = Codice
        Public Property BorderRgb As String       ' = colore_contorno

        Public Sub New(id As Integer, codice As String, descrizione As String, fillRgb As String, borderRgb As String)
            Me.Id = id
            Me.Codice = codice
            Me.Descrizione = descrizione
            Me.FillRgb = fillRgb
            Me.BorderRgb = borderRgb
        End Sub

        Public Overrides Function ToString() As String
            If String.IsNullOrWhiteSpace(Descrizione) Then Return Codice
            Return Codice & " - " & Descrizione
        End Function
    End Class

    '========================
    ' DB
    '========================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    '========================
    ' UTILS: leggere ID da ComboBox
    '========================
    Private Function IdCombo(cmb As ComboBox) As Integer
        Dim v = TryCast(cmb.SelectedItem, VoceCombo)
        If v Is Nothing Then Return 0
        Return v.Id
    End Function

    Private Sub SelezionaComboById(cmb As ComboBox, id As Integer)
        For i As Integer = 0 To cmb.Items.Count - 1
            Dim v = TryCast(cmb.Items(i), VoceCombo)
            If v IsNot Nothing AndAlso v.Id = id Then
                cmb.SelectedIndex = i
                Exit Sub
            End If
        Next
    End Sub

    Private Function IdColoreCombo() As Integer
        Dim v = TryCast(cmbCartellaColore.SelectedItem, VoceColore)
        If v Is Nothing Then Return 0
        Return v.Id
    End Function

    Private Sub SelezionaColoreComboById(id As Integer)
        For i As Integer = 0 To cmbCartellaColore.Items.Count - 1
            Dim v = TryCast(cmbCartellaColore.Items(i), VoceColore)
            If v IsNot Nothing AndAlso v.Id = id Then
                cmbCartellaColore.SelectedIndex = i
                Exit Sub
            End If
        Next
        If cmbCartellaColore.Items.Count > 0 Then cmbCartellaColore.SelectedIndex = 0
    End Sub

    '========================
    ' LOAD
    '========================
    Private Sub FrmAnagrafeColori_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' 0) tabelle minime (solo quelle di questa form)
        AssicuraTabellaFornitoriPellicola()
        AssicuraTabellaCartelleColori()
        AssicuraTabellaColoriPerMarcaProfilo()
        AssicuraTabellaColoriPerMarcaProfiloSistemi()

        ' 1) setup combobox
        cmbFornitorePellicola.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMarcaProfilo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFamiglia.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCartellaColore.DropDownStyle = ComboBoxStyle.DropDownList

        SetupComboColoriOwnerDraw()

        ' 2) famiglie base (se ti serve ancora)
        cmbFamiglia.Items.Clear()
        cmbFamiglia.Items.Add("")
        cmbFamiglia.Items.Add("ALUDEC")
        cmbFamiglia.Items.Add("WOODEC")
        cmbFamiglia.Items.Add("FARBWELT")
        cmbFamiglia.SelectedIndex = 0

        ' 3) default radio
        rdbIntEst.Checked = True

        ' 4) eventi (evita doppie sottoscrizioni)
        RemoveHandler txtCerca.TextChanged, AddressOf txtCerca_TextChanged
        RemoveHandler dgColori.SelectionChanged, AddressOf dgColori_SelectionChanged
        RemoveHandler cmbMarcaProfilo.SelectedIndexChanged, AddressOf cmbMarcaProfilo_SelectedIndexChanged
        RemoveHandler cmbCartellaColore.SelectedIndexChanged, AddressOf cmbCartellaColore_SelectedIndexChanged

        AddHandler txtCerca.TextChanged, AddressOf txtCerca_TextChanged
        AddHandler dgColori.SelectionChanged, AddressOf dgColori_SelectionChanged
        AddHandler cmbMarcaProfilo.SelectedIndexChanged, AddressOf cmbMarcaProfilo_SelectedIndexChanged
        AddHandler cmbCartellaColore.SelectedIndexChanged, AddressOf cmbCartellaColore_SelectedIndexChanged

        ' 5) griglia
        SetupGriglia()

        ' 6) caricamenti iniziali
        CaricaComboFornitoriPellicola()
        CaricaComboMarcheDaGruppi()
        CaricaComboCartelleColori()

        ' 7) carico griglia pellicole (con primo fornitore selezionato)
        CaricaGrigliaPellicole()

        ' 8) reset UI
        Nuovo()
    End Sub

    '========================
    ' Setup DataGridView
    '========================
    Private Sub SetupGriglia()
        dgColori.AutoGenerateColumns = True
        dgColori.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgColori.MultiSelect = False
        dgColori.ReadOnly = True
        dgColori.AllowUserToAddRows = False
        dgColori.AllowUserToDeleteRows = False
        dgColori.RowHeadersVisible = False
    End Sub

    '========================
    ' COMBO COLORI: OwnerDraw
    '========================
    Private Sub SetupComboColoriOwnerDraw()
        cmbCartellaColore.DrawMode = DrawMode.OwnerDrawFixed
        cmbCartellaColore.ItemHeight = 22
    End Sub

    Private Sub cmbCartellaColore_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cmbCartellaColore.DrawItem
        e.DrawBackground()
        If e.Index < 0 Then Return

        Dim v = TryCast(cmbCartellaColore.Items(e.Index), VoceColore)
        If v Is Nothing Then
            Using br As New SolidBrush(e.ForeColor)
                e.Graphics.DrawString(cmbCartellaColore.Items(e.Index).ToString(), e.Font, br, e.Bounds)
            End Using
            e.DrawFocusRectangle()
            Return
        End If

        Dim fillC As Color = ColorFromDb(v.FillRgb, Color.White)
        Dim borderC As Color = If(String.IsNullOrWhiteSpace(v.BorderRgb),
                                  CalcolaContrasto(fillC),
                                  ColorFromDb(v.BorderRgb, CalcolaContrasto(fillC)))

        Dim boxRect As New Rectangle(e.Bounds.X + 3, e.Bounds.Y + 3, 30, e.Bounds.Height - 6)
        Using br As New SolidBrush(fillC)
            e.Graphics.FillRectangle(br, boxRect)
        End Using
        Using pn As New Pen(borderC, 2.0F)
            e.Graphics.DrawRectangle(pn, boxRect)
        End Using

        Dim txtRect As New Rectangle(e.Bounds.X + 40, e.Bounds.Y + 2, e.Bounds.Width - 44, e.Bounds.Height - 4)
        Using brT As New SolidBrush(e.ForeColor)
            e.Graphics.DrawString(v.ToString(), e.Font, brT, txtRect)
        End Using

        e.DrawFocusRectangle()
    End Sub

    Private Sub cmbCartellaColore_SelectedIndexChanged(sender As Object, e As EventArgs)
        AggiornaEsempioColore()
    End Sub

    Private Sub AggiornaEsempioColore()
        If picEsempio Is Nothing Then Return

        Dim v = TryCast(cmbCartellaColore.SelectedItem, VoceColore)
        If v Is Nothing Then
            If picEsempio.Image IsNot Nothing Then
                picEsempio.Image.Dispose()
                picEsempio.Image = Nothing
            End If
            Return
        End If

        Dim fillC As Color = ColorFromDb(v.FillRgb, Color.White)
        Dim borderC As Color = If(String.IsNullOrWhiteSpace(v.BorderRgb),
                                  CalcolaContrasto(fillC),
                                  ColorFromDb(v.BorderRgb, CalcolaContrasto(fillC)))

        Dim w As Integer = Math.Max(10, picEsempio.Width)
        Dim h As Integer = Math.Max(10, picEsempio.Height)

        Dim bmp As New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.White)
            Dim r As New Rectangle(4, 4, w - 8, h - 8)
            Using br As New SolidBrush(fillC)
                g.FillRectangle(br, r)
            End Using
            Using pn As New Pen(borderC, 5.0F)
                g.DrawRectangle(pn, r)
            End Using
        End Using

        Dim old = picEsempio.Image
        picEsempio.Image = bmp
        If old IsNot Nothing Then old.Dispose()
    End Sub

    '========================
    ' CARICA COMBO: Fornitori pellicola
    '========================
    Private Sub CaricaComboFornitoriPellicola()
        cmbFornitorePellicola.Items.Clear()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand("SELECT id, nome FROM FornitoriPellicola WHERE is_active=1 ORDER BY nome;", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cmbFornitorePellicola.Items.Add(New VoceCombo(CInt(rd("id")), rd("nome").ToString()))
                    End While
                End Using
            End Using
        End Using

        If cmbFornitorePellicola.Items.Count > 0 Then cmbFornitorePellicola.SelectedIndex = 0
    End Sub

    '========================
    ' CARICA COMBO: Marche (G2) da GruppiProfili
    '========================
    Private Sub CaricaComboMarcheDaGruppi()
        cmbMarcaProfilo.Items.Clear()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "SELECT g2.id, g2.nome " &
                "FROM GruppiProfili g2 " &
                "JOIN GruppiProfili g1 ON g1.id = g2.padre_id " &
                "WHERE g1.padre_id IS NULL AND g2.is_active=1 " &
                "ORDER BY g2.nome;"

            Using cmd As New SQLiteCommand(sql, conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cmbMarcaProfilo.Items.Add(New VoceCombo(CInt(rd("id")), rd("nome").ToString()))
                    End While
                End Using
            End Using
        End Using

        If cmbMarcaProfilo.Items.Count > 0 Then cmbMarcaProfilo.SelectedIndex = 0
    End Sub

    '========================
    ' CARICA COMBO: CartelleColori (SOLO DB, niente seed)
    '========================
    Private Sub CaricaComboCartelleColori()

        cmbCartellaColore.Items.Clear()

        ' voce 0 = nessuna cartella (MAI NULL in DB)
        cmbCartellaColore.Items.Add(New VoceColore(0, "", "", "255;255;255", "0;0;0"))

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Using cmd As New SQLiteCommand(
                "SELECT id, codice, descrizione, colore_contorno " &
                "FROM CartelleColori " &
                "WHERE is_active=1 " &
                "ORDER BY descrizione;", conn)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim fillRgb As String = rd("codice").ToString()
                        Dim borderRgb As String = rd("colore_contorno").ToString()

                        cmbCartellaColore.Items.Add(New VoceColore(
                            Convert.ToInt32(rd("id")),
                            fillRgb,
                            rd("descrizione").ToString(),
                            fillRgb,
                            borderRgb
                        ))
                    End While
                End Using
            End Using
        End Using

        If cmbCartellaColore.Items.Count > 0 Then cmbCartellaColore.SelectedIndex = 0
        AggiornaEsempioColore()
    End Sub

    '========================
    ' GRIGLIA: PELLICOLE (PellicoleCatalogo)
    '========================
    Private Sub CaricaGrigliaPellicole()

        Dim fornitoreId As Integer = IdCombo(cmbFornitorePellicola)
        If fornitoreId <= 0 Then
            dgColori.DataSource = Nothing
            Return
        End If

        Dim dt As New DataTable()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "SELECT " &
                "  pc.id, " &
                "  fp.nome AS fornitore, " &
                "  pc.codice_6cifre AS codice, " &
                "  pc.nome AS descrizione, " &
                "  IFNULL(pc.finitura,'') AS finitura, " &
                "  IFNULL(pc.immagine,'') AS immagine " &
                "FROM PellicoleCatalogo pc " &
                "JOIN FornitoriPellicola fp ON fp.id = pc.marchio_id " &
                "WHERE pc.is_active=1 AND pc.marchio_id=@id " &
                "ORDER BY pc.codice_catalogo;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", fornitoreId)
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        dgColori.SuspendLayout()
        dgColori.DataSource = dt

        If dgColori.Columns.Count = 0 Then
            dgColori.ResumeLayout()
            Return
        End If

        ' impostazioni base
        dgColori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        dgColori.AllowUserToResizeColumns = True
        dgColori.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgColori.MultiSelect = False
        dgColori.ReadOnly = True
        dgColori.AllowUserToAddRows = False
        dgColori.AllowUserToDeleteRows = False
        dgColori.RowHeadersVisible = False

        ' nascondo colonne tecniche
        If dgColori.Columns.Contains("id") Then dgColori.Columns("id").Visible = False
        If dgColori.Columns.Contains("immagine") Then dgColori.Columns("immagine").Visible = False

        ' larghezze “10 cifre”
        Dim f As Font = If(dgColori.Font, Me.Font)
        Dim px10 As Integer = TextRenderer.MeasureText(New String("W"c, 10), f).Width + 18

        If dgColori.Columns.Contains("fornitore") Then
            With dgColori.Columns("fornitore")
                .HeaderText = "Fornitore"
                .DisplayIndex = 0
                .Width = px10
            End With
        End If

        If dgColori.Columns.Contains("codice") Then
            With dgColori.Columns("codice")
                .HeaderText = "Codice"
                .DisplayIndex = 1
                .Width = px10
            End With
        End If

        If dgColori.Columns.Contains("descrizione") Then
            With dgColori.Columns("descrizione")
                .HeaderText = "Descrizione"
                .DisplayIndex = 2
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            End With
        End If

        If dgColori.Columns.Contains("finitura") Then
            With dgColori.Columns("finitura")
                .HeaderText = "Finitura"
                .DisplayIndex = 3
                .Width = px10
            End With
        End If

        dgColori.ResumeLayout()

        ' seleziona prima riga
        If dgColori.Rows.Count > 0 Then
            dgColori.ClearSelection()
            dgColori.Rows(0).Selected = True
            dgColori.CurrentCell = dgColori.Rows(0).Cells("fornitore")
        End If
    End Sub

    '========================
    ' SELEZIONE GRIGLIA: salva id pellicola + carica campi + carica associazione
    '========================
    Private Sub dgColori_SelectionChanged(sender As Object, e As EventArgs) Handles dgColori.SelectionChanged
        If _stoCaricando Then Return
        If dgColori.CurrentRow Is Nothing Then Return
        If Not dgColori.Columns.Contains("id") Then Return

        Dim row = dgColori.CurrentRow

        ' 1) ID pellicola selezionata
        Dim idSel As Integer = 0
        Dim o = row.Cells("id").Value
        If o IsNot Nothing AndAlso Not IsDBNull(o) Then Integer.TryParse(o.ToString(), idSel)
        _pellicolaIdSelezionata = idSel

        ' 2) riempio i campi
        txtCodicePellicola.Text = If(dgColori.Columns.Contains("codice"), If(row.Cells("codice").Value, "").ToString(), "")
        txtDescrizioneNeutra.Text = If(dgColori.Columns.Contains("descrizione"), If(row.Cells("descrizione").Value, "").ToString(), "")
        txtFinitura.Text = If(dgColori.Columns.Contains("finitura"), If(row.Cells("finitura").Value, "").ToString(), "")

        ' 3) immagine (nome file nel DB)
        Dim nomeImg As String = If(dgColori.Columns.Contains("immagine"), If(row.Cells("immagine").Value, "").ToString(), "")
        CaricaImmaginePellicola(nomeImg)

        ' 4) carico associazione per la marca selezionata
        CaricaAssociazioneCorrente()
    End Sub

    '=========================================================
    ' IMMAGINE PELLICOLA - carica solo nome file dal DB
    '=========================================================
    Private Sub CaricaImmaginePellicola(nomeImg As String)
        If picPellicola Is Nothing Then Exit Sub

        ' pulizia precedente
        If picPellicola.Image IsNot Nothing Then
            picPellicola.Image.Dispose()
            picPellicola.Image = Nothing
        End If

        If String.IsNullOrWhiteSpace(nomeImg) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim cartella As String = Path.Combine(baseArchivi, "PELLICOLE")
        If Not Directory.Exists(cartella) Then Exit Sub

        Dim fullPath As String = Path.Combine(cartella, nomeImg)

        ' se non esiste e manca estensione -> prova estensioni
        If Not File.Exists(fullPath) Then
            Dim nomeSenzaExt As String = Path.GetFileNameWithoutExtension(nomeImg)
            For Each ext In _extImg
                Dim p As String = Path.Combine(cartella, nomeSenzaExt & ext)
                If File.Exists(p) Then
                    fullPath = p
                    Exit For
                End If
            Next
        End If

        If Not File.Exists(fullPath) Then Exit Sub

        ' carica senza lock file
        Dim bytes = File.ReadAllBytes(fullPath)
        Using ms As New MemoryStream(bytes)
            picPellicola.Image = Image.FromStream(ms)
        End Using
    End Sub

    '========================
    ' NUOVO / RESET (pulisce solo parte destra, non cambia la griglia)
    '========================
    Private Sub btnNuovo_Click(sender As Object, e As EventArgs) Handles btnNuovo.Click
        Nuovo()
    End Sub

    Private Sub Nuovo()
        _stoCaricando = True

        ' reset selezione logica (la griglia rimane, ma l’associazione si pulisce)
        _pellicolaIdSelezionata = 0

        txtCodicePellicola.Text = ""
        txtDescrizioneNeutra.Text = ""
        txtFinitura.Text = ""

        If picPellicola IsNot Nothing AndAlso picPellicola.Image IsNot Nothing Then
            picPellicola.Image.Dispose()
            picPellicola.Image = Nothing
        End If

        PulisciAssociazione()

        _stoCaricando = False
    End Sub

    Private Sub PulisciAssociazione()
        txtCodiceCommerciale.Text = ""
        txtCodiceProfiloNum.Text = ""
        txtDescrizioneMarca.Text = ""
        chkValidoMarca.Checked = True

        rdbIntEst.Checked = True
        rdbSoloEst.Checked = False
        rdbSoloInt.Checked = False

        CaricaSistemiPerMarca()

        If cmbCartellaColore.Items.Count > 0 Then cmbCartellaColore.SelectedIndex = 0
        AggiornaEsempioColore()
    End Sub

    '========================
    ' MARCA cambiata (G2): ricarico sistemi (G3) + ricarico associazione
    '========================
    Private Sub cmbMarcaProfilo_SelectedIndexChanged(sender As Object, e As EventArgs)
        If _stoCaricando Then Return
        CaricaSistemiPerMarca()
        CaricaAssociazioneCorrente()
    End Sub

    '========================
    ' Carica sistemi per marca (G3 = figli di G2)
    '========================
    Private Sub CaricaSistemiPerMarca()
        clbSistemi.Items.Clear()

        Dim marcaId As Integer = IdCombo(cmbMarcaProfilo)
        If marcaId <= 0 Then Exit Sub

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "SELECT id, nome " &
                "FROM GruppiProfili " &
                "WHERE is_active=1 AND padre_id=@pid " &
                "ORDER BY nome;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@pid", marcaId)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        clbSistemi.Items.Add(New VoceCombo(
                            Convert.ToInt32(rd("id")),
                            rd("nome").ToString()
                        ), False)
                    End While
                End Using
            End Using
        End Using
    End Sub

    '========================
    ' Carica associazione (pellicola selezionata + marca selezionata)
    '========================
    Private Sub CaricaAssociazioneCorrente()

        ' se non ho selezionato una pellicola, pulisco e basta
        If _pellicolaIdSelezionata <= 0 Then
            PulisciAssociazione()
            Return
        End If

        Dim marcaId As Integer = IdCombo(cmbMarcaProfilo)
        If marcaId <= 0 Then
            PulisciAssociazione()
            Return
        End If

        ' reset campi destra
        txtCodiceCommerciale.Text = ""
        txtCodiceProfiloNum.Text = ""
        txtDescrizioneMarca.Text = ""
        chkValidoMarca.Checked = True
        rdbIntEst.Checked = True
        rdbSoloEst.Checked = False
        rdbSoloInt.Checked = False

        If cmbCartellaColore.Items.Count > 0 Then cmbCartellaColore.SelectedIndex = 0
        For i As Integer = 0 To clbSistemi.Items.Count - 1
            clbSistemi.SetItemChecked(i, False)
        Next

        Dim coloreMarcaId As Integer = 0

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' 1) leggo ColoriPerMarcaProfilo
            Dim sql As String =
                "SELECT id, codice_commerciale, codice_profilo_num, IFNULL(descrizione_marca,'') AS descrizione_marca, " &
                "is_valid, tipo_rivestimento, IFNULL(cartella_colore_id,0) AS cartella_colore_id " &
                "FROM ColoriPerMarcaProfilo " &
                "WHERE pellicola_id=@p AND marca_gruppo_id=@m;"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p", _pellicolaIdSelezionata)
                cmd.Parameters.AddWithValue("@m", marcaId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        coloreMarcaId = Convert.ToInt32(rd("id"))

                        txtCodiceCommerciale.Text = rd("codice_commerciale").ToString()
                        txtCodiceProfiloNum.Text = rd("codice_profilo_num").ToString()
                        txtDescrizioneMarca.Text = rd("descrizione_marca").ToString()
                        chkValidoMarca.Checked = (Convert.ToInt32(rd("is_valid")) = 1)

                        Dim tr As Integer = Convert.ToInt32(rd("tipo_rivestimento"))
                        rdbIntEst.Checked = (tr = 1)
                        rdbSoloEst.Checked = (tr = 2)
                        rdbSoloInt.Checked = (tr = 3)

                        Dim cartId As Integer = Convert.ToInt32(rd("cartella_colore_id"))
                        SelezionaColoreComboById(cartId)
                    End If
                End Using
            End Using

            If coloreMarcaId = 0 Then
                AggiornaEsempioColore()
                Return
            End If

            ' 2) leggo i sistemi ok
            Dim sqlSys As String =
                "SELECT sistema_id FROM ColoriPerMarcaProfilo_Sistemi WHERE colore_marca_id=@id AND is_ok=1;"

            Dim okSet As New HashSet(Of Integer)()
            Using cmd As New SQLiteCommand(sqlSys, conn)
                cmd.Parameters.AddWithValue("@id", coloreMarcaId)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        okSet.Add(Convert.ToInt32(rd("sistema_id")))
                    End While
                End Using
            End Using

            For i As Integer = 0 To clbSistemi.Items.Count - 1
                Dim v = TryCast(clbSistemi.Items(i), VoceCombo)
                If v IsNot Nothing AndAlso okSet.Contains(v.Id) Then
                    clbSistemi.SetItemChecked(i, True)
                End If
            Next
        End Using

        AggiornaEsempioColore()
    End Sub

    '========================
    ' SALVA ASSOCIAZIONE (PELLECOLA + MARCA + SISTEMI)
    '========================
    Private Sub btnSalvaAssociazione_Click(sender As Object, e As EventArgs) Handles btnSalvaAssociazione.Click

        ' 1) devo avere una pellicola selezionata in griglia
        If _pellicolaIdSelezionata <= 0 Then
            MessageBox.Show("Seleziona prima una pellicola dalla griglia.", "Attenzione",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 2) devo avere una marca selezionata (G2)
        Dim marcaId As Integer = IdCombo(cmbMarcaProfilo)
        If marcaId <= 0 Then
            MessageBox.Show("Seleziona una marca (G2).", "Attenzione",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 3) valori UI
        Dim codComm As String = txtCodiceCommerciale.Text.Trim()
        Dim codNum As String = txtCodiceProfiloNum.Text.Trim()
        Dim desMarca As String = txtDescrizioneMarca.Text.Trim()
        Dim valid As Integer = If(chkValidoMarca.Checked, 1, 0)

        If codComm = "" Then
            MessageBox.Show("Inserisci il codice commerciale (es. AP40).", "Attenzione",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If codNum = "" Then
            MessageBox.Show("Inserisci il codice profilo numerico (es. 40).", "Attenzione",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If codNum.Length = 1 Then codNum = "0" & codNum

        Dim tipoRiv As Integer = 1
        If rdbSoloEst.Checked Then tipoRiv = 2
        If rdbSoloInt.Checked Then tipoRiv = 3

        ' IMPORTANTISSIMO: mai NULL -> 0 se non scelto
        Dim cartellaColoreId As Integer = IdColoreCombo()

        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim coloreMarcaId As Integer = 0

            ' 4) esiste già associazione per (pellicola_id + marcaId)?
            Using cmdSel As New SQLiteCommand(
                "SELECT id FROM ColoriPerMarcaProfilo WHERE pellicola_id=@p AND marca_gruppo_id=@m;", conn)
                cmdSel.Parameters.AddWithValue("@p", _pellicolaIdSelezionata)
                cmdSel.Parameters.AddWithValue("@m", marcaId)

                Dim obj = cmdSel.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    coloreMarcaId = Convert.ToInt32(obj)
                End If
            End Using

            ' 5) insert / update ColoriPerMarcaProfilo
            If coloreMarcaId = 0 Then
                Using cmdIns As New SQLiteCommand(
                    "INSERT INTO ColoriPerMarcaProfilo " &
                    "(pellicola_id, marca_gruppo_id, codice_commerciale, codice_profilo_num, descrizione_marca, is_valid, tipo_rivestimento, cartella_colore_id) " &
                    "VALUES (@p,@m,@cc,@cn,@d,@v,@tr,@cartId);", conn)

                    cmdIns.Parameters.AddWithValue("@p", _pellicolaIdSelezionata)
                    cmdIns.Parameters.AddWithValue("@m", marcaId)
                    cmdIns.Parameters.AddWithValue("@cc", codComm)
                    cmdIns.Parameters.AddWithValue("@cn", codNum)
                    cmdIns.Parameters.AddWithValue("@d", desMarca)
                    cmdIns.Parameters.AddWithValue("@v", valid)
                    cmdIns.Parameters.AddWithValue("@tr", tipoRiv)
                    cmdIns.Parameters.AddWithValue("@cartId", cartellaColoreId) ' <-- MAI NULL
                    cmdIns.ExecuteNonQuery()
                End Using

                Using cmdId As New SQLiteCommand("SELECT last_insert_rowid();", conn)
                    coloreMarcaId = Convert.ToInt32(cmdId.ExecuteScalar())
                End Using
            Else
                Using cmdUpd As New SQLiteCommand(
                    "UPDATE ColoriPerMarcaProfilo " &
                    "SET codice_commerciale=@cc, codice_profilo_num=@cn, descrizione_marca=@d, is_valid=@v, tipo_rivestimento=@tr, cartella_colore_id=@cartId " &
                    "WHERE id=@id;", conn)

                    cmdUpd.Parameters.AddWithValue("@cc", codComm)
                    cmdUpd.Parameters.AddWithValue("@cn", codNum)
                    cmdUpd.Parameters.AddWithValue("@d", desMarca)
                    cmdUpd.Parameters.AddWithValue("@v", valid)
                    cmdUpd.Parameters.AddWithValue("@tr", tipoRiv)
                    cmdUpd.Parameters.AddWithValue("@cartId", cartellaColoreId) ' <-- MAI NULL
                    cmdUpd.Parameters.AddWithValue("@id", coloreMarcaId)
                    cmdUpd.ExecuteNonQuery()
                End Using
            End If

            ' 6) reset sistemi (cancello e reinserisco)
            Using cmdDel As New SQLiteCommand("DELETE FROM ColoriPerMarcaProfilo_Sistemi WHERE colore_marca_id=@id;", conn)
                cmdDel.Parameters.AddWithValue("@id", coloreMarcaId)
                cmdDel.ExecuteNonQuery()
            End Using

            ' 7) inserisco checked
            For i As Integer = 0 To clbSistemi.Items.Count - 1
                If clbSistemi.GetItemChecked(i) Then
                    Dim v = TryCast(clbSistemi.Items(i), VoceCombo)
                    If v IsNot Nothing Then
                        Using cmdInsSys As New SQLiteCommand(
                            "INSERT INTO ColoriPerMarcaProfilo_Sistemi (colore_marca_id, sistema_id, is_ok) VALUES (@c,@s,1);", conn)
                            cmdInsSys.Parameters.AddWithValue("@c", coloreMarcaId)
                            cmdInsSys.Parameters.AddWithValue("@s", v.Id)
                            cmdInsSys.ExecuteNonQuery()
                        End Using
                    End If
                End If
            Next
        End Using

        MessageBox.Show("Associazione salvata.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    '=========================================================
    ' EVENTI
    '=========================================================
    Private Sub cmbFornitorePellicola_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFornitorePellicola.SelectedIndexChanged
        If _stoCaricando Then Return
        CaricaGrigliaPellicole()
    End Sub

    Private Sub txtCerca_TextChanged(sender As Object, e As EventArgs)
        ' Se vuoi usare una ricerca sulla griglia pellicole, dimmelo e la implemento qui.
        ' Per ora: non faccio nulla per non rompere.
    End Sub

    '=========================================================
    ' TABELLE DB (solo quelle gestite dalla form)
    '=========================================================
    Private Sub AssicuraTabellaFornitoriPellicola()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS FornitoriPellicola (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "nome TEXT NOT NULL," &
                "is_active INTEGER NOT NULL DEFAULT 1" &
                ");", conn)
                cmd.ExecuteNonQuery()
            End Using
            Using cmdFix As New SQLiteCommand("UPDATE FornitoriPellicola SET is_active=1 WHERE is_active IS NULL;", conn)
                cmdFix.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub AssicuraTabellaCartelleColori()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            Dim sql As String =
                "CREATE TABLE IF NOT EXISTS CartelleColori (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "codice TEXT NOT NULL," &              ' "R;G;B" (fill)
                "descrizione TEXT," &
                "colore_contorno TEXT NOT NULL," &     ' "R;G;B" (border)
                "is_active INTEGER NOT NULL DEFAULT 1" &
                ");"

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using

            Using cmdIdx As New SQLiteCommand(
                "CREATE UNIQUE INDEX IF NOT EXISTS ux_cartelleColori_codice ON CartelleColori(codice);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub AssicuraTabellaColoriPerMarcaProfilo()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()

            ' NOTA: qui uso cartella_colore_id NOT NULL DEFAULT 0 per evitare errori.
            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS ColoriPerMarcaProfilo (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "pellicola_id INTEGER NOT NULL," &
                "marca_gruppo_id INTEGER NOT NULL," &
                "codice_commerciale TEXT NOT NULL," &
                "codice_profilo_num TEXT NOT NULL," &
                "descrizione_marca TEXT," &
                "is_valid INTEGER NOT NULL DEFAULT 1," &
                "tipo_rivestimento INTEGER NOT NULL DEFAULT 1," &
                "cartella_colore_id INTEGER NOT NULL DEFAULT 0," &
                "is_active INTEGER NOT NULL DEFAULT 1" &
                ");", conn)
                cmd.ExecuteNonQuery()
            End Using

            Using cmdIdx As New SQLiteCommand(
                "CREATE UNIQUE INDEX IF NOT EXISTS ux_coloriMarca_unico ON ColoriPerMarcaProfilo(pellicola_id, marca_gruppo_id);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using

            ' migrazione soft: se la tabella esiste già, assicuro che la colonna ci sia
            Dim cols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SQLiteCommand("PRAGMA table_info(ColoriPerMarcaProfilo);", conn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cols.Add(rd("name").ToString())
                    End While
                End Using
            End Using

            If Not cols.Contains("pellicola_id") Then
                ' se stavi usando "colore_neutro_id", qui NON faccio magie: meglio sistemare schema manuale se serve.
                ' (dimmi se esiste già la tabella vecchia e ti do lo script di migrazione)
            End If

            If Not cols.Contains("cartella_colore_id") Then
                Using cmd As New SQLiteCommand("ALTER TABLE ColoriPerMarcaProfilo ADD COLUMN cartella_colore_id INTEGER NOT NULL DEFAULT 0;", conn)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        End Using
    End Sub

    Private Sub AssicuraTabellaColoriPerMarcaProfiloSistemi()
        Using conn As New SQLiteConnection(GetConnString())
            conn.Open()
            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS ColoriPerMarcaProfilo_Sistemi (" &
                "id INTEGER PRIMARY KEY AUTOINCREMENT," &
                "colore_marca_id INTEGER NOT NULL," &
                "sistema_id INTEGER NOT NULL," &
                "is_ok INTEGER NOT NULL DEFAULT 1" &
                ");", conn)
                cmd.ExecuteNonQuery()
            End Using
            Using cmdIdx As New SQLiteCommand(
                "CREATE UNIQUE INDEX IF NOT EXISTS ux_coloriMarca_sist_unico ON ColoriPerMarcaProfilo_Sistemi(colore_marca_id, sistema_id);", conn)
                cmdIdx.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    '=========================================================
    ' UTIL: parse "R;G;B" o "R,G,B" o "#RRGGBB"
    '=========================================================
    Private Function ColorFromDb(val As String, fallback As Color) As Color
        Try
            If String.IsNullOrWhiteSpace(val) Then Return fallback
            Dim s As String = val.Trim()

            Dim sep As Char = If(s.Contains(";"c), ";"c, ","c)
            If s.Contains(sep) Then
                Dim parts = s.Split(sep)
                If parts.Length >= 3 Then
                    Dim r As Integer = Math.Max(0, Math.Min(255, Convert.ToInt32(parts(0).Trim())))
                    Dim g As Integer = Math.Max(0, Math.Min(255, Convert.ToInt32(parts(1).Trim())))
                    Dim b As Integer = Math.Max(0, Math.Min(255, Convert.ToInt32(parts(2).Trim())))
                    Return Color.FromArgb(r, g, b)
                End If
            End If

            If s.StartsWith("#"c) Then s = s.Substring(1)
            If s.Length = 6 Then
                Dim r As Integer = Convert.ToInt32(s.Substring(0, 2), 16)
                Dim g As Integer = Convert.ToInt32(s.Substring(2, 2), 16)
                Dim b As Integer = Convert.ToInt32(s.Substring(4, 2), 16)
                Return Color.FromArgb(r, g, b)
            End If

            Return fallback
        Catch
            Return fallback
        End Try
    End Function

    Private Function CalcolaContrasto(fill As Color) As Color
        Dim lum As Double = (0.299 * fill.R + 0.587 * fill.G + 0.114 * fill.B) / 255.0
        If lum > 0.6 Then Return Color.Black Else Return Color.White
    End Function

    '=========================================================
    ' EVENTI VUOTI (designer)
    '=========================================================
    Private Sub tsClienti_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles tsClienti.ItemClicked
    End Sub

    Private Sub txtFinitura_TextChanged(sender As Object, e As EventArgs) Handles txtFinitura.TextChanged
    End Sub

    Private Sub gbAssociazione_Enter(sender As Object, e As EventArgs) Handles gbAssociazione.Enter
    End Sub

End Class
