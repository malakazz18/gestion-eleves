Public Class Form1
    Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter.Click
        Dim nom As String = txtnom.Text.Trim()
        Dim prenom As String = txtprenom.Text.Trim()
        Dim note As Double
        If nom = "" Then
            MessageBox.Show("Le nom ne peut pas être vide.")
            txtnom.Focus()
            Return
        End If
        If prenom = " " Then
            MessageBox.Show("le prenom n est pas valide ")
            txtprenom.Focus()
            Return
        End If
        If Not Double.TryParse(txtnote.Text, note) Then
            MessageBox.Show("La note doit être un nombre réel.")
            txtnote.Focus()
            Return
        End If

        If note < 0 OrElse note > 20 Then
            MessageBox.Show("La note doit être entre 0 et 20.")
            txtnote.Focus()
            Return
        End If
        Dim elevee As eleves.eleve
        elevee.nom = nom
        elevee.prenom = prenom
        elevee.note = note

        eleves.ajout(elevee)
        eleves.ajoutdgv(dgveleve)
    End Sub
    Private Sub btnannuler_Click(sender As Object, e As EventArgs) Handles btnannuler.Click
        txtnom.Clear()
        txtprenom.Clear()
        txtnote.Clear()
    End Sub
End Class
