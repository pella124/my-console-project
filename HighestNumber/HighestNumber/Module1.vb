Module Module1

    Sub Main()

        Dim firstNumber, secondNumber, result As Double
        Console.WriteLine("THIS SOFTWARE TO FIND HIGHEST OF TWO NUMBERS")
        Console.WriteLine("----------------------------------------------------")
        Console.WriteLine("ENTER FIRST NUMBER")
        firstNumber = Console.ReadLine()
        Console.WriteLine("----------------------------------------------------")

        Console.WriteLine("ENTER SECOND NUMBER")
        secondNumber = Console.ReadLine()
        Console.WriteLine("----------------------------------------------------")

        If (firstNumber > secondNumber) Then

            Console.WriteLine(firstNumber.ToString & "is the Highest Number")

        Else
            Console.WriteLine(secondNumber.ToString & " is the Hihest Number  ")
        End If

        Console.ReadLine()
    End Sub

End Module
