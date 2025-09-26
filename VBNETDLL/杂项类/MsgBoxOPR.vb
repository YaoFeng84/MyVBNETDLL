Public Class MsgBoxOPR
    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    '本模块有问题，不可使用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  函数引用
    '---------------------------------------------------------------------------------------------------------------------

    '---------------------------------------------------------------------------------------------------------------------
    '                                                 外部变量定义
    '---------------------------------------------------------------------------------------------------------------------


    '---------------------------------------------------------------------------------------------------------------------
    '                                                 内部变量定义
    '---------------------------------------------------------------------------------------------------------------------
    Private MsgboxstrQueue As New Queue(Of String)()
    Private MsgStrOprMutx As System.Threading.AutoResetEvent  '互斥变量申明
    '
    Private RefreshTimerLoopFlag As Boolean = False
    '
    Private Enum WindowsStatusEnum
        Opening
        Opened
        Closeing
        Closed
        End_Nothing
    End Enum
    Private WindowsFlag As WindowsStatusEnum
    Private LoadStrFlag As Boolean = False
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Sub New()

        ' 此调用是设计器所必需的。
        InitializeComponent()

        ' 在 InitializeComponent() 调用之后添加任何初始化。
        MsgboxstrQueue.Clear()
        'MsgStrOprMutx = New System.Threading.AutoResetEvent(True)
        LoadStrFlag = False
        WindowsFlag = WindowsStatusEnum.Closed
    End Sub

    Private Sub MsgBoxOPR_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        WindowsFlag = WindowsStatusEnum.Closed
    End Sub

    Private Sub MsgBoxOPR_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        RefreshTimerLoopFlag = False
        RefreshTimer_Stop()
    End Sub


    Private Sub MsgBoxOPR_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Threading.Thread.Sleep(100)

        '
        Me.TopMost = True '保持在顶层


        LoadStrFlag = True
        RefreshTimerLoopFlag = True
        RefreshTimer_Start()
        WindowsFlag = WindowsStatusEnum.Opened
    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click
        LoadStrFlag = True
    End Sub


    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub MsgBox2(ByVal str As String)
        WriteMsgStr(str)
    End Sub

    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    Private Sub WriteMsgStr(ByVal str As String)

        If MsgStrOprMutx Is Nothing Then
            MsgStrOprMutx = New System.Threading.AutoResetEvent(True)
        End If


        MsgStrOprMutx.WaitOne()

        MsgboxstrQueue.Enqueue(str)

        While WindowsFlag = WindowsStatusEnum.Closeing
            Threading.Thread.Sleep(1)
        End While

        If WindowsFlag = WindowsStatusEnum.Closed Then
            '启动
            WindowsFlag = WindowsStatusEnum.Opening
            Me.Show()
        End If

        'MsgBox("6")
        'If MsgStrOprMutx IsNot Nothing Then
        '    MsgBox("有1")
        'End If

        MsgStrOprMutx.Set()

    End Sub

    Private Function ReadMsgStr() As String
        MsgStrOprMutx.WaitOne()

        Try
            ReadMsgStr = MsgboxstrQueue.Dequeue()
        Catch ex As Exception
            ReadMsgStr = ""
            WindowsFlag = WindowsStatusEnum.Closeing
        End Try

        MsgStrOprMutx.Set()
    End Function

    '********************** RefreshTimer相关 ***************************
    Private Sub RefreshTimer_Start()
        Me.RefreshTimer.Enabled = True
        Me.RefreshTimer.Interval = 10
        Me.RefreshTimer.Start()
    End Sub

    Private Sub RefreshTimer_Stop()
        Me.RefreshTimer.Stop()
    End Sub


    Private Sub RefreshTimer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles RefreshTimer.Tick
        RefreshTimer_Stop()

        If LoadStrFlag = True Then
            LoadStrFlag = False

            Dim str As String = ReadMsgStr()
            If StrComp(str, "", CompareMethod.Text) <> 0 Then
                '有内容
                Me.Label1.Text = str
            Else
                '无内容
                RefreshTimerLoopFlag = False
                Me.Close()
            End If

        End If

        If RefreshTimerLoopFlag = True Then
            RefreshTimer_Start()
        End If
    End Sub




    
End Class