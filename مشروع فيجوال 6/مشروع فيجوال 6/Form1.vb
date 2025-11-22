Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtFirst.Text = "الوفي"
        TxtFather.Text = "صادق"
        txtGrand.Text = "سالم"

        txtFirst.ReadOnly = True
        TxtFather.ReadOnly = True
        txtGrand.ReadOnly = True
        txtResult.ReadOnly = True
    End Sub

    Private Sub btnSubstring_Click(sender As Object, e As EventArgs) Handles btnSubstring.Click
        Dim father As String = TxtFather.Text.Trim()
        Dim idx As Integer = father.IndexOf(" "c)
        Dim part As String

        If idx >= 0 Then
            part = father.Substring(0, idx)
        Else
            part = father
        End If

        txtResult.Text = part
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        txtResult.Text = (txtFirst.Text & " " & TxtFather.Text).Trim()
    End Sub

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        Dim son As String = InputBox("أدخل اسم الابن:").Trim()

        If son = "" Then
            txtResult.Text = "لم يتم إدخال اسم الابن."
            Return
        End If

        Dim full As String = (son & " " & txtFirst.Text & " " & TxtFather.Text & " " & txtGrand.Text).Trim()
        txtResult.Text = full
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

    End Sub
End Class