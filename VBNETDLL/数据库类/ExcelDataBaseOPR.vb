Public Class ExcelDataBaseOPR
    Implements IDisposable

    '引用到ADODB.dll
    '另外，系统需要安装excel才能用!!!安装WPS好像也不可以


    Private ADO操作 As ADODB.Connection = Nothing





    ''' <summary>
    ''' 写Excel文件操作
    ''' </summary>
    ''' <param name="excelfullname">excel全文件名，扩展名为.xls</param>
    ''' <param name="tablename">excel里的页名</param>
    ''' <param name="strarr">待写入的段名和段值二维数组</param>
    ''' <returns></returns>
    ''' <remarks>如果excel不存在，则新建一个；数组中首行数据需要为段名，接着可以有多行段值</remarks>
    Public Function WriteExcelOpr(ByVal excelfullname As String, ByVal tablename As String, ByVal strarr(,) As String) As String
        Dim stropr As String = ""
        Dim 段名str As String = ""

        If ((Trim(excelfullname).Length) <= 0) Or (Trim(tablename).Length <= 0) Then
            WriteExcelOpr = "全文件名和表名不能为空!!!"
            Exit Function
        End If

        If strarr.Length = 0 Then
            ADO操作_事件解绑()
            WriteExcelOpr = "关闭文件"
            Exit Function
        End If

        If strarr.GetLength(0) < 2 Then
            '数据少于2组
            ADO操作_事件解绑()
            WriteExcelOpr = "数组数据至少要2行或以上数据" '首行为段名，接着才为数据，所以至少是2行或以上
            Exit Function
        End If

        '判断目录是否存在
        Dim 目录名str As String = System.IO.Path.GetDirectoryName(excelfullname)
        If System.IO.Directory.Exists(目录名str) = False Then
            '路径不存在
            Try
                System.IO.Directory.CreateDirectory(目录名str)
            Catch ex As Exception
                ADO操作_事件解绑()
                WriteExcelOpr = ex.Message.ToString
                Exit Function
            End Try
        End If

        '判断是否存在
        If ADO操作 Is Nothing Then
            ADO操作 = New ADODB.Connection
        End If

        '判断是否数据库开启
        If ADO操作.State <> ConnectionState.Open Then
            '未开启
            Try
                ADO操作.ConnectionString = "Provider=Microsoft.Jet.Oledb.4.0;Extended ProPerties=Excel 8.0;Data Source=" & excelfullname
                ADO操作.Open()
                If ADO操作.State <> ConnectionState.Open Then
                    '开启失败
                    ADO操作_事件解绑()
                    WriteExcelOpr = "开启文件错误"
                    Exit Function
                End If
            Catch ex As Exception
                ADO操作_事件解绑()
                WriteExcelOpr = ex.Message.ToString
                Exit Function
            End Try
        End If

        '创建表名     
        Try
            stropr = "CREATE TABLE " & tablename & "("
            For intex As Integer = 0 To strarr.GetLength(1) - 1 Step 1
                段名str = 段名str & strarr(0, intex)
                stropr = stropr & strarr(0, intex) & " Char(255)" '以字符输入数据，在单元格中会出现单引号
                If intex = (strarr.GetLength(1) - 1) Then
                    '最后一个
                    stropr = stropr & ")"
                Else
                    stropr = stropr & ","
                    段名str = 段名str & ","
                End If
            Next
            ADO操作.Execute(stropr) '创建表
        Catch ex As Exception
            '搜索ex信息中是否包含"0x80040E14"，如果包含，则表示表名重名，没关系
            If ex.ToString.Contains("0x80040E14") = False Then
                '不是相同的表名引起的错误，而是其他建表时引起的错误
                ADO操作_事件解绑()
                WriteExcelOpr = ex.Message.ToString
                Exit Function
            End If
        End Try

        '添加数据
        Dim 添加str As String = "INSERT INTO [" & tablename & "$](" & 段名str & ")" & "VALUES("

        For 条数Intex As Integer = 1 To strarr.GetLength(0) - 1 Step 1
            stropr = ""
            For 元数intex As Integer = 0 To strarr.GetLength(1) - 1 Step 1
                stropr = stropr & "'" & strarr(条数Intex, 元数intex) & "'"
                If 元数intex = (strarr.GetLength(1) - 1) Then
                    '最后一个
                    stropr = stropr & ")"
                Else
                    stropr = stropr & ","
                End If
            Next

            Try
                'MsgBox(添加str & stropr)
                ADO操作.Execute(添加str & stropr)
            Catch ex As Exception
                ADO操作_事件解绑()
                WriteExcelOpr = ex.Message.ToString
                Exit Function
            End Try
        Next

        WriteExcelOpr = "添加完成"
    End Function




    Private Sub ADO操作_事件解绑()
        If ADO操作 IsNot Nothing Then
            Try
                ADO操作.Close()
            Catch ex As Exception
            End Try
            ADO操作 = Nothing
        End If
    End Sub

    Private Sub 自身复位()
        ADO操作_事件解绑()
    End Sub




   











    'Private Function 获取连接字符串(ByVal 全文件名str As String, ByRef 连接数据库字符串str As String) As Boolean
    '    Dim result As Boolean = False
    '    连接数据库字符串str = ""
    '    If System.IO.File.Exists(全文件名str) = True Then
    '        Dim 数据库扩展名 As String = System.IO.Path.GetExtension(全文件名str)
    '        Select Case 数据库扩展名
    '            Case ".mdb"
    '                连接数据库字符串str = "Provider=Microsoft.Jet.Oledb.4.0;Data Source=" & 全文件名str     '2000～2003版的Access数据库
    '                result = True
    '            Case ".accdb"
    '                连接数据库字符串str = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & 全文件名str    '2007版的Access数据库
    '                result = True
    '            Case ".xls"
    '                连接数据库字符串str = "Provider=Microsoft.Jet.Oledb.4.0;Extended ProPerties=Excel 8.0;Data Source=" & 全文件名str   '2000～2003版的Excel工作簿,如果要打开95版XLS文件，则要使用Excel文件版本为5.0；97版的XLS对应的要使用Excel文件版本为7.0，需要直接对以下Extended ProPerties=Excel 8.0语句中的8.0改为5.0或7.0即可
    '                result = True
    '            Case ".xlsx"
    '                连接数据库字符串str = "Provider=Microsoft.ACE.OLEDB.12.0;Extended Properties=Excel 12.0;Data Source=" & 全文件名str '2007版的Excel工作簿
    '                result = True
    '            Case Else
    '                连接数据库字符串str = ""
    '                result = False
    '        End Select
    '    End If
    '    获取连接字符串 = result
    'End Function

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
