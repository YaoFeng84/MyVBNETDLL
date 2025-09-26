Public Class ProcessOPR
    Implements IDisposable

    ''' <summary>
    ''' 根据标题名和窗体类别,返回窗体的句柄
    ''' </summary>
    ''' <param name="lpClassName">窗体类的名字</param>
    ''' <param name="lpWindowName">窗体标题名字</param>
    ''' <returns>窗口名柄</returns>
    ''' <remarks></remarks>
    Private Declare Function FindWindow Lib "user32" Alias "FindWindowA" (ByVal lpClassName As String, ByVal lpWindowName As String) As Long

    ''' <summary>
    ''' 根据句柄，获取进程ID
    ''' </summary>
    ''' <param name="Hwnd">句柄</param>
    ''' <param name="lpdwProcessId">返回的进程ID</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Declare Function GetWindowThreadProcessId Lib "user32" (ByVal Hwnd As Long, ByRef lpdwProcessId As Long) As Long

    '-------------------------------------------------------------------------------------------------------------------------------------------------------

    '''' <summary>
    '''' 通过窗口名，输入该窗口进程的PID
    '''' </summary>
    '''' <param name="windowname">窗口名</param>
    '''' <returns>0:未找到 大于0:窗口进程ID</returns>
    '''' <remarks></remarks>
    'Public Function OutputProcessIDByWindowName(ByVal windowname As String) As Long
    '    Dim pid As Long = -1
    '    Dim handle As Long = FindWindow(Nothing, windowname) '获取窗口句柄
    '    If handle > 0 Then
    '        '有获取到句柄
    '        handle = GetWindowThreadProcessId(handle, pid)
    '        If handle > 0 Then
    '            '获取pid成功
    '        End If
    '    End If
    '    OutputProcessIDByWindowName = pid
    'End Function









    '---------------------------------------------------------------------------------------------------------------------

    ''' <summary>
    ''' 通过进程名，输出运行的进程个数
    ''' </summary>
    ''' <param name="processname">进程名</param>
    ''' <returns>运行的进程个数</returns>
    ''' <remarks></remarks>
    Public Function OutputProcessNumByProcessName(ByVal processname As String) As UInteger
        Try
            OutputProcessNumByProcessName = UBound(System.Diagnostics.Process.GetProcessesByName(processname)) + 1
        Catch ex As Exception
            OutputProcessNumByProcessName = 0
        End Try
    End Function

    '''' <summary>
    '''' 通过进程名，输出进程ID
    '''' </summary>
    '''' <param name="processname"></param>
    '''' <returns></returns>
    '''' <remarks></remarks>
    'Public Function OutputProcessIDByProcessName(ByVal processname As String) As Integer()
    '    OutputProcessIDByProcessName = Nothing
    '    Dim processarray() As System.Diagnostics.Process = System.Diagnostics.Process.GetProcessesByName(processname)
    '    If processarray IsNot Nothing Then
    '        Dim pid(processarray.Length - 1) As Integer
    '        Dim intex As Integer = -1
    '        For Each proce In processarray
    '            intex += 1
    '            pid(intex) = proce.Id
    '        Next
    '    End If
    'End Function

 

    ''' <summary>
    ''' 使用新进程来运行exe
    ''' </summary>
    ''' <param name="exeffn">exe全文件名</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function RunExeByNewProcess(ByVal exeffn As String) As System.Diagnostics.Process
        Try
            RunExeByNewProcess = System.Diagnostics.Process.Start(exeffn)
        Catch ex As Exception
            RunExeByNewProcess = Nothing
        End Try
    End Function


    ''' <summary>
    ''' 通过进程名来关闭指定进程
    ''' </summary>
    ''' <param name="processname">进程名</param>
    ''' <returns>True:找到进程并执行关闭 False:未找到进程</returns>
    ''' <remarks></remarks>
    Public Function CloseProcessByProcessName(ByVal processname As String) As Boolean
        CloseProcessByProcessName = False
        Dim processarray() As System.Diagnostics.Process = System.Diagnostics.Process.GetProcessesByName(processname)
        If processarray IsNot Nothing Then
            For Each proce In processarray
                proce.Kill() '关闭进程
                proce.Close() '释放进程资源
                CloseProcessByProcessName = True
            Next
        End If
    End Function



    Private Sub SelfReset()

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
