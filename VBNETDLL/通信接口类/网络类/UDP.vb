Public Class UDP
    Implements IDisposable

    '相关事件
    'Public Event SelectNetCartEvent(ByVal ipa() As String, ByRef sip As String)
    Public Event OpenSuccessEvent(ByVal bindip As String, ByVal bindport As UInteger)
    Public Event OpenFailEvent()
    Public Event ReceDataEvent(ByVal RemoteIP As String, ByVal RemotePort As String, ByVal ReceData() As Byte, ByVal DataCount As UInteger) '收到数据事件
    Public Event CloseEvent() '关闭事件


    '以下是开启端口相关
    Private UdpOpenThread As System.Threading.Thread = Nothing

    '以下是通信相关
    Private UdpSocket As System.Net.Sockets.UdpClient = Nothing
    Private UdpSocketReceThread As System.Threading.Thread = Nothing   '建立一个执行网络套接字的线程
    Private UdpSocketReceThreadLoopFlag As Boolean = False
    Private UdpSocketRecePort As Integer = -1 '接收端口号
    Private UdpSocketBindIP As String = ""
    Private UdpBindCardName As String = "" '绑定网卡名，之所以会使用它，是为了在接收数据线程运行期间，需要考虑判断IP地址是否发生变化（DHCP租约时间到期），需要一个网卡名来获取当前IP和绑定的IP是否一样

    '以下是独立发送相关
    Private UdpSendSocketArray As ArrayList = Nothing


    ''' <summary>
    ''' UDP开启
    ''' </summary>
    ''' <param name="bindip">预绑定的IP地址</param>
    ''' <param name="listenPort">侦听接收端口</param>
    ''' <remarks>所有网卡的对应端口，都可以收到数据</remarks>
    Public Sub UDPOpen(ByVal bindip As String, ByVal listenPort As UInteger)
        UdpSocketBindIP = bindip
        UdpSocketRecePort = listenPort
        UdpOpenThread_InitAndStart()
        '此处使用线程的原因是为了上层在接收出错后，可以马上重新开启的原因
    End Sub

    ''' <summary>
    ''' 停止接收
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub UDPClose()
        UdpOpenThread_Dispose()
        UdpSocketReceThreadLoopFlag = False
        UdpSocket_Dispose()
        UdpSocketReceThread_Dispose()
        UdpSendSocketArray_Dispose()
        UdpBindCardName = ""
    End Sub

    '---------------- 发送相关 ------------------------------------
    ''' <summary>
    ''' UDP发送数据
    ''' </summary>
    ''' <param name="DIP">远程设备IP</param>
    ''' <param name="DPort">远程设备端口号</param>
    ''' <param name="SendData">待发数据首地址</param>
    ''' <param name="offset">偏移字节量</param>
    ''' <param name="SendL">待发数据字节数</param>
    ''' <param name="SPort">源端口号，随机请输入0</param>
    ''' <returns>小于0:发送失败 大等于0:实际发送字节数</returns>
    ''' <remarks>支持点对点(如192.168.1.2)、直接广播(如192.168.1.255)、本地广播(255.255.255.255)</remarks>
    Public Function UDPSendData(ByVal DIP As String, ByVal DPort As String, ByVal SendData() As Byte, ByVal offset As UInteger, ByVal SendL As UInteger, ByVal SPort As String) As Integer
        UDPSendData = -1
        If UdpSocketReceThreadLoopFlag = False Then
            '未开启
            Exit Function
        End If

        If offset > 0 Then
            Dim sd(SendL - 1) As Byte
            For n As Integer = 0 To sd.Length - 1 Step 1
                sd(n) = SendData(offset + n)
            Next
            UDPSendData = UDPSend(DIP, DPort, sd, sd.Length, SPort)
        Else
            UDPSendData = UDPSend(DIP, DPort, SendData, SendL, SPort)
        End If
    End Function











    '******************* UdpOpenThread相关 *****************************
    Private Sub UdpOpenThread_InitAndStart()
        UdpOpenThread_Dispose()
        '
        UdpOpenThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf UdpOpenThread_Method))
        UdpOpenThread.IsBackground = True
        UdpOpenThread.Start()
    End Sub

    Private Sub UdpOpenThread_Dispose()
        If UdpOpenThread IsNot Nothing Then
            Try
                UdpOpenThread.Abort()
            Catch ex As Exception
            End Try
        End If
        UdpOpenThread = Nothing
    End Sub

    Private Sub UdpOpenThread_Method()
        Dim listenPort As UInteger = UdpSocketRecePort
        If listenPort <= 0 Or listenPort > 65535 Then
            RaiseEvent OpenFailEvent()
            Exit Sub
        End If

        '获取网卡张数
        Dim netopr As New NetOther
        Dim ncn() As String = netopr.GetNetCardName() '获取网卡名
        netopr.Dispose()
        If ncn Is Nothing Then
            RaiseEvent OpenFailEvent()
            Exit Sub
        End If

        ''此处绑定IP，相当于使用指定网卡来收发数据
        '因为UDP不存在连接，且在使用255.255.255.255来广播时，系统存在多张网卡时，无法判断是要使用哪张网卡，此处的IP就是告诉要使用哪张网卡
        '如果对端是点播地址 或 类似于192.168.1.255的广播时，系统可以通过对端IP计算并判断出使用哪张网卡来发送，此处也可以不绑定IP
        '为了兼容多网卡环境，此处需要绑定一张网卡来通信
        UdpBindCardName = ncn(0)
        If ncn.Length > 1 Then
            '有多张网卡---需要选择一张通信用的网卡
            Dim netopr2 As New NetOther
            Dim addinf = New InterIPMACClass
            Dim ipa(ncn.Length - 1) As String
            Dim ipe(ncn.Length - 1) As Boolean
            Dim ipn As Integer = 0
            For pn As Integer = 0 To ncn.Length - 1 Step 1
                ipa(pn) = netopr2.GetIPv4FromNetCardName(ncn(pn))
                '判断IP是否合法
                ipe(pn) = True
                If addinf.IPV4地址校验(ipa(pn)) = False Then
                    '非法
                    ipe(pn) = False
                Else
                    '合法
                    ipn += 1
                End If
            Next
            netopr2.Dispose()
            addinf.Dispose()

            If ipn <= 0 Then
                '没有有效IP
                RaiseEvent OpenFailEvent()
                Exit Sub
            Else
                UdpBindCardName = ""
                Dim iptt As String = ""
                '有有效IP
                If ipn <> ncn.Length Then
                    '可能存在无效IP，重新整理
                    Dim ipp(ipn - 1) As String
                    Dim wn As Integer = 0
                    For nn As Integer = 0 To ncn.Length - 1 Step 1
                        If ipe(nn) = True Then
                            ipp(wn) = ipa(nn)
                            wn += 1
                        End If
                    Next

                    ReDim ipa(ipp.Length - 1)
                    For wm As Integer = 0 To ipp.Length - 1 Step 1
                        ipa(wm) = ipp(wm)
                    Next
                End If

                'RaiseEvent SelectNetCartEvent(ipa, iptt)

                iptt = UdpSocketBindIP
                '判断获取到的IP是否包含UdpSocketBindIP
                If CheckArrarIsContain(ipa, iptt) = False Then
                    '待绑定的IP 不包含 在已知所有的网卡IP中------触发选择
                    Dim netobj As New NetOther
                    iptt = netobj.GetNetIPv4("")
                    netobj.Dispose()
                End If

                '判断选中的IP是否有效
                If StrComp(iptt, "", CompareMethod.Text) = 0 Then
                    '没有有效IP
                    RaiseEvent OpenFailEvent()
                    Exit Sub
                End If

                '判断选中的IP是哪个网卡的
                For fn As Integer = 0 To ipa.Length - 1 Step 1
                    If StrComp(ipa(fn), iptt, CompareMethod.Text) = 0 Then
                        UdpBindCardName = ncn(fn)
                        Exit For
                    End If
                Next
            End If

        End If

        '网卡名为空
        If StrComp(UdpBindCardName, "", CompareMethod.Text) = 0 Then
            RaiseEvent OpenFailEvent()
            Exit Sub
        End If

        '通过网卡名，获取指定网卡的IP地址
        Dim netopr3 As New NetOther
        Dim bipt As String = netopr3.GetIPv4FromNetCardName(UdpBindCardName)
        netopr3.Dispose()
        If StrComp(bipt, "", CompareMethod.Text) = 0 Then
            '获取IP失败
            RaiseEvent OpenFailEvent()
            Exit Sub
        End If

        '
        UdpSocketRecePort = -1
        UdpSocketBindIP = ""
        If UdpSocket_Init(bipt, CInt(listenPort)) = True Then
            UdpSocketRecePort = listenPort
            UdpSocketBindIP = bipt
            UdpSocketReceThread_InitAndStart()
            UdpSendSocketArray_Init()
            RaiseEvent OpenSuccessEvent(bipt, listenPort)
        Else
            RaiseEvent OpenFailEvent()
        End If
    End Sub

    '******************* UdpSocket相关 *********************************
    Private Function UdpSocket_Init(ByVal bip As String, ByVal bport As Integer) As Boolean
        UdpSocket_Init = False
        UdpSocket_Dispose()
        Try
            '此处绑定IP，相当于使用指定网卡来收发数据
            '因为UDP不存在连接，且在使用255.255.255.255来广播时，系统存在多张网卡时，无法判断是要使用哪张网卡，此处的IP就是告诉要使用哪张网卡
            '如果对端是点播地址 或 类似于192.168.1.255的广播时，系统可以通过对端IP计算并判断出使用哪张网卡来发送，此处也可以不绑定IP
            '为了兼容多网卡环境，此处需要绑定一张网卡来通信
            UdpSocket = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bip), CInt(bport)))
            'UdpSocket = New System.Net.Sockets.UdpClient(CInt(bport))
            UdpSocket.EnableBroadcast = True '使能收发广播
            UdpSocket.Client.Blocking = False '非阻塞型
            UdpSocket.Client.ReceiveTimeout = 200
            UdpSocket_Init = True
        Catch ex As Exception
            Exit Function
        End Try
    End Function

    Private Sub UdpSocket_Dispose()
        If UdpSocket IsNot Nothing Then
            Try
                UdpSocket.Close()
            Catch ex As Exception
            End Try
        End If
        UdpSocket = Nothing
    End Sub

    '****************** UdpSocketReceThread相关 *********************
    Private Sub UdpSocketReceThread_InitAndStart()
        UdpSocketReceThread_Dispose()
        '
        UdpSocketReceThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf UdpSocketReceThread_Method))
        UdpSocketReceThread.IsBackground = True
        UdpSocketReceThread.Start()
    End Sub

    Private Sub UdpSocketReceThread_Dispose()
        If UdpSocketReceThread IsNot Nothing Then
            Try
                UdpSocketReceThread.Abort()
            Catch ex As Exception
            End Try
        End If
        UdpSocketReceThread = Nothing
    End Sub

    Private Sub UdpSocketReceThread_Method()
        UdpSocketReceThreadLoopFlag = True
        Dim netopr As New NetOther

        While UdpSocketReceThreadLoopFlag = True

            Try
                '此处考虑增加判断绑定的网卡IP是否发生了变化
                Dim bipt As String = netopr.GetIPv4FromNetCardName(UdpBindCardName)
                If StrComp(UdpSocketBindIP, bipt, CompareMethod.Text) <> 0 Then
                    'IP不相等，由于无法直接修改UdpClient对象，故，只能触发接收错误
                    UdpSocketReceThreadLoopFlag = False
                    netopr.Dispose()
                    RaiseEvent CloseEvent()
                    Exit Sub
                End If


                If UdpSocket.Available > 0 Then
                    '有数据
                    'MsgBox("gc2")
                    '新建一个接收端点，IP为任意，端口号为任意，目的在于允许任意IP和端口号的数据接收
                    Dim ipe = New System.Net.IPEndPoint(System.Net.IPAddress.Any, 0)
                    'Dim ipe = New System.Net.IPEndPoint(System.Net.IPAddress.Parse("0.0.0.0"), 0) '绑定自身IP，解决自身IP发生变化时不能及时绑定IP的问题，故用0.0.0.0
                    Dim rdata() As Byte = UdpSocket.Receive(ipe) '
                    RaiseEvent ReceDataEvent(ipe.Address.ToString, ipe.Port.ToString, rdata, rdata.Length)
                End If
            Catch ex As Exception
                UdpSocketReceThreadLoopFlag = False
                netopr.Dispose()
                RaiseEvent CloseEvent()
                Exit Sub
            End Try

            Threading.Thread.Sleep(1)
        End While

        netopr.Dispose()
        UdpSocketReceThreadLoopFlag = False
    End Sub

    '******************** UdpSendSocketArray相关 ****************************
    Private Sub UdpSendSocketArray_Init()
        UdpSendSocketArray_Dispose()
        UdpSendSocketArray = New ArrayList
        UdpSendSocketArray.Clear()
    End Sub

    Private Sub UdpSendSocketArray_Dispose()
        If UdpSendSocketArray IsNot Nothing Then
            For Each obj In UdpSendSocketArray
                Dim sockt As System.Net.Sockets.UdpClient = obj
                Try
                    sockt.Close()
                Catch ex As Exception
                End Try
            Next
            UdpSendSocketArray.Clear()
        End If
        UdpSendSocketArray = Nothing
    End Sub

    '*****************************************************************************
    Private Function UDPSend(ByVal DIP As String, ByVal DPort As String, ByVal SendData() As Byte, ByVal SendL As UInteger, ByVal SPort As String) As Integer
        UDPSend = -1

        'MsgBox("121212")
        If SendL = 0 Then
            UDPSend = 0
            Exit Function
        End If

        Dim addinf = New InterIPMACClass
        If DPort <= 0 Or addinf.IPV4地址校验(DIP) = False Or addinf.端口号校验(DPort) = False Or addinf.端口号校验(SPort) = False Then
            UDPSend = -1
            addinf.Dispose()
            Exit Function
        End If
        addinf.Dispose()

        '如果每次发送的端口都不一样，则通过该阵列，将新建的Socket给删除掉，保证端口不会被Socket一直占用
        If UdpSendSocketArray IsNot Nothing Then
            For Each obj In UdpSendSocketArray
                Dim sockt As System.Net.Sockets.UdpClient = obj
                Try
                    sockt.Close()
                Catch ex As Exception
                End Try
            Next
            UdpSendSocketArray.Clear()
        End If



        '创建远程端点地址
        Dim RemotePoint As New System.Net.IPEndPoint(System.Net.IPAddress.Parse(DIP), DPort)
        '判断是否和发送同端口，是同端口，则直接使用 UdpSocket 来发送数据
        If UdpSocket IsNot Nothing And UdpSocketRecePort = CUInt(SPort) Then
            '使用接收套接字来发送
            Try
                UDPSend = UdpSocket.Send(SendData, SendL, RemotePoint) '发送
            Catch ex As Exception
                UDPSend = -1
            End Try
        Else
            '新建一个套接字来发送
            'Dim sockt = New System.Net.Sockets.UdpClient()
            'Dim sockt = New System.Net.Sockets.UdpClient(CInt(SPort))
            Dim sockt = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(UdpSocketBindIP), CInt(SPort)))
            sockt.EnableBroadcast = True '使能广播收发
            sockt.Client.Blocking = False '非阻塞型
            sockt.Client.ReceiveTimeout = 200
            UdpSendSocketArray.Add(sockt) '添加到阵列
            Try
                UDPSend = sockt.Send(SendData, SendL, RemotePoint) '发送
            Catch ex As Exception
                UDPSend = -1
            End Try
        End If






        'If StrComp("255.255.255.255", DIP, CompareMethod.Text) <> 0 Then
        '    '非本地广播--不考虑绑定

        '    '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
        '    If UdpSocketRecePort = CUInt(SPort) Then
        '        '使用接收套接字来发送
        '        Try
        '            UDP发送数据 = UdpSocket.Send(SendData, SendL, RemotePoint) '发送
        '        Catch ex As Exception
        '            UDP发送数据 = -1
        '        End Try
        '    Else
        '        '新建一个套接字来发送
        '        'Dim sockt = New System.Net.Sockets.UdpClient()
        '        Dim sockt = New System.Net.Sockets.UdpClient(CInt(SPort))
        '        sockt.EnableBroadcast = True '使能广播收发
        '        UdpSendSocketArray.Add(sockt) '添加到阵列
        '        Try
        '            UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
        '        Catch ex As Exception
        '            UDP发送数据 = -1
        '        End Try
        '    End If



        'Else
        '    '是本地广播
        '    Dim bipt As String
        '    Dim netopr As New NetOther
        '    Dim ncn() As String = netopr.GetNetCardName() '获取网卡名
        '    If ncn Is Nothing Then
        '        '获取网卡名失败
        '        netopr.Dispose()
        '        UDP发送数据 = -2
        '        Exit Function
        '    End If
        '    If ncn.Length <= 0 Then
        '        netopr.Dispose()
        '        UDP发送数据 = -3
        '        Exit Function
        '    End If

        '    If ncn.Length = 1 Then
        '        '一张网卡，也不绑定，直接使用当前网卡发送

        '        '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
        '        If UdpSocketRecePort = CUInt(SPort) Then
        '            Try
        '                UDP发送数据 = UdpSocket.Send(SendData, SendL, RemotePoint) '发送
        '            Catch ex As Exception
        '                UDP发送数据 = -1
        '            End Try
        '        Else
        '            '新建一个套接字来发送
        '            'Dim sockt = New System.Net.Sockets.UdpClient()
        '            Dim sockt = New System.Net.Sockets.UdpClient(CInt(SPort))
        '            sockt.EnableBroadcast = True '使能广播收发
        '            UdpSendSocketArray.Add(sockt) '添加到阵列
        '            Try
        '                UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
        '            Catch ex As Exception
        '                UDP发送数据 = -1
        '            End Try
        '        End If

        '    Else
        '        '多张网卡

        '        If StrComp(NetCardName, "", CompareMethod.Text) <> 0 Then
        '            '有指定网卡名----通过IP绑定到指定网卡进行发送
        '            bipt = netopr.GetIPv4FromNetCardName(NetCardName)
        '            If StrComp(bipt, "", CompareMethod.Text) = 0 Then
        '                '获取网卡IP错误
        '                netopr.Dispose()
        '                UDP发送数据 = -4
        '                Exit Function
        '            End If

        '            '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
        '            If UdpSocketRecePort = CUInt(SPort) Then
        '                Try
        '                    UDP发送数据 = UdpSocket.Send(SendData, SendL, RemotePoint) '发送
        '                Catch ex As Exception
        '                    UDP发送数据 = -1
        '                End Try
        '            Else
        '                '新建一个套接字来发送
        '                '绑定指定网卡 并 发送
        '                Dim sockt = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bipt), CInt(SPort))) '绑定到指定网卡，并使用指定端口号广播
        '                sockt.EnableBroadcast = True '使能广播收发
        '                Try
        '                    UdpSendSocketArray.Add(sockt) '添加到阵列
        '                    UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
        '                Catch ex As Exception
        '                    UDP发送数据 = -1
        '                End Try
        '            End If

        '        Else
        '            '无指定网卡名----逐一绑定所有网卡都发送
        '            'MsgBox(DIP)

        '            'If UdpSocketRecePort = CUInt(SPort) Then
        '            '    '多张网卡，不绑定网卡IP，则此处无法使用255.255.255.255来发送
        '            '    Try
        '            '        MsgBox("11")
        '            '        UDP发送数据 = UdpSocket.Send(SendData, SendL, RemotePoint) '发送
        '            '    Catch ex As Exception
        '            '        UDP发送数据 = -1
        '            '        MsgBox("22")
        '            '    End Try
        '            'Else
        '            '    '新建一个套接字来发送
        '            '    '绑定指定网卡 并 发送
        '            '    Dim sockt = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bipt), CInt(SPort))) '绑定到指定网卡，并使用指定端口号广播
        '            '    sockt.EnableBroadcast = True '使能广播收发
        '            '    Try
        '            '        UdpSendSocketArray.Add(sockt) '添加到阵列
        '            '        UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
        '            '    Catch ex As Exception
        '            '        UDP发送数据 = -1
        '            '    End Try
        '            'End If

        '            For Each ncnt In ncn
        '                bipt = netopr.GetIPv4FromNetCardName(ncnt)
        '                If StrComp(bipt, "", CompareMethod.Text) = 0 Then
        '                    '获取网卡IP错误
        '                    netopr.Dispose()
        '                    UDP发送数据 = -5
        '                    Exit Function
        '                End If


        '                '判断 接收套接字 是否存在，如存在，判断是否和发送同端口，是同端口，则直接使用 接收套接字 来发送数据
        '                If UdpSocketRecePort = CUInt(SPort) Then
        '                    '多张网卡，不绑定网卡IP，则此处无法使用255.255.255.255来发送
        '                    Try
        '                        MsgBox("11")
        '                        UDP发送数据 = UdpSocket.Send(SendData, SendL, RemotePoint) '发送
        '                    Catch ex As Exception
        '                        UDP发送数据 = -1
        '                        MsgBox("22")
        '                    End Try
        '                Else
        '                    '新建一个套接字来发送
        '                    '绑定指定网卡 并 发送
        '                    Dim sockt = New System.Net.Sockets.UdpClient(New System.Net.IPEndPoint(System.Net.IPAddress.Parse(bipt), CInt(SPort))) '绑定到指定网卡，并使用指定端口号广播
        '                    sockt.EnableBroadcast = True '使能广播收发
        '                    Try
        '                        UdpSendSocketArray.Add(sockt) '添加到阵列
        '                        UDP发送数据 = sockt.Send(SendData, SendL, RemotePoint) '发送
        '                    Catch ex As Exception
        '                        UDP发送数据 = -1
        '                    End Try
        '                End If
        '            Next

        '        End If

        '    End If
        '    netopr.Dispose()
        'End If

    End Function

    '************************************************************************
    Private Function CheckArrarIsContain(ByVal strarr() As String, ByVal str As String) As Boolean
        CheckArrarIsContain = False
        For Each strt As String In strarr
            If StrComp(strt, str, CompareMethod.Text) = 0 Then
                CheckArrarIsContain = True
                Exit Function
            End If
        Next
    End Function

    Private Sub SelfReset()
        UdpOpenThread_Dispose()
        UdpSocketReceThreadLoopFlag = False
        UdpSocket_Dispose()
        UdpSocketReceThread_Dispose()
        UdpSendSocketArray_Dispose()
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
