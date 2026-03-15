Option Strict On

'=========================================================
' FILE: ModelliManiglie.vb
'---------------------------------------------------------
' SCOPO:
' - contiene i modelli dati base per la gestione maniglie
' - per ora li teniamo in un file unico
' - più avanti, se vuoi, potremo separarli in file distinti
'=========================================================

'=========================================================
' CLASSE: ManigliaInfo
'---------------------------------------------------------
' SCOPO:
' - rappresenta una maniglia salvata in anagrafica
' - contiene i dati principali della tabella Maniglie
'=========================================================
Public Class ManigliaInfo

    ' ID univoco della maniglia
    Public Property Id As Integer

    ' Codice interno / articolo
    Public Property Codice As String = ""

    ' Descrizione visibile
    Public Property Descrizione As String = ""

    ' Marchio della maniglia
    Public Property Marchio As String = ""

    ' Modello della maniglia
    Public Property Modello As String = ""

    ' Tipo maniglia:
    ' - FINESTRA
    ' - PORTA
    Public Property TipoManiglia As String = ""

    ' ID del disegno associato
    Public Property DisegnoId As Integer

    ' Stato attivo/disattivo
    Public Property Attiva As Boolean = True
    Public Property Passante As Boolean = False

End Class

'=========================================================
' CLASSE: ManigliaColoreInfo
'---------------------------------------------------------
' SCOPO:
' - rappresenta un colore disponibile per una maniglia
' - contiene i colori fill e border usati nel render
'=========================================================
Public Class ManigliaColoreInfo

    ' ID univoco del record colore
    Public Property Id As Integer

    ' ID della maniglia collegata
    Public Property ManigliaId As Integer

    ' Nome del colore
    Public Property NomeColore As String = ""

    ' Colore di riempimento
    ' esempio: #FFFFFF
    Public Property FillColor As String = "#FFFFFF"

    ' Colore del bordo
    ' esempio: #999999
    Public Property BorderColor As String = "#000000"

    ' Stato attivo/disattivo
    Public Property Attiva As Boolean = True

End Class

'=========================================================
' CLASSE: ManigliaDisegnoParte
'---------------------------------------------------------
' SCOPO:
' - rappresenta una singola parte geometrica del disegno
' - ogni maniglia può essere composta da più parti
' - esempio:
'   * rettangolo base
'   * impugnatura
'   * linea
'   * ellisse
'=========================================================
Public Class ManigliaDisegnoParte

    ' ID univoco della parte
    Public Property Id As Integer

    ' ID del disegno collegato
    Public Property DisegnoId As Integer

    ' Ordine di disegno
    Public Property Ordine As Integer

    ' Tipo geometria:
    ' - rect
    ' - line
    ' - ellipse
    ' - roundrect
    Public Property Tipo As String = ""

    ' Coordinate / dimensioni base
    Public Property X As Single
    Public Property Y As Single
    Public Property Width As Single
    Public Property Height As Single

    ' Coordinate secondarie
    ' usate per linee o forme speciali
    Public Property X2 As Single
    Public Property Y2 As Single

    ' Spessore linea/bordo
    Public Property Thickness As Single = 1.0F

    ' 1 = riempi / 0 = non riempire
    Public Property FillMode As Boolean = True

    ' 1 = disegna bordo / 0 = non disegnare bordo
    Public Property BorderMode As Boolean = True

    ' Raggio angoli per roundrect
    Public Property Radius As Single = 0.0F

End Class