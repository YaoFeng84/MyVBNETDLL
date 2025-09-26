Public Class ParaOPR
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 【1】、本类是封装了 本地参数操作 和 远程参数操作（后台）的集合体
    ' 【2】、实际使用，根据需求，调用和响应相关的函数和事件
    ' 【3】、两个事件 和 InputData 函数属于 远程参数操作(后台)的功能，其他的都是本地参数操作
    ' 
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 输出数据事件
    ''' </summary>
    ''' <param name="dp">数据首地址</param>
    ''' <param name="dl">数据字节数</param>
    ''' <remarks></remarks>
    Public Event OutputDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)

    ''' <summary>
    ''' 请求检查ID事件
    ''' </summary>
    ''' <param name="ids">提供的ID</param>
    ''' <param name="result">返回检查结果:True为正确ID False为错误ID</param>
    ''' <remarks></remarks>
    Public Event RequestCheckIDEvent(ByVal ids As String, ByRef result As Boolean)

    ''' <summary>
    ''' 修改(远程、本地、(写、恢复出厂值))参数成功事件
    ''' </summary>
    ''' <param name="tabname">修改的表名</param>
    ''' <remarks></remarks>
    Public Event ModifyParaSuccessEvent(ByVal tabname As String)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private LocalParaObje As LocalParaOPR = Nothing
    '远程参数操作后台
    Private RemoteParaBackObj As RemoteParaOPR_B_NIR = Nothing
    '
    Private LocalParaSource As LocalParaOPR.LocalParaType = Nothing
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 实例化
    ''' </summary>
    ''' <param name="lpt">参数源数据</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal lpt As LocalParaOPR.LocalParaType)
        LocalParaSource = lpt '实例化
        LocalParaObje_Init(LocalParaSource)
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 获取参数值---代码操作
    ''' </summary>
    ''' <param name="tname">参数所在的表名</param>
    ''' <param name="pname">待获取的参数名</param>
    ''' <returns>获取到的参数值</returns>
    ''' <remarks></remarks>
    Public Function GetParaValue(ByVal tname As String, ByVal pname As String) As String
        GetParaValue = LocalParaObje.GetParaValue(tname, pname)
    End Function


    ''' <summary>
    ''' 设置参数值---代码操作
    ''' </summary>
    ''' <param name="tname">参数所在的表名</param>
    ''' <param name="pname">待设置的参数名</param>
    ''' <param name="pvalue">待设置的参数值</param>
    ''' <returns>返回OK表示设置成功 其他表示设置失败信息</returns>
    ''' <remarks></remarks>
    Public Function SetParaValue(ByVal tname As String, ByVal pname As String, ByVal pvalue As String) As String
        SetParaValue = LocalParaObje.SetParaValue(tname, pname, pvalue)
    End Function


    ''' <summary>
    ''' 将指定表的所有参数恢复出厂值---代码操作
    ''' </summary>
    ''' <param name="tname">待恢复出厂值的表名</param>
    ''' <returns>OK表示恢复成功 其他表示恢复失败信息</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultValue(ByVal tname As String) As String
        SetDefaultValue = LocalParaObje.SetDefaultValue(tname)
    End Function


    ''' <summary>
    ''' 将指定表的指定参数恢复出厂值---代码操作
    ''' </summary>
    ''' <param name="tname">待恢复出厂值的表名</param>
    ''' <param name="paraname">待恢复出厂值的参数名</param>
    ''' <returns>OK表示恢复成功 其他表示恢复失败信息</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultValue(ByVal tname As String, ByVal paraname As String) As String
        SetDefaultValue = LocalParaObje.SetDefaultValue(tname, paraname)
    End Function

    ''' <summary>
    ''' 从文件导入到本地参数
    ''' </summary>
    ''' <param name="ffn">待导入的全文件名</param>
    ''' <returns>小于0:文件名未找到 或 不存在，其他值:导入成功参数的个数</returns>
    ''' <remarks>导入参数专用</remarks>
    Public Function InputLocalParaFromFile(ByVal ffn As String) As Integer
        InputLocalParaFromFile = LocalParaObje.InputParaFromFile(ffn)
    End Function

    ''' <summary>
    ''' 触发显示本地参数操作的UI窗口---用户操作
    ''' 显示所有空密码的参数表
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub DisplayParaWindows()
        LocalParaObje.DisplayParaWindows()
    End Sub

    ''' <summary>
    ''' 显示指定名称的参数表
    ''' </summary>
    ''' <param name="tablename">待显示的表名</param>
    ''' <remarks></remarks>
    Public Sub DisplayParaWindows(ByVal tablename() As String)
        LocalParaObje.DisplayParaWindows(tablename)
    End Sub

    '--------------------------------------------------
    ''' <summary>
    ''' 远程参数操作【后端】的输入数据接口
    ''' </summary>
    ''' <param name="rp">数据首地址</param>
    ''' <param name="offset">有效数据偏移首地址的字节数</param>
    ''' <param name="rl">有效数据的字节数</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function InputData(ByVal rp() As Byte, ByVal offset As UInteger, ByVal rl As UInteger) As UInteger
        InputData = 0
        If RemoteParaBackObj IsNot Nothing And rl > 0 Then
            InputData = RemoteParaBackObj.InBufferData(rp, offset, rl)
        End If
    End Function

    ''' <summary>
    ''' 启动远程参数后台功能
    ''' </summary>
    ''' <param name="size">最大缓存字节数(要大于一条完整指令，大等于50K)</param>
    ''' <param name="sec">缓存自动清空最大秒数(一般用在网络环境较差时，该值要大点，大于0)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function EnableRemoteParaOpr(ByVal size As UInteger, ByVal sec As UInteger) As Boolean
        '此处之所以单独使用一个接口，是因为如果size和sec这两个值也是参数，那么在本地参数实例化之前，是无法获取到这两个值的，所以，只能使用后期来开启了
        EnableRemoteParaOpr = False
        If size > 0 And sec > 0 Then
            RemoteParaBackObj_Init(LocalParaSource, size, sec)
            EnableRemoteParaOpr = True
        End If
    End Function
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '---------------- LocalParaObje相关 -----------------
    Private Sub LocalParaObje_Init(ByVal lpt As LocalParaOPR.LocalParaType)
        LocalParaObje_Dispose()
        LocalParaObje = New LocalParaOPR(lpt)
        AddHandler LocalParaObje.LocalUserModifyParaSuccessEvent, AddressOf LocalUserModifyParaSuccessEvent
    End Sub

    Private Sub LocalParaObje_Dispose()
        If LocalParaObje IsNot Nothing Then
            RemoveHandler LocalParaObje.LocalUserModifyParaSuccessEvent, AddressOf LocalUserModifyParaSuccessEvent
            LocalParaObje.Dispose()
        End If
        LocalParaObje = Nothing
    End Sub

    Private Sub LocalUserModifyParaSuccessEvent(ByVal tabname As String)
        '用户通过本地UI修改参数成功后，产生的事件
        RaiseEvent ModifyParaSuccessEvent(tabname)
    End Sub

    '-------------- RemoteParaBackObj相关 ------------------------
    'maxcommandsize:单条指令最大字节数
    'maxcleandatasec:指令应答缓存呆数据最长秒数
    Private Sub RemoteParaBackObj_Init(ByVal lpt As LocalParaOPR.LocalParaType, ByVal maxcommandsize As UInteger, ByVal maxcleandatasec As UInteger)
        RemoteParaBackObj_Dispose()
        Dim RemoteParaBackCnf As MyDll.ParaTabPage_Base.RemoteParaTable_B
        RemoteParaBackCnf.OprBufferMaxSize = maxcommandsize
        RemoteParaBackCnf.OprWaitMaxSecNum = maxcleandatasec
        RemoteParaBackCnf.LocalParaConfig = lpt
        RemoteParaBackObj = New MyDll.RemoteParaOPR_B_NIR(RemoteParaBackCnf)
        AddHandler RemoteParaBackObj.OutDataEvent, AddressOf OutDataEvent
        AddHandler RemoteParaBackObj.CheckIDSEvent, AddressOf CheckIDSEvent
        AddHandler RemoteParaBackObj.ModifySuccessEvent, AddressOf ModifySuccessEvent
        '
        AddHandler RemoteParaBackObj.RequestUpdateEvent, AddressOf RequestUpdateEvent
        AddHandler RemoteParaBackObj.RequestDefaultFactoryEvent, AddressOf RequestDefaultFactoryEvent
        AddHandler RemoteParaBackObj.RequestSetParaEvent, AddressOf RequestSetParaEvent
    End Sub

    Private Sub RemoteParaBackObj_Dispose()
        If RemoteParaBackObj IsNot Nothing Then
            RemoveHandler RemoteParaBackObj.OutDataEvent, AddressOf OutDataEvent
            RemoveHandler RemoteParaBackObj.CheckIDSEvent, AddressOf CheckIDSEvent
            RemoveHandler RemoteParaBackObj.ModifySuccessEvent, AddressOf ModifySuccessEvent
            '
            RemoveHandler RemoteParaBackObj.RequestUpdateEvent, AddressOf RequestUpdateEvent
            RemoveHandler RemoteParaBackObj.RequestDefaultFactoryEvent, AddressOf RequestDefaultFactoryEvent
            RemoveHandler RemoteParaBackObj.RequestSetParaEvent, AddressOf RequestSetParaEvent
            RemoteParaBackObj.Dispose()
        End If
        RemoteParaBackObj = Nothing
    End Sub

    Private Sub CheckIDSEvent(ByVal ids As String, ByRef result As Boolean)
        result = False
        RaiseEvent RequestCheckIDEvent(ids, result)
    End Sub

    Private Sub OutDataEvent(ByVal dp() As Byte, ByVal dl As UInteger)
        RaiseEvent OutputDataEvent(dp, dl)
    End Sub

    Private Sub ModifySuccessEvent(ByVal tabname As String)
        '参数被远程修改成功后，要通知相关操作模块进行更新同步
        LocalParaObje.RefreshValue()
        RaiseEvent ModifyParaSuccessEvent(tabname)
    End Sub

    Private Sub RequestUpdateEvent(ByRef ppt() As ParaTabPage_Base.ParaPageType)
        ppt = LocalParaObje.OutPPT()
    End Sub

    Private Sub RequestDefaultFactoryEvent(ByVal tabname As String, ByRef result As String)
        result = LocalParaObje.SetDefaultValue(tabname)
    End Sub

    Private Sub RequestSetParaEvent(ByVal tabname As String, ByVal pname As String, ByVal pvalue As String, ByRef result As String)
        result = LocalParaObje.SetParaValue(tabname, pname, pvalue)
    End Sub






    Private Sub SelfReset()
        LocalParaObje_Dispose()
        RemoteParaBackObj_Dispose()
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
