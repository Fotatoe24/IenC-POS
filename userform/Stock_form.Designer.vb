<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Stock_form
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgstock = New System.Windows.Forms.DataGridView()
        Me.txtbrcd = New System.Windows.Forms.TextBox()
        Me.txtiname = New System.Windows.Forms.TextBox()
        Me.txtdes = New System.Windows.Forms.TextBox()
        Me.txtquan = New System.Windows.Forms.TextBox()
        Me.txtcrit = New System.Windows.Forms.TextBox()
        Me.txtbuyp = New System.Windows.Forms.TextBox()
        Me.txtsellp = New System.Windows.Forms.TextBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.nwitemcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.svcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.edtcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.searchcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.delcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.cnlcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.prntcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.excelprint = New System.Windows.Forms.ToolStripMenuItem()
        Me.Crystalprint = New System.Windows.Forms.ToolStripMenuItem()
        Me.extcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.NavigationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.totopcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.nextcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.prevcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.tobttmcmd = New System.Windows.Forms.ToolStripMenuItem()
        Me.ofd = New System.Windows.Forms.OpenFileDialog()
        Me.browsepic = New System.Windows.Forms.LinkLabel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Picbox2 = New System.Windows.Forms.PictureBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        CType(Me.dgstock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.Picbox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgstock
        '
        Me.dgstock.AllowUserToAddRows = False
        Me.dgstock.AllowUserToDeleteRows = False
        Me.dgstock.AllowUserToResizeColumns = False
        Me.dgstock.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkCyan
        Me.dgstock.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgstock.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgstock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgstock.BackgroundColor = System.Drawing.Color.DarkSlateGray
        Me.dgstock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgstock.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgstock.GridColor = System.Drawing.Color.PaleTurquoise
        Me.dgstock.Location = New System.Drawing.Point(29, 530)
        Me.dgstock.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgstock.Name = "dgstock"
        Me.dgstock.ReadOnly = True
        Me.dgstock.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle3.NullValue = Nothing
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Honeydew
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgstock.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgstock.RowTemplate.Height = 28
        Me.dgstock.Size = New System.Drawing.Size(1861, 530)
        Me.dgstock.TabIndex = 0
        '
        'txtbrcd
        '
        Me.txtbrcd.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtbrcd.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbrcd.Location = New System.Drawing.Point(575, 188)
        Me.txtbrcd.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtbrcd.Name = "txtbrcd"
        Me.txtbrcd.Size = New System.Drawing.Size(569, 38)
        Me.txtbrcd.TabIndex = 1
        Me.txtbrcd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtiname
        '
        Me.txtiname.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtiname.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtiname.Location = New System.Drawing.Point(575, 294)
        Me.txtiname.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtiname.Name = "txtiname"
        Me.txtiname.Size = New System.Drawing.Size(569, 38)
        Me.txtiname.TabIndex = 2
        Me.txtiname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtdes
        '
        Me.txtdes.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtdes.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdes.Location = New System.Drawing.Point(577, 400)
        Me.txtdes.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtdes.Name = "txtdes"
        Me.txtdes.Size = New System.Drawing.Size(569, 38)
        Me.txtdes.TabIndex = 3
        Me.txtdes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtquan
        '
        Me.txtquan.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtquan.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtquan.Location = New System.Drawing.Point(1356, 187)
        Me.txtquan.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtquan.Name = "txtquan"
        Me.txtquan.Size = New System.Drawing.Size(123, 38)
        Me.txtquan.TabIndex = 4
        Me.txtquan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtcrit
        '
        Me.txtcrit.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtcrit.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcrit.Location = New System.Drawing.Point(1582, 187)
        Me.txtcrit.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtcrit.Name = "txtcrit"
        Me.txtcrit.Size = New System.Drawing.Size(129, 38)
        Me.txtcrit.TabIndex = 5
        Me.txtcrit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtbuyp
        '
        Me.txtbuyp.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtbuyp.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbuyp.Location = New System.Drawing.Point(1362, 293)
        Me.txtbuyp.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtbuyp.Name = "txtbuyp"
        Me.txtbuyp.Size = New System.Drawing.Size(123, 38)
        Me.txtbuyp.TabIndex = 6
        Me.txtbuyp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtsellp
        '
        Me.txtsellp.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsellp.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsellp.Location = New System.Drawing.Point(1588, 293)
        Me.txtsellp.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtsellp.Name = "txtsellp"
        Me.txtsellp.Size = New System.Drawing.Size(129, 38)
        Me.txtsellp.TabIndex = 7
        Me.txtsellp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.DarkSlateGray
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.NavigationToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(5, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1902, 33)
        Me.MenuStrip1.TabIndex = 9
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.nwitemcmd, Me.svcmd, Me.edtcmd, Me.searchcmd, Me.delcmd, Me.cnlcmd, Me.prntcmd, Me.extcmd})
        Me.FileToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FileToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(53, 29)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'nwitemcmd
        '
        Me.nwitemcmd.Image = Global.userform.My.Resources.Resources._13
        Me.nwitemcmd.Name = "nwitemcmd"
        Me.nwitemcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.nwitemcmd.Size = New System.Drawing.Size(239, 30)
        Me.nwitemcmd.Text = "New Item"
        '
        'svcmd
        '
        Me.svcmd.Image = Global.userform.My.Resources.Resources._5
        Me.svcmd.Name = "svcmd"
        Me.svcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.svcmd.Size = New System.Drawing.Size(239, 30)
        Me.svcmd.Text = "Save"
        '
        'edtcmd
        '
        Me.edtcmd.Image = Global.userform.My.Resources.Resources._6
        Me.edtcmd.Name = "edtcmd"
        Me.edtcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.edtcmd.Size = New System.Drawing.Size(239, 30)
        Me.edtcmd.Text = "Edit"
        '
        'searchcmd
        '
        Me.searchcmd.Image = Global.userform.My.Resources.Resources._12
        Me.searchcmd.Name = "searchcmd"
        Me.searchcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.searchcmd.Size = New System.Drawing.Size(239, 30)
        Me.searchcmd.Text = "Search"
        '
        'delcmd
        '
        Me.delcmd.Image = Global.userform.My.Resources.Resources._11
        Me.delcmd.Name = "delcmd"
        Me.delcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Delete), System.Windows.Forms.Keys)
        Me.delcmd.Size = New System.Drawing.Size(239, 30)
        Me.delcmd.Text = "Delete"
        '
        'cnlcmd
        '
        Me.cnlcmd.Image = Global.userform.My.Resources.Resources._2
        Me.cnlcmd.Name = "cnlcmd"
        Me.cnlcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.cnlcmd.Size = New System.Drawing.Size(239, 30)
        Me.cnlcmd.Text = "Cancel"
        '
        'prntcmd
        '
        Me.prntcmd.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.excelprint, Me.Crystalprint})
        Me.prntcmd.Image = Global.userform.My.Resources.Resources._8
        Me.prntcmd.Name = "prntcmd"
        Me.prntcmd.Size = New System.Drawing.Size(239, 30)
        Me.prntcmd.Text = "Print"
        '
        'excelprint
        '
        Me.excelprint.Image = Global.userform.My.Resources.Resources.excel
        Me.excelprint.Name = "excelprint"
        Me.excelprint.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.excelprint.Size = New System.Drawing.Size(267, 30)
        Me.excelprint.Text = "Excel"
        '
        'Crystalprint
        '
        Me.Crystalprint.Image = Global.userform.My.Resources.Resources.crysttal
        Me.Crystalprint.Name = "Crystalprint"
        Me.Crystalprint.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.Crystalprint.Size = New System.Drawing.Size(267, 30)
        Me.Crystalprint.Text = "Crystal Report"
        '
        'extcmd
        '
        Me.extcmd.Image = Global.userform.My.Resources.Resources._3
        Me.extcmd.Name = "extcmd"
        Me.extcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F4), System.Windows.Forms.Keys)
        Me.extcmd.Size = New System.Drawing.Size(239, 30)
        Me.extcmd.Text = "Exit"
        '
        'NavigationToolStripMenuItem
        '
        Me.NavigationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.totopcmd, Me.nextcmd, Me.prevcmd, Me.tobttmcmd})
        Me.NavigationToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NavigationToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.NavigationToolStripMenuItem.Name = "NavigationToolStripMenuItem"
        Me.NavigationToolStripMenuItem.Size = New System.Drawing.Size(116, 29)
        Me.NavigationToolStripMenuItem.Text = "Navigation"
        '
        'totopcmd
        '
        Me.totopcmd.Image = Global.userform.My.Resources.Resources.uP
        Me.totopcmd.Name = "totopcmd"
        Me.totopcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Up), System.Windows.Forms.Keys)
        Me.totopcmd.Size = New System.Drawing.Size(279, 30)
        Me.totopcmd.Text = "To top"
        '
        'nextcmd
        '
        Me.nextcmd.Image = Global.userform.My.Resources.Resources._next
        Me.nextcmd.Name = "nextcmd"
        Me.nextcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Right), System.Windows.Forms.Keys)
        Me.nextcmd.Size = New System.Drawing.Size(279, 30)
        Me.nextcmd.Text = "Next"
        '
        'prevcmd
        '
        Me.prevcmd.Image = Global.userform.My.Resources.Resources.prev
        Me.prevcmd.Name = "prevcmd"
        Me.prevcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Left), System.Windows.Forms.Keys)
        Me.prevcmd.Size = New System.Drawing.Size(279, 30)
        Me.prevcmd.Text = "Previous"
        '
        'tobttmcmd
        '
        Me.tobttmcmd.Image = Global.userform.My.Resources.Resources.bottom_
        Me.tobttmcmd.Name = "tobttmcmd"
        Me.tobttmcmd.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Down), System.Windows.Forms.Keys)
        Me.tobttmcmd.Size = New System.Drawing.Size(279, 30)
        Me.tobttmcmd.Text = "To bottom"
        '
        'ofd
        '
        Me.ofd.FileName = "OpenFileDialog1"
        '
        'browsepic
        '
        Me.browsepic.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.browsepic.AutoSize = True
        Me.browsepic.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.browsepic.LinkColor = System.Drawing.Color.White
        Me.browsepic.Location = New System.Drawing.Point(92, 407)
        Me.browsepic.Name = "browsepic"
        Me.browsepic.Size = New System.Drawing.Size(144, 31)
        Me.browsepic.TabIndex = 10
        Me.browsepic.TabStop = True
        Me.browsepic.Text = "Browse pic"
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(571, 146)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(152, 36)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "BARCODE"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(571, 249)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(179, 36)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "ITEM NAME"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(569, 362)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(206, 36)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "DESCRIPTION"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(1348, 145)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(162, 36)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "QUANTITY"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(1310, 248)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(212, 36)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "BUYING PRICE"
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(1569, 145)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(142, 36)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "CRITICAL"
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft JhengHei UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(1545, 248)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(218, 36)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "SELLING PRICE"
        '
        'Picbox2
        '
        Me.Picbox2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Picbox2.BackgroundImage = Global.userform.My.Resources.Resources.stock_logo
        Me.Picbox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Picbox2.Location = New System.Drawing.Point(57, 151)
        Me.Picbox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Picbox2.Name = "Picbox2"
        Me.Picbox2.Size = New System.Drawing.Size(263, 234)
        Me.Picbox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Picbox2.TabIndex = 8
        Me.Picbox2.TabStop = False
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Perpetua Titling MT", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(1351, 361)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(366, 96)
        Me.Label8.TabIndex = 18
        Me.Label8.Text = "STOCKS"
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PictureBox1.Image = Global.userform.My.Resources.Resources.trasnparent2
        Me.PictureBox1.Location = New System.Drawing.Point(57, -14)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(116, 108)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 22
        Me.PictureBox1.TabStop = False
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft YaHei UI Light", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(182, 52)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(115, 25)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "Kitchenware"
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Modern No. 20", 28.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(179, 4)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(164, 50)
        Me.Label10.TabIndex = 20
        Me.Label10.Text = "I EN C"
        '
        'Stock_form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.ClientSize = New System.Drawing.Size(1902, 1033)
        Me.ControlBox = False
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.browsepic)
        Me.Controls.Add(Me.Picbox2)
        Me.Controls.Add(Me.txtsellp)
        Me.Controls.Add(Me.txtbuyp)
        Me.Controls.Add(Me.txtcrit)
        Me.Controls.Add(Me.txtquan)
        Me.Controls.Add(Me.txtdes)
        Me.Controls.Add(Me.txtiname)
        Me.Controls.Add(Me.txtbrcd)
        Me.Controls.Add(Me.dgstock)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Stock_form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stock_form"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgstock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.Picbox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgstock As DataGridView
    Friend WithEvents txtbrcd As TextBox
    Friend WithEvents txtiname As TextBox
    Friend WithEvents txtdes As TextBox
    Friend WithEvents txtquan As TextBox
    Friend WithEvents txtcrit As TextBox
    Friend WithEvents txtbuyp As TextBox
    Friend WithEvents txtsellp As TextBox
    Friend WithEvents Picbox2 As PictureBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NavigationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents nwitemcmd As ToolStripMenuItem
    Friend WithEvents svcmd As ToolStripMenuItem
    Friend WithEvents edtcmd As ToolStripMenuItem
    Friend WithEvents searchcmd As ToolStripMenuItem
    Friend WithEvents delcmd As ToolStripMenuItem
    Friend WithEvents cnlcmd As ToolStripMenuItem
    Friend WithEvents prntcmd As ToolStripMenuItem
    Friend WithEvents extcmd As ToolStripMenuItem
    Friend WithEvents totopcmd As ToolStripMenuItem
    Friend WithEvents nextcmd As ToolStripMenuItem
    Friend WithEvents prevcmd As ToolStripMenuItem
    Friend WithEvents tobttmcmd As ToolStripMenuItem
    Friend WithEvents ofd As OpenFileDialog
    Friend WithEvents browsepic As LinkLabel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents excelprint As ToolStripMenuItem
    Friend WithEvents Crystalprint As ToolStripMenuItem
End Class
