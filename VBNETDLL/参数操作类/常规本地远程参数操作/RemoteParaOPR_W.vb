Public Class RemoteParaOPR_W
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 远程参数操作类的【前端】
    ' 
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Event OutDataEvent(ByVal dp() As Byte, ByVal dl As UInteger) '输出数据事件
    Public Event OprationOKEvent(ByVal timeoutflag As Boolean) '操作完成事件
    Public Event WindowsCloseEvent() '窗口关闭事件
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private BaseTimerLoopFlag As Boolean = False

    Private ParaConfigInf As ParaTabPage_Base.RemoteParaTable_W = Nothing '参数配置信息
    '发送缓存和线程
    '之所以使用发送缓存和线程，主要目的是因为产生发送数据的事件基本上是由UI线程触发产生了
    '如果由UI线程来进行发送数据，当发送数据较多，或其他原因导致发送数据卡住，则UI线程也会被卡住
    'UI线程一卡住，整个窗口就会无法响应。。。。。
    Private SendBuffer As MyDll.BufferOPR = Nothing
    Private SendThread As System.Threading.Thread = Nothing
    Private SendThreadLoopFlag As Boolean = False
    '解码资源定义
    'Private SendBuffer As BufferOPR = Nothing '这个是发送缓存
    Private ParaOPRObj As ArrayList = Nothing '参数操作对象
    '解码参数配置    
    Private OprSecCount As Integer '操作秒计数
    Private BaseTimerMS As Integer = 500 '基础毫秒数
    Private BaseSecCount As Integer '基础秒计数    
    '
    Private CmdDecodeObj As RemotePara_ATCmdDecode = Nothing
    '
    Private AckJsonSTR As String = ""


    '用户操作控制相关
    Private Enum OprStatus
        空闲
        请求获取参数
        等待获取参数响应
        处理获取参数应答_正确 '是获取参数响应
        处理获取参数应答_错误 '不是获取参数响应
        请求设置参数
        等待设置参数响应
        请求恢复参数
        等待恢复参数响应
        End_Nothing
    End Enum
    Private OprStatusFlag As OprStatus = OprStatus.空闲
    Private 允许Page切换标志 As Boolean = True
    Private 当前Page名 As String = ""
    Private 事件互斥标志 As System.Threading.AutoResetEvent = Nothing  '互斥变量申明
    Private WindowsDisplayFlag As Boolean = False
    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    '构造函数
    Sub New(ByVal lpc As ParaTabPage_Base.RemoteParaTable_W)

        ' 此调用是设计器所必需的。
        InitializeComponent()

        ' 在 InitializeComponent() 调用之后添加任何初始化。
        ParaConfigInf = lpc
        CmdDecodeObj_Init() '在此初始化，可以使用里面的命令串
    End Sub

    Private Sub RemoteParaOPR_W_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        RaiseEvent WindowsCloseEvent()
        'MsgBox("开始关了")
        SelfReset()
        'MsgBox("完成关了")
    End Sub

    Private Sub RemoteParaOPR_W_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Text = ParaConfigInf.WindowsText
        Try
            Dim ico As New Drawing.Icon(ParaConfigInf.WindowsIcoFFN, 32, 32)
            Me.Icon = ico ' My.Resources.NetPrinter
        Catch ex As Exception
        End Try
        '
        ParaLangInfoOjb_Init()
        '
        SendBuffer_Init()
        '
        事件互斥标志 = New System.Threading.AutoResetEvent(True) '互斥对象实例化
        '
        ParaOPRObj_Init()

        WindowsDisplayFlag = False
        Me.Opacity = 0  '设置窗体透明度为0
        Me.ShowInTaskbar = False

        BaseTimerLoopFlag = True
        BaseTimerQuicStart()

        SendThread_InitAndStart()

    End Sub

    Private Sub TabControl1_Selecting(ByVal sender As Object, ByVal e As System.Windows.Forms.TabControlCancelEventArgs) Handles TabControl1.Selecting
        If 允许Page切换标志 = True Then
            '允许切换
            当前Page名 = Me.TabControl1.SelectedTab.Name '当前选中的页名
        Else
            '禁止切换
            Me.TabControl1.SelectedTab = Me.TabControl1.TabPages(当前Page名)
        End If
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 启动获取远程参数接口
    ''' 注意：需要用UI线程来调用，其他非UI线程调用会导致BaseTimer启动不正常!!!
    ''' </summary>
    ''' <returns>True:启动获取成功 False:启动获取失败</returns>
    ''' <remarks>获取到远程参数后会自动开启一个参数操作的窗口UI</remarks>
    Public Function GetRemotePara() As Boolean
        GetRemotePara = False
        If StrComp(ParaConfigInf.DeviceID, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        Me.Show() '开启窗口
        'Me.Hide()

        '往发送缓存写入获取所有参数的命令
        If WriteGetAllParaCmdToSendBuffer() = True Then
            GetRemotePara = True
        End If

    End Function

    ' ''' <summary>
    ' ''' 模块输出缓存(当本类要将数据传给远程时，那么这个数据就会被放进这个缓存中，由其他模块来读取传出)
    ' ''' </summary>
    ' ''' <param name="rp">字节数组存放空间</param>
    ' ''' <param name="rl">字节数组存放空间字节数</param>
    ' ''' <returns>实际从输出缓存读取到的字节数</returns>
    ' ''' <remarks>采用直读的方式</remarks>
    'Public Function OutBufferData(ByVal rp() As Byte, ByVal rl As UInteger) As Integer
    '    OutBufferData = 0
    '    'If SendBuffer IsNot Nothing Then
    '    '    OutBufferData = SendBuffer.BufferRead(True, rp, rl)
    '    'End If
    'End Function

    ''' <summary>
    ''' 模块输入缓存(从其他地方接收到的数据要传给本类时，则将数据放进这个缓存中)
    ''' </summary>
    ''' <param name="rp">字节数据空间首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="rl">待输入字节数</param>
    ''' <returns>实际写入到输入缓存的字节数</returns>
    ''' <remarks></remarks>
    Public Function InBufferData(ByVal rp() As Byte, ByVal offset As UInteger, ByVal rl As UInteger) As Integer
        'InBufferData = 0
        '因为本类的实例只有在参数窗口开启的时候才有效，如果参数操作窗口关闭，本类实例输入缓存是不存在的，这时要考虑不要将上层代码卡住
        InBufferData = rl '防止本类对象在上层代码被释放后，其值不是Nothing时，上层代码卡住
        'If ReceBuffer IsNot Nothing Then
        '    InBufferData = ReceBuffer.BufferWrite(rp, offset, rl)
        'End If
        If CmdDecodeObj IsNot Nothing Then
            InBufferData = CmdDecodeObj.InData(rp, offset, rl)
            If InBufferData > 0 Then
                '有接收新的数据----刷新定时器
                OprSecCount = 0 '操作秒计数清零
            End If
        End If
    End Function


    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '********************** 以下是参数操作对象相关 实例化 和 事件 ******************************
    Private Sub ParaOPRObj_Init()
        ParaOPRObj_Dispose()
        ParaOPRObj = New ArrayList
        ParaOPRObj.Clear()
    End Sub

    Private Sub ParaOPRObj_Add(ByVal paramopr As ParaTabPage)
        If ParaOPRObj Is Nothing Then
            ParaOPRObj = New ArrayList
        End If

        '判断是否存在相同的表，有则删除，再添加
        If ParaOPRObj.Count > 0 Then
            Dim saveobj As ParaTabPage
            For n As Integer = 0 To ParaOPRObj.Count - 1 Step 1
                saveobj = ParaOPRObj(n)
                If StrComp(saveobj.GetTableName(), paramopr.GetTableName(), CompareMethod.Text) = 0 Then
                    '已存在，删除
                    RemoveHandler saveobj.ReadEvent, AddressOf ReadEvent
                    RemoveHandler saveobj.WriteEvent, AddressOf WriteEvent
                    RemoveHandler saveobj.WriteFailEvent, AddressOf WriteFailEvent
                    RemoveHandler saveobj.WriteOKEvent, AddressOf WriteOKEvent
                    RemoveHandler saveobj.GenarateDefaultParaJsonEvent, AddressOf GenarateDefaultParaJsonEvent
                    RemoveHandler saveobj.GenarateSetParaJsonEvent, AddressOf GenarateSetParaJsonEvent
                    RemoveHandler saveobj.CmdKeyEvent, AddressOf CmdKeyEvent
                    ParaOPRObj.RemoveAt(n)
                    Try
                        saveobj.Dispose()
                    Catch ex As Exception
                    End Try
                    Exit For
                End If
            Next
        End If

        '添加
        AddHandler paramopr.WriteOKEvent, AddressOf WriteOKEvent
        AddHandler paramopr.WriteEvent, AddressOf WriteEvent
        AddHandler paramopr.WriteFailEvent, AddressOf WriteFailEvent
        AddHandler paramopr.ReadEvent, AddressOf ReadEvent
        AddHandler paramopr.GenarateDefaultParaJsonEvent, AddressOf GenarateDefaultParaJsonEvent
        AddHandler paramopr.GenarateSetParaJsonEvent, AddressOf GenarateSetParaJsonEvent
        AddHandler paramopr.CmdKeyEvent, AddressOf CmdKeyEvent
        ParaOPRObj.Add(paramopr)
    End Sub

    Private Sub ParaOPRObj_ModifyINF(ByVal tn As String, ByVal inf As String)
        If ParaOPRObj IsNot Nothing Then
            If ParaOPRObj.Count > 0 Then
                Dim saveobj As ParaTabPage
                For n As Integer = 0 To ParaOPRObj.Count - 1 Step 1
                    saveobj = ParaOPRObj(n)
                    If StrComp(saveobj.GetTableName(), tn, CompareMethod.Text) = 0 Then
                        '已存在
                        saveobj.ModifyStatusINF(inf)
                        Exit Sub
                    End If
                Next
            End If
        End If
    End Sub

    Private Sub ParaOPRObj_Dispose()
        'MsgBox("P关")

        If ParaOPRObj IsNot Nothing Then
            Dim pot As ParaTabPage = Nothing

            For nn As Integer = 0 To ParaOPRObj.Count - 1 Step 1
                pot = ParaOPRObj(nn)
                RemoveHandler pot.ReadEvent, AddressOf ReadEvent
                RemoveHandler pot.WriteEvent, AddressOf WriteEvent
                RemoveHandler pot.WriteFailEvent, AddressOf WriteFailEvent
                RemoveHandler pot.WriteOKEvent, AddressOf WriteOKEvent
                RemoveHandler pot.GenarateDefaultParaJsonEvent, AddressOf GenarateDefaultParaJsonEvent
                RemoveHandler pot.GenarateSetParaJsonEvent, AddressOf GenarateSetParaJsonEvent
                RemoveHandler pot.CmdKeyEvent, AddressOf CmdKeyEvent
                If nn < ParaOPRObj.Count - 1 Then
                    pot.Dispose() '如果都DIspose掉，则需要点击关闭按键2次才可以，原因是所有的ParaOPR2对象都Dispose后，关闭线程执行会被打断，故留最后一个不Dispose，具体原因待分析
                End If

            Next

            'MsgBox("P1关")
            ParaOPRObj.Clear()
            'MsgBox("P2关")
        End If
        ParaOPRObj = Nothing
    End Sub


    Private Sub ReadEvent(ByVal tname As String, ByRef goflag As Boolean)
        事件互斥标志.WaitOne()
        If OprStatusFlag = OprStatus.空闲 Then
            '写 获取所有参数命令 到 发送缓存
            'MsgBox(tname)
            If WriteGetAllParaCmdToSendBuffer() = True Then
                '写命令成功
                goflag = True '事件继续
                'MsgBox("1111")
            End If
        Else
            '操作未完成，请稍候
            'MsgBox("操作未完成，请稍候!!!")
            MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.远程参数窗口结果1))
        End If
        事件互斥标志.Set()
    End Sub

    Private Sub GenarateDefaultParaJsonEvent(ByVal tname As String, ByVal jsonstr As String, ByRef goflag As Boolean)
        事件互斥标志.WaitOne()
        If OprStatusFlag = OprStatus.空闲 Then
            '写 获取所有参数命令 到 发送缓存
            If WriteDefaultParaCmdToSendBuffer(jsonstr) = True Then
                '写命令成功
                goflag = True '事件继续
            End If
        Else
            '操作未完成，请稍候
            'MsgBox("操作未完成，请稍候!!!")
            MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.远程参数窗口结果1))
        End If
        事件互斥标志.Set()
    End Sub

    Private Sub WriteEvent(ByVal tname As String, ByRef goflag As Boolean)
        事件互斥标志.WaitOne()
        If OprStatusFlag = OprStatus.空闲 Then
            '写 获取所有参数命令 到 发送缓存
            goflag = True '事件继续
        Else
            '操作未完成，请稍候
            'MsgBox("操作未完成，请稍候!!!")
            MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.远程参数窗口结果1))
        End If
        事件互斥标志.Set()
    End Sub

    Private Sub GenarateSetParaJsonEvent(ByVal tname As String, ByVal setjsonstr As String)
        'MsgBox("来了老弟1")
        事件互斥标志.WaitOne()
        'MsgBox("来了老弟2")
        WriteSetParaCmdToSendBuffer(setjsonstr)
        事件互斥标志.Set()
    End Sub

    Private Sub WriteFailEvent(ByVal tname As String)
        事件互斥标志.WaitOne()
        StopOprTimer()
        RaiseEvent OprationOKEvent(False)
        'MsgBox("参数保存失败!!!")
        MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果7))
        事件互斥标志.Set()
    End Sub

    Private Sub WriteOKEvent(ByVal tname As String)
        事件互斥标志.WaitOne()
        StopOprTimer()
        RaiseEvent OprationOKEvent(False)
        'MsgBox("参数保存成功!!!")
        MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果5))
        事件互斥标志.Set()
    End Sub

    Private Sub CmdKeyEvent(ByVal tname As String, ByVal cp() As Byte, ByVal cl As UInteger)
        事件互斥标志.WaitOne()

        If cl > 0 Then
            'RaiseEvent OutDataEvent(cp, cl)
            SendBuffer.BufferWrite(cp, cl)
        End If

        事件互斥标志.Set()
    End Sub

    Private Sub Tabpage_Add(ByVal paratabpage As System.Windows.Forms.TabPage)
        允许Page切换标志 = True

        If Me.TabControl1.TabPages.Count > 0 Then
            '判断是否存在同名的表，存在，则删除，重新将新的表添加进去
            Dim newtname As String = paratabpage.Text '新表名
            For tn As Integer = 0 To Me.TabControl1.TabPages.Count - 1 Step 1
                If StrComp(newtname, Me.TabControl1.TabPages(tn).Text, CompareMethod.Text) = 0 Then
                    '找到同名的表，删除
                    Me.TabControl1.TabPages.Remove(Me.TabControl1.TabPages(tn))
                    'MsgBox("删除了")
                    Exit For
                End If
            Next
        End If

        Me.TabControl1.TabPages.Add(paratabpage) '添加paratabpage到控件中
        Me.TabControl1.SelectedTab = paratabpage '选中当前页
        Me.TabControl1.Refresh() '表格刷新
        当前Page名 = paratabpage.Text '新表名
    End Sub
    '*****************************************************
    '写获取所有参数命令到发送缓存
    Private Function WriteGetAllParaCmdToSendBuffer() As Boolean
        WriteGetAllParaCmdToSendBuffer = False

        Dim strcmd As String = CmdDecodeObj.ATCmd_GetAllParaCmd   'AtCmd_RequestUserPara
        If ParaConfigInf.CMDMode = ParaTabPage_Base.AccessPermissionType.AdvanceLevel Then
            strcmd = CmdDecodeObj.ATCmd_AdvanceGetAllPara 'AtCmd_RequestAdvancePara
        ElseIf ParaConfigInf.CMDMode = ParaTabPage_Base.AccessPermissionType.FactoryLevel Then
            strcmd = CmdDecodeObj.ATCmd_FactoryGetAllPara 'AtCmd_RequestFactoryPara
        ElseIf ParaConfigInf.CMDMode = ParaTabPage_Base.AccessPermissionType.VersionLevel Then
            strcmd = CmdDecodeObj.ATCmd_VersionGetAllPara
        End If
        strcmd &= ("=" & ParaConfigInf.DeviceID & vbCrLf)

        Dim otherobj As New OtherFUN
        Dim sd() As Byte = otherobj.StringToByte_936(strcmd)
        otherobj.Dispose()


        If SendBuffer.BufferWrite(sd, sd.Length) = sd.Length Then
            StartOprTimer(OprStatus.等待获取参数响应)
            WriteGetAllParaCmdToSendBuffer = True
            'MsgBox(strcmd & "oooo")
        End If




        'RaiseEvent OutDataEvent(sd, sd.Length)
        'StartOprTimer(OprStatus.等待获取参数响应)
        'WriteGetAllParaCmdToSendBuffer = True

    End Function

    '写恢复出厂值参数命令到发送缓存
    Private Function WriteDefaultParaCmdToSendBuffer(ByVal jsonstr As String) As Boolean
        WriteDefaultParaCmdToSendBuffer = False

        Dim strcmd As String = CmdDecodeObj.ATCmd_DefaultParaCmd ' AtCmd_RequestDefaultPara
        strcmd &= ("=" & ParaConfigInf.DeviceID & jsonstr & vbCrLf)
        Dim otherobj As New OtherFUN
        Dim sd() As Byte = otherobj.StringToByte_936(strcmd)
        otherobj.Dispose()

        If SendBuffer.BufferWrite(sd, sd.Length) = sd.Length Then
            StartOprTimer(OprStatus.等待恢复参数响应)
            WriteDefaultParaCmdToSendBuffer = True
        End If

        'RaiseEvent OutDataEvent(sd, sd.Length)
        'StartOprTimer(OprStatus.等待恢复参数响应)
        'WriteDefaultParaCmdToSendBuffer = True
    End Function

    '写设置参数命令到发送缓存
    Private Function WriteSetParaCmdToSendBuffer(ByVal jsonstr As String) As Boolean
        WriteSetParaCmdToSendBuffer = False
        'MsgBox("来了老弟3")
        Dim strcmd As String = CmdDecodeObj.ATCmd_SetParaCmd 'AtCmd_RequestSetPara
        strcmd &= ("=" & ParaConfigInf.DeviceID & jsonstr & vbCrLf)
        Dim otherobj As New OtherFUN
        Dim sd() As Byte = otherobj.StringToByte_936(strcmd)
        otherobj.Dispose()
        'MsgBox("来了老弟4 ---> " & sd.Length.ToString)
        'MsgBox(strcmd)
        If SendBuffer.BufferWrite(sd, sd.Length) = sd.Length Then
            StartOprTimer(OprStatus.等待设置参数响应)
            'MsgBox("来了老弟5")
            WriteSetParaCmdToSendBuffer = True
        End If

        'RaiseEvent OutDataEvent(sd, sd.Length)
        'StartOprTimer(OprStatus.等待设置参数响应)
        'WriteSetParaCmdToSendBuffer = True
    End Function

    Private Sub StartOprTimer(ByVal status As OprStatus)
        OprStatusFlag = status
        允许Page切换标志 = False '禁止Page页切换
        OprSecCount = 0 '操作秒计数清零
    End Sub

    Private Sub StopOprTimer()
        OprStatusFlag = OprStatus.空闲
        允许Page切换标志 = True  '允许Page页切换
        OprSecCount = 0 '操作秒计数清零
    End Sub

    '********************** SendBuffer相关 ******************************
    Private Sub SendBuffer_Init()
        SendBuffer_Dispose()
        SendBuffer = New BufferOPR(ParaConfigInf.OprBufferMaxSize)
        SendBuffer.BufferReset()
    End Sub

    Private Sub SendBuffer_Dispose()
        If SendBuffer IsNot Nothing Then
            SendBuffer.BufferReset()
            SendBuffer.Dispose()
        End If
        SendBuffer = Nothing
    End Sub

    '********************** 以下是CmdDecodeObj相关 ************************
    Private Sub CmdDecodeObj_Init()
        CmdDecodeObj_Dispose()
        Dim cnf As RemotePara_ATCmdDecode.RemotePara_ATCmdDecode_ConfigInf
        cnf.DeadDataSecNum = ParaConfigInf.OprWaitMaxSecNum
        cnf.InterBufferMaxSize = ParaConfigInf.OprBufferMaxSize
        CmdDecodeObj = New RemotePara_ATCmdDecode(cnf)
        AddHandler CmdDecodeObj.OutRequestParaAckEvent, AddressOf OutRequestParaAckEvent
        AddHandler CmdDecodeObj.OutRequestSetParaAckEvent, AddressOf OutRequestSetParaAckEvent
        AddHandler CmdDecodeObj.OutRequestDefaultParaAckEvent, AddressOf OutRequestDefaultParaAckEvent
    End Sub

    Private Sub CmdDecodeObj_Dispose()
        If CmdDecodeObj IsNot Nothing Then
            RemoveHandler CmdDecodeObj.OutRequestParaAckEvent, AddressOf OutRequestParaAckEvent
            RemoveHandler CmdDecodeObj.OutRequestSetParaAckEvent, AddressOf OutRequestSetParaAckEvent
            RemoveHandler CmdDecodeObj.OutRequestDefaultParaAckEvent, AddressOf OutRequestDefaultParaAckEvent
            CmdDecodeObj.Dispose()
        End If
        CmdDecodeObj = Nothing
    End Sub

    Private Sub OutRequestParaAckEvent(ByVal jsonstr As String)
        'MsgBox(jsonstr)
        If OprStatusFlag = OprStatus.等待获取参数响应 Then
            '处于等待获取参数响应
            'MsgBox("获取")
            AckJsonSTR = jsonstr
            While StrComp(AckJsonSTR, "", CompareMethod.Text) <> 0
                '等待处理完成
                Threading.Thread.Sleep(1)
            End While
        End If
    End Sub

    Private Sub OutRequestSetParaAckEvent(ByVal jsonstr As String)
        If OprStatusFlag = OprStatus.等待设置参数响应 Then
            'MsgBox("设置")
            AckJsonSTR = jsonstr
            While StrComp(AckJsonSTR, "", CompareMethod.Text) <> 0
                '等待处理完成
                Threading.Thread.Sleep(1)
            End While
        End If
    End Sub

    Private Sub OutRequestDefaultParaAckEvent(ByVal jsonstr As String)
        If OprStatusFlag = OprStatus.等待恢复参数响应 Then
            'MsgBox("恢复")
            AckJsonSTR = jsonstr
            While StrComp(AckJsonSTR, "", CompareMethod.Text) <> 0
                '等待处理完成
                Threading.Thread.Sleep(1)
            End While
        End If
    End Sub

    '********************** 以下是SendThread相关 ********************
    Private Sub SendThread_InitAndStart()
        SendThread_Dispose()
        SendThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf SendThread_Method)) '实例化线程对象
        SendThread.IsBackground = True '线程后台运行
        SendThread.Start() '启动线程
    End Sub

    Private Sub SendThread_Dispose()
        If SendThread IsNot Nothing Then
            If SendThread.IsAlive = True Then
                SendThread.Abort()
            End If
        End If
        SendThreadLoopFlag = False
        SendThread = Nothing
    End Sub

    Private Sub SendThread_Method()
        '之所以使用发送缓存和线程，主要目的是因为产生发送数据的事件基本上是由UI线程触发产生了
        '如果由UI线程来进行发送数据，当发送数据较多，或其他原因导致发送数据卡住，则UI线程也会被卡住
        'UI线程一卡住，整个窗口就会无法响应。。。。。
        Dim sd(ParaConfigInf.OprBufferMaxSize) As Byte
        Dim sl As Integer
        SendThreadLoopFlag = True

        While SendThreadLoopFlag = True
            Threading.Thread.Sleep(1)

            If SendBuffer IsNot Nothing Then
                sl = SendBuffer.BufferRead(True, sd, sd.Length)
                If sl > 0 Then
                    'MsgBox("来了老弟6 ---> " & sl.ToString)
                    RaiseEvent OutDataEvent(sd, sl)
                End If
            End If

        End While


    End Sub

    '********************** 以下是基础定时器 ******************************
    Private Sub BaseTimerQuicStart()
        Me.BaseTimer.Enabled = True
        Me.BaseTimer.Interval = 1
        Me.BaseTimer.Start()
    End Sub

    Private Sub BaseTimerStart()
        Me.BaseTimer.Enabled = True
        Me.BaseTimer.Interval = BaseTimerMS
        Me.BaseTimer.Start()
    End Sub

    Private Sub BaseTimerStop()
        Me.BaseTimer.Stop()
    End Sub

    Private Sub BaseTimer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles BaseTimer.Tick
        'MsgBox("1")
        BaseTimerStop()


        '秒计数
        BaseSecCount += 1
        If BaseSecCount >= 1000 \ BaseTimerMS Then
            BaseSecCount = 0
            '此处是秒进入

            If OprStatusFlag <> OprStatus.空闲 Then
                '非空闲，启动定时超时
                'MsgBox(ParaConfigInf.OprWaitMaxSecNum.ToString)
                OprSecCount += 1
                If OprSecCount >= ParaConfigInf.OprWaitMaxSecNum Then
                    '操作超时
                    StopOprTimer()
                    'ParaOPRObj_ModifyINF(当前Page名, "操作超时!!!")
                    ParaOPRObj_ModifyINF(当前Page名, ParaLangInfoOjb.GetString(ParaLanguage.LII.远程参数窗口结果2))
                    RaiseEvent OprationOKEvent(True)
                    'MsgBox("操作超时!!!") '-------另一线程触发提示
                    MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.远程参数窗口结果2))

                    If Me.TabControl1.TabPages.Count <= 0 Then
                        Me.Close()
                    End If
                End If

            End If

        End If

        'MsgBox("2")
        'MsgBox(AckJsonSTR)


        'Json字符串处理判断
        If StrComp(AckJsonSTR, "", CompareMethod.Text) <> 0 Then
            '

            If OprStatusFlag = OprStatus.等待获取参数响应 Or OprStatusFlag = OprStatus.等待恢复参数响应 Then
                ''分别读取各参数页
                Dim getparatabflag As Boolean = False '获取到参数表标志
                Dim ptptemp As System.Windows.Forms.TabPage = Nothing
                For n As Integer = 0 To Integer.MaxValue Step 1
                    'MsgBox("新实例化")
                    Dim paraoprtemp As New ParaTabPage(ParaConfigInf.KeyInf)

                    'MsgBox(AckJsonSTR)

                    ptptemp = paraoprtemp.GenerateFullTabParaFromStr(AckJsonSTR, n)
                    If ptptemp IsNot Nothing Then
                        '有提取出页面信息

                        'MsgBox("来了")

                        If OprStatusFlag = OprStatus.等待恢复参数响应 Then
                            'paraoprtemp.ModifyStatusINF("参数恢复成功!!")
                            paraoprtemp.ModifyStatusINF(ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果5))
                        End If


                        ParaOPRObj_Add(paraoprtemp)
                        '暂存Page页切换状态
                        Dim cf As Boolean = 允许Page切换标志
                        Tabpage_Add(ptptemp)
                        允许Page切换标志 = cf

                        'MsgBox("已添加" & ptptemp.Text)

                        getparatabflag = True '只要有一张表，就表示有获取到
                        'MsgBox("1122")
                    Else
                        '结束了
                        'MsgBox("没有了")
                        paraoprtemp.Dispose()
                        Exit For
                    End If
                Next

                If getparatabflag = True Then
                    '有获取到
                    StopOprTimer()
                    RaiseEvent OprationOKEvent(False)
                    'Me.Show()
                    If WindowsDisplayFlag = False Then
                        WindowsDisplayFlag = True
                        Try
                            Me.Opacity = 100  '设置窗体透明度为100
                            Me.ShowInTaskbar = True
                            Me.Focus() '窗口设置为焦点
                        Catch ex As Exception
                        End Try
                    End If

                    'Else
                    '无获取到---此处不能停止定时器!!!!，不然在出现非法关键字名时，将无法提示超时
                    'StopOprTimer()
                    'RaiseEvent OprationOKEvent(False)
                End If

            ElseIf OprStatusFlag = OprStatus.等待设置参数响应 Then
                '等待设置参数的响应
                Dim paraoprtemp As ParaTabPage
                For pn As Integer = 0 To ParaOPRObj.Count - 1 Step 1
                    paraoprtemp = ParaOPRObj(pn)
                    If StrComp(paraoprtemp.GetTableName(), 当前Page名, CompareMethod.Text) = 0 Then
                        '找到 当前页 的操作对象
                        paraoprtemp.JsonSetParaAckStrProcess(AckJsonSTR) '应答串处理(触发写OK 或 写Fail 事件)
                        Exit For
                    End If
                Next

            End If

            AckJsonSTR = "" '清空表示处理完成了
        End If




        If BaseTimerLoopFlag = True Then
            BaseTimerStart()
        End If
    End Sub




    Private Sub SelfReset()
        'MsgBox("关1")
        SendThread_Dispose()
        CmdDecodeObj_Dispose()
        'MsgBox("关2")
        ParaOPRObj_Dispose()
        'MsgBox("关3")
        'ReceBuffer_Dispose()
        'MsgBox("关4")
        SendBuffer_Dispose()
        'MsgBox("关5")
        BaseTimerLoopFlag = False
        BaseTimerStop()
        '
        ParaLangInfoOjb_Dispose()
    End Sub

    
    '********************** ParaLangInfoOjb相关 ***********************
    Private Sub ParaLangInfoOjb_Init()
        ParaLangInfoOjb_Dispose()
        ParaLangInfoOjb = New ParaLanguage
    End Sub

    Private Sub ParaLangInfoOjb_Dispose()
        If ParaLangInfoOjb IsNot Nothing Then
            ParaLangInfoOjb.Dispose()
        End If
        ParaLangInfoOjb = Nothing
    End Sub

End Class