<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMetodiPagamento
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
        Me.pnlSinistra = New System.Windows.Forms.Panel()
        Me.pnlBottoni = New System.Windows.Forms.Panel()
        Me.btnElimina = New System.Windows.Forms.Button()
        Me.btnSalva = New System.Windows.Forms.Button()
        Me.btnNuovo = New System.Windows.Forms.Button()
        Me.dgvMetodi = New System.Windows.Forms.DataGridView()
        Me.pnlDestra = New System.Windows.Forms.Panel()
        Me.gbScadenza = New System.Windows.Forms.GroupBox()
        Me.dgvScaglioni = New System.Windows.Forms.DataGridView()
        Me.chkGiaSaldato = New System.Windows.Forms.CheckBox()
        Me.rdoScaglioni = New System.Windows.Forms.RadioButton()
        Me.rdoImmediata = New System.Windows.Forms.RadioButton()
        Me.cmbModalita = New System.Windows.Forms.ComboBox()
        Me.lblModalita = New System.Windows.Forms.Label()
        Me.txtNomePagamento = New System.Windows.Forms.TextBox()
        Me.lblNomePagamento = New System.Windows.Forms.Label()
        Me.pnlSinistra.SuspendLayout()
        Me.pnlBottoni.SuspendLayout()
        CType(Me.dgvMetodi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDestra.SuspendLayout()
        Me.gbScadenza.SuspendLayout()
        CType(Me.dgvScaglioni, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlSinistra
        '
        Me.pnlSinistra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSinistra.Controls.Add(Me.pnlBottoni)
        Me.pnlSinistra.Controls.Add(Me.dgvMetodi)
        Me.pnlSinistra.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSinistra.Location = New System.Drawing.Point(0, 0)
        Me.pnlSinistra.Name = "pnlSinistra"
        Me.pnlSinistra.Size = New System.Drawing.Size(380, 449)
        Me.pnlSinistra.TabIndex = 0
        '
        'pnlBottoni
        '
        Me.pnlBottoni.Controls.Add(Me.btnElimina)
        Me.pnlBottoni.Controls.Add(Me.btnSalva)
        Me.pnlBottoni.Controls.Add(Me.btnNuovo)
        Me.pnlBottoni.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottoni.Location = New System.Drawing.Point(0, 387)
        Me.pnlBottoni.Name = "pnlBottoni"
        Me.pnlBottoni.Size = New System.Drawing.Size(378, 60)
        Me.pnlBottoni.TabIndex = 1
        '
        'btnElimina
        '
        Me.btnElimina.Location = New System.Drawing.Point(223, 12)
        Me.btnElimina.Name = "btnElimina"
        Me.btnElimina.Size = New System.Drawing.Size(100, 35)
        Me.btnElimina.TabIndex = 2
        Me.btnElimina.Text = "Elimina"
        Me.btnElimina.UseVisualStyleBackColor = True
        '
        'btnSalva
        '
        Me.btnSalva.Location = New System.Drawing.Point(117, 12)
        Me.btnSalva.Name = "btnSalva"
        Me.btnSalva.Size = New System.Drawing.Size(100, 35)
        Me.btnSalva.TabIndex = 1
        Me.btnSalva.Text = "Salva"
        Me.btnSalva.UseVisualStyleBackColor = True
        '
        'btnNuovo
        '
        Me.btnNuovo.Location = New System.Drawing.Point(11, 12)
        Me.btnNuovo.Name = "btnNuovo"
        Me.btnNuovo.Size = New System.Drawing.Size(100, 35)
        Me.btnNuovo.TabIndex = 0
        Me.btnNuovo.Text = "Nuovo"
        Me.btnNuovo.UseVisualStyleBackColor = True
        '
        'dgvMetodi
        '
        Me.dgvMetodi.AllowUserToAddRows = False
        Me.dgvMetodi.AllowUserToDeleteRows = False
        Me.dgvMetodi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMetodi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvMetodi.Location = New System.Drawing.Point(0, 0)
        Me.dgvMetodi.MultiSelect = False
        Me.dgvMetodi.Name = "dgvMetodi"
        Me.dgvMetodi.ReadOnly = True
        Me.dgvMetodi.RowHeadersWidth = 51
        Me.dgvMetodi.RowTemplate.Height = 24
        Me.dgvMetodi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMetodi.Size = New System.Drawing.Size(378, 447)
        Me.dgvMetodi.TabIndex = 0
        '
        'pnlDestra
        '
        Me.pnlDestra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDestra.Controls.Add(Me.gbScadenza)
        Me.pnlDestra.Controls.Add(Me.cmbModalita)
        Me.pnlDestra.Controls.Add(Me.lblModalita)
        Me.pnlDestra.Controls.Add(Me.txtNomePagamento)
        Me.pnlDestra.Controls.Add(Me.lblNomePagamento)
        Me.pnlDestra.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDestra.Location = New System.Drawing.Point(380, 0)
        Me.pnlDestra.Name = "pnlDestra"
        Me.pnlDestra.Size = New System.Drawing.Size(477, 449)
        Me.pnlDestra.TabIndex = 1
        '
        'gbScadenza
        '
        Me.gbScadenza.Controls.Add(Me.dgvScaglioni)
        Me.gbScadenza.Controls.Add(Me.chkGiaSaldato)
        Me.gbScadenza.Controls.Add(Me.rdoScaglioni)
        Me.gbScadenza.Controls.Add(Me.rdoImmediata)
        Me.gbScadenza.Location = New System.Drawing.Point(8, 128)
        Me.gbScadenza.Name = "gbScadenza"
        Me.gbScadenza.Size = New System.Drawing.Size(464, 316)
        Me.gbScadenza.TabIndex = 4
        Me.gbScadenza.TabStop = False
        Me.gbScadenza.Text = "Scadenza"
        '
        'dgvScaglioni
        '
        Me.dgvScaglioni.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvScaglioni.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvScaglioni.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgvScaglioni.Location = New System.Drawing.Point(15, 91)
        Me.dgvScaglioni.Name = "dgvScaglioni"
        Me.dgvScaglioni.RowHeadersVisible = False
        Me.dgvScaglioni.RowHeadersWidth = 51
        Me.dgvScaglioni.RowTemplate.Height = 24
        Me.dgvScaglioni.Size = New System.Drawing.Size(441, 215)
        Me.dgvScaglioni.TabIndex = 3
        '
        'chkGiaSaldato
        '
        Me.chkGiaSaldato.AutoSize = True
        Me.chkGiaSaldato.Location = New System.Drawing.Point(136, 31)
        Me.chkGiaSaldato.Name = "chkGiaSaldato"
        Me.chkGiaSaldato.Size = New System.Drawing.Size(100, 20)
        Me.chkGiaSaldato.TabIndex = 2
        Me.chkGiaSaldato.Text = "Già Saldata"
        Me.chkGiaSaldato.UseVisualStyleBackColor = True
        '
        'rdoScaglioni
        '
        Me.rdoScaglioni.AutoSize = True
        Me.rdoScaglioni.Location = New System.Drawing.Point(15, 56)
        Me.rdoScaglioni.Name = "rdoScaglioni"
        Me.rdoScaglioni.Size = New System.Drawing.Size(84, 20)
        Me.rdoScaglioni.TabIndex = 1
        Me.rdoScaglioni.Text = "Scaglioni"
        Me.rdoScaglioni.UseVisualStyleBackColor = True
        '
        'rdoImmediata
        '
        Me.rdoImmediata.AutoSize = True
        Me.rdoImmediata.Checked = True
        Me.rdoImmediata.Location = New System.Drawing.Point(15, 30)
        Me.rdoImmediata.Name = "rdoImmediata"
        Me.rdoImmediata.Size = New System.Drawing.Size(91, 20)
        Me.rdoImmediata.TabIndex = 0
        Me.rdoImmediata.TabStop = True
        Me.rdoImmediata.Text = "Immediata"
        Me.rdoImmediata.UseVisualStyleBackColor = True
        '
        'cmbModalita
        '
        Me.cmbModalita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbModalita.FormattingEnabled = True
        Me.cmbModalita.Location = New System.Drawing.Point(8, 80)
        Me.cmbModalita.Name = "cmbModalita"
        Me.cmbModalita.Size = New System.Drawing.Size(458, 24)
        Me.cmbModalita.TabIndex = 3
        '
        'lblModalita
        '
        Me.lblModalita.AutoSize = True
        Me.lblModalita.Location = New System.Drawing.Point(5, 61)
        Me.lblModalita.Name = "lblModalita"
        Me.lblModalita.Size = New System.Drawing.Size(146, 16)
        Me.lblModalita.TabIndex = 2
        Me.lblModalita.Text = "Modalità di Pagamento"
        '
        'txtNomePagamento
        '
        Me.txtNomePagamento.Location = New System.Drawing.Point(8, 27)
        Me.txtNomePagamento.Name = "txtNomePagamento"
        Me.txtNomePagamento.Size = New System.Drawing.Size(458, 22)
        Me.txtNomePagamento.TabIndex = 1
        '
        'lblNomePagamento
        '
        Me.lblNomePagamento.AutoSize = True
        Me.lblNomePagamento.Location = New System.Drawing.Point(5, 8)
        Me.lblNomePagamento.Name = "lblNomePagamento"
        Me.lblNomePagamento.Size = New System.Drawing.Size(117, 16)
        Me.lblNomePagamento.TabIndex = 0
        Me.lblNomePagamento.Text = "Nome Pagamento"
        '
        'FrmMetodiPagamento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(857, 449)
        Me.Controls.Add(Me.pnlDestra)
        Me.Controls.Add(Me.pnlSinistra)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(900, 550)
        Me.MinimizeBox = False
        Me.Name = "FrmMetodiPagamento"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Metodi di Pagamento"
        Me.pnlSinistra.ResumeLayout(False)
        Me.pnlBottoni.ResumeLayout(False)
        CType(Me.dgvMetodi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDestra.ResumeLayout(False)
        Me.pnlDestra.PerformLayout()
        Me.gbScadenza.ResumeLayout(False)
        Me.gbScadenza.PerformLayout()
        CType(Me.dgvScaglioni, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlSinistra As Panel
    Friend WithEvents dgvMetodi As DataGridView
    Friend WithEvents pnlDestra As Panel
    Friend WithEvents pnlBottoni As Panel
    Friend WithEvents btnElimina As Button
    Friend WithEvents btnSalva As Button
    Friend WithEvents btnNuovo As Button
    Friend WithEvents gbScadenza As GroupBox
    Friend WithEvents rdoImmediata As RadioButton
    Friend WithEvents cmbModalita As ComboBox
    Friend WithEvents lblModalita As Label
    Friend WithEvents txtNomePagamento As TextBox
    Friend WithEvents lblNomePagamento As Label
    Friend WithEvents dgvScaglioni As DataGridView
    Friend WithEvents chkGiaSaldato As CheckBox
    Friend WithEvents rdoScaglioni As RadioButton
End Class
