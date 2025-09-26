Public Class ModbusParaOPR
    Implements IDisposable

    Public Enum ParaTypeDef '参数类型定义
        Sele = 0 '--------选择型参数
        Number = 1 '------数值型参数
        NetIPv4 = 2 '-----以太网IPv4型参数
        NetMAC = 3 '------以太网MAC地址型参数
        'ThreeFloat '--3位小数型参数
        FuncKey = 5 '-----功能按键型参数
        OnlyRead = 6 '----只读字符串型参数
        InStr = 7 '-------字符串型参数
    End Enum

    Public Structure ValueCodeTypeDef '值码类型定义
        Dim Value As String
        Dim ValueCode() As Byte '可直接用于指令的数值()
    End Structure

    Public Structure GenFunParaTypeDef '普通参数 和 功能参数 类型定义
        '
        Dim ParaName As String '-----------------参数名
        Dim ParaValue As ValueCodeTypeDef '------参数值
        Dim ParaType As ParaTypeDef '------------参数类型
        '
        Dim ReadCMD As Byte '--------------------读指令
        Dim WriteCMD As Byte '-------------------写指令
        Dim Address As UInt16 '------------------操作地址
        Dim ValueByteNum As UInt16 '-------------值字节数
        '
        Dim Counts As Byte '---------------------参数范围数
        Dim ParaRangeItem() As ValueCodeTypeDef '参数范围
        Dim ParaRangeIndicateStr As String '-----参数范围提示信息
        Dim StepValue As Double '----------------步进信息(数值型参数专用)
        '
    End Structure

    'ini参数相关 段名 和 键名定义
    Private ReadOnly GenPara_SecName As String = "ParaSetting"
    Private ReadOnly FunPara_SecName As String = "FunctionKey"
    Private ReadOnly StatusPara_SecName As String = "StatusInfo"
    Private ReadOnly KeyName_Counts As String = "Counts"
    Private ReadOnly KeyName_ReadCMD As String = "ReadCMD"
    Private ReadOnly KeyName_WriteCMD As String = "WriteCMD"
    Private ReadOnly KeyName_Address As String = "Address"
    Private ReadOnly KeyName_ParaType As String = "ParaType"
    Private ReadOnly KeyName_ValueByteNum As String = "ValueByteNum"
    Private ReadOnly KeyName_ParaRangeIndicate As String = "ParaRangeIndicate"
    Private ReadOnly KeyName_ParaValue As String = "ParaValue"
    Private ReadOnly KeyName_Min As String = "Min"
    Private ReadOnly KeyName_Max As String = "Max"

    '十六进制起止符定义
    Private ReadOnly HexStartStr As String = "<"
    Private ReadOnly HexEndStr As String = ">"

    Private Iniobj As IniOPR = Nothing
    Private ModbusParaLanguage As ModbusParaLanguage = Nothing

    Public Sub New()
        ModbusParaLanguage_Init()
        Iniobj_Init()
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 加载状态参数
    ''' </summary>
    ''' <param name="ffn">全文件名</param>
    ''' <returns>Nothing:表示加载失败 或 某个参数异常  其他:加载正常，返回GenFunParaTypeDef数组</returns>
    ''' <remarks></remarks>
    Public Function LoadStatusParaFromFile(ByVal ffn As String) As GenFunParaTypeDef()
        LoadStatusParaFromFile = Nothing

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            Exit Function
        End If

        Dim iniffn As String = ffn
        Dim iniobj As New MyDll.IniOPR
        Dim paranum As UInteger
        Dim secnamestr As String
        'Dim uinttemp As UInteger
        'Dim strtemp As String

        Try
            '加载状态栏信息参数---仅支持只读型字符串
            paranum = CUInt(iniobj.GetStrFromINI(StatusPara_SecName, KeyName_Counts, "", iniffn))
            Dim DeviceStaPara() As GenFunParaTypeDef = Nothing
            If paranum > 0 Then
                Dim dsp(paranum - 1) As GenFunParaTypeDef
                'ReDim DeviceStaPara(paranum - 1)
                '读出各参数名
                For n As Integer = 0 To paranum - 1 Step 1
                    dsp(n).ParaName = iniobj.GetStrFromINI(StatusPara_SecName, (n + 1).ToString, "", iniffn)
                Next
                '读出各参数配置
                Dim dspn As Integer = 0
                For pn As Integer = 0 To paranum - 1 Step 1
                    secnamestr = dsp(pn).ParaName
                    If StrComp(secnamestr, "", CompareMethod.Text) <> 0 Then
                        '加载参数类型
                        dsp(pn).ParaType = CUInt(iniobj.GetStrFromINI(secnamestr, KeyName_ParaType, "", iniffn))
                        '加载读指令
                        dsp(pn).ReadCMD = CByte(iniobj.GetStrFromINI(secnamestr, KeyName_ReadCMD, "", iniffn))
                        '加载地址
                        dsp(pn).Address = CUShort(iniobj.GetStrFromINI(secnamestr, KeyName_Address, "", iniffn))
                        '加载值字节数
                        dsp(pn).ValueByteNum = CUShort(iniobj.GetStrFromINI(secnamestr, KeyName_ValueByteNum, "", iniffn))
                        If dsp(pn).ValueByteNum <= 0 Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            'Exit Try
                            dsp(pn).ParaName = ""
                        Else
                            '值空间重定义
                            ReDim dsp(pn).ParaValue.ValueCode(dsp(pn).ValueByteNum - 1)
                        End If
                        '
                        If dsp(pn).ParaType <> ParaTypeDef.OnlyRead Then
                            '非只读
                            dsp(pn).ParaName = ""
                        Else
                            dspn += 1
                        End If

                    End If
                Next
                '整合
                If dspn > 0 Then
                    ReDim DeviceStaPara(dspn - 1)
                    Dim wi As Integer = 0
                    For pn As Integer = 0 To paranum - 1 Step 1
                        If StrComp(dsp(pn).ParaName, "", CompareMethod.Text) <> 0 Then
                            DeviceStaPara(wi) = dsp(pn)
                            wi += 1
                        End If
                    Next
                    LoadStatusParaFromFile = DeviceStaPara
                End If
            End If


        Catch ex As Exception
            '可能ini参数不存在 或 非法!!!
        End Try

        iniobj.Dispose()
    End Function

    ''' <summary>
    ''' 加载功能键参数
    ''' </summary>
    ''' <param name="ffn">全文件名</param>
    ''' <returns>Nothing:表示加载失败 或 某个参数异常  其他:加载正常，返回GenFunParaTypeDef数组</returns>
    ''' <remarks></remarks>
    Public Function LoadFunKeyParaFromFile(ByVal ffn As String) As GenFunParaTypeDef()
        LoadFunKeyParaFromFile = Nothing

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            Exit Function
        End If

        Dim iniffn As String = ffn
        Dim iniobj As New MyDll.IniOPR
        Dim paranum As UInteger
        Dim secnamestr As String
        'Dim uinttemp As UInteger
        Dim strtemp As String

        Try
            '加载功能参数---仅支持功能型参数
            paranum = CUInt(iniobj.GetStrFromINI(FunPara_SecName, KeyName_Counts, "", iniffn))
            Dim DeviceFunPara() As GenFunParaTypeDef = Nothing
            If paranum > 0 Then
                '有普通参数
                ReDim DeviceFunPara(paranum - 1)
                '读出各参数名
                For n As Integer = 0 To paranum - 1 Step 1
                    DeviceFunPara(n).ParaName = iniobj.GetStrFromINI(FunPara_SecName, (n + 1).ToString, "", iniffn)
                Next
                '读出各参数配置
                For pn As Integer = 0 To paranum - 1 Step 1
                    secnamestr = DeviceFunPara(pn).ParaName
                    If StrComp(secnamestr, "", CompareMethod.Text) <> 0 Then
                        '加载写指令
                        DeviceFunPara(pn).WriteCMD = CByte(iniobj.GetStrFromINI(secnamestr, KeyName_WriteCMD, "", iniffn))
                        '加载地址
                        DeviceFunPara(pn).Address = CUShort(iniobj.GetStrFromINI(secnamestr, KeyName_Address, "", iniffn))
                        '加载参数类型
                        DeviceFunPara(pn).ParaType = CUInt(iniobj.GetStrFromINI(secnamestr, KeyName_ParaType, "", iniffn))
                        If DeviceFunPara(pn).ParaType <> ParaTypeDef.FuncKey Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                        '加载值字节数
                        DeviceFunPara(pn).ValueByteNum = CUShort(iniobj.GetStrFromINI(secnamestr, KeyName_ValueByteNum, "", iniffn))
                        If DeviceFunPara(pn).ValueByteNum = 0 Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                        '加载值
                        strtemp = iniobj.GetStrFromINI(secnamestr, KeyName_ParaValue, "", iniffn)
                        If StrComp(strtemp, "", CompareMethod.Text) = 0 Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                        DeviceFunPara(pn).ParaValue.Value = strtemp.Substring(0, strtemp.IndexOf(HexStartStr))
                        DeviceFunPara(pn).ParaValue.ValueCode = GetByteArrarFromStr(strtemp)
                        If DeviceFunPara(pn).ParaValue.ValueCode Is Nothing Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                        If DeviceFunPara(pn).ParaValue.ValueCode.Length <> DeviceFunPara(pn).ValueByteNum Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                    End If
                Next
                '
                LoadFunKeyParaFromFile = DeviceFunPara
            End If

        Catch ex As Exception
            '可能ini参数不存在 或 非法!!!
        End Try

        iniobj.Dispose()
    End Function

    ''' <summary>
    ''' 加载通用参数
    ''' </summary>
    ''' <param name="ffn">全文件名</param>
    ''' <returns>Nothing:表示加载失败 或 某个参数异常  其他:加载正常，返回GenFunParaTypeDef数组</returns>
    ''' <remarks></remarks>
    Public Function LoadGenParaFromFile(ByVal ffn As String) As GenFunParaTypeDef()
        LoadGenParaFromFile = Nothing

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            Exit Function
        End If

        Dim iniffn As String = ffn
        Dim iniobj As New MyDll.IniOPR
        Dim paranum As UInteger
        Dim secnamestr As String
        Dim uinttemp As UInteger
        Dim strtemp As String

        Try
            '加载普通参数---不支持只读 和 功能型
            paranum = CUInt(iniobj.GetStrFromINI(GenPara_SecName, KeyName_Counts, "", iniffn)) '获取普通参数个数
            Dim DeviceGenPara() As GenFunParaTypeDef = Nothing
            If paranum > 0 Then
                '有普通参数
                ReDim DeviceGenPara(paranum - 1)
                '读出各参数名
                For n As Integer = 0 To paranum - 1 Step 1
                    DeviceGenPara(n).ParaName = iniobj.GetStrFromINI(GenPara_SecName, (n + 1).ToString, "", iniffn)
                Next
                '读出各参数配置
                For pn As Integer = 0 To paranum - 1 Step 1
                    secnamestr = DeviceGenPara(pn).ParaName
                    If StrComp(secnamestr, "", CompareMethod.Text) <> 0 Then
                        '加载读指令
                        DeviceGenPara(pn).ReadCMD = CByte(iniobj.GetStrFromINI(secnamestr, KeyName_ReadCMD, "", iniffn))
                        '加载写指令
                        DeviceGenPara(pn).WriteCMD = CByte(iniobj.GetStrFromINI(secnamestr, KeyName_WriteCMD, "", iniffn))
                        '加载地址
                        DeviceGenPara(pn).Address = CUShort(iniobj.GetStrFromINI(secnamestr, KeyName_Address, "", iniffn))
                        '加载参数类型
                        DeviceGenPara(pn).ParaType = CUInt(iniobj.GetStrFromINI(secnamestr, KeyName_ParaType, "", iniffn))
                        '加载值字节数
                        DeviceGenPara(pn).ValueByteNum = CUShort(iniobj.GetStrFromINI(secnamestr, KeyName_ValueByteNum, "", iniffn))
                        If DeviceGenPara(pn).ValueByteNum = 0 Then
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                        '加载提示信息
                        DeviceGenPara(pn).ParaRangeIndicateStr = iniobj.GetStrFromINI(secnamestr, KeyName_ParaRangeIndicate, "", iniffn)
                        '值空间重定义
                        ReDim DeviceGenPara(pn).ParaValue.ValueCode(DeviceGenPara(pn).ValueByteNum - 1)

                        '根据参数类型加载其他相关属性
                        If DeviceGenPara(pn).ParaType = ParaTypeDef.Sele Then
                            '选择型参数
                            uinttemp = CUInt(iniobj.GetStrFromINI(secnamestr, KeyName_Counts, "", iniffn))
                            If uinttemp = 0 Then
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            '重定义选项个数
                            ReDim DeviceGenPara(pn).ParaRangeItem(uinttemp - 1)
                            '加载各选项信息
                            For n As UInteger = 0 To uinttemp - 1 Step 1
                                strtemp = iniobj.GetStrFromINI(secnamestr, (n + 1).ToString, "", iniffn)
                                If StrComp(Trim(strtemp), "", CompareMethod.Text) = 0 Then
                                    '为空异常
                                    'LoadModuleInfo = ModuleTypeDef.Unknow
                                    Exit Try
                                End If
                                '提取<>之前的字符串
                                DeviceGenPara(pn).ParaRangeItem(n).Value = strtemp.Substring(0, strtemp.IndexOf(HexStartStr))
                                '提取<>内的信息
                                DeviceGenPara(pn).ParaRangeItem(n).ValueCode = GetByteArrarFromStr(strtemp)
                                If DeviceGenPara(pn).ParaRangeItem(n).ValueCode Is Nothing Then
                                    '为空异常
                                    'LoadModuleInfo = ModuleTypeDef.Unknow
                                    Exit Try
                                End If
                            Next

                        ElseIf DeviceGenPara(pn).ParaType = ParaTypeDef.Number Then
                            '数值型
                            ReDim DeviceGenPara(pn).ParaRangeItem(1) '固定是2个，第1个为Min，第2个为Max
                            '----------- 加载Min属性 ----------- 
                            strtemp = iniobj.GetStrFromINI(secnamestr, KeyName_Min, "", iniffn)
                            If StrComp(Trim(strtemp), "", CompareMethod.Text) = 0 Then
                                '为空异常
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            DeviceGenPara(pn).ParaRangeItem(0).Value = strtemp.Substring(0, strtemp.IndexOf(HexStartStr))
                            DeviceGenPara(pn).ParaRangeItem(0).ValueCode = GetByteArrarFromStr(strtemp)
                            If DeviceGenPara(pn).ParaRangeItem(0).ValueCode Is Nothing Then
                                '为空异常
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            If DeviceGenPara(pn).ParaRangeItem(0).ValueCode.Length <> DeviceGenPara(pn).ValueByteNum Then
                                '长度不一样
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            '----------- 加载Max属性 ------------
                            strtemp = iniobj.GetStrFromINI(secnamestr, KeyName_Max, "", iniffn)
                            If StrComp(Trim(strtemp), "", CompareMethod.Text) = 0 Then
                                '为空异常
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            DeviceGenPara(pn).ParaRangeItem(1).Value = strtemp.Substring(0, strtemp.IndexOf(HexStartStr))
                            DeviceGenPara(pn).ParaRangeItem(1).ValueCode = GetByteArrarFromStr(strtemp)
                            If DeviceGenPara(pn).ParaRangeItem(1).ValueCode Is Nothing Then
                                '为空异常
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            If DeviceGenPara(pn).ParaRangeItem(1).ValueCode.Length <> DeviceGenPara(pn).ValueByteNum Then
                                '长度不一样
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            '-------计算进步信息StepStr---------
                            DeviceGenPara(pn).StepValue = CheckRangeAndCalaStep(CDbl(DeviceGenPara(pn).ParaRangeItem(0).Value),
                                                                              DeviceGenPara(pn).ParaRangeItem(0).ValueCode,
                                                                                CDbl(DeviceGenPara(pn).ParaRangeItem(1).Value),
                                                                                DeviceGenPara(pn).ParaRangeItem(1).ValueCode)
                            'MsgBox(DeviceGenPara(pn).StepValue.ToString)
                            If DeviceGenPara(pn).StepValue <= 0.0 Then
                                'LoadModuleInfo = ModuleTypeDef.Unknow
                                Exit Try
                            End If
                            'MsgBox("步进值：" & DeviceGenPara(pn).StepStr)

                        ElseIf DeviceGenPara(pn).ParaType = ParaTypeDef.NetIPv4 Then
                            '以太网IPv4型
                            '此处以太网IPv4型型没有其他额外的关键字需要处理

                        ElseIf DeviceGenPara(pn).ParaType = ParaTypeDef.NetMAC Then
                            '以太网MAC型
                            '此处以太网IPv4型型没有其他额外的关键字需要处理

                        ElseIf DeviceGenPara(pn).ParaType = ParaTypeDef.InStr Then
                            '字符串型
                            '此处字符串型没有其他额外的关键字需要处理

                        Else
                            '未知类型
                            'LoadModuleInfo = ModuleTypeDef.Unknow
                            Exit Try
                        End If
                    End If
                Next

                LoadGenParaFromFile = DeviceGenPara
            End If

        Catch ex As Exception
            '可能ini参数不存在 或 非法!!!
        End Try

        iniobj.Dispose()
    End Function

    ''' <summary>
    ''' 将输入的字符串，更新到GenFunParaTypeDef结构体里的参数值Value 和 参数值码ValueCode
    ''' </summary>
    ''' <param name="dp">更新目标的GenFunParaTypeDef结构体</param>
    ''' <param name="valuestr">待写入的字符串</param>
    ''' <returns>返回空""表示OK，返回字符串有内容，表示异常</returns>
    ''' <remarks></remarks>
    Public Function StrUpdate(ByRef dp As GenFunParaTypeDef, ByVal valuestr As String) As String
        'StartParaOpr = False


        If StrComp(valuestr, "", CompareMethod.Text) = 0 Then
            StrUpdate = (ModbusParaLanguage.GetString(ModbusParaLanguage.LII.非法参数值))
            Exit Function
        End If


        '-----此处进行预处理，合法性OK后，主要更新参数值代码----未完成!!!!
        Try
            With dp
                If .ParaType = ParaTypeDef.Sele Then
                    '选择型参数
                    Dim pfind As Integer = -1
                    For fn As UInteger = 0 To .ParaRangeItem.Length - 1 Step 1
                        If StrComp(valuestr, .ParaRangeItem(fn).Value, CompareMethod.Text) = 0 Then
                            '找到
                            pfind = fn
                            Exit For
                        End If
                    Next

                    If pfind < 0 Then
                        '未找到
                        StrUpdate = (ModbusParaLanguage.GetString(ModbusParaLanguage.LII.非法参数值))
                        Exit Function
                    End If

                    '找到匹配值----->更新ValueCode信息
                    .ParaValue.Value = valuestr
                    .ParaValue.ValueCode = .ParaRangeItem(pfind).ValueCode

                ElseIf .ParaType = ParaTypeDef.Number Then
                    '数值型参数
                    Dim value As Double = CDbl(valuestr)
                    Dim min As Double = CDbl(.ParaRangeItem(0).Value)
                    Dim max As Double = CDbl(.ParaRangeItem(1).Value)
                    '判断是否越界
                    If value < min Or value > max Then
                        '参数越界
                        'MsgBox(OperationLanguage.GetString(OperationLanguage.LII.非法参数值))
                        StrUpdate = (.ParaRangeIndicateStr)
                        Exit Function
                    End If
                    '更新ValueCode的值
                    Dim minc As UInteger = 0
                    For n As Integer = 0 To .ValueByteNum - 1 Step 1
                        minc *= 256
                        minc += .ParaRangeItem(0).ValueCode(n)
                    Next
                    '计算当前值 距 最小值 的步进次数
                    Dim offnum As Double = (value - min) \ .StepValue
                    If (value - min) Mod .StepValue <> 0 Then
                        '步进不对齐，非法
                        'MsgBox(OperationLanguage.GetString(OperationLanguage.LII.非法参数值))
                        StrUpdate = (.ParaRangeIndicateStr)
                        Exit Function
                    End If
                    '
                    Dim setvalue As Integer = minc + offnum
                    Dim setvaluelbyte(.ValueByteNum - 1) As Byte
                    For n As Integer = setvaluelbyte.Length - 1 To 0 Step -1
                        setvaluelbyte(n) = setvalue Mod 256
                        setvalue \= 256
                    Next
                    .ParaValue.Value = value.ToString
                    .ParaValue.ValueCode = setvaluelbyte

                ElseIf .ParaType = ParaTypeDef.NetIPv4 Then
                    'IPv4型参数
                    Dim substr() As String = valuestr.Split(".")
                    If substr.Length <> .ValueByteNum Then
                        StrUpdate = (.ParaRangeIndicateStr)
                        Exit Function
                    End If
                    '
                    For n As Integer = 0 To substr.Length - 1 Step 1
                        Try
                            .ParaValue.ValueCode(n) = CByte(substr(n))
                        Catch ex As Exception
                            StrUpdate = (.ParaRangeIndicateStr)
                            Exit Function
                        End Try
                    Next
                    .ParaValue.Value = valuestr

                ElseIf .ParaType = ParaTypeDef.NetMAC Then
                    'MAC型参数
                    Dim substr() As String = valuestr.Split(":")
                    If substr.Length <> .ValueByteNum Then
                        StrUpdate = (.ParaRangeIndicateStr)
                        Exit Function
                    End If
                    '
                    For n As Integer = 0 To substr.Length - 1 Step 1
                        Try
                            If substr(n).Length <> 2 Then
                                StrUpdate = (.ParaRangeIndicateStr)
                                Exit Function
                            End If
                            Dim bytea() As Byte = GetByteArrarFromStr(HexStartStr & substr(n) & HexEndStr)
                            If bytea Is Nothing Then
                                StrUpdate = (.ParaRangeIndicateStr)
                                Exit Function
                            End If
                            If bytea.Length <> 1 Then
                                StrUpdate = (.ParaRangeIndicateStr)
                                Exit Function
                            End If
                            .ParaValue.ValueCode(n) = bytea(0)
                        Catch ex As Exception
                            StrUpdate = (.ParaRangeIndicateStr)
                            Exit Function
                        End Try
                    Next
                    .ParaValue.Value = valuestr

                ElseIf .ParaType = ParaTypeDef.InStr Then
                    '输入字符串型参数
                    If valuestr.Length > .ValueByteNum Then
                        StrUpdate = (.ParaRangeIndicateStr)
                        Exit Function
                    End If
                    .ParaValue.Value = valuestr
                    Dim othobj As New MyDll.OtherFUN
                    Dim strbyte() As Byte = othobj.StringToByte_936(valuestr)
                    othobj.Dispose()
                    For sn As Integer = 0 To .ParaValue.ValueCode.Length - 1 Step 1
                        .ParaValue.ValueCode(sn) = 0
                        If sn < strbyte.Length Then
                            .ParaValue.ValueCode(sn) = strbyte(sn)
                        End If
                    Next


                ElseIf .ParaType = ParaTypeDef.OnlyRead Then
                    '只读参数
                    StrUpdate = (ModbusParaLanguage.GetString(ModbusParaLanguage.LII.只读参数))
                    Exit Function
                ElseIf .ParaType = ParaTypeDef.FuncKey Then
                    '功能参数
                    '此处是在加载参数表时，直接已更新了ValueCode，故此处不处理
                Else
                    '未知参数类型
                    StrUpdate = (ModbusParaLanguage.GetString(ModbusParaLanguage.LII.非法参数值))
                    Exit Function
                End If
            End With
            '
            'DigitalDebugCtrl.UserOprChannel(pintex, oprmode)

        Catch ex As Exception
            StrUpdate = (ModbusParaLanguage.GetString(ModbusParaLanguage.LII.非法参数值))
            Exit Function
        End Try

        StrUpdate = ""
    End Function

    ''' <summary>
    ''' 将输入的字节数据， 更新到GenFunParaTypeDef结构体里的参数值Value 和 参数值码ValueCode
    ''' </summary>
    ''' <param name="dp">更新目标的GenFunParaTypeDef结构体</param>
    ''' <param name="codebyte">待更新的字符串</param>
    ''' <returns>False:更新失败 True:更新成功</returns>
    ''' <remarks></remarks>
    Public Function DataUpdate(ByRef dp As GenFunParaTypeDef, ByVal codebyte() As UInt16) As Boolean
        DataUpdate = False

        Try
            If codebyte Is Nothing Then
                '索引号越界了
                Exit Function
            End If

            If codebyte.Length = 0 Then
                Exit Function
            End If

            '转为字节数组-->大端的
            Dim newbyte(codebyte.Length * 2 - 1) As Byte
            For n As Integer = 0 To codebyte.Length - 1 Step 1
                newbyte(n * 2) = codebyte(n) \ 256
                newbyte(n * 2 + 1) = codebyte(n) Mod 256
            Next

            'MsgBox("长度：" & newbyte.Length.ToString & "值：" & newbyte(0).ToString & "---" & newbyte(1).ToString)

            With dp
                If .ParaValue.ValueCode.Length <> newbyte.Length Then
                    '内容不一样长
                    Exit Function
                End If

                '根据参数类型，更新Value
                If .ParaType = ParaTypeDef.Sele Then
                    '选择型参数
                    Dim findflag As Boolean
                    For n As Integer = 0 To .ParaRangeItem.Length - 1 Step 1
                        findflag = True
                        For m As Integer = 0 To .ParaRangeItem(n).ValueCode.Length - 1 Step 1
                            If newbyte(m) <> .ParaRangeItem(n).ValueCode(m) Then
                                findflag = False
                                Exit For
                            End If
                        Next
                        If findflag = True Then
                            '找到了
                            .ParaValue.Value = .ParaRangeItem(n).Value
                            .ParaValue.ValueCode = .ParaRangeItem(n).ValueCode
                            DataUpdate = True
                            Exit For
                        End If
                    Next

                ElseIf .ParaType = ParaTypeDef.Number Then
                    '数值型参数
                    'MsgBox("1")
                    Dim maxc As UInteger = 0
                    Dim minc As UInteger = 0
                    Dim valuec As UInteger = 0
                    For n As Integer = 0 To .ValueByteNum - 1 Step 1
                        maxc *= 256
                        maxc += .ParaRangeItem(1).ValueCode(n)
                        minc *= 256
                        minc += .ParaRangeItem(0).ValueCode(n)
                        valuec *= 256
                        valuec += newbyte(n)
                    Next
                    'MsgBox("maxc = " & maxc.ToString & "，minc = " & minc.ToString & "，valuec = " & valuec.ToString)
                    If valuec > maxc Or valuec < minc Then
                        '越界了
                        Exit Function
                    End If
                    'MsgBox("3")
                    '计算出步进次数
                    Dim stepnum As Integer = valuec - minc
                    If stepnum < 0 Then
                        stepnum = 0 - stepnum
                    End If
                    'MsgBox("步进次数 = " & stepnum.ToString)

                    '未越界
                    '更新Value值
                    Dim minv As Double = CDbl(.ParaRangeItem(0).Value) '起始值
                    .ParaValue.Value = (minv + stepnum * .StepValue).ToString

                    '更新ValueCode值
                    For n As Integer = 0 To .ValueByteNum - 1 Step 1
                        .ParaValue.ValueCode(n) = newbyte(n)
                    Next
                    DataUpdate = True

                ElseIf .ParaType = ParaTypeDef.NetIPv4 Then
                    'IPv4型参数
                    .ParaValue.Value = ""
                    For n As Integer = 0 To .ValueByteNum - 1 Step 1
                        .ParaValue.ValueCode(n) = newbyte(n)
                        .ParaValue.Value &= newbyte(n).ToString
                        If n < newbyte.Length - 1 Then
                            .ParaValue.Value &= "."
                        End If
                    Next
                    DataUpdate = True

                ElseIf .ParaType = ParaTypeDef.NetMAC Then
                    'MAC型参数
                    Dim strtemp As String = ""
                    .ParaValue.Value = ""
                    For n As Integer = 0 To .ValueByteNum - 1 Step 1
                        .ParaValue.ValueCode(n) = newbyte(n)
                        strtemp = Hex(newbyte(n))
                        If strtemp.Length = 1 Then
                            strtemp = "0" & strtemp
                        End If
                        .ParaValue.Value &= strtemp
                        If n < newbyte.Length - 1 Then
                            .ParaValue.Value &= ":"
                        End If
                    Next
                    DataUpdate = True

                ElseIf .ParaType = ParaTypeDef.InStr Or
                       .ParaType = ParaTypeDef.OnlyRead Then
                    '只读字符串型 或 字符串型
                    Dim othobj As New MyDll.OtherFUN
                    Dim bn As Integer = newbyte.Length
                    For n As Integer = 0 To newbyte.Length - 1 Step 1
                        If newbyte(n) = 0 Then
                            bn = n
                            Exit For
                        End If
                    Next
                    .ParaValue.Value = othobj.ByteToString_936(newbyte, 0, bn)
                    othobj.Dispose()
                    For n As Integer = 0 To .ValueByteNum - 1 Step 1
                        .ParaValue.ValueCode(n) = newbyte(n)
                    Next
                    DataUpdate = True

                Else
                    '非法参数类型
                    DataUpdate = False
                    Exit Function
                End If

            End With
        Catch ex As Exception
            DataUpdate = False
        End Try
    End Function

    ''' <summary>
    ''' 从起止为两个尖括号的字符串中将十六进制转为字节数组
    ''' </summary>
    ''' <param name="str">字符串</param>
    ''' <returns>返回字节数组</returns>
    ''' <remarks></remarks>
    Public Function GetByteArrarFromStr(ByVal str As String) As Byte()
        GetByteArrarFromStr = Nothing
        Dim firstintex As Integer = str.IndexOf(HexStartStr)
        Dim endintex As Integer = str.IndexOf(HexEndStr)
        If firstintex >= 0 And endintex >= 0 Then
            '首尾都有找到
            If endintex > firstintex Then
                '顺序没错
                If endintex - firstintex > 1 Then
                    '有内容
                    Dim bytestr As String = str.Substring(firstintex + 1, endintex - firstintex - 1)
                    'MsgBox(bytestr)
                    If bytestr.Length Mod 2 = 0 Then
                        '是偶数个
                        Dim result(bytestr.Length \ 2 - 1) As Byte
                        '分别将字符串的十六进制 转为 字节
                        For n As Integer = 0 To result.Length - 1 Step 1
                            Try
                                result(n) = Convert.ToByte(bytestr.Substring(n * 2, 2), 16)
                            Catch ex As Exception
                                GetByteArrarFromStr = Nothing
                                Exit Function
                            End Try
                        Next
                        GetByteArrarFromStr = result
                    End If
                End If
            End If
        End If
    End Function
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '---------- Iniobj相关 ------------------
    Private Sub Iniobj_Init()
        Iniobj_Dispose()
        Iniobj = New MyDll.IniOPR
    End Sub

    Private Sub Iniobj_Dispose()
        If Iniobj IsNot Nothing Then
            Iniobj.Dispose()
        End If
        Iniobj = Nothing
    End Sub

    '---------- ModbusParaLanguage相关 ------
    Private Sub ModbusParaLanguage_Init()
        ModbusParaLanguage_Dispose()
        ModbusParaLanguage = New ModbusParaLanguage
    End Sub

    Private Sub ModbusParaLanguage_Dispose()
        If ModbusParaLanguage IsNot Nothing Then
            ModbusParaLanguage.Dispose()
        End If
        ModbusParaLanguage = Nothing
    End Sub

    '获取小数部分的位数
    Private Function GetDecimalPlaces(ByVal value As Single) As Integer

        ' 将Single转换为String，并去除整数部分  

        Dim strValue As String = value.ToString().TrimStart("0".ToCharArray())

        Dim decimalIndex As Integer = strValue.IndexOf(".")



        ' 如果没有小数点，则返回0  

        If decimalIndex = -1 Then

            Return 0

        End If



        ' 返回小数部分的长度  

        Return strValue.Substring(decimalIndex + 1).Length

    End Function

    '检查数值范围的合法性 及 计算返回步进值
    Private Function CheckRangeAndCalaStep(ByVal minv As Double, ByVal minbyte() As Byte, ByVal maxv As Double, ByVal maxbyte() As Byte) As Double
        CheckRangeAndCalaStep = 0.0

        'If pt <> ParaTypeDef.Integ And pt <> ParaTypeDef.OneFloat And pt <> ParaTypeDef.TwoFloat And pt <> ParaTypeDef.ThreeFloat Then
        '    '数据类型不对
        '    Exit Function
        'End If

        If minbyte.Length <> maxbyte.Length Then
            '不一样长
            Exit Function
        End If

        If minv >= maxv Then
            '数值顺序不对
            Exit Function
        End If

        '-------计算进步信息StepStr---------
        Dim minc As Integer = 0
        For j As Integer = 0 To minbyte.Length - 1 Step 1
            minc *= 256
            minc += minbyte(j)
        Next
        Dim maxc As Integer = 0
        For j As Integer = 0 To maxbyte.Length - 1 Step 1
            maxc *= 256
            maxc += maxbyte(j)
        Next

        If minc >= maxc Then
            '数值顺序不对
            Exit Function
        End If

        Dim doubletemp As Double = (maxv - minv) / (maxc - minc)
        If GetDecimalPlaces(doubletemp) > 7 Then
            '小数点大于7位，认为无效
            Exit Function
        End If

        CheckRangeAndCalaStep = doubletemp

    End Function

    '自身复位接口
    Private Sub SelfReset()
        Iniobj_Dispose()
        ModbusParaLanguage_Dispose()
    End Sub


