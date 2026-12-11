<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class log_in_form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtuserid = New System.Windows.Forms.TextBox()
        Me.txtpassword = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.sbmtcmd = New System.Windows.Forms.Button()
        Me.Extcmd = New System.Windows.Forms.Button()
        Me.shwpass = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtuserid
        '
        Me.txtuserid.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtuserid.Location = New System.Drawing.Point(163, 452)
        Me.txtuserid.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtuserid.Name = "txtuserid"
        Me.txtuserid.Size = New System.Drawing.Size(247, 37)
        Me.txtuserid.TabIndex = 1
        Me.txtuserid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtpassword
        '
        Me.txtpassword.Font = New System.Drawing.Font("Microsoft YaHei UI", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpassword.Location = New System.Drawing.Point(163, 533)
        Me.txtpassword.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtpassword.Size = New System.Drawing.Size(247, 37)
        Me.txtpassword.TabIndex = 2
        Me.txtpassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 25.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(191, 312)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 50)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "LOG-IN"
        '
        'sbmtcmd
        '
        Me.sbmtcmd.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray
        Me.sbmtcmd.FlatAppearance.BorderSize = 2
        Me.sbmtcmd.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbmtcmd.Location = New System.Drawing.Point(158, 646)
        Me.sbmtcmd.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.sbmtcmd.Name = "sbmtcmd"
        Me.sbmtcmd.Size = New System.Drawing.Size(113, 57)
        Me.sbmtcmd.TabIndex = 4
        Me.sbmtcmd.Text = "Log-In"
        Me.sbmtcmd.UseVisualStyleBackColor = True
        '
        'Extcmd
        '
        Me.Extcmd.BackColor = System.Drawing.Color.White
        Me.Extcmd.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray
        Me.Extcmd.FlatAppearance.BorderSize = 2
        Me.Extcmd.Font = New System.Drawing.Font("Microsoft YaHei UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Extcmd.Location = New System.Drawing.Point(298, 646)
        Me.Extcmd.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Extcmd.Name = "Extcmd"
        Me.Extcmd.Size = New System.Drawing.Size(113, 57)
        Me.Extcmd.TabIndex = 5
        Me.Extcmd.Text = "Exit"
        Me.Extcmd.UseVisualStyleBackColor = False
        '
        'shwpass
        '
        Me.shwpass.AutoSize = True
        Me.shwpass.BackColor = System.Drawing.Color.Transparent
        Me.shwpass.Font = New System.Drawing.Font("Microsoft YaHei UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.shwpass.ForeColor = System.Drawing.Color.White
        Me.shwpass.Location = New System.Drawing.Point(164, 580)
        Me.shwpass.Name = "shwpass"
        Me.shwpass.Size = New System.Drawing.Size(163, 28)
        Me.shwpass.TabIndex = 3
        Me.shwpass.Text = "Show password"
        Me.shwpass.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft JhengHei UI", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(165, 420)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(106, 30)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "USER ID"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft JhengHei UI", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(158, 501)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(153, 30)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "PASSWORD"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.userform.My.Resources.Resources.trasnparent2
        Me.PictureBox1.Location = New System.Drawing.Point(108, -3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(365, 342)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 17
        Me.PictureBox1.TabStop = False
        '
        'log_in_form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Teal
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(571, 824)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Extcmd)
        Me.Controls.Add(Me.sbmtcmd)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtuserid)
        Me.Controls.Add(Me.shwpass)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtpassword)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "log_in_form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " "
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtuserid As TextBox
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents sbmtcmd As Button
    Friend WithEvents Extcmd As Button
    Friend WithEvents shwpass As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
