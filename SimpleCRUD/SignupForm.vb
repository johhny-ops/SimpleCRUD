Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class SignupForm
    Private connectionString As String = "server=localhost;userid=root;password=;database=db_record;"

    Private ReadOnly Orgs As String() = {"gmits", "pgits", "psits"}
    Private suppressComboUpdates As Boolean = False

    Private Sub SignupForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        suppressComboUpdates = True
        oraganization.Items.Clear()
        ComboBox2.Items.Clear()
        oraganization.Items.AddRange(Orgs)
        ComboBox2.Items.AddRange(Orgs)
        oraganization.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        suppressComboUpdates = False
    End Sub

    Private Sub oraganization_SelectedIndexChanged(sender As Object, e As EventArgs) Handles oraganization.SelectedIndexChanged
        UpdateComboBoxes()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        UpdateComboBoxes()
    End Sub

    Private Sub UpdateComboBoxes()
        If suppressComboUpdates Then Return
        suppressComboUpdates = True

        Dim sel1 As String = If(oraganization.SelectedItem IsNot Nothing, oraganization.SelectedItem.ToString(), String.Empty)
        Dim sel2 As String = If(ComboBox2.SelectedItem IsNot Nothing, ComboBox2.SelectedItem.ToString(), String.Empty)

        ComboBox2.Items.Clear()
        For Each o As String In Orgs
            If o <> sel1 Then ComboBox2.Items.Add(o)
        Next

        oraganization.Items.Clear()
        For Each o As String In Orgs
            If o <> sel2 Then oraganization.Items.Add(o)
        Next

        If Not String.IsNullOrEmpty(sel1) AndAlso oraganization.Items.Contains(sel1) Then
            oraganization.SelectedItem = sel1
        Else
            oraganization.SelectedIndex = -1
        End If

        If Not String.IsNullOrEmpty(sel2) AndAlso ComboBox2.Items.Contains(sel2) Then
            ComboBox2.SelectedItem = sel2
        Else
            ComboBox2.SelectedIndex = -1
        End If

        suppressComboUpdates = False
    End Sub

    ' MD5 Hashing
    Private Function HashPassword(password As String) As String
        password = password.Trim()
        Using md5 As MD5 = MD5.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = md5.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b As Byte In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Private Sub signupbtn_Click(sender As Object, e As EventArgs) Handles signupbtn.Click
        Dim userID = ID.Text.Trim()
        Dim fname = Firstname.Text.Trim()
        Dim lname = Lastname.Text.Trim()
        Dim pwd = Password.Text.Trim()
        Dim gender = If(male_checkbox.Checked, "Male", "Female")
        Dim userAge As String = age.Text.Trim()

        ' Validate age
        Dim parsedAge As Integer
        If String.IsNullOrEmpty(userAge) OrElse Not Integer.TryParse(userAge, parsedAge) Then
            MessageBox.Show("Please enter a valid numeric age.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        If parsedAge < 5 OrElse parsedAge > 120 Then
            MessageBox.Show("Please enter a valid age between 5 and 120.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim selectedOrgs As String = String.Join(", ", {oraganization.Text.Trim(), ComboBox2.Text.Trim()}.Where(Function(x) Not String.IsNullOrEmpty(x)).Distinct())

        If String.IsNullOrEmpty(userID) Or String.IsNullOrEmpty(fname) Or String.IsNullOrEmpty(lname) Or String.IsNullOrEmpty(pwd) Or String.IsNullOrEmpty(selectedOrgs) Then
            MessageBox.Show("All fields are required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If userID.Length <> 7 OrElse Not IsNumeric(userID) Then
            MessageBox.Show("ID must be exactly 7 digits!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim checkQuery = "SELECT COUNT(*) FROM names WHERE id = @id"
        Dim insertQuery = "INSERT INTO names (id, fname, lname, password, gender, organization, age) VALUES (@id, @fname, @lname, @password, @gender, @organization, @age)"

        Using conn As New MySqlConnection(connectionString)
            conn.Open()

            ' Check duplicate
            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@id", userID)
                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("This ID is already registered.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            ' Insert new user
            Using insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@id", userID)
                insertCmd.Parameters.AddWithValue("@fname", fname)
                insertCmd.Parameters.AddWithValue("@lname", lname)
                insertCmd.Parameters.AddWithValue("@password", HashPassword(pwd))
                insertCmd.Parameters.AddWithValue("@gender", gender)
                insertCmd.Parameters.AddWithValue("@organization", selectedOrgs)
                insertCmd.Parameters.AddWithValue("@age", parsedAge)
                insertCmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Signup successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Dim loginForm As New LoginForm()
        loginForm.Show()
        Me.Hide()
    End Sub

    Private Sub age_TextChanged(sender As Object, e As EventArgs) Handles age.TextChanged
        ' Optional: live validation
        If Not String.IsNullOrEmpty(age.Text) AndAlso Not IsNumeric(age.Text) Then
            MessageBox.Show("Age must be numeric.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            age.Clear()
        End If
    End Sub
End Class
