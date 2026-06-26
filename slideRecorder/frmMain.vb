Imports NAudio.Wave
Imports Microsoft.Office.Interop.PowerPoint
Imports Microsoft.Office.Core
Imports System.IO

Public Class frmMain

#Region "DPI Awareness API"
    <System.Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function SetProcessDPIAware() As Boolean
    End Function
    ' API to create a geometric rounded-rectangle layout region
    <System.Runtime.InteropServices.DllImport("gdi32.dll", EntryPoint:="CreateRoundRectRgn")>
    Private Shared Function CreateRoundRectRgn(
        ByVal nLeftRect As Integer,
        ByVal nTopRect As Integer,
        ByVal nRightRect As Integer,
        ByVal nBottomRect As Integer,
        ByVal nWidthEllipse As Integer,
        ByVal nHeightEllipse As Integer
    ) As IntPtr
    End Function
#End Region

    Private isPaused As Boolean = False
    Private audioRecorder As WasapiLoopbackCapture = Nothing
    Private audioWriter As WaveFileWriter = Nothing
    Private audioFileName As String = ""
    Private isBlinkOn As Boolean = True
    Private isDragging As Boolean = False
    Private mouseOffset As System.Drawing.Point

    ' Tracks if the recording session is currently active
    Private isRecording As Boolean = False
    Private sessionFolderPath As String = ""
    ' Tracks elapsed time
    Private totalSeconds As Integer = 0
    Private WithEvents tmrClock As New Timer()

    ' Image tracking to detect slide changes
    Private lastSlideSnap As Bitmap = Nothing
    Private changeDetectedTime As DateTime? = Nothing
    Private pixelChangeThreshold As Double = 0.05
    Private backgroundCanvas As frmSnippingOverlay = Nothing


    Private Sub frmMain_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        ' Check if the Escape key was pressed and that we are NOT currently recording
        If e.KeyCode = Keys.Escape AndAlso Not isRecording Then

            ' If an overlay canvas exists, close it cleanly
            If backgroundCanvas IsNot Nothing AndAlso Not backgroundCanvas.IsDisposed Then
                backgroundCanvas.Close()
                backgroundCanvas = Nothing

                ' Reset your UI elements to their baseline states
                lblCounter.Text = "0"
                lblTimer.Text = "00:00:00"

                ' Hide the operation control buttons again until a new area is added
                btnPlay.Enabled = False
                btnStop.Enabled = False

                ' Explicitly ensure your background baseline track clip is disposed
                If lastSlideSnap IsNot Nothing Then
                    lastSlideSnap.Dispose()
                    lastSlideSnap = Nothing
                End If

                ' Suppress further handling of the key so it doesn't trigger system beeps
                e.Handled = True
                e.SuppressKeyPress = True
            End If
        End If
    End Sub
    ' Tells Windows how much window space our larger font needs
    ' Tells Windows how much window space our larger font needs
    ' Tells Windows how much window space our larger font needs

    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SetProcessDPIAware()
        If Not String.IsNullOrEmpty(My.Settings.LastFolderPath) AndAlso System.IO.Directory.Exists(My.Settings.LastFolderPath) Then
            txtFolderName.Text = My.Settings.LastFolderPath
        Else
            txtFolderName.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
        End If

        ToolTip1.SetToolTip(btnBrowse, "Browse and select the primary directory where your recording folders will be saved.")
        ToolTip1.SetToolTip(btnAdd, "Select custom screen recording area boundary canvas.")
        ToolTip1.SetToolTip(btnPlay, "Start recording session / Pause active recording state.")
        ToolTip1.SetToolTip(btnStop, "Stop current recording session and generate PowerPoint file deck instantly.")
        ToolTip1.SetToolTip(btnExit, "Exit application safely.")
        ToolTip1.SetToolTip(chkSlides, "Toggle automatic slide presentation capture functionality.")
        ToolTip1.SetToolTip(chkAudio, "Toggle background sound card loopback stream capture processing.")
        ToolTip1.SetToolTip(pcrLiveDot, "Recording status indicator tracking sound card activity stream loops.")
        ToolTip1.SetToolTip(pcrLogo, "View legal product information metadata and about application metrics documentation.")

        pcrLiveDot.Visible = False
        lblTimer.Text = "00:00:00"
        lblCounter.Text = "0"
        chkSlides.Checked = True
        chkAudio.Checked = True

        ' Setup the clock timer interval to 1 second
        tmrClock.Interval = 1000

        ' Hide layout control assets until an area has been set up
        btnPlay.Enabled = False
        btnStop.Enabled = False
        chkAudio.Enabled = True
        chkSlides.Enabled = True
        ' Apply rounded corners (Change 25, 25 to alter corner roundness intensity)
        Me.FormBorderStyle = FormBorderStyle.None ' Ensures no default Windows border interferes
        Me.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Me.Width, Me.Height, 25, 25))
    End Sub

    ' 1. Updates the 00:00:00 text display every second
    Private Sub tmrClock_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles tmrClock.Tick
        totalSeconds += 1
        Dim span As TimeSpan = TimeSpan.FromSeconds(totalSeconds)
        lblTimer.Text = span.ToString("hh\:mm\:ss")

        If isRecording AndAlso Not isPaused Then
            ' Toggle our global blink state variable (True -> False -> True)
            isBlinkOn = Not isBlinkOn

            ' Blink selection boundary overlay
            If backgroundCanvas IsNot Nothing AndAlso Not backgroundCanvas.IsDisposed Then
                backgroundCanvas.Invalidate()
            End If

            ' Blink structural audio tracking component dot
            If chkAudio.Checked Then
                pcrLiveDot.Visible = isBlinkOn
            Else
                pcrLiveDot.Visible = False
            End If
        End If
    End Sub

    ' 2. Runs every 500ms to scan for slide transitions in the selected area
    Private Sub tmrCapture_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles tmrCapture.Tick
        If Not chkSlides.Checked Then Exit Sub
        If backgroundCanvas Is Nothing OrElse lastSlideSnap Is Nothing Then Exit Sub

        Dim rect As Rectangle = backgroundCanvas.SelectedRectangle

        ' Take a quick screenshot of the selected region right now
        Dim currentSnap As New Bitmap(rect.Width, rect.Height)
        Using g As Graphics = Graphics.FromImage(currentSnap)
            g.CopyFromScreen(rect.Left, rect.Top, 0, 0, rect.Size)
        End Using

        ' Check if this snapshot looks different from our saved baseline slide
        If CompareImages(lastSlideSnap, currentSnap) > pixelChangeThreshold Then
            If Not changeDetectedTime.HasValue Then
                ' Start a 2-second countdown timer right now to bypass transition graphics
                changeDetectedTime = DateTime.Now
            ElseIf (DateTime.Now - changeDetectedTime.Value).TotalSeconds >= 2.0 Then
                ' 2 seconds have successfully passed; save cleanly
                currentSnap.Dispose()
                CaptureAndSaveSlide()
                changeDetectedTime = Nothing
            End If
        Else
            changeDetectedTime = Nothing
        End If

        If currentSnap IsNot Nothing Then currentSnap.Dispose()
    End Sub

    ' 3. Core Helper: Snaps the crop window, writes it to disk, and increments counter
    Private Sub CaptureAndSaveSlide()
        Dim rect As Rectangle = backgroundCanvas.SelectedRectangle

        ' Hide the main form completely so it doesn't get caught in the saved PNG
        Me.Opacity = 0
        System.Threading.Thread.Sleep(50)

        Dim newSlide As New Bitmap(rect.Width, rect.Height)
        Using g As Graphics = Graphics.FromImage(newSlide)
            g.CopyFromScreen(rect.X, rect.Y, 0, 0, rect.Size)
        End Using

        Me.Opacity = 1

        If lastSlideSnap IsNot Nothing Then lastSlideSnap.Dispose()
        lastSlideSnap = CType(newSlide.Clone(), Bitmap)

        Dim currentCount As Integer = Integer.Parse(lblCounter.Text) + 1
        lblCounter.Text = currentCount.ToString()

        Dim fileName As String = "Slide_" & currentCount.ToString() & ".png"
        Dim destinationPath As String = System.IO.Path.Combine(sessionFolderPath, fileName)
        newSlide.Save(destinationPath, System.Drawing.Imaging.ImageFormat.Png)

        newSlide.Dispose()
    End Sub

    ' 4. Core Helper: Fast Image Comparison Routine
    Private Function CompareImages(ByVal bmp1 As Bitmap, ByVal bmp2 As Bitmap) As Double
        Dim changedPixels As Integer = 0
        Dim stepX As Integer = Math.Max(1, bmp1.Width \ 20)
        Dim stepY As Integer = Math.Max(1, bmp1.Height \ 20)
        Dim samplePoints As Integer = 0

        For x As Integer = 0 To bmp1.Width - 1 Step stepX
            For y As Integer = 0 To bmp1.Height - 1 Step stepY
                samplePoints += 1
                Dim c1 As Color = bmp1.GetPixel(x, y)
                Dim c2 As Color = bmp2.GetPixel(x, y)

                If Math.Abs(CInt(c1.R) - c2.R) > 20 OrElse Math.Abs(CInt(c1.G) - c2.G) > 20 OrElse Math.Abs(CInt(c1.B) - c2.B) > 20 Then
                    changedPixels += 1
                End If
            Next
        Next

        Return changedPixels / samplePoints
    End Function

    Private Sub OnAudioDataAvailable(ByVal sender As Object, ByVal e As WaveInEventArgs)
        If audioWriter IsNot Nothing AndAlso Not isPaused Then
            audioWriter.Write(e.Buffer, 0, e.BytesRecorded)
        End If
    End Sub




    ' --- HANDLES TOGGLE STATE FOR PLAY AND PAUSE ---

    ' --- HANDLES EXCLUSIVE ACTION FOR THE STOP LOGIC CONTEXT TRACK ---

    Private Sub pcrLiveDot_Paint(ByVal sender As Object, ByVal e As PaintEventArgs) Handles pcrLiveDot.Paint
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias
        Using redBrush As New SolidBrush(Color.Red)
            e.Graphics.FillEllipse(redBrush, 0, 0, pcrLiveDot.Width - 1, pcrLiveDot.Height - 1)
        End Using
    End Sub

    Public ReadOnly Property ShouldShowBlinkBorder() As Boolean
        Get
            If Not isRecording Then Return True
            Return isBlinkOn
        End Get
    End Property


