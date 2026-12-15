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

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Show the time immediately so there is no 1-second blank delay
        Label1.Text = DateTime.Now.ToString("hh:mm:ss tt")

        Timer1.Interval = 1000 ' Update every 1 second
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Update the label with the current system time
        Label1.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub
End Class