Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class LoginForm
    Private connectionString As String = "server=localhost;userid=root;password=;database=db_record;"

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Password.PasswordChar = "*"c
    End Sub

    Private Function HashPassword(password As String) As String
        password = password.Trim()
        Using md5 As MD5 = MD5.Create()
            Dim bytes = Encoding.UTF8.GetBytes(password)
            Dim hash = md5.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b As Byte In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Private Sub LoginBtn_Click(sender As Object, e As EventArgs) Handles LoginBtn.Click
        Dim userID = ID.Text.Trim()
        Dim userPassword = Password.Text.Trim()

        If String.IsNullOrEmpty(userID) OrElse String.IsNullOrEmpty(userPassword) Then
            MessageBox.Show("Please enter both ID and Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim query = "SELECT password FROM names WHERE id = @id"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open() ' ✅ open connection first
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", userID)
                    Dim storedHashObj = cmd.ExecuteScalar()
                    If storedHashObj IsNot Nothing Then
                        Dim storedHash = storedHashObj.ToString().Trim()
                        If HashPassword(userPassword) = storedHash Then
                            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Dim crudForm As New Form1()
                            crudForm.Show()
                            Me.Hide()
                        Else
                            MessageBox.Show("Invalid Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        MessageBox.Show("ID not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database connection failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Signup_Click(sender As Object, e As EventArgs) Handles Signup.Click
        Dim signup As New SignupForm()
        signup.Show()
        Me.Hide()
    End Sub
End Class
