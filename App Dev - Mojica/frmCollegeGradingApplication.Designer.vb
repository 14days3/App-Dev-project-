<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCollegeGradingApplication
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCollegeGradingApplication))
        Me.lblEnterGrade = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtStudentNumber = New System.Windows.Forms.TextBox()
        Me.txtStudentName = New System.Windows.Forms.TextBox()
        Me.txtPrelims = New System.Windows.Forms.TextBox()
        Me.txtMidterms = New System.Windows.Forms.TextBox()
        Me.txtPrefinals = New System.Windows.Forms.TextBox()
        Me.txtFinals = New System.Windows.Forms.TextBox()
        Me.cbbCourse = New System.Windows.Forms.ComboBox()
        Me.cbbSubject = New System.Windows.Forms.ComboBox()
        Me.lblFinalGradeResult = New System.Windows.Forms.Label()
        Me.lblRemarksResults = New System.Windows.Forms.Label()
        Me.btnCompute = New System.Windows.Forms.Button()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblSubject = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.lblCourse = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.lblStudentName = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.lblStudentNumber = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.lblFinals = New System.Windows.Forms.Label()
        Me.lblPrefinals = New System.Windows.Forms.Label()
        Me.lblMidterms = New System.Windows.Forms.Label()
        Me.lblPrelims = New System.Windows.Forms.Label()
        Me.lbl29 = New System.Windows.Forms.Label()
        Me.lbl28 = New System.Windows.Forms.Label()
        Me.lblRemarks = New System.Windows.Forms.Label()
        Me.lblFinalGrade = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblEnterGrade
        '
        Me.lblEnterGrade.AutoSize = True
        Me.lblEnterGrade.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnterGrade.Location = New System.Drawing.Point(22, 188)
        Me.lblEnterGrade.Name = "lblEnterGrade"
        Me.lblEnterGrade.Size = New System.Drawing.Size(161, 18)
        Me.lblEnterGrade.TabIndex = 8
        Me.lblEnterGrade.Text = "Student Information"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Modern No. 20", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(581, 60)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = resources.GetString("Label2.Text")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(22, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(219, 18)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "College Grading Application"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(22, 229)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 18)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Student Number"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(22, 271)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(98, 18)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Student Name"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(22, 313)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 18)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Course"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(22, 353)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 18)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Subject"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(22, 394)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(110, 18)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Grade Details"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(22, 430)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 18)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Prelims"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(22, 467)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(70, 18)
        Me.Label9.TabIndex = 15
        Me.Label9.Text = "Midterms"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(22, 504)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(68, 18)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Prefinals"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(22, 542)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(50, 18)
        Me.Label11.TabIndex = 17
        Me.Label11.Text = "Finals"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(29, 646)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(64, 18)
        Me.Label12.TabIndex = 18
        Me.Label12.Text = "Remarks"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(29, 599)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(87, 18)
        Me.Label13.TabIndex = 19
        Me.Label13.Text = "Final Grade"
        '
        'txtStudentNumber
        '
        Me.txtStudentNumber.Location = New System.Drawing.Point(203, 229)
        Me.txtStudentNumber.Name = "txtStudentNumber"
        Me.txtStudentNumber.Size = New System.Drawing.Size(342, 20)
        Me.txtStudentNumber.TabIndex = 21
        '
        'txtStudentName
        '
        Me.txtStudentName.Location = New System.Drawing.Point(203, 269)
        Me.txtStudentName.Name = "txtStudentName"
        Me.txtStudentName.Size = New System.Drawing.Size(342, 20)
        Me.txtStudentName.TabIndex = 22
        '
        'txtPrelims
        '
        Me.txtPrelims.Location = New System.Drawing.Point(203, 428)
        Me.txtPrelims.Name = "txtPrelims"
        Me.txtPrelims.Size = New System.Drawing.Size(194, 20)
        Me.txtPrelims.TabIndex = 23
        '
        'txtMidterms
        '
        Me.txtMidterms.Location = New System.Drawing.Point(203, 470)
        Me.txtMidterms.Name = "txtMidterms"
        Me.txtMidterms.Size = New System.Drawing.Size(194, 20)
        Me.txtMidterms.TabIndex = 24
        '
        'txtPrefinals
        '
        Me.txtPrefinals.Location = New System.Drawing.Point(203, 505)
        Me.txtPrefinals.Name = "txtPrefinals"
        Me.txtPrefinals.Size = New System.Drawing.Size(194, 20)
        Me.txtPrefinals.TabIndex = 25
        '
        'txtFinals
        '
        Me.txtFinals.Location = New System.Drawing.Point(203, 545)
        Me.txtFinals.Name = "txtFinals"
        Me.txtFinals.Size = New System.Drawing.Size(194, 20)
        Me.txtFinals.TabIndex = 26
        '
        'cbbCourse
        '
        Me.cbbCourse.FormattingEnabled = True
        Me.cbbCourse.Items.AddRange(New Object() {"BSIT", "BSHM", "BSCS"})
        Me.cbbCourse.Location = New System.Drawing.Point(203, 313)
        Me.cbbCourse.Name = "cbbCourse"
        Me.cbbCourse.Size = New System.Drawing.Size(165, 21)
        Me.cbbCourse.TabIndex = 27
        '
        'cbbSubject
        '
        Me.cbbSubject.FormattingEnabled = True
        Me.cbbSubject.Items.AddRange(New Object() {"Lycean Spirit", "Lifes n Works of Rizal"})
        Me.cbbSubject.Location = New System.Drawing.Point(203, 353)
        Me.cbbSubject.Name = "cbbSubject"
        Me.cbbSubject.Size = New System.Drawing.Size(165, 21)
        Me.cbbSubject.TabIndex = 28
        '
        'lblFinalGradeResult
        '
        Me.lblFinalGradeResult.AutoSize = True
        Me.lblFinalGradeResult.Font = New System.Drawing.Font("Modern No. 20", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalGradeResult.Location = New System.Drawing.Point(170, 599)
        Me.lblFinalGradeResult.Name = "lblFinalGradeResult"
        Me.lblFinalGradeResult.Size = New System.Drawing.Size(11, 15)
        Me.lblFinalGradeResult.TabIndex = 29
        Me.lblFinalGradeResult.Text = "-"
        '
        'lblRemarksResults
        '
        Me.lblRemarksResults.AutoSize = True
        Me.lblRemarksResults.Font = New System.Drawing.Font("Modern No. 20", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemarksResults.Location = New System.Drawing.Point(170, 646)
        Me.lblRemarksResults.Name = "lblRemarksResults"
        Me.lblRemarksResults.Size = New System.Drawing.Size(11, 15)
        Me.lblRemarksResults.TabIndex = 30
        Me.lblRemarksResults.Text = "-"
        '
        'btnCompute
        '
        Me.btnCompute.Location = New System.Drawing.Point(173, 698)
        Me.btnCompute.Name = "btnCompute"
        Me.btnCompute.Size = New System.Drawing.Size(159, 43)
        Me.btnCompute.TabIndex = 31
        Me.btnCompute.Text = "Compute"
        Me.btnCompute.UseVisualStyleBackColor = True
        '
        'btnGenerate
        '
        Me.btnGenerate.Location = New System.Drawing.Point(364, 698)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(159, 43)
        Me.btnGenerate.TabIndex = 32
        Me.btnGenerate.Text = "Generate Class Card"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Controls.Add(Me.lblRemarks)
        Me.Panel1.Controls.Add(Me.lblFinalGrade)
        Me.Panel1.Controls.Add(Me.lbl28)
        Me.Panel1.Controls.Add(Me.lbl29)
        Me.Panel1.Controls.Add(Me.lblFinals)
        Me.Panel1.Controls.Add(Me.lblPrefinals)
        Me.Panel1.Controls.Add(Me.lblMidterms)
        Me.Panel1.Controls.Add(Me.lblPrelims)
        Me.Panel1.Controls.Add(Me.Label23)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.lblSubject)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.lblCourse)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.lblStudentName)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.lblStudentNumber)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Location = New System.Drawing.Point(173, 236)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(412, 329)
        Me.Panel1.TabIndex = 33
        Me.Panel1.Visible = False
        '
        'lblSubject
        '
        Me.lblSubject.AutoSize = True
        Me.lblSubject.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubject.Location = New System.Drawing.Point(132, 132)
        Me.lblSubject.Name = "lblSubject"
        Me.lblSubject.Size = New System.Drawing.Size(13, 18)
        Me.lblSubject.TabIndex = 37
        Me.lblSubject.Text = "-"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(13, 135)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(54, 18)
        Me.Label14.TabIndex = 38
        Me.Label14.Text = "Subject"
        '
        'lblCourse
        '
        Me.lblCourse.AutoSize = True
        Me.lblCourse.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCourse.Location = New System.Drawing.Point(132, 105)
        Me.lblCourse.Name = "lblCourse"
        Me.lblCourse.Size = New System.Drawing.Size(13, 18)
        Me.lblCourse.TabIndex = 36
        Me.lblCourse.Text = "-"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(13, 13)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(161, 18)
        Me.Label18.TabIndex = 34
        Me.Label18.Text = "Student Information"
        '
        'lblStudentName
        '
        Me.lblStudentName.AutoSize = True
        Me.lblStudentName.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudentName.Location = New System.Drawing.Point(132, 79)
        Me.lblStudentName.Name = "lblStudentName"
        Me.lblStudentName.Size = New System.Drawing.Size(13, 18)
        Me.lblStudentName.TabIndex = 35
        Me.lblStudentName.Text = "-"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(13, 107)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(50, 18)
        Me.Label15.TabIndex = 37
        Me.Label15.Text = "Course"
        '
        'lblStudentNumber
        '
        Me.lblStudentNumber.AutoSize = True
        Me.lblStudentNumber.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudentNumber.Location = New System.Drawing.Point(132, 54)
        Me.lblStudentNumber.Name = "lblStudentNumber"
        Me.lblStudentNumber.Size = New System.Drawing.Size(13, 18)
        Me.lblStudentNumber.TabIndex = 34
        Me.lblStudentNumber.Text = "-"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(13, 54)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(113, 18)
        Me.Label17.TabIndex = 35
        Me.Label17.Text = "Student Number"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(13, 79)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(98, 18)
        Me.Label16.TabIndex = 36
        Me.Label16.Text = "Student Name"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(13, 166)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(110, 18)
        Me.Label19.TabIndex = 39
        Me.Label19.Text = "Grade Details"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(13, 199)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(58, 18)
        Me.Label20.TabIndex = 40
        Me.Label20.Text = "Prelims"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(13, 228)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(70, 18)
        Me.Label21.TabIndex = 41
        Me.Label21.Text = "Midterms"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(13, 258)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(68, 18)
        Me.Label22.TabIndex = 42
        Me.Label22.Text = "Prefinals"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(13, 286)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(50, 18)
        Me.Label23.TabIndex = 43
        Me.Label23.Text = "Finals"
        '
        'lblFinals
        '
        Me.lblFinals.AutoSize = True
        Me.lblFinals.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinals.Location = New System.Drawing.Point(132, 281)
        Me.lblFinals.Name = "lblFinals"
        Me.lblFinals.Size = New System.Drawing.Size(13, 18)
        Me.lblFinals.TabIndex = 47
        Me.lblFinals.Text = "-"
        '
        'lblPrefinals
        '
        Me.lblPrefinals.AutoSize = True
        Me.lblPrefinals.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrefinals.Location = New System.Drawing.Point(132, 254)
        Me.lblPrefinals.Name = "lblPrefinals"
        Me.lblPrefinals.Size = New System.Drawing.Size(13, 18)
        Me.lblPrefinals.TabIndex = 46
        Me.lblPrefinals.Text = "-"
        '
        'lblMidterms
        '
        Me.lblMidterms.AutoSize = True
        Me.lblMidterms.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMidterms.Location = New System.Drawing.Point(132, 228)
        Me.lblMidterms.Name = "lblMidterms"
        Me.lblMidterms.Size = New System.Drawing.Size(13, 18)
        Me.lblMidterms.TabIndex = 45
        Me.lblMidterms.Text = "-"
        '
        'lblPrelims
        '
        Me.lblPrelims.AutoSize = True
        Me.lblPrelims.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrelims.Location = New System.Drawing.Point(132, 203)
        Me.lblPrelims.Name = "lblPrelims"
        Me.lblPrelims.Size = New System.Drawing.Size(13, 18)
        Me.lblPrelims.TabIndex = 44
        Me.lblPrelims.Text = "-"
        '
        'lbl29
        '
        Me.lbl29.AutoSize = True
        Me.lbl29.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl29.Location = New System.Drawing.Point(217, 254)
        Me.lbl29.Name = "lbl29"
        Me.lbl29.Size = New System.Drawing.Size(87, 18)
        Me.lbl29.TabIndex = 48
        Me.lbl29.Text = "Final Grade"
        '
        'lbl28
        '
        Me.lbl28.AutoSize = True
        Me.lbl28.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl28.Location = New System.Drawing.Point(217, 286)
        Me.lbl28.Name = "lbl28"
        Me.lbl28.Size = New System.Drawing.Size(64, 18)
        Me.lbl28.TabIndex = 49
        Me.lbl28.Text = "Remarks"
        '
        'lblRemarks
        '
        Me.lblRemarks.AutoSize = True
        Me.lblRemarks.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRemarks.Location = New System.Drawing.Point(334, 285)
        Me.lblRemarks.Name = "lblRemarks"
        Me.lblRemarks.Size = New System.Drawing.Size(13, 18)
        Me.lblRemarks.TabIndex = 51
        Me.lblRemarks.Text = "-"
        '
        'lblFinalGrade
        '
        Me.lblFinalGrade.AutoSize = True
        Me.lblFinalGrade.Font = New System.Drawing.Font("Modern No. 20", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalGrade.Location = New System.Drawing.Point(334, 258)
        Me.lblFinalGrade.Name = "lblFinalGrade"
        Me.lblFinalGrade.Size = New System.Drawing.Size(13, 18)
        Me.lblFinalGrade.TabIndex = 50
        Me.lblFinalGrade.Text = "-"
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(557, 698)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(159, 43)
        Me.btnClear.TabIndex = 34
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'ColorDialog1
        '
        Me.ColorDialog1.Color = System.Drawing.Color.Red
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Red
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.btnClose.Location = New System.Drawing.Point(371, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(38, 23)
        Me.btnClose.TabIndex = 52
        Me.btnClose.Text = "X"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'frmCollegeGradingApplication
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(837, 823)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnGenerate)
        Me.Controls.Add(Me.btnCompute)
        Me.Controls.Add(Me.lblRemarksResults)
        Me.Controls.Add(Me.lblFinalGradeResult)
        Me.Controls.Add(Me.cbbSubject)
        Me.Controls.Add(Me.cbbCourse)
        Me.Controls.Add(Me.txtFinals)
        Me.Controls.Add(Me.txtPrefinals)
        Me.Controls.Add(Me.txtMidterms)
        Me.Controls.Add(Me.txtPrelims)
        Me.Controls.Add(Me.txtStudentName)
        Me.Controls.Add(Me.txtStudentNumber)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblEnterGrade)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmCollegeGradingApplication"
        Me.Text = "frmCollegeGradingApplication"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblEnterGrade As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtStudentNumber As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtPrelims As TextBox
    Friend WithEvents txtMidterms As TextBox
    Friend WithEvents txtPrefinals As TextBox
    Friend WithEvents txtFinals As TextBox
    Friend WithEvents cbbCourse As ComboBox
    Friend WithEvents cbbSubject As ComboBox
    Friend WithEvents lblFinalGradeResult As Label
    Friend WithEvents lblRemarksResults As Label
    Friend WithEvents btnCompute As Button
    Friend WithEvents btnGenerate As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents lblSubject As Label
    Friend WithEvents lblCourse As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents lblStudentNumber As Label
    Friend WithEvents lbl28 As Label
    Friend WithEvents lbl29 As Label
    Friend WithEvents lblFinals As Label
    Friend WithEvents lblPrefinals As Label
    Friend WithEvents lblMidterms As Label
    Friend WithEvents lblPrelims As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents lblRemarks As Label
    Friend WithEvents lblFinalGrade As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents ColorDialog1 As ColorDialog
    Friend WithEvents btnClose As Button
End Class
