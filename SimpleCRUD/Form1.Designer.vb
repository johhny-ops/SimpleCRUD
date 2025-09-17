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
        components = New ComponentModel.Container()
        btnTest = New Button()
        Label1 = New Label()
        lblTest = New Label()
        GroupBox1 = New GroupBox()
        btnSubmit = New Button()
        inputLNAME = New TextBox()
        inputFNAME = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        GroupBox2 = New GroupBox()
        btnUpdate = New Button()
        updateLNAME = New TextBox()
        updateFNAME = New TextBox()
        Label2 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        updateID = New Label()
        GroupBox3 = New GroupBox()
        btnDelete = New Button()
        deleteLNAME = New Label()
        Label5 = New Label()
        Label11 = New Label()
        deleteID = New Label()
        deleteFNAME = New Label()
        Label9 = New Label()
        Retrieve = New GroupBox()
        dgvNames = New DataGridView()
        MySqlCommand1 = New MySql.Data.MySqlClient.MySqlCommand()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        Searchbox = New TextBox()
        SearchBtn = New Button()
        RefreshBtn = New Button()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        Retrieve.SuspendLayout()
        CType(dgvNames, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnTest
        ' 
        btnTest.Location = New Point(12, 22)
        btnTest.Name = "btnTest"
        btnTest.Size = New Size(94, 29)
        btnTest.TabIndex = 0
        btnTest.Text = "Test"
        btnTest.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(123, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(49, 20)
        Label1.TabIndex = 1
        Label1.Text = "Status"
        ' 
        ' lblTest
        ' 
        lblTest.AutoSize = True
        lblTest.Location = New Point(197, 31)
        lblTest.Name = "lblTest"
        lblTest.Size = New Size(21, 20)
        lblTest.TabIndex = 2
        lblTest.Text = "--"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnSubmit)
        GroupBox1.Controls.Add(inputLNAME)
        GroupBox1.Controls.Add(inputFNAME)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(12, 110)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(250, 187)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "CREATE"
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(92, 138)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(94, 29)
        btnSubmit.TabIndex = 8
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' inputLNAME
        ' 
        inputLNAME.Location = New Point(92, 78)
        inputLNAME.Name = "inputLNAME"
        inputLNAME.Size = New Size(125, 27)
        inputLNAME.TabIndex = 7
        ' 
        ' inputFNAME
        ' 
        inputFNAME.Location = New Point(92, 26)
        inputFNAME.Name = "inputFNAME"
        inputFNAME.Size = New Size(125, 27)
        inputFNAME.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(6, 78)
        Label4.Name = "Label4"
        Label4.Size = New Size(79, 20)
        Label4.TabIndex = 6
        Label4.Text = "Last Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 37)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 20)
        Label3.TabIndex = 5
        Label3.Text = "First Name"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(btnUpdate)
        GroupBox2.Controls.Add(updateLNAME)
        GroupBox2.Controls.Add(updateFNAME)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(updateID)
        GroupBox2.Location = New Point(12, 346)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(250, 333)
        GroupBox2.TabIndex = 4
        GroupBox2.TabStop = False
        GroupBox2.Text = "UPDATE"
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(92, 216)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 29)
        btnUpdate.TabIndex = 11
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' updateLNAME
        ' 
        updateLNAME.Location = New Point(92, 160)
        updateLNAME.Name = "updateLNAME"
        updateLNAME.Size = New Size(125, 27)
        updateLNAME.TabIndex = 10
        ' 
        ' updateFNAME
        ' 
        updateFNAME.Location = New Point(92, 102)
        updateFNAME.Name = "updateFNAME"
        updateFNAME.Size = New Size(125, 27)
        updateFNAME.TabIndex = 9
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 41)
        Label2.Name = "Label2"
        Label2.Size = New Size(27, 20)
        Label2.TabIndex = 5
        Label2.Text = "ID:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(6, 167)
        Label7.Name = "Label7"
        Label7.Size = New Size(79, 20)
        Label7.TabIndex = 8
        Label7.Text = "Last Name"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 109)
        Label6.Name = "Label6"
        Label6.Size = New Size(80, 20)
        Label6.TabIndex = 7
        Label6.Text = "First Name"
        ' 
        ' updateID
        ' 
        updateID.AutoSize = True
        updateID.Location = New Point(81, 41)
        updateID.Name = "updateID"
        updateID.Size = New Size(21, 20)
        updateID.TabIndex = 6
        updateID.Text = "--"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(btnDelete)
        GroupBox3.Controls.Add(deleteLNAME)
        GroupBox3.Controls.Add(Label5)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(deleteID)
        GroupBox3.Controls.Add(deleteFNAME)
        GroupBox3.Controls.Add(Label9)
        GroupBox3.Location = New Point(12, 712)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(250, 266)
        GroupBox3.TabIndex = 4
        GroupBox3.TabStop = False
        GroupBox3.Text = "DELETE"
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(92, 211)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(94, 29)
        btnDelete.TabIndex = 11
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' deleteLNAME
        ' 
        deleteLNAME.AutoSize = True
        deleteLNAME.Location = New Point(92, 158)
        deleteLNAME.Name = "deleteLNAME"
        deleteLNAME.Size = New Size(21, 20)
        deleteLNAME.TabIndex = 10
        deleteLNAME.Text = "--"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(6, 46)
        Label5.Name = "Label5"
        Label5.Size = New Size(27, 20)
        Label5.TabIndex = 5
        Label5.Text = "ID:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(6, 158)
        Label11.Name = "Label11"
        Label11.Size = New Size(79, 20)
        Label11.TabIndex = 9
        Label11.Text = "Last Name"
        ' 
        ' deleteID
        ' 
        deleteID.AutoSize = True
        deleteID.Location = New Point(92, 46)
        deleteID.Name = "deleteID"
        deleteID.Size = New Size(21, 20)
        deleteID.TabIndex = 6
        deleteID.Text = "--"
        ' 
        ' deleteFNAME
        ' 
        deleteFNAME.AutoSize = True
        deleteFNAME.Location = New Point(92, 104)
        deleteFNAME.Name = "deleteFNAME"
        deleteFNAME.Size = New Size(21, 20)
        deleteFNAME.TabIndex = 8
        deleteFNAME.Text = "--"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(6, 104)
        Label9.Name = "Label9"
        Label9.Size = New Size(80, 20)
        Label9.TabIndex = 7
        Label9.Text = "First Name"
        ' 
        ' Retrieve
        ' 
        Retrieve.Controls.Add(dgvNames)
        Retrieve.Location = New Point(318, 110)
        Retrieve.Name = "Retrieve"
        Retrieve.Size = New Size(716, 868)
        Retrieve.TabIndex = 5
        Retrieve.TabStop = False
        Retrieve.Text = "RETRIEVE"
        ' 
        ' dgvNames
        ' 
        dgvNames.AllowUserToAddRows = False
        dgvNames.AllowUserToDeleteRows = False
        dgvNames.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvNames.Location = New Point(6, 26)
        dgvNames.Name = "dgvNames"
        dgvNames.ReadOnly = True
        dgvNames.RowHeadersWidth = 51
        dgvNames.Size = New Size(687, 826)
        dgvNames.TabIndex = 0
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CacheAge = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.EnableCaching = False
        MySqlCommand1.Transaction = Nothing
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(20, 20)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' Searchbox
        ' 
        Searchbox.Location = New Point(764, 57)
        Searchbox.Multiline = True
        Searchbox.Name = "Searchbox"
        Searchbox.Size = New Size(270, 40)
        Searchbox.TabIndex = 7
        ' 
        ' SearchBtn
        ' 
        SearchBtn.Location = New Point(652, 57)
        SearchBtn.Name = "SearchBtn"
        SearchBtn.Size = New Size(94, 40)
        SearchBtn.TabIndex = 8
        SearchBtn.Text = "Search"
        SearchBtn.UseVisualStyleBackColor = True
        ' 
        ' RefreshBtn
        ' 
        RefreshBtn.Location = New Point(323, 68)
        RefreshBtn.Name = "RefreshBtn"
        RefreshBtn.Size = New Size(68, 29)
        RefreshBtn.TabIndex = 9
        RefreshBtn.Text = "Refresh"
        RefreshBtn.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1129, 1055)
        Controls.Add(RefreshBtn)
        Controls.Add(SearchBtn)
        Controls.Add(Searchbox)
        Controls.Add(Retrieve)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(lblTest)
        Controls.Add(Label1)
        Controls.Add(btnTest)
        Name = "Form1"
        Text = "SimpleCRUD"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        Retrieve.ResumeLayout(False)
        CType(dgvNames, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnTest As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTest As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents inputLNAME As TextBox
    Friend WithEvents inputFNAME As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents updateID As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents updateFNAME As TextBox
    Friend WithEvents updateLNAME As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents deleteID As Label
    Friend WithEvents deleteFNAME As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents deleteLNAME As Label
    Friend WithEvents Retrieve As GroupBox
    Friend WithEvents dgvNames As DataGridView
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents Searchbox As TextBox
    Friend WithEvents SearchBtn As Button
    Friend WithEvents RefreshBtn As Button

End Class
