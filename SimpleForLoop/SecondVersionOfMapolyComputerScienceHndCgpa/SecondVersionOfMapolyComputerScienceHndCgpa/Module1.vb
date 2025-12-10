Module Module1

    Sub Main()

        Dim GNS301, NCC311, NCC312, NCC313, NCC314, NCC315, NCC316, STA311, STA314, choice As Double
        Dim gpgns301, gpncc311, gpncc312, gpncc313, gpncc314, gpncc315, gpncc316, gpsta311, gpsta314, totalpoint, totalUnit, gradePoint As Double

        Dim GNS302, ENT326, CYS322, NCC321, NCC322, NCC323, NCC324, NCC325 As Double
        Dim gpgns302, gpent326, gpcys322, gpncc321, gpncc322, gpncc323, gpncc324, gpncc325 As Double

        Dim COM411, COM412, COM413, COM414, COM415, EED413, GNS401 As Double
        Dim gpcom411, gpcom412, gpcom413, gpcom414, gpcom415, gpeed413, gpgns401 As Double

        Dim COM422, COM423, COM424, COM425, COM426, COM429 As Double
        Dim gpcom422, gpcom423, gpcom424, gpcom425, gpcom426, gpcom429 As Double

        Dim grade, invalid As String

        Console.WriteLine("---------------------------------------------------")
        Console.WriteLine("    MAPOLY COMPUTER SCIENCE HND CGPA CALCULATOR")
        Console.WriteLine("---------------------------------------------------")

        Console.WriteLine("PRESS 1 TO CALCULATE FOR HND1 FIRST SEMESTER ")
        Console.WriteLine("PRESS 2 TO CALCULATE FOR HND1 SECOND  SEMESTER ")
        Console.WriteLine("PRESS 3 TO CALCULATE FOR HND2 FIRST  SEMESTER ")
        Console.WriteLine("PRESS 4 TO CALCULATE FOR HND2 SECOND  SEMESTER ")
        choice = Console.ReadLine()
        If (choice = 1) Then
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 FIRST SEMESTER CGPA CALCULATOR")
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Use of English III (GNS301  2UNITS )")
            GNS301 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Networking Essentials(NCC311 3UNITS)")
            NCC311 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Virtualization and Cloud Migration (NCC312    3UNITS)")
            NCC312 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Operating System for Network Environment (NCC314  3UNITS )")
            NCC313 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE for  Wireless Communication Systems(NCC315  3UNITS)")
            NCC314 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Computer Architecture  (NCC316  3UNITS)")
            NCC315 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Python Programming Basics (NCC316  2UNITS)")
            NCC316 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FORStatistical Theory III (STA311  2UNITS)")
            STA311 = Console.ReadLine()
            Console.WriteLine("---------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Operations Research I(STA314  2UNITS)")
            STA314 = Console.ReadLine()

            gpgns301 = MyFunction.mapolygradepoint(GNS301, 2)
            gpncc311 = MyFunction.mapolygradepoint(NCC311, 3)
            gpncc312 = MyFunction.mapolygradepoint(NCC312, 3)
            gpncc313 = MyFunction.mapolygradepoint(NCC313, 3)
            gpncc314 = MyFunction.mapolygradepoint(NCC314, 3)
            gpncc315 = MyFunction.mapolygradepoint(NCC315, 3)
            gpncc316 = MyFunction.mapolygradepoint(NCC315, 2)
            gpsta311 = MyFunction.mapolygradepoint(STA311, 2)
            gpsta314 = MyFunction.mapolygradepoint(STA314, 2)

            totalpoint = gpgns301 + gpncc311 + gpncc312 + gpncc313 + gpncc314 + gpncc315 + gpncc316 + gpsta311 + gpsta314
            totalUnit = 23
        ElseIf (choice = 2) Then
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 SECOND SEMESTER CGPA CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR  Communication in English III (GNS302  2UNITS )")
            GNS302 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR  Practice of Entrepreneurship I (ENT326 2UNITS)")
            ENT326 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR  Mobile Wireless Security (CYS322    3UNITS)")
            CYS322 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR Routing and Switching 1 (NCC321  3UNITS )")
            NCC321 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE for Cloud Computing 1 (NCC322  3UNITS)")
            NCC322 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR  Advance Statistics for Computing  (NCC323  3UNITS)")
            NCC323 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR  Mandatory Skill Qualification 1 (NCC324  2UNITS)")
            NCC324 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FORS  Advanced Wireless Networks (NCC325  3UNITS)")
            NCC325 = Console.ReadLine()

            gpgns302 = MyFunction.mapolygradepoint(GNS302, 2)
            gpent326 = MyFunction.mapolygradepoint(ENT326, 2)
            gpcys322 = MyFunction.mapolygradepoint(CYS322, 3)
            gpncc322 = MyFunction.mapolygradepoint(NCC321, 3)
            gpncc322 = MyFunction.mapolygradepoint(NCC322, 3)
            gpncc323 = MyFunction.mapolygradepoint(NCC323, 3)
            gpncc324 = MyFunction.mapolygradepoint(NCC324, 2)
            gpncc325 = MyFunction.mapolygradepoint(NCC325, 3)

            totalUnit = 21
            totalpoint = gpgns302 + gpent326 + gpcys322 + gpncc321 + gpncc322 + gpncc323 + gpncc324 + gpncc325

        ElseIf (choice = 3) Then
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 FIRST SEMESTER CGPA CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR WEB DEVELOPMENT (COM411  3UNITS )")
            COM411 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR PROJECT MANAGEMENT (COM412 2UNITS)")
            COM412 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPILER CONSTRUCTOR (COM413    3UNITS)")
            COM413 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR DATA COMMUNICATION AND NETWORK (COM414  3UNITS )")
            COM414 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE MULTIMIMEDAI (COM415  3UNITS)")
            COM415 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR ENTREPRENEURSHIP DEVELOPMENT  (EED413  2UNITS)")
            EED413 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR USE OF ENGLISH IV (GNS401  3UNITS)")
            GNS401 = Console.ReadLine()

            gpcom411 = MyFunction.mapolygradepoint(COM411, 3)
            gpcom412 = MyFunction.mapolygradepoint(COM412, 2)
            gpcom413 = MyFunction.mapolygradepoint(COM413, 3)
            gpcom414 = MyFunction.mapolygradepoint(COM414, 3)
            gpcom415 = MyFunction.mapolygradepoint(COM415, 3)
            gpeed413 = MyFunction.mapolygradepoint(EED413, 2)
            gpgns401 = MyFunction.mapolygradepoint(GNS401, 2)

            totalpoint = gpcom411 + gpcom412 + gpcom413 + gpcom414 + gpcom415 + gpeed413 + gpgns401
            totalUnit = 18

        ElseIf (choice = 4) Then
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 SECOND SEMESTER CGPA CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPUTER GRAPHICS AND ANIMATIONS (COM422  3UNITS )")
            COM422 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR EXPERT SYSTEM AND MACHINE LEARNING (COM423 3UNITS)")
            COM423 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine(" ENTER SCORE FOR ETHICAL AND PROFESSIONAL PRATICE (COM424    2UNITS)")
            COM424 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR SEMINAR ON EMERGING TECHNOLOGIES (COM425  2UNITS )")
            COM425 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPUTER SECURITY (COM426  2UNITS)")
            COM426 = Console.ReadLine()
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR PROJECT  (COM429  4UNITS)")
            COM429 = Console.ReadLine()

            gpcom422 = MyFunction.mapolygradepoint(COM422, 3)
            gpcom423 = MyFunction.mapolygradepoint(COM423, 3)
            gpcom424 = MyFunction.mapolygradepoint(COM424, 2)
            gpcom425 = MyFunction.mapolygradepoint(COM425, 2)
            gpcom425 = MyFunction.mapolygradepoint(COM426, 2)
            gpcom429 = MyFunction.mapolygradepoint(COM429, 4)
            totalpoint = gpcom422 + gpcom423 + gpcom424 + gpcom425 + gpcom426 + gpcom429
            totalUnit = 16

        Else
            Console.WriteLine("   YOU ENTER INVALID OPTION")
            invalid = Console.ReadLine()
        End If

        gradePoint = totalpoint / totalUnit

        If ((gradePoint >= 3.5) And (gradePoint <= 4.0)) Then
            grade = "distintion"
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
        Console.WriteLine("   YOUR TOTAL POINT IS " & totalpoint)
        Console.WriteLine("--------------------------------------")
        Console.WriteLine("   YOUR GRADE POINT IS " & Math.Round(gradePoint, 2).ToString("N"))


        Console.WriteLine("   GRADE  : " & grade)

        Console.ReadLine()
    End Sub

End Module
