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
End Class