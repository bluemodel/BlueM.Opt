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
'MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
'GNU General Public License for more details.
'
'You should have received a copy of the GNU General Public License
'along with this program. If not, see <https://www.gnu.org/licenses/>.
'
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports BlueM.Opt.MO_Indicators

<TestClass>
Public Class TestHypervolume

    <TestMethod>
    Public Sub Initialize_Method0_WithParameters()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset)

        Assert.IsInstanceOfType(Of Hypervolume)(indicator)
        Assert.AreEqual(2, indicator.dimension)
        Assert.AreSequenceEqual(minmax, indicator.minmax)
        Assert.AreEqual(0, indicator.method)
        Assert.AreSequenceEqual(nadir, indicator.nadir)
        Assert.AreSequenceEqual(dataset.Cast(Of Double).ToArray(), indicator.dataset.Cast(Of Double).ToArray())
    End Sub

    <TestMethod>
    Public Sub Initialize_Method0()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset)

        Assert.IsInstanceOfType(Of Hypervolume)(indicator)
    End Sub

    <TestMethod>
    Public Sub Initialize_Method1()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}
        Dim referenceSet As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset, referenceSet)

        Assert.IsInstanceOfType(Of Hypervolume)(indicator)
    End Sub

    <TestMethod>
    Public Sub Initialize_Method1_WithParameters()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}
        Dim referenceSet As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset, referenceSet)

        Assert.IsInstanceOfType(Of Hypervolume)(indicator)
        Assert.AreEqual(2, indicator.dimension)
        Assert.AreSequenceEqual(minmax, indicator.minmax)
        Assert.AreEqual(1, indicator.method)
        Assert.AreSequenceEqual(nadir, indicator.nadir)
        Assert.AreSequenceEqual(dataset.Cast(Of Double).ToArray(), indicator.dataset.Cast(Of Double).ToArray())
        Assert.AreSequenceEqual(referenceSet.Cast(Of Double).ToArray(), indicator.referenceset.Cast(Of Double).ToArray())
    End Sub

    <TestMethod>
    Public Sub Calculate_Method0_ReturnsExpectedHypervolume()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset)

        Assert.AreEqual(-7.25, indicator.calc_indicator(), 0.000001)
    End Sub

    <TestMethod>
    Public Sub Calculate_Method1_ReturnsZeroForIdenticalSets()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}
        Dim referenceSet As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset, referenceSet)

        Assert.AreEqual(0.0, indicator.calc_indicator(), 0.000001)
    End Sub

    <TestMethod>
    Public Sub Calculate_Method0_AfterDatasetUpdates()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset)

        Assert.AreEqual(-7.25, indicator.calc_indicator(), 0.000001)

        dataset(0, 0) = 0.0
        indicator.update_dataset(dataset)
        Assert.AreEqual(-8.25, indicator.calc_indicator(), 0.000001)

        dataset(0, 1) = 4.0
        indicator.update_dataset(dataset)
        Assert.AreEqual(-6.75, indicator.calc_indicator(), 0.000001)
    End Sub

    <TestMethod>
    Public Sub Calculate_Method0_AfterDatasetUpdateUpdatesNadir()
        Dim minmax As Boolean() = {False, False}
        Dim nadir As Double() = {4.0, 4.0}
        Dim dataset As Double(,) = {{1.0, 3.0}, {1.5, 1.5}, {3.0, 1.0}}

        Dim indicator = MO_IndicatorFabrik.GetInstance(MO_IndicatorFabrik.IndicatorsType.Hypervolume,
                                                       minmax, nadir, dataset)

        Assert.AreEqual(-7.25, indicator.calc_indicator(), 0.000001)

        dataset(0, 0) = 0.0
        indicator.update_dataset(dataset)
        Assert.AreEqual(-8.25, indicator.calc_indicator(), 0.000001)

        dataset(0, 1) = 5.0
        indicator.update_dataset(dataset)
        Assert.AreEqual(-9.25, indicator.calc_indicator(), 0.000001)
        Assert.AreEqual(5.0, indicator.nadir(1), 0.000001)
    End Sub

End Class
