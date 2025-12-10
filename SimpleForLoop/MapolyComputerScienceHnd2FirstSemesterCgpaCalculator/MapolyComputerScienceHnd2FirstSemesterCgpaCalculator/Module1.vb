Module Module1

    Sub Main()

        Dim COM411, COM412, COM413, COM414, COM415, EED413, GNS401 As Double
        Dim gpcom411, gpcom412, gpcom413, gpcom414, gpcom415, gpeed413, gpgns401, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR WEB DEVELOPMENT (COM411  3UNITS )")
        COM411 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PROJECT MANAGEMENT (COM412 2UNITS)")
        COM412 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMPILER CONSTRUCTOR (COM413    3UNITS)")
        COM413 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR DATA COMMUNICATION AND NETWORK (COM414  3UNITS )")
        COM414 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE MULTIMIMEDAI (COM415  3UNITS)")
        COM415 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR ENTREPRENEURSHIP DEVELOPMENT  (EED413  2UNITS)")
        EED413 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR USE OF ENGLISH IV (GNS401  3UNITS)")
        GNS401 = Console.ReadLine()




        If ((COM411 >= 75) And (COM411 <= 100)) Then
            gpcom411 = 4 * 3
        ElseIf ((COM411 >= 70) And (COM411 <= 74.9)) Then
            gpcom411 = 3.5 * 3
        ElseIf ((COM411 >= 60) And (COM411 <= 69.9)) Then
            gpcom411 = 3.0 * 3
        ElseIf ((COM411 >= 50) And (COM411 <= 59.9)) Then
            gpcom411 = 2.5 * 3
        ElseIf ((COM411 >= 40) And (COM411 <= 49.9)) Then
            gpcom411 = 2.0 * 3
        Else
            gpcom411 = 1.99 * 3


        End If

        If ((COM412 >= 75) And (COM412 <= 100)) Then
            gpcom412 = 4 * 2
        ElseIf ((COM412 >= 70) And (COM412 <= 74.9)) Then
            gpcom412 = 3.5 * 2
        ElseIf ((COM412 >= 60) And (COM412 <= 69.9)) Then
            gpcom412 = 3.0 * 2
        ElseIf ((COM412 >= 50) And (COM412 <= 59.9)) Then
            gpcom412 = 2.5 * 2
        ElseIf ((COM412 >= 40) And (COM412 <= 49.9)) Then
            gpcom412 = 2.0 * 2
        Else
            gpcom412 = 1.99 * 2


        End If

        If ((COM413 >= 75) And (COM413 <= 100)) Then
            gpcom413 = 4 * 3
        ElseIf ((COM413 >= 70) And (COM413 <= 74.9)) Then
            gpcom413 = 3.5 * 3
        ElseIf ((COM413 >= 60) And (COM413 <= 69.9)) Then
            gpcom413 = 3.0 * 3
        ElseIf ((COM413 >= 50) And (COM413 <= 59.9)) Then
            gpcom413 = 2.5 * 3
        ElseIf ((COM413 >= 40) And (COM413 <= 49.9)) Then
            gpcom413 = 2.0 * 3
        Else
            gpcom413 = 1.99 * 3

        End If

        If ((COM414 >= 75) And (COM414 <= 100)) Then
            gpcom414 = 4 * 3
        ElseIf ((COM414 >= 70) And (COM414 <= 74.9)) Then
            gpcom414 = 3.5 * 3
        ElseIf ((COM414 >= 60) And (COM414 <= 69.9)) Then
            gpcom414 = 3.0 * 3
        ElseIf ((COM414 >= 50) And (COM414 <= 59.9)) Then
            gpcom414 = 2.5 * 3
        ElseIf ((COM414 >= 40) And (COM414 <= 49.9)) Then
            gpcom414 = 2.0 * 3
        Else
            gpcom414 = 1.99 * 3



        End If

        If ((COM415 >= 75) And (COM415 <= 100)) Then
            gpcom415 = 4 * 3
        ElseIf ((COM415 >= 70) And (COM415 <= 74.9)) Then
            gpcom415 = 3.5 * 3
        ElseIf ((COM415 >= 60) And (COM415 <= 69.9)) Then
            gpcom415 = 3.0 * 3
        ElseIf ((COM415 >= 50) And (COM415 <= 59.9)) Then
            gpcom415 = 2.5 * 3
        ElseIf ((COM415 >= 40) And (COM415 <= 49.9)) Then
            gpcom415 = 2.0 * 3
        Else
            gpcom415 = 1.99 * 3


        End If


        If ((EED413 >= 75) And (EED413 <= 100)) Then
            gpeed413 = 4 * 2
        ElseIf ((EED413 >= 70) And (EED413 <= 74.9)) Then
            gpeed413 = 3.5 * 2
        ElseIf ((EED413 >= 60) And (EED413 <= 69.9)) Then
            gpeed413 = 3.0 * 2
        ElseIf ((EED413 >= 50) And (EED413 <= 59.9)) Then
            gpeed413 = 2.5 * 2
        ElseIf ((EED413 >= 40) And (EED413 <= 49.9)) Then
            gpeed413 = 2.0 * 2
        Else
            gpeed413 = 1.99 * 2

        End If

        If ((GNS401 >= 75) And (GNS401 <= 100)) Then
            gpgns401 = 4 * 2
        ElseIf ((GNS401 >= 70) And (GNS401 <= 74.9)) Then
            gpgns401 = 3.5 * 2
        ElseIf ((GNS401 >= 60) And (GNS401 <= 69.9)) Then
            gpgns401 = 3.0 * 2
        ElseIf ((GNS401 >= 50) And (GNS401 <= 59.9)) Then
            gpgns401 = 2.5 * 2
        ElseIf ((GNS401 >= 40) And (GNS401 <= 49.9)) Then
            gpgns401 = 2.0 * 2
        Else
            gpgns401 = 1.99 * 2

        End If


        totalpoint = gpcom411 + gpcom412 + gpcom413 + gpcom414 + gpcom415 + gpeed413 + gpgns401


        totalUnit = 3 + 2 + 3 + 3 + 3 + 2 + 2


        gradePoint = totalpoint / totalUnit


        If gradePoint >= 3.5 And gradePoint <= 4.0 Then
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
