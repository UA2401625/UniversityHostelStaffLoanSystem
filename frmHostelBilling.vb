Public Class frmHostelBilling
    'Load room categories
    Private Sub frmHostelBilling_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboRoom.Items.Clear()
        cboRoom.Items.Add("Shared Room (120/week)")
        cboRoom.Items.Add("Single Room (250/week)")
        cboRoom.Items.Add("Premium Room (400/week)")
    End Sub

    ' Calculate hostel bill
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim weeks As Integer

        If TextBox1.Text.Trim() = "" OrElse cboRoom.SelectedIndex = -1 OrElse
                Not Integer.TryParse(TextBox2.Text, weeks) OrElse weeks <= 0 Then
            MessageBox.Show("Enter the name, room and a valid number of weeks.")
            Return

        End If

        'Room rates
        Dim rate As Decimal

        Select Case cboRoom.SelectedIndex
            Case 0
                rate = 120
            Case 1
                rate = 250
            Case 2
                rate = 400
        End Select

        ' Facility charges
        Dim facilities As Decimal = 0

        If CheckBox1.Checked Then facilities += 60
        If CheckBox2.Checked Then facilities += 40
        If CheckBox3.Checked Then facilities += 50

        ' Calculate charges
        Dim accomodation As Decimal = rate * weeks
        Dim subtotal As Decimal = accomodation + facilities
        Dim vat As Decimal = subtotal * 0.12D
        Dim finalBill As Decimal = subtotal + vat

        ' Display results
        TextBox3.Text = "GHC" & accomodation.ToString("N2")
        TextBox4.Text = "GHC" & facilities.ToString("N2")
        TextBox5.Text = "GHC" & subtotal.ToString("N2")
        TextBox6.Text = "GHC" & vat.ToString("N2")
        TextBox7.Text = "GHC" & finalBill.ToString("N2")

        ' check premium category
        If finalBill > 3000 Then
            lblCategory.Text = "Premium Hostel Accomodation Category"
        Else
            lblCategory.Text = ""
        End If

    End Sub

    'Clear all fields
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        TextBox1.Clear()
        TextBox2.Clear()
        cboRoom.SelectedIndex = -1

        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False

        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()

        lblCategory.Text = ""

    End Sub

    'Return to dashboard
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Me.Close()

    End Sub

    ' Show dashboard when form closes
    Private Sub frmHostelBilling_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        frmDashboard.Show()




    End Sub

End Class