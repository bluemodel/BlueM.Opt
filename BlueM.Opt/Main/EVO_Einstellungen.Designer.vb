<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EVO_Einstellungen

    Inherits System.Windows.Forms.UserControl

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
        components = New ComponentModel.Container()
        Dim Label_OptModus As Label
        Dim LabelStrategie As Label
        Dim LabelStartwerte As Label
        Dim LabelMutation As Label
        Dim LabelStartSchrittweite As Label
        Dim LabelAnzNachf As Label
        Dim LabelAnzGen As Label
        Dim Label2 As Label
        Dim LabelInteract As Label
        Dim LabelAnzRunden As Label
        Dim LabelAnzPop As Label
        Dim LabelAnzPopEltern As Label
        Dim LabelOptPopEltern As Label
        Dim LabelPopStrategie As Label
        Dim LabelPopPenalty As Label
        Dim Label_Line As Label
        Dim Label3 As Label
        Dim Label1 As Label
        Dim Label11 As Label
        Dim Label5 As Label
        Dim Label10 As Label
        Dim Label13 As Label
        Dim Label14 As Label
        Dim Label15 As Label
        Dim Label16 As Label
        Dim Label18 As Label
        Dim Label20 As Label
        Dim Label19 As Label
        Dim Label_Meta11 As Label
        Dim Label_Meta5 As Label
        Dim Label_Meta10 As Label
        Dim GroupBox_Diagramm As GroupBox
        Dim Label4 As Label
        CheckBox_drawOnlyCurrentGen = New CheckBox()
        BindingSource_General = New BindingSource(components)
        TabControl1 = New TabControl()
        TabPage_General = New TabPage()
        GroupBox_Sim = New GroupBox()
        CheckBox_useMultithreading = New CheckBox()
        Label_NThreads = New Label()
        NumericUpDown_NThreads = New NumericUpDown()
        TabPage_PES = New TabPage()
        PES_Label_OptModus = New Label()
        BindingSource_PES = New BindingSource(components)
        PES_Combo_Strategie = New ComboBox()
        PES_Combo_Startparameter = New ComboBox()
        PES_Combo_DnMutation = New ComboBox()
        PES_Numeric_DnStart = New NumericUpDown()
        BindingSource_PES_Schrittweite = New BindingSource(components)
        PES_Checkbox_isDnVektor = New CheckBox()
        GroupBox_Generationen = New GroupBox()
        PES_Numeric_AnzNachf = New NumericUpDown()
        PES_Numeric_AnzEltern = New NumericUpDown()
        PES_Numeric_AnzGen = New NumericUpDown()
        LabelAnzEltern = New Label()
        GroupBox_Eltern = New GroupBox()
        PES_Combo_OptEltern = New ComboBox()
        PES_Checkbox_isTournamentSelection = New CheckBox()
        PES_Numeric_Rekombxy = New NumericUpDown()
        LabelRekombxy1 = New Label()
        LabelRekombxy3 = New Label()
        GroupBox_SekPop = New GroupBox()
        PES_CheckBox_SekPop_isBegrenzung = New CheckBox()
        BindingSource_PES_SekPop = New BindingSource(components)
        PES_Numeric_nInteract = New NumericUpDown()
        PES_Numeric_MaxMemberSekPop = New NumericUpDown()
        LabelMaxMemberSekPop = New Label()
        PES_Checkbox_isPopul = New CheckBox()
        BindingSource_PES_Pop = New BindingSource(components)
        PES_GroupBox_Populationen = New GroupBox()
        PES_Numeric_AnzRunden = New NumericUpDown()
        PES_Numeric_AnzPop = New NumericUpDown()
        PES_Numeric_AnzPopEltern = New NumericUpDown()
        PES_Combo_PopEltern = New ComboBox()
        PES_Combo_PopStrategie = New ComboBox()
        PES_Combo_PopPenalty = New ComboBox()
        BindingSource_PES_PopPenaltyOptions = New BindingSource(components)
        TabPage_HookeJeeves = New TabPage()
        HJ_Numeric_DeltaFinish = New NumericUpDown()
        BindingSource_HookeJeeves = New BindingSource(components)
        HJ_Numeric_DeltaStart = New NumericUpDown()
        HJ_CheckBox_DNVektor = New CheckBox()
        TabPage_MetaEvo = New TabPage()
        GroupBox_MetaEvo_TransferOptions = New GroupBox()
        MetaEvo_Numeric_NumberResults = New NumericUpDown()
        BindingSource_MetaEvo = New BindingSource(components)
        GroupBox_MetaEvo_LocalOptions = New GroupBox()
        MetaEvo_Numeric_HJStepsize = New NumericUpDown()
        MetaEvo_Combo_OpMode = New ComboBox()
        GroupBox_MetaEvo_MySQLOptions = New GroupBox()
        MetaEvo_TextBox_MySQL_DB = New TextBox()
        MetaEvo_TextBox_MySQL_Password = New TextBox()
        MetaEvo_TextBox_MySQL_User = New TextBox()
        MetaEvo_TextBox_MySQL_Host = New TextBox()
        GroupBox_MetaEvo_BasicOptions = New GroupBox()
        MetaEvo_Numeric_PopulationSize = New NumericUpDown()
        MetaEvo_Numeric_Numbergenerations = New NumericUpDown()
        MetaEvo_Combo_Role = New ComboBox()
        TabPage_DDS = New TabPage()
        DDS_CheckBox_RandomStartparameters = New CheckBox()
        BindingSource_DDS = New BindingSource(components)
        DDS_Numeric_maxiter = New NumericUpDown()
        DDS_Numeric_r_val = New NumericUpDown()
        TabPage_SensiPlot = New TabPage()
        SensiPlot_Label_NumCombinations = New Label()
        SensiPlot_CheckBox_SaveResults = New CheckBox()
        BindingSource_Sensiplot = New BindingSource(components)
        SensiPlot_CheckBox_wave = New CheckBox()
        SensiPlot_Label_NumSteps = New Label()
        SensiPlot_NumericUpDown_NumSteps = New NumericUpDown()
        SensiPlot_GroupBox_Modus = New GroupBox()
        SensiPlot_RadioButton_ModeLatinHypercube = New RadioButton()
        SensiPlot_RadioButton_ModeEvenDistribution = New RadioButton()
        SensiPlot_RadioButton_ModeRandom = New RadioButton()
        SensiPlot_Label_Objectives = New Label()
        SensiPlot_ListBox_Objectives = New ListBox()
        SensiPlot_Label_OptParameter = New Label()
        SensiPlot_ListBox_OptParameter = New ListBox()
        TabPage_TSP = New TabPage()
        TSP_ComboBox_prob_instance = New ComboBox()
        BindingSource_TSP = New BindingSource(components)
        TSP_Label_Instance = New Label()
        TSP_ComboBox_Mutationoperator = New ComboBox()
        TSP_Label_Mutationoperator = New Label()
        TSP_Label_Reproductionoperator = New Label()
        TSP_ComboBox_Reproductionoperator = New ComboBox()
        TSP_Numeric_n_generations = New NumericUpDown()
        TSP_Label_n_generations = New Label()
        TSP_Numeric_n_children = New NumericUpDown()
        TSP_Label_n_children = New Label()
        TSP_Numeric_n_parents = New NumericUpDown()
        TSP_Label_n_parents = New Label()
        TSP_Numeric_n_cities = New NumericUpDown()
        TSP_Label_n_cities = New Label()
        ToolTip1 = New ToolTip(components)
        GroupBox_Einstellungen = New GroupBox()
        Label_OptModus = New Label()
        LabelStrategie = New Label()
        LabelStartwerte = New Label()
        LabelMutation = New Label()
        LabelStartSchrittweite = New Label()
        LabelAnzNachf = New Label()
        LabelAnzGen = New Label()
        Label2 = New Label()
        LabelInteract = New Label()
        LabelAnzRunden = New Label()
        LabelAnzPop = New Label()
        LabelAnzPopEltern = New Label()
        LabelOptPopEltern = New Label()
        LabelPopStrategie = New Label()
        LabelPopPenalty = New Label()
        Label_Line = New Label()
        Label3 = New Label()
        Label1 = New Label()
        Label11 = New Label()
        Label5 = New Label()
        Label10 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        Label18 = New Label()
        Label20 = New Label()
        Label19 = New Label()
        Label_Meta11 = New Label()
        Label_Meta5 = New Label()
        Label_Meta10 = New Label()
        GroupBox_Diagramm = New GroupBox()
        Label4 = New Label()
        GroupBox_Diagramm.SuspendLayout()
        CType(BindingSource_General, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        TabPage_General.SuspendLayout()
        GroupBox_Sim.SuspendLayout()
        CType(NumericUpDown_NThreads, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_PES.SuspendLayout()
        CType(BindingSource_PES, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_DnStart, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource_PES_Schrittweite, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox_Generationen.SuspendLayout()
        CType(PES_Numeric_AnzNachf, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_AnzEltern, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_AnzGen, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox_Eltern.SuspendLayout()
        CType(PES_Numeric_Rekombxy, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox_SekPop.SuspendLayout()
        CType(BindingSource_PES_SekPop, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_nInteract, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_MaxMemberSekPop, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource_PES_Pop, ComponentModel.ISupportInitialize).BeginInit()
        PES_GroupBox_Populationen.SuspendLayout()
        CType(PES_Numeric_AnzRunden, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_AnzPop, ComponentModel.ISupportInitialize).BeginInit()
        CType(PES_Numeric_AnzPopEltern, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource_PES_PopPenaltyOptions, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_HookeJeeves.SuspendLayout()
        CType(HJ_Numeric_DeltaFinish, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource_HookeJeeves, ComponentModel.ISupportInitialize).BeginInit()
        CType(HJ_Numeric_DeltaStart, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_MetaEvo.SuspendLayout()
        GroupBox_MetaEvo_TransferOptions.SuspendLayout()
        CType(MetaEvo_Numeric_NumberResults, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource_MetaEvo, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox_MetaEvo_LocalOptions.SuspendLayout()
        CType(MetaEvo_Numeric_HJStepsize, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox_MetaEvo_MySQLOptions.SuspendLayout()
        GroupBox_MetaEvo_BasicOptions.SuspendLayout()
        CType(MetaEvo_Numeric_PopulationSize, ComponentModel.ISupportInitialize).BeginInit()
        CType(MetaEvo_Numeric_Numbergenerations, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_DDS.SuspendLayout()
        CType(BindingSource_DDS, ComponentModel.ISupportInitialize).BeginInit()
        CType(DDS_Numeric_maxiter, ComponentModel.ISupportInitialize).BeginInit()
        CType(DDS_Numeric_r_val, ComponentModel.ISupportInitialize).BeginInit()
        TabPage_SensiPlot.SuspendLayout()
        CType(BindingSource_Sensiplot, ComponentModel.ISupportInitialize).BeginInit()
        CType(SensiPlot_NumericUpDown_NumSteps, ComponentModel.ISupportInitialize).BeginInit()
        SensiPlot_GroupBox_Modus.SuspendLayout()
        TabPage_TSP.SuspendLayout()
        CType(BindingSource_TSP, ComponentModel.ISupportInitialize).BeginInit()
        CType(TSP_Numeric_n_generations, ComponentModel.ISupportInitialize).BeginInit()
        CType(TSP_Numeric_n_children, ComponentModel.ISupportInitialize).BeginInit()
        CType(TSP_Numeric_n_parents, ComponentModel.ISupportInitialize).BeginInit()
        CType(TSP_Numeric_n_cities, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox_Einstellungen.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label_OptModus
        ' 
        Label_OptModus.AutoSize = True
        Label_OptModus.Location = New Point(2, 9)
        Label_OptModus.Name = "Label_OptModus"
        Label_OptModus.Size = New Size(41, 15)
        Label_OptModus.TabIndex = 0
        Label_OptModus.Text = "Mode:"
        ' 
        ' LabelStrategie
        ' 
        LabelStrategie.AutoSize = True
        LabelStrategie.Location = New Point(2, 30)
        LabelStrategie.Name = "LabelStrategie"
        LabelStrategie.Size = New Size(58, 15)
        LabelStrategie.TabIndex = 2
        LabelStrategie.Text = "Selection:"
        ' 
        ' LabelStartwerte
        ' 
        LabelStartwerte.AutoSize = True
        LabelStartwerte.Location = New Point(2, 59)
        LabelStartwerte.Name = "LabelStartwerte"
        LabelStartwerte.Size = New Size(70, 15)
        LabelStartwerte.TabIndex = 4
        LabelStartwerte.Text = "Start values:"
        ' 
        ' LabelMutation
        ' 
        LabelMutation.AutoSize = True
        LabelMutation.Location = New Point(2, 88)
        LabelMutation.Name = "LabelMutation"
        LabelMutation.Size = New Size(59, 15)
        LabelMutation.TabIndex = 6
        LabelMutation.Text = "Mutation:"
        ' 
        ' LabelStartSchrittweite
        ' 
        LabelStartSchrittweite.AutoSize = True
        LabelStartSchrittweite.Location = New Point(2, 117)
        LabelStartSchrittweite.Name = "LabelStartSchrittweite"
        LabelStartSchrittweite.Size = New Size(98, 15)
        LabelStartSchrittweite.TabIndex = 8
        LabelStartSchrittweite.Text = "Starting step size:"
        ' 
        ' LabelAnzNachf
        ' 
        LabelAnzNachf.AutoSize = True
        LabelAnzNachf.Location = New Point(6, 78)
        LabelAnzNachf.Name = "LabelAnzNachf"
        LabelAnzNachf.Size = New Size(86, 15)
        LabelAnzNachf.TabIndex = 4
        LabelAnzNachf.Text = "No of children:"
        ' 
        ' LabelAnzGen
        ' 
        LabelAnzGen.AutoSize = True
        LabelAnzGen.Location = New Point(6, 20)
        LabelAnzGen.Name = "LabelAnzGen"
        LabelAnzGen.Size = New Size(105, 15)
        LabelAnzGen.TabIndex = 0
        LabelAnzGen.Text = "No of generations:"
        ' 
        ' Label2
        ' 
        Label2.Location = New Point(8, 20)
        Label2.Name = "Label2"
        Label2.Size = New Size(90, 32)
        Label2.TabIndex = 0
        Label2.Text = "Determination of parents:"
        ' 
        ' LabelInteract
        ' 
        LabelInteract.AutoSize = True
        LabelInteract.Location = New Point(8, 24)
        LabelInteract.Name = "LabelInteract"
        LabelInteract.Size = New Size(131, 15)
        LabelInteract.TabIndex = 0
        LabelInteract.Text = "Exchange with sec pop:"
        ' 
        ' LabelAnzRunden
        ' 
        LabelAnzRunden.AutoSize = True
        LabelAnzRunden.Location = New Point(6, 19)
        LabelAnzRunden.Name = "LabelAnzRunden"
        LabelAnzRunden.Size = New Size(80, 15)
        LabelAnzRunden.TabIndex = 0
        LabelAnzRunden.Text = "No of rounds:"
        ' 
        ' LabelAnzPop
        ' 
        LabelAnzPop.AutoSize = True
        LabelAnzPop.Location = New Point(6, 45)
        LabelAnzPop.Name = "LabelAnzPop"
        LabelAnzPop.Size = New Size(106, 15)
        LabelAnzPop.TabIndex = 2
        LabelAnzPop.Text = "No of populations:"
        ' 
        ' LabelAnzPopEltern
        ' 
        LabelAnzPopEltern.AutoSize = True
        LabelAnzPopEltern.Location = New Point(6, 74)
        LabelAnzPopEltern.Name = "LabelAnzPopEltern"
        LabelAnzPopEltern.Size = New Size(133, 15)
        LabelAnzPopEltern.TabIndex = 4
        LabelAnzPopEltern.Text = "No. of parents [max=5]:"
        ' 
        ' LabelOptPopEltern
        ' 
        LabelOptPopEltern.Location = New Point(6, 97)
        LabelOptPopEltern.Name = "LabelOptPopEltern"
        LabelOptPopEltern.Size = New Size(91, 30)
        LabelOptPopEltern.TabIndex = 6
        LabelOptPopEltern.Text = "Determination pop parents:"
        ' 
        ' LabelPopStrategie
        ' 
        LabelPopStrategie.Location = New Point(6, 133)
        LabelPopStrategie.Name = "LabelPopStrategie"
        LabelPopStrategie.Size = New Size(76, 17)
        LabelPopStrategie.TabIndex = 8
        LabelPopStrategie.Text = "Selection:"
        ' 
        ' LabelPopPenalty
        ' 
        LabelPopPenalty.Location = New Point(6, 154)
        LabelPopPenalty.Name = "LabelPopPenalty"
        LabelPopPenalty.Size = New Size(93, 31)
        LabelPopPenalty.TabIndex = 10
        LabelPopPenalty.Text = "Determination pop quality:"
        ' 
        ' Label_Line
        ' 
        Label_Line.BackColor = SystemColors.WindowText
        Label_Line.Location = New Point(15, 128)
        Label_Line.Name = "Label_Line"
        Label_Line.Size = New Size(165, 1)
        Label_Line.TabIndex = 50
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 43)
        Label3.Name = "Label3"
        Label3.Size = New Size(87, 13)
        Label3.TabIndex = 32
        Label3.Text = "End-Schrittweite:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(6, 13)
        Label1.Name = "Label1"
        Label1.Size = New Size(90, 13)
        Label1.TabIndex = 30
        Label1.Text = "Start-Schrittweite:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(6, 71)
        Label11.Name = "Label11"
        Label11.Size = New Size(110, 13)
        Label11.TabIndex = 4
        Label11.Text = "Random initial values:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(6, 18)
        Label5.Name = "Label5"
        Label5.Size = New Size(154, 13)
        Label5.TabIndex = 0
        Label5.Text = "Neighbourhood perturbation size:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(6, 44)
        Label10.Name = "Label10"
        Label10.Size = New Size(78, 13)
        Label10.TabIndex = 2
        Label10.Text = "Max. iterations:"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(4, 22)
        Label13.Name = "Label13"
        Label13.Size = New Size(32, 13)
        Label13.TabIndex = 51
        Label13.Text = "Host:"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(4, 74)
        Label14.Name = "Label14"
        Label14.Size = New Size(30, 13)
        Label14.TabIndex = 35
        Label14.Text = "user:"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(4, 100)
        Label15.Name = "Label15"
        Label15.Size = New Size(55, 13)
        Label15.TabIndex = 48
        Label15.Text = "password:"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(4, 48)
        Label16.Name = "Label16"
        Label16.Size = New Size(54, 13)
        Label16.TabIndex = 55
        Label16.Text = "DB-name:"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(15, 46)
        Label18.Name = "Label18"
        Label18.Size = New Size(86, 13)
        Label18.TabIndex = 54
        Label18.Text = "Operation Mode:"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(4, 16)
        Label20.Name = "Label20"
        Label20.Size = New Size(109, 13)
        Label20.TabIndex = 51
        Label20.Text = "HJ minimum Stepsize:"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(4, 16)
        Label19.Name = "Label19"
        Label19.Size = New Size(115, 26)
        Label19.TabIndex = 57
        Label19.Text = "Number of results:" & vbCrLf & "(<= Number of parents)"
        ' 
        ' Label_Meta11
        ' 
        Label_Meta11.AutoSize = True
        Label_Meta11.Location = New Point(4, 57)
        Label_Meta11.Name = "Label_Meta11"
        Label_Meta11.Size = New Size(117, 13)
        Label_Meta11.TabIndex = 35
        Label_Meta11.Text = "Number of generations:"
        ' 
        ' Label_Meta5
        ' 
        Label_Meta5.AutoSize = True
        Label_Meta5.Location = New Point(15, 19)
        Label_Meta5.Name = "Label_Meta5"
        Label_Meta5.Size = New Size(49, 13)
        Label_Meta5.TabIndex = 51
        Label_Meta5.Text = "PC Role:"
        ' 
        ' Label_Meta10
        ' 
        Label_Meta10.AutoSize = True
        Label_Meta10.Location = New Point(4, 22)
        Label_Meta10.Name = "Label_Meta10"
        Label_Meta10.Size = New Size(97, 26)
        Label_Meta10.TabIndex = 51
        Label_Meta10.Text = "Number of parents:" & vbCrLf & "(1:3 Children)"
        ' 
        ' GroupBox_Diagramm
        ' 
        GroupBox_Diagramm.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_Diagramm.Controls.Add(CheckBox_drawOnlyCurrentGen)
        GroupBox_Diagramm.Location = New Point(6, 90)
        GroupBox_Diagramm.Name = "GroupBox_Diagramm"
        GroupBox_Diagramm.Size = New Size(245, 62)
        GroupBox_Diagramm.TabIndex = 1
        GroupBox_Diagramm.TabStop = False
        GroupBox_Diagramm.Text = "Diagram"
        ' 
        ' CheckBox_drawOnlyCurrentGen
        ' 
        CheckBox_drawOnlyCurrentGen.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        CheckBox_drawOnlyCurrentGen.CheckAlign = ContentAlignment.MiddleRight
        CheckBox_drawOnlyCurrentGen.DataBindings.Add(New Binding("Checked", BindingSource_General, "DrawOnlyCurrentGeneration", True, DataSourceUpdateMode.OnPropertyChanged))
        CheckBox_drawOnlyCurrentGen.Location = New Point(6, 19)
        CheckBox_drawOnlyCurrentGen.Name = "CheckBox_drawOnlyCurrentGen"
        CheckBox_drawOnlyCurrentGen.RightToLeft = RightToLeft.No
        CheckBox_drawOnlyCurrentGen.Size = New Size(233, 37)
        CheckBox_drawOnlyCurrentGen.TabIndex = 0
        CheckBox_drawOnlyCurrentGen.Text = "Only display the current generation:"
        CheckBox_drawOnlyCurrentGen.UseVisualStyleBackColor = True
        ' 
        ' BindingSource_General
        ' 
        BindingSource_General.DataSource = GetType(Common.Settings.Settings_General)
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Location = New Point(165, 17)
        Label4.Name = "Label4"
        Label4.Size = New Size(18, 13)
        Label4.TabIndex = 52
        Label4.Text = "1/"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TabControl1
        ' 
        TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TabControl1.Controls.Add(TabPage_General)
        TabControl1.Controls.Add(TabPage_PES)
        TabControl1.Controls.Add(TabPage_HookeJeeves)
        TabControl1.Controls.Add(TabPage_MetaEvo)
        TabControl1.Controls.Add(TabPage_DDS)
        TabControl1.Controls.Add(TabPage_SensiPlot)
        TabControl1.Controls.Add(TabPage_TSP)
        TabControl1.Location = New Point(2, 16)
        TabControl1.Margin = New Padding(0)
        TabControl1.Name = "TabControl1"
        TabControl1.Padding = New Point(0, 0)
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(265, 654)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage_General
        ' 
        TabPage_General.AutoScroll = True
        TabPage_General.Controls.Add(GroupBox_Diagramm)
        TabPage_General.Controls.Add(GroupBox_Sim)
        TabPage_General.Location = New Point(4, 24)
        TabPage_General.Name = "TabPage_General"
        TabPage_General.Padding = New Padding(3)
        TabPage_General.Size = New Size(257, 626)
        TabPage_General.TabIndex = 6
        TabPage_General.Text = "General"
        TabPage_General.UseVisualStyleBackColor = True
        ' 
        ' GroupBox_Sim
        ' 
        GroupBox_Sim.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_Sim.Controls.Add(CheckBox_useMultithreading)
        GroupBox_Sim.Controls.Add(Label_NThreads)
        GroupBox_Sim.Controls.Add(NumericUpDown_NThreads)
        GroupBox_Sim.Location = New Point(6, 6)
        GroupBox_Sim.Name = "GroupBox_Sim"
        GroupBox_Sim.Size = New Size(245, 78)
        GroupBox_Sim.TabIndex = 0
        GroupBox_Sim.TabStop = False
        GroupBox_Sim.Text = "Simulations"
        ' 
        ' CheckBox_useMultithreading
        ' 
        CheckBox_useMultithreading.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        CheckBox_useMultithreading.CheckAlign = ContentAlignment.MiddleRight
        CheckBox_useMultithreading.DataBindings.Add(New Binding("Checked", BindingSource_General, "UseMultithreading", True, DataSourceUpdateMode.OnPropertyChanged))
        CheckBox_useMultithreading.DataBindings.Add(New Binding("Enabled", BindingSource_General, "MultithreadingAllowed", True, DataSourceUpdateMode.Never))
        CheckBox_useMultithreading.Location = New Point(6, 20)
        CheckBox_useMultithreading.Name = "CheckBox_useMultithreading"
        CheckBox_useMultithreading.RightToLeft = RightToLeft.No
        CheckBox_useMultithreading.Size = New Size(233, 24)
        CheckBox_useMultithreading.TabIndex = 0
        CheckBox_useMultithreading.Text = "Use multithreading:"
        CheckBox_useMultithreading.UseVisualStyleBackColor = True
        ' 
        ' Label_NThreads
        ' 
        Label_NThreads.AutoSize = True
        Label_NThreads.Location = New Point(7, 52)
        Label_NThreads.Name = "Label_NThreads"
        Label_NThreads.Size = New Size(110, 15)
        Label_NThreads.TabIndex = 1
        Label_NThreads.Text = "Number of threads:"
        ' 
        ' NumericUpDown_NThreads
        ' 
        NumericUpDown_NThreads.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        NumericUpDown_NThreads.DataBindings.Add(New Binding("Value", BindingSource_General, "NThreads", True))
        NumericUpDown_NThreads.Location = New Point(182, 50)
        NumericUpDown_NThreads.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        NumericUpDown_NThreads.Name = "NumericUpDown_NThreads"
        NumericUpDown_NThreads.Size = New Size(57, 23)
        NumericUpDown_NThreads.TabIndex = 2
        NumericUpDown_NThreads.TextAlign = HorizontalAlignment.Right
        NumericUpDown_NThreads.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' TabPage_PES
        ' 
        TabPage_PES.AutoScroll = True
        TabPage_PES.BackColor = Color.Transparent
        TabPage_PES.Controls.Add(Label_OptModus)
        TabPage_PES.Controls.Add(PES_Label_OptModus)
        TabPage_PES.Controls.Add(LabelStrategie)
        TabPage_PES.Controls.Add(PES_Combo_Strategie)
        TabPage_PES.Controls.Add(LabelStartwerte)
        TabPage_PES.Controls.Add(PES_Combo_Startparameter)
        TabPage_PES.Controls.Add(LabelMutation)
        TabPage_PES.Controls.Add(PES_Combo_DnMutation)
        TabPage_PES.Controls.Add(LabelStartSchrittweite)
        TabPage_PES.Controls.Add(PES_Numeric_DnStart)
        TabPage_PES.Controls.Add(PES_Checkbox_isDnVektor)
        TabPage_PES.Controls.Add(GroupBox_Generationen)
        TabPage_PES.Controls.Add(GroupBox_Eltern)
        TabPage_PES.Controls.Add(GroupBox_SekPop)
        TabPage_PES.Controls.Add(PES_Checkbox_isPopul)
        TabPage_PES.Controls.Add(PES_GroupBox_Populationen)
        TabPage_PES.Location = New Point(4, 24)
        TabPage_PES.Margin = New Padding(0)
        TabPage_PES.Name = "TabPage_PES"
        TabPage_PES.Size = New Size(257, 626)
        TabPage_PES.TabIndex = 0
        TabPage_PES.Text = "PES"
        TabPage_PES.UseVisualStyleBackColor = True
        ' 
        ' PES_Label_OptModus
        ' 
        PES_Label_OptModus.AutoSize = True
        PES_Label_OptModus.DataBindings.Add(New Binding("Text", BindingSource_PES, "OptModusString", True, DataSourceUpdateMode.Never))
        PES_Label_OptModus.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        PES_Label_OptModus.Location = New Point(108, 9)
        PES_Label_OptModus.Name = "PES_Label_OptModus"
        PES_Label_OptModus.Size = New Size(39, 15)
        PES_Label_OptModus.TabIndex = 1
        PES_Label_OptModus.Text = "Mode"
        ' 
        ' BindingSource_PES
        ' 
        BindingSource_PES.DataSource = GetType(Common.Settings_PES)
        ' 
        ' PES_Combo_Strategie
        ' 
        PES_Combo_Strategie.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES, "Strategie", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Combo_Strategie.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "StrategieEnabled", True, DataSourceUpdateMode.Never))
        PES_Combo_Strategie.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_Strategie.Location = New Point(108, 27)
        PES_Combo_Strategie.Name = "PES_Combo_Strategie"
        PES_Combo_Strategie.Size = New Size(123, 23)
        PES_Combo_Strategie.TabIndex = 3
        ' 
        ' PES_Combo_Startparameter
        ' 
        PES_Combo_Startparameter.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES, "Startparameter", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Combo_Startparameter.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_Startparameter.Location = New Point(108, 56)
        PES_Combo_Startparameter.Name = "PES_Combo_Startparameter"
        PES_Combo_Startparameter.Size = New Size(123, 23)
        PES_Combo_Startparameter.TabIndex = 5
        ' 
        ' PES_Combo_DnMutation
        ' 
        PES_Combo_DnMutation.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES, "Mutationsop", True))
        PES_Combo_DnMutation.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_DnMutation.FormattingEnabled = True
        PES_Combo_DnMutation.Location = New Point(108, 85)
        PES_Combo_DnMutation.Name = "PES_Combo_DnMutation"
        PES_Combo_DnMutation.Size = New Size(123, 23)
        PES_Combo_DnMutation.TabIndex = 7
        ' 
        ' PES_Numeric_DnStart
        ' 
        PES_Numeric_DnStart.DataBindings.Add(New Binding("Value", BindingSource_PES_Schrittweite, "DnStart", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_DnStart.DecimalPlaces = 2
        PES_Numeric_DnStart.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        PES_Numeric_DnStart.Location = New Point(178, 114)
        PES_Numeric_DnStart.Maximum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_DnStart.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        PES_Numeric_DnStart.Name = "PES_Numeric_DnStart"
        PES_Numeric_DnStart.Size = New Size(53, 23)
        PES_Numeric_DnStart.TabIndex = 9
        PES_Numeric_DnStart.TextAlign = HorizontalAlignment.Right
        PES_Numeric_DnStart.Value = New Decimal(New Integer() {1, 0, 0, 65536})
        ' 
        ' BindingSource_PES_Schrittweite
        ' 
        BindingSource_PES_Schrittweite.DataSource = GetType(Common.Settings_PES.Settings_Mutation)
        ' 
        ' PES_Checkbox_isDnVektor
        ' 
        PES_Checkbox_isDnVektor.DataBindings.Add(New Binding("Checked", BindingSource_PES_Schrittweite, "IsDnVektor", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Checkbox_isDnVektor.Location = New Point(3, 141)
        PES_Checkbox_isDnVektor.Name = "PES_Checkbox_isDnVektor"
        PES_Checkbox_isDnVektor.Size = New Size(144, 18)
        PES_Checkbox_isDnVektor.TabIndex = 10
        PES_Checkbox_isDnVektor.Text = "Use step size vector"
        ' 
        ' GroupBox_Generationen
        ' 
        GroupBox_Generationen.Controls.Add(PES_Numeric_AnzNachf)
        GroupBox_Generationen.Controls.Add(PES_Numeric_AnzEltern)
        GroupBox_Generationen.Controls.Add(PES_Numeric_AnzGen)
        GroupBox_Generationen.Controls.Add(LabelAnzNachf)
        GroupBox_Generationen.Controls.Add(LabelAnzEltern)
        GroupBox_Generationen.Controls.Add(LabelAnzGen)
        GroupBox_Generationen.Location = New Point(4, 165)
        GroupBox_Generationen.Name = "GroupBox_Generationen"
        GroupBox_Generationen.Size = New Size(233, 109)
        GroupBox_Generationen.TabIndex = 11
        GroupBox_Generationen.TabStop = False
        GroupBox_Generationen.Text = "Generations"
        ' 
        ' PES_Numeric_AnzNachf
        ' 
        PES_Numeric_AnzNachf.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_AnzNachf.DataBindings.Add(New Binding("Value", BindingSource_PES, "N_Nachf", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_AnzNachf.Location = New Point(174, 76)
        PES_Numeric_AnzNachf.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        PES_Numeric_AnzNachf.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_AnzNachf.Name = "PES_Numeric_AnzNachf"
        PES_Numeric_AnzNachf.Size = New Size(53, 23)
        PES_Numeric_AnzNachf.TabIndex = 5
        PES_Numeric_AnzNachf.TextAlign = HorizontalAlignment.Right
        PES_Numeric_AnzNachf.Value = New Decimal(New Integer() {10, 0, 0, 0})
        ' 
        ' PES_Numeric_AnzEltern
        ' 
        PES_Numeric_AnzEltern.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_AnzEltern.DataBindings.Add(New Binding("Value", BindingSource_PES, "N_Eltern", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_AnzEltern.Location = New Point(174, 47)
        PES_Numeric_AnzEltern.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        PES_Numeric_AnzEltern.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_AnzEltern.Name = "PES_Numeric_AnzEltern"
        PES_Numeric_AnzEltern.Size = New Size(53, 23)
        PES_Numeric_AnzEltern.TabIndex = 3
        PES_Numeric_AnzEltern.TextAlign = HorizontalAlignment.Right
        PES_Numeric_AnzEltern.Value = New Decimal(New Integer() {3, 0, 0, 0})
        ' 
        ' PES_Numeric_AnzGen
        ' 
        PES_Numeric_AnzGen.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_AnzGen.DataBindings.Add(New Binding("Value", BindingSource_PES, "N_Gen", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_AnzGen.Location = New Point(174, 18)
        PES_Numeric_AnzGen.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        PES_Numeric_AnzGen.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_AnzGen.Name = "PES_Numeric_AnzGen"
        PES_Numeric_AnzGen.Size = New Size(53, 23)
        PES_Numeric_AnzGen.TabIndex = 1
        PES_Numeric_AnzGen.TextAlign = HorizontalAlignment.Right
        PES_Numeric_AnzGen.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' LabelAnzEltern
        ' 
        LabelAnzEltern.AutoSize = True
        LabelAnzEltern.Location = New Point(6, 49)
        LabelAnzEltern.Name = "LabelAnzEltern"
        LabelAnzEltern.Size = New Size(82, 15)
        LabelAnzEltern.TabIndex = 2
        LabelAnzEltern.Text = "No of parents:"
        ' 
        ' GroupBox_Eltern
        ' 
        GroupBox_Eltern.Controls.Add(PES_Combo_OptEltern)
        GroupBox_Eltern.Controls.Add(PES_Checkbox_isTournamentSelection)
        GroupBox_Eltern.Controls.Add(PES_Numeric_Rekombxy)
        GroupBox_Eltern.Controls.Add(Label2)
        GroupBox_Eltern.Controls.Add(LabelRekombxy1)
        GroupBox_Eltern.Controls.Add(LabelRekombxy3)
        GroupBox_Eltern.Location = New Point(3, 280)
        GroupBox_Eltern.Name = "GroupBox_Eltern"
        GroupBox_Eltern.Size = New Size(234, 104)
        GroupBox_Eltern.TabIndex = 12
        GroupBox_Eltern.TabStop = False
        GroupBox_Eltern.Text = "Parents"
        ' 
        ' PES_Combo_OptEltern
        ' 
        PES_Combo_OptEltern.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Combo_OptEltern.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES, "Reproduktionsop", True))
        PES_Combo_OptEltern.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_OptEltern.Location = New Point(105, 17)
        PES_Combo_OptEltern.Name = "PES_Combo_OptEltern"
        PES_Combo_OptEltern.Size = New Size(123, 23)
        PES_Combo_OptEltern.TabIndex = 1
        ' 
        ' PES_Checkbox_isTournamentSelection
        ' 
        PES_Checkbox_isTournamentSelection.AutoSize = True
        PES_Checkbox_isTournamentSelection.DataBindings.Add(New Binding("Checked", BindingSource_PES, "Is_DiversityTournament", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Checkbox_isTournamentSelection.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "DiversityTournamentEnabled", True, DataSourceUpdateMode.Never))
        PES_Checkbox_isTournamentSelection.Location = New Point(11, 81)
        PES_Checkbox_isTournamentSelection.Name = "PES_Checkbox_isTournamentSelection"
        PES_Checkbox_isTournamentSelection.Size = New Size(140, 19)
        PES_Checkbox_isTournamentSelection.TabIndex = 5
        PES_Checkbox_isTournamentSelection.Text = "Tournament selection"
        PES_Checkbox_isTournamentSelection.UseVisualStyleBackColor = True
        ' 
        ' PES_Numeric_Rekombxy
        ' 
        PES_Numeric_Rekombxy.DataBindings.Add(New Binding("Value", BindingSource_PES, "N_RekombXY", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_Rekombxy.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "RecombXYEnabled", True, DataSourceUpdateMode.Never))
        PES_Numeric_Rekombxy.Location = New Point(33, 55)
        PES_Numeric_Rekombxy.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_Rekombxy.Name = "PES_Numeric_Rekombxy"
        PES_Numeric_Rekombxy.Size = New Size(40, 23)
        PES_Numeric_Rekombxy.TabIndex = 3
        PES_Numeric_Rekombxy.TextAlign = HorizontalAlignment.Right
        PES_Numeric_Rekombxy.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' LabelRekombxy1
        ' 
        LabelRekombxy1.AutoSize = True
        LabelRekombxy1.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "RecombXYEnabled", True, DataSourceUpdateMode.Never))
        LabelRekombxy1.Location = New Point(9, 58)
        LabelRekombxy1.Name = "LabelRekombxy1"
        LabelRekombxy1.Size = New Size(22, 15)
        LabelRekombxy1.TabIndex = 2
        LabelRekombxy1.Text = "X /"
        ' 
        ' LabelRekombxy3
        ' 
        LabelRekombxy3.AutoSize = True
        LabelRekombxy3.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "RecombXYEnabled", True, DataSourceUpdateMode.Never))
        LabelRekombxy3.Location = New Point(75, 57)
        LabelRekombxy3.Name = "LabelRekombxy3"
        LabelRekombxy3.Size = New Size(93, 15)
        LabelRekombxy3.TabIndex = 4
        LabelRekombxy3.Text = "- recombination"
        ' 
        ' GroupBox_SekPop
        ' 
        GroupBox_SekPop.Controls.Add(PES_CheckBox_SekPop_isBegrenzung)
        GroupBox_SekPop.Controls.Add(PES_Numeric_nInteract)
        GroupBox_SekPop.Controls.Add(PES_Numeric_MaxMemberSekPop)
        GroupBox_SekPop.Controls.Add(LabelInteract)
        GroupBox_SekPop.Controls.Add(LabelMaxMemberSekPop)
        GroupBox_SekPop.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "SekPopEnabled", True, DataSourceUpdateMode.Never))
        GroupBox_SekPop.Location = New Point(3, 390)
        GroupBox_SekPop.Name = "GroupBox_SekPop"
        GroupBox_SekPop.Size = New Size(234, 93)
        GroupBox_SekPop.TabIndex = 13
        GroupBox_SekPop.TabStop = False
        GroupBox_SekPop.Text = "Secondary population"
        ' 
        ' PES_CheckBox_SekPop_isBegrenzung
        ' 
        PES_CheckBox_SekPop_isBegrenzung.AutoSize = True
        PES_CheckBox_SekPop_isBegrenzung.DataBindings.Add(New Binding("Checked", BindingSource_PES_SekPop, "Is_Begrenzung", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_CheckBox_SekPop_isBegrenzung.Location = New Point(10, 45)
        PES_CheckBox_SekPop_isBegrenzung.Name = "PES_CheckBox_SekPop_isBegrenzung"
        PES_CheckBox_SekPop_isBegrenzung.Size = New Size(133, 19)
        PES_CheckBox_SekPop_isBegrenzung.TabIndex = 2
        PES_CheckBox_SekPop_isBegrenzung.Text = "Limit size of sec pop"
        PES_CheckBox_SekPop_isBegrenzung.UseVisualStyleBackColor = True
        ' 
        ' BindingSource_PES_SekPop
        ' 
        BindingSource_PES_SekPop.DataSource = GetType(Common.Settings_PES.Settings_SekPop)
        ' 
        ' PES_Numeric_nInteract
        ' 
        PES_Numeric_nInteract.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_nInteract.DataBindings.Add(New Binding("Value", BindingSource_PES_SekPop, "N_Interact", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_nInteract.Location = New Point(175, 22)
        PES_Numeric_nInteract.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        PES_Numeric_nInteract.Name = "PES_Numeric_nInteract"
        PES_Numeric_nInteract.Size = New Size(53, 23)
        PES_Numeric_nInteract.TabIndex = 1
        PES_Numeric_nInteract.TextAlign = HorizontalAlignment.Right
        ToolTip1.SetToolTip(PES_Numeric_nInteract, "Every n generations")
        PES_Numeric_nInteract.Value = New Decimal(New Integer() {10, 0, 0, 0})
        ' 
        ' PES_Numeric_MaxMemberSekPop
        ' 
        PES_Numeric_MaxMemberSekPop.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_MaxMemberSekPop.DataBindings.Add(New Binding("Value", BindingSource_PES_SekPop, "N_MaxMembers", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_MaxMemberSekPop.DataBindings.Add(New Binding("Enabled", BindingSource_PES_SekPop, "Is_Begrenzung", True, DataSourceUpdateMode.Never))
        PES_Numeric_MaxMemberSekPop.Location = New Point(175, 64)
        PES_Numeric_MaxMemberSekPop.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        PES_Numeric_MaxMemberSekPop.Name = "PES_Numeric_MaxMemberSekPop"
        PES_Numeric_MaxMemberSekPop.Size = New Size(53, 23)
        PES_Numeric_MaxMemberSekPop.TabIndex = 4
        PES_Numeric_MaxMemberSekPop.TextAlign = HorizontalAlignment.Right
        PES_Numeric_MaxMemberSekPop.Value = New Decimal(New Integer() {50, 0, 0, 0})
        ' 
        ' LabelMaxMemberSekPop
        ' 
        LabelMaxMemberSekPop.AutoSize = True
        LabelMaxMemberSekPop.DataBindings.Add(New Binding("Enabled", BindingSource_PES_SekPop, "Is_Begrenzung", True, DataSourceUpdateMode.Never))
        LabelMaxMemberSekPop.Location = New Point(26, 67)
        LabelMaxMemberSekPop.Name = "LabelMaxMemberSekPop"
        LabelMaxMemberSekPop.Size = New Size(123, 15)
        LabelMaxMemberSekPop.TabIndex = 3
        LabelMaxMemberSekPop.Text = "Max. no. of members:"
        ' 
        ' PES_Checkbox_isPopul
        ' 
        PES_Checkbox_isPopul.DataBindings.Add(New Binding("Checked", BindingSource_PES_Pop, "Is_POPUL", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Checkbox_isPopul.DataBindings.Add(New Binding("Enabled", BindingSource_PES, "PopulEnabled", True, DataSourceUpdateMode.Never))
        PES_Checkbox_isPopul.Location = New Point(3, 489)
        PES_Checkbox_isPopul.Name = "PES_Checkbox_isPopul"
        PES_Checkbox_isPopul.Size = New Size(112, 18)
        PES_Checkbox_isPopul.TabIndex = 14
        PES_Checkbox_isPopul.Text = "Use populations"
        ' 
        ' BindingSource_PES_Pop
        ' 
        BindingSource_PES_Pop.DataSource = GetType(Common.Settings_PES.Settings_Pop)
        ' 
        ' PES_GroupBox_Populationen
        ' 
        PES_GroupBox_Populationen.Controls.Add(LabelAnzRunden)
        PES_GroupBox_Populationen.Controls.Add(PES_Numeric_AnzRunden)
        PES_GroupBox_Populationen.Controls.Add(LabelAnzPop)
        PES_GroupBox_Populationen.Controls.Add(PES_Numeric_AnzPop)
        PES_GroupBox_Populationen.Controls.Add(LabelAnzPopEltern)
        PES_GroupBox_Populationen.Controls.Add(PES_Numeric_AnzPopEltern)
        PES_GroupBox_Populationen.Controls.Add(LabelOptPopEltern)
        PES_GroupBox_Populationen.Controls.Add(PES_Combo_PopEltern)
        PES_GroupBox_Populationen.Controls.Add(LabelPopStrategie)
        PES_GroupBox_Populationen.Controls.Add(PES_Combo_PopStrategie)
        PES_GroupBox_Populationen.Controls.Add(LabelPopPenalty)
        PES_GroupBox_Populationen.Controls.Add(PES_Combo_PopPenalty)
        PES_GroupBox_Populationen.DataBindings.Add(New Binding("Enabled", BindingSource_PES_Pop, "Is_POPUL", True, DataSourceUpdateMode.Never))
        PES_GroupBox_Populationen.Location = New Point(3, 513)
        PES_GroupBox_Populationen.Name = "PES_GroupBox_Populationen"
        PES_GroupBox_Populationen.Size = New Size(234, 192)
        PES_GroupBox_Populationen.TabIndex = 0
        PES_GroupBox_Populationen.TabStop = False
        PES_GroupBox_Populationen.Text = "Populations"
        ' 
        ' PES_Numeric_AnzRunden
        ' 
        PES_Numeric_AnzRunden.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_AnzRunden.DataBindings.Add(New Binding("Value", BindingSource_PES_Pop, "N_Runden", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_AnzRunden.Location = New Point(175, 14)
        PES_Numeric_AnzRunden.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        PES_Numeric_AnzRunden.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_AnzRunden.Name = "PES_Numeric_AnzRunden"
        PES_Numeric_AnzRunden.Size = New Size(53, 23)
        PES_Numeric_AnzRunden.TabIndex = 1
        PES_Numeric_AnzRunden.TextAlign = HorizontalAlignment.Right
        PES_Numeric_AnzRunden.Value = New Decimal(New Integer() {50, 0, 0, 0})
        ' 
        ' PES_Numeric_AnzPop
        ' 
        PES_Numeric_AnzPop.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_AnzPop.DataBindings.Add(New Binding("Value", BindingSource_PES_Pop, "N_Popul", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_AnzPop.Location = New Point(175, 43)
        PES_Numeric_AnzPop.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        PES_Numeric_AnzPop.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_AnzPop.Name = "PES_Numeric_AnzPop"
        PES_Numeric_AnzPop.Size = New Size(53, 23)
        PES_Numeric_AnzPop.TabIndex = 3
        PES_Numeric_AnzPop.TextAlign = HorizontalAlignment.Right
        PES_Numeric_AnzPop.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' PES_Numeric_AnzPopEltern
        ' 
        PES_Numeric_AnzPopEltern.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Numeric_AnzPopEltern.DataBindings.Add(New Binding("Value", BindingSource_PES_Pop, "N_PopEltern", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Numeric_AnzPopEltern.Location = New Point(175, 72)
        PES_Numeric_AnzPopEltern.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        PES_Numeric_AnzPopEltern.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        PES_Numeric_AnzPopEltern.Name = "PES_Numeric_AnzPopEltern"
        PES_Numeric_AnzPopEltern.Size = New Size(53, 23)
        PES_Numeric_AnzPopEltern.TabIndex = 5
        PES_Numeric_AnzPopEltern.TextAlign = HorizontalAlignment.Right
        PES_Numeric_AnzPopEltern.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' PES_Combo_PopEltern
        ' 
        PES_Combo_PopEltern.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Combo_PopEltern.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES_Pop, "PopEltern", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Combo_PopEltern.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_PopEltern.Location = New Point(105, 101)
        PES_Combo_PopEltern.Name = "PES_Combo_PopEltern"
        PES_Combo_PopEltern.Size = New Size(123, 23)
        PES_Combo_PopEltern.TabIndex = 7
        ' 
        ' PES_Combo_PopStrategie
        ' 
        PES_Combo_PopStrategie.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Combo_PopStrategie.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES_Pop, "PopStrategie", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Combo_PopStrategie.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_PopStrategie.Location = New Point(105, 130)
        PES_Combo_PopStrategie.Name = "PES_Combo_PopStrategie"
        PES_Combo_PopStrategie.Size = New Size(123, 23)
        PES_Combo_PopStrategie.TabIndex = 9
        ' 
        ' PES_Combo_PopPenalty
        ' 
        PES_Combo_PopPenalty.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PES_Combo_PopPenalty.DataBindings.Add(New Binding("SelectedItem", BindingSource_PES_Pop, "PopPenalty", True, DataSourceUpdateMode.OnPropertyChanged))
        PES_Combo_PopPenalty.DataSource = BindingSource_PES_PopPenaltyOptions
        PES_Combo_PopPenalty.DropDownStyle = ComboBoxStyle.DropDownList
        PES_Combo_PopPenalty.Location = New Point(105, 159)
        PES_Combo_PopPenalty.Name = "PES_Combo_PopPenalty"
        PES_Combo_PopPenalty.Size = New Size(123, 23)
        PES_Combo_PopPenalty.TabIndex = 11
        ' 
        ' BindingSource_PES_PopPenaltyOptions
        ' 
        BindingSource_PES_PopPenaltyOptions.DataMember = "PopPenaltyOptions"
        BindingSource_PES_PopPenaltyOptions.DataSource = BindingSource_PES
        ' 
        ' TabPage_HookeJeeves
        ' 
        TabPage_HookeJeeves.AutoScroll = True
        TabPage_HookeJeeves.BackColor = Color.Transparent
        TabPage_HookeJeeves.Controls.Add(Label3)
        TabPage_HookeJeeves.Controls.Add(HJ_Numeric_DeltaFinish)
        TabPage_HookeJeeves.Controls.Add(Label1)
        TabPage_HookeJeeves.Controls.Add(HJ_Numeric_DeltaStart)
        TabPage_HookeJeeves.Controls.Add(HJ_CheckBox_DNVektor)
        TabPage_HookeJeeves.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TabPage_HookeJeeves.Location = New Point(4, 24)
        TabPage_HookeJeeves.Name = "TabPage_HookeJeeves"
        TabPage_HookeJeeves.Padding = New Padding(3)
        TabPage_HookeJeeves.Size = New Size(257, 626)
        TabPage_HookeJeeves.TabIndex = 2
        TabPage_HookeJeeves.Text = "Hooke&Jeeves"
        TabPage_HookeJeeves.UseVisualStyleBackColor = True
        ' 
        ' HJ_Numeric_DeltaFinish
        ' 
        HJ_Numeric_DeltaFinish.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        HJ_Numeric_DeltaFinish.DataBindings.Add(New Binding("Value", BindingSource_HookeJeeves, "DnFinish", True, DataSourceUpdateMode.OnPropertyChanged))
        HJ_Numeric_DeltaFinish.DecimalPlaces = 5
        HJ_Numeric_DeltaFinish.Increment = New Decimal(New Integer() {1, 0, 0, 327680})
        HJ_Numeric_DeltaFinish.Location = New Point(186, 41)
        HJ_Numeric_DeltaFinish.Maximum = New Decimal(New Integer() {1, 0, 0, 0})
        HJ_Numeric_DeltaFinish.Minimum = New Decimal(New Integer() {1, 0, 0, 327680})
        HJ_Numeric_DeltaFinish.Name = "HJ_Numeric_DeltaFinish"
        HJ_Numeric_DeltaFinish.Size = New Size(65, 20)
        HJ_Numeric_DeltaFinish.TabIndex = 1
        HJ_Numeric_DeltaFinish.TextAlign = HorizontalAlignment.Right
        HJ_Numeric_DeltaFinish.Value = New Decimal(New Integer() {1, 0, 0, 262144})
        ' 
        ' BindingSource_HookeJeeves
        ' 
        BindingSource_HookeJeeves.DataSource = GetType(Common.Settings_HookeJeeves)
        ' 
        ' HJ_Numeric_DeltaStart
        ' 
        HJ_Numeric_DeltaStart.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        HJ_Numeric_DeltaStart.DataBindings.Add(New Binding("Value", BindingSource_HookeJeeves, "DnStart", True, DataSourceUpdateMode.OnPropertyChanged))
        HJ_Numeric_DeltaStart.DecimalPlaces = 2
        HJ_Numeric_DeltaStart.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        HJ_Numeric_DeltaStart.Location = New Point(186, 11)
        HJ_Numeric_DeltaStart.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        HJ_Numeric_DeltaStart.Minimum = New Decimal(New Integer() {1, 0, 0, 131072})
        HJ_Numeric_DeltaStart.Name = "HJ_Numeric_DeltaStart"
        HJ_Numeric_DeltaStart.Size = New Size(65, 20)
        HJ_Numeric_DeltaStart.TabIndex = 0
        HJ_Numeric_DeltaStart.TextAlign = HorizontalAlignment.Right
        HJ_Numeric_DeltaStart.Value = New Decimal(New Integer() {1, 0, 0, 65536})
        ' 
        ' HJ_CheckBox_DNVektor
        ' 
        HJ_CheckBox_DNVektor.AutoSize = True
        HJ_CheckBox_DNVektor.DataBindings.Add(New Binding("Checked", BindingSource_HookeJeeves, "Is_DnVektor", True, DataSourceUpdateMode.OnPropertyChanged))
        HJ_CheckBox_DNVektor.Enabled = False
        HJ_CheckBox_DNVektor.Location = New Point(15, 76)
        HJ_CheckBox_DNVektor.Name = "HJ_CheckBox_DNVektor"
        HJ_CheckBox_DNVektor.Size = New Size(133, 17)
        HJ_CheckBox_DNVektor.TabIndex = 2
        HJ_CheckBox_DNVektor.Text = "mit Schrittweitenvektor"
        ' 
        ' TabPage_MetaEvo
        ' 
        TabPage_MetaEvo.AutoScroll = True
        TabPage_MetaEvo.BackColor = Color.Transparent
        TabPage_MetaEvo.Controls.Add(GroupBox_MetaEvo_TransferOptions)
        TabPage_MetaEvo.Controls.Add(GroupBox_MetaEvo_LocalOptions)
        TabPage_MetaEvo.Controls.Add(Label18)
        TabPage_MetaEvo.Controls.Add(MetaEvo_Combo_OpMode)
        TabPage_MetaEvo.Controls.Add(GroupBox_MetaEvo_MySQLOptions)
        TabPage_MetaEvo.Controls.Add(Label_Meta5)
        TabPage_MetaEvo.Controls.Add(GroupBox_MetaEvo_BasicOptions)
        TabPage_MetaEvo.Controls.Add(MetaEvo_Combo_Role)
        TabPage_MetaEvo.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TabPage_MetaEvo.Location = New Point(4, 24)
        TabPage_MetaEvo.Name = "TabPage_MetaEvo"
        TabPage_MetaEvo.Padding = New Padding(3)
        TabPage_MetaEvo.Size = New Size(257, 626)
        TabPage_MetaEvo.TabIndex = 3
        TabPage_MetaEvo.Text = "MetaEvo"
        TabPage_MetaEvo.UseVisualStyleBackColor = True
        ' 
        ' GroupBox_MetaEvo_TransferOptions
        ' 
        GroupBox_MetaEvo_TransferOptions.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_MetaEvo_TransferOptions.Controls.Add(Label19)
        GroupBox_MetaEvo_TransferOptions.Controls.Add(MetaEvo_Numeric_NumberResults)
        GroupBox_MetaEvo_TransferOptions.DataBindings.Add(New Binding("Enabled", BindingSource_MetaEvo, "TransferOptionsEnabled", True, DataSourceUpdateMode.Never))
        GroupBox_MetaEvo_TransferOptions.Location = New Point(6, 159)
        GroupBox_MetaEvo_TransferOptions.Name = "GroupBox_MetaEvo_TransferOptions"
        GroupBox_MetaEvo_TransferOptions.Size = New Size(245, 48)
        GroupBox_MetaEvo_TransferOptions.TabIndex = 54
        GroupBox_MetaEvo_TransferOptions.TabStop = False
        GroupBox_MetaEvo_TransferOptions.Text = "Transfer Options"
        ' 
        ' MetaEvo_Numeric_NumberResults
        ' 
        MetaEvo_Numeric_NumberResults.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        MetaEvo_Numeric_NumberResults.DataBindings.Add(New Binding("Value", BindingSource_MetaEvo, "NumberResults", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_Numeric_NumberResults.Location = New Point(186, 16)
        MetaEvo_Numeric_NumberResults.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        MetaEvo_Numeric_NumberResults.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        MetaEvo_Numeric_NumberResults.Name = "MetaEvo_Numeric_NumberResults"
        MetaEvo_Numeric_NumberResults.Size = New Size(53, 20)
        MetaEvo_Numeric_NumberResults.TabIndex = 56
        MetaEvo_Numeric_NumberResults.TextAlign = HorizontalAlignment.Right
        MetaEvo_Numeric_NumberResults.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' BindingSource_MetaEvo
        ' 
        BindingSource_MetaEvo.DataSource = GetType(Common.Settings_MetaEvo)
        ' 
        ' GroupBox_MetaEvo_LocalOptions
        ' 
        GroupBox_MetaEvo_LocalOptions.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_MetaEvo_LocalOptions.Controls.Add(Label4)
        GroupBox_MetaEvo_LocalOptions.Controls.Add(Label20)
        GroupBox_MetaEvo_LocalOptions.Controls.Add(MetaEvo_Numeric_HJStepsize)
        GroupBox_MetaEvo_LocalOptions.DataBindings.Add(New Binding("Enabled", BindingSource_MetaEvo, "LocalOptionsEnabled", True, DataSourceUpdateMode.Never))
        GroupBox_MetaEvo_LocalOptions.Enabled = False
        GroupBox_MetaEvo_LocalOptions.Location = New Point(6, 213)
        GroupBox_MetaEvo_LocalOptions.Name = "GroupBox_MetaEvo_LocalOptions"
        GroupBox_MetaEvo_LocalOptions.Size = New Size(245, 40)
        GroupBox_MetaEvo_LocalOptions.TabIndex = 53
        GroupBox_MetaEvo_LocalOptions.TabStop = False
        GroupBox_MetaEvo_LocalOptions.Text = "Local Options"
        ' 
        ' MetaEvo_Numeric_HJStepsize
        ' 
        MetaEvo_Numeric_HJStepsize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        MetaEvo_Numeric_HJStepsize.DataBindings.Add(New Binding("Value", BindingSource_MetaEvo, "HJStepsize", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_Numeric_HJStepsize.Location = New Point(186, 14)
        MetaEvo_Numeric_HJStepsize.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        MetaEvo_Numeric_HJStepsize.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        MetaEvo_Numeric_HJStepsize.Name = "MetaEvo_Numeric_HJStepsize"
        MetaEvo_Numeric_HJStepsize.Size = New Size(53, 20)
        MetaEvo_Numeric_HJStepsize.TabIndex = 50
        MetaEvo_Numeric_HJStepsize.TextAlign = HorizontalAlignment.Right
        MetaEvo_Numeric_HJStepsize.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' MetaEvo_Combo_OpMode
        ' 
        MetaEvo_Combo_OpMode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        MetaEvo_Combo_OpMode.DataBindings.Add(New Binding("SelectedItem", BindingSource_MetaEvo, "OpMode", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_Combo_OpMode.DataBindings.Add(New Binding("Enabled", BindingSource_MetaEvo, "OpModeEnabled", True, DataSourceUpdateMode.Never))
        MetaEvo_Combo_OpMode.DropDownStyle = ComboBoxStyle.DropDownList
        MetaEvo_Combo_OpMode.FormattingEnabled = True
        MetaEvo_Combo_OpMode.Items.AddRange(New Object() {"Local Optimizer", "Global Optimizer", "Both"})
        MetaEvo_Combo_OpMode.Location = New Point(145, 43)
        MetaEvo_Combo_OpMode.Name = "MetaEvo_Combo_OpMode"
        MetaEvo_Combo_OpMode.Size = New Size(106, 21)
        MetaEvo_Combo_OpMode.TabIndex = 53
        ' 
        ' GroupBox_MetaEvo_MySQLOptions
        ' 
        GroupBox_MetaEvo_MySQLOptions.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(MetaEvo_TextBox_MySQL_DB)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(Label16)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(MetaEvo_TextBox_MySQL_Password)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(MetaEvo_TextBox_MySQL_User)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(MetaEvo_TextBox_MySQL_Host)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(Label13)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(Label14)
        GroupBox_MetaEvo_MySQLOptions.Controls.Add(Label15)
        GroupBox_MetaEvo_MySQLOptions.DataBindings.Add(New Binding("Enabled", BindingSource_MetaEvo, "MysqlOptionsEnabled", True, DataSourceUpdateMode.Never))
        GroupBox_MetaEvo_MySQLOptions.Enabled = False
        GroupBox_MetaEvo_MySQLOptions.Location = New Point(6, 259)
        GroupBox_MetaEvo_MySQLOptions.Name = "GroupBox_MetaEvo_MySQLOptions"
        GroupBox_MetaEvo_MySQLOptions.Size = New Size(245, 125)
        GroupBox_MetaEvo_MySQLOptions.TabIndex = 52
        GroupBox_MetaEvo_MySQLOptions.TabStop = False
        GroupBox_MetaEvo_MySQLOptions.Text = "MySQL Options"
        ' 
        ' MetaEvo_TextBox_MySQL_DB
        ' 
        MetaEvo_TextBox_MySQL_DB.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        MetaEvo_TextBox_MySQL_DB.DataBindings.Add(New Binding("Text", BindingSource_MetaEvo, "MySQL_Database", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_TextBox_MySQL_DB.Location = New Point(139, 45)
        MetaEvo_TextBox_MySQL_DB.Name = "MetaEvo_TextBox_MySQL_DB"
        MetaEvo_TextBox_MySQL_DB.Size = New Size(100, 20)
        MetaEvo_TextBox_MySQL_DB.TabIndex = 56
        ' 
        ' MetaEvo_TextBox_MySQL_Password
        ' 
        MetaEvo_TextBox_MySQL_Password.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        MetaEvo_TextBox_MySQL_Password.DataBindings.Add(New Binding("Text", BindingSource_MetaEvo, "MySQL_Password", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_TextBox_MySQL_Password.Location = New Point(139, 97)
        MetaEvo_TextBox_MySQL_Password.Name = "MetaEvo_TextBox_MySQL_Password"
        MetaEvo_TextBox_MySQL_Password.Size = New Size(100, 20)
        MetaEvo_TextBox_MySQL_Password.TabIndex = 54
        MetaEvo_TextBox_MySQL_Password.UseSystemPasswordChar = True
        ' 
        ' MetaEvo_TextBox_MySQL_User
        ' 
        MetaEvo_TextBox_MySQL_User.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        MetaEvo_TextBox_MySQL_User.DataBindings.Add(New Binding("Text", BindingSource_MetaEvo, "MySQL_User", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_TextBox_MySQL_User.Location = New Point(139, 71)
        MetaEvo_TextBox_MySQL_User.Name = "MetaEvo_TextBox_MySQL_User"
        MetaEvo_TextBox_MySQL_User.Size = New Size(100, 20)
        MetaEvo_TextBox_MySQL_User.TabIndex = 53
        ' 
        ' MetaEvo_TextBox_MySQL_Host
        ' 
        MetaEvo_TextBox_MySQL_Host.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        MetaEvo_TextBox_MySQL_Host.DataBindings.Add(New Binding("Text", BindingSource_MetaEvo, "MySQL_Host", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_TextBox_MySQL_Host.Location = New Point(139, 19)
        MetaEvo_TextBox_MySQL_Host.Name = "MetaEvo_TextBox_MySQL_Host"
        MetaEvo_TextBox_MySQL_Host.Size = New Size(100, 20)
        MetaEvo_TextBox_MySQL_Host.TabIndex = 52
        ' 
        ' GroupBox_MetaEvo_BasicOptions
        ' 
        GroupBox_MetaEvo_BasicOptions.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_MetaEvo_BasicOptions.Controls.Add(Label_Meta10)
        GroupBox_MetaEvo_BasicOptions.Controls.Add(MetaEvo_Numeric_PopulationSize)
        GroupBox_MetaEvo_BasicOptions.Controls.Add(Label_Meta11)
        GroupBox_MetaEvo_BasicOptions.Controls.Add(MetaEvo_Numeric_Numbergenerations)
        GroupBox_MetaEvo_BasicOptions.DataBindings.Add(New Binding("Enabled", BindingSource_MetaEvo, "GlobalOptionsEnabled", True, DataSourceUpdateMode.Never))
        GroupBox_MetaEvo_BasicOptions.Enabled = False
        GroupBox_MetaEvo_BasicOptions.Location = New Point(6, 70)
        GroupBox_MetaEvo_BasicOptions.Name = "GroupBox_MetaEvo_BasicOptions"
        GroupBox_MetaEvo_BasicOptions.Size = New Size(245, 83)
        GroupBox_MetaEvo_BasicOptions.TabIndex = 36
        GroupBox_MetaEvo_BasicOptions.TabStop = False
        GroupBox_MetaEvo_BasicOptions.Text = "Global Options"
        ' 
        ' MetaEvo_Numeric_PopulationSize
        ' 
        MetaEvo_Numeric_PopulationSize.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        MetaEvo_Numeric_PopulationSize.DataBindings.Add(New Binding("Value", BindingSource_MetaEvo, "PopulationSize", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_Numeric_PopulationSize.Location = New Point(186, 19)
        MetaEvo_Numeric_PopulationSize.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        MetaEvo_Numeric_PopulationSize.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        MetaEvo_Numeric_PopulationSize.Name = "MetaEvo_Numeric_PopulationSize"
        MetaEvo_Numeric_PopulationSize.Size = New Size(53, 20)
        MetaEvo_Numeric_PopulationSize.TabIndex = 50
        MetaEvo_Numeric_PopulationSize.TextAlign = HorizontalAlignment.Right
        MetaEvo_Numeric_PopulationSize.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' MetaEvo_Numeric_Numbergenerations
        ' 
        MetaEvo_Numeric_Numbergenerations.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        MetaEvo_Numeric_Numbergenerations.DataBindings.Add(New Binding("Value", BindingSource_MetaEvo, "NumberGenerations", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_Numeric_Numbergenerations.Location = New Point(186, 54)
        MetaEvo_Numeric_Numbergenerations.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        MetaEvo_Numeric_Numbergenerations.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        MetaEvo_Numeric_Numbergenerations.Name = "MetaEvo_Numeric_Numbergenerations"
        MetaEvo_Numeric_Numbergenerations.Size = New Size(53, 20)
        MetaEvo_Numeric_Numbergenerations.TabIndex = 34
        MetaEvo_Numeric_Numbergenerations.TextAlign = HorizontalAlignment.Right
        MetaEvo_Numeric_Numbergenerations.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' MetaEvo_Combo_Role
        ' 
        MetaEvo_Combo_Role.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        MetaEvo_Combo_Role.DataBindings.Add(New Binding("SelectedItem", BindingSource_MetaEvo, "Role", True, DataSourceUpdateMode.OnPropertyChanged))
        MetaEvo_Combo_Role.DropDownStyle = ComboBoxStyle.DropDownList
        MetaEvo_Combo_Role.FormattingEnabled = True
        MetaEvo_Combo_Role.Items.AddRange(New Object() {"Single PC", "Network Server", "Network Client"})
        MetaEvo_Combo_Role.Location = New Point(145, 16)
        MetaEvo_Combo_Role.Name = "MetaEvo_Combo_Role"
        MetaEvo_Combo_Role.Size = New Size(106, 21)
        MetaEvo_Combo_Role.TabIndex = 0
        ' 
        ' TabPage_DDS
        ' 
        TabPage_DDS.AutoScroll = True
        TabPage_DDS.Controls.Add(DDS_CheckBox_RandomStartparameters)
        TabPage_DDS.Controls.Add(Label11)
        TabPage_DDS.Controls.Add(DDS_Numeric_maxiter)
        TabPage_DDS.Controls.Add(Label10)
        TabPage_DDS.Controls.Add(DDS_Numeric_r_val)
        TabPage_DDS.Controls.Add(Label5)
        TabPage_DDS.Location = New Point(4, 24)
        TabPage_DDS.Name = "TabPage_DDS"
        TabPage_DDS.Padding = New Padding(3)
        TabPage_DDS.Size = New Size(257, 626)
        TabPage_DDS.TabIndex = 4
        TabPage_DDS.Text = "DDS"
        TabPage_DDS.UseVisualStyleBackColor = True
        ' 
        ' DDS_CheckBox_RandomStartparameters
        ' 
        DDS_CheckBox_RandomStartparameters.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        DDS_CheckBox_RandomStartparameters.AutoSize = True
        DDS_CheckBox_RandomStartparameters.Checked = True
        DDS_CheckBox_RandomStartparameters.CheckState = CheckState.Checked
        DDS_CheckBox_RandomStartparameters.DataBindings.Add(New Binding("Checked", BindingSource_DDS, "RandomStartparameters", True, DataSourceUpdateMode.OnPropertyChanged))
        DDS_CheckBox_RandomStartparameters.Location = New Point(236, 70)
        DDS_CheckBox_RandomStartparameters.Name = "DDS_CheckBox_RandomStartparameters"
        DDS_CheckBox_RandomStartparameters.Size = New Size(15, 14)
        DDS_CheckBox_RandomStartparameters.TabIndex = 5
        DDS_CheckBox_RandomStartparameters.UseVisualStyleBackColor = True
        ' 
        ' BindingSource_DDS
        ' 
        BindingSource_DDS.DataSource = GetType(Common.Settings_DDS)
        ' 
        ' DDS_Numeric_maxiter
        ' 
        DDS_Numeric_maxiter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        DDS_Numeric_maxiter.DataBindings.Add(New Binding("Value", BindingSource_DDS, "MaxIter", True, DataSourceUpdateMode.OnPropertyChanged))
        DDS_Numeric_maxiter.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        DDS_Numeric_maxiter.Location = New Point(196, 41)
        DDS_Numeric_maxiter.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        DDS_Numeric_maxiter.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        DDS_Numeric_maxiter.Name = "DDS_Numeric_maxiter"
        DDS_Numeric_maxiter.Size = New Size(55, 23)
        DDS_Numeric_maxiter.TabIndex = 3
        DDS_Numeric_maxiter.Value = New Decimal(New Integer() {100, 0, 0, 0})
        ' 
        ' DDS_Numeric_r_val
        ' 
        DDS_Numeric_r_val.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        DDS_Numeric_r_val.DataBindings.Add(New Binding("Value", BindingSource_DDS, "R_val", True, DataSourceUpdateMode.OnPropertyChanged))
        DDS_Numeric_r_val.DecimalPlaces = 3
        DDS_Numeric_r_val.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DDS_Numeric_r_val.Increment = New Decimal(New Integer() {25, 0, 0, 196608})
        DDS_Numeric_r_val.Location = New Point(196, 15)
        DDS_Numeric_r_val.Maximum = New Decimal(New Integer() {10, 0, 0, 65536})
        DDS_Numeric_r_val.Name = "DDS_Numeric_r_val"
        DDS_Numeric_r_val.Size = New Size(55, 20)
        DDS_Numeric_r_val.TabIndex = 1
        DDS_Numeric_r_val.Value = New Decimal(New Integer() {2, 0, 0, 65536})
        ' 
        ' TabPage_SensiPlot
        ' 
        TabPage_SensiPlot.AutoScroll = True
        TabPage_SensiPlot.Controls.Add(SensiPlot_Label_NumCombinations)
        TabPage_SensiPlot.Controls.Add(SensiPlot_CheckBox_SaveResults)
        TabPage_SensiPlot.Controls.Add(SensiPlot_CheckBox_wave)
        TabPage_SensiPlot.Controls.Add(SensiPlot_Label_NumSteps)
        TabPage_SensiPlot.Controls.Add(SensiPlot_NumericUpDown_NumSteps)
        TabPage_SensiPlot.Controls.Add(SensiPlot_GroupBox_Modus)
        TabPage_SensiPlot.Controls.Add(SensiPlot_Label_Objectives)
        TabPage_SensiPlot.Controls.Add(SensiPlot_ListBox_Objectives)
        TabPage_SensiPlot.Controls.Add(SensiPlot_Label_OptParameter)
        TabPage_SensiPlot.Controls.Add(SensiPlot_ListBox_OptParameter)
        TabPage_SensiPlot.Location = New Point(4, 24)
        TabPage_SensiPlot.Margin = New Padding(0)
        TabPage_SensiPlot.Name = "TabPage_SensiPlot"
        TabPage_SensiPlot.Size = New Size(257, 626)
        TabPage_SensiPlot.TabIndex = 5
        TabPage_SensiPlot.Text = "SensiPlot"
        TabPage_SensiPlot.UseVisualStyleBackColor = True
        ' 
        ' SensiPlot_Label_NumCombinations
        ' 
        SensiPlot_Label_NumCombinations.AutoSize = True
        SensiPlot_Label_NumCombinations.ForeColor = SystemColors.ControlDarkDark
        SensiPlot_Label_NumCombinations.Location = New Point(3, 465)
        SensiPlot_Label_NumCombinations.Name = "SensiPlot_Label_NumCombinations"
        SensiPlot_Label_NumCombinations.Size = New Size(147, 15)
        SensiPlot_Label_NumCombinations.TabIndex = 17
        SensiPlot_Label_NumCombinations.Text = "X parameter combinations"
        ' 
        ' SensiPlot_CheckBox_SaveResults
        ' 
        SensiPlot_CheckBox_SaveResults.AutoSize = True
        SensiPlot_CheckBox_SaveResults.DataBindings.Add(New Binding("Checked", BindingSource_Sensiplot, "Save_Results", True))
        SensiPlot_CheckBox_SaveResults.Location = New Point(6, 507)
        SensiPlot_CheckBox_SaveResults.Name = "SensiPlot_CheckBox_SaveResults"
        SensiPlot_CheckBox_SaveResults.Size = New Size(151, 19)
        SensiPlot_CheckBox_SaveResults.TabIndex = 16
        SensiPlot_CheckBox_SaveResults.Text = "Save individual datasets"
        ToolTip1.SetToolTip(SensiPlot_CheckBox_SaveResults, "If activated, simulations are carried out in subfolders named ""sensiplot_XXXX""")
        SensiPlot_CheckBox_SaveResults.UseVisualStyleBackColor = True
        ' 
        ' BindingSource_Sensiplot
        ' 
        BindingSource_Sensiplot.DataSource = GetType(Common.Settings_Sensiplot)
        ' 
        ' SensiPlot_CheckBox_wave
        ' 
        SensiPlot_CheckBox_wave.AutoSize = True
        SensiPlot_CheckBox_wave.DataBindings.Add(New Binding("Checked", BindingSource_Sensiplot, "Show_Wave", True, DataSourceUpdateMode.OnPropertyChanged))
        SensiPlot_CheckBox_wave.Location = New Point(6, 484)
        SensiPlot_CheckBox_wave.Name = "SensiPlot_CheckBox_wave"
        SensiPlot_CheckBox_wave.Size = New Size(159, 19)
        SensiPlot_CheckBox_wave.TabIndex = 15
        SensiPlot_CheckBox_wave.Text = "Show time series in Wave"
        ToolTip1.SetToolTip(SensiPlot_CheckBox_wave, "Show the hydrographs of all simulation results in BlueM.Wave after the sensitivity analysis has completed")
        SensiPlot_CheckBox_wave.UseVisualStyleBackColor = True
        ' 
        ' SensiPlot_Label_NumSteps
        ' 
        SensiPlot_Label_NumSteps.AutoSize = True
        SensiPlot_Label_NumSteps.Location = New Point(3, 444)
        SensiPlot_Label_NumSteps.Name = "SensiPlot_Label_NumSteps"
        SensiPlot_Label_NumSteps.Size = New Size(73, 15)
        SensiPlot_Label_NumSteps.TabIndex = 14
        SensiPlot_Label_NumSteps.Text = "No. of steps:"
        ' 
        ' SensiPlot_NumericUpDown_NumSteps
        ' 
        SensiPlot_NumericUpDown_NumSteps.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        SensiPlot_NumericUpDown_NumSteps.DataBindings.Add(New Binding("Value", BindingSource_Sensiplot, "Num_Steps", True, DataSourceUpdateMode.OnPropertyChanged))
        SensiPlot_NumericUpDown_NumSteps.Location = New Point(175, 442)
        SensiPlot_NumericUpDown_NumSteps.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        SensiPlot_NumericUpDown_NumSteps.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        SensiPlot_NumericUpDown_NumSteps.Name = "SensiPlot_NumericUpDown_NumSteps"
        SensiPlot_NumericUpDown_NumSteps.Size = New Size(71, 23)
        SensiPlot_NumericUpDown_NumSteps.TabIndex = 13
        SensiPlot_NumericUpDown_NumSteps.TextAlign = HorizontalAlignment.Right
        SensiPlot_NumericUpDown_NumSteps.Value = New Decimal(New Integer() {10, 0, 0, 0})
        ' 
        ' SensiPlot_GroupBox_Modus
        ' 
        SensiPlot_GroupBox_Modus.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SensiPlot_GroupBox_Modus.Controls.Add(SensiPlot_RadioButton_ModeLatinHypercube)
        SensiPlot_GroupBox_Modus.Controls.Add(SensiPlot_RadioButton_ModeEvenDistribution)
        SensiPlot_GroupBox_Modus.Controls.Add(SensiPlot_RadioButton_ModeRandom)
        SensiPlot_GroupBox_Modus.Location = New Point(3, 344)
        SensiPlot_GroupBox_Modus.Name = "SensiPlot_GroupBox_Modus"
        SensiPlot_GroupBox_Modus.Size = New Size(243, 92)
        SensiPlot_GroupBox_Modus.TabIndex = 12
        SensiPlot_GroupBox_Modus.TabStop = False
        SensiPlot_GroupBox_Modus.Text = "Mode"
        ' 
        ' SensiPlot_RadioButton_ModeLatinHypercube
        ' 
        SensiPlot_RadioButton_ModeLatinHypercube.AutoSize = True
        SensiPlot_RadioButton_ModeLatinHypercube.DataBindings.Add(New Binding("Checked", BindingSource_Sensiplot, "ModeLatinHypercube", True))
        SensiPlot_RadioButton_ModeLatinHypercube.Location = New Point(9, 65)
        SensiPlot_RadioButton_ModeLatinHypercube.Name = "SensiPlot_RadioButton_ModeLatinHypercube"
        SensiPlot_RadioButton_ModeLatinHypercube.Size = New Size(165, 19)
        SensiPlot_RadioButton_ModeLatinHypercube.TabIndex = 11
        SensiPlot_RadioButton_ModeLatinHypercube.Text = "Latin Hypercube Sampling"
        SensiPlot_RadioButton_ModeLatinHypercube.UseVisualStyleBackColor = True
        ' 
        ' SensiPlot_RadioButton_ModeEvenDistribution
        ' 
        SensiPlot_RadioButton_ModeEvenDistribution.AutoSize = True
        SensiPlot_RadioButton_ModeEvenDistribution.Checked = True
        SensiPlot_RadioButton_ModeEvenDistribution.DataBindings.Add(New Binding("Checked", BindingSource_Sensiplot, "ModeEvenDistribution", True))
        SensiPlot_RadioButton_ModeEvenDistribution.Location = New Point(9, 42)
        SensiPlot_RadioButton_ModeEvenDistribution.Name = "SensiPlot_RadioButton_ModeEvenDistribution"
        SensiPlot_RadioButton_ModeEvenDistribution.Size = New Size(119, 19)
        SensiPlot_RadioButton_ModeEvenDistribution.TabIndex = 10
        SensiPlot_RadioButton_ModeEvenDistribution.TabStop = True
        SensiPlot_RadioButton_ModeEvenDistribution.Text = "Evenly distributed"
        SensiPlot_RadioButton_ModeEvenDistribution.UseVisualStyleBackColor = True
        ' 
        ' SensiPlot_RadioButton_ModeRandom
        ' 
        SensiPlot_RadioButton_ModeRandom.AutoSize = True
        SensiPlot_RadioButton_ModeRandom.DataBindings.Add(New Binding("Checked", BindingSource_Sensiplot, "ModeRandomDistribution", True))
        SensiPlot_RadioButton_ModeRandom.Location = New Point(9, 19)
        SensiPlot_RadioButton_ModeRandom.Name = "SensiPlot_RadioButton_ModeRandom"
        SensiPlot_RadioButton_ModeRandom.Size = New Size(139, 19)
        SensiPlot_RadioButton_ModeRandom.TabIndex = 9
        SensiPlot_RadioButton_ModeRandom.Text = "Randomly distributed"
        SensiPlot_RadioButton_ModeRandom.UseVisualStyleBackColor = True
        ' 
        ' SensiPlot_Label_Objectives
        ' 
        SensiPlot_Label_Objectives.AutoSize = True
        SensiPlot_Label_Objectives.Location = New Point(3, 175)
        SensiPlot_Label_Objectives.Name = "SensiPlot_Label_Objectives"
        SensiPlot_Label_Objectives.Size = New Size(243, 15)
        SensiPlot_Label_Objectives.TabIndex = 6
        SensiPlot_Label_Objectives.Text = "Objective function to show in main diagram:"
        ' 
        ' SensiPlot_ListBox_Objectives
        ' 
        SensiPlot_ListBox_Objectives.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SensiPlot_ListBox_Objectives.FormattingEnabled = True
        SensiPlot_ListBox_Objectives.Location = New Point(3, 191)
        SensiPlot_ListBox_Objectives.Name = "SensiPlot_ListBox_Objectives"
        SensiPlot_ListBox_Objectives.Size = New Size(243, 139)
        SensiPlot_ListBox_Objectives.TabIndex = 5
        ' 
        ' SensiPlot_Label_OptParameter
        ' 
        SensiPlot_Label_OptParameter.AutoSize = True
        SensiPlot_Label_OptParameter.Location = New Point(2, 9)
        SensiPlot_Label_OptParameter.Name = "SensiPlot_Label_OptParameter"
        SensiPlot_Label_OptParameter.Size = New Size(180, 15)
        SensiPlot_Label_OptParameter.TabIndex = 4
        SensiPlot_Label_OptParameter.Text = "Optimization parameters to vary:"
        ' 
        ' SensiPlot_ListBox_OptParameter
        ' 
        SensiPlot_ListBox_OptParameter.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        SensiPlot_ListBox_OptParameter.Location = New Point(3, 25)
        SensiPlot_ListBox_OptParameter.Name = "SensiPlot_ListBox_OptParameter"
        SensiPlot_ListBox_OptParameter.SelectionMode = SelectionMode.MultiExtended
        SensiPlot_ListBox_OptParameter.Size = New Size(243, 139)
        SensiPlot_ListBox_OptParameter.TabIndex = 3
        ' 
        ' TabPage_TSP
        ' 
        TabPage_TSP.AutoScroll = True
        TabPage_TSP.Controls.Add(TSP_ComboBox_prob_instance)
        TabPage_TSP.Controls.Add(TSP_Label_Instance)
        TabPage_TSP.Controls.Add(TSP_ComboBox_Mutationoperator)
        TabPage_TSP.Controls.Add(TSP_Label_Mutationoperator)
        TabPage_TSP.Controls.Add(TSP_Label_Reproductionoperator)
        TabPage_TSP.Controls.Add(TSP_ComboBox_Reproductionoperator)
        TabPage_TSP.Controls.Add(TSP_Numeric_n_generations)
        TabPage_TSP.Controls.Add(TSP_Label_n_generations)
        TabPage_TSP.Controls.Add(TSP_Numeric_n_children)
        TabPage_TSP.Controls.Add(TSP_Label_n_children)
        TabPage_TSP.Controls.Add(TSP_Numeric_n_parents)
        TabPage_TSP.Controls.Add(TSP_Label_n_parents)
        TabPage_TSP.Controls.Add(TSP_Numeric_n_cities)
        TabPage_TSP.Controls.Add(TSP_Label_n_cities)
        TabPage_TSP.Location = New Point(4, 24)
        TabPage_TSP.Name = "TabPage_TSP"
        TabPage_TSP.Padding = New Padding(3)
        TabPage_TSP.Size = New Size(257, 626)
        TabPage_TSP.TabIndex = 7
        TabPage_TSP.Text = "TSP"
        TabPage_TSP.UseVisualStyleBackColor = True
        ' 
        ' TSP_ComboBox_prob_instance
        ' 
        TSP_ComboBox_prob_instance.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_ComboBox_prob_instance.DataBindings.Add(New Binding("SelectedItem", BindingSource_TSP, "Problem", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_ComboBox_prob_instance.DropDownStyle = ComboBoxStyle.DropDownList
        TSP_ComboBox_prob_instance.FormattingEnabled = True
        TSP_ComboBox_prob_instance.Items.AddRange(New Object() {"Random", "Circle"})
        TSP_ComboBox_prob_instance.Location = New Point(141, 39)
        TSP_ComboBox_prob_instance.Name = "TSP_ComboBox_prob_instance"
        TSP_ComboBox_prob_instance.Size = New Size(110, 23)
        TSP_ComboBox_prob_instance.TabIndex = 57
        ' 
        ' BindingSource_TSP
        ' 
        BindingSource_TSP.DataSource = GetType(Common.Settings_TSP)
        ' 
        ' TSP_Label_Instance
        ' 
        TSP_Label_Instance.AutoSize = True
        TSP_Label_Instance.Location = New Point(10, 42)
        TSP_Label_Instance.Name = "TSP_Label_Instance"
        TSP_Label_Instance.Size = New Size(102, 15)
        TSP_Label_Instance.TabIndex = 56
        TSP_Label_Instance.Text = "Problem Instance:"
        ' 
        ' TSP_ComboBox_Mutationoperator
        ' 
        TSP_ComboBox_Mutationoperator.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_ComboBox_Mutationoperator.DataBindings.Add(New Binding("SelectedItem", BindingSource_TSP, "MutOperator", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_ComboBox_Mutationoperator.DropDownStyle = ComboBoxStyle.DropDownList
        TSP_ComboBox_Mutationoperator.FormattingEnabled = True
        TSP_ComboBox_Mutationoperator.Items.AddRange(New Object() {"Local Optimizer", "Global Optimizer", "Both"})
        TSP_ComboBox_Mutationoperator.Location = New Point(117, 189)
        TSP_ComboBox_Mutationoperator.Name = "TSP_ComboBox_Mutationoperator"
        TSP_ComboBox_Mutationoperator.Size = New Size(134, 23)
        TSP_ComboBox_Mutationoperator.TabIndex = 57
        ' 
        ' TSP_Label_Mutationoperator
        ' 
        TSP_Label_Mutationoperator.AutoSize = True
        TSP_Label_Mutationoperator.Location = New Point(10, 192)
        TSP_Label_Mutationoperator.Name = "TSP_Label_Mutationoperator"
        TSP_Label_Mutationoperator.Size = New Size(78, 15)
        TSP_Label_Mutationoperator.TabIndex = 56
        TSP_Label_Mutationoperator.Text = "MutationOp.:"
        ' 
        ' TSP_Label_Reproductionoperator
        ' 
        TSP_Label_Reproductionoperator.AutoSize = True
        TSP_Label_Reproductionoperator.Location = New Point(10, 165)
        TSP_Label_Reproductionoperator.Name = "TSP_Label_Reproductionoperator"
        TSP_Label_Reproductionoperator.Size = New Size(67, 15)
        TSP_Label_Reproductionoperator.TabIndex = 55
        TSP_Label_Reproductionoperator.Text = "ReprodOp.:"
        ' 
        ' TSP_ComboBox_Reproductionoperator
        ' 
        TSP_ComboBox_Reproductionoperator.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_ComboBox_Reproductionoperator.DataBindings.Add(New Binding("SelectedItem", BindingSource_TSP, "ReprodOperator", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_ComboBox_Reproductionoperator.DropDownStyle = ComboBoxStyle.DropDownList
        TSP_ComboBox_Reproductionoperator.FormattingEnabled = True
        TSP_ComboBox_Reproductionoperator.Items.AddRange(New Object() {"PMX", "OX"})
        TSP_ComboBox_Reproductionoperator.Location = New Point(117, 162)
        TSP_ComboBox_Reproductionoperator.Name = "TSP_ComboBox_Reproductionoperator"
        TSP_ComboBox_Reproductionoperator.Size = New Size(134, 23)
        TSP_ComboBox_Reproductionoperator.TabIndex = 54
        ' 
        ' TSP_Numeric_n_generations
        ' 
        TSP_Numeric_n_generations.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_Numeric_n_generations.DataBindings.Add(New Binding("Value", BindingSource_TSP, "N_Gen", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_Numeric_n_generations.Location = New Point(161, 136)
        TSP_Numeric_n_generations.Maximum = New Decimal(New Integer() {-1981284353, -1966660860, 0, 0})
        TSP_Numeric_n_generations.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        TSP_Numeric_n_generations.Name = "TSP_Numeric_n_generations"
        TSP_Numeric_n_generations.Size = New Size(90, 23)
        TSP_Numeric_n_generations.TabIndex = 11
        TSP_Numeric_n_generations.TextAlign = HorizontalAlignment.Right
        TSP_Numeric_n_generations.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' TSP_Label_n_generations
        ' 
        TSP_Label_n_generations.AutoSize = True
        TSP_Label_n_generations.Location = New Point(10, 138)
        TSP_Label_n_generations.Name = "TSP_Label_n_generations"
        TSP_Label_n_generations.Size = New Size(109, 15)
        TSP_Label_n_generations.TabIndex = 10
        TSP_Label_n_generations.Text = "No. of Generations:"
        ' 
        ' TSP_Numeric_n_children
        ' 
        TSP_Numeric_n_children.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_Numeric_n_children.DataBindings.Add(New Binding("Value", BindingSource_TSP, "N_Children", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_Numeric_n_children.Location = New Point(161, 110)
        TSP_Numeric_n_children.Maximum = New Decimal(New Integer() {-727379968, 232, 0, 0})
        TSP_Numeric_n_children.Minimum = New Decimal(New Integer() {7, 0, 0, 0})
        TSP_Numeric_n_children.Name = "TSP_Numeric_n_children"
        TSP_Numeric_n_children.Size = New Size(90, 23)
        TSP_Numeric_n_children.TabIndex = 9
        TSP_Numeric_n_children.TextAlign = HorizontalAlignment.Right
        TSP_Numeric_n_children.Value = New Decimal(New Integer() {7, 0, 0, 0})
        ' 
        ' TSP_Label_n_children
        ' 
        TSP_Label_n_children.AutoSize = True
        TSP_Label_n_children.Location = New Point(10, 112)
        TSP_Label_n_children.Name = "TSP_Label_n_children"
        TSP_Label_n_children.Size = New Size(91, 15)
        TSP_Label_n_children.TabIndex = 8
        TSP_Label_n_children.Text = "No. of Children:"
        ' 
        ' TSP_Numeric_n_parents
        ' 
        TSP_Numeric_n_parents.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_Numeric_n_parents.DataBindings.Add(New Binding("Value", BindingSource_TSP, "N_Parents", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_Numeric_n_parents.Location = New Point(161, 84)
        TSP_Numeric_n_parents.Maximum = New Decimal(New Integer() {1410065408, 2, 0, 0})
        TSP_Numeric_n_parents.Minimum = New Decimal(New Integer() {3, 0, 0, 0})
        TSP_Numeric_n_parents.Name = "TSP_Numeric_n_parents"
        TSP_Numeric_n_parents.Size = New Size(90, 23)
        TSP_Numeric_n_parents.TabIndex = 7
        TSP_Numeric_n_parents.TextAlign = HorizontalAlignment.Right
        TSP_Numeric_n_parents.Value = New Decimal(New Integer() {3, 0, 0, 0})
        ' 
        ' TSP_Label_n_parents
        ' 
        TSP_Label_n_parents.AutoSize = True
        TSP_Label_n_parents.Location = New Point(10, 86)
        TSP_Label_n_parents.Name = "TSP_Label_n_parents"
        TSP_Label_n_parents.Size = New Size(85, 15)
        TSP_Label_n_parents.TabIndex = 6
        TSP_Label_n_parents.Text = "No. of Parents:"
        ' 
        ' TSP_Numeric_n_cities
        ' 
        TSP_Numeric_n_cities.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TSP_Numeric_n_cities.DataBindings.Add(New Binding("Value", BindingSource_TSP, "N_Cities", True, DataSourceUpdateMode.OnPropertyChanged))
        TSP_Numeric_n_cities.Location = New Point(198, 13)
        TSP_Numeric_n_cities.Maximum = New Decimal(New Integer() {1215752192, 23, 0, 0})
        TSP_Numeric_n_cities.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        TSP_Numeric_n_cities.Name = "TSP_Numeric_n_cities"
        TSP_Numeric_n_cities.Size = New Size(53, 23)
        TSP_Numeric_n_cities.TabIndex = 5
        TSP_Numeric_n_cities.TextAlign = HorizontalAlignment.Right
        TSP_Numeric_n_cities.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' TSP_Label_n_cities
        ' 
        TSP_Label_n_cities.AutoSize = True
        TSP_Label_n_cities.Location = New Point(10, 15)
        TSP_Label_n_cities.Name = "TSP_Label_n_cities"
        TSP_Label_n_cities.Size = New Size(75, 15)
        TSP_Label_n_cities.TabIndex = 0
        TSP_Label_n_cities.Text = "No. of Cities:"
        ' 
        ' GroupBox_Einstellungen
        ' 
        GroupBox_Einstellungen.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        GroupBox_Einstellungen.Controls.Add(TabControl1)
        GroupBox_Einstellungen.Location = New Point(0, 0)
        GroupBox_Einstellungen.Name = "GroupBox_Einstellungen"
        GroupBox_Einstellungen.Size = New Size(270, 673)
        GroupBox_Einstellungen.TabIndex = 0
        GroupBox_Einstellungen.TabStop = False
        GroupBox_Einstellungen.Text = "Settings:"
        ' 
        ' EVO_Einstellungen
        ' 
        Controls.Add(GroupBox_Einstellungen)
        Name = "EVO_Einstellungen"
        Size = New Size(270, 713)
        GroupBox_Diagramm.ResumeLayout(False)
        CType(BindingSource_General, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        TabPage_General.ResumeLayout(False)
        GroupBox_Sim.ResumeLayout(False)
        GroupBox_Sim.PerformLayout()
        CType(NumericUpDown_NThreads, ComponentModel.ISupportInitialize).EndInit()
        TabPage_PES.ResumeLayout(False)
        TabPage_PES.PerformLayout()
        CType(BindingSource_PES, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_DnStart, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource_PES_Schrittweite, ComponentModel.ISupportInitialize).EndInit()
        GroupBox_Generationen.ResumeLayout(False)
        GroupBox_Generationen.PerformLayout()
        CType(PES_Numeric_AnzNachf, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_AnzEltern, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_AnzGen, ComponentModel.ISupportInitialize).EndInit()
        GroupBox_Eltern.ResumeLayout(False)
        GroupBox_Eltern.PerformLayout()
        CType(PES_Numeric_Rekombxy, ComponentModel.ISupportInitialize).EndInit()
        GroupBox_SekPop.ResumeLayout(False)
        GroupBox_SekPop.PerformLayout()
        CType(BindingSource_PES_SekPop, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_nInteract, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_MaxMemberSekPop, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource_PES_Pop, ComponentModel.ISupportInitialize).EndInit()
        PES_GroupBox_Populationen.ResumeLayout(False)
        PES_GroupBox_Populationen.PerformLayout()
        CType(PES_Numeric_AnzRunden, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_AnzPop, ComponentModel.ISupportInitialize).EndInit()
        CType(PES_Numeric_AnzPopEltern, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource_PES_PopPenaltyOptions, ComponentModel.ISupportInitialize).EndInit()
        TabPage_HookeJeeves.ResumeLayout(False)
        TabPage_HookeJeeves.PerformLayout()
        CType(HJ_Numeric_DeltaFinish, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource_HookeJeeves, ComponentModel.ISupportInitialize).EndInit()
        CType(HJ_Numeric_DeltaStart, ComponentModel.ISupportInitialize).EndInit()
        TabPage_MetaEvo.ResumeLayout(False)
        TabPage_MetaEvo.PerformLayout()
        GroupBox_MetaEvo_TransferOptions.ResumeLayout(False)
        GroupBox_MetaEvo_TransferOptions.PerformLayout()
        CType(MetaEvo_Numeric_NumberResults, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource_MetaEvo, ComponentModel.ISupportInitialize).EndInit()
        GroupBox_MetaEvo_LocalOptions.ResumeLayout(False)
        GroupBox_MetaEvo_LocalOptions.PerformLayout()
        CType(MetaEvo_Numeric_HJStepsize, ComponentModel.ISupportInitialize).EndInit()
        GroupBox_MetaEvo_MySQLOptions.ResumeLayout(False)
        GroupBox_MetaEvo_MySQLOptions.PerformLayout()
        GroupBox_MetaEvo_BasicOptions.ResumeLayout(False)
        GroupBox_MetaEvo_BasicOptions.PerformLayout()
        CType(MetaEvo_Numeric_PopulationSize, ComponentModel.ISupportInitialize).EndInit()
        CType(MetaEvo_Numeric_Numbergenerations, ComponentModel.ISupportInitialize).EndInit()
        TabPage_DDS.ResumeLayout(False)
        TabPage_DDS.PerformLayout()
        CType(BindingSource_DDS, ComponentModel.ISupportInitialize).EndInit()
        CType(DDS_Numeric_maxiter, ComponentModel.ISupportInitialize).EndInit()
        CType(DDS_Numeric_r_val, ComponentModel.ISupportInitialize).EndInit()
        TabPage_SensiPlot.ResumeLayout(False)
        TabPage_SensiPlot.PerformLayout()
        CType(BindingSource_Sensiplot, ComponentModel.ISupportInitialize).EndInit()
        CType(SensiPlot_NumericUpDown_NumSteps, ComponentModel.ISupportInitialize).EndInit()
        SensiPlot_GroupBox_Modus.ResumeLayout(False)
        SensiPlot_GroupBox_Modus.PerformLayout()
        TabPage_TSP.ResumeLayout(False)
        TabPage_TSP.PerformLayout()
        CType(BindingSource_TSP, ComponentModel.ISupportInitialize).EndInit()
        CType(TSP_Numeric_n_generations, ComponentModel.ISupportInitialize).EndInit()
        CType(TSP_Numeric_n_children, ComponentModel.ISupportInitialize).EndInit()
        CType(TSP_Numeric_n_parents, ComponentModel.ISupportInitialize).EndInit()
        CType(TSP_Numeric_n_cities, ComponentModel.ISupportInitialize).EndInit()
        GroupBox_Einstellungen.ResumeLayout(False)
        ResumeLayout(False)

    End Sub
    Private WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Private WithEvents PES_Label_OptModus As System.Windows.Forms.Label
    Private WithEvents PES_Combo_Startparameter As System.Windows.Forms.ComboBox
    Private WithEvents PES_Numeric_DnStart As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Checkbox_isDnVektor As System.Windows.Forms.CheckBox
    Private WithEvents GroupBox_Generationen As System.Windows.Forms.GroupBox
    Private WithEvents PES_Numeric_MaxMemberSekPop As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Numeric_nInteract As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Numeric_Rekombxy As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Combo_OptEltern As System.Windows.Forms.ComboBox
    Private WithEvents PES_Numeric_AnzNachf As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Numeric_AnzEltern As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Numeric_AnzGen As System.Windows.Forms.NumericUpDown
    Private WithEvents LabelMaxMemberSekPop As System.Windows.Forms.Label
    Private WithEvents LabelRekombxy3 As System.Windows.Forms.Label
    Private WithEvents LabelRekombxy1 As System.Windows.Forms.Label
    Private WithEvents PES_Checkbox_isPopul As System.Windows.Forms.CheckBox
    Private WithEvents PES_GroupBox_Populationen As System.Windows.Forms.GroupBox
    Private WithEvents PES_Numeric_AnzRunden As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Numeric_AnzPop As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Numeric_AnzPopEltern As System.Windows.Forms.NumericUpDown
    Private WithEvents PES_Combo_PopEltern As System.Windows.Forms.ComboBox
    Private WithEvents PES_Combo_PopStrategie As System.Windows.Forms.ComboBox
    Private WithEvents PES_Combo_PopPenalty As System.Windows.Forms.ComboBox
    Private WithEvents GroupBox_Einstellungen As System.Windows.Forms.GroupBox
    Private WithEvents TabPage_HookeJeeves As System.Windows.Forms.TabPage
    Private WithEvents HJ_Numeric_DeltaFinish As System.Windows.Forms.NumericUpDown
    Private WithEvents HJ_Numeric_DeltaStart As System.Windows.Forms.NumericUpDown
    Private WithEvents HJ_CheckBox_DNVektor As System.Windows.Forms.CheckBox
    Private WithEvents TabPage_PES As System.Windows.Forms.TabPage
    Private WithEvents PES_Checkbox_isTournamentSelection As System.Windows.Forms.CheckBox
    Private WithEvents PES_Combo_DnMutation As System.Windows.Forms.ComboBox
    Private WithEvents GroupBox_SekPop As System.Windows.Forms.GroupBox
    Private WithEvents GroupBox_Eltern As System.Windows.Forms.GroupBox
    Private WithEvents PES_CheckBox_SekPop_isBegrenzung As System.Windows.Forms.CheckBox
    Private WithEvents LabelAnzEltern As System.Windows.Forms.Label
    Private WithEvents MetaEvo_Combo_Role As System.Windows.Forms.ComboBox
    Private WithEvents MetaEvo_Numeric_Numbergenerations As System.Windows.Forms.NumericUpDown
    Private WithEvents GroupBox_MetaEvo_BasicOptions As System.Windows.Forms.GroupBox
    Private WithEvents MetaEvo_Numeric_PopulationSize As System.Windows.Forms.NumericUpDown
    Private WithEvents GroupBox_MetaEvo_MySQLOptions As System.Windows.Forms.GroupBox
    Private WithEvents MetaEvo_TextBox_MySQL_Password As System.Windows.Forms.TextBox
    Private WithEvents MetaEvo_TextBox_MySQL_User As System.Windows.Forms.TextBox
    Private WithEvents MetaEvo_TextBox_MySQL_Host As System.Windows.Forms.TextBox
    Private WithEvents MetaEvo_TextBox_MySQL_DB As System.Windows.Forms.TextBox
    Private WithEvents TabPage_MetaEvo As System.Windows.Forms.TabPage
    Private WithEvents MetaEvo_Combo_OpMode As System.Windows.Forms.ComboBox
    Private WithEvents GroupBox_MetaEvo_LocalOptions As System.Windows.Forms.GroupBox
    Private WithEvents MetaEvo_Numeric_HJStepsize As System.Windows.Forms.NumericUpDown
    Private WithEvents GroupBox_MetaEvo_TransferOptions As System.Windows.Forms.GroupBox
    Private WithEvents MetaEvo_Numeric_NumberResults As System.Windows.Forms.NumericUpDown
    Private WithEvents TabPage_DDS As System.Windows.Forms.TabPage
    Private WithEvents DDS_Numeric_r_val As System.Windows.Forms.NumericUpDown
    Private WithEvents DDS_Numeric_maxiter As System.Windows.Forms.NumericUpDown
    Private WithEvents DDS_CheckBox_RandomStartparameters As System.Windows.Forms.CheckBox
    Private WithEvents TabPage_SensiPlot As System.Windows.Forms.TabPage
    Private WithEvents SensiPlot_Label_OptParameter As System.Windows.Forms.Label
    Private WithEvents SensiPlot_ListBox_OptParameter As System.Windows.Forms.ListBox
    Private WithEvents SensiPlot_ListBox_Objectives As System.Windows.Forms.ListBox
    Private WithEvents SensiPlot_Label_NumSteps As System.Windows.Forms.Label
    Private WithEvents SensiPlot_NumericUpDown_NumSteps As System.Windows.Forms.NumericUpDown
    Private WithEvents SensiPlot_Label_Objectives As System.Windows.Forms.Label
    Private WithEvents SensiPlot_GroupBox_Modus As System.Windows.Forms.GroupBox
    Private WithEvents SensiPlot_CheckBox_wave As System.Windows.Forms.CheckBox
    Private WithEvents TabControl1 As System.Windows.Forms.TabControl
    Private WithEvents GroupBox_Sim As System.Windows.Forms.GroupBox
    Private WithEvents CheckBox_useMultithreading As System.Windows.Forms.CheckBox
    Private WithEvents TabPage_General As System.Windows.Forms.TabPage
    Private WithEvents CheckBox_drawOnlyCurrentGen As System.Windows.Forms.CheckBox
    Private WithEvents TabPage_TSP As System.Windows.Forms.TabPage
    Private WithEvents TSP_Label_n_cities As System.Windows.Forms.Label
    Private WithEvents TSP_Numeric_n_generations As System.Windows.Forms.NumericUpDown
    Private WithEvents TSP_Label_n_generations As System.Windows.Forms.Label
    Private WithEvents TSP_Numeric_n_children As System.Windows.Forms.NumericUpDown
    Private WithEvents TSP_Label_n_children As System.Windows.Forms.Label
    Private WithEvents TSP_Numeric_n_parents As System.Windows.Forms.NumericUpDown
    Private WithEvents TSP_Label_n_parents As System.Windows.Forms.Label
    Private WithEvents TSP_Numeric_n_cities As System.Windows.Forms.NumericUpDown
    Private WithEvents TSP_ComboBox_Mutationoperator As System.Windows.Forms.ComboBox
    Private WithEvents TSP_Label_Mutationoperator As System.Windows.Forms.Label
    Private WithEvents TSP_Label_Reproductionoperator As System.Windows.Forms.Label
    Private WithEvents TSP_ComboBox_Reproductionoperator As System.Windows.Forms.ComboBox
    Private WithEvents TSP_ComboBox_prob_instance As System.Windows.Forms.ComboBox
    Private WithEvents TSP_Label_Instance As System.Windows.Forms.Label
    Private WithEvents BindingSource_HookeJeeves As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_General As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_PES As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_PES_PopPenaltyOptions As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_PES_SekPop As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_PES_Pop As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_PES_Schrittweite As System.Windows.Forms.BindingSource
    Friend WithEvents BindingSource_MetaEvo As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_DDS As System.Windows.Forms.BindingSource
    Private WithEvents BindingSource_Sensiplot As System.Windows.Forms.BindingSource
    Friend WithEvents BindingSource_TSP As System.Windows.Forms.BindingSource
    Friend WithEvents SensiPlot_CheckBox_SaveResults As CheckBox
    Private WithEvents PES_Combo_Strategie As ComboBox
    Friend WithEvents Label_NThreads As Label
    Friend WithEvents NumericUpDown_NThreads As NumericUpDown
    Private WithEvents SensiPlot_RadioButton_ModeEvenDistribution As RadioButton
    Private WithEvents SensiPlot_RadioButton_ModeRandom As RadioButton
    Private WithEvents SensiPlot_RadioButton_ModeLatinHypercube As RadioButton
    Friend WithEvents SensiPlot_Label_NumCombinations As Label
End Class
