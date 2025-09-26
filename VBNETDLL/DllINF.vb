Public Class DllINF
    Implements IDisposable


    Public MyDllVerson As String = "V2.26.20250926"

    ''' <summary>
    ''' 获取本Dll的全文件名
    ''' </summary>
    ''' <returns>全文件名</returns>
    ''' <remarks></remarks>
    Public Function GetDllFullName() As String
        'GetPath = System.IO.Path.GetDirectoryName(New Uri(Me.GetType().Assembly.CodeBase).AbsolutePath)

        Dim _CodeBase As String = System.Reflection.Assembly.GetExecutingAssembly().CodeBase

        _CodeBase = _CodeBase.Substring(8, _CodeBase.Length - 8) '  // 8是 file:// 的长度

        Dim cchar1() As Char = {Chr(47)} 'chr(47)相当于'/'
        Dim arrSection() As String = _CodeBase.Split(cchar1) '_CodeBase.Split(new char[]{'/'})

        Dim _FolderPath As String = ""
        For i As Integer = 0 To arrSection.Length - 1 Step 1
            _FolderPath = _FolderPath & arrSection(i)
            If i < (arrSection.Length - 1) Then
                _FolderPath = _FolderPath & "\"
            End If
        Next

        GetDllFullName = _FolderPath


    End Function

    '更新日志
    '"V2.19.20220221"
    '    增加ServerTCP类中的OpenSeverListen函数的返回值
    '    增加NetOther类
    '"V2.20.20220222"
    '    增加支持返回多个IP地址的功能
    '"V2.21.20220311"
    '    增加返回本Dll的全文件名功能
    '"V2.22.20220325"
    '    新增加V2版的获取子字符串函数，为了弥补原版的不足之处
    '"V2.22.20220923"
    '    修改IniOPR类的WriteStrINI函数的返回值(非0成功 0失败)
    '"V2.23.20221014"
    '    增加Excel和Word文件的操作接口
    '"V2.23.20230105"
    '    ExcelOPR类中增加了连续读的接口
    '"V2.23.20230111"
    '    增加了ZipOPR类的接口
    '"V2.23.20230113"
    '    增加了StrCode类的接口
    '"V2.23.20230213"
    '    更新完善UDP类
    '    SingleUSBOPR的扫描中，pid和vid需要转为小写的
    '    修改InterTCPServerClass类中，每次触发接收数据事件时，最大的字节数由原来没限制，改为限制为1024字节，这样子，ServerTCP类最大的单次接收包为1024
    '    修改ClientTCP类中，每次触发接收数据事件时，最大的字节数由原来没限制，改为限制为1024字节。
    '"V2.23.20230308"
    '    ServerTCP类增加一个发送数据的接口
    '"V2.23.20230411"
    '    新增加PrinterOPR类，获取打印机名称
    '"V2.23.20230413"
    '    新增加QRcodeOPR类，QR码的生成和识别
    '"V2.23.20230417"
    '    NetOther类中增加判断端口是否被占的函数
    '"V2.23.20230426"
    '    修复InterTCPServerClass模块中 关于 侦听套接字解绑 和 连接套接字解绑 的bug
    '"V2.23.20230427"
    '    修复ClientTCP类发送函数无法阻塞的问题，原来是因为发送缓存设置不当，需要将其设置为0，才会阻塞发送
    '    ClientTCP类增加了非阻塞连接时，连接失败的事件。
    '    修复了ServerTCP类发送函数一样的无法阻塞发送的问题，原因同上。
    '"V2.24.20230511"
    '    增加了JsonOPR操作类的接口
    '"V2.24.20230517"
    '    修复ClientTCP类关闭时，如果发送缓存有数据会丢失的问题。（不能使用Close，只能使用Disconnect）
    '"V2.24.20230522"
    '    修复BufferOPR类写入时，先不更新写索引号，等写好后再更新写索引号。
    '"V2.24.20230529"
    '    增加ParaOPR2类，
    '    在NetOther类中，增加了CompareIP和CheckIPOnRange接口
    '"V2.24.20230613"
    '    TCPServer类 和 TCPClient类的接收线程增加Threading.Thread.Sleep(1)
    '"V2.24.20230630"
    '    更新ParaOPR2类的功能
    '"V2.24.20230703"
    '    更新ParaOPR2类的功能，增加状态修改的接口
    '    ParaOPR2类使用上状态栏
    '    ParaOPR2类增加行序号
    '    ParaOPR2类下拉框选择后自动退出编辑状态
    '"V2.24.20230709"
    '    NetOther类中增加获取网卡信息的结构体 和 方法
    '    NetOther类中优化了CheckIsNetIP的方法
    '    UDP类重构，重写
    '    修复ParaOPR2类中当路径不存在时，创建ini文件失败的Bug
    '"V2.24.20230717"
    '    BufferOPR类中增加带偏移量的写缓存接口
    '"V2.24.20230720"
    '    ParaOPR2类中参数属性增加输入MAC类型
    '    NetOther类中增加CheckIsNetMAC判断是否为MAC地址
    '"V2.24.20230721"
    '    ParaOPR2类中参数属性增加 指令按键 类型
    '    StrCode类中增加支持转义字符串 转 字节数组的接口
    '"V2.24.20230825"
    '    增加TCP类，实现TCPS 和 TCPC同体的功能。
    '"V2.25.20230907"
    '    增加RemoteParaOPR_W类
    '    增加打印机重命令接口PrinterRename
    '"V2.25.20230908"
    '    TCP类中增加侦听失败事件
    '"V2.25.20230914"
    '    修复字符串转字节，当字符串为空时会出错的Bug
    '    修复参数页中，参数设置Json字符串中，当值为空时，下发null，改为下发两个紧邻的""
    '"V2.25.20230915"
    '    远程参数操作类中将用户模式改为命令模块，并增加进阶级命令。
    '"V2.25.20230921"
    '    FileOPR类中更新了保存数据时，增加每保存一次，调用一次Pulsh，目的使流中的数据更新到文件系统中。
    '    TCP类中更新了关闭发送挥手并等待对方关闭的功能，增加非阻塞发送操作
    '"V2.25.20230923"
    '    增加了LocalPara类，该类为第三层类，接口更简单，提供本地参数操作的接口
    '"V2.25.20230926"
    '    对参数操作类的名类进行更名
    '    增加远程参数操作后端的类
    '"V2.25.20231007"
    '    更新远程参数操作前端类接口，增加了发送数据的线程，由该线程来触发OutDataEvent，目的是为了防止UI线程被卡住
    '    远程和本地参数操作中，更改参数恢复出厂值的提示，从原来读取成功 改为 恢复出厂值成功。
    '    增加FolderOPR类
    '"V2.25.20231010"
    '    更新了ParaTabPage_Base类中参数合法性在类型为输入数值时，范围在有符号超过4294967295/2时出错的问题。
    '    修复了ParaTabPage类中SetParaAttributeToIni接口时，如果是只读模式也会被修改的Bug
    '"V2.25.20231013"
    '    更新了IniOPR类中，关于写参数时，如果ini文件不存在时，无法自动建立文件的问题，原因是因为在没有路径完整的情况下，是无法自动建立ini文件的。
    '"V2.25.20231016"
    '    增加CheckUpdateCnfOPR类
    '    增加ToolOPR类
    '"V2.25.20231031"
    '    在NetOther类中，优化了获取本机IP地址的功能，在多IP情况下，会内嵌IP选择窗口。
    '    远程参数操作中，增加了AT+VersionGetAllPara命令的识别，星谷项目下的类也增加此命令的识别
    '    增加操作记录类OperationRecordsOPR
    '"V2.25.20231127"
    '    增加ProcessOPR类
    '    增加FileUpdateTrans类 和 FileUpdateTrans_C类，用于文件更新传输用
    '    更新并优化TCP类中关于连接和侦听的操作（原来CtrlThread_InitAndStart没有携带参数，有可能会导致连接 或 侦听在调试状态下可以，但是纯运行状态下却不行的原因，修改后，增加了参数）
    '"V2.25.20231129"
    '    增加FileUpdateTrans_S类
    '"V2.25.20231203"
    '    Starmach_NetPrint_ProtocolDecode类 和 RemotePara_ATCmdDecode类 的AT命令解码内核 替换为CommandDecoding类
    '"V2.25.20240129"
    '    更新参数操作类，支持双（多）语言操作
    '    本地参数操作 和 远程后台操作 合成一个LParaOPR类


#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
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
