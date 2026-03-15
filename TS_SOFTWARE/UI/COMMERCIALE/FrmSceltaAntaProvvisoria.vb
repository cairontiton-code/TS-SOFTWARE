Option Strict On

Public Class FrmSceltaAntaProvvisoria

    '=========================================================
    ' VALORI SCELTI DALLA FORM
    '=========================================================
    Public Property NumeroAnte As Integer = 1
    Public Property TipoApertura As String = "BATTENTE"
    Public Property TipoElemento As String = "FINESTRA"

    '=========================================================
    ' MANO / LOGICA ANTE
    ' - ManoDestra vale solo per anta singola
    ' - AntaPrincipaleDestra vale per 2 o più ante
    '=========================================================
    Public Property ManoDestra As Boolean = False
    Public Property AntaPrincipaleDestra As Boolean = False

    '=========================================================
    ' HARDWARE / MANIGLIA
    '=========================================================
    Public Property FerramentaMarchioId As Integer = 1
    Public Property FerramentaModelloId As Integer = 0
    Public Property SchemaFerramentaId As Integer = 1
    Public Property HandleId As Integer = 1
    Public Property HandleColorId As Integer = 0

    '=========================================================
    ' PROFILO SCAMBIO BATTUTA
    ' - per ora prova semplice da 0 a 50
    '=========================================================
    Public Property ProfiloScambioBattutaId As Integer = 0

    '=========================================================
    ' LOAD FORM
    '=========================================================
    Private Sub FrmSceltaAntaProvvisoria_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '---------------------------------------------
        ' Numero ante
        '---------------------------------------------
        cmbNumeroAnte.Items.Clear()
        cmbNumeroAnte.Items.Add("1")
        cmbNumeroAnte.Items.Add("2")
        cmbNumeroAnte.Items.Add("3")
        cmbNumeroAnte.SelectedIndex = 0

        '---------------------------------------------
        ' Tipo apertura
        '---------------------------------------------
        cmbApertura.Items.Clear()
        cmbApertura.Items.Add("BATTENTE")
        cmbApertura.Items.Add("DK")
        cmbApertura.Items.Add("VASISTAS")
        cmbApertura.Items.Add("SCORREVOLE")
        cmbApertura.SelectedIndex = 0

        '---------------------------------------------
        ' Tipo elemento
        '---------------------------------------------
        cmbTipoElemento.Items.Clear()
        cmbTipoElemento.Items.Add("FINESTRA")
        cmbTipoElemento.Items.Add("PORTA_FINESTRA")
        cmbTipoElemento.Items.Add("PORTONCINO")
        cmbTipoElemento.Items.Add("SCORREVOLE")
        cmbTipoElemento.Items.Add("ALZANTE_SCORREVOLE")
        cmbTipoElemento.Items.Add("TRASLANTE")
        cmbTipoElemento.Items.Add("IN_LINEA")

        Dim idxTipoElem As Integer = cmbTipoElemento.FindStringExact(If(TipoElemento, "").Trim())
        If idxTipoElem >= 0 Then
            cmbTipoElemento.SelectedIndex = idxTipoElem
        Else
            cmbTipoElemento.SelectedIndex = 0
        End If

        '---------------------------------------------
        ' Mano apertura singola
        ' False = sinistra
        ' True  = destra
        '---------------------------------------------
        cmbMano.Items.Clear()
        cmbMano.Items.Add("SINISTRA")
        cmbMano.Items.Add("DESTRA")
        cmbMano.SelectedIndex = 0

        '---------------------------------------------
        ' Anta principale per 2 o più ante
        '---------------------------------------------
        cmbAntaPrincipale.Items.Clear()
        cmbAntaPrincipale.Items.Add("PRINCIPALE A SINISTRA")
        cmbAntaPrincipale.Items.Add("PRINCIPALE A DESTRA")
        cmbAntaPrincipale.SelectedIndex = 0

        '---------------------------------------------
        ' Marchio ferramenta
        '---------------------------------------------
        cmbFerramentaMarchio.Items.Clear()
        cmbFerramentaMarchio.Items.Add("1 - ROTO")
        cmbFerramentaMarchio.SelectedIndex = 0

        '---------------------------------------------
        ' Modello ferramenta
        '---------------------------------------------
        cmbFerramentaModello.Items.Clear()
        cmbFerramentaModello.Items.Add("0 - GENERICO")
        cmbFerramentaModello.SelectedIndex = 0

        '---------------------------------------------
        ' Schema ferramenta
        '---------------------------------------------
        cmbSchemaFerramenta.Items.Clear()
        cmbSchemaFerramenta.Items.Add("1 - SCHEMA STANDARD")
        cmbSchemaFerramenta.SelectedIndex = 0

        '---------------------------------------------
        ' Maniglia
        '---------------------------------------------
        cmbManiglia.Items.Clear()
        cmbManiglia.Items.Add("1 - MANIGLIA STANDARD")
        cmbManiglia.SelectedIndex = 0

        '---------------------------------------------
        ' Colore maniglia
        '---------------------------------------------
        cmbColoreManiglia.Items.Clear()
        cmbColoreManiglia.Items.Add("0 - DEFAULT")
        cmbColoreManiglia.Items.Add("1 - BIANCO")
        cmbColoreManiglia.Items.Add("2 - NERO")
        cmbColoreManiglia.SelectedIndex = 0

        '---------------------------------------------
        ' Profilo scambio battuta
        ' - prova semplice 0..50
        '---------------------------------------------
        cmbProfiloScambioBattuta.Items.Clear()

        For i As Integer = 0 To 50
            cmbProfiloScambioBattuta.Items.Add(i.ToString())
        Next

        cmbProfiloScambioBattuta.SelectedIndex = 0

        AggiornaStatoComboMano()

    End Sub

    '=========================================================
    ' CAMBIO NUMERO ANTE
    '=========================================================
    Private Sub cmbNumeroAnte_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbNumeroAnte.SelectedIndexChanged
        AggiornaStatoComboMano()
    End Sub

    '=========================================================
    ' AGGIORNA STATO COMBO
    '=========================================================
    Private Sub AggiornaStatoComboMano()

        Dim n As Integer = 1

        If cmbNumeroAnte.SelectedItem IsNot Nothing Then
            Integer.TryParse(cmbNumeroAnte.SelectedItem.ToString(), n)
        End If

        '---------------------------------------------
        ' Mano singola solo per 1 anta
        '---------------------------------------------
        cmbMano.Enabled = (n = 1)

        '---------------------------------------------
        ' Anta principale solo per 2 o più ante
        '---------------------------------------------
        cmbAntaPrincipale.Enabled = (n > 1)

        If n = 1 Then
            cmbAntaPrincipale.SelectedIndex = 0
        End If

    End Sub

    '=========================================================
    ' OK
    '=========================================================
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        '---------------------------------------------
        ' Numero ante
        '---------------------------------------------
        If cmbNumeroAnte.SelectedItem IsNot Nothing Then
            Integer.TryParse(cmbNumeroAnte.SelectedItem.ToString(), NumeroAnte)
        Else
            NumeroAnte = 1
        End If

        '---------------------------------------------
        ' Tipo apertura
        '---------------------------------------------
        If cmbApertura.SelectedItem IsNot Nothing Then
            TipoApertura = cmbApertura.SelectedItem.ToString().Trim()
        Else
            TipoApertura = "BATTENTE"
        End If

        '---------------------------------------------
        ' Tipo elemento
        '---------------------------------------------
        If cmbTipoElemento.SelectedItem IsNot Nothing Then
            TipoElemento = cmbTipoElemento.SelectedItem.ToString().Trim()
        Else
            TipoElemento = "FINESTRA"
        End If

        '---------------------------------------------
        ' Mano apertura / anta principale
        '---------------------------------------------
        If NumeroAnte = 1 Then

            If cmbMano.SelectedItem IsNot Nothing Then
                ManoDestra = (cmbMano.SelectedItem.ToString().Trim().ToUpperInvariant() = "DESTRA")
            Else
                ManoDestra = False
            End If

            AntaPrincipaleDestra = ManoDestra

        Else

            ManoDestra = False

            If cmbAntaPrincipale.SelectedItem IsNot Nothing Then
                AntaPrincipaleDestra =
                    (cmbAntaPrincipale.SelectedItem.ToString().Trim().ToUpperInvariant() = "PRINCIPALE A DESTRA")
            Else
                AntaPrincipaleDestra = False
            End If

        End If

        '---------------------------------------------
        ' Hardware / maniglia
        '---------------------------------------------
        FerramentaMarchioId = GetComboSelectedId(cmbFerramentaMarchio, 1)
        FerramentaModelloId = GetComboSelectedId(cmbFerramentaModello, 0)
        SchemaFerramentaId = GetComboSelectedId(cmbSchemaFerramenta, 1)
        HandleId = GetComboSelectedId(cmbManiglia, 1)
        HandleColorId = GetComboSelectedId(cmbColoreManiglia, 0)

        '---------------------------------------------
        ' Profilo scambio battuta
        '---------------------------------------------
        ProfiloScambioBattutaId = GetComboSelectedInteger(cmbProfiloScambioBattuta, 0)

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub

    '=========================================================
    ' ANNULLA
    '=========================================================
    Private Sub btnAnnulla_Click(sender As Object, e As EventArgs) Handles btnAnnulla.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    '=========================================================
    ' LEGGE ID DA COMBO TIPO "1 - ROTO"
    '=========================================================
    Private Function GetComboSelectedId(cmb As ComboBox, defaultValue As Integer) As Integer

        If cmb Is Nothing Then Return defaultValue
        If cmb.SelectedItem Is Nothing Then Return defaultValue

        Dim txt As String = cmb.SelectedItem.ToString().Trim()
        If String.IsNullOrWhiteSpace(txt) Then Return defaultValue

        Dim parts() As String = txt.Split("-"c)
        If parts Is Nothing OrElse parts.Length = 0 Then Return defaultValue

        Dim id As Integer = defaultValue
        If Integer.TryParse(parts(0).Trim(), id) Then
            Return id
        End If

        Return defaultValue

    End Function

    '=========================================================
    ' LEGGE INTERO DIRETTO DA COMBO
    '=========================================================
    Private Function GetComboSelectedInteger(cmb As ComboBox, defaultValue As Integer) As Integer

        If cmb Is Nothing Then Return defaultValue
        If cmb.SelectedItem Is Nothing Then Return defaultValue

        Dim n As Integer = defaultValue
        If Integer.TryParse(cmb.SelectedItem.ToString().Trim(), n) Then
            Return n
        End If

        Return defaultValue

    End Function

End Class