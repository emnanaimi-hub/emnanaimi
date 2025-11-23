Imports System.Drawing.Text

Public Class frmajout

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Labres.Text = Date.Today.ToLongDateString()
    End Sub
    Private Sub Btnaj_click(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim p As Patients
        Dim nom As String
        Dim prenom As String
        Dim age As String
        If String.IsNullOrWhiteSpace(Textn.Text) Then
            ErrorProvider1.SetError(Textn, "nom invalide")
            Return
        End If
        If String.IsNullOrWhiteSpace(Textp.Text) Then
            ErrorProvider1.SetError(Textp, "nom invalide")

            Return
        End If

        p.nom = Textn.Text
        p.prenom = Textp.Text
        p.age = CInt(Textage.Text)
        AjouterPatients(p)
        init()
        MAJ_DataTab()
    End Sub
    Private Sub init()
        Textage.ResetText()
        Textn.Clear()
        Textp.Clear()

    End Sub
    Private Sub MAJ_DataTab()
        DataTab.Rows.Clear()
        For Each p As Patients In listePatient
            DataTab.Rows.Add(p.code, p.nom, p.prenom, p.age)

        Next

    End Sub



    Private Sub Textn_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Textn.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " " Then
            e.IsLetter(e.KeyChar) AndAlso e.KeyChar <> ""




        End If
    End Sub
End Class

