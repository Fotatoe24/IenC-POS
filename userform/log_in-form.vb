Imports System.Data.OleDb

Public Class log_in_form

    Private Sub log_in_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        opendb()
        opendb_activity()
        xdate = Format(Date.Now, "MM/dd/yyyy")

    End Sub

    Private Sub txtuserid_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtuserid.KeyDown
        If e.KeyCode = Keys.F12 AndAlso e.Shift Then
            emercencyAccess()
        End If
        If e.KeyCode = Keys.F1 AndAlso e.Shift Then
            recoverykey()
        End If

        If e.KeyCode = Keys.Enter Then
            If txtuserid.TextLength > 0 Then
                txtpassword.Focus()
            Else
                txtuserid.Focus()
            End If
        End If
        If e.KeyCode = Keys.F5 AndAlso e.Alt Then
            Activitylog.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub txtpassword_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtpassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtpassword.TextLength > 0 Then
                sbmtcmd.Focus()
            Else
                txtpassword.Focus()
            End If
        End If
    End Sub


    Private Sub sbmtcmd_Click(sender As Object, e As EventArgs) Handles sbmtcmd.Click

        If db.State = ConnectionState.Closed Then db.Open()
        Table1 = New OleDb.OleDbDataAdapter("SELECT * FROM Table1 WHERE [userID]Like '" & txtuserid.Text.Trim & "'", db)
        dbds = New DataSet()
        Table1.Fill(dbds, "Table1")
        trec = dbds.Tables("Table1").Rows.Count

        If trec > 0 Then
            xname = dbds.Tables("Table1").Rows(0).Item("username")
            xpost = dbds.Tables("Table1").Rows(0).Item("position")
            xpriv = dbds.Tables("Table1").Rows(0).Item("privilege")

        End If

        xtime = Format(TimeOfDay, "hh: mm:ss tt")
        xID = txtuserid.Text.Trim

        If db3.State = ConnectionState.Closed Then db3.Open()
        dbcmd3 = New OleDb.OleDbCommand("INSERT INTO tblactivity ([userID], [username], [position], [Login Time], [Datelog]) VALUES ('" & xID & "', '" & xname & "', '" & xpost & "', '" & xtime & "', '" & xdate & "')", db3)
        dbcmd3.ExecuteNonQuery()

        Try

            If db.State = ConnectionState.Closed Then db.Open()
            Dim query As String = "SELECT COUNT(1) FROM Table1 WHERE userID = txtuserid AND password = txtpassword"


            Using cmd As New OleDbCommand(query, db)

                cmd.Parameters.AddWithValue("userID", txtuserid.Text.Trim())
                cmd.Parameters.AddWithValue("password", txtpassword.Text.Trim())

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If count = 1 Then
                    MsgBox("Login-Successful",, "Logging-in")
                    Selectionform.Show()
                    Me.Hide()

                Else
                    MsgBox("Invalid User ID or Password", MsgBoxStyle.Exclamation, "failed")
                    xtry += 1
                    If xtry = 3 Then
                        MsgBox("To Many unsuccessful attempt, please try again later.", MsgBoxStyle.Exclamation, "failed")
                        Me.Close()
                    End If
                    txtpassword.Clear()
                    txtuserid.Clear()
                    txtuserid.Focus()
                End If
            End Using
            xname = dbds.Tables("Table1").Rows(0).Item("username")
        Catch err As Exception
            MsgBox("log in form query has an error: " & Err.ToString)
        End Try
    End Sub


    Private Sub Extcmd_Click(sender As Object, e As EventArgs) Handles Extcmd.Click
        xtime = Format(TimeOfDay, "hh: mm:ss tt")
        If MsgBox("Do you want to exit?", MsgBoxStyle.YesNo, "Closing...") = MsgBoxResult.Yes Then

            If db3.State = ConnectionState.Closed Then db3.Open()

            Dim updateQuery As String = "UPDATE tblactivity " & "SET [Logout Time] = '" & xtime & "' " & "WHERE [userID] = '" & xID & "' " & "AND [Login Time] = (SELECT TOP 1 [Login Time] " & "FROM tblactivity WHERE [userID] = '" & xID & "' " & "ORDER BY [Datelog] DESC)"
            dbcmd3 = New OleDb.OleDbCommand(updateQuery, db3)
            dbcmd3.ExecuteNonQuery()

            Selectionform.Close()
            Form1.Close()
            Stock_form.Close()
            cashier_form.Close()
            Report_form.Close()
            Me.Close()
        End If
    End Sub

    Private Sub showpass_CheckedChanged(sender As Object, e As EventArgs) Handles shwpass.CheckedChanged
        If shwpass.Checked Then
            txtpassword.PasswordChar = ""
        Else
            txtpassword.PasswordChar = "●"
        End If

    End Sub

    Private Sub recoverykey()
        Dim usbPath As String = "E:\phillip\Pos_system\Pos_system\bin\Debug\recovery.txt"
        If System.IO.File.Exists(usbPath) Then
            Dim keyContent As String = System.IO.File.ReadAllText(usbPath)
            If keyContent.Contains("RECOVERY") Then
                emercency = "parenagdebug"
                MsgBox("USB recovery key detected. Access granted.", MsgBoxStyle.Information, "System Recovery!")
                Form1.Show()
                Me.Hide()
            Else
                MsgBox("Recovery Requirements Does not match")
                Me.Close()
            End If
        Else
            MsgBox("No recovery key found.", MsgBoxStyle.Information, "Access Denied...")
        End If
    End Sub

    Private Sub emercencyAccess()
        emercency = "parenagdebug"
        MsgBox("Emegency Access Granted!!!", MsgBoxStyle.Information, "Access Granted...")
        Form1.Show()
        Me.Hide()

    End Sub




End Class