Friend Class ParaPanelOPR
    Implements IDisposable

    ''' <summary>
    ''' 参数写事件
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <param name="paraname">参数名数组</param>
    ''' <param name="paravalue">参数值数组</param>
    ''' <remarks></remarks>
    Public Event Para_WriteParaEvent(ByVal tabname As String, ByVal paraname() As String, ByVal paravalue() As String)

    ''' <summary>
    ''' 参数读事件
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <remarks></remarks>
    Public Event Para_ReadParaEvent(ByVal tabname As String)

    ''' <summary>
    ''' 恢复出厂值事件
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <remarks></remarks>
    Public Event Para_RestoreParaEvent(ByVal tabname As String)

    ''' <summary>
    ''' 功能键点击事件
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <param name="fn">功能键索引号(从0开始)</param>
    ''' <remarks></remarks>
    Public Event Para_FunKeyClickEvent(ByVal tabname As String, ByVal fn As UInteger)

    ''' <summary>
    ''' 获取密码窗体结构信息事件
    ''' </summary>
    ''' <param name="si">返回结构信息对象</param>
    ''' <remarks></remarks>
    Public Event Para_GetPsWdStructInfoEvent(ByRef si As ParaPanel_TypeDefOPR.PaWdStructType)

    ''' <summary>
    ''' 扫描信号开关事件
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <param name="switchflag">True:开始扫描  False:停止扫描</param>
    ''' <remarks></remarks>
    Public Event Scan_ScanSignalsSwitchEvent(ByVal tabname As String, ByVal switchflag As Boolean)



    Private ParaPanel As System.Windows.Forms.Panel
    Private ScanPanel As System.Windows.Forms.Panel
    'Private FilePanel As System.Windows.Forms.Panel
    Private BasePanel As System.Windows.Forms.Panel = Nothing

    Private CurrentTableName As String = ""
    Private CurrentTableType As String = ""
    ''
    Private PasswordFlag_MingWeng As String = "True"
    Private PasswordFlag_AnWeng As String = "False"
    'Para窗体相关
    Private Para_StructInfo As ParaPanel_TypeDefOPR.ParaStructType = Nothing
    Private Para_DataGridView As System.Windows.Forms.DataGridView = Nothing
    Private Para_Button_Read As System.Windows.Forms.Button = Nothing
    Private Para_Button_Write As System.Windows.Forms.Button = Nothing
    Private Para_Button_Restore As System.Windows.Forms.Button = Nothing

    'Scan窗体相关
    Private Scan_StructInfo As ParaPanel_TypeDefOPR.ScanfStructType = Nothing
    Private Scan_DataGridView As System.Windows.Forms.DataGridView = Nothing
    Private Scan_Button_Scanf As System.Windows.Forms.Button = Nothing
    Private Scan_Button_Save As System.Windows.Forms.Button = Nothing
    Private Scan_Label_Name As System.Windows.Forms.Label = Nothing
    Private Scan_TextBox_Name As System.Windows.Forms.TextBox = Nothing
    Private Scan_BackUpStr_Name As String = ""
    Private Scan_Label_PassWord As System.Windows.Forms.Label = Nothing
    Private Scan_TextBox_PassWord As System.Windows.Forms.TextBox = Nothing
    Private Scan_BackUpStr_PassWord As String = ""
    Private Scan_Label_Type As System.Windows.Forms.Label = Nothing
    Private Scan_ComboBox_Type As System.Windows.Forms.ComboBox = Nothing
    Private Scan_BackUpStr_Type As String = ""
    '
    Private Scan_StarStopFlag As Boolean = False '为False表示停止扫描  True表示开始扫描 

    Sub New()

        '************************************************** 以下是参数操作面板的布局代码 ****************************************************************
        '实例化一个Para_DGV
        Para_DataGridView = New System.Windows.Forms.DataGridView
        Para_DataGridView.Dock = Windows.Forms.DockStyle.Fill
        Dim other As New OtherFUN
        other.SetDataGridViewType(Para_DataGridView)
        other.Dispose()
        With Para_DataGridView
            '.Columns.Clear() '移除所有列
            For n As Integer = 0 To 5 Step 1
                If n = 0 Then '
                    .Columns.Add("", "参数名")
                ElseIf n = 1 Then
                    .Columns.Add("", "参数值")
                Else
                    .Columns.Add("", "")
                End If

                With .Columns(n)
                    '.Width = 580
                    .AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill '填充(设置为填充时，.Width列宽无效！！！)
                    If n = 0 Then
                        .ReadOnly = True      '不可以修改
                        '.Width = 180
                    End If
                    .SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable '不排序          
                    .DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '数据中间对齐

                    If n >= 2 Then '第2列为旧值，第3列为类型，第4列为密码明暗文标志，第5列为编辑用的明文密码暂存
                        .Visible = False
                    End If
                End With
            Next
            '添加相应事件绑定
            AddHandler .CellBeginEdit, AddressOf Para_DGV_CellBeginEdit_Event
            AddHandler .CellEndEdit, AddressOf Para_DGV_CellEndEdit_Event
            AddHandler .CellClick, AddressOf Para_DGV_CellClick_Event
        End With


        '实例化一个Button_TableLayoutPanel
        Dim Button_TableLayoutPanel As New System.Windows.Forms.TableLayoutPanel
        Button_TableLayoutPanel.Dock = Windows.Forms.DockStyle.Fill
        '分成1行7列
        Button_TableLayoutPanel.RowCount = 1
        Button_TableLayoutPanel.ColumnCount = 7
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10)) '列宽10像素
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33)) '列宽33.33%
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10))
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33))
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10))
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33))
        Button_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10))
        '添加按键控件
        For cn As Integer = 1 To 5 Step 2
            Dim btn As New System.Windows.Forms.Button
            btn.Dock = Windows.Forms.DockStyle.Fill
            If cn = 1 Then
                Para_Button_Read = btn
                Para_Button_Read.Text = "读"
                '添加事件
                AddHandler Para_Button_Read.Click, AddressOf Para_Btn_Read_Click_Event
            ElseIf cn = 3 Then
                Para_Button_Restore = btn
                Para_Button_Restore.Text = "恢复"
                AddHandler Para_Button_Restore.Click, AddressOf Para_Btn_Restore_Click_Event
            ElseIf cn = 5 Then
                Para_Button_Write = btn
                Para_Button_Write.Text = "写"
                AddHandler Para_Button_Write.Click, AddressOf Para_Btn_Write_Click_Event
            End If
            '添加按键控件
            Button_TableLayoutPanel.Controls.Add(btn, cn, 0) '控件添加到第cn列，第0行
        Next




        ''实例化一个Base_TableLayoutPanel
        Dim Base_TableLayoutPanel As New System.Windows.Forms.TableLayoutPanel
        Base_TableLayoutPanel.Dock = Windows.Forms.DockStyle.Fill
        ''分成2行1列
        Base_TableLayoutPanel.RowCount = 2
        Base_TableLayoutPanel.ColumnCount = 1
        '配置每行的行高
        Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100)) '行高100%
        Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50)) '行高50像素
        '添加DGV控件和TableLayoutPanel面板
        Base_TableLayoutPanel.Controls.Add(Para_DataGridView, 0, 0) '第0列，第0行添加DGV
        Base_TableLayoutPanel.Controls.Add(Button_TableLayoutPanel, 0, 1) '第0列，第1行添加按键面板

        ''--------> 实例化ParaPanel <---------
        ParaPanel = New System.Windows.Forms.Panel
        ParaPanel.Controls.Add(Base_TableLayoutPanel)
        ParaPanel.Dock = Windows.Forms.DockStyle.Fill
        ParaPanel.Visible = False



        '************************************************** 以下是扫描操作面板的布局代码 ****************************************************************
        '-----实例化一个Scan_DataGridView
        Scan_DataGridView = New System.Windows.Forms.DataGridView
        Scan_DataGridView.Dock = Windows.Forms.DockStyle.Fill
        Dim other2 As New OtherFUN
        other2.SetDataGridViewType(Scan_DataGridView)
        other2.Dispose()
        With Scan_DataGridView
            '.Columns.Clear() '移除所有列
            For n As Integer = 0 To 1 Step 1
                If n = 0 Then '
                    .Columns.Add("", "信号名")
                ElseIf n = 1 Then
                    .Columns.Add("", "信号值")
                Else
                    .Columns.Add("", "")
                End If
                With .Columns(n)
                    '.Width = 580
                    .AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill '填充(设置为填充时，.Width列宽无效！！！)
                    'If n = 0 Then
                    .ReadOnly = True      '不可以修改
                    '.Width = 180
                    'End If
                    .SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable '不排序          
                    .DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '数据中间对齐
                End With
            Next
            .MultiSelect = False '禁止多行选择
            '添加相应事件绑定
            AddHandler .CellDoubleClick, AddressOf Scan_DGV_CellDoubleClick_Event

        End With

        '-----实例化一个Scan_Button_Scanf
        Scan_Button_Scanf = New System.Windows.Forms.Button
        Scan_Button_Scanf.Text = "扫描"
        Scan_Button_Scanf.Size = New System.Drawing.Size(100, 100)
        Scan_Button_Scanf.Dock = Windows.Forms.DockStyle.Right
        '添加点击事件
        AddHandler Scan_Button_Scanf.Click, AddressOf Scanf_Btn_Scanf_Click_Event


        '----- ----- -----实例化一个Scan_Label_Name
        Scan_Label_Name = New System.Windows.Forms.Label
        Scan_Label_Name.AutoSize = False
        Scan_Label_Name.Dock = Windows.Forms.DockStyle.Fill
        Scan_Label_Name.TextAlign = Drawing.ContentAlignment.MiddleRight
        Scan_Label_Name.Font = New System.Drawing.Font("黑体", 12)
        Scan_Label_Name.Text = ""

        '----- ----- -----实例化一个Scan_Label_PassWord
        Scan_Label_PassWord = New System.Windows.Forms.Label
        Scan_Label_PassWord.AutoSize = False
        Scan_Label_PassWord.Dock = Windows.Forms.DockStyle.Fill
        Scan_Label_PassWord.TextAlign = Drawing.ContentAlignment.MiddleRight
        Scan_Label_PassWord.Font = New System.Drawing.Font("黑体", 12)
        Scan_Label_PassWord.Text = ""

        '----- ----- -----实例化一个Scan_Label_Type
        Scan_Label_Type = New System.Windows.Forms.Label
        Scan_Label_Type.AutoSize = False
        Scan_Label_Type.Dock = Windows.Forms.DockStyle.Fill
        Scan_Label_Type.TextAlign = Drawing.ContentAlignment.MiddleRight
        Scan_Label_Type.Font = New System.Drawing.Font("黑体", 12)
        Scan_Label_Type.Text = ""


        '----- -----实例化一个Scan_Label_TableLayoutPanel
        Dim Scan_Label_TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel
        Scan_Label_TableLayoutPanel.Dock = Windows.Forms.DockStyle.Fill
        ''分成3行1列
        Scan_Label_TableLayoutPanel.RowCount = 3
        Scan_Label_TableLayoutPanel.ColumnCount = 1
        '配置每行行高
        Scan_Label_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33))
        Scan_Label_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33))
        Scan_Label_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33))
        '添加控件
        Scan_Label_TableLayoutPanel.Controls.Add(Scan_Label_Name, 0, 0) '第0列，第0行添加Scan_Label_Name
        Scan_Label_TableLayoutPanel.Controls.Add(Scan_Label_PassWord, 0, 1) '第0列，第1行添加Scan_Label_PassWord
        Scan_Label_TableLayoutPanel.Controls.Add(Scan_Label_Type, 0, 2) '第0列，第2行添加Scan_Label_Type



        '----- ----- -----实例化一个Scan_TextBox_Name
        Scan_TextBox_Name = New System.Windows.Forms.TextBox
        Scan_TextBox_Name.Dock = Windows.Forms.DockStyle.Fill
        Scan_TextBox_Name.Font = New System.Drawing.Font("宋体", 12)
        Scan_TextBox_Name.Text = ""


        '----- ----- -----实例化一个Scan_TextBox_PassWord
        Scan_TextBox_PassWord = New System.Windows.Forms.TextBox
        Scan_TextBox_PassWord.Dock = Windows.Forms.DockStyle.Fill
        Scan_TextBox_PassWord.PasswordChar = "*"
        Scan_TextBox_PassWord.Font = New System.Drawing.Font("宋体", 12)
        Scan_TextBox_PassWord.Text = ""
        '添加相应事件
        AddHandler Scan_TextBox_PassWord.GotFocus, AddressOf Scanf_TextBox_PassWord_GotFocus_Event
        AddHandler Scan_TextBox_PassWord.LostFocus, AddressOf Scanf_TextBox_PassWord_LostFocus_Event


        '----- ----- -----实例化一个Scan_ComboBox_Type
        Scan_ComboBox_Type = New System.Windows.Forms.ComboBox
        Scan_ComboBox_Type.Dock = Windows.Forms.DockStyle.Fill
        Scan_ComboBox_Type.Font = New System.Drawing.Font("宋体", 12)
        Scan_ComboBox_Type.DropDownStyle = Windows.Forms.ComboBoxStyle.DropDownList
        Scan_ComboBox_Type.Text = ""


        '----- -----实例化一个Scan_TextBox_TableLayoutPanel
        Dim Scan_TextBox_TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel
        Scan_TextBox_TableLayoutPanel.Dock = Windows.Forms.DockStyle.Fill
        ''分成3行1列
        Scan_TextBox_TableLayoutPanel.RowCount = 3
        Scan_TextBox_TableLayoutPanel.ColumnCount = 1
        '配置每行行高
        Scan_TextBox_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3))
        Scan_TextBox_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3))
        Scan_TextBox_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3))
        '添加控件
        Scan_TextBox_TableLayoutPanel.Controls.Add(Scan_TextBox_Name, 0, 0) '第0列，第0行添加Scan_TextBox_Name
        Scan_TextBox_TableLayoutPanel.Controls.Add(Scan_TextBox_PassWord, 0, 1) '第0列，第1行添加Scan_TextBox_PassWord
        Scan_TextBox_TableLayoutPanel.Controls.Add(Scan_ComboBox_Type, 0, 2) '第0列，第2行添加Scan_ComboBox_Type


        '----- -----实例化一个Scan_Button_Save
        Scan_Button_Save = New System.Windows.Forms.Button
        Scan_Button_Save.Text = "保存"
        Scan_Button_Save.Dock = Windows.Forms.DockStyle.Fill
        '添加点击事件
        AddHandler Scan_Button_Save.Click, AddressOf Scan_Btn_Save_Click_Event


        '-----实例化一个Scan_Input_TableLayoutPanel
        Dim Scan_Input_TableLayoutPanel As New System.Windows.Forms.TableLayoutPanel
        Scan_Input_TableLayoutPanel.Dock = Windows.Forms.DockStyle.Fill
        ''分成1行6列
        Scan_Input_TableLayoutPanel.RowCount = 1
        Scan_Input_TableLayoutPanel.ColumnCount = 6
        '配置每列的列宽
        Scan_Input_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20)) '列宽20像素
        Scan_Input_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30)) '列宽30%
        Scan_Input_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70)) '列宽70%
        Scan_Input_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20)) '列宽20像素
        Scan_Input_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50)) '列宽50像素
        Scan_Input_TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20)) '列宽20像素
        '添加控件
        Scan_Input_TableLayoutPanel.Controls.Add(Scan_Label_TableLayoutPanel, 1, 0) '第1列，第0行添加Scan_Label_TableLayoutPanel
        Scan_Input_TableLayoutPanel.Controls.Add(Scan_TextBox_TableLayoutPanel, 2, 0) '第2列，第0行添加Scan_TextBox_TableLayoutPanel
        Scan_Input_TableLayoutPanel.Controls.Add(Scan_Button_Save, 4, 0) '第4列，第0行添加Scan_Button_Save



        '实例化一个Scan_Base_TableLayoutPanel
        Dim Scan_Base_TableLayoutPanel As New System.Windows.Forms.TableLayoutPanel
        Scan_Base_TableLayoutPanel.Dock = Windows.Forms.DockStyle.Fill
        ''分成4行1列
        Scan_Base_TableLayoutPanel.RowCount = 6
        Scan_Base_TableLayoutPanel.ColumnCount = 1
        '配置每行的行高
        Scan_Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10)) '行高10像素
        Scan_Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100)) '行高100%
        Scan_Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40)) '行高40像素
        Scan_Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30)) '行高30像素
        Scan_Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110)) '行高110像素
        Scan_Base_TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10)) '行高10像素
        '添加控件
        Scan_Base_TableLayoutPanel.Controls.Add(Scan_DataGridView, 0, 1) '第0列，第1行添加Scan_DataGridView
        Scan_Base_TableLayoutPanel.Controls.Add(Scan_Button_Scanf, 0, 2) '第0列，第2行添加Scan_Button_Scanf
        Scan_Base_TableLayoutPanel.Controls.Add(Scan_Input_TableLayoutPanel, 0, 4) '第0列，第4行添加Scan_Input_TableLayoutPanel




        ''-------> 实例化ScanPanel <----------
        ScanPanel = New System.Windows.Forms.Panel
        ScanPanel.Controls.Add(Scan_Base_TableLayoutPanel)
        ScanPanel.Dock = Windows.Forms.DockStyle.Fill
        ScanPanel.Visible = False



        '========================================== 实例化BasePanel ==========================================
        BasePanel = New System.Windows.Forms.Panel
        ''添加两个Panel
        BasePanel.Controls.Add(ScanPanel)
        BasePanel.Controls.Add(ParaPanel)



        Scan_StarStopFlag = False
    End Sub

    ''' <summary>
    ''' 输出参数面板
    ''' </summary>
    ''' <returns>返回Panel对象</returns>
    ''' <remarks></remarks>
    Public Function OutParaPanel() As System.Windows.Forms.Panel
        Return BasePanel
    End Function

    ''' <summary>
    ''' 设置主窗体结构信息接口
    ''' </summary>
    ''' <param name="si">主窗体结构信息对象</param>
    ''' <param name="refresh">刷新(True:刷新 False:不刷新)</param>
    ''' <remarks></remarks>
    Public Sub SetStructInfo(ByVal si As ParaPanel_TypeDefOPR.FormStructType, ByVal refresh As Boolean)
        '暂未使用到
    End Sub

    ''' <summary>
    ''' 设置参数窗体结构信息接口
    ''' </summary>
    ''' <param name="si">参数窗体结构信息对象</param>
    ''' <param name="refresh">刷新(True:刷新 False:不刷新)</param>
    ''' <remarks></remarks>
    Public Sub SetStructInfo(ByVal si As ParaPanel_TypeDefOPR.ParaStructType, ByVal refresh As Boolean)
        If BasePanel Is Nothing Then
            Return
        End If
        '
        If BasePanel.InvokeRequired Then
            ' 如果不是UI线程，则使用Invoke在UI线程上执行操作  
            BasePanel.Invoke(Sub()
                                 __SetParaStructInfo(si, refresh)
                             End Sub)
        Else
            ' 如果是UI线程或者找到了控件但不需要跨线程调用，则直接调用更新方法  
            __SetParaStructInfo(si, refresh)
        End If
    End Sub

    ''' <summary>
    ''' 设置扫描窗体结构信息接口
    ''' </summary>
    ''' <param name="si">扫描窗体结构信息对象</param>
    ''' <param name="refresh">刷新(True:刷新 False:不刷新)</param>
    ''' <remarks></remarks>
    Public Sub SetStructInfo(ByVal si As ParaPanel_TypeDefOPR.ScanfStructType, ByVal refresh As Boolean)
        If BasePanel Is Nothing Then
            Return
        End If
        '
        If BasePanel.InvokeRequired Then
            ' 如果不是UI线程，则使用Invoke在UI线程上执行操作  
            BasePanel.Invoke(Sub()
                                 __SetParaStructInfo(si, refresh)
                             End Sub)
        Else
            ' 如果是UI线程或者找到了控件但不需要跨线程调用，则直接调用更新方法  
            __SetParaStructInfo(si, refresh)
        End If
    End Sub

    ''' <summary>
    ''' 设置参数表接口
    ''' </summary>
    ''' <param name="tablename">表名</param>
    ''' <param name="tabletype">表类型</param>
    ''' <param name="parai">参数项信息对象</param>
    ''' <remarks></remarks>
    Public Sub SetParaTableInfo(ByVal tablename As String, ByVal tabletype As String, ByVal parai() As ParaPanel_TypeDefOPR.ParaItemType)
        If BasePanel Is Nothing Then
            Return
        End If
        '
        If BasePanel.InvokeRequired Then
            ' 如果不是UI线程，则使用Invoke在UI线程上执行操作  
            BasePanel.Invoke(Sub()
                                 __SetParaTableInfo(tablename, tabletype, parai)
                             End Sub)
        Else
            ' 如果是UI线程或者找到了控件但不需要跨线程调用，则直接调用更新方法  
            __SetParaTableInfo(tablename, tabletype, parai)
        End If
    End Sub

    ''' <summary>
    ''' 设置扫描表接口
    ''' </summary>
    ''' <param name="tablename">表名</param>
    ''' <param name="tabletype">表类型</param>
    ''' <param name="runflag">运行标志(True:继续运行 False:停止运行)</param>
    ''' <param name="parai">扫描项信息对象</param>
    ''' <remarks></remarks>
    Public Sub SetScanTableInfo(ByVal tablename As String, ByVal tabletype As String, ByVal runflag As String, ByVal parai() As ParaPanel_TypeDefOPR.ScanfItemType)
        If BasePanel Is Nothing Then
            Return
        End If
        '
        If BasePanel.InvokeRequired Then
            ' 如果不是UI线程，则使用Invoke在UI线程上执行操作  
            BasePanel.Invoke(Sub()
                                 __SetScanTableInfo(tablename, tabletype, runflag, parai)
                             End Sub)
        Else
            ' 如果是UI线程或者找到了控件但不需要跨线程调用，则直接调用更新方法  
            __SetScanTableInfo(tablename, tabletype, runflag, parai)
        End If
    End Sub

    ''' <summary>
    ''' 显示提示信息窗口
    ''' </summary>
    ''' <param name="infostr">提示信息</param>
    ''' <remarks></remarks>
    Public Sub DisplayTipInfo(ByVal infostr As String)
        If BasePanel Is Nothing Then
            Return
        End If
        '
        If BasePanel.InvokeRequired Then
            ' 如果不是UI线程，则使用Invoke在UI线程上执行操作  
            BasePanel.Invoke(Sub()
                                 __DisplayTipInfo(infostr)
                             End Sub)
        Else
            ' 如果是UI线程或者找到了控件但不需要跨线程调用，则直接调用更新方法  
            __DisplayTipInfo(infostr)
        End If
    End Sub

    ''' <summary>
    ''' 面板使能设置接口
    ''' </summary>
    ''' <param name="bool">True:使能 False:禁能</param>
    ''' <remarks></remarks>
    Public Sub PanelEnable(ByVal bool As Boolean)
        If BasePanel Is Nothing Then
            Return
        End If
        BasePanel.Enabled = bool
    End Sub






    ''' <summary>
    ''' 选择面板(用于开发时，直接显示对应面板的内容)
    ''' </summary>
    ''' <param name="pn"></param>
    ''' <remarks></remarks>
    Public Sub SelectPanel(ByVal pn As Integer)
        If BasePanel Is Nothing Then
            Return
        End If
        '
        If pn = 0 Then
            ParaPanel.Visible = True
            ScanPanel.Visible = False
        ElseIf pn = 1 Then
            ParaPanel.Visible = False
            ScanPanel.Visible = True
        End If
    End Sub












    '------------------------------------
    Private Sub __SetParaStructInfo(ByVal si As ParaPanel_TypeDefOPR.ParaStructType, ByVal refresh As Boolean)
        Para_StructInfo = si '保存参数窗体结构信息
        '
        If refresh = True Then
            Para_DataGridView.Columns(0).HeaderText = Para_StructInfo.Para_ColName1
            Para_DataGridView.Columns(1).HeaderText = Para_StructInfo.Para_ColName2
            Para_Button_Read.Text = Para_StructInfo.Para_ReadBtnName
            Para_Button_Write.Text = Para_StructInfo.Para_WriteBtnName
            Para_Button_Restore.Text = Para_StructInfo.Para_RestorBtnName
        End If
    End Sub

    Private Sub __SetParaStructInfo(ByVal si As ParaPanel_TypeDefOPR.ScanfStructType, ByVal refresh As Boolean)
        Scan_StructInfo = si
        '
        If refresh = True Then
            Scan_DataGridView.Columns(0).HeaderText = Scan_StructInfo.Scan_ColName1
            Scan_DataGridView.Columns(1).HeaderText = Scan_StructInfo.Scan_ColName2
            Scan_Button_Save.Text = Scan_StructInfo.Scan_WriteBtnName
            Scan_Button_Scanf.Text = Scan_StructInfo.Scan_ScanfBtnName_Start
        End If
    End Sub

    Private Sub __SetParaTableInfo(ByVal tablename As String, ByVal tabletype As String, ByVal parai() As ParaPanel_TypeDefOPR.ParaItemType)
        CurrentTableName = tablename
        CurrentTableType = tabletype
        If StrComp(CurrentTableType, ParaPanel_TypeDefOPR.TableTypeEnum.para.ToString(), CompareMethod.Text) = 0 Then
            '是Para类型
            SwitchDisplayPanel(ParaPanel_TypeDefOPR.TableTypeEnum.para) '切换到参数表
            '
            With Para_DataGridView
                .Rows.Clear()
                For Each pit As ParaPanel_TypeDefOPR.ParaItemType In parai
                    '第2列为旧值，第3列为类型，第4列为密码明暗文标志，第5列为编辑用的明文密码暂存
                    .Rows.Add(pit.ParaName, pit.ParaValue, pit.ParaValue, pit.ParaType, PasswordFlag_AnWeng, pit.ParaValue)
                    If StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.SeleContent.ToString(), CompareMethod.Text) = 0 Then
                        Dim cbCell = New System.Windows.Forms.DataGridViewComboBoxCell
                        cbCell.DataSource = pit.ParaSele
                        cbCell.Value = pit.ParaValue
                        cbCell.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing
                        .Rows(.Rows.Count - 1).Cells(1) = cbCell

                    ElseIf StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.CommandKey.ToString(), CompareMethod.Text) = 0 Then
                        Dim keyCell As New System.Windows.Forms.DataGridViewButtonCell
                        keyCell.Value = pit.ParaValue
                        .Rows(.Rows.Count - 1).Cells(1) = keyCell

                    ElseIf StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.OnlyRead.ToString(), CompareMethod.Text) = 0 Then
                        .Rows(.Rows.Count - 1).Cells(1).ReadOnly = True

                    ElseIf StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Then
                        '非校验型参数
                        .Rows(.Rows.Count - 1).Cells(1).Value = GeneratXinStr(pit.ParaValue.Length)

                    ElseIf StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.CPassWordT.ToString(), CompareMethod.Text) = 0 Then
                        '校验型参数
                        .Rows(.Rows.Count - 1).Cells(1).ReadOnly = True
                        .Rows(.Rows.Count - 1).Cells(1).Value = GeneratXinStr(pit.ParaValue.Length)

                    Else
                        '其他的都是直接使用单元格方式即可

                    End If
                Next
            End With

            With Scan_DataGridView
                .Rows.Clear()
            End With

        ElseIf StrComp(CurrentTableType, ParaPanel_TypeDefOPR.TableTypeEnum.wifi.ToString(), CompareMethod.Text) = 0 Then
            '是Wifi类型
            SwitchDisplayPanel(ParaPanel_TypeDefOPR.TableTypeEnum.wifi) '切换到Wifi表
            '
            Scan_BackUpStr_Name = ""
            Scan_BackUpStr_PassWord = ""
            Scan_BackUpStr_Type = ""
            For Each pit As ParaPanel_TypeDefOPR.ParaItemType In parai
                If StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.SeleContent.ToString(), CompareMethod.Text) = 0 Then
                    '选择型参数--->认为是连接类型
                    Dim sn As Integer = -1
                    Scan_BackUpStr_Type = pit.ParaValue '值备份
                    Scan_Label_Type.Text = pit.ParaName
                    Scan_ComboBox_Type.Items.Clear()
                    Scan_ComboBox_Type.DataSource = pit.ParaSele
                    Scan_ComboBox_Type.Text = pit.ParaValue

                ElseIf StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Or
                       StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.CPassWordT.ToString(), CompareMethod.Text) = 0 Then
                    '密码型参数--->认为是密码
                    Scan_BackUpStr_PassWord = pit.ParaValue '值备份
                    Scan_Label_PassWord.Text = pit.ParaName
                    Scan_TextBox_PassWord.Text = pit.ParaValue

                ElseIf StrComp(pit.ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.InputContent.ToString(), CompareMethod.Text) = 0 Then
                    '输入类型参数--->认为是名称参数
                    Scan_BackUpStr_Name = pit.ParaValue '值备份
                    Scan_Label_Name.Text = pit.ParaName
                    Scan_TextBox_Name.Text = pit.ParaValue

                End If
            Next
        Else
            '
            With Scan_DataGridView
                .Rows.Clear()
            End With
        End If
        
    End Sub

    Private Sub __SetScanTableInfo(ByVal tablename As String, ByVal tabletype As String, ByVal runflag As String, ByVal parai() As ParaPanel_TypeDefOPR.ScanfItemType)
        CurrentTableName = tablename
        CurrentTableType = tabletype
        '
        If parai IsNot Nothing Then
            '有内容
            For Each si In parai
                '信号名查重
                Dim fi As Integer = -1
                If Scan_DataGridView.Rows.Count > 0 Then
                    For ri As Integer = 0 To Scan_DataGridView.Rows.Count - 1 Step 1
                        If StrComp(si.SignalName, Scan_DataGridView.Item(0, ri).Value, CompareMethod.Text) = 0 Then
                            '已有了
                            fi = ri
                            Exit For
                        End If
                    Next
                End If

                '
                If fi < 0 Then
                    '添加新的信息
                    Scan_DataGridView.Rows.Add(si.SignalName, si.SignalValue)
                End If
            Next
        End If

        '判断
        If StrComp(runflag, ParaPanel_TypeDefOPR.KeyNameEnum.Run.ToString(), CompareMethod.Text) = 0 Then
            '运行状态---->停止扫描
            Scan_Button_Scanf.Text = Scan_StructInfo.Scan_ScanfBtnName_Stop
            Scan_StarStopFlag = True
        Else
            '结束运行状态----->开始扫描
            Scan_Button_Scanf.Text = Scan_StructInfo.Scan_ScanfBtnName_Start
            Scan_StarStopFlag = False
        End If

    End Sub

    Private Sub __DisplayTipInfo(ByVal infostr As String)
        MsgBox(infostr)
    End Sub

    '------------------------------------ Para面板控件的事件函数 ----------------------------------------------
    Private Sub Para_Btn_Read_Click_Event(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Para_DataGridView.EndEdit()
        RaiseEvent Para_ReadParaEvent(CurrentTableName)
    End Sub

    Private Sub Para_Btn_Write_Click_Event(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Para_DataGridView.EndEdit()
        With Para_DataGridView
            '判断是否发生了改变
            Dim changenum As Integer = 0
            For rn As Integer = 0 To .Rows.Count - 1 Step 1
                If StrComp(.Item(3, rn).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Or
                   StrComp(.Item(3, rn).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.CPassWordT.ToString(), CompareMethod.Text) = 0 Then
                    '非校验密码型参数 或 校验密码型参数
                    If StrComp(.Item(5, rn).Value, .Item(2, rn).Value, CompareMethod.Text) <> 0 Then
                        changenum += 1
                    End If
                Else
                    '其他型参数
                    If StrComp(.Item(1, rn).Value, .Item(2, rn).Value, CompareMethod.Text) <> 0 Then
                        changenum += 1
                    End If
                End If
            Next

            If changenum > 0 Then
                '有发生变化
                Dim pi_Name(changenum - 1) As String
                Dim pi_Value(changenum - 1) As String
                Dim wi As Integer = 0
                For rn As Integer = 0 To .Rows.Count - 1 Step 1
                    If StrComp(.Item(3, rn).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Or
                       StrComp(.Item(3, rn).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.CPassWordT.ToString(), CompareMethod.Text) = 0 Then
                        '非校验密码型参数 或 校验密码型参数
                        If StrComp(.Item(5, rn).Value, .Item(2, rn).Value, CompareMethod.Text) <> 0 Then
                            pi_Name(wi) = .Item(0, rn).Value
                            pi_Value(wi) = .Item(5, rn).Value
                            wi += 1
                        End If
                    Else
                        '其他型参数
                        If StrComp(.Item(1, rn).Value, .Item(2, rn).Value, CompareMethod.Text) <> 0 Then
                            pi_Name(wi) = .Item(0, rn).Value
                            pi_Value(wi) = .Item(1, rn).Value
                            wi += 1
                        End If
                    End If
                Next
                RaiseEvent Para_WriteParaEvent(CurrentTableName, pi_Name, pi_Value)
            Else
                '未发生变化
                MsgBox(Para_StructInfo.Para_NoModifyTipStr)
            End If
        End With
    End Sub

    Private Sub Para_Btn_Restore_Click_Event(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Para_DataGridView.EndEdit()
        If MsgBox(Para_StructInfo.Para_RestorTipStr, MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            RaiseEvent Para_RestoreParaEvent(CurrentTableName)
        End If
    End Sub

    Private Sub Para_DGV_CellBeginEdit_Event(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs)
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        If StrComp(dgv.Item(3, e.RowIndex).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Then
            If StrComp(dgv.Item(4, e.RowIndex).Value, PasswordFlag_AnWeng, CompareMethod.Text) = 0 Then
                '当前是暗文
                dgv.Item(e.ColumnIndex, e.RowIndex).Value = dgv.Item(5, e.RowIndex).Value
                dgv.Item(4, e.RowIndex).Value = PasswordFlag_MingWeng
            End If
        End If
    End Sub

    Private Sub Para_DGV_CellEndEdit_Event(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        If StrComp(dgv.Item(3, e.RowIndex).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Then
            If StrComp(dgv.Item(4, e.RowIndex).Value, PasswordFlag_MingWeng, CompareMethod.Text) = 0 Then
                '当前是明文
                dgv.Item(5, e.RowIndex).Value = dgv.Item(e.ColumnIndex, e.RowIndex).Value '当前的值转到5索引号去
                Dim strtemp As String = dgv.Item(5, e.RowIndex).Value
                dgv.Item(e.ColumnIndex, e.RowIndex).Value = GeneratXinStr(strtemp.Length)
                dgv.Item(4, e.RowIndex).Value = PasswordFlag_AnWeng
            End If
        End If
    End Sub

    Private Sub Para_DGV_CellClick_Event(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        If e.RowIndex < 0 Then
            Return
        End If
        If LCase(dgv.CurrentCell.GetType.Name) = LCase("DataGridViewButtonCell") Then
            '当前单元格为按键框
            RaiseEvent Para_FunKeyClickEvent(CurrentTableName, dgv.CurrentCell.RowIndex)
        ElseIf StrComp(dgv.Item(3, e.RowIndex).Value, ParaPanel_TypeDefOPR.ParaTypeEnum.CPassWordT.ToString(), CompareMethod.Text) = 0 And e.ColumnIndex = 1 Then
            '校验密码型-->唤出密码校验窗体
            Dim psi As ParaPanel_TypeDefOPR.PaWdStructType = Nothing
            RaiseEvent Para_GetPsWdStructInfoEvent(psi)

            Dim pwcp As New PassWordCheckPanelForm
            AddHandler pwcp.PassWordOutEvent, AddressOf PassWordCheckOutEvent

            pwcp.SetStruct(psi, False, dgv.Item(5, e.RowIndex).Value, e.RowIndex)
            pwcp.ShowDialog()

            RemoveHandler pwcp.PassWordOutEvent, AddressOf PassWordCheckOutEvent
            pwcp.Dispose()
        End If
    End Sub

    '----------------------------------- Scan面板控件的事件函数 -----------------------------------------------
    Private Sub Scan_DGV_CellDoubleClick_Event(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        If e.RowIndex >= 0 And e.ColumnIndex = 0 Then
            Scan_TextBox_Name.Text = dgv.CurrentCell.Value
        End If
    End Sub

    Private Sub Scanf_Btn_Scanf_Click_Event(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Scan_StarStopFlag = Not Scan_StarStopFlag
        RaiseEvent Scan_ScanSignalsSwitchEvent(CurrentTableName, Scan_StarStopFlag)
        '
        If Scan_StarStopFlag = False Then
            Scan_Button_Scanf.Text = Scan_StructInfo.Scan_ScanfBtnName_Start
        Else
            Scan_DataGridView.Rows.Clear()
            Scan_Button_Scanf.Text = Scan_StructInfo.Scan_ScanfBtnName_Stop
        End If
    End Sub

    Private Sub Scan_Btn_Save_Click_Event(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim changenum As Integer = 0

        If StrComp(Scan_TextBox_Name.Text, Scan_BackUpStr_Name, CompareMethod.Text) <> 0 Then
            '名称发生变化了
            changenum += 1
        End If

        If StrComp(Scan_TextBox_PassWord.Text, Scan_BackUpStr_PassWord, CompareMethod.Text) <> 0 Then
            '密码发生变化了
            changenum += 1
        End If

        If StrComp(Scan_ComboBox_Type.Text, Scan_BackUpStr_Type, CompareMethod.Text) <> 0 Then
            '连接类型发生变化了
            changenum += 1
        End If

        If changenum > 0 Then
            '有发生变化
            Dim pi_Name(changenum - 1) As String
            Dim pi_Value(changenum - 1) As String
            Dim wi As Integer = 0
            If StrComp(Scan_TextBox_Name.Text, Scan_BackUpStr_Name, CompareMethod.Text) <> 0 Then
                '名称发生变化了
                pi_Name(wi) = Scan_Label_Name.Text
                pi_Value(wi) = Scan_TextBox_Name.Text
                wi += 1
            End If
            If StrComp(Scan_TextBox_PassWord.Text, Scan_BackUpStr_PassWord, CompareMethod.Text) <> 0 Then
                '密码发生变化了
                pi_Name(wi) = Scan_Label_PassWord.Text
                pi_Value(wi) = Scan_TextBox_PassWord.Text
                wi += 1
            End If
            If StrComp(Scan_ComboBox_Type.Text, Scan_BackUpStr_Type, CompareMethod.Text) <> 0 Then
                '连接类型发生变化了
                pi_Name(wi) = Scan_Label_Type.Text
                pi_Value(wi) = Scan_ComboBox_Type.Text
                wi += 1
            End If
            RaiseEvent Para_WriteParaEvent(CurrentTableName, pi_Name, pi_Value)
        Else
            '未发生变化
            MsgBox(Para_StructInfo.Para_NoModifyTipStr)
        End If

    End Sub

    Private Sub Scanf_TextBox_PassWord_GotFocus_Event(ByVal sender As Object, ByVal e As System.EventArgs)
        Scan_TextBox_PassWord.PasswordChar = ""
    End Sub

    Private Sub Scanf_TextBox_PassWord_LostFocus_Event(ByVal sender As Object, ByVal e As System.EventArgs)
        Scan_TextBox_PassWord.PasswordChar = "*"
    End Sub

    '------------------------------------------------------------------------------------------------
    Private Function GeneratXinStr(ByVal xn As Integer) As String
        Dim str As String = ""
        If xn <= 0 Then
            Return str
        End If

        For pn As Integer = 0 To xn - 1 Step 1
            str &= "*"
        Next
        Return str
    End Function

    Private Sub SwitchDisplayPanel(ByVal ty As ParaPanel_TypeDefOPR.TableTypeEnum)
        If ty = ParaPanel_TypeDefOPR.TableTypeEnum.para Then
            ParaPanel.Visible = True
            ScanPanel.Visible = False
        ElseIf ty = ParaPanel_TypeDefOPR.TableTypeEnum.wifi Then
            ParaPanel.Visible = False
            ScanPanel.Visible = True
        Else
            ParaPanel.Visible = False
            ScanPanel.Visible = False
        End If
    End Sub

    Private Sub PassWordCheckOutEvent(ByVal pw As String, ByVal rn As Integer)
        Para_DataGridView.Item(5, rn).Value = pw
        Para_DataGridView.Item(1, rn).Value = GeneratXinStr(pw.Length)
    End Sub

    '------------------------------------------------------------------------------------------------

    Private Sub SelfReset()

        If ParaPanel IsNot Nothing Then
            ParaPanel.Dispose()
        End If
        ParaPanel = Nothing

        If ScanPanel IsNot Nothing Then
            ScanPanel.Dispose()
        End If
        ScanPanel = Nothing

        If BasePanel IsNot Nothing Then
            BasePanel.Dispose()
        End If
        BasePanel = Nothing
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
            End If
            SelfReset()
            ' TODO: 释放非托管资源(非托管对象)并重写下面的 Finalize()。
            ' TODO: 将大型字段设置为 null。
        End If
        Me.disposedValue = True
    End Sub

    ' TODO: 仅当上面的 Dispose(ByVal disposing As Boolean)具有释放非托管资源的代码时重写 Finalize()。
    'Protected Overrides Sub Finalize()
    '    ' 不要更改此代码。请将清理代码放入上面的 Dispose(ByVal disposing As Boolean)中。
    '    Dispose(False)
    '    MyBase.Finalize()
    'End Sub

    ' Visual Basic 添加此代码是为了正确实现可处置模式。
    Public Sub Dispose() Implements IDisposable.Dispose
        ' 不要更改此代码。请将清理代码放入上面的 Dispose(ByVal disposing As Boolean)中。
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class
