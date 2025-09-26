Public Class Master_ModBusOPR
    Implements IDisposable

    Private Declare Function System_CRC16 Lib "MyMFCDll.dll" (ByVal dp() As Byte, ByVal dl As UInt16) As UInt16
    Private Declare Function System_LRC8 Lib "MyMFCDll.dll" (ByVal dp() As Byte, ByVal dl As UInt16) As Byte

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
        Dim sd() As Byte = Nothing

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadCoils '暂存功能码
        ReadWriteNumber = rn '暂存读写个数




        If cp = ModbusProtocol.Modbus_RTU Then
            '开始组织数据
            sd = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0, 0}
            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位

        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            Dim bt() As Byte = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0}
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            ReDim sd(bt.Length * 2 + 2)
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            sd = {TCPFrameCount \ 256, TCPFrameCount Mod 256, ModbusTCPCode \ 256, ModbusTCPCode Mod 256, 0, 6, DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256}

        Else
            errcode = -1
            ReadCoils = Nothing
            Exit Function
        End If












        '发送数据，并等待应答
        RetrySendByteData(sd)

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
        Dim sd() As Byte = Nothing

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadDiscreteInputs  '暂存功能码
        ReadWriteNumber = rn '暂存读写个数







        If cp = ModbusProtocol.Modbus_RTU Then
            '开始组织数据
            sd = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0, 0}
            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位

        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            Dim bt() As Byte = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0}
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            ReDim sd(bt.Length * 2 + 2)
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            sd = {TCPFrameCount \ 256, TCPFrameCount Mod 256, ModbusTCPCode \ 256, ModbusTCPCode Mod 256, 0, 6, DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256}


        Else
            errcode = -1
            ReadDiscreteInputs = Nothing
            Exit Function
        End If






        '发送数据，并等待应答
        RetrySendByteData(sd)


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
        Dim sd() As Byte = Nothing

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadHoldingRegisters   '暂存功能码
        ReadWriteNumber = rn '暂存读写个数






        If cp = ModbusProtocol.Modbus_RTU Then
            '开始组织数据
            sd = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0, 0}
            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位

        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            Dim bt() As Byte = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0}
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            ReDim sd(bt.Length * 2 + 2)
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            sd = {TCPFrameCount \ 256, TCPFrameCount Mod 256, ModbusTCPCode \ 256, ModbusTCPCode Mod 256, 0, 6, DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256}


        Else
            errcode = -1
            ReadHoldingRegisters = Nothing
            Exit Function
        End If














        '发送数据，并等待应答
        RetrySendByteData(sd)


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
        Dim sd() As Byte = Nothing

        '现场状态始化
        ErrorCode = -1
        'RetryCount = -1
        'TimeOut10msCount = TimeOutMs
        RegisterValue = Nothing
        CoilsValue = Nothing
        DeviceAddress = did '暂存设备地址
        FunctionCode = FunCode.ReadInputRegisters '暂存功能码
        ReadWriteNumber = rn '暂存读写个数






        If cp = ModbusProtocol.Modbus_RTU Then
            '开始组织数据
            sd = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0, 0}
            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            Dim bt() As Byte = {DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256, 0}
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            ReDim sd(bt.Length * 2 + 2)
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            sd = {TCPFrameCount \ 256, TCPFrameCount Mod 256, ModbusTCPCode \ 256, ModbusTCPCode Mod 256, 0, 6, DeviceAddress, FunctionCode, startadd \ 256, startadd Mod 256, ReadWriteNumber \ 256, ReadWriteNumber Mod 256}


        Else
            errcode = -1
            ReadInputRegisters = Nothing
            Exit Function
        End If










        '发送数据，并等待应答
        RetrySendByteData(sd)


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
        Dim sd() As Byte = Nothing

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








        If cp = ModbusProtocol.Modbus_RTU Then
            '开始组织数据
            sd = {DeviceAddress, FunctionCode, StartAddress \ 256, StartAddress Mod 256, RegisterValue(0) \ 256, RegisterValue(0) Mod 256, 0, 0}
            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位

        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            Dim bt() As Byte = {DeviceAddress, FunctionCode, StartAddress \ 256, StartAddress Mod 256, RegisterValue(0) \ 256, RegisterValue(0) Mod 256, 0}
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            ReDim sd(bt.Length * 2 + 2)
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            sd = {TCPFrameCount \ 256, TCPFrameCount Mod 256, ModbusTCPCode \ 256, ModbusTCPCode Mod 256, 0, 6, DeviceAddress, FunctionCode, StartAddress \ 256, StartAddress Mod 256, RegisterValue(0) \ 256, RegisterValue(0) Mod 256}

        Else
            errcode = -1
            Exit Function
        End If













        '发送数据，并等待应答
        RetrySendByteData(sd)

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
        Dim sd() As Byte = Nothing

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









        If cp = ModbusProtocol.Modbus_RTU Then
            '开始组织数据
            sd = {DeviceAddress, FunctionCode, StartAddress \ 256, StartAddress Mod 256, RegisterValue(0) \ 256, RegisterValue(0) Mod 256, 0, 0}
            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位
        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            Dim bt() As Byte = {DeviceAddress, FunctionCode, StartAddress \ 256, StartAddress Mod 256, RegisterValue(0) \ 256, RegisterValue(0) Mod 256, 0}
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            ReDim sd(bt.Length * 2 + 2)
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            sd = {TCPFrameCount \ 256, TCPFrameCount Mod 256, ModbusTCPCode \ 256, ModbusTCPCode Mod 256, 0, 6, DeviceAddress, FunctionCode, StartAddress \ 256, StartAddress Mod 256, RegisterValue(0) \ 256, RegisterValue(0) Mod 256}

        Else
            errcode = -1
            Exit Function
        End If











        '发送数据，并等待应答
        RetrySendByteData(sd)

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
        Dim sd() As Byte = Nothing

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






        If cp = ModbusProtocol.Modbus_RTU Then
            '申请空间
            Dim sn As UInteger = (9 + ReadWriteNumber \ 8)
            If ReadWriteNumber Mod 8 Then
                sn += 1
            End If
            ReDim sd(sn - 1)
            If sd.Length > 256 Then
                'RTU帧过大
                errcode = -1
                Exit Function
            End If

            '组织数据
            sd(0) = DeviceAddress '设备ID
            sd(1) = FunctionCode '功能码
            sd(2) = StartAddress \ 256 '起始地址高八位
            sd(3) = StartAddress Mod 256 '起始地址低八位
            sd(4) = ReadWriteNumber \ 256 '输出数量(通道数)高八位
            sd(5) = ReadWriteNumber Mod 256 '输出数量(通道数)低八位
            sd(6) = sd.Length - 9 '字节数
            '
            Dim rintex As Integer = 0
            For wbyte As Integer = 0 To sd(6) - 1 Step 1
                Dim nv As UInt16 = 0
                Dim addv As UInt16 = 1
                For wbit As Integer = 0 To 7 Step 1
                    If rintex < value.Length Then
                        If value(rintex) = True Then
                            nv += addv
                        End If
                    End If
                    rintex += 1
                    addv *= 2
                Next
                sd(7 + wbyte) = nv
            Next

            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位

        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            '申请空间
            Dim sn As UInteger = (8 + ReadWriteNumber \ 8)
            If ReadWriteNumber Mod 8 Then
                sn += 1
            End If
            Dim bt(sn - 1) As Byte
            ReDim sd(bt.Length * 2 + 2)
            If sd.Length > 513 Then
                'Ascii帧过大
                errcode = -1
                Exit Function
            End If

            '组织数据
            bt(0) = DeviceAddress '设备ID
            bt(1) = FunctionCode '功能码
            bt(2) = StartAddress \ 256 '起始地址高八位
            bt(3) = StartAddress Mod 256 '起始地址低八位
            bt(4) = ReadWriteNumber \ 256 '输出数量(通道数)高八位
            bt(5) = ReadWriteNumber Mod 256 '输出数量(通道数)低八位
            bt(6) = bt.Length - 8 '字节数----------------------------------
            '
            Dim rintex As Integer = 0
            For wbyte As Integer = 0 To bt(6) - 1 Step 1
                Dim nv As UInt16 = 0
                Dim addv As UInt16 = 1
                For wbit As Integer = 0 To 7 Step 1
                    If rintex < value.Length Then
                        If value(rintex) = True Then
                            nv += addv
                        End If
                    End If
                    rintex += 1
                    addv *= 2
                Next
                bt(7 + wbyte) = nv
            Next

            '计算LRC
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码


            '
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '开始组织数据
            '申请空间
            Dim sn As UInteger = (13 + ReadWriteNumber \ 8)
            If ReadWriteNumber Mod 8 Then
                sn += 1
            End If
            ReDim sd(sn - 1)

            '组织数据 
            sd(0) = TCPFrameCount \ 256
            sd(1) = TCPFrameCount Mod 256
            sd(2) = ModbusTCPCode \ 256
            sd(3) = ModbusTCPCode Mod 256
            sd(4) = (sd.Length - 6) \ 256
            sd(5) = (sd.Length - 6) Mod 256
            '
            sd(6) = DeviceAddress '设备ID
            sd(7) = FunctionCode '功能码
            sd(8) = StartAddress \ 256 '起始地址高八位
            sd(9) = StartAddress Mod 256 '起始地址低八位
            sd(10) = ReadWriteNumber \ 256 '输出数量(通道数)高八位
            sd(11) = ReadWriteNumber Mod 256 '输出数量(通道数)低八位
            sd(12) = sd.Length - 13 '字节数
            '
            Dim rintex As Integer = 0
            For wbyte As Integer = 0 To sd(12) - 1 Step 1
                Dim nv As UInt16 = 0
                Dim addv As UInt16 = 1
                For wbit As Integer = 0 To 7 Step 1
                    If rintex < value.Length Then
                        If value(rintex) = True Then
                            nv += addv
                        End If
                    End If
                    rintex += 1
                    addv *= 2
                Next
                sd(13 + wbyte) = nv
            Next

        Else
            errcode = -1
            Exit Function
        End If














        '发送数据，并等待应答
        RetrySendByteData(sd)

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
        Dim sd() As Byte = Nothing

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









        If cp = ModbusProtocol.Modbus_RTU Then
            '申请空间
            Dim sn As UInteger = (9 + ReadWriteNumber * 2)
            ReDim sd(sn - 1)
            If sd.Length > 256 Then
                'RTU帧过大
                errcode = -1
                Exit Function
            End If

            '组织数据
            sd(0) = DeviceAddress '设备ID
            sd(1) = FunctionCode '功能码
            sd(2) = StartAddress \ 256 '起始地址高八位
            sd(3) = StartAddress Mod 256 '起始地址低八位
            sd(4) = ReadWriteNumber \ 256 '输出数量(通道数)高八位
            sd(5) = ReadWriteNumber Mod 256 '输出数量(通道数)低八位
            sd(6) = sd.Length - 9 '字节数
            '
            Dim wintex As Integer = 7
            For rn As Integer = 0 To ReadWriteNumber - 1 Step 1
                sd(wintex) = value(rn) \ 256
                sd(wintex + 1) = value(rn) Mod 256
                wintex += 2
            Next

            '计算CRC16
            Dim crc16 As UInt16 = System_CRC16(sd, sd.Length - 2)
            sd(sd.Length - 2) = crc16 Mod 256 '倒数第2个数据填入crc16的低位
            sd(sd.Length - 1) = crc16 \ 256 '倒数第1个数据填入crc16的高位

        ElseIf cp = ModbusProtocol.Modbus_Ascii Then
            '申请空间
            Dim sn As UInteger = (8 + ReadWriteNumber * 2)
            Dim bt(sn - 1) As Byte
            ReDim sd(bt.Length * 2 + 2)
            If sd.Length > 513 Then
                'Ascii帧过大
                errcode = -1
                Exit Function
            End If

            '组织数据
            bt(0) = DeviceAddress '设备ID
            bt(1) = FunctionCode '功能码
            bt(2) = StartAddress \ 256 '起始地址高八位
            bt(3) = StartAddress Mod 256 '起始地址低八位
            bt(4) = ReadWriteNumber \ 256 '输出数量(通道数)高八位
            bt(5) = ReadWriteNumber Mod 256 '输出数量(通道数)低八位
            bt(6) = bt.Length - 8 '字节数
            '
            Dim wintex As Integer = 7
            For rn As Integer = 0 To ReadWriteNumber - 1 Step 1
                bt(wintex) = value(rn) \ 256
                bt(wintex + 1) = value(rn) Mod 256
                wintex += 2
            Next

            '计算LRC
            bt(bt.Length - 1) = System_LRC8(bt, bt.Length - 1) '计算出LRC码
            '
            sd(0) = &H3A
            '组织数据
            Dim woffset As Integer = 1
            Dim btemp() As Byte
            For pn As Integer = 0 To bt.Length - 1 Step 1
                btemp = ByteToTwoChar(bt(pn))
                sd(woffset) = btemp(0)
                sd(woffset + 1) = btemp(1)
                woffset += 2
            Next
            '放入回车换行
            sd(woffset) = &HD
            sd(woffset + 1) = &HA

        ElseIf cp = ModbusProtocol.Modbus_TCP Or cp = ModbusProtocol.Modbus_UDP Then
            TCPFrameCount += 1
            '组织数据
            Dim sn As UInteger = (13 + ReadWriteNumber * 2)
            ReDim sd(sn - 1)

            '组织数据
            sd(0) = TCPFrameCount \ 256
            sd(1) = TCPFrameCount Mod 256
            sd(2) = ModbusTCPCode \ 256
            sd(3) = ModbusTCPCode Mod 256
            sd(4) = (sd.Length - 6) \ 256
            sd(5) = (sd.Length - 6) Mod 256
            '
            sd(6) = DeviceAddress '设备ID
            sd(7) = FunctionCode '功能码
            sd(8) = StartAddress \ 256 '起始地址高八位
            sd(9) = StartAddress Mod 256 '起始地址低八位
            sd(10) = ReadWriteNumber \ 256 '输出数量(通道数)高八位
            sd(11) = ReadWriteNumber Mod 256 '输出数量(通道数)低八位
            sd(12) = sd.Length - 13 '字节数
            '
            Dim wintex As Integer = 13
            For rn As Integer = 0 To ReadWriteNumber - 1 Step 1
                sd(wintex) = value(rn) \ 256
                sd(wintex + 1) = value(rn) Mod 256
                wintex += 2
            Next

        Else
            errcode = -1
            Exit Function
        End If













        '发送数据，并等待应答
        RetrySendByteData(sd)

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
    Private Sub RetrySendByteData(ByVal dp() As Byte)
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

                While ((RetryCount < RetryNum) And (dp.Length > offset))
                    dl = dp.Length - offset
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

    '字节扩展2个字符,如0x12，扩展成0x31和0x32
    Private Function ByteToTwoChar(ByVal bd As Byte) As Byte()
        Dim sd() As Byte = {0, 0}

        Dim highByte As Byte = bd \ 16
        Dim lowByte As Byte = bd Mod 16

        If highByte >= 0 And highByte <= 9 Then
            highByte += &H30
        ElseIf highByte >= 10 And highByte <= 15 Then
            highByte -= 10
            highByte += &H41
        End If

        If lowByte >= 0 And lowByte <= 9 Then
            lowByte += &H30
        ElseIf lowByte >= 10 And lowByte <= 15 Then
            lowByte -= 10
            lowByte += &H41
        End If

        sd(0) = highByte
        sd(1) = lowByte
        ByteToTwoChar = sd
    End Function

    '处理错误功能码
    Private Sub ProcessErrorFunCode(ByVal dp() As Byte, ByVal dl As Integer)
        '判断是否未知功能码
        Select Case dp(1) - 128
            Case FunCode.ReadCoils '读线圈                                    
            Case FunCode.ReadDiscreteInputs '读离散输入
            Case FunCode.ReadHoldingRegisters '读保持寄存器
            Case FunCode.ReadInputRegisters '读输入寄存器
            Case FunCode.WriteSingleCoil '写单个线圈
            Case FunCode.WriteSingleRegister '写单个寄存器
            Case FunCode.WriteMultipleCoils '写多个线圈
            Case FunCode.WriteMultipleRegisters '写多个寄存器
            Case Else
                '未知功能码
                Exit Sub
        End Select

        '判断是否请求等待应答
        If DeviceAddress = dp(0) And FunctionCode = (dp(1) - 128) Then
            '是请求等待的应答
            ErrorCode = dp(2) '保存错误码
            RetryCount = RetryNum '退出重试
        Else
            '不是--------考虑统一使用事件提示？？？

        End If

    End Sub

    '处理读功能码
    Private Sub ProcessReadFunCode(ByVal dp() As Byte, ByVal dl As Integer)

        '校验OK------取出各个值
        If dp(1) = FunCode.ReadCoils Or dp(1) = FunCode.ReadDiscreteInputs Then
            '如果功能码----->读线圈、读离散输入
            Dim resulttemp(dp(2) * 8 - 1) As Boolean
            Dim fillintex As Integer = 0
            Dim pbyte As Byte
            For bytenum As Integer = 0 To dp(2) - 1 Step 1
                pbyte = dp(3 + bytenum)
                For bitnum As Integer = 0 To 7 Step 1
                    If pbyte Mod 2 = 0 Then
                        '能够被2整除，表示最低位为0
                        resulttemp(fillintex) = False
                    Else
                        resulttemp(fillintex) = True
                    End If
                    fillintex += 1
                    pbyte \= 2 '整除2，相当于右移1位
                Next
            Next

            '判断是否请求等待应答
            If DeviceAddress = dp(0) And FunctionCode = dp(1) And resulttemp.Length >= ReadWriteNumber Then
                '是请求等待的应答
                ReDim CoilsValue(ReadWriteNumber - 1)
                For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
                    CoilsValue(intex) = resulttemp(intex)
                Next
                RetryCount = RetryNum '退出重试
            Else
                '不是--------考虑统一使用事件提示？？？

            End If
        ElseIf dp(1) = FunCode.ReadHoldingRegisters Or dp(1) = FunCode.ReadInputRegisters Then
            '如果功能码----->读保持寄存器、读输入寄存器
            Dim resulttemp((dp(2) \ 2) - 1) As UInt16
            For bytenum As Integer = 0 To resulttemp.Length - 1 Step 1
                resulttemp(bytenum) = (dp(bytenum * 2 + 3) * 256 + dp(bytenum * 2 + 4))
            Next

            '判断是否请求等待应答
            If DeviceAddress = dp(0) And FunctionCode = dp(1) And resulttemp.Length >= ReadWriteNumber Then
                '是请求等待的应答
                ReDim RegisterValue(ReadWriteNumber - 1)
                For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
                    RegisterValue(intex) = resulttemp(intex)
                Next
                RetryCount = RetryNum '退出重试
            Else
                '不是--------考虑统一使用事件提示？？？

            End If
        End If

    End Sub

    '处理写功能码
    Private Sub ProcessWriteFunCode(ByVal dp() As Byte, ByVal dl As Integer)
        If dp(1) = FunCode.WriteSingleCoil Or dp(1) = FunCode.WriteSingleRegister Then
            '比较 设备地址、功能码、输出地址、输出值是否为等待响应
            If DeviceAddress = dp(0) And FunctionCode = dp(1) And StartAddress = (dp(2) * 256 + dp(3)) And RegisterValue IsNot Nothing Then

                If RegisterValue(0) = (dp(4) * 256 + dp(5)) Then
                    '输出值一样--->是请求等待的应答
                    ErrorCode = 0
                    RetryCount = RetryNum '退出重试
                End If
            Else
                '不是--------考虑统一使用事件提示？？？

            End If
        ElseIf dp(1) = FunCode.WriteMultipleCoils Or dp(1) = FunCode.WriteMultipleRegisters Then
            '比较 设备地址、功能码、输出地址、输出数量是否为等待响应
            If DeviceAddress = dp(0) And FunctionCode = dp(1) And StartAddress = (dp(2) * 256 + dp(3)) And ReadWriteNumber = (dp(4) * 256 + dp(5)) Then
                '是请求等待的应答
                ErrorCode = 0
                RetryCount = RetryNum '退出重试
            Else
                '不是--------考虑统一使用事件提示？？？

            End If
        End If

    End Sub

    '------------------------ Modbus解码相关 ----------------------
    ''' <summary>
    ''' RTU解码
    ''' </summary>
    ''' <param name="dp">待解码数组</param>
    ''' <param name="dl">待解码字节数</param>
    ''' <returns>
    ''' 大于0表示已解码字节数(意思是有识别到一条完整的命令及所含的数据) 
    ''' 小于0表示未能识别的字节数（意思是希望删除未能识别的字节数） 
    ''' 等于0等待更多数据（意思是有识别到命令，但是未完整，不要删除数据，要等更多的数据）
    ''' </returns>
    Private Function Modbus_RTU_Decoder(ByVal dp() As Byte, ByVal dl As Integer) As Integer
        Dim needbytenum As UInt16
        '判断设备站号是否非法
        If dp(0) > 247 Then
            '非法站号
            Modbus_RTU_Decoder = -1
            Exit Function
        End If

        If dl < 2 Then
            '数据量不够
            Modbus_RTU_Decoder = 0
            Exit Function
        End If


        '判断是否错误功能码
        If dp(1) >= 128 Then
            '错误功能码**********************************************************************************
            needbytenum = 5

            '判断数据量是否够
            If dl < needbytenum Then
                '数据不够
                Modbus_RTU_Decoder = 0 '数据不够
                Exit Function
            End If

            '判断CRC16校验是否正确
            If CRC16_Check(dp, needbytenum) = False Then
                'CRC16校验错误
                Modbus_RTU_Decoder = -1 '删除1字节
                Exit Function
            End If

            '判断是否未知功能码
            ProcessErrorFunCode(dp, dl)
            'Select Case dp(1) - 128
            '    Case FunCode.ReadCoils '读线圈                                    
            '    Case FunCode.ReadDiscreteInputs '读离散输入
            '    Case FunCode.ReadHoldingRegisters '读保持寄存器
            '    Case FunCode.ReadInputRegisters '读输入寄存器
            '    Case FunCode.WriteSingleCoil '写单个线圈
            '    Case FunCode.WriteSingleRegister '写单个寄存器
            '    Case FunCode.WriteMultipleCoils '写多个线圈
            '    Case FunCode.WriteMultipleRegisters '写多个寄存器
            '    Case Else
            '        '未知功能码
            '        Modbus_RTU_Decoder = -1 '删除1字节
            '        Exit Function
            'End Select

            ''判断是否请求等待应答
            'If DeviceAddress = dp(0) And FunctionCode = (dp(1) - 128) Then
            '    '是请求等待的应答
            '    ErrorCode = dp(2) '保存错误码
            '    RetryCount = RetryNum '退出重试
            'Else
            '    '不是--------考虑统一使用事件提示？？？

            'End If

            Modbus_RTU_Decoder = needbytenum '删除needbytenum个字节
            Exit Function


            '正确功能码**********************************************************************************
        ElseIf dp(1) = FunCode.ReadCoils Or dp(1) = FunCode.ReadDiscreteInputs Or dp(1) = FunCode.ReadHoldingRegisters Or dp(1) = FunCode.ReadInputRegisters Then
            '如果功能码----------------------------------------------------------------->读线圈、读离散输入、读保持寄存器、读输入寄存器
            If dl < 3 Then
                '数据量不够
                Modbus_RTU_Decoder = 0
                Exit Function
            End If

            needbytenum = (dp(2) + 5)
            If dl < needbytenum Then
                '数据量不够
                Modbus_RTU_Decoder = 0
                Exit Function
            End If

            'CRC16校验
            If CRC16_Check(dp, needbytenum) = False Then
                'CRC16校验出错
                Modbus_RTU_Decoder = -1 '
                Exit Function
            End If

            '校验OK------取出各个值
            ProcessReadFunCode(dp, dl)

            'If dp(1) = FunCode.ReadCoils Or dp(1) = FunCode.ReadDiscreteInputs Then
            '    '如果功能码----->读线圈、读离散输入
            '    Dim resulttemp(dp(2) * 8 - 1) As Boolean
            '    Dim fillintex As Integer = 0
            '    Dim pbyte As Byte
            '    For bytenum As Integer = 0 To dp(2) - 1 Step 1
            '        pbyte = dp(3 + bytenum)
            '        For bitnum As Integer = 0 To 7 Step 1
            '            If pbyte Mod 2 = 0 Then
            '                '能够被2整除，表示最低位为0
            '                resulttemp(fillintex) = False
            '            Else
            '                resulttemp(fillintex) = True
            '            End If
            '            fillintex += 1
            '            pbyte \= 2 '整除2，相当于右移1位
            '        Next
            '    Next

            '    '判断是否请求等待应答
            '    If DeviceAddress = dp(0) And FunctionCode = dp(1) And resulttemp.Length >= ReadWriteNumber Then
            '        '是请求等待的应答
            '        ReDim CoilsValue(ReadWriteNumber - 1)
            '        For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
            '            CoilsValue(intex) = resulttemp(intex)
            '        Next
            '        RetryCount = RetryNum '退出重试
            '    Else
            '        '不是--------考虑统一使用事件提示？？？

            '    End If
            'ElseIf dp(1) = FunCode.ReadHoldingRegisters Or dp(1) = FunCode.ReadInputRegisters Then
            '    '如果功能码----->读保持寄存器、读输入寄存器
            '    Dim resulttemp((dp(2) \ 2) - 1) As UInt16
            '    For bytenum As Integer = 0 To resulttemp.Length - 1 Step 1
            '        resulttemp(bytenum) = (dp(bytenum * 2 + 3) * 256 + dp(bytenum * 2 + 4))
            '    Next

            '    '判断是否请求等待应答
            '    If DeviceAddress = dp(0) And FunctionCode = dp(1) And resulttemp.Length >= ReadWriteNumber Then
            '        '是请求等待的应答
            '        ReDim RegisterValue(ReadWriteNumber - 1)
            '        For intex As Integer = 0 To ReadWriteNumber - 1 Step 1
            '            RegisterValue(intex) = resulttemp(intex)
            '        Next
            '        RetryCount = RetryNum '退出重试
            '    Else
            '        '不是--------考虑统一使用事件提示？？？

            '    End If
            'End If

            Modbus_RTU_Decoder = needbytenum
            Exit Function




        ElseIf dp(1) = FunCode.WriteSingleCoil Or dp(1) = FunCode.WriteSingleRegister Or dp(1) = FunCode.WriteMultipleCoils Or dp(1) = FunCode.WriteMultipleRegisters Then
            '如果是----------------------------------------------------------------->写单线圈、写单寄存器、写多线圈、写多寄存器
            needbytenum = 8
            If dl < needbytenum Then
                '数据量不够
                Modbus_RTU_Decoder = 0
                Exit Function
            End If

            'CRC16校验
            If CRC16_Check(dp, needbytenum) = False Then
                'CRC16校验出错
                Modbus_RTU_Decoder = -1 '
                Exit Function
            End If

            ProcessWriteFunCode(dp, dl)

            'If dp(1) = FunCode.WriteSingleCoil Or dp(1) = FunCode.WriteSingleRegister Then
            '    '比较 设备地址、功能码、输出地址、输出值是否为等待响应
            '    If DeviceAddress = dp(0) And FunctionCode = dp(1) And StartAddress = (dp(2) * 256 + dp(3)) And RegisterValue IsNot Nothing Then

            '        If RegisterValue(0) = (dp(4) * 256 + dp(5)) Then
            '            '输出值一样--->是请求等待的应答
            '            ErrorCode = 0
            '            RetryCount = RetryNum '退出重试
            '        End If
            '    Else
            '        '不是--------考虑统一使用事件提示？？？

            '    End If
            'ElseIf dp(1) = FunCode.WriteMultipleCoils Or dp(1) = FunCode.WriteMultipleRegisters Then
            '    '比较 设备地址、功能码、输出地址、输出数量是否为等待响应
            '    If DeviceAddress = dp(0) And FunctionCode = dp(1) And StartAddress = (dp(2) * 256 + dp(3)) And ReadWriteNumber = (dp(4) * 256 + dp(5)) Then
            '        '是请求等待的应答
            '        ErrorCode = 0
            '        RetryCount = RetryNum '退出重试
            '    Else
            '        '不是--------考虑统一使用事件提示？？？

            '    End If
            'End If


            '
            Modbus_RTU_Decoder = needbytenum
            Exit Function



        End If

        '未知功能码
        Modbus_RTU_Decoder = -1
        Exit Function

    End Function

    ''' <summary>
    ''' ASCii解码
    ''' </summary>
    ''' <param name="dpp"></param>
    ''' <param name="dl"></param>
    ''' <returns>
    ''' 大于0表示已解码字节数(意思是有识别到一条完整的命令及所含的数据) 
    ''' 小于0表示未能识别的字节数（意思是希望删除未能识别的字节数） 
    ''' 等于0等待更多数据（意思是有识别到命令，但是未完整，不要删除数据，要等更多的数据）
    ''' </returns>
    ''' <remarks></remarks>
    Private Function Modbus_ASCii_Decoder(ByVal dpp() As Byte, ByVal dl As Integer) As Integer

        Dim resultn As Integer
        Dim dp() As Byte = LRC8_CheckAndGet(dpp, dl, resultn)
        Modbus_ASCii_Decoder = resultn

        If resultn > 0 Then
            '校验正确的完整帧，需要处理

            '判断是否错误功能码
            If dp(1) >= 128 Then
                '错误功能码**********************************************************************************

                ProcessErrorFunCode(dp, dp.Length)
                Exit Function


                '正确功能码**********************************************************************************
            ElseIf dp(1) = FunCode.ReadCoils Or dp(1) = FunCode.ReadDiscreteInputs Or dp(1) = FunCode.ReadHoldingRegisters Or dp(1) = FunCode.ReadInputRegisters Then
                '如果功能码----------------------------------------------------------------->读线圈、读离散输入、读保持寄存器、读输入寄存器

                ProcessReadFunCode(dp, dp.Length)
                Exit Function


            ElseIf dp(1) = FunCode.WriteSingleCoil Or dp(1) = FunCode.WriteSingleRegister Or dp(1) = FunCode.WriteMultipleCoils Or dp(1) = FunCode.WriteMultipleRegisters Then
                '如果是----------------------------------------------------------------->写单线圈、写单寄存器、写多线圈、写多寄存器

                ProcessWriteFunCode(dp, dp.Length)
                Exit Function

            End If

        End If
        Modbus_ASCii_Decoder = resultn
    End Function

    ''' <summary>
    ''' TCPUDP解码
    ''' </summary>
    ''' <param name="dpp"></param>
    ''' <param name="dl"></param>
    ''' <returns>
    ''' 大于0表示已解码字节数(意思是有识别到一条完整的命令及所含的数据) 
    ''' 小于0表示未能识别的字节数（意思是希望删除未能识别的字节数） 
    ''' 等于0等待更多数据（意思是有识别到命令，但是未完整，不要删除数据，要等更多的数据）
    ''' </returns>
    ''' <remarks></remarks>
    Private Function Modbus_TCPUDP_Decoder(ByVal dpp() As Byte, ByVal dl As Integer) As Integer
        Dim resultn As Integer
        Dim dp() As Byte = TCP_CheckAndGet(dpp, dl, resultn)
        Modbus_TCPUDP_Decoder = resultn

        If resultn > 0 Then
            '校验正确的完整帧，需要处理

            '判断是否错误功能码
            If dp(1) >= 128 Then
                '错误功能码**********************************************************************************

                ProcessErrorFunCode(dp, dp.Length)
                Exit Function


                '正确功能码**********************************************************************************
            ElseIf dp(1) = FunCode.ReadCoils Or dp(1) = FunCode.ReadDiscreteInputs Or dp(1) = FunCode.ReadHoldingRegisters Or dp(1) = FunCode.ReadInputRegisters Then
                '如果功能码----------------------------------------------------------------->读线圈、读离散输入、读保持寄存器、读输入寄存器

                ProcessReadFunCode(dp, dp.Length)
                Exit Function


            ElseIf dp(1) = FunCode.WriteSingleCoil Or dp(1) = FunCode.WriteSingleRegister Or dp(1) = FunCode.WriteMultipleCoils Or dp(1) = FunCode.WriteMultipleRegisters Then
                '如果是----------------------------------------------------------------->写单线圈、写单寄存器、写多线圈、写多寄存器

                ProcessWriteFunCode(dp, dp.Length)
                Exit Function

            End If

        End If
        Modbus_TCPUDP_Decoder = resultn
    End Function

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

        If dl <= 0 Then
            ModbusDecoder = 0
            Exit Function
        End If

        If mbus = ModbusProtocol.Modbus_RTU Then
            ModbusDecoder = Modbus_RTU_Decoder(dp, dl)
            Exit Function
        ElseIf mbus = ModbusProtocol.Modbus_Ascii Then
            ModbusDecoder = Modbus_ASCii_Decoder(dp, dl)
            Exit Function
        ElseIf mbus = ModbusProtocol.Modbus_TCP Or mbus = ModbusProtocol.Modbus_UDP Then
            ModbusDecoder = Modbus_TCPUDP_Decoder(dp, dl)
            Exit Function
        End If

        '未知解码协议
        ModbusDecoder = -1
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

    '------------------------- CRC校验 -----------------------------
    'Private Function System_CRC16(ByVal dp() As Byte, ByVal dl As UInt16) As UInt16
    '    System_CRC16 = &HFFFF

    'End Function

    '此处输入的是一个完整的Modbus_RTU帧
    Private Function CRC16_Check(ByVal dp() As Byte, ByVal dl As UInteger) As Boolean
        CRC16_Check = False

        Dim crc16 As UInt16 = System_CRC16(dp, dl - 2)
        '数据中crc排列是小端格式，故
        Dim dcrc16 As UInt16 = dp(dl - 1) * 256 + dp(dl - 2)
        If dcrc16 = crc16 Then
            CRC16_Check = True '校验通过
        End If
    End Function


    '-------------------------------------------------------------------
    Private Enum OPRST
        Free '空闲
        WaitLow '等待低字节
        Wait0A '等待0x0a
    End Enum
    '校验数据并提取新的数据
    '如果resultf为0表示数据量不够
    '如果为正数，表示得到校验正确的完整帧后要删除的字节数
    '如果为负数，一般是-1，表示未能识别要删除的字节数
    Private Function LRC8_CheckAndGet(ByVal dp() As Byte, ByVal dl As UInteger, ByRef resultf As Integer) As Byte()
        LRC8_CheckAndGet = Nothing
        resultf = -1

        If dp(0) <> &H3A Then
            '不是起始符:
            Exit Function
        End If

        If dl = 1 Then
            '需要更多数据
            resultf = 0
            Exit Function
        End If


        Dim bytetemp1, bytetemp2 As Byte
        Dim oprstatus As OPRST = OPRST.Free
        Dim byteArray As New ArrayList
        byteArray.Clear()
        For rn As Integer = 1 To dl - 1 Step 1
            If oprstatus = OPRST.WaitLow Then
                '等待低字节
                If CheckHexChar(dp(rn), bytetemp2) = False Then
                    '错误
                    'resultf = -1
                    Exit Function
                End If
                byteArray.Add(bytetemp1 * 16 + bytetemp2)
                oprstatus = OPRST.Free

            ElseIf oprstatus = OPRST.Wait0A Then
                '等待0a
                If dp(rn) <> &HA Then
                    '错误
                    'resultf = -1
                    Exit Function
                End If
                '-------- 到此完整帧
                'resultf = rn + 1
                '判断LRC是否正确
                If byteArray.Count <= 1 Then
                    '错误
                    'resultf = -1
                    Exit Function
                End If
                '创建新数组
                Dim nba(byteArray.Count - 2) As Byte
                For wn As Integer = 0 To nba.Length - 1 Step 1
                    nba(wn) = byteArray(wn)
                Next
                '提取校验码
                Dim lrc As Byte = byteArray(byteArray.Count - 1)
                '比对校验码
                If System_LRC8(nba, nba.Length) <> lrc Then
                    '校验码不一样
                    'resultf = -1
                    Exit Function
                End If
                '校验码正确
                resultf = rn + 1
                LRC8_CheckAndGet = nba
                Exit Function

            Else
                '空
                If dp(rn) = &HD Then
                    oprstatus = OPRST.Wait0A
                ElseIf CheckHexChar(dp(rn), bytetemp1) = True Then
                    oprstatus = OPRST.WaitLow
                Else
                    '错误
                    'resultf = -1
                    Exit Function
                End If
            End If
        Next

        '需要更多数据
        resultf = 0
    End Function

    '判断一个字节是否为十六进制的字符
    Private Function CheckHexChar(ByVal cd As Byte, ByRef nd As Byte) As Boolean
        CheckHexChar = False
        If (cd >= &H30 And cd <= &H39) Then
            '数字型
            nd = cd - &H30
            CheckHexChar = True
            Exit Function
        ElseIf (cd >= &H41 And cd <= &H46) Then
            '大写
            nd = cd - &H41 + 10
            CheckHexChar = True
            Exit Function
        ElseIf (cd >= &H61 And cd <= &H66) Then
            '小写
            nd = cd - &H61 + 10
            CheckHexChar = True
            Exit Function
        End If
    End Function

    '--------------------------------------------------------------------------
    '校验数据并提取新的数据
    '如果resultf为0表示数据量不够
    '如果为正数，表示得到校验正确的完整帧后要删除的字节数
    '如果为负数，一般是-1，表示未能识别要删除的字节数
    Private Function TCP_CheckAndGet(ByVal dp() As Byte, ByVal dl As UInteger, ByRef resultf As Integer) As Byte()
        TCP_CheckAndGet = Nothing
        resultf = -1

        If dl < 2 Then
            '数据量不够
            resultf = 0
            Exit Function
        End If

        'TCPFrameCount
        Dim u16temp As UShort = dp(0) * 256 + dp(1)
        If u16temp <> TCPFrameCount Then
            '帧号不对
            Exit Function
        End If

        If dl < 6 Then
            '数量不够
            resultf = 0
            Exit Function
        End If

        u16temp = dp(2) * 256 + dp(3)
        If u16temp <> ModbusTCPCode Then
            '非法
            Exit Function
        End If

        '计算后续的字节数
        u16temp = dp(4) * 256 + dp(5)
        If dl < u16temp + 6 Then
            '数量不够
            resultf = 0
            Exit Function
        End If

        '一个完整帧
        resultf = u16temp + 6
        Dim offset As UInteger = 6
        Dim sd(u16temp - 1) As Byte
        For wn As Integer = 0 To sd.Length - 1 Step 1
            sd(wn) = dp(offset + wn)
        Next

        TCP_CheckAndGet = sd
    End Function


    ''此处输入的是一个完整的Modbus_Ascii帧，含起始:和结束0d0a
    'Private Function LRC8_Check(ByVal dp() As Byte, ByVal dl As UInteger, ByRef resultf As Boolean) As Byte()
    '    resultf = False
    '    LRC8_Check = Nothing

    '    '判断长度
    '    If dl <= 5 Then
    '        Exit Function
    '    End If

    '    '判断帧起始和结束
    '    If dp(0) <> &H3A Or dp(dl - 2) <> &HD Or dp(dl - 1) <> &HA Then
    '        Exit Function
    '    End If

    '    '判断剩余数据量
    '    Dim sybn As UInteger = dl - 5 '剩余字节量
    '    If (sybn Mod 2) > 0 Then
    '        '剩余的数据量不能被2整除
    '        Exit Function
    '    End If

    '    '定义新字节数组
    '    Dim nsd(sybn \ 2 - 1) As Byte

    '    '组织生成新字节数据
    '    Dim offset As Integer = 1
    '    Dim bytetemp1, bytetemp2 As Byte
    '    For nn As Integer = 0 To nsd.Length - 1 Step 1
    '        If CheckHexChar(dp(offset), bytetemp1) = False Then
    '            Exit Function
    '        End If
    '        If CheckHexChar(dp(offset + 1), bytetemp2) = False Then
    '            Exit Function
    '        End If
    '        offset += 2
    '        nsd(nn) = bytetemp1 * 16 + bytetemp2
    '    Next

    '    '整理校验部分
    '    If CheckHexChar(dp(offset), bytetemp1) = False Then
    '        Exit Function
    '    End If
    '    If CheckHexChar(dp(offset + 1), bytetemp2) = False Then
    '        Exit Function
    '    End If
    '    Dim lrcn As Byte = bytetemp1 * 16 + bytetemp2

    '    '计算新数据的LRC校验码
    '    If System_LRC8(nsd, nsd.Length) <> lrcn Then
    '        '校验码不一样
    '        Exit Function
    '    End If

    '    '校验码一样
    '    LRC8_Check = nsd
    '    resultf = True
    'End Function



    ' CRC16-CCITT polynomial in reverse bit order  
    'Private Const POLYNOMIAL As UInt16 = &H1021

    ' Initial value  
    'Private Const INITIAL_VALUE As UInt16 = &HFFFF

    'Function CalculateCRC16(ByVal dp() As Byte, ByVal dl As UInt16) As UInt16
    '    Dim crc As UInt16 = INITIAL_VALUE

    '    For i As UInt16 = 0 To dl - 1 'Step 1
    '        Dim index As Byte = Convert.ToByte(crc And &HFF) Xor dp(i)
    '        crc = (crc >> 8) Xor Convert.ToUInt16((POLYNOMIAL And ((UInt16)Convert.ToUInt32(<<index) >> 8)))  
    '    Next

    '     注意：CRC可能需要在最后进行一次异或操作以得到标准结果  
    '     如果你的CRC需要这样的操作，请取消以下行的注释  
    '     crc = crc Xor INITIAL_VALUE  

    '    Return crc
    'End Function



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
