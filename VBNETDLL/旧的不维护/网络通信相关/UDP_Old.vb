Class UDP_Old
    Implements IDisposable

    '接收 和 发送 是分开的，不启动接收，也可以进行发送

    Public Event ReceDataEvent(ByVal RemoteIP As String, ByVal RemotePort As String, ByVal ReceData() As Byte, ByVal DataCount As UInteger) '收到数据事件
    Public Event ReceErrorEvent() '接收错误事件，产生时会结束接收状态
    Public Event SelectNetCartNameEvent(ByVal ncna() As String, ByRef ncn As String)

    '以下是接收相关
    Private 接收套接字 As System.Net.Sockets.UdpClient = Nothing
    Private 接收线程 As System.Threading.Thread = Nothing   '建立一个执行网络套接字的线程
    Private 接收网卡名 As String = ""
    Private 接收端口 As UInteger
    Private 循环接收标志 As Boolean = False

    '以下是发送相关
    Private 发送套接字阵列 As ArrayList = Nothing

    '---------------- 接收相关 ------------------------------------
    ' ''' <summary>
    ' ''' UDP启动接收
    ' ''' </summary>
    ' ''' <param name="netcardname">网卡名</param>
    ' ''' <param name="remoteportnum">侦听接收端口</param>
    ' ''' <returns>True:启动成功 False:启动失败</returns>
    ' ''' <remarks>指定网卡名的网卡的对应端口会收到数据</remarks>
    'Public Function UDPStartReceive(ByVal netcardname As String, ByVal remoteportnum As UInteger) As Boolean
    '    UDPStartReceive = UDP启动接收数据(netcardname, remoteportnum)
    'End Function

    ''' <summary>
    ''' UDP启动接收
    ''' </summary>
    ''' <param name="remoteportnum">侦听接收端口</param>
    ''' <returns>True:启动成功 False:启动失败</returns>
    ''' <remarks>所有网卡的对应端口，都可以收到数据</remarks>
    Public Function UDPStartReceive(ByVal remoteportnum As UInteger) As Boolean
        UDPStartReceive = False
        Dim netopr As New NetOther
        Dim ncn() As String = netopr.GetNetCardName() '获取网卡名
        netopr.Dispose()
        If ncn IsNot Nothing Then
            Dim newncn As String = ""
            If ncn.Length > 1 Then
                RaiseEvent SelectNetCartNameEvent(ncn, newncn)
            End If
            UDPStartReceive = UDP启动接收数据(newncn, remoteportnum)
        End If

    End Function

    ''' <summary>
    ''' 停止接收
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub UDPStopReceive()
        接收复位()
    End Sub


    '---------------- 发送相关 ------------------------------------
    ''' <summary>
    ''' UDP发送数据
    ''' </summary>
    ''' <param name="DIP">远程设备IP，当为255.255.255.255时，如果有多张网卡，则会多张网卡一起依次广播</param>
    ''' <param name="DPort">远程设备端口号</param>
    ''' <param name="SendData">待发数据首地址</param>
    ''' <param name="offset">偏移字节量</param>
    ''' <param name="SendL">待发数据字节数</param>
    ''' <param name="SPort">源端口号，随机请输入0</param>
    ''' <returns>小于0:发送失败 大等于0:实际发送字节数</returns>
    ''' <remarks>支持点对点(如192.168.1.2)、直接广播(如192.168.1.255)、本地广播(255.255.255.255)</remarks>
    Public Function UDPSendData(ByVal DIP As String, ByVal DPort As String, ByVal SendData() As Byte, ByVal offset As UInteger, ByVal SendL As UInteger, ByVal SPort As String) As Integer
        If offset > 0 Then
            Dim sd(SendL - 1) As Byte
            For n As Integer = 0 To sd.Length - 1 Step 1
                sd(n) = SendData(offset + n)
            Next
            UDPSendData = UDP发送数据("", DIP, DPort, sd, sd.Length, SPort)
        Else
            UDPSendData = UDP发送数据("", DIP, DPort, SendData, SendL, SPort)
        End If
    End Function

    ''' <summary>
    ''' UDP发送数据
    ''' </summary>
    ''' <param name="NetCardName">网卡名</param>
    ''' <param name="DIP">远程设备IP，当为255.255.255.255时，如果有多张网卡，则会从指定的网卡名的网卡广播出去</param>
    ''' <param name="DPort">远程设备端口号</param>
    ''' <param name="SendData">待发数据首地址</param>
    ''' <param name="offset">偏移字节量</param>
    ''' <param name="SendL">待发数据字节数</param>
    ''' <param name="SPort">源端口号，随机请输入0</param>
    ''' <returns>小于0:发送失败 大等于0:实际发送字节数</returns>
    ''' <remarks>支持点对点(如192.168.1.2)、直接广播(如192.168.1.255)、本地广播(255.255.255.255)</remarks>
    Public Function UDPSendData(ByVal NetCardName As String, ByVal DIP As String, ByVal DPort As String, ByVal SendData() As Byte, ByVal offset As UInteger, ByVal SendL As UInteger, ByVal SPort As String) As Integer
        If offset > 0 Then
            Dim sd(SendL - 1) As Byte
            For n As Integer = 0 To sd.Length - 1 Step 1
                sd(n) = SendData(offset + n)
            Next
            UDPSendData = UDP发送数据(NetCardName, DIP, DPort, sd, sd.Length, SPort)
        Else
            UDPSendData = UDP发送数据(NetCardName, DIP, DPort, SendData, SendL, SPort)
        End If
    End Function












    Private Sub 接收线程方法()
        循环接收标志 = True
        Dim bindip As String = "" '绑定网卡IP
        Dim ncip As String = "" '当前网卡IP

        '地址信息 = New InterIPMACClass
        '网络其他 = New NetOther


        '此处 通过 接收网卡名 指定网卡接收数据的方案，指定了，数据都接收不进来，目前先不指定
        '先不指定，有多张网卡时，允许多张网卡收到数据

        'bindip = "192.168.1.102"

        While 循环接收标志
            'Threading.Thread.Sleep(1)

            'bindip = "192.168.1.102"
            bindip = ""

            '判断是否绑定网卡
            If StrComp(接收网卡名, "", CompareMethod.Text) <> 0 Then
                '绑定网卡
                'MsgBox("绑定【" & 接收网卡名 & "】")
                '获取指定网卡的IP
                Dim netobj As New NetOther
                Try
                    ncip = netobj.GetIPv4FromNetCardName(接收网卡名)
                    netobj.Dispose()
                Catch ex As Exception
                    循环接收标志 = False
                    netobj.Dispose()
                    RaiseEvent ReceErrorEvent()
                    Exit Sub
                End Try

                '判断IP是否发生改变
                If StrComp(ncip, bindip, CompareMethod.Text) <> 0 Then
                    'IP发生改变了---需要重新实例化 接收套接字
                    Try
                        bindip = ncip
                        If 接收套接字 IsNot Nothing Then
                            接收套接字.Close()
                        End If
                    Catch ex As Exception
                    End Try
                    接收套接字 = Nothing
                End If
            End If

            '判断是否创建 接收套接字
            If 接收套接字 Is Nothing Then
                MsgBox(bindip)
                Try
                    If StrComp(bindip, "", CompareMethod.Text) = 0 Then
                        '不绑定网卡
                        'MsgBox("不绑定网卡，侦听端口" & 接收端口.ToString)
                        接收套接字 = New System.Net.Sockets.UdpClient(CInt(接收端口))
                    Else
                        '绑定网卡
                        'MsgBox("绑定网卡，侦听端口" & 接收端口.ToString)
                        接收套接字 = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bindip), CInt(接收端口)))
                    End If
                    接收套接字.EnableBroadcast = True '使能收发广播
                    接收套接字.Client.Blocking = False '非阻塞型
                    接收套接字.Client.ReceiveTimeout = 200
                Catch ex As Exception
                    '20231108
                    循环接收标志 = False
                    RaiseEvent ReceErrorEvent()
                    Exit Sub
                End Try
            End If

            '接收数据
            Try

                If 接收套接字.Available > 0 Then
                    '有数据
                    'MsgBox("gc2")
                    '新建一个接收端点，IP为任意，端口号为任意，目的在于允许任意IP和端口号的数据接收
                    Dim ipe = New System.Net.IPEndPoint(System.Net.IPAddress.Any, 0)
                    'Dim ipe = New System.Net.IPEndPoint(System.Net.IPAddress.Parse("0.0.0.0"), 0) '绑定自身IP，解决自身IP发生变化时不能及时绑定IP的问题，故用0.0.0.0
                    Dim rdata() As Byte = 接收套接字.Receive(ipe) '
                    RaiseEvent ReceDataEvent(ipe.Address.ToString, ipe.Port.ToString, rdata, rdata.Length)
                End If
            Catch ex As Exception
                循环接收标志 = False
                RaiseEvent ReceErrorEvent()
                Exit Sub
            End Try

        End While

        循环接收标志 = False
    End Sub

    Private Function UDP发送数据(ByVal NetCardName As String, ByVal DIP As String, ByVal DPort As String, ByVal SendData() As Byte, ByVal SendL As UInteger, ByVal SPort As String) As Integer
        UDP发送数据 = -1

        'MsgBox("121212")
        If SendL = 0 Then
            UDP发送数据 = 0
            Exit Function
        End If

        Dim addinf = New InterIPMACClass
        If DPort <= 0 Or addinf.IPV4地址校验(DIP) = False Or addinf.端口号校验(DPort) = False Or addinf.端口号校验(SPort) = False Then
            UDP发送数据 = -1
            addinf.Dispose()
            Exit Function
        End If
        addinf.Dispose()

        '如果每次发送的端口都不一样，则通过该阵列，将新建的Socket给删除掉，保证端口不会被Socket一直占用
        If 发送套接字阵列 IsNot Nothing Then
            For Each obj In 发送套接字阵列
                Dim sockt As System.Net.Sockets.UdpClient = obj
                Try
                    sockt.Close()
                Catch ex As Exception
                End Try
            Next
            发送套接字阵列.Clear()
        End If

        发送套接字阵列 = New ArrayList
        发送套接字阵列.Clear()


        '判断对端IP地址属性
        '【1】、当对端IP不是255.255.255.255这种IP，则为常规的点对点 或 直接广播 发送数据。
        '底层会根据对端IP，自动选择与对端网络号相同的网卡去发送。（如果不存在与网络号相同的网卡，就会发生发送失败）
        '【2】、当对端IP为255.255.255.255，表示为本地广播，即允许在任何网段都可以广播
        '此时如果只有一张网卡，则底层直接在当前网卡所处的网段上广播。
        '如果有多张网卡，且有指定网卡名，则需要通过网卡名获取到该网卡的IP，并将其IP绑定到指定网卡将数据广播出去
        '如果有多张网卡，但未指定网卡名，则需要依次对每张网卡进行发送数据。




        '创建远程端点地址
        Dim RemotePoint As New System.Net.IPEndPoint(System.Net.IPAddress.Parse(DIP), DPort)

        If StrComp("255.255.255.255", DIP, CompareMethod.Text) <> 0 Then
            '非本地广播--不考虑绑定

            '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
            If 接收套接字 IsNot Nothing And 接收端口 = CUInt(SPort) Then
                '使用接收套接字来发送
                Try
                    UDP发送数据 = 接收套接字.Send(SendData, SendL, RemotePoint) '发送
                Catch ex As Exception
                    UDP发送数据 = -1
                End Try
            Else
                '新建一个套接字来发送
                'Dim sockt = New System.Net.Sockets.UdpClient()
                Dim sockt = New System.Net.Sockets.UdpClient(CInt(SPort))
                sockt.EnableBroadcast = True '使能广播收发
                发送套接字阵列.Add(sockt) '添加到阵列
                Try
                    UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
                Catch ex As Exception
                    UDP发送数据 = -1
                End Try
            End If



        Else
            '是本地广播
            Dim bipt As String
            Dim netopr As New NetOther
            Dim ncn() As String = netopr.GetNetCardName() '获取网卡名
            If ncn Is Nothing Then
                '获取网卡名失败
                netopr.Dispose()
                UDP发送数据 = -2
                Exit Function
            End If
            If ncn.Length <= 0 Then
                netopr.Dispose()
                UDP发送数据 = -3
                Exit Function
            End If

            If ncn.Length = 1 Then
                '一张网卡，也不绑定，直接使用当前网卡发送

                '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
                If 接收套接字 IsNot Nothing And 接收端口 = CUInt(SPort) Then
                    Try
                        UDP发送数据 = 接收套接字.Send(SendData, SendL, RemotePoint) '发送
                    Catch ex As Exception
                        UDP发送数据 = -1
                    End Try
                Else
                    '新建一个套接字来发送
                    'Dim sockt = New System.Net.Sockets.UdpClient()
                    Dim sockt = New System.Net.Sockets.UdpClient(CInt(SPort))
                    sockt.EnableBroadcast = True '使能广播收发
                    发送套接字阵列.Add(sockt) '添加到阵列
                    Try
                        UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
                    Catch ex As Exception
                        UDP发送数据 = -1
                    End Try
                End If

            Else
                '多张网卡

                If StrComp(NetCardName, "", CompareMethod.Text) <> 0 Then
                    '有指定网卡名----通过IP绑定到指定网卡进行发送
                    bipt = netopr.GetIPv4FromNetCardName(NetCardName)
                    If StrComp(bipt, "", CompareMethod.Text) = 0 Then
                        '获取网卡IP错误
                        netopr.Dispose()
                        UDP发送数据 = -4
                        Exit Function
                    End If

                    '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
                    If 接收套接字 IsNot Nothing And 接收端口 = CUInt(SPort) Then
                        Try
                            UDP发送数据 = 接收套接字.Send(SendData, SendL, RemotePoint) '发送
                        Catch ex As Exception
                            UDP发送数据 = -1
                        End Try
                    Else
                        '新建一个套接字来发送
                        '绑定指定网卡 并 发送
                        Dim sockt = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bipt), CInt(SPort))) '绑定到指定网卡，并使用指定端口号广播
                        sockt.EnableBroadcast = True '使能广播收发
                        Try
                            发送套接字阵列.Add(sockt) '添加到阵列
                            UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
                        Catch ex As Exception
                            UDP发送数据 = -1
                        End Try
                    End If

                Else
                    '无指定网卡名----逐一绑定所有网卡都发送
                    'MsgBox(DIP)
                    For Each ncnt In ncn
                        bipt = netopr.GetIPv4FromNetCardName(ncnt)
                        If StrComp(bipt, "", CompareMethod.Text) = 0 Then
                            '获取网卡IP错误
                            netopr.Dispose()
                            UDP发送数据 = -5
                            Exit Function
                        End If


                        '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
                        If 接收套接字 IsNot Nothing And 接收端口 = CUInt(SPort) Then
                            '多张网卡，不绑定网卡IP，则此处无法使用255.255.255.255来发送
                            Try
                                'MsgBox("11")
                                UDP发送数据 = 接收套接字.Send(SendData, SendL, RemotePoint) '发送
                            Catch ex As Exception
                                UDP发送数据 = -1
                                'MsgBox("22")
                            End Try
                        Else
                            '新建一个套接字来发送
                            '绑定指定网卡 并 发送
                            Dim sockt = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bipt), CInt(SPort))) '绑定到指定网卡，并使用指定端口号广播
                            sockt.EnableBroadcast = True '使能广播收发
                            Try
                                发送套接字阵列.Add(sockt) '添加到阵列
                                UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
                            Catch ex As Exception
                                UDP发送数据 = -1
                            End Try
                        End If




                    Next

                End If

            End If
            netopr.Dispose()
        End If

    End Function

    Private Function UDP启动接收数据(ByVal netcardname As String, ByVal remoteportnum As UInteger) As Boolean
        UDP启动接收数据 = False

        接收复位()

        If remoteportnum <= 0 Or remoteportnum > 65535 Then
            Exit Function
        End If

        接收端口 = remoteportnum
        接收网卡名 = netcardname

        接收线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf 接收线程方法))
        接收线程.IsBackground = True
        接收线程.Start()

        UDP启动接收数据 = True
    End Function

    Private Sub 接收复位()
        If 接收套接字 IsNot Nothing Then
            Try
                接收套接字.Close()
            Catch ex As Exception
            End Try
        End If
        接收套接字 = Nothing

        If 接收线程 IsNot Nothing Then
            Try
                接收线程.Abort()
            Catch ex As Exception
            End Try
        End If
        接收线程 = Nothing

        接收网卡名 = ""
        循环接收标志 = False
    End Sub

    Private Sub 自身复位()
        If 发送套接字阵列 IsNot Nothing Then
            For Each obj In 发送套接字阵列
                Dim sock As System.Net.Sockets.UdpClient = obj
                Try
                    sock.Close()
                Catch ex As Exception
                End Try
            Next
            发送套接字阵列.Clear()
        End If
        发送套接字阵列 = Nothing

        接收复位()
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
