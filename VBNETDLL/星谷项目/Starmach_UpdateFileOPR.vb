Public Class Starmach_UpdateFileOPR
    Implements IDisposable

    Public Structure FileStructureType
        Dim FFN As String
        Dim ProNumStr As String
        Dim ModuleStr As String
        Dim VersionStr As String
        Dim FileTypeStr As String
        Dim FileTypeCodeStr As String
        Dim FileSizeStr As String
    End Structure

    Private LanguageModule As MyDll.LanguageIdOPR = Nothing
    Private ReadOnly UIString() As MyDll.LanguageIdOPR.BaseStr = {
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "Boot文件", .ENS = "Boot file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "App文件", .ENS = "App file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "SPI字库文件", .ENS = "SPI Font file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "Nor Flash字库文件", .ENS = "Nor Flash font file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "机芯测试文件", .ENS = "Movement testing file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "SPI-CDROM文件", .ENS = "SPI-CDROM file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "EXE文件", .ENS = "EXE file"},
        New MyDll.LanguageIdOPR.BaseStr With {.CHS = "未知", .ENS = "Unknow"}
    }
    Private Enum LII
        Boot文件
        App文件
        SPI字库文件
        Nor_Flash字库文件
        机芯测试文件
        SPI_CDROM文件
        EXE文件
        未知
        End_Nothing
    End Enum

    Public Sub New()
        LanguageModule_Init()
    End Sub

    Public Function CheckAndGetInfo(ByVal ffn As String) As FileStructureType
        CheckAndGetInfo = Nothing
        If System.IO.File.Exists(ffn) = True Then
            '文件存在
            Dim fd(47) As Byte
            Dim fileobj As New FileOPR
            Dim frn As Integer = fileobj.GetFileData(ffn, fd, fd.Length)
            fileobj.Dispose()
            If frn = fd.Length Then
                '读到的字节数一样
                '计算校验码
                Dim addv As Integer = 0
                For dn As Integer = 0 To 45 Step 1
                    addv += fd(dn)
                Next
                Dim checksum As Integer = fd(47) * 256 + fd(46)
                If addv = checksum Then
                    '校验码一致
                    Dim otherobj As New OtherFUN
                    Dim fst As FileStructureType = Nothing

                    '
                    fst.FFN = ffn

                    '项目号信息
                    fst.ProNumStr = otherobj.ByteToString_936(fd, 32, 4)

                    '文件类型信息
                    fst.FileTypeCodeStr = fd(36).ToString
                    fst.FileTypeStr = "" ' LanguageModule.GetString(LII.未知)
                    Select Case fd(36)
                        Case 0
                            fst.FileTypeStr = LanguageModule.GetString(LII.Boot文件)
                        Case 1
                            fst.FileTypeStr = LanguageModule.GetString(LII.App文件)
                        Case 2
                            fst.FileTypeStr = LanguageModule.GetString(LII.SPI字库文件)
                        Case 3
                            fst.FileTypeStr = LanguageModule.GetString(LII.Nor_Flash字库文件)
                        Case 4
                            fst.FileTypeStr = LanguageModule.GetString(LII.机芯测试文件)
                        Case 5
                            fst.FileTypeStr = LanguageModule.GetString(LII.SPI_CDROM文件)
                        Case 6
                            fst.FileTypeStr = LanguageModule.GetString(LII.EXE文件)
                        Case Else
                            fst.FileTypeStr = "" 'LanguageModule.GetString(LII.未知)
                    End Select

                    '文件型号 和 文件版本号 信息
                    fst.ModuleStr = "" 'LanguageModule.GetString(LII.未知)
                    fst.VersionStr = "" 'LanguageModule.GetString(LII.未知)
                    Dim msn As Integer = 16 '型号起始号
                    Dim men As Integer = -1 '型号结束号
                    Dim vsn As Integer = -1 '版本起始号
                    Dim ven As Integer = -1 '版本结束号
                    For fn As Integer = msn To 31 Step 1
                        If fd(fn) = 0 Then
                            If men = -1 Then
                                '型号结束号
                                men = fn
                            ElseIf vsn <> -1 And ven = -1 Then
                                '版本结束号
                                ven = fn
                            End If
                        Else
                            If men <> -1 And vsn = -1 Then
                                vsn = fn
                            End If
                        End If
                    Next
                    If men <> -1 And men <> msn Then
                        '有型号
                        fst.ModuleStr = otherobj.ByteToString_936(fd, msn, men - msn)
                    End If
                    If vsn <> -1 Then
                        '有版本号
                        If ven = -1 Then
                            ven = 31
                        End If
                        fst.VersionStr = otherobj.ByteToString_936(fd, vsn, ven - vsn)
                    End If

                    '文件大小
                    Dim fsv As Integer = 0
                    For n As Integer = 0 To 3 Step 1
                        fsv *= 256
                        fsv += fd(45 - n)
                    Next
                    fst.FileSizeStr = (fsv + 48).ToString

                    otherobj.Dispose()
                    CheckAndGetInfo = fst
                End If
            End If
        End If
    End Function




    '************** LanguageModule相关 *************************
    Private Sub LanguageModule_Init()
        LanguageModule_Dispose()
        LanguageModule = New MyDll.LanguageIdOPR(UIString)
    End Sub

    Private Sub LanguageModule_Dispose()
        If LanguageModule IsNot Nothing Then
            LanguageModule.Dispose()
        End If
        LanguageModule = Nothing
    End Sub


    Private Sub SelfReset()
        LanguageModule_Dispose()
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
