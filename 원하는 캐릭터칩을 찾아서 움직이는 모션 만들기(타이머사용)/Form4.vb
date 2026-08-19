Public Class Form4
    Dim dd As Integer
    Dim 가시 As Integer
    Dim filename2 As String = My.Application.Info.DirectoryPath & "\sound\3.wav"
    Private Sub Form4_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Timer2.Enabled = True
        PictureBox1.BackColor = Color.Transparent
        Me.KeyPreview = True
        Timer3.Enabled = True
        If hphp = 6 Then
            hp.Image = hp5.Image
        ElseIf hphp = 5 Then
            hp.Image = hp4.Image
        ElseIf hphp = 4 Then
            hp.Image = hp3.Image
        ElseIf hphp = 3 Then
            hp.Image = hp2.Image
        ElseIf hphp = 2 Then
            hp.Image = hp1.Image
        End If
        AxWindowsMediaPlayer1.Visible = False
        AxWindowsMediaPlayer1.URL = filename2
        AxWindowsMediaPlayer1.settings.setMode("loop", True)
        AxWindowsMediaPlayer1.Ctlcontrols.play()
        AxWindowsMediaPlayer2.Visible = False
        AxWindowsMediaPlayer2.URL = filename4
        AxWindowsMediaPlayer2.settings.setMode("loop", False)
        AxWindowsMediaPlayer3.Visible = False
        AxWindowsMediaPlayer2.Ctlcontrols.stop()
        AxWindowsMediaPlayer3.Visible = False
        AxWindowsMediaPlayer3.URL = filename5
        AxWindowsMediaPlayer3.settings.setMode("loop", False)
        AxWindowsMediaPlayer3.Ctlcontrols.stop()
        AxWindowsMediaPlayer4.Visible = False
        AxWindowsMediaPlayer4.URL = filename3
        AxWindowsMediaPlayer4.settings.setMode("loop", False)
        AxWindowsMediaPlayer4.Ctlcontrols.stop()
        AxWindowsMediaPlayer5.Visible = False
        AxWindowsMediaPlayer5.URL = filename6
        AxWindowsMediaPlayer5.settings.setMode("loop", False)
        AxWindowsMediaPlayer5.Ctlcontrols.stop()
    End Sub
    Private Sub Form4_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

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


    Private Sub Form4_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyUp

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

    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vkey As Int32) As Short

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick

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

    Private Sub CheckCollision()
        WallCollision(PictureBox1, wall1)
        WallCollision(PictureBox1, wall2)
        WallCollision(PictureBox1, wall3)
        WallCollision(PictureBox1, wall4)
        WallCollision(PictureBox1, wall5)
        WallCollision(PictureBox1, wall6)
        WallCollision(PictureBox1, wall7)
        WallCollision(PictureBox1, wall8)
        WallCollision(PictureBox1, wall9)
        WallCollision(PictureBox1, wall10)
        WallCollision(PictureBox1, wall11)
        WallCollision(PictureBox1, wall12)
        WallCollision(PictureBox1, wall13)
        WallCollision(PictureBox1, wall14)
        WallCollision(PictureBox1, wall15)
        WallCollision(PictureBox1, wall16)
        WallCollision(PictureBox1, wall17)
        WallCollision(PictureBox1, wall18)
        WallCollision(PictureBox1, wall19)
        WallCollision(PictureBox1, wall20)
        WallCollision(PictureBox1, wall21)
        WallCollision(PictureBox1, wall22)
        WallCollision(PictureBox1, wall23)
        WallCollision(PictureBox1, wall24)
        WallCollision(PictureBox1, wall25)
        WallCollision(PictureBox1, wall26)
        WallCollision(PictureBox1, wall27)
        WallCollision(PictureBox1, wall28)
        WallCollision(PictureBox1, wall29)
        WallCollision(PictureBox1, wall30)
        WallCollision(PictureBox1, wall31)
        WallCollision(PictureBox1, wall32)
        WallCollision(PictureBox1, wall33)
        WallCollision(PictureBox1, wall34)
        WallCollision(PictureBox1, wall35)
        WallCollision(PictureBox1, wall36)
        WallCollision(PictureBox1, wall37)
        WallCollision(PictureBox1, wall38)
        WallCollision(PictureBox1, wall39)
        WallCollision(PictureBox1, wall40)
        WallCollision(PictureBox1, wall41)
        WallCollision(PictureBox1, wall42)
        WallCollision(PictureBox1, wall43)
        WallCollision(PictureBox1, wall44)
        WallCollision(PictureBox1, wall45)
        WallCollision(PictureBox1, wall46)
        WallCollision(PictureBox1, wall47)
        WallCollision(PictureBox1, wall48)
        WallCollision(PictureBox1, wall49)
        WallCollision(PictureBox1, wall50)
        WallCollision(PictureBox1, wall51)
        WallCollision(PictureBox1, wall52)
        WallCollision(PictureBox1, wall53)
        WallCollision(PictureBox1, wall54)
        WallCollision(PictureBox1, wall55)
        WallCollision(PictureBox1, wall56)
        WallCollision(PictureBox1, wall57)
        WallCollision(PictureBox1, wall58)
        WallCollision(PictureBox1, wall59)
        WallCollision(PictureBox1, wall60)
        WallCollision(PictureBox1, wall61)
        WallCollision(PictureBox1, wall62)
        WallCollision(PictureBox1, wall63)
        WallCollision(PictureBox1, wall64)
        WallCollision(PictureBox1, wall65)
        WallCollision(PictureBox1, wall66)
        WallCollision(PictureBox1, wall67)
        WallCollision(PictureBox1, wall68)
        WallCollision(PictureBox1, wall69)
        WallCollision(PictureBox1, wall70)

        Endbox3(PictureBox1, ENDBOX)

        If PictureBox1.Bounds.IntersectsWith(bananabox.Bounds) Then
            PictureBox1.Left = oldX
            PictureBox1.Top = oldY
            PictureBox1.Left -= 10
            MsgBox("바나나를 먹고 다시 오세요!")
        End If
        If PictureBox1.Bounds.IntersectsWith(Banana.Bounds) Then
            bananabox.Hide()
            AxWindowsMediaPlayer3.Ctlcontrols.play()
            bananabox.Left = 600
            Banana.Hide()
            Banana.Top = 50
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
    Private Sub WallCollision(ByVal a As Object, ByVal b As Object)

        If a.Bounds.IntersectsWith(b.Bounds) Then
            PictureBox1.Left = oldX
            PictureBox1.Top = oldY
        End If

    End Sub

    Private isCleared As Boolean = False

    Private Sub Endbox3(ByVal a As Object, ByVal b As Object)
        If isCleared Then Exit Sub

        If a.Bounds.IntersectsWith(b.Bounds) Then
            isCleared = True
            Timer2.Enabled = False
            AxWindowsMediaPlayer5.Ctlcontrols.play()
            MsgBox("All stage clear!!")
            End
        End If
    End Sub
    Private Sub pitfall(ByVal a As Object, ByVal b As Object)
        If a.Bounds.IntersectsWith(b.Bounds) Then
            If dd = 1 Then
                PictureBox1.Top = 84
                PictureBox1.Left = 30
                AxWindowsMediaPlayer4.Ctlcontrols.play()
                If hphp = 4 Then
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
        End If
    End Sub
    Private Sub Timer3_Tick(sender As System.Object, e As System.EventArgs) Handles Timer3.Tick
        가시 = 가시 + 1

        If 가시 = 1 Then
            dd = 0
            PictureBox17.Image = PictureBox14.Image
            PictureBox18.Image = PictureBox14.Image
            PictureBox19.Image = PictureBox14.Image
        ElseIf 가시 = 2 Then
            PictureBox17.Image = PictureBox15.Image
            PictureBox18.Image = PictureBox15.Image
            PictureBox19.Image = PictureBox15.Image
        ElseIf 가시 = 3 Then
            dd = 1
            PictureBox17.Image = PictureBox16.Image
            PictureBox18.Image = PictureBox16.Image
            PictureBox19.Image = PictureBox16.Image
            가시 = 0
        End If
    End Sub
End Class