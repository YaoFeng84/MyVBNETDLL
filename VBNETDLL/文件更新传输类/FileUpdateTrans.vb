Public Class FileUpdateTrans
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '  文件更新传输的基础共有部分
    '  主要用于更新升级传输用的
    '  最大帧包大小为 MaxPackSize = 100 * 1024
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '升级指令相关
    Public ATCmd_UpdateInfCmd As String = "AT+UpdateInf"
    Public ATCmd_GetUpdateDataCmd As String = "AT+GetUpdateData"
    Public ATCmd_AckUpdateDataCmd As String = "AT+AckUpdateData"
    Public ATCmd_GetUpdateInfCmd As String = "AT+GetUpdateInf"

    '事件
    Public Event NoIdentDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)

    Public Event RequestUpdateInfEvent() '请求升级信息事件
    Public Event RequestUpdateDataEvent(ByVal udd As UpdateHeadType) '请求升级数据事件

    Public Event ReceUpdateInfEvent(ByVal uid As UpdateInfType) '收到更新信息事件
    Public Event ReceUpdateDataHeadEvent(ByVal udd As UpdateHeadType) '收到升级数据头事件
    Public Event ReceUpdateDataEvent(ByVal dp() As Byte, ByRef dl As UInteger) '收到升级数据事件

    '------------------------------------------------------
    Public Enum IDSelecModeEnum
        NormalMode '常规模式
        WhiteListMode '白名单模式
        BlackListMode '黑名单模式
    End Enum

    Public ReadOnly UniversalID As String = "111111111111"

    Public Enum BackColorEnum '背景色
        White
        Yellow
        Red
        Green
    End Enum

    Public Structure UpdateInfType '升级信息类型
        Dim ServerIP As String
        Dim ServerPort As String
        Dim IDSelectMode As IDSelecModeEnum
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
        Dim Colorr As BackColorEnum
        Dim INF As String
        Dim Size As String
        Dim Version As String
    End Structure



    Public ReadOnly MaxPackSize As UInteger = 100 * 1024 '最大帧包大小，单位字节，含升级数据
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

    'Private DIDL As Integer = 12 '设备序列号字节数
    'Private BaseColor As System.Drawing.Color = Drawing.Color.WhiteSmoke
    'Private YellowColor As System.Drawing.Color = Drawing.Color.Yellow
    'Private RedColor As System.Drawing.Color = Drawing.Color.Red
    'Private GreenColor As System.Drawing.Color = Drawing.Color.LightGreen

    Private CmdDecoder As CommandDecoding = Nothing
    '以下命令表中的命令串，需要保证每条命令中的唯一性
    Private CmdList() As CommandDecoding.CmdListType = {
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_UpdateInfCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_UpdateInf},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_AckUpdateDataCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_AckUpdateData},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetUpdateInfCmd + vbCrLf, .BackByteNum = 0, .CallBackSub = AddressOf AT_GetUpdateInf},
        New CommandDecoding.CmdListType With {.CmdStr = ATCmd_GetUpdateDataCmd + "=", .BackByteNum = -1, .CallBackSub = AddressOf AT_GetUpdateData}
    }
    '
    Private ReceBuffer As MyDll.BufferOPR = Nothing
    Private DecodeThread As System.Threading.Thread = Nothing
    Private DecodeThreadLoopFlag As Boolean = False
    Private ReceDeadDataMonitSec As Integer '呆数据秒数

    Private ReceDeadDataSecondNum As UInteger = 10 '呆数据最大秒数

    '
    Private UpdateByteNum As UInteger = 0 '升级数据字节数
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New()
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

        '解码线程相关
        DecodeThread_InitAndStart()
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 输入数据
    ''' </summary>
    ''' <param name="dp">输入数据数组</param>
    ''' <param name="offset">从数组偏移的字节量开始输入</param>
    ''' <param name="dl">待输入字节数</param>
    ''' <returns>实际输入字节数</returns>
    ''' <remarks></remarks>
    Public Function InData(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As UInteger
        InData = 0
        If ReceBuffer IsNot Nothing Then
            InData = ReceBuffer.BufferWrite(dp, offset, dl)
        End If
    End Function


    ''' <summary>
    ''' 生成请求升级信息
    ''' </summary>
    ''' <returns>生成的字节数据</returns>
    ''' <remarks></remarks>
    Public Function GenerateRequestUpdateInf() As Byte()
        Dim otherobj As New MyDll.OtherFUN
        GenerateRequestUpdateInf = otherobj.StringToByte_936(ATCmd_GetUpdateInfCmd & vbCrLf)
        otherobj.Dispose()
    End Function


    ''' <summary>
    ''' 生成应答升级信息
    ''' </summary>
    ''' <param name="uit">升级信息类型</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GenerateAckUpdateInf(ByVal uit As UpdateInfType) As Byte()
        GenerateAckUpdateInf = Nothing

        '需要判断个数要都一样的

        If uit.Model.Length > 0 Then
            'Dim psize As UInteger = packsize '升级包字节数
            Dim returnstr As String

            '加入命令
            returnstr = ATCmd_UpdateInfCmd & "="

            '加入服务器地址信息
            returnstr &= "{""UpdateInf"":[{""ServerIP"":"""
            returnstr &= uit.ServerIP
            returnstr &= """,""ServerPort"":"""
            returnstr &= uit.ServerPort
            returnstr &= """,""FileInf"":["

            '获取升级文件信息

            Dim addDH As Boolean = False  '添加逗号标志
            Dim addinf As Boolean = False '添加信息标志

            '---------------依次获取每个文件的升级串信息
            For n As Integer = 0 To uit.Model.Length - 1 Step 1
                'If ufi(n).SelectFlag.Equals("True") = True Then
                '文件有选中
                If addDH = True Then
                    returnstr &= ","
                End If

                Try
                    returnstr &= "{""ProStr"":"""
                    returnstr &= uit.ProStr(n)
                    returnstr &= """,""Model"":"""
                    returnstr &= uit.Model(n)
                    returnstr &= """,""Type"":"""
                    returnstr &= uit.Type(n)
                    returnstr &= """,""CheckSum"":"""
                    returnstr &= uit.CheckSum(n)
                    returnstr &= """,""Size"":"""
                    returnstr &= uit.Size(n)
                    returnstr &= """,""Version"":"""
                    returnstr &= uit.Version(n)
                    returnstr &= """,""PackNum"":"""
                    returnstr &= uit.PackNum(n)
                    returnstr &= """}"
                    '判断帧包大小
                    '计算包数
                    Dim fsize As UInteger = CUInt(uit.Size(n))
                    Dim pn As UInteger = CUInt(uit.PackNum(n))
                    Dim psize As UInteger = fsize \ pn '整数商
                    If psize >= MaxPackSize Then
                        '帧包过大
                        'MsgBox(psize.ToString & ">" & MaxPackSize.ToString)
                        Exit Function
                    End If
                Catch ex As Exception
                    'MsgBox("异常了了了了")
                    Exit Function
                End Try

                '
                addDH = True
                addinf = True
                'End If
            Next
            returnstr &= "],"

            '-----------------整理指定设备ID
            If addinf = True Then
                'ID选择模式
                Dim allids As Boolean = False
                returnstr &= """IDSelectMode"":"""
                If uit.IDSelectMode = IDSelecModeEnum.BlackListMode Then
                    returnstr &= IDSelecModeEnum.BlackListMode.ToString
                ElseIf uit.IDSelectMode = IDSelecModeEnum.WhiteListMode Then
                    returnstr &= IDSelecModeEnum.WhiteListMode.ToString
                Else
                    returnstr &= IDSelecModeEnum.NormalMode.ToString
                    allids = True
                End If
                returnstr &= ""","


                '填入各设备ID
                returnstr &= """DeviceID"":["
                addinf = False

                If allids = False Then
                    '非所有ID-----有指定ID
                    addDH = False
                    If uit.DeviceID IsNot Nothing Then
                        For n As Integer = 0 To uit.DeviceID.Length - 1 Step 1
                            If addDH = True Then
                                returnstr &= ","
                            End If
                            returnstr &= "{""ID"":"""
                            returnstr &= uit.DeviceID(n)
                            returnstr &= """}"
                            '
                            addDH = True
                            addinf = True
                        Next
                    End If


                    If addinf = False Then
                        returnstr &= "{""ID"":""""}"
                    End If
                Else
                    '所有ID-----无指定ID
                    returnstr &= "{""ID"":""""}"
                End If

                returnstr &= "]}]}"
            Else
                'returnstr = ""
                'MsgBox("无ID了了了了了")
                Exit Function
            End If


            Dim otherobj As New MyDll.OtherFUN
            Dim retudata() As Byte = otherobj.StringToByte_936(returnstr & vbCrLf)
            otherobj.Dispose()

            GenerateAckUpdateInf = retudata
        End If

    End Function


    ''' <summary>
    ''' 生成请求升级数据
    ''' </summary>
    ''' <param name="uht">升级头类型参数</param>
    ''' <returns>生成的字节数据</returns>
    ''' <remarks></remarks>
    Public Function GenerateRequestUpdateData(ByVal uht As UpdateHeadType) As Byte()
        Dim sendstr As String = ATCmd_GetUpdateDataCmd & "={""UpdateData"":[{"
        sendstr &= """ProStr"":"""
        sendstr &= uht.ProStr
        sendstr &= """,""Model"":"""
        sendstr &= uht.Model
        sendstr &= """,""Type"":"""
        sendstr &= uht.Type
        sendstr &= """,""CheckSum"":"""
        sendstr &= uht.CheckSum
        sendstr &= """,""Version"":"""
        sendstr &= uht.Version
        sendstr &= """,""FrameNum"":"""
        sendstr &= uht.FrameNum
        sendstr &= """,""DeviceID"":"""
        sendstr &= uht.DeviceID
        sendstr &= """,""Size"":""0"
        sendstr &= """,""Status"":{"
        sendstr &= """Color"":"""
        If uht.Colorr = BackColorEnum.Yellow Then
            sendstr &= "Yellow"
        ElseIf uht.Colorr = BackColorEnum.Green Then
            sendstr &= "Green"
        ElseIf uht.Colorr = BackColorEnum.Red Then
            sendstr &= "Red"
        Else
            sendstr &= ""
        End If
        sendstr &= """,""INF"":"""
        sendstr &= uht.INF
        sendstr &= ("""}}]}" & vbCrLf)
        Dim othobj As New MyDll.OtherFUN
        GenerateRequestUpdateData = othobj.StringToByte_936(sendstr)
        othobj.Dispose()
    End Function


    ''' <summary>
    ''' 生成应答升级数据
    ''' </summary>
    ''' <param name="uht">升级头类型参数</param>
    ''' <param name="dp">数据数组</param>
    ''' <param name="dl">数据字节数，可以为0</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GenerateAckUpdateData(ByVal uht As UpdateHeadType, ByVal dp() As Byte, ByVal dl As UInteger) As Byte()

        Dim ackstr As String = ""
        ackstr &= ATCmd_AckUpdateDataCmd
        ackstr &= "={""UpdateData"":[{"
        ackstr &= """ProStr"":"""
        ackstr &= uht.ProStr
        ackstr &= """,""Model"":"""
        ackstr &= uht.Model
        ackstr &= """,""Type"":"""
        ackstr &= uht.Type
        ackstr &= """,""CheckSum"":"""
        ackstr &= uht.CheckSum
        ackstr &= """,""Version"":"""
        ackstr &= uht.Version
        ackstr &= """,""FrameNum"":"""
        ackstr &= uht.FrameNum
        ackstr &= """,""DeviceID"":"""
        ackstr &= uht.DeviceID

        ackstr &= """,""Status"":{"""
        ackstr &= "Color"":"""
        If uht.Colorr = BackColorEnum.Red Then
            ackstr &= "Red"
        ElseIf uht.Colorr = BackColorEnum.Green Then
            ackstr &= "Green"
        ElseIf uht.Colorr = BackColorEnum.Yellow Then
            ackstr &= "Yellow"
        Else
            ackstr &= ""
        End If
        ackstr &= """,""INF"":"""
        ackstr &= uht.INF

        ackstr &= """},""Size"":"""
        ackstr &= dl.ToString
        ackstr &= """}]}"
        ackstr &= vbCrLf
        Dim otherobj As New MyDll.OtherFUN
        Dim cd() As Byte = otherobj.StringToByte_936(ackstr)
        otherobj.Dispose()

        '------------------
        Dim sn As Integer = dl
        Dim senddata(cd.Length + sn - 1) As Byte
        System.Array.Copy(cd, 0, senddata, 0, cd.Length)
        If sn > 0 Then
            System.Array.Copy(dp, 0, senddata, cd.Length, sn)
        End If
        'TCPSock.SendData(senddata, senddata.Length)

        GenerateAckUpdateData = senddata
    End Function
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------- 解码回调函数相关 ------------------------
    '请求升级信息处理
    Private Sub AT_GetUpdateInf(ByVal dp() As Byte, ByVal dl As UInteger)
        RaiseEvent RequestUpdateInfEvent()
    End Sub

    '应答升级信息处理
    Private Sub AT_UpdateInf(ByVal dp() As Byte, ByVal dl As UInteger)
        'MsgBox("收到1")
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json升级信息串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Sub
        End If
        'MsgBox("收到2")
        Dim uif As UpdateInfType = Nothing
        If ProcessUpdateInfPack(cvs, uif) = True Then
            'MsgBox("OK")
            RaiseEvent ReceUpdateInfEvent(uif)
        End If
    End Sub

    '请求升级数据处理
    Private Sub AT_GetUpdateData(ByVal dp() As Byte, ByVal dl As UInteger)
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json升级信息串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Sub
        End If

        Dim uif As UpdateHeadType = Nothing
        If ProcessUpdateHeadPack(cvs, uif) = True Then
            RaiseEvent RequestUpdateDataEvent(uif)
        End If
    End Sub

    '应答升级数据处理
    Private Sub AT_AckUpdateData(ByVal dp() As Byte, ByVal dl As UInteger)
        Dim cvs As String = CmdDecoder.GetCmdValueStr(dp, dl, "=") 'Json升级信息串
        If StrComp(cvs, "", CompareMethod.Text) = 0 Then
            Exit Sub
        End If

        Dim uid As UpdateHeadType = Nothing
        If ProcessUpdateHeadPack(cvs, uid) = True Then
            RaiseEvent ReceUpdateDataHeadEvent(uid)
            '后续要接收指定个字节数
            UpdateByteNum = CUInt(uid.Size)
        End If
    End Sub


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
                str = obj(UpdatePackKeyType.UpdateData.ToString).item(0)(UpdatePackKeyType.Status.ToString)(UpdatePackKeyType.Color.ToString).ToString
                If str.Equals("Red") = True Then
                    ufp.Colorr = BackColorEnum.Red
                ElseIf str.Equals("Yellow") = True Then
                    ufp.Colorr = BackColorEnum.Yellow
                ElseIf str.Equals("Green") = True Then
                    ufp.Colorr = BackColorEnum.Green
                Else
                    ufp.Colorr = BackColorEnum.White
                End If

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
                str = obj(UpdatePackKeyType.UpdateInf.ToString).item(0)(UpdatePackKeyType.IDSelectMode.ToString).ToString
                If str.Equals(IDSelecModeEnum.WhiteListMode.ToString) = True Then
                    ufp.IDSelectMode = IDSelecModeEnum.WhiteListMode
                ElseIf str.Equals(IDSelecModeEnum.BlackListMode.ToString) = True Then
                    ufp.IDSelectMode = IDSelecModeEnum.BlackListMode
                ElseIf str.Equals(IDSelecModeEnum.NormalMode.ToString) = True Then
                    ufp.IDSelectMode = IDSelecModeEnum.NormalMode
                Else
                    ProcessUpdateInfPack = False
                    Exit Function
                End If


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
            'MsgBox("Err")
        End Try

        ProcessUpdateInfPack = result
    End Function

    '------------------------- ReceBuffer相关 ----------------------
    Private Sub ReceBuffer_Init()
        ReceBuffer_Dispose()
        ReceBuffer = New MyDll.BufferOPR(MaxPackSize)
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
        DecodeThreadLoopFlag = False
        If DecodeThread IsNot Nothing Then
            If DecodeThread.IsAlive = True Then
                DecodeThread.Abort()
            End If
        End If
        DecodeThread = Nothing
    End Sub

    Private Sub DecodeThread_Method()
        Dim cmddata(MaxPackSize) As Byte
        Dim rn As Integer
        ReceDeadDataMonitSec = -1
        Dim ByteNumTemp, ByteNum As Integer  'UDP有效字节数暂存
        Dim sleepflag As Boolean '循环休眠标志
        Dim bufferfullflag As Boolean = False '缓存满标志

        DecodeThreadLoopFlag = True
        ReceBuffer_Init()

        While DecodeThreadLoopFlag = True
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

    '------------------------------------ 其他相关 -----------------------------------------
    Private Sub SelfReset()
        DecodeThread_Dispose()
        CmdDecoder_Dispose()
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
