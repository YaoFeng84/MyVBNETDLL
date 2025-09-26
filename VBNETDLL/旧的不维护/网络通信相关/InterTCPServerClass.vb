''' <summary>
''' 内部TCP服务端的功能类，外部是看不见的
''' </summary>
''' <remarks></remarks>
Class InterTCPServerClass
    Implements IDisposable

    Public Event 连接请求事件(ByVal 远程IP As String, ByVal 远程端口 As String, ByRef obj As Object, ByRef 请求结果 As Boolean)
    Public Event 收到数据事件(ByVal IP As String, ByVal Port As String, ByVal ReceData() As Byte, ByVal DataCount As UInteger)
    Public Event 连接断开事件(ByVal IP As String, ByVal Port As String)
    Public Event 退出侦听事件()

    Private 服务端发送互斥标志 As System.Threading.AutoResetEvent = Nothing
    Private 连接套接字 As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private 侦听端点 As System.Net.IPEndPoint '定义一个端点信息----客户端时使用
    Private 侦听套接字 As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private 侦听线程 As System.Threading.Thread = Nothing   '建立一个执行网络套接字的线程
    Private 通讯套接字 As System.Net.Sockets.Socket = Nothing  '建立一个网络套接字
    Private 通讯线程 As System.Threading.Thread = Nothing   '建立一个执行网络套接字的线程
    Private 客户端IP As String
    Private 客户端口 As String
    Private 通信定时器 As System.Timers.Timer = Nothing '建立一个通讯的定时器
    Private 超时值 As UInteger = 0

    Private 服务端状态 As Integer = -1 '服务端状态 -1表示停止状态  0表示侦听状态  1表示工作状态


    Public Function 启动侦听(ByVal IP As String, ByVal Port As UInteger) As Boolean
        自身复位()
        Try
            'MsgBox("S1")
            侦听套接字 = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, Net.Sockets.SocketType.Stream, Net.Sockets.ProtocolType.Tcp)
            'MsgBox("S2")
            侦听端点 = New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IP), Port)
            'MsgBox("S3")
            服务端发送互斥标志 = New System.Threading.AutoResetEvent(True)
            'MsgBox("S4")
            侦听线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 侦听线程方法))
            'MsgBox("S5")
            侦听线程.IsBackground = True
            侦听线程.Start()
        Catch ex As Exception
            MsgBox(ex.ToString)
            启动侦听 = False
            自身复位()
            Exit Function
        End Try
        启动侦听 = True
    End Function

    Public Function 接受连接(ByRef obj As Object, ByVal TimeOut As UInteger) As Boolean
        Try
            通讯套接字解绑()
            通讯线程解绑()
            通讯套接字 = obj
            超时值 = TimeOut
            客户端IP = 通讯套接字.RemoteEndPoint.ToString().Split(":")(0)
            客户端口 = 通讯套接字.RemoteEndPoint.ToString().Split(":")(1)
            通讯线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 通讯线程方法))
            通讯线程.IsBackground = True
            通讯线程.Start()
        Catch ex As Exception
            接受连接 = False
            自身复位()
            Exit Function
        End Try
        接受连接 = True
    End Function

    Public Sub 断开()
        自身复位()
    End Sub

    Public Function 阻塞发送数据(ByVal SendData() As Byte) As Integer
        If 服务端状态 <> 1 Or SendData.Length > 65535 Then
            阻塞发送数据 = -1
            Exit Function
        End If
        Try
            服务端发送互斥标志.WaitOne()    '申请资源
            Try
                Try
                    If 超时值 > 0 Then
                        通信定时器.Interval = 超时值
                    End If
                Catch ex As Exception
                End Try
                '通讯套接字.SendBufferSize = 0 '发送缓存为0，阻塞发送
                阻塞发送数据 = 通讯套接字.Send(SendData)
            Catch ex As Exception
                自身复位()
                阻塞发送数据 = -1
                Exit Function
            End Try
            服务端发送互斥标志.Set()    '释放资源

        Catch ex As Exception
            自身复位()
            阻塞发送数据 = -1
            Exit Function
        End Try

        阻塞发送数据 = 0
    End Function

    Public Function 阻塞发送数据(ByVal SendData() As Byte, ByVal sl As Integer) As Integer
        If 服务端状态 <> 1 Or sl > 65535 Then
            阻塞发送数据 = -1
            Exit Function
        End If
        Try
            服务端发送互斥标志.WaitOne()    '申请资源
            Try
                Try
                    If 超时值 > 0 Then
                        通信定时器.Interval = 超时值
                    End If
                Catch ex As Exception
                End Try
                '通讯套接字.SendBufferSize = 0 '发送缓存为0，阻塞发送
                阻塞发送数据 = 通讯套接字.Send(SendData, sl, Net.Sockets.SocketFlags.None)
            Catch ex As Exception
                自身复位()
                阻塞发送数据 = -2
                Exit Function
            End Try
            服务端发送互斥标志.Set()    '释放资源

        Catch ex As Exception
            自身复位()
            阻塞发送数据 = -3
            Exit Function
        End Try


    End Function







    '***************************以下是内部函数或方法***********************
    Private Sub 通讯线程解绑()
        If 通讯线程 IsNot Nothing Then
            通讯线程.Abort()
            通讯线程 = Nothing
        End If
    End Sub

    Private Sub 通讯套接字解绑()
        If 通讯套接字 IsNot Nothing Then
            Try
                通讯套接字.Disconnect(False)
            Catch ex As Exception
            End Try
        End If

        If 通讯套接字 IsNot Nothing Then
            Try
                通讯套接字.Close()
            Catch ex As Exception
            End Try
        End If

        通讯套接字 = Nothing
    End Sub

    Private Sub 侦听线程解绑()
        If 侦听线程 IsNot Nothing Then
            侦听线程.Abort()
            侦听线程 = Nothing
        End If
    End Sub

    Private Sub 侦听套接字解绑()
        If 侦听套接字 IsNot Nothing Then
            Try
                侦听套接字.Disconnect(False)
            Catch ex As Exception
            End Try
        End If

        If 侦听套接字 IsNot Nothing Then
            Try
                侦听套接字.Close()
            Catch ex As Exception
            End Try
        End If

        侦听套接字 = Nothing
    End Sub

    Private Sub 连接套接字解绑()
        If 连接套接字 IsNot Nothing Then
            Try
                连接套接字.Disconnect(False)
            Catch ex As Exception
            End Try
        End If

        If 连接套接字 IsNot Nothing Then
            Try
                连接套接字.Close()
            Catch ex As Exception
            End Try
        End If

        连接套接字 = Nothing
    End Sub

    Private Sub 侦听端点解绑()
        If 侦听端点 IsNot Nothing Then
            侦听端点 = Nothing
        End If
    End Sub

    Private Sub 通信定时器解绑()
        If 通信定时器 IsNot Nothing Then
            RemoveHandler 通信定时器.Elapsed, AddressOf 通信定时器超时事件
            通信定时器.Stop()
            通信定时器.Dispose()
            通信定时器 = Nothing
        End If
    End Sub

    Private Sub 通信定时器绑定()
        If 通信定时器 IsNot Nothing Then
            AddHandler 通信定时器.Elapsed, AddressOf 通信定时器超时事件
        End If
    End Sub

    Private Sub 服务端发送互斥标志解绑()
        If 服务端发送互斥标志 IsNot Nothing Then
            服务端发送互斥标志 = Nothing
        End If
    End Sub

    Private Sub 自身复位()
        客户端IP = ""
        客户端口 = ""
        服务端状态 = -1
        通讯套接字解绑()
        侦听套接字解绑()
        连接套接字解绑()
        侦听端点解绑()
        通信定时器解绑()
        服务端发送互斥标志解绑()
        通讯线程解绑()
        侦听线程解绑()
    End Sub


    Private Sub 侦听线程方法()
        '侦听执行的方法
        Dim 接受连接标志 As Boolean
        Dim rbs As Integer = 0
        Try
            '侦听套接字.ReceiveBufferSize = rbs
            侦听套接字.Bind(侦听端点)
            侦听套接字.Listen(1)
            服务端状态 = 0
            Do While True
                连接套接字 = 侦听套接字.Accept()
                '连接套接字.ReceiveBufferSize = rbs
                客户端IP = 连接套接字.RemoteEndPoint.ToString().Split(":")(0)
                客户端口 = 连接套接字.RemoteEndPoint.ToString().Split(":")(1)
                接受连接标志 = False
                RaiseEvent 连接请求事件(客户端IP, 客户端口, 连接套接字, 接受连接标志)
                If 接受连接标志 = False Then
                    连接套接字.Close()
                End If
                Threading.Thread.Sleep(1)
            Loop
        Catch ex As Exception
            RaiseEvent 退出侦听事件()
            自身复位()
        End Try
    End Sub

    Private Sub 通讯线程方法()
        Dim recedata(1023) As Byte
        Dim recelong As ULong
        Dim receerr As Boolean = False
        服务端发送互斥标志 = New System.Threading.AutoResetEvent(True)
        通信定时器解绑()
        If 超时值 > 0 Then
            通信定时器 = New System.Timers.Timer
            通信定时器绑定()
            通信定时器.Interval = 超时值
            通信定时器.Start()
        End If
        服务端状态 = 1
        Do While True
            Try
                '通讯套接字.ReceiveBufferSize = recedata.Length
                recelong = 通讯套接字.Receive(recedata)
                'MsgBox(通讯套接字.ReceiveBufferSize.ToString)
                '通讯套接字.ReceiveBufferSize = 0
                'recelong = 通讯套接字.Receive(recedata, 1024, Net.Sockets.SocketFlags.None)
                'MsgBox(recelong.ToString)
                If recelong > 0 Then
                    Try
                        If 超时值 > 0 Then
                            通信定时器.Interval = 超时值
                        End If
                    Catch ex As Exception
                    End Try
                    RaiseEvent 收到数据事件(客户端IP, 客户端口, recedata, recelong)
                Else
                    receerr = True
                End If
            Catch ex As Exception
                receerr = True
            End Try

            If receerr = True Then
                RaiseEvent 连接断开事件(客户端IP, 客户端口)
                自身复位()
            End If

            Threading.Thread.Sleep(1)
        Loop
    End Sub



    Private Sub 通信定时器超时事件(ByVal sender As Object, ByVal e As System.Timers.ElapsedEventArgs)
        RaiseEvent 连接断开事件(客户端IP, 客户端口)
        自身复位()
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
