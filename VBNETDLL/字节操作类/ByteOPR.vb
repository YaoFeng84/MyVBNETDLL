Public Class ByteOPR
    Implements IDisposable


    '1.逻辑左移 
    Public Function SHL(ByVal OPR As Byte, ByVal n As Integer) As Byte

        If n = 0 Then
            SHL = OPR
            Exit Function
        End If

        Dim BD As Byte
        Dim I As Integer
        BD = OPR
        For I = 1 To n Step 1
            BD = (BD And &H7F) * 2 '将D7位屏蔽左移，防止字节溢出
        Next
        SHL = BD
    End Function


    '2.逻辑右移 
    Public Function SHR(ByVal OPR As Byte, ByVal n As Integer) As Byte

        If n = 0 Then
            SHR = OPR
            Exit Function
        End If

        Dim BD As Byte
        Dim I As Integer
        BD = OPR
        For I = 1 To n Step 1
            BD = (BD Or &H1) \ 2 '右移
        Next I

        SHR = BD
    End Function

    'Public CF As Boolean   '进位标志
    ''1.逻辑左移 
    'Public Function SHL(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    BD = OPR
    '    For i = 1 To n - 1
    '        BD = (BD And &H7F) * 2 '将D7位屏蔽左移，防止字节溢出
    '    Next i
    '    CF = BD And &H80 '判断D7位是否进位
    '    SHL = (BD And &H7F) * 2
    'End Function


    ''2.逻辑右移 
    'Public Function SHR(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    BD = OPR
    '    For i = 1 To n - 1
    '        BD = BD \ 2 '右移
    '    Next i
    '    CF = BD And 1 '判断D0位是否进位
    '    SHR = BD \ 2
    'End Function


    '3.算术右移 

    'Public Function SAR(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    Dim Fg1 As Byte
    '    BD = OPR
    '    Fg1 = BD And &H80
    '    For i = 1 To n - 1
    '        BD = BD \ 2 '右移
    '    Next i
    '    CF = BD And 1 '判断D0位是否进位
    '    BD = BD \ 2 '右移
    '    SAR = BD Or Fg1
    'End Function


    ''4.循环左移 

    'Public Function ROL(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    Dim Fg1 As Byte
    '    BD = OPR
    '    For i = 1 To n
    '        Fg1 = (BD And &H80) \ 128 '判断D7位是否进位
    '        BD = ((BD And &H7F) * 2) Or Fg1 '带进位左移
    '    Next i
    '    CF = Fg1
    '    ROL = BD
    'End Function


    ''5.循环右移 

    'Public Function ROR(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    Dim Fg1 As Byte
    '    Dim Fg2 As Byte
    '    BD = OPR
    '    For i = 1 To n
    '        Fg1 = (BD And 1) * 128 '判断D0位是否进位
    '        BD = (BD \ 2) Or Fg1 '带进位右移
    '    Next i
    '    CF = Fg1
    '    ROR = BD
    'End Function


    ''6.进位循环左移 

    'Public Function RCL(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    Dim Fg1 As Byte
    '    Dim Fg2 As Byte
    '    BD = OPR
    '    Fg2 = CF And 1
    '    For i = 1 To n
    '        Fg1 = (BD And &H80) \ 128 '判断D7位是否进位
    '        BD = ((BD And &H7F) * 2) Or Fg2 '带进位左移
    '        Fg2 = Fg1
    '    Next i
    '    CF = Fg1
    '    RCL = BD
    'End Function


    ''7.进位循环右移 

    'Public Function RCR(ByVal OPR As Byte, ByVal n As Integer) As Byte
    '    Dim BD As Byte
    '    Dim I As Integer
    '    Dim Fg1 As Byte
    '    Dim Fg2 As Byte
    '    BD = OPR
    '    Fg2 = CF And 128
    '    For i = 1 To n
    '        Fg1 = (BD And 1) * 128 '判断D0位是否进位
    '        BD = (BD \ 2) Or Fg2 '带进位右移
    '        Fg2 = Fg1
    '    Next i
    '    CF = Fg1
    '    RCR = BD
    'End Function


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
