<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataStreamPanelForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DataStreamPanelForm))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.BackStatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SendNumNameStatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SendNumValueStatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ReceNumNameStatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ReceNumValueStatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.CleanScreenBtn = New System.Windows.Forms.ToolStripButton()
        Me.CleanCountBtn = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.AutoCleanButton = New System.Windows.Forms.ToolStripButton()
        Me.DateButton = New System.Windows.Forms.ToolStripButton()
        Me.FrameButton = New System.Windows.Forms.ToolStripButton()
        Me.OxButton = New System.Windows.Forms.ToolStripButton()
        Me.FenGeButton = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PauseButton = New System.Windows.Forms.ToolStripButton()
        Me.AllowTopButton = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.HexButton = New System.Windows.Forms.ToolStripButton()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.StrCodeCombox = New System.Windows.Forms.ToolStripComboBox()
        Me.StatusStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BackStatusLabel, Me.SendNumNameStatusLabel, Me.SendNumValueStatusLabel, Me.ToolStripStatusLabel1, Me.ReceNumNameStatusLabel, Me.ReceNumValueStatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 460)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1141, 22)
        Me.StatusStrip1.TabIndex = 0
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'BackStatusLabel
        '
        Me.BackStatusLabel.Name = "BackStatusLabel"
        Me.BackStatusLabel.Size = New System.Drawing.Size(12, 17)
        Me.BackStatusLabel.Text = " "
        '
        'SendNumNameStatusLabel
        '
        Me.SendNumNameStatusLabel.Name = "SendNumNameStatusLabel"
        Me.SendNumNameStatusLabel.Size = New System.Drawing.Size(40, 17)
        Me.SendNumNameStatusLabel.Text = "name"
        '
        'SendNumValueStatusLabel
        '
        Me.SendNumValueStatusLabel.BackColor = System.Drawing.SystemColors.Control
        Me.SendNumValueStatusLabel.DoubleClickEnabled = True
        Me.SendNumValueStatusLabel.Name = "SendNumValueStatusLabel"
        Me.SendNumValueStatusLabel.Size = New System.Drawing.Size(12, 17)
        Me.SendNumValueStatusLabel.Text = " "
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(19, 17)
        Me.ToolStripStatusLabel1.Text = " | "
        '
        'ReceNumNameStatusLabel
        '
        Me.ReceNumNameStatusLabel.Name = "ReceNumNameStatusLabel"
        Me.ReceNumNameStatusLabel.Size = New System.Drawing.Size(40, 17)
        Me.ReceNumNameStatusLabel.Text = "name"
        '
        'ReceNumValueStatusLabel
        '
        Me.ReceNumValueStatusLabel.DoubleClickEnabled = True
        Me.ReceNumValueStatusLabel.Name = "ReceNumValueStatusLabel"
        Me.ReceNumValueStatusLabel.Size = New System.Drawing.Size(12, 17)
        Me.ReceNumValueStatusLabel.Text = " "
        '
        'ToolStrip1
        '
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(32, 32)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CleanScreenBtn, Me.CleanCountBtn, Me.ToolStripSeparator1, Me.AutoCleanButton, Me.DateButton, Me.FrameButton, Me.OxButton, Me.FenGeButton, Me.ToolStripSeparator2, Me.PauseButton, Me.AllowTopButton, Me.ToolStripSeparator3, Me.HexButton, Me.StrCodeCombox})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1141, 39)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'CleanScreenBtn
        '
        Me.CleanScreenBtn.Image = CType(resources.GetObject("CleanScreenBtn.Image"), System.Drawing.Image)
        Me.CleanScreenBtn.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CleanScreenBtn.Name = "CleanScreenBtn"
        Me.CleanScreenBtn.Size = New System.Drawing.Size(48, 36)
        Me.CleanScreenBtn.Text = " "
        '
        'CleanCountBtn
        '
        Me.CleanCountBtn.Image = CType(resources.GetObject("CleanCountBtn.Image"), System.Drawing.Image)
        Me.CleanCountBtn.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CleanCountBtn.Name = "CleanCountBtn"
        Me.CleanCountBtn.Size = New System.Drawing.Size(48, 36)
        Me.CleanCountBtn.Text = " "
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 39)
        '
        'AutoCleanButton
        '
        Me.AutoCleanButton.Image = CType(resources.GetObject("AutoCleanButton.Image"), System.Drawing.Image)
        Me.AutoCleanButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.AutoCleanButton.Name = "AutoCleanButton"
        Me.AutoCleanButton.Size = New System.Drawing.Size(48, 36)
        Me.AutoCleanButton.Text = " "
        '
        'DateButton
        '
        Me.DateButton.Image = CType(resources.GetObject("DateButton.Image"), System.Drawing.Image)
        Me.DateButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.DateButton.Name = "DateButton"
        Me.DateButton.Size = New System.Drawing.Size(48, 36)
        Me.DateButton.Text = " "
        '
        'FrameButton
        '
        Me.FrameButton.Image = CType(resources.GetObject("FrameButton.Image"), System.Drawing.Image)
        Me.FrameButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.FrameButton.Name = "FrameButton"
        Me.FrameButton.Size = New System.Drawing.Size(48, 36)
        Me.FrameButton.Text = " "
        '
        'OxButton
        '
        Me.OxButton.Image = CType(resources.GetObject("OxButton.Image"), System.Drawing.Image)
        Me.OxButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.OxButton.Name = "OxButton"
        Me.OxButton.Size = New System.Drawing.Size(48, 36)
        Me.OxButton.Text = " "
        '
        'FenGeButton
        '
        Me.FenGeButton.Image = CType(resources.GetObject("FenGeButton.Image"), System.Drawing.Image)
        Me.FenGeButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.FenGeButton.Name = "FenGeButton"
        Me.FenGeButton.Size = New System.Drawing.Size(48, 36)
        Me.FenGeButton.Text = " "
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 39)
        '
        'PauseButton
        '
        Me.PauseButton.Image = CType(resources.GetObject("PauseButton.Image"), System.Drawing.Image)
        Me.PauseButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.PauseButton.Name = "PauseButton"
        Me.PauseButton.Size = New System.Drawing.Size(48, 36)
        Me.PauseButton.Text = " "
        '
        'AllowTopButton
        '
        Me.AllowTopButton.Image = CType(resources.GetObject("AllowTopButton.Image"), System.Drawing.Image)
        Me.AllowTopButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.AllowTopButton.Name = "AllowTopButton"
        Me.AllowTopButton.Size = New System.Drawing.Size(48, 36)
        Me.AllowTopButton.Text = " "
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 39)
        '
        'HexButton
        '
        Me.HexButton.Image = CType(resources.GetObject("HexButton.Image"), System.Drawing.Image)
        Me.HexButton.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.HexButton.Name = "HexButton"
        Me.HexButton.Size = New System.Drawing.Size(48, 36)
        Me.HexButton.Text = " "
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RichTextBox1.Location = New System.Drawing.Point(0, 39)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.Size = New System.Drawing.Size(1141, 421)
        Me.RichTextBox1.TabIndex = 2
        Me.RichTextBox1.Text = ""
        '
        'StrCodeCombox
        '
        Me.StrCodeCombox.Name = "StrCodeCombox"
        Me.StrCodeCombox.Size = New System.Drawing.Size(121, 39)
        '
        'DataStreamPanelForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1141, 482)
        Me.Controls.Add(Me.RichTextBox1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Name = "DataStreamPanelForm"
        Me.Text = "DataStreamPanelForm"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents RichTextBox1 As System.Windows.Forms.RichTextBox
    Friend WithEvents CleanScreenBtn As System.Windows.Forms.ToolStripButton
    Friend WithEvents BackStatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents SendNumNameStatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents SendNumValueStatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ReceNumNameStatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ReceNumValueStatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents CleanCountBtn As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents AutoCleanButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents DateButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents FrameButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents OxButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents FenGeButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents PauseButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents HexButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents AllowTopButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripStatusLabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents StrCodeCombox As System.Windows.Forms.ToolStripComboBox
End Class
