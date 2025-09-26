Public Class CommandDecoding
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '  字符串命令解码类
    '  CmdListType类型说明
    '  CmdStr：用于存放字符型命令
    '  CmdByte：用于实例化时将字符串型的命令 转为 字节节的命令
    '  BackByteNum：用于说明该字符串命令之后，还会跟着多少个字节的数据，这样才会组成一个完整的命令
    '               如果后面的数据长度不知道多少，但是以0D 0A结束的，则将值设置为 -1
    '  CallBackSub：用于识别出完整命令之后，执行的回调函数
    '               输入参数：dp():表示完整命令的起始  
    '                         dl:表示完整命令的字节数
    '                          （有指定后续字节数:CmdStr + BackByteNum）
    '                          （后续字节设为-1时:CmdStr + 0D,0A之前的数据 + 2(0d0a)）
    '
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '回调函数，如果异常，则返回小于0，正常执行，则返回dl
    Public Delegate Sub Callback(ByVal dp() As Byte, ByVal dl As UInteger)
    Public Structure CmdListType
        Dim CmdStr As String '字符串命令
        Dim CmdByte() As Byte '用于存放将字符串命令 转为 字节型数据的
        Dim BackByteNum As Integer '后续字节数（0:无数据 大于0:已知字节数 小于0:未知字节数)
        Dim CallBackSub As Callback '回调函数
    End Structure
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private CmdList() As CmdListType = Nothing

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New(ByVal cl() As CmdListType)
        '命令预处理
        CmdList = cl
        Dim othobj As New MyDll.OtherFUN
        For ci As Integer = 0 To CmdList.Length - 1 Step 1
            Dim sd() As Byte = othobj.StringToByte_936(CmdList(ci).CmdStr)
            ReDim CmdList(ci).CmdByte(sd.Length - 1)
            For n As Integer = 0 To sd.Length - 1 Step 1
                CmdList(ci).CmdByte(n) = sd(n)
            Next
        Next
        othobj.Dispose()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 协议解码
    ''' </summary>
    ''' <param name="cd">待解码数组</param>
    ''' <param name="cl">待解码字节数</param>
    ''' <returns>
    ''' 大于0表示已解码字节数(意思是有识别到一条完整的命令及所含的数据) 
    ''' 小于0表示未能识别的字节数（意思是希望删除未能识别的字节数） 
    ''' 等于0等待更多数据（意思是有识别到命令，但是未完整，不要删除数据，要等更多的数据）
    ''' </returns>
    Public Function ProtocolDecode(ByVal cd() As Byte, ByVal cl As UInteger) As Integer

        ProtocolDecode = 0
        If cl <= 0 Then
            Exit Function
        End If

        '遍历每个字节
        For di As UInteger = 0 To cl - 1 Step 1
            '每个字节
            For ci As UInteger = 0 To CmdList.Length - 1 Step 1
                '和每条命令 的第0个字节比较
                If cd(di) = CmdList(ci).CmdByte(0) Then
                    '找到第1个字节相同
                    If di > 0 Then
                        '先去除未能识别的字节数
                        ProtocolDecode = (0 - di)
                        Exit Function
                    Else
                        'di等于0----开始命令适配
                        Dim adapteresult As Integer = CmdAdapteResult(cd, cl, ci)
                        If adapteresult >= 0 Then
                            '已适配字节数 或 需要更多字节数
                            ProtocolDecode = adapteresult
                            Exit Function
                        End If
                    End If
                End If
            Next
        Next
        '遍历每个字节都不适配
        ProtocolDecode = (0 - cl)

    End Function

    

    '获取分隔符到回车之间的字符串(异常返回空，正常返回字符串)
    ''' <summary>
    ''' 获取分隔符到回车之间的字符串
    ''' </summary>
    ''' <param name="dp">数组</param>
    ''' <param name="dl">字节数</param>
    ''' <param name="fg">分隔符，长度只能为1</param>
    ''' <returns>异常返回空，正常返回字符串</returns>
    ''' <remarks></remarks>
    Public Function GetCmdValueStr(ByVal dp() As Byte, ByVal dl As UInteger, ByVal fg As String) As String
        GetCmdValueStr = ""
        '最后两个字节都是0d 和 0a  且 中间的数值不可小于0x20(中间是字符串，不会出现小于)
        If dl <= 2 Then
            '------异常
            'MsgBox("E1")
            Exit Function
        End If

        If dp(dl - 2) <> &HD Or dp(dl - 1) <> &HA Then
            '最后两个不是0d 0a------异常
            'MsgBox("E2")
            Exit Function
        End If

        If fg.Length <> 1 Then
            '分隔符异常
            Exit Function
        End If

        Dim denghaoascii As Byte = Asc(fg) 'Asc("=")
        Dim denghaointex As Integer = -1 '等号索引号

        For n As Integer = 0 To dl - 3 Step 1
            If dp(n) = denghaoascii Then
                denghaointex = n
                'Exit For
            ElseIf dp(n) < &H20 Then
                '小于空格------异常
                'MsgBox("E3---" & Hex(dp(n)))
                Exit Function
            End If
        Next

        If denghaointex > 0 Then
            '有找到等号
            Dim zn As Integer = dl - 2 - denghaointex - 1 '获取待转换字节数
            If zn > 0 Then
                Dim OtherOprObj As New MyDll.OtherFUN
                GetCmdValueStr = OtherOprObj.ByteToString_936(dp, denghaointex + 1, zn)
                OtherOprObj.Dispose()
            Else
                'MsgBox("E4")
            End If
        Else
            'MsgBox("E5")
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '命令适配结果(小于0:不适配，等于0:待更多数据，大于0:已适配的字节数)
    ''' <summary>
    ''' 命令适配
    ''' </summary>
    ''' <param name="cd"></param>
    ''' <param name="cl"></param>
    ''' <param name="cmdintex"></param>
    ''' <returns>小于0:不适配，等于0:待更多数据，大于0:已适配的字节数</returns>
    ''' <remarks></remarks>
    Private Function CmdAdapteResult(ByVal cd() As Byte, ByVal cl As UInteger, ByVal cmdintex As UInteger) As Integer
        CmdAdapteResult = 0
        If cl > 0 Then
            '确定比较字节数
            Dim cn As UInteger = CmdList(cmdintex).CmdByte.Length '比较字节数
            If cl < cn Then
                cn = cl
            End If
            '开始比较命令字节
            For n As Integer = 0 To cn - 1 Step 1
                If cd(n) <> CmdList(cmdintex).CmdByte(n) Then
                    '不适配
                    CmdAdapteResult = -1
                    Exit Function
                End If
            Next
            '都适配-----看看是否适配了完整命令
            If cn < CmdList(cmdintex).CmdByte.Length Then
                '非完整命令适配，需要更多的数据
                Exit Function
            Else
                '完整命令适配
                Dim allsize As UInteger = CmdList(cmdintex).CmdByte.Length
                '完整命令适配-----看看是否有后续数据
                If CmdList(cmdintex).BackByteNum > 0 Then
                    '有后续-------判断数据是否够
                    allsize += CmdList(cmdintex).BackByteNum
                    If cl < allsize Then
                        '后续数据不够，需要更多的数据
                        Exit Function
                    End If
                ElseIf CmdList(cmdintex).BackByteNum < 0 Then
                    '后续长度不定---找0d 和 0a
                    If cl <= (CmdList(cmdintex).CmdByte.Length + 1) Then
                        '需要更多的数据
                        Exit Function
                    End If
                    '寻找0d 和 0a
                    Dim findflag As Boolean = False '未找到
                    For n As Integer = CmdList(cmdintex).CmdByte.Length To cl - 2 Step 1
                        If cd(n) = &HD And cd(n + 1) = &HA Then
                            '找到0d0a
                            allsize = n + 2
                            findflag = True
                            Exit For
                        End If
                    Next
                    If findflag = False Then
                        '未找到,需要更多的数据
                        Exit Function
                    End If
                End If
                '命令和数据完整
                CmdList(cmdintex).CallBackSub(cd, allsize) '执行回调函数
                CmdAdapteResult = allsize
            End If

        End If
    End Function




    Private Sub SelfReset()
        CmdList = Nothing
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
