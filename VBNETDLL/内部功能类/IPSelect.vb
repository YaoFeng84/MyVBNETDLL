Public Class IPSelect

    'Public Sub New()

    '    ' 此调用是设计器所必需的。
    '    InitializeComponent()

    '    ' 在 InitializeComponent() 调用之后添加任何初始化。

    'End Sub

    Public Event CloseEvent(ByVal ips As String)


    Private Sub IPSelect_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Timer1_Stop()
        RaiseEvent CloseEvent(Me.ComboBox1.Text)
    End Sub

    Private Sub IPSelect_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Text = "请选择本机IP"

        Dim addinfo As New InterIPMACClass
        Dim IPArray() As String = addinfo.获取本机IP地址串()
        addinfo.Dispose()

        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.Items.Clear()
        If IPArray IsNot Nothing Then
            If IPArray.Length > 0 Then
                For Each ips In IPArray
                    Me.ComboBox1.Items.Add(ips)
                Next
                Me.ComboBox1.SelectedIndex = 0
            End If
        End If
        

        Timer1_Start()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub



    '--------------- Timer1相关 --------------------
    Private Sub Timer1_Start()
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 500
        Me.Timer1.Start()
    End Sub

    Private Sub Timer1_Stop()
        Me.Timer1.Stop()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Timer1_Stop()

        Dim addinfo As New InterIPMACClass
        Dim IPArray() As String = addinfo.获取本机IP地址串()
        addinfo.Dispose()

        If IPArray IsNot Nothing Then
            If IPArray.Length > 0 Then
                Dim ComboIP() As String = Nothing
                If Me.ComboBox1.Items.Count > 0 Then
                    ReDim ComboIP(Me.ComboBox1.Items.Count - 1)
                    For n As Integer = 0 To ComboIP.Length - 1 Step 1
                        ComboIP(n) = Me.ComboBox1.Items(n).ToString
                    Next
                End If

                '有获取到IP
                If ComboIP IsNot Nothing Then
                    '原来有内容----判断个数一不一样
                    If IPArray.Length > ComboIP.Length Then
                        For n As Integer = 0 To (IPArray.Length - ComboIP.Length - 1) Step 1
                            Me.ComboBox1.Items.Add("")
                        Next
                    ElseIf IPArray.Length < ComboIP.Length Then
                        For n As Integer = 0 To (ComboIP.Length - IPArray.Length - 1) Step 1
                            Me.ComboBox1.Items.RemoveAt(0)
                        Next
                    End If
                    '
                    For n As Integer = 0 To IPArray.Length - 1 Step 1
                        Me.ComboBox1.Items(n) = IPArray(n)
                    Next
                Else
                    '原来无内容
                    For Each ips In IPArray
                        Me.ComboBox1.Items.Add(ips)
                    Next
                    'Me.ComboBox1.SelectedIndex = 0
                End If
            Else
                Me.ComboBox1.Items.Clear()
            End If
        Else
            Me.ComboBox1.Items.Clear()
        End If


        Timer1_Start()
    End Sub

End Class