Option Strict On

'=========================================================
' CLASSE: MisureProfilo
'---------------------------------------------------------
' SCOPO:
' - Contiene le misure geometriche base del profilo
' - A = spessore vista esterna
' - B = spessore vista interna
' - I = sormonto anta
' - J = rientro anta
'=========================================================
Public Class MisureProfilo

    ' ID profilo (chiave tabella profili)
    Public Property ProfiloId As Integer

    '=====================================================
    ' MISURE BASE DA DB
    '=====================================================
    Public Property A As Integer
    Public Property B As Integer
    Public Property I As Integer
    Public Property J As Integer

    '=====================================================
    ' ALIAS COMODI
    ' - servono per il codice già esistente
    '=====================================================
    Public ReadOnly Property SpessoreEsternoMM As Integer
        Get
            Return A
        End Get
    End Property

    Public ReadOnly Property SpessoreInternoMM As Integer
        Get
            Return B
        End Get
    End Property

End Class