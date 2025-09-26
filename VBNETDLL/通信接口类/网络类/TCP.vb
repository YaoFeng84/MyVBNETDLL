Public Class TCP
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    ' TCPC 和 TCPS同类
    ' 当用于TCPS时，实例化一个类，就启动侦听，当有接入后，本类进入接收数据状态；而要继续侦听时，可以再次用本类实例化一个新对象，重新启动侦听
    '
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Structure TCPCConnectPara 'TCPC连接参数
        Dim rip As String
        Dim rport As String
    End Structure

    Public Enum SocketLinkStatus 'Sock状态
        未连接
        侦听中
        连接中
        断开中
        连接
    End Enum
    Public Enum TCPSendStatus 'TCP发送状态
        待发字节数为0或启动成功 = 0
        未实例化 = -1
        未连接 = -2
        连接关闭中 = -3
        上次异步发送未完成 = -4
        启动异步发送失败 = -5
        阻塞发送失败 = -6
    End Enum
    Public Event StartListenEvent()
    Public Event ListenFailEvent() '侦听失败事件
    Public Event ConnectSuccessEvent(ByVal ip As String, ByVal port As String) '连接成功事件 客户端接入 或 连接上服务端
    Public Event ConnectFailEvent() '连接失败事件 连接服务端失败
    Public Event ReceDataEvent(ByVal rp() As Byte, ByVal rl As UInteger)
    ''' <summary>
    ''' 断开事件
    ''' </summary>
    ''' <param name="closemode">等于0:对端断开 -1:接收错误断开 -2:接收异常断开 -3:手(主)动断开</param>
    ''' <remarks></remarks>
    Public Event CloseEvent(ByVal closemode As Integer)
    'Public Event CloseEvent()

    '异步发送相关
    Public Event SendDataCompleteEvent(ByVal sn As Integer, ByVal inf As String) '数据发送无成事件，异步发送专用（sn:已发送的字节数 ini:错误信息）
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private Enum TheardPType
        Listen
        Connect
        Receive
        EndP
    End Enum

    Private TCPSockSendMutex As System.Threading.AutoResetEvent = Nothing 'TCP发送资源互斥
    Private TCPSock As System.Net.Sockets.Socket = Nothing '通讯套接字
    Private TCPSockPageSize As UInteger = 1024 '单次包大小默认1024
    Private TCPSockLinkFlag As Boolean = False  '连接标志 True:表示连接 False:表示未连接
    Private TCPSockStatus As SocketLinkStatus = SocketLinkStatus.未连接
    Private CtrlThread As System.Threading.Thread = Nothing '控制线程
    Private CtrlThread_Flag As TheardPType = TheardPType.EndP
    Private IPS As String = ""
    Private PORTS As String = ""

    '异步发送相关
    Private AsyncSendFlag As Boolean = False  '异步发送标志 True:异步发送中 False:空闲
    Private AsyncSendNum As Integer = 0 '异步发送字节数

    '
    'Private WithEvents ConnectListenTimer As System.Timers.Timer '连接侦听定时器，主要目的是可以这现在断开的线程中可以重启连接或侦听操作
    'Private OprFlag As TheardPType
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    '构造函数
    Sub New()

    End Sub

    Sub New(ByVal packagesize As UInteger)
        If packagesize <= 0 Then
            packagesize = 1024
        End If
        TCPSockPageSize = packagesize
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 返回Socket连接状态
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TCPSocketStatus() As SocketLinkStatus
        TCPSocketStatus = TCPSockStatus
    End Function

    ''' <summary>
    ''' 非阻塞启动侦听
    ''' </summary>
    ''' <param name="lip">本地IP</param>
    ''' <param name="lport">侦听端口</param>
    ''' <returns>True:启动侦听成功 False:启动侦听失败</returns>
    ''' <remarks></remarks>
    Public Function StartListen_NonBlock(ByVal lip As String, ByVal lport As String) As Boolean
        StartListen_NonBlock = False
        TCPSockStatus = SocketLinkStatus.未连接
        Dim netobj As New MyDll.NetOther

        If netobj.CheckIsNetIP(lip) = False Then
            netobj.Dispose()
            Exit Function
        End If

        If netobj.CheckIsNetPort(lport) = False Then
            netobj.Dispose()
            Exit Function
        End If
        netobj.Dispose()

        SelfReset()
        IPS = lip
        PORTS = lport

        CtrlThread_InitAndStart(TheardPType.Listen)
        'OprFlag = TheardPType.Listen
        'ConnectListenTimer_InitAndStart()

        StartListen_NonBlock = True
    End Function

    ''' <summary>
    ''' 非阻塞启动连接服务器
    ''' </summary>
    ''' <param name="rip">远程IP</param>
    ''' <param name="rport">远程端口号</param>
    ''' <returns>True:启动连接成功 False:启动连接失败</returns>
    ''' <remarks></remarks>
    Public Function StartConnect_NonBlock(ByVal rip As String, ByVal rport As String) As Boolean
        StartConnect_NonBlock = False
        TCPSockStatus = SocketLinkStatus.未连接
        Dim netobj As New MyDll.NetOther

        If netobj.CheckIsNetIP(rip) = False Then
            netobj.Dispose()
            Exit Function
        End If

        If netobj.CheckIsNetPort(rport) = False Then
            netobj.Dispose()
            Exit Function
        End If
        netobj.Dispose()

        SelfReset()
        IPS = rip
        PORTS = rport

        CtrlThread_InitAndStart(TheardPType.Connect)
        'OprFlag = TheardPType.Connect
        'ConnectListenTimer_InitAndStart()

        StartConnect_NonBlock = True
    End Function

    ''' <summary>
    ''' 非阻塞启动连接服务器
    ''' </summary>
    ''' <param name="cp">连接参数</param>
    ''' <returns>True:启动连接成功 False:启动连接失败</returns>
    ''' <remarks></remarks>
    Public Function StartConnect_NonBlock(ByVal cp As TCPCConnectPara) As Boolean
        StartConnect_NonBlock = False
        TCPSockStatus = SocketLinkStatus.未连接
        Dim rip As String = cp.rip
        Dim rport As String = cp.rport
        Dim netobj As New MyDll.NetOther

        If netobj.CheckIsNetIP(rip) = False Then
            netobj.Dispose()
            Exit Function
        End If

        If netobj.CheckIsNetPort(rport) = False Then
            netobj.Dispose()
            Exit Function
        End If
        netobj.Dispose()

        SelfReset()
        IPS = rip
        PORTS = rport

        CtrlThread_InitAndStart(TheardPType.Connect)
        'OprFlag = TheardPType.Connect
        'ConnectListenTimer_InitAndStart()

        StartConnect_NonBlock = True
    End Function

    ''' <summary>
    ''' 启动异步非阻塞发送
    ''' </summary>
    ''' <param name="sp">待发数据数组</param>
    ''' <param name="offset">待发数据在数组中的起始偏移字节数</param>
    ''' <param name="sl">待发数据字节数</param>
    ''' <returns>
    ''' 小于0：启动发送失败（参考TCPSendStatus）
    ''' 等于0：待发字节数为0或启动成功
    ''' </returns>
    ''' <remarks></remarks>
    Public Function SendData_NonBlock(ByVal sp() As Byte, ByVal offset As UInteger, ByVal sl As UInteger) As TCPSendStatus
        TCPSockSendMutex.WaitOne() '申请资源
        SendData_NonBlock = TCPSendStatus.待发字节数为0或启动成功
        If sl > 0 Then
            SendData_NonBlock = TCPSendStatus.未实例化
            If TCPSock IsNot Nothing Then
                SendData_NonBlock = TCPSendStatus.未连接
                If TCPSock.Connected = True Then
                    SendData_NonBlock = TCPSendStatus.连接关闭中
                    If TCPSockLinkFlag = True Then
                        SendData_NonBlock = TCPSendStatus.上次异步发送未完成
                        If AsyncSendFlag = False Then
                            Try
                                AsyncSendFlag = True
                                TCPSock.BeginSend(sp, offset, sl, Net.Sockets.SocketFlags.None, New AsyncCallback(AddressOf SendCallBack), TCPSock)
                                '启动发送成功
                                SendData_NonBlock = TCPSendStatus.待发字节数为0或启动成功
                            Catch ex As Exception
                                '启动发送失败
                                SendData_NonBlock = TCPSendStatus.启动异步发送失败
                                AsyncSendFlag = False
                            End Try
                        End If
                    End If
                End If
            End If
        End If
        TCPSockSendMutex.Set() '释放资源
    End Function

    ''' <summary>
    ''' 阻塞型发送数据
    ''' </summary>
    ''' <param name="sp">待发数据数组</param>
    ''' <param name="sl">待发数据字节数</param>
    ''' <returns>
    ''' 小于0：发送失败（参考TCPSendStatus） 
    ''' 等于0：发送字节数为0
    ''' 大于0：实际发送字节数
    ''' </returns>
    ''' <remarks></remarks>
    Public Function SendData(ByVal sp() As Byte, ByVal sl As UInteger) As Integer
        TCPSockSendMutex.WaitOne() '申请资源
        SendData = TCPSendStatus.待发字节数为0或启动成功
        If sl > 0 Then
            SendData = TCPSendStatus.未实例化
            If TCPSock IsNot Nothing Then
                SendData = TCPSendStatus.未连接
                If TCPSock.Connected = True Then
                    SendData = TCPSendStatus.连接关闭中
                    If TCPSockLinkFlag = True Then
                        Try
                            SendData = TCPSock.Send(sp, CInt(sl), Net.Sockets.SocketFlags.None)
                        Catch ex As Exception
                            SendData = TCPSendStatus.阻塞发送失败
                        End Try
                    End If
                End If
            End If
        End If
        TCPSockSendMutex.Set() '释放资源
    End Function

    ''' <summary>
    ''' 阻塞型发送数据
    ''' </summary>
    ''' <param name="sp">待发数据数组</param>
    ''' <param name="offset">待发数据在数组中的起始偏移字节数</param>
    ''' <param name="sl">待发数据字节数</param>
    ''' <returns>
    ''' 小于0：发送失败（参考TCPSendStatus） 
    ''' 等于0：发送字节数为0
    ''' 大于0：实际发送字节数
    ''' </returns>
    ''' <remarks></remarks>
    Public Function SendData(ByVal sp() As Byte, ByVal offset As UInteger, ByVal sl As UInteger) As Integer
        Try
            TCPSockSendMutex.WaitOne() '申请资源
        Catch ex As Exception
        End Try

        SendData = TCPSendStatus.待发字节数为0或启动成功
        If sl > 0 Then
            SendData = TCPSendStatus.未实例化
            If TCPSock IsNot Nothing Then
                SendData = TCPSendStatus.未连接
                If TCPSock.Connected = True Then
                    SendData = TCPSendStatus.连接关闭中
                    If TCPSockLinkFlag = True Then
                        Try
                            SendData = TCPSock.Send(sp, offset, CInt(sl), Net.Sockets.SocketFlags.None)
                        Catch ex As Exception
                            SendData = TCPSendStatus.阻塞发送失败
                        End Try
                    End If
                End If
            End If
        End If

        Try
            TCPSockSendMutex.Set() '释放资源
        Catch ex As Exception
        End Try
    End Function

    ''' <summary>
    ''' 关闭（连接状态-->断开  正在侦听-->停止侦听   正在连接-->停止连接）
    ''' 如果有连接，则发送挥手请求，等对端确认后
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Close()
        If TCPSock IsNot Nothing Then
            If TCPSock.Connected = True Then
                TCPSockStatus = SocketLinkStatus.断开中
                '发送关闭挥手请求
                Try
                    TCPSock.Shutdown(Net.Sockets.SocketShutdown.Both)
                Catch ex As Exception
                End Try
                '本地不执行Close 或 Disconnect，因为不知道发送线路中是否还有没有数据未发送完成
                '故此时只发挥手请求，等待对端确认，对端确认后，由接收线程收到字节数为0，就会退出并释放资源
                '注意：挥手请求一发送，Sock进入不可逆的关闭状态，只能等着对端关闭了
                TCPSockLinkFlag = False '不可发送
            Else
                SelfReset()
                TCPSockStatus = SocketLinkStatus.未连接
                RaiseEvent CloseEvent(-3)
                'RaiseEvent CloseEvent()
            End If
        End If
    End Sub

    ''' <summary>
    ''' 关闭（连接状态-->断开  正在侦听-->停止侦听   正在连接-->停止连接）
    ''' 如果有连接，马上断开，不管是否有数据未发送完成
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CloseNow()
        If TCPSock IsNot Nothing Then
            SelfReset()
            TCPSockStatus = SocketLinkStatus.未连接
            RaiseEvent CloseEvent(-3)
            'RaiseEvent CloseEvent()
        End If
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '-------------- ConnectListenTimer相关 ---------
    'Private Sub ConnectListenTimer_InitAndStart()
    '    ConnectListenTimer_Dispose()
    '    ConnectListenTimer = New System.Timers.Timer
    '    AddHandler ConnectListenTimer.Elapsed, AddressOf ConnectListenTimer_TimeOutEvent
    '    ConnectListenTimer.Enabled = True
    '    ConnectListenTimer.Interval = 500
    '    ConnectListenTimer.Start()
    'End Sub

    'Private Sub ConnectListenTimer_Dispose()
    '    If ConnectListenTimer IsNot Nothing Then
    '        ConnectListenTimer.Stop()
    '        RemoveHandler ConnectListenTimer.Elapsed, AddressOf ConnectListenTimer_TimeOutEvent
    '        ConnectListenTimer.Dispose()
    '    End If
    '    ConnectListenTimer = Nothing
    'End Sub

    'Private Sub ConnectListenTimer_TimeOutEvent(ByVal source As System.Object, ByVal e As System.Timers.ElapsedEventArgs)
    '    ConnectListenTimer.Stop()
    '    CtrlThread_InitAndStart(OprFlag)
    'End Sub

    '-------------- TCPSock相关 --------------------
    Private Sub TCPSock_Init()
        TCPSock_Dispose()
        TCPSock = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
        TCPSockStatus = SocketLinkStatus.未连接
    End Sub

    Private Sub TCPSock_Dispose()
        If TCPSock IsNot Nothing Then
            Try
                TCPSock.Shutdown(Net.Sockets.SocketShutdown.Both)
            Catch ex As Exception
            End Try
        End If
        If TCPSock IsNot Nothing Then
            Try
                TCPSock.Close()
            Catch ex As Exception
            End Try
        End If
        TCPSockStatus = SocketLinkStatus.未连接
        TCPSock = Nothing
    End Sub

    '非阻塞发送数据的回调函数
    Private Sub SendCallBack(ByVal ar As IAsyncResult)
        Dim socket As System.Net.Sockets.Socket = CType(ar.AsyncState, System.Net.Sockets.Socket)
        Try
            Dim bytesSent As Integer = socket.EndSend(ar)
            '处理发送成功的逻辑
            AsyncSendNum = bytesSent
            RaiseEvent SendDataCompleteEvent(bytesSent, "")
            'Console.WriteLine("Sent {0} bytes", bytesSent)
        Catch ex As Exception
            '处理发送失败的逻辑
            AsyncSendNum = 0
            RaiseEvent SendDataCompleteEvent(0, ex.ToString)
            'Console.WriteLine(ex.ToString())
        End Try

        '异发发送完成
        AsyncSendFlag = False
    End Sub

    '---------- TCPSockSendMutex相关 -----------------
    Private Sub TCPSockSendMutex_Init()
        TCPSockSendMutex_Dispose()
        TCPSockSendMutex = New System.Threading.AutoResetEvent(True)
    End Sub

    Private Sub TCPSockSendMutex_Dispose()
        TCPSockSendMutex = Nothing
    End Sub


    '---------- CtrlThread相关 ------------------------
    Private Sub CtrlThread_InitAndStart(ByVal tf As TheardPType)
        CtrlThread_Dispose()
        CtrlThread_Flag = tf
        CtrlThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf CtrlThread_Method))
        CtrlThread.IsBackground = True
        CtrlThread.Start()
    End Sub

    Private Sub CtrlThread_Dispose()
        CtrlThread_Flag = TheardPType.EndP
        If CtrlThread IsNot Nothing Then
            'MsgBox("E1")
            If CtrlThread.IsAlive = True Then
                'MsgBox("E2")
                Try
                    CtrlThread.Abort()
                Catch ex As Exception
                    'MsgBox("E222~")
                End Try

                'MsgBox("E3")
            End If
        End If
        'MsgBox("E4")
        CtrlThread_Flag = TheardPType.EndP
        CtrlThread = Nothing
    End Sub

    Private Sub CtrlThread_Method()
        Dim recedata(TCPSockPageSize - 1) As Byte
        Dim closemode As Integer
        Dim recelong As ULong
        Dim receerr As Boolean = False
        'MsgBox("1")
        TCPSockSendMutex_Init()
        'MsgBox("2")
        TCPSock_Init()
        'MsgBox("3")
        If CtrlThread_Flag = TheardPType.Listen Then
            '侦听
            'MsgBox("4")
            CtrlThread_Flag = TheardPType.Receive

            RaiseEvent StartListenEvent() '触发侦听事件
            TCPSockStatus = SocketLinkStatus.侦听中
            'MsgBox("4")
            Try
                TCPSock.Bind(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IPS), CInt(PORTS)))
                TCPSock.Listen(0) '开始侦听(执行该语句时，如果有安全软件，则会在安全软件允许侦听后，再往下执行)
            Catch ex As Exception
                TCPSockStatus = SocketLinkStatus.未连接
                RaiseEvent ListenFailEvent()
                Exit Sub
            End Try

            Dim SockTemp As System.Net.Sockets.Socket = Nothing ' TCPSock.Accept()

            Try
                SockTemp = TCPSock.Accept() '等待接入（阻塞着，有接入后，退出阻塞）
            Catch ex As Exception
                TCPSockStatus = SocketLinkStatus.未连接
                RaiseEvent ListenFailEvent()
                Exit Sub
            End Try

            Try
                TCPSock.Close()
            Catch ex As Exception
            End Try
            TCPSock = SockTemp
            RaiseEvent ConnectSuccessEvent(TCPSock.RemoteEndPoint.ToString.Split(":")(0), TCPSock.RemoteEndPoint.ToString.Split(":")(1))
        ElseIf CtrlThread_Flag = TheardPType.Connect Then
            '连接
            TCPSockStatus = SocketLinkStatus.连接中
            CtrlThread_Flag = TheardPType.Receive
            Try
                TCPSock.Connect(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IPS), CInt(PORTS))) '阻塞连接，
                RaiseEvent ConnectSuccessEvent(TCPSock.RemoteEndPoint.ToString.Split(":")(0), TCPSock.RemoteEndPoint.ToString.Split(":")(1))
            Catch ex As Exception
                '连接失败
                TCPSockStatus = SocketLinkStatus.未连接
                CtrlThread_Flag = TheardPType.EndP
                RaiseEvent ConnectFailEvent()
            End Try

        Else
            '其他
            CtrlThread_Flag = TheardPType.EndP
        End If

        'MsgBox("5")


        If CtrlThread_Flag = TheardPType.Receive Then
            TCPSockLinkFlag = True
            TCPSockStatus = SocketLinkStatus.连接

            While CtrlThread_Flag = TheardPType.Receive

                Threading.Thread.Sleep(1)
                Try
                    receerr = True
                    recelong = TCPSock.Receive(recedata)
                    If recelong > 0 Then
                        receerr = False
                        '服务端_接收字节数 += recelong
                        RaiseEvent ReceDataEvent(recedata, recelong)
                    ElseIf recelong = 0 Then
                        '对端断开
                        'MsgBox("对端断开了")
                        closemode = 0
                        'RaiseEvent CloseEvent()
                        'RaiseEvent CloseEvent(0)
                    Else
                        '错误断开
                        closemode = -1
                        'RaiseEvent CloseEvent()
                        'RaiseEvent CloseEvent(-1)
                        'MsgBox("错误断开了")
                    End If
                Catch ex As Exception
                    closemode = -2
                    'RaiseEvent CloseEvent()
                    'RaiseEvent CloseEvent(-2)
                End Try

                If receerr = True Then
                    '客户端断开了 或 异常
                    'MsgBox("断开了....")
                    RaiseEvent CloseEvent(closemode)
                    TCPSock_Dispose()

                    'If TCPSock IsNot Nothing Then
                    '    Try
                    '        TCPSock.Shutdown(Net.Sockets.SocketShutdown.Both)
                    '        MsgBox("双向关闭成功")
                    '    Catch ex As Exception
                    '        MsgBox("关双向异常")
                    '    End Try
                    'End If
                    'MsgBox("1")
                    'If TCPSock IsNot Nothing Then
                    '    Try
                    '        TCPSock.Close()
                    '        MsgBox("Close成功")
                    '    Catch ex As Exception
                    '        MsgBox("关Close异常")
                    '    End Try
                    'End If
                    'MsgBox("2")
                    'TCPSockStatus = SocketLinkStatus.未连接
                    'TCPSock = Nothing
                    'MsgBox("3")

                    TCPSockStatus = SocketLinkStatus.未连接
                    CtrlThread_Flag = TheardPType.EndP
                End If
            End While
            'MsgBox("退出了....")
        End If

        TCPSockLinkFlag = False
        AsyncSendFlag = False

    End Sub

    '------------ 其他 ------------------------------
    Private Sub SelfReset()
        'ConnectListenTimer_Dispose()
        TCPSock_Dispose()
        CtrlThread_Dispose()
        TCPSockSendMutex_Dispose()
        CtrlThread_Flag = TheardPType.EndP
        TCPSockLinkFlag = False
        AsyncSendFlag = False
        TCPSockStatus = SocketLinkStatus.未连接
        IPS = ""
        PORTS = ""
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




' ''' <summary>
' ''' 异步阻塞发送
' ''' </summary>
' ''' <param name="sp">待发数据数组</param>
' ''' <param name="offset">待发数据在数组中的起始偏移字节数</param>
' ''' <param name="sl">待发数据字节数</param>
' ''' <returns>
' ''' 小于0：发送失败（参考TCPSendStatus）
' ''' 等于0：待发字节数为0
' ''' 大于0：具体发送字节数
' ''' </returns>
' ''' <remarks></remarks>
'Public Function SendData_Async(ByVal sp() As Byte, ByVal offset As UInteger, ByVal sl As UInteger) As Integer
'    TCPSockSendMutex.WaitOne() '申请资源
'    SendData_Async = TCPSendStatus.待发字节数为0或启动成功
'    If sl > 0 Then
'        SendData_Async = TCPSendStatus.未实例化
'        If TCPSock IsNot Nothing Then
'            SendData_Async = TCPSendStatus.未连接
'            If TCPSock.Connected = True Then
'                SendData_Async = TCPSendStatus.连接关闭中
'                If TCPSockLinkFlag = True Then
'                    SendData_Async = TCPSendStatus.上次异步发送未完成
'                    If AsyncSendFlag = False Then
'                        Try
'                            AsyncSendFlag = True
'                            TCPSock.BeginSend(sp, offset, sl, Net.Sockets.SocketFlags.None, New AsyncCallback(AddressOf SendCallBack), TCPSock)
'                            '启动发送成功
'                            '等待发送完成
'                            While AsyncSendFlag = True
'                                Threading.Thread.Sleep(1)
'                            End While
'                            '发送完成
'                            SendData_Async = AsyncSendNum
'                        Catch ex As Exception
'                            '启动发送失败
'                            SendData_Async = TCPSendStatus.启动异步发送失败
'                        End Try
'                        AsyncSendFlag = False
'                    End If
'                End If
'            End If
'        End If
'    End If
'    TCPSockSendMutex.Set() '释放资源
'End Function





