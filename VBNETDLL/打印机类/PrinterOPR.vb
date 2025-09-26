Public Class PrinterOPR
    Implements IDisposable

    Private Declare Function PrintTCPPort_SetPortNum Lib "MyMFCDll.dll" (ByVal portname() As Byte, ByVal port() As Byte) As Integer

    Public Structure PrinterAttribute
        Dim Printer_PortName As String '打印端口名称
        Dim Printer_DriverName As String '打印机驱动名
        Dim Printer_Default As String '是否默认打印机
        Dim Printer_Status As String '打印机状态
        Dim Printer_WorkOffline As String '打印机是否离线 或 脱机
        Dim Printer_Comment As String '注释信息
        Dim Printer_Location As String '位置信息
        Dim Printer_BIDI As String '双向支持
    End Structure


    ''' <summary>
    ''' 根据打印机名 获取打印机属性信息
    ''' </summary>
    ''' <param name="printername">指定打印机名</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetPrinterAttribute(ByVal printername As String) As PrinterAttribute
        '需要增加引用System.Management
        Dim strQuery As String = String.Format("SELECT * from Win32_Printer")
        Dim searcher As System.Management.ManagementObjectSearcher = New System.Management.ManagementObjectSearcher(strQuery)
        Dim printers As System.Management.ManagementObjectCollection = searcher.Get()
        Dim printer As System.Management.ManagementBaseObject

        '遍历打印机名
        For Each printer In printers
            '寻找指定打印机名
            If StrComp(printer.Properties.Item("Name").Value, printername, CompareMethod.Text) = 0 Then
                '找到打印机名----设置属性信息
                Dim result As PrinterAttribute = Nothing
                result.Printer_PortName = printer.Properties.Item("PortName").Value
                result.Printer_Default = printer.Properties.Item("Default").Value
                result.Printer_DriverName = printer.Properties.Item("DriverName").Value
                result.Printer_Status = printer.Properties.Item("PrinterStatus").Value
                result.Printer_WorkOffline = printer.Properties.Item("WorkOffline").Value
                result.Printer_Comment = printer.Properties.Item("Comment").Value
                result.Printer_Location = printer.Properties.Item("Location").Value
                result.Printer_BIDI = printer.Properties.Item("EnableBIDI").Value
                GetPrinterAttribute = result
                Exit Function


                '//显示所有属性
                'Dim tmpData As System.Management.PropertyData
                'For Each tmpData In printer.Properties
                '    MsgBox(String.Format("{0}: {1}", tmpData.Name, tmpData.Value)) '上面的PortName等就是人tmpData.Name中得到的
                'Next

            End If
        Next
        GetPrinterAttribute = Nothing
    End Function

    ''' <summary>
    ''' 打印机重命名
    ''' </summary>
    ''' <param name="oldname">旧打印机名</param>
    ''' <param name="newname">新打印机名</param>
    ''' <returns>True:重命名成功 False:重命名失败</returns>
    ''' <remarks></remarks>
    Public Function PrinterRename(ByVal oldname As String, ByVal newname As String) As Boolean
        '需要增加引用System.Management
        PrinterRename = False

        If StrComp(oldname, "", CompareMethod.Text) = 0 Or StrComp(newname, "", CompareMethod.Text) = 0 Then
            Exit Function
        End If

        If StrComp(newname, oldname, CompareMethod.Text) = 0 Then
            PrinterRename = True
            Exit Function
        End If

        '需要添加引用.net 的 System.Management!!!!!
        Dim PrinterSQL As String = "SELECT * FROM Win32_Printer"
        Dim printers As Management.ManagementObjectCollection = New Management.ManagementObjectSearcher(PrinterSQL).Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, oldname, CompareMethod.Text) = 0 Then
                Dim newprintername() As Object = {newname} '新名字
                printer.InvokeMethod("RenamePrinter", newprintername) '开始改名
                PrinterRename = True
                Exit For
            End If
        Next
    End Function

    ''' <summary>
    ''' 将指定打印机设置为默认打印机
    ''' </summary>
    ''' <param name="printernames">指定的打印机名</param>
    ''' <returns>True:设置成功  False:设置失败</returns>
    ''' <remarks></remarks>
    Public Function SetDefaultPrinter(ByVal printernames As String) As Boolean
        SetDefaultPrinter = False

        If Trim(printernames).Equals("") = True Then
            Exit Function
        End If

        Dim PrinterSQL As String = "SELECT * FROM Win32_Printer"
        Dim printers As Management.ManagementObjectCollection = New Management.ManagementObjectSearcher(PrinterSQL).Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, printernames, CompareMethod.Text) = 0 Then
                printer.InvokeMethod("SetDefaultPrinter", Nothing) '开始设置为默认打印机
                SetDefaultPrinter = True
                Exit For
            End If
        Next
    End Function

    ''' <summary>
    ''' 指定打印机打印自检页
    ''' </summary>
    ''' <param name="printernames">指定的打印机名</param>
    ''' <returns>True:打印成功 False:打印失败</returns>
    ''' <remarks></remarks>
    Public Function PrinterPrintTestPage(ByVal printernames As String) As Boolean
        PrinterPrintTestPage = False

        If Trim(printernames).Equals("") = True Then
            Exit Function
        End If

        Dim PrinterSQL As String = "SELECT * FROM Win32_Printer"
        Dim printers As Management.ManagementObjectCollection = New Management.ManagementObjectSearcher(PrinterSQL).Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, printernames, CompareMethod.Text) = 0 Then
                printer.InvokeMethod("PrintTestPage", Nothing) '开始打印自检页
                PrinterPrintTestPage = True
                Exit For
            End If
        Next
    End Function

    ''' <summary>
    ''' 取消指定打印机的所有打印任务
    ''' </summary>
    ''' <param name="printernames">指定的打印机名</param>
    ''' <returns>True:取消成功 False:取消失败</returns>
    ''' <remarks></remarks>
    Public Function CancelAllJobs(ByVal printernames As String) As Boolean
        CancelAllJobs = False

        If Trim(printernames).Equals("") = True Then
            Exit Function
        End If

        Dim PrinterSQL As String = "SELECT * FROM Win32_Printer"
        Dim printers As Management.ManagementObjectCollection = New Management.ManagementObjectSearcher(PrinterSQL).Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, printernames, CompareMethod.Text) = 0 Then
                printer.InvokeMethod("CancelAllJobs", Nothing) '开始取消所有打印作业
                CancelAllJobs = True
                Exit For
            End If
        Next
    End Function


    ''' <summary>
    ''' 恢复指定打印机的打印任务
    ''' </summary>
    ''' <param name="printernames">指定的打印机名</param>
    ''' <returns>True:恢复成功 False:恢复失败</returns>
    ''' <remarks></remarks>
    Public Function ResumeJobs(ByVal printernames As String) As Boolean
        ResumeJobs = False

        If Trim(printernames).Equals("") = True Then
            Exit Function
        End If

        Dim PrinterSQL As String = "SELECT * FROM Win32_Printer"
        Dim printers As Management.ManagementObjectCollection = New Management.ManagementObjectSearcher(PrinterSQL).Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, printernames, CompareMethod.Text) = 0 Then
                printer.InvokeMethod("Resume", Nothing) '开始恢复
                ResumeJobs = True
                Exit For
            End If
        Next
    End Function

    ''' <summary>
    ''' 暂停指定打印机的打印任务
    ''' </summary>
    ''' <param name="printernames">指定的打印机名</param>
    ''' <returns>True:暂停成功 False:暂停失败</returns>
    ''' <remarks></remarks>
    Public Function PauseJobs(ByVal printernames As String) As Boolean
        PauseJobs = False

        If Trim(printernames).Equals("") = True Then
            Exit Function
        End If

        Dim PrinterSQL As String = "SELECT * FROM Win32_Printer"
        Dim printers As Management.ManagementObjectCollection = New Management.ManagementObjectSearcher(PrinterSQL).Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, "Starmach TH-330 (副本 1)", CompareMethod.Text) = 0 Then
                printer.InvokeMethod("Pause", Nothing) '开始暂停
                PauseJobs = True
                Exit For
            End If
        Next
    End Function


    ''' <summary>
    ''' 删除指定的打印机
    ''' </summary>
    ''' <param name="printernames">打印机名</param>
    ''' <returns>False:删除失败(可能不存在) True:删除成功</returns>
    ''' <remarks></remarks>
    Public Function PrinterDel(ByVal printernames As String) As Boolean
        '需要增加引用System.Management
        PrinterDel = False
        Dim strquery As String = String.Format("SELECT * from Win32_Printer")
        Dim searcher As System.Management.ManagementObjectSearcher = New System.Management.ManagementObjectSearcher(strquery)
        Dim printers As System.Management.ManagementObjectCollection = searcher.Get()
        For Each printer As Management.ManagementObject In printers
            '遍历所有打印机名
            Dim printerName As String = printer("name").ToString() '获取打印机名
            If StrComp(printerName, printernames, CompareMethod.Text) = 0 Then
                printer.Delete()
                PrinterDel = True
                Exit For
            End If
        Next
    End Function

    ''' <summary>
    ''' 添加打印机
    ''' </summary>
    ''' <param name="drivernames">驱动名</param>
    ''' <param name="portnames">端口名</param>
    ''' <param name="printernames">打印机名</param>
    ''' <returns>True:添加成功 False:添加失败</returns>
    ''' <remarks>需要驱动存在才可以(驱动备份中的驱动、打印服务器属性中的驱动)</remarks>
    Public Function PrinterAdd(ByVal drivernames As String, ByVal portnames As String, ByVal printernames As String) As Boolean
        PrinterAdd = False

        '需要增加对 打印机名、驱动名、端口名 是否存在且有效 的判断


        Dim strComputer As String = My.Computer.Name
        Dim objWMIService, objPrinter As Object
        objWMIService = GetObject("winmgmts:{impersonationLevel=impersonate}!\\" & strComputer & "\root\cimv2")

        objPrinter = objWMIService.Get("Win32_Printer").SpawnInstance_


        objPrinter.Name = printernames
        objPrinter.DriverName = drivernames
        objPrinter.PortName = portnames
        objPrinter.DeviceID = printernames
        'objPrinter.Location = "Athens, Greece"
        'objPrinter.Network = False
        'objPrinter.Shared = False '不共享
        'objPrinter.ShareName = "MyShareName"
        'objPrinter.Comment = "新的注释"

        Try
            objPrinter.Put_() '添加
            PrinterAdd = True
        Catch ex As Exception
            '添加打印机失败
            '可能 驱动不存在 或 端口名不存在 或 打印机名非法
            PrinterAdd = False
        End Try

    End Function

    '以下未完成
    '只会搜索出在 打印服务器属性中的驱动，但是驱动各份中的驱动未能检测出来
    '像使用Dpinst在没有接USB打印机时，安装了驱动之后，使用这个就检测不出来已安装了驱动!!!
    Public Sub GetAllPrinterDriver()
        Try
            ' 创建 ManagementObjectSearcher 对象，用于搜索打印机驱动程序  
            Dim searcher As New System.Management.ManagementObjectSearcher("select * from Win32_PrinterDriver")

            ' 遍历搜索结果并输出驱动程序名称  
            For Each printerDriver As System.Management.ManagementObject In searcher.Get()
                MsgBox("Driver Name: " & printerDriver("Name").ToString())
            Next
        Catch ex As Exception
            MsgBox("An error occurred: " & ex.Message)
        End Try
    End Sub







































    ' ''' <summary>
    ' ''' 输出所有的打印端口号
    ' ''' </summary>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Public Function OutAllPrintPortName() As String()
    '    Dim strQuery As String = String.Format("SELECT * from Win32_Printer")
    '    Dim searcher As System.Management.ManagementObjectSearcher = New System.Management.ManagementObjectSearcher(strQuery)
    '    Dim printers As System.Management.ManagementObjectCollection = searcher.Get()
    '    Dim printer As System.Management.ManagementBaseObject

    '    Dim ppn As New ArrayList
    '    ppn.Clear()

    '    '遍历打印机名
    '    For Each printer In printers
    '        ppn.Add(printer.Properties.Item("PortName").Value)
    '    Next
    '    GetPrinterAttribute = Nothing
    'End Function

    ''' <summary>
    ''' TCP打印端口 之 设置端口号
    ''' </summary>
    ''' <param name="portname">打印端口名称</param>
    ''' <param name="portnum">TCP端口号</param>
    ''' <returns>OK表示执行操作成功 其他表示失败</returns>
    ''' <remarks>不判断打印端口号名称是否存在</remarks>
    Public Function TCPPrintPort_SetPortNum(ByVal portname As String, ByVal portnum As Integer) As String
        TCPPrintPort_SetPortNum = "设置失败!!"
        '检查在目录下有没有MyMFCDLL和portprn文件
        If System.IO.File.Exists(My.Application.Info.DirectoryPath & "\MyMFCDll.dll") = False Then
            TCPPrintPort_SetPortNum = "缺少MyMFCDll.dll"
            Exit Function
        End If

        If System.IO.File.Exists(My.Application.Info.DirectoryPath & "\prnport.vbs") = False Then
            TCPPrintPort_SetPortNum = "缺少prnport.vbs"
            Exit Function
        End If

        If portnum < 1 Or portnum > 65535 Then
            TCPPrintPort_SetPortNum = "新的端口号非法!!!"
            Exit Function
        End If

        If StrComp(Trim(portname), "", CompareMethod.Text) = 0 Then
            TCPPrintPort_SetPortNum = "打印端口名称非法!!!"
            Exit Function
        End If

        Dim portnamebyte() As Byte = StrToByte(portname)
        Dim portnumbyte() As Byte = StrToByte(portnum.ToString)
        If PrintTCPPort_SetPortNum(portnamebyte, portnumbyte) = 0 Then
            TCPPrintPort_SetPortNum = "OK"
        End If
    End Function

    ''' <summary>
    ''' 获取本机打印机名称
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetPrinterName() As String()
        Dim arr As New ArrayList()
        Dim prtname() As String = Nothing
        For Each s As String In System.Drawing.Printing.PrinterSettings.InstalledPrinters
            arr.Add(s)
        Next
        If arr.Count > 0 Then
            ReDim prtname(arr.Count - 1)
            For n As Integer = 0 To arr.Count - 1 Step 1
                prtname(n) = arr(n)
            Next
        End If
        GetPrinterName = prtname
    End Function


    ''' <summary>
    ''' 查找使用指定驱动名的打印机名
    ''' </summary>
    ''' <param name="drivername">驱动名</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetPrinterNameBaseDriverName(ByVal drivername As String) As String()
        GetPrinterNameBaseDriverName = Nothing

        If drivername.Equals("") = False Then
            Dim strQuery As String = String.Format("SELECT * from Win32_Printer")
            Dim searcher As System.Management.ManagementObjectSearcher = New System.Management.ManagementObjectSearcher(strQuery)
            Dim printers As System.Management.ManagementObjectCollection = searcher.Get()
            Dim printer As System.Management.ManagementBaseObject

            Dim pn_arr As New ArrayList
            pn_arr.Clear()

            '//显示所有打印机的属性
            For Each printer In printers
                If StrComp(printer.Properties.Item("DriverName").Value, drivername, CompareMethod.Text) = 0 Then
                    pn_arr.Add(printer.Properties.Item("Name").Value)
                End If
            Next

            If pn_arr.Count > 0 Then
                Dim str(pn_arr.Count - 1) As String
                For n As Integer = 0 To str.Length - 1 Step 1
                    str(n) = pn_arr(n)
                Next
                GetPrinterNameBaseDriverName = str
            End If

        End If

    End Function

    'Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
    '    Dim strQuery As String = String.Format("SELECT * from Win32_Printer")
    '    Dim searcher As System.Management.ManagementObjectSearcher = New System.Management.ManagementObjectSearcher(strQuery)
    '    Dim printers As System.Management.ManagementObjectCollection = searcher.Get()
    '    Dim printer As System.Management.ManagementBaseObject

    '    '//显示所有打印机的属性
    '    For Each printer In printers

    '        Dim pn As String = "Starmach CP-520K"

    '        'pn = "CP-750K 123456123456"

    '        If StrComp(printer.Properties.Item("Name").Value, pn, CompareMethod.Text) = 0 Then
    '            '//显示部分常用属性
    '            MsgBox(printer.Properties.Item("Name").Value)                '//获取打印机名称
    '            MsgBox(printer.Properties.Item("PortName").Value)            '//获取打印机端口名称
    '            MsgBox(printer.Properties.Item("Default").Value)             '//获取打印机是否是默认打印机
    '            MsgBox(printer.Properties.Item("PrinterStatus").Value)       '//获取打印机工作状态
    '            MsgBox(printer.Properties.Item("WorkOffline").Value)         '//获取打印机是否离线或脱机

    '            '//显示所有属性
    '            Dim tmpData As System.Management.PropertyData
    '            For Each tmpData In printer.Properties
    '                MsgBox(String.Format("{0}: {1}", tmpData.Name, tmpData.Value))'上面的Name等就是人tmpData.Name中得到的
    '            Next
    '        End If





    '    Next
    'End Sub

    '获取打印机状态
    'Private Function PrinterStatusInt(ByVal printerName As String) As Integer
    '    Dim intt As Integer = -1
    '    Dim path As String = "win32_printer.DeviceId='" + printerName + "'"
    '    Dim printer As New ManagementObject(path)
    '    printer.Get()
    '    intt = Convert.ToInt32(printer.Properties("PrinterStatus").Value)
    '    Return intt
    'End Function



    'Public Function GetPrinterStatus(ByVal printerName As String) As String
    '    Dim arr As Integer = PrinterStatusInt(printerName)
    '    Dim status As String = ""
    '    Select Case arr
    '        Case 1, 2
    '            status = "未知"
    '            Exit Select
    '        Case 3
    '            status = "就绪"
    '            Exit Select
    '        Case 4, 7
    '            status = "正在打印"
    '            Exit Select
    '        Case 5
    '            status = "警告"
    '            Exit Select
    '        Case 6
    '            status = "暂停"
    '            Exit Select
    '        Case 8
    '            status = "脱机"
    '            Exit Select
    '        Case Else
    '            status = "错误"
    '            Exit Select
    '    End Select
    '    Return status
    'End Function


    '----------------------------------------------内部函数------------------------------------------
    '将字符串转为字节数组，末尾带有结束符
    Private Function StrToByte(ByVal str As String) As Byte()
        Dim otheropr As New MyDll.OtherFUN
        Dim strbyte() As Byte = otheropr.StringToByte_936(str)
        If strbyte.Length <= 0 Then
            StrToByte = Nothing
        Else
            Dim resultbyte(strbyte.Length) As Byte
            For n As Integer = 0 To strbyte.Length - 1 Step 1
                resultbyte(n) = strbyte(n)
            Next
            resultbyte(resultbyte.Length - 1) = 0 '以\0结尾
            StrToByte = resultbyte
        End If
        otheropr.Dispose()
    End Function

    '类释放 或 复位的函数
    Private Sub 自身复位()

    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                自身复位()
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
