<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtFirstName = New TextBox()
        txtLastName = New TextBox()
        txtMiddleName = New TextBox()
        txtCourse = New TextBox()
        txtYear = New TextBox()
        txtAddress = New TextBox()
        txtAge = New TextBox()
        cmbCivilStatus = New ComboBox()
        cmbGender = New ComboBox()
        btnSave = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        SuspendLayout()
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(42, 49)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(125, 27)
        txtFirstName.TabIndex = 0
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(42, 118)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(125, 27)
        txtLastName.TabIndex = 1
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Location = New Point(42, 184)
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(125, 27)
        txtMiddleName.TabIndex = 2
        ' 
        ' txtCourse
        ' 
        txtCourse.Location = New Point(42, 248)
        txtCourse.Name = "txtCourse"
        txtCourse.Size = New Size(125, 27)
        txtCourse.TabIndex = 3
        ' 
        ' txtYear
        ' 
        txtYear.Location = New Point(389, 49)
        txtYear.Name = "txtYear"
        txtYear.Size = New Size(125, 27)
        txtYear.TabIndex = 4
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(389, 118)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(125, 27)
        txtAddress.TabIndex = 5
        ' 
        ' txtAge
        ' 
        txtAge.Location = New Point(224, 184)
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(125, 27)
        txtAge.TabIndex = 6
        ' 
        ' cmbCivilStatus
        ' 
        cmbCivilStatus.FormattingEnabled = True
        cmbCivilStatus.Items.AddRange(New Object() {"Single", "Married", "Widowed", "Separated"})
        cmbCivilStatus.Location = New Point(389, 247)
        cmbCivilStatus.Name = "cmbCivilStatus"
        cmbCivilStatus.Size = New Size(151, 28)
        cmbCivilStatus.TabIndex = 7
        ' 
        ' cmbGender
        ' 
        cmbGender.FormattingEnabled = True
        cmbGender.Items.AddRange(New Object() {"Male", "Female"})
        cmbGender.Location = New Point(389, 183)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(151, 28)
        cmbGender.TabIndex = 8
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(224, 240)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(114, 43)
        btnSave.TabIndex = 9
        btnSave.Text = "SAVE"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(42, 95)
        Label1.Name = "Label1"
        Label1.Size = New Size(88, 20)
        Label1.TabIndex = 10
        Label1.Text = "LAST NAME"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(42, 26)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 20)
        Label2.TabIndex = 11
        Label2.Text = "FIRST NAME"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(42, 161)
        Label3.Name = "Label3"
        Label3.Size = New Size(109, 20)
        Label3.TabIndex = 12
        Label3.Text = "MIDDLE NAME"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(42, 225)
        Label4.Name = "Label4"
        Label4.Size = New Size(64, 20)
        Label4.TabIndex = 13
        Label4.Text = "COURSE"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(389, 26)
        Label5.Name = "Label5"
        Label5.Size = New Size(44, 20)
        Label5.TabIndex = 14
        Label5.Text = "YEAR"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(389, 95)
        Label6.Name = "Label6"
        Label6.Size = New Size(74, 20)
        Label6.TabIndex = 15
        Label6.Text = "ADDRESS"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(224, 161)
        Label7.Name = "Label7"
        Label7.Size = New Size(37, 20)
        Label7.TabIndex = 16
        Label7.Text = "AGE"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(389, 159)
        Label8.Name = "Label8"
        Label8.Size = New Size(66, 20)
        Label8.TabIndex = 17
        Label8.Text = "GENDER"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(389, 224)
        Label9.Name = "Label9"
        Label9.Size = New Size(96, 20)
        Label9.TabIndex = 18
        Label9.Text = "CIVIL STATUS"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(737, 525)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnSave)
        Controls.Add(cmbGender)
        Controls.Add(cmbCivilStatus)
        Controls.Add(txtAge)
        Controls.Add(txtAddress)
        Controls.Add(txtYear)
        Controls.Add(txtCourse)
        Controls.Add(txtMiddleName)
        Controls.Add(txtLastName)
        Controls.Add(txtFirstName)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents txtYear As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtAge As TextBox
    Friend WithEvents cmbCivilStatus As ComboBox
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents btnSave As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label

End Class
