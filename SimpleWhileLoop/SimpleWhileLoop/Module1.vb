Module Module1

    Sub Main()
        Dim increment, number As Integer
        Console.WriteLine("THIS SOFTWARE DO WITH WHILE LOOP")
        Console.WriteLine("ENTER NUMBER OF YOUR CHOICE")
        number = Console.ReadLine()
        increment = number
        While increment <= 10
            Console.WriteLine(increment)
            increment = increment + 1

        End While


        Console.ReadLine()
    End Sub

End Module
