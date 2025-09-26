Public Class RemotePara_ATCmdDecode
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 远程参数操作协议编码解码
    ' 【1】、提供两种解码接口：
    '        从InData接口送入数据，则是使用内部缓存，会触发相关事件，返回接收的字节数，处理过程中无效数据会从缓存中直接删除
    '        从ProtocolDecode送入数据，则不使用内部缓存，同样会触发相关事件，返回字节数使用情况
    ' 
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------    
    Public Structure RemotePara_ATCmdDecode_ConfigInf
        'Dim UserInterBuffer As Boolean '使用内部缓存标志
        Dim InterBufferMaxSize As UInteger '缓存最大字节数
        Dim DeadDataSecNum As UInteger '呆数据秒数
    End Structure
    Public Event RequestAllParaEvent(ByVal ids As String) '请求所有参数事件【后端】
    Public Event RequestAdvanceAllParaEvent(ByVal ids As String) '请求高级所有参数事件【后端】
    Public Event RequestFactoryAllParaEvent(ByVal ids As String) '请求工厂所有参数事件【后端】
    Public Event RequestVersionAllParaEvent(ByVal ids As String) '请求版本所有参数事件【后端】
    Public Event OutRequestParaAckEvent(ByVal json As String) '输出请求参数应答事件【前端】
    Public ATCmd_GetAllParaCmd As String = "AT+GetAllPara"
    Public ATCmd_AdvanceGetAllPara As String = "AT+AdvanceGetAllPara"
    Public ATCmd_FactoryGetAllPara As String = "AT+FactoryGetAllPara"
    Public ATCmd_VersionGetAllPara As String = "AT+VersionGetAllPara"
    Public ATCmd_AckGetParaCmd As String = "AT+AckAllPara"
    '
    Public Event RequestSetParaCmdEvent(ByVal ids As String, ByVal setpara As ParaTabPage_Base.SetParaType) '【后端】
    Public Event OutRequestSetParaAckEvent(ByVal json As String) '输出请求设置参数应答事件【前端】
    Public ATCmd_SetParaCmd As String = "AT+SetPara"
    Public ATCmd_AckSetParaCmd As String = "AT+AckPara"
    '
    Public Event RequestDefaultParaCmdEvent(ByVal ids As String, ByVal tname As String) '【后端】
    Public Event OutRequestDefaultParaAckEvent(ByVal json As String) '输出请求恢复出厂值参数应答事件【前端】
    Public ATCmd_DefaultParaCmd As String = "AT+ReloadFactoryPara"
    Public ATCmd_AckDefaultParaCmd As String = "AT+AckReloadFactoryPara"
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    'Private DIDL As Integer = 12 '设备序列号字节数

    ''回调函数，如果异常，则返回小于0，正常执行，则返回dl
    'Private Delegate Function Callback(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
    'Private Structure CmdListType
    '    Dim CmdStr As String
    '    Dim CmdByte() As Byte
    '    Dim BackByteNum As Integer '后续字节数（0:无数据 大于0:已知字节数 小于0:未知字节数)
    '    Dim CallBackSub As Callback '回调函数
    'End Structure
    Private CmdDecoder As CommandDecoding = Nothing
    '以下命令表中的命令串，需要保证每条命令中的唯一性
    Private CmdList() As CommandDecoding.CmdListType = {
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetAllParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_GetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AdvanceGetAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AdvanceGetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_FactoryGetAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_FactoryGetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_VersionGetAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_VersionGetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_SetParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_SetPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_DefaultParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_ReloadFactoryPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckGetParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckDefaultParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckReloadFactoryPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckSetParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckPara}
    }
    '-----------
    Private ReceBuffer As MyDll.BufferOPR = Nothing
    Private DecodeThread As System.Threading.Thread = Nothing
    Private ReceDeadDataMonitSec As Integer '呆数据监控秒数
    Private ReceBufferMaxSize As UInteger '接收缓存最大字节数
    Private ReceDeadDataSecondNum As UInteger '呆数据最大秒数
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    '构造函数
    Public Sub New(ByVal cnf As RemotePara_ATCmdDecode_ConfigInf)
        '命令预处理
        Dim othobj As New MyDll.OtherFUN
        For ci As Integer = 0 To CmdList.Length - 1 Step 1
            Dim sd() As Byte = othobj.StringToByte_936(CmdList(ci).CmdStr)
            ReDim CmdList(ci).CmdByte(sd.Length - 1)
            For n As Integer = 0 To sd.Length - 1 Step 1
                CmdList(ci).CmdByte(n) = sd(n)
            Next
        Next
        othobj.Dispose()
        '实例化命令解码模块
        CmdDecoder_Init(CmdList)

        'If cnf.UserInterBuffer = True Then
        ReceBufferMaxSize = cnf.InterBufferMaxSize
        ReceDeadDataSecondNum = cnf.DeadDataSecNum
        DecodeThread_InitAndStart()
        'End If
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 输入数据接口
    ''' </summary>
    ''' <param name="dp"></param>
    ''' <param name="offset"></param>
    ''' <param name="dl"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function InData(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As UInteger
        InData = 0
        If ReceBuffer IsNot Nothing Then
            InData = ReceBuffer.BufferWrite(dp, offset, dl)
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '------------------- 回调函数相关 ---------------------------------
    Private Function AT_GetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_GetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        'If cvs.Length = DIDL Then
        RaiseEvent RequestAllParaEvent(cvs)
        AT_GetAllPara = dl
        'End If
    End Function

    Private Function AT_AdvanceGetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AdvanceGetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        'If cvs.Length = DIDL Then
        RaiseEvent RequestAdvanceAllParaEvent(cvs)
        AT_AdvanceGetAllPara = dl
        'End If
    End Function

    Private Function AT_FactoryGetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_FactoryGetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        'If cvs.Length = DIDL Then
        RaiseEvent RequestFactoryAllParaEvent(cvs)
        AT_FactoryGetAllPara = dl
        'End If
    End Function

    Private Function AT_VersionGetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_VersionGetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        'If cvs.Length = DIDL Then
        RaiseEvent RequestVersionAllParaEvent(cvs)
        AT_VersionGetAllPara = dl
        'End If
    End Function

    Private Function AT_SetPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_SetPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        '寻找设置串起始格式，找到第一个含有这5个字符的即为起始 {"0":
        Dim DeviceIDLength As Integer = cvs.IndexOf("{""0"":")
        If DeviceIDLength > 0 Then
            Dim result As Boolean = False
            Dim setp As ParaTabPage_Base.SetParaType = OutSetParaData(Mid(cvs, DeviceIDLength + 1, cvs.Length - DeviceIDLength), result)
            If result = True Then
                RaiseEvent RequestSetParaCmdEvent(Mid(cvs, 1, DeviceIDLength), setp)
            End If
            AT_SetPara = dl
        End If
        ''If cvs.Length > DIDL Then
        'Dim result As Boolean = False
        'Dim setp As ParaTabPage_Base.SetParaType = OutSetParaData(Mid(cvs, DIDL + 1, cvs.Length - DIDL), result)
        'If result = True Then
        '    RaiseEvent RequestSetParaCmdEvent(Mid(cvs, 1, DIDL), setp)
        'End If
        'AT_SetPara = dl
        ''End If
    End Function

    Private Function AT_ReloadFactoryPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_ReloadFactoryPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        '寻找设置串起始格式，找到第一个含有这5个字符的即为起始 {"0":
        Dim DeviceIDLength As Integer = cvs.IndexOf("{""0"":")
        If DeviceIDLength > 0 Then
            Dim tname As String = OutDefaultTableName(Mid(cvs, DeviceIDLength + 1, cvs.Length - DeviceIDLength))
            If StrComp(tname, "", CompareMethod.Text) <> 0 Then
                RaiseEvent RequestDefaultParaCmdEvent(Mid(cvs, 1, DeviceIDLength), tname)
            End If
            AT_ReloadFactoryPara = dl
        End If
        'If cvs.Length > DIDL Then
        'Dim tname As String = OutDefaultTableName(Mid(cvs, DIDL + 1, cvs.Length - DIDL))
        'If StrComp(tname, "", CompareMethod.Text) <> 0 Then
        '    RaiseEvent RequestDefaultParaCmdEvent(Mid(cvs, 1, DIDL), tname)
        'End If
        'AT_ReloadFactoryPara = dl
        'End If
    End Function

    Private Function AT_AckAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        '输出Json所有参数串
        RaiseEvent OutRequestParaAckEvent(cvs)
        AT_AckAllPara = dl
    End Function

    Private Function AT_AckReloadFactoryPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckReloadFactoryPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        '输出Json所有参数串
        RaiseEvent OutRequestDefaultParaAckEvent(cvs)
        AT_AckReloadFactoryPara = dl
    End Function

    Private Function AT_AckPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        '输出Json所有参数串
        RaiseEvent OutRequestSetParaAckEvent(cvs)
        AT_AckPara = dl
    End Function

    '------------------------------ Json解码相关 ----------------------------
    '输出恢复出厂值的 表名
    Private Function OutDefaultTableName(ByVal jsonstr As String) As String
        OutDefaultTableName = ""

        Dim jsopr As New JsonOPR
        Dim obj As Object = jsopr.Decoder(jsonstr)
        jsopr.Dispose()

        If obj Is Nothing Then
            'MsgBox("Json格式非法")
            Exit Function
        End If

        Dim str As String
        Dim tTabName As String

        Try
            If obj.count = 1 Then
                str = obj("0").ToString
                If obj("0").count = 1 Then
                    tTabName = obj("0")(ParaTabPage_Base.参数表关键字类型.TabName.ToString).ToString
                    OutDefaultTableName = tTabName
                End If
            End If
        Catch ex As Exception
        End Try
    End Function

    '输出设置参数命令的 设置数据信息
    Private Function OutSetParaData(ByVal jsonstr As String, ByRef result As Boolean) As ParaTabPage_Base.SetParaType
        OutSetParaData = Nothing
        result = False
        Dim jsopr As New JsonOPR
        Dim obj As Object = jsopr.Decoder(jsonstr)
        jsopr.Dispose()

        If obj Is Nothing Then
            'MsgBox("Json格式非法")
            Exit Function
        End If


        Dim str As String
        Dim tTabName As String
        Dim tTabContent As String

        Try
            If obj.count = 1 Then
                str = obj("0").ToString
                tTabName = obj("0")(ParaTabPage_Base.参数表关键字类型.TabName.ToString).ToString
                tTabContent = obj("0")(ParaTabPage_Base.参数表关键字类型.TabContent.ToString).ToString
                Dim pn As Integer = obj("0")(ParaTabPage_Base.参数表关键字类型.TabContent.ToString).count
                If pn > 0 Then
                    Dim setp As ParaTabPage_Base.SetParaType
                    setp.TableName = tTabName
                    ReDim setp.ParaName(pn - 1)
                    ReDim setp.ParaValue(pn - 1)
                    ReDim setp.AddInf(pn - 1)

                    For intex As Integer = 0 To pn - 1 Step 1
                        setp.ParaName(intex) = obj("0")(ParaTabPage_Base.参数表关键字类型.TabContent.ToString).item(intex)(ParaTabPage_Base.参数属性关键字类型.ParaName.ToString).ToString
                        setp.ParaValue(intex) = obj("0")(ParaTabPage_Base.参数表关键字类型.TabContent.ToString).item(intex)(ParaTabPage_Base.参数属性关键字类型.ParaValue.ToString).ToString
                        setp.AddInf(intex) = obj("0")(ParaTabPage_Base.参数表关键字类型.TabContent.ToString).item(intex)(ParaTabPage_Base.参数属性关键字类型.AddInfo.ToString).ToString
                    Next

                    OutSetParaData = setp
                    result = True
                    Exit Function

                End If
            End If
        Catch ex As Exception
        End Try

    End Function






    '------------------------- ReceBuffer相关 ----------------------
    Private Sub ReceBuffer_Init()
        ReceBuffer_Dispose()
        ReceBuffer = New MyDll.BufferOPR(ReceBufferMaxSize)
        ReceBuffer.BufferReset()
    End Sub

    Private Sub ReceBuffer_Dispose()
        If ReceBuffer IsNot Nothing Then
            ReceBuffer.Dispose()
        End If
        ReceBuffer = Nothing
    End Sub

    '------------------------- DecodeThread相关 --------------------
    Private Sub DecodeThread_InitAndStart()
        DecodeThread_Dispose()
        DecodeThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf DecodeThread_Method)) '实例化线程对象
        DecodeThread.IsBackground = True '线程后台运行
        DecodeThread.Start() '启动线程
    End Sub

    Private Sub DecodeThread_Dispose()
        If DecodeThread IsNot Nothing Then
            If DecodeThread.IsAlive = True Then
                DecodeThread.Abort()
            End If
        End If
        DecodeThread = Nothing
    End Sub

    Private Sub DecodeThread_Method()
        Dim cmddata(ReceBufferMaxSize) As Byte
        Dim rn As Integer
        ReceDeadDataMonitSec = -1
        Dim ByteNumTemp, ByteNum As Integer  'UDP有效字节数暂存
        Dim sleepflag As Boolean '循环休眠标志
        Dim bufferfullflag As Boolean = False '缓存满标志

        ReceBuffer_Init()

        While True
            Threading.Thread.Sleep(1)
            sleepflag = True

            rn = ReceBuffer.BufferRead(False, cmddata, cmddata.Length) '预读
            ByteNumTemp = rn
            If rn > 1 Then
                '有读到数据
                bufferfullflag = False
                If rn = cmddata.Length Then
                    '缓存已满了
                    bufferfullflag = True
                End If

                rn = CmdDecoder.ProtocolDecode(cmddata, rn)

                If bufferfullflag = True And rn = 0 Then
                    '缓存满，但是又处理不了
                    rn = -1
                End If

                If rn < 0 Then
                    '未能识别数据
                    rn = (0 - rn)
                End If

                If rn > 0 Then
                    '已处理的字节数
                    'MsgBox(rn.ToString)
                    ReceBuffer.BufferReadPM(rn)
                    sleepflag = False
                End If
            End If
            '呆数据超时判断
            If ByteNum <> ByteNumTemp Then
                ByteNum = ByteNumTemp
                '计时清0
                If ByteNum > 0 Then
                    '启动定时器
                    ReceDeadDataMonitSec = 0
                Else
                    '关闭定时器
                    ReceDeadDataMonitSec = -1
                End If
            End If


            If sleepflag = True Then
                Dim sennum As Integer = ReceDeadDataSecondNum
                '休眠
                Threading.Thread.Sleep(1000)
                '判断呆数据
                If ReceDeadDataMonitSec >= 0 Then
                    ReceDeadDataMonitSec += 1
                    If ReceDeadDataMonitSec >= sennum Then
                        '清UDP接收缓存
                        If ReceBuffer IsNot Nothing Then
                            ReceBuffer.BufferReset()
                        End If
                    End If
                End If
            End If

        End While

    End Sub

    '----------------------------------- CmdDecoder相关 -----------------------------------
    Private Sub CmdDecoder_Init(ByVal cl() As CommandDecoding.CmdListType)
        CmdDecoder_Dispose()
        CmdDecoder = New CommandDecoding(cl)
    End Sub

    Private Sub CmdDecoder_Dispose()
        If CmdDecoder IsNot Nothing Then
            CmdDecoder.Dispose()
        End If
        CmdDecoder = Nothing
    End Sub




    Private Sub SelfReset()
        DecodeThread_Dispose()
        ReceBuffer_Dispose()
        CmdDecoder_Dispose()
        CmdList = Nothing
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                SelfReset()
            End If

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
