Module Module1

    Sub Main()


        Dim COM121, COM122, COM123, COM124, COM125, COM126, EED126, GNS102, GNS121, GNS228 As Double
        Dim gpcom121, gpcom122, gpcom123, gpcom124, gpcom125, gpcom126, gpeed126, gpgns102, gpgns121, gpgns228, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE ND1 SECOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PRAGRAMING USING C LANGUAGE (COM121  3UNITS )")
        COM121 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO INTERNET  (COM122 3UNITS)")
        COM122 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PROGRAMMING LANGUAGE USING JAVA 1 (COM123    2UNITS)")
        COM123 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR DATA STRUCTURE AND ALGORITHMS (COM124  3UNITS )")
        COM124 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO SYSTEM ANALYSIS AND DESIGN (COM125  3UNITS)")
        COM125 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PC UPGRADE & MAINTENANCE (COM126  3UNITS)")
        COM126 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PRATICE OF ENTERPRINEURSHIP 1 (EED126  2UNITS)")
        EED126 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMMUNICATION IN ENGLISH 2 (GNS102  2UNITS)")
        GNS102 = Console.ReadLine()


        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR CITIZENSHIP EDUCATION  (GNS121  2UNITS)")
        GNS121 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR RESEACH METHODS (GNS228 2UNITS)")
        GNS228 = Console.ReadLine()


        If ((COM121 >= 75) And (COM121 <= 100)) Then
            gpcom121 = 4 * 3
        ElseIf ((COM121 >= 70) And (COM121 <= 74.9)) Then
            gpcom121 = 3.5 * 3
        ElseIf ((COM121 >= 60) And (COM121 <= 69.9)) Then
            gpcom121 = 3.0 * 3
        ElseIf ((COM121 >= 50) And (COM121 <= 59.9)) Then
            gpcom121 = 2.5 * 3
        ElseIf ((COM121 >= 40) And (COM121 <= 49.9)) Then
            gpcom121 = 2.0 * 3
        Else
            gpcom121 = 1.99 * 3


        End If

        If ((COM122 >= 75) And (COM122 <= 100)) Then
            gpcom122 = 4 * 3
        ElseIf ((COM122 >= 70) And (COM122 <= 74.9)) Then
            gpcom122 = 3.5 * 3
        ElseIf ((COM122 >= 60) And (COM122 <= 69.9)) Then
            gpcom122 = 3.0 * 3
        ElseIf ((COM122 >= 50) And (COM122 <= 59.9)) Then
            gpcom122 = 2.5 * 3
        ElseIf ((COM122 >= 40) And (COM122 <= 49.9)) Then
            gpcom122 = 2.0 * 3
        Else
            gpcom122 = 1.99 * 3


        End If

        If ((COM123 >= 75) And (COM123 <= 100)) Then
            gpcom123 = 4 * 2
        ElseIf ((COM123 >= 70) And (COM123 <= 74.9)) Then
            gpcom123 = 3.5 * 2
        ElseIf ((COM123 >= 60) And (COM123 <= 69.9)) Then
            gpcom123 = 3.0 * 2
        ElseIf ((COM123 >= 50) And (COM123 <= 59.9)) Then
            gpcom123 = 2.5 * 2
        ElseIf ((COM123 >= 40) And (COM123 <= 49.9)) Then
            gpcom123 = 2.0 * 2
        Else
            gpcom123 = 1.99 * 2

        End If

        If ((COM124 >= 75) And (COM124 <= 100)) Then
            gpcom124 = 4 * 3
        ElseIf ((COM124 >= 70) And (COM124 <= 74.9)) Then
            gpcom124 = 3.5 * 3
        ElseIf ((COM124 >= 60) And (COM124 <= 69.9)) Then
            gpcom124 = 3.0 * 3
        ElseIf ((COM124 >= 50) And (COM124 <= 59.9)) Then
            gpcom124 = 2.5 * 3
        ElseIf ((COM124 >= 40) And (COM124 <= 49.9)) Then
            gpcom124 = 2.0 * 3
        Else
            gpcom124 = 1.99 * 3



        End If

        If ((COM125 >= 75) And (COM125 <= 100)) Then
            gpcom125 = 4 * 3
        ElseIf ((COM125 >= 70) And (COM125 <= 74.9)) Then
            gpcom125 = 3.5 * 3
        ElseIf ((COM125 >= 60) And (COM125 <= 69.9)) Then
            gpcom125 = 3.0 * 3
        ElseIf ((COM125 >= 50) And (COM125 <= 59.9)) Then
            gpcom125 = 2.5 * 3
        ElseIf ((COM125 >= 40) And (COM125 <= 49.9)) Then
            gpcom125 = 2.0 * 3
        Else
            gpcom125 = 1.99 * 3


        End If


        If ((COM126 >= 75) And (COM126 <= 100)) Then
            gpcom126 = 4 * 3
        ElseIf ((COM126 >= 70) And (COM126 <= 74.9)) Then
            gpcom126 = 3.5 * 3
        ElseIf ((COM126 >= 60) And (COM126 <= 69.9)) Then
            gpcom126 = 3.0 * 3
        ElseIf ((COM126 >= 50) And (COM126 <= 59.9)) Then
            gpcom126 = 2.5 * 3
        ElseIf ((COM126 >= 40) And (COM126 <= 49.9)) Then
            gpcom126 = 2.0 * 3
        Else
            gpcom126 = 1.99 * 3

        End If

        If ((EED126 >= 75) And (EED126 <= 100)) Then
            gpeed126 = 4 * 2
        ElseIf ((EED126 >= 70) And (EED126 <= 74.9)) Then
            gpeed126 = 3.5 * 2
        ElseIf ((EED126 >= 60) And (EED126 <= 69.9)) Then
            gpeed126 = 3.0 * 2
        ElseIf ((EED126 >= 50) And (EED126 <= 59.9)) Then
            gpeed126 = 2.5 * 2
        ElseIf ((EED126 >= 40) And (EED126 <= 49.9)) Then
            gpeed126 = 2.0 * 2
        Else
            gpeed126 = 1.99 * 2

        End If


        If ((GNS102 >= 75) And (GNS102 <= 100)) Then
            gpgns102 = 4 * 2
        ElseIf ((GNS102 >= 70) And (GNS102 <= 74.9)) Then
            gpgns102 = 3.5 * 2
        ElseIf ((GNS102 >= 60) And (GNS102 <= 69.9)) Then
            gpgns102 = 3.0 * 2
        ElseIf ((GNS102 >= 50) And (GNS102 <= 59.9)) Then
            gpgns102 = 2.5 * 2
        ElseIf ((GNS102 >= 40) And (GNS102 <= 49.9)) Then
            gpgns102 = 2.0 * 2
        Else
            gpgns102 = 1.99 * 2

        End If


        If ((GNS121 >= 75) And (GNS121 <= 100)) Then
            gpgns121 = 4 * 2
        ElseIf ((GNS121 >= 70) And (GNS121 <= 74.9)) Then
            gpgns121 = 3.5 * 2
        ElseIf ((GNS121 >= 60) And (GNS121 <= 69.9)) Then
            gpgns121 = 3.0 * 2
        ElseIf ((GNS121 >= 50) And (GNS121 <= 59.9)) Then
            gpgns121 = 2.5 * 2
        ElseIf ((GNS121 >= 40) And (GNS121 <= 49.9)) Then
            gpgns121 = 2.0 * 2
        Else
            gpgns121 = 1.99 * 2

        End If



        If ((GNS228 >= 75) And (GNS228 <= 100)) Then
            gpgns228 = 4 * 2
        ElseIf ((GNS228 >= 70) And (GNS228 <= 74.9)) Then
            gpgns228 = 3.5 * 2
        ElseIf ((GNS228 >= 60) And (GNS228 <= 69.9)) Then
            gpgns228 = 3.0 * 2
        ElseIf ((GNS228 >= 50) And (GNS228 <= 59.9)) Then
            gpgns228 = 2.5 * 2
        ElseIf ((GNS228 >= 40) And (GNS228 <= 49.9)) Then
            gpgns228 = 2.0 * 2
        Else
            gpgns228 = 1.99 * 2

        End If

        totalpoint = gpcom121 + gpcom122 + gpcom123 + gpcom124 + gpcom125 + gpcom126 + gpeed126 + gpgns102 + gpgns121 + gpgns228


        totalUnit = 3 + 3 + 2 + 3 + 3 + 3 + 2 + 2 + 2 + 2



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
