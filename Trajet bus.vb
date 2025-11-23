Public Class Form1
    Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter_Click
            Dim r As Reservation
        If cobl.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cobl, "veuiller selectionner une ligne ")
        End If
        r.ligne = cobl.Text
        If cobvd.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cobvd, "veuiller selectionner une ville de depart")
        End If
        r.villeDepart = cobvd.Text
        If cobvad.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cobvd, "veuiller selectionner une ville d arrive")
        End If


    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
End Class
