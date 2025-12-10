Module Module1

    Sub Main()


        Dim COM221, COM222, COM223, COM224, COM225, COM226, COM229, GNS202 As Double
        Dim gpcom221, gpcom222, gpcom223, gpcom224, gpcom225, gpcom226, gpcom229, gpgns202, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE ND2 SEOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR BASIC COMPUTER NETWORKING (COM221  3UNITS )")
        COM221 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR SEMINAR ON COMPUTER AND SOCIETY (COM222 2UNITS)")
        COM222 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR BASIC HARDWARE MAINTENANCE (COM223    2UNITS)")
        COM223 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR MANAGEMENT INFORNATION SYSTEM (COM224  2UNITS )")
        COM224 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FORWEB TECHNOLOGY (COM225  3UNITS)")
        COM225 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR FILE ORGANIZATION AND MANAGEMENT  (COM226  2UNITS)")
        COM226 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PROJECT(COM229  4UNITS)")
        COM229 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMMUNICATION IN ENGLISH 2 (GNS102  2UNITS)")
        GNS202 = Console.ReadLine()




        If ((COM221 >= 75) And (COM221 <= 100)) Then
            gpcom221 = 4 * 3
        ElseIf ((COM221 >= 70) And (COM221 <= 74.9)) Then
            gpcom221 = 3.5 * 3
        ElseIf ((COM221 >= 60) And (COM221 <= 69.9)) Then
            gpcom221 = 3.0 * 3
        ElseIf ((COM221 >= 50) And (COM221 <= 59.9)) Then
            gpcom221 = 2.5 * 3
        ElseIf ((COM221 >= 40) And (COM221 <= 49.9)) Then
            gpcom221 = 2.0 * 3
        Else
            gpcom221 = 1.99 * 3


        End If

        If ((COM222 >= 75) And (COM222 <= 100)) Then
            gpcom222 = 4 * 2
        ElseIf ((COM222 >= 70) And (COM222 <= 74.9)) Then
            gpcom222 = 3.5 * 2
        ElseIf ((COM222 >= 60) And (COM222 <= 69.9)) Then
            gpcom222 = 3.0 * 2
        ElseIf ((COM222 >= 50) And (COM222 <= 59.9)) Then
            gpcom222 = 2.5 * 2
        ElseIf ((COM222 >= 40) And (COM222 <= 49.9)) Then
            gpcom222 = 2.0 * 2
        Else
            gpcom222 = 1.99 * 2


        End If

        If ((COM223 >= 75) And (COM223 <= 100)) Then
            gpcom223 = 4 * 2
        ElseIf ((COM223 >= 70) And (COM223 <= 74.9)) Then
            gpcom223 = 3.5 * 2
        ElseIf ((COM223 >= 60) And (COM223 <= 69.9)) Then
            gpcom223 = 3.0 * 2
        ElseIf ((COM223 >= 50) And (COM223 <= 59.9)) Then
            gpcom223 = 2.5 * 2
        ElseIf ((COM223 >= 40) And (COM223 <= 49.9)) Then
            gpcom223 = 2.0 * 2
        Else
            gpcom223 = 1.99 * 2

        End If

        If ((COM224 >= 75) And (COM224 <= 100)) Then
            gpcom224 = 4 * 2
        ElseIf ((COM224 >= 70) And (COM224 <= 74.9)) Then
            gpcom224 = 3.5 * 2
        ElseIf ((COM224 >= 60) And (COM224 <= 69.9)) Then
            gpcom224 = 3.0 * 2
        ElseIf ((COM224 >= 50) And (COM224 <= 59.9)) Then
            gpcom224 = 2.5 * 2
        ElseIf ((COM224 >= 40) And (COM224 <= 49.9)) Then
            gpcom224 = 2.0 * 2
        Else
            gpcom224 = 1.99 * 2



        End If

        If ((COM225 >= 75) And (COM225 <= 100)) Then
            gpcom225 = 4 * 3
        ElseIf ((COM225 >= 70) And (COM225 <= 74.9)) Then
            gpcom225 = 3.5 * 3
        ElseIf ((COM225 >= 60) And (COM225 <= 69.9)) Then
            gpcom225 = 3.0 * 3
        ElseIf ((COM225 >= 50) And (COM225 <= 59.9)) Then
            gpcom225 = 2.5 * 3
        ElseIf ((COM225 >= 40) And (COM225 <= 49.9)) Then
            gpcom225 = 2.0 * 3
        Else
            gpcom225 = 1.99 * 3


        End If


        If ((COM226 >= 75) And (COM226 <= 100)) Then
            gpcom226 = 4 * 2
        ElseIf ((COM226 >= 70) And (COM226 <= 74.9)) Then
            gpcom226 = 3.5 * 2
        ElseIf ((COM226 >= 60) And (COM226 <= 69.9)) Then
            gpcom226 = 3.0 * 2
        ElseIf ((COM226 >= 50) And (COM226 <= 59.9)) Then
            gpcom226 = 2.5 * 2
        ElseIf ((COM226 >= 40) And (COM226 <= 49.9)) Then
            gpcom226 = 2.0 * 2
        Else
            gpcom226 = 1.99 * 2

        End If

        If ((COM229 >= 75) And (COM229 <= 100)) Then
            gpcom229 = 4 * 4
        ElseIf ((COM229 >= 70) And (COM229 <= 74.9)) Then
            gpcom229 = 3.5 * 4
        ElseIf ((COM229 >= 60) And (COM229 <= 69.9)) Then
            gpcom229 = 3.0 * 4
        ElseIf ((COM229 >= 50) And (COM229 <= 59.9)) Then
            gpcom229 = 2.5 * 4
        ElseIf ((COM229 >= 40) And (COM229 <= 49.9)) Then
            gpcom229 = 2.0 * 4
        Else
            gpcom229 = 1.99 * 4

        End If


        If ((GNS202 >= 75) And (GNS202 <= 100)) Then
            gpgns202 = 4 * 2
        ElseIf ((GNS202 >= 70) And (GNS202 <= 74.9)) Then
            gpgns202 = 3.5 * 2
        ElseIf ((GNS202 >= 60) And (GNS202 <= 69.9)) Then
            gpgns202 = 3.0 * 2
        ElseIf ((GNS202 >= 50) And (GNS202 <= 59.9)) Then
            gpgns202 = 2.5 * 2
        ElseIf ((GNS202 >= 40) And (GNS202 <= 49.9)) Then
            gpgns202 = 2.0 * 2
        Else
            gpgns202 = 1.99 * 2

        End If


        totalpoint = gpcom221 + gpcom222 + gpcom223 + gpcom224 + gpcom225 + gpcom226 + gpcom229 + gpgns202
        totalUnit = 3 + 2 + 2 + 2 + 3 + 2 + 4 + 2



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
