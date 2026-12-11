
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If emercency = "parenagdebug" Then
            opendb()
            sqlquery()
            dguser.DataSource = dbds.Tables("Table1")
            mnudisable()
            enableaccess()
            display()
            MsgBox("You can now replace the password or add new user", MsgBoxStyle.Information, "Emergency Access!!!")
        Else

            opendb()
            sqlquery()
            dguser.DataSource = dbds.Tables("Table1")
            lock()
            display()
            cbxpriv.Visible = False
            browsecmd.Visible = False

        End If
    End Sub

    Sub txtclear()

        txtuid.Text = ""
        txtuname.Text = ""
        txtpw.Text = ""
        txtpost.Text = ""
        txtpriv.Text = ""
        cbxpriv.Text = ""
        txtrpw.Text = ""

    End Sub
    Sub mnudisable()
        savecmd.Enabled = True
        newusercmd.Enabled = True
        editcmd.Enabled = False
        Printcmd.Enabled = False
        cancelcmd.Enabled = False
        srchcmd.Enabled = False
        delcmd.Enabled = False
        cbxpriv.Visible = False
        browsecmd.Visible = False
    End Sub

    Sub enableaccess()

        txtuid.ReadOnly = True
        txtuname.ReadOnly = True
        txtpw.ReadOnly = False
        txtrpw.ReadOnly = False
        txtpost.ReadOnly = True
        txtpriv.ReadOnly = True

    End Sub
    Sub lock()

        txtuid.ReadOnly = True
        txtuname.ReadOnly = True
        txtpw.ReadOnly = True
        txtpost.ReadOnly = True
        txtpriv.ReadOnly = True
        txtrpw.ReadOnly = True

    End Sub
    Sub unlock()

        txtuid.ReadOnly = False
        txtuname.ReadOnly = False
        txtpw.ReadOnly = False
        txtrpw.ReadOnly = False
        txtpost.ReadOnly = False
        txtpriv.ReadOnly = False

    End Sub
    Sub display()
        Try
            txtuid.Text = dbds.Tables("Table1").Rows(recpointer).Item("userID")
            txtuname.Text = dbds.Tables("Table1").Rows(recpointer).Item("username")
            txtpost.Text = dbds.Tables("Table1").Rows(recpointer).Item("position")
            txtpriv.Text = dbds.Tables("Table1").Rows(recpointer).Item("privilege")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub totopcmd_Click(sender As Object, e As EventArgs) Handles totopcmd.Click
        dguser.Rows(recpointer).Selected = False
        recpointer = 0
        dguser.Rows(recpointer).Selected = True
        display()

        Try
            Picbox.ImageLocation = ""
            Picbox.Refresh()
            Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\images\", txtuid.Text.Trim & ".*")

            If imageFiles.Length > 0 Then
                Picbox.ImageLocation = imageFiles(0) ' Load the first matching image
                Picbox.Load()


            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub nxtcmd_Click(sender As Object, e As EventArgs) Handles nxtcmd.Click
        If recpointer < trec Then
            dguser.Rows(recpointer).Selected = False
            recpointer = recpointer + 1
            dguser.Rows(recpointer).Selected = True
            display()

            Try
                Picbox.ImageLocation = ""
                Picbox.Refresh()
                Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\images\", txtuid.Text.Trim & ".*")

                If imageFiles.Length > 0 Then
                    Picbox.ImageLocation = imageFiles(0) ' Load the first matching image
                    Picbox.Load()


                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub prevcmd_Click(sender As Object, e As EventArgs) Handles prevcmd.Click
        If recpointer > 0 Then
            dguser.Rows(recpointer).Selected = False
            recpointer = recpointer - 1
            dguser.Rows(recpointer).Selected = True
            display()

            Try
                Picbox.ImageLocation = ""
                Picbox.Refresh()
                Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\images\", txtuid.Text.Trim & ".*")

                If imageFiles.Length > 0 Then
                    Picbox.ImageLocation = imageFiles(0) ' Load the first matching image
                    Picbox.Load()


                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub tobttmcmd_Click(sender As Object, e As EventArgs) Handles tobttmcmd.Click
        dguser.Rows(recpointer).Selected = False
        recpointer = trec
        dguser.Rows(recpointer).Selected = True
        display()

        Try
            Picbox.ImageLocation = ""
            Picbox.Refresh()
            Dim imageFiles() As String = IO.Directory.GetFiles(Application.StartupPath & "\images\", txtuid.Text.Trim & ".*")

            If imageFiles.Length > 0 Then
                Picbox.ImageLocation = imageFiles(0) ' Load the first matching image
                Picbox.Load()
            End If

        Catch ex As Exception

        End Try

    End Sub

    Function GenerateUserID() As String
        Dim prefix As String = "LPF-"
        Dim currentCount As Integer = dbds.Tables("Table1").Rows.Count + 1
        Dim newID As String = prefix & currentCount.ToString("D5")
        Return newID
    End Function

    Private Sub newusercmd_Click(sender As Object, e As EventArgs) Handles newusercmd.Click
        sw = True
        dguser.Enabled = False
        Picbox.Visible = True

        db.Close()

        browsecmd.Visible = True
        txtrpw.Visible = True
        lblrpw.Visible = True
        cbxpriv.Visible = True
        cbxpriv.Enabled = True
        txtpriv.Visible = False
        savecmd.Enabled = True
        cancelcmd.Enabled = True
        Picbox.Image = Nothing
        unlock()
        txtuid.Focus()
        txtclear()
        txtuid.Text = GenerateUserID()
        txtuid.ReadOnly = True

    End Sub

    Private Sub savecmd_Click(sender As Object, e As EventArgs) Handles savecmd.Click
        If txtpw.Text.Trim = txtrpw.Text.Trim Then

            If sw = True Then
                If MsgBox("The data(s) are now being stored in the database...", MsgBoxStyle.DefaultButton1 + vbYesNo, "saving...") = MsgBoxResult.Yes Then
                    db.Open()
                    dbcmd = New OleDb.OleDbCommand("INSERT INTO Table1([userID],[username],[password],[position],[privilege]) VALUES ('" & txtuid.Text.Trim & "','" & txtuname.Text.Trim & "','" & txtpw.Text.Trim & "','" & txtpost.Text.Trim & "','" & cbxpriv.Text.Trim & "')", db)
                    dbcmd.ExecuteNonQuery()
                    sqlquery()
                    lock()

                    cbxpriv.Visible = False
                    txtpriv.Visible = True
                    dguser.Enabled = True
                    Picbox.Visible = True
                    dguser.DataSource = dbds.Tables("Table1")

                Else
                    txtuid.Focus()
                End If
            End If

            If sw = False Then
                If MsgBox("Do you want to save the changes you made to its database?", MsgBoxStyle.DefaultButton1 + vbYesNo, "updating...") = MsgBoxResult.Yes Then
                    db.Open()
                    dbcmd = New OleDb.OleDbCommand("UPDATE Table1 SET [password]= '" & txtpw.Text.Trim & "'  WHERE [userID]Like '" & txtuid.Text.Trim & "'", db)
                    dbcmd.ExecuteNonQuery()
                    sqlquery()
                    lock()

                    dguser.Enabled = True
                    Picbox.Visible = True
                    dguser.DataSource = dbds.Tables("Table1")
                Else


                End If
            End If
        Else
            MsgBox("Kindly re-type the password properly!!", , "reminder!!!")
            txtpw.Focus()
            txtpw.Clear()
            txtrpw.Clear()

        End If

    End Sub

    Private Sub editcmd_Click(sender As Object, e As EventArgs) Handles editcmd.Click
        sw = False
        txtpw.ReadOnly = False
        txtrpw.ReadOnly = False
        txtpw.Clear()
        txtrpw.Clear()
        savecmd.Enabled = True
        cancelcmd.Enabled = True
        dguser.Enabled = False
        cbxpriv.Visible = True
        cbxpriv.Enabled = True
        Picbox.Visible = True
        browsecmd.Visible = True
        txtpw.Focus()
        Picbox.Refresh()

    End Sub

    Private Sub srchcmd_Click(sender As Object, e As EventArgs) Handles srchcmd.Click

        Dim x As String
        x = InputBox("Enter User ID to Search : ")

        If x.Length < 1 Then
        Else
            Try
                Table1 = New OleDb.OleDbDataAdapter("SELECT * FROM Table1 WHERE [userID] like '%" & x.Trim & "%'", db)
                dbds = New DataSet
                Table1.Fill(dbds, "Table1")
                If dbds.Tables("Table1").Rows.Count > 0 Then
                    recpointer = 0
                    trec = CInt(dbds.Tables("Table1").Rows.Count) - 1
                    dguser.DataSource = dbds.Tables("Table1")
                    cancelcmd.Enabled = True
                    dguser.Columns("Password").Visible = False
                Else
                    MsgBox("there is no exixting data.",, "Unavailable")
                End If
            Catch ex As Exception
                MsgBox("An error occured.")
            Finally
                db.Close()
            End Try
        End If
    End Sub

    Private Sub delcmd_Click(sender As Object, e As EventArgs) Handles delcmd.Click
        If MsgBox("If you'll continue the record will permanently deleted!!", MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "delete") = MsgBoxResult.Yes Then
            db.Open()
            dbcmd = New OleDb.OleDbCommand("DELETE FROM Table1 WHERE [userID] like '" & txtuid.Text.Trim & "'", db)
            dbcmd.ExecuteNonQuery()
            sqlquery()
            dguser.DataSource = dbds.Tables("Table1")
            txtclear()
        End If
    End Sub

    Private Sub cancelcmd_Click(sender As Object, e As EventArgs) Handles cancelcmd.Click

        dguser.Enabled = True
        lock()

        cbxpriv.Visible = False
        cbxpriv.Enabled = False
        txtpriv.Visible = True
        Picbox.Visible = True
        browsecmd.Visible = False
        savecmd.Enabled = False
        cancelcmd.Enabled = False
        txtclear()

        sqlquery()
        dguser.DataSource = dbds.Tables("Table1")

    End Sub

    Private Sub browsecmd_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles browsecmd.LinkClicked
        If txtuid.Text.Trim.Length > 0 Then
            ofd.FileName = ""
            ' Allow multiple image types in the OpenFileDialog
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff|All Files|*.*"

            If ofd.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                Try
                    Dim fileExtension As String = System.IO.Path.GetExtension(ofd.FileName)

                    ' Define the destination path with the correct extension
                    Dim destinationPath As String = Application.StartupPath & "\images\" & Trim(txtuid.Text) & fileExtension

                    ' Copy the selected file to the destination folder
                    My.Computer.FileSystem.CopyFile(ofd.FileName, destinationPath, True)

                    ' Set the picture box to load the copied image
                    Picbox.ImageLocation = destinationPath
                    Picbox.Load()

                Catch err As Exception
                    MsgBox("Error at browsepic: " & err.ToString)

                End Try
            End If
        Else
            MsgBox("Please type the User ID before browsing for images...", MsgBoxStyle.Information, "reminder!!!")
        End If
    End Sub

    Private Sub extcmd_Click(sender As Object, e As EventArgs) Handles extcmd.Click
        If MsgBox("This action will close the current window? Would you like to proceed?", MsgBoxStyle.YesNo, "closing...") = MsgBoxResult.Yes Then
            If emercency = "parenagdebug" Then



                log_in_form.Show()
                emercency = ""
                Me.Close()
            Else


                Selectionform.Show()

                Me.Close()
            End If
        Else
            txtuid.Focus()
        End If
    End Sub

    Private Sub dguser_RowEnter(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dguser.RowEnter
        recpointer = e.RowIndex
        display()
 
    End Sub

    Private Sub ExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExcelToolStripMenuItem.Click
        Dim printer As New print()
        Dim filepath As String = Application.StartupPath & "\reports\userlist.xlsx"
        Dim connectionString As String = ("PROVIDER=microsoft.je  n    t.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
        printer.ImportUsrToExcel(filepath, connectionString)

    End Sub

    Private Sub CrystalReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CrystalReportToolStripMenuItem.Click
        Crystalrpt_Form.Show()
        LoadReport()
        Crystalrpt_Form.crptView.Refresh()
        xbtn = "User"
        Me.Hide()
    End Sub

    '   Private Sub LoadReport()
    '  Try
    '         ' Initialize the Crystal Report document
    '
    '       crystal.Load(Application.StartupPath & "\CrptUser.rpt")
    '
    '' Dynamic database connection (for example: Access database)
    '  Dim connectionInfo As New ConnectionInfo()
    '         connectionInfo.DatabaseName = ""
    '        connectionInfo.ServerName = Application.StartupPath & "\database\Database1.mdb"
    '       connectionInfo.UserID = "" ' Leave empty for Access
    '      connectionInfo.Password = "" ' Leave empty for Access
    '
    ' Apply the connection settings to all tables in the report
    'For Each table As Table In crystal.Database.Tables
    'Dim tableLogOnInfo As TableLogOnInfo = table.LogOnInfo
    '           tableLogOnInfo.ConnectionInfo = connectionInfo
    '          table.ApplyLogOnInfo(tableLogOnInfo)
    'Next

    ' Set the report source to the CrystalReportViewer

    '       Crystalrpt_Form.crptView.ReportSource = crystal
    '      Crystalrpt_Form.crptView.Refresh()
    '
    'Catch ex As Exception
    ''        MessageBox.Show("Error: " & ex.Message)
    'End Try
    'End Sub

    Private Sub SetDatabaseLogon(report As ReportDocument, server As String, database As String, userId As String, password As String)
        Dim logonInfo As New TableLogOnInfo()
        Dim connectionInfo As New ConnectionInfo()

        ' Set the new connection details
        connectionInfo.ServerName = server
        connectionInfo.DatabaseName = database
        connectionInfo.UserID = userId
        connectionInfo.Password = password

        ' Loop through each table in the report and apply the connection info
        For Each table As Table In report.Database.Tables
            logonInfo = table.LogOnInfo
            logonInfo.ConnectionInfo = connectionInfo
            table.ApplyLogOnInfo(logonInfo)

            ' Check table connectivity
            If Not table.TestConnectivity() Then
                MessageBox.Show("Test connectivity failed for table: " & table.Name)
                table.Location = database & ".dbo." & table.Location.Substring(table.Location.LastIndexOf(".") + 1)
            End If
        Next

        ' Apply connection info to subreports if any
        For Each subreport As ReportDocument In report.Subreports
            For Each table As Table In subreport.Database.Tables
                logonInfo = table.LogOnInfo
                logonInfo.ConnectionInfo = connectionInfo
                table.ApplyLogOnInfo(logonInfo)
            Next
        Next
    End Sub

    Private Sub LoadReport()
        Try
            ' Initialize the Crystal Report document
            Dim crystal As New ReportDocument()
            crystal.Load(Application.StartupPath & "\CrptUser.rpt")

            ' Set up connection details for the report
            Dim server As String = "" ' Your server name
            Dim database As String = Application.StartupPath & "\database\Database1.mdb" ' Database path (Access in this case)
            Dim userId As String = "" ' Access uses empty string for UserID
            Dim password As String = "" ' Access uses empty string for Password

            ' Call SetDatabaseLogon to apply the database connection settings
            SetDatabaseLogon(crystal, server, database, userId, password)

            ' Set the report source to the CrystalReportViewer
            Crystalrpt_Form.crptView.ReportSource = crystal
            Crystalrpt_Form.crptView.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.ToString)
        End Try
    End Sub
End Class

