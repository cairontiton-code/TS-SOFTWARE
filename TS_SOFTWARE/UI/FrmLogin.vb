Option Strict On
Imports System.Data.SQLite

Public Class FrmLogin

    ' =========================
    ' FUNZIONI DI SUPPORTO
    ' =========================

    Private Function GetConnString() As String
        Dim dbPath As String = AppConfig.LeggiPercorsoDb()
        Return $"Data Source={dbPath};Version=3;"
    End Function

    Private Sub SelezionaTuttoSuFocus(sender As Object, e As EventArgs)
        Dim tb As TextBox = TryCast(sender, TextBox)
        If tb IsNot Nothing Then
            tb.SelectAll()
        End If
    End Sub

    ' =========================
    ' EVENTI FORM
    ' =========================

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.KeyPreview = True

        AddHandler txtUsername.Enter, AddressOf SelezionaTuttoSuFocus
        AddHandler txtPin.Enter, AddressOf SelezionaTuttoSuFocus

        txtUsername.Focus()
        txtUsername.SelectAll()

        lblEsito.Text = ""

    End Sub

    Private Sub FrmLogin_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.Enter Then

            If Me.ActiveControl Is txtPin Then
                btnAccedi.PerformClick()
            Else
                Me.SelectNextControl(Me.ActiveControl, True, True, True, True)
            End If

            e.SuppressKeyPress = True
        End If

    End Sub

    ' =========================
    ' LOGIN
    ' =========================

    Private Sub btnAccedi_Click(sender As Object, e As EventArgs) Handles btnAccedi.Click

        Try

            lblEsito.Text = ""

            Dim username As String = txtUsername.Text.Trim()
            Dim pin As String = txtPin.Text.Trim()

            If username = "" OrElse pin = "" Then
                lblEsito.Text = "Inserisci utente e PIN."
                Return
            End If

            If Not AppConfig.DbValido() Then
                lblEsito.Text = "Database non configurato. Esegui prima il setup."
                Return
            End If

            Using conn As New SQLiteConnection(GetConnString())
                conn.Open()

                '=====================================================
                ' 1) Verifica credenziali + recupera ID
                '=====================================================
                Dim sqlLogin As String =
                    "SELECT id " &
                    "FROM Users " &
                    "WHERE username=@u AND pin=@p AND is_active=1;"

                Dim userIdObj As Object

                Using cmd As New SQLiteCommand(sqlLogin, conn)
                    cmd.Parameters.AddWithValue("@u", username)
                    cmd.Parameters.AddWithValue("@p", pin)
                    userIdObj = cmd.ExecuteScalar()
                End Using

                If userIdObj Is Nothing Then
                    lblEsito.Text = "Utente/PIN non validi oppure utente disattivato."
                    Return
                End If

                Dim userId As Integer = Convert.ToInt32(userIdObj)

                '=====================================================
                ' 2) Salva sessione
                '=====================================================
                SessioneUtente.UserId = userId
                SessioneUtente.Username = username

                '=====================================================
                ' 3) Verifica se ADMIN
                '=====================================================
                Dim sqlIsAdmin As String =
                    "SELECT COUNT(*) " &
                    "FROM UserRoles ur " &
                    "JOIN Roles r ON r.id = ur.role_id " &
                    "WHERE ur.user_id=@uid AND r.name='ADMIN';"

                Dim isAdmin As Boolean

                Using cmd As New SQLiteCommand(sqlIsAdmin, conn)
                    cmd.Parameters.AddWithValue("@uid", userId)
                    isAdmin = (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                End Using

                SessioneUtente.IsAdmin = isAdmin

                '=====================================================
                ' 4) Carica ruoli utente
                '=====================================================
                SessioneUtente.Ruoli.Clear()

                Dim sqlRuoli As String =
                    "SELECT r.name " &
                    "FROM UserRoles ur " &
                    "JOIN Roles r ON r.id = ur.role_id " &
                    "WHERE ur.user_id=@uid;"

                Using cmdRuoli As New SQLiteCommand(sqlRuoli, conn)
                    cmdRuoli.Parameters.AddWithValue("@uid", userId)

                    Using rd = cmdRuoli.ExecuteReader()
                        While rd.Read()
                            SessioneUtente.Ruoli.Add(rd.GetString(0).ToUpper())
                        End While
                    End Using
                End Using

            End Using

            '=====================================================
            ' 5) Audit LOGIN (ora con recordId vero)
            '=====================================================
            AuditLogger.Registra(
                azione:="LOGIN",
                modulo:="SISTEMA",
                recordId:=SessioneUtente.UserId,
                dettagli:=$"Accesso riuscito per '{SessioneUtente.Username}'"
            )

            '=====================================================
            ' 6) Apri Home
            '=====================================================
            Dim home As New Form1(True)
            home.Show()

            Me.Close()

        Catch ex As Exception

            MessageBox.Show("Errore login:" & vbCrLf & ex.Message,
                            "Errore",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub

End Class
