Module Module1
    Public filename1 As String = My.Application.Info.DirectoryPath & "\sound\시작화면.wav"

    Public filename3 As String = My.Application.Info.DirectoryPath & "\sound\목숨감소.wav"
    Public filename4 As String = My.Application.Info.DirectoryPath & "\sound\사망.wav"
    Public filename5 As String = My.Application.Info.DirectoryPath & "\sound\바나나.mp3"
    Public filename6 As String = My.Application.Info.DirectoryPath & "\sound\승리.mp3"
    Public hphp As Integer
    Public s As Integer
    Public w As Integer
    Public a As Integer
    Public d As Integer
    Public ghostVisible As Boolean = True
    Public rnd As New Random()
    Public ghostPositions As Point() = {
    New Point(125, 366),
    New Point(614, 581)
    }
    Public ghost2Direction As Integer = 1
    Public ghost2Speed As Integer = 3

    Public Dir As Integer = 0
    Public isStunned As Boolean = False
    Public oldX As Integer
    Public oldY As Integer
End Module
