Public Class CheckUpdateCnfOPR
    Implements IDisposable


    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    ' 【1】、提供软件工具升级自身的配置接口
    '        1、运行前，先将检查更新参数保存到exe同目录下的ini中
    '        2、接着将exe所在目录及子目录的所有文件 拷贝到 临时目录
    '        3、运行临时目录的exe文件
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Event OutPutSuccessEvent() '导出成功事件
    Public Event OutPutFailEvent() '导出失败事件
    Public Event InPutSuccessEvent() '导入成功事件
    Public Event InPutFailEvent() '导入失败事件
    Public Event StartCheckUpdateSuccess()
    Public Event StartCheckUpdateFail(ByVal failstr As String) '启动失败事件(失败原因)

    Public Structure CheckUpdateCnfType
        Dim CheckUpdateFFN As String '检查更新工具全文件名
        'Dim Check_ProToolCUPath As String '检查更新软件的源路径
        Dim CheckUpdatePath As String '检查更新软件的源路径
        '
        Dim Check_NoUpdateFolders() As String '不更新目录
        Dim Check_NoUpdateFiles() As String '不更新文件
        '
        Dim Check_ProToolPath As String '目标软件的源路径
        Dim Check_ProToolProN As String '目标软件的项目号
        Dim Check_ProToolType As String '目标软件的类型号
        Dim Check_ProToolModel As String '目标软件的型号
        Dim Check_ProToolVersion As String '目标软件的版本号
        Dim Check_ProToolName As String '目标软件的名称
    End Structure

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private CheckUpdateCnf As CheckUpdateCnfType = Nothing
    Private ToolOprObj As ToolOPR = Nothing
    Private CheckUpdateToolExName As String = ".cut" '所使用的扩展名
    Private CheckUpdateINIFileName As String = "Check.ini"
    'ini文件相关段名 和 键名
    Private NoCheck_SecFolderStr As String = "NoCheckFolder" '不检查更新目录段名
    Private NoCheck_SecFilerStr As String = "NoCheckFiler" '不检查更新文件段名
    Private NoCheck_CountKeyStr As String = "Count" '不检查更新内容个数键名
    '
    Private Check_SecNameStr As String = "Check" '通用检查段名
    Private Check_ProNumKeyStr As String = "ProN" '目标软件_项目名键名
    Private Check_TypeKeyStr As String = "Type" '目标软件_类型名键名
    Private Check_VersionKeyStr As String = "Version" '目标软件_版本键名
    Private Check_ModelKeyStr As String = "Model" '目标软件_型号键名
    Private Check_NameKeyStr As String = "Name" '目标软件_名称键名
    Private Check_PathKeyStr As String = "Path" '目标软件_存放路径名键名
    Private Check_CUPathKeyStr As String = "CUPath" '更新程序_存放路径名键名
    '工作临时目录
    Private CheckTempPath As String = System.IO.Path.GetTempPath() & Diagnostics.Process.GetCurrentProcess.ProcessName 'C:\Users\Administrator\AppData\Local\Temp
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Sub New(ByVal cuc As CheckUpdateCnfType)
        CheckUpdateCnf = cuc
        ToolOprObj_Init()
    End Sub

    Sub New()
        CheckUpdateCnf = Nothing
        ToolOprObj_Init()
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 运行检查更新工具
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub StartCheckUpdateExe()
        '保证每次启动检查更新之前，检查比对的内容是最新且有效的
        WriteNewCheckUpdateInfToIni()
        '拷贝到临时目录，并运行
        ToolOprObj.StarToolExe(CheckUpdateCnf.CheckUpdateFFN, True)
    End Sub

    ''' <summary>
    ''' 导入检查更新工具
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub InPutCheckUpdateTool()
        ToolOprObj.InPutTool(CheckUpdateCnf.CheckUpdateFFN)
    End Sub

    ''' <summary>
    ''' 导出检查更新工具
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub OutPutCheckUpdateTool()
        ToolOprObj.OutPutTool(CheckUpdateCnf.CheckUpdateFFN)
    End Sub

    ''' <summary>
    ''' 从ini输出检查更新信息
    ''' </summary>
    ''' <param name="cuct">输出的信息</param>
    ''' <returns>True:表示信息完整 False:表示信息不完整</returns>
    ''' <remarks></remarks>
    Public Function OutCheckUpdateInfFormIni(ByRef cuct As CheckUpdateCnfType) As Boolean
        OutCheckUpdateInfFormIni = False
        cuct.Check_ProToolName = ""
        cuct.Check_ProToolPath = ""
        cuct.Check_ProToolProN = ""
        cuct.Check_ProToolType = ""
        cuct.Check_ProToolVersion = ""
        cuct.Check_ProToolModel = ""
        cuct.CheckUpdateFFN = ""
        cuct = ReadNewCheckUpdateInfFormIni()
        If cuct.Check_ProToolName.Equals("") = False And
           cuct.Check_ProToolPath.Equals("") = False And
           cuct.Check_ProToolProN.Equals("") = False And
           cuct.Check_ProToolType.Equals("") = False And
           cuct.Check_ProToolVersion.Equals("") = False And
           cuct.Check_ProToolModel.Equals("") = False And
           cuct.CheckUpdateFFN.Equals("") = False Then
            OutCheckUpdateInfFormIni = True
        End If
    End Function
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '写最新的检查更新信息到ini
    Private Sub WriteNewCheckUpdateInfToIni()
        Dim iniobj As New MyDll.IniOPR
        Dim iniffn As String = System.IO.Path.GetDirectoryName(CheckUpdateCnf.CheckUpdateFFN) & "\" & CheckUpdateINIFileName
        '检查存在---删除
        If System.IO.File.Exists(iniffn) = True Then
            '文件存在
            System.IO.File.Delete(iniffn)
        End If
        '
        iniobj.WriteStrINI(Check_SecNameStr, Check_NameKeyStr, CheckUpdateCnf.Check_ProToolName, iniffn)
        iniobj.WriteStrINI(Check_SecNameStr, Check_VersionKeyStr, CheckUpdateCnf.Check_ProToolVersion, iniffn)
        iniobj.WriteStrINI(Check_SecNameStr, Check_PathKeyStr, CheckUpdateCnf.Check_ProToolPath, iniffn)
        iniobj.WriteStrINI(Check_SecNameStr, Check_CUPathKeyStr, System.IO.Path.GetDirectoryName(CheckUpdateCnf.CheckUpdateFFN), iniffn)
        iniobj.WriteStrINI(Check_SecNameStr, Check_ProNumKeyStr, CheckUpdateCnf.Check_ProToolProN, iniffn)
        iniobj.WriteStrINI(Check_SecNameStr, Check_TypeKeyStr, CheckUpdateCnf.Check_ProToolType, iniffn)
        iniobj.WriteStrINI(Check_SecNameStr, Check_ModelKeyStr, CheckUpdateCnf.Check_ProToolModel, iniffn)
        '写入不更新目录
        If CheckUpdateCnf.Check_NoUpdateFolders IsNot Nothing Then
            If CheckUpdateCnf.Check_NoUpdateFolders.Length > 0 Then
                iniobj.WriteStrINI(NoCheck_SecFolderStr, NoCheck_CountKeyStr, CheckUpdateCnf.Check_NoUpdateFolders.Length.ToString, iniffn)
                For fn As Integer = 0 To CheckUpdateCnf.Check_NoUpdateFolders.Length - 1 Step 1
                    iniobj.WriteStrINI(NoCheck_SecFolderStr, fn.ToString, CheckUpdateCnf.Check_NoUpdateFolders(fn), iniffn)
                Next
            End If
        End If
        '写入不更新文件
        If CheckUpdateCnf.Check_NoUpdateFiles IsNot Nothing Then '
            If CheckUpdateCnf.Check_NoUpdateFiles.Length > 0 Then
                iniobj.WriteStrINI(NoCheck_SecFilerStr, NoCheck_CountKeyStr, CheckUpdateCnf.Check_NoUpdateFiles.Length.ToString, iniffn)
                For fn As Integer = 0 To CheckUpdateCnf.Check_NoUpdateFiles.Length - 1 Step 1
                    iniobj.WriteStrINI(NoCheck_SecFilerStr, fn.ToString, CheckUpdateCnf.Check_NoUpdateFiles(fn), iniffn)
                Next
            End If
        End If
        iniobj.Dispose()
    End Sub

    '从ini读最新的检查更新信息
    Private Function ReadNewCheckUpdateInfFormIni() As CheckUpdateCnfType
        ReadNewCheckUpdateInfFormIni = Nothing
        Dim iniobj As New MyDll.IniOPR
        Dim iniffn As String = My.Application.Info.DirectoryPath & "\" & CheckUpdateINIFileName
        '检查存在---删除
        If System.IO.File.Exists(iniffn) = True Then
            'ini存在
            Dim result As CheckUpdateCnfType = Nothing
            result.CheckUpdateFFN = iniffn
            result.CheckUpdatePath = iniobj.GetStrFromINI(Check_SecNameStr, Check_CUPathKeyStr, "", iniffn)
            result.Check_ProToolVersion = iniobj.GetStrFromINI(Check_SecNameStr, Check_VersionKeyStr, "", iniffn)
            result.Check_ProToolType = iniobj.GetStrFromINI(Check_SecNameStr, Check_TypeKeyStr, "", iniffn)
            result.Check_ProToolProN = iniobj.GetStrFromINI(Check_SecNameStr, Check_ProNumKeyStr, "", iniffn)
            result.Check_ProToolPath = iniobj.GetStrFromINI(Check_SecNameStr, Check_PathKeyStr, "", iniffn)
            result.Check_ProToolName = iniobj.GetStrFromINI(Check_SecNameStr, Check_NameKeyStr, "", iniffn)
            result.Check_ProToolModel = iniobj.GetStrFromINI(Check_SecNameStr, Check_ModelKeyStr, "", iniffn)
            '不更新目录
            result.Check_NoUpdateFolders = Nothing
            Dim strtemp As String = iniobj.GetStrFromINI(NoCheck_SecFolderStr, NoCheck_CountKeyStr, "0", iniffn)
            Dim num As Integer
            Try
                num = CInt(strtemp)
                If num > 0 Then
                    ReDim result.Check_NoUpdateFolders(num - 1)
                    For n As Integer = 0 To num - 1 Step 1
                        result.Check_NoUpdateFolders(n) = iniobj.GetStrFromINI(NoCheck_SecFolderStr, n.ToString, "", iniffn)
                    Next
                End If
            Catch ex As Exception
                result.Check_NoUpdateFolders = Nothing
            End Try
            '不更新文件
            result.Check_NoUpdateFiles = Nothing
            strtemp = iniobj.GetStrFromINI(NoCheck_SecFilerStr, NoCheck_CountKeyStr, "0", iniffn)
            Try
                num = CInt(strtemp)
                If num > 0 Then
                    ReDim result.Check_NoUpdateFiles(num - 1)
                    For n As Integer = 0 To num - 1 Step 1
                        result.Check_NoUpdateFiles(n) = iniobj.GetStrFromINI(NoCheck_SecFilerStr, n.ToString, "", iniffn)
                    Next
                End If
            Catch ex As Exception
                result.Check_NoUpdateFiles = Nothing
            End Try
            ReadNewCheckUpdateInfFormIni = result
        End If
        iniobj.Dispose()
    End Function

    '----------- ToolOprObj相关 -------------------
    Private Sub ToolOprObj_Init()
        ToolOprObj_Dispose()
        ToolOprObj = New ToolOPR(CheckUpdateToolExName)
        AddHandler ToolOprObj.InPutFailEvent, AddressOf Tool_InPutFailEvent
        AddHandler ToolOprObj.InPutSuccessEvent, AddressOf Tool_InPutSuccessEvent
        AddHandler ToolOprObj.OutPutFailEvent, AddressOf Tool_OutPutFailEvent
        AddHandler ToolOprObj.OutPutSuccessEvent, AddressOf Tool_OutPutSuccessEvent
        'AddHandler ToolOprObj.StartRunEvent, AddressOf Tool_StartRunEvent
        AddHandler ToolOprObj.RunFailEvent, AddressOf Tool_RunFailEvent
        AddHandler ToolOprObj.RunSuccessEvent, AddressOf Tool_RunSuccessEvent
    End Sub

    Private Sub ToolOprObj_Dispose()
        If ToolOprObj IsNot Nothing Then
            RemoveHandler ToolOprObj.InPutFailEvent, AddressOf Tool_InPutFailEvent
            RemoveHandler ToolOprObj.InPutSuccessEvent, AddressOf Tool_InPutSuccessEvent
            RemoveHandler ToolOprObj.OutPutFailEvent, AddressOf Tool_OutPutFailEvent
            RemoveHandler ToolOprObj.OutPutSuccessEvent, AddressOf Tool_OutPutSuccessEvent
            'RemoveHandler ToolOprObj.StartRunEvent, AddressOf Tool_StartRunEvent
            RemoveHandler ToolOprObj.RunFailEvent, AddressOf Tool_RunFailEvent
            RemoveHandler ToolOprObj.RunSuccessEvent, AddressOf Tool_RunSuccessEvent
            ToolOprObj.Dispose()
        End If
        ToolOprObj = Nothing
    End Sub

    Private Sub Tool_InPutFailEvent()
        RaiseEvent InPutFailEvent()
    End Sub

    Private Sub Tool_InPutSuccessEvent()
        RaiseEvent InPutSuccessEvent()
    End Sub

    Private Sub Tool_OutPutFailEvent()
        RaiseEvent OutPutFailEvent()
    End Sub

    Private Sub Tool_OutPutSuccessEvent()
        RaiseEvent OutPutSuccessEvent()
    End Sub

    'Private Sub Tool_StartRunEvent()
    '    '保证每次启动检查更新之前，检查比对的内容是最新且有效的
    '    'WriteNewCheckUpdateInfToIni()
    'End Sub

    Private Sub Tool_RunFailEvent(ByVal failstr As String)
        RaiseEvent StartCheckUpdateFail(failstr)
    End Sub

    Private Sub Tool_RunSuccessEvent()
        RaiseEvent StartCheckUpdateSuccess()
    End Sub


    Private Sub SelfReset()
        CheckUpdateCnf = Nothing
        ToolOprObj_Dispose()
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                SelfReset()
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
