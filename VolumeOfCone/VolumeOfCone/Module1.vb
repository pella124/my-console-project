Module Module1

    Sub Main()

            Dim radius, higth, pie, a, b, volume As Double
            Console.WriteLine("THIS SOFTWARE CALCULATE THE VOLUM OF A COME")
            Console.WriteLine("ENTER VALU FOR RADIUS")
            radius = Console.ReadLine()

            Console.WriteLine("ENTER VLUE FOR HIGHT")
            higth = Console.ReadLine()

            pie = 3.142
            a = radius * radius
            b = pie * a * higth
            volume = 1 / 3 * b

        Console.WriteLine("VOLUME IS " & volume.ToString("N") & ("CM"))

            Console.ReadLine()

     
    End Sub

End Module
