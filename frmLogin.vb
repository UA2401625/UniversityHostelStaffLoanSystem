Public Class frmLogin
    '  Checks the username and password
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "hosteladmin" AndAlso txtPassword.Text = "campus300" Then
            ' Open the Dashboard and hide the Login form
            frmDashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid Login Credentials")
        End If
    End Sub

    ' Closes the program
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub



End Class
