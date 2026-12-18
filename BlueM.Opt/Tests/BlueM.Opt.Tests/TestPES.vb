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
Imports BlueM.Opt.Common
Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class TestPES

    ''' <summary>
    ''' #170: if no valid value can be found for a parameter, the offspring must remain unchanged,
    ''' including the step sizes of all parameters (also those after the failing parameter)
    ''' </summary>
    <TestMethod>
    Public Sub EsMutation_FallsBackToOriginalVectorWhenNoValidMutationCanBeGenerated()
        Dim originalValues = {0.25, 0.75, 0.5}
        Dim originalStepSizes = {0.1, 0.2, 0.3}
        For Each mutationOperator In {PES_MUTATIONSOP.Rechenberg, PES_MUTATIONSOP.Schwefel}
            For Each useStepSizeVector In {False, True}
                'parameter 1 can never satisfy its relationship, parameter 2 comes after the failing parameter
                Dim pes = CreatePES(parameterCount:=3,
                                    impossibleRelationship:=True,
                                    mutationOperator:=mutationOperator,
                                    useStepSizeVector:=useStepSizeVector)
                Dim parameters = pes.EsGetParameter()
                For i As Integer = 0 To 2
                    parameters(i).Xn = originalValues(i)
                    parameters(i).Dn = originalStepSizes(i)
                Next

                pes.EsMutation()

                Dim message = $"Mutation operator: {mutationOperator}, step size vector: {useStepSizeVector}, parameter "
                For i As Integer = 0 To 2
                    Assert.AreEqual(originalValues(i), pes.EsGetParameter()(i).Xn, 0.000001, message & i)
                    Assert.AreEqual(originalStepSizes(i), pes.EsGetParameter()(i).Dn, 0.000001, message & i)
                Next
            Next
        Next
    End Sub

    ''' <summary>
    ''' #170: if no valid value can be found for a parameter, the parent must remain unchanged,
    ''' including the step sizes of all parameters (also those after the failing parameter)
    ''' </summary>
    <TestMethod>
    Public Sub EsPopMutation_FallsBackToOriginalVectorWhenNoValidMutationCanBeGenerated()
        Dim originalValues = {0.25, 0.75, 0.5}
        Dim originalStepSizes = {0.1, 0.2, 0.3}
        Dim valueField = GetType(PES).GetField("Xe", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Dim stepSizeField = GetType(PES).GetField("De", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(valueField)
        Assert.IsNotNull(stepSizeField)

        For Each useStepSizeVector In {False, True}
            'parameter 1 can never satisfy its relationship, parameter 2 comes after the failing parameter
            Dim pes = CreatePES(parentCount:=1,
                                parameterCount:=3,
                                impossibleRelationship:=True,
                                useStepSizeVector:=useStepSizeVector)
            Dim values = DirectCast(valueField.GetValue(pes), Double(,,))
            Dim stepSizes = DirectCast(stepSizeField.GetValue(pes), Double(,,))
            For i As Integer = 0 To 2
                values(i, 0, 0) = originalValues(i)
                stepSizes(i, 0, 0) = originalStepSizes(i)
            Next

            pes.EsPopMutation()

            Dim message = $"Step size vector: {useStepSizeVector}, parameter "
            For i As Integer = 0 To 2
                Assert.AreEqual(originalValues(i), values(i, 0, 0), 0.000001, message & i)
                Assert.AreEqual(originalStepSizes(i), stepSizes(i, 0, 0), 0.000001, message & i)
            Next
        Next
    End Sub

    ''' <summary>
    ''' #170: a warning naming the parameter must be logged when the mutation falls back to the original values
    ''' </summary>
    <TestMethod>
    Public Sub EsMutationAndEsPopMutation_LogWarningWhenFallingBackToOriginalValues()
        Dim messages As New List(Of String)
        Dim handler As Log.LogMessageAddedEventHandler = Sub(msg) messages.Add(msg)
        AddHandler Log.LogMessageAdded, handler
        Try
            'parameter p1 can never satisfy its relationship
            Dim pes = CreatePES(parameterCount:=3, impossibleRelationship:=True)
            pes.EsMutation()
            Assert.AreEqual(1, messages.Count, "EsMutation")
            StringAssert.Contains(messages(0), "WARNING")
            StringAssert.Contains(messages(0), "'p1'")
            StringAssert.Contains(messages(0), "offspring")

            messages.Clear()
            pes = CreatePES(parentCount:=1, parameterCount:=3, impossibleRelationship:=True)
            pes.EsPopMutation()
            Assert.AreEqual(1, messages.Count, "EsPopMutation")
            StringAssert.Contains(messages(0), "'p1'")
            StringAssert.Contains(messages(0), "population parent 1")

            'no warning if a valid mutation is found
            messages.Clear()
            pes = CreatePES(parameterCount:=3)
            pes.EsMutation()
            Assert.AreEqual(0, messages.Count, "Valid mutation")
        Finally
            RemoveHandler Log.LogMessageAdded, handler
        End Try
    End Sub

    ''' <summary>
    ''' Neighbourhood distances are normalized by the range of each objective.
    ''' An objective in which all parents have the same value must not result in NaN distances.
    ''' </summary>
    <TestMethod>
    Public Sub NeighbourhoodAbstandsArray_NormalizesAndSkipsConstantObjectiveDimensions()
        Dim pes = CreatePES(parentCount:=3,
                            mode:=EVO_MODE.Multi_Objective,
                            objectiveCount:=2,
                            reproductionOperator:=PES_REPRODOP.Neighbourhood,
                            recombinationCount:=2)
        'objective 1 varies (range 3), objective 2 is constant for all parents
        Dim objective1 = {0.0, 1.0, 3.0}
        For i As Integer = 0 To 2
            pes.Best.Qb(i, 0, 0) = objective1(i)
            pes.Best.Qb(i, 0, 1) = 5.0
        Next

        Dim method = GetType(PES).GetMethod("Neighbourhood_AbstandsArray", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Dim distanceField = GetType(PES).GetField("PenaltyDistance", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(method)
        Assert.IsNotNull(distanceField)

        method.Invoke(pes, Nothing)

        Dim distances = DirectCast(distanceField.GetValue(pes), Double(,))
        For i As Integer = 0 To 2
            For j As Integer = 0 To 2
                Assert.IsFalse(Double.IsNaN(distances(i, j)), $"Distance ({i}, {j}) is NaN")
                Assert.AreEqual(Math.Abs(objective1(i) - objective1(j)) / 3.0, distances(i, j), 0.000001, $"Distance ({i}, {j})")
            Next
        Next
    End Sub

    ''' <summary>
    ''' Neighbourhood recombination must select the nearest other parents as neighbours,
    ''' i.e. the parent itself must never be selected and no other parent must be skipped
    ''' </summary>
    <TestMethod>
    Public Sub NeighbourhoodEltern_SelectsNearestOtherParents()
        Dim pes = CreatePES(parentCount:=5,
                            mode:=EVO_MODE.Multi_Objective,
                            objectiveCount:=2,
                            reproductionOperator:=PES_REPRODOP.Neighbourhood,
                            recombinationCount:=2)
        'parents on a line, distances between them are all different
        Dim positions = {0.0, 1.0, 3.0, 4.5, 10.0}
        Dim distanceField = GetType(PES).GetField("PenaltyDistance", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Dim method = GetType(PES).GetMethod("Neighbourhood_Eltern", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(distanceField)
        Assert.IsNotNull(method)
        Dim distances = DirectCast(distanceField.GetValue(pes), Double(,))
        For i As Integer = 0 To 4
            For j As Integer = 0 To 4
                distances(i, j) = Math.Abs(positions(i) - positions(j))
            Next
        Next

        Dim expectedNeighbours = {
            ({1, 2}),
            ({0, 2}),
            ({1, 3}),
            ({1, 2}),
            ({2, 3})
        }
        For parent As Integer = 0 To 4
            Dim arguments As Object() = {parent, New Integer(4) {}}
            method.Invoke(pes, arguments)
            Dim neighbours = DirectCast(arguments(1), Integer()).Take(2).ToArray()
            CollectionAssert.AreEquivalent(expectedNeighbours(parent), neighbours, $"Neighbours of parent {parent}")
        Next
    End Sub

    ''' <summary>
    ''' Edge parents of the front for neighbourhood recombination are determined by their objective values
    ''' (smallest or largest value in at least one objective), not by their position in the parent array.
    ''' Objectives in which all parents have the same value do not define edges.
    ''' </summary>
    <TestMethod>
    Public Sub IsNeighbourhoodEdgeParent_UsesObjectiveValues()
        Dim pes = CreatePES(parentCount:=5,
                            mode:=EVO_MODE.Multi_Objective,
                            objectiveCount:=2,
                            reproductionOperator:=PES_REPRODOP.Neighbourhood,
                            recombinationCount:=2)
        'the edges of the front (objective 1 = 0 and 4) are not at index 0 and 4
        Dim objective1 = {2.0, 0.0, 3.0, 4.0, 1.0}
        For i As Integer = 0 To 4
            pes.Best.Qb(i, 0, 0) = objective1(i)
            pes.Best.Qb(i, 0, 1) = 5.0 'constant objective
        Next

        Dim method = GetType(PES).GetMethod("IsNeighbourhoodEdgeParent", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(method)

        Dim expected = {False, True, False, True, False}
        For parent As Integer = 0 To 4
            Assert.AreEqual(expected(parent), CBool(method.Invoke(pes, New Object() {parent})), $"Parent {parent}")
        Next
    End Sub

    ''' <summary>
    ''' Normally distributed random numbers must be finite and have the requested mean and standard deviation
    ''' </summary>
    <TestMethod>
    Public Sub NormalDistributationRND_ReturnsFiniteNormallyDistributedValues()
        Const n As Integer = 100000
        Const sd As Double = 2.0
        Const mean As Double = 3.0
        Microsoft.VisualBasic.VBMath.Rnd(-1)
        Dim values(n - 1) As Double
        For i As Integer = 0 To n - 1
            values(i) = PES.NormalDistributationRND(sd, mean)
            Assert.IsFalse(Double.IsNaN(values(i)) OrElse Double.IsInfinity(values(i)), $"Value {i} is not finite")
        Next
        Dim actualMean = values.Average()
        Dim actualSd = Math.Sqrt(values.Select(Function(x) (x - actualMean) ^ 2).Sum() / (n - 1))
        Assert.AreEqual(mean, actualMean, 0.05)
        Assert.AreEqual(sd, actualSd, 0.05)
    End Sub

    ''' <summary>
    ''' Rechenberg mutation must keep the minimum step size (DnEpsilon), with and without step size vector
    ''' </summary>
    <TestMethod>
    Public Sub EsMutation_RechenbergKeepsMinimumStepSize()
        For Each useStepSizeVector In {False, True}
            Dim pes = CreatePES(parameterCount:=2, mutationOperator:=PES_MUTATIONSOP.Rechenberg, useStepSizeVector:=useStepSizeVector)
            Dim minimumStepSize = GetPrivateField(Of Settings)(pes, "mSettings").PES.SetMutation.DnEpsilon
            Assert.IsTrue(minimumStepSize > 0)
            For seed As Integer = 1 To 20
                Microsoft.VisualBasic.VBMath.Rnd(-seed)
                'step sizes far below the minimum
                For Each parameter In pes.EsGetParameter()
                    parameter.Xn = 0.5
                    parameter.Dn = minimumStepSize / 100
                Next

                pes.EsMutation()

                For Each parameter In pes.EsGetParameter()
                    Assert.IsTrue(parameter.Dn >= minimumStepSize, $"Step size vector: {useStepSizeVector}, seed {seed}: step size {parameter.Dn}")
                Next
            Next
        Next
    End Sub

    ''' <summary>
    ''' The mutation on population level must keep the minimum step size (DnEpsilon), with and without step size vector
    ''' </summary>
    <TestMethod>
    Public Sub EsPopMutation_KeepsMinimumStepSize()
        For Each useStepSizeVector In {False, True}
            Dim pes = CreatePES(parentCount:=2, parameterCount:=2, useStepSizeVector:=useStepSizeVector)
            Dim minimumStepSize = GetPrivateField(Of Settings)(pes, "mSettings").PES.SetMutation.DnEpsilon
            Assert.IsTrue(minimumStepSize > 0)
            Dim values = GetPrivateField(Of Double(,,))(pes, "Xe")
            Dim stepSizes = GetPrivateField(Of Double(,,))(pes, "De")
            For seed As Integer = 1 To 20
                Microsoft.VisualBasic.VBMath.Rnd(-seed)
                'step sizes far below the minimum
                For parent As Integer = 0 To 1
                    For i As Integer = 0 To 1
                        values(i, parent, 0) = 0.5
                        stepSizes(i, parent, 0) = minimumStepSize / 100
                    Next
                Next

                pes.EsPopMutation()

                For parent As Integer = 0 To 1
                    For i As Integer = 0 To 1
                        Assert.IsTrue(stepSizes(i, parent, 0) >= minimumStepSize, $"Step size vector: {useStepSizeVector}, seed {seed}: step size {stepSizes(i, parent, 0)}")
                    Next
                Next
            Next
        Next
    End Sub

    ''' <summary>
    ''' The mutation must keep the maximum step size of 1 (the whole scaled value range),
    ''' for both mutation operators, with and without step size vector, and on population level
    ''' </summary>
    <TestMethod>
    Public Sub Mutation_KeepsMaximumStepSize()
        Const maximumStepSize As Double = 1.0
        For Each mutationOperator In {PES_MUTATIONSOP.Rechenberg, PES_MUTATIONSOP.Schwefel}
            For Each useStepSizeVector In {False, True}
                Dim pes = CreatePES(parentCount:=2, parameterCount:=2, mutationOperator:=mutationOperator, useStepSizeVector:=useStepSizeVector)
                Dim values = GetPrivateField(Of Double(,,))(pes, "Xe")
                Dim stepSizes = GetPrivateField(Of Double(,,))(pes, "De")
                Dim message = $"{mutationOperator}, step size vector: {useStepSizeVector}"
                For seed As Integer = 1 To 10
                    Microsoft.VisualBasic.VBMath.Rnd(-seed)

                    'offspring with step sizes far above the maximum
                    For Each parameter In pes.EsGetParameter()
                        parameter.Xn = 0.5
                        parameter.Dn = 100.0
                    Next
                    pes.EsMutation()
                    For Each parameter In pes.EsGetParameter()
                        Assert.IsTrue(parameter.Dn <= maximumStepSize, $"EsMutation, {message}, seed {seed}: step size {parameter.Dn}")
                    Next

                    'parents with step sizes far above the maximum (population level)
                    For parent As Integer = 0 To 1
                        For i As Integer = 0 To 1
                            values(i, parent, 0) = 0.5
                            stepSizes(i, parent, 0) = 100.0
                        Next
                    Next
                    pes.EsPopMutation()
                    For parent As Integer = 0 To 1
                        For i As Integer = 0 To 1
                            Assert.IsTrue(stepSizes(i, parent, 0) <= maximumStepSize, $"EsPopMutation, {message}, seed {seed}: step size {stepSizes(i, parent, 0)}")
                        Next
                    Next
                Next
            Next
        Next
    End Sub

    ''' <summary>
    ''' A starting step size of 0 (or less) must be rejected, because no mutation would take place
    ''' </summary>
    <TestMethod>
    Public Sub PesInitialise_ThrowsForStartStepSizeNotGreaterThanZero()
        For Each startStepSize In {0.0, -0.1}
            Dim pes = CreatePES()
            Dim settings = GetPrivateField(Of Settings)(pes, "mSettings")
            Dim problem = GetPrivateField(Of Problem)(pes, "mProblem")
            settings.PES.SetMutation.DnStart = startStepSize
            Try
                pes.PesInitialise(settings, problem)
                Assert.Fail($"Expected an exception for a starting step size of {startStepSize}")
            Catch ex As Exception When Not TypeOf ex Is AssertFailedException
                StringAssert.Contains(ex.Message, "starting step size")
            End Try
        Next
    End Sub

    ''' <summary>
    ''' #139: populations are not possible for multi-objective problems
    ''' </summary>
    <TestMethod>
    Public Sub PesInitialise_ThrowsForPopulationsInMultiObjectiveMode()
        Try
            CreatePES(parentCount:=2, mode:=EVO_MODE.Multi_Objective, objectiveCount:=2, populationCount:=2)
            Assert.Fail("Expected an exception")
        Catch ex As Exception When Not TypeOf ex Is AssertFailedException
            StringAssert.Contains(ex.Message, "multi-objective")
        End Try
    End Sub

    ''' <summary>
    ''' Single-objective population selection must prefer a feasible population
    ''' over an infeasible population with a better average objective value
    ''' </summary>
    <TestMethod>
    Public Sub EsPopEltern_PrefersFeasiblePopulationOverInfeasiblePopulation()
        Dim pes = CreatePES(parentCount:=2, populationCount:=2, populationParentCount:=1)
        'population 0: infeasible, better objective; population 1: feasible, worse objective
        SetPopulationParents(pes, population:=0, objective:=1.0, constraint:=-0.5, parameterValue:=0.2)
        SetPopulationParents(pes, population:=1, objective:=10.0, constraint:=0.1, parameterValue:=0.8)

        pes.EsPopEltern()

        Dim populationParameters = GetPrivateField(Of Double(,,))(pes, "Xp")
        Assert.AreEqual(0.8, populationParameters(0, 0, 0), 0.000001, "The feasible population should be selected as population parent")
    End Sub

    ''' <summary>
    ''' Among infeasible populations, the one with the smaller total constraint violation must be preferred
    ''' </summary>
    <TestMethod>
    Public Sub EsPopEltern_PrefersPopulationWithSmallerConstraintViolation()
        Dim pes = CreatePES(parentCount:=2, populationCount:=2, populationParentCount:=1)
        'population 0: larger violation, better objective; population 1: smaller violation, worse objective
        SetPopulationParents(pes, population:=0, objective:=1.0, constraint:=-0.5, parameterValue:=0.2)
        SetPopulationParents(pes, population:=1, objective:=10.0, constraint:=-0.1, parameterValue:=0.8)

        pes.EsPopEltern()

        Dim populationParameters = GetPrivateField(Of Double(,,))(pes, "Xp")
        Assert.AreEqual(0.8, populationParameters(0, 0, 0), 0.000001, "The population with the smaller violation should be selected")
    End Sub

    ''' <summary>
    ''' An infeasible population must not replace a stored feasible population,
    ''' even if its average objective value is better
    ''' </summary>
    <TestMethod>
    Public Sub EsPopBest_DoesNotReplaceFeasiblePopulationWithInfeasiblePopulation()
        Dim pes = CreatePES(parentCount:=2)
        SetPopulationParents(pes, population:=0, objective:=10.0, constraint:=0.1, parameterValue:=0.8)
        SetPopulationParents(pes, population:=0, objective:=1.0, constraint:=-0.5, parameterValue:=0.2)

        Dim populationQuality = GetPrivateField(Of Double(,))(pes, "Qbpop")
        Dim populationViolation = GetPrivateField(Of Double())(pes, "Rbpop")
        Assert.AreEqual(10.0, populationQuality(0, 0), 0.000001)
        Assert.AreEqual(0.0, populationViolation(0), 0.000001)
    End Sub

    ''' <summary>
    ''' Without constraints, populations are compared by their average objective value only
    ''' </summary>
    <TestMethod>
    Public Sub EsPopEltern_WithoutConstraintsUsesAverageObjectiveValue()
        Dim pes = CreatePES(parentCount:=2, constraintCount:=0, populationCount:=2, populationParentCount:=1)
        SetPopulationParents(pes, population:=0, objective:=10.0, constraint:=Nothing, parameterValue:=0.2)
        SetPopulationParents(pes, population:=1, objective:=1.0, constraint:=Nothing, parameterValue:=0.8)

        pes.EsPopEltern()

        Dim populationParameters = GetPrivateField(Of Double(,,))(pes, "Xp")
        Assert.AreEqual(0.8, populationParameters(0, 0, 0), 0.000001)
    End Sub

    ''' <summary>
    ''' Fills the best-value store of all parents of a population with the given values
    ''' and stores the population in the population best-value store (EsPopBest)
    ''' </summary>
    Private Shared Sub SetPopulationParents(pes As PES, population As Integer, objective As Double,
                                            constraint As Double?, parameterValue As Double)
        pes.PES_iAkt.iAktPop = population
        For parent As Integer = 0 To pes.Best.Qb.GetUpperBound(0)
            pes.Best.ID(parent, population) = parent + 1
            pes.Best.Qb(parent, population, 0) = objective
            If constraint.HasValue Then
                pes.Best.Rb(parent, population, 0) = constraint.Value
            End If
            pes.Best.Xb(0, parent, population) = parameterValue
            pes.Best.Db(0, parent, population) = 0.1
        Next
        pes.EsPopBest()
    End Sub

    Private Shared Function GetPrivateField(Of T)(pes As PES, name As String) As T
        Dim field = GetType(PES).GetField(name, Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(field, $"Field {name} not found")
        Return DirectCast(field.GetValue(pes), T)
    End Function

    <TestMethod>
    Public Sub ParetoCrowdingDistance_SkipsConstantObjectiveDimensions()
        Dim functions = CreateCrowdingDistanceFunctions()
        Dim individuals = CreateCrowdingDistanceIndividuals({0.0, 5.0, 10.0})

        functions.Pareto_Crowding_Distance(individuals)

        Assert.AreEqual(1.0, individuals.Single(Function(individual) individual.ID = 2).Distance, 0.000001)
        Assert.AreEqual(2, individuals.Count(Function(individual) individual.Distance = 1.0E+300))
        Assert.IsFalse(individuals.Any(Function(individual) Double.IsNaN(individual.Distance)))

        Dim constantIndividuals = CreateCrowdingDistanceIndividuals({5.0, 5.0, 5.0})
        functions.Pareto_Crowding_Distance(constantIndividuals)

        Assert.IsTrue(constantIndividuals.All(Function(individual) individual.Distance = 0.0))
    End Sub

    <TestMethod>
    Public Sub ParetoCrowdingDistanceSort_SkipsConstantObjectiveDimensions()
        Dim functions = CreateCrowdingDistanceFunctions()
        Dim individuals = CreateCrowdingDistanceIndividuals({0.0, 5.0, 10.0})
        Dim sortMethod = GetType(Functions).GetMethod("Pareto_Crowding_Distance_Sort", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(sortMethod)

        sortMethod.Invoke(functions, {individuals, 0, individuals.GetUpperBound(0)})

        Assert.AreEqual(1.0, individuals.Single(Function(individual) individual.ID = 2).Distance, 0.000001)
        Assert.AreEqual(2, individuals.Count(Function(individual) individual.Distance = 1.0E+300))
        Assert.IsFalse(individuals.Any(Function(individual) Double.IsNaN(individual.Distance)))
    End Sub

    ''' <summary>
    ''' Distances from earlier calculations (e.g. of secondary population members from previous generations)
    ''' must not be included in the crowding distance
    ''' </summary>
    <TestMethod>
    Public Sub ParetoCrowdingDistanceSort_IgnoresDistancesFromEarlierCalculations()
        Dim functions = CreateCrowdingDistanceFunctions()
        Dim individuals = CreateCrowdingDistanceIndividuals({0.0, 5.0, 10.0})
        'stale distances, e.g. the middle individual was a boundary solution in an earlier generation
        individuals(0).Distance = 3.0
        individuals(1).Distance = 1.0E+300
        individuals(2).Distance = 7.0
        Dim sortMethod = GetType(Functions).GetMethod("Pareto_Crowding_Distance_Sort", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(sortMethod)

        sortMethod.Invoke(functions, {individuals, 0, individuals.GetUpperBound(0)})

        Assert.AreEqual(1.0, individuals.Single(Function(individual) individual.ID = 2).Distance, 0.000001)
        Assert.AreEqual(1.0E+300, individuals.Single(Function(individual) individual.ID = 1).Distance)
        Assert.AreEqual(1.0E+300, individuals.Single(Function(individual) individual.ID = 3).Distance)
        'sorted by descending distance: the middle individual comes last
        Assert.AreEqual(2, individuals(2).ID)
    End Sub

    <TestMethod>
    Public Sub EsBest_PrefersFeasibleCandidateOverInfeasibleParent()
        Dim pes = CreatePES()
        pes.EsBest(CreateIndividual(1, New List(Of Double) From {-100}, New List(Of Double) From {-1}))

        pes.EsBest(CreateIndividual(2, New List(Of Double) From {100}, New List(Of Double) From {0.1}))

        Assert.AreEqual(2, pes.Best.ID(0, 0))
        Assert.AreEqual(100.0, pes.Best.Qb(0, 0, 0), 0.000001)
        Assert.AreEqual(0.1, pes.Best.Rb(0, 0, 0), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsBest_PrefersSmallerTotalConstraintViolation()
        Dim pes = CreatePES(constraintCount:=2)
        pes.EsBest(CreateIndividual(1, New List(Of Double) From {-100}, New List(Of Double) From {-2, -1}))

        pes.EsBest(CreateIndividual(2, New List(Of Double) From {100}, New List(Of Double) From {-0.5, -0.25}))

        Assert.AreEqual(2, pes.Best.ID(0, 0))
        Assert.AreEqual(-0.5, pes.Best.Rb(0, 0, 0), 0.000001)
        Assert.AreEqual(-0.25, pes.Best.Rb(0, 0, 1), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsBest_UsesObjectiveValueWhenConstraintViolationMatches()
        Dim pes = CreatePES()
        pes.EsBest(CreateIndividual(1, New List(Of Double) From {10}, New List(Of Double) From {-1}))

        pes.EsBest(CreateIndividual(2, New List(Of Double) From {5}, New List(Of Double) From {-1}))

        Assert.AreEqual(2, pes.Best.ID(0, 0))
        Assert.AreEqual(5.0, pes.Best.Qb(0, 0, 0), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsBest_DoesNotReplaceParentWithGreaterConstraintViolation()
        Dim pes = CreatePES()
        pes.EsBest(CreateIndividual(1, New List(Of Double) From {5}, New List(Of Double) From {-0.5}))

        pes.EsBest(CreateIndividual(2, New List(Of Double) From {-100}, New List(Of Double) From {-1}))

        Assert.AreEqual(1, pes.Best.ID(0, 0))
        Assert.AreEqual(5.0, pes.Best.Qb(0, 0, 0), 0.000001)
        Assert.AreEqual(-0.5, pes.Best.Rb(0, 0, 0), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsBest_ReplacesWorstInfeasibleParentEvenWhenItsObjectiveIsBetter()
        Dim pes = CreatePES(parentCount:=2)
        pes.EsBest(CreateIndividual(1, New List(Of Double) From {-100}, New List(Of Double) From {-1}))
        pes.EsBest(CreateIndividual(2, New List(Of Double) From {50}, New List(Of Double) From {0.1}))

        pes.EsBest(CreateIndividual(3, New List(Of Double) From {100}, New List(Of Double) From {0.2}))

        Assert.AreEqual(3, pes.Best.ID(0, 0))
        Assert.AreEqual(2, pes.Best.ID(1, 0))
        Assert.AreEqual(100.0, pes.Best.Qb(0, 0, 0), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsBest_MultiObjectiveParetoSelectionPrefersFeasibleCandidate()
        Dim pes = CreatePES(parentCount:=1, constraintCount:=1, mode:=EVO_MODE.Multi_Objective, objectiveCount:=2)
        AddMultiObjectiveChild(pes, 0, CreateIndividual(10, New List(Of Double) From {-100, -100}, New List(Of Double) From {-1}))
        AddMultiObjectiveChild(pes, 1, CreateIndividual(11, New List(Of Double) From {100, 100}, New List(Of Double) From {0.1}))

        pes.EsEltern()

        Assert.AreEqual(11, pes.Best.ID(0, 0))
        Assert.AreEqual(100.0, pes.Best.Qb(0, 0, 0), 0.000001)
        Assert.AreEqual(100.0, pes.Best.Qb(0, 0, 1), 0.000001)
        Assert.AreEqual(0.1, pes.Best.Rb(0, 0, 0), 0.000001)
    End Sub

    ''' <summary>
    ''' Comma strategy, multi-objective: a reset parent that was feasible must not dominate infeasible children
    ''' </summary>
    <TestMethod>
    Public Sub EsResetBWSpeicher_CommaStrategyResetParentDoesNotDominateInfeasibleChildren()
        Dim pes = CreatePES(parentCount:=1, constraintCount:=1, mode:=EVO_MODE.Multi_Objective, objectiveCount:=2)
        GetPrivateField(Of Settings)(pes, "mSettings").PES.Strategie = EVO_STRATEGY.Comma_Strategy
        'feasible parent from the previous generation
        pes.Best.ID(0, 0) = 5
        pes.Best.Qb(0, 0, 0) = 1.0
        pes.Best.Qb(0, 0, 1) = 1.0
        pes.Best.Rb(0, 0, 0) = 0.1

        pes.EsResetBWSpeicher()
        'all children are infeasible
        AddMultiObjectiveChild(pes, 0, CreateIndividual(10, New List(Of Double) From {2, 2}, New List(Of Double) From {-1}))
        AddMultiObjectiveChild(pes, 1, CreateIndividual(11, New List(Of Double) From {3, 3}, New List(Of Double) From {-2}))
        pes.EsEltern()

        Assert.AreEqual(10, pes.Best.ID(0, 0), "The child with the smaller violation should become the parent")
        Assert.AreEqual(2.0, pes.Best.Qb(0, 0, 0), 0.000001)
        Assert.IsFalse(pes.SekundärQb.Any(Function(ind) ind.PrimObjectives.Any(Function(value) value >= 1.0E+300)),
                       "The reset parent must not enter the secondary population")
    End Sub

    <TestMethod>
    Public Sub EsBest_MultiObjectiveParetoSelectionPrefersSmallerConstraintViolation()
        Dim pes = CreatePES(parentCount:=1, constraintCount:=2, mode:=EVO_MODE.Multi_Objective, objectiveCount:=2)
        AddMultiObjectiveChild(pes, 0, CreateIndividual(20, New List(Of Double) From {-100, -100}, New List(Of Double) From {-2, -1}))
        AddMultiObjectiveChild(pes, 1, CreateIndividual(21, New List(Of Double) From {100, 100}, New List(Of Double) From {-0.5, -0.25}))

        pes.EsEltern()

        Assert.AreEqual(21, pes.Best.ID(0, 0))
        Assert.AreEqual(-0.5, pes.Best.Rb(0, 0, 0), 0.000001)
        Assert.AreEqual(-0.25, pes.Best.Rb(0, 0, 1), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsBest_MultiObjectiveParetoSelectionRetainsNondominatedTradeoff()
        Dim pes = CreatePES(parentCount:=2, constraintCount:=1, mode:=EVO_MODE.Multi_Objective, objectiveCount:=2)
        AddMultiObjectiveChild(pes, 0, CreateIndividual(30, New List(Of Double) From {0, 10}, New List(Of Double) From {0.1}))
        AddMultiObjectiveChild(pes, 1, CreateIndividual(31, New List(Of Double) From {10, 0}, New List(Of Double) From {0.1}))

        pes.EsEltern()

        CollectionAssert.AreEquivalent({30, 31}, {pes.Best.ID(0, 0), pes.Best.ID(1, 0)})
    End Sub

    ''' <summary>
    ''' Diversity tournament: the candidate on the better (lower) front wins,
    ''' on the same front the candidate with the larger diversity wins
    ''' </summary>
    <TestMethod>
    Public Sub SelectParentPosition_DiversityTournamentPrefersBetterFrontThenLargerDiversity()
        Dim pes = CreatePES(parentCount:=3,
                            mode:=EVO_MODE.Multi_Objective,
                            objectiveCount:=2)
        GetPrivateField(Of Settings)(pes, "mSettings").PES.Is_DiversityTournament = True
        Dim fronts = GetPrivateField(Of Integer(,))(pes, "Front")
        Dim diversity = GetPrivateField(Of Double(,))(pes, "Div")
        Dim method = GetType(PES).GetMethod("SelectParentPosition", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(method)

        'parent 2 is on a better front than parent 0, despite a smaller diversity
        fronts(0, 0) = 2 : diversity(0, 0) = 5.0
        fronts(1, 0) = 1 : diversity(1, 0) = 0.5
        fronts(2, 0) = 1 : diversity(2, 0) = 2.0
        Dim candidates As IList(Of Integer) = New List(Of Integer) From {0, 2}
        For seed As Integer = 1 To 10
            Microsoft.VisualBasic.VBMath.Rnd(-seed)
            Assert.AreEqual(1, CInt(method.Invoke(pes, New Object() {candidates})), $"Front decides (seed {seed})")
        Next

        'parents 1 and 2 are on the same front, parent 2 has the larger diversity
        candidates = New List(Of Integer) From {2, 1}
        For seed As Integer = 1 To 10
            Microsoft.VisualBasic.VBMath.Rnd(-seed)
            Assert.AreEqual(0, CInt(method.Invoke(pes, New Object() {candidates})), $"Diversity decides (seed {seed})")
        Next

        'only one candidate left
        candidates = New List(Of Integer) From {1}
        Assert.AreEqual(0, CInt(method.Invoke(pes, New Object() {candidates})))
    End Sub

    ''' <summary>
    ''' In single-objective mode, the diversity tournament is ignored (e.g. when switched on in an old settings file):
    ''' the parent is drawn at random, with the same random numbers as without tournament
    ''' </summary>
    <TestMethod>
    Public Sub SelectParentPosition_IgnoresDiversityTournamentInSingleObjectiveMode()
        Dim pes = CreatePES(parentCount:=4, reproductionOperator:=PES_REPRODOP.XY_Discrete, recombinationCount:=2)
        Dim settings = GetPrivateField(Of Settings)(pes, "mSettings")
        Dim method = GetType(PES).GetMethod("SelectParentPosition", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(method)
        Dim candidates As IList(Of Integer) = New List(Of Integer) From {0, 1, 2, 3}

        For seed As Integer = 1 To 10
            Dim results As New List(Of Double)
            For Each tournament In {False, True}
                settings.PES.Is_DiversityTournament = tournament
                Microsoft.VisualBasic.VBMath.Rnd(-seed)
                Dim position = CInt(method.Invoke(pes, New Object() {candidates}))
                'the next random number shows whether the same number of random numbers was used
                results.Add(position + Microsoft.VisualBasic.VBMath.Rnd())
            Next
            Assert.AreEqual(results(0), results(1), 0.0, $"seed {seed}")
        Next
    End Sub

    ''' <summary>
    ''' X/Y parent selection must select N_RekombXY different parents
    ''' </summary>
    <TestMethod>
    Public Sub SelectXYParents_SelectsDifferentParents()
        For Each useTournament In {False, True}
            Dim pes = CreatePES(parentCount:=5,
                                mode:=EVO_MODE.Multi_Objective,
                                objectiveCount:=2,
                                reproductionOperator:=PES_REPRODOP.XY_Discrete,
                                recombinationCount:=5)
            GetPrivateField(Of Settings)(pes, "mSettings").PES.Is_DiversityTournament = useTournament
            Dim method = GetType(PES).GetMethod("SelectXYParents", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
            Assert.IsNotNull(method)

            For seed As Integer = 1 To 10
                Microsoft.VisualBasic.VBMath.Rnd(-seed)
                Dim parents = DirectCast(method.Invoke(pes, Nothing), Integer())
                CollectionAssert.AreEquivalent({0, 1, 2, 3, 4}, parents, $"Tournament: {useTournament}, seed {seed}")
            Next
        Next
    End Sub

    ''' <summary>
    ''' Discrete recombination must inherit a parameter with a relationship from the same parent
    ''' as its reference parameter, so that the recombined parameter set does not violate the relationship
    ''' </summary>
    <TestMethod>
    Public Sub EsReproduktion_DiscreteRecombinationInheritsRelatedParametersFromSameParent()
        Dim operators = {
            PES_REPRODOP.XX_Discrete,
            PES_REPRODOP.XX_Average_Discrete,
            PES_REPRODOP.XY_Discrete,
            PES_REPRODOP.XY_Average_Discrete,
            PES_REPRODOP.Neighbourhood
        }
        For Each reproductionOperator In operators
            Dim isNeighbourhood = (reproductionOperator = PES_REPRODOP.Neighbourhood)
            Dim pes = CreatePES(parentCount:=4,
                                mode:=If(isNeighbourhood, EVO_MODE.Multi_Objective, EVO_MODE.Single_Objective),
                                objectiveCount:=If(isNeighbourhood, 2, 1),
                                reproductionOperator:=reproductionOperator,
                                recombinationCount:=If(isNeighbourhood, 2, 3),
                                parameterCount:=2,
                                relationship:=Constants.Relationship.smaller_than)
            'every parent satisfies p1 < p0, but p1 of a parent is larger than p0 of the other parents
            Dim values = GetPrivateField(Of Double(,,))(pes, "Xe")
            Dim stepSizes = GetPrivateField(Of Double(,,))(pes, "De")
            For parent As Integer = 0 To 3
                values(0, parent, 0) = 0.2 * (parent + 1)
                values(1, parent, 0) = 0.2 * (parent + 1) - 0.1
                stepSizes(0, parent, 0) = 0.1
                stepSizes(1, parent, 0) = 0.1
            Next

            For seed As Integer = 1 To 20
                Microsoft.VisualBasic.VBMath.Rnd(-seed)
                pes.EsReproduktion()
                Dim parameters = pes.EsGetParameter()
                Assert.AreEqual(parameters(0).Xn - 0.1, parameters(1).Xn, 0.000001,
                                $"{reproductionOperator}, seed {seed}: p0 = {parameters(0).Xn}, p1 = {parameters(1).Xn}")
            Next
        Next
    End Sub

    ''' <summary>
    ''' Random start values must satisfy the parameter relationships
    ''' </summary>
    <TestMethod>
    Public Sub PESStartvalues_RandomStartValuesSatisfyRelationships()
        For Each relationship In {Constants.Relationship.smaller_than, Constants.Relationship.smaller_equal,
                                  Constants.Relationship.larger_than, Constants.Relationship.larger_equal}
            Dim pes = CreatePES(parentCount:=50,
                                parameterCount:=2,
                                relationship:=relationship,
                                startParameters:=EVO_STARTPARAMETERS.Random)
            Dim problem = GetPrivateField(Of Problem)(pes, "mProblem")

            'same value ranges, then different value ranges that only partly overlap
            For Each range In {(Min:=0.0, Max:=1.0), (Min:=0.5, Max:=2.0)}
                problem.List_OptParameter(1).Min = range.Min
                problem.List_OptParameter(1).Max = range.Max
                pes.PES_Startvalues()

                Dim startValues = GetPrivateField(Of Double(,,))(pes, "Xp")
                Dim distinctValues As New HashSet(Of Double)
                For parent As Integer = 0 To 49
                    Dim reference = problem.List_OptParameter(0).Min + (problem.List_OptParameter(0).Max - problem.List_OptParameter(0).Min) * startValues(0, parent, 0)
                    Dim value = problem.List_OptParameter(1).Min + (problem.List_OptParameter(1).Max - problem.List_OptParameter(1).Min) * startValues(1, parent, 0)
                    Assert.IsTrue(Problem.isRelationshipSatisfied(value, relationship, reference),
                                  $"{relationship}, range {range}, parent {parent}: {value} vs. {reference}")
                    Assert.IsTrue(startValues(1, parent, 0) >= 0 AndAlso startValues(1, parent, 0) <= 1)
                    distinctValues.Add(startValues(1, parent, 0))
                Next
                Assert.IsTrue(distinctValues.Count > 1, "Start values should be random")
            Next
        Next
    End Sub

    ''' <summary>
    ''' If no random start values can satisfy the relationships, an exception must be thrown
    ''' </summary>
    <TestMethod>
    Public Sub PESStartvalues_ThrowsIfRelationshipCanNotBeSatisfied()
        Try
            CreatePES(parameterCount:=2, impossibleRelationship:=True, startParameters:=EVO_STARTPARAMETERS.Random)
            Assert.Fail("Expected an exception")
        Catch ex As Exception When Not TypeOf ex Is AssertFailedException
            StringAssert.Contains(ex.Message, "relationships")
        End Try
    End Sub

    ''' <summary>
    ''' Starting value for the mutation of a parameter with a relationship (x1 <= x0)
    ''' </summary>
    <TestMethod>
    Public Sub GetMutationBaseValue_FollowsReferenceParameterOnlyIfRelationshipIsViolated()
        Dim pes = CreatePES(parameterCount:=2, relationship:=Constants.Relationship.smaller_equal)
        Dim method = GetType(PES).GetMethod("GetMutationBaseValue", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(method)
        Dim baseValue = Function(ipara As Integer, parent As Double, oldReference As Double, newReference As Double) As Double
                            Return CDbl(method.Invoke(pes, New Object() {ipara, parent, oldReference, newReference}))
                        End Function

        'parameter without relationship (index 0): always the parent value
        Assert.AreEqual(0.4, baseValue(0, 0.4, 0.6, 0.3), 0.000001)
        'relationship still satisfied (0.4 <= 0.5): parent value
        Assert.AreEqual(0.4, baseValue(1, 0.4, 0.6, 0.5), 0.000001)
        'relationship violated (0.4 > 0.3): the parameter follows the shift of the reference parameter (-0.3)
        Assert.AreEqual(0.1, baseValue(1, 0.4, 0.6, 0.3), 0.000001)
        'the result is limited to [0, 1]
        Assert.AreEqual(0.0, baseValue(1, 0.4, 0.6, 0.1), 0.000001)
    End Sub

    <TestMethod>
    Public Sub EsReproduktion_XYVariantsHandleOnlyOneParentLeft()
        Dim operators = {
            PES_REPRODOP.XY_Discrete,
            PES_REPRODOP.XY_Average,
            PES_REPRODOP.XY_Average_Discrete
        }
        Dim parameterField = GetType(PES).GetField("Xe", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(parameterField)

        For Each reproductionOperator In operators
            Dim pes = CreatePES(parentCount:=3,
                                mode:=EVO_MODE.Multi_Objective,
                                objectiveCount:=2,
                                reproductionOperator:=reproductionOperator,
                                recombinationCount:=3)
            Dim parameters = DirectCast(parameterField.GetValue(pes), Double(,,))
            parameters(0, 0, 0) = 1
            parameters(0, 1, 0) = 10
            parameters(0, 2, 0) = 100

            pes.EsReproduktion()

            Dim value = pes.EsGetParameter()(0).Xn
            If reproductionOperator = PES_REPRODOP.XY_Average Then
                Assert.AreEqual(37.0, value, 0.000001)
            Else
                CollectionAssert.Contains({1.0, 10.0, 100.0}, value)
            End If
        Next
    End Sub

    <TestMethod>
    Public Sub EsReproduktion_XYAverageDiversityTournamentUsesListPositionsForRemoval()
        Const seed As Integer = 1
        Dim pes = CreatePES(parentCount:=5,
                            mode:=EVO_MODE.Multi_Objective,
                            objectiveCount:=2,
                            reproductionOperator:=PES_REPRODOP.XY_Average,
                            recombinationCount:=3)
        Dim parameterValues = {1.0, 10.0, 100.0, 1000.0, 10000.0}
        Dim frontField = GetType(PES).GetField("Front", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Dim diversityField = GetType(PES).GetField("Div", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Dim parameterField = GetType(PES).GetField("Xe", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(frontField)
        Assert.IsNotNull(diversityField)
        Assert.IsNotNull(parameterField)
        Dim fronts = DirectCast(frontField.GetValue(pes), Integer(,))
        Dim diversity = DirectCast(diversityField.GetValue(pes), Double(,))
        Dim parameters = DirectCast(parameterField.GetValue(pes), Double(,,))
        Dim controlledFronts = {0, 2, 3, 1, 4}

        Dim parentValues As New List(Of Double)
        Dim parentFronts As New List(Of Double)
        Dim parentDiversity As New List(Of Double)
        For i As Integer = 0 To parameterValues.Length - 1
            parentValues.Add(parameterValues(i))
            parameters(0, i, 0) = parameterValues(i)
            fronts(i, 0) = controlledFronts(i)
            diversity(i, 0) = 0
            parentFronts.Add(controlledFronts(i))
            parentDiversity.Add(0)
        Next

        Dim expectedValue = GetExpectedXYAverage(parentValues, parentFronts, parentDiversity, seed)
        Microsoft.VisualBasic.VBMath.Rnd(-seed)
        pes.EsReproduktion()

        Dim recombinedValue = pes.EsGetParameter()(0).Xn
        Assert.AreEqual(expectedValue, recombinedValue, 0.000001,
                        $"XY recombination selected unexpected parents for random seed {seed}.")
    End Sub

    Private Shared Function GetExpectedXYAverage(parentValues As List(Of Double),
                                                  parentFronts As List(Of Double),
                                                  parentDiversity As List(Of Double),
                                                  seed As Integer) As Double
        Microsoft.VisualBasic.VBMath.Rnd(-seed)

        Dim remainingParents As New List(Of Integer)(Enumerable.Range(0, parentValues.Count))
        Dim selectedValue As Double = 0
        For i As Integer = 0 To 2
            Dim firstPosition = CInt(Int(remainingParents.Count * Microsoft.VisualBasic.VBMath.Rnd()))
            Dim secondPosition As Integer
            Do
                secondPosition = CInt(Int(remainingParents.Count * Microsoft.VisualBasic.VBMath.Rnd()))
            Loop While secondPosition = firstPosition

            Dim firstParent = remainingParents(firstPosition)
            Dim secondParent = remainingParents(secondPosition)
            Dim selectedPosition As Integer
            If parentFronts(firstParent) < parentFronts(secondParent) Then
                selectedPosition = firstPosition
            ElseIf parentFronts(firstParent) > parentFronts(secondParent) Then
                selectedPosition = secondPosition
            ElseIf parentDiversity(firstParent) > parentDiversity(secondParent) Then
                selectedPosition = firstPosition
            ElseIf parentDiversity(firstParent) < parentDiversity(secondParent) Then
                selectedPosition = secondPosition
            ElseIf CInt(Int(2 * Microsoft.VisualBasic.VBMath.Rnd())) = 0 Then
                selectedPosition = firstPosition
            Else
                selectedPosition = secondPosition
            End If

            selectedValue += parentValues(remainingParents(selectedPosition)) / 3
            remainingParents.RemoveAt(selectedPosition)
        Next

        Return selectedValue
    End Function

    Private Shared Function CreateCrowdingDistanceFunctions() As Functions
        Dim problem As New Problem("Test")
        ReDim problem.List_ObjectiveFunctions(1)
        For i As Integer = 0 To problem.List_ObjectiveFunctions.GetUpperBound(0)
            problem.List_ObjectiveFunctions(i) = New ObjectiveFunction_Series With {
                .isPrimObjective = True,
                .Direction = EVO_DIRECTION.Minimization
            }
        Next
        problem.List_Constraintfunctions = {New Constraintfunction()}
        problem.List_OptParameter = {New OptParameter With {.Min = 0, .Max = 1}}

        Individuum.Initialise(problem)
        Return New Functions(problem, 0, 3, False, 0, 0, False, 0)
    End Function

    Private Shared Function CreateCrowdingDistanceIndividuals(objectiveValues As Double()) As Individuum()
        Dim individuals(objectiveValues.Length - 1) As Individuum
        For i As Integer = 0 To objectiveValues.Length - 1
            individuals(i) = New Individuum_PES("test", i + 1) With {
                .Objectives = {5.0, objectiveValues(i)}
            }
        Next
        Return individuals
    End Function

    Private Shared Sub AddMultiObjectiveChild(pes As PES, childIndex As Integer, individual As Individuum_PES)
        pes.PES_iAkt.iAktNachf = childIndex
        pes.EsBest(individual)
    End Sub

    Private Shared Function CreatePES(Optional parentCount As Integer = 1,
                                      Optional constraintCount As Integer = 1,
                                      Optional mode As EVO_MODE = EVO_MODE.Single_Objective,
                                      Optional objectiveCount As Integer = 1,
                                      Optional reproductionOperator As PES_REPRODOP = PES_REPRODOP.Selection,
                                      Optional recombinationCount As Integer = 1,
                                      Optional parameterCount As Integer = 1,
                                      Optional impossibleRelationship As Boolean = False,
                                      Optional mutationOperator As PES_MUTATIONSOP = PES_MUTATIONSOP.Rechenberg,
                                      Optional useStepSizeVector As Boolean = False,
                                      Optional populationCount As Integer = 1,
                                      Optional populationParentCount As Integer = 1,
                                      Optional relationship As Constants.Relationship = Constants.Relationship.none,
                                      Optional startParameters As EVO_STARTPARAMETERS = EVO_STARTPARAMETERS.Original) As PES
        Dim problem As New Problem("Test")
        ReDim problem.List_ObjectiveFunctions(objectiveCount - 1)
        For i As Integer = 0 To objectiveCount - 1
            problem.List_ObjectiveFunctions(i) = New ObjectiveFunction_Series With {
                .isPrimObjective = True,
                .Direction = EVO_DIRECTION.Minimization
            }
        Next
        problem.List_Constraintfunctions = New Constraintfunction(constraintCount - 1) {}
        For i As Integer = 0 To constraintCount - 1
            problem.List_Constraintfunctions(i) = New Constraintfunction()
        Next
        Dim optParameters(parameterCount - 1) As OptParameter
        For i As Integer = 0 To parameterCount - 1
            optParameters(i) = New OptParameter With {.Bezeichnung = $"p{i}", .Min = 0, .Max = 1}
        Next
        If impossibleRelationship Then
            optParameters(0).Min = 0
            optParameters(0).Max = 0
            optParameters(1).Min = 1
            optParameters(1).Max = 1
            optParameters(1).Beziehung = Constants.Relationship.smaller_than
        End If
        If relationship <> Constants.Relationship.none Then
            'parameter 1 has a relationship to parameter 0
            optParameters(1).Beziehung = relationship
        End If
        problem.List_OptParameter = optParameters

        Individuum.Initialise(problem)

        Dim settings As New Settings With {
            .PES = New Settings_PES()
        }
        settings.PES.setStandard(mode)
        settings.PES.N_Eltern = parentCount
        settings.PES.N_Nachf = Math.Max(2, parentCount + 1)
        settings.PES.Reproduktionsop = reproductionOperator
        settings.PES.N_RekombXY = recombinationCount
        settings.PES.Mutationsop = mutationOperator
        settings.PES.SetMutation.IsDnVektor = useStepSizeVector
        settings.PES.Startparameter = startParameters
        If populationCount > 1 Then
            settings.PES.Pop.Is_POPUL = True
            settings.PES.Pop.N_Popul = populationCount
            settings.PES.Pop.N_PopEltern = populationParentCount
        End If

        Dim pes As New PES()
        pes.PesInitialise(settings, problem)
        Return pes
    End Function

    Private Shared Function CreateIndividual(id As Integer, objectives As List(Of Double),
                                             constraints As List(Of Double)) As Individuum_PES
        Dim individual As New Individuum_PES("test", id)
        For i As Integer = 0 To objectives.Count - 1
            individual.Objectives(i) = objectives(i)
        Next
        For i As Integer = 0 To constraints.Count - 1
            individual.Constraints(i) = constraints(i)
        Next
        individual.OptParameter(0).Xn = id / 10.0
        individual.OptParameter(0).Dn = id / 100.0
        Return individual
    End Function

End Class
