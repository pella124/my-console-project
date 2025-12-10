Module Module1

    Sub Main()


        Dim GNS302, ENT326, CYS322, NCC321, NCC322, NCC323, NCC324, NCC325 As Double
        Dim gpgns302, gpent326, gpcys322, gpncc321, gpncc322, gpncc323, gpncc324, gpncc325, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 SECOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR  Communication in English III (GNS302  2UNITS )")
        GNS302 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR  Practice of Entrepreneurship I (ENT326 2UNITS)")
        ENT326 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR  Mobile Wireless Security (CYS322    3UNITS)")
        CYS322 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Routing and Switching 1 (NCC321  3UNITS )")
        NCC321 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE for Cloud Computing 1 (NCC322  3UNITS)")
        NCC322 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR  Advance Statistics for Computing  (NCC323  3UNITS)")
        NCC323 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR  Mandatory Skill Qualification 1 (NCC324  2UNITS)")
        NCC324 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FORS  Advanced Wireless Networks (NCC325  3UNITS)")
        NCC325 = Console.ReadLine()



        If ((GNS302 >= 75) And (GNS302 <= 100)) Then
            gpgns302 = 4 * 2
        ElseIf ((GNS302 >= 70) And (GNS302 <= 74.9)) Then
            gpgns302 = 3.5 * 2
        ElseIf ((GNS302 >= 60) And (GNS302 <= 69.9)) Then
            gpgns302 = 3.0 * 2
        ElseIf ((GNS302 >= 50) And (GNS302 <= 59.9)) Then
            gpgns302 = 2.5 * 2
        ElseIf ((GNS302 >= 40) And (GNS302 <= 49.9)) Then
            gpgns302 = 2.0 * 2
        Else
            gpgns302 = 1.99 * 2


        End If

        If ((ENT326 >= 75) And (ENT326 <= 100)) Then
            gpent326 = 4 * 2
        ElseIf ((ENT326 >= 70) And (ENT326 <= 74.9)) Then
            gpent326 = 3.5 * 2
        ElseIf ((ENT326 >= 60) And (ENT326 <= 69.9)) Then
            gpent326 = 3.0 * 2
        ElseIf ((ENT326 >= 50) And (ENT326 <= 59.9)) Then
            gpent326 = 2.5 * 2
        ElseIf ((ENT326 >= 40) And (ENT326 <= 49.9)) Then
            gpent326 = 2.0 * 2
        Else
            gpent326 = 1.99 * 2


        End If

        If ((CYS322 >= 75) And (CYS322 <= 100)) Then
            gpcys322 = 3.5 * 3
        ElseIf ((CYS322 >= 60) And (CYS322 <= 69.9)) Then
            gpcys322 = 3.0 * 3
        ElseIf ((CYS322 >= 50) And (CYS322 <= 59.9)) Then
            gpcys322 = 2.5 * 3
        ElseIf ((CYS322 >= 40) And (CYS322 <= 49.9)) Then
            gpcys322 = 2.0 * 3
        Else
            gpcys322 = 1.99 * 3

        End If

        If ((NCC321 >= 75) And (NCC321 <= 100)) Then
            gpncc321 = 4 * 3
        ElseIf ((NCC321 >= 70) And (NCC321 <= 74.9)) Then
            gpncc321 = 3.5 * 3
        ElseIf ((NCC321 >= 60) And (NCC321 <= 69.9)) Then
            gpncc321 = 3.0 * 3
        ElseIf ((NCC321 >= 50) And (NCC321 <= 59.9)) Then
            gpncc321 = 2.5 * 3
        ElseIf ((NCC321 >= 40) And (NCC321 <= 49.9)) Then
            gpncc321 = 2.0 * 3
        Else
            gpncc321 = 1.99 * 3
        End If


        If ((NCC322 >= 75) And (NCC322 <= 100)) Then
            gpncc322 = 4 * 3
        ElseIf ((NCC322 >= 70) And (NCC322 <= 74.9)) Then
            gpncc322 = 3.5 * 3
        ElseIf ((NCC322 >= 60) And (NCC322 <= 69.9)) Then
            gpncc322 = 3.0 * 3
        ElseIf ((NCC322 >= 50) And (NCC322 <= 59.9)) Then
            gpncc322 = 2.5 * 3
        ElseIf ((NCC322 >= 40) And (NCC322 <= 49.9)) Then
            gpncc322 = 2.0 * 3
        Else
            gpncc322 = 1.99 * 3

        End If


        If ((NCC323 >= 75) And (NCC323 <= 100)) Then
            gpncc323 = 4 * 3
        ElseIf ((NCC323 >= 70) And (NCC323 <= 74.9)) Then
            gpncc323 = 3.5 * 3
        ElseIf ((NCC323 >= 60) And (NCC323 <= 69.9)) Then
            gpncc323 = 3.0 * 3
        ElseIf ((NCC323 >= 50) And (NCC323 <= 59.9)) Then
            gpncc323 = 2.5 * 3
        ElseIf ((NCC323 >= 40) And (NCC323 <= 49.9)) Then
            gpncc323 = 2.0 * 3
        Else
            gpncc323 = 1.99 * 3

        End If


        If ((NCC324 >= 75) And (NCC324 <= 100)) Then
            gpncc324 = 4 * 2
        ElseIf ((NCC324 >= 70) And (NCC324 <= 74.9)) Then
            gpncc324 = 3.5 * 2
        ElseIf ((NCC324 >= 60) And (NCC324 <= 69.9)) Then
            gpncc324 = 3.0 * 2
        ElseIf ((NCC324 >= 50) And (NCC324 <= 59.9)) Then
            gpncc324 = 2.5 * 2
        ElseIf ((NCC324 >= 40) And (NCC324 <= 49.9)) Then
            gpncc324 = 2.0 * 2
        Else
            gpncc324 = 1.99 * 2
        End If

        If ((NCC325 >= 75) And (NCC325 <= 100)) Then
            gpncc325 = 4 * 3
        ElseIf ((NCC325 >= 70) And (NCC325 <= 74.9)) Then
            gpncc325 = 3.5 * 3
        ElseIf ((NCC325 >= 60) And (NCC325 <= 69.9)) Then
            gpncc325 = 3.0 * 3
        ElseIf ((NCC325 >= 50) And (NCC325 <= 59.9)) Then
            gpncc325 = 2.5 * 3
        ElseIf ((NCC325 >= 40) And (NCC325 <= 49.9)) Then
            gpncc325 = 2.0 * 3
        Else
            gpncc325 = 1.99 * 3

        End If



        totalpoint = gpgns302 + gpent326 + gpcys322 + gpncc321 + gpncc322 + gpncc323 + gpncc324 + gpncc325



        totalUnit = 2 + 2 + 3 + 3 + 3 + 3 + 2 + 3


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
