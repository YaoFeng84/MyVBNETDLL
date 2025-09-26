Public Class FileUpdateTrans_C
    Implements IDisposable
    '-----------------------------------------------------------------------------
    '                            模块 说明
    '  该类主要是Client端从Server端获取文件的过程的类
    '
    '-----------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '公共(外部)事件
    ''' <summary>
    ''' 输出数据事件
    ''' </summary>
    ''' <param name="dp">字节数组</param>
    ''' <param name="dl">输出的字节数</param>
    ''' <remarks></remarks>
    Public Event OutputDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)

    ''' <summary>
    ''' 获取信息成功事件
    ''' </summary>
    ''' <param name="updateinfo">升级信息参数</param>
    ''' <remarks></remarks>
    Public Event GetInfoSuccessEvent(ByVal updateinfo As FileUpdateTrans.UpdateInfType)

    ''' <summary>
    ''' 获取文件帧数事件（指示当前获取文件的当前帧号）----用于进度跟踪
    ''' </summary>
    ''' <param name="color">返回颜色（不返回也可以）</param>
    ''' <param name="info">返回信息（不返回也可以）</param>
    ''' <param name="CurrentFrameNumber">当前帧号</param>
    ''' <param name="AllFrameNumber">总帧数</param>
    ''' <remarks></remarks>
    Public Event GetFileFrameNumEvent(ByRef color As FileUpdateTrans.BackColorEnum, ByRef info As String, ByVal CurrentFrameNumber As String, ByVal AllFrameNumber As String)

    ''' <summary>
    ''' 获取文件成功事件
    ''' </summary>
    ''' <remarks></remarks>
    Public Event GetFileSuccessEvent()

    ''' <summary>
    ''' 设置包大小成功事件
    ''' </summary>
    ''' <param name="packsize">帧包大小，单位字节</param>
    ''' <param name="allframenum">总帧包数</param>
    ''' <remarks></remarks>
    Public Event SetPackSizeSuccessEvent(ByVal packsize As UInteger, ByVal allframenum As UInteger)

    ''' <summary>
    ''' 操作失败事件
    ''' </summary>
    ''' <param name="failinfo">失败的信息</param>
    ''' <remarks></remarks>
    Public Event OperationFailEvent(ByVal failinfo As String)

    ''' <summary>
    ''' 输出记录信息事件
    ''' </summary>
    ''' <param name="position">函数方法</param>
    ''' <param name="thing">记录信息</param>
    ''' <remarks></remarks>
    Public Event OutRecodeInfoEvent(ByVal position As String, ByVal thing As String)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '状态机相关
    Private Enum StatusMachineEnum
        Free
        SendRequestInfo
        WaitAckInfo
        AckInfSuccess
        AckInfFail
        SendRequestFile
        WaitAckFile
        AckFileSuccess
        AckFileFail
        SendRequestSetPackSize
        WaitAckSetPackSize
        AckSetPackSizeSuccess
        AckSetPackSizeFail
    End Enum
    Private StatusMachineValue As StatusMachineEnum = StatusMachineEnum.Free
    Private StatusMachineThreadObj As System.Threading.Thread = Nothing '定义一个状态机线程对象
    Private StatusMachineLoopFlag As Boolean = False
    Private StatusMachineSecTimeOut As Integer = 10 '秒超时，等待指令应答超时
    Private StatusMachineFreeFlag As Boolean = False '使状态机空闲标志
    Private StatusMachineMutex As System.Threading.AutoResetEvent  '互斥变量申明
    Private FailInfoStr As String = ""
    '文件相关
    Private RequestFileInfo As FileUpdateTrans.UpdateHeadType = Nothing
    Private FileObj As FileOPR = Nothing
    Private SaveFileFullName As String = "" '文件的全文件名
    Private SaveFileFrameNum As Integer = 0 '文件的总帧包数
    Private SaveFilePackSize As Integer = 0 '文件的帧包字节数
    Private DataTempBuffer() As Byte
    Private DataTempBufferWriteIntex As Integer = 0
    Private DataReceMaxSize As Integer = 0
    '内核对象相关
    Private FileUpdateTransObj As FileUpdateTrans = Nothing '定义一个文件更新传输对象
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 实例化
    ''' </summary>
    ''' <param name="timeoutsec">等待应答超时秒数</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal timeoutsec As UInteger)
        If timeoutsec <= 0 Then
            timeoutsec = 10
        End If
        StatusMachineSecTimeOut = timeoutsec
        '
        StatusMachineMutex = New System.Threading.AutoResetEvent(True)
        '
        FileObj_Init()
        '文件更新传输对象实例化
        FileUpdateTransObj_Init()
        '状态机对象实例化并启动
        StatusMachineThreadObj_InitAndStart()
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 数据输入
    ''' </summary>
    ''' <param name="dp">字节数组</param>
    ''' <param name="offset">字节数组起始偏移字节量</param>
    ''' <param name="dl">字节数</param>
    ''' <returns>小于0:错误  其他值:实际接收的字节数</returns>
    ''' <remarks></remarks>
    Public Function InputData(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As Integer
        InputData = -1
        If FileUpdateTransObj Is Nothing Then
            Exit Function
        End If
        InputData = FileUpdateTransObj.InData(dp, offset, dl)
    End Function

    ''' <summary>
    ''' 启动获取信息
    ''' </summary>
    ''' <returns>True:启动成功 False:启动失败</returns>
    ''' <remarks></remarks>
    Public Function StartGetInfo() As Boolean
        StatusMachineMutex.WaitOne()
        StartGetInfo = False
        If FileUpdateTransObj IsNot Nothing Then
            '判断是否在获取信息中
            If StatusMachineValue = StatusMachineEnum.Free Then
                StatusMachineValue = StatusMachineEnum.SendRequestInfo
                StartGetInfo = True
            End If
        End If

        StatusMachineMutex.Set()
    End Function

    ''' <summary>
    ''' 启动获取文件
    ''' </summary>
    ''' <param name="fileinfo">
    ''' 文件信息参数(需要提供以下几种信息)，请从GetInfoSuccessEvent事件获取
    ''' fileinfo.Size：文件大小
    ''' fileinfo.FrameNum：原总帧包数
    ''' fileinfo.CheckSum：CheckSum信息
    ''' fileinfo.Model：型号
    ''' fileinfo.ProStr：项目号
    ''' fileinfo.Type：文件类型
    ''' fileinfo.Version：版本号
    ''' fileinfo.DeviceID：设备ID
    ''' </param>
    ''' <param name="newallframenum">新总帧包数（如果希望调整总包数，则可以在此修改，改完后，每个帧包数据的大小将改变）</param>
    ''' <param name="uidflag">True:使用通用ID    False:使用fileinfo.DeviceID提供的ID</param>
    ''' <param name="saveffn">另存的全文件名</param>
    ''' <returns>True:启动成功 False:启动失败</returns>
    ''' <remarks></remarks>
    Public Function StartGetFile(ByVal fileinfo As FileUpdateTrans.UpdateHeadType, ByVal newallframenum As UInteger, ByVal uidflag As Boolean, ByVal saveffn As String) As Boolean
        StatusMachineMutex.WaitOne()

        StartGetFile = False
        If FileUpdateTransObj IsNot Nothing Then
            '判断是否在获取文件中
            If StatusMachineValue = StatusMachineEnum.Free Then
                '判断原总帧包数
                Dim fn As UInteger = CUInt(fileinfo.FrameNum)
                If fn > 0 And newallframenum > 0 And saveffn.Equals("") = False Then


                    SaveFileFrameNum = fn '保存文件总帧数
                    SaveFileFullName = saveffn '保存全文件名   

                    If fn > 1 Then
                        '帧包数减1是为了防止最后一个包非整包，导致缓存不够，故减1个帧包后，计算整数商后，再加3个字节，可以保证缓存够
                        ReDim DataTempBuffer(CUInt(fileinfo.Size) \ (fn - 1) + 3)
                    Else
                        ReDim DataTempBuffer(CUInt(fileinfo.Size) + 3)
                    End If

                    RequestFileInfo = fileinfo
                    If uidflag = True Then
                        '使用通用ID
                        RequestFileInfo.DeviceID = FileUpdateTransObj.UniversalID
                    End If

                    If fn <> newallframenum Then
                        '原总帧包数 不等于 新总帧包数---->调帧包大小
                        '计算新帧包大小
                        RequestFileInfo.FrameNum = ("-" & (CUInt(RequestFileInfo.Size) \ newallframenum).ToString)
                        StatusMachineValue = StatusMachineEnum.SendRequestSetPackSize
                    Else
                        '不调帧包大小
                        RequestFileInfo.FrameNum = "0" '帧号固定从0开始            
                        StatusMachineValue = StatusMachineEnum.SendRequestFile
                    End If
                    StartGetFile = True


                End If
            End If
        End If

        StatusMachineMutex.Set()
    End Function


    ''' <summary>
    ''' 停止正在的操作(操作包括：获取信息、获取文件、设置包大小)
    ''' </summary>
    ''' <returns>True:停止成功 False:停止失败</returns>
    ''' <remarks></remarks>
    Public Function StopOperation() As Boolean
        StatusMachineMutex.WaitOne()

        StopOperation = False
        If FileUpdateTransObj IsNot Nothing Then
            StatusMachineValue = StatusMachineEnum.Free
            StatusMachineFreeFlag = True
            StopOperation = True
        End If

        StatusMachineMutex.Set()
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '------------------------------ FileUpdateTransObj相关 ------------------------------------------
    Private Sub FileUpdateTransObj_Init()
        FileUpdateTransObj_Dispose()
        FileUpdateTransObj = New FileUpdateTrans()
        AddHandler FileUpdateTransObj.ReceUpdateDataEvent, AddressOf ReceUpdateDataEvent
        AddHandler FileUpdateTransObj.ReceUpdateDataHeadEvent, AddressOf ReceUpdateDataHeadEvent
        AddHandler FileUpdateTransObj.ReceUpdateInfEvent, AddressOf ReceUpdateInfEvent
    End Sub

    Private Sub FileUpdateTransObj_Dispose()
        If FileUpdateTransObj IsNot Nothing Then
            RemoveHandler FileUpdateTransObj.ReceUpdateDataEvent, AddressOf ReceUpdateDataEvent
            RemoveHandler FileUpdateTransObj.ReceUpdateDataHeadEvent, AddressOf ReceUpdateDataHeadEvent
            RemoveHandler FileUpdateTransObj.ReceUpdateInfEvent, AddressOf ReceUpdateInfEvent
            FileUpdateTransObj.Dispose()
        End If
        FileUpdateTransObj = Nothing
    End Sub

    Private Sub ReceUpdateDataEvent(ByVal dp() As Byte, ByRef dl As UInteger)
        StatusMachineMutex.WaitOne()

        If StatusMachineValue = StatusMachineEnum.WaitAckFile Then
            Dim offset As Integer = DataTempBufferWriteIntex
            'MsgBox(dl.ToString)
            For n As Integer = 0 To dl - 1 Step 1
                DataTempBuffer(n + offset) = dp(n)
            Next
            DataTempBufferWriteIntex += dl
            If DataTempBufferWriteIntex >= DataReceMaxSize Then
                '本帧接收完成--- 保存 并 开始请求下一帧
                Dim ufnum As Integer = CInt(RequestFileInfo.FrameNum)
                If ufnum = 0 Then
                    '新文件,覆盖
                    FileObj.DataSaveFile(SaveFileFullName, DataTempBuffer, DataReceMaxSize, True)
                Else
                    '添加
                    FileObj.DataSaveFile(SaveFileFullName, DataTempBuffer, DataReceMaxSize, False)
                End If
                ''下一帧
                ufnum += 1
                RequestFileInfo.FrameNum = ufnum.ToString
                StatusMachineValue = StatusMachineEnum.SendRequestFile
            End If
        End If

        StatusMachineMutex.Set()
    End Sub

    Private Sub ReceUpdateDataHeadEvent(ByVal uhi As FileUpdateTrans.UpdateHeadType)
        StatusMachineMutex.WaitOne()

        'MsgBox("1")
        If StatusMachineValue = StatusMachineEnum.WaitAckFile Or StatusMachineValue = StatusMachineEnum.WaitAckSetPackSize Then
            '比较是否相同
            'MsgBox("2")
            If StrComp(RequestFileInfo.DeviceID, uhi.DeviceID, CompareMethod.Text) = 0 Then
                '是相同ID
                'MsgBox("3")
                If StrComp(RequestFileInfo.ProStr, uhi.ProStr, CompareMethod.Text) = 0 And
               StrComp(RequestFileInfo.Type, uhi.Type, CompareMethod.Text) = 0 And
               StrComp(RequestFileInfo.Model, uhi.Model, CompareMethod.Text) = 0 And
               StrComp(RequestFileInfo.Version, uhi.Version, CompareMethod.Text) = 0 And
               StrComp(RequestFileInfo.CheckSum, uhi.CheckSum, CompareMethod.Text) = 0 And
               True Then
                    '是等待的应答

                    If StatusMachineValue = StatusMachineEnum.WaitAckFile Then

                        If StrComp(RequestFileInfo.FrameNum, uhi.FrameNum, CompareMethod.Text) = 0 Then
                            '是等待的响应
                            '获取文件
                            DataReceMaxSize = CInt(uhi.Size)
                            DataTempBufferWriteIntex = 0

                            If DataReceMaxSize = 0 Then
                                If uhi.INF.Equals("") = True Then
                                    '无信息，表示没有数据了
                                    '升级成功
                                    FileObj.DataSaveFile(SaveFileFullName, DataTempBuffer, 0, False) '释放文件
                                    SaveFileFullName = ""

                                    '注意：下面这个事件放在状态机中运行，防止该事件又要调用获取升级信息接口而导致互斥死锁
                                    'RaiseEvent GetFileSuccessEvent()
                                    StatusMachineValue = StatusMachineEnum.AckFileSuccess
                                Else
                                    '有信息，表示出错了
                                    '升级失败
                                    FailInfoStr = uhi.INF
                                    StatusMachineValue = StatusMachineEnum.AckFileFail
                                End If
                            End If
                        End If
                    Else
                        '设置包大小
                        'MsgBox("5")
                        Dim fn As Integer = CInt(uhi.FrameNum)
                        If fn < 0 Then
                            fn = 0 - fn '转为正数，帧包字节数
                        End If
                        Dim fs As UInteger = CUInt(RequestFileInfo.Size) '文件字节数
                        SaveFileFrameNum = fs \ fn '求整数商
                        If fs Mod fn > 0 Then
                            '有余数
                            SaveFileFrameNum += 1 '文件总帧包数
                        End If
                        ReDim DataTempBuffer(fs \ (SaveFileFrameNum - 1) + 3) '重新申请数据缓存空间
                        SaveFilePackSize = fn

                        '注意：下面这个事件放在状态机中运行，防止该事件又要调用相应接口而导致互斥死锁
                        'RaiseEvent SetPackSizeSuccessEvent(fn, SaveFileFrameNum)
                        StatusMachineValue = StatusMachineEnum.AckSetPackSizeSuccess

                    End If

                End If
            End If
        End If

        StatusMachineMutex.Set()
    End Sub

    Private Sub ReceUpdateInfEvent(ByVal ui As FileUpdateTrans.UpdateInfType)
        If StatusMachineValue = StatusMachineEnum.WaitAckInfo Then
            StatusMachineValue = StatusMachineEnum.AckInfSuccess
        End If
        RaiseEvent GetInfoSuccessEvent(ui)
    End Sub

    '----------------------------- StatusMachineThreadObj相关 ---------------------
    Private Sub StatusMachineThreadObj_InitAndStart()
        StatusMachineThreadObj_Dispose()
        StatusMachineThreadObj = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf StatusMachineThreadObj_Method)) '实例化线程对象
        StatusMachineThreadObj.IsBackground = True '线程后台运行
        StatusMachineThreadObj.Start() '启动线程
    End Sub

    Private Sub StatusMachineThreadObj_Dispose()
        StatusMachineLoopFlag = False
        If StatusMachineThreadObj IsNot Nothing Then
            If StatusMachineThreadObj.IsAlive = True Then
                StatusMachineThreadObj.Abort()
            End If
        End If
        StatusMachineThreadObj = Nothing
    End Sub

    Private Sub StatusMachineThreadObj_Method()
        StatusMachineLoopFlag = True
        Dim MSTimeOut As Integer = StatusMachineSecTimeOut * 1000 '此处1000是对应底下一个循环延时1ms
        Dim MSCount As Integer

        While StatusMachineLoopFlag = True
            Threading.Thread.Sleep(1)

            Select Case StatusMachineValue
                Case StatusMachineEnum.Free

                    '-------------------------------------- 请求信息 -------------------------------------------------------
                Case StatusMachineEnum.SendRequestInfo
                    Dim sd() As Byte = FileUpdateTransObj.GenerateRequestUpdateInf()
                    If sd IsNot Nothing Then
                        Dim sl As UInteger = sd.Length
                        StatusMachineValue = StatusMachineEnum.WaitAckInfo
                        FailInfoStr = ""
                        RaiseEvent OutputDataEvent(sd, sl)
                        MSCount = MSTimeOut
                    Else
                        FailInfoStr = "生成请求信息数据失败!!!"
                        StatusMachineValue = StatusMachineEnum.AckInfFail
                    End If

                Case StatusMachineEnum.WaitAckInfo
                    MSCount -= 1
                    If MSCount <= 0 Then
                        '超时
                        FailInfoStr = "等待应答信息超时!!!"
                        StatusMachineValue = StatusMachineEnum.AckInfFail
                    End If

                Case StatusMachineEnum.AckInfSuccess
                    StatusMachineValue = StatusMachineEnum.Free

                Case StatusMachineEnum.AckInfFail
                    'MsgBox(FailInfoStr)
                    RaiseEvent OperationFailEvent(FailInfoStr)
                    StatusMachineValue = StatusMachineEnum.Free


                    '-------------------------------------- 请求文件 -------------------------------------------------------
                Case StatusMachineEnum.SendRequestFile
                    RequestFileInfo.Colorr = FileUpdateTrans.BackColorEnum.White
                    RequestFileInfo.INF = ""
                    RaiseEvent GetFileFrameNumEvent(RequestFileInfo.Colorr, RequestFileInfo.INF, RequestFileInfo.FrameNum, SaveFileFrameNum.ToString)

                    Dim sd() As Byte = FileUpdateTransObj.GenerateRequestUpdateData(RequestFileInfo)
                    If sd IsNot Nothing Then
                        Dim sl As UInteger = sd.Length
                        StatusMachineValue = StatusMachineEnum.WaitAckFile
                        FailInfoStr = ""
                        RaiseEvent OutputDataEvent(sd, sl)
                        MSCount = MSTimeOut
                    Else
                        FailInfoStr = "生成请求文件数据失败!!!"
                        StatusMachineValue = StatusMachineEnum.AckFileFail
                    End If

                Case StatusMachineEnum.WaitAckFile
                    MSCount -= 1
                    If MSCount <= 0 Then
                        '超时
                        FailInfoStr = "等待应答文件超时!!!"
                        'StatusMachineValue = StatusMachineEnum.AckFileFail
                        StatusMachineValue = StatusMachineEnum.SendRequestFile
                    End If

                Case StatusMachineEnum.AckFileSuccess
                    RaiseEvent GetFileSuccessEvent()
                    StatusMachineValue = StatusMachineEnum.Free

                Case StatusMachineEnum.AckFileFail
                    RaiseEvent OperationFailEvent(FailInfoStr)
                    StatusMachineValue = StatusMachineEnum.Free


                    '-------------------------------------- 请求设置包大小 -------------------------------------------------------
                Case StatusMachineEnum.SendRequestSetPackSize
                    'RequestFileInfo
                    Dim sd() As Byte = FileUpdateTransObj.GenerateRequestUpdateData(RequestFileInfo)
                    If sd IsNot Nothing Then
                        Dim sl As UInteger = sd.Length
                        StatusMachineValue = StatusMachineEnum.WaitAckSetPackSize
                        FailInfoStr = ""
                        RaiseEvent OutputDataEvent(sd, sl)
                        MSCount = MSTimeOut
                    Else
                        FailInfoStr = "生成设置帧包大小数据失败!!!"
                        StatusMachineValue = StatusMachineEnum.AckSetPackSizeFail
                    End If

                Case StatusMachineEnum.WaitAckSetPackSize
                    MSCount -= 1
                    If MSCount <= 0 Then
                        '超时
                        FailInfoStr = "等待应答设置帧包超时!!!"
                        StatusMachineValue = StatusMachineEnum.AckSetPackSizeFail
                    End If

                Case StatusMachineEnum.AckSetPackSizeSuccess
                    RaiseEvent SetPackSizeSuccessEvent(SaveFilePackSize, SaveFileFrameNum)
                    RequestFileInfo.FrameNum = "0" '从第0帧开始请求数据
                    StatusMachineValue = StatusMachineEnum.SendRequestFile
                    'StatusMachineValue = StatusMachineEnum.Free

                Case StatusMachineEnum.AckSetPackSizeFail
                    'MsgBox(FailInfoStr)
                    RaiseEvent OperationFailEvent(FailInfoStr)
                    StatusMachineValue = StatusMachineEnum.Free





                    '---------------------------------------------------------------------------------------------
                Case Else
                    StatusMachineValue = StatusMachineEnum.Free
            End Select

            If StatusMachineFreeFlag = True Then
                StatusMachineFreeFlag = False
                StatusMachineValue = StatusMachineEnum.Free
            End If
        End While

    End Sub

    '------------------------------ FileObj相关 -----------------------------------
    Private Sub FileObj_Init()
        FileObj_Dispose()
        FileObj = New FileOPR
    End Sub

    Private Sub FileObj_Dispose()
        If FileObj IsNot Nothing Then
            FileObj.Dispose()
        End If
        FileObj = Nothing
    End Sub

    '------------------------------ 其他 ------------------------------------------
    Private Sub SelfReset()
        StatusMachineValue = StatusMachineEnum.Free
        StatusMachineThreadObj_Dispose()
        FileUpdateTransObj_Dispose()
        FileObj_Dispose()
        RequestFileInfo = Nothing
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
