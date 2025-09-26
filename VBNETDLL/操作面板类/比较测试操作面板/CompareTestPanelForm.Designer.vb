<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CompareTestPanelForm
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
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

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改它。
    '不要使用代码编辑器修改它。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CompareTestPanelForm))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.OKCounterLabelName = New System.Windows.Forms.ToolStripStatusLabel()
        Me.OKCounterLabelValue = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel4 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.NGCounterLabelName = New System.Windows.Forms.ToolStripStatusLabel()
        Me.NGCounterLabelValue = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel7 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TOCounterLabelName = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TOCounterLabelValue = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SendCounterLabelName = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SendCounterLabelValue = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel3 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ReceCounterLabelName = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ReceCounterLabelValue = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel5 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.FFNLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.TestModeComboBox = New System.Windows.Forms.ToolStripComboBox()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.TimeOutLabelName = New System.Windows.Forms.ToolStripLabel()
        Me.TimeOutTextBox = New System.Windows.Forms.ToolStripTextBox()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.LoopNumLabelName = New System.Windows.Forms.ToolStripLabel()
        Me.LoopNumTextBox = New System.Windows.Forms.ToolStripTextBox()
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator()
        Me.LoopTimeLabelName = New System.Windows.Forms.ToolStripLabel()
        Me.LoopTimeTextBox = New System.Windows.Forms.ToolStripTextBox()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ErrorProcessLabelName = New System.Windows.Forms.ToolStripLabel()
        Me.ErrorProcessComboBox = New System.Windows.Forms.ToolStripComboBox()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.LoadFileButton = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.CleanBtn = New System.Windows.Forms.ToolStripButton()
        Me.ZeroBtn = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.TestButton = New System.Windows.Forms.ToolStripButton()
        Me.Data_TextBox = New System.Windows.Forms.TextBox()
        Me.StatusStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.OKCounterLabelName, Me.OKCounterLabelValue, Me.ToolStripStatusLabel4, Me.NGCounterLabelName, Me.NGCounterLabelValue, Me.ToolStripStatusLabel7, Me.TOCounterLabelName, Me.TOCounterLabelValue, Me.ToolStripStatusLabel2, Me.SendCounterLabelName, Me.SendCounterLabelValue, Me.ToolStripStatusLabel3, Me.ReceCounterLabelName, Me.ReceCounterLabelValue, Me.ToolStripStatusLabel5, Me.FFNLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 514)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1226, 22)
        Me.StatusStrip1.TabIndex = 0
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(12, 17)
        Me.ToolStripStatusLabel1.Text = " "
        '
        'OKCounterLabelName
        '
        Me.OKCounterLabelName.Name = "OKCounterLabelName"
        Me.OKCounterLabelName.Size = New System.Drawing.Size(68, 17)
        Me.OKCounterLabelName.Text = "成功次数："
        '
        'OKCounterLabelValue
        '
        Me.OKCounterLabelValue.DoubleClickEnabled = True
        Me.OKCounterLabelValue.Name = "OKCounterLabelValue"
        Me.OKCounterLabelValue.Size = New System.Drawing.Size(15, 17)
        Me.OKCounterLabelValue.Text = "0"
        '
        'ToolStripStatusLabel4
        '
        Me.ToolStripStatusLabel4.Name = "ToolStripStatusLabel4"
        Me.ToolStripStatusLabel4.Size = New System.Drawing.Size(19, 17)
        Me.ToolStripStatusLabel4.Text = " | "
        '
        'NGCounterLabelName
        '
        Me.NGCounterLabelName.Name = "NGCounterLabelName"
        Me.NGCounterLabelName.Size = New System.Drawing.Size(68, 17)
        Me.NGCounterLabelName.Text = "失败次数："
        '
        'NGCounterLabelValue
        '
        Me.NGCounterLabelValue.DoubleClickEnabled = True
        Me.NGCounterLabelValue.Name = "NGCounterLabelValue"
        Me.NGCounterLabelValue.Size = New System.Drawing.Size(15, 17)
        Me.NGCounterLabelValue.Text = "0"
        '
        'ToolStripStatusLabel7
        '
        Me.ToolStripStatusLabel7.Name = "ToolStripStatusLabel7"
        Me.ToolStripStatusLabel7.Size = New System.Drawing.Size(19, 17)
        Me.ToolStripStatusLabel7.Text = " | "
        '
        'TOCounterLabelName
        '
        Me.TOCounterLabelName.Name = "TOCounterLabelName"
        Me.TOCounterLabelName.Size = New System.Drawing.Size(68, 17)
        Me.TOCounterLabelName.Text = "超时次数："
        '
        'TOCounterLabelValue
        '
        Me.TOCounterLabelValue.DoubleClickEnabled = True
        Me.TOCounterLabelValue.Name = "TOCounterLabelValue"
        Me.TOCounterLabelValue.Size = New System.Drawing.Size(15, 17)
        Me.TOCounterLabelValue.Text = "0"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(19, 17)
        Me.ToolStripStatusLabel2.Text = " | "
        '
        'SendCounterLabelName
        '
        Me.SendCounterLabelName.Name = "SendCounterLabelName"
        Me.SendCounterLabelName.Size = New System.Drawing.Size(80, 17)
        Me.SendCounterLabelName.Text = "发送字节数："
        '
        'SendCounterLabelValue
        '
        Me.SendCounterLabelValue.DoubleClickEnabled = True
        Me.SendCounterLabelValue.Name = "SendCounterLabelValue"
        Me.SendCounterLabelValue.Size = New System.Drawing.Size(15, 17)
        Me.SendCounterLabelValue.Text = "0"
        '
        'ToolStripStatusLabel3
        '
        Me.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        Me.ToolStripStatusLabel3.Size = New System.Drawing.Size(19, 17)
        Me.ToolStripStatusLabel3.Text = " | "
        '
        'ReceCounterLabelName
        '
        Me.ReceCounterLabelName.Name = "ReceCounterLabelName"
        Me.ReceCounterLabelName.Size = New System.Drawing.Size(80, 17)
        Me.ReceCounterLabelName.Text = "接收字节数："
        '
        'ReceCounterLabelValue
        '
        Me.ReceCounterLabelValue.DoubleClickEnabled = True
        Me.ReceCounterLabelValue.Name = "ReceCounterLabelValue"
        Me.ReceCounterLabelValue.Size = New System.Drawing.Size(15, 17)
        Me.ReceCounterLabelValue.Text = "0"
        '
        'ToolStripStatusLabel5
        '
        Me.ToolStripStatusLabel5.Name = "ToolStripStatusLabel5"
        Me.ToolStripStatusLabel5.Size = New System.Drawing.Size(35, 17)
        Me.ToolStripStatusLabel5.Text = " |     "
        '
        'FFNLabel
        '
        Me.FFNLabel.Name = "FFNLabel"
        Me.FFNLabel.Size = New System.Drawing.Size(12, 17)
        Me.FFNLabel.Text = " "
        '
        'ToolStrip1
        '
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(32, 32)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TestModeComboBox, Me.ToolStripLabel1, Me.ToolStripSeparator3, Me.TimeOutLabelName, Me.TimeOutTextBox, Me.ToolStripSeparator4, Me.LoopNumLabelName, Me.LoopNumTextBox, Me.ToolStripSeparator5, Me.LoopTimeLabelName, Me.LoopTimeTextBox, Me.ToolStripSeparator7, Me.ErrorProcessLabelName, Me.ErrorProcessComboBox, Me.ToolStripSeparator1, Me.LoadFileButton, Me.ToolStripSeparator2, Me.CleanBtn, Me.ZeroBtn, Me.ToolStripSeparator6, Me.TestButton})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1226, 39)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'TestModeComboBox
        '
        Me.TestModeComboBox.Name = "TestModeComboBox"
        Me.TestModeComboBox.Size = New System.Drawing.Size(150, 39)
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(16, 36)
        Me.ToolStripLabel1.Text = "  "
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 39)
        '
        'TimeOutLabelName
        '
        Me.TimeOutLabelName.Name = "TimeOutLabelName"
        Me.TimeOutLabelName.Size = New System.Drawing.Size(93, 36)
        Me.TimeOutLabelName.Text = "超时时间(ms)："
        '
        'TimeOutTextBox
        '
        Me.TimeOutTextBox.Name = "TimeOutTextBox"
        Me.TimeOutTextBox.Size = New System.Drawing.Size(60, 39)
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 39)
        '
        'LoopNumLabelName
        '
        Me.LoopNumLabelName.Name = "LoopNumLabelName"
        Me.LoopNumLabelName.Size = New System.Drawing.Size(68, 36)
        Me.LoopNumLabelName.Text = "循环次数："
        '
        'LoopNumTextBox
        '
        Me.LoopNumTextBox.Name = "LoopNumTextBox"
        Me.LoopNumTextBox.Size = New System.Drawing.Size(60, 39)
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 39)
        '
        'LoopTimeLabelName
        '
        Me.LoopTimeLabelName.Name = "LoopTimeLabelName"
        Me.LoopTimeLabelName.Size = New System.Drawing.Size(93, 36)
        Me.LoopTimeLabelName.Text = "循环间隔(ms)："
        '
        'LoopTimeTextBox
        '
        Me.LoopTimeTextBox.Name = "LoopTimeTextBox"
        Me.LoopTimeTextBox.Size = New System.Drawing.Size(60, 39)
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 39)
        '
        'ErrorProcessLabelName
        '
        Me.ErrorProcessLabelName.Name = "ErrorProcessLabelName"
        Me.ErrorProcessLabelName.Size = New System.Drawing.Size(68, 36)
        Me.ErrorProcessLabelName.Text = "异常处理："
        '
        'ErrorProcessComboBox
        '
        Me.ErrorProcessComboBox.Name = "ErrorProcessComboBox"
        Me.ErrorProcessComboBox.Size = New System.Drawing.Size(80, 39)
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(6, 39)
        '
        'LoadFileButton
        '
        Me.LoadFileButton.Image = CType(resources.GetObject("LoadFileButton.Image"), System.Drawing.Image)
        Me.LoadFileButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.LoadFileButton.Name = "LoadFileButton"
        Me.LoadFileButton.Size = New System.Drawing.Size(92, 36)
        Me.LoadFileButton.Text = "加载文件"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 39)
        '
        'CleanBtn
        '
        Me.CleanBtn.Image = CType(resources.GetObject("CleanBtn.Image"), System.Drawing.Image)
        Me.CleanBtn.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CleanBtn.Name = "CleanBtn"
        Me.CleanBtn.Size = New System.Drawing.Size(68, 36)
        Me.CleanBtn.Text = "清屏"
        '
        'ZeroBtn
        '
        Me.ZeroBtn.Image = CType(resources.GetObject("ZeroBtn.Image"), System.Drawing.Image)
        Me.ZeroBtn.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ZeroBtn.Name = "ZeroBtn"
        Me.ZeroBtn.Size = New System.Drawing.Size(68, 36)
        Me.ZeroBtn.Text = "清零"
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 39)
        '
        'TestButton
        '
        Me.TestButton.Image = CType(resources.GetObject("TestButton.Image"), System.Drawing.Image)
        Me.TestButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.TestButton.Name = "TestButton"
        Me.TestButton.Size = New System.Drawing.Size(92, 36)
        Me.TestButton.Text = "开始测试"
        '
        'Data_TextBox
        '
        Me.Data_TextBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Data_TextBox.Location = New System.Drawing.Point(0, 39)
        Me.Data_TextBox.Multiline = True
        Me.Data_TextBox.Name = "Data_TextBox"
        Me.Data_TextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Data_TextBox.Size = New System.Drawing.Size(1226, 475)
        Me.Data_TextBox.TabIndex = 0
        '
        'CompareTestPanelForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1226, 536)
        Me.Controls.Add(Me.Data_TextBox)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Name = "CompareTestPanelForm"
        Me.Text = "CompareTestPanel"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents TestModeComboBox As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents LoadFileButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripStatusLabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents OKCounterLabelName As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents OKCounterLabelValue As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel4 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents NGCounterLabelName As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents NGCounterLabelValue As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel7 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents TOCounterLabelName As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents TOCounterLabelValue As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents LoopNumLabelName As System.Windows.Forms.ToolStripLabel
    Friend WithEvents LoopNumTextBox As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents LoopTimeLabelName As System.Windows.Forms.ToolStripLabel
    Friend WithEvents LoopTimeTextBox As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents TestButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents Data_TextBox As System.Windows.Forms.TextBox
    Friend WithEvents TimeOutLabelName As System.Windows.Forms.ToolStripLabel
    Friend WithEvents TimeOutTextBox As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripStatusLabel2 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents FFNLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents SendCounterLabelName As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents SendCounterLabelValue As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel3 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ReceCounterLabelName As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ReceCounterLabelValue As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel5 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ZeroBtn As System.Windows.Forms.ToolStripButton
    Friend WithEvents CleanBtn As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ErrorProcessLabelName As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ErrorProcessComboBox As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents ToolStripSeparator7 As System.Windows.Forms.ToolStripSeparator
End Class
