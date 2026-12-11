
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO
Public Class Crystalrpt_Form

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Select Case (xbtn)
            Case "User"
                Form1.Show()
                Me.Close()
            Case "stocks"
                Stock_form.Show()
                Me.Close()
            Case "Cashier"
                cashier_form.Show()
                Me.Close()
            Case "report"
                Report_form.Show()
                Me.Close()
        End Select
        xbtn = ""
    End Sub

    Private Sub Crystalrpt_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub




End Class