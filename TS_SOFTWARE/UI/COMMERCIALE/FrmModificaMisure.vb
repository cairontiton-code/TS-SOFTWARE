Option Strict On

Public Class FrmModificaMisure

    '========================================================
    ' SCOPO:
    ' - ValoreMM viene passato dal chiamante (misura attuale)
    ' - all'apertura lo mettiamo nel TextBox
    ' - quando premi OK lo rileggiamo e lo rimandiamo fuori
    '========================================================
    Public Property ValoreMM As Integer

    Private Sub FrmModificaMisure_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ✅ mostra la misura attuale quando la form si apre
        txtMisura.Text = ValoreMM.ToString()
        txtMisura.SelectAll()
        txtMisura.Focus()
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Dim v As Integer

        ' ✅ valida input
        If Not Integer.TryParse(txtMisura.Text.Trim(), v) OrElse v <= 0 Then
            MessageBox.Show("Inserisci un numero valido (> 0).", "Misura",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMisura.SelectAll()
            txtMisura.Focus()
            Return
        End If

        ValoreMM = v
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub



End Class
