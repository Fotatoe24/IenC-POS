Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO
Public Class Report_form
    Private Sub Report_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadReportuser()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadReportstocks()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LoadReporttrans()
    End Sub

    Private Sub LoadReportuser()
        Try
            ' Initialize the Crystal Report document

            crystal.Load(Application.StartupPath & "\CrptUser.rpt")

            ' Dynamic database connection (for example: Access database)
            Dim connectionInfo As New ConnectionInfo()
            connectionInfo.DatabaseName = ""
            connectionInfo.ServerName = Application.StartupPath & "\database\Database1.mdb"
            connectionInfo.UserID = "" ' Leave empty for Access
            connectionInfo.Password = "" ' Leave empty for Access

            ' Apply the connection settings to all tables in the report
            For Each table As Table In crystal.Database.Tables
                Dim tableLogOnInfo As TableLogOnInfo = table.LogOnInfo
                tableLogOnInfo.ConnectionInfo = connectionInfo
                table.ApplyLogOnInfo(tableLogOnInfo)
            Next

            ' Set the report source to the CrystalReportViewer

            crptview.ReportSource = crystal
            crptview.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadReportstocks()
        Try
            ' Initialize the Crystal Report document

            crystal.Load(Application.StartupPath & "\Crptstocks.rpt")

            ' Dynamic database connection (for example: Access database)
            Dim connectionInfo As New ConnectionInfo()
            connectionInfo.DatabaseName = ""
            connectionInfo.ServerName = Application.StartupPath & "\database\Database1.mdb"
            connectionInfo.UserID = "" ' Leave empty for Access
            connectionInfo.Password = "" ' Leave empty for Access

            ' Apply the connection settings to all tables in the report
            For Each table As Table In crystal.Database.Tables
                Dim tableLogOnInfo As TableLogOnInfo = table.LogOnInfo
                tableLogOnInfo.ConnectionInfo = connectionInfo
                table.ApplyLogOnInfo(tableLogOnInfo)
            Next

            ' Set the report source to the CrystalReportViewer

            crptview.ReportSource = crystal
            crptview.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub LoadReporttrans()
        Try
            ' Initialize the Crystal Report document

            crystal.Load(Application.StartupPath & "\CrptTransaction.rpt")

            ' Dynamic database connection (for example: Access database)
            Dim connectionInfo As New ConnectionInfo()
            connectionInfo.DatabaseName = ""
            connectionInfo.ServerName = Application.StartupPath & "\database\Database1.mdb"
            connectionInfo.UserID = "" ' Leave empty for Access
            connectionInfo.Password = "" ' Leave empty for Access

            ' Apply the connection settings to all tables in the report
            For Each table As Table In crystal.Database.Tables
                Dim tableLogOnInfo As TableLogOnInfo = table.LogOnInfo
                tableLogOnInfo.ConnectionInfo = connectionInfo
                table.ApplyLogOnInfo(tableLogOnInfo)
            Next

            ' Set the report source to the CrystalReportViewer

            crptview.ReportSource = crystal
            crptview.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If MsgBox("This action will close the current window? Would you like to proceed?", MsgBoxStyle.YesNo, "closing...") = MsgBoxResult.Yes Then
            Me.Hide()
            Selectionform.Show()
        End If
    End Sub
End Class

