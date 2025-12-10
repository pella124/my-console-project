Module Module1

    Sub Main()
        Dim com111, com112, com113, com114, com115, GNS101, GNS111, MTH11 As Double
        Dim gpcom111, gpcom112, gpcom113, gpcom114, gpcom115, gpgns101, gpgns111, gpmth111, totalpoint, totalUnit, gradePoint, choice As Double
        Dim grade As String

        Dim COM121, COM122, COM123, COM124, COM125, COM126, EED126, GNS102, GNS121, GNS228 As Double
        Dim gpcom121, gpcom122, gpcom123, gpcom124, gpcom125, gpcom126, gpeed126, gpgns102, gpgns121, gpgns228 As Double

        Dim COM211, COM212, COM213, COM214, COM215, COM216, GNS201, SWS210 As Double
        Dim gpcom211, gpcom212, gpcom213, gpcom214, gpcom215, gpcom216, gpgns201, gpsws210 As Double

        Dim COM221, COM222, COM223, COM224, COM225, COM226, COM229, GNS202 As Double
        Dim gpcom221, gpcom222, gpcom223, gpcom224, gpcom225, gpcom226, gpcom229, gpgns202 As Double

        Dim GNS301, NCC311, NCC312, NCC313, NCC314, NCC315, NCC316, STA311, STA314 As Double
        Dim gpgns301, gpncc311, gpncc312, gpncc313, gpncc314, gpncc315, gpncc316, gpsta311, gpsta314 As Double

        Dim GNS302, ENT326, CYS322, NCC321, NCC322, NCC323, NCC324, NCC325 As Double
        Dim gpgns302, gpent326, gpcys322, gpncc321, gpncc322, gpncc323, gpncc324, gpncc325 As Double

        Dim COM411, COM412, COM413, COM414, COM415, EED413, GNS401 As Double
        Dim gpcom411, gpcom412, gpcom413, gpcom414, gpcom415, gpeed413, gpgns401 As Double

        Dim COM422, COM423, COM424, COM425, COM426, COM429 As Double
        Dim gpcom422, gpcom423, gpcom424, gpcom425, gpcom426, gpcom429 As Double

        Console.WriteLine("MAPOLY COMPUTER SCIENCE CGPA CALCULATOR ")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 1 FOR ND1 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 2 FOR ND1 SECOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 3 FOR ND2 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 4 FOR ND2 SCOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 5 FOR HND1 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 6 FOR HND1 SCOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER  7 FOR HND2 FIRST SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 8 FOR HND2 SCOND SEMESTER CGPA CALCULATOR")
        Console.WriteLine("--------------------------------")
        choice = Console.ReadLine()

        If (choice = 1) Then
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE ND1 FIRST SEMESTER CGPA CALCULATOR")
            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO COMPUTINF (COM111  3UNITS )")
            com111 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO DIGITAL ELECTONICS  (COM112 3UNITS)")
            com112 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO PROGRAMMING (COM113    3UNITS)")
            com113 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO STATISTIC IN COMPUTING(COM114  2UNITS )")
            com114 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO COMPUTER APPLICATION PROCESS (COM115  3UNITS)")
            com115 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR USE OF ENGLISH LANGUAGE (GNS101  2UNITS)")
            GNS101 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR CITIZENSHIP EDUCATE  (GNS111  2UNITS)")
            GNS111 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR LOGICAL/LENEAR ALGIBRAL (MTH11  2UNITS)")
            MTH11 = Console.ReadLine()

            If ((com111 >= 75) And (com111 <= 100)) Then
                gpcom111 = 4 * 3
            ElseIf ((com111 >= 70) And (com111 <= 74.9)) Then
                gpcom111 = 3.5 * 3
            ElseIf ((com111 >= 60) And (com111 <= 69.9)) Then
                gpcom111 = 3.0 * 3
            ElseIf ((com111 >= 50) And (com111 <= 59.9)) Then
                gpcom111 = 2.5 * 3
            ElseIf ((com111 >= 40) And (com111 <= 49.9)) Then
                gpcom111 = 2.0 * 3
            Else
                gpcom111 = 1.99 * 3
            End If

            If ((com112 >= 75) And (com112 <= 100)) Then
                gpcom112 = 4 * 3
            ElseIf ((com112 >= 70) And (com112 <= 74.9)) Then
                gpcom112 = 3.5 * 3
            ElseIf ((com112 >= 60) And (com112 <= 69.9)) Then
                gpcom112 = 3.0 * 3
            ElseIf ((com112 >= 50) And (com112 <= 59.9)) Then
                gpcom112 = 2.5 * 3
            ElseIf ((com112 >= 40) And (com112 <= 49.9)) Then
                gpcom112 = 2.0 * 3
            Else
                gpcom112 = 1.99 * 3
            End If

            If ((com113 >= 75) And (com113 <= 100)) Then
                gpcom113 = 4 * 3
            ElseIf ((com113 >= 70) And (com113 <= 74.9)) Then
                gpcom113 = 3.5 * 3
            ElseIf ((com113 >= 60) And (com113 <= 69.9)) Then
                gpcom113 = 3.0 * 3
            ElseIf ((com113 >= 50) And (com113 <= 59.9)) Then
                gpcom113 = 2.5 * 3
            ElseIf ((com113 >= 40) And (com113 <= 49.9)) Then
                gpcom113 = 2.0 * 3
            Else
                gpcom113 = 1.99 * 3
            End If

            If ((com114 >= 75) And (com114 <= 100)) Then
                gpcom114 = 4 * 2
            ElseIf ((com114 >= 70) And (com114 <= 74.9)) Then
                gpcom114 = 3.5 * 2
            ElseIf ((com114 >= 60) And (com114 <= 69.9)) Then
                gpcom114 = 3.0 * 2
            ElseIf ((com114 >= 50) And (com114 <= 59.9)) Then
                gpcom114 = 2.5 * 2
            ElseIf ((com114 >= 40) And (com114 <= 49.9)) Then
                gpcom114 = 2.0 * 2
            Else
                gpcom114 = 1.99 * 2
            End If

            If ((com115 >= 75) And (com115 <= 100)) Then
                gpcom115 = 4 * 3
            ElseIf ((com115 >= 70) And (com115 <= 74.9)) Then
                gpcom115 = 3.5 * 3
            ElseIf ((com115 >= 60) And (com115 <= 69.9)) Then
                gpcom115 = 3.0 * 3
            ElseIf ((com115 >= 50) And (com115 <= 59.9)) Then
                gpcom115 = 2.5 * 3
            ElseIf ((com115 >= 40) And (com115 <= 49.9)) Then
                gpcom115 = 2.0 * 3
            Else
                gpcom115 = 1.99 * 3
            End If

            If ((GNS101 >= 75) And (GNS101 <= 100)) Then
                gpgns101 = 4 * 2
            ElseIf ((GNS101 >= 70) And (GNS101 <= 74.9)) Then
                gpgns101 = 3.5 * 2
            ElseIf ((GNS101 >= 60) And (GNS101 <= 69.9)) Then
                gpgns101 = 3.0 * 2
            ElseIf ((GNS101 >= 50) And (GNS101 <= 59.9)) Then
                gpgns101 = 2.5 * 2
            ElseIf ((GNS101 >= 40) And (GNS101 <= 49.9)) Then
                gpgns101 = 2.0 * 2
            Else
                gpgns101 = 1.99 * 2
            End If

            If ((GNS111 >= 75) And (GNS111 <= 100)) Then
                gpgns111 = 4 * 2
            ElseIf ((GNS111 >= 70) And (GNS111 <= 74.9)) Then
                gpgns111 = 3.5 * 2
            ElseIf ((GNS111 >= 60) And (GNS111 <= 69.9)) Then
                gpgns111 = 3.0 * 2
            ElseIf ((GNS111 >= 50) And (GNS111 <= 59.9)) Then
                gpgns111 = 2.5 * 2
            ElseIf ((GNS111 >= 40) And (GNS111 <= 49.9)) Then
                gpgns111 = 2.0 * 2
            Else
                gpgns111 = 1.99 * 2
            End If

            If ((MTH11 >= 75) And (MTH11 <= 100)) Then
                gpmth111 = 4 * 2
            ElseIf ((MTH11 >= 70) And (MTH11 <= 74.9)) Then
                gpmth111 = 3.5 * 2
            ElseIf ((MTH11 >= 60) And (MTH11 <= 69.9)) Then
                gpmth111 = 3.0 * 2
            ElseIf ((MTH11 >= 50) And (MTH11 <= 59.9)) Then
                gpmth111 = 2.5 * 2
            ElseIf ((MTH11 >= 40) And (MTH11 <= 49.9)) Then
                gpmth111 = 2.0 * 2
            Else
                gpmth111 = 1.99 * 2
            End If

            totalpoint = gpcom111 + gpcom112 + gpcom113 + gpcom114 + gpcom115 + gpgns111 + gpgns101 + gpmth111
            totalUnit = 3 + 3 + 3 + 2 + 3 + 2 + 2 + 2

        ElseIf (choice = 2) Then
           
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

        ElseIf (choice = 3) Then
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

        ElseIf (choice = 4) Then
           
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

        ElseIf (choice = 5) Then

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
            End ó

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

        ElseIf (choice = 6) Then
            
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

        ElseIf (choice = 7) Then

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 FIRST SEMESTER CGPA CALCULATOR")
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
            Console.WriteLine("ENTER VALUE FOR USE OF ENGLISH IV (GNS401  3UNITS)")
            GNS401 = Console.ReadLine()

            If ((COM411 >= 75) And (COM411 <= 100)) Then
                gpcom411 = 4 * 3
            ElseIf ((COM411 >= 70) And (COM411 <= 74.9)) Then
                gpcom411 = 3.5 * 3
            ElseIf ((COM411 >= 60) And (COM411 <= 69.9)) Then
                gpcom411 = 3.0 * 3
            ElseIf ((COM411 >= 50) And (COM411 <= 59.9)) Then
                gpcom411 = 2.5 * 3
            ElseIf ((COM411 >= 40) And (COM411 <= 49.9)) Then
                gpcom411 = 2.0 * 3
            Else
                gpcom411 = 1.99 * 3
            End If

            If ((COM412 >= 75) And (COM412 <= 100)) Then
                gpcom412 = 4 * 2
            ElseIf ((COM412 >= 70) And (COM412 <= 74.9)) Then
                gpcom412 = 3.5 * 2
            ElseIf ((COM412 >= 60) And (COM412 <= 69.9)) Then
                gpcom412 = 3.0 * 2
            ElseIf ((COM412 >= 50) And (COM412 <= 59.9)) Then
                gpcom412 = 2.5 * 2
            ElseIf ((COM412 >= 40) And (COM412 <= 49.9)) Then
                gpcom412 = 2.0 * 2
            Else
                gpcom412 = 1.99 * 2
            End If

            If ((COM413 >= 75) And (COM413 <= 100)) Then
                gpcom413 = 4 * 3
            ElseIf ((COM413 >= 70) And (COM413 <= 74.9)) Then
                gpcom413 = 3.5 * 3
            ElseIf ((COM413 >= 60) And (COM413 <= 69.9)) Then
                gpcom413 = 3.0 * 3
            ElseIf ((COM413 >= 50) And (COM413 <= 59.9)) Then
                gpcom413 = 2.5 * 3
            ElseIf ((COM413 >= 40) And (COM413 <= 49.9)) Then
                gpcom413 = 2.0 * 3
            Else
                gpcom413 = 1.99 * 3
            End If

            If ((COM414 >= 75) And (COM414 <= 100)) Then
                gpcom414 = 4 * 3
            ElseIf ((COM414 >= 70) And (COM414 <= 74.9)) Then
                gpcom414 = 3.5 * 3
            ElseIf ((COM414 >= 60) And (COM414 <= 69.9)) Then
                gpcom414 = 3.0 * 3
            ElseIf ((COM414 >= 50) And (COM414 <= 59.9)) Then
                gpcom414 = 2.5 * 3
            ElseIf ((COM414 >= 40) And (COM414 <= 49.9)) Then
                gpcom414 = 2.0 * 3
            Else
                gpcom414 = 1.99 * 3
            End If

            If ((COM415 >= 75) And (COM415 <= 100)) Then
                gpcom415 = 4 * 3
            ElseIf ((COM415 >= 70) And (COM415 <= 74.9)) Then
                gpcom415 = 3.5 * 3
            ElseIf ((COM415 >= 60) And (COM415 <= 69.9)) Then
                gpcom415 = 3.0 * 3
            ElseIf ((COM415 >= 50) And (COM415 <= 59.9)) Then
                gpcom415 = 2.5 * 3
            ElseIf ((COM415 >= 40) And (COM415 <= 49.9)) Then
                gpcom415 = 2.0 * 3
            Else
                gpcom415 = 1.99 * 3
            End If

            If ((EED413 >= 75) And (EED413 <= 100)) Then
                gpeed413 = 4 * 2
            ElseIf ((EED413 >= 70) And (EED413 <= 74.9)) Then
                gpeed413 = 3.5 * 2
            ElseIf ((EED413 >= 60) And (EED413 <= 69.9)) Then
                gpeed413 = 3.0 * 2
            ElseIf ((EED413 >= 50) And (EED413 <= 59.9)) Then
                gpeed413 = 2.5 * 2
            ElseIf ((EED413 >= 40) And (EED413 <= 49.9)) Then
                gpeed413 = 2.0 * 2
            Else
                gpeed413 = 1.99 * 2
            End If

            If ((GNS401 >= 75) And (GNS401 <= 100)) Then
                gpgns401 = 4 * 2
            ElseIf ((GNS401 >= 70) And (GNS401 <= 74.9)) Then
                gpgns401 = 3.5 * 2
            ElseIf ((GNS401 >= 60) And (GNS401 <= 69.9)) Then
                gpgns401 = 3.0 * 2
            ElseIf ((GNS401 >= 50) And (GNS401 <= 59.9)) Then
                gpgns401 = 2.5 * 2
            ElseIf ((GNS401 >= 40) And (GNS401 <= 49.9)) Then
                gpgns401 = 2.0 * 2
            Else
                gpgns401 = 1.99 * 2
            End If
            totalpoint = gpcom411 + gpcom412 + gpcom413 + gpcom414 + gpcom415 + gpeed413 + gpgns401
            totalUnit = 3 + 2 + 3 + 3 + 3 + 2 + 2

        ElseIf (choice = 8) Then

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("MAPOLY COMPUTER SCIENCE HND2 SECOND SEMESTER CGPA CALCULATOR")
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

            If ((COM422 >= 75) And (COM422 <= 100)) Then
                gpcom422 = 4 * 3
            ElseIf ((COM422 >= 70) And (COM422 <= 74.9)) Then
                gpcom422 = 3.5 * 3
            ElseIf ((COM422 >= 60) And (COM422 <= 69.9)) Then
                gpcom422 = 3.0 * 3
            ElseIf ((COM422 >= 50) And (COM422 <= 59.9)) Then
                gpcom422 = 2.5 * 3
            ElseIf ((COM422 >= 40) And (COM422 <= 49.9)) Then
                gpcom422 = 2.0 * 3
            Else
                gpcom422 = 1.99 * 3
            End If

            If ((COM423 >= 75) And (COM423 <= 100)) Then
                gpcom423 = 4 * 3
            ElseIf ((COM423 >= 70) And (COM423 <= 74.9)) Then
                gpcom423 = 3.5 * 3
            ElseIf ((COM423 >= 60) And (COM423 <= 69.9)) Then
                gpcom423 = 3.0 * 3
            ElseIf ((COM423 >= 50) And (COM423 <= 59.9)) Then
                gpcom423 = 2.5 * 3
            ElseIf ((COM423 >= 40) And (COM423 <= 49.9)) Then
                gpcom423 = 2.0 * 3
            Else
                gpcom423 = 1.99 * 3
            End If

            If ((COM424 >= 75) And (COM424 <= 100)) Then
                gpcom424 = 4 * 2
            ElseIf ((COM424 >= 70) And (COM424 <= 74.9)) Then
                gpcom424 = 3.5 * 2
            ElseIf ((COM424 >= 60) And (COM424 <= 69.9)) Then
                gpcom424 = 3.0 * 2
            ElseIf ((COM424 >= 50) And (COM424 <= 59.9)) Then
                gpcom424 = 2.5 * 2
            ElseIf ((COM424 >= 40) And (COM424 <= 49.9)) Then
                gpcom424 = 2.0 * 2
            Else
                gpcom424 = 1.99 * 2
            End If

            If ((COM425 >= 75) And (COM425 <= 100)) Then
                gpcom425 = 4 * 2
            ElseIf ((COM425 >= 70) And (COM425 <= 74.9)) Then
                gpcom425 = 3.5 * 2
            ElseIf ((COM425 >= 60) And (COM425 <= 69.9)) Then
                gpcom425 = 3.0 * 2
            ElseIf ((COM425 >= 50) And (COM425 <= 59.9)) Then
                gpcom425 = 2.5 * 2
            ElseIf ((COM425 >= 40) And (COM425 <= 49.9)) Then
                gpcom425 = 2.0 * 2
            Else
                gpcom425 = 1.99 * 2
            End If

            If ((COM426 >= 75) And (COM426 <= 100)) Then
                gpcom426 = 4 * 2
            ElseIf ((COM426 >= 70) And (COM426 <= 74.9)) Then
                gpcom426 = 3.5 * 2
            ElseIf ((COM426 >= 60) And (COM426 <= 69.9)) Then
                gpcom426 = 3.0 * 2
            ElseIf ((COM426 >= 50) And (COM426 <= 59.9)) Then
                gpcom426 = 2.5 * 2
            ElseIf ((COM426 >= 40) And (COM426 <= 49.9)) Then
                gpcom426 = 2.0 * 2
            Else
                gpcom426 = 1.99 * 2
            End If


            If ((COM429 >= 75) And (COM429 <= 100)) Then
                gpcom429 = 4 * 4
            ElseIf ((COM429 >= 70) And (COM429 <= 74.9)) Then
                gpcom429 = 3.5 * 4
            ElseIf ((COM429 >= 60) And (COM429 <= 69.9)) Then
                gpcom429 = 3.0 * 4
            ElseIf ((COM429 >= 50) And (COM429 <= 59.9)) Then
                gpcom429 = 2.5 * 4
            ElseIf ((COM429 >= 40) And (COM429 <= 49.9)) Then
                gpcom429 = 2.0 * 4
            Else
                gpcom429 = 1.99 * 4
            End If

            totalpoint = gpcom422 + gpcom423 + gpcom424 + gpcom425 + gpcom426 + gpcom429
            totalUnit = 3 + 3 + 2 + 2 + 2 + 4

        Else
            Console.WriteLine("invalid input")
        End If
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

        Console.ReadLine()
    End Sub

End Module