#Region "Form Movement Logic"
    Private Sub pnlHeader_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pnlHeader.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            mouseOffset = New System.Drawing.Point(-e.X, -e.Y)
        End If
    End Sub

    Private Sub pnlHeader_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pnlHeader.MouseMove
        If isDragging Then
            Dim mousePos As System.Drawing.Point = Control.MousePosition
            mousePos.Offset(mouseOffset.X, mouseOffset.Y)
            Me.Location = mousePos
        End If
    End Sub

    Private Sub pnlHeader_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pnlHeader.MouseUp
        If e.Button = MouseButtons.Left Then
            isDragging = False
        End If
    End Sub

    Private Sub pnlFolder_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pnlFolder.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            mouseOffset = New System.Drawing.Point(-e.X, -e.Y)
        End If
    End Sub

    Private Sub pnlFolder_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pnlFolder.MouseMove
        If isDragging Then
            Dim mousePos As System.Drawing.Point = Control.MousePosition
            mousePos.Offset(mouseOffset.X, mouseOffset.Y)
            Me.Location = mousePos
        End If
    End Sub

    Private Sub pnlFolder_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pnlFolder.MouseUp
        If e.Button = MouseButtons.Left Then
            isDragging = False
        End If
    End Sub
#End Region

    Private Sub chkSlides_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSlides.CheckedChanged
        check_chb()
    End Sub

    Private Sub chkAudio_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAudio.CheckedChanged
        check_chb()
    End Sub

    Private Sub check_chb()
        If chkSlides.Checked Then
            If chkAudio.Checked Then
                btnAdd.Enabled = True
                btnPlay.Enabled = False
            End If
        Else
            If chkAudio.Checked Then
                btnAdd.Enabled = False
                btnPlay.Enabled = True
            End If
        End If
    End Sub

    Private Sub CreatePowerPointFromImages()
        Try
            If String.IsNullOrEmpty(sessionFolderPath) OrElse Not Directory.Exists(sessionFolderPath) Then
                MessageBox.Show("The target folder does not exist: " & sessionFolderPath, "Slide Recorder Error")
                Return
            End If

            Dim timestamp As String = DateTime.Now.ToString("yyyy-MM-dd_HHmm")
            Dim pptFileName As String = Path.Combine(sessionFolderPath, "Presentation(" & timestamp & ").pptx")

            Dim allFiles() As String = Directory.GetFiles(sessionFolderPath)
            Dim imageList As New List(Of String)()

            For Each fileInFolder As String In allFiles
                Dim ext As String = Path.GetExtension(fileInFolder).ToLower()
                If ext = ".png" OrElse ext = ".jpg" OrElse ext = ".jpeg" Then
                    imageList.Add(fileInFolder)
                End If
            Next

            If imageList.Count = 0 Then
                MessageBox.Show("No recorded images (.png or .jpg) were found inside: " & vbCrLf & sessionFolderPath, "Slide Recorder")
                Return
            End If

            Dim pptApp As Microsoft.Office.Interop.PowerPoint.Application = New Microsoft.Office.Interop.PowerPoint.Application()
            Dim pptPresentations As Presentations = pptApp.Presentations
            Dim pptPresentation As Presentation = pptPresentations.Add(MsoTriState.msoFalse)

            For Each imgPath As String In imageList
                Dim slideIndex As Integer = pptPresentation.Slides.Count + 1
                Dim slide As Slide = pptPresentation.Slides.Add(slideIndex, PpSlideLayout.ppLayoutBlank)
                Dim shape As Microsoft.Office.Interop.PowerPoint.Shape = _
                    slide.Shapes.AddPicture(imgPath, MsoTriState.msoFalse, MsoTriState.msoTrue, 0, 0, -1, -1)

                shape.LockAspectRatio = MsoTriState.msoTrue
                shape.Height = pptPresentation.PageSetup.SlideHeight
                shape.Left = (pptPresentation.PageSetup.SlideWidth - shape.Width) / 2
            Next

            pptPresentation.SaveAs(pptFileName)
            pptPresentation.Close()
            pptApp.Quit()

            System.Runtime.InteropServices.Marshal.ReleaseComObject(pptPresentation)
            System.Runtime.InteropServices.Marshal.ReleaseComObject(pptApp)

            For Each imgPath As String In imageList
                If File.Exists(imgPath) Then
                    File.Delete(imgPath)
                End If
            Next

            MessageBox.Show("PowerPoint Presentation Generated !!!" & vbCrLf & Path.GetFileName(pptFileName), "Screen Recorder Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If System.IO.Directory.Exists(sessionFolderPath) Then
                Try
                    Process.Start("explorer.exe", sessionFolderPath)
                Catch ex As Exception
                    MessageBox.Show("Recording stopped. Saved to: " & sessionFolderPath, "SLIDERECORDER", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("System processing error while building presentation: " & vbCrLf & ex.Message, "Screen Automation Error")
        End Try
    End Sub

    Private Sub pcrLogo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pcrLogo.Click
        Using aboutBox As New frmAbout()
            aboutBox.ShowDialog(Me)
        End Using
    End Sub


    Private Sub btnAdd_Click(sender As System.Object, e As System.EventArgs) Handles btnAdd.Click
        btnPlay.ImageIndex = 4

        If backgroundCanvas IsNot Nothing AndAlso Not backgroundCanvas.IsDisposed Then
            backgroundCanvas.Close()
        End If

        backgroundCanvas = New frmSnippingOverlay()
        backgroundCanvas.Show()
        btnPlay.Enabled = True
        btnStop.Enabled = False
    End Sub


    Private Sub btnBrowse_Click(sender As System.Object, e As System.EventArgs) Handles btnBrowse.Click
        If Not chkSlides.Checked AndAlso Not chkAudio.Checked Then
            MessageBox.Show("Please select at least one recording option (Slides or Audio)!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Using folderDialog As New FolderBrowserDialog()
            If System.IO.Directory.Exists(txtFolderName.Text) Then
                folderDialog.SelectedPath = txtFolderName.Text
            End If

            If folderDialog.ShowDialog() = DialogResult.OK Then
                txtFolderName.Text = folderDialog.SelectedPath
                My.Settings.LastFolderPath = folderDialog.SelectedPath
                My.Settings.Save()
            End If
        End Using
    End Sub


    Private Sub btnExit_Click(sender As System.Object, e As System.EventArgs) Handles btnExit.Click
        If isRecording Then
            ' Trigger the new stop logic container safely to process outstanding data streams
            btnStop_Click(btnStop, New EventArgs())
        End If

        If backgroundCanvas IsNot Nothing AndAlso Not backgroundCanvas.IsDisposed Then
            backgroundCanvas.Close()
            backgroundCanvas = Nothing
        End If

        Me.Close()
    End Sub


    Private Sub btnPlay_Click(sender As System.Object, e As System.EventArgs) Handles btnPlay.Click
        If Not chkSlides.Checked AndAlso Not chkAudio.Checked Then
            MessageBox.Show("Please select at least one recording option (Slides or Audio)!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If backgroundCanvas IsNot Nothing AndAlso backgroundCanvas.SelectedRectangle.Width = 0 Then
            MessageBox.Show("Please select an area using the '+' button first!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        btnAdd.Enabled = False
        btnStop.Enabled = True
        chkAudio.Enabled = False
        chkSlides.Enabled = False
        btnBrowse.Enabled = False
        btnExit.Enabled = False
        If Not isRecording Then
            ' --- INITIAL DEVICE & PATH INITIALIZATION (START FROM SCRATCH) ---
            isRecording = True
            isPaused = False

            btnPlay.ImageIndex = 2

            If backgroundCanvas IsNot Nothing Then
                backgroundCanvas.LockAndMakeClickThrough()
            End If

            Dim folderTimestamp As String = DateTime.Now.ToString("yyyy.MM.dd_HH.mm")
            Dim folderName As String = "Slides_" & folderTimestamp
            sessionFolderPath = System.IO.Path.Combine(txtFolderName.Text, folderName)

            If Not System.IO.Directory.Exists(sessionFolderPath) Then
                System.IO.Directory.CreateDirectory(sessionFolderPath)
            End If

            If chkAudio.Checked Then
                Try
                    audioRecorder = New WasapiLoopbackCapture()
                    audioFileName = System.IO.Path.Combine(sessionFolderPath, "SessionAudio.wav")
                    audioWriter = New WaveFileWriter(audioFileName, audioRecorder.WaveFormat)

                    AddHandler audioRecorder.DataAvailable, AddressOf OnAudioDataAvailable
                    audioRecorder.StartRecording()
                Catch ex As Exception
                    MessageBox.Show("Could not initialize audio device: " & ex.Message, "Audio Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If

            totalSeconds = 0
            lblTimer.Text = "00:00:00"
            lblCounter.Text = "0"
            lblTimer.ForeColor = SystemColors.ControlText
            changeDetectedTime = Nothing

            If chkSlides.Checked Then
                CaptureAndSaveSlide()
            End If

            tmrClock.Start()
            tmrCapture.Start()

        Else
            ' --- TOGGLE CURRENT OPERATION SYSTEM RUNNING STATE (PLAY / PAUSE) ---
            If Not isPaused Then
                ' --- ACTIVATE PAUSE METRIC MODE ---
                isPaused = True
                btnPlay.ImageIndex = 4
                pcrLiveDot.Visible = True ' Freezes red status dot explicitly on screen

                tmrClock.Stop()
                tmrCapture.Stop()
                lblTimer.ForeColor = Color.Gray
            Else
                ' --- RESUME ACTIVE OPERATION MODE ---
                isPaused = False
                btnPlay.ImageIndex = 2

                tmrClock.Start()
                tmrCapture.Start()
                lblTimer.ForeColor = SystemColors.ControlText
            End If
        End If
    End Sub


    Private Sub btnStop_Click(sender As System.Object, e As System.EventArgs) Handles btnStop.Click
        If Not isRecording Then Exit Sub

        ' Clean up metrics
        isRecording = False
        isPaused = False
        pcrLiveDot.Visible = False
        btnPlay.Enabled = False
        btnAdd.Enabled = True
        btnBrowse.Enabled = True
        chkAudio.Enabled = True
        chkSlides.Enabled = True
        btnExit.Enabled = True
        lblTimer.ForeColor = SystemColors.ControlText
        btnStop.Enabled = False
        tmrClock.Stop()
        tmrCapture.Stop()

        If audioRecorder IsNot Nothing Then
            audioRecorder.StopRecording()
            RemoveHandler audioRecorder.DataAvailable, AddressOf OnAudioDataAvailable
            audioRecorder.Dispose()
            audioRecorder = Nothing
        End If

        If audioWriter IsNot Nothing Then
            audioWriter.Close()
            audioWriter.Dispose()
            audioWriter = Nothing
        End If

        If backgroundCanvas IsNot Nothing Then
            backgroundCanvas.Close()
            backgroundCanvas = Nothing
        End If

        If lastSlideSnap IsNot Nothing Then
            lastSlideSnap.Dispose()
            lastSlideSnap = Nothing
        End If

        CreatePowerPointFromImages()
    End Sub

End Class