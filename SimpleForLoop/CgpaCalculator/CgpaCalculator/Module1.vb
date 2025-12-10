Module Module1

    Sub Main()
        Dim SWD101, DA102, NT103, WAD104, MAD105, UIUX106, gradePoint, point1, point2, point3, point4, point5, point6, totalpoint, totalunite As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("4REAL GLOBAL GRADE POINT CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR SOFTWAREE DEVELPMENT (SWD101  4UNITS )")
        SWD101 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR DATA ANALYSIS  (DA102 3UNITS)")
            DA102 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR NETWORKING (NT103    4UNITS)")
            NT103 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR WEB APP DEVELOPMENT (WAD104   4UNITS )")
            WAD104 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR MOBILE APP DEVELOPMENT (MAD105  4UNITS)")
        MAD105 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR USER INTERFACE/USER EXPERIENCE (UIUX106  2UNITS)")
            UIUX106 = Console.ReadLine()

            totalunite = 20


            point1 = SWD101 * 3 / totalunite
            point2 = DA102 * 4 / totalunite
            point3 = NT103 * 3 / totalunite
            point4 = WAD104 * 4 / totalunite
            point5 = MAD105 * 4 / totalunite
            point6 = UIUX106 * 2 / totalunite

        totalpoint = point1 + point2 + point3 + point4 + point5 + point6

        gradePoint = totalpoint / totalunite

        If gradePoint >= 3.5 And gradePoint >= 4.0 Then
            grade = "distintion"

        ElseIf gradePoint >= 3.0 And gradePoint < 3.5 Then
            grade = "Upper Credit"

        ElseIf gradePoint >= 2.5 And gradePoint < 3.0 Then
            grade = "Lower Credit"

        ElseIf gradePoint >= 2.0 And gradePoint < 2.5 Then
            grade = "Pass"

        Else
            grade = "Fail"
        End If

       
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("YOUR TOTAL POINT IS " & totalpoint)
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("YOUR TOTAL GRADE POINT IS " & gradePoint)

        Console.WriteLine(" GRADE  : " & grade)


      



        Console.ReadLine()
    End Sub

End Module
