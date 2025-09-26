Imports System.IO
Module InterCppAPI

    '参考https://social.msdn.microsoft.com/Forums/en-US/ffe29887-2a81-434d-ac0e-8cc2ca359824/createprocess-in-vbnet-for-calling-external-program?forum=netfx64bit

    Private Declare Function CreatePipe Lib "kernel32.dll" (ByRef phReadPipe As Integer, ByRef phWritePipe As Integer, ByRef lpPipeAttributes As SECURITY_ATTRIBUTES, ByVal nSize As Integer) As Integer
    Private Declare Function CreateProcess Lib "kernel32.dll" Alias "CreateProcessA" (ByVal lpApplicationName As String, ByVal lpCommandLine As String, ByRef lpProcessAttributes As Integer, ByRef lpThreadAttributes As Integer, ByVal bInheritHandles As Integer, ByVal dwCreationFlags As Integer, ByVal lpEnvironment As Byte, ByVal lpCurrentDriectory As String, ByRef lpStartupInfo As STARTUPINFO, ByRef lpProcessInformation As PROCESS_INFORMATION) As Integer
    'Private Declare Function CreateProcess Lib "kernel32.dll"  Alias "CreateProcessA"(ByVal lpApplicationName As String, ByVal lpCommandLine As String, ByRef lpProcessAttributes As Integer, ByRef lpThreadAttributes As Integer, ByVal bInheritHandles As Integer, ByVal dwCreationFlags As Integer, ByRef lpEnvironment As Any, ByVal lpCurrentDriectory As String, ByRef lpStartupInfo As STARTUPINFO, ByRef lpProcessInformation As PROCESS_INFORMATION) As Integer
    Private Declare Function CloseHandle Lib "kernel32.dll" (ByVal hObject As Integer) As Integer
    Private Declare Function ReadFile Lib "kernel32.dll" (ByVal hFile As Integer, ByVal lpBuffer As String, ByVal nNumberOfBytesToRead As Integer, ByRef lpNumberOfBytesRead As Integer, ByRef lpOverlapped As Integer) As Integer
    'Private Declare Function ReadFile Lib "kernel32.dll" (ByVal hFile As Integer, ByRef lpBuffer As Any, ByVal nNumberOfBytesToRead As Integer, ByRef lpNumberOfBytesRead As Integer, ByRef lpOverlapped As Integer) As Integer

    Private Declare Function WaitForSingleObject Lib "kernel32.dll" (ByVal hHandle As Long, ByVal dwMilliseconds As Long) As Long

    Private Const STARTF_USESHOWWINDOW As Integer = &H1
    Private Const STARTF_USESTDHANDLES As Integer = &H100
    Private Const SW_HIDE As Integer = 0
    Private Const INFINITE As Integer = &HFFFFFFFF

    '#####################################################################################

    Private Structure SECURITY_ATTRIBUTES
        Dim nLength As Integer
        Dim lpSecurityDescriptor As Integer
        Dim bInheritHandle As Integer
    End Structure

    '#####################################################################################

    Private Structure STARTUPINFO
        Dim cb As Integer
        Dim lpReserved As Integer
        Dim lpDesktop As Integer
        Dim lpTitle As Integer
        Dim dwX As Integer
        Dim dwY As Integer
        Dim dwXSize As Integer
        Dim dwYSize As Integer
        Dim dwXCountChars As Integer
        Dim dwYCountChars As Integer
        Dim dwFillAttribute As Integer
        Dim dwFlags As Integer
        Dim wShowWindow As Short
        Dim cbReserved2 As Short
        Dim lpReserved2 As Byte
        Dim hStdInput As Integer
        Dim hStdOutput As Integer
        Dim hStdError As Integer
    End Structure

    '#####################################################################################

    Private Structure PROCESS_INFORMATION
        Dim hProcess As Integer
        Dim hThread As Integer
        Dim dwProcessId As Integer
        Dim dwThreadId As Integer
    End Structure

    'Public Sub ExecAndCapture(ByVal sCommandLine As String, ByRef cTextBox As System.Windows.Forms.TextBox, Optional ByVal sStartInFolder As String = vbNullString)
    Public Sub ExecAndCapture(ByVal sCommandLine As String, ByRef cTextBox As String, Optional ByVal sStartInFolder As String = vbNullString)
        Const BUFSIZE As Integer = 1024 * 10
        Dim hPipeRead As Integer
        Dim hPipeWrite As Integer
        Dim sa As SECURITY_ATTRIBUTES
        Dim si As STARTUPINFO
        Dim pi As PROCESS_INFORMATION
        Dim baOutput(BUFSIZE) As Byte
        Dim sOutput As String
        Dim lBytesRead As Integer

        With sa
            .nLength = Len(sa)
            .bInheritHandle = 1 ' get inheritable pipe handles
        End With

        If CreatePipe(hPipeRead, hPipeWrite, sa, 0) = 0 Then
            Exit Sub
        End If

        With si
            .cb = Len(si)
            .dwFlags = STARTF_USESHOWWINDOW Or STARTF_USESTDHANDLES
            .wShowWindow = SW_HIDE ' hide the window
            .hStdOutput = hPipeWrite
            .hStdError = hPipeWrite
        End With

        MsgBox(sCommandLine)

        If CreateProcess(vbNullString, sCommandLine, 0, 0, 1, 0, 0, sStartInFolder, si, pi) Then
            WaitForSingleObject(pi.hProcess, INFINITE) '等待执行完成！！！这个原来没有的，看看是否要加
            Call CloseHandle(hPipeWrite)
            Call CloseHandle(pi.hThread)
            hPipeWrite = 0
            Do
                MsgBox("进了【" & lBytesRead.ToString & "】")
                If ReadFile(hPipeRead, baOutput(0), BUFSIZE, lBytesRead, 0) = 0 Then
                    MsgBox("0了")
                    Exit Do
                End If
                MsgBox("到了")
                sOutput = Left(System.Text.Encoding.GetEncoding(936).GetString(baOutput), lBytesRead)
                'sOutput = Left(System.Text.Encoding.GetEncoding(1252).GetString(baOutput), lBytesRead)
                'sOutput = Left(StrConv(System.Text.UnicodeEncoding.Unicode.GetString(baOutput), vbUnicode), lBytesRead)
                'cTextBox.SelectedText = sOutput
                MsgBox(lBytesRead.ToString)
                cTextBox = sOutput
                System.Windows.Forms.Application.DoEvents()
            Loop
            Call CloseHandle(pi.hProcess)
            MsgBox("退出了")
        End If

        Call CloseHandle(hPipeRead)
        Call CloseHandle(hPipeWrite)

    End Sub



    ''' <summary>
    ''' 执行命令行
    ''' </summary>
    ''' <param name="sCommandLine">命令行语句</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ExeCmd(ByVal sCommandLine As String) As Boolean
        '参考https://social.msdn.microsoft.com/Forums/en-US/ffe29887-2a81-434d-ac0e-8cc2ca359824/createprocess-in-vbnet-for-calling-external-program?forum=netfx64bit

        'Dim sCommandLine As String = "cscript prncnfg.vbs -x -p ""ABCD 打印机"" -z ""YF的 打印机""" '打印机改名语句
        'Dim sCommandLine As String = "cscript prnport.vbs -a -r ""NewPort"" -h ""192.168.1.11"" -o raw -n ""1100""" '创建标准TCP/IP打印端口语句

        'Dim hPipeRead As Integer
        'Dim hPipeWrite As Integer
        'Dim sa As SECURITY_ATTRIBUTES
        Dim si As STARTUPINFO
        Dim pi As PROCESS_INFORMATION

        'With sa
        '    .nLength = Len(sa)
        '    .bInheritHandle = 1 ' get inheritable pipe handles
        'End With

        'If CreatePipe(hPipeRead, hPipeWrite, sa, 0) = 0 Then
        '    Exit Sub
        'End If

        With si
            .cb = Len(si)
            .dwFlags = STARTF_USESHOWWINDOW Or STARTF_USESTDHANDLES
            .wShowWindow = SW_HIDE ' hide the window
            '.hStdOutput = hPipeWrite
            '.hStdError = hPipeWrite
        End With

        If CreateProcess(vbNullString, sCommandLine, 0, 0, 1, 0, 0, vbNullString, si, pi) Then
            WaitForSingleObject(pi.hProcess, INFINITE)
            'Call CloseHandle(hPipeWrite)
            CloseHandle(pi.hThread)
            'hPipeWrite = 0
            CloseHandle(pi.hProcess)
            ExeCmd = True
            Exit Function
        End If

        'Call CloseHandle(hPipeRead)
        'Call CloseHandle(hPipeWrite)
        ExeCmd = False
    End Function


End Module
