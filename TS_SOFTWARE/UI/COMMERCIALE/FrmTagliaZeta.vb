Option Strict On

Imports System
Imports System.Windows.Forms

Public Class FrmTagliaZeta

    '========================================================
    ' INPUT: quanto vale la Zeta totale (mm)
    '========================================================
    Public Property ZetaTotaleMM As Integer = 0

    '========================================================
    ' OUTPUT: mm selezionati (ritorno al chiamante)
    '========================================================
    Public Property TaglioSelezionatoMM As Integer = 0

    '========================================================
    ' LOAD: riempio combo 0..(ZetaTotale-5) step 5
    '========================================================
    Private Sub FrmTagliaZeta_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbTaglioMM.Items.Clear()

        If ZetaTotaleMM <= 0 Then
            cmbTaglioMM.Enabled = False
            btnOK.Enabled = False
            Return
        End If

        '========================================================
        ' Carico da 0 fino a ZetaTotaleMM compreso
        '========================================================
        For mm As Integer = 0 To ZetaTotaleMM Step 5
            cmbTaglioMM.Items.Add(mm)
        Next

        If cmbTaglioMM.Items.Count > 0 Then
            cmbTaglioMM.SelectedIndex = 0
        End If
    End Sub

    '========================================================
    ' OK: ritorno la misura scelta
    '========================================================
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        If cmbTaglioMM.SelectedItem Is Nothing Then Return

        Dim mm As Integer = 0
        Integer.TryParse(cmbTaglioMM.SelectedItem.ToString(), mm)

        TaglioSelezionatoMM = Math.Max(0, mm)

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    '========================================================
    ' ANNULLA
    '========================================================
    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class