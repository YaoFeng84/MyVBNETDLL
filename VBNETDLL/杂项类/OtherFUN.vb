Imports System.IO

Public Class OtherFUN
    Implements IDisposable

    ''' <summary>
    ''' 判断是否为Ascii串（33~126）
    ''' </summary>
    ''' <param name="str"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IsASCII(ByVal str As String) As Boolean
        Dim result As Boolean = False
        Try
            Dim slen As Integer = Len(str)
            If slen > 0 Then
                Dim bytedata As Byte
                For intex As Integer = 1 To slen Step 1
                    bytedata = Asc(Mid(str, intex, 1))
                    If bytedata < 32 Or bytedata > 126 Then
                        IsASCII = result
                        Exit Function
                    End If
                Next
                result = True
            End If
        Catch ex As Exception
            IsASCII = result
            Exit Function
        End Try
        IsASCII = result
    End Function

    ''' <summary>
    ''' 判断是否数字串
    ''' </summary>
    ''' <param name="str"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IsNUMBER(ByVal str As String) As Boolean
        IsNUMBER = IsNumeric(str)
    End Function

    ''' <summary>
    ''' 判断字符串是否为整型数
    ''' </summary>
    ''' <param name="s">待判断字符串</param>
    ''' <returns>True:是   False:不是</returns>
    ''' <remarks></remarks>
    Function IsInteger(ByVal s As String) As Boolean
        Dim result As Integer
        Return Integer.TryParse(s, result)
    End Function

    ''' <summary>
    ''' 判断字符串是否为浮点数
    ''' 注意：整数也会被判断是浮点数
    ''' </summary>
    ''' <param name="s">待判断字符串</param>
    ''' <returns>True:是   False:不是</returns>
    ''' <remarks></remarks>
    Function IsDouble(ByVal s As String) As Boolean
        Dim result As Double
        Return Double.TryParse(s, Globalization.NumberStyles.Float, Globalization.CultureInfo.InvariantCulture, result)
    End Function

    Public Function ByteToString_936(ByVal bdata() As Byte) As String
        ByteToString_936 = System.Text.Encoding.GetEncoding(936).GetString(bdata)
        'System.Text.Encoding.GetEncoding("gb2312")
    End Function

    Public Function ByteToString_936(ByVal bdata() As Byte, ByVal offsetn As UInteger, ByVal sizen As UInteger) As String
        Dim resultstr As String = ""
        If sizen > 0 Then
            If (offsetn + sizen - 1) < bdata.Length Then
                Dim rdata(sizen - 1) As Byte
                For n As Integer = 0 To sizen - 1 Step 1
                    rdata(n) = bdata(offsetn + n)
                Next
                resultstr = System.Text.Encoding.GetEncoding(936).GetString(rdata)
            End If
        End If
        ByteToString_936 = resultstr
    End Function

    Public Function StringToByte_936(ByVal str As String) As Byte()
        StringToByte_936 = Nothing
        If StrComp(str, "", CompareMethod.Text) <> 0 Then
            StringToByte_936 = System.Text.Encoding.GetEncoding(936).GetBytes(str)
        End If
    End Function

    ''' <summary>
    ''' 从字符串中获取十六进制的字符，转为字节数组
    ''' 字符串中只要想邻的2个字符符合十六进制就会转换成一个字节
    ''' </summary>
    ''' <param name="textstr"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetHexStringToByte_936(ByVal textstr As String) As Byte()
        GetHexStringToByte_936 = Nothing

        Dim deln As Integer
        Dim intValue As Integer
        Dim byteValue As Byte
        Dim ByteQueue As New Queue(Of Byte)()
        ByteQueue.Clear()
        '循环处理
        While StrComp(textstr, "", CompareMethod.Text) <> 0
            'MsgBox(textstr)
            deln = 1
            If textstr.Length >= 2 Then
                Try
                    intValue = Convert.ToInt32(textstr.Substring(0, 2), 16)
                    byteValue = Convert.ToByte(intValue)
                    ByteQueue.Enqueue(byteValue)
                    deln = 2
                Catch ex As Exception
                    'MsgBox(textstr)
                    'MsgBox(deln.ToString)
                End Try
            End If
            textstr = textstr.Substring(deln, textstr.Length - deln)
        End While
        '
        If ByteQueue.Count > 0 Then
            Dim sd(ByteQueue.Count - 1) As Byte
            For wn As Integer = 0 To ByteQueue.Count - 1 Step 1
                sd(wn) = ByteQueue.Dequeue()
            Next
            GetHexStringToByte_936 = sd
        End If
    End Function


    Public Sub SetDataGridViewType(ByVal dgv As System.Windows.Forms.DataGridView)
        dgv.BackgroundColor = System.Drawing.Color.White
        dgv.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0) '间隔
        dgv.AllowUserToDeleteRows = False '禁止用户删除行
        dgv.AllowUserToAddRows = False '禁止用户增加行
        dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill '列大小填充自适应
        dgv.BackgroundColor = System.Drawing.Color.White '背景为白色
        dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single '列头主体样式--单线式
        '标题样式
        Dim dataGridViewCellStyleTitle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle() '定义一个单元格式样
        dataGridViewCellStyleTitle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '居中'MiddleLeft
        dataGridViewCellStyleTitle.BackColor = System.Drawing.Color.SlateGray '背景色
        dataGridViewCellStyleTitle.Font = New System.Drawing.Font("黑体", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134) '设置字体
        dataGridViewCellStyleTitle.ForeColor = System.Drawing.Color.Gold '字体色设置为金色
        dataGridViewCellStyleTitle.SelectionBackColor = System.Drawing.SystemColors.Highlight '选中背景色
        dataGridViewCellStyleTitle.SelectionForeColor = System.Drawing.SystemColors.HighlightText '选中字体色
        dataGridViewCellStyleTitle.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyleTitle
        '行默认样式
        Dim dataGridViewCellStyleRowsDefault As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        dataGridViewCellStyleRowsDefault.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter 'MiddleLeft
        dataGridViewCellStyleRowsDefault.BackColor = System.Drawing.SystemColors.Window
        dataGridViewCellStyleRowsDefault.Font = New System.Drawing.Font("黑体", 13.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134)
        'dataGridViewCellStyleRowsDefault.ForeColor = System.Drawing.SystemColors.ControlText
        dataGridViewCellStyleRowsDefault.ForeColor = System.Drawing.Color.DarkCyan
        dataGridViewCellStyleRowsDefault.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyleRowsDefault.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyleRowsDefault.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        dgv.RowsDefaultCellStyle = dataGridViewCellStyleRowsDefault '设置行默认样式
        '奇数行样式
        Dim dataGridViewCellStyleAlternatingRows As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        dataGridViewCellStyleAlternatingRows.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter 'MiddleLeft
        dataGridViewCellStyleAlternatingRows.BackColor = System.Drawing.Color.AliceBlue    'DarkCyan
        dataGridViewCellStyleAlternatingRows.Font = New System.Drawing.Font("黑体", 13.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134)
        'dataGridViewCellStyleAlternatingRows.ForeColor = System.Drawing.SystemColors.ControlText
        dataGridViewCellStyleAlternatingRows.ForeColor = System.Drawing.Color.DarkCyan 'SystemColors.Window
        dataGridViewCellStyleAlternatingRows.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyleAlternatingRows.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyleAlternatingRows.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyleAlternatingRows '设置奇数行样式


        dgv.Dock = System.Windows.Forms.DockStyle.Fill
        dgv.EnableHeadersVisualStyles = False
        dgv.GridColor = System.Drawing.Color.DeepSkyBlue
        dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single
        dgv.RowHeadersWidth = 24
        dgv.RowTemplate.Height = 33
    End Sub


    ''' <summary>
    ''' 小端字节 转 整型
    ''' </summary>
    ''' <param name="bdata">小端字节数组</param>
    ''' <returns>整型数值</returns>
    ''' <remarks></remarks>
    Public Function SmallByteToInt(ByVal bdata() As Byte) As Long
        Dim size As Long = 0
        Dim bytenum As Integer = bdata.Length
        Dim byteintex As Integer = bytenum - 1
        For n As Integer = 0 To bytenum - 1 Step 1
            size = size * 256
            size = size + bdata(byteintex)
            byteintex = byteintex - 1
        Next
        SmallByteToInt = size
    End Function

    Public Function SmallByteToInt(ByVal bdata() As Byte, ByVal offsetb As UInteger, ByVal sizeb As UInteger) As Long
        Dim resultval As Long = 0
        If sizeb > 0 Then
            If (offsetb + sizeb - 1) < bdata.Length Then
                Dim rdata(sizeb - 1) As Byte
                For n As Integer = 0 To sizeb - 1 Step 1
                    rdata(n) = bdata(offsetb + n)
                Next

                Dim size As Long = 0
                Dim bytenum As Integer = rdata.Length
                Dim byteintex As Integer = bytenum - 1
                For n As Integer = 0 To bytenum - 1 Step 1
                    size = size * 256
                    size = size + rdata(byteintex)
                    byteintex = byteintex - 1
                Next

                resultval = size
            End If
        End If
        SmallByteToInt = resultval
    End Function

    ''' <summary>
    ''' 大端字节 转 整型
    ''' </summary>
    ''' <param name="bdata">大端字节数组</param>
    ''' <returns>整型数值</returns>
    ''' <remarks></remarks>
    Public Function BigByteToInt(ByVal bdata() As Byte) As Long
        Dim size As Long = 0
        Dim bytenum As Integer = bdata.Length
        Dim byteintex As Integer = 0
        For n As Integer = 0 To bytenum - 1 Step 1
            size = size * 256
            size = size + bdata(byteintex)
            byteintex = byteintex + 1
        Next
        BigByteToInt = size
    End Function


    Public Function BigByteToInt(ByVal rdata() As Byte, ByVal offsetb As UInteger, ByVal sizeb As UInteger) As Long
        Dim resultval As Long = 0
        If sizeb > 0 Then
            If (offsetb + sizeb - 1) < rdata.Length Then
                Dim bdata(sizeb - 1) As Byte
                For n As Integer = 0 To sizeb - 1 Step 1
                    bdata(n) = rdata(offsetb + n)
                Next

                Dim size As Long = 0
                Dim bytenum As Integer = bdata.Length
                Dim byteintex As Integer = 0
                For n As Integer = 0 To bytenum - 1 Step 1
                    size = size * 256
                    size = size + bdata(byteintex)
                    byteintex = byteintex + 1
                Next

                resultval = size
            End If
        End If
        BigByteToInt = resultval
    End Function


    ''' <summary>
    ''' 数值转小端存放的4字节
    ''' </summary>
    ''' <param name="num">待转数值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IntToSmall4Byte(ByVal num As Integer) As Byte()
        Dim cbyted(3) As Byte
        cbyted(3) = num \ 16777216 '整数商
        num = num Mod 16777216
        cbyted(2) = num \ 65536
        num = num Mod 65536
        cbyted(1) = num \ 256
        cbyted(0) = num Mod 256

        IntToSmall4Byte = cbyted
    End Function

    ''' <summary>
    ''' 数值转大端存放的4字节
    ''' </summary>
    ''' <param name="num">待转数值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function IntToBig4Byte(ByVal num As Integer) As Byte()
        Dim cbyted(3) As Byte
        cbyted(0) = num \ 16777216 '整数商
        num = num Mod 16777216
        cbyted(1) = num \ 65536
        num = num Mod 65536
        cbyted(2) = num \ 256
        cbyted(3) = num Mod 256

        IntToBig4Byte = cbyted
    End Function

    ''' <summary>
    ''' 0x开头的十六进制数值字符串 转 十进制数值字符串
    ''' </summary>
    ''' <param name="OxStr">待转换的十六进制数值字符串</param>
    ''' <param name="IntVal">返回的十进制数值</param>
    ''' <returns>0:转换成功 小于0:转换失败</returns>
    ''' <remarks></remarks>
    Public Function OxStrToInt(ByVal OxStr As String, ByRef IntVal As Long) As Boolean

        Try
            OxStr = Trim(OxStr)

            If OxStr = "" Then
                OxStrToInt = False
                Exit Function
            End If

            OxStr = LCase(OxStr) '转为小写
            If StrComp(Mid(OxStr, 1, 2), "0x", CompareMethod.Text) <> 0 Then
                '不是以0x开头的
                OxStrToInt = False  '开头不是0x
                Exit Function
            End If

            OxStr = "&H" & Mid(OxStr, 3, Len(OxStr) - 2)

            IntVal = CLng(OxStr) '转成十进制数值

        Catch ex As Exception
            OxStrToInt = False  '非法数据，转换失败
            Exit Function
        End Try

        OxStrToInt = True
    End Function




    ''' <summary>
    ''' 将十进制数值 转 0x开头的十六进制数值字符串
    ''' </summary>
    ''' <param name="IntVal">待转换的十进制数值</param>
    ''' <param name="OxStr">转换后的十六进制数值字符串</param>
    ''' <returns>0:转换成功 小于0:转换失败</returns>
    ''' <remarks></remarks>
    Public Function IntToOxStr(ByVal IntVal As Long, ByRef OxStr As String) As Boolean
        Try
            OxStr = "0x" & Hex(IntVal)
        Catch ex As Exception
            IntToOxStr = False  '非法数据，转换失败
            Exit Function
        End Try
        IntToOxStr = True
    End Function

    ''' <summary>
    ''' 字节值 转 字节串
    ''' </summary>
    ''' <param name="b">字节值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ByteTo0xStr(ByVal b As Byte) As String
        Try
            Dim stemp As String = Hex(b)
            If stemp.Length = 1 Then
                stemp = "0" & stemp
            End If
            ByteTo0xStr = "0x" & stemp
        Catch ex As Exception
            ByteTo0xStr = "error"
        End Try
    End Function

    ''' <summary>
    ''' 字节值 转 字节串
    ''' </summary>
    ''' <param name="b">字节值</param>
    ''' <param name="OxStr">返回的字节串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ByteTo0xStr(ByVal b As Byte, ByRef OxStr As String) As Boolean
        Try
            Dim stemp As String = Hex(b)
            If stemp.Length = 1 Then
                stemp = "0" & stemp
            End If
            OxStr = "0x" & stemp
            ByteTo0xStr = True
        Catch ex As Exception
            ByteTo0xStr = False
        End Try
    End Function


    ''' <summary>
    ''' 判断字符串是否为网络端口值
    ''' </summary>
    ''' <param name="pn">网络端口值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckIsNetPort(ByVal pn As String) As Boolean
        Dim inipmac As New InterIPMACClass
        Dim result As Boolean = inipmac.端口号校验(pn)
        inipmac.Dispose()
        CheckIsNetPort = result
    End Function

    ''' <summary>
    ''' 判断字符串是否为网络IP地址
    ''' </summary>
    ''' <param name="ips">网络IP字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckIsNetIP(ByVal ips As String) As Boolean
        Dim inipmac As New InterIPMACClass
        Dim result As Boolean = inipmac.IPV4地址校验(ips)
        inipmac.Dispose()
        CheckIsNetIP = result
    End Function

    ''' <summary>
    ''' 网络IP字符串 转 网络IP值
    ''' </summary>
    ''' <param name="ips">网络IP字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NetIPSToNetIPV(ByVal ips As String) As Integer()
        Dim inipmac As New InterIPMACClass
        Dim result() As Integer = inipmac.IPV4地址串转IPV4地址(ips)
        inipmac.Dispose()
        NetIPSToNetIPV = result
    End Function

    ''' <summary>
    ''' 网络IP值 转 网络IP字符串
    ''' </summary>
    ''' <param name="ip">网络IP值</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NetIPVToNetIPS(ByVal ip() As Integer) As String
        Dim inipmac As New InterIPMACClass
        Dim result As String = inipmac.IPV4地址转IPV4地址串(ip)
        inipmac.Dispose()
        NetIPVToNetIPS = result
    End Function



    ''' <summary>
    ''' 计算母字符串中以分隔符划分的子字符串数,忽略首尾出现的分隔符
    ''' </summary>
    ''' <param name="母字符串">待计算的字符串</param>
    ''' <param name="分隔符">分隔标识符</param>
    ''' <returns>返回子字符串数</returns>
    ''' <remarks></remarks>
    Public Function 获取子字符串数(ByVal 母字符串 As String, ByVal 分隔符 As String) As Integer
        母字符串 = Trim(母字符串)
        分隔符 = Trim(分隔符)

        If ((母字符串 = "") Or (分隔符 = "")) Then
            获取子字符串数 = 0
            Exit Function
        End If

        Dim fgc() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(分隔符)
        If fgc.Length > 1 Then
            获取子字符串数 = 0
            Exit Function
        End If

        Dim mstr() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(母字符串)
        If ((mstr(0) = fgc(0)) Or (mstr(mstr.Length - 1) = fgc(0))) Then
            '首尾出现分隔符---非法
            获取子字符串数 = 0
            Exit Function
        End If


        Dim 个数 As Integer = 1
        For n As Integer = 0 To mstr.Length - 1 Step 1
            If mstr(n) = fgc(0) Then
                '找到分隔符
                If mstr(n + 1) = fgc(0) Then
                    '连续出现分隔符---非法
                    获取子字符串数 = 0
                    Exit Function
                End If
                个数 = 个数 + 1
            End If
        Next

        获取子字符串数 = 个数
    End Function

    ''' <summary>
    ''' 从母字符串中根据分隔符为标识提取指定索引号的子字符串并返回子字符串
    ''' </summary>
    ''' <param name="母字符串">待提取的字符串</param>
    ''' <param name="分隔符">分隔标识符</param>
    ''' <param name="子索引号">提取索引号，从0开始</param>
    ''' <param name="子字符串">存放提取到的字符串</param>
    ''' <returns>真:表示操作成功 假:表示操作失败</returns>
    ''' <remarks>不支持中文分隔符</remarks>
    Public Function 获取子字符串(ByVal 母字符串 As String, ByVal 分隔符 As String, ByVal 子索引号 As UInteger, ByRef 子字符串 As String) As Boolean
        母字符串 = Trim(母字符串)
        分隔符 = Trim(分隔符)
        If ((母字符串 = "") Or (分隔符 = "")) Then
            子字符串 = ""
            获取子字符串 = False
            Exit Function
        End If
        '判断分隔符的字节长度不可大于1字节
        Dim fgc() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(分隔符)
        If fgc.Length > 1 Then
            子字符串 = ""
            获取子字符串 = False
            Exit Function
        End If

        '支持中文
        Dim ffintex As Integer = -1 '找到首索引号
        Dim feintex As Integer = -1 '找到尾索引号
        Dim fflag As Integer = 0 '0表示寻找首索引号  1表示寻找尾索引号
        Dim mstr() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(母字符串)

        If ((mstr(0) = fgc(0)) Or (mstr(mstr.Length - 1) = fgc(0))) Then
            '首尾出现分隔符---非法
            子字符串 = ""
            获取子字符串 = False
            Exit Function
        End If


        For n As Integer = 0 To mstr.Length - 1 Step 1
            If mstr(n) = fgc(0) Then
                '出现分隔符
                If mstr(n + 1) = fgc(0) Then
                    '如果下一个也是分隔符---非法
                    子字符串 = ""
                    获取子字符串 = False
                    Exit Function
                Else
                    If 子索引号 > 0 Then
                        子索引号 = 子索引号 - 1
                        If 子索引号 = 0 Then
                            fflag = 0 '表示需要寻找首索引号
                        End If
                    ElseIf fflag = 1 Then
                        feintex = n - 1
                        fflag = 2
                        'Exit For'注释掉该句，主要是为了校验后续的数据是否正常
                    End If
                End If
            ElseIf ((fflag = 0) And (子索引号 = 0)) Then
                '找到首索引号
                ffintex = n
                fflag = 1 '寻找尾索引号
            End If
        Next

        If fflag = 0 Then
            '获取失败
            子字符串 = ""
            获取子字符串 = False
            Exit Function
        ElseIf fflag = 1 Then '寻找尾索引号
            feintex = mstr.Length - 1
            fflag = 2
        End If

        Dim nbyte(feintex - ffintex) As Byte
        For n As Integer = 0 To nbyte.Length - 1 Step 1
            nbyte(n) = mstr(ffintex + n)
        Next
        子字符串 = System.Text.Encoding.GetEncoding(936).GetString(nbyte)
        获取子字符串 = True

    End Function


    'Public Function 获取子字符串(ByVal 母字符串 As String, ByVal 分隔符 As String, ByRef 子字符串组() As String) As String

    '    If ((母字符串 = "") Or (分隔符 = "")) Then
    '        Dim strtemp() As String = {}
    '        子字符串组 = strtemp
    '        获取子字符串 = "母字符串 或 分隔符，不可为空"
    '        Exit Function
    '    End If


    '    Dim fgc() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(分隔符)
    '    '支持中文
    '    Dim mstr() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(母字符串)


    '    Dim mbd(mstr.Length) As Byte
    '    Dim mbd_intex As Integer = 0
    '    Dim mbd_long As Integer = 0
    '    Dim bj_intex As Integer = 0
    '    Dim strsavemax As Integer = 100 '最大子字符串个数为100个
    '    Dim strsavearr(strsavemax) As String
    '    Dim strsave_intex As Integer = 0

    '    For n As Integer = 0 To mstr.Length - 1 Step 1
    '        mbd(mbd_intex) = mstr(n)
    '        mbd_intex = mbd_intex + 1
    '        mbd_long = mbd_long + 1

    '        If mstr(n) = fgc(bj_intex) Then
    '            '出现分隔符
    '            bj_intex = bj_intex + 1
    '            If bj_intex >= fgc.Length Then
    '                '比较完成--找出分隔符了
    '                bj_intex = 0
    '                mbd_long = mbd_long - fgc.Length
    '                If mbd_long > 0 Then
    '                    '获取到子串
    '                    Dim subdata(mbd_long - 1) As Byte
    '                    For m As Integer = 0 To subdata.Length - 1 Step 1
    '                        subdata(m) = mbd(m)
    '                    Next
    '                    strsavearr(strsave_intex) = System.Text.Encoding.GetEncoding(936).GetString(subdata)
    '                    strsave_intex = strsave_intex + 1
    '                    If strsave_intex >= strsavemax Then
    '                        '子字符串个数过长
    '                        Dim strtemp() As String = {}
    '                        子字符串组 = strtemp
    '                        获取子字符串 = "子字符串个数大于【" & strsavemax.ToString & "】个"
    '                        Exit Function
    '                    End If
    '                End If
    '                mbd_intex = 0
    '                mbd_long = 0
    '            End If
    '        Else
    '            bj_intex = 0
    '        End If
    '    Next

    '    Dim substrarr(strsave_intex - 1) As String
    '    For sn As Integer = 0 To substrarr.Length - 1 Step 1
    '        substrarr(sn) = strsavearr(sn)
    '    Next
    '    子字符串组 = substrarr
    '    获取子字符串 = "成功"
    'End Function

    ''' <summary>
    ''' 从母字符串中根据分隔符为标识提取各子字符串并返回子字符串
    ''' </summary>
    ''' <param name="母字符串">母字符串</param>
    ''' <param name="分隔符">分隔符，支持中文且多个字节</param>
    ''' <param name="结果">操作结果</param>
    ''' <returns>子字符串数组</returns>
    ''' <remarks>支持中文</remarks>
    Public Function 获取子字符串(ByVal 母字符串 As String, ByVal 分隔符 As String, ByRef 结果 As String) As String()

        If ((母字符串 = "") Or (分隔符 = "")) Then
            结果 = "母字符串 或 分隔符，不可为空"
            获取子字符串 = {}
            Exit Function
        End If

        Dim fgc() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(分隔符)
        Dim mstr() As Byte = System.Text.Encoding.GetEncoding(936).GetBytes(母字符串)
        Dim mbd(mstr.Length) As Byte
        Dim mbd_intex As Integer = 0
        Dim mbd_long As Integer = 0
        Dim bj_intex As Integer = 0
        Dim strsavemax As Integer = 100 '最大子字符串个数为100个
        Dim strsavearr(strsavemax) As String
        Dim strsave_intex As Integer = 0

        '提取子字符串
        For n As Integer = 0 To mstr.Length - 1 Step 1
            mbd(mbd_intex) = mstr(n)
            mbd_intex = mbd_intex + 1
            mbd_long = mbd_long + 1

            If mstr(n) = fgc(bj_intex) Then
                '出现分隔符
                bj_intex = bj_intex + 1
                If bj_intex >= fgc.Length Then
                    '比较完成--找出分隔符了
                    bj_intex = 0
                    mbd_long = mbd_long - fgc.Length
                    If mbd_long > 0 Then
                        '获取到子串
                        Dim subdata(mbd_long - 1) As Byte
                        For m As Integer = 0 To subdata.Length - 1 Step 1
                            subdata(m) = mbd(m)
                        Next
                        strsavearr(strsave_intex) = System.Text.Encoding.GetEncoding(936).GetString(subdata)
                        strsave_intex = strsave_intex + 1
                        If strsave_intex >= strsavemax Then
                            '子字符串个数过长
                            结果 = "子字符串个数大于【" & strsavemax.ToString & "】个"
                            获取子字符串 = {}
                            Exit Function
                        End If
                    End If
                    mbd_intex = 0
                    mbd_long = 0
                End If
            Else
                bj_intex = 0
            End If
        Next

        '处理结尾字符串
        If mbd_long > 0 Then
            Dim subdata(mbd_long - 1) As Byte
            For m As Integer = 0 To subdata.Length - 1 Step 1
                subdata(m) = mbd(m)
            Next
            strsavearr(strsave_intex) = System.Text.Encoding.GetEncoding(936).GetString(subdata)
            strsave_intex = strsave_intex + 1
            If strsave_intex >= strsavemax Then
                '子字符串个数过长
                结果 = "子字符串个数大于【" & strsavemax.ToString & "】个"
                获取子字符串 = {}
                Exit Function
            End If
        End If

        '整理子字符串数组
        Dim substrarr(strsave_intex - 1) As String
        For sn As Integer = 0 To substrarr.Length - 1 Step 1
            substrarr(sn) = strsavearr(sn)
        Next

        结果 = "成功"
        获取子字符串 = substrarr
    End Function


    ''' <summary>
    ''' 从母字符串中根据分隔符为标识提取各子字符串并返回子字符串
    ''' </summary>
    ''' <param name="母字符串">母字符串</param>
    ''' <param name="分隔符">分隔符，支持中文且多个字节</param>
    ''' <returns>子字符串数组</returns>
    ''' <remarks></remarks>
    Public Function 获取子字符串(ByVal 母字符串 As String, ByVal 分隔符 As String) As String()

        If ((母字符串 = "") Or (分隔符 = "")) Then
            获取子字符串 = {}
            Exit Function
        End If

        Dim loop1 As Boolean = True
        Dim sintex As Integer = 1 '开始寻找索引号
        Dim fintex As Integer '当前找到索引号

        Dim fstr As String
        Dim strarr As New ArrayList

        While loop1
            fintex = InStr(sintex, 母字符串, 分隔符)
            If fintex > 0 Then
                '找到
                If sintex = fintex Then
                    fstr = ""
                Else
                    fstr = Mid(母字符串, sintex, fintex - sintex)
                End If
                'strarr.Add(fstr)
                sintex = sintex + 分隔符.Length + fstr.Length
            Else
                '未找到
                fstr = Mid(母字符串, sintex, 母字符串.Length - sintex + 1)
                loop1 = False
                'strarr.Add(Mid(母字符串, sintex, 母字符串.Length - sintex + 1))
            End If
            strarr.Add(fstr)
        End While

        If strarr.Count <= 0 Then
            获取子字符串 = {}
            Exit Function
        End If

        Dim strc(strarr.Count - 1) As String
        For nn As Integer = 0 To strarr.Count - 1 Step 1
            strc(nn) = strarr.Item(nn)
        Next

        获取子字符串 = strc
    End Function

    ''' <summary>
    ''' V2版的获取子字符串函数
    ''' </summary>
    ''' <param name="母字符串"></param>
    ''' <param name="分隔符">支持多字节和空格的分隔</param>
    ''' <returns></returns>
    ''' <remarks>修复了原版当分隔符在首 或 尾时，字符串个数不对的问题</remarks>
    Public Function 获取子字符串V2(ByVal 母字符串 As String, ByVal 分隔符 As String) As String()
        If ((母字符串 = "") Or (分隔符 = "")) Then
            获取子字符串V2 = {}
            Exit Function
        End If

        If (母字符串.Length < 分隔符.Length) Then
            获取子字符串V2 = {}
            Exit Function
        End If

        Dim loop1 As Boolean = True
        Dim sintex As Integer = 1 '开始寻找索引号
        Dim fintex As Integer '当前找到索引号

        Dim fstr As String '子字符串暂存
        Dim addf As Boolean '添加标志
        Dim strarr As New ArrayList

        While loop1
            addf = False
            fintex = InStr(sintex, 母字符串, 分隔符)
            If fintex > 0 Then
                '找到
                If sintex = fintex Then
                    fstr = ""
                    If sintex > 1 Then
                        addf = True
                    End If
                Else
                    fstr = Mid(母字符串, sintex, fintex - sintex)
                    addf = True
                End If

                sintex += 分隔符.Length
                If StrComp(fstr, "", CompareMethod.Text) <> 0 Then
                    sintex += fstr.Length
                End If

                If sintex > 母字符串.Length Then
                    loop1 = False
                End If
            Else
                '未找到
                fstr = Mid(母字符串, sintex, 母字符串.Length - sintex + 1)
                addf = True
                loop1 = False
            End If

            If addf = True Then
                strarr.Add(fstr)
            End If
        End While

        If strarr.Count <= 0 Then
            获取子字符串V2 = {}
            Exit Function
        End If

        Dim strc(strarr.Count - 1) As String
        For nn As Integer = 0 To strarr.Count - 1 Step 1
            strc(nn) = strarr.Item(nn)
        Next

        获取子字符串V2 = strc
    End Function


    ''' <summary>
    ''' 将0x和,组成的字符串转为数值型
    ''' </summary>
    ''' <param name="字符串"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function OxByteStrToByteArray(ByVal 字符串 As String) As Byte()
        Dim str() As String = 获取子字符串(字符串, ",")
        Dim byted(str.Length - 1) As Byte
        For n As Integer = 0 To str.Length - 1 Step 1
            OxStrToInt(str(n), byted(n))
        Next
        OxByteStrToByteArray = byted
    End Function

    ''' <summary>
    ''' 将字节数组 转 0x字符串
    ''' </summary>
    ''' <param name="bytearr">字节数组</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ByteArrayTo0xByteStr(ByVal bytearr() As Byte) As String
        Try
            Dim strt As String = ""
            Dim resultstr As String = ""
            For n As Integer = 0 To bytearr.Length - 1 Step 1
                strt = Hex(bytearr(n))
                If strt.Length = 1 Then
                    strt = "0" & strt
                End If
                resultstr = resultstr & "0x" & strt
                If n < bytearr.Length - 1 Then
                    resultstr = resultstr & ","
                End If
            Next
            ByteArrayTo0xByteStr = resultstr
        Catch ex As Exception
            ByteArrayTo0xByteStr = ""
            Exit Function
        End Try
    End Function






    ''' <summary>
    ''' 一级JSON对象字符串解码，支持中文
    ''' {"段名1":"段值1","段名2":"段值2"}
    ''' </summary>
    ''' <param name="JsonData">JSON字节数组首地址</param>
    ''' <param name="JsonDataLen">字节长度</param>
    ''' <param name="DName">段名保存空间</param>
    ''' <param name="DValue">段值保存空间</param>
    ''' <returns>大等于0:已解码的字节长度，-1:语法错误 </returns>
    ''' <remarks></remarks>
    Public Function JSON_Decode(ByVal JsonData() As Byte, ByVal JsonDataLen As Integer, ByRef DName As ArrayList, ByRef DValue As ArrayList) As Integer
        If JsonDataLen <= 0 Then
            JSON_Decode = 0
            Exit Function
        End If
        Dim dn As New Collection
        Dim dv As New Collection
        Dim dnstr As String = ""
        Dim dvstr As String = ""

        Dim FindType As Integer '0表示寻找{  1表示寻找"  2表示寻找:  3表示寻找,或}
        Dim savetype As Integer '0记录的数据为段名   1记录的数据为段值
        Dim saveflag As Boolean '真:开始记录数据  假:停止记录数据

        Dim sintex As Integer '开始索引号
        Dim eintex As Integer '结束索引号

        Dim decodedenum As Integer = JsonDataLen '已解码的字节数

        FindType = 0 '寻找{
        saveflag = False '停止记录数据
        savetype = 1 '记录段值
        For n As Integer = 0 To JsonDataLen - 1 Step 1
            If FindType = 0 Then
                '寻找{
                If JsonData(n) = 123 Then '如果为123，即{
                    FindType = 1 '寻找"
                    decodedenum = n
                End If
            ElseIf FindType = 1 Then
                '寻找"
                If JsonData(n) = 34 Then '如果为34，即"
                    If saveflag = False Then
                        saveflag = True '开始记录数据
                        FindType = 1 '寻找"
                        sintex = n + 1
                        If savetype = 1 Then
                            savetype = 0 '记录段名
                        Else
                            savetype = 1 '记录段值
                        End If
                    Else
                        saveflag = False  '停止记录数据
                        eintex = n - 1

                        Dim bytemp(eintex - sintex) As Byte
                        For nn As Integer = 0 To (eintex - sintex) Step 1
                            bytemp(nn) = JsonData(nn + sintex)
                        Next

                        If savetype = 0 Then
                            '记录段名                            
                            dnstr = System.Text.Encoding.GetEncoding(936).GetString(bytemp)
                            FindType = 2 '寻找:
                        Else
                            '记录段值
                            dvstr = System.Text.Encoding.GetEncoding(936).GetString(bytemp)
                            FindType = 3 '寻找,或}

                            dn.Add(dnstr)
                            dv.Add(dvstr)

                        End If
                    End If
                End If
            ElseIf FindType = 2 Then '寻找:
                If JsonData(n) = 58 Then '为:
                    FindType = 1 '寻找"
                End If
            ElseIf FindType = 3 Then '寻找,或}
                If JsonData(n) = 44 Then '为,
                    FindType = 1 '寻找"
                ElseIf JsonData(n) = 125 Then '为}
                    '结束
                    DName.AddRange(dn)
                    DValue.AddRange(dv)
                    JSON_Decode = (n + 1)
                    Exit Function
                End If
            End If
        Next

        JSON_Decode = decodedenum
    End Function


    ''' <summary>
    ''' 绝对地址文件(路径) 转 相对地址文件(路径)
    ''' </summary>
    ''' <param name="str">绝对地址文件(路径)</param>
    ''' <param name="basepath">基准路径</param>
    ''' <returns>相对地址文件(路径)</returns>
    Public Function AbsoluteAddressToRelativeAddress(ByVal str As String, ByVal basepath As String) As String
        ' 检查输入参数是否为空或无效
        If String.IsNullOrEmpty(str) OrElse String.IsNullOrEmpty(basepath) Then
            Return str
        End If

        ' 规范化路径（去除多余的斜杠、解析相对路径等）
        Dim fullStrPath As String = Path.GetFullPath(str)
        Dim fullBasePath As String = Path.GetFullPath(basepath)

        ' 获取盘符（如 "E:" 或 "D:"）
        Dim strDrive As String = Path.GetPathRoot(fullStrPath)
        Dim baseDrive As String = Path.GetPathRoot(fullBasePath)

        ' 如果盘符不同，直接返回原始路径
        If Not String.Equals(strDrive, baseDrive, StringComparison.OrdinalIgnoreCase) Then
            Return str
        End If

        ' 确保 basepath 以目录分隔符结尾（便于计算相对路径）
        If Not fullBasePath.EndsWith(Path.DirectorySeparatorChar.ToString()) Then
            fullBasePath += Path.DirectorySeparatorChar
        End If

        ' 计算相对路径
        Dim relativePath As String = ""
        Dim uriBase As New Uri(fullBasePath)
        Dim uriStr As New Uri(fullStrPath)
        Dim relativeUri As Uri = uriBase.MakeRelativeUri(uriStr)

        ' 将相对路径转换为字符串并处理格式
        relativePath = Uri.UnescapeDataString(relativeUri.ToString())
        relativePath = relativePath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)

        ' 处理相对路径的开头（如果是上级目录，确保以 "..\" 开头）
        If relativePath.StartsWith(".." + Path.DirectorySeparatorChar) = False AndAlso
       relativePath.StartsWith("." + Path.DirectorySeparatorChar) = False Then
            relativePath = "." + Path.DirectorySeparatorChar + relativePath
        End If

        Return relativePath
        ''将strtemp中所有的\转为/
        'Return strtemp.Replace("\", "/")
    End Function

    '相对地址 转 绝对地址

    ''' <summary>
    ''' 相对地址文件(路径) 转 绝对地址文件(路径)
    ''' </summary>
    ''' <param name="xdstr">相对地址文件(路径)</param>
    ''' <param name="basepath">基准路径</param>
    ''' <returns>绝对地址文件(路径)</returns>
    Public Function RelativeAddressToAbsoluteAddress(ByVal xdstr As String, ByVal basepath As String) As String
        ' 如果 xdstr 是空字符串或空白，直接返回
        xdstr = Trim(xdstr)
        If StrComp(xdstr, "", CompareMethod.Text) = 0 Then
            Return xdstr
        End If

        ' 检查 xdstr 是否已经是绝对路径（支持 Windows 和 Unix 风格路径）
        If Path.IsPathRooted(xdstr) Then
            ' 如果是绝对路径，直接返回原样
            Return xdstr
        Else
            ' 如果是相对路径，结合 basepath 转换为绝对路径
            ' 确保 basepath 是有效的目录路径（以 \ 或 / 结尾）
            Dim normalizedBasePath As String = Path.GetFullPath(basepath)
            If Not normalizedBasePath.EndsWith(Path.DirectorySeparatorChar) AndAlso
           Not normalizedBasePath.EndsWith(Path.AltDirectorySeparatorChar) Then
                normalizedBasePath += Path.DirectorySeparatorChar
            End If

            ' 合并路径并返回绝对路径
            Return Path.GetFullPath(Path.Combine(normalizedBasePath, xdstr))
        End If
    End Function

    '判断是否为FFN

    ''' <summary>
    ''' 判断字符串是否为全文件名
    ''' </summary>
    ''' <param name="str">待判断字符串</param>
    ''' <returns>False:不是  True:是</returns>
    Public Function IsFFN(ByVal str As String) As Boolean
        ' 如果字符串为空或空白，直接返回 False
        str = Trim(str)
        If StrComp(str, "", CompareMethod.Text) = 0 Then
            Return False
        End If

        ' 检查是否包含有效的文件名（不含路径的部分）
        Dim fileName As String = Path.GetFileName(str)
        If String.IsNullOrEmpty(fileName) Then
            Return False ' 没有文件名部分
        End If

        ' 检查是否包含扩展名
        Dim extension As String = Path.GetExtension(str)
        If String.IsNullOrEmpty(extension) Then
            Return False ' 没有扩展名
        End If

        ' 检查是否包含路径（绝对或相对）
        Dim directory As String = Path.GetDirectoryName(str)
        If String.IsNullOrEmpty(directory) Then
            Return False ' 没有路径部分（仅文件名+扩展名不算全文件名）
        End If

        ' 如果所有条件都满足，则认为是全文件名
        Return True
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
