Public Class frmAbout

    Private Sub frmAbout_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        ' Set your app details dynamically
        Me.lblAppName.Text = "PEGION Slide Recorder v1.0"

        ' Add your formal copyright string
        Me.lblCopyright.Text = "© 2026 Slide Recorder. All rights reserved."

        ' Inject the introduction text with clean formatting
        Dim introText As New System.Text.StringBuilder()
        introText.AppendLine("Welcome to PEGION Slide Recorder")
        introText.AppendLine("========================================")
        introText.AppendLine("PEGION Slide Recorder is an intelligent desktop automation tool designed to seamlessly capture presentations, lectures, and live screen sessions. Built with a lightweight footprint and an intuitive interface, the application bridges the gap between raw screen capturing and instant document creation.")
        introText.AppendLine()
        introText.AppendLine("🚀 KEY FEATURES:")
        introText.AppendLine("• Smart Dynamic Sessioning: Automatically creates isolated, timestamped folders for every recording session to keep your workspace perfectly organized.")
        introText.AppendLine("• Intelligent Slide Capture: Captures crisp, high-quality images of your slides dynamically throughout the session.")
        introText.AppendLine("• Instant PowerPoint Automation: Generates a complete Microsoft PowerPoint (.pptx) presentation with a single click, automatically embedding and scaling your captured slides proportionally onto a clean, blank canvas layout.")
        introText.AppendLine("• Automatic Workspace Cleanup: Intelligently shreds temporary image files immediately after compiling your PowerPoint file, safely leaving your background audio tracks untouched.")
        introText.AppendLine("• Integrated File Explorer: Launches Windows Explorer instantly upon completion to reveal your finalized, ready-to-use presentation deck.")

        txtIntro.Text = introText.ToString()

        ' Unselect text box so text doesn't highlight on load
        txtIntro.Select(0, 0)
    End Sub

    Private Sub btnOK_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnOK.Click
        Me.Close()
    End Sub

End Class