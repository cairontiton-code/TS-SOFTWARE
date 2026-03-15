<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDettaglioElemento
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla mediante l'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.flpMenu = New System.Windows.Forms.FlowLayoutPanel()
        Me.picTaglioSingolo = New System.Windows.Forms.PictureBox()
        Me.PicTaglioCompleto = New System.Windows.Forms.PictureBox()
        Me.picTagliaZeta = New System.Windows.Forms.PictureBox()
        Me.picProfiloSuplementare = New System.Windows.Forms.PictureBox()
        Me.picSplitMontante = New System.Windows.Forms.PictureBox()
        Me.picSplitTraverso = New System.Windows.Forms.PictureBox()
        Me.PicAnta = New System.Windows.Forms.PictureBox()
        Me.PicVetro = New System.Windows.Forms.PictureBox()
        Me.PicPanello = New System.Windows.Forms.PictureBox()
        Me.picEscludere = New System.Windows.Forms.PictureBox()
        Me.lblElemento = New System.Windows.Forms.Label()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.PicFermaVetro = New System.Windows.Forms.PictureBox()
        Me.flpMenu.SuspendLayout()
        CType(Me.picTaglioSingolo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicTaglioCompleto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picTagliaZeta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProfiloSuplementare, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picSplitMontante, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picSplitTraverso, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicAnta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicVetro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicPanello, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picEscludere, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicFermaVetro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'flpMenu
        '
        Me.flpMenu.BackColor = System.Drawing.Color.Gray
        Me.flpMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flpMenu.Controls.Add(Me.picTaglioSingolo)
        Me.flpMenu.Controls.Add(Me.PicTaglioCompleto)
        Me.flpMenu.Controls.Add(Me.picTagliaZeta)
        Me.flpMenu.Controls.Add(Me.picProfiloSuplementare)
        Me.flpMenu.Controls.Add(Me.picSplitMontante)
        Me.flpMenu.Controls.Add(Me.picSplitTraverso)
        Me.flpMenu.Controls.Add(Me.PicAnta)
        Me.flpMenu.Controls.Add(Me.PicVetro)
        Me.flpMenu.Controls.Add(Me.PicPanello)
        Me.flpMenu.Controls.Add(Me.PicFermaVetro)
        Me.flpMenu.Controls.Add(Me.picEscludere)
        Me.flpMenu.Dock = System.Windows.Forms.DockStyle.Top
        Me.flpMenu.Location = New System.Drawing.Point(0, 0)
        Me.flpMenu.Name = "flpMenu"
        Me.flpMenu.Size = New System.Drawing.Size(1009, 78)
        Me.flpMenu.TabIndex = 5
        Me.flpMenu.WrapContents = False
        '
        'picTaglioSingolo
        '
        Me.picTaglioSingolo.BackColor = System.Drawing.Color.White
        Me.picTaglioSingolo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picTaglioSingolo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picTaglioSingolo.Image = Global.TS_SOFTWARE.My.Resources.Resources.Taglio_Singlo1
        Me.picTaglioSingolo.Location = New System.Drawing.Point(3, 3)
        Me.picTaglioSingolo.Name = "picTaglioSingolo"
        Me.picTaglioSingolo.Size = New System.Drawing.Size(70, 70)
        Me.picTaglioSingolo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picTaglioSingolo.TabIndex = 3
        Me.picTaglioSingolo.TabStop = False
        '
        'PicTaglioCompleto
        '
        Me.PicTaglioCompleto.BackColor = System.Drawing.Color.White
        Me.PicTaglioCompleto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicTaglioCompleto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicTaglioCompleto.Image = Global.TS_SOFTWARE.My.Resources.Resources.Taglio_Totale
        Me.PicTaglioCompleto.Location = New System.Drawing.Point(79, 3)
        Me.PicTaglioCompleto.Name = "PicTaglioCompleto"
        Me.PicTaglioCompleto.Size = New System.Drawing.Size(70, 70)
        Me.PicTaglioCompleto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicTaglioCompleto.TabIndex = 4
        Me.PicTaglioCompleto.TabStop = False
        '
        'picTagliaZeta
        '
        Me.picTagliaZeta.BackColor = System.Drawing.Color.White
        Me.picTagliaZeta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picTagliaZeta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picTagliaZeta.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_forbice_53
        Me.picTagliaZeta.Location = New System.Drawing.Point(155, 3)
        Me.picTagliaZeta.Name = "picTagliaZeta"
        Me.picTagliaZeta.Size = New System.Drawing.Size(70, 70)
        Me.picTagliaZeta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picTagliaZeta.TabIndex = 0
        Me.picTagliaZeta.TabStop = False
        Me.picTagliaZeta.Visible = False
        '
        'picProfiloSuplementare
        '
        Me.picProfiloSuplementare.BackColor = System.Drawing.Color.White
        Me.picProfiloSuplementare.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picProfiloSuplementare.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picProfiloSuplementare.Image = Global.TS_SOFTWARE.My.Resources.Resources.ICON_ACCOPIATORE
        Me.picProfiloSuplementare.Location = New System.Drawing.Point(231, 3)
        Me.picProfiloSuplementare.Name = "picProfiloSuplementare"
        Me.picProfiloSuplementare.Size = New System.Drawing.Size(70, 70)
        Me.picProfiloSuplementare.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picProfiloSuplementare.TabIndex = 1
        Me.picProfiloSuplementare.TabStop = False
        Me.picProfiloSuplementare.Visible = False
        '
        'picSplitMontante
        '
        Me.picSplitMontante.BackColor = System.Drawing.Color.White
        Me.picSplitMontante.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picSplitMontante.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picSplitMontante.Image = Global.TS_SOFTWARE.My.Resources.Resources.ico_montante
        Me.picSplitMontante.Location = New System.Drawing.Point(307, 3)
        Me.picSplitMontante.Name = "picSplitMontante"
        Me.picSplitMontante.Size = New System.Drawing.Size(70, 70)
        Me.picSplitMontante.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSplitMontante.TabIndex = 5
        Me.picSplitMontante.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picSplitMontante, "Inserire un Traversso")
        Me.picSplitMontante.Visible = False
        '
        'picSplitTraverso
        '
        Me.picSplitTraverso.BackColor = System.Drawing.Color.White
        Me.picSplitTraverso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picSplitTraverso.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picSplitTraverso.Image = Global.TS_SOFTWARE.My.Resources.Resources.ico_traverso
        Me.picSplitTraverso.Location = New System.Drawing.Point(383, 3)
        Me.picSplitTraverso.Name = "picSplitTraverso"
        Me.picSplitTraverso.Size = New System.Drawing.Size(70, 70)
        Me.picSplitTraverso.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSplitTraverso.TabIndex = 6
        Me.picSplitTraverso.TabStop = False
        Me.ToolTip1.SetToolTip(Me.picSplitTraverso, "Inserire un Montante")
        Me.picSplitTraverso.Visible = False
        '
        'PicAnta
        '
        Me.PicAnta.BackColor = System.Drawing.Color.White
        Me.PicAnta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicAnta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicAnta.Image = Global.TS_SOFTWARE.My.Resources.Resources.icon_anta
        Me.PicAnta.Location = New System.Drawing.Point(459, 3)
        Me.PicAnta.Name = "PicAnta"
        Me.PicAnta.Size = New System.Drawing.Size(70, 70)
        Me.PicAnta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicAnta.TabIndex = 7
        Me.PicAnta.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PicAnta, "Ante")
        '
        'PicVetro
        '
        Me.PicVetro.BackColor = System.Drawing.Color.White
        Me.PicVetro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicVetro.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicVetro.Image = Global.TS_SOFTWARE.My.Resources.Resources.ico_vetro
        Me.PicVetro.Location = New System.Drawing.Point(535, 3)
        Me.PicVetro.Name = "PicVetro"
        Me.PicVetro.Size = New System.Drawing.Size(70, 70)
        Me.PicVetro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicVetro.TabIndex = 8
        Me.PicVetro.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PicVetro, "Vetraggio")
        '
        'PicPanello
        '
        Me.PicPanello.BackColor = System.Drawing.Color.White
        Me.PicPanello.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicPanello.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicPanello.Image = Global.TS_SOFTWARE.My.Resources.Resources.ico_pannello
        Me.PicPanello.Location = New System.Drawing.Point(611, 3)
        Me.PicPanello.Name = "PicPanello"
        Me.PicPanello.Size = New System.Drawing.Size(70, 70)
        Me.PicPanello.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicPanello.TabIndex = 9
        Me.PicPanello.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PicPanello, "Panelli")
        '
        'picEscludere
        '
        Me.picEscludere.BackColor = System.Drawing.Color.White
        Me.picEscludere.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picEscludere.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picEscludere.Image = Global.TS_SOFTWARE.My.Resources.Resources.icons8_cestino_della_spazzatura_94
        Me.picEscludere.Location = New System.Drawing.Point(763, 3)
        Me.picEscludere.Name = "picEscludere"
        Me.picEscludere.Size = New System.Drawing.Size(70, 70)
        Me.picEscludere.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picEscludere.TabIndex = 2
        Me.picEscludere.TabStop = False
        '
        'lblElemento
        '
        Me.lblElemento.AutoSize = True
        Me.lblElemento.Location = New System.Drawing.Point(26, 210)
        Me.lblElemento.Name = "lblElemento"
        Me.lblElemento.Size = New System.Drawing.Size(48, 16)
        Me.lblElemento.TabIndex = 4
        Me.lblElemento.Text = "Label1"
        '
        'PicFermaVetro
        '
        Me.PicFermaVetro.BackColor = System.Drawing.Color.White
        Me.PicFermaVetro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicFermaVetro.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicFermaVetro.Image = Global.TS_SOFTWARE.My.Resources.Resources.icon_FermaVetro
        Me.PicFermaVetro.Location = New System.Drawing.Point(687, 3)
        Me.PicFermaVetro.Name = "PicFermaVetro"
        Me.PicFermaVetro.Size = New System.Drawing.Size(70, 70)
        Me.PicFermaVetro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicFermaVetro.TabIndex = 10
        Me.PicFermaVetro.TabStop = False
        Me.ToolTip1.SetToolTip(Me.PicFermaVetro, "Ferma Vetro")
        '
        'FrmDettaglioElemento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1009, 285)
        Me.Controls.Add(Me.flpMenu)
        Me.Controls.Add(Me.lblElemento)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDettaglioElemento"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FrmDettaglioElemento"
        Me.flpMenu.ResumeLayout(False)
        CType(Me.picTaglioSingolo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicTaglioCompleto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picTagliaZeta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProfiloSuplementare, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picSplitMontante, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picSplitTraverso, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicAnta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicVetro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicPanello, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picEscludere, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicFermaVetro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents flpMenu As FlowLayoutPanel
    Friend WithEvents picTaglioSingolo As PictureBox
    Friend WithEvents PicTaglioCompleto As PictureBox
    Friend WithEvents picTagliaZeta As PictureBox
    Friend WithEvents picProfiloSuplementare As PictureBox
    Friend WithEvents picSplitMontante As PictureBox
    Friend WithEvents picSplitTraverso As PictureBox
    Friend WithEvents picEscludere As PictureBox
    Friend WithEvents lblElemento As Label
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents PicAnta As PictureBox
    Friend WithEvents PicVetro As PictureBox
    Friend WithEvents PicPanello As PictureBox
    Friend WithEvents PicFermaVetro As PictureBox
End Class
