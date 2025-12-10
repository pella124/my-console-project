Module Module1

    Sub Main()
        Dim currentDay, currentMonth, currentYear, birthDay, birthMonth, birthYear, resultDay, resultMonth, resultYear As Integer
        'Dim todaysDate As String
        Console.WriteLine("AGE CALCULATOR")
        Console.WriteLine("------------------------------------------------------------------------------------")
        'todaysDate = Date.Now() 

        currentDay = Date.Now.Day
        currentMonth = Date.Now.Month
        currentYear = Date.Now.Year

        Console.WriteLine("TODAYS DATE IS " & currentDay.ToString & "/" + currentMonth.ToString & "/" + currentYear.ToString)

        Console.WriteLine("------------------------------------------------------------------------------------")
        Console.WriteLine("ENTER BIRTH DATE")
        birthDay = Console.ReadLine()
        Console.WriteLine("ENTER BIRTH MONTH")
        birthMonth = Console.ReadLine()
        Console.WriteLine("ENTER BIRTH YEAR")
        birthYear = Console.ReadLine()

        resultYear = currentYear - birthYear

        If ((birthMonth < currentMonth) And (birthDay < currentDay)) Then
            resultYear = currentYear - birthYear - 1
        End If

        Console.WriteLine("age is : " & resultYear.ToString & " YEARS")


        Console.ReadLine()
    End Sub

End Module
