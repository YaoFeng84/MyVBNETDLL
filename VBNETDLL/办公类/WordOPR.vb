Public Class WordOPR
    Implements IDisposable
    '注意，需要将Microsoft.Office.Interop.Word.dll复制到项目


    Private Word文档 As Microsoft.Office.Interop.Word.Application = Nothing


    ''' <summary>
    ''' 全文档替换
    ''' </summary>
    ''' <param name="ffn">文档文件名</param>
    ''' <param name="findstr">待替换字符串</param>
    ''' <param name="repstr">替换字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function FullReplace(ByVal ffn As String, ByVal findstr As String, ByVal repstr As String) As Boolean

        Dim AppDoc As New Microsoft.Office.Interop.Word.Application
        'Dim Docu As Microsoft.Office.Interop.Word.Document

        AppDoc.Visible = False
        AppDoc.Documents.Open(ffn)

        Dim matchCase As Object = True
        Dim matchWholeWord As Object = True
        Dim matchWildCards As Object = False
        Dim matchSoundsLike As Object = False
        Dim matchAllWordForms As Object = False
        Dim forward As Object = True
        Dim format As Object = False
        Dim matchKashida As Object = False
        Dim matchDiacritics As Object = False
        Dim matchAlefHamza As Object = False
        Dim matchControl As Object = False
        Dim read_only As Object = False
        Dim visible As Object = True
        Dim replace As Object = 2
        Dim wrap As Object = 1

        FullReplace = AppDoc.Selection.Find.Execute(findstr, matchCase, matchWholeWord, matchWildCards, matchSoundsLike, matchAllWordForms, forward, wrap, format, repstr, replace, matchKashida, matchDiacritics, matchAlefHamza, matchControl)

        AppDoc.Documents.Close(SaveChanges:=True)
        AppDoc.Quit()

    End Function


    ''' <summary>
    ''' 连续多次替换操作，首次及后续都是用该接口，替换结束后，需要调用FullReplace_Close进行关闭
    ''' </summary>
    ''' <param name="ffn">文档文件名</param>
    ''' <param name="findstr">待替换字符串</param>
    ''' <param name="repstr">替换字符串</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function FullReplace_GoOn(ByVal ffn As String, ByVal findstr As String, ByVal repstr As String) As Boolean

        'Dim AppDoc As New Microsoft.Office.Interop.Word.Application
        'Dim Docu As Microsoft.Office.Interop.Word.Document

        If Word文档 Is Nothing Then
            Word文档 = New Microsoft.Office.Interop.Word.Application
            Word文档.Visible = False
            Word文档.Documents.Open(ffn)
        End If

        'Dim Selection As Microsoft.Office.Interop.Word.Selection = Nothing
        'Selection.HomeKey()
        'Selection.WholeStory()
        'Selection.Find.ClearFormatting()
        'With Selection.Find
        '    .Text = findstr
        '    .Forward = True
        '    .MatchCase = False
        '    .Format = False
        '    .MatchWholeWord = False
        '    .MatchByte = False
        '    .MatchAllWordForms = False
        '    .MatchFuzzy = False
        '    .MatchSoundsLike = False
        '    .MatchWildcards = False
        'End With
        'Selection.Find.Execute()



        Dim matchCase As Object = True
        Dim matchWholeWord As Object = True
        Dim matchWildCards As Object = False
        Dim matchSoundsLike As Object = False
        Dim matchAllWordForms As Object = False
        Dim forward As Object = True
        Dim format As Object = False
        Dim matchKashida As Object = False
        Dim matchDiacritics As Object = False
        Dim matchAlefHamza As Object = False
        Dim matchControl As Object = False
        Dim read_only As Object = False
        Dim visible As Object = True
        Dim replace As Object = 2
        Dim wrap As Object = 1

        FullReplace_GoOn = Word文档.Selection.Find.Execute(findstr, matchCase, matchWholeWord, matchWildCards, matchSoundsLike, matchAllWordForms, forward, wrap, format, repstr, replace, matchKashida, matchDiacritics, matchAlefHamza, matchControl)
    End Function


    ''' <summary>
    ''' 连续多次替换操作结束后的关闭函数
    ''' </summary>
    ''' <param name="saveflag">True:保存并关闭 False:不保存关闭</param>
    ''' <remarks></remarks>
    Public Sub FullReplace_Close(ByVal saveflag As Boolean)

        Try
            Word文档.Documents.Close(SaveChanges:=saveflag)
        Catch ex As Exception
        End Try

        Try
            Word文档.Quit()
        Catch ex As Exception
        End Try

        Word文档 = Nothing

    End Sub







#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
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
