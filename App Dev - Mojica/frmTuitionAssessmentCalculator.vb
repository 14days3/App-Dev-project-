Public Class frmTuitionAssessmentCalculator
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        txtTuition.Text = Val(txtUnits) * Val(txtRate)

        Dim discount, total As Double

        Select Case cboDiscount.SelectedIndex
            Case 0
                discount = Val(txtTuition.Text) * 1
            Case 1
                discount = Val(txtTuition.Text) * 0.5
            Case 2
                discount = Val(txtTuition.Text) * 0.4
            Case Else
                discount = 0
        End Select

        total = (Val(txtTuition.Text) + Val(txtMisc) + Val(txtLabFees) + Val(txtOtherFees)) - discount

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

    Private Sub cboDiscount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDiscount.SelectedIndexChanged

    End Sub

    Private Sub cboYearLevel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboYearLevel.SelectedIndexChanged
        Select Case cboSchoolYear.SelectedIndex
            Case 0
                txtMisc.Text = "5000"
            Case 1
                txtMisc.Text = "6500"
        End Select
    End Sub
End Class