Public Class CompareTestPanelOPR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '【1】、
    '
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '
    Public Event DataOutputEvent(ByVal dp() As Byte, ByVal dl As UInteger)

    '
    Public Structure FormStructInfoType
        Dim WindowText As String '窗体名称
        Dim WindowIcoFFN As String '窗体图标全文件名
        '
        Dim TestMode_SelfHex As String '十六进制模式
        Dim TestMode_SelfStr As String '字符串模式
        Dim TestMode_SingleByte As String '单字节累加模式
        Dim TestMode_FullByte As String '全字节模式
        Dim TestMode_File As String '文件模式
        '
        Dim TimeOutLableName As String '超时标签名称
        Dim LoopNumberLableName As String '循环次数标签名称
        Dim LoopTimeLableName As String '循环时间标签名称
        '
        Dim LoadFileButtonName As String '加载文件按键名称
        Dim LoadFileButtonPicFFN As String '加载文件按键图片全文件名
        '
        Dim CleanZeroButtonName As String '清0按键名称
        Dim CleanZeroButtonPicFFN As String '清0按键图片全文件名
        Dim CleanScreenButtonName As String '清屏按键名称
        Dim CleanScreenButtonPicFFN As String '清屏按键图片全文件名
        '
        Dim ErrorProcess_Stop As String '异常处理_停止
        Dim ErrorProcess_Goon As String '异常处理_继续
        '
        Dim TestButton_StartName As String '测试按键_开始名称
        Dim TestButton_StartPicFFN As String '测试按键_开始图片全文件名
        Dim TestButton_StopName As String '测试按键_停止名称
        Dim TestButton_StopPicFFN As String '测试按键_停止图片全文件名
        '
        Dim OKCounterLableName As String '成功次数标签名称
        Dim NGCounterLableName As String '失败次数标签名称
        Dim TOCounterLableName As String '超时次数标签名称
        Dim SendCounterLableName As String '发送字节数标签名称
        Dim ReceCounterLableName As String '接收字节数标签名称
        '
        Dim TestTextInfoErrorTipStr As String '测试文本错误提示字符串
        Dim TestFileInfoErrorTipStr As String '测试文件错误提示字符串
    End Structure
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private ReadOnly ReceSendBufferMaxSize As UInteger = (1024 * 1024) '收发缓存最大字节数
    '
    Private ReceBuffer As BufferOPR = Nothing
    'Private SendBuffer As BufferOPR = Nothing
    '
    Private ReceProcessThread As System.Threading.Thread = Nothing
    Private ReceProcessThreadLoopFlag As Boolean = False
    Private SendProcessThread As System.Threading.Thread = Nothing
    Private SendProcessThreadLoopFlag As Boolean = False
    '
    Private OprForm As CompareTestPanelForm = Nothing
    Private PanelStructInfo As FormStructInfoType = Nothing
    Private ReceMutex As System.Threading.AutoResetEvent = Nothing  '互斥变量申明
    '
    Private ReceByteCounter As UInteger
    Private SendByteCounter As UInteger    '
    Private OKCounter As Integer
    Private NGCounter As Integer
    Private TOCounter As Integer


    '
    Private RunFlag As Boolean = False
    Private Enum SendStatusEnum
        Free
        StarSend
        SignelByteAdd
        SignelByteAddTimer
        WaitCompareAck
        WaitCompareAckTimer
        ReStarSend
        LoopTimer
    End Enum
    Private SendStatusMachine As SendStatusEnum = SendStatusEnum.Free
    Private Condition_FileFullName As String '全文件名
    Private Condition_Mode As CompareTestPanelForm.TestModeEnum '比较模式
    Private Condition_ErrProcess As CompareTestPanelForm.ErrorProcessEnum '错误异常处理
    Private Condition_TimeOut As Integer '比较超时
    Private Condition_LoopNum As Integer '循环次数
    Private Condition_LoopTime As Integer '循环时间间隔
    Private Condition_MaxSize As Integer '单次最大字节数
    Private Condition_TestData() As Byte '单次测试数据
    '
    Private SendCounter_LoopNum As Integer
    Private SendCounter_DataNum As Integer
    '
    Private ReceCounter_DataNum As Integer
    '
    Private DataQueue As New ThreadSafeQueue(Of Byte)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New()
        ReceMutex = New System.Threading.AutoResetEvent(True)
        '
        PanelStructInfo.WindowText = "通用比较测试面板"
        PanelStructInfo.WindowIcoFFN = ""
        '
        Dim names() As String = [Enum].GetNames(GetType(CompareTestPanelForm.TestModeEnum))
        '注意，以下顺序要和CompareTestPanelForm中的TestModeEnum一样
        PanelStructInfo.TestMode_SelfHex = names(CompareTestPanelForm.TestModeEnum.自定义十六进制模式) '测试模式1
        PanelStructInfo.TestMode_SelfStr = names(CompareTestPanelForm.TestModeEnum.自定义字符串模式)
        PanelStructInfo.TestMode_SingleByte = names(CompareTestPanelForm.TestModeEnum.单字节累加模式)
        PanelStructInfo.TestMode_FullByte = names(CompareTestPanelForm.TestModeEnum.全字节模式)
        PanelStructInfo.TestMode_File = names(CompareTestPanelForm.TestModeEnum.文件模式)
        '
        PanelStructInfo.TimeOutLableName = "超时时间(ms)：" '超时标签名称
        PanelStructInfo.LoopNumberLableName = "循环次数：" '循环次数标签名称
        PanelStructInfo.LoopTimeLableName = "循环间隔(ms)：" '循环时间标签名称
        '
        PanelStructInfo.LoadFileButtonName = "加载文件" '加载文件按键名称
        PanelStructInfo.LoadFileButtonPicFFN = "" '加载文件按键图片全文件名
        '
        PanelStructInfo.CleanZeroButtonName = "清零"
        PanelStructInfo.CleanZeroButtonPicFFN = ""
        PanelStructInfo.CleanScreenButtonName = "清屏"
        PanelStructInfo.CleanScreenButtonPicFFN = ""
        '
        Dim errstr() As String = [Enum].GetNames(GetType(CompareTestPanelForm.ErrorProcessEnum))
        PanelStructInfo.ErrorProcess_Stop = errstr(CompareTestPanelForm.ErrorProcessEnum.停止)
        PanelStructInfo.ErrorProcess_Goon = errstr(CompareTestPanelForm.ErrorProcessEnum.继续)
        '
        PanelStructInfo.TestButton_StartName = "开始测试" '测试按键_开始名称
        PanelStructInfo.TestButton_StartPicFFN = "" '测试按键_开始图片全文件名
        PanelStructInfo.TestButton_StopName = "停止测试" '测试按键_停止名称
        PanelStructInfo.TestButton_StopPicFFN = "" '测试按键_停止图片全文件名
        '
        PanelStructInfo.OKCounterLableName = "成功次数：" '成功次数标签名称
        PanelStructInfo.NGCounterLableName = "失败次数：" '失败次数标签名称
        PanelStructInfo.TOCounterLableName = "超时次数：" '超时次数标签名称
        PanelStructInfo.SendCounterLableName = "发送字节数："
        PanelStructInfo.ReceCounterLableName = "接收字节数："
        '
        PanelStructInfo.TestTextInfoErrorTipStr = "文本内容非法，请重新输入测试文本！！！"
        PanelStructInfo.TestFileInfoErrorTipStr = "测试文件非法，请重新加载测试文件！！！"
    End Sub

    Public Sub New(ByVal si As FormStructInfoType)
        ReceMutex = New System.Threading.AutoResetEvent(True)
        '
        PanelStructInfo = si
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 面板接收数据通道
    ''' </summary>
    ''' <param name="dp">面板数据首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="dl">数据字节数</param>
    ''' <returns>实际接收字节数</returns>
    ''' <remarks></remarks>
    Public Function DataInput(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As UInteger
        ReceMutex.WaitOne()

        Dim result As UInteger = dl

        If dl > 0 And OprForm IsNot Nothing And ReceBuffer IsNot Nothing And RunFlag = True Then
            '有数据，且窗口已开启，且接收缓存存在
            result = ReceBuffer.BufferWrite(dp, offset, dl)
        End If

        ReceMutex.Set()

        Return result
    End Function

    ''' <summary>
    ''' 显示窗口
    ''' </summary>
    ''' <returns>True:显示成功 False:显示失败</returns>
    ''' <remarks></remarks>
    Public Function ShowWindows() As Boolean
        RunFlag = False
        '
        ReceByteCounter = 0
        SendByteCounter = 0
        OKCounter = 0
        NGCounter = 0
        TOCounter = 0
        '
        ReceBuffer_Init()
        'SendBuffer_Init()
        ReceProcessThread_InitAndStart()
        SendProcessThread_InitAndStart()
        OprForm_Init()

        '
        OprForm.Show()
        Return True
    End Function

    ''' <summary>
    ''' 关闭窗口
    ''' </summary>
    ''' <returns>True:关闭成功 False:关闭失败</returns>
    ''' <remarks></remarks>
    Public Function CloseWindows() As Boolean
        SelfReset()
        Return True
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '*********** ReceBuffer相关 ****************************
    Private Sub ReceBuffer_Init()
        ReceBuffer_Dispose()
        ReceBuffer = New BufferOPR(ReceSendBufferMaxSize)
        ReceBuffer.BufferReset()
    End Sub

    Private Sub ReceBuffer_Dispose()
        If ReceBuffer IsNot Nothing Then
            ReceBuffer.Dispose()
        End If
        ReceBuffer = Nothing
    End Sub

    ''*********** SendBuffer相关 ****************************
    'Private Sub SendBuffer_Init()
    '    SendBuffer_Dispose()
    '    SendBuffer = New BufferOPR(ReceSendBufferMaxSize)
    '    SendBuffer.BufferReset()
    'End Sub

    'Private Sub SendBuffer_Dispose()
    '    If SendBuffer IsNot Nothing Then
    '        SendBuffer.Dispose()
    '    End If
    '    SendBuffer = Nothing
    'End Sub

    '********** OprForm相关 ********************************
    Private Sub OprForm_Init()
        OprForm_Dispose()
        OprForm = New CompareTestPanelForm
        '事件绑定
        AddHandler OprForm.FormClosing, AddressOf ParaFormClosing
        AddHandler OprForm.Load, AddressOf ParaLoad
        '
        AddHandler OprForm.TestBtnClickEvent, AddressOf TestBtnClickEvent
        AddHandler OprForm.LoadFileFFNOKEvent, AddressOf LoadFileFFNOKEvent
        AddHandler OprForm.CleanZeroBtnClickEvent, AddressOf CleanZeroBtnClickEvent
        AddHandler OprForm.CleanOKCounterEvent, AddressOf CleanOKCounterEvent
        AddHandler OprForm.CleanNGCounterEvent, AddressOf CleanNGCounterEvent
        AddHandler OprForm.CleanTOCounterEvent, AddressOf CleanTOCounterEvent
        AddHandler OprForm.CleanSendCounterEvent, AddressOf CleanSendCounterEvent
        AddHandler OprForm.CleanReceCounterEvent, AddressOf CleanReceCounterEvent
    End Sub

    Private Sub OprForm_Dispose()
        If OprForm IsNot Nothing Then
            RemoveHandler OprForm.FormClosing, AddressOf ParaFormClosing
            RemoveHandler OprForm.Load, AddressOf ParaLoad
            '
            RemoveHandler OprForm.TestBtnClickEvent, AddressOf TestBtnClickEvent
            RemoveHandler OprForm.LoadFileFFNOKEvent, AddressOf LoadFileFFNOKEvent
            RemoveHandler OprForm.CleanZeroBtnClickEvent, AddressOf CleanZeroBtnClickEvent
            RemoveHandler OprForm.CleanOKCounterEvent, AddressOf CleanOKCounterEvent
            RemoveHandler OprForm.CleanNGCounterEvent, AddressOf CleanNGCounterEvent
            RemoveHandler OprForm.CleanTOCounterEvent, AddressOf CleanTOCounterEvent
            RemoveHandler OprForm.CleanSendCounterEvent, AddressOf CleanSendCounterEvent
            RemoveHandler OprForm.CleanReceCounterEvent, AddressOf CleanReceCounterEvent
            OprForm.Close()
            OprForm.Dispose()
        End If
        OprForm = Nothing
    End Sub

    Private Sub ParaFormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs)
        OprForm = Nothing
    End Sub

    Private Sub ParaLoad(ByVal sender As Object, ByVal e As EventArgs)
        OprForm.SetWindowsStruct(PanelStructInfo)
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub TestBtnClickEvent(ByVal btnname As String, ByVal testmode As String, ByVal timeout As String, ByVal loopnum As String, ByVal looptime As String, ByVal errprocess As String)
        If StrComp(btnname, PanelStructInfo.TestButton_StartName, CompareMethod.Text) = 0 Then
            '开始测试
            Dim strtemp As String = StartTest(testmode, timeout, loopnum, looptime, errprocess)

            If StrComp(strtemp, "OK", CompareMethod.Text) = 0 Then
                OprForm.SetTestBtnStruct(PanelStructInfo.TestButton_StopName, PanelStructInfo.TestButton_StopPicFFN)
                OprForm.SetInputStatus(False)
            Else
                '显示提示信息
                OprForm.DisplayTipInfo(strtemp)
            End If
        Else
            '停止测试
            OprForm.SetTestBtnStruct(PanelStructInfo.TestButton_StartName, PanelStructInfo.TestButton_StartPicFFN)
            StopTest()
        End If
    End Sub

    Private Sub LoadFileFFNOKEvent(ByVal ffn As String)
        Condition_FileFullName = ffn
    End Sub

    Private Sub CleanZeroBtnClickEvent()
        OKCounter = 0
        NGCounter = 0
        TOCounter = 0
        SendByteCounter = 0
        ReceByteCounter = 0
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub CleanOKCounterEvent()
        OKCounter = 0
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub CleanNGCounterEvent()
        NGCounter = 0
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub CleanTOCounterEvent()
        TOCounter = 0
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub CleanSendCounterEvent()
        SendByteCounter = 0
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub CleanReceCounterEvent()
        ReceByteCounter = 0
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
    End Sub

    '********** ReceProcessThread相关 *********************
    Private Sub ReceProcessThread_InitAndStart()
        ReceProcessThread_Dispose()
        ReceProcessThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ReceProcessThread_Method)) '实例化线程对象
        ReceProcessThread.IsBackground = True '线程后台运行
        ReceProcessThread.Start() '启动线程
    End Sub

    Private Sub ReceProcessThread_Dispose()
        ReceProcessThreadLoopFlag = False
        If ReceProcessThread IsNot Nothing Then
            If ReceProcessThread.IsAlive = True Then
                ReceProcessThread.Abort()
            End If
        End If
        ReceProcessThread = Nothing
    End Sub

    Private Sub ReceProcessThread_Method()
        Dim rd(ReceSendBufferMaxSize) As Byte
        Dim rl As UInteger
        Dim retest As Boolean
        Dim ngflag As Boolean

        ReceProcessThreadLoopFlag = True
        While ReceProcessThreadLoopFlag = True
            rl = ReceBuffer.BufferRead(False, rd, rd.Length) '预读数据
            If rl = 0 Then
                '接收空闲
                System.Threading.Thread.Sleep(100)
            Else
                If RunFlag = True And (SendStatusMachine = SendStatusEnum.WaitCompareAck Or SendStatusMachine = SendStatusEnum.WaitCompareAckTimer) Then
                    ReceByteCounter += rl
                    ReceCounter_DataNum += rl

                    retest = False
                    ngflag = False

                    For cn As Integer = 0 To rl - 1 Step 1
                        If rd(cn) <> DataQueue.Dequeue() Then
                            NGCounter += 1
                            ngflag = True
                            retest = True
                            '
                            If Condition_ErrProcess = CompareTestPanelForm.ErrorProcessEnum.停止 Then
                                retest = False '出错时不重来
                                OprForm.SetTestBtnStruct(PanelStructInfo.TestButton_StartName, PanelStructInfo.TestButton_StartPicFFN)
                                StopTest()
                            End If
                            '
                            Exit For
                        End If
                    Next

                    If ReceCounter_DataNum >= Condition_MaxSize And ngflag = False Then
                        OKCounter += 1
                        retest = True
                    End If

                    If retest = True Then
                        If Condition_Mode = CompareTestPanelForm.TestModeEnum.单字节累加模式 And ngflag = False Then
                            SendStatusMachine = SendStatusEnum.SignelByteAdd
                        Else
                            SendStatusMachine = SendStatusEnum.ReStarSend
                        End If
                    End If

                    OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)

                End If
                ReceBuffer.BufferReadPM(rl)
            End If
        End While

    End Sub

    '********** SendProcessThread相关 *********************
    Private Sub SendProcessThread_InitAndStart()
        SendProcessThread_Dispose()
        SendProcessThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf SendProcessThread_Method)) '实例化线程对象
        SendProcessThread.IsBackground = True '线程后台运行
        SendProcessThread.Start() '启动线程
    End Sub

    Private Sub SendProcessThread_Dispose()
        SendProcessThreadLoopFlag = False
        If SendProcessThread IsNot Nothing Then
            If SendProcessThread.IsAlive = True Then
                SendProcessThread.Abort()
            End If
        End If
        SendProcessThread = Nothing
    End Sub

    Private Sub SendProcessThread_Method()
        Dim fileobj As New FileOPR
        Dim sendfree As Boolean = False
        SendProcessThreadLoopFlag = True
        '
        Dim _10msNum As Integer



        While SendProcessThreadLoopFlag = True
            sendfree = True
            If RunFlag = True Then
                '******************** 处理发送部分操作 ******************************
                sendfree = False
                Select Case SendStatusMachine
                    '------------------------------------------------------------------------------------------
                    Case SendStatusEnum.StarSend
                        SendCounter_DataNum = 0
                        ReceCounter_DataNum = 0
                        DataQueue.Clear()

                        Select Case Condition_Mode
                            Case CompareTestPanelForm.TestModeEnum.自定义十六进制模式
                                Dim strobj As New StrCode
                                Condition_TestData = strobj.GetByteArrayFromHexString(OprForm.GetTestStr())
                                Condition_MaxSize = Condition_TestData.Length

                            Case CompareTestPanelForm.TestModeEnum.自定义字符串模式
                                Condition_TestData = System.Text.Encoding.GetEncoding(936).GetBytes(OprForm.GetTestStr())
                                Condition_MaxSize = Condition_TestData.Length

                            Case CompareTestPanelForm.TestModeEnum.文件模式
                                Condition_MaxSize = fileobj.GetFileSize(Condition_FileFullName)
                                ReDim Condition_TestData(Condition_MaxSize - 1)
                                Condition_MaxSize = fileobj.GetFileData(Condition_FileFullName, 0, Condition_TestData, Condition_MaxSize)

                            Case CompareTestPanelForm.TestModeEnum.全字节模式
                                Condition_MaxSize = 256
                                ReDim Condition_TestData(Condition_MaxSize - 1)
                                For n As Integer = 0 To Condition_MaxSize - 1 Step 1
                                    Condition_TestData(n) = n
                                Next

                            Case CompareTestPanelForm.TestModeEnum.单字节累加模式
                                Condition_MaxSize = 1
                                ReDim Condition_TestData(Condition_MaxSize - 1)
                                For n As Integer = 0 To Condition_MaxSize - 1 Step 1
                                    Condition_TestData(n) = n
                                Next

                        End Select

                        For n As Integer = 0 To Condition_MaxSize - 1 Step 1
                            DataQueue.Enqueue(Condition_TestData(n))
                        Next
                        SendStatusMachine = SendStatusEnum.WaitCompareAck
                        SendData(Condition_TestData, Condition_MaxSize)
                        '





                        '------------------------------------------------------------------------------------------
                    Case SendStatusEnum.SignelByteAdd '单字节累加模式专用
                        SendCounter_DataNum = 0
                        ReceCounter_DataNum = 0
                        DataQueue.Clear()
                        If Condition_TestData(0) = 255 Then
                            SendStatusMachine = SendStatusEnum.ReStarSend
                        Else
                            Condition_TestData(0) += 1


                            If Condition_LoopTime < 10 Then
                                '小于10ms的，直接延时后再操作
                                System.Threading.Thread.Sleep(Condition_LoopTime) '延时指定毫秒数--->此处看看是否要拆分成小时间片，如果有提前结束循环，也可以随时响应退出??
                                SendStatusMachine = SendStatusEnum.WaitCompareAck
                                DataQueue.Enqueue(Condition_TestData(0))
                                SendData(Condition_TestData, Condition_MaxSize)
                            Else
                                '大于10ms的，拆小片计数延时，这样当手动停止时，在长时间状态下，可以马上响应
                                _10msNum = Condition_LoopTime / 10 '分成几个10ms
                                SendStatusMachine = SendStatusEnum.SignelByteAddTimer
                            End If
                        End If
                        '------------------------------------------------------------------------------------------
                    Case SendStatusEnum.SignelByteAddTimer '单字节累加模式专用
                        System.Threading.Thread.Sleep(10)
                        _10msNum -= 1
                        If _10msNum <= 0 Then
                            SendStatusMachine = SendStatusEnum.WaitCompareAck
                            DataQueue.Enqueue(Condition_TestData(0))
                            SendData(Condition_TestData, Condition_MaxSize)
                        End If
                        '------------------------------------------------------------------------------------------








                    Case SendStatusEnum.WaitCompareAck
                        '判断应答超时等
                        If Condition_TimeOut < 10 Then
                            System.Threading.Thread.Sleep(Condition_TimeOut)
                            If SendStatusMachine = SendStatusEnum.WaitCompareAck Then
                                '应答超时了
                                TOCounter += 1
                                OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
                                SendStatusMachine = SendStatusEnum.ReStarSend
                                '
                                If Condition_ErrProcess = CompareTestPanelForm.ErrorProcessEnum.停止 Then
                                    OprForm.SetTestBtnStruct(PanelStructInfo.TestButton_StartName, PanelStructInfo.TestButton_StartPicFFN)
                                    StopTest()
                                End If
                            End If
                        Else
                            _10msNum = Condition_TimeOut / 10 '分成几个10ms
                            SendStatusMachine = SendStatusEnum.WaitCompareAckTimer
                        End If

                    Case SendStatusEnum.WaitCompareAckTimer
                        '拆小片计数延时，这样当手动停止时，在长时间状态下，可以马上响应
                        System.Threading.Thread.Sleep(10)
                        _10msNum -= 1
                        If _10msNum <= 0 Then
                            '应答超时了
                            TOCounter += 1
                            OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
                            SendStatusMachine = SendStatusEnum.ReStarSend
                            '
                            If Condition_ErrProcess = CompareTestPanelForm.ErrorProcessEnum.停止 Then
                                OprForm.SetTestBtnStruct(PanelStructInfo.TestButton_StartName, PanelStructInfo.TestButton_StartPicFFN)
                                StopTest()
                            End If
                        End If





                        '------------------------------------------------------------------------------------------
                    Case SendStatusEnum.ReStarSend
                        SendCounter_LoopNum += 1
                        If SendCounter_LoopNum < Condition_LoopNum Then
                            '循环次数未够
                            If Condition_LoopTime < 10 Then
                                '小于10ms的，直接延时后再跳转
                                SendStatusMachine = SendStatusEnum.StarSend
                                System.Threading.Thread.Sleep(Condition_LoopTime)
                            Else
                                '大于10ms的，拆小片计数延时，这样当手动停止时，在长时间状态下，可以马上响应
                                _10msNum = Condition_LoopTime / 10 '分成几个10ms
                                SendStatusMachine = SendStatusEnum.LoopTimer
                            End If
                        Else
                            '循环次数够了
                            SendStatusMachine = SendStatusEnum.Free
                            OprForm.SetInputStatus(True)
                            OprForm.SetTestBtnStruct(PanelStructInfo.TestButton_StartName, PanelStructInfo.TestButton_StartPicFFN)
                        End If
                        '------------------------------------------------------------------------------------------
                    Case SendStatusEnum.LoopTimer '拆小片计数延时，这样当手动停止时，在长时间状态下，可以马上响应
                        System.Threading.Thread.Sleep(10)
                        _10msNum -= 1
                        If _10msNum <= 0 Then
                            SendStatusMachine = SendStatusEnum.StarSend
                        End If






                        '------------------------------------------------------------------------------------------
                    Case SendStatusEnum.Free
                        sendfree = True
                        '------------------------------------------------------------------------------------------
                    Case Else
                        sendfree = True
                End Select
            End If
            '-----------------------------------------------------------
            If sendfree = True Then
                System.Threading.Thread.Sleep(100)
            End If
        End While

        fileobj.Dispose()
    End Sub

    '***********************************************************************
    Private Sub StopTest()
        RunFlag = False
        OprForm.SetInputStatus(True)
    End Sub

    Private Function StartTest(ByVal testmode As String, ByVal timeout As String, ByVal loopnum As String, ByVal looptime As String, ByVal errprocess As String) As String
        Dim resultStr As String = ""
        Dim alltestmode() As String = OprForm.GetAllTestMode()
        Dim allerrprocess() As String = OprForm.GetAllErrProcess()

        RunFlag = False

        Condition_Mode = CompareTestPanelForm.TestModeEnum.自定义十六进制模式
        For n As Integer = 0 To alltestmode.Length - 1 Step 1
            If StrComp(testmode, alltestmode(n), CompareMethod.Text) = 0 Then
                Condition_Mode = n
                Exit For
            End If
        Next

        Condition_ErrProcess = CompareTestPanelForm.ErrorProcessEnum.停止
        For n As Integer = 0 To allerrprocess.Length - 1 Step 1
            If StrComp(errprocess, allerrprocess(n), CompareMethod.Text) = 0 Then
                Condition_ErrProcess = n
                Exit For
            End If
        Next

        'MsgBox("1")

        '判断测试条件是否成立
        If Condition_Mode = CompareTestPanelForm.TestModeEnum.自定义十六进制模式 Then
            'MsgBox("2")
            Dim strtemp As String = Trim(OprForm.GetTestStr())
            If StrComp(strtemp, "", CompareMethod.Text) = 0 Or strtemp.Length < 2 Then
                '异常
                Return PanelStructInfo.TestTextInfoErrorTipStr
            End If
            '判断看看是否存在1个字节
            Dim strobj As New StrCode
            Dim dbyte() As Byte = strobj.GetByteArrayFromHexString(OprForm.GetTestStr())
            If dbyte Is Nothing Then
                '异常
                Return PanelStructInfo.TestTextInfoErrorTipStr
            End If

            'MsgBox(strtemp)

        ElseIf Condition_Mode = CompareTestPanelForm.TestModeEnum.自定义字符串模式 Then
            Dim strtemp As String = OprForm.GetTestStr()
            If StrComp(strtemp, "", CompareMethod.Text) = 0 Then
                '异常
                Return PanelStructInfo.TestTextInfoErrorTipStr
            End If

        ElseIf Condition_Mode = CompareTestPanelForm.TestModeEnum.文件模式 Then
            If StrComp(Condition_FileFullName, "", CompareMethod.Text) = 0 Then
                '异常
                Return PanelStructInfo.TestFileInfoErrorTipStr
            End If

        End If

        'MsgBox("OK")
        '
        Condition_TimeOut = CInt(timeout)
        Condition_LoopNum = CInt(loopnum)
        Condition_LoopTime = CInt(looptime)
        SendCounter_LoopNum = 0 '计数清零
        SendStatusMachine = SendStatusEnum.StarSend
        RunFlag = True
        Return "OK"
    End Function

    Private Function SendData(ByVal dp() As Byte, ByVal dl As UInteger) As UInteger
        SendByteCounter += dl
        SendCounter_DataNum += dl
        OprForm.SetCounterValue(OKCounter, NGCounter, TOCounter, SendByteCounter, ReceByteCounter)
        RaiseEvent DataOutputEvent(dp, dl)
        Return dl
    End Function



    Private Sub SelfReset()
        RunFlag = False
        OprForm_Dispose()
        SendProcessThread_Dispose()
        'SendBuffer_Dispose()
        ReceProcessThread_Dispose()
        ReceBuffer_Dispose()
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
