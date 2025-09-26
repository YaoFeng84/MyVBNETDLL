Public Class FileUpdateTrans_S
    Implements IDisposable

    '-----------------------------------------------------------------------------
    '                            模块 说明
    '  该类主要是Server端，向Client提供服务的过程的类
    '  默认帧包大小，在实例化 或 RefreshUpdateInfo来修改时，只能有效修改一次，后续要再修改，只能通过C端来动态修改了
    '
    '-----------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '更新信息类型
    Public Structure UpdateInfoType
        Dim ServerIP As String '服务IP
        Dim ServerPort As String '服务端口
        Dim DefaultPackSize As String '默认帧包大小
        Dim IDSelectMode As FileUpdateTrans.IDSelecModeEnum 'ID选择模式
        Dim DID() As String '设备ID组
        Dim FFN() As String '全文件名组
    End Structure

    '公共(外部)事件
    ''' <summary>
    ''' 输出数据事件
    ''' </summary>
    ''' <param name="dp">字节数组</param>
    ''' <param name="dl">输出的字节数</param>
    ''' <remarks></remarks>
    Public Event OutputDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)

    ''' <summary>
    ''' 操作失败事件
    ''' </summary>
    ''' <param name="failstr">失败信息</param>
    ''' <remarks></remarks>
    Public Event OperationFailEvent(ByVal failstr As String)

    ''' <summary>
    ''' 当前请求文件信息事件
    ''' </summary>
    ''' <param name="uht">升级信息头</param>
    ''' <remarks></remarks>
    Public Event CurrentRequestFileInfoEvent(ByVal uht As FileUpdateTrans.UpdateHeadType, ByVal updateffn As String)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '状态机相关
    Private Enum StatusMachineEnum
        Free
        SendAckInfo
        SendAckFile
        SendAckFile_Fail
    End Enum
    Private StatusMachineValue As StatusMachineEnum = StatusMachineEnum.Free
    Private StatusMachineThreadObj As System.Threading.Thread = Nothing '定义一个状态机线程对象
    Private StatusMachineLoopFlag As Boolean = False
    Private StatusMachineMutex As System.Threading.AutoResetEvent  '互斥变量申明
    'Private StatusMachineSecTimeOut As Integer = 10 '秒超时，等待指令应答超时
    '文件相关
    Private FileObj As FileOPR = Nothing
    Private Structure UpdateFileInfType '升级文件信息类型
        Dim FullFileName As String
        Dim ProN As String
        Dim Model As String
        Dim Type As String
        Dim CheckSum As String
        Dim Version As String
        Dim FileSize As String
    End Structure
    Private UpdateFileInfo() As UpdateFileInfType = Nothing
    Private UpdateInfo As UpdateInfoType = Nothing '用于输入
    Private UpdateHeadInfo As FileUpdateTrans.UpdateHeadType = Nothing '用于请求文件数据用
    '
    Private RequestUpdateInfo_BackFlag As Boolean = False '请求升级信息事件标志
    Private RequestUpdateFile_BackFlag As Boolean = False '请求升级文件事件标志
    Private UpdateHeadInfo_Back As FileUpdateTrans.UpdateHeadType = Nothing '用于请求文件数据用
    '
    Private UpdateInfoStr As String = ""
    Private GetUpdateInfoStrFlag As Boolean = False
    '内核对象相关
    Private FileUpdateTransObj As FileUpdateTrans = Nothing '定义一个文件更新传输对象

    'Private onnn As Integer
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 实例化
    ''' </summary>
    ''' <param name="uit">更新信息类型</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal uit As UpdateInfoType)
        Dim setf As Boolean = True
        'onnn = onn
        Try
            Dim ps As UInteger = CUInt(uit.DefaultPackSize)
            If ps <= 0 Then
                setf = False
            End If
        Catch ex As Exception
            setf = False
        End Try

        StatusMachineMutex = New System.Threading.AutoResetEvent(True)
        '
        UpdateInfo.DefaultPackSize = ""
        If setf = True Then
            UpdateInfo = uit
        End If
        UpdateHeadInfo.FrameNum = ""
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
        'MsgBox("收到数据")
        InputData = FileUpdateTransObj.InData(dp, offset, dl)
    End Function

    ''' <summary>
    ''' 刷新升级信息
    ''' </summary>
    ''' <param name="uit">更新信息类型(默认包大小首次修改有效，后续修改无效)</param>
    ''' <returns>OK:刷新成功 其他:刷新失败</returns>
    ''' <remarks></remarks>
    Public Function RefreshUpdateInfo(ByVal uit As UpdateInfoType) As String
        StatusMachineMutex.WaitOne()

        Dim okflag As Boolean = True
        RefreshUpdateInfo = "OK"

        '判断默认包大小
        Try
            Dim ps As UInteger = CUInt(uit.DefaultPackSize)
            If ps <= 0 Then
                RefreshUpdateInfo = "包大小不可小等于0"
                okflag = False
            End If
        Catch ex As Exception
            RefreshUpdateInfo = "非法包大小"
            okflag = False
        End Try

        If okflag = True Then
            '判断是否在获取信息中
            If StatusMachineValue <> StatusMachineEnum.Free Then
                RefreshUpdateInfo = "忙中..."
                okflag = False
            End If
        End If

        If okflag = True Then
            If UpdateInfo.DefaultPackSize.Equals("") = True Then
                '为空的，可以设置----判断帧包大小有无越界
                Dim ps As UInteger
                Try
                    ps = CInt(uit.DefaultPackSize)
                    If ps > FileUpdateTransObj.MaxPackSize Then
                        '帧包大小过大
                        ps = FileUpdateTransObj.MaxPackSize
                    End If
                    uit.DefaultPackSize = ps.ToString
                    UpdateInfo = uit
                Catch ex As Exception
                    RefreshUpdateInfo = "非法帧包大小"
                    okflag = False
                End Try
            Else
                '有内容，不可以设置帧包大小
                Dim defaultpacksize As String = UpdateInfo.DefaultPackSize '暂存
                UpdateInfo = uit
                UpdateInfo.DefaultPackSize = defaultpacksize
            End If
        End If

        StatusMachineMutex.Set()
    End Function

    ''' <summary>
    ''' 获取更新信息
    ''' </summary>
    ''' <returns>获取到的信息</returns>
    ''' <remarks></remarks>
    Public Function GetUpdateInfo() As String
        StatusMachineMutex.WaitOne()

        Dim mscount As Integer = 0
        GetUpdateInfo = ""
        If FileUpdateTransObj IsNot Nothing Then
            If StatusMachineValue = StatusMachineEnum.Free Then
                UpdateInfoStr = ""
                GetUpdateInfoStrFlag = True
                'MsgBox("【" & onnn.ToString & "】接口请求")
                StatusMachineValue = StatusMachineEnum.SendAckInfo
                While StatusMachineValue = StatusMachineEnum.SendAckInfo And mscount < 3000
                    Threading.Thread.Sleep(1)
                    mscount += 1
                End While
                GetUpdateInfo = UpdateInfoStr
            End If
        End If

        StatusMachineMutex.Set()
    End Function

    ' ''' <summary>
    ' ''' 将文件升级信息 输出到 输出数据事件
    ' ''' </summary>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Public Function FileUpdateInfoToOutputDataEvent() As Boolean
    '    FileUpdateInfoToOutputDataEvent = False
    '    If FileUpdateTransObj Is Nothing Then
    '        Exit Function
    '    End If
    '    '判断是否在获取信息中
    '    If StatusMachineValue <> StatusMachineEnum.Free Then
    '        Exit Function
    '    End If
    '    StatusMachineValue = StatusMachineEnum.SendAckInfo
    '    FileUpdateInfoToOutputDataEvent = True
    'End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '------------------------------ FileUpdateTransObj相关 ------------------------------------------
    Private Sub FileUpdateTransObj_Init()
        FileUpdateTransObj_Dispose()
        FileUpdateTransObj = New FileUpdateTrans()
        AddHandler FileUpdateTransObj.RequestUpdateInfEvent, AddressOf RequestUpdateInfEvent
        AddHandler FileUpdateTransObj.RequestUpdateDataEvent, AddressOf RequestUpdateDataEvent
    End Sub

    Private Sub FileUpdateTransObj_Dispose()
        If FileUpdateTransObj IsNot Nothing Then
            RemoveHandler FileUpdateTransObj.RequestUpdateInfEvent, AddressOf RequestUpdateInfEvent
            RemoveHandler FileUpdateTransObj.RequestUpdateDataEvent, AddressOf RequestUpdateDataEvent
            FileUpdateTransObj.Dispose()
        End If
        FileUpdateTransObj = Nothing
    End Sub

    Private Sub RequestUpdateInfEvent()
        '判断是否在获取信息中
        'MsgBox("【" & onnn.ToString & "】请求信息来了")
        StatusMachineMutex.WaitOne()
        If StatusMachineValue = StatusMachineEnum.Free Then
            'MsgBox("【" & onnn.ToString & "】马上执行 请求信息了")
            StatusMachineValue = StatusMachineEnum.SendAckInfo
        Else
            'MsgBox("【" & onnn.ToString & "】暂存请求信息了")
            RequestUpdateInfo_BackFlag = True
        End If
        StatusMachineMutex.Set()
    End Sub

    Private Sub RequestUpdateDataEvent(ByVal uhi As FileUpdateTrans.UpdateHeadType)
        '判断是否在获取信息中
        StatusMachineMutex.WaitOne()
        If StatusMachineValue = StatusMachineEnum.Free Then
            UpdateHeadInfo = uhi
            StatusMachineValue = StatusMachineEnum.SendAckFile
        Else
            UpdateHeadInfo_Back = uhi
            RequestUpdateFile_BackFlag = True
            'MsgBox("丢弃第【" & uhi.FrameNum & "】号帧")
        End If
        StatusMachineMutex.Set()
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
        Dim OprResult As String = ""

        While StatusMachineLoopFlag = True
            Threading.Thread.Sleep(1)

            Select Case StatusMachineValue
                Case StatusMachineEnum.Free
                    If RequestUpdateFile_BackFlag = True Then
                        StatusMachineValue = StatusMachineEnum.SendAckFile
                        RequestUpdateFile_BackFlag = False
                        UpdateHeadInfo = UpdateHeadInfo_Back
                        StatusMachineValue = StatusMachineEnum.SendAckFile
                    ElseIf RequestUpdateInfo_BackFlag = True Then
                        'MsgBox("【" & onnn.ToString & "】开始。。。暂存请求信息了")
                        StatusMachineValue = StatusMachineEnum.SendAckInfo
                        RequestUpdateInfo_BackFlag = False
                    End If

                    '-------------------------------------- 应答信息 -------------------------------------------------------
                Case StatusMachineEnum.SendAckInfo
                    RefreshFileInfo()
                    OprResult = "应答信息__无升级文件信息 或 文件异常"
                    If UpdateFileInfo IsNot Nothing Then
                        If UpdateFileInfo.Length > 0 Then
                            Dim defaultpacksize As UInteger = CInt(UpdateInfo.DefaultPackSize)
                            Dim uif As FileUpdateTrans.UpdateInfType

                            uif.ServerIP = UpdateInfo.ServerIP
                            uif.ServerPort = UpdateInfo.ServerPort
                            uif.IDSelectMode = UpdateInfo.IDSelectMode
                            uif.DeviceID = UpdateInfo.DID

                            ReDim uif.CheckSum(UpdateFileInfo.Length - 1)
                            ReDim uif.Model(UpdateFileInfo.Length - 1)
                            ReDim uif.PackNum(UpdateFileInfo.Length - 1)
                            ReDim uif.ProStr(UpdateFileInfo.Length - 1)
                            ReDim uif.Size(UpdateFileInfo.Length - 1)
                            ReDim uif.Type(UpdateFileInfo.Length - 1)
                            ReDim uif.Version(UpdateFileInfo.Length - 1)

                            For n As Integer = 0 To UpdateFileInfo.Length - 1 Step 1
                                uif.CheckSum(n) = UpdateFileInfo(n).CheckSum
                                uif.Model(n) = UpdateFileInfo(n).Model
                                uif.ProStr(n) = UpdateFileInfo(n).ProN
                                uif.Size(n) = UpdateFileInfo(n).FileSize
                                uif.Type(n) = UpdateFileInfo(n).Type
                                uif.Version(n) = UpdateFileInfo(n).Version
                                Try
                                    Dim pn As UInteger = CUInt(UpdateFileInfo(n).FileSize) \ defaultpacksize '整数商
                                    If CUInt(UpdateFileInfo(n).FileSize) Mod defaultpacksize <> 0 Then
                                        '有余数
                                        pn += 1
                                    End If
                                    uif.PackNum(n) = pn.ToString
                                    OprResult = "OK"
                                Catch ex As Exception
                                    OprResult = "应答信息__计算文件【" & UpdateFileInfo(n).FullFileName & "】的包大小异常"
                                    Exit For
                                End Try
                            Next

                            'MsgBox(OprResult)

                            If OprResult.Equals("OK") = True Then
                                Dim sd() As Byte = FileUpdateTransObj.GenerateAckUpdateInf(uif)
                                If sd IsNot Nothing Then
                                    Dim sl As UInteger = sd.Length

                                    'MsgBox("【" & onnn.ToString & "】输出升级信息0")
                                    If GetUpdateInfoStrFlag = True Then
                                        GetUpdateInfoStrFlag = False
                                        'MsgBox("【" & onnn.ToString & "】输出升级信息1")
                                        Dim otherobj As New OtherFUN
                                        UpdateInfoStr = otherobj.ByteToString_936(sd, 0, sd.Length - 2) '减2去除末尾的0d0a
                                        otherobj.Dispose()
                                    Else
                                        'MsgBox("【" & onnn.ToString & "】输出升级信息2")
                                        RaiseEvent OutputDataEvent(sd, sl)
                                    End If

                                Else
                                    OprResult = "应答信息__生成应答信息失败"
                                End If
                            End If
                            
                        End If
                    End If
                    '
                    If OprResult.Equals("OK") = False Then
                        '异常
                        'MsgBox("【" & onnn.ToString & "】输出异常   -->" & OprResult)
                        RaiseEvent OperationFailEvent(OprResult)
                    End If
                    StatusMachineValue = StatusMachineEnum.Free



                    '-------------------------------------- 应答文件数据 -------------------------------------------------------
                Case StatusMachineEnum.SendAckFile

                    ''''''''''''黑白名单判断
                    If UpdateHeadInfo.DeviceID.Equals("") = True Then
                        OprResult = "应答文件数据__无请求ID信息"
                        StatusMachineValue = StatusMachineEnum.SendAckFile_Fail
                        Exit Select
                    End If

                    If UpdateHeadInfo.DeviceID.Equals(FileUpdateTransObj.UniversalID) = False Then
                        '不是通用ID''''''''''''黑白名单判断
                        If UpdateInfo.DID IsNot Nothing Then
                            If UpdateInfo.IDSelectMode = FileUpdateTrans.IDSelecModeEnum.BlackListMode Then
                                '黑名单
                                For dn As Integer = 0 To UpdateInfo.DID.Length - 1 Step 1
                                    If StrComp(UpdateHeadInfo.DeviceID, UpdateInfo.DID(dn), CompareMethod.Text) = 0 Then
                                        '禁止访问的ID
                                        UpdateHeadInfo.Colorr = FileUpdateTrans.BackColorEnum.Red
                                        UpdateHeadInfo.INF = "禁止访问的ID"
                                        RaiseEvent CurrentRequestFileInfoEvent(UpdateHeadInfo, "")
                                        Dim sd() As Byte = FileUpdateTransObj.GenerateAckUpdateData(UpdateHeadInfo, Nothing, 0)
                                        If sd IsNot Nothing Then
                                            Dim sl As UInteger = sd.Length
                                            RaiseEvent OutputDataEvent(sd, sl)
                                            OprResult = "OK"
                                            StatusMachineValue = StatusMachineEnum.Free
                                        Else
                                            OprResult = "应答文件数据__生成应答文件数据失败"
                                            StatusMachineValue = StatusMachineEnum.SendAckFile_Fail
                                        End If
                                        Exit Select
                                    End If
                                Next
                            ElseIf UpdateInfo.IDSelectMode = FileUpdateTrans.IDSelecModeEnum.WhiteListMode Then
                                '白名单
                                Dim allowflag As Boolean = False '不允许
                                For dn As Integer = 0 To UpdateInfo.DID.Length - 1 Step 1
                                    If StrComp(UpdateHeadInfo.DeviceID, UpdateInfo.DID(dn), CompareMethod.Text) = 0 Then
                                        '允许访问的ID
                                        allowflag = True
                                        Exit For
                                    End If
                                Next

                                If allowflag = False Then
                                    '不允许访问的ID
                                    UpdateHeadInfo.Colorr = FileUpdateTrans.BackColorEnum.Red
                                    UpdateHeadInfo.INF = "禁止访问的ID"
                                    RaiseEvent CurrentRequestFileInfoEvent(UpdateHeadInfo, "")
                                    Dim sd() As Byte = FileUpdateTransObj.GenerateAckUpdateData(UpdateHeadInfo, Nothing, 0)
                                    If sd IsNot Nothing Then
                                        Dim sl As UInteger = sd.Length
                                        RaiseEvent OutputDataEvent(sd, sl)
                                        OprResult = "OK"
                                        StatusMachineValue = StatusMachineEnum.Free
                                    Else
                                        OprResult = "应答文件数据__生成应答文件数据失败"
                                        StatusMachineValue = StatusMachineEnum.SendAckFile_Fail
                                    End If
                                    Exit Select
                                End If

                            End If
                        End If
                    End If
                    








                    'OprResult = "应答文件数据__无请求ID信息"
                    'If UpdateHeadInfo.DeviceID.Equals("") = False Then
                    '    '有请求ID信息





                    OprResult = "应答文件数据__无请求帧号信息"
                    If UpdateHeadInfo.FrameNum.Equals("") = False Then

                        Dim packsize As Integer
                        Try
                            packsize = CInt(UpdateHeadInfo.FrameNum)
                            If packsize <= 0 Then
                                '首帧 或 小于0时，刷新资源，其他帧不刷新，可以提高速度
                                RefreshFileInfo() '刷新资源------看是否需要每次都刷新
                            End If
                            OprResult = "OK"
                        Catch ex As Exception
                            OprResult = "应答文件数据__帧号异常"
                        End Try

                        If OprResult.Equals("OK") = True Then
                            If packsize < 0 Then
                                '设置帧包大小
                                packsize = 0 - packsize '转为正数

                                'MsgBox(packsize.ToString)

                                If packsize > FileUpdateTransObj.MaxPackSize Then
                                    '帧包过大
                                    packsize = FileUpdateTransObj.MaxPackSize
                                End If
                                UpdateInfo.DefaultPackSize = packsize.ToString '修改默认帧包大小
                                UpdateHeadInfo.FrameNum = "-" & packsize.ToString '修改应答的内容

                                'MsgBox(UpdateHeadInfo.FrameNum)

                                Dim sd() As Byte = FileUpdateTransObj.GenerateAckUpdateData(UpdateHeadInfo, Nothing, 0)
                                If sd IsNot Nothing Then
                                    Dim sl As UInteger = sd.Length
                                    RaiseEvent OutputDataEvent(sd, sl)
                                Else
                                    OprResult = "应答信息__生成应答文件数据失败"
                                End If
                            Else
                                '正常请求数据
                                OprResult = "应答文件数据__无升级文件信息 或 文件异常"
                                If UpdateFileInfo IsNot Nothing Then
                                    If UpdateFileInfo.Length > 0 Then
                                        '有升级文件
                                        'UpdateHeadInfo---请求的
                                        'UpdateFileInfo---升级资源的

                                        OprResult = "应答文件数据__请求资源不匹配"
                                        For n As Integer = 0 To UpdateFileInfo.Length - 1 Step 1
                                            '遍历升级资源
                                            If StrComp(UpdateFileInfo(n).CheckSum, UpdateHeadInfo.CheckSum, CompareMethod.Text) = 0 And
                                               StrComp(UpdateFileInfo(n).Model, UpdateHeadInfo.Model, CompareMethod.Text) = 0 And
                                               StrComp(UpdateFileInfo(n).ProN, UpdateHeadInfo.ProStr, CompareMethod.Text) = 0 And
                                               StrComp(UpdateFileInfo(n).Type, UpdateHeadInfo.Type, CompareMethod.Text) = 0 And
                                               StrComp(UpdateFileInfo(n).Version, UpdateHeadInfo.Version, CompareMethod.Text) = 0 And
                                               True Then
                                                '找到资源

                                                Dim fn As UInteger
                                                Try
                                                    fn = CUInt(UpdateHeadInfo.FrameNum)

                                                    '获取包字节数
                                                    Dim pnum As Integer = UpdateInfo.DefaultPackSize

                                                    'MsgBox(pnum.ToString)

                                                    Dim fileobj As New MyDll.FileOPR
                                                    Dim ud(pnum - 1) As Byte
                                                    Dim rl As Integer = fileobj.GetFileData(UpdateFileInfo(n).FullFileName, fn * pnum, ud, pnum)
                                                    fileobj.Dispose()


                                                    If rl >= 0 Then
                                                        '获取成功
                                                        '将对端传来的INF 和 Color从事件中输出，再清空!!!
                                                        RaiseEvent CurrentRequestFileInfoEvent(UpdateHeadInfo, UpdateFileInfo(n).FullFileName)
                                                        UpdateHeadInfo.Colorr = FileUpdateTrans.BackColorEnum.White
                                                        UpdateHeadInfo.INF = ""
                                                    ElseIf rl = -3 Then
                                                        '获取帧号位置越界了
                                                        '将对端传来的INF 和 Color从事件中输出，再清空!!!
                                                        RaiseEvent CurrentRequestFileInfoEvent(UpdateHeadInfo, UpdateFileInfo(n).FullFileName)
                                                        UpdateHeadInfo.Colorr = FileUpdateTrans.BackColorEnum.White
                                                        UpdateHeadInfo.INF = ""
                                                        rl = 0
                                                    Else
                                                        '获取失败
                                                        UpdateHeadInfo.Colorr = FileUpdateTrans.BackColorEnum.Red
                                                        UpdateHeadInfo.INF = "获取数据异常!!!"
                                                        '此处优先显示异常内容
                                                        RaiseEvent CurrentRequestFileInfoEvent(UpdateHeadInfo, UpdateFileInfo(n).FullFileName)
                                                        rl = 0
                                                    End If


                                                    Dim sd() As Byte = FileUpdateTransObj.GenerateAckUpdateData(UpdateHeadInfo, ud, rl)
                                                    If sd IsNot Nothing Then
                                                        Dim sl As UInteger = sd.Length
                                                        RaiseEvent OutputDataEvent(sd, sl)
                                                        OprResult = "OK"
                                                    Else
                                                        OprResult = "应答文件数据__生成应答文件数据失败"
                                                    End If


                                                Catch ex As Exception
                                                    OprResult = "应答文件数据__非法帧号"
                                                End Try
                                                Exit For
                                            End If
                                        Next
                                    End If
                                End If
                            End If
                        End If
                    End If
                    'End If
                    ''
                    If OprResult.Equals("OK") = False Then
                        '异常
                        RaiseEvent OperationFailEvent(OprResult)
                    End If
                    StatusMachineValue = StatusMachineEnum.Free






                    '---------------------------------------------------------------------------------------------
                Case StatusMachineEnum.SendAckFile_Fail
                    RaiseEvent OperationFailEvent(OprResult)
                    StatusMachineValue = StatusMachineEnum.Free

                Case Else
                    StatusMachineValue = StatusMachineEnum.Free
            End Select

        End While

    End Sub



    '------------------------------ 其他 ------------------------------------------
    '将 UpdateInfo 刷新到 UpdateFileInfo()
    Private Sub RefreshFileInfo()
        If UpdateInfo.FFN IsNot Nothing And UpdateInfo.DefaultPackSize.Equals("") = False Then
            If UpdateInfo.FFN.Length > 0 Then

                Dim ufi(UpdateInfo.FFN.Length - 1) As UpdateFileInfType
                Dim okf(UpdateInfo.FFN.Length - 1) As Boolean
                Dim oknum As UInteger = 0
                For n As Integer = 0 To UpdateInfo.FFN.Length - 1 Step 1
                    okf(n) = GetFileInf(UpdateInfo.FFN(n), ufi(n))
                    If okf(n) = True Then
                        oknum += 1
                    End If
                Next
                '
                If oknum > 0 Then
                    ReDim UpdateFileInfo(oknum - 1)
                    Dim sintex As UInteger = 0
                    For n As Integer = 0 To okf.Length - 1 Step 1
                        If okf(n) = True Then
                            UpdateFileInfo(sintex) = ufi(n)
                            sintex += 1
                        End If
                    Next
                    '
                    If oknum <> UpdateInfo.FFN.Length Then
                        '存在非法文件，更新(删除非法)
                        ReDim UpdateInfo.FFN(UpdateFileInfo.Length - 1)
                        For n As Integer = 0 To UpdateFileInfo.Length - 1 Step 1
                            UpdateInfo.FFN(n) = UpdateFileInfo(n).FullFileName
                        Next
                    End If
                Else
                    UpdateFileInfo = Nothing
                    UpdateInfo.FFN = Nothing
                End If
            Else
                UpdateFileInfo = Nothing
                UpdateInfo.FFN = Nothing
            End If
        Else
            UpdateFileInfo = Nothing
            UpdateInfo.FFN = Nothing
        End If
    End Sub

    Private Function GetFileInf(ByVal ffn As String, ByRef fi As UpdateFileInfType) As Boolean
        GetFileInf = False
        If System.IO.File.Exists(ffn) = True Then
            '文件存在
            Dim fobj As New MyDll.FileOPR
            Dim fsize As Long = fobj.GetFileSize(ffn)
            If fsize > 48 Then
                Dim file48byte(47) As Byte
                fi.FullFileName = ffn '保存全文件名
                fi.FileSize = fsize.ToString '保存文件字节数
                fobj.GetFileData(ffn, file48byte, 48)

                '此处需要对48个字节进行校验，看看是不是合法的
                Dim checksum As Integer = file48byte(47) * 256 + file48byte(46)
                Dim sumnum As Integer = 0
                For n As Integer = 0 To 45 Step 1
                    sumnum += file48byte(n)
                Next
                If sumnum <> checksum Then
                    '校验不通过
                    fobj.Dispose()
                    Exit Function
                End If


                '提取型号
                Dim model_end As Integer = -1
                Dim version_end As Integer = -1
                For n As Integer = 16 To 31 Step 1
                    If file48byte(n) = &H0 Then
                        If model_end = -1 Then
                            model_end = n
                        Else
                            version_end = n
                            Exit For
                        End If
                    End If
                Next
                Dim othobj As New MyDll.OtherFUN
                Dim zl As Integer

                fi.Model = ""
                zl = (model_end - 15) - 1
                If zl > 1 Then
                    fi.Model = othobj.ByteToString_936(file48byte, 16, zl) '提取型号
                End If

                fi.Version = ""
                zl = (version_end - model_end) - 1
                If zl > 1 Then
                    fi.Version = othobj.ByteToString_936(file48byte, model_end + 1, zl) '提取版本号
                End If


                '提取校验码
                Dim checksumdata(3) As Byte
                fobj.GetFileData(ffn, fsize - 4, checksumdata, 4) '读取倒数4个字节
                Dim longtemp As Long = ((checksumdata(3) * 256 + checksumdata(2)) * 256 + checksumdata(1)) * 256 + checksumdata(0)
                fi.CheckSum = longtemp.ToString '提取校验码

                fi.ProN = othobj.ByteToString_936(file48byte, 32, 4) '提取项目号

                fi.Type = file48byte(36).ToString

                othobj.Dispose()
                GetFileInf = True
            End If
            fobj.Dispose()
        End If
    End Function

    Private Sub SelfReset()
        StatusMachineValue = StatusMachineEnum.Free
        StatusMachineThreadObj_Dispose()
        FileUpdateTransObj_Dispose()
        FileObj_Dispose()
        StatusMachineMutex = Nothing
        'RequestFileInfo = Nothing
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
