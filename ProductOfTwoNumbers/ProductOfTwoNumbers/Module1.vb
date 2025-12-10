Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, product As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE THE PRODUCT OF TWO(2) NUMBERS")
        Console.WriteLine("ENTER YOUR FIRST NUMBER")
        firstNumber = Console.ReadLine()
        Console.WriteLine("ENTER YOUR SECOND NUMBER")
        secondNumber = Console.ReadLine()
        product = firstNumber * secondNumber
        Console.WriteLine("PRODUCT IS " & product.ToString)

        Console.ReadLine()


    End Sub

End Module
