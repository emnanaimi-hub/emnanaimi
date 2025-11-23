Module Patient
    Public Structure Patients
        Dim code As Integer
        Dim nom As Integer
        Dim prenom As Integer
        Dim age As Integer
    End Structure
    Public listePatient As List(Of Patients)
    Public Sub AjouterPatients(p As Patients)
        If listePatient Is Nothing Then
            listePatient = New List(Of Patients)


        End If
        p.code = listePatient.Count
        listePatient.Add(p)
    End Sub

End Module
