Public Class Selectionform

    Private Sub Selectionform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reportsbtn.Enabled = False
        Try
            If xpriv = "User" Then
                If xpost = "Stockman" Then
                    UserBtn.Enabled = False
                    stocksBtn.Enabled = True
                    cashierbtn.Enabled = False
                Else
                    UserBtn.Enabled = False
                    stocksBtn.Enabled = False
                    cashierbtn.Enabled = True
                End If

            End If

            If xpriv = "Admin" Then
                UserBtn.Enabled = True
                stocksBtn.Enabled = True
                cashierbtn.Enabled = True
                reportsbtn.Enabled = True
            End If
        Catch ex As Exception
            MsgBox("hshs")
        End Try
    End Sub

    Private Sub UserBtn_Click(sender As Object, e As EventArgs) Handles UserBtn.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub stocksBtn_Click(sender As Object, e As EventArgs) Handles stocksBtn.Click
        Stock_form.Show()
        Me.Close()
    End Sub

    Private Sub cashierbtn_Click(sender As Object, e As EventArgs) Handles cashierbtn.Click
        cashier_form.Show()
        Me.Close()
    End Sub

    Private Sub reportsbtn_Click(sender As Object, e As EventArgs) Handles reportsbtn.Click
        Report_form.Show()
        Me.Close()
    End Sub

    Private Sub lblback_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblback.LinkClicked
        log_in_form.Show()
        log_in_form.txtuserid.Text = ""
        log_in_form.txtpassword.Text = ""
        log_in_form.txtuserid.Focus()
        xname = ""
        Me.Close()

    End Sub
End Class