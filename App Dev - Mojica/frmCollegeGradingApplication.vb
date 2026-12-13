Public Class frmCollegeGradingApplication
    Private Sub frmCollegeGradingApplication_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim fg As Double
        Dim answer As Integer

        answer = MsgBox("Do you want to compute the final grade?", vbQuestion + vbYesNo + vbDefaultButton2, "App Dev - Mojica")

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

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        lblPrelims.Text = txtPrelims.Text
        lblMidterms.Text = txtMidterms.Text
        lblFinals.Text = txtFinals.Text
        lblPrefinals.Text = txtPrefinals.Text

        lblStudentName.Text = txtStudentName.Text
        lblStudentNumber.Text = txtStudentNumber.Text
        lblCourse.Text = cbbCourse.Text
        lblSubject.Text = cbbSubject.Text

        lblFinalGrade.Text = lblFinalGradeResult.Text
        lblRemarks.Text = lblRemarksResults.Text
        Panel1.Show()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Panel1.Hide()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtPrelims.Clear()
        txtMidterms.Clear()
        txtFinals.Clear()
        txtPrefinals.Clear()

        txtStudentName.Clear()
        txtStudentNumber.Clear()
        cbbCourse.SelectedIndex = -1
        cbbSubject.SelectedIndex = -1

        lblFinalGradeResult.Text = ""
        lblRemarksResults.Text = ""
    End Sub
End Class