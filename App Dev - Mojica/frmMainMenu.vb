Public Class frmMainMenu
    Private Sub MyRegistrationFormToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MyRegistrationFormToolStripMenuItem.Click
        Form1.Show()
    End Sub

    Private Sub mnuCalculation_Click(sender As Object, e As EventArgs) Handles mnuCalculation.Click
        Form2.Show()
    End Sub






    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ElectricBillToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ElectricBillToolStripMenuItem.Click
        frmElectricBillCalc.Show()
    End Sub

    Private Sub SpeedCalculationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SpeedCalculationToolStripMenuItem.Click
        frmSpeed.Show()
    End Sub

    Private Sub GradeApplicationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GradeApplicationToolStripMenuItem.Click
        frmGradeApplication.Show()
    End Sub

    Private Sub CollegeGradeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CollegeGradeToolStripMenuItem.Click
        frmCollegeGradingApplication.Show()
    End Sub

    Private Sub TuitionFeeCalculatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TuitionFeeCalculatorToolStripMenuItem.Click
        frmTuitionAssessmentCalculator.Show()
    End Sub

    Private Sub QuizCalculationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuizCalculationToolStripMenuItem.Click
        frmQuizCalculator.Show()
    End Sub
End Class