Public Class frmElectricBillCalc
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim electricConsumption, currentReading, prevReading, kWh, TotalBill As Double

        currentReading = txtCurrentReading.Text
        prevReading = txtPrevReading.Text

        electricConsumption = currentReading - prevReading

        lblConsumptionResult.Text = electricConsumption & "kWh"

        kWh = txtRate.Text

        TotalBill = electricConsumption + kWh
        lblTotalBillResults.Text = TotalBill.ToString("N2")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtCurrentReading.Clear()
        txtPrevReading.Clear()
        txtRate.Clear()
        lblConsumptionResult.Text = "0"
        lblTotalBillResults.Text = "0.00"
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class