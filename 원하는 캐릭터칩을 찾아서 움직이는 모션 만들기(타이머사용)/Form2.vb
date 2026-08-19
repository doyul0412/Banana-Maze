Public Class Form2
    Dim filename2 As String = My.Application.Info.DirectoryPath & "\sound\1.wav"
    Private Sub Form2_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        ResetAnimationCounters()

        If e.KeyCode = Keys.Left Then
            Dir = 3
            a = 1
            PictureBox1.Image = PictureBox7.Image
            Timer1.Enabled = True

        ElseIf e.KeyCode = Keys.Right Then
            Dir = 4
            d = 1
            PictureBox1.Image = PictureBox9.Image
            Timer1.Enabled = True

        ElseIf e.KeyCode = Keys.Up Then
            Dir = 2
            w = 1
            PictureBox1.Image = PictureBox5.Image
            Timer1.Enabled = True

        ElseIf e.KeyCode = Keys.Down Then
            Dir = 1
            s = 1
            PictureBox1.Image = PictureBox2.Image
            Timer1.Enabled = True
        End If

    End Sub

    Private Sub ResetAnimationCounters()
        s = 0
        w = 0
        a = 0
        d = 0
    End Sub
    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick


        If Dir = 1 Then
            s += 1

            If s = 1 Then
                PictureBox1.Image = PictureBox2.Image
            ElseIf s = 2 Then
                PictureBox1.Image = PictureBox4.Image
                s = 0
            End If

        ElseIf Dir = 2 Then
            w += 1

            If w = 1 Then
                PictureBox1.Image = PictureBox5.Image
            ElseIf w = 2 Then
                PictureBox1.Image = PictureBox6.Image
                w = 0
            End If

        ElseIf Dir = 3 Then
            a += 1

            If a = 1 Then
                PictureBox1.Image = PictureBox7.Image
            ElseIf a = 2 Then
                PictureBox1.Image = PictureBox11.Image
            ElseIf a = 3 Then
                PictureBox1.Image = PictureBox8.Image
            ElseIf a = 4 Then
                PictureBox1.Image = PictureBox11.Image
                a = 0
            End If

        ElseIf Dir = 4 Then
            d += 1

            If d = 1 Then
                PictureBox1.Image = PictureBox9.Image
            ElseIf d = 2 Then
                PictureBox1.Image = PictureBox12.Image
            ElseIf d = 3 Then
                PictureBox1.Image = PictureBox10.Image
            ElseIf d = 4 Then
                PictureBox1.Image = PictureBox12.Image
                d = 0
            End If

        End If
    End Sub


    Private Sub Form2_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

        If e.KeyCode = Keys.Left AndAlso Dir = 3 Then
            PictureBox1.Image = PictureBox11.Image
            Timer1.Enabled = False
            a = 0
        ElseIf e.KeyCode = Keys.Right AndAlso Dir = 4 Then
            PictureBox1.Image = PictureBox12.Image
            Timer1.Enabled = False
            d = 0
        ElseIf e.KeyCode = Keys.Up AndAlso Dir = 2 Then
            PictureBox1.Image = PictureBox13.Image
            Timer1.Enabled = False
            w = 0
        ElseIf e.KeyCode = Keys.Down AndAlso Dir = 1 Then
            PictureBox1.Image = PictureBox3.Image
            Timer1.Enabled = False
            s = 0
        End If

    End Sub

    Private Sub _Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        AxWindowsMediaPlayer4.Visible = False
        AxWindowsMediaPlayer4.URL = filename2
        AxWindowsMediaPlayer4.settings.setMode("loop", True)
        AxWindowsMediaPlayer4.Ctlcontrols.play()
        AxWindowsMediaPlayer2.Visible = False
        AxWindowsMediaPlayer2.URL = filename4
        AxWindowsMediaPlayer2.settings.setMode("loop", False)
        AxWindowsMediaPlayer3.Visible = False
        AxWindowsMediaPlayer3.URL = filename3
        AxWindowsMediaPlayer3.settings.setMode("loop", False)
        AxWindowsMediaPlayer5.Visible = False
        AxWindowsMediaPlayer5.URL = filename5
        AxWindowsMediaPlayer5.settings.setMode("loop", False)
        AxWindowsMediaPlayer1.Visible = False
        AxWindowsMediaPlayer1.URL = filename6
        AxWindowsMediaPlayer1.settings.setMode("loop", False)
        AxWindowsMediaPlayer2.Ctlcontrols.stop()
        AxWindowsMediaPlayer3.Ctlcontrols.stop()
        AxWindowsMediaPlayer5.Ctlcontrols.stop()
        AxWindowsMediaPlayer1.Ctlcontrols.stop()
        Banana.Top = 385
        PictureBox1.Image = PictureBox3.Image
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        Timer5.Enabled = True

        ghost1.BackColor = Color.Transparent

        ghost2.BackColor = Color.Transparent

        PictureBox2.Hide()
        PictureBox3.Hide()
        PictureBox4.Hide()
        PictureBox5.Hide()
        PictureBox6.Hide()
        PictureBox7.Hide()
        PictureBox11.Hide()
        PictureBox8.Hide()
        PictureBox9.Hide()
        PictureBox10.Hide()
        PictureBox12.Hide()
        PictureBox13.Hide()
        PictureBox1.BackColor = Color.Transparent
        ghost1.Visible = True

        Timer2.Interval = rnd.Next(800, 3000)
        Timer2.Start()

        ghost1.Top = 366
        ghost1.Left = 125

        ghost2.Top = 125
        ghost2.Left = 30

        Timer3.Interval = 1
        Timer3.Start()
        hp.Image = hp5.Image()
        hphp = 6

    End Sub


    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vkey As Int32) As Short

    Private Sub Timer5_Tick(sender As Object, e As EventArgs) Handles Timer5.Tick

        If isStunned Then Exit Sub

        If (GetAsyncKeyState(Keys.Left) And &H8000) <> 0 Then
            oldX = PictureBox1.Left
            oldY = PictureBox1.Top
            Dir = 3
            PictureBox1.Left -= 5
            CheckCollision()

        ElseIf (GetAsyncKeyState(Keys.Right) And &H8000) <> 0 Then
            oldX = PictureBox1.Left
            oldY = PictureBox1.Top
            Dir = 4
            PictureBox1.Left += 5
            CheckCollision()

        ElseIf (GetAsyncKeyState(Keys.Up) And &H8000) <> 0 Then
            oldX = PictureBox1.Left
            oldY = PictureBox1.Top
            Dir = 2
            PictureBox1.Top -= 5
            CheckCollision()

        ElseIf (GetAsyncKeyState(Keys.Down) And &H8000) <> 0 Then
            oldX = PictureBox1.Left
            oldY = PictureBox1.Top
            Dir = 1
            PictureBox1.Top += 5
            CheckCollision()

        End If

    End Sub

    Private Sub start_pos(ByVal a As Object, ByVal b As Object)

        If a.Bounds.IntersectsWith(b.Bounds) Then

            isStunned = True
            Timer6.Start()

            AxWindowsMediaPlayer3.Ctlcontrols.play()

            PictureBox1.Top = 39
            PictureBox1.Left = 33

            If hphp = 6 Then
                hp.Image = hp4.Image
                hphp = 5

            ElseIf hphp = 5 Then
                hp.Image = hp3.Image
                hphp = 4

            ElseIf hphp = 4 Then
                hp.Image = hp2.Image
                hphp = 3

            ElseIf hphp = 3 Then
                hp.Image = hp1.Image
                hphp = 2

            ElseIf hphp = 2 Then
                hp.Image = hp0.Image
                AxWindowsMediaPlayer2.Ctlcontrols.play()
                MsgBox("Game over")
                End

            End If

        End If

    End Sub

    Private isCleared As Boolean = False

    Private Sub Endbox3(ByVal a As Object, ByVal b As Object)
        If isCleared Then Exit Sub

        If a.Bounds.IntersectsWith(b.Bounds) Then
            isCleared = True
            Timer5.Enabled = False
            AxWindowsMediaPlayer1.Ctlcontrols.play()
            MsgBox("stage1 clear")
            Me.Close()
            Form3.Show()
        End If
    End Sub

    Private Sub CheckCollision()

        WallCollision(PictureBox1, Deathblock1)
        WallCollision(PictureBox1, Deathblock2)
        WallCollision(PictureBox1, Deathblock3)
        WallCollision(PictureBox1, Deathblock4)
        WallCollision(PictureBox1, Deathblock5)
        WallCollision(PictureBox1, Deathblock6)
        WallCollision(PictureBox1, Deathblock8)
        WallCollision(PictureBox1, Deathblock9)
        WallCollision(PictureBox1, Deathblock10)
        WallCollision(PictureBox1, Deathblock11)
        WallCollision(PictureBox1, Deathblock12)
        WallCollision(PictureBox1, Deathblock13)
        WallCollision(PictureBox1, Deathblock14)
        WallCollision(PictureBox1, Deathblock15)
        WallCollision(PictureBox1, Deathblock16)
        WallCollision(PictureBox1, Deathblock17)
        WallCollision(PictureBox1, Deathblock18)
        WallCollision(PictureBox1, Deathblock19)
        WallCollision(PictureBox1, Deathblock20)
        WallCollision(PictureBox1, Deathblock21)
        WallCollision(PictureBox1, Deathblock22)
        WallCollision(PictureBox1, Deathblock23)
        WallCollision(PictureBox1, Deathblock24)
        WallCollision(PictureBox1, Deathblock25)
        WallCollision(PictureBox1, Deathblock27)
        WallCollision(PictureBox1, Deathblock28)
        WallCollision(PictureBox1, Deathblock29)
        WallCollision(PictureBox1, Deathblock30)
        WallCollision(PictureBox1, Deathblock31)
        WallCollision(PictureBox1, Deathblock32)

        WallCollision(PictureBox1, wall1)
        WallCollision(PictureBox1, wall2)
        WallCollision(PictureBox1, wall3)

        start_pos(PictureBox1, ghost1)
        start_pos(PictureBox1, ghost2)

        Endbox3(PictureBox1, ENDBOX)

        If PictureBox1.Bounds.IntersectsWith(bananabox.Bounds) Then
            PictureBox1.Left = oldX
            PictureBox1.Top = oldY
            PictureBox1.Left -= 10
            MsgBox("바나나를 먹고 다시 오세요!")
        End If
        If PictureBox1.Bounds.IntersectsWith(Banana.Bounds) Then
            bananabox.Hide()
            AxWindowsMediaPlayer5.Ctlcontrols.play()
            bananabox.Left = 600
            Banana.Hide()
            Banana.Top = 50
        End If


    End Sub
    Private Sub Timer2_Tick(sender As System.Object, e As System.EventArgs) Handles Timer2.Tick

        ghostVisible = Not ghostVisible
        ghost1.Visible = ghostVisible

        If Not ghostVisible Then

            Dim posIndex As Integer = rnd.Next(0, 2)

            ghost1.Left = ghostPositions(posIndex).X
            ghost1.Top = ghostPositions(posIndex).Y

        End If

        Timer2.Interval = rnd.Next(800, 3000)

    End Sub

    Private Sub Timer3_Tick(sender As System.Object, e As System.EventArgs) Handles Timer3.Tick

        ghost2.Left += ghost2Direction * ghost2Speed


        If ghost2.Left >= 734 Then
            ghost2.Left = 734
            ghost2Direction = -1
        End If


        If ghost2.Left <= 30 Then
            ghost2.Left = 30
            ghost2Direction = 1
        End If
    End Sub

    Private Sub Timer6_Tick(sender As Object, e As EventArgs) Handles Timer6.Tick

        Timer6.Stop()
        isStunned = False

    End Sub
    Private Sub WallCollision(ByVal a As Object, ByVal b As Object)

        If a.Bounds.IntersectsWith(b.Bounds) Then
            PictureBox1.Left = oldX
            PictureBox1.Top = oldY
        End If

    End Sub
End Class

