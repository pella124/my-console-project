Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, thirdNumber As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE THE HIGHEST NUMBER OF THREE")
        Console.WriteLine("----------------------------------------------------------")
        Console.WriteLine("ENTER FIRST NUMBER")
        firstNumber = Console.ReadLine()

        Console.WriteLine("----------------------------------------------------------")
        Console.WriteLine("ENTER SECOND NUMBER")
        secondNumber = Console.ReadLine()

        Console.WriteLine("----------------------------------------------------------")
        Console.WriteLine("ENTER THIRD NUMBER")
        thirdNumber = Console.ReadLine()

        If (firstNumber > secondNumber) And
            (firstNumber > thirdNumber) Then
            Console.WriteLine(firstNumber.ToString & "  IS THE HIGHEST NUMBER  ")

        ElseIf (secondNumber > firstNumber) And
            (secondNumber > thirdNumber) Then
            Console.WriteLine(secondNumber.ToString & "  IS THE HIGHEST NUMBER  ")

        ElseIf (thirdNumber > firstNumber) And
             (thirdNumber > secondNumber) Then
            Console.WriteLine(thirdNumber & "  IS THE HIGHEST NUMBER  ")

        Else

            Console.WriteLine("all numbers are the same ")
        End If



        Console.ReadLine()
    End Sub

End Module
