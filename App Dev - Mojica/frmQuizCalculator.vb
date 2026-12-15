Public Class frmQuizCalculator

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim ave As Double
        ave = (Val(txtQ1.Text) + Val(txtQuiz2.Text) + Val(txtQuiz3.Text) + Val(txtQuiz4.Text)) / 4

        lblScoreResults.Text = "Average Score: " & ave.ToString("F2")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtStudent.Clear()
        txtQ1.Clear()
        txtQuiz2.Clear()
        txtQuiz3.Clear()
        txtQuiz4.Clear()
        lblScoreResults.Text = String.Empty
        cboCourse.SelectedIndex = -1
        cboSubject.SelectedIndex = -1

    End Sub
End Class