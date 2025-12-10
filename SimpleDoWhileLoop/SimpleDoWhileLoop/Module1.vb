Module Module1

    Sub Main()
        Dim increment, number As Integer
        Console.WriteLine("THIS SOFTWARE DO WITH DO WHILE LOOP")

        increment = 1
        

        Do
            Console.WriteLine("ENTER NUMBER")
            number = Console.ReadLine()
            Console.WriteLine(increment)
            increment += 1
        Loop While increment <= number

        Console.ReadLine()
    End Sub

End Module
