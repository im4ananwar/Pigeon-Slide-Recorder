<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.txtFolderName = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pcrLogo = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.pnlFolder = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnStop = New System.Windows.Forms.Button()
        Me.btnPlay = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pcrLiveDot = New System.Windows.Forms.PictureBox()
        Me.chkSlides = New System.Windows.Forms.CheckBox()
        Me.chkAudio = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblTimer = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.tmrCapture = New System.Windows.Forms.Timer(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader.SuspendLayout()
        CType(Me.pcrLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFolder.SuspendLayout()
        CType(Me.pcrLiveDot, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.pnlHeader.Controls.Add(Me.txtFolderName)
        Me.pnlHeader.Controls.Add(Me.btnBrowse)
        Me.pnlHeader.Controls.Add(Me.pcrLogo)
        Me.pnlHeader.Controls.Add(Me.Label1)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(839, 70)
        Me.pnlHeader.TabIndex = 0
        '
        'txtFolderName
        '
        Me.txtFolderName.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFolderName.Location = New System.Drawing.Point(464, 30)
        Me.txtFolderName.Name = "txtFolderName"
        Me.txtFolderName.ReadOnly = True
        Me.txtFolderName.Size = New System.Drawing.Size(317, 34)
        Me.txtFolderName.TabIndex = 27
        '
        'btnBrowse
        '
        Me.btnBrowse.ImageIndex = 1
        Me.btnBrowse.ImageList = Me.ImageList1
        Me.btnBrowse.Location = New System.Drawing.Point(787, 16)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(50, 50)
        Me.btnBrowse.TabIndex = 23
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "add.png")
        Me.ImageList1.Images.SetKeyName(1, "browse.png")
        Me.ImageList1.Images.SetKeyName(2, "pause.png")
        Me.ImageList1.Images.SetKeyName(3, "stop.png")
        Me.ImageList1.Images.SetKeyName(4, "start.png")
        Me.ImageList1.Images.SetKeyName(5, "Start1.png")
        Me.ImageList1.Images.SetKeyName(6, "Stop1.png")
        Me.ImageList1.Images.SetKeyName(7, "Start2.png")
        Me.ImageList1.Images.SetKeyName(8, "add1.png")
        Me.ImageList1.Images.SetKeyName(9, "exit.png")
        '
        'pcrLogo
        '
        Me.pcrLogo.Cursor = System.Windows.Forms.Cursors.Hand
        'Me.pcrLogo.Image = Global.slideRecorder.My.Resources.Resources.logo2
        Me.pcrLogo.Location = New System.Drawing.Point(12, 12)
        Me.pcrLogo.Name = "pcrLogo"
        Me.pcrLogo.Size = New System.Drawing.Size(50, 50)
        Me.pcrLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pcrLogo.TabIndex = 8
        Me.pcrLogo.TabStop = False
        Me.ToolTip1.SetToolTip(Me.pcrLogo, "Select the area")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Navy
        Me.Label1.Location = New System.Drawing.Point(76, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(355, 38)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PIGEON SLIDE RECORDER"
        '
        'btnAdd
        '
        Me.btnAdd.ImageIndex = 8
        Me.btnAdd.ImageList = Me.ImageList1
        Me.btnAdd.Location = New System.Drawing.Point(183, 15)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(50, 50)
        Me.btnAdd.TabIndex = 25
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'pnlFolder
        '
        Me.pnlFolder.BackColor = System.Drawing.Color.AliceBlue
        Me.pnlFolder.Controls.Add(Me.Label7)
        Me.pnlFolder.Controls.Add(Me.btnAdd)
        Me.pnlFolder.Controls.Add(Me.btnExit)
        Me.pnlFolder.Controls.Add(Me.btnStop)
        Me.pnlFolder.Controls.Add(Me.btnPlay)
        Me.pnlFolder.Controls.Add(Me.Label6)
        Me.pnlFolder.Controls.Add(Me.Label5)
        Me.pnlFolder.Controls.Add(Me.Label4)
        Me.pnlFolder.Controls.Add(Me.Label3)
        Me.pnlFolder.Controls.Add(Me.pcrLiveDot)
        Me.pnlFolder.Controls.Add(Me.chkSlides)
        Me.pnlFolder.Controls.Add(Me.chkAudio)
        Me.pnlFolder.Controls.Add(Me.Label2)
        Me.pnlFolder.Controls.Add(Me.lblTimer)
        Me.pnlFolder.Controls.Add(Me.lblCounter)
        Me.pnlFolder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFolder.Location = New System.Drawing.Point(0, 70)
        Me.pnlFolder.Name = "pnlFolder"
        Me.pnlFolder.Size = New System.Drawing.Size(839, 92)
        Me.pnlFolder.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.Color.Navy
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label7.Location = New System.Drawing.Point(256, 18)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(3, 40)
        Me.Label7.TabIndex = 26
        '
        'btnExit
        '
        Me.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnExit.ImageIndex = 9
        Me.btnExit.ImageList = Me.ImageList1
        Me.btnExit.Location = New System.Drawing.Point(784, 15)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(50, 50)
        Me.btnExit.TabIndex = 24
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnStop
        '
        Me.btnStop.ImageIndex = 6
        Me.btnStop.ImageList = Me.ImageList1
        Me.btnStop.Location = New System.Drawing.Point(349, 15)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(50, 50)
        Me.btnStop.TabIndex = 22
        Me.btnStop.UseVisualStyleBackColor = True
        '
        'btnPlay
        '
        Me.btnPlay.ImageIndex = 4
        Me.btnPlay.ImageList = Me.ImageList1
        Me.btnPlay.Location = New System.Drawing.Point(277, 15)
        Me.btnPlay.Name = "btnPlay"
        Me.btnPlay.Size = New System.Drawing.Size(50, 50)
        Me.btnPlay.TabIndex = 21
        Me.btnPlay.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Navy
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label6.Location = New System.Drawing.Point(764, 18)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(3, 40)
        Me.Label6.TabIndex = 20
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Navy
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label5.Location = New System.Drawing.Point(556, 15)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(3, 40)
        Me.Label5.TabIndex = 19
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Navy
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label4.Location = New System.Drawing.Point(409, 17)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(3, 40)
        Me.Label4.TabIndex = 18
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Navy
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label3.Location = New System.Drawing.Point(159, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(3, 40)
        Me.Label3.TabIndex = 17
        '
        'pcrLiveDot
        '
        Me.pcrLiveDot.Location = New System.Drawing.Point(119, 54)
        Me.pcrLiveDot.Name = "pcrLiveDot"
        Me.pcrLiveDot.Size = New System.Drawing.Size(16, 16)
        Me.pcrLiveDot.TabIndex = 16
        Me.pcrLiveDot.TabStop = False
        '
        'chkSlides
        '
        Me.chkSlides.AutoSize = True
        Me.chkSlides.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSlides.Location = New System.Drawing.Point(16, 15)
        Me.chkSlides.Name = "chkSlides"
        Me.chkSlides.Size = New System.Drawing.Size(89, 32)
        Me.chkSlides.TabIndex = 14
        Me.chkSlides.Text = "Slides"
        Me.chkSlides.UseVisualStyleBackColor = True
        '
        'chkAudio
        '
        Me.chkAudio.AutoSize = True
        Me.chkAudio.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAudio.Location = New System.Drawing.Point(16, 44)
        Me.chkAudio.Name = "chkAudio"
        Me.chkAudio.Size = New System.Drawing.Size(90, 32)
        Me.chkAudio.TabIndex = 13
        Me.chkAudio.Text = "Audio"
        Me.chkAudio.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(573, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 25)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Slide Counter"
        '
        'lblTimer
        '
        Me.lblTimer.AutoSize = True
        Me.lblTimer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTimer.Font = New System.Drawing.Font("Segoe UI", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTimer.Location = New System.Drawing.Point(418, 26)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(125, 34)
        Me.lblTimer.TabIndex = 9
        Me.lblTimer.Text = "hh:mm:ss"
        '
        'lblCounter
        '
        Me.lblCounter.AutoSize = True
        Me.lblCounter.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblCounter.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCounter.Location = New System.Drawing.Point(706, 22)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(49, 40)
        Me.lblCounter.TabIndex = 8
        Me.lblCounter.Text = "00"
        '
        'tmrCapture
        '
        Me.tmrCapture.Interval = 500
        '
        'ToolTip1
        '
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.OwnerDraw = True
        Me.ToolTip1.ShowAlways = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(839, 162)
        Me.Controls.Add(Me.pnlFolder)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Slide Recorder"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.pcrLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFolder.ResumeLayout(False)
        Me.pnlFolder.PerformLayout()
        CType(Me.pcrLiveDot, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pnlFolder As System.Windows.Forms.Panel
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents tmrCapture As System.Windows.Forms.Timer
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblTimer As System.Windows.Forms.Label
    Friend WithEvents lblCounter As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents chkSlides As System.Windows.Forms.CheckBox
    Friend WithEvents chkAudio As System.Windows.Forms.CheckBox
    Friend WithEvents pcrLiveDot As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents pcrLogo As System.Windows.Forms.PictureBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents btnStop As System.Windows.Forms.Button
    Friend WithEvents btnPlay As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtFolderName As System.Windows.Forms.TextBox

End Class
