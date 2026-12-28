<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ParameterSampling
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
        TChart1 = New Steema.TeeChart.TChart()
        Button_Generate = New Button()
        NumericUpDown1 = New NumericUpDown()
        Label1 = New Label()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TChart1
        ' 
        TChart1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Grid.DrawEvery = 1
        TChart1.Axes.Bottom.Grid.Visible = True
        TChart1.Axes.Bottom.Increment = 0.1R
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Labels.Brush.Color = Drawing.Color.White
        TChart1.Axes.Bottom.Labels.Brush.Solid = True
        TChart1.Axes.Bottom.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Axes.Bottom.Labels.Font.Brush.Solid = True
        TChart1.Axes.Bottom.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Bottom.Labels.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Bottom.Labels.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Bottom.Labels.Font.Size = 9
        TChart1.Axes.Bottom.Labels.Font.SizeFloat = 9F
        TChart1.Axes.Bottom.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Bottom.Labels.ImageBevel.Brush.Solid = True
        TChart1.Axes.Bottom.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Bottom.Labels.Shadow.Brush.Solid = True
        TChart1.Axes.Bottom.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Title.Brush.Color = Drawing.Color.Silver
        TChart1.Axes.Bottom.Title.Brush.Solid = True
        TChart1.Axes.Bottom.Title.Brush.Visible = True
        TChart1.Axes.Bottom.Title.Caption = "Parameter 1"
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Title.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Axes.Bottom.Title.Font.Brush.Solid = True
        TChart1.Axes.Bottom.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Bottom.Title.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Bottom.Title.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Bottom.Title.Font.Size = 11
        TChart1.Axes.Bottom.Title.Font.SizeFloat = 11F
        TChart1.Axes.Bottom.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Bottom.Title.ImageBevel.Brush.Solid = True
        TChart1.Axes.Bottom.Title.ImageBevel.Brush.Visible = True
        TChart1.Axes.Bottom.Title.Lines = New String() {"Parameter 1"}
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Bottom.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Bottom.Title.Shadow.Brush.Solid = True
        TChart1.Axes.Bottom.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Labels.Brush.Color = Drawing.Color.White
        TChart1.Axes.Depth.Labels.Brush.Solid = True
        TChart1.Axes.Depth.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Axes.Depth.Labels.Font.Brush.Solid = True
        TChart1.Axes.Depth.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Depth.Labels.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Depth.Labels.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Depth.Labels.Font.Size = 9
        TChart1.Axes.Depth.Labels.Font.SizeFloat = 9F
        TChart1.Axes.Depth.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Depth.Labels.ImageBevel.Brush.Solid = True
        TChart1.Axes.Depth.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Depth.Labels.Shadow.Brush.Solid = True
        TChart1.Axes.Depth.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Title.Brush.Color = Drawing.Color.Silver
        TChart1.Axes.Depth.Title.Brush.Solid = True
        TChart1.Axes.Depth.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Title.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Axes.Depth.Title.Font.Brush.Solid = True
        TChart1.Axes.Depth.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Depth.Title.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Depth.Title.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Depth.Title.Font.Size = 11
        TChart1.Axes.Depth.Title.Font.SizeFloat = 11F
        TChart1.Axes.Depth.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Depth.Title.ImageBevel.Brush.Solid = True
        TChart1.Axes.Depth.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Depth.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Depth.Title.Shadow.Brush.Solid = True
        TChart1.Axes.Depth.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Labels.Brush.Color = Drawing.Color.White
        TChart1.Axes.DepthTop.Labels.Brush.Solid = True
        TChart1.Axes.DepthTop.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Axes.DepthTop.Labels.Font.Brush.Solid = True
        TChart1.Axes.DepthTop.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.DepthTop.Labels.Font.Shadow.Brush.Solid = True
        TChart1.Axes.DepthTop.Labels.Font.Shadow.Brush.Visible = True
        TChart1.Axes.DepthTop.Labels.Font.Size = 9
        TChart1.Axes.DepthTop.Labels.Font.SizeFloat = 9F
        TChart1.Axes.DepthTop.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.DepthTop.Labels.ImageBevel.Brush.Solid = True
        TChart1.Axes.DepthTop.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.DepthTop.Labels.Shadow.Brush.Solid = True
        TChart1.Axes.DepthTop.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Title.Brush.Color = Drawing.Color.Silver
        TChart1.Axes.DepthTop.Title.Brush.Solid = True
        TChart1.Axes.DepthTop.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Title.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Axes.DepthTop.Title.Font.Brush.Solid = True
        TChart1.Axes.DepthTop.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.DepthTop.Title.Font.Shadow.Brush.Solid = True
        TChart1.Axes.DepthTop.Title.Font.Shadow.Brush.Visible = True
        TChart1.Axes.DepthTop.Title.Font.Size = 11
        TChart1.Axes.DepthTop.Title.Font.SizeFloat = 11F
        TChart1.Axes.DepthTop.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.DepthTop.Title.ImageBevel.Brush.Solid = True
        TChart1.Axes.DepthTop.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.DepthTop.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.DepthTop.Title.Shadow.Brush.Solid = True
        TChart1.Axes.DepthTop.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Grid.DrawEvery = 1
        TChart1.Axes.Left.Increment = 0.1R
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Labels.Brush.Color = Drawing.Color.White
        TChart1.Axes.Left.Labels.Brush.Solid = True
        TChart1.Axes.Left.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Axes.Left.Labels.Font.Brush.Solid = True
        TChart1.Axes.Left.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Left.Labels.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Left.Labels.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Left.Labels.Font.Size = 9
        TChart1.Axes.Left.Labels.Font.SizeFloat = 9F
        TChart1.Axes.Left.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Left.Labels.ImageBevel.Brush.Solid = True
        TChart1.Axes.Left.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Left.Labels.Shadow.Brush.Solid = True
        TChart1.Axes.Left.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Title.Brush.Color = Drawing.Color.Silver
        TChart1.Axes.Left.Title.Brush.Solid = True
        TChart1.Axes.Left.Title.Brush.Visible = True
        TChart1.Axes.Left.Title.Caption = "Parameter 2"
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Title.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Axes.Left.Title.Font.Brush.Solid = True
        TChart1.Axes.Left.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Left.Title.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Left.Title.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Left.Title.Font.Size = 11
        TChart1.Axes.Left.Title.Font.SizeFloat = 11F
        TChart1.Axes.Left.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Left.Title.ImageBevel.Brush.Solid = True
        TChart1.Axes.Left.Title.ImageBevel.Brush.Visible = True
        TChart1.Axes.Left.Title.Lines = New String() {"Parameter 2"}
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Left.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Left.Title.Shadow.Brush.Solid = True
        TChart1.Axes.Left.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Labels.Brush.Color = Drawing.Color.White
        TChart1.Axes.Right.Labels.Brush.Solid = True
        TChart1.Axes.Right.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Axes.Right.Labels.Font.Brush.Solid = True
        TChart1.Axes.Right.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Right.Labels.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Right.Labels.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Right.Labels.Font.Size = 9
        TChart1.Axes.Right.Labels.Font.SizeFloat = 9F
        TChart1.Axes.Right.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Right.Labels.ImageBevel.Brush.Solid = True
        TChart1.Axes.Right.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Right.Labels.Shadow.Brush.Solid = True
        TChart1.Axes.Right.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Title.Brush.Color = Drawing.Color.Silver
        TChart1.Axes.Right.Title.Brush.Solid = True
        TChart1.Axes.Right.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Title.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Axes.Right.Title.Font.Brush.Solid = True
        TChart1.Axes.Right.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Right.Title.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Right.Title.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Right.Title.Font.Size = 11
        TChart1.Axes.Right.Title.Font.SizeFloat = 11F
        TChart1.Axes.Right.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Right.Title.ImageBevel.Brush.Solid = True
        TChart1.Axes.Right.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Right.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Right.Title.Shadow.Brush.Solid = True
        TChart1.Axes.Right.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Labels.Brush.Color = Drawing.Color.White
        TChart1.Axes.Top.Labels.Brush.Solid = True
        TChart1.Axes.Top.Labels.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Labels.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Labels.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Axes.Top.Labels.Font.Brush.Solid = True
        TChart1.Axes.Top.Labels.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Labels.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Top.Labels.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Top.Labels.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Top.Labels.Font.Size = 9
        TChart1.Axes.Top.Labels.Font.SizeFloat = 9F
        TChart1.Axes.Top.Labels.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Labels.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Top.Labels.ImageBevel.Brush.Solid = True
        TChart1.Axes.Top.Labels.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Labels.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Top.Labels.Shadow.Brush.Solid = True
        TChart1.Axes.Top.Labels.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Title.Brush.Color = Drawing.Color.Silver
        TChart1.Axes.Top.Title.Brush.Solid = True
        TChart1.Axes.Top.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Title.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Title.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Axes.Top.Title.Font.Brush.Solid = True
        TChart1.Axes.Top.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Top.Title.Font.Shadow.Brush.Solid = True
        TChart1.Axes.Top.Title.Font.Shadow.Brush.Visible = True
        TChart1.Axes.Top.Title.Font.Size = 11
        TChart1.Axes.Top.Title.Font.SizeFloat = 11F
        TChart1.Axes.Top.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Axes.Top.Title.ImageBevel.Brush.Solid = True
        TChart1.Axes.Top.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Axes.Top.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Axes.Top.Title.Shadow.Brush.Solid = True
        TChart1.Axes.Top.Title.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Footer.Brush.Color = Drawing.Color.Silver
        TChart1.Footer.Brush.Solid = True
        TChart1.Footer.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Footer.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Footer.Font.Brush.Color = Drawing.Color.Red
        TChart1.Footer.Font.Brush.Solid = True
        TChart1.Footer.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Footer.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Footer.Font.Shadow.Brush.Solid = True
        TChart1.Footer.Font.Shadow.Brush.Visible = True
        TChart1.Footer.Font.Size = 8
        TChart1.Footer.Font.SizeFloat = 8F
        TChart1.Footer.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Footer.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Footer.ImageBevel.Brush.Solid = True
        TChart1.Footer.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Footer.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Footer.Shadow.Brush.Solid = True
        TChart1.Footer.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Header.Brush.Color = Drawing.Color.FromArgb(CByte(192), CByte(192), CByte(192))
        TChart1.Header.Brush.Solid = True
        TChart1.Header.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Header.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Header.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.Header.Font.Brush.Solid = True
        TChart1.Header.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Header.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Header.Font.Shadow.Brush.Solid = True
        TChart1.Header.Font.Shadow.Brush.Visible = True
        TChart1.Header.Font.Size = 12
        TChart1.Header.Font.SizeFloat = 12F
        TChart1.Header.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Header.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Header.ImageBevel.Brush.Solid = True
        TChart1.Header.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Header.Shadow.Brush.Color = Drawing.Color.FromArgb(CByte(169), CByte(169), CByte(169))
        TChart1.Header.Shadow.Brush.Solid = True
        TChart1.Header.Shadow.Brush.Visible = True
        TChart1.Header.Visible = False
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Brush.Color = Drawing.Color.White
        TChart1.Legend.Brush.Solid = True
        TChart1.Legend.Brush.Visible = True
        TChart1.Legend.CheckBoxes = True
        ' 
        ' 
        ' 
        TChart1.Legend.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.Legend.Font.Brush.Color = Drawing.Color.FromArgb(CByte(64), CByte(64), CByte(64))
        TChart1.Legend.Font.Brush.Solid = True
        TChart1.Legend.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Legend.Font.Shadow.Brush.Solid = True
        TChart1.Legend.Font.Shadow.Brush.Visible = True
        TChart1.Legend.Font.Size = 9
        TChart1.Legend.Font.SizeFloat = 9F
        TChart1.Legend.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Legend.ImageBevel.Brush.Solid = True
        TChart1.Legend.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Shadow.Brush.Color = Drawing.Color.FromArgb(CByte(0), CByte(0), CByte(0))
        TChart1.Legend.Shadow.Brush.Solid = True
        TChart1.Legend.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Symbol.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Legend.Symbol.Shadow.Brush.Solid = True
        TChart1.Legend.Symbol.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Title.Brush.Color = Drawing.Color.White
        TChart1.Legend.Title.Brush.Solid = True
        TChart1.Legend.Title.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.Legend.Title.Font.Bold = True
        ' 
        ' 
        ' 
        TChart1.Legend.Title.Font.Brush.Color = Drawing.Color.Black
        TChart1.Legend.Title.Font.Brush.Solid = True
        TChart1.Legend.Title.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Title.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Legend.Title.Font.Shadow.Brush.Solid = True
        TChart1.Legend.Title.Font.Shadow.Brush.Visible = True
        TChart1.Legend.Title.Font.Size = 8
        TChart1.Legend.Title.Font.SizeFloat = 8F
        TChart1.Legend.Title.Font.Style = Steema.TeeChart.Drawing.FontStyle.Bold
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Title.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Legend.Title.ImageBevel.Brush.Solid = True
        TChart1.Legend.Title.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Legend.Title.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Legend.Title.Shadow.Brush.Solid = True
        TChart1.Legend.Title.Shadow.Brush.Visible = True
        TChart1.Location = New System.Drawing.Point(14, 14)
        TChart1.Margin = New Padding(4, 3, 4, 3)
        TChart1.Name = "TChart1"
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Panel.Brush.Color = Drawing.Color.FromArgb(CByte(255), CByte(255), CByte(255))
        TChart1.Panel.Brush.Solid = True
        TChart1.Panel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Panel.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Panel.ImageBevel.Brush.Solid = True
        TChart1.Panel.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Panel.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Panel.Shadow.Brush.Solid = True
        TChart1.Panel.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        Margins1.Bottom = 100
        Margins1.Left = 100
        Margins1.Right = 100
        Margins1.Top = 100
        TChart1.Printer.Margins = Margins1
        TChart1.Size = New System.Drawing.Size(905, 450)
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubFooter.Brush.Color = Drawing.Color.Silver
        TChart1.SubFooter.Brush.Solid = True
        TChart1.SubFooter.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.SubFooter.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.SubFooter.Font.Brush.Color = Drawing.Color.Red
        TChart1.SubFooter.Font.Brush.Solid = True
        TChart1.SubFooter.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubFooter.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.SubFooter.Font.Shadow.Brush.Solid = True
        TChart1.SubFooter.Font.Shadow.Brush.Visible = True
        TChart1.SubFooter.Font.Size = 8
        TChart1.SubFooter.Font.SizeFloat = 8F
        TChart1.SubFooter.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubFooter.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.SubFooter.ImageBevel.Brush.Solid = True
        TChart1.SubFooter.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubFooter.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.SubFooter.Shadow.Brush.Solid = True
        TChart1.SubFooter.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubHeader.Brush.Color = Drawing.Color.FromArgb(CByte(192), CByte(192), CByte(192))
        TChart1.SubHeader.Brush.Solid = True
        TChart1.SubHeader.Brush.Visible = True
        ' 
        ' 
        ' 
        TChart1.SubHeader.Font.Bold = False
        ' 
        ' 
        ' 
        TChart1.SubHeader.Font.Brush.Color = Drawing.Color.FromArgb(CByte(128), CByte(128), CByte(128))
        TChart1.SubHeader.Font.Brush.Solid = True
        TChart1.SubHeader.Font.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubHeader.Font.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.SubHeader.Font.Shadow.Brush.Solid = True
        TChart1.SubHeader.Font.Shadow.Brush.Visible = True
        TChart1.SubHeader.Font.Size = 12
        TChart1.SubHeader.Font.SizeFloat = 12F
        TChart1.SubHeader.Font.Style = Steema.TeeChart.Drawing.FontStyle.Regular
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubHeader.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.SubHeader.ImageBevel.Brush.Solid = True
        TChart1.SubHeader.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.SubHeader.Shadow.Brush.Color = Drawing.Color.FromArgb(CByte(169), CByte(169), CByte(169))
        TChart1.SubHeader.Shadow.Brush.Solid = True
        TChart1.SubHeader.Shadow.Brush.Visible = True
        TChart1.TabIndex = 0
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Back.Brush.Color = Drawing.Color.Silver
        TChart1.Walls.Back.Brush.Solid = True
        TChart1.Walls.Back.Brush.Visible = False
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Back.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Walls.Back.ImageBevel.Brush.Solid = True
        TChart1.Walls.Back.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Back.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Walls.Back.Shadow.Brush.Solid = True
        TChart1.Walls.Back.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Bottom.Brush.Color = Drawing.Color.White
        TChart1.Walls.Bottom.Brush.Solid = True
        TChart1.Walls.Bottom.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Bottom.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Walls.Bottom.ImageBevel.Brush.Solid = True
        TChart1.Walls.Bottom.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Bottom.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Walls.Bottom.Shadow.Brush.Solid = True
        TChart1.Walls.Bottom.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Left.Brush.Color = Drawing.Color.LightYellow
        TChart1.Walls.Left.Brush.Solid = True
        TChart1.Walls.Left.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Left.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Walls.Left.ImageBevel.Brush.Solid = True
        TChart1.Walls.Left.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Left.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Walls.Left.Shadow.Brush.Solid = True
        TChart1.Walls.Left.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Right.Brush.Color = Drawing.Color.LightYellow
        TChart1.Walls.Right.Brush.Solid = True
        TChart1.Walls.Right.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Right.ImageBevel.Brush.Color = Drawing.Color.LightGray
        TChart1.Walls.Right.ImageBevel.Brush.Solid = True
        TChart1.Walls.Right.ImageBevel.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Walls.Right.Shadow.Brush.Color = Drawing.Color.DarkGray
        TChart1.Walls.Right.Shadow.Brush.Solid = True
        TChart1.Walls.Right.Shadow.Brush.Visible = True
        ' 
        ' 
        ' 
        ' 
        ' 
        ' 
        TChart1.Zoom.Brush.Color = Drawing.Color.FromArgb(CByte(127), CByte(0), CByte(0), CByte(255))
        TChart1.Zoom.Brush.Solid = True
        TChart1.Zoom.Brush.Visible = False
        ' 
        ' Button_Generate
        ' 
        Button_Generate.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Button_Generate.Location = New System.Drawing.Point(173, 482)
        Button_Generate.Margin = New Padding(4, 3, 4, 3)
        Button_Generate.Name = "Button_Generate"
        Button_Generate.Size = New System.Drawing.Size(88, 27)
        Button_Generate.TabIndex = 1
        Button_Generate.Text = "Generate samples"
        Button_Generate.UseVisualStyleBackColor = True
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        NumericUpDown1.Location = New System.Drawing.Point(122, 482)
        NumericUpDown1.Margin = New Padding(4, 3, 4, 3)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New System.Drawing.Size(43, 23)
        NumericUpDown1.TabIndex = 2
        NumericUpDown1.Value = New Decimal(New Integer() {11, 0, 0, 0})
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(14, 486)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(98, 15)
        Label1.TabIndex = 3
        Label1.Text = "Number of steps:"
        ' 
        ' ParameterSampling
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(933, 519)
        Controls.Add(Label1)
        Controls.Add(NumericUpDown1)
        Controls.Add(Button_Generate)
        Controls.Add(TChart1)
        Margin = New Padding(4, 3, 4, 3)
        Name = "ParameterSampling"
        Text = "Test ParameterSampling"
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents TChart1 As Steema.TeeChart.TChart
    Friend WithEvents Button_Generate As System.Windows.Forms.Button
    Friend WithEvents NumericUpDown1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
