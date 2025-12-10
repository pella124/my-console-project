Module Module1

    Sub Main()
        Dim Y2, Y1, X2, X1, k, A, slop As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE SLOPE")
        Console.WriteLine("ENTER VALUE FOR Y2")
        Y2 = Console.ReadLine()
        Console.WriteLine("ENTER VALU FOR Y1")
        Y1 = Console.ReadLine()

        Console.WriteLine("ENTER NLUE FOR X2")
        X2 = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR X1")
        X1 = Console.ReadLine()

        k = Y2 - Y1
        A = X2 - X1
        slop = k / A
        Console.WriteLine("SLOP IS " & slop.ToString)

        Console.ReadLine()

    End Sub

End Module
