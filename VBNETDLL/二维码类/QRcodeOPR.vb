Public Class QRcodeOPR
    Implements IDisposable

    ''' <summary>
    ''' QR码图片识别
    ''' </summary>
    ''' <param name="picffn">图片全文件名</param>
    ''' <returns>""表示识别失败 非空:表示识别成功</returns>
    ''' <remarks></remarks>
    Public Function Decoder(ByVal picffn As String) As String
        Try
            '识别二维码
            Dim pic As System.Drawing.Image = System.Drawing.Image.FromFile(picffn) '从文件加载图片
            Dim sb As ThoughtWorks.QRCode.Codec.QRCodeDecoder = New ThoughtWorks.QRCode.Codec.QRCodeDecoder()
            Decoder = sb.decode(New ThoughtWorks.QRCode.Codec.Data.QRCodeBitmapImage(pic), System.Text.Encoding.UTF8)
        Catch ex As Exception
            Decoder = ""
        End Try
    End Function


    ''' <summary>
    ''' QR码识别
    ''' </summary>
    ''' <param name="pic">图片</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function Decoder(ByVal pic As System.Drawing.Image) As String
        Try
            '识别二维码
            Dim sb As ThoughtWorks.QRCode.Codec.QRCodeDecoder = New ThoughtWorks.QRCode.Codec.QRCodeDecoder()
            Decoder = sb.decode(New ThoughtWorks.QRCode.Codec.Data.QRCodeBitmapImage(pic), System.Text.Encoding.UTF8)
        Catch ex As Exception
            Decoder = ""
        End Try
    End Function

    ''' <summary>
    ''' QR编码生图片文件
    ''' </summary>
    ''' <param name="text">待编码字符串</param>
    ''' <param name="picffn">生成图片的全文件名</param>
    ''' <returns>True:成功 False：失败</returns>
    ''' <remarks></remarks>
    Public Function Encoder(ByVal text As String, ByVal picffn As String) As Boolean
        Try
            Dim exformat As System.Drawing.Imaging.ImageFormat = Nothing
            Dim exname As String = LCase(System.IO.Path.GetExtension(picffn))
            If StrComp(exname, ".png", CompareMethod.Text) = 0 Then
                exformat = System.Drawing.Imaging.ImageFormat.Png
            ElseIf StrComp(exname, ".bmp", CompareMethod.Text) = 0 Then
                exformat = System.Drawing.Imaging.ImageFormat.Bmp
            ElseIf StrComp(exname, ".jpg", CompareMethod.Text) = 0 Then
                exformat = System.Drawing.Imaging.ImageFormat.Jpeg
            Else
                Encoder = False
                Exit Function
            End If

            Dim erweima = New ThoughtWorks.QRCode.Codec.QRCodeEncoder()

            '二维码每个小方格的宽度
            erweima.QRCodeScale = 3 '大小(每个小方格的宽度)(值越大生成的二维码图片像素越高)
            '二维码版本号
            erweima.QRCodeVersion = 0 '版本  5
            '错误效验、错误更正(有4个等级)
            erweima.QRCodeErrorCorrect = ThoughtWorks.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.H 'H水平 30% 的字码可被修正
            '二维码编码方式
            erweima.QRCodeEncodeMode = ThoughtWorks.QRCode.Codec.QRCodeEncoder.ENCODE_MODE.BYTE
            '二维码背景颜色
            erweima.QRCodeBackgroundColor = System.Drawing.Color.White
            '二维码前景色
            erweima.QRCodeForegroundColor = System.Drawing.Color.Black

            Dim pic As System.Drawing.Image = erweima.Encode(text, System.Text.Encoding.UTF8)
            pic.Save(picffn, exformat)
            Encoder = True
        Catch ex As Exception
            Encoder = False
        End Try
    End Function


    ''' <summary>
    ''' QR编码
    ''' </summary>
    ''' <param name="text">待编码字符串</param>
    ''' <param name="pic">生成的目标对象</param>
    ''' <returns>True:成功 False：失败</returns>
    ''' <remarks></remarks>
    Public Function Encoder(ByVal text As String, ByRef pic As System.Drawing.Image) As Boolean
        Try
            Dim erweima = New ThoughtWorks.QRCode.Codec.QRCodeEncoder()

            '二维码每个小方格的宽度
            erweima.QRCodeScale = 3 '大小(每个小方格的宽度)
            '二维码版本号
            erweima.QRCodeVersion = 0 '版本  5
            '错误效验、错误更正(有4个等级)
            erweima.QRCodeErrorCorrect = ThoughtWorks.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.H 'H水平 30% 的字码可被修正
            '二维码编码方式
            erweima.QRCodeEncodeMode = ThoughtWorks.QRCode.Codec.QRCodeEncoder.ENCODE_MODE.BYTE
            '二维码背景颜色
            erweima.QRCodeBackgroundColor = System.Drawing.Color.White
            '二维码前景色
            erweima.QRCodeForegroundColor = System.Drawing.Color.Black

            pic = erweima.Encode(text, System.Text.Encoding.UTF8)
            Encoder = True
        Catch ex As Exception
            pic = Nothing
            Encoder = False
        End Try
    End Function






    Private Sub 模块复位()

    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                模块复位()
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
