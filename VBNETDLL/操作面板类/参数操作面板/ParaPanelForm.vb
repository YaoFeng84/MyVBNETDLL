Friend Class ParaPanelForm

    Public Structure ParaKeyValueType
        Dim ParaName As String
        Dim ParaValue As String
    End Structure

    Public Structure TableNameType
        Dim TableName As String
        Dim TableType As String
    End Structure


    Public Event Para_WriteParaEvent(ByVal tabname As String, ByVal parainfo() As ParaKeyValueType)
    Public Event Para_ReadParaEvent(ByVal tabname As String)
    Public Event Para_RestoreParaEvent(ByVal tabname As String)
    Public Event Para_ExternEvent(ByVal pw As String)
    Public Event ExternKeyClickEvent(ByRef si As ParaPanel_TypeDefOPR.PaWdStructType)
    Public Event FunKeyClickEvent(ByVal tabname As String, ByVal fn As UInteger)
    Public Event Scan_ScanSignalsSwitchEvent(ByVal tabname As String, ByVal switchflag As Boolean)


    Private FormStructInfo As ParaPanel_TypeDefOPR.FormStructType
    Private ParaStructInfo As ParaPanel_TypeDefOPR.ParaStructType
    Private ScanStructInfo As ParaPanel_TypeDefOPR.ScanfStructType
    Private ParaTableNameListBoxBackupName As String
    Private PassWordSendThread As System.Threading.Thread = Nothing
    Private PassWordStr As String
    Private TableNameClickEnableFlag As Boolean = True
    ''
    Private ParaPanelObj As ParaPanelOPR = Nothing

    Private Sub ParaPanelForm_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ParaPanelObj_Dispose()
    End Sub

    Private Sub ParaPanelForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        TableNameClickEnableFlag = True

        With Me.TableNameDGV
            .Columns.Clear() '移除所有列
            Dim fontstyle As System.Drawing.Font = New System.Drawing.Font(.Font.FontFamily, 13) '字号设置为10
            .Font = fontstyle
            .RowTemplate.Height = 35 '行高设置
            .RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.EnableResizing  '行头为显示全部内容
            .AllowUserToAddRows = False '不允许用户添加
            .MultiSelect = False '禁止多行选择
            .ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '列头信息居中
            '.SelectionMode = DataGridViewSelectionMode.FullRowSelect '整行选择
            .ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '列标题中间对齐
            .RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
            .AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill '列宽模式为填充
            .AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None
            .RowHeadersVisible = False '不显示行头

            For cn As Integer = 0 To 1 Step 1
                .Columns.Add("", "")
                With .Columns(cn)
                    '.Width = 580
                    If cn = 1 Then '最后一列做为表类型信息暂存
                        .Visible = False
                    End If
                    '

                    .AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill '填充(设置为填充时，.Width列宽无效！！！)
                    .ReadOnly = True      '不可以修改
                    .SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable '不排序          
                    .DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '数据中间对齐

                End With

            Next
            '添加第0列


        End With


        RefreshStructInfo()
        '
        ParaPanelObj_Init()
        

        Dim ParaPanel = ParaPanelObj.OutParaPanel()
        Me.SplitContainer1.Panel2.Controls.Add(ParaPanel)
        ParaPanel.Dock = Windows.Forms.DockStyle.Fill
    End Sub

    Private Sub TableNameDGV_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TableNameDGV.SelectionChanged
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        'MsgBox("1  " & TableNameClickEnableFlag & "   " & ParaTableNameListBoxBackupName)
        If dgv.Rows.Count > 0 And StrComp(ParaTableNameListBoxBackupName, dgv.CurrentCell.Value, CompareMethod.Text) <> 0 And TableNameClickEnableFlag = True Then
            Dim Ttype As String = dgv.Item(1, dgv.CurrentCell.RowIndex).Value '取出当前表的类型
            '此处可根据表类型，切换不同的UI界面
            'MsgBox("2")
            '
            RaiseEvent Para_ReadParaEvent(dgv.CurrentCell.Value)
        End If
        ParaTableNameListBoxBackupName = dgv.CurrentCell.Value
    End Sub

    Private Sub ParaExtenBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ParaExtenBtn.Click
        Dim psi As ParaPanel_TypeDefOPR.PaWdStructType = Nothing
        RaiseEvent ExternKeyClickEvent(psi)

        Dim pwp As New PassWordPanelForm
        AddHandler pwp.PassWordOutEvent, AddressOf PassWordOutEvent

        pwp.SetStruct(psi, False)
        pwp.ShowDialog()

        RemoveHandler pwp.PassWordOutEvent, AddressOf PassWordOutEvent
        pwp.Dispose()
    End Sub

















    Public Sub DisplayTipInfo(ByVal str As String)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          DisplayTipWindow(str)
                      End Sub)
        Else
            ' 当前线程是UI线程
            DisplayTipWindow(str)
        End If
    End Sub

    Public Sub SetStructInfo(ByVal si As ParaPanel_TypeDefOPR.FormStructType, ByVal refresh As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          ModifyStructInfo(si, refresh)
                      End Sub)
        Else
            ' 当前线程是UI线程
            ModifyStructInfo(si, refresh)
        End If
    End Sub

    Public Sub SetStructInfo(ByVal si As ParaPanel_TypeDefOPR.ParaStructType, ByVal refresh As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          ModifyStructInfo(si, refresh)
                      End Sub)
        Else
            ' 当前线程是UI线程
            ModifyStructInfo(si, refresh)
        End If
    End Sub

    Public Sub SetStructInfo(ByVal si As ParaPanel_TypeDefOPR.ScanfStructType, ByVal refresh As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          ModifyStructInfo(si, refresh)
                      End Sub)
        Else
            ' 当前线程是UI线程
            ModifyStructInfo(si, refresh)
        End If
    End Sub

    Public Sub SetStatusBackRunColor(ByVal c As System.Drawing.Color)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          ModifyStatusBackRunColor(c)
                      End Sub)
        Else
            ' 当前线程是UI线程
            ModifyStatusBackRunColor(c)
        End If
    End Sub

    Public Sub AddParaTableNameInfo(ByVal tn() As TableNameType)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          AddParaTableName(tn)
                      End Sub)
        Else
            ' 当前线程是UI线程
            AddParaTableName(tn)
        End If
    End Sub

    Public Sub SetParaTableInfo(ByVal parai() As ParaPanel_TypeDefOPR.ParaItemType)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          SetParaTable(parai)
                      End Sub)
        Else
            ' 当前线程是UI线程
            SetParaTable(parai)
        End If
    End Sub

    Public Sub SetScanTableInfo(ByVal tablename As String, ByVal tabletype As String, ByVal runflag As String, ByVal parai() As ParaPanel_TypeDefOPR.ScanfItemType)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetScanTableInfo(tablename, tabletype, runflag, parai)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetScanTableInfo(tablename, tabletype, runflag, parai)
        End If
    End Sub



    '**************** PassWordSendThread相关 **********************************
    Private Sub PassWordSendThread_InitAndStart()
        PassWordSendThread_Dispose()
        PassWordSendThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf PassWordSendThread_Method)) '实例化线程对象
        PassWordSendThread.IsBackground = True '线程后台运行
        PassWordSendThread.Start() '启动线程
    End Sub

    Private Sub PassWordSendThread_Dispose()
        If PassWordSendThread IsNot Nothing Then
            If PassWordSendThread.IsAlive = True Then
                PassWordSendThread.Abort()
            End If
        End If
        PassWordSendThread = Nothing
    End Sub

    Private Sub PassWordSendThread_Method()

        RaiseEvent Para_ExternEvent(PassWordStr)

    End Sub

    '**************************************************************************

    Private Sub ModifyStructInfo(ByVal si As ParaPanel_TypeDefOPR.FormStructType, ByVal refresh As Boolean)
        FormStructInfo = si

        If ParaPanelObj IsNot Nothing Then
            ParaPanelObj.SetStructInfo(si, refresh)
        End If


        If refresh = True Then
            RefreshStructInfo()
        End If

    End Sub

    Private Sub ModifyStructInfo(ByVal si As ParaPanel_TypeDefOPR.ParaStructType, ByVal refresh As Boolean)
        ParaStructInfo = si

        If ParaPanelObj IsNot Nothing Then
            ParaPanelObj.SetStructInfo(si, refresh)
        End If


        If refresh = True Then
            RefreshStructInfo()
        End If

    End Sub

    Private Sub ModifyStructInfo(ByVal si As ParaPanel_TypeDefOPR.ScanfStructType, ByVal refresh As Boolean)
        ScanStructInfo = si

        If ParaPanelObj IsNot Nothing Then
            ParaPanelObj.SetStructInfo(si, refresh)
        End If


        If refresh = True Then
            RefreshStructInfo()
        End If

    End Sub

    Private Sub ModifyStatusBackRunColor(ByVal c As System.Drawing.Color)
        With Me.BackColorTbl
            .BackColor = c
        End With
    End Sub

    Private Sub AddParaTableName(ByVal tn() As TableNameType)
        '查重后，添加，并选中首个名称
        TableNameClickEnableFlag = False

        With Me.TableNameDGV
            For ti As Integer = 0 To tn.Length - 1 Step 1
                If IsStringInTableNameDGV(Me.TableNameDGV, tn(ti).TableName) = False Then
                    .Rows.Add(tn(ti).TableName, tn(ti).TableType)
                End If
            Next
            '选中首项
            For rn As Integer = 0 To .Rows.Count - 1 Step 1
                If StrComp(tn(0).TableName, .Item(0, rn).Value, CompareMethod.Text) = 0 Then
                    .CurrentCell = .Item(0, rn)
                    Exit For
                End If
            Next
            '
            ParaTableNameListBoxBackupName = tn(0).TableName
        End With

        TableNameClickEnableFlag = True
    End Sub

    Private Sub SetParaTable(ByVal parai() As ParaPanel_TypeDefOPR.ParaItemType)

        '
        If ParaPanelObj IsNot Nothing Then
            ParaPanelObj.SetParaTableInfo(ParaTableNameListBoxBackupName, Me.TableNameDGV.Item(1, Me.TableNameDGV.CurrentCell.RowIndex).Value, parai)
        End If

    End Sub

    Private Sub __SetScanTableInfo(ByVal tablename As String, ByVal tabletype As String, ByVal runflag As String, ByVal parai() As ParaPanel_TypeDefOPR.ScanfItemType)
        If ParaPanelObj IsNot Nothing Then
            ParaPanelObj.SetScanTableInfo(tablename, tabletype, runflag, parai)
        End If
    End Sub

    Private Sub DisplayTipWindow(ByVal str As String)
        MsgBox(str, MsgBoxStyle.OkOnly, "")
    End Sub











    Private Sub RefreshStructInfo()
        Me.Text = FormStructInfo.WindowText
        Try
            Dim ico As New System.Drawing.Icon(FormStructInfo.WindowLogoFFN, 32, 32)
            Me.Icon = ico
        Catch ex As Exception
        End Try
        '通过判断是否为空，来设置扩展按键是否显示
        If StrComp(FormStructInfo.ExtBtnName, "", CompareMethod.Text) <> 0 Then
            Me.ParaExtenBtn.Visible = True
        Else
            Me.ParaExtenBtn.Visible = False
        End If
        Me.ParaExtenBtn.Text = FormStructInfo.ExtBtnName
        '
        Try
            Me.ParaExtenBtn.Image = System.Drawing.Image.FromFile(FormStructInfo.ExtBtnPicFFN)
        Catch ex As Exception
        End Try
    End Sub

    Private Function IsStringInTableNameDGV(ByVal dgv As System.Windows.Forms.DataGridView, ByVal searchString As String) As Boolean

        If dgv.Rows.Count = 0 Then
            Return False
        End If

        ' 遍历ListBox的Items集合  
        For rn As Integer = 0 To dgv.Rows.Count - 1 Step 1
            If StrComp(searchString, dgv.Item(0, rn).Value, CompareMethod.Text) = 0 Then
                '找到相同的
                Return True
            End If
        Next

        ' 如果没有找到匹配的字符串，返回False  
        Return False
    End Function

    Private Sub PassWordOutEvent(ByVal pw As String)
        PassWordStr = pw
        PassWordSendThread_InitAndStart()
    End Sub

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

    '********************************** ParaPanelObj相关 ****************************************
    Private Sub ParaPanelObj_Init()
        ParaPanelObj_Dispose()
        ParaPanelObj = New ParaPanelOPR()
        AddHandler ParaPanelObj.Para_ReadParaEvent, AddressOf Panel_Para_ReadParaEvent
        AddHandler ParaPanelObj.Para_WriteParaEvent, AddressOf Panel_Para_WriteParaEvent
        AddHandler ParaPanelObj.Para_RestoreParaEvent, AddressOf Panel_Para_RestoreParaEvent
        AddHandler ParaPanelObj.Para_FunKeyClickEvent, AddressOf Panel_Para_FunKeyClickEvent
        AddHandler ParaPanelObj.Para_GetPsWdStructInfoEvent, AddressOf Panel_Para_GetPsWdStructInfoEvent
        AddHandler ParaPanelObj.Scan_ScanSignalsSwitchEvent, AddressOf Panel_Scan_ScanSignalsSwitchEvent
    End Sub

    Private Sub ParaPanelObj_Dispose()
        If ParaPanelObj IsNot Nothing Then
            RemoveHandler ParaPanelObj.Para_ReadParaEvent, AddressOf Panel_Para_ReadParaEvent
            RemoveHandler ParaPanelObj.Para_WriteParaEvent, AddressOf Panel_Para_WriteParaEvent
            RemoveHandler ParaPanelObj.Para_RestoreParaEvent, AddressOf Panel_Para_RestoreParaEvent
            RemoveHandler ParaPanelObj.Para_FunKeyClickEvent, AddressOf Panel_Para_FunKeyClickEvent
            RemoveHandler ParaPanelObj.Para_GetPsWdStructInfoEvent, AddressOf Panel_Para_GetPsWdStructInfoEvent
            RemoveHandler ParaPanelObj.Scan_ScanSignalsSwitchEvent, AddressOf Panel_Scan_ScanSignalsSwitchEvent
            ParaPanelObj.Dispose()
        End If
        ParaPanelObj = Nothing
    End Sub

    Private Sub Panel_Para_ReadParaEvent(ByVal tabname As String)
        If Me.TableNameDGV.Rows.Count > 0 Then
            '有表名
            RaiseEvent Para_ReadParaEvent(tabname)
        Else
            '无表名
            RaiseEvent Para_ExternEvent("")
        End If
    End Sub

    Private Sub Panel_Para_WriteParaEvent(ByVal tabname As String, ByVal paraname() As String, ByVal paravalue() As String)
        Dim pi(paraname.Length - 1) As ParaKeyValueType
        For pn As Integer = 0 To pi.Length - 1 Step 1
            pi(pn).ParaName = paraname(pn)
            pi(pn).ParaValue = paravalue(pn)
        Next
        RaiseEvent Para_WriteParaEvent(tabname, pi)
    End Sub

    Private Sub Panel_Para_RestoreParaEvent(ByVal tabname As String)
        If Me.TableNameDGV.Rows.Count > 0 Then
            RaiseEvent Para_RestoreParaEvent(tabname)
        End If
    End Sub

    Private Sub Panel_Para_FunKeyClickEvent(ByVal tabname As String, ByVal fn As UInteger)
        RaiseEvent FunKeyClickEvent(tabname, fn)
    End Sub

    Private Sub Panel_Para_GetPsWdStructInfoEvent(ByRef si As ParaPanel_TypeDefOPR.PaWdStructType)
        RaiseEvent ExternKeyClickEvent(si)
    End Sub

    Private Sub Panel_Scan_ScanSignalsSwitchEvent(ByVal tabname As String, ByVal switchflag As Boolean)
        If Me.TableNameDGV.Rows.Count > 0 Then
            RaiseEvent Scan_ScanSignalsSwitchEvent(tabname, switchflag)
        End If
    End Sub










    
    Private dflag As Boolean = False
    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        'If dflag = False Then
        '    ParaPanelObj.SelectPanel(1)
        '    dflag = True
        'Else
        '    ParaPanelObj.SelectPanel(0)
        '    dflag = False
        'End If
    End Sub


End Class