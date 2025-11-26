Module eleves
    Public Structure eleve
        Dim nom As String
        Dim prenom As String
        Dim note As Double
    End Structure
    Dim e As New List(Of eleve)
    Public Sub ajout(el As eleve)
        e.Add(el)
    End Sub
    Public Sub supprimer(index As Integer)
        If (index >= 0 AndAlso index < e.Count) Then
            e.RemoveAt(index)
        End If
    End Sub
    Public Sub modifier(index As Integer, el As eleve)
        e(index) = el
    End Sub
    Public Sub ajoutdgv(dgv As DataGridView)
        dgv.Rows.Clear()
        For Each el As eleve In e
            dgv.Rows.Add(el.nom, el.prenom, el.note)
        Next
    End Sub
End Module
