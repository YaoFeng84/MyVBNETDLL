Class SingleUSBOPR
    Implements IDisposable

    Private Declare Function OpenUSBPort Lib "USBDLL.dll" (ByVal num As Integer, ByRef vid As Byte, ByRef pid As Byte, ByRef gb As Integer) As Integer
    Private Declare Sub CloseUSBPort Lib "USBDLL.dll" (ByRef gb As Integer)
    Private Declare Function WriteUSBPort Lib "USBDLL.dll" (ByVal gb As Integer, ByRef WFdata As Byte, ByVal Wlen As Integer, ByVal WTimeOut As UInteger) As Integer
    Private Declare Function ReadUSBPort Lib "USBDLL.dll" (ByVal gb As Integer, ByRef RFdata As Byte, ByVal Rlen As Integer, ByVal RTimeOut As UInteger) As Integer
    Private Declare Function IsPrinterError Lib "USBDLL.dll" (ByVal gb As Integer) As Integer

    Private USB数据处理线程 As System.Threading.Thread = Nothing   '建立一个USB数据处理线程
    Private USB数据处理循环标志 As Boolean = False


    Private 缓存切换互斥标志 As System.Threading.AutoResetEvent
    Private ReceBufferFlag As Boolean = False 'False时接收缓存为1，输出缓存为2  True时接收缓存为2，输出缓存为1
    Private ReceBufferMaxSize As UInteger = 20480 '20K字节
    Private ReceBuffer1(ReceBufferMaxSize) As Byte '20K缓存
    Private RB1Len As UInteger = 0 '缓存1有效数据字节数
    Private ReceBuffer2(ReceBufferMaxSize) As Byte '20K缓存
    Private RB2Len As UInteger = 0

    Private USB扫描线程 As System.Threading.Thread = Nothing   '建立一个USB扫描线程
    Private USB扫描线程循环标志 As Boolean = False
    Private USB接收数据循环标志 As Boolean = False
    Private PIDStr As String = ""
    Private VIDStr As String = ""
    Private 操作句柄 As Integer = -222
    Private 操作端口号 As Integer = -222




    Public Event USB设备接入事件(ByVal 端口号 As UInteger, ByRef 使用 As Boolean)
    Public Event USB设备断开事件(ByVal 端口号 As UInteger)
    Public Event USB设备收到数据事件(ByVal 端口号 As UInteger, ByVal rd() As Byte, ByVal rl As Integer)

    Sub New()
        缓存切换互斥标志 = New System.Threading.AutoResetEvent(True)
        自身复位()
    End Sub

    Public Function ScanfUSB(ByVal pid As String, ByVal vid As String) As Boolean

        If ((pid.Length <> 4) Or (vid.Length <> 4)) Then
            ScanfUSB = False
            Exit Function
        End If

        自身复位()

        PIDStr = LCase(pid) '需要转为小写
        VIDStr = LCase(vid) '需要转为小写

        USB扫描线程事件解绑()
        USB扫描线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf USB扫描线程方法))
        USB扫描线程.IsBackground = True
        USB扫描线程.Start()

        ScanfUSB = True
    End Function

    Public Sub CloseUSB()
        自身复位()
    End Sub

    Public Function WriteUSBData(ByVal dp() As Byte, ByVal wl As Integer) As Integer
        If 操作句柄 < 0 Then
            WriteUSBData = -1 '没有开启端口
            Exit Function
        End If

        Dim wnum As Integer = 0
        Dim snum As Integer = 0

        While wl
            snum = wl
            If wl > 64 Then
                snum = 64
            End If

            Try
                snum = WriteUSBPort(操作句柄, dp(wnum), snum, 0)
            Catch ex As Exception
                Exit While
            End Try


            wnum = wnum + snum
            wl = wl - snum

        End While


        WriteUSBData = wnum
    End Function

    'Public Function CheckUSB() As Boolean
    '    Dim re As Integer = IsPrinterError(操作句柄)
    '    If re = 0 Then
    '        CheckUSB = True
    '    Else
    '        MsgBox(re.ToString)
    '        CheckUSB = False
    '    End If
    'End Function







    'Private Function 缓存判断() As Boolean
    '    缓存互斥标志.WaitOne()    '申请发送资源  
    '    缓存判断 = ReceBufferFlag
    '    缓存互斥标志.Set()    '释放发送资源
    'End Function

    'Private Sub 缓存设置(ByVal bf As Boolean)
    '    缓存互斥标志.WaitOne()    '申请发送资源  
    '    ReceBufferFlag = bf
    '    缓存互斥标志.Set()    '释放发送资源
    'End Sub







    Private Sub 判断并缓存切换()
        缓存切换互斥标志.WaitOne()    '申请发送资源  
        If ReceBufferFlag = True Then
            '当前缓存1输出，判断缓存2
            If RB2Len > 0 Then
                '缓存2有数据
                ReceBufferFlag = False '切换到缓存2
                RB1Len = 0 '缓存1清0
            End If
        Else
            '当前缓存2输出，判断缓存1
            If RB1Len > 0 Then
                '缓存1有数据
                'MsgBox("2")
                ReceBufferFlag = True  '切换到缓存1
                RB2Len = 0 '缓存2清0
            End If
        End If
        缓存切换互斥标志.Set()    '释放发送资源
    End Sub

    Private Sub 数据保存处理(ByVal rdata() As Byte, ByVal rlen As UInteger)
        Dim slen As UInteger = rlen

        缓存切换互斥标志.WaitOne()    '申请发送资源  


        If ReceBufferFlag = False Then
            '缓存1
            If ((RB1Len + rlen) > ReceBufferMaxSize) Then
                slen = (ReceBufferMaxSize - RB1Len)
            End If
            If slen > 0 Then
                'MsgBox("1")
                For sn As Integer = 0 To slen - 1 Step 1
                    ReceBuffer1(RB1Len + sn) = rdata(sn)
                Next
                RB1Len = RB1Len + slen
            End If
        Else
            '缓存2
            If ((RB2Len + rlen) > ReceBufferMaxSize) Then
                slen = (ReceBufferMaxSize - RB2Len)
            End If
            If slen > 0 Then
                For sn As Integer = 0 To slen - 1 Step 1
                    ReceBuffer2(RB2Len + sn) = rdata(sn)
                Next
                RB2Len = RB2Len + slen
            End If
        End If

        缓存切换互斥标志.Set()    '释放发送资源

    End Sub






    Private Sub USB扫描线程方法()
        USB扫描线程循环标志 = True
        USB接收数据循环标志 = False
        Dim gb As Integer = -22222

        Dim vid() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(VIDStr)
        Dim pid() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(PIDStr)

        While USB扫描线程循环标志 = True

            System.Threading.Thread.Sleep(100)

            For intex As UInteger = 1 To 127 Step 1
                If OpenUSBPort(intex, vid(0), pid(0), gb) = 0 Then
                    '新端口号有设备接入
                    Dim 使用否 As Boolean = False
                    操作句柄 = gb
                    操作端口号 = intex
                    RaiseEvent USB设备接入事件(intex, 使用否)
                    If (使用否 = True) Then
                        '外部程序使用了该端口设备，结束扫描
                        操作句柄 = gb
                        操作端口号 = intex
                        USB接收数据循环标志 = True
                        USB扫描线程循环标志 = False
                        Exit For
                    Else
                        '外部程序不使用该端口设备
                        操作句柄 = -222
                        操作端口号 = -222
                        CloseUSBPort(gb) '关闭该端口号对应的句柄
                    End If
                End If
            Next


        End While

        'MsgBox("开始接收")


        Dim 固定数据长度 As Integer = 1024  'USB固定每次传输的最大数据包的长度应小等于1024个字节
        Dim rdata(固定数据长度 - 1) As Byte
        Dim rlen As Integer

        '缓存清空并准备
        RB1Len = 0
        RB2Len = 0
        ReceBufferFlag = False

        If USB接收数据循环标志 = True Then
            USB数据处理线程事件解绑() '先进行解绑
            USB数据处理线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf USB数据处理线程方法))
            USB数据处理线程.IsBackground = True
            USB数据处理线程.Start()

            'ReadUSBPort(操作句柄, rdata(0), 固定数据长度, 100)
        End If

        While USB接收数据循环标志 = True

            rlen = ReadUSBPort(操作句柄, rdata(0), 固定数据长度, 0) '如果设置了超时，会导致接收到的数据异常，故此处不使用读超时
            If rlen > 0 Then
                '读到数据
                'RaiseEvent USB设备收到数据事件(pn, rdata, rlen)
                数据保存处理(rdata, rlen) '此处用另一线程来产生收到数据事件，主要原因是防止事件触发后没有及时返回继续读数据，而导致数据丢失

            ElseIf rlen < 0 Then
                '设备断开
                CloseUSBPort(操作句柄)
                RaiseEvent USB设备断开事件(操作端口号)
                USB接收数据循环标志 = False
            End If

        End While

        'MsgBox("线程结束")

        CloseUSBPort(操作句柄)
        USB数据处理线程事件解绑()
        USB扫描线程事件解绑()

    End Sub


    Private Sub USB数据处理线程方法()
        USB数据处理循环标志 = True

        While USB数据处理循环标志 = True

            If ReceBufferFlag = True Then
                '缓存1

                If RB1Len > 0 Then
                    '还有数据待输出
                    'MsgBox("3")
                    RaiseEvent USB设备收到数据事件(操作端口号, ReceBuffer1, RB1Len)
                    RB1Len = 0
                Else
                    '无数据，判断另一缓存是否有数据
                    判断并缓存切换()
                End If
            Else
                '缓存2
                If RB2Len > 0 Then
                    '还有数据待输出
                    RaiseEvent USB设备收到数据事件(操作端口号, ReceBuffer2, RB2Len)
                    RB2Len = 0
                Else
                    '无数据，判断另一缓存是否有数据
                    判断并缓存切换()
                End If
            End If
            System.Threading.Thread.Sleep(10)
        End While

    End Sub



    Private Sub USB扫描线程事件解绑()
        USB扫描线程循环标志 = False
        USB接收数据循环标志 = False
        If USB扫描线程 IsNot Nothing Then
            USB扫描线程.Abort()
            USB扫描线程 = Nothing
            'MsgBox("结束扫描")
        End If
    End Sub

    Private Sub USB数据处理线程事件解绑()
        USB数据处理循环标志 = False
        If USB数据处理线程 IsNot Nothing Then
            USB数据处理线程.Abort()
            USB数据处理线程 = Nothing
            'MsgBox("结束处理")
        End If
    End Sub


    Private Sub 自身复位()

        USB扫描线程循环标志 = False
        USB接收数据循环标志 = False
        USB数据处理循环标志 = False

        RB1Len = 0
        RB2Len = 0
        ReceBufferFlag = False

        If 操作句柄 >= 0 Then
            '表示端口打开了
            CloseUSBPort(操作句柄)
        End If
        操作句柄 = -222
        操作端口号 = -222
        PIDStr = ""
        VIDStr = ""
        USB数据处理线程事件解绑()
        USB扫描线程事件解绑()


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
