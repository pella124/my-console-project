Module Module1

    Sub Main()

        Dim com111, com112, com113, com114, com115, GNS101, GNS111, MTH111 As Double
        Dim gpcom111, gpcom112, gpcom113, gpcom114, gpcom115, gpgns101, gpgns111, gpmth111, totalpoint, totalUnit, gradePoint, category, choice, score As Double

        Dim COM121, COM122, COM123, COM124, COM125, COM126, EED126, GNS102, GNS121, GNS228 As Double
        Dim gpcom121, gpcom122, gpcom123, gpcom124, gpcom125, gpcom126, gpeed126, gpgns102, gpgns121, gpgns228 As Double

        Dim COM211, COM212, COM213, COM214, COM215, COM216, ED126, GNS201, SWS210 As Double
        Dim gpcom211, gpcom212, gpcom213, gpcom214, gpcom215, gpcom216, gped126, gpgns201, gpsws210 As Double

        Dim COM221, COM222, COM223, COM224, COM225, COM226, COM229, GNS202 As Double
        Dim gpcom221, gpcom222, gpcom223, gpcom224, gpcom225, gpcom226, gpcom229, gpgns202 As Double

        Dim COM311, COM312, COM313, COM314, COM315, STA311, GNS301, STA314 As Double
        Dim gpcom311, gpcom312, gpcom313, gpcom314, gpcom315, gpsta311, gpgns301, gpsta314 As Double
        Dim grade As String

        Dim COM321, COM322, COM323, COM324, COM325, COM326, COM327, GNS302, EED326 As Double
        Dim gpcom321, gpcom322, gpcom323, gpcom324, gpcom325, gpcom326, gpcom327, gpgns302, gpeed326 As Double

        Dim COM411, COM412, COM413, COM414, COM415, EED413, GNS401 As Double
        Dim gpcom411, gpcom412, gpcom413, gpcom414, gpcom415, gpeed413, gpgns401 As Double

        Dim COM422, COM423, COM424, COM425, COM426, COM429 As Double
        Dim gpcom422, gpcom423, gpcom424, gpcom425, gpcom426, gpcom429 As Double

        Dim repeat As String
        repeat = "YES"
        Do Until (repeat = "NO") Or (repeat = "no")

            Console.WriteLine("MAPOLY COMPUTER SCIENCE GRADE POIN(GP) CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER 1 FOR ND CATEGORY")
            Console.WriteLine("ENTER 2 FOR HND CATEGORY")
            category = Console.ReadLine()
            If (category = 1) Then
                Console.WriteLine("PRESS 1 TO CALCULATE ND1 FIRST SEMESTER ")
                Console.WriteLine("PRESS 2 TO CALCULATE ND1 SECOND SEMESTER ")
                Console.WriteLine("PRESS 3 TO CALCULATE ND2 FIRST SEMESTER ")
                Console.WriteLine("PRESS 4 TO CALCULATE ND2 SECOND SEMESTER ")
                choice = Console.ReadLine()
            ElseIf (category = 2) Then
                Console.WriteLine("PRESS 5 TO CALCULATE HND1 FIRST SEMESTER ")
                Console.WriteLine("PRESS 6 TO CALCULATE HND1 SECOND SEMESTER ")
                Console.WriteLine("PRESS 7 TO CALCULATE HND2 FIRST SEMESTER ")
                Console.WriteLine("PRESS 8 TO CALCULATE HND2 SECOND SEMESTER ")
                choice = Console.ReadLine()
            Else
                Console.WriteLine("YOU ENTERED AN IVALID CATEGORY")
                Console.ReadLine()
                Return
            End If
            If (choice = 1) Then
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO COMPUTING (COM111  3UNITS )")
                com111 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO DIGITAL ELECTONICS  (COM112 3UNITS)")
                com112 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO PROGRAMMING (COM113    3UNITS)")
                com113 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO STATISTIC IN COMPUTING(COM114  2UNITS )")
                com114 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO COMPUTER APPLICATION PROCESS (COM115  3UNITS)")
                com115 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR USE OF ENGLISH LANGUAGE (GNS101  2UNITS)")
                GNS101 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR CITIZENSHIP EDUCATE  (GNS111  2UNITS)")
                GNS111 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR LOGICAL/LENEAR ALGIBRAL (MTH111  2UNITS)")
                MTH111 = Console.ReadLine()
                If ((com111 > 100) Or (com112 > 100) Or (com113 > 100) Or (com114 > 100) Or (com115 > 100) Or (GNS101 > 100) Or (GNS111 > 100) Or (MTH111 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom111 = MyFunction.mapoly(com111, 3)
                    gpcom112 = MyFunction.mapoly(com112, 3)
                    gpcom113 = MyFunction.mapoly(com113, 3)
                    gpcom114 = MyFunction.mapoly(com114, 2)
                    gpcom115 = MyFunction.mapoly(com115, 3)
                    gpgns101 = MyFunction.mapoly(GNS101, 2)
                    gpgns111 = MyFunction.mapoly(GNS111, 2)
                    gpmth111 = MyFunction.mapoly(MTH111, 2)

                    totalpoint = gpcom111 + gpcom112 + gpcom113 + gpcom114 + gpcom115 + gpgns111 + gpgns101 + gpmth111
                    totalUnit = 20
                End If
            ElseIf (choice = 2) Then

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE ND1 SECOND SEMESTER GRADE POIN(GP) CALCULATOR")
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR PRAGRAMING USING C LANGUAGE (COM121  3UNITS )")
                COM121 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO INTERNET  (COM122 3UNITS)")
                COM122 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR PROGRAMMING LANGUAGE USING JAVA 1 (COM123    2UNITS)")
                COM123 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR DATA STRUCTURE AND ALGORITHMS (COM124  3UNITS )")
                COM124 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO SYSTEM ANALYSIS AND DESIGN (COM125  3UNITS)")
                COM125 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR PC UPGRADE & MAINTENANCE (COM126  3UNITS)")
                COM126 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR PRATICE OF ENTERPRINEURSHIP 1 (EED126  2UNITS)")
                EED126 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR COMMUNICATION IN ENGLISH 2 (GNS102  2UNITS)")
                GNS102 = Console.ReadLine()


                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR CITIZENSHIP EDUCATION  (GNS121  2UNITS)")
                GNS121 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR RESEACH METHODS (GNS228 2UNITS)")
                GNS228 = Console.ReadLine()
                If ((COM121 > 100) Or (COM122 > 100) Or (COM123 > 100) Or (COM124 > 100) Or (COM125 > 100) Or (COM126 > 100) Or (EED126 > 100) Or (GNS102 > 100) Or (GNS121 > 100) Or (GNS228 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom121 = MyFunction.mapoly(COM121, 3)
                    gpcom122 = MyFunction.mapoly(COM122, 3)
                    gpcom123 = MyFunction.mapoly(COM123, 2)
                    gpcom124 = MyFunction.mapoly(COM124, 3)
                    gpcom125 = MyFunction.mapoly(COM125, 3)
                    gpcom126 = MyFunction.mapoly(COM126, 3)
                    gpeed126 = MyFunction.mapoly(EED126, 2)
                    gpgns102 = MyFunction.mapoly(GNS102, 2)
                    gpgns121 = MyFunction.mapoly(GNS121, 2)
                    gpgns228 = MyFunction.mapoly(GNS228, 2)

                    totalpoint = gpcom121 + gpcom122 + gpcom123 + gpcom124 + gpcom125 + gpcom126 + gpeed126 + gpgns102 + gpgns121 + gpgns228

                    totalUnit = 25
                End If
            ElseIf (choice = 3) Then


                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE ND2 FIRST SEMESTER GRADE POIN(GP) CALCULATOR")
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
                Console.WriteLine("ENTER VALUE FOR PRATICE OF ENTERPRINEURSHIP 2 (ED126  2UNITS)")
                ED126 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FORUSE OF ENGLISH 2 (GNS102  2UNITS)")
                GNS201 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR supervised industrial work experience   (GNS121  2UNITS)")
                SWS210 = Console.ReadLine()
                If ((COM211 > 100) Or (COM212 > 100) Or (COM213 > 100) Or (COM214 > 100) Or (COM215 > 100) Or (COM216 > 100) Or (ED126 > 100) Or (ED126 > 100) Or (SWS210 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom211 = MyFunction.mapoly(COM211, 3)
                    gpcom212 = MyFunction.mapoly(COM212, 2)
                    gpcom213 = MyFunction.mapoly(COM213, 3)
                    gpcom214 = MyFunction.mapoly(COM214, 3)
                    gpcom215 = MyFunction.mapoly(COM215, 3)
                    gpcom216 = MyFunction.mapoly(COM216, 2)
                    gped126 = MyFunction.mapoly(ED126, 2)
                    gpgns201 = MyFunction.mapoly(GNS201, 2)
                    gpsws210 = MyFunction.mapoly(SWS210, 4)
                    totalpoint = gpcom211 + gpcom212 + gpcom213 + gpcom214 + gpcom215 + gpcom216 + gped126 + gpgns201 + gpsws210
                    totalUnit = 24
                End If
            ElseIf (choice = 4) Then
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE ND2 SEOND SEMESTER GRADE POIN(GP) CALCULATOR")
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
                If ((COM221 > 100) Or (COM222 > 100) Or (COM223 > 100) Or (COM224 > 100) Or (COM225 > 100) Or (COM226 > 100) Or (COM229 > 100) Or (GNS202 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom221 = MyFunction.mapoly(COM221, 3)
                    gpcom222 = MyFunction.mapoly(COM222, 2)
                    gpcom223 = MyFunction.mapoly(COM223, 2)
                    gpcom224 = MyFunction.mapoly(COM224, 2)
                    gpcom225 = MyFunction.mapoly(COM225, 3)
                    gpcom226 = MyFunction.mapoly(COM226, 2)
                    gpcom229 = MyFunction.mapoly(COM229, 4)
                    gpgns202 = MyFunction.mapoly(GNS202, 2)
                    totalpoint = gpcom221 + gpcom222 + gpcom223 + gpcom224 + gpcom225 + gpcom226 + gpcom229 + gpgns202
                    totalUnit = 20


                End If

            ElseIf (choice = 5) Then
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 FIRST SEMESTER GRADE POIN(GP) CALCULATOR")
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

                If ((COM311 > 100) Or (COM312 > 100) Or (COM313 > 100) Or (COM314 > 100) Or (COM315 > 100) Or (STA311 > 100) Or (STA311 > 100) Or (GNS301 > 100) Or (STA314 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom311 = MyFunction.mapoly(COM311, 3)
                    gpcom312 = MyFunction.mapoly(COM312, 3)
                    gpcom313 = MyFunction.mapoly(COM313, 3)
                    gpcom314 = MyFunction.mapoly(COM314, 3)
                    gpcom315 = MyFunction.mapoly(COM315, 3)
                    gpsta311 = MyFunction.mapoly(STA311, 2)
                    gpgns301 = MyFunction.mapoly(GNS301, 2)
                    gpsta314 = MyFunction.mapoly(STA314, 2)
                    totalpoint = gpcom311 + gpcom312 + gpcom313 + gpcom314 + gpcom315 + gpsta311 + gpgns301 + gpsta314
                    totalUnit = 21
                End If


            ElseIf (choice = 6) Then
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE HND1 SECOND SEMESTER GRADE POIN(GP) CALCULATOR")
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTERSCORE FOR OPERATINF SYSTEM II (COM321  3UNITS )")
                COM321 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR DATABASE DESIGN (COM322 3UNITS)")
                COM322 = Console.ReadLine()

                Console.WriteLine("------SCORE FOR ASSEMBLY LANGUAGE (COM323    2UNITS)")
                COM323 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTERSCORE FOR INTRODUCTION TO SOFTWARE ENGINEERING (COM324  3UNITS )")
                COM324 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO HUMAN-COMPUTER INTERFACE (COM3255  3UNITS)")
                COM325 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR MOBILE APPLICATOIN DEVELOPMENT  (COM326  3UNITS)")
                COM326 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION ARTIFICAIL INTELLIGENT  (COM327  3UNITS)")
                COM327 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTERSCORE FOR COMMUNICATION IN ENGLISH III(GNS302  2UNITS)")
                GNS302 = Console.ReadLine()

                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTERSORE FOR ENTERPRENUERSHIP DEVELOPMENT (EED326  2UNITS)")
                EED326 = Console.ReadLine()
                If ((COM321 > 100) Or (COM322 > 100) Or (COM323 > 100) Or (COM324 > 100) Or (COM325 > 100) Or (COM326 > 100) Or (COM327 > 100) Or (GNS302 > 100) Or (EED326 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom321 = MyFunction.mapoly(COM321, 3)
                    gpcom322 = MyFunction.mapoly(COM322, 3)
                    gpcom323 = MyFunction.mapoly(COM323, 2)
                    gpcom324 = MyFunction.mapoly(COM324, 3)
                    gpcom325 = MyFunction.mapoly(COM325, 3)
                    gpcom326 = MyFunction.mapoly(COM326, 3)
                    gpcom327 = MyFunction.mapoly(COM327, 3)
                    gpgns302 = MyFunction.mapoly(GNS302, 2)
                    gpeed326 = MyFunction.mapoly(EED326, 2)
                    totalpoint = gpcom321 + gpcom322 + gpcom323 + gpcom324 + gpcom325 + gpcom326 + gpcom327 + gpgns302 + gpeed326
                    totalUnit = 24
                End If
            ElseIf (choice = 7) Then
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 FIRST SEMESTER GRADE POIN(GP) CALCULATOR")
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR WEB DEVELOPMENT (COM411  3UNITS )")
                COM411 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR PROJECT MANAGEMENT (COM412 2UNITS)")
                COM412 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR COMPILER CONSTRUCTOR (COM413    3UNITS)")
                COM413 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR DATA COMMUNICATION AND NETWORK (COM414  3UNITS )")
                COM414 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE MULTIMIMEDAI (COM415  3UNITS)")
                COM415 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR ENTREPRENEURSHIP DEVELOPMENT  (EED413  2UNITS)")
                EED413 = Console.ReadLine()
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("ENTER VALUE FOR USE OF ENGLISH IV (GNS401  2UNITS)")
                GNS401 = Console.ReadLine()
                If ((COM411 > 100) Or (COM412 > 100) Or (COM413 > 100) Or (COM414 > 100) Or (COM415 > 100) Or (EED413 > 100) Or (GNS401 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom411 = MyFunction.mapoly(COM411, 3)
                    gpcom412 = MyFunction.mapoly(COM412, 2)
                    gpcom413 = MyFunction.mapoly(COM413, 3)
                    gpcom414 = MyFunction.mapoly(COM414, 3)
                    gpcom415 = MyFunction.mapoly(COM415, 3)
                    gpeed413 = MyFunction.mapoly(EED413, 2)
                    gpgns401 = MyFunction.mapoly(GNS401, 2)
                    totalpoint = gpcom411 + gpcom412 + gpcom413 + gpcom414 + gpcom415 + gpeed413 + gpgns401
                    totalUnit = 18
                End If
            ElseIf (choice = 8) Then
                Console.WriteLine("--------------------------------------")
                Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 SECOND SEMESTER GRADE POIN(GP) CALCULATOR")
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
                If ((COM422 > 100) Or (COM423 > 100) Or (COM424 > 100) Or (COM425 > 100) Or (COM426 > 100) Or (COM429 > 100)) Then
                    Console.WriteLine("Invalid score! SCORE MUST NOT EXCEED 100,TRY AGAIN.")
                    Console.ReadLine()
                    Return
                Else
                    gpcom422 = MyFunction.mapoly(COM422, 3)
                    gpcom423 = MyFunction.mapoly(COM423, 3)
                    gpcom424 = MyFunction.mapoly(COM424, 2)
                    gpcom425 = MyFunction.mapoly(COM425, 2)
                    gpcom426 = MyFunction.mapoly(COM426, 2)
                    gpcom429 = MyFunction.mapoly(COM429, 4)
                    totalpoint = gpcom422 + gpcom423 + gpcom424 + gpcom425 + gpcom426 + gpcom429

                    totalUnit = 16

                End If
            Else
                Console.WriteLine(" YOU ENTER AN INVALID OPTION ")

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
            Console.WriteLine("YOUR TOTAL POINT IS " & totalpoint)
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("YOUR TOTAL GRADE POINT IS " & Math.Round((gradePoint), 2) & " " & grade)

            Console.WriteLine()
            Console.Write("Do you want to calculate again? (YES/NO): ")
            repeat = Console.ReadLine()
        Loop
        Console.WriteLine()
        Console.WriteLine("THANK YOU FOR USING THIS CALCULATOR.")

        Console.ReadLine()
    End Sub

End Module
