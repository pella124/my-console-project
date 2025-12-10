Module Module1

    Sub Main()
        Dim SWD101, DA102, NT103, WAD104, MAD105, UIUX106, totalPoint, gradePoint, totalunit As Double
        Dim gpswd101, gpda102, gpnt103, gpwad104, gpmad105, gpuiux106 As Double
        Dim grade As String

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("4REAL GLOBAL GRADE POINT CALCULATOR")
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER SCORE FOR SOFTWAREE DEVELPMENT (SWD101  4UNITS )")
        SWD101 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER SCORE FOR DATA ANALYSIS  (DA102 3UNITS)")
        DA102 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER SCORE FOR NETWORKING (NT103    4UNITS)")
        NT103 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER SCORE FOR WEB APPLICATION DEVELOPMENT (WAD104   4UNITS )")
        WAD104 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER SCORE FOR MOBILE APPLICATION DEVELOPMENT (MAD105  4UNITS)")
        MAD105 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER SCORE FOR USER INTERFACE/USER EXPERIENCE (UIUX106  2UNITS)")
        UIUX106 = Console.ReadLine()

        If ((SWD101 > 100) Or (DA102 > 100) Or (NT103 > 100) Or (WAD104 > 100) Or (MAD105 > 100) Or (UIUX106 > 100)) Then
            Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
        Else

            gpswd101 = MyFunction.gradePoint(SWD101, 3)
            gpda102 = MyFunction.gradePoint(DA102, 4)
            gpnt103 = MyFunction.gradePoint(NT103, 3)
            gpwad104 = MyFunction.gradePoint(WAD104, 4)
            gpmad105 = MyFunction.gradePoint(MAD105, 4)
            gpuiux106 = MyFunction.gradePoint(UIUX106, 2)

            totalPoint = gpswd101 + gpda102 + gpnt103 + gpwad104 + gpmad105 + gpuiux106

            totalunit = 20

            gradePoint = totalPoint / totalunit

            If ((gradePoint >= 3.5) And (gradePoint >= 4.0)) Then
                grade = "Distintion"
            ElseIf ((gradePoint >= 3.0) And (gradePoint < 3.5)) Then
                grade = "Upper Credit"
            ElseIf ((gradePoint >= 2.5) And (gradePoint < 3.0)) Then
                grade = "Lower Credit"
            ElseIf ((gradePoint >= 2.0) And (gradePoint < 2.5)) Then
                grade = "Pass"
            Else
                grade = "Fail"
            End If

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("YOUR TOTAL POINT IS " & totalPoint)
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("YOUR TOTAL GRADE POINT IS " & Math.Round((gradePoint), 2) & " " & grade)
        End If





        Console.ReadLine()

    End Sub

End Module
