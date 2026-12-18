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
Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class TestSettings

    ''' <summary>
    ''' The diversity tournament is only available (and only switched on automatically) in multi-objective mode
    ''' </summary>
    <TestMethod>
    Public Sub DiversityTournament_OnlyAvailableInMultiObjectiveMode()
        For Each mode In {EVO_MODE.Single_Objective, EVO_MODE.Multi_Objective}
            Dim settings As New Settings_PES()
            settings.setStandard(mode)
            Dim isMultiObjective = (mode = EVO_MODE.Multi_Objective)

            For Each reproductionOperator In {PES_REPRODOP.XY_Discrete, PES_REPRODOP.XY_Average, PES_REPRODOP.XY_Average_Discrete}
                settings.Reproduktionsop = reproductionOperator
                Assert.AreEqual(isMultiObjective, settings.DiversityTournamentEnabled, $"{mode}, {reproductionOperator}")
                Assert.AreEqual(isMultiObjective, settings.Is_DiversityTournament, $"{mode}, {reproductionOperator}")
            Next

            'operators without parent selection: never available
            settings.Reproduktionsop = PES_REPRODOP.XX_Average_Discrete
            Assert.IsFalse(settings.DiversityTournamentEnabled, mode.ToString())
            Assert.IsFalse(settings.Is_DiversityTournament, mode.ToString())
        Next
    End Sub

    ''' <summary>
    ''' The only option for the population quality is "Average" (in both modes)
    ''' </summary>
    <TestMethod>
    Public Sub PopPenaltyOptions_OffersOnlyAverage()
        For Each mode In {EVO_MODE.Single_Objective, EVO_MODE.Multi_Objective}
            Dim settings As New Settings_PES()
            settings.setStandard(mode)

            CollectionAssert.AreEqual({EVO_POP_PENALTY.Average}, settings.PopPenaltyOptions, mode.ToString())
            Assert.AreEqual(EVO_POP_PENALTY.Average, settings.Pop.PopPenalty, mode.ToString())
        Next
    End Sub

    ''' <summary>
    ''' The former multi-objective options "Crowding" and "Span" are silently replaced by "Average" (#183)
    ''' </summary>
    <TestMethod>
    Public Sub PopPenalty_CrowdingAndSpanAreReplacedByAverageWithoutWarning()
        Dim messages As New List(Of String)
        Dim handler As Log.LogMessageAddedEventHandler = Sub(msg) messages.Add(msg)
        AddHandler Log.LogMessageAdded, handler
        Try
            For Each penalty In {EVO_POP_PENALTY.Crowding, EVO_POP_PENALTY.Span}
                Dim settings As New Settings_PES()
                settings.setStandard(EVO_MODE.Multi_Objective)

                settings.Pop.PopPenalty = penalty

                Assert.AreEqual(EVO_POP_PENALTY.Average, settings.Pop.PopPenalty, penalty.ToString())
            Next
            Assert.AreEqual(0, messages.Count)
        Finally
            RemoveHandler Log.LogMessageAdded, handler
        End Try
    End Sub

    ''' <summary>
    ''' Setting the no longer supported option "Worst" results in "Average" and a warning
    ''' </summary>
    <TestMethod>
    Public Sub PopPenalty_WorstIsReplacedByAverage()
        Dim messages As New List(Of String)
        Dim handler As Log.LogMessageAddedEventHandler = Sub(msg) messages.Add(msg)
        AddHandler Log.LogMessageAdded, handler
        Try
            Dim settings As New Settings_PES()
            settings.setStandard(EVO_MODE.Single_Objective)

            settings.Pop.PopPenalty = EVO_POP_PENALTY.Worst

            Assert.AreEqual(EVO_POP_PENALTY.Average, settings.Pop.PopPenalty)
            Assert.AreEqual(1, messages.Count)
            StringAssert.Contains(messages(0), "WARNING")
            StringAssert.Contains(messages(0), "'Worst'")
        Finally
            RemoveHandler Log.LogMessageAdded, handler
        End Try
    End Sub

    ''' <summary>
    ''' Old settings files that use the option "Worst" can still be loaded and use "Average"
    ''' </summary>
    <TestMethod>
    Public Sub Load_SettingsFileWithWorstUsesAverage()
        Dim path = IO.Path.GetTempFileName()
        Try
            Dim settings As New Settings With {.PES = New Settings_PES()}
            settings.PES.setStandard(EVO_MODE.Single_Objective)
            settings.Save(path)

            'simulate an old settings file that uses the option "Worst"
            Dim xml = IO.File.ReadAllText(path)
            Dim oldXml = xml.Replace(">Average</PopPenalty>", ">Worst</PopPenalty>").Replace("PopPenalty=""Average""", "PopPenalty=""Worst""")
            Assert.AreNotEqual(xml, oldXml, "PopPenalty not found in the settings file")
            IO.File.WriteAllText(path, oldXml)

            Dim loaded = Settings.Load(path)

            Assert.AreEqual(EVO_POP_PENALTY.Average, loaded.PES.Pop.PopPenalty)
        Finally
            IO.File.Delete(path)
        End Try
    End Sub

End Class
