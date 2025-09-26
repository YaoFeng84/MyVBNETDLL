Public Class MyPassWordInput

    Public Event OutPassWordStrEvent(ByVal pw As String) '输出密码事件

    Private IcoFFN As String

    '
    Private ParaLangInfoOjb As ParaLanguage = Nothing '语言操作

    Sub New(ByVal ico As String)

        ' 此调用是设计器所必需的。
        InitializeComponent()

        ' 在 InitializeComponent() 调用之后添加任何初始化。
        IcoFFN = ico

    End Sub

    Private Sub PassWordInput_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ParaLangInfoOjb_Dispose()
        RaiseEvent OutPassWordStrEvent(Me.PassWordTextCtrl.Text)
    End Sub

    Private Sub PassWordInput_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ParaLangInfoOjb_Init()
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.PassWordTextCtrl.PasswordChar = "*"
        Me.PassWordTextCtrl.Text = ""
        Me.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果1)
        Try
            Dim ico As New Drawing.Icon(IcoFFN, 32, 32)
            Me.Icon = ico ' My.Resources.NetPrinter
        Catch ex As Exception
        End Try

        Me.Label1.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果1)
        Me.DisplayKeyCtrl.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果2)
        Me.OKKeyCtrl.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果4)
        Me.CancelKeyCtrl.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果5)
    End Sub

    Private Sub OKKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKKeyCtrl.Click
        Me.Close()
    End Sub

    Private Sub CancelKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelKeyCtrl.Click
        Me.PassWordTextCtrl.Text = ""
        Me.Close()
    End Sub

    Private Sub DisplayKeyCtrl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DisplayKeyCtrl.Click
        If StrComp(Me.PassWordTextCtrl.PasswordChar, "", CompareMethod.Text) = 0 Then
            Me.PassWordTextCtrl.PasswordChar = "*"
            Me.DisplayKeyCtrl.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果2)
        Else
            Me.PassWordTextCtrl.PasswordChar = ""
            Me.DisplayKeyCtrl.Text = ParaLangInfoOjb.GetString(ParaLanguage.LII.密码输入窗口结果3)
        End If
    End Sub

    Private Sub PassWordTextCtrl_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles PassWordTextCtrl.KeyPress
        If e.KeyChar = Chr(13) Then
            '输入回车时
            Me.Close()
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