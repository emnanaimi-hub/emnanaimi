<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        labbus = New Label()
        gbinfo = New GroupBox()
        btnajouter = New Button()
        nudp = New NumericUpDown()
        dtpha = New DateTimePicker()
        dtphd = New DateTimePicker()
        cobva = New ComboBox()
        cobvd = New ComboBox()
        cobl = New ComboBox()
        labp = New Label()
        labha = New Label()
        labhd = New Label()
        labva = New Label()
        labvd = New Label()
        labligne = New Label()
        gbop = New GroupBox()
        cbbus = New CheckBox()
        cbwifi = New CheckBox()
        cbclim = New CheckBox()
        gbtr = New GroupBox()
        rbn = New RadioButton()
        rbe = New RadioButton()
        rbr = New RadioButton()
        DataGridView1 = New DataGridView()
        Ligne = New DataGridViewTextBoxColumn()
        Départ = New DataGridViewTextBoxColumn()
        Arrivé = New DataGridViewTextBoxColumn()
        Heure_départ = New DataGridViewTextBoxColumn()
        Heure_arrivé = New DataGridViewTextBoxColumn()
        Places = New DataGridViewTextBoxColumn()
        Options = New DataGridViewTextBoxColumn()
        Type = New DataGridViewTextBoxColumn()
        ErrorProvider1 = New ErrorProvider(components)
        gbinfo.SuspendLayout()
        CType(nudp, ComponentModel.ISupportInitialize).BeginInit()
        gbop.SuspendLayout()
        gbtr.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' labbus
        ' 
        labbus.AutoSize = True
        labbus.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        labbus.Location = New Point(150, 9)
        labbus.Name = "labbus"
        labbus.Size = New Size(238, 20)
        labbus.TabIndex = 0
        labbus.Text = "GESTION DES HORAIRES DE BUS"
        ' 
        ' gbinfo
        ' 
        gbinfo.Controls.Add(btnajouter)
        gbinfo.Controls.Add(nudp)
        gbinfo.Controls.Add(dtpha)
        gbinfo.Controls.Add(dtphd)
        gbinfo.Controls.Add(cobva)
        gbinfo.Controls.Add(cobvd)
        gbinfo.Controls.Add(cobl)
        gbinfo.Controls.Add(labp)
        gbinfo.Controls.Add(labha)
        gbinfo.Controls.Add(labhd)
        gbinfo.Controls.Add(labva)
        gbinfo.Controls.Add(labvd)
        gbinfo.Controls.Add(labligne)
        gbinfo.Font = New Font("Verdana", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gbinfo.Location = New Point(12, 45)
        gbinfo.Name = "gbinfo"
        gbinfo.Size = New Size(422, 256)
        gbinfo.TabIndex = 1
        gbinfo.TabStop = False
        gbinfo.Text = "Information du trajet"
        ' 
        ' btnajouter
        ' 
        btnajouter.Location = New Point(304, 27)
        btnajouter.Name = "btnajouter"
        btnajouter.Size = New Size(94, 89)
        btnajouter.TabIndex = 12
        btnajouter.Text = "Ajouter"
        btnajouter.UseVisualStyleBackColor = True
        ' 
        ' nudp
        ' 
        nudp.Location = New Point(112, 214)
        nudp.Name = "nudp"
        nudp.Size = New Size(150, 26)
        nudp.TabIndex = 11
        ' 
        ' dtpha
        ' 
        dtpha.Format = DateTimePickerFormat.Time
        dtpha.Location = New Point(149, 181)
        dtpha.Name = "dtpha"
        dtpha.Size = New Size(250, 26)
        dtpha.TabIndex = 10
        ' 
        ' dtphd
        ' 
        dtphd.Format = DateTimePickerFormat.Time
        dtphd.Location = New Point(148, 142)
        dtphd.Name = "dtphd"
        dtphd.Size = New Size(250, 26)
        dtphd.TabIndex = 9
        ' 
        ' cobva
        ' 
        cobva.FormattingEnabled = True
        cobva.Items.AddRange(New Object() {"Bizete", "Manzel jmil", "Manzel abdrahmane"})
        cobva.Location = New Point(138, 102)
        cobva.Name = "cobva"
        cobva.Size = New Size(151, 26)
        cobva.TabIndex = 8
        ' 
        ' cobvd
        ' 
        cobvd.FormattingEnabled = True
        cobvd.Items.AddRange(New Object() {"Bizete", "Manzel jmil", "Manzel abdrahmane"})
        cobvd.Location = New Point(137, 63)
        cobvd.Name = "cobvd"
        cobvd.Size = New Size(151, 26)
        cobvd.TabIndex = 7
        ' 
        ' cobl
        ' 
        cobl.FormattingEnabled = True
        cobl.Items.AddRange(New Object() {"ligne 1", "ligne 2 ", "ligne 3"})
        cobl.Location = New Point(137, 26)
        cobl.Name = "cobl"
        cobl.Size = New Size(151, 26)
        cobl.TabIndex = 6
        ' 
        ' labp
        ' 
        labp.AutoSize = True
        labp.Location = New Point(42, 219)
        labp.Name = "labp"
        labp.Size = New Size(61, 18)
        labp.TabIndex = 5
        labp.Text = "Places:"
        ' 
        ' labha
        ' 
        labha.AutoSize = True
        labha.Location = New Point(42, 179)
        labha.Name = "labha"
        labha.Size = New Size(115, 18)
        labha.TabIndex = 4
        labha.Text = "Heure arrivée:"
        ' 
        ' labhd
        ' 
        labhd.AutoSize = True
        labhd.Location = New Point(42, 147)
        labhd.Name = "labhd"
        labhd.Size = New Size(112, 18)
        labhd.TabIndex = 3
        labhd.Text = "Heure départ:"
        ' 
        ' labva
        ' 
        labva.AutoSize = True
        labva.Location = New Point(42, 105)
        labva.Name = "labva"
        labva.Size = New Size(99, 18)
        labva.TabIndex = 2
        labva.Text = "Ville arrivée:"
        ' 
        ' labvd
        ' 
        labvd.AutoSize = True
        labvd.Location = New Point(42, 71)
        labvd.Name = "labvd"
        labvd.Size = New Size(96, 18)
        labvd.TabIndex = 1
        labvd.Text = "Ville départ:"
        ' 
        ' labligne
        ' 
        labligne.AutoSize = True
        labligne.Location = New Point(42, 37)
        labligne.Name = "labligne"
        labligne.Size = New Size(53, 18)
        labligne.TabIndex = 0
        labligne.Text = "Ligne:"
        ' 
        ' gbop
        ' 
        gbop.Controls.Add(cbbus)
        gbop.Controls.Add(cbwifi)
        gbop.Controls.Add(cbclim)
        gbop.Location = New Point(440, 48)
        gbop.Name = "gbop"
        gbop.Size = New Size(250, 125)
        gbop.TabIndex = 2
        gbop.TabStop = False
        gbop.Text = "Options"
        ' 
        ' cbbus
        ' 
        cbbus.AutoSize = True
        cbbus.Location = New Point(17, 92)
        cbbus.Name = "cbbus"
        cbbus.Size = New Size(108, 24)
        cbbus.TabIndex = 2
        cbbus.Text = "Bus a étage"
        cbbus.UseVisualStyleBackColor = True
        ' 
        ' cbwifi
        ' 
        cbwifi.AutoSize = True
        cbwifi.Location = New Point(15, 63)
        cbwifi.Name = "cbwifi"
        cbwifi.Size = New Size(58, 24)
        cbwifi.TabIndex = 1
        cbwifi.Text = "Wifi"
        cbwifi.UseVisualStyleBackColor = True
        ' 
        ' cbclim
        ' 
        cbclim.AutoSize = True
        cbclim.Location = New Point(15, 33)
        cbclim.Name = "cbclim"
        cbclim.Size = New Size(118, 24)
        cbclim.TabIndex = 0
        cbclim.Text = "Climatisation"
        cbclim.UseVisualStyleBackColor = True
        ' 
        ' gbtr
        ' 
        gbtr.Controls.Add(rbn)
        gbtr.Controls.Add(rbe)
        gbtr.Controls.Add(rbr)
        gbtr.Location = New Point(440, 179)
        gbtr.Name = "gbtr"
        gbtr.Size = New Size(250, 125)
        gbtr.TabIndex = 3
        gbtr.TabStop = False
        gbtr.Text = "Type de trajet"
        ' 
        ' rbn
        ' 
        rbn.AutoSize = True
        rbn.Location = New Point(21, 95)
        rbn.Name = "rbn"
        rbn.Size = New Size(91, 24)
        rbn.TabIndex = 2
        rbn.TabStop = True
        rbn.Text = "Noctume"
        rbn.UseVisualStyleBackColor = True
        ' 
        ' rbe
        ' 
        rbe.AutoSize = True
        rbe.Location = New Point(24, 62)
        rbe.Name = "rbe"
        rbe.Size = New Size(79, 24)
        rbe.TabIndex = 1
        rbe.TabStop = True
        rbe.Text = "Express"
        rbe.UseVisualStyleBackColor = True
        ' 
        ' rbr
        ' 
        rbr.AutoSize = True
        rbr.Location = New Point(21, 28)
        rbr.Name = "rbr"
        rbr.Size = New Size(85, 24)
        rbr.TabIndex = 0
        rbr.TabStop = True
        rbr.Text = "Régulier"
        rbr.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Ligne, Départ, Arrivé, Heure_départ, Heure_arrivé, Places, Options, Type})
        DataGridView1.Location = New Point(28, 307)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1078, 252)
        DataGridView1.TabIndex = 4
        ' 
        ' Ligne
        ' 
        Ligne.HeaderText = "Ligne"
        Ligne.MinimumWidth = 6
        Ligne.Name = "Ligne"
        Ligne.Width = 125
        ' 
        ' Départ
        ' 
        Départ.HeaderText = "Départ"
        Départ.MinimumWidth = 6
        Départ.Name = "Départ"
        Départ.Width = 125
        ' 
        ' Arrivé
        ' 
        Arrivé.HeaderText = "Arrivé"
        Arrivé.MinimumWidth = 6
        Arrivé.Name = "Arrivé"
        Arrivé.Width = 125
        ' 
        ' Heure_départ
        ' 
        Heure_départ.HeaderText = "Heure_départ"
        Heure_départ.MinimumWidth = 6
        Heure_départ.Name = "Heure_départ"
        Heure_départ.Width = 125
        ' 
        ' Heure_arrivé
        ' 
        Heure_arrivé.HeaderText = "Heure_arrivé"
        Heure_arrivé.MinimumWidth = 6
        Heure_arrivé.Name = "Heure_arrivé"
        Heure_arrivé.Width = 125
        ' 
        ' Places
        ' 
        Places.HeaderText = "Places"
        Places.MinimumWidth = 6
        Places.Name = "Places"
        Places.Width = 125
        ' 
        ' Options
        ' 
        Options.HeaderText = "Options"
        Options.MinimumWidth = 6
        Options.Name = "Options"
        Options.Width = 125
        ' 
        ' Type
        ' 
        Type.HeaderText = "type"
        Type.MinimumWidth = 6
        Type.Name = "Type"
        Type.Width = 125
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.RosyBrown
        ClientSize = New Size(1087, 482)
        Controls.Add(DataGridView1)
        Controls.Add(gbtr)
        Controls.Add(gbop)
        Controls.Add(gbinfo)
        Controls.Add(labbus)
        Name = "Form1"
        Text = "Trajet bus"
        gbinfo.ResumeLayout(False)
        gbinfo.PerformLayout()
        CType(nudp, ComponentModel.ISupportInitialize).EndInit()
        gbop.ResumeLayout(False)
        gbop.PerformLayout()
        gbtr.ResumeLayout(False)
        gbtr.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents labbus As Label
    Friend WithEvents gbinfo As GroupBox
    Friend WithEvents gbop As GroupBox
    Friend WithEvents gbtr As GroupBox
    Friend WithEvents labp As Label
    Friend WithEvents labha As Label
    Friend WithEvents labhd As Label
    Friend WithEvents labva As Label
    Friend WithEvents labvd As Label
    Friend WithEvents labligne As Label
    Friend WithEvents cbbus As CheckBox
    Friend WithEvents cbwifi As CheckBox
    Friend WithEvents cbclim As CheckBox
    Friend WithEvents nudp As NumericUpDown
    Friend WithEvents dtpha As DateTimePicker
    Friend WithEvents dtphd As DateTimePicker
    Friend WithEvents cobva As ComboBox
    Friend WithEvents cobvd As ComboBox
    Friend WithEvents cobl As ComboBox
    Friend WithEvents rbn As RadioButton
    Friend WithEvents rbe As RadioButton
    Friend WithEvents rbr As RadioButton
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Ligne As DataGridViewTextBoxColumn
    Friend WithEvents Départ As DataGridViewTextBoxColumn
    Friend WithEvents Arrivé As DataGridViewTextBoxColumn
    Friend WithEvents Heure_départ As DataGridViewTextBoxColumn
    Friend WithEvents Heure_arrivé As DataGridViewTextBoxColumn
    Friend WithEvents Places As DataGridViewTextBoxColumn
    Friend WithEvents Options As DataGridViewTextBoxColumn
    Friend WithEvents Type As DataGridViewTextBoxColumn
    Friend WithEvents btnajouter As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
