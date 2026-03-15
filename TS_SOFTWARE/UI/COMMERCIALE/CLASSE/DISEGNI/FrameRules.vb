Option Strict On

'=========================================================
' FILE: FrameRules.vb
' POSIZIONE: DISEGNI\FrameRules.vb
'---------------------------------------------------------
' SCOPO:
' - Centralizza le REGOLE di default dei 4 lati in base al FrameType
' - NON fa geometria, NON fa DB, NON fa rendering
' - Serve a FrameGeometryBuilder.ApplicaPresetFrameType()
'=========================================================

Public NotInheritable Class FrameRules

    Private Sub New()
        ' utility statica
    End Sub

    '=========================================================
    ' DTO: regola default dei 4 lati
    '=========================================================
    Public Class FrameTypeDefaults
        Public Property Top As SideMode
        Public Property Right As SideMode
        Public Property Bottom As SideMode
        Public Property Left As SideMode
    End Class

    '=========================================================
    ' Ritorna i default per il FrameType
    '=========================================================
    Public Shared Function GetDefaults(frameTypeId As Integer) As FrameTypeDefaults

        Select Case frameTypeId

            Case CInt(FrameType.TF01_STD45)
                ' Tutto 45°
                Return New FrameTypeDefaults With {
                    .Top = SideMode.Taglio45,
                    .Right = SideMode.Taglio45,
                    .Bottom = SideMode.Taglio45,
                    .Left = SideMode.Taglio45
                }

            Case CInt(FrameType.TF02_45_INT90)
                ' 45° + Soglia 90° INTERNA (tipicamente bottom)
                Return New FrameTypeDefaults With {
                    .Top = SideMode.Taglio45,
                    .Right = SideMode.Taglio45,
                    .Bottom = SideMode.Soglia90Interna,
                    .Left = SideMode.Taglio45
                }

            Case CInt(FrameType.TF03_45_EST90)
                ' 45° + Soglia 90° ESTERNA (tipicamente bottom)
                Return New FrameTypeDefaults With {
                    .Top = SideMode.Taglio45,
                    .Right = SideMode.Taglio45,
                    .Bottom = SideMode.Soglia90Esterna,
                    .Left = SideMode.Taglio45
                }

            Case CInt(FrameType.TF04_90_TRAV_INT)
                ' Telaio 90° (riferimento interno per traversi)
                Return New FrameTypeDefaults With {
                    .Top = SideMode.Taglio90Interno,
                    .Right = SideMode.Taglio90Interno,
                    .Bottom = SideMode.Taglio90Interno,
                    .Left = SideMode.Taglio90Interno
                }

            Case CInt(FrameType.TF05_90_MON_INT)
                ' 90° con montanti interni (di base: 90 interno su tutti i lati)
                Return New FrameTypeDefaults With {
                    .Top = SideMode.Taglio90Interno,
                    .Right = SideMode.Taglio90Interno,
                    .Bottom = SideMode.Taglio90Interno,
                    .Left = SideMode.Taglio90Interno
                }

            Case Else
                ' Fallback sicuro
                Return New FrameTypeDefaults With {
                    .Top = SideMode.Taglio45,
                    .Right = SideMode.Taglio45,
                    .Bottom = SideMode.Taglio45,
                    .Left = SideMode.Taglio45
                }

        End Select

    End Function

End Class
