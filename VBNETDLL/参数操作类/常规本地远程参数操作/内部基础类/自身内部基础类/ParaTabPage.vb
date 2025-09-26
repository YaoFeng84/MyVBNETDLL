Public Class ParaTabPage
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------

    '以下是共有的
    Public Event GenarateSetParaJsonEvent(ByVal tname As String, ByVal jsonstr As String)
    Public Event GenarateDefaultParaJsonEvent(ByVal tname As String, ByVal jsonstr As String, ByRef goflag As Boolean)
    Public Event WriteOKEvent(ByVal tabname As String)
    Public Event WriteFailEvent(ByVal tabname As String)
    Public Event WriteEvent(ByVal tabname As String, ByRef goflag As Boolean)
    Public Event ReadEvent(ByVal tname As String, ByRef goflag As Boolean)
    Public Event DefaultEvent(ByVal tname As String)
    Public Event CmdKeyEvent(ByVal tname As String, ByVal dp() As Byte, ByVal dl As UInteger)


    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    'ini文件关键字
    'Private Const 表信息段名 As String = "TabInfo" '"表信息"
    'Private Const 表信息键名_参数个数 As String = "ParaNum" '"参数个数"
    Private IniFullFileName As String = ""

    Private 参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.结束_无意义 - 1) As String
    Private 参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.结束_无意义 - 1) As String
    Private 参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.结束_无意义 - 1) As String
    Private 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.结束_无意义 - 1) As String

    Private Structure SetJsonPara '注意：元素名要和 参数属性关键字类型 中的一样
        Dim ParaName As String
        Dim ParaValue As String
        Dim AddInfo As String
    End Structure
    Private Json设置参数串 As String = ""

    '以下是共有的
    Private ConfigStructInf As ParaTabPage_Base.KeyInfConfig
    Private 参数表信息 As ParaList = Nothing

    Private reload_toolstripbutton As System.Windows.Forms.ToolStripButton = Nothing
    Private save_toolstripbutton As System.Windows.Forms.ToolStripButton = Nothing
    Private default_toolstripbutton As System.Windows.Forms.ToolStripButton = Nothing
    Private newtoolstrip As System.Windows.Forms.ToolStrip = Nothing
    Private newdatagridview As System.Windows.Forms.DataGridView = Nothing
    Private name_toolstripstatuslabel As System.Windows.Forms.ToolStripStatusLabel = Nothing
    Private value_toolstripstatuslabel As System.Windows.Forms.ToolStripStatusLabel = Nothing
    Private statusstrip As System.Windows.Forms.StatusStrip = Nothing
    Private newtabpage As System.Windows.Forms.TabPage = Nothing
    Private newtablayoutpanel As System.Windows.Forms.TableLayoutPanel = Nothing


    Private Enum 参数表类型
        Ini
        Json
        结束_无意义
    End Enum

    Private Structure ParaList
        Dim ListType As 参数表类型
        Dim ListName As String
        Dim ParaTable() As ParaAttribute
    End Structure
    Private Structure ParaAttribute
        Dim ParaName() As String '(索引号0:中文 1:英文)
        Dim ParaValue As String
        Dim ParaValueCode As String
        Dim ValueType As String
        Dim ValueRange() As String
        Dim AddInfo As String
    End Structure




    Private ParaBaseObj As New ParaTabPage_Base '参数基础操作
    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    Private PLID As LanguageIdOPR.LanguID
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 实例化时，需要事先给定本TabPage页按键图片及名称    ''' 
    ''' </summary>
    ''' <param name="cfg">配置结构体。如果Tabel_Name不知，可以为""</param>
    Sub New(ByVal cfg As ParaTabPage_Base.KeyInfConfig)
        枚举型变量初始化()
        ParaLangInfoOjb_Init()
        PLID = ParaLangInfoOjb.OutLanguageID()
        ConfigStructInf = cfg
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 从指定的lpt中生成完整的TabPage页
    ''' </summary>
    ''' <param name="lpt">本地参数表类型</param>
    ''' <returns>Nothing:生成失败 非Nothing:生成成功</returns>
    Public Function GenerateFullTabParaFromIni(ByVal lpt As ParaTabPage_Base.LocalParaTable) As System.Windows.Forms.TabPage

        Dim strtemp As String = lpt.IniFFN
        Dim strtemp2 As String
        Dim cresult As String = Ini文件检查(strtemp)
        Dim msgstr As String = ""

        If StrComp(cresult, "OK", CompareMethod.Text) <> 0 Then
            '不是ini文件
            GenerateFullTabParaFromIni = Nothing
            Exit Function
        End If

        If System.IO.File.Exists(strtemp) = False Then
            '文件不存在
            msgstr = "ini文件【" & strtemp & "】不存在!!"
            msgstr = "[ " & strtemp & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.生成完整参数表结果1)
            MsgBox(msgstr)
            GenerateFullTabParaFromIni = Nothing
            Exit Function
        End If
        '------------------------------------------------------------------------
        Dim inifopr As New IniOPR

        '--------------------------------------------
        'MsgBox("表名是：" & lpt.KeyInf.Tabel_Name)

        ConfigStructInf.Tabel_Name = lpt.KeyInf.Tabel_Name 'inifopr.GetStrFromINI(表信息段名, 参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName), "", strtemp)
        Dim paranum As Integer = lpt.ParaAttribute.Length 'CInt(inifopr.GetStrFromINI(表信息段名, 表信息键名_参数个数, "0".Length.ToString, strtemp)) '获取参数个数
        If paranum = 0 Then
            msgstr = "参数个数为0！！"
            msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成完整参数表结果2)
            MsgBox(msgstr)
            GenerateFullTabParaFromIni = Nothing
            Exit Function
        End If

        'MsgBox("表名：" & ConfigStructInf.Tabel_Name & vbCrLf & "参数个数：" & paranum.ToString)

        参数表信息.ListType = 参数表类型.Ini
        参数表信息.ListName = ConfigStructInf.Tabel_Name
        IniFullFileName = strtemp
        ReDim 参数表信息.ParaTable(paranum - 1)
        'Dim str As String
        For pn As Integer = 0 To paranum - 1 Step 1
            参数表信息.ParaTable(pn).ParaName = lpt.ParaAttribute(pn).ParaName 'inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName), pn.ToString, "", strtemp)
            'ReDim 参数表信息.ParaTable(pn).ParaName(lpt.ParaAttribute(pn).ParaName.Length - 1)
            'For ppn As Integer = 0 To 参数表信息.ParaTable(pn).ParaName.Length - 1 Step 1
            '    参数表信息.ParaTable(pn).ParaName(ppn) = lpt.ParaAttribute(pn).ParaName(ppn)
            '    'MsgBox(参数表信息.ParaTable(pn).ParaName(ppn))
            'Next

            参数表信息.ParaTable(pn).ParaValueCode = lpt.ParaAttribute(pn).ParaValueCode
            参数表信息.ParaTable(pn).ValueType = 参数值类型关键字类型串(lpt.ParaAttribute(pn).ParaType) 'inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaType), 参数表信息.ParaTable(pn).ParaName, "", strtemp)
            参数表信息.ParaTable(pn).AddInfo = "" 'ini文件没有附加信息
            'str = lpt.ParaAttribute(pn).ParaRange 'inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange), 参数表信息.ParaTable(pn).ParaName, "", strtemp)

            'MsgBox("范围个数：" & lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange.Length.ToString)
            'For ttn As Integer = 0 To lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange.Length - 1 Step 1
            '    MsgBox("范围信息：" & lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange(ttn))
            'Next

            参数表信息.ParaTable(pn).ValueRange = lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange  'str.Split(",")
            'ReDim 参数表信息.ParaTable(pn).ValueRange(lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange.Length - 1)
            'For ppn As Integer = 0 To 参数表信息.ParaTable(pn).ValueRange.Length - 1 Step 1
            '    参数表信息.ParaTable(pn).ValueRange(ppn) = lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange(ppn)
            'Next

            'MsgBox("~范围个数：" & 参数表信息.ParaTable(pn).ValueRange.Length.ToString)
            'For ttn As Integer = 0 To 参数表信息.ParaTable(pn).ValueRange.Length - 1 Step 1
            '    MsgBox("~范围信息：" & 参数表信息.ParaTable(pn).ValueRange(ttn))
            'Next

            strtemp2 = inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), lpt.ParaAttribute(pn).ParaValueCode, "", strtemp) 'inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), 参数表信息.ParaTable(pn).ParaName, "", strtemp)
            If lpt.ParaAttribute(pn).ParaType = ParaTabPage_Base.参数值类型关键字类型.SeleContent Then
                Dim si As Integer
                Try
                    si = CInt(strtemp2)
                Catch ex As Exception
                    si = -1
                End Try
                If si < 0 Then
                    strtemp2 = lpt.ParaAttribute(pn).ParaDefaultValue(PLID)
                Else
                    strtemp2 = lpt.ParaAttribute(pn).ParaRange(PLID).ParaRange(si)
                End If
            End If
            参数表信息.ParaTable(pn).ParaValue = strtemp2
        Next
        inifopr.Dispose()


        'MsgBox("~~范围个数：" & 参数表信息.ParaTable(0).ValueRange.Length.ToString)
        'For ttn As Integer = 0 To 参数表信息.ParaTable(0).ValueRange.Length - 1 Step 1
        '    MsgBox("~~范围信息：" & 参数表信息.ParaTable(0).ValueRange(ttn))
        'Next


        '-------------- 在生成前，需要增加判断参数各属性的合法性，用于保证生成的合法性
        Dim ps As ParaTabPage_Base.IniParaStruct = Nothing
        'Dim para As ParaAttribute
        For n As Integer = 0 To 参数表信息.ParaTable.Length - 1 Step 1
            ps.ParaName = 参数表信息.ParaTable(n).ParaName
            'ReDim ps.ParaName(参数表信息.ParaTable(n).ParaName.Length - 1)
            'For ppn As Integer = 0 To 1 Step 1
            '    ps.ParaName(ppn) = 参数表信息.ParaTable(n).ParaName(ppn)
            'Next

            ps.ParaValue = 参数表信息.ParaTable(n).ParaValue
            For m As Integer = 0 To 参数值类型关键字类型串.Length - 1 Step 1
                If StrComp(参数表信息.ParaTable(n).ValueType, 参数值类型关键字类型串(m), CompareMethod.Text) = 0 Then
                    ps.ParaType = m
                    Exit For
                End If
            Next



            'MsgBox("获取第" & n.ToString)

            'MsgBox(参数表信息.ParaTable(0).ValueRange.Length.ToString)

            'MsgBox(参数表信息.ParaTable(n).ValueRange.Length.ToString)
            'For tn As Integer = 0 To 参数表信息.ParaTable(n).ValueRange.Length - 1 Step 1
            '    MsgBox(参数表信息.ParaTable(n).ValueRange(tn))
            'Next
            'ps.ParaRange(PLID).ParaRange = Nothing
            'If ps.ParaRange(PLID).ParaRange Is Nothing Then
            '    MsgBox("ps不存在")
            'End If


            ReDim ps.ParaRange(LanguageIdOPR.LanguID.End_Nothing - 1) '----------------------------------------------------------------------------------------------------------------------------------------------
            ps.ParaRange(PLID).ParaRange = 参数表信息.ParaTable(n).ValueRange
            'ReDim ps.ParaRange(PLID).ParaRange(参数表信息.ParaTable(n).ValueRange.Length - 1)
            'For ppn As Integer = 0 To ps.ParaRange(PLID).ParaRange.Length - 1 Step 1
            '    ps.ParaRange(PLID).ParaRange(ppn) = 参数表信息.ParaTable(n).ValueRange(ppn)
            'Next



            'MsgBox(ps.ParaRange(PLID).ParaRange.Length.ToString)

            'ps.ParaRange = ""
            'If 参数表信息.ParaTable(n).ValueRange IsNot Nothing Then
            '    For m As Integer = 0 To 参数表信息.ParaTable(n).ValueRange.Length - 1 Step 1
            '        If m > 0 Then
            '            ps.ParaRange &= ","
            '        End If
            '        ps.ParaRange &= 参数表信息.ParaTable(n).ValueRange(m)
            '    Next
            'End If

            strtemp2 = ParaBaseObj.ParameterValidityVerification(ps)
            If StrComp(strtemp2, "OK", CompareMethod.Text) <> 0 Then
                MsgBox(strtemp2)
                '此处只作提示，不退出，以便在参数出问题时，可以让用户点击恢复出厂值操作
                'GenerateFullTabParaFromIni = Nothing
                'Exit Function
            End If



        Next


        GenerateFullTabParaFromIni = FillDataToTabPage(参数表信息, ConfigStructInf)
    End Function


    ''' <summary>
    ''' 从指定STR中生成完整的TabPage页
    ''' </summary>
    ''' <param name="strtemp">Json格式的参数字符串</param>
    ''' <param name="tn">为所要获取的表索引号</param>
    ''' <returns>Nothing:生成失败 非Nothing:生成成功</returns>
    Public Function GenerateFullTabParaFromStr(ByVal strtemp As String, ByVal tn As Integer) As System.Windows.Forms.TabPage

        Dim cresult As String = Ini文件检查(strtemp)
        Dim msgstr As String = ""

        If StrComp(cresult, "OK", CompareMethod.Text) = 0 Then
            '是ini文件
            msgstr = "不是Json字符串"
            msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成完整参数表结果4)
            MsgBox(msgstr)

            GenerateFullTabParaFromStr = Nothing
            Exit Function

        Else
            '可能是Json字符串
            Dim jsopr As New JsonOPR
            Dim obj As Object = jsopr.Decoder(strtemp)
            jsopr.Dispose()
            'MsgBox("1")
            If obj Is Nothing Then
                msgstr = "Json格式非法"
                msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成完整参数表结果3)
                MsgBox(msgstr)

                'MsgBox("-->[" & strtemp & "]<--")

                GenerateFullTabParaFromStr = Nothing
                Exit Function
            End If
            'MsgBox("2")
            Dim getresult As Boolean
            Dim ReceObjList As ParaList = IsAndProcessParaJsonFormat(obj, getresult, tn)

            'MsgBox("到此1")

            If getresult = False Then
                '不是参数包格式 或 没有更多的表了
                'MsgBox("错1")

                GenerateFullTabParaFromStr = Nothing
                Exit Function
            End If
            'MsgBox("3")
            'If tn > (ReceObjList.Length - 1) Then
            '    '没有更多的表了
            '    'MsgBox("错2")
            '    GenerateFullTabParaFromStr = Nothing
            '    Exit Function
            'End If
            'MsgBox("4")'
            参数表信息 = ReceObjList
            ConfigStructInf.Tabel_Name = 参数表信息.ListName
            参数表信息.ListType = 参数表类型.Json
        End If
        'MsgBox("到此2")
        '-------------- 在生成前，需要增加判断参数各属性的合法性，用于保证生成的合法性
        Dim strtemp2 As String
        Dim ps As ParaTabPage_Base.IniParaStruct = Nothing
        'Dim para As ParaAttribute
        For n As Integer = 0 To 参数表信息.ParaTable.Length - 1 Step 1
            ps.ParaName = 参数表信息.ParaTable(n).ParaName
            ps.ParaValue = 参数表信息.ParaTable(n).ParaValue
            For m As Integer = 0 To 参数值类型关键字类型串.Length - 1 Step 1
                If StrComp(参数表信息.ParaTable(n).ValueType, 参数值类型关键字类型串(m), CompareMethod.Text) = 0 Then
                    ps.ParaType = m
                    Exit For
                End If
            Next

            ReDim ps.ParaRange(LanguageIdOPR.LanguID.End_Nothing - 1)
            ps.ParaRange(PLID).ParaRange = 参数表信息.ParaTable(n).ValueRange
            'ps.ParaRange = ""
            'If 参数表信息.ParaTable(n).ValueRange IsNot Nothing Then
            '    For m As Integer = 0 To 参数表信息.ParaTable(n).ValueRange.Length - 1 Step 1
            '        If m > 0 Then
            '            ps.ParaRange &= ","
            '        End If
            '        ps.ParaRange &= 参数表信息.ParaTable(n).ValueRange(m)
            '    Next
            'End If
            strtemp2 = ParaBaseObj.ParameterValidityVerification(ps)
            If StrComp(strtemp2, "OK", CompareMethod.Text) <> 0 Then
                MsgBox(strtemp2)
                GenerateFullTabParaFromStr = Nothing
                Exit Function
            End If

        Next


        GenerateFullTabParaFromStr = FillDataToTabPage(参数表信息, ConfigStructInf)
    End Function



    ''' <summary>
    ''' 根据结构化参数中的参数名，从指定的ini全文件名中，获取对应的参数值
    ''' 为代码提供参数值获取接口
    ''' </summary>
    ''' <param name="iniffn">ini文件全文件名</param>
    ''' <param name="default_para_struct">事先含有参数名的结构体，用于返回获取到的参数值</param>
    ''' <returns>"OK":表示获取成功，其他值:表示获取失败</returns>
    Public Function GetParaValueFromIni(ByVal iniffn As String, ByRef default_para_struct() As ParaTabPage_Base.IniParaStruct) As String

        GetParaValueFromIni = Ini文件检查(iniffn)
        If StrComp(GetParaValueFromIni, "OK", CompareMethod.Text) <> 0 Then
            Exit Function
        End If
        If System.IO.File.Exists(iniffn) = False Then
            '文件不存在
            GetParaValueFromIni = "ini文件【" & iniffn & "】不存在!!"
            GetParaValueFromIni = "[ " & iniffn & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.从ini获取参数值结果1)
            Exit Function
        End If

        '------ 开始获取参数
        Dim inifopr As New IniOPR
        Dim paranum As Integer = default_para_struct.Length ' CInt(inifopr.GetStrFromINI(表信息段名, 表信息键名_参数个数, "0".Length.ToString, iniffn)) '获取参数个数
        Dim strtemp As String

        'If paranum <> default_para_struct.Length Or paranum = 0 Then
        '    GetParaValueFromIni = ("【" & iniffn & "】文件参数个数结构损坏!!!")
        '    GetParaValueFromIni = "[ " & iniffn & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.从ini获取参数值结果2)
        '    inifopr.Dispose()
        '    Exit Function
        'End If

        'Dim strtemp As String
        For n As Integer = 0 To paranum - 1 Step 1
            'strtemp = inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName), n.ToString, "", iniffn)
            'If StrComp(strtemp, default_para_struct(n).ParaName, CompareMethod.Text) <> 0 Then
            '    '参数名顺序不一样
            '    GetParaValueFromIni = ("【" & iniffn & "】文件参数顺序结构损坏1!!!")
            '    GetParaValueFromIni = "[ " & iniffn & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.从ini获取参数值结果3)
            '    inifopr.Dispose()
            '    Exit Function
            'Else
            '    default_para_struct(n).ParaValue = inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), strtemp, "", iniffn)
            'End If

            strtemp = inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), default_para_struct(n).ParaValueCode, default_para_struct(n).ParaDefaultValue(PLID), iniffn)
            If default_para_struct(n).ParaType = ParaTabPage_Base.参数值类型关键字类型.SeleContent Then
                '如果是选择型
                Dim si As Integer
                Try
                    si = CInt(strtemp)
                Catch ex As Exception
                    si = -1
                End Try
                If si < 0 Then
                    strtemp = default_para_struct(n).ParaDefaultValue(PLID)
                Else
                    strtemp = default_para_struct(n).ParaRange(PLID).ParaRange(si)
                End If
            End If
            default_para_struct(n).ParaValue = strtemp
        Next

        inifopr.Dispose()
        GetParaValueFromIni = "OK"
    End Function


    ''' <summary>
    ''' 将参数信息修改到指定的ini全文件名中（参数名要存在）
    ''' 为代码提供参数设置接口
    ''' </summary>
    ''' <param name="iniffn">ini文件全文件名</param>
    ''' <param name="para_struct">待设置的参数信息</param>
    ''' <returns>"OK":表示设置成功，其他值:表示设置失败</returns>
    ''' <remarks></remarks>
    Public Function SetParaAttributeToIni(ByVal iniffn As String, ByVal para_struct As ParaTabPage_Base.IniParaStruct) As String
        Dim resultinf As String = Ini文件检查(iniffn)
        If StrComp(resultinf, "OK", CompareMethod.Text) <> 0 Then
            SetParaAttributeToIni = resultinf
            Exit Function
        End If
        If System.IO.File.Exists(iniffn) = False Then
            '文件不存在
            SetParaAttributeToIni = "ini文件【" & iniffn & "】不存在!!"
            SetParaAttributeToIni = "[ " & iniffn & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果1)
            Exit Function
        End If

        If StrComp(para_struct.ParaName(PLID), "", CompareMethod.Text) = 0 Then
            SetParaAttributeToIni = "输入参数结构中文件不可为空"
            SetParaAttributeToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果2)
            Exit Function
        End If

        If para_struct.ParaType = ParaTabPage_Base.参数值类型关键字类型.OnlyRead Then
            SetParaAttributeToIni = "不允许修改只读参数"
            SetParaAttributeToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果3)
            Exit Function
        End If

        '-------------- 在生成前，需要判断参数各属性的合法性，用于保证生成的.ini文件的合法性
        Dim strtemp As String
        strtemp = ParaBaseObj.ParameterValidityVerification(para_struct)
        If StrComp(strtemp, "OK", CompareMethod.Text) <> 0 Then
            SetParaAttributeToIni = (strtemp)
            Exit Function
        End If


        '------ 开始设置参数
        Dim inifopr As New IniOPR
        'Dim paranum As Integer

        'strtemp = inifopr.GetStrFromINI(表信息段名, 表信息键名_参数个数, "0".Length.ToString, iniffn) '获取参数个数
        'Try
        '    paranum = CInt(strtemp)
        'Catch ex As Exception
        '    SetParaAttributeToIni = "ini文件【" & iniffn & "】下的段名【" & 表信息段名 & "】的【" & 表信息键名_参数个数 & "】信息异常!!"
        '    SetParaAttributeToIni = "[ " & iniffn & " ] --> [ " & 表信息段名 & " ] --> [ " & 表信息键名_参数个数 & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果4)
        '    inifopr.Dispose()
        '    Exit Function
        'End Try

        'If paranum <= 0 Then
        '    SetParaAttributeToIni = "ini文件【" & iniffn & "】下的段名【" & 表信息段名 & "】的【" & 表信息键名_参数个数 & "】信息异常!!"
        '    SetParaAttributeToIni = "[ " & iniffn & " ] --> [ " & 表信息段名 & " ] --> [ " & 表信息键名_参数个数 & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果4)
        '    inifopr.Dispose()
        '    Exit Function
        'End If

        'For n As Integer = 0 To paranum - 1 Step 1
        '    strtemp = inifopr.GetStrFromINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName), n.ToString, "", iniffn)
        '    If StrComp(strtemp, para_struct.ParaName, CompareMethod.Text) = 0 Then
        '        '找到对应的参数名
        '        inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), strtemp, para_struct.ParaValue, iniffn)
        '        inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange), strtemp, para_struct.ParaRange, iniffn)
        '        inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaType), strtemp, 参数值类型关键字类型串(para_struct.ParaType), iniffn)
        '        SetParaAttributeToIni = "OK"
        '        inifopr.Dispose()
        '        Exit Function
        '    End If
        'Next

        'SetParaAttributeToIni = "ini文件中未找到名为【" & para_struct.ParaName & "】的参数信息!!"
        'SetParaAttributeToIni = "[ " & iniffn & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果5) & " " & para_struct.ParaName

        'MsgBox("ini：" & iniffn & vbCrLf & "段名：" & 参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue) & vbCrLf & "参数代号：" & para_struct.ParaValueCode & vbCrLf & "参数值：" & para_struct.ParaValue)

        strtemp = para_struct.ParaValue
        If para_struct.ParaType = ParaTabPage_Base.参数值类型关键字类型.SeleContent Then
            '是选择型参数
            Dim si As Integer = Array.IndexOf(para_struct.ParaRange(PLID).ParaRange, strtemp)
            strtemp = si.ToString
        End If
        inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), para_struct.ParaValueCode, strtemp, iniffn)

        inifopr.Dispose()
        SetParaAttributeToIni = "OK"
    End Function


    ''' <summary>
    ''' 将参数信息导入指定的ini全文件名中（参数名要存在）
    ''' 为代码提供参数设置接口
    ''' </summary>
    ''' <param name="iniffn">ini文件全文件名</param>
    ''' <param name="para_struct">待设置的参数信息</param>
    ''' <returns>"OK":表示设置成功，其他值:表示设置失败</returns>
    ''' <remarks>导入参数专用</remarks>
    Public Function InputParaAttributeToIni(ByVal iniffn As String, ByVal para_struct As ParaTabPage_Base.IniParaStruct) As String
        Dim resultinf As String = Ini文件检查(iniffn)
        If StrComp(resultinf, "OK", CompareMethod.Text) <> 0 Then
            InputParaAttributeToIni = resultinf
            Exit Function
        End If
        If System.IO.File.Exists(iniffn) = False Then
            '文件不存在
            InputParaAttributeToIni = "ini文件【" & iniffn & "】不存在!!"
            InputParaAttributeToIni = "[ " & iniffn & " ]" & ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果1)
            Exit Function
        End If

        If StrComp(para_struct.ParaName(PLID), "", CompareMethod.Text) = 0 Then
            InputParaAttributeToIni = "输入参数结构中文件不可为空"
            InputParaAttributeToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果2)
            Exit Function
        End If

        'If para_struct.ParaType = ParaTabPage_Base.参数值类型关键字类型.OnlyRead Then
        '    InputParaAttributeToIni = "不允许修改只读参数"
        '    InputParaAttributeToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数到ini结果3)
        '    Exit Function
        'End If

        If para_struct.ParaType = ParaTabPage_Base.参数值类型关键字类型.SeleContent Then
            Try
                Dim sn As UInteger = CUInt(para_struct.ParaValue)
                If sn >= para_struct.ParaRange.Length Then
                    InputParaAttributeToIni = "参数值越界或非法"
                    InputParaAttributeToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.写ini文件结果1)
                    Exit Function
                End If
                para_struct.ParaValue = para_struct.ParaRange(PLID).ParaRange(sn)
            Catch ex As Exception
                InputParaAttributeToIni = "参数值越界或非法"
                InputParaAttributeToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.写ini文件结果1)
                Exit Function
            End Try
        End If

        '-------------- 在生成前，需要判断参数各属性的合法性，用于保证生成的.ini文件的合法性
        Dim strtemp As String
        strtemp = ParaBaseObj.ParameterValidityVerification(para_struct)
        If StrComp(strtemp, "OK", CompareMethod.Text) <> 0 Then
            InputParaAttributeToIni = (strtemp)
            Exit Function
        End If


        '------ 开始设置参数
        Dim inifopr As New IniOPR
        strtemp = para_struct.ParaValue
        If para_struct.ParaType = ParaTabPage_Base.参数值类型关键字类型.SeleContent Then
            '是选择型参数
            Dim si As Integer = Array.IndexOf(para_struct.ParaRange(PLID).ParaRange, strtemp)
            strtemp = si.ToString
        End If
        inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), para_struct.ParaValueCode, strtemp, iniffn)

        inifopr.Dispose()
        InputParaAttributeToIni = "OK"
    End Function


    ''' <summary>
    ''' 用于根据输入的结构参数，生成.ini文件
    ''' </summary>
    ''' <param name="tabname">表名，用于显示在选项页上的名字</param>
    ''' <param name="default_para_struct">默认结构体参数</param>
    ''' <param name="iniffn">保存的ini全文件名</param>
    ''' <returns>"OK":表示生成成功，其他值:表示生成失败</returns>
    Public Function GenerateDefaultParaToIni(ByVal tabname As String, ByVal default_para_struct() As ParaTabPage_Base.IniParaStruct, ByVal iniffn As String) As String
        If StrComp(tabname, "", CompareMethod.Text) = 0 Then
            GenerateDefaultParaToIni = "表名不能为空"
            GenerateDefaultParaToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成默认参数到ini结果1)
            Exit Function
        End If
        If default_para_struct.Length = 0 Then
            GenerateDefaultParaToIni = ("参数个数不可为空")
            GenerateDefaultParaToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成默认参数到ini结果2)
            Exit Function
        End If
        GenerateDefaultParaToIni = Ini文件检查(iniffn)
        If StrComp(GenerateDefaultParaToIni, "OK", CompareMethod.Text) <> 0 Then
            Exit Function
        End If
        If System.IO.File.Exists(iniffn) = True Then
            '文件存在
            Try
                System.IO.File.Delete(iniffn) '删除文件
            Catch ex As Exception
                GenerateDefaultParaToIni = "操作失败!请偿试使用管理权限运行!"
                GenerateDefaultParaToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成默认参数到ini结果3)
                Exit Function
            End Try
        Else
            '文件不存在----判断路径是否存在
            '如果路径不存在，则创建路径。因为下面的ini创建是无法创建路径的
            Try
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(iniffn))
            Catch ex As Exception
                GenerateDefaultParaToIni = "操作失败!请偿试使用管理权限运行!"
                GenerateDefaultParaToIni = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成默认参数到ini结果3)
                Exit Function
            End Try
        End If
        '-------------- 在生成前，需要增加判断参数各属性的合法性，用于保证生成的.ini文件的合法性
        Dim strtemp As String
        Dim ps As ParaTabPage_Base.IniParaStruct = Nothing
        For n As Integer = 0 To default_para_struct.Length - 1 Step 1
            ps.ParaName = default_para_struct(n).ParaName
            ps.ParaValue = default_para_struct(n).ParaDefaultValue(PLID)
            ps.ParaType = default_para_struct(n).ParaType
            ps.ParaRange = default_para_struct(n).ParaRange
            strtemp = ParaBaseObj.ParameterValidityVerification(ps)
            If StrComp(strtemp, "OK", CompareMethod.Text) <> 0 Then
                MsgBox(strtemp)
                Exit Function
            End If


        Next

        '--------------开始生成ini文件
        Dim inifopr As New IniOPR
        '表信息段名
        'inifopr.WriteStrINI(表信息段名, 参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName), tabname, iniffn) '保存表名
        'inifopr.WriteStrINI(表信息段名, 表信息键名_参数个数, default_para_struct.Length.ToString, iniffn) '保存参数个数
        'For n As Integer = 0 To default_para_struct.Length - 1 Step 1
        '    inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName), n.ToString, default_para_struct(n).ParaName, iniffn)
        '    inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), default_para_struct(n).ParaName, default_para_struct(n).ParaDefaultValue, iniffn)
        '    inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaType), default_para_struct(n).ParaName, 参数值类型关键字类型串(default_para_struct(n).ParaType), iniffn)
        '    inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange), default_para_struct(n).ParaName, default_para_struct(n).ParaRange, iniffn)
        'Next

        For n As Integer = 0 To default_para_struct.Length - 1 Step 1
            'MsgBox("段名：" & 参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue) & vbCrLf & "参数代号：" & default_para_struct(n).ParaValueCode & vbCrLf & "参数默认值：" & default_para_struct(n).ParaDefaultValue)
            strtemp = default_para_struct(n).ParaDefaultValue(PLID)
            If default_para_struct(n).ParaType = ParaTabPage_Base.参数值类型关键字类型.SeleContent Then
                '选择型参数----记录选项号
                'MsgBox("开始寻找 --> " & default_para_struct(n).ParaDefaultValue(PLID))
                'For Each strt As String In default_para_struct(n).ParaRange(PLID).ParaRange
                '    MsgBox(strt)
                'Next
                Dim si As Integer = Array.IndexOf(default_para_struct(n).ParaRange(PLID).ParaRange, default_para_struct(n).ParaDefaultValue(PLID))
                strtemp = si.ToString
            End If
            inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), default_para_struct(n).ParaValueCode, strtemp, iniffn)
        Next

        inifopr.Dispose()
        GenerateDefaultParaToIni = "OK"
    End Function



    ' ''' <summary>
    ' ''' 从指定的ini全文件名中，获取对应的参数值 、参数类型 、参数范围
    ' ''' 为代码提供参数获取接口
    ' ''' </summary>
    ' ''' <param name="iniffn">ini文件全文件名</param>
    ' ''' <param name="resultinf">"OK":表示获取成功，其他值:表示获取失败</param>
    ' ''' <returns>获取到的Ini文件各参数属性</returns>
    ' ''' <remarks></remarks>
    'Public Function GetParaAttributeFromIni(ByVal iniffn As String, ByRef resultinf As String) As IniParaStruct()
    '    GetParaAttributeFromIni = Nothing
    '    resultinf = Ini文件检查(iniffn)
    '    If StrComp(resultinf, "OK", CompareMethod.Text) <> 0 Then
    '        Exit Function
    '    End If
    '    If System.IO.File.Exists(iniffn) = False Then
    '        '文件不存在
    '        resultinf = "ini文件【" & iniffn & "】不存在!!"
    '        Exit Function
    '    End If

    '    '------ 开始获取参数
    '    Dim inifopr As New IniOPR
    '    Dim strtemp As String
    '    Dim paranum As Integer

    '    strtemp = inifopr.GetStrFromINI(表信息段名, 表信息键名_参数个数, "0".Length.ToString, iniffn) '获取参数个数
    '    Try
    '        paranum = CInt(strtemp)
    '    Catch ex As Exception
    '        resultinf = "ini文件【" & iniffn & "】下的段名【" & 表信息段名 & "】的【" & 表信息键名_参数个数 & "】信息异常!!"
    '        inifopr.Dispose()
    '        Exit Function
    '    End Try

    '    If paranum <= 0 Then
    '        resultinf = "ini文件【" & iniffn & "】下的段名【" & 表信息段名 & "】的【" & 表信息键名_参数个数 & "】信息异常!!"
    '        inifopr.Dispose()
    '        Exit Function
    '    End If


    '    Dim para_struct(paranum - 1) As IniParaStruct
    '    For n As Integer = 0 To paranum - 1 Step 1
    '        para_struct(n).ParaDefaultValue = "" '默认值空
    '        strtemp = inifopr.GetStrFromINI(参数属性关键字类型串(参数属性关键字类型.参数名), n.ToString, "", iniffn)
    '        para_struct(n).ParaName = strtemp
    '        para_struct(n).ParaValue = inifopr.GetStrFromINI(参数属性关键字类型串(参数属性关键字类型.参数值), strtemp, "", iniffn)
    '        para_struct(n).ParaRange = inifopr.GetStrFromINI(参数属性关键字类型串(参数属性关键字类型.值范围), strtemp, "", iniffn)
    '        strtemp = inifopr.GetStrFromINI(参数属性关键字类型串(参数属性关键字类型.值类型), strtemp, "", iniffn) '获取到值类型
    '        For m As Integer = 0 To 参数值类型关键字类型串.Length - 1 Step 1
    '            '转换值类型属性
    '            If StrComp(strtemp, 参数值类型关键字类型串(m), CompareMethod.Text) = 0 Then
    '                para_struct(n).ParaType = m
    '                Exit For
    '            End If
    '        Next
    '    Next

    '    inifopr.Dispose()
    '    resultinf = "OK"
    '    GetParaAttributeFromIni = para_struct
    'End Function


    ''' <summary>
    ''' 判断是否为参数设置应答的Json串
    ''' </summary>
    ''' <param name="strtemp"></param>
    ''' <returns>小于0:不是   0:是，但表名不一样   大于0:是</returns>
    Public Function JsonSetParaAckStrProcess(ByVal strtemp As String) As Integer
        Dim result As Boolean
        Dim tname As String = ""
        Dim ackparainf() As SetJsonPara = IsAndProcessParaSetAckJsonFormat(strtemp, tname, result)

        Dim msgstr As String = ""

        If result = True Then

            If StrComp(tname, 参数表信息.ListName, CompareMethod.Text) = 0 Then
                '表名一样
                If ackparainf.Length = 1 And StrComp(ackparainf(0).ParaName, "", CompareMethod.Text) = 0 And StrComp(ackparainf(0).ParaValue, "", CompareMethod.Text) = 0 Then
                    '应答设置成功
                    'MsgBox("strtemp = " & strtemp & vbCrLf & vbCrLf & vbCrLf & "Json设置参数串 = " & Json设置参数串)

                    Dim setparainf() As SetJsonPara = IsAndProcessParaSetAckJsonFormat(Json设置参数串, tname, result)

                    'MsgBox("setparainf:")
                    'MsgBox(setparainf.Length)

                    '更新 参数表信息 暂存内容
                    For m As Integer = 0 To setparainf.Length - 1 Step 1
                        For n As Integer = 0 To 参数表信息.ParaTable.Length - 1 Step 1
                            If StrComp(参数表信息.ParaTable(n).ParaName(PLID), setparainf(m).ParaName, CompareMethod.Text) = 0 Then
                                '找到相同参数名
                                参数表信息.ParaTable(n).ParaValue = setparainf(m).ParaValue
                                Exit For
                            End If
                        Next
                    Next
                    'MsgBox("设置成功")
                    RaiseEvent WriteOKEvent(ConfigStructInf.Tabel_Name)
                Else
                    For m As Integer = 0 To ackparainf.Length - 1 Step 1
                        For n As Integer = 0 To newdatagridview.Rows.Count - 1 Step 1
                            If StrComp(newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaName, n).Value, ackparainf(m).ParaName, CompareMethod.Text) = 0 Then
                                '找到相同参数名
                                newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, n).Value = ackparainf(m).ParaValue '写入错误信息
                                '变成红字
                                newdatagridview.Rows(n).Cells(ParaTabPage_Base.参数属性关键字类型.ParaValue).Style.ForeColor = System.Drawing.Color.Red
                                Exit For
                            End If
                        Next
                    Next
                    RaiseEvent WriteFailEvent(ConfigStructInf.Tabel_Name)
                    msgstr = "设置出错，详见红字说明！！"
                    msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数应答处理结果1)
                    MsgBox(msgstr)
                End If
                JsonSetParaAckStrProcess = 1
            Else
                '表名不一样
                JsonSetParaAckStrProcess = 0
            End If

        Else
            msgstr = "非法应答Json串！！"
            msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.设置参数应答处理结果2)
            MsgBox(msgstr)
            JsonSetParaAckStrProcess = -1
        End If

        Json设置参数串 = ""
    End Function

    ''' <summary>
    ''' 获取当前参数表的表名
    ''' </summary>
    ''' <returns>返回当前参数表的表名</returns>
    ''' <remarks></remarks>
    Public Function GetTableName() As String
        GetTableName = ConfigStructInf.Tabel_Name
    End Function

    ''' <summary>
    ''' 修改状态信息
    ''' </summary>
    ''' <param name="statusinf">状态信息</param>
    ''' <remarks>无</remarks>
    Public Sub ModifyStatusINF(ByVal statusinf As String)
        If value_toolstripstatuslabel IsNot Nothing Then
            value_toolstripstatuslabel.Text = statusinf
        End If
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------

    Private Sub 加载按键Click事件(ByVal sender As Object, ByVal e As EventArgs)
        If newdatagridview IsNot Nothing Then
            newdatagridview.EndEdit()
        End If

        Dim goflag As Boolean = False

        RaiseEvent ReadEvent(ConfigStructInf.Tabel_Name, goflag)
        If goflag = True Then
            value_toolstripstatuslabel.Text = "读取参数中..."
            value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.加载按键结果1)
        End If
    End Sub

    Private Sub 保存按键Click事件(ByVal sender As Object, ByVal e As EventArgs)
        Dim goflag As Boolean = False
        Dim msgstr As String = ""
        If newdatagridview IsNot Nothing Then
            newdatagridview.EndEdit()
        End If

        RaiseEvent WriteEvent(ConfigStructInf.Tabel_Name, goflag)

        If goflag = False Then
            '不继续，可能其他事情未完成
            Exit Sub
        End If

        Json设置参数串 = ""
        '
        If newdatagridview Is Nothing Then
            msgstr = "参数结构异常---参数表不存在!!"
            msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果1)
            MsgBox(msgstr)
            Exit Sub
        End If
        If 参数表信息.ParaTable.Length <> newdatagridview.Rows.Count Then
            msgstr = "参数结构异常---个数不一样!!"
            msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果2)
            MsgBox(msgstr)
            Exit Sub
        End If
        If newdatagridview.Rows.Count <= 0 Then
            msgstr = "参数结构异常---参数表无参数!!"
            msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果3)
            MsgBox(msgstr)
            Exit Sub
        End If

        '检查各个参数
        Dim modifyflag(newdatagridview.Rows.Count - 1) As Boolean
        Dim keynamearray(newdatagridview.Rows.Count - 1) As String
        'Dim para As ParaAttribute
        Dim ps As ParaTabPage_Base.IniParaStruct = Nothing
        Dim strtemp As String = ""
        Dim modifynum As Integer = 0
        For rn As Integer = 0 To newdatagridview.Rows.Count - 1 Step 1
            modifyflag(rn) = False
            keynamearray(rn) = ""
            If StrComp(参数表信息.ParaTable(rn).ParaName(PLID), newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaName, rn).Value, CompareMethod.Text) <> 0 Then
                '参数名不一样
                msgstr = "参数结构异常---参数名顺序异常!!"
                msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果4)
                MsgBox(msgstr)
                Exit Sub
            ElseIf StrComp(参数表信息.ParaTable(rn).ParaValue, newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, rn).Value, CompareMethod.Text) <> 0 Then
                '参数值不一样----发生过修改
                If StrComp(参数表信息.ParaTable(rn).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.CommandKey), CompareMethod.Text) <> 0 Then
                    '不是指令按键
                    keynamearray(rn) = 参数表信息.ParaTable(rn).ParaValueCode
                    modifyflag(rn) = True
                    modifynum += 1

                    ReDim ps.ParaName(LanguageIdOPR.LanguID.End_Nothing - 1) '------------------------------------------------------------------------------------------------------------------------------------------
                    ps.ParaName(PLID) = newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaName, rn).Value
                    ps.ParaValue = newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, rn).Value
                    For m As Integer = 0 To 参数值类型关键字类型串.Length - 1 Step 1
                        If StrComp(参数表信息.ParaTable(rn).ValueType, 参数值类型关键字类型串(m), CompareMethod.Text) = 0 Then
                            ps.ParaType = m
                            Exit For
                        End If
                    Next
                    ReDim ps.ParaRange(LanguageIdOPR.LanguID.End_Nothing - 1)
                    ps.ParaRange(PLID).ParaRange = 参数表信息.ParaTable(rn).ValueRange
                    'ps.ParaRange = ""
                    'If 参数表信息.ParaTable(rn).ValueRange IsNot Nothing Then
                    '    For m As Integer = 0 To 参数表信息.ParaTable(rn).ValueRange.Length - 1 Step 1
                    '        If m > 0 Then
                    '            ps.ParaRange &= ","
                    '        End If
                    '        ps.ParaRange &= 参数表信息.ParaTable(rn).ValueRange(m)
                    '    Next
                    'End If
                    strtemp = ParaBaseObj.ParameterValidityVerification(ps)
                    If StrComp(strtemp, "OK", CompareMethod.Text) <> 0 Then
                        MsgBox(strtemp)
                        Exit Sub
                    End If



                End If
            End If
        Next

        If modifynum <= 0 Then
            value_toolstripstatuslabel.Text = "参数保存成功!!"
            value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果5)
            RaiseEvent WriteOKEvent(ConfigStructInf.Tabel_Name)
            'MsgBox("参数未改变!!")
            Exit Sub
        End If

        value_toolstripstatuslabel.Text = "参数保存中..."
        value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果6)

        '参数值检查合格
        If 参数表信息.ListType = 参数表类型.Ini Then
            '是ini
            '保存到IniFullFileName
            Dim inifopr As New IniOPR
            Dim keynamestr As String = ""
            Dim writeresult As Integer
            For n As Integer = 0 To newdatagridview.Rows.Count - 1 Step 1
                If modifyflag(n) = True Then

                    keynamestr = keynamearray(n) 'newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaName, n).Value
                    strtemp = newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, n).Value
                    If StrComp(参数表信息.ParaTable(n).ValueType, ParaTabPage_Base.参数值类型关键字类型.SeleContent.ToString, CompareMethod.Text) = 0 Then
                        '是选择型参数
                        Dim si As Integer = Array.IndexOf(参数表信息.ParaTable(n).ValueRange, strtemp)
                        strtemp = si.ToString
                    End If
                    writeresult = inifopr.WriteStrINI(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue), keynamestr, strtemp, IniFullFileName)

                    If writeresult = 0 Then
                        msgstr = "参数【" & newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaName, n).Value & "】保存失败！！"
                        msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果7)
                        value_toolstripstatuslabel.Text = msgstr
                        MsgBox(msgstr)
                        Exit Sub
                    Else
                        '修改缓存 参数表信息
                        参数表信息.ParaTable(n).ParaValue = newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, n).Value
                    End If
                End If
            Next
            inifopr.Dispose()

            value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果5)
            RaiseEvent WriteOKEvent(ConfigStructInf.Tabel_Name)

        ElseIf 参数表信息.ListType = 参数表类型.Json Then
            '是Json
            Dim setpara As SetJsonPara
            Dim stuList As List(Of SetJsonPara) = New List(Of SetJsonPara)
            For n As Integer = 0 To newdatagridview.Rows.Count - 1 Step 1
                If modifyflag(n) = True Then
                    setpara.ParaName = newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaName, n).Value
                    setpara.ParaValue = newdatagridview.Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, n).Value
                    If StrComp(setpara.ParaValue, "", CompareMethod.Text) = 0 Then '如果此处不判断，当获取到的值为空，会下发null关键字
                        '此处是为了格式一致，空的，统一用两个紧邻的双引号
                        setpara.ParaValue = ""
                    End If
                    setpara.AddInfo = 参数表信息.ParaTable(n).AddInfo
                    stuList.Add(setpara)
                End If
            Next
            Dim jsonencode As New JsonOPR
            Dim jsonstr As String = jsonencode.Encoder(stuList)
            If StrComp(jsonstr, "", CompareMethod.Text) = 0 Then
                jsonencode.Dispose()
                msgstr = "生成Json设置字符串失败!!"
                msgstr = ParaLangInfoOjb.GetString(ParaLanguage.LII.保存按键结果8)
                value_toolstripstatuslabel.Text = msgstr
                MsgBox(msgstr)
                Exit Sub
            End If
            jsonencode.Dispose()

            jsonstr = "{""0"":{""" & 参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName) & """:""" & ConfigStructInf.Tabel_Name & """," &
                      """" & 参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent) & """:" & jsonstr & "}}"
            Json设置参数串 = jsonstr '暂存于Json设置参数串，用于对比设置结果

            'MsgBox(Json设置参数串)

            RaiseEvent GenarateSetParaJsonEvent(ConfigStructInf.Tabel_Name, jsonstr)

        End If

    End Sub

    Private Sub 恢复按键Click事件(ByVal sender As Object, ByVal e As EventArgs)
        If newdatagridview IsNot Nothing Then
            newdatagridview.EndEdit()
        End If

        If MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.恢复按键结果1), vbYesNo, ParaLangInfoOjb.GetString(ParaLanguage.LII.恢复按键结果2)) = MsgBoxResult.Yes Then
            If 参数表信息.ListType = 参数表类型.Ini Then
                value_toolstripstatuslabel.Text = "参数恢复出厂值中..."
                value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.恢复按键结果3)
                RaiseEvent DefaultEvent(ConfigStructInf.Tabel_Name)
            Else
                Dim goflag As Boolean = False
                Dim jstr As String = "{""0"":{""" & 参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName) & """:""" & ConfigStructInf.Tabel_Name & """}}"
                RaiseEvent GenarateDefaultParaJsonEvent(ConfigStructInf.Tabel_Name, jstr, goflag)
                If goflag = True Then
                    value_toolstripstatuslabel.Text = "参数恢复出厂值中..."
                    value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.恢复按键结果3)
                End If
            End If
        End If
    End Sub


    '--------------------------------------------------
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

    ' ''' <summary>
    ' ''' 判断并处理参数请求应答格式的Json对象
    ' ''' </summary>
    ' ''' <param name="obj">待处理Json对象</param>
    ' ''' <param name="result">处理结果 True:表示是参数表 False:表示不是参数表</param>
    ' ''' <returns>返回N张参数表</returns>
    'Private Function IsAndProcessParaJsonFormat(ByVal obj As Object, ByRef result As Boolean) As ParaList()
    '    'Dim result As Boolean = False
    '    Dim endflag As Boolean '结束处理标志
    '    Dim tNum As Integer = 0
    '    Dim tPanum As Integer = 0
    '    Dim tStr As String = ""

    '    result = False
    '    Dim rtParaList(0) As ParaList '预设置1张表


    '    Try
    '        'MsgBox("1")
    '        tNum = obj.count
    '        MsgBox("表数：" & tNum.ToString)
    '        'MsgBox("2")
    '        If tNum > 0 Then
    '            ReDim rtParaList(tNum - 1) '表数重定义
    '            For n As Integer = 0 To tNum - 1 Step 1
    '                endflag = True
    '                'MsgBox("2.5")
    '                tStr = obj(n.ToString).ToString
    '                'MsgBox("3")
    '                rtParaList(n).ListName = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName)).ToString
    '                MsgBox("表名：" & rtParaList(n).ListName)
    '                'MsgBox("4")
    '                tStr = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).ToString
    '                'MsgBox("5")
    '                tPanum = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).count
    '                MsgBox("表内容：" & tPanum.ToString)
    '                'MsgBox("6")
    '                If tPanum > 0 Then
    '                    ReDim rtParaList(n).ParaTable(tPanum - 1)
    '                    For m As Integer = 0 To tPanum - 1 Step 1
    '                        If obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m).count = 参数属性关键字类型串.Length Then
    '                            'MsgBox("7")
    '                            ReDim rtParaList(n).ParaTable(m).ParaName(ParaLanguage.LanguID.End_Nothing - 1)
    '                            rtParaList(n).ParaTable(m).ParaName(PLID) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName)).ToString
    '                            'MsgBox("8")
    '                            rtParaList(n).ParaTable(m).ParaValue = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue)).ToString
    '                            'MsgBox("9")
    '                            rtParaList(n).ParaTable(m).ValueType = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaType)).ToString
    '                            'MsgBox("10")
    '                            '此处根据值类型 来 填入值范围信息
    '                            If StrComp(rtParaList(n).ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.SeleContent), CompareMethod.Text) = 0 Then
    '                                '选择内容
    '                                Dim arrtemp As New ArrayList
    '                                arrtemp.Clear()
    '                                For j As Integer = 0 To Integer.MaxValue - 1 Step 1
    '                                    Try
    '                                        arrtemp.Add(obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.S) & j.ToString).ToString)
    '                                    Catch ex As Exception
    '                                        Exit For '退出本级循环
    '                                    End Try
    '                                Next
    '                                'MsgBox(arrtemp.Count.ToString)
    '                                If arrtemp.Count <= 0 Then
    '                                    ReDim rtParaList(n).ParaTable(m).ValueRange(0)
    '                                Else
    '                                    ReDim rtParaList(n).ParaTable(m).ValueRange(arrtemp.Count - 1)
    '                                    For ii As Integer = 0 To arrtemp.Count - 1 Step 1
    '                                        rtParaList(n).ParaTable(m).ValueRange(ii) = arrtemp(ii)
    '                                    Next
    '                                End If
    '                            ElseIf ((StrComp(rtParaList(n).ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputContent), CompareMethod.Text) = 0) Or
    '                                    (StrComp(rtParaList(n).ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputNumber), CompareMethod.Text) = 0)) Then
    '                                '输入内容 或 输入数值---排列顺序：Min、Max
    '                                ReDim rtParaList(n).ParaTable(m).ValueRange(1) '该类型下，范围有2个值
    '                                rtParaList(n).ParaTable(m).ValueRange(0) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Min)).ToString
    '                                rtParaList(n).ParaTable(m).ValueRange(1) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Max)).ToString
    '                            ElseIf (StrComp(rtParaList(n).ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputIP), CompareMethod.Text) = 0) Then
    '                                '输入IP
    '                                Dim strtemp As String
    '                                strtemp = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).ToString()
    '                                If StrComp(strtemp, "", CompareMethod.Text) = 0 Then
    '                                    '无内容
    '                                    ReDim rtParaList(n).ParaTable(m).ValueRange(0)
    '                                    rtParaList(n).ParaTable(m).ValueRange(0) = strtemp
    '                                Else
    '                                    '有内容
    '                                    ReDim rtParaList(n).ParaTable(m).ValueRange(1) '该类型下，范围有2个值
    '                                    rtParaList(n).ParaTable(m).ValueRange(0) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Min)).ToString
    '                                    rtParaList(n).ParaTable(m).ValueRange(1) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Max)).ToString
    '                                End If
    '                            Else
    '                                '只读模式 或 输入MAC 或 指令按键 或 其他
    '                                ReDim rtParaList(n).ParaTable(m).ValueRange(0) '只读 或 其他，默认只有一个值
    '                                rtParaList(n).ParaTable(m).ValueRange(0) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).ToString
    '                            End If
    '                            'MsgBox("11")
    '                            rtParaList(n).ParaTable(m).AddInfo = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.AddInfo)).ToString
    '                            'MsgBox("12")
    '                            endflag = False
    '                            '只要有一张表是合法的，就是合法的
    '                            result = True
    '                        Else
    '                            '个数不一样,非法
    '                            'MsgBox("13")
    '                            Exit For
    '                        End If
    '                    Next

    '                    'MsgBox("14")
    '                End If
    '                'MsgBox("15")
    '                If endflag = True Then
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '    Catch ex As Exception
    '        'MsgBox("16")
    '    End Try

    '    If value_toolstripstatuslabel IsNot Nothing Then
    '        value_toolstripstatuslabel.Text = "参数读取失败！！"
    '        value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.Json格式识别结果1)
    '    End If
    '    IsAndProcessParaJsonFormat = Nothing
    '    If result = True Then
    '        If value_toolstripstatuslabel IsNot Nothing Then
    '            value_toolstripstatuslabel.Text = "参数读取成功！！"
    '            value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.Json格式识别结果2)
    '        End If
    '        IsAndProcessParaJsonFormat = rtParaList
    '    End If
    'End Function

    ''' <summary>
    ''' 判断并处理参数请求应答格式的Json对象
    ''' </summary>
    ''' <param name="obj">待处理Json对象</param>
    ''' <param name="result">处理结果 True:表示是参数表 False:表示不是参数表</param>
    ''' <param name="ti">待获取第几张表</param>
    ''' <returns>返回1张参数表</returns>
    Private Function IsAndProcessParaJsonFormat(ByVal obj As Object, ByRef result As Boolean, ByVal ti As Integer) As ParaList
        'Dim endflag As Boolean '结束处理标志
        Dim tNum As Integer = 0
        Dim tPanum As Integer = 0
        Dim tStr As String = ""

        result = False

        Dim rtParaList As ParaList = Nothing '预设置1张表

        Try
            'MsgBox("1")
            tNum = obj.count
            'MsgBox("表数：" & tNum.ToString)
            'MsgBox("2")
            If tNum > 0 Then

                If ti >= tNum Then
                    '越界了
                    result = False
                    IsAndProcessParaJsonFormat = Nothing
                    Exit Function
                End If

                'ReDim rtParaList(tNum - 1) '表数重定义
                'For n As Integer = 0 To tNum - 1 Step 1
                Dim n As Integer = ti '获取第ti张表
                'MsgBox("获取第" & n.ToString & "表")
                'endflag = True
                'MsgBox("2.5")
                tStr = obj(n.ToString).ToString
                'MsgBox("3")
                rtParaList.ListName = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName)).ToString
                'MsgBox("表名：" & rtParaList.ListName)
                'MsgBox("4")
                tStr = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).ToString
                'MsgBox("5")
                tPanum = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).count
                'MsgBox("表内容：" & tPanum.ToString)
                'MsgBox("6")
                If tPanum > 0 Then
                    ReDim rtParaList.ParaTable(tPanum - 1)
                    For m As Integer = 0 To tPanum - 1 Step 1
                        If obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m).count = 参数属性关键字类型串.Length Then
                            'MsgBox("7")
                            ReDim rtParaList.ParaTable(m).ParaName(LanguageIdOPR.LanguID.End_Nothing - 1)
                            rtParaList.ParaTable(m).ParaName(PLID) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName)).ToString
                            'MsgBox("8")
                            rtParaList.ParaTable(m).ParaValue = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue)).ToString
                            'MsgBox("9")
                            rtParaList.ParaTable(m).ValueType = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaType)).ToString
                            'MsgBox("10")
                            '此处根据值类型 来 填入值范围信息
                            If StrComp(rtParaList.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.SeleContent), CompareMethod.Text) = 0 Then
                                '选择内容
                                Dim arrtemp As New ArrayList
                                arrtemp.Clear()
                                For j As Integer = 0 To Integer.MaxValue - 1 Step 1
                                    Try
                                        arrtemp.Add(obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.S) & j.ToString).ToString)
                                    Catch ex As Exception
                                        Exit For '退出本级循环
                                    End Try
                                Next
                                'MsgBox(arrtemp.Count.ToString)
                                If arrtemp.Count <= 0 Then
                                    ReDim rtParaList.ParaTable(m).ValueRange(0)
                                Else
                                    ReDim rtParaList.ParaTable(m).ValueRange(arrtemp.Count - 1)
                                    For ii As Integer = 0 To arrtemp.Count - 1 Step 1
                                        rtParaList.ParaTable(m).ValueRange(ii) = arrtemp(ii)
                                    Next
                                End If
                            ElseIf ((StrComp(rtParaList.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputContent), CompareMethod.Text) = 0) Or
                                    (StrComp(rtParaList.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputNumber), CompareMethod.Text) = 0)) Then
                                '输入内容 或 输入数值---排列顺序：Min、Max
                                ReDim rtParaList.ParaTable(m).ValueRange(1) '该类型下，范围有2个值
                                rtParaList.ParaTable(m).ValueRange(0) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Min)).ToString
                                rtParaList.ParaTable(m).ValueRange(1) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Max)).ToString
                            ElseIf (StrComp(rtParaList.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputIP), CompareMethod.Text) = 0) Then
                                '输入IP
                                Dim strtemp As String
                                strtemp = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).ToString()
                                If StrComp(strtemp, "", CompareMethod.Text) = 0 Then
                                    '无内容
                                    ReDim rtParaList.ParaTable(m).ValueRange(0)
                                    rtParaList.ParaTable(m).ValueRange(0) = strtemp
                                Else
                                    '有内容
                                    ReDim rtParaList.ParaTable(m).ValueRange(1) '该类型下，范围有2个值
                                    rtParaList.ParaTable(m).ValueRange(0) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Min)).ToString
                                    rtParaList.ParaTable(m).ValueRange(1) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).item(0)(参数值范围关键字类型串(ParaTabPage_Base.参数值范围关键字类型.Max)).ToString
                                End If
                            Else
                                '只读模式 或 输入MAC 或 指令按键 或 其他
                                ReDim rtParaList.ParaTable(m).ValueRange(0) '只读 或 其他，默认只有一个值
                                rtParaList.ParaTable(m).ValueRange(0) = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaRange)).ToString
                            End If
                            'MsgBox("11")
                            rtParaList.ParaTable(m).AddInfo = obj(n.ToString)(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.AddInfo)).ToString
                            'MsgBox("12")
                            'endflag = False
                            '只要有一张表是合法的，就是合法的
                            result = True
                        Else
                            '个数不一样,非法
                            'MsgBox("13")
                            Exit For
                        End If
                    Next

                    'MsgBox("14")
                End If
                'MsgBox("15")
                'If endflag = True Then
                '    Exit For
                'End If
                'Next
            End If
        Catch ex As Exception
            'MsgBox("16")
        End Try

        If value_toolstripstatuslabel IsNot Nothing Then
            value_toolstripstatuslabel.Text = "参数读取失败！！"
            value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.Json格式识别结果1)
        End If
        IsAndProcessParaJsonFormat = Nothing
        If result = True Then
            If value_toolstripstatuslabel IsNot Nothing Then
                value_toolstripstatuslabel.Text = "参数读取成功！！"
                value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.Json格式识别结果2)
            End If
            IsAndProcessParaJsonFormat = rtParaList
        End If
    End Function

    ''' <summary>
    ''' 判断是否为参数设置的应答Json串
    ''' </summary>
    ''' <param name="strtemp">待解码的Json串</param>
    ''' <param name="tname">返回表名</param>
    ''' <param name="result">返回True:是参数设置应答包 False:不是参数设置应答包</param>
    ''' <returns></returns>
    Private Function IsAndProcessParaSetAckJsonFormat(ByVal strtemp As String, ByRef tname As String, ByRef result As Boolean) As SetJsonPara()
        'Dim errf As Boolean = False
        Dim tPanum As Integer
        Dim tStr As String
        Dim jsondecode As New JsonOPR
        Dim obj As Object = jsondecode.Decoder(strtemp)
        jsondecode.Dispose()
        result = False
        tname = ""

        Try
            'MsgBox("1")
            If obj.count <> 1 Then
                IsAndProcessParaSetAckJsonFormat = Nothing
                Exit Function
            End If
            'MsgBox("2")
            tname = obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabName)).ToString
            'MsgBox("3")
            tStr = obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).ToString
            'MsgBox("4")
            tPanum = obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).count
            'MsgBox("5")
            If tPanum <= 0 Then
                IsAndProcessParaSetAckJsonFormat = Nothing
                Exit Function
            End If
            'MsgBox("0")
            Dim errpara(tPanum - 1) As SetJsonPara
            'MsgBox("1")
            For m As Integer = 0 To tPanum - 1 Step 1
                'MsgBox("2")
                If obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m).count <> (参数属性关键字类型串.Length - 2) Then
                    IsAndProcessParaSetAckJsonFormat = Nothing
                    Exit Function
                End If
                'MsgBox("6")
                errpara(m).ParaName = obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaName)).ToString
                'MsgBox("7")
                errpara(m).ParaValue = obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.ParaValue)).ToString
                'MsgBox("8")
                errpara(m).AddInfo = obj("0")(参数表关键字类型串(ParaTabPage_Base.参数表关键字类型.TabContent)).item(m)(参数属性关键字类型串(ParaTabPage_Base.参数属性关键字类型.AddInfo)).ToString
                'MsgBox("9")
            Next
            'MsgBox("10")
            result = True
            IsAndProcessParaSetAckJsonFormat = errpara

            If value_toolstripstatuslabel IsNot Nothing Then
                value_toolstripstatuslabel.Text = "参数设置完成！！"
                value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.Json格式识别结果3)
            End If


        Catch ex As Exception
            'MsgBox("11")
            IsAndProcessParaSetAckJsonFormat = Nothing
            Exit Function
        End Try

    End Function

    ''' <summary>
    ''' 往生成的空白TabPage页填充内容
    ''' </summary>
    ''' <param name="paratab"></param>
    ''' <param name="csi"></param>
    ''' <returns></returns>
    Private Function FillDataToTabPage(ByVal paratab As ParaList, ByVal csi As ParaTabPage_Base.KeyInfConfig) As System.Windows.Forms.TabPage
        FillDataToTabPage = GenerateFreeParaTabPage(csi) '生成一个空的参数TabPage页

        '判断是否屏蔽三个功能按键，如果全是指令按键的话
        Dim pbf As Boolean = True '屏蔽标志


        '提取参数
        For m As Integer = 0 To paratab.ParaTable.Length - 1 Step 1
            '提取各参数
            With newdatagridview
                .Rows.Add()
                '处理参数名单元格

                'MsgBox(paratab.ParaTable(m).ParaName)

                .Item(ParaTabPage_Base.参数属性关键字类型.ParaName, .Rows.Count - 1).Value = paratab.ParaTable(m).ParaName(PLID)
                .Item(ParaTabPage_Base.参数属性关键字类型.ParaName, .Rows.Count - 1).ReadOnly = True
                'MsgBox("1")
                '处理参数值单元格
                If StrComp(paratab.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputContent), CompareMethod.Text) = 0 Or
                   StrComp(paratab.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputIP), CompareMethod.Text) = 0 Or
                   StrComp(paratab.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputMAC), CompareMethod.Text) = 0 Or
                   StrComp(paratab.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.InputNumber), CompareMethod.Text) = 0 Then
                    '输入内容 或 输入数值
                    'MsgBox("2")
                    pbf = False
                    .Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, .Rows.Count - 1).ReadOnly = False
                    .Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, .Rows.Count - 1).Value = paratab.ParaTable(m).ParaValue
                ElseIf StrComp(paratab.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.SeleContent), CompareMethod.Text) = 0 Then
                    '选择内容
                    pbf = False
                    .Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, .Rows.Count - 1).ReadOnly = False
                    Dim jgstr(paratab.ParaTable(m).ValueRange.Length - 1) As String
                    For jg As Integer = 0 To paratab.ParaTable(m).ValueRange.Length - 1 Step 1
                        jgstr(jg) = paratab.ParaTable(m).ValueRange(jg) '提取选择项到jgstr
                    Next
                    'MsgBox("32")
                    Dim cbCell As New System.Windows.Forms.DataGridViewComboBoxCell
                    cbCell.DataSource = jgstr
                    cbCell.Value = paratab.ParaTable(m).ParaValue
                    cbCell.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing
                    'MsgBox("33")
                    .Rows(m).Cells(ParaTabPage_Base.参数属性关键字类型.ParaValue) = cbCell
                    'MsgBox("34")
                ElseIf StrComp(paratab.ParaTable(m).ValueType, 参数值类型关键字类型串(ParaTabPage_Base.参数值类型关键字类型.CommandKey), CompareMethod.Text) = 0 Then
                    '指令按键
                    .Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, .Rows.Count - 1).ReadOnly = False
                    Dim keyCell As New System.Windows.Forms.DataGridViewButtonCell
                    keyCell.Value = paratab.ParaTable(m).ParaName(PLID) '"执行"
                    .Rows(m).Cells(ParaTabPage_Base.参数属性关键字类型.ParaValue) = keyCell
                    'MsgBox("添加指令按键了")
                Else
                    'MsgBox("4")
                    pbf = False
                    .Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, .Rows.Count - 1).ReadOnly = True
                    .Item(ParaTabPage_Base.参数属性关键字类型.ParaValue, .Rows.Count - 1).Value = paratab.ParaTable(m).ParaValue
                End If
                'MsgBox("5")
            End With
        Next

        If pbf = True Then
            '屏蔽三个功能按键
            If reload_toolstripbutton IsNot Nothing Then
                reload_toolstripbutton.Visible = False
            End If
            If save_toolstripbutton IsNot Nothing Then
                save_toolstripbutton.Visible = False
            End If
            If default_toolstripbutton IsNot Nothing Then
                default_toolstripbutton.Visible = False
            End If
        Else
            '显示三个功能按键
            If reload_toolstripbutton IsNot Nothing Then
                reload_toolstripbutton.Visible = True
            End If
            If save_toolstripbutton IsNot Nothing Then
                save_toolstripbutton.Visible = True
            End If
            If default_toolstripbutton IsNot Nothing Then
                default_toolstripbutton.Visible = True
            End If
        End If
        'MsgBox("6")
    End Function

    ''' <summary>
    ''' 生成空白TabPage页
    ''' </summary>
    ''' <param name="csi"></param>
    ''' <returns></returns>
    Private Function GenerateFreeParaTabPage(ByVal csi As ParaTabPage_Base.KeyInfConfig) As System.Windows.Forms.TabPage
        '--------------------- toolstripbutton按键控件 -----------------------------------------------
        reload_toolstripbutton = New System.Windows.Forms.ToolStripButton
        With reload_toolstripbutton
            .Alignment = System.Windows.Forms.ToolStripItemAlignment.Left '左对齐
            .Width = 36
            .Height = 36
            .Text = csi.Key_Read_Name
            Try
                .Image = System.Drawing.Image.FromFile(csi.Key_Read_ImageFFN)
            Catch ex As Exception
            End Try
            AddHandler reload_toolstripbutton.Click, AddressOf 加载按键Click事件 '事件绑定
        End With

        default_toolstripbutton = New System.Windows.Forms.ToolStripButton
        With default_toolstripbutton
            .Alignment = System.Windows.Forms.ToolStripItemAlignment.Left '右对齐
            .Width = 36
            .Height = 36
            .Text = csi.Key_Default_Name
            Try
                .Image = System.Drawing.Image.FromFile(csi.Key_Default_ImageFFN)
            Catch ex As Exception
            End Try
            AddHandler default_toolstripbutton.Click, AddressOf 恢复按键Click事件 '事件绑定
        End With

        save_toolstripbutton = New System.Windows.Forms.ToolStripButton
        With save_toolstripbutton
            .Alignment = System.Windows.Forms.ToolStripItemAlignment.Right '右对齐
            .Width = 36
            .Height = 36
            .Text = csi.Key_Write_Name
            Try
                .Image = System.Drawing.Image.FromFile(csi.Key_Write_ImageFFN)
            Catch ex As Exception
            End Try
            AddHandler save_toolstripbutton.Click, AddressOf 保存按键Click事件 '事件绑定
        End With


        '--------------------- ToolStrip工具栏控件 -----------------------------------------------
        newtoolstrip = New System.Windows.Forms.ToolStrip
        With newtoolstrip
            Dim drawsize As Drawing.Size
            drawsize.Width = 32
            drawsize.Height = 32
            .ImageScalingSize = drawsize
            .Dock = System.Windows.Forms.DockStyle.Top '顶部吸附
            .Items.Add(reload_toolstripbutton)
            .Items.Add(default_toolstripbutton)
            .Items.Add(save_toolstripbutton)
        End With




        '------------------- DGV数据表 ---------------------------------------------
        Dim othopr As New OtherFUN
        newdatagridview = New System.Windows.Forms.DataGridView
        othopr.SetDataGridViewType(newdatagridview)
        othopr.Dispose()
        With newdatagridview
            .Dock = System.Windows.Forms.DockStyle.Fill '在父容器中填充
            .Columns.Clear() '移除所有列
            .Columns.Add(ParaLangInfoOjb.GetString(ParaLanguage.LII.参数名), ParaLangInfoOjb.GetString(ParaLanguage.LII.参数名))
            .Columns.Add(ParaLangInfoOjb.GetString(ParaLanguage.LII.参数值), ParaLangInfoOjb.GetString(ParaLanguage.LII.参数值))
            '添加事件
            AddHandler newdatagridview.RowPostPaint, AddressOf DGV_RowPostPaint事件
            AddHandler newdatagridview.CellMouseClick, AddressOf DGV_CellMouseClick事件
            'AddHandler newdatagridview.CellEnter, AddressOf DGV_CellEnter事件
        End With




        '---------------------------- StripStatus状态栏控件 ----------------------------------------
        name_toolstripstatuslabel = New System.Windows.Forms.ToolStripStatusLabel
        name_toolstripstatuslabel.Text = "状态："
        name_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成空参数表结果1)
        value_toolstripstatuslabel = New System.Windows.Forms.ToolStripStatusLabel
        value_toolstripstatuslabel.Text = "参数读取成功!!"
        value_toolstripstatuslabel.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.生成空参数表结果2)
        statusstrip = New System.Windows.Forms.StatusStrip
        With statusstrip
            .Dock = System.Windows.Forms.DockStyle.Bottom '吸附在下面
            .Items.Add(name_toolstripstatuslabel) '添加控件
            .Items.Add(value_toolstripstatuslabel) '添加控件
        End With


        '------------------- TableLayoutPanel布局器控件 -------------------------------
        newtablayoutpanel = New System.Windows.Forms.TableLayoutPanel
        With newtablayoutpanel
            .ColumnCount = 1 '列数设置为1
            .RowCount = 3 '行数设置为3
            .Dock = System.Windows.Forms.DockStyle.Fill '填充布局
            .RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40)) '第0行高为绝对值，40像素
            .RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100)) '第1行高为百分比，100%剩作的全部占用
            .RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20)) '第2行高为绝对值，20像素
            .Controls.Add(newtoolstrip, 0, 0) '放在第0列第0行
            .Controls.Add(newdatagridview, 0, 1) '放在第0列第1行
            .Controls.Add(statusstrip, 0, 2) '放在第0列第2行
        End With



        '------------------- TabPage控件 -------------------------------
        newtabpage = New System.Windows.Forms.TabPage
        With newtabpage
            .Text = csi.Tabel_Name '设置选项名称
            .Name = csi.Tabel_Name '设置控件名称
            .Controls.Add(newtablayoutpanel) '添加控件
        End With

        GenerateFreeParaTabPage = newtabpage
    End Function



    'Private savecomboxobj As System.Windows.Forms.ComboBox = Nothing
    'Private Sub DGV_CellEnter事件(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
    '    'MsgBox("行：" & e.RowIndex.ToString & "  列：" & e.ColumnIndex.ToString)
    '    '点击 或 按方向键 产生事件，相同的单元格，只触发一次
    '    If savecomboxobj IsNot Nothing Then
    '        RemoveHandler savecomboxobj.SelectedIndexChanged, AddressOf ComboBox_SelectedIndexChanged
    '    End If
    '    savecomboxobj = Nothing

    'End Sub

    'Private Sub DGV_EditingControlShowing事件(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewEditingControlShowingEventArgs)
    '    Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
    '    If LCase(dgv.CurrentCell.GetType.Name) = LCase("DataGridViewComboBoxCell") Then
    '        '为下拉框时----准备改，添加事件关联
    '        'MsgBox("是的")
    '        savecomboxobj = TryCast(e.Control, System.Windows.Forms.ComboBox)
    '        '移除任何已存在的事件关联，防止重复关联
    '        RemoveHandler savecomboxobj.SelectedIndexChanged, AddressOf ComboBox_SelectedIndexChanged
    '        '添加事件的关联
    '        AddHandler savecomboxobj.SelectedIndexChanged, AddressOf ComboBox_SelectedIndexChanged
    '    End If
    'End Sub

    'Private Sub ComboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
    '    '改了---删除事件关联
    '    'MsgBox("改了")
    '    Dim combox As System.Windows.Forms.ComboBox = TryCast(sender, System.Windows.Forms.ComboBox)
    '    RemoveHandler combox.SelectedIndexChanged, AddressOf ComboBox_SelectedIndexChanged
    '    Try
    '        newdatagridview.EndEdit()
    '    Catch ex As Exception
    '    End Try
    'End Sub


    Private Sub DGV_RowPostPaint事件(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs)
        '自动添加行号
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        Dim rectangle As New System.Drawing.Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv.RowHeadersWidth - 4, e.RowBounds.Height)

        System.Windows.Forms.TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
                 dgv.RowHeadersDefaultCellStyle.Font,
                 rectangle,
                 dgv.RowHeadersDefaultCellStyle.ForeColor, System.Windows.Forms.TextFormatFlags.VerticalCenter Or System.Windows.Forms.TextFormatFlags.Right)

    End Sub

    Private Sub DGV_CellMouseClick事件(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs)
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)
        If LCase(dgv.CurrentCell.GetType.Name) = LCase("DataGridViewButtonCell") Then
            '此处也就是单击该按键单元格后的执行入口，可以通过e.RowIndex和e.ColIndex来判断按键单元格所处的位置来执行不同的代码

            Dim sd() As Byte = ParaBaseObj.ZhuanYi_StringToByte(参数表信息.ParaTable(e.RowIndex).ParaValue)
            If sd IsNot Nothing Then
                RaiseEvent CmdKeyEvent(参数表信息.ListName, sd, sd.Length)
            End If

        End If
    End Sub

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

        '参数表关键字类型串初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(ParaTabPage_Base.参数表关键字类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            参数表关键字类型串(n) = arrtemp(n)
        Next

        '参数属性关键字类型串初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(ParaTabPage_Base.参数属性关键字类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            参数属性关键字类型串(n) = arrtemp(n)
        Next

        '参数值范围关键字类型串初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(ParaTabPage_Base.参数值范围关键字类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            参数值范围关键字类型串(n) = arrtemp(n)
        Next

        ''参数表类型串初始化
        'arrtemp.Clear()
        'For Each en As String In System.Enum.GetNames(GetType(参数表类型))
        '    arrtemp.Add(en)
        'Next
        'For n As Integer = 0 To arrtemp.Count - 2 Step 1
        '    参数表类型串(n) = arrtemp(n)
        'Next

    End Sub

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

    ' ''' <summary>
    ' ''' 将字符串中的首个字符进行处理，如果不是转义符/，则直接按936编码转为数组
    ' ''' 如果是转义符，则按/xhh进行转义(注：只识别x后的2个十六进制字符)
    ' ''' </summary>
    ' ''' <param name="strt">输入:待处理字符串 输出:剩字未处理字符串</param>
    ' ''' <returns>字节数组(Nothing:表示处理失败 非Nothing:表示处理成功)</returns>
    ' ''' <remarks></remarks>
    'Private Function FirstStrZhuanYi(ByRef strt As String) As Byte()
    '    FirstStrZhuanYi = Nothing

    '    If StrComp(strt, "", CompareMethod.Text) = 0 Then
    '        Exit Function
    '    End If

    '    Dim fstr As String = Mid(strt, 1, 1)
    '    If StrComp(fstr, "/", CompareMethod.Text) <> 0 Then
    '        '不是转义符
    '        Dim rd() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(fstr)
    '        strt = Mid(strt, 2, strt.Length - 1)
    '        FirstStrZhuanYi = rd
    '        Exit Function
    '    Else
    '        '是转义符
    '        'MsgBox(strt)
    '        If strt.Length = 1 Then
    '            '只有一个转义符----非法
    '            Exit Function
    '        End If

    '        '获取待转义字符
    '        fstr = Mid(strt, 2, 1) '获取待转义字符

    '        '无比对上---判断是否为x开始的2位十六进制
    '        If StrComp(fstr, "x", CompareMethod.Text) = 0 Then
    '            '是十六进制的转义
    '            If strt.Length < 4 Then
    '                '字符串个数不够--非法
    '                Exit Function
    '            End If

    '            fstr = "&H" & Mid(strt, 3, 2)
    '            'MsgBox(fstr)
    '            Try
    '                Dim rd() As Byte = {CByte(fstr)}
    '                '剩下字符串
    '                If strt.Length = 4 Then
    '                    '无剩下字符串
    '                    strt = ""
    '                Else
    '                    '还有剩下字符串
    '                    strt = Mid(strt, 5, strt.Length - 4)
    '                End If
    '                FirstStrZhuanYi = rd

    '            Catch ex As Exception
    '            End Try
    '            Exit Function
    '        End If
    '    End If
    'End Function

    ' ''' <summary>
    ' ''' 字符串 转 ANSI的936编码(支持含有中文)
    ' ''' </summary>
    ' ''' <param name="str">>待转字符串</param>
    ' ''' <returns>转换后的字节组</returns>
    ' ''' <remarks></remarks>
    'Private Function StringToByte(ByVal str As String) As Byte()
    '    StringToByte = Nothing

    '    If StrComp(str, "", CompareMethod.Text) = 0 Then
    '        Exit Function
    '    End If

    '    '支持转义符的
    '    Dim darray As New ArrayList
    '    darray.Clear()

    '    '开始循环处理
    '    While StrComp(str, "", CompareMethod.Text) <> 0
    '        Dim pd() As Byte = FirstStrZhuanYi(str)
    '        If pd Is Nothing Then
    '            '出错了
    '            Exit Function
    '        Else
    '            '处理成功
    '            For n As Integer = 0 To pd.Length - 1 Step 1
    '                darray.Add(pd(n))
    '            Next
    '        End If
    '    End While

    '    '整理
    '    Dim rd(darray.Count - 1) As Byte
    '    For n As Integer = 0 To rd.Length - 1 Step 1
    '        rd(n) = darray(n)
    '    Next

    '    '返回
    '    StringToByte = rd

    'End Function

    Private Sub 自身复位()

        If reload_toolstripbutton IsNot Nothing Then
            RemoveHandler reload_toolstripbutton.Click, AddressOf 加载按键Click事件 '事件解绑
            reload_toolstripbutton.Dispose()
            reload_toolstripbutton = Nothing
        End If

        If save_toolstripbutton IsNot Nothing Then
            RemoveHandler save_toolstripbutton.Click, AddressOf 保存按键Click事件 '事件解绑
            save_toolstripbutton.Dispose()
            save_toolstripbutton = Nothing
        End If

        If default_toolstripbutton IsNot Nothing Then
            RemoveHandler default_toolstripbutton.Click, AddressOf 恢复按键Click事件 '事件解绑
            default_toolstripbutton.Dispose()
            default_toolstripbutton = Nothing
        End If

        If newtoolstrip IsNot Nothing Then
            newtoolstrip.Dispose()
            newtoolstrip = Nothing
        End If

        If newdatagridview IsNot Nothing Then
            RemoveHandler newdatagridview.RowPostPaint, AddressOf DGV_RowPostPaint事件
            RemoveHandler newdatagridview.CellMouseClick, AddressOf DGV_CellMouseClick事件
            'RemoveHandler newdatagridview.CellEnter, AddressOf DGV_CellEnter事件
            newdatagridview.Dispose()
            newdatagridview = Nothing
        End If

        If name_toolstripstatuslabel IsNot Nothing Then
            name_toolstripstatuslabel.Dispose()
            name_toolstripstatuslabel = Nothing
        End If

        If value_toolstripstatuslabel IsNot Nothing Then
            value_toolstripstatuslabel.Dispose()
            value_toolstripstatuslabel = Nothing
        End If

        If statusstrip IsNot Nothing Then
            statusstrip.Dispose()
            statusstrip = Nothing
        End If

        If newtablayoutpanel IsNot Nothing Then
            newtablayoutpanel.Dispose()
            newtablayoutpanel = Nothing
        End If

        If newtabpage IsNot Nothing Then
            newtabpage.Dispose()
            newtabpage = Nothing
        End If

        If ParaBaseObj IsNot Nothing Then
            ParaBaseObj.Dispose()
        End If
        ParaBaseObj = Nothing

        ParaLangInfoOjb_Dispose()

        IniFullFileName = ""
        Json设置参数串 = ""
    End Sub


    'Private Sub ttt()
    '    Dim tablePanel As New TableLayoutPanel

    '    With tablePanel
    '        .Size = New Point(Me.ClientRectangle.Width - 10, Me.ClientRectangle.Bottom - 55)
    '        .ColumnCount = 4
    '        .GrowStyle = TableLayoutPanelGrowStyle.AddRows
    '        .AutoScroll = True
    '        .Margin = New System.Windows.Forms.Padding(0)
    '        .Location = New System.Drawing.Point(5, 50)
    '        .CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset
    '        .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
    '        .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
    '        .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
    '        .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
    '        .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
    '    End With
    'End Sub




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


