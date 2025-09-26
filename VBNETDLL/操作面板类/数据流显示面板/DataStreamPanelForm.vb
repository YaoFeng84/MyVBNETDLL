Friend Class DataStreamPanelForm

    Public Enum KeyObjEnum '注意，此处的排列顺序一定要和DataStreamPanelOPR中的PanelKeyStructInfo一样
        CleanScreenBtn
        CleanCountBtn
        AutoCleanButton
        DateButton
        FrameButton
        OxButton
        FenGeButton
        PauseButton
        AllowTopButton
        HexButton
    End Enum

    

    Public Event ToolStripBtnClickEvent(ByVal ko As KeyObjEnum)
    Public Event RichTextBoxVScrollEvent()
    Public Event SendCounterCleanEvent()
    Public Event ReceCounterCleanEvent()
    Public Event StrCodeChangeEvent(ByVal sc As DataStreamPanelOPR.StrCodeEnum)

    '-------------------------------------------------


    Private Sub DataStreamPanelForm_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub DataStreamPanelForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        With Me.RichTextBox1
            .Text = ""
            .ReadOnly = True '只读
            .BackColor = System.Drawing.Color.Black
            .Font = New System.Drawing.Font(.Font.FontFamily, 16, .Font.Style)
        End With

        With Me.SendNumValueStatusLabel
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .BackColor = System.Drawing.Color.Black
        End With

        With Me.ReceNumValueStatusLabel
            .Font = New System.Drawing.Font(.Font.FontFamily, 10, .Font.Style)
            .BackColor = System.Drawing.Color.Black
        End With

        With Me.StrCodeCombox
            .DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList '不可编辑
            .Items.Clear()
            For Each itemstr As String In [Enum].GetNames(GetType(DataStreamPanelOPR.StrCodeEnum))
                .Items.Add(itemstr)
            Next

        End With
    End Sub

    Private Sub StrCodeCombox_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles StrCodeCombox.SelectedIndexChanged
        RaiseEvent StrCodeChangeEvent(Me.StrCodeCombox.SelectedIndex)
    End Sub

    Private Sub SendNumValueStatusLabel_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SendNumValueStatusLabel.DoubleClick
        RaiseEvent SendCounterCleanEvent()
    End Sub

    Private Sub ReceNumValueStatusLabel_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ReceNumValueStatusLabel.DoubleClick
        RaiseEvent ReceCounterCleanEvent()
    End Sub

    Private Sub RichTextBox1_VScroll(ByVal sender As Object, ByVal e As System.EventArgs) Handles RichTextBox1.VScroll
        RaiseEvent RichTextBoxVScrollEvent()
    End Sub

    Private Sub CleanScreenBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CleanScreenBtn.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.CleanScreenBtn)
    End Sub

    Private Sub CleanCountBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CleanCountBtn.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.CleanCountBtn)
    End Sub

    Private Sub AutoCleanButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AutoCleanButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.AutoCleanButton)
    End Sub

    Private Sub DateButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.DateButton)
    End Sub

    Private Sub FrameButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FrameButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.FrameButton)
    End Sub

    Private Sub OxButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OxButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.OxButton)
    End Sub

    Private Sub FenGeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FenGeButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.FenGeButton)
    End Sub

    Private Sub PauseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PauseButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.PauseButton)
    End Sub

    Private Sub AllowTopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AllowTopButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.AllowTopButton)
    End Sub

    Private Sub HexButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HexButton.Click
        RaiseEvent ToolStripBtnClickEvent(KeyObjEnum.HexButton)
    End Sub





    '*****************************************************************
    Public Sub AppendColoredText(ByVal text As String, ByVal color As System.Drawing.Color)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __AppendColoredText(text, color)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __AppendColoredText(text, color)
        End If
    End Sub
    '
    Public Sub SetKeyInfo(ByVal ko As KeyObjEnum, ByVal kn As String, ByVal kpffn As String)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetKeyInfo(ko, kn, kpffn)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetKeyInfo(ko, kn, kpffn)
        End If
    End Sub

    Public Sub SetWindowsStruct(ByVal wn As String, ByVal wicoffn As String, ByVal recelabname As String, ByVal sendlabname As String, ByVal receCountercolor As System.Drawing.Color, ByVal sendCountercolor As System.Drawing.Color, ByVal sc As DataStreamPanelOPR.StrCodeEnum)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetWindowsStruct(wn, wicoffn, recelabname, sendlabname, receCountercolor, sendCountercolor, sc)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetWindowsStruct(wn, wicoffn, recelabname, sendlabname, receCountercolor, sendCountercolor, sc)
        End If
    End Sub
    '
    Public Sub CleanScreen()
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __CleanScreen()
                      End Sub)
        Else
            ' 当前线程是UI线程
            __CleanScreen()
        End If
    End Sub
    '
    Public Sub SetCounter(ByVal sendnum As Integer, ByVal recenum As Integer)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetCounter(sendnum, recenum)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetCounter(sendnum, recenum)
        End If
    End Sub

    Public Sub AllowWindowsTop(ByVal status As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __AllowWindowsTop(status)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __AllowWindowsTop(status)
        End If
    End Sub

    '设置字符串相关的按键对象的状态
    Public Sub SetStrObjStatus(ByVal stu As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          __SetStrObjStatus(stu)
                      End Sub)
        Else
            ' 当前线程是UI线程
            __SetStrObjStatus(stu)
        End If
    End Sub

    '*****************************************************************
    Private Sub __AppendColoredText(ByVal text As String, ByVal color As System.Drawing.Color)
        With Me.RichTextBox1

            ' 先检查当前内容长度  
            If .TextLength > 409600 Then
                ' 需要删除前面的部分信息  
                .Text = "" '.Text.Remove(0, text.Length)

            End If


            .SelectionStart = .TextLength
            .SelectionColor = color
            .SelectedText = text
            ' 如果需要，可以恢复默认颜色  
            .SelectionColor = .ForeColor
            .ScrollToCaret() '滚动到当前位置
        End With
    End Sub

    Private Sub __SetKeyInfo(ByVal ko As KeyObjEnum, ByVal kn As String, ByVal kpffn As String)
        Dim tsbtn As System.Windows.Forms.ToolStripButton = Nothing

        Select Case ko
            Case KeyObjEnum.CleanScreenBtn
                tsbtn = Me.CleanScreenBtn
            Case KeyObjEnum.CleanCountBtn
                tsbtn = Me.CleanCountBtn
            Case KeyObjEnum.AutoCleanButton
                tsbtn = Me.AutoCleanButton
            Case KeyObjEnum.DateButton
                tsbtn = Me.DateButton
            Case KeyObjEnum.FenGeButton
                tsbtn = Me.FenGeButton
            Case KeyObjEnum.FrameButton
                tsbtn = Me.FrameButton
            Case KeyObjEnum.OxButton
                tsbtn = Me.OxButton
            Case KeyObjEnum.PauseButton
                tsbtn = Me.PauseButton
            Case KeyObjEnum.AllowTopButton
                tsbtn = Me.AllowTopButton
            Case KeyObjEnum.HexButton
                tsbtn = Me.HexButton
            Case Else
                tsbtn = Nothing
        End Select

        If tsbtn IsNot Nothing Then
            tsbtn.Text = kn
            Try
                tsbtn.Image = System.Drawing.Image.FromFile(kpffn)
            Catch ex As Exception
            End Try
        End If

    End Sub

    Private Sub __SetWindowsStruct(ByVal wn As String, ByVal wicoffn As String, ByVal recelabname As String, ByVal sendlabname As String, ByVal receCountercolor As System.Drawing.Color, ByVal sendCountercolor As System.Drawing.Color, ByVal sc As DataStreamPanelOPR.StrCodeEnum)
        Me.SendNumNameStatusLabel.Text = sendlabname
        Me.ReceNumNameStatusLabel.Text = recelabname
        Me.Text = wn
        Try
            Dim ico As New System.Drawing.Icon(wicoffn, 32, 32)
            Me.Icon = ico
        Catch ex As Exception
        End Try
        '
        Me.SendNumValueStatusLabel.ForeColor = sendCountercolor
        Me.ReceNumValueStatusLabel.ForeColor = receCountercolor
        Me.StrCodeCombox.SelectedIndex = sc
    End Sub

    Private Sub __CleanScreen()
        With Me.RichTextBox1
            '.Text = ""

            ' 保存当前选中的字体大小  
            Dim currentFontSize As Integer = .Font.Size
            Dim zoomvalue As Single = .ZoomFactor


            ' 清空RichTextBox的内容，注意这会重置很多格式设置  
            .Clear()

            ' 重置字体大小为之前保存的字体大小  
            ' 注意：这里假设你想要为整个RichTextBox设置统一的字体大小  
            ' 如果你的RichTextBox中包含了不同字体大小的文本，这个解决方案可能不适用  
            .Font = New System.Drawing.Font(.Font.FontFamily, currentFontSize, .Font.Style)

            '设置缩放比例
            .ZoomFactor = zoomvalue + 0.000001 '需要手动将值精确到0.000001后，再设置进去才可以，原因待查
            .ZoomFactor = zoomvalue - 0.000001



        End With


        

    End Sub

    Private Sub __SetCounter(ByVal sendnum As Integer, ByVal recenum As Integer)
        Me.SendNumValueStatusLabel.Text = sendnum.ToString()
        Me.ReceNumValueStatusLabel.Text = recenum.ToString()
    End Sub

    Private Sub __AllowWindowsTop(ByVal status As Boolean)
        Me.TopMost = status
    End Sub

    Private Sub __SetStrObjStatus(ByVal stu As Boolean)
        Me.OxButton.Enabled = Not stu
        Me.FenGeButton.Enabled = Not stu
        Me.StrCodeCombox.Enabled = stu
    End Sub


    
    
End Class