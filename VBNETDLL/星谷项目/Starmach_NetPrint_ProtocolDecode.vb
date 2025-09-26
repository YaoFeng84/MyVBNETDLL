Public Class Starmach_NetPrint_ProtocolDecode
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    ' 【1】、提供两种解码接口：
    '        从InData接口送入数据，则是使用内部缓存，会触发相关事件，返回接收的字节数，处理过程中无效数据会从缓存中直接删除
    '        从ProtocolDecode送入数据，则不使用内部缓存，同样会触发相关事件，返回字节数使用情况
    ' 【2】、接收缓存满，但又处理不了----------------处理方案：取1个字节为未识别数据输出
    ' 【3】、呆数据超时------------------------------处理方案：取1个字节为未识别数据输出
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Structure Protocol_ConfigInf
        'Dim UserInterBuffer As Boolean '使用内部缓存标志
        Dim InterBufferMaxSize As UInteger '缓存最大字节数
        Dim DeadDataSecNum As UInteger '呆数据秒数
    End Structure

    '---------- 以下是助手端事件 -------------------------
    Public Event AckTestEvent() '收到应答测试事件
    Public Event AckResetEvent(ByVal ids As String) '收到应答复位事件
    Public Event HeartEvent(ByVal heartinf As HeartInfType) '收到心跳包事件
    Public Event RequestUpdateInfEvent() '请求升级信息事件
    Public Event RequestUpdateDataEvent(ByVal udd As UpdateHeadType) '请求升级数据事件

    '---------- 以下是打印机端事件 -----------------------
    Public Event NoIdentDataEvent(ByVal dp() As Byte, ByRef dl As UInteger) '产生无法识别的数据
    Public Event RequestTestEvent() '请求测试事件

    Public Event ReceUpdateInfEvent(ByVal uid As UpdateInfType) '收到更新信息事件
    Public Event ReceUpdateDataHeadEvent(ByVal udd As UpdateHeadType) '收到升级数据头事件
    Public Event ReceUpdateDataEvent(ByVal dp() As Byte, ByRef dl As UInteger) '收到升级数据事件

    Public Event RequestHeartEvent(ByVal ids As String, ByVal framestr As String)
    Public Event RequestHeartEventA()
    Public Event RequestResetEvent(ByVal ids As String) '请求复位事件


    Public Structure HeartInfType '心跳包信息类型
        Dim ID As String
        Dim Model As String
        Dim Type As String
        Dim Statu As String
        Dim IP As String
        Dim Port As String
        Dim FrameNo As String
    End Structure

    Public Structure UpdateInfType '升级信息类型
        Dim ServerIP As String
        Dim ServerPort As String
        Dim IDSelectMode As String
        Dim ProStr() As String
        Dim Model() As String
        Dim Type() As String
        Dim CheckSum() As String
        Dim Size() As String
        Dim PackNum() As String
        Dim DeviceID() As String
        Dim Version() As String
    End Structure

    Public Structure UpdateHeadType '升级头类型
        Dim ProStr As String
        Dim Model As String
        Dim Type As String
        Dim CheckSum As String
        Dim FrameNum As String
        Dim DeviceID As String
        Dim Color As String
        Dim INF As String
        Dim Size As String
        Dim Version As String
    End Structure


    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private Enum UpdatePackKeyType
        UpdateInf
        ServerIP
        ServerPort
        FileInf
        ProStr
        Model
        Type
        CheckSum
        Version
        IDSelectMode
        Size
        PackNum
        DeviceID
        ID
        UpdateData
        Status
        FrameNum
        Color
        INF
        End_Nothing
    End Enum

    Private Enum HeartPackKeyType
        Heart
        ID
        Model
        Type
        Statu
        IP
        Port
        FrameNo
        End_Nothing
    End Enum

    Private DIDL As Integer = 12 '设备序列号字节数

    '************** AT命令 *****************************
    '设备心跳包指令相关
    Public ATCmd_HeartCmd As String = "AT+Heart"
    Public ATCmd_GetHeartCmd As String = "AT+GetHeart"

    '参数获取指令相关
    Public ATCmd_GetAllParaCmd As String = "AT+GetAllPara"
    Public ATCmd_AdvanceGetAllPara As String = "AT+AdvanceGetAllPara"
    Public ATCmd_FactoryGetAllPara As String = "AT+FactoryGetAllPara"
    Public ATCmd_VersionGetAllPara As String = "AT+VersionGetAllPara"
    Public ATCmd_AckAllPara As String = "AT+AckAllPara"
    '参数设置指令相关
    Public ATCmd_SetParaCmd As String = "AT+SetPara"
    Public ATCmd_AckSetParaCmd As String = "AT+AckPara"
    '参数恢复出厂指令相关
    Public ATCmd_DefaultParaCmd As String = "AT+ReloadFactoryPara"
    Public ATCmd_AckDefaultParaCmd As String = "AT+AckReloadFactoryPara"

    '复位指令相关
    Public ATCmd_ResetCmd As String = "AT+Reset"
    Public ATCmd_AckResetCmd As String = "AT+AckReset"
    '升级指令相关
    Public ATCmd_UpdateInfCmd As String = "AT+UpdateInf"
    Public ATCmd_GetUpdateDataCmd As String = "AT+GetUpdateData"
    Public ATCmd_AckUpdateDataCmd As String = "AT+AckUpdateData"
    Public ATCmd_GetUpdateInfCmd As String = "AT+GetUpdateInf"
    '测试指令相关
    Public ATCmd_TestCmd As String = "AT+Test"
    Public ATCmd_AckTestCmd As String = "AT+AckTest"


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
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_TestCmd + vbCrLf, .BackByteNum = 0, .CallBackSub = AddressOf AT_Test},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_ResetCmd + "=", .BackByteNum = (DIDL + 2), .CallBackSub = AddressOf AT_Reset},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetHeartCmd + "=", .BackByteNum = (DIDL + 6), .CallBackSub = AddressOf AT_GetHeartID},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetHeartCmd + vbCrLf, .BackByteNum = 0, .CallBackSub = AddressOf AT_GetHeart},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetAllParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_GetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AdvanceGetAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AdvanceGetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_FactoryGetAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_FactoryGetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_VersionGetAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_VersionGetAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_SetParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_SetPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_DefaultParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_ReloadFactoryPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckAllPara + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckAllPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckDefaultParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckReloadFactoryPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckSetParaCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckPara},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_UpdateInfCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_UpdateInf},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckUpdateDataCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckUpdateData},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckTestCmd + vbCrLf, .BackByteNum = 0, .CallBackSub = AddressOf AT_AckTest},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckResetCmd + "=", .BackByteNum = (DIDL + 2), .CallBackSub = AddressOf AT_AckReset},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_HeartCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_Heart},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetUpdateInfCmd + vbCrLf, .BackByteNum = 0, .CallBackSub = AddressOf AT_GetUpdateInf},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetUpdateDataCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_GetUpdateData}
    }


    Private ReceBuffer As MyDll.BufferOPR = Nothing
    Private DecodeThread As System.Threading.Thread = Nothing
    Private ReceDeadDataMonitSec As Integer '呆数据秒数
    Private ReceBufferMaxSize As UInteger = 0 '接收缓存最大字节数
    Private ReceDeadDataSecondNum As UInteger = 0 '呆数据最大秒数
    '
    Private UpdateByteNum As UInteger = 0 '升级数据字节数
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New(ByVal cnf As Protocol_ConfigInf)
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
    ''' 输入数据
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

    ''' <summary>
    ''' 输出接收缓存里未处理的字节数
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function OutReceBufferUserByteSize() As UInteger
        OutReceBufferUserByteSize = 0
        If ReceBuffer IsNot Nothing Then
            OutReceBufferUserByteSize = ReceBuffer.BufferUserByteSize()
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    ' ''' <summary>
    ' ''' 协议解码
    ' ''' </summary>
    ' ''' <param name="cd">待解码数组</param>
    ' ''' <param name="cl">待解码字节数</param>
    ' ''' <returns>大于0表示已解码字节数 小于0表示未能识别的字节数 等于0等待更多数据</returns>
    'Private Function ProtocolDecode(ByVal cd() As Byte, ByVal cl As UInteger) As Integer

    '    ProtocolDecode = 0
    '    If cl <= 0 Then
    '        Exit Function
    '    End If

    '    '遍历每个字节
    '    For di As UInteger = 0 To cl - 1 Step 1
    '        '每个字节
    '        For ci As UInteger = 0 To CmdList.Length - 1 Step 1
    '            '和每条命令 的第0个字节比较
    '            If cd(di) = CmdList(ci).CmdByte(0) Then
    '                '找到第1个字节相同
    '                If di > 0 Then
    '                    '先去除未能识别的字节数
    '                    ProtocolDecode = (0 - di)
    '                    Exit Function
    '                Else
    '                    'di等于0----开始命令适配
    '                    Dim adapteresult As Integer = CmdAdapteResult(cd, cl, ci)
    '                    If adapteresult >= 0 Then
    '                        '已适配字节数 或 需要更多字节数
    '                        ProtocolDecode = adapteresult
    '                        Exit Function
    '                    End If
    '                End If
    '            End If
    '        Next
    '    Next
    '    '遍历每个字节都不适配
    '    ProtocolDecode = (0 - cl)

    'End Function

    ''命令适配结果(小于0:不适配，等于0:待更多数据，大于0:已适配的字节数)
    'Private Function CmdAdapteResult(ByVal cd() As Byte, ByVal cl As UInteger, ByVal cmdintex As UInteger) As Integer
    '    CmdAdapteResult = 0
    '    If cl > 0 Then
    '        '确定比较字节数
    '        Dim cn As UInteger = CmdList(cmdintex).CmdByte.Length '比较字节数
    '        If cl < cn Then
    '            cn = cl
    '        End If
    '        '开始比较命令字节
    '        For n As Integer = 0 To cn - 1 Step 1
    '            If cd(n) <> CmdList(cmdintex).CmdByte(n) Then
    '                '不适配
    '                CmdAdapteResult = -1
    '                Exit Function
    '            End If
    '        Next
    '        '都适配-----看看是否适配了完整命令
    '        If cn < CmdList(cmdintex).CmdByte.Length Then
    '            '非完整命令适配，需要更多的数据
    '            Exit Function
    '        Else
    '            '完整命令适配
    '            Dim allsize As UInteger = CmdList(cmdintex).CmdByte.Length
    '            '完整命令适配-----看看是否有后续数据
    '            If CmdList(cmdintex).BackByteNum > 0 Then
    '                '有后续-------判断数据是否够
    '                allsize += CmdList(cmdintex).BackByteNum
    '                If cl < allsize Then
    '                    '后续数据不够，需要更多的数据
    '                    Exit Function
    '                End If
    '            ElseIf CmdList(cmdintex).BackByteNum < 0 Then
    '                '后续长度不定---找0d 和 0a
    '                If cl <= (CmdList(cmdintex).CmdByte.Length + 1) Then
    '                    '需要更多的数据
    '                    Exit Function
    '                End If
    '                '寻找0d 和 0a
    '                Dim findflag As Boolean = False '未找到
    '                For n As Integer = CmdList(cmdintex).CmdByte.Length To cl - 2 Step 1
    '                    If cd(n) = &HD And cd(n + 1) = &HA Then
    '                        '找到0d0a
    '                        allsize = n + 2
    '                        findflag = True
    '                        Exit For
    '                    End If
    '                Next
    '                If findflag = False Then
    '                    '未找到,需要更多的数据
    '                    Exit Function
    '                End If
    '            End If
    '            '命令和数据完整
    '            'CmdAdapteResult = allsize
    '            CmdAdapteResult = CmdList(cmdintex).CallBackSub(cd, allsize)
    '        End If

    '    End If
    'End Function

    ''获取等号到回车之间的字符串(异常返回空，正常返回字符串)
    'Private Function GetCmdValueStr(ByVal dp() As Byte, ByVal dl As UInteger) As String
    '    GetCmdValueStr = ""
    '    '最后两个字节都是0d 和 0a  且 中间的数值不可小于0x20(中间是字符串，不会出现小于)
    '    If dl <= 2 Then
    '        '------异常
    '        'MsgBox("E1")
    '        Exit Function
    '    End If

    '    If dp(dl - 2) <> &HD Or dp(dl - 1) <> &HA Then
    '        '最后两个不是0d 0a------异常
    '        'MsgBox("E2")
    '        Exit Function
    '    End If


    '    Dim denghaoascii As Byte = Asc("=")
    '    Dim denghaointex As Integer = -1 '等号索引号

    '    For n As Integer = 0 To dl - 3 Step 1
    '        If dp(n) = denghaoascii Then
    '            denghaointex = n
    '            'Exit For
    '        ElseIf dp(n) < &H20 Then
    '            '小于空格------异常
    '            'MsgBox("E3---" & Hex(dp(n)))
    '            Exit Function
    '        End If
    '    Next

    '    If denghaointex > 0 Then
    '        '有找到等号
    '        Dim zn As Integer = dl - 2 - denghaointex - 1 '获取待转换字节数
    '        If zn > 0 Then
    '            Dim OtherOprObj As New MyDll.OtherFUN
    '            GetCmdValueStr = OtherOprObj.ByteToString_936(dp, denghaointex + 1, zn)
    '            OtherOprObj.Dispose()
    '        Else
    '            'MsgBox("E4")
    '        End If
    '    Else
    '        'MsgBox("E5")
    '    End If
    'End Function

    '--------------------- 打印机端回调函数 ----------------------------------
    Private Function AT_Test(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        RaiseEvent RequestTestEvent()
        AT_Test = dl
    End Function

    Private Function AT_Reset(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_Reset = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        'MsgBox(cvs.Length.ToString)
        If cvs.Length = DIDL Then
            RaiseEvent RequestResetEvent(cvs)
            AT_Reset = dl
        End If
    End Function

    Private Function AT_GetHeartID(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_GetHeartID = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        If cvs.Length = DIDL + 4 Then
            RaiseEvent RequestHeartEvent(Mid(cvs, 1, DIDL), Mid(cvs, DIDL + 1, 4))
            AT_GetHeartID = dl
        End If
    End Function

    Private Function AT_GetHeart(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        RaiseEvent RequestHeartEventA()
        AT_GetHeart = dl
    End Function

    '升级信息处理
    Private Function AT_UpdateInf(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_UpdateInf = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json升级信息串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        Dim uif As UpdateInfType = Nothing
        If ProcessUpdateInfPack(cvs, uif) = True Then
            RaiseEvent ReceUpdateInfEvent(uif)
        End If

        AT_UpdateInf = dl
    End Function

    '应答升级数据处理
    Private Function AT_AckUpdateData(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckUpdateData = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json升级信息串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        Dim uid As UpdateHeadType = Nothing
        If ProcessUpdateHeadPack(cvs, uid) = True Then
            RaiseEvent ReceUpdateDataHeadEvent(uid)
            '后续要接收指定个字节数
            UpdateByteNum = CUInt(uid.Size)
        End If

        AT_AckUpdateData = dl
    End Function

    '---------------------- 助手端回调函数 ---------------------------
    Private Function AT_AckTest(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        RaiseEvent AckTestEvent()
        AT_AckTest = dl
    End Function

    Private Function AT_AckReset(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckReset = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        'MsgBox(cvs.Length.ToString)
        If cvs.Length = DIDL Then
            RaiseEvent AckResetEvent(cvs)
            AT_AckReset = dl
        End If
    End Function

    Private Function AT_Heart(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_Heart = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json心跳包数据串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        Dim hpi As HeartInfType = Nothing
        If ProcessHeartDataPack(cvs, hpi) = True Then
            RaiseEvent HeartEvent(hpi)
            AT_Heart = dl
        End If
    End Function

    Private Function AT_GetUpdateInf(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        RaiseEvent RequestUpdateInfEvent()
        AT_GetUpdateInf = dl
    End Function

    '请求升级数据处理
    Private Function AT_GetUpdateData(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_GetUpdateData = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json升级信息串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        Dim uif As UpdateHeadType = Nothing
        If ProcessUpdateHeadPack(cvs, uif) = True Then
            RaiseEvent RequestUpdateDataEvent(uif)
        End If
        AT_GetUpdateData = dl
    End Function

    '---------防止被识别为非法数据------只识别不处理(不是本类的任务)
    Private Function AT_GetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_GetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_GetAllPara = dl
    End Function

    Private Function AT_AdvanceGetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AdvanceGetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_AdvanceGetAllPara = dl
    End Function

    Private Function AT_FactoryGetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_FactoryGetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_FactoryGetAllPara = dl
    End Function

    Private Function AT_VersionGetAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_VersionGetAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_VersionGetAllPara = dl
    End Function

    Private Function AT_SetPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_SetPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_SetPara = dl
    End Function

    Private Function AT_ReloadFactoryPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_ReloadFactoryPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_ReloadFactoryPara = dl
    End Function

    Private Function AT_AckAllPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckAllPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_AckAllPara = dl
    End Function

    Private Function AT_AckReloadFactoryPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckReloadFactoryPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_AckReloadFactoryPara = dl
    End Function

    Private Function AT_AckPara(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        AT_AckPara = -1
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=")
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If
        AT_AckPara = dl
    End Function


    '------------------------------------ Json字符串处理相关 -----------------------------------------
    '处理升级头包
    Private Function ProcessUpdateHeadPack(ByVal jsonstr As String, ByRef ufp As UpdateHeadType) As Boolean
        Dim result As Boolean = False

        Dim jsopr As New MyDll.JsonOPR
        Dim obj As Object = jsopr.Decoder(jsonstr)
        jsopr.Dispose()

        If obj Is Nothing Then
            'MsgBox("Json格式非法")
            ProcessUpdateHeadPack = False
            Exit Function
        End If


        Dim str As String


        Try
            If obj.count = 1 Then
                str = obj(UpdatePackKeyType.UpdateData.ToString).ToString 'UpdateData信息
                'MsgBox(str)
                ufp.ProStr = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.ProStr.ToString).ToString
                'MsgBox(ufp.ProStr)
                ufp.Model = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Model.ToString).ToString
                'MsgBox(ufp.Model)
                ufp.Type = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Type.ToString).ToString
                'MsgBox(ufp.Type)
                ufp.CheckSum = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.CheckSum.ToString).ToString
                ufp.Version = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Version.ToString).ToString
                'MsgBox(ufp.CheckSum)
                ufp.FrameNum = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.FrameNum.ToString).ToString
                ufp.DeviceID = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.DeviceID.ToString).ToString
                ufp.Size = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Size.ToString).ToString
                ufp.Color = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Status.ToString)(UpdatePackKeyType.Color.ToString).ToString
                ufp.INF = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Status.ToString)(UpdatePackKeyType.INF.ToString).ToString
                result = True
            End If
        Catch ex As Exception
        End Try

        ProcessUpdateHeadPack = result
    End Function

    '处理升级信息包
    Private Function ProcessUpdateInfPack(ByVal jsonstr As String, ByRef ufp As UpdateInfType) As Boolean
        Dim result As Boolean = False

        Dim jsopr As New MyDll.JsonOPR
        Dim obj As Object = jsopr.Decoder(jsonstr)
        jsopr.Dispose()

        If obj Is Nothing Then
            'MsgBox("Json格式非法")
            ProcessUpdateInfPack = False
            Exit Function
        End If


        Dim str As String


        Try
            If obj.count = 1 Then
                str = obj(UpdatePackKeyType.UpdateInf.ToString).ToString 'UpdateInf信息
                ufp.ServerIP = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.ServerIP.ToString).ToString
                ufp.ServerPort = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.ServerPort.ToString).ToString
                ufp.IDSelectMode = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.IDSelectMode.ToString).ToString

                str = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).ToString 'FileInf信息
                Dim ufn As Integer '升级文件信息数
                ufn = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).count
                If ufn > 0 Then
                    ReDim ufp.ProStr(ufn - 1)
                    ReDim ufp.Model(ufn - 1)
                    ReDim ufp.Type(ufn - 1)
                    ReDim ufp.CheckSum(ufn - 1)
                    ReDim ufp.Size(ufn - 1)
                    ReDim ufp.PackNum(ufn - 1)
                    ReDim ufp.Version(ufn - 1)
                    For n As Integer = 0 To ufn - 1 Step 1
                        ufp.ProStr(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.ProStr.ToString).ToString
                        ufp.Model(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.Model.ToString).ToString
                        ufp.Type(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.Type.ToString).ToString
                        ufp.CheckSum(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.CheckSum.ToString).ToString
                        ufp.Version(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.Version.ToString).ToString
                        ufp.Size(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.Size.ToString).ToString
                        ufp.PackNum(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.FileInf.ToString).item(n)(UpdatePackKeyType.PackNum.ToString).ToString
                    Next


                    str = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.DeviceID.ToString).ToString  'DeviceID信息
                    Dim udn As Integer '升级ID数
                    udn = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.DeviceID.ToString).count
                    'MsgBox(udn.ToString)
                    If udn > 0 Then
                        ReDim ufp.DeviceID(udn - 1)
                        For n As Integer = 0 To udn - 1 Step 1
                            ufp.DeviceID(n) = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.DeviceID.ToString).item(n)(UpdatePackKeyType.ID.ToString).ToString
                        Next

                        result = True
                    End If
                End If
            End If
        Catch ex As Exception
        End Try

        ProcessUpdateInfPack = result
    End Function

    '处理心跳数据包
    Private Function ProcessHeartDataPack(ByVal jsonstr As String, ByRef hpi As HeartInfType) As Boolean
        Dim result As Boolean = False

        Dim jsopr As New MyDll.JsonOPR
        Dim obj As Object = jsopr.Decoder(jsonstr)
        jsopr.Dispose()

        If obj Is Nothing Then
            'MsgBox("Json格式非法")
            ProcessHeartDataPack = False
            Exit Function
        End If


        Dim str As String

        Try
            If obj.count = 1 Then
                str = obj(HeartPackKeyType.Heart.ToString).ToString
                If obj(HeartPackKeyType.Heart.ToString).count = 1 Then
                    hpi.ID = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.ID.ToString).ToString()
                    hpi.Model = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.Model.ToString).ToString()
                    hpi.Type = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.Type.ToString).ToString()
                    hpi.Statu = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.Statu.ToString).ToString()
                    hpi.IP = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.IP.ToString).ToString()
                    hpi.Port = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.Port.ToString).ToString()
                    hpi.FrameNo = obj(HeartPackKeyType.Heart.ToString).item(0)(HeartPackKeyType.FrameNo.ToString).ToString()
                    result = True
                End If
            End If
        Catch ex As Exception
            'MsgBox("提取失败")
            result = False
        End Try

        ProcessHeartDataPack = result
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
            If rn > 0 Then
                '有读到数据
                bufferfullflag = False
                If rn = cmddata.Length Then
                    '缓存已满了
                    bufferfullflag = True
                End If


                If UpdateByteNum <= 0 Then
                    rn = CmdDecoder.ProtocolDecode(cmddata, rn)
                Else
                    '升级数据
                    If rn > UpdateByteNum Then
                        rn = UpdateByteNum
                    End If
                    RaiseEvent ReceUpdateDataEvent(cmddata, rn)
                    UpdateByteNum -= rn
                End If


                If bufferfullflag = True And rn = 0 Then
                    '缓存满，但是又处理不了-----取1个字节为未识别数据
                    rn = -1
                End If

                If rn < 0 Then
                    '未能识别数据
                    rn = (0 - rn)
                    RaiseEvent NoIdentDataEvent(cmddata, rn)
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
                '休眠
                'Threading.Thread.Sleep(1000)
                'Dim sennum As Integer = ReceDeadDataSecondNum
                Threading.Thread.Sleep(10)
                Dim sennum As Integer = ReceDeadDataSecondNum * 100

                '判断呆数据
                If ReceDeadDataMonitSec >= 0 Then
                    ReceDeadDataMonitSec += 1
                    If ReceDeadDataMonitSec >= sennum Then

                        '呆数据超时---读取1个字节为无识别数据            
                        rn = ReceBuffer.BufferRead(False, cmddata, 1) '预读
                        If rn > 0 Then
                            RaiseEvent NoIdentDataEvent(cmddata, rn)
                            If rn > 0 Then
                                ReceBuffer.BufferReadPM(rn)
                            End If
                        End If

                        '清接收缓存
                        'If ReceBuffer IsNot Nothing Then
                        '    ReceBuffer.BufferReset()
                        'End If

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
