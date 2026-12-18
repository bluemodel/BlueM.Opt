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

Imports System.Runtime.CompilerServices

''' <summary>
''' Modul mit Konstanten
''' </summary>
Public Module Constants

    'URL zur Hilfe
    Public Const HelpURL As String = "https://wiki.bluemodel.org/index.php/BlueM.Opt"

    'Verschiedenes
    Public Const eol As String = Chr(13) & Chr(10)             'Zeilenumbruch

    'ApplicationTypes
    Public Enum ApplicationTypes As Integer
        Sim = 1
        Testproblems = 2
    End Enum

    'Anwendungen
    Public Const ANW_BLUEM As String = "BlueM.Sim"
    Public Const ANW_TALSIM As String = "TALSIM"
    Public Const ANW_TALSIM5 As String = "TALSIM5"
    Public Const ANW_TESTPROBLEMS As String = "Testproblems"
    Public Const ANW_TSP As String = "Traveling Salesman"

    'Optimierungsmethoden
    Public Const METH_PES As String = "PES"
    Public Const METH_SENSIPLOT As String = "SensiPlot"
    Public Const METH_HOOKEJEEVES As String = "Hooke & Jeeves"
    Public Const METH_METAEVO As String = "MetaEvo"
    Public Const METH_DDS As String = "DDS"
    Public Const METH_TSP As String = "TSP"

    ''' <summary>
    ''' Lösungs- / Entscheidungsraum
    ''' </summary>
    Public Enum SPACE As Integer
        DecisionSpace = 0
        SolutionSpace = 1
    End Enum

    ''' <summary>
    ''' Option für Startvorgabe für Optimierung
    ''' </summary>
    Public Enum EVO_STARTPARAMETERS As Integer
        Random = 1
        Original = 2
    End Enum

    ''' <summary>
    ''' Modus der Optimierung
    ''' </summary>
    Public Enum EVO_MODE As Integer
        Single_Objective = 0
        Multi_Objective = 1
    End Enum

    ''' <summary>
    ''' Evo-Strategie-Typ
    ''' </summary>
    Public Enum EVO_STRATEGY As Integer
        Plus_Strategy = 1                                'Eltern + Nachfolger
        Comma_Strategy = 2                               'nur Nachfolger
    End Enum

    ''' <summary>
    ''' Option zur Erzeugung der Eltern
    ''' </summary>
    Public Enum PES_REPRODOP As Integer
        Selection = 1                           'zufällige Selektion as Bestwertspeicher
        XX_Discrete = 2                         'Rekombination nach x/x-Schema, diskretes vertauschen der Gene
        XX_Average = 3                          'Rekombination nach x/x-Schema, mittelwertbildung der Gene über y-Eltern
        XY_Discrete = 4                         'Rekombination nach x/y-Schema, diskretes vertauschen der Gene
        XY_Average = 5                          'Rekombination nach x/y-Schema, mittelwertbildung der Gene über y-Eltern
        Neighbourhood = 6                       'Neighbourhood-Rekombination
        XX_Average_Discrete = 7                 'Rekombination nach x/x-Schema, diskretes vertauschen der Gene, miteln der Strategieparameter 
        XY_Average_Discrete = 8                 'Rekombination nach x/y-Schema, diskretes vertauschen der Gene, miteln der Strategieparameter
    End Enum

    ''' <summary>
    ''' Option für die Mutation
    ''' </summary>
    Public Enum PES_MUTATIONSOP As Integer
        Rechenberg = 1
        Schwefel = 2
    End Enum

    ''' <summary>
    ''' Option zur Erzeugung der Pop-Eltern
    ''' </summary>
    Public Enum EVO_POP_ELTERN As Integer
        Recombination = 1                       'Rekombination aus den PopEltern
        Average = 2                             'Mittelwertbildung aus den PopEltern
        Selection = 3                           'zufällige Selektion aus Bestwertspeicher
    End Enum

    ''' <summary>
    ''' Option zur Ermittlung der Populationsqualität
    ''' </summary>
    Public Enum EVO_POP_PENALTY As Integer
        Average = 1                             'SingleObjective
        Worst = 2                               'SingleObjective - not supported: was never implemented, is replaced by Average (only kept for loading old settings files)
        Crowding = 3                            'MultiObjective - not supported: populations are not possible for multi-objective problems (#139), only kept for loading old settings files
        Span = 4                                'MultiObjective - not supported: populations are not possible for multi-objective problems (#139), only kept for loading old settings files
    End Enum

    ''' <summary>
    ''' Beziehung
    ''' </summary>
    Public Enum Relationship As Integer
        none = 0
        smaller_than = 1
        smaller_equal = 2
        larger_than = 3
        larger_equal = 4
    End Enum

    ''' <summary>
    ''' Converts a relationship symbol as used in the OPT file (<![CDATA[<, <=, >, >=]]>) to a relationship
    ''' </summary>
    ''' <remarks>Counterpart of ToSymbol()</remarks>
    Public Function RelationshipFromSymbol(ByVal symbol As String) As Relationship
        Select Case symbol
            Case "<"
                Return Relationship.smaller_than
            Case "<="
                Return Relationship.smaller_equal
            Case ">"
                Return Relationship.larger_than
            Case ">="
                Return Relationship.larger_equal
            Case Else
                Throw New Exception($"Relationship '{symbol}' not recognized!")
        End Select
    End Function

    ''' <summary>
    ''' Returns the symbol of a relationship as used in the OPT file (<![CDATA[<, <=, >, >=]]>)
    ''' </summary>
    ''' <remarks>Counterpart of RelationshipFromSymbol()</remarks>
    <Extension()>
    Public Function ToSymbol(ByVal rel As Relationship) As String
        Select Case rel
            Case Relationship.smaller_than
                Return "<"
            Case Relationship.smaller_equal
                Return "<="
            Case Relationship.larger_than
                Return ">"
            Case Relationship.larger_equal
                Return ">="
            Case Else
                Return ""
        End Select
    End Function

    ''' <summary>
    ''' Richtung einer Zielfunktion
    ''' </summary>
    Public Enum EVO_DIRECTION As Integer
        Minimization = 1
        Maximization = -1
    End Enum

    ''' <summary>
    ''' TSP Enums
    ''' </summary>
    Enum EnReprodOperator
        Order_Crossover_OX = 1
        Partially_Mapped_Crossover_PMX = 2
    End Enum

    Enum EnMutOperator
        Inversion_SIM = 1
        Translocation_3_Opt = 2
        Translocation_n_Opt = 3
        Exchange_Mutation_EM = 4
    End Enum

    Enum EnProblem
        circle = 0
        random = 1
    End Enum

End Module
