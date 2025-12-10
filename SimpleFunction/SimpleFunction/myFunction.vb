Module myFunction

    Public Sub sayHello()
        Console.WriteLine("HELLO,HOW ARE YOU")
    End Sub
    Function simplecal(ByVal firsfNumber As Double, ByVal op As Integer, ByVal seconNumber As Double)

        Dim result As Double

        If (op = 1) Then
            result = firsfNumber + seconNumber

        ElseIf (op = 2) Then
            result = firsfNumber * seconNumber

        ElseIf (op = 3) Then
            result = firsfNumber / seconNumber

        ElseIf (op = 4) Then
            result = firsfNumber - seconNumber

        Else
            result = 0

        End If

        Return result
    End Function

    

End Module
