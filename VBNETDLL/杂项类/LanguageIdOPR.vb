Public Class LanguageIdOPR
    Implements IDisposable

    Public Structure BaseStr
        Public CHS As String
        Public ENS As String
    End Structure

    Public Enum LanguID
        Chinese '中文
        English '英文
        End_Nothing
    End Enum

    Private LID As LanguID

    Private LanguageString() As BaseStr = Nothing


    Public Sub New()
        UpdateLID()
    End Sub

    Public Sub New(ByVal ls() As BaseStr)
        UpdateLID()
        LanguageString = ls
    End Sub

    Public Sub UpdateLanguageID()
        UpdateLID()
    End Sub

    Public Sub SetLanguageID(ByVal nlid As LanguID)
        LID = nlid
    End Sub

    Public Function OutLanguageID() As LanguID
        OutLanguageID = LID
    End Function

    Public Function GetString(ByVal sintex As UInteger) As String
        GetString = ""
        Try
            If LanguageString IsNot Nothing Then
                If LID = LanguID.Chinese Then
                    GetString = LanguageString(sintex).CHS
                ElseIf LID = LanguID.English Then
                    GetString = LanguageString(sintex).ENS
                Else

                End If
            End If
        Catch ex As Exception
        End Try
    End Function











    Private Sub UpdateLID()
        '获取当前系统的语言ID
        Dim cultureInfo As System.Globalization.CultureInfo = System.Globalization.CultureInfo.CurrentCulture
        'Dim languageID As String = cultureInfo.Name 'zh-CN 或 en-US
        Dim languageISOCode As String = cultureInfo.TwoLetterISOLanguageName 'zh 或 en

        Select Case languageISOCode
            Case "en"
                LID = LanguID.English
            Case "zh"
                LID = LanguID.Chinese
            Case Else
                LID = LanguID.English
        End Select
    End Sub

    Private Sub SelfReset()
        LanguageString = Nothing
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
