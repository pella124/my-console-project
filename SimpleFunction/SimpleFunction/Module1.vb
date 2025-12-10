Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, result As Double
        Dim op As Integer
        Dim repeat As String


        repeat = "YES"

        Do Until (repeat = "NO") Or (repeat = "no")

            Console.WriteLine("SIMPLE CALCULATOR OF TWO NUMBER")
            Console.WriteLine("--------------------------------")

            Console.WriteLine("--------------------------------")
            Console.WriteLine("ENTER FIRST NUMBER")
            firstNumber = Console.ReadLine()

            Console.WriteLine("ENTER 1 TO CALCULATE SUM")
            Console.WriteLine("--------------------------------")


            Console.WriteLine("ENTER 2 TO CALCULATE PRODUCT")
            Console.WriteLine("--------------------------------")


            Console.WriteLine("ENTER 3 TO CALCUALTE FRACTION")
            Console.WriteLine("--------------------------------")


            Console.WriteLine("ENTER 4 TO CALCULATE DIFFERENCE")
            Console.WriteLine("--------------------------------")
            op = Console.ReadLine()

            If (op > 4) Or (op < 1) Then
                Console.WriteLine("INVALID INPUT")
                Console.ReadLine()
                Return
            End If


            Console.WriteLine("--------------------------------")
            Console.WriteLine("ENTER SECOND NUMBER")
            secondNumber = Console.ReadLine()


            result = myFunction.simplecal(firstNumber, op, secondNumber)

            Console.WriteLine("RESULT IS " & result)


            Console.WriteLine()
            Console.Write("Do you want to calculate again? (YES/NO): ")
            repeat = Console.ReadLine()


        Loop
        Console.WriteLine()
        Console.WriteLine("THANK YOU FOR USING THIS CALCULATOR.")


        Console.ReadLine()
    End Sub

End Module
