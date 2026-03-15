<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegoleMateriaPrima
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
        Me.btnAnnulla = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.lblTitolo = New System.Windows.Forms.Label()
        Me.lblNomeRegola = New System.Windows.Forms.Label()
        Me.txtNomeRegola = New System.Windows.Forms.TextBox()
        Me.lblTipoRegola = New System.Windows.Forms.Label()
        Me.cmbTipoRegola = New System.Windows.Forms.ComboBox()
        Me.chkAttiva = New System.Windows.Forms.CheckBox()
        Me.dtRegole = New System.Windows.Forms.DataGridView()
        Me.btnAggiungiRegola = New System.Windows.Forms.Button()
        CType(Me.dtRegole, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnAnnulla
        '
        Me.btnAnnulla.Location = New System.Drawing.Point(15, 28)
        Me.btnAnnulla.Name = "btnAnnulla"
        Me.btnAnnulla.Size = New System.Drawing.Size(75, 23)
        Me.btnAnnulla.TabIndex = 0
        Me.btnAnnulla.Text = "Annulla"
        Me.btnAnnulla.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Location = New System.Drawing.Point(96, 28)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(147, 23)
        Me.btnSalva.TabIndex = 1
        Me.btnSalva.Text = "Salva Regola"
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'lblTitolo
        '
        Me.lblTitolo.AutoSize = True
        Me.lblTitolo.Location = New System.Drawing.Point(12, 9)
        Me.lblTitolo.Name = "lblTitolo"
        Me.lblTitolo.Size = New System.Drawing.Size(195, 16)
        Me.lblTitolo.TabIndex = 2
        Me.lblTitolo.Text = "Gestione Regole Materia Prima"
        '
        'lblNomeRegola
        '
        Me.lblNomeRegola.AutoSize = True
        Me.lblNomeRegola.Location = New System.Drawing.Point(12, 71)
        Me.lblNomeRegola.Name = "lblNomeRegola"
        Me.lblNomeRegola.Size = New System.Drawing.Size(95, 16)
        Me.lblNomeRegola.TabIndex = 3
        Me.lblNomeRegola.Text = "Nome Regola:"
        '
        'txtNomeRegola
        '
        Me.txtNomeRegola.Location = New System.Drawing.Point(113, 68)
        Me.txtNomeRegola.Name = "txtNomeRegola"
        Me.txtNomeRegola.Size = New System.Drawing.Size(312, 22)
        Me.txtNomeRegola.TabIndex = 4
        '
        'lblTipoRegola
        '
        Me.lblTipoRegola.AutoSize = True
        Me.lblTipoRegola.Location = New System.Drawing.Point(431, 68)
        Me.lblTipoRegola.Name = "lblTipoRegola"
        Me.lblTipoRegola.Size = New System.Drawing.Size(86, 16)
        Me.lblTipoRegola.TabIndex = 5
        Me.lblTipoRegola.Text = "Tipo Regola:"
        '
        'cmbTipoRegola
        '
        Me.cmbTipoRegola.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoRegola.FormattingEnabled = True
        Me.cmbTipoRegola.Items.AddRange(New Object() {"Quantità", "Taglio", "Esclusione"})
        Me.cmbTipoRegola.Location = New System.Drawing.Point(523, 68)
        Me.cmbTipoRegola.Name = "cmbTipoRegola"
        Me.cmbTipoRegola.Size = New System.Drawing.Size(174, 24)
        Me.cmbTipoRegola.TabIndex = 6
        '
        'chkAttiva
        '
        Me.chkAttiva.AutoSize = True
        Me.chkAttiva.Checked = True
        Me.chkAttiva.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAttiva.Location = New System.Drawing.Point(629, 29)
        Me.chkAttiva.Name = "chkAttiva"
        Me.chkAttiva.Size = New System.Drawing.Size(62, 20)
        Me.chkAttiva.TabIndex = 7
        Me.chkAttiva.Text = "Attiva"
        Me.chkAttiva.UseVisualStyleBackColor = True
        '
        'dtRegole
        '
        Me.dtRegole.AllowUserToAddRows = False
        Me.dtRegole.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtRegole.Location = New System.Drawing.Point(15, 109)
        Me.dtRegole.MultiSelect = False
        Me.dtRegole.Name = "dtRegole"
        Me.dtRegole.RowHeadersVisible = False
        Me.dtRegole.RowHeadersWidth = 51
        Me.dtRegole.RowTemplate.Height = 24
        Me.dtRegole.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtRegole.Size = New System.Drawing.Size(752, 150)
        Me.dtRegole.TabIndex = 8
        '
        'btnAggiungiRegola
        '
        Me.btnAggiungiRegola.Location = New System.Drawing.Point(12, 265)
        Me.btnAggiungiRegola.Name = "btnAggiungiRegola"
        Me.btnAggiungiRegola.Size = New System.Drawing.Size(145, 36)
        Me.btnAggiungiRegola.TabIndex = 9
        Me.btnAggiungiRegola.Text = "+ Aggiungi Regola"
        Me.btnAggiungiRegola.UseVisualStyleBackColor = True
        '
        'FrmRegoleMateriaPrima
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
        Me.Name = "FrmRegoleMateriaPrima"
        Me.Text = "FrmRegoleMateriaPrima"
        CType(Me.dtRegole, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAnnulla As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents lblTitolo As Label
    Friend WithEvents lblNomeRegola As Label
    Friend WithEvents txtNomeRegola As TextBox
    Friend WithEvents lblTipoRegola As Label
    Friend WithEvents cmbTipoRegola As ComboBox
    Friend WithEvents chkAttiva As CheckBox
    Friend WithEvents dtRegole As DataGridView
    Friend WithEvents btnAggiungiRegola As Button
End Class
