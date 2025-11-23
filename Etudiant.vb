Module Etudiant
    Public Structure etudient
        Dim nom As String
        Dim prenom As String
        Dim note As Double
    End Structure
    Public listeetudient As New List(Of etudient)
    Function ajouter(E As etudient)
        listeetudient.Add(E)
        MessageBox.Show("Ajout avec succes" & listeetudient.Count())
        Return E
    End Function
    Function existe(ch As String)
        Dim test As Boolean = False
        For Each et As etudient In listeetudient
            If et.nom = ch Then
                test = True
            End If
        Next
        Return test
    End Function
End Module
