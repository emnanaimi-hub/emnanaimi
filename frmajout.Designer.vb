<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmajout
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
        labaj = New Label()
        Textn = New TextBox()
        Textp = New TextBox()
        labnom = New Label()
        labprenom = New Label()
        Textage = New NumericUpDown()
        labage = New Label()
        Btnaj = New Button()
        Btann = New Button()
        DataTab = New DataGridView()
        Code = New DataGridViewTextBoxColumn()
        Nom = New DataGridViewTextBoxColumn()
        prenom = New DataGridViewTextBoxColumn()
        Age = New DataGridViewTextBoxColumn()
        Labres = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        CType(Textage, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataTab, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' labaj
        ' 
        labaj.AutoSize = True
        labaj.BackColor = Color.Thistle
        labaj.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        labaj.Location = New Point(57, 16)
        labaj.Name = "labaj"
        labaj.Size = New Size(259, 25)
        labaj.TabIndex = 0
        labaj.Text = "Ajouter un nouveau patient"
        ' 
        ' Textn
        ' 
        Textn.Location = New Point(97, 52)
        Textn.Margin = New Padding(3, 2, 3, 2)
        Textn.Name = "Textn"
        Textn.Size = New Size(110, 23)
        Textn.TabIndex = 1
        ' 
        ' Textp
        ' 
        Textp.Location = New Point(103, 90)
        Textp.Margin = New Padding(3, 2, 3, 2)
        Textp.Name = "Textp"
        Textp.Size = New Size(110, 23)
        Textp.TabIndex = 2
        ' 
        ' labnom
        ' 
        labnom.AutoSize = True
        labnom.Font = New Font("Segoe UI Black", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        labnom.Location = New Point(41, 52)
        labnom.Name = "labnom"
        labnom.Size = New Size(44, 20)
        labnom.TabIndex = 3
        labnom.Text = "Nom"
        ' 
        ' labprenom
        ' 
        labprenom.AutoSize = True
        labprenom.Font = New Font("Segoe UI Black", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        labprenom.Location = New Point(36, 92)
        labprenom.Name = "labprenom"
        labprenom.Size = New Size(65, 20)
        labprenom.TabIndex = 4
        labprenom.Text = "Prenom"
        ' 
        ' Textage
        ' 
        Textage.Location = New Point(97, 136)
        Textage.Margin = New Padding(3, 2, 3, 2)
        Textage.Name = "Textage"
        Textage.Size = New Size(116, 23)
        Textage.TabIndex = 5
        ' 
        ' labage
        ' 
        labage.AutoSize = True
        labage.Font = New Font("Segoe UI Black", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        labage.Location = New Point(46, 141)
        labage.Name = "labage"
        labage.Size = New Size(37, 20)
        labage.TabIndex = 6
        labage.Text = "Age"
        ' 
        ' Btnaj
        ' 
        Btnaj.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnaj.Location = New Point(60, 186)
        Btnaj.Margin = New Padding(3, 2, 3, 2)
        Btnaj.Name = "Btnaj"
        Btnaj.Size = New Size(82, 39)
        Btnaj.TabIndex = 7
        Btnaj.Text = "Ajouter"
        Btnaj.UseVisualStyleBackColor = True
        ' 
        ' Btann
        ' 
        Btann.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btann.Location = New Point(156, 186)
        Btann.Margin = New Padding(3, 2, 3, 2)
        Btann.Name = "Btann"
        Btann.Size = New Size(82, 39)
        Btann.TabIndex = 8
        Btann.Text = "Annuler"
        Btann.UseVisualStyleBackColor = True
        ' 
        ' DataTab
        ' 
        DataTab.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataTab.Columns.AddRange(New DataGridViewColumn() {Code, Nom, prenom, Age})
        DataTab.Location = New Point(280, 90)
        DataTab.Margin = New Padding(3, 2, 3, 2)
        DataTab.Name = "DataTab"
        DataTab.RowHeadersWidth = 51
        DataTab.Size = New Size(526, 173)
        DataTab.TabIndex = 9
        ' 
        ' Code
        ' 
        Code.HeaderText = "code"
        Code.MinimumWidth = 6
        Code.Name = "Code"
        Code.Width = 125
        ' 
        ' Nom
        ' 
        Nom.HeaderText = "Nom"
        Nom.MinimumWidth = 6
        Nom.Name = "Nom"
        Nom.Width = 125
        ' 
        ' prenom
        ' 
        prenom.HeaderText = "prenom"
        prenom.MinimumWidth = 6
        prenom.Name = "prenom"
        prenom.Width = 125
        ' 
        ' Age
        ' 
        Age.HeaderText = "Age"
        Age.MinimumWidth = 6
        Age.Name = "Age"
        Age.Width = 125
        ' 
        ' Labres
        ' 
        Labres.AutoSize = True
        Labres.Location = New Point(280, 17)
        Labres.Name = "Labres"
        Labres.Size = New Size(0, 15)
        Labres.TabIndex = 10
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' frmajout
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(880, 338)
        Controls.Add(Labres)
        Controls.Add(DataTab)
        Controls.Add(Btann)
        Controls.Add(Btnaj)
        Controls.Add(labage)
        Controls.Add(Textage)
        Controls.Add(labprenom)
        Controls.Add(labnom)
        Controls.Add(Textp)
        Controls.Add(Textn)
        Controls.Add(labaj)
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmajout"
        Text = "Ajouter Patient"
        CType(Textage, ComponentModel.ISupportInitialize).EndInit()
        CType(DataTab, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents labaj As Label
    Friend WithEvents Textn As TextBox
    Friend WithEvents Textp As TextBox
    Friend WithEvents labnom As Label
    Friend WithEvents labprenom As Label
    Friend WithEvents Textage As NumericUpDown
    Friend WithEvents labage As Label
    Friend WithEvents Btnaj As Button
    Friend WithEvents Btann As Button
    Friend WithEvents DataTab As DataGridView
    Friend WithEvents Code As DataGridViewTextBoxColumn
    Friend WithEvents Nom As DataGridViewTextBoxColumn
    Friend WithEvents prenom As DataGridViewTextBoxColumn
    Friend WithEvents Age As DataGridViewTextBoxColumn
    Friend WithEvents Labres As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
