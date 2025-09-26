Imports System.Linq
Imports System.Xml.Linq

Public Class XmlParaOPR
    Implements IDisposable

    ' 假设你的XML结构如下：  
    '<Parameters>
    '  <Parameter1>
    '     <Parameter Name = "Param1" Value="OldValue1" />  
    '     <Parameter Name = "Param2" Value="OldValue2" />  
    '     ...  
    '  </Parameter1>  
    '  <Parameter2>
    '     <Parameter Name = "Param1" Value="OldValue1" />  
    '     <Parameter Name = "Param2" Value="OldValue2" />  
    '     ...  
    '  </Parameter2>  
    '   ...
    '</Parameters> 

    Private ReadOnly RootName As String = "Parameters"
    Private ReadOnly ElementName As String = "Parameter" '元素名
    Private ReadOnly KeyName As String = "Name" '键名名
    Private ReadOnly ValueName As String = "Value" '键值名
    '
    Private ReadOnly EncodeStr As String = "UTF-8" '"GB2312"'请注意，Encoding.GetEncoding("GB2312")用于获取GB2312编码。如果系统上没有安装GB2312编码，这可能会抛出异常。

    ''' <summary>
    ''' 实例化
    ''' </summary>
    ''' <param name="encodeinf">保存所使用的编码（UTF-8、GB2312等）</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal encodeinf As String)
        EncodeStr = encodeinf
    End Sub

    Public Sub New()

    End Sub

    ''' <summary>
    ''' 从XML文件中读取所有段名
    ''' </summary>
    ''' <param name="ffn">xml文件全文件名</param>
    ''' <returns>Nothing:没有段名   其他:段名数组</returns>
    Public Function ReadElementFromXml(ByVal ffn As String) As String()

        Try
            ' 加载 XML 文件
            Dim xDoc As XDocument = XDocument.Load(ffn)

            ' 获取所有直接子元素（如 <Parameter1>, <Parameter2>）
            Dim parameterSections = From element In xDoc.Root.Elements()
                                    Select element.Name.LocalName

            ' 转换为字符串数组
            Return parameterSections.ToArray()
        Catch ex As Exception

        End Try

        Return Nothing

    End Function

    ''' <summary>
    ''' 从XML文件中读取指定段名下的所有参数名
    ''' </summary>
    ''' <param name="ffn">xml文件全文件名</param>
    ''' <param name="secname">指定段名</param>
    ''' <returns>Nothing:没有参数名   其他:参数名数组</returns>
    Public Function ReadElementFromXml(ByVal ffn As String, ByVal secname As String) As String()
        Dim rootElement As System.Xml.Linq.XElement = Nothing

        ' 加载整个XML文档作为一个XElement
        Try
            rootElement = System.Xml.Linq.XElement.Load(ffn) '根元素
        Catch ex As Exception
            '文件不存在、或 空白文件
            Return Nothing
        End Try

        '在根元素内 查找secname元素  
        Dim parameters2Element = rootElement.Element(secname)

        If parameters2Element Is Nothing Then
            '找不到指定的段名
            Return Nothing
        End If

        Dim arraylist As New ArrayList
        arraylist.Clear()

        For Each el As XElement In parameters2Element.Elements(ElementName)
            If el IsNot Nothing Then
                arraylist.Add(el.Attribute(KeyName).Value)
            End If
        Next

        If arraylist.Count > 0 Then
            Dim restr(arraylist.Count - 1) As String
            For ni As Integer = 0 To arraylist.Count - 1 Step 1
                restr(ni) = arraylist(ni)
            Next
            Return restr
        End If

        Return Nothing
    End Function

    ''' <summary>
    ''' 从XML文件中读取指定段名、指定参数名的参数值
    ''' </summary>
    ''' <param name="ffn">xml文件全文件名</param>
    ''' <param name="secname">指定段名</param>
    ''' <param name="pname">指定的参数名</param>
    ''' <returns>Nothing:参数名不存在   其他:参数值数组</returns>
    Public Function ReadElementFromXml(ByVal ffn As String, ByVal secname As String, ByVal pname As String) As String()

        Dim rootElement As System.Xml.Linq.XElement = Nothing

        ' 加载整个XML文档作为一个XElement
        Try
            rootElement = System.Xml.Linq.XElement.Load(ffn) '根元素
        Catch ex As Exception
            '文件不存在、或 空白文件
            Return Nothing
        End Try

        '在根元素内 查找secname元素  
        Dim parameters2Element = rootElement.Element(secname)

        If parameters2Element Is Nothing Then
            '找不到指定的段名
            Return Nothing
        End If

        ' 如果找到了<Parameters2>元素，则继续查找Name为P2的<Parameter>元素  
        'Dim paramValue = (From el In parameters2Element.Elements(ElementName)
        '                  Where el.Attribute(KeyName)?.Value = pname
        '                  Select el.Attribute(ValueName)?.Value).FirstOrDefault()

        For Each el As XElement In parameters2Element.Elements(ElementName)
            If el IsNot Nothing Then
                If el.Attribute(KeyName).Value.Equals(pname) = True Then

                    Dim arraylist As New ArrayList
                    arraylist.Clear()

                    Dim ni As Integer = 0
                    Try
                        While el.Attribute(ValueName & ni.ToString) IsNot Nothing
                            arraylist.Add(el.Attribute(ValueName & ni.ToString).Value)
                            ni += 1
                        End While
                    Catch ex As Exception
                    End Try

                    If arraylist.Count <= 0 Then
                        Return Nothing
                    End If

                    Dim strarr(arraylist.Count - 1) As String
                    ni = 0
                    For Each ite In arraylist
                        strarr(ni) = arraylist(ni)
                        ni += 1
                    Next
                    Return strarr

                End If
            End If
        Next



        Return Nothing
    End Function

    ''' <summary>
    ''' 将参数值写到XML文件中指定段名、指定参数名下
    ''' </summary>
    ''' <param name="secname">指定段名</param>
    ''' <param name="pname">指定参数名</param>
    ''' <param name="pvalue">参数值</param>
    ''' <param name="ffn">xml文件全文件名</param>
    ''' <returns>True:写成功 False:写失败</returns>
    Public Function WriteElementToXml(ByVal secname As String, ByVal pname As String, ByVal pvalue() As String, ByVal ffn As String) As Boolean
        Dim xDoc As XDocument = Nothing


        If pvalue Is Nothing Then
            Return False
        End If

        '判断路径及文件
        If System.IO.File.Exists(ffn) = False Then
            '文件不存在
            If System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(ffn)) = False Then
                '路径不存在
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ffn))
            End If
        End If


        Try
            xDoc = XDocument.Load(ffn)
        Catch ex As Exception
            '无根元素
        End Try


        Try
            If xDoc Is Nothing Then
                '缺少根元素--->空白文件

                ' 创建根元素
                Dim rootElement As New System.Xml.Linq.XElement(RootName)

                ' 创建节（Section）元素
                Dim sectionElement As New System.Xml.Linq.XElement(secname)

                ' 创建键值对元素，并添加属性
                Dim keyValueElement As New System.Xml.Linq.XElement(ElementName)
                keyValueElement.Add(New System.Xml.Linq.XAttribute(KeyName, pname))
                Dim ni As UInteger = 0
                For Each pva In pvalue

                    If StrComp(pva, "", CompareMethod.Text) = 0 Then
                        pva = "" '如果为空，需要在此执行下这个语句，才行，不然下一行语句就会出问题！！
                    End If

                    keyValueElement.Add(New System.Xml.Linq.XAttribute(ValueName & ni.ToString, pva))
                    ni += 1
                Next

                ' 将键值对元素添加到节（Section）元素
                sectionElement.Add(keyValueElement)

                ' 将节（Section）元素添加到根元素
                rootElement.Add(sectionElement)

                ' 创建 XDocument 并传入根元素
                xDoc = New System.Xml.Linq.XDocument(rootElement)

            Else
                '寻找段元素
                Dim secElemet = xDoc.Root.Element(secname) '获取根元素下的段元素

                If secElemet Is Nothing Then
                    '根元素下缺少指定的段元素--->添加一个段元素
                    Dim rootElement = xDoc.Root


                    ' 1. 创建键值对元素（最内层）
                    Dim keyValueElement As New XElement(ElementName)

                    ' 2. 添加键名属性（KeyName）
                    keyValueElement.Add(New System.Xml.Linq.XAttribute(KeyName, pname))
                    ' 3. 添加键值属性（ValueName）
                    Dim ni As UInteger = 0
                    For Each pva In pvalue

                        If StrComp(pva, "", CompareMethod.Text) = 0 Then
                            pva = "" '如果为空，需要在此执行下这个语句，才行，不然下一行语句就会出问题！！
                        End If

                        keyValueElement.Add(New System.Xml.Linq.XAttribute(ValueName & ni.ToString, pva))
                        ni += 1
                    Next

                    ' 4. 创建节（Section）元素，并包含键值对元素
                    Dim newParamElement As New XElement(secname, keyValueElement)

                    rootElement.Add(newParamElement) '添加到根元素中
                Else
                    '找到指定的段元素
                    ' 查找指定段元素下，是否有指定名称的元素

                    Dim paramElement As XElement = Nothing
                    For Each el As XElement In secElemet.Descendants(ElementName)
                        If el IsNot Nothing Then
                            If el.Attribute(KeyName).Value.Equals(pname) = True Then
                                paramElement = el
                                Exit For
                            End If
                        End If
                    Next

                    ' 如果找到了指定名称的元素，则修改其Value属性的值  
                    If paramElement IsNot Nothing Then
                        '修改其Value属性的值------此处不使用修改，因为如果原来元素多，新写入的少，那么多出来的部分就无法删除。故采用直接删除

                        'Dim ni As Integer = 0
                        'For Each pvs In pvalue
                        '    Dim attr = paramElement.Attribute(ValueName & ni.ToString)
                        '    If attr IsNot Nothing Then
                        '        attr.SetValue(pvalue(ni))
                        '    Else
                        '        paramElement.Add(New System.Xml.Linq.XAttribute(ValueName & ni.ToString, pvalue(ni))) ''''''''''''''''''''''''''''''''''''
                        '    End If
                        '    ni += 1
                        'Next

                        paramElement.Remove()

                    End If


                    ' 1. 创建 XML 元素（ElementName）
                    Dim newParamElement As New XElement(ElementName)

                    ' 2. 添加键名属性（KeyName）
                    newParamElement.Add(New System.Xml.Linq.XAttribute(KeyName, pname))

                    ' 3. 添加键值属性（ValueName）
                    Dim ni As UInteger = 0
                    For Each pva In pvalue

                        If StrComp(pva, "", CompareMethod.Text) = 0 Then
                            pva = "" '如果为空，需要在此执行下这个语句，才行，不然下一行语句就会出问题！！
                        End If

                        newParamElement.Add(New System.Xml.Linq.XAttribute(ValueName & ni.ToString, pva))
                        ni += 1
                    Next

                    secElemet.Add(newParamElement) '添加到段元素中

                End If

            End If
        Catch ex As Exception
            Return False
        End Try





        ' 保存修改后的XML文档  
        'Try
        '    xDoc.Save(ffn)'这个默认的好像是UTF-8
        'Catch ex As Exception
        'End Try


        ' 配置XmlWriterSettings以使用指定的EncodeStr编码  
        Try
            Dim settings As New System.Xml.XmlWriterSettings()
            settings.Encoding = System.Text.Encoding.GetEncoding(EncodeStr)
            settings.Indent = True ' 可选：设置缩进以美化输出  
            ' 使用XmlWriter将XDocument保存到文件，并指定编码  
            Using writer As System.Xml.XmlWriter = System.Xml.XmlWriter.Create(ffn, settings)
                xDoc.Save(writer)
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try

        'Return True
    End Function

    ''' <summary>
    ''' 从XML文件中删除指定段名、指定参数名的值
    ''' </summary>
    ''' <param name="secname">指定段名</param>
    ''' <param name="pname">指定参数名</param>
    ''' <param name="ffn">xml全文件名</param>
    Public Sub DeleteElementFromXml(ByVal secname As String, ByVal pname As String, ByVal ffn As String)
        Dim xDoc As XDocument = Nothing

        Try
            xDoc = XDocument.Load(ffn)
        Catch ex As Exception
        End Try

        If xDoc IsNot Nothing Then
            '判断是否有段元素
            Dim secElement = xDoc.Root.Element(secname)

            If secElement IsNot Nothing Then
                '在段元素中查找指定Name的元素  
                'Dim paramElementToDelete  = (From el In secElement.Descendants(ElementName)
                '                            Where el.Attribute(KeyName)?.Value = pname
                '                            Select el).FirstOrDefault()

                Dim paramElementToDelete As XElement = Nothing
                For Each el As XElement In secElement.Descendants(ElementName)
                    If el IsNot Nothing Then
                        If el.Attribute(KeyName).Value.Equals(pname) = True Then
                            paramElementToDelete = el
                            Exit For
                        End If
                    End If
                Next

                ' 如果找到了元素，则删除它  
                If paramElementToDelete IsNot Nothing Then
                    paramElementToDelete.Remove()
                    ' 保存修改后的XML文档  
                    'xDoc.Save(ffn)’这个默认的好像是UTF-8编码

                    ' 配置XmlWriterSettings以使用指定的EncodeStr编码  
                    Try
                        Dim settings As New System.Xml.XmlWriterSettings()
                        settings.Encoding = System.Text.Encoding.GetEncoding(EncodeStr)
                        settings.Indent = True ' 可选：设置缩进以美化输出  
                        ' 使用XmlWriter将XDocument保存到文件，并指定编码  
                        Using writer As System.Xml.XmlWriter = System.Xml.XmlWriter.Create(ffn, settings)
                            xDoc.Save(writer)
                        End Using
                    Catch ex As Exception
                    End Try


                End If
            End If
        End If
    End Sub

    ''' <summary>
    ''' 从XML文件中删除指定段名的所有参数
    ''' </summary>
    ''' <param name="secname">指定段名</param>
    ''' <param name="ffn">xml全文件名</param>
    Public Sub DeleteElementFromXml(ByVal secname As String, ByVal ffn As String)
        Dim xDoc As XDocument = Nothing

        Try
            xDoc = XDocument.Load(ffn)
        Catch ex As Exception
        End Try

        If xDoc IsNot Nothing Then
            '判断是否有段元素
            Dim secElement = xDoc.Root.Element(secname)
            If secElement IsNot Nothing Then
                '有段元素
                secElement.Remove()
                '保存修改后的XML文档
                'xDoc.Save(ffn) '这个默认的好像是UTF-8编码

                ' 配置XmlWriterSettings以使用指定的EncodeStr编码  
                Try
                    Dim settings As New System.Xml.XmlWriterSettings()
                    settings.Encoding = System.Text.Encoding.GetEncoding(EncodeStr)
                    settings.Indent = True ' 可选：设置缩进以美化输出  
                    ' 使用XmlWriter将XDocument保存到文件，并指定编码  
                    Using writer As System.Xml.XmlWriter = System.Xml.XmlWriter.Create(ffn, settings)
                        xDoc.Save(writer)
                    End Using
                Catch ex As Exception
                End Try


            End If
        End If
    End Sub





    Private Sub SelfReset()

    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
            End If
            SelfReset()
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
