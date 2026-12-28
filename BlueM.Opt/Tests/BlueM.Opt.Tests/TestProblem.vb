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
Public Class TestProblem

    ''' <summary>
    ''' Start values from the input files must satisfy the parameter relationships
    ''' </summary>
    <TestMethod>
    Public Sub ProblemValidateStartvalues_ChecksRelationships()
        Dim problem As New Problem("PES")
        problem.List_OptParameter = {
            New OptParameter With {.Bezeichnung = "p0", .Xn = 0.6},
            New OptParameter With {.Bezeichnung = "p1", .Xn = 0.4, .Beziehung = Constants.Relationship.smaller_than}
        }
        Dim method = GetType(Problem).GetMethod("Validate_Startvalues", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        Assert.IsNotNull(method)

        'valid start values
        method.Invoke(problem, Nothing)

        'invalid start values
        problem.List_OptParameter(1).Xn = 0.7
        Try
            method.Invoke(problem, Nothing)
            Assert.Fail("Expected an exception")
        Catch ex As Reflection.TargetInvocationException
            StringAssert.Contains(ex.InnerException.Message, "p1")
            StringAssert.Contains(ex.InnerException.Message, "'<'")
        End Try
    End Sub

End Class
