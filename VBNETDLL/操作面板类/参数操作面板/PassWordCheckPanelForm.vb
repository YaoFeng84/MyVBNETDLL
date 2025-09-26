Public Class PassWordCheckPanelForm

    Public Event PassWordOutEvent(ByVal pw As String, ByVal rn As Integer)

    Private StructInfo As ParaPanel_TypeDefOPR.PaWdStructType
    Private OldPassWordStr As String = ""
    Private RowNumber As Integer = -1

    Private Sub PassWordCheckPanelForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        Me.OldPassWordTextCtrl.PasswordChar = "*"
        Me.OldPassWordTextCtrl.Text = ""

        Me.NewPassWordTextCtrl.PasswordChar = "*"
        Me.NewPassWordTextCtrl.Text = ""

        RefreshStructInfo()
        Me.OldPassWordTextCtrl.Focus()
    End Sub

    Private Sub Btn_Change_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Change.Click
        If StrComp(Me.OldPassWordTextCtrl.PasswordChar, "*", CompareMethod.Text) = 0 Then
            Me.OldPassWordTextCtrl.PasswordChar = ""
        Else
            Me.OldPassWordTextCtrl.PasswordChar = "*"
        End If

        If StrComp(Me.NewPassWordTextCtrl.PasswordChar, "*", CompareMethod.Text) = 0 Then
            Me.NewPassWordTextCtrl.PasswordChar = ""
        Else
            Me.NewPassWordTextCtrl.PasswordChar = "*"
        End If
    End Sub

    Private Sub Btn_Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Cancel.Click
        Me.Close()
    End Sub

    Private Sub Btn_OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_OK.Click
        If StrComp(OldPassWordStr, Me.OldPassWordTextCtrl.Text, CompareMethod.Text) = 0 Then
            '旧密码正确
            RaiseEvent PassWordOutEvent(Me.NewPassWordTextCtrl.Text, RowNumber)
        Else
            '旧密码错误--->提示密码错误
            MsgBox(StructInfo.OldPasswordErrorTipName)
        End If
        Me.Close()
    End Sub

















    ''' <summary>
    ''' 设置结构信息
    ''' </summary>
    ''' <param name="si">结构信息对象</param>
    ''' <param name="refresh">True:刷新 False:不刷新</param>
    ''' <param name="oldpw">旧密码</param>
    ''' <param name="rn">行索引号</param>
    ''' <remarks></remarks>
    Public Sub SetStruct(ByVal si As ParaPanel_TypeDefOPR.PaWdStructType, ByVal refresh As Boolean, ByVal oldpw As String, ByVal rn As Integer)
        OldPassWordStr = oldpw
        RowNumber = rn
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
        Me.Btn_Change.Text = StructInfo.DispHideBtnName
        Me.Btn_OK.Text = StructInfo.YesBtnName
        Me.Btn_Cancel.Text = StructInfo.NoBtnName
        Me.OldLabelCtrl.Text = StructInfo.InputOldPasswordTipLabelName
        Me.NewLabelCtrl.Text = StructInfo.InputNewPasswordTipLabelName
    End Sub

    
End Class