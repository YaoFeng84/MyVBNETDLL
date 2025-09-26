<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PassWordCheckPanelForm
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
        Me.OldLabelCtrl = New System.Windows.Forms.Label()
        Me.OldPassWordTextCtrl = New System.Windows.Forms.TextBox()
        Me.NewLabelCtrl = New System.Windows.Forms.Label()
        Me.NewPassWordTextCtrl = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.Btn_Change = New System.Windows.Forms.Button()
        Me.Btn_Cancel = New System.Windows.Forms.Button()
        Me.Btn_OK = New System.Windows.Forms.Button()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'OldLabelCtrl
        '
        Me.OldLabelCtrl.Location = New System.Drawing.Point(3, 0)
        Me.OldLabelCtrl.Name = "OldLabelCtrl"
        Me.OldLabelCtrl.Size = New System.Drawing.Size(146, 25)
        Me.OldLabelCtrl.TabIndex = 0
        Me.OldLabelCtrl.Text = "旧密码："
        Me.OldLabelCtrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'OldPassWordTextCtrl
        '
        Me.OldPassWordTextCtrl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OldPassWordTextCtrl.Font = New System.Drawing.Font("宋体", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.OldPassWordTextCtrl.Location = New System.Drawing.Point(3, 28)
        Me.OldPassWordTextCtrl.Name = "OldPassWordTextCtrl"
        Me.OldPassWordTextCtrl.Size = New System.Drawing.Size(394, 26)
        Me.OldPassWordTextCtrl.TabIndex = 1
        '
        'NewLabelCtrl
        '
        Me.NewLabelCtrl.Location = New System.Drawing.Point(3, 58)
        Me.NewLabelCtrl.Name = "NewLabelCtrl"
        Me.NewLabelCtrl.Size = New System.Drawing.Size(146, 25)
        Me.NewLabelCtrl.TabIndex = 0
        Me.NewLabelCtrl.Text = "新密码："
        Me.NewLabelCtrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'NewPassWordTextCtrl
        '
        Me.NewPassWordTextCtrl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.NewPassWordTextCtrl.Font = New System.Drawing.Font("宋体", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.NewPassWordTextCtrl.Location = New System.Drawing.Point(3, 86)
        Me.NewPassWordTextCtrl.Name = "NewPassWordTextCtrl"
        Me.NewPassWordTextCtrl.Size = New System.Drawing.Size(394, 26)
        Me.NewPassWordTextCtrl.TabIndex = 1
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.ColumnCount = 5
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel4.Controls.Add(Me.Btn_Change, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.Btn_Cancel, 2, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.Btn_OK, 4, 0)
        Me.TableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(3, 119)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(394, 47)
        Me.TableLayoutPanel4.TabIndex = 2
        '
        'Btn_Change
        '
        Me.Btn_Change.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_Change.Location = New System.Drawing.Point(3, 3)
        Me.Btn_Change.Name = "Btn_Change"
        Me.Btn_Change.Size = New System.Drawing.Size(72, 41)
        Me.Btn_Change.TabIndex = 0
        Me.Btn_Change.Text = "显示/隐藏"
        Me.Btn_Change.UseVisualStyleBackColor = True
        '
        'Btn_Cancel
        '
        Me.Btn_Cancel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_Cancel.Location = New System.Drawing.Point(159, 3)
        Me.Btn_Cancel.Name = "Btn_Cancel"
        Me.Btn_Cancel.Size = New System.Drawing.Size(72, 41)
        Me.Btn_Cancel.TabIndex = 1
        Me.Btn_Cancel.Text = "取消"
        Me.Btn_Cancel.UseVisualStyleBackColor = True
        '
        'Btn_OK
        '
        Me.Btn_OK.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Btn_OK.Location = New System.Drawing.Point(315, 3)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Size = New System.Drawing.Size(76, 41)
        Me.Btn_OK.TabIndex = 2
        Me.Btn_OK.Text = "确认"
        Me.Btn_OK.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 1
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel5.Controls.Add(Me.OldLabelCtrl, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.NewPassWordTextCtrl, 0, 3)
        Me.TableLayoutPanel5.Controls.Add(Me.OldPassWordTextCtrl, 0, 1)
        Me.TableLayoutPanel5.Controls.Add(Me.NewLabelCtrl, 0, 2)
        Me.TableLayoutPanel5.Controls.Add(Me.TableLayoutPanel4, 0, 4)
        Me.TableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 5
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(400, 169)
        Me.TableLayoutPanel5.TabIndex = 1
        '
        'PassWordCheckPanelForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(400, 169)
        Me.Controls.Add(Me.TableLayoutPanel5)
        Me.Name = "PassWordCheckPanelForm"
        Me.Text = "密码校验"
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents OldLabelCtrl As System.Windows.Forms.Label
    Friend WithEvents OldPassWordTextCtrl As System.Windows.Forms.TextBox
    Friend WithEvents NewLabelCtrl As System.Windows.Forms.Label
    Friend WithEvents NewPassWordTextCtrl As System.Windows.Forms.TextBox
    Friend WithEvents TableLayoutPanel4 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Btn_Change As System.Windows.Forms.Button
    Friend WithEvents Btn_Cancel As System.Windows.Forms.Button
    Friend WithEvents Btn_OK As System.Windows.Forms.Button
    Friend WithEvents TableLayoutPanel5 As System.Windows.Forms.TableLayoutPanel
End Class
