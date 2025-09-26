Public Class ParaPanel_TypeDefOPR

    '这个是新版参数操作会用到的结构体、枚举信息等相关信息的定义所在

    '''''''''''''' 传输类型相关 ''''''''''''''''''''''''''''''''''''''''''''''
    '面板窗体结构类型
    Public Structure FormStructType
        Dim WindowText As String
        Dim WindowLogoFFN As String
        Dim ExtBtnName As String
        Dim ExtBtnPicFFN As String
        Dim BusyTipStr As String
    End Structure

    'Para页结构类型
    Public Structure ParaStructType
        Dim Para_ColName1 As String
        Dim Para_ColName2 As String
        Dim Para_ReadBtnName As String
        Dim Para_WriteBtnName As String
        Dim Para_RestorBtnName As String
        Dim Para_NoModifyTipStr As String
        Dim Para_RestorTipStr As String
    End Structure

    'PsWd页结构类型
    Public Structure PaWdStructType
        Dim WindowText As String
        Dim WindowLogoFFN As String
        Dim YesBtnName As String
        Dim NoBtnName As String
        Dim DispHideBtnName As String
        Dim TipLabelName As String
        Dim InputOldPasswordTipLabelName As String
        Dim InputNewPasswordTipLabelName As String
        Dim OldPasswordErrorTipName As String
    End Structure

    'Wifi页结构类型
    Public Structure ScanfStructType
        Dim Scan_ColName1 As String
        Dim Scan_ColName2 As String
        Dim Scan_ScanfBtnName_Start As String
        Dim Scan_ScanfBtnName_Stop As String
        Dim Scan_WriteBtnName As String
        Dim Scan_DisHideBtnName As String
        Dim Scan_NameInputTip As String
        Dim Scan_NameInputFreeTip As String
        Dim Scan_PWInputTip As String
    End Structure

    'Wifi表项类型
    Public Structure ScanfItemType
        Dim SignalName As String
        Dim SignalValue As String
    End Structure

    '参数项类型
    Public Structure ParaItemType
        Dim ParaName As String
        Dim ParaValue As String
        Dim ParaType As String
        Dim ParaSele() As String
    End Structure

    

    '''''''''''''' 传输枚举相关 ''''''''''''''''''''''''''''''''''''''''''''''
    '表类型枚举
    Public Enum TableTypeEnum
        para
        wifi
        file
    End Enum

    '参数类型枚举
    Public Enum ParaTypeEnum
        SeleContent '选择内容
        InputContent '输入内容
        InputNumber '输入数值
        InputIP '输入IP
        InputMAC '输入MAC
        InputCOM '输入COM口号
        OnlyRead '只读模式
        CommandKey '指令按键
        PassWordT '非校验密码
        CPassWordT '校验密码
        End_Nothing
    End Enum

    '操作信息枚举
    Public Enum OperationEnum
        GetStruct
        SetParas
        GetParas
        RestoreParas
        FunKeys
        StartGetSignals
        GetSignals
        StopGetSignals
        '
        End_Nothing
    End Enum

    '所有键名枚举
    Public Enum KeyNameEnum
        Struct
        FormStruct
        FormName
        FormIcoFFN
        BusyOprTip
        ExternBtnName
        ExternBtnPicFFN
        '
        ParaStruct
        ColName1
        ColName2
        ReadBtnName
        WriteBtnName
        RestoreBtnName
        NoModifyTip
        RestoreTip
        '
        PsWdStruct
        YesBtnName
        NoBtnName
        DisHideBtnName
        TipLabName
        InputOldPasswordTip
        InputNewPasswordTip
        OldPasswordErrorTip
        '
        WifiStruct
        'ColName1
        'ColName2
        ScanfBtnName_Start
        ScanfBtnName_Stop
        'WriteBtnName
        'DisHideBtnName
        NameInputTip
        NameInputFreeTip
        PWInputTip
        '
        TableName
        TName
        TType
        ParaTable
        WirelessDev
        PName
        PValue
        PType
        PSele
        APW
        FunKeyID
        ResultInf
        OperationID
        Operation
        DTInfo
        Encode
        '
        Status
        Run
        SignalTable
        SName
        SValue
        '
        End_Nothing
    End Enum


    ''''''''''''''' 本地参数相关 '''''''''''''''''''''''''''''''''''''''''''''

    Public Structure LocalParaRangeInfoType
        Dim ParaRange() As String
    End Structure

    Public Structure LocalParaItemInfoType
        Dim ParaName() As String '(索引号0:中文的 1:英文的)
        Dim ParaValue As String
        Dim ParaValueCode As String
        Dim ParaType As String
        Dim ParaDefaultValue() As String '(索引号0:中文的 1:英文的)
        Dim ParaRangeInfo() As LocalParaRangeInfoType '(索引号0:中文的 1:英文的)
        Dim ErrTip() As String '错误提示
    End Structure

    Public Structure LocalParaPageInfoType
        Dim FullFileName As String
        Dim TableName() As String '(索引号0:中文的 1:英文的)
        Dim PassWord As String
        Dim TableType As String
        Dim ExportFlag As Boolean '参数表是否可以导出(True:可以导出 False:禁止导出)，有时候部分参数表较敏感，不能导出
        Dim ParaItemInfo() As LocalParaItemInfoType
    End Structure

    Public Structure LocalParaInfoType
        Dim EnableFlag As Boolean
        Dim IDStr As String 'ID号
        '主窗体
        Dim WindowsText() As String '(索引号0:中文的 1:英文的)
        Dim WindowsIconFFN As String
        Dim ExtBtnName() As String '(索引号0:中文的 1:英文的)
        Dim ExtBtnPicFFN As String
        Dim BusyTip() As String '操作频繁提示
        'Para页相关
        Dim Para_ParaNameColName() As String '参数名名称
        Dim Para_ParaValueColName() As String '参数值名称
        Dim Para_ReadBtnName() As String '(索引号0:中文的 1:英文的)
        Dim Para_WriteBtnName() As String '(索引号0:中文的 1:英文的)
        Dim Para_DefaultBtnName() As String  '(索引号0:中文的 1:英文的)
        Dim Para_NoModifyTip() As String '参数未修改提示
        Dim Para_RestoreOprTip() As String '恢复出厂提示
        Dim Para_RestoreOKTip() As String '恢复出厂值成功提示
        Dim Para_RestoreFailTip() As String '恢复出厂值失败提示
        Dim Para_WriteOKTip() As String '写成功提示
        Dim Para_TableNameErrorTip() As String '表名错误提示
        'PW页相关
        Dim PW_ErrTip() As String '密码错误提示
        Dim PW_WindowsText() As String
        Dim PW_WindowsIconFFN As String
        Dim PW_YesBtnName() As String
        Dim PW_NoBtnName() As String
        Dim PW_DisHideBtnName() As String
        Dim PW_TipLabText() As String
        Dim PW_InputOldPasswordTip() As String '输入旧密码提示
        Dim PW_InputNewPasswordTip() As String '输入新密码提示
        Dim PW_OldPasswordErrorTip() As String '旧密码错误提示
        'Scan页相关
        Dim Scan_NameColName() As String '信号名名称
        Dim Scan_ValueColName() As String '信号值名称
        Dim Scan_ScanfBtnName_Start() As String '扫描按键名称_开启
        Dim Scan_ScanfBtnName_Stop() As String '扫描按键名称_停止
        Dim Scan_WriteBtnName() As String '写入按键名称
        Dim Scan_DisHideBtnName() As String '显示/隐藏按键
        Dim Scan_NameInputTip() As String '名称输入提示
        Dim Scan_NameInputFreeTip() As String '名称输入为空时的提示
        Dim Scan_PWInputTip() As String '密码输入提示
        Dim Scan_NotSupportedTip() As String '不支持提示
        '
        Dim ParaPageInfo() As LocalParaPageInfoType
    End Structure

    '
    '以下使用Shared关键字，使得不用实例化本类，就可以使用ATCMDStr这个字符串
    '以下字符串的值可以为空，也可以根据需求随意设置，对解码不影响。
    Friend Shared ReadOnly ATCMDStr As String = "AT+ParaOpr="
    Friend Shared ReadOnly BackStr As String = vbCrLf
    '
    Friend Shared ReadOnly EncodeStr As String = "UTF-8" '"GB2312"
End Class