#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
            End If
            SelfReset()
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

Public Class ModbusParaLanguage
    Implements IDisposable


    Private ParaString() As LanguageIdOPR.BaseStr = {
        New LanguageIdOPR.BaseStr With {.CHS = "非法参数值", .ENS = "Illegal parameter value"},
        New LanguageIdOPR.BaseStr With {.CHS = "只读参数", .ENS = "Read only parameters"}
    }

    Public Enum LII
        非法参数值
        只读参数
        End_Nothing
    End Enum


    Private LID As LanguageIdOPR.LanguID
    Private LanguageModule As LanguageIdOPR = Nothing


    Public Sub New()
        LanguageModule_Init(ParaString)
    End Sub


    Public Function GetString(ByVal sintex As UInteger) As String
        GetString = LanguageModule.GetString(sintex)
    End Function


    Public Function OutLanguageID() As LanguageIdOPR.LanguID
        OutLanguageID = LanguageModule.OutLanguageID()
    End Function


    '************* LanguageModule相关 *****************
    Private Sub LanguageModule_Init(ByVal ls() As LanguageIdOPR.BaseStr)
        LanguageModule_Dispose()
        LanguageModule = New LanguageIdOPR(ls)
    End Sub

    Private Sub LanguageModule_Dispose()
        If LanguageModule IsNot Nothing Then
            LanguageModule.Dispose()
        End If
        LanguageModule = Nothing
    End Sub

    Private Sub SelfReset()
        LanguageModule_Dispose()
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
            End If

            SelfReset()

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
