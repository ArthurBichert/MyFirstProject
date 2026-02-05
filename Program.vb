Imports System

Module Program
    Sub Main(args As String())
        Dim shipclass As String = "USS Enterprise NCC-1701-D"
        Dim crewcount As Integer = 676
        Dim missiondays As Integer = 1000
        Dim kilometers As Long = 1234567890123456L
        Dim percentls As Double = 12.3
        Dim currentrange As Double = 987654.321
        Console.WriteLine("{0,-70} {1}", "NameGIG", "Value")
        Console.WriteLine(New String("-"c, 110))
        Console.WriteLine("{0,-70} {1}", "Klasse des Schiffs", shipclass)
        Console.WriteLine("{0,-70} {1}", "Anzahl der Besatzung", crewcount)
        Console.WriteLine("{0,-70} {1}", "Anzahl der Missionstage", missiondays)
        Console.WriteLine("{0,-70} {1:N0}", "Zurückgelegte Kilometer", kilometers)
        Console.WriteLine("{0,-70} {1:F1}%", "Prozent der bei Lichtgeschwindigkeit zurückgelegten Kilometer", percentls)
        Console.WriteLine("{0,-70} {1:F3}", "Aktuelle Reichweite (km)", currentrange)

    End Sub
End Module
