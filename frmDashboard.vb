Public Class frmDashboard
    ' Temporary until the billing form is created
    Private Sub btnHostel_Click(sender As Object, e As EventArgs) Handles btnHostel.Click
        frmHostelBilling.Show()
    End Sub

    ' Temporary until the loan form is created
    Private Sub btnLoan_Click(Sender As Object, e As EventArgs) Handles btnLoan.Click
        frmStaffLoan.Show()
    End Sub

    'Return to the Login form
    Private Sub btnLogout_Click(Sender As Object, e As EventArgs) Handles btnLogout.Click
        frmLogin.txtUsername.Clear()
        frmLogin.txtPassword.Clear()
        frmLogin.Show()
        Me.Hide()
    End Sub

    ' Closing this window ends the program
    Private Sub frmDashboard_FormClosed(Sender As Object, e As EventArgs) Handles Me.FormClosed
        Application.Exit()




    End Sub
End Class