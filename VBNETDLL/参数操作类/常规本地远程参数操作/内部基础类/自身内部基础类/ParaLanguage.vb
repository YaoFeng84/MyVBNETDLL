Public Class ParaLanguage
    Implements IDisposable


    Private ParaString() As LanguageIdOPR.BaseStr = {
        New LanguageIdOPR.BaseStr With {.CHS = "参数名", .ENS = "Name"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数值", .ENS = "Value"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数名不可为空", .ENS = "The parameter name cannot be empty"},
        New LanguageIdOPR.BaseStr With {.CHS = "范围非法！！至少需要有一个值", .ENS = "Illegal range!! At least one value is required"},
        New LanguageIdOPR.BaseStr With {.CHS = "值非法！！需要在选项值中", .ENS = "Illegal value!! Need to be included in option values"},
        New LanguageIdOPR.BaseStr With {.CHS = "值非法！！需要有2个数值，且以西文逗号隔开", .ENS = "Illegal value!! Two values are required, separated by ','"},
        New LanguageIdOPR.BaseStr With {.CHS = "范围非法！！需要有2个小数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数", .ENS = "Illegal range!! Two decimal values are required, separated by Western commas, in the following order:" & vbCrLf & "Small numbers, large numbers"},
        New LanguageIdOPR.BaseStr With {.CHS = "范围非法！！需要有2个整数值，且以西文逗号隔开，顺序如下：" & vbCrLf & "小的数,大的数", .ENS = "Illegal range!! Two integer values are required, separated by Western commas, in the following order:" & vbCrLf & "Small numbers, large numbers"},
        New LanguageIdOPR.BaseStr With {.CHS = "范围非法！！顺序如下：" & vbCrLf & "小的数,大的数", .ENS = "Illegal range!! The order is as follows:" & vbCrLf & "Small numbers, large numbers"},
        New LanguageIdOPR.BaseStr With {.CHS = "值非法！！", .ENS = "Illegal value!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "值非法！！需要为整数。" & vbCrLf, .ENS = "Illegal value!! It needs to be an integer." & vbCrLf},
        New LanguageIdOPR.BaseStr With {.CHS = "字符个数越界！！" & vbCrLf, .ENS = "The number of characters exceeds the limit!!" & vbCrLf},
        New LanguageIdOPR.BaseStr With {.CHS = "范围非法！！不可小于0", .ENS = "Illegal range!! Cannot be less than 0"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数值不是IP地址！！", .ENS = "The parameter value is not an IP address!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数范围不是IP地址！！", .ENS = "The parameter range is not an IP address!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数范围大小位置错误！！", .ENS = "Parameter range size and position error!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数值越界！！", .ENS = "Parameter value out of range!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数值不是MAC地址！！", .ENS = "The parameter value is not a MAC address!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数值不可为空", .ENS = "The parameter value cannot be empty"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数类型非法！！", .ENS = "Illegal parameter type!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "文件不存在！！", .ENS = "The file does not exist!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数个数为0！！", .ENS = "The number of parameters is 0!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "Json格式非法！！", .ENS = "Json format is illegal"},
        New LanguageIdOPR.BaseStr With {.CHS = "不是Json字符串！！", .ENS = "Not a Json string!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "文件不存在！！", .ENS = "The file does not exist!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "文件参数个数结构损坏！！", .ENS = "The number of file parameters structure is damaged!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "文件参数顺序结构损坏！！", .ENS = "The file parameter sequence structure is damaged!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "文件不存在！！", .ENS = "The file does not exist!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "输入参数结构中文件不可为空！！", .ENS = "The file in the input parameter structure cannot be empty!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "不允许修改只读参数！！", .ENS = "Not allowed to modify read-only parameters!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "信息异常！！", .ENS = "Abnormal information!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "未找到", .ENS = "Not found"},
        New LanguageIdOPR.BaseStr With {.CHS = "表名不能为空", .ENS = "Table name cannot be empty"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数个数不可为空", .ENS = "The number of parameters cannot be empty"},
        New LanguageIdOPR.BaseStr With {.CHS = "操作失败!请偿试使用管理权限运行!", .ENS = "Operation failed! Please try using management permissions to run!"},
        New LanguageIdOPR.BaseStr With {.CHS = "设置出错，详见红字说明！！", .ENS = "Setting error, please refer to the red text instructions!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "非法应答Json串！！", .ENS = "Illegal response to Json string!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "读取参数中...", .ENS = "Reading parameters..."},
        New LanguageIdOPR.BaseStr With {.CHS = "参数结构异常，参数表不存在！！", .ENS = "Parameter structure abnormality, parameter table does not exist!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数结构异常，个数不一样！！", .ENS = "Abnormal parameter structure with different numbers!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数结构异常，参数表无参数！！", .ENS = "Parameter structure abnormality, parameter table has no parameters!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数结构异常，参数名顺序异常！！", .ENS = "Parameter structure abnormality, parameter name order abnormality!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数保存成功！！", .ENS = "Parameter saved successfully!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数保存中...", .ENS = "Saving parameters..."},
        New LanguageIdOPR.BaseStr With {.CHS = "参数保存失败！！", .ENS = "Parameter saved fail!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "生成Json设置字符串失败！！", .ENS = "Failed to generate Json setting string!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "确认恢复出厂值？？", .ENS = "Confirm factory reset??"},
        New LanguageIdOPR.BaseStr With {.CHS = "请确认...", .ENS = "please confirm..."},
        New LanguageIdOPR.BaseStr With {.CHS = "参数恢复出厂值中...", .ENS = "Restoring parameters to factory values..."},
        New LanguageIdOPR.BaseStr With {.CHS = "ini全文件名不能为空", .ENS = "The full ini file name cannot be empty"},
        New LanguageIdOPR.BaseStr With {.CHS = "无扩展名", .ENS = "No extension"},
        New LanguageIdOPR.BaseStr With {.CHS = "ini全文件名的扩展名要为.ini", .ENS = "The extension for the full file name of ini should be. ini"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数读取失败！！", .ENS = "Parameter reading failed!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数读取成功！！", .ENS = "Parameter reading success!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数设置完成！！", .ENS = "Parameter settings complete!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "状态：", .ENS = "Status: "},
        New LanguageIdOPR.BaseStr With {.CHS = "参数读取成功！！", .ENS = "Parameter reading success!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数配置信息对象不存在!!重新实例化", .ENS = "The parameter configuration information object does not exist!! Reinitialize"},
        New LanguageIdOPR.BaseStr With {.CHS = "不存在！！", .ENS = "non-existent"},
        New LanguageIdOPR.BaseStr With {.CHS = "是否恢复出厂值？", .ENS = "Do you want to restore the factory values?"},
        New LanguageIdOPR.BaseStr With {.CHS = "警告...", .ENS = "warn..."},
        New LanguageIdOPR.BaseStr With {.CHS = "显示高级参数", .ENS = "Display advanced parameters"},
        New LanguageIdOPR.BaseStr With {.CHS = "扩展", .ENS = "Extend"},
        New LanguageIdOPR.BaseStr With {.CHS = "密码错误！！", .ENS = "Password error!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "修改成功！！", .ENS = "Modified successfully!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数恢复成功！！", .ENS = "Parameter recovery successful!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "请输入密码", .ENS = "Please enter password"},
        New LanguageIdOPR.BaseStr With {.CHS = "显示", .ENS = "Display"},
        New LanguageIdOPR.BaseStr With {.CHS = "隐藏", .ENS = "Visiable"},
        New LanguageIdOPR.BaseStr With {.CHS = "确认", .ENS = "OK"},
        New LanguageIdOPR.BaseStr With {.CHS = "取消", .ENS = "Cancel"},
        New LanguageIdOPR.BaseStr With {.CHS = "操作未完成，请稍候！！！", .ENS = "Operation not completed, please wait!!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "操作超时！！！", .ENS = "Operation timeout!!!"},
        New LanguageIdOPR.BaseStr With {.CHS = "参数值越界！！！", .ENS = "Parameter value out of range!!!"}
    }

    Public Enum LII
        参数名 = 0
        参数值
        合法校验结果1
        合法校验结果2
        合法校验结果3
        合法校验结果4
        合法校验结果5
        合法校验结果6
        合法校验结果7
        合法校验结果8
        合法校验结果9
        合法校验结果9_1
        合法校验结果10
        合法校验结果11
        合法校验结果12
        合法校验结果13
        合法校验结果14
        合法校验结果15
        合法校验结果16
        合法校验结果17
        生成完整参数表结果1
        生成完整参数表结果2
        生成完整参数表结果3
        生成完整参数表结果4
        从ini获取参数值结果1
        从ini获取参数值结果2
        从ini获取参数值结果3
        设置参数到ini结果1
        设置参数到ini结果2
        设置参数到ini结果3
        设置参数到ini结果4
        设置参数到ini结果5
        生成默认参数到ini结果1
        生成默认参数到ini结果2
        生成默认参数到ini结果3
        设置参数应答处理结果1
        设置参数应答处理结果2
        加载按键结果1
        保存按键结果1
        保存按键结果2
        保存按键结果3
        保存按键结果4
        保存按键结果5
        保存按键结果6
        保存按键结果7
        保存按键结果8
        恢复按键结果1
        恢复按键结果2
        恢复按键结果3
        Ini文件检查结果1
        Ini文件检查结果2
        Ini文件检查结果3
        Json格式识别结果1
        Json格式识别结果2
        Json格式识别结果3
        生成空参数表结果1
        生成空参数表结果2
        设置参数值结果1
        设置参数值结果2
        加载参数值结果1
        加载参数值结果2
        本地参数窗口结果1
        本地参数窗口结果2
        本地参数窗口结果3
        本地参数窗口结果4
        本地参数窗口结果5
        密码输入窗口结果1
        密码输入窗口结果2
        密码输入窗口结果3
        密码输入窗口结果4
        密码输入窗口结果5
        远程参数窗口结果1
        远程参数窗口结果2
        写ini文件结果1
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
