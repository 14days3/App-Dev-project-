Public Class frmQuizCalculator

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim ave As Double
        ave = (Val(txtQ1.Text) + Val(txtQuiz2.Text) + Val(txtQuiz3.Text) + Val(txtQuiz4.Text)) / 4

        lblScoreResults.Text = "Average Score: " & ave.ToString("F2")
    End Sub
End Class