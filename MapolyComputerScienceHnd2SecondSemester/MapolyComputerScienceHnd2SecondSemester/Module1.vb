Module Module1

    Sub Main()
        Dim COM422, COM423, COM424, COM425, COM426, COM429 As Double
        Dim gpcom422, gpcom423, gpcom424, gpcom425, gpcom426, gpcom429, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 SECOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMPUTER GRAPHICS AND ANIMATIONS (COM422  3UNITS )")
        COM422 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR EXPERT SYSTEM AND MACHINE LEARNING (COM423 3UNITS)")
        COM423 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR ETHICAL AND PROFESSIONAL PRATICE (COM424    2UNITS)")
        COM424 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR SEMINAR ON EMERGING TECHNOLOGIES (COM425  2UNITS )")
        COM425 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMPUTER SECURITY (COM426  2UNITS)")
        COM426 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PROJECT  (COM429  4UNITS)")
        COM429 = Console.ReadLine()



        If ((COM422 >= 75) And (COM422 <= 100)) Then
            gpcom422 = 4 * 3
        ElseIf ((COM422 >= 70) And (COM422 <= 74.9)) Then
            gpcom422 = 3.5 * 3
        ElseIf ((COM422 >= 60) And (COM422 <= 69.9)) Then
            gpcom422 = 3.0 * 3
        ElseIf ((COM422 >= 50) And (COM422 <= 59.9)) Then
            gpcom422 = 2.5 * 3
        ElseIf ((COM422 >= 40) And (COM422 <= 49.9)) Then
            gpcom422 = 2.0 * 3
        Else
            gpcom422 = 1.99 * 3


        End If

        If ((COM423 >= 75) And (COM423 <= 100)) Then
            gpcom423 = 4 * 3
        ElseIf ((COM423 >= 70) And (COM423 <= 74.9)) Then
            gpcom423 = 3.5 * 3
        ElseIf ((COM423 >= 60) And (COM423 <= 69.9)) Then
            gpcom423 = 3.0 * 3
        ElseIf ((COM423 >= 50) And (COM423 <= 59.9)) Then
            gpcom423 = 2.5 * 3
        ElseIf ((COM423 >= 40) And (COM423 <= 49.9)) Then
            gpcom423 = 2.0 * 3
        Else
            gpcom423 = 1.99 * 3


        End If

        If ((COM424 >= 75) And (COM424 <= 100)) Then
            gpcom424 = 4 * 2
        ElseIf ((COM424 >= 70) And (COM424 <= 74.9)) Then
            gpcom424 = 3.5 * 2
        ElseIf ((COM424 >= 60) And (COM424 <= 69.9)) Then
            gpcom424 = 3.0 * 2
        ElseIf ((COM424 >= 50) And (COM424 <= 59.9)) Then
            gpcom424 = 2.5 * 2
        ElseIf ((COM424 >= 40) And (COM424 <= 49.9)) Then
            gpcom424 = 2.0 * 2
        Else
            gpcom424 = 1.99 * 2

        End If

        If ((COM425 >= 75) And (COM425 <= 100)) Then
            gpcom425 = 4 * 2
        ElseIf ((COM425 >= 70) And (COM425 <= 74.9)) Then
            gpcom425 = 3.5 * 2
        ElseIf ((COM425 >= 60) And (COM425 <= 69.9)) Then
            gpcom425 = 3.0 * 2
        ElseIf ((COM425 >= 50) And (COM425 <= 59.9)) Then
            gpcom425 = 2.5 * 2
        ElseIf ((COM425 >= 40) And (COM425 <= 49.9)) Then
            gpcom425 = 2.0 * 2
        Else
            gpcom425 = 1.99 * 2



        End If

        If ((COM426 >= 75) And (COM426 <= 100)) Then
            gpcom426 = 4 * 2
        ElseIf ((COM426 >= 70) And (COM426 <= 74.9)) Then
            gpcom426 = 3.5 * 2
        ElseIf ((COM426 >= 60) And (COM426 <= 69.9)) Then
            gpcom426 = 3.0 * 2
        ElseIf ((COM426 >= 50) And (COM426 <= 59.9)) Then
            gpcom426 = 2.5 * 2
        ElseIf ((COM426 >= 40) And (COM426 <= 49.9)) Then
            gpcom426 = 2.0 * 2
        Else
            gpcom426 = 1.99 * 2


        End If


        If ((COM429 >= 75) And (COM429 <= 100)) Then
            gpcom429 = 4 * 4
        ElseIf ((COM429 >= 70) And (COM429 <= 74.9)) Then
            gpcom429 = 3.5 * 4
        ElseIf ((COM429 >= 60) And (COM429 <= 69.9)) Then
            gpcom429 = 3.0 * 4
        ElseIf ((COM429 >= 50) And (COM429 <= 59.9)) Then
            gpcom429 = 2.5 * 4
        ElseIf ((COM429 >= 40) And (COM429 <= 49.9)) Then
            gpcom429 = 2.0 * 4
        Else
            gpcom429 = 1.99 * 4

        End If

        totalpoint = gpcom422 + gpcom423 + gpcom424 + gpcom425 + gpcom426 + gpcom429
        totalUnit = 3 + 3 + 2 + 2 + 2 + 4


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
