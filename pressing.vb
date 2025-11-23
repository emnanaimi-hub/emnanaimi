Public Class pressing
    Private Sub bntajouter_Click(sender As Object, e As EventArgs) Handles bntajouter.Click
        Dim article As Article
        Dim test As Boolean = False
        For Each ctrl In gbchoix.Controls
            If ctrl.checked Then
                article.vetement = ctrl.text
                test = True
            End If
        Next
        If test = False Then
            ErrorProvider1.SetError(gbchoix, "veuiller choisir des vetement")
            Return
        End If
        test = False
        For Each ctrl In gbtype.Controls
            If ctrl.checked Then
                article.typeNettoyage = ctrl.Text
                test = True
            End If
        Next
        If test = False Then
            ErrorProvider1.SetError(gbtype, "veuillez choisir un type!")
            Return
        End If
        Dim nb As Integer
        nb = CInt(NUDnbr.Value)
        If nb = 0 Then
            ErrorProvider1.SetError(NUDnbr, "veuillez donner un nombre > 0 !")
            Return
        End If
        article.nombre = nb
        article.initArticle()
        If cbd.Checked Then
            article.supplement(0) = True
        End If
        If cbant.Checked Then
            article.supplement(1) = True
        End If
        ajouterArticles(article)
        'init()
        MAJ_DGV()

    End Sub
    Private Sub MAJ_DGV()
        dgvpressing.Rows.Clear()
    End Sub
    For Each i In listeArticle
    Dim gbsupp As String = ""
    If InvokeRequired.supplement(0) = True





End Class
