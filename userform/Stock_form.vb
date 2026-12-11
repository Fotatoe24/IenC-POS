
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO

Public Class Stock_form
    Private Sub Stock_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        opendb_stocks()
        sqlquery_stocks()
        lock()


        dgstock.DataSource = dbds2.Tables("tblstock")
        svcmd.Enabled = False
        cnlcmd.Enabled = False
        browsepic.Visible = False

    End Sub

    Sub txtclear()

        txtbrcd.Text = ""
        txtiname.Text = ""
        txtdes.Text = ""
        txtquan.Text = ""
        txtcrit.Text = ""
        txtbuyp.Text = ""
        txtsellp.Text = ""

    End Sub

    Sub lock()

        txtbrcd.ReadOnly = True
        txtiname.ReadOnly = True
        txtdes.ReadOnly = True
        txtquan.ReadOnly = True
        txtcrit.ReadOnly = True
        txtbuyp.ReadOnly = True
        txtsellp.ReadOnly = True

    End Sub
    Sub unlock()

        txtbrcd.ReadOnly = False
        txtiname.ReadOnly = False
        txtdes.ReadOnly = False
        txtquan.ReadOnly = False
        txtcrit.ReadOnly = False
        txtbuyp.ReadOnly = False
        txtsellp.ReadOnly = False

    End Sub

    Sub display()
        Try
            txtbrcd.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Stock ID")
            txtiname.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Item Name")
            txtdes.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Description")
            txtquan.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Quantity")
            txtcrit.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Critical level")
            txtbuyp.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Buying price")
            txtsellp.Text = dbds2.Tables("tblstock").Rows(recpointer2).Item("Selling price")

        Catch ex As Exception

        End Try
    End Sub

    Private Sub totopcmd_Click(sender As Object, e As EventArgs) Handles totopcmd.Click
        dgstock.Rows(recpointer2).Selected = False
        recpointer2 = 0
        dgstock.Rows(recpointer2).Selected = True
        display()

        Try
            Picbox2.ImageLocation = ""
            Picbox2.Refresh()

            Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\stockpic\", txtbrcd.Text.Trim & ".*")

            If imageFiles.Length > 0 Then
                Picbox2.ImageLocation = imageFiles(0) ' Load the first matching image
                Picbox2.Load()

            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub nextcmd_Click(sender As Object, e As EventArgs) Handles nextcmd.Click
        If recpointer2 < trec2 Then
            dgstock.Rows(recpointer2).Selected = False
            recpointer2 = recpointer2 + 1
            dgstock.Rows(recpointer2).Selected = True
            display()

            Try
                Picbox2.ImageLocation = ""
                Picbox2.Refresh()
                Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\stockpic\", txtbrcd.Text.Trim & ".*")

                If imageFiles.Length > 0 Then
                    Picbox2.ImageLocation = imageFiles(0) ' Load the first matching image
                    Picbox2.Load()


                End If

            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub prevcmd_Click(sender As Object, e As EventArgs) Handles prevcmd.Click
        If recpointer2 > 0 Then
            dgstock.Rows(recpointer2).Selected = False
            recpointer2 = recpointer2 - 1
            dgstock.Rows(recpointer2).Selected = True
            display()

            Try
                Picbox2.ImageLocation = ""
                Picbox2.Refresh()
                Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\stockpic\", txtbrcd.Text.Trim & ".*")

                If imageFiles.Length > 0 Then
                    Picbox2.ImageLocation = imageFiles(0) ' Load the first matching image
                    Picbox2.Load()


                End If

            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub tobttmcmd_Click(sender As Object, e As EventArgs) Handles tobttmcmd.Click
        dgstock.Rows(recpointer2).Selected = False
        recpointer2 = trec2
        dgstock.Rows(recpointer2).Selected = True
        display()
        Try
            Picbox2.ImageLocation = ""
            Picbox2.Refresh()
            Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\stockpic\", txtbrcd.Text.Trim & ".*")

            If imageFiles.Length > 0 Then
                Picbox2.ImageLocation = imageFiles(0) ' Load the first matching image
                Picbox2.Load()


            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub newitemcmd_Click(sender As Object, e As EventArgs) Handles nwitemcmd.Click
        'okay na
        sw2 = True
        dgstock.Enabled = False
        Picbox2.Visible = True
        db2.Close()
        browsepic.Visible = True
        svcmd.Enabled = True
        cnlcmd.Enabled = True
        txtclear()
        unlock()
        txtbrcd.Focus()



    End Sub

    Private Sub savecmd_Click(sender As Object, e As EventArgs) Handles svcmd.Click
        'okay na
        If sw2 = True Then
            If MsgBox("The data are now being stored..", MsgBoxStyle.DefaultButton1 + vbYesNo, "saving...") = MsgBoxResult.Yes Then
                db2.Open()
                dbcmd2 = New OleDb.OleDbCommand("INSERT INTO tblstock([Stock ID],[Item Name],[Description],[Quantity],[Buying price],[Selling price],[Critical level]) VALUES ('" & txtbrcd.Text.Trim & "','" & txtiname.Text.Trim & "','" & txtdes.Text.Trim & "','" & txtquan.Text.Trim & "','" & txtbuyp.Text.Trim & "','" & txtsellp.Text.Trim & "','" & txtcrit.Text.Trim & "')", db2)
                dbcmd2.ExecuteNonQuery()
                sqlquery_stocks()
                lock()


                Picbox2.Visible = True
                dgstock.DataSource = dbds2.Tables("tblstock")

            End If
        End If
        'okay
        If sw2 = False Then
            If MsgBox("Do you want to save the changes you made?", MsgBoxStyle.DefaultButton1 + vbYesNo, "updating...") = MsgBoxResult.Yes Then
                db2.Open()
                dbcmd2 = New OleDb.OleDbCommand("UPDATE tblstock SET [Description]= '" & txtdes.Text.Trim & "', [Quantity] = '" & txtquan.Text.Trim & "', [Critical level] = '" & txtcrit.Text.Trim & "', [Buying price] = '" & txtbuyp.Text.Trim & "',[Selling price] = '" & txtsellp.Text.Trim & "'  WHERE [Stock ID] Like '" & txtbrcd.Text.Trim & "'", db2)
                dbcmd2.ExecuteNonQuery()
                sqlquery_stocks()
                lock()
                dgstock.Enabled = True
                Picbox2.Visible = True
                dgstock.DataSource = dbds2.Tables("tblstock")
            Else


            End If
        End If

    End Sub

    Private Sub editcmd_Click(sender As Object, e As EventArgs) Handles edtcmd.Click
        'okay na
        sw2 = False
        txtbrcd.ReadOnly = True
        txtiname.ReadOnly = True
        dgstock.Enabled = False
        Picbox2.Visible = True
        browsepic.Visible = True
        unlock()
        txtbrcd.ReadOnly = True
        txtiname.ReadOnly = True
        svcmd.Enabled = True
        cnlcmd.Enabled = True

    End Sub

    Private Sub search_Click(sender As Object, e As EventArgs) Handles searchcmd.Click
        'okay na
        Dim x As String
        x = InputBox("Enter Stock Name to Search :    ")

        If x.Length < 1 Then
        Else
            Try
                tblstock = New OleDb.OleDbDataAdapter("SELECT * FROM tblstock WHERE [Item Name] Like '%" & x.Trim & "%'", db2)
                dbds2 = New DataSet
                tblstock.Fill(dbds2, "tblstock")
                If dbds2.Tables("tblstock").Rows.Count > 0 Then
                    recpointer2 = 0
                    trec2 = CInt(dbds2.Tables("tblstock").Rows.Count) - 1
                    dgstock.DataSource = dbds2.Tables("tblstock")
                    cnlcmd.Enabled = True

                Else
                    MsgBox("there is no existing data.",)
                End If
            Catch ex As Exception
                MsgBox("An error occured.")
            Finally
                db.Close()
            End Try
        End If
    End Sub

    Private Sub delcmd_Click(sender As Object, e As EventArgs) Handles delcmd.Click
        'okay na
        If MsgBox("If you'll continue the record will permanently deleted!!", MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "delete") = MsgBoxResult.Yes Then
            db2.Open()
            dbcmd2 = New OleDb.OleDbCommand("DELETE FROM tblstock WHERE [Item Name] like '" & txtiname.Text.Trim & "'", db2)
            dbcmd2.ExecuteNonQuery()
            sqlquery_stocks()
            dgstock.DataSource = dbds2.Tables("tblstock")
        End If
    End Sub

    Private Sub cancelcmd_Click(sender As Object, e As EventArgs) Handles cnlcmd.Click
        'okay na 
        dgstock.Enabled = True
        lock()
        Picbox2.Visible = True
        browsepic.Visible = False
        svcmd.Enabled = False
        cnlcmd.Enabled = False
        txtclear()
        sqlquery_stocks()
        dgstock.DataSource = dbds2.Tables("tblstock")

    End Sub

    Private Sub browsecmd_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles browsepic.LinkClicked
        If txtbrcd.Text.Trim.Length > 0 Then
            ofd.FileName = ""
            ' Allow multiple image types in the OpenFileDialog
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff|All Files|*.*"

            If ofd.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                Try
                    ' Get the original extension of the selected file
                    Dim fileExtension As String = System.IO.Path.GetExtension(ofd.FileName)

                    ' Define the destination path with the correct extension
                    Dim destinationPath As String = Application.StartupPath & "\stockpic\" & Trim(txtbrcd.Text) & fileExtension

                    ' Copy the selected file to the destination folder
                    My.Computer.FileSystem.CopyFile(ofd.FileName, destinationPath, True)

                    ' Set the picture box to load the copied image
                    Picbox2.ImageLocation = destinationPath
                    Picbox2.Load()

                Catch err As Exception
                    MsgBox("Error at browsepic: " & err.ToString)
                End Try
            End If
        Else
            MsgBox("Please type the Stock ID before browsing for images...", MsgBoxStyle.Information, "Reminder")
        End If
    End Sub




    Private Sub extcmd_Click(sender As Object, e As EventArgs) Handles extcmd.Click
        'okay na
        If MsgBox("This action will close the current window? Would you like to proceed?", MsgBoxStyle.YesNo, "closing...") = MsgBoxResult.Yes Then

            Me.Hide()
            Selectionform.Show()

        Else
            'cmdclose.Focus()
        End If
    End Sub

    Private Sub dgstock_RowEnter(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgstock.RowEnter
        'okay na
        recpointer2 = e.RowIndex
        display()
        Try
            Picbox2.ImageLocation = ""
            Picbox2.Refresh()

            Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\stockpic\", txtbrcd.Text.Trim & ".*")

            If imageFiles.Length > 0 Then
                Picbox2.ImageLocation = imageFiles(0) ' Load the first matching image
                Picbox2.Load()


            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub excelprint_Click(sender As Object, e As EventArgs) Handles excelprint.Click
        Dim printer As New print()
        Dim filepath As String = Application.StartupPath & "\reports\stocklist.xlsx"
        Dim connectionString As String = ("PROVIDER=microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
        printer.ImportStockToExcel(filepath, connectionString)
    End Sub

    Private Sub Crystalprint_Click(sender As Object, e As EventArgs) Handles Crystalprint.Click
        Crystalrpt_Form.Show()
        LoadReport()
        xbtn = "stocks"
        Me.Hide()
    End Sub

    Private Sub LoadReport()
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

            Crystalrpt_Form.crptView.ReportSource = crystal
            Crystalrpt_Form.crptView.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
End Class