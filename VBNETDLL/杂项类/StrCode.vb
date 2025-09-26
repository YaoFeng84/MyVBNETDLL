Public Class StrCode
    Implements IDisposable


    Private ZYSTR() As String = {"a", "b", "f", "n", "r", "t", "v", "\", "'", """", "?", "0"}
    Private ZYSTR_N() As Byte = {7, 8, 12, 10, 13, 9, 11, 92, 39, 34, 63, 0}
    Private ZYF As String = "\"

    '字符编解码类

    ''' <summary>
    ''' 从含有十六进制的字符串中，将所有十六进制取出
    ''' </summary>
    ''' <param name="textstr">含有十六进制的字符串</param>
    ''' <returns>取到的字节数组</returns>
    ''' <remarks></remarks>
    Public Function GetByteArrayFromHexString(ByVal textstr As String) As Byte()
        Dim deln As Integer
        Dim intValue As Integer
        Dim byteValue As Byte
        Dim ByteQueue As New Queue(Of Byte)()
        ByteQueue.Clear()
        '循环处理
        While StrComp(textstr, "", CompareMethod.Text) <> 0
            deln = 1
            If textstr.Length >= 2 Then
                Try
                    intValue = Convert.ToInt32(textstr.Substring(0, 2), 16)
                    byteValue = Convert.ToByte(intValue)
                    ByteQueue.Enqueue(byteValue)
                    deln = 2
                Catch ex As Exception
                End Try
            End If
            textstr = textstr.Substring(deln, textstr.Length - deln)
        End While
        '
        If ByteQueue.Count > 0 Then
            Dim sd(ByteQueue.Count - 1) As Byte
            For wn As Integer = 0 To ByteQueue.Count - 1 Step 1
                sd(wn) = ByteQueue.Dequeue()
            Next
            ByteQueue = Nothing
            Return sd
        End If
        ByteQueue = Nothing
        Return Nothing
    End Function


    ''' <summary>
    ''' 判断是否为Ascii串（33~126）
    ''' </summary>
    ''' <param name="str"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IsASCII(ByVal str As String) As Boolean
        Dim result As Boolean = False
        Try
            Dim slen As Integer = Len(str)
            If slen > 0 Then
                Dim bytedata As Byte
                For intex As Integer = 1 To slen Step 1
                    bytedata = Asc(Mid(str, intex, 1))
                    If bytedata < 32 Or bytedata > 126 Then
                        IsASCII = result
                        Exit Function
                    End If
                Next
                result = True
            End If
        Catch ex As Exception
            IsASCII = result
            Exit Function
        End Try
        IsASCII = result
    End Function


    ''' <summary>
    ''' 字符串 转 ANSI的936编码(支持含有中文)
    ''' </summary>
    ''' <param name="str">待转字符串</param>
    ''' <returns>转换后的字节组</returns>
    ''' <remarks>不含\0 且 字符串不支持转义符</remarks>
    Public Function StringToByte_ANSI_936(ByVal str As String) As Byte()
        StringToByte_ANSI_936 = Nothing
        If StrComp(str, "", CompareMethod.Text) <> 0 Then
            StringToByte_ANSI_936 = System.Text.Encoding.GetEncoding(936).GetBytes(str)
        End If
    End Function

    

    ''' <summary>
    ''' 字节 按ANSI_936编码 转为字符串
    ''' </summary>
    ''' <param name="bdata">字节组</param>
    ''' <returns>转换后的字符串</returns>
    ''' <remarks></remarks>
    Public Function ByteToString_ANSI_936(ByVal bdata() As Byte) As String
        ByteToString_ANSI_936 = System.Text.Encoding.GetEncoding(936).GetString(bdata)
    End Function

    ''' <summary>
    ''' 字符串 转 Unicode编码
    ''' </summary>
    ''' <param name="str">待转字符串</param>
    ''' <returns>转换后的字节组</returns>
    ''' <remarks>不含\0</remarks>
    Public Function StringToByte_Unicode(ByVal str As String) As Byte()
        StringToByte_Unicode = Nothing
        If StrComp(str, "", CompareMethod.Text) <> 0 Then
            StringToByte_Unicode = System.Text.Encoding.Unicode.GetBytes(str)
        End If
    End Function

    ''' <summary>
    ''' 字节 按Unicode编码 转为字符串
    ''' </summary>
    ''' <param name="bdata">字节组</param>
    ''' <returns>转换后的字符串</returns>
    ''' <remarks></remarks>
    Public Function ByteToString_Unicode(ByVal bdata() As Byte) As String
        ByteToString_Unicode = System.Text.Encoding.Unicode.GetString(bdata)
    End Function

    ''' <summary>
    ''' 字符串 转 UTF8编码
    ''' </summary>
    ''' <param name="str">待转字符串</param>
    ''' <returns>转换后的字节组</returns>
    ''' <remarks>不含\0</remarks>
    Public Function StringToByte_UTF8(ByVal str As String) As Byte()
        StringToByte_UTF8 = Nothing
        If StrComp(str, "", CompareMethod.Text) <> 0 Then
            StringToByte_UTF8 = System.Text.Encoding.UTF8.GetBytes(str)
        End If
    End Function

    ''' <summary>
    ''' 字节 按UTF8编码 转为字符串
    ''' </summary>
    ''' <param name="bdata">字节组</param>
    ''' <returns>转换后的字符串</returns>
    ''' <remarks></remarks>
    Public Function ByteToString_UTF8(ByVal bdata() As Byte) As String
        ByteToString_UTF8 = System.Text.Encoding.UTF8.GetString(bdata)
    End Function

    ''' <summary>
    ''' 字符串 转 UTF32编码
    ''' </summary>
    ''' <param name="str">待转字符串</param>
    ''' <returns>转换后的字节组</returns>
    ''' <remarks>不含\0</remarks>
    Public Function StringToByte_UTF32(ByVal str As String) As Byte()
        StringToByte_UTF32 = Nothing
        If StrComp(str, "", CompareMethod.Text) <> 0 Then
            StringToByte_UTF32 = System.Text.Encoding.UTF32.GetBytes(str)
        End If
    End Function

    ''' <summary>
    '''  字节 按UTF32编码 转为字符串
    ''' </summary>
    ''' <param name="bdata">字节组</param>
    ''' <returns>转换后的字符串</returns>
    ''' <remarks></remarks>
    Public Function ByteToString_UTF32(ByVal bdata() As Byte) As String
        ByteToString_UTF32 = System.Text.Encoding.UTF32.GetString(bdata)
    End Function





    ''' <summary>
    ''' 将字符串中的首个字符进行处理，如果不是转义符，则直接按936编码转为数组
    ''' 如果是转义符，则按转义符的标准进行转义
    ''' </summary>
    ''' <param name="strt">输入:待处理字符串 输出:剩字未处理字符串</param>
    ''' <returns>字节数组(Nothing:表示处理失败 非Nothing:表示处理成功)</returns>
    ''' <remarks></remarks>
    Private Function FirstStrZhuanYi(ByRef strt As String) As Byte()
        FirstStrZhuanYi = Nothing

        If StrComp(strt, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        Dim fstr As String = Mid(strt, 1, 1)
        If StrComp(fstr, ZYF, CompareMethod.Text) <> 0 Then
            '不是转义符
            Dim rd() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(fstr)
            strt = Mid(strt, 2, strt.Length - 1)
            FirstStrZhuanYi = rd
            Exit Function
        Else
            '是转义符
            'MsgBox(strt)
            If strt.Length = 1 Then
                '只有一个转义符----非法
                Exit Function
            End If

            'MsgBox(strt)

            '获取待转义字符
            fstr = Mid(strt, 2, 1) '获取待转义字符

            '比对转义符
            For n As Integer = 0 To ZYSTR.Length - 1 Step 1
                '比对转义符
                If StrComp(fstr, ZYSTR(n), CompareMethod.Text) = 0 Then
                    '比对成功
                    Dim rd() As Byte = {ZYSTR_N(n)}
                    '剩下字符串
                    If strt.Length = 2 Then
                        '无剩下字符串
                        strt = ""
                    Else
                        '还有剩下字符串
                        strt = Mid(strt, 3, strt.Length - 2)
                    End If
                    FirstStrZhuanYi = rd
                    Exit Function
                End If
            Next


            '无比对上---判断是否为x开始的2位十六进制
            If StrComp(fstr, "x", CompareMethod.Text) = 0 Then
                '是十六进制的转义
                If strt.Length < 4 Then
                    '字符串个数不够--非法
                    Exit Function
                End If

                fstr = "&H" & Mid(strt, 3, 2)
                'MsgBox(fstr)
                Try
                    Dim rd() As Byte = {CByte(fstr)}
                    '剩下字符串
                    If strt.Length = 4 Then
                        '无剩下字符串
                        strt = ""
                    Else
                        '还有剩下字符串
                        strt = Mid(strt, 5, strt.Length - 4)
                    End If
                    FirstStrZhuanYi = rd

                Catch ex As Exception
                End Try
                Exit Function
            End If


        End If


    End Function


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
