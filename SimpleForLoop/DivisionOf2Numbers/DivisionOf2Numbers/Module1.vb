Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, fraction As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE THE FRACTION OF TWO(2) NUMBERS")
        Console.WriteLine("ENTER YOUR FIRST NUMBER")
        firstNumber = Console.ReadLine()
        Console.WriteLine("ENTER YOUR SECIND NUMBER")

        secondNumber = Console.ReadLine()
        fraction = firstNumber / secondNumber
        Console.WriteLine("DIVISION IS " & fraction.ToString)

        Console.ReadLine()

    End Sub

End Module