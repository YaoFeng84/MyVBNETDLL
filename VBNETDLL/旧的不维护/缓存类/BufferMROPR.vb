Class BufferMROPR
    Implements IDisposable

    '模块特点：
    '[1]、模块写无限制，不受读指针限制。
    '[2]、读指针和写指针相等时，表示空


    Private Buffer() As Byte
    Private BufferSize As Integer
    Private BufferStartIntex As Integer
    Private BufferEndIntex As Integer
    Private BufferWriteIntex As Integer
    Private 缓存互斥标志 As System.Threading.AutoResetEvent
    Private BufferReadIntexList As New ArrayList


    ''' <summary>
    ''' 实例化缓存
    ''' </summary>
    ''' <param name="bufsize"></param>
    ''' <remarks></remarks>
    Sub New(ByVal bufsize As UInteger)
        ReDim Buffer(bufsize)
        BufferSize = bufsize
        BufferStartIntex = 0
        BufferEndIntex = (BufferSize - 1)
        缓存互斥标志 = New System.Threading.AutoResetEvent(True)
        BufferWriteIntex = 0

        BufferReadIntexList.Clear()

    End Sub

    ''' <summary>
    ''' 缓存复位
    ''' </summary>
    ''' <param name="rp">复位读指针号</param>
    ''' <returns>True表示复位成功 False表示指针号不存在或复位失败</returns>
    ''' <remarks></remarks>
    Public Function BufferReset(ByVal rp As UInteger) As Boolean
        缓存互斥标志.WaitOne()    '申请发送资源  
        If (BufferReadIntexList.Count <= 0) Or (rp >= BufferReadIntexList.Count) Then
            BufferReset = False
            缓存互斥标志.Set()    '释放发送资源
            Exit Function
        End If
        BufferReadIntexList(rp) = BufferWriteIntex
        BufferReset = True
        缓存互斥标志.Set()    '释放发送资源
    End Function

    ''' <summary>
    ''' 注册新的读指针
    ''' </summary>
    ''' <returns>返回读指针号</returns>
    ''' <remarks></remarks>
    Public Function BufferRegNewReadPoint() As UInteger
        缓存互斥标志.WaitOne()    '申请发送资源 
        Dim nrp As UInteger = BufferWriteIntex '新注册的读指针和写指针指向同一地址
        BufferReadIntexList.Add(nrp)
        BufferRegNewReadPoint = BufferReadIntexList.Count - 1
        缓存互斥标志.Set()    '释放发送资源
    End Function



    ''' <summary>
    ''' 写缓存
    ''' </summary>
    ''' <param name="wd">待写数组</param>
    ''' <param name="wl">待写字节数</param>
    ''' <returns>实际写入的字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferWrite(ByVal wd() As Byte, ByVal wl As UInteger) As Integer
        '写缓存
        缓存互斥标志.WaitOne()    '申请发送资源  
        Dim wsize As UInteger = wl

        If wsize > 0 Then
            For coun As UInteger = 0 To wsize - 1 Step 1
                Buffer(BufferWriteIntex) = wd(coun)
                BufferWriteIntex = BufferWriteIntex + 1
                If BufferWriteIntex > BufferEndIntex Then
                    BufferWriteIntex = BufferStartIntex
                End If
            Next
        End If


        缓存互斥标志.Set()    '释放发送资源
        BufferWrite = wsize
    End Function


    ''' <summary>
    ''' 读缓存
    ''' </summary>
    ''' <param name="rp">读指针号</param>
    ''' <param name="rm">True直读 False预读</param>
    ''' <param name="rd">读到数据存放地址</param>
    ''' <param name="rl">待读取字节数</param>
    ''' <returns>实际读到的字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferRead(ByVal rp As UInteger, ByVal rm As Boolean, ByRef rd() As Byte, ByVal rl As UInteger) As UInteger
        '读缓存
        缓存互斥标志.WaitOne()    '申请发送资源 

        If (BufferReadIntexList.Count <= 0) Or (rp >= BufferReadIntexList.Count) Then
            BufferRead = 0
            缓存互斥标志.Set()    '释放发送资源
            Exit Function
        End If

        Dim rsize As UInteger = 0
        Dim rintex As UInteger = BufferReadIntexList(rp)
        rsize = GetUseSize(rp)
        If rsize > rl Then
            rsize = rl
        End If

        If rsize > 0 Then
            For coun As UInteger = 0 To rsize - 1 Step 1
                rd(coun) = Buffer(rintex)
                rintex = rintex + 1
                If rintex > BufferEndIntex Then
                    rintex = BufferStartIntex
                End If
            Next
        End If

        If rm = True Then
            '如果是直读
            BufferReadIntexList(rp) = rintex
        End If

        缓存互斥标志.Set()    '释放发送资源
        BufferRead = rsize
    End Function


    ''' <summary>
    ''' 读指针后移
    ''' </summary>
    ''' <param name="rp">读指针号</param>
    ''' <param name="rpm">预后移字节数</param>
    ''' <returns>实际后移字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferReadPM(ByVal rp As UInteger, ByVal rpm As UInteger) As UInteger
        '缓存读指针后移
        缓存互斥标志.WaitOne()    '申请发送资源  

        If (BufferReadIntexList.Count <= 0) Or (rp >= BufferReadIntexList.Count) Then
            BufferReadPM = 0
            缓存互斥标志.Set()    '释放发送资源
            Exit Function
        End If

        Dim BufferReadIntex As Integer = BufferReadIntexList(rp)
        Dim mbs As UInteger = 0
        If BufferReadIntex = BufferWriteIntex Then
            mbs = 0
        ElseIf BufferReadIntex < BufferWriteIntex Then
            mbs = (BufferWriteIntex - BufferReadIntex)
            If rpm < mbs Then
                mbs = rpm
            End If
            BufferReadIntex = BufferReadIntex + mbs
        ElseIf BufferReadIntex > BufferWriteIntex Then
            mbs = (BufferSize - (BufferReadIntex - BufferWriteIntex))
            If mbs > rpm Then
                mbs = rpm
            End If
            Dim fmbs As UInteger = BufferEndIntex - BufferReadIntex
            If mbs <= fmbs Then
                '当前读指针 到 缓存结尾 的字节数 大等于 要移动的字节数
                BufferReadIntex = BufferReadIntex + mbs
            Else
                BufferReadIntex = (BufferStartIntex + mbs - fmbs - 1) '移动读指针
            End If
        End If

        BufferReadIntexList(rp) = BufferReadIntex
        缓存互斥标志.Set()    '释放发送资源
        BufferReadPM = mbs
    End Function


    Private Function GetUseSize(ByVal rp As UInteger) As UInteger
        If (BufferReadIntexList.Count <= 0) Or (rp >= BufferReadIntexList.Count) Then
            GetUseSize = 0
            Exit Function
        End If
        Dim BufferReadIntex As Integer = BufferReadIntexList(rp)
        Dim usesize As UInteger = 0
        If BufferReadIntex = BufferWriteIntex Then
            usesize = 0
        ElseIf BufferReadIntex < BufferWriteIntex Then
            usesize = (BufferWriteIntex - BufferReadIntex)
        ElseIf BufferReadIntex > BufferWriteIntex Then
            usesize = BufferSize - (BufferReadIntex - BufferWriteIntex)
        End If
        GetUseSize = usesize
    End Function

    'Private Function GetFreeSize() As UInteger
    '    Dim freesize As UInteger = 1
    '    If BufferReadIntex = BufferWriteIntex Then
    '        freesize = BufferSize
    '    ElseIf BufferReadIntex < BufferWriteIntex Then
    '        freesize = BufferSize - (BufferWriteIntex - BufferReadIntex)
    '    ElseIf BufferReadIntex > BufferWriteIntex Then
    '        freesize = BufferReadIntex - BufferWriteIntex
    '    End If
    '    GetFreeSize = freesize - 1
    'End Function

    'Private Sub 自身复位()
    '    BufferReadIntex = 0
    '    BufferWriteIntex = 0
    'End Sub



#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                '自身复位()
                BufferReadIntexList.Clear()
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
