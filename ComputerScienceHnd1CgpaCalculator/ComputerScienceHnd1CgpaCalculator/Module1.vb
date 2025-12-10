Module Module1

    Sub Main()

        Dim COM311, COM312, COM313, COM314, COM315, STA311, GNS301, STA314 As Double
        Dim gpcom311, gpcom312, gpcom313, gpcom314, gpcom315, gpsta311, gpgns301, gpsta314, totalpoint, totalUnit, gradePoint As Double
        Dim grade As String

        Dim repeat As String
        repeat = "YES"
        Do Until (repeat = "NO") Or (repeat = "no")


            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 FIRST SEMESTER CGPA CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER OPERATING SYSTEM I (COM311  3UNITS )")
            COM311 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR DATABASE DESIGN I(COM312 3UNITS)")
            COM312 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER COMPUTER PROGRAMMING USING C++ (COM313 3UNITS)")
            COM313 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPUTER ARCHITECHTURE (COM314  3UNITS )")
            COM314 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR PYTHON PROGRAMMING LANGUGE (COM315  3UNITS)")
            COM315 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR STATISTICALTHEORY III (STA311  2UNITS)")
            STA311 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR USE OF ENGLISH III (GNS301  2UNITS)")
            GNS301 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR OPERATIONS RESEARCH I(STA314  2UNITS)")
            STA314 = Console.ReadLine()



            If ((COM311 >= 75) And (COM311 <= 100)) Then
                gpcom311 = 4 * 3
            ElseIf ((COM311 >= 70) And (COM311 <= 74.9)) Then
                gpcom311 = 3.5 * 3
            ElseIf ((COM311 >= 60) And (COM311 <= 69.9)) Then
                gpcom311 = 3.0 * 3
            ElseIf ((COM311 >= 50) And (COM311 <= 59.9)) Then
                gpcom311 = 2.5 * 3
            ElseIf ((COM311 >= 40) And (COM311 <= 49.9)) Then
                gpcom311 = 2.0 * 3
            Else
                gpcom311 = 1.99 * 3


            End If

            If ((COM312 >= 75) And (COM312 <= 100)) Then
                gpcom312 = 4 * 3
            ElseIf ((COM312 >= 70) And (COM312 <= 74.9)) Then
                gpcom312 = 3.5 * 3
            ElseIf ((COM312 >= 60) And (COM312 <= 69.9)) Then
                gpcom312 = 3.0 * 3
            ElseIf ((COM312 >= 50) And (COM312 <= 59.9)) Then
                gpcom312 = 2.5 * 3
            ElseIf ((COM312 >= 40) And (COM312 <= 49.9)) Then
                gpcom312 = 2.0 * 3
            Else
                gpcom312 = 1.99 * 3


            End If

            If ((COM313 >= 75) And (COM313 <= 100)) Then
                gpcom313 = 4 * 3
            ElseIf ((COM313 >= 60) And (COM313 <= 69.9)) Then
                gpcom313 = 3.0 * 3
            ElseIf ((COM313 >= 50) And (COM313 <= 59.9)) Then
                gpcom313 = 2.5 * 3
            ElseIf ((COM313 >= 40) And (COM313 <= 49.9)) Then
                gpcom313 = 2.0 * 3
            Else
                gpcom313 = 1.99 * 3

            End If

            If ((COM314 >= 75) And (COM314 <= 100)) Then
                gpcom314 = 4 * 3
            ElseIf ((COM314 >= 70) And (COM314 <= 74.9)) Then
                gpcom314 = 3.5 * 3
            ElseIf ((COM314 >= 60) And (COM314 <= 69.9)) Then
                gpcom314 = 3.0 * 3
            ElseIf ((COM314 >= 50) And (COM314 <= 59.9)) Then
                gpcom314 = 2.5 * 3
            ElseIf ((COM314 >= 40) And (COM314 <= 49.9)) Then
                gpcom314 = 2.0 * 3
            Else
                gpcom314 = 1.99 * 3
            End If


            If ((COM315 >= 75) And (COM315 <= 100)) Then
                gpcom315 = 4 * 3
            ElseIf ((COM315 >= 70) And (COM315 <= 74.9)) Then
                gpcom315 = 3.5 * 3
            ElseIf ((COM315 >= 60) And (COM315 <= 69.9)) Then
                gpcom315 = 3.0 * 3
            ElseIf ((COM315 >= 50) And (COM315 <= 59.9)) Then
                gpcom315 = 2.5 * 3
            ElseIf ((COM315 >= 40) And (COM315 <= 49.9)) Then
                gpcom315 = 2.0 * 3
            Else
                gpcom315 = 1.99 * 3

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


            totalpoint = gpcom311 + gpcom312 + gpcom313 + gpcom314 + gpcom315 + gpsta311 + gpgns301 + gpsta314
            totalUnit = 21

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


            Console.WriteLine()
            Console.Write("Do you want to calculate again? (YES/NO): ")
            repeat = Console.ReadLine()


        Loop
        Console.WriteLine()
        Console.WriteLine("THANK YOU FOR USING THIS CALCULATOR.")

        Console.ReadLine()
    End Sub

End Module
