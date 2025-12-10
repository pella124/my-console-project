Module Module1

    Sub Main()
        Dim a, b, c, d, e, f, g, h, i, j, k, l, m, n, o, p, q, s, t, w, x, y, determinantofA As Double

        Console.WriteLine("THIS SOFTWARE CALCULATE 3 BY 3 MATRIXES")
        Console.WriteLine("ENTER VALUE FOR A")
        a = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR B")
        b = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR C")
        c = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR D")
        d = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR E")
        e = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR F")
        f = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR G")
        g = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR H")
        h = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR I")
        i = Console.ReadLine()

        j = e * i
        k = f * h
        l = j - k
        m = a * l

        n = d * i
        o = f * g
        p = n - o
        q = b * p



        s = d * h
        t = e * g
        w = s - t
        x = c * w

        y = m - q + x

        determinantofA = y
        Console.WriteLine("DETERMINANT OF A IS " & determinantofA.ToString)





        Console.ReadLine()

    End Sub

End Module
