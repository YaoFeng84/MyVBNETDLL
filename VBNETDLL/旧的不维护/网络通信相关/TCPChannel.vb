Class TCPChannel
    Implements IDisposable

    '***************** 公共事件申明 *************************
    '左侧服务端相关事件
    Public Event StartListenEvent()
    Public Event StopListenEvent()
    Public Event UserConnectEvent(ByVal cip As String, ByVal cport As String)
    Public Event UserDisconnectEvent()

    '右侧客户端相关事件
    Public Event LinkingEvent()
    Public Event LinkSuccessEvent()
    Public Event LinkFailEvent()
    Public Event LinkCloseEvent()
    Public Event RemoteParaErrEvent()

    '***************** 公共属性申明 *************************


    '***************** 内部变量申明 ************************
    '共有变量相关
    Private AddOpr As InterIPMACClass = Nothing
    Private Const MaxByte As Integer = 1023
    '左侧服务端相关属性
    Private ListenIP As String = ""
    Private ListenPort As String = ""
    Private ListenSocket As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private ServerSocket As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private ServerThread As System.Threading.Thread = Nothing   '建立一个服务端执行线程
    Private ServerSocketLinkStatus As Boolean = False

    '右侧客户端相关属性
    Private RemoteIP As String = ""
    Private RemotePort As String = ""
    Private ClientSocket As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private ClientThread As System.Threading.Thread = Nothing   '建立一个客户端执行线程
    Private ClientSocketLinkStatus As Boolean = False


    '*************************公共方法和函数***************************
    Sub New()
        自身复位()
    End Sub

    Public Function Open(ByVal Lip As String, ByVal Lport As String) As Integer

        If AddOpr Is Nothing Then
            AddOpr = New InterIPMACClass
        End If

        If AddOpr.IPV4地址校验(Lip) = False Then
            Open = -1
            Exit Function
        End If
        If AddOpr.端口号校验(Lport) = False Then
            Open = -2
            Exit Function
        End If

        ListenIP = Lip
        ListenPort = Lport

        If ServerThread Is Nothing Then
            ServerThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ServerThreadFun))
            ServerThread.IsBackground = True
            ServerThread.Start()
        End If

        If ClientThread Is Nothing Then
            ClientThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ClientThreadFun))
            ClientThread.IsBackground = True
            ClientThread.Start()
        End If

        Open = 0
    End Function

    Public Function ModifyRemoteInf(ByVal Rip As String, ByVal Rport As String) As Integer
        Dim ips As Boolean = False
        Dim ports As Boolean = False

        '判断是否一样
        If StrComp(Rip, RemoteIP, CompareMethod.Text) = 0 And StrComp(Rport, RemotePort, CompareMethod.Text) = 0 Then
            '一样的
            ModifyRemoteInf = 0
            Exit Function
        End If

        If AddOpr.IPV4地址校验(Rip) = False Then
            ModifyRemoteInf = -1
            Exit Function
        End If

        If AddOpr.端口号校验(Rport) = False Then
            ModifyRemoteInf = -2
            Exit Function
        End If

        RemoteIP = Rip
        RemotePort = Rport

        If ClientThread IsNot Nothing Then
            ClientThread.Abort()
            ClientThread = Nothing
        End If

        If ClientSocket IsNot Nothing Then
            ClientSocket.Close()
            ClientSocket = Nothing
        End If

        System.Threading.Thread.Sleep(600)

        'MsgBox("重新启动客户端线程")

        ClientThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ClientThreadFun))
        ClientThread.IsBackground = True
        ClientThread.Start()

        ModifyRemoteInf = 0
    End Function

    Public Function Close() As Integer
        自身复位()
        Close = 0
    End Function

    '****************************以下为内部方法****************************
    Private Sub ServerThreadFun()
        Dim loopflag As Boolean = True
        Dim rd(MaxByte) As Byte
        Dim rl As Integer
        Dim sedn As Integer

        If ListenSocket Is Nothing Then
            ListenSocket = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
            ListenSocket.Bind(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(ListenIP), CInt(ListenPort)))
        End If

        While loopflag = True
            ServerSocketLinkStatus = False
            ListenSocket.Listen(0)
            RaiseEvent StartListenEvent()
            ServerSocket = ListenSocket.Accept()
            RaiseEvent UserConnectEvent(ServerSocket.RemoteEndPoint.ToString().Split(":")(0), ServerSocket.RemoteEndPoint.ToString().Split(":")(1))
            ServerSocketLinkStatus = True
            rl = 1

            While rl > 0
                Try
                    rl = ServerSocket.Receive(rd)
                Catch ex As Exception
                    rl = -1
                End Try

                If rl > 0 Then
                    While ClientSocketLinkStatus = False
                        System.Threading.Thread.Sleep(10)
                    End While
                    ClientSocket.SendBufferSize = 0
                    'ClientSocket.SendTimeout = 8000
                    Try
                        sedn = 0
                        sedn = ClientSocket.Send(rd, rl, Net.Sockets.SocketFlags.None)
                        If sedn <> rl Then
                            '发送出错了!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                            MsgBox("出错1----" & sedn.ToString)
                        End If
                    Catch ex As Exception
                        '发送出错了!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                        MsgBox("出错2----" & sedn.ToString)
                    End Try

                Else
                    '断开
                    ServerSocket.Close()
                    ServerSocket = Nothing
                    RaiseEvent UserDisconnectEvent()
                End If

            End While


            '------------ 休眠 ------------------
            System.Threading.Thread.Sleep(10)
        End While

        RaiseEvent StopListenEvent()

    End Sub

    Private Sub ClientThreadFun()
        Dim loopflag As Boolean = True
        Dim rd(MaxByte) As Byte
        Dim rl As Integer

        'MsgBox("客户端线程运行")

        If ClientSocket Is Nothing Then
            ClientSocket = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
        End If

        While loopflag = True
            ClientSocketLinkStatus = False '未连接标志
            '------------ 等待服务端Socket状态为真（有用户接入） ------------------
            While ServerSocketLinkStatus = False
                System.Threading.Thread.Sleep(10)
            End While

            '------------ 检查远程服务器连接参数 ------------------
            While AddOpr.IPV4地址校验(RemoteIP) = False
                System.Threading.Thread.Sleep(10)
                RaiseEvent RemoteParaErrEvent()
            End While

            While AddOpr.端口号校验(RemotePort) = False
                System.Threading.Thread.Sleep(10)
                RaiseEvent RemoteParaErrEvent()
            End While

            '------------ 连接远程服务器 ------------------
            Try
                RaiseEvent LinkingEvent()
                ClientSocket.Connect(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(RemoteIP), CInt(RemotePort)))
                ClientSocketLinkStatus = True '置已连接标志
            Catch ex As Exception
                '连接失败
                RaiseEvent LinkFailEvent() '触发连接失败事件
            End Try

            '------------ 远程服务器连接成功 ------------------
            If ClientSocketLinkStatus = True Then
                '连接成功
                RaiseEvent LinkSuccessEvent() '触发连接成功事件
                rl = 1

                While rl > 0
                    Try
                        rl = ClientSocket.Receive(rd)
                        'While True
                        '    System.Threading.Thread.Sleep(10)
                        'End While
                    Catch ex As Exception
                        MsgBox("出错5")
                        rl = -1
                    End Try

                    If rl > 0 Then
                        '收到数据
                        If ServerSocketLinkStatus = True Then
                            '服务端Socket有用户接入
                            ServerSocket.SendBufferSize = 0
                            ServerSocket.SendTimeout = 0
                            Try
                                If ServerSocket.Send(rd, rl, Net.Sockets.SocketFlags.None) <> rl Then
                                    '发送出错了!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                                    MsgBox("出错3")
                                End If
                            Catch ex As Exception
                                MsgBox("出错4")
                            End Try

                        Else
                            '服务端Socket无用户接入
                            ClientSocket.Disconnect(True) '断开与远程的连接
                            rl = -2
                        End If
                    Else
                        '出错了
                        RaiseEvent LinkCloseEvent()
                    End If
                End While
            End If

            '------------ 休眠 ------------------
            System.Threading.Thread.Sleep(10)
        End While



    End Sub










    Private Sub 自身复位()
        '服务端相关
        If ServerThread IsNot Nothing Then
            ServerThread.Abort()
            ServerThread = Nothing
        End If
        If ListenSocket IsNot Nothing Then
            ListenSocket.Close()
            ListenSocket = Nothing
        End If
        If ServerSocket IsNot Nothing Then
            ServerSocket.Close()
            ServerSocket = Nothing
        End If
        ServerSocketLinkStatus = False
        ListenIP = ""
        ListenPort = ""

        '客户端相关
        If ClientThread IsNot Nothing Then
            ClientThread.Abort()
            ClientThread = Nothing
        End If
        If ClientSocket IsNot Nothing Then
            ClientSocket.Close()
            ClientSocket = Nothing
        End If
        ClientSocketLinkStatus = False
        RemoteIP = ""
        RemotePort = ""
        '
        If AddOpr IsNot Nothing Then
            AddOpr.Dispose()
            AddOpr = Nothing
        End If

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
