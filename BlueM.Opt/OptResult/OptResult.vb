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
Imports System.Data.OleDb
Imports BlueM.Opt.Common

''' <summary>
''' Speichert und verwaltet die Ergebnisse eines Optimierungslaufs,
''' schreibt die Ergebnisse in eine Datenbank
''' </summary>
Public Class OptResult

    'Allgemeine Einstellungen
    Private ReadOnly datasetName As String

    'Das Problem
    Private ReadOnly mProblem As Problem

    'Ergebnisdatenbank
    Public storeInDB As Boolean = True              'Gibt an, ob die Ergebnisdatenbank geschrieben werden soll
    Private dbPath As String                        'Pfad zur Ergebnisdatenbank
    Private dbConn As OleDb.OleDbConnection

    'List of solutions
    Public Solutions As List(Of Individuum)

    'Structure für Sekundäre Population
    Public Structure SecondaryPopulation
        Public iGen As Integer                      'generation index
        Public SolutionIDs As List(Of Integer)      'list of solution IDs
    End Structure

    'List of secondary populations
    Public SecondaryPopulations As List(Of SecondaryPopulation)

    'List of selected solutions
    Private selectedSolutionIDs As List(Of Integer)

    ''' <summary>
    ''' Zeigt an, ob auch die Optparameter-Werte im OptResult enthalten sind
    ''' </summary>
    Public holdsOptparameters As Boolean

    ''' <summary>
    ''' Constructor
    ''' </summary>
    ''' <param name="dataset"></param>
    ''' <param name="prob"></param>
    ''' <param name="createNewMdb"></param>
    ''' <param name="starttime">optional start time to use for the database filename</param>
    Public Sub New(ByVal dataset As String, ByRef prob As Problem, Optional ByVal createNewMdb As Boolean = True, Optional starttime As DateTime = Nothing)

        'Standardmäßig mit Optparametern
        Me.holdsOptparameters = True

        'Datensatz speichern
        Me.datasetName = dataset

        'Problem speichern
        Me.mProblem = prob

        Me.Solutions = New List(Of Individuum)
        Me.selectedSolutionIDs = New List(Of Integer)
        Me.SecondaryPopulations = New List(Of SecondaryPopulation)

        If createNewMdb Then
            If IsNothing(starttime) Then
                starttime = DateTime.Now
            End If
            'DB initialiseren
            Call Me.db_init(prob.WorkDir, prob.Datensatz, starttime)
        End If

    End Sub

    ''' <summary>
    ''' Eine Lösung auswählen
    ''' </summary>
    Public Function selectSolution(ByVal id As Integer) As Boolean

        'Überprüfen, ob Lösung bereits ausgewählt ist      
        For Each _id As Integer In Me.selectedSolutionIDs
            If _id = id Then
                Return False
            End If
        Next

        'Lösung zu Auswahl hinzufügen
        Me.selectedSolutionIDs.Add(id)

        Return True

    End Function

    ''' <summary>
    ''' Ausgewählte Lösungen holen
    ''' </summary>
    Public ReadOnly Property getSelectedSolutions() As List(Of Individuum)
        Get
            Dim solutions As List(Of Individuum)

            solutions = getSolutions(Me.selectedSolutionIDs)

            Return solutions
        End Get
    End Property

    ''' <summary>
    ''' Lösungsauswahl zurücksetzen
    ''' </summary>
    Public Sub clearSelectedSolutions()

        Me.selectedSolutionIDs.Clear()

    End Sub

    ''' <summary>
    ''' Eine Lösung zum Optimierungsergebnis hinzufügen
    ''' </summary>
    Public Sub addSolution(ByVal ind As Individuum)

        'Lösung zu OptResult hinzufügen
        Me.Solutions.Add(ind.Clone())

        'In DB speichern:
        Call Me.db_insert(ind)

    End Sub

    ''' <summary>
    ''' Eine Lösung identifizieren
    ''' </summary>
    Public Function getSolution(ByVal id As Integer) As Individuum

        For Each ind As Individuum In Me.Solutions
            If ind.ID = id Then
                Return ind
            End If
        Next

        Throw New Exception($"Unable to identify the solution with the id {id}!")

    End Function

    ''' <summary>
    ''' Sekundäre Population hinzufügen
    ''' </summary>
    Public Sub setSecPop(ByVal pop() As Individuum, ByVal _igen As Integer)

        'transform to SecondaryPopulation structure
        Dim secPop As New SecondaryPopulation With {
            .iGen = _igen,
            .SolutionIDs = New List(Of Integer)
        }
        For Each ind As Individuum In pop
            secPop.SolutionIDs.Add(ind.ID)
        Next

        'store in DB
        Call Me.db_setSecPop(secPop.SolutionIDs, _igen)

        'add to OptResult
        Call Me.addSecPop(secPop)

    End Sub

    ''' <summary>
    ''' Sekundäre Population zu OptResult hinzufügen
    ''' </summary>
    Private Sub addSecPop(ByVal secpop As SecondaryPopulation)

        Me.SecondaryPopulations.Add(secpop)

    End Sub

    ''' <summary>
    ''' Sekundäre Population holen
    ''' </summary>
    Public Function getSecPop(Optional ByVal _igen As Integer = -1) As List(Of Individuum)

        Dim secpopsolutions As New List(Of Individuum)

        'Wenn keine Generation angegeben, dann letzte secPop ausgeben
        If _igen = -1 Then
            For Each secpop As SecondaryPopulation In Me.SecondaryPopulations
                If secpop.iGen > _igen Then _igen = secpop.iGen
            Next
        End If

        'Alle Sekundären Populationen durchlaufen
        For Each secpop As SecondaryPopulation In Me.SecondaryPopulations
            If secpop.iGen = _igen Then
                'secPop gefunden, Lösungen holen
                secpopsolutions = getSolutions(secpop.SolutionIDs)
            End If
        Next

        Return secpopsolutions

    End Function

    ''' <summary>
    ''' Gibt die Penalty-Werte einer Sekundären Population zurück
    ''' </summary>
    Public Function getSecPopValues(Optional ByVal igen As Integer = -1) As Double(,)

        Dim inds As List(Of Individuum)
        Dim values(,) As Double
        Dim i, j As Integer

        'Wenn keine Generation angegeben, dann letzte secPop ausgeben
        If igen = -1 Then
            igen = Me.db_getLastGenNo()
        End If

        'Wenn es keine Sekundäre Population in der DB gibt, abbrechen
        If igen = -1 Then
            ReDim values(-1, -1)
            Return values
        End If

        inds = Me.getSecPop(igen)

        ReDim values(inds.Count - 1, Me.mProblem.NumPrimObjective - 1)

        For i = 0 To inds.Count - 1
            For j = 0 To Me.mProblem.NumPrimObjective - 1
                values(i, j) = inds(i).PrimObjectives(j)
            Next
        Next

        Return values

    End Function

    ''' <summary>
    ''' Lösungen anhand von IDs holen
    ''' </summary>
    Private Function getSolutions(ids As List(Of Integer)) As List(Of Individuum)

        Dim solutions As New List(Of Individuum)

        For Each id As Integer In ids
            solutions.Add(getSolution(id))
        Next

        Return solutions

    End Function

    'Methoden für die Ergebnisdatenbank
    '##################################

    ''' <summary>
    ''' Initialize the result database by copying the template and then initiating db_prepare()
    ''' </summary>
    ''' <param name="workdir">Directory to save the database in</param>
    ''' <param name="datasetname">Dataset name to use for the filename</param>
    ''' <param name="starttime">Start time to use for the filename</param>
    Private Sub db_init(workdir As String, datasetname As String, starttime As DateTime)

        'Ergebnisdatenbank anlegen
        '-------------------------

        'Datenbankpfad
        Dim filename As String = $"{datasetname}.BlueM.Opt.{starttime:yyyyMMddHHmm}.mdb"
        Me.dbPath = IO.Path.Combine(workdir, filename)

        'Pfad zur Vorlage
        Dim db_source_path As String = IO.Path.Combine(Application.StartupPath(), "EVO.mdb")

        'Datei kopieren
        My.Computer.FileSystem.CopyFile(db_source_path, Me.dbPath, True)

        'Tabellen anpassen
        '-----------------

        'Allgemeine Anpassungen
        Call Me.db_prepare()

        'Methodenspezifische Anpassungen
        Select Case Me.mProblem.Method
            Case Constants.METH_PES, Constants.METH_METAEVO, Constants.METH_SENSIPLOT, Constants.METH_HOOKEJEEVES, Constants.METH_DDS
                Call Me.db_prepare_PES()
            Case Else
                Throw New NotImplementedException($"Method '{Me.mProblem.Method}' not implemented in OptResult.db_init()!")
        End Select

        Log.AddMessage(Log.levels.info, $"Initialized result database {filename}")

    End Sub

    ''' <summary>
    ''' Ergebnisdatenbank vorbereiten
    ''' </summary>
    Private Sub db_prepare()

        'Tabellen anpassen
        '=================
        Dim fieldnames As List(Of String)

        Call db_connect()
        Dim command As New OleDbCommand("", dbConn)

        'Tabelle 'QWerte'
        '----------------
        'Spalten festlegen:
        fieldnames = New List(Of String)
        For Each objfun As ObjectiveFunction In Me.mProblem.List_ObjectiveFunctions
            fieldnames.Add($"[{objfun.Description}] DOUBLE")
        Next
        'Tabelle anpassen
        command.CommandText = "ALTER TABLE QWerte ADD COLUMN " & String.Join(", ", fieldnames) & ";"
        command.ExecuteNonQuery()

        'Tabelle 'Constraints'
        '----------------
        If Me.mProblem.NumConstraints > 0 Then
            'Spalten festlegen:
            fieldnames = New List(Of String)
            For Each constraint As Constraintfunction In Me.mProblem.List_Constraintfunctions
                fieldnames.Add($"[{constraint.Bezeichnung}] DOUBLE")
            Next
            'Tabelle anpassen
            command.CommandText = "ALTER TABLE [Constraints] ADD COLUMN " & String.Join(", ", fieldnames) & ";"
            command.ExecuteNonQuery()
        End If

        Call db_disconnect()

    End Sub

    ''' <summary>
    ''' Ergebnisdatenbank für PES vorbereiten
    ''' </summary>
    Private Sub db_prepare_PES()

        Call db_connect()
        Dim command As New OleDbCommand("", dbConn)

        'Tabelle 'OptParameter'
        '----------------------
        'Spalten festlegen:
        Dim fieldnames As New List(Of String)
        For Each optpara As OptParameter In Me.mProblem.List_OptParameter
            fieldnames.Add($"[{optpara.Bezeichnung}] DOUBLE")
        Next
        'Tabelle anpassen
        command.CommandText = "ALTER TABLE OptParameter ADD COLUMN " & String.Join(", ", fieldnames) & ";"
        command.ExecuteNonQuery()

        Call db_disconnect()

    End Sub

    ''' <summary>
    ''' Mit Ergebnisdatenbank verbinden
    ''' </summary>
    Private Sub db_connect()
        Call db_connect(Me.dbPath)
    End Sub

    ''' <summary>
    ''' Mit einer benutzerdefinierten Ergebnisdatenbank verbinden
    ''' </summary>
    Private Sub db_connect(ByVal file As String)
        Try
            'Try using Microsoft.Jet.OLEDB.4.0
            Dim ConnectionString As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & file
            dbConn = New OleDb.OleDbConnection(ConnectionString)
            dbConn.Open()
        Catch ex As Exception
            'fallback to Microsoft.ACE.OLEDB.12.0
            Dim ConnectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & file
            dbConn = New OleDb.OleDbConnection(ConnectionString)
            dbConn.Open()
        End Try
    End Sub

    ''' <summary>
    ''' Verbindung zu Ergebnisdatenbank schließen
    ''' </summary>
    Private Sub db_disconnect()
        dbConn.Close()
    End Sub

    ''' <summary>
    ''' Eine PES-Lösung in die ErgebnisDB schreiben
    ''' </summary>
    Private Overloads Function db_insert(ByVal ind As Individuum) As Boolean

        Call db_connect()

        Dim i As Integer
        Dim fieldnames As List(Of String)
        Dim fieldvalues As List(Of String)

        Dim command As New OleDbCommand("", dbConn)

        'Sim schreiben
        '-------------
        command.CommandText = $"INSERT INTO Sim (ID, Name) VALUES ({ind.ID}, '{Me.datasetName}');"
        command.ExecuteNonQuery()

        'QWerte schreiben 
        '----------------
        fieldnames = New List(Of String)
        fieldvalues = New List(Of String)
        For i = 0 To Me.mProblem.NumObjectives - 1
            fieldnames.Add($"[{Me.mProblem.List_ObjectiveFunctions(i).Description}]")
            fieldvalues.Add(ind.Objectives(i).ToString(Provider.FortranProvider))
        Next
        command.CommandText = "INSERT INTO QWerte (Sim_ID, " & String.Join(", ", fieldnames) & $") VALUES ({ind.ID}, " & String.Join(", ", fieldvalues) & ");"
        command.ExecuteNonQuery()

        'Constraints schreiben 
        '---------------------
        If Me.mProblem.NumConstraints > 0 Then
            fieldnames = New List(Of String)
            fieldvalues = New List(Of String)
            For i = 0 To Me.mProblem.NumConstraints - 1
                fieldnames.Add($"[{Me.mProblem.List_Constraintfunctions(i).Bezeichnung}]")
                fieldvalues.Add(ind.Constraints(i).ToString(Provider.FortranProvider))
            Next
            command.CommandText = "INSERT INTO [Constraints] (Sim_ID, " & String.Join(", ", fieldnames) & $") VALUES ({ind.ID}, " & String.Join(", ", fieldvalues) & ");"
            command.ExecuteNonQuery()
        End If

        'OptParameter schreiben
        '----------------------
        fieldnames = New List(Of String)
        fieldvalues = New List(Of String)
        For i = 0 To Me.mProblem.List_OptParameter.GetUpperBound(0)
            fieldnames.Add($"[{Me.mProblem.List_OptParameter(i).Bezeichnung}]")
            fieldvalues.Add(ind.OptParameter(i).RWert.ToString(Provider.FortranProvider))
        Next
        command.CommandText = "INSERT INTO OptParameter (Sim_ID, " & String.Join(", ", fieldnames) & $") VALUES ({ind.ID}, " & String.Join(", ", fieldvalues) & ");"
        command.ExecuteNonQuery()

        Call db_disconnect()

    End Function

    ''' <summary>
    ''' Sekundäre Population in DB speichern
    ''' </summary>
    Private Sub db_setSecPop(ids As List(Of Integer), igen As Integer)

        Call db_connect()

        Dim command As New OleDbCommand("", dbConn)

        For Each id As Integer In ids
            command.CommandText = $"INSERT INTO SekPop (Generation, Sim_ID) VALUES ({igen}, {id});"
            command.ExecuteNonQuery()
        Next

        Call db_disconnect()

    End Sub

    ''' <summary>
    ''' Read secondary population from DB
    ''' </summary>
    Private Function db_getSecPop(ByVal iGen As Integer) As SecondaryPopulation

        Dim i As Integer
        Dim q As String
        Dim adapter As OleDbDataAdapter
        Dim ds As DataSet
        Dim numrows As Integer
        Dim secpop As SecondaryPopulation

        Call db_connect()

        q = "SELECT Sim_ID FROM SekPop WHERE Generation = " & iGen

        adapter = New OleDbDataAdapter(q, dbConn)

        ds = New DataSet("EVO")
        numrows = adapter.Fill(ds, "SekPop")

        Call db_disconnect()

        If numrows > 0 Then

            secpop.iGen = iGen
            secpop.SolutionIDs = New List(Of Integer)
            For i = 0 To numrows - 1
                secpop.SolutionIDs.Add(ds.Tables("SekPop").Rows(i).Item("Sim_ID"))
            Next

        Else
            Throw New Exception($"Secondary population of generation {iGen} not found in database!")
        End If

        Return secpop

    End Function

    ''' <summary>
    ''' Letzte Generation bestimmen
    ''' </summary>
    Private Function db_getLastGenNo() As Integer

        Dim command As OleDbCommand
        Dim igen As Integer

        'Connect
        Call db_connect()

        Try
            command = New OleDbCommand("", dbConn) With {
                .CommandText = "SELECT MAX(Generation) FROM SekPop"
            }
            igen = command.ExecuteScalar()
        Catch ex As Exception
            'Keine SekPop vorhanden
            igen = -1
        End Try

        'Disconnect
        Call db_disconnect()

        Return igen

    End Function

    ''' <summary>
    ''' Optimierungsergebnis aus einer DB einlesen
    ''' </summary>
    ''' <param name="sourceFile">Pfad zur mdb-Datei</param>
    ''' <param name="loadOptParameters">Ob auch die OptParameter-Werte eingelesen werden sollen</param>
    ''' <remarks>
    ''' Das Optimierungsproblem (d.h. ObjectiveFunctions, OptParameter, Constraints), 
    ''' ebenso wie die Methode, müssen mit der DB übereinstimmen!
    ''' </remarks>
    Public Sub db_load(ByVal sourceFile As String, Optional ByVal loadOptParameters As Boolean = True)

        'Optparameter gewünscht?
        Me.holdsOptparameters = loadOptParameters

        Try

            'Neuen Dateipfad speichern
            Me.dbPath = sourceFile

            Select Case Me.mProblem.Method
                Case Constants.METH_PES, Constants.METH_HOOKEJEEVES, Constants.METH_METAEVO
                    'Individuen laden
                    Call Me.db_getIndividuen_PES()
                    'Sekundärpopulationen laden
                    Call Me.db_loadSecPops()
                Case Constants.METH_SENSIPLOT
                    'Nur Individuen laden
                    Call Me.db_getIndividuen_PES()
                Case Else
                    Throw New NotImplementedException($"Method '{Me.mProblem.Method}' not implemented in OptResult.db_load()!")
            End Select

        Catch ex As Exception
            Throw New Exception("Failed to load optimization result!" & Constants.eol & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Alle Lösungen aus der DB als PES-Individuen einlesen
    ''' </summary>
    Private Sub db_getIndividuen_PES()

        Dim i, j As Integer
        Dim numSolutions As Integer
        Dim q As String = ""
        Dim adapter As OleDbDataAdapter
        Dim ds As DataSet

        'Connect
        Call db_connect()

        'Alle Lösungen aus DB lesen
        '--------------------------
        If Me.holdsOptparameters Then
            'mit OptParameter
            q = "SELECT Sim.ID, OptParameter.*, QWerte.*, Constraints.* FROM ((Sim LEFT JOIN [Constraints] ON Sim.ID=Constraints.Sim_ID) INNER JOIN OptParameter ON Sim.ID=OptParameter.Sim_ID) INNER JOIN QWerte ON Sim.ID=QWerte.Sim_ID ORDER BY Sim.ID"
        Else
            'ohne OptParameter
            q = "SELECT Sim.ID, QWerte.*, Constraints.* FROM (Sim LEFT JOIN [Constraints] ON Sim.ID=Constraints.Sim_ID) INNER JOIN QWerte ON Sim.ID=QWerte.Sim_ID ORDER BY Sim.ID"
        End If

        adapter = New OleDbDataAdapter(q, dbConn)

        ds = New DataSet("EVO")
        numSolutions = adapter.Fill(ds, "Result")

        'Disconnect
        Call db_disconnect()

        'Alle Lösungen als Individuen übernehmen
        '---------------------------------------
        Me.Solutions.Clear()

        For i = 0 To numSolutions - 1

            Dim ind As New Individuum_PES("Solution", i) With {
                .ID = ds.Tables(0).Rows(i).Item("Sim.id")
            }

            If Me.holdsOptparameters Then
                'OptParameter
                '------------
                For j = 0 To Me.mProblem.NumOptParams - 1
                    ind.OptParameter(j).RWert = ds.Tables(0).Rows(i).Item(Me.mProblem.List_OptParameter(j).Bezeichnung)
                Next
            End If

            'Constraints
            '-----------
            For j = 0 To Me.mProblem.NumConstraints - 1
                ind.Constraints(j) = ds.Tables(0).Rows(i).Item(Me.mProblem.List_Constraintfunctions(j).Bezeichnung)
            Next

            'Features
            '--------
            For j = 0 To Me.mProblem.NumObjectives - 1
                ind.Objectives(j) = ds.Tables(0).Rows(i).Item(Me.mProblem.List_ObjectiveFunctions(j).Description)
            Next

            'store solution
            Me.Solutions.Add(ind)

        Next

    End Sub

    ''' <summary>
    ''' Sekundärpopulationen aus DB laden
    ''' </summary>
    Private Sub db_loadSecPops()

        Dim i, igen As Integer
        Dim secPop As SecondaryPopulation

        Me.SecondaryPopulations.Clear()

        'Letzte secPop-Generation bestimmen
        igen = db_getLastGenNo()

        'Alle SekPops durchlaufen und einlesen
        For i = 0 To igen
            secPop = db_getSecPop(i)
            Call Me.addSecPop(secPop)
        Next

    End Sub

End Class
