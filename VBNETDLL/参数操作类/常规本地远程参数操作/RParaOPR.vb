Public Class RParaOPR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 【1】、远程参数操作的【前端】类
    ' 
    ' 
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Event OutputDataEvent(ByVal dp() As Byte, ByVal rl As UInteger)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    'Private OperationThread As System.Threading.Thread = Nothing   '建立一个操作线程
    'Private OperationThreadLoopFlag As Boolean = False
    '远程参数操作相关
    Private RemoteParaObj As RemoteParaOPR_W = Nothing
    Private RemoteParaCNF As ParaTabPage_Base.RemoteParaTable_W = Nothing
    'Private RemoteParaOutDataFlag As Boolean = False

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New(ByVal cnf As ParaTabPage_Base.RemoteParaTable_W)
        RemoteParaCNF = cnf
    End Sub


    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    '0:用户参数 1:高级参数 2:工厂参数 3:版本参数
    '需要使用UI主线程来调用!!!
    Public Sub GetAllPara(ByVal pm As Integer, ByVal did As String)

        RemoteParaCNF.DeviceID = did
        RemoteParaCNF.CMDMode = MyDll.ParaTabPage_Base.AccessPermissionType.UserLevel
        'MsgBox(RemoteParaCNF.DeviceID)
        If pm = 1 Then
            RemoteParaCNF.CMDMode = MyDll.ParaTabPage_Base.AccessPermissionType.AdvanceLevel
        ElseIf pm = 2 Then
            RemoteParaCNF.CMDMode = MyDll.ParaTabPage_Base.AccessPermissionType.FactoryLevel
        ElseIf pm = 3 Then
            RemoteParaCNF.CMDMode = MyDll.ParaTabPage_Base.AccessPermissionType.VersionLevel
        End If


        RemoteParaObj_Init(RemoteParaCNF)
        RemoteParaObj.GetRemotePara()

    End Sub

    ''' <summary>
    ''' 远程参数操作【后端】的输入数据接口
    ''' </summary>
    ''' <param name="rp">数据首地址</param>
    ''' <param name="offset">有效数据偏移首地址的字节数</param>
    ''' <param name="rl">有效数据的字节数</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function InputData(ByVal rp() As Byte, ByVal offset As Byte, ByVal rl As UInteger) As UInteger
        InputData = 0
        If RemoteParaObj IsNot Nothing And rl > 0 Then
            InputData = RemoteParaObj.InBufferData(rp, offset, rl)
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------

    '----------------- 远程参数操作相关 -----------
    Private Sub RemoteParaObj_Init(ByVal rpcnf As MyDll.ParaTabPage_Base.RemoteParaTable_W)
        RemoteParaObj_Dispose()
        RemoteParaObj = New MyDll.RemoteParaOPR_W(rpcnf)
        AddHandler RemoteParaObj.OprationOKEvent, AddressOf OprationOKEvent
        AddHandler RemoteParaObj.WindowsCloseEvent, AddressOf WindowsCloseEvent
        AddHandler RemoteParaObj.OutDataEvent, AddressOf OutDataEvent
    End Sub

    Private Sub RemoteParaObj_Dispose()
        If RemoteParaObj IsNot Nothing Then
            RemoveHandler RemoteParaObj.OprationOKEvent, AddressOf OprationOKEvent
            RemoveHandler RemoteParaObj.WindowsCloseEvent, AddressOf WindowsCloseEvent
            RemoveHandler RemoteParaObj.OutDataEvent, AddressOf OutDataEvent
            'MsgBox("ud")
            RemoteParaObj.Dispose()
        End If
        RemoteParaObj = Nothing
    End Sub

    Private Sub OprationOKEvent(ByVal timeoutflag As Boolean)
        'Dim RecodeFunName As String = "OprationOKEvent"
        'If timeoutflag = False Then
        '    '正常结束
        '    'MsgBox("正常结束")
        '    '用户端_停止()
        '    ''此处不可用StopParaOpr，如果用StopParaOpr，会导致无法开启窗口
        '    'LogRecoder.AddRecode(打印机ID, RecodeModuleName & RecodeFunName, "获取远程参数_成功")
        'Else
        '    '超时结束
        '    'MsgBox("超时结束")
        '    'StopParaOpr()
        '    'LogRecoder.AddRecode(打印机ID, RecodeModuleName & RecodeFunName, "获取远程参数_超时")
        'End If
        '
        '用户端_状态 = UserStatusType.IDLE
        'OperationThreadLoopFlag = False
        'InterfaceCtrl.InterfaceClose()
    End Sub

    Private Sub WindowsCloseEvent()
        'MsgBox("关闭窗口了")
        Try
            RemoteParaObj.Dispose()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub OutDataEvent(ByVal dp() As Byte, ByVal rl As UInteger)
        RaiseEvent OutputDataEvent(dp, rl)
    End Sub






    Private Sub SelfReset()
        'RemoteParaOutDataFlag = False
        'OperationThread_Dispose()
        RemoteParaObj_Dispose()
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
