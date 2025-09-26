Public Class DataStreamPanelOPR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '【1】、新版的数据流显示面板
    '【2】、提示4种满足不同需求的实例化接口
    '
    Private PanelVersion As String = " V1.2.250723"
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '
    'Public Event DataOutputEvent(ByVal dp() As Byte, ByVal dl As UInteger)


    Public Event FunctionStatusChangeEvent(ByVal fsi As FunStatusInfoType)

    '--------- 数据流输入时需要的 --------------------------------
    Public Enum DataTypeEnum
        Send
        Receive
        Control
        Other
    End Enum

    '--------- 实例化需要配置各功能初始状态时需要的 --------------------------------
    Public Enum StrCodeEnum
        GB2312
        UTF8
    End Enum

    Public Structure FunStatusInfoType
        Dim AutoCleanScreenStatus As Boolean '自动清屏状态 True:自动清屏 False:不自动清屏
        Dim DateStatus As Boolean '日期状态 True:显示日期 False:隐藏日期
        Dim FrameStatus As Boolean '帧状态 True:显示帧换行 False:隐藏帧换行
        Dim OxStatus As Boolean '0x状态 True:显示0x False:隐藏0x
        Dim FenGeStatus As Boolean '插分隔状态 True:空格分隔 False:以逗号分隔
        Dim HexStrStatus As Boolean '字符串/HEX切换状态 True:显示字符串 False:显示Hex
        Dim StrCodeStatus As StrCodeEnum '字符串编码
    End Structure

    '--------- 实例化需要配置结构信息时需要的 --------------------------------
    Public Structure KeyInfoType
        Dim GerneOpenName As String '常规 或 开启的名称
        Dim CloseName As String '关闭的名称
        Dim GerneOpenPicFFN As String '常规 或 开启的图片全文件名
        Dim ClosePicFFN As String '关闭的图片全文件名
    End Structure

    Public Structure FormStructInfoType
        Dim WindowText As String '窗体名称
        Dim WindowIcoFFN As String '窗体图标全文件名
        Dim SendLableName As String '接收标签名称
        Dim ReceLableName As String '发送标签名称
        Dim CleanScreenBtn As KeyInfoType '清屏按键
        Dim CleanCountBtn As KeyInfoType '清零按键
        Dim AutoClrScrBtn As KeyInfoType '自动清屏按键
        Dim DateBtn As KeyInfoType '日期按键
        Dim FrameBtn As KeyInfoType '帧按键
        Dim OxBtn As KeyInfoType '十六进制添加0x按键
        Dim FenGeBtn As KeyInfoType '十六进制分隔按键
        Dim PauseBtn As KeyInfoType '暂停按键
        Dim HexStrBtn As KeyInfoType 'Hex/STR切换按键
        Dim AllowTopBtn As KeyInfoType '置顶按键
    End Structure

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    'Private ReadOnly ReceSendBufferMaxSize As UInteger = (1024 * 1024) '收发缓存最大字节数

    Private Structure KeyStructType
        Dim KeyValue As Boolean
        Dim KeyStruct As KeyInfoType
    End Structure
    '注意，以下的排列顺序一定要和DataStreamPanelForm中的KeyObjEnum一样!!!!!
    Private PanelKeyStructInfo() As KeyStructType =
    {New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "清屏", .CloseName = "清屏", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "计数清零", .CloseName = "计数清零", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "关闭自动清屏", .CloseName = "开启自动清屏", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "屏蔽日期", .CloseName = "显示日期", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "关闭帧换行", .CloseName = "开启帧换行", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "禁用0x", .CloseName = "使用0x", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "禁用空格", .CloseName = "使用空格", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "暂停显示", .CloseName = "继续显示", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "禁止保持在前", .CloseName = "使能保持在前", .GerneOpenPicFFN = "", .ClosePicFFN = ""}},
     New KeyStructType With {.KeyValue = False, .KeyStruct = New KeyInfoType With {.GerneOpenName = "显示Hex", .CloseName = "显示字符", .GerneOpenPicFFN = "", .ClosePicFFN = ""}}
     }
    Private StrCode As StrCodeEnum = StrCodeEnum.GB2312 '默认字符编码方式
    Private PanelWindowText As String = "通用数据流面板"
    Private PanelWindowIcoFFN As String = ""
    Private ReceLabelText As String = "接收字节数："
    Private SendLabelText As String = "发送字节数："
    '
    Private ReceByteCounter As UInteger
    Private SendByteCounter As UInteger
    '
    Private Structure DataInfo
        Dim timestr As String
        Dim srfv As DataTypeEnum
        Dim data() As Byte
    End Structure
    Private DataQueue As ThreadSafeQueue(Of DataInfo) = Nothing
    Private ReceMutex As System.Threading.AutoResetEvent = Nothing  '互斥变量申明
    
    '
    Private ReceProcessThread As System.Threading.Thread = Nothing
    Private ReceProcessThreadLoopFlag As Boolean = False
    '
    Private OprForm As DataStreamPanelForm = Nothing
    '
    'Private DisPauseFlag As Boolean = False 'True:暂停显示 False:继续显示
    
    '
    Private DisPauseFenGeFalg As Boolean = False
    Private DisPauseCount As UInteger = 0
    Private DisPauseFenGeStr1 As String = vbCrLf & vbCrLf & "<**************************** [" '从暂停状态到继续显示时，需要显示标识信息
    Private DisPauseFenGeStr2 As String = "] *******************************>" & vbCrLf & vbCrLf '从暂停状态到继续显示时，需要显示标识信息
    '
    Private SendColor As System.Drawing.Color = System.Drawing.Color.Red
    Private ReceColor As System.Drawing.Color = System.Drawing.Color.LightGreen
    Private ControlColor As System.Drawing.Color = System.Drawing.Color.White
    Private FenGeColor As System.Drawing.Color = System.Drawing.Color.Yellow
    Private OtherColor As System.Drawing.Color = System.Drawing.Color.LightBlue
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 默认中文界面，且无需初始化功能键状态的实例化接口
    ''' 适用于最普通用户使用。
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        ReceMutex = New System.Threading.AutoResetEvent(True)
    End Sub

    ''' <summary>
    ''' 可以修改界面信息，如改为英文等及图标，且无需初始化功能键状态的实例化接口
    ''' 适用于修改为英文或其他有个性的界面信息
    ''' </summary>
    ''' <param name="si">界面信息对象</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal si As FormStructInfoType)
        ReceMutex = New System.Threading.AutoResetEvent(True)
        '更新到PanelKeyStructInfo
        FromSIToPKSI(si)
    End Sub

    ''' <summary>
    ''' 使用默认中文界面，但需要对功能键状态进行初始化的实例化接口
    ''' 适用于需要将功能状态进行保存及初始化，以保证每次开启窗口，功能状态不会发生变化的需求
    ''' 注意，需要响应FunctionStatusChangeEvent事件，通过该事件，用于保存状态变化的信息
    ''' </summary>
    ''' <param name="fsi">功能键状态对象</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal fsi As FunStatusInfoType)
        ReceMutex = New System.Threading.AutoResetEvent(True)
        '更新到PanelKeyStructInfo
        FromFSIToPKSI(fsi)
    End Sub

    ''' <summary>
    ''' 即要修改界面信息，又要对功能键状态进行初始化的实例化接口
    ''' 适用于即要修改界面信息，又要求每次开启窗口，功能键状态不发生变化的用户的需求。
    ''' </summary>
    ''' <param name="si">界面信息对象</param>
    ''' <param name="fsi">功能键状态对象</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal si As FormStructInfoType, ByVal fsi As FunStatusInfoType)
        ReceMutex = New System.Threading.AutoResetEvent(True)
        '更新到PanelKeyStructInfo
        FromSIToPKSI(si)
        FromFSIToPKSI(fsi)
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 面板接收数据通道
    ''' 如果存在中文，需要自行保证输入的起始数据为正常中文的起始数据
    ''' 否则会出现乱码
    ''' </summary>
    ''' <param name="dp">面板数据首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="dl">数据字节数</param>
    ''' <param name="dt">数据类型</param>
    ''' <returns>实际接收字节数</returns>
    ''' <remarks></remarks>
    Public Function DataInput(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger, ByVal dt As DataTypeEnum) As UInteger
        'MsgBox("进入1")
        ReceMutex.WaitOne()

        If dl > 0 And OprForm IsNot Nothing And DataQueue IsNot Nothing Then
            '有数据, 且窗口已开启, 且接收缓存存在

            Dim sdt As DataInfo
            Dim currentTime As DateTime = DateTime.Now
            sdt.srfv = dt
            sdt.timestr = currentTime.ToString("yyyy-MM-dd HH:mm:ss") '时间
            ReDim sdt.data(dl - 1)
            For n As Integer = 0 To dl - 1 Step 1
                sdt.data(n) = dp(offset + n)
            Next
            DataQueue.Enqueue(sdt) '入队列
            'MsgBox("ggg")
        End If

        ReceMutex.Set()
        'MsgBox("退出1")
        Return dl
    End Function

    ''' <summary>
    ''' 显示窗口
    ''' </summary>
    ''' <returns>True:显示成功 False:显示失败</returns>
    ''' <remarks></remarks>
    Public Function ShowWindows() As Boolean
        '
        ReceByteCounter = 0
        SendByteCounter = 0
        '
        DataQueue_Init()
        ReceProcessThread_InitAndStart()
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
    '*********** DataQueue相关 ****************************
    Private Sub DataQueue_Init()
        DataQueue_Dispose()
        DataQueue = New ThreadSafeQueue(Of DataInfo)
        DataQueue.Clear()
    End Sub

    Private Sub DataQueue_Dispose()
        If DataQueue IsNot Nothing Then
            DataQueue.Dispose()
        End If
        DataQueue = Nothing
    End Sub

    '********** OprForm相关 ********************************
    Private Sub OprForm_Init()
        OprForm_Dispose()
        OprForm = New DataStreamPanelForm
        '事件绑定
        AddHandler OprForm.FormClosing, AddressOf ParaFormClosing
        AddHandler OprForm.Load, AddressOf ParaLoad
        '
        AddHandler OprForm.ToolStripBtnClickEvent, AddressOf ToolStripBtnClickEvent
        AddHandler OprForm.RichTextBoxVScrollEvent, AddressOf RichTextBoxVScrollEvent
        AddHandler OprForm.ReceCounterCleanEvent, AddressOf ReceCounterCleanEvent
        AddHandler OprForm.SendCounterCleanEvent, AddressOf SendCounterCleanEvent
        AddHandler OprForm.StrCodeChangeEvent, AddressOf StrCodeChangeEvent
    End Sub

    Private Sub OprForm_Dispose()
        If OprForm IsNot Nothing Then
            RemoveHandler OprForm.FormClosing, AddressOf ParaFormClosing
            RemoveHandler OprForm.Load, AddressOf ParaLoad
            '
            RemoveHandler OprForm.ToolStripBtnClickEvent, AddressOf ToolStripBtnClickEvent
            RemoveHandler OprForm.RichTextBoxVScrollEvent, AddressOf RichTextBoxVScrollEvent
            RemoveHandler OprForm.ReceCounterCleanEvent, AddressOf ReceCounterCleanEvent
            RemoveHandler OprForm.SendCounterCleanEvent, AddressOf SendCounterCleanEvent
            RemoveHandler OprForm.StrCodeChangeEvent, AddressOf StrCodeChangeEvent
            OprForm.Close()
            OprForm.Dispose()
        End If
        OprForm = Nothing
    End Sub

    Private Sub ParaFormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs)
        OprForm = Nothing
    End Sub

    Private Sub ParaLoad(ByVal sender As Object, ByVal e As EventArgs)
        For ko As Integer = 0 To PanelKeyStructInfo.Length - 1 Step 1
            If PanelKeyStructInfo(ko).KeyValue = True Then
                OprForm.SetKeyInfo(ko, PanelKeyStructInfo(ko).KeyStruct.GerneOpenName, PanelKeyStructInfo(ko).KeyStruct.GerneOpenPicFFN)
            Else
                OprForm.SetKeyInfo(ko, PanelKeyStructInfo(ko).KeyStruct.CloseName, PanelKeyStructInfo(ko).KeyStruct.ClosePicFFN)
            End If
        Next
        OprForm.SetWindowsStruct(PanelWindowText & PanelVersion, PanelWindowIcoFFN, ReceLabelText, SendLabelText, ReceColor, SendColor, StrCode)
        OprForm.SetCounter(SendByteCounter, ReceByteCounter)
        OprForm.SetStrObjStatus(PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.HexButton).KeyValue)
    End Sub

    Private Sub ToolStripBtnClickEvent(ByVal ko As DataStreamPanelForm.KeyObjEnum)
        PanelKeyStructInfo(ko).KeyValue = Not PanelKeyStructInfo(ko).KeyValue
        If PanelKeyStructInfo(ko).KeyValue = True Then
            OprForm.SetKeyInfo(ko, PanelKeyStructInfo(ko).KeyStruct.GerneOpenName, PanelKeyStructInfo(ko).KeyStruct.GerneOpenPicFFN)
        Else
            OprForm.SetKeyInfo(ko, PanelKeyStructInfo(ko).KeyStruct.CloseName, PanelKeyStructInfo(ko).KeyStruct.ClosePicFFN)
        End If
        '
        If ko = DataStreamPanelForm.KeyObjEnum.CleanCountBtn Then
            ReceByteCounter = 0
            SendByteCounter = 0
            OprForm.SetCounter(SendByteCounter, ReceByteCounter)
        ElseIf ko = DataStreamPanelForm.KeyObjEnum.CleanScreenBtn Then
            OprForm.CleanScreen()
        ElseIf ko = DataStreamPanelForm.KeyObjEnum.HexButton Then
            OprForm.SetStrObjStatus(PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.HexButton).KeyValue)
        ElseIf ko = DataStreamPanelForm.KeyObjEnum.AllowTopButton Then
            OprForm.AllowWindowsTop(PanelKeyStructInfo(ko).KeyValue)
        End If
        '
        RaiseEvent FunctionStatusChangeEvent(FromPKSIToFSI())
    End Sub

    Private Sub RichTextBoxVScrollEvent()
        '文本框产生了垂直滚动条事件
        If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.AutoCleanButton).KeyValue = True Then
            OprForm.CleanScreen()
        End If
    End Sub

    Private Sub ReceCounterCleanEvent()
        ReceByteCounter = 0
        OprForm.SetCounter(SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub SendCounterCleanEvent()
        SendByteCounter = 0
        OprForm.SetCounter(SendByteCounter, ReceByteCounter)
    End Sub

    Private Sub StrCodeChangeEvent(ByVal sc As StrCodeEnum)
        StrCode = sc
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
        ReceProcessThreadLoopFlag = True

        While ReceProcessThreadLoopFlag = True
            '数据流显示模式相关
            Dim appstr As String = ""
            If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.PauseButton).KeyValue = False Then
                '继续显示
                If DisPauseFenGeFalg = True Then
                    DisPauseFenGeFalg = False
                    DisPauseCount += 1
                    appstr = DisPauseFenGeStr1 & DisPauseCount.ToString & DisPauseFenGeStr2
                    OprForm.AppendColoredText(appstr, FenGeColor)
                Else
                    Dim dt As DataInfo = DataQueue.Dequeue() '出队列

                    If dt.data IsNot Nothing Then
                        'MsgBox("2222")

                        '帧换行
                        If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FrameButton).KeyValue = True Then
                            appstr &= vbCrLf
                        End If

                        '时间
                        If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.DateButton).KeyValue = True Then
                            '显示时间
                            appstr &= (dt.timestr & ":")
                            If dt.srfv = 0 Then
                                '发送
                                appstr &= " ---> "
                            ElseIf dt.srfv = 1 Then
                                '接收
                                appstr &= " <--- "
                            ElseIf dt.srfv = 2 Then
                                '控制
                                appstr &= " <---> "
                            End If
                        End If

                        'Str/Hex
                        If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.HexButton).KeyValue = False Then
                            '显示Hex
                            For n As Integer = 0 To dt.data.Length - 1 Step 1
                                If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.OxButton).KeyValue = True Then
                                    appstr &= "0x"
                                End If
                                appstr &= ByteToHex(dt.data(n))
                                If ((n < dt.data.Length - 1) Or (n = dt.data.Length - 1 And PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FrameButton).KeyValue = False)) Then
                                    If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FenGeButton).KeyValue = False Then
                                        appstr &= ","
                                    Else
                                        appstr &= " "
                                    End If
                                End If
                            Next
                        Else
                            '显示字符串
                            '如果dt.data数据流中含有0结束，且有多条，如果不进一步处理，会丢失后面的信息

                            'If StrCode = DataStreamPanelOPR.StrCodeEnum.UTF8 Then
                            '    appstr &= System.Text.Encoding.UTF8.GetString(dt.data)
                            'Else
                            '    appstr &= System.Text.Encoding.GetEncoding(936).GetString(dt.data)
                            'End If


                            Dim si As Integer = -1 '开始索引号
                            Dim datal As UInteger = 0 '有数据长度

                            For dn As Integer = 0 To dt.data.Length - 1 Step 1
                                If si = -1 Then '寻找开始索引号
                                    If dt.data(dn) > 0 Then
                                        si = dn
                                        datal = 1
                                    End If
                                Else
                                    If dt.data(dn) = 0 Then
                                        '
                                        If StrCode = DataStreamPanelOPR.StrCodeEnum.UTF8 Then
                                            appstr &= System.Text.Encoding.UTF8.GetString(dt.data, si, datal)
                                        Else
                                            appstr &= System.Text.Encoding.GetEncoding(936).GetString(dt.data, si, datal)
                                        End If
                                        If PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FrameButton).KeyValue = True Then
                                            appstr &= vbCrLf
                                        End If
                                        '
                                        si = -1
                                        datal = 0
                                    Else
                                        datal += 1
                                    End If
                                End If
                            Next

                            If si > 0 And datal > 0 Then
                                If StrCode = DataStreamPanelOPR.StrCodeEnum.UTF8 Then
                                    appstr &= System.Text.Encoding.UTF8.GetString(dt.data, si, datal)
                                Else
                                    appstr &= System.Text.Encoding.GetEncoding(936).GetString(dt.data, si, datal)
                                End If
                            End If


                        End If

                        '添加
                        If dt.srfv = DataTypeEnum.Send Then
                            '发送
                            SendByteCounter += dt.data.Length
                            OprForm.SetCounter(SendByteCounter, ReceByteCounter)
                            OprForm.AppendColoredText(appstr, SendColor)
                        ElseIf dt.srfv = DataTypeEnum.Receive Then
                            '接收
                            ReceByteCounter += dt.data.Length
                            OprForm.SetCounter(SendByteCounter, ReceByteCounter)
                            OprForm.AppendColoredText(appstr, ReceColor)
                        ElseIf dt.srfv = DataTypeEnum.Control Then
                            '控制
                            appstr = DisPauseFenGeStr1 & appstr & DisPauseFenGeStr2
                            OprForm.AppendColoredText(appstr, ControlColor)
                        Else
                            '其他的
                            OprForm.AppendColoredText(appstr, OtherColor)
                        End If


                    End If
                End If
            Else
                '暂停显示
                DisPauseFenGeFalg = True
            End If

            Threading.Thread.Sleep(1)
        End While


    End Sub

    '****************************************************************************
    Private Function ByteToHex(ByVal byteValue As Byte) As String
        ' 使用 "X2" 格式说明符来确保总是返回两个字符的十六进制表示  
        ' "X" 表示十六进制（大写），"2" 表示至少两位，不足时前面补0  
        Return String.Format("{0:X2}", byteValue)
    End Function

    Private Sub FromSIToPKSI(ByVal si As FormStructInfoType)
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.CleanScreenBtn).KeyStruct = si.CleanScreenBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.CleanCountBtn).KeyStruct = si.CleanCountBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.AutoCleanButton).KeyStruct = si.AutoClrScrBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.DateButton).KeyStruct = si.DateBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FrameButton).KeyStruct = si.FrameBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.OxButton).KeyStruct = si.OxBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FenGeButton).KeyStruct = si.FenGeBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.PauseButton).KeyStruct = si.PauseBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.AllowTopButton).KeyStruct = si.AllowTopBtn
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.HexButton).KeyStruct = si.HexStrBtn
        '
        PanelWindowText = si.WindowText
        PanelWindowIcoFFN = si.WindowIcoFFN
        ReceLabelText = si.ReceLableName
        SendLabelText = si.SendLableName
    End Sub

    Private Sub FromFSIToPKSI(ByVal fsi As FunStatusInfoType)
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.AutoCleanButton).KeyValue = fsi.AutoCleanScreenStatus
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.DateButton).KeyValue = fsi.DateStatus
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FrameButton).KeyValue = fsi.FrameStatus
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.OxButton).KeyValue = fsi.OxStatus
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FenGeButton).KeyValue = fsi.FenGeStatus
        PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.HexButton).KeyValue = fsi.HexStrStatus
        '
        StrCode = fsi.StrCodeStatus
    End Sub

    Private Function FromPKSIToFSI() As FunStatusInfoType
        Dim fsi As FunStatusInfoType
        fsi.AutoCleanScreenStatus = PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.AutoCleanButton).KeyValue
        fsi.DateStatus = PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.DateButton).KeyValue
        fsi.FrameStatus = PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FrameButton).KeyValue
        fsi.OxStatus = PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.OxButton).KeyValue
        fsi.FenGeStatus = PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.FenGeButton).KeyValue
        fsi.HexStrStatus = PanelKeyStructInfo(DataStreamPanelForm.KeyObjEnum.HexButton).KeyValue
        '
        fsi.StrCodeStatus = StrCode
        Return fsi
    End Function


    Private Sub SelfReset()
        OprForm_Dispose()
        ReceProcessThread_Dispose()
        DataQueue_Dispose()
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


Friend Class ThreadSafeQueue(Of T)
    Private queue As New System.Collections.Generic.Queue(Of T)()
    Private lockObj As New Object()

    Private WriteEnableFlag As Boolean = True

    Public Sub Enqueue(ByVal item As T)
        SyncLock lockObj ' 这是 VB.NET 推荐的锁定语法，等价于 lock  
            If WriteEnableFlag = True Then
                queue.Enqueue(item)
            End If
        End SyncLock ' VB.NET 中推荐的结束锁定块的语法  
    End Sub

    Public Function Dequeue() As T
        SyncLock lockObj
            If queue.Count = 0 Then
                Dequeue = Nothing ' 或者抛出一个异常  
            Else
                Dequeue = queue.Dequeue()
            End If
        End SyncLock
    End Function

    Public Sub Clear()
        SyncLock lockObj
            queue.Clear()
        End SyncLock
    End Sub

    Public Sub Dispose()
        queue = Nothing
        lockObj = Nothing
    End Sub

    ' ... 其他方法，如Peek、Count等 ...  
End Class
