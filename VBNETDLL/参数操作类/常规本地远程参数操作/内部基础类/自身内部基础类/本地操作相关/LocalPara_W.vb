Public Class LocalPara_W
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  说明
    ' 【1】、向用户提供UI窗口，便于用户操作。窗体关闭后，相关的实例化的资源会被释放掉
    ' 所以为了防止在被释放的时刻，有其他线程的代码在调用本类的接口，就会出现问题。
    ' 故本类只提供用户操作参数的UI接口，而致于代码操作参数，则由LocalParaOPR类来提供
    ' 【2】、无ini时也可以自动建立默认值的ini文件
    '---------------------------------------------------------------------------------------------------------------------
    Public Event WindowsCloseEvent() '窗口关闭事件
    Public Event SaveParaSuccessEvent(ByVal tabname As String) '保存成功事件

    Private BaseTimerLoopFlag As Boolean = False

    Private ParaConfigInf As ParaTabPage_Base.LocalParaTable_W = Nothing '参数配置信息
    Private ParaOPRObj() As ParaTabPage = Nothing '参数操作对象
    Private ParaTabPage() As System.Windows.Forms.TabPage = Nothing '参数TabPage页
    Private VisiableFlag() As Boolean = Nothing 'TabPage显示标志

    Private PassWordSTR As String
    '
    Private DisTableName() As String = Nothing

    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作
    Private PLID As LanguageIdOPR.LanguID

    '构造函数
    Sub New(ByVal lpc As ParaTabPage_Base.LocalParaTable_W, ByVal tablename() As String)
        ' 此调用是设计器所必需的。
        InitializeComponent()

        ' 在 InitializeComponent() 调用之后添加任何初始化。
        'If lpc IsNot Nothing Then
        ParaConfigInf = lpc

        ParaLangInfoOjb_Init()
        PLID = ParaLangInfoOjb.OutLanguageID()
        '
        DisTableName = tablename

        ReDim ParaOPRObj(lpc.LocalParaTableInf.Length - 1)
        ReDim ParaTabPage(lpc.LocalParaTableInf.Length - 1)
        ReDim VisiableFlag(lpc.LocalParaTableInf.Length - 1)
        Dim cfg As ParaTabPage_Base.KeyInfConfig
        Dim n As Integer = 0
        For Each LPItem In ParaConfigInf.LocalParaTableInf
            VisiableFlag(n) = False
            cfg.Tabel_Name = LPItem.KeyInf.Tabel_Name
            cfg.Key_Read_Name = LPItem.KeyInf.Key_Read_Name
            cfg.Key_Read_ImageFFN = LPItem.KeyInf.Key_Read_ImageFFN
            cfg.Key_Write_Name = LPItem.KeyInf.Key_Write_Name
            cfg.Key_Write_ImageFFN = LPItem.KeyInf.Key_Write_ImageFFN
            cfg.Key_Default_Name = LPItem.KeyInf.Key_Default_Name
            cfg.Key_Default_ImageFFN = LPItem.KeyInf.Key_Default_ImageFFN
            If ParaOPRObj(n) IsNot Nothing Then
                RemoveHandler ParaOPRObj(n).WriteEvent, AddressOf WriteParaValue_Event
                RemoveHandler ParaOPRObj(n).WriteOKEvent, AddressOf WriteParaOK_Event
                RemoveHandler ParaOPRObj(n).ReadEvent, AddressOf ReadParaValue_Event
                RemoveHandler ParaOPRObj(n).DefaultEvent, AddressOf ParaDefaultValue_Event
                ParaOPRObj(n).Dispose()
            End If
            ParaOPRObj(n) = New ParaTabPage(cfg)
            AddHandler ParaOPRObj(n).WriteEvent, AddressOf WriteParaValue_Event
            AddHandler ParaOPRObj(n).WriteOKEvent, AddressOf WriteParaOK_Event
            AddHandler ParaOPRObj(n).ReadEvent, AddressOf ReadParaValue_Event
            AddHandler ParaOPRObj(n).DefaultEvent, AddressOf ParaDefaultValue_Event

            'MsgBox("来了")

            If System.IO.File.Exists(ParaConfigInf.LocalParaTableInf(n).IniFFN) = False Then
                '参数文件不存在
                ParaDefaultValue(LPItem.KeyInf.Tabel_Name)
            Else

                'MsgBox("到此")

                LoadParaValue(LPItem.KeyInf.Tabel_Name)
            End If

            n += 1
        Next

        'End If

    End Sub

    Private Sub LocalParaOPR_W_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        BaseTimerLoopFlag = False
        ParaLangInfoOjb_Dispose()
        BaseTimerStop()
        RaiseEvent WindowsCloseEvent()
    End Sub

    Private Sub LocalParaOPR_W_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Text = ParaConfigInf.WindowsText
        Try
            Dim ico As New Drawing.Icon(ParaConfigInf.WindowsIcoFFN, 32, 32)
            Me.Icon = ico ' My.Resources.NetPrinter
        Catch ex As Exception
        End Try


        'If ParaConfigInf IsNot Nothing Then
        Dim exPageVisiFlag As Boolean = False '扩展页显示标志

        For n As Integer = 0 To ParaConfigInf.LocalParaTableInf.Length - 1 Step 1
            If System.IO.File.Exists(ParaConfigInf.LocalParaTableInf(n).IniFFN) = False Then
                '高级参数文件不存在
                ParaDefaultValue(ParaConfigInf.LocalParaTableInf(n).KeyInf.Tabel_Name)
            Else
                LoadParaValue(ParaConfigInf.LocalParaTableInf(n).KeyInf.Tabel_Name)
            End If


            If ParaTabPage(n) IsNot Nothing Then
                ParaTabPage(n).Dispose()
                ParaTabPage(n) = Nothing
            End If
            'ParaTabPage(n) = ParaOPRObj(n).GenerateFullTabParaFromStr(ParaConfigInf.LocalParaTableInf(n).IniFFN, 0)
            ParaTabPage(n) = ParaOPRObj(n).GenerateFullTabParaFromIni(ParaConfigInf.LocalParaTableInf(n))
            If ParaTabPage(n) IsNot Nothing Then
                '有内容

                If DisTableName IsNot Nothing Then
                    '有指定显示的参数表
                    For Each Str As String In DisTableName
                        If StrComp(Str, ParaConfigInf.LocalParaTableInf(n).KeyInf.Tabel_Name, CompareMethod.Text) = 0 Then
                            VisiableFlag(n) = True
                            Exit For
                        End If
                    Next

                Else
                    '无指定显示的参数表
                    If StrComp(ParaConfigInf.LocalParaTableInf(n).ParaPassWord, "", CompareMethod.Text) = 0 Then
                        '无密码的
                        VisiableFlag(n) = True
                    End If
                End If

                If StrComp(ParaConfigInf.LocalParaTableInf(n).ParaPassWord, "", CompareMethod.Text) <> 0 Then
                    '有密码
                    exPageVisiFlag = True
                End If

                'If StrComp(ParaConfigInf.LocalParaTableInf(n).ParaPassWord, "", CompareMethod.Text) = 0 Then
                '    '无密码的
                '    VisiableFlag(n) = True
                'Else
                '    '有密码
                '    exPageVisiFlag = True
                'End If

            End If

        Next

        If exPageVisiFlag = False Then
            Me.TabControl1.TabPages.Remove(Me.TabControl1.TabPages(0))
        End If

        'End If



        Me.AdvParaKeyCtrl.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果1)
        Me.GroupBox1.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果1)
        Me.TabControl1.TabPages(0).Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果2)


        BaseTimerLoopFlag = True
        BaseTimerQuicStart()
    End Sub

    Private Sub AdvParaKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvParaKeyCtrl.Click
        '显示高级参数
        Dim pwinput As New MyPassWordInput(ParaConfigInf.WindowsIcoFFN)
        AddHandler pwinput.OutPassWordStrEvent, AddressOf OutPassWordStrEvent
        pwinput.ShowDialog()
        RemoveHandler pwinput.OutPassWordStrEvent, AddressOf OutPassWordStrEvent
        pwinput.Dispose()

        If StrComp(PassWordSTR, "", CompareMethod.Text) <> 0 Then
            '有输入密码
            Dim nowtimepw As String = "y" & Format(DateTime.Now, "MMdd") & "f" '生成时效密码

            'If ParaConfigInf IsNot Nothing Then
            Dim passfail As Boolean = True '密码错误标志
            For n As Integer = 0 To ParaConfigInf.LocalParaTableInf.Length - 1 Step 1
                Dim disf As Boolean = False
                If StrComp(ParaConfigInf.LocalParaTableInf(n).ParaPassWord, PassWordSTR, CompareMethod.Text) = 0 Then
                    '密码对了--判断是否显示了
                    disf = True
                ElseIf StrComp(nowtimepw, PassWordSTR, CompareMethod.Text) = 0 Then
                    '为时效密码
                    If StrComp(ParaConfigInf.LocalParaTableInf(n).ParaPassWord, "yDATEf", CompareMethod.Text) = 0 Then
                        '当前参数表也是为时效密码
                        disf = True
                    End If
                End If

                If disf = True Then
                    passfail = False

                    For m As Integer = 0 To Me.TabControl1.TabPages.Count - 1 Step 1
                        If StrComp(ParaConfigInf.LocalParaTableInf(n).KeyInf.Tabel_Name, Me.TabControl1.TabPages(m).Text, CompareMethod.Text) = 0 Then
                            '已有显示
                            Me.TabControl1.TabPages.Remove(Me.TabControl1.TabPages(m))
                            Exit For
                        End If
                    Next

                    If disf = True Then
                        VisiableFlag(n) = True
                    End If

                End If
            Next

            If passfail = True Then
                'MsgBox("密码错误!!!")
                MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果3))
            End If
            'End If
        End If

    End Sub










    '输出密码字符串
    Private Sub OutPassWordStrEvent(ByVal pw As String)
        PassWordSTR = pw
    End Sub

    '写参数事件
    Private Sub WriteParaValue_Event(ByVal tabname As String, ByRef goflag As Boolean)
        goflag = True
    End Sub

    '写参数成功事件
    Private Sub WriteParaOK_Event(ByVal tabname As String)
        LoadParaValue(tabname)
        RaiseEvent SaveParaSuccessEvent(tabname)
        'MsgBox("修改成功")
        MsgBox(ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果4))
    End Sub

    '读参数事件
    Private Sub ReadParaValue_Event(ByVal tabname As String, ByRef goflag As Boolean)
        Dim intex As Integer = FromNameToIntex(tabname)
        If intex >= 0 Then
            If ParaTabPage(intex) IsNot Nothing Then
                ParaTabPage(intex).Dispose()
                ParaTabPage(intex) = Nothing
            End If
            'ParaTabPage(intex) = ParaOPRObj(intex).GenerateFullTabParaFromStr(ParaConfigInf.LocalParaTableInf(intex).IniFFN, 0)
            ParaTabPage(intex) = ParaOPRObj(intex).GenerateFullTabParaFromIni(ParaConfigInf.LocalParaTableInf(intex))
            If ParaTabPage(intex) IsNot Nothing Then
                '有内容
                VisiableFlag(intex) = True
            End If
        End If
    End Sub

    '参数恢复出厂值事件
    Private Sub ParaDefaultValue_Event(ByVal tabname As String)
        ParaDefaultValue(tabname)
        LoadParaValue(tabname)
        RaiseEvent SaveParaSuccessEvent(tabname)
        Dim intex As Integer = FromNameToIntex(tabname)
        If intex >= 0 Then
            If ParaTabPage(intex) IsNot Nothing Then
                ParaTabPage(intex).Dispose()
                ParaTabPage(intex) = Nothing
            End If
            'ParaTabPage(intex) = ParaOPRObj(intex).GenerateFullTabParaFromStr(ParaConfigInf.LocalParaTableInf(intex).IniFFN, 0)
            ParaTabPage(intex) = ParaOPRObj(intex).GenerateFullTabParaFromIni(ParaConfigInf.LocalParaTableInf(intex))
            If ParaTabPage(intex) IsNot Nothing Then
                '有内容
                'ParaOPRObj(intex).ModifyStatusINF("参数恢复成功!!")
                ParaOPRObj(intex).ModifyStatusINF(ParaLangInfoOjb.GetString(ParaLanguage.LII.本地参数窗口结果5))
                VisiableFlag(intex) = True
            End If
        End If

    End Sub

    '加载参数值
    Private Sub LoadParaValue(ByVal tabname As String)
        Dim intex As Integer = FromNameToIntex(tabname)
        'MsgBox("intex = " & intex.ToString)
        If intex >= 0 Then
            'MsgBox("1")
            Dim resultstr As String = ParaOPRObj(intex).GetParaValueFromIni(ParaConfigInf.LocalParaTableInf(intex).IniFFN, ParaConfigInf.LocalParaTableInf(intex).ParaAttribute)
            'MsgBox("result = " & resultstr)
            If StrComp(resultstr, "OK", CompareMethod.Text) <> 0 Then
                '加载参数失败
                'resultstr &= (vbCrLf & "是否恢复出厂值？")
                resultstr &= (vbCrLf & ParaLangInfoOjb.GetString(ParaLanguage.LII.加载参数值结果1))
                If MsgBox(resultstr, vbYesNo, ParaLangInfoOjb.GetString(ParaLanguage.LII.加载参数值结果2)) = vbYes Then
                    ParaDefaultValue(tabname)
                End If
            End If
        End If

    End Sub


    '参数恢复出厂值操作
    Private Sub ParaDefaultValue(ByVal tabname As String)
        Dim intex As Integer = FromNameToIntex(tabname)
        If intex >= 0 Then
            For n As Integer = 0 To ParaConfigInf.LocalParaTableInf(intex).ParaAttribute.Length - 1 Step 1
                ParaConfigInf.LocalParaTableInf(intex).ParaAttribute(n).ParaValue = ParaConfigInf.LocalParaTableInf(intex).ParaAttribute(n).ParaDefaultValue(PLID)
            Next
            Dim result As String = ParaOPRObj(intex).GenerateDefaultParaToIni(ParaConfigInf.LocalParaTableInf(intex).KeyInf.Tabel_Name, ParaConfigInf.LocalParaTableInf(intex).ParaAttribute, ParaConfigInf.LocalParaTableInf(intex).IniFFN)
            If StrComp(result, "OK", CompareMethod.Text) <> 0 Then
                MsgBox(result)
                Exit Sub
            End If
        End If
    End Sub

    '表名 到 索引号
    Private Function FromNameToIntex(ByVal tabname As String) As Integer
        FromNameToIntex = -1
        If ParaOPRObj IsNot Nothing Then
            For n As Integer = 0 To ParaOPRObj.Length - 1 Step 1
                If StrComp(tabname, ParaOPRObj(n).GetTableName, CompareMethod.Text) = 0 Then
                    '找到
                    FromNameToIntex = n
                    Exit Function
                End If
            Next
        End If
    End Function




    Private Sub BaseTimerQuicStart()
        Me.BaseTimer.Enabled = True
        Me.BaseTimer.Interval = 1
        Me.BaseTimer.Start()
    End Sub

    Private Sub BaseTimerStart()
        Me.BaseTimer.Enabled = True
        Me.BaseTimer.Interval = 500
        Me.BaseTimer.Start()
    End Sub

    Private Sub BaseTimerStop()
        Me.BaseTimer.Stop()
    End Sub

    Private Sub BaseTimer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles BaseTimer.Tick
        BaseTimerStop()

        If VisiableFlag IsNot Nothing Then
            For n As Integer = 0 To VisiableFlag.Length - 1 Step 1
                If VisiableFlag(n) = True Then
                    VisiableFlag(n) = False

                    If ParaTabPage(n) IsNot Nothing Then
                        If Me.TabControl1.TabPages.Count > 0 Then
                            '判断是否存在同名的表，存在，则删除，重新将新的表添加进去
                            Dim newtname As String = ParaTabPage(n).Text '新表名
                            For m As Integer = 0 To Me.TabControl1.TabPages.Count - 1 Step 1
                                If StrComp(newtname, Me.TabControl1.TabPages(m).Text, CompareMethod.Text) = 0 Then
                                    '找到同名的表，删除
                                    Me.TabControl1.TabPages.Remove(Me.TabControl1.TabPages(m))
                                    Exit For
                                End If
                            Next
                        End If
                        Me.TabControl1.TabPages.Add(ParaTabPage(n))
                        Me.TabControl1.SelectedTab = ParaTabPage(n)
                    End If

                End If
            Next
        End If

        If BaseTimerLoopFlag = True Then
            BaseTimerStart()
        End If
    End Sub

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

End Class