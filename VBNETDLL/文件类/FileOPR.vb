''' <summary>
''' 文件操作库
''' </summary>
''' <remarks></remarks>
Public Class FileOPR
    Implements IDisposable


    Private 获取_文件流 As System.IO.FileStream   '定义一个获取文件数据的文件流
    Private 获取_全文件名 As String = ""

    Private 保存_文件流 As System.IO.FileStream   '定义一个保存文件数据的文件流
    Private 保存_全文件名 As String = ""


    ''' <summary>
    ''' 获取指定绝对路径下的文件的数据
    ''' </summary>
    ''' <param name="FullFileName">全文件名---如(F:\abc\def.txt)</param>
    ''' <param name="FileDataSave">文件字节数据存放的首地址</param>
    ''' <param name="FileDataSaveLong">预读取字节数据的长度，单位:字节,取值范围:大等于0  为0时可以提前结束读取数据操作</param>
    ''' <returns>
    ''' 小于0:表示文件不存在或获取失败  
    ''' 大等于0:表示获取文件数据的字节数
    ''' </returns>
    ''' <remarks>
    ''' 如果首次获取文件数据，则会自动打开文件，如果非首次获取文件数据，则会紧接上次获取之后的位置获取新的文件数据，直至完成 
    ''' </remarks>
    Public Function GetFileData(ByVal FullFileName As String, ByRef FileDataSave() As Byte, ByVal FileDataSaveLong As Integer) As Integer
        Dim restart As Boolean = False
        Try
            If FileDataSaveLong < 0 Then
                GetFileData = -1
                Exit Function
            End If

            If FileDataSaveLong = 0 Then
                获取_文件流事件解绑()
                获取_全文件名 = ""
                GetFileData = 0
                Exit Function
            End If

            If 获取_文件流 Is Nothing Then
                restart = True
            ElseIf 获取_全文件名 <> Trim(FullFileName) Then
                restart = True
            End If

            If restart = True Then
                获取_文件流事件解绑()
                获取_全文件名 = Trim(FullFileName)
                If System.IO.File.Exists(获取_全文件名) = False Then
                    GetFileData = -1    '文件不存在
                    Exit Function
                End If
                获取_文件流 = New System.IO.FileStream(获取_全文件名, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.Read)   '以只读的形式开启，并支持其他线程以只读的方式开启
            End If

            GetFileData = 获取_文件流.Read(FileDataSave, 0, FileDataSaveLong)
            If GetFileData <= 0 Then
                '如果读取为0表示读取完成，如果读取为小于0表示读取错误
                获取_文件流事件解绑()
                获取_全文件名 = ""
            End If
        Catch ex As Exception
            获取_文件流事件解绑()
            获取_全文件名 = ""
            GetFileData = -1
        End Try
        
    End Function

    ''' <summary>
    ''' 获取从指定绝对路径下的文件的偏移地址起的数据
    ''' </summary>
    ''' <param name="FullFileName">全文件名---如(F:\abc\def.txt)</param>
    ''' <param name="Offset">偏移位置，从0开始算，单位字节</param>
    ''' <param name="FileDataSave">文件字节数据存放的首地址</param>
    ''' <param name="FileDataSaveLong">预读取字节数据的长度，单位:字节,取值范围:大等于0  为0时可以提前结束读取数据操作</param>
    ''' <returns>
    ''' 小于0:表示文件不存在或获取失败（-1:获取文件长度为负数  -2:文件不存在 -3:获取偏移位置越界 -4:获取失败）  
    ''' 大等于0:表示获取文件数据的字节数
    ''' </returns>
    ''' <remarks>
    ''' 如果首次获取文件数据，则会自动打开文件，如果非首次获取文件数据，则会从偏移位置起获取指定长度的文件数据
    ''' </remarks>
    Public Function GetFileData(ByVal FullFileName As String, ByVal Offset As ULong, ByRef FileDataSave() As Byte, ByVal FileDataSaveLong As Integer) As Integer
        Dim restart As Boolean = False
        Try
            If FileDataSaveLong < 0 Then
                GetFileData = -1
                Exit Function
            End If

            If FileDataSaveLong = 0 Then
                获取_文件流事件解绑()
                获取_全文件名 = ""
                GetFileData = 0
                Exit Function
            End If

            If 获取_文件流 Is Nothing Then
                restart = True
            ElseIf 获取_全文件名 <> Trim(FullFileName) Then
                restart = True
            End If

            If restart = True Then
                获取_文件流事件解绑()
                获取_全文件名 = Trim(FullFileName)
                If System.IO.File.Exists(获取_全文件名) = False Then
                    GetFileData = -2    '文件不存在
                    Exit Function
                End If
                获取_文件流 = New System.IO.FileStream(获取_全文件名, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.Read)   '以只读的形式开启，并支持其他线程以只读的方式开启
            End If

            If 获取_文件流.Length < Offset Then
                '越界
                获取_文件流事件解绑()
                获取_全文件名 = ""
                GetFileData = -3
                Exit Function
            End If

            获取_文件流.Position = Offset

            GetFileData = 获取_文件流.Read(FileDataSave, 0, FileDataSaveLong)
            If GetFileData <= 0 Then
                '如果读取为0表示读取完成，如果读取为小于0表示读取错误
                获取_文件流事件解绑()
                获取_全文件名 = ""
            End If
        Catch ex As Exception
            获取_文件流事件解绑()
            获取_全文件名 = ""
            GetFileData = -4
        End Try

    End Function


    ''' <summary>
    ''' 将数据写到指定绝对路径的文件中
    ''' </summary>
    ''' <param name="FullFileName">预写入的文件所在的全文件名</param>
    ''' <param name="FileDataSave">预写入字节数据的首地址</param>
    ''' <param name="FileDataSaveLong">写入的长度，单位:字节 取值范围>=0  为0时，可以结束本文件的写入</param>
    ''' <param name="OverWrite">True:表示覆盖写入  False:表示添加写入</param>
    ''' <returns>
    ''' 小于0:表示写入失败
    ''' 大等于0:表示实际写入的字节数
    ''' </returns>
    ''' <remarks>
    ''' 首次写入如果文件不存在，则会自动创建文件，并将数据写入
    ''' 非首次写入，则自动将数据紧接着上次写完的位置上写入
    ''' </remarks>
    Public Function DataSaveFile(ByVal FullFileName As String, ByVal FileDataSave() As Byte, ByVal FileDataSaveLong As Integer, ByVal OverWrite As Boolean) As Integer
        Dim restart As Boolean = False
        Try
            If FileDataSaveLong < 0 Then
                DataSaveFile = -2
                Exit Function
            End If

            If FileDataSaveLong = 0 Then
                保存_文件流事件解绑()
                保存_全文件名 = ""
                DataSaveFile = 0
                Exit Function
            End If

            If 保存_文件流 Is Nothing Then
                '如果文件流不存在
                restart = True
            ElseIf 保存_全文件名 <> Trim(FullFileName) Then
                restart = True
            End If

            If restart = True Then
                保存_文件流事件解绑()
                保存_全文件名 = Trim(FullFileName)

                '判断路径是否存在
                Dim lj As String = System.IO.Path.GetDirectoryName(保存_全文件名)
                If System.IO.Directory.Exists(lj) = False Then
                    '如果路径不存在---新建路径
                    Try
                        System.IO.Directory.CreateDirectory(lj)
                    Catch ex As Exception
                        '创建路径失败
                        DataSaveFile = -3
                        Exit Function
                    End Try
                End If

                '判断文件是否存在
                If (System.IO.File.Exists(保存_全文件名) = True) And (OverWrite = True) Then
                    '覆盖文件数据
                    System.IO.File.Delete(保存_全文件名) '删除指定文件
                    If System.IO.File.Exists(保存_全文件名) = True Then
                        '如果删除失败
                        DataSaveFile = -4
                        Exit Function
                    End If
                End If
                保存_文件流 = New System.IO.FileStream(保存_全文件名, IO.FileMode.OpenOrCreate, IO.FileAccess.Write, IO.FileShare.None)    '以写读占打开文件
                保存_文件流.Position = 保存_文件流.Length '指向最后一个字节
            End If
            '使用Write方法写入数据
            保存_文件流.Write(FileDataSave, 0, FileDataSaveLong)
            保存_文件流.Flush() '使用Flush方法将数据刷新到磁盘
            DataSaveFile = FileDataSaveLong
        Catch ex As Exception
            MsgBox(ex.Message)
            保存_文件流事件解绑()
            保存_全文件名 = ""
            DataSaveFile = -99
        End Try

    End Function


    Public Sub FileCopy(ByVal srcffn As String, ByVal desffn As String)
        If System.IO.File.Exists(desffn) = True Then
            '目标文件存在
            If MsgBox("目标文件【" & desffn & "】已存在，是否覆盖？", vbYesNo, "请选择...") = vbNo Then
                '不覆盖，退出
                Exit Sub
            End If
        End If

        '源文件不存在
        If System.IO.File.Exists(srcffn) = False Then
            Exit Sub
        End If

        '
        System.IO.File.Copy(srcffn, desffn, True) '覆盖同名
    End Sub

    Public Sub FileOverCopy(ByVal srcffn As String, ByVal desffn As String)
        '源文件不存在
        If System.IO.File.Exists(srcffn) = False Then
            Exit Sub
        End If
        System.IO.File.Copy(srcffn, desffn, True) '覆盖同名
    End Sub

    ''' <summary>
    ''' 从源文件选择一段数据覆盖拷贝到目标文件
    ''' </summary>
    ''' <param name="srcffn">源文件全文件名</param>
    ''' <param name="startoffset">源文件起始拷贝偏移量，单位字节</param>
    ''' <param name="copybytenum">拷贝字节数</param>
    ''' <param name="desffn">目标文件全文件名</param>
    ''' <returns>小于0:拷贝失败 其他值:实际拷贝的字节数</returns>
    ''' <remarks></remarks>
    Public Function FileOverCopy(ByVal srcffn As String, ByVal startoffset As ULong, ByVal copybytenum As ULong, ByVal desffn As String) As Long

        '判断源文件不存在
        FileOverCopy = 0
        If System.IO.File.Exists(srcffn) = False Then
            FileOverCopy = -1
            Exit Function
        End If


        '判断参数合法性
        Dim fileinf As New System.IO.FileInfo(srcffn)
        Dim srcfilesize As ULong = fileinf.Length
        fileinf = Nothing
        If startoffset + copybytenum > srcfilesize Then
            '参数异常
            FileOverCopy = -2
            Exit Function
        End If
        If copybytenum <= 0 Then
            '参数异常
            FileOverCopy = -3
            Exit Function
        End If


        '判断目标路径是否存在
        Dim despath As String = System.IO.Path.GetDirectoryName(desffn)
        If System.IO.Directory.Exists(despath) = False Then
            '目标路径不存在
            System.IO.Directory.CreateDirectory(despath) '创建目标路径
            If System.IO.Directory.Exists(despath) = False Then
                FileOverCopy = -4
                Exit Function
            End If
        End If


        '开始拷贝
        Dim rdata(10240) As Byte
        Dim rwnum As Long
        Dim writeflag As Boolean = True
        Dim csize As Long = 0
        Dim defaultcount As Integer = 0 '操作异常计数

        GetFileData(srcffn, rdata, 0) '
        DataSaveFile(desffn, rdata, 0, False)

        While csize < copybytenum
            Threading.Thread.Sleep(1)

            '
            rwnum = copybytenum - csize '剩余待拷贝字节数
            If rwnum > rdata.Length Then
                rwnum = rdata.Length - 1
            End If

            '
            rwnum = GetFileData(srcffn, startoffset + csize, rdata, rwnum)
            If rwnum > 0 Then
                '有读到
                defaultcount = 0
                rwnum = DataSaveFile(desffn, rdata, rwnum, writeflag)
                If rwnum > 0 Then
                    '写入正常
                    defaultcount = 0
                    If writeflag = True Then
                        writeflag = False
                    End If
                    csize += rwnum
                Else
                    '写入异常
                    defaultcount += 1
                End If
            Else
                '未读到数据
                defaultcount += 1
            End If

            '
            If defaultcount > 100 Then
                '异常操作次数过多
                FileOverCopy = -5
                Exit Function
            End If
        End While

        GetFileData(srcffn, rdata, 0) '
        DataSaveFile(desffn, rdata, 0, False)

        FileOverCopy = csize
    End Function




    ''' <summary>
    ''' 检查文件是否存在
    ''' </summary>
    ''' <param name="FullFileName">待检查文件的全文件名(路径+文件名+扩展名)</param>
    ''' <returns>
    ''' True:表示文件存在
    ''' False:表示文件不存在
    ''' </returns>
    ''' <remarks></remarks>
    Public Function CheckFileExist(ByVal FullFileName As String) As Boolean
        CheckFileExist = System.IO.File.Exists(FullFileName)
    End Function

    ''' <summary>
    ''' 获取文件的大小，单位：字节
    ''' </summary>
    ''' <param name="FullFileName">待获取文件大小的全文件名(路径+文件名+扩展名)</param>
    ''' <returns>
    ''' 小于0表示文件不存在 或 获取失败
    ''' 大等于0表示文件的字节数
    ''' </returns>
    ''' <remarks></remarks>
    Public Function GetFileSize(ByVal FullFileName As String) As Long
        If System.IO.File.Exists(FullFileName) = False Then
            GetFileSize = -1
            Exit Function
        End If
        Dim fileinf As New System.IO.FileInfo(FullFileName)
        GetFileSize = fileinf.Length
        fileinf = Nothing
    End Function

    








    Private Sub 获取_文件流事件解绑()
        If 获取_文件流 IsNot Nothing Then
            Try
                获取_文件流.Close()
                获取_文件流.Dispose()
            Catch ex As Exception
            End Try
            获取_文件流 = Nothing
        End If
    End Sub

    Private Sub 保存_文件流事件解绑()
        If 保存_文件流 IsNot Nothing Then
            Try
                保存_文件流.Flush()
                保存_文件流.Close()
                保存_文件流.Dispose()
            Catch ex As Exception
            End Try
            保存_文件流 = Nothing
        End If
    End Sub

    Private Sub 自身复位()
        获取_文件流事件解绑()
        获取_全文件名 = ""
        保存_文件流事件解绑()
        保存_全文件名 = ""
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
