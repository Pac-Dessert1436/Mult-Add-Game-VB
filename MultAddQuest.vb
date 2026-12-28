Public NotInheritable Class MultAddQuest
    Public ReadOnly a As Integer, b As Integer, c As Integer, sign As Char

    Public Property Result As Single
    Public Property HasAddend As Boolean

    Public Sub New(Optional hasAddend As Boolean = False)
        Dim rnd As New Random
        sign = If(rnd.NextDouble() > 0.5, "+"c, "-"c)
        Do
            a = rnd.Next(1, 9)
            b = rnd.Next(1, 9)
            c = rnd.Next(1, 9) * If(sign = "+"c, 1, -1)
            Result = If(hasAddend, MathF.FusedMultiplyAdd(a, b, c), a * b)
        Loop Until Result >= 0
        Me.HasAddend = hasAddend
    End Sub

    Public Overrides Function ToString() As String
        With New Text.StringBuilder($"{a} x {b} =")
            If HasAddend Then .Insert(.Length - 2, $" {sign}{MathF.Abs(c)}")
            Return .ToString()
        End With
    End Function
End Class