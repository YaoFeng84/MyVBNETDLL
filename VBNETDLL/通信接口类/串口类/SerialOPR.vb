Public Class SerialOPR
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Enum SerialDataBitType
        bit_5
        bit_6
        bit_7
        bit_8
        End_Nothing
    End Enum
    Public Enum SerialBaudRateType
        B_1200
        B_2400
        B_4800
        B_9600
        B_19200
        B_38400
        B_57600
        B_115200
        B_230400
        B_460800
        B_921600
        End_Nothing
    End Enum
    Public Enum SerialFlowType
        Hardware
        'Software
        None
        End_Nothing
    End Enum
    Public Structure SerialPara
        Dim PortName As String '串口名，如COM3
        Dim BaudRate As SerialBaudRateType '波特率
        Dim DataBit As SerialDataBitType
        Dim StopBit As System.IO.Ports.StopBits
        Dim Parity As System.IO.Ports.Parity
        Dim FlowControl As SerialFlowType
    End Structure

    Public Event ReceivedDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)
    Public Event CloseEvent()
    Public Event ReceivedErrorEvent()
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private SerialObj As System.IO.Ports.SerialPort = Nothing
    Private ReceThread As System.Threading.Thread = Nothing   '建立一个接收线程

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    'Sub New()

    'End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Function GetPortNames() As String()
        GetPortNames = System.IO.Ports.SerialPort.GetPortNames()
    End Function

    Public Function Open(ByVal para As SerialPara) As String

        SerialObj_Init()

        'If SerialObj.IsOpen = True Then
        '    Open = "串口已开启!!"
        '    Exit Function
        'End If

        If para.PortName.Length <= 3 Then
            Open = "PortName值异常，如COM3"
            Exit Function
        End If
        If StrComp("COM", Mid(para.PortName, 1, 3), CompareMethod.Text) <> 0 Then
            Open = "PortName值异常，如COM3"
            Exit Function
        End If
        Try
            Dim pn As Integer = CInt(Mid(para.PortName, 4, para.PortName.Length - 3))
        Catch ex As Exception
            Open = "PortName值异常，如COM3"
            Exit Function
        End Try

        '-----------------串口号
        SerialObj.PortName = para.PortName

        '-----------------波特率
        If para.BaudRate = SerialBaudRateType.B_1200 Then
            SerialObj.BaudRate = 1200
        ElseIf para.BaudRate = SerialBaudRateType.B_2400 Then
            SerialObj.BaudRate = 2400
        ElseIf para.BaudRate = SerialBaudRateType.B_4800 Then
            SerialObj.BaudRate = 4800
        ElseIf para.BaudRate = SerialBaudRateType.B_9600 Then
            SerialObj.BaudRate = 9600
        ElseIf para.BaudRate = SerialBaudRateType.B_19200 Then
            SerialObj.BaudRate = 19200
        ElseIf para.BaudRate = SerialBaudRateType.B_38400 Then
            SerialObj.BaudRate = 38400
        ElseIf para.BaudRate = SerialBaudRateType.B_57600 Then
            SerialObj.BaudRate = 57600
        ElseIf para.BaudRate = SerialBaudRateType.B_115200 Then
            SerialObj.BaudRate = 115200
        ElseIf para.BaudRate = SerialBaudRateType.B_230400 Then
            SerialObj.BaudRate = 230400
        ElseIf para.BaudRate = SerialBaudRateType.B_460800 Then
            SerialObj.BaudRate = 460800
        ElseIf para.BaudRate = SerialBaudRateType.B_921600 Then
            SerialObj.BaudRate = 921600
        Else
            Open = "BaudRate值异常"
            Exit Function
        End If

        '-----------------数据位
        If para.DataBit = SerialDataBitType.bit_5 Then
            SerialObj.DataBits = 5
        ElseIf para.DataBit = SerialDataBitType.bit_6 Then
            SerialObj.DataBits = 6
        ElseIf para.DataBit = SerialDataBitType.bit_7 Then
            SerialObj.DataBits = 7
        ElseIf para.DataBit = SerialDataBitType.bit_8 Then
            SerialObj.DataBits = 8
        Else
            Open = "DataBits值异常"
            Exit Function
        End If

        '-----------------停止位
        SerialObj.StopBits = para.StopBit

        '-----------------流控
        SerialObj.Handshake = IO.Ports.Handshake.None
        If para.FlowControl = SerialFlowType.Hardware Then
            SerialObj.Handshake = IO.Ports.Handshake.RequestToSend '设置后，发送时，底层硬件自己根据CTS信号来发送 或 卡住线程。接收时，底层硬件自己输出RTS。
            SerialObj.WriteBufferSize = 10
            SerialObj.ReadBufferSize = 10

            'SerialObj.RtsEnable = True  ‘注意，Handshake设置为RequestToSend时，该RtsEnable将无权限设置，由底层硬件自己控制
            'SerialObj.CtsHolding

            'ElseIf para.FlowControl = SerialFlowType.Software Then
            '    SerialObj.Handshake = IO.Ports.Handshake.XOnXOff

        End If

        '-----------------校验位
        SerialObj.Parity = IO.Ports.Parity.None
        If para.Parity = IO.Ports.Parity.Odd Then
            SerialObj.Parity = IO.Ports.Parity.Odd
        ElseIf para.Parity = IO.Ports.Parity.Even Then
            SerialObj.Parity = IO.Ports.Parity.Even
        End If


        'SerialObj.DiscardInBuffer() '清缓存

        Try
            SerialObj.Open()
        Catch ex As Exception
            Open = "开启失败"
            Exit Function
        End Try

        ReceThread_InitAndStart()

        Open = "OK"
    End Function

    ''' <summary>
    ''' 阻塞型发送数据接口
    ''' </summary>
    ''' <param name="sp">待发送的字节数组</param>
    ''' <returns>小于0：发送失败，其他值：返回实际发送的字节数</returns>
    ''' <remarks></remarks>
    Public Function Send(ByVal sp() As Byte) As Integer
        Send = -1
        If SerialObj Is Nothing Then
            '无实例
            Exit Function
        End If

        If SerialObj.IsOpen = False Then
            '未开启
            Exit Function
        End If
        'Dim wn As Integer = SerialObj.BytesToWrite '获取发送缓存中的字节数

        Dim sl As UInteger = sp.Length

        Send = 0

        If sl > 0 Then
            'Dim sendnum As Integer = 0 '已发送字节量
            'If SerialObj.Handshake = IO.Ports.Handshake.RequestToSend Then
            '    While sendnum < sl 'And SerialObj.CtsHolding = True
            '        SerialObj.Write(sp, sendnum, 1) '当无CTS信号时，线程会卡住的
            '        sendnum += 1
            '    End While
            '    Send = sendnum
            'Else
            '    SerialObj.Write(sp, 0, sp.Length)
            '    Send = sp.Length
            'End If

            SerialObj.Write(sp, 0, sp.Length) '当硬流控 且 无CTS信号时，发送线程会卡住的
            Send = sp.Length

        End If

    End Function

    ''' <summary>
    ''' 阻塞型发送数据接口
    ''' </summary>
    ''' <param name="sp">待发送的字节数组</param>
    ''' <param name="offset">偏移量</param>
    ''' <param name="sl">待发送字节数</param>
    ''' <returns>小于0：发送失败，其他值：返回实际发送的字节数</returns>
    ''' <remarks></remarks>
    Public Function Send(ByVal sp() As Byte, ByVal offset As UInteger, ByVal sl As UInteger) As Integer
        Send = -1
        If SerialObj Is Nothing Then
            '无实例
            Exit Function
        End If

        If SerialObj.IsOpen = False Then
            '未开启
            Exit Function
        End If
        'Dim wn As Integer = SerialObj.BytesToWrite '获取发送缓存中的字节数

        Send = 0
        If sl > 0 Then
            'Dim sendnum As Integer = 0 '已发送字节量
            'If SerialObj.Handshake = IO.Ports.Handshake.RequestToSend Then
            '    While sendnum < sl 'And SerialObj.CtsHolding = True
            '        'Threading.Thread.Sleep(1)
            '        SerialObj.Write(sp, offset + sendnum, 1) '当无CTS信号时，线程会卡住的
            '        sendnum += 1
            '    End While
            '    Send = sendnum
            'Else
            '    SerialObj.Write(sp, offset, sl)
            '    Send = sl 'sp.Length 'SerialObj.BytesToWrite - wn
            'End If

            Try
                SerialObj.Write(sp, offset, sl) '当硬流控 且 无CTS信号时，发送线程会卡住的
                Send = sl
            Catch ex As Exception
            End Try

        End If

    End Function

    ''' <summary>
    ''' 输出Cts状态
    ''' </summary>
    ''' <returns>小等于0：禁止发送  大于0：允许发送</returns>
    ''' <remarks></remarks>
    Public Function OutCtsStatus() As Integer
        OutCtsStatus = -1 '未定义，未开启
        If SerialObj IsNot Nothing Then
            If SerialObj.IsOpen = True Then
                If SerialObj.CtsHolding = True Then
                    '允许发送
                    OutCtsStatus = 1
                Else
                    '禁止发送
                    OutCtsStatus = 0
                End If
            End If
        End If
    End Function

    'Public Sub DisableReceive()
    '    If SerialObj IsNot Nothing Then
    '        SerialObj.RtsEnable = False
    '        MsgBox("禁止接收")
    '    End If
    'End Sub

    'Public Sub EnableReceive()
    '    If SerialObj IsNot Nothing Then
    '        SerialObj.RtsEnable = True
    '        MsgBox("允许接收")
    '    End If
    'End Sub

    Public Sub Close()
        'SendThread_Dispose()
        ReceThread_Dispose()
        SerialObj_Dispose()
    End Sub


    'Public Function Send(ByVal str As String) As Integer
    '    Send = -1
    '    If SerialObj.IsOpen = False Then
    '        '未开启
    '        Exit Function
    '    End If
    '    'Dim wn As Integer = SerialObj.BytesToWrite '获取发送缓存中的字节数
    '    SerialObj.Write(str)
    '    Send = str.Length 'SerialObj.BytesToWrite - wn
    'End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    'Private Sub 收到数据事件(ByVal sender As Object, ByVal e As System.IO.Ports.SerialDataReceivedEventArgs)
    '    If SerialObj.BytesToRead > 0 Then
    '        '接收缓存字节数 大于0  表示有收到数据

    '    End If
    'End Sub

    '-------------- SerialObj相关 ------------------------------------
    Private Sub SerialObj_Init()
        SerialObj_Dispose()
        SerialObj = New System.IO.Ports.SerialPort
        'AddHandler SerialObj.DataReceived, AddressOf 收到数据事件
        AddHandler SerialObj.ErrorReceived, AddressOf 接收错误事件
    End Sub

    Private Sub SerialObj_Dispose()
        If SerialObj IsNot Nothing Then
            'RemoveHandler SerialObj.DataReceived, AddressOf 收到数据事件
            RemoveHandler SerialObj.ErrorReceived, AddressOf 接收错误事件
            Try
                SerialObj.Close()
            Catch ex As Exception
            End Try

            Try
                SerialObj.Dispose()
            Catch ex As Exception
            End Try
        End If
        SerialObj = Nothing
    End Sub

    Private Sub 接收错误事件(ByVal sender As Object, ByVal e As System.IO.Ports.SerialErrorReceivedEventArgs)
        RaiseEvent ReceivedErrorEvent()
    End Sub


    '------------------ ReceThread相关 ----------------------------------
    Private Sub ReceThread_InitAndStart()
        ReceThread_Dispose()
        ReceThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ReceThread方法))
        ReceThread.IsBackground = True
        ReceThread.Start()
    End Sub

    Private Sub ReceThread_Dispose()
        If ReceThread IsNot Nothing Then
            If ReceThread.IsAlive = True Then
                ReceThread.Abort()
            End If
        End If
        ReceThread = Nothing
    End Sub

    Private Sub ReceThread方法()
        Dim sleepms As Integer
        Dim rn As Integer
        While True
            Try
                rn = SerialObj.BytesToRead '获取读缓存字节数
            Catch ex As Exception
                RaiseEvent CloseEvent()
                Exit Sub
            End Try

            If rn > 0 Then
                '接收缓存字节数 大于0  表示有收到数据
                If rn > 1024 Then
                    rn = 1024
                End If
                Dim rdata(rn - 1) As Byte

                Try
                    rn = SerialObj.Read(rdata, 0, rn)
                Catch ex As Exception
                    RaiseEvent CloseEvent()
                    Exit Sub
                End Try

                If rn > 0 Then
                    RaiseEvent ReceivedDataEvent(rdata, rn)
                End If
                sleepms = 1
            Else
                sleepms = 10
            End If
            Threading.Thread.Sleep(sleepms)
        End While
    End Sub

    '------------------ SendThread相关 -----------------------------------
    'Private Sub SendThread_InitAndStart()
    '    SendThread_Dispose()
    '    SendThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf SendThread_Method))
    '    SendThread.IsBackground = True
    '    SendThread.Start()
    'End Sub

    'Private Sub SendThread_Dispose()
    '    If SendThread IsNot Nothing Then
    '        If SendThread.IsAlive = True Then
    '            SendThread.Abort()
    '        End If
    '    End If
    '    SendThread = Nothing
    'End Sub

    'Private Sub SendThread_Method()

    'End Sub



    Private Sub 自身复位()
        'SendThread_Dispose()
        ReceThread_Dispose()
        SerialObj_Dispose()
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
