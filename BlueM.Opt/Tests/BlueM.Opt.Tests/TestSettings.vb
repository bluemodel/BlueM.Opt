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
    ''' The option "Worst" for the population quality is no longer offered in single-objective mode
    ''' </summary>
    <TestMethod>
    Public Sub PopPenaltyOptions_SingleObjectiveOffersOnlyAverage()
        Dim settings As New Settings_PES()
        settings.setStandard(EVO_MODE.Single_Objective)

        CollectionAssert.AreEqual({EVO_POP_PENALTY.Average}, settings.PopPenaltyOptions)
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
