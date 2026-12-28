<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomPlot
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim Margins1 As Steema.TeeChart.Margins = New Steema.TeeChart.Margins()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomPlot))
        ComboBox_OptParameters = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        ComboBox_ObjectiveFunctions = New ComboBox()
        Diag = New Diagramm()
        SuspendLayout()
        ' 
        ' ComboBox_OptParameters
        ' 
        ComboBox_OptParameters.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ComboBox_OptParameters.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_OptParameters.FormattingEnabled = True
        ComboBox_OptParameters.Location = New System.Drawing.Point(195, 524)
        ComboBox_OptParameters.Margin = New Padding(4, 3, 4, 3)
        ComboBox_OptParameters.Name = "ComboBox_OptParameters"
        ComboBox_OptParameters.Size = New System.Drawing.Size(140, 23)
        ComboBox_OptParameters.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(14, 527)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(175, 15)
        Label1.TabIndex = 1
        Label1.Text = "X axis (optimization parameter):"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(14, 10)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(147, 15)
        Label2.TabIndex = 3
        Label2.Text = "Y axis (objective function):"
        ' 
        ' ComboBox_ObjectiveFunctions
        ' 
        ComboBox_ObjectiveFunctions.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox_ObjectiveFunctions.FormattingEnabled = True
        ComboBox_ObjectiveFunctions.Location = New System.Drawing.Point(195, 7)
        ComboBox_ObjectiveFunctions.Margin = New Padding(4, 3, 4, 3)
        ComboBox_ObjectiveFunctions.Name = "ComboBox_ObjectiveFunctions"
        ComboBox_ObjectiveFunctions.Size = New System.Drawing.Size(140, 23)
        ComboBox_ObjectiveFunctions.TabIndex = 2
        ' 
        ' Diag
        ' 
        Diag.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Grid.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Labels.Brush.Color = Drawing.Color.White
        Diag.Axes.Bottom.Labels.Brush.Solid = True
        Diag.Axes.Bottom.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Axes.Bottom.Labels.Font.Brush.Solid = True
        Diag.Axes.Bottom.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Bottom.Labels.Font.Shadow.Brush.Solid = True
        Diag.Axes.Bottom.Labels.Font.Shadow.Brush.Visible = True
        Diag.Axes.Bottom.Labels.Font.Size = 9
        Diag.Axes.Bottom.Labels.Font.SizeFloat = 9F
        Diag.Axes.Bottom.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Bottom.Labels.ImageBevel.Brush.Solid = True
        Diag.Axes.Bottom.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Bottom.Labels.Shadow.Brush.Solid = True
        Diag.Axes.Bottom.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Title.Brush.Color = Drawing.Color.Silver
        Diag.Axes.Bottom.Title.Brush.Solid = True
        Diag.Axes.Bottom.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Axes.Bottom.Title.Font.Brush.Solid = True
        Diag.Axes.Bottom.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Bottom.Title.Font.Shadow.Brush.Solid = True
        Diag.Axes.Bottom.Title.Font.Shadow.Brush.Visible = True
        Diag.Axes.Bottom.Title.Font.Size = 11
        Diag.Axes.Bottom.Title.Font.SizeFloat = 11F
        Diag.Axes.Bottom.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Bottom.Title.ImageBevel.Brush.Solid = True
        Diag.Axes.Bottom.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Bottom.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Bottom.Title.Shadow.Brush.Solid = True
        Diag.Axes.Bottom.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Labels.Brush.Color = Drawing.Color.White
        Diag.Axes.Depth.Labels.Brush.Solid = True
        Diag.Axes.Depth.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Axes.Depth.Labels.Font.Brush.Solid = True
        Diag.Axes.Depth.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Depth.Labels.Font.Shadow.Brush.Solid = True
        Diag.Axes.Depth.Labels.Font.Shadow.Brush.Visible = True
        Diag.Axes.Depth.Labels.Font.Size = 9
        Diag.Axes.Depth.Labels.Font.SizeFloat = 9F
        Diag.Axes.Depth.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Depth.Labels.ImageBevel.Brush.Solid = True
        Diag.Axes.Depth.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Depth.Labels.Shadow.Brush.Solid = True
        Diag.Axes.Depth.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Title.Brush.Color = Drawing.Color.Silver
        Diag.Axes.Depth.Title.Brush.Solid = True
        Diag.Axes.Depth.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Axes.Depth.Title.Font.Brush.Solid = True
        Diag.Axes.Depth.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Depth.Title.Font.Shadow.Brush.Solid = True
        Diag.Axes.Depth.Title.Font.Shadow.Brush.Visible = True
        Diag.Axes.Depth.Title.Font.Size = 11
        Diag.Axes.Depth.Title.Font.SizeFloat = 11F
        Diag.Axes.Depth.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Depth.Title.ImageBevel.Brush.Solid = True
        Diag.Axes.Depth.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Depth.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Depth.Title.Shadow.Brush.Solid = True
        Diag.Axes.Depth.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Labels.Brush.Color = Drawing.Color.White
        Diag.Axes.DepthTop.Labels.Brush.Solid = True
        Diag.Axes.DepthTop.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Axes.DepthTop.Labels.Font.Brush.Solid = True
        Diag.Axes.DepthTop.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.DepthTop.Labels.Font.Shadow.Brush.Solid = True
        Diag.Axes.DepthTop.Labels.Font.Shadow.Brush.Visible = True
        Diag.Axes.DepthTop.Labels.Font.Size = 9
        Diag.Axes.DepthTop.Labels.Font.SizeFloat = 9F
        Diag.Axes.DepthTop.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.DepthTop.Labels.ImageBevel.Brush.Solid = True
        Diag.Axes.DepthTop.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.DepthTop.Labels.Shadow.Brush.Solid = True
        Diag.Axes.DepthTop.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Title.Brush.Color = Drawing.Color.Silver
        Diag.Axes.DepthTop.Title.Brush.Solid = True
        Diag.Axes.DepthTop.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Axes.DepthTop.Title.Font.Brush.Solid = True
        Diag.Axes.DepthTop.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.DepthTop.Title.Font.Shadow.Brush.Solid = True
        Diag.Axes.DepthTop.Title.Font.Shadow.Brush.Visible = True
        Diag.Axes.DepthTop.Title.Font.Size = 11
        Diag.Axes.DepthTop.Title.Font.SizeFloat = 11F
        Diag.Axes.DepthTop.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.DepthTop.Title.ImageBevel.Brush.Solid = True
        Diag.Axes.DepthTop.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.DepthTop.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.DepthTop.Title.Shadow.Brush.Solid = True
        Diag.Axes.DepthTop.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Labels.Brush.Color = Drawing.Color.White
        Diag.Axes.Left.Labels.Brush.Solid = True
        Diag.Axes.Left.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Left.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Left.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Axes.Left.Labels.Font.Brush.Solid = True
        Diag.Axes.Left.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Left.Labels.Font.Shadow.Brush.Solid = True
        Diag.Axes.Left.Labels.Font.Shadow.Brush.Visible = True
        Diag.Axes.Left.Labels.Font.Size = 9
        Diag.Axes.Left.Labels.Font.SizeFloat = 9F
        Diag.Axes.Left.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Left.Labels.ImageBevel.Brush.Solid = True
        Diag.Axes.Left.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Left.Labels.Shadow.Brush.Solid = True
        Diag.Axes.Left.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Title.Brush.Color = Drawing.Color.Silver
        Diag.Axes.Left.Title.Brush.Solid = True
        Diag.Axes.Left.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Left.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Left.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Axes.Left.Title.Font.Brush.Solid = True
        Diag.Axes.Left.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Left.Title.Font.Shadow.Brush.Solid = True
        Diag.Axes.Left.Title.Font.Shadow.Brush.Visible = True
        Diag.Axes.Left.Title.Font.Size = 11
        Diag.Axes.Left.Title.Font.SizeFloat = 11F
        Diag.Axes.Left.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Left.Title.ImageBevel.Brush.Solid = True
        Diag.Axes.Left.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Left.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Left.Title.Shadow.Brush.Solid = True
        Diag.Axes.Left.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Labels.Brush.Color = Drawing.Color.White
        Diag.Axes.Right.Labels.Brush.Solid = True
        Diag.Axes.Right.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Right.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Right.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Axes.Right.Labels.Font.Brush.Solid = True
        Diag.Axes.Right.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Right.Labels.Font.Shadow.Brush.Solid = True
        Diag.Axes.Right.Labels.Font.Shadow.Brush.Visible = True
        Diag.Axes.Right.Labels.Font.Size = 9
        Diag.Axes.Right.Labels.Font.SizeFloat = 9F
        Diag.Axes.Right.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Right.Labels.ImageBevel.Brush.Solid = True
        Diag.Axes.Right.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Right.Labels.Shadow.Brush.Solid = True
        Diag.Axes.Right.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Title.Brush.Color = Drawing.Color.Silver
        Diag.Axes.Right.Title.Brush.Solid = True
        Diag.Axes.Right.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Right.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Right.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Axes.Right.Title.Font.Brush.Solid = True
        Diag.Axes.Right.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Right.Title.Font.Shadow.Brush.Solid = True
        Diag.Axes.Right.Title.Font.Shadow.Brush.Visible = True
        Diag.Axes.Right.Title.Font.Size = 11
        Diag.Axes.Right.Title.Font.SizeFloat = 11F
        Diag.Axes.Right.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Right.Title.ImageBevel.Brush.Solid = True
        Diag.Axes.Right.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Right.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Right.Title.Shadow.Brush.Solid = True
        Diag.Axes.Right.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Labels.Brush.Color = Drawing.Color.White
        Diag.Axes.Top.Labels.Brush.Solid = True
        Diag.Axes.Top.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Top.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Top.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Axes.Top.Labels.Font.Brush.Solid = True
        Diag.Axes.Top.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Top.Labels.Font.Shadow.Brush.Solid = True
        Diag.Axes.Top.Labels.Font.Shadow.Brush.Visible = True
        Diag.Axes.Top.Labels.Font.Size = 9
        Diag.Axes.Top.Labels.Font.SizeFloat = 9F
        Diag.Axes.Top.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Top.Labels.ImageBevel.Brush.Solid = True
        Diag.Axes.Top.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Top.Labels.Shadow.Brush.Solid = True
        Diag.Axes.Top.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Title.Brush.Color = Drawing.Color.Silver
        Diag.Axes.Top.Title.Brush.Solid = True
        Diag.Axes.Top.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Axes.Top.Title.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Axes.Top.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Axes.Top.Title.Font.Brush.Solid = True
        Diag.Axes.Top.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Top.Title.Font.Shadow.Brush.Solid = True
        Diag.Axes.Top.Title.Font.Shadow.Brush.Visible = True
        Diag.Axes.Top.Title.Font.Size = 11
        Diag.Axes.Top.Title.Font.SizeFloat = 11F
        Diag.Axes.Top.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Axes.Top.Title.ImageBevel.Brush.Solid = True
        Diag.Axes.Top.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Axes.Top.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Axes.Top.Title.Shadow.Brush.Solid = True
        Diag.Axes.Top.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Footer.Brush.Color = Drawing.Color.Silver
        Diag.Footer.Brush.Solid = True
        Diag.Footer.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Footer.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Footer.Font.Brush.Color = Drawing.Color.Red
        Diag.Footer.Font.Brush.Solid = True
        Diag.Footer.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Footer.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Footer.Font.Shadow.Brush.Solid = True
        Diag.Footer.Font.Shadow.Brush.Visible = True
        Diag.Footer.Font.Size = 8
        Diag.Footer.Font.SizeFloat = 8F
        Diag.Footer.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Footer.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Footer.ImageBevel.Brush.Solid = True
        Diag.Footer.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Footer.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Footer.Shadow.Brush.Solid = True
        Diag.Footer.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Header.Brush.Color = Drawing.Color.FromArgb(CByte(192), CByte(192), CByte(192))
        Diag.Header.Brush.Solid = True
        Diag.Header.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Header.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Header.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.Header.Font.Brush.Solid = True
        Diag.Header.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Header.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Header.Font.Shadow.Brush.Solid = True
        Diag.Header.Font.Shadow.Brush.Visible = True
        Diag.Header.Font.Size = 12
        Diag.Header.Font.SizeFloat = 12F
        Diag.Header.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Header.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Header.ImageBevel.Brush.Solid = True
        Diag.Header.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Header.Shadow.Brush.Color = Drawing.Color.FromArgb(CByte(169), CByte(169), CByte(169))
        Diag.Header.Shadow.Brush.Solid = True
        Diag.Header.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Brush.Color = Drawing.Color.White
        Diag.Legend.Brush.Solid = True
        Diag.Legend.Brush.Visible = True
        Diag.Legend.CheckBoxes = True
        ' 
        ' 
        ' 
        Diag.Legend.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.Legend.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Diag.Legend.Font.Brush.Solid = True
        Diag.Legend.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Legend.Font.Shadow.Brush.Solid = True
        Diag.Legend.Font.Shadow.Brush.Visible = True
        Diag.Legend.Font.Size = 9
        Diag.Legend.Font.SizeFloat = 9F
        Diag.Legend.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Legend.ImageBevel.Brush.Solid = True
        Diag.Legend.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Shadow.Brush.Color = Drawing.Color.FromArgb(CByte(0), CByte(0), CByte(0))
        Diag.Legend.Shadow.Brush.Solid = True
        Diag.Legend.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Symbol.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Legend.Symbol.Shadow.Brush.Solid = True
        Diag.Legend.Symbol.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Title.Brush.Color = Drawing.Color.White
        Diag.Legend.Title.Brush.Solid = True
        Diag.Legend.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.Legend.Title.Font.Bold = True
        ' 
        ' 
        ' 
        Diag.Legend.Title.Font.Brush.Color = Drawing.Color.Black
        Diag.Legend.Title.Font.Brush.Solid = True
        Diag.Legend.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Legend.Title.Font.Shadow.Brush.Solid = True
        Diag.Legend.Title.Font.Shadow.Brush.Visible = True
        Diag.Legend.Title.Font.Size = 8
        Diag.Legend.Title.Font.SizeFloat = 8F
        Diag.Legend.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Bold
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Legend.Title.ImageBevel.Brush.Solid = True
        Diag.Legend.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Legend.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Legend.Title.Shadow.Brush.Solid = True
        Diag.Legend.Title.Shadow.Brush.Visible = True
        Diag.Location = New System.Drawing.Point(14, 38)
        Diag.Margin = New Padding(4, 3, 4, 3)
        Diag.Name = "Diag"
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Panel.Brush.Color = Drawing.Color.FromArgb(CByte(255), CByte(255), CByte(255))
        Diag.Panel.Brush.Solid = True
        Diag.Panel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Panel.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Panel.ImageBevel.Brush.Solid = True
        Diag.Panel.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Panel.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Panel.Shadow.Brush.Solid = True
        Diag.Panel.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        Margins1.Bottom = 100
        Margins1.Left = 100
        Margins1.Right = 100
        Margins1.Top = 100
        Diag.Printer.Margins = Margins1
        Diag.Size = New System.Drawing.Size(713, 479)
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubFooter.Brush.Color = Drawing.Color.Silver
        Diag.SubFooter.Brush.Solid = True
        Diag.SubFooter.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.SubFooter.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.SubFooter.Font.Brush.Color = Drawing.Color.Red
        Diag.SubFooter.Font.Brush.Solid = True
        Diag.SubFooter.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubFooter.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.SubFooter.Font.Shadow.Brush.Solid = True
        Diag.SubFooter.Font.Shadow.Brush.Visible = True
        Diag.SubFooter.Font.Size = 8
        Diag.SubFooter.Font.SizeFloat = 8F
        Diag.SubFooter.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubFooter.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.SubFooter.ImageBevel.Brush.Solid = True
        Diag.SubFooter.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubFooter.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.SubFooter.Shadow.Brush.Solid = True
        Diag.SubFooter.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubHeader.Brush.Color = Drawing.Color.FromArgb(CByte(192), CByte(192), CByte(192))
        Diag.SubHeader.Brush.Solid = True
        Diag.SubHeader.Brush.Visible = True
        ' 
        ' 
        ' 
        Diag.SubHeader.Font.Bold = False
        ' 
        ' 
        ' 
        Diag.SubHeader.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        Diag.SubHeader.Font.Brush.Solid = True
        Diag.SubHeader.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubHeader.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.SubHeader.Font.Shadow.Brush.Solid = True
        Diag.SubHeader.Font.Shadow.Brush.Visible = True
        Diag.SubHeader.Font.Size = 12
        Diag.SubHeader.Font.SizeFloat = 12F
        Diag.SubHeader.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubHeader.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.SubHeader.ImageBevel.Brush.Solid = True
        Diag.SubHeader.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.SubHeader.Shadow.Brush.Color = Drawing.Color.FromArgb(CByte(169), CByte(169), CByte(169))
        Diag.SubHeader.Shadow.Brush.Solid = True
        Diag.SubHeader.Shadow.Brush.Visible = True
        Diag.TabIndex = 4
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Back.Brush.Color = Drawing.Color.Silver
        Diag.Walls.Back.Brush.Solid = True
        Diag.Walls.Back.Brush.Visible = False
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Back.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Walls.Back.ImageBevel.Brush.Solid = True
        Diag.Walls.Back.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Back.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Walls.Back.Shadow.Brush.Solid = True
        Diag.Walls.Back.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Bottom.Brush.Color = Drawing.Color.White
        Diag.Walls.Bottom.Brush.Solid = True
        Diag.Walls.Bottom.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Bottom.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Walls.Bottom.ImageBevel.Brush.Solid = True
        Diag.Walls.Bottom.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Bottom.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Walls.Bottom.Shadow.Brush.Solid = True
        Diag.Walls.Bottom.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Left.Brush.Color = Drawing.Color.LightYellow
        Diag.Walls.Left.Brush.Solid = True
        Diag.Walls.Left.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Left.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Walls.Left.ImageBevel.Brush.Solid = True
        Diag.Walls.Left.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Left.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Walls.Left.Shadow.Brush.Solid = True
        Diag.Walls.Left.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Right.Brush.Color = Drawing.Color.LightYellow
        Diag.Walls.Right.Brush.Solid = True
        Diag.Walls.Right.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Right.ImageBevel.Brush.Color = Drawing.Color.LightGray
        Diag.Walls.Right.ImageBevel.Brush.Solid = True
        Diag.Walls.Right.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Walls.Right.Shadow.Brush.Color = Drawing.Color.DarkGray
        Diag.Walls.Right.Shadow.Brush.Solid = True
        Diag.Walls.Right.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        Diag.Zoom.Brush.Color = Drawing.Color.LightBlue
        Diag.Zoom.Brush.Solid = True
        Diag.Zoom.Brush.Visible = True
        ' 
        ' CustomPlot
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(741, 562)
        Controls.Add(Diag)
        Controls.Add(Label2)
        Controls.Add(ComboBox_ObjectiveFunctions)
        Controls.Add(Label1)
        Controls.Add(ComboBox_OptParameters)
        Icon = CType(resources.GetObject("$this.Icon"), Drawing.Icon)
        Margin = New Padding(4, 3, 4, 3)
        Name = "CustomPlot"
        Text = "Custom Plot"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents ComboBox_OptParameters As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboBox_ObjectiveFunctions As System.Windows.Forms.ComboBox
    Friend WithEvents Diag As Diagramm
End Class
