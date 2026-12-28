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
Imports BlueM.Opt.Common

'''<summary>
''' Klasse beinhaltet alle Infomationen für einen Simulationslauf im Thread
''' </summary>
''' <remarks></remarks>
Public Class Talsim5Thread
    Inherits TalsimThread

    Private ReadOnly ScenarioId As Integer
    Private ReadOnly SimulationId As Integer
    Private ReadOnly TimeseriesPath As String

    ''' <summary>
    ''' Path to the database file (in the thread's working directory)
    ''' </summary>
    ''' <returns></returns>
    Private ReadOnly Property DBFile As String
        Get
            Return IO.Path.Combine(Me.WorkFolder, Me.DS_Name & ".db")
        End Get
    End Property

    Public Sub New(_Thread_ID As Integer, _Child_ID As Integer, exePath As String, _WorkFolder As String, _DS_Name As String, scenarioId As Integer, simulationId As Integer, timeseriesPath As String)
        Call MyBase.New(_Thread_ID, _Child_ID, exePath, _WorkFolder, _DS_Name)
        Me.ScenarioId = scenarioId
        Me.SimulationId = simulationId
        Me.TimeseriesPath = timeseriesPath
    End Sub

    ''' <summary>
    ''' Write the required settings into a new run file
    ''' This is done for every simulation because the working directory may change
    ''' </summary>
    ''' <param name="runfile">The path to the run file to be written</param>
    Protected Overrides Sub WriteRunFile(runfile As String)

        'read the template run file
        Dim runfileTemplate As String = IO.Path.Combine(Application.StartupPath, "TALSIM", "talsim5.run")
        If Not IO.File.Exists(runfileTemplate) Then
            Throw New Exception(runfileTemplate & " not found!")
        End If
        Dim filestr As New IO.FileStream(runfileTemplate, IO.FileMode.Open, IO.FileAccess.Read)
        Dim strread As New IO.StreamReader(filestr, Text.Encoding.GetEncoding("iso8859-1"))
        Dim line As String
        Dim lines As New List(Of String)
        Do
            line = strread.ReadLine()
            lines.Add(line)
        Loop Until strread.Peek = -1
        strread.Close()
        filestr.Close()

        'write a new run file
        Dim strwrite As New IO.StreamWriter(runfile, False, Text.Encoding.GetEncoding("iso8859-1"))
        For Each line In lines
            If line.StartsWith("Path=") Then
                line = "Path=" & Me.WorkFolder
            ElseIf line.StartsWith("System=") Then
                line = "System=" & Me.DS_Name
            ElseIf line.StartsWith("DBFile=") Then
                line = "DBFile=" & Me.DBFile
            ElseIf line.StartsWith("ZrePath=") Then
                line = "ZrePath=" & Me.TimeseriesPath & "\"
            ElseIf line.StartsWith("ScenarioId=") Then
                line = "ScenarioId=" & Me.ScenarioId.ToString()
            ElseIf line.StartsWith("SimulationId=") Then
                line = "SimulationId=" & Me.SimulationId.ToString()
            End If
            strwrite.WriteLine(line)
        Next
        strwrite.Close()

    End Sub

End Class