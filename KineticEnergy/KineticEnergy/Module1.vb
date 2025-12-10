Module Module1

    Sub Main()


        Dim mass, velocity, p, x, kineticenergy As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE KINETIC ENERGY")
        Console.WriteLine("ENTER VALUE FOR MASS (KG)")
        mass = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR VELOCITY (M/S) ")
        velocity = Console.ReadLine()

        p = velocity * velocity
        x = 1 / 2 * mass * p
        kineticenergy = x

        Console.WriteLine("KINETIC ENERGY IS " & kineticenergy.ToString("N") & " Joules")





        Console.ReadLine()

    End Sub

End Module
