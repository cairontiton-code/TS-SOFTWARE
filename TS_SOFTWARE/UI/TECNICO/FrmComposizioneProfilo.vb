Option Strict On
Imports System.IO
Imports System.Data
Imports System.Drawing
Imports System.Data.SQLite
Imports netDxf
Imports DxfEnt = netDxf.Entities
Imports netDxf.Tables
Imports System.Drawing.Drawing2D
Imports System.Diagnostics




Public Class FrmComposizioneProfilo
    ' Tiene l’ultimo gruppo (padre) creato, così i figli vanno sotto
    Private _groupKeyCorrente As String = ""
    ' ✅ dati salvati per ogni componente (CompId)
    Private datiPerCompId As New Dictionary(Of Integer, Dictionary(Of String, String))
    Private Const TBL_SETUP As String = "ProfiliTecnici_ComposizioneTaglioSetupKV"
    ' ✅ CompId attualmente selezionato
    Private compIdCorrente As Integer = -1
    ' ✅ evita che gli eventi si richiamino a vicenda (loop)
    Private bloccaSync As Boolean = False


    ' ✅ Per ogni ID riga, memorizzo i dati inseriti nella UC
    Private datiPerId As New Dictionary(Of Integer, Dictionary(Of String, String))
    Private idCorrente As Integer = -1

    ' Questa classe serve per caricare ComboBox con (Id + Nome) e mostrare Nome a video
    Private Class VoceCombo
        Public Property Id As Integer
        Public Property Nome As String

        Public Sub New(id As Integer, nome As String)
            Me.Id = id
            Me.Nome = nome
        End Sub
        ' ID MP selezionata con la lente (serve dopo per inserirla in composizione)

        Public Overrides Function ToString() As String
            Return Nome
        End Function
    End Class
    Private _idMpSel As Integer = 0
    ' ID Lavorazione selezionata con la lente
    Private _idLavSel As Integer = 0

    Private _dtProfili As DataTable = Nothing
    ' Entità già pronte per essere disegnate (include blocchi esplosi)
    Private _dxfRenderEntities As List(Of DxfEnt.EntityObject) = Nothing
    Private Enum StatoForm
        Start
        Nuovo
        Selezionato
        Modifica
    End Enum
    Private _tblCatalogo As DataTable = Nothing
    Private _stato As StatoForm = StatoForm.Start
    Private _dtCatalogoTbl As DataTable = Nothing
    Private _bsCatalogo As New BindingSource()
    Private _editCompId As Integer = 0
    ' Percorso completo del file certificato selezionato
    Private _certificatoPath As String = ""
    Private _dtCatalogoDT As DataTable = Nothing
    Private _idProfiloBaseSel As Integer = 0

    '=========================================================
    ' CARTELLA IMMAGINI SEZIONI (come nel tuo screenshot)
    '=========================================================
    Private ReadOnly _imgDir As String = Path.Combine(Application.StartupPath, "IMG", "SEZIONI")

    '=========================================================
    ' VOCE COMBO (Id + Nome) per GruppiProfili
    '=========================================================
    Private Class VoceGruppoProfilo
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

    '=========================================================
    ' STATO FORM
    '=========================================================
    Private _stoCaricando As Boolean = False
    Private _profiloId As Integer = 0


    '=========================================================
    ' DXF - Stato rendering
    '=========================================================
    Private _dxfDoc As DxfDocument = Nothing
    Private _dxfHasBounds As Boolean = False
    Private _dxfMinX As Double
    Private _dxfMinY As Double
    Private _dxfMaxX As Double
    Private _dxfMaxY As Double

    Private Const _dxfMargin As Integer = 5

    '=========================================================
    ' DB - Connessione (standard progetto)
    '=========================================================
    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    '=========================================================
    ' LOAD
    '=========================================================
    '============================================================
    ' LOAD COMPLETO + FIX primo caricamento Taglio:
    ' - Quantità non visibile
    ' - Testo bottone Regole non visibile
    '============================================================
    Private Sub FrmComposizioneProfilo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        _stoCaricando = True

        Try

            ' ✅ MP / Lavorazioni (come già fai)
            InizializzaDtComposizioneMP()
            InizializzaDtComposizioneLav()

            '========================================================
            ' 1) DB: crea/migra tabelle e schema
            '========================================================
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()

                CreaTabelleTecnicheSeNonEsistono(cn)
                AssicuraColonnaCodiceManuale(cn)
                AssicuraColonnaD1Misure(cn)
                AssicuraColonnaTrasmittanza(cn)
                AssicuraColonnaCertificatoPath(cn)
                AssicuraTabellaMisure(cn)
                ' (se questa tabella esiste nel tuo progetto ok)
                AssicuraTabellaProfiliTecnici_ComposizioneTaglioSetup(cn)

                AssicuraTabellaLavorazioni(cn)
                AssicuraTabellaComposizione(cn)
                AssicuraTabellaRegoleTaglio(cn)

                ' ✅ Fix: tabella TaglioSetup coerente (troncatrice_secondaria_id)
                AssicuraTabellaTaglioSetup(cn)

                ' ✅ Tabella taglio (schema e migrazioni soft)
                AssicuraTabellaProfiliTecnici_ComposizioneTaglio(cn)


                ' ✅ Riparto + Troncatrici
                AssicuraTabellaRipartoTaglio(cn)
                AssicuraTabellaTroncatrici(cn)

                ' ✅ MP + Lav schema
                AssicuraTabellaMateriaPrima_Composizione(cn)
                AssicuraTabellaProfiliTecnici_ComposizioneMP(cn)
                AssicuraTabellaProfiliTecnici_ComposizioneLav(cn)
                CaricaUCInOgniTab()
            End Using






            ' ✅ QUESTA MANCAVA (se la usi nel form)
            'CaricaTroncatriceSecondariaDaDb(ripartoId)

            '========================================================
            ' 3) LISTA PROFILI
            '========================================================
            InizializzaDtLista()
            CaricaListaProfili()

            '========================================================
            ' 4) UI
            '========================================================
            cmbTipoTelaioMisure.DropDownStyle = ComboBoxStyle.DropDownList
            cmbTipoTelaioMisure.Items.Clear()
            cmbTipoTelaioMisure.Items.Add("Telaio L")
            cmbTipoTelaioMisure.Items.Add("Telaio Zeta")
            cmbTipoTelaioMisure.SelectedIndex = 0

            CaricaG1()
            ResetCombo(cmbG2)
            ResetCombo(cmbG3)
            ResetCombo(cmbG4)

            ' Popola cmbGuarnizione con voce vuota + NERA + GRIGIA
            cmbGuarnizione.Items.Clear()
            cmbGuarnizione.Items.Add(New VoceCombo(0, ""))
            cmbGuarnizione.Items.Add(New VoceCombo(3, "NERA"))
            cmbGuarnizione.Items.Add(New VoceCombo(4, "GRIGIA"))
            cmbGuarnizione.SelectedIndex = 0

            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)
            SetMisureVisibili(a:=True, b:=True, c:=True, d:=True, d1:=True, e:=True, f:=False, g:=False)
            PulisciPicture(picSezione)

            If picProfilo IsNot Nothing Then
                picProfilo.SizeMode = PictureBoxSizeMode.Zoom
                picProfilo.BorderStyle = BorderStyle.FixedSingle
            End If

            If picDxf IsNot Nothing Then
                picDxf.BackColor = Color.White
                picDxf.SizeMode = PictureBoxSizeMode.Normal
            End If

            ImpostaPicDxf()
            NuovoProfilo()
            ImpostaStatoForm(StatoForm.Start)

            '========================================================
            ' 5) Inizializza anche la griglia Componenti/Taglio (consigliato)
            '========================================================
            If dtComponentiTaglio IsNot Nothing AndAlso dtComponentiTaglio.Columns.Count = 0 Then
                InizializzaDtComponentiTaglio()
            End If

            '========================================================
            ' 6) SelectAll su numeric
            '========================================================
            AddHandler numA.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numB.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numC.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numC1.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numD.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numD1.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numE.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numF.Enter, AddressOf Numeric_Enter_SelectAll
            AddHandler numG.Enter, AddressOf Numeric_Enter_SelectAll

            AddHandler numA.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numB.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numC.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numC1.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numD.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numD1.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numE.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numF.MouseDown, AddressOf Numeric_MouseDown_SelectAll
            AddHandler numG.MouseDown, AddressOf Numeric_MouseDown_SelectAll

            AttivaSelezioneAutomatica(Me)

        Catch ex As Exception
            MessageBox.Show("Errore apertura form: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' ✅ IMPORTANTISSIMO: qui, alla fine di tutto
            _stoCaricando = False
        End Try

    End Sub
    Private Sub AssicuraTabellaMisure(cn As SQLiteConnection)

        '========================================================
        ' 1) Crea tabella se non esiste (include H..O)
        '========================================================
        Dim sqlCreate As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_Misure (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_id INTEGER NOT NULL UNIQUE,
    variante_telaio TEXT,
    A  REAL NOT NULL,
    B  REAL NOT NULL,
    C  REAL NOT NULL,
    C1 REAL NOT NULL DEFAULT 0,
    D  REAL NOT NULL,
    D1 REAL NOT NULL,
    E  REAL NOT NULL,
    F  REAL,
    G  REAL,
    H  REAL NOT NULL DEFAULT 0,
    I  REAL NOT NULL DEFAULT 0,
    J  REAL NOT NULL DEFAULT 0,
    K  REAL NOT NULL DEFAULT 0,
    L  REAL NOT NULL DEFAULT 0,
    M  REAL NOT NULL DEFAULT 0,
    N  REAL NOT NULL DEFAULT 0,
    O  REAL NOT NULL DEFAULT 0
);"

        Using cmd As New SQLiteCommand(sqlCreate, cn)
            cmd.ExecuteNonQuery()
        End Using

        '========================================================
        ' 2) Legge colonne esistenti
        '========================================================
        Dim haH As Boolean = False, haI As Boolean = False, haJ As Boolean = False
        Dim haK As Boolean = False, haL As Boolean = False, haM As Boolean = False
        Dim haN As Boolean = False, haO As Boolean = False, haC1 As Boolean = False

        Using cmdInfo As New SQLiteCommand("PRAGMA table_info(ProfiliTecnici_Misure);", cn)
            Using rd = cmdInfo.ExecuteReader()
                While rd.Read()
                    Dim nomeCol As String = rd("name").ToString().Trim().ToLower()

                    If nomeCol = "h" Then haH = True
                    If nomeCol = "i" Then haI = True
                    If nomeCol = "j" Then haJ = True
                    If nomeCol = "k" Then haK = True
                    If nomeCol = "l" Then haL = True
                    If nomeCol = "m" Then haM = True
                    If nomeCol = "n" Then haN = True
                    If nomeCol = "o" Then haO = True
                    If nomeCol = "c1" Then haC1 = True
                End While
            End Using
        End Using

        '========================================================
        ' 3) Aggiunge colonne mancanti (ALTER TABLE)
        '========================================================
        If Not haH Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN H REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haI Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN I REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haJ Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN J REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haK Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN K REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haL Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN L REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haM Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN M REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haN Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN N REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haO Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN O REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

        If Not haC1 Then
            Using cmdAlter As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN C1 REAL NOT NULL DEFAULT 0;", cn)
                cmdAlter.ExecuteNonQuery()
            End Using
        End If

    End Sub


    '=========================================================
    ' TOOLSTRIP
    '=========================================================
    Private Sub tsbNuovo_Click(sender As Object, e As EventArgs) Handles tsbNuovo.Click
        NuovoProfilo() ' pulisce i campi
        ImpostaStatoForm(StatoForm.Nuovo)
    End Sub

    Private Sub tsbSalva_Click(sender As Object, e As EventArgs) Handles tsbSalva.Click

        If _stoCaricando Then Exit Sub

        Dim old As Boolean = _stoCaricando
        _stoCaricando = True

        Try
            '========================================================
            ' 1) Forza commit valori (TextBox / Numeric / Combo)
            '========================================================
            Me.Validate()
            Me.ActiveControl = Nothing
            Application.DoEvents()

            '========================================================
            ' 2) Salva profilo (INSERT se _profiloId=0, UPDATE se >0)
            '========================================================
            Dim idPrima As Integer = _profiloId

            SalvaProfilo()

            ' Se non ha salvato (id rimane 0), esco senza fare refresh
            If _profiloId <= 0 Then
                MessageBox.Show("Salvataggio non completato (ID non valido).",
                            "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim idDaSelezionare As Integer = _profiloId

            '========================================================
            ' 3) Ricarico lista profili (senza far scattare eventi)
            '========================================================
            CaricaListaProfili()

            '========================================================
            ' 4) Riseleziono il profilo appena salvato
            '========================================================
            SelezionaProfiloInLista(idDaSelezionare)

            '========================================================
            ' 5) Stato form
            '========================================================
            ImpostaStatoForm(StatoForm.Start)


        Catch ex As Exception
            MessageBox.Show("Errore Salva: " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricando = old
        End Try

    End Sub


    Private Sub SelezionaProfiloInLista(idProfilo As Integer)

        If dtLista Is Nothing OrElse dtLista.Rows.Count = 0 Then Exit Sub

        ' colonna id (può essere "id" o "ID")
        Dim colId As String = If(dtLista.Columns.Contains("id"), "id",
                     If(dtLista.Columns.Contains("ID"), "ID", ""))

        If colId = "" Then Exit Sub

        ' ✅ scelgo una colonna VISIBILE per CurrentCell
        Dim colVisibile As String = ""
        If dtLista.Columns.Contains("codice") AndAlso dtLista.Columns("codice").Visible Then
            colVisibile = "codice"
        ElseIf dtLista.Columns.Contains("descrizione") AndAlso dtLista.Columns("descrizione").Visible Then
            colVisibile = "descrizione"
        Else
            ' fallback: prima colonna visibile
            For Each c As DataGridViewColumn In dtLista.Columns
                If c.Visible Then
                    colVisibile = c.Name
                    Exit For
                End If
            Next
        End If

        If colVisibile = "" Then Exit Sub

        For Each r As DataGridViewRow In dtLista.Rows
            If r Is Nothing OrElse r.IsNewRow Then Continue For

            Dim v As Integer = 0
            Integer.TryParse(Convert.ToString(r.Cells(colId).Value), v)

            If v = idProfilo Then
                dtLista.ClearSelection()
                r.Selected = True

                ' ✅ CurrentCell su colonna visibile (NON su id)
                dtLista.CurrentCell = r.Cells(colVisibile)

                ' ✅ scroll
                If r.Index >= 0 Then
                    dtLista.FirstDisplayedScrollingRowIndex = r.Index
                End If

                Exit For
            End If
        Next

    End Sub


    Private Function TrovaIdProfiloBaseDaCodice(codice As String) As Integer
        If String.IsNullOrWhiteSpace(codice) Then Return 0

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
            "SELECT id FROM ProfiliBase WHERE codice_commerciale = @c LIMIT 1;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@c", codice.Trim())
                Dim o = cmd.ExecuteScalar()
                If o Is Nothing OrElse IsDBNull(o) Then Return 0
                Return Convert.ToInt32(o)
            End Using
        End Using
    End Function


    '=========================================================
    ' NUOVO PROFILO (PC-00001)
    '=========================================================
    Private Sub NuovoProfilo()

        Dim old As Boolean = _stoCaricando
        _stoCaricando = True

        Try
            '=====================================================
            ' RESET ID
            '=====================================================
            _profiloId = 0

            '=====================================================
            ' CODICE NUOVO AUTOMATICO
            '=====================================================
            txtCodice.Text = GeneraNuovoCodiceProfilo()
            txtCodice.ReadOnly = True

            '=====================================================
            ' CAMPI BASE
            '=====================================================
            If txtCodiceManuale IsNot Nothing Then txtCodiceManuale.Clear()
            txtDescrizione.Clear()
            chkAttivo.Checked = True

            '=====================================================
            ' ✅ TRASMITTANZA + CERTIFICATO (NUOVO)
            '=====================================================
            If txtTrasmittanza IsNot Nothing Then txtTrasmittanza.Clear()

            ' Reset certificato
            _certificatoPath = ""

            If txtNomeCertificato IsNot Nothing Then txtNomeCertificato.Clear()

            ' Pulisce immagine profilo
            If picProfilo IsNot Nothing Then
                If picProfilo.Image IsNot Nothing Then
                    picProfilo.Image.Dispose()
                    picProfilo.Image = Nothing
                End If
            End If


            '=====================================================
            ' RESET COMBO GRUPPI
            '=====================================================
            CaricaG1()
            ResetCombo(cmbG2)
            ResetCombo(cmbG3)
            ResetCombo(cmbG4)

            ' Reset guarnizione -> voce vuota
            If cmbGuarnizione IsNot Nothing Then
                If cmbGuarnizione.Items.Count = 0 Then
                    cmbGuarnizione.Items.Add(New VoceCombo(0, ""))
                    cmbGuarnizione.Items.Add(New VoceCombo(3, "NERA"))
                    cmbGuarnizione.Items.Add(New VoceCombo(4, "GRIGIA"))
                End If
                cmbGuarnizione.SelectedIndex = 0
            End If

            '=====================================================
            ' RESET MISURE
            '=====================================================
            numA.Value = 0
            numB.Value = 0
            numC.Value = 0
            numC1.Value = 0

            numD.Value = 0
            numD1.Value = 0

            numE.Value = 0
            numF.Value = 0
            numG.Value = 0

            '=====================================================
            ' RESET TIPO TELAIO
            '=====================================================
            cmbTipoTelaioMisure.SelectedIndex = 0

            '=====================================================
            ' RESET UI IMMAGINE
            '=====================================================
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            SetMisureVisibili(
            a:=True, b:=True, c:=True,
            d:=True, d1:=True, e:=True,
            f:=False, g:=False
        )

            PulisciPicture(picSezione)

            '=====================================================
            ' AGGIORNA VISUALIZZAZIONE
            '=====================================================
            AggiornaTpMisureTecniche()

        Finally
            _stoCaricando = old
        End Try

    End Sub


    Private Function GeneraNuovoCodiceProfilo() As String
        Try
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()
                Dim sql As String =
                    "SELECT IFNULL(MAX(CAST(SUBSTR(codice, 4) AS INTEGER)),0) " &
                    "FROM ProfiliTecnici WHERE codice LIKE 'PC-%';"
                Using cmd As New SQLiteCommand(sql, cn)
                    Dim maxNum As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Dim nextNum As Integer = maxNum + 1
                    Return "PC-" & nextNum.ToString("00000")
                End Using
            End Using
        Catch
            Return "PC-00001"
        End Try
    End Function

    '=========================================================
    ' dtLista
    '=========================================================
    Private Sub InizializzaDtLista()
        If dtLista Is Nothing Then Exit Sub

        dtLista.AllowUserToAddRows = False
        dtLista.AllowUserToDeleteRows = False
        dtLista.ReadOnly = True
        dtLista.MultiSelect = False
        dtLista.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dtLista.AutoGenerateColumns = False
        dtLista.RowHeadersVisible = False

        dtLista.Columns.Clear()

        ' ID nascosto
        Dim colId As New DataGridViewTextBoxColumn() With {
        .Name = "id",
        .DataPropertyName = "id",
        .Visible = False
    }
        dtLista.Columns.Add(colId)

        ' Codice
        Dim colCod As New DataGridViewTextBoxColumn() With {
        .Name = "codice",
        .HeaderText = "Codice",
        .DataPropertyName = "codice",
        .Width = 30
    }
        colCod.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colCod.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        dtLista.Columns.Add(colCod)

        ' Descrizione
        Dim colDesc As New DataGridViewTextBoxColumn() With {
        .Name = "descrizione",
        .HeaderText = "Descrizione",
        .DataPropertyName = "descrizione",
        .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
    }
        dtLista.Columns.Add(colDesc)

        ' Gruppi (nomi)
        Dim colG1 As New DataGridViewTextBoxColumn() With {
        .Name = "g1_nome",
        .HeaderText = "TIPO",
        .DataPropertyName = "g1_nome",
        .Width = 100
    }
        dtLista.Columns.Add(colG1)

        Dim colG2 As New DataGridViewTextBoxColumn() With {
        .Name = "g2_nome",
        .HeaderText = "MARCHIO",
        .DataPropertyName = "g2_nome",
        .Width = 100
    }
        dtLista.Columns.Add(colG2)

        Dim colG3 As New DataGridViewTextBoxColumn() With {
        .Name = "g3_nome",
        .HeaderText = "SERIE",
        .DataPropertyName = "g3_nome",
        .Width = 100
    }
        dtLista.Columns.Add(colG3)

        Dim colG4 As New DataGridViewTextBoxColumn() With {
        .Name = "g4_nome",
        .HeaderText = "TIPO",
        .DataPropertyName = "g4_nome",
        .Width = 100
    }
        dtLista.Columns.Add(colG4)
    End Sub

    Private Sub CaricaListaProfili()

        Try
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()

                Dim sql As String =
            "SELECT p.id, p.codice, IFNULL(p.descrizione,'') AS descrizione, " &
            "IFNULL(g1.nome,'') AS g1_nome, " &
            "IFNULL(g2.nome,'') AS g2_nome, " &
            "IFNULL(g3.nome,'') AS g3_nome, " &
            "IFNULL(g4.nome,'') AS g4_nome, " &
            "IFNULL(p.riceve_prof_accopiatore,0) AS riceve_prof_accopiatore, " &
            "CASE WHEN IFNULL(p.riceve_prof_accopiatore,0)=1 THEN 'SI' ELSE 'NO' END AS riceve_accoppiatore " &
            "FROM ProfiliTecnici p " &
            "LEFT JOIN GruppiProfili g1 ON g1.id = p.g1_id " &
            "LEFT JOIN GruppiProfili g2 ON g2.id = p.g2_id " &
            "LEFT JOIN GruppiProfili g3 ON g3.id = p.g3_id " &
            "LEFT JOIN GruppiProfili g4 ON g4.id = p.g4_id " &
            "ORDER BY p.codice;"

                _dtProfili = New DataTable()

                Using da As New SQLiteDataAdapter(sql, cn)
                    da.Fill(_dtProfili)
                End Using

                dtLista.DataSource = _dtProfili

                '--- Larghezze colonne (come avevi già fatto)
                If dtLista.Columns.Contains("codice") Then
                    dtLista.Columns("codice").Width = 55
                End If

                If dtLista.Columns.Contains("descrizione") Then
                    dtLista.Columns("descrizione").Width = 250
                End If

                '--- Colonna leggibile SI/NO (opzionale ma utile)
                If dtLista.Columns.Contains("riceve_accoppiatore") Then
                    dtLista.Columns("riceve_accoppiatore").HeaderText = "Accop."
                    dtLista.Columns("riceve_accoppiatore").Width = 55
                End If

                '--- Se NON vuoi mostrare il numerico 0/1, lo nascondiamo
                If dtLista.Columns.Contains("riceve_prof_accopiatore") Then
                    dtLista.Columns("riceve_prof_accopiatore").Visible = False
                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Errore lista profili: " & ex.Message)
        End Try

    End Sub

    Private Sub AggiornaProfiloTecnico(idProfilo As Integer)

        If idProfilo <= 0 Then
            MessageBox.Show("Profilo non valido.", "Errore",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()

                Dim sql As String =
"UPDATE ProfiliTecnici SET
    codice = @codice,
    descrizione = @descrizione,
    g1_id = @g1,
    g2_id = @g2,
    g3_id = @g3,
    g4_id = @g4,
    riceve_prof_accopiatore = @accop
WHERE id = @id;"

                Using cmd As New SQLiteCommand(sql, cn)

                    cmd.Parameters.AddWithValue("@codice", txtCodiceManuale.Text.Trim())
                    cmd.Parameters.AddWithValue("@descrizione", txtDescrizione.Text.Trim())

                    ' ✅ Combo gruppi → salvo ID
                    cmd.Parameters.AddWithValue("@g1", Convert.ToInt32(cmbG1.SelectedValue))
                    cmd.Parameters.AddWithValue("@g2", Convert.ToInt32(cmbG2.SelectedValue))
                    cmd.Parameters.AddWithValue("@g3", Convert.ToInt32(cmbG3.SelectedValue))
                    cmd.Parameters.AddWithValue("@g4", Convert.ToInt32(cmbG4.SelectedValue))

                    ' ✅ Checkbox o Combo SI/NO
                    cmd.Parameters.AddWithValue("@accop", If(chkRiceveProfAccopiatore.Checked, 1, 0))

                    cmd.Parameters.AddWithValue("@id", idProfilo)

                    cmd.ExecuteNonQuery()
                End Using

            End Using

            MessageBox.Show("Profilo modificato correttamente.", "OK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore AggiornaProfiloTecnico: " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    Private Sub dtLista_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
Handles dtLista.CellClick

        If _stoCaricando Then Exit Sub
        If e.RowIndex < 0 Then Exit Sub
        If dtLista.CurrentRow Is Nothing Then Exit Sub

        Dim idObj = dtLista.CurrentRow.Cells("id").Value
        If idObj Is Nothing OrElse IsDBNull(idObj) Then Exit Sub

        Dim id As Integer = Convert.ToInt32(idObj)
        If id <= 0 Then Exit Sub

        _stoCaricando = True
        Try
            ' 1) Carica dati profilo (tab “Dati Base”, ecc.)
            CaricaProfiloById(id)

            ' 2) ASSICURA schema tabella TAGLIO
            EnsureProfiliTecniciComposizioneTaglioSchema()

            ' 3) Carica Componenti/Taglio dal DB
            CaricaComponentiTaglio(id)
            AggiornaTabDaComponenti()

            ' 4) Carica MP dal DB
            CaricaComposizioneMP(id)

            ' 4.1) Assicura schema tabella LAVORAZIONI
            EnsureProfiliTecniciComposizioneLavSchema()

            ' 4.2) Carica la griglia LAV dal DB
            CaricaComposizioneLav(id)

            ' 5) Stato form
            ImpostaStatoForm(StatoForm.Selezionato)

        Finally
            _stoCaricando = False
        End Try

    End Sub
    Private Sub AggiornaTabDaComponenti()

        ' ✅ Conta quante righe reali ci sono
        Dim numRighe As Integer = dtComponentiTaglio.Rows.
        Cast(Of DataGridViewRow)().
        Where(Function(r) Not r.IsNewRow).
        Count()

        ' ✅ Aggiorna testo delle tab necessarie
        For i As Integer = 0 To numRighe - 1

            Dim codice As String =
            dtComponentiTaglio.Rows(i).Cells("colCodice").Value.ToString()

            TabTaglioComponenti.TabPages(i).Text = codice

        Next

        ' ✅ Nasconde le tab in più rimuovendole
        While TabTaglioComponenti.TabPages.Count > numRighe
            TabTaglioComponenti.TabPages.RemoveAt(TabTaglioComponenti.TabPages.Count - 1)
        End While

    End Sub




    '========================================================
    ' STEP — Assicura schema tabella LAVORAZIONI
    '========================================================
    Private Sub EnsureProfiliTecniciComposizioneLavSchema(cn As SQLiteConnection)

        ' 1) Tabella
        Dim sqlCreate As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_ComposizioneLav (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_id INTEGER NOT NULL,
    ordine INTEGER NOT NULL,
    lavorazione_id INTEGER NOT NULL,
    quantita REAL NOT NULL DEFAULT 1,
    regole_ids TEXT NOT NULL DEFAULT '',
    is_active INTEGER NOT NULL DEFAULT 1
);"
        Using cmd As New SQLiteCommand(sqlCreate, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 2) Indice per caricare veloce
        Using cmd As New SQLiteCommand(
        "CREATE INDEX IF NOT EXISTS idx_pt_lav_profilo ON ProfiliTecnici_ComposizioneLav(profilo_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 3) Unico per UPSERT (profilo_id + ordine)
        Using cmd As New SQLiteCommand(
        "CREATE UNIQUE INDEX IF NOT EXISTS ux_pt_lav_profilo_ordine ON ProfiliTecnici_ComposizioneLav(profilo_id, ordine);", cn)
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    '=========================================================
    ' ASSICURA schema tabella LAVORAZIONI composizione profilo
    ' (puoi chiamarla ovunque, non serve passare cn)
    '=========================================================
    Private Sub EnsureProfiliTecniciComposizioneLavSchema()

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            ' 1) Crea tabella se non esiste
            Dim sqlCreate As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_ComposizioneLav (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_id INTEGER NOT NULL,
    ordine INTEGER NOT NULL,
    lavorazione_id INTEGER NOT NULL,
    quantita REAL NOT NULL DEFAULT 1,
    regole_ids TEXT NOT NULL DEFAULT '',
    is_active INTEGER NOT NULL DEFAULT 1
);"

            Using cmd As New SQLiteCommand(sqlCreate, cn)
                cmd.ExecuteNonQuery()
            End Using

            ' 2) Indici (performance + ordine unico)
            Using cmd As New SQLiteCommand(
            "CREATE INDEX IF NOT EXISTS idx_pt_clav_profilo ON ProfiliTecnici_ComposizioneLav(profilo_id);", cn)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New SQLiteCommand(
            "CREATE UNIQUE INDEX IF NOT EXISTS ux_pt_clav_profilo_ordine ON ProfiliTecnici_ComposizioneLav(profilo_id, ordine);", cn)
                cmd.ExecuteNonQuery()
            End Using

            ' 3) (Opzionale ma utile) evita doppioni stessa lavorazione nello stesso profilo
            Using cmd As New SQLiteCommand(
            "CREATE UNIQUE INDEX IF NOT EXISTS ux_pt_clav_profilo_lav ON ProfiliTecnici_ComposizioneLav(profilo_id, lavorazione_id);", cn)
                cmd.ExecuteNonQuery()
            End Using

        End Using

    End Sub

    ' Questa Sub assicura che la tabella ProfiliTecnici_ComposizioneTaglio esista
    ' e che abbia tutte le colonne necessarie (in particolare "origine_id").
    ' Questa Sub assicura che la tabella ProfiliTecnici_ComposizioneTaglio esista
    ' e che abbia tutte le colonne necessarie, senza perdere dati.
    Private Sub EnsureProfiliTecniciComposizioneTaglioSchema()

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            ' 1) Crea tabella completa se non esiste
            Dim sqlCreate As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_ComposizioneTaglio (
    id                 INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_tecnico_id INTEGER NOT NULL,
    ordine             INTEGER NOT NULL DEFAULT 1,

    rif                TEXT,                  -- 'PADRE' / 'FIGLIO'
    profilo_base_id    INTEGER NOT NULL DEFAULT 0,

    codice             TEXT,
    descrizione        TEXT,

    cutgroup           INTEGER DEFAULT 1,

    origine_id         INTEGER NOT NULL DEFAULT 0,   -- raggruppa PADRE+FIGLI (stesso origine_id)

    regole_ids         TEXT,                  -- es: '1;5;9'
    quantita           REAL NOT NULL DEFAULT 1
);"

            Using cmdCreate As New SQLiteCommand(sqlCreate, cn)
                cmdCreate.ExecuteNonQuery()
            End Using

            ' 2) Migrazione soft: aggiunge colonne mancanti
            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "ordine") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN ordine INTEGER NOT NULL DEFAULT 1;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "rif") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN rif TEXT;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "profilo_base_id") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN profilo_base_id INTEGER NOT NULL DEFAULT 0;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "codice") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN codice TEXT;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "descrizione") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN descrizione TEXT;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "cutgroup") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN cutgroup INTEGER DEFAULT 1;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "origine_id") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN origine_id INTEGER NOT NULL DEFAULT 0;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "regole_ids") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN regole_ids TEXT;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "quantita") Then
                Using cmd As New SQLiteCommand(
                "ALTER TABLE ProfiliTecnici_ComposizioneTaglio ADD COLUMN quantita REAL NOT NULL DEFAULT 1;", cn)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' 3) Indici utili
            Using cmd As New SQLiteCommand(
            "CREATE INDEX IF NOT EXISTS idx_pt_taglio_profilo ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id);", cn)
                cmd.ExecuteNonQuery()
            End Using

            Using cmd As New SQLiteCommand(
            "CREATE INDEX IF NOT EXISTS idx_pt_taglio_origine ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id, origine_id);", cn)
                cmd.ExecuteNonQuery()
            End Using

        End Using

    End Sub






    Private Sub dtLista_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtLista.CellContentClick
        ' Vuoto
    End Sub

    '=========================================================
    ' CASCATA GRUPPI (cmbG1..cmbG4)
    '=========================================================
    Private Sub CaricaG1()
        cmbG1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbG1.Items.Clear()
        cmbG1.Items.Add(New VoceGruppoProfilo(0, ""))

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()
            Dim sql As String =
                "SELECT id, nome FROM GruppiProfili " &
                "WHERE padre_id IS NULL AND is_active=1 " &
                "ORDER BY ordine, nome;"
            Using cmd As New SQLiteCommand(sql, cn)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        cmbG1.Items.Add(New VoceGruppoProfilo(
                            Convert.ToInt32(rd("id")),
                            rd("nome").ToString()
                        ))
                    End While
                End Using
            End Using
        End Using

        If cmbG1.Items.Count > 0 Then cmbG1.SelectedIndex = 0
    End Sub

    Private Sub CaricaFigli(combo As ComboBox, padreId As Integer)
        combo.DropDownStyle = ComboBoxStyle.DropDownList
        combo.Items.Clear()
        combo.Items.Add(New VoceGruppoProfilo(0, ""))

        If padreId <= 0 Then
            combo.SelectedIndex = 0
            Exit Sub
        End If

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()
            Dim sql As String =
                "SELECT id, nome FROM GruppiProfili " &
                "WHERE padre_id=@padre AND is_active=1 " &
                "ORDER BY ordine, nome;"
            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@padre", padreId)
                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        combo.Items.Add(New VoceGruppoProfilo(
                            Convert.ToInt32(rd("id")),
                            rd("nome").ToString()
                        ))
                    End While
                End Using
            End Using
        End Using

        If combo.Items.Count > 0 Then combo.SelectedIndex = 0
    End Sub

    Private Sub ResetCombo(combo As ComboBox)
        If combo Is Nothing Then Exit Sub
        combo.DropDownStyle = ComboBoxStyle.DropDownList
        combo.Items.Clear()
        combo.Items.Add(New VoceGruppoProfilo(0, ""))
        combo.SelectedIndex = 0
    End Sub

    Private Function GetIdDaComboGruppi(combo As ComboBox) As Integer
        Dim voce = TryCast(combo.SelectedItem, VoceGruppoProfilo)
        If voce Is Nothing Then Return 0
        Return voce.Id
    End Function

    Private Sub SelezionaComboPerId(combo As ComboBox, id As Integer)
        If combo Is Nothing Then Exit Sub

        If id <= 0 Then
            If combo.Items.Count > 0 Then combo.SelectedIndex = 0
            Exit Sub
        End If

        For i As Integer = 0 To combo.Items.Count - 1
            Dim v = TryCast(combo.Items(i), VoceGruppoProfilo)
            If v IsNot Nothing AndAlso v.Id = id Then
                combo.SelectedIndex = i
                Exit Sub
            End If
        Next

        If combo.Items.Count > 0 Then combo.SelectedIndex = 0
    End Sub

    Private Sub cmbG1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbG1.SelectedIndexChanged
        If _stoCaricando Then Exit Sub

        Dim idPadre As Integer = GetIdDaComboGruppi(cmbG1)

        _stoCaricando = True
        Try
            CaricaFigli(cmbG2, idPadre)
            ResetCombo(cmbG3)
            ResetCombo(cmbG4)
        Finally
            _stoCaricando = False
        End Try

        AggiornaTpMisureTecniche()
    End Sub

    Private Sub cmbG2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbG2.SelectedIndexChanged
        If _stoCaricando Then Exit Sub

        Dim idPadre As Integer = GetIdDaComboGruppi(cmbG2)

        _stoCaricando = True
        Try
            CaricaFigli(cmbG3, idPadre)
            ResetCombo(cmbG4)
        Finally
            _stoCaricando = False
        End Try

        AggiornaTpMisureTecniche()
    End Sub

    Private Sub cmbG3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbG3.SelectedIndexChanged
        If _stoCaricando Then Exit Sub

        Dim idPadre As Integer = GetIdDaComboGruppi(cmbG3)

        _stoCaricando = True
        Try
            CaricaFigli(cmbG4, idPadre)
        Finally
            _stoCaricando = False
        End Try

        AggiornaTpMisureTecniche()
    End Sub

    Private Sub cmbG4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbG4.SelectedIndexChanged
        If _stoCaricando Then Exit Sub
        AggiornaTpMisureTecniche()
        AggiornaAbilitazioneH()
    End Sub
    '=========================================================
    ' ABILITA/DISABILITA + VISIBILITÀ CAMPI EXTRA (H/I/J/L) in base a cmbG4
    ' - ANTA   -> H/I/J/L visibili + abilitati
    ' - TELAIO -> H/I/J/L nascosti + disabilitati
    ' - altri  -> H/I/J/L nascosti + disabilitati
    ' + EXTRA: gestione G (numG + lblGDesc)
    '=========================================================
    Private Sub AggiornaAbilitazioneH()
        If _stoCaricando Then Exit Sub

        Dim testo As String = If(cmbG4 Is Nothing, "", cmbG4.Text.Trim().ToLower())

        Dim isAnta As Boolean = testo.Contains("anta")
        Dim isTelaio As Boolean = testo.Contains("telaio")
        Dim isMontanteTraverso As Boolean = testo.Contains("montante") OrElse testo.Contains("traverso")

        '---------------------------------------------
        ' Helper: set visibilità + abilitazione
        '---------------------------------------------
        Dim SetVisEnable =
    Sub(lbl As Control, num As Control, desc As Control, visible As Boolean, enabled As Boolean)
        If lbl IsNot Nothing Then
            lbl.Visible = visible
            lbl.Enabled = enabled
        End If
        If num IsNot Nothing Then
            num.Visible = visible
            num.Enabled = enabled
        End If
        If desc IsNot Nothing Then
            desc.Visible = visible
            desc.Enabled = enabled
        End If
    End Sub

        '=====================================================
        ' EXTRA: G -> abilitato se TELAIO o ANTA
        ' + descrizione personalizzata
        '=====================================================
        If numG IsNot Nothing Then
            numG.Enabled = (isTelaio OrElse isAnta)
        End If

        If lblGDesc IsNot Nothing Then
            lblGDesc.Text = "Altezza Totale Profilo"
        End If

        '=====================================================
        ' 1) ANTA -> appare tutto (H I J L)
        '=====================================================
        If isAnta Then
            SetVisEnable(lblH, numH, lblHDesc, True, True)
            SetVisEnable(lblI, numI, lblIDesc, True, True)
            SetVisEnable(lblJ, numJ, lblJDesc, True, True)
            SetVisEnable(lblL, numL, lblLDesc, True, True)
            ' C1 visibile per ANTA
            If lblC1 IsNot Nothing Then lblC1.Visible = True : lblC1.Enabled = True
            If numC1 IsNot Nothing Then numC1.Visible = True : numC1.Enabled = True
            If Guarnizione IsNot Nothing Then Guarnizione.Visible = True : Guarnizione.Enabled = True
            Exit Sub
        End If

        '=====================================================
        ' 2) TELAIO -> nasconde tutto (H I J L)
        '=====================================================
        If isTelaio Then
            SetVisEnable(lblH, numH, lblHDesc, False, False)
            SetVisEnable(lblI, numI, lblIDesc, False, False)
            SetVisEnable(lblJ, numJ, lblJDesc, False, False)
            SetVisEnable(lblL, numL, lblLDesc, False, False)
            ' C1 visibile per TELAIO
            If lblC1 IsNot Nothing Then lblC1.Visible = True : lblC1.Enabled = True
            If numC1 IsNot Nothing Then numC1.Visible = True : numC1.Enabled = True
            If Guarnizione IsNot Nothing Then Guarnizione.Visible = True : Guarnizione.Enabled = True
            Exit Sub
        End If

        '=====================================================
        ' 3) MONTANTE / TRAVERSO -> C1 visibile
        '=====================================================
        If isMontanteTraverso Then
            SetVisEnable(lblH, numH, lblHDesc, False, False)
            SetVisEnable(lblI, numI, lblIDesc, False, False)
            SetVisEnable(lblJ, numJ, lblJDesc, False, False)
            SetVisEnable(lblL, numL, lblLDesc, False, False)
            ' C1 visibile per MONTANTE/TRAVERSO
            If lblC1 IsNot Nothing Then lblC1.Visible = True : lblC1.Enabled = True
            If numC1 IsNot Nothing Then numC1.Visible = True : numC1.Enabled = True
            If Guarnizione IsNot Nothing Then Guarnizione.Visible = True : Guarnizione.Enabled = True
            Exit Sub
        End If

        '=====================================================
        ' 4) ALTRI TIPI -> per sicurezza nascondo tutto
        '=====================================================
        SetVisEnable(lblH, numH, lblHDesc, False, False)
        SetVisEnable(lblI, numI, lblIDesc, False, False)
        SetVisEnable(lblJ, numJ, lblJDesc, False, False)
        SetVisEnable(lblL, numL, lblLDesc, False, False)
        ' C1 nascosto per altri tipi
        If lblC1 IsNot Nothing Then lblC1.Visible = False : lblC1.Enabled = False
        If numC1 IsNot Nothing Then numC1.Visible = False : numC1.Enabled = False
        If Guarnizione IsNot Nothing Then Guarnizione.Visible = False : Guarnizione.Enabled = False

    End Sub


    Private Sub cmbTipoTelaioMisure_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoTelaioMisure.SelectedIndexChanged
        If _stoCaricando Then Exit Sub
        AggiornaTpMisureTecniche()
    End Sub

    '=========================================================
    ' MATERIALI: cmbG1 decide PVC / ALLUMINIO / FERRO / LEGNO
    '=========================================================
    Private Function GetMaterialeDaG1() As String
        If cmbG1 Is Nothing Then Return "PVC"

        Dim testo As String = cmbG1.Text.Trim().ToUpper()

        If testo.Contains("PVC") Then Return "PVC"
        If testo.Contains("ALLUMINIO") OrElse testo.Contains("ALU") OrElse testo.Contains("ALUMINIO") Then Return "ALLUMINIO"
        If testo.Contains("FERRO") Then Return "FERRO"
        If testo.Contains("LEGNO") Then Return "LEGNO"

        Return "PVC"
    End Function

    '=========================================================
    ' Costruisce nome file immagine in base a Materiale + Tipo (cmbG4)
    '=========================================================
    Private Function GetNomeFileSezione(materiale As String, tipoG4 As String) As String
        materiale = materiale.Trim().ToUpper()
        tipoG4 = tipoG4.Trim().ToLower()

        ' TELAIO: dipende anche da variante L/Zeta
        If tipoG4.Contains("telaio") Then
            Dim variante As String = cmbTipoTelaioMisure.Text.Trim().ToLower()
            If variante.Contains("zeta") Then
                Return $"TELAIO_ZETA_{materiale}.png"
            Else
                Return $"TELAIO_L_{materiale}.png"
            End If
        End If

        If tipoG4.Contains("anta") Then
            Return $"ANTA_{materiale}.png"
        End If

        If tipoG4.Contains("montante") OrElse tipoG4.Contains("traverso") Then
            Return $"MONT-TRAV_{materiale}.png"
        End If

        If tipoG4.Contains("soglia") Then
            Return $"SOGLIA_{materiale}.png"
        End If

        If tipoG4.Contains("fermavetro") OrElse tipoG4.Contains("fermavetri") Then
            Return $"FERMAVETRI_{materiale}.png"
        End If

        ' ✅ ACCOPPIATORE (al posto di allargatore)
        If tipoG4.Contains("accoppiatore") OrElse tipoG4.Contains("accopiatore") Then
            Return $"ACCOPPIATORE_{materiale}.png"
        End If

        If tipoG4.Contains("scambio") OrElse tipoG4.Contains("battuta") Then
            Return $"SCAMBIO_BATTUTA_{materiale}.png"
        End If

        Return ""
    End Function

    '=========================================================
    ' TP MISURE TECNICHE: immagine + campi in base a cmbG4 + cmbG1
    '=========================================================
    Private Sub AggiornaTpMisureTecniche()

        If cmbG4 Is Nothing Then
            PulisciPicture(picSezione)
            Exit Sub
        End If

        ' combina cmbG3 + cmbG4 per catturare tutti i casi (es. FERMAVETRI in G3 con CLASSIC-LINE in G4)
        Dim tipoG3 As String = If(cmbG3 IsNot Nothing, cmbG3.Text.Trim().ToLower(), "")
        Dim tipoG4 As String = If(cmbG4 IsNot Nothing, cmbG4.Text.Trim().ToLower(), "")
        Dim tipo As String = (tipoG3 & " " & tipoG4).Trim()
        Dim materiale As String = GetMaterialeDaG1()

        '=====================================================
        ' 0) FORZA VISIBILITÀ (G NON DEVE MAI SPARIRE)
        '=====================================================
        If lblG IsNot Nothing Then lblG.Visible = True
        If numG IsNot Nothing Then numG.Visible = True
        If lblGDesc IsNot Nothing Then lblGDesc.Visible = True

        '=====================================================
        ' 1) DEFAULT UI (layout fisso, campi attivi standard)
        '=====================================================
        ImpostaVisibilitaTipoTelaio(False)
        ImpostaVisibilitaZeta(False)

        ' default: A..E + D1 attivi, F/G bloccati
        SetMisureAbilitate(a:=True, b:=True, c:=True, d:=True, d1:=True, e:=True, f:=False, g:=False)

        ' M, N, O -> nascosti per ora per tutti i tipi
        For Each ctrl As Control In New Control() {lblM, numM, lblMDesc, lblN, numN, lblNDesc, lblO, numO, lblODesc}
            If ctrl IsNot Nothing Then ctrl.Visible = False
        Next

        '=====================================================
        ' 2) REGOLE VISIBILITÀ PER TIPO PROFILO
        '=====================================================

        ' helper locale
        Dim ShowHIJKL = Sub(h As Boolean, i As Boolean, j As Boolean, k As Boolean, l As Boolean)
                            SetVisEnable(lblH, numH, lblHDesc, h, h)
                            SetVisEnable(lblI, numI, lblIDesc, i, i)
                            SetVisEnable(lblJ, numJ, lblJDesc, j, j)
                            SetVisEnable(lblK, numK, lblKDesc, k, k)
                            SetVisEnable(lblL, numL, lblLDesc, l, l)
                        End Sub

        ' -----------------------------------------------
        ' FERMAVETRO / FERMAVETRI  →  A, C
        ' -----------------------------------------------
        If tipo.Contains("fermavetro") OrElse tipo.Contains("fermavetri") Then
            SetMisureVisibili(a:=True, b:=False, c:=True, d:=False, d1:=False, e:=False, f:=False, g:=False)
            ShowHIJKL(False, False, False, False, False)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            ' -----------------------------------------------
            ' SCAMBIO BATTUTA  →  A, E
            ' -----------------------------------------------
        ElseIf tipo.Contains("scambio") OrElse tipo.Contains("battuta") Then
            SetMisureVisibili(a:=True, b:=False, c:=False, d:=False, d1:=False, e:=True, f:=False, g:=False)
            ShowHIJKL(False, False, False, False, False)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            ' -----------------------------------------------
            ' SOGLIA  →  A, B, E
            ' -----------------------------------------------
        ElseIf tipo.Contains("soglia") Then
            SetMisureVisibili(a:=True, b:=True, c:=False, d:=False, d1:=False, e:=True, f:=False, g:=False)
            ShowHIJKL(False, False, False, False, False)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            ' -----------------------------------------------
            ' ACCOPPIATORE  →  A, E
            ' -----------------------------------------------
        ElseIf tipo.Contains("accoppiatore") Then
            SetMisureVisibili(a:=True, b:=False, c:=False, d:=False, d1:=False, e:=True, f:=False, g:=False)
            ShowHIJKL(False, False, False, False, False)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            ' -----------------------------------------------
            ' ANTA  →  A, B, C, C1, D, E, G, H, I, J, K, L
            ' -----------------------------------------------
        ElseIf tipo.Contains("anta") Then
            SetMisureVisibili(a:=True, b:=True, c:=True, d:=True, d1:=False, e:=True, f:=False, g:=True)
            ShowHIJKL(True, True, True, True, True)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            ' -----------------------------------------------
            ' MONTANTE / TRAVERSO  →  A, B, C, D1, E
            ' -----------------------------------------------
        ElseIf tipo.Contains("montante") OrElse tipo.Contains("traverso") Then
            SetMisureVisibili(a:=True, b:=True, c:=True, d:=False, d1:=True, e:=True, f:=False, g:=False)
            ShowHIJKL(False, False, False, False, False)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)

            ' -----------------------------------------------
            ' TELAIO  →  L: A,B,C,C1,D,E,K  |  ZETA: A,B,C,C1,D1,E,F,G,K
            ' -----------------------------------------------
        ElseIf tipo.Contains("telaio") Then
            ImpostaVisibilitaTipoTelaio(True)

            Dim varTelaio As String = If(cmbTipoTelaioMisure Is Nothing, "", cmbTipoTelaioMisure.Text.Trim().ToLower())
            Dim isZeta As Boolean = varTelaio.Contains("zeta")

            If isZeta Then
                ImpostaVisibilitaZeta(True)
                SetMisureVisibili(a:=True, b:=True, c:=True, d:=False, d1:=True, e:=True, f:=True, g:=True)
                ShowHIJKL(False, False, False, True, False)
                If lblGDesc IsNot Nothing Then lblGDesc.Text = "G (A + F) - Totale con aletta Zeta"
                AggiornaGZeta()
            Else
                ImpostaVisibilitaZeta(False)
                SetMisureVisibili(a:=True, b:=True, c:=True, d:=True, d1:=False, e:=True, f:=False, g:=True)
                ShowHIJKL(False, False, False, True, False)
                If lblGDesc IsNot Nothing Then lblGDesc.Text = "G (A) - Totale telaio L"
                If numG IsNot Nothing AndAlso numA IsNot Nothing Then numG.Value = numA.Value
            End If

        Else
            SetMisureVisibili(a:=True, b:=True, c:=True, d:=True, d1:=True, e:=True, f:=False, g:=False)
            ShowHIJKL(False, False, False, False, False)
            ImpostaVisibilitaTipoTelaio(False)
            ImpostaVisibilitaZeta(False)
        End If

        '=====================================================
        ' Riallinea Enabled in base allo stato corrente
        ' (la Visible è già impostata sopra; l'Enabled
        '  dipende esclusivamente da ImpostaStatoForm)
        '=====================================================
        Dim modeEnabled As Boolean = (_stato = StatoForm.Nuovo OrElse _stato = StatoForm.Modifica)
        For Each ctrl As Control In New Control() {
                numA, numB, numC, numC1, numD, numD1, numE, numF, numG,
                numH, numI, numJ, numK, numL,
                lblA, lblB, lblC, lblC1, lblD, lblD1, lblE, lblF, lblG,
                lblH, lblI, lblJ, lblK, lblL}
            If ctrl IsNot Nothing AndAlso ctrl.Visible Then
                ctrl.Enabled = modeEnabled
            End If
        Next

        '=====================================================
        ' 3B) G visibilità (gestito nei rami sopra, non forzare)
        '=====================================================

        '=====================================================
        ' 4) IMMAGINE (Materiale + Tipo)
        '=====================================================
        Dim nomeFile As String = GetNomeFileSezione(materiale, tipo)

        If String.IsNullOrWhiteSpace(nomeFile) Then
            PulisciPicture(picSezione)
            Exit Sub
        End If

        Dim imgPath As String = Path.Combine(_imgDir, nomeFile)

        If Not File.Exists(imgPath) Then
            MessageBox.Show("Immagine NON trovata:" & vbCrLf & imgPath,
                        "Immagine mancante", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            PulisciPicture(picSezione)
        Else
            CaricaImmagineDaFile(picSezione, imgPath)
        End If

        '=====================================================
        ' 5) D1 default SOLO se D/D1 sono attivi
        '=====================================================
        If numD IsNot Nothing AndAlso numD.Enabled AndAlso numD1 IsNot Nothing AndAlso numD1.Enabled Then
            ApplicaDefaultD1()
        End If

        '=====================================================
        ' 6) Visibilità C1 (forza anche durante caricamento)
        '=====================================================
        Dim tipoC1 As String = (If(cmbG3 IsNot Nothing, cmbG3.Text.Trim().ToLower(), "") & " " &
                                If(cmbG4 IsNot Nothing, cmbG4.Text.Trim().ToLower(), "")).Trim()
        If String.IsNullOrWhiteSpace(tipoC1) AndAlso cmbG3 IsNot Nothing Then
            tipoC1 = cmbG3.Text.Trim().ToLower()
        End If
        Dim showC1 As Boolean = tipoC1.Contains("telaio") OrElse
                                tipoC1.Contains("anta") OrElse
                                tipoC1.Contains("montante") OrElse
                                tipoC1.Contains("traverso") OrElse
                                tipoC1.Contains("fermavetro") OrElse
                                tipoC1.Contains("fermavetri")
        If lblC1 IsNot Nothing Then lblC1.Visible = showC1 : lblC1.Enabled = showC1 AndAlso modeEnabled
        If numC1 IsNot Nothing Then numC1.Visible = showC1 : numC1.Enabled = showC1 AndAlso modeEnabled
        If Guarnizione IsNot Nothing Then Guarnizione.Visible = showC1 : Guarnizione.Enabled = showC1 AndAlso modeEnabled

        ' Riorganizza posizioni Y per eliminare spazi vuoti
        RiorganizzaMisureVisibili()

    End Sub

    '=========================================================
    ' RIORGANIZZA POSIZIONI Y DEI CAMPI MISURE VISIBILI
    ' Elimina i "buchi" lasciati dai campi nascosti
    '=========================================================
    Private Sub RiorganizzaMisureVisibili()

        ' X fissi dal designer
        Const xLbl As Integer = 386
        Const xNum As Integer = 408
        Const xDesc As Integer = 534
        Const startY As Integer = 50
        Const rowStep As Integer = 28

        ' Elenco ordinato di righe: (lbl, num, desc)
        ' desc può essere Nothing per righe senza testo descrittivo
        Dim righe As New List(Of Tuple(Of Label, NumericUpDown, Control)) From {
            Tuple.Create(lblA, numA, CType(lblADesc, Control)),
            Tuple.Create(lblB, numB, CType(lblBDesc, Control)),
            Tuple.Create(lblC, numC, CType(lblCDesc, Control)),
            Tuple.Create(lblC1, numC1, CType(Guarnizione, Control)),
            Tuple.Create(lblD, numD, CType(lblDDesc, Control)),
            Tuple.Create(lblD1, numD1, CType(lblD1Desc, Control)),
            Tuple.Create(lblE, numE, CType(lblEDesc, Control)),
            Tuple.Create(lblF, numF, CType(lblFDesc, Control)),
            Tuple.Create(lblG, numG, CType(lblGDesc, Control)),
            Tuple.Create(lblH, numH, CType(lblHDesc, Control)),
            Tuple.Create(lblI, numI, CType(lblIDesc, Control)),
            Tuple.Create(lblJ, numJ, CType(lblJDesc, Control)),
            Tuple.Create(lblK, numK, CType(lblKDesc, Control)),
            Tuple.Create(lblL, numL, CType(lblLDesc, Control))
        }

        Dim currentY As Integer = startY

        For Each riga In righe
            Dim lbl As Label = riga.Item1
            Dim num As NumericUpDown = riga.Item2
            Dim desc As Control = riga.Item3

            ' salta righe dove il num non esiste
            If num Is Nothing Then Continue For

            If num.Visible Then
                ' riposiziona
                If lbl IsNot Nothing Then lbl.Location = New Point(xLbl, currentY)
                num.Location = New Point(xNum, currentY - 2)
                If desc IsNot Nothing Then desc.Location = New Point(xDesc, currentY)
                currentY += rowStep
            End If
        Next

    End Sub

    Private Sub ImpostaCampoBloccato(lbl As Label, num As NumericUpDown, lblDesc As Label, attivo As Boolean)

        ' attivo = True  -> campo utilizzabile (bianco)
        ' attivo = False -> campo bloccato (grigio)

        If lbl IsNot Nothing Then lbl.Enabled = attivo
        If lblDesc IsNot Nothing Then lblDesc.Enabled = attivo

        If num IsNot Nothing Then
            num.Enabled = attivo

            If attivo Then
                num.BackColor = Color.White
                num.ForeColor = Color.Black
            Else
                num.BackColor = SystemColors.Control
                num.ForeColor = Color.Gray
            End If
        End If

    End Sub
    Private Sub SetMisureAbilitate(a As Boolean, b As Boolean, c As Boolean, d As Boolean, d1 As Boolean, e As Boolean, f As Boolean, g As Boolean)

        ImpostaCampoBloccato(lblA, numA, lblADesc, a)
        ImpostaCampoBloccato(lblB, numB, lblBDesc, b)
        ImpostaCampoBloccato(lblC, numC, lblCDesc, c)
        ImpostaCampoBloccato(lblD, numD, lblDDesc, d)
        ImpostaCampoBloccato(lblD1, numD1, lblD1Desc, d1)
        ImpostaCampoBloccato(lblE, numE, lblEDesc, e)
        ImpostaCampoBloccato(lblF, numF, lblFDesc, f)
        ImpostaCampoBloccato(lblG, numG, lblGDesc, g)

    End Sub



    '=========================================================
    ' VISIBILITA MISURE
    '=========================================================

    ''' <summary>Imposta visibilità e abilitazione di un gruppo label+numeric+desc</summary>
    Private Sub SetVisEnable(lbl As Label, num As NumericUpDown, desc As Label, vis As Boolean, ena As Boolean)
        If lbl IsNot Nothing Then lbl.Visible = vis : lbl.Enabled = ena
        If num IsNot Nothing Then num.Visible = vis : num.Enabled = ena
        If desc IsNot Nothing Then desc.Visible = vis : desc.Enabled = ena
    End Sub

    Private Sub SetMisureVisibili(a As Boolean, b As Boolean, c As Boolean, d As Boolean, d1 As Boolean, e As Boolean, f As Boolean, g As Boolean)
        ' A
        If lblA IsNot Nothing Then lblA.Visible = a
        If numA IsNot Nothing Then numA.Visible = a
        If lblADesc IsNot Nothing Then lblADesc.Visible = a

        ' B
        If lblB IsNot Nothing Then lblB.Visible = b
        If numB IsNot Nothing Then numB.Visible = b
        If lblBDesc IsNot Nothing Then lblBDesc.Visible = b

        ' C
        If lblC IsNot Nothing Then lblC.Visible = c
        If numC IsNot Nothing Then numC.Visible = c
        If lblCDesc IsNot Nothing Then lblCDesc.Visible = c

        ' D
        If lblD IsNot Nothing Then lblD.Visible = d
        If numD IsNot Nothing Then numD.Visible = d
        If lblDDesc IsNot Nothing Then lblDDesc.Visible = d

        ' D1
        If lblD1 IsNot Nothing Then lblD1.Visible = d1
        If numD1 IsNot Nothing Then numD1.Visible = d1
        If lblD1Desc IsNot Nothing Then lblD1Desc.Visible = d1

        ' E
        If lblE IsNot Nothing Then lblE.Visible = e
        If numE IsNot Nothing Then numE.Visible = e
        If lblEDesc IsNot Nothing Then lblEDesc.Visible = e

        ' F
        If lblF IsNot Nothing Then lblF.Visible = f
        If numF IsNot Nothing Then numF.Visible = f
        If lblFDesc IsNot Nothing Then lblFDesc.Visible = f

        ' G
        If lblG IsNot Nothing Then lblG.Visible = g
        If numG IsNot Nothing Then numG.Visible = g
        If lblGDesc IsNot Nothing Then lblGDesc.Visible = g
    End Sub

    Private Sub ImpostaVisibilitaTipoTelaio(visibile As Boolean)
        If lblTipoTelaio IsNot Nothing Then lblTipoTelaio.Visible = visibile
        If cmbTipoTelaioMisure IsNot Nothing Then cmbTipoTelaioMisure.Visible = visibile
    End Sub

    Private Sub ImpostaVisibilitaZeta(visibile As Boolean)
        If lblF IsNot Nothing Then lblF.Visible = visibile
        If numF IsNot Nothing Then numF.Visible = visibile
        If lblFDesc IsNot Nothing Then lblFDesc.Visible = visibile

        If lblG IsNot Nothing Then lblG.Visible = visibile
        If numG IsNot Nothing Then numG.Visible = visibile
        If lblGDesc IsNot Nothing Then lblGDesc.Visible = visibile
    End Sub

    '=========================================================
    ' D1: se 0 -> copia D
    '=========================================================
    Private Sub ApplicaDefaultD1()
        If numD Is Nothing OrElse numD1 Is Nothing Then Exit Sub
        If numD1.Value = 0D Then numD1.Value = numD.Value
    End Sub

    Private Sub numD1_Leave(sender As Object, e As EventArgs) Handles numD1.Leave
        If _stoCaricando Then Exit Sub
        ApplicaDefaultD1()
    End Sub

    Private Sub numD_ValueChanged(sender As Object, e As EventArgs) Handles numD.ValueChanged
        If _stoCaricando Then Exit Sub
        If numD1.Value = 0D Then numD1.Value = numD.Value
    End Sub

    '=========================================================
    ' ZETA: G = A + F
    '=========================================================
    Private Sub numA_ValueChanged(sender As Object, e As EventArgs) Handles numA.ValueChanged
        AggiornaGZeta()
    End Sub

    Private Sub numF_ValueChanged(sender As Object, e As EventArgs) Handles numF.ValueChanged
        AggiornaGZeta()
    End Sub

    Private Sub AggiornaGZeta()
        If _stoCaricando Then Exit Sub
        If cmbG4 Is Nothing OrElse cmbTipoTelaioMisure Is Nothing Then Exit Sub

        Dim tipoG4 As String = cmbG4.Text.Trim().ToLower()
        If Not tipoG4.Contains("telaio") Then Exit Sub

        Dim variante As String = cmbTipoTelaioMisure.Text.Trim().ToLower()
        If Not variante.Contains("zeta") Then Exit Sub

        Dim valoreAtteso As Decimal = numA.Value + numF.Value

        If valoreAtteso > numG.Maximum Then numG.Maximum = valoreAtteso
        If valoreAtteso < numG.Minimum Then numG.Minimum = valoreAtteso

        numG.Value = valoreAtteso
    End Sub

    '=========================================================
    ' SALVA PROFILO (INSERT se _profiloId=0, UPDATE se >0)
    ' Salva: codice, codice_manual, descrizione, g1..g4, attivo,
    '        trasmittanza, certificato_path, riceve_prof_accopiatore
    '        + MISURE (ProfiliTecnici_Misure)
    '=========================================================
    Private Sub SalvaProfilo()

        '--------------------------------------------------------
        ' 0) Commit dei controlli (importante per combobox / binding)
        '--------------------------------------------------------
        Me.Validate()

        CommitBindingSourceCombo(cmbG1)
        CommitBindingSourceCombo(cmbG2)
        CommitBindingSourceCombo(cmbG3)
        CommitBindingSourceCombo(cmbG4)

        '--------------------------------------------------------
        ' 1) Validazione (es: Telaio Zeta ecc.)
        '--------------------------------------------------------
        If Not ValidaPrimaDelSalvataggio() Then Exit Sub

        '--------------------------------------------------------
        ' 2) Leggo valori form UNA volta sola
        '--------------------------------------------------------
        Dim codice As String = If(txtCodice IsNot Nothing, txtCodice.Text.Trim(), "")
        Dim codiceManual As String = If(txtCodiceManuale IsNot Nothing, txtCodiceManuale.Text.Trim(), "")
        Dim descr As String = If(txtDescrizione IsNot Nothing, txtDescrizione.Text.Trim(), "")

        Dim g1Id As Integer = GetIdCombo(cmbG1)
        Dim g2Id As Integer = GetIdCombo(cmbG2)
        Dim g3Id As Integer = GetIdCombo(cmbG3)
        Dim g4Id As Integer = GetIdCombo(cmbG4)

        ' Attivo
        Dim attivo As Integer = 1
        If chkAttivo IsNot Nothing Then
            attivo = If(chkAttivo.Checked, 1, 0)
        End If

        ' Riceve profilo accoppiatore
        Dim riceveAcc As Integer = 0
        If chkRiceveProfAccopiatore IsNot Nothing Then
            riceveAcc = If(chkRiceveProfAccopiatore.Checked, 1, 0)
        End If

        ' ✅ Accopia (NUOVO)
        Dim accopia As Integer = 0
        If chkAccopia IsNot Nothing Then
            accopia = If(chkAccopia.Checked, 1, 0)
        End If

        ' Trasmittanza
        Dim trasm As Object = DBNull.Value
        If txtTrasmittanza IsNot Nothing Then
            Dim tmp As Double
            If Double.TryParse(txtTrasmittanza.Text.Replace(","c, "."c),
                           Globalization.NumberStyles.Any,
                           Globalization.CultureInfo.InvariantCulture,
                           tmp) Then
                trasm = tmp
            End If
        End If

        ' Certificato path (meglio salvare il path vero)
        Dim certPath As Object = DBNull.Value
        If Not String.IsNullOrWhiteSpace(_certificatoPath) Then
            certPath = _certificatoPath.Trim()
        End If

        ' Guarnizione
        Dim guarId As Object = DBNull.Value
        If cmbGuarnizione IsNot Nothing AndAlso cmbGuarnizione.SelectedIndex >= 0 Then
            Dim voceG = TryCast(cmbGuarnizione.SelectedItem, VoceCombo)
            If voceG IsNot Nothing AndAlso voceG.Id > 0 Then
                guarId = voceG.Id
            End If
        End If

        '--------------------------------------------------------
        ' 3) DB (profilo + misure nella stessa transazione)
        '--------------------------------------------------------
        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Using tr As SQLiteTransaction = cn.BeginTransaction()
                Try
                    ' Assicura tabelle/colonne principali
                    CreaTabelleTecnicheSeNonEsistono(cn)
                    AssicuraTabellaProfiliTecnici_ComposizioneTaglio(cn)

                    ' ✅ Assicura tabella MISURE (se non esiste)
                    Using cmd As New SQLiteCommand(
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_Misure (
    profilo_id INTEGER PRIMARY KEY,
    variante_telaio TEXT,
    A REAL, B REAL, C REAL, D REAL, D1 REAL, E REAL, F REAL, G REAL,
    FOREIGN KEY (profilo_id) REFERENCES ProfiliTecnici(id) ON DELETE CASCADE
);", cn, tr)
                        cmd.ExecuteNonQuery()
                    End Using

                    If _profiloId <= 0 Then
                        '========================
                        ' INSERT
                        '========================
                        Dim sqlIns As String =
"INSERT INTO ProfiliTecnici
 (codice, codice_manual, descrizione, g1_id, g2_id, g3_id, g4_id, attivo, trasmittanza, certificato_path, riceve_prof_accopiatore, accopia, guarnizione_id)
 VALUES
 (@cod,  @cm,          @des,        @g1,  @g2,  @g3,  @g4,  @att,  @tr,          @cp,             @rp,                    @accopia, @guar);
 SELECT last_insert_rowid();"

                        Using cmd As New SQLiteCommand(sqlIns, cn, tr)
                            cmd.Parameters.AddWithValue("@cod", codice)
                            cmd.Parameters.AddWithValue("@cm", If(String.IsNullOrWhiteSpace(codiceManual), CType(DBNull.Value, Object), codiceManual))
                            cmd.Parameters.AddWithValue("@des", descr)

                            cmd.Parameters.AddWithValue("@g1", If(g1Id <= 0, CType(DBNull.Value, Object), g1Id))
                            cmd.Parameters.AddWithValue("@g2", If(g2Id <= 0, CType(DBNull.Value, Object), g2Id))
                            cmd.Parameters.AddWithValue("@g3", If(g3Id <= 0, CType(DBNull.Value, Object), g3Id))
                            cmd.Parameters.AddWithValue("@g4", If(g4Id <= 0, CType(DBNull.Value, Object), g4Id))

                            cmd.Parameters.AddWithValue("@att", attivo)
                            cmd.Parameters.AddWithValue("@tr", trasm)
                            cmd.Parameters.AddWithValue("@cp", certPath)
                            cmd.Parameters.AddWithValue("@rp", riceveAcc)

                            ' ✅ parametro nuovo
                            cmd.Parameters.AddWithValue("@accopia", accopia)
                            cmd.Parameters.AddWithValue("@guar", guarId)

                            Dim obj = cmd.ExecuteScalar()
                            Dim idNew As Integer = 0
                            Integer.TryParse(Convert.ToString(obj), idNew)
                            _profiloId = idNew
                        End Using

                    Else
                        '========================
                        ' UPDATE
                        '========================
                        Dim sqlUp As String =
"UPDATE ProfiliTecnici SET
    codice=@cod,
    codice_manual=@cm,
    descrizione=@des,
    g1_id=@g1,
    g2_id=@g2,
    g3_id=@g3,
    g4_id=@g4,
    attivo=@att,
    trasmittanza=@tr,
    certificato_path=@cp,
    riceve_prof_accopiatore=@rp,
    accopia=@accopia,
    guarnizione_id=@guar
WHERE id=@id;"

                        Using cmd As New SQLiteCommand(sqlUp, cn, tr)
                            cmd.Parameters.AddWithValue("@cod", codice)
                            cmd.Parameters.AddWithValue("@cm", If(String.IsNullOrWhiteSpace(codiceManual), CType(DBNull.Value, Object), codiceManual))
                            cmd.Parameters.AddWithValue("@des", descr)

                            cmd.Parameters.AddWithValue("@g1", If(g1Id <= 0, CType(DBNull.Value, Object), g1Id))
                            cmd.Parameters.AddWithValue("@g2", If(g2Id <= 0, CType(DBNull.Value, Object), g2Id))
                            cmd.Parameters.AddWithValue("@g3", If(g3Id <= 0, CType(DBNull.Value, Object), g3Id))
                            cmd.Parameters.AddWithValue("@g4", If(g4Id <= 0, CType(DBNull.Value, Object), g4Id))

                            cmd.Parameters.AddWithValue("@att", attivo)
                            cmd.Parameters.AddWithValue("@tr", trasm)
                            cmd.Parameters.AddWithValue("@cp", certPath)
                            cmd.Parameters.AddWithValue("@rp", riceveAcc)

                            ' ✅ parametro nuovo
                            cmd.Parameters.AddWithValue("@accopia", accopia)
                            cmd.Parameters.AddWithValue("@guar", guarId)

                            cmd.Parameters.AddWithValue("@id", _profiloId)
                            cmd.ExecuteNonQuery()
                        End Using
                    End If

                    '--------------------------------------------------------
                    ' ✅ 4) Salva MISURE (nella stessa transazione)
                    '--------------------------------------------------------
                    If _profiloId > 0 Then
                        SalvaMisure(cn, tr, _profiloId)
                    End If

                    '--------------------------------------------------------
                    ' 5) Commit finale (profilo + misure)
                    '--------------------------------------------------------
                    tr.Commit()

                Catch ex As Exception
                    Try : tr.Rollback() : Catch : End Try
                    MessageBox.Show("Errore salvataggio: " & ex.Message, "Errore",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

    End Sub




    '=========================================================
    ' UPDATE completo su ProfiliTecnici (descrizione + manuale + gruppi + checkbox)
    '=========================================================
    Private Sub AggiornaProfiloTecnicoCompleto(
    cn As SQLiteConnection,
    tr As SQLiteTransaction,
    profiloId As Integer,
    codiceManuale As String,
    descrizione As String,
    g1Id As Integer,
    g2Id As Integer,
    g3Id As Integer,
    g4Id As Integer,
    riceveAcc As Integer)

        Dim sql As String =
"UPDATE ProfiliTecnici
 SET codice_manuale = @cm,
     descrizione = @des,
     g1_id = @g1,
     g2_id = @g2,
     g3_id = @g3,
     g4_id = @g4,
     riceve_prof_accopiatore = @acc
 WHERE id = @id;"

        Using cmd As New SQLiteCommand(sql, cn, tr)
            cmd.Parameters.AddWithValue("@cm", If(codiceManuale, ""))
            cmd.Parameters.AddWithValue("@des", If(descrizione, ""))
            cmd.Parameters.AddWithValue("@g1", g1Id)
            cmd.Parameters.AddWithValue("@g2", g2Id)
            cmd.Parameters.AddWithValue("@g3", g3Id)
            cmd.Parameters.AddWithValue("@g4", g4Id)
            cmd.Parameters.AddWithValue("@acc", riceveAcc)
            cmd.Parameters.AddWithValue("@id", profiloId)
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Private Function LeggiGDaDb(cn As SQLiteConnection, tr As SQLiteTransaction, profiloId As Integer) As String
        ' Se questa query dà errore, significa quasi sicuramente che le colonne NON esistono con quei nomi
        Using cmd As New SQLiteCommand("SELECT g1_id, g2_id, g3_id, g4_id FROM ProfiliTecnici WHERE id=@id;", cn, tr)
            cmd.Parameters.AddWithValue("@id", profiloId)
            Using rd = cmd.ExecuteReader()
                If rd.Read() Then
                    Dim g1 = If(IsDBNull(rd(0)), "NULL", rd(0).ToString())
                    Dim g2 = If(IsDBNull(rd(1)), "NULL", rd(1).ToString())
                    Dim g3 = If(IsDBNull(rd(2)), "NULL", rd(2).ToString())
                    Dim g4 = If(IsDBNull(rd(3)), "NULL", rd(3).ToString())
                    Return $"DB: g1_id={g1} g2_id={g2} g3_id={g3} g4_id={g4}"
                End If
            End Using
        End Using
        Return "DB: record non trovato"
    End Function

    Private Sub CommitBindingSourceCombo(cmb As ComboBox)
        If cmb Is Nothing Then Exit Sub

        Dim bs = TryCast(cmb.DataSource, BindingSource)
        If bs IsNot Nothing Then
            bs.EndEdit()
        End If
    End Sub

    Private Function GetIdCombo(cmb As ComboBox) As Integer
        If cmb Is Nothing Then Return 0

        ' 1) SelectedValue (se ValueMember impostato)
        If cmb.SelectedValue IsNot Nothing AndAlso Not IsDBNull(cmb.SelectedValue) Then
            Dim idSV As Integer
            If Integer.TryParse(cmb.SelectedValue.ToString(), idSV) Then Return idSV
        End If

        ' 2) Oggetti VoceCombo
        Dim v1 = TryCast(cmb.SelectedItem, VoceCombo)
        If v1 IsNot Nothing Then Return v1.Id

        ' ✅ 3) Oggetti VoceGruppoProfilo (queste sono le tue cmbG1..cmbG4)
        Dim v2 = TryCast(cmb.SelectedItem, VoceGruppoProfilo)
        If v2 IsNot Nothing Then Return v2.Id

        ' 4) DataRowView (DataTable/DataView)
        Dim vm As String = If(cmb.ValueMember, "").Trim()
        Dim drv = TryCast(cmb.SelectedItem, DataRowView)
        If drv IsNot Nothing Then
            If vm <> "" AndAlso drv.Row.Table.Columns.Contains(vm) Then
                Return Convert.ToInt32(drv(vm))
            End If
            If drv.Row.Table.Columns.Contains("id") Then
                Return Convert.ToInt32(drv("id"))
            End If
            Return Convert.ToInt32(drv.Row(0))
        End If

        ' 5) fallback: se in Text c'è un numero
        Dim idTxt As Integer
        If Integer.TryParse(cmb.Text, idTxt) Then Return idTxt

        Return 0
    End Function



    Private Sub AggiornaSoloGruppiProfili(cn As SQLiteConnection, tr As SQLiteTransaction,
                                     profiloId As Integer,
                                     g1Id As Integer, g2Id As Integer, g3Id As Integer, g4Id As Integer)

        ' Questa Sub aggiorna SOLO i campi gruppo (g1_id..g4_id) e non tocca altro.
        Dim sql As String =
"UPDATE ProfiliTecnici SET
 g1_id=@g1,
 g2_id=@g2,
 g3_id=@g3,
 g4_id=@g4
WHERE id=@id;"

        Using cmd As New SQLiteCommand(sql, cn, tr)
            cmd.Parameters.AddWithValue("@g1", If(g1Id <= 0, CType(DBNull.Value, Object), g1Id))
            cmd.Parameters.AddWithValue("@g2", If(g2Id <= 0, CType(DBNull.Value, Object), g2Id))
            cmd.Parameters.AddWithValue("@g3", If(g3Id <= 0, CType(DBNull.Value, Object), g3Id))
            cmd.Parameters.AddWithValue("@g4", If(g4Id <= 0, CType(DBNull.Value, Object), g4Id))
            cmd.Parameters.AddWithValue("@id", profiloId)
            cmd.ExecuteNonQuery()
        End Using
    End Sub


    '===============================================================================
    ' Inserisce un nuovo profilo tecnico nella tabella ProfiliTecnici
    ' Restituisce l’ID appena creato
    ' Include anche il nuovo flag chkRiceveProfAccopiatore
    '===============================================================================
    Private Function InserisciProfiloTecnico(cn As SQLiteConnection, tr As SQLiteTransaction,
                                        codiceAuto As String, codiceManuale As String,
                                        g1Id As Integer, g2Id As Integer, g3Id As Integer, g4Id As Integer) As Integer

        '------------------------------------------------------------------------
        ' Query SQL con il nuovo campo "riceve_prof_accopiatore"
        '------------------------------------------------------------------------
        Dim sql As String =
"INSERT INTO ProfiliTecnici
(codice, codice_manual, descrizione,
 g1_id, g2_id, g3_id, g4_id,
 attivo, trasmittanza, certificato_path,
 riceve_prof_accopiatore, guarnizione_id)
VALUES
(@cod, @manual, @des,
 @g1, @g2, @g3, @g4,
 @attivo, @trasm, @cert,
 @riceve, @guar);
SELECT last_insert_rowid();"

        Using cmd As New SQLiteCommand(sql, cn, tr)

            '------------------------------------------------------------
            ' Codice automatico
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@cod", codiceAuto)

            '------------------------------------------------------------
            ' Codice manuale (può essere NULL)
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@manual",
            If(String.IsNullOrWhiteSpace(codiceManuale),
               CType(DBNull.Value, Object),
               codiceManuale))

            '------------------------------------------------------------
            ' Descrizione inserita dall’utente
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@des", txtDescrizione.Text.Trim())

            '------------------------------------------------------------
            ' Gruppi gerarchici (se <=0 diventano NULL)
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@g1", If(g1Id <= 0, CType(DBNull.Value, Object), g1Id))
            cmd.Parameters.AddWithValue("@g2", If(g2Id <= 0, CType(DBNull.Value, Object), g2Id))
            cmd.Parameters.AddWithValue("@g3", If(g3Id <= 0, CType(DBNull.Value, Object), g3Id))
            cmd.Parameters.AddWithValue("@g4", If(g4Id <= 0, CType(DBNull.Value, Object), g4Id))

            '------------------------------------------------------------
            ' Trasmittanza calcolata
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@trasm", GetTrasmittanzaValore())

            '------------------------------------------------------------
            ' Certificato (path file, può essere NULL)
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@cert",
            If(String.IsNullOrWhiteSpace(_certificatoPath),
               CType(DBNull.Value, Object),
               _certificatoPath))

            '------------------------------------------------------------
            ' Flag Attivo
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@attivo", If(chkAttivo.Checked, 1, 0))

            '------------------------------------------------------------
            ' ✅ Nuovo Flag: Riceve Profilo Accoppiatore
            '------------------------------------------------------------
            cmd.Parameters.AddWithValue("@riceve",
            If(chkRiceveProfAccopiatore.Checked, 1, 0))

            '------------------------------------------------------------
            ' Guarnizione
            '------------------------------------------------------------
            Dim guarIdIns As Object = DBNull.Value
            If cmbGuarnizione IsNot Nothing AndAlso cmbGuarnizione.SelectedIndex >= 0 Then
                Dim voceGIns = TryCast(cmbGuarnizione.SelectedItem, VoceCombo)
                If voceGIns IsNot Nothing AndAlso voceGIns.Id > 0 Then
                    guarIdIns = voceGIns.Id
                ElseIf Integer.TryParse(cmbGuarnizione.SelectedValue?.ToString(), Nothing) Then
                    guarIdIns = CInt(cmbGuarnizione.SelectedValue)
                End If
            End If
            cmd.Parameters.AddWithValue("@guar", guarIdIns)

            '------------------------------------------------------------
            ' Restituisce l'ID appena inserito
            '------------------------------------------------------------
            Return Convert.ToInt32(cmd.ExecuteScalar())

        End Using

    End Function


    Private Sub AggiornaProfiloTecnico(cn As SQLiteConnection, tr As SQLiteTransaction,
                                  id As Integer, codiceAuto As String, codiceManuale As String,
                                  g1Id As Integer, g2Id As Integer, g3Id As Integer, g4Id As Integer)

        Dim sql As String =
"UPDATE ProfiliTecnici SET
 codice=@cod,
 codice_manual=@manual,
 descrizione=@des,
 g1_id=@g1,
 g2_id=@g2,
 g3_id=@g3,
 g4_id=@g4,
 attivo=@attivo,
 trasmittanza=@trasm,
 certificato_path=@cert,
 guarnizione_id=@guar
WHERE id=@id;"

        Using cmd As New SQLiteCommand(sql, cn, tr)

            cmd.Parameters.AddWithValue("@cod", codiceAuto)

            cmd.Parameters.AddWithValue("@manual",
            If(String.IsNullOrWhiteSpace(codiceManuale),
               CType(DBNull.Value, Object),
               codiceManuale))

            cmd.Parameters.AddWithValue("@des", txtDescrizione.Text.Trim())

            cmd.Parameters.AddWithValue("@g1", If(g1Id <= 0, CType(DBNull.Value, Object), g1Id))
            cmd.Parameters.AddWithValue("@g2", If(g2Id <= 0, CType(DBNull.Value, Object), g2Id))
            cmd.Parameters.AddWithValue("@g3", If(g3Id <= 0, CType(DBNull.Value, Object), g3Id))
            cmd.Parameters.AddWithValue("@g4", If(g4Id <= 0, CType(DBNull.Value, Object), g4Id))

            cmd.Parameters.AddWithValue("@attivo", If(chkAttivo.Checked, 1, 0))

            ' ✅ Trasmittanza (REAL)
            cmd.Parameters.AddWithValue("@trasm", GetTrasmittanzaValore())

            ' ✅ Percorso certificato (TEXT)
            cmd.Parameters.AddWithValue("@cert",
            If(String.IsNullOrWhiteSpace(_certificatoPath),
               CType(DBNull.Value, Object),
               _certificatoPath))

            ' ✅ Guarnizione
            Dim guarId As Object = DBNull.Value
            If cmbGuarnizione IsNot Nothing AndAlso cmbGuarnizione.SelectedIndex >= 0 Then
                Dim voceG = TryCast(cmbGuarnizione.SelectedItem, VoceCombo)
                If voceG IsNot Nothing AndAlso voceG.Id > 0 Then
                    guarId = voceG.Id
                ElseIf Integer.TryParse(cmbGuarnizione.SelectedValue?.ToString(), Nothing) Then
                    guarId = CInt(cmbGuarnizione.SelectedValue)
                End If
            End If
            cmd.Parameters.AddWithValue("@guar", guarId)

            cmd.Parameters.AddWithValue("@id", id)

            cmd.ExecuteNonQuery()
        End Using
    End Sub
    Private Sub SalvaMisure(cn As SQLiteConnection, tr As SQLiteTransaction, profiloId As Integer)

        '------------------------------------------------------------
        ' Capisco se sto salvando misure di un Telaio
        '------------------------------------------------------------
        Dim tipo As String = If(cmbG4 Is Nothing, "", cmbG4.Text.Trim().ToLower())
        Dim isTelaio As Boolean = tipo.Contains("telaio")

        '------------------------------------------------------------
        ' Variante telaio (solo per telaio)
        '------------------------------------------------------------
        Dim variante As Object = If(isTelaio, CType(cmbTipoTelaioMisure.Text.Trim(), Object), DBNull.Value)

        '------------------------------------------------------------
        ' Misure sempre presenti
        '------------------------------------------------------------
        Dim vA As Double = CDbl(numA.Value)
        Dim vB As Double = CDbl(numB.Value)
        Dim vC As Double = CDbl(numC.Value)
        Dim vC1 As Double = CDbl(numC1.Value)
        Dim vD As Double = CDbl(numD.Value)
        Dim vD1 As Double = CDbl(numD1.Value)
        Dim vE As Double = CDbl(numE.Value)

        Dim vH As Double = CDbl(numH.Value)
        Dim vI As Double = CDbl(numI.Value)
        Dim vJ As Double = CDbl(numJ.Value)
        Dim vK As Double = CDbl(numK.Value)
        Dim vL As Double = CDbl(numL.Value)
        Dim vM As Double = CDbl(numM.Value)
        Dim vN As Double = CDbl(numN.Value)
        Dim vO As Double = CDbl(numO.Value)

        '------------------------------------------------------------
        ' F e G solo se Zeta
        '------------------------------------------------------------
        Dim isZeta As Boolean =
    (isTelaio AndAlso cmbTipoTelaioMisure.Text.Trim().ToLower().Contains("zeta"))

        Dim vF As Object = If(isZeta, CType(CDbl(numF.Value), Object), DBNull.Value)
        Dim vG As Object = If(isZeta, CType(CDbl(numG.Value), Object), DBNull.Value)

        '------------------------------------------------------------
        ' UPSERT fino alla O
        '------------------------------------------------------------
        Dim sql As String =
"INSERT INTO ProfiliTecnici_Misure 
(profilo_id, variante_telaio, A, B, C, C1, D, D1, E, F, G, H, I, J, K, L, M, N, O)
VALUES 
(@id, @var, @A, @B, @C, @C1, @D, @D1, @E, @F, @G, @H, @I, @J, @K, @L, @M, @N, @O)
ON CONFLICT(profilo_id) DO UPDATE SET
 variante_telaio = excluded.variante_telaio,
 A = excluded.A,
 B = excluded.B,
 C = excluded.C,
 C1 = excluded.C1,
 D = excluded.D,
 D1 = excluded.D1,
 E = excluded.E,
 F = excluded.F,
 G = excluded.G,
 H = excluded.H,
 I = excluded.I,
 J = excluded.J,
 K = excluded.K,
 L = excluded.L,
 M = excluded.M,
 N = excluded.N,
 O = excluded.O;"

        '------------------------------------------------------------
        ' Esecuzione
        '------------------------------------------------------------
        Using cmd As New SQLiteCommand(sql, cn, tr)

            cmd.Parameters.AddWithValue("@id", profiloId)
            cmd.Parameters.AddWithValue("@var", variante)

            cmd.Parameters.AddWithValue("@A", vA)
            cmd.Parameters.AddWithValue("@B", vB)
            cmd.Parameters.AddWithValue("@C", vC)
            cmd.Parameters.AddWithValue("@C1", vC1)
            cmd.Parameters.AddWithValue("@D", vD)
            cmd.Parameters.AddWithValue("@D1", vD1)
            cmd.Parameters.AddWithValue("@E", vE)

            cmd.Parameters.AddWithValue("@F", vF)
            cmd.Parameters.AddWithValue("@G", vG)

            cmd.Parameters.AddWithValue("@H", vH)
            cmd.Parameters.AddWithValue("@I", vI)
            cmd.Parameters.AddWithValue("@J", vJ)
            cmd.Parameters.AddWithValue("@K", vK)
            cmd.Parameters.AddWithValue("@L", vL)
            cmd.Parameters.AddWithValue("@M", vM)
            cmd.Parameters.AddWithValue("@N", vN)
            cmd.Parameters.AddWithValue("@O", vO)

            cmd.ExecuteNonQuery()
        End Using

    End Sub
    Private Sub CaricaProfiloById(id As Integer)

        Try
            _stoCaricando = True

            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()

                '=====================================================
                ' 1) DATI BASE PROFILO (aggiunte: trasmittanza + certificato_path + riceve_prof_accopiatore + accopia)
                '=====================================================
                Dim sql As String =
"SELECT id, codice, IFNULL(codice_manual,'') AS codice_manual, " &
"IFNULL(descrizione,'') AS descrizione, " &
"IFNULL(g1_id,0) AS g1_id, IFNULL(g2_id,0) AS g2_id, IFNULL(g3_id,0) AS g3_id, IFNULL(g4_id,0) AS g4_id, " &
"IFNULL(attivo,1) AS attivo, " &
"IFNULL(trasmittanza,'') AS trasmittanza, " &
"IFNULL(certificato_path,'') AS certificato_path, " &
"IFNULL(riceve_prof_accopiatore,0) AS riceve_prof_accopiatore, " &
"IFNULL(accopia,0) AS accopia, " &
"IFNULL(guarnizione_id, -1) AS guarnizione_id " &
"FROM ProfiliTecnici WHERE id=@id;"

                Dim g1Id As Integer = 0, g2Id As Integer = 0, g3Id As Integer = 0, g4Id As Integer = 0

                Using cmd As New SQLiteCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@id", id)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("Profilo non trovato.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If

                        _profiloId = Convert.ToInt32(rd("id"))

                        txtCodice.Text = rd("codice").ToString()
                        txtCodice.ReadOnly = True

                        If txtCodiceManuale IsNot Nothing Then
                            txtCodiceManuale.Text = rd("codice_manual").ToString()
                        End If

                        If txtDescrizione IsNot Nothing Then
                            txtDescrizione.Text = rd("descrizione").ToString()
                        End If

                        If chkAttivo IsNot Nothing Then
                            chkAttivo.Checked = (Convert.ToInt32(rd("attivo")) = 1)
                        End If

                        ' ✅ CHECKBOX: riceve_prof_accopiatore (1=True, 0=False)
                        If chkRiceveProfAccopiatore IsNot Nothing Then
                            chkRiceveProfAccopiatore.Checked = (Convert.ToInt32(rd("riceve_prof_accopiatore")) = 1)
                        End If

                        ' ✅ CHECKBOX: accopia (1=True, 0=False)
                        If chkAccopia IsNot Nothing Then
                            chkAccopia.Checked = (Convert.ToInt32(rd("accopia")) = 1)
                        End If

                        ' ✅ Trasmittanza
                        If txtTrasmittanza IsNot Nothing Then
                            txtTrasmittanza.Text = rd("trasmittanza").ToString()
                        End If

                        ' ✅ Guarnizione
                        If cmbGuarnizione IsNot Nothing Then
                            Dim gId As Integer = Convert.ToInt32(rd("guarnizione_id"))
                            If gId > 0 Then
                                For Each item As Object In cmbGuarnizione.Items
                                    Dim voce = TryCast(item, VoceCombo)
                                    If voce IsNot Nothing AndAlso voce.Id = gId Then
                                        cmbGuarnizione.SelectedItem = item
                                        Exit For
                                    End If
                                Next
                                ' fallback: cerca per stringa se VoceCombo non usato
                                If cmbGuarnizione.SelectedIndex = -1 Then
                                    cmbGuarnizione.SelectedValue = gId
                                End If
                            Else
                                cmbGuarnizione.SelectedIndex = 0
                            End If
                        End If

                        ' ✅ Certificato (path + nome file)
                        _certificatoPath = rd("certificato_path").ToString()

                        If txtNomeCertificato IsNot Nothing Then
                            If String.IsNullOrWhiteSpace(_certificatoPath) Then
                                txtNomeCertificato.Text = ""
                            Else
                                txtNomeCertificato.Text = Path.GetFileName(_certificatoPath)
                            End If
                        End If

                        ' Gruppi
                        g1Id = Convert.ToInt32(rd("g1_id"))
                        g2Id = Convert.ToInt32(rd("g2_id"))
                        g3Id = Convert.ToInt32(rd("g3_id"))
                        g4Id = Convert.ToInt32(rd("g4_id"))

                    End Using
                End Using

                '=====================================================
                ' 2) RICOSTRUZIONE CASCATA COMBO G1..G4
                '=====================================================
                CaricaG1()
                SelezionaComboPerId(cmbG1, g1Id)

                CaricaFigli(cmbG2, g1Id)
                SelezionaComboPerId(cmbG2, g2Id)

                CaricaFigli(cmbG3, g2Id)
                SelezionaComboPerId(cmbG3, g3Id)

                CaricaFigli(cmbG4, g3Id)
                SelezionaComboPerId(cmbG4, g4Id)

                '=====================================================
                ' 3) CARICA MISURE (A..G + D1 + variante telaio + H..O)
                '=====================================================
                Dim sqlM As String =
"SELECT IFNULL(variante_telaio,'') AS variante_telaio, " &
"IFNULL(A,0) AS A, IFNULL(B,0) AS B, IFNULL(C,0) AS C, IFNULL(C1,0) AS C1, " &
"IFNULL(D,0) AS D, IFNULL(D1,0) AS D1, IFNULL(E,0) AS E, " &
"IFNULL(F,0) AS F, IFNULL(G,0) AS G, " &
"IFNULL(H,0) AS H, IFNULL(I,0) AS I, IFNULL(J,0) AS J, " &
"IFNULL(K,0) AS K, IFNULL(L,0) AS L, IFNULL(M,0) AS M, " &
"IFNULL(N,0) AS N, IFNULL(O,0) AS O " &
"FROM ProfiliTecnici_Misure WHERE profilo_id=@id;"

                Using cmdM As New SQLiteCommand(sqlM, cn)
                    cmdM.Parameters.AddWithValue("@id", _profiloId)

                    Using rd = cmdM.ExecuteReader()
                        If rd.Read() Then

                            numA.Value = CDec(Convert.ToDouble(rd("A")))
                            numB.Value = CDec(Convert.ToDouble(rd("B")))
                            numC.Value = CDec(Convert.ToDouble(rd("C")))
                            numC1.Value = CDec(Convert.ToDouble(rd("C1")))
                            numD.Value = CDec(Convert.ToDouble(rd("D")))
                            numD1.Value = CDec(Convert.ToDouble(rd("D1")))
                            numE.Value = CDec(Convert.ToDouble(rd("E")))
                            numF.Value = CDec(Convert.ToDouble(rd("F")))
                            numG.Value = CDec(Convert.ToDouble(rd("G")))

                            numH.Value = CDec(Convert.ToDouble(rd("H")))
                            numI.Value = CDec(Convert.ToDouble(rd("I")))
                            numJ.Value = CDec(Convert.ToDouble(rd("J")))
                            numK.Value = CDec(Convert.ToDouble(rd("K")))
                            numL.Value = CDec(Convert.ToDouble(rd("L")))
                            numM.Value = CDec(Convert.ToDouble(rd("M")))
                            numN.Value = CDec(Convert.ToDouble(rd("N")))
                            numO.Value = CDec(Convert.ToDouble(rd("O")))

                            ' Se D1 = 0, copia D
                            If numD1.Value = 0D Then numD1.Value = numD.Value

                            ' Variante telaio (Telaio L / Telaio Zeta)
                            Dim varTelaio As String = rd("variante_telaio").ToString().Trim()
                            If cmbTipoTelaioMisure IsNot Nothing AndAlso varTelaio <> "" Then
                                Dim idx As Integer = cmbTipoTelaioMisure.FindStringExact(varTelaio)
                                If idx >= 0 Then cmbTipoTelaioMisure.SelectedIndex = idx
                            End If

                        Else
                            ' Nessuna misura trovata
                            numA.Value = 0 : numB.Value = 0 : numC.Value = 0 : numC1.Value = 0
                            numD.Value = 0 : numD1.Value = 0
                            numE.Value = 0 : numF.Value = 0 : numG.Value = 0

                            numH.Value = 0 : numI.Value = 0 : numJ.Value = 0
                            numK.Value = 0 : numL.Value = 0 : numM.Value = 0
                            numN.Value = 0 : numO.Value = 0

                            If cmbTipoTelaioMisure IsNot Nothing Then cmbTipoTelaioMisure.SelectedIndex = 0
                        End If
                    End Using
                End Using

            End Using

            '=====================================================
            ' 4) Aggiorna UI (immagine + visibilità misure)
            '=====================================================
            AggiornaTpMisureTecniche()

            ' ✅ immagine profilo in tpDatiBase (da txtCodiceManuale)
            CaricaImmagineProfiloDaCodiceManuale()
            CaricaDxfDaCodiceManuale()

        Catch ex As Exception
            MessageBox.Show("Errore caricamento profilo: " & ex.Message,
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            _stoCaricando = False
        End Try

    End Sub



    '=========================================================
    ' TABELLE / COLONNE
    '=========================================================
    Private Sub CreaTabelleTecnicheSeNonEsistono(cn As SQLiteConnection)

        If cn Is Nothing Then Exit Sub
        If cn.State <> ConnectionState.Open Then cn.Open()

        Dim sql As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    codice TEXT NOT NULL UNIQUE,
    codice_manual TEXT,
    descrizione TEXT,
    g1_id INTEGER,
    g2_id INTEGER,
    g3_id INTEGER,
    g4_id INTEGER,
    attivo INTEGER NOT NULL DEFAULT 1,
    trasmittanza REAL,
    certificato_path TEXT,
    riceve_prof_accopiatore INTEGER NOT NULL DEFAULT 0,
    accopia INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (g1_id) REFERENCES GruppiProfili(id),
    FOREIGN KEY (g2_id) REFERENCES GruppiProfili(id),
    FOREIGN KEY (g3_id) REFERENCES GruppiProfili(id),
    FOREIGN KEY (g4_id) REFERENCES GruppiProfili(id)
);

CREATE TABLE IF NOT EXISTS ProfiliTecnici_Misure (
    profilo_id INTEGER PRIMARY KEY,
    variante_telaio TEXT,
    A REAL, B REAL, C REAL, D REAL, D1 REAL, E REAL, F REAL, G REAL,
    FOREIGN KEY (profilo_id) REFERENCES ProfiliTecnici(id) ON DELETE CASCADE
);"

        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        '=========================================================
        ' MIGRAZIONE: aggiunge colonne mancanti (DB già esistente)
        '=========================================================

        ' codice_manual (se per qualche DB vecchio manca)
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "codice_manual") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN codice_manual TEXT;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' trasmittanza
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "trasmittanza") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN trasmittanza REAL;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' certificato_path
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "certificato_path") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN certificato_path TEXT;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' ✅ riceve_prof_accopiatore (CHECKBOX)
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "riceve_prof_accopiatore") Then
            Using cmd As New SQLiteCommand(
            "ALTER TABLE ProfiliTecnici ADD COLUMN riceve_prof_accopiatore INTEGER NOT NULL DEFAULT 0;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' ✅ accopia (CHECKBOX)
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "accopia") Then
            Using cmd As New SQLiteCommand(
            "ALTER TABLE ProfiliTecnici ADD COLUMN accopia INTEGER NOT NULL DEFAULT 0;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        If Not ColonnaEsiste(cn, "ProfiliTecnici", "guarnizione_id") Then
            Using cmd As New SQLiteCommand(
            "ALTER TABLE ProfiliTecnici ADD COLUMN guarnizione_id INTEGER NULL DEFAULT NULL;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' (opzionale) g1..g4 nel caso DB vecchio senza gruppi
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "g1_id") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN g1_id INTEGER;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "g2_id") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN g2_id INTEGER;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "g3_id") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN g3_id INTEGER;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "g4_id") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN g4_id INTEGER;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' attivo (nel caso DB vecchio)
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "attivo") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN attivo INTEGER NOT NULL DEFAULT 1;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

    End Sub



    Private Sub AssicuraColonnaCodiceManuale(cn As SQLiteConnection)
        Dim esiste As Boolean = False

        Using cmd As New SQLiteCommand("PRAGMA table_info(ProfiliTecnici);", cn)
            Using rd As SQLiteDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim nomeCol As String = rd("name").ToString().Trim().ToLower()
                    If nomeCol = "codice_manual" Then
                        esiste = True
                        Exit While
                    End If
                End While
            End Using
        End Using

        If Not esiste Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN codice_manual TEXT;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Sub AssicuraColonnaD1Misure(cn As SQLiteConnection)
        Dim esiste As Boolean = False

        Using cmd As New SQLiteCommand("PRAGMA table_info(ProfiliTecnici_Misure);", cn)
            Using rd As SQLiteDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim nomeCol As String = rd("name").ToString().Trim().ToLower()
                    If nomeCol = "d1" Then
                        esiste = True
                        Exit While
                    End If
                End While
            End Using
        End Using

        If Not esiste Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Misure ADD COLUMN D1 REAL;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    '=========================================================
    ' HELPERS IMMAGINI (no lock file)
    '=========================================================
    Private Sub PulisciPicture(pb As PictureBox)
        If pb Is Nothing Then Exit Sub
        If pb.Image IsNot Nothing Then
            pb.Image.Dispose()
            pb.Image = Nothing
        End If
    End Sub

    Private Sub CaricaImmagineDaFile(pb As PictureBox, filePath As String)

        If pb Is Nothing Then Exit Sub

        PulisciPicture(pb)

        If String.IsNullOrWhiteSpace(filePath) Then Exit Sub
        If Not File.Exists(filePath) Then
            MessageBox.Show("Immagine NON trovata:" & vbCrLf & filePath, "Immagine mancante",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim bytes = File.ReadAllBytes(filePath)

        Using ms As New MemoryStream(bytes)
            Using imgTemp As System.Drawing.Image = System.Drawing.Image.FromStream(ms)
                pb.Image = New Bitmap(imgTemp) ' clone
            End Using
        End Using

        pb.SizeMode = PictureBoxSizeMode.Zoom
        pb.Refresh()

    End Sub


    '=========================================================
    ' VALIDAZIONE: Telaio Zeta → F > 0 e G = A + F
    '=========================================================
    Private Function ValidaPrimaDelSalvataggio() As Boolean

        Dim tipoG4 As String = If(cmbG4 Is Nothing, "", cmbG4.Text.Trim().ToLower())
        If Not tipoG4.Contains("telaio") Then Return True

        Dim variante As String = cmbTipoTelaioMisure.Text.Trim().ToLower()
        If Not variante.Contains("zeta") Then Return True

        Dim A As Decimal = numA.Value
        Dim F As Decimal = numF.Value
        Dim G As Decimal = numG.Value

        If F <= 0 Then
            MessageBox.Show("Telaio Zeta: il valore F deve essere maggiore di 0.",
                            "Errore Misure", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim valoreAtteso As Decimal = A + F
        If G <> valoreAtteso Then
            MessageBox.Show($"Telaio Zeta: il valore G deve essere uguale a A + F.{vbCrLf}" &
                            $"Valore richiesto: {valoreAtteso}",
                            "Errore Misure", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Sub btnCertificato_Click(sender As Object, e As EventArgs) Handles btnCertificato.Click

        Using ofd As New OpenFileDialog()
            ofd.Title = "Seleziona certificato"
            ofd.Filter = "PDF (*.pdf)|*.pdf|Tutti i file (*.*)|*.*"
            ofd.Multiselect = False

            If ofd.ShowDialog() = DialogResult.OK Then
                _certificatoPath = ofd.FileName

                ' Mostra solo nome file nella textbox read-only
                txtNomeCertificato.Text = Path.GetFileName(_certificatoPath)
            End If
        End Using

    End Sub

    Private Sub AssicuraColonnaTrasmittanza(cn As SQLiteConnection)
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "trasmittanza") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN trasmittanza REAL;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Sub AssicuraColonnaCertificatoPath(cn As SQLiteConnection)
        If Not ColonnaEsiste(cn, "ProfiliTecnici", "certificato_path") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici ADD COLUMN certificato_path TEXT;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    ' Ritorna True se la colonna esiste nella tabella indicata.
    Private Function ColonnaEsiste(cn As SQLiteConnection, nomeTabella As String, nomeColonna As String) As Boolean
        Using cmd As New SQLiteCommand($"PRAGMA table_info({nomeTabella});", cn)
            Using rd = cmd.ExecuteReader()
                While rd.Read()
                    Dim colName As String = rd("name").ToString()
                    If String.Equals(colName, nomeColonna, StringComparison.OrdinalIgnoreCase) Then
                        Return True
                    End If
                End While
            End Using
        End Using
        Return False
    End Function

    Private Function GetTrasmittanzaValore() As Object
        ' Se la textbox non esiste, non salvo nulla
        If txtTrasmittanza Is Nothing Then Return DBNull.Value

        Dim s As String = txtTrasmittanza.Text.Trim()

        ' Vuoto -> NULL nel DB
        If s = "" Then Return DBNull.Value

        ' Accetta virgola o punto
        s = s.Replace(",", ".")

        Dim v As Double
        If Double.TryParse(s,
                       Globalization.NumberStyles.Any,
                       Globalization.CultureInfo.InvariantCulture,
                       v) Then
            Return v
        End If

        MessageBox.Show("Valore Trasmittanza non valido. Inserisci un numero (es: 1,20).",
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        Return DBNull.Value
    End Function


    Private Sub ImpostaStatoForm(nuovoStato As StatoForm)

        _stato = nuovoStato

        '-----------------------------------------
        ' 1) SEMPRE ATTIVI
        '-----------------------------------------
        If tsbNuovo IsNot Nothing Then tsbNuovo.Enabled = True
        If btnEsci IsNot Nothing Then btnEsci.Enabled = True
        If tsbRicerca IsNot Nothing Then tsbRicerca.Enabled = True
        If txtCerca IsNot Nothing Then txtCerca.Enabled = True
        If dtLista IsNot Nothing Then dtLista.Enabled = True
        If tabProfilo IsNot Nothing Then tabProfilo.Enabled = True ' le tab sempre cliccabili

        '-----------------------------------------
        ' 2) DEFAULT: disabilito tutto quello che è “edit”
        '-----------------------------------------
        If tsbSalva IsNot Nothing Then tsbSalva.Enabled = False
        If btnModifica IsNot Nothing Then btnModifica.Enabled = False

        ' Disabilita TUTTI i controlli dentro i TabPage (ma le tab restano cliccabili)
        If tabProfilo IsNot Nothing Then
            For Each tp As TabPage In tabProfilo.TabPages
                SetControlliEnabled(tp, False)
            Next
        End If

        '-----------------------------------------
        ' 3) In base allo stato, riabilito quello che serve
        '-----------------------------------------
        Select Case _stato

            Case StatoForm.Start
            ' Solo ricerca/lista + tab headers (contenuto tab bloccato)

            Case StatoForm.Nuovo
                ' abilito contenuto tab
                If tabProfilo IsNot Nothing Then
                    For Each tp As TabPage In tabProfilo.TabPages
                        SetControlliEnabled(tp, True)
                    Next
                End If
                If tsbSalva IsNot Nothing Then tsbSalva.Enabled = True
                If btnModifica IsNot Nothing Then btnModifica.Enabled = False

            Case StatoForm.Selezionato
                ' contenuto tab bloccato, ma posso entrare in modifica
                If btnModifica IsNot Nothing Then btnModifica.Enabled = True
                If tsbSalva IsNot Nothing Then tsbSalva.Enabled = False

            Case StatoForm.Modifica
                ' abilito contenuto tab per edit
                If tabProfilo IsNot Nothing Then
                    For Each tp As TabPage In tabProfilo.TabPages
                        SetControlliEnabled(tp, True)
                    Next
                End If
                If tsbSalva IsNot Nothing Then tsbSalva.Enabled = True
                If btnModifica IsNot Nothing Then btnModifica.Enabled = False

        End Select

        '-----------------------------------------
        ' 4) Alcune cose NON devono mai bloccarsi
        '-----------------------------------------
        If txtCerca IsNot Nothing Then txtCerca.Enabled = True
        If dtLista IsNot Nothing Then dtLista.Enabled = True

        '-----------------------------------------
        ' ✅ Nuova CheckBox: Riceve Profilo Accoppiatore
        '    Abilitata solo in Nuovo/Modifica
        '-----------------------------------------
        If chkRiceveProfAccopiatore IsNot Nothing Then
            chkRiceveProfAccopiatore.Enabled =
            (_stato = StatoForm.Nuovo OrElse _stato = StatoForm.Modifica)
        End If

    End Sub

    Private Sub SetControlliEnabled(parentCtrl As Control, enabled As Boolean)

        For Each c As Control In parentCtrl.Controls

            ' NON blocchiamo dtLista o ricerca (se stanno dentro per qualche motivo)
            If c Is dtLista OrElse c Is txtCerca Then
                Continue For
            End If

            ' Se hai un pulsante esci dentro tab, non bloccarlo
            If btnEsci IsNot Nothing AndAlso c Is btnEsci Then
                Continue For
            End If

            c.Enabled = enabled

            ' ricorsione: se è un container (Panel, GroupBox, TabPage ecc)
            If c.HasChildren Then
                SetControlliEnabled(c, enabled)
            End If
        Next

    End Sub

    Private Sub btnModifica_Click(sender As Object, e As EventArgs) Handles btnModifica.Click
        If _profiloId <= 0 Then Exit Sub
        ImpostaStatoForm(StatoForm.Modifica)
    End Sub

    '=========================================================
    ' Seleziona automaticamente tutto il testo quando entri
    ' in un NumericUpDown (TAB veloce)
    '=========================================================
    Private Sub Numeric_Enter_SelectAll(sender As Object, e As EventArgs)

        Dim num As NumericUpDown = TryCast(sender, NumericUpDown)
        If num Is Nothing Then Exit Sub

        ' Piccolo delay per permettere al controllo di ricevere focus
        BeginInvoke(Sub()
                        num.Select(0, num.Text.Length)
                    End Sub)

    End Sub
    Private Sub Numeric_MouseDown_SelectAll(sender As Object, e As MouseEventArgs)

        Dim num As NumericUpDown = TryCast(sender, NumericUpDown)
        If num Is Nothing Then Exit Sub

        If Not num.Focused Then
            num.Focus()
        End If

        num.Select(0, num.Text.Length)

    End Sub
    '=========================================================
    ' SELEZIONE AUTOMATICA TESTO (TAB veloce)
    ' Funziona per TextBox, NumericUpDown e ComboBox
    '=========================================================

    Private Sub Campo_Enter_SelectAll(sender As Object, e As EventArgs)

        ' TEXTBOX
        If TypeOf sender Is TextBox Then
            Dim txt As TextBox = DirectCast(sender, TextBox)

            BeginInvoke(Sub()
                            txt.SelectAll()
                        End Sub)
            Exit Sub
        End If

        ' NUMERICUPDOWN
        If TypeOf sender Is NumericUpDown Then
            Dim num As NumericUpDown = DirectCast(sender, NumericUpDown)

            BeginInvoke(Sub()
                            num.Select(0, num.Text.Length)
                        End Sub)
            Exit Sub
        End If

        ' COMBOBOX (se DropDown)
        If TypeOf sender Is ComboBox Then
            Dim cmb As ComboBox = DirectCast(sender, ComboBox)

            If cmb.DropDownStyle <> ComboBoxStyle.DropDownList Then
                BeginInvoke(Sub()
                                cmb.SelectAll()
                            End Sub)
            End If
            Exit Sub
        End If

    End Sub
    '=========================================================
    ' Applica Enter SelectAll a tutti i controlli del form
    '=========================================================
    Private Sub AttivaSelezioneAutomatica(ctrl As Control)

        For Each c As Control In ctrl.Controls

            ' TextBox
            If TypeOf c Is TextBox Then
                AddHandler c.Enter, AddressOf Campo_Enter_SelectAll
            End If

            ' NumericUpDown
            If TypeOf c Is NumericUpDown Then
                AddHandler c.Enter, AddressOf Campo_Enter_SelectAll
            End If

            ' ComboBox
            If TypeOf c Is ComboBox Then
                AddHandler c.Enter, AddressOf Campo_Enter_SelectAll
            End If

            ' Se contiene altri controlli (Panel, TabPage, GroupBox...)
            If c.HasChildren Then
                AttivaSelezioneAutomatica(c)
            End If

        Next

    End Sub
    '=====================================
    ' IMMAGINE PROFILO (ARCHIVI\BMP)
    ' nome file = txtCodiceManuale
    '=====================================
    Private Sub CaricaImmagineProfiloDaCodiceManuale()

        If picProfilo Is Nothing Then Exit Sub
        If txtCodiceManuale Is Nothing Then Exit Sub

        ' Pulisco immagine precedente (evita file lock)
        If picProfilo.Image IsNot Nothing Then
            picProfilo.Image.Dispose()
            picProfilo.Image = Nothing
        End If

        Dim codice As String = txtCodiceManuale.Text.Trim()
        If String.IsNullOrWhiteSpace(codice) Then Exit Sub

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim cartellaBmp As String = Path.Combine(baseArchivi, "BMP")
        If Not Directory.Exists(cartellaBmp) Then Exit Sub

        Dim estensioni() As String = {".bmp", ".png", ".jpg", ".jpeg"}

        For Each ext In estensioni
            Dim f As String = Path.Combine(cartellaBmp, codice & ext)
            If File.Exists(f) Then

                ' Leggo bytes per non bloccare il file
                Dim bytes = File.ReadAllBytes(f)
                Using ms As New MemoryStream(bytes)
                    Using imgTemp As Image = Image.FromStream(ms)
                        picProfilo.Image = New Bitmap(imgTemp) ' clone sicuro
                    End Using
                End Using

                picProfilo.SizeMode = PictureBoxSizeMode.Zoom
                Exit Sub
            End If
        Next

    End Sub

    Private Sub txtCodiceManuale_TextChanged(sender As Object, e As EventArgs) Handles txtCodiceManuale.TextChanged
        If _stoCaricando Then Exit Sub
        CaricaImmagineProfiloDaCodiceManuale()
        CaricaDxfDaCodiceManuale()
    End Sub


    Private Sub txtCerca_TextChanged(sender As Object, e As EventArgs) Handles txtCerca.TextChanged
        FiltraLista()
    End Sub
    Private Sub FiltraLista()

        If _dtProfili Is Nothing Then Exit Sub

        Dim testo As String = txtCerca.Text.Trim().Replace("'", "''")

        If testo = "" Then
            _dtProfili.DefaultView.RowFilter = ""
            Exit Sub
        End If

        ' ✅ filtro su più colonne
        _dtProfili.DefaultView.RowFilter =
        $"codice LIKE '%{testo}%' OR " &
        $"descrizione LIKE '%{testo}%' OR " &
        $"g1_nome LIKE '%{testo}%' OR " &
        $"g2_nome LIKE '%{testo}%' OR " &
        $"g3_nome LIKE '%{testo}%' OR " &
        $"g4_nome LIKE '%{testo}%'"
    End Sub
    Private Sub txtCerca_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCerca.KeyDown
        If e.KeyCode = Keys.Escape Then
            txtCerca.Clear()
        End If
    End Sub
    '=====================================
    ' DXF in PictureBox (ARCHIVI\DXF)
    ' nome file = txtCodiceManuale.dxf
    '=====================================
    '=====================================
    ' CARICA DXF (ARCHIVI\DXF)
    ' nome file = txtCodiceManuale.dxf
    '=====================================
    '=====================================
    ' CARICA DXF (ARCHIVI\DXF)
    ' nome file = txtCodiceManuale.dxf
    '=====================================
    Private Sub CaricaDxfDaCodiceManuale()

        If txtCodiceManuale Is Nothing Then Exit Sub

        Dim codice As String = txtCodiceManuale.Text.Trim()
        If String.IsNullOrWhiteSpace(codice) Then
            _dxfDoc = Nothing
            _dxfRenderEntities = Nothing
            _dxfHasBounds = False
            If picDxf IsNot Nothing Then picDxf.Invalidate()
            Exit Sub
        End If

        Dim baseArchivi As String = AppConfig.LeggiPercorsoArchivi()
        If String.IsNullOrWhiteSpace(baseArchivi) Then Exit Sub

        Dim cartellaDxf As String = Path.Combine(baseArchivi, "DXF")
        If Not Directory.Exists(cartellaDxf) Then Exit Sub

        Dim fileDxf As String = Path.Combine(cartellaDxf, codice & ".dxf")
        If Not File.Exists(fileDxf) Then
            _dxfDoc = Nothing
            _dxfRenderEntities = Nothing
            _dxfHasBounds = False
            If picDxf IsNot Nothing Then picDxf.Invalidate()
            Exit Sub
        End If

        Try
            _dxfDoc = DxfDocument.Load(fileDxf)

            ' 1) Creo lista render “reale” (INSERT esplosi)
            _dxfRenderEntities = EstraiEntitaPerRender(_dxfDoc)

            ' 2) Bounds SOLO su lista render (non su doc.Entities.All)
            _dxfMinX = Double.PositiveInfinity
            _dxfMinY = Double.PositiveInfinity
            _dxfMaxX = Double.NegativeInfinity
            _dxfMaxY = Double.NegativeInfinity

            CalcolaBoundsDaLista(_dxfRenderEntities, _dxfMinX, _dxfMinY, _dxfMaxX, _dxfMaxY)

            _dxfHasBounds =
            (_dxfRenderEntities IsNot Nothing AndAlso _dxfRenderEntities.Count > 0 AndAlso
             Not Double.IsInfinity(_dxfMinX) AndAlso Not Double.IsInfinity(_dxfMinY) AndAlso
             _dxfMaxX > _dxfMinX AndAlso _dxfMaxY > _dxfMinY)

            ' 3) Ridisegno
            If picDxf IsNot Nothing Then picDxf.Invalidate()

            ' Debug utile (puoi toglierlo dopo)
            'MessageBox.Show($"RenderEntities: {_dxfRenderEntities.Count}  Bounds: {_dxfMinX},{_dxfMinY} -> {_dxfMaxX},{_dxfMaxY}")

        Catch ex As Exception
            _dxfDoc = Nothing
            _dxfRenderEntities = Nothing
            _dxfHasBounds = False
            MessageBox.Show("Errore DXF: " & ex.Message, "DXF", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If picDxf IsNot Nothing Then picDxf.Invalidate()
        End Try

    End Sub

    Private Function EstraiEntitaPerRender(doc As DxfDocument) As List(Of DxfEnt.EntityObject)

        Dim lst As New List(Of DxfEnt.EntityObject)

        If doc Is Nothing Then Return lst

        For Each ent As DxfEnt.EntityObject In doc.Entities.All

            ' Se è un blocco inserito (INSERT), esplodilo in entità reali
            If TypeOf ent Is DxfEnt.Insert Then

                Dim ins As DxfEnt.Insert = DirectCast(ent, DxfEnt.Insert)

                ' Explode() restituisce le entità già trasformate (posizione/rotazione/scala)
                Dim exploded = ins.Explode()

                If exploded IsNot Nothing Then
                    For Each e In exploded
                        lst.Add(e)
                    Next
                End If

            Else
                lst.Add(ent)
            End If

        Next

        Return lst
    End Function


    Private Sub CalcolaBoundsDaLista(ents As List(Of DxfEnt.EntityObject),
                                ByRef minX As Double, ByRef minY As Double,
                                ByRef maxX As Double, ByRef maxY As Double)

        If ents Is Nothing Then Exit Sub

        For Each ent As DxfEnt.EntityObject In ents

            If TypeOf ent Is DxfEnt.Line Then
                Dim ln = DirectCast(ent, DxfEnt.Line)
                UpdateBounds(ln.StartPoint.X, ln.StartPoint.Y, minX, minY, maxX, maxY)
                UpdateBounds(ln.EndPoint.X, ln.EndPoint.Y, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Circle Then
                Dim c = DirectCast(ent, DxfEnt.Circle)
                UpdateBounds(c.Center.X - c.Radius, c.Center.Y - c.Radius, minX, minY, maxX, maxY)
                UpdateBounds(c.Center.X + c.Radius, c.Center.Y + c.Radius, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Arc Then
                Dim a = DirectCast(ent, DxfEnt.Arc)
                UpdateBounds(a.Center.X - a.Radius, a.Center.Y - a.Radius, minX, minY, maxX, maxY)
                UpdateBounds(a.Center.X + a.Radius, a.Center.Y + a.Radius, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Polyline2D Then
                Dim pl = DirectCast(ent, DxfEnt.Polyline2D)
                For Each v As DxfEnt.Polyline2DVertex In pl.Vertexes
                    UpdateBounds(v.Position.X, v.Position.Y, minX, minY, maxX, maxY)
                Next

            ElseIf ent.GetType().Name = "LwPolyline" Then
                BoundsLwPolyline_Dynamic(ent, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Text Then
                Dim tx = DirectCast(ent, DxfEnt.Text)
                UpdateBounds(tx.Position.X, tx.Position.Y, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.MText Then
                Dim mt = DirectCast(ent, DxfEnt.MText)
                UpdateBounds(mt.Position.X, mt.Position.Y, minX, minY, maxX, maxY)

            End If

        Next
    End Sub
    '=========================================================
    ' Bounds per LwPolyline usando reflection (Option Strict ON friendly)
    '=========================================================
    Private Sub BoundsLwPolyline_Dynamic(ent As DxfEnt.EntityObject,
                                    ByRef minX As Double, ByRef minY As Double,
                                    ByRef maxX As Double, ByRef maxY As Double)

        Dim t As Type = ent.GetType()

        Dim propV = t.GetProperty("Vertexes")
        If propV Is Nothing Then Exit Sub

        Dim vertsObj As Object = propV.GetValue(ent, Nothing)
        Dim verts As IEnumerable = TryCast(vertsObj, IEnumerable)
        If verts Is Nothing Then Exit Sub

        For Each vObj As Object In verts
            If vObj Is Nothing Then Continue For

            Dim tv As Type = vObj.GetType()
            Dim propPos = tv.GetProperty("Position")
            If propPos Is Nothing Then Continue For

            Dim posObj As Object = propPos.GetValue(vObj, Nothing)
            If posObj Is Nothing Then Continue For

            Dim tp As Type = posObj.GetType()
            Dim propX = tp.GetProperty("X")
            Dim propY = tp.GetProperty("Y")
            If propX Is Nothing OrElse propY Is Nothing Then Continue For

            Dim x As Double = CDbl(propX.GetValue(posObj, Nothing))
            Dim y As Double = CDbl(propY.GetValue(posObj, Nothing))

            UpdateBounds(x, y, minX, minY, maxX, maxY)
        Next

    End Sub

    Private Sub CalcolaBounds(doc As DxfDocument,
                          ByRef minX As Double, ByRef minY As Double,
                          ByRef maxX As Double, ByRef maxY As Double)

        For Each ent As DxfEnt.EntityObject In doc.Entities.All

            If TypeOf ent Is DxfEnt.Line Then
                Dim ln As DxfEnt.Line = DirectCast(ent, DxfEnt.Line)
                UpdateBounds(ln.StartPoint.X, ln.StartPoint.Y, minX, minY, maxX, maxY)
                UpdateBounds(ln.EndPoint.X, ln.EndPoint.Y, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Circle Then
                Dim c As DxfEnt.Circle = DirectCast(ent, DxfEnt.Circle)
                UpdateBounds(c.Center.X - c.Radius, c.Center.Y - c.Radius, minX, minY, maxX, maxY)
                UpdateBounds(c.Center.X + c.Radius, c.Center.Y + c.Radius, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Arc Then
                Dim a As DxfEnt.Arc = DirectCast(ent, DxfEnt.Arc)
                UpdateBounds(a.Center.X - a.Radius, a.Center.Y - a.Radius, minX, minY, maxX, maxY)
                UpdateBounds(a.Center.X + a.Radius, a.Center.Y + a.Radius, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.Polyline2D Then
                Dim pl As DxfEnt.Polyline2D = DirectCast(ent, DxfEnt.Polyline2D)
                For Each v As DxfEnt.Polyline2DVertex In pl.Vertexes
                    UpdateBounds(v.Position.X, v.Position.Y, minX, minY, maxX, maxY)
                Next



            ElseIf TypeOf ent Is DxfEnt.Text Then
                Dim tx As DxfEnt.Text = DirectCast(ent, DxfEnt.Text)
                UpdateBounds(tx.Position.X, tx.Position.Y, minX, minY, maxX, maxY)

            ElseIf TypeOf ent Is DxfEnt.MText Then
                Dim mt As DxfEnt.MText = DirectCast(ent, DxfEnt.MText)
                UpdateBounds(mt.Position.X, mt.Position.Y, minX, minY, maxX, maxY)

            End If

        Next

    End Sub





    Private Sub UpdateBounds(x As Double, y As Double, ByRef minX As Double, ByRef minY As Double, ByRef maxX As Double, ByRef maxY As Double)
        If x < minX Then minX = x
        If y < minY Then minY = y
        If x > maxX Then maxX = x
        If y > maxY Then maxY = y
    End Sub

    Private Function Wx(x As Double, scale As Double, ox As Double) As Single
        Return CSng(x * scale + ox)
    End Function

    Private Function Wy(y As Double, scale As Double, oy As Double) As Single
        ' invert Y
        Return CSng(oy - (y * scale))
    End Function

    Private Sub DrawLine(g As Graphics, p As Pen, ln As DxfEnt.Line, scale As Double, ox As Double, oy As Double)
        Dim x1 = Wx(ln.StartPoint.X, scale, ox)
        Dim y1 = Wy(ln.StartPoint.Y, scale, oy)
        Dim x2 = Wx(ln.EndPoint.X, scale, ox)
        Dim y2 = Wy(ln.EndPoint.Y, scale, oy)
        g.DrawLine(p, x1, y1, x2, y2)
    End Sub


    Private Sub DrawCircle(g As Graphics, p As Pen, c As DxfEnt.Circle, scale As Double, ox As Double, oy As Double)
        Dim cx = Wx(c.Center.X, scale, ox)
        Dim cy = Wy(c.Center.Y, scale, oy)
        Dim r As Single = CSng(c.Radius * scale)
        g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2)
    End Sub

    Private Sub DrawArc(g As Graphics, p As Pen, a As DxfEnt.Arc, scale As Double, ox As Double, oy As Double)
        Dim cx = Wx(a.Center.X, scale, ox)
        Dim cy = Wy(a.Center.Y, scale, oy)
        Dim r As Single = CSng(a.Radius * scale)

        Dim startAngle As Single = CSng(-a.StartAngle)
        Dim sweep As Single = CSng(-(a.EndAngle - a.StartAngle))
        If sweep = 0 Then sweep = -360

        g.DrawArc(p, cx - r, cy - r, r * 2, r * 2, startAngle, sweep)
    End Sub






    Private Sub DrawText(g As Graphics, tx As DxfEnt.Text, scale As Double, ox As Double, oy As Double)
        Dim x = Wx(tx.Position.X, scale, ox)
        Dim y = Wy(tx.Position.Y, scale, oy)
        Using f As New Font("Arial", 8.0F)
            g.DrawString(tx.Value, f, Brushes.Black, x, y)
        End Using
    End Sub

    Private Sub DrawMText(g As Graphics, mt As DxfEnt.MText, scale As Double, ox As Double, oy As Double)
        Dim x = Wx(mt.Position.X, scale, ox)
        Dim y = Wy(mt.Position.Y, scale, oy)
        Using f As New Font("Arial", 8.0F)
            g.DrawString(mt.Value, f, Brushes.Black, x, y)
        End Using
    End Sub

    Private Sub picDxf_Paint(sender As Object, e As PaintEventArgs) Handles picDxf.Paint
        DisegnaDxfSuGraphics(e.Graphics, picDxf.ClientRectangle)
    End Sub
    Private Sub DisegnaDxfSuGraphics(g As Graphics, rect As Rectangle)

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)

        ' Se non ho entità pronte o bounds validi, esco
        If _dxfRenderEntities Is Nothing OrElse _dxfRenderEntities.Count = 0 Then Exit Sub
        If Not _dxfHasBounds Then Exit Sub

        Dim w As Integer = Math.Max(10, rect.Width)
        Dim h As Integer = Math.Max(10, rect.Height)

        ' Dimensioni mondo
        Dim worldW As Double = _dxfMaxX - _dxfMinX
        Dim worldH As Double = _dxfMaxY - _dxfMinY
        If worldW <= 0 Then worldW = 1
        If worldH <= 0 Then worldH = 1

        Dim availW As Double = Math.Max(1, w - 2 * _dxfMargin)
        Dim availH As Double = Math.Max(1, h - 2 * _dxfMargin)

        Dim scaleX As Double = availW / worldW
        Dim scaleY As Double = availH / worldH
        Dim scale As Double = Math.Min(scaleX, scaleY)

        ' Evita scale assurde
        If Double.IsInfinity(scale) OrElse Double.IsNaN(scale) OrElse scale <= 0 Then Exit Sub

        ' Spazio effettivamente usato dal disegno
        Dim usedW As Double = worldW * scale
        Dim usedH As Double = worldH * scale

        ' Spazio residuo per centrare dentro i margini
        Dim extraX As Double = (w - 2 * _dxfMargin - usedW) / 2.0
        Dim extraY As Double = (h - 2 * _dxfMargin - usedH) / 2.0

        ' Offset:
        ' X: porto minX a sinistra + centro
        Dim offsetX As Double = _dxfMargin + extraX - (_dxfMinX * scale)

        ' Y: siccome Wy fa oy - (y*scale), devo usare MAXY per stare "in alto"
        Dim offsetY As Double = _dxfMargin + extraY + (_dxfMaxY * scale)

        Using p As New Pen(Color.Black, 1.0F)

            For Each ent As DxfEnt.EntityObject In _dxfRenderEntities

                If TypeOf ent Is DxfEnt.Line Then
                    DrawLine(g, p, DirectCast(ent, DxfEnt.Line), scale, offsetX, offsetY)

                ElseIf TypeOf ent Is DxfEnt.Circle Then
                    DrawCircle(g, p, DirectCast(ent, DxfEnt.Circle), scale, offsetX, offsetY)

                ElseIf TypeOf ent Is DxfEnt.Arc Then
                    DrawArc(g, p, DirectCast(ent, DxfEnt.Arc), scale, offsetX, offsetY)

                ElseIf TypeOf ent Is DxfEnt.Polyline2D Then
                    DrawPolyline2D(g, p, DirectCast(ent, DxfEnt.Polyline2D), scale, offsetX, offsetY)

                ElseIf ent.GetType().Name = "LwPolyline" Then
                    DrawLwPolyline_Dynamic(g, p, ent, scale, offsetX, offsetY)

                ElseIf TypeOf ent Is DxfEnt.Text Then
                    DrawText(g, DirectCast(ent, DxfEnt.Text), scale, offsetX, offsetY)

                ElseIf TypeOf ent Is DxfEnt.MText Then
                    DrawMText(g, DirectCast(ent, DxfEnt.MText), scale, offsetX, offsetY)
                End If

            Next

        End Using

    End Sub




    Private Sub picDxf_Resize(sender As Object, e As EventArgs) Handles picDxf.Resize
        If _stoCaricando Then Exit Sub
        If picDxf Is Nothing Then Exit Sub
        picDxf.Invalidate()
    End Sub



    Private Sub DrawPolyline2D(g As Graphics, p As Pen, pl As DxfEnt.Polyline2D, scale As Double, ox As Double, oy As Double)
        If pl.Vertexes Is Nothing OrElse pl.Vertexes.Count < 2 Then Exit Sub

        Dim pts As New List(Of PointF)
        For Each v As DxfEnt.Polyline2DVertex In pl.Vertexes
            pts.Add(New PointF(Wx(v.Position.X, scale, ox), Wy(v.Position.Y, scale, oy)))
        Next

        g.DrawLines(p, pts.ToArray())

        If pl.IsClosed AndAlso pts.Count > 2 Then
            g.DrawLine(p, pts(pts.Count - 1), pts(0))
        End If
    End Sub

    '=========================================================
    ' LwPolyline (compatibile anche se il tipo NON esiste a compile-time)
    ' Usa reflection: ent.GetType().Name = "LwPolyline"
    '=========================================================
    Private Sub DrawLwPolyline_Dynamic(g As Graphics, p As Pen, ent As DxfEnt.EntityObject,
                                  scale As Double, ox As Double, oy As Double)

        Dim t As Type = ent.GetType()

        ' Vertexes
        Dim propV As Reflection.PropertyInfo = t.GetProperty("Vertexes")
        If propV Is Nothing Then Exit Sub

        Dim vertsObj As Object = propV.GetValue(ent, Nothing)
        Dim verts As IEnumerable = TryCast(vertsObj, IEnumerable)
        If verts Is Nothing Then Exit Sub

        Dim pts As New List(Of PointF)

        For Each vObj As Object In verts
            If vObj Is Nothing Then Continue For

            Dim tv As Type = vObj.GetType()
            Dim propPos = tv.GetProperty("Position")
            If propPos Is Nothing Then Continue For

            Dim posObj As Object = propPos.GetValue(vObj, Nothing)
            If posObj Is Nothing Then Continue For

            Dim tp As Type = posObj.GetType()
            Dim propX = tp.GetProperty("X")
            Dim propY = tp.GetProperty("Y")
            If propX Is Nothing OrElse propY Is Nothing Then Continue For

            Dim x As Double = CDbl(propX.GetValue(posObj, Nothing))
            Dim y As Double = CDbl(propY.GetValue(posObj, Nothing))

            pts.Add(New PointF(Wx(x, scale, ox), Wy(y, scale, oy)))
        Next

        If pts.Count < 2 Then Exit Sub

        g.DrawLines(p, pts.ToArray())

        ' IsClosed (se esiste)
        Dim propClosed = t.GetProperty("IsClosed")
        If propClosed IsNot Nothing Then
            Dim isClosed As Boolean = CBool(propClosed.GetValue(ent, Nothing))
            If isClosed AndAlso pts.Count > 2 Then
                g.DrawLine(p, pts(pts.Count - 1), pts(0))
            End If
        End If

    End Sub

    '=========================================================
    ' DXF - Setup PictureBox (AutoZoom tramite Paint)
    '=========================================================
    Private Sub ImpostaPicDxf()

        If picDxf Is Nothing Then Exit Sub

        picDxf.BackColor = Color.White

        ' IMPORTANTISSIMO:
        ' Con disegno in Paint NON devi usare Zoom/Stretch.
        picDxf.SizeMode = PictureBoxSizeMode.Normal

        ' Ridisegna quando cambia dimensione
        RemoveHandler picDxf.Resize, AddressOf picDxf_Resize
        AddHandler picDxf.Resize, AddressOf picDxf_Resize

        ' Ridisegna quando deve pitturare
        RemoveHandler picDxf.Paint, AddressOf picDxf_Paint
        AddHandler picDxf.Paint, AddressOf picDxf_Paint

    End Sub

    '=========================================================
    ' STEP 1 - Tabella COMPOSIZIONE (ProfiliTecnici)
    '=========================================================
    '=========================================================
    ' STEP 1 - Tabella COMPOSIZIONE (ProfiliTecnici)
    '=========================================================
    Private Sub AssicuraTabellaComposizione(cn As SQLiteConnection)

        ' Crea la tabella con tutte le colonne che useremo davvero in STEP 5
        Dim sql As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_Composizione (
    id INTEGER PRIMARY KEY AUTOINCREMENT,

    profilo_tecnico_id INTEGER NOT NULL,      -- FK verso ProfiliTecnici.id
    ordine INTEGER NOT NULL DEFAULT 1,        -- per ordinare le righe

    origine TEXT NOT NULL,                    -- 'PROFILI_BASE' oppure 'MATERIAPRIMA'
    origine_id INTEGER NOT NULL,              -- id dell'articolo nella tabella origine

    codice TEXT,                              -- codice articolo (snapshot comodo)
    descrizione TEXT,                         -- descrizione articolo (snapshot comodo)
    quantita REAL NOT NULL DEFAULT 1,
    unita TEXT,                               -- UM

    is_lavorato INTEGER NOT NULL DEFAULT 0,   -- 0 = consumo, 1 = lavorato
    note TEXT,

    FOREIGN KEY (profilo_tecnico_id) REFERENCES ProfiliTecnici(id) ON DELETE CASCADE
);"

        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' Se la tabella esisteva già, assicuro le colonne nuove (ordine/codice) senza rompere nulla
        If Not ColonnaEsiste(cn, "ProfiliTecnici_Composizione", "ordine") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Composizione ADD COLUMN ordine INTEGER NOT NULL DEFAULT 1;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        If Not ColonnaEsiste(cn, "ProfiliTecnici_Composizione", "codice") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliTecnici_Composizione ADD COLUMN codice TEXT;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

    End Sub




    '=========================================================
    ' STEP 5 - Calcola ordine progressivo per la composizione
    '=========================================================
    Private Function GetNextOrdineComposizione(profiloId As Integer) As Integer

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
    "SELECT IFNULL(MAX(ordine),0)
 FROM ProfiliTecnici_Composizione
 WHERE profilo_tecnico_id = @id;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", profiloId)
                Dim maxOrd As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return maxOrd + 1
            End Using
        End Using

    End Function

    Private Sub ApriRicercaProfiloBase()

        Dim cfg As New RicercaConfig With {
        .Titolo = "Ricerca Profili Base",
        .SqlBase =
            "SELECT id, " &
            "IFNULL(codice_commerciale,'') AS codice_commerciale, " &
            "IFNULL(descrizione,'') AS descrizione " &
            "FROM ProfiliBase " &
            "WHERE is_active=1",
        .CampoId = "id",
        .CampiRicerca = New List(Of String) From {
            "codice_commerciale",
            "descrizione"
        },
        .CampiVisibili = New Dictionary(Of String, String) From {
            {"codice_commerciale", "Codice Commerciale"},
            {"descrizione", "Descrizione"}
        },
        .OrderBy = "codice_commerciale"
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg

            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then

                ' ✅ ID selezionato
                _idProfiloBaseSel = f.SelectedId

                ' ✅ testo da mostrare nella textbox
                Dim testo As String = LeggiTestoProfiloBase(_idProfiloBaseSel)

                ' ✅ scrivo testo + salvo ID nel Tag
                txtProfiloBaseSel.Text = testo
                txtProfiloBaseSel.Tag = _idProfiloBaseSel

            End If
        End Using

    End Sub


    Private Function LeggiTestoProfiloBase(id As Integer) As String
        If id <= 0 Then Return ""

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
            "SELECT IFNULL(codice_commerciale,'') AS codice_commerciale, " &
            "IFNULL(descrizione,'') AS descrizione " &
            "FROM ProfiliBase WHERE id=@id;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", id)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        Dim cod As String = rd("codice_commerciale").ToString()
                        Dim des As String = rd("descrizione").ToString()

                        If cod = "" AndAlso des = "" Then Return ""
                        If cod = "" Then Return des
                        If des = "" Then Return cod
                        Return cod & " - " & des
                    End If
                End Using
            End Using
        End Using

        Return ""
    End Function
    Private Sub picRicercaProfiloBase_Click(sender As Object, e As EventArgs) _
    Handles picRicercaProfiloBase.Click

        ApriRicercaProfiloBase()

    End Sub

    Private Sub AssicuraTabellaProfiliTecnici_ComposizioneTaglioSetup(cn As SQLiteConnection)

        If cn Is Nothing Then Exit Sub
        If cn.State <> ConnectionState.Open Then cn.Open()

        Dim sqlCreate As String =
$"CREATE TABLE IF NOT EXISTS {TBL_SETUP} (
    id        INTEGER PRIMARY KEY AUTOINCREMENT,
    taglio_id INTEGER NOT NULL,
    chiave    TEXT NOT NULL,
    valore    TEXT,
    UNIQUE(taglio_id, chiave)
);"

        Using cmd As New SQLiteCommand(sqlCreate, cn)
            cmd.ExecuteNonQuery()
        End Using

    End Sub













    Private Sub AssicuraTabellaTaglioSetup(cn As SQLiteConnection)

        If cn Is Nothing Then Exit Sub
        If cn.State <> ConnectionState.Open Then cn.Open()

        ' 1) Crea tabella se non esiste (nomi colonne SENZA spazi)
        Dim sqlCreate As String =
"CREATE TABLE IF NOT EXISTS ProfiliBase_TaglioSetup (
    profilo_base_id            INTEGER PRIMARY KEY,
    riparto_taglio_id          INTEGER,
    troncatrice_id             INTEGER,
    troncatrice_secondaria_id  INTEGER,
    codice_driver              TEXT,
    taglio_minore_di_mm        REAL,
    regola_taglio_minore_di    TEXT,
    vista_taglio               TEXT,
    vista_orizzontale          TEXT,
    pezzi_uguali               INTEGER DEFAULT 0,
    sfrido_perc                REAL,
    altezza_x_piu_pezzi        REAL,
    lunghezza_barra            REAL,
    taglio_intestatura         REAL,
    minimo_riutilizzo          REAL,
    massimo_rottamare          REAL,
    perdita_x_taglio           REAL,
    massimo_taglio_assieme     INTEGER,
    regola_oriz_45             INTEGER DEFAULT 0,
    regola_oriz_90             INTEGER DEFAULT 0,
    regola_vert_45             INTEGER DEFAULT 0,
    regola_vert_90             INTEGER DEFAULT 0,
    regola_figlio_oriz         TEXT,
    regola_figlio_vert         TEXT
);"

        Using cmd As New SQLiteCommand(sqlCreate, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 2) Migrazioni: aggiungi colonne mancanti
        '    (se la tabella è vecchia e mancano colonne, le creiamo)
        If Not ColonnaEsiste(cn, "ProfiliBase_TaglioSetup", "troncatrice_secondaria_id") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliBase_TaglioSetup ADD COLUMN troncatrice_secondaria_id INTEGER;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        If Not ColonnaEsiste(cn, "ProfiliBase_TaglioSetup", "taglio_minore_di_mm") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliBase_TaglioSetup ADD COLUMN taglio_minore_di_mm REAL;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        If Not ColonnaEsiste(cn, "ProfiliBase_TaglioSetup", "regola_taglio_minore_di") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliBase_TaglioSetup ADD COLUMN regola_taglio_minore_di TEXT;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' 3) FIX: se esiste una colonna vecchia con SPAZIO: "pezzi uguali"
        '    la rinominiamo in pezzi_uguali
        '    (Questo evita l'errore near 'uguali')
        If ColonnaEsiste(cn, "ProfiliBase_TaglioSetup", "pezzi uguali") AndAlso Not ColonnaEsiste(cn, "ProfiliBase_TaglioSetup", "pezzi_uguali") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliBase_TaglioSetup RENAME COLUMN ""pezzi uguali"" TO pezzi_uguali;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' 4) Se ancora non esiste pezzi_uguali, la aggiungo
        If Not ColonnaEsiste(cn, "ProfiliBase_TaglioSetup", "pezzi_uguali") Then
            Using cmd As New SQLiteCommand("ALTER TABLE ProfiliBase_TaglioSetup ADD COLUMN pezzi_uguali INTEGER DEFAULT 0;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

    End Sub










    Private Function ColonnaEsiste(rd As SQLiteDataReader, nomeColonna As String) As Boolean
        For i As Integer = 0 To rd.FieldCount - 1
            If String.Equals(rd.GetName(i), nomeColonna, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub SelezionaVoceComboPerId(cmb As ComboBox, id As Integer)
        If cmb Is Nothing Then Exit Sub

        If id <= 0 Then
            cmb.SelectedIndex = -1
            Exit Sub
        End If

        For i As Integer = 0 To cmb.Items.Count - 1
            Dim v = TryCast(cmb.Items(i), VoceCombo)
            If v IsNot Nothing AndAlso v.Id = id Then
                cmb.SelectedIndex = i
                Exit Sub
            End If
        Next

        cmb.SelectedIndex = -1
    End Sub

    '========================================================
    ' Legge l'ID dalla riga selezionata di dtLista (ROBUSTO)
    ' Prova: "ID", "id", "profilo_tecnico_id"
    '========================================================
    Private Function GetIdProfiloTecnicoDaDtLista(r As DataGridViewRow) As Integer
        If r Is Nothing OrElse dtLista Is Nothing Then Return 0

        Dim id As Integer = 0

        ' 1) Provo "ID"
        If dtLista.Columns.Contains("ID") AndAlso r.Cells("ID").Value IsNot Nothing Then
            Integer.TryParse(r.Cells("ID").Value.ToString(), id)
            If id > 0 Then Return id
        End If

        ' 2) Provo "id"
        If dtLista.Columns.Contains("id") AndAlso r.Cells("id").Value IsNot Nothing Then
            Integer.TryParse(r.Cells("id").Value.ToString(), id)
            If id > 0 Then Return id
        End If

        ' 3) Provo "profilo_tecnico_id" (se esiste)
        If dtLista.Columns.Contains("profilo_tecnico_id") AndAlso r.Cells("profilo_tecnico_id").Value IsNot Nothing Then
            Integer.TryParse(r.Cells("profilo_tecnico_id").Value.ToString(), id)
            If id > 0 Then Return id
        End If

        Return 0
    End Function


    '========================================================
    ' Quando cambio selezione in dtLista -> carico composizione taglio
    '========================================================
    Private Sub dtLista_SelectionChanged(sender As Object, e As EventArgs) Handles dtLista.SelectionChanged

        ' Evita rientri durante i caricamenti
        If _stoCaricando Then Exit Sub
        If dtLista Is Nothing OrElse dtLista.CurrentRow Is Nothing Then Exit Sub

        '=========================================
        ' 1) Leggo ID dalla riga selezionata
        '=========================================
        Dim idSelezionato As Integer = 0

        ' Provo prima "ID"
        If dtLista.Columns.Contains("ID") Then
            Dim v = dtLista.CurrentRow.Cells("ID").Value
            If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                Integer.TryParse(v.ToString(), idSelezionato)
            End If
        End If

        ' Se non trovato, provo "id"
        If idSelezionato <= 0 AndAlso dtLista.Columns.Contains("id") Then
            Dim v = dtLista.CurrentRow.Cells("id").Value
            If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                Integer.TryParse(v.ToString(), idSelezionato)
            End If
        End If

        ' Se ancora non valido, esco silenzioso
        If idSelezionato <= 0 Then Exit Sub

        '=========================================
        ' 2) (Opzionale) Debug su Output Window (NO popup)
        '=========================================
#If DEBUG Then
        Debug.WriteLine($"dtLista_SelectionChanged -> ID letto = {idSelezionato}")
#End If

        '=========================================
        ' 3) Carico la composizione taglio (e il resto)
        '=========================================
        Try
            _stoCaricando = True

            _profiloId = idSelezionato

            ' Qui richiami quello che ti serve davvero quando cambi profilo
            CaricaComposizioneMP(_profiloId)
            CaricaComposizioneLav(_profiloId)
            CaricaComponentiTaglio(_profiloId)

            ' Se vuoi anche riallineare tabs/setup:
            SincronizzaTabsConGriglia()

            ' Se vuoi selezionare prima riga e caricare setup tab:
            If dtComponentiTaglio IsNot Nothing AndAlso dtComponentiTaglio.Rows.Count > 0 Then
                SelezionaPrimaRigaComponentiTaglio()
            End If

        Catch ex As Exception
            MessageBox.Show("Errore in dtLista_SelectionChanged: " & ex.Message,
                        "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _stoCaricando = False
        End Try

    End Sub




    Private Function GetIdProfiloBaseDaDtLista(r As DataGridViewRow) As Integer
        If r Is Nothing Then Return 0

        Dim id As Integer = 0

        ' >>> CAMBIA QUI il nome della colonna ID di dtLista <<<
        Dim nomeColId As String = "ID"

        If dtLista.Columns.Contains(nomeColId) AndAlso r.Cells(nomeColId).Value IsNot Nothing Then
            Integer.TryParse(r.Cells(nomeColId).Value.ToString(), id)
        End If

        Return id
    End Function








    Private Function CutGroupToInt(val As Object) As Integer
        If val Is Nothing OrElse IsDBNull(val) Then Return 0

        Dim s As String = val.ToString().Trim()
        If s = "" Then Return 0

        Dim n As Integer
        If Integer.TryParse(s, n) Then Return n

        ' se arriva "Gruppo 01" ecc
        If s.ToLower().StartsWith("gruppo") Then
            s = s.ToLower().Replace("gruppo", "").Trim()
            Integer.TryParse(s, n)
            Return n
        End If

        Return 0
    End Function







    Private Function ParseCutGroupToIntOrNull(input As String) As Object
        If String.IsNullOrWhiteSpace(input) Then Return DBNull.Value

        Dim s As String = input.Trim().ToLower()

        ' Esempi: "Gruppo 01" -> prende "01"
        ' Togli testo non numerico e tieni solo cifre e spazi
        ' Strategia semplice: estrai tutte le cifre
        Dim digits As New System.Text.StringBuilder()
        For Each ch As Char In s
            If Char.IsDigit(ch) Then digits.Append(ch)
        Next

        If digits.Length = 0 Then Return DBNull.Value

        Dim n As Integer = 0
        If Integer.TryParse(digits.ToString(), n) Then
            If n <= 0 Then Return DBNull.Value
            Return n
        End If

        Return DBNull.Value
    End Function



    Private Sub Button1_Click(sender As Object, e As EventArgs)


    End Sub





    '========================================================
    ' STEP 1 - Assicura tabella MateriaPrima_Composizione
    ' (solo per composizione, struttura MINIMA)
    '========================================================
    Private Sub AssicuraTabellaMateriaPrima_Composizione(cn As SQLiteConnection)

        Dim sql As String =
    "CREATE TABLE IF NOT EXISTS MateriaPrima_Composizione (
    id INTEGER PRIMARY KEY AUTOINCREMENT,

    profilo_tecnico_id INTEGER NOT NULL,   -- a quale profilo tecnico appartiene
    materia_prima_id INTEGER NOT NULL,     -- riferimento MateriaPrima.id

    codice TEXT NOT NULL,                  -- copia da MateriaPrima
    descrizione TEXT,                      -- copia da MateriaPrima

    quantita REAL NOT NULL DEFAULT 1,
    unita TEXT,

    note TEXT,
    ordine INTEGER NOT NULL DEFAULT 1,

    FOREIGN KEY(profilo_tecnico_id) REFERENCES ProfiliTecnici(id) ON DELETE CASCADE,
    FOREIGN KEY(materia_prima_id) REFERENCES MateriaPrima(id)
);"

        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' indice utile per caricare velocemente la composizione
        Using cmd As New SQLiteCommand(
            "CREATE INDEX IF NOT EXISTS idx_mp_comp_profilo ON MateriaPrima_Composizione(profilo_tecnico_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Private Sub btnCercaMP_Click(sender As Object, e As EventArgs) Handles btnCercaMP.Click
        ApriRicercaMateriaPrima()
    End Sub
    Private Sub ApriRicercaMateriaPrima()

        Dim cfg As New RicercaConfig With {
        .Titolo = "Ricerca Materia Prima",
        .SqlBase =
            "SELECT id, " &
            "IFNULL(codice,'') AS codice, " &
            "IFNULL(descrizione,'') AS descrizione, " &
            "IFNULL(um,'') AS um " &
            "FROM MateriaPrima " &
            "WHERE is_active=1",
        .CampoId = "id",
        .CampiRicerca = New List(Of String) From {
            "codice",
            "descrizione"
        },
        .CampiVisibili = New Dictionary(Of String, String) From {
            {"codice", "Codice"},
            {"descrizione", "Descrizione"},
            {"um", "UM"}
        },
        .OrderBy = "codice"
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg

            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then

                ' salvo ID MP scelta
                _idMpSel = f.SelectedId

                ' mostro testo nel txtMPadd
                txtMPadd.Text = LeggiTestoMateriaPrima(_idMpSel)

            End If
        End Using

    End Sub
    Private Function LeggiTestoMateriaPrima(id As Integer) As String
        If id <= 0 Then Return ""

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
            "SELECT IFNULL(codice,'') AS codice, " &
            "IFNULL(descrizione,'') AS descrizione, " &
            "IFNULL(um,'') AS um " &
            "FROM MateriaPrima WHERE id=@id;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", id)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        Dim cod As String = rd("codice").ToString().Trim()
                        Dim des As String = rd("descrizione").ToString().Trim()
                        Dim um As String = rd("um").ToString().Trim()

                        Dim base As String = ""
                        If cod <> "" AndAlso des <> "" Then
                            base = cod & " - " & des
                        Else
                            base = (cod & " " & des).Trim()
                        End If

                        If um <> "" Then base &= " (" & um & ")"
                        Return base.Trim()
                    End If
                End Using
            End Using
        End Using

        Return ""
    End Function
    '=========================================================
    ' STEP 3 - Inizializza dtComposizioneMP (griglia Materia Prima)
    '=========================================================
    Private Sub InizializzaDtComposizioneMP()
        ' Questa Sub prepara la griglia che contiene le righe di Materia Prima
        ' (ordine, codice, descrizione, quantità modificabile, regole, elimina)

        If dtComposizioneMP Is Nothing Then Exit Sub

        With dtComposizioneMP
            .DataSource = Nothing
            .AutoGenerateColumns = False
            .Columns.Clear()

            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False

            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .ReadOnly = False
        End With

        '------------------------------------------------------------
        ' 0) ID MP (nascosto) - serve per salvare / modificare / regole
        '------------------------------------------------------------
        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colMpId",
        .HeaderText = "MpId",
        .Visible = False,
        .ReadOnly = True
    })
        '------------------------------------------------------------
        ' EXTRA) RegoleIds (nascosto) - salva tipo "1;5;9"
        '------------------------------------------------------------
        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
    .Name = "colRegoleIds",
    .HeaderText = "RegoleIds",
    .Visible = False,
    .ReadOnly = True
})

        '------------------------------------------------------------
        ' 1) Ordine (solo visuale) - non modificabile
        '------------------------------------------------------------
        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colOrdine",
        .HeaderText = "#",
        .Width = 40,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 2) Codice MP - non modificabile
        '------------------------------------------------------------
        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colCodice",
        .HeaderText = "Cod. Materia Prima",
        .Width = 140,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 3) Descrizione - non modificabile
        '------------------------------------------------------------
        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colDescrizione",
        .HeaderText = "Descrizione",
        .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 4) Quantità base - MODIFICABILE
        '------------------------------------------------------------
        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colQuantita",
        .HeaderText = "Qtà Base",
        .Width = 80,
        .ReadOnly = False
    })

        '------------------------------------------------------------
        ' 5) Bottone Regole (come "0 regole", "3 regole")
        '------------------------------------------------------------
        Dim colRegole As New DataGridViewButtonColumn With {
        .Name = "colRegole",
        .HeaderText = "Regole",
        .Width = 90,
        .Text = "0 regole",
        .UseColumnTextForButtonValue = False
    }
        dtComposizioneMP.Columns.Add(colRegole)

        '========================================================
        ' STEP 5.1 - Configurazione colonna Quantità (Qtà Base)
        '========================================================
        If dtComposizioneMP.Columns.Contains("colQuantita") Then
            With dtComposizioneMP.Columns("colQuantita")
                .ReadOnly = False
                .ValueType = GetType(Decimal)
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End With
        End If


        '------------------------------------------------------------
        ' 6) Bottone Elimina riga
        '------------------------------------------------------------
        Dim colElimina As New DataGridViewButtonColumn With {
        .Name = "colElimina",
        .HeaderText = "",
        .Width = 40,
        .Text = "🗑",
        .UseColumnTextForButtonValue = True
    }
        dtComposizioneMP.Columns.Add(colElimina)

        ' Impedisce ordinamenti (ti cambiano l'ordine righe)
        For Each c As DataGridViewColumn In dtComposizioneMP.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub btnAddMP_Click(sender As Object, e As EventArgs) Handles btnAddMP.Click

        ' 1) Controllo MP selezionata
        If _idMpSel <= 0 Then
            MessageBox.Show("Seleziona prima una materia prima.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' 2) Recupero dati MP dal DB
        Dim codice As String = ""
        Dim descr As String = ""

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
        "SELECT codice, descrizione
         FROM MateriaPrima
         WHERE id=@id AND is_active=1;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", _idMpSel)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        codice = rd("codice").ToString().Trim()
                        descr = rd("descrizione").ToString().Trim()
                    Else
                        MessageBox.Show("Materia prima non trovata.", "Errore",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                End Using
            End Using
        End Using

        ' 3) Ordine progressivo
        Dim ordine As Integer = dtComposizioneMP.Rows.Count + 1

        ' 4) Aggiunge riga in griglia
        Dim idx As Integer = dtComposizioneMP.Rows.Add()
        With dtComposizioneMP.Rows(idx)
            .Cells("colMpId").Value = _idMpSel
            .Cells("colOrdine").Value = ordine
            .Cells("colCodice").Value = codice
            .Cells("colDescrizione").Value = descr
            .Cells("colQuantita").Value = 1D
            .Cells("colRegole").Value = "0 regole"
            .Cells("colRegoleIds").Value = ""   ' nessuna regola
            .Tag = _idMpSel
        End With

        ' 5) Reset selezione
        _idMpSel = 0
        txtMPadd.Clear()

    End Sub

    Private Sub DebugColonneDtComposizioneMP()
        If dtComposizioneMP Is Nothing Then Exit Sub

        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("COLONNE dtComposizioneMP:")

        For Each c As DataGridViewColumn In dtComposizioneMP.Columns
            sb.AppendLine($"{c.Name}  |  Header={c.HeaderText}")
        Next

        MessageBox.Show(sb.ToString(), "Debug colonne", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    '========================================================
    ' STEP 5.2 - Validazione Qtà Base (colQuantita)
    '========================================================
    Private Sub dtComposizioneMP_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) _
    Handles dtComposizioneMP.CellValidating

        If e.RowIndex < 0 Then Exit Sub
        If dtComposizioneMP.Columns(e.ColumnIndex).Name <> "colQuantita" Then Exit Sub

        Dim s As String = e.FormattedValue.ToString().Trim()

        ' Vuoto -> errore
        If s = "" Then
            dtComposizioneMP.Rows(e.RowIndex).Cells("colQuantita").Value = 1D
            Exit Sub
        End If

        ' Prova parse decimal (supporta virgola o punto)
        Dim n As Decimal
        If Not Decimal.TryParse(s, Globalization.NumberStyles.Any, Globalization.CultureInfo.CurrentCulture, n) Then
            dtComposizioneMP.Rows(e.RowIndex).Cells("colQuantita").Value = 1D
            Exit Sub
        End If

        ' <=0 -> reset a 1
        If n <= 0D Then
            dtComposizioneMP.Rows(e.RowIndex).Cells("colQuantita").Value = 1D
            Exit Sub
        End If

    End Sub



    Private Sub dtComposizioneMP_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) _
Handles dtComposizioneMP.CellContentClick

        If e.RowIndex < 0 Then Exit Sub

        Dim nomeCol As String = dtComposizioneMP.Columns(e.ColumnIndex).Name

        '========================================================
        ' CLICK SU "REGOLE"
        '========================================================
        '========================================================
        ' CLICK SU "REGOLE"
        '========================================================
        If nomeCol = "colRegole" Then

            Dim row = dtComposizioneMP.Rows(e.RowIndex)

            ' 1) Recupero MpId dalla colonna nascosta
            Dim mpId As Integer = 0
            Dim objMp = row.Cells("colMpId").Value
            If objMp IsNot Nothing AndAlso Not IsDBNull(objMp) Then
                Integer.TryParse(objMp.ToString(), mpId)
            End If
            If mpId <= 0 Then
                MessageBox.Show("MpId non valido nella riga selezionata.", "Errore",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' 2) Stringa regole già salvate nella riga (colonna nascosta)
            Dim regoleIdsStr As String = ""
            If dtComposizioneMP.Columns.Contains("colRegoleIds") Then
                Dim obj = row.Cells("colRegoleIds").Value
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    regoleIdsStr = obj.ToString().Trim()
                End If
            End If

            ' 3) Apro form regole
            Using f As New FrmRegoleMateriaPrima()
                f.MpId = mpId
                f.RegoleIdsIniziali = regoleIdsStr

                If f.ShowDialog(Me) = DialogResult.OK Then

                    ' 4) Leggo output e lo salvo nella riga
                    Dim nuoviIds As String = (If(f.RegoleIdsFinali, "")).Trim()

                    ' assicuro che la colonna esista
                    If Not dtComposizioneMP.Columns.Contains("colRegoleIds") Then
                        dtComposizioneMP.Columns.Add(New DataGridViewTextBoxColumn With {
                    .Name = "colRegoleIds",
                    .HeaderText = "RegoleIds",
                    .Visible = False,
                    .ReadOnly = True
                })
                    End If

                    row.Cells("colRegoleIds").Value = nuoviIds

                    ' 5) Aggiorno testo bottone "N regole"
                    Dim n As Integer = ContaIdDaStringa(nuoviIds)
                    row.Cells("colRegole").Value = $"{n} regole"
                End If
            End Using

            Exit Sub
        End If


        '========================================================
        ' CLICK SU "ELIMINA"
        '========================================================
        If nomeCol = "colElimina" Then

            Dim ris As DialogResult = MessageBox.Show(
            "Vuoi eliminare questa riga?",
            "Conferma",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

            If ris <> DialogResult.Yes Then Exit Sub

            ' Elimina riga
            dtComposizioneMP.Rows.RemoveAt(e.RowIndex)

            ' Riordina numerazione
            RinumeraOrdineComposizioneMP()

            Exit Sub
        End If

    End Sub


    Private Sub RinumeraOrdineComposizioneMP()
        If dtComposizioneMP Is Nothing Then Exit Sub
        If Not dtComposizioneMP.Columns.Contains("colOrdine") Then Exit Sub

        Dim ordine As Integer = 1
        For Each r As DataGridViewRow In dtComposizioneMP.Rows
            If r Is Nothing OrElse r.IsNewRow Then Continue For
            r.Cells("colOrdine").Value = ordine
            ordine += 1
        Next
    End Sub
    Private Function ContaIdDaStringa(idsStr As String) As Integer
        If String.IsNullOrWhiteSpace(idsStr) Then Return 0

        Dim count As Integer = 0
        For Each p In idsStr.Split(";"c)
            Dim s = p.Trim()
            If s = "" Then Continue For
            Dim n As Integer
            If Integer.TryParse(s, n) AndAlso n > 0 Then count += 1
        Next

        Return count
    End Function
    '========================================================
    ' STEP 1 — Assicura tabella ProfiliTecnici_ComposizioneMP
    ' (salva le righe MP della composizione per ogni profilo)
    '========================================================
    '=========================================================
    ' AssicuraTabellaProfiliTecnici_ComposizioneMP
    ' - Crea la tabella che salva le MP della composizione per ogni profilo
    ' - Crea indici necessari per UPSERT e caricamenti veloci
    '=========================================================
    Private Sub AssicuraTabellaProfiliTecnici_ComposizioneMP(cn As SQLiteConnection)
        If cn Is Nothing Then Exit Sub
        If cn.State <> ConnectionState.Open Then cn.Open()

        ' 1) Tabella principale
        Dim sqlCreate As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_ComposizioneMP (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_id INTEGER NOT NULL,
    mp_id INTEGER NOT NULL,
    ordine INTEGER NOT NULL,
    quantita REAL NOT NULL DEFAULT 1,
    regole_ids TEXT NOT NULL DEFAULT '',
    is_active INTEGER NOT NULL DEFAULT 1
);"

        Using cmd As New SQLiteCommand(sqlCreate, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 2) Indice per velocizzare query per profilo (caricamento / salvataggio)
        Using cmd As New SQLiteCommand(
        "CREATE INDEX IF NOT EXISTS idx_pt_cmpmp_profilo ON ProfiliTecnici_ComposizioneMP(profilo_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 3) UNIQUE: evita duplicati (stesso profilo + stessa materia prima)
        '    Serve perché l'UPSERT funzioni e non ti crei un nuovo ID ogni salvataggio.
        Using cmd As New SQLiteCommand(
        "CREATE UNIQUE INDEX IF NOT EXISTS ux_pt_cmpmp_profilo_mpid ON ProfiliTecnici_ComposizioneMP(profilo_id, mp_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 4) (Opzionale) indice su is_active per caricare solo attivi più veloce
        Using cmd As New SQLiteCommand(
        "CREATE INDEX IF NOT EXISTS idx_pt_cmpmp_active ON ProfiliTecnici_ComposizioneMP(profilo_id, is_active);", cn)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    '========================================================
    ' SALVA dtComposizioneMP -> ProfiliTecnici_ComposizioneMP
    '========================================================
    Private Sub SalvaComposizioneMP(profiloId As Integer)
        If profiloId <= 0 Then
            MessageBox.Show("ProfiloId non valido.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            ' Assicuro tabella/indici (se già esistono non fa danni)
            AssicuraTabellaProfiliTecnici_ComposizioneMP(cn)

            Using tr = cn.BeginTransaction()

                ' 1) Leggo tutte le mp_id presenti in griglia (quelle che DEVONO restare attive)
                Dim mpIdsInGriglia As New List(Of Integer)

                For Each r As DataGridViewRow In dtComposizioneMP.Rows
                    If r Is Nothing OrElse r.IsNewRow Then Continue For
                    Dim mpid As Integer = 0
                    If r.Cells("colMpId").Value IsNot Nothing AndAlso Integer.TryParse(r.Cells("colMpId").Value.ToString(), mpid) Then
                        If mpid > 0 Then mpIdsInGriglia.Add(mpid)
                    End If
                Next

                ' 2) Soft-delete: tutto ciò che è nel DB ma NON è più in griglia -> is_active=0
                If mpIdsInGriglia.Count = 0 Then
                    ' griglia vuota -> disattivo tutto per questo profilo
                    Using cmdOff As New SQLiteCommand(
                    "UPDATE ProfiliTecnici_ComposizioneMP SET is_active=0 WHERE profilo_id=@pid;", cn, tr)
                        cmdOff.Parameters.AddWithValue("@pid", profiloId)
                        cmdOff.ExecuteNonQuery()
                    End Using
                Else
                    ' preparo IN (@m0,@m1,...)
                    Dim inParams As New List(Of String)
                    Using cmdOff As New SQLiteCommand("", cn, tr)
                        cmdOff.Parameters.AddWithValue("@pid", profiloId)

                        For i As Integer = 0 To mpIdsInGriglia.Count - 1
                            Dim pName As String = "@m" & i
                            inParams.Add(pName)
                            cmdOff.Parameters.AddWithValue(pName, mpIdsInGriglia(i))
                        Next

                        cmdOff.CommandText =
                        $"UPDATE ProfiliTecnici_ComposizioneMP
                          SET is_active=0
                          WHERE profilo_id=@pid
                            AND mp_id NOT IN ({String.Join(",", inParams)});"

                        cmdOff.ExecuteNonQuery()
                    End Using
                End If

                ' 3) UPSERT: inserisco/aggiorno le righe presenti in griglia (is_active=1)
                Dim sqlUp As String =
"INSERT INTO ProfiliTecnici_ComposizioneMP
 (profilo_id, mp_id, ordine, quantita, regole_ids, is_active)
 VALUES
 (@pid, @mpid, @ord, @qta, @reg, 1)
 ON CONFLICT(profilo_id, mp_id)
 DO UPDATE SET
   ordine = excluded.ordine,
   quantita = excluded.quantita,
   regole_ids = excluded.regole_ids,
   is_active = 1;"

                Using cmdUp As New SQLiteCommand(sqlUp, cn, tr)

                    For Each r As DataGridViewRow In dtComposizioneMP.Rows
                        If r Is Nothing OrElse r.IsNewRow Then Continue For

                        Dim mpid As Integer = CInt(r.Cells("colMpId").Value)
                        Dim ord As Integer = CInt(r.Cells("colOrdine").Value)

                        Dim qta As Decimal = 1D
                        If r.Cells("colQuantita").Value IsNot Nothing Then
                            Decimal.TryParse(r.Cells("colQuantita").Value.ToString(), qta)
                            If qta <= 0D Then qta = 1D
                        End If

                        Dim reg As String = ""
                        If dtComposizioneMP.Columns.Contains("colRegoleIds") Then
                            If r.Cells("colRegoleIds").Value IsNot Nothing Then
                                reg = r.Cells("colRegoleIds").Value.ToString().Trim()
                            End If
                        End If

                        cmdUp.Parameters.Clear()
                        cmdUp.Parameters.AddWithValue("@pid", profiloId)
                        cmdUp.Parameters.AddWithValue("@mpid", mpid)
                        cmdUp.Parameters.AddWithValue("@ord", ord)
                        cmdUp.Parameters.AddWithValue("@qta", CDbl(qta))
                        cmdUp.Parameters.AddWithValue("@reg", reg)

                        cmdUp.ExecuteNonQuery()
                    Next

                End Using

                tr.Commit()
            End Using
        End Using
    End Sub





    Private Sub btnSalvaMP_Click(sender As Object, e As EventArgs) Handles btnSalvaMP.Click
        SalvaComposizioneMP(_profiloId)
        MessageBox.Show("Composizione salvata correttamente.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    '========================================================
    ' STEP 1 - Carica dal DB la composizione MP del profilo selezionato
    '        -> riempie dtComposizioneMP
    '========================================================
    Private Sub CaricaComposizioneMP(profiloId As Integer)

        ' Questa Sub ricarica la griglia dtComposizioneMP dal DB
        ' usando la tabella ProfiliTecnici_ComposizioneMP

        If dtComposizioneMP Is Nothing Then Exit Sub

        ' Se profilo non valido -> svuota griglia
        If profiloId <= 0 Then
            dtComposizioneMP.Rows.Clear()
            Exit Sub
        End If

        ' Se non hai ancora inizializzato le colonne, fallo ora
        If dtComposizioneMP.Columns.Count = 0 Then
            InizializzaDtComposizioneMP()
        End If

        dtComposizioneMP.Rows.Clear()

        Try
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()

                Dim sql As String =
    "SELECT c.ordine,
        c.mp_id,
        IFNULL(m.codice,'') AS codice,
        IFNULL(m.descrizione,'') AS descrizione,
        IFNULL(c.quantita,1) AS quantita,
        IFNULL(c.regole_ids,'') AS regole_ids
 FROM ProfiliTecnici_ComposizioneMP c
 LEFT JOIN MateriaPrima m ON m.id = c.mp_id
 WHERE c.profilo_id=@pid
   AND c.is_active=1
 ORDER BY c.ordine;"

                Using cmd As New SQLiteCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@pid", profiloId)

                    Using rd = cmd.ExecuteReader()
                        While rd.Read()

                            Dim ordine As Integer = Convert.ToInt32(rd("ordine"))
                            Dim mpId As Integer = Convert.ToInt32(rd("mp_id"))
                            Dim codice As String = rd("codice").ToString().Trim()
                            Dim descr As String = rd("descrizione").ToString().Trim()

                            Dim qta As Decimal = 1D
                            If Not IsDBNull(rd("quantita")) Then
                                qta = CDec(Convert.ToDouble(rd("quantita")))
                            End If

                            Dim regIds As String = rd("regole_ids").ToString().Trim()
                            Dim nReg As Integer = ContaIdDaStringa(regIds)

                            Dim idx As Integer = dtComposizioneMP.Rows.Add()
                            With dtComposizioneMP.Rows(idx)
                                .Cells("colMpId").Value = mpId
                                .Cells("colOrdine").Value = ordine
                                .Cells("colCodice").Value = codice
                                .Cells("colDescrizione").Value = descr
                                .Cells("colQuantita").Value = qta
                                .Cells("colRegoleIds").Value = regIds
                                .Cells("colRegole").Value = $"{nReg} regole"
                                .Tag = mpId
                            End With

                        End While
                    End Using
                End Using
            End Using

            ' Se vuoi essere sicuro che gli ordini siano sempre 1..N
            RinumeraOrdineComposizioneMP()

        Catch ex As Exception
            MessageBox.Show("Errore CaricaComposizioneMP: " & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    '========================================================
    ' STEP 1 — Assicura tabella ProfiliTecnici_ComposizioneLav
    ' (salva le righe Lavorazioni per ogni profilo tecnico)
    '========================================================
    '========================================================
    ' STEP 5.1 — Assicura tabella ProfiliTecnici_ComposizioneLav
    '========================================================
    '========================================================
    ' STEP LAV-1 — Assicura tabella ProfiliTecnici_ComposizioneLav
    ' (righe lavorazioni collegate al profilo tecnico)
    '========================================================
    Private Sub AssicuraTabellaProfiliTecnici_ComposizioneLav(cn As SQLiteConnection)

        Dim sql As String =
"CREATE TABLE IF NOT EXISTS ProfiliTecnici_ComposizioneLav (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_id INTEGER NOT NULL,
    ordine INTEGER NOT NULL,
    lavorazione_id INTEGER NOT NULL,
    quantita REAL NOT NULL DEFAULT 1,
    regole_ids TEXT NOT NULL DEFAULT '',
    is_active INTEGER NOT NULL DEFAULT 1
);"
        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        Using cmd As New SQLiteCommand(
        "CREATE INDEX IF NOT EXISTS idx_pt_lav_profilo ON ProfiliTecnici_ComposizioneLav(profilo_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' fondamentale per UPSERT
        Using cmd As New SQLiteCommand(
        "CREATE UNIQUE INDEX IF NOT EXISTS ux_pt_lav_profilo_ordine ON ProfiliTecnici_ComposizioneLav(profilo_id, ordine);", cn)
            cmd.ExecuteNonQuery()
        End Using

    End Sub



    '=========================================================
    ' STEP 2 - Inizializza dtComposizioneLav (griglia Lavorazioni)
    '=========================================================
    Private Sub InizializzaDtComposizioneLav()

        If dtComposizioneLav Is Nothing Then Exit Sub

        With dtComposizioneLav
            .DataSource = Nothing
            .AutoGenerateColumns = False
            .Columns.Clear()

            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False

            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .ReadOnly = False
        End With

        '------------------------------------------------------------
        ' 0) ID Lavorazione (nascosto)
        '------------------------------------------------------------
        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colLavId",
        .HeaderText = "LavId",
        .Visible = False,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' EXTRA) RegoleIds (nascosto) - tipo "1;5;9"
        '------------------------------------------------------------
        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colRegoleIds",
        .HeaderText = "RegoleIds",
        .Visible = False,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 1) Ordine
        '------------------------------------------------------------
        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colOrdine",
        .HeaderText = "#",
        .Width = 40,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 2) Codice Lavorazione
        '------------------------------------------------------------
        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colCodice",
        .HeaderText = "Cod. Lavorazione",
        .Width = 140,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 3) Descrizione
        '------------------------------------------------------------
        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colDescrizione",
        .HeaderText = "Descrizione",
        .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 4) Quantità base - modificabile
        '------------------------------------------------------------
        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colQuantita",
        .HeaderText = "Qtà Base",
        .Width = 80,
        .ReadOnly = False
    })

        ' Migliora edit quantità
        If dtComposizioneLav.Columns.Contains("colQuantita") Then
            With dtComposizioneLav.Columns("colQuantita")
                .ReadOnly = False
                .ValueType = GetType(Decimal)
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End With
        End If

        '------------------------------------------------------------
        ' 5) Bottone Regole
        '------------------------------------------------------------
        Dim colRegole As New DataGridViewButtonColumn With {
        .Name = "colRegole",
        .HeaderText = "Regole",
        .Width = 90,
        .Text = "0 regole",
        .UseColumnTextForButtonValue = False
    }
        dtComposizioneLav.Columns.Add(colRegole)

        '------------------------------------------------------------
        ' 6) Bottone elimina
        '------------------------------------------------------------
        Dim colElimina As New DataGridViewButtonColumn With {
        .Name = "colElimina",
        .HeaderText = "",
        .Width = 40,
        .Text = "🗑",
        .UseColumnTextForButtonValue = True
    }
        dtComposizioneLav.Columns.Add(colElimina)

        ' Niente sort (ordine fisso)
        For Each c As DataGridViewColumn In dtComposizioneLav.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

    End Sub
    Private Sub btnCercaLav_Click(sender As Object, e As EventArgs) Handles btnCercaLav.Click
        ApriRicercaLavorazione()
    End Sub

    Private Sub ApriRicercaLavorazione()

        Dim cfg As New RicercaConfig With {
        .Titolo = "Ricerca Lavorazione",
        .SqlBase =
            "SELECT id, " &
            "IFNULL(codice,'') AS codice, " &
            "IFNULL(descrizione,'') AS descrizione " &
            "FROM Lavorazioni " &
            "WHERE is_active=1",
        .CampoId = "id",
        .CampiRicerca = New List(Of String) From {
            "codice",
            "descrizione"
        },
        .CampiVisibili = New Dictionary(Of String, String) From {
            {"codice", "Codice"},
            {"descrizione", "Descrizione"}
        },
        .OrderBy = "codice"
    }

        Using f As New FrmRicercaGenerica()
            f.Config = cfg

            If f.ShowDialog(Me) = DialogResult.OK AndAlso f.SelectedId > 0 Then

                ' 1) salvo ID lavorazione
                _idLavSel = f.SelectedId

                ' 2) mostro testo nel txtLavAdd
                txtLavAdd.Text = LeggiTestoLavorazione(_idLavSel)

            End If
        End Using

    End Sub


    Private Function LeggiTestoLavorazione(id As Integer) As String
        If id <= 0 Then Return ""

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
            "SELECT IFNULL(codice,'') AS codice, " &
            "IFNULL(descrizione,'') AS descrizione, " &
            "IFNULL(um,'') AS um " &
            "FROM Lavorazioni WHERE id=@id;"   ' <-- se la tabella ha un altro nome, cambialo qui

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", id)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        Dim cod As String = rd("codice").ToString().Trim()
                        Dim des As String = rd("descrizione").ToString().Trim()
                        Dim um As String = rd("um").ToString().Trim()

                        Dim base As String = ""
                        If cod <> "" AndAlso des <> "" Then
                            base = cod & " - " & des
                        Else
                            base = (cod & " " & des).Trim()
                        End If

                        If um <> "" Then base &= " (" & um & ")"
                        Return base.Trim()
                    End If
                End Using
            End Using
        End Using

        Return ""
    End Function
    Private Sub btnAddLav_Click(sender As Object, e As EventArgs) Handles btnAddLav.Click

        ' 1) Controllo lavorazione selezionata
        If _idLavSel <= 0 Then
            MessageBox.Show("Seleziona prima una lavorazione.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' 2) Recupero dati lavorazione dal DB
        Dim codice As String = ""
        Dim descr As String = ""

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
        "SELECT codice, descrizione
         FROM Lavorazioni
         WHERE id=@id AND is_active=1;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", _idLavSel)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        codice = rd("codice").ToString().Trim()
                        descr = rd("descrizione").ToString().Trim()
                    Else
                        MessageBox.Show("Lavorazione non trovata.", "Errore",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                End Using
            End Using
        End Using

        ' 3) Ordine progressivo
        Dim ordine As Integer = dtComposizioneLav.Rows.Count + 1

        ' 4) Aggiunge riga in griglia
        Dim idx As Integer = dtComposizioneLav.Rows.Add()
        With dtComposizioneLav.Rows(idx)
            .Cells("colLavId").Value = _idLavSel
            .Cells("colOrdine").Value = ordine
            .Cells("colCodice").Value = codice
            .Cells("colDescrizione").Value = descr
            .Cells("colQuantita").Value = 1D
            .Cells("colRegole").Value = "0 regole"
            .Cells("colRegoleIds").Value = ""   ' nessuna regola
            .Tag = _idLavSel
        End With

        ' 5) Reset selezione
        _idLavSel = 0
        txtLavAdd.Clear()

    End Sub
    '=========================================================
    ' Assicura la tabella RipartoTaglio (evita: no such table)
    '=========================================================
    '=========================================================
    ' Assicura la tabella RipartoTaglio (allineata alle query)
    '=========================================================
    '=========================================================
    ' Assicura la tabella RipartoTaglio (attivo/ordine coerenti)
    '=========================================================
    '=========================================================
    ' Assicura la tabella RipartoTaglio (e aggiunge colonne mancanti)
    '=========================================================
    Private Sub AssicuraTabellaRipartoTaglio(cn As SQLiteConnection)

        If cn Is Nothing Then Exit Sub
        If cn.State <> ConnectionState.Open Then cn.Open()

        ' 1) Crea tabella se non esiste
        Dim sql As String =
"CREATE TABLE IF NOT EXISTS RipartoTaglio (
    id      INTEGER PRIMARY KEY AUTOINCREMENT,
    nome    TEXT NOT NULL,
    attivo  INTEGER NOT NULL DEFAULT 1,
    ordine  INTEGER NOT NULL DEFAULT 1
);"
        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 2) Se la tabella esiste già ma è vecchia -> aggiungo colonne mancanti
        If Not ColonnaEsiste(cn, "RipartoTaglio", "attivo") Then
            Using cmd As New SQLiteCommand("ALTER TABLE RipartoTaglio ADD COLUMN attivo INTEGER NOT NULL DEFAULT 1;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        If Not ColonnaEsiste(cn, "RipartoTaglio", "ordine") Then
            Using cmd As New SQLiteCommand("ALTER TABLE RipartoTaglio ADD COLUMN ordine INTEGER NOT NULL DEFAULT 1;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' 3) Se ci sono righe con attivo NULL/0 per errore -> metto 1
        Using cmd As New SQLiteCommand("UPDATE RipartoTaglio SET attivo=1 WHERE attivo IS NULL;", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 4) Se tabella vuota -> inserisco un riparto base
        Using cmdCheck As New SQLiteCommand("SELECT COUNT(*) FROM RipartoTaglio;", cn)
            Dim n As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
            If n = 0 Then
                Using cmdIns As New SQLiteCommand(
                "INSERT INTO RipartoTaglio(nome, attivo, ordine) VALUES ('GENERALE', 1, 1);", cn)
                    cmdIns.ExecuteNonQuery()
                End Using
            End If
        End Using

    End Sub


    '=========================================================
    ' Assicura tabella Troncatrici (minima per cmbTroncatrice)
    '=========================================================
    Private Sub AssicuraTabellaTroncatrici(cn As SQLiteConnection)

        Dim sql As String =
"CREATE TABLE IF NOT EXISTS Troncatrici (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    riparto_taglio_id INTEGER NOT NULL,
    nome TEXT NOT NULL,
    attiva INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY(riparto_taglio_id) REFERENCES RipartoTaglio(id)
);"

        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        Using cmdIx As New SQLiteCommand(
        "CREATE INDEX IF NOT EXISTS idx_troncatrici_riparto ON Troncatrici(riparto_taglio_id);", cn)
            cmdIx.ExecuteNonQuery()
        End Using

    End Sub
    Private Sub btnSalvaLav_Click(sender As Object, e As EventArgs) Handles btnSalvaLav.Click
        SalvaComposizioneLav(_profiloId)
        MessageBox.Show("Composizione Lavorazioni salvata correttamente.", "OK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    '========================================================
    ' STEP 5.2 — Salva dtComposizioneLav nel DB (pulito)
    '========================================================
    Private Sub SalvaComposizioneLav(profiloId As Integer)

        If profiloId <= 0 Then
            MessageBox.Show("Profilo non valido.", "Errore",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            ' Assicura tabella + indici (tu la hai già, ma meglio richiamarla)
            EnsureProfiliTecniciComposizioneLavSchema(cn)

            Using tr = cn.BeginTransaction()

                ' 1) Prima: metto TUTTE le righe di questo profilo a is_active=0
                ' (poi riattivo solo quelle presenti nella griglia)
                Using cmdOff As New SQLiteCommand(
                "UPDATE ProfiliTecnici_ComposizioneLav SET is_active=0 WHERE profilo_id=@pid;", cn, tr)
                    cmdOff.Parameters.AddWithValue("@pid", profiloId)
                    cmdOff.ExecuteNonQuery()
                End Using

                ' 2) UPSERT delle righe presenti in griglia (is_active=1)
                Dim sqlUpsert As String =
"INSERT INTO ProfiliTecnici_ComposizioneLav
 (profilo_id, ordine, lavorazione_id, quantita, regole_ids, is_active)
 VALUES
 (@pid, @ord, @lavid, @qta, @reg, 1)
 ON CONFLICT(profilo_id, ordine)
 DO UPDATE SET
     lavorazione_id = excluded.lavorazione_id,
     quantita       = excluded.quantita,
     regole_ids     = excluded.regole_ids,
     is_active      = 1;"

                Using cmd As New SQLiteCommand(sqlUpsert, cn, tr)

                    For Each r As DataGridViewRow In dtComposizioneLav.Rows
                        If r Is Nothing OrElse r.IsNewRow Then Continue For

                        Dim ordine As Integer = 0
                        Dim lavId As Integer = 0
                        Dim qta As Double = 1
                        Dim reg As String = ""

                        Integer.TryParse(Convert.ToString(r.Cells("colOrdine").Value), ordine)
                        Integer.TryParse(Convert.ToString(r.Cells("colLavId").Value), lavId)

                        Double.TryParse(Convert.ToString(r.Cells("colQuantita").Value), qta)
                        If qta <= 0 Then qta = 1

                        If dtComposizioneLav.Columns.Contains("colRegoleIds") Then
                            Dim obj = r.Cells("colRegoleIds").Value
                            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then reg = obj.ToString().Trim()
                        End If

                        If ordine <= 0 OrElse lavId <= 0 Then Continue For

                        cmd.Parameters.Clear()
                        cmd.Parameters.AddWithValue("@pid", profiloId)
                        cmd.Parameters.AddWithValue("@ord", ordine)
                        cmd.Parameters.AddWithValue("@lavid", lavId)
                        cmd.Parameters.AddWithValue("@qta", qta)
                        cmd.Parameters.AddWithValue("@reg", reg)

                        cmd.ExecuteNonQuery()
                    Next
                End Using

                tr.Commit()
            End Using
        End Using

    End Sub


    '========================================================
    ' STEP 6 — Carica dtComposizioneLav dal DB
    '========================================================
    Private Sub CaricaComposizioneLav(profiloId As Integer)

        If profiloId <= 0 Then Exit Sub

        dtComposizioneLav.Rows.Clear()

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            ' ✅ qui devi passarla
            EnsureProfiliTecniciComposizioneLavSchema(cn)

            Dim sql As String =
"SELECT
    c.id,
    c.ordine,
    c.lavorazione_id,
    IFNULL(l.codice,'') AS codice,
    IFNULL(l.descrizione,'') AS descrizione,
    c.quantita,
    IFNULL(c.regole_ids,'') AS regole_ids
FROM ProfiliTecnici_ComposizioneLav c
LEFT JOIN Lavorazioni l ON l.id = c.lavorazione_id
WHERE c.profilo_id = @pid
  AND c.is_active = 1
ORDER BY c.ordine;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@pid", profiloId)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()

                        Dim ordine As Integer = Convert.ToInt32(rd("ordine"))
                        Dim lavId As Integer = Convert.ToInt32(rd("lavorazione_id"))
                        Dim codice As String = rd("codice").ToString()
                        Dim descr As String = rd("descrizione").ToString()
                        Dim qta As Double = Convert.ToDouble(rd("quantita"))
                        Dim reg As String = rd("regole_ids").ToString()

                        Dim idx As Integer = dtComposizioneLav.Rows.Add()
                        With dtComposizioneLav.Rows(idx)
                            .Cells("colLavId").Value = lavId
                            .Cells("colOrdine").Value = ordine
                            .Cells("colCodice").Value = codice
                            .Cells("colDescrizione").Value = descr
                            .Cells("colQuantita").Value = qta
                            .Cells("colRegoleIds").Value = reg
                            .Cells("colRegole").Value = $"{ContaIdDaStringa(reg)} regole"
                        End With

                    End While
                End Using
            End Using

        End Using

    End Sub


    '========================================================
    ' STEP 0 — Assicura tabella Lavorazioni (catalogo base)
    '========================================================
    Private Sub AssicuraTabellaLavorazioni(cn As SQLiteConnection)

        Dim sql As String =
"CREATE TABLE IF NOT EXISTS Lavorazioni (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    codice TEXT NOT NULL,
    descrizione TEXT,
    um TEXT,
    is_active INTEGER NOT NULL DEFAULT 1
);"

        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' Evita duplicati di codice lavorazione
        Using cmd As New SQLiteCommand(
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_lav_codice ON Lavorazioni(codice);", cn)
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Private Sub dtComposizioneLav_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) _
     Handles dtComposizioneLav.CellContentClick

        GestisciClickComposizioneLav(e.RowIndex, e.ColumnIndex)

    End Sub

    ' Alcune volte il click non entra in CellContentClick (dipende dal tema/colonna),
    ' quindi agganciamo ANCHE CellClick
    Private Sub dtComposizioneLav_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dtComposizioneLav.CellClick

        GestisciClickComposizioneLav(e.RowIndex, e.ColumnIndex)

    End Sub

    Private Sub GestisciClickComposizioneLav(rowIndex As Integer, colIndex As Integer)

        If rowIndex < 0 OrElse colIndex < 0 Then Exit Sub
        If dtComposizioneLav.Rows(rowIndex).IsNewRow Then Exit Sub

        Dim nomeCol As String = dtComposizioneLav.Columns(colIndex).Name
        Dim row As DataGridViewRow = dtComposizioneLav.Rows(rowIndex)

        '========================================================
        ' CLICK SU "REGOLE"
        '========================================================
        If nomeCol = "colRegole" Then

            Dim lavId As Integer = 0
            Dim objLav = row.Cells("colLavId").Value
            If objLav IsNot Nothing AndAlso Not IsDBNull(objLav) Then
                Integer.TryParse(objLav.ToString(), lavId)
            End If

            If lavId <= 0 Then
                MessageBox.Show("LavId non valido nella riga selezionata.", "Errore",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim regoleIdsStr As String = ""
            If dtComposizioneLav.Columns.Contains("colRegoleIds") Then
                Dim obj = row.Cells("colRegoleIds").Value
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    regoleIdsStr = obj.ToString().Trim()
                End If
            End If

            Using f As New FrmRegoleLavorazione()
                f.LavId = lavId
                f.RegoleIdsIniziali = regoleIdsStr

                If f.ShowDialog(Me) = DialogResult.OK Then

                    Dim nuoviIds As String = (If(f.RegoleIdsFinali, "")).Trim()

                    If Not dtComposizioneLav.Columns.Contains("colRegoleIds") Then
                        dtComposizioneLav.Columns.Add(New DataGridViewTextBoxColumn With {
                            .Name = "colRegoleIds",
                            .HeaderText = "RegoleIds",
                            .Visible = False,
                            .ReadOnly = True
                        })
                    End If

                    row.Cells("colRegoleIds").Value = nuoviIds

                    Dim n As Integer = ContaIdDaStringa(nuoviIds)
                    row.Cells("colRegole").Value = $"{n} regole"
                End If
            End Using

            Exit Sub
        End If

        '========================================================
        ' CLICK SU "ELIMINA"
        '========================================================
        If nomeCol = "colElimina" Then

            Dim ris As DialogResult = MessageBox.Show(
                "Vuoi eliminare questa riga?",
                "Conferma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If ris <> DialogResult.Yes Then Exit Sub

            ' Se la griglia è ReadOnly o legata a DataSource, RemoveAt può non fare nulla
            Dim oldReadOnly As Boolean = dtComposizioneLav.ReadOnly
            dtComposizioneLav.ReadOnly = False

            dtComposizioneLav.Rows.RemoveAt(rowIndex)

            dtComposizioneLav.ReadOnly = oldReadOnly

            ' Rinumera
            RinumeraOrdineComposizioneLav()

            Exit Sub
        End If

    End Sub
    Private Sub RinumeraOrdineComposizioneLav()

        If dtComposizioneLav Is Nothing Then Exit Sub
        If dtComposizioneLav.Rows.Count = 0 Then Exit Sub
        If Not dtComposizioneLav.Columns.Contains("colOrdine") Then Exit Sub

        Dim ordine As Integer = 1

        For Each r As DataGridViewRow In dtComposizioneLav.Rows

            If r Is Nothing Then Continue For
            If r.IsNewRow Then Continue For

            ' Se usi is_active per esclusione e la riga è nascosta, saltala
            If Not r.Visible Then Continue For

            r.Cells("colOrdine").Value = ordine
            ordine += 1

        Next

    End Sub




    Private Sub RicaricaComposizioneDopoSalvataggio()

        If _profiloId <= 0 Then Exit Sub



        ' Ricarica Materie Prime
        CaricaComposizioneMP(_profiloId)

        ' Ricarica Lavorazioni
        CaricaComposizioneLav(_profiloId)

    End Sub

    '========================================================
    ' DEBUG: conta quante righe sono salvate per un profilo tecnico
    '========================================================
    Private Function ContaRigheComposizioneTaglioDB(profiloTecnicoId As Integer) As Integer

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Using cmd As New SQLiteCommand(
                "SELECT COUNT(*) FROM ProfiliTecnici_ComposizioneTaglio WHERE profilo_tecnico_id=@id;", cn)
                cmd.Parameters.AddWithValue("@id", profiloTecnicoId)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using

        End Using

    End Function

    'aqui comeca a data do taglio
    Private Sub InizializzaDtComponentiTaglio()

        If dtComponentiTaglio Is Nothing Then Exit Sub

        With dtComponentiTaglio
            .DataSource = Nothing
            .AutoGenerateColumns = False
            .Columns.Clear()

            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False

            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .ReadOnly = False
        End With

        '------------------------------------------------------------
        ' 0) GroupKey (nascosto) - identifica gruppo PADRE+FIGLI
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colGroupKey",
        .HeaderText = "GroupKey",
        .Visible = False,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 1) IsPadre (nascosto) - True/False
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewCheckBoxColumn With {
        .Name = "colIsPadre",
        .HeaderText = "IsPadre",
        .Visible = False,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 2) ID componente (nascosto)
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colCompId",
        .HeaderText = "CompId",
        .Visible = False,
        .ReadOnly = True
    })
        '------------------------------------------------------------
        ' 2bis) ID riga Taglio (nascosto) - ID AUTOINCREMENT della tabella ProfiliTecnici_ComposizioneTaglio
        ' Serve per legare la tabella KV al record reale di taglio
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
    .Name = "colTaglioId",
    .HeaderText = "TaglioId",
    .Visible = True,
    .ReadOnly = True
})
        '------------------------------------------------------------
        ' EXTRA) RegoleIds (nascosto) - tipo "1;5;9"
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colRegoleIds",
        .HeaderText = "RegoleIds",
        .Visible = False,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 3) Ordine (visibile)
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colOrdine",
        .HeaderText = "#",
        .Width = 40,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 4) Tipo (PADRE/FIGLIO)
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colTipo",
        .HeaderText = "Tipo",
        .Width = 70,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 5) Codice
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colCodice",
        .HeaderText = "Codice",
        .Width = 140,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 6) Descrizione
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colDescrizione",
        .HeaderText = "Descrizione",
        .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        .ReadOnly = True
    })

        '------------------------------------------------------------
        ' 7) Quantità (editabile)
        '------------------------------------------------------------
        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
        .Name = "colQuantita",
        .HeaderText = "Qtà",
        .Width = 70,
        .ReadOnly = False
    })

        If dtComponentiTaglio.Columns.Contains("colQuantita") Then
            With dtComponentiTaglio.Columns("colQuantita")
                .ReadOnly = False
                .ValueType = GetType(Decimal)
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End With
        End If

        '------------------------------------------------------------
        ' 8) Gruppo Taglio (ComboBox) - DOPO Quantità
        '------------------------------------------------------------
        Dim colGruppo As New DataGridViewComboBoxColumn With {
        .Name = "colGruppoTaglio",
        .HeaderText = "Gruppo Taglio",
        .Width = 110,
        .DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
        .FlatStyle = FlatStyle.Flat
    }

        colGruppo.Items.Add("GRUPPO 01")
        colGruppo.Items.Add("GRUPPO 02")
        colGruppo.Items.Add("GRUPPO 03")
        colGruppo.Items.Add("GRUPPO 04")
        colGruppo.Items.Add("GRUPPO 05")

        dtComponentiTaglio.Columns.Add(colGruppo)

        '------------------------------------------------------------
        ' 9) Bottone Regole
        '------------------------------------------------------------
        Dim colRegole As New DataGridViewButtonColumn With {
        .Name = "colRegole",
        .HeaderText = "Regole",
        .Width = 90,
        .Text = "0 regole",
        .UseColumnTextForButtonValue = False
    }
        dtComponentiTaglio.Columns.Add(colRegole)

        '------------------------------------------------------------
        ' 10) Bottone elimina
        '------------------------------------------------------------
        Dim colElimina As New DataGridViewButtonColumn With {
        .Name = "colElimina",
        .HeaderText = "",
        .Width = 40,
        .Text = "🗑",
        .UseColumnTextForButtonValue = True
    }
        dtComponentiTaglio.Columns.Add(colElimina)

        ' Niente sort (ordine fisso)
        For Each c As DataGridViewColumn In dtComponentiTaglio.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

    End Sub




    Private Sub dtComponentiTaglio_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
Handles dtComponentiTaglio.CellClick

        If bloccaSync Then Exit Sub

        If dtComponentiTaglio Is Nothing Then Exit Sub
        If TabTaglioComponenti Is Nothing Then Exit Sub

        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        If dtComponentiTaglio.Rows(e.RowIndex).IsNewRow Then Exit Sub

        ' Se clicco su un bottone (🗑 / regole ecc.) qui NON faccio nulla
        Dim col As DataGridViewColumn = dtComponentiTaglio.Columns(e.ColumnIndex)
        If TypeOf col Is DataGridViewButtonColumn Then Exit Sub

        ' ✅ 1) Salva la UC attuale prima di cambiare riga/tab
        'SalvaSetupUCcorrenteSuDb()

        ' ✅ 2) Prendo il nuovo compId selezionato
        Dim nuovoCompId As Integer =
        Convert.ToInt32(dtComponentiTaglio.Rows(e.RowIndex).Cells("colCompId").Value)

        ' ✅ Attiva tab corrispondente al codice
        Dim codice As String =
        Convert.ToString(dtComponentiTaglio.Rows(e.RowIndex).Cells("colCodice").Value).Trim()

        Try
            bloccaSync = True

            For Each tab As TabPage In TabTaglioComponenti.TabPages
                If tab.Text.Trim().Equals(codice, StringComparison.OrdinalIgnoreCase) Then
                    TabTaglioComponenti.SelectedTab = tab
                    Exit For
                End If
            Next

        Finally
            bloccaSync = False
        End Try

        ' ✅ 3) Aggiorno selezione e ricarico UC dal DB usando TAGLIO_ID
        Dim taglioId As Integer = 0
        If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
            Dim obj = dtComponentiTaglio.Rows(e.RowIndex).Cells("colTaglioId").Value
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then Integer.TryParse(obj.ToString(), taglioId)
        End If

        ' se non è salvata ancora (taglioId=0) non posso caricare nulla
        If taglioId <= 0 Then
            Dim ucTmp As UC_TaglioComponenti = GetUCcorrente()
            If ucTmp IsNot Nothing Then ucTmp.SvuotaCampi()
            Exit Sub
        End If

        CaricaSetupUCdaDb(taglioId)



    End Sub









    Private Sub dtComponentiTaglio_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) _
    Handles dtComponentiTaglio.CellContentClick

        GestisciClickComponentiTaglio(e.RowIndex, e.ColumnIndex)

    End Sub


    Private Sub GestisciClickComponentiTaglio(rowIndex As Integer, colIndex As Integer)

        If rowIndex < 0 OrElse colIndex < 0 Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If dtComponentiTaglio.Rows(rowIndex).IsNewRow Then Exit Sub

        Dim nomeCol As String = dtComponentiTaglio.Columns(colIndex).Name
        Dim row As DataGridViewRow = dtComponentiTaglio.Rows(rowIndex)

        '========================================================
        ' CLICK SU "REGOLE"
        '========================================================
        If nomeCol = "colRegole" Then

            ' 1) OrigineId = ID ProfiloBase (colonna nascosta colCompId)
            Dim origineId As Integer = 0
            If dtComponentiTaglio.Columns.Contains("colCompId") Then
                Dim objId = row.Cells("colCompId").Value
                If objId IsNot Nothing AndAlso Not IsDBNull(objId) Then
                    Integer.TryParse(objId.ToString(), origineId)
                End If
            End If

            If origineId <= 0 Then
                MessageBox.Show("OrigineId non valido nella riga selezionata.", "Errore",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' 2) Regole già salvate (colonna nascosta colRegoleIds)
            Dim regoleIdsStr As String = ""
            If dtComponentiTaglio.Columns.Contains("colRegoleIds") Then
                Dim obj = row.Cells("colRegoleIds").Value
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    regoleIdsStr = obj.ToString().Trim()
                End If
            End If

            ' 3) Apro form regole
            Using f As New FrmRegoleTaglioProfilo()
                f.OrigineId = origineId
                f.RegoleIdsIniziali = regoleIdsStr

                If f.ShowDialog(Me) = DialogResult.OK Then

                    Dim nuoviIds As String = (If(f.RegoleIdsFinali, "")).Trim()

                    ' assicuro colonna colRegoleIds (se manca la creo)
                    If Not dtComponentiTaglio.Columns.Contains("colRegoleIds") Then
                        dtComponentiTaglio.Columns.Add(New DataGridViewTextBoxColumn With {
                        .Name = "colRegoleIds",
                        .HeaderText = "RegoleIds",
                        .Visible = False,
                        .ReadOnly = True
                    })
                    End If

                    row.Cells("colRegoleIds").Value = nuoviIds

                    ' aggiorno testo bottone "N regole"
                    Dim n As Integer = ContaIdDaStringa(nuoviIds)
                    row.Cells("colRegole").Value = $"{n} regole"
                End If
            End Using

            Exit Sub
        End If

        '========================================================
        ' CLICK SU "ELIMINA"
        '========================================================
        If nomeCol = "colElimina" Then

            ' 1) Capisco se è PADRE
            Dim isPadre As Boolean = False
            If dtComponentiTaglio.Columns.Contains("colIsPadre") Then
                Dim obj = row.Cells("colIsPadre").Value
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    isPadre = Convert.ToBoolean(obj)
                End If
            End If

            ' 2) Se è PADRE -> chiedo conferma speciale
            If isPadre Then

                Dim risPadre As DialogResult = MessageBox.Show(
                "Questo elemento è un PADRE." & vbCrLf &
                "Se lo elimini verranno eliminati anche tutti i FIGLI sotto." & vbCrLf &
                "Vuoi continuare?",
                "Conferma eliminazione gruppo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

                If risPadre <> DialogResult.Yes Then Exit Sub

                ' Recupero groupKey del padre
                Dim gkPadre As String = Convert.ToString(row.Cells("colGroupKey").Value).Trim()

                ' Elimino tutte le righe con lo stesso groupKey (dal basso verso l'alto)
                For i As Integer = dtComponentiTaglio.Rows.Count - 1 To 0 Step -1

                    Dim r As DataGridViewRow = dtComponentiTaglio.Rows(i)
                    If r Is Nothing OrElse r.IsNewRow Then Continue For

                    Dim gk As String = Convert.ToString(r.Cells("colGroupKey").Value).Trim()

                    If gk = gkPadre Then

                        ' ✅ TaglioId reale della riga (AUTOINCREMENT) -> cancello setup KV
                        Dim taglioId As Integer = 0
                        If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
                            Dim objTid = r.Cells("colTaglioId").Value
                            If objTid IsNot Nothing AndAlso Not IsDBNull(objTid) Then Integer.TryParse(objTid.ToString(), taglioId)
                        End If

                        If taglioId > 0 Then
                            CancellaSetupTaglio(taglioId)
                        End If

                        ' ✅ rimuovo riga dalla griglia
                        dtComponentiTaglio.Rows.RemoveAt(i)

                    End If

                Next

            Else
                ' 3) Se è FIGLIO -> eliminazione normale

                Dim ris As DialogResult = MessageBox.Show(
                "Vuoi eliminare questa riga?",
                "Conferma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

                If ris <> DialogResult.Yes Then Exit Sub

                ' ✅ taglioId reale della riga
                Dim taglioId As Integer = 0
                If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
                    Dim objTid = row.Cells("colTaglioId").Value
                    If objTid IsNot Nothing AndAlso Not IsDBNull(objTid) Then Integer.TryParse(objTid.ToString(), taglioId)
                End If

                ' ✅ cancello setup KV dal DB
                If taglioId > 0 Then
                    CancellaSetupTaglio(taglioId)
                End If

                ' ✅ ora elimino la riga dalla griglia
                dtComponentiTaglio.Rows.RemoveAt(rowIndex)

            End If

            ' 4) Rinumera sempre
            RinumeraOrdineComponentiTaglio()
            SelezionaPrimaRigaComponentiTaglio()

            ' 5) Aggiorna le TAB in base alla griglia
            SincronizzaTabsConGriglia()

            Exit Sub
        End If

    End Sub


    Private Sub SelezionaPrimaRigaComponentiTaglio()
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If dtComponentiTaglio.Rows.Count = 0 Then Exit Sub

        For Each r As DataGridViewRow In dtComponentiTaglio.Rows
            If r Is Nothing OrElse r.IsNewRow Then Continue For

            dtComponentiTaglio.ClearSelection()
            r.Selected = True

            ' ✅ scegli la prima colonna VISIBILE
            Dim firstVisibleCol As DataGridViewColumn =
            dtComponentiTaglio.Columns.Cast(Of DataGridViewColumn)().
            FirstOrDefault(Function(c) c.Visible)

            If firstVisibleCol IsNot Nothing Then
                dtComponentiTaglio.CurrentCell = r.Cells(firstVisibleCol.Index)
            End If

            dtComponentiTaglio.FirstDisplayedScrollingRowIndex = r.Index
            Exit Sub
        Next
    End Sub




    Private Sub EliminaGruppoDaGroupKey(groupKey As String)

        If String.IsNullOrWhiteSpace(groupKey) Then Exit Sub

        ' rimuovo dal basso verso l'alto (indice stabile)
        For i As Integer = dtComponentiTaglio.Rows.Count - 1 To 0 Step -1
            Dim r = dtComponentiTaglio.Rows(i)
            If r Is Nothing OrElse r.IsNewRow Then Continue For

            Dim g As String = ""
            If r.Cells("colGroupKey").Value IsNot Nothing AndAlso Not IsDBNull(r.Cells("colGroupKey").Value) Then
                g = r.Cells("colGroupKey").Value.ToString().Trim()
            End If

            If String.Equals(g, groupKey, StringComparison.OrdinalIgnoreCase) Then
                dtComponentiTaglio.Rows.RemoveAt(i)
            End If
        Next

    End Sub

    Private Function NuovoGroupKey() As String
        ' semplice e robusto
        Return Guid.NewGuid().ToString("N")
    End Function

    Private Sub AggiungiPadreEsempio(codice As String, descr As String)

        Dim gk As String = NuovoGroupKey()

        ' PADRE
        Dim idxP As Integer = dtComponentiTaglio.Rows.Add()
        With dtComponentiTaglio.Rows(idxP)
            .Cells("colGroupKey").Value = gk
            .Cells("colIsPadre").Value = True
            .Cells("colTipo").Value = "PADRE"
            .Cells("colCodice").Value = codice
            .Cells("colDescrizione").Value = descr
            .Cells("colQuantita").Value = 1D
            .Cells("colRegoleIds").Value = ""
            .Cells("colRegole").Value = "0 regole"
        End With

        RinumeraOrdineComponentiTaglio()

    End Sub

    Private Sub AggiungiFiglio(gk As String, codice As String, descr As String)

        Dim idx As Integer = dtComponentiTaglio.Rows.Add()
        With dtComponentiTaglio.Rows(idx)
            .Cells("colGroupKey").Value = gk
            .Cells("colIsPadre").Value = False
            .Cells("colTipo").Value = "FIGLIO"
            .Cells("colCodice").Value = codice
            .Cells("colDescrizione").Value = descr
            .Cells("colQuantita").Value = 1D
            .Cells("colRegoleIds").Value = ""
            .Cells("colRegole").Value = "0 regole"
        End With

        RinumeraOrdineComponentiTaglio()

    End Sub

    Private Sub picAggiungiProfiloInGriglia_Click(sender As Object, e As EventArgs) _
Handles picAggiungiProfiloInGriglia.Click

        ' 0) Se mancano le colonne, inizializzo ora
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If dtComponentiTaglio.Columns.Count = 0 Then
            InizializzaDtComponentiTaglio()
        End If

        ' 1) Deve esistere una selezione: ID nel Tag
        If txtProfiloBaseSel.Tag Is Nothing OrElse Not IsNumeric(txtProfiloBaseSel.Tag) Then
            MessageBox.Show("Seleziona prima un elemento da ProfiliBase.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim compId As Integer = Convert.ToInt32(txtProfiloBaseSel.Tag)
        If compId <= 0 Then
            MessageBox.Show("ID ProfiloBase non valido.", "Errore",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' 1.1) BLOCCO DUPLICATI: lo stesso compId NON può essere inserito due volte
        ' (Se un domani vuoi permettere duplicati per i FIGLI, qui va cambiata la regola)
        If dtComponentiTaglio.Columns.Contains("colCompId") Then
            For Each r As DataGridViewRow In dtComponentiTaglio.Rows
                If r Is Nothing OrElse r.IsNewRow Then Continue For

                Dim existingId As Integer = 0
                Dim obj = r.Cells("colCompId").Value
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    Integer.TryParse(obj.ToString(), existingId)
                End If

                If existingId = compId Then
                    MessageBox.Show("Questo profilo è già presente nella griglia e non può essere inserito due volte.", "Attenzione",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            Next
        End If

        ' 2) Ricavo Codice/Descrizione dal testo visualizzato (es: "COD - DESCR")
        Dim codice As String = ""
        Dim descr As String = ""

        Dim t As String = (If(txtProfiloBaseSel.Text, "")).Trim()
        If t <> "" AndAlso t.Contains("-"c) Then
            Dim parts = t.Split("-"c)
            codice = parts(0).Trim()
            descr = String.Join("-", parts.Skip(1)).Trim()
        Else
            descr = t
        End If

        ' 3) Decido se PADRE o FIGLIO
        Dim aggiungoPadre As Boolean = False

        If dtComponentiTaglio.Rows.Count = 0 Then
            aggiungoPadre = True
        ElseIf String.IsNullOrWhiteSpace(_groupKeyCorrente) Then
            aggiungoPadre = True
        Else
            Dim esiste As Boolean = False
            For Each r As DataGridViewRow In dtComponentiTaglio.Rows
                If r Is Nothing OrElse r.IsNewRow Then Continue For
                Dim gk As String = Convert.ToString(r.Cells("colGroupKey").Value).Trim()
                If gk = _groupKeyCorrente Then
                    esiste = True
                    Exit For
                End If
            Next
            If Not esiste Then aggiungoPadre = True
        End If

        If aggiungoPadre Then
            _groupKeyCorrente = NuovoGroupKey()
        End If

        ' 4) Aggiungo la riga
        Dim idx As Integer = dtComponentiTaglio.Rows.Add()

        With dtComponentiTaglio.Rows(idx)

            .Cells("colGroupKey").Value = _groupKeyCorrente
            .Cells("colIsPadre").Value = aggiungoPadre
            .Cells("colCompId").Value = compId

            ' ✅ IMPORTANTISSIMO: nuova riga non ancora salvata → TaglioId = 0
            If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
                .Cells("colTaglioId").Value = 0
            End If

            .Cells("colTipo").Value = If(aggiungoPadre, "PADRE", "FIGLIO")
            .Cells("colCodice").Value = codice
            .Cells("colDescrizione").Value = descr
            .Cells("colQuantita").Value = 1D

            ' ✅ Gruppo Taglio: PADRE=01, FIGLIO=02
            If dtComponentiTaglio.Columns.Contains("colGruppoTaglio") Then
                .Cells("colGruppoTaglio").Value = If(aggiungoPadre, "GRUPPO 01", "GRUPPO 02")
            End If

            .Cells("colRegoleIds").Value = ""
            .Cells("colRegole").Value = "0 regole"

        End With

        ' 5) Rinumera
        RinumeraOrdineComponentiTaglio()

        ' ✅ crea/aggiorna le TAB in base alla griglia
        SincronizzaTabsConGriglia()

        ' ✅ seleziona la tab del codice appena inserito
        SelezionaTabPerCodice(codice)

        ' 6) Reset selezione
        txtProfiloBaseSel.Clear()
        txtProfiloBaseSel.Tag = Nothing
        _idProfiloBaseSel = 0

    End Sub


    Private Sub SelezionaTabPerCodice(codice As String)

        If String.IsNullOrWhiteSpace(codice) Then Exit Sub
        If TabTaglioComponenti Is Nothing Then Exit Sub

        Try
            bloccaSync = True

            For Each tp As TabPage In TabTaglioComponenti.TabPages
                If tp.Text.Trim().Equals(codice.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    TabTaglioComponenti.SelectedTab = tp
                    Exit For
                End If
            Next

        Finally
            bloccaSync = False
        End Try

    End Sub






    Private Function ParseProfiloBaseSel(testo As String, ByRef id As Integer, ByRef codice As String, ByRef descr As String) As Boolean

        id = 0 : codice = "" : descr = ""
        If String.IsNullOrWhiteSpace(testo) Then Return False

        Dim parts = testo.Split("-"c).Select(Function(x) x.Trim()).ToList()
        If parts.Count < 2 Then Return False

        If Not Integer.TryParse(parts(0), id) Then Return False

        codice = parts(1)
        If parts.Count >= 3 Then
            descr = String.Join(" - ", parts.Skip(2))
        Else
            descr = ""
        End If

        Return True
    End Function
    Private Sub RinumeraOrdineComponentiTaglio()

        If dtComponentiTaglio Is Nothing Then Exit Sub
        If Not dtComponentiTaglio.Columns.Contains("colOrdine") Then Exit Sub

        Dim ordine As Integer = 1

        For Each r As DataGridViewRow In dtComponentiTaglio.Rows

            If r Is Nothing OrElse r.IsNewRow Then Continue For

            r.Cells("colOrdine").Value = ordine
            ordine += 1

        Next

    End Sub

    Private Sub AssicuraTabellaProfiliTecnici_ComposizioneTaglio(cn As SQLite.SQLiteConnection)

        '=========================================================
        ' Tabella: ProfiliTecnici_ComposizioneTaglio
        ' - contiene PADRE/FIGLIO del profilo tecnico
        ' - id AUTOINCREMENT stabile (taglio_id) -> NON deve cambiare
        '=========================================================

        If cn Is Nothing Then Throw New ArgumentNullException(NameOf(cn))
        If cn.State <> ConnectionState.Open Then cn.Open()

        ' 1) Crea tabella se non esiste (aggiungo già is_active)
        Using cmd As New SQLite.SQLiteCommand("
CREATE TABLE IF NOT EXISTS ProfiliTecnici_ComposizioneTaglio (
    id                 INTEGER PRIMARY KEY AUTOINCREMENT,
    profilo_tecnico_id INTEGER NOT NULL,
    ordine             INTEGER NOT NULL,
    rif                TEXT NOT NULL,              -- PADRE / FIGLIO
    profilo_base_id    INTEGER NOT NULL,
    codice             TEXT,
    descrizione        TEXT,
    cutgroup           INTEGER DEFAULT 1,
    origine_id         INTEGER DEFAULT 1,
    regole_ids         TEXT,
    quantita           REAL DEFAULT 1,
    is_active          INTEGER NOT NULL DEFAULT 1
);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 2) Migrazione: se la tabella esisteva già e manca is_active -> la aggiungo
        If Not ColonnaEsiste(cn, "ProfiliTecnici_ComposizioneTaglio", "is_active") Then
            Using cmd As New SQLite.SQLiteCommand("
ALTER TABLE ProfiliTecnici_ComposizioneTaglio
ADD COLUMN is_active INTEGER NOT NULL DEFAULT 1;", cn)
                cmd.ExecuteNonQuery()
            End Using
        End If

        ' 3) Indici utili
        Using cmd As New SQLite.SQLiteCommand("
CREATE INDEX IF NOT EXISTS ix_pt_taglio_pid
ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

        Using cmd As New SQLite.SQLiteCommand("
CREATE INDEX IF NOT EXISTS ix_pt_taglio_origine
ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id, origine_id);", cn)
            cmd.ExecuteNonQuery()
        End Using

        Using cmd As New SQLite.SQLiteCommand("
CREATE INDEX IF NOT EXISTS ix_pt_taglio_rif
ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id, rif);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 4) (facoltativo ma utile) indice per caricare solo attivi più veloce
        Using cmd As New SQLite.SQLiteCommand("
CREATE INDEX IF NOT EXISTS ix_pt_taglio_active
ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id, is_active);", cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 5) ✅ UNIQUE INDEX fondamentale: profilo_tecnico_id + ordine
        '    Serve per ON CONFLICT(profilo_tecnico_id, ordine) -> UPSERT stabile
        Using cmd As New SQLite.SQLiteCommand("
CREATE UNIQUE INDEX IF NOT EXISTS ux_pt_taglio_profilo_ordine
ON ProfiliTecnici_ComposizioneTaglio(profilo_tecnico_id, ordine);", cn)
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Private Sub SalvaComponentiTaglio(profiloTecnicoId As Integer)

        If profiloTecnicoId <= 0 Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            AssicuraTabellaProfiliTecnici_ComposizioneTaglio(cn)

            Using tr = cn.BeginTransaction()

                '========================================================
                ' 1) Leggo tutti gli ORDINI attualmente presenti in griglia
                '========================================================
                Dim ordiniInGriglia As New List(Of Integer)

                For Each r As DataGridViewRow In dtComponentiTaglio.Rows
                    If r Is Nothing OrElse r.IsNewRow Then Continue For

                    Dim ord As Integer = 0
                    Integer.TryParse(r.Cells("colOrdine").Value.ToString(), ord)

                    If ord > 0 Then ordiniInGriglia.Add(ord)
                Next

                '========================================================
                ' 2) Soft-delete:
                '    disattivo nel DB le righe che NON sono più in griglia
                '========================================================
                If ordiniInGriglia.Count = 0 Then

                    ' griglia vuota → disattivo tutto
                    Using cmdOff As New SQLiteCommand(
                    "UPDATE ProfiliTecnici_ComposizioneTaglio 
                     SET is_active=0 
                     WHERE profilo_tecnico_id=@pid;", cn, tr)

                        cmdOff.Parameters.AddWithValue("@pid", profiloTecnicoId)
                        cmdOff.ExecuteNonQuery()
                    End Using

                Else

                    ' disattivo solo gli ordini che non esistono più
                    Dim inParams As New List(Of String)

                    Using cmdOff As New SQLiteCommand("", cn, tr)
                        cmdOff.Parameters.AddWithValue("@pid", profiloTecnicoId)

                        For i As Integer = 0 To ordiniInGriglia.Count - 1
                            Dim p As String = "@o" & i
                            inParams.Add(p)
                            cmdOff.Parameters.AddWithValue(p, ordiniInGriglia(i))
                        Next

                        cmdOff.CommandText =
                    $"UPDATE ProfiliTecnici_ComposizioneTaglio
                      SET is_active=0
                      WHERE profilo_tecnico_id=@pid
                        AND ordine NOT IN ({String.Join(",", inParams)});"

                        cmdOff.ExecuteNonQuery()
                    End Using

                End If

                '========================================================
                ' 3) UPSERT: aggiorno o inserisco righe presenti in griglia
                '========================================================
                Dim sqlUp As String =
"INSERT INTO ProfiliTecnici_ComposizioneTaglio
 (profilo_tecnico_id, ordine, rif, profilo_base_id,
  codice, descrizione, cutgroup, origine_id,
  regole_ids, quantita, is_active)
 VALUES
 (@pid,@ord,@rif,@pbid,@cod,@des,@cut,@orig,@reg,@qta,1)

 ON CONFLICT(profilo_tecnico_id, ordine)
 DO UPDATE SET
    rif            = excluded.rif,
    profilo_base_id= excluded.profilo_base_id,
    codice         = excluded.codice,
    descrizione    = excluded.descrizione,
    cutgroup       = excluded.cutgroup,
    origine_id     = excluded.origine_id,
    regole_ids     = excluded.regole_ids,
    quantita       = excluded.quantita,
    is_active      = 1;"

                Dim origineCorrente As Integer = 0

                Using cmd As New SQLiteCommand(sqlUp, cn, tr)

                    For Each r As DataGridViewRow In dtComponentiTaglio.Rows
                        If r Is Nothing OrElse r.IsNewRow Then Continue For

                        Dim ordine As Integer = Convert.ToInt32(r.Cells("colOrdine").Value)
                        Dim rif As String = r.Cells("colTipo").Value.ToString().Trim().ToUpper()

                        Dim pbid As Integer = Convert.ToInt32(r.Cells("colCompId").Value)

                        Dim codice As String = r.Cells("colCodice").Value.ToString().Trim()
                        Dim descr As String = r.Cells("colDescrizione").Value.ToString().Trim()

                        Dim qta As Double = Convert.ToDouble(r.Cells("colQuantita").Value)

                        Dim cut As Integer = GruppoTaglioToInt(r.Cells("colGruppoTaglio").Value.ToString())

                        Dim reg As String = ""
                        If dtComponentiTaglio.Columns.Contains("colRegoleIds") Then
                            reg = Convert.ToString(r.Cells("colRegoleIds").Value).Trim()
                        End If

                        ' origine incrementa solo quando PADRE
                        If rif = "PADRE" Then origineCorrente += 1
                        If origineCorrente <= 0 Then origineCorrente = 1

                        cmd.Parameters.Clear()
                        cmd.Parameters.AddWithValue("@pid", profiloTecnicoId)
                        cmd.Parameters.AddWithValue("@ord", ordine)
                        cmd.Parameters.AddWithValue("@rif", rif)
                        cmd.Parameters.AddWithValue("@pbid", pbid)
                        cmd.Parameters.AddWithValue("@cod", codice)
                        cmd.Parameters.AddWithValue("@des", descr)
                        cmd.Parameters.AddWithValue("@cut", cut)
                        cmd.Parameters.AddWithValue("@orig", origineCorrente)
                        cmd.Parameters.AddWithValue("@reg", reg)
                        cmd.Parameters.AddWithValue("@qta", qta)

                        cmd.ExecuteNonQuery()
                    Next

                End Using

                tr.Commit()
            End Using

        End Using

    End Sub
    '========================================================
    ' STEP 6 — Aggiorna colTaglioId in dtComponentiTaglio
    ' (dopo UPSERT) usando (profilo_tecnico_id + ordine)
    '========================================================
    Private Sub AggiornaTaglioIdInGriglia(profiloTecnicoId As Integer)

        If profiloTecnicoId <= 0 Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If Not dtComponentiTaglio.Columns.Contains("colTaglioId") Then Exit Sub
        If Not dtComponentiTaglio.Columns.Contains("colOrdine") Then Exit Sub

        Dim map As New Dictionary(Of Integer, Integer) ' ordine -> taglio_id

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
"SELECT ordine, id
 FROM ProfiliTecnici_ComposizioneTaglio
 WHERE profilo_tecnico_id=@pid
   AND is_active=1;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@pid", profiloTecnicoId)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim ord As Integer = Convert.ToInt32(rd("ordine"))
                        Dim tid As Integer = Convert.ToInt32(rd("id"))
                        map(ord) = tid
                    End While
                End Using
            End Using
        End Using

        ' scrivo i taglio_id nella griglia
        For Each r As DataGridViewRow In dtComponentiTaglio.Rows
            If r Is Nothing OrElse r.IsNewRow Then Continue For

            Dim ord As Integer = 0
            Integer.TryParse(Convert.ToString(r.Cells("colOrdine").Value), ord)
            If ord <= 0 Then Continue For

            If map.ContainsKey(ord) Then
                r.Cells("colTaglioId").Value = map(ord)
            End If
        Next

    End Sub


    Private Function GruppoTaglioToInt(s As String) As Integer

        If String.IsNullOrWhiteSpace(s) Then Return 1

        s = s.Trim().ToUpper()

        ' accetta: "GRUPPO 01" ... "GRUPPO 05"
        Dim digits As String = New String(s.Where(Function(ch) Char.IsDigit(ch)).ToArray())

        Dim n As Integer = 1
        If Integer.TryParse(digits, n) Then
            If n >= 1 AndAlso n <= 5 Then Return n
        End If

        Return 1

    End Function

    Private Sub tsbSalvacomp_Click(sender As Object, e As EventArgs) Handles tsbSalvacomp.Click

        If _profiloId <= 0 Then
            MessageBox.Show("Seleziona prima un profilo tecnico.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' ✅ Salva SOLO la griglia Componenti/Taglio (ProfiliTecnici_ComposizioneTaglio)
        SalvaComponentiTaglio(_profiloId)

        MessageBox.Show("Componenti/Taglio salvati.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub



    Private Function RicavaIdProfiloBaseCorrente() As Integer

        ' Se tu hai già questo valore da qualche parte (variabile o textbox),
        ' qui possiamo semplicemente "Return _idProfiloBase"

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
            "SELECT profilo_base_id " &
            "FROM ProfiliTecnici " &
            "WHERE id = @id"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", _profiloId)

                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse IsDBNull(obj) Then Return 0

                Dim idProfiloBase As Integer = 0
                Integer.TryParse(obj.ToString(), idProfiloBase)
                Return idProfiloBase
            End Using
        End Using

    End Function
    Private Function RicavaIdProfiloBasePadreDaComposizioneTaglio(profiloTecnicoId As Integer) As Integer
        If profiloTecnicoId <= 0 Then Return 0

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            Dim sql As String =
            "SELECT profilo_base_id " &
            "FROM ProfiliTecnici_ComposizioneTaglio " &
            "WHERE profilo_tecnico_id = @pt " &
            "  AND UPPER(IFNULL(rif,'')) = 'PADRE' " &
            "ORDER BY ordine " &
            "LIMIT 1;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@pt", profiloTecnicoId)

                Dim obj = cmd.ExecuteScalar()
                If obj Is Nothing OrElse IsDBNull(obj) Then Return 0

                Dim id As Integer = 0
                Integer.TryParse(obj.ToString(), id)
                Return id
            End Using
        End Using
    End Function
    Private Sub CaricaComponentiTaglio(profiloTecnicoId As Integer)

        If dtComponentiTaglio Is Nothing Then Exit Sub

        ' Se mancano colonne, inizializzo ora
        If dtComponentiTaglio.Columns.Count = 0 Then
            InizializzaDtComponentiTaglio()
        End If

        dtComponentiTaglio.Rows.Clear()
        _groupKeyCorrente = ""

        If profiloTecnicoId <= 0 Then Exit Sub

        Try
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()

                AssicuraTabellaProfiliTecnici_ComposizioneTaglio(cn)

                ' ✅ STEP 4: aggiunto filtro is_active=1
                Dim sql As String =
"SELECT
    id,
    ordine,
    rif,
    profilo_base_id,
    IFNULL(codice,'') AS codice,
    IFNULL(descrizione,'') AS descrizione,
    IFNULL(cutgroup,1) AS cutgroup,
    IFNULL(origine_id,0) AS origine_id,
    IFNULL(regole_ids,'') AS regole_ids,
    IFNULL(quantita,1) AS quantita
FROM ProfiliTecnici_ComposizioneTaglio
WHERE profilo_tecnico_id = @pid
  AND IFNULL(is_active,1) = 1
ORDER BY origine_id, ordine;"

                Using cmd As New SQLiteCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@pid", profiloTecnicoId)

                    Using rd = cmd.ExecuteReader()

                        Dim lastOrigine As Integer = -1

                        While rd.Read()

                            ' ✅ ID AUTOINCREMENT della riga di taglio (stabile)
                            Dim taglioId As Integer = Convert.ToInt32(rd("id"))

                            Dim ordine As Integer = Convert.ToInt32(rd("ordine"))
                            Dim rif As String = Convert.ToString(rd("rif")).Trim().ToUpper() ' PADRE/FIGLIO
                            Dim pbid As Integer = Convert.ToInt32(rd("profilo_base_id"))
                            Dim codice As String = Convert.ToString(rd("codice")).Trim()
                            Dim descr As String = Convert.ToString(rd("descrizione")).Trim()

                            Dim cut As Integer = 1
                            If Not IsDBNull(rd("cutgroup")) Then cut = Convert.ToInt32(rd("cutgroup"))
                            If cut < 1 OrElse cut > 5 Then cut = 1

                            Dim origineId As Integer = 0
                            If Not IsDBNull(rd("origine_id")) Then origineId = Convert.ToInt32(rd("origine_id"))

                            Dim reg As String = Convert.ToString(rd("regole_ids")).Trim()

                            Dim qta As Double = 1
                            If Not IsDBNull(rd("quantita")) Then qta = Convert.ToDouble(rd("quantita"))
                            If qta <= 0 Then qta = 1

                            ' --- GroupKey della griglia: 1 groupKey per ogni origine_id
                            If origineId <> lastOrigine Then
                                _groupKeyCorrente = "ORIG_" & origineId.ToString()
                                lastOrigine = origineId
                            End If

                            Dim aggiungoPadre As Boolean = (rif = "PADRE")

                            Dim idx As Integer = dtComponentiTaglio.Rows.Add()
                            With dtComponentiTaglio.Rows(idx)

                                ' ✅ salva l'ID della riga taglio (servirà per KV)
                                If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
                                    .Cells("colTaglioId").Value = taglioId
                                End If

                                .Cells("colOrdine").Value = ordine
                                .Cells("colGroupKey").Value = _groupKeyCorrente
                                .Cells("colIsPadre").Value = aggiungoPadre

                                ' NB: questo rimane l'id profilo base selezionato (NON è l'id taglio)
                                .Cells("colCompId").Value = pbid

                                .Cells("colTipo").Value = If(aggiungoPadre, "PADRE", "FIGLIO")
                                .Cells("colCodice").Value = codice
                                .Cells("colDescrizione").Value = descr
                                .Cells("colQuantita").Value = qta

                                ' Combo Gruppo Taglio (testo)
                                If dtComponentiTaglio.Columns.Contains("colGruppoTaglio") Then
                                    .Cells("colGruppoTaglio").Value = GruppoTaglioToString(cut)
                                End If

                                .Cells("colRegoleIds").Value = reg
                                .Cells("colRegole").Value = $"{ContaIdDaStringa(reg)} regole"
                            End With

                        End While
                    End Using
                End Using
            End Using

            ' (opzionale) se vuoi sistemare ordine 1..N anche dopo load
            'RinumeraOrdineComponentiTaglio()

        Catch ex As Exception
            MessageBox.Show("Errore CaricaComponentiTaglio: " & ex.Message,
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    Private Function GruppoTaglioToString(n As Integer) As String
        If n < 1 OrElse n > 5 Then n = 1
        Return "GRUPPO " & n.ToString("00")
    End Function
    Private Sub CaricaUCInOgniTab()

        For Each pagina As TabPage In TabTaglioComponenti.TabPages

            ' Pulisce eventuali controlli già presenti nella tab
            pagina.Controls.Clear()

            ' Crea una nuova copia del template
            Dim uc As New UC_TaglioComponenti()
            uc.Dock = DockStyle.Fill

            ' Aggiunge il controllo alla tab
            pagina.Controls.Add(uc)

        Next

    End Sub
    ' ✅ Ritorna la copia UC_TaglioComponenti presente nella tab selezionata
    Private Function GetUCcorrente() As UC_TaglioComponenti

        If TabTaglioComponenti.SelectedTab Is Nothing Then Return Nothing

        For Each ctrl As Control In TabTaglioComponenti.SelectedTab.Controls
            If TypeOf ctrl Is UC_TaglioComponenti Then
                Return DirectCast(ctrl, UC_TaglioComponenti)
            End If
        Next

        Return Nothing

    End Function
    Private Sub SalvaDatiUCcorrente()
        If idCorrente = -1 Then Exit Sub

        Dim uc As UC_TaglioComponenti = GetUCcorrente()
        If uc Is Nothing Then Exit Sub

        ' ✅ La UC deve restituire una mappa chiave/valore dei campi
        datiPerId(idCorrente) = uc.EstraiDati()
    End Sub

    Private Sub CaricaDatiUCperId(id As Integer)
        Dim uc As UC_TaglioComponenti = GetUCcorrente()
        If uc Is Nothing Then Exit Sub

        If datiPerId.ContainsKey(id) Then
            uc.ApplicaDati(datiPerId(id))
        Else
            uc.SvuotaCampi() ' prima volta: vuoto, inserisci tu
        End If
    End Sub
    Private Sub SalvaDatiTabCorrente()

        If compIdCorrente = -1 Then Exit Sub

        Dim uc As UC_TaglioComponenti = GetUCcorrente()
        If uc Is Nothing Then Exit Sub

        ' ✅ prende i valori correnti dalla UC e li salva
        datiPerCompId(compIdCorrente) = uc.EstraiDati()

    End Sub



    Private Sub CaricaDatiPerCompId(compId As Integer)

        Dim uc As UC_TaglioComponenti = GetUCcorrente()
        If uc Is Nothing Then Exit Sub

        If datiPerCompId.ContainsKey(compId) Then
            ' ✅ dati già inseriti prima → ricarico
            uc.ApplicaDati(datiPerCompId(compId))
        Else
            ' ✅ prima volta → vuoto (compili tu)
            uc.SvuotaCampi()
        End If

    End Sub


    Private Sub TabTaglioComponenti_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles TabTaglioComponenti.SelectedIndexChanged

        If bloccaSync Then Exit Sub
        If TabTaglioComponenti.SelectedTab Is Nothing Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub

        '===========================
        ' Codice della tab attuale
        '===========================
        Dim codiceTab As String = TabTaglioComponenti.SelectedTab.Text.Trim()
        If codiceTab = "" Then Exit Sub

        '===========================
        ' Cerco la riga corrispondente nella griglia
        '===========================
        For Each r As DataGridViewRow In dtComponentiTaglio.Rows

            If r Is Nothing OrElse r.IsNewRow Then Continue For

            Dim codiceRiga As String =
            Convert.ToString(r.Cells("colCodice").Value).Trim()

            If codiceRiga.Equals(codiceTab, StringComparison.OrdinalIgnoreCase) Then

                bloccaSync = True

                Try
                    '✅ Seleziono riga in griglia
                    dtComponentiTaglio.ClearSelection()
                    r.Selected = True
                    dtComponentiTaglio.CurrentCell = r.Cells("colCodice")

                    '✅ Leggo TaglioId reale
                    Dim taglioIdCorrente As Integer =
                    Convert.ToInt32(r.Cells("colTaglioId").Value)

                    '✅ Carico dati dal DB
                    Dim dati As Dictionary(Of String, String) =
                    CaricaTaglioSetup(taglioIdCorrente)

                    '✅ Applico dati nella UC
                    Dim uc As UC_TaglioComponenti = GetUCcorrente()
                    If uc Is Nothing Then Exit Sub

                    If dati.Count > 0 Then
                        uc.ApplicaDati(dati)
                    Else
                        uc.SvuotaCampi()
                    End If

                Finally
                    bloccaSync = False
                End Try

                Exit For
            End If

        Next

    End Sub





    Private Sub SalvaTaglioSetup(taglioId As Integer, dati As Dictionary(Of String, String))

        If taglioId <= 0 Then Exit Sub
        If dati Is Nothing Then Exit Sub

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            AssicuraTabellaProfiliTecnici_ComposizioneTaglioSetup(cn)

            Using tr = cn.BeginTransaction()

                ' ✅ cancella solo i KV di QUEL taglioId
                Using cmdDel As New SQLiteCommand(
$"DELETE FROM {TBL_SETUP} WHERE taglio_id=@tid;", cn, tr)

                    cmdDel.Parameters.AddWithValue("@tid", taglioId)
                    cmdDel.ExecuteNonQuery()
                End Using

                Dim sqlIns As String =
$"INSERT INTO {TBL_SETUP} (taglio_id, chiave, valore)
  VALUES (@tid, @k, @v);"

                Using cmd As New SQLiteCommand(sqlIns, cn, tr)

                    For Each kv In dati
                        cmd.Parameters.Clear()
                        cmd.Parameters.AddWithValue("@tid", taglioId)
                        cmd.Parameters.AddWithValue("@k", kv.Key)
                        cmd.Parameters.AddWithValue("@v", If(kv.Value, ""))
                        cmd.ExecuteNonQuery()
                    Next

                End Using

                tr.Commit()
            End Using
        End Using

    End Sub





    '========================================================
    ' CaricaTaglioSetup
    ' - Legge i KV dalla tabella di setup usando TAGLIO_ID
    '========================================================
    Private Function CaricaTaglioSetup(taglioId As Integer) As Dictionary(Of String, String)

        Dim dati As New Dictionary(Of String, String)
        If taglioId <= 0 Then Return dati

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            AssicuraTabellaProfiliTecnici_ComposizioneTaglioSetup(cn)

            Dim sql As String =
$"SELECT chiave, valore
  FROM {TBL_SETUP}
  WHERE taglio_id=@tid;"

            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddWithValue("@tid", taglioId)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Dim k As String = Convert.ToString(rd("chiave")).Trim()
                        Dim v As String = Convert.ToString(rd("valore"))
                        If k <> "" Then dati(k) = v
                    End While
                End Using
            End Using
        End Using

        Return dati
    End Function

    Private Function GetTaglioIdCorrenteDaGriglia() As Integer
        If dtComponentiTaglio Is Nothing OrElse dtComponentiTaglio.CurrentRow Is Nothing Then Return 0
        If Not dtComponentiTaglio.Columns.Contains("colTaglioId") Then Return 0

        Dim obj = dtComponentiTaglio.CurrentRow.Cells("colTaglioId").Value
        Dim id As Integer = 0
        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then Integer.TryParse(obj.ToString(), id)
        Return id
    End Function

    Private Sub SalvaSetupUCcorrenteSuDb()

        Dim taglioId As Integer = GetTaglioIdCorrenteDaGriglia()

        ' ✅ BLOCCO DI SICUREZZA
        If taglioId <= 0 Then
            MessageBox.Show(
            "Questa riga non è ancora salvata." & vbCrLf &
            "Premi prima 'Salva Tutto Taglio' per generare il TaglioId.",
            "Attenzione",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim uc As UC_TaglioComponenti = GetUCcorrente()
        If uc Is Nothing Then Exit Sub

        Dim dati As Dictionary(Of String, String) = uc.EstraiDati()

        ' ✅ Salvataggio sicuro con ID valido
        SalvaTaglioSetup(taglioId, dati)

    End Sub

    Private Sub CaricaSetupUCdaDb(taglioId As Integer)

        Dim uc As UC_TaglioComponenti = GetUCcorrente()
        If uc Is Nothing Then Exit Sub

        Dim dati As Dictionary(Of String, String) = CaricaTaglioSetup(taglioId)

        If dati.Count > 0 Then
            uc.ApplicaDati(dati)
        Else
            uc.SvuotaCampi()
        End If
    End Sub





    Private Sub btnSalvaTuttoTaglio_Click(sender As Object, e As EventArgs) Handles btnSalvaTuttoTaglio.Click

        If _profiloId <= 0 Then
            MessageBox.Show("Seleziona prima un profilo tecnico.", "Info",
            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' 1) salva la griglia Componenti/Taglio (UPSERT)
        SalvaComponentiTaglio(_profiloId)

        ' ✅ 1.1) aggiorna subito i TaglioId in griglia (le righe nuove erano a 0)
        AggiornaTaglioIdInGriglia(_profiloId)


        ' 2) ora posso salvare la UC (ha taglio_id valido)
        SalvaSetupUCcorrenteSuDb()

        ' 3) salva anche nella tabella ProfiliTecnici_Composizione
        SalvaComposizioneGenerale(_profiloId)

        ' 4) ricarica TUTTO (griglia + tabs + UC)
        RicaricaTaglioCompleto()

        MessageBox.Show("Salvato tutto (griglia + tab).", "OK",
        MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub


    Private Sub RicaricaTaglioCompleto()

        bloccaSync = True
        Try
            ' ricarico griglia dal DB
            CaricaComponentiTaglio(_profiloId)

            ' riallineo le tab in base alla griglia
            SincronizzaTabsConGriglia()

            ' se c’è una selezione, ricarico setup
            If dtComponentiTaglio.Rows.Count > 0 Then
                Dim r = dtComponentiTaglio.Rows(0)
                If r IsNot Nothing AndAlso Not r.IsNewRow Then

                    ' ✅ prima scelta: TaglioId (ID AUTOINCREMENT reale)
                    Dim taglioId As Integer = 0
                    If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
                        Dim obj = r.Cells("colTaglioId").Value
                        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                            Integer.TryParse(obj.ToString(), taglioId)
                        End If
                    End If

                    ' fallback (solo se non hai ancora TaglioId)
                    If taglioId <= 0 Then
                        compIdCorrente = Convert.ToInt32(r.Cells("colCompId").Value)
                        CaricaSetupUCdaDb(compIdCorrente)
                    Else
                        ' ✅ Carica setup legato alla riga di taglio
                        CaricaSetupUCdaDb(taglioId)
                    End If

                End If
            End If

        Finally
            bloccaSync = False
        End Try

    End Sub

    Private Sub SincronizzaTabsConGriglia()

        If TabTaglioComponenti Is Nothing Then Exit Sub

        ' prendo tutti i codici presenti in griglia
        Dim codici As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        For Each r As DataGridViewRow In dtComponentiTaglio.Rows
            If r Is Nothing OrElse r.IsNewRow Then Continue For
            Dim c As String = Convert.ToString(r.Cells("colCodice").Value).Trim()
            If c <> "" Then codici.Add(c)
        Next

        ' 1) rimuovo tabs che non esistono più in griglia
        For i As Integer = TabTaglioComponenti.TabPages.Count - 1 To 0 Step -1
            Dim tp = TabTaglioComponenti.TabPages(i)
            If Not codici.Contains(tp.Text.Trim()) Then
                TabTaglioComponenti.TabPages.RemoveAt(i)
            End If
        Next

        ' 2) aggiungo tabs mancanti
        For Each codice In codici
            Dim esiste As Boolean = False
            For Each tp As TabPage In TabTaglioComponenti.TabPages
                If tp.Text.Trim().Equals(codice, StringComparison.OrdinalIgnoreCase) Then
                    esiste = True : Exit For
                End If
            Next

            If Not esiste Then
                Dim tpNew As New TabPage(codice)
                Dim uc As New UC_TaglioComponenti()
                uc.Dock = DockStyle.Fill
                tpNew.Controls.Add(uc)
                TabTaglioComponenti.TabPages.Add(tpNew)
            End If
        Next

    End Sub
    '========================================================
    ' STEP 1 — Elimina dal DB i dati Setup della UC per compId
    '========================================================
    '========================================================
    ' STEP 1 — Elimina dal DB i dati Setup della UC per compId
    '========================================================
    '========================================================
    ' Cancella dal DB tutti i dati setup della UC per comp_id
    '========================================================
    Private Sub CancellaSetupTaglio(taglioId As Integer)

        If taglioId <= 0 Then Exit Sub

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            AssicuraTabellaProfiliTecnici_ComposizioneTaglioSetup(cn)

            Using cmd As New SQLiteCommand(
            $"DELETE FROM {TBL_SETUP} WHERE taglio_id=@tid;", cn)

                cmd.Parameters.AddWithValue("@tid", taglioId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub


    '========================================================
    ' STEP 1 — Tabella RegoleTaglio (semplice)
    '========================================================
    Private Sub AssicuraTabellaRegoleTaglio(cn As SQLiteConnection)

        If cn Is Nothing Then Exit Sub
        If cn.State <> ConnectionState.Open Then cn.Open()

        ' 1) Creo tabella se non esiste
        Dim sql As String =
"CREATE TABLE IF NOT EXISTS RegoleTaglio (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nome TEXT NOT NULL,
    descrizione TEXT,
    attiva INTEGER NOT NULL DEFAULT 1,
    ordine INTEGER NOT NULL DEFAULT 1
);"

        Using cmd As New SQLiteCommand(sql, cn)
            cmd.ExecuteNonQuery()
        End Using

        ' 2) Inserisco le 3 regole base solo se mancano
        Using cmdIns As New SQLiteCommand(
"INSERT OR IGNORE INTO RegoleTaglio (id, nome, descrizione, ordine) VALUES
(1, 'NON CAMBIA NIENTE', 'Nessuna modifica sugli angoli', 1),
(2, 'CAMBIA 45 → 90', 'Se il padre è 45°, il figlio diventa 90°', 2),
(3, 'CAMBIA 90 → 45', 'Se il padre è 90°, il figlio diventa 45°', 3);", cn)

            cmdIns.ExecuteNonQuery()
        End Using

    End Sub
    Private Sub ApplicaSelezioneRigaComponentiTaglio(rowIndex As Integer)

        If bloccaSync Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If rowIndex < 0 OrElse rowIndex >= dtComponentiTaglio.Rows.Count Then Exit Sub
        If dtComponentiTaglio.Rows(rowIndex).IsNewRow Then Exit Sub



        ' ✅ 2) Prendo il nuovo compId selezionato
        Dim nuovoCompId As Integer =
        Convert.ToInt32(dtComponentiTaglio.Rows(rowIndex).Cells("colCompId").Value)

        ' ✅ Attiva tab corrispondente al codice
        Dim codice As String =
        Convert.ToString(dtComponentiTaglio.Rows(rowIndex).Cells("colCodice").Value).Trim()

        Try
            bloccaSync = True

            For Each tab As TabPage In TabTaglioComponenti.TabPages
                If tab.Text.Trim().Equals(codice, StringComparison.OrdinalIgnoreCase) Then
                    TabTaglioComponenti.SelectedTab = tab
                    Exit For
                End If
            Next

        Finally
            bloccaSync = False
        End Try

        ' ✅ 3) Aggiorno compId corrente e ricarico i dati da DB
        compIdCorrente = nuovoCompId
        CaricaSetupUCdaDb(compIdCorrente)

    End Sub

    Private Sub SelezionaRigaComponentiTaglio(rowIndex As Integer)

        If bloccaSync Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If TabTaglioComponenti Is Nothing Then Exit Sub

        If rowIndex < 0 OrElse rowIndex >= dtComponentiTaglio.Rows.Count Then Exit Sub
        If dtComponentiTaglio.Rows(rowIndex).IsNewRow Then Exit Sub

        ' ✅ Salva UC attuale prima di cambiare
        'SalvaSetupUCcorrenteSuDb()

        ' ✅ nuovo compId
        Dim nuovoCompId As Integer =
        Convert.ToInt32(dtComponentiTaglio.Rows(rowIndex).Cells("colCompId").Value)

        ' ✅ codice per tab
        Dim codice As String =
        Convert.ToString(dtComponentiTaglio.Rows(rowIndex).Cells("colCodice").Value).Trim()

        Try
            bloccaSync = True

            For Each tab As TabPage In TabTaglioComponenti.TabPages
                If tab.Text.Trim().Equals(codice, StringComparison.OrdinalIgnoreCase) Then
                    TabTaglioComponenti.SelectedTab = tab
                    Exit For
                End If
            Next

        Finally
            bloccaSync = False
        End Try

        ' ✅ ricarico setup
        compIdCorrente = nuovoCompId
        CaricaSetupUCdaDb(compIdCorrente)

    End Sub
    Private Sub AttivaRigaComponentiTaglio(rowIndex As Integer)

        If bloccaSync Then Exit Sub
        If dtComponentiTaglio Is Nothing Then Exit Sub
        If TabTaglioComponenti Is Nothing Then Exit Sub

        If rowIndex < 0 Then Exit Sub
        If rowIndex >= dtComponentiTaglio.Rows.Count Then Exit Sub
        If dtComponentiTaglio.Rows(rowIndex).IsNewRow Then Exit Sub

        ' ✅ 1) Salva la UC attuale prima di cambiare riga/tab
        'SalvaSetupUCcorrenteSuDb()

        ' ✅ 2) nuovo compId
        Dim nuovoCompId As Integer =
        Convert.ToInt32(dtComponentiTaglio.Rows(rowIndex).Cells("colCompId").Value)

        ' ✅ 3) codice per attivare la tab
        Dim codice As String =
        Convert.ToString(dtComponentiTaglio.Rows(rowIndex).Cells("colCodice").Value).Trim()

        Try
            bloccaSync = True

            For Each tab As TabPage In TabTaglioComponenti.TabPages
                If tab.Text.Trim().Equals(codice, StringComparison.OrdinalIgnoreCase) Then
                    TabTaglioComponenti.SelectedTab = tab
                    Exit For
                End If
            Next

        Finally
            bloccaSync = False
        End Try

        ' ✅ 4) ricarico setup usando TAGLIO_ID (ID reale della riga taglio)
        Dim taglioId As Integer = 0
        If dtComponentiTaglio.Columns.Contains("colTaglioId") Then
            Dim obj = dtComponentiTaglio.Rows(rowIndex).Cells("colTaglioId").Value
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then Integer.TryParse(obj.ToString(), taglioId)
        End If

        If taglioId > 0 Then
            CaricaSetupUCdaDb(taglioId)
        Else
            ' riga non salvata ancora → svuoto
            Dim ucTmp As UC_TaglioComponenti = GetUCcorrente()
            If ucTmp IsNot Nothing Then ucTmp.SvuotaCampi()
        End If


    End Sub

    Private Sub btnElimina_Click(sender As Object, e As EventArgs) Handles btnElimina.Click

        '------------------------------------------------------------
        ' Disattiva (soft delete) il profilo selezionato nella griglia:
        ' aggiorna ProfiliTecnici.attivo = 0 invece di cancellare il record
        '------------------------------------------------------------

        Try
            ' Controllo: deve esserci una riga selezionata
            If dtLista Is Nothing OrElse dtLista.CurrentRow Is Nothing Then
                MessageBox.Show("Seleziona un profilo dalla lista.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Recupero ID dalla riga selezionata (serve che la colonna si chiami "id" oppure "ID")
            Dim idObj As Object = Nothing
            If dtLista.Columns.Contains("id") Then
                idObj = dtLista.CurrentRow.Cells("id").Value
            ElseIf dtLista.Columns.Contains("ID") Then
                idObj = dtLista.CurrentRow.Cells("ID").Value
            Else
                MessageBox.Show("Colonna ID non trovata nella griglia.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If idObj Is Nothing OrElse IsDBNull(idObj) OrElse Not Integer.TryParse(idObj.ToString(), Nothing) Then
                MessageBox.Show("ID non valido nella riga selezionata.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim profiloId As Integer = CInt(idObj)

            ' Conferma utente
            Dim ris = MessageBox.Show("Vuoi DISATTIVARE questo profilo? (attivo = 0)", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If ris <> DialogResult.Yes Then Exit Sub

            ' Aggiornamento DB: attivo = 0
            Using cn As New SQLiteConnection(GetConnString())
                cn.Open()
                Using tr = cn.BeginTransaction()

                    Dim sql As String = "UPDATE ProfiliTecnici SET attivo = 0 WHERE id = @id;"
                    Using cmd As New SQLiteCommand(sql, cn, tr)
                        cmd.Parameters.AddWithValue("@id", profiloId)
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                End Using
            End Using

            ' Ricarico la lista per far sparire (o aggiornare) la riga
            CaricaListaProfili()

            MessageBox.Show("Profilo disattivato correttamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore disattivazione profilo: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub SalvaComposizioneGenerale(profiloId As Integer)

        Using cn As New SQLiteConnection(GetConnString())
            cn.Open()

            AssicuraTabellaComposizione(cn)

            Using tr = cn.BeginTransaction()

                ' 1) Cancella vecchie righe
                Using cmdDel As New SQLiteCommand(
                "DELETE FROM ProfiliTecnici_Composizione WHERE profilo_tecnico_id=@id;", cn, tr)
                    cmdDel.Parameters.AddWithValue("@id", profiloId)
                    cmdDel.ExecuteNonQuery()
                End Using

                ' 2) Inserisce nuove righe
                Dim sqlIns As String =
            "INSERT INTO ProfiliTecnici_Composizione
             (profilo_tecnico_id, ordine, origine, origine_id,
              codice, descrizione, quantita, unita, is_lavorato, note)
             VALUES
             (@pid,@ord,@orig,@oid,@cod,@des,@qta,@um,@lav,@note);"

                Using cmd As New SQLiteCommand(sqlIns, cn, tr)

                    Dim ordine As Integer = 1

                    ' Esempio: righe da dtComponentiTaglio
                    For Each r As DataGridViewRow In dtComponentiTaglio.Rows

                        If r Is Nothing OrElse r.IsNewRow Then Continue For

                        cmd.Parameters.Clear()
                        cmd.Parameters.AddWithValue("@pid", profiloId)
                        cmd.Parameters.AddWithValue("@ord", ordine)

                        cmd.Parameters.AddWithValue("@orig", "PROFILI_BASE")
                        cmd.Parameters.AddWithValue("@oid", Convert.ToInt32(r.Cells("colCompId").Value))

                        cmd.Parameters.AddWithValue("@cod", r.Cells("colCodice").Value.ToString())
                        cmd.Parameters.AddWithValue("@des", r.Cells("colDescrizione").Value.ToString())

                        cmd.Parameters.AddWithValue("@qta", Convert.ToDouble(r.Cells("colQuantita").Value))
                        cmd.Parameters.AddWithValue("@um", "pz")

                        cmd.Parameters.AddWithValue("@lav", 0)
                        cmd.Parameters.AddWithValue("@note", "")

                        cmd.ExecuteNonQuery()

                        ordine += 1
                    Next

                End Using

                tr.Commit()
            End Using

        End Using

    End Sub

    Private Sub chkRiceveProfAccopiatore_CheckedChanged(sender As Object, e As EventArgs) Handles chkRiceveProfAccopiatore.CheckedChanged

    End Sub

    Private Sub tsMP_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles tsMP.ItemClicked

    End Sub
End Class
