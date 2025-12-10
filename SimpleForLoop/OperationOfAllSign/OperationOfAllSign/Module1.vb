Module Module1

    Sub Main()
        Dim num1, num2, sum, product, difference, division As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE THE SUM,PRODUCT,DIFFERENCE,AND DIVISION OF TWO(2) NUMBERS")
        Console.WriteLine("ENTER num1")
        num1 = Console.ReadLine()
        Console.WriteLine("ENTER num2")
        num2 = Console.ReadLine()
        sum = num1 + num2
        product = num1 * num2
        difference = num1 - num2
        division = num1 / num2
        Console.WriteLine("THE SUM IS " & sum.ToString)
        Console.WriteLine("THE PRODUCT IS " & product.ToString)
        Console.WriteLine("THE DIFFERENCE IS " & difference.ToString)
        Console.WriteLine("THE DIVISION IS " & division.ToString)

        Console.ReadKey()




    End Sub

End Module
