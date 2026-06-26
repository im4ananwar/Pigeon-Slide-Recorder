Imports System.Drawing
Imports System.Windows.Forms

Public Class frmSnippingOverlay
    Private startPoint As Point
    Private endPoint As Point
    Private isSelecting As Boolean = False

    Public Property SelectedRectangle As Rectangle

    ' Windows API to make the form click-through
    Private Const GWL_EXSTYLE As Integer = -20
    Private Const WS_EX_TRANSPARENT As Integer = &H20

    <System.Runtime.InteropServices.DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function GetWindowLong(ByVal hWnd As IntPtr, ByVal nIndex As Integer) As Integer
    End Function

    <System.Runtime.InteropServices.DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function SetWindowLong(ByVal hWnd As IntPtr, ByVal nIndex As Integer, ByVal dwNewLong As Integer) As Integer
    End Function

    Public Sub New()
        InitializeComponent()
        Me.DoubleBuffered = True

        Me.FormBorderStyle = FormBorderStyle.None
        Me.WindowState = FormWindowState.Maximized
        Me.TopMost = True

        ' Initial dark tint for selection mode
        Me.BackColor = Color.Black
        Me.Opacity = 0.45
    End Sub

    ' Call this when recording starts to keep the red box visible but pass clicks to the video
    Public Sub LockAndMakeClickThrough()
        Me.Opacity = 1.0
        Me.BackColor = Color.LimeGreen
        Me.TransparencyKey = Color.LimeGreen

        Dim extendedStyle As Integer = GetWindowLong(Me.Handle, GWL_EXSTYLE)
        SetWindowLong(Me.Handle, GWL_EXSTYLE, extendedStyle Or WS_EX_TRANSPARENT)

        Me.Invalidate()
    End Sub

    Private Sub frmSnippingOverlay_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles Me.MouseDown
        If e.Button = MouseButtons.Left Then
            isSelecting = True
            startPoint = e.Location
            endPoint = e.Location
        End If
    End Sub

    Private Sub frmSnippingOverlay_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs) Handles Me.MouseMove
        If isSelecting Then
            endPoint = e.Location
            Me.Invalidate()
        End If
    End Sub

    Private Sub frmSnippingOverlay_MouseUp(ByVal sender As Object, ByVal e As MouseEventArgs) Handles Me.MouseUp
        If isSelecting Then
            isSelecting = False
            SelectedRectangle = GetSelectionRectangle()
            Me.Invalidate()

            Dim safeLocation As Point = GetSafeFormLocation(SelectedRectangle, frmMain.Size)

            frmMain.Location = safeLocation
            frmMain.Opacity = 1
            frmMain.btnPlay.Visible = True
            frmMain.TopMost = True
            frmMain.Focus()
        End If
    End Sub

    Private Sub frmSnippingOverlay_Paint(ByVal sender As Object, ByVal e As PaintEventArgs) Handles Me.Paint
        Dim currentRect As Rectangle = If(isSelecting, GetSelectionRectangle(), SelectedRectangle)
        If Not frmMain.ShouldShowBlinkBorder Then Exit Sub
        ' If recording is active (using transparency key)
        If Me.TransparencyKey = Color.LimeGreen Then
            ' Draw only the red border, leaving everything else 100% transparent/clear
            If currentRect.Width > 0 AndAlso currentRect.Height > 0 Then
                Using pen As New Pen(Color.Red, 2)
                    e.Graphics.DrawRectangle(pen, currentRect)
                End Using
            End If
        Else
            ' Normal selecting mode: just draw the tracking border over the translucent dark window
            If currentRect.Width > 0 AndAlso currentRect.Height > 0 Then
                Using pen As New Pen(Color.Red, 2)
                    e.Graphics.DrawRectangle(pen, currentRect)
                End Using
            End If
        End If
    End Sub

    Private Function GetSelectionRectangle() As Rectangle
        Dim x As Integer = Math.Min(startPoint.X, endPoint.X)
        Dim y As Integer = Math.Min(startPoint.Y, endPoint.Y)
        Dim width As Integer = Math.Abs(startPoint.X - endPoint.X)
        Dim height As Integer = Math.Abs(startPoint.Y - endPoint.Y)
        Return New Rectangle(x, y, width, height)
    End Function

    Private Function GetSafeFormLocation(ByVal selection As Rectangle, ByVal formSize As Size) As Point
        Dim screenBounds As Rectangle = Screen.PrimaryScreen.Bounds
        Dim x As Integer = 50
        Dim y As Integer = 50

        If selection.Bottom + formSize.Height + 20 < screenBounds.Bottom Then
            x = selection.Left
            y = selection.Bottom + 20
        ElseIf selection.Right + formSize.Width + 20 < screenBounds.Right Then
            x = selection.Right + 20
            y = selection.Top
        ElseIf selection.Top - formSize.Height - 20 > screenBounds.Top Then
            x = selection.Left
            y = selection.Top - formSize.Height - 20
        ElseIf selection.Left - formSize.Width - 20 > screenBounds.Left Then
            x = selection.Left - formSize.Width - 20
            y = selection.Top
        End If
        Return New Point(x, y)
    End Function
End Class