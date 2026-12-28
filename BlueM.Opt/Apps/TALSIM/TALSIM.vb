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
Imports System.Text.RegularExpressions
Imports System.Threading
Imports BlueM.Opt.Common

''' <summary>
''' Class TALSIM for carrying out simulations using TALSIM
''' </summary>
''' <remarks></remarks>
Public Class Talsim
    Inherits Sim

    ''' <summary>
    ''' Path to the Talsim.Engine executable
    ''' </summary>
    Friend Shared EnginePath As String

    ''' <summary>
    ''' Version of TALSIM.Engine
    ''' </summary>
    Public Shared ReadOnly Property EngineVersion As String
        Get
            Return Talsim._engineVersion
        End Get
    End Property

    Private Shared _engineVersion As String

    ''' <summary>
    ''' List of result file extensions to use (e.g. "WEL", "KTR.WEL", "CHLO.WEL", "WBL", etc.)
    ''' </summary>
    Protected ReadOnly resultFiles As List(Of String)

    '**** Multithreading ****
    Private MyTalsimThreads() As TalsimThread
    Protected MyThreads() As Thread

    ''' <summary>
    ''' Alle Dateiendungen (ohne Punkt), die in einem Datensatz vorkommen können
    ''' </summary>
    ''' <remarks>Die erste Dateiendung in dieser Collection repräsentiert den Datensatz (wird z.B. als Filter für OpenFile-Dialoge verwendet)</remarks>
    Public Overrides ReadOnly Property DatensatzDateiendungen() As List(Of String)
        Get
            Dim exts As New List(Of String)() From {
                "ALL", "SYS", "FKT", "KTR", "EXT", "JGG", "WGG",
                "TGG", "TAL", "HYA", "TRS", "EZG", "EIN", "URB",
                "VER", "RUE", "BEK", "BOA", "BOD", "LNZ", "EFL",
                "DIF", "FKA", "SCE", "QAB", "UPD", "OPF", "KAL",
                "HYO", "TEM", "ZIE", "QUA", "PRO", "GRW", "IRR",
                "RFD", "ABZ"
            }
            Return exts
        End Get
    End Property

    ''' <summary>
    ''' Ob die Anwendung Multithreading unterstützt
    ''' </summary>
    ''' <returns>True</returns>
    Public Overrides ReadOnly Property MultithreadingSupported As Boolean = True

    'Methoden
    '########

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="talsimEnginePath">Optional path to the Talsim executable, if not provided, the default path will be used</param>
    Public Sub New(Optional talsimEnginePath As String = Nothing)

        Call MyBase.New()

        'initialize data structures
        Me.resultFiles = New List(Of String)

        'set path to Talsim executable
        If IsNothing(talsimEnginePath) Then
            'use default path (TALSIM\talsimw64.exe in the application startup directory)
            talsimEnginePath = IO.Path.Combine(Application.StartupPath(), "TALSIM", "talsimw64.exe")
        End If
        Talsim.SetTalsimEnginePath(talsimEnginePath)

    End Sub

    ''' <summary>
    ''' Set the path to the Talsim executable (Talsim.Engine)
    ''' </summary>
    ''' <param name="path">The path to the Talsim executable</param>
    Public Shared Sub SetTalsimEnginePath(path As String)

        If Not IO.File.Exists(path) Then
            Throw New Exception($"Talsim.Engine {path} not found!")
        End If

        Talsim.EnginePath = path

        'update version info
        Talsim._engineVersion = Talsim.getTalsimVersion()
        Log.AddMessage(levels.info, $"Using Talsim.Engine version {Talsim.EngineVersion}")

    End Sub

    ''' <summary>
    ''' Get Talsim version information
    ''' </summary>
    ''' <returns></returns>
    Friend Shared Function getTalsimVersion() As String

        'Dim versionInfo As FileVersionInfo = FileVersionInfo.GetVersionInfo(exePath) ' I wish!

        Dim talsimVersion As String = "unknown"

        Try
            Dim changelogPath As String = IO.Path.Combine(IO.Path.GetDirectoryName(Talsim.EnginePath), "TALSIM.CHANGELOG")
            If Not IO.File.Exists(changelogPath) Then
                Throw New Exception($"Talsim changelog file {changelogPath} not found!")
            End If
            Using strReader As New IO.StreamReader(changelogPath)
                Dim line As String = strReader.ReadLine()
                Do
                    line = strReader.ReadLine()
                    If line.StartsWith("Version") Then
                        Dim m As Match = Regex.Match(line, "Version\s+(\d+\.\d+\.\d+(-.+)?)")
                        If Not m.Success Then
                            Throw New Exception($"Unable to parse Talsim version info from line {line}!")
                        End If
                        talsimVersion = m.Groups(1).Value
                        Exit Do
                    End If
                    If strReader.EndOfStream Then
                        Throw New Exception("Unable to find Talsim version info in changelog file!")
                        Exit Do
                    End If
                Loop
            End Using
        Catch ex As Exception
            Log.AddMessage(levels.error, $"Error occurred while reading Talsim version info: {ex.Message}")
        End Try

        Return talsimVersion

    End Function

    ''' <summary>
    ''' TALSIM Simulationen vorbereiten
    ''' </summary>
    Public Overrides Sub prepareSimulation()

        Call MyBase.prepareSimulation()

        'Thread-Objekte instanzieren
        ReDim MyTalsimThreads(n_Threads - 1)
        For i = 0 To n_Threads - 1
            MyTalsimThreads(i) = New TalsimThread(i, -1, "Folder", Datensatz)
            MyTalsimThreads(i).set_is_OK()
        Next
        ReDim MyThreads(n_Threads - 1)

    End Sub

    Public Overrides Sub setProblem(ByRef prob As Problem)

        Call MyBase.setProblem(prob)

        'TALSIM-spezifische Weiterverarbeitung von ZielReihen:
        Dim objective As ObjectiveFunction

        'Feststellen, welche WEL/WBL-Dateien in Zielfunktionen genutzt werden
        For Each objective In Me.mProblem.List_ObjectiveFunctions
            If Not IsNothing(objective.FileExtension) Then
                Dim fileExtension As String = objective.FileExtension.ToUpper()
                If Not Me.resultFiles.Contains(fileExtension) Then
                    Me.resultFiles.Add(fileExtension)
                End If
            End If
        Next

        'Feststellen, welche WEL/WBL-Dateien in Constraints genutzt werden
        For Each constr As Constraintfunction In Me.mProblem.List_Constraintfunctions
            Dim fileExtension As String = constr.Datei.ToUpper()
            If Not Me.resultFiles.Contains(fileExtension) Then
                Me.resultFiles.Add(fileExtension)
            End If
        Next

    End Sub

    ''' <summary>
    ''' Simulationsparameter einlesen
    ''' </summary>
    Protected Overrides Sub Read_SimParameter()

        Dim line As String
        Dim kvp As String()
        Dim settings As New Dictionary(Of String, String)

        'open the .ALL file
        '------------------
        Dim Datei As String = IO.Path.Combine(Me.WorkDir_Original, Me.Datensatz & ".ALL")

        'read all settings
        Try
            Using FiStr As New IO.FileStream(Datei, IO.FileMode.Open, IO.FileAccess.Read)
                Using StrRead As New IO.StreamReader(FiStr, Text.Encoding.GetEncoding("iso8859-1"))
                    Do
                        line = StrRead.ReadLine.ToString().Trim()

                        If line.Length = 0 Then Continue Do

                        If line.Contains("="c) And Not (line.StartsWith("*"c) Or line.StartsWith("#"c) Or line.StartsWith("["c)) Then
                            kvp = line.Split("=")
                            settings.Add(kvp(0).ToUpper(), kvp(1).ToUpper())
                        End If

                    Loop Until StrRead.Peek() = -1
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception($"Error while reading file {Datei}: {ex.Message}")
        End Try

        'check settings
        'WEL output
        If Not settings.ContainsKey("WEL") Then
            Throw New Exception("Key ""WEL"" not found in .ALL file!")
        End If
        If Not settings("WEL") = "J" Then
            Throw New Exception($"Result output in WEL format is not switched on in {Datei}! Please set to 'WEL=J'!")
        End If

        'Simstart and Simend
        If Not settings.ContainsKey("SIMSTART") Or Not settings.ContainsKey("SIMEND") Then
            Throw New Exception("Key ""SimStart"" and/or ""SimEnd"" not found in .ALL file!")
        End If
        'parse and store SimStart and SimEnd
        'date format can be "dd.MM.yyyy HH:mm" or "dd/MM/yyyy HH:mm"
        Me.SimStart = New DateTime(settings("SIMSTART").Substring(6, 4),
                                   settings("SIMSTART").Substring(3, 2),
                                   settings("SIMSTART").Substring(0, 2),
                                   settings("SIMSTART").Substring(11, 2),
                                   settings("SIMSTART").Substring(14, 2),
                                   0)
        Me.SimEnde = New DateTime(settings("SIMEND").Substring(6, 4),
                                   settings("SIMEND").Substring(3, 2),
                                   settings("SIMEND").Substring(0, 2),
                                   settings("SIMEND").Substring(11, 2),
                                   settings("SIMEND").Substring(14, 2),
                                   0)
        If Not settings.ContainsKey("TIMESTEP_MIN") Then
            Throw New Exception("Key ""TimeStep_min"" not found in .ALL file!")
        End If
        'store timestep length
        'TODO: what if TIMESTEP_MONTH=J?
        Me.SimDT = New TimeSpan(0, settings("TIMESTEP_MIN"), 0)

    End Sub

    ''' <summary>
    ''' Gibt zurück ob ein beliebiger Thread beendet ist und gibt die ID diesen freien Threads zurück
    ''' </summary>
    ''' <param name="Thread_ID"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Protected Overrides Function ThreadFree(ByRef Thread_ID As Integer) As Boolean
        ThreadFree = False

        For Each Thr_C As TalsimThread In MyTalsimThreads
            If Thr_C.Sim_Is_OK = True And Thr_C.get_Child_ID = -1 Then
                ThreadFree = True
                Thread_ID = Thr_C.get_Thread_ID
                Exit For
            End If
        Next

    End Function

    ''' <summary>
    ''' Carry out a multithreaded simulation
    ''' </summary>
    ''' <param name="Thread_ID"></param>
    ''' <param name="Child_ID"></param>
    ''' <returns></returns>
    ''' <remarks>starts a new thread and gives it the Child_ID</remarks>
    Protected Overrides Function launchSim(ByVal Thread_ID As Integer, ByVal Child_ID As Integer) As Boolean

        launchSim = False
        Dim Folder As String

        Folder = getThreadWorkDir(Thread_ID)
        MyTalsimThreads(Thread_ID) = New TalsimThread(Thread_ID, Child_ID, Folder, Datensatz)
        MyThreads(Thread_ID) = New Thread(AddressOf MyTalsimThreads(Thread_ID).launchSim) With {
            .IsBackground = True
        }
        MyThreads(Thread_ID).Start()
        launchSim = True

        Return launchSim

    End Function

    ''' <summary>
    ''' Carry out a simulation (single-threaded)
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Protected Overrides Function launchSim() As Boolean

        Dim filestr As IO.FileStream
        Dim strread As IO.StreamReader
        Dim line As String
        Dim simOK As Boolean
        Dim isFinished As Boolean

        Try

            'write a new run file
            Dim runfilename As String = MyBase.Datensatz & ".run"
            Dim runfile As String = IO.Path.Combine(Me.WorkDir_Current, runfilename)
            Call Me.WriteRunFile(runfile)

            'TALSIM starten
            Dim errfile As String = IO.Path.Combine(Me.WorkDir_Current, Me.Datensatz & ".err")
            Dim simendfile As String = IO.Path.Combine(Me.WorkDir_Current, Me.Datensatz & ".SIMEND")
            Dim proc As Process
            Dim startInfo As New ProcessStartInfo With {
                .FileName = Talsim.EnginePath,
                .Arguments = runfile,
                .UseShellExecute = True,
                .WindowStyle = ProcessWindowStyle.Hidden,
                .WorkingDirectory = IO.Path.GetDirectoryName(Talsim.EnginePath)
            }
            'start
            proc = Process.Start(startInfo)
            'DEBUG: write to log
            'BlueM.Opt.Log.AddMessage(startInfo.FileName & " " & startInfo.Arguments)
            'wait until finished
            Do
                isFinished = proc.WaitForExit(100)
                Application.DoEvents()
            Loop Until isFinished
            'close the process
            proc.Close()

            'if .ERR file exists, simulation finished with errors
            If IO.File.Exists(errfile) Then
                'read err-file
                Dim errmsg As String = "TALSIM simulation ended with errors:"
                filestr = New IO.FileStream(errfile, IO.FileMode.Open, IO.FileAccess.Read)
                strread = New IO.StreamReader(filestr, Text.Encoding.GetEncoding("iso8859-1"))
                Do
                    line = strread.ReadLine()
                    errmsg &= Constants.eol & line
                Loop Until strread.Peek = -1
                strread.Close()
                filestr.Close()

                Throw New Exception(errmsg)
            End If

            'if .SIMEND does not exist, simulation aborted prematurely
            If Not IO.File.Exists(simendfile) Then
                Throw New Exception("TALSIM simulation aborted prematurely!")
            End If

            'Simulation erfolgreich
            simOK = True

        Catch ex As Exception

            'Simulationsfehler aufgetreten
            Log.AddMessage(Log.levels.error, ex.Message)

            'Simulation nicht erfolgreich
            simOK = False

        Finally

            'nothing to do

        End Try

        Return simOK

    End Function

    ''' <summary>
    ''' Write a new run file for Talsim with the current dataset and working directory
    ''' This is done for every simulation because the working directory may change
    ''' </summary>
    ''' <param name="runfile">The path to the run file to be written</param>
    Protected Overridable Sub WriteRunFile(runfile As String)
        Call Talsim.WriteRunFileASCII(runfile, MyBase.WorkDir_Current, MyBase.Datensatz)
    End Sub

    ''' <summary>
    ''' Write a Talsim run file for simulating an ASCII dataset
    ''' </summary>
    ''' <param name="runfile">The path to the run file to be written</param>
    ''' <param name="path">The working directory for the simulation</param>
    ''' <param name="system">The dataset name for the simulation</param>
    Friend Shared Sub WriteRunFileASCII(runfile As String, path As String, system As String)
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
                line = "Path=" & path
            ElseIf line.StartsWith("System=") Then
                'update the dataset name
                line = "System=" & system
            End If
            strwrite.WriteLine(line)
        Next
        strwrite.Close()

    End Sub

    ''' <summary>
    ''' Prüft ob das aktuelle Child mit der ID die oben übergeben wurde fertig ist
    ''' Gibt die Thread ID zurück um zum auswerten in das Arbeitsverzeichnis zu wechseln
    ''' </summary>
    ''' <param name="Thread_ID"></param>
    ''' <param name="SimIsOK"></param>
    ''' <param name="Child_ID"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Protected Overrides Function ThreadReady(ByRef Thread_ID As Integer, ByRef SimIsOK As Boolean, ByVal Child_ID As Integer) As Boolean
        ThreadReady = False

        For Each Thr_C As TalsimThread In MyTalsimThreads
            If Thr_C.launch_Ready = True And Thr_C.get_Child_ID = Child_ID Then
                ThreadReady = True
                SimIsOK = Thr_C.Sim_Is_OK
                Thread_ID = Thr_C.get_Thread_ID
                MyThreads(Thread_ID).Join()
                MyTalsimThreads(Thread_ID) = New TalsimThread(Thread_ID, -1, "Folder", Datensatz)
                MyTalsimThreads(Thread_ID).set_is_OK()
            End If
        Next

    End Function

    ''' <summary>
    ''' Simulationsergebnis lesen
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub SIM_Ergebnis_Lesen()

        'Altes Simulationsergebnis löschen
        Me.SimResult.Clear()

        'Collect required result files and series
        'TODO: das braucht eigentlich nicht nach jeder Simulation nochmal neu getan zu werden
        Dim seriesMap As New Dictionary(Of String, List(Of String)) '{file: [series]}
        For Each fileExtension As String In Me.resultFiles
            seriesMap.Add(fileExtension, New List(Of String))
        Next
        For Each objfunc As ObjectiveFunction In Me.mProblem.List_ObjectiveFunctions
            If objfunc.GetObjType = ObjectiveFunction.ObjectiveType.Series Or
                objfunc.GetObjType = ObjectiveFunction.ObjectiveType.ValueFromSeries Then
                If Not seriesMap(objfunc.FileExtension.ToUpper()).Contains(objfunc.SimResultName) Then
                    seriesMap(objfunc.FileExtension.ToUpper()).Add(objfunc.SimResultName)
                End If
            End If
        Next
        For Each constr As Constraintfunction In Me.mProblem.List_Constraintfunctions
            If Not seriesMap(constr.Datei.ToUpper()).Contains(constr.SimGr) Then
                seriesMap(constr.Datei.ToUpper()).Add(constr.SimGr)
            End If
        Next

        'Read result series from file
        For Each fileExtension As String In Me.resultFiles

            'get a file instance
            Dim fileInstance As Wave.TimeSeriesFile = Wave.TimeSeriesFile.getInstance(IO.Path.Combine(Me.WorkDir_Current, Me.Datensatz & "." & fileExtension))
            'select required series for import
            For Each series As String In seriesMap(fileExtension)
                fileInstance.selectSeries(series)
            Next
            'read the file
            fileInstance.readFile()
            'add time series to SimResults
            For Each ts As Wave.TimeSeries In fileInstance.TimeSeries.Values
                Me.SimResult.Series.Add(ts.Title, ts)
            Next
        Next

    End Sub

End Class