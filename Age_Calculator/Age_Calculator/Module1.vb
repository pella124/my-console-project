
Module Module1

    Sub Main()
        Dim dateOfBirthInput As String
        Dim dateOfBirth As Date
        Dim today As Date
        Dim months, previousMonth, previousYear, days, years As Integer

        Console.WriteLine("AGE CALCULATOR (DAY, MONTH, YEAR)")
        Console.Write("ENTER DATE OF BIRTH  (DAY/MONTH/YEAR): ")
        dateOfBirthInput = Console.ReadLine()
        If Not Date.TryParse(dateOfBirthInput, dateOfBirth) Then
            Console.WriteLine("INVALID DATE FORMAT! PLEASE ENTER DD/MM/YYYY.")
            Console.ReadLine()
            End
        End If
        today = Date.Today
        years = today.Year - dateOfBirth.Year
        months = today.Month - dateOfBirth.Month
        days = today.Day - dateOfBirth.Day
        If (days < 0) Then
            months -= 1
            previousMonth = If(today.Month = 1, 12, today.Month - 1)
            previousYear = If(today.Month = 1, today.Year - 1, today.Year)
            days += Date.DaysInMonth(previousYear, previousMonth)
        End If
        If months < 0 Then
            years -= 1
            months += 12
        End If
        Console.WriteLine()
        Console.WriteLine("Your AGE is: " & years & " YEARS, " & months & " MONTHS, " & days & " DAYS")
        Console.WriteLine()
        Console.WriteLine("Press ENTER to exit...")
        Console.ReadLine()

    End Sub

End Module