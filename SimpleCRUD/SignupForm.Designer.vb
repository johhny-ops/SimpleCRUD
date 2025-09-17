<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SignupForm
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
        Label1 = New Label()
        Label2 = New Label()
        Firstname = New TextBox()
        Lastname = New TextBox()
        female = New GroupBox()
        ComboBox2 = New ComboBox()
        oraganization = New ComboBox()
        signupbtn = New Button()
        Label6 = New Label()
        female_checkbox = New CheckBox()
        male_checkbox = New CheckBox()
        Password = New TextBox()
        Label5 = New Label()
        ID = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label7 = New Label()
        age = New TextBox()
        female.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(79, 109)
        Label1.Name = "Label1"
        Label1.Size = New Size(76, 20)
        Label1.TabIndex = 0
        Label1.Text = "FirstName"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(79, 172)
        Label2.Name = "Label2"
        Label2.Size = New Size(75, 20)
        Label2.TabIndex = 1
        Label2.Text = "LastName"
        ' 
        ' Firstname
        ' 
        Firstname.Location = New Point(193, 109)
        Firstname.Name = "Firstname"
        Firstname.Size = New Size(234, 27)
        Firstname.TabIndex = 2
        ' 
        ' Lastname
        ' 
        Lastname.Location = New Point(193, 172)
        Lastname.Name = "Lastname"
        Lastname.Size = New Size(234, 27)
        Lastname.TabIndex = 3
        ' 
        ' female
        ' 
        female.Controls.Add(age)
        female.Controls.Add(Label7)
        female.Controls.Add(ComboBox2)
        female.Controls.Add(oraganization)
        female.Controls.Add(signupbtn)
        female.Controls.Add(Label6)
        female.Controls.Add(female_checkbox)
        female.Controls.Add(male_checkbox)
        female.Controls.Add(Password)
        female.Controls.Add(Label5)
        female.Controls.Add(ID)
        female.Controls.Add(Label4)
        female.Controls.Add(Label3)
        female.Controls.Add(Label1)
        female.Controls.Add(Lastname)
        female.Controls.Add(Label2)
        female.Controls.Add(Firstname)
        female.Location = New Point(170, 122)
        female.Name = "female"
        female.Size = New Size(588, 576)
        female.TabIndex = 4
        female.TabStop = False
        female.Text = "GroupBox1"
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"PGITS", "GMITS", "PSITS"})
        ComboBox2.Location = New Point(324, 376)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(103, 28)
        ComboBox2.TabIndex = 18
        ' 
        ' oraganization
        ' 
        oraganization.FormattingEnabled = True
        oraganization.Items.AddRange(New Object() {"PGITS", "GMITS", "PSITS"})
        oraganization.Location = New Point(195, 376)
        oraganization.Name = "oraganization"
        oraganization.Size = New Size(101, 28)
        oraganization.TabIndex = 17
        ' 
        ' signupbtn
        ' 
        signupbtn.Location = New Point(225, 444)
        signupbtn.Name = "signupbtn"
        signupbtn.Size = New Size(128, 55)
        signupbtn.TabIndex = 16
        signupbtn.Text = "Signup"
        signupbtn.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(79, 384)
        Label6.Name = "Label6"
        Label6.Size = New Size(103, 20)
        Label6.TabIndex = 12
        Label6.Text = "Oraganization"
        ' 
        ' female_checkbox
        ' 
        female_checkbox.AutoSize = True
        female_checkbox.Location = New Point(324, 234)
        female_checkbox.Name = "female_checkbox"
        female_checkbox.Size = New Size(79, 24)
        female_checkbox.TabIndex = 11
        female_checkbox.Text = "Female"
        female_checkbox.UseVisualStyleBackColor = True
        ' 
        ' male_checkbox
        ' 
        male_checkbox.AutoSize = True
        male_checkbox.Location = New Point(195, 234)
        male_checkbox.Name = "male_checkbox"
        male_checkbox.Size = New Size(64, 24)
        male_checkbox.TabIndex = 10
        male_checkbox.Text = "Male"
        male_checkbox.UseVisualStyleBackColor = True
        ' 
        ' Password
        ' 
        Password.Location = New Point(195, 324)
        Password.Name = "Password"
        Password.Size = New Size(234, 27)
        Password.TabIndex = 9
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(84, 331)
        Label5.Name = "Label5"
        Label5.Size = New Size(70, 20)
        Label5.TabIndex = 8
        Label5.Text = "Password"
        ' 
        ' ID
        ' 
        ID.Location = New Point(193, 55)
        ID.Name = "ID"
        ID.Size = New Size(234, 27)
        ID.TabIndex = 7
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(79, 234)
        Label4.Name = "Label4"
        Label4.Size = New Size(57, 20)
        Label4.TabIndex = 5
        Label4.Text = "Gender"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(79, 55)
        Label3.Name = "Label3"
        Label3.Size = New Size(24, 20)
        Label3.TabIndex = 4
        Label3.Text = "ID"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(84, 284)
        Label7.Name = "Label7"
        Label7.Size = New Size(36, 20)
        Label7.TabIndex = 19
        Label7.Text = "Age"
        ' 
        ' age
        ' 
        age.Location = New Point(195, 277)
        age.Name = "age"
        age.Size = New Size(234, 27)
        age.TabIndex = 20
        ' 
        ' SignupForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(914, 793)
        Controls.Add(female)
        Name = "SignupForm"
        Text = "SignupForm"
        female.ResumeLayout(False)
        female.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Firstname As TextBox
    Friend WithEvents Lastname As TextBox
    Friend WithEvents female As GroupBox
    Friend WithEvents ID As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Password As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents signupbtn As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents female_checkbox As CheckBox
    Friend WithEvents male_checkbox As CheckBox
    Friend WithEvents oraganization As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents age As TextBox
    Friend WithEvents Label7 As Label
End Class
