<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRicercaGenerica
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
        Me.txtCerca = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnCerca = New System.Windows.Forms.Button()
        Me.dgvRisultati = New System.Windows.Forms.DataGridView()
        Me.btnApri = New System.Windows.Forms.Button()
        Me.btnChiudi = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbCampoRicerca = New System.Windows.Forms.ComboBox()
        CType(Me.dgvRisultati, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtCerca
        '
        Me.txtCerca.Location = New System.Drawing.Point(76, 10)
        Me.txtCerca.Name = "txtCerca"
        Me.txtCerca.Size = New System.Drawing.Size(359, 22)
        Me.txtCerca.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Ricerca:"
        '
        'btnCerca
        '
        Me.btnCerca.Location = New System.Drawing.Point(728, 8)
        Me.btnCerca.Name = "btnCerca"
        Me.btnCerca.Size = New System.Drawing.Size(60, 27)
        Me.btnCerca.TabIndex = 2
        Me.btnCerca.Text = "Cerca"
        Me.btnCerca.UseVisualStyleBackColor = True
        '
        'dgvRisultati
        '
        Me.dgvRisultati.AllowUserToOrderColumns = True
        Me.dgvRisultati.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRisultati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRisultati.Location = New System.Drawing.Point(12, 41)
        Me.dgvRisultati.MultiSelect = False
        Me.dgvRisultati.Name = "dgvRisultati"
        Me.dgvRisultati.ReadOnly = True
        Me.dgvRisultati.RowHeadersWidth = 51
        Me.dgvRisultati.RowTemplate.Height = 24
        Me.dgvRisultati.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRisultati.Size = New System.Drawing.Size(776, 341)
        Me.dgvRisultati.TabIndex = 3
        '
        'btnApri
        '
        Me.btnApri.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnApri.Location = New System.Drawing.Point(13, 396)
        Me.btnApri.Name = "btnApri"
        Me.btnApri.Size = New System.Drawing.Size(101, 34)
        Me.btnApri.TabIndex = 4
        Me.btnApri.Text = "Apri"
        Me.btnApri.UseVisualStyleBackColor = True
        '
        'btnChiudi
        '
        Me.btnChiudi.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnChiudi.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnChiudi.Location = New System.Drawing.Point(120, 396)
        Me.btnChiudi.Name = "btnChiudi"
        Me.btnChiudi.Size = New System.Drawing.Size(101, 34)
        Me.btnChiudi.TabIndex = 5
        Me.btnChiudi.Text = "Chiudi"
        Me.btnChiudi.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(441, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Campo:"
        '
        'cmbCampoRicerca
        '
        Me.cmbCampoRicerca.FormattingEnabled = True
        Me.cmbCampoRicerca.Location = New System.Drawing.Point(499, 10)
        Me.cmbCampoRicerca.Name = "cmbCampoRicerca"
        Me.cmbCampoRicerca.Size = New System.Drawing.Size(223, 24)
        Me.cmbCampoRicerca.TabIndex = 7
        '
        'FrmRicercaGenerica
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 440)
        Me.Controls.Add(Me.cmbCampoRicerca)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnChiudi)
        Me.Controls.Add(Me.btnApri)
        Me.Controls.Add(Me.dgvRisultati)
        Me.Controls.Add(Me.btnCerca)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCerca)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmRicercaGenerica"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "TS - Ricerca"
        CType(Me.dgvRisultati, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtCerca As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCerca As Button
    Friend WithEvents dgvRisultati As DataGridView
    Friend WithEvents btnApri As Button
    Friend WithEvents btnChiudi As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbCampoRicerca As ComboBox
End Class
