Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, difference As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE THE DIFFERENCE OF TWO(2) NUMBERS")
        Console.WriteLine("ENTER YOUR FIRST NUMBER")
        firstNumber = Console.ReadLine()
        Console.WriteLine("ENTER YOUR SECOND NUMBER")
        secondNumber = Console.ReadLine()
        difference = firstNumber - secondNumber
        Console.WriteLine("DIFFERENCE IS " & difference.ToString)

        Console.ReadLine()
    End Sub

End Module
