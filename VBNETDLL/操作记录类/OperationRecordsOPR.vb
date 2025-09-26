Public Class OperationRecordsOPR
    Implements IDisposable

    '---------------------------------------------------------------------------------------------------------------------
    '                                               模块 说明
    ' 【1】、操作记录根路径下，会按每天生成一个文件夹，用年月日来作文件夹名。
    ' 【2】、文件夹下，会按0~23分别记录当天24小时，每个小时的操作情况。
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
    Private Const RecodeBufferMaxSize As UInteger = 10 * 1024 * 1024 '10M
    Private Const RecodeBufferStartSaveMaxSize As UInteger = 7 * 1024 * 1024 '7M超过指定量时写
    Private Const RecodeBufferStartSaveMaxSecond As UInteger = 10 '超过无刷新启动写
    Private Const RecodeExname As String = ".txt"
    '
    Private LogRecoderMuxte As System.Threading.AutoResetEvent = Nothing  '互斥变量申明
    Private RecodeBufferCtrl As MyDll.BufferOPR = Nothing
    Private RecodePath As String = "" '工作数据路径名 & "Log"
    Private RecodeFileObj As MyDll.FileOPR = Nothing
    Private RecodeOtherObj As MyDll.OtherFUN = Nothing
    '
    Private RecodeSaveFFN As String = ""
    Private RecodeSaveFlag As Boolean = False
    Private RecodeSaveSecCount As Integer = 0
    '秒周期处理线程
    Private SecondProcessThread As System.Threading.Thread = Nothing
    Private SecondLoopFlag As Boolean = False
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  系统函数
    '---------------------------------------------------------------------------------------------------------------------
    Public Sub New(ByVal RecodePathStr As String)
        '判断路径是否存在
        If System.IO.Directory.Exists(RecodePathStr) = False Then
            '路径不存在
            Try
                System.IO.Directory.CreateDirectory(RecodePathStr)
            Catch ex As Exception
                MsgBox("创建路径失败!!")
                Exit Sub
            End Try
        End If

        RecodePath = RecodePathStr

        LogRecoderMuxte = New System.Threading.AutoResetEvent(True) '互斥对象实例化
        RecodeBufferCtrl_Init()
        RecodeFileObj_Init()
        RecodeOtherObj_Init()

        '防止已存在的文件被覆盖写
        RecodeSaveFFN = ""
        Dim ffn As String = GenerFFN()
        If System.IO.File.Exists(ffn) = True Then
            RecodeSaveFFN = ffn
        End If
        '
        StartRecode()

        '
        SecondProcessThread_InitAndStart()
    End Sub


    
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  用户函数
    '---------------------------------------------------------------------------------------------------------------------
    ''' <summary>
    ''' 添加一条记录接口
    ''' </summary>
    ''' <param name="user">某人</param>
    ''' <param name="position">某处</param>
    ''' <param name="events">某事</param>
    ''' <returns>Trur:添加成功 False:添加失败</returns>
    ''' <remarks></remarks>
    Public Function AddRecode(ByVal user As String, ByVal position As String, ByVal events As String) As Boolean
        LogRecoderMuxte.WaitOne() '申请互斥
        AddRecode = False

        Dim recodestr As String = "【模块/记录者】:" & user & "  【方法/位置】:" & position & "  【事件】:" & events & "  【时间】:" & Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss") & vbCrLf & vbCrLf
        Dim recodedata() As Byte = RecodeOtherObj.StringToByte_936(recodestr)
        If RecodeBufferCtrl.BufferWrite(recodedata, recodedata.Length) = recodedata.Length Then
            AddRecode = True
        End If
        'RecodeSaveSecCount = 0

        LogRecoderMuxte.Set() '释放互斥
    End Function

    ''' <summary>
    ''' 马上保存记录
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SaveNow()
        SaveLog(RecodeBufferMaxSize)
    End Sub

    ''' <summary>
    ''' 导出记录
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub OutPutRecode()
        '导出记录
        LogRecoderMuxte.WaitOne() '申请互斥
        '保存
        SaveNow() '缓存数据马上保存到文件
        RecodeFileObj.DataSaveFile("", Nothing, 0, False) '关闭文件
        '压缩

        '导出

        LogRecoderMuxte.Set() '释放互斥
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    '                                                  内部函数
    '---------------------------------------------------------------------------------------------------------------------
    '首次启动由于记录格式较特殊，故单独一个方法来完成
    Private Sub StartRecode()
        LogRecoderMuxte.WaitOne() '申请互斥

        Dim recodestr As String = vbCrLf & vbCrLf & vbCrLf & "------------------------------------------------------------" & vbCrLf & "【模块/记录者】:LogRecoder  【方法/位置】:StartRecode  【事件】:启动  【时间】:" & Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss") & vbCrLf & "------------------------------------------------------------" & vbCrLf & vbCrLf
        Dim recodedata() As Byte = RecodeOtherObj.StringToByte_936(recodestr)
        RecodeBufferCtrl.BufferWrite(recodedata, recodedata.Length)
        RecodeSaveSecCount = 0

        LogRecoderMuxte.Set() '释放互斥
    End Sub

    '结束退出时记录下
    Private Sub StopRecode()
        LogRecoderMuxte.WaitOne() '申请互斥

        Dim recodestr As String = vbCrLf & vbCrLf & vbCrLf & "************************************************************" & vbCrLf & "【模块/记录者】:LogRecoder  【方法/位置】:StopRecode  【事件】:停止  【时间】:" & Format(DateTime.Now, "yyyy-MM-dd HH:mm:ss") & vbCrLf & "************************************************************" & vbCrLf & vbCrLf
        Dim recodedata() As Byte = RecodeOtherObj.StringToByte_936(recodestr)
        RecodeBufferCtrl.BufferWrite(recodedata, recodedata.Length)
        RecodeSaveSecCount = 0

        LogRecoderMuxte.Set() '释放互斥
    End Sub

    '-------------- RecodeBufferCtrl相关 ------------------
    Private Sub RecodeBufferCtrl_Init()
        RecodeBufferCtrl_Dispose()
        RecodeBufferCtrl = New MyDll.BufferOPR(RecodeBufferMaxSize)
    End Sub

    Private Sub RecodeBufferCtrl_Dispose()
        If RecodeBufferCtrl IsNot Nothing Then
            RecodeBufferCtrl.Dispose()
        End If
        RecodeBufferCtrl = Nothing
    End Sub

    '------------- RecodeFileObj相关 --------------------
    Private Sub RecodeFileObj_Init()
        RecodeFileObj_Dispose()
        RecodeFileObj = New MyDll.FileOPR
    End Sub

    Private Sub RecodeFileObj_Dispose()
        If RecodeFileObj IsNot Nothing Then
            RecodeFileObj.Dispose()
        End If
        RecodeFileObj = Nothing
    End Sub

    '-------------- RecodeOtherObj相关 --------------------
    Private Sub RecodeOtherObj_Init()
        RecodeOtherObj_Dispose()
        RecodeOtherObj = New MyDll.OtherFUN
    End Sub

    Private Sub RecodeOtherObj_Dispose()
        If RecodeOtherObj IsNot Nothing Then
            RecodeOtherObj.Dispose()
        End If
        RecodeOtherObj = Nothing
    End Sub

    '-------------- SecondProcessThread相关 -------------
    Private Sub SecondProcessThread_InitAndStart()
        SecondProcessThread_Dispose()
        SecondProcessThread = New System.Threading.Thread(New System.Threading.ThreadStart(AddressOf SecondProcessThread_Method)) '实例化线程对象
        SecondProcessThread.IsBackground = True '线程后台运行
        SecondProcessThread.Start() '启动线程
    End Sub

    Private Sub SecondProcessThread_Dispose()
        SecondLoopFlag = False
        If SecondProcessThread IsNot Nothing Then
            If SecondProcessThread.IsAlive = True Then
                SecondProcessThread.Abort()
            End If
        End If
        SecondProcessThread = Nothing
    End Sub

    Private Sub SecondProcessThread_Method()
        SecondLoopFlag = True

        While SecondLoopFlag

            '检查连续未刷新超时写
            RecodeSaveSecCount += 1
            If RecodeSaveSecCount > RecodeBufferStartSaveMaxSecond Then
                RecodeSaveSecCount = 0
                RecodeSaveFlag = True '启动写
                'MsgBox("超时写")
            End If

            '检查缓存数据量越界时写
            If RecodeBufferCtrl.BufferUserByteSize() > RecodeBufferStartSaveMaxSize Then
                RecodeSaveFlag = True '启动写
                'MsgBox("超量写")
            End If

            '检查时间（小时数）变化时的写入
            Dim ntms As String = Format(DateTime.Now, "mmss")
            If StrComp(ntms, "5957", CompareMethod.Text) = 0 Or
               StrComp(ntms, "5958", CompareMethod.Text) = 0 Or
               StrComp(ntms, "5959", CompareMethod.Text) = 0 Then
                '59分57、58、59秒时启动写，保证尽量写在对应的小时文件中
                RecodeSaveFlag = True '启动写
            End If

            '写到文件
            If RecodeSaveFlag = True Then
                RecodeSaveFlag = False
                SaveLog(50 * 1024) '每次50K，可以尽量减少对线程的占用
            End If


            Threading.Thread.Sleep(1000)
        End While

        
    End Sub

    '-------路径生成
    Private Function GenerFFN() As String
        Dim ffn As String = RecodePath & "\" & Format(DateTime.Now, "yyyyMMdd") & "\" & Format(DateTime.Now, "HH") & RecodeExname
        Dim pathstr As String = System.IO.Path.GetDirectoryName(ffn)
        If System.IO.Directory.Exists(pathstr) = False Then
            System.IO.Directory.CreateDirectory(pathstr)
        End If
        GenerFFN = ffn
    End Function
    '------------------
    Private Sub SaveLog(ByVal size As UInteger)
        Dim rd(size) As Byte
        Dim rl As Integer = RecodeBufferCtrl.BufferRead(False, rd, rd.Length) '预读
        If rl > 0 Then
            Dim ffn As String = GenerFFN()
            'MsgBox("开始写" & ffn)
            If StrComp(ffn, RecodeSaveFFN, CompareMethod.Text) <> 0 Then
                RecodeSaveFFN = ffn
                rl = RecodeFileObj.DataSaveFile(RecodeSaveFFN, rd, rl, True) '新文件，覆盖写入
            Else
                rl = RecodeFileObj.DataSaveFile(RecodeSaveFFN, rd, rl, False) '添加写入
            End If
            '
            If rl > 0 Then
                RecodeBufferCtrl.BufferReadPM(rl) '删除缓存中的数据
            End If
            '写入完成后释放文件---供其他程序调用
            RecodeFileObj.DataSaveFile(RecodeSaveFFN, rd, 0, False) '写入长度为0 ---> 释放
            'MsgBox("释放了")
            'Else
            'MsgBox("无内容")
        End If
    End Sub










    Private Sub SelfReset()
        SaveLog(RecodeBufferMaxSize)
        SecondProcessThread_Dispose()
        RecodeBufferCtrl_Dispose()
        RecodeFileObj_Dispose()
        RecodeOtherObj_Dispose()
        LogRecoderMuxte = Nothing
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' 检测冗余的调用

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: 释放托管状态(托管对象)。
                StopRecode()
                SelfReset()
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
