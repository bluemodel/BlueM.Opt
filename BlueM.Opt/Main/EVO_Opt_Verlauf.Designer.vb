Option Strict Off
Option Explicit On
Partial Public Class EVO_Opt_Verlauf
    Inherits System.Windows.Forms.UserControl

#Region "Vom Windows Form-Designer generierter Code "

    Public Sub New()
        MyBase.New()
        'Dieser Aufruf ist für den Windows Form-Designer erforderlich.
        InitializeComponent()
    End Sub

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
    Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer
    'Hinweis: Die folgende Prozedur wird vom Windows Form-Designer benötigt.
    'Das Verändern mit dem Windows Form-Designer ist nicht möglich.
    'Das Verändern mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Anzeige_Verlauf = New GroupBox()
        ProgressBarRunde = New ProgressBar()
        ProgressBarPop = New ProgressBar()
        ProgressBarGen = New ProgressBar()
        ProgressBarNach = New ProgressBar()
        lblNachfolger = New Label()
        lblGeneration = New Label()
        lblPopulation = New Label()
        lblRunde = New Label()
        lblvon_4 = New Label()
        lblvon_3 = New Label()
        lblvon_2 = New Label()
        lblvon_1 = New Label()
        LabelaktNachf = New Label()
        LabelaktGen = New Label()
        LabelaktPop = New Label()
        LabelaktRunde = New Label()
        LabelAnzNachf = New Label()
        LabelAnzGen = New Label()
        LabelAnzPop = New Label()
        LabelAnzRunden = New Label()
        Anzeige_Verlauf.SuspendLayout()
        SuspendLayout()
        ' 
        ' Anzeige_Verlauf
        ' 
        Anzeige_Verlauf.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Anzeige_Verlauf.BackColor = SystemColors.Control
        Anzeige_Verlauf.Controls.Add(ProgressBarRunde)
        Anzeige_Verlauf.Controls.Add(ProgressBarPop)
        Anzeige_Verlauf.Controls.Add(ProgressBarGen)
        Anzeige_Verlauf.Controls.Add(ProgressBarNach)
        Anzeige_Verlauf.Controls.Add(lblNachfolger)
        Anzeige_Verlauf.Controls.Add(lblGeneration)
        Anzeige_Verlauf.Controls.Add(lblPopulation)
        Anzeige_Verlauf.Controls.Add(lblRunde)
        Anzeige_Verlauf.Controls.Add(lblvon_4)
        Anzeige_Verlauf.Controls.Add(lblvon_3)
        Anzeige_Verlauf.Controls.Add(lblvon_2)
        Anzeige_Verlauf.Controls.Add(lblvon_1)
        Anzeige_Verlauf.Controls.Add(LabelaktNachf)
        Anzeige_Verlauf.Controls.Add(LabelaktGen)
        Anzeige_Verlauf.Controls.Add(LabelaktPop)
        Anzeige_Verlauf.Controls.Add(LabelaktRunde)
        Anzeige_Verlauf.Controls.Add(LabelAnzNachf)
        Anzeige_Verlauf.Controls.Add(LabelAnzGen)
        Anzeige_Verlauf.Controls.Add(LabelAnzPop)
        Anzeige_Verlauf.Controls.Add(LabelAnzRunden)
        Anzeige_Verlauf.Location = New Point(0, -4)
        Anzeige_Verlauf.Name = "Anzeige_Verlauf"
        Anzeige_Verlauf.Size = New Size(464, 76)
        Anzeige_Verlauf.TabIndex = 0
        Anzeige_Verlauf.TabStop = False
        Anzeige_Verlauf.Text = "Optimization progress"
        ' 
        ' ProgressBarRunde
        ' 
        ProgressBarRunde.Location = New Point(139, 24)
        ProgressBarRunde.Name = "ProgressBarRunde"
        ProgressBarRunde.Size = New Size(73, 17)
        ProgressBarRunde.TabIndex = 1
        ' 
        ' ProgressBarPop
        ' 
        ProgressBarPop.Location = New Point(139, 47)
        ProgressBarPop.Name = "ProgressBarPop"
        ProgressBarPop.Size = New Size(73, 17)
        ProgressBarPop.TabIndex = 2
        ' 
        ' ProgressBarGen
        ' 
        ProgressBarGen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ProgressBarGen.Location = New Point(381, 24)
        ProgressBarGen.Name = "ProgressBarGen"
        ProgressBarGen.Size = New Size(73, 17)
        ProgressBarGen.TabIndex = 3
        ' 
        ' ProgressBarNach
        ' 
        ProgressBarNach.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ProgressBarNach.Location = New Point(381, 47)
        ProgressBarNach.Name = "ProgressBarNach"
        ProgressBarNach.Size = New Size(73, 17)
        ProgressBarNach.TabIndex = 4
        ' 
        ' lblNachfolger
        ' 
        lblNachfolger.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblNachfolger.AutoSize = True
        lblNachfolger.Location = New Point(221, 48)
        lblNachfolger.Name = "lblNachfolger"
        lblNachfolger.Size = New Size(35, 15)
        lblNachfolger.TabIndex = 20
        lblNachfolger.Text = "Child"
        ' 
        ' lblGeneration
        ' 
        lblGeneration.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblGeneration.AutoSize = True
        lblGeneration.Location = New Point(221, 24)
        lblGeneration.Name = "lblGeneration"
        lblGeneration.Size = New Size(65, 15)
        lblGeneration.TabIndex = 19
        lblGeneration.Text = "Generation"
        ' 
        ' lblPopulation
        ' 
        lblPopulation.AutoSize = True
        lblPopulation.Location = New Point(8, 48)
        lblPopulation.Name = "lblPopulation"
        lblPopulation.Size = New Size(65, 15)
        lblPopulation.TabIndex = 18
        lblPopulation.Text = "Population"
        ' 
        ' lblRunde
        ' 
        lblRunde.AutoSize = True
        lblRunde.Location = New Point(8, 24)
        lblRunde.Name = "lblRunde"
        lblRunde.Size = New Size(42, 15)
        lblRunde.TabIndex = 17
        lblRunde.Text = "Round"
        ' 
        ' lblvon_4
        ' 
        lblvon_4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblvon_4.AutoSize = True
        lblvon_4.Location = New Point(316, 48)
        lblvon_4.Name = "lblvon_4"
        lblvon_4.Size = New Size(18, 15)
        lblvon_4.TabIndex = 16
        lblvon_4.Text = "of"
        ' 
        ' lblvon_3
        ' 
        lblvon_3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblvon_3.AutoSize = True
        lblvon_3.Location = New Point(316, 24)
        lblvon_3.Name = "lblvon_3"
        lblvon_3.Size = New Size(18, 15)
        lblvon_3.TabIndex = 15
        lblvon_3.Text = "of"
        ' 
        ' lblvon_2
        ' 
        lblvon_2.AutoSize = True
        lblvon_2.Location = New Point(86, 48)
        lblvon_2.Name = "lblvon_2"
        lblvon_2.Size = New Size(18, 15)
        lblvon_2.TabIndex = 14
        lblvon_2.Text = "of"
        ' 
        ' lblvon_1
        ' 
        lblvon_1.AutoSize = True
        lblvon_1.Location = New Point(86, 24)
        lblvon_1.Name = "lblvon_1"
        lblvon_1.Size = New Size(18, 15)
        lblvon_1.TabIndex = 13
        lblvon_1.Text = "of"
        ' 
        ' LabelaktNachf
        ' 
        LabelaktNachf.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LabelaktNachf.ForeColor = Color.Blue
        LabelaktNachf.Location = New Point(277, 48)
        LabelaktNachf.Name = "LabelaktNachf"
        LabelaktNachf.Size = New Size(40, 13)
        LabelaktNachf.TabIndex = 12
        LabelaktNachf.Text = "0"
        LabelaktNachf.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelaktGen
        ' 
        LabelaktGen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LabelaktGen.ForeColor = Color.Blue
        LabelaktGen.Location = New Point(277, 24)
        LabelaktGen.Name = "LabelaktGen"
        LabelaktGen.Size = New Size(40, 13)
        LabelaktGen.TabIndex = 11
        LabelaktGen.Text = "0"
        LabelaktGen.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelaktPop
        ' 
        LabelaktPop.ForeColor = Color.Blue
        LabelaktPop.Location = New Point(63, 48)
        LabelaktPop.Name = "LabelaktPop"
        LabelaktPop.Size = New Size(23, 13)
        LabelaktPop.TabIndex = 10
        LabelaktPop.Text = "0"
        LabelaktPop.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelaktRunde
        ' 
        LabelaktRunde.ForeColor = Color.Blue
        LabelaktRunde.Location = New Point(63, 24)
        LabelaktRunde.Name = "LabelaktRunde"
        LabelaktRunde.Size = New Size(23, 13)
        LabelaktRunde.TabIndex = 9
        LabelaktRunde.Text = "0"
        LabelaktRunde.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelAnzNachf
        ' 
        LabelAnzNachf.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LabelAnzNachf.ForeColor = Color.Blue
        LabelAnzNachf.Location = New Point(334, 48)
        LabelAnzNachf.Name = "LabelAnzNachf"
        LabelAnzNachf.Size = New Size(44, 15)
        LabelAnzNachf.TabIndex = 8
        LabelAnzNachf.Text = "0"
        LabelAnzNachf.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelAnzGen
        ' 
        LabelAnzGen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LabelAnzGen.ForeColor = Color.Blue
        LabelAnzGen.Location = New Point(337, 24)
        LabelAnzGen.Name = "LabelAnzGen"
        LabelAnzGen.Size = New Size(41, 17)
        LabelAnzGen.TabIndex = 7
        LabelAnzGen.Text = "0"
        LabelAnzGen.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelAnzPop
        ' 
        LabelAnzPop.ForeColor = Color.Blue
        LabelAnzPop.Location = New Point(108, 48)
        LabelAnzPop.Name = "LabelAnzPop"
        LabelAnzPop.Size = New Size(25, 15)
        LabelAnzPop.TabIndex = 6
        LabelAnzPop.Text = "0"
        LabelAnzPop.TextAlign = ContentAlignment.TopRight
        ' 
        ' LabelAnzRunden
        ' 
        LabelAnzRunden.ForeColor = Color.Blue
        LabelAnzRunden.Location = New Point(108, 24)
        LabelAnzRunden.Name = "LabelAnzRunden"
        LabelAnzRunden.Size = New Size(25, 17)
        LabelAnzRunden.TabIndex = 5
        LabelAnzRunden.Text = "0"
        LabelAnzRunden.TextAlign = ContentAlignment.TopRight
        ' 
        ' EVO_Opt_Verlauf
        ' 
        Controls.Add(Anzeige_Verlauf)
        Name = "EVO_Opt_Verlauf"
        Size = New Size(467, 75)
        Anzeige_Verlauf.ResumeLayout(False)
        Anzeige_Verlauf.PerformLayout()
        ResumeLayout(False)

    End Sub
    Private WithEvents Anzeige_Verlauf As System.Windows.Forms.GroupBox
    Private WithEvents ProgressBarRunde As System.Windows.Forms.ProgressBar
    Private WithEvents ProgressBarPop As System.Windows.Forms.ProgressBar
    Private WithEvents ProgressBarGen As System.Windows.Forms.ProgressBar
    Private WithEvents ProgressBarNach As System.Windows.Forms.ProgressBar
    Private WithEvents lblNachfolger As System.Windows.Forms.Label
    Private WithEvents lblGeneration As System.Windows.Forms.Label
    Private WithEvents lblPopulation As System.Windows.Forms.Label
    Private WithEvents lblRunde As System.Windows.Forms.Label
    Private WithEvents lblvon_4 As System.Windows.Forms.Label
    Private WithEvents lblvon_3 As System.Windows.Forms.Label
    Private WithEvents lblvon_1 As System.Windows.Forms.Label
    Private WithEvents LabelaktNachf As System.Windows.Forms.Label
    Private WithEvents LabelaktGen As System.Windows.Forms.Label
    Private WithEvents LabelaktPop As System.Windows.Forms.Label
    Private WithEvents LabelaktRunde As System.Windows.Forms.Label
    Private WithEvents LabelAnzNachf As System.Windows.Forms.Label
    Private WithEvents LabelAnzGen As System.Windows.Forms.Label
    Private WithEvents LabelAnzPop As System.Windows.Forms.Label
    Private WithEvents LabelAnzRunden As System.Windows.Forms.Label
    Private WithEvents lblvon_2 As System.Windows.Forms.Label

#End Region

End Class