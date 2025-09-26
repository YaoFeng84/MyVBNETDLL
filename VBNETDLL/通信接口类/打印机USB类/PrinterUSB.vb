Public Class PrinterUSB
    Implements IDisposable

    Private Declare Function PrintUSB_OpenPort Lib "MyMFCDll.dll" (ByVal idn As Integer, ByVal vids() As Byte, ByVal pids() As Byte, ByRef gb As Integer) As Integer
    Private Declare Function PrintUSB_WritePort_V2 Lib "MyMFCDll.dll" (ByVal gb As Integer, ByVal WFdata() As Byte, ByVal offset As Integer, ByVal Wlen As Integer, ByRef WEveAdd As Integer) As Integer
    Private Declare Function PrintUSB_ReadPort_V2 Lib "MyMFCDll.dll" (ByVal gb As Integer, ByVal RFdata() As Byte, ByVal Rlen As Integer, ByRef REveAdd As Integer) As Integer
    Private Declare Function PrintUSB_GetDeviceID Lib "MyMFCDll.dll" (ByVal gb As Integer, ByVal ds() As Byte, ByVal dl As Integer) As Integer '返回小于0获取失败，大于0实际有效字节数
    Private Declare Function PrintUSB_GetStatus Lib "MyMFCDll.dll" (ByVal gb As Integer, ByVal ds() As Byte, ByVal dl As Integer) As Integer '返回小于0获取失败，返回1个字节正常
    Private Declare Function PrintUSB_SoftReset Lib "MyMFCDll.dll" (ByVal gb As Integer) As Integer '返回0成功 小于0失败
    Private Declare Sub PrintUSB_ClosePort_V2 Lib "MyMFCDll.dll" (ByRef gb As Integer, ByRef REveadd As Integer, ByRef WEveadd As Integer)


    Public Event ReceDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)
    Public Event CloseEvent()

    '
    Private ReceDataThread As System.Threading.Thread = Nothing   '建立一个USB扫描线程
    Private ReceDataThreadLoopFlag As Boolean = False
    '
    Private PortHandel As Integer = -1 '端口句柄
    Private REventAdd As Integer = -1 '读端口读事件地址
    Private WEventAdd As Integer = -1

    Sub New()

    End Sub

    ''' <summary>
    ''' 开启打印机USB端口
    ''' </summary>
    ''' <param name="pids">USB的PID，不分大小写</param>
    ''' <param name="vids">USB的VID，不分大小写</param>
    ''' <returns>OK:开启成功 其他:开启失败</returns>
    ''' <remarks></remarks>
    Public Function Open(ByVal pids As String, ByVal vids As String) As String

        If System.IO.File.Exists(My.Application.Info.DirectoryPath & "\MyMFCDll.dll") = False Then
            Open = "缺少MyMFCDll.dll"
            Exit Function
        End If

        If pids.Length <> 4 Then
            Open = "非法PID"
            Exit Function
        End If

        If vids.Length <> 4 Then
            Open = "非法VID"
            Exit Function
        End If

        Close()

        Dim pidb() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(LCase(pids))
        Dim vidb() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(LCase(vids))

        Dim oresult As Integer

        For pn As Integer = 0 To 127 Step 1

            oresult = PrintUSB_OpenPort(pn, vidb, pidb, PortHandel)

            If oresult = 0 Then
                ReceDataThread_InitAndStart()
                Open = "OK"
                Exit Function
            End If

        Next

        PortHandel = -1

        Open = "未找到USB设备"
    End Function

    ''' <summary>
    ''' 关闭打印机USB端口
    ''' </summary>
    ''' <returns>True:关闭成功 False:关闭失败</returns>
    ''' <remarks></remarks>
    Public Function Close() As Boolean

        ReceDataThread_Dispose()

        If PortHandel > 0 Then
            Try
                PrintUSB_ClosePort_V2(PortHandel, REventAdd, WEventAdd)
            Catch ex As Exception
            End Try
        End If
        PortHandel = -1

        Close = True
    End Function

    ''' <summary>
    ''' 往打印机USB端口发送数据
    ''' </summary>
    ''' <param name="sp">待发数据首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="sl">发送字节数</param>
    ''' <returns>实际发送的字节数</returns>
    ''' <remarks></remarks>
    Public Function SendData(ByVal sp() As Byte, ByVal offset As UInteger, ByVal sl As UInteger) As UInteger
        Dim sn As Integer = 0
        SendData = 0
        'MsgBox("sl = " & sl.ToString)
        If PortHandel > 0 Then
            sn = PrintUSB_WritePort_V2(PortHandel, sp, offset, sl, WEventAdd)
            'MsgBox("sl = " & sn.ToString)
            If sn > 0 Then
                SendData = sn
            End If
        End If
    End Function

    ''' <summary>
    ''' 获取设备枚举信息
    ''' </summary>
    ''' <param name="sp">存放空间首地址</param>
    ''' <param name="sl">存储空间字节数</param>
    ''' <returns>小于0:获取失败 其他值:获取到的有效字节数</returns>
    ''' <remarks></remarks>
    Public Function GetDeviceIDInfo(ByVal sp() As Byte, ByVal sl As UInteger) As Integer
        GetDeviceIDInfo = -1
        If PortHandel > 0 Then
            Try
                GetDeviceIDInfo = PrintUSB_GetDeviceID(PortHandel, sp, sl)
            Catch ex As Exception
            End Try
        End If
    End Function

    ''' <summary>
    ''' 获取打印机状态，如0x18
    ''' </summary>
    ''' <param name="sp">存放空间首地址</param>
    ''' <param name="sl">存储空间字节数</param>
    ''' <returns>小于0:获取失败 其他值:获取到的有效字节数</returns>
    ''' <remarks>正常返回只有1个字节数，如0x18等</remarks>
    Public Function GetStatus(ByVal sp() As Byte, ByVal sl As UInteger) As Integer
        GetStatus = -1
        If PortHandel > 0 Then
            Try
                GetStatus = PrintUSB_GetStatus(PortHandel, sp, sl)
            Catch ex As Exception
            End Try
        End If
    End Function

    ''' <summary>
    ''' 对打印机进行软复位
    ''' </summary>
    ''' <returns>True:成功  False:失败</returns>
    ''' <remarks></remarks>
    Public Function SoftReset() As Boolean
        SoftReset = False
        If PortHandel > 0 Then
            Try
                If PrintUSB_SoftReset(PortHandel) = 0 Then
                    SoftReset = True
                End If
            Catch ex As Exception
            End Try
        End If
    End Function

    '************ ReceDataThread相关 **************
    Private Sub ReceDataThread_InitAndStart()
        ReceDataThread_Dispose()
        ReceDataThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ReceDataThread_Method)) '实例化线程对象
        ReceDataThread.IsBackground = True '线程后台运行
        ReceDataThread.Start() '启动线程
    End Sub

    Private Sub ReceDataThread_Dispose()
        ReceDataThreadLoopFlag = False
        If ReceDataThread IsNot Nothing Then
            If ReceDataThread.IsAlive = True Then
                ReceDataThread.Abort()
            End If
        End If
        ReceDataThread = Nothing
    End Sub

    Private Sub ReceDataThread_Method()
        Dim rd(1024) As Byte
        Dim rl As Integer

        ReceDataThreadLoopFlag = True

        While ReceDataThreadLoopFlag = True
            Threading.Thread.Sleep(1)
            If PortHandel > 0 Then

                Try
                    rl = 0
                    rl = PrintUSB_ReadPort_V2(PortHandel, rd, rd.Length, REventAdd)
                    If rl > 0 Then
                        '读到数据

                        RaiseEvent ReceDataEvent(rd, rl)

                    ElseIf rl < 0 Then
                        '设备断开了
                        ReceDataThreadLoopFlag = False
                        RaiseEvent CloseEvent()
                        'MsgBox("设备断开了")
                        Exit Sub
                    End If
                Catch ex As Exception
                    ReceDataThreadLoopFlag = False
                    RaiseEvent CloseEvent()
                    'MsgBox(ex.ToString)
                    Exit Sub
                End Try

            End If
        End While

    End Sub




    Private Sub SelfReset()
        Close()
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
