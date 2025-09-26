Public Class ZipOPR
    Implements IDisposable

    '需加引用Ionic.Zip.dll文件


    '类的构造函数
    Sub New()

    End Sub


    ''' <summary>
    ''' 压缩文件
    ''' </summary>
    ''' <param name="SourceFileFFN">待压缩全文件名</param>
    ''' <param name="NewZipFFN">压缩后的全文件名，以.zip 或 .rar为格式</param>
    ''' <returns>True表示压缩成功 False表示压缩失败</returns>
    ''' <remarks></remarks>
    Public Function ZipCompressFile(ByVal SourceFileFFN As String, ByVal NewZipFFN As String) As Boolean
        If System.IO.File.Exists(SourceFileFFN) = False Then
            '文件不存在
            ZipCompressFile = False
            Exit Function
        End If

        Dim exn As String = LCase(System.IO.Path.GetExtension(NewZipFFN))

        If StrComp(exn, ".zip", CompareMethod.Text) <> 0 And StrComp(exn, ".rar", CompareMethod.Text) <> 0 Then
            '不是.zip格式 且 .rar
            ZipCompressFile = False
            Exit Function
        End If

        Try
            Dim zipF As New Ionic.Zip.ZipFile(System.Text.Encoding.Default)
            zipF.AddFile(SourceFileFFN, "")
            zipF.Save(NewZipFFN)
        Catch ex As Exception
            ZipCompressFile = False
            Exit Function
        End Try
        ZipCompressFile = True
    End Function


    ''' <summary>
    ''' 压缩文件夹
    ''' </summary>
    ''' <param name="SourcePathName">待压缩目录</param>
    ''' <param name="NewZipFFN">压缩后的全文件名，以.zip 或 .rar为格式</param>
    ''' <returns>True表示压缩成功 False表示压缩失败</returns>
    ''' <remarks></remarks>
    Public Function ZipCompressFolder(ByVal SourcePathName As String, ByVal NewZipFFN As String) As Boolean
        If System.IO.Directory.Exists(SourcePathName) = False Then
            '目录不存在
            ZipCompressFolder = False
            Exit Function
        End If

        Dim exn As String = LCase(System.IO.Path.GetExtension(NewZipFFN))

        If StrComp(exn, ".zip", CompareMethod.Text) <> 0 And StrComp(exn, ".rar", CompareMethod.Text) <> 0 Then
            '不是.zip格式 且 .rar
            ZipCompressFolder = False
            Exit Function
        End If


        Try
            Dim zipF As New Ionic.Zip.ZipFile(System.Text.Encoding.Default)
            AddHandler zipF.SaveProgress, AddressOf MySaveProgress
            zipF.AddDirectory(SourcePathName)
            Threading.Thread.Sleep(0)
            zipF.Save(NewZipFFN)
        Catch ex As Exception
            ZipCompressFolder = False
            Exit Function
        End Try

        ZipCompressFolder = True
    End Function


    ''' <summary>
    ''' zip解压
    ''' </summary>
    ''' <param name="zipFFN">待解压.zip全文件名</param>
    ''' <param name="DeCompPathName">解压路径</param>
    ''' <returns>True表示解压成功 False表示解压失败</returns>
    ''' <remarks></remarks>
    Public Function ZipDeCompress(ByVal zipFFN As String, ByVal DeCompPathName As String) As Boolean
        If System.IO.File.Exists(zipFFN) = False Then
            '文件不存在
            ZipDeCompress = False
            Exit Function
        End If

        Dim exn As String = LCase(System.IO.Path.GetExtension(zipFFN))

        If StrComp(exn, ".zip", CompareMethod.Text) <> 0 Then
            '不是.zip格式 
            ZipDeCompress = False
            Exit Function
        End If


        Try
            Dim Roptions As Ionic.Zip.ReadOptions = New Ionic.Zip.ReadOptions()
            Roptions.Encoding = System.Text.Encoding.Default '解决zip解压中文名乱码问题
            Using zip As Ionic.Zip.ZipFile = Ionic.Zip.ZipFile.Read(zipFFN, Roptions)
                'zip.Password = "123456"
                For Each entry As Ionic.Zip.ZipEntry In zip
                    entry.Extract(DeCompPathName)
                Next
            End Using
        Catch ex As Exception
            ZipDeCompress = False
            Exit Function
        End Try
        

        ZipDeCompress = True
    End Function








    '----------------------------------------------内部函数------------------------------------------
    Private Sub MySaveProgress()
        'MsgBox("完成了~~~~~")
    End Sub

    '类释放 或 复位的函数
    Private Sub 自身复位()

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
