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

''' <summary>
''' Benchmarks of the PES algorithm. Used to compare the behaviour of PES before and after changes
''' by comparing the CSV files of two runs.
''' </summary>
Module Program

    Private Sub PrintUsage()
        Console.WriteLine("Usage: BlueM.Opt.Benchmarks [options]")
        Console.WriteLine()
        Console.WriteLine("Options:")
        Console.WriteLine("  -b, --benchmark <so|mo|all>  benchmark to run: single-objective, multi-objective or both (default: all)")
        Console.WriteLine($"  -s, --seeds <n>              number of seeds per problem and mutation (default: {SingleObjectiveBenchmark.DefaultSeeds} so, {MultiObjectiveBenchmark.DefaultSeeds} mo)")
        Console.WriteLine($"  -g, --generations <n>        number of generations per run (default: {SingleObjectiveBenchmark.DefaultGenerations} so, {MultiObjectiveBenchmark.DefaultGenerations} mo)")
        Console.WriteLine("  -o, --output <folder>        folder for the CSV files (default: current directory)")
        Console.WriteLine("  -h, --help                   show this help")
    End Sub

    Function Main(args As String()) As Integer

        Dim benchmark As String = "all"
        Dim seeds As Integer? = Nothing
        Dim generations As Integer? = Nothing
        Dim outputFolder As String = Environment.CurrentDirectory

        Try
            Dim i As Integer = 0
            While i < args.Length
                Dim arg = args(i).ToLowerInvariant()
                If arg = "-h" OrElse arg = "--help" Then
                    PrintUsage()
                    Return 0
                End If
                If i + 1 >= args.Length Then Throw New ArgumentException($"Missing value for option {args(i)}")
                Dim value = args(i + 1)
                Select Case arg
                    Case "-b", "--benchmark"
                        benchmark = value.ToLowerInvariant()
                        If Not {"so", "mo", "all"}.Contains(benchmark) Then Throw New ArgumentException($"Unknown benchmark '{value}', expected so, mo or all")
                    Case "-s", "--seeds"
                        seeds = ParsePositiveInteger(arg, value)
                    Case "-g", "--generations"
                        generations = ParsePositiveInteger(arg, value)
                    Case "-o", "--output"
                        outputFolder = value
                    Case Else
                        Throw New ArgumentException($"Unknown option {args(i)}")
                End Select
                i += 2
            End While
        Catch ex As ArgumentException
            Console.Error.WriteLine(ex.Message)
            Console.Error.WriteLine()
            PrintUsage()
            Return 1
        End Try

        IO.Directory.CreateDirectory(outputFolder)

        If benchmark = "so" OrElse benchmark = "all" Then
            SingleObjectiveBenchmark.Run(If(seeds, SingleObjectiveBenchmark.DefaultSeeds),
                                         If(generations, SingleObjectiveBenchmark.DefaultGenerations),
                                         outputFolder)
            Console.WriteLine()
        End If
        If benchmark = "mo" OrElse benchmark = "all" Then
            MultiObjectiveBenchmark.Run(If(seeds, MultiObjectiveBenchmark.DefaultSeeds),
                                        If(generations, MultiObjectiveBenchmark.DefaultGenerations),
                                        outputFolder)
        End If

        Return 0

    End Function

    Private Function ParsePositiveInteger(arg As String, value As String) As Integer
        Dim result As Integer
        If Not Integer.TryParse(value, result) OrElse result < 1 Then Throw New ArgumentException($"Invalid value '{value}' for option {arg}, expected a positive integer")
        Return result
    End Function

    ''' <summary>
    ''' Median of a list of values
    ''' </summary>
    Friend Function Median(values As List(Of Double)) As Double
        Dim sorted = values.OrderBy(Function(v) v).ToList()
        Dim n = sorted.Count
        If n Mod 2 = 1 Then Return sorted(n \ 2)
        Return (sorted(n \ 2 - 1) + sorted(n \ 2)) / 2
    End Function

End Module
