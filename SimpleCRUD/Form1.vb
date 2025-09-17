Imports MySql.Data.MySqlClient

Public Class Form1
    Private connectionString As String = "server=localhost;user id=root;password=;database=db_record;"



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RetrieveData()
    End Sub

    Private Sub RetrieveData()
        Dim query As String = "SELECT id, fname, lname, gender, organization, age FROM names"
        Using connection As New MySqlConnection(connectionString)
            Using adapter As New MySqlDataAdapter(query, connection)
                Dim table As New DataTable()
                Try
                    adapter.Fill(table)
                    dgvNames.DataSource = table

                    dgvNames.Columns("id").HeaderText = "Student ID"
                    dgvNames.Columns("fname").HeaderText = "First Name"
                    dgvNames.Columns("lname").HeaderText = "Last Name"
                    dgvNames.Columns("gender").HeaderText = "Gender"
                    dgvNames.Columns("organization").HeaderText = "Organization"
                    dgvNames.Columns("age").HeaderText = "Age"

                Catch ex As MySqlException
                    MessageBox.Show("Error:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub


    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblTest.Click
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles updateID.Click
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles updateLNAME.TextChanged
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles deleteLNAME.Click
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles deleteFNAME.Click
    End Sub

    Private Sub btnTest_Click(sender As Object, e As EventArgs) Handles btnTest.Click
        Dim connection As New MySqlConnection(connectionString)
        Try
            connection.Open()
            lblTest.Text = "Connected"
            lblTest.ForeColor = Color.Green
        Catch ex As MySqlException
            lblTest.Text = "Error:" & ex.Message
            lblTest.ForeColor = Color.Red
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub

    Private Sub btnSubmit_TextChanged(sender As Object, e As EventArgs)
    End Sub

    ' ✅ Fixed Insert with duplicate check
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If String.IsNullOrWhiteSpace(inputFNAME.Text) OrElse String.IsNullOrWhiteSpace(inputLNAME.Text) Then
            MessageBox.Show("First Name and Last name cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Else
            Dim checkQuery As String = "SELECT COUNT(*) FROM names WHERE fname = @fname AND lname = @lname"
            Dim insertQuery As String = "INSERT INTO names (fname, lname) VALUES (@fname, @lname)"

            Using connection As New MySqlConnection(connectionString)
                Using checkCommand As New MySqlCommand(checkQuery, connection)
                    checkCommand.Parameters.AddWithValue("@fname", inputFNAME.Text)
                    checkCommand.Parameters.AddWithValue("@lname", inputLNAME.Text)

                    Try
                        connection.Open()
                        Dim count As Integer = Convert.ToInt32(checkCommand.ExecuteScalar())

                        If count > 0 Then
                            MessageBox.Show("Record already exists. Duplicate not allowed.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Else
                            ' Insert if no duplicate
                            Using insertCommand As New MySqlCommand(insertQuery, connection)
                                insertCommand.Parameters.AddWithValue("@fname", inputFNAME.Text)
                                insertCommand.Parameters.AddWithValue("@lname", inputLNAME.Text)
                                insertCommand.ExecuteNonQuery()
                            End Using

                            MessageBox.Show("Record created successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            RetrieveData()
                            inputFNAME.Clear()
                            inputLNAME.Clear()
                        End If

                    Catch ex As MySqlException
                        MessageBox.Show("Error:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        End If
    End Sub

    Private Sub dgvNames_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNames.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvNames.Rows(e.RowIndex)
            updateID.Text = selectedRow.Cells("id").Value.ToString()
            updateFNAME.Text = selectedRow.Cells("fname").Value.ToString()
            updateLNAME.Text = selectedRow.Cells("lname").Value.ToString()
            deleteID.Text = selectedRow.Cells("id").Value.ToString()
            deleteFNAME.Text = selectedRow.Cells("fname").Value.ToString()
            deleteLNAME.Text = selectedRow.Cells("lname").Value.ToString()
        End If
    End Sub

    Private Sub Retrieve_Enter(sender As Object, e As EventArgs) Handles Retrieve.Enter
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(deleteID.Text) Then
            MessageBox.Show("Please select a record to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.No Then
            Return
        End If

        Dim query = "DELETE FROM names WHERE id = @id"
        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@id", deleteID.Text)
                Try
                    connection.Open()
                    command.ExecuteNonQuery()
                    MessageBox.Show("Record deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    RetrieveData()

                    deleteID.Text = String.Empty
                    deleteFNAME.Text = String.Empty
                    deleteLNAME.Text = String.Empty

                Catch ex As MySqlException
                    MessageBox.Show("Error:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrWhiteSpace(updateID.Text) Then
            MessageBox.Show("Please select a record to update", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        If String.IsNullOrWhiteSpace(updateFNAME.Text) OrElse String.IsNullOrWhiteSpace(updateLNAME.Text) Then
            MessageBox.Show("First Name and Last name cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Dim query = "Update names Set fname = @fname, lname = @lname Where id = @id"

        Using connection As New MySqlConnection(connectionString)
            Using Command As New MySqlCommand(query, connection)
                Command.Parameters.AddWithValue("@id", updateID.Text)
                Command.Parameters.AddWithValue("@fname", updateFNAME.Text)
                Command.Parameters.AddWithValue("@lname", updateLNAME.Text)
                Try
                    connection.Open()
                    Command.ExecuteNonQuery()
                    MessageBox.Show("Record updated succesfully", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    RetrieveData()
                Catch ex As MySqlException
                    MessageBox.Show("Error:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub Searchbox_TextChanged(sender As Object, e As EventArgs) Handles Searchbox.TextChanged

    End Sub

    Private Sub SearchBtn_Click(sender As Object, e As EventArgs) Handles SearchBtn.Click
        Dim searchText As String = Searchbox.Text

        ' Remove any stray CR/LF and trim spaces
        searchText = searchText.Replace(vbCr, "").Replace(vbLf, "").Trim()

        Dim query As String = ""
        Dim isNumericSearch As Boolean = Integer.TryParse(searchText, Nothing)

        If String.IsNullOrEmpty(searchText) Then
            query = "SELECT id, fname, lname, gender, organization, age FROM names"
        ElseIf isNumericSearch Then
            query = "SELECT id, fname, lname, gender, organization, age 
             FROM names 
             WHERE id = @id OR age = @id"
        Else
            query = "SELECT id, fname, lname, gender, organization, age 
             FROM names 
             WHERE fname LIKE @search 
                OR lname LIKE @search 
                OR gender LIKE @search 
                OR organization LIKE @search 
                OR CAST(age AS CHAR) LIKE @search"
        End If


        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                If isNumericSearch Then
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(searchText))
                ElseIf Not String.IsNullOrEmpty(searchText) Then
                    command.Parameters.AddWithValue("@search", "%" & searchText & "%")
                End If

                Using adapter As New MySqlDataAdapter(command)
                    Dim table As New DataTable()
                    Try
                        adapter.Fill(table)

                        If table.Rows.Count > 0 Then
                            dgvNames.DataSource = table
                            dgvNames.Columns("id").HeaderText = "Student ID"
                            dgvNames.Columns("fname").HeaderText = "First Name"
                            dgvNames.Columns("lname").HeaderText = "Last Name"
                            dgvNames.Columns("gender").HeaderText = "Gender"
                            dgvNames.Columns("organization").HeaderText = "Organization"
                        Else
                            MessageBox.Show("No results found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            dgvNames.DataSource = Nothing
                        End If

                    Catch ex As MySqlException
                        MessageBox.Show("Error:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        End Using
    End Sub
    Private Sub Searchbox_KeyDown(sender As Object, e As KeyEventArgs) Handles Searchbox.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True   ' Prevents ding sound / newline
            SearchBtn.PerformClick()    ' Calls the same search code
        End If
    End Sub

    Private Sub RefreshBtn_Click(sender As Object, e As EventArgs) Handles RefreshBtn.Click
        Searchbox.Clear()
        RetrieveData()

    End Sub

    ' Refresh the grid every time Form1 becomes active (after login/signup)
    Private Sub Form1_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        RetrieveData()
    End Sub

End Class


