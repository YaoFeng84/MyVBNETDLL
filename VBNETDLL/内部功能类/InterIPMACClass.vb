''' <summary>
''' 内部IP地址信息的功能类，外部是看不见的
''' </summary>
''' <remarks></remarks>
Class InterIPMACClass
    Implements IDisposable

    ''' <summary>
    ''' 获取本机IP地址
    ''' </summary>
    ''' <returns>返回为""表示获取失败，其他字符串则为IP地址</returns>
    ''' <remarks></remarks>
    Public Function 获取本机IP地址() As String
        Dim 本地IP地址组 As New ArrayList
        本地IP地址组.Clear()
        Dim Address() As System.Net.IPAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList
        For i As Integer = 0 To Address.Length - 1 Step 1
            If IPV4地址校验(Address(i).ToString()) = True Then
                '符合IPv4的地址特征
                本地IP地址组.Add(Address(i).ToString())
            End If
        Next
        If 本地IP地址组.Count >= 1 Then
            '大于1个IP地址，默认取首个
            获取本机IP地址 = 本地IP地址组(0)
        Else
            获取本机IP地址 = ""
        End If
        本地IP地址组.Clear()
        本地IP地址组 = Nothing
    End Function

    ''' <summary>
    ''' 获取本机IP地址(支持多个IP地址返回)
    ''' </summary>
    ''' <returns>返回本机IP地址串</returns>
    ''' <remarks></remarks>
    Public Function 获取本机IP地址串() As String()
        Dim 本地IP地址组 As New ArrayList
        本地IP地址组.Clear()
        Dim Address() As System.Net.IPAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList
        For i As Integer = 0 To Address.Length - 1 Step 1
            If IPV4地址校验(Address(i).ToString()) = True Then
                '符合IPv4的地址特征
                本地IP地址组.Add(Address(i).ToString())
            End If
        Next
        If 本地IP地址组.Count > 0 Then
            Dim sip(本地IP地址组.Count - 1) As String
            For n As Integer = 0 To sip.Length - 1 Step 1
                sip(n) = 本地IP地址组(n)
            Next
            获取本机IP地址串 = sip
        Else
            Dim sip() As String = Nothing
            获取本机IP地址串 = sip
        End If
        本地IP地址组.Clear()
        本地IP地址组 = Nothing
    End Function

    ''' <summary>
    ''' IP地址校验
    ''' </summary>
    ''' <param name="IP">待校验IP地址--如（"192.168.1.2"）</param>
    ''' <returns>False:非法IP地址格式  True:合法IP地址格式</returns>
    ''' <remarks></remarks>
    Public Function IPV4地址校验(ByVal IP As String) As Boolean
        Dim ArrIP() As String = Split(IP, ".")   '将IP字符串用“.”分割为字符串数组，数组下标从0开始

        If ArrIP.Length <> 4 Then
            IPV4地址校验 = False
            Exit Function
        End If

        For cn As UInteger = 0 To UBound(ArrIP) Step 1
            If IsNumeric(ArrIP(cn)) = False Then '判断字符串中否为数字
                IPV4地址校验 = False
                Exit Function
            End If

            If ArrIP(cn) > 255 Or ArrIP(cn) < 0 Then '判断字符串的数值是否越界
                IPV4地址校验 = False
                Exit Function
            End If

            If (Trim(ArrIP(cn)) <> ArrIP(cn)) Then '判断字符串的数值前后是否带有空格
                IPV4地址校验 = False
                Exit Function
            End If

            If (Mid(ArrIP(cn), 1, 1) = "0") And Len(ArrIP(cn)) > 1 Then '判断字符串的数值第1个是否为0
                IPV4地址校验 = False
                Exit Function
            End If

        Next

        IPV4地址校验 = True

    End Function

    ''' <summary>
    ''' IPV4的字符串 转 数值
    ''' </summary>
    ''' <param name="IP">IP地址串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IPV4地址串转IPV4地址(ByVal IP As String) As Integer()
        Dim ipint() As Integer = {-1, -1, -1, -1}
        Dim ipint1() As Integer = {0, 0, 0, 0}

        Dim ArrIP() As String = Split(IP, ".")   '将IP字符串用“.”分割为字符串数组，数组下标从0开始

        If ArrIP.Length <> 4 Then
            IPV4地址串转IPV4地址 = ipint
            Exit Function
        End If

        For cn As UInteger = 0 To UBound(ArrIP) Step 1
            If IsNumeric(ArrIP(cn)) = False Then '判断字符串中否为数字
                IPV4地址串转IPV4地址 = ipint
                Exit Function
            End If

            If ArrIP(cn) > 255 Or ArrIP(cn) < 0 Then '判断字符串的数值是否越界
                IPV4地址串转IPV4地址 = ipint
                Exit Function
            End If

            If (Trim(ArrIP(cn)) <> ArrIP(cn)) Then '判断字符串的数值前后是否带有空格
                IPV4地址串转IPV4地址 = ipint
                Exit Function
            End If

            If (Mid(ArrIP(cn), 1, 1) = "0") And Len(ArrIP(cn)) > 1 Then '判断字符串的数值第1个是否为0
                IPV4地址串转IPV4地址 = ipint
                Exit Function
            End If

            ipint1(cn) = CInt(ArrIP(cn))
        Next

        IPV4地址串转IPV4地址 = ipint1
    End Function

    ''' <summary>
    ''' IPV4的地址转IPV4字符串
    ''' </summary>
    ''' <param name="IP">IP地址</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IPV4地址转IPV4地址串(ByVal IP() As Integer) As String
        If IP.Length <> 4 Then
            IPV4地址转IPV4地址串 = ""
            Exit Function
        End If
        Dim ips As String = ""
        For cn As Integer = 0 To 3 Step 1
            If IP(cn) < 0 Or IP(cn) > 255 Then
                IPV4地址转IPV4地址串 = ""
                Exit Function
            End If
            ips = ips & IP(cn).ToString
            If cn < 3 Then
                ips = ips & "."
            End If
        Next
        IPV4地址转IPV4地址串 = ips
    End Function

    ''' <summary>
    ''' 端口号校验(字符串型端口号 )
    ''' </summary>
    ''' <param name="端口号">待校验字符串型端口</param>
    ''' <returns>False:非法端口号  True:合法端口号</returns>
    ''' <remarks></remarks>
    Public Function 端口号校验(ByVal 端口号 As String) As Boolean
        If IsNumeric(端口号) = False Then '判断字符串中否为数字
            端口号校验 = False
            Exit Function
        End If

        If 端口号 < 0 Or 端口号 > 65535 Then
            端口号校验 = False
            Exit Function
        End If

        If (Trim(端口号) <> 端口号) Then '判断字符串的数值前后是否带有空格
            端口号校验 = False
            Exit Function
        End If

        If (Mid(端口号, 1, 1) = "0") And Len(端口号) > 1 Then '判断字符串的数值第1个是否为0
            端口号校验 = False
            Exit Function
        End If

        端口号校验 = True
    End Function

    ''' <summary>
    ''' 端口号校验(数值型端口号)
    ''' </summary>
    ''' <param name="端口号">待校验数值型端口</param>
    ''' <returns>False:非法端口号  True:合法端口号</returns>
    ''' <remarks></remarks>
    Public Function 端口号校验(ByVal 端口号 As UInteger) As Boolean
        If 端口号 = 0 Or 端口号 > 65535 Then
            端口号校验 = False
            Exit Function
        End If
        端口号校验 = True
    End Function







#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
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
