Module Module1

    Sub Main()

        Dim GNS301, NCC311, NCC312, NCC313, NCC314, NCC315, NCC316, STA311, STA314 As Double
        Dim gpgns301, gpncc311, gpncc312, gpncc313, gpncc314, gpncc315, gpncc316, gpsta311, gpsta314, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Use of English III (GNS301  2UNITS )")
        GNS301 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Networking Essentials(NCC311 3UNITS)")
        NCC311 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Virtualization and Cloud Migration (NCC312    3UNITS)")
        NCC312 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Operating System for Network Environment (NCC314  3UNITS )")
        NCC313 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE for  Wireless Communication Systems(NCC315  3UNITS)")
        NCC314 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Computer Architecture  (NCC316  3UNITS)")
        NCC315 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Python Programming Basics (NCC316  3UNITS)")
        NCC316 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FORStatistical Theory III (STA311  2UNITS)")
        STA311 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR Operations Research I(STA314  2UNITS)")
        STA314 = Console.ReadLine()



        If ((GNS301 >= 75) And (GNS301 <= 100)) Then
            gpgns301 = 4 * 2
        ElseIf ((GNS301 >= 70) And (GNS301 <= 74.9)) Then
            gpgns301 = 3.5 * 2
        ElseIf ((GNS301 >= 60) And (GNS301 <= 69.9)) Then
            gpgns301 = 3.0 * 2
        ElseIf ((GNS301 >= 50) And (GNS301 <= 59.9)) Then
            gpgns301 = 2.5 * 2
        ElseIf ((GNS301 >= 40) And (GNS301 <= 49.9)) Then
            gpgns301 = 2.0 * 2
        Else
            gpgns301 = 1.99 * 2


        End If

        If ((NCC311 >= 75) And (NCC311 <= 100)) Then
            gpncc311 = 4 * 3
        ElseIf ((NCC311 >= 70) And (NCC311 <= 74.9)) Then
            gpncc311 = 3.5 * 3
        ElseIf ((NCC311 >= 60) And (NCC311 <= 69.9)) Then
            gpncc311 = 3.0 * 3
        ElseIf ((NCC311 >= 50) And (NCC311 <= 59.9)) Then
            gpncc311 = 2.5 * 3
        ElseIf ((NCC311 >= 40) And (NCC311 <= 49.9)) Then
            gpncc311 = 2.0 * 3
        Else
            gpncc311 = 1.99 * 3


        End If

        If ((NCC312 >= 75) And (NCC312 <= 100)) Then
            gpncc312 = 3.5 * 3
        ElseIf ((NCC312 >= 60) And (NCC312 <= 69.9)) Then
            gpncc312 = 3.0 * 3
        ElseIf ((NCC312 >= 50) And (NCC312 <= 59.9)) Then
            gpncc312 = 2.5 * 3
        ElseIf ((NCC312 >= 40) And (NCC312 <= 49.9)) Then
            gpncc312 = 2.0 * 3
        Else
            gpncc312 = 1.99 * 3

        End If

        If ((NCC313 >= 75) And (NCC313 <= 100)) Then
            gpncc313 = 4 * 3
        ElseIf ((NCC313 >= 70) And (NCC313 <= 74.9)) Then
            gpncc313 = 3.5 * 3
        ElseIf ((NCC313 >= 60) And (NCC313 <= 69.9)) Then
            gpncc313 = 3.0 * 3
        ElseIf ((NCC313 >= 50) And (NCC313 <= 59.9)) Then
            gpncc313 = 2.5 * 3
        ElseIf ((NCC313 >= 40) And (NCC313 <= 49.9)) Then
            gpncc313 = 2.0 * 3
        Else
            gpncc313 = 1.99 * 3
        End If


        If ((NCC314 >= 75) And (NCC314 <= 100)) Then
            gpncc314 = 4 * 3
        ElseIf ((NCC314 >= 70) And (NCC314 <= 74.9)) Then
            gpncc314 = 3.5 * 3
        ElseIf ((NCC314 >= 60) And (NCC314 <= 69.9)) Then
            gpncc314 = 3.0 * 3
        ElseIf ((NCC314 >= 50) And (NCC314 <= 59.9)) Then
            gpncc314 = 2.5 * 3
        ElseIf ((NCC314 >= 40) And (NCC314 <= 49.9)) Then
            gpncc314 = 2.0 * 3
        Else
            gpncc314 = 1.99 * 3

        End If


        If ((NCC315 >= 75) And (NCC315 <= 100)) Then
            gpncc315 = 4 * 3
        ElseIf ((NCC315 >= 70) And (NCC315 <= 74.9)) Then
            gpncc315 = 3.5 * 3
        ElseIf ((NCC315 >= 60) And (NCC315 <= 69.9)) Then
            gpncc315 = 3.0 * 3
        ElseIf ((NCC315 >= 50) And (NCC315 <= 59.9)) Then
            gpncc315 = 2.5 * 3
        ElseIf ((NCC315 >= 40) And (NCC315 <= 49.9)) Then
            gpncc315 = 2.0 * 3
        Else
            gpncc315 = 1.99 * 3

        End If


        If ((NCC316 >= 75) And (NCC316 <= 100)) Then
            gpncc316 = 4 * 2
        ElseIf ((NCC316 >= 70) And (NCC316 <= 74.9)) Then
            gpncc316 = 3.5 * 2
        ElseIf ((NCC316 >= 60) And (NCC316 <= 69.9)) Then
            gpncc316 = 3.0 * 2
        ElseIf ((NCC316 >= 50) And (NCC316 <= 59.9)) Then
            gpncc316 = 2.5 * 2
        ElseIf ((NCC316 >= 40) And (NCC316 <= 49.9)) Then
            gpncc316 = 2.0 * 2
        Else
            gpncc316 = 1.99 * 2
        End If

        If ((STA311 >= 75) And (STA311 <= 100)) Then
            gpsta311 = 4 * 2
        ElseIf ((STA311 >= 70) And (STA311 <= 74.9)) Then
            gpsta311 = 3.5 * 2
        ElseIf ((STA311 >= 60) And (STA311 <= 69.9)) Then
            gpsta311 = 3.0 * 2
        ElseIf ((STA311 >= 50) And (STA311 <= 59.9)) Then
            gpsta311 = 2.5 * 2
        ElseIf ((STA311 >= 40) And (STA311 <= 49.9)) Then
            gpsta311 = 2.0 * 2
        Else
            gpsta311 = 1.99 * 2

        End If


        If ((STA314 >= 75) And (STA314 <= 100)) Then
            gpsta314 = 4 * 2
        ElseIf ((STA314 >= 70) And (STA314 <= 74.9)) Then
            gpsta314 = 3.5 * 2
        ElseIf ((STA314 >= 60) And (STA314 <= 69.9)) Then
            gpsta314 = 3.0 * 2
        ElseIf ((STA314 >= 50) And (STA314 <= 59.9)) Then
            gpsta314 = 2.5 * 2
        ElseIf ((STA314 >= 40) And (STA314 <= 49.9)) Then
            gpsta314 = 2.0 * 2
        Else
            gpsta314 = 1.99 * 2

        End If


        totalpoint = gpgns301 + gpncc311 + gpncc312 + gpncc313 + gpncc314 + gpncc315 + gpncc316 + gpsta311 + gpsta314



        totalUnit = 2 + 3 + 3 + 3 + 3 + 3 + 2 + 2 + 2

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
        Console.WriteLine("   YOUR GRADE POINT IS " & Math.Round(gradePoint, 2).ToString("N"))
        Console.WriteLine(" GRADE  : " & grade)

        Console.ReadLine()
    End Sub

End Module
