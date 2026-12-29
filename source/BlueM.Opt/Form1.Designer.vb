<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Public Sub New()
        MyBase.New()
        'Dieser Aufruf ist für den Windows Form-Designer erforderlich.
        IsInitializing = True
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
    Public ToolTip1 As System.Windows.Forms.ToolTip
    'Hinweis: Die folgende Prozedur wird vom Windows Form-Designer benötigt.
    'Das Verändern mit dem Windows Form-Designer ist nicht möglich.
    'Das Verändern mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim ToolStripSeparator4 As ToolStripSeparator
        Dim ToolStripSeparator3 As ToolStripSeparator
        Dim ToolStripSeparator5 As ToolStripSeparator
        Dim ToolStripSeparator6 As ToolStripSeparator
        Dim ToolStripSeparator8 As ToolStripSeparator
        Dim ToolStripSeparator7 As ToolStripSeparator
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Dim Margins1 As Steema.TeeChart.Margins = New Steema.TeeChart.Margins()
        ToolTip1 = New ToolTip(components)
        Button_Start = New Button()
        Button_Stop = New Button()
        Button_TalsimEngine = New Button()
        GroupBox_Anwendung = New GroupBox()
        Button_BrowseDatensatz = New Button()
        ComboBox_Datensatz = New ComboBox()
        Label_Anwendung = New Label()
        ComboBox_Anwendung = New ComboBox()
        Label_Methode = New Label()
        ComboBox_Methode = New ComboBox()
        Label_Datensatz = New Label()
        OpenFileDialog1 = New OpenFileDialog()
        SaveFileDialog1 = New SaveFileDialog()
        ToolStrip1 = New ToolStrip()
        ToolStripButton_New = New ToolStripButton()
        ToolStripSplitButton_Settings = New ToolStripSplitButton()
        ToolStripMenuItem_SettingsLoad = New ToolStripMenuItem()
        ToolStripSplitButton_ErgebnisDB = New ToolStripSplitButton()
        ToolStripMenuItem_ErgebnisDBLoad = New ToolStripMenuItem()
        ToolStripMenuItem_ErgebnisDBCompare = New ToolStripMenuItem()
        ToolStripSplitButton_Diagramm = New ToolStripSplitButton()
        ToolStripMenuItem_TChartEdit = New ToolStripMenuItem()
        ToolStripMenuItem_TChartSave = New ToolStripMenuItem()
        ToolStripMenuItem_TChart2PNG = New ToolStripMenuItem()
        ToolStripMenuItem_Tchart2CSV = New ToolStripMenuItem()
        ToolStripButton_Monitor = New ToolStripButton()
        ToolStripButton_Scatterplot = New ToolStripButton()
        ToolStripButton_CustomPlot = New ToolStripButton()
        ToolStripButton_SelectedSolutions = New ToolStripButton()
        ToolStripDropDownButton_Help = New ToolStripDropDownButton()
        ToolStripMenuItem_Help = New ToolStripMenuItem()
        ToolStripMenuItem_Changelog = New ToolStripMenuItem()
        ToolStripMenuItem_About = New ToolStripMenuItem()
        StatusStrip1 = New StatusStrip()
        Hauptdiagramm1 = New BlueM.Opt.Chart.Hauptdiagramm()
        EVO_Opt_Verlauf1 = New EVO_Opt_Verlauf()
        EVO_Einstellungen1 = New EVO_Einstellungen()
        ToolStripSeparator4 = New ToolStripSeparator()
        ToolStripSeparator3 = New ToolStripSeparator()
        ToolStripSeparator5 = New ToolStripSeparator()
        ToolStripSeparator6 = New ToolStripSeparator()
        ToolStripSeparator8 = New ToolStripSeparator()
        ToolStripSeparator7 = New ToolStripSeparator()
        GroupBox_Anwendung.SuspendLayout()
        ToolStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ToolStripSeparator4
        ' 
        ToolStripSeparator4.Name = "ToolStripSeparator4"
        ToolStripSeparator4.Size = New Size(6, 25)
        ' 
        ' ToolStripSeparator3
        ' 
        ToolStripSeparator3.Name = "ToolStripSeparator3"
        ToolStripSeparator3.Size = New Size(6, 25)
        ' 
        ' ToolStripSeparator5
        ' 
        ToolStripSeparator5.Name = "ToolStripSeparator5"
        ToolStripSeparator5.Size = New Size(6, 25)
        ' 
        ' ToolStripSeparator6
        ' 
        ToolStripSeparator6.Name = "ToolStripSeparator6"
        ToolStripSeparator6.Size = New Size(6, 25)
        ' 
        ' ToolStripSeparator8
        ' 
        ToolStripSeparator8.Name = "ToolStripSeparator8"
        ToolStripSeparator8.Size = New Size(6, 25)
        ' 
        ' ToolStripSeparator7
        ' 
        ToolStripSeparator7.Name = "ToolStripSeparator7"
        ToolStripSeparator7.Size = New Size(6, 25)
        ' 
        ' Button_Start
        ' 
        Button_Start.BackColor = SystemColors.Control
        Button_Start.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button_Start.Location = New Point(5, 106)
        Button_Start.Name = "Button_Start"
        Button_Start.Size = New Size(193, 47)
        Button_Start.TabIndex = 3
        Button_Start.Text = "Start"
        ToolTip1.SetToolTip(Button_Start, "Start optimization")
        Button_Start.UseVisualStyleBackColor = True
        ' 
        ' Button_Stop
        ' 
        Button_Stop.Enabled = False
        Button_Stop.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button_Stop.Location = New Point(204, 106)
        Button_Stop.Name = "Button_Stop"
        Button_Stop.Size = New Size(71, 47)
        Button_Stop.TabIndex = 21
        Button_Stop.Text = "Stop"
        ToolTip1.SetToolTip(Button_Stop, "Abort optimization")
        Button_Stop.UseVisualStyleBackColor = True
        ' 
        ' Button_TalsimEngine
        ' 
        Button_TalsimEngine.Enabled = False
        Button_TalsimEngine.Location = New Point(169, 23)
        Button_TalsimEngine.Name = "Button_TalsimEngine"
        Button_TalsimEngine.Size = New Size(29, 21)
        Button_TalsimEngine.TabIndex = 15
        Button_TalsimEngine.Text = "..."
        ToolTip1.SetToolTip(Button_TalsimEngine, "Select custom Talsim.Engine")
        Button_TalsimEngine.UseVisualStyleBackColor = True
        ' 
        ' GroupBox_Anwendung
        ' 
        GroupBox_Anwendung.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox_Anwendung.BackColor = SystemColors.Control
        GroupBox_Anwendung.Controls.Add(Button_TalsimEngine)
        GroupBox_Anwendung.Controls.Add(Button_BrowseDatensatz)
        GroupBox_Anwendung.Controls.Add(ComboBox_Datensatz)
        GroupBox_Anwendung.Controls.Add(Label_Anwendung)
        GroupBox_Anwendung.Controls.Add(ComboBox_Anwendung)
        GroupBox_Anwendung.Controls.Add(Label_Methode)
        GroupBox_Anwendung.Controls.Add(ComboBox_Methode)
        GroupBox_Anwendung.Controls.Add(Label_Datensatz)
        GroupBox_Anwendung.Font = New Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox_Anwendung.Location = New Point(5, 34)
        GroupBox_Anwendung.Name = "GroupBox_Anwendung"
        GroupBox_Anwendung.Size = New Size(851, 62)
        GroupBox_Anwendung.TabIndex = 0
        GroupBox_Anwendung.TabStop = False
        GroupBox_Anwendung.Text = "Application"
        ' 
        ' Button_BrowseDatensatz
        ' 
        Button_BrowseDatensatz.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Button_BrowseDatensatz.Location = New Point(637, 23)
        Button_BrowseDatensatz.Name = "Button_BrowseDatensatz"
        Button_BrowseDatensatz.Size = New Size(29, 21)
        Button_BrowseDatensatz.TabIndex = 14
        Button_BrowseDatensatz.Text = "..."
        Button_BrowseDatensatz.UseVisualStyleBackColor = True
        ' 
        ' ComboBox_Datensatz
        ' 
        ComboBox_Datensatz.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ComboBox_Datensatz.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_Datensatz.FormattingEnabled = True
        ComboBox_Datensatz.Location = New Point(257, 23)
        ComboBox_Datensatz.Name = "ComboBox_Datensatz"
        ComboBox_Datensatz.Size = New Size(374, 21)
        ComboBox_Datensatz.TabIndex = 13
        ' 
        ' Label_Anwendung
        ' 
        Label_Anwendung.AutoSize = True
        Label_Anwendung.Font = New Font("Microsoft Sans Serif", 8.25F)
        Label_Anwendung.Location = New Point(7, 26)
        Label_Anwendung.Name = "Label_Anwendung"
        Label_Anwendung.Size = New Size(29, 13)
        Label_Anwendung.TabIndex = 2
        Label_Anwendung.Text = "App:"
        ' 
        ' ComboBox_Anwendung
        ' 
        ComboBox_Anwendung.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_Anwendung.Font = New Font("Microsoft Sans Serif", 8.25F)
        ComboBox_Anwendung.FormattingEnabled = True
        ComboBox_Anwendung.Location = New Point(43, 23)
        ComboBox_Anwendung.Name = "ComboBox_Anwendung"
        ComboBox_Anwendung.Size = New Size(120, 21)
        ComboBox_Anwendung.TabIndex = 0
        ' 
        ' Label_Methode
        ' 
        Label_Methode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label_Methode.AutoSize = True
        Label_Methode.Location = New Point(672, 26)
        Label_Methode.Name = "Label_Methode"
        Label_Methode.Size = New Size(46, 13)
        Label_Methode.TabIndex = 11
        Label_Methode.Text = "Method:"
        ' 
        ' ComboBox_Methode
        ' 
        ComboBox_Methode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ComboBox_Methode.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_Methode.FormattingEnabled = True
        ComboBox_Methode.Location = New Point(724, 23)
        ComboBox_Methode.Name = "ComboBox_Methode"
        ComboBox_Methode.Size = New Size(120, 21)
        ComboBox_Methode.TabIndex = 10
        ' 
        ' Label_Datensatz
        ' 
        Label_Datensatz.AutoSize = True
        Label_Datensatz.Location = New Point(204, 26)
        Label_Datensatz.Name = "Label_Datensatz"
        Label_Datensatz.Size = New Size(47, 13)
        Label_Datensatz.TabIndex = 12
        Label_Datensatz.Text = "Dataset:"
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Items.AddRange(New ToolStripItem() {ToolStripButton_New, ToolStripSeparator7, ToolStripSplitButton_Settings, ToolStripSeparator5, ToolStripSplitButton_ErgebnisDB, ToolStripSeparator4, ToolStripSplitButton_Diagramm, ToolStripSeparator3, ToolStripButton_Monitor, ToolStripSeparator6, ToolStripButton_Scatterplot, ToolStripButton_CustomPlot, ToolStripSeparator8, ToolStripButton_SelectedSolutions, ToolStripDropDownButton_Help})
        ToolStrip1.Location = New Point(0, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(860, 25)
        ToolStrip1.TabIndex = 19
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' ToolStripButton_New
        ' 
        ToolStripButton_New.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton_New.Image = My.Resources.Resources.page_white
        ToolStripButton_New.ImageTransparentColor = Color.Magenta
        ToolStripButton_New.Name = "ToolStripButton_New"
        ToolStripButton_New.Size = New Size(23, 22)
        ToolStripButton_New.Text = "New"
        ToolStripButton_New.ToolTipText = "Start a new optimization"
        ' 
        ' ToolStripSplitButton_Settings
        ' 
        ToolStripSplitButton_Settings.DropDownItems.AddRange(New ToolStripItem() {ToolStripMenuItem_SettingsLoad})
        ToolStripSplitButton_Settings.Image = My.Resources.Resources.wrench
        ToolStripSplitButton_Settings.ImageTransparentColor = Color.Magenta
        ToolStripSplitButton_Settings.Name = "ToolStripSplitButton_Settings"
        ToolStripSplitButton_Settings.Size = New Size(81, 22)
        ToolStripSplitButton_Settings.Text = "Settings"
        ' 
        ' ToolStripMenuItem_SettingsLoad
        ' 
        ToolStripMenuItem_SettingsLoad.Image = My.Resources.Resources.page_white_get
        ToolStripMenuItem_SettingsLoad.Name = "ToolStripMenuItem_SettingsLoad"
        ToolStripMenuItem_SettingsLoad.Size = New Size(153, 22)
        ToolStripMenuItem_SettingsLoad.Text = "Load settings..."
        ' 
        ' ToolStripSplitButton_ErgebnisDB
        ' 
        ToolStripSplitButton_ErgebnisDB.DropDownItems.AddRange(New ToolStripItem() {ToolStripMenuItem_ErgebnisDBLoad, ToolStripMenuItem_ErgebnisDBCompare})
        ToolStripSplitButton_ErgebnisDB.Image = My.Resources.Resources.database
        ToolStripSplitButton_ErgebnisDB.ImageTransparentColor = Color.Magenta
        ToolStripSplitButton_ErgebnisDB.Name = "ToolStripSplitButton_ErgebnisDB"
        ToolStripSplitButton_ErgebnisDB.Size = New Size(71, 22)
        ToolStripSplitButton_ErgebnisDB.Text = "Result"
        ToolStripSplitButton_ErgebnisDB.ToolTipText = "Optimization result"
        ' 
        ' ToolStripMenuItem_ErgebnisDBLoad
        ' 
        ToolStripMenuItem_ErgebnisDBLoad.Image = My.Resources.Resources.database_connect
        ToolStripMenuItem_ErgebnisDBLoad.Name = "ToolStripMenuItem_ErgebnisDBLoad"
        ToolStripMenuItem_ErgebnisDBLoad.Size = New Size(169, 22)
        ToolStripMenuItem_ErgebnisDBLoad.Text = "Load result DB..."
        ToolStripMenuItem_ErgebnisDBLoad.ToolTipText = "Optimierungsergebnis aus bestehender DB laden"
        ' 
        ' ToolStripMenuItem_ErgebnisDBCompare
        ' 
        ToolStripMenuItem_ErgebnisDBCompare.Image = My.Resources.Resources.database_go
        ToolStripMenuItem_ErgebnisDBCompare.Name = "ToolStripMenuItem_ErgebnisDBCompare"
        ToolStripMenuItem_ErgebnisDBCompare.Size = New Size(169, 22)
        ToolStripMenuItem_ErgebnisDBCompare.Text = "Compare results..."
        ToolStripMenuItem_ErgebnisDBCompare.ToolTipText = "mit einem anderen Optimierungsergebnis vergleichen"
        ' 
        ' ToolStripSplitButton_Diagramm
        ' 
        ToolStripSplitButton_Diagramm.DropDownItems.AddRange(New ToolStripItem() {ToolStripMenuItem_TChartEdit, ToolStripMenuItem_TChartSave, ToolStripMenuItem_TChart2PNG, ToolStripMenuItem_Tchart2CSV})
        ToolStripSplitButton_Diagramm.Image = My.Resources.Resources.chart_curve
        ToolStripSplitButton_Diagramm.ImageTransparentColor = Color.Magenta
        ToolStripSplitButton_Diagramm.Name = "ToolStripSplitButton_Diagramm"
        ToolStripSplitButton_Diagramm.Size = New Size(68, 22)
        ToolStripSplitButton_Diagramm.Text = "Chart"
        ' 
        ' ToolStripMenuItem_TChartEdit
        ' 
        ToolStripMenuItem_TChartEdit.Image = My.Resources.Resources.chart_curve_edit
        ToolStripMenuItem_TChartEdit.Name = "ToolStripMenuItem_TChartEdit"
        ToolStripMenuItem_TChartEdit.Size = New Size(134, 22)
        ToolStripMenuItem_TChartEdit.Text = "Edit chart..."
        ToolStripMenuItem_TChartEdit.ToolTipText = "Diagramm bearbeiten"
        ' 
        ' ToolStripMenuItem_TChartSave
        ' 
        ToolStripMenuItem_TChartSave.Image = My.Resources.Resources.icon_teechart
        ToolStripMenuItem_TChartSave.Name = "ToolStripMenuItem_TChartSave"
        ToolStripMenuItem_TChartSave.Size = New Size(134, 22)
        ToolStripMenuItem_TChartSave.Text = "Save TEN..."
        ToolStripMenuItem_TChartSave.ToolTipText = "Diagramm im TEN-Format speichern"
        ' 
        ' ToolStripMenuItem_TChart2PNG
        ' 
        ToolStripMenuItem_TChart2PNG.Image = My.Resources.Resources.icon_png
        ToolStripMenuItem_TChart2PNG.Name = "ToolStripMenuItem_TChart2PNG"
        ToolStripMenuItem_TChart2PNG.Size = New Size(134, 22)
        ToolStripMenuItem_TChart2PNG.Text = "Save PNG..."
        ToolStripMenuItem_TChart2PNG.ToolTipText = "Diagramm als PNG-Datei speichern"
        ' 
        ' ToolStripMenuItem_Tchart2CSV
        ' 
        ToolStripMenuItem_Tchart2CSV.Image = My.Resources.Resources.icon_excel
        ToolStripMenuItem_Tchart2CSV.Name = "ToolStripMenuItem_Tchart2CSV"
        ToolStripMenuItem_Tchart2CSV.Size = New Size(134, 22)
        ToolStripMenuItem_Tchart2CSV.Text = "Save CSV..."
        ToolStripMenuItem_Tchart2CSV.ToolTipText = "Diagrammdaten als CSV-Datei speichern"
        ' 
        ' ToolStripButton_Monitor
        ' 
        ToolStripButton_Monitor.CheckOnClick = True
        ToolStripButton_Monitor.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton_Monitor.Image = My.Resources.Resources.monitor
        ToolStripButton_Monitor.ImageTransparentColor = Color.Magenta
        ToolStripButton_Monitor.Name = "ToolStripButton_Monitor"
        ToolStripButton_Monitor.Size = New Size(23, 22)
        ToolStripButton_Monitor.Text = "Show/hide Monitor"
        ' 
        ' ToolStripButton_Scatterplot
        ' 
        ToolStripButton_Scatterplot.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton_Scatterplot.Image = My.Resources.Resources.scatterplot
        ToolStripButton_Scatterplot.ImageTransparentColor = Color.Magenta
        ToolStripButton_Scatterplot.Name = "ToolStripButton_Scatterplot"
        ToolStripButton_Scatterplot.Size = New Size(23, 22)
        ToolStripButton_Scatterplot.Text = "Scatterplot"
        ToolStripButton_Scatterplot.ToolTipText = "Display scatterplot matrix"
        ' 
        ' ToolStripButton_CustomPlot
        ' 
        ToolStripButton_CustomPlot.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton_CustomPlot.Image = CType(resources.GetObject("ToolStripButton_CustomPlot.Image"), Image)
        ToolStripButton_CustomPlot.ImageTransparentColor = Color.Magenta
        ToolStripButton_CustomPlot.Name = "ToolStripButton_CustomPlot"
        ToolStripButton_CustomPlot.Size = New Size(23, 22)
        ToolStripButton_CustomPlot.Text = "Display/update custom plot"
        ToolStripButton_CustomPlot.ToolTipText = "Display/update custom plot"
        ' 
        ' ToolStripButton_SelectedSolutions
        ' 
        ToolStripButton_SelectedSolutions.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton_SelectedSolutions.Image = My.Resources.Resources.table
        ToolStripButton_SelectedSolutions.ImageTransparentColor = Color.Magenta
        ToolStripButton_SelectedSolutions.Name = "ToolStripButton_SelectedSolutions"
        ToolStripButton_SelectedSolutions.Size = New Size(23, 22)
        ToolStripButton_SelectedSolutions.Text = "Show selected solutions window"
        ToolStripButton_SelectedSolutions.ToolTipText = "Show selected solutions window"
        ' 
        ' ToolStripDropDownButton_Help
        ' 
        ToolStripDropDownButton_Help.Alignment = ToolStripItemAlignment.Right
        ToolStripDropDownButton_Help.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripDropDownButton_Help.DropDownItems.AddRange(New ToolStripItem() {ToolStripMenuItem_Help, ToolStripMenuItem_Changelog, ToolStripMenuItem_About})
        ToolStripDropDownButton_Help.Image = My.Resources.Resources.help
        ToolStripDropDownButton_Help.ImageTransparentColor = Color.Magenta
        ToolStripDropDownButton_Help.Name = "ToolStripDropDownButton_Help"
        ToolStripDropDownButton_Help.Size = New Size(29, 22)
        ToolStripDropDownButton_Help.Text = "Help"
        ToolStripDropDownButton_Help.ToolTipText = "Help"
        ' 
        ' ToolStripMenuItem_Help
        ' 
        ToolStripMenuItem_Help.Name = "ToolStripMenuItem_Help"
        ToolStripMenuItem_Help.Size = New Size(132, 22)
        ToolStripMenuItem_Help.Text = "Help"
        ' 
        ' ToolStripMenuItem_Changelog
        ' 
        ToolStripMenuItem_Changelog.Name = "ToolStripMenuItem_Changelog"
        ToolStripMenuItem_Changelog.Size = New Size(132, 22)
        ToolStripMenuItem_Changelog.Text = "Changelog"
        ' 
        ' ToolStripMenuItem_About
        ' 
        ToolStripMenuItem_About.Name = "ToolStripMenuItem_About"
        ToolStripMenuItem_About.Size = New Size(132, 22)
        ToolStripMenuItem_About.Text = "About"
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.Location = New Point(0, 819)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Size = New Size(860, 22)
        StatusStrip1.TabIndex = 20
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' Hauptdiagramm1
        ' 
        Hauptdiagramm1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Grid.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Bottom.Labels.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.Brush.Color = Color.White
        Hauptdiagramm1.Axes.Bottom.Labels.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Size = 9
        Hauptdiagramm1.Axes.Bottom.Labels.Font.SizeFloat = 9F
        Hauptdiagramm1.Axes.Bottom.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Bottom.Labels.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Labels.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Bottom.Labels.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Bottom.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.Brush.Color = Color.Silver
        Hauptdiagramm1.Axes.Bottom.Title.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Axes.Bottom.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Bottom.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Bottom.Title.Font.Size = 11
        Hauptdiagramm1.Axes.Bottom.Title.Font.SizeFloat = 11F
        Hauptdiagramm1.Axes.Bottom.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Bottom.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Bottom.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Bottom.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Bottom.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Depth.Labels.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.Brush.Color = Color.White
        Hauptdiagramm1.Axes.Depth.Labels.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Axes.Depth.Labels.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Depth.Labels.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Labels.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Depth.Labels.Font.Size = 9
        Hauptdiagramm1.Axes.Depth.Labels.Font.SizeFloat = 9F
        Hauptdiagramm1.Axes.Depth.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Depth.Labels.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Labels.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Depth.Labels.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Depth.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.Brush.Color = Color.Silver
        Hauptdiagramm1.Axes.Depth.Title.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Axes.Depth.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Depth.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Depth.Title.Font.Size = 11
        Hauptdiagramm1.Axes.Depth.Title.Font.SizeFloat = 11F
        Hauptdiagramm1.Axes.Depth.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Depth.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Depth.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Depth.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Depth.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.DepthTop.Labels.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.Brush.Color = Color.White
        Hauptdiagramm1.Axes.DepthTop.Labels.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Size = 9
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.SizeFloat = 9F
        Hauptdiagramm1.Axes.DepthTop.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.DepthTop.Labels.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Labels.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.DepthTop.Labels.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.DepthTop.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.Brush.Color = Color.Silver
        Hauptdiagramm1.Axes.DepthTop.Title.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Size = 11
        Hauptdiagramm1.Axes.DepthTop.Title.Font.SizeFloat = 11F
        Hauptdiagramm1.Axes.DepthTop.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.DepthTop.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.DepthTop.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.DepthTop.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.DepthTop.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Left.Labels.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.Brush.Color = Color.White
        Hauptdiagramm1.Axes.Left.Labels.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Axes.Left.Labels.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Left.Labels.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Labels.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Left.Labels.Font.Size = 9
        Hauptdiagramm1.Axes.Left.Labels.Font.SizeFloat = 9F
        Hauptdiagramm1.Axes.Left.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Left.Labels.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Labels.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Left.Labels.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Left.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.Brush.Color = Color.Silver
        Hauptdiagramm1.Axes.Left.Title.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Axes.Left.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Left.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Left.Title.Font.Size = 11
        Hauptdiagramm1.Axes.Left.Title.Font.SizeFloat = 11F
        Hauptdiagramm1.Axes.Left.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Left.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Left.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Left.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Left.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Right.Labels.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.Brush.Color = Color.White
        Hauptdiagramm1.Axes.Right.Labels.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Axes.Right.Labels.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Right.Labels.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Labels.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Right.Labels.Font.Size = 9
        Hauptdiagramm1.Axes.Right.Labels.Font.SizeFloat = 9F
        Hauptdiagramm1.Axes.Right.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Right.Labels.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Labels.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Right.Labels.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Right.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.Brush.Color = Color.Silver
        Hauptdiagramm1.Axes.Right.Title.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Axes.Right.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Right.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Right.Title.Font.Size = 11
        Hauptdiagramm1.Axes.Right.Title.Font.SizeFloat = 11F
        Hauptdiagramm1.Axes.Right.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Right.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Right.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Right.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Right.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Top.Labels.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.Brush.Color = Color.White
        Hauptdiagramm1.Axes.Top.Labels.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Axes.Top.Labels.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Top.Labels.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Labels.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Top.Labels.Font.Size = 9
        Hauptdiagramm1.Axes.Top.Labels.Font.SizeFloat = 9F
        Hauptdiagramm1.Axes.Top.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Top.Labels.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Labels.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Top.Labels.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Axes.Top.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.Brush.Color = Color.Silver
        Hauptdiagramm1.Axes.Top.Title.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Axes.Top.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Top.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Axes.Top.Title.Font.Size = 11
        Hauptdiagramm1.Axes.Top.Title.Font.SizeFloat = 11F
        Hauptdiagramm1.Axes.Top.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Axes.Top.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Axes.Top.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Axes.Top.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Axes.Top.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Footer.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.Brush.Color = Color.Silver
        Hauptdiagramm1.Footer.Brush.Solid = True
        Hauptdiagramm1.Footer.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.Font.Brush.Color = Color.Red
        Hauptdiagramm1.Footer.Font.Brush.Solid = True
        Hauptdiagramm1.Footer.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Footer.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Footer.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Footer.Font.Size = 8
        Hauptdiagramm1.Footer.Font.SizeFloat = 8F
        Hauptdiagramm1.Footer.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Footer.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Footer.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Footer.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Footer.Shadow.Brush.Solid = True
        Hauptdiagramm1.Footer.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Header.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.Brush.Color = Color.FromArgb(CByte(192), CByte(192), CByte(192))
        Hauptdiagramm1.Header.Brush.Solid = True
        Hauptdiagramm1.Header.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.Header.Font.Brush.Solid = True
        Hauptdiagramm1.Header.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Header.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Header.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Header.Font.Size = 12
        Hauptdiagramm1.Header.Font.SizeFloat = 12F
        Hauptdiagramm1.Header.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Header.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Header.ImageBevel.Brush.Visible = True
        Hauptdiagramm1.Header.Lines = New String() {"BlueM.Opt"}
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Header.Shadow.Brush.Color = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        Hauptdiagramm1.Header.Shadow.Brush.Solid = True
        Hauptdiagramm1.Header.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Legend.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Brush.Color = Color.White
        Hauptdiagramm1.Legend.Brush.Solid = True
        Hauptdiagramm1.Legend.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Font.Brush.Color = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Hauptdiagramm1.Legend.Font.Brush.Solid = True
        Hauptdiagramm1.Legend.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Legend.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Legend.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Legend.Font.Size = 9
        Hauptdiagramm1.Legend.Font.SizeFloat = 9F
        Hauptdiagramm1.Legend.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Legend.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Legend.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Shadow.Brush.Color = Color.FromArgb(CByte(0), CByte(0), CByte(0))
        Hauptdiagramm1.Legend.Shadow.Brush.Solid = True
        Hauptdiagramm1.Legend.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Symbol.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Legend.Symbol.Shadow.Brush.Solid = True
        Hauptdiagramm1.Legend.Symbol.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Legend.Title.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.Brush.Color = Color.White
        Hauptdiagramm1.Legend.Title.Brush.Solid = True
        Hauptdiagramm1.Legend.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.Font.Bold = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.Font.Brush.Color = Color.Black
        Hauptdiagramm1.Legend.Title.Font.Brush.Solid = True
        Hauptdiagramm1.Legend.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Legend.Title.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.Legend.Title.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.Legend.Title.Font.Size = 8
        Hauptdiagramm1.Legend.Title.Font.SizeFloat = 8F
        Hauptdiagramm1.Legend.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Bold
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Legend.Title.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Legend.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Legend.Title.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Legend.Title.Shadow.Brush.Solid = True
        Hauptdiagramm1.Legend.Title.Shadow.Brush.Visible = True
        Hauptdiagramm1.Location = New Point(281, 106)
        Hauptdiagramm1.MinimumSize = New Size(477, 0)
        Hauptdiagramm1.Name = "Hauptdiagramm1"
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Panel.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Panel.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Panel.Brush.Color = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Panel.Brush.Solid = True
        Hauptdiagramm1.Panel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Panel.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Panel.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Panel.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Panel.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Panel.Shadow.Brush.Solid = True
        Hauptdiagramm1.Panel.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        Margins1.Bottom = 100
        Margins1.Left = 100
        Margins1.Right = 100
        Margins1.Top = 100
        Hauptdiagramm1.Printer.Margins = Margins1
        Hauptdiagramm1.Size = New Size(575, 628)
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.SubFooter.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.Brush.Color = Color.Silver
        Hauptdiagramm1.SubFooter.Brush.Solid = True
        Hauptdiagramm1.SubFooter.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.Font.Brush.Color = Color.Red
        Hauptdiagramm1.SubFooter.Font.Brush.Solid = True
        Hauptdiagramm1.SubFooter.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.SubFooter.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.SubFooter.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.SubFooter.Font.Size = 8
        Hauptdiagramm1.SubFooter.Font.SizeFloat = 8F
        Hauptdiagramm1.SubFooter.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.SubFooter.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.SubFooter.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubFooter.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.SubFooter.Shadow.Brush.Solid = True
        Hauptdiagramm1.SubFooter.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.SubHeader.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.Brush.Color = Color.FromArgb(CByte(192), CByte(192), CByte(192))
        Hauptdiagramm1.SubHeader.Brush.Solid = True
        Hauptdiagramm1.SubHeader.Brush.Visible = True
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.Font.Bold = False
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.Font.Brush.Color = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Hauptdiagramm1.SubHeader.Font.Brush.Solid = True
        Hauptdiagramm1.SubHeader.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.Font.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.SubHeader.Font.Shadow.Brush.Solid = True
        Hauptdiagramm1.SubHeader.Font.Shadow.Brush.Visible = True
        Hauptdiagramm1.SubHeader.Font.Size = 12
        Hauptdiagramm1.SubHeader.Font.SizeFloat = 12F
        Hauptdiagramm1.SubHeader.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.SubHeader.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.SubHeader.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.SubHeader.Shadow.Brush.Color = Color.FromArgb(CByte(169), CByte(169), CByte(169))
        Hauptdiagramm1.SubHeader.Shadow.Brush.Solid = True
        Hauptdiagramm1.SubHeader.Shadow.Brush.Visible = True
        Hauptdiagramm1.TabIndex = 17
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Back.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Walls.Back.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Back.Brush.Color = Color.Silver
        Hauptdiagramm1.Walls.Back.Brush.Solid = True
        Hauptdiagramm1.Walls.Back.Brush.Visible = False
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Back.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Walls.Back.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Walls.Back.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Back.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Walls.Back.Shadow.Brush.Solid = True
        Hauptdiagramm1.Walls.Back.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Bottom.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Walls.Bottom.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Bottom.Brush.Color = Color.White
        Hauptdiagramm1.Walls.Bottom.Brush.Solid = True
        Hauptdiagramm1.Walls.Bottom.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Bottom.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Walls.Bottom.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Walls.Bottom.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Bottom.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Walls.Bottom.Shadow.Brush.Solid = True
        Hauptdiagramm1.Walls.Bottom.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Left.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Walls.Left.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Left.Brush.Color = Color.LightYellow
        Hauptdiagramm1.Walls.Left.Brush.Solid = True
        Hauptdiagramm1.Walls.Left.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Left.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Walls.Left.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Walls.Left.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Left.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Walls.Left.Shadow.Brush.Solid = True
        Hauptdiagramm1.Walls.Left.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Right.Bevel.ColorOne = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Hauptdiagramm1.Walls.Right.Bevel.ColorTwo = Color.FromArgb(CByte(128), CByte(128), CByte(128))
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Right.Brush.Color = Color.LightYellow
        Hauptdiagramm1.Walls.Right.Brush.Solid = True
        Hauptdiagramm1.Walls.Right.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Right.ImageBevel.Brush.Color = Color.LightGray
        Hauptdiagramm1.Walls.Right.ImageBevel.Brush.Solid = True
        Hauptdiagramm1.Walls.Right.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Walls.Right.Shadow.Brush.Color = Color.DarkGray
        Hauptdiagramm1.Walls.Right.Shadow.Brush.Solid = True
        Hauptdiagramm1.Walls.Right.Shadow.Brush.Visible = True
        Hauptdiagramm1.Walls.View3D = False
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Hauptdiagramm1.Zoom.Brush.Color = Color.LightBlue
        Hauptdiagramm1.Zoom.Brush.Solid = True
        Hauptdiagramm1.Zoom.Brush.Visible = True
        ' 
        ' EVO_Opt_Verlauf1
        ' 
        EVO_Opt_Verlauf1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        EVO_Opt_Verlauf1.Location = New Point(281, 740)
        EVO_Opt_Verlauf1.MinimumSize = New Size(464, 76)
        EVO_Opt_Verlauf1.Name = "EVO_Opt_Verlauf1"
        EVO_Opt_Verlauf1.Size = New Size(575, 76)
        EVO_Opt_Verlauf1.TabIndex = 6
        ' 
        ' EVO_Einstellungen1
        ' 
        EVO_Einstellungen1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        EVO_Einstellungen1.Location = New Point(5, 160)
        EVO_Einstellungen1.Name = "EVO_Einstellungen1"
        EVO_Einstellungen1.Size = New Size(270, 656)
        EVO_Einstellungen1.TabIndex = 2
        ' 
        ' Form1
        ' 
        AcceptButton = Button_Start
        AutoScaleBaseSize = New Size(6, 16)
        AutoScroll = True
        BackColor = SystemColors.Control
        ClientSize = New Size(860, 841)
        Controls.Add(Button_Stop)
        Controls.Add(GroupBox_Anwendung)
        Controls.Add(StatusStrip1)
        Controls.Add(Button_Start)
        Controls.Add(EVO_Opt_Verlauf1)
        Controls.Add(ToolStrip1)
        Controls.Add(Hauptdiagramm1)
        Controls.Add(EVO_Einstellungen1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MinimumSize = New Size(876, 615)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BlueM.Opt"
        GroupBox_Anwendung.ResumeLayout(False)
        GroupBox_Anwendung.PerformLayout()
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Public WithEvents EVO_Einstellungen1 As BlueM.Opt.EVO_Einstellungen
    Private WithEvents Label_Datensatz As System.Windows.Forms.Label
    Private WithEvents GroupBox_Anwendung As System.Windows.Forms.GroupBox
    Private WithEvents ComboBox_Anwendung As System.Windows.Forms.ComboBox
    Private WithEvents Label_Anwendung As System.Windows.Forms.Label
    Private WithEvents ComboBox_Methode As System.Windows.Forms.ComboBox
    Private WithEvents Label_Methode As System.Windows.Forms.Label
    Friend WithEvents Button_BrowseDatensatz As System.Windows.Forms.Button
    Friend WithEvents ComboBox_Datensatz As System.Windows.Forms.ComboBox
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Private WithEvents ToolStripSplitButton_Diagramm As System.Windows.Forms.ToolStripSplitButton
    Private WithEvents ToolStripMenuItem_TChartSave As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ToolStripMenuItem_TChart2PNG As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ToolStripMenuItem_Tchart2CSV As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ToolStripSplitButton_ErgebnisDB As System.Windows.Forms.ToolStripSplitButton
    Private WithEvents ToolStripMenuItem_ErgebnisDBLoad As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ToolStripMenuItem_ErgebnisDBCompare As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ToolStripMenuItem_TChartEdit As System.Windows.Forms.ToolStripMenuItem
    Private WithEvents ToolStripButton_Scatterplot As System.Windows.Forms.ToolStripButton
    Private WithEvents Button_Start As System.Windows.Forms.Button
    Private WithEvents EVO_Opt_Verlauf1 As BlueM.Opt.EVO_Opt_Verlauf
    Private WithEvents ToolStripSplitButton_Settings As System.Windows.Forms.ToolStripSplitButton
    Private WithEvents Button_Stop As System.Windows.Forms.Button
    Private WithEvents ToolStripButton_New As System.Windows.Forms.ToolStripButton
    Private WithEvents ToolStripButton_Monitor As System.Windows.Forms.ToolStripButton
    Private WithEvents ToolStripMenuItem_SettingsLoad As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripButton_SelectedSolutions As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripButton_CustomPlot As ToolStripButton
    Friend WithEvents ToolStripDropDownButton_Help As ToolStripDropDownButton
    Private WithEvents ToolStripMenuItem_Help As ToolStripMenuItem
    Private WithEvents ToolStripMenuItem_About As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem_Changelog As ToolStripMenuItem
    Friend WithEvents Button_TalsimEngine As Button
End Class
