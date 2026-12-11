Public Class Activitylog
    Private Sub Recovery_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        opendb_activity()
        sqlquery_activity()
        dgact.DataSource = dbds3.Tables("tblactivity")
        dgact.Refresh()
    End Sub


    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        log_in_form.Show()
        Me.Close()
    End Sub
End Class