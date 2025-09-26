Friend Class CompareTestPanelForm

    Public Enum TestModeEnum
        自定义十六进制模式
        自定义字符串模式
        单字节累加模式
        全字节模式
        文件模式
    End Enum

    Public Enum ErrorProcessEnum
        停止
        继续
        '提取并继续
    End Enum

    Public Event LoadFileFFNOKEvent(ByVal ffn As String) '加载全文件名完成事件

    Public Event TestBtnClickEvent(ByVal btnname As String, ByVal testmode As String, ByVal timeout As String, ByVal loopnum As String, ByVal looptime As String, ByVal errprocess As String) '测试按键点击事件
    Public Event CleanZeroBtnClickEvent()
    Public Event CleanOKCounterEvent()
    Public Event CleanNGCounterEvent()
    Public Event CleanTOCounterEvent()
    Public Event CleanSendCounterEvent()
    Public Event CleanReceCounterEvent()

    '****************************************************************************
    Private TextValue As String '三个数值输入框内容暂存
    Private SetCounterMutex As System.Threading.AutoResetEvent  '互斥变量申明
    'Private TestBtnPicFFN As String = ""


    Private Sub CompareTestPanelForm_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        SetCounterMutex = Nothing
    End Sub

    Private Sub CompareTestPanel_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        SetCounterMutex = New System.Threading.AutoResetEvent(True)

        'TestBtnPicFFN = ""

        Me.TimeOutTextBox.Text = "1000"
        Me.LoopNumTextBox.Text = "1"
        Me.LoopTimeTextBox.Text = "1000"

        With Me.Data_TextBox
            .Font = New System.Drawing.Font(.Font.FontFamily, 16, .Font.Style)
        End With

        With Me.OKCounterLabelValue
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .ForeColor = System.Drawing.Color.LightGreen
            .BackColor = System.Drawing.Color.Black
        End With

        With Me.NGCounterLabelValue
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .ForeColor = System.Drawing.Color.Red
            .BackColor = System.Drawing.Color.Black
        End With

        With Me.TOCounterLabelValue
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .ForeColor = System.Drawing.Color.Yellow
            .BackColor = System.Drawing.Color.Black
        End With

        With Me.SendCounterLabelValue
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .ForeColor = System.Drawing.Color.White
            .BackColor = System.Drawing.Color.Black
        End With

        With Me.ReceCounterLabelValue
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .ForeColor = System.Drawing.Color.LightPink
            .BackColor = System.Drawing.Color.Black
        End With

    End Sub

    Private Sub OKCounterLabelValue_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles OKCounterLabelValue.DoubleClick
        RaiseEvent CleanOKCounterEvent()
    End Sub

    Private Sub TOCounterLabelValue_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles TOCounterLabelValue.DoubleClick
        RaiseEvent CleanTOCounterEvent()
    End Sub

    Private Sub NGCounterLabelValue_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NGCounterLabelValue.DoubleClick
        RaiseEvent CleanNGCounterEvent()
    End Sub

    Private Sub SendCounterLabelValue_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SendCounterLabelValue.DoubleClick
        RaiseEvent CleanSendCounterEvent()
    End Sub

    Private Sub ReceCounterLabelValue_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ReceCounterLabelValue.DoubleClick
        RaiseEvent CleanReceCounterEvent()
    End Sub

    Private Sub ToolStripSeparator4_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ToolStripSeparator4.DoubleClick
        RaiseEvent CleanReceCounterEvent()
    End Sub

    Private Sub TestModeComboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TestModeComboBox.SelectedIndexChanged
        Dim tscb As System.Windows.Forms.ToolStripComboBox = CType(sender, System.Windows.Forms.ToolStripComboBox)
        '
        If tscb.SelectedIndex = TestModeEnum.文件模式 Then
            Me.LoadFileButton.Visible = True
            Me.ToolStripSeparator1.Visible = True
        Else
            Me.LoadFileButton.Visible = False
            Me.ToolStripSeparator1.Visible = False
        End If
        '
        Me.FFNLabel.Text = ""
    End Sub

    Private Sub TimeOutTextBox_LoopNumTextBox_LoopTimeTextBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TimeOutTextBox.GotFocus, LoopNumTextBox.GotFocus, LoopTimeTextBox.GotFocus
        '获得焦点
        Dim tb As System.Windows.Forms.ToolStripTextBox = CType(sender, System.Windows.Forms.ToolStripTextBox)
        TextValue = tb.Text
    End Sub

    Private Sub TimeOutTextBox_LoopNumTextBox_LoopTimeTextBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TimeOutTextBox.LostFocus, LoopNumTextBox.LostFocus, LoopTimeTextBox.LostFocus
        'MsgBox("失去焦点")
        Dim tb As System.Windows.Forms.ToolStripTextBox = CType(sender, System.Windows.Forms.ToolStripTextBox)
        Dim otherobj As New OtherFUN
        If otherobj.IsInteger(tb.Text) = False Then
            '不是整数
            tb.Text = TextValue
        ElseIf CInt(tb.Text) < 0 Then
            tb.Text = TextValue
        End If
        otherobj.Dispose()
    End Sub

    Private Sub TimeOutTextBox_LoopNumTextBox_LoopTimeTextBox_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TimeOutTextBox.KeyDown, LoopNumTextBox.KeyDown, LoopTimeTextBox.KeyDown
        If e.KeyCode = Windows.Forms.Keys.Enter Then
            e.Handled = True
            '
            Dim tb As System.Windows.Forms.ToolStripTextBox = CType(sender, System.Windows.Forms.ToolStripTextBox)
            Dim otherobj As New OtherFUN
            If otherobj.IsInteger(tb.Text) = False Then
                '不是整数
                tb.Text = TextValue
            ElseIf CInt(tb.Text) < 0 Then
                tb.Text = TextValue
            End If
            otherobj.Dispose()
        End If
    End Sub

    Private Sub LoadFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadFileButton.Click
        Dim ofd As New System.Windows.Forms.OpenFileDialog
        ofd.Filter = "*|*.*" '这个是扩展名筛选
        ofd.Multiselect = False  '不支持多选文件(功能可选)
        ofd.FileName = "" '调用前需先清空信息
        Me.FFNLabel.Text = ""
        If ofd.ShowDialog = Windows.Forms.DialogResult.OK Then
            '有内容
            Me.FFNLabel.Text = ofd.FileName
            RaiseEvent LoadFileFFNOKEvent(ofd.FileName)
        End If
        ofd.Dispose()

    End Sub

    Private Sub TestButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TestButton.Click
        RaiseEvent TestBtnClickEvent(Me.TestButton.Text, Me.TestModeComboBox.Text, Me.TimeOutTextBox.Text, Me.LoopNumTextBox.Text, Me.LoopTimeTextBox.Text, Me.ErrorProcessComboBox.Text)
    End Sub

    Private Sub ZeroBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ZeroBtn.Click
        RaiseEvent CleanZeroBtnClickEvent()
    End Sub

    Private Sub CleanBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CleanBtn.Click
        Me.Data_TextBox.Text = ""
    End Sub






    '***********************************************************************************************
    Public Sub SetWindowsStruct(ByVal si As CompareTestPanelOPR.FormStructInfoType)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetWindowsStruct(si)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetWindowsStruct(si)
        End If
    End Sub

    Public Sub SetCounterValue(ByVal okn As Integer, ByVal ngn As Integer, ByVal ton As Integer, ByVal sn As Integer, ByVal rn As Integer)
        SetCounterMutex.WaitOne()

        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetCounterValue(okn, ngn, ton, sn, rn)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetCounterValue(okn, ngn, ton, sn, rn)
        End If

        SetCounterMutex.Set()
    End Sub

    Public Sub SetTestBtnStruct(ByVal bname As String, ByVal bpicffn As String)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetTestBtnStruct(bname, bpicffn)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetTestBtnStruct(bname, bpicffn)
        End If
    End Sub

    Public Function GetTestStr() As String
        Dim result As String = ""
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          result = __GetTestStr()
                      End Sub)
        Else
            ' 当前线程是UI线程
            result = __GetTestStr()
        End If
        Return result
    End Function

    Public Function GetAllTestMode() As String()
        Dim result() As String = Nothing
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          result = __GetAllTestMode()
                      End Sub)
        Else
            ' 当前线程是UI线程
            result = __GetAllTestMode()
        End If
        Return result
    End Function

    Public Function GetAllErrProcess() As String()
        Dim result() As String = Nothing
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          result = __GetAllErrProcess()
                      End Sub)
        Else
            ' 当前线程是UI线程
            result = __GetAllErrProcess()
        End If
        Return result
    End Function

    Public Sub SetInputStatus(ByVal bool As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetInputStatus(bool)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetInputStatus(bool)
        End If
    End Sub

    Public Sub DisplayTipInfo(ByVal str As String)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __DisplayTipInfo(str)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __DisplayTipInfo(str)
        End If
    End Sub

    '***********************************************************************************************
    Private Sub __SetWindowsStruct(ByVal si As CompareTestPanelOPR.FormStructInfoType)
        '
        Me.Text = si.WindowText
        Try
            Dim ico As New System.Drawing.Icon(si.WindowIcoFFN, 32, 32)
            Me.Icon = ico
        Catch ex As Exception
        End Try
        '
        With Me.TestModeComboBox
            .DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList '不可编辑
            .Items.Clear()
            .Items.Add(si.TestMode_SelfHex)
            .Items.Add(si.TestMode_SelfStr)
            .Items.Add(si.TestMode_SingleByte)
            .Items.Add(si.TestMode_FullByte)
            .Items.Add(si.TestMode_File)
            .SelectedIndex = 0
        End With
        '
        With Me.ErrorProcessComboBox
            .DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList '不可编辑
            .Items.Clear()
            .Items.Add(si.ErrorProcess_Stop)
            .Items.Add(si.ErrorProcess_Goon)
            .SelectedIndex = 0
        End With
        '
        Me.TimeOutLabelName.Text = si.TimeOutLableName
        Me.LoopNumLabelName.Text = si.LoopNumberLableName
        Me.LoopTimeLabelName.Text = si.LoopTimeLableName
        '
        Me.LoadFileButton.Text = si.LoadFileButtonName
        Try
            Me.LoadFileButton.Image = System.Drawing.Image.FromFile(si.LoadFileButtonPicFFN)
        Catch ex As Exception
        End Try
        Me.TestButton.Text = si.TestButton_StartName
        Try
            Me.TestButton.Image = System.Drawing.Image.FromFile(si.TestButton_StartPicFFN)
        Catch ex As Exception
        End Try
        '
        With Me.ZeroBtn
            .Text = si.CleanZeroButtonName
            Try
                .Image = System.Drawing.Image.FromFile(si.CleanZeroButtonPicFFN)
            Catch ex As Exception
            End Try
        End With
        '
        With Me.CleanBtn
            .Text = si.CleanScreenButtonName
            Try
                .Image = System.Drawing.Image.FromFile(si.CleanScreenButtonPicFFN)
            Catch ex As Exception
            End Try
        End With
        '
        Me.OKCounterLabelName.Text = si.OKCounterLableName
        Me.NGCounterLabelName.Text = si.NGCounterLableName
        Me.TOCounterLabelName.Text = si.TOCounterLableName
        Me.SendCounterLabelName.Text = si.SendCounterLableName
        Me.ReceCounterLabelName.Text = si.ReceCounterLableName
    End Sub

    Private Sub __SetCounterValue(ByVal okn As Integer, ByVal ngn As Integer, ByVal ton As Integer, ByVal sn As Integer, ByVal rn As Integer)
        Me.OKCounterLabelValue.Text = okn.ToString()
        Me.NGCounterLabelValue.Text = ngn.ToString()
        Me.TOCounterLabelValue.Text = ton.ToString()
        Me.SendCounterLabelValue.Text = sn.ToString()
        Me.ReceCounterLabelValue.Text = rn.ToString()
    End Sub

    Private Sub __SetTestBtnStruct(ByVal bname As String, ByVal bpicffn As String)
        Me.TestButton.Text = bname
        Try
            Me.TestButton.Image = System.Drawing.Image.FromFile(bpicffn)
        Catch ex As Exception
        End Try

        'If StrComp(TestBtnPicFFN, bpicffn, CompareMethod.Text) <> 0 Then
        '    TestBtnPicFFN = bpicffn
        '    '如果帮助按键去掉后，图片更换时，会上下抖动，原因待查!!!!
        '    Try
        '        Me.TestButton.Image = System.Drawing.Image.FromFile(bpicffn)
        '    Catch ex As Exception
        '    End Try
        'End If
    End Sub

    Private Function __GetTestStr() As String
        Return Data_TextBox.Text
    End Function

    Private Function __GetAllTestMode() As String()
        If Me.TestModeComboBox.Items.Count <= 0 Then
            Return Nothing
        End If

        Dim result(Me.TestModeComboBox.Items.Count - 1) As String
        For n As Integer = 0 To result.Length - 1 Step 1
            result(n) = Me.TestModeComboBox.Items.Item(n).ToString()
        Next
        Return result
    End Function

    Private Function __GetAllErrProcess() As String()
        If Me.ErrorProcessComboBox.Items.Count <= 0 Then
            Return Nothing
        End If

        Dim result(Me.ErrorProcessComboBox.Items.Count - 1) As String
        For n As Integer = 0 To result.Length - 1 Step 1
            result(n) = Me.ErrorProcessComboBox.Items.Item(n).ToString()
        Next
        Return result
    End Function

    Private Sub __SetInputStatus(ByVal bool As Boolean)
        Me.LoadFileButton.Enabled = bool
        Me.Data_TextBox.Enabled = bool
        Me.TestModeComboBox.Enabled = bool
        Me.TimeOutTextBox.Enabled = bool
        Me.LoopNumTextBox.Enabled = bool
        Me.LoopTimeTextBox.Enabled = bool
        Me.CleanBtn.Enabled = bool
        Me.ZeroBtn.Enabled = bool
        Me.ErrorProcessComboBox.Enabled = bool
    End Sub

    Private Sub __DisplayTipInfo(ByVal str As String)
        MsgBox(str)
    End Sub

    '*****************************************************************************************
    


    

    
    
    
    
    
    
    
End Class