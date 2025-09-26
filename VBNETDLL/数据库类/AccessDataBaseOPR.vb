''' <summary>
''' Access数据库操作
''' 采用ACE方式(Microsoft.ACE.OLEDB.12.0)来访问数据库，故
''' 需要手动安装 微软数据库访问引擎2010 AccessDatabaseEngine2010_X64.exe 或 AccessDatabaseEngine2010.exe
''' 这样，好处在于，即使某台PC未安装Office办公软件，如只安装了WPS，则只要安装 微软数据库访问引擎2010后 仍可以正常访问数据库
''' 而原先JET方式(Microsoft.Jet.OLEDB.4.0)，由于只支持32位的，且Excel也只支持到2003(excelled2007及以上才有支持Select操作)。
''' 这时，如果PC未安装Office办公软件，则需要安装Office办公软件才可以访问数据库。
''' 
''' 采用Oracle连接数据库
''' 
''' 各种数据库连接字符串查询网站：
''' https://www.connectionstrings.com/
''' 
''' 数据库要求：
''' 【1】、目前暂只支持内容为“文本”的数据库操作
''' 【2】、数据库需要存在“主键”
''' 
''' </summary>
''' <remarks></remarks>
Public Class AccessDataBaseOPR
    Implements IDisposable

    Private FConnectStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Persist Security Info=False;Data Source=" 'ACE连接数据库字符串
    Private PassWordStr As String = ";Jet OLEDB:Database Password=" '密码字符串

    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="VisibleSecName">筛选段名串 或 显示段名串</param>
    ''' <param name="ConditionSecName">筛选条件段名串</param>
    ''' <param name="ConditionSecValue">筛选条件段值串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>按查询条件，查询指定列</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal VisibleSecName() As String, ByVal ConditionSecName() As String, ByVal ConditionSecValue() As String, ByRef RecordS As System.Data.DataSet) As String
        '查询方式为精确或模糊
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If VisibleSecName.Length = 0 Then
            QueryRecord = "查询段名个数不能为0!!!"
            Exit Function
        End If

        If ConditionSecName.Length <> ConditionSecValue.Length Then
            QueryRecord = "查询条件的段名和段值个数不相等!!!"
            Exit Function
        End If

        If ConditionSecName.Length = 0 Then
            QueryRecord = "查询条件的段名段值个数不能为0!!!"
            Exit Function
        End If


        '组织SQL语句
        Dim sqlstr As String = "SELECT "
        For n As Integer = 0 To VisibleSecName.Length - 1 Step 1
            sqlstr = sqlstr & VisibleSecName(n)
            If n < VisibleSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " FROM " & TabName & " WHERE "
            End If
        Next

        For n As Integer = 0 To ConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ConditionSecName(n) & "='" & ConditionSecValue(n) & "'"
            If n < ConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        'MsgBox(sqlstr)

        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="VisibleSecName">筛选段名串 或 显示段名串</param>
    ''' <param name="ConditionSecName">筛选条件段名串</param>
    ''' <param name="ConditionSecValue">筛选条件段值串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>按查询条件，查询指定列</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal VisibleSecName() As String, ByVal ConditionSecName() As String, ByVal ConditionSecValue() As String, ByRef RecordS As System.Data.DataSet) As String
        '查询方式为精确或模糊
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            QueryRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If VisibleSecName.Length = 0 Then
            QueryRecord = "查询段名个数不能为0!!!"
            Exit Function
        End If

        If ConditionSecName.Length <> ConditionSecValue.Length Then
            QueryRecord = "查询条件的段名和段值个数不相等!!!"
            Exit Function
        End If

        If ConditionSecName.Length = 0 Then
            QueryRecord = "查询条件的段名段值个数不能为0!!!"
            Exit Function
        End If


        '组织SQL语句
        Dim sqlstr As String = "SELECT "
        For n As Integer = 0 To VisibleSecName.Length - 1 Step 1
            sqlstr = sqlstr & VisibleSecName(n)
            If n < VisibleSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " FROM " & TabName & " WHERE "
            End If
        Next

        For n As Integer = 0 To ConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ConditionSecName(n) & "='" & ConditionSecValue(n) & "'"
            If n < ConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        'MsgBox(sqlstr)

        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr, RecordS)
    End Function


    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="ConditionSecName">筛选条件段名串</param>
    ''' <param name="ConditionSecValue">筛选条件段值串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>按查询条件，查询所有列   条件关系为AND</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal ConditionSecName() As String, ByVal ConditionSecValue() As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If ConditionSecName.Length <> ConditionSecValue.Length Then
            QueryRecord = "查询条件的段名和段值个数不相等!!!"
            Exit Function
        End If

        If ConditionSecName.Length = 0 Then
            QueryRecord = "查询条件的段名段值个数不能为0!!!"
            Exit Function
        End If


        '组织SQL语句
        Dim sqlstr As String = "SELECT * FROM " & TabName & " WHERE "
        For n As Integer = 0 To ConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ConditionSecName(n) & "='" & ConditionSecValue(n) & "'"
            If n < ConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="ConditionSecName">筛选条件段名串</param>
    ''' <param name="ConditionSecValue">筛选条件段值串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>按查询条件，查询所有列   条件关系为AND</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal ConditionSecName() As String, ByVal ConditionSecValue() As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            QueryRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If ConditionSecName.Length <> ConditionSecValue.Length Then
            QueryRecord = "查询条件的段名和段值个数不相等!!!"
            Exit Function
        End If

        If ConditionSecName.Length = 0 Then
            QueryRecord = "查询条件的段名段值个数不能为0!!!"
            Exit Function
        End If


        '组织SQL语句
        Dim sqlstr As String = "SELECT * FROM " & TabName & " WHERE "
        For n As Integer = 0 To ConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ConditionSecName(n) & "='" & ConditionSecValue(n) & "'"
            If n < ConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr, RecordS)
    End Function


    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="VisibleSecName">筛选段名串 或 显示段名串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>查询指定列所有记录</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal VisibleSecName() As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If VisibleSecName.Length = 0 Then
            QueryRecord = "查询段名个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "SELECT "
        For n As Integer = 0 To VisibleSecName.Length - 1 Step 1
            sqlstr = sqlstr & VisibleSecName(n)
            If n < VisibleSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " FROM " & TabName
            End If
        Next

        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="VisibleSecName">筛选段名串 或 显示段名串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>查询指定列所有记录</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal VisibleSecName() As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            QueryRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If VisibleSecName.Length = 0 Then
            QueryRecord = "查询段名个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "SELECT "
        For n As Integer = 0 To VisibleSecName.Length - 1 Step 1
            sqlstr = sqlstr & VisibleSecName(n)
            If n < VisibleSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " FROM " & TabName
            End If
        Next

        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>查询所有列所有记录</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "SELECT * FROM " & TabName
        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 查询记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks>查询所有列所有记录</remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            QueryRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "SELECT * FROM " & TabName
        QueryRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 查询并返回首行首列记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="VisibleSecName">筛选段名串</param>
    ''' <param name="ConditionSecName">筛选条件段名串</param>
    ''' <param name="ConditionSecValue">筛选条件段值串</param>
    ''' <param name="ReturnSTR">返回的首行首列值</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks></remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal VisibleSecName() As String, ByVal ConditionSecName() As String, ByVal ConditionSecValue() As String, ByRef ReturnSTR As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If VisibleSecName.Length = 0 Then
            QueryRecord = "查询段名个数不能为0!!!"
            Exit Function
        End If

        If ConditionSecName.Length <> ConditionSecValue.Length Then
            QueryRecord = "查询条件的段名和段值个数不相等!!!"
            Exit Function
        End If

        If ConditionSecName.Length = 0 Then
            QueryRecord = "查询条件的段名段值个数不能为0!!!"
            Exit Function
        End If


        '组织SQL语句
        Dim sqlstr As String = "SELECT "
        For n As Integer = 0 To VisibleSecName.Length - 1 Step 1
            sqlstr = sqlstr & VisibleSecName(n)
            If n < VisibleSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " FROM " & TabName & " WHERE "
            End If
        Next

        For n As Integer = 0 To ConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ConditionSecName(n) & "='" & ConditionSecValue(n) & "'"
            If n < ConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        Dim objt As Object = Nothing
        cresult = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr, objt)
        Try
            ReturnSTR = CStr(objt)
        Catch ex As Exception
            ReturnSTR = ""
        End Try
        QueryRecord = cresult
    End Function

    ''' <summary>
    ''' 查询并返回首行首列记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="VisibleSecName">筛选段名串</param>
    ''' <param name="ConditionSecName">筛选条件段名串</param>
    ''' <param name="ConditionSecValue">筛选条件段值串</param>
    ''' <param name="ReturnSTR">返回的首行首列值</param>
    ''' <returns>OK表示查询成功 其他查询失败</returns>
    ''' <remarks></remarks>
    Public Function QueryRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal VisibleSecName() As String, ByVal ConditionSecName() As String, ByVal ConditionSecValue() As String, ByRef ReturnSTR As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            QueryRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            QueryRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            QueryRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If VisibleSecName.Length = 0 Then
            QueryRecord = "查询段名个数不能为0!!!"
            Exit Function
        End If

        If ConditionSecName.Length <> ConditionSecValue.Length Then
            QueryRecord = "查询条件的段名和段值个数不相等!!!"
            Exit Function
        End If

        If ConditionSecName.Length = 0 Then
            QueryRecord = "查询条件的段名段值个数不能为0!!!"
            Exit Function
        End If


        '组织SQL语句
        Dim sqlstr As String = "SELECT "
        For n As Integer = 0 To VisibleSecName.Length - 1 Step 1
            sqlstr = sqlstr & VisibleSecName(n)
            If n < VisibleSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " FROM " & TabName & " WHERE "
            End If
        Next

        For n As Integer = 0 To ConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ConditionSecName(n) & "='" & ConditionSecValue(n) & "'"
            If n < ConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        Dim objt As Object = Nothing
        cresult = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr, objt)
        Try
            ReturnSTR = CStr(objt)
        Catch ex As Exception
            ReturnSTR = ""
        End Try
        QueryRecord = cresult
    End Function






    ''' <summary>
    ''' 添加记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="AddSecName">添加段名串</param>
    ''' <param name="AddSecValue">添加段值串</param>
    ''' <returns>OK表示添加成功 其他添加失败</returns>
    ''' <remarks></remarks>
    Public Function AddRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal AddSecName() As String, ByVal AddSecValue() As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            AddRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            AddRecord = "表名异常!!!"
            Exit Function
        End If

        If AddSecName.Length <> AddSecValue.Length Then
            AddRecord = "段名段值个数不相等!!!"
            Exit Function
        End If

        If AddSecName.Length = 0 Then
            AddRecord = "段名段值个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "INSERT INTO " & TabName & " ("

        For n As Integer = 0 To AddSecName.Length - 1 Step 1
            sqlstr &= AddSecName(n)
            If n < AddSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= ") VALUES ("
            End If
        Next

        For n As Integer = 0 To AddSecValue.Length - 1 Step 1
            sqlstr = sqlstr & "'" & AddSecValue(n) & "'"
            If n < AddSecValue.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= ")"
            End If
        Next

        AddRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr)
    End Function

    ''' <summary>
    ''' 添加记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="AddSecName">添加段名串</param>
    ''' <param name="AddSecValue">添加段值串</param>
    ''' <returns>OK表示添加成功 其他添加失败</returns>
    ''' <remarks></remarks>
    Public Function AddRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal AddSecName() As String, ByVal AddSecValue() As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            AddRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            AddRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            AddRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If AddSecName.Length <> AddSecValue.Length Then
            AddRecord = "段名段值个数不相等!!!"
            Exit Function
        End If

        If AddSecName.Length = 0 Then
            AddRecord = "段名段值个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "INSERT INTO " & TabName & " ("

        For n As Integer = 0 To AddSecName.Length - 1 Step 1
            sqlstr &= AddSecName(n)
            If n < AddSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= ") VALUES ("
            End If
        Next

        For n As Integer = 0 To AddSecValue.Length - 1 Step 1
            sqlstr = sqlstr & "'" & AddSecValue(n) & "'"
            If n < AddSecValue.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= ")"
            End If
        Next

        AddRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr)
    End Function

    ''' <summary>
    ''' 删除记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="DelConditionSecName">删除条件段名串</param>
    ''' <param name="DelConditionSecValue">删除条件段值串</param>
    ''' <returns>OK表示删除成功 其他删除失败</returns>
    ''' <remarks>各条件之间是 与 的关系</remarks>
    Public Function DeleteRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal DelConditionSecName() As String, ByVal DelConditionSecValue() As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            DeleteRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            DeleteRecord = "表名异常!!!"
            Exit Function
        End If

        If DelConditionSecName.Length <> DelConditionSecValue.Length Then
            DeleteRecord = "删除条件段名段值个数不相等!!!"
            Exit Function
        End If

        If DelConditionSecName.Length = 0 Then
            DeleteRecord = "删除条件段名段值个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "DELETE FROM " & TabName
        '注意，无条件时，删除表格内所有数据
        For n As Integer = 0 To DelConditionSecName.Length - 1 Step 1
            If n = 0 Then
                sqlstr &= " WHERE "
            End If
            sqlstr = sqlstr & DelConditionSecName(n) & "='" & DelConditionSecValue(n) & "'"
            If n < DelConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        DeleteRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr)
    End Function

    ''' <summary>
    ''' 删除记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="DelConditionSecName">删除条件段名串</param>
    ''' <param name="DelConditionSecValue">删除条件段值串</param>
    ''' <returns>OK表示删除成功 其他删除失败</returns>
    ''' <remarks>各条件之间是 与 的关系</remarks>
    Public Function DeleteRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal DelConditionSecName() As String, ByVal DelConditionSecValue() As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            DeleteRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            DeleteRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            DeleteRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If DelConditionSecName.Length <> DelConditionSecValue.Length Then
            DeleteRecord = "删除条件段名段值个数不相等!!!"
            Exit Function
        End If

        If DelConditionSecName.Length = 0 Then
            DeleteRecord = "删除条件段名段值个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "DELETE FROM " & TabName
        '注意，无条件时，删除表格内所有数据
        For n As Integer = 0 To DelConditionSecName.Length - 1 Step 1
            If n = 0 Then
                sqlstr &= " WHERE "
            End If
            sqlstr = sqlstr & DelConditionSecName(n) & "='" & DelConditionSecValue(n) & "'"
            If n < DelConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        DeleteRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr)
    End Function

    ''' <summary>
    ''' 删除所有记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <returns>OK表示删除成功 其他删除失败</returns>
    ''' <remarks>删除表中所有记录</remarks>
    Public Function DeleteRecord(ByVal LibNameFullFile As String, ByVal TabName As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            DeleteRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            DeleteRecord = "表名异常!!!"
            Exit Function
        End If

        '组织SQL语句
        '表示删除表中所有数据
        DeleteRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, "DELETE FROM " & TabName)
    End Function

    ''' <summary>
    ''' 删除所有记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <returns>OK表示删除成功 其他删除失败</returns>
    ''' <remarks>删除表中所有记录</remarks>
    Public Function DeleteRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            DeleteRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            DeleteRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            DeleteRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        '表示删除表中所有数据
        DeleteRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, "DELETE FROM " & TabName)
    End Function


    ''' <summary>
    ''' 修改记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="ModiSecName">修改段名串</param>
    ''' <param name="ModiSecValue">修改段值串</param>
    ''' <param name="ModiConditionSecName">修改条件段名串</param>
    ''' <param name="ModiConditionSecValue">修改条件段值串</param>
    ''' <returns>OK表示修改成功 其他修改失败</returns>
    ''' <remarks>各条件之间是 与 的关系</remarks>
    Public Function ModifyRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal ModiSecName() As String, ByVal ModiSecValue() As String, ByVal ModiConditionSecName() As String, ByVal ModiConditionSecValue() As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            ModifyRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            ModifyRecord = "表名异常!!!"
            Exit Function
        End If

        If ModiSecName.Length <> ModiSecValue.Length Then
            ModifyRecord = "待修改段名段值个数不相等!!!"
            Exit Function
        End If

        If ModiSecName.Length = 0 Then
            ModifyRecord = "待修改段名段值个数不能为0!!!"
            Exit Function
        End If

        If ModiConditionSecName.Length <> ModiConditionSecValue.Length Then
            ModifyRecord = "修改条件段名段值个数不相等!!!"
            Exit Function
        End If

        If ModiConditionSecName.Length = 0 Then
            ModifyRecord = "修改条件段名段值个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "UPDATE " & TabName & " SET "

        For n As Integer = 0 To ModiSecName.Length - 1 Step 1
            sqlstr = sqlstr & ModiSecName(n) & "=" & "'" & ModiSecValue(n) & "'"
            If n < ModiSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " WHERE "
            End If
        Next

        For n As Integer = 0 To ModiConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ModiConditionSecName(n) & "=" & "'" & ModiConditionSecValue(n) & "'"
            If n < ModiConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        ModifyRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, sqlstr)
    End Function

    ''' <summary>
    ''' 修改记录
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="TabName">表名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="ModiSecName">修改段名串</param>
    ''' <param name="ModiSecValue">修改段值串</param>
    ''' <param name="ModiConditionSecName">修改条件段名串</param>
    ''' <param name="ModiConditionSecValue">修改条件段值串</param>
    ''' <returns>OK表示修改成功 其他修改失败</returns>
    ''' <remarks>各条件之间是 与 的关系</remarks>
    Public Function ModifyRecord(ByVal LibNameFullFile As String, ByVal TabName As String, ByVal passwords As String, ByVal ModiSecName() As String, ByVal ModiSecValue() As String, ByVal ModiConditionSecName() As String, ByVal ModiConditionSecValue() As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            ModifyRecord = cresult
            Exit Function
        End If

        '参数校验
        If TabName.Length = 0 Then
            ModifyRecord = "表名异常!!!"
            Exit Function
        End If

        If passwords.Length = 0 Then
            ModifyRecord = "密码长度不能为0!!!"
            Exit Function
        End If

        If ModiSecName.Length <> ModiSecValue.Length Then
            ModifyRecord = "待修改段名段值个数不相等!!!"
            Exit Function
        End If

        If ModiSecName.Length = 0 Then
            ModifyRecord = "待修改段名段值个数不能为0!!!"
            Exit Function
        End If

        If ModiConditionSecName.Length <> ModiConditionSecValue.Length Then
            ModifyRecord = "修改条件段名段值个数不相等!!!"
            Exit Function
        End If

        If ModiConditionSecName.Length = 0 Then
            ModifyRecord = "修改条件段名段值个数不能为0!!!"
            Exit Function
        End If

        '组织SQL语句
        Dim sqlstr As String = "UPDATE " & TabName & " SET "

        For n As Integer = 0 To ModiSecName.Length - 1 Step 1
            sqlstr = sqlstr & ModiSecName(n) & "=" & "'" & ModiSecValue(n) & "'"
            If n < ModiSecName.Length - 1 Then
                sqlstr &= ","
            Else
                sqlstr &= " WHERE "
            End If
        Next

        For n As Integer = 0 To ModiConditionSecName.Length - 1 Step 1
            sqlstr = sqlstr & ModiConditionSecName(n) & "=" & "'" & ModiConditionSecValue(n) & "'"
            If n < ModiConditionSecName.Length - 1 Then
                sqlstr &= " AND "
            End If
        Next

        ModifyRecord = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, sqlstr)
    End Function

    ''' <summary>
    ''' 执行查询SQL语句
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="Sqlstr">SQL语句串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Public Function Exe_SQL(ByVal LibNameFullFile As String, ByVal Sqlstr As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            Exe_SQL = cresult
            Exit Function
        End If

        If Sqlstr.Length = 0 Then
            Exe_SQL = "SQL语句长度不可为0"
            Exit Function
        End If

        Exe_SQL = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, Sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 执行查询SQL语句
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="Sqlstr">SQL语句串</param>
    ''' <param name="RecordS">查询到的数据集</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Public Function Exe_SQL(ByVal LibNameFullFile As String, ByVal passwords As String, ByVal Sqlstr As String, ByRef RecordS As System.Data.DataSet) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            Exe_SQL = cresult
            Exit Function
        End If

        If passwords.Length = 0 Then
            Exe_SQL = "密码长度不能为0!!!"
            Exit Function
        End If

        If Sqlstr.Length = 0 Then
            Exe_SQL = "SQL语句长度不可为0"
            Exit Function
        End If

        Exe_SQL = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, Sqlstr, RecordS)
    End Function

    ''' <summary>
    ''' 执行查询SQL语句，并返回首行首列的数据
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="Sqlstr">SQL语句串</param>
    ''' <param name="ReturnSTR">查询到的字符串</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Public Function Exxe_SQL(ByVal LibNameFullFile As String, ByVal Sqlstr As String, ByRef ReturnSTR As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            Exxe_SQL = cresult
            Exit Function
        End If

        If Sqlstr.Length = 0 Then
            Exxe_SQL = "SQL语句长度不可为0"
            Exit Function
        End If

        Dim objt As Object = Nothing
        cresult = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, Sqlstr, objt)

        ReturnSTR = ""
        If objt IsNot Nothing Then
            '如果返回非空，则表示查询到数据
            Try
                ReturnSTR = CStr(objt)
            Catch ex As Exception
            End Try
        End If

        Exxe_SQL = cresult
    End Function

    ''' <summary>
    ''' 执行查询SQL语句，并返回首行首列的数据
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="Sqlstr">SQL语句串</param>
    ''' <param name="ReturnSTR">查询到的字符串</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Public Function Exe_SQL(ByVal LibNameFullFile As String, ByVal passwords As String, ByVal Sqlstr As String, ByRef ReturnSTR As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            Exe_SQL = cresult
            Exit Function
        End If

        If passwords.Length = 0 Then
            Exe_SQL = "密码长度不能为0!!!"
            Exit Function
        End If

        If Sqlstr.Length = 0 Then
            Exe_SQL = "SQL语句长度不可为0"
            Exit Function
        End If

        Dim objt As Object = Nothing
        cresult = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, Sqlstr, objt)

        ReturnSTR = ""
        If objt IsNot Nothing Then
            '如果返回非空，则表示查询到数据
            Try
                ReturnSTR = CStr(objt)
            Catch ex As Exception
            End Try
        End If

        Exe_SQL = cresult
    End Function

    ''' <summary>
    ''' 执行非查询SQL语句
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="Sqlstr">SQL语句串</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Public Function Exe_SQL(ByVal LibNameFullFile As String, ByVal Sqlstr As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            Exe_SQL = cresult
            Exit Function
        End If

        If Sqlstr.Length = 0 Then
            Exe_SQL = "SQL语句长度不可为0"
            Exit Function
        End If

        Exe_SQL = LinkDataBaseAndExe(FConnectStr & LibNameFullFile, Sqlstr)
    End Function

    ''' <summary>
    ''' 执行非查询SQL语句
    ''' </summary>
    ''' <param name="LibNameFullFile">库名全文件名</param>
    ''' <param name="passwords">密码</param>
    ''' <param name="Sqlstr">SQL语句串</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Public Function Exe_SQL(ByVal LibNameFullFile As String, ByVal passwords As String, ByVal Sqlstr As String) As String
        Dim cresult As String

        '数据库校验
        cresult = CheckFullFile(LibNameFullFile)
        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            Exe_SQL = cresult
            Exit Function
        End If

        If passwords.Length = 0 Then
            Exe_SQL = "密码长度不能为0!!!"
            Exit Function
        End If

        If Sqlstr.Length = 0 Then
            Exe_SQL = "SQL语句长度不可为0"
            Exit Function
        End If

        Exe_SQL = LinkDataBaseAndExe(FConnectStr & LibNameFullFile & PassWordStr & passwords, Sqlstr)
    End Function















    ''' <summary>
    ''' 检查全文件名是否有效
    ''' </summary>
    ''' <param name="ffn">Access全文件名</param>
    ''' <returns>OK表示有效 其他表示异常</returns>
    ''' <remarks></remarks>
    Private Function CheckFullFile(ByVal ffn) As String
        If System.IO.File.Exists(ffn) = False Then
            CheckFullFile = ffn & " 文件不存在！！"
            Exit Function
        End If
        Dim fen As String = LCase(System.IO.Path.GetExtension(ffn))
        If StrComp(fen, ".mdb", CompareMethod.Text) <> 0 Then
            '扩展名不是.mdb
            CheckFullFile = "非Access数据库(扩展名.mdb)！！！"
            Exit Function
        End If
        CheckFullFile = "OK"
    End Function


    ''' <summary>
    ''' 连接数据库 并 执行SQL
    ''' </summary>
    ''' <param name="ConnectSTR">连接数据库字符串</param>
    ''' <param name="SqlSTR">SQL语句</param>
    ''' <returns>OK表示执行成功 其他执行失败</returns>
    ''' <remarks></remarks>
    Private Function LinkDataBaseAndExe(ByVal ConnectSTR As String, ByVal SqlSTR As String) As String
        Dim result As String = "OK"
        Dim dblink As New System.Data.OleDb.OleDbConnection(ConnectSTR)
        Dim SQLCommand As New System.Data.OleDb.OleDbCommand(SqlSTR)
        SQLCommand.Connection = dblink

        Try
            dblink.Open() '连接数据库
            SQLCommand.ExecuteNonQuery() '执行SQL
        Catch ex As Exception
            result = ex.ToString
        End Try

        dblink.Close() '断开数据库
        dblink.Dispose() '释放dblink变量资源
        SQLCommand.Dispose() '释放SQLCommand变量资源

        LinkDataBaseAndExe = result
    End Function

    Private Function LinkDataBaseAndExe(ByVal ConnectSTR As String, ByVal SqlSTR As String, ByRef dst As Object) As String
        'Dim result As String = "OK"
        'Dim dblink As New System.Data.OleDb.OleDbConnection(ConnectSTR)
        'Dim DBAdapter As System.Data.OleDb.OleDbDataAdapter = Nothing
        'Dim ds As New DataSet
        'ds.Clear()
        'Try
        '    dblink.Open() '连接数据库
        '    DBAdapter = New System.Data.OleDb.OleDbDataAdapter(SqlSTR, dblink) '连接并执行SQL
        '    DBAdapter.Fill(ds, "p") '填充到DataSet
        '    DBAdapter.Dispose()
        '    DBAdapter = Nothing

        '    dst = ""
        '    If ds.Tables("p").Rows.Count > 0 Then
        '        dst = ds.Tables("p").Rows(0).Item(0)
        '    End If

        'Catch ex As Exception
        '    result = ex.ToString
        'End Try

        'If DBAdapter IsNot Nothing Then
        '    DBAdapter.Dispose()
        'End If
        'dblink.Close() '断开数据库
        'dblink.Dispose() '释放dblink变量资源
        'ds.Dispose()

        'LinkDataBaseAndExe = result

        Dim result As String = "OK"
        Dim dblink As New System.Data.OleDb.OleDbConnection(ConnectSTR)
        Dim SQLCommand As New System.Data.OleDb.OleDbCommand(SqlSTR)
        SQLCommand.Connection = dblink

        Try
            dblink.Open() '连接数据库
            dst = SQLCommand.ExecuteScalar() '执行SQL
        Catch ex As Exception
            result = ex.ToString
        End Try

        dblink.Close() '断开数据库
        dblink.Dispose() '释放dblink变量资源
        SQLCommand.Dispose() '释放SQLCommand变量资源

        LinkDataBaseAndExe = result
    End Function

    Private Function LinkDataBaseAndExe(ByVal ConnectSTR As String, ByVal SqlSTR As String, ByRef ds As System.Data.DataSet) As String
        Dim result As String = "OK"
        Dim dblink As New System.Data.OleDb.OleDbConnection(ConnectSTR)
        Dim DBAdapter As System.Data.OleDb.OleDbDataAdapter = Nothing

        Try
            dblink.Open() '连接数据库
            DBAdapter = New System.Data.OleDb.OleDbDataAdapter(SqlSTR, dblink) '连接并执行SQL
            DBAdapter.Fill(ds, "p") '填充到DataSet
            DBAdapter.Dispose()
            DBAdapter = Nothing
        Catch ex As Exception
            result = ex.ToString
        End Try

        If DBAdapter IsNot Nothing Then
            DBAdapter.Dispose()
        End If
        dblink.Close() '断开数据库
        dblink.Dispose() '释放dblink变量资源

        LinkDataBaseAndExe = result
    End Function




    '--------------以下page_load方法演示的是将DataSet中的操作更新到Access数据库-------------------
    'Sub page_load()
    '    Dim strConnection As String
    '    Dim strSQL As String
    '    Dim objDataSet As New DataSet()
    '    Dim objConnection As System.Data.OleDb.OleDbConnection
    '    Dim objAdapter As System.Data.OleDb.OleDbDataAdapter

    '    strConnection = "Provider=Microsoft.Jet.OLEDB.4.0;" & _
    '                    "Data Source=h:BegASPNETNorthwind.mdb"    '使用的数据库是Access自带的示例文件：Northwind.mdb
    '    strSQL = "select 雇员ID,姓氏,名字 from 雇员"

    '    objConnection = New System.Data.OleDb.OleDbConnection(strConnection)
    '    objAdapter = New System.Data.OleDb.OleDbDataAdapter(strSQL, objConnection)

    '    objAdapter.fill(objDataSet, "Employees")

    '    dgNameList1.DataSource = objDataSet.Tables("Employees").DefaultView
    '    dgNameList1.DataBind()


    '    '--向表添加一个新行
    '    Dim objTable As DataTable
    '    Dim objNewRow As DataRow

    '    objTable = objDataSet.Tables("Employees")
    '    objNewRow = objTable.NewRow()
    '    objNewRow("姓氏") = "聂"
    '    objNewRow("名字") = "大鹏"
    '    objTable.Rows.Add(objNewRow)

    '    objNewRow = objTable.NewRow()
    '    objNewRow("姓氏") = "王"
    '    objNewRow("名字") = "志东"
    '    objTable.Rows.Add(objNewRow)

    '    dgNameList2.DataSource = objTable.DefaultView
    '    dgNameList2.DataBind()


    '    '--更新表中的行
    '    '(注意，数据库表中需要有主键，否则会执行失败)
    '    Dim objRow As DataRow

    '    objRow = objTable.Rows(3)
    '    objRow("姓氏") = "谷"
    '    objRow("名字") = "丰"

    '    dgNameList3.DataSource = objTable.DefaultView
    '    dgNameList3.DataBind()


    '    '--删除表中的行
    '    '(注意，数据库表中需要有主键，否则会执行失败)
    '    objTable.Rows(objTable.Rows.Count - 2).Delete()

    '    dgNameList4.DataSource = objTable.DefaultView
    '    dgNameList4.DataBind()


    '    '==更新数据源
    '    Dim objBuilder As System.Data.OleDb.OleDbCommandBuilder

    '    objBuilder = New System.Data.OleDb.OleDbCommandBuilder(objAdapter)
    '    objAdapter.UpdateCommand = objBuilder.GetUpdateCommand()
    '    objAdapter.InsertCommand = objBuilder.GetInsertCommand()
    '    objAdapter.DeleteCommand = objBuilder.GetDeleteCommand()

    '    objAdapter.Update(objDataSet, "Employees")
    'End Sub







    '-----------------以下OpenAdodb演示的是使用Ado连接数据库查询结果放在DataSet中-----------------
    'Private Sub OpenAdodb()

    '    Dim conn As ADODB.Connection
    '    Dim rs As ADODB.Recordset
    '    Dim sql, conn_str As String

    '    conn_str = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\12.mdb;Persist Security Info=False;"  'Jet只能在X86平台上用，好像没有64位的
    '    'conn_str = "Provider=Microsoft.Jet.Oledb.4.0;Extended ProPerties=Excel 8.0;Data Source=" & "D:\12.xls" '访问Excel 2003
    '    'conn_str = ConfigurationManager.ConnectionStrings("myconnectionstring").ConnectionString

    '    'conn_str = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\12.mdb;Persist Security Info=False;"  'ACE只能在64或AnyCPU平台上用
    '    'conn_str = "Provider=Microsoft.ACE.OLEDB.12.0;Extended ProPerties='Excel 12.0 Xml;HDR=YES;IMEX=1';Data Source=D:\12.xlsx" '访问Excel 2007

    '    'sql = "select * from [表1$] " 'excel数据库 表名 的书写
    '    sql = "select * from 表1 " 'mdb数据库 表名 的书写

    '    conn = New ADODB.Connection
    '    conn.Open(conn_str)
    '    rs = New ADODB.Recordset
    '    rs.Open(sql, conn, 3, 3)

    '    Dim da As New System.Data.OleDb.OleDbDataAdapter
    '    Dim ds As New DataSet
    '    da.Fill(ds, rs, "us")
    '    DataGridView1.DataSource = ds.Tables(0)
    '    DataGridView1.Refresh()

    'End Sub






    ' ''' <summary>
    ' ''' DataReader转DataSet
    ' ''' </summary>
    ' ''' <param name="reader"></param>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Public Function ConvertDataReaderToDataSet(ByVal reader As System.Data.OleDb.OleDbDataReader) As System.Data.DataSet
    '    Dim dataSet As DataSet = New DataSet
    '    Dim schemaTable As DataTable = reader.GetSchemaTable()
    '    Dim dataTable As DataTable = New DataTable
    '    Dim intCounter As Integer
    '    'MsgBox("1111")
    '    For intCounter = 0 To schemaTable.Rows.Count - 1
    '        Dim dataRow As DataRow = schemaTable.Rows(intCounter)
    '        Dim columnName As String = CType(dataRow(" ColumnName "), String)
    '        Dim column As DataColumn = New DataColumn(columnName, CType(dataRow(" DataType "), Type))
    '        dataTable.Columns.Add(column)
    '    Next
    '    'MsgBox("2222")
    '    dataSet.Tables.Add(dataTable)
    '    'MsgBox("3333")
    '    While reader.Read()
    '        Dim dataRow As DataRow = dataTable.NewRow()
    '        For intCounter = 0 To reader.FieldCount - 1
    '            dataRow(intCounter) = reader.GetValue(intCounter)
    '        Next
    '        dataTable.Rows.Add(dataRow)
    '    End While
    '    'MsgBox("4444")
    '    Return dataSet
    'End Function

    Private Sub 自身复位()

        'Me.Dispose()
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
