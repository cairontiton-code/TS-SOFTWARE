Option Strict On

'=========================================================
' CLASSE: ModelloElemento
'---------------------------------------------------------
' SCOPO:
' - Rappresenta UNA riga logica (elemento finestra)
' - È la fonte di verità per FrmDettaglioElementoOfferta
' - Deriva da FormeCatalogo oppure ElementiInLavorazione
'
' ⚠ REGOLA:
' Il FORM NON deve usare variabili sparse.
' Deve lavorare SEMPRE su un'istanza di questa classe.
'=========================================================
Public Class ModelloElemento

    '=========================================================
    ' 1) IDENTITÀ GENERALE
    '=========================================================
    ' GUID univoco dell'elemento (catalogo o lavorazione)
    Public Property ElementoId As String

    ' Codice commerciale o tecnico
    Public Property CodiceElemento As String

    ' Descrizione visibile in offerta
    Public Property Descrizione As String

    ' Posizione nell'offerta/ordine
    Public Property Posizione As Integer

    ' Stato elemento (Bozza, Confermato, Produzione, ecc.)
    Public Property Stato As String

    ' Versione template (catalogo)
    Public Property Versione As Integer


    '=========================================================
    ' 2) ORIGINE APERTURA
    '=========================================================
    ' Enum interno TS_SOFTWARE (es. DX, SX, Ribalta, ecc.)
    Public Property Origine As TS_SOFTWARE.OrigineApertura


    '=========================================================
    ' 3) CLASSIFICAZIONE CATALOGO
    '=========================================================
    ' ID Classe (es. Finestra, Portafinestra, ecc.)
    Public Property ClasseId As Integer

    ' ID Forma specifica
    Public Property FormaId As Integer

    ' Nome Classe (denormalizzato per velocità UI)
    Public Property ClasseNome As String

    ' Nome Forma (nel DB è forma_nome)
    Public Property TipoNome As String


    '=========================================================
    ' 4) MISURE BASE ELEMENTO
    '=========================================================
    ' Larghezza nominale telaio (mm)
    Public Property LarghezzaMM As Integer

    ' Altezza nominale telaio (mm)
    Public Property AltezzaMM As Integer

    ' Quantità pezzi identici
    Public Property Quantita As Integer


    '=========================================================
    ' 5) SISTEMA E PROFILI PRINCIPALI
    '=========================================================
    ' Marchio profilo (Aluplast, Salamander, ecc.)
    Public Property MarchioProfiloId As Integer

    ' Sistema specifico (Ideal 4000, ecc.)
    Public Property SistemaId As Integer

    ' Profilo telaio
    Public Property TelaioProfiloId As Integer

    ' Profilo anta
    Public Property AntaProfiloId As Integer


    '=========================================================
    ' 6) REGOLE COSTRUTTIVE TELAIO
    '=========================================================
    ' Tipo telaio (Standard45, Tutto90, Soglia, ecc.)
    Public Property FrameTypeId As Integer


    '-------------------------
    ' LATO SUPERIORE
    '-------------------------
    Public Property TopMode As Integer
    Public Property TopProfiloId As Integer

    '-------------------------
    ' LATO INFERIORE
    '-------------------------
    Public Property BottomMode As Integer
    Public Property BottomProfiloId As Integer

    '-------------------------
    ' LATO SINISTRO
    '-------------------------
    Public Property LeftMode As Integer
    Public Property LeftProfiloId As Integer

    '-------------------------
    ' LATO DESTRO
    '-------------------------
    Public Property RightMode As Integer
    Public Property RightProfiloId As Integer
    '=========================================================
    ' 6B) ACCOPPIATORI (sporgenza totale per lato) - WORLD/mm
    '---------------------------------------------------------
    ' SCOPO:
    ' - Memorizza la sporgenza TOTALE accoppiatore per ogni lato.
    ' - Il renderer disegna l’anello esterno partendo da RectTelaioConZeta.
    '=========================================================
    Public Property AccTopMM As Integer
    Public Property AccRightMM As Integer
    Public Property AccBottomMM As Integer
    Public Property AccLeftMM As Integer


    '=========================================================
    ' 6C) ACCOPPIATORI - ORDINE INSERIMENTO
    '=========================================================
    Public Property AccTopOrd As Integer
    Public Property AccRightOrd As Integer
    Public Property AccBottomOrd As Integer
    Public Property AccLeftOrd As Integer
    '========================================================
    ' ACCOPPIATORI - ID PROFILO (per click su accoppiatore già inserito)
    '========================================================
    Public Property AccTopProfiloId As Integer
    Public Property AccRightProfiloId As Integer
    Public Property AccBottomProfiloId As Integer
    Public Property AccLeftProfiloId As Integer

    '=========================
    ' ACCOPPIATORI (CATENA JSON)
    '=========================
    Public Property AccTopJson As String
    Public Property AccRightJson As String
    Public Property AccBottomJson As String
    Public Property AccLeftJson As String

    ' Contatore sequenziale globale
    Public Property AccSeqCounter As Integer




    '=========================================================
    ' 7) COLORI E FINITURE
    '=========================================================
    ' Pellicola interna
    Public Property ColoreInternoId As Integer

    ' Pellicola esterna
    Public Property ColoreEsternoId As Integer

    ' Finitura (opaca, strutturata, ecc.)
    Public Property FinituraId As Integer

    ' Guarnizione (nera, grigia, ecc.)
    Public Property GuarnizioneId As Integer


    '=========================================================
    ' 8) VETRO E FERRAMENTA
    '=========================================================
    ' Vetro default
    Public Property VetroDefaultId As Integer

    ' Marchio ferramenta (Roto, Siegenia, ecc.)
    Public Property FerramentaMarchioId As Integer

    ' Modello ferramenta
    Public Property FerramentaModelloId As Integer

    ' Maniglia
    Public Property ManigliaId As Integer

    ' Colore maniglia
    Public Property ManigliaColoreId As Integer


    '=========================================================
    ' 9) STRUTTURA GRAFICA (JSON CORE)
    '=========================================================
    ' JSON struttura telaio/ante (shape)
    Public Property ShapeJson As String

    ' JSON divisioni interne (montanti/traversi/celle)
    Public Property CellsJson As String


    '=========================================================
    ' 10) DATI COMMERCIALI
    '=========================================================
    ' Note tecniche interne
    Public Property NoteTecniche As String

    ' Note commerciali stampabili in offerta
    Public Property NoteCommerciali As String

    ' Prezzo base catalogo
    Public Property PrezzoBase As Decimal

    ' Sconto percentuale applicato
    Public Property ScontoPercento As Decimal

    '========================================================
    ' TAGLIO ZETA (mm) - per lato
    ' - 0 = nessun taglio
    '========================================================
    Public Property TaglioZetaTopMM As Integer = 0
    Public Property TaglioZetaRightMM As Integer = 0
    Public Property TaglioZetaBottomMM As Integer = 0
    Public Property TaglioZetaLeftMM As Integer = 0
    '=========================
    ' DIVISIONI (TRAVERSI / MONTANTI)
    '=========================
    Public Property DivisioniJson As String
    Public Property DivSeqCounter As Integer = 0

    Public Property FormaTypeAnta As Integer
    Public Property ScambioBattutaProfiloId As Integer
    Public Property ScambioBattutaFormaType As Integer
    Public Property TopProfiloAntaId As Integer
    Public Property RightProfiloAntaId As Integer
    Public Property BottomProfiloAntaId As Integer
    Public Property LeftProfiloAntaId As Integer
End Class
