Public Class frmTuitionAssessmentCalculator
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        txtTuition.Text = Val(txtUnits) * Val(txtRate)

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        cboYearLevel.ResetText()

    End Sub

    Private Sub cboCourse_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCourse.SelectedIndexChanged
        Select Case cboCourse.SelectedIndex
            Case 0
                txtRate.Text = "600"
            Case 1
                txtRate.Text = "500"
            Case 2
                txtRate.Text = "700"
        End Select
    End Sub
End Class