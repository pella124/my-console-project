Module Module1

    Sub Main()


        Dim COM211, COM212, COM213, COM214, COM215, COM216, EED126, GNS201, SWS210 As Double
        Dim gpcom211, gpcom212, gpcom213, gpcom214, gpcom215, gpcom216, gpeed126, gpgns201, gpsws210, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE ND2 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PRAGRAMING LANGUAGE USING JAVA 2(COM211  3UNITS )")
        COM211 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TOSYSTEMS PROGRAMMING   (COM212 2UNITS)")
        COM212 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR UNIFIED MODELING LANGUAGE   (COM213    3UNITS)")
        COM213 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMPUTER SYSTEM TROUBLESHOOTING (COM214  3UNITS )")
        COM214 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR COMPUTER PACKAGES (COM125  3UNITS)")
        COM215 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FORSTATISTICS IN COMPUTING 2 (COM126  3UNITS)")
        COM216 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR PRATICE OF ENTERPRINEURSHIP 2 (EED126  2UNITS)")
        EED126 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FORUSE OF ENGLISH 2 (GNS102  2UNITS)")
        GNS201 = Console.ReadLine()


        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR supervised industrial work experience   (GNS121  2UNITS)")
        SWS210 = Console.ReadLine()

       


        If ((COM211 >= 75) And (COM211 <= 100)) Then
            gpcom211 = 4 * 3
        ElseIf ((COM211 >= 70) And (COM211 <= 74.9)) Then
            gpcom211 = 3.5 * 3
        ElseIf ((COM211 >= 60) And (COM211 <= 69.9)) Then
            gpcom211 = 3.0 * 3
        ElseIf ((COM211 >= 50) And (COM211 <= 59.9)) Then
            gpcom211 = 2.5 * 3
        ElseIf ((COM211 >= 40) And (COM211 <= 49.9)) Then
            gpcom211 = 2.0 * 3
        Else
            gpcom211 = 1.99 * 3


        End If

        If ((COM212 >= 75) And (COM212 <= 100)) Then
            gpcom212 = 4 * 2
        ElseIf ((COM212 >= 70) And (COM212 <= 74.9)) Then
            gpcom212 = 3.5 * 2
        ElseIf ((COM212 >= 60) And (COM212 <= 69.9)) Then
            gpcom212 = 3.0 * 2
        ElseIf ((COM212 >= 50) And (COM212 <= 59.9)) Then
            gpcom212 = 2.5 * 2
        ElseIf ((COM212 >= 40) And (COM212 <= 49.9)) Then
            gpcom212 = 2.0 * 2
        Else
            gpcom212 = 1.99 * 2


        End If

        If ((COM213 >= 75) And (COM213 <= 100)) Then
            gpcom213 = 4 * 3
        ElseIf ((COM213 >= 70) And (COM213 <= 74.9)) Then
            gpcom213 = 3.5 * 3
        ElseIf ((COM213 >= 60) And (COM213 <= 69.9)) Then
            gpcom213 = 3.0 * 3
        ElseIf ((COM213 >= 50) And (COM213 <= 59.9)) Then
            gpcom213 = 2.5 * 3
        ElseIf ((COM213 >= 40) And (COM213 <= 49.9)) Then
            gpcom213 = 2.0 * 3
        Else
            gpcom213 = 1.99 * 3

        End If

        If ((COM214 >= 75) And (COM214 <= 100)) Then
            gpcom214 = 4 * 3
        ElseIf ((COM214 >= 70) And (COM214 <= 74.9)) Then
            gpcom214 = 3.5 * 3
        ElseIf ((COM214 >= 60) And (COM214 <= 69.9)) Then
            gpcom214 = 3.0 * 3
        ElseIf ((COM214 >= 50) And (COM214 <= 59.9)) Then
            gpcom214 = 2.5 * 3
        ElseIf ((COM214 >= 40) And (COM214 <= 49.9)) Then
            gpcom214 = 2.0 * 3
        Else
            gpcom214 = 1.99 * 3



        End If

        If ((COM215 >= 75) And (COM215 <= 100)) Then
            gpcom215 = 4 * 3
        ElseIf ((COM215 >= 70) And (COM215 <= 74.9)) Then
            gpcom215 = 3.5 * 3
        ElseIf ((COM215 >= 60) And (COM215 <= 69.9)) Then
            gpcom215 = 3.0 * 3
        ElseIf ((COM215 >= 50) And (COM215 <= 59.9)) Then
            gpcom215 = 2.5 * 3
        ElseIf ((COM215 >= 40) And (COM215 <= 49.9)) Then
            gpcom215 = 2.0 * 3
        Else
            gpcom215 = 1.99 * 3


        End If


        If ((COM216 >= 75) And (COM216 <= 100)) Then
            gpcom216 = 4 * 2
        ElseIf ((COM216 >= 70) And (COM216 <= 74.9)) Then
            gpcom216 = 3.5 * 2
        ElseIf ((COM216 >= 60) And (COM216 <= 69.9)) Then
            gpcom216 = 3.0 * 2
        ElseIf ((COM216 >= 50) And (COM216 <= 59.9)) Then
            gpcom216 = 2.5 * 2
        ElseIf ((COM216 >= 40) And (COM216 <= 49.9)) Then
            gpcom216 = 2.0 * 2
        Else
            gpcom216 = 1.99 * 2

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


        If ((GNS201 >= 75) And (GNS201 <= 100)) Then
            gpgns201 = 4 * 2
        ElseIf ((GNS201 >= 70) And (GNS201 <= 74.9)) Then
            gpgns201 = 3.5 * 2
        ElseIf ((GNS201 >= 60) And (GNS201 <= 69.9)) Then
            gpgns201 = 3.0 * 2
        ElseIf ((GNS201 >= 50) And (GNS201 <= 59.9)) Then
            gpgns201 = 2.5 * 2
        ElseIf ((GNS201 >= 40) And (GNS201 <= 49.9)) Then
            gpgns201 = 2.0 * 2
        Else
            gpgns201 = 1.99 * 2

        End If


        If ((SWS210 >= 75) And (SWS210 <= 100)) Then
            gpsws210 = 4 * 4
        ElseIf ((SWS210 >= 70) And (SWS210 <= 74.9)) Then
            gpsws210 = 3.5 * 4
        ElseIf ((SWS210 >= 60) And (SWS210 <= 69.9)) Then
            gpsws210 = 3.0 * 4
        ElseIf ((SWS210 >= 50) And (SWS210 <= 59.9)) Then
            gpsws210 = 2.5 * 4
        ElseIf ((SWS210 >= 40) And (SWS210 <= 49.9)) Then
            gpsws210 = 2.0 * 4
        Else
            gpsws210 = 1.99 * 4

        End If




        totalpoint = gpcom211 + gpcom212 + gpcom213 + gpcom214 + gpcom215 + gpcom216 + gpeed126 + gpgns201 + gpsws210
        totalUnit = 3 + 2 + 3 + 3 + 3 + 2 + 2 + 2 + 4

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
