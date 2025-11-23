Imports System.Drawing.Text
Imports exercice6.Etudiant

Public Class Form1
    Private Sub btnajou_Click(sender As Object, e As EventArgs) Handles btnajou.Click
        Dim nom, prenom As String
        Dim note As Double
        Dim Etudiant As etudient
        Dim test As Boolean = True

        ErrorProvider1.Clear()
        nom = txtn.Text.Trim()
        prenom = txtp.Text.Trim()

        If nom = "" Then
            ErrorProvider1.SetError(txtn, "veuiller indiquer le nom.")
            test = False
        End If
        If prenom = "" Then
            ErrorProvider1.SetError(txtp, "veuiller indiquer prenom.")
            test = False
        End If

        If Not Double.TryParse(txtnote.Text, note) Then
            ErrorProvider1.SetError(txtnote, "veuiller entrer une note numerique.")
            test = False
        ElseIf note < 0 And note > 20 Then
            ErrorProvider1.SetError(txtnote, "veuiller introduire une note entre 0 et 1.")
            test = False
        End If



        If test Then
            Etudiant.nom = nom
            Etudiant.prenom = prenom
            Etudiant.note = note
            ajouter(Etudiant)

        End If
    End Sub



    Private Sub txtnote_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnote.KeyPress
        MessageBox.Show("vous aver cliquer" & e.KeyChar)
        If Not Char.IsAsciiDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If

    End Sub

    Private Sub btnaff_Click(sender As Object, e As EventArgs) Handles btnaff.Click
        dgvEtudiants.Rows.clear()

        If listeetudient.Count = 0 Then
            MessageBox.Show("Aucun etudiant enregistre.", "Information")
            Exit Sub
        End If

        For Each et As etudient In listeetudient
            dgvEtudiants.Rows.Add(et.nom, et.prenom, et.note)
        Next


    End Sub



End Class
