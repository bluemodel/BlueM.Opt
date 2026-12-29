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
Imports System.Threading
Imports BlueM.Opt.Common
Imports BlueM.DllAdapter

''' <summary>
''' Klasse BlueMSim
''' Funktionen zur Kontrolle von BlueM.Sim
''' </summary>
Public Class BlueMSim
    Inherits Sim

    'Eigenschaften
    '#############

    'BlueM DLL
    '---------
    Private ReadOnly dll_path As String
    Private bluem_dll() As BlueM_EngineDotNetAccess

    'Misc
    '----
    Private useKWL As Boolean       'gibt an, ob die KWL-Datei benutzt wird

    '**** Multithreading ****
    Dim MyBlueMThreads() As BlueMSimThread
    Dim MyThreads() As Thread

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
                "DIF", "ZRE", "BIN", "FKA", "YSP", "AUA", "SMZ",
                "SBF", "WTP"
            }
            Return exts
        End Get
    End Property

    ''' <summary>
    ''' Ob die Anwendung Multithreading unterstützt
    ''' </summary>
    ''' <returns>True</returns>
    Public Overrides ReadOnly Property MultithreadingSupported() As Boolean
        Get
            Return True
        End Get
    End Property

    'Methoden
    '########

    ''' <summary>
    ''' Konstruktor
    ''' </summary>
    Public Sub New()

        Call MyBase.New()

        'Daten belegen
        '-------------
        Me.useKWL = False

        'Pfad zu BlueM.DLL bestimmen
        '---------------------------
        dll_path = IO.Path.Combine(Application.StartupPath(), "BlueM.Sim", "BlueM.Sim.dll")

        If Not IO.File.Exists(dll_path) Then
            Throw New Exception("BlueM.Sim.dll nicht gefunden!")
        End If

    End Sub

    ''' <summary>
    ''' BlueM.Sim Simulationen vorbereiten
    ''' </summary>
    Public Overrides Sub prepareSimulation()

        Call MyBase.prepareSimulation()

        'BlueM DLL instanzieren je nach Anzahl der Threads
        '-------------------------------------------------
        ReDim bluem_dll(n_Threads - 1)
        Dim i As Integer

        For i = 0 To n_Threads - 1
            bluem_dll(i) = New BlueM_EngineDotNetAccess(dll_path)
        Next

        'Thread-Objekte instanzieren
        ReDim MyBlueMThreads(n_Threads - 1)
        For i = 0 To n_Threads - 1
            MyBlueMThreads(i) = New BlueMSimThread(i, -1, "Folder", Datensatz, bluem_dll(i))
            MyBlueMThreads(i).set_is_OK()
        Next
        ReDim MyThreads(n_Threads - 1)

    End Sub

    Public Overrides Sub setProblem(ByRef prob As Problem)

        Call MyBase.setProblem(prob)

        'BlueM-spezifische Weiterverarbeitung von ZielReihen:
        '====================================================
        Dim objective As ObjectiveFunction

        'KWL: Feststellen, ob irgendeine Zielfunktion die KWL-Datei benutzt
        '------------------------------------------------------------------
        For Each objective In Me.mProblem.List_ObjectiveFunctions
            If objective.FileExtension.Equals("KWL", StringComparison.CurrentCultureIgnoreCase) Then
                Me.useKWL = True
                Exit For
            End If
        Next
        For Each constr As Constraintfunction In Me.mProblem.List_Constraintfunctions
            If constr.Datei.Equals("KWL", StringComparison.CurrentCultureIgnoreCase) Then
                Me.useKWL = True
                Exit For
            End If
        Next

    End Sub

    ''' <summary>
    ''' Simulationsparameter einlesen
    ''' </summary>
    Protected Overrides Sub Read_SimParameter()

        Dim SimStart_str As String = ""
        Dim SimEnde_str As String = ""
        Dim SimDT_str As String = ""
        Dim Ganglinie As String = ""
        Dim CSV_Format As String = ""

        'ALL-Datei öffnen
        '----------------
        Dim Datei As String = IO.Path.Combine(Me.WorkDir_Original, Me.Datensatz & ".ALL")

        Dim FiStr As New IO.FileStream(Datei, IO.FileMode.Open, IO.FileAccess.Read)
        Dim StrRead As New IO.StreamReader(FiStr, Text.Encoding.GetEncoding("iso8859-1"))

        'Alle Zeilen durchlaufen
        Dim Zeile As String
        Do
            Zeile = StrRead.ReadLine.ToString()

            'Simulationszeitraum auslesen
            If Zeile.StartsWith(" SimBeginn - SimEnde ............:") Then
                SimStart_str = Zeile.Substring(35, 16)
                SimEnde_str = Zeile.Substring(54, 16)
            End If

            'Zeitschrittweite auslesen
            If Zeile.StartsWith(" Zeitschrittlaenge [min] ........:") Then
                SimDT_str = Zeile.Substring(35).Trim
            End If

            'Überprüfen ob die Ganglinien (.WEL Datei) ausgegeben wird
            If Zeile.StartsWith(" Ganglinienausgabe ....... [J/N] :") Then
                Ganglinie = Zeile.Substring(35).Trim
            End If

            'Überprüfen ob CSV Format eingeschaltet ist
            If Zeile.StartsWith(" ... CSV-Format .......... [J/N] :") Then
                CSV_Format = Zeile.Substring(35).Trim
            End If

        Loop Until StrRead.Peek() = -1

        'SimStart und SimEnde in echtes Datum konvertieren
        Me.SimStart = New DateTime(SimStart_str.Substring(6, 4), SimStart_str.Substring(3, 2), SimStart_str.Substring(0, 2), SimStart_str.Substring(11, 2), SimStart_str.Substring(14, 2), 0)
        Me.SimEnde = New DateTime(SimEnde_str.Substring(6, 4), SimEnde_str.Substring(3, 2), SimEnde_str.Substring(0, 2), SimEnde_str.Substring(11, 2), SimEnde_str.Substring(14, 2), 0)

        'Zeitschrittweite in echte Dauer konvertieren
        Me.SimDT = New TimeSpan(0, Convert.ToInt16(SimDT_str), 0)

        'Fehlermeldung Ganglinie nicht eingeschaltet
        If Ganglinie <> "J" Then
            Throw New Exception("Die Ganglinienausgabe (.WEL Datei) ist nicht eingeschaltet. Bitte in .ALL Datei unter 'Ganglinienausgabe' einschalten")
        End If

        'Fehlermeldung CSv Format nicht eingeschaltet
        If CSV_Format <> "J" Then
            Throw New Exception("Das CSV Format für die .WEL Datei ist nicht eingeschaltet. Bitte in .ALL unter '... CSV-Format' einschalten.")
        End If

    End Sub

    ''' <summary>
    ''' Gibt zurück ob ein beliebiger Thread beendet ist und ibt die ID diesen freien Threads zurück
    ''' </summary>
    Protected Overrides Function ThreadFree(ByRef Thread_ID As Integer) As Boolean
        ThreadFree = False

        For Each Thr_C As BlueMSimThread In MyBlueMThreads
            If Thr_C.Sim_Is_OK = True And Thr_C.get_Child_ID = -1 Then
                ThreadFree = True
                Thread_ID = Thr_C.get_Thread_ID
                Exit For
            End If
        Next

    End Function

    ''' <summary>
    ''' BlueM.Sim ausführen (simulieren)
    ''' Startet einen neuen Thread und übergibt ihm die Child ID
    ''' </summary>
    Protected Overrides Function launchSim(ByVal Thread_ID As Integer, ByVal Child_ID As Integer) As Boolean

        launchSim = False
        Dim Folder As String

        Folder = getThreadWorkDir(Thread_ID)
        MyBlueMThreads(Thread_ID) = New BlueMSimThread(Thread_ID, Child_ID, Folder, Datensatz, bluem_dll(Thread_ID))
        MyThreads(Thread_ID) = New Thread(AddressOf MyBlueMThreads(Thread_ID).launchSim) With {
            .IsBackground = True
        }
        MyThreads(Thread_ID).Start()
        launchSim = True

        Return launchSim

    End Function

    ''' <summary>
    ''' BlueM.Sim ohne Thread ausführen
    ''' </summary>
    Protected Overrides Function launchSim() As Boolean

        Dim simOK As Boolean

        Try

            'Datensatz übergeben und initialisieren
            Call bluem_dll(0).Initialize(IO.Path.Combine(Me.WorkDir_Current, Me.Datensatz))

            Dim SimEnde As DateTime = BlueM_EngineDotNetAccess.BlueMDate2DateTime(bluem_dll(0).GetSimulationEndDate())

            'Simulationszeitraum 
            Do While BlueM_EngineDotNetAccess.BlueMDate2DateTime(bluem_dll(0).GetCurrentTime) <= SimEnde
                Call bluem_dll(0).PerformTimeStep()
            Loop

            'Simulation abschliessen
            Call bluem_dll(0).Finish()

            'Simulation erfolgreich
            simOK = True

        Catch ex As Exception

            'Simulationsfehler aufgetreten
            Log.AddMessage(Log.levels.error, ex.Message)

            'Simulation abschliessen
            Call bluem_dll(0).Finish()

            'Simulation nicht erfolgreich
            simOK = False

        Finally

            'Ressourcen deallokieren
            Call bluem_dll(0).Dispose()

        End Try

        Return simOK

    End Function

    ''' <summary>
    ''' Prüft ob des aktuelle Child mit der ID die oben übergeben wurde fertig ist
    ''' Gibt die Thread ID zurück um zum auswerten in das Arbeitsverzeichnis zu wechseln
    ''' </summary>
    Protected Overrides Function ThreadReady(ByRef Thread_ID As Integer, ByRef SimIsOK As Boolean, ByVal Child_ID As Integer) As Boolean
        ThreadReady = False

        For Each Thr_C As BlueMSimThread In MyBlueMThreads
            If Thr_C.launch_Ready = True And Thr_C.get_Child_ID = Child_ID Then
                ThreadReady = True
                SimIsOK = Thr_C.Sim_Is_OK
                Thread_ID = Thr_C.get_Thread_ID
                MyThreads(Thread_ID).Join()
                MyBlueMThreads(Thread_ID) = New BlueMSimThread(Thread_ID, -1, "Folder", Datensatz, bluem_dll(Thread_ID))
                MyBlueMThreads(Thread_ID).set_is_OK()
            End If
        Next

    End Function

    ''' <summary>
    ''' Simulationsergebnis verarbeiten
    ''' </summary>
    Protected Overrides Sub SIM_Ergebnis_Lesen()

        'Altes Simulationsergebnis löschen
        Me.SimResult.Clear()

        'Benötigte SimReihen zusammenstellen {file: [series]}
        'TODO: das braucht eigentlich nicht nach jeder Simulation nochmal neu getan zu werden
        Dim SimReihen As New Dictionary(Of String, List(Of String)) From {
            {"WEL", New List(Of String)}
        }
        If Me.useKWL Then
            SimReihen.Add("KWL", New List(Of String))
        End If
        For Each objfunc As ObjectiveFunction In Me.mProblem.List_ObjectiveFunctions
            If objfunc.GetObjType = ObjectiveFunction.ObjectiveType.Series Or
                objfunc.GetObjType = ObjectiveFunction.ObjectiveType.ValueFromSeries Then
                If Not SimReihen(objfunc.FileExtension.ToUpper()).Contains(objfunc.SimResultName) Then
                    SimReihen(objfunc.FileExtension.ToUpper()).Add(objfunc.SimResultName)
                End If
            End If
        Next
        For Each constr As Constraintfunction In Me.mProblem.List_Constraintfunctions
            If Not SimReihen(constr.Datei.ToUpper()).Contains(constr.SimGr) Then
                SimReihen(constr.Datei.ToUpper()).Add(constr.SimGr)
            End If
        Next

        'WEL-Datei einlesen
        '------------------
        Dim WELtmp As New Wave.Fileformats.WEL(IO.Path.Combine(Me.WorkDir_Current, Me.Datensatz & ".WEL"))

        'Benötigte Reihen für Import selektieren
        For Each series As String In SimReihen("WEL")
            WELtmp.selectSeries(series)
        Next
        'Datei einlesen
        WELtmp.readFile()
        'Zeitreihen übernehmen
        For Each zre As Wave.TimeSeries In WELtmp.TimeSeries.Values
            Me.SimResult.Series.Add(zre.Title, zre)
        Next

        'ggf. KWL-Datei einlesen
        '-----------------------
        If Me.useKWL Then

            Dim KWLpath As String = IO.Path.Combine(Me.WorkDir_Current, Me.Datensatz & ".KWL")
            Dim KWLtmp As New Wave.Fileformats.WEL(KWLpath)

            'Benötigte Reihen für Import selektieren
            For Each series As String In SimReihen("KWL")
                KWLtmp.selectSeries(series)
            Next
            'Datei einlesen
            KWLtmp.readFile()
            'Zeitreihen übernehmen
            For Each zre As Wave.TimeSeries In KWLtmp.TimeSeries.Values
                Me.SimResult.Series.Add(zre.Title, zre)
            Next

        End If

    End Sub

End Class