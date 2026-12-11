Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Module Connection
    Public db As New OleDbConnection
    Public db2 As New OleDbConnection
    Public db3 As New OleDbConnection
    Public emercency As String


    Public Table1 As New OleDbDataAdapter
    Public tblstock As New OleDbDataAdapter
    Public tbltran As New OleDbDataAdapter
    Public tblactivity As New OleDbDataAdapter

    Public dbcmd As New OleDbCommand
    Public dbcmd2 As New OleDbCommand

    Public reader As OleDbDataReader

    Public dbds As New DataSet
    Public dbds2 As New DataSet

    Public recpointer As Integer
    Public recpointer2 As Integer

    Public trec As Integer
    Public trec2 As Integer

    Public sw As Boolean
    Public sw2 As Boolean

    Public crystal As New ReportDocument
    Public dbtemp As New OleDbConnection

    Public tblstockcshr As New OleDbDataAdapter
    Public Tablecshr As New OleDbDataAdapter
    Public tbltemp As New OleDbDataAdapter
    Public tblvoid As New OleDbDataAdapter


    Public dbcmd3 As New OleDbCommand
    Public dbds3 As New DataSet
    Public dbdstemp As New DataSet

    Public recpointer3 As Integer
    Public trec3 As Integer
    Public sw3 As Boolean
    Public xtry As Integer
    Public xname As String
    Public xpost As String
    Public xpriv As String
    Public itemName As String
    Public xDesc As String
    Public xdate As String
    Public xUP As String
    Public xGTotal As String
    Public xtempq As Integer
    Public xqty As Integer
    Public xsn As Integer
    Public xtotal As Single
    Public stocksqty As Integer
    Public stockcrit As Integer
    Public xtime As String
    Public xbtn As String
    Public xID As String

    Sub opendb()
        Try
            db = New OleDb.OleDbConnection("PROVIDER=microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
            Table1 = New OleDb.OleDbDataAdapter("SELECT * FROM Table1", db)
            dbds = New DataSet()
            Table1.Fill(dbds, "Table1")

            If dbds.Tables("Table1").Rows.Count > 0 Then
                recpointer = 0
                trec = CInt(dbds.Tables("Table1").Rows.Count) - 1
            End If

        Catch err As Exception
            MsgBox(err.ToString)
        Finally

            db.Close()

        End Try
    End Sub

    Sub sqlquery()
        Try
            Table1 = New OleDb.OleDbDataAdapter("SELECT [userID],[username],[position],[privilege] FROM Table1", db)
            dbds = New DataSet()
            Table1.Fill(dbds, "Table1")

            If dbds.Tables("Table1").Rows.Count > 0 Then
                recpointer = 0
                trec = CInt(dbds.Tables("Table1").Rows.Count) - 1
            End If

        Catch err As Exception
            MsgBox(err.ToString)
        Finally
            db.Close()
        End Try
    End Sub

    Sub opendb_stocks()
        Try
            db2 = New OleDb.OleDbConnection("PROVIDER=microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
            tblstock = New OleDb.OleDbDataAdapter("SELECT * FROM tblstock", db2)
            dbds2 = New DataSet()
            tblstock.Fill(dbds2, "tblstock")

            If dbds2.Tables("tblstock").Rows.Count > 0 Then
                recpointer2 = 0
                trec2 = CInt(dbds2.Tables("tblstock").Rows.Count) - 1
            End If

        Catch ex As Exception
            MsgBox(Err.ToString)
        Finally

            db2.Close()

        End Try
    End Sub


    Sub sqlquery_stocks()
        Try
            tblstock = New OleDb.OleDbDataAdapter("SELECT * FROM tblstock", db2)
            dbds2 = New DataSet()
            tblstock.Fill(dbds2, "tblstock")

            If dbds2.Tables("tblstock").Rows.Count > 0 Then
                recpointer2 = 0
                trec2 = CInt(dbds2.Tables("tblstock").Rows.Count) - 1
            End If

        Catch err As Exception
            MsgBox(err.ToString)
        Finally
            db2.Close()
        End Try
    End Sub

    Sub opendb_tran()
        Try
            db3 = New OleDb.OleDbConnection("PROVIDER=microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
            tbltran = New OleDb.OleDbDataAdapter("SELECT * FROM tbltran", db3)
            dbdstemp = New DataSet()
            tbltran.Fill(dbdstemp, "tbltran")

            If dbdstemp.Tables("tbltran").Rows.Count > 0 Then
                recpointer3 = 0
                trec3 = CInt(dbdstemp.Tables("tbltran").Rows.Count) - 1
            End If

        Catch ex As Exception
            MsgBox(Err.ToString)
        Finally
            db3.Close()
        End Try
    End Sub
    Sub sqlquery_tran()
        Try
            tbltran = New OleDb.OleDbDataAdapter("SELECT * FROM tbltran", db3)
            dbdstemp = New DataSet()
            tbltran.Fill(dbdstemp, "tbltran")

            If dbdstemp.Tables("tbltran").Rows.Count > 0 Then
                recpointer2 = 0
                trec3 = CInt(dbdstemp.Tables("tbltran").Rows.Count) - 1
            End If

        Catch err As Exception
            MsgBox(err.ToString)
        Finally
            db3.Close()
        End Try
    End Sub
    Sub opendb_void()
        Try
            db3 = New OleDb.OleDbConnection("PROVIDER=microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
            tblvoid = New OleDb.OleDbDataAdapter("SELECT * FROM tblvoid", db3)
            dbdstemp = New DataSet()
            tblvoid.Fill(dbdstemp, "tblvoid")

            If dbdstemp.Tables("tblvoid").Rows.Count > 0 Then
                recpointer2 = 0
                trec3 = CInt(dbdstemp.Tables("tblvoid").Rows.Count) - 1
            End If

        Catch ex As Exception
            MsgBox(Err.ToString)
        Finally
            db3.Close()
        End Try
    End Sub
    Sub sqlquery_void()
        Try
            tblvoid = New OleDb.OleDbDataAdapter("SELECT * FROM tblvoid", db3)
            dbdstemp = New DataSet()
            tblvoid.Fill(dbdstemp, "tblvoid")

            If dbdstemp.Tables("tblvoid").Rows.Count > 0 Then
                recpointer2 = 0
                trec3 = CInt(dbdstemp.Tables("tblvoid").Rows.Count) - 1
            End If

        Catch err As Exception
            MsgBox(err.ToString)
        Finally
            db3.Close()
        End Try
    End Sub

    Sub opendb_temp()
        Try
            dbtemp = New OleDb.OleDbConnection("PROVIDER = microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
            tbltemp = New OleDb.OleDbDataAdapter("SELECT * FROM tbltemp", dbtemp)
            dbdstemp = New DataSet()
            tbltemp.Fill(dbdstemp, "tbltemp")

            If dbdstemp.Tables("tbltemp").Rows.Count > 0 Then
                recpointer3 = 0
                trec3 = CInt(dbdstemp.Tables("tbltemp").Rows.Count) - 1
            End If

        Catch ex As Exception
            MsgBox("bobo my error")
        Finally
            dbtemp.Close()
        End Try

    End Sub

    Sub sqlquery_temp()
        Try
            tbltemp = New OleDb.OleDbDataAdapter("SELECT * FROM tbltemp ", dbtemp)
            dbdstemp = New DataSet()
            tbltemp.Fill(dbdstemp, "tbltemp")


            If dbdstemp.Tables("tbltemp").Rows.Count > 0 Then
                recpointer3 = 0
                trec3 = CInt(dbdstemp.Tables("tbltemp").Rows.Count) - 1
            End If
        Catch err As Exception
            MsgBox("haha")
        Finally
            db3.Close()
        End Try
    End Sub

    Sub opendb_activity()
        Try
            db3 = New OleDb.OleDbConnection("PROVIDER = microsoft.jet.oledb.4.0; data source = " & Application.StartupPath & "\database\Database1.mdb")
            tblactivity = New OleDb.OleDbDataAdapter("SELECT * FROM tblactivity", db3)
            dbds3 = New DataSet()
            tblactivity.Fill(dbds3, "tblactivity")

            If dbds3.Tables("tblactivity").Rows.Count > 0 Then
                recpointer3 = 0
                trec3 = CInt(dbds3.Tables("tblactivity").Rows.Count) - 1
            End If

        Catch ex As Exception
            MsgBox("boboka inamo")
        Finally
            db3.Close()
        End Try

    End Sub

    Sub sqlquery_activity()
        Try
            tblactivity = New OleDb.OleDbDataAdapter("SELECT * FROM tblactivity ", db3)
            dbds3 = New DataSet()
            tblactivity.Fill(dbds3, "tblactivity")


            If dbds3.Tables("tblactivity").Rows.Count > 0 Then
                recpointer3 = 0
                trec3 = CInt(dbds3.Tables("tblactivity").Rows.Count) - 1
            End If
        Catch err As Exception
            MsgBox("itlog")
        Finally
            db3.Close()
        End Try
    End Sub


End Module