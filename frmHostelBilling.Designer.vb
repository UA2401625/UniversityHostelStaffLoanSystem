<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHostelBilling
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
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        cboRoom = New ComboBox()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        TextBox5 = New TextBox()
        TextBox6 = New TextBox()
        lblCategory = New Label()
        TextBox7 = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label1.ForeColor = Color.Navy
        Label1.Location = New Point(23, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(130, 25)
        Label1.TabIndex = 0
        Label1.Text = "Hostel Billing"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(23, 90)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 15)
        Label2.TabIndex = 1
        Label2.Text = "Student Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(23, 145)
        Label3.Name = "Label3"
        Label3.Size = New Size(90, 15)
        Label3.TabIndex = 2
        Label3.Text = "Room Category"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(23, 194)
        Label4.Name = "Label4"
        Label4.Size = New Size(79, 15)
        Label4.TabIndex = 3
        Label4.Text = "Weeks Stayed"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(23, 252)
        Label5.Name = "Label5"
        Label5.Size = New Size(52, 15)
        Label5.TabIndex = 4
        Label5.Text = "Facilities"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(140, 87)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(302, 23)
        TextBox1.TabIndex = 5
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(140, 186)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(82, 23)
        TextBox2.TabIndex = 6
        ' 
        ' cboRoom
        ' 
        cboRoom.FormattingEnabled = True
        cboRoom.Location = New Point(140, 142)
        cboRoom.Name = "cboRoom"
        cboRoom.Size = New Size(302, 23)
        cboRoom.TabIndex = 7
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(111, 253)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(89, 19)
        CheckBox1.TabIndex = 8
        CheckBox1.Text = "Laundry(60)"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(111, 278)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(87, 19)
        CheckBox2.TabIndex = 9
        CheckBox2.Text = "Internet(40)"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(111, 303)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(93, 19)
        CheckBox3.TabIndex = 10
        CheckBox3.Text = "Cleaning(50)"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.SeaGreen
        Button1.ForeColor = Color.White
        Button1.Location = New Point(23, 340)
        Button1.Name = "Button1"
        Button1.Size = New Size(117, 35)
        Button1.TabIndex = 11
        Button1.Text = "Calculate"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.DarkOrange
        Button2.Location = New Point(160, 340)
        Button2.Name = "Button2"
        Button2.Size = New Size(116, 35)
        Button2.TabIndex = 12
        Button2.Text = "Clear"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.RoyalBlue
        Button3.ForeColor = Color.White
        Button3.Location = New Point(319, 340)
        Button3.Name = "Button3"
        Button3.Size = New Size(123, 35)
        Button3.TabIndex = 13
        Button3.Text = "Back"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(23, 396)
        Label6.Name = "Label6"
        Label6.Size = New Size(86, 15)
        Label6.TabIndex = 14
        Label6.Text = "Accomodation"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(23, 434)
        Label7.Name = "Label7"
        Label7.Size = New Size(52, 15)
        Label7.TabIndex = 15
        Label7.Text = "Facilities"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(23, 471)
        Label8.Name = "Label8"
        Label8.Size = New Size(51, 15)
        Label8.TabIndex = 16
        Label8.Text = "Subtotal"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(23, 508)
        Label9.Name = "Label9"
        Label9.Size = New Size(57, 15)
        Label9.TabIndex = 17
        Label9.Text = "VAT(12%)"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(23, 550)
        Label10.Name = "Label10"
        Label10.Size = New Size(51, 15)
        Label10.TabIndex = 18
        Label10.Text = "Final Bill"
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(160, 393)
        TextBox3.Name = "TextBox3"
        TextBox3.ReadOnly = True
        TextBox3.Size = New Size(282, 23)
        TextBox3.TabIndex = 19
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(160, 434)
        TextBox4.Name = "TextBox4"
        TextBox4.ReadOnly = True
        TextBox4.Size = New Size(282, 23)
        TextBox4.TabIndex = 20
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(160, 471)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(282, 23)
        TextBox5.TabIndex = 21
        ' 
        ' TextBox6
        ' 
        TextBox6.Location = New Point(160, 508)
        TextBox6.Name = "TextBox6"
        TextBox6.ReadOnly = True
        TextBox6.Size = New Size(282, 23)
        TextBox6.TabIndex = 22
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.BackColor = Color.Red
        lblCategory.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblCategory.Location = New Point(51, 587)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(50, 15)
        lblCategory.TabIndex = 23
        lblCategory.Text = "Label11"
        ' 
        ' TextBox7
        ' 
        TextBox7.Location = New Point(160, 550)
        TextBox7.Name = "TextBox7"
        TextBox7.ReadOnly = True
        TextBox7.Size = New Size(282, 23)
        TextBox7.TabIndex = 24
        ' 
        ' frmHostelBilling
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        ClientSize = New Size(464, 611)
        Controls.Add(TextBox7)
        Controls.Add(lblCategory)
        Controls.Add(TextBox6)
        Controls.Add(TextBox5)
        Controls.Add(TextBox4)
        Controls.Add(TextBox3)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(cboRoom)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmHostelBilling"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hostel Billing"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents cboRoom As ComboBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents lblCategory As Label
    Friend WithEvents TextBox7 As TextBox
End Class
