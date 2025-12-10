Module Module1

    Sub Main()

        Dim a, b, c, d, e, f, i, j1, j2, k, x1, x2 As Double

        Console.WriteLine("THIS SOFTWARE CALCULATE QUADRATIC EQUATION")
        Console.WriteLine("ENTER VALUE FOR A")
        a = Console.ReadLine()
        Console.WriteLine("ENTER VALUE FOR B")
        b = Console.ReadLine()
        Console.WriteLine("ENTER VALUE FOR C")
        c = Console.ReadLine()


        d = b * b
        e = 4 * a * c
        f = d - e
        i = Math.Sqrt(f)
        j1 = -b + i
        j2 = -b - i
        k = 2 * a
        x1 = j1 / k
        x2 = j2 / k

        Console.WriteLine("X1 IS " & x1.ToString)
        Console.WriteLine("X2 IS " & x2.ToString)



        Console.ReadLine()

    End Sub

End Module
