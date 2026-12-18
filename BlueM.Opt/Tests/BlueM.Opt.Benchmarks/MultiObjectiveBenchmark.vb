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
Imports BlueM.Opt.Algos.ES
Imports BlueM.Opt.Apps
Imports BlueM.Opt.Common

''' <summary>
''' Multi-objective benchmark of PES with neighbourhood recombination on the ZDT test problems from BlueM.Opt.Apps (used for review point 8).
''' Writes a summary to the console and the results of all runs to a CSV file.
''' </summary>
Public Class MultiObjectiveBenchmark

    Public Const DefaultGenerations As Integer = 100
    Public Const DefaultSeeds As Integer = 50
    Private Shared ReadOnly ReferencePoint As Double() = {1.1, 1.1}
    'generous reference point, in case the front has not yet converged far enough to lie within (1.1, 1.1)
    Private Shared ReadOnly ReferencePointWide As Double() = {11.0, 11.0}
    'test problems from BlueM.Opt.Apps (number of parameters: ZDT1 30, ZDT2 30, ZDT3 15, ZDT4 10) and their short names
    Private Shared ReadOnly Problems As (Type As TestproblemFactory.Testproblems, Name As String)() = {
        (TestproblemFactory.Testproblems.ZitzlerDebT1, "ZDT1"),
        (TestproblemFactory.Testproblems.ZitzlerDebT2, "ZDT2"),
        (TestproblemFactory.Testproblems.ZitzlerDebT3, "ZDT3"),
        (TestproblemFactory.Testproblems.ZitzlerDebT4, "ZDT4")
    }
    'start value of all parameters (the test problems themselves use random start values that are not reproducible)
    Private Const StartValue As Double = 0.5

    ''' <summary>
    ''' Multi-objective benchmark: PES with neighbourhood recombination on the ZDT test problems.
    ''' The quality of the secondary population is measured with the hypervolume (reference point 1.1, 1.1;
    ''' optimal values: ZDT1 and ZDT4 0.877, ZDT2 0.543) and the extent of the front in f1 (optimal: 1, for ZDT3 0.85).
    ''' </summary>
    ''' <param name="numSeeds">number of seeds per problem and mutation</param>
    ''' <param name="numGenerations">number of generations per run</param>
    ''' <param name="outputFolder">folder for the CSV file</param>
    Public Shared Sub Run(numSeeds As Integer, numGenerations As Integer, outputFolder As String)

        Dim csvPath = IO.Path.Combine(outputFolder, $"BlueM.Opt_BenchmarkPES_MO_{DateTime.Now:yyyyMMddHHmmss}.csv")
        Dim csv As New Text.StringBuilder()
        csv.AppendLine("problem;mutation;seed;hypervolume;hypervolume_wide;f1_min;f1_max;secpop_members")

        Console.WriteLine($"Multi-objective: {numGenerations} generations, {numSeeds} seeds, neighbourhood recombination, reference point ({ReferencePoint(0)}, {ReferencePoint(1)})")
        Console.WriteLine("problem | mutation | median hypervolume | min hypervolume | median hypervolume (11, 11) | median extent f1 | median secondary population members")

        Dim inv = Globalization.CultureInfo.InvariantCulture
        For Each problem In Problems
            For Each mutation In {PES_MUTATIONSOP.Rechenberg, PES_MUTATIONSOP.Schwefel}
                Dim hypervolumes As New List(Of Double)
                Dim hypervolumesWide As New List(Of Double)
                Dim extents As New List(Of Double)
                Dim members As New List(Of Double)
                For seed As Integer = 1 To numSeeds
                    Dim front = RunPES(problem.Type, mutation, seed, numGenerations)
                    Dim hv = Hypervolume2D(front, ReferencePoint)
                    Dim hvWide = Hypervolume2D(front, ReferencePointWide)
                    Dim f1Min = front.Min(Function(f) f(0))
                    Dim f1Max = front.Max(Function(f) f(0))
                    hypervolumes.Add(hv)
                    hypervolumesWide.Add(hvWide)
                    extents.Add(f1Max - f1Min)
                    members.Add(front.Count)
                    csv.AppendLine(String.Join(";", problem.Name, mutation, seed,
                                               hv.ToString("G6", inv), hvWide.ToString("G6", inv), f1Min.ToString("G6", inv), f1Max.ToString("G6", inv), front.Count))
                Next
                Console.WriteLine(String.Join(" | ", problem.Name, mutation,
                                               Median(hypervolumes).ToString("F4"),
                                               hypervolumes.Min().ToString("F4"),
                                               Median(hypervolumesWide).ToString("F4"),
                                               Median(extents).ToString("F3"),
                                               Median(members).ToString("F0")))
            Next
        Next

        IO.File.WriteAllText(csvPath, csv.ToString())
        Console.WriteLine($"Results of all runs: {csvPath}")

    End Sub

    ''' <summary>
    ''' Runs PES (multi-objective default settings with neighbourhood recombination) on a ZDT problem,
    ''' using the same sequence of calls as ESController
    ''' </summary>
    ''' <returns>the objective values of the members of the secondary population</returns>
    Private Shared Function RunPES(problemType As TestproblemFactory.Testproblems, mutation As PES_MUTATIONSOP, seed As Integer, numGenerations As Integer) As List(Of Double())

        Dim testProblem = TestproblemFactory.CreateTestProblem(problemType)
        Dim prob As New Problem("PES")
        testProblem.DefineProblem(prob)
        'the test problem sets random start values (seeded from the clock): use fixed start values for reproducibility
        For Each optParameter In prob.List_OptParameter
            optParameter.Xn = StartValue
        Next
        Individuum.Initialise(prob)

        Dim settings As New Settings With {.PES = New Settings_PES()}
        settings.PES.setStandard(EVO_MODE.Multi_Objective)
        settings.PES.Mutationsop = mutation
        settings.PES.Reproduktionsop = PES_REPRODOP.Neighbourhood
        settings.PES.N_Gen = numGenerations

        Dim pes As New PES()
        pes.PesInitialise(settings, prob)

        Microsoft.VisualBasic.VBMath.Rnd(-1)
        Microsoft.VisualBasic.VBMath.Randomize(seed)
        Log.Reset()

        Dim evaluations As Integer = 0
        pes.PES_iAkt.iAktRunde = 0
        pes.PES_iAkt.iAktPop = 0
        pes.EsPopReproduktion()
        pes.EsPopMutation()

        For gen As Integer = 0 To numGenerations - 1
            pes.PES_iAkt.iAktGen = gen
            pes.EsResetBWSpeicher()
            For child As Integer = 0 To settings.PES.N_Nachf - 1
                pes.EsReproduktion()
                pes.EsMutation()
                evaluations += 1
                Dim ind As New Individuum_PES("PES", evaluations)
                ind.OptParameter = OptParameter.Clone_Array(pes.EsGetParameter())
                Dim evaluated As Individuum = ind
                testProblem.Evaluate(evaluated)
                pes.PES_iAkt.iAktNachf = child
                pes.EsBest(ind)
            Next
            pes.EsEltern()
        Next
        Log.Reset()

        Return pes.SekundärQb.Select(Function(ind) ind.PrimObjectives.ToArray()).ToList()

    End Function

    ''' <summary>
    ''' Hypervolume of a set of points (2 objectives, minimization) with respect to a reference point.
    ''' Dominated points and points outside the reference point are handled correctly.
    ''' </summary>
    Private Shared Function Hypervolume2D(points As List(Of Double()), reference As Double()) As Double
        Dim sorted = points.Where(Function(p) p(0) < reference(0) AndAlso p(1) < reference(1)).OrderBy(Function(p) p(0)).ThenBy(Function(p) p(1)).ToList()
        Dim volume As Double = 0
        Dim lastF2 As Double = reference(1)
        For Each p In sorted
            If p(1) < lastF2 Then
                volume += (reference(0) - p(0)) * (lastF2 - p(1))
                lastF2 = p(1)
            End If
        Next
        Return volume
    End Function

End Class
