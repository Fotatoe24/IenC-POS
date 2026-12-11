<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dguser = New System.Windows.Forms.DataGridView()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.newusercmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.savecmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.editcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.srchcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.delcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.cancelcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.Printcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CrystalReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.extcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.NavigationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.totopcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.nxtcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.prevcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.tobttmcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtuid = New System.Windows.Forms.TextBox()
        Me.txtuname = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtpw = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtpost = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtpriv = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cbxpriv = New System.Windows.Forms.ComboBox()
        Me.browsecmd = New System.Windows.Forms.LinkLabel()
        Me.txtrpw = New System.Windows.Forms.TextBox()
        Me.lblrpw = New System.Windows.Forms.Label()
        Me.ofd = New System.Windows.Forms.OpenFileDialog()
        Me.Picbox = New System.Windows.Forms.PictureBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        CType(Me.dguser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.Picbox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dguser
        '
        Me.dguser.AllowUserToAddRows = False
        Me.dguser.AllowUserToDeleteRows = False
        Me.dguser.AllowUserToResizeColumns = False
        Me.dguser.AllowUserToResizeRows = False
        Me.dguser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dguser.BackgroundColor = System.Drawing.Color.DarkSlateGray
        Me.dguser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dguser.DefaultCellStyle = DataGridViewCellStyle1
        Me.dguser.Location = New System.Drawing.Point(89, 609)
        Me.dguser.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.dguser.Name = "dguser"
        Me.dguser.ReadOnly = True
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dguser.RowHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dguser.RowTemplate.Height = 24
        Me.dguser.Size = New System.Drawing.Size(1848, 476)
        Me.dguser.TabIndex = 0
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.DarkSlateGray
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.NavigationToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(7, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1902, 31)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.newusercmd, Me.savecmd, Me.editcmd, Me.srchcmd, Me.delcmd, Me.cancelcmd, Me.Printcmd, Me.extcmd})
        Me.FileToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FileToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(47, 27)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'newusercmd
        '
        Me.newusercmd.Image = Global.userform.My.Resources.Resources._10
        Me.newusercmd.Name = "newusercmd"
        Me.newusercmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.newusercmd.Size = New System.Drawing.Size(221, 28)
        Me.newusercmd.Text = "New User"
        '
        'savecmd
        '
        Me.savecmd.Enabled = False
        Me.savecmd.Image = Global.userform.My.Resources.Resources._5
        Me.savecmd.Name = "savecmd"
        Me.savecmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.savecmd.Size = New System.Drawing.Size(221, 28)
        Me.savecmd.Text = "Save"
        '
        'editcmd
        '
        Me.editcmd.Image = Global.userform.My.Resources.Resources._6
        Me.editcmd.Name = "editcmd"
        Me.editcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.editcmd.Size = New System.Drawing.Size(221, 28)
        Me.editcmd.Text = "Edit"
        '
        'srchcmd
        '
        Me.srchcmd.Image = Global.userform.My.Resources.Resources._12
        Me.srchcmd.Name = "srchcmd"
        Me.srchcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.srchcmd.Size = New System.Drawing.Size(221, 28)
        Me.srchcmd.Text = "Search"
        '
        'delcmd
        '
        Me.delcmd.Image = Global.userform.My.Resources.Resources._11
        Me.delcmd.Name = "delcmd"
        Me.delcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Delete), System.Windows.Forms.Keys)
        Me.delcmd.Size = New System.Drawing.Size(221, 28)
        Me.delcmd.Text = "Delete"
        '
        'cancelcmd
        '
        Me.cancelcmd.Enabled = False
        Me.cancelcmd.Image = Global.userform.My.Resources.Resources._2
        Me.cancelcmd.Name = "cancelcmd"
        Me.cancelcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.cancelcmd.Size = New System.Drawing.Size(221, 28)
        Me.cancelcmd.Text = "Cancel"
        '
        'Printcmd
        '
        Me.Printcmd.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExcelToolStripMenuItem, Me.CrystalReportToolStripMenuItem})
        Me.Printcmd.Image = Global.userform.My.Resources.Resources._8
        Me.Printcmd.Name = "Printcmd"
        Me.Printcmd.Size = New System.Drawing.Size(221, 28)
        Me.Printcmd.Text = "Print"
        '
        'ExcelToolStripMenuItem
        '
        Me.ExcelToolStripMenuItem.Image = Global.userform.My.Resources.Resources.excel
        Me.ExcelToolStripMenuItem.Name = "ExcelToolStripMenuItem"
        Me.ExcelToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.ExcelToolStripMenuItem.Size = New System.Drawing.Size(247, 28)
        Me.ExcelToolStripMenuItem.Text = "excel"
        '
        'CrystalReportToolStripMenuItem
        '
        Me.CrystalReportToolStripMenuItem.Image = Global.userform.My.Resources.Resources.crysttal
        Me.CrystalReportToolStripMenuItem.Name = "CrystalReportToolStripMenuItem"
        Me.CrystalReportToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.CrystalReportToolStripMenuItem.Size = New System.Drawing.Size(247, 28)
        Me.CrystalReportToolStripMenuItem.Text = "Crystal Report"
        '
        'extcmd
        '
        Me.extcmd.Image = Global.userform.My.Resources.Resources._3
        Me.extcmd.Name = "extcmd"
        Me.extcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F4), System.Windows.Forms.Keys)
        Me.extcmd.Size = New System.Drawing.Size(221, 28)
        Me.extcmd.Text = "Exit"
        '
        'NavigationToolStripMenuItem
        '
        Me.NavigationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.totopcmd, Me.nxtcmd, Me.prevcmd, Me.tobttmcmd})
        Me.NavigationToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NavigationToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.NavigationToolStripMenuItem.Name = "NavigationToolStripMenuItem"
        Me.NavigationToolStripMenuItem.Size = New System.Drawing.Size(105, 27)
        Me.NavigationToolStripMenuItem.Text = "Navigation"
        '
        'totopcmd
        '
        Me.totopcmd.Image = Global.userform.My.Resources.Resources.uP
        Me.totopcmd.Name = "totopcmd"
        Me.totopcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Up), System.Windows.Forms.Keys)
        Me.totopcmd.Size = New System.Drawing.Size(258, 28)
        Me.totopcmd.Text = "To Top"
        '
        'nxtcmd
        '
        Me.nxtcmd.Image = Global.userform.My.Resources.Resources._next
        Me.nxtcmd.Name = "nxtcmd"
        Me.nxtcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Right), System.Windows.Forms.Keys)
        Me.nxtcmd.Size = New System.Drawing.Size(258, 28)
        Me.nxtcmd.Text = "Next"
        '
        'prevcmd
        '
        Me.prevcmd.Image = Global.userform.My.Resources.Resources.prev
        Me.prevcmd.Name = "prevcmd"
        Me.prevcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Left), System.Windows.Forms.Keys)
        Me.prevcmd.Size = New System.Drawing.Size(258, 28)
        Me.prevcmd.Text = "Previous"
        '
        'tobttmcmd
        '
        Me.tobttmcmd.Image = Global.userform.My.Resources.Resources.bottom_
        Me.tobttmcmd.Name = "tobttmcmd"
        Me.tobttmcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Down), System.Windows.Forms.Keys)
        Me.tobttmcmd.Size = New System.Drawing.Size(258, 28)
        Me.tobttmcmd.Text = "To Bottom"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(147, 181)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(131, 37)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "USER ID"
        '
        'txtuid
        '
        Me.txtuid.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtuid.Location = New System.Drawing.Point(149, 222)
        Me.txtuid.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtuid.Name = "txtuid"
        Me.txtuid.Size = New System.Drawing.Size(490, 37)
        Me.txtuid.TabIndex = 1
        '
        'txtuname
        '
        Me.txtuname.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtuname.Location = New System.Drawing.Point(149, 330)
        Me.txtuname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtuname.Name = "txtuname"
        Me.txtuname.Size = New System.Drawing.Size(490, 37)
        Me.txtuname.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(147, 289)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(182, 37)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "USERNAME"
        '
        'txtpw
        '
        Me.txtpw.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpw.Location = New System.Drawing.Point(892, 222)
        Me.txtpw.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtpw.Name = "txtpw"
        Me.txtpw.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtpw.Size = New System.Drawing.Size(456, 37)
        Me.txtpw.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(900, 181)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(185, 37)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "PASSWORD"
        '
        'txtpost
        '
        Me.txtpost.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpost.Location = New System.Drawing.Point(149, 438)
        Me.txtpost.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtpost.Name = "txtpost"
        Me.txtpost.Size = New System.Drawing.Size(490, 37)
        Me.txtpost.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(147, 397)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(158, 37)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "POSITION"
        '
        'txtpriv
        '
        Me.txtpriv.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpriv.Location = New System.Drawing.Point(892, 439)
        Me.txtpriv.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtpriv.Name = "txtpriv"
        Me.txtpriv.ReadOnly = True
        Me.txtpriv.Size = New System.Drawing.Size(456, 37)
        Me.txtpriv.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(900, 397)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(161, 37)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "PRIVILEGE"
        '
        'cbxpriv
        '
        Me.cbxpriv.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxpriv.FormattingEnabled = True
        Me.cbxpriv.Items.AddRange(New Object() {"Admin", "User"})
        Me.cbxpriv.Location = New System.Drawing.Point(892, 438)
        Me.cbxpriv.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbxpriv.Name = "cbxpriv"
        Me.cbxpriv.Size = New System.Drawing.Size(456, 38)
        Me.cbxpriv.TabIndex = 6
        '
        'browsecmd
        '
        Me.browsecmd.AutoSize = True
        Me.browsecmd.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.browsecmd.LinkColor = System.Drawing.Color.White
        Me.browsecmd.Location = New System.Drawing.Point(1640, 492)
        Me.browsecmd.Name = "browsecmd"
        Me.browsecmd.Size = New System.Drawing.Size(168, 37)
        Me.browsecmd.TabIndex = 7
        Me.browsecmd.TabStop = True
        Me.browsecmd.Text = "Browse Pic"
        '
        'txtrpw
        '
        Me.txtrpw.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtrpw.Location = New System.Drawing.Point(892, 330)
        Me.txtrpw.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtrpw.Name = "txtrpw"
        Me.txtrpw.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtrpw.Size = New System.Drawing.Size(456, 37)
        Me.txtrpw.TabIndex = 5
        '
        'lblrpw
        '
        Me.lblrpw.AutoSize = True
        Me.lblrpw.Font = New System.Drawing.Font("Microsoft YaHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrpw.ForeColor = System.Drawing.Color.White
        Me.lblrpw.Location = New System.Drawing.Point(900, 289)
        Me.lblrpw.Name = "lblrpw"
        Me.lblrpw.Size = New System.Drawing.Size(311, 37)
        Me.lblrpw.TabIndex = 15
        Me.lblrpw.Text = "RE-TYPE PASSWORD"
        '
        'ofd
        '
        Me.ofd.FileName = "OpenFileDialog1"
        '
        'Picbox
        '
        Me.Picbox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Picbox.Location = New System.Drawing.Point(1545, 191)
        Me.Picbox.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Picbox.Name = "Picbox"
        Me.Picbox.Size = New System.Drawing.Size(314, 285)
        Me.Picbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Picbox.TabIndex = 14
        Me.Picbox.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Palatino Linotype", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(47, 524)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(403, 81)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "EMPLOYEES"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.userform.My.Resources.Resources.trasnparent2
        Me.PictureBox1.Location = New System.Drawing.Point(36, 44)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(100, 95)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 19
        Me.PictureBox1.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft YaHei UI Light", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(145, 92)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(115, 25)
        Me.Label7.TabIndex = 18
        Me.Label7.Text = "Kitchenware"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Modern No. 20", 28.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(142, 44)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(164, 50)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "I EN C"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(1902, 1033)
        Me.ControlBox = False
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtrpw)
        Me.Controls.Add(Me.lblrpw)
        Me.Controls.Add(Me.txtpw)
        Me.Controls.Add(Me.Picbox)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtuname)
        Me.Controls.Add(Me.browsecmd)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cbxpriv)
        Me.Controls.Add(Me.txtuid)
        Me.Controls.Add(Me.txtpriv)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtpost)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.dguser)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User_form"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dguser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.Picbox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dguser As DataGridView
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents newusercmd As ToolStripMenuItem
    Friend WithEvents savecmd As ToolStripMenuItem
    Friend WithEvents editcmd As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents txtuid As TextBox
    Friend WithEvents txtuname As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtpw As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtpost As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtpriv As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents srchcmd As ToolStripMenuItem
    Friend WithEvents delcmd As ToolStripMenuItem
    Friend WithEvents cancelcmd As ToolStripMenuItem
    Friend WithEvents Printcmd As ToolStripMenuItem
    Friend WithEvents extcmd As ToolStripMenuItem
    Friend WithEvents NavigationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents totopcmd As ToolStripMenuItem
    Friend WithEvents nxtcmd As ToolStripMenuItem
    Friend WithEvents prevcmd As ToolStripMenuItem
    Friend WithEvents tobttmcmd As ToolStripMenuItem
    Friend WithEvents cbxpriv As ComboBox
    Friend WithEvents browsecmd As LinkLabel
    Friend WithEvents Picbox As PictureBox
    Friend WithEvents txtrpw As TextBox
    Friend WithEvents lblrpw As Label
    Friend WithEvents ofd As OpenFileDialog
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents ExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CrystalReportToolStripMenuItem As ToolStripMenuItem
End Class
