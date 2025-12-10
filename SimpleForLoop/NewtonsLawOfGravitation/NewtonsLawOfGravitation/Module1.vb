Module Module1

    Sub Main()


        Dim firstMass, secondMass, distance, gravitation, b, c, d, force As Double

        Console.WriteLine("THIS SOFTWARE CALCULATE THE NEWTON'S LAW OF GRAVITATION")

        Console.WriteLine("ENTER VALUE FOR FIRST MASS (KG)")
        firstMass = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR SECOND MASS (KG)")
        secondMass = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR DISTANCE (M)")
        distance = Console.ReadLine()

        b = firstMass * secondMass
        c = distance * distance
        d = b / c
        gravitation = 6.674 * 10 ^ -11
        force = gravitation * d

        Console.WriteLine("THE GRAVITATIONAL FORCE IS " & force & "N")



        Console.ReadLine()



    End Sub

End Module
