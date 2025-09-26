Public Class DataQueueOPR(Of T)
    Implements IDisposable

    '此队列是具有线程安全的队列，支持多线程操作

    Private queue As New System.Collections.Generic.Queue(Of T)()
    Private lockObj As New Object()

    Private WriteEnableFlag As Boolean = True

    Public Sub Enqueue(ByVal item As T)
        SyncLock lockObj ' 这是 VB.NET 推荐的锁定语法，等价于 lock  
            If WriteEnableFlag = True Then
                queue.Enqueue(item)
            End If
        End SyncLock ' VB.NET 中推荐的结束锁定块的语法  
    End Sub

    Public Function Dequeue() As T
        SyncLock lockObj
            If queue.Count = 0 Then
                Dequeue = Nothing ' 或者抛出一个异常  
            Else
                Dequeue = queue.Dequeue()
            End If
        End SyncLock
    End Function

    Public Function Count() As Integer
        SyncLock lockObj
            Count = queue.Count
        End SyncLock
    End Function

    Public Sub Clear()
        SyncLock lockObj
            queue.Clear()
        End SyncLock
    End Sub

    ' ... 其他方法，如Peek、Count等 ...  


    Private Sub SelfReset()
        queue = Nothing
        lockObj = Nothing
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