'Imports System.Net.Sockets
'Imports System.Threading

'Public Class Form1
'    Private socket As Socket
'    Private clientPort As Integer = 12345

'    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
'        socket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
'        socket.Bind(New IPEndPoint(IPAddress.Any, clientPort))
'        socket.BeginReceive(dataBuffer, 0, dataBuffer.Length, Flags.None, New AsyncCallback(AddressOf ReceiveCallback), socket)
'    End Sub

'    Private Sub SendData()
'        Dim data As Byte() = Encoding.UTF8.GetBytes("Hello, Server!")
'        Try
'            socket.BeginSend(data, 0, data.Length, Flags.None, New AsyncCallback(AddressOf SendCallback), socket)
'        Catch ex As Exception
'            MessageBox.Show("Error sending data: " & ex.Message)
'        End Try
'    End Sub

'    Private Sub SendCallback(ByVal ar As IAsyncResult)
'        Dim socket As Socket = CType(ar.AsyncState, Socket)
'        Try
'            Dim bytesSent As Integer = socket.EndSend(ar)
'            MessageBox.Show("Data sent: " & bytesSent & " bytes")
'        Catch ex As Exception
'            MessageBox.Show("Error sending data: " & ex.Message)
'        End Try
'    End Sub

'    Private Sub ReceiveCallback(ByVal ar As IAsyncResult)
'        Dim socket As Socket = CType(ar.AsyncState, Socket)
'        Try
'            Dim bytesReceived As Integer = socket.EndReceive(ar)
'            If bytesReceived > 0 Then
'                dataBuffer = New Byte(bytesReceived - 1) {}
'                socket.BeginReceive(dataBuffer, 0, dataBuffer.Length, Flags.None, New AsyncCallback(AddressOf ReceiveCallback), socket)
'            Else
'                MessageBox.Show("Receive complete.")
'            End If
'        Catch ex As Exception
'            MessageBox.Show("Error receiving data: " & ex.Message)
'        End Try
'    End Sub
'End Class