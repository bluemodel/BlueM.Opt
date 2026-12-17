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

    Private Shared Sub AddMultiObjectiveChild(pes As PES, childIndex As Integer, individual As Individuum_PES)
        pes.PES_iAkt.iAktNachf = childIndex
        pes.EsBest(individual)
    End Sub

    Private Shared Function CreatePES(Optional parentCount As Integer = 1,
                                      Optional constraintCount As Integer = 1,
                                      Optional mode As EVO_MODE = EVO_MODE.Single_Objective,
                                      Optional objectiveCount As Integer = 1) As PES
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
        problem.List_OptParameter = {New OptParameter With {.Min = 0, .Max = 1}}

        Individuum.Initialise(problem)

        Dim settings As New Settings With {
            .PES = New Settings_PES()
        }
        settings.PES.setStandard(mode)
        settings.PES.N_Eltern = parentCount
        settings.PES.N_Nachf = Math.Max(2, parentCount + 1)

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
