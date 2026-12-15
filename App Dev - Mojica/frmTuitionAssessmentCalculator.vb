Public Class frmTuitionAssessmentCalculator
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        txtTuition.Text = Val(txtUnits.Text) * Val(txtRate.Text)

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

        total = (Val(txtTuition.Text) + Val(txtMisc.Text) + Val(txtLabFees.Text) + Val(txtOtherFees.Text)) - discount

        Select Case cboPayment.SelectedIndex
            Case 0
                txtOtherFees.Text = Val(txtOtherFees.Text) + 1200
                total = (Val(txtTuition.Text) + Val(txtMisc.Text) + Val(txtLabFees.Text) + Val(txtOtherFees.Text)) - discount
                txtTotal.Text = total.ToString("N2")
            Case Else
                txtOtherFees.Text = "0"
                total = (Val(txtTuition.Text) + Val(txtMisc.Text) + Val(txtLabFees.Text) + Val(txtOtherFees.Text)) - discount
                txtTotal.Text = total.ToString("N2")

        End Select
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtStudentNumber.Clear()
        txtStudentName.Clear()
        txtRate.Clear()
        txtUnits.Clear()
        txtTuition.Clear()
        txtMisc.Clear()
        txtLabFees.Clear()
        txtOtherFees.Clear()
        txtTotal.Clear()
        txtDownpayment.Clear()
        txtMonthly.Clear()

        cboYearLevel.ResetText()
        cboCourse.ResetText()
        cboDiscount.ResetText()
        cboSchoolYear.ResetText()
        cboPayment.ResetText()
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

    Private Sub txtDownpayment_TextChanged(sender As Object, e As EventArgs) Handles txtDownpayment.TextChanged
        Dim balance, Monthly As Double
        balance = Val(txtTotal.Text) - Val(txtDownpayment.Text)
        Monthly = balance / 4
        txtMonthly.Text = Monthly
    End Sub

    Private Sub txtOtherFees_TextChanged(sender As Object, e As EventArgs) Handles txtOtherFees.TextChanged

    End Sub
End Class