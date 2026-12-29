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

''' <summary>
''' Zeigt die ausgewählten Lösungen an
''' </summary>
Partial Public Class SolutionDialog
    Inherits System.Windows.Forms.Form

    'Das Problem
    Private ReadOnly mProblem As Problem

    'Properties
    '**********
    Private ReadOnly Property checkedSolutions() As Integer()
        Get
            Dim solution_IDs As Integer()
            ReDim solution_IDs(-1)
            For Each row As DataGridViewRow In Me.DataGridView1.Rows
                If row.Cells(0).Value = "True" Then
                    ReDim Preserve solution_IDs(solution_IDs.Length)
                    solution_IDs(solution_IDs.Length - 1) = row.HeaderCell.Value
                End If
            Next
            Return solution_IDs
        End Get
    End Property

    'Events
    '******
    Public Event SelectedSolutionsSimulationRequested(ByVal checkedSolutions() As Integer)
    Public Event SelectedSolutionsChanged(ByVal selectedSolutions() As Integer)
    Public Event SelectedSolutionsCleared()
    Public Event SelectedSolutionsIDRequested(id As Integer)

    ''' <summary>
    ''' Konstruktor
    ''' </summary>
    ''' <param name="prob">Das Problem</param>
    Public Sub New(ByRef prob As Problem)

        ' Dieser Aufruf ist für den Windows Form-Designer erforderlich.
        InitializeComponent()

        ' Fügen Sie Initialisierungen nach dem InitializeComponent()-Aufruf hinzu.

        'Problem speichern
        Me.mProblem = prob

        'Spalten einrichten
        '==================

        Dim column As DataGridViewColumn
        Dim cellstyle As DataGridViewCellStyle

        'Allgemein
        '---------
        cellstyle = Me.DataGridView1.DefaultCellStyle.Clone()
        cellstyle.Format = "G5"

        'Ziele
        '--------
        For Each feature As ObjectiveFunction In Me.mProblem.List_ObjectiveFunctions
            column = New DataGridViewTextBoxColumn With {
                .Name = feature.Description,
                .ReadOnly = True
            }
            If feature.isPrimObjective Then
                cellstyle.BackColor = Color.LightGreen
                column.HeaderText = feature.Description & " (*)"
                column.HeaderCell.ToolTipText = "Primary objective function"
            Else
                cellstyle.BackColor = Color.LightBlue
                column.HeaderText = feature.Description
                column.HeaderCell.ToolTipText = "Secondary objective function"
            End If
            column.DefaultCellStyle = cellstyle.Clone()
            Me.DataGridView1.Columns.Add(column)
        Next

        'Constraints
        '-----------
        cellstyle.BackColor = Color.LightCoral

        For Each Constraint As Constraintfunction In Me.mProblem.List_Constraintfunctions
            column = New DataGridViewTextBoxColumn With {
                .Name = Constraint.Bezeichnung,
                .DefaultCellStyle = cellstyle.Clone(),
                .ReadOnly = True,
                .HeaderText = Constraint.Bezeichnung
            }
            column.HeaderCell.ToolTipText = "Constraint"
            Me.DataGridView1.Columns.Add(column)
        Next

        'OptParameter
        '------------
        cellstyle.BackColor = Color.LightGray

        For Each OptPara As OptParameter In Me.mProblem.List_OptParameter
            column = New DataGridViewTextBoxColumn With {
                .Name = OptPara.Bezeichnung,
                .DefaultCellStyle = cellstyle.Clone(),
                .ReadOnly = True,
                .HeaderText = OptPara.Bezeichnung
            }
            column.HeaderCell.ToolTipText = "Optimization parameter"
            Me.DataGridView1.Columns.Add(column)
        Next

        'Handler einrichten
        '==================
        AddHandler Me.SelectedSolutionsSimulationRequested, AddressOf Form1.simulateSelectedSolutions
        AddHandler Me.SelectedSolutionsCleared, AddressOf Form1.clearSelectedSolutions
        AddHandler Me.SelectedSolutionsChanged, AddressOf Form1.updateSelectedSolutions

    End Sub

    ''' <summary>
    ''' Ein Individuum zur Lösungsauswahl hinzufügen
    ''' </summary>
    ''' <param name="ind">das ausgewählte Individuum</param>
    Public Sub addSolution(ByVal ind As Individuum)

        Dim i As Integer
        Dim cellvalues() As Object
        Dim row As DataGridViewRow

        'Daten zusammenstellen
        '---------------------
        ReDim cellvalues(Me.DataGridView1.ColumnCount - 1)

        cellvalues(0) = True

        i = 1

        'Ziele
        For Each featurevalue As Double In ind.Objectives
            cellvalues(i) = featurevalue * Me.mProblem.List_ObjectiveFunctions(i - 1).Direction
            i += 1
        Next

        'Constraints
        For Each constraintvalue As Double In ind.Constraints
            cellvalues(i) = constraintvalue
            i += 1
        Next

        'OptParameter
        For Each optpara As Double In ind.OptParameter_RWerte
            cellvalues(i) = optpara
            i += 1
        Next

        'Zeile erstellen
        row = New DataGridViewRow()
        row.CreateCells(Me.DataGridView1, cellvalues)
        row.HeaderCell.Value = ind.ID.ToString()

        'Zeile hinzufügen
        Me.DataGridView1.Rows.Add(row)

        'Spalten anpassen
        Call Me.DataGridView1.AutoResizeColumns()

    End Sub

    ''' <summary>
    ''' Automatisches speichern von Zellenänderungen
    ''' </summary>
    Private Sub dataGridView1_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles DataGridView1.CurrentCellDirtyStateChanged

        If DataGridView1.IsCurrentCellDirty Then
            DataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If

    End Sub

    ''' <summary>
    ''' Handles the unselect button click event
    ''' Removes all rows that are not checked and raises the SelectedSolutionsChanged event
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ToolStripButton_unselect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton_unselect.Click

        'Remove rows that are not checked
        For i As Integer = Me.DataGridView1.Rows.Count - 1 To 0 Step -1
            If Convert.ToBoolean(Me.DataGridView1.Rows(i).Cells(0).Value) = False Then
                Me.DataGridView1.Rows.RemoveAt(i)
            End If
        Next
        'Raise event to notify that the selected solutions have changed
        RaiseEvent SelectedSolutionsChanged(Me.checkedSolutions)

    End Sub

    ''' <summary>
    ''' Lösungsauswahl zurücksetzen
    ''' </summary>
    Private Sub ToolStripButton_Clear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton_Clear.Click

        'Alle Zeilen löschen
        Call Me.DataGridView1.Rows.Clear()

        'Lösungsdialog verstecken
        Call Me.Hide()

        'Event auslösen
        RaiseEvent SelectedSolutionsCleared()

    End Sub

    ''' <summary>
    ''' Ausgewählte Lösungen simulieren
    ''' </summary>
    Private Sub ToolStripButton_Simulate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton_Wave.Click

        'Cursor
        Cursor = Cursors.WaitCursor

        'Event auslösen
        RaiseEvent SelectedSolutionsSimulationRequested(Me.checkedSolutions)

        'Cursor
        Cursor = Cursors.Default

    End Sub

    ''' <summary>
    ''' Handles key presses in the ID textbox
    ''' If Enter is pressed, mocks a SelectById button click
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ToolStripTextBox_ID_KeyDown(sender As Object, e As KeyEventArgs) Handles ToolStripTextBox_ID.KeyDown
        If e.KeyCode = Keys.Enter Then
            Call Me.ToolStripButton_SelectById_Click(sender, e)
        End If
    End Sub

    ''' <summary>
    ''' Handles SelectById button clicked
    ''' Attempts to convert the ID textbox content to an integer 
    ''' and if successful raises the SelectedSolutionsIDRequested event
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ToolStripButton_SelectById_Click(sender As Object, e As EventArgs) Handles ToolStripButton_SelectByID.Click
        Dim id As Integer
        Dim isNumeric As Boolean = Integer.TryParse(Me.ToolStripTextBox_ID.Text, id)
        If Not isNumeric Then
            MsgBox("Entered ID is not a valid number!", MsgBoxStyle.Critical)
            Me.ToolStripTextBox_ID.SelectAll()
            Me.ToolStripTextBox_ID.Focus()
            Exit Sub
        End If
        RaiseEvent SelectedSolutionsIDRequested(id)
    End Sub

    ''' <summary>
    ''' Form schließen
    ''' </summary>
    Private Sub SolutionDialog_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing

        'verhindern, dass das Formular komplett gelöscht wird
        e.Cancel = True

        'Formular verstecken
        Call Me.Hide()

    End Sub

End Class
