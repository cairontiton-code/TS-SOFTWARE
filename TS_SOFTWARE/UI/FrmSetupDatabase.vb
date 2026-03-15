Imports System.IO
Imports System.Data.SQLite
Public Class FrmSetupDatabase

    Private Sub btnScegliCartella_Click(sender As Object, e As EventArgs) Handles btnScegliCartella.Click
        ' Questo pulsante fa scegliere la cartella dove salvare il database.
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Scegli la cartella dove creare il database"

            If fbd.ShowDialog() = DialogResult.OK Then
                ' Nome fisso del file DB (per ora)
                Dim dbPath As String = Path.Combine(fbd.SelectedPath, "TS_SOFTWARE.sqlite")

                ' Mostra il percorso nella TextBox
                txtPercorsoDb.Text = dbPath

                ' Ora possiamo abilitare il pulsante "Crea Database"
                btnCreaDb.Enabled = True
            End If
        End Using
    End Sub

    Private Sub btnCreaDb_Click(sender As Object, e As EventArgs) Handles btnCreaDb.Click
        ' Questo pulsante crea fisicamente il file SQLite e salva il percorso in config.txt.
        Try
            Dim dbPath As String = txtPercorsoDb.Text.Trim()

            If String.IsNullOrWhiteSpace(dbPath) Then
                MessageBox.Show("Seleziona prima una cartella.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim dbGiaEsistente As Boolean = File.Exists(dbPath)

            If dbGiaEsistente Then
                MessageBox.Show("Il database esiste già." & vbCrLf &
                                "Verrà utilizzato quello presente in:" & vbCrLf &
                                dbPath,
                                "Database già esistente",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            Else
                ' Se non esiste, lo creiamo nuovo.
                SQLiteConnection.CreateFile(dbPath)

                ' Inizializza tabelle + seed ruoli + admin
                DatabaseInitializer.InizializzaDatabase(dbPath)

                MessageBox.Show("Database creato e configurato!" & vbCrLf & dbPath,
                                "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            ' Salva SEMPRE il percorso nel file di configurazione (sia nuovo che esistente)
            AppConfig.SalvaPercorsoDb(dbPath)

            ' Apri il Login
            Dim f As New FrmLogin()
            f.Show()

            ' Chiudi questa form
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Errore nella creazione del database:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnScegliArchivi_Click(sender As Object, e As EventArgs) Handles btnScegliArchivi.Click
        ' Selezione cartella archivi tecnici (DXF, BMP, immagini, ecc.)
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Scegli la cartella per gli archivi tecnici (DXF, BMP, immagini)"

            If fbd.ShowDialog() = DialogResult.OK Then
                txtPercorsoArchivi.Text = fbd.SelectedPath
            End If
        End Using
    End Sub

    Private Sub btnConfermaArchivi_Click(sender As Object, e As EventArgs) Handles btnConfermaArchivi.Click
        Try
            Dim archiviPath As String = txtPercorsoArchivi.Text.Trim()

            If String.IsNullOrWhiteSpace(archiviPath) Then
                MessageBox.Show("Seleziona prima la cartella degli archivi.",
                                "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If Not Directory.Exists(archiviPath) Then
                MessageBox.Show("La cartella selezionata non esiste.",
                                "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Salva il percorso nel file di configurazione
            AppConfig.SalvaPercorsoArchivi(archiviPath)

            ' (Opzionale ma consigliato) crea le sottocartelle standard
            Directory.CreateDirectory(Path.Combine(archiviPath, "DXF"))
            Directory.CreateDirectory(Path.Combine(archiviPath, "BMP"))
            Directory.CreateDirectory(Path.Combine(archiviPath, "IMG"))

            MessageBox.Show("Percorso archivi salvato correttamente!" & vbCrLf & archiviPath,
                            "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Errore nel salvataggio archivi:" & vbCrLf & ex.Message,
                            "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
