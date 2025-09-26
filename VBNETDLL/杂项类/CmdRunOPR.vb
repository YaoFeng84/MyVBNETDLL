Imports System.IO

Public Class CMDRunOPR
    Implements IDisposable

    Private CMDW_Thread As System.Threading.Thread = Nothing
    Private CMDW_CommandStr As String = ""
    Private CMDW_ArgumentStr As String = ""
    Private CMDW_WorkPathStr As String = ""


    ''' <summary>
    ''' 提示信息标志
    ''' </summary>
    Public Enum TipInfoFlag
        CMDW_WorkPath  '工作路径信息
        CMDW_CMDInfo '命令信息
        CMDW_OKInfo '普通信息
        CMDW_WarningInfo '警告信息
        CMDW_ErrInfo '错误信息
    End Enum

    ''' <summary>
    ''' 开始运行事件
    ''' </summary>
    Public Event StartRunEvent()

    ''' <summary>
    ''' 输出运行信息事件
    ''' </summary>
    ''' <param name="infostr">运行信息</param>
    ''' <param name="infoflag">信息标志</param>
    Public Event OutRunTipInfoEvent(ByVal infostr As String, ByVal infoflag As TipInfoFlag)

    ''' <summary>
    ''' 结束运行事件
    ''' </summary>
    Public Event EndRunEvent()




    ''' <summary>
    ''' 不显示命令行的情况下，启动使用命令行来执行命令cmds
    ''' </summary>
    ''' <param name="cmds">待执行的命令，如 cmake --version </param>
    ''' <param name="workingDirectory">在指定路径下执行命令cmds，不填时默认为空。如 F:\1\2>_ 表示在路径F:\1\2下来执行命令 </param>
    ''' <returns>OK:启动成功 其他:启动失败原因</returns>
    Public Function RunCMD(ByVal cmds As String, Optional workingDirectory As String = "") As String

        cmds = Trim(cmds)

        If StrComp(cmds, "", CompareMethod.Text) = 0 Then
            Return "cmds非法！！"
        End If

        '
        Dim fi As Integer = cmds.IndexOf(" ")
        If fi < 0 Then
            '没有空格
            CMDW_ArgumentStr = "" '没有参数
        Else
            '有空格
            CMDW_ArgumentStr = Mid(cmds, fi + 2, cmds.Length - fi - 1) '取出参数
            Dim stemp As String = Mid(cmds, 1, fi)
            cmds = stemp '更新cmds
        End If


        '此时cmds只是一个命令文件，如.exe .bat等
        '可能有两种情况，一种是带有路径的全文件名，另一种是不带路径的（路径由环境变量给出的）
        '故此处不判断命令文件是否存在。
        CMDW_CommandStr = cmds
        '还有一种情况是带有相对地址，此时需要提供workingDirectory结合为绝对地址!!!
        If StrComp(Mid(CMDW_CommandStr, 1, 1), ".", CompareMethod.Text) = 0 Then
            '判断路径是否存在
            If System.IO.Directory.Exists(workingDirectory) = False Then
                Return "cmds参数为相对地址时，workingDirectory不可为空！！"
            End If
            '此处不直接转换，是为了不丢失用于显示的信息，由下面线程再转换
            'CMDW_CommandStr = FilePath_XdAddChangeAbAdd(cmds, workingDirectory)
        End If


        '判断工作路径是否存在
        workingDirectory = Trim(workingDirectory)
        If StrComp(workingDirectory, "", CompareMethod.Text) <> 0 Then
            If System.IO.Directory.Exists(workingDirectory) = False Then
                '不存在--创建
                System.IO.Directory.CreateDirectory(workingDirectory)
                If System.IO.Directory.Exists(workingDirectory) = False Then
                    '创建失败
                    Return "【" & workingDirectory & "】非法！！"
                End If
            End If
        End If
        CMDW_WorkPathStr = workingDirectory

        '----------
        CMDW_Thread_InitAndStart()

        Return "OK"
    End Function

    '------------------------------- CMDW_Thread相关 -------------------------------------------------------------
    Private Sub CMDW_Thread_InitAndStart()
        CMDW_Thread_Dispose()
        CMDW_Thread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf CMDW_Thread_Method)) '实例化线程对象
        CMDW_Thread.IsBackground = True '线程后台运行
        CMDW_Thread.Start() '启动线程

    End Sub

    Private Sub CMDW_Thread_Dispose()
        If CMDW_Thread IsNot Nothing Then
            If CMDW_Thread.IsAlive = True Then
                CMDW_Thread.Abort()
            End If
        End If
        CMDW_Thread = Nothing
    End Sub

    Private Sub CMDW_Thread_Method()

        RaiseEvent StartRunEvent()

        RaiseEvent OutRunTipInfoEvent(vbCrLf & vbCrLf & CMDW_WorkPathStr & " > ", TipInfoFlag.CMDW_WorkPath)
        RaiseEvent OutRunTipInfoEvent(CMDW_CommandStr & " " & CMDW_ArgumentStr & vbCrLf, TipInfoFlag.CMDW_CMDInfo)

        '相对地址 转 绝对地址
        If StrComp(Mid(CMDW_CommandStr, 1, 1), ".", CompareMethod.Text) = 0 Then
            CMDW_CommandStr = _XdAddChangeAbAdd(CMDW_CommandStr, CMDW_WorkPathStr)
        End If

        Dim process As New Process()
        Try
            '在Process.StartInfo中，WorkingDirectory仅设置工作目录，而FileName的相对路径（如.\user\by.bat）会基于当前进程的工作目录解析，而非WorkingDirectory属性。这可能导致路径解析错误。
            process.StartInfo.FileName = CMDW_CommandStr '此处命令文件如果是相对路径，则会将当前进程的路径 与 相对路径相结合来定位命令文件。而不是将process.StartInfo.WorkingDirectory的工作路径 和 相对路径来结合的。
            process.StartInfo.Arguments = CMDW_ArgumentStr
            process.StartInfo.RedirectStandardOutput = True
            process.StartInfo.RedirectStandardError = True
            process.StartInfo.UseShellExecute = False
            process.StartInfo.CreateNoWindow = True
            If Not String.IsNullOrEmpty(CMDW_WorkPathStr) Then
                process.StartInfo.WorkingDirectory = CMDW_WorkPathStr
            End If

            ' 实时捕获标准输出
            'Dim allOutput As New System.Text.StringBuilder()
            AddHandler process.OutputDataReceived, Sub(sender, e)
                                                       If Not String.IsNullOrEmpty(e.Data) Then
                                                           RaiseEvent OutRunTipInfoEvent(e.Data & vbCrLf, TipInfoFlag.CMDW_OKInfo)
                                                           'allOutput.AppendLine(e.Data)
                                                       End If
                                                   End Sub

            ' 实时捕获错误输出
            'Dim allErrors As New System.Text.StringBuilder()
            AddHandler process.ErrorDataReceived, Sub(sender, e)
                                                      If Not String.IsNullOrEmpty(e.Data) Then
                                                          If e.Data.Contains("error:") = True Then
                                                              '含有错误的
                                                              RaiseEvent OutRunTipInfoEvent(e.Data & vbCrLf, TipInfoFlag.CMDW_ErrInfo)
                                                          Else
                                                              RaiseEvent OutRunTipInfoEvent(e.Data & vbCrLf, TipInfoFlag.CMDW_WarningInfo)
                                                          End If

                                                          'allErrors.AppendLine(e.Data)
                                                      End If
                                                  End Sub

            process.Start()
            process.BeginOutputReadLine()
            process.BeginErrorReadLine()
            process.WaitForExit()

            ' 检查退出代码
            If process.ExitCode <> 0 Then
                RaiseEvent OutRunTipInfoEvent($"命令执行失败（退出代码: {process.ExitCode}）" & vbCrLf, TipInfoFlag.CMDW_WarningInfo)
            End If
        Catch ex As Exception
            RaiseEvent OutRunTipInfoEvent(ex.Message, TipInfoFlag.CMDW_WarningInfo)
        Finally

            Try
                If Not process.HasExited Then
                    process.Kill()
                End If
                process.Dispose()
            Catch ex As Exception
            End Try

        End Try


        RaiseEvent OutRunTipInfoEvent(vbCrLf & vbCrLf, TipInfoFlag.CMDW_OKInfo)

        RaiseEvent EndRunEvent()

    End Sub


    '---------------------------------
    '绝对 转 相对
    Private Function _AbAddChangeXdAdd(ByVal str As String, ByVal basepath As String) As String
        ' 检查输入参数是否为空或无效
        If String.IsNullOrEmpty(str) OrElse String.IsNullOrEmpty(basepath) Then
            Return str
        End If

        ' 规范化路径（去除多余的斜杠、解析相对路径等）
        Dim fullStrPath As String = Path.GetFullPath(str)
        Dim fullBasePath As String = Path.GetFullPath(basepath)

        ' 获取盘符（如 "E:" 或 "D:"）
        Dim strDrive As String = Path.GetPathRoot(fullStrPath)
        Dim baseDrive As String = Path.GetPathRoot(fullBasePath)

        ' 如果盘符不同，直接返回原始路径
        If Not String.Equals(strDrive, baseDrive, StringComparison.OrdinalIgnoreCase) Then
            Return str
        End If

        ' 确保 basepath 以目录分隔符结尾（便于计算相对路径）
        If Not fullBasePath.EndsWith(Path.DirectorySeparatorChar.ToString()) Then
            fullBasePath += Path.DirectorySeparatorChar
        End If

        ' 计算相对路径
        Dim relativePath As String = ""
        Dim uriBase As New Uri(fullBasePath)
        Dim uriStr As New Uri(fullStrPath)
        Dim relativeUri As Uri = uriBase.MakeRelativeUri(uriStr)

        ' 将相对路径转换为字符串并处理格式
        relativePath = Uri.UnescapeDataString(relativeUri.ToString())
        relativePath = relativePath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)

        ' 处理相对路径的开头（如果是上级目录，确保以 "..\" 开头）
        If relativePath.StartsWith(".." + Path.DirectorySeparatorChar) = False AndAlso
       relativePath.StartsWith("." + Path.DirectorySeparatorChar) = False Then
            relativePath = "." + Path.DirectorySeparatorChar + relativePath
        End If

        Return relativePath
        ''将strtemp中所有的\转为/
        'Return strtemp.Replace("\", "/")
    End Function

    '相对 转 绝对
    Private Function _XdAddChangeAbAdd(ByVal xdstr As String, ByVal basepath As String) As String
        ' 如果 xdstr 是空字符串或空白，直接返回
        ' 检查输入参数是否为空或无效
        If String.IsNullOrEmpty(xdstr) OrElse String.IsNullOrEmpty(basepath) Then
            Return xdstr
        End If

        ' 检查 xdstr 是否已经是绝对路径（支持 Windows 和 Unix 风格路径）
        If Path.IsPathRooted(xdstr) Then
            ' 如果是绝对路径，直接返回原样
            Return xdstr
        Else
            ' 如果是相对路径，结合 basepath 转换为绝对路径
            ' 确保 basepath 是有效的目录路径（以 \ 或 / 结尾）
            Dim normalizedBasePath As String = Path.GetFullPath(basepath)
            If Not normalizedBasePath.EndsWith(Path.DirectorySeparatorChar) AndAlso
           Not normalizedBasePath.EndsWith(Path.AltDirectorySeparatorChar) Then
                normalizedBasePath += Path.DirectorySeparatorChar
            End If

            ' 合并路径并返回绝对路径
            Return Path.GetFullPath(Path.Combine(normalizedBasePath, xdstr))
        End If
    End Function


    Private Sub SelfReset()
        CMDW_Thread_Dispose()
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
