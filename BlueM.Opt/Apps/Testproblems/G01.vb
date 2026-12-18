'BlueM.Opt
'Copyright (C) BlueM Dev Group
'Website: <https://www.bluemodel.org>
'
'This program is free software: you can redistribute it and/or modify
'it under the terms of the GNU General Public License as published by
'the Free Software Foundation, either version 3 of the License, or
'(at your option) any later version.
'
'This program is distributed in the hope that it will be useful,
'but WITHOUT ANY WARRANTY; without even the implied warranty of
'merchantability or fitness for a particular purpose. See the
'GNU General Public License for more details.
'
'You should have received a copy of the GNU General Public License
'along with this program. If not, see <https://www.gnu.org/licenses/>.
'
Imports BlueM.Opt.Common

''' <summary>
''' G01 constrained optimization benchmark from the CEC 2006 suite (known minimum -15).
''' </summary>
Public Class G01
    Inherits Testproblem

    Public Overrides ReadOnly Property Description As String
        Get
            Return "CEC 2006 G01 constrained benchmark (13 variables, 9 constraints, minimum -15)"
        End Get
    End Property

    Public Overrides Sub DefineProblem(ByRef prob As Problem)

        Me.mProblem = prob
        Me.mAnzOptPara = 13
        Me.mAnzZiele = 1
        Me.mAnzConstraints = 9
        ReDim Me.mOptPara(Me.mAnzOptPara - 1)

        For i As Integer = 0 To 12
            Dim maximum As Double = If(i >= 9 AndAlso i <= 11, 100, 1)
            Me.mOptPara(i) = New OptParameter With {
                .Bezeichnung = $"x{i + 1}",
                .Min = 0,
                .Max = maximum,
                .Xn = 0.5
            }
        Next

        Call MyBase.FillProblemDefinition()

    End Sub

    Public Overrides Sub InitializeChart(ByRef Diag As BlueM.Opt.Diagramm.Hauptdiagramm)

        Dim achsen As New Collection()
        Dim achse As BlueM.Opt.Diagramm.Diagramm.Achse

        achse.Title = "Evaluation"
        achse.Automatic = True
        Call achsen.Add(achse)

        achse.Title = "Objective value"
        achse.Automatic = False
        achse.Minimum = -350
        achse.Maximum = 50
        Call achsen.Add(achse)

        Call Diag.DiagInitialise("CEC 2006 G01", achsen, Me.mProblem)

    End Sub

    Public Overrides Sub Evaluate(ByRef ind As Individuum)

        Dim x(12) As Double
        For i As Integer = 0 To x.GetUpperBound(0)
            x(i) = ind.OptParameter(i).RWert
        Next

        ind.Objectives(0) = 5 * (x(0) + x(1) + x(2) + x(3)) _
            - 5 * (x(0) ^ 2 + x(1) ^ 2 + x(2) ^ 2 + x(3) ^ 2) _
            - (x(4) + x(5) + x(6) + x(7) + x(8) + x(9) + x(10) + x(11) + x(12))

        'CEC constraints are expressed as g(x) <= 0; we use nonnegative values for feasible constraints.
        ind.Constraints(0) = 10 - (2 * x(0) + 2 * x(1) + x(9) + x(10))
        ind.Constraints(1) = 10 - (2 * x(0) + 2 * x(2) + x(9) + x(11))
        ind.Constraints(2) = 10 - (2 * x(1) + 2 * x(2) + x(10) + x(11))
        ind.Constraints(3) = 8 * x(0) - x(9)
        ind.Constraints(4) = 8 * x(1) - x(10)
        ind.Constraints(5) = 8 * x(2) - x(11)
        ind.Constraints(6) = 2 * x(3) + x(4) - x(9)
        ind.Constraints(7) = 2 * x(5) + x(6) - x(10)
        ind.Constraints(8) = 2 * x(7) + x(8) - x(11)

    End Sub

    Public Overrides Sub PaintSolution(ind As Individuum, ipop As Short, ByRef Diag As BlueM.Opt.Diagramm.Hauptdiagramm)

        Dim serie As Steema.TeeChart.Styles.Points
        If Not ind.Is_Feasible Then
            serie = Diag.getSeriesPoint($"Population {ipop + 1} (invalid)", "Gray", Steema.TeeChart.Styles.PointerStyles.Circle, 2)
        Else
            serie = Diag.getSeriesPoint($"Population {ipop + 1}", "", Steema.TeeChart.Styles.PointerStyles.Circle, 2)
        End If
        serie.Add(ind.ID, ind.Objectives(0))

    End Sub

End Class
