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
''' Single-objective benchmark of PES on problems with optima on or near parameter bounds and with parameter relationships
''' and on test problems from BlueM.Opt.Apps.
''' Writes a summary to the console and the results of all runs to a CSV file.
''' </summary>
Public Class SingleObjectiveBenchmark

    'number of parameters of the own benchmark problems
    Private Const NumParameters As Integer = 5
    Public Const DefaultGenerations As Integer = 150
    Public Const DefaultSeeds As Integer = 30
    Private Const SuccessThreshold As Double = 0.000001

    ''' <summary>
    ''' Benchmark problem, either
    ''' * an own problem: minimize the sum of (x_i - Targets(i))^2 with x_i in [0, 1].
    '''   If a relationship is given, each parameter x_i (i > 0) has this relationship to the preceding parameter x_(i-1).
    ''' * or a test problem from BlueM.Opt.Apps (AppsProblem), optionally with a fixed start value for all parameters (StartValue)
    ''' OptimalValue is the minimum objective value considering bounds, relationships and constraints.
    ''' </summary>
    Private Class BenchmarkProblem
        Public Name As String
        Public StartValues As Double()
        Public Targets As Double()
        Public Relationship As Constants.Relationship = Constants.Relationship.none
        Public AppsProblem As TestproblemFactory.Testproblems? = Nothing
        Public StartValue As Double? = Nothing
        Public OptimalValue As Double = 0.0
    End Class

    Private Shared Function Repeat(value As Double) As Double()
        Return Enumerable.Repeat(value, NumParameters).ToArray()
    End Function

    Private Shared ReadOnly Problems As BenchmarkProblem() = {
        New BenchmarkProblem With {
            .Name = "Optimum on bound (x*=0), start 0.5",
            .StartValues = Repeat(0.5), .Targets = Repeat(0.0)},
        New BenchmarkProblem With {
            .Name = "Optimum near bound (x*=0.05), start 0.5",
            .StartValues = Repeat(0.5), .Targets = Repeat(0.05)},
        New BenchmarkProblem With {
            .Name = "Inner optimum (x*=0.3), start near bound 0.02",
            .StartValues = Repeat(0.02), .Targets = Repeat(0.3)},
        New BenchmarkProblem With {
            .Name = "Relationships x_i <= x_(i-1), optimum on relationship boundary (all x*=0.5), start 0.9 ... 0.1",
            .StartValues = {0.9, 0.7, 0.5, 0.3, 0.1}, .Targets = {0.1, 0.3, 0.5, 0.7, 0.9},
            .Relationship = Constants.Relationship.smaller_equal,
            .OptimalValue = 0.4},
        New BenchmarkProblem With {
            .Name = "Relationships x_i <= x_(i-1), inner optimum (x* = 0.9 ... 0.1), start on relationship boundary (all 0.5)",
            .StartValues = Repeat(0.5), .Targets = {0.9, 0.7, 0.5, 0.3, 0.1},
            .Relationship = Constants.Relationship.smaller_equal},
        New BenchmarkProblem With {
            .Name = "Apps: Beale (2 parameters, curved valley), start 0.5",
            .AppsProblem = TestproblemFactory.Testproblems.Beale},
        New BenchmarkProblem With {
            .Name = "Apps: Schwefel 2.4 (5 parameters), start on upper bound",
            .AppsProblem = TestproblemFactory.Testproblems.Schwefel24},
        New BenchmarkProblem With {
            .Name = "Apps: Sinus (50 parameters), start on lower bound",
            .AppsProblem = TestproblemFactory.Testproblems.SinusFunktion},
        New BenchmarkProblem With {
            .Name = "Apps: Ackley (2 parameters, many local optima), start 0.9",
            .AppsProblem = TestproblemFactory.Testproblems.Ackley,
            .StartValue = 0.9}, 'the problem itself uses random start values; its optimum is at 0.5
        New BenchmarkProblem With {
            .Name = "Apps: G01 (13 parameters, 9 constraints), start 0.5",
            .AppsProblem = TestproblemFactory.Testproblems.G01,
            .OptimalValue = -15}
    }

    ''' <summary>
    ''' Runs the benchmark and writes the results to the console and to a CSV file
    ''' </summary>
    ''' <param name="numSeeds">number of seeds per problem and mutation</param>
    ''' <param name="numGenerations">number of generations per run</param>
    ''' <param name="outputFolder">folder for the CSV file</param>
    Public Shared Sub Run(numSeeds As Integer, numGenerations As Integer, outputFolder As String)

        Dim csvPath = IO.Path.Combine(outputFolder, $"BlueM.Opt_BenchmarkPES_{DateTime.Now:yyyyMMddHHmmss}.csv")
        Dim csv As New Text.StringBuilder()
        csv.AppendLine("problem;mutation;seed;final_gap;evaluations_to_threshold;final_step_size;fallbacks")

        Console.WriteLine($"Single-objective: {numGenerations} generations, {numSeeds} seeds, success threshold {SuccessThreshold}")
        Console.WriteLine("problem | mutation | median final gap to optimum | success rate | median evaluations to threshold | median final step size | fallbacks per run")

        For Each problem In Problems
            For Each mutation In {PES_MUTATIONSOP.Rechenberg, PES_MUTATIONSOP.Schwefel}
                Dim finalBests As New List(Of Double)
                Dim evaluationsToThreshold As New List(Of Double)
                Dim finalStepSizes As New List(Of Double)
                Dim totalFallbacks As Integer = 0
                For seed As Integer = 1 To numSeeds
                    Dim result = RunPES(problem, mutation, seed, numGenerations)
                    finalBests.Add(result.FinalBest)
                    If result.EvaluationsToThreshold > 0 Then evaluationsToThreshold.Add(result.EvaluationsToThreshold)
                    finalStepSizes.Add(result.FinalStepSize)
                    totalFallbacks += result.Fallbacks
                    csv.AppendLine(String.Join(";", problem.Name, mutation, seed,
                                               result.FinalBest.ToString("G6", Globalization.CultureInfo.InvariantCulture),
                                               result.EvaluationsToThreshold,
                                               result.FinalStepSize.ToString("G6", Globalization.CultureInfo.InvariantCulture),
                                               result.Fallbacks))
                Next
                Console.WriteLine(String.Join(" | ", problem.Name, mutation,
                                               Median(finalBests).ToString("E2"),
                                               $"{evaluationsToThreshold.Count}/{numSeeds}",
                                               If(evaluationsToThreshold.Count > 0, Median(evaluationsToThreshold).ToString("F0"), "-"),
                                               Median(finalStepSizes).ToString("E2"),
                                               (totalFallbacks / numSeeds).ToString("F1")))
            Next
        Next

        IO.File.WriteAllText(csvPath, csv.ToString())
        Console.WriteLine($"Results of all runs: {csvPath}")

    End Sub

    Private Structure RunResult
        Dim FinalBest As Double
        Dim EvaluationsToThreshold As Integer
        Dim FinalStepSize As Double
        Dim Fallbacks As Integer
    End Structure

    ''' <summary>
    ''' Runs PES (single-objective default settings with a step size vector) on a benchmark problem,
    ''' using the same sequence of calls as ESController
    ''' </summary>
    Private Shared Function RunPES(problem As BenchmarkProblem, mutation As PES_MUTATIONSOP, seed As Integer, numGenerations As Integer) As RunResult

        'problem definition
        Dim prob As New Problem("PES")
        Dim testProblem As Testproblem = Nothing
        If problem.AppsProblem.HasValue Then
            testProblem = TestproblemFactory.CreateTestProblem(problem.AppsProblem.Value)
            testProblem.DefineProblem(prob)
            If problem.StartValue.HasValue Then
                For Each optParameter In prob.List_OptParameter
                    optParameter.Xn = problem.StartValue.Value
                Next
            End If
        Else
            prob.List_ObjectiveFunctions = {New ObjectiveFunction_Series With {.isPrimObjective = True, .Direction = EVO_DIRECTION.Minimization}}
            prob.List_Constraintfunctions = Array.Empty(Of Constraintfunction)()
            Dim optParameters(NumParameters - 1) As OptParameter
            For i As Integer = 0 To NumParameters - 1
                optParameters(i) = New OptParameter With {.Bezeichnung = $"x{i + 1}", .Min = 0, .Max = 1, .Xn = problem.StartValues(i)}
                If i > 0 Then optParameters(i).Beziehung = problem.Relationship
            Next
            prob.List_OptParameter = optParameters
        End If
        Individuum.Initialise(prob)
        Dim numParams As Integer = prob.List_OptParameter.Length

        'settings: single-objective defaults, step size vector
        Dim settings As New Settings With {.PES = New Settings_PES()}
        settings.PES.setStandard(EVO_MODE.Single_Objective)
        settings.PES.Mutationsop = mutation
        settings.PES.SetMutation.IsDnVektor = True
        settings.PES.N_Gen = numGenerations

        Dim pes As New PES()
        pes.PesInitialise(settings, prob)

        'reproducible random numbers
        Microsoft.VisualBasic.VBMath.Rnd(-1)
        Microsoft.VisualBasic.VBMath.Randomize(seed)

        'count the mutation fallbacks (#170) and keep the log small
        Dim fallbacks As Integer = 0
        Dim handler As Log.LogMessageAddedEventHandler = Sub(msg) If msg.Contains("No valid value") Then fallbacks += 1
        Log.Reset()
        AddHandler Log.LogMessageAdded, handler

        Dim result As New RunResult With {.FinalBest = Double.MaxValue, .EvaluationsToThreshold = -1}
        Dim evaluations As Integer = 0
        Try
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
                    If testProblem IsNot Nothing Then
                        Dim evaluated As Individuum = ind
                        testProblem.Evaluate(evaluated)
                    Else
                        Dim objective As Double = 0
                        For i As Integer = 0 To NumParameters - 1
                            objective += (ind.OptParameter(i).Xn - problem.Targets(i)) ^ 2
                        Next
                        ind.Objectives(0) = objective
                    End If
                    'distance to the optimal value (only feasible solutions count)
                    If ind.Is_Feasible Then
                        Dim gap = ind.Objectives(0) - problem.OptimalValue
                        If gap < result.FinalBest Then result.FinalBest = gap
                        If result.EvaluationsToThreshold < 0 AndAlso gap < SuccessThreshold Then result.EvaluationsToThreshold = evaluations
                    End If
                    pes.PES_iAkt.iAktNachf = child
                    pes.EsBest(ind)
                Next
                pes.EsEltern()
            Next
        Finally
            RemoveHandler Log.LogMessageAdded, handler
            Log.Reset()
        End Try

        'mean step size of the final parents
        Dim stepSizes As New List(Of Double)
        For parent As Integer = 0 To settings.PES.N_Eltern - 1
            For i As Integer = 0 To numParams - 1
                stepSizes.Add(pes.Best.Db(i, parent, 0))
            Next
        Next
        result.FinalStepSize = stepSizes.Average()
        result.Fallbacks = fallbacks

        Return result

    End Function

End Class
