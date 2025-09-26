Public Class ParaTabPage_Base
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 参数合法性校验
    ' 
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '这个是Json格式特有的
    Public Enum 参数表关键字类型
        TabName '表名
        TabContent '表内容
        结束_无意义
    End Enum

    Public Enum 参数值范围关键字类型
        S
        Min
        Max
        结束_无意义
    End Enum

    Public Enum 参数值类型关键字类型
        SeleContent '选择内容
        InputContent '输入内容
        InputNumber '输入数值
        InputIP '输入IP
        InputMAC '输入MAC
        OnlyRead '只读模式
        CommandKey '指令按键
        结束_无意义
    End Enum

    Public Enum 参数属性关键字类型
        ParaName '参数名
        ParaValue '参数值
        ParaType '值类型
        ParaRange '值范围
        AddInfo '附加
        结束_无意义
    End Enum

    Public Enum AccessPermissionType '采用8421编码排序
        DisableLevel = 0 '禁止级 = 0
        UserLevel = 1 '用户级 = 1
        AdvanceLevel = 2 '进阶级 = 2
        FactoryLevel = 4 '工厂级 = 4
        VersionLevel = 8 '版本级 = 8
        结束_无意义
    End Enum

    Public Structure RemoteParaTable_B
        Dim OprWaitMaxSecNum As UInteger '操作等待最大秒数（操作超时）
        Dim OprBufferMaxSize As UInteger '操作缓存最大字节数
        Dim LocalParaConfig As LocalParaOPR.LocalParaType '本地参数配置
    End Structure

    Public Structure SetParaType
        Dim TableName As String
        Dim ParaName() As String
        Dim ParaValue() As String
        Dim AddInf() As String
    End Structure

    Public Structure RemoteParaTable_W
        Dim WindowsIcoFFN As String '窗口图标全文件名
        Dim WindowsText As String
        Dim KeyInf As KeyInfConfig
        Dim OprWaitMaxSecNum As UInteger '操作等待最大秒数（操作超时）
        Dim OprBufferMaxSize As UInteger '操作缓存最大字节数
        Dim CMDMode As AccessPermissionType
        Dim DeviceID As String '设备ID
    End Structure

    Public Structure LocalParaTable_W
        Dim WindowsIcoFFN As String '窗口图标全文件名
        Dim WindowsText As String
        Dim LocalParaTableInf() As LocalParaTable
    End Structure

    Public Structure LocalParaTable
        Dim IniFFN As String 'ini全文件名
        'Dim Tabel_Name As String '参数表名
        Dim ParaAttribute() As IniParaStruct '参数属性
        Dim KeyInf As KeyInfConfig
        Dim ParaPassWord As String '选择密码的设置项
    End Structure

    Public Structure ParaPageType
        Dim IniName As String '参数保存ini文件全文件名
        Dim TableName() As String '参数表名(索引号0:中文的 1:英文的)
        Dim PassWord As String '参数密码
        Dim RemoteOperationLevel As Integer '远程操作级别(由【指令模式类型】提供的组合值 或 单值) ，用于标注本参数表的所属级别（用户级？进阶级？工厂级？ 或 任意组合）
        Dim ParaList() As ParaTabPage_Base.IniParaStruct '参数表
        Dim ReadKeyName() As String '读按键名(索引号0:中文的 1:英文的)
        Dim ReadKeyPicFFN As String '读按键图片全文件名
        Dim WriteKeyName() As String '(索引号0:中文的 1:英文的)
        Dim WriteKeyPicFFN As String
        Dim DefaultKeyName() As String '(索引号0:中文的 1:英文的)
        Dim DefaultKeyPicFFN As String
    End Structure

    Public Structure KeyInfConfig '类实例化配置时所需要的
        Dim Tabel_Name As String '参数表名
        Dim Key_Read_Name As String
        Dim Key_Read_ImageFFN As String
        Dim Key_Default_Name As String
        Dim Key_Default_ImageFFN As String
        Dim Key_Write_Name As String
        Dim Key_Write_ImageFFN As String
    End Structure

    Public Structure IniParaRange
        Dim ParaRange() As String
    End Structure

    '以下是ini特有的
    Public Structure IniParaStruct
        Dim ParaName() As String '(索引号0:中文的 1:英文的)
        Dim ParaValue As String
        Dim ParaValueCode As String
        Dim ParaDefaultValue() As String '(索引号0:中文的 1:英文的)
        Dim ParaType As 参数值类型关键字类型
        Dim ParaRange() As IniParaRange '(索引号0:中文的 1:英文的)
    End Structure
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private ParaValueTypeSTR(参数值类型关键字类型.结束_无意义 - 1) As String
    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    Private PLID As LanguageIdOPR.LanguID
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    '构造函数
    Sub New()
        EnumSTRInt()
        ParaLangInfoOjb_Init()
        PLID = ParaLangInfoOjb.OutLanguageID()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 字符串 转 ANSI的936编码(支持含有中文)
    ''' </summary>
    ''' <param name="str">>待转字符串</param>
    ''' <returns>转换后的字节组</returns>
    ''' <remarks></remarks>
    Public Function ZhuanYi_StringToByte(ByVal str As String) As Byte()
        ZhuanYi_StringToByte = Nothing

        If StrComp(str, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        '支持转义符的
        Dim darray As New ArrayList
        darray.Clear()

        '开始循环处理
        While StrComp(str, "", CompareMethod.Text) <> 0
            Dim pd() As Byte = FirstStrZhuanYi(str)
            If pd Is Nothing Then
                '出错了
                Exit Function
            Else
                '处理成功
                For n As Integer = 0 To pd.Length - 1 Step 1
                    darray.Add(pd(n))
                Next
            End If
        End While

        '整理
        Dim rd(darray.Count - 1) As Byte
        For n As Integer = 0 To rd.Length - 1 Step 1
            rd(n) = darray(n)
        Next

        '返回
        ZhuanYi_StringToByte = rd

    End Function

    ''' <summary>
    ''' 校验指定的参数信息合法性
    ''' </summary>
    ''' <param name="para">待校验参数信息</param>
    ''' <returns>OK表示参数合法 其他值表示非法</returns>
    ''' <remarks>只关注para.ParaValue的值是否合法</remarks>
    Public Function ParameterValidityVerification(ByVal para As IniParaStruct) As String

        Dim resultstr As String = "[ " & para.ParaName(PLID) & " ]"

        Dim ValueType As String = ""
        Dim ValueRange() As String = para.ParaRange(PLID).ParaRange '.Split(",")

        ValueType = ParaValueTypeSTR(para.ParaType)

        If StrComp(para.ParaName(PLID), "", CompareMethod.Text) = 0 Then
            ParameterValidityVerification = "参数名不可为空"
            ParameterValidityVerification = ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果1)
            Exit Function
        End If

        If StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.SeleContent), CompareMethod.Text) = 0 Then
            If ValueRange.Length <= 0 Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！至少需要有一个值")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果2)
                Exit Function
            End If
            Dim ff As Boolean = False '到找标志
            For m As Integer = 0 To ValueRange.Length - 1 Step 1
                If StrComp(para.ParaValue, ValueRange(m), CompareMethod.Text) = 0 Then
                    '找到
                    ff = True
                    Exit For '退出循环
                End If
            Next
            If ff = False Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值非法！！需要在选项值中")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果3)
                Exit Function
            End If
        ElseIf StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.InputNumber), CompareMethod.Text) = 0 Then
            Dim floatflag As Boolean = False '浮点数标志
            Try
                If ValueRange(0).Contains(".") = True Then
                    floatflag = True
                End If
            Catch ex As Exception
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！需要有2个数值，且以西文逗号隔开")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果4)
                Exit Function
            End Try
            Try
                If ValueRange(1).Contains(".") = True Then
                    floatflag = True
                End If
            Catch ex As Exception
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！需要有2个数值，且以西文逗号隔开")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果4)
                Exit Function
            End Try
            If floatflag = True Then
                '是浮点型
                Dim fmin, fmax, fvalue As Single
                '提取小值
                Try
                    fmin = CSng(ValueRange(0))
                Catch ex As Exception
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 需要有2个小数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果5)
                    Exit Function
                End Try
                '提取大值
                Try
                    fmax = CInt(ValueRange(1))
                Catch ex As Exception
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 需要有2个整数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                    Exit Function
                End Try
                '判断大小位置
                If fmin > fmax Then
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围顺序非法，如下：！！" & vbCrLf & "小的数,大的数")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果7)
                    Exit Function
                End If
                '提取参数值
                Try
                    fvalue = CInt(para.ParaValue)
                Catch ex As Exception
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值非法！！" & vbCrLf & "需要在 " & fmin.ToString & " ~ " & fmax.ToString & "之间。")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果8) & vbCrLf & fmin.ToString & " <= " & para.ParaName(PLID) & " <= " & fmax.ToString
                    Exit Function
                End Try
                '判断参数值是否越界
                If fvalue >= fmin And fvalue <= fmax Then
                Else
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值越界！！" & vbCrLf & "需要在 " & fmin.ToString & " ~ " & fmax.ToString & "之间。")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果8) & vbCrLf & fmin.ToString & " <= " & para.ParaName(PLID) & " <= " & fmax.ToString
                    Exit Function
                End If
            Else
                '是整数
                Dim imin, imax, ivalue As Long
                '提取小值
                Try
                    imin = CLng(ValueRange(0))
                Catch ex As Exception
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 需要有2个整数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                    Exit Function
                End Try
                '提取大值
                Try
                    imax = CLng(ValueRange(1))
                Catch ex As Exception
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 需要有2个整数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                    Exit Function
                End Try
                '判断大小位置
                If imin > imax Then
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围顺序非法，如下：！！" & vbCrLf & "小的数,大的数")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                    Exit Function
                End If
                '提取参数值
                If para.ParaValue.Contains(".") = True Then
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】非法" & vbCrLf & "需要为整数，值要在 " & imin.ToString & " 和 " & imax.ToString & "之间!!")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果9) & imin.ToString & " <= " & para.ParaName(PLID) & " <= " & imax.ToString
                    Exit Function
                End If
                Try
                    ivalue = CLng(para.ParaValue)
                Catch ex As Exception
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值非法！！" & vbCrLf & "需要在 " & imin.ToString & " ~ " & imax.ToString & "之间。")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果9) & imin.ToString & " <= " & para.ParaName(PLID) & " <= " & imax.ToString
                    Exit Function
                End Try
                '判断参数值是否越界
                If ivalue >= imin And ivalue <= imax Then
                Else
                    ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值越界！！" & vbCrLf & "需要在 " & imin.ToString & " ~ " & imax.ToString & "之间。")
                    ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果9) & imin.ToString & " <= " & para.ParaName(PLID) & " <= " & imax.ToString
                    Exit Function
                End If
            End If
        ElseIf StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.InputContent), CompareMethod.Text) = 0 Then
            Dim imin, imax, idefault As Integer
            '提取小值
            Try
                imin = CInt(ValueRange(0))
            Catch ex As Exception
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 需要有2个整数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                Exit Function
            End Try
            If imin < 0 Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 不可小于0！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果10)
                Exit Function
            End If
            '提取大值
            Try
                imax = CInt(ValueRange(1))
            Catch ex As Exception
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 需要有2个整数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的整数,大的整数")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                Exit Function
            End Try
            If imax < 0 Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围非法！！ 不可小于0！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果10)
                Exit Function
            End If
            '判断大小位置
            If imin > imax Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围顺序非法，如下：！！" & vbCrLf & "小的整数,大的整数")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果6)
                Exit Function
            End If
            '提取参数值字节数
            Dim othero As New OtherFUN
            Dim dbyte() As Byte = othero.StringToByte_936(para.ParaValue)
            othero.Dispose()
            If dbyte Is Nothing Then
                idefault = 0
            Else
                idefault = dbyte.Length
            End If
            '判断参数值是否越界
            If idefault >= imin And idefault <= imax Then
            Else
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值越界！！" & vbCrLf & "需要在 " & imin.ToString & " ~ " & imax.ToString & "之间。")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果9_1) & vbCrLf & imin.ToString & " <= " & para.ParaName(PLID) & " <= " & imax.ToString
                Exit Function
            End If
        ElseIf StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.InputIP), CompareMethod.Text) = 0 Then
            Dim netopr As New NetOther
            If netopr.CheckIsNetIP(para.ParaValue) = False Then
                netopr.Dispose()
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值不是IP地址！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果11)
                Exit Function
            End If
            If ValueRange IsNot Nothing Then
                If ValueRange.Length = 2 Then
                    '有2个值，需要判断是否在范围内
                    If netopr.CheckIsNetIP(ValueRange(0)) = False Then
                        netopr.Dispose()
                        ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围不是IP地址！！")
                        ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果12)
                        Exit Function
                    End If
                    If netopr.CheckIsNetIP(ValueRange(1)) = False Then
                        netopr.Dispose()
                        ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围不是IP地址！！")
                        ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果12)
                        Exit Function
                    End If
                    If netopr.CompareIP(ValueRange(1), ValueRange(0)) < 1 Then
                        netopr.Dispose()
                        ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的参数范围大小位置错误！！")
                        ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果13)
                        Exit Function
                    End If
                    If netopr.CheckIPOnRange(para.ParaValue, ValueRange(0), ValueRange(1)) = False Then
                        netopr.Dispose()
                        ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值越界！！需要在" & ValueRange(0) & " ~ " & ValueRange(1) & "之间")
                        ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果14) & vbCrLf & ValueRange(0) & " <= " & para.ParaName(PLID) & " <= " & ValueRange(1)
                        Exit Function
                    End If
                End If
            End If
            netopr.Dispose()
        ElseIf StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.InputMAC), CompareMethod.Text) = 0 Then
            Dim netopr As New NetOther
            If netopr.CheckIsNetMAC(para.ParaValue) = False Then
                netopr.Dispose()
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值不是MAC地址！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果15)
                Exit Function
            End If
            netopr.Dispose()
        ElseIf StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.OnlyRead), CompareMethod.Text) = 0 Then
            '只读模式
            If StrComp(para.ParaValue, "", CompareMethod.Text) = 0 Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值不可为空！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果16)
                Exit Function
            End If
        ElseIf StrComp(ValueType, ParaValueTypeSTR(参数值类型关键字类型.CommandKey), CompareMethod.Text) = 0 Then
            '指令按键
            '判断参数值即指令串是否为空
            If StrComp(para.ParaValue, "", CompareMethod.Text) = 0 Then
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值不可为空！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果16)
                Exit Function
            End If
            '
            'MsgBox(para.ParaValue)
            Dim sd() As Byte = ZhuanYi_StringToByte(para.ParaValue) '采用支持转义符的来转换
            If sd Is Nothing Then
                '出错了
                ParameterValidityVerification = ("参数【" & para.ParaName(PLID) & "】的值非法！！")
                ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果8)
                Exit Function
            End If
        Else
            ParameterValidityVerification = "参数类型非法!!"
            ParameterValidityVerification = resultstr & ParaLangInfoOjb.GetString(ParaLanguage.LII.合法校验结果17)
            Exit Function
        End If

        ParameterValidityVerification = "OK"
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    Private Sub EnumSTRInt()
        Dim arrtemp As New ArrayList

        '参数值类型关键字类型串初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(参数值类型关键字类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            ParaValueTypeSTR(n) = arrtemp(n)
        Next

    End Sub

    ''' <summary>
    ''' 将字符串中的首个字符进行处理，如果不是转义符/，则直接按936编码转为数组
    ''' 如果是转义符，则按/xhh进行转义(注：只识别x后的2个十六进制字符)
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
        If StrComp(fstr, "/", CompareMethod.Text) <> 0 Then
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

            '获取待转义字符
            fstr = Mid(strt, 2, 1) '获取待转义字符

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
