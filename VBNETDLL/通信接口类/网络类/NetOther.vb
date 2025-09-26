Public Class NetOther
    Implements IDisposable

    

    Public Structure NetCardIPv4Inf
        Dim Name As String  '网卡名
        Dim MAC As String 'MAC地址
        Dim IP As String '网卡IP
        Dim SubIP As String '子网掩码
        Dim Gateway As String '网关
    End Structure

    Public Structure NetCardIPv6Inf
        Dim Name As String  '网卡名
        Dim MAC As String 'MAC地址
        Dim IPv6 As String 'IPv6地址
    End Structure

    Private FilterIPArray As ArrayList = Nothing
    Private SeleIP As String = ""
    Private FilterZeroFlag As Boolean = False '筛选后剩0个数的标志




    Public Sub New()
        FilterZeroFlag = False
        FilterIPArray_Init()
    End Sub


    ' ''' <summary>
    ' ''' 获取本机IP地址
    ' ''' </summary>
    ' ''' <returns>返回为""表示获取失败，其他字符串则为IP地址</returns>
    ' ''' <remarks></remarks>
    'Public Function GetNetIP() As String
    '    Dim addinfo As New InterIPMACClass
    '    Dim IP As String = addinfo.获取本机IP地址()
    '    addinfo.Dispose()
    '    GetNetIP = IP
    'End Function

    ''' <summary>
    ''' 获取本机IP地址(支持多个IP地址)
    ''' </summary>
    ''' <returns>返回本机IP地址串</returns>
    ''' <remarks></remarks>
    Public Function GetNetIPS() As String()
        Dim addinfo As New InterIPMACClass
        Dim IPS() As String = addinfo.获取本机IP地址串()
        addinfo.Dispose()
        GetNetIPS = IPS
    End Function




    ' ''' <summary>
    ' ''' 获取本机的IPv4地址
    ' ''' 不指定筛选
    ' ''' 当获取到多个IP会跳出选择窗口
    ' ''' </summary>
    ' ''' <returns>返回本机当前IP</returns>
    ' ''' <remarks></remarks>
    'Public Function GetNetIPv4() As String
    '    Dim addinfo As New InterIPMACClass
    '    Dim IPS() As String = addinfo.获取本机IP地址串()
    '    addinfo.Dispose()
    '    If IPS.Length > 1 Then
    '        '获取到多个IP
    '        SeleIP = ""
    '        Dim ipselew As New IPSelect
    '        AddHandler ipselew.CloseEvent, AddressOf CloseEvent
    '        ipselew.ShowDialog()
    '        RemoveHandler ipselew.CloseEvent, AddressOf CloseEvent
    '        ipselew.Dispose()
    '        GetNetIPv4 = SeleIP
    '    Else
    '        GetNetIPv4 = IPS(0)
    '    End If
    'End Function

    

    ''' <summary>
    ''' 获取网络IP
    ''' 将获取到的IP地址 与 当前IP地址相比较，如果在获取的IP中找到当前IP，则返回当前IP
    ''' 如果找不到，则
    ''' 只获取到1个IP，则返回获取到的IP
    ''' 如果获取到多个IP，则跳出选择框，供用户选择
    ''' 用户选择后，返回选中的IP。而那些没选中的，则保存到内部过滤IP阵列(实例化后，对象不释放，重复使用时)
    ''' 想要复位内部过滤IP阵列，则可以将默认IP设置为空
    ''' </summary>
    ''' <param name="currentip">当前IP地址，如果当前IP地址未知，则输入""</param>
    ''' <returns>IP地址</returns>
    ''' <remarks></remarks>
    Public Function GetNetIPv4(ByVal currentip As String) As String
        GetNetIPv4 = ""
        Dim addinfo As New InterIPMACClass
        Dim IPS() As String = addinfo.获取本机IP地址串()
        addinfo.Dispose()

        If IPS IsNot Nothing Then

            If StrComp(currentip, "", CompareMethod.Text) = 0 Then
                FilterIPArray.Clear()
            End If

            '先判断默认的IP是否在 IPS中
            For n As Integer = 0 To IPS.Length - 1 Step 1
                If StrComp(currentip, IPS(n), CompareMethod.Text) = 0 Then
                    '找到相同的
                    FilterIPArray.Clear()
                    For m As Integer = 0 To IPS.Length - 1 Step 1
                        If StrComp(currentip, IPS(m), CompareMethod.Text) <> 0 Then
                            FilterIPArray.Add(IPS(m))
                        End If
                    Next
                    GetNetIPv4 = currentip
                    Exit Function
                End If
            Next

            '默认IP不在IPS中
            If IPS.Length = 1 Then
                '只有1个IP地址
                GetNetIPv4 = IPS(0)
                Exit Function
            Else
                '有多个IP地址---有多个网卡
                Dim ipn As Integer = IPS.Length 'IP个数
                Dim delintex(IPS.Length - 1) As Boolean '不识别的IP标志为True

                '处理筛选IP
                If FilterIPArray IsNot Nothing Then
                    '有筛选IP
                    For n As Integer = 0 To IPS.Length - 1 Step 1
                        delintex(n) = False
                        For m As Integer = 0 To FilterIPArray.Count - 1 Step 1
                            If StrComp(IPS(n), FilterIPArray(m), CompareMethod.Text) = 0 Then
                                '找到筛选IP
                                delintex(n) = True
                                ipn -= 1
                                Exit For
                            End If
                        Next
                    Next
                End If

                If ipn <= 0 Then
                    '都被筛选了----可能内部筛选器，筛选的过严重，筛选器复位
                    If FilterZeroFlag = False Then
                        '如果筛选后0个数标志为假，则本次返回默认IP-------主要目的是为了防止当网卡在切换网络时，还未获取到IP情况下，能够先使用默认IP返回一次
                        FilterZeroFlag = True
                        GetNetIPv4 = currentip
                        Exit Function
                    Else
                        FilterIPArray.Clear()
                        ipn = IPS.Length 'IP个数
                        For n As Integer = 0 To delintex.Length - 1 Step 1
                            delintex(n) = False
                        Next
                    End If
                Else
                    FilterZeroFlag = False
                End If

                '处理最终的IP个数
                Dim ip(ipn - 1) As String
                Dim ipi As Integer = 0
                For n As Integer = 0 To delintex.Length - 1 Step 1
                    If delintex(n) = False Then
                        ip(ipi) = IPS(n)
                        ipi += 1
                    End If
                Next

                'IP地址选择和输出
                If ip.Length = 1 Then
                    '只剩1个IP
                    GetNetIPv4 = ip(0)
                    Exit Function
                Else
                    '获取到多个IP
                    SeleIP = ""
                    Dim ipselew As New IPSelect
                    AddHandler ipselew.CloseEvent, AddressOf CloseEvent
                    ipselew.ShowDialog()
                    RemoveHandler ipselew.CloseEvent, AddressOf CloseEvent
                    ipselew.Dispose()

                    '将剩余IP添加到筛选器
                    For n As Integer = 0 To ip.Length - 1 Step 1
                        If StrComp(ip(n), SeleIP, CompareMethod.Text) <> 0 Then
                            FilterIPArray.Add(ip(n))
                        End If
                    Next

                    '输出
                    GetNetIPv4 = SeleIP
                    Exit Function
                End If

            End If
        End If

    End Function

    ' ''' <summary>
    ' ''' 获取网络IP
    ' ''' 采用外部指定筛选
    ' ''' 在获取到多个IP时，如果筛选IP信息，则会比较获取到的IP是否为筛选IP，是的话直接屏蔽，不理会
    ' ''' 删除完，剩下1个，则输出，剩下2个或以上，则会跳出选择窗口
    ' ''' </summary>
    ' ''' <param name="FilterIPS">筛选IP</param>
    ' ''' <returns>IP地址</returns>
    ' ''' <remarks></remarks>
    'Public Function GetNetIPv4(ByVal FilterIPS() As String) As String
    '    GetNetIPv4 = ""
    '    Dim addinfo As New InterIPMACClass
    '    Dim IPS() As String = addinfo.获取本机IP地址串()
    '    addinfo.Dispose()

    '    If IPS IsNot Nothing Then
    '        If IPS.Length = 1 Then
    '            GetNetIPv4 = IPS(0)
    '            Exit Function
    '        Else
    '            '有多个IP地址---有多个网卡
    '            Dim ipn As Integer = IPS.Length 'IP个数
    '            Dim delintex(IPS.Length - 1) As Boolean '不识别的IP标志为True

    '            '处理不识别IP
    '            If FilterIPS IsNot Nothing Then
    '                '有不识别的IP
    '                For n As Integer = 0 To IPS.Length - 1 Step 1
    '                    delintex(n) = False
    '                    For m As Integer = 0 To FilterIPS.Length - 1 Step 1
    '                        If StrComp(IPS(n), FilterIPS(m), CompareMethod.Text) = 0 Then
    '                            '找到不识别IP
    '                            delintex(n) = True
    '                            ipn -= 1
    '                            Exit For
    '                        End If
    '                    Next
    '                Next
    '            End If

    '            If ipn <= 0 Then
    '                '都被筛选了
    '                Exit Function
    '            End If

    '            '处理最终的IP个数
    '            Dim ip(ipn - 1) As String
    '            Dim ipi As Integer = 0
    '            For n As Integer = 0 To delintex.Length - 1 Step 1
    '                If delintex(n) = False Then
    '                    ip(ipi) = IPS(n)
    '                    ipi += 1
    '                End If
    '            Next

    '            'IP地址选择和输出
    '            If ip.Length = 1 Then
    '                '只剩1个IP
    '                GetNetIPv4 = ip(0)
    '                Exit Function
    '            Else
    '                '获取到多个IP
    '                SeleIP = ""
    '                Dim ipselew As New IPSelect
    '                AddHandler ipselew.CloseEvent, AddressOf CloseEvent
    '                ipselew.ShowDialog()
    '                RemoveHandler ipselew.CloseEvent, AddressOf CloseEvent
    '                ipselew.Dispose()
    '                GetNetIPv4 = SeleIP
    '                Exit Function
    '            End If
    '        End If
    '    End If
    'End Function

    ' ''' <summary>
    ' ''' 获取IPv4地址
    ' ''' 采用内部筛选
    ' ''' 实例化后，首次调用，如果多个IP，则会跳出选择窗口，只有1个，则不会跳出
    ' ''' 在多个IP下，用户选择指定IP后，选中的IP地址会返回，而未选中的IP则保存记录为筛选项
    ' ''' 在不释放实例的前提下，当再次调用方法，如果存在多个IP，是会将和上一次筛选项做初步筛选
    ' ''' 筛选后，剩一个，则直接输出，如果筛选后，剩2个或以上，则仍会跳出选择窗口，用户选中后，选中的IP地址会返回
    ' ''' 未选中的IP地址，会增加到筛选项中，依次类推
    ' ''' </summary>
    ' ''' <param name="FilterResetflag">筛选器复位标志，True表示复位内部筛选 ，False表示不复位内部筛选</param>
    ' ''' <returns>返回IP地址</returns>
    ' ''' <remarks></remarks>
    'Public Function GetNetIPv4(ByVal FilterResetflag As Boolean) As String
    '    GetNetIPv4 = ""
    '    Dim addinfo As New InterIPMACClass
    '    Dim IPS() As String = addinfo.获取本机IP地址串()
    '    addinfo.Dispose()

    '    If FilterResetflag = True Then
    '        FilterIPArray.Clear()
    '    End If

    '    If IPS IsNot Nothing Then
    '        If IPS.Length = 1 Then
    '            '只有1个IP地址
    '            GetNetIPv4 = IPS(0)
    '            Exit Function
    '        Else
    '            '有多个IP地址---有多个网卡
    '            Dim ipn As Integer = IPS.Length 'IP个数
    '            Dim delintex(IPS.Length - 1) As Boolean '不识别的IP标志为True

    '            '处理筛选IP
    '            If FilterIPArray IsNot Nothing Then
    '                '有筛选IP
    '                For n As Integer = 0 To IPS.Length - 1 Step 1
    '                    delintex(n) = False
    '                    For m As Integer = 0 To FilterIPArray.Count - 1 Step 1
    '                        If StrComp(IPS(n), FilterIPArray(m), CompareMethod.Text) = 0 Then
    '                            '找到筛选IP
    '                            delintex(n) = True
    '                            ipn -= 1
    '                            Exit For
    '                        End If
    '                    Next
    '                Next
    '            End If

    '            If ipn <= 0 Then
    '                '都被筛选了----可能内部筛选器，筛选的过严重，筛选器复位
    '                FilterIPArray.Clear()
    '                ipn = IPS.Length 'IP个数
    '                For n As Integer = 0 To delintex.Length - 1 Step 1
    '                    delintex(n) = False
    '                Next
    '            End If

    '            '处理最终的IP个数
    '            Dim ip(ipn - 1) As String
    '            Dim ipi As Integer = 0
    '            For n As Integer = 0 To delintex.Length - 1 Step 1
    '                If delintex(n) = False Then
    '                    ip(ipi) = IPS(n)
    '                    ipi += 1
    '                End If
    '            Next

    '            'IP地址选择和输出
    '            If ip.Length = 1 Then
    '                '只剩1个IP
    '                GetNetIPv4 = ip(0)
    '                Exit Function
    '            Else
    '                '获取到多个IP
    '                SeleIP = ""
    '                Dim ipselew As New IPSelect
    '                AddHandler ipselew.CloseEvent, AddressOf CloseEvent
    '                ipselew.ShowDialog()
    '                RemoveHandler ipselew.CloseEvent, AddressOf CloseEvent
    '                ipselew.Dispose()

    '                '将剩余IP添加到筛选器
    '                For n As Integer = 0 To ip.Length - 1 Step 1
    '                    If StrComp(ip(n), SeleIP, CompareMethod.Text) <> 0 Then
    '                        FilterIPArray.Add(ip(n))
    '                    End If
    '                Next

    '                '输出
    '                GetNetIPv4 = SeleIP
    '                Exit Function
    '            End If

    '        End If
    '    End If
    'End Function




    ''' <summary>
    ''' 判断字符串是否为网络端口值
    ''' </summary>
    ''' <param name="pn">网络端口值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckIsNetPort(ByVal pn As String) As Boolean
        Dim inipmac As New InterIPMACClass
        Dim result As Boolean = inipmac.端口号校验(pn)
        inipmac.Dispose()
        CheckIsNetPort = result
    End Function

    ''' <summary>
    ''' 获取网卡个数
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetNetCardNum() As Integer
        GetNetCardNum = 0
        Dim ncip() As NetCardIPInf = GetNetCardINF()

        If ncip Is Nothing Then
            Exit Function
        End If

        Dim count As Integer = 0

        For Each nip In ncip
            If nip.IPFlag = True Then
                '取出只有IPv4的网卡信息
                count += 1
            End If
        Next

        GetNetCardNum = count
    End Function

    ''' <summary>
    ''' 获取所有网卡的IPv4的地址信息
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetNetCardIPv4Inf() As NetCardIPv4Inf()
        GetNetCardIPv4Inf = Nothing

        Dim ncip() As NetCardIPInf = GetNetCardINF()

        If ncip Is Nothing Then
            Exit Function
        End If

        Dim nn As New ArrayList
        nn.Clear()

        For Each nip In ncip
            If nip.IPFlag = True Then
                '取出只有IPv4的网卡信息
                nn.Add(nip)
            End If
        Next

        If nn.Count <= 0 Then
            Exit Function
        End If

        Dim nstr(nn.Count - 1) As NetCardIPv4Inf
        Dim nn_temp As NetCardIPv4Inf
        For intex As Integer = 0 To nstr.Length - 1 Step 1
            nn_temp = nn(intex)
            nstr(intex).Gateway = nn_temp.Gateway
            nstr(intex).IP = nn_temp.IP
            nstr(intex).MAC = nn_temp.MAC
            nstr(intex).Name = nn_temp.Name
            nstr(intex).SubIP = nn_temp.SubIP
        Next

        GetNetCardIPv4Inf = nstr

    End Function



    ''' <summary>
    ''' 获取网卡名
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetNetCardName() As String()
        GetNetCardName = Nothing

        Dim ncip() As NetCardIPInf = GetNetCardINF()

        If ncip Is Nothing Then
            Exit Function
        End If

        Dim nn As New ArrayList
        nn.Clear()

        For Each nip In ncip
            If nip.IPFlag = True Then
                '取出只有IPv4的网卡名
                nn.Add(nip.Name)
            End If
        Next

        If nn.Count <= 0 Then
            Exit Function
        End If

        Dim nstr(nn.Count - 1) As String
        For intex As Integer = 0 To nstr.Length - 1 Step 1
            nstr(intex) = nn(intex)
        Next

        GetNetCardName = nstr
    End Function
    

    ''' <summary>
    ''' 根据网卡名 获取IPv4地址
    ''' </summary>
    ''' <param name="netcardname">网卡名</param>
    ''' <returns>IPv4地址</returns>
    ''' <remarks></remarks>
    Public Function GetIPv4FromNetCardName(ByVal netcardname As String) As String
        GetIPv4FromNetCardName = ""

        Dim ncip() As NetCardIPInf = GetNetCardINF()

        If ncip Is Nothing Then
            Exit Function
        End If

        For Each nip In ncip
            If nip.IPFlag = True Then
                '是IPv4
                If StrComp(nip.Name, netcardname, CompareMethod.Text) = 0 Then
                    '找到相同的
                    GetIPv4FromNetCardName = nip.IP
                    Exit Function
                End If
            End If
        Next
        
    End Function

    ''' <summary>
    ''' 判断字符串是否为网络的MAC地址
    ''' </summary>
    ''' <param name="macs">待判断字符串</param>
    ''' <returns>True:是 False:否</returns>
    ''' <remarks></remarks>
    Public Function CheckIsNetMAC(ByVal macs As String) As Boolean
        CheckIsNetMAC = False

        macs = LCase(macs) '转为小写的

        If macs.Length <> 17 Then
            Exit Function
        End If

        Dim fgh() As String = macs.Split("-")
        Dim fgm() As String = macs.Split(":")

        If fgh.Length <> 6 And fgm.Length <> 6 Then
            Exit Function
        End If

        If fgh.Length = 6 Then
            For Each item In fgh
                If item.Length <> 2 Then
                    Exit Function
                End If
                Try
                    Dim itemn As Integer = CInt("&H" & item)
                Catch ex As Exception
                    Exit Function
                End Try
            Next
        Else
            For Each item In fgm
                If item.Length <> 2 Then
                    Exit Function
                End If
                Try
                    Dim itemn As Integer = CInt("&H" & item)
                Catch ex As Exception
                    Exit Function
                End Try
            Next
        End If

        CheckIsNetMAC = True
    End Function


    ''' <summary>
    ''' 判断字符串是否为网络IPv4地址
    ''' </summary>
    ''' <param name="ips">网络IPv4字符串</param>
    ''' <returns>True:是 False:否</returns>
    ''' <remarks></remarks>
    Public Function CheckIsNetIP(ByVal ips As String) As Boolean
        CheckIsNetIP = False

        Try
            System.Net.IPAddress.Parse(ips)
        Catch ex As Exception
            Exit Function
        End Try

        Dim str() As String = ips.Split(".") '以.进行拆分
        If str Is Nothing Then
            Exit Function
        End If

        If str.Length <> 4 Then '没有分成4组
            Exit Function
        End If

        CheckIsNetIP = True
    End Function

    ' ''' <summary>
    ' ''' 判断字符串是否为网络IP地址
    ' ''' </summary>
    ' ''' <param name="ips">网络IP字符串</param>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Public Function CheckIsNetIP(ByVal ips As String) As Boolean
    '    Dim inipmac As New InterIPMACClass
    '    Dim result As Boolean = inipmac.IPV4地址校验(ips)
    '    inipmac.Dispose()
    '    CheckIsNetIP = result
    'End Function

    ''' <summary>
    ''' 比较IP地址
    ''' </summary>
    ''' <param name="ip1"></param>
    ''' <param name="ip2"></param>
    ''' <returns>2:ip1大于ip2  1:ip1=ip2  0:ip1小于ip2 小于0:非法IP</returns>
    Public Function CompareIP(ByVal ip1 As String, ByVal ip2 As String) As Integer
        If CheckIsNetIP(ip1) = False Then
            CompareIP = -1
            Exit Function
        End If

        If CheckIsNetIP(ip2) = False Then
            CompareIP = -2
            Exit Function
        End If


        Dim ipn1() As String = ip1.Split(".")
        Dim ipn2() As String = ip2.Split(".")
        If ipn1.Length <> ipn2.Length Or ipn1.Length <> 4 Then
            CompareIP = -3
            Exit Function
        End If

        Dim iplong1, iplong2 As Long
        iplong1 = 0
        iplong2 = 0
        For n As Integer = 0 To 3 Step 1
            iplong1 *= 1000
            iplong1 += CInt(ipn1(n))

            iplong2 *= 1000
            iplong2 += CInt(ipn2(n))
        Next

        If iplong1 > iplong2 Then
            CompareIP = 2
            Exit Function
        ElseIf iplong1 < iplong2 Then
            CompareIP = 0
            Exit Function
        Else
            CompareIP = 1
            Exit Function
        End If
    End Function

    ''' <summary>
    ''' 判断IP地址是否在指定的范围之内
    ''' </summary>
    ''' <param name="ips">待判断IP地址</param>
    ''' <param name="minip">最小IP地址</param>
    ''' <param name="maxip">最大IP地址</param>
    ''' <returns>True表示在范围之内 False表示不在 或 非法IP</returns>
    Public Function CheckIPOnRange(ByVal ips As String, ByVal minip As String, ByVal maxip As String) As Boolean
        If CheckIsNetIP(ips) = False Then
            CheckIPOnRange = False
            Exit Function
        End If
        If CheckIsNetIP(minip) = False Then
            CheckIPOnRange = False
            Exit Function
        End If
        If CheckIsNetIP(maxip) = False Then
            CheckIPOnRange = False
            Exit Function
        End If

        Dim ipsstr() As String = ips.Split(".")
        Dim minipstr() As String = minip.Split(".")
        Dim maxipstr() As String = maxip.Split(".")
        If ipsstr.Length <> minipstr.Length Or ipsstr.Length <> maxipstr.Length Or maxipstr.Length <> 4 Then
            CheckIPOnRange = False
            Exit Function
        End If

        Dim ipslong, maxiplong, miniplong As Long
        ipslong = 0
        maxiplong = 0
        miniplong = 0
        For n As Integer = 0 To 3 Step 1
            ipslong *= 1000
            ipslong += CInt(ipsstr(n))
            maxiplong *= 1000
            maxiplong += CInt(maxipstr(n))
            miniplong *= 1000
            miniplong += CInt(minipstr(n))
        Next

        If ipslong >= miniplong And ipslong <= maxiplong Then
            CheckIPOnRange = True
        Else
            CheckIPOnRange = False
        End If
    End Function

    ''' <summary>
    ''' 网络IP字符串 转 网络IP值
    ''' </summary>
    ''' <param name="ips">网络IP字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NetIPSToNetIPV(ByVal ips As String) As Integer()
        Dim inipmac As New InterIPMACClass
        Dim result() As Integer = inipmac.IPV4地址串转IPV4地址(ips)
        inipmac.Dispose()
        NetIPSToNetIPV = result
    End Function

    ''' <summary>
    ''' 网络IP值 转 网络IP字符串
    ''' </summary>
    ''' <param name="ip">网络IP值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NetIPVToNetIPS(ByVal ip() As Integer) As String
        Dim inipmac As New InterIPMACClass
        Dim result As String = inipmac.IPV4地址转IPV4地址串(ip)
        inipmac.Dispose()
        NetIPVToNetIPS = result
    End Function

    ''' <summary>
    ''' 判断TCP端口是否被占
    ''' </summary>
    ''' <param name="port">端口号</param>
    ''' <returns>True:被占用 False:未占用</returns>
    ''' <remarks></remarks>
    Public Function CheckTCPPortIsUsed(ByVal port As Integer) As Boolean
        Dim ipProperties As System.Net.NetworkInformation.IPGlobalProperties = System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties()
        Dim ipEndTcpPoints() As System.Net.IPEndPoint = ipProperties.GetActiveTcpListeners
        For Each endPoint As System.Net.IPEndPoint In ipEndTcpPoints
            If endPoint.Port = port Then
                '被占用
                CheckTCPPortIsUsed = True
                Exit Function
            End If
        Next endPoint
        '未被占用
        CheckTCPPortIsUsed = False
    End Function

    ''' <summary>
    ''' 判断UDP端口是否被占
    ''' </summary>
    ''' <param name="port">端口号</param>
    ''' <returns>True:被占用 False:未占用</returns>
    ''' <remarks></remarks>
    Public Function CheckUDPPortIsUsed(ByVal port As Integer) As Boolean
        Dim ipProperties As System.Net.NetworkInformation.IPGlobalProperties = System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties()
        Dim ipEndUdpPoints() As System.Net.IPEndPoint = ipProperties.GetActiveUdpListeners
        For Each endPoint As System.Net.IPEndPoint In ipEndUdpPoints
            If endPoint.Port = port Then
                CheckUDPPortIsUsed = True
                Exit Function
            End If
        Next endPoint
        '未被占用
        CheckUDPPortIsUsed = False
    End Function

    '-------------------------------------------------------------------------------
    Private Structure NetCardIPInf
        Dim Name As String  '网卡名
        Dim MAC As String 'MAC地址
        Dim IPFlag As Boolean 'IP标志 True:表示IPv4  False:表示IPv6
        Dim IPv6 As String 'IPv6地址
        Dim IP As String '网卡IP
        Dim SubIP As String '子网掩码
        Dim Gateway As String '网关
    End Structure

    ''' <summary>
    ''' 获取网卡信息
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetNetCardINF() As NetCardIPInf()
        GetNetCardINF = Nothing

        Dim strComputer As String
        Dim objWMI As Object
        Dim colIP As Object
        Dim IP As Object
        Dim I As Integer
        strComputer = "."
        objWMI = GetObject("winmgmts://" & strComputer & "/root/cimv2")
        colIP = objWMI.ExecQuery _
        ("Select * from Win32_NetworkAdapterConfiguration where IPEnabled=TRUE")

        Dim objarr As New ArrayList
        objarr.Clear()

        For Each IP In colIP
            If Not IsNothing(IP.IPAddress) Then

                For I = LBound(IP.IPAddress) To UBound(IP.IPAddress)

                    Dim nci As New NetCardIPInf

                    nci.IPFlag = False 'IPv6地址
                    nci.Name = IP.Description(I)
                    nci.IP = IP.IPAddress(I)
                    nci.MAC = IP.Macaddress(I)
                    nci.SubIP = ""
                    nci.Gateway = ""
                    If CheckIsNetIP(IP.IPAddress(I)) = True Then
                        'IPv4--有子网掩码 和 网关
                        nci.IPFlag = True 'IPv4地址
                        nci.SubIP = IP.IPSubnet(I)
                        nci.Gateway = IP.DefaultIPGateway(I)
                    End If

                    objarr.Add(nci)

                Next

            End If
        Next

        If objarr.Count <= 0 Then
            Exit Function
        End If



        Dim result(objarr.Count - 1) As NetCardIPInf
        For n As Integer = 0 To result.Length - 1 Step 1
            result(n) = objarr(n)
        Next
        GetNetCardINF = result
    End Function

    'Private Sub GetMyIP1()
    '    '需要.net4.0的平台才能运行
    '    Dim MySearcher As New System.Management.ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration")
    '    For Each MySearcherObj As System.Management.ManagementObject In MySearcher.Get
    '        If CBool(MySearcherObj("IPEnabled")) Then
    '            MsgBox(MySearcherObj("IPAddress")(0) & "  " & MySearcherObj("IPAddress")(1))
    '        End If
    '    Next
    'End Sub

    
    '--------------- FilterIPArray相关 --------------------
    Private Sub FilterIPArray_Init()
        FilterIPArray_Dispose()
        FilterIPArray = New ArrayList
        FilterIPArray.Clear()
    End Sub

    Private Sub FilterIPArray_Dispose()
        If FilterIPArray IsNot Nothing Then
            FilterIPArray.Clear()
        End If
        FilterIPArray = Nothing
    End Sub


    Private Sub CloseEvent(ByVal sip As String)
        SeleIP = sip
    End Sub


    Private Sub 自身复位()
        FilterIPArray_Dispose()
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
