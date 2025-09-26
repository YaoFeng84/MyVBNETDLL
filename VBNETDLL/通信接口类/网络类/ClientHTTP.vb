Public Class ClientHTTP
    Implements IDisposable

    '*****************公共事件申明*************************
    ''' <summary>
    ''' Get数据的响应事件
    ''' </summary>
    ''' <param name="reponsestr">响应数据(GDE:表示Get操作失败 其他值:响应值)</param>
    ''' <remarks></remarks>
    Public Event GetDataResponseEvent(ByVal reponsestr As String)

    '*****************内部变量申明************************
    Private Get操作_URL, Get操作_参数 As String
    Private Get操作标志 As Boolean = False 'False未操作 True:Get操作中
    Private Get数据线程 As System.Threading.Thread = Nothing   '建立一个Get数据的线程

    '*************************公共方法和函数***************************
    '实例化
    Public Sub New()
        Get操作标志 = False '未操作
    End Sub


    ''' <summary>
    ''' 用Get方法发送数据
    ''' </summary>
    ''' <param name="url">网址，如http://192.168.10.67:8081/</param>
    ''' <param name="data">参数</param>
    ''' <returns>True:表示启动OK False:表示启动失败(上个Get未完成)</returns>
    ''' <remarks></remarks>
    Public Function HTTP_GetData(ByVal url As String, ByVal data As String) As Boolean
        If Get操作标志 = True Then
            HTTP_GetData = False
            Exit Function
        End If

        Get操作_URL = url
        Get操作_参数 = data

        Get数据线程 = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf Get数据线程方法))
        Get数据线程.IsBackground = True
        Get数据线程.Start()
        Get操作标志 = True
        HTTP_GetData = True
    End Function


    ''' <summary>
    ''' 用Post方法发送数据
    ''' </summary>
    ''' <param name="url">网址，如http://192.168.10.67:8081/</param>
    ''' <param name="data">参数</param>
    ''' <returns>应答数据</returns>
    ''' <remarks></remarks>
    Public Function HTTP_PostData(ByVal url As String, ByVal data As String) As String

        'ServicePointManager.Expect100Continue = False
        Dim request As System.Net.HttpWebRequest = System.Net.WebRequest.Create(url)
        '//Post请求方式
        request.Method = "POST"

        '内容类型
        request.ContentType = "application/x-www-form-urlencoded"
        '将URL编码后的字符串转化为字节
        Dim encoding As New System.Text.UTF8Encoding()
        Dim bys As Byte() = encoding.GetBytes(data)
        '设置请求的 ContentLength 
        request.ContentLength = bys.Length
        '获得请 求流
        Dim newStream As System.IO.Stream = request.GetRequestStream()
        newStream.Write(bys, 0, bys.Length)
        newStream.Close()
        '获得响应流
        Dim sr As System.IO.StreamReader = New System.IO.StreamReader(request.GetResponse().GetResponseStream)
        Return sr.ReadToEnd
    End Function



    '****************************以下为内部方法****************************
    Private Sub Get数据线程方法()
        Get操作标志 = True
        Dim ResponseStr As String = "GDE" '表示GetDataError错误

        Dim request As System.Net.HttpWebRequest = System.Net.WebRequest.Create(Get操作_URL + "?" + Get操作_参数)
        request.Method = "GET" '使用方法
        '自新增加
        'request.Accept = "*/*"
        'request.AllowAutoRedirect = False '重定向功能
        'request.UserAgent = "http_requester/0.1" 'http标头值
        'request.Timeout = 60000 '超时毫秒数
        'request.Credentials = New Net.NetworkCredential("用戶名", "密碼") ''如果有需要，则发送凭证身份認證
        'request.KeepAlive = False
        '代理
        'Dim proxy As WebProxy = New WebProxy("代理服務器名", 端口號)‘’代理伺服器
        'request.Proxy = proxy
        'proxy.UseDefaultCredentials = True



        'Try
        '    Dim sr As System.IO.StreamReader = New System.IO.StreamReader(request.GetResponse().GetResponseStream)
        '    GetData = sr.ReadToEnd '获取到应答值
        '    Exit Function
        'Catch ex As Exception
        'End Try

        Dim webResponse As System.Net.HttpWebResponse = Nothing
        Dim resiveStream As System.IO.Stream = Nothing
        Dim read As System.IO.StreamReader = Nothing

        Try
            webResponse = request.GetResponse() '发送上面创建的，并等待响应
            resiveStream = webResponse.GetResponseStream()
            read = New System.IO.StreamReader(resiveStream, System.Text.Encoding.UTF8)
            ResponseStr = read.ReadToEnd()
        Catch ex As Exception
        End Try


        Try
            webResponse.Close()
            resiveStream.Close()
            read.Close()
        Catch ex As Exception
        End Try

        RaiseEvent GetDataResponseEvent(ResponseStr)
        Get操作标志 = False

        Get数据线程.Abort()
    End Sub


    Private Sub 自身复位()
        If Get数据线程 IsNot Nothing Then
            Get数据线程.Abort()
            Get数据线程 = Nothing
        End If
    End Sub



#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
            End If
            自身复位()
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
