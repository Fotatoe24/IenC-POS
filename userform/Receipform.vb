
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO
Public Class Receipform
    Private Sub Receipform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReport()
    End Sub
    Private Sub LoadReport()
        Try
            ' Initialize the Crystal Report document

            crystal.Load(Application.StartupPath & "\CrptReceipt.rpt")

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

            Crystalrpt_Form.crptView.ReportSource = crystal
            Crystalrpt_Form.crptView.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
End Class