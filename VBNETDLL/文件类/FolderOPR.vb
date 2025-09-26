Public Class FolderOPR
    Implements IDisposable

    Private FolderAllFileNums As UInteger = 0
    Private CopyFileNums As UInteger = 0



    ''' <summary>
    ''' 拷贝文件速度事件
    ''' </summary>
    ''' <param name="copyedfilenum">已拷贝文件数</param>
    ''' <param name="allfilenum">总文件数</param>
    ''' <remarks></remarks>
    Public Event FolderCopySpeedEvent(ByVal copyedfilenum As UInteger, ByVal allfilenum As UInteger)


    ''' <summary>
    ''' 文件夹覆盖复制
    ''' </summary>
    ''' <param name="sourceDirectory">源目录</param>
    ''' <param name="destinationDirectory">目标目录</param>
    ''' <returns>True:复制成功 False:复制失败(源文件夹不存在 或 某个文件复制失败)</returns>
    ''' <remarks></remarks>
    Public Function FolderCopy(ByVal sourceDirectory As String, ByVal destinationDirectory As String) As Boolean
        '判断路径结束是否带\，如果带，则删除
        sourceDirectory = DelPathEndXieGan(sourceDirectory)
        destinationDirectory = DelPathEndXieGan(destinationDirectory)

        FolderAllFileNums = GetFileNumber(sourceDirectory, True) '获取文件总数
        CopyFileNums = 0
        FolderCopy = FolderCopy_(sourceDirectory, destinationDirectory, Nothing, Nothing)
        FolderAllFileNums = 0
        CopyFileNums = 0
    End Function

    'Public Function FolderCopy(ByVal sourceDirectory As String, ByVal destinationDirectory As String) As Boolean
    '    FolderCopy = False
    '    ' 确保源文件夹存在
    '    If Not System.IO.Directory.Exists(sourceDirectory) Then
    '        '源文件夹不存在
    '        Exit Function
    '    End If

    '    'MsgBox("开始复制【" & sourceDirectory & "】")

    '    FolderCopy = True
    '    ' 确保目标文件夹存在
    '    If Not System.IO.Directory.Exists(destinationDirectory) Then
    '        System.IO.Directory.CreateDirectory(destinationDirectory)
    '    End If

    '    ' 获取源文件夹中的所有文件和子文件夹
    '    Dim files As String() = System.IO.Directory.GetFiles(sourceDirectory)
    '    Dim directories As String() = System.IO.Directory.GetDirectories(sourceDirectory)

    '    ' 复制文件
    '    For Each file In files
    '        Try
    '            Dim destFile As String = System.IO.Path.Combine(destinationDirectory, System.IO.Path.GetFileName(file))
    '            System.IO.File.Copy(file, destFile, True) '允许覆盖同名文件

    '            RaiseEvent FolderCopySpeedEvent(10, 100) '待实现
    '        Catch ex As Exception
    '            'Console.WriteLine($"Error copying file: {ex.Message}")
    '            FolderCopy = False
    '        End Try
    '    Next

    '    ' 复制子文件夹
    '    For Each directory In directories
    '        Try
    '            Dim destDir As String = System.IO.Path.Combine(destinationDirectory, System.IO.Path.GetFileName(directory))
    '            FolderCopy(directory, destDir)
    '        Catch ex As Exception
    '            'Console.WriteLine($"Error copying directory: {ex.Message}")
    '            FolderCopy = False
    '        End Try
    '    Next
    '    FolderCopy = True
    '    'MsgBox("完成")
    'End Function

    ''' <summary>
    ''' 文件夹覆盖复制
    ''' </summary>
    ''' <param name="sourceDirectory">源目录</param>
    ''' <param name="destinationDirectory">目标目录</param>
    ''' <param name="nocopypath">不复制的目标路径</param>
    ''' <param name="nocopyfile">不复制的目标文件</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function FolderCopy(ByVal sourceDirectory As String, ByVal destinationDirectory As String, ByVal nocopypath() As String, ByVal nocopyfile() As String) As Boolean
        '判断路径结束是否带\，如果带，则删除
        sourceDirectory = DelPathEndXieGan(sourceDirectory)
        destinationDirectory = DelPathEndXieGan(destinationDirectory)

        If nocopypath IsNot Nothing Then
            For n As Integer = 0 To nocopypath.Length - 1 Step 1
                nocopypath(n) = DelPathEndXieGan(nocopypath(n))
            Next
        End If

        FolderAllFileNums = GetFileNumber(sourceDirectory, True) '获取文件总数
        CopyFileNums = 0
        FolderCopy = FolderCopy_(sourceDirectory, destinationDirectory, nocopypath, nocopyfile)
        FolderAllFileNums = 0
        CopyFileNums = 0
    End Function

    'Public Function FolderCopy(ByVal sourceDirectory As String, ByVal destinationDirectory As String, ByVal nocopypath() As String, ByVal nocopyfile() As String) As Boolean
    '    FolderCopy = False
    '    ' 确保源文件夹存在
    '    If Not System.IO.Directory.Exists(sourceDirectory) Then
    '        '源文件夹不存在
    '        Exit Function
    '    End If

    '    'MsgBox("开始复制【" & sourceDirectory & "】")

    '    FolderCopy = True
    '    ' 确保目标文件夹存在
    '    If Not System.IO.Directory.Exists(destinationDirectory) Then
    '        System.IO.Directory.CreateDirectory(destinationDirectory)
    '    End If

    '    ' 获取源文件夹中的所有文件和子文件夹
    '    Dim files As String() = System.IO.Directory.GetFiles(sourceDirectory)
    '    Dim directories As String() = System.IO.Directory.GetDirectories(sourceDirectory)

    '    ' 复制文件
    '    For Each file In files
    '        Try
    '            '判断目标文件是否为不复制文件                
    '            Dim destFile As String = System.IO.Path.Combine(destinationDirectory, System.IO.Path.GetFileName(file))
    '            If StrContains(nocopyfile, destFile) = False Then
    '                '不包含
    '                System.IO.File.Copy(file, destFile, True) '允许覆盖同名文件
    '            End If

    '            'RaiseEvent FolderCopySpeedEvent(10, 100) '待实现
    '        Catch ex As Exception
    '            'Console.WriteLine($"Error copying file: {ex.Message}")
    '            FolderCopy = False
    '        End Try
    '    Next

    '    ' 复制子文件夹
    '    For Each directory In directories
    '        Try
    '            '判断目标路径文件夹是否为不复制路径
    '            Dim destDir As String = System.IO.Path.Combine(destinationDirectory, System.IO.Path.GetFileName(directory))
    '            If StrContains(nocopypath, destDir) = False Then
    '                '不包含---需要复制
    '                FolderCopy_(directory, destDir)
    '            Else
    '                '包含----无需复制

    '            End If
    '        Catch ex As Exception
    '            'Console.WriteLine($"Error copying directory: {ex.Message}")
    '            FolderCopy = False
    '        End Try
    '    Next
    '    FolderCopy = True
    '    'MsgBox("完成")
    'End Function


    ''' <summary>
    ''' 文件夹删除
    ''' </summary>
    ''' <param name="CurrPath">待删除文件夹目录</param>
    ''' <remarks></remarks>
    Public Sub FolderDel(ByVal CurrPath As String)

        Dim sFileName As String

        Dim newPath As String

        Dim sPath As String

        'Static oldPath As String

        Microsoft.VisualBasic.FileSystem.SetAttr(CurrPath, vbNormal) '此行主要是为了检查文件夹名称的有效性  


        sPath = CurrPath & "\"

        sFileName = Microsoft.VisualBasic.FileSystem.Dir(sPath, 31) '31的含义∶31=vbNormal+vbReadOnly+vbHidden+vbSystem + vbVolume + vbDirectory  

        Do While sFileName <> ""

            If sFileName <> "." And sFileName <> ".." Then

                If Microsoft.VisualBasic.FileSystem.GetAttr(sPath & sFileName) And vbDirectory Then '如果是目录和文件夹  

                    newPath = sPath & sFileName

                    FolderDel(newPath)

                    sFileName = Microsoft.VisualBasic.FileSystem.Dir(sPath, 31)

                Else

                    Microsoft.VisualBasic.FileSystem.SetAttr(sPath & sFileName, vbNormal)

                    Microsoft.VisualBasic.FileSystem.Kill(sPath & sFileName)

                    'Label1.Caption = sPath & sFileName '显示删除过程  

                    sFileName = Microsoft.VisualBasic.FileSystem.Dir()

                End If

            Else

                sFileName = Microsoft.VisualBasic.FileSystem.Dir()

            End If

            'My.Application.DoEvents() '释放系统控制权
            Threading.Thread.Sleep(1)

        Loop

        Microsoft.VisualBasic.FileSystem.SetAttr(CurrPath, vbNormal)

        Microsoft.VisualBasic.FileSystem.RmDir(CurrPath)

    End Sub


    ''' <summary>
    ''' 获取指定目录(子目录)的文件个数
    ''' </summary>
    ''' <param name="path">指定目录</param>
    ''' <param name="submode">True:含子目录 False:不含子目录</param>
    ''' <returns>
    ''' 返回值:文件数
    ''' </returns>
    ''' <remarks></remarks>
    Public Function GetFileNumber(ByVal path As String, ByVal submode As Boolean) As Integer
        Try
            If System.IO.Directory.Exists(path) = False Then
                GetFileNumber = 0
                Exit Function
            End If
        Catch ex As Exception
            GetFileNumber = 0
            Exit Function
        End Try

        If submode = True Then
            GetFileNumber = System.IO.Directory.GetFiles(path, "*.*", System.IO.SearchOption.AllDirectories).Length
        Else
            GetFileNumber = System.IO.Directory.GetFiles(path, "*.*", System.IO.SearchOption.TopDirectoryOnly).Length
        End If
    End Function


    ''' <summary>
    ''' 遍历指定文件夹并返回全文件名
    ''' </summary>
    ''' <param name="vbFilePath">遍历目录遍历目录，如E:\12\34</param>
    ''' <param name="submode">True:遍历子目录  False:不遍历子目录</param>
    ''' <returns>返回遍历到的全文件名</returns>
    ''' <remarks></remarks>
    Public Function GetAllFullFileName(ByVal vbFilePath As String, ByVal submode As Boolean) As String()
        Dim result() As String = Nothing
        If System.IO.Directory.Exists(vbFilePath) = True Then
            '目录存在

            If submode = True Then
                '子文件夹有效
                Dim dir As New System.IO.DirectoryInfo(vbFilePath)
                Dim finfo() As System.IO.FileInfo = dir.GetFiles("*", IO.SearchOption.AllDirectories)
                'Dim finfo() As System.IO.FileInfo = dir.GetFiles("*.txt", IO.SearchOption.AllDirectories) '遍历扩展名为txt的
                If finfo.Length > 0 Then
                    '有文件
                    ReDim result(finfo.Length - 1)
                    Dim posi As Integer = 0
                    For Each fChild As System.IO.FileInfo In finfo
                        result(posi) = fChild.FullName.ToString() '获取指定目录下及子目录下的所有全文件名
                        'result(posi) = fChild.Name.ToString()'这个是获取文件名和扩展名
                        posi = posi + 1
                    Next
                End If

            Else
                '子文件夹无效
                Dim arr As New ArrayList
                arr.Clear()
                For Each foundFile As String In My.Computer.FileSystem.GetFiles(vbFilePath)
                    arr.Add(foundFile)
                Next

                If arr.Count > 0 Then
                    ReDim result(arr.Count - 1)
                    For fn As Integer = 0 To result.Length - 1 Step 1
                        result(fn) = arr(fn)
                    Next
                End If

            End If

        End If
        GetAllFullFileName = result
    End Function

    ''' <summary>
    ''' 遍历指定路径下，指定扩展名的全文件名
    ''' </summary>
    ''' <param name="vbFilePath">遍历目录，如E:\12\34</param>
    ''' <param name="exname">扩展名，如.ext</param>
    ''' <param name="submode">True:遍历子目录  False:不遍历子目录</param>
    ''' <returns>返回遍历到的全文件名</returns>
    ''' <remarks></remarks>
    Public Function GetAllFullFileName(ByVal vbFilePath As String, ByVal exname As String, ByVal submode As Boolean) As String()
        Dim result() As String = Nothing

        If System.IO.Directory.Exists(vbFilePath) = True Then
            '目录存在

            If submode = True Then
                '子文件夹有效
                Dim dir As New System.IO.DirectoryInfo(vbFilePath)
                Dim finfo() As System.IO.FileInfo = dir.GetFiles("*" & exname, IO.SearchOption.AllDirectories)
                'Dim finfo() As System.IO.FileInfo = dir.GetFiles("*.txt", IO.SearchOption.AllDirectories) '遍历扩展名为txt的
                If finfo.Length > 0 Then
                    '有文件
                    ReDim result(finfo.Length - 1)
                    Dim posi As Integer = 0
                    For Each fChild As System.IO.FileInfo In finfo
                        result(posi) = fChild.FullName.ToString() '获取指定目录下及子目录下的所有全文件名
                        'result(posi) = fChild.Name.ToString()'这个是获取文件名和扩展名
                        posi = posi + 1
                    Next
                End If

            Else
                '子文件夹无效
                Dim arr As New ArrayList
                arr.Clear()
                For Each foundFile As String In My.Computer.FileSystem.GetFiles(vbFilePath)
                    If StrComp(LCase(System.IO.Path.GetExtension(foundFile)), LCase(exname), CompareMethod.Text) = 0 Then
                        '判断扩展名
                        arr.Add(foundFile)
                    End If
                Next

                If arr.Count > 0 Then
                    ReDim result(arr.Count - 1)
                    For fn As Integer = 0 To result.Length - 1 Step 1
                        result(fn) = arr(fn)
                    Next
                End If

            End If

        End If
        GetAllFullFileName = result
    End Function

    ''' <summary>
    ''' 遍历指定文件夹并返回文件名和扩展名
    ''' </summary>
    ''' <param name="vbFilePath">指定遍历的目录</param>
    ''' <param name="submode">True:遍历子目录  False:不遍历子目录</param>
    ''' <returns>返回遍历到的文件名和扩展名</returns>
    ''' <remarks></remarks>
    Public Function GetAllFileName(ByVal vbFilePath As String, ByVal submode As Boolean) As String()
        Dim result() As String = Nothing
        If System.IO.Directory.Exists(vbFilePath) = True Then
            '目录存在

            If submode = True Then
                '子文件夹有效
                Dim dir As New System.IO.DirectoryInfo(vbFilePath)
                Dim finfo() As System.IO.FileInfo = dir.GetFiles("*", IO.SearchOption.AllDirectories)
                'Dim finfo() As System.IO.FileInfo = dir.GetFiles("*.txt", IO.SearchOption.AllDirectories) '遍历扩展名为txt的
                If finfo.Length > 0 Then
                    '有文件
                    ReDim result(finfo.Length - 1)
                    Dim posi As Integer = 0
                    For Each fChild As System.IO.FileInfo In finfo
                        'result(posi) = fChild.FullName.ToString() '获取指定目录下及子目录下的所有全文件名
                        result(posi) = fChild.Name.ToString() '这个是获取文件名和扩展名
                        posi = posi + 1
                    Next
                End If

            Else
                '子文件夹无效
                Dim arr As New ArrayList
                arr.Clear()
                For Each foundFile As String In My.Computer.FileSystem.GetFiles(vbFilePath)
                    arr.Add(System.IO.Path.GetFileName(foundFile))
                Next

                If arr.Count > 0 Then
                    ReDim result(arr.Count - 1)
                    For fn As Integer = 0 To result.Length - 1 Step 1
                        result(fn) = arr(fn)
                    Next
                End If

            End If

        End If
        GetAllFileName = result
    End Function

    ''' <summary>
    ''' 遍历指定文件夹下的所有的文件夹名
    ''' </summary>
    ''' <param name="vbFilePath">指定遍历的目录</param>
    ''' <returns>返回遍历到的文件夹名</returns>
    ''' <remarks></remarks>
    Public Function GetAllFolderName(ByVal vbFilePath As String) As String()
        Dim result() As String = Nothing
        Dim directory As New System.IO.DirectoryInfo(vbFilePath)
        Dim allFolder() As System.IO.DirectoryInfo = directory.GetDirectories() '返回当前目录的子目录
        If allFolder IsNot Nothing Then
            ReDim result(allFolder.Length - 1)
            Dim posi As Integer = 0
            For Each folder In allFolder
                'result(posi) = folder.FullName '全文件夹名
                result(posi) = folder.Name '文件夹名
                posi += 1
            Next
        End If
        GetAllFolderName = result
    End Function

    ''' <summary>
    ''' 修改指定目录及其子目录中的所有文件的只读属性 
    ''' </summary>
    ''' <param name="directoryPath">指定目录，不带\</param>
    ''' <param name="isReadOnly">True:改为只读 False:改为非只读</param>
    ''' <remarks></remarks>
    Public Sub ModifyReadOnlyAttributes(ByVal directoryPath As String, ByVal isReadOnly As Boolean)
        ' 验证目录是否存在  
        If System.IO.Directory.Exists(directoryPath) Then
            ' 遍历目录中的文件  
            For Each filePath As String In System.IO.Directory.GetFiles(directoryPath)
                ' 清除文件的只读属性  
                System.IO.File.SetAttributes(filePath, System.IO.File.GetAttributes(filePath) And Not System.IO.FileAttributes.ReadOnly)
            Next

            ' 遍历子目录  
            For Each subDir As String In System.IO.Directory.GetDirectories(directoryPath)
                ' 递归调用以处理子目录  
                ModifyReadOnlyAttributes(subDir, isReadOnly)
            Next
        Else
            'MsgBox("目录不存在: " & directoryPath)
        End If
    End Sub


    '-------------------------------------------------- 内部函数 -----------------------------------------------------------
    Private Function FolderCopy_(ByVal sourceDirectory As String, ByVal destinationDirectory As String, ByVal nocopypath() As String, ByVal nocopyfile() As String) As Boolean
        FolderCopy_ = False
        ' 确保源文件夹存在
        If Not System.IO.Directory.Exists(sourceDirectory) Then
            '源文件夹不存在
            Exit Function
        End If

        'MsgBox("开始复制【" & sourceDirectory & "】")

        FolderCopy_ = True
        ' 确保目标文件夹存在
        If Not System.IO.Directory.Exists(destinationDirectory) Then
            System.IO.Directory.CreateDirectory(destinationDirectory)
        End If

        ' 获取源文件夹中的所有文件和子文件夹
        Dim files As String() = System.IO.Directory.GetFiles(sourceDirectory)
        Dim directories As String() = System.IO.Directory.GetDirectories(sourceDirectory)

        ' 复制文件
        For Each file In files
            Try
                '判断目标文件是否为不复制文件                
                Dim destFile As String = System.IO.Path.Combine(destinationDirectory, System.IO.Path.GetFileName(file))
                If StrContains(nocopyfile, destFile) = False Then
                    '不包含
                    System.IO.File.Copy(file, destFile, True) '允许覆盖同名文件
                End If
                CopyFileNums += 1
                RaiseEvent FolderCopySpeedEvent(CopyFileNums, FolderAllFileNums) '
            Catch ex As Exception
                'Console.WriteLine($"Error copying file: {ex.Message}")
                FolderCopy_ = False
            End Try
        Next

        ' 复制子文件夹
        For Each directory In directories
            Try
                '判断目标路径文件夹是否为不复制路径
                Dim destDir As String = System.IO.Path.Combine(destinationDirectory, System.IO.Path.GetFileName(directory))

                If StrContains(nocopypath, destDir) = False Then
                    '不包含---需要复制
                    FolderCopy_(directory, destDir, nocopypath, nocopyfile)
                Else
                    '包含-----不要复制
                    CopyFileNums += GetFileNumber(directory, False)
                    RaiseEvent FolderCopySpeedEvent(CopyFileNums, FolderAllFileNums) '
                End If

            Catch ex As Exception
                'Console.WriteLine($"Error copying directory: {ex.Message}")
                FolderCopy_ = False
            End Try
        Next
        FolderCopy_ = True
        'MsgBox("完成")
    End Function

    '判断字符串是否在字符串阵列中
    '返回True表示在 False表示不在
    Private Function StrContains(ByVal arr() As String, ByVal str As String) As Boolean
        StrContains = False
        If arr IsNot Nothing Then
            If arr.Length > 0 Then
                For n As Integer = 0 To arr.Length - 1 Step 1
                    If StrComp(arr(n), str, CompareMethod.Text) = 0 Then
                        StrContains = True
                        Exit Function
                    End If
                Next
            End If
        End If
    End Function

    '判断并删除字符串末尾的\
    Private Function DelPathEndXieGan(ByVal pathstr As String) As String
        Dim strtemp As String = pathstr
        If StrComp("\", strtemp.Substring(strtemp.Length - 1, 1), CompareMethod.Text) = 0 Then
            '最后带有\，则去除
            pathstr = strtemp.Substring(0, strtemp.Length - 1)
        End If
        DelPathEndXieGan = pathstr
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
