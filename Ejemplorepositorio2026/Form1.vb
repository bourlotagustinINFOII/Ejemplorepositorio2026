Public Class Form1
    Private Sub cmdejecutar_Click(sender As Object, e As EventArgs) Handles cmdejecutar.Click
        Dim Valor As Integer
        Valor = CInt(Txtingreso.Text)
        Lblmostrar.Text = Valor
    End Sub
End Class
