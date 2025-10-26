Imports MySql.Data.MySqlClient

Public Class Form1
    ' >>> Adjust these to your MySQL setup <<<
    Private ReadOnly connStr As String =
    "server=localhost;user id=root;password=;database=test2;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' lock combobox to list only
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCivilStatus.DropDownStyle = ComboBoxStyle.DropDownList

        ' required options from the activity
        cmbGender.Items.Clear()
        cmbGender.Items.AddRange(New Object() {"Male", "Female"})
        cmbCivilStatus.Items.Clear()
        cmbCivilStatus.Items.AddRange(New Object() {"Single", "Married", "Widowed", "Separated"})
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' --- simple input checks ---
        If String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse
           String.IsNullOrWhiteSpace(txtLastName.Text) OrElse
           cmbGender.SelectedIndex = -1 OrElse
           cmbCivilStatus.SelectedIndex = -1 Then

            MessageBox.Show("Please fill First Name, Last Name, Gender, and Civil Status.", "Missing info",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim ageValue As Integer
        If Not Integer.TryParse(txtAge.Text.Trim(), ageValue) Then
            MessageBox.Show("Age must be a whole number.", "Invalid age",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' --- insert to DB using parameters (safe) ---
        Dim sql As String =
            "INSERT INTO person " &
            "(firstname, lastname, middlename, course, year, address, gender, civilstatus, age) " &
            "VALUES (@firstname, @lastname, @middlename, @course, @year, @address, @gender, @civilstatus, @age);"

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@firstname", txtFirstName.Text.Trim())
                    cmd.Parameters.AddWithValue("@lastname", txtLastName.Text.Trim())
                    cmd.Parameters.AddWithValue("@middlename", txtMiddleName.Text.Trim())
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text.Trim())
                    cmd.Parameters.AddWithValue("@year", txtYear.Text.Trim()) ' activity says VARCHAR(10)
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim())
                    cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@civilstatus", cmbCivilStatus.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@age", ageValue)

                    Dim rows = cmd.ExecuteNonQuery()
                    If rows = 1 Then
                        MessageBox.Show("Record saved to database.", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ClearForm()
                    Else
                        MessageBox.Show("Nothing was saved. Please try again.", "Notice",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ClearForm()
        For Each ctl In Me.Controls
            If TypeOf ctl Is TextBox Then DirectCast(ctl, TextBox).Clear()
        Next
        cmbGender.SelectedIndex = -1
        cmbCivilStatus.SelectedIndex = -1
        txtFirstName.Focus()
    End Sub
End Class
