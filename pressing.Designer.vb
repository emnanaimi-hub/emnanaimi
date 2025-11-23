<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class pressing
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        gbchoix = New GroupBox()
        RDchemise = New RadioButton()
        RDpantallon = New RadioButton()
        RDrobe = New RadioButton()
        gbsupp = New GroupBox()
        cbant = New CheckBox()
        cbd = New CheckBox()
        gbtype = New GroupBox()
        RDrepassage = New RadioButton()
        RDlavage = New RadioButton()
        RDnettoyage = New RadioButton()
        NUDnbr = New NumericUpDown()
        Labnbr = New Label()
        bntajouter = New Button()
        btnannuler = New Button()
        dgvpressing = New DataGridView()
        Code = New DataGridViewTextBoxColumn()
        Vetement = New DataGridViewTextBoxColumn()
        TypeNetoyage = New DataGridViewTextBoxColumn()
        Supplement = New DataGridViewTextBoxColumn()
        Quantité = New DataGridViewTextBoxColumn()
        ErrorProvider1 = New ErrorProvider(components)
        gbchoix.SuspendLayout()
        gbsupp.SuspendLayout()
        gbtype.SuspendLayout()
        CType(NUDnbr, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvpressing, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' gbchoix
        ' 
        gbchoix.Controls.Add(RDchemise)
        gbchoix.Controls.Add(RDpantallon)
        gbchoix.Controls.Add(RDrobe)
        gbchoix.Location = New Point(12, 12)
        gbchoix.Name = "gbchoix"
        gbchoix.Size = New Size(250, 125)
        gbchoix.TabIndex = 0
        gbchoix.TabStop = False
        gbchoix.Text = "Choix vetement"
        ' 
        ' RDchemise
        ' 
        RDchemise.AutoSize = True
        RDchemise.Location = New Point(25, 91)
        RDchemise.Name = "RDchemise"
        RDchemise.Size = New Size(86, 24)
        RDchemise.TabIndex = 2
        RDchemise.TabStop = True
        RDchemise.Text = "Chemise"
        RDchemise.UseVisualStyleBackColor = True
        ' 
        ' RDpantallon
        ' 
        RDpantallon.AutoSize = True
        RDpantallon.Location = New Point(21, 55)
        RDpantallon.Name = "RDpantallon"
        RDpantallon.Size = New Size(91, 24)
        RDpantallon.TabIndex = 1
        RDpantallon.TabStop = True
        RDpantallon.Text = "Pantallon"
        RDpantallon.UseVisualStyleBackColor = True
        ' 
        ' RDrobe
        ' 
        RDrobe.AutoSize = True
        RDrobe.Location = New Point(14, 25)
        RDrobe.Name = "RDrobe"
        RDrobe.Size = New Size(69, 24)
        RDrobe.TabIndex = 0
        RDrobe.TabStop = True
        RDrobe.Text = "Robe "
        RDrobe.UseVisualStyleBackColor = True
        ' 
        ' gbsupp
        ' 
        gbsupp.Controls.Add(cbant)
        gbsupp.Controls.Add(cbd)
        gbsupp.Location = New Point(12, 168)
        gbsupp.Name = "gbsupp"
        gbsupp.Size = New Size(276, 86)
        gbsupp.TabIndex = 1
        gbsupp.TabStop = False
        gbsupp.Text = "suppléments"
        ' 
        ' cbant
        ' 
        cbant.AutoSize = True
        cbant.Location = New Point(167, 56)
        cbant.Name = "cbant"
        cbant.Size = New Size(102, 24)
        cbant.TabIndex = 1
        cbant.Text = "Anti tache "
        cbant.UseVisualStyleBackColor = True
        ' 
        ' cbd
        ' 
        cbd.AutoSize = True
        cbd.Location = New Point(6, 56)
        cbd.Name = "cbd"
        cbd.Size = New Size(110, 24)
        cbd.TabIndex = 0
        cbd.Text = "Défroissage"
        cbd.UseVisualStyleBackColor = True
        ' 
        ' gbtype
        ' 
        gbtype.Controls.Add(RDrepassage)
        gbtype.Controls.Add(RDlavage)
        gbtype.Controls.Add(RDnettoyage)
        gbtype.Location = New Point(330, 12)
        gbtype.Name = "gbtype"
        gbtype.Size = New Size(250, 125)
        gbtype.TabIndex = 2
        gbtype.TabStop = False
        gbtype.Text = "Type de nettoyage"
        ' 
        ' RDrepassage
        ' 
        RDrepassage.AutoSize = True
        RDrepassage.Location = New Point(20, 88)
        RDrepassage.Name = "RDrepassage"
        RDrepassage.Size = New Size(101, 24)
        RDrepassage.TabIndex = 2
        RDrepassage.TabStop = True
        RDrepassage.Text = "Repassage"
        RDrepassage.UseVisualStyleBackColor = True
        ' 
        ' RDlavage
        ' 
        RDlavage.AutoSize = True
        RDlavage.Location = New Point(21, 61)
        RDlavage.Name = "RDlavage"
        RDlavage.Size = New Size(77, 24)
        RDlavage.TabIndex = 1
        RDlavage.TabStop = True
        RDlavage.Text = "Lavage"
        RDlavage.UseVisualStyleBackColor = True
        ' 
        ' RDnettoyage
        ' 
        RDnettoyage.AutoSize = True
        RDnettoyage.Location = New Point(17, 30)
        RDnettoyage.Name = "RDnettoyage"
        RDnettoyage.Size = New Size(137, 24)
        RDnettoyage.TabIndex = 0
        RDnettoyage.TabStop = True
        RDnettoyage.Text = "Nettoyage a sec"
        RDnettoyage.UseVisualStyleBackColor = True
        ' 
        ' NUDnbr
        ' 
        NUDnbr.Location = New Point(617, 64)
        NUDnbr.Name = "NUDnbr"
        NUDnbr.Size = New Size(150, 27)
        NUDnbr.TabIndex = 3
        ' 
        ' Labnbr
        ' 
        Labnbr.AutoSize = True
        Labnbr.Location = New Point(619, 29)
        Labnbr.Name = "Labnbr"
        Labnbr.Size = New Size(121, 20)
        Labnbr.TabIndex = 4
        Labnbr.Text = "Nombre d'article"
        ' 
        ' bntajouter
        ' 
        bntajouter.Location = New Point(806, 36)
        bntajouter.Name = "bntajouter"
        bntajouter.Size = New Size(94, 29)
        bntajouter.TabIndex = 5
        bntajouter.Text = "Ajouter"
        bntajouter.UseVisualStyleBackColor = True
        ' 
        ' btnannuler
        ' 
        btnannuler.Location = New Point(953, 39)
        btnannuler.Name = "btnannuler"
        btnannuler.Size = New Size(94, 29)
        btnannuler.TabIndex = 6
        btnannuler.Text = "Annuler"
        btnannuler.UseVisualStyleBackColor = True
        ' 
        ' dgvpressing
        ' 
        dgvpressing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvpressing.Columns.AddRange(New DataGridViewColumn() {Code, Vetement, TypeNetoyage, Supplement, Quantité})
        dgvpressing.Location = New Point(315, 191)
        dgvpressing.Name = "dgvpressing"
        dgvpressing.RowHeadersWidth = 51
        dgvpressing.Size = New Size(679, 188)
        dgvpressing.TabIndex = 7
        ' 
        ' Code
        ' 
        Code.HeaderText = "Code"
        Code.MinimumWidth = 6
        Code.Name = "Code"
        Code.Width = 125
        ' 
        ' Vetement
        ' 
        Vetement.HeaderText = "Vetement"
        Vetement.MinimumWidth = 6
        Vetement.Name = "Vetement"
        Vetement.Width = 125
        ' 
        ' TypeNetoyage
        ' 
        TypeNetoyage.HeaderText = "TypeNetoyage"
        TypeNetoyage.MinimumWidth = 6
        TypeNetoyage.Name = "TypeNetoyage"
        TypeNetoyage.Width = 125
        ' 
        ' Supplement
        ' 
        Supplement.HeaderText = "Supplement"
        Supplement.MinimumWidth = 6
        Supplement.Name = "Supplement"
        Supplement.Width = 125
        ' 
        ' Quantité
        ' 
        Quantité.HeaderText = "Quantité"
        Quantité.MinimumWidth = 6
        Quantité.Name = "Quantité"
        Quantité.Width = 125
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' pressing
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1099, 468)
        Controls.Add(dgvpressing)
        Controls.Add(btnannuler)
        Controls.Add(bntajouter)
        Controls.Add(Labnbr)
        Controls.Add(NUDnbr)
        Controls.Add(gbtype)
        Controls.Add(gbsupp)
        Controls.Add(gbchoix)
        ForeColor = Color.RosyBrown
        Name = "pressing"
        Text = "Form1"
        gbchoix.ResumeLayout(False)
        gbchoix.PerformLayout()
        gbsupp.ResumeLayout(False)
        gbsupp.PerformLayout()
        gbtype.ResumeLayout(False)
        gbtype.PerformLayout()
        CType(NUDnbr, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvpressing, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents gbchoix As GroupBox
    Friend WithEvents gbsupp As GroupBox
    Friend WithEvents cbant As CheckBox
    Friend WithEvents cbd As CheckBox
    Friend WithEvents gbtype As GroupBox
    Friend WithEvents RDchemise As RadioButton
    Friend WithEvents RDpantallon As RadioButton
    Friend WithEvents RDrobe As RadioButton
    Friend WithEvents RDrepassage As RadioButton
    Friend WithEvents RDlavage As RadioButton
    Friend WithEvents RDnettoyage As RadioButton
    Friend WithEvents NUDnbr As NumericUpDown
    Friend WithEvents Labnbr As Label
    Friend WithEvents bntajouter As Button
    Friend WithEvents btnannuler As Button
    Friend WithEvents dgvpressing As DataGridView
    Friend WithEvents Code As DataGridViewTextBoxColumn
    Friend WithEvents Vetement As DataGridViewTextBoxColumn
    Friend WithEvents TypeNetoyage As DataGridViewTextBoxColumn
    Friend WithEvents Supplement As DataGridViewTextBoxColumn
    Friend WithEvents Quantité As DataGridViewTextBoxColumn
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
