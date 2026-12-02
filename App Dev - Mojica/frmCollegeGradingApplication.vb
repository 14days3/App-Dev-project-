Public Class frmCollegeGradingApplication
    Private Sub frmCollegeGradingApplication_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged, cbbCourse.SelectedIndexChanged

    End Sub

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim fg As Double

        fg = (Val(txtPrelims.Text) + Val(txtMidterms.Text) + Val(txtFinals.Text) + Val(txtPrefinals.Text)) / 4

        lblFinalGradeResult.Text = fg.ToString("F2")

        If fg >= 75 Then
            lblRemarksResults.Text = "Passed"
            lblRemarksResults.ForeColor = Color.Green
        Else
            lblRemarksResults.Text = "Failed"
            lblRemarksResults.ForeColor = Color.Red
        End If



    End Sub
End Class