Public Class Form1

    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        AxWindowsMediaPlayer1.Visible = False
        AxWindowsMediaPlayer1.URL = filename1
        AxWindowsMediaPlayer1.settings.setMode("loop", True)
        AxWindowsMediaPlayer1.Ctlcontrols.play()
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Me.Hide()
        AxWindowsMediaPlayer1.Ctlcontrols.stop()
        Form2.Show()

    End Sub
End Class

