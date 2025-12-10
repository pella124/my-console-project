Module Module1

    Sub Main()
        Dim principal, rate, time, B, C, simpleInterest As Double

        Console.WriteLine("THIS SOFTWARE CALCULATE SIMPLE INTEREST")
        Console.WriteLine("ENTER VALUE FOR PRINCIPAL")
        principal = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR RATE")
        rate = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR TIME")
        time = Console.ReadLine()

        B = principal * rate * time
        C = 100
        simpleInterest = B / C
        Console.WriteLine("SIMPLE INTEREST IS " & simpleInterest.ToString)

        Console.ReadLine()



    End Sub

End Module
