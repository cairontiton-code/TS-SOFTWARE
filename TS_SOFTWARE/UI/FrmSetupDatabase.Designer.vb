<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSetupDatabase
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
        Me.txtPercorsoDb = New System.Windows.Forms.TextBox()
        Me.btnScegliCartella = New System.Windows.Forms.Button()
        Me.btnCreaDb = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblPercorsoArchivi = New System.Windows.Forms.Label()
        Me.txtPercorsoArchivi = New System.Windows.Forms.TextBox()
        Me.btnScegliArchivi = New System.Windows.Forms.Button()
        Me.btnConfermaArchivi = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtPercorsoDb
        '
        Me.txtPercorsoDb.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPercorsoDb.Location = New System.Drawing.Point(12, 48)
        Me.txtPercorsoDb.Name = "txtPercorsoDb"
        Me.txtPercorsoDb.ReadOnly = True
        Me.txtPercorsoDb.Size = New System.Drawing.Size(507, 22)
        Me.txtPercorsoDb.TabIndex = 0
        '
        'btnScegliCartella
        '
        Me.btnScegliCartella.Location = New System.Drawing.Point(525, 27)
        Me.btnScegliCartella.Name = "btnScegliCartella"
        Me.btnScegliCartella.Size = New System.Drawing.Size(114, 43)
        Me.btnScegliCartella.TabIndex = 1
        Me.btnScegliCartella.Text = "Scegli cartella..."
        Me.btnScegliCartella.UseVisualStyleBackColor = True
        '
        'btnCreaDb
        '
        Me.btnCreaDb.Enabled = False
        Me.btnCreaDb.Location = New System.Drawing.Point(645, 27)
        Me.btnCreaDb.Name = "btnCreaDb"
        Me.btnCreaDb.Size = New System.Drawing.Size(114, 43)
        Me.btnCreaDb.TabIndex = 2
        Me.btnCreaDb.Text = "Crea Database"
        Me.btnCreaDb.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Data Base Principale"
        '
        'lblPercorsoArchivi
        '
        Me.lblPercorsoArchivi.AutoSize = True
        Me.lblPercorsoArchivi.Location = New System.Drawing.Point(12, 88)
        Me.lblPercorsoArchivi.Name = "lblPercorsoArchivi"
        Me.lblPercorsoArchivi.Size = New System.Drawing.Size(248, 16)
        Me.lblPercorsoArchivi.TabIndex = 5
        Me.lblPercorsoArchivi.Text = "Percorso archivi tecnici (DXF, BMP, ecc.)"
        '
        'txtPercorsoArchivi
        '
        Me.txtPercorsoArchivi.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPercorsoArchivi.Location = New System.Drawing.Point(12, 107)
        Me.txtPercorsoArchivi.Name = "txtPercorsoArchivi"
        Me.txtPercorsoArchivi.ReadOnly = True
        Me.txtPercorsoArchivi.Size = New System.Drawing.Size(507, 22)
        Me.txtPercorsoArchivi.TabIndex = 4
        '
        'btnScegliArchivi
        '
        Me.btnScegliArchivi.Location = New System.Drawing.Point(525, 86)
        Me.btnScegliArchivi.Name = "btnScegliArchivi"
        Me.btnScegliArchivi.Size = New System.Drawing.Size(114, 43)
        Me.btnScegliArchivi.TabIndex = 6
        Me.btnScegliArchivi.Text = "Sfoglia..."
        Me.btnScegliArchivi.UseVisualStyleBackColor = True
        '
        'btnConfermaArchivi
        '
        Me.btnConfermaArchivi.Location = New System.Drawing.Point(645, 86)
        Me.btnConfermaArchivi.Name = "btnConfermaArchivi"
        Me.btnConfermaArchivi.Size = New System.Drawing.Size(114, 43)
        Me.btnConfermaArchivi.TabIndex = 7
        Me.btnConfermaArchivi.Text = "Crea Database"
        Me.btnConfermaArchivi.UseVisualStyleBackColor = True
        '
        'FrmSetupDatabase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnConfermaArchivi)
        Me.Controls.Add(Me.btnScegliArchivi)
        Me.Controls.Add(Me.lblPercorsoArchivi)
        Me.Controls.Add(Me.txtPercorsoArchivi)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnCreaDb)
        Me.Controls.Add(Me.btnScegliCartella)
        Me.Controls.Add(Me.txtPercorsoDb)
        Me.Name = "FrmSetupDatabase"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "TS - Locale Banco Dati"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtPercorsoDb As TextBox
    Friend WithEvents btnScegliCartella As Button
    Friend WithEvents btnCreaDb As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblPercorsoArchivi As Label
    Friend WithEvents txtPercorsoArchivi As TextBox
    Friend WithEvents btnScegliArchivi As Button
    Friend WithEvents btnConfermaArchivi As Button
End Class
