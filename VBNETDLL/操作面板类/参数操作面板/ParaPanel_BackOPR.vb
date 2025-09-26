Public Class ParaPanel_BackOPR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '【1】、新版的参数操作库的后台类
    '【2】、固定使用UTF-8编码来进行收发通信
    '【3】、支持.ini和.xml格式的文件(.xml格式的文件，所使用的编码同第【2】点一致)
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 获取结构信息事件
    ''' </summary>
    ''' <param name="pwtn">密码 或 表名</param>
    ''' <param name="pwtnflag">True:表示pwtn是密码 False:表示pwtn是表名</param>
    ''' <remarks></remarks>
    Public Event Struct_GetStructEvent(ByVal pwtn As String, ByVal pwtnflag As Boolean) 'pwtnflag:表示pwtn的信息
    Public Event Para_ReadBaseTableNameEvent(ByVal tablename As String)
    Public Event Para_ReadBasePassWordEvent(ByVal password As String)
    Public Event Para_RestoreEvent(ByVal tablename As String)
    Public Event Para_FunKeyEvent(ByVal tablename As String, ByVal keyid As String)
    Public Event Para_WriteEvent(ByVal tablename As String, ByVal paraname() As String, ByVal paravalue() As String)
    '
    ''' <summary>
    ''' 启动扫描事件
    ''' </summary>
    ''' <param name="tablename">表名字符串</param>
    ''' <param name="startresult">启动结果(True:启动成功 False:启动失败)</param>
    ''' <remarks></remarks>
    Public Event Scan_StartScanfEvent(ByVal tablename As String, ByRef startresult As Boolean)

    ''' <summary>
    ''' 获取扫描信息事件
    ''' </summary>
    ''' <param name="tablename">表名字符串</param>
    ''' <param name="scanfstatus">扫描状态(True:继续扫描  False:停止扫描了)</param>
    ''' <param name="scanfinfo">扫描信息结果</param>
    ''' <remarks></remarks>
    Public Event Scan_GetScanfInfoEvent(ByVal tablename As String, ByRef scanfstatus As Boolean, ByRef scanfinfo() As ParaPanel_TypeDefOPR.ScanfItemType)

    ''' <summary>
    ''' 停止扫描事件
    ''' </summary>
    ''' <param name="tablename">表名字符串</param>
    ''' <remarks></remarks>
    Public Event Scan_StopScanfEvent(ByVal tablename As String)

    '
    Public Event DataOutputEvent(ByVal dp() As Byte, ByVal dl As UInteger)
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private ReadOnly ReceSendBufferMaxSize As UInteger = (1024 * 1024) '收发缓存最大字节数
    '
    Private ReceBuffer As BufferOPR = Nothing
    '
    Private ReceProcessThread As System.Threading.Thread = Nothing
    Private ReceProcessThreadLoopFlag As Boolean = False
    '
    Private LocalParaInfo As ParaPanel_TypeDefOPR.LocalParaInfoType = Nothing
    Private ParaSecName As String = "ParaSecName" 'Ini参数文件的段名
    '
    Private IniFileExternName As String = ".ini"
    Private XmlFileExternName As String = ".xml"
    '

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------

    Public Sub New(ByVal lpi As ParaPanel_TypeDefOPR.LocalParaInfoType)
        LocalParaInfo = lpi
        If LocalParaInfo.EnableFlag = True Then
            FilePVToLPIPV()
        End If
        ReceBuffer_Init()
        ReceProcessThread_InitAndStart()
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 接收面板数据通道
    ''' </summary>
    ''' <param name="dp">面板数据首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="dl">数据字节数</param>
    ''' <returns>实际接收字节数</returns>
    ''' <remarks></remarks>
    Public Function DataInput(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As UInteger
        Dim result As UInteger = dl

        If dl > 0 And ReceBuffer IsNot Nothing Then
            '有数据，且窗口已开启，且接收缓存存在
            result = ReceBuffer.BufferWrite(dp, offset, dl)
        End If

        Return result
    End Function


    '=============== 以下是当LocalParaInfo为Nothing时，所使用的接口 ======================
    '设置参数窗体的结构信息（中文操作可以不设置，采用默认的，但是其他语种 或 想要调整结构显示信息的，请进行设置）
    Public Function SetStructInfo(ByVal strinf As ParaPanel_TypeDefOPR.FormStructType) As String
        Dim str As String = ",""" & ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString() & """:{"
        str &= GenerateAckFormStructStr(strinf)
        str &= "}"
        'MsgBox(str)
        OutputData(str)
        Return ""
    End Function

    '设置参数类型页面的结构信息（中文操作可以不设置，采用默认的，但是其他语种 或 想要调整结构显示信息的，请进行设置）
    Public Function SetStructInfo(ByVal strinf As ParaPanel_TypeDefOPR.ParaStructType) As String
        Dim str As String = ",""" & ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString() & """:{"
        str &= GenerateAckParaStructStr(strinf)
        str &= "}"
        OutputData(str)
        Return ""
    End Function

    '设置密码窗体的结构信息（中文操作可以不设置，采用默认的，但是其他语种 或 想要调整结构显示信息的，请进行设置）
    Public Function SetStructInfo(ByVal strinf As ParaPanel_TypeDefOPR.PaWdStructType) As String
        Dim str As String = ",""" & ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString() & """:{"
        str &= GenerateAckPsWdStructStr(strinf)
        str &= "}"
        OutputData(str)
        Return ""
    End Function

    '应答操作结果状态的接口
    Public Function SetParaInfo(ByVal infstr As String) As String
        Dim str As String = "," & GenerateAckResultStr(infstr)
        OutputData(str)
        Return ""
    End Function

    '应答参数表名及首张表内容的接口
    Public Function SetParaInfo(ByVal tablename() As String, ByVal tabletype() As String, ByVal parainf() As ParaPanel_TypeDefOPR.ParaItemType) As String
        Dim str As String = "," & GenerateAckParaTableStr(tablename, tabletype, parainf)
        OutputData(str)
        Return ""
    End Function






    '=============== 以下是当LocalParaInfo有内容时，所使用的接口，也是代码操作接口 ======================
    ''' <summary>
    ''' 获取参数值
    ''' </summary>
    ''' <param name="tname">参数表名</param>
    ''' <param name="pname">参数名</param>
    ''' <returns>返回对应的参数值</returns>
    ''' <remarks></remarks>
    Public Function GetParaValue(ByVal tname As String, ByVal pname As String) As String
        If LocalParaInfo.EnableFlag = True Then
            Dim lid As UInteger = GetLanguID()
            For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                If StrComp(tname, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                    For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(tn).ParaItemInfo.Length - 1 Step 1
                        If StrComp(pname, LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(pn).ParaName(lid), CompareMethod.Text) = 0 Then
                            Return LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(pn).ParaValue
                            Exit For
                        End If
                    Next
                    Exit For
                End If
            Next
        End If
        Return ""
    End Function

    ''' <summary>
    ''' 设置参数值
    ''' </summary>
    ''' <param name="tname">参数表名</param>
    ''' <param name="pname">参数名</param>
    ''' <param name="pvalue">参数值</param>
    ''' <returns>空:设置成功 NG:未找到具体参数 其他:不成功原因</returns>
    ''' <remarks></remarks>
    Public Function SetParaValue(ByVal tname As String, ByVal pname As String, ByVal pvalue As String) As String
        If LocalParaInfo.EnableFlag = True Then
            Dim lid As UInteger = GetLanguID()
            For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                If StrComp(tname, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                    For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(tn).ParaItemInfo.Length - 1 Step 1
                        If StrComp(pname, LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(pn).ParaName(lid), CompareMethod.Text) = 0 Then
                            If ParaValueCheckAndWrite(pvalue, tn, pn) = True Then
                                '更新参数内存成功
                                '内存-->文件
                                LPIPVToFilePV(tn)
                                '
                                Return ""
                            Else
                                '非法
                                Return LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(pn).ErrTip(lid)
                            End If
                            Exit For
                        End If
                    Next
                    Exit For
                End If
            Next
        End If
        Return "NG"
    End Function

    ''' <summary>
    ''' 恢复出厂值
    ''' </summary>
    ''' <param name="tname">待恢复出厂值的参数表名</param>
    ''' <returns>NG:恢复失败 空:恢复成功</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultValue(ByVal tname As String) As String
        If LocalParaInfo.EnableFlag = True Then
            Dim lid As UInteger = GetLanguID()
            For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                If StrComp(tname, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                    '默认值-->内存
                    DefaultPVToLPIPV(tn)
                    '内存-->文件
                    LPIPVToFilePV(tn)
                    '
                    Return ""
                    Exit For
                End If
            Next
        End If
        Return "NG"
    End Function

    ''' <summary>
    ''' 从文件导入参数，注意是通过文件名和扩展来定位参数表并导入的
    ''' 目的是为了防止导入的参数被破坏时，能够及时识别出来
    ''' </summary>
    ''' <param name="ffn">待导入的全文件</param>
    ''' <returns>小于0:导入失败或文件不存在  其他值:导入成功的参数个数</returns>
    ''' <remarks></remarks>
    Public Function InputLocalParaFromFile(ByVal ffn As String) As Integer
        If LocalParaInfo.EnableFlag = False Then
            Return -1
        End If

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            Return -2
        End If

        For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
            If StrComp(System.IO.Path.GetFileName(LocalParaInfo.ParaPageInfo(tn).FullFileName), System.IO.Path.GetFileName(ffn), CompareMethod.Text) = 0 Then
                '找到参数表
                Dim inputnum As Integer = 0
                Dim readstr As String = ""

                '判断文件扩展名
                If StrComp(LCase(System.IO.Path.GetExtension(ffn)), XmlFileExternName, CompareMethod.Text) = 0 Then
                    '.xml文件
                    Dim xmlobj As New XmlParaOPR(ParaPanel_TypeDefOPR.EncodeStr)
                    For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(tn).ParaItemInfo.Length - 1 Step 1
                        '共有这些参数
                        With LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(pn)

                            Dim strarr() As String = xmlobj.ReadElementFromXml(ffn, ParaSecName, .ParaValueCode)
                            If strarr IsNot Nothing Then
                                readstr = strarr(0)
                                '读到
                                '判断合法性
                                If ParaValueCheckAndWrite(readstr, tn, pn) = True Then
                                    '合法参数(已更新到内存)
                                    inputnum += 1 '导入个数加1
                                End If
                            End If
                            'If xmlobj.ReadElementFromXml(ParaSecName, .ParaValueCode, readstr, ffn) = True Then
                            '    '读到
                            '    '判断合法性
                            '    If ParaValueCheckAndWrite(readstr, tn, pn) = True Then
                            '        '合法参数(已更新到内存)
                            '        inputnum += 1 '导入个数加1
                            '    End If
                            'End If
                        End With
                    Next
                    xmlobj.Dispose()

                ElseIf StrComp(LCase(System.IO.Path.GetExtension(ffn)), IniFileExternName, CompareMethod.Text) = 0 Then
                    '.ini文件
                    Dim iniobj As New IniOPR
                    For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(tn).ParaItemInfo.Length - 1 Step 1
                        '共有这些参数
                        With LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(pn)
                            readstr = iniobj.GetStrFromINI(ParaSecName, .ParaValueCode, "", ffn)
                            '判断合法性
                            If ParaValueCheckAndWrite(readstr, tn, pn) = True Then
                                '合法参数(已更新到内存)
                                inputnum += 1 '导入个数加1
                            End If
                        End With
                    Next
                    iniobj.Dispose()

                Else
                    '文件扩展名不支持
                    Return -4
                End If

                

                '内存-->文件
                If inputnum > 0 Then
                    '内存-->文件
                    LPIPVToFilePV(tn)
                End If

                '退出
                'Exit For
                Return inputnum
            End If
        Next

        Return -3 '文件名不存在
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '*********** ReceBuffer相关 ****************************
    Private Sub ReceBuffer_Init()
        ReceBuffer_Dispose()
        ReceBuffer = New BufferOPR(ReceSendBufferMaxSize)
        ReceBuffer.BufferReset()
    End Sub

    Private Sub ReceBuffer_Dispose()
        If ReceBuffer IsNot Nothing Then
            ReceBuffer.Dispose()
        End If
        ReceBuffer = Nothing
    End Sub

    '********** ReceProcessThread相关 *********************
    Private Sub ReceProcessThread_InitAndStart()
        ReceProcessThread_Dispose()
        ReceProcessThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ReceProcessThread_Method)) '实例化线程对象
        ReceProcessThread.IsBackground = True '线程后台运行
        ReceProcessThread.Start() '启动线程
    End Sub

    Private Sub ReceProcessThread_Dispose()
        ReceProcessThreadLoopFlag = False
        If ReceProcessThread IsNot Nothing Then
            If ReceProcessThread.IsAlive = True Then
                ReceProcessThread.Abort()
            End If
        End If
        ReceProcessThread = Nothing
    End Sub

    Private Sub ReceProcessThread_Method()
        Dim rd(ReceSendBufferMaxSize) As Byte
        Dim rl As UInteger
        Dim dl As Integer
        Dim jsopr As New JsonOPR
        Dim jsonstr As String
        Dim isMyID As Boolean
        ReceProcessThreadLoopFlag = True


        While ReceProcessThreadLoopFlag = True
            rl = ReceBuffer.BufferRead(False, rd, rd.Length) '预读数据
            If rl = 0 Then
                System.Threading.Thread.Sleep(100)
            Else
                dl = -1
                For rn As Integer = 0 To rl - 1 Step 1
                    If rd(rn) = 0 Or rd(rn) = &HD Or rd(rn) = &HA Then
                        '有结束
                        dl = rn + 1
                        Exit For
                    End If
                Next
                If dl > 0 Then
                    '有找到结束

                    '寻找首个数据为{的位置，防止首个数据不是{
                    Dim offsetn As Integer = FindLeftHua(rd, dl)

                    jsonstr = ""
                    If offsetn >= 0 Then
                        jsonstr = System.Text.Encoding.GetEncoding(ParaPanel_TypeDefOPR.EncodeStr).GetString(rd, offsetn, dl - 1 - offsetn)
                    End If
                    'MsgBox(jsonstr)
                    Dim obj As Object = jsopr.Decoder(jsonstr)



                    '以下是使用指定编码
                    If obj IsNot Nothing Then
                        '合法JSON
                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString()) Is Nothing) Then
                            '没有包含编码信息，非法
                            obj = Nothing
                        Else
                            '有编码信息
                            Dim newencodestr As String = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString()).ToString()
                            If StrComp(newencodestr, ParaPanel_TypeDefOPR.EncodeStr, CompareMethod.Text) <> 0 Then
                                '不是指定的编码 ---使用新的编码重新解析
                                Try
                                    jsonstr = System.Text.Encoding.GetEncoding(newencodestr).GetString(rd, offsetn, dl - 1 - offsetn)
                                    obj = jsopr.Decoder(jsonstr)
                                Catch ex As Exception
                                    obj = Nothing
                                End Try
                            End If
                        End If
                    End If




                    If obj IsNot Nothing Then
                        '合法JSON

                        isMyID = False
                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString()) IsNot Nothing) Then
                            Dim myid As String = obj(ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString()).ToString()
                            If StrComp(myid, "", CompareMethod.Text) = 0 Or StrComp(myid, LocalParaInfo.IDStr, CompareMethod.Text) = 0 Then
                                '如果是空的 或者 ID相等
                                isMyID = True
                            End If
                        End If


                        '此处处理逻辑功能代码
                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString()) IsNot Nothing) And (isMyID = True) Then
                            '-------------- 存在操作信息 --------------
                            Dim oprcmd As String = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString()).ToString()
                            '以下的读、写、恢复操作，采用是先执行，再事件，这样子，上层如果想调用执行后的参数，则是可以正常调用的!!!!
                            If StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.GetParas.ToString(), CompareMethod.Text) = 0 Then
                                '读参数
                                If obj(ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString()) IsNot Nothing Then
                                    '存在PassWord信息
                                    Para_ReadBasePassWord(obj(ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString()).ToString())
                                    RaiseEvent Para_ReadBasePassWordEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString()).ToString())
                                ElseIf obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()) IsNot Nothing Then
                                    '存在TableName信息
                                    Para_ReadBaseTableName(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())
                                    RaiseEvent Para_ReadBaseTableNameEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())
                                End If

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.RestoreParas.ToString(), CompareMethod.Text) = 0 Then
                                '恢复参数
                                If obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()) IsNot Nothing Then
                                    '存在TableName信息
                                    Para_Restore(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())
                                    RaiseEvent Para_RestoreEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())
                                End If

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.FunKeys.ToString(), CompareMethod.Text) = 0 Then
                                '功能键
                                If obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()) IsNot Nothing And
                                   obj(ParaPanel_TypeDefOPR.KeyNameEnum.FunKeyID.ToString()) IsNot Nothing Then
                                    '存在TableName 和 功能键ID 信息
                                    RaiseEvent Para_FunKeyEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString(), obj(ParaPanel_TypeDefOPR.KeyNameEnum.FunKeyID.ToString()).ToString())
                                End If

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.SetParas.ToString(), CompareMethod.Text) = 0 Then
                                '写参数
                                If obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()) IsNot Nothing And
                                   obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()) IsNot Nothing Then
                                    '存在TableName 和 ParaTable 信息

                                    Try
                                        Dim pnum As Integer = CInt(obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).count)
                                        If pnum > 0 Then
                                            Dim pname(pnum - 1) As String
                                            Dim pvalue(pnum - 1) As String

                                            For n As Integer = 0 To pnum - 1 Step 1
                                                pname(n) = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(n)(ParaPanel_TypeDefOPR.KeyNameEnum.PName.ToString()).ToString()
                                                pvalue(n) = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(n)(ParaPanel_TypeDefOPR.KeyNameEnum.PValue.ToString()).ToString()
                                            Next

                                            Para_Write(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString(), pname, pvalue)
                                            RaiseEvent Para_WriteEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString(), pname, pvalue)
                                        End If
                                    Catch ex As Exception
                                    End Try

                                End If

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.GetStruct.ToString(), CompareMethod.Text) = 0 Then
                                '获取结构信息
                                If obj(ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString()) IsNot Nothing Then
                                    '存在PassWord信息
                                    Struct_GetStruct(obj(ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString()).ToString(), True)
                                    RaiseEvent Struct_GetStructEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString()).ToString(), True)
                                ElseIf obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()) IsNot Nothing Then
                                    '存在TableName信息
                                    Struct_GetStruct(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString(), False)
                                    RaiseEvent Struct_GetStructEvent(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString(), False)
                                End If

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.StartGetSignals.ToString(), CompareMethod.Text) = 0 Then
                                '开始获取信号信息
                                Scanf_StartGetSignals(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.GetSignals.ToString(), CompareMethod.Text) = 0 Then
                                '获取信号信息
                                Scanf_GetSignals(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())

                            ElseIf StrComp(oprcmd, ParaPanel_TypeDefOPR.OperationEnum.StopGetSignals.ToString(), CompareMethod.Text) = 0 Then
                                '停止获取信号信息
                                Scanf_StopGetSignals(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).ToString())

                            End If

                        End If

                    End If

                    ReceBuffer.BufferReadPM(dl) '删除dl字节数据
                End If
            End If
                'Threading.Thread.Sleep(1)
        End While

        jsopr.Dispose()

    End Sub

    '*********************************************************
    '返回Ture:表示已处理  False:表示未处理

    'pwtnflag:True表示密码 False表示表名
    Private Function Struct_GetStruct(ByVal pwtn As String, ByVal pwtnflag As Boolean) As Boolean
        If LocalParaInfo.EnableFlag = True Then
            Dim lid As UInteger = GetLanguID()

            '--------- 生成结构信息 -----------------------------
            Dim str As String = ",""" & ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString() & """:{"


            '------- form结构 -----------------------------------------------------
            Dim formstruct As ParaPanel_TypeDefOPR.FormStructType = Nothing
            If LocalParaInfo.WindowsText IsNot Nothing Then
                formstruct.WindowText = LocalParaInfo.WindowsText(lid)
            End If
            If LocalParaInfo.WindowsIconFFN IsNot Nothing Then
                formstruct.WindowLogoFFN = LocalParaInfo.WindowsIconFFN
            End If
            If LocalParaInfo.ExtBtnName IsNot Nothing Then
                formstruct.ExtBtnName = LocalParaInfo.ExtBtnName(lid)
            End If
            If LocalParaInfo.ExtBtnPicFFN IsNot Nothing Then
                formstruct.ExtBtnPicFFN = LocalParaInfo.ExtBtnPicFFN
            End If
            If LocalParaInfo.BusyTip IsNot Nothing Then
                formstruct.BusyTipStr = LocalParaInfo.BusyTip(lid)
            End If
            str &= GenerateAckFormStructStr(formstruct)
            str &= ","



            '------- para结构 -----------------------------------------------------
            Dim parastruct As ParaPanel_TypeDefOPR.ParaStructType = Nothing
            If LocalParaInfo.Para_ParaNameColName IsNot Nothing Then
                parastruct.Para_ColName1 = LocalParaInfo.Para_ParaNameColName(lid)
            End If
            If LocalParaInfo.Para_ParaValueColName IsNot Nothing Then
                parastruct.Para_ColName2 = LocalParaInfo.Para_ParaValueColName(lid)
            End If
            If LocalParaInfo.Para_NoModifyTip IsNot Nothing Then
                parastruct.Para_NoModifyTipStr = LocalParaInfo.Para_NoModifyTip(lid)
            End If
            If LocalParaInfo.Para_ReadBtnName IsNot Nothing Then
                parastruct.Para_ReadBtnName = LocalParaInfo.Para_ReadBtnName(lid)
            End If
            If LocalParaInfo.Para_WriteBtnName IsNot Nothing Then
                parastruct.Para_WriteBtnName = LocalParaInfo.Para_WriteBtnName(lid)
            End If
            If LocalParaInfo.Para_DefaultBtnName IsNot Nothing Then
                parastruct.Para_RestorBtnName = LocalParaInfo.Para_DefaultBtnName(lid)
            End If
            If LocalParaInfo.Para_RestoreOprTip IsNot Nothing Then
                parastruct.Para_RestorTipStr = LocalParaInfo.Para_RestoreOprTip(lid)
            End If
            str &= GenerateAckParaStructStr(parastruct)
            str &= ","



            '------- scan结构 -----------------------------------------------------
            Dim scanfstruct As ParaPanel_TypeDefOPR.ScanfStructType = Nothing
            If LocalParaInfo.Scan_NameColName IsNot Nothing Then
                scanfstruct.Scan_ColName1 = LocalParaInfo.Scan_NameColName(lid)
            End If
            If LocalParaInfo.Scan_ValueColName IsNot Nothing Then
                scanfstruct.Scan_ColName2 = LocalParaInfo.Scan_ValueColName(lid)
            End If
            If LocalParaInfo.Scan_ScanfBtnName_Start IsNot Nothing Then
                scanfstruct.Scan_ScanfBtnName_Start = LocalParaInfo.Scan_ScanfBtnName_Start(lid)
            End If
            If LocalParaInfo.Scan_ScanfBtnName_Stop IsNot Nothing Then
                scanfstruct.Scan_ScanfBtnName_Stop = LocalParaInfo.Scan_ScanfBtnName_Stop(lid)
            End If
            If LocalParaInfo.Scan_WriteBtnName IsNot Nothing Then
                scanfstruct.Scan_WriteBtnName = LocalParaInfo.Scan_WriteBtnName(lid)
            End If
            If LocalParaInfo.Scan_DisHideBtnName IsNot Nothing Then
                scanfstruct.Scan_DisHideBtnName = LocalParaInfo.Scan_DisHideBtnName(lid)
            End If
            If LocalParaInfo.Scan_NameInputTip IsNot Nothing Then
                scanfstruct.Scan_NameInputTip = LocalParaInfo.Scan_NameInputTip(lid)
            End If
            If LocalParaInfo.Scan_NameInputFreeTip IsNot Nothing Then
                scanfstruct.Scan_NameInputFreeTip = LocalParaInfo.Scan_NameInputFreeTip(lid)
            End If
            If LocalParaInfo.Scan_PWInputTip IsNot Nothing Then
                scanfstruct.Scan_PWInputTip = LocalParaInfo.Scan_PWInputTip(lid)
            End If
            str &= GenerateAckScanStructStr(scanfstruct)
            str &= ","



            '------- pswd结构 -----------------------------------------------------
            Dim pawdstruct As ParaPanel_TypeDefOPR.PaWdStructType = Nothing
            If LocalParaInfo.PW_WindowsText IsNot Nothing Then
                pawdstruct.WindowText = LocalParaInfo.PW_WindowsText(lid)
            End If
            If LocalParaInfo.PW_WindowsIconFFN IsNot Nothing Then
                pawdstruct.WindowLogoFFN = LocalParaInfo.PW_WindowsIconFFN
            End If
            If LocalParaInfo.PW_TipLabText IsNot Nothing Then
                pawdstruct.TipLabelName = LocalParaInfo.PW_TipLabText(lid)
            End If
            If LocalParaInfo.PW_YesBtnName IsNot Nothing Then
                pawdstruct.YesBtnName = LocalParaInfo.PW_YesBtnName(lid)
            End If
            If LocalParaInfo.PW_NoBtnName IsNot Nothing Then
                pawdstruct.NoBtnName = LocalParaInfo.PW_NoBtnName(lid)
            End If
            If LocalParaInfo.PW_DisHideBtnName IsNot Nothing Then
                pawdstruct.DispHideBtnName = LocalParaInfo.PW_DisHideBtnName(lid)
            End If
            If LocalParaInfo.PW_InputOldPasswordTip IsNot Nothing Then
                pawdstruct.InputOldPasswordTipLabelName = LocalParaInfo.PW_InputOldPasswordTip(lid)
            End If
            If LocalParaInfo.PW_InputNewPasswordTip IsNot Nothing Then
                pawdstruct.InputNewPasswordTipLabelName = LocalParaInfo.PW_InputNewPasswordTip(lid)
            End If
            If LocalParaInfo.PW_OldPasswordErrorTip IsNot Nothing Then
                pawdstruct.OldPasswordErrorTipName = LocalParaInfo.PW_OldPasswordErrorTip(lid)
            End If
            str &= GenerateAckPsWdStructStr(pawdstruct)

            '
            str &= "}"







            '-------- 生成表名 和 参数表信息 ----------------
            str &= ","
            Dim tname() As String = Nothing
            Dim ttype() As String = Nothing
            Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = Nothing
            If pwtnflag = True Then
                '密码
                If (CheckPassword(pwtn, tname, ttype, parainf) = True) Then
                    '密码正确
                    str &= GenerateAckParaTableStr(tname, ttype, parainf)
                Else
                    '密码错误
                    str &= GenerateAckResultStr(LocalParaInfo.PW_ErrTip(lid))
                End If
            Else
                '表名
                If (CheckTableName(pwtn, tname, ttype, parainf) = True) Then
                    '表名正确
                    str &= GenerateAckParaTableStr(tname, ttype, parainf)
                Else
                    '表名错误
                    str &= GenerateAckResultStr(LocalParaInfo.Para_TableNameErrorTip(lid))
                End If
            End If


            '-------- 输出最终信息 --------------------------
            OutputData(str)
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Para_ReadBasePassWord(ByVal passwordstr As String) As Boolean
        If LocalParaInfo.EnableFlag = True Then
            'If LocalParaInfo.ParaPageInfo IsNot Nothing Then
            '语言ID
            Dim lid As UInteger = GetLanguID()

            ''先寻找密码正确项
            'Dim firstpn As Integer = -1
            'Dim tnarrlist As New ArrayList
            'tnarrlist.Clear()
            'For pn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
            '    If StrComp(LocalParaInfo.ParaPageInfo(pn).PassWord, passwordstr, CompareMethod.Text) = 0 Then
            '        '密码正确
            '        tnarrlist.Add(LocalParaInfo.ParaPageInfo(pn).TableName(lid))
            '        If firstpn = -1 Then
            '            firstpn = pn
            '        End If
            '    End If
            'Next
            ''判断密码正确项数
            'If firstpn >= 0 Then
            '    '有首张表名索引号----表示有找到密码
            '    '整理表名数组
            '    Dim tname(tnarrlist.Count - 1) As String
            '    For pn As Integer = 0 To tnarrlist.Count - 1 Step 1
            '        tname(pn) = tnarrlist(pn)
            '    Next
            '    '整理输出第firstpn张的参数信息
            '    Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = OutParaItemArray(firstpn, lid)
            '    '
            '    'MsgBox(tname(0))
            '    SetParaInfo(tname, parainf)
            'Else
            '    '无首张表名索引号----表示密码出错了
            '    SetParaInfo(LocalParaInfo.PW_ErrTip(lid))
            'End If

            Dim tname() As String = Nothing
            Dim ttype() As String = Nothing
            Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = Nothing
            Dim str As String = ","
            If (CheckPassword(passwordstr, tname, ttype, parainf) = True) Then
                '密码正确
                str &= GenerateAckParaTableStr(tname, ttype, parainf)
            Else
                '密码错误
                str &= GenerateAckResultStr(LocalParaInfo.PW_ErrTip(lid))
            End If
            '-------- 输出最终信息 --------------------------
            OutputData(str)
            'End If
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Para_ReadBaseTableName(ByVal tablenamestr As String) As Boolean
        If LocalParaInfo.EnableFlag = True Then
            'If LocalParaInfo.ParaPageInfo IsNot Nothing Then
            '语言ID
            Dim lid As UInteger = GetLanguID()
            '    Dim str As String = ","

            '    '寻找相同的表名
            '    For pn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
            '        If StrComp(LocalParaInfo.ParaPageInfo(pn).TableName(lid), tablenamestr, CompareMethod.Text) = 0 Then
            '            '表名一样
            '            '整理表名
            '            Dim tname(0) As String
            '            tname(0) = tablenamestr
            '            'MsgBox("读-->" & tablenamestr)
            '            '整理输出第pn张的参数信息
            '            Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = OutParaItemArray(pn, lid)
            '            'MsgBox(parainf(0).ParaName & " :::: " & parainf(0).ParaValue & " ::::: " & LocalParaInfo.ParaPageInfo(pn).ParaItemInfo(0).ParaValue)
            '            '
            '            'SetParaInfo(tname, parainf)
            '            str &= GenerateAckParaTableStr(tname, parainf)
            '            OutputData(str)
            '            Return True
            '        End If
            '    Next
            '    '表名错误
            '    str &= GenerateAckResultStr("表名错了")
            '    OutputData(str)
            'End If

            Dim tname() As String = Nothing
            Dim ttype() As String = Nothing
            Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = Nothing
            Dim str As String = ","
            If CheckTableName(tablenamestr, tname, ttype, parainf) = True Then
                '表名正确
                str &= GenerateAckParaTableStr(tname, ttype, parainf)
            Else
                '表名错误
                str &= GenerateAckResultStr(LocalParaInfo.Para_TableNameErrorTip(lid))
            End If
            '-------- 输出最终信息 --------------------------
            OutputData(str)
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Para_Restore(ByVal tablenamestr As String) As Boolean
        If LocalParaInfo.EnableFlag = True Then
            If LocalParaInfo.ParaPageInfo IsNot Nothing Then
                Dim lid As UInteger = GetLanguID()
                Dim restoreflag As Boolean = False
                For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                    If StrComp(tablenamestr, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                        '默认值 到 ParaValue
                        DefaultPVToLPIPV(tn)
                        'ParaValue 到 文件
                        LPIPVToFilePV(tn)
                        '
                        restoreflag = True
                        Exit For
                    End If
                Next
                '
                Dim str As String = ","
                If restoreflag = True Then
                    '恢复成功
                    'SetParaInfo(LocalParaInfo.Para_RestoreOKTip(lid))

                    Dim tname() As String = Nothing
                    Dim ttype() As String = Nothing
                    Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = Nothing
                    If CheckTableName(tablenamestr, tname, ttype, parainf) = True Then
                        '表名正确
                        str &= GenerateAckParaTableStr(tname, ttype, parainf)
                        str &= ","
                        str &= GenerateAckResultStr(LocalParaInfo.Para_RestoreOKTip(lid))
                    Else
                        '表名错误
                        str &= GenerateAckResultStr(LocalParaInfo.Para_RestoreFailTip(lid))
                    End If
                Else
                    '恢复失败
                    'SetParaInfo(LocalParaInfo.Para_RestoreFailTip(lid))
                    str &= GenerateAckResultStr(LocalParaInfo.Para_RestoreFailTip(lid))
                End If
                '-------- 输出最终信息 --------------------------
                OutputData(str)
            End If
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Para_Write(ByVal tablenamestr As String, ByVal paraname() As String, ByVal paravalue() As String) As Boolean
        If LocalParaInfo.EnableFlag = True Then
            If LocalParaInfo.ParaPageInfo IsNot Nothing And (paraname.Length = paravalue.Length) Then
                '寻找指定表名
                Dim lid As Integer = GetLanguID()
                Dim str As String = ","
                For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                    If StrComp(tablenamestr, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                        '找到要写入的参数表
                        For pn As Integer = 0 To paraname.Length - 1 Step 1
                            '写入每个参数
                            For fpn As Integer = 0 To LocalParaInfo.ParaPageInfo(tn).ParaItemInfo.Length - 1 Step 1
                                '遍历比对每个参数
                                If StrComp(paraname(pn), LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(fpn).ParaName(lid), CompareMethod.Text) = 0 Then
                                    '搜索到参数名
                                    If ParaValueCheckAndWrite(paravalue(pn), tn, fpn) = False Then
                                        '校验失败
                                        '恢复原先被修改的内存的值
                                        FilePVToLPIPV(tn)
                                        '
                                        'SetParaInfo(LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(fpn).ErrTip(lid))
                                        str &= GenerateAckResultStr(LocalParaInfo.ParaPageInfo(tn).ParaItemInfo(fpn).ErrTip(lid))
                                        OutputData(str)
                                        Return LocalParaInfo.EnableFlag
                                    End If
                                    Exit For
                                End If
                            Next
                        Next
                        '内存--写-->文件
                        LPIPVToFilePV(tn)
                        '应答写入成功
                        'SetParaInfo(LocalParaInfo.Para_WriteOKTip(lid))
                        Dim tname() As String = Nothing
                        Dim ttype() As String = Nothing
                        Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = Nothing
                        If CheckTableName(tablenamestr, tname, ttype, parainf) = True Then
                            '表名正确
                            str &= GenerateAckParaTableStr(tname, ttype, parainf)
                        End If
                        str &= ","
                        str &= GenerateAckResultStr(LocalParaInfo.Para_WriteOKTip(lid))
                        '-------- 输出最终信息 --------------------------
                        OutputData(str)
                        Exit For
                    End If
                Next
                '表名错误

            End If
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Scanf_StartGetSignals(ByVal tablenamestr As String)
        If LocalParaInfo.EnableFlag = True Then
            If LocalParaInfo.ParaPageInfo IsNot Nothing Then
                Dim lid As UInteger = GetLanguID()
                Dim findflag As Integer = -1
                For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                    If StrComp(tablenamestr, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                        '
                        findflag = tn
                        Exit For
                    End If
                Next
                '
                Dim str As String = ","
                If findflag >= 0 Then
                    '找到
                    Dim tablename(0) As String
                    Dim tabletype(0) As String
                    tablename(0) = LocalParaInfo.ParaPageInfo(findflag).TableName(lid)
                    tabletype(0) = LocalParaInfo.ParaPageInfo(findflag).TableType

                    '
                    Dim startresult As Boolean = False
                    RaiseEvent Scan_StartScanfEvent(tablename(0), startresult)

                    '
                    If startresult = True Then
                        '启动扫描成功
                        str &= GenerateAckStartGetSignalsStr(tablename, tabletype)
                    Else
                        '启动扫描失败
                        str &= GenerateAckStopGetSignalsStr(tablename, tabletype)
                        '生成不支持操作提示
                        str &= ","
                        str &= GenerateAckResultStr(LocalParaInfo.Scan_NotSupportedTip(lid))
                    End If

                Else
                    '表名失败
                    str &= GenerateAckResultStr(LocalParaInfo.Para_TableNameErrorTip(lid))
                End If


                '-------- 输出最终信息 --------------------------
                OutputData(str)
            End If
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Scanf_GetSignals(ByVal tablenamestr As String)
        If LocalParaInfo.EnableFlag = True Then
            If LocalParaInfo.ParaPageInfo IsNot Nothing Then
                Dim lid As UInteger = GetLanguID()
                Dim findflag As Integer = -1
                For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                    If StrComp(tablenamestr, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                        '
                        findflag = tn
                        Exit For
                    End If
                Next
                '
                Dim str As String = ","
                If findflag >= 0 Then
                    '找到
                    Dim tablename(0) As String
                    Dim tabletype(0) As String
                    tablename(0) = LocalParaInfo.ParaPageInfo(findflag).TableName(lid)
                    tabletype(0) = LocalParaInfo.ParaPageInfo(findflag).TableType

                    '
                    Dim scanfstatus As Boolean = False
                    Dim scanfinfo() As ParaPanel_TypeDefOPR.ScanfItemType = Nothing
                    RaiseEvent Scan_GetScanfInfoEvent(tablename(0), scanfstatus, scanfinfo)
                    str &= GenerateAckGetSignalsStr(tablename, tabletype, scanfstatus, scanfinfo)
                Else
                    '表名失败
                    str &= GenerateAckResultStr(LocalParaInfo.Para_TableNameErrorTip(lid))
                End If

                '-------- 输出最终信息 --------------------------
                OutputData(str)
            End If
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    Private Function Scanf_StopGetSignals(ByVal tablenamestr As String)
        If LocalParaInfo.EnableFlag = True Then
            If LocalParaInfo.ParaPageInfo IsNot Nothing Then
                Dim lid As UInteger = GetLanguID()
                Dim findflag As Integer = -1
                For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                    If StrComp(tablenamestr, LocalParaInfo.ParaPageInfo(tn).TableName(lid), CompareMethod.Text) = 0 Then
                        '
                        findflag = tn
                        Exit For
                    End If
                Next
                '
                Dim str As String = ","
                If findflag >= 0 Then
                    '找到
                    Dim tablename(0) As String
                    Dim tabletype(0) As String
                    tablename(0) = LocalParaInfo.ParaPageInfo(findflag).TableName(lid)
                    tabletype(0) = LocalParaInfo.ParaPageInfo(findflag).TableType
                    '
                    RaiseEvent Scan_StopScanfEvent(tablename(0))
                    str &= GenerateAckStopGetSignalsStr(tablename, tabletype)
                Else
                    '表名失败
                    str &= GenerateAckResultStr(LocalParaInfo.Para_TableNameErrorTip(lid))
                End If


                '-------- 输出最终信息 --------------------------
                OutputData(str)
            End If
        End If
        Return LocalParaInfo.EnableFlag
    End Function

    '*********************************************************
    Private Function GenerateAckFormStructStr(ByVal strinf As ParaPanel_TypeDefOPR.FormStructType) As String
        Dim str As String = """"
        str &= (ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.FormName.ToString() & """:""" & strinf.WindowText & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.FormIcoFFN.ToString() & """:""" & strinf.WindowLogoFFN & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.BusyOprTip.ToString() & """:""" & strinf.BusyTipStr & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ExternBtnPicFFN.ToString() & """:""" & strinf.ExtBtnPicFFN & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ExternBtnName.ToString() & """:""" & strinf.ExtBtnName & """}")
        Return str
    End Function

    Private Function GenerateAckPsWdStructStr(ByVal strinf As ParaPanel_TypeDefOPR.PaWdStructType) As String
        Dim str As String = """"
        str &= (ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.FormName.ToString() & """:""" & strinf.WindowText & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.FormIcoFFN.ToString() & """:""" & strinf.WindowLogoFFN & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.YesBtnName.ToString() & """:""" & strinf.YesBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.NoBtnName.ToString() & """:""" & strinf.NoBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.DisHideBtnName.ToString() & """:""" & strinf.DispHideBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.InputOldPasswordTip.ToString() & """:""" & strinf.InputOldPasswordTipLabelName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.InputNewPasswordTip.ToString() & """:""" & strinf.InputNewPasswordTipLabelName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.OldPasswordErrorTip.ToString() & """:""" & strinf.OldPasswordErrorTipName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.TipLabName.ToString() & """:""" & strinf.TipLabelName & """}")
        Return str
    End Function

    Private Function GenerateAckParaStructStr(ByVal strinf As ParaPanel_TypeDefOPR.ParaStructType) As String
        Dim str As String = """"
        str &= (ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ColName1.ToString() & """:""" & strinf.Para_ColName1 & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ColName2.ToString() & """:""" & strinf.Para_ColName2 & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ReadBtnName.ToString() & """:""" & strinf.Para_ReadBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.WriteBtnName.ToString() & """:""" & strinf.Para_WriteBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.RestoreBtnName.ToString() & """:""" & strinf.Para_RestorBtnName & """,")
        'str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.BusyOprTip.ToString() & """:""" & strinf.Para_BusyTipStr & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.NoModifyTip.ToString() & """:""" & strinf.Para_NoModifyTipStr & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.RestoreTip.ToString() & """:""" & strinf.Para_RestorTipStr & """}")
        Return str
    End Function

    Private Function GenerateAckScanStructStr(ByVal strinf As ParaPanel_TypeDefOPR.ScanfStructType) As String
        Dim str As String = """"
        str &= (ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ColName1.ToString() & """:""" & strinf.Scan_ColName1 & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ColName2.ToString() & """:""" & strinf.Scan_ColName2 & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ScanfBtnName_Start.ToString() & """:""" & strinf.Scan_ScanfBtnName_Start & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.ScanfBtnName_Stop.ToString() & """:""" & strinf.Scan_ScanfBtnName_Stop & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.WriteBtnName.ToString() & """:""" & strinf.Scan_WriteBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.DisHideBtnName.ToString() & """:""" & strinf.Scan_DisHideBtnName & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.NameInputTip.ToString() & """:""" & strinf.Scan_NameInputTip & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.NameInputFreeTip.ToString() & """:""" & strinf.Scan_NameInputFreeTip & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.PWInputTip.ToString() & """:""" & strinf.Scan_PWInputTip & """}")
        Return str
    End Function

    Private Function GenerateAckResultStr(ByVal infstr As String) As String
        Return """" & ParaPanel_TypeDefOPR.KeyNameEnum.ResultInf.ToString() & """:""" & infstr & """"
    End Function

    Private Function GenerateAckTableNameStr(ByVal tablename() As String, ByVal tabletype() As String) As String
        Dim str As String = """" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:["
        For tn As Integer = 0 To tablename.Length - 1 Step 1
            If tn > 0 Then
                str &= ","
            End If
            str &= "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.TName.ToString() & """:""" & tablename(tn) & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TType.ToString() & """:""" & tabletype(tn) & """}"
        Next
        str &= "]"
        Return str
    End Function

    Private Function GenerateAckParaTableStr(ByVal tablename() As String, ByVal tabletype() As String, ByVal parainf() As ParaPanel_TypeDefOPR.ParaItemType) As String
        Dim str As String = ""
        '
        str &= GenerateAckTableNameStr(tablename, tabletype)

        '
        str &= (",""" & ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString() & """:[")
        For pn As Integer = 0 To parainf.Length - 1 Step 1
            If pn > 0 Then
                str &= ","
            End If
            str &= ("{""" & ParaPanel_TypeDefOPR.KeyNameEnum.PName.ToString() & """:""" & parainf(pn).ParaName & """,")
            str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.PValue.ToString() & """:""" & parainf(pn).ParaValue & """,")
            str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.PType.ToString() & """:""" & parainf(pn).ParaType & """,")
            str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.PSele.ToString() & """:")
            If parainf(pn).ParaSele IsNot Nothing Then
                '存在
                str &= "["
                For sn As Integer = 0 To parainf(pn).ParaSele.Length - 1 Step 1
                    If sn > 0 Then
                        str &= ","
                    End If
                    str &= ("""" & parainf(pn).ParaSele(sn) & """")
                Next
                str &= "]"
            Else
                '不存在
                'str &= ("""""")
                str &= ("[]")
            End If
            str &= "}"
        Next
        str &= "]"
        Return str
    End Function

    Private Function GenerateAckStartGetSignalsStr(ByVal tablename() As String, ByVal tabletype() As String)
        Dim str As String = ""
        str &= GenerateAckTableNameStr(tablename, tabletype)
        str &= (",""" & ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.Status.ToString() & """:""" & ParaPanel_TypeDefOPR.KeyNameEnum.Run.ToString() & """,")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.SignalTable.ToString() & """:[]")
        str &= "}"
        'MsgBox(str)
        Return str
    End Function

    Private Function GenerateAckGetSignalsStr(ByVal tablename() As String, ByVal tabletype() As String, ByVal scanfstatus As Boolean, ByVal scanfinfo() As ParaPanel_TypeDefOPR.ScanfItemType)
        Dim str As String = ""
        str &= GenerateAckTableNameStr(tablename, tabletype)
        str &= (",""" & ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.Status.ToString() & """:""")
        If scanfstatus = False Then
            str &= "Stop"
        Else
            str &= ParaPanel_TypeDefOPR.KeyNameEnum.Run.ToString()
        End If
        str &= (""",""" & ParaPanel_TypeDefOPR.KeyNameEnum.SignalTable.ToString() & """:[")

        If scanfinfo IsNot Nothing Then
            If scanfinfo.Length > 0 Then
                For si As Integer = 0 To scanfinfo.Length - 1 Step 1
                    If si > 0 Then
                        str &= ","
                    End If
                    str &= ("{""" & ParaPanel_TypeDefOPR.KeyNameEnum.SName.ToString() & """:""")
                    str &= scanfinfo(si).SignalName
                    str &= (""",""" & ParaPanel_TypeDefOPR.KeyNameEnum.SValue.ToString() & """:""")
                    str &= scanfinfo(si).SignalValue
                    str &= ("""}")
                Next
            End If
        End If

        str &= "]}"
        'MsgBox(str)
        Return str
    End Function

    Private Function GenerateAckStopGetSignalsStr(ByVal tablename() As String, ByVal tabletype() As String)
        Dim str As String = ""
        str &= GenerateAckTableNameStr(tablename, tabletype)
        str &= (",""" & ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString() & """:{")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.Status.ToString() & """:""Stop"",")
        str &= ("""" & ParaPanel_TypeDefOPR.KeyNameEnum.SignalTable.ToString() & """:[]")
        str &= "}"
        'MsgBox(str)
        Return str
    End Function

    '*********************************************************
    Private Function CheckPassword(ByVal passwordstr As String, ByRef tn() As String, ByRef tp() As String, ByRef ptn() As ParaPanel_TypeDefOPR.ParaItemType) As Boolean
        If LocalParaInfo.ParaPageInfo IsNot Nothing Then
            '语言ID
            Dim lid As UInteger = GetLanguID()

            '先寻找密码正确项
            Dim firstpn As Integer = -1
            Dim tnarrlist As New ArrayList
            tnarrlist.Clear()
            Dim tyarrlist As New ArrayList
            tyarrlist.Clear()
            For pn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                If StrComp(LocalParaInfo.ParaPageInfo(pn).PassWord, passwordstr, CompareMethod.Text) = 0 Then
                    '密码正确
                    tnarrlist.Add(LocalParaInfo.ParaPageInfo(pn).TableName(lid))
                    tyarrlist.Add(LocalParaInfo.ParaPageInfo(pn).TableType)
                    If firstpn = -1 Then
                        firstpn = pn
                    End If
                End If
            Next
            '判断密码正确项数
            If firstpn >= 0 Then
                '有首张表名索引号----表示有找到密码
                '整理表名数组
                Dim tname(tnarrlist.Count - 1) As String
                Dim ttype(tnarrlist.Count - 1) As String
                For pn As Integer = 0 To tnarrlist.Count - 1 Step 1
                    tname(pn) = tnarrlist(pn)
                    ttype(pn) = tyarrlist(pn)
                Next
                '整理输出第firstpn张的参数信息
                Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = OutParaItemArray(firstpn, lid)
                '
                'MsgBox(tname(0))
                'SetParaInfo(tname, parainf)
                tn = tname
                tp = ttype
                ptn = parainf
                Return True
            Else
                '无首张表名索引号----表示密码出错了
                'SetParaInfo(LocalParaInfo.PW_ErrTip(lid))
            End If
        End If
        Return False
    End Function

    Private Function CheckTableName(ByVal tablenamestr As String, ByRef tn() As String, ByRef tp() As String, ByRef ptn() As ParaPanel_TypeDefOPR.ParaItemType) As Boolean
        If LocalParaInfo.ParaPageInfo IsNot Nothing Then
            '语言ID
            Dim lid As UInteger = GetLanguID()
            Dim str As String = ","

            '寻找相同的表名
            For pn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
                If StrComp(LocalParaInfo.ParaPageInfo(pn).TableName(lid), tablenamestr, CompareMethod.Text) = 0 Then
                    '表名一样
                    '整理表名
                    Dim tname(0) As String
                    tname(0) = tablenamestr
                    '
                    Dim ttype(0) As String
                    ttype(0) = LocalParaInfo.ParaPageInfo(pn).TableType
                    'MsgBox("读-->" & tablenamestr)
                    '整理输出第pn张的参数信息
                    Dim parainf() As ParaPanel_TypeDefOPR.ParaItemType = OutParaItemArray(pn, lid)
                    'MsgBox(parainf(0).ParaName & " :::: " & parainf(0).ParaValue & " ::::: " & LocalParaInfo.ParaPageInfo(pn).ParaItemInfo(0).ParaValue)
                    '
                    'SetParaInfo(tname, parainf)
                    tn = tname
                    tp = ttype
                    ptn = parainf
                    Return True
                End If
            Next
            '表名错误
        End If
        Return False
    End Function

    '*********************************************************
    '输出数据
    Private Sub OutputData(ByVal str As String)

        str = ParaPanel_TypeDefOPR.ATCMDStr & "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & ParaPanel_TypeDefOPR.EncodeStr & """" & str & "}" & ParaPanel_TypeDefOPR.BackStr
        'MsgBox("后台【" & str & "】")
        Dim strbyte() As Byte = System.Text.Encoding.GetEncoding(ParaPanel_TypeDefOPR.EncodeStr).GetBytes(str)
        Dim resultbyte(strbyte.Length) As Byte
        For mn As Integer = 0 To strbyte.Length - 1 Step 1
            resultbyte(mn) = strbyte(mn)
        Next
        resultbyte(strbyte.Length) = 0
        RaiseEvent DataOutputEvent(resultbyte, resultbyte.Length)
    End Sub

    '在LocalParaInfo中输出指定表索引号的所有的参数信息
    Private Function OutParaItemArray(ByVal ti As UInteger, ByVal lid As Integer) As ParaPanel_TypeDefOPR.ParaItemType()
        Dim parainf(LocalParaInfo.ParaPageInfo(ti).ParaItemInfo.Length - 1) As ParaPanel_TypeDefOPR.ParaItemType
        For pn As Integer = 0 To parainf.Length - 1 Step 1
            parainf(pn).ParaName = LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaName(lid)
            parainf(pn).ParaValue = LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaValue
            parainf(pn).ParaType = LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaType
            parainf(pn).ParaSele = Nothing
            If StrComp(parainf(pn).ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.SeleContent.ToString(), CompareMethod.Text) = 0 Then
                '是选择型参数
                ReDim parainf(pn).ParaSele(LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaRangeInfo(lid).ParaRange.Length - 1)
                For sn As Integer = 0 To parainf(pn).ParaSele.Length - 1 Step 1
                    parainf(pn).ParaSele(sn) = LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaRangeInfo(lid).ParaRange(sn)
                Next
            End If
        Next
        Return parainf
    End Function

    '返回True：校验并更新内存成功    返回False：校验失败
    Private Function ParaValueCheckAndWrite(ByVal valstr As String, ByVal ti As UInteger, ByVal pi As UInteger) As Boolean
        If LocalParaInfo.EnableFlag = True Then
            Dim lid As UInteger = GetLanguID()
            Dim ptype As String = LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi).ParaType

            With LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi)

                If StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.SeleContent.ToString(), CompareMethod.Text) = 0 Then
                    '选择型参数--->比对参数值是否在选项中
                    For si As Integer = 0 To .ParaRangeInfo(lid).ParaRange.Length - 1 Step 1
                        If StrComp(valstr, .ParaRangeInfo(lid).ParaRange(si), CompareMethod.Text) = 0 Then
                            '值在选项中
                            .ParaValue = valstr
                            Return True
                        End If
                    Next

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.InputNumber.ToString(), CompareMethod.Text) = 0 Then
                    '输入数值型参数--->
                    Dim otherobj As New OtherFUN

                    If otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(0)) = True And otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(1)) = True Then
                        '整数型
                        If otherobj.IsInteger(valstr) = False Then
                            otherobj.Dispose()
                            Return False
                        End If
                        otherobj.Dispose()
                        Dim imin As Integer = CInt(.ParaRangeInfo(lid).ParaRange(0))
                        Dim imax As Integer = CInt(.ParaRangeInfo(lid).ParaRange(1))
                        Dim ival As Integer = CInt(valstr)
                        If ival < imin Or ival > imax Then
                            Return False
                        End If

                    ElseIf otherobj.IsDouble(.ParaRangeInfo(lid).ParaRange(0)) = True And otherobj.IsDouble(.ParaRangeInfo(lid).ParaRange(1)) = True Then
                        '浮点型
                        If otherobj.IsDouble(valstr) = False Then
                            otherobj.Dispose()
                            Return False
                        End If
                        otherobj.Dispose()
                        Dim fmin As Double = CDbl(.ParaRangeInfo(lid).ParaRange(0))
                        Dim fmax As Double = CDbl(.ParaRangeInfo(lid).ParaRange(1))
                        Dim fval As Double = CDbl(valstr)
                        If fval < fmin Or fval > fmax Then
                            Return False
                        End If

                    Else
                        '其他
                        otherobj.Dispose()
                        Return False
                    End If

                    .ParaValue = valstr
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.InputMAC.ToString(), CompareMethod.Text) = 0 Then
                    '输入MAC型
                    Dim netobj As New NetOther
                    If netobj.CheckIsNetMAC(valstr) = False Then
                        netobj.Dispose()
                        Return False
                    End If
                    netobj.Dispose()
                    '
                    .ParaValue = valstr
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.InputIP.ToString(), CompareMethod.Text) = 0 Then
                    '输入IP地址型
                    Dim netobj As New NetOther
                    If netobj.CheckIsNetIP(valstr) = False Then
                        netobj.Dispose()
                        Return False
                    End If
                    netobj.Dispose()
                    '
                    .ParaValue = valstr
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.InputCOM.ToString(), CompareMethod.Text) = 0 Then
                    '输入COM型
                    If valstr.Length < 4 Or valstr.Length > 6 Then
                        Return False
                    End If
                    '判断刚开始是否为COM
                    If StrComp(Mid(valstr, 1, 3), "COM", CompareMethod.Text) <> 0 Then
                        Return False
                    End If
                    '判断COM后是否为整数
                    Dim othobj As New OtherFUN
                    If othobj.IsInteger(Mid(valstr, 4, valstr.Length - 3)) = False Then
                        othobj.Dispose()
                        Return False
                    End If
                    othobj.Dispose()
                    '判断整数是否合法，如刚开始不可为0
                    If StrComp(Mid(valstr, 4, 1), "0", CompareMethod.Text) = 0 Then
                        Return False
                    End If
                    '判断串口号是否越界
                    Dim imin As Integer = CInt(.ParaRangeInfo(lid).ParaRange(0))
                    Dim imax As Integer = CInt(.ParaRangeInfo(lid).ParaRange(1))
                    Dim ival As Integer = CInt(Mid(valstr, 4, valstr.Length - 3))
                    If ival < imin Or ival > imax Then
                        Return False
                    End If
                    '
                    .ParaValue = valstr
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.PassWordT.ToString(), CompareMethod.Text) = 0 Then
                    '非校验密码型
                    Dim otherobj As New OtherFUN

                    If otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(0)) = True And otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(1)) = True Then
                        '整数型
                        otherobj.Dispose()

                        Dim imin As Integer = CInt(.ParaRangeInfo(lid).ParaRange(0))
                        Dim imax As Integer = CInt(.ParaRangeInfo(lid).ParaRange(1))
                        Dim ival As Integer = valstr.Length '统计字符个数
                        If ival < imin Or ival > imax Then
                            Return False
                        End If

                    Else
                        '其他
                        otherobj.Dispose()
                        Return False
                    End If

                    .ParaValue = valstr
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.CPassWordT.ToString(), CompareMethod.Text) = 0 Then
                    '校验密码型
                    Dim otherobj As New OtherFUN

                    If otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(0)) = True And otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(1)) = True Then
                        '整数型
                        otherobj.Dispose()

                        Dim imin As Integer = CInt(.ParaRangeInfo(lid).ParaRange(0))
                        Dim imax As Integer = CInt(.ParaRangeInfo(lid).ParaRange(1))
                        Dim ival As Integer = valstr.Length '统计字符个数
                        If ival < imin Or ival > imax Then
                            Return False
                        End If

                    Else
                        '其他
                        otherobj.Dispose()
                        Return False
                    End If

                    .ParaValue = valstr
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.InputContent.ToString(), CompareMethod.Text) = 0 Then
                    '输入内容型
                    Dim otherobj As New OtherFUN

                    If otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(0)) = True And otherobj.IsInteger(.ParaRangeInfo(lid).ParaRange(1)) = True Then
                        '整数型
                        otherobj.Dispose()

                        Dim imin As Integer = CInt(.ParaRangeInfo(lid).ParaRange(0))
                        Dim imax As Integer = CInt(.ParaRangeInfo(lid).ParaRange(1))
                        Dim ival As Integer = valstr.Length '统计字符个数
                        If ival < imin Or ival > imax Then
                            Return False
                        End If

                    Else
                        '其他
                        otherobj.Dispose()
                        Return False
                    End If

                    .ParaValue = valstr
                    Return True


                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.CommandKey.ToString(), CompareMethod.Text) = 0 Then
                    '按钮型--->固定返回True
                    .ParaValue = valstr ''''''''''''''''''''''''''''
                    Return True

                ElseIf StrComp(ptype, ParaPanel_TypeDefOPR.ParaTypeEnum.OnlyRead.ToString(), CompareMethod.Text) = 0 Then
                    '只读型参数--->固定返回True
                    .ParaValue = valstr ''''''''''''''''''''''''''''
                    Return True


                End If

            End With

        End If
        Return False
    End Function

    '********************************************************************
    '------------ 默认值 --> 内存值 相当于读 ---------------------------
    Private Sub DefaultPVToLPIPV()
        For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
            DefaultPVToLPIPV(tn)
        Next
    End Sub

    Private Sub DefaultPVToLPIPV(ByVal ti As UInteger)
        For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(ti).ParaItemInfo.Length - 1 Step 1
            DefaultPVToLPIPV(ti, pn)
        Next
    End Sub

    Private Sub DefaultPVToLPIPV(ByVal ti As UInteger, ByVal pi As UInteger)
        LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi).ParaValue = LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi).ParaDefaultValue(GetLanguID)
        'MsgBox(LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi).ParaValue)
    End Sub

    '------------ 文件值 --> 内存值 相当于读 ---------------------------
    '将所有文件的参数值 读到 LocalParaInfo中
    Private Sub FilePVToLPIPV()
        For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
            FilePVToLPIPV(tn)
        Next
    End Sub

    '将指定索引号表名的文件的参数值 读到 LocalParaInfo中
    Private Sub FilePVToLPIPV(ByVal ti As UInteger)
        For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(ti).ParaItemInfo.Length - 1 Step 1
            FilePVToLPIPV(ti, pn)
        Next
    End Sub

    '
    Private Sub FilePVToLPIPV(ByVal ti As UInteger, ByVal pi As UInteger)
        CheckFileExistAndDefault(ti)
        Dim lid As UInteger = GetLanguID()
        Dim readstr As String = ""

        If StrComp(LCase(System.IO.Path.GetExtension(LocalParaInfo.ParaPageInfo(ti).FullFileName)), XmlFileExternName, CompareMethod.Text) = 0 Then
            Dim xmlobj As New XmlParaOPR(ParaPanel_TypeDefOPR.EncodeStr)
            With LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi)
                Dim strarr() As String = xmlobj.ReadElementFromXml(LocalParaInfo.ParaPageInfo(ti).FullFileName, ParaSecName, .ParaValueCode)
                If strarr IsNot Nothing Then
                    readstr = strarr(0)
                    '判断并更新到内存
                    If ParaValueCheckAndWrite(readstr, ti, pi) = False Then
                        '从文件读到的值是 非法---->使用默认值
                        .ParaValue = .ParaDefaultValue(lid)
                        Dim strarrs() As String = { .ParaValue}
                        xmlobj.WriteElementToXml(ParaSecName, .ParaValueCode, strarrs, LocalParaInfo.ParaPageInfo(ti).FullFileName)
                    End If
                End If

                'xmlobj.ReadElementFromXml(ParaSecName, .ParaValueCode, readstr, LocalParaInfo.ParaPageInfo(ti).FullFileName)
                ''判断并更新到内存
                'If ParaValueCheckAndWrite(readstr, ti, pi) = False Then
                '    '从文件读到的值是 非法---->使用默认值
                '    .ParaValue = .ParaDefaultValue(lid)
                '    xmlobj.WriteElementToXml(ParaSecName, .ParaValueCode, .ParaValue, LocalParaInfo.ParaPageInfo(ti).FullFileName)
                'End If
            End With
            xmlobj.Dispose()

        ElseIf StrComp(LCase(System.IO.Path.GetExtension(LocalParaInfo.ParaPageInfo(ti).FullFileName)), IniFileExternName, CompareMethod.Text) = 0 Then
            Dim iniobj As New IniOPR
            With LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi)
                readstr = iniobj.GetStrFromINI(ParaSecName, .ParaValueCode, .ParaDefaultValue(lid), LocalParaInfo.ParaPageInfo(ti).FullFileName)
                '判断并更新到内存
                If ParaValueCheckAndWrite(readstr, ti, pi) = False Then
                    '从文件读到的值是 非法---->使用默认值
                    .ParaValue = .ParaDefaultValue(lid)
                    iniobj.WriteStrINI(ParaSecName, .ParaValueCode, .ParaValue, LocalParaInfo.ParaPageInfo(ti).FullFileName)
                End If
            End With
            iniobj.Dispose()

        End If


    End Sub

    '------------ 内存值 --> 文件值 相当于写 ---------------------------
    Private Sub LPIPVToFilePV()
        For tn As Integer = 0 To LocalParaInfo.ParaPageInfo.Length - 1 Step 1
            LPIPVToFilePV(tn)
        Next
    End Sub

    Private Sub LPIPVToFilePV(ByVal ti As UInteger)
        For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(ti).ParaItemInfo.Length - 1 Step 1
            LPIPVToFilePV(ti, pn)
        Next
    End Sub

    Private Sub LPIPVToFilePV(ByVal ti As UInteger, ByVal pi As UInteger)
        CheckFileExistAndDefault(ti)

        If StrComp(LCase(System.IO.Path.GetExtension(LocalParaInfo.ParaPageInfo(ti).FullFileName)), XmlFileExternName, CompareMethod.Text) = 0 Then
            Dim xmlobj As New XmlParaOPR(ParaPanel_TypeDefOPR.EncodeStr)
            With LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi)
                Dim strarr() As String = { .ParaValue}
                xmlobj.WriteElementToXml(ParaSecName, .ParaValueCode, strarr, LocalParaInfo.ParaPageInfo(ti).FullFileName)
            End With
            xmlobj.Dispose()

        ElseIf StrComp(LCase(System.IO.Path.GetExtension(LocalParaInfo.ParaPageInfo(ti).FullFileName)), IniFileExternName, CompareMethod.Text) = 0 Then
            Dim iniobj As New IniOPR
            With LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pi)
                iniobj.WriteStrINI(ParaSecName, .ParaValueCode, .ParaValue, LocalParaInfo.ParaPageInfo(ti).FullFileName)
            End With
            iniobj.Dispose()

        End If


    End Sub

    '********************************************************************
    '检查判断指定表索引号的全文件是否存在，如果不存在，则建立并使用默认值
    Private Sub CheckFileExistAndDefault(ByVal ti As UInteger)
        Dim ffn As String = LocalParaInfo.ParaPageInfo(ti).FullFileName
        '
        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            Dim lid As UInteger = GetLanguID()

            If StrComp(LCase(System.IO.Path.GetExtension(ffn)), XmlFileExternName, CompareMethod.Text) = 0 Then
                Dim xmlobj As New XmlParaOPR(ParaPanel_TypeDefOPR.EncodeStr)
                For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(ti).ParaItemInfo.Length - 1 Step 1
                    Dim strarr() As String = {LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaDefaultValue(lid)}
                    xmlobj.WriteElementToXml(ParaSecName, LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaValueCode, strarr, ffn)
                Next
                xmlobj.Dispose()

            ElseIf StrComp(LCase(System.IO.Path.GetExtension(ffn)), IniFileExternName, CompareMethod.Text) = 0 Then
                '写入默认值时，会自动创建文件
                Dim iniobj As New IniOPR
                For pn As Integer = 0 To LocalParaInfo.ParaPageInfo(ti).ParaItemInfo.Length - 1 Step 1
                    iniobj.WriteStrINI(ParaSecName, LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaValueCode, LocalParaInfo.ParaPageInfo(ti).ParaItemInfo(pn).ParaDefaultValue(lid), ffn)
                Next
                iniobj.Dispose()
            End If


        End If

    End Sub

    '获取语言ID
    Private Function GetLanguID() As UInteger
        '语言ID
        Dim lobj As New LanguageIdOPR
        Dim lid As LanguageIdOPR.LanguID = lobj.OutLanguageID()
        lobj.Dispose()
        Return lid
    End Function

    '寻找左花括号
    Private Function FindLeftHua(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        For n As UInteger = 0 To dl - 1 Step 1
            If dp(n) = Asc("{") Then
                Return n
            End If
        Next
        Return -1
    End Function



    Private Sub SelfReset()
        ReceProcessThread_Dispose()
        ReceBuffer_Dispose()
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
