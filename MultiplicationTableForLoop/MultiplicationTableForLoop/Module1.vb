Module Module1

    Sub Main()
        Dim number, result, choice As Integer
        Console.WriteLine("THIS SOFTWARE DO WITH MULTIPLICATION")
        Console.WriteLine("ENTER NUMBER OF YOUR CHIOCE")
        choice = Console.ReadLine()
        For number = 1 To 100

            result = choice * number

            Console.WriteLine(choice & " x " & number & " = " & result)
        Next

        Console.ReadLine()
    End Sub

End Module
