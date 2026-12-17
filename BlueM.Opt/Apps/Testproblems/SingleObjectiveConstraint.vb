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
Imports BlueM.Opt.Diagramm

''' <summary>
''' Single-objective constraint-selection regression problem: minimize x subject to x >= 0.5.
''' </summary>
Public Class SingleObjectiveConstraint
    Inherits Testproblem

    Public Overrides ReadOnly Property Description As String
        Get
            Return "Minimize x subject to x >= 0.5; the unconstrained minimum is infeasible"
        End Get
    End Property

    Public Overrides Sub DefineProblem(ByRef prob As Problem)

        Me.mProblem = prob
        Me.mAnzOptPara = 1
        Me.mAnzZiele = 1
        Me.mAnzConstraints = 1
        ReDim Me.mOptPara(Me.mAnzOptPara - 1)

        Me.mOptPara(0) = New OptParameter With {
            .Bezeichnung = "x",
            .Min = 0,
            .Max = 1,
            .Xn = 0.5
        }

        Call MyBase.FillProblemDefinition()

    End Sub

    Public Overrides Sub InitializeChart(ByRef Diag As Hauptdiagramm)
        MyBase.InitializeChart(Diag)
        Diag.Header.Text = "Single-objective constraint-selection regression problem"
        Diag.Axes.Bottom.Automatic = True
    End Sub

    Public Overrides Sub Evaluate(ByRef ind As Individuum)

        Dim x As Double = ind.OptParameter(0).RWert
        ind.Objectives(0) = x
        ind.Constraints(0) = x - 0.5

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
