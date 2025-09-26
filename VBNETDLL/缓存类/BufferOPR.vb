Public Class BufferOPR
    Implements IDisposable

    Private Buffer() As Byte
    Private BufferSize As Integer
    Private BufferStartIntex As Integer
    Private BufferEndIntex As Integer
    Private BufferReadIntex As Integer
    Private BufferWriteIntex As Integer
    Private 缓存互斥标志 As System.Threading.AutoResetEvent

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
        自身复位()
    End Sub

    ''' <summary>
    ''' 缓存复位
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub BufferReset()
        缓存互斥标志.WaitOne()    '申请发送资源  
        自身复位()
        缓存互斥标志.Set()    '释放发送资源
    End Sub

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
        Dim wsize As UInteger = 0
        Dim tempBufferWriteIntex As Integer
        wsize = GetFreeSize() '获取空闲字节数
        If wsize > wl Then
            wsize = wl
        End If

        If wsize > 0 Then
            tempBufferWriteIntex = BufferWriteIntex
            For coun As UInteger = 0 To wsize - 1 Step 1
                Buffer(tempBufferWriteIntex) = wd(coun)
                tempBufferWriteIntex += 1
                If tempBufferWriteIntex > BufferEndIntex Then
                    tempBufferWriteIntex = BufferStartIntex
                End If
            Next
            BufferWriteIntex = tempBufferWriteIntex '都写完后，再更新写索引号
        End If
        

        缓存互斥标志.Set()    '释放发送资源
        BufferWrite = wsize
    End Function

    ''' <summary>
    ''' 写缓存
    ''' </summary>
    ''' <param name="wd">待写数组</param>
    ''' <param name="offset">待写数组偏移字节数</param>
    ''' <param name="wl">待写字节数</param>
    ''' <returns>实际写入的字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferWrite(ByVal wd() As Byte, ByVal offset As UInteger, ByVal wl As UInteger) As Integer
        '写缓存
        缓存互斥标志.WaitOne()    '申请发送资源  
        Dim wsize As UInteger = 0
        Dim tempBufferWriteIntex As Integer
        wsize = GetFreeSize() '获取空闲字节数
        If wsize > wl Then
            wsize = wl
        End If

        If wsize > 0 Then
            tempBufferWriteIntex = BufferWriteIntex
            For coun As UInteger = 0 To wsize - 1 Step 1
                Buffer(tempBufferWriteIntex) = wd(coun + offset)
                tempBufferWriteIntex += 1
                If tempBufferWriteIntex > BufferEndIntex Then
                    tempBufferWriteIntex = BufferStartIntex
                End If
            Next
            BufferWriteIntex = tempBufferWriteIntex '都写完后，再更新写索引号
        End If


        缓存互斥标志.Set()    '释放发送资源
        BufferWrite = wsize
    End Function

    ''' <summary>
    ''' 读缓存
    ''' </summary>
    ''' <param name="rm">True直读 False预读</param>
    ''' <param name="rd">读到数据存放地址</param>
    ''' <param name="rl">待读取字节数</param>
    ''' <returns>实际读到的字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferRead(ByVal rm As Boolean, ByRef rd() As Byte, ByVal rl As UInteger) As Integer
        '读缓存
        缓存互斥标志.WaitOne()    '申请发送资源  
        Dim rsize As UInteger = 0
        Dim rintex As UInteger = BufferReadIntex
        rsize = GetUseSize()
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
            BufferReadIntex = rintex
        End If

        缓存互斥标志.Set()    '释放发送资源
        BufferRead = rsize
    End Function

    ''' <summary>
    ''' 读指针后移
    ''' </summary>
    ''' <param name="rpm">预后移字节数</param>
    ''' <returns>实际后移字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferReadPM(ByVal rpm As UInteger) As UInteger
        '缓存读指针后移
        缓存互斥标志.WaitOne()    '申请发送资源  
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
        缓存互斥标志.Set()    '释放发送资源
        BufferReadPM = mbs
    End Function

    'Public Function BufferWritePM(ByVal wpm As UInteger) As UInteger
    '    '缓存写指针后移
    '    缓存互斥标志.WaitOne()    '申请发送资源  

    '    缓存互斥标志.Set()    '释放发送资源
    'End Function

    ''' <summary>
    ''' 获取缓存有效字节数
    ''' </summary>
    ''' <returns>返回缓存里的有效字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferUserByteSize() As UInteger
        '缓存已用字节数
        缓存互斥标志.WaitOne()    '申请发送资源  
        BufferUserByteSize = GetUseSize()
        缓存互斥标志.Set()    '释放发送资源
    End Function

    ''' <summary>
    ''' 获取缓存有效空闲字节数
    ''' </summary>
    ''' <returns>返回缓存有效空闲字节数</returns>
    ''' <remarks></remarks>
    Public Function BufferFreeByteSize() As UInteger
        '缓存未用字节数
        缓存互斥标志.WaitOne()    '申请发送资源  
        BufferFreeByteSize = GetFreeSize()
        缓存互斥标志.Set()    '释放发送资源
    End Function



    Private Function GetUseSize() As UInteger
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

    Private Function GetFreeSize() As UInteger
        Dim freesize As UInteger = 1
        If BufferReadIntex = BufferWriteIntex Then
            freesize = BufferSize
        ElseIf BufferReadIntex < BufferWriteIntex Then
            freesize = BufferSize - (BufferWriteIntex - BufferReadIntex)
        ElseIf BufferReadIntex > BufferWriteIntex Then
            freesize = BufferReadIntex - BufferWriteIntex
        End If
        GetFreeSize = freesize - 1
    End Function

    Private Sub 自身复位()
        BufferReadIntex = 0
        BufferWriteIntex = 0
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
