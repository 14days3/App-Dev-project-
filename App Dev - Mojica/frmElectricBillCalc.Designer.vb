<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmElectricBillCalc
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblPrevReading = New System.Windows.Forms.Label()
        Me.lblCurrentReading = New System.Windows.Forms.Label()
        Me.lblRate = New System.Windows.Forms.Label()
        Me.lblConsumption = New System.Windows.Forms.Label()
        Me.lblTotalBill = New System.Windows.Forms.Label()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.txtPrevReading = New System.Windows.Forms.TextBox()
        Me.txtCurrentReading = New System.Windows.Forms.TextBox()
        Me.txtRate = New System.Windows.Forms.TextBox()
        Me.lblConsumptionResult = New System.Windows.Forms.Label()
        Me.lblTotalBillResults = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescription.Location = New System.Drawing.Point(164, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(431, 18)
        Me.lblDescription.TabIndex = 0
        Me.lblDescription.Text = "put your electricity consumption n stuff then press calculate" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(63, 81)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(8, 8)
        Me.FlowLayoutPanel1.TabIndex = 1
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(269, 9)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(187, 18)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "Electricity Bill Calculator"
        '
        'lblPrevReading
        '
        Me.lblPrevReading.AutoSize = True
        Me.lblPrevReading.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrevReading.Location = New System.Drawing.Point(60, 105)
        Me.lblPrevReading.Name = "lblPrevReading"
        Me.lblPrevReading.Size = New System.Drawing.Size(129, 18)
        Me.lblPrevReading.TabIndex = 3
        Me.lblPrevReading.Text = "Previous Reading"
        '
        'lblCurrentReading
        '
        Me.lblCurrentReading.AutoSize = True
        Me.lblCurrentReading.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrentReading.Location = New System.Drawing.Point(60, 160)
        Me.lblCurrentReading.Name = "lblCurrentReading"
        Me.lblCurrentReading.Size = New System.Drawing.Size(125, 18)
        Me.lblCurrentReading.TabIndex = 4
        Me.lblCurrentReading.Text = "Current Reading"
        '
        'lblRate
        '
        Me.lblRate.AutoSize = True
        Me.lblRate.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRate.Location = New System.Drawing.Point(60, 212)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(105, 18)
        Me.lblRate.TabIndex = 5
        Me.lblRate.Text = "Rate per kWh"
        '
        'lblConsumption
        '
        Me.lblConsumption.AutoSize = True
        Me.lblConsumption.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConsumption.Location = New System.Drawing.Point(60, 274)
        Me.lblConsumption.Name = "lblConsumption"
        Me.lblConsumption.Size = New System.Drawing.Size(178, 18)
        Me.lblConsumption.TabIndex = 6
        Me.lblConsumption.Text = "Electricity Consumption"
        '
        'lblTotalBill
        '
        Me.lblTotalBill.AutoSize = True
        Me.lblTotalBill.Font = New System.Drawing.Font("Perpetua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalBill.Location = New System.Drawing.Point(60, 323)
        Me.lblTotalBill.Name = "lblTotalBill"
        Me.lblTotalBill.Size = New System.Drawing.Size(110, 18)
        Me.lblTotalBill.TabIndex = 7
        Me.lblTotalBill.Text = "Total Bill PHP:"
        '
        'btnCalculate
        '
        Me.btnCalculate.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.btnCalculate.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnCalculate.Location = New System.Drawing.Point(98, 376)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(152, 41)
        Me.btnCalculate.TabIndex = 8
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.btnClear.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnClear.Location = New System.Drawing.Point(290, 376)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(152, 41)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.btnExit.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnExit.Location = New System.Drawing.Point(478, 376)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(152, 41)
        Me.btnExit.TabIndex = 10
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'txtPrevReading
        '
        Me.txtPrevReading.Location = New System.Drawing.Point(255, 103)
        Me.txtPrevReading.Name = "txtPrevReading"
        Me.txtPrevReading.Size = New System.Drawing.Size(234, 20)
        Me.txtPrevReading.TabIndex = 11
        '
        'txtCurrentReading
        '
        Me.txtCurrentReading.Location = New System.Drawing.Point(255, 159)
        Me.txtCurrentReading.Name = "txtCurrentReading"
        Me.txtCurrentReading.Size = New System.Drawing.Size(234, 20)
        Me.txtCurrentReading.TabIndex = 12
        '
        'txtRate
        '
        Me.txtRate.Location = New System.Drawing.Point(255, 210)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(234, 20)
        Me.txtRate.TabIndex = 13
        '
        'lblConsumptionResult
        '
        Me.lblConsumptionResult.AutoSize = True
        Me.lblConsumptionResult.Location = New System.Drawing.Point(252, 279)
        Me.lblConsumptionResult.Name = "lblConsumptionResult"
        Me.lblConsumptionResult.Size = New System.Drawing.Size(13, 13)
        Me.lblConsumptionResult.TabIndex = 14
        Me.lblConsumptionResult.Text = "0"
        '
        'lblTotalBillResults
        '
        Me.lblTotalBillResults.AutoSize = True
        Me.lblTotalBillResults.Location = New System.Drawing.Point(252, 323)
        Me.lblTotalBillResults.Name = "lblTotalBillResults"
        Me.lblTotalBillResults.Size = New System.Drawing.Size(13, 13)
        Me.lblTotalBillResults.TabIndex = 15
        Me.lblTotalBillResults.Text = "0"
        '
        'frmElectricBillCalc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblTotalBillResults)
        Me.Controls.Add(Me.lblConsumptionResult)
        Me.Controls.Add(Me.txtRate)
        Me.Controls.Add(Me.txtCurrentReading)
        Me.Controls.Add(Me.txtPrevReading)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.lblTotalBill)
        Me.Controls.Add(Me.lblConsumption)
        Me.Controls.Add(Me.lblRate)
        Me.Controls.Add(Me.lblCurrentReading)
        Me.Controls.Add(Me.lblPrevReading)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.Controls.Add(Me.lblDescription)
        Me.Name = "frmElectricBillCalc"
        Me.Text = "frmElectricBillCalc"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblDescription As Label
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblPrevReading As Label
    Friend WithEvents lblCurrentReading As Label
    Friend WithEvents lblRate As Label
    Friend WithEvents lblConsumption As Label
    Friend WithEvents lblTotalBill As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtPrevReading As TextBox
    Friend WithEvents txtCurrentReading As TextBox
    Friend WithEvents txtRate As TextBox
    Friend WithEvents lblConsumptionResult As Label
    Friend WithEvents lblTotalBillResults As Label
End Class
