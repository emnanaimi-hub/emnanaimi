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
        Label2 = New Label()
        Label1 = New Label()
        Label3 = New Label()
        txtn = New TextBox()
        txtp = New TextBox()
        txtnote = New TextBox()
        btnajou = New Button()
        btnan = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        dgvEtudiants = New DataGridView()
        Nom = New DataGridViewTextBoxColumn()
        Prenom = New DataGridViewTextBoxColumn()
        Note = New DataGridViewTextBoxColumn()
        btnaff = New Button()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvEtudiants, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Navy
        Label2.Location = New Point(87, 27)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 25)
        Label2.TabIndex = 1
        Label2.Text = "Nom :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Navy
        Label1.Location = New Point(87, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(91, 25)
        Label1.TabIndex = 2
        Label1.Text = "Prenom :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Navy
        Label3.Location = New Point(87, 123)
        Label3.Name = "Label3"
        Label3.Size = New Size(65, 25)
        Label3.TabIndex = 3
        Label3.Text = "Note :"
        ' 
        ' txtn
        ' 
        txtn.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        txtn.Location = New Point(223, 27)
        txtn.Name = "txtn"
        txtn.Size = New Size(172, 23)
        txtn.TabIndex = 4
        ' 
        ' txtp
        ' 
        txtp.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        txtp.Location = New Point(223, 76)
        txtp.Name = "txtp"
        txtp.Size = New Size(172, 23)
        txtp.TabIndex = 5
        ' 
        ' txtnote
        ' 
        txtnote.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        txtnote.Location = New Point(223, 123)
        txtnote.Name = "txtnote"
        txtnote.Size = New Size(172, 23)
        txtnote.TabIndex = 6
        ' 
        ' btnajou
        ' 
        btnajou.Font = New Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnajou.ForeColor = Color.FromArgb(CByte(0), CByte(64), CByte(0))
        btnajou.Location = New Point(49, 189)
        btnajou.Name = "btnajou"
        btnajou.Size = New Size(103, 31)
        btnajou.TabIndex = 7
        btnajou.Text = "Ajouter"
        btnajou.UseVisualStyleBackColor = True
        ' 
        ' btnan
        ' 
        btnan.Font = New Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnan.ForeColor = Color.FromArgb(CByte(0), CByte(64), CByte(0))
        btnan.Location = New Point(168, 189)
        btnan.Name = "btnan"
        btnan.Size = New Size(103, 31)
        btnan.TabIndex = 8
        btnan.Text = "Annuler"
        btnan.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' dgvEtudiants
        ' 
        dgvEtudiants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEtudiants.Columns.AddRange(New DataGridViewColumn() {Nom, Prenom, Note})
        dgvEtudiants.Location = New Point(49, 242)
        dgvEtudiants.Margin = New Padding(3, 2, 3, 2)
        dgvEtudiants.Name = "dgvEtudiants"
        dgvEtudiants.RowHeadersWidth = 51
        dgvEtudiants.Size = New Size(365, 159)
        dgvEtudiants.TabIndex = 10
        ' 
        ' Nom
        ' 
        Nom.HeaderText = "Nom"
        Nom.MinimumWidth = 6
        Nom.Name = "Nom"
        Nom.Width = 125
        ' 
        ' Prenom
        ' 
        Prenom.HeaderText = "Prenom"
        Prenom.MinimumWidth = 6
        Prenom.Name = "Prenom"
        Prenom.Width = 125
        ' 
        ' Note
        ' 
        Note.HeaderText = "Note"
        Note.MinimumWidth = 6
        Note.Name = "Note"
        Note.Width = 125
        ' 
        ' btnaff
        ' 
        btnaff.Font = New Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnaff.ForeColor = Color.FromArgb(CByte(0), CByte(64), CByte(0))
        btnaff.Location = New Point(292, 189)
        btnaff.Margin = New Padding(3, 2, 3, 2)
        btnaff.Name = "btnaff"
        btnaff.Size = New Size(103, 31)
        btnaff.TabIndex = 11
        btnaff.Text = "Afficher"
        btnaff.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.MistyRose
        ClientSize = New Size(485, 450)
        Controls.Add(btnaff)
        Controls.Add(dgvEtudiants)
        Controls.Add(btnan)
        Controls.Add(btnajou)
        Controls.Add(txtnote)
        Controls.Add(txtp)
        Controls.Add(txtn)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "Form1"
        Text = "Etudients"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvEtudiants, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtn As TextBox
    Friend WithEvents txtp As TextBox
    Friend WithEvents txtnote As TextBox
    Friend WithEvents btnajou As Button
    Friend WithEvents btnan As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents dgvEtudiants As DataGridView
    Friend WithEvents Nom As DataGridViewTextBoxColumn
    Friend WithEvents Prenom As DataGridViewTextBoxColumn
    Friend WithEvents Note As DataGridViewTextBoxColumn
    Friend WithEvents btnaff As Button

End Class
