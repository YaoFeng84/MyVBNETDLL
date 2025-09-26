Friend Class PassWordPanelForm

    'Public Structure StructInfoType
    '    Dim WindowText As String
    '    Dim WindowLogoFFN As String
    '    Dim YesBtnName As String
    '    Dim NoBtnName As String
    '    Dim DispHideBtnName As String
    '    Dim TipLabelName As String
    'End Structure


    Public Event PassWordOutEvent(ByVal pw As String)

    Private StructInfo As ParaPanel_TypeDefOPR.PaWdStructType

    Private Sub PassWordPanelForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        Me.PassWordTextCtrl.PasswordChar = "*"
        Me.PassWordTextCtrl.Text = ""

        RefreshStructInfo()
    End Sub

    Private Sub OKKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKKeyCtrl.Click
        RaiseEvent PassWordOutEvent(Me.PassWordTextCtrl.Text)
        Me.Close()
    End Sub

    Private Sub CancelKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelKeyCtrl.Click
        Me.Close()
    End Sub

    Private Sub DisplayKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DisplayKeyCtrl.Click
        If StrComp(Me.PassWordTextCtrl.PasswordChar, "*", CompareMethod.Text) = 0 Then
            Me.PassWordTextCtrl.PasswordChar = ""
        Else
            Me.PassWordTextCtrl.PasswordChar = "*"
        End If
    End Sub

    Private Sub PassWordTextCtrl_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles PassWordTextCtrl.KeyDown
        If e.KeyCode = System.Windows.Forms.Keys.Enter Then
            ' 执行您想要的操作
            e.Handled = True ' 如果你不想让回车产生换行效果，可以设置此项为True
            RaiseEvent PassWordOutEvent(Me.PassWordTextCtrl.Text)
            Me.Close()
        End If
    End Sub








    ''' <summary>
    ''' 设置结构信息
    ''' </summary>
    ''' <param name="si">结构信息对象</param>
    ''' <param name="refresh">True:刷新 False:不刷新</param>
    ''' <remarks></remarks>
    Public Sub SetStruct(ByVal si As ParaPanel_TypeDefOPR.PaWdStructType, ByVal refresh As Boolean)
        If Me.InvokeRequired Then
            ' 当前线程不是UI线程  
            Me.Invoke(Sub()
                          ModifyStructInfo(si, refresh)
                      End Sub)
        Else
            ' 当前线程是UI线程
            ModifyStructInfo(si, refresh)
        End If
    End Sub


    '*******************************************************************************
    Private Sub ModifyStructInfo(ByVal si As ParaPanel_TypeDefOPR.PaWdStructType, ByRef refresh As Boolean)
        StructInfo = si

        If refresh = True Then
            RefreshStructInfo()
        End If

    End Sub









    Private Sub RefreshStructInfo()
        Me.Text = StructInfo.WindowText
        Try
            Dim ico As New System.Drawing.Icon(StructInfo.WindowLogoFFN, 32, 32)
            Me.Icon = ico
        Catch ex As Exception
        End Try
        Me.DisplayKeyCtrl.Text = StructInfo.DispHideBtnName
        Me.OKKeyCtrl.Text = StructInfo.YesBtnName
        Me.CancelKeyCtrl.Text = StructInfo.NoBtnName
        Me.Label1.Text = StructInfo.TipLabelName
    End Sub

    
End Class