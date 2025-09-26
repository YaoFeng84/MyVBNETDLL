Public Class ExcelOPR
    Implements IDisposable

    ''注意，需要将Microsoft.Office.Interop.Excel.dll复制到项目



    Private Excel文档 As Microsoft.Office.Interop.Excel.Application = Nothing
    Private Excel工作簿中间量 As Microsoft.Office.Interop.Excel.Workbooks = Nothing
    Private Excel工作簿 As Microsoft.Office.Interop.Excel.Workbook = Nothing


    ''' <summary>
    ''' 读单元格的值
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="range">单元格座标，如A1</param>
    ''' <param name="result">读到的值</param>
    ''' <returns>True:表示读取成功 False：表示读取失败</returns>
    ''' <remarks></remarks>
    Public Function ReadCellValue(ByVal ffn As String, ByVal sheet As String, ByVal range As String, ByRef result As String) As Boolean
        result = ""

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            ReadCellValue = False
            Exit Function
        End If

        Dim AppXls As New Microsoft.Office.Interop.Excel.Application
        Dim oBooks As Microsoft.Office.Interop.Excel.Workbooks = AppXls.Workbooks '需要使用oBooks这个变量来存放AppXls.Workbooks，否则quit后，进程将无法退出
        Dim workbook As Microsoft.Office.Interop.Excel.Workbook = Nothing
        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        AppXls.Visible = False

        '打开文档
        Try
            workbook = oBooks.Open(ffn) '开启时需要通过oBooks这个变量来开启，不能直接AppXls.Workbooks.Open(ffn)，否则quit后，进程将无法退出
        Catch ex As Exception
            xSheet = Nothing
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            ReadCellValue = False
            Exit Function
        End Try



        '打开表格
        Try
            '开表格
            xSheet = workbook.Sheets(sheet)
        Catch ex As Exception
            '工作簿不存在
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            ReadCellValue = False
            Exit Function
        End Try


        '执行 获取
        Try
            '执行 获取
            result = xSheet.Range(range).Value
            ReadCellValue = True
        Catch ex As Exception
            result = ""
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            ReadCellValue = False
            Exit Function
        End Try


        xSheet = Nothing
        workbook.Close(SaveChanges:=True)
        'oBooks.Close()
        oBooks = Nothing
        workbook = Nothing
        AppXls.Quit()
        AppXls = Nothing
    End Function

    ''' <summary>
    ''' 连续读单元格的值
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="range">单元格座标，如A1</param>
    ''' <param name="result">读到的值</param>
    ''' <returns>True:表示读取成功 False：表示读取失败</returns>
    ''' <remarks></remarks>
    Public Function ReadCellValue_GoOn(ByVal ffn As String, ByVal sheet As String, ByVal range As String, ByRef result As String) As Boolean

        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        If 打开Excel文档(ffn, sheet, xSheet) = False Then
            ReadCellValue_GoOn = False
            Exit Function
        End If

        '执行 获取
        result = xSheet.Range(range).Value
        ReadCellValue_GoOn = True

    End Function


    ''' <summary>
    ''' ReadCellValue
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="rn">行索引号，从1开始</param>
    ''' <param name="cn">列索引号，从1开始</param>
    ''' <param name="result">读到的值</param>
    ''' <returns>True:表示读取成功 False：表示读取失败</returns>
    ''' <remarks></remarks>
    Public Function ReadCellValue(ByVal ffn As String, ByVal sheet As String, ByVal rn As UInteger, ByVal cn As UInteger, ByRef result As String) As Boolean
        result = ""

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            ReadCellValue = False
            Exit Function
        End If

        Dim AppXls As New Microsoft.Office.Interop.Excel.Application
        Dim oBooks As Microsoft.Office.Interop.Excel.Workbooks = AppXls.Workbooks '需要使用oBooks这个变量来存放AppXls.Workbooks，否则quit后，进程将无法退出
        Dim workbook As Microsoft.Office.Interop.Excel.Workbook = Nothing
        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        AppXls.Visible = False

        '打开文档
        Try
            workbook = oBooks.Open(ffn) '开启时需要通过oBooks这个变量来开启，不能直接AppXls.Workbooks.Open(ffn)，否则quit后，进程将无法退出
        Catch ex As Exception
            xSheet = Nothing
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            ReadCellValue = False
            Exit Function
        End Try



        '打开表格
        Try
            '开表格
            xSheet = workbook.Sheets(sheet)
        Catch ex As Exception
            '工作簿不存在
            xSheet = Nothing
            workbook.Close(SaveChanges:=True)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            ReadCellValue = False
            Exit Function
        End Try


        '执行 获取
        Try
            '执行 获取
            'result = (workbook.Sheets(sheet).Cells(rn, cn).Value)
            result = xSheet.Cells(rn, cn).Value
            ReadCellValue = True
        Catch ex As Exception
            result = ""
            xSheet = Nothing
            workbook.Close(SaveChanges:=True)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            ReadCellValue = False
            Exit Function
        End Try


        xSheet = Nothing
        workbook.Close(SaveChanges:=True)
        'oBooks.Close()
        oBooks = Nothing
        workbook = Nothing
        AppXls.Quit()
        AppXls = Nothing
    End Function

    ''' <summary>
    ''' 连续读单元格的值
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="rn">行索引号，从1开始</param>
    ''' <param name="cn">列索引号，从1开始</param>
    ''' <param name="result">读到的值</param>
    ''' <returns>True:表示读取成功 False：表示读取失败</returns>
    ''' <remarks></remarks>
    Public Function ReadCellValue_GoOn(ByVal ffn As String, ByVal sheet As String, ByVal rn As UInteger, ByVal cn As UInteger, ByRef result As String) As Boolean

        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        If 打开Excel文档(ffn, sheet, xSheet) = False Then
            ReadCellValue_GoOn = False
            Exit Function
        End If

        '执行 获取
        'result = xSheet.Range(range).Value
        result = xSheet.Cells(rn, cn).Value
        ReadCellValue_GoOn = True

    End Function



    



    ''' <summary>
    ''' 写单元格值
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="range">单元格座标，如A1</param>
    ''' <param name="wstr">待写内容</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function WriteCellValue(ByVal ffn As String, ByVal sheet As String, ByVal range As String, ByVal wstr As String) As Boolean

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            WriteCellValue = False
            Exit Function
        End If

        Dim AppXls As New Microsoft.Office.Interop.Excel.Application
        Dim oBooks As Microsoft.Office.Interop.Excel.Workbooks = AppXls.Workbooks '需要使用oBooks这个变量来存放AppXls.Workbooks，否则quit后，进程将无法退出
        Dim workbook As Microsoft.Office.Interop.Excel.Workbook = Nothing
        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        AppXls.Visible = False

        '打开文档
        Try
            workbook = oBooks.Open(ffn) '开启时需要通过oBooks这个变量来开启，不能直接AppXls.Workbooks.Open(ffn)，否则quit后，进程将无法退出
        Catch ex As Exception
            xSheet = Nothing
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            WriteCellValue = False
            Exit Function
        End Try



        '打开表格
        Try
            '开表格
            xSheet = workbook.Sheets(sheet)
        Catch ex As Exception
            '工作簿不存在
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            WriteCellValue = False
            Exit Function
        End Try


        '执行 写
        Try
            '执行 写
            'workbook.Sheets(sheet).Range(range).Value = wstr
            xSheet.Range(range).Value = wstr
            WriteCellValue = True
        Catch ex As Exception
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            WriteCellValue = False
            Exit Function
        End Try


        xSheet = Nothing
        workbook.Close(SaveChanges:=True)
        'oBooks.Close()
        oBooks = Nothing
        workbook = Nothing
        AppXls.Quit()
        AppXls = Nothing
    End Function


    ''' <summary>
    ''' 写单元格值
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="rn">行索引号，从1开始</param>
    ''' <param name="cn">列索引号，从1开始</param>
    ''' <param name="wstr">待写内容</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function WriteCellValue(ByVal ffn As String, ByVal sheet As String, ByVal rn As UInteger, ByVal cn As UInteger, ByVal wstr As String) As Boolean

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            WriteCellValue = False
            Exit Function
        End If

        Dim AppXls As New Microsoft.Office.Interop.Excel.Application
        Dim oBooks As Microsoft.Office.Interop.Excel.Workbooks = AppXls.Workbooks '需要使用oBooks这个变量来存放AppXls.Workbooks，否则quit后，进程将无法退出
        Dim workbook As Microsoft.Office.Interop.Excel.Workbook = Nothing
        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        AppXls.Visible = False

        '打开文档
        Try
            workbook = oBooks.Open(ffn) '开启时需要通过oBooks这个变量来开启，不能直接AppXls.Workbooks.Open(ffn)，否则quit后，进程将无法退出
        Catch ex As Exception
            xSheet = Nothing
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            WriteCellValue = False
            Exit Function
        End Try



        '打开表格
        Try
            '开表格
            xSheet = workbook.Sheets(sheet)
        Catch ex As Exception
            '工作簿不存在
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            WriteCellValue = False
            Exit Function
        End Try


        '执行 写
        Try
            '执行 写
            'workbook.Sheets(sheet).Cells(rn, cn).Value = wstr
            xSheet.Cells(rn, cn).Value = wstr
            WriteCellValue = True
        Catch ex As Exception
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            WriteCellValue = False
            Exit Function
        End Try


        xSheet = Nothing
        workbook.Close(SaveChanges:=True)
        'oBooks.Close()
        oBooks = Nothing
        workbook = Nothing
        AppXls.Quit()
        AppXls = Nothing
    End Function


    ''' <summary>
    ''' 指定工作簿名全替换(将findstr 用 repstr替换)
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="findstr">待替换字符串</param>
    ''' <param name="repstr">替换字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function FullReplace(ByVal ffn As String, ByVal sheet As String, ByVal findstr As String, ByVal repstr As String) As Boolean

        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            FullReplace = False
            Exit Function
        End If

        Dim AppXls As New Microsoft.Office.Interop.Excel.Application
        Dim oBooks As Microsoft.Office.Interop.Excel.Workbooks = AppXls.Workbooks '需要使用oBooks这个变量来存放AppXls.Workbooks，否则quit后，进程将无法退出
        Dim workbook As Microsoft.Office.Interop.Excel.Workbook = Nothing
        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        AppXls.Visible = False

        '打开文档
        Try
            workbook = oBooks.Open(ffn) '开启时需要通过oBooks这个变量来开启，不能直接AppXls.Workbooks.Open(ffn)，否则quit后，进程将无法退出
        Catch ex As Exception
            xSheet = Nothing
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            FullReplace = False
            Exit Function
        End Try



        '打开表格
        Try
            '开表格
            xSheet = workbook.Sheets(sheet)
        Catch ex As Exception
            '工作簿不存在
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            FullReplace = False
            Exit Function
        End Try


        '执行 替换
        Try
            '执行 替换
            FullReplace = xSheet.Cells.Replace(findstr, repstr)
        Catch ex As Exception
            xSheet = Nothing
            workbook.Close(SaveChanges:=False)
            'oBooks.Close()
            oBooks = Nothing
            workbook = Nothing
            AppXls.Quit()
            AppXls = Nothing
            FullReplace = False
            Exit Function
        End Try


        xSheet = Nothing
        workbook.Close(SaveChanges:=True)
        'oBooks.Close()
        oBooks = Nothing
        workbook = Nothing
        AppXls.Quit()
        AppXls = Nothing

    End Function




    ''' <summary>
    ''' 连续多次替换操作，首次及后续都是用该接口，替换结束后，需要调用FullReplace_Close进行关闭
    ''' </summary>
    ''' <param name="ffn">.xls全文件名</param>
    ''' <param name="sheet">工作簿名</param>
    ''' <param name="findstr">待替换字符串</param>
    ''' <param name="repstr">替换字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function FullReplace_GoOn(ByVal ffn As String, ByVal sheet As String, ByVal findstr As String, ByVal repstr As String) As Boolean

        'If System.IO.File.Exists(ffn) = False Then
        '    '文件不存在
        '    FullReplace_GoOn = False
        '    Exit Function
        'End If


        'If Excel文档 Is Nothing Then
        '    '开启.xls
        '    Excel文档 = New Microsoft.Office.Interop.Excel.Application
        '    Excel文档.Visible = False
        '    Excel工作簿中间量 = Excel文档.Workbooks
        '    Try
        '        Excel工作簿 = Excel工作簿中间量.Open(ffn)
        '    Catch ex As Exception
        '        Excel工作簿 = Nothing
        '        Excel工作簿 = Nothing
        '        Excel工作簿中间量 = Nothing
        '        Excel文档.Quit()
        '        Excel文档 = Nothing
        '        FullReplace_GoOn = False
        '        Exit Function
        '    End Try
        'End If

        'Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing

        'Try
        '    xSheet = Excel工作簿.Sheets(sheet) '工作表
        'Catch ex As Exception
        '    '工作簿不存在
        '    Excel工作簿.Close(SaveChanges:=False)
        '    Excel工作簿 = Nothing
        '    Excel工作簿中间量 = Nothing
        '    Excel文档.Quit()
        '    Excel文档 = Nothing
        '    FullReplace_GoOn = False
        '    Exit Function
        'End Try



        Dim xSheet As Microsoft.Office.Interop.Excel.Worksheet = Nothing
        If 打开Excel文档(ffn, sheet, xSheet) = False Then
            FullReplace_GoOn = False
            Exit Function
        End If

        '执行 替换
        FullReplace_GoOn = xSheet.Cells.Replace(findstr, repstr)

    End Function


    ''' <summary>
    ''' 连续多次替换操作结束后的关闭函数
    ''' </summary>
    ''' <param name="saveflag">True:保存并关闭 False:不保存关闭</param>
    ''' <remarks></remarks>
    Public Sub FullReplace_Close(ByVal saveflag As Boolean)
        GoOn_Close(saveflag)
    End Sub



    ''' <summary>
    ''' 连续多次GoOn操作结束后的关闭函数
    ''' </summary>
    ''' <param name="saveflag">True:保存并关闭 False:不保存关闭</param>
    ''' <remarks></remarks>
    Public Sub GoOn_Close(ByVal saveflag As Boolean)

        Try
            Excel工作簿.Close(SaveChanges:=saveflag)
        Catch ex As Exception
        End Try

        Try
            Excel文档.Quit()
        Catch ex As Exception
        End Try

        Excel工作簿 = Nothing
        Excel文档 = Nothing
        Excel工作簿中间量 = Nothing
    End Sub

    




    '-----------------------------------------------------------以下是内部函数---------------------------------------------------
    Private Function 打开Excel文档(ByVal ffn As String, ByVal sheet As String, ByRef xSheet As Microsoft.Office.Interop.Excel.Worksheet) As Boolean
        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            xSheet = Nothing
            打开Excel文档 = False
            Exit Function
        End If

        '打开文档
        If Excel文档 Is Nothing Then
            '开启.xls
            Excel文档 = New Microsoft.Office.Interop.Excel.Application
            Excel文档.Visible = False
            Excel工作簿中间量 = Excel文档.Workbooks '需要使用Excel工作簿中间量这个变量来存放Excel文档.Workbooks，否则quit后，进程将无法退出
            Try
                Excel工作簿 = Excel工作簿中间量.Open(ffn)
            Catch ex As Exception
                Excel工作簿 = Nothing
                Excel工作簿 = Nothing
                Excel工作簿中间量 = Nothing
                Excel文档.Quit()
                Excel文档 = Nothing
                xSheet = Nothing
                打开Excel文档 = False
                Exit Function
            End Try
        End If

        '打开表格
        Try
            xSheet = Excel工作簿.Sheets(sheet) '工作表
        Catch ex As Exception
            '工作簿不存在
            Excel工作簿.Close(SaveChanges:=False)
            Excel工作簿 = Nothing
            Excel工作簿中间量 = Nothing
            Excel文档.Quit()
            Excel文档 = Nothing
            xSheet = Nothing
            打开Excel文档 = False
            Exit Function
        End Try

        打开Excel文档 = True

    End Function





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
            GC.Collect()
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
