Public Class RemoteParaOPR_B_NIR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 远程参数操作类的【后端】------实例化后，不可以独立运行的类，仅用于配合LParaOPR类运行的!!!
    ' 
    '---------------------------------------------------------------------------------------------------------------------
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '
    Public Event RequestUpdateEvent(ByRef ppt() As ParaTabPage_Base.ParaPageType)
    Public Event RequestDefaultFactoryEvent(ByVal tabname As String, ByRef result As String)
    Public Event RequestSetParaEvent(ByVal tabname As String, ByVal pname As String, ByVal pvalue As String, ByRef result As String)
    '
    Public Event OutDataEvent(ByVal dp() As Byte, ByVal dl As UInteger) '输出数据事件
    Public Event CheckIDSEvent(ByVal ids As String, ByRef result As Boolean) '校验ID串事件
    Public Event ModifySuccessEvent(ByVal tabname As String) '修改成功事件（含写、恢复出厂值成功）
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    '
    Private ParaConfigInf As ParaTabPage_Base.RemoteParaTable_B = Nothing
    '
    'Private LocalParaObje As LocalParaOPR = Nothing '需要本地操作参数的配合
    '
    Private CmdDecodeObj As RemotePara_ATCmdDecode = Nothing
    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    Private PLID As LanguageIdOPR.LanguID
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    '构造函数
    Sub New(ByVal cnf As ParaTabPage_Base.RemoteParaTable_B)
        ParaLangInfoOjb_Init()
        PLID = ParaLangInfoOjb.OutLanguageID()
        ParaConfigInf = cnf
        'LocalParaObje_Init(ParaConfigInf.LocalParaConfig)
        CmdDecodeObj_Init()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 模块输入缓存(从其他地方接收到的数据要传给本类时，则将数据放进这个缓存中)
    ''' </summary>
    ''' <param name="rp">字节数据空间首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="rl">待输入字节数</param>
    ''' <returns>实际写入到输入缓存的字节数</returns>
    ''' <remarks></remarks>
    Public Function InBufferData(ByVal rp() As Byte, ByVal offset As UInteger, ByVal rl As UInteger) As Integer
        InBufferData = 0
        '因为本类的实例只有在参数窗口开启的时候才有效，如果参数操作窗口关闭，本类实例输入缓存是不存在的，这时要考虑不要将上层代码卡住
        'InBufferData = rl '防止本类对象在上层代码被释放后，其值不是Nothing时，上层代码卡住
        'If ReceBuffer IsNot Nothing Then
        '    InBufferData = ReceBuffer.BufferWrite(rp, offset, rl)
        'End If

        If CmdDecodeObj IsNot Nothing Then
            InBufferData = CmdDecodeObj.InData(rp, offset, rl)
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '---------- CmdDecodeObj相关 ---------------
    Private Sub CmdDecodeObj_Init()
        CmdDecodeObj_Dispose()
        Dim cnf As RemotePara_ATCmdDecode.RemotePara_ATCmdDecode_ConfigInf
        cnf.InterBufferMaxSize = ParaConfigInf.OprBufferMaxSize
        cnf.DeadDataSecNum = ParaConfigInf.OprWaitMaxSecNum
        CmdDecodeObj = New RemotePara_ATCmdDecode(cnf)
        AddHandler CmdDecodeObj.RequestAdvanceAllParaEvent, AddressOf RequestAdvanceAllParaEvent
        AddHandler CmdDecodeObj.RequestAllParaEvent, AddressOf RequestAllParaEvent
        AddHandler CmdDecodeObj.RequestDefaultParaCmdEvent, AddressOf RequestDefaultParaCmdEvent
        AddHandler CmdDecodeObj.RequestFactoryAllParaEvent, AddressOf RequestFactoryAllParaEvent
        AddHandler CmdDecodeObj.RequestVersionAllParaEvent, AddressOf RequestVersionAllParaEvent
        AddHandler CmdDecodeObj.RequestSetParaCmdEvent, AddressOf RequestSetParaCmdEvent
    End Sub

    Private Sub CmdDecodeObj_Dispose()
        If CmdDecodeObj IsNot Nothing Then
            RemoveHandler CmdDecodeObj.RequestAdvanceAllParaEvent, AddressOf RequestAdvanceAllParaEvent
            RemoveHandler CmdDecodeObj.RequestAllParaEvent, AddressOf RequestAllParaEvent
            RemoveHandler CmdDecodeObj.RequestDefaultParaCmdEvent, AddressOf RequestDefaultParaCmdEvent
            RemoveHandler CmdDecodeObj.RequestFactoryAllParaEvent, AddressOf RequestFactoryAllParaEvent
            RemoveHandler CmdDecodeObj.RequestVersionAllParaEvent, AddressOf RequestVersionAllParaEvent
            RemoveHandler CmdDecodeObj.RequestSetParaCmdEvent, AddressOf RequestSetParaCmdEvent
            CmdDecodeObj.Dispose()
        End If
        CmdDecodeObj = Nothing
    End Sub

    Private Sub RequestAllParaEvent(ByVal ids As String)
        Dim result As Boolean = False
        RaiseEvent CheckIDSEvent(ids, result)
        If result = True Then
            'ID号正确
            'UpdatePara()
            RaiseEvent RequestUpdateEvent(ParaConfigInf.LocalParaConfig.ParaTable)
            '在ParaConfigInf.LocalParaConfig中查找远程操作等级为用户级的表
            Dim pt() As ParaTabPage_Base.ParaPageType = OutParaPageType(ParaTabPage_Base.AccessPermissionType.UserLevel)
            If pt IsNot Nothing Then
                SendAckGetAllParaData(pt)
            End If
        End If
    End Sub

    Private Sub RequestAdvanceAllParaEvent(ByVal ids As String)
        Dim result As Boolean = False
        RaiseEvent CheckIDSEvent(ids, result)
        If result = True Then
            'ID号正确
            'UpdatePara()
            RaiseEvent RequestUpdateEvent(ParaConfigInf.LocalParaConfig.ParaTable)
            '在ParaConfigInf.LocalParaConfig中查找远程操作等级为用户级的表
            Dim pt() As ParaTabPage_Base.ParaPageType = OutParaPageType(ParaTabPage_Base.AccessPermissionType.AdvanceLevel)
            If pt IsNot Nothing Then
                SendAckGetAllParaData(pt)
            End If
        End If
    End Sub

    Private Sub RequestFactoryAllParaEvent(ByVal ids As String)
        Dim result As Boolean = False
        RaiseEvent CheckIDSEvent(ids, result)
        If result = True Then
            'ID号正确
            'UpdatePara()
            RaiseEvent RequestUpdateEvent(ParaConfigInf.LocalParaConfig.ParaTable)
            '在ParaConfigInf.LocalParaConfig中查找远程操作等级为用户级的表
            Dim pt() As ParaTabPage_Base.ParaPageType = OutParaPageType(ParaTabPage_Base.AccessPermissionType.FactoryLevel)
            If pt IsNot Nothing Then
                SendAckGetAllParaData(pt)
            End If
        End If
    End Sub

    Private Sub RequestVersionAllParaEvent(ByVal ids As String)
        Dim result As Boolean = False
        RaiseEvent CheckIDSEvent(ids, result)
        If result = True Then
            'ID号正确
            'UpdatePara()
            RaiseEvent RequestUpdateEvent(ParaConfigInf.LocalParaConfig.ParaTable)
            '在ParaConfigInf.LocalParaConfig中查找远程操作等级为用户级的表
            Dim pt() As ParaTabPage_Base.ParaPageType = OutParaPageType(ParaTabPage_Base.AccessPermissionType.VersionLevel)
            If pt IsNot Nothing Then
                SendAckGetAllParaData(pt)
            End If
        End If
    End Sub

    Private Sub RequestDefaultParaCmdEvent(ByVal ids As String, ByVal tname As String)
        Dim result As Boolean = False
        RaiseEvent CheckIDSEvent(ids, result)
        If result = True Then
            'ID号正确
            Dim resultstr As String = ""
            RaiseEvent RequestDefaultFactoryEvent(tname, resultstr)
            'If StrComp(SetDefaultValue(tname), "OK", CompareMethod.Text) = 0 Then
            If StrComp(resultstr, "OK", CompareMethod.Text) = 0 Then
                'UpdatePara()
                RaiseEvent RequestUpdateEvent(ParaConfigInf.LocalParaConfig.ParaTable)
                For n As Integer = 0 To ParaConfigInf.LocalParaConfig.ParaTable.Length - 1 Step 1
                    If StrComp(tname, ParaConfigInf.LocalParaConfig.ParaTable(n).TableName(PLID), CompareMethod.Text) = 0 Then
                        SendAckRequestDefaultParaData(ParaConfigInf.LocalParaConfig.ParaTable(n))
                        RaiseEvent ModifySuccessEvent(tname)
                        Exit For
                    End If
                Next
            End If
        End If
    End Sub

    Private Sub RequestSetParaCmdEvent(ByVal ids As String, ByVal setpara As ParaTabPage_Base.SetParaType)
        Dim result As Boolean = False
        RaiseEvent CheckIDSEvent(ids, result)
        If result = True Then
            'ID号正确
            '分别修改设置参数
            Dim resultstr As String = ""
            For pn As Integer = 0 To setpara.ParaName.Length - 1 Step 1
                '分别设置参数，设置成功，在其参数值中写入"OK"，设置失败，在其参数值中写入失败原因
                'setpara.ParaValue(pn) = SetParaValue(setpara.TableName, setpara.ParaName(pn), setpara.ParaValue(pn))
                '
                RaiseEvent RequestSetParaEvent(setpara.TableName, setpara.ParaName(pn), setpara.ParaValue(pn), resultstr)
                setpara.ParaValue(pn) = resultstr
            Next
            '
            SendAckRequestSetParaData(setpara)
            RaiseEvent ModifySuccessEvent(setpara.TableName)
        End If
    End Sub

    '---------------------- 获取参数值相关应答数据 --------------------
    Private Sub SendAckGetAllParaData(ByVal apt() As ParaTabPage_Base.ParaPageType)
        Dim ackstr As String = CmdDecodeObj.ATCmd_AckGetParaCmd & "={"

        For pn As Integer = 0 To apt.Length - 1 Step 1
            If pn > 0 Then
                ackstr &= ","
            End If
            ackstr &= AckSingleTable(pn, apt(pn))
        Next

        ackstr &= ("}" & vbCrLf)
        Dim othobj As New MyDll.OtherFUN
        Dim sd() As Byte = othobj.StringToByte_936(ackstr)
        othobj.Dispose()

        '触发输出数据事件
        RaiseEvent OutDataEvent(sd, sd.Length)

    End Sub

    Private Function AckSingleTable(ByVal tn As Integer, ByVal apt As ParaTabPage_Base.ParaPageType) As String
        Dim str As String = """" & tn.ToString & """:{""" & MyDll.ParaTabPage_Base.参数表关键字类型.TabName.ToString & """:""" & apt.TableName(PLID) & """,""" & MyDll.ParaTabPage_Base.参数表关键字类型.TabContent.ToString & """:["

        For pn As Integer = 0 To apt.ParaList.Length - 1 Step 1
            If pn > 0 Then
                str &= ","
            End If
            str &= AckSinglePara(apt.ParaList(pn))
        Next

        str &= "]}"
        AckSingleTable = str
    End Function

    Private Function AckSinglePara(ByVal para As MyDll.ParaTabPage_Base.IniParaStruct) As String
        Dim str As String = "{"
        str &= ("""" & MyDll.ParaTabPage_Base.参数属性关键字类型.ParaName.ToString & """:""")
        str &= para.ParaName(PLID)
        str &= (""",""" & MyDll.ParaTabPage_Base.参数属性关键字类型.ParaValue.ToString & """:""")
        str &= para.ParaValue
        str &= (""",""" & MyDll.ParaTabPage_Base.参数属性关键字类型.ParaType.ToString & """:""")
        str &= para.ParaType.ToString
        str &= (""",""" & MyDll.ParaTabPage_Base.参数属性关键字类型.ParaRange.ToString & """:")
        If StrComp(para.ParaRange(PLID).ParaRange(0), "", CompareMethod.Text) = 0 Then
            '值范围为空
            'MsgBox("还是空么")
            str &= """"""
        Else
            '值范围非空
            str &= "[{"
            Dim vrange() As String = para.ParaRange(PLID).ParaRange '.Split(",")
            If StrComp(para.ParaType.ToString, MyDll.ParaTabPage_Base.参数值类型关键字类型.SeleContent.ToString, CompareMethod.Text) = 0 Then
                '是选择内容
                For rn As Integer = 0 To vrange.Length - 1 Step 1
                    If rn > 0 Then
                        str &= ","
                    End If
                    str &= ("""" & MyDll.ParaTabPage_Base.参数值范围关键字类型.S.ToString & rn.ToString & """:""" & vrange(rn) & """")
                Next
            Else
                '不是选择内容
                str &= ("""" & MyDll.ParaTabPage_Base.参数值范围关键字类型.Min.ToString & """:""" & vrange(0) & """,")
                str &= ("""" & MyDll.ParaTabPage_Base.参数值范围关键字类型.Max.ToString & """:""" & vrange(1) & """")
            End If
            str &= "}]"
        End If

        str &= (",""" & MyDll.ParaTabPage_Base.参数属性关键字类型.AddInfo.ToString & """:""""}")
        AckSinglePara = str
    End Function

    '根据操作等级输出参数页类型数组
    Private Function OutParaPageType(ByVal ol As Integer) As ParaTabPage_Base.ParaPageType()
        OutParaPageType = Nothing
        If ParaConfigInf.LocalParaConfig.ParaTable.Length > 0 Then
            Dim upn As Integer = 0
            Dim ff(ParaConfigInf.LocalParaConfig.ParaTable.Length - 1) As Boolean
            For pn As Integer = 0 To ParaConfigInf.LocalParaConfig.ParaTable.Length - 1 Step 1
                ff(pn) = False
                If (ParaConfigInf.LocalParaConfig.ParaTable(pn).RemoteOperationLevel And ol) > 0 Then
                    '找到
                    'MsgBox(ParaConfigInf.LocalParaConfig.ParaTable(pn).RemoteOperationLevel.ToString)
                    ff(pn) = True
                    upn += 1
                End If
            Next
            If upn > 0 Then
                '有找到
                Dim result(upn - 1) As ParaTabPage_Base.ParaPageType
                Dim wn As Integer = 0
                For pn As Integer = 0 To ff.Length - 1 Step 1
                    If ff(pn) = True Then
                        result(wn) = ParaConfigInf.LocalParaConfig.ParaTable(pn)
                        wn += 1
                    End If
                Next
                OutParaPageType = result
            End If
        End If
    End Function

    '---------------------- 恢复参数出厂值相关应答数据 --------------
    Private Sub SendAckRequestDefaultParaData(ByVal apt As ParaTabPage_Base.ParaPageType)
        Dim ackstr As String = CmdDecodeObj.ATCmd_AckDefaultParaCmd & "={"

        ackstr &= AckSingleTable(0, apt)

        ackstr &= ("}" & vbCrLf)
        Dim othobj As New MyDll.OtherFUN
        Dim sd() As Byte = othobj.StringToByte_936(ackstr)
        othobj.Dispose()

        '触发输出数据事件
        RaiseEvent OutDataEvent(sd, sd.Length)
    End Sub

    '---------------------- 设置参数值相关应答数据 ------------------
    Private Sub SendAckRequestSetParaData(ByVal setpara As ParaTabPage_Base.SetParaType)
        Dim ackstr As String = CmdDecodeObj.ATCmd_AckSetParaCmd & "={""0"":{""" & ParaTabPage_Base.参数表关键字类型.TabName.ToString & """:""" & setpara.TableName & """,""" & ParaTabPage_Base.参数表关键字类型.TabContent.ToString & """:["

        Try
            If setpara.ParaName.Length <= 0 Or setpara.ParaName.Length <> setpara.ParaValue.Length Or setpara.ParaName.Length <> setpara.AddInf.Length Or setpara.ParaValue.Length <> setpara.AddInf.Length Or
               StrComp(setpara.TableName, "", CompareMethod.Text) = 0 Then
                Exit Sub
            End If
        Catch ex As Exception
            Exit Sub
        End Try

        '统计参数设置错误个数
        Dim errflag(setpara.ParaName.Length - 1) As Boolean
        Dim errnum As Integer = 0
        For pn As Integer = 0 To setpara.ParaName.Length - 1 Step 1
            errflag(pn) = False
            If StrComp("OK", setpara.ParaValue(pn), CompareMethod.Text) <> 0 Then
                errflag(pn) = True
                errnum += 1
            End If
        Next

        If errnum = 0 Then
            '无错
            ackstr &= "{"""
            ackstr &= ParaTabPage_Base.参数属性关键字类型.ParaName.ToString
            ackstr &= (""":"""",""")
            ackstr &= ParaTabPage_Base.参数属性关键字类型.ParaValue.ToString
            ackstr &= (""":"""",""")
            ackstr &= ParaTabPage_Base.参数属性关键字类型.AddInfo.ToString
            ackstr &= (""":""""}")
        Else
            '有错误的
            errnum = 0
            For pn As Integer = 0 To setpara.ParaName.Length - 1 Step 1
                If errflag(pn) = True Then
                    '取出错误的参数名 和 参数值（错误原因）
                    If errnum > 0 Then
                        ackstr &= ","
                    End If
                    ackstr &= "{"""
                    ackstr &= ParaTabPage_Base.参数属性关键字类型.ParaName.ToString
                    ackstr &= (""":""" & setpara.ParaName(pn) & """,""")
                    ackstr &= ParaTabPage_Base.参数属性关键字类型.ParaValue.ToString
                    ackstr &= (""":""" & setpara.ParaValue(pn) & """,""")
                    ackstr &= ParaTabPage_Base.参数属性关键字类型.AddInfo.ToString
                    ackstr &= (""":""" & setpara.AddInf(pn) & """}")
                    errnum += 1
                End If
            Next
        End If


        ackstr &= ("]}}" & vbCrLf)
        Dim othobj As New MyDll.OtherFUN
        Dim sd() As Byte = othobj.StringToByte_936(ackstr)
        othobj.Dispose()

        '触发输出数据事件
        RaiseEvent OutDataEvent(sd, sd.Length)

    End Sub


    '---------------- LocalParaObje相关 -----------------
    'Private Sub LocalParaObje_Init(ByVal lpt As MyDll.LocalParaOPR.LocalParaType)
    '    LocalParaObje_Dispose()
    '    LocalParaObje = New MyDll.LocalParaOPR(lpt)
    'End Sub

    'Private Sub LocalParaObje_Dispose()
    '    If LocalParaObje IsNot Nothing Then
    '        LocalParaObje.Dispose()
    '    End If
    '    LocalParaObje = Nothing
    'End Sub

    ''将参数值更新到ParaConfigInf.LocalParaConfig里----提供远程获取参数前调用
    'Private Sub UpdatePara()
    '    For n As Integer = 0 To ParaConfigInf.LocalParaConfig.ParaTable.Length - 1 Step 1
    '        '遍历每张表
    '        'If (ParaConfigInf.LocalParaConfig.ParaTable(n).RemoteOperationLevel And ol) > 0 Then
    '        '根据等级找出要更新的表
    '        Dim tname As String = ParaConfigInf.LocalParaConfig.ParaTable(n).TableName(PLID)
    '        For pn As Integer = 0 To ParaConfigInf.LocalParaConfig.ParaTable(n).ParaList.Length - 1 Step 1
    '            '每个参数
    '            ParaConfigInf.LocalParaConfig.ParaTable(n).ParaList(pn).ParaValue = GetParaValue(tname, ParaConfigInf.LocalParaConfig.ParaTable(n).ParaList(pn).ParaName(PLID))
    '        Next
    '        'End If
    '    Next
    'End Sub

    ''获取参数值---代码操作
    'Private Function GetParaValue(ByVal tname As String, ByVal pname As String) As String
    '    GetParaValue = LocalParaObje.GetParaValue(tname, pname)
    'End Function

    ''设置参数值---代码操作
    'Private Function SetParaValue(ByVal tname As String, ByVal pname As String, ByVal pvalue As String) As String
    '    SetParaValue = LocalParaObje.SetParaValue(tname, pname, pvalue)
    'End Function

    ''设置出厂值---代码操作
    'Private Function SetDefaultValue(ByVal tname As String) As String
    '    SetDefaultValue = LocalParaObje.SetDefaultValue(tname)
    'End Function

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
        CmdDecodeObj_Dispose()
        'LocalParaObje_Dispose()
        ParaConfigInf = Nothing
        ParaLangInfoOjb_Dispose()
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
