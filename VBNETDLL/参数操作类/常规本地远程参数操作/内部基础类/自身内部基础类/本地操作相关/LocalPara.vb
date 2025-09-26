Public Class LocalPara
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 【1】、基于ParaTabPage类 和 ParaTabPage_Base类做的进一步封装，向用户代码提供获取、设置参数属性的接口
    ' 【2】、之所以和LocalParaOPR_W类独立出来，是因为该类的窗口关闭后，会释放该类的资源，而如果此时有其他线程在调用接口，就会出问题。所以才会独立
    ' 【3】、无ini时，可以使用默认值自动创建一个ini文件
    ' 【4】、因为本身存在UI操作 和 代码读、修改等操作，故本地参数操作共有两个类
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.结束_无意义 - 1) As String
    Private 参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.结束_无意义 - 1) As String
    Private ParaConfigInf() As ParaTabPage_Base.LocalParaTable = Nothing '参数配置信息
    Private ParaOPRObj() As ParaTabPage = Nothing '参数操作对象
    Private ParaBaseObj As ParaTabPage_Base = Nothing '参数基础操作
    Private IniObj As IniOPR = Nothing
    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    Private PLID As LanguageIdOPR.LanguID
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    '构造函数
    Sub New(ByVal lpc() As ParaTabPage_Base.LocalParaTable)
        枚举型变量初始化()

        ParaLangInfoOjb_Init()
        PLID = ParaLangInfoOjb.OutLanguageID()

        If ParaBaseObj IsNot Nothing Then
            ParaBaseObj.Dispose()
        End If
        ParaBaseObj = New ParaTabPage_Base

        If IniObj IsNot Nothing Then
            IniObj.Dispose()
        End If
        IniObj = New IniOPR


        If lpc IsNot Nothing Then
            ParaConfigInf = lpc
            ReDim ParaOPRObj(lpc.Length - 1)

            Dim cfg As ParaTabPage_Base.KeyInfConfig
            Dim n As Integer = 0
            For Each LPItem In ParaConfigInf
                cfg.Tabel_Name = LPItem.KeyInf.Tabel_Name
                cfg.Key_Read_Name = LPItem.KeyInf.Key_Read_Name
                cfg.Key_Read_ImageFFN = LPItem.KeyInf.Key_Read_ImageFFN
                cfg.Key_Write_Name = LPItem.KeyInf.Key_Write_Name
                cfg.Key_Write_ImageFFN = LPItem.KeyInf.Key_Write_ImageFFN
                cfg.Key_Default_Name = LPItem.KeyInf.Key_Default_Name
                cfg.Key_Default_ImageFFN = LPItem.KeyInf.Key_Default_ImageFFN
                If ParaOPRObj(n) IsNot Nothing Then
                    ParaOPRObj(n).Dispose()
                End If
                ParaOPRObj(n) = New ParaTabPage(cfg)

                If System.IO.File.Exists(ParaConfigInf(n).IniFFN) = False Then
                    '参数文件不存在
                    ParaDefaultValue(LPItem.KeyInf.Tabel_Name)
                Else
                    LoadParaValue(LPItem.KeyInf.Tabel_Name)
                End If

                n += 1
            Next
        End If
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 将内存中的所有参数表值刷新，即从ini文件中重新加载到内存
    ''' 当有通过UI操作参数后，需要通过调用这个刷新的来同步
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Refresh()
        If ParaConfigInf IsNot Nothing Then
            For Each LPItem In ParaConfigInf
                LoadParaValue(LPItem.KeyInf.Tabel_Name)
            Next
        End If
    End Sub

    ''' <summary>
    ''' 输出本地参数表
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function OutLPT() As ParaTabPage_Base.LocalParaTable()
        OutLPT = ParaConfigInf
    End Function

    ''' <summary>
    ''' 根据指定的 表名，参数名，获取相关的参数值 
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <param name="paraname">参数名</param>
    ''' <returns>参数值(当前参数值 或 默认值(当前参值非法时))，返回空表示获取失败</returns>
    ''' <remarks></remarks>
    Public Function GetParaValue(ByVal tabname As String, ByVal paraname As String) As String
        GetParaValue = ""
        'MsgBox("0寻找 表名：" & tabname & vbCrLf & "寻找 参数名：" & paraname)
        If ParaConfigInf IsNot Nothing Then
            'MsgBox("1寻找 表名：" & tabname & vbCrLf & "寻找 参数名：" & paraname)
            'MsgBox("表数：" & ParaConfigInf.Length)
            For n As Integer = 0 To ParaConfigInf.Length - 1 Step 1
                'MsgBox("11参数表：" & ParaConfigInf(n).KeyInf.Tabel_Name)
                If StrComp(ParaConfigInf(n).KeyInf.Tabel_Name, tabname, CompareMethod.Text) = 0 Then
                    '找到参数表了
                    'MsgBox("2寻找 表名：" & tabname & vbCrLf & "寻找 参数名：" & paraname)
                    For m As Integer = 0 To ParaConfigInf(n).ParaAttribute.Length - 1 Step 1
                        If StrComp(ParaConfigInf(n).ParaAttribute(m).ParaName(PLID), paraname, CompareMethod.Text) = 0 Then
                            '找到参数了
                            'MsgBox("3寻找 表名：" & tabname & vbCrLf & "寻找 参数名：" & paraname)
                            If ParaBaseObj.ParameterValidityVerification(ParaConfigInf(n).ParaAttribute(m)).Equals("OK") = True Then
                                '参数校验合法----返回参数值
                                GetParaValue = ParaConfigInf(n).ParaAttribute(m).ParaValue
                            Else
                                '参数校验非法----默认值
                                GetParaValue = ParaConfigInf(n).ParaAttribute(m).ParaDefaultValue(PLID) '改为默认值
                            End If
                            Exit Function
                        End If
                    Next
                End If
            Next
            'MsgBox("退了")
        End If
    End Function

    ''' <summary>
    ''' 设置修改指定表中下指定参数名下的参数值
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <param name="paraname">参数名</param>
    ''' <param name="paravalue">参数值</param>
    ''' <returns>"OK":设置成功 其他值:设置失败原因</returns>
    ''' <remarks></remarks>
    Public Function SetParaValue(ByVal tabname As String, ByVal paraname As String, ByVal paravalue As String) As String
        SetParaValue = "参数配置信息对象不存在!!重新实例化"
        SetParaValue = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果1)
        If ParaConfigInf IsNot Nothing Then
            For n As Integer = 0 To ParaConfigInf.Length - 1 Step 1
                SetParaValue = "参数表【" & tabname & "】不存在!!!"
                SetParaValue = "[ " & tabname & " ] " & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果2)
                If StrComp(ParaConfigInf(n).KeyInf.Tabel_Name, tabname, CompareMethod.Text) = 0 Then
                    '找到参数表了
                    For m As Integer = 0 To ParaConfigInf(n).ParaAttribute.Length - 1 Step 1
                        SetParaValue = "参数名【" & paraname & "】不存在!!!"
                        SetParaValue = "[ " & paraname & " ] " & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果2)
                        If StrComp(ParaConfigInf(n).ParaAttribute(m).ParaName(PLID), paraname, CompareMethod.Text) = 0 Then
                            '找到参数了
                            Dim valuetemp As String = ParaConfigInf(n).ParaAttribute(m).ParaValue '暂存原值
                            ParaConfigInf(n).ParaAttribute(m).ParaValue = paravalue
                            SetParaValue = ParaOPRObj(n).SetParaAttributeToIni(ParaConfigInf(n).IniFFN, ParaConfigInf(n).ParaAttribute(m))
                            If StrComp(SetParaValue, "OK", CompareMethod.Text) <> 0 Then
                                '设置失败，参数恢复
                                ParaConfigInf(n).ParaAttribute(m).ParaValue = valuetemp
                            End If
                            Exit Function
                        End If
                    Next
                End If
            Next
        End If
    End Function

    ''' <summary>
    ''' 将指定的参数表中的参数名恢复出厂值
    ''' </summary>
    ''' <param name="tabname">参数表</param>
    ''' <param name="paraname">参数名</param>
    ''' <returns>OK表示恢复成功 其他表示恢复失败</returns>
    ''' <remarks></remarks>
    Public Function SetParaDefaultValue(ByVal tabname As String, ByVal paraname As String) As String
        SetParaDefaultValue = "参数配置信息对象不存在!!重新实例化"
        SetParaDefaultValue = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果1)
        If ParaConfigInf IsNot Nothing Then
            For n As Integer = 0 To ParaConfigInf.Length - 1 Step 1
                SetParaDefaultValue = "参数表【" & tabname & "】不存在!!!"
                SetParaDefaultValue = "[ " & tabname & " ] " & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果2)
                If StrComp(ParaConfigInf(n).KeyInf.Tabel_Name, tabname, CompareMethod.Text) = 0 Then
                    '找到参数表了
                    For m As Integer = 0 To ParaConfigInf(n).ParaAttribute.Length - 1 Step 1
                        SetParaDefaultValue = "参数名【" & paraname & "】不存在!!!"
                        SetParaDefaultValue = "[ " & paraname & " ] " & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果2)
                        If StrComp(ParaConfigInf(n).ParaAttribute(m).ParaName(PLID), paraname, CompareMethod.Text) = 0 Then
                            '找到参数了
                            Dim valuetemp As String = ParaConfigInf(n).ParaAttribute(m).ParaValue '暂存原值
                            ParaConfigInf(n).ParaAttribute(m).ParaValue = ParaConfigInf(n).ParaAttribute(m).ParaDefaultValue(PLID) '出厂值写入
                            SetParaDefaultValue = ParaOPRObj(n).SetParaAttributeToIni(ParaConfigInf(n).IniFFN, ParaConfigInf(n).ParaAttribute(m))
                            If StrComp(SetParaDefaultValue, "OK", CompareMethod.Text) <> 0 Then
                                '设置失败，参数恢复
                                ParaConfigInf(n).ParaAttribute(m).ParaValue = valuetemp
                            End If
                            Exit Function
                        End If
                    Next
                End If
            Next
        End If
    End Function

    ''' <summary>
    ''' 指定参数表恢复出厂值
    ''' </summary>
    ''' <param name="tabname">参数表</param>
    ''' <returns>OK表示恢复成功 其他表示恢复失败</returns>
    ''' <remarks></remarks>
    Public Function SetTableDefaultValue(ByVal tabname As String) As String
        SetTableDefaultValue = "参数配置信息对象不存在!!重新实例化"
        SetTableDefaultValue = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果1)
        If ParaConfigInf IsNot Nothing Then
            For n As Integer = 0 To ParaConfigInf.Length - 1 Step 1
                SetTableDefaultValue = "参数表【" & tabname & "】不存在!!!"
                SetTableDefaultValue = "[ " & tabname & " ] " & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果2)
                If StrComp(ParaConfigInf(n).KeyInf.Tabel_Name, tabname, CompareMethod.Text) = 0 Then
                    '找到参数表了
                    '表中各参数恢复出厂值
                    For m As Integer = 0 To ParaConfigInf(n).ParaAttribute.Length - 1 Step 1
                        ParaConfigInf(n).ParaAttribute(m).ParaValue = ParaConfigInf(n).ParaAttribute(m).ParaDefaultValue(PLID)
                    Next
                    SetTableDefaultValue = ParaOPRObj(n).GenerateDefaultParaToIni(tabname, ParaConfigInf(n).ParaAttribute, ParaConfigInf(n).IniFFN)
                    Exit Function
                End If
            Next
        End If
    End Function

    ''' <summary>
    ''' 设置所有表都恢复出厂值
    ''' </summary>
    ''' <returns>OK表示恢复成功 其他表示恢复失败</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultValue() As String
        SetDefaultValue = "参数配置信息对象不存在!!重新实例化"
        SetDefaultValue = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数值结果1)
        If ParaConfigInf IsNot Nothing Then
            For n As Integer = 0 To ParaConfigInf.Length - 1 Step 1
                '找到参数表了
                '将各表中各参数恢复出厂值
                For m As Integer = 0 To ParaConfigInf(n).ParaAttribute.Length - 1 Step 1
                    ParaConfigInf(n).ParaAttribute(m).ParaValue = ParaConfigInf(n).ParaAttribute(m).ParaDefaultValue(PLID)
                Next
                SetDefaultValue = ParaOPRObj(n).GenerateDefaultParaToIni(ParaConfigInf(n).KeyInf.Tabel_Name, ParaConfigInf(n).ParaAttribute, ParaConfigInf(n).IniFFN)
                If StrComp(SetDefaultValue, "OK", CompareMethod.Text) <> 0 Then
                    Exit Function
                End If
            Next
        End If
    End Function

    ''' <summary>
    ''' 从文件中导入参数值
    ''' </summary>
    ''' <param name="ffn">全文件名</param>
    ''' <returns>小于0:文件名未找到 或不存在 其他值:导入成功的参数的个数</returns>
    ''' <remarks>导入参数专用</remarks>
    Public Function InputParaValue(ByVal ffn As String) As Integer
        InputParaValue = -1
        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            Exit Function
        End If
        Dim fn As String = System.IO.Path.GetFileNameWithoutExtension(ffn)
        Dim pfn As String = ""
        If ParaConfigInf IsNot Nothing Then
            For n As Integer = 0 To ParaConfigInf.Length - 1 Step 1
                pfn = System.IO.Path.GetFileNameWithoutExtension(ParaConfigInf(n).IniFFN)
                If StrComp(pfn, fn, CompareMethod.Text) = 0 Then
                    '找到参数表了!!!!!!!!!!!!!
                    '导入各参数
                    Dim inputnum As Integer = 0
                    Dim strtemp As String
                    For num As Integer = 0 To ParaConfigInf(n).ParaAttribute.Length - 1 Step 1
                        '从导入文件读取对应的参数值码
                        strtemp = IniObj.GetStrFromINI(ParaTabPage_Base.参数属性关键字类型.ParaValue.ToString, ParaConfigInf(n).ParaAttribute(num).ParaValueCode, "", ffn)
                        If StrComp(strtemp, "", CompareMethod.Text) <> 0 Then
                            '有内容
                            ParaConfigInf(n).ParaAttribute(num).ParaValue = strtemp '修改
                            If StrComp("OK", ParaOPRObj(n).InputParaAttributeToIni(ParaConfigInf(n).IniFFN, ParaConfigInf(n).ParaAttribute(num)), CompareMethod.Text) = 0 Then '写到ini
                                '修改成功
                                inputnum += 1
                            End If
                        End If
                    Next
                    InputParaValue = inputnum
                    Exit Function
                End If
            Next
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    Private Sub 枚举型变量初始化()
        Dim arrtemp As New ArrayList

        '参数值类型关键字类型串初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(ParaTabPage_Base.参数值类型关键字类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            参数值类型关键字类型串(n) = arrtemp(n)
        Next

        '参数属性关键字类型串 初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(ParaTabPage_Base.参数属性关键字类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            参数属性关键字类型串(n) = arrtemp(n)
        Next


    End Sub


    Private Function Ini文件检查(ByVal iniffn As String) As String
        iniffn = Trim(iniffn)

        If StrComp(iniffn, "", CompareMethod.Text) = 0 Then
            Ini文件检查 = ("ini全文件名不能为空")
            Ini文件检查 = ParaLangInfoOjb.GetString(ParaLanguage.LII.Ini文件检查结果1)
            'MsgBox("-3")
            Exit Function
        End If
        'MsgBox("-4")

        If iniffn.Length <= 4 Then
            '长度小等于4，肯定不是全文件名
            Ini文件检查 = ("无扩展名")
            Ini文件检查 = ParaLangInfoOjb.GetString(ParaLanguage.LII.Ini文件检查结果2)
            Exit Function
        End If

        '此处不用System.IO.Path.GetExtension对扩展名进行判断的原因是因为可能Json字符串中可能含有非法的字符，
        '会导致System.IO.Path.GetExtension判断失败
        If StrComp(LCase(Right(iniffn, 4)), ".ini", CompareMethod.Text) <> 0 Then
            Ini文件检查 = ("ini全文件名的扩展名要为.ini")
            Ini文件检查 = ParaLangInfoOjb.GetString(ParaLanguage.LII.Ini文件检查结果3)
            Exit Function
        End If

        'MsgBox("-5")
        Ini文件检查 = "OK"
    End Function

    '加载参数值
    Private Sub LoadParaValue(ByVal tabname As String)
        Dim intex As Integer = FromNameToIntex(tabname)
        If intex >= 0 Then
            Dim resultstr As String = ParaOPRObj(intex).GetParaValueFromIni(ParaConfigInf(intex).IniFFN, ParaConfigInf(intex).ParaAttribute)
            If StrComp(resultstr, "OK", CompareMethod.Text) <> 0 Then
                '加载参数失败
                'resultstr &= (vbCrLf & "是否恢复出厂值？")
                resultstr &= (vbCrLf & ParaLangInfoOjb.GetString(ParaLanguage.LII.加载参数值结果1))
                If MsgBox(resultstr, vbYesNo, ParaLangInfoOjb.GetString(ParaLanguage.LII.加载参数值结果2)) = vbYes Then
                    ParaDefaultValue(tabname)
                End If
            End If
        End If

    End Sub

    '参数恢复出厂值操作
    Private Sub ParaDefaultValue(ByVal tabname As String)
        Dim intex As Integer = FromNameToIntex(tabname)
        If intex >= 0 Then

            For n As Integer = 0 To ParaConfigInf(intex).ParaAttribute.Length - 1 Step 1
                ParaConfigInf(intex).ParaAttribute(n).ParaValue = ParaConfigInf(intex).ParaAttribute(n).ParaDefaultValue(PLID)
            Next
            Dim result As String = ParaOPRObj(intex).GenerateDefaultParaToIni(ParaConfigInf(intex).KeyInf.Tabel_Name, ParaConfigInf(intex).ParaAttribute, ParaConfigInf(intex).IniFFN)
            If StrComp(result, "OK", CompareMethod.Text) <> 0 Then
                MsgBox(result)
                Exit Sub
            End If
        End If
    End Sub

    '表名 到 索引号
    Private Function FromNameToIntex(ByVal tabname As String) As Integer
        FromNameToIntex = -1
        If ParaOPRObj IsNot Nothing Then
            For n As Integer = 0 To ParaOPRObj.Length - 1 Step 1
                If StrComp(tabname, ParaOPRObj(n).GetTableName, CompareMethod.Text) = 0 Then
                    '找到
                    FromNameToIntex = n
                    Exit Function
                End If
            Next
        End If
    End Function

    '********************** ParaLangInfoOjb相关 ***********************
    Private Sub ParaLangInfoOjb_Init()
        ParaLangInfoOjb_Dispose()
        ParaLangInfoOjb = New ParaLanguage
    End Sub

    Private Sub ParaLangInfoOjb_Dispose()
        If ParaLangInfoOjb IsNot Nothing Then
            ParaLangInfoOjb.Dispose()
        End If
        ParaLangInfoOjb = Nothing
    End Sub


    Private Sub SelfReset()
        If ParaBaseObj IsNot Nothing Then
            ParaBaseObj.Dispose()
        End If
        ParaBaseObj = Nothing

        If IniObj IsNot Nothing Then
            IniObj.Dispose()
        End If
        IniObj = Nothing

        ParaLangInfoOjb_Dispose()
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
