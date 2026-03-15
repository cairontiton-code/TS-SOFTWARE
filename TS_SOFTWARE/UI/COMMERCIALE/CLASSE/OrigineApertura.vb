Option Strict On

Namespace TS_SOFTWARE
    '=========================================================
    ' OrigineApertura:
    ' - DaCatalogo: creo NUOVO elemento in lavorazione da un template
    ' - DaOffertaEsistente: apro un elemento già salvato (modifica)
    ' - CreatorCatalogo: apro in modalità CREATOR per creare/modificare template catalogo
    '=========================================================
    Public Enum OrigineApertura
        DaCatalogo = 1
        DaOffertaEsistente = 2
        CreatorCatalogo = 3
    End Enum
End Namespace
