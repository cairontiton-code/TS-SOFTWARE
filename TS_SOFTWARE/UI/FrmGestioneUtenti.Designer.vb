<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGestioneUtenti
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
        Me.dgvUtenti = New System.Windows.Forms.DataGridView()
        Me.txtNewUser = New System.Windows.Forms.TextBox()
        Me.txtNewPin = New System.Windows.Forms.TextBox()
        Me.btnCreaUtente = New System.Windows.Forms.Button()
        Me.btnToggleAttivo = New System.Windows.Forms.Button()
        Me.btnRicarica = New System.Windows.Forms.Button()
        Me.btnResetPin = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lstRuoliUtente = New System.Windows.Forms.ListBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbRuoliDisponibili = New System.Windows.Forms.ComboBox()
        Me.btnAssegnaRuolo = New System.Windows.Forms.Button()
        Me.btnRimuoviRuolo = New System.Windows.Forms.Button()
        CType(Me.dgvUtenti, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvUtenti
        '
        Me.dgvUtenti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUtenti.Dock = System.Windows.Forms.DockStyle.Top
        Me.dgvUtenti.Location = New System.Drawing.Point(0, 0)
        Me.dgvUtenti.Name = "dgvUtenti"
        Me.dgvUtenti.RowHeadersWidth = 51
        Me.dgvUtenti.RowTemplate.Height = 24
        Me.dgvUtenti.Size = New System.Drawing.Size(907, 342)
        Me.dgvUtenti.TabIndex = 0
        '
        'txtNewUser
        '
        Me.txtNewUser.Location = New System.Drawing.Point(12, 364)
        Me.txtNewUser.Name = "txtNewUser"
        Me.txtNewUser.Size = New System.Drawing.Size(100, 22)
        Me.txtNewUser.TabIndex = 1
        '
        'txtNewPin
        '
        Me.txtNewPin.Location = New System.Drawing.Point(118, 364)
        Me.txtNewPin.Name = "txtNewPin"
        Me.txtNewPin.Size = New System.Drawing.Size(100, 22)
        Me.txtNewPin.TabIndex = 2
        Me.txtNewPin.UseSystemPasswordChar = True
        '
        'btnCreaUtente
        '
        Me.btnCreaUtente.Location = New System.Drawing.Point(224, 364)
        Me.btnCreaUtente.Name = "btnCreaUtente"
        Me.btnCreaUtente.Size = New System.Drawing.Size(81, 23)
        Me.btnCreaUtente.TabIndex = 3
        Me.btnCreaUtente.Text = "Crea utente"
        Me.btnCreaUtente.UseVisualStyleBackColor = True
        '
        'btnToggleAttivo
        '
        Me.btnToggleAttivo.Location = New System.Drawing.Point(311, 348)
        Me.btnToggleAttivo.Name = "btnToggleAttivo"
        Me.btnToggleAttivo.Size = New System.Drawing.Size(186, 45)
        Me.btnToggleAttivo.TabIndex = 4
        Me.btnToggleAttivo.Text = "Attiva / Disattiva selezionato"
        Me.btnToggleAttivo.UseVisualStyleBackColor = True
        '
        'btnRicarica
        '
        Me.btnRicarica.Location = New System.Drawing.Point(503, 348)
        Me.btnRicarica.Name = "btnRicarica"
        Me.btnRicarica.Size = New System.Drawing.Size(75, 23)
        Me.btnRicarica.TabIndex = 5
        Me.btnRicarica.Text = "Ricarica"
        Me.btnRicarica.UseVisualStyleBackColor = True
        '
        'btnResetPin
        '
        Me.btnResetPin.Location = New System.Drawing.Point(503, 377)
        Me.btnResetPin.Name = "btnResetPin"
        Me.btnResetPin.Size = New System.Drawing.Size(75, 23)
        Me.btnResetPin.TabIndex = 6
        Me.btnResetPin.Text = "Reset PIN"
        Me.btnResetPin.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 419)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(149, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Ruoli utente selezionato"
        '
        'lstRuoliUtente
        '
        Me.lstRuoliUtente.FormattingEnabled = True
        Me.lstRuoliUtente.ItemHeight = 16
        Me.lstRuoliUtente.Location = New System.Drawing.Point(13, 450)
        Me.lstRuoliUtente.Name = "lstRuoliUtente"
        Me.lstRuoliUtente.Size = New System.Drawing.Size(159, 84)
        Me.lstRuoliUtente.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(205, 419)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(102, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Ruoli disponibili"
        '
        'cmbRuoliDisponibili
        '
        Me.cmbRuoliDisponibili.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRuoliDisponibili.FormattingEnabled = True
        Me.cmbRuoliDisponibili.Location = New System.Drawing.Point(210, 455)
        Me.cmbRuoliDisponibili.Name = "cmbRuoliDisponibili"
        Me.cmbRuoliDisponibili.Size = New System.Drawing.Size(189, 24)
        Me.cmbRuoliDisponibili.TabIndex = 10
        '
        'btnAssegnaRuolo
        '
        Me.btnAssegnaRuolo.Location = New System.Drawing.Point(213, 495)
        Me.btnAssegnaRuolo.Name = "btnAssegnaRuolo"
        Me.btnAssegnaRuolo.Size = New System.Drawing.Size(185, 38)
        Me.btnAssegnaRuolo.TabIndex = 11
        Me.btnAssegnaRuolo.Text = "Assegna ruolo"
        Me.btnAssegnaRuolo.UseVisualStyleBackColor = True
        '
        'btnRimuoviRuolo
        '
        Me.btnRimuoviRuolo.Location = New System.Drawing.Point(417, 496)
        Me.btnRimuoviRuolo.Name = "btnRimuoviRuolo"
        Me.btnRimuoviRuolo.Size = New System.Drawing.Size(185, 38)
        Me.btnRimuoviRuolo.TabIndex = 12
        Me.btnRimuoviRuolo.Text = "Rimuovi ruolo"
        Me.btnRimuoviRuolo.UseVisualStyleBackColor = True
        '
        'FrmGestioneUtenti
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(907, 557)
        Me.Controls.Add(Me.btnRimuoviRuolo)
        Me.Controls.Add(Me.btnAssegnaRuolo)
        Me.Controls.Add(Me.cmbRuoliDisponibili)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lstRuoliUtente)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnResetPin)
        Me.Controls.Add(Me.btnRicarica)
        Me.Controls.Add(Me.btnToggleAttivo)
        Me.Controls.Add(Me.btnCreaUtente)
        Me.Controls.Add(Me.txtNewPin)
        Me.Controls.Add(Me.txtNewUser)
        Me.Controls.Add(Me.dgvUtenti)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGestioneUtenti"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FrmGestioneUtenti"
        CType(Me.dgvUtenti, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvUtenti As DataGridView
    Friend WithEvents txtNewUser As TextBox
    Friend WithEvents txtNewPin As TextBox
    Friend WithEvents btnCreaUtente As Button
    Friend WithEvents btnToggleAttivo As Button
    Friend WithEvents btnRicarica As Button
    Friend WithEvents btnResetPin As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lstRuoliUtente As ListBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbRuoliDisponibili As ComboBox
    Friend WithEvents btnAssegnaRuolo As Button
    Friend WithEvents btnRimuoviRuolo As Button
End Class
