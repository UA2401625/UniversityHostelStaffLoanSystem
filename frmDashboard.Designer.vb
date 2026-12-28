<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        lblTitle = New Label()
        btnHostel = New Button()
        btnLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitle.ForeColor = Color.Navy
        lblTitle.Location = New Point(125, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(114, 25)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Main Menu"
        ' 
        ' btnHostel
        ' 
        btnHostel.BackColor = Color.RoyalBlue
        btnHostel.ForeColor = Color.White
        btnHostel.Location = New Point(125, 59)
        btnHostel.Name = "btnHostel"
        btnHostel.Size = New Size(117, 40)
        btnHostel.TabIndex = 1
        btnHostel.Text = "Hostel Billing"
        btnHostel.UseVisualStyleBackColor = False
        ' 
        ' btnLoan
        ' 
        btnLoan.BackColor = Color.SeaGreen
        btnLoan.ForeColor = Color.White
        btnLoan.Location = New Point(105, 135)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(174, 46)
        btnLoan.TabIndex = 2
        btnLoan.Text = "Staff Loan Management"
        btnLoan.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Firebrick
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(153, 214)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(86, 34)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        ClientSize = New Size(434, 311)
        Controls.Add(btnLogout)
        Controls.Add(btnLoan)
        Controls.Add(btnHostel)
        Controls.Add(lblTitle)
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnHostel As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents btnLogout As Button
End Class
