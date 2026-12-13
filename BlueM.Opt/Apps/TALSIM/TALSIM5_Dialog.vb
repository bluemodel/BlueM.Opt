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
Imports System.Windows.Forms
Imports Microsoft.Data.Sqlite
Imports BlueM.Opt.Common

Friend Class TALSIM5_Dialog

    Private ReadOnly dbPath As String

    ''' <summary>
    ''' Selected scenario in the dialog, or null if no scenario is selected
    ''' </summary>
    ''' <returns></returns>
    Friend ReadOnly Property SelectedScenario As Talsim5.Scenario
        Get
            Try
                Return CType(ComboBox_Scenario.SelectedItem, Talsim5.Scenario)
            Catch
                Return Nothing
            End Try
        End Get
    End Property

    ''' <summary>
    ''' Selected simulation in the dialog, or null if no simulation is selected
    ''' </summary>
    ''' <returns></returns>
    Friend ReadOnly Property SelectedSimulation As Talsim5.Simulation
        Get
            Try
                Return CType(ComboBox_Simulation.SelectedItem, Talsim5.Simulation)
            Catch
                Return Nothing
            End Try
        End Get
    End Property

    ''' <summary>
    ''' Selected timeseries path in the dialog
    ''' </summary>
    ''' <returns></returns>
    Friend ReadOnly Property TimeseriesPath As String
        Get
            Return Me.TextBox_TimeseriesPath.Text.Trim()
        End Get
    End Property

    ''' <summary>
    ''' Create a new instance of the dialog with the given database IO.Path.
    ''' The dialog will read the scenarios and simulations from the database and show them in the corresponding combo boxes.
    ''' </summary>
    ''' <param name="dbPath">Path to the database</param>
    Public Sub New(dbPath As String)
        ' Dieser Aufruf ist für den Designer erforderlich.
        InitializeComponent()
        ' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.
        Me.dbPath = dbPath

        'show database path
        Me.Label_PathDatabase.Text = dbPath

        'read scenarios from database
        Dim scenarios As New List(Of Talsim5.Scenario)
        Using connection As New SqliteConnection($"Data Source={dbPath};Pooling=False")
            connection.Open()
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "
                    SELECT Id, Name
                    FROM Scenario
                    ORDER BY id
                "
                Using reader As SqliteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim id As Integer = reader.GetInt32(0)
                        Dim name As String = reader.GetString(1)
                        Dim scenario As New Talsim5.Scenario() With {
                            .Id = id,
                            .Name = name
                        }
                        scenarios.Add(scenario)
                    End While
                End Using
            End Using
            connection.Close()
        End Using

        Me.ComboBox_Scenario.Items.AddRange(scenarios.ToArray())
        Me.ComboBox_Scenario.SelectedIndex = 0

        'guess the timeseries path from the database path (usually subfolder "<db_name>_zre")
        Dim dbDir As String = IO.Path.GetDirectoryName(dbPath)
        Dim timeseriesDir As String = IO.Path.Combine(dbDir, IO.Path.GetFileNameWithoutExtension(dbPath) & "_zre")
        If Not IO.Directory.Exists(timeseriesDir) Then
            'use the database directory as timeseries path if the guessed path does not exist
            timeseriesDir = dbDir
        End If
        Me.TextBox_TimeseriesPath.Text = timeseriesDir

    End Sub

    Private Sub ComboBox_Scenario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_Scenario.SelectedIndexChanged
        'read simulations of currently selected scenario from database
        Dim simulations As New List(Of Talsim5.Simulation)
        Using connection As New SqliteConnection($"Data Source={dbPath};Pooling=False")
            connection.Open()
            Using command As SqliteCommand = connection.CreateCommand()
                command.CommandText = "
                    SELECT Id, Description
                    FROM Simulation
                    WHERE ScenarioId = @ScenarioId
                    ORDER BY id
                "
                command.Parameters.AddWithValue("@ScenarioId", Me.SelectedScenario.Id)
                Using reader As SqliteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim id As Integer = reader.GetInt32(0)
                        Dim name As String = reader.GetString(1)
                        Dim simulation As New Talsim5.Simulation() With {
                            .Id = id,
                            .Name = name
                        }
                        simulations.Add(simulation)
                    End While
                End Using
            End Using
            connection.Close()
        End Using

        Me.ComboBox_Simulation.Items.Clear()
        Me.ComboBox_Simulation.Items.AddRange(simulations.ToArray())
        Me.ComboBox_Simulation.SelectedIndex = 0

        If simulations.Count = 0 Then
            MessageBox.Show("The selected scenario does not contain any simulations!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub Button_BrowseFolder_Click(sender As Object, e As EventArgs) Handles Button_BrowseFolder.Click
        If Me.TimeseriesPath <> "" Then
            Me.FolderBrowserDialog1.SelectedPath = Me.TimeseriesPath
        End If
        If Me.FolderBrowserDialog1.ShowDialog() <> DialogResult.OK Then
            Return
        End If
        Me.TextBox_TimeseriesPath.Text = Me.FolderBrowserDialog1.SelectedPath
    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        'Check SelectedScenario
        If Me.SelectedScenario Is Nothing Then
            MessageBox.Show("Please select a scenario!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        'Check SelectedSimulation
        If Me.SelectedSimulation Is Nothing Then
            MessageBox.Show("Please select a simulation!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        'check TimeseriesPath
        If Me.TimeseriesPath = "" Then
            MessageBox.Show("Please select a timeseries path!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        ElseIf Not IO.Directory.Exists(Me.TimeseriesPath) Then
            MessageBox.Show("The selected timeseries path does not exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Else
            'check whether TimeseriesPath contains BIN files
            Dim timeSeriesFiles As IEnumerable(Of String) = IO.Directory.EnumerateFiles(Me.TimeseriesPath)
            Dim binFilesDetected As Boolean = False
            For Each file As String In timeSeriesFiles
                If IO.Path.GetExtension(file).Equals(".bin", StringComparison.CurrentCultureIgnoreCase) Then
                    binFilesDetected = True
                    Exit For
                End If
            Next
            'if NO BIN files found, warn the user and ask for confirmation to continue
            If Not binFilesDetected Then
                Dim dlgResult As DialogResult = MessageBox.Show(
                    "The selected timeseries path does not contain any BIN files!" & Constants.eol &
                    "Are you sure?",
                    "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If dlgResult = DialogResult.No Then
                    Return
                End If
            End If
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
