Public Class frmSpeed
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim distance, time, speed As Double

        distance = txtDistance.Text
        time = txtTime.Text

        speed = distance / time
        lblSpeedResult.Text = speed.ToString("0.00") & " m/s"
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDistance.Clear()
        txtTime.Clear()
        lblSpeedResult.Text = ""

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class