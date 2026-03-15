' Questa classe mantiene in memoria l'utente attualmente loggato.
' Questa classe mantiene in memoria l'utente attualmente loggato.
Public Class SessioneUtente

    Public Shared Property UserId As Integer = 0   ' ← AGGIUNGI QUESTO
    Public Shared Property Username As String = ""
    Public Shared Property IsAdmin As Boolean = False

    ' Lista ruoli dell’utente loggato (es: TECNICO, PRODUZIONE...)
    Public Shared Property Ruoli As New List(Of String)

    ' Controlla se l’utente ha un ruolo (ADMIN vale sempre)
    Public Shared Function HaRuolo(nomeRuolo As String) As Boolean
        If IsAdmin Then Return True
        Return Ruoli.Contains(nomeRuolo.Trim().ToUpper())
    End Function

    Public Shared Sub Reset()
        UserId = 0            ' ← AGGIUNGI QUESTO
        Username = ""
        IsAdmin = False
        Ruoli.Clear()
    End Sub

End Class


