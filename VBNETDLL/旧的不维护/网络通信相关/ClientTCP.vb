''' <summary>
''' TCP客户端通讯协议库
''' </summary>
''' <remarks></remarks>
Class ClientTCP
    Implements IDisposable

    '*****************公共事件申明*************************
    ''' <summary>
    ''' 接收到服务端传来数据的事件
    ''' </summary>
    ''' <param name="SaveData">字节数据首地址</param>
    ''' <param name="DataCount">字节数据长度，单位：字节</param>
    ''' <remarks></remarks>
    Public Event ClientReceDataEvent(ByVal SaveData() As Byte, ByVal DataCount As UInteger)
    ''' <summary>
    ''' 断开事件
    ''' </summary>
    ''' <remarks></remarks>
    Public Event DisConnectEvent()
    ''' <summary>
    ''' 连上事件
    ''' </summary>
    ''' <remarks></remarks>
    Public Event ConnectEvent()
    ''' <summary>
    ''' 连接失败事件---（服务端有可能未找到）
    ''' </summary>
    ''' <remarks></remarks>
    Public Event ConnectFailEvent()
    ''' <summary>
    ''' 禁止接入事件---（服务端有找到，但不允许接入）
    ''' </summary>
    ''' <remarks></remarks>
    Public Event EnjoinConnectEvent()
    '*****************内部变量申明************************
    Private 客户端发送互斥标志 As New System.Threading.AutoResetEvent(True) '建立一个网络发送互斥资源
    Private 客户端套接字 As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private 客户端点 As System.Net.IPEndPoint = Nothing '定义一个端点信息
    Private 客户端接收线程 As System.Threading.Thread = Nothing   '建立一个接收的线程
    Private 客户端状态 As Integer = 0  '网络状态  0表示断开状态 1表示连接状态
    Private 地址信息 As New InterIPMACClass

    Private 客户端连接线程 As System.Threading.Thread = Nothing   '建立一个连接的线程
    Private 连接IP串 As String = ""
    Private 连接端口 As UInteger = 0


    '*************************公共方法和函数***************************
    ''' <summary>
    ''' 客户端发送数据的功能函数(可自动连接服务器)
    ''' </summary>
    ''' <param name="IP">服务器的IP地址--如（"192.168.1.2"）</param>
    ''' <param name="Port">服务器的通信端口--如（8080）</param>
    ''' <param name="SendData">待发送数据数组，字节数据长度不可大于65535 </param>
    ''' <returns>小于0表示发送错误 或 服务器不存在  大于0的为实际的发送字节数</returns>
    ''' <remarks></remarks>
    Public Function ClientSendData(ByVal IP As String, ByVal Port As UInteger, ByVal SendData() As Byte) As Integer
        客户端发送互斥标志.WaitOne()    '申请资源

        If SendData.Length > 65535 Then
            客户端发送互斥标志.Set()    '释放资源
            ClientSendData = -1
            Exit Function
        End If

        If 客户端状态 = 0 Then
            Try
                If 地址信息.IPV4地址校验(IP) = False Or 地址信息.端口号校验(Port) = False Then
                    客户端发送互斥标志.Set()    '释放资源
                    ClientSendData = -1
                    Exit Function
                End If
                客户端套接字 = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
                客户端点 = New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IP), Port)
                客户端套接字.Connect(客户端点)
                客户端接收线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 客户端接收线程方法))
                客户端接收线程.IsBackground = True
                客户端接收线程.Start()
            Catch ex As Exception
                断开操作()
                客户端发送互斥标志.Set()    '释放资源
                ClientSendData = -2
                Exit Function
            End Try
            客户端状态 = 1
        End If


        Try
            '客户端套接字.SendBufferSize = 0 '发送缓存为0，阻塞发送
            ClientSendData = 客户端套接字.Send(SendData)
            'socket.BeginSend 函数中的 AsyncCallback 是一个发送完后触发的委托， 该委托可实现如下：
            'void asyncCallback(IAsyncResult ar)
            '{
            'Console.write("发送完毕");
            '}
        Catch ex As Exception
            断开操作()
            客户端发送互斥标志.Set()    '释放资源
            ClientSendData = -3
            Exit Function
        End Try
        客户端发送互斥标志.Set()    '释放资源
    End Function




    ''' <summary>
    ''' 客户端发送数据
    ''' </summary>
    ''' <param name="SendData">待发送数据数组，字节数据长度不可大于65535</param>
    ''' <returns>小于0表示发送错误 或 服务器不存在  大于0的为实际的发送字节数</returns>
    ''' <remarks></remarks>
    Public Function ClientSendData(ByVal SendData() As Byte) As Integer
        客户端发送互斥标志.WaitOne()    '申请资源

        If SendData.Length > 65535 Or 客户端状态 = 0 Then
            客户端发送互斥标志.Set()    '释放资源
            ClientSendData = -1
            Exit Function
        End If

        Try
            '客户端套接字.SendBufferSize = 0 '发送缓存为0，阻塞发送
            ClientSendData = 客户端套接字.Send(SendData)
        Catch ex As Exception
            断开操作()
            客户端发送互斥标志.Set()    '释放资源
            ClientSendData = -2
            Exit Function
        End Try
        客户端发送互斥标志.Set()    '释放资源
    End Function

    ''' <summary>
    ''' 客户端发送数据
    ''' </summary>
    ''' <param name="SendData">待发送数据数组，字节数据长度不可大于65535</param>
    ''' <param name="SDL">发送字节数</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ClientSendData(ByVal SendData() As Byte, ByVal SDL As UInteger) As Integer
        If SDL = 0 Then
            ClientSendData = 0
            'MsgBox("1")
            Exit Function
        End If
        客户端发送互斥标志.WaitOne()    '申请资源

        If SendData.Length > 65535 Or 客户端状态 = 0 Then
            客户端发送互斥标志.Set()    '释放资源
            ClientSendData = -1
            'MsgBox("2")
            Exit Function
        End If

        Try
            Dim sd(SDL - 1) As Byte
            For n As Integer = 0 To SDL - 1 Step 1
                sd(n) = SendData(n)
            Next
            '客户端套接字.SendBufferSize = 0 '发送缓存为0，阻塞发送
            ClientSendData = 客户端套接字.Send(sd)
        Catch ex As Exception
            断开操作()
            客户端发送互斥标志.Set()    '释放资源
            ClientSendData = -2
            'MsgBox("4")
            Exit Function
        End Try
        客户端发送互斥标志.Set()    '释放资源
    End Function

    ''' <summary>
    ''' 非阻塞型连接服务器
    ''' </summary>
    ''' <param name="IP"></param>
    ''' <param name="Port"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NonBlockConnectServer(ByVal IP As String, ByVal Port As UInteger) As Boolean

        If 地址信息.IPV4地址校验(IP) = False Or 地址信息.端口号校验(Port) = False Then
            NonBlockConnectServer = False
            Exit Function
        End If

        连接IP串 = IP
        连接端口 = Port

        客户端连接线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 客户端连接线程方法))
        客户端连接线程.IsBackground = True
        客户端连接线程.Start()

        NonBlockConnectServer = True
    End Function

    ''' <summary>
    ''' 阻塞型连接服务器
    ''' </summary>
    ''' <param name="IP">服务器的IP地址--如（"192.168.1.2"）</param>
    ''' <param name="Port">服务器的通信端口--如（8080）</param>
    ''' <returns>True:连接服务器成功 False:连接服务器失败</returns>
    ''' <remarks></remarks>
    Public Function ConnectServer(ByVal IP As String, ByVal Port As UInteger) As Boolean
        If 地址信息.IPV4地址校验(IP) = False Or 地址信息.端口号校验(Port) = False Then
            ConnectServer = False
            Exit Function
        End If

        断开操作()
        Try
            客户端套接字 = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
            客户端点 = New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IP), Port)
            客户端套接字.Connect(客户端点)
            客户端接收线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 客户端接收线程方法))
            客户端接收线程.IsBackground = True
            客户端接收线程.Start()
            'RaiseEvent ConnectEvent()
        Catch ex As Exception
            断开操作()
            RaiseEvent ConnectFailEvent()
            ConnectServer = False
            Exit Function
        End Try
        客户端状态 = 1
        ConnectServer = True

    End Function

    ''' <summary>
    ''' 停止正在连接的操作
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub StopConnect()
        If 客户端套接字 IsNot Nothing Then
            客户端套接字.Close()
        End If
        If 客户端连接线程.IsAlive = True Then
            客户端连接线程.Abort()
        End If
        If 客户端接收线程.IsAlive = True Then
            客户端接收线程.Abort()
        End If
        客户端连接线程 = Nothing
        客户端接收线程 = Nothing
        'If 客户端连接线程 IsNot Nothing Then
        '    客户端连接线程.Abort()
        'End If
        'If 客户端接收线程 IsNot Nothing Then
        '    客户端接收线程.Abort()
        'End If
    End Sub

    ''' <summary>
    ''' 断开连接
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ClientClose()
        断开操作()
        RaiseEvent DisConnectEvent()
    End Sub








    '****************************以下为内部方法****************************
    '断开，重新连接时，如果原来Socket的发送缓存里面还有数据未发完，此时重连接，就会将原来的对象释放掉。
    '会出现数据丢失的情况!!!!
    Private Sub 断开操作()
        If 客户端套接字 IsNot Nothing Then
            '客户端套接字.Close()

            '客户端套接字.Shutdown(Net.Sockets.SocketShutdown.Both)'具说这个可以保证数据发送完成了再关闭
            If 客户端套接字.Connected = True Then
                客户端套接字.Disconnect(False) '此处不能用Close，因为Close会释放资源，如果此时发送缓存里还有数据未发出，将会造成数据丢失
            Else
                客户端套接字.Close()
            End If
        End If 'jj
        客户端套接字 = Nothing
        客户端点 = Nothing
        客户端状态 = 0
        If 客户端接收线程 IsNot Nothing Then
            '如果客户端接收线程存在的话
            客户端接收线程.Abort() '终止该线程
        End If
    End Sub

    Private Sub 客户端连接线程方法()
        断开操作()
        Try
            客户端套接字 = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
            客户端点 = New System.Net.IPEndPoint(System.Net.IPAddress.Parse(连接IP串), 连接端口)
            客户端套接字.Connect(客户端点)
            客户端接收线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 客户端接收线程方法))
            客户端接收线程.IsBackground = True
            客户端接收线程.Start()
            'RaiseEvent ConnectEvent()
        Catch ex As Exception
            断开操作()
            RaiseEvent ConnectFailEvent()
            Exit Sub
        End Try
        客户端状态 = 1
    End Sub

    Private Sub 客户端接收线程方法()
        Dim receflag As Boolean = True
        Dim errflag As Boolean = False
        Dim recedata(1023) As Byte
        Dim recelong As ULong

        RaiseEvent ConnectEvent()

        Do While receflag
            Try
                errflag = False

                'recelong = 客户端套接字.Receive(recedata, 1024, Net.Sockets.SocketFlags.None)
                recelong = 客户端套接字.Receive(recedata)

                If recelong > 0 Then
                    RaiseEvent ClientReceDataEvent(recedata, recelong)
                Else
                    errflag = True
                End If
            Catch ex As Exception
                errflag = True
            End Try

            If errflag = True Then
                receflag = False
                RaiseEvent DisConnectEvent()
                断开操作()
            End If
            Threading.Thread.Sleep(1)
        Loop

        '需要判断一接入，马上退出的情况---->触发连接失败事件ConnectFailEvent ???? EnjoinConnectEvent ？？

    End Sub

    Private Sub 自身复位()
        断开操作()
        客户端发送互斥标志 = Nothing
        地址信息.Dispose()
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                自身复位()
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
