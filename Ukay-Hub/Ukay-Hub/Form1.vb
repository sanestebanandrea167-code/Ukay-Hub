Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim frm2 As New Form2()
        frm2.Show()
        Me.Hide()
    End Sub

End Class
