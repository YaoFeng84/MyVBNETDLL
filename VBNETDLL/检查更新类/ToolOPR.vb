Public Class ToolOPR
    Implements IDisposable


    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    ' 【1】、提供软件工具导入、导出、启动的接口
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
    Public Event StartRunEvent() '启动运行事件
    Public Event RunSuccessEvent() '启动成功事件
    Public Event RunFailEvent(ByVal failstr As String) '启动失败事件(失败原因)

    'Public Structure ToolOprCnfType
    '    Dim ToolFFN As String '工具全文件名
    '    Dim ToolBackExtenName As String '工具备份扩展名
    'End Structure

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private ToolBackExtenName As String = ""
    '工作临时目录
    Private CheckTempPath As String = System.IO.Path.GetTempPath() & Diagnostics.Process.GetCurrentProcess.ProcessName 'C:\Users\Administrator\AppData\Local\Temp
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Sub New(ByVal exname As String)
        ToolBackExtenName = exname
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 运行工具
    ''' </summary>
    ''' <param name="tffn">工具全文件名</param>
    ''' <param name="copyrun">True:拷贝运行 False:直接运行</param>
    ''' <remarks></remarks>
    Public Sub StarToolExe(ByVal tffn As String, ByVal copyrun As Boolean)
        RaiseEvent StartRunEvent()

        Dim CheckUpdateExeFFN As String = ""
        If copyrun = True Then
            '拷贝运行
            '生成临时目录
            Dim temppath As String = CheckTempPath & "\" & Format(DateTime.Now, "yyyyMMddHHmmss")
            'MsgBox(temppath)
            '将更新程序复制到临时目录
            Dim folderopr As New MyDll.FolderOPR
            If folderopr.FolderCopy(System.IO.Path.GetDirectoryName(tffn), temppath) = False Then
                folderopr.Dispose()
                RaiseEvent RunFailEvent("拷贝工具失败，请关闭安全软件再试!!")
                Exit Sub
            End If
            folderopr.Dispose()
            '运行临时目录下的检查更新程序
            CheckUpdateExeFFN = temppath & "\" & System.IO.Path.GetFileNameWithoutExtension(tffn) & ".exe"
        Else
            '直接运行
            CheckUpdateExeFFN = tffn
        End If

        '判断工具是否存在
        If System.IO.File.Exists(CheckUpdateExeFFN) = False Then
            '不存在
            RaiseEvent RunFailEvent("文件【" & CheckUpdateExeFFN & "】不存在！敬请期待！")
        Else
            '存在
            Try
                System.Diagnostics.Process.Start(CheckUpdateExeFFN)
                RaiseEvent RunSuccessEvent()
            Catch ex As Exception
            End Try
        End If
    End Sub

    ''' <summary>
    ''' 导入工具
    ''' </summary>
    ''' <param name="tffn">工具全文件名</param>
    ''' <remarks></remarks>
    Public Sub InPutTool(ByVal tffn As String)
        Dim ofd As New System.Windows.Forms.OpenFileDialog
        ofd.Title = "请选择导入文件..."
        ofd.Filter = "InputFile|*" & ToolBackExtenName
        ofd.Multiselect = False
        ofd.FileName = ""
        If ofd.ShowDialog = Windows.Forms.DialogResult.OK Then
            '点击确认
            Dim ffn As String = ofd.FileName
            If StrComp(LCase(System.IO.Path.GetExtension(ffn)), ToolBackExtenName, CompareMethod.Text) = 0 Then
                '扩展名合法
                If System.IO.File.Exists(ffn) = True Then
                    Dim tempffn As String = CheckTempPath & "\" & Format(DateTime.Now, "yyyyMMddHHmmss") & "_temp.zip"
                    If System.IO.File.Exists(tempffn) = True Then
                        System.IO.File.Delete(tempffn)
                    End If
                    '文件存在
                    Dim folderobj As New MyDll.FolderOPR
                    folderobj.FolderDel(System.IO.Path.GetDirectoryName(tffn))
                    folderobj.Dispose()
                    'MsgBox("删除了")
                    '文件拷贝
                    'MsgBox(ffn)
                    '检查路径是否存在
                    If System.IO.Directory.Exists(CheckTempPath) = False Then
                        '路径不存在
                        System.IO.Directory.CreateDirectory(CheckTempPath) '创建路径
                    End If
                    System.IO.File.Copy(ffn, tempffn) '另存文件
                    'MsgBox(tempffn)
                    If System.IO.File.Exists(tempffn) = True Then
                        '文件存在
                        Dim zipobj As New MyDll.ZipOPR
                        zipobj.ZipDeCompress(tempffn, System.IO.Path.GetDirectoryName(tffn))
                        zipobj.Dispose()
                        System.IO.File.Delete(tempffn)
                        RaiseEvent InPutSuccessEvent()
                        Exit Sub
                    End If
                End If
            End If
            RaiseEvent InPutFailEvent()
        End If
        ofd.Dispose()
    End Sub

    ''' <summary>
    ''' 导出工具
    ''' </summary>
    ''' <param name="tffn">工具全文件名</param>
    ''' <remarks></remarks>
    Public Sub OutPutTool(ByVal tffn As String)
        Dim sfd As New System.Windows.Forms.SaveFileDialog
        sfd.Title = "请输入导出名..."
        sfd.Filter = "UpdateFile|*" & ToolBackExtenName
        sfd.AddExtension = True
        sfd.FileName = ""
        If sfd.ShowDialog = Windows.Forms.DialogResult.OK Then
            '点击确认
            Dim ffn As String = sfd.FileName
            If StrComp(LCase(System.IO.Path.GetExtension(ffn)), ToolBackExtenName, CompareMethod.Text) = 0 Then
                '扩展名合法
                Dim tempffn As String = CheckTempPath & "\" & Format(DateTime.Now, "yyyyMMddHHmmss") & "_temp.zip"
                If System.IO.File.Exists(tempffn) = True Then
                    System.IO.File.Delete(tempffn)
                End If

                '判断目录是否存在
                '检查路径是否存在
                If System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(tempffn)) = False Then
                    '路径不存在
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(tempffn)) '创建路径
                End If

                Dim zipobj As New MyDll.ZipOPR
                zipobj.ZipCompressFolder(System.IO.Path.GetDirectoryName(tffn), tempffn)
                zipobj.Dispose()

                If System.IO.File.Exists(tempffn) = True Then
                    '生成
                    System.IO.File.Copy(tempffn, ffn) '另存文件
                    System.IO.File.Delete(tempffn) '删除临时文件
                    If System.IO.File.Exists(ffn) = True Then
                        RaiseEvent OutPutSuccessEvent()
                        Exit Sub
                    End If
                End If

            End If
            RaiseEvent OutPutFailEvent()
        End If
        sfd.Dispose()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------

    Private Sub SelfReset()
        'ToolOprCnf = Nothing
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
