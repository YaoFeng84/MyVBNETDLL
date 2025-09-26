Class UDP3
    Implements IDisposable

    Public Event ReceDataEvent(ByVal RemoteIP As String, ByVal RemotePort As String, ByVal ReceData() As Byte, ByVal DataCount As UInteger) '收到数据事件
    Public Event ReceErrorEvent() '接收错误事件，产生时会结束接收状态


    Private UdpSock As System.Net.Sockets.Socket = Nothing
    Private 接收线程 As System.Threading.Thread = Nothing
    Private 侦听端口 As UInteger

    Public Sub New(ByVal rpn As UInteger)
        自身复位()
        侦听端口 = rpn

        If rpn <= 65536 Then

            重接收()
        End If

    End Sub

    Public Function UDPSendData(ByVal IP As String, ByVal Port As String, ByVal SendData() As Byte, ByVal SendL As UInteger) As Integer
        UDPSendData = 0
        If SendL = 0 Then
            Exit Function
        End If

        If UdpSock Is Nothing Then
            UDPSendData = -1
            Exit Function
        End If

        'Dim sd(SendL - 1) As Byte

        'For n As Integer = 0 To sd.Length - 1 Step 1
        '    sd(n) = SendData(n)
        'Next

        'Dim ipe As New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IP), CInt(Port))

        'UDPSendData = UdpSock.SendTo(sd, ipe)



        Dim ipe As New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IP), CInt(Port))
        UDPSendData = UdpSock.SendTo(SendData, 0, SendL, Net.Sockets.SocketFlags.None, ipe)


    End Function

    Public Function UDPSendData(ByVal IP As String, ByVal Port As String, ByVal SendData() As Byte) As Integer
        If UdpSock Is Nothing Then
            UDPSendData = -1
            Exit Function
        End If

        Dim ipe As New System.Net.IPEndPoint(System.Net.IPAddress.Parse(IP), CInt(Port))
        UDPSendData = UdpSock.SendTo(SendData, ipe)

    End Function

    Public Sub UDPStartReceive()
        自身复位()

        重接收()

    End Sub

    Private Sub 接收线程方法()

        Dim recbyt(1024 * 10) As Byte
        Dim recelog As Integer
        Dim remoteEndPoint As System.Net.EndPoint = New System.Net.IPEndPoint(System.Net.IPAddress.Any, 0) '定义一个用于存放远程端点信息的变量

        While True
            Try
                recelog = UdpSock.ReceiveFrom(recbyt, remoteEndPoint)
            Catch ex As Exception
                recelog = -1
            End Try

            If recelog > 0 Then
                Dim ip As String
                Dim port As String
                ip = CType(remoteEndPoint, System.Net.IPEndPoint).Address.ToString '从哪里来
                port = CType(remoteEndPoint, System.Net.IPEndPoint).Port.ToString '获取远程的IP和port

                RaiseEvent ReceDataEvent(ip, port, recbyt, recelog)
            Else
                RaiseEvent ReceErrorEvent()
                Exit While
            End If
        End While

    End Sub

    Private Sub 重接收()
        UdpSock = New System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Dgram, System.Net.Sockets.ProtocolType.Udp)
        Dim ipe As New System.Net.IPEndPoint(System.Net.IPAddress.Any, 侦听端口) '绑定侦听端口
        'Dim ipe As New System.Net.IPEndPoint(System.Net.IPAddress.Parse("0.0.0.0"), 侦听端口)'绑定侦听端口

        UdpSock.Bind(ipe)
        接收线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 接收线程方法))
        接收线程.IsBackground = True
        接收线程.Start()
    End Sub

    Private Sub 自身复位()
        If UdpSock IsNot Nothing Then
            UdpSock.Shutdown(Net.Sockets.SocketShutdown.Both)
            UdpSock.Close()
        End If
        UdpSock = Nothing

        If 接收线程 IsNot Nothing Then
            If 接收线程.IsAlive = True Then
                接收线程.Abort()
            End If
        End If
        接收线程 = Nothing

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
