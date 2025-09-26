Public Class IniOPR
    Implements IDisposable

    '关于编码的问题
    '函数名中的 "A" 后缀表示它使用的是 ANSI 字符集。在 Windows 平台上，ANSI 字符集的含义依赖于系统的区域设置（locale）。
    'ANSI编码在不同的国家和地区表示不同的编码，是由操作系统或更具体地说，是由操作系统的区域设置决定的。
    '在大多数情况下，ANSI 编码会根据系统的区域设置来决定是使用 UTF-8 还是其他编码（如 GB2312 在简体中文系统上是常见的）。在简体中文版的 Windows 上，ANSI 编码通常是 GBK 或 GB2312 的超集（实际使用中更可能是 GBK）。
    '在不同的国家和地区，ANSI编码有不同的实现，如简体中文Windows操作系统中，ANSI编码代表GBK编码；在英文Windows操作系统中，ANSI编码代表ASCII编码；在繁体中文Windows操作系统中，ANSI编码代表Big5；在日文Windows操作系统中，ANSI编码代表Shift_JIS编码。


    '声明从INI配置文件中获取类型为Int的配置项的值的系统函数
    Private Declare Function GetPrivateProfileInt Lib "kernel32" Alias "GetPrivateProfileIntA" (ByVal lpAppName As String, ByVal lpKeyName As String, ByVal nDefault As Integer, ByVal lpFileName As String) As Integer

    '声明从INI配置文件中获取类型为string的配置项的值的系统函数
    Private Declare Function GetPrivateProfileString Lib "kernel32" Alias "GetPrivateProfileStringA" (ByVal lpAppName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Integer, ByVal lpFileName As String) As Integer

    '声明向INI配置文件中写入类型为string的配置项的值的系统函数
    Private Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" (ByVal lpAppName As String, ByVal lpKeyName As String, ByVal lpString As String, ByVal lpFileName As String) As Integer


    'Private Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As Any, ByVal lpString As Any, ByVal lpFileName As String) As Long

    '返回一个字符串数组
    'Private Declare Function GetPrivateProfileSection Lib "kernel32" Alias "GetPrivateProfileSectionA" (ByVal lpAppName As String, ByVal lpReturnedString As String, ByVal nSize As Long, ByVal lpFileName As String) As Long
    'Private Declare Function WritePrivateProfileSection Lib "kernel32" Alias "WritePrivateProfileSectionA" (ByVal lpAppName As String, ByVal lpString As String, ByVal lpFileName As String) As Long
    'Private Declare Function GetPrivateProfileSectionNames Lib "kernel32" Alias "GetPrivateProfileSectionNamesA" (ByVal lpszReturnBuffer As String, ByVal nSize As Long, ByVal lpFileName As String) As Long


   


    Private Structure SectionType
        Dim SectionName As String  '有效段名
        Dim SectionIntex As UInteger  '有效段名所在索引号
    End Structure

    Private 段名信息列表 As New ArrayList


    



    ''' <summary>
    ''' 获取所有段名
    ''' </summary>
    ''' <param name="iniPath">ini文件全文件名</param>
    ''' <returns>段名字符串组</returns>
    ''' <remarks></remarks>
    Public Function GetSectionNamesFormINI(ByVal iniPath As String) As String()

        If System.IO.File.Exists(iniPath) = False Then
            '文件不存在
            GetSectionNamesFormINI = Nothing
            Exit Function
        End If

        Dim strtemp() As String = System.IO.File.ReadAllLines(iniPath, System.Text.Encoding.GetEncoding(936)) '使用936编码将文件按行读出

        GetProcessSec(strtemp)

        If 段名信息列表.Count <= 0 Then
            GetSectionNamesFormINI = Nothing
            Exit Function
        End If

        Dim strresult(段名信息列表.Count - 1) As String
        For nintex As Integer = 0 To 段名信息列表.Count - 1 Step 1
            Dim secinf As SectionType
            secinf = 段名信息列表.Item(nintex)
            strresult(nintex) = secinf.SectionName
        Next

        GetSectionNamesFormINI = strresult
    End Function

    ''' <summary>
    ''' 获取指定段名下的所有键名
    ''' </summary>
    ''' <param name="sectionName">指定段名</param>
    ''' <param name="iniPath">ini文件全文件名</param>
    ''' <returns>键名字符串组</returns>
    ''' <remarks></remarks>
    Public Function GetKeyNamesFormINI(ByVal sectionName As String, ByVal iniPath As String) As String()

        If System.IO.File.Exists(iniPath) = False Then
            '文件不存在
            GetKeyNamesFormINI = Nothing
            Exit Function
        End If

        Dim strtemp() As String = System.IO.File.ReadAllLines(iniPath, System.Text.Encoding.GetEncoding(936)) '使用936编码将文件按行读出

        GetProcessSec(strtemp)

        If 段名信息列表.Count <= 0 Then
            GetKeyNamesFormINI = Nothing
            Exit Function
        End If

        'Dim secnintex As Integer = -1
        Dim keysintex As Integer = -1
        Dim keyeintex As Integer = -1

        sectionName = Trim(sectionName)

        For nintex As Integer = 0 To 段名信息列表.Count - 1 Step 1
            Dim secinf As SectionType
            secinf = 段名信息列表.Item(nintex)
            If StrComp(sectionName, secinf.SectionName, CompareMethod.Text) = 0 Then
                '找到段名
                keysintex = secinf.SectionIntex + 1

                If nintex = (段名信息列表.Count - 1) Then
                    '表示以下没有段名了
                    keyeintex = strtemp.Length - 1
                Else
                    '表示以下还有段名
                    secinf = 段名信息列表.Item(nintex + 1)
                    keyeintex = secinf.SectionIntex - 1
                End If

                Exit For
            End If
        Next

        If ((keysintex <= keyeintex) And (keyeintex <= (strtemp.Length - 1))) Then
            '有内容可以做键名，判断
            段名信息列表.Clear()
            Dim fhintex As Integer = -1 '分号索引号
            Dim Dhintex As Integer = -1 '等号索引号
            Dim istr As String = ""

            For nintex As Integer = keysintex To keyeintex Step 1
                fhintex = strtemp(nintex).IndexOf(";")
                Dhintex = strtemp(nintex).IndexOf("=")
                istr = ""
                If Dhintex > 0 Then
                    '有找到等号
                    istr = Trim(strtemp(nintex).Substring(0, Dhintex))

                    If fhintex > -1 And fhintex < Dhintex Then
                        '存在分号 且 分号比等号小 -->无效键名
                    Else
                        If istr.Length > 0 Then
                            段名信息列表.Add(istr)
                        End If
                    End If

                End If
            Next

        Else
            '无内容可做判断
            GetKeyNamesFormINI = Nothing
            Exit Function
        End If

        If 段名信息列表.Count <= 0 Then
            GetKeyNamesFormINI = Nothing
            Exit Function
        End If

        Dim strresult(段名信息列表.Count - 1) As String
        For nintex As Integer = 0 To 段名信息列表.Count - 1 Step 1
            strresult(nintex) = 段名信息列表(nintex)
        Next

        GetKeyNamesFormINI = strresult
    End Function









    ''' <summary>
    ''' 从INI配置文件中获取类型为Int的配置项的值
    ''' (段名或键名 对象不存在时返回默认值)
    ''' </summary>
    ''' <param name="sectionName">段名</param>
    ''' <param name="keyName">键名</param>
    ''' <param name="defaultValue">默认值</param>
    ''' <param name="iniPath">ini文件全文件名</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetIntFromINI(ByVal sectionName As String, ByVal keyName As String, ByVal defaultValue As Integer, ByVal iniPath As String) As Integer
        GetIntFromINI = GetPrivateProfileInt(sectionName, keyName, defaultValue, iniPath)
    End Function


    'Public Function DelKeyFromINI(ByVal sectionName As String, ByVal keyName As String, ByVal iniPath As String) As Boolean
    '    'WritePrivateProfileString(sectionName, keyName, 0&, iniPath)
    '    DelKeyFromINI = True
    'End Function


    ''' <summary>
    ''' 从INI配置文件中获取类型为string的配置项的值
    ''' (段名或键名 对象不存在时返回默认值)
    ''' </summary>
    ''' <param name="sectionName">段名</param>
    ''' <param name="keyName">键名</param>
    ''' <param name="defaultValue">默认值</param>
    ''' <param name="iniPath">ini文件全文件名</param>
    ''' <returns>获取到的字符串</returns>
    ''' <remarks></remarks>
    Public Function GetStrFromINI(ByVal sectionName As String, ByVal keyName As String, ByVal defaultValue As String, ByVal iniPath As String) As String
        Dim buffer As String

        Dim rc As Integer

        buffer = Space(256)


        rc = GetPrivateProfileString(sectionName, keyName, defaultValue, buffer, buffer.Length, iniPath)


        GetStrFromINI = Left(buffer, InStr(buffer, vbNullChar) - 1)
    End Function



    '
    ''' <summary>
    ''' 向INI配置文件中写入类型为string的配置项的值
    ''' (段名或键名或ini文件不存在 会自动建立段名、键名、ini文件)
    ''' </summary>
    ''' <param name="sectionName">段名</param>
    ''' <param name="keyName">键名</param>
    ''' <param name="setValue">设置值</param>
    ''' <param name="iniPath">ini文件全文件名</param>
    ''' <returns>非0成功 0失败</returns>
    ''' <remarks></remarks>
    Public Function WriteStrINI(ByVal sectionName As String, ByVal keyName As String, ByVal setValue As String, ByVal iniPath As String) As Integer
        '检查路径是否存在，路径不存在，则不会自动建立ini文件
        Dim pn As String = System.IO.Path.GetDirectoryName(iniPath) '获取路径名
        If System.IO.Directory.Exists(pn) = False Then
            '路径不存在--创建路径
            System.IO.Directory.CreateDirectory(pn)
            If System.IO.Directory.Exists(pn) = False Then
                '创建路径失败
                WriteStrINI = 0
            End If
        End If
        WriteStrINI = WritePrivateProfileString(sectionName, keyName, setValue, iniPath)

    End Function


















    '获取并处理段名
    Private Sub GetProcessSec(ByVal strtemp() As String)

        If strtemp.Length <= 0 Then
            Exit Sub
        End If

        Dim fhintex As Integer '分号索引号
        Dim Lsecintex As Integer '左方括号索引号
        Dim Rsecintex As Integer '右方括号索引号


        段名信息列表.Clear() '清除阵列表所有元素

        Dim istr As String = ""
        Dim iok As Boolean = False

        For intex As Integer = 0 To strtemp.Length - 1 Step 1

            fhintex = strtemp(intex).IndexOf(";")
            Lsecintex = strtemp(intex).IndexOf("[")
            Rsecintex = strtemp(intex).IndexOf("]")
            istr = ""
            iok = False

            If Lsecintex > -1 And Rsecintex > -1 And Lsecintex < Rsecintex Then
                istr = strtemp(intex).Substring(Lsecintex + 1, Rsecintex - Lsecintex - 1)
                istr = Trim(istr) '去除首尾空格
                If fhintex > -1 And (fhintex < Lsecintex Or fhintex < Rsecintex) Then
                    '指定内容被注释了
                ElseIf Lsecintex > 0 Then
                    '如果左方括号不在顶格，则要判断是否全部为空格
                    For yintex As Integer = 0 To Lsecintex Step 1
                        If yintex = Lsecintex Then
                            '到最后了，表示前面都是空格
                            iok = True
                        Else
                            If yintex <> strtemp(intex).IndexOf(" ", yintex) Then
                                '找到非空格字符
                                Exit For
                            End If
                        End If
                    Next
                Else
                    iok = True
                End If
            End If

            If iok = True Then
                Dim secinf As SectionType
                secinf.SectionIntex = intex
                secinf.SectionName = istr
                段名信息列表.Add(secinf)
            End If

        Next


    End Sub


#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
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
