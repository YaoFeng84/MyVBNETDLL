Public Class ParaPanel_FrontOPR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '【1】、新版的参数操作库的前台类
    '【2】、刚开始，默认使用UTF-8编码来开启窗口 或 生成DGV，随着收到第一条有效的应答指令，从其获取指令所包含的编码后，之后都使用上一条指令所使用的编码来通信
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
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
    Private OprForm As ParaPanelForm = Nothing
    '
    Private PassWordFormDefaultStructInfo As ParaPanel_TypeDefOPR.PaWdStructType = Nothing
    Private FormDefaultStructInfo As ParaPanel_TypeDefOPR.FormStructType = Nothing
    Private ParaPanelDefaultStructInfo As ParaPanel_TypeDefOPR.ParaStructType = Nothing
    Private ScanPanelDefaultStructInfo As ParaPanel_TypeDefOPR.ScanfStructType = Nothing
    '
    Private OperationIDStr As String = ""
    '

    Private ParaPanelObj As ParaPanelOPR = Nothing
    Private DGV_TableName As String = ""
    Private WithEvents ParaDGV_Timer As System.Timers.Timer = Nothing
    Private ParaDGV_Timer_Value As UInteger = 20
    '
    Private WithEvents Scanf_Timer As System.Timers.Timer = Nothing
    Private Scanf_Timer_Value As UInteger = 2000
    Private Scanf_Timer_LoopFlag As Boolean = False
    '
    Private UseEncode As String = "UTF-8"
    ''
    Private PasswordFlag_MingWeng As String = "True"
    Private PasswordFlag_AnWeng As String = "False"
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New()

    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 数据输入通道
    ''' </summary>
    ''' <param name="dp">数据首地址</param>
    ''' <param name="offset">偏移字节数</param>
    ''' <param name="dl">数据字节数</param>
    ''' <returns>实际的接收的字节数</returns>
    ''' <remarks></remarks>
    Public Function DataInput(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As UInteger
        Dim result As UInteger = dl

        If dl > 0 And (OprForm IsNot Nothing Or ParaPanelObj IsNot Nothing) And ReceBuffer IsNot Nothing Then
            '有数据，且窗口已开启，且接收缓存存在
            result = ReceBuffer.BufferWrite(dp, offset, dl)
        End If

        Return result
    End Function

    ''' <summary>
    ''' 显示窗口
    ''' </summary>
    ''' <param name="ids">设备ID，无此ID则为空字符串</param>
    ''' <returns>True:显示成功 False:显示失败</returns>
    ''' <remarks>需要由UI线程来调用！！！</remarks>
    Public Function ShowWindows(ByVal ids As String) As Boolean
        'SendBuffer_Init()
        UseEncode = ParaPanel_TypeDefOPR.EncodeStr
        OperationIDStr = ids
        ReceBuffer_Init()
        ReceProcessThread_InitAndStart()
        OprForm_Init()
        '结构信息默认值
        DefaultStructInfo()
        OprForm.SetStructInfo(FormDefaultStructInfo, False) '此时窗体未开启，不刷新
        OprForm.SetStructInfo(ParaPanelDefaultStructInfo, False) '此时窗体未开启，不刷新
        OprForm.SetStructInfo(ScanPanelDefaultStructInfo, False)
        '
        OprForm.Show()
        Return True
    End Function

    ''' <summary>
    ''' 关闭窗口
    ''' </summary>
    ''' <returns>True:关闭成功 False:关闭失败</returns>
    ''' <remarks></remarks>
    Public Function CloseWindows() As Boolean
        SelfReset()
        Return True
    End Function
    '-------------------
    ''' <summary>
    ''' 生成一个参数操作的Panel对象
    ''' </summary>
    ''' <param name="ids">设备ID，无此ID则为空字符串</param>
    ''' <param name="tabname">所要加载的参数表名</param>
    ''' <returns>生成的Panel对象</returns>
    ''' <remarks></remarks>
    Public Function GeneratePanel(ByVal ids As String, ByVal tabname As String) As System.Windows.Forms.Panel
        '
        UseEncode = ParaPanel_TypeDefOPR.EncodeStr
        OperationIDStr = ids
        ReceBuffer_Init()
        ReceProcessThread_InitAndStart()
        '
        DGV_TableName = tabname
        ParaPanelObj_Init()
        '结构信息默认值
        DefaultStructInfo()
        '
        ParaPanelObj.SetStructInfo(ParaPanelDefaultStructInfo, False)
        ParaPanelObj.SetStructInfo(ScanPanelDefaultStructInfo, False)

        '过一会儿发出基于表名的获取参数指令，目的是保证返回的DGV对象能够被正确识别和加载
        ParaDGV_Timer_InitAndStart()
        Return ParaPanelObj.OutParaPanel()
    End Function

    ''' <summary>
    ''' Panel控件的使能与禁能
    ''' </summary>
    ''' <param name="bool">True:使能 False:禁能(成灰色禁止操作)</param>
    ''' <remarks></remarks>
    Public Sub ParaPanel_Enable(ByVal bool As Boolean)
        If ParaPanelObj IsNot Nothing Then
            ParaPanelObj.PanelEnable(bool)
        End If
    End Sub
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

    '********** ParaDGV_Timer相关 **************************
    Private Sub ParaDGV_Timer_InitAndStart()
        ParaDGV_Timer_Dispose()
        ParaDGV_Timer = New System.Timers.Timer
        AddHandler ParaDGV_Timer.Elapsed, AddressOf ParaDGV_Timer_ElapsedEvent
        ParaDGV_Timer.Enabled = True
        ParaDGV_Timer.Interval = ParaDGV_Timer_Value
        ParaDGV_Timer.Start()
    End Sub

    Private Sub ParaDGV_Timer_Dispose()
        If ParaDGV_Timer IsNot Nothing Then
            RemoveHandler ParaDGV_Timer.Elapsed, AddressOf ParaDGV_Timer_ElapsedEvent
            ParaDGV_Timer.Stop()
            ParaDGV_Timer.Enabled = False
            ParaDGV_Timer.Dispose()
        End If
        ParaDGV_Timer = Nothing
    End Sub

    Private Sub ParaDGV_Timer_ElapsedEvent(ByVal source As System.Object, ByVal e As System.Timers.ElapsedEventArgs)
        ParaDGV_Timer.Stop()
        '
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")
        'Dim pwstr As String = ""
        'Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetStruct.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """}"
        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetStruct.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & DGV_TableName & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """}"
        'MsgBox(str)
        OutputData(str)
        'str = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetParas.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & DGV_TableName & """}"
        ''MsgBox(str)
        'OutputData(str)
    End Sub

    '********** Scanf_Timer相关 *******************************
    Private Sub Scanf_Timer_InitAndStrart()
        Scanf_Timer_Dispose()
        Scanf_Timer = New System.Timers.Timer
        AddHandler Scanf_Timer.Elapsed, AddressOf Scanf_Timer_ElapsedEvent
        Scanf_Timer_LoopFlag = True
        Scanf_Timer.Enabled = True
        Scanf_Timer.Interval = Scanf_Timer_Value
        Scanf_Timer.Start()
    End Sub

    Private Sub Scanf_Timer_Dispose()
        Scanf_Timer_LoopFlag = False
        If Scanf_Timer IsNot Nothing Then
            RemoveHandler Scanf_Timer.Elapsed, AddressOf Scanf_Timer_ElapsedEvent
            Scanf_Timer.Stop()
            Scanf_Timer.Enabled = False
            Scanf_Timer.Dispose()
        End If
        Scanf_Timer = Nothing
    End Sub

    Private Sub Scanf_Timer_ElapsedEvent(ByVal source As System.Object, ByVal e As System.Timers.ElapsedEventArgs)
        Scanf_Timer.Stop()

        Scan_GoOnGetScanSignals(DGV_TableName)

        If Scanf_Timer_LoopFlag = True Then
            Scanf_Timer.Enabled = True
            Scanf_Timer.Interval = Scanf_Timer_Value
            Scanf_Timer.Start()
        End If
    End Sub


    '********** ParaPanelObj相关 ******************************
    Private Sub ParaPanelObj_Init()
        ParaPanelObj_Dispose()
        ParaPanelObj = New ParaPanelOPR
        AddHandler ParaPanelObj.Para_ReadParaEvent, AddressOf Panel_Para_ReadParaEvent
        AddHandler ParaPanelObj.Para_WriteParaEvent, AddressOf Panel_Para_WriteParaEvent
        AddHandler ParaPanelObj.Para_RestoreParaEvent, AddressOf Panel_Para_RestoreParaEvent
        AddHandler ParaPanelObj.Para_FunKeyClickEvent, AddressOf Panel_Para_FunKeyClickEvent
        AddHandler ParaPanelObj.Para_GetPsWdStructInfoEvent, AddressOf Panel_Para_GetPsWdStructInfoEvent
        AddHandler ParaPanelObj.Scan_ScanSignalsSwitchEvent, AddressOf Panel_Scan_ScanSignalsSwitchEvent
    End Sub

    Private Sub ParaPanelObj_Dispose()
        If ParaPanelObj IsNot Nothing Then
            RemoveHandler ParaPanelObj.Para_ReadParaEvent, AddressOf Panel_Para_ReadParaEvent
            RemoveHandler ParaPanelObj.Para_WriteParaEvent, AddressOf Panel_Para_WriteParaEvent
            RemoveHandler ParaPanelObj.Para_RestoreParaEvent, AddressOf Panel_Para_RestoreParaEvent
            RemoveHandler ParaPanelObj.Para_FunKeyClickEvent, AddressOf Panel_Para_FunKeyClickEvent
            RemoveHandler ParaPanelObj.Para_GetPsWdStructInfoEvent, AddressOf Panel_Para_GetPsWdStructInfoEvent
            RemoveHandler ParaPanelObj.Scan_ScanSignalsSwitchEvent, AddressOf Panel_Scan_ScanSignalsSwitchEvent
            ParaPanelObj.Dispose()
        End If
        ParaPanelObj = Nothing
    End Sub

    Private Sub Panel_Para_ReadParaEvent(ByVal tabname As String)
        Para_ReadParaEvent(tabname)
    End Sub

    Private Sub Panel_Para_WriteParaEvent(ByVal tabname As String, ByVal paraname() As String, ByVal paravalue() As String)
        Dim pi(paraname.Length - 1) As ParaPanelForm.ParaKeyValueType
        For pn As Integer = 0 To pi.Length - 1 Step 1
            pi(pn).ParaName = paraname(pn)
            pi(pn).ParaValue = paravalue(pn)
        Next
        Para_WriteParaEvent(tabname, pi)
    End Sub

    Private Sub Panel_Para_RestoreParaEvent(ByVal tabname As String)
        Para_RestoreParaEvent(tabname)
    End Sub

    Private Sub Panel_Para_FunKeyClickEvent(ByVal tabname As String, ByVal fn As UInteger)
        FunKeyClickEvent(tabname, fn)
    End Sub

    Private Sub Panel_Para_GetPsWdStructInfoEvent(ByRef si As ParaPanel_TypeDefOPR.PaWdStructType)
        si = PassWordFormDefaultStructInfo
    End Sub

    Private Sub Panel_Scan_ScanSignalsSwitchEvent(ByVal tabname As String, ByVal switchflag As Boolean)
        Scan_ScanSignalsSwitchEvent(tabname, switchflag)
    End Sub

    '********** OprForm相关 ********************************
    Private Sub OprForm_Init()
        OprForm_Dispose()
        OprForm = New ParaPanelForm
        '事件绑定
        AddHandler OprForm.FormClosing, AddressOf ParaFormClosing
        AddHandler OprForm.Load, AddressOf ParaLoad
        '
        AddHandler OprForm.Para_WriteParaEvent, AddressOf Para_WriteParaEvent
        AddHandler OprForm.Para_ReadParaEvent, AddressOf Para_ReadParaEvent
        AddHandler OprForm.Para_RestoreParaEvent, AddressOf Para_RestoreParaEvent
        AddHandler OprForm.Para_ExternEvent, AddressOf Para_ExternEvent
        AddHandler OprForm.ExternKeyClickEvent, AddressOf ExternKeyClickEvent
        AddHandler OprForm.FunKeyClickEvent, AddressOf FunKeyClickEvent
        AddHandler OprForm.Scan_ScanSignalsSwitchEvent, AddressOf Scan_ScanSignalsSwitchEvent
    End Sub

    Private Sub OprForm_Dispose()
        If OprForm IsNot Nothing Then
            RemoveHandler OprForm.FormClosing, AddressOf ParaFormClosing
            RemoveHandler OprForm.Load, AddressOf ParaLoad
            '
            RemoveHandler OprForm.Para_WriteParaEvent, AddressOf Para_WriteParaEvent
            RemoveHandler OprForm.Para_ReadParaEvent, AddressOf Para_ReadParaEvent
            RemoveHandler OprForm.Para_RestoreParaEvent, AddressOf Para_RestoreParaEvent
            RemoveHandler OprForm.Para_ExternEvent, AddressOf Para_ExternEvent
            RemoveHandler OprForm.ExternKeyClickEvent, AddressOf ExternKeyClickEvent
            RemoveHandler OprForm.FunKeyClickEvent, AddressOf FunKeyClickEvent
            RemoveHandler OprForm.Scan_ScanSignalsSwitchEvent, AddressOf Scan_ScanSignalsSwitchEvent
            OprForm.Close()
            OprForm.Dispose()
        End If
        OprForm = Nothing
    End Sub

    Private Sub ParaFormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs)
        OprForm = Nothing
    End Sub

    Private Sub ParaLoad(ByVal sender As Object, ByVal e As EventArgs)
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")
        '
        Dim pw As String = ""

        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetStruct.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString() & """:""" & pw & """}"
        OutputData(str)
    End Sub

    Private Sub Para_WriteParaEvent(ByVal tabname As String, ByVal parainfo() As ParaPanelForm.ParaKeyValueType)
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")

        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.SetParas.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString() & """:["

        For pi As Integer = 0 To parainfo.Length - 1 Step 1
            If pi > 0 Then
                str &= ","
            End If
            str &= ("{""" & ParaPanel_TypeDefOPR.KeyNameEnum.PName.ToString() & """:""" & parainfo(pi).ParaName & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.PValue.ToString() & """:""" & parainfo(pi).ParaValue & """}")
        Next

        str &= ("]}")

        '
        'AutoReadTableName = tabname '需要自动重读

        OutputData(str)
    End Sub

    Private Sub Para_ReadParaEvent(ByVal tabname As String)
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")

        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetParas.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """}"
        OutputData(str)
    End Sub

    Private Sub Para_RestoreParaEvent(ByVal tabname As String)
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")

        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.RestoreParas.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """}"

        '
        'AutoReadTableName = tabname '需要自动重读

        OutputData(str)
    End Sub

    Private Sub Para_ExternEvent(ByVal pw As String)
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")

        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetParas.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.APW.ToString() & """:""" & pw & """}"
        OutputData(str)
    End Sub

    Private Sub ExternKeyClickEvent(ByRef si As ParaPanel_TypeDefOPR.PaWdStructType)
        si = PassWordFormDefaultStructInfo
    End Sub

    Private Sub FunKeyClickEvent(ByVal tabname As String, ByVal rn As UInteger)
        '发送请求结构信息
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")

        Dim str As String = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.FunKeys.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.FunKeyID.ToString() & """:""" & rn.ToString() & """}"
        OutputData(str)
    End Sub

    Private Sub Scan_ScanSignalsSwitchEvent(ByVal tabname As String, ByVal switchflag As Boolean)
        Dim now As DateTime = DateTime.Now
        DGV_TableName = tabname
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")
        Dim str As String
        If switchflag = True Then
            str = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.StartGetSignals.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """}"
            'Scanf_Timer_InitAndStrart()
        Else
            str = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.StopGetSignals.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """}"
            Scanf_Timer_Dispose()
        End If

        OutputData(str)
    End Sub
    '------------
    Private Sub Scan_GoOnGetScanSignals(ByVal tabname As String)
        Dim now As DateTime = DateTime.Now
        ' 自定义格式字符串：yyyyMMddHHmmss  
        Dim formattedDate As String = now.ToString("yyyyMMddHHmmss")
        Dim str As String
        str = "{""" & ParaPanel_TypeDefOPR.KeyNameEnum.Encode.ToString() & """:""" & UseEncode & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.OperationID.ToString() & """:""" & OperationIDStr & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.DTInfo.ToString() & """:""" & formattedDate & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.Operation.ToString() & """:""" & ParaPanel_TypeDefOPR.OperationEnum.GetSignals.ToString() & """,""" & ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString() & """:""" & tabname & """}"

        OutputData(str)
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
        ReceProcessThreadLoopFlag = True
        'MsgBox("0")

        While ReceProcessThreadLoopFlag = True

            rl = 0
            If ReceBuffer IsNot Nothing Then
                rl = ReceBuffer.BufferRead(False, rd, rd.Length) '预读数据
            End If

            If rl = 0 Then
                System.Threading.Thread.Sleep(100)
            Else
                'MsgBox("1")
                dl = -1
                For rn As Integer = 0 To rl - 1 Step 1
                    If rd(rn) = 0 Or rd(rn) = &HD Or rd(rn) = &HA Then
                        '有结束
                        dl = rn + 1
                        Exit For
                    End If
                Next
                If dl > 0 Then
                    'MsgBox("2")
                    '有找到结束
                    'jsonstr = System.Text.Encoding.GetEncoding(936).GetString(rd, 0, dl - 1)
                    '寻找首个数据为{的位置，防止首个数据不是{
                    Dim offsetn As Integer = FindLeftHua(rd, dl)
                    jsonstr = ""
                    If offsetn >= 0 Then
                        jsonstr = System.Text.Encoding.GetEncoding(UseEncode).GetString(rd, offsetn, dl - 1 - offsetn)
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
                            If StrComp(newencodestr, UseEncode, CompareMethod.Text) <> 0 Then
                                '不是指定的编码 ---使用新的编码重新解析
                                Try
                                    jsonstr = System.Text.Encoding.GetEncoding(newencodestr).GetString(rd, offsetn, dl - 1 - offsetn)
                                    obj = jsopr.Decoder(jsonstr)
                                    'MsgBox("新编码：" & newencodestr)
                                    UseEncode = newencodestr '更新新的编码
                                Catch ex As Exception
                                    obj = Nothing
                                End Try
                            End If
                        End If
                    End If



                    If obj IsNot Nothing Then
                        '合法JSON


                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString()) IsNot Nothing) Then
                            '-------------- 处理结构信息 --------------
                            ProcessStruct(obj)
                        End If

                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()) IsNot Nothing) Then
                            '-------------- 处理表名信息 --------------
                            ProcessTableName(obj)
                        End If

                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()) IsNot Nothing) Then
                            '-------------- 处理参数信息 --------------
                            ProcessParaTable(obj)
                        End If

                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString()) IsNot Nothing) Then
                            '-------------- 处理无线设备信息 --------------
                            ProcessWirelessDevTable(obj)
                        End If

                        If (obj(ParaPanel_TypeDefOPR.KeyNameEnum.ResultInf.ToString()) IsNot Nothing) Then
                            '操作应答信息，使用弹窗来显示
                            If OprForm IsNot Nothing Then
                                OprForm.DisplayTipInfo(obj(ParaPanel_TypeDefOPR.KeyNameEnum.ResultInf.ToString()).ToString())
                            End If

                            If ParaPanelObj IsNot Nothing Then
                                ParaPanelObj.DisplayTipInfo(obj(ParaPanel_TypeDefOPR.KeyNameEnum.ResultInf.ToString()).ToString())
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

    '*******************************************************
    '处理并显示参数表信息
    Private Sub ProcessParaTable(ByVal obj As Object)
        Dim num As Integer = 0

        Try
            num = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).count '获取参数个数
            If num > 0 Then
                Dim parainfo(num - 1) As ParaPanel_TypeDefOPR.ParaItemType
                For i As Integer = 0 To num - 1 Step 1
                    parainfo(i).ParaName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.PName.ToString()).ToString()
                    parainfo(i).ParaValue = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.PValue.ToString()).ToString()
                    parainfo(i).ParaType = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.PType.ToString()).ToString()
                    parainfo(i).ParaSele = Nothing
                    If StrComp(parainfo(i).ParaType, ParaPanel_TypeDefOPR.ParaTypeEnum.SeleContent.ToString(), CompareMethod.Text) = 0 Then
                        '是选项
                        Dim selen As Integer = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.PSele.ToString()).count
                        ReDim parainfo(i).ParaSele(selen - 1)
                        For si As Integer = 0 To selen - 1 Step 1
                            parainfo(i).ParaSele(si) = obj(ParaPanel_TypeDefOPR.KeyNameEnum.ParaTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.PSele.ToString())(si)
                        Next
                    End If
                Next
                '
                If OprForm IsNot Nothing Then
                    OprForm.SetParaTableInfo(parainfo)
                End If

                If ParaPanelObj IsNot Nothing Then
                    ParaPanelObj.SetParaTableInfo(obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).item(0)(ParaPanel_TypeDefOPR.KeyNameEnum.TName.ToString()).ToString(), obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).item(0)(ParaPanel_TypeDefOPR.KeyNameEnum.TType.ToString()).ToString(), parainfo)
                End If
            End If
        Catch ex As Exception
        End Try

    End Sub

    '处理并显示表名信息
    Private Sub ProcessTableName(ByVal obj As Object)
        Dim num As Integer = 0

        Try
            num = obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).count
            Dim tn(num - 1) As ParaPanelForm.TableNameType
            For i As Integer = 0 To num - 1 Step 1
                tn(i).TableName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.TName.ToString()).ToString()
                tn(i).TableType = obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.TType.ToString()).ToString()
            Next
            If OprForm IsNot Nothing Then
                OprForm.AddParaTableNameInfo(tn)
            End If

        Catch ex As Exception
        End Try

    End Sub

    '处理并显示结构信息
    Private Sub ProcessStruct(ByVal obj As Object)

        'FormStruct
        Try
            If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString()) IsNot Nothing Then
                If StrComp(obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString()).ToString, "", CompareMethod.Text) <> 0 Then

                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormName.ToString()) IsNot Nothing Then
                        FormDefaultStructInfo.WindowText = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormIcoFFN.ToString()) IsNot Nothing Then
                        FormDefaultStructInfo.WindowLogoFFN = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormIcoFFN.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.BusyOprTip.ToString()) IsNot Nothing Then
                        FormDefaultStructInfo.BusyTipStr = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.BusyOprTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ExternBtnName.ToString()) IsNot Nothing Then
                        FormDefaultStructInfo.ExtBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ExternBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ExternBtnPicFFN.ToString()) IsNot Nothing Then
                        FormDefaultStructInfo.ExtBtnPicFFN = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ExternBtnPicFFN.ToString()).ToString()
                    End If


                    If OprForm IsNot Nothing Then
                        OprForm.SetStructInfo(FormDefaultStructInfo, True) '此处看看窗体是否开启，如果未开启，刷新是否会出问题？？？？
                    End If

                    If ParaPanelObj IsNot Nothing Then
                        ParaPanelObj.SetStructInfo(FormDefaultStructInfo, True)
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        'ParaStruct
        Try
            If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString()) IsNot Nothing Then
                If StrComp(obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString()).ToString, "", CompareMethod.Text) <> 0 Then

                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName1.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_ColName1 = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName1.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName2.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_ColName2 = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName2.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ReadBtnName.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_ReadBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ReadBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WriteBtnName.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_WriteBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WriteBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.RestoreBtnName.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_RestorBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.RestoreBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NoModifyTip.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_NoModifyTipStr = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NoModifyTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.RestoreTip.ToString()) IsNot Nothing Then
                        ParaPanelDefaultStructInfo.Para_RestorTipStr = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ParaStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.RestoreTip.ToString()).ToString()
                    End If


                    If OprForm IsNot Nothing Then
                        OprForm.SetStructInfo(ParaPanelDefaultStructInfo, True) '此处看看窗体是否开启，如果未开启，刷新是否会出问题？？？？
                    End If

                    If ParaPanelObj IsNot Nothing Then
                        ParaPanelObj.SetStructInfo(ParaPanelDefaultStructInfo, True)
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        'PsWdStruct
        Try
            If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString()) IsNot Nothing Then
                If StrComp(obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString()).ToString, "", CompareMethod.Text) <> 0 Then

                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormName.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.WindowText = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormIcoFFN.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.WindowLogoFFN = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.FormIcoFFN.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.DisHideBtnName.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.DispHideBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.DisHideBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NoBtnName.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.NoBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NoBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.YesBtnName.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.YesBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.YesBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.TipLabName.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.TipLabelName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.TipLabName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.InputOldPasswordTip.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.InputOldPasswordTipLabelName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.InputOldPasswordTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.InputNewPasswordTip.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.InputNewPasswordTipLabelName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.InputNewPasswordTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.OldPasswordErrorTip.ToString()) IsNot Nothing Then
                        PassWordFormDefaultStructInfo.OldPasswordErrorTipName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PsWdStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.OldPasswordErrorTip.ToString()).ToString()
                    End If

                End If
            End If
        Catch ex As Exception
        End Try

        'ScanStruct
        Try
            If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString()) IsNot Nothing Then
                If StrComp(obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString()).ToString, "", CompareMethod.Text) <> 0 Then

                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName1.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_ColName1 = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName1.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName2.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_ColName2 = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ColName2.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.DisHideBtnName.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_DisHideBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.DisHideBtnName.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NameInputFreeTip.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_NameInputFreeTip = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NameInputFreeTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NameInputTip.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_NameInputTip = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.NameInputTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PWInputTip.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_PWInputTip = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.PWInputTip.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ScanfBtnName_Start.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_ScanfBtnName_Start = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ScanfBtnName_Start.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ScanfBtnName_Stop.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_ScanfBtnName_Stop = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.ScanfBtnName_Stop.ToString()).ToString()
                    End If
                    If obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WriteBtnName.ToString()) IsNot Nothing Then
                        ScanPanelDefaultStructInfo.Scan_WriteBtnName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.Struct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WifiStruct.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.WriteBtnName.ToString()).ToString()
                    End If


                    If OprForm IsNot Nothing Then
                        OprForm.SetStructInfo(ScanPanelDefaultStructInfo, True) '此处看看窗体是否开启，如果未开启，刷新是否会出问题？？？？
                    End If

                    If ParaPanelObj IsNot Nothing Then
                        ParaPanelObj.SetStructInfo(ScanPanelDefaultStructInfo, True)
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


    End Sub

    '处理无线设备信息
    Private Sub ProcessWirelessDevTable(ByVal obj As Object)
        If obj(ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString()) IsNot Nothing Then
            Dim num As Integer = 0

            Try
                Dim tablename As String = obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).item(0)(ParaPanel_TypeDefOPR.KeyNameEnum.TName.ToString()).ToString()
                Dim tabletype As String = obj(ParaPanel_TypeDefOPR.KeyNameEnum.TableName.ToString()).item(0)(ParaPanel_TypeDefOPR.KeyNameEnum.TType.ToString()).ToString()
                Dim runflag As String = obj(ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.Status.ToString()).ToString()
                Dim signalinfo() As ParaPanel_TypeDefOPR.ScanfItemType = Nothing
                num = obj(ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.SignalTable.ToString()).count '获取个数
                If num > 0 Then
                    ReDim signalinfo(num - 1)
                    For i As Integer = 0 To num - 1 Step 1
                        signalinfo(i).SignalName = obj(ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.SignalTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.SName.ToString()).ToString()
                        signalinfo(i).SignalValue = obj(ParaPanel_TypeDefOPR.KeyNameEnum.WirelessDev.ToString())(ParaPanel_TypeDefOPR.KeyNameEnum.SignalTable.ToString()).item(i)(ParaPanel_TypeDefOPR.KeyNameEnum.SValue.ToString()).ToString()
                    Next
                End If

                If StrComp(runflag, ParaPanel_TypeDefOPR.KeyNameEnum.Run.ToString(), CompareMethod.Text) <> 0 Then
                    Scanf_Timer_Dispose()
                Else
                    Scanf_Timer_InitAndStrart()
                End If





                If OprForm IsNot Nothing Then
                    OprForm.SetScanTableInfo(tablename, tabletype, runflag, signalinfo)
                End If

                If ParaPanelObj IsNot Nothing Then
                    ParaPanelObj.SetScanTableInfo(tablename, tabletype, runflag, signalinfo)
                End If

            Catch ex As Exception
            End Try
        End If
    End Sub

    '输出数据
    Private Sub OutputData(ByVal str As String)
        str = ParaPanel_TypeDefOPR.ATCMDStr & str & ParaPanel_TypeDefOPR.BackStr
        'MsgBox("面板【" & str & "】")
        Dim strbyte() As Byte = System.Text.Encoding.GetEncoding(UseEncode).GetBytes(str)
        Dim resultbyte(strbyte.Length) As Byte
        For mn As Integer = 0 To strbyte.Length - 1 Step 1
            resultbyte(mn) = strbyte(mn)
        Next
        resultbyte(strbyte.Length) = 0
        RaiseEvent DataOutputEvent(resultbyte, resultbyte.Length)
    End Sub

    '默认结构信息
    Private Sub DefaultStructInfo()
        'ParaPanelDefaultStructInfo
        ParaPanelDefaultStructInfo.Para_ColName1 = "参数名"
        ParaPanelDefaultStructInfo.Para_ColName2 = "参数值"
        ParaPanelDefaultStructInfo.Para_NoModifyTipStr = "参数未发生变化"
        ParaPanelDefaultStructInfo.Para_ReadBtnName = "读取"
        ParaPanelDefaultStructInfo.Para_RestorBtnName = "恢复出厂值"
        ParaPanelDefaultStructInfo.Para_RestorTipStr = "确认要恢复出厂值??"
        ParaPanelDefaultStructInfo.Para_WriteBtnName = "写入"
        '
        FormDefaultStructInfo.ExtBtnName = "" '"扩展"
        FormDefaultStructInfo.ExtBtnPicFFN = ""
        FormDefaultStructInfo.WindowLogoFFN = ""
        FormDefaultStructInfo.WindowText = "通用参数设置"
        FormDefaultStructInfo.BusyTipStr = "忙碌中，请稍候"

        'PassWordFormDefaultStructInfo
        PassWordFormDefaultStructInfo.NoBtnName = "取消"
        PassWordFormDefaultStructInfo.TipLabelName = "请输入密码:"
        PassWordFormDefaultStructInfo.WindowLogoFFN = ""
        PassWordFormDefaultStructInfo.DispHideBtnName = "显示/隐藏"
        PassWordFormDefaultStructInfo.YesBtnName = "确认"
        PassWordFormDefaultStructInfo.WindowText = "通用密码输入"
        PassWordFormDefaultStructInfo.InputOldPasswordTipLabelName = "旧密码："
        PassWordFormDefaultStructInfo.InputNewPasswordTipLabelName = "新密码："
        PassWordFormDefaultStructInfo.OldPasswordErrorTipName = "旧密码错误"

        'ScanPanelDefaultStructInfo
        ScanPanelDefaultStructInfo.Scan_ColName1 = "信号名"
        ScanPanelDefaultStructInfo.Scan_ColName2 = "信号值"
        ScanPanelDefaultStructInfo.Scan_DisHideBtnName = "显示/隐藏"
        ScanPanelDefaultStructInfo.Scan_NameInputFreeTip = "请先输入名称!!"
        ScanPanelDefaultStructInfo.Scan_NameInputTip = "名称"
        ScanPanelDefaultStructInfo.Scan_PWInputTip = "密码"
        ScanPanelDefaultStructInfo.Scan_ScanfBtnName_Start = "扫描"
        ScanPanelDefaultStructInfo.Scan_ScanfBtnName_Stop = "停止"
        ScanPanelDefaultStructInfo.Scan_WriteBtnName = "保存"
    End Sub

    '寻找左花括号
    Private Function FindLeftHua(ByVal dp() As Byte, ByVal dl As UInteger) As Integer
        For n As UInteger = 0 To dl - 1 Step 1
            If dp(n) = Asc("{") Then
                Return n
            End If
        Next
        Return -1
    End Function

    '*******************************************************
    Private Function GeneratXinStr(ByVal xn As Integer) As String
        Dim str As String = ""
        If xn <= 0 Then
            Return str
        End If

        For pn As Integer = 0 To xn - 1 Step 1
            str &= "*"
        Next
        Return str
    End Function

    '*******************************************************
    Private Sub SelfReset()
        OprForm_Dispose()
        ParaPanelObj_Dispose()
        ParaDGV_Timer_Dispose()
        Scanf_Timer_Dispose()
        ReceProcessThread_Dispose()
        ReceBuffer_Dispose()
        OperationIDStr = ""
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
