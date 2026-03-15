<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegoleTaglioProfilo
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
        Me.btnAggiungiRegola = New System.Windows.Forms.Button()
        Me.dtRegole = New System.Windows.Forms.DataGridView()
        Me.chkAttiva = New System.Windows.Forms.CheckBox()
        Me.cmbTipoRegola = New System.Windows.Forms.ComboBox()
        Me.lblTipoRegola = New System.Windows.Forms.Label()
        Me.txtNomeRegola = New System.Windows.Forms.TextBox()
        Me.lblNomeRegola = New System.Windows.Forms.Label()
        Me.lblTitolo = New System.Windows.Forms.Label()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnAnnulla = New System.Windows.Forms.Button()
        CType(Me.dtRegole, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnAggiungiRegola
        '
        Me.btnAggiungiRegola.Location = New System.Drawing.Point(23, 335)
        Me.btnAggiungiRegola.Name = "btnAggiungiRegola"
        Me.btnAggiungiRegola.Size = New System.Drawing.Size(145, 36)
        Me.btnAggiungiRegola.TabIndex = 19
        Me.btnAggiungiRegola.Text = "+ Aggiungi Regola"
        Me.btnAggiungiRegola.UseVisualStyleBackColor = True
        '
        'dtRegole
        '
        Me.dtRegole.AllowUserToAddRows = False
        Me.dtRegole.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtRegole.Location = New System.Drawing.Point(26, 179)
        Me.dtRegole.MultiSelect = False
        Me.dtRegole.Name = "dtRegole"
        Me.dtRegole.RowHeadersVisible = False
        Me.dtRegole.RowHeadersWidth = 51
        Me.dtRegole.RowTemplate.Height = 24
        Me.dtRegole.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtRegole.Size = New System.Drawing.Size(752, 150)
        Me.dtRegole.TabIndex = 18
        '
        'chkAttiva
        '
        Me.chkAttiva.AutoSize = True
        Me.chkAttiva.Checked = True
        Me.chkAttiva.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAttiva.Location = New System.Drawing.Point(640, 99)
        Me.chkAttiva.Name = "chkAttiva"
        Me.chkAttiva.Size = New System.Drawing.Size(62, 20)
        Me.chkAttiva.TabIndex = 17
        Me.chkAttiva.Text = "Attiva"
        Me.chkAttiva.UseVisualStyleBackColor = True
        '
        'cmbTipoRegola
        '
        Me.cmbTipoRegola.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoRegola.FormattingEnabled = True
        Me.cmbTipoRegola.Items.AddRange(New Object() {"Quantità", "Taglio", "Esclusione"})
        Me.cmbTipoRegola.Location = New System.Drawing.Point(534, 138)
        Me.cmbTipoRegola.Name = "cmbTipoRegola"
        Me.cmbTipoRegola.Size = New System.Drawing.Size(174, 24)
        Me.cmbTipoRegola.TabIndex = 16
        '
        'lblTipoRegola
        '
        Me.lblTipoRegola.AutoSize = True
        Me.lblTipoRegola.Location = New System.Drawing.Point(442, 138)
        Me.lblTipoRegola.Name = "lblTipoRegola"
        Me.lblTipoRegola.Size = New System.Drawing.Size(86, 16)
        Me.lblTipoRegola.TabIndex = 15
        Me.lblTipoRegola.Text = "Tipo Regola:"
        '
        'txtNomeRegola
        '
        Me.txtNomeRegola.Location = New System.Drawing.Point(124, 138)
        Me.txtNomeRegola.Name = "txtNomeRegola"
        Me.txtNomeRegola.Size = New System.Drawing.Size(312, 22)
        Me.txtNomeRegola.TabIndex = 14
        '
        'lblNomeRegola
        '
        Me.lblNomeRegola.AutoSize = True
        Me.lblNomeRegola.Location = New System.Drawing.Point(23, 141)
        Me.lblNomeRegola.Name = "lblNomeRegola"
        Me.lblNomeRegola.Size = New System.Drawing.Size(95, 16)
        Me.lblNomeRegola.TabIndex = 13
        Me.lblNomeRegola.Text = "Nome Regola:"
        '
        'lblTitolo
        '
        Me.lblTitolo.AutoSize = True
        Me.lblTitolo.Location = New System.Drawing.Point(23, 79)
        Me.lblTitolo.Name = "lblTitolo"
        Me.lblTitolo.Size = New System.Drawing.Size(195, 16)
        Me.lblTitolo.TabIndex = 12
        Me.lblTitolo.Text = "Gestione Regole Materia Prima"
        '
        'btnSalva
        '
        Me.btnSalva.Location = New System.Drawing.Point(107, 98)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(147, 23)
        Me.btnSalva.TabIndex = 11
        Me.btnSalva.Text = "Salva Regola"
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Location = New System.Drawing.Point(26, 98)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(75, 23)
        Me.btnAnnulla.TabIndex = 10
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'FrmRegoleTaglioProfilo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnAggiungiRegola)
        Me.Controls.Add(Me.dtRegole)
        Me.Controls.Add(Me.chkAttiva)
        Me.Controls.Add(Me.cmbTipoRegola)
        Me.Controls.Add(Me.lblTipoRegola)
        Me.Controls.Add(Me.txtNomeRegola)
        Me.Controls.Add(Me.lblNomeRegola)
        Me.Controls.Add(Me.lblTitolo)
        Me.Controls.Add(Me.btnSalva)
        Me.Controls.Add(Me.btnAnnulla)
        Me.Name = "FrmRegoleTaglioProfilo"
        Me.Text = "FrmRegoleTaglioProfilo"
        CType(Me.dtRegole, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAggiungiRegola As Button
    Friend WithEvents dtRegole As DataGridView
    Friend WithEvents chkAttiva As CheckBox
    Friend WithEvents cmbTipoRegola As ComboBox
    Friend WithEvents lblTipoRegola As Label
    Friend WithEvents txtNomeRegola As TextBox
    Friend WithEvents lblNomeRegola As Label
    Friend WithEvents lblTitolo As Label
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnAnnulla As Button
End Class
