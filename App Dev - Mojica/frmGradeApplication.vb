Public Class frmGradeApplication
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        If txtGrade.Text >= 75 Then
            lblRemarksResult.Text = "PASSED"
            lblRemarksResult.ForeColor = Color.Green
        Else
            lblRemarksResult.Text = "FAILED"
            lblRemarksResult.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtGrade.Clear()
        lblRemarksResult.Text = ""
    End Sub
End Class