Public Class Form5
    Dim filename2 As String = My.Application.Info.DirectoryPath & "\sound\win.mp3"

    Private Sub Form5_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        AxWindowsMediaPlayer1.Visible = False
        AxWindowsMediaPlayer1.URL = filename2
        AxWindowsMediaPlayer1.settings.setMode("loop", False)
        AxWindowsMediaPlayer1.Ctlcontrols.play()
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        End
    End Sub
End Class