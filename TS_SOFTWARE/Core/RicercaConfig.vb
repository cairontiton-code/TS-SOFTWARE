Imports System.Collections.Generic

Public Class RicercaConfig

    Public Property Titolo As String
    Public Property SqlBase As String
    Public Property CampoId As String = "id"

    ' Campi usati quando scegli "TUTTI"
    Public Property CampiRicerca As List(Of String)

    ' Mappa: NomeCampoSQL -> Etichetta bella per ComboBox
    ' Esempio: {"piva","Partita IVA"}
    Public Property CampiVisibili As Dictionary(Of String, String)

    Public Property OrderBy As String = ""

End Class

