Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Drawing

Namespace TS_SOFTWARE.DivisioniJson

    '=========================================================
    ' DivisioniJson
    ' - Gestisce TRAVERSI + MONTANTI in JSON (lista nodi)
    ' - Include:
    '   - enabled (include/exclude)
    '   - posizione (ratio + offset + lockMode)
    '   - profilo (profiloId + codiceManuale)
    '   - rinforzo (figlio) con regole range (Da/A)
    '   - lavorazioni collegate al pezzo
    '=========================================================
    Public NotInheritable Class JsonMontanteTraverso
        '=========================================================
        ' STEP 1 - Salva W/H del RectRootInterno dentro il JSON
        '=========================================================
        Public Shared Function SetFrameRootSize(existingJson As String,
                                        rootRectMM As RectangleF) As String

            Dim r As Root = LoadRoot(existingJson)

            If r.Frame Is Nothing Then r.Frame = New FrameInfo()

            r.Frame.RootRef = "RectRootInterno"
            r.Frame.W = CInt(Math.Round(rootRectMM.Width))
            r.Frame.H = CInt(Math.Round(rootRectMM.Height))

            Return SaveRoot(r)
        End Function
        Private Sub New()
        End Sub

        '=========================
        ' ENUM
        '=========================
        Public Enum DivType
            TRAVERSO = 1
            MONTANTE = 2
        End Enum

        Public Enum LockMode
            RATIO = 1   ' posizione stabile 0..1 sul RectRootInterno
            MM = 2      ' posizione in mm (futura estensione)
        End Enum

        '=========================
        ' ROOT JSON
        '=========================
        Public Class Root
            Public Property Version As Integer = 1
            Public Property Unit As String = "mm"

            ' opzionale, ma utile per debug/compatibilità
            Public Property Frame As FrameInfo = New FrameInfo()

            Public Property Divisioni As DivisioniBlock = New DivisioniBlock()
        End Class

        Public Class FrameInfo
            Public Property RootRef As String = "RectRootInterno"
            Public Property W As Integer = 0
            Public Property H As Integer = 0
        End Class

        Public Class DivisioniBlock
            Public Property Enabled As Boolean = True
            Public Property Items As List(Of DivNode) = New List(Of DivNode)()
        End Class

        '=========================
        ' NODO (Traverso/Montante)
        '=========================
        Public Class DivNode
            Public Property NodeId As Integer              ' id univoco (per cancellare)
            Public Property Type As DivType                ' TRAVERSO / MONTANTE
            Public Property Enabled As Boolean = True      ' include/exclude (chiave)

            Public Property Pos As DivPos = New DivPos()
            Public Property Sezione As DivSezione = New DivSezione()
            Public Property Lavorazioni As LavBlock = New LavBlock()

            ' audit/debug (facoltativo)
            Public Property CreatedUtc As String
            '=====================================================
            ' CellIndex:
            ' - -1 = ROOT (nessuna cella specifica)
            ' -  0..N-1 = cella leaf (indice 0-based)
            '=====================================================
            Public Property CellIndex As Integer = -1
            '=====================================================
            ' LenMM:
            ' - misura reale geometria (mm) calcolata dal builder/ctx
            ' - serve per staging/taglio e per coerenza quando cambiano le quote telaio
            '=====================================================
            Public Property LenMM As Integer = 0
        End Class

        '=========================
        ' POSIZIONE
        '=========================
        Public Class DivPos
            ' asse logico: traverso=Y, montante=X
            Public Property Axis As String = "Y"           ' "X" / "Y"
            Public Property Ratio As Double = 0.5          ' 0..1 sul RootInterno
            Public Property OffsetMM As Integer = 0        ' micro correzione
            Public Property Lock As LockMode = LockMode.RATIO
        End Class

        '=========================
        ' SEZIONE / PROFILO / RINFORZO
        '=========================
        Public Class DivSezione
            Public Property AMM As Integer = 70            ' spessore ESTERNO (A)
            Public Property BMM As Integer = 70            ' spessore INTERNO (B)

            Public Property Profilo As ProfiloRef = New ProfiloRef()
            Public Property Rinforzo As RinforzoRef = New RinforzoRef()
        End Class


        Public Class ProfiloRef
            Public Property ProfiloId As Integer = 0
            Public Property CodiceManuale As String = ""
            Public Property Descrizione As String = ""

            Public Property Taglio As TaglioRef = New TaglioRef()
        End Class

        Public Class RinforzoRef
            Public Property Enabled As Boolean = False
            Public Property ProfiloId As Integer = 0
            Public Property CodiceManuale As String = ""

            Public Property Taglio As TaglioConRegole = New TaglioConRegole()
        End Class

        Public Class TaglioRef
            Public Property DefaultAngolo As Integer = 45          ' 45 / 90
            Public Property OverrideAngolo As Integer? = Nothing   ' se vuoi forzare
        End Class

        ' Regole range: la tua regola "solo per certe lunghezze (Da-A)"
        Public Class TaglioConRegole
            Public Property DefaultAngolo As Integer = 90
            Public Property RegoleRange As List(Of TaglioRange) = New List(Of TaglioRange)()
        End Class

        Public Class TaglioRange
            Public Property DaMM As Integer = 0
            Public Property AMM As Integer = 999999
            Public Property Angolo As Integer = 90
        End Class

        '=========================
        ' LAVORAZIONI (legate al pezzo)
        '=========================
        Public Class LavBlock
            Public Property Enabled As Boolean = True
            Public Property Items As List(Of Lavorazione) = New List(Of Lavorazione)()
        End Class

        Public Class Lavorazione
            Public Property LavId As Integer
            Public Property Tipo As String = ""               ' "FORO", "ASOLA", "DRENAGGIO", ...
            Public Property Ref As String = "PEZZO_DIV"       ' riferimento logico
            Public Property XMM As Integer = 0                ' rispetto al pezzo
            Public Property YMM As Integer = 0
            Public Property DiametroMM As Integer? = Nothing
            Public Property ProfonditaMM As Integer? = Nothing
            Public Property Note As String = ""
        End Class

        '=========================
        ' JSON OPTIONS (stesso stile tuo)
        '=========================
        Private Shared ReadOnly _jsonOpt As New JsonSerializerOptions With {
            .PropertyNamingPolicy = Nothing,
            .WriteIndented = False,
            .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        }

        '=========================================================
        ' LOAD ROOT (fallback root vuoto)
        '=========================================================
        Public Shared Function LoadRoot(json As String) As Root
            If String.IsNullOrWhiteSpace(json) Then Return New Root()

            Try
                Dim r As Root = JsonSerializer.Deserialize(Of Root)(json, _jsonOpt)
                If r Is Nothing Then Return New Root()

                If r.Divisioni Is Nothing Then r.Divisioni = New DivisioniBlock()
                If r.Divisioni.Items Is Nothing Then r.Divisioni.Items = New List(Of DivNode)()

                r.Divisioni.Items = NormalizeAndSort(r.Divisioni.Items)

                Return r
            Catch
                Return New Root()
            End Try
        End Function

        '=========================================================
        ' SAVE ROOT
        '=========================================================
        Public Shared Function SaveRoot(r As Root) As String
            If r Is Nothing Then Return ""
            If r.Divisioni Is Nothing Then r.Divisioni = New DivisioniBlock()
            If r.Divisioni.Items Is Nothing Then r.Divisioni.Items = New List(Of DivNode)()

            r.Divisioni.Items = NormalizeAndSort(r.Divisioni.Items)

            ' se non ci sono divisioni, puoi tornare "" oppure JSON minimo
            If r.Divisioni.Items.Count = 0 Then Return ""

            Return JsonSerializer.Serialize(r, _jsonOpt)
        End Function
        '=========================================================
        ' REMOVE NODE (SAFE)
        ' - Per ora elimina SOLO il nodo cliccato.
        ' - Non usa CellIndex (perché può cancellare “padri” e nodi vicini).
        '=========================================================
        Public Shared Function RemoveNodeAndChildren(existingJson As String,
                                             nodeIdToRemove As Integer,
                                             Optional ByRef removedCount As Integer = 0) As String
            removedCount = 0
            If nodeIdToRemove <= 0 Then Return existingJson

            Dim r As Root = LoadRoot(existingJson)
            If r Is Nothing OrElse r.Divisioni Is Nothing OrElse r.Divisioni.Items Is Nothing Then Return ""

            Dim beforeCount As Integer = r.Divisioni.Items.Count

            r.Divisioni.Items.RemoveAll(Function(x) x IsNot Nothing AndAlso x.NodeId = nodeIdToRemove)

            Dim afterCount As Integer = r.Divisioni.Items.Count
            removedCount = beforeCount - afterCount

            If r.Divisioni.Items.Count = 0 Then Return ""
            Return SaveRoot(r)
        End Function

        '=========================================================
        ' REMOVE FROM NODE AND AFTER (ROLLBACK)
        ' - Cancella il nodo selezionato e TUTTI i nodi creati dopo
        ' - Ordine: CreatedUtc (se valido) poi NodeId
        '=========================================================
        Public Shared Function RemoveFromNodeAndAfter(existingJson As String,
                                             nodeIdToRemove As Integer,
                                             Optional ByRef removedCount As Integer = 0) As String
            removedCount = 0
            If nodeIdToRemove <= 0 Then Return existingJson

            Dim r As Root = LoadRoot(existingJson)
            If r Is Nothing OrElse r.Divisioni Is Nothing OrElse r.Divisioni.Items Is Nothing Then Return ""

            If r.Divisioni.Items.Count = 0 Then Return ""

            ' Ordine stabile “timeline”
            Dim ordered = r.Divisioni.Items _
        .Where(Function(x) x IsNot Nothing) _
        .OrderBy(Function(x)
                     Dim dt As DateTime
                     If Not String.IsNullOrWhiteSpace(x.CreatedUtc) AndAlso DateTime.TryParse(x.CreatedUtc, dt) Then
                         Return dt
                     End If
                     Return DateTime.MinValue
                 End Function) _
        .ThenBy(Function(x) x.NodeId) _
        .ToList()

            ' Trovo la posizione del nodo da rimuovere
            Dim idx As Integer = ordered.FindIndex(Function(x) x.NodeId = nodeIdToRemove)
            If idx < 0 Then Return SaveRoot(r)

            ' Tengo SOLO i nodi prima di idx (rollback)
            Dim keep = ordered.Take(idx).ToList()

            removedCount = r.Divisioni.Items.Count - keep.Count
            r.Divisioni.Items = keep

            If r.Divisioni.Items.Count = 0 Then Return ""
            Return SaveRoot(r)
        End Function

        '=========================================================
        ' APPEND (aggiunge un traverso o montante)
        ' - seqCounter: contatore UNICO (viene incrementato QUI)
        ' - cellIndex:
        '     -1 = ROOT
        '      0..N-1 = cella leaf (0-based)
        ' - lenMM:
        '     lunghezza reale geometrica della divisione
        '=========================================================
        Public Shared Function AppendNode(existingJson As String,
                          ByRef seqCounter As Integer,
                          t As DivType,
                          ratio As Double,
                          aMM As Integer,
                          bMM As Integer,
                          profiloId As Integer,
                          codiceManuale As String,
                          defaultAngolo As Integer,
                          cellIndex As Integer,
                          lenMM As Integer) As String

            ' Carico root (se json vuoto, root nuovo)
            Dim r As Root = LoadRoot(existingJson)

            ' Assicuro blocchi
            If r.Divisioni Is Nothing Then r.Divisioni = New DivisioniBlock()
            If r.Divisioni.Items Is Nothing Then r.Divisioni.Items = New List(Of DivNode)()

            '=====================================================
            ' Contatore unico: incremento QUI (una sola volta)
            '=====================================================
            seqCounter += 1

            ' Axis coerente col tipo
            Dim axis As String = If(t = DivType.TRAVERSO, "Y", "X")

            ' Clamp ratio 0..1
            Dim rr As Double = Clamp01(ratio)

            '=====================================================
            ' CellIndex coerente:
            ' -1 = ROOT
            '  0..N-1 = leaf
            '=====================================================
            Dim cIdx As Integer = cellIndex
            If cIdx < -1 Then cIdx = -1

            '=====================================================
            ' A/B: se non passo A, uso B come fallback
            '=====================================================
            Dim aVal As Integer = If(aMM > 0, aMM, bMM)

            '=====================================================
            ' LenMM: sicurezza
            '=====================================================
            Dim realLen As Integer = Math.Max(0, lenMM)

            '=====================================================
            ' Creo nodo
            '=====================================================
            Dim n As New DivNode With {
        .NodeId = seqCounter,
        .Type = t,
        .Enabled = True,
        .CellIndex = cIdx,
        .LenMM = realLen,
        .CreatedUtc = DateTime.UtcNow.ToString("o"),
        .Pos = New DivPos With {
            .Axis = axis,
            .Ratio = rr,
            .OffsetMM = 0,
            .Lock = LockMode.RATIO
        },
        .Sezione = New DivSezione With {
            .AMM = Math.Max(1, aVal),          ' A = spessore esterno profilo
            .BMM = Math.Max(1, bMM),           ' B = spessore interno profilo
            .Profilo = New ProfiloRef With {
                .ProfiloId = profiloId,
                .CodiceManuale = If(codiceManuale, ""),
                .Taglio = New TaglioRef With {
                    .DefaultAngolo = defaultAngolo
                }
            },
            .Rinforzo = New RinforzoRef With {
                .Enabled = False
            }
        },
        .Lavorazioni = New LavBlock With {
            .Enabled = True
        }
    }

            ' Aggiungo e salvo
            r.Divisioni.Items.Add(n)
            Return SaveRoot(r)

        End Function


        '=========================================================
        ' REMOVE BY ID
        '=========================================================
        Public Shared Function RemoveById(existingJson As String, nodeId As Integer) As String
            Dim r As Root = LoadRoot(existingJson)
            If r.Divisioni.Items.Count = 0 Then Return ""

            r.Divisioni.Items.RemoveAll(Function(x) x IsNot Nothing AndAlso x.NodeId = nodeId)

            If r.Divisioni.Items.Count = 0 Then Return ""
            Return SaveRoot(r)
        End Function

        '=========================================================
        ' TOGGLE ENABLED (include/exclude)
        '=========================================================
        Public Shared Function SetEnabled(existingJson As String, nodeId As Integer, enabled As Boolean) As String
            Dim r As Root = LoadRoot(existingJson)
            Dim n As DivNode = r.Divisioni.Items.FirstOrDefault(Function(x) x IsNot Nothing AndAlso x.NodeId = nodeId)
            If n IsNot Nothing Then n.Enabled = enabled
            Return SaveRoot(r)
        End Function

        Public Shared Function GetNodes(existingJson As String) As List(Of DivNode)

            Dim r As Root = LoadRoot(existingJson)
            If r Is Nothing OrElse r.Divisioni Is Nothing OrElse r.Divisioni.Items Is Nothing Then
                Return New List(Of DivNode)()
            End If

            ' ✅ ordine stabile: NodeId crescente (così applichi gli split sempre nello stesso ordine)
            Return r.Divisioni.Items.
        Where(Function(n) n IsNot Nothing).
        OrderBy(Function(n) n.NodeId).
        ToList()

        End Function



        '=========================================================
        ' NORMALIZE AND SORT DIV NODES
        ' - rimuove Nothing
        ' - clamp ratio 0..1
        ' - inizializza sottoggetti se Nothing
        ' - assicura Axis coerente con Type
        ' - ordina per: CellIndex, Type, Ratio, NodeId
        '   (mantiene i traversi e montanti nella cella corretta)
        '=========================================================
        Private Shared Function NormalizeAndSort(lst As List(Of DivNode)) As List(Of DivNode)

            ' sicurezza: lista nulla -> lista vuota
            If lst Is Nothing Then Return New List(Of DivNode)()

            ' pulizia: rimuove eventuali Nothing
            Dim clean As List(Of DivNode) = lst.Where(Function(x) x IsNot Nothing).ToList()
            If clean.Count = 0 Then Return New List(Of DivNode)()

            '=========================
            ' INIZIALIZZAZIONE SOTTOSOGGETTI
            '=========================
            For Each n In clean
                If n.Pos Is Nothing Then n.Pos = New DivPos()
                If n.Sezione Is Nothing Then n.Sezione = New DivSezione()
                If n.Sezione.Profilo Is Nothing Then n.Sezione.Profilo = New ProfiloRef()
                If n.Sezione.Profilo.Taglio Is Nothing Then n.Sezione.Profilo.Taglio = New TaglioRef()
                If n.Sezione.Rinforzo Is Nothing Then n.Sezione.Rinforzo = New RinforzoRef()
                If n.Sezione.Rinforzo.Taglio Is Nothing Then n.Sezione.Rinforzo.Taglio = New TaglioConRegole()
                If n.Sezione.Rinforzo.Taglio.RegoleRange Is Nothing Then n.Sezione.Rinforzo.Taglio.RegoleRange = New List(Of TaglioRange)()
                If n.Lavorazioni Is Nothing Then n.Lavorazioni = New LavBlock()
                If n.Lavorazioni.Items Is Nothing Then n.Lavorazioni.Items = New List(Of Lavorazione)()

                ' clamp ratio 0..1
                n.Pos.Ratio = Clamp01(n.Pos.Ratio)

                ' forza axis coerente
                If n.Type = DivType.TRAVERSO Then
                    n.Pos.Axis = "Y"
                Else
                    n.Pos.Axis = "X"
                End If
            Next

            '=============================
            ' ORDINE STABILE E CORRETTO
            ' - Prima: CellIndex crescente
            ' - Poi: Type (TRAVERSO=1 prima, MONTANTE=2 dopo)
            ' - Poi: Ratio crescente
            ' - Poi: NodeId crescente (tie-break)
            '=============================
            clean = clean.OrderBy(Function(x) x.CellIndex).
                  ThenBy(Function(x) CInt(x.Type)).
                  ThenBy(Function(x) x.Pos.Ratio).
                  ThenBy(Function(x) x.NodeId).
                  ToList()

            Return clean
        End Function
        Private Shared Function Clamp01(v As Double) As Double
            If v < 0 Then Return 0
            If v > 1 Then Return 1
            Return v
        End Function


        '=========================================================
        ' UPDATE OFFSET (sposta montante/traverso)
        ' - Trova il nodo per NodeId e somma deltaMM a Pos.OffsetMM
        '=========================================================
        Public Shared Function UpdateOffset(existingJson As String, targetNodeId As Integer, deltaMM As Integer) As String
            If String.IsNullOrWhiteSpace(existingJson) Then Return existingJson
            If targetNodeId <= 0 OrElse deltaMM = 0 Then Return existingJson

            Dim r As Root = LoadRoot(existingJson)
            If r Is Nothing OrElse r.Divisioni Is Nothing OrElse r.Divisioni.Items Is Nothing Then
                Return existingJson
            End If

            Dim changed As Boolean = False

            For Each n As DivNode In r.Divisioni.Items
                If n IsNot Nothing AndAlso n.NodeId = targetNodeId Then
                    If n.Pos Is Nothing Then n.Pos = New DivPos()
                    n.Pos.OffsetMM = n.Pos.OffsetMM + deltaMM
                    changed = True
                    Exit For
                End If
            Next

            If Not changed Then Return existingJson
            Return SaveRoot(r)
        End Function

        '=========================================================
        ' UPDATE LEN (misura reale geometria)
        ' - Aggiorna DivNode.LenMM per NodeId
        '=========================================================
        Public Shared Function UpdateLenByNodeId(existingJson As String,
                                                 targetNodeId As Integer,
                                                 lenMm As Integer) As String

            If String.IsNullOrWhiteSpace(existingJson) Then Return existingJson
            If targetNodeId <= 0 Then Return existingJson

            If lenMm < 0 Then lenMm = 0

            Dim r As Root = LoadRoot(existingJson)
            If r Is Nothing OrElse r.Divisioni Is Nothing OrElse r.Divisioni.Items Is Nothing Then
                Return existingJson
            End If

            Dim changed As Boolean = False

            For Each n As DivNode In r.Divisioni.Items
                If n IsNot Nothing AndAlso n.NodeId = targetNodeId Then
                    n.LenMM = lenMm
                    changed = True
                    Exit For
                End If
            Next

            If Not changed Then Return existingJson
            Return SaveRoot(r)
        End Function

    End Class

    '######################################################################
    ' STEP 1 - CELLE (NON JSON)
    ' - Serve per: "montante divide in 2 celle" e "traverso solo nella cella cliccata"
    ' - Questa parte NON è JSON, è un MODELLO runtime per gestire split e hit-test.
    '######################################################################

    '=========================================================
    ' CELLA (foglia) della suddivisione interna
    ' - RectMM: rettangolo in WORLD (mm) dentro RectRootInterno
    ' - Se è foglia: Children.Count = 0
    '=========================================================
    Public Class DivCell
        Public Property Id As Integer
        Public Property RectMM As RectangleF
        Public ReadOnly Property Children As New List(Of DivCell)

        Public Function IsLeaf() As Boolean
            Return Children.Count = 0
        End Function
    End Class

    '=========================================================
    ' ALBERO CELLE
    '=========================================================
    Public Class DivisioniCellsTree
        Public Property Root As DivCell
        Private _nextId As Integer = 1

        '-------------------------------------------------------
        ' Reset: crea 1 sola cella (ROOT) uguale a RectRootInterno
        '-------------------------------------------------------
        Public Sub Reset(rootRectMM As RectangleF)
            _nextId = 1
            Root = New DivCell With {
                .Id = NextId(),
                .RectMM = rootRectMM
            }
        End Sub

        Private Function NextId() As Integer
            Dim v = _nextId
            _nextId += 1
            Return v
        End Function

        '-------------------------------------------------------
        ' Trova la FOGLIA che contiene un punto (WORLD/mm)
        '-------------------------------------------------------
        Public Function HitTestLeaf(ptWorldMM As PointF) As DivCell
            If Root Is Nothing Then Return Nothing
            Return HitTestLeafRec(Root, ptWorldMM)
        End Function

        Private Function HitTestLeafRec(node As DivCell, pt As PointF) As DivCell
            If node Is Nothing Then Return Nothing
            If Not node.RectMM.Contains(pt) Then Return Nothing

            If node.IsLeaf() Then
                Return node
            End If

            For Each ch In node.Children
                Dim hit = HitTestLeafRec(ch, pt)
                If hit IsNot Nothing Then Return hit
            Next

            ' fallback
            Return node
        End Function

        '-------------------------------------------------------
        ' SPLIT di una cella FOGLIA in 2 (montante o traverso)
        ' ✅ gap centrale = bMM (spessore divisione) -> diventa "vuoto"
        '    quindi le celle NON si sovrappongono al montante/traverso
        '-------------------------------------------------------
        Public Sub SplitCellByDivision(cell As DivCell,
                               t As JsonMontanteTraverso.DivType,
                               ratio As Double,
                               Optional bMM As Single = 0.0F)

            If cell Is Nothing Then Exit Sub
            If Not cell.IsLeaf() Then Exit Sub

            Dim r As RectangleF = cell.RectMM
            If r.Width <= 0 OrElse r.Height <= 0 Then Exit Sub

            Dim rr As Single = CSng(Math.Max(0.01, Math.Min(0.99, ratio)))

            Dim gap As Single = CSng(Math.Max(0.0F, bMM))
            Dim half As Single = gap / 2.0F

            cell.Children.Clear()

            If t = JsonMontanteTraverso.DivType.MONTANTE Then
                '========================
                ' Split verticale (X)
                '========================
                Dim xCenter As Single = r.Left + (r.Width * rr)

                ' "vuoto" montante: [xCenter-half, xCenter+half]
                Dim leftW As Single = (xCenter - half) - r.Left
                Dim rightX As Single = (xCenter + half)
                Dim rightW As Single = r.Right - rightX

                If leftW <= 1.0F OrElse rightW <= 1.0F Then Exit Sub

                Dim leftCell As New DivCell With {
            .Id = NextId(),
            .RectMM = New RectangleF(r.Left, r.Top, leftW, r.Height)
        }

                Dim rightCell As New DivCell With {
            .Id = NextId(),
            .RectMM = New RectangleF(rightX, r.Top, rightW, r.Height)
        }

                cell.Children.Add(leftCell)
                cell.Children.Add(rightCell)

            Else
                '========================
                ' Split orizzontale (Y)
                '========================
                Dim yCenter As Single = r.Top + (r.Height * rr)

                ' "vuoto" traverso: [yCenter-half, yCenter+half]
                Dim topH As Single = (yCenter - half) - r.Top
                Dim botY As Single = (yCenter + half)
                Dim botH As Single = r.Bottom - botY

                If topH <= 1.0F OrElse botH <= 1.0F Then Exit Sub

                Dim topCell As New DivCell With {
            .Id = NextId(),
            .RectMM = New RectangleF(r.Left, r.Top, r.Width, topH)
        }

                Dim bottomCell As New DivCell With {
            .Id = NextId(),
            .RectMM = New RectangleF(r.Left, botY, r.Width, botH)
        }

                cell.Children.Add(topCell)
                cell.Children.Add(bottomCell)
            End If

        End Sub


        '========================================================
        ' GetLeafCells - versione ORDINATA e STABILE
        ' Ordine: TOP crescente, poi LEFT crescente
        ' Questo rende cellIndex deterministico dopo gli split X/Y
        '========================================================
        Public Function GetLeafCells() As List(Of DivCell)
            Dim leaves As New List(Of DivCell)()
            CollectLeaves(Me.Root, leaves)

            ' ORDINE STABILE: top->bottom, poi left->right
            leaves.Sort(Function(a, b)
                            If a Is Nothing AndAlso b Is Nothing Then Return 0
                            If a Is Nothing Then Return 1
                            If b Is Nothing Then Return -1

                            Dim ay As Single = a.RectMM.Top
                            Dim by As Single = b.RectMM.Top
                            If Math.Abs(ay - by) > 0.001F Then
                                Return ay.CompareTo(by)
                            End If

                            Dim ax As Single = a.RectMM.Left
                            Dim bx As Single = b.RectMM.Left
                            Return ax.CompareTo(bx)
                        End Function)

            Return leaves
        End Function

        Private Sub CollectLeaves(node As DivCell, acc As List(Of DivCell))
            If node Is Nothing Then Exit Sub
            If node.IsLeaf() Then
                acc.Add(node)
                Exit Sub
            End If
            For Each ch In node.Children
                CollectLeaves(ch, acc)
            Next
        End Sub




    End Class

End Namespace
