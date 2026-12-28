Public Class frmStaffLoan
    ' TextBox1 = name, TextBox2 = salary, TextBox3 =years, TextBox4 = loan
    ' TextBox5 = monthly repayment, TextBox6 = total repayment
    Private Sub frmStaffLoan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox5.ReadOnly = True
        TextBox6.ReadOnly = True
        Button2.Enabled = False
        Label6.Text = ""
    End Sub

    ' Check Eligibility
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim salary, years, loan As Decimal
        If TextBox1.Text.Trim() = "" OrElse Not Decimal.TryParse(TextBox2.Text, salary) OrElse
                Not Decimal.TryParse(TextBox3.Text, years) OrElse
                Not Decimal.TryParse(TextBox4.Text, loan) OrElse loan <= 0 Then
            MessageBox.Show("Please fill all fields with valid values")
            Return
        End If

        ' Salary at least 3000 and service at least 4 years
        If salary >= 3000 AndAlso years >= 4 Then
            Label6.Text = "Loan Application Approved"
            Button2.Enabled = True
        Else
            Label6.Text = "Loan Application Rejected"
            Button2.Enabled = False
        End If
    End Sub

    ' Loan Repayment: 13% a year for 36 months
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim p As Double = CDbl(TextBox4.Text)
        Dim r As Double = 0.13 / 12
        Dim factor As Double = Math.Pow(1 + r, 36)
        Dim monthly As Double = p * r * factor / (factor - 1)
        TextBox5.Text = monthly.ToString("N2")
        TextBox6.Text = (monthly * 36).ToString("N2")
    End Sub

    ' Back
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    ' Clear old results when the figures change
    Private Sub InputChanged(sender As Object, e As EventArgs)
        Button2.Enabled = False
        Label6.Text = ""
        TextBox5.Clear()
        TextBox6.Clear()













    End Sub
End Class