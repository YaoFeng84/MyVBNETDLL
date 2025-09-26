''' <summary>
''' TCP服务端通讯协议库
''' </summary>
''' <remarks></remarks>
Class ServerTCP
    Implements IDisposable

    '*****************内部变量申明************************
    Private 用户序列() As InterTCPServerClass
    Private 用户地址() As String
    Private 地址信息 As New InterIPMACClass
    Private 超时值 As UInteger = 0
    '*****************公共事件申明*************************
    ''' <summary>
    ''' 接收到客户端传来的数据事件
    ''' </summary>
    ''' <param name="IP">客户端的IP地址</param>
    ''' <param name="Port">客户端的端口号</param>
    ''' <param name="ReceData">接收到字节数据的首地址</param>
    ''' <param name="DataCount">字节数据的长度，单位:字节</param>
    ''' <remarks></remarks>
    Public Event ReceClientDataEvent(ByVal IP As String, ByVal Port As String, ByVal ReceData() As Byte, ByVal DataCount As UInteger)
    ''' <summary>
    ''' 客户端关闭连接事件
    ''' </summary>
    ''' <param name="IP">客户端IP地址</param>
    ''' <param name="Port">客户端端口号</param>
    ''' <remarks></remarks>
    Public Event ClientCloseLinkEvent(ByVal IP As String, ByVal Port As String)
    ''' <summary>
    ''' 客户端已连接事件
    ''' </summary>
    ''' <param name="IP">客户端IP地址</param>
    ''' <param name="Port">客户端端口号</param>
    ''' <remarks></remarks>
    Public Event ClientLinkEvent(ByVal IP As String, ByVal Port As String)
    ''' <summary>
    ''' 服务器关闭侦听事件(侦听线程异常事件)
    ''' </summary>
    ''' <remarks></remarks>
    Public Event SeverCloseListenEvent() '服务器关闭侦听事件
    ' ''' <summary>
    ' ''' 接受客户端连接错误事件
    ' ''' </summary>
    ' ''' <param name="IP">客户端IP地址</param>
    ' ''' <param name="Port">客户端端口号</param>
    ' ''' <remarks></remarks>
    'Public Event ClientLinkErrEvent(ByVal IP As String, ByVal Port As String)


    '*************************公共方法和函数***************************
    ''' <summary>
    ''' 启动服务端的侦听
    ''' </summary>
    ''' <param name="IP">本机IP地址--如（"192.168.1.2"）</param>
    ''' <param name="Port">侦听端口号--如（8080）</param>
    ''' <param name="UserNum">支持客户端连接数</param>
    ''' <param name="TimeOut">服务器未通讯超时值，单位:毫秒，0表示关闭该功能 大于0表示在规定的时间内没有数据流动，则服务器自动切断与客户的连接</param>
    ''' <returns>True:表示启动侦听成功  False:表示启动侦听失败</returns>
    ''' <remarks></remarks>
    Public Function OpenSeverListen(ByVal IP As String, ByVal Port As UInteger, ByVal UserNum As UInteger, ByVal TimeOut As UInteger) As Boolean

        If UserNum <= 0 Or 地址信息.IPV4地址校验(IP) = False Or 地址信息.端口号校验(Port) = False Then
            OpenSeverListen = False
            Exit Function
        End If

        自身复位()
        ReDim 用户序列(UserNum)
        ReDim 用户地址(UserNum)

        用户序列(0) = New InterTCPServerClass
        用户序列事件绑定(0)
        超时值 = TimeOut
        OpenSeverListen = 用户序列(0).启动侦听(IP, Port)

    End Function

    ''' <summary>
    ''' 启动服务端的侦听(自动获取本机IP地址)
    ''' </summary>
    ''' <param name="Port">侦听端口号--如（8080）</param>
    ''' <param name="UserNum">支持客户端连接数</param>
    ''' <param name="TimeOut">服务器未通讯超时值，单位:毫秒，0表示关闭该功能 大于0表示在规定的时间内没有数据流动，则服务器自动切断与客户的连接</param>
    ''' <returns>True:表示启动侦听成功  False:表示启动侦听失败</returns>
    ''' <remarks>如果存在多个IP地址 或 获取IP地址失败，将返回False</remarks>
    Public Function OpenSeverListen(ByVal Port As UInteger, ByVal UserNum As UInteger, ByVal TimeOut As UInteger) As Boolean

        Dim IP As String = 地址信息.获取本机IP地址() '此处有时自动获取IP地址会出问题
        If Trim(IP) = "" Then
            OpenSeverListen = False
            Exit Function
        End If

        If UserNum <= 0 Or 地址信息.IPV4地址校验(IP) = False Or 地址信息.端口号校验(Port) = False Then
            OpenSeverListen = False
            Exit Function
        End If

        自身复位()
        ReDim 用户序列(UserNum)
        ReDim 用户地址(UserNum)

        'MsgBox("123")

        用户序列(0) = New InterTCPServerClass
        用户序列事件绑定(0)
        超时值 = TimeOut
        OpenSeverListen = 用户序列(0).启动侦听(IP, Port)

    End Function


    ''' <summary>
    ''' 服务端发送数据(只能给和服务端连接上的客户端发送数据)
    ''' </summary>
    ''' <param name="IP">客户端IP地址--如（"192.168.1.2"）</param>
    ''' <param name="Port">客户端端口--如（8080）</param>
    ''' <param name="SendData">发送字节数据的首地址，注意数组长度应小于65536个字节</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ServerSendData(ByVal IP As String, ByVal Port As String, ByVal SendData() As Byte) As Integer
        If 用户序列 Is Nothing Or SendData.Length > 65535 Then
            ServerSendData = -1
            Exit Function
        End If

        Dim cn As UInteger
        '以下是判断IP地址和端口号是否符合记录信息
        For cn = 1 To (用户地址.Length - 1) Step 1
            If 用户地址(cn) = (IP & ":" & Port) Then
                Exit For
            End If
        Next

        If cn > (用户地址.Length - 1) Then
            ServerSendData = -2
            Exit Function
        End If

        ServerSendData = 用户序列(cn).阻塞发送数据(SendData)

    End Function


    Public Function ServerSendData(ByVal IP As String, ByVal Port As String, ByVal SendData() As Byte, ByVal SL As Integer) As Integer
        If 用户序列 Is Nothing Or SL > 65535 Then
            ServerSendData = -1
            Exit Function
        End If

        Dim cn As UInteger
        '以下是判断IP地址和端口号是否符合记录信息
        For cn = 1 To (用户地址.Length - 1) Step 1
            If 用户地址(cn) = (IP & ":" & Port) Then
                Exit For
            End If
        Next

        If cn > (用户地址.Length - 1) Then
            ServerSendData = -2
            Exit Function
        End If

        ServerSendData = 用户序列(cn).阻塞发送数据(SendData, SL)

    End Function


    ''' <summary>
    ''' 关闭服务端侦听(退出服务端侦听)
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CloseServerListen()
        自身复位()
    End Sub

    ''' <summary>
    ''' 断开指定客户端的连接
    ''' </summary>
    ''' <param name="IP">客户端IP地址--如（"192.168.1.2"）</param>
    ''' <param name="Port">客户端端口--如（8080）</param>
    ''' <param name="Inf">发给客户端的信息，注意:该信息会在断开之前发送给客户端</param>
    ''' <remarks></remarks>
    Public Sub CloseClientLink(ByVal IP As String, ByVal Port As String, ByVal Inf As String)
        Dim cn As UInteger
        Try
            For cn = 1 To (用户地址.Length - 1) Step 1
                If 用户地址(cn) = (IP & ":" & Port) Then
                    Exit For
                End If
            Next

            If cn <= (用户地址.Length - 1) Then
                If Inf.Length > 0 Then
                    用户序列(cn).阻塞发送数据(System.Text.Encoding.GetEncoding(936).GetBytes(Inf))
                End If
                用户序列事件解绑(cn)
                用户地址解绑(cn)
            End If
        Catch ex As Exception
        End Try

    End Sub







    '****************模块内部事件**********************************
    Private Sub 连接请求事件(ByVal 远程IP As String, ByVal 远程端口 As String, ByRef obj As Object, ByRef 请求结果 As Boolean)
        If 用户地址 IsNot Nothing Then
            Dim cn As UInteger
            For cn = 1 To (用户地址.Length - 1) Step 1
                If 用户地址(cn) = "" Then
                    Exit For
                End If
            Next
            If cn <= (用户地址.Length - 1) Then
                用户序列事件解绑(cn)
                用户地址解绑(cn)
                用户序列(cn) = New InterTCPServerClass
                用户序列事件绑定(cn)
                用户地址(cn) = 远程IP & ":" & 远程端口

                RaiseEvent ClientLinkEvent(远程IP, 远程端口)

                If 用户序列(cn).接受连接(obj, 超时值) = True Then
                    请求结果 = True
                Else
                    用户序列事件解绑(cn)
                    用户地址解绑(cn)
                End If

                '以下将客户端接入事件放在接受连接之后，是为了保证事件的准确性
                'If 用户序列(cn).接受连接(obj, 超时值) = True Then
                '    请求结果 = True
                '    RaiseEvent ClientLinkEvent(远程IP, 远程端口)
                'Else
                '    用户序列事件解绑(cn)
                '    用户地址解绑(cn)
                'End If
            End If
        End If
    End Sub

    Private Sub 收到数据事件(ByVal IP As String, ByVal Port As String, ByVal ReceData() As Byte, ByVal DataCount As UInteger)
        RaiseEvent ReceClientDataEvent(IP, Port, ReceData, DataCount)
    End Sub

    Private Sub 连接断开事件(ByVal IP As String, ByVal Port As String)
        Dim cn As UInteger
        Dim uinf As String = (IP & ":" & Port)
        For cn = 1 To (用户地址.Length - 1) Step 1
            If 用户地址(cn) = uinf Then
                Exit For
            End If
        Next
        If cn <= (用户地址.Length - 1) Then
            用户地址解绑(cn)
            RaiseEvent ClientCloseLinkEvent(IP, Port)
            用户序列事件解绑(cn)
        End If
    End Sub

    Private Sub 退出侦听事件()
        RaiseEvent SeverCloseListenEvent()
    End Sub







    '****************模块内部方法与函数****************************
    Private Sub 用户序列事件绑定(ByVal 序号 As UInteger)
        If 用户序列(序号) IsNot Nothing Then
            AddHandler 用户序列(序号).连接断开事件, AddressOf 连接断开事件
            AddHandler 用户序列(序号).连接请求事件, AddressOf 连接请求事件
            AddHandler 用户序列(序号).收到数据事件, AddressOf 收到数据事件
            AddHandler 用户序列(序号).退出侦听事件, AddressOf 退出侦听事件
        End If
    End Sub

    Private Sub 用户序列事件解绑(ByVal 序号 As UInteger)
        If 用户序列(序号) IsNot Nothing Then
            RemoveHandler 用户序列(序号).连接断开事件, AddressOf 连接断开事件
            RemoveHandler 用户序列(序号).连接请求事件, AddressOf 连接请求事件
            RemoveHandler 用户序列(序号).收到数据事件, AddressOf 收到数据事件
            RemoveHandler 用户序列(序号).退出侦听事件, AddressOf 退出侦听事件
            用户序列(序号).断开()
            用户序列(序号).Dispose()
        End If

    End Sub

    Private Sub 用户地址解绑(ByVal 序号 As UInteger)
        If 用户地址(序号) IsNot Nothing Then
            用户地址(序号) = ""
        End If
    End Sub

    Private Sub 自身复位()
        Try
            If 用户序列 IsNot Nothing Then
                For cn As Integer = 0 To (用户序列.Length - 1) Step 1
                    用户序列事件解绑(cn)
                Next
            End If
        Catch ex As Exception
        End Try

        Try
            If 用户地址 IsNot Nothing Then
                For cn As Integer = 0 To (用户序列.Length - 1) Step 1
                    用户地址(cn) = ""
                Next
            End If
        Catch ex As Exception
        End Try

    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                自身复位()
                地址信息.Dispose()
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












