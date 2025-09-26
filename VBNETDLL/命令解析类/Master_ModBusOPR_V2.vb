Public Class Master_ModBusOPR_V2
    Implements IDisposable

    Private Declare Function FUN_Modbus_Master_Encoder_ReadCoils Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_ReadDiscreteInputs Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_ReadHoldingRegisters Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_ReadInputRegisters Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_WriteSingleCoil Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal value As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_WriteSingleRegister Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal value As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_WriteMultipleCoils Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal vp() As UInt16, ByVal vlen As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Encoder_WriteMultipleRegisters Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal fn As UInt16, ByVal did As Byte, ByVal startadd As UInt16, ByVal vp() As UInt16, ByVal vlen As UInt16, ByVal sp() As Byte, ByVal sl As UInt16) As Int32
    Private Declare Function FUN_Modbus_Master_Decoder Lib "MyGCDll.dll" (ByVal cp As Byte, ByVal dp() As Byte, ByVal dl As UInt16, ByRef didp As Byte, ByRef fc As Byte, ByRef fn As UInt16, ByRef startadd As UInt16, ByVal sp() As UInt16, ByRef sl As Int32) As Int32


    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    'Public Event DelDataEvent()

    ''' <summary>
    ''' 输出数据事件
    ''' </summary>
    ''' <param name="dp">数据首地址</param>
    ''' <param name="offset">偏移字节量</param>
    ''' <param name="dl">数据字节数，输出实际字节量，输入处理字节量，小于0表示处理异常不要继续</param>
    ''' <remarks></remarks>
    Public Event OutputDataEvent(ByVal dp() As Byte, ByVal offset As UInteger, ByRef dl As Integer)

    ''' <summary>
    ''' 超时毫秒数，为0时关闭超时
    ''' </summary>
    ''' <remarks></remarks>
    Public TimeOutMs As UInteger = 1000 '超时毫秒数

    ''' <summary>
    ''' 重试次数
    ''' </summary>
    ''' <remarks></remarks>
    Public RetryNum As UInteger = 4 '重试次数

    Public Enum ModbusProtocol
        Modbus_RTU
        Modbus_Ascii
        Modbus_TCP
        Modbus_UDP
    End Enum

    '功能码定义
    Public Enum FunCode
        ReadCoils = 1
        ReadDiscreteInputs = 2
        ReadHoldingRegisters = 3
        ReadInputRegisters = 4
        WriteSingleCoil = 5
        WriteSingleRegister = 6
        WriteMultipleCoils = 15
        WriteMultipleRegisters = 16
    End Enum

    ''' <summary>
    ''' Modbus类型
    ''' </summary>
    ''' <remarks></remarks>
    Public ModBusType As ModbusProtocol = ModbusProtocol.Modbus_RTU
    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------

    '接收解码相关
    Private ModbusDecodeThread As System.Threading.Thread = Nothing
    Private ModbusDecodeLoopFlag As Boolean = False
    Private ReceBuffer As MyDll.BufferOPR = Nothing
    Private ReceBufferMaxSize As UInteger '接收缓存最大字节数
    Private ReceDeadDataMonitMS As Integer '呆数据监控毫秒数
    Private ReadOnly ReceDeadDataMSN As UInteger = 1000 '呆数据最大毫秒数
    '发送相关
    Private RetryCount As Integer '重试计数
    Private T10msCount As Integer '10毫秒计数
    'TCP相关
    Private TCPFrameCount As UShort 'TCP帧号（ModbusTCP专用）
    Private ModbusTCPCode As UShort = 0 '固定是0

    '等待应答相关
    Private DeviceAddress As Integer '设备地址
    Private FunctionCode As Integer '功能码
    Private StartAddress As Integer '起始地址
    Private ReadWriteNumber As UInt16 '读写个数


    '结果相关
    Private ErrorCode As Integer '错误码
    Private CoilsValue() As Boolean = Nothing
    Private RegisterValue() As UInt16 = Nothing

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Sub New()
        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位
        StartAddress = -1
        ReceBufferMaxSize = 50 * 1024
        ReceBuffer_Init()
        ModbusDecodeThread_InitAndStart()
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------



    ''' <summary>
    ''' 阻塞型 读线圈
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">起读地址</param>
    ''' <param name="rn">起读个数(大于0)</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>读到的结果 Nothing表示设备未响应 或 出错</returns>
    ''' <remarks></remarks>
    Public Function ReadCoils(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByRef errcode As Integer) As Boolean()
        '参数合法判断
        If rn = 0 Then
            errcode = -1
            ReadCoils = Nothing
            Exit Function
        End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadCoils '暂存功能码
        ReadWriteNumber = rn '暂存读写个数
        Dim ncp As Byte



        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            ReadCoils = Nothing
            Exit Function
        End If


        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_ReadCoils(ncp, TCPFrameCount, did, startadd, ReadWriteNumber, sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            ReadCoils = Nothing
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)

        If CoilsValue IsNot Nothing Then
            '有结果
            ErrorCode = 0
        End If

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位

        errcode = ErrorCode
        ReadCoils = CoilsValue
    End Function

    ''' <summary>
    ''' 阻塞型 读离散输入
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">起读地址</param>
    ''' <param name="rn">起读个数(大于0)</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>读到的结果 Nothing表示设备未响应 或 出错</returns>
    ''' <remarks></remarks>
    Public Function ReadDiscreteInputs(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByRef errcode As Integer) As Boolean()
        '参数合法判断
        If rn = 0 Then
            errcode = -1
            ReadDiscreteInputs = Nothing
            Exit Function
        End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadDiscreteInputs  '暂存功能码
        ReadWriteNumber = rn '暂存读写个数
        Dim ncp As Byte


        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            ReadDiscreteInputs = Nothing
            Exit Function
        End If

        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_ReadDiscreteInputs(ncp, TCPFrameCount, did, startadd, ReadWriteNumber, sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            ReadDiscreteInputs = Nothing
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)


        If CoilsValue IsNot Nothing Then
            '有结果
            ErrorCode = 0
        End If

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位

        errcode = ErrorCode
        ReadDiscreteInputs = CoilsValue
    End Function

    ''' <summary>
    ''' 阻塞型 读保持寄存器
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">起读地址</param>
    ''' <param name="rn">起读个数(大于0)</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>读到的结果 Nothing表示设备未响应 或 出错</returns>
    ''' <remarks></remarks>
    Public Function ReadHoldingRegisters(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByRef errcode As Integer) As UInt16()
        '参数合法判断
        If rn = 0 Then
            errcode = -1
            ReadHoldingRegisters = Nothing
            Exit Function
        End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadHoldingRegisters   '暂存功能码
        ReadWriteNumber = rn '暂存读写个数
        Dim ncp As Byte


        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            ReadHoldingRegisters = Nothing
            Exit Function
        End If

        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_ReadHoldingRegisters(ncp, TCPFrameCount, did, startadd, ReadWriteNumber, sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            ReadHoldingRegisters = Nothing
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)


        If RegisterValue IsNot Nothing Then
            '有结果
            ErrorCode = 0
        End If

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位

        errcode = ErrorCode
        ReadHoldingRegisters = RegisterValue
    End Function

    ''' <summary>
    ''' 阻塞型 读输入寄存器
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">起读地址</param>
    ''' <param name="rn">起读个数(大于0)</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>读到的结果 Nothing表示设备未响应 或 出错</returns>
    ''' <remarks></remarks>
    Public Function ReadInputRegisters(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal rn As UInt16, ByRef errcode As Integer) As UInt16()
        '参数合法判断
        If rn = 0 Then
            errcode = -1
            ReadInputRegisters = Nothing
            Exit Function
        End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadInputRegisters '暂存功能码
        ReadWriteNumber = rn '暂存读写个数
        Dim ncp As Byte


        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            ReadInputRegisters = Nothing
            Exit Function
        End If

        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_ReadInputRegisters(ncp, TCPFrameCount, did, startadd, ReadWriteNumber, sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            ReadInputRegisters = Nothing
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)


        If RegisterValue IsNot Nothing Then
            '有结果
            ErrorCode = 0
        End If

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位

        errcode = ErrorCode
        ReadInputRegisters = RegisterValue
    End Function

    ''' <summary>
    ''' 阻塞型 写单线圈
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">写的地址</param>
    ''' <param name="value">True:表示ON  False:表示OFF</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>False:设备无返应 或 出错  True:写操作成功</returns>
    ''' <remarks></remarks>
    Public Function WriteSingleCoil(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal value As Boolean, ByRef errcode As Integer) As Boolean
        WriteSingleCoil = False

        '参数合法判断
        'If did < 1 Or did > 247 Then
        '    errcode = -1
        '    Exit Function
        'End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        'RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.WriteSingleCoil '暂存功能码
        StartAddress = startadd
        ReDim RegisterValue(0)
        RegisterValue(0) = 0
        If value = True Then
            RegisterValue(0) = &HFF00
        End If
        Dim ncp As Byte


        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            Exit Function
        End If

        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_WriteSingleCoil(ncp, TCPFrameCount, did, startadd, RegisterValue(0), sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位
        StartAddress = -1


        errcode = ErrorCode
        If ErrorCode = 0 Then
            '正确
            WriteSingleCoil = True
        End If
    End Function

    ''' <summary>
    ''' 阻塞型 写单寄存器
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">写的地址</param>
    ''' <param name="value">写的值</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>False:设备无返应 或 出错  True:写操作成功</returns>
    ''' <remarks></remarks>
    Public Function WriteSingleRegister(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal value As UInt16, ByRef errcode As Integer) As Boolean
        WriteSingleRegister = False

        '参数合法判断
        'If did < 1 Or did > 247 Then
        '    errcode = -1
        '    Exit Function
        'End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        'RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.WriteSingleRegister '暂存功能码
        StartAddress = startadd
        ReDim RegisterValue(0)
        RegisterValue(0) = value
        Dim ncp As Byte


        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            Exit Function
        End If

        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_WriteSingleRegister(ncp, TCPFrameCount, did, startadd, RegisterValue(0), sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位
        StartAddress = -1


        errcode = ErrorCode
        If ErrorCode = 0 Then
            '正确
            WriteSingleRegister = True
        End If
    End Function

    ''' <summary>
    ''' 阻塞型 写多线圈
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">写的地址</param>
    ''' <param name="value">写的值</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>False:设备无返应 或 出错  True:写操作成功</returns>
    ''' <remarks></remarks>
    Public Function WriteMultipleCoils(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal value() As Boolean, ByRef errcode As Integer) As Boolean
        WriteMultipleCoils = False

        '参数合法判断
        If value Is Nothing Then
            errcode = -1
            Exit Function
        End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.WriteMultipleCoils '暂存功能码
        StartAddress = startadd
        ReadWriteNumber = value.Length
        Dim ncp As Byte


        Dim u16value(value.Length - 1) As UInt16
        For pn As Integer = 0 To value.Length - 1 Step 1
            u16value(pn) = 0
            If value(pn) = True Then
                u16value(pn) = &HFF00
            End If
        Next

        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            Exit Function
        End If



        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_WriteMultipleCoils(ncp, TCPFrameCount, did, startadd, u16value, value.Length, sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            Exit Function
        End If
        '生成成功

        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位
        StartAddress = -1


        errcode = ErrorCode
        If ErrorCode = 0 Then
            '正确
            WriteMultipleCoils = True
        End If
    End Function

    ''' <summary>
    ''' 阻塞型 写多寄存器
    ''' </summary>
    ''' <param name="cp">通信协议</param>
    ''' <param name="did">站号(1~247)</param>
    ''' <param name="startadd">写的地址</param>
    ''' <param name="value">写的值</param>
    ''' <param name="errcode">返回的错误码（0:表示无错，大于0为错误码，小于0表示设备未响应(设备不存在 或 接口未开启) 或 参数出错）</param>
    ''' <returns>False:设备无返应 或 出错  True:写操作成功</returns>
    ''' <remarks></remarks>
    Public Function WriteMultipleRegisters(ByVal cp As ModbusProtocol, ByVal did As Byte, ByVal startadd As UInt16, ByVal value() As UInt16, ByRef errcode As Integer) As Boolean
        WriteMultipleRegisters = False

        '参数合法判断
        If value Is Nothing Then
            errcode = -1
            Exit Function
        End If

        '解析的协议
        ModBusType = cp
        Dim sd(1024) As Byte

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.WriteMultipleRegisters '暂存功能码
        StartAddress = startadd
        ReadWriteNumber = value.Length
        Dim ncp As Byte

        If cp = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf cp = ModbusProtocol.Modbus_TCP Then
            TCPFrameCount += 1
            ncp = 2
        ElseIf cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            ncp = 3
        Else
            errcode = -1
            Exit Function
        End If



        Dim sdn As Int32 = FUN_Modbus_Master_Encoder_WriteMultipleRegisters(ncp, TCPFrameCount, did, startadd, value, value.Length, sd, sd.Length)
        If sdn < 0 Then
            '生成失败
            errcode = -1
            Exit Function
        End If
        '生成成功


        '发送数据，并等待应答
        RetrySendByteData(sd, sdn)

        DeviceAddress = -1 '设备地址复位
        FunctionCode = -1 '功能码复位
        StartAddress = -1


        errcode = ErrorCode
        If ErrorCode = 0 Then
            '正确
            WriteMultipleRegisters = True
        End If
    End Function

    ''' <summary>
    ''' 停止正在等待获取的操作
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub StopRequist()
        RetryCount = RetryNum '退出重试
    End Sub







    ''' <summary>
    ''' 输入数据接口
    ''' </summary>
    ''' <param name="dp">数据首地址</param>
    ''' <param name="offset">有效数据偏移首地址的字节数</param>
    ''' <param name="dl">有效数据的字节数</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function InputData(ByVal dp() As Byte, ByVal offset As UInteger, ByVal dl As UInteger) As UInteger
        InputData = 0
        If ReceBuffer IsNot Nothing Then
            InputData = ReceBuffer.BufferWrite(dp, offset, dl)
        End If
    End Function

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '重试型发送字节数据函数
    Private Sub RetrySendByteData(ByVal dp() As Byte, ByVal dll As UInt16)
        RetryCount = -1
        T10msCount = TimeOutMs '10ms超时次数计数
        Dim dl As Integer
        Dim offset As Integer = 0

        '发送数据，并等待应答
        While (RetryCount < RetryNum)
            If T10msCount >= TimeOutMs Then
                T10msCount = 0
                offset = 0
                RetryCount += 1

                While ((RetryCount < RetryNum) And (dll > offset))
                    dl = dll - offset
                    If offset > 0 Then
                        '非首次
                        Threading.Thread.Sleep(1)
                    End If
                    RaiseEvent OutputDataEvent(dp, offset, dl)
                    If dl < 0 Then
                        '出错了
                        RetryCount = RetryNum '退出重试
                    Else
                        '没错
                        offset += dl
                    End If
                End While

            Else
                Threading.Thread.Sleep(10)
                T10msCount += 10
            End If
        End While

    End Sub

    ''' <summary>
    ''' 协议解码
    ''' </summary>
    ''' <param name="dp">待解码数组</param>
    ''' <param name="dl">待解码字节数</param>
    ''' <returns>
    ''' 大于0表示已解码字节数(意思是有识别到一条完整的命令及所含的数据) 
    ''' 小于0表示未能识别的字节数（意思是希望删除未能识别的字节数） 
    ''' 等于0等待更多数据（意思是有识别到命令，但是未完整，不要删除数据，要等更多的数据）
    ''' </returns>
    Private Function ModbusDecoder(ByVal dp() As Byte, ByVal dl As Integer) As Integer
        Dim mbus As ModbusProtocol = ModBusType
        Dim ncp As Byte

        If dl <= 0 Then
            ModbusDecoder = 0
            Exit Function
        End If

        If mbus = ModbusProtocol.Modbus_RTU Then
            ncp = 0
        ElseIf mbus = ModbusProtocol.Modbus_Ascii Then
            ncp = 1
        ElseIf mbus = ModbusProtocol.Modbus_TCP Then
            ncp = 2
        ElseIf mbus = ModbusProtocol.Modbus_UDP Then
            ncp = 3
        Else
            '未知解码协议
            ModbusDecoder = -1
            Exit Function
        End If

        Dim didp As Byte '设备ID
        Dim fc As Byte '功能码
        Dim fn As UInt16 'TCPUDP帧号
        Dim startadd As UInt16 '起始地址
        Dim sp(1024) As UInt16
        Dim sl As Int32 = sp.Length

        ModbusDecoder = FUN_Modbus_Master_Decoder(ncp, dp, dl, didp, fc, fn, startadd, sp, sl)
        If ModbusDecoder > 0 Then
            '有解出内容   

            If fc >= 128 Then
                '出错了
                If DeviceAddress = didp And FunctionCode = fc - 128 Then
                    '是请求等待的内容
                    ErrorCode = sp(0) '保存错误码
                    RetryCount = RetryNum '退出重试
                End If
            Else
                '未出错
                If DeviceAddress = didp And FunctionCode = fc Then
                    '是请求等待的内容
                    Dim tflag As Boolean = False
                    If mbus = ModbusProtocol.Modbus_TCP Or mbus = ModbusProtocol.Modbus_UDP Then
                        If TCPFrameCount = fn Then
                            '帧号一样
                            tflag = True
                        End If
                    Else
                        tflag = True
                    End If

                    If tflag = True Then
                        Select Case FunctionCode
                            Case FunCode.ReadCoils
                                If sl >= ReadWriteNumber Then
                                    ReDim CoilsValue(ReadWriteNumber - 1)
                                    For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
                                        CoilsValue(intex) = False
                                        If sp(intex) > 0 Then
                                            CoilsValue(intex) = True
                                        End If
                                    Next
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.ReadDiscreteInputs
                                If sl >= ReadWriteNumber Then
                                    ReDim CoilsValue(ReadWriteNumber - 1)
                                    For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
                                        CoilsValue(intex) = False
                                        If sp(intex) > 0 Then
                                            CoilsValue(intex) = True
                                        End If
                                    Next
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.ReadHoldingRegisters
                                If sl >= ReadWriteNumber Then
                                    ReDim RegisterValue(ReadWriteNumber - 1)
                                    For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
                                        RegisterValue(intex) = sp(intex)
                                    Next
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.ReadInputRegisters
                                If sl >= ReadWriteNumber Then
                                    ReDim RegisterValue(ReadWriteNumber - 1)
                                    For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
                                        RegisterValue(intex) = sp(intex)
                                    Next
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.WriteSingleCoil
                                If StartAddress = startadd Then
                                    ErrorCode = 0
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.WriteSingleRegister
                                If StartAddress = startadd Then
                                    ErrorCode = 0
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.WriteMultipleCoils
                                If StartAddress = startadd Then
                                    ErrorCode = 0
                                    RetryCount = RetryNum '退出重试
                                End If
                            Case FunCode.WriteMultipleRegisters
                                If StartAddress = startadd Then
                                    ErrorCode = 0
                                    RetryCount = RetryNum '退出重试
                                End If
                        End Select
                    End If
                End If
            End If

        End If
    End Function

    '****** ModbusDecodeThread相关 ***********
    Private Sub ModbusDecodeThread_InitAndStart()
        ModbusDecodeThread_Dispose()
        ModbusDecodeThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf ModbusDecodeThreadMethod)) '实例化线程对象
        ModbusDecodeThread.IsBackground = True '线程后台运行
        ModbusDecodeThread.Start() '启动线程
    End Sub

    Private Sub ModbusDecodeThread_Dispose()
        ModbusDecodeLoopFlag = False
        If ModbusDecodeThread IsNot Nothing Then
            If ModbusDecodeThread.IsAlive = True Then
                ModbusDecodeThread.Abort()
            End If
        End If
        ModbusDecodeThread = Nothing
    End Sub

    Private Sub ModbusDecodeThreadMethod()
        Dim cmddata(ReceBufferMaxSize) As Byte
        Dim rn As Integer
        ReceDeadDataMonitMS = -1
        Dim ByteNumTemp, ByteNum As Integer  '有效字节数暂存
        Dim bufferfullflag As Boolean = False '缓存满标志

        ModbusDecodeLoopFlag = True
        ByteNum = 0

        While ModbusDecodeLoopFlag = True
            Threading.Thread.Sleep(1)


            rn = ReceBuffer.BufferRead(False, cmddata, cmddata.Length) '预读
            ByteNumTemp = rn
            If rn > 0 Then
                '有读到数据
                bufferfullflag = False
                If rn = cmddata.Length Then
                    '缓存已满了
                    bufferfullflag = True
                End If

                rn = ModbusDecoder(cmddata, rn)

                If bufferfullflag = True And rn = 0 Then
                    '缓存满，但是又处理不了
                    'MsgBox("E1")
                    rn = -1
                End If

                If rn < 0 Then
                    '未能识别数据
                    'MsgBox("E2")
                    rn = (0 - rn)
                End If

                If rn > 0 Then
                    '已处理的字节数
                    'MsgBox(rn.ToString)
                    ReceBuffer.BufferReadPM(rn)
                    ByteNumTemp = 0
                End If
            End If

            '呆数据超时判断
            If ByteNum <> ByteNumTemp Then
                ByteNum = ByteNumTemp
                T10msCount = 0 '等待清零
                '计时清0
                If ByteNum > 0 Then
                    '启动定时器
                    ReceDeadDataMonitMS = 0
                Else
                    '关闭定时器
                    ReceDeadDataMonitMS = -1
                End If
            ElseIf ReceDeadDataMonitMS >= 0 Then
                ReceDeadDataMonitMS += 1
                If ReceDeadDataMonitMS >= ReceDeadDataMSN Then
                    '清接收缓存
                    If ReceBuffer IsNot Nothing Then
                        'MsgBox("E3")
                        'RaiseEvent DelDataEvent()
                        ReceBuffer.BufferReset()
                    End If
                End If
            End If

        End While

    End Sub

    '------------------------- ReceBuffer相关 ----------------------
    Private Sub ReceBuffer_Init()
        ReceBuffer_Dispose()
        ReceBuffer = New MyDll.BufferOPR(ReceBufferMaxSize)
        ReceBuffer.BufferReset()
    End Sub

    Private Sub ReceBuffer_Dispose()
        If ReceBuffer IsNot Nothing Then
            ReceBuffer.Dispose()
        End If
        ReceBuffer = Nothing
    End Sub



    Private Sub SelfReset()
        ModbusDecodeThread_Dispose()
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
