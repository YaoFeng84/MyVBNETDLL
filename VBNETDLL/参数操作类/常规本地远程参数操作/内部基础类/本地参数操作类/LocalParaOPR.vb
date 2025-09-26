Public Class LocalParaOPR
    Implements IDisposable
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 【1】、基于LocalParaOPR 和 LocalParaOPR_W类做的进一步封装
    ' 
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Public Structure LocalParaType
        Dim WindowsText() As String '窗口名(索引号0:中文 1:英文)
        Dim WindowsIconFFN As String '窗口图标全文件名
        Dim ParaTable() As ParaTabPage_Base.ParaPageType
    End Structure
    '
    Public Event LocalUserModifyParaSuccessEvent(ByVal tabname As String)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private LocalParaObj As LocalPara = Nothing
    Private LocalParaObj_W As LocalPara_W = Nothing
    Private LocalParaConfig As LocalParaType = Nothing
    '
    Private LocalPara_PPT() As ParaTabPage_Base.ParaPageType = Nothing
    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    Private PLID As LanguageIdOPR.LanguID
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New(ByVal lpt As LocalParaType)
        ParaLangInfoOjb_Init()
        PLID = ParaLangInfoOjb.OutLanguageID()
        LocalParaConfig = lpt
        LocalPara_PPT = lpt.ParaTable
        EnumIni()
        LocalParaObj_Init()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 获取参数值------代码操作接口
    ''' </summary>
    ''' <param name="tname">参数所在的表名</param>
    ''' <param name="pname">参数名</param>
    ''' <returns>参数值，返回空表示获取失败</returns>
    ''' <remarks></remarks>
    Public Function GetParaValue(ByVal tname As String, ByVal pname As String) As String
        GetParaValue = LocalParaObj.GetParaValue(tname, pname)
    End Function

    ''' <summary>
    ''' 设置参数值------代码操作接口
    ''' </summary>
    ''' <param name="tname">参数所在的表名</param>
    ''' <param name="pname">参数名</param>
    ''' <param name="pvalue">参数值</param>
    ''' <returns>"OK":设置成功 其他值:设置失败原因</returns>
    ''' <remarks></remarks>
    Public Function SetParaValue(ByVal tname As String, ByVal pname As String, ByVal pvalue As String) As String
        SetParaValue = LocalParaObj.SetParaValue(tname, pname, pvalue)
    End Function

    ''' <summary>
    ''' 参数表恢复出厂值------代码操作接口
    ''' </summary>
    ''' <param name="tabname">待恢复出厂值的表名</param>
    ''' <returns>OK表示恢复成功 其他表示恢复失败</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultValue(ByVal tabname As String) As String
        SetDefaultValue = LocalParaObj.SetTableDefaultValue(tabname)
    End Function

    ''' <summary>
    ''' 参数恢复出厂值------代码操作接口
    ''' </summary>
    ''' <param name="tabname">表名</param>
    ''' <param name="paraname">待恢复出厂值的参数名</param>
    ''' <returns>OK表示恢复成功 其他表示恢复失败</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultValue(ByVal tabname As String, ByVal paraname As String) As String
        SetDefaultValue = LocalParaObj.SetParaDefaultValue(tabname, paraname)
    End Function

    ''' <summary>
    ''' 从文件导入参数
    ''' </summary>
    ''' <param name="ffn">全文件名</param>
    ''' <returns>小于0:表名和文件名找不到 其他值:导入成功的参数个数</returns>
    ''' <remarks>导入参数专用</remarks>
    Public Function InputParaFromFile(ByVal ffn As String) As Integer
        InputParaFromFile = LocalParaObj.InputParaValue(ffn)
    End Function

    ''' <summary>
    ''' 刷新同步参数
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshValue()
        LocalParaObj.Refresh()
    End Sub


    Public Function OutPPT() As ParaTabPage_Base.ParaPageType()
        OutPPT = GetPara_ParaPageType()
    End Function

    ''' <summary>
    ''' 显示参数操作UI窗口-----用户UI操作接口
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub DisplayParaWindows()
        LocalParaObj_W_Init()
        LocalParaObj_W.Show()
    End Sub

    ''' <summary>
    ''' 显示指定参数表的页面
    ''' </summary>
    ''' <param name="tablename">参数表</param>
    ''' <remarks></remarks>
    Public Sub DisplayParaWindows(ByVal tablename() As String)
        LocalParaObj_W_Init(tablename)
        LocalParaObj_W.Show()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    Private Sub EnumIni()
        Dim arrtemp As New ArrayList

        ''高级参数类型串初始化
        'arrtemp.Clear()
        'For Each en As String In System.Enum.GetNames(GetType(高级参数名型))
        '    arrtemp.Add(en)
        'Next
        'For n As Integer = 0 To arrtemp.Count - 2 Step 1
        '    高级参数名型串(n) = arrtemp(n)
        'Next

    End Sub

    '-------------- LocalParaObj相关 ----------
    Private Sub LocalParaObj_Init()
        LocalParaObj_Dispose()
        LocalParaObj = New LocalPara(ParaStructConfig(LocalParaConfig.ParaTable))
    End Sub

    Private Sub LocalParaObj_Dispose()
        If LocalParaObj IsNot Nothing Then
            LocalParaObj.Dispose()
        End If
        LocalParaObj = Nothing
    End Sub

    '-------------- LocalParaObj_W相关 --------
    Private Sub LocalParaObj_W_Init(ByVal tablename() As String)
        LocalParaObj_W_Dispose()
        LocalParaObj_W = New LocalPara_W(ParaStructConfig_W(LocalParaConfig), tablename)
        AddHandler LocalParaObj_W.SaveParaSuccessEvent, AddressOf SaveParaSuccessEvent
    End Sub

    Private Sub LocalParaObj_W_Init()
        LocalParaObj_W_Dispose()
        LocalParaObj_W = New LocalPara_W(ParaStructConfig_W(LocalParaConfig), Nothing)
        AddHandler LocalParaObj_W.SaveParaSuccessEvent, AddressOf SaveParaSuccessEvent
    End Sub

    Private Sub LocalParaObj_W_Dispose()
        If LocalParaObj_W IsNot Nothing Then
            RemoveHandler LocalParaObj_W.SaveParaSuccessEvent, AddressOf SaveParaSuccessEvent
            LocalParaObj_W.Dispose()
        End If
        LocalParaObj_W = Nothing
    End Sub

    '-------------- 
    Private Function ParaStructConfig_W(ByVal paracnf As LocalParaType) As ParaTabPage_Base.LocalParaTable_W
        Dim lpiw As ParaTabPage_Base.LocalParaTable_W
        lpiw.LocalParaTableInf = ParaStructConfig(paracnf.ParaTable)
        lpiw.WindowsIcoFFN = paracnf.WindowsIconFFN
        lpiw.WindowsText = paracnf.WindowsText(PLID)
        ParaStructConfig_W = lpiw
    End Function

    Private Function ParaStructConfig(ByVal paratab() As ParaTabPage_Base.ParaPageType) As ParaTabPage_Base.LocalParaTable()
        Dim lpi(paratab.Length - 1) As ParaTabPage_Base.LocalParaTable '共N张表

        For pin As Integer = 0 To paratab.Length - 1 Step 1
            Dim paraconfigstruct As ParaTabPage_Base.KeyInfConfig
            paraconfigstruct.Key_Write_Name = paratab(pin).WriteKeyName(PLID)
            paraconfigstruct.Key_Write_ImageFFN = paratab(pin).WriteKeyPicFFN
            paraconfigstruct.Key_Read_Name = paratab(pin).ReadKeyName(PLID)
            paraconfigstruct.Key_Read_ImageFFN = paratab(pin).ReadKeyPicFFN
            paraconfigstruct.Key_Default_Name = paratab(pin).DefaultKeyName(PLID)
            paraconfigstruct.Key_Default_ImageFFN = paratab(pin).DefaultKeyPicFFN
            paraconfigstruct.Tabel_Name = paratab(pin).TableName(PLID)
            lpi(pin).IniFFN = paratab(pin).IniName
            lpi(pin).KeyInf = paraconfigstruct
            lpi(pin).ParaPassWord = paratab(pin).PassWord

            ReDim lpi(pin).ParaAttribute(paratab(pin).ParaList.Length - 1)
            For n As Integer = 0 To paratab(pin).ParaList.Length - 1 Step 1
                lpi(pin).ParaAttribute(n).ParaName = paratab(pin).ParaList(n).ParaName
                lpi(pin).ParaAttribute(n).ParaDefaultValue = paratab(pin).ParaList(n).ParaDefaultValue
                lpi(pin).ParaAttribute(n).ParaType = paratab(pin).ParaList(n).ParaType
                lpi(pin).ParaAttribute(n).ParaRange = paratab(pin).ParaList(n).ParaRange
                lpi(pin).ParaAttribute(n).ParaValueCode = paratab(pin).ParaList(n).ParaValueCode
            Next
        Next

        ParaStructConfig = lpi
    End Function

    Private Function GetPara_ParaPageType() As ParaTabPage_Base.ParaPageType()

        Dim lpt() As ParaTabPage_Base.LocalParaTable = LocalParaObj.OutLPT()

        For n As Integer = 0 To LocalPara_PPT.Length - 1 Step 1
            For m As Integer = 0 To LocalPara_PPT(n).ParaList.Length - 1 Step 1
                LocalPara_PPT(n).ParaList(m).ParaValue = lpt(n).ParaAttribute(m).ParaValue
            Next
        Next

        GetPara_ParaPageType = LocalPara_PPT
    End Function

    Private Sub SaveParaSuccessEvent(ByVal tabname As String)
        '用于用户通用UI修改参数后，同步之用
        LocalParaObj.Refresh()
        RaiseEvent LocalUserModifyParaSuccessEvent(tabname)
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

    Private Sub SelfReset()
        LocalParaObj_Dispose()
        LocalParaObj_W_Dispose()
        LocalParaConfig = Nothing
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
