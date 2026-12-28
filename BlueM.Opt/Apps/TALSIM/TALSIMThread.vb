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
Public Class TalsimThread

    Protected ReadOnly Thread_ID As Integer
    Protected ReadOnly Child_ID As Integer
    Protected ReadOnly WorkFolder As String
    Protected ReadOnly DS_Name As String
    Protected ReadOnly exe_path As String
    Protected SimIsOK As Boolean
    Protected launchReady As Boolean

    Public Sub New(ByVal _Thread_ID As Integer, ByVal _Child_ID As Integer, ByVal _exe_path As String, ByVal _WorkFolder As String, ByVal _DS_Name As String)
        Me.Thread_ID = _Thread_ID
        Me.Child_ID = _Child_ID
        Me.exe_path = _exe_path
        Me.WorkFolder = _WorkFolder
        Me.DS_Name = _DS_Name
    End Sub

    ''' <summary>
    ''' Die Funktion startet die Simulation mit dem entsprechendem WorkingDir
    ''' </summary>
    ''' <remarks></remarks>
    Public Overridable Sub launchSim()

        Dim filestr As IO.FileStream
        Dim strread As IO.StreamReader

        Me.SimIsOK = False
        Dim isFinished As Boolean
        Me.launchReady = False

        'Priority
        Threading.Thread.CurrentThread.Priority = Threading.ThreadPriority.Normal

        Try
            'write a new run file
            Dim runfilename As String = $"{Me.DS_Name}.run"
            Dim runfile As String = IO.Path.Combine(Me.WorkFolder, runfilename)
            Call Me.WriteRunFile(runfile)

            'TALSIM starten
            Dim errfile As String = IO.Path.Combine(Me.WorkFolder, Me.DS_Name & ".err")
            Dim errmsg As String
            Dim simendfile As String = IO.Path.Combine(Me.WorkFolder, Me.DS_Name & ".SIMEND")
            Dim proc As Process
            Dim startInfo As New ProcessStartInfo With {
                .FileName = Me.exe_path,
                .Arguments = runfile,
                .UseShellExecute = True,
                .WindowStyle = ProcessWindowStyle.Hidden,
                .WorkingDirectory = IO.Path.GetDirectoryName(Me.exe_path)
            }

            'Carry out up to 5 simulation attempts, because TALSIM sometimes blocks access to the time series files in multithreading mode
            Dim n_attempts As Integer = 5
            For i_attempt As Integer = 1 To n_attempts

                errmsg = ""
                Me.SimIsOK = False

                'start
                proc = Process.Start(startInfo)
                'DEBUG: write to log
                'BlueM.Opt.Log.AddMessage($"Thread {Me.Thread_ID}: {startInfo.FileName} {startInfo.Arguments}")
                'wait until finished
                Do
                    isFinished = proc.WaitForExit(100)
                    Application.DoEvents()
                Loop Until isFinished
                'close the process
                proc.Close()

                'Simulation erfolgreich?
                If Not IO.File.Exists(errfile) And IO.File.Exists(simendfile) Then
                    Me.SimIsOK = True
                    Exit For
                End If

                'if .ERR file exists, simulation finished with errors
                If IO.File.Exists(errfile) Then
                    'read err-file
                    errmsg = $"Thread {Me.Thread_ID}: TALSIM simulation ended with errors:"
                    filestr = New IO.FileStream(errfile, IO.FileMode.Open, IO.FileAccess.Read)
                    strread = New IO.StreamReader(filestr, Text.Encoding.GetEncoding("iso8859-1"))
                    Dim line As String
                    Do
                        line = strread.ReadLine()
                        errmsg &= Constants.eol & line
                    Loop Until strread.Peek = -1
                    strread.Close()
                    filestr.Close()
                End If

                'if .SIMEND does not exist, simulation aborted prematurely
                If Not IO.File.Exists(simendfile) Then
                    errmsg = $"Thread {Me.Thread_ID}: TALSIM simulation aborted prematurely!"
                End If

                'Log error message
                Log.AddMessage(Log.levels.error, errmsg)

                If i_attempt < n_attempts Then
                    Log.AddMessage(Log.levels.error, $"Thread {Me.Thread_ID}: TALSIM simulation attempt {i_attempt} was unsuccessful, trying again...")
                    Threading.Thread.Sleep(100)
                Else
                    Log.AddMessage(Log.levels.error, $"Thread {Me.Thread_ID}: TALSIM simulation attempt {i_attempt} was unsuccessful, parameter set will be discarded!")
                End If

            Next

        Catch ex As Exception

            'Simulationsfehler aufgetreten
            Log.AddMessage(Log.levels.error, ex.Message)

            'Simulation nicht erfolgreich
            Me.SimIsOK = False

        Finally

            'ready for next sim
            Me.launchReady = True

        End Try

    End Sub

    Public Function Sim_Is_OK() As Boolean
        Sim_Is_OK = Me.SimIsOK
    End Function

    Public Function launch_Ready() As Boolean

        launch_Ready = Me.launchReady
    End Function

    Public Sub set_is_OK()

        Me.SimIsOK = True
    End Sub

    ''' <summary>
    ''' Write a new run file for Talsim with the current dataset and working directory
    ''' This is done for every simulation because the working directory may change
    ''' </summary>
    ''' <param name="runfile">The path to the run file to be written</param>
    Protected Overridable Sub WriteRunFile(runfile As String)

        'read the template run file
        Dim runfileTemplate As String = IO.Path.Combine(Application.StartupPath, "TALSIM", "talsim.run")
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
                'update the sim path
                line = "Path=" & Me.WorkFolder
            ElseIf line.StartsWith("System=") Then
                'update the dataset name
                line = "System=" & Me.DS_Name
            End If
            strwrite.WriteLine(line)
        Next
        strwrite.Close()

    End Sub

    Public Function get_Thread_ID() As Integer
        get_Thread_ID = Me.Thread_ID
    End Function

    Public Function get_Child_ID() As Integer
        get_Child_ID = Me.Child_ID
    End Function

End Class