Module Module1

    Sub Main()

        Dim COM311, COM312, COM313, COM314, COM315, STA311, GNS301, STA314 As Double
        Dim gpcom311, gpcom312, gpcom313, gpcom314, gpcom315, gpsta311, gpgns301, gpsta314, totalpoint, totalUnit, gradePoint, choice, category As Double
        Dim grade As String

        Dim COM321, COM322, COM323, COM324, COM325, COM326, COM327, GNS302, EED326 As Double
        Dim gpcom321, gpcom322, gpcom323, gpcom324, gpcom325, gpcom326, gpcom327, gpgns302, gpeed326 As Double

        Dim COM411, COM412, COM413, COM414, COM415, EED413, GNS401 As Double
        Dim gpcom411, gpcom412, gpcom413, gpcom414, gpcom415, gpeed413, gpgns401 As Double

        Dim COM422, COM423, COM424, COM425, COM426, COM429 As Double
        Dim gpcom422, gpcom423, gpcom424, gpcom425, gpcom426, gpcom429 As Double
        Console.WriteLine("---------------------------------------------------------------------------------------")
        Console.WriteLine("MAPOLY COMPUTER SCIENCE HIGHER NATIONAL DIPLOMA GRADE POINT CALCULATOR ")
        Console.WriteLine("----------------------------------------------------------------------------------------")
        Console.WriteLine("PRESS 1 FOR HND 1 GRADE POINT CALCULATOR")
        Console.WriteLine("----------------------------------------------------------------------------------------")
        Console.WriteLine("PRESS 2 FOR HND 2 GRADE POINT CALCULATOR")
        category = Console.ReadLine()
        If (category = 1) Then
            Console.WriteLine("YOU HAVE SELECTED HND 1")
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENER 1 TO CALCULATE HND 1 FIRST SEMESTER GRADE POIN(GP)")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENER 2 TO CALCULATE HND 1 SECOND SEMESTER GRADE POIN(GP)")
        ElseIf (category = 2) Then
            Console.WriteLine("YOU HAVE SELECTED HND 2")
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER 3 TO CALCULATE HND 2 FIRST SEMESTER GRADE POIN(GP)")
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER 4 TO CALCULATE HND 2 SECOND SEMESTER GRADE POIN(GP)")
        Else
            Console.WriteLine("INALID PARAMITER! KINDLY FOLLOW THE INSTRUCTION GIVEN ABOVE ")
            choice = Console.ReadLine()
            Return
        End If


        If (choice = 1) Then
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 FIRST SEMESTER GRADE POIN(GP) CALCULATOR")
            Console.WriteLine("------------------------------------------------------------------------------------")

            Console.WriteLine("ENTER SCORE FOR OPERATING SYSTEM I (COM311  3UNITS )")
            COM311 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR DATABASE DESIGN I(COM312 3UNITS)")
            COM312 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER COMPUTER PROGRAMMING USING C++ (COM313 3UNITS)")
            COM313 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPUTER ARCHITECHTURE (COM314  3UNITS )")
            COM314 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR PYTHON PROGRAMMING LANGUGE (COM315  3UNITS)")
            COM315 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR STATISTICALTHEORY III (STA311  2UNITS)")
            STA311 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR USE OF ENGLISH III (GNS301  2UNITS)")
            GNS301 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR VALUE FOR OPERATIONS RESEARCH I(STA314  2UNITS)")
            STA314 = Console.ReadLine()

            If ((COM311 > 100) Or (COM312 > 100) Or (COM313 > 100) Or (COM314 > 100) Or (COM315 > 100) Or (STA311 > 100) Or (STA311 > 100) Or (GNS301 > 100) Or (STA314 > 100)) Then
                Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
            Else
                gpcom311 = MyFunction.mapolyGradepoint(COM311, 3)
                gpcom312 = MyFunction.mapolyGradepoint(COM312, 3)
                gpcom313 = MyFunction.mapolyGradepoint(COM313, 3)
                gpcom314 = MyFunction.mapolyGradepoint(COM314, 3)
                gpcom315 = MyFunction.mapolyGradepoint(COM315, 3)
                gpsta311 = MyFunction.mapolyGradepoint(STA311, 2)
                gpgns301 = MyFunction.mapolyGradepoint(GNS301, 2)
                gpsta314 = MyFunction.mapolyGradepoint(STA314, 2)

                totalpoint = gpcom311 + gpcom312 + gpcom313 + gpcom314 + gpcom315 + gpsta311 + gpgns301 + gpsta314
                totalUnit = 21

            End If
        ElseIf (choice = 2) Then

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 SECOND SEMESTER GRADE POIN(GP) CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR OPERATINF SYSTEM II (COM321  3UNITS )")
            COM321 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR DATABASE DESIGN (COM322 3UNITS)")
            COM322 = Console.ReadLine()

            Console.WriteLine("SCORE FOR ASSEMBLY LANGUAGE (COM323    2UNITS)")
            COM323 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO SOFTWARE ENGINEERING (COM324  3UNITS )")
            COM324 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO HUMAN-COMPUTER INTERFACE (COM3255  3UNITS)")
            COM325 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR MOBILE APPLICATOIN DEVELOPMENT  (COM326  3UNITS)")
            COM326 = Console.ReadLine()
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR INTRODUCTION ARTIFICAIL INTELLIGENT  (COM327  3UNITS)")
            COM327 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTERSCORE FOR COMMUNICATION IN ENGLISH III(GNS302  2UNITS)")
            GNS302 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR ENTERPRENUERSHIP DEVELOPMENT (EED326  2UNITS)")
            EED326 = Console.ReadLine()
            If ((COM321 > 100) Or (COM322 > 100) Or (COM323 > 100) Or (COM324 > 100) Or (COM325 > 100) Or (COM326 > 100) Or (COM327 > 100) Or (GNS302 > 100) Or (EED326 > 100)) Then
                Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
            Else
                gpcom321 = MyFunction.mapolyGradepoint(COM321, 3)
                gpcom322 = MyFunction.mapolyGradepoint(COM322, 3)
                gpcom323 = MyFunction.mapolyGradepoint(COM323, 2)
                gpcom324 = MyFunction.mapolyGradepoint(COM324, 3)
                gpcom325 = MyFunction.mapolyGradepoint(COM325, 3)
                gpcom326 = MyFunction.mapolyGradepoint(COM326, 3)
                gpcom327 = MyFunction.mapolyGradepoint(COM327, 3)
                gpgns302 = MyFunction.mapolyGradepoint(GNS302, 2)
                gpeed326 = MyFunction.mapolyGradepoint(EED326, 2)
                totalpoint = gpcom321 + gpcom322 + gpcom323 + gpcom324 + gpcom325 + gpcom326 + gpcom327 + gpgns302 + gpeed326
                totalUnit = 24

            End If

        ElseIf (choice = 3) Then

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 FIRST SEMESTER GRADE POIN(GP) CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER SCORE FOR WEB DEVELOPMENT (COM411  3UNITS )")
            COM411 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR PROJECT MANAGEMENT (COM412 2UNITS)")
            COM412 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPILER CONSTRUCTOR (COM413    3UNITS)")
            COM413 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR DATA COMMUNICATION AND NETWORK (COM414  3UNITS )")
            COM414 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE MULTIMIMEDAI (COM415  3UNITS)")
            COM415 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR ENTREPRENEURSHIP DEVELOPMENT  (EED413  2UNITS)")
            EED413 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR USE OF ENGLISH IV (GNS401  2UNITS)")
            GNS401 = Console.ReadLine()
            If ((COM411 > 100) Or (COM412 > 100) Or (COM413 > 100) Or (COM414 > 100) Or (COM415 > 100) Or (EED413 > 100) Or (GNS401 > 100)) Then
                Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
            Else
                gpcom411 = MyFunction.mapolyGradepoint(COM411, 3)
                gpcom412 = MyFunction.mapolyGradepoint(COM412, 2)
                gpcom413 = MyFunction.mapolyGradepoint(COM413, 3)
                gpcom414 = MyFunction.mapolyGradepoint(COM414, 3)
                gpcom415 = MyFunction.mapolyGradepoint(COM415, 3)
                gpeed413 = MyFunction.mapolyGradepoint(EED413, 2)
                gpgns401 = MyFunction.mapolyGradepoint(GNS401, 2)

                totalpoint = gpcom411 + gpcom412 + gpcom413 + gpcom414 + gpcom415 + gpeed413 + gpgns401
                totalUnit = 18

            End If
        ElseIf (choice = 4) Then
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 SECOND SEMESTER GRADE POIN(GP)CALCULATOR")
            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPUTER GRAPHICS AND ANIMATIONS (COM422  3UNITS )")
            COM422 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR EXPERT SYSTEM AND MACHINE LEARNING (COM423 3UNITS)")
            COM423 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR ETHICAL AND PROFESSIONAL PRATICE (COM424    2UNITS)")
            COM424 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR SEMINAR ON EMERGING TECHNOLOGIES (COM425  2UNITS )")
            COM425 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR COMPUTER SECURITY (COM426  2UNITS)")
            COM426 = Console.ReadLine()

            Console.WriteLine("------------------------------------------------------------------------------------")
            Console.WriteLine("ENTER SCORE FOR PROJECT  (COM429  4UNITS)")
            COM429 = Console.ReadLine()
            If ((COM422 > 100) Or (COM423 > 100) Or (COM424 > 100) Or (COM425 > 100) Or (COM426 > 100) Or (COM429 > 100)) Then
                Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
            Else
                gpcom422 = MyFunction.mapolyGradepoint(COM422, 3)
                gpcom423 = MyFunction.mapolyGradepoint(COM423, 3)
                gpcom424 = MyFunction.mapolyGradepoint(COM424, 2)
                gpcom425 = MyFunction.mapolyGradepoint(COM425, 2)
                gpcom426 = MyFunction.mapolyGradepoint(COM426, 2)
                gpcom429 = MyFunction.mapolyGradepoint(COM429, 4)

                totalpoint = gpcom422 + gpcom423 + gpcom424 + gpcom425 + gpcom426 + gpcom429
                totalUnit = 16
            End If
        Else
            Console.WriteLine("INVALID OPTION! KINDLY FOLLOW THE INSTRUCTION ABOVE")
            Console.ReadLine()
        End If

        gradePoint = totalpoint / totalUnit

        If ((gradePoint >= 3.5) And (gradePoint <= 4.0)) Then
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

        Console.WriteLine("------------------------------------------------------------------------------------")
        Console.WriteLine("YOUR TOTAL POINT IS " & totalpoint)
        Console.WriteLine("------------------------------------------------------------------------------------")
        Console.WriteLine("YOUR GRADE POINT IS " & Math.Round(gradePoint, 2).ToString("N"))
        Console.WriteLine(" GRADE  : " & grade)


        Console.ReadLine()

    End Sub

End Module
