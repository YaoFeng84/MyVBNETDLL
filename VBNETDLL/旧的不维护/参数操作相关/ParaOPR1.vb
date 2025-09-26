Class ParaOPR1

    Private ini全文件名 As String = ""
    Private 参数个数段名 As String = ""
    Private 参数个数键名 As String = ""
    Private 参数段名 As String = ""

    Private iniopr As IniOPR = Nothing

    Private Enum 表段名类型
        参数名
        参数值
        结束无意义
    End Enum
    Private 表段名类型串(表段名类型.结束无意义 - 1) As String


    '构造函数
    Sub New(ByVal ini全文件名str As String, ByVal 参数个数段名str As String, ByVal 参数个数键名str As String, ByVal 参数段名str As String)
        ' 此调用是设计器所必需的。
        InitializeComponent()

        ' 在 InitializeComponent() 调用之后添加任何初始化。
        ini全文件名 = ini全文件名str
        参数个数段名 = 参数个数段名str
        参数个数键名 = 参数个数键名str
        参数段名 = 参数段名str
    End Sub

    '窗体关闭
    Private Sub ParaOPR_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ini全文件名 = ""
        参数个数段名 = ""
        参数个数键名 = ""
        参数段名 = ""

        If iniopr IsNot Nothing Then
            iniopr.Dispose()
            iniopr = Nothing
        End If
    End Sub

    '窗体初始化
    Private Sub ParaOPR_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Text = "参数操作 V1.2"

        Try '加载文件按键
            'Me.ToolStripButton1.Image = System.Drawing.Image.FromFile(工作路径名 & "\图片\参数设置.png")
            Me.ToolStripButton1.Image = My.Resources.保存

        Catch ex As Exception
        End Try

        Try
            'Dim ico As New Icon(工作图片路径名 & 主窗口图标, 16, 16)
            Me.Icon = My.Resources.设置图标
        Catch ex As Exception
        End Try



        枚举型变量初始化()

        '参数表初始化
        With Me.DataGridView1
            .Columns.Clear() '移除所有列
            '.DataSource = 获取数据显示表()

            Dim fontstyle As System.Drawing.Font = New System.Drawing.Font(.Font.FontFamily, 16) '字号设置为10
            .ShowCellToolTips = True
            .Font = fontstyle
            .RowTemplate.Height = 35 '行高设置这个是行高设置
            .RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.EnableResizing  '行头大小为显示全部内容
            .AllowUserToAddRows = False '不允许用户添加
            .MultiSelect = False '禁止多行选择
            '.ReadOnly = True '只读
            .ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '列头信息居中
            '.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect '整行选择
            .ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter '列标题中间对齐
            .RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders


            For n As Integer = 0 To 表段名类型串.Length - 1 Step 1
                .Columns.Add(表段名类型串(n), 表段名类型串(n))
                .Columns(n).ReadOnly = False         '可以修改
                If n = 表段名类型.参数名 Then
                    .Columns(n).ReadOnly = True        '不可以修改
                End If
                .Columns(n).AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill '填充
            Next

        End With

        iniopr = New IniOPR
        Dim pnum As Integer = iniopr.GetIntFromINI(参数个数段名, 参数个数键名, 0, ini全文件名)

        If pnum > 0 Then
            Dim kn, kv As String
            For n As Integer = 1 To pnum Step 1
                kn = iniopr.GetStrFromINI(参数个数段名, n.ToString, "", ini全文件名)
                kv = iniopr.GetStrFromINI(参数段名, kn, "", ini全文件名)
                With Me.DataGridView1
                    .Rows.Add()
                    .Item(表段名类型.参数名, .Rows.Count - 1).Value = kn
                    .Item(表段名类型.参数值, .Rows.Count - 1).Value = kv
                End With
            Next
        Else
            MsgBox("文件【" + ini全文件名 + "】" + Chr(13) + Chr(10) + "未发现段名【" + 参数个数段名 + "】->键名【" + 参数个数键名 + "】的值 或 该值小等于0！！！")
        End If

    End Sub

    '自动增加数字列头
    Private Sub DataGridView1_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles DataGridView1.RowPostPaint
        Dim dgv As System.Windows.Forms.DataGridView = CType(sender, System.Windows.Forms.DataGridView)

        Dim rectangle As New System.Drawing.Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv.RowHeadersWidth - 4, e.RowBounds.Height)

        System.Windows.Forms.TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
            dgv.RowHeadersDefaultCellStyle.Font,
            rectangle,
            dgv.RowHeadersDefaultCellStyle.ForeColor, System.Windows.Forms.TextFormatFlags.VerticalCenter Or System.Windows.Forms.TextFormatFlags.Right)
    End Sub

    '保存并退出
    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        With Me.DataGridView1
            .EndEdit() '退出编辑
            Dim pnum As Integer = .Rows.Count
            For n As Integer = 0 To pnum - 1 Step 1
                iniopr.WriteStrINI(参数段名, .Item(表段名类型.参数名, n).Value, .Item(表段名类型.参数值, n).Value, ini全文件名)
            Next
        End With
        Me.Close()
    End Sub


    Private Sub 枚举型变量初始化()
        Dim arrtemp As New ArrayList


        '表段名类型串初始化
        arrtemp.Clear()
        For Each en As String In System.Enum.GetNames(GetType(表段名类型))
            arrtemp.Add(en)
        Next
        For n As Integer = 0 To arrtemp.Count - 2 Step 1
            表段名类型串(n) = arrtemp(n)
        Next


    End Sub
End Class