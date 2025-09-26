Public Class JsonOPR
    Implements IDisposable

    '------------------------- 说明 --------------------------------------
    '需要依赖Newtonsoft.Json.dll

    ''' <summary>
    ''' 根据输入的结构数据，生成Json字符串
    ''' </summary>
    ''' <param name="obj">结构数据</param>
    ''' <returns>返回空，则生成失败</returns>
    ''' <remarks></remarks>
    Public Function Encoder(ByVal obj As Object) As String
        Dim result As String = ""
        Try
            result = Newtonsoft.Json.JsonConvert.SerializeObject(obj)
        Catch ex As Exception
            result = ""
        End Try
        Encoder = result
    End Function

    ''' <summary>
    ''' 根据输入的Json字符串，生成结构数据
    ''' </summary>
    ''' <param name="jsonstr">Json格式字符串</param>
    ''' <returns>Nothing表示生成失败</returns>
    ''' <remarks></remarks>
    Public Function Decoder(ByVal jsonstr As String) As Object
        Dim result As Object = Nothing
        Try
            result = CType(Newtonsoft.Json.JsonConvert.DeserializeObject(jsonstr), Newtonsoft.Json.Linq.JObject)
        Catch ex As Exception
            result = Nothing
        End Try
        Decoder = result
    End Function



    '----------------------- 使用备注1 ----------------------------
    '1 定义JSON字符串
    'Dim empData As String = "{'name':'Tom','user_id':16394,'groupsname':'HardW,orkTeam'}"
    ''2 JSON字符串转化成JSON对象
    'Dim jsonResult As Newtonsoft.Json.Linq.JObject = Newtonsoft.Json.Linq.JObject.Parse(empData)
    ''3 根据key值获得value值
    'Dim objectStr As String = jsonResult.Item("groupsname").ToString
    'MsgBox(objectStr)

    '----------------------- 使用备注2 ----------------------------
    '1 定义学生结构
    'Private Structure Student
    '    Dim stuName As String
    '    Dim stuAge As Integer
    '    Dim stuSex As String
    'End Structure
    ''2 赋值
    'Dim stu1 As Student
    'Dim stu2 As Student
    'Dim stu3 As Student
    'stu1.stuName = "lucy"
    'stu1.stuAge = 10
    'stu1.stuSex = "female"
    'stu2.stuName = "lily"
    'stu2.stuAge = 12
    'stu2.stuSex = "female"
    'stu3.stuName = "Tom"
    'stu3.stuAge = 14
    'stu3.stuSex = "male"
    ''3 定义List并填值
    'Dim stuList As List(Of Student) = New List(Of Student)
    'stuList.Add(stu1)
    'stuList.Add(stu2)
    'stuList.Add(stu3)
    ''4 序列化JSON对象数组为JSON字符串
    'Dim emp As String = JsonConvert.SerializeObject(stuList)
    'MsgBox(emp)

    '----------------------- 使用备注3 ----------------------------
    'Dim s As String = "{ 'width': '200', 'frame': 'false', height: 130 ,bodyStyle:'background-color: #ffffcc;',buttonAlign:'right', items: [{ 'xtype': 'form', 'url': '/content.asp'},{ 'xtype': 'form2', 'url': '/content2.asp'}] }"
    'Dim p As Object = CType(JsonConvert.DeserializeObject(s), JObject)
    'Dim str As String = ""
    ''获取第一层共有几个值对
    'str = str & "p.count:" & p.count & vbCrLf
    ''获取第一层的items的KEY下面有几个值对
    'str = str & "p.(""items"").count:" & p("items").count & vbCrLf
    ''获取第一层的items的VALUE值
    'str = str & "p(""items"").toString:" & p("items").ToString & vbCrLf
    ''获取第一层的items下的数组的第一个用大括号括起来的那一串东西
    'str = str & "p(""items"").item(0).ToString:" & p("items").item(0).ToString & vbCrLf
    ''获取第一层的items下的数组的第一个用大括号括起来的那一串东西里面的名为url的KEY下面的值
    'str = str & "p(""items"").item(0)(""url"").ToString:" & p("items").item(0)("url").ToString & vbCrLf

    ''在第一层的items下的数组的第一个用大括号括起来的那一串东西里面添加一个值对
    'str = str & "p.Item(""items"").Item(0).Add(""ExtraItem"",""Extra Data Value""):" & vbCrLf
    'p.Item("items").Item(0).Add("ExtraItem", "Extra Data Value") '这一句才是真正的添加新的值对，上面那句是用来在界面上显示相关信息的，没多大用处
    ''再次获取第一层的items下的数组的第一个用大括号括起来的那一串东西，看看添加上了新的值对没有
    'str = str & "p(""items"").item(0).ToString:" & p("items").item(0).ToString & vbCrLf
    ''移除获取第一层的items下的数组的第一个用大括号括起来的那一串东西里面的名为url的值对
    'str = str & "p.Item(""items"").Item(0).remove(""url""):" & vbCrLf
    'p.item("items").item(0).remove("url") '这一句才是真正的移除值对，上面那句是用来在界面上显示相关信息的，没多大用处
    ''再次获取第一层的items下的数组的第一个用大括号括起来的那一串东西，看看移除的值对还在不在
    'str = str & "p(""items"").item(0).ToString:" & p("items").item(0).ToString & vbCrLf
    'MsgBox(str)


    '----------------------- 使用备注4 ----------------------------
    'Private Structure Person
    '    Dim Name As String
    '    Dim Age As Integer
    'End Structure
    'Dim jsonString As String = "{'Name':'John1','Age':31}"
    'Dim person As Person = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Person)(jsonString)
    'MsgBox("名字：" & person.Name & "   年龄：" & person.Age)

    Private Sub 自身复位()

    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                自身复位()
            End If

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
