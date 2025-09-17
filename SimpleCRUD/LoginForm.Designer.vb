<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Idlabel = New Label()
        passwordlabel = New Label()
        ID = New TextBox()
        Password = New TextBox()
        LoginBtn = New Button()
        GroupBox1 = New GroupBox()
        Label1 = New Label()
        Signup = New Button()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Idlabel
        ' 
        Idlabel.AutoSize = True
        Idlabel.Location = New Point(27, 62)
        Idlabel.Name = "Idlabel"
        Idlabel.Size = New Size(24, 20)
        Idlabel.TabIndex = 0
        Idlabel.Text = "ID"
        ' 
        ' passwordlabel
        ' 
        passwordlabel.AutoSize = True
        passwordlabel.Location = New Point(27, 125)
        passwordlabel.Name = "passwordlabel"
        passwordlabel.Size = New Size(70, 20)
        passwordlabel.TabIndex = 1
        passwordlabel.Text = "Password"
        ' 
        ' ID
        ' 
        ID.Location = New Point(112, 55)
        ID.Name = "ID"
        ID.Size = New Size(208, 27)
        ID.TabIndex = 2
        ' 
        ' Password
        ' 
        Password.Location = New Point(112, 118)
        Password.Name = "Password"
        Password.Size = New Size(208, 27)
        Password.TabIndex = 3
        ' 
        ' LoginBtn
        ' 
        LoginBtn.Location = New Point(112, 166)
        LoginBtn.Name = "LoginBtn"
        LoginBtn.Size = New Size(94, 29)
        LoginBtn.TabIndex = 4
        LoginBtn.Text = "Login"
        LoginBtn.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Signup)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Idlabel)
        GroupBox1.Controls.Add(LoginBtn)
        GroupBox1.Controls.Add(passwordlabel)
        GroupBox1.Controls.Add(Password)
        GroupBox1.Controls.Add(ID)
        GroupBox1.Location = New Point(205, 90)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(362, 249)
        GroupBox1.TabIndex = 5
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(212, 170)
        Label1.Name = "Label1"
        Label1.Size = New Size(25, 20)
        Label1.TabIndex = 5
        Label1.Text = "Or"
        ' 
        ' Signup
        ' 
        Signup.Location = New Point(243, 166)
        Signup.Name = "Signup"
        Signup.Size = New Size(77, 29)
        Signup.TabIndex = 6
        Signup.Text = "Signup"
        Signup.UseVisualStyleBackColor = True
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(GroupBox1)
        Name = "LoginForm"
        Text = "LoginForm"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Idlabel As Label
    Friend WithEvents passwordlabel As Label
    Friend WithEvents ID As TextBox
    Friend WithEvents Password As TextBox
    Friend WithEvents LoginBtn As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Signup As Button
    Friend WithEvents Label1 As Label
End Class
