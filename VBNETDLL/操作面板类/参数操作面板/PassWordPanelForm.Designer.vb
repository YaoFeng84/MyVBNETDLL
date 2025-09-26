<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PassWordPanelForm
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
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DisplayKeyCtrl = New System.Windows.Forms.Button()
        Me.PassWordTextCtrl = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.CancelKeyCtrl = New System.Windows.Forms.Button()
        Me.OKKeyCtrl = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 1
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel2, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TableLayoutPanel3, 0, 1)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.64935!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.35065!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(382, 82)
        Me.TableLayoutPanel1.TabIndex = 6
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 3
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.DisplayKeyCtrl, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.PassWordTextCtrl, 1, 0)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(376, 35)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Location = New System.Drawing.Point(3, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(106, 35)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "请输入密码："
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DisplayKeyCtrl
        '
        Me.DisplayKeyCtrl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DisplayKeyCtrl.Location = New System.Drawing.Point(303, 3)
        Me.DisplayKeyCtrl.Name = "DisplayKeyCtrl"
        Me.DisplayKeyCtrl.Size = New System.Drawing.Size(70, 29)
        Me.DisplayKeyCtrl.TabIndex = 2
        Me.DisplayKeyCtrl.Text = "显示/隐藏"
        Me.DisplayKeyCtrl.UseVisualStyleBackColor = True
        '
        'PassWordTextCtrl
        '
        Me.PassWordTextCtrl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PassWordTextCtrl.Font = New System.Drawing.Font("宋体", 12.0!)
        Me.PassWordTextCtrl.Location = New System.Drawing.Point(115, 3)
        Me.PassWordTextCtrl.Name = "PassWordTextCtrl"
        Me.PassWordTextCtrl.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PassWordTextCtrl.Size = New System.Drawing.Size(182, 26)
        Me.PassWordTextCtrl.TabIndex = 1
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 5
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel3.Controls.Add(Me.CancelKeyCtrl, 3, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.OKKeyCtrl, 1, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(3, 44)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(376, 35)
        Me.TableLayoutPanel3.TabIndex = 1
        '
        'CancelKeyCtrl
        '
        Me.CancelKeyCtrl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CancelKeyCtrl.Location = New System.Drawing.Point(228, 3)
        Me.CancelKeyCtrl.Name = "CancelKeyCtrl"
        Me.CancelKeyCtrl.Size = New System.Drawing.Size(69, 29)
        Me.CancelKeyCtrl.TabIndex = 4
        Me.CancelKeyCtrl.Text = "取消"
        Me.CancelKeyCtrl.UseVisualStyleBackColor = True
        '
        'OKKeyCtrl
        '
        Me.OKKeyCtrl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OKKeyCtrl.Location = New System.Drawing.Point(78, 3)
        Me.OKKeyCtrl.Name = "OKKeyCtrl"
        Me.OKKeyCtrl.Size = New System.Drawing.Size(69, 29)
        Me.OKKeyCtrl.TabIndex = 3
        Me.OKKeyCtrl.Text = "确认"
        Me.OKKeyCtrl.UseVisualStyleBackColor = True
        '
        'PassWordPanelForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(382, 82)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "PassWordPanelForm"
        Me.Text = "密码输入"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DisplayKeyCtrl As System.Windows.Forms.Button
    Friend WithEvents PassWordTextCtrl As System.Windows.Forms.TextBox
    Friend WithEvents TableLayoutPanel3 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents CancelKeyCtrl As System.Windows.Forms.Button
    Friend WithEvents OKKeyCtrl As System.Windows.Forms.Button
End Class
