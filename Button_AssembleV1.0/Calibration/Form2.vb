Imports HalconDotNet
Imports System
'Imports Microsoft.VisualBasic.Compatibility
Imports System.Threading
Imports System.IO
Imports System.Text
Imports System.Net.Sockets
Imports System.Net
Imports System.Math
Imports Microsoft.VisualBasic
Imports System.Diagnostics
Public Class Form2
    Friend WithEvents icoMenuItem As New ToolStripMenuItem("zoom to fit")
    ' Friend WithEvents icoMenuItem2 As New ToolStripMenuItem("设置")
    Dim hw As Integer
    Dim BasePalletButton(9, 9) As Button, ButtonPalletButton(9, 9) As Button
    Dim ImageOpen As Boolean = False
    Dim CameraOpen As Boolean = False
    Dim CancelDrawROI As Boolean = False
    Dim CameraList(5) As String
    Dim DrawMode As Integer

    ' Dim CorrectImage As HObject = Nothing
    Dim r1 As HTuple = Nothing, c1 As HTuple = Nothing, r2 As HTuple = Nothing, c2 As HTuple = Nothing
    '  Public Declare Function GetPrivateProfileString Lib "kernel32" Alias "GetPrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Integer, ByVal lpFileName As String) As Integer
    ' Public Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpString As String, ByVal lpFileName As String) As Integer
    Public Declare Function GetTickCount Lib "kernel32" () As Long
    Dim AutoRunPause As New ManualResetEvent(True)
    '  Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_Phi2 As HTuple = Nothing, hv_Len1 As HTuple = Nothing, hv_Len2 As HTuple = Nothing
    'Dim holeROI1 As HObject = Nothing
    Private Sub icoMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles icoMenuItem.Click
        Try
            HOperatorSet.ClearWindow(Form2Window)
            r1 = New HTuple(0)
            c1 = New HTuple(0)
            c2 = New HTuple(hv_Width)
            r2 = New HTuple(hv_Height)
            HOperatorSet.SetPart(Form2Window, r1, c1, r2, c2)
            'HOperatorSet.Rgb1ToGray(Shell2_Image, Shell2_Image)
            HOperatorSet.DispObj(Form2Image, Form2Window) '在hv_WindowHandle句柄窗口中显示图像
        Catch EX As Exception
            MsgBox(EX.Message)
        End Try
    End Sub
    'Private Sub icoMenuItem2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles icoMenuItem2.Click
    '    MsgBox("2")
    'End Sub
    Private Sub Form2_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            Dim str As String
            str = MessageBox.Show("确定关闭吗，关闭后机器将无法运行 ？", "关闭 ！", MessageBoxButtons.YesNo)
            If str = DialogResult.Yes Then
                Form2Image.Dispose()

                Call CloseCamera(R1Down_AcqHandle)
                Call CloseCamera(R2Down_AcqHandle)
                'For i = 0 To 10
                '    adt8940a1_write_bit(0, i, 0)
                'Next
            Else
                e.Cancel = True
                Exit Sub
            End If

        Catch ex As Exception
            End
        End Try
    End Sub
    Private Function TransTool0_ToolN(ByVal Tool0_X As Double, ByVal Tool0_Y As Double, ByVal Tool_Xoffset As Double, ByVal Tool_YOffset As Double, ByVal RAxis_Angle As Double) As RobotPositon
        TransTool0_ToolN.X = Round((Cos(RAxis_Angle * 3.1415926535898 / 180) * Tool_Xoffset - Sin(RAxis_Angle * 3.1415926535898 / 180) * Tool_YOffset) + Tool0_X, 3)
        TransTool0_ToolN.Y = Round((Cos(RAxis_Angle * 3.1415926535898 / 180) * Tool_YOffset + Sin(RAxis_Angle * 3.1415926535898 / 180) * Tool_Xoffset) + Tool0_Y, 3)
        TransTool0_ToolN.U = Round(RAxis_Angle, 3)
    End Function
    Private Function TransToolN_Tool0(ByVal Tooln_X As Double, ByVal Tooln_Y As Double, ByVal Tool_Xoffset As Double, ByVal Tool_YOffset As Double, ByVal RAxis_Angle As Double) As RobotPositon
        TransToolN_Tool0.X = Round(Tooln_X - (Cos(RAxis_Angle * 3.1415926535898 / 180) * Tool_Xoffset - Sin(RAxis_Angle * 3.1415926535898 / 180) * Tool_YOffset), 3)
        TransToolN_Tool0.Y = Round(Tooln_Y - (Cos(RAxis_Angle * 3.1415926535898 / 180) * Tool_YOffset + Sin(RAxis_Angle * 3.1415926535898 / 180) * Tool_Xoffset), 3)
        TransToolN_Tool0.U = Round(RAxis_Angle, 3)
    End Function
    Private Sub ReadMotionPama()

        X_PlsToWld = CDbl(ReadParam("Motion", "X_PlsToWld", "1", MotionPamaPath))
        TextBox6.Text = X_PlsToWld

        Y_PlsToWld = CDbl(ReadParam("Motion", "Y_PlsToWld", "1", MotionPamaPath))
        TextBox7.Text = Y_PlsToWld

        Z_PlsToWld = CDbl(ReadParam("Motion", "Z_PlsToWld", "1", MotionPamaPath))
        TextBox8.Text = Z_PlsToWld


        R_PlsToWld = CDbl(ReadParam("Motion", "R_PlsToWld", "1", MotionPamaPath))
        TextBox9.Text = R_PlsToWld


        Motion_HomeLowSpeed = CLng(ReadParam("Motion", "Motion_HomeLowSpeed", "100", MotionPamaPath))
        TextBox10.Text = Motion_HomeLowSpeed



        Motion_HomeHighSpeed = CLng(ReadParam("Motion", "Motion_HomeHighSpeed", "1000", MotionPamaPath))
        TextBox11.Text = Motion_HomeHighSpeed



        Motion_PickTimeDelay = CDbl(ReadParam("Motion", "Motion_PickTimeDelay", "0.5", MotionPamaPath))
        TextBox22.Text = Motion_PickTimeDelay


        Motion_XY_RunSpeed = CLng(ReadParam("Motion", "Motion_XY_RunSpeed", "1000", MotionPamaPath))
        TextBox12.Text = Motion_XY_RunSpeed

        Motion_XY_RunAccTime = CInt(ReadParam("Motion", "Motion_XY_RunAccTime", "200", MotionPamaPath))
        TextBox13.Text = Motion_XY_RunAccTime


        Motion_Z_RunSpeed = CLng(ReadParam("Motion", "Motion_Z_RunSpeed", "1000", MotionPamaPath))
        TextBox14.Text = Motion_Z_RunSpeed

        Motion_Z_RunAccTime = CInt(ReadParam("Motion", "Motion_Z_RunAccTime", "200", MotionPamaPath))
        TextBox26.Text = Motion_Z_RunAccTime


        Motion_R_RunSpeed = CLng(ReadParam("Motion", "Motion_R_RunSpeed", "1000", MotionPamaPath))
        TextBox15.Text = Motion_R_RunSpeed

        Motion_R_RunAccTime = CInt(ReadParam("Motion", "Motion_R_RunAccTime", "200", MotionPamaPath))
        TextBox27.Text = Motion_R_RunAccTime

        Motion_PutTimeDelay = CDbl(ReadParam("Motion", "Motion_PutTimeDelay", "0.5", MotionPamaPath))
        TextBox133.Text = Motion_PutTimeDelay
        Motion_DianJiaoTime = CDbl(ReadParam("Motion", "Motion_DianJiaoTime", "0.5", MotionPamaPath))
        TextBox134.Text = Motion_DianJiaoTime
        Motion_AfterDianJiaoTime = CDbl(ReadParam("Motion", "Motion_AfterDianJiaoTime", "0.5", MotionPamaPath))

        Motion_DianJiaoTime2 = CDbl(ReadParam("Motion", "Motion_DianJiaoTime2", "1", MotionPamaPath))
        TextBox154.Text = Motion_DianJiaoTime2
        Motion_DianJiaoPositon2 = CDbl(ReadParam("Motion", "Motion_DianJiaoPositon2", "0", MotionPamaPath))
        TextBox155.Text = Motion_DianJiaoPositon2

        TextBox135.Text = Motion_AfterDianJiaoTime
        PickOffsetX = CDbl(ReadParam("Motion", "PickOffsetX", "0", MotionPamaPath))
        PickOffsetY = CDbl(ReadParam("Motion", "PickOffsetY", "0", MotionPamaPath))
        TextBox117.Text = PickOffsetX
        TextBox127.Text = PickOffsetY
        PutOffsetX = CDbl(ReadParam("Motion", "PutOffsetX", "0", MotionPamaPath))
        PutOffsetY = CDbl(ReadParam("Motion", "PutOffsetY", "0", MotionPamaPath))
        TextBox130.Text = PutOffsetX
        TextBox129.Text = PutOffsetY
        DJOffsetX = CDbl(ReadParam("Motion", "DJOffsetX", "0", MotionPamaPath))
        DJOffsetY = CDbl(ReadParam("Motion", "DJOffsetY", "0", MotionPamaPath))
        DJOffsetZ = CDbl(ReadParam("Motion", "DJOffsetZ", "0", MotionPamaPath))
        TextBox151.Text = DJOffsetX
        TextBox132.Text = DJOffsetY
        TextBox153.Text = DJOffsetZ
        EmptyNum = CInt(ReadParam("Motion", "EmptyNum", "5", MotionPamaPath))
        TextBox152.Text = EmptyNum
        Tool_1_OffsetX = CDbl(ReadParam("Motion", "Tool_1_X", "0", MotionPamaPath))
        Tool_1_OffsetY = CDbl(ReadParam("Motion", "Tool_1_Y", "0", MotionPamaPath))
        Tool_2_OffsetX = CDbl(ReadParam("Motion", "Tool_2_X", "0", MotionPamaPath))
        Tool_2_OffsetY = CDbl(ReadParam("Motion", "Tool_2_Y", "0", MotionPamaPath))
        Tool_3_OffsetX = CDbl(ReadParam("Motion", "Tool_3_X", "0", MotionPamaPath))
        Tool_3_OffsetY = CDbl(ReadParam("Motion", "Tool_3_Y", "0", MotionPamaPath))
        ProductAdd = CLng(ReadParam("Motion", "ProductAdd", "0", MotionPamaPath))
    End Sub

    Private Sub ReadRobotPoints()
        If File.Exists(PointsPath) Then
            Wait_Point.X = CDbl(ReadParam("Wait_Point", "X", "0", PointsPath))
            Wait_Point.Y = CDbl(ReadParam("Wait_Point", "Y", "0", PointsPath))
            Wait_Point.Z = CDbl(ReadParam("Wait_Point", "Z", "0", PointsPath))
            Wait_Point.R = CDbl(ReadParam("Wait_Point", "R", "0", PointsPath))
            Wait_Point.Tool = CInt(ReadParam("Wait_Point", "Tool", "0", PointsPath))
            'DataGridView1.Rows.Add()
            'DataGridView1.Rows.Add()
            'DataGridView1.Rows.Add()
            'DataGridView1.Rows.Add()
            'DataGridView1.Rows.Add()
            'DataGridView1.Rows.Add()
            DataGridView1.Rows.Clear()
            For i = 0 To 8
                DataGridView1.Rows.Add()
            Next
            DataGridView1.Rows(0).Cells(0).Value = "等待点"
            DataGridView1.Rows(0).Cells(1).Value = Wait_Point.X
            DataGridView1.Rows(0).Cells(2).Value = Wait_Point.Y
            DataGridView1.Rows(0).Cells(3).Value = Wait_Point.Z
            DataGridView1.Rows(0).Cells(4).Value = Wait_Point.R
            DataGridView1.Rows(0).Cells(5).Value = Wait_Point.Tool


            TakePhoto_1.X = CDbl(ReadParam("TakePhoto_1", "X", "0", PointsPath))
            TakePhoto_1.Y = CDbl(ReadParam("TakePhoto_1", "Y", "0", PointsPath))
            TakePhoto_1.Z = CDbl(ReadParam("TakePhoto_1", "Z", "0", PointsPath))
            TakePhoto_1.R = CDbl(ReadParam("TakePhoto_1", "R", "0", PointsPath))
            TakePhoto_1.Tool = CInt(ReadParam("TakePhoto_1", "Tool", "0", PointsPath))

            DataGridView1.Rows(1).Cells(0).Value = "按键拍照位1"
            DataGridView1.Rows(1).Cells(1).Value = TakePhoto_1.X
            DataGridView1.Rows(1).Cells(2).Value = TakePhoto_1.Y
            DataGridView1.Rows(1).Cells(3).Value = TakePhoto_1.Z
            DataGridView1.Rows(1).Cells(4).Value = TakePhoto_1.R
            DataGridView1.Rows(1).Cells(5).Value = TakePhoto_1.Tool


            TakePhoto_2.X = CDbl(ReadParam("TakePhoto_2", "X", "0", PointsPath))
            TakePhoto_2.Y = CDbl(ReadParam("TakePhoto_2", "Y", "0", PointsPath))
            TakePhoto_2.Z = CDbl(ReadParam("TakePhoto_2", "Z", "0", PointsPath))
            TakePhoto_2.R = CDbl(ReadParam("TakePhoto_2", "R", "0", PointsPath))
            TakePhoto_2.Tool = CInt(ReadParam("TakePhoto_2", "Tool", "0", PointsPath))

            DataGridView1.Rows(2).Cells(0).Value = "按键拍照位2"
            DataGridView1.Rows(2).Cells(1).Value = TakePhoto_2.X
            DataGridView1.Rows(2).Cells(2).Value = TakePhoto_2.Y
            DataGridView1.Rows(2).Cells(3).Value = TakePhoto_2.Z
            DataGridView1.Rows(2).Cells(4).Value = TakePhoto_2.R
            DataGridView1.Rows(2).Cells(5).Value = TakePhoto_2.Tool

            TakePhoto_3.X = CDbl(ReadParam("TakePhoto_3", "X", "0", PointsPath))
            TakePhoto_3.Y = CDbl(ReadParam("TakePhoto_3", "Y", "0", PointsPath))
            TakePhoto_3.Z = CDbl(ReadParam("TakePhoto_3", "Z", "0", PointsPath))
            TakePhoto_3.R = CDbl(ReadParam("TakePhoto_3", "R", "0", PointsPath))
            TakePhoto_3.Tool = CInt(ReadParam("TakePhoto_3", "Tool", "0", PointsPath))
            DataGridView1.Rows(3).Cells(0).Value = "按键座拍照位1"
            DataGridView1.Rows(3).Cells(1).Value = TakePhoto_3.X
            DataGridView1.Rows(3).Cells(2).Value = TakePhoto_3.Y
            DataGridView1.Rows(3).Cells(3).Value = TakePhoto_3.Z
            DataGridView1.Rows(3).Cells(4).Value = TakePhoto_3.R
            DataGridView1.Rows(3).Cells(5).Value = TakePhoto_3.Tool

            TakePhoto_4.X = CDbl(ReadParam("TakePhoto_4", "X", "0", PointsPath))
            TakePhoto_4.Y = CDbl(ReadParam("TakePhoto_4", "Y", "0", PointsPath))
            TakePhoto_4.Z = CDbl(ReadParam("TakePhoto_4", "Z", "0", PointsPath))
            TakePhoto_4.R = CDbl(ReadParam("TakePhoto_4", "R", "0", PointsPath))
            TakePhoto_4.Tool = CInt(ReadParam("TakePhoto_4", "Tool", "0", PointsPath))
            DataGridView1.Rows(4).Cells(0).Value = "按键座拍照位2"
            DataGridView1.Rows(4).Cells(1).Value = TakePhoto_4.X
            DataGridView1.Rows(4).Cells(2).Value = TakePhoto_4.Y
            DataGridView1.Rows(4).Cells(3).Value = TakePhoto_4.Z
            DataGridView1.Rows(4).Cells(4).Value = TakePhoto_4.R
            DataGridView1.Rows(4).Cells(5).Value = TakePhoto_4.Tool


            DownCameraTakePhoto.X = CDbl(ReadParam("DownCameraTakePhoto", "X", "0", PointsPath))
            DownCameraTakePhoto.Y = CDbl(ReadParam("DownCameraTakePhoto", "Y", "0", PointsPath))
            DownCameraTakePhoto.Z = CDbl(ReadParam("DownCameraTakePhoto", "Z", "0", PointsPath))
            DownCameraTakePhoto.R = CDbl(ReadParam("DownCameraTakePhoto", "R", "0", PointsPath))
            DownCameraTakePhoto.Tool = CInt(ReadParam("DownCameraTakePhoto", "Tool", "0", PointsPath))

            DataGridView1.Rows(5).Cells(0).Value = "下相机拍照位"
            DataGridView1.Rows(5).Cells(1).Value = DownCameraTakePhoto.X
            DataGridView1.Rows(5).Cells(2).Value = DownCameraTakePhoto.Y
            DataGridView1.Rows(5).Cells(3).Value = DownCameraTakePhoto.Z
            DataGridView1.Rows(5).Cells(4).Value = DownCameraTakePhoto.R
            DataGridView1.Rows(5).Cells(5).Value = DownCameraTakePhoto.Tool

            Pick_Point.X = CDbl(ReadParam("Pick_Point", "X", "0", PointsPath))
            Pick_Point.Y = CDbl(ReadParam("Pick_Point", "Y", "0", PointsPath))
            Pick_Point.Z = CDbl(ReadParam("Pick_Point", "Z", "0", PointsPath))
            Pick_Point.R = CDbl(ReadParam("Pick_Point", "R", "0", PointsPath))
            Pick_Point.Tool = CInt(ReadParam("Pick_Point", "Tool", "0", PointsPath))

            DataGridView1.Rows(6).Cells(0).Value = "取按键高度"
            DataGridView1.Rows(6).Cells(1).Value = Pick_Point.X
            DataGridView1.Rows(6).Cells(2).Value = Pick_Point.Y
            DataGridView1.Rows(6).Cells(3).Value = Pick_Point.Z
            DataGridView1.Rows(6).Cells(4).Value = Pick_Point.R
            DataGridView1.Rows(6).Cells(5).Value = Pick_Point.Tool


            Put_Point.X = CDbl(ReadParam("Put_Point", "X", "0", PointsPath))
            Put_Point.Y = CDbl(ReadParam("Put_Point", "Y", "0", PointsPath))
            Put_Point.Z = CDbl(ReadParam("Put_Point", "Z", "0", PointsPath))
            Put_Point.R = CDbl(ReadParam("Put_Point", "R", "0", PointsPath))
            Put_Point.Tool = CInt(ReadParam("Put_Point", "Tool", "0", PointsPath))
            DataGridView1.Rows(7).Cells(0).Value = "放按键高度"
            DataGridView1.Rows(7).Cells(1).Value = Put_Point.X
            DataGridView1.Rows(7).Cells(2).Value = Put_Point.Y
            DataGridView1.Rows(7).Cells(3).Value = Put_Point.Z
            DataGridView1.Rows(7).Cells(4).Value = Put_Point.R
            DataGridView1.Rows(7).Cells(5).Value = Put_Point.Tool



            DianJiao_Point.X = CDbl(ReadParam("DianJiao_Point", "X", "0", PointsPath))
            DianJiao_Point.Y = CDbl(ReadParam("DianJiao_Point", "Y", "0", PointsPath))
            DianJiao_Point.Z = CDbl(ReadParam("DianJiao_Point", "Z", "0", PointsPath))
            DianJiao_Point.R = CDbl(ReadParam("DianJiao_Point", "R", "0", PointsPath))
            DianJiao_Point.Tool = CInt(ReadParam("DianJiao_Point", "Tool", "0", PointsPath))

            DataGridView1.Rows(8).Cells(0).Value = "点胶初始位置"
            DataGridView1.Rows(8).Cells(1).Value = DianJiao_Point.X
            DataGridView1.Rows(8).Cells(2).Value = DianJiao_Point.Y
            DataGridView1.Rows(8).Cells(3).Value = DianJiao_Point.Z
            DataGridView1.Rows(8).Cells(4).Value = DianJiao_Point.R
            DataGridView1.Rows(8).Cells(5).Value = DianJiao_Point.Tool




            'WriteParam("OffSetDianJiao_Point", "X", Val(TextBox1.Text), PointsPath)
            'WriteParam("OffSetDianJiao_Point", "Y", Val(TextBox2.Text), PointsPath)
            'WriteParam("OffSetDianJiao_Point", "Z", Val(TextBox3.Text), PointsPath)
            'WriteParam("OffSetDianJiao_Point", "R", Val(TextBox4.Text), PointsPath)
            'WriteParam("OffSetDianJiao_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
            OffSetDianJiao_Point.X = CDbl(ReadParam("OffSetDianJiao_Point", "X", "0", PointsPath))
            OffSetDianJiao_Point.Y = CDbl(ReadParam("OffSetDianJiao_Point", "Y", "0", PointsPath))
            OffSetDianJiao_Point.Z = CDbl(ReadParam("OffSetDianJiao_Point", "Z", "0", PointsPath))
            OffSetDianJiao_Point.R = CDbl(ReadParam("OffSetDianJiao_Point", "R", "0", PointsPath))
            OffSetDianJiao_Point.Tool = CInt(ReadParam("OffSetDianJiao_Point", "Tool", "0", PointsPath))
            If OffSetDianJiao_Point.X = 0 Or OffSetDianJiao_Point.Y = 0 Or OffSetDianJiao_Point.Z = 0 Then
                OffSetDianJiao_Point = DianJiao_Point
            End If
            DJOffsetX2 = OffSetDianJiao_Point.X - DianJiao_Point.X
            DJOffsetY2 = OffSetDianJiao_Point.Y - DianJiao_Point.Y
            DJOffsetZ2 = OffSetDianJiao_Point.Z - DianJiao_Point.Z


            Dim Xoffset As Double, Yoffset As Double
            Xoffset = Round((TakePhoto_2.X - TakePhoto_1.X) / 8, 3)
            Yoffset = Round((TakePhoto_2.Y - TakePhoto_1.Y) / 9, 3)
            For i = 0 To 9
                For j = 0 To 8
                    TakePhoto(i, j).X = TakePhoto_1.X + Xoffset * j
                    TakePhoto(i, j).Y = TakePhoto_1.Y + Yoffset * i
                    TakePhoto(i, j).Z = TakePhoto_1.Z
                    TakePhoto(i, j).R = TakePhoto_1.R
                    TakePhoto(i, j).Tool = 0
                Next
            Next
            Xoffset = Round((TakePhoto_4.X - TakePhoto_3.X) / 8, 3)
            Yoffset = Round((TakePhoto_4.Y - TakePhoto_3.Y) / 9, 3)
            For i = 0 To 9
                For j = 0 To 8
                    TakePhoto2(i, j).X = TakePhoto_3.X + Xoffset * j
                    TakePhoto2(i, j).Y = TakePhoto_3.Y + Yoffset * i
                    TakePhoto2(i, j).Z = TakePhoto_3.Z
                    TakePhoto2(i, j).R = TakePhoto_3.R
                    TakePhoto2(i, j).Tool = 0
                Next
            Next

        Else
            MsgBox("点位文件丢失！", MsgBoxStyle.Information, "警告 ！")
        End If
    End Sub
    Private Function ReadImagePama() As Boolean
        Try
            CameraName = ReadParam("System", "CameraName", "0", VisionPamaPath)
            CameraName_2 = ReadParam("System", "CameraName_2", "0", VisionPamaPath)
            AdministratorPassword = ReadParam("System", "AdministratorPassword", "HornEQ123", VisionPamaPath)

            GuestPassword = ReadParam("System", "GuestPassword", "", VisionPamaPath)
            IsDebug = CInt(ReadParam("System", "IsDebug", "1", VisionPamaPath))
            If IsDebug = 1 Then
                AdministratorPassword = ""
            End If
            TechPassword = ReadParam("System", "TechPassword", "123456", VisionPamaPath)

            '底座参数
            ButtonAngleOffset = CDbl(ReadParam("Vision", "ButtonAngleOffset", "0", VisionPamaPath))
            TextBox131.Text = ButtonAngleOffset
            'RightAngleOffset = CDbl(ReadParam("Vision", "RightAngleOffset", "0", VisionPamaPath))
            'TextBox132.Text = RightAngleOffset
            Vision_ExpTime = CLng(ReadParam("Vision", "Vision_ExpTime", "1000", VisionPamaPath))
            TextBox102.Text = Vision_ExpTime
            Template_MinValue = CInt(ReadParam("Vision", "Template_MinValue", "0", VisionPamaPath))
            TextBox107.Text = Template_MinValue
            Template_MaxValue = CInt(ReadParam("Vision", "Template_MaxValue", "100", VisionPamaPath))
            TextBox101.Text = Template_MaxValue
            Template_Opening = CDbl(ReadParam("Vision", "Template_Opening", "3.5", VisionPamaPath))
            TextBox110.Text = Template_Opening
            Template_MinArea = CLng(ReadParam("Vision", "Template_MinArea", "1000", VisionPamaPath))
            TextBox113.Text = Template_MinArea
            Template_MaxArea = CLng(ReadParam("Vision", "Template_MaxArea", "999999", VisionPamaPath))
            TextBox111.Text = Template_MaxArea
            Template_MinScore = CDbl(ReadParam("Vision", "Template_MinScore", "0.6", VisionPamaPath))
            TextBox100.Text = Template_MinScore
            Template_MinContrast = CInt(ReadParam("Vision", "Template_MinContrast", "50", VisionPamaPath))
            TextBox103.Text = Template_MinContrast
            Template_Goldenlevels = CInt(ReadParam("Vision", "Template_Goldenlevels", "5", VisionPamaPath))
            TextBox36.Text = Template_Goldenlevels

            TemplateX = CDbl(ReadParam("Vision", "TemplateX", "0", VisionPamaPath))
            TemplateY = CDbl(ReadParam("Vision", "TemplateY", "0", VisionPamaPath))
            TemplateAngle = CDbl(ReadParam("Vision", "TempalteAngle", "0", VisionPamaPath))

            '移动按键参数

            Button_MinValue = CInt(ReadParam("Vision_2", "Button_MinValue", "100", VisionPamaPath))
            TextBox137.Text = Button_MinValue
            Button_MaxValue = CInt(ReadParam("Vision_2", "Button_MaxValue", "255", VisionPamaPath))
            TextBox136.Text = Button_MaxValue
            Button_Opening = CDbl(ReadParam("Vision_2", "Button_Opening", "3.5", VisionPamaPath))
            TextBox141.Text = Button_Opening
            Button_MinCircularity = CDbl(ReadParam("Vision_2", "Button_MinCircularity", "0.8", VisionPamaPath))
            TextBox146.Text = Button_MinCircularity
            Button_MinArea = CLng(ReadParam("Vision_2", "Button_MinArea", "1000", VisionPamaPath))
            TextBox140.Text = Button_MinArea
            Button_MaxArea = CLng(ReadParam("Vision_2", "Button_MaxArea", "9999999", VisionPamaPath))
            TextBox138.Text = Button_MaxArea
            Button_MinR = CInt(ReadParam("Vision_2", "Button_MinR", "50", VisionPamaPath))
            TextBox144.Text = Button_MinR
            Button_MaxR = CInt(ReadParam("Vision_2", "Button_MaxR", "999", VisionPamaPath))
            TextBox142.Text = Button_MaxR
            Vision_ExTime2 = CLng(ReadParam("Vision_2", "Vision_ExTime2", "1000", VisionPamaPath))
            TextBox28.Text = Vision_ExTime2

            Button_HaveMinValue = CInt(ReadParam("Vision_2", "Button_HaveMinValue", "0", VisionPamaPath))
            TextBox32.Text = Button_HaveMinValue
            Button_HaveMaxValue = CInt(ReadParam("Vision_2", "Button_HaveMaxValue", "200", VisionPamaPath))
            TextBox31.Text = Button_HaveMaxValue
            Button_HaveMinArea = CLng(ReadParam("Vision_2", "Button_HaveMinArea", "1000", VisionPamaPath))
            TextBox116.Text = Button_HaveMinArea
            Button_HaveMaxArea = CLng(ReadParam("Vision_2", "Button_HaveMaxArea", "9999999", VisionPamaPath))
            TextBox33.Text = Button_HaveMaxArea


            '底部按键参数

            Button_MinScore = CDbl(ReadParam("Vision_3", "Button_MinScore", "0.6", VisionPamaPath))
            TextBox150.Text = Button_MinScore
            Button_Goldenlevels = CInt(ReadParam("Vision_3", "Button_Goldenlevels", "5", VisionPamaPath))
            TextBox149.Text = Button_Goldenlevels
            Button_MinContrast = CInt(ReadParam("Vision_3", "Button_MinContrast", "50", VisionPamaPath))
            TextBox148.Text = Button_MinContrast
            Button_TemplateX = CDbl(ReadParam("Vision_3", "Button_TemplateX", "0", VisionPamaPath))
            Button_TemplateY = CDbl(ReadParam("Vision_3", "Button_TemplateY", "0", VisionPamaPath))
            Button_TemplateAngle = CDbl(ReadParam("Vision_3", "Button_TemplateAngle", "0", VisionPamaPath))
            Down_Vision_ExpTime = CLng(ReadParam("Vision_3", "Down_Vision_ExpTime", "1000", VisionPamaPath))
            TextBox29.Text = Down_Vision_ExpTime
            Return True
        Catch ex As Exception
            MsgBox("读取视觉参数失败！")
            Return False
        End Try

    End Function
    Public Function ReadVisionPama() As Boolean

        If File.Exists(ParamfileName) Then
            Try
                '  CameraExptime = ReadParam("Camera", "ExpTime", "0", ParamfileName)
                'IsDebug = ReadParam("Password", "IsDebug", "0", ParamfileName)
                ' R1DownCameraName = ReadParam("Password", "R1DownCameraName", "0", ParamfileName)
                '  R1IPAddress = ReadParam("Password", "R1IP", "0", ParamfileName)
                ' R1IPNetPort = CInt(ReadParam("Password", "R1NetPort", "0", ParamfileName))
                ' TextBox102.Text = CameraExptime
                Cameraf = CInt(ReadParam("RobotCalibration", "f", "0", RobotPamaFile))
                CameraSensorSize = CDbl(ReadParam("RobotCalibration", "size", "0", RobotPamaFile))
                CameraInstallMode = CInt(ReadParam("RobotCalibration", "mode", "0", RobotPamaFile))
                CameraWidth = CInt(ReadParam("RobotCalibration", "Width", "0", RobotPamaFile))
                CameraHeight = CInt(ReadParam("RobotCalibration", "Height", "0", RobotPamaFile))
                UseBase = CBool(ReadParam("RobotCalibration", "UseBase", "0", RobotPamaFile))
                'TextBox33.Text = Cameraf
                'TextBox34.Text = CameraSensorSize
                'ComboBox4.SelectedIndex = CameraInstallMode
                'TextBox35.Text = CameraWidth
                'TextBox36.Text = CameraHeight
                ' UseBase = True

                For i = 0 To 8
                    PixelX(i) = CDbl(ReadParam("RobotCalibration", "PixelX" & CStr(i + 1), "0", RobotPamaFile))
                    PixelY(i) = CDbl(ReadParam("RobotCalibration", "PixelY" & CStr(i + 1), "0", RobotPamaFile))
                    RobotX(i) = CDbl(ReadParam("RobotCalibration", "RobotX" & CStr(i + 1), "0", RobotPamaFile))
                    RobotY(i) = CDbl(ReadParam("RobotCalibration", "RobotY" & CStr(i + 1), "0", RobotPamaFile))
                    CameraRotateAngle_1(i) = CDbl(ReadParam("RobotCalibration", "RobotAngle_1_" & CStr(i + 1), "0", RobotPamaFile))
                    CameraRotateAngle_2(i) = CDbl(ReadParam("RobotCalibration", "RobotAngle_2_" & CStr(i + 1), "0", RobotPamaFile))

                Next
                RobotBaseX = CDbl(ReadParam("RobotCalibration", "BaseX", "0", RobotPamaFile))
                RobotBaseY = CDbl(ReadParam("RobotCalibration", "BaseY", "0", RobotPamaFile))



                TextBox37.Text = PixelX(0)
                TextBox38.Text = PixelY(0)
                TextBox40.Text = PixelX(1)
                TextBox39.Text = PixelY(1)
                TextBox44.Text = PixelX(2)
                TextBox43.Text = PixelY(2)
                TextBox42.Text = PixelX(3)
                TextBox41.Text = PixelY(3)
                TextBox48.Text = PixelX(4)
                TextBox47.Text = PixelY(4)
                TextBox46.Text = PixelX(5)
                TextBox45.Text = PixelY(5)
                TextBox53.Text = PixelX(6)
                TextBox51.Text = PixelY(6)
                TextBox50.Text = PixelX(7)
                TextBox49.Text = PixelY(7)
                TextBox58.Text = PixelX(8)
                TextBox57.Text = PixelY(8)

                TextBox75.Text = RobotX(0)
                TextBox74.Text = RobotY(0)
                TextBox73.Text = RobotX(1)
                TextBox72.Text = RobotY(1)
                TextBox71.Text = RobotX(2)
                TextBox70.Text = RobotY(2)
                TextBox69.Text = RobotX(3)
                TextBox68.Text = RobotY(3)
                TextBox67.Text = RobotX(4)
                TextBox66.Text = RobotY(4)
                TextBox65.Text = RobotX(5)
                TextBox64.Text = RobotY(5)
                TextBox62.Text = RobotX(6)
                TextBox61.Text = RobotY(6)
                TextBox60.Text = RobotX(7)
                TextBox59.Text = RobotY(7)
                TextBox56.Text = RobotX(8)
                TextBox54.Text = RobotY(8)
                TextBox77.Text = RobotBaseX
                TextBox76.Text = RobotBaseY

                '读取机器人1标定参数
                R1HandEyePama = HandEyeCalibration.Read_Hand_Eye_Calibration(CStr(ReadParam("System", "R1cam_in_base_pose", "0", RobotPamaFile)), _
                                                                         CStr(ReadParam("System", "R1measurement_plane_in_cam_pose", "0", RobotPamaFile)), _
                                                                         CStr(ReadParam("System", "R1camera_parameters", "0", RobotPamaFile)), RobotPamaFile)

                Return True
                Exit Function
            Catch ex As Exception
                MsgBox(ex.Message)
                Return False
            End Try
        Else
            MsgBox("参数文件丢失！", MsgBoxStyle.Information, "警告 ！")
            Return False
        End If

    End Function
    Public Function ReadParam(ByVal Section As String, ByVal AppName As String, ByVal lpDefault As String, ByVal FileName As String) As String
        Dim Str As String = Nothing
        Str = LSet(Str, 256)
        GetPrivateProfileString(Section, AppName, lpDefault, Str, Len(Str), FileName)
        Return Microsoft.VisualBasic.Left(Str, InStr(Str, Chr(0)) - 1)
    End Function
    Private Function MotionCord_initial() As Boolean
        If adt8940a1_initial > 0 Then
            If adt8940a1_set_pulse_mode(0, 1, 1, 0, 0) = 0 Then '脉冲+脉冲
            Else
                MsgBox("运动控制卡X轴脉冲输出方式设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_pulse_mode(0, 2, 1, 0, 0) = 0 Then '脉冲+脉冲
            Else
                MsgBox("运动控制卡Y轴脉冲输出方式设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_pulse_mode(0, 3, 1, 0, 0) = 0 Then '脉冲+脉冲
            Else
                MsgBox("运动控制卡Z轴脉冲输出方式设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_pulse_mode(0, 4, 1, 0, 0) = 0 Then '脉冲+方向
            Else
                MsgBox("运动控制卡R轴脉冲输出方式设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop0_mode(0, 1, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡X轴stop0设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop0_mode(0, 2, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡Y轴stop0设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop0_mode(0, 3, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡Z轴stop0设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop0_mode(0, 4, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡R轴stop0设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop1_mode(0, 1, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡X轴stop1设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop1_mode(0, 2, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡Y轴stop1设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop1_mode(0, 3, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡Z轴stop1设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_stop1_mode(0, 4, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡R轴stop1设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_limit_mode(0, 1, 0, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡X轴限位开关设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_limit_mode(0, 2, 0, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡Y轴限位开关设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_limit_mode(0, 3, 0, 0, 0) = 0 Then
            Else
                MsgBox("运动控制卡Z轴限位开关设置错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_limit_mode(0, 4, 0, 0, 0) = 0 Then '旋转轴没有限位开关，设为无效
            Else
                MsgBox("运动控制卡R轴限位开关设置错误")
                MotionCord_initial = False
                Exit Function
            End If

            If adt8940a1_set_command_pos(0, 1, 0) = 0 Then
            Else
                MsgBox("运动控制卡X轴位置归零错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_command_pos(0, 2, 0) = 0 Then
            Else
                MsgBox("运动控制卡Y轴位置归零错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_command_pos(0, 3, 0) = 0 Then
            Else
                MsgBox("运动控制卡Z轴位置归零错误")
                MotionCord_initial = False
                Exit Function
            End If
            If adt8940a1_set_command_pos(0, 4, 0) = 0 Then
            Else
                MsgBox("运动控制卡R轴位置归零错误")
                MotionCord_initial = False
                Exit Function
            End If

            MotionCord_initial = True
        Else
            ' MsgBox("运动控制卡打开失败！")
            MotionCord_initial = False
        End If
    End Function
    Private Function Motion_RGoHome() As Boolean
        If adt8940a1_SetHomeMode_Ex(0, 4, 0, 0, 0, -1, 500, 400, 0) = 0 Then
        Else
            Motion_RGoHome = False
            Exit Function
        End If
        If adt8940a1_SetHomeSpeed_Ex(0, 4, 100, 2000, 200, 500, 200) = 0 Then
        Else
            Motion_RGoHome = False
            Exit Function
        End If
        If adt8940a1_HomeProcess_Ex(0, 4) = 0 Then
        Else
            Motion_RGoHome = False
            Exit Function
        End If
        Thread.Sleep(200)
        Motion_RGoHome = True
    End Function
    Private Function Motion_XGoHome() As Boolean
        If adt8940a1_SetHomeMode_Ex(0, 1, 0, 0, 0, -1, 2000, 400, 0) = 0 Then
        Else
            Motion_XGoHome = False
            Exit Function
        End If
        If adt8940a1_SetHomeSpeed_Ex(0, 1, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 500, 200) = 0 Then
        Else
            Motion_XGoHome = False
            Exit Function
        End If
        If adt8940a1_HomeProcess_Ex(0, 1) = 0 Then
        Else
            Motion_XGoHome = False
            Exit Function
        End If
        Thread.Sleep(200)
        Motion_XGoHome = True
    End Function
    Private Function Motion_YGoHome() As Boolean
        If adt8940a1_SetHomeMode_Ex(0, 2, 0, 0, 0, -1, 2000, 400, 0) = 0 Then
        Else
            Motion_YGoHome = False
            Exit Function
        End If
        If adt8940a1_SetHomeSpeed_Ex(0, 2, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 500, 200) = 0 Then
        Else
            Motion_YGoHome = False
            Exit Function
        End If
        If adt8940a1_HomeProcess_Ex(0, 2) = 0 Then
        Else
            Motion_YGoHome = False
            Exit Function
        End If
        Thread.Sleep(200)
        Motion_YGoHome = True
    End Function
    Private Function Motion_ZGoHome() As Boolean
        If adt8940a1_SetHomeMode_Ex(0, 3, 0, 0, 0, -1, 2000, 400, 0) = 0 Then
        Else
            Motion_ZGoHome = False
            Exit Function
        End If
        If adt8940a1_SetHomeSpeed_Ex(0, 3, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 500, 200) = 0 Then
        Else
            Motion_ZGoHome = False
            Exit Function
        End If
        If adt8940a1_HomeProcess_Ex(0, 3) = 0 Then
        Else
            Motion_ZGoHome = False
            Exit Function
        End If
        Thread.Sleep(200)
        Motion_ZGoHome = True
    End Function
    Private Function Motion_GoHome(ByVal Axis As Integer, ByVal LowSpeed As Long, ByVal HighSpeed As Long) As Boolean
        If adt8940a1_SetHomeMode_Ex(0, Axis, 0, 0, 0, -1, 2000, 400, 100) = 0 Then
        Else
            Motion_GoHome = False
            Exit Function
        End If
        If adt8940a1_SetHomeSpeed_Ex(0, Axis, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 200, 200) = 0 Then
        Else
            Motion_GoHome = False
            Exit Function
        End If
        If adt8940a1_HomeProcess_Ex(0, Axis) = 0 Then
        Else
            Motion_GoHome = False
            Exit Function
        End If
        Thread.Sleep(200)
        Motion_GoHome = True
    End Function
    Private Sub Motion_XYRGoHome()

        adt8940a1_SetHomeMode_Ex(0, 1, 0, 0, 0, -1, 2000, 400, 500)
        adt8940a1_SetHomeMode_Ex(0, 2, 0, 0, 0, -1, 2000, 400, 500)
        adt8940a1_SetHomeMode_Ex(0, 4, 0, 0, 0, -1, 2000, 400, 500)
        adt8940a1_SetHomeSpeed_Ex(0, 1, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 500, 200)
        adt8940a1_SetHomeSpeed_Ex(0, 2, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 500, 200)
        adt8940a1_SetHomeSpeed_Ex(0, 4, 100, Motion_HomeHighSpeed, Motion_HomeLowSpeed, 500, 200)
        adt8940a1_HomeProcess_Ex(0, 1)
        adt8940a1_HomeProcess_Ex(0, 2)
        adt8940a1_HomeProcess_Ex(0, 4)

    End Sub

    Private Function Check_XGoHomeStatus() As Boolean
        Dim Status As Integer
        Do
            Status = adt8940a1_GetHomeStatus_Ex(0, 1)
            If Status > 0 And Status <= 10 Then '回原点中
                Motion_X_GoingHome = True
                Motion_X_GoHomeFinish = False
            ElseIf Status = 0 Then '回原点完成
                Motion_X_GoingHome = False
                Motion_X_GoHomeFinish = True
            ElseIf Status < 0 Or Status > 20 Then '回原点错误
                Check_XGoHomeStatus = False
                Exit Function
            End If
            Thread.Sleep(100)
            Application.DoEvents()
        Loop Until Status = 0 Or Motion_EmStop = True
        If Status = 0 Then
            adt8940a1_set_command_pos(0, 1, 0)
            Check_XGoHomeStatus = True
        Else
            Check_XGoHomeStatus = False
        End If
    End Function
    Private Function Check_YGoHomeStatus() As Boolean
        Dim Status As Integer
        Do
            Status = adt8940a1_GetHomeStatus_Ex(0, 2)
            If Status > 0 And Status <= 10 Then '回原点中
                Motion_Y_GoingHome = True
                Motion_Y_GoHomeFinish = False
            ElseIf Status = 0 Then '回原点完成
                Motion_Y_GoingHome = False
                Motion_Y_GoHomeFinish = True
            ElseIf Status < 0 Or Status > 20 Then '回原点错误
                Check_YGoHomeStatus = False
                Exit Function
            End If
            Thread.Sleep(100)
            Application.DoEvents()
        Loop Until Status = 0 Or Motion_EmStop = True
        If Status = 0 Then
            adt8940a1_set_command_pos(0, 2, 0)
            Check_YGoHomeStatus = True
        Else
            Check_YGoHomeStatus = False
        End If
    End Function
    Private Function Check_ZGoHomeStatus() As Boolean
        Dim Status As Integer
        Do
            Status = adt8940a1_GetHomeStatus_Ex(0, 3)
            If Status > 0 And Status <= 10 Then '回原点中
                Motion_Z_GoingHome = True
                Motion_Z_GoHomeFinish = False
            ElseIf Status = 0 Then '回原点完成
                Motion_Z_GoingHome = False
                Motion_Z_GoHomeFinish = True
            ElseIf Status < 0 Or Status > 20 Then '回原点错误
                Check_ZGoHomeStatus = False
                Exit Function
            End If
            Thread.Sleep(100)
            Application.DoEvents()
        Loop Until Status = 0 Or Motion_EmStop = True
        If Status = 0 Then
            adt8940a1_set_command_pos(0, 3, 0)
            Check_ZGoHomeStatus = True
        Else
            Check_ZGoHomeStatus = False
        End If
    End Function
    Private Function Check_RGoHomeStatus() As Boolean
        Dim Status As Integer
        Do
            Status = adt8940a1_GetHomeStatus_Ex(0, 4)
            If Status > 0 And Status <= 10 Then '回原点中
                Motion_R_GoingHome = True
                Motion_R_GoHomeFinish = False
            ElseIf Status = 0 Then '回原点完成
                Motion_R_GoingHome = False
                Motion_R_GoHomeFinish = True
            ElseIf Status < 0 Or Status > 20 Then '回原点错误
                Check_RGoHomeStatus = False
                Exit Function
            End If
            Thread.Sleep(100)
            Application.DoEvents()
        Loop Until Status = 0 Or Motion_EmStop = True
        If Status = 0 Then
            adt8940a1_set_command_pos(0, 4, 0)
            Check_RGoHomeStatus = True
        Else
            Check_RGoHomeStatus = False
        End If
    End Function

    Private Function Motion_XYGo_Abs(ByVal X_Pls As Long, ByVal Y_Pls As Long, ByVal RunSpeed As Long, ByVal AccTime As Double) As Boolean
        If Motion_EmStop = False Then
            adt8940a1_symmetry_absolute_move(0, 1, X_Pls, 100, RunSpeed, AccTime / 1000)
            adt8940a1_symmetry_absolute_move(0, 2, Y_Pls, 100, RunSpeed, AccTime / 1000)
            Thread.Sleep(50)
            Application.DoEvents()
            Motion_XYGo_Abs = True
        Else
            Motion_XYGo_Abs = False
        End If
    End Function
    Private Function Wait_XYGo_AbsFinish() As Boolean
        Dim XStatus As Integer, YStatus As Integer
        Do
            adt8940a1_get_status(0, 1, XStatus)
            adt8940a1_get_status(0, 2, YStatus)
            Thread.Sleep(100)
            Application.DoEvents()
        Loop Until Motion_EmStop = True Or (XStatus = 0 And YStatus = 0)
        If Motion_EmStop = True Then
            Wait_XYGo_AbsFinish = False
        Else
            Wait_XYGo_AbsFinish = True
        End If
    End Function

    Private Function Motion_SingleAxisGo_Abs(ByVal Axis As Integer, ByVal Pls As Long, ByVal RunSpeed As Long, ByVal AccTime As Double) As Boolean
        If Motion_EmStop = False Then
            adt8940a1_symmetry_absolute_move(0, Axis, Pls, 100, RunSpeed, AccTime / 1000)
            Thread.Sleep(50)
            Application.DoEvents()
            Motion_SingleAxisGo_Abs = True
        Else
            Motion_SingleAxisGo_Abs = False
        End If
    End Function
    Private Function Wait_SingAxisG0_AbsFinish(ByVal Axis As Integer) As Boolean
        Dim Status As Integer
        Do
            adt8940a1_get_status(0, Axis, Status)
            Thread.Sleep(100)
            Application.DoEvents()
        Loop Until Motion_EmStop = True Or Status = 0
        If Motion_EmStop = True Then
            Wait_SingAxisG0_AbsFinish = False
        Else
            Wait_SingAxisG0_AbsFinish = True
        End If
    End Function

    Private Sub Motion_Continue(ByVal Axis As Integer, ByVal RunSpeed As Long, ByVal Dir As Integer) 'dir=0 正向，dir=1负向
        If Motion_EmStop = False Then
            If RunSpeed < 100 Then
                RunSpeed = 100
            End If
            adt8940a1_set_startv(0, Axis, 100)
            adt8940a1_set_acc(0, Axis, 1000)
            adt8940a1_set_speed(0, Axis, RunSpeed)
            adt8940a1_continue_move(0, Axis, Dir)
        End If
    End Sub
    Private Sub Motion_Step(ByVal Axis As Integer, ByVal Pls As Long, ByVal RunSpeed As Long)
        If Motion_EmStop = False Then
            adt8940a1_symmetry_relative_move(0, Axis, Pls, 500, RunSpeed, 0.1)
        Else

        End If
    End Sub
    Private Sub Motion_DecStop(ByVal Axis As Integer)
        adt8940a1_dec_stop(0, Axis)
    End Sub
    Private Sub loadPalletButton()
        Dim WidthAdd As Integer = 31
        Dim HeightAdd As Integer = 14
        '  CheckForIllegalCrossThreadCalls = False
        For i = 0 To 9
            For j = 0 To 9
                BasePalletButton(i, j) = New Button
                BasePalletButton(i, j).BackColor = Color.Lime
                BasePalletButton(i, j).Size = Button69.Size
                BasePalletButton(i, j).FlatStyle = FlatStyle.Flat
                Dim Positon As Point
                Positon.X = Button69.Location.X + j * WidthAdd
                Positon.Y = Button69.Location.Y + i * HeightAdd
                BasePalletButton(i, j).Location = Positon
                Me.GroupBox8.Controls.Add(BasePalletButton(i, j))
                BasePalletButton(i, j).BringToFront()
            Next
        Next
        For i = 0 To 9
            For j = 0 To 9
                ButtonPalletButton(i, j) = New Button
                ButtonPalletButton(i, j).BackColor = Color.Lime
                ButtonPalletButton(i, j).Size = Button89.Size
                ButtonPalletButton(i, j).FlatStyle = FlatStyle.Flat
                Dim Positon As Point
                Positon.X = Button89.Location.X + j * WidthAdd
                Positon.Y = Button89.Location.Y + i * HeightAdd
                ButtonPalletButton(i, j).Location = Positon
                Me.GroupBox8.Controls.Add(ButtonPalletButton(i, j))
                ButtonPalletButton(i, j).BringToFront()
            Next
        Next
        If DisplayPallet.IsBusy = False Then
            DisplayPallet.RunWorkerAsync()
        End If
    End Sub
    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        hw = Diagnostics.Process.GetProcessesByName(Diagnostics.Process.GetCurrentProcess.ProcessName).Length
        If hw > 1 Then
            MessageBox.Show("软件已经开启，请勿重复打开！")
            System.Environment.Exit(0)
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        CheckForIllegalCrossThreadCalls = False
        With ContextMenuStrip1
            '  .Items.Add(icoMenuItem2)
            .Items.Add(icoMenuItem)
        End With

        ComboBox2.SelectedIndex = 0
        ComboBox4.SelectedIndex = 0
        ComboBox8.SelectedIndex = 0
        ComboBox10.SelectedIndex = 0
        ComboBox9.SelectedIndex = 0
        RadioButton1.Checked = True
        RadioButton4.Checked = True
        AppPath = Application.StartupPath
        ParamfileName = AppPath & "\Pama.ini"
        RobotPamaFile = AppPath & "\R1RobotCalibration.ini"
        PointsPath = AppPath & "\Points.ini"
        MotionPamaPath = AppPath & "\MotionPama.ini"
        VisionPamaPath = AppPath & "\VisionPama.ini"
        GroupBox8.Location = TabControl2.Location
        GroupBox8.BringToFront()
        GroupBox8.Visible = True
        Call loadPalletButton()
        Call ReadVisionPama()
        Call ReadRobotPoints()
        Call ReadMotionPama()
        Call ReadImagePama()

        ' DataGridView1.AllowUserToAddRows = False
        ' DataGridView1.AllowUserToDeleteRows = False
        If MotionCord_initial() = True Then
            If Motion_ReadIO.IsBusy = False Then
                Motion_ReadIO.RunWorkerAsync() '读取IO线程
                Alam.RunWorkerAsync()
                EmergyStop.RunWorkerAsync()
            End If
        Else
            MsgBox("运动控制卡初始化失败！")
            If IsDebug = 0 Then
                End
            End If
        End If
        Form2Window = HWindowControl1.HalconWindow
        HOperatorSet.GenEmptyObj(Form2Image)
        HOperatorSet.GenEmptyObj(R1Down_Image)
        HOperatorSet.GenEmptyObj(R2Down_Image)
        'HOperatorSet.GenEmptyObj(Form2Image)
        Me.UseWaitCursor = False
        Me.Cursor = Cursors.Default
        ImageOpen = False
        r1 = New HTuple(0)
        r2 = New HTuple(0)
        c1 = New HTuple(0)
        c2 = New HTuple(0)
        Dim m As Integer ', j As Integer

        For m = 0 To 4
            If OpenR1DownCamera(CameraName, Vision_ExTime2, True) = True Then
                If R1DownGrabImage() = True Then
                Else
                    MsgBox("上相机打开失败！", MsgBoxStyle.OkOnly, "错误")
                    If IsDebug = 0 Then
                        End
                    End If
                End If
                Exit For
            Else
                If m = 4 Then
                    MsgBox("上相机打开失败！", MsgBoxStyle.OkOnly, "错误")
                    If IsDebug = 0 Then
                        End
                    End If
                End If
            End If
        Next
        For m = 0 To 4
            If OpenR2DownCamera(CameraName_2, Down_Vision_ExpTime) = True Then
                If R2DownGrabImage() = True Then
                Else
                    MsgBox("下相机打开失败！", MsgBoxStyle.OkOnly, "错误")
                    If IsDebug = 0 Then
                        End
                    End If
                End If
                Exit For
            Else
                If m = 4 Then
                    MsgBox("下相机打开失败！", MsgBoxStyle.OkOnly, "错误")
                    If IsDebug = 0 Then
                        End
                    End If
                End If
            End If
        Next

        MovingButtonNGImageTemp = "D:\不良图片\移动按键"
        DownButtonNGImageTemp = "D:\不良图片\底部按键"
        BaseNGImageTemp = "D:\不良图片\底部按键"
        ' GetCameraInfo()

        Reset.WorkerSupportsCancellation = True
        AutoRun.WorkerSupportsCancellation = True
        AutoRun.WorkerReportsProgress = True
        DrawMode = 0
        Me.Cursor = Cursors.Arrow
        'Dim aa As Point
        'aa.X = 1
        'aa.Y = 23
        '' Form3.Show()
        'Form3.Location = aa

    End Sub
    Private Sub CloseCamera(ByVal AcqHandle As HTuple)
        Try
            HOperatorSet.CloseFramegrabber(AcqHandle)
        Catch ex As Exception
            ' MsgBox(ex.Message)
        End Try
    End Sub


    Private Function OpenR1DownCamera(ByVal CameraName As String, ByVal ExposureTime As Long, ByVal IsOldCamera As Boolean) As Boolean
        Try
            HOperatorSet.GenEmptyObj(Form2Image)
            HOperatorSet.OpenFramegrabber(New HTuple("GigEVision"), New HTuple(0), New HTuple(0),
                New HTuple(0), New HTuple(0), New HTuple(0), New HTuple(0), New HTuple("progressive"),
                New HTuple(-1), New HTuple("default"), New HTuple(-1), New HTuple("false"),
                New HTuple("default"), New HTuple(CameraName),
                New HTuple(0), New HTuple(-1), R1Down_AcqHandle)
            If IsOldCamera = False Then
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("GainAuto"), New HTuple("Off"))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("Gain"), New HTuple(0))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("AcquisitionFrameRate"), New HTuple(10))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("ExposureAuto"), New HTuple("Off"))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("PixelFormat"), New HTuple("BayerGR8"))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("ExposureTime"), New HTuple(ExposureTime))
            Else
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("FPS"), New HTuple(14))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("Gain"), New HTuple(0))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("PixelFormat"), New HTuple("Mono8"))
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("ExposureTime"), New HTuple(ExposureTime))
            End If
            ' HOperatorSet.GrabImageStart(R1Down_AcqHandle, New HTuple(-1))
            Form2Image.Dispose()
            R1DownCameraOpen = True
            OpenR1DownCamera = True
        Catch ex As Exception
            OpenR1DownCamera = False
            R1DownCameraOpen = False
            'MsgBox(ex.Message)
        End Try
    End Function
    Private Function OpenR2DownCamera(ByVal CameraName As String, ByVal ExposureTime As Long) As Boolean
        Try
            HOperatorSet.GenEmptyObj(Form2Image)
            HOperatorSet.OpenFramegrabber(New HTuple("GigEVision"), New HTuple(0), New HTuple(0),
                New HTuple(0), New HTuple(0), New HTuple(0), New HTuple(0), New HTuple("progressive"),
                New HTuple(-1), New HTuple("default"), New HTuple(-1), New HTuple("false"),
                New HTuple("default"), New HTuple(CameraName),
                New HTuple(0), New HTuple(-1), R2Down_AcqHandle)

            HOperatorSet.SetFramegrabberParam(R2Down_AcqHandle, New HTuple("AcquisitionFrameRate"), New HTuple(10))
            HOperatorSet.SetFramegrabberParam(R2Down_AcqHandle, New HTuple("Gain"), New HTuple(0))
            HOperatorSet.SetFramegrabberParam(R2Down_AcqHandle, New HTuple("PixelFormat"), New HTuple("Mono8"))
            HOperatorSet.SetFramegrabberParam(R2Down_AcqHandle, New HTuple("ExposureTime"), New HTuple(ExposureTime))

            ' HOperatorSet.GrabImageStart(R1Down_AcqHandle, New HTuple(-1))
            Form2Image.Dispose()
            R2DownCameraOpen = True
            OpenR2DownCamera = True
        Catch ex As Exception
            OpenR2DownCamera = False
            R2DownCameraOpen = False
            '   MsgBox(ex.Message)
        End Try
    End Function
    Private Function R1DownGrabImage() As Boolean
        'If MovingCameraOpen = True Then
        Dim ImageAcq As HObject = Nothing

        Try
            HOperatorSet.GenEmptyObj(ImageAcq)
            ImageAcq.Dispose()
            R1Down_Image.Dispose()
            'HOperatorSet.GrabImageAsync(ImageAcq, CameraHandle, New HTuple(-1))
            HOperatorSet.GrabImage(R1Down_Image, R1Down_AcqHandle)
            HOperatorSet.GetImageSize(R1Down_Image, hv_Width, hv_Height)
            HOperatorSet.SetPart(Form2Window, -0, -0, hv_Height, hv_Width)

            ' HOperatorSet.CopyImage(ImageAcq, R1Down_Image)
            HOperatorSet.DispObj(R1Down_Image, Form2Window)
            ImageAcq.Dispose()
            Return True
            Exit Function
        Catch ex As Exception
            Return False
        End Try
        'Else
        'Return False
        'End If
    End Function
    Private Function R2DownGrabImage() As Boolean
        'If MovingCameraOpen = True Then
        ' Dim ImageAcq As HObject = Nothing

        Try
            'HOperatorSet.GenEmptyObj(ImageAcq)
            'ImageAcq.Dispose()
            R2Down_Image.Dispose()
            'HOperatorSet.GrabImageAsync(ImageAcq, CameraHandle, New HTuple(-1))
            HOperatorSet.GrabImage(R2Down_Image, R2Down_AcqHandle)
            HOperatorSet.GetImageSize(R2Down_Image, hv_Width, hv_Height)
            HOperatorSet.SetPart(Form2Window, -0, -0, hv_Height, hv_Width)

            ' HOperatorSet.Rgb1ToGray(ImageAcq, R2Down_Image)
            '   HOperatorSet.CopyImage(ImageAcq, R2Down_Image)
            HOperatorSet.DispObj(R2Down_Image, Form2Window)
            ' ImageAcq.Dispose()
            Return True
            Exit Function
        Catch ex As Exception
            Return False
        End Try
        'Else
        'Return False
        'End If
    End Function
    Public Sub R1DownChangeExTime(ByVal ImageHandle As HObject, ByVal ExposureTime As Long)
        Try
            If R1DownCameraOpen = True Then
                HOperatorSet.SetFramegrabberParam(R1Down_AcqHandle, New HTuple("ExposureTime"), New HTuple(ExposureTime))
                ImageHandle.Dispose()
                HOperatorSet.GrabImage(ImageHandle, R1Down_AcqHandle)
                ImageHandle.Dispose()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub R2DownChangeExTime(ByVal ImageHandle As HObject, ByVal ExposureTime As Long)
        Try
            If R2DownCameraOpen = True Then
                HOperatorSet.SetFramegrabberParam(R2Down_AcqHandle, New HTuple("ExposureTime"), New HTuple(ExposureTime))
                ImageHandle.Dispose()
                HOperatorSet.GrabImage(ImageHandle, R2Down_AcqHandle)
                ImageHandle.Dispose()
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            OpenFileDialog1.Filter = "Bmp Image(*.bmp)|*.bmp|Png Image(*.png)|*.png|Jpeg Image(*.jpg)|*.jpg|All Files(*.*)|*.*"
            OpenFileDialog1.FileName = ""
            Dim filepath As String = Nothing
            If (OpenFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK) Then
                filepath = OpenFileDialog1.FileName
                Form2Image.Dispose()
                HOperatorSet.ReadImage(Form2Image, (New HTuple(filepath)))
                HOperatorSet.GetImageSize(Form2Image, hv_Width, hv_Height) '获取图像尺寸
                If (r1.D = 0 And c2.D = 0 And r2.D = 0 And c1.D = 0) Then
                    HOperatorSet.SetPart(Form2Window, -0, -0, hv_Height, hv_Width)
                Else
                    HOperatorSet.SetPart(Form2Window, r1, c1, r2, c2)
                End If
                HOperatorSet.Rgb1ToGray(Form2Image, Form2Image)
                HOperatorSet.DispObj(Form2Image, Form2Window) '在hv_WindowHandle句柄窗口中显示图像
                ' Call ProImage()
                ImageOpen = True
                Button58.Enabled = False
                Button59.Enabled = False
                Button64.Enabled = False
                Button53.Enabled = False
                Button54.Enabled = False
            End If
            Exit Sub
        Catch aa As Exception
            MsgBox(aa.Message)
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim PicPath As String
        Dim FileType As String
        Try
            SaveFileDialog1.Filter = "Bmp Image(*.bmp)|*.bmp|Jpeg Image(*.jpg)|*.jpg|Png Image(*.png)|*.png"
            If SaveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            PicPath = SaveFileDialog1.FileName
            'TextBox56.Text = PicPath
            FileType = Microsoft.VisualBasic.Right((PicPath), 3)
            HOperatorSet.WriteImage(Form2Image, FileType, 0, Replace(PicPath, "\", "/"))
            Exit Sub
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        On Error GoTo err

        'Call Form1.R1MovingChangeExTime(Form2Image, CLng(TextBox13.Text))
        Form2Image.Dispose()
        Select Case TabControl1.SelectedIndex
            Case 0
                'R1DownChangeExTime(R1Down_Image, CLng(TextBox28.Text))
                If R1DownGrabImage() = True Then
                    HOperatorSet.CopyImage(R1Down_Image, Form2Image) '在hv_WindowHandle句柄窗口中显示图像
                End If
            Case 1
                ' R2DownChangeExTime(R2Down_Image, CLng(TextBox29.Text))
                If R2DownGrabImage() = True Then
                    HOperatorSet.CopyImage(R2Down_Image, Form2Image) '在hv_WindowHandle句柄窗口中显示图像
                End If
            Case 2
                ' R1DownChangeExTime(R1Down_Image, CLng(TextBox102.Text))
                If R1DownGrabImage() = True Then
                    HOperatorSet.CopyImage(R1Down_Image, Form2Image) '在hv_WindowHandle句柄窗口中显示图像
                End If
        End Select
        HOperatorSet.DispObj(Form2Image, Form2Window) '在hv_WindowHandle句柄窗口中显示图像

        If TabControl2.SelectedIndex = 0 And TabControl4.SelectedIndex = 3 Then
            If DisplayBase = True Then
                HOperatorSet.GenEmptyObj(BaseCross)
                BaseCross.Dispose()
                HOperatorSet.GenCrossContourXld(BaseCross, New HTuple(CDbl(TextBox21.Text)), New HTuple(CDbl(TextBox17.Text)), New HTuple(2592), New HTuple(0))
                HOperatorSet.DispObj(BaseCross, Form2Window)
            End If

            If CheckBox9.Checked = True Then
                Dim position As CenterPiexl
                position = Findcircle.SpokeCircle(Form2Image, False)
                TextBox16.Text = Format(position.X, "0.000")
                TextBox20.Text = Format(position.Y, "0.000")
            End If
            If CheckBox8.Checked = True Then
                Dim position As CenterPiexl
                position = Findcircle.SpokeCircle(Form2Image, False)
                TextBox19.Text = Format(position.X, "0.000")
                TextBox18.Text = Format(position.Y, "0.000")
            End If



        End If
        ImageOpen = True
        Button58.Enabled = False
        Button59.Enabled = False
        Button64.Enabled = False
        Button53.Enabled = False
        Button54.Enabled = False

        Exit Sub
err:
        Timer1.Enabled = False
        MsgBox("采集图像失败！", MsgBoxStyle.OkOnly, "错误")
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Try
            'On Error Resume Next
            '  Call R1DownChangeExTime(Form2Image, CLng(TextBox109.Text))
            Form2Image.Dispose()
            Select Case TabControl1.SelectedIndex
                Case 0
                    R1DownChangeExTime(R1Down_Image, CLng(TextBox28.Text))
                    If R1DownGrabImage() = True Then
                        'Form2Image.Dispose()
                        HOperatorSet.CopyImage(R1Down_Image, Form2Image) '在hv_WindowHandle句柄窗口中显示图像
                    End If
                Case 1
                    R2DownChangeExTime(R2Down_Image, CLng(TextBox29.Text))
                    If R2DownGrabImage() = True Then
                        'Form2Image.Dispose()
                        HOperatorSet.CopyImage(R2Down_Image, Form2Image) '在hv_WindowHandle句柄窗口中显示图像
                    End If
                Case 2
                    R1DownChangeExTime(R1Down_Image, CLng(TextBox102.Text))
                    If R1DownGrabImage() = True Then
                        ' Form2Image.Dispose()
                        HOperatorSet.CopyImage(R1Down_Image, Form2Image) '在hv_WindowHandle句柄窗口中显示图像
                    End If
            End Select
            HOperatorSet.DispObj(Form2Image, Form2Window) '在hv_WindowHandle句柄窗口中显示图像
            Button58.Enabled = False
            Button59.Enabled = False
            Button64.Enabled = False
            Button53.Enabled = False
            Button54.Enabled = False
            ImageOpen = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Timer1.Enabled = False Then
            Timer1.Enabled = True
        Else
            Timer1.Enabled = False
        End If
    End Sub

    Private Sub HWindowControl1_HMouseDown(ByVal sender As Object, ByVal e As HalconDotNet.HMouseEventArgs) Handles HWindowControl1.HMouseDown

    End Sub

    Private Sub HWindowControl1_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles HWindowControl1.MouseMove
        Dim button_state As Integer
        Dim GrayValue As HalconDotNet.HTuple = Nothing
        If ImageOpen = True Then
            Try
                HOperatorSet.GetMposition(Form2Window, mposition_row, mposition_col, button_state)
                HOperatorSet.GetGrayval(Form2Image, mposition_row, mposition_col, GrayValue)
                TextBox52.Text = mposition_row
                TextBox55.Text = mposition_col
                TextBox63.Text = GrayValue.I
            Catch ex As Exception
                TextBox52.Text = 0
                TextBox55.Text = 0
                TextBox63.Text = 0
            End Try
        End If
    End Sub

    Private Sub HWindowControl1_MouseWheel(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles HWindowControl1.MouseWheel
        Dim Zoom As Double = 1.0
        Dim ZoomOrg As Double = 1.0
        Dim ZoomTrans As Double = 1.0
        Dim Row1 As HTuple = Nothing, Col1 As HTuple = Nothing, Row2 As HTuple = Nothing, Col2 As HTuple = Nothing
        Dim Ro As HTuple = Nothing, Co As HTuple = Nothing, button1 As HTuple = Nothing, RowShif As HTuple = Nothing, ColShif As HTuple = Nothing
        Dim ht As HTuple = Nothing, wt As HTuple = Nothing
        Try
            If ImageOpen = True Then
                If e.Delta > 0 Then '放大
                    HOperatorSet.GetMposition(Form2Window, Ro, Co, button1)
                    If Zoom > 32 Then
                        Zoom = 32
                    Else
                        Zoom = Zoom + 0.2
                    End If
                    ZoomTrans = Zoom / ZoomOrg
                    ZoomOrg = Zoom
                    RowShif = 0
                    ColShif = 0
                    HOperatorSet.GetPart(Form2Window, Row1, Col1, Row2, Col2)
                    ht = Row2 - Row1
                    wt = Col2 - Col1
                    r1 = (Row1 + ((1 - (1.0 / ZoomTrans)) * (Ro - Row1))) - (RowShif / ZoomTrans)
                    c1 = (Col1 + ((1 - (1.0 / ZoomTrans)) * (Co - Col1))) - (ColShif / ZoomTrans)
                    r2 = r1 + (ht / ZoomTrans)
                    c2 = c1 + (wt / ZoomTrans)
                    HOperatorSet.SetPart(Form2Window, r1, c1, r2, c2)
                    HOperatorSet.ClearWindow(Form2Window)
                    HOperatorSet.DispObj(Form2Image, Form2Window)
                    System.Threading.Thread.Sleep(300)
                    Application.DoEvents()


                ElseIf e.Delta < 0 Then '缩小
                    HOperatorSet.GetMposition(Form2Window, Ro, Co, button1)
                    If Zoom < 1 / 16 Then
                        Zoom = 1 / 32
                    Else
                        Zoom = Zoom / 1.2
                    End If
                    ZoomTrans = Zoom / ZoomOrg
                    ZoomOrg = Zoom
                    RowShif = 0
                    ColShif = 0
                    HOperatorSet.GetPart(Form2Window, Row1, Col1, Row2, Col2)
                    ht = Row2 - Row1
                    wt = Col2 - Col1
                    r1 = (Row1 + ((1 - (1.0 / ZoomTrans)) * (Ro - Row1))) - (RowShif / ZoomTrans)
                    c1 = (Col1 + ((1 - (1.0 / ZoomTrans)) * (Co - Col1))) - (ColShif / ZoomTrans)
                    r2 = r1 + (ht / ZoomTrans)
                    c2 = c1 + (wt / ZoomTrans)
                    HOperatorSet.SetPart(Form2Window, r1, c1, r2, c2)
                    HOperatorSet.ClearWindow(Form2Window)
                    HOperatorSet.DispObj(Form2Image, Form2Window)
                    System.Threading.Thread.Sleep(300)
                    Application.DoEvents()

                End If
            End If
        Catch ex As Exception
            'HOperatorSet.ClearWindow(Form2Window)
            'HOperatorSet.SetPart(Form2Window, -0, -0, hv_Height, hv_Width)
            ''HOperatorSet.Rgb1ToGray(Shell2_Image, Shell2_Image)
            'HOperatorSet.DispObj(Form2Image, Form2Window) '在hv_WindowHandle句柄窗口中显示图像
            ' MsgBox("缩放图像错误！")
        End Try
    End Sub

    Public Function WriteParam(ByVal Section As String, ByVal AppName As String, ByVal lpDefault As String, ByVal FileName As String) As Long
        WriteParam = WritePrivateProfileString(Section, AppName, lpDefault, FileName)
    End Function

    Private Function OpenBaseImage(ByVal Name As String) As Boolean
        Try
            Dim filepath As String
            filepath = AppPath & "/" & Name & ".bmp"
            HOperatorSet.ReadImage(Form2Image, (New HTuple(filepath)))
            HOperatorSet.GetImageSize(Form2Image, hv_Width, hv_Height) '获取图像尺寸
            HOperatorSet.SetPart(Form2Window, -0, -0, hv_Height, hv_Width)
            'HOperatorSet.Rgb1ToGray(Shell2_Image, Shell2_Image)
            HOperatorSet.DispObj(Form2Image, Form2Window) '在hv_WindowHandle句柄窗口中显示图像
            OpenBaseImage = True
        Catch ex As Exception
            OpenBaseImage = False
            MsgBox("基准图像打开失败！")
        End Try
    End Function
    Private Function GrabImage(ByVal CameraHandle As HTuple, ByVal ClearImage As Boolean) As Boolean
        'If MovingCameraOpen = True Then
        Dim ImageAcq As HObject = Nothing

        ' Try
        HOperatorSet.GenEmptyObj(ImageAcq)

        ImageAcq.Dispose()
        'HOperatorSet.GrabImageAsync(ImageAcq, CameraHandle, New HTuple(-1))
        HOperatorSet.GrabImage(ImageAcq, CameraHandle)
        HOperatorSet.GetImageSize(ImageAcq, hv_Width, hv_Height)
        TextBox52.Text = hv_Height.I
        TextBox55.Text = hv_Width.I
        If (r1.D = 0 And c2.D = 0 And r2.D = 0 And c1.D = 0) Then
            HOperatorSet.SetPart(Form2Window, -0, -0, hv_Height, hv_Width)
        Else
            HOperatorSet.SetPart(Form2Window, r1, c1, r2, c2)
        End If
        Form2Image.Dispose()
        HOperatorSet.Rgb1ToGray(ImageAcq, Form2Image)
        ' HOperatorSet.DispObj(Form2Image, Form2Window)
        ImageAcq.Dispose()
        If ClearImage = True Then
            Form2Image.Dispose()
        End If

        Return True
        Exit Function
        'Catch ex As Exception
        '    Return False
        'End Try
        'Else
        'Return False
        'End If
    End Function
    Private Function SaveBaseImage(ByVal Name As String) As Boolean
        Dim filepath As String
        Dim img As HalconDotNet.HTuple = Nothing
        Dim filetype As String
        filetype = "bmp"
        filepath = AppPath & "\" & Name & ".bmp"
        Try
            HOperatorSet.WriteImage(Form2Image, filetype, 0, Replace(filepath, "\", "/"))
            SaveBaseImage = True
        Catch ex As Exception
            SaveBaseImage = False
            MsgBox("注册基准图像失败！")
        End Try
    End Function

    'Private Sub GetCameraInfo()
    '    Try
    '        Dim CameraInfo As HTuple = Nothing, DeviceList As HTuple = Nothing
    '        HOperatorSet.InfoFramegrabber(New HTuple("GigEVision"), New HTuple("device"), CameraInfo, DeviceList)
    '        ComboBox1.Items.Clear()
    '        If DeviceList.Length > 0 Then
    '            ReDim CameraList(DeviceList.Length)
    '            For i = 0 To DeviceList.Length - 1
    '                CameraList(i) = DeviceList.Item(i).S
    '                ComboBox1.Items.Add(CameraList(i))
    '            Next
    '            ComboBox1.SelectedIndex = 0
    '            Button6.Enabled = True
    '            '   CheckBox20.Enabled = True
    '        Else
    '            ComboBox1.Text = ""
    '            '  CheckBox12.Enabled = False
    '            '  CheckBox20.Enabled = False
    '            Button3.Enabled = False
    '            Button6.Enabled = False
    '            ComboBox1.Items.Clear()
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try

    'End Sub
    Private Function DrawCircleROI(ByVal ROIName As String) As Boolean
        Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_CenterR As HTuple = Nothing
        Dim holeROI1 As HObject = Nothing

        Try
            HOperatorSet.GenEmptyObj(holeROI1)
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
            HOperatorSet.DrawCircle(Form2Window, hv_CenterY, hv_CenterX, hv_CenterR)
            holeROI1.Dispose()
            HOperatorSet.GenCircle(holeROI1, hv_CenterY, hv_CenterX, hv_CenterR)
            HOperatorSet.SetColor(Form2Window, New HTuple("green"))
            HOperatorSet.DispObj(holeROI1, Form2Window)
            HOperatorSet.WriteRegion(holeROI1, New HTuple(AppPath & "\" & ROIName))
            holeROI1.Dispose()
            DrawCircleROI = True
        Catch ex As Exception

            DrawCircleROI = False
            MsgBox(ex.Message)
        End Try
    End Function
    Private Function DrawAnnular(ByVal ROIName As String) As Boolean
        Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_CenterR As HTuple = Nothing
        Dim hv_CenterX2 As HTuple = Nothing, hv_CenterY2 As HTuple = Nothing, hv_CenterR2 As HTuple = Nothing
        Dim holeROI1 As HObject = Nothing, holeROI2 As HObject = Nothing, DifferenceROI As HObject = Nothing
        HOperatorSet.GenEmptyObj(holeROI1)
        HOperatorSet.GenEmptyObj(holeROI2)
        HOperatorSet.GenEmptyObj(DifferenceROI)
        Try
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
            HOperatorSet.DrawCircle(Form2Window, hv_CenterY, hv_CenterX, hv_CenterR)
            holeROI1.Dispose()
            HOperatorSet.GenCircle(holeROI1, hv_CenterY, hv_CenterX, hv_CenterR)
            HOperatorSet.SetColor(Form2Window, New HTuple("green"))
            HOperatorSet.DispObj(holeROI1, Form2Window)
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.DrawCircleMod(Form2Window, hv_CenterY, hv_CenterX, hv_CenterR.TupleAdd(New HTuple(100)), hv_CenterY2, _
            hv_CenterX2, hv_CenterR2)
            holeROI2.Dispose()
            HOperatorSet.GenCircle(holeROI2, hv_CenterY2, hv_CenterX2, hv_CenterR2)
            HOperatorSet.SetColor(Form2Window, New HTuple("green"))
            HOperatorSet.DispObj(holeROI2, Form2Window)
            DifferenceROI.Dispose()
            HOperatorSet.Difference(holeROI2, holeROI1, DifferenceROI)
            HOperatorSet.WriteRegion(DifferenceROI, New HTuple(AppPath & "\" & ROIName))
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Private Function DrawRaRECTROI(ByVal ROIName As String) As Boolean
        Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_Phi2 As HTuple = Nothing, hv_Len1 As HTuple = Nothing, hv_Len2 As HTuple = Nothing
        Dim holeROI1 As HObject = Nothing

        HOperatorSet.GenEmptyObj(holeROI1)
        Try
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
            HOperatorSet.DrawRectangle2(Form2Window, hv_CenterY, hv_CenterX, hv_Phi2, hv_Len1, hv_Len2)
            holeROI1.Dispose()
            HOperatorSet.GenRectangle2(holeROI1, hv_CenterY, hv_CenterX, hv_Phi2, hv_Len1, hv_Len2)
            HOperatorSet.SetColor(Form2Window, New HTuple("green"))
            HOperatorSet.DispObj(holeROI1, Form2Window)
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.WriteRegion(holeROI1, New HTuple(AppPath & "\" & ROIName))
            holeROI1.Dispose()
            DrawRaRECTROI = True
        Catch ex As Exception
            DrawRaRECTROI = False
            MsgBox(ex.Message)

        End Try
    End Function
    Private Function DrawRECTROI(ByVal ROIName As String) As Boolean
        Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_Phi2 As HTuple = Nothing, hv_Len1 As HTuple = Nothing, hv_Len2 As HTuple = Nothing
        Dim holeROI1 As HObject = Nothing

        HOperatorSet.GenEmptyObj(holeROI1)
        Try
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
            HOperatorSet.DrawRectangle1(Form2Window, hv_CenterY, hv_CenterX, hv_Len1, hv_Len2)
            holeROI1.Dispose()
            HOperatorSet.GenRectangle1(holeROI1, hv_CenterY, hv_CenterX, hv_Len1, hv_Len2)
            HOperatorSet.SetColor(Form2Window, New HTuple("green"))
            HOperatorSet.DispObj(holeROI1, Form2Window)
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.WriteRegion(holeROI1, New HTuple(AppPath & "\" & ROIName))
            holeROI1.Dispose()
            DrawRECTROI = True
        Catch ex As Exception
            DrawRECTROI = False
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub TextBox102_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox102.LostFocus
        If CameraOpen = True Then
            R1DownChangeExTime(Form2Image, CLng(TextBox102.Text))
        End If
        WriteParam("Camera", "ExpTime", CLng(TextBox102.Text), ParamfileName)
        CameraExptime = CLng(TextBox102.Text)
    End Sub

    Private Sub TextBox102_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox102.TextChanged

    End Sub
    Private Sub Button35_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button35.Click

        PixelX(0) = TextBox37.Text
        PixelY(0) = TextBox38.Text
        PixelX(1) = TextBox40.Text
        PixelY(1) = TextBox39.Text
        PixelX(2) = TextBox44.Text
        PixelY(2) = TextBox43.Text
        PixelX(3) = TextBox42.Text
        PixelY(3) = TextBox41.Text
        PixelX(4) = TextBox48.Text
        PixelY(4) = TextBox47.Text
        PixelX(5) = TextBox46.Text
        PixelY(5) = TextBox45.Text
        PixelX(6) = TextBox53.Text
        PixelY(6) = TextBox51.Text
        PixelX(7) = TextBox50.Text
        PixelY(7) = TextBox49.Text
        PixelX(8) = TextBox58.Text
        PixelY(8) = TextBox57.Text
        For i = 0 To 8
            WriteParam("RobotCalibration", "PixelX" & CStr(i + 1), PixelX(i), RobotPamaFile)
            WriteParam("RobotCalibration", "PixelY" & CStr(i + 1), PixelY(i), RobotPamaFile)
        Next
        ' Call ReadVisionPama()
    End Sub

    Private Sub Button34_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button34.Click

        RobotX(0) = TextBox75.Text
        RobotY(0) = TextBox74.Text
        RobotX(1) = TextBox73.Text
        RobotY(1) = TextBox72.Text
        RobotX(2) = TextBox71.Text
        RobotY(2) = TextBox70.Text
        RobotX(3) = TextBox69.Text
        RobotY(3) = TextBox68.Text
        RobotX(4) = TextBox67.Text
        RobotY(4) = TextBox66.Text
        RobotX(5) = TextBox65.Text
        RobotY(5) = TextBox64.Text
        RobotX(6) = TextBox62.Text
        RobotY(6) = TextBox61.Text
        RobotX(7) = TextBox60.Text
        RobotY(7) = TextBox59.Text
        RobotX(8) = TextBox56.Text
        RobotY(8) = TextBox54.Text
        RobotBaseX = TextBox77.Text
        RobotBaseY = TextBox76.Text
        UseBase = True
        For i = 0 To 8
            WriteParam("RobotCalibration", "RobotX" & CStr(i + 1), RobotX(i), RobotPamaFile)
            WriteParam("RobotCalibration", "RobotY" & CStr(i + 1), RobotY(i), RobotPamaFile)
        Next
        WriteParam("RobotCalibration", "BaseX", RobotBaseX, RobotPamaFile)
        WriteParam("RobotCalibration", "BaseY", RobotBaseY, RobotPamaFile)
        WriteParam("RobotCalibration", "UseBase", UseBase, RobotPamaFile)
        'Call ReadVisionPama()

    End Sub

    Private Sub GroupBox5_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub RadioButton1_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If ImageOpen = True Then
            HOperatorSet.DispObj(Form2Image, Form2Window)
        End If

    End Sub

    Private Sub RadioButton2_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If ImageOpen = True Then
            HOperatorSet.DispObj(Form2Image, Form2Window)
        End If
    End Sub
    Private Sub Button36_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button36.Click
        Cameraf = 25
        CameraSensorSize = 2.2
        CameraInstallMode = 2
        CameraWidth = 2592
        CameraHeight = 1944

        WriteParam("RobotCalibration", "f", Cameraf, RobotPamaFile)
        WriteParam("RobotCalibration", "size", CameraSensorSize, RobotPamaFile)
        WriteParam("RobotCalibration", "mode", CameraInstallMode, RobotPamaFile)
        WriteParam("RobotCalibration", "Width", CameraWidth, RobotPamaFile)
        WriteParam("RobotCalibration", "Height", CameraHeight, RobotPamaFile)


        If CameraInstallMode = 3 Or CameraInstallMode = 5 Then

            If HandEyeCalibration.PointsCalibration = True Then
                TextBox96.Text = RobotAvgOffsetX
                TextBox99.Text = RobotMaxOffsetX
                TextBox97.Text = RobotAvgOffsetY
                TextBox98.Text = RobotMaxOffsetY
                TextBox80.Text = RobotTransX(0)
                TextBox82.Text = RobotTransY(0)
                TextBox85.Text = RobotTransX(1)
                TextBox86.Text = RobotTransY(1)
                TextBox89.Text = RobotTransX(2)
                TextBox90.Text = RobotTransY(2)
                TextBox93.Text = RobotTransX(3)
                TextBox94.Text = RobotTransY(3)
                TextBox78.Text = RobotTransX(4)
                TextBox95.Text = RobotTransY(4)
                TextBox92.Text = RobotTransX(5)
                TextBox91.Text = RobotTransY(5)
                TextBox88.Text = RobotTransX(6)
                TextBox87.Text = RobotTransY(6)
                TextBox84.Text = RobotTransX(7)
                TextBox83.Text = RobotTransY(7)
                TextBox81.Text = RobotTransX(8)
                TextBox79.Text = RobotTransY(8)
                Button17.Enabled = True
                Button39.Enabled = True
            End If
            Call ReadVisionPama()
            '  End If
        Else
            If HandEyeCalibration.RobotCalibration = True Then
                TextBox96.Text = RobotAvgOffsetX
                TextBox99.Text = RobotMaxOffsetX
                TextBox97.Text = RobotAvgOffsetY
                TextBox98.Text = RobotMaxOffsetY
                TextBox80.Text = RobotTransX(0)
                TextBox82.Text = RobotTransY(0)
                TextBox85.Text = RobotTransX(1)
                TextBox86.Text = RobotTransY(1)
                TextBox89.Text = RobotTransX(2)
                TextBox90.Text = RobotTransY(2)
                TextBox93.Text = RobotTransX(3)
                TextBox94.Text = RobotTransY(3)
                TextBox78.Text = RobotTransX(4)
                TextBox95.Text = RobotTransY(4)
                TextBox92.Text = RobotTransX(5)
                TextBox91.Text = RobotTransY(5)
                TextBox88.Text = RobotTransX(6)
                TextBox87.Text = RobotTransY(6)
                TextBox84.Text = RobotTransX(7)
                TextBox83.Text = RobotTransY(7)
                TextBox81.Text = RobotTransX(8)
                TextBox79.Text = RobotTransY(8)
                Button17.Enabled = True
                Button39.Enabled = True
            End If
        End If

    End Sub

    Private Sub Button17_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button17.Click
        Try
            Dim Path As FolderBrowserDialog = New FolderBrowserDialog()
            If Path.ShowDialog() = Windows.Forms.DialogResult.Cancel Then
                Exit Sub
            End If
            'SaveFileDialog1.Filter = "|*.dat"
            'SaveFileDialog1.FileName = "请在此输入机器人编号"
            'If SaveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.Cancel Then
            '    Exit Sub
            'End If
            Dim PicPath As String
            PicPath = Path.SelectedPath 'SaveFileDialog1.FileName
            ' PicPath = PicPath.Substring(0, PicPath.Length - 4)

            HOperatorSet.WritePose(hv_CamInBasePose, New HTuple(PicPath & "\R1cam_in_base_pose.dat"))
            '- Data required for pose estimation of the objects to be grasped
            '  from the original image
            HOperatorSet.WriteCamPar(hv_CameraParam, New HTuple(PicPath & "\R1camera_parameters.dat"))
            HOperatorSet.WritePose(hv_MPInCamPose, New HTuple(PicPath & "\R1measurement_plane_in_cam_pose.dat"))

            If File.Exists(PicPath & "\R1RobotCalibration.ini") = True Then
                File.Delete(PicPath & "\R1RobotCalibration.ini")
            End If
            File.Copy(RobotPamaFile, PicPath & "\R1RobotCalibration.ini")
            Exit Sub
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub TabPage6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub Button39_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button39.Click
        Dim a As RobotPositon
        Dim EyePama As Hand_Eye_CalibrationPama
        EyePama.BaseX = RobotBaseX
        EyePama.BaseY = RobotBaseY
        EyePama.UseBase = True
        EyePama.CameraInBasePose = hv_CamInBasePose
        EyePama.CameraInstallMode = CameraInstallMode
        EyePama.CameraParam = hv_CameraParam
        EyePama.MPInCameraPose = hv_MPInCamPose
        a = HandEyeCalibration.TransPiexlToRobot(CDbl(TextBox104.Text), CDbl(TextBox128.Text), EyePama, Val(TextBox124.Text), Val(TextBox125.Text), 0, 0)
        TextBox105.Text = a.X
        TextBox106.Text = a.Y
    End Sub


    Private Sub HWindowControl1_HMouseMove(ByVal sender As System.Object, ByVal e As HalconDotNet.HMouseEventArgs) Handles HWindowControl1.HMouseMove

    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click

    End Sub

    Private Sub Button46_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button46.Click
        Dim xoffset As Double, Yoffset As Double
        xoffset = (Val(TextBox121.Text) - Val(TextBox118.Text)) / 2
        Yoffset = (Val(TextBox119.Text) - Val(TextBox120.Text)) / 2
        Dim shang As Double, Angle As Double, R As Double
        shang = Yoffset / xoffset

        R = Sqrt(xoffset * xoffset + Yoffset * Yoffset)

        If xoffset > 0 And Yoffset > 0 Then  '第一象限
            Angle = (Atan(shang) * 180 / 3.1415926535898) + Val(TextBox126.Text)
        ElseIf xoffset < 0 And Yoffset > 0 Then '第二象限
            Angle = (Atan(shang) * 180 / 3.1415926535898) + Val(TextBox126.Text) + 180
        ElseIf xoffset < 0 And Yoffset < 0 Then '第三象限
            Angle = (Atan(shang) * 180 / 3.1415926535898) + Val(TextBox126.Text) + 180
        ElseIf xoffset > 0 And Yoffset < 0 Then '第四象限
            Angle = (Atan(shang) * 180 / 3.1415926535898) + Val(TextBox126.Text) + 360
        End If

        TextBox123.Text = Round(R * Cos(Angle * 3.1415926535898 / 180), 3)
        TextBox122.Text = Round(R * Sin(Angle * 3.1415926535898 / 180), 3) * -1
        If ComboBox5.SelectedIndex >= 0 Then
            Select Case ComboBox5.SelectedIndex
                Case 0
                    Tool_1_OffsetX = Val(TextBox123.Text)
                    Tool_1_OffsetY = Val(TextBox122.Text)
                    WriteParam("Motion", "Tool_1_X", Val(TextBox123.Text), MotionPamaPath)
                    WriteParam("Motion", "Tool_1_Y", Val(TextBox122.Text), MotionPamaPath)
                Case 1
                    Tool_2_OffsetX = Val(TextBox123.Text)
                    Tool_2_OffsetY = Val(TextBox122.Text)
                    WriteParam("Motion", "Tool_2_X", Val(TextBox123.Text), MotionPamaPath)
                    WriteParam("Motion", "Tool_2_Y", Val(TextBox122.Text), MotionPamaPath)
                Case 2
                    Tool_3_OffsetX = Val(TextBox123.Text)
                    Tool_3_OffsetY = Val(TextBox122.Text)
                    WriteParam("Motion", "Tool_3_X", Val(TextBox123.Text), MotionPamaPath)
                    WriteParam("Motion", "Tool_3_Y", Val(TextBox122.Text), MotionPamaPath)
                    'Case 3
                    '    Tool_4_OffsetX = Val(TextBox123.Text)
                    '    Tool_4_OffsetY = Val(TextBox122.Text)
                    '    WriteParam("Motion", "Tool_4_X", Val(TextBox123.Text), MotionPamaPath)
                    '    WriteParam("Motion", "Tool_4_Y", Val(TextBox122.Text), MotionPamaPath)
            End Select

        Else
            MsgBox("未选择工具号")
        End If

    End Sub

    Private Sub Button18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            Timer1.Enabled = True
        Else
            Timer1.Enabled = False
        End If
    End Sub

    Private Sub TabPage12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabPage12.Click

    End Sub

    Private Sub Label79_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label79.Click

    End Sub

    Private Sub Button5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Spoke_Contrast = CInt(TextBox24.Text)
        Spoke_Polarity = CInt(ComboBox6.SelectedIndex)
        Spoke_Dir = CInt(ComboBox1.SelectedIndex)
        Spoke_Size = CInt(TextBox25.Text)
        Spoke_ROIWidth = CInt(TextBox108.Text)
        Spoke_GaussSigma = CDbl(TextBox109.Text)

        WriteParam("SpokeFindCircle", "Contrast", Spoke_Contrast, ParamfileName)
        WriteParam("SpokeFindCircle", "Polarity", Spoke_Polarity, ParamfileName)
        WriteParam("SpokeFindCircle", "Dir", Spoke_Dir, ParamfileName)
        WriteParam("SpokeFindCircle", "Size", Spoke_Size, ParamfileName)
        WriteParam("SpokeFindCircle", "ROIWidth", Spoke_ROIWidth, ParamfileName)
        WriteParam("SpokeFindCircle", "GaussSigma", Spoke_GaussSigma, ParamfileName)
    End Sub

    Private Sub GroupBox6_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox6.Enter

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim position As CenterPiexl
        position = Findcircle.SpokeCircle(Form2Image, False)
        TextBox16.Text = Format(position.X, "0.000")
        TextBox20.Text = Format(position.Y, "0.000")
    End Sub

    Private Sub Button48_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button48.Click
        Dim position As CenterPiexl
        position = Findcircle.SpokeCircle(Form2Image, False)
        TextBox19.Text = Format(position.X, "0.000")
        TextBox18.Text = Format(position.Y, "0.000")
    End Sub

    Private Sub CheckBox9_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox9.CheckedChanged

    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick

        If TabControl2.SelectedIndex = 1 Then


            TabControl2.Enabled = True
            GroupBox3.Enabled = True

            If DisplayBase = True Then
                Button50.Text = "取消显示"
            Else
                Button50.Text = "显示基准点"
            End If
        End If
        Dim XPls As Long, YPls As Long, ZPls As Long, RPls As Long
        adt8940a1_get_command_pos(0, 1, XPls)
        adt8940a1_get_command_pos(0, 2, YPls)
        adt8940a1_get_command_pos(0, 3, ZPls)
        adt8940a1_get_command_pos(0, 4, RPls)
        If RadioButton2.Checked = True Then
            TextBox1.Text = XPls
            TextBox2.Text = YPls
            TextBox3.Text = ZPls
            TextBox4.Text = RPls
        Else
            Select Case ComboBox2.SelectedIndex
                Case 0 'tool0
                    TextBox1.Text = Round(XPls * X_PlsToWld, 3)
                    TextBox2.Text = Round(YPls * Y_PlsToWld, 3)
                    TextBox3.Text = Round(ZPls * Z_PlsToWld, 3)
                    TextBox4.Text = Round(RPls * R_PlsToWld, 3)
                Case 1 'tool1
                    Dim ToolPosition As RobotPositon
                    ToolPosition = TransTool0_ToolN(XPls * X_PlsToWld, YPls * Y_PlsToWld, Tool_1_OffsetX, Tool_1_OffsetY, RPls * R_PlsToWld)
                    TextBox1.Text = ToolPosition.X
                    TextBox2.Text = ToolPosition.Y
                    TextBox3.Text = Round(ZPls * Z_PlsToWld, 3)
                    TextBox4.Text = ToolPosition.U
                Case 2 'tool2
                    Dim ToolPosition As RobotPositon
                    ToolPosition = TransTool0_ToolN(XPls * X_PlsToWld, YPls * Y_PlsToWld, Tool_2_OffsetX, Tool_2_OffsetY, RPls * R_PlsToWld)
                    TextBox1.Text = ToolPosition.X
                    TextBox2.Text = ToolPosition.Y
                    TextBox3.Text = Round(ZPls * Z_PlsToWld, 3)
                    TextBox4.Text = ToolPosition.U
                Case 3
                    Dim ToolPosition As RobotPositon
                    ToolPosition = TransTool0_ToolN(XPls * X_PlsToWld, YPls * Y_PlsToWld, Tool_3_OffsetX, Tool_3_OffsetY, RPls * R_PlsToWld)
                    TextBox1.Text = ToolPosition.X
                    TextBox2.Text = ToolPosition.Y
                    TextBox3.Text = Round(ZPls * Z_PlsToWld, 3)
                    TextBox4.Text = ToolPosition.U
            End Select
        End If
        TextBox114.Text = ProductAdd
        TextBox115.Text = Round(CycleTime, 1)
        If XLimt_Na = True Then
            Label69.BackColor = Color.Lime
        Else
            Label69.BackColor = Color.Silver
        End If
        If XLimt_Po = True Then
            Label70.BackColor = Color.Lime
        Else
            Label70.BackColor = Color.Silver
        End If
        If YLimt_Na = True Then
            Label71.BackColor = Color.Lime
        Else
            Label71.BackColor = Color.Silver
        End If
        If YLimt_Po = True Then
            Label72.BackColor = Color.Lime
        Else
            Label72.BackColor = Color.Silver
        End If
        If ZLimt_Na = True Then
            Label85.BackColor = Color.Lime
        Else
            Label85.BackColor = Color.Silver
        End If
        If ZLimt_Po = True Then
            Label86.BackColor = Color.Lime
        Else
            Label86.BackColor = Color.Silver
        End If
        If X_Stop0 = True Then
            Label87.BackColor = Color.Lime
        Else
            Label87.BackColor = Color.Silver
        End If
        If Y_Stop0 = True Then
            Label88.BackColor = Color.Lime
        Else
            Label88.BackColor = Color.Silver
        End If
        If Z_Stop0 = True Then
            Label90.BackColor = Color.Lime
        Else
            Label90.BackColor = Color.Silver
        End If
        If R_Stop0 = True Then
            Label91.BackColor = Color.Lime
        Else
            Label91.BackColor = Color.Silver
        End If
        If ButtonQG_Yuan = True Then
            Label92.BackColor = Color.Lime
        Else
            Label92.BackColor = Color.Silver
        End If
        If ButtonQG_Dong = True Then
            Label93.BackColor = Color.Lime
        Else
            Label93.BackColor = Color.Silver
        End If
        If ZK_GY = True Then
            Label94.BackColor = Color.Lime
        Else
            Label94.BackColor = Color.Silver
        End If
        If RunButton = True Then
            Label95.BackColor = Color.Lime
        Else
            Label95.BackColor = Color.Silver
        End If
        If DianQG_Yuan = True Then
            Label96.BackColor = Color.Lime
        Else
            Label96.BackColor = Color.Silver
        End If
        If DianQG_Dong = True Then
            Label97.BackColor = Color.Lime
        Else
            Label97.BackColor = Color.Silver
        End If
        If Motion_EmStop = True Then
            Label98.BackColor = Color.Lime
        Else
            Label98.BackColor = Color.Silver
        End If
        If Motion_ioReset = True Then
            Label99.BackColor = Color.Lime
        Else
            Label99.BackColor = Color.Silver
        End If
        If Motion_Out_UpGY = True Then
            Label100.BackColor = Color.Lime
        Else
            Label100.BackColor = Color.Silver
        End If
        If Motion_Out_ButtonQG = True Then
            Label101.BackColor = Color.Lime
        Else
            Label101.BackColor = Color.Silver
        End If
        If Motion_Out_ZK = True Then
            Label36.BackColor = Color.Lime
        Else
            Label36.BackColor = Color.Silver
        End If
        If Motion_Out_DownGY = True Then
            Label151.BackColor = Color.Lime
        Else
            Label151.BackColor = Color.Silver
        End If
        If Motion_Out_DianQG = True Then
            Label150.BackColor = Color.Lime
        Else
            Label150.BackColor = Color.Silver
        End If
        If Motion_Out_DianJiao = True Then
            Label149.BackColor = Color.Lime
        Else
            Label149.BackColor = Color.Silver
        End If
        If MotionPause = True Then
            Button14.Text = "暂停中"
        Else
            Button14.Text = "暂停"
        End If

        ListBox1.Items.Clear()
        If Motion_AutoRun = True Then ListBox1.Items.Add("自动运行中")
        If MotionPause = True Then ListBox1.Items.Add("暂停中")
        If Motion_EmStop = True Then ListBox1.Items.Add("急停中")
        If Motion_Reseting = True Then ListBox1.Items.Add("复位中")
        If Motion_AutoRun = False And Motion_ResetFinish = True Then ListBox1.Items.Add("复位完成")
        If ButtonQG_YuanAlam = True Then ListBox1.Items.Add("按键气缸不在原点")
        If ButtonQG_DongAlam = True Then ListBox1.Items.Add("按键气缸不在动点")
        If DianQG_YuanAlam = True Then ListBox1.Items.Add("点胶气缸不在原点")
        If DianQG_DongAlam Then ListBox1.Items.Add("点胶气缸不在动点")
        If PickEmpty = True Then ListBox1.Items.Add("物料已做完")
        If ZK_Alam = True Then ListBox1.Items.Add("真空未吸到物料")
        If EmptyNumAlam = True Then ListBox1.Items.Add("连续" & EmptyNum & "次未拍到物料")
        If CameraLost = True Then ListBox1.Items.Add("相机已掉线，请重启软件！")
    End Sub

    Private Sub Button50_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button50.Click
        If DisplayBase = False Then
            DisplayBase = True
        Else
            DisplayBase = False
        End If
    End Sub

    Private Sub Button52_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button52.Click
        TextBox17.Text = TextBox16.Text
        TextBox21.Text = TextBox20.Text
    End Sub

    Private Sub Button51_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button51.Click
        TextBox17.Text = TextBox19.Text
        TextBox21.Text = TextBox18.Text
    End Sub

    Private Sub Button49_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button49.Click
        Select Case ComboBox7.SelectedIndex
            Case 0
                TextBox37.Text = TextBox16.Text
                TextBox38.Text = TextBox20.Text
            Case 1
                TextBox40.Text = TextBox16.Text
                TextBox39.Text = TextBox20.Text
            Case 2
                TextBox44.Text = TextBox16.Text
                TextBox43.Text = TextBox20.Text
            Case 3
                TextBox42.Text = TextBox16.Text
                TextBox41.Text = TextBox20.Text
            Case 4
                TextBox48.Text = TextBox16.Text
                TextBox47.Text = TextBox20.Text
            Case 5
                TextBox46.Text = TextBox16.Text
                TextBox45.Text = TextBox20.Text
            Case 6
                TextBox53.Text = TextBox16.Text
                TextBox51.Text = TextBox20.Text
            Case 7
                TextBox50.Text = TextBox16.Text
                TextBox49.Text = TextBox20.Text
            Case 8
                TextBox58.Text = TextBox16.Text
                TextBox57.Text = TextBox20.Text
            Case Else
        End Select
    End Sub

    Private Sub Motion_ReadIO_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles Motion_ReadIO.DoWork
        Do
            'XLimt_Na = CBool(adt8940a1_read_bit(0, 0))
            'XLimt_Po = CBool(adt8940a1_read_bit(0, 1))
            X_Stop0 = CBool(adt8940a1_read_bit(0, 2) Xor 1)
            ButtonQG_Yuan = CBool(adt8940a1_read_bit(0, 3) Xor 1)
            ButtonQG_Dong = CBool(adt8940a1_read_bit(0, 4) Xor 1)
            ZK_GY = CBool(adt8940a1_read_bit(0, 5) Xor 1)
            'YLimt_Na = CBool(adt8940a1_read_bit(0, 6))
            'YLimt_Po = CBool(adt8940a1_read_bit(0, 7))
            Y_Stop0 = CBool(adt8940a1_read_bit(0, 8) Xor 1)
            RunButton = CBool(adt8940a1_read_bit(0, 9) Xor 1)
            'LeftStartButton = CBool(adt8940a1_read_bit(0, 10))
            'RightStartButton = CBool(adt8940a1_read_bit(0, 11))
            'If LeftStartButton = True And RightStartButton = False Then '左启动按下
            '    LeftButtonPress = True
            'ElseIf LeftStartButton = False And LeftStartButton = True Then '右启动按下
            '    RightButtonPress = True
            'End If
            ' ZLimt_Na = CBool(adt8940a1_read_bit(0, 12))
            ' ZLimt_Po = CBool(adt8940a1_read_bit(0, 13))
            Z_Stop0 = CBool(adt8940a1_read_bit(0, 14) Xor 1)
            '  Motion_EmStop = CBool(adt8940a1_read_bit(0, 15) Xor 1)
            Motion_ioReset = CBool(adt8940a1_read_bit(0, 16) Xor 1)
            R_Stop0 = CBool(adt8940a1_read_bit(0, 20) Xor 1)
            DianQG_Yuan = CBool(adt8940a1_read_bit(0, 21) Xor 1)
            DianQG_Dong = CBool(adt8940a1_read_bit(0, 22) Xor 1)
            Manual_DianJiao = CBool(adt8940a1_read_bit(0, 23) Xor 1)
            If RunButton = True And LastRunStatus = False Then '启动按钮上升沿
                If Motion_AutoRun = False And Motion_ResetFinish = True And RunButton = True Then '启动自动运行
                    If AutoRun.IsBusy = False Then
                        AutoRun.RunWorkerAsync()
                    End If
                ElseIf Motion_AutoRun = True And MotionPause = True And RunButton = True Then '暂停时，继续运行
                    AutoRunPause.Set()
                    MotionPause = False
                    If ButtonColumNum >= 10 Or BaseColumNum >= 10 Or EmptyNumAlam = True Then
                        PickEmpty = False
                        EmptyNumAlam = False
                        For i = 0 To 9
                            For j = 0 To 9
                                ButtonPalletStaus(i, j) = 1
                                BasePalletStaus(i, j) = 1
                            Next
                        Next
                    End If
                    ZK_Alam = False
                    ButtonQG_DongAlam = False
                    ButtonQG_YuanAlam = False
                    DianQG_DongAlam = False
                    DianQG_YuanAlam = False
                    EmptyNumAlam = False
                    adt8940a1_write_bit(0, 6, 1)
                    GroupBox8.Visible = True
                    GroupBox8.BringToFront()
                    GroupBox9.Enabled = False
                    TabControl4.Enabled = False
                    Button43.Enabled = False
                    Button44.Enabled = False
                    Button18.Enabled = False
                    GroupBox1.Enabled = False
                    GroupBox4.Enabled = False
                    '  Form2.GroupBox8.Enabled = True
                    Button46.Enabled = False
                    Button4.Enabled = False
                    TabControl3.Enabled = False
                ElseIf Motion_AutoRun = True And MotionPause = False And RunButton = True Then '运行时按下按钮，暂停
                    AutoRunPause.Reset()
                    MotionPause = True
                End If

            End If
            LastRunStatus = RunButton

            If Motion_ioReset = True And Motion_AutoRun = False And Motion_EmStop = False And Motion_Reseting = False Then  '复位按钮按下
                If Motion_EmStop = False Then
                    Motion_ResetFinish = False
                    For i = 1 To 4
                        adt8940a1_sudden_stop(0, i)
                    Next
                    Thread.Sleep(200)
                    Motion_ResetFinish = False
                    Motion_AutoRun = False
                    MotionPause = False
                    PickEmpty = False
                    EmptyNumAlam = False
                    If Reset.IsBusy = False Then
                        If CheckBox2.Checked = True Then
                            ButtonColumNum = 0
                            ButtonRowNum = 0
                            BaseColumNum = 0
                            BaseRowNum = 0
                            'CheckBox2.Checked = False
                        End If
                        Reset.RunWorkerAsync()
                        For i = 0 To 9
                            For j = 0 To 9
                                ButtonPalletStaus(i, j) = 0
                                BasePalletStaus(i, j) = 0
                            Next
                        Next
                        For i = ButtonColumNum To 9
                            Dim a As Integer
                            If i = ButtonColumNum Then
                                a = ButtonRowNum
                            Else
                                a = 0
                            End If
                            For j = a To 9
                                ButtonPalletStaus(i, j) = 1
                                'BasePalletStaus(i, j) = 0
                            Next
                        Next
                        For i = BaseColumNum To 9
                            Dim a As Integer
                            If i = BaseColumNum Then
                                a = BaseRowNum
                            Else
                                a = 0
                            End If
                            For j = a To 9
                                BasePalletStaus(i, j) = 1
                                'BasePalletStaus(i, j) = 0
                            Next
                        Next
                    End If
                Else
                    MsgBox("急停中，不能复位！")
                End If
            End If
            If Manual_DianJiao = True Then
                'If Motion_AutoRun = True And MotionPause = True Then

                If Motion_AutoRun = True And MotionPause = False Then '自动运行未暂停时不做任何操作
                Else
                    adt8940a1_write_bit(0, 5, 1)
                End If
            Else
                If Motion_AutoRun = True And MotionPause = False Then '自动运行未暂停时不做任何操作
                Else
                    adt8940a1_write_bit(0, 5, 0)
                End If
            End If

            Motion_Out_DownGY = CBool(adt8940a1_get_out(0, 0))
            Motion_Out_UpGY = CBool(adt8940a1_get_out(0, 1))
            Motion_Out_ZK = CBool(adt8940a1_get_out(0, 2))
            Motion_Out_ButtonQG = CBool(adt8940a1_get_out(0, 3))
            Motion_Out_DianQG = CBool(adt8940a1_get_out(0, 4))
            Motion_Out_DianJiao = CBool(adt8940a1_get_out(0, 5))
            Thread.Sleep(50)
            Application.DoEvents()
        Loop
    End Sub

    Private Sub Button19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button19.Click

    End Sub

    Private Sub Button19_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button19.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            Call Motion_Step(1, CLng(Val(TextBox5.Text) / X_PlsToWld) * (-1), Val(TextBox23.Text))
            Call Wait_SingAxisG0_AbsFinish(1)
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(1, Val(TextBox23.Text), 1)
        End If
    End Sub

    Private Sub Button19_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button19.MouseUp
        If RadioButton4.Checked = True Then '步进

        Else
            Call Motion_DecStop(1)
        End If
    End Sub

    Private Sub Button20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button20.Click

    End Sub

    Private Sub Button20_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button20.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            Call Motion_Step(1, CLng(Val(TextBox5.Text) / X_PlsToWld), Val(TextBox23.Text))
            Call Wait_SingAxisG0_AbsFinish(1)
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(1, Val(TextBox23.Text), 0)
        End If
    End Sub

    Private Sub Button20_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button20.MouseUp
        If RadioButton4.Checked = True Then
        Else
            Call Motion_DecStop(1)
        End If
    End Sub

    Private Sub Button15_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button15.MouseDown
        ' If Motion_ResetFinish = True Then
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            Call Motion_Step(2, CLng(Val(TextBox5.Text) / Y_PlsToWld) * (-1), Val(TextBox23.Text))
            Call Wait_SingAxisG0_AbsFinish(2)
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(2, Val(TextBox23.Text), 1)
        End If
        'Else
        '    MsgBox("请先复位")
        'End If
    End Sub

    Private Sub Button15_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button15.MouseUp
        If RadioButton4.Checked = False Then
            Call Motion_DecStop(2)
        End If
    End Sub

    Private Sub Button16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button16.Click

    End Sub

    Private Sub Button16_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button16.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            Call Motion_Step(2, CLng(Val(TextBox5.Text) / Y_PlsToWld), Val(TextBox23.Text))
            Call Wait_SingAxisG0_AbsFinish(2)
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(2, Val(TextBox23.Text), 0)
        End If
    End Sub

    Private Sub Button16_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button16.MouseUp
        If RadioButton4.Checked = False Then
            Call Motion_DecStop(2)
        End If
    End Sub

    Private Sub Button22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button22.Click

    End Sub

    Private Sub Button22_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button22.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            Call Motion_Step(3, CLng(Val(TextBox5.Text) / Z_PlsToWld) * (-1), Val(TextBox23.Text))
            Call Wait_SingAxisG0_AbsFinish(3)
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(3, Val(TextBox23.Text), 1)
        End If
    End Sub

    Private Sub Button22_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button22.MouseUp
        If RadioButton4.Checked = False Then
            Call Motion_DecStop(3)
        End If
    End Sub

    Private Sub Button21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button21.Click

    End Sub

    Private Sub Button21_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button21.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            Call Motion_Step(3, CLng(Val(TextBox5.Text) / Z_PlsToWld), Val(TextBox23.Text))
            Call Wait_SingAxisG0_AbsFinish(3)
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(3, Val(TextBox23.Text), 0)
        End If
    End Sub

    Private Sub Button21_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button21.MouseUp
        If RadioButton4.Checked = False Then
            Call Motion_DecStop(3)
        End If
    End Sub

    Private Sub Button24_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button24.Click

    End Sub

    Private Sub Button24_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button24.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            If ComboBox2.SelectedIndex = 1 Then
                Dim Xtool As Double, Ytool As Double
                If RadioButton1.Checked = True Then
                    Xtool = Val(TextBox1.Text) ' / X_PlsToWld
                    Ytool = Val(TextBox2.Text) ' / Y_PlsToWld
                Else
                    Xtool = Val(TextBox1.Text) * X_PlsToWld
                    Ytool = Val(TextBox2.Text) * Y_PlsToWld
                End If
                Dim Tool0Positon As RobotPositon ', Tool2Postion As RobotPoint
                Tool0Positon = TransToolN_Tool0(Xtool, Ytool, Tool_1_OffsetX, Tool_1_OffsetY, Val(TextBox4.Text) + Val(TextBox30.Text)) '转换为tool2的位置
                Call Motion_XYGo_Abs(Tool0Positon.X / X_PlsToWld, Tool0Positon.Y / Y_PlsToWld, Val(TextBox23.Text), Motion_XY_RunAccTime)
                Call Motion_Step(4, CLng(Val(TextBox30.Text) / R_PlsToWld), Val(TextBox23.Text))
                Call Wait_XYGo_AbsFinish()
                Call Wait_SingAxisG0_AbsFinish(4)
            ElseIf ComboBox2.SelectedIndex = 2 Then
                Dim Xtool As Double, Ytool As Double
                If RadioButton1.Checked = True Then
                    Xtool = Val(TextBox1.Text) ' / X_PlsToWld
                    Ytool = Val(TextBox2.Text) ' / Y_PlsToWld
                Else
                    Xtool = Val(TextBox1.Text) * X_PlsToWld
                    Ytool = Val(TextBox2.Text) * Y_PlsToWld
                End If
                Dim Tool0Positon As RobotPositon ', Tool2Postion As RobotPoint
                Tool0Positon = TransToolN_Tool0(Xtool, Ytool, Tool_2_OffsetX, Tool_2_OffsetY, Val(TextBox4.Text) + Val(TextBox30.Text)) '转换为tool2的位置
                Call Motion_XYGo_Abs(Tool0Positon.X / X_PlsToWld, Tool0Positon.Y / Y_PlsToWld, Val(TextBox23.Text), Motion_XY_RunAccTime)
                Call Motion_Step(4, CLng(Val(TextBox30.Text) / R_PlsToWld), Val(TextBox23.Text))
                Call Wait_XYGo_AbsFinish()
                Call Wait_SingAxisG0_AbsFinish(4)
            Else
                Call Motion_Step(4, CLng(Val(TextBox30.Text) / R_PlsToWld), Val(TextBox23.Text))
                Call Wait_SingAxisG0_AbsFinish(4)
            End If
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(4, Val(TextBox23.Text), 0)
        End If
    End Sub

    Private Sub Button24_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button24.MouseUp
        If RadioButton4.Checked = False Then
            Call Motion_DecStop(4)
        End If
    End Sub

    Private Sub Button23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button23.Click

    End Sub

    Private Sub Button23_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button23.MouseDown
        If RadioButton4.Checked = True Then '步进
            Me.Cursor = Cursors.WaitCursor
            If ComboBox2.SelectedIndex = 1 Then
                Dim Xtool As Double, Ytool As Double
                If RadioButton1.Checked = True Then
                    Xtool = Val(TextBox1.Text) ' / X_PlsToWld
                    Ytool = Val(TextBox2.Text) ' / Y_PlsToWld
                Else
                    Xtool = Val(TextBox1.Text) * X_PlsToWld
                    Ytool = Val(TextBox2.Text) * Y_PlsToWld
                End If
                Dim Tool0Positon As RobotPositon ', Tool2Postion As RobotPoint
                Tool0Positon = TransToolN_Tool0(Xtool, Ytool, Tool_1_OffsetX, Tool_1_OffsetY, Val(TextBox4.Text) - Val(TextBox30.Text)) '转换为tool2的位置
                Call Motion_XYGo_Abs(Tool0Positon.X / X_PlsToWld, Tool0Positon.Y / Y_PlsToWld, Val(TextBox23.Text), Motion_XY_RunAccTime)
                Call Motion_Step(4, CLng(Val(TextBox30.Text) / R_PlsToWld) * (-1), Val(TextBox23.Text))
                Call Wait_XYGo_AbsFinish()
                Call Wait_SingAxisG0_AbsFinish(4)
            ElseIf ComboBox2.SelectedIndex = 2 Then
                Dim Xtool As Double, Ytool As Double
                If RadioButton1.Checked = True Then
                    Xtool = Val(TextBox1.Text) ' / X_PlsToWld
                    Ytool = Val(TextBox2.Text) ' / Y_PlsToWld
                Else
                    Xtool = Val(TextBox1.Text) * X_PlsToWld
                    Ytool = Val(TextBox2.Text) * Y_PlsToWld
                End If
                Dim Tool0Positon As RobotPositon ', Tool2Postion As RobotPoint
                Tool0Positon = TransToolN_Tool0(Xtool, Ytool, Tool_2_OffsetX, Tool_2_OffsetY, Val(TextBox4.Text) - Val(TextBox30.Text)) '转换为tool2的位置
                Call Motion_XYGo_Abs(Tool0Positon.X / X_PlsToWld, Tool0Positon.Y / Y_PlsToWld, Val(TextBox23.Text), Motion_XY_RunAccTime)
                Call Motion_Step(4, CLng(Val(TextBox30.Text) / R_PlsToWld) * (-1), Val(TextBox23.Text))
                Call Wait_XYGo_AbsFinish()
                Call Wait_SingAxisG0_AbsFinish(4)

            Else
                Call Motion_Step(4, CLng(Val(TextBox30.Text) / R_PlsToWld) * (-1), Val(TextBox23.Text))
                Call Wait_SingAxisG0_AbsFinish(4)
            End If
            Me.Cursor = Cursors.Arrow
        Else
            Call Motion_Continue(4, Val(TextBox23.Text), 1)
        End If
    End Sub

    Private Sub Button23_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Button23.MouseUp
        If RadioButton4.Checked = False Then
            Call Motion_DecStop(4)
        End If
    End Sub

    Private Sub Button43_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button43.Click
        If ComboBox3.SelectedIndex >= 0 Then
            Dim str As String
            str = MessageBox.Show("确定示教吗 ？", "提示 ", MessageBoxButtons.YesNo)
            If str = DialogResult.Yes Then
                Select Case ComboBox3.SelectedIndex
                    Case 0 '等待为
                        If RadioButton1.Checked = True Then
                            WriteParam("Wait_Point", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("Wait_Point", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("Wait_Point", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("Wait_Point", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("Wait_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("Wait_Point", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("Wait_Point", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("Wait_Point", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("Wait_Point", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("Wait_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 1 '拍照位1

                        If RadioButton1.Checked = True Then
                            WriteParam("TakePhoto_1", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("TakePhoto_1", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("TakePhoto_1", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("TakePhoto_1", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("TakePhoto_1", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("TakePhoto_1", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_1", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_1", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_1", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_1", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 2 '拍照位2
                        If RadioButton1.Checked = True Then
                            WriteParam("TakePhoto_2", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("TakePhoto_2", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("TakePhoto_2", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("TakePhoto_2", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("TakePhoto_2", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("TakePhoto_2", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_2", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_2", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_2", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_2", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 3 '拍照位3
                        If RadioButton1.Checked = True Then
                            WriteParam("TakePhoto_3", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("TakePhoto_3", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("TakePhoto_3", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("TakePhoto_3", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("TakePhoto_3", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("TakePhoto_3", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_3", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_3", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_3", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_3", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 4 '拍照位4
                        If RadioButton1.Checked = True Then
                            WriteParam("TakePhoto_4", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("TakePhoto_4", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("TakePhoto_4", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("TakePhoto_4", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("TakePhoto_4", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("TakePhoto_4", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_4", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_4", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_4", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("TakePhoto_4", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 5 '下相机拍照位

                        If RadioButton1.Checked = True Then
                            WriteParam("DownCameraTakePhoto", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("DownCameraTakePhoto", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("DownCameraTakePhoto", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("DownCameraTakePhoto", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("DownCameraTakePhoto", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("DownCameraTakePhoto", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("DownCameraTakePhoto", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("DownCameraTakePhoto", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("DownCameraTakePhoto", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("DownCameraTakePhoto", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 6 '取料位

                        If RadioButton1.Checked = True Then
                            WriteParam("Pick_Point", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("Pick_Point", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("Pick_Point", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("Pick_Point", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("Pick_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("Pick_Point", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("Pick_Point", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("Pick_Point", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("Pick_Point", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("Pick_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 7 '放料位

                        If RadioButton1.Checked = True Then
                            WriteParam("Put_Point", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("Put_Point", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("Put_Point", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("Put_Point", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("Put_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("Put_Point", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("Put_Point", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("Put_Point", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("Put_Point", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("Put_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                    Case 8 '点胶位

                        If RadioButton1.Checked = True Then
                            WriteParam("DianJiao_Point", "X", Val(TextBox1.Text), PointsPath)
                            WriteParam("DianJiao_Point", "Y", Val(TextBox2.Text), PointsPath)
                            WriteParam("DianJiao_Point", "Z", Val(TextBox3.Text), PointsPath)
                            WriteParam("DianJiao_Point", "R", Val(TextBox4.Text), PointsPath)
                            WriteParam("DianJiao_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        Else
                            WriteParam("DianJiao_Point", "X", Round(Val(TextBox1.Text) * X_PlsToWld, 3), PointsPath)
                            WriteParam("DianJiao_Point", "Y", Round(Val(TextBox2.Text) * Y_PlsToWld, 3), PointsPath)
                            WriteParam("DianJiao_Point", "Z", Round(Val(TextBox3.Text) * Z_PlsToWld, 3), PointsPath)
                            WriteParam("DianJiao_Point", "R", Round(Val(TextBox4.Text) * R_PlsToWld, 3), PointsPath)
                            WriteParam("DianJiao_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                        End If
                End Select
            End If
            Call ReadRobotPoints()
        Else
            MsgBox("请选择要示教的点位！")
        End If
    End Sub

    Private Sub Button44_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button44.Click
        Dim str As String
        str = MessageBox.Show("确定要保存所有点位吗 ？", "提示 ", MessageBoxButtons.YesNo)
        If str = DialogResult.Yes Then

            WriteParam("Wait_Point", "X", Val(DataGridView1.Rows(0).Cells(1).Value), PointsPath)
            WriteParam("Wait_Point", "Y", Val(DataGridView1.Rows(0).Cells(2).Value), PointsPath)
            WriteParam("Wait_Point", "Z", Val(DataGridView1.Rows(0).Cells(3).Value), PointsPath)
            WriteParam("Wait_Point", "R", Val(DataGridView1.Rows(0).Cells(4).Value), PointsPath)
            '   WriteParam("Assemble_PositionA_Wait", "Tool", ComboBox2.SelectedIndex, PointsPath)



            WriteParam("TakePhoto_1", "X", Val(DataGridView1.Rows(1).Cells(1).Value), PointsPath)
            WriteParam("TakePhoto_1", "Y", Val(DataGridView1.Rows(1).Cells(2).Value), PointsPath)
            WriteParam("TakePhoto_1", "Z", Val(DataGridView1.Rows(1).Cells(3).Value), PointsPath)
            WriteParam("TakePhoto_1", "R", Val(DataGridView1.Rows(1).Cells(4).Value), PointsPath)
            'WriteParam("Assemble_PositionB_Wait", "Tool", ComboBox2.SelectedIndex, PointsPath)


            WriteParam("TakePhoto_2", "X", Val(DataGridView1.Rows(2).Cells(1).Value), PointsPath)
            WriteParam("TakePhoto_2", "Y", Val(DataGridView1.Rows(2).Cells(2).Value), PointsPath)
            WriteParam("TakePhoto_2", "Z", Val(DataGridView1.Rows(2).Cells(3).Value), PointsPath)
            WriteParam("TakePhoto_2", "R", Val(DataGridView1.Rows(2).Cells(4).Value), PointsPath)
            ' WriteParam("Assemble_PositionA_Put", "Tool", ComboBox2.SelectedIndex, PointsPath)


            WriteParam("TakePhoto_3", "X", Val(DataGridView1.Rows(3).Cells(1).Value), PointsPath)
            WriteParam("TakePhoto_3", "Y", Val(DataGridView1.Rows(3).Cells(2).Value), PointsPath)
            WriteParam("TakePhoto_3", "Z", Val(DataGridView1.Rows(3).Cells(3).Value), PointsPath)
            WriteParam("TakePhoto_3", "R", Val(DataGridView1.Rows(3).Cells(4).Value), PointsPath)
            ' WriteParam("Assemble_PositionA_Put", "Tool", ComboBox2.SelectedIndex, PointsPath)



            WriteParam("TakePhoto_4", "X", Val(DataGridView1.Rows(4).Cells(1).Value), PointsPath)
            WriteParam("TakePhoto_4", "Y", Val(DataGridView1.Rows(4).Cells(2).Value), PointsPath)
            WriteParam("TakePhoto_4", "Z", Val(DataGridView1.Rows(4).Cells(3).Value), PointsPath)
            WriteParam("TakePhoto_4", "R", Val(DataGridView1.Rows(4).Cells(4).Value), PointsPath)
            ' WriteParam("TakePhoto_1", "Tool", ComboBox2.SelectedIndex, PointsPath)


            WriteParam("DownCameraTakePhoto", "X", Val(DataGridView1.Rows(5).Cells(1).Value), PointsPath)
            WriteParam("DownCameraTakePhoto", "Y", Val(DataGridView1.Rows(5).Cells(2).Value), PointsPath)
            WriteParam("DownCameraTakePhoto", "Z", Val(DataGridView1.Rows(5).Cells(3).Value), PointsPath)
            WriteParam("DownCameraTakePhoto", "R", Val(DataGridView1.Rows(5).Cells(4).Value), PointsPath)
            'WriteParam("TakePhoto_1", "Tool", ComboBox2.SelectedIndex, PointsPath)



            WriteParam("Pick_Point", "X", Val(DataGridView1.Rows(6).Cells(1).Value), PointsPath)
            WriteParam("Pick_Point", "Y", Val(DataGridView1.Rows(6).Cells(2).Value), PointsPath)
            WriteParam("Pick_Point", "Z", Val(DataGridView1.Rows(6).Cells(3).Value), PointsPath)
            WriteParam("Pick_Point", "R", Val(DataGridView1.Rows(6).Cells(4).Value), PointsPath)
            'WriteParam("Horn_Pick", "Tool", ComboBox2.SelectedIndex, PointsPath)

            WriteParam("Put_Point", "X", Val(DataGridView1.Rows(7).Cells(1).Value), PointsPath)
            WriteParam("Put_Point", "Y", Val(DataGridView1.Rows(7).Cells(2).Value), PointsPath)
            WriteParam("Put_Point", "Z", Val(DataGridView1.Rows(7).Cells(3).Value), PointsPath)
            WriteParam("Put_Point", "R", Val(DataGridView1.Rows(7).Cells(4).Value), PointsPath)
            'WriteParam("Horn_Pick", "Tool", ComboBox2.SelectedIndex, PointsPath)

            WriteParam("DianJiao_Point", "X", Val(DataGridView1.Rows(8).Cells(1).Value), PointsPath)
            WriteParam("DianJiao_Point", "Y", Val(DataGridView1.Rows(8).Cells(2).Value), PointsPath)
            WriteParam("DianJiao_Point", "Z", Val(DataGridView1.Rows(8).Cells(3).Value), PointsPath)
            WriteParam("DianJiao_Point", "R", Val(DataGridView1.Rows(8).Cells(4).Value), PointsPath)
            'WriteParam("Horn_Pick", "Tool", ComboBox2.SelectedIndex, PointsPath)

            Call ReadRobotPoints()
        End If


    End Sub

    Private Sub Button25_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button25.Click
        If Motion_ResetFinish = True Then
            Call Motion_SingleAxisGo_Abs(3, Wait_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then
                Call Motion_XYGo_Abs(Wait_Point.X / X_PlsToWld, Wait_Point.Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(4, Wait_Point.R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(4)
                Call Wait_XYGo_AbsFinish()
            End If
        End If
    End Sub

    Private Sub Button26_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button26.Click
        If Motion_ResetFinish = True Then
            SetBit(False, 3)
            SetBit(False, 4)
            Call Motion_SingleAxisGo_Abs(3, 50 / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then
                ' Call Motion_XYGo_Abs(DownCameraTakePhoto.X / X_PlsToWld, DownCameraTakePhoto.Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(1, DownCameraTakePhoto.X / X_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(4, DownCameraTakePhoto.R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(4)
                Call Wait_SingAxisG0_AbsFinish(1)
                Call Motion_SingleAxisGo_Abs(3, DownCameraTakePhoto.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(3)
                ' Call Wait_XYGo_AbsFinish()
            End If
        End If
    End Sub

    Private Sub Button38_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button38.Click
        If Motion_ResetFinish = True Then
            Call Motion_SingleAxisGo_Abs(3, Wait_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then

            End If
        End If
    End Sub

    Private Sub Button40_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button40.Click
        If Motion_ResetFinish = True Then
            Call Motion_SingleAxisGo_Abs(3, Pick_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then

            End If
        End If
    End Sub

    Private Sub Button41_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button41.Click
        If Motion_ResetFinish = True Then
            Call Motion_SingleAxisGo_Abs(3, Put_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then

            End If
        End If
    End Sub

    Private Sub Button29_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button29.Click
        If Motion_ResetFinish = True Then
            SetBit(False, 3)
            SetBit(False, 4)
            Call Motion_SingleAxisGo_Abs(3, 50 / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then
                Call Motion_XYGo_Abs(TakePhoto2(ComboBox4.SelectedIndex, ComboBox8.SelectedIndex).X / X_PlsToWld, TakePhoto2(ComboBox4.SelectedIndex, ComboBox8.SelectedIndex).Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(4, TakePhoto2(ComboBox4.SelectedIndex, ComboBox8.SelectedIndex).R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(4)
                Call Wait_XYGo_AbsFinish()
                Call Motion_SingleAxisGo_Abs(3, TakePhoto2(ComboBox4.SelectedIndex, ComboBox8.SelectedIndex).Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(3)
            End If
        End If
    End Sub

    Private Sub Button45_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button45.Click
        If RadioButton1.Checked = True Then

            TextBox118.Text = Val(TextBox1.Text)
            TextBox119.Text = Val(TextBox2.Text)
            TextBox126.Text = Val(TextBox4.Text)


        Else
            TextBox118.Text = TextBox1.Text * X_PlsToWld
            TextBox119.Text = TextBox2.Text * Y_PlsToWld
            TextBox126.Text = TextBox4.Text * R_PlsToWld
        End If
    End Sub

    Private Sub Button47_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button47.Click
        If RadioButton1.Checked = True Then

            TextBox121.Text = Val(TextBox1.Text)
            TextBox120.Text = Val(TextBox2.Text)



        Else
            TextBox121.Text = TextBox1.Text * X_PlsToWld
            TextBox120.Text = TextBox2.Text * Y_PlsToWld

        End If
    End Sub

    Private Sub Button18_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button18.Click
        X_PlsToWld = Val(TextBox6.Text)
        WriteParam("Motion", "X_PlsToWld", X_PlsToWld, MotionPamaPath)
        Y_PlsToWld = Val(TextBox7.Text)
        WriteParam("Motion", "Y_PlsToWld", Y_PlsToWld, MotionPamaPath)
        Z_PlsToWld = Val(TextBox8.Text)
        WriteParam("Motion", "Z_PlsToWld", Z_PlsToWld, MotionPamaPath)
        R_PlsToWld = Val(TextBox9.Text)
        WriteParam("Motion", "R_PlsToWld", R_PlsToWld, MotionPamaPath)
        Motion_HomeLowSpeed = Val(TextBox10.Text)
        WriteParam("Motion", "Motion_HomeLowSpeed", Motion_HomeLowSpeed, MotionPamaPath)
        Motion_HomeHighSpeed = Val(TextBox11.Text)
        WriteParam("Motion", "Motion_HomeHighSpeed", Motion_HomeHighSpeed, MotionPamaPath)
        Motion_PickTimeDelay = Val(TextBox22.Text)
        WriteParam("Motion", "Motion_PickTimeDelay", Motion_PickTimeDelay, MotionPamaPath)
        Motion_XY_RunSpeed = Val(TextBox12.Text)
        WriteParam("Motion", "Motion_XY_RunSpeed", Motion_XY_RunSpeed, MotionPamaPath)
        Motion_XY_RunAccTime = Val(TextBox13.Text)
        WriteParam("Motion", "Motion_XY_RunAccTime", Motion_XY_RunAccTime, MotionPamaPath)
        Motion_Z_RunSpeed = Val(TextBox14.Text)
        WriteParam("Motion", "Motion_Z_RunSpeed", Motion_Z_RunSpeed, MotionPamaPath)
        Motion_Z_RunAccTime = Val(TextBox26.Text)
        WriteParam("Motion", "Motion_Z_RunAccTime", Motion_Z_RunAccTime, MotionPamaPath)
        Motion_R_RunSpeed = Val(TextBox15.Text)
        WriteParam("Motion", "Motion_R_RunSpeed", Motion_R_RunSpeed, MotionPamaPath)
        Motion_R_RunAccTime = Val(TextBox27.Text)
        WriteParam("Motion", "Motion_R_RunAccTime", Motion_R_RunAccTime, MotionPamaPath)
        Motion_PutTimeDelay = Val(TextBox133.Text)
        WriteParam("Motion", "Motion_PutTimeDelay", Motion_PutTimeDelay, MotionPamaPath)

        Motion_AfterDianJiaoTime = Val(TextBox135.Text)
        WriteParam("Motion", "Motion_AfterDianJiaoTime", Motion_AfterDianJiaoTime, MotionPamaPath)
        EmptyNum = Val(TextBox152.Text)
        WriteParam("Motion", "EmptyNum", EmptyNum, MotionPamaPath)

        DJOffsetX = Val(TextBox151.Text) '* -1
        DJOffsetY = Val(TextBox132.Text) '* -1
        WriteParam("Motion", "DJOffsetX", DJOffsetX, MotionPamaPath)
        WriteParam("Motion", "DJOffsetY", DJOffsetY, MotionPamaPath)
        '   If Val(TextBox153.Text) <= 5 Then
        DJOffsetZ = Val(TextBox153.Text) '* -1
        WriteParam("Motion", "DJOffsetZ", DJOffsetZ, MotionPamaPath)
        'Else
        '    MsgBox("Z轴补偿调整超过范围！Z轴补偿范围必须小于等于5")
        'End If
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        If Motion_AutoRun = False And Motion_ResetFinish = True Then
            If AutoRun.IsBusy = False Then
                AutoRun.RunWorkerAsync()
            End If
        ElseIf Motion_AutoRun = True And MotionPause = True Then
            If ButtonQG_YuanAlam = True Then
                If ButtonQG_Yuan = True Then
                    ButtonQG_YuanAlam = False
                End If
            End If
            If ButtonQG_DongAlam = True Then
                If ButtonQG_Dong = True Then
                    ButtonQG_DongAlam = False
                End If
            End If
            If DianQG_YuanAlam = True Then
                If DianQG_Yuan = True Then
                    DianQG_YuanAlam = False
                End If
            End If
            If DianQG_DongAlam = True Then
                If DianQG_Dong = True Then
                    DianQG_DongAlam = False
                End If
            End If
            If ButtonQG_YuanAlam = False And ButtonQG_DongAlam = False And DianQG_YuanAlam = False And DianQG_DongAlam = False Then
                AutoRunPause.Set()
                MotionPause = False
                If ButtonColumNum >= 10 Or BaseColumNum >= 10 Or EmptyNumAlam = True Then
                    PickEmpty = False
                    EmptyNumAlam = False
                    For i = 0 To 9
                        For j = 0 To 9
                            ButtonPalletStaus(i, j) = 1
                            BasePalletStaus(i, j) = 1
                        Next
                    Next
                End If

                ZK_Alam = False
            End If
            adt8940a1_write_bit(0, 6, 1)
        End If
        GroupBox9.Enabled = False
        TabControl4.Enabled = False
        Button43.Enabled = False
        Button44.Enabled = False
        Button18.Enabled = False
        GroupBox1.Enabled = False
        GroupBox4.Enabled = False
        '  Form2.GroupBox8.Enabled = True
        Button46.Enabled = False
        Button4.Enabled = False
        TabControl3.Enabled = False
    End Sub
    Private Sub SetBit(ByVal IsSet As Boolean, ByVal Index As Integer)
        If Motion_EmStop = False Then
            If IsSet = True Then
                adt8940a1_write_bit(0, Index, 1)
            Else
                adt8940a1_write_bit(0, Index, 0)
            End If
        End If
    End Sub
    Private Sub AutoRun_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles AutoRun.DoWork
        Dim EmptyAdd As Integer
        '第一次启动运行到左等待位


        Dim dt As Long
        Do Until Motion_EmStop = True

            'Form3.Show()
            'Form3.BringToFront()
            GroupBox8.Visible = True
            GroupBox8.BringToFront()
            GroupBox9.Enabled = False
            TabControl4.Enabled = False
            Button43.Enabled = False
            Button44.Enabled = False
            Button18.Enabled = False
            GroupBox1.Enabled = False
            GroupBox4.Enabled = False
            '  Form2.GroupBox8.Enabled = True
            Button46.Enabled = False
            Button4.Enabled = False
            TabControl3.Enabled = False
            Motion_AutoRun = True
            SetBit(True, 6)
            dt = GetTickCount
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            If ButtonColumNum >= 10 Or BaseColumNum >= 10 Or EmptyAdd >= EmptyNum Then '物料取完，换物料,按键或者底座已组装完
                If ButtonColumNum >= 10 Or BaseColumNum >= 10 Then
                    PickEmpty = True
                End If
                If EmptyAdd >= EmptyNum Then
                    EmptyNumAlam = True
                End If
                MotionPause = True
                SetBit(False, 1)
                Call Motion_SingleAxisGo_Abs(3, Wait_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(3)
                Call Motion_SingleAxisGo_Abs(1, Wait_Point.X / X_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(2, 0, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(2)
                Call Wait_SingAxisG0_AbsFinish(1)
                Do
                    Thread.Sleep(10)
                    Application.DoEvents()
                Loop Until (PickEmpty = False And MotionPause = False) Or Motion_EmStop = True
                EmptyAdd = 0
                ButtonRowNum = 0
                ButtonColumNum = 0
                BaseRowNum = 0
                BaseColumNum = 0
            End If

            Dim IndexC As Integer, IndexR As Integer


            '/////////////////运动到按键拍照托盘位段程序//////////////////////////////////////////////////////////////////////////////////////////////////////////////////
LeftCycle:
            If Motion_EmStop = True Then
                Exit Sub
            End If
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = False Then
                If BaseRowNum >= 9 Then
                    BaseColumNum = BaseColumNum + 1
                    BaseRowNum = 0
                End If
                If ButtonRowNum >= 9 Then
                    ButtonColumNum = ButtonColumNum + 1
                    ButtonRowNum = 0
                End If

                If ButtonColumNum >= 10 Or BaseColumNum >= 10 Or EmptyAdd >= EmptyNum Then
                    GoTo ExitPhoto
                Else
                    IndexC = ButtonColumNum
                    IndexR = ButtonRowNum
                End If
            End If
            '运动到拍照位
            Call Motion_XYGo_Abs(TakePhoto(IndexC, IndexR).X / X_PlsToWld, TakePhoto(IndexC, IndexR).Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
            Call Motion_SingleAxisGo_Abs(4, TakePhoto(IndexC, IndexR).R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
            Call Wait_SingAxisG0_AbsFinish(4) '等待R运动完成
            Call Wait_XYGo_AbsFinish() '等待XY运动完成
            AutoRunPause.WaitOne()  '检测暂停信号
            Call Motion_SingleAxisGo_Abs(3, TakePhoto(IndexC, IndexR).Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'z轴先动
            SetBit(True, 1)
            Call Wait_SingAxisG0_AbsFinish(3)
            'adt8940a1_write_bit(0, 1, 1) '开上光源

            ' LeftRowNum = LeftRowNum + 1

            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            If Motion_EmStop = False Then
                Thread.Sleep(200) '等待0.2S
            End If
            ' ''/////////////////拍照段程序//////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Dim RobotCurrentPosition As RobotPositon
            RobotCurrentPosition.X = TakePhoto(IndexC, IndexR).X
            RobotCurrentPosition.Y = TakePhoto(IndexC, IndexR).Y
            RobotCurrentPosition.U = TakePhoto(IndexC, IndexR).R
            'call Vision
            Dim Position As RobotImagePositon
            R1DownChangeExTime(R1Down_Image, Vision_ExTime2)
            If Motion_EmStop = False Then
                For i = 0 To 2 '没拍到拍三次
                    If R1DownGrabImage() = True Then '采集图像
                        Position = LightMovingCamera.GetMovingButton(R1Down_Image, Form2Window, False, True, RobotCurrentPosition)
                        'LightMovingCamera.GetMovingButton(Form2Image, Form2Window, False, True, aaa) '处理图像，获得位置
                    Else
                        'ButtonColumNum = ButtonColumNum + 1
                        Position = Nothing
                        MsgBox("上相机已掉线！")
                        Motion_AutoRun = False
                        CameraLost = True
                        Exit Sub
                    End If
                    If Motion_EmStop = True Then
                        Exit For
                    End If
                    If Position.Result <> 1 And i = 2 Then '未找到产品，重新找
                        ButtonPalletStaus(ButtonColumNum, ButtonRowNum) = 2
                        ButtonRowNum = ButtonRowNum + 1
                        EmptyAdd = EmptyAdd + 1
                        Position = Nothing
                        GoTo LeftCycle
                    ElseIf Position.Result = 1 Then
                        EmptyAdd = 0
                        Exit For
                    End If
                Next
            End If
            '拍到了继续运行
            Dim Tool0Positon As RobotPositon ', Tool2Postion As RobotPoint
            Tool0Positon = TransToolN_Tool0(Position.RobotX, Position.RobotY, Tool_2_OffsetX, Tool_2_OffsetY, 0) '转换为tool2的位置
            'adt8940a1_write_bit(0, 1, 0) '关光源
            SetBit(False, 1)
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            Call Motion_XYGo_Abs((Tool0Positon.X + PickOffsetX) / X_PlsToWld, (Tool0Positon.Y + PickOffsetY) / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime) '运行到视觉拍照转换的点
            Call Motion_Step(3, -20 / Z_PlsToWld, Motion_Z_RunSpeed)
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            'Call Motion_SingleAxisGo_Abs(4, (Tool0Positon.U) / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            'adt8940a1_write_bit(0, 3, 1) '开气缸
            SetBit(True, 3)
            ' Call Wait_SingAxisG0_AbsFinish(4) '检测R运动是否完成
            Call Wait_XYGo_AbsFinish() '检测XY运动是否完成
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            Call Motion_SingleAxisGo_Abs(3, Pick_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'z轴取料高度
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            AutoRunPause.WaitOne()  '检测暂停信号
            Dim dt1 As Long
            dt1 = GetTickCount
            Do Until ButtonQG_Dong = True Or Motion_EmStop = True '等待气缸动点
                If GetTickCount - dt1 >= 3000 Then
                    ButtonQG_DongAlam = True
                End If
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            ''/////////////////吸料///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            For i = 0 To 1   'for循环用来判断未吸到产品后重复吸三次\

                If Motion_EmStop = False Then
                    Thread.Sleep(200) '等待0.2S
                Else
                    Exit For
                End If
                ' adt8940a1_write_bit(0, 2, 1) '开真空
                SetBit(True, 2)
                If Motion_EmStop = False Then
                    Thread.Sleep(Motion_PickTimeDelay * 1000) '等待0.3S
                End If
                'Do
                '    Thread.Sleep(50)
                '    Application.DoEvents()
                'Loop Until ZK_GY = True  '等待真空感应
                Call Motion_Step(3, -30 / Z_PlsToWld, Motion_Z_RunSpeed)
                Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
                AutoRunPause.WaitOne()  '检测暂停信号
                If Motion_EmStop = True Then '退出自动程序
                    Exit Sub
                End If
                If ZK_GY = False Then '未吸起来再去拍照
                    ' adt8940a1_write_bit(0, 2, 0) '关真空
                    SetBit(False, 2)
                    If i = 1 Then  '吸三次未吸到，拍下一个
                        SetBit(False, 3) '关气缸
                        'ZK_Alam = True  '显示报警
                        ' MotionPause = True
                        'Do
                        '    Thread.Sleep(10)
                        '    Application.DoEvents()
                        'Loop Until ZK_Alam = False Or Motion_EmStop = True  '等待启动按钮复位报警信号
                        ButtonPalletStaus(ButtonColumNum, ButtonRowNum) = 2
                        ButtonRowNum = ButtonRowNum + 1
                        EmptyAdd = EmptyAdd + 1
                        If Motion_EmStop = False Then
                            GoTo LeftCycle
                        End If
                    End If

                    Call Motion_SingleAxisGo_Abs(3, Pick_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'z轴取料高度
                    Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
                    AutoRunPause.WaitOne()  '检测暂停信号
                    If Motion_EmStop = True Then '退出自动程序
                        Exit Sub
                    End If
                Else
                    'adt8940a1_write_bit(0, 3, 0) '关气缸
                    ' SetBit(False, 3)
                    ButtonPalletStaus(ButtonColumNum, ButtonRowNum) = 0
                    ButtonRowNum = ButtonRowNum + 1
                    EmptyAdd = 0
                    AutoRunPause.WaitOne()  '检测暂停信号
                    If Motion_EmStop = True Then '退出自动程序
                        Exit Sub
                    End If
                    Exit For
                End If
            Next
            '//////////////////////////////////////////////去底部相机拍照///////////////////////////////////////////////////////////////////////////////
            '  Call Motion_SingleAxisGo_Abs(3, 50 / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            ' Call Wait_SingAxisG0_AbsFinish(3)
            ' Call Motion_SingleAxisGo_Abs(3, Wait_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) '上升到等待位
            ' Call Wait_SingAxisG0_AbsFinish(3)
            'dt1 = GetTickCount
            'Do Until ButtonQG_Yuan = True Or Motion_EmStop = True  '等待气缸原点
            '    Thread.Sleep(10)
            '    Application.DoEvents()
            '    If GetTickCount - dt1 >= 3000 Then
            '        ButtonQG_YuanAlam = True
            '    End If
            'Loop
            ' Call Motion_XYGo_Abs(DownCameraTakePhoto.X / X_PlsToWld, DownCameraTakePhoto.Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime) '
            Call Motion_SingleAxisGo_Abs(1, DownCameraTakePhoto.X / X_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
            Call Motion_SingleAxisGo_Abs(4, DownCameraTakePhoto.R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
            Call Wait_SingAxisG0_AbsFinish(4) '等待R运动完成
            Call Wait_SingAxisG0_AbsFinish(1) '等待R运动完成
            AutoRunPause.WaitOne()  '检测暂停信号
            'Call Wait_XYGo_AbsFinish() '等待XY运动完成
            Call Motion_SingleAxisGo_Abs(3, DownCameraTakePhoto.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'XY到位后，Z再向下
            SetBit(True, 0)
            SetBit(True, 3)
            Call Wait_SingAxisG0_AbsFinish(3)

            ' adt8940a1_write_bit(0, 0, 1) '开下光源

            ' adt8940a1_write_bit(0, 3, 1) '开气缸
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            dt1 = GetTickCount
            Do Until ButtonQG_Dong = True Or Motion_EmStop = True  '等待气缸动点
                If GetTickCount - dt1 >= 3000 Then
                    ButtonQG_DongAlam = True
                End If
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            If Motion_EmStop = False Then
                Thread.Sleep(200) '等待0.2S
            End If
            Dim DownPosition As RobotImagePositon
            If Motion_EmStop = False Then
                For i = 0 To 2 '没拍到拍三次
                    If R2DownGrabImage() = True Then '采集图像

                        DownPosition = LightMovingCamera.GetDownButton(R2Down_Image, Form2Window, False, True, RobotCurrentPosition)
                        'LightMovingCamera.GetDownButton(Form2Image, Form2Window, False, False, aaa) '处理图像，获得位置
                    Else
                        'ButtonColumNum = ButtonColumNum + 1
                        DownPosition = Nothing
                        MsgBox("下相机已掉线！")
                        Motion_AutoRun = False
                        CameraLost = True
                        Exit Sub
                    End If
                    If DownPosition.Result <> 1 And i = 2 Then '未找到产品，重新放回去再拍下一个
                        'adt8940a1_write_bit(0, 3, 0) '关气缸
                        'adt8940a1_write_bit(0, 0, 0) '关光源
                        SetBit(False, 3)
                        SetBit(False, 0)
                        AutoRunPause.WaitOne()  '检测暂停信号
                        If Motion_EmStop = True Then '退出自动程序
                            Exit Sub
                        End If
                        Call Motion_SingleAxisGo_Abs(3, 50 / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                        Call Wait_SingAxisG0_AbsFinish(3)
                        'If Motion_EmStop = False Then
                        '    Thread.Sleep(500)
                        'End If
                        AutoRunPause.WaitOne()  '检测暂停信号
                        If Motion_EmStop = True Then '退出自动程序
                            Exit Sub
                        End If
                        Call Motion_XYGo_Abs(Tool0Positon.X / X_PlsToWld, Tool0Positon.Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime) '
                        Call Wait_XYGo_AbsFinish() '等待XY运动完成
                        AutoRunPause.WaitOne()  '检测暂停信号
                        If Motion_EmStop = True Then '退出自动程序
                            Exit Sub
                        End If
                        Call Motion_SingleAxisGo_Abs(3, Pick_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                        ' adt8940a1_write_bit(0, 3, 1) '开气缸
                        SetBit(True, 3)
                        Call Wait_SingAxisG0_AbsFinish(3)
                        AutoRunPause.WaitOne()  '检测暂停信号
                        If Motion_EmStop = True Then '退出自动程序
                            Exit Sub
                        End If
                        dt1 = GetTickCount
                        Do
                            If GetTickCount - dt1 >= 3000 Then
                                ButtonQG_DongAlam = True
                            End If
                            Thread.Sleep(10)
                            Application.DoEvents()
                        Loop Until ButtonQG_Dong = True Or Motion_EmStop = True
                        ' adt8940a1_write_bit(0, 2, 0)
                        SetBit(False, 2)
                        If Motion_EmStop = False Then
                            Thread.Sleep(500)
                        End If
                        AutoRunPause.WaitOne()  '检测暂停信号
                        If Motion_EmStop = True Then '退出自动程序
                            Exit Sub
                        End If
                        'adt8940a1_write_bit(0, 3, 0) '关气缸
                        SetBit(False, 3)
                        DownPosition = Nothing
                        ButtonPalletStaus(ButtonColumNum, ButtonRowNum - 1) = 2
                        GoTo LeftCycle '取下一个
                    ElseIf DownPosition.Result = 1 Then
                        'adt8940a1_write_bit(0, 0, 0) '关光源
                        ' adt8940a1_write_bit(0, 3, 0) '关气缸
                        SetBit(False, 0)
                        SetBit(False, 3)

                        Exit For
                    End If
                Next
            End If
            dt1 = GetTickCount
            Do Until ButtonQG_Yuan = True Or Motion_EmStop = True  '等待气缸原点
                Thread.Sleep(10)
                Application.DoEvents()
                If GetTickCount - dt1 >= 3000 Then
                    ButtonQG_YuanAlam = True
                End If
            Loop
            '///////////////////////////////////////拍放料位///////////////////////////////////////////////////////////////////////////////////////////////////
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
RightCycle:
            If Motion_EmStop = True Then
                Exit Sub
            End If
            If BaseRowNum >= 9 Then
                BaseColumNum = BaseColumNum + 1
                BaseRowNum = 0
            End If
            If BaseColumNum >= 10 Or EmptyAdd >= EmptyNum Then
                GoTo ExitPhoto
            Else
                IndexC = BaseColumNum
                IndexR = BaseRowNum
            End If

            '运动到拍照位
            Call Motion_XYGo_Abs(TakePhoto2(IndexC, IndexR).X / X_PlsToWld, TakePhoto2(IndexC, IndexR).Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
            Call Motion_SingleAxisGo_Abs(4, TakePhoto2(IndexC, IndexR).R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
            Call Wait_XYGo_AbsFinish() '等待XY运动完成
            Call Wait_SingAxisG0_AbsFinish(4) '等待R运动完成
            AutoRunPause.WaitOne()  '检测暂停信号
            Call Motion_SingleAxisGo_Abs(3, TakePhoto2(IndexC, IndexR).Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'z轴先动
            'adt8940a1_write_bit(0, 1, 1) '开上光源
            SetBit(True, 1)
            Call Wait_SingAxisG0_AbsFinish(3)

            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            If Motion_EmStop = False Then
                Thread.Sleep(200) '等待0.2S
            End If
            ' ''/////////////////拍照段程序//////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            RobotCurrentPosition.X = TakePhoto2(IndexC, IndexR).X
            RobotCurrentPosition.Y = TakePhoto2(IndexC, IndexR).Y
            RobotCurrentPosition.U = TakePhoto2(IndexC, IndexR).R
            'call Vision
            ' Dim Position As RobotImagePositon
            R1DownChangeExTime(R1Down_Image, Vision_ExpTime)
            If Motion_EmStop = False Then
                For i = 0 To 2 '没拍到拍三次

                    If R1DownGrabImage() = True Then '采集图像

                        Position = LightMovingCamera.GetBase(R1Down_Image, Form2Window, False, True, RobotCurrentPosition)
                        '  LightMovingCamera.GetBase(Form2Image, Form2Window, False, True, aaa) '处理图像，获得位置
                    Else
                        'ButtonColumNum = ButtonColumNum + 1
                        Position = Nothing
                        MsgBox("上相机已掉线！")
                        Motion_AutoRun = False
                        CameraLost = True
                        Exit Sub
                    End If
                    If Position.Result <> 1 And i = 2 Then '未找到产品，重新找
                        BasePalletStaus(BaseColumNum, BaseRowNum) = 2
                        BaseRowNum = BaseRowNum + 1
                        EmptyAdd = EmptyAdd + 1
                        Position = Nothing
                        SetBit(False, 1)
                        GoTo RightCycle
                    ElseIf Position.Result = 1 Then
                        EmptyAdd = 0
                        Exit For
                    End If
                Next
            End If
            '拍到了继续运行
            Dim AngleTrans As Double = 0
            'If (DownPosition.Angle - Position.Angle + ButtonAngleOffset) > 180 Then
            '    AngleTrans = (DownPosition.Angle - Position.Angle + ButtonAngleOffset) - 360
            'ElseIf (DownPosition.Angle - Position.Angle + ButtonAngleOffset) < -180 Then
            '    AngleTrans = (DownPosition.Angle - Position.Angle + ButtonAngleOffset) + 360
            'Else
            '    AngleTrans = (DownPosition.Angle - Position.Angle + ButtonAngleOffset)
            'End If
            AngleTrans = (-DownPosition.Angle - Position.Angle + ButtonAngleOffset)

            Dim Tool3Positon As RobotPositon ', Tool2Postion As RobotPoint
            Tool0Positon = TransToolN_Tool0(Position.RobotX, Position.RobotY, Tool_2_OffsetX, Tool_2_OffsetY, AngleTrans) '转换为tool2的位置
            Tool3Positon = TransToolN_Tool0((Position.RobotX + DJOffsetX + DJOffsetX2), (Position.RobotY + DJOffsetY + DJOffsetY2), Tool_3_OffsetX, Tool_3_OffsetY, 0) '转换为tool3的位置
            'adt8940a1_write_bit(0, 1, 0) '关光源
            SetBit(False, 1)
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            '//////////////////////////////////////////////////////////////点胶段程序///////////////////////////////////////////////////////////////////////////
            BasePalletStaus(BaseColumNum, BaseRowNum) = 0
            BaseRowNum = BaseRowNum + 1
            Call Motion_Step(3, -30 / Z_PlsToWld, Motion_Z_RunSpeed)
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            Call Motion_XYGo_Abs(Tool3Positon.X / X_PlsToWld, Tool3Positon.Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime) '运行到视觉拍照转换的打胶点
            'adt8940a1_write_bit(0, 4, 1) '开点胶气缸
            Call Wait_XYGo_AbsFinish() '等待XY运动完成
            SetBit(True, 4)
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            Call Motion_SingleAxisGo_Abs(3, (OffSetDianJiao_Point.Z) / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'z轴到点胶位
            Call Wait_SingAxisG0_AbsFinish(3)
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            dt1 = GetTickCount
            Do Until DianQG_Dong = True Or Motion_EmStop = True  '等待气缸动点
                If GetTickCount - dt1 >= 3000 Then
                    DianQG_DongAlam = True
                End If
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            If Motion_EmStop = False Then
                Thread.Sleep(200)
            End If
            Dim Tim As Long
            ' adt8940a1_write_bit(0, 5, 1) '打开点胶信号
            SetBit(True, 5)
            Tim = GetTickCount
            Do Until ((GetTickCount - Tim) >= Motion_DianJiaoTime * 1000) Or Motion_EmStop = True  '点胶延时
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            adt8940a1_write_bit(0, 5, 0) '关点胶信号
            Tim = GetTickCount
            Do Until ((GetTickCount - Tim) >= Motion_AfterDianJiaoTime * 1000) Or Motion_EmStop = True  '点胶后延时
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            Call Motion_Step(2, Motion_DianJiaoPositon2 / Y_PlsToWld, Motion_XY_RunSpeed) 'Z向上30
            Call Wait_SingAxisG0_AbsFinish(2) '检测y运动是否完成
            SetBit(True, 5)
            Tim = GetTickCount
            Do Until ((GetTickCount - Tim) >= Motion_DianJiaoTime2 * 1000) Or Motion_EmStop = True  '点胶延时
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            adt8940a1_write_bit(0, 5, 0) '关点胶信号
            Tim = GetTickCount
            Do Until ((GetTickCount - Tim) >= Motion_AfterDianJiaoTime * 1000) Or Motion_EmStop = True  '点胶后延时
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If


            'dt8940a1_write_bit(0, 4, 0) '关点胶气缸

            Call Motion_Step(3, -10 / Z_PlsToWld, Motion_Z_RunSpeed * 0.5) 'Z向上30
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            Call Motion_Step(3, -20 / Z_PlsToWld, Motion_Z_RunSpeed) 'Z向上30
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            SetBit(False, 4)
            dt1 = GetTickCount
            Do Until DianQG_Yuan = True Or Motion_EmStop = True  '等待气缸原点
                If GetTickCount - dt1 >= 3000 Then
                    DianQG_YuanAlam = True
                End If
                Thread.Sleep(10)
                Application.DoEvents()
            Loop

            ''/////////////////放料/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            Call Motion_XYGo_Abs((Tool0Positon.X + PutOffsetX) / X_PlsToWld, (Tool0Positon.Y + PutOffsetY) / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime) '运行到视觉拍照转换的放料点
            Call Motion_SingleAxisGo_Abs(4, Tool0Positon.U / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
            ' adt8940a1_write_bit(0, 3, 1) '开吸料气缸

            Call Wait_SingAxisG0_AbsFinish(4) '检测R运动是否完成
            Call Wait_XYGo_AbsFinish() '检测XY运动是否完成
            SetBit(True, 3)
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            dt1 = GetTickCount
            Do Until ButtonQG_Dong = True Or Motion_EmStop = True '等待气缸动点
                If GetTickCount - dt1 >= 3000 Then
                    ButtonQG_DongAlam = True
                End If
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            Call Motion_SingleAxisGo_Abs(3, Put_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime) 'z轴放料高度
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            If Motion_EmStop = False Then
                Thread.Sleep(200) '等待0.2s
            End If
            'adt8940a1_write_bit(0, 2, 0) '关真空
            SetBit(False, 2)
            'If Motion_EmStop = False Then
            '    Thread.Sleep(300) '等待0.2s
            'End If
            '怼一怼，扭一扭
            ''Call Motion_Step(4, 5 / R_PlsToWld, Motion_R_RunSpeed)
            ''Call Motion_Step(3, 3 / Z_PlsToWld, Motion_Z_RunSpeed)
            ''Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            ''Call Wait_SingAxisG0_AbsFinish(4) '检测z运动是否完成
            ''Call Motion_Step(3, -3 / Z_PlsToWld, Motion_Z_RunSpeed)
            ''Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            ''Call Motion_Step(4, -10 / R_PlsToWld, Motion_R_RunSpeed)
            ''Call Motion_Step(3, 3 / Z_PlsToWld, Motion_Z_RunSpeed)
            ''Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            ''Call Wait_SingAxisG0_AbsFinish(4) '检测z运动是否完成

            'Call Motion_Step(3, 2 / Z_PlsToWld, Motion_Z_RunSpeed)
            'Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            'Call Motion_Step(3, -3 / Z_PlsToWld, Motion_Z_RunSpeed)
            'Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            'Call Motion_Step(3, 3 / Z_PlsToWld, Motion_Z_RunSpeed)
            'Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成

            If Motion_EmStop = False Then
                Thread.Sleep(Motion_PutTimeDelay * 1000) '等待0.2s
            End If
            Call Motion_Step(3, -10 / Z_PlsToWld, Motion_Z_RunSpeed * 0.5)
            Call Wait_SingAxisG0_AbsFinish(3) '检测z运动是否完成
            ' adt8940a1_write_bit(0, 3, 0) '关气缸
            SetBit(False, 3)
            dt1 = GetTickCount
            Do Until ButtonQG_Yuan = True Or Motion_EmStop = True  '等待气缸动点
                If GetTickCount - dt1 >= 3000 Then
                    ButtonQG_YuanAlam = True
                End If
                Thread.Sleep(10)
                Application.DoEvents()
            Loop
            AutoRunPause.WaitOne()  '检测暂停信号
            If Motion_EmStop = True Then '退出自动程序
                Exit Sub
            End If
            ProductAdd = ProductAdd + 1
            WriteParam("Motion", "ProductAdd", ProductAdd, MotionPamaPath)
ExitPhoto:
            Thread.Sleep(200)
            Application.DoEvents()
            CycleTime = (GetTickCount - dt) / 1000
        Loop
        AutoRunPause.WaitOne()
        If AutoRun.CancellationPending = True Then
            Motion_AutoRun = False
            Exit Sub
        End If

    End Sub

    Private Sub Button13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button13.Click
        If Motion_EmStop = False Then
            If Motion_AutoRun = False And Motion_EmStop = False And Motion_Reseting = False Then

                If Reset.IsBusy = False Then
                    If CheckBox2.Checked = True Then
                        ButtonColumNum = 0
                        ButtonRowNum = 0
                        BaseColumNum = 0
                        BaseRowNum = 0


                    End If
                    ZK_Alam = False
                    PickEmpty = False
                    EmptyNumAlam = False
                    ButtonQG_DongAlam = False
                    ButtonQG_YuanAlam = False
                    DianQG_DongAlam = False
                    DianQG_YuanAlam = False
                    Motion_ResetFinish = False
                    Reset.RunWorkerAsync()
                    For i = 0 To 9
                        For j = 0 To 9
                            ButtonPalletStaus(i, j) = 0
                            BasePalletStaus(i, j) = 0
                        Next
                    Next
                    For i = ButtonColumNum To 9
                        Dim a As Integer
                        If i = ButtonColumNum Then
                            a = ButtonRowNum
                        Else
                            a = 0
                        End If
                        For j = a To 9
                            ButtonPalletStaus(i, j) = 1
                            'BasePalletStaus(i, j) = 0
                        Next
                    Next
                    For i = BaseColumNum To 9
                        Dim a As Integer
                        If i = BaseColumNum Then
                            a = BaseRowNum
                        Else
                            a = 0
                        End If
                        For j = a To 9
                            BasePalletStaus(i, j) = 1
                            'BasePalletStaus(i, j) = 0
                        Next
                    Next
                End If


            End If
        Else
            MsgBox("急停中，不能复位！")
        End If
    End Sub

    Private Sub Button14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button14.Click
        If Motion_AutoRun = True And MotionPause = False Then
            AutoRunPause.Reset()
            MotionPause = True
        End If
    End Sub

    Private Sub Reset_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles Reset.DoWork
        Motion_Reseting = True
        For i = 0 To 8
            adt8940a1_write_bit(0, i, 0)
        Next
        If CheckBox2.Checked = True Then
            ButtonColumNum = 0
            ButtonRowNum = 0
            BaseColumNum = 0
            BaseRowNum = 0
            'CheckBox2.Checked = False
        End If
        ZK_Alam = False
        ButtonQG_DongAlam = False
        ButtonQG_YuanAlam = False
        DianQG_DongAlam = False
        DianQG_YuanAlam = False
        Motion_ResetFinish = False

        Dim dt As Long
        dt = GetTickCount
        Do
            Thread.Sleep(500)
            Application.DoEvents()
        Loop Until (GetTickCount - dt > 2000) Or ButtonQG_Yuan = True Or Motion_EmStop = True
        dt = GetTickCount
        Do
            Thread.Sleep(500)
            Application.DoEvents()
        Loop Until (GetTickCount - dt > 2000) Or DianQG_Yuan = True Or Motion_EmStop = True
        If ButtonQG_Yuan = True And DianQG_Yuan = True Then
            Motion_ZGoHome()
            If Check_ZGoHomeStatus() = True Then
                'Motion_GoHome(1, Motion_HomeLowSpeed, Motion_HomeHighSpeed)
                'Motion_GoHome(2, Motion_HomeLowSpeed, Motion_HomeHighSpeed)
                'Motion_GoHome(4, Motion_HomeLowSpeed, Motion_HomeHighSpeed)
                Motion_X_GoHomeFinish = False
                Motion_Y_GoHomeFinish = False
                Motion_R_GoHomeFinish = False
                If XGOHOME.IsBusy = False Then
                    XGOHOME.RunWorkerAsync()
                End If
                If YGOHOME.IsBusy = False Then
                    YGOHOME.RunWorkerAsync()
                End If
                If RGOHOME.IsBusy = False Then
                    RGOHOME.RunWorkerAsync()
                End If
                Do Until (Motion_X_GoHomeFinish = True And Motion_Y_GoHomeFinish = True And Motion_R_GoHomeFinish = True) Or Motion_EmStop = True
                    Thread.Sleep(50)
                    Application.DoEvents()
                Loop
                If CheckBox2.Checked = True Then
                    ButtonColumNum = 0
                    ButtonRowNum = 0
                    BaseColumNum = 0
                    BaseRowNum = 0
                    'CheckBox2.Checked = False
                End If
                If Motion_EmStop = False Then
                    Motion_Reseting = False
                    Motion_ResetFinish = True
                    CheckBox2.Checked = False
                Else
                    Motion_ResetFinish = False
                    Motion_Reseting = False
                End If
            Else
                Motion_Reseting = False
                Exit Sub
            End If
            Else
                Motion_Reseting = False
            MsgBox("气缸不在原点，复位失败！")
            End If
    End Sub

    Private Sub Button37_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button37.Click
        If Motion_Out_ZK = True Then
            adt8940a1_write_bit(0, 2, 0)
        Else
            adt8940a1_write_bit(0, 2, 1)
        End If
    End Sub

    Private Sub Button42_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button42.Click
        If Motion_Out_ButtonQG = True Then
            adt8940a1_write_bit(0, 3, 0)
        Else
            adt8940a1_write_bit(0, 3, 1)
        End If
    End Sub

    Private Sub Button31_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button31.Click
        If Motion_Out_UpGY = True Then
            adt8940a1_write_bit(0, 1, 0)
        Else
            adt8940a1_write_bit(0, 1, 1)
        End If
    End Sub

    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button4_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button4_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Alam_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles Alam.DoWork
        Do
            If MotionPause = True Then
                If CBool(adt8940a1_get_out(0, 6)) = True Then
                    adt8940a1_write_bit(0, 6, 0)
                Else
                    adt8940a1_write_bit(0, 6, 1)
                End If
            End If
            Thread.Sleep(1000)
            Application.DoEvents()
            'If Motion_AutoRun = True Then
            '    If Motion_Out_ButtonQG = True Then
            '        Dim dt As Long
            '        dt = GetTickCount
            '        Do
            '            Thread.Sleep(500)
            '            Application.DoEvents()
            '        Loop Until ButtonQG_Dong = True Or (GetTickCount - dt >= 3000)
            '        If ButtonQG_Dong = False Then
            '            ButtonQG_DongAlam = True
            '            AutoRunPause.Reset()
            '            MotionPause = True
            '        End If
            '    Else
            '        Dim dt As Long
            '        dt = GetTickCount
            '        Do
            '            Thread.Sleep(500)
            '            Application.DoEvents()
            '        Loop Until ButtonQG_Yuan = True Or (GetTickCount - dt >= 3000)
            '        If ButtonQG_Yuan = False Then
            '            ButtonQG_YuanAlam = True
            '            AutoRunPause.Reset()
            '            MotionPause = True
            '        End If
            '    End If

            '    If Motion_Out_DianQG = True Then
            '        Dim dt As Long
            '        dt = GetTickCount
            '        Do
            '            Thread.Sleep(500)
            '            Application.DoEvents()
            '        Loop Until DianQG_Dong = True Or (GetTickCount - dt >= 3000)
            '        If DianQG_Dong = False Then
            '            DianQG_DongAlam = True
            '            AutoRunPause.Reset()
            '            MotionPause = True
            '        End If
            '    Else
            '        Dim dt As Long
            '        dt = GetTickCount
            '        Do
            '            Thread.Sleep(500)
            '            Application.DoEvents()
            '        Loop Until DianQG_Yuan = True Or (GetTickCount - dt >= 3000)
            '        If DianQG_Yuan = False Then
            '            DianQG_YuanAlam = True
            '            AutoRunPause.Reset()
            '            MotionPause = True
            '        End If
            '    End If

            'Else
            '    Thread.Sleep(1000)
            '    Application.DoEvents()
            'End If
        Loop
    End Sub

    Private Sub Button33_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button33.Click
        Dim ImageName As String
        ImageName = "底座基准图像"
        If OpenBaseImage(ImageName) = True Then

            Button53.Enabled = True
            Button54.Enabled = True
            ImageOpen = True
        End If
    End Sub

    Private Sub Button32_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button32.Click
        Dim ImageName As String
        Dim str As String

        str = MessageBox.Show("确认注册基准图像吗 ？", "提示 ", MessageBoxButtons.YesNo)
        If str = DialogResult.Yes Then

            ImageName = "底座基准图像"


            If SaveBaseImage(ImageName) = True Then
                Button53.Enabled = True
                Button54.Enabled = True

            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub GroupBox5_Enter_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox5.Enter

    End Sub

    Private Sub Button53_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button53.Click
        Dim ImageName As String


        ImageName = "BaseDingWeiROI.reg"
        If DrawRaRECTROI(ImageName) Then

        Else
            MsgBox("画取ROI失败")
        End If
    End Sub

    Private Sub Button56_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button56.Click

        Template_MinValue = Val(TextBox107.Text)
        WriteParam("Vision", "Template_MinValue", Template_MinValue, VisionPamaPath)
        Template_MaxValue = Val(TextBox101.Text)
        WriteParam("Vision", "Template_MaxValue", Template_MaxValue, VisionPamaPath)
        Template_Opening = Val(TextBox110.Text)
        WriteParam("Vision", "Template_Opening", Template_Opening, VisionPamaPath)
        Template_MinArea = Val(TextBox113.Text)
        WriteParam("Vision", "Template_MinArea", Template_MinArea, VisionPamaPath)
        Template_MaxArea = Val(TextBox111.Text)
        WriteParam("Vision", "Template_MaxArea", Template_MaxArea, VisionPamaPath)
        Template_MinScore = Val(TextBox100.Text)
        WriteParam("Vision", "Template_MinScore", Template_MinScore, VisionPamaPath)
        Template_Goldenlevels = Val(TextBox36.Text)
        WriteParam("Vision", "Template_Goldenlevels", Template_Goldenlevels, VisionPamaPath)
        Template_MinContrast = Val(TextBox103.Text)
        WriteParam("Vision", "Template_MinContrast", Template_MinContrast, VisionPamaPath)
        Vision_ExpTime = Val(TextBox102.Text)
        WriteParam("Vision", "Vision_ExpTime", Vision_ExpTime, VisionPamaPath)
        ButtonAngleOffset = Val(TextBox131.Text)
        WriteParam("Vision", "ButtonAngleOffset", ButtonAngleOffset, VisionPamaPath)


    End Sub

    Private Sub Button54_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button54.Click
        Dim holeROI As HObject = Nothing, Form2ImageReduce As HObject = Nothing, ho_ConnectedRegions As HObject = Nothing
        Dim ho_Region As HObject = Nothing, ho_RegionOpening As HObject = Nothing, ho_RegionFillUp As HObject = Nothing
        Dim ho_SelectedRegions As HObject = Nothing, ho_BinImage As HObject = Nothing, ho_Cross As HObject = Nothing

        Dim hv_RX As HTuple = Nothing, hv_RY As HTuple = Nothing, hv_Phi As HTuple = Nothing, hv_Len_1 As HTuple = Nothing, hv_Len_2 As HTuple = Nothing
        Dim hv_Area As HTuple = Nothing, hv_Row As HTuple = Nothing, hv_Column As HTuple = Nothing
        Try
            HOperatorSet.GenEmptyObj(holeROI)
            HOperatorSet.GenEmptyObj(Form2ImageReduce)
            HOperatorSet.GenEmptyObj(ho_Region)
            HOperatorSet.GenEmptyObj(ho_RegionOpening)
            HOperatorSet.GenEmptyObj(ho_ConnectedRegions)
            HOperatorSet.GenEmptyObj(ho_SelectedRegions)
            HOperatorSet.GenEmptyObj(ho_BinImage)
            HOperatorSet.GenEmptyObj(ho_Cross)
            HOperatorSet.GenEmptyObj(ho_RegionFillUp)

            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
            HOperatorSet.DrawCircle(Form2Window, hv_RY, hv_RX, hv_Phi) ', hv_Len_1, hv_Len_2)

            holeROI.Dispose()
            HOperatorSet.GenCircle(holeROI, hv_RY, hv_RX, hv_Phi) ', hv_Len_1, hv_Len_2)
            Dim TemplatePosition As ImagePositon
            Dim TemplateFileName As String

            TemplateFileName = "BaseTemplate"
            Form2ImageReduce.Dispose()
            HOperatorSet.ReduceDomain(Form2Image, holeROI, Form2ImageReduce)
            ho_Region.Dispose()
            HOperatorSet.Threshold(Form2ImageReduce, ho_Region, New HTuple(Template_MinValue), New HTuple(Template_MaxValue))
            ho_RegionOpening.Dispose()
            HOperatorSet.OpeningCircle(ho_Region, ho_RegionOpening, New HTuple(Template_Opening))
            ho_RegionFillUp.Dispose()
            HOperatorSet.FillUp(ho_RegionOpening, ho_RegionFillUp)
            ho_ConnectedRegions.Dispose()
            HOperatorSet.Connection(ho_RegionFillUp, ho_ConnectedRegions)
            ho_SelectedRegions.Dispose()
            HOperatorSet.SelectShape(ho_ConnectedRegions, ho_SelectedRegions, New HTuple("area"), New HTuple("and"), New HTuple(Template_MinArea), New HTuple(Template_MaxArea))
            HOperatorSet.AreaCenter(ho_SelectedRegions, hv_Area, hv_Row, hv_Column)
            ho_BinImage.Dispose()
            If hv_Area.Length >= 1 Then
                HOperatorSet.RegionToBin(ho_SelectedRegions, ho_BinImage, New HTuple(255), New HTuple(0), New HTuple(2592), New HTuple(1944))
                TemplatePosition = LearnGeoTemplate.LearnTemplate(ho_BinImage, Form2Window, holeROI, Template_MinContrast, 10, 8, _
                                                          Template_Goldenlevels, Template_MinScore, 0.9, TemplateFileName)

                If TemplatePosition.Result = 1 Then
                    ho_Cross.Dispose()
                    HOperatorSet.GenCrossContourXld(ho_Cross, hv_Row, hv_Column, New HTuple(20), _
                        New HTuple(0))
                    HOperatorSet.SetLineWidth(Form2Window, New HTuple(2))
                    HOperatorSet.DispObj(Form2Image, Form2Window)
                    HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
                    HOperatorSet.SetColor(Form2Window, New HTuple("yellow"))
                    HOperatorSet.DispObj(ho_SelectedRegions, Form2Window)
                    '  HOperatorSet.DispObj(ho_SelectedRegions2, Form2Window)
                    HOperatorSet.SetColor(Form2Window, New HTuple("red"))
                    HOperatorSet.WriteRegion(ho_SelectedRegions, New HTuple(AppPath & "\BaseTemplateROI.reg"))
                    holeROI.Dispose()
                    HOperatorSet.ReadRegion(holeROI, New HTuple(AppPath & "\BaseTemplateROI.reg"))
                    HOperatorSet.DispObj(holeROI, Form2Window)
                    HOperatorSet.DispObj(ho_Cross, Form2Window)
                    TextBox112.Text = hv_Area.D
                    TemplateX = TemplatePosition.X
                    WriteParam("Vision", "TemplateX", TemplateX, VisionPamaPath)
                    TemplateY = TemplatePosition.Y
                    WriteParam("Vision", "TemplateY", TemplateY, VisionPamaPath)
                    TemplateAngle = TemplatePosition.Angle
                    WriteParam("Vision", "TemplateAngle", TemplateAngle, VisionPamaPath)

                    ' TextBox41.Text = hv_Area2.D
                Else
                    HOperatorSet.SetLineWidth(Form2Window, New HTuple(2))
                    HOperatorSet.DispObj(Form2Image, Form2Window)
                    HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
                    HOperatorSet.SetColor(Form2Window, New HTuple("yellow"))
                    HOperatorSet.DispObj(ho_SelectedRegions, Form2Window)
                    MsgBox("学习模板失败！")
                End If
            Else
                HOperatorSet.DispObj(Form2Image, Form2Window)
                HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
                MsgBox("寻找模板失败！")
            End If

            holeROI.Dispose()
            Form2ImageReduce.Dispose()
            ho_Region.Dispose()
            ho_RegionOpening.Dispose()
            ho_ConnectedRegions.Dispose()
            ho_SelectedRegions.Dispose()
            ho_BinImage.Dispose()
            ho_Cross.Dispose()
            ho_RegionFillUp.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
            holeROI.Dispose()
            Form2ImageReduce.Dispose()
            ho_Region.Dispose()
            ho_RegionOpening.Dispose()
            ho_ConnectedRegions.Dispose()
            ho_SelectedRegions.Dispose()
            ho_BinImage.Dispose()
            ho_Cross.Dispose()
            ho_RegionFillUp.Dispose()
        End Try

    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Dim Position As RobotImagePositon
        Dim aaa As RobotPositon
        aaa.U = 0
        aaa.X = 0
        aaa.Y = 0

        Position = LightMovingCamera.GetBase(Form2Image, Form2Window, False, True, aaa) '处理图像，获得位置

        TextBox35.Text = TemplateData_Score

    End Sub

    Private Sub Button30_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button30.Click
        Form1.ShowDialog()
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged

    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged

    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        If Motion_ResetFinish = True Then
            Call Motion_SingleAxisGo_Abs(3, (OffSetDianJiao_Point.Z + DJOffsetZ) / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then

            End If
        End If
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        If Motion_Out_DianQG = True Then
            adt8940a1_write_bit(0, 4, 0)
        Else
            adt8940a1_write_bit(0, 4, 1)
        End If
    End Sub

    'Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
    '    If Motion_Out_DianJiao = True Then
    '        adt8940a1_write_bit(0, 5, 0)
    '    Else
    '        adt8940a1_write_bit(0, 5, 1)
    '    End If
    'End Sub

    Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button12.Click
        If Motion_Out_DownGY = True Then
            adt8940a1_write_bit(0, 0, 0)
        Else
            adt8940a1_write_bit(0, 0, 1)
        End If
    End Sub

    Private Sub Button27_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button27.Click
        If Motion_ResetFinish = True Then
            SetBit(False, 3)
            SetBit(False, 4)
            Call Motion_SingleAxisGo_Abs(3, 50 / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then
                Call Motion_XYGo_Abs(TakePhoto(ComboBox10.SelectedIndex, ComboBox9.SelectedIndex).X / X_PlsToWld, TakePhoto(ComboBox10.SelectedIndex, ComboBox9.SelectedIndex).Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(4, TakePhoto(ComboBox10.SelectedIndex, ComboBox9.SelectedIndex).R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(4)
                Call Wait_XYGo_AbsFinish()
                Call Motion_SingleAxisGo_Abs(3, TakePhoto(ComboBox10.SelectedIndex, ComboBox9.SelectedIndex).Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(3)
            End If
        End If
    End Sub

    Private Sub Button4_Click_3(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim str As String
        str = MessageBox.Show("确定保存当前工具吗 ？", "提示 ", MessageBoxButtons.YesNo)
        If str = DialogResult.Yes Then
            If ComboBox5.SelectedIndex >= 0 Then
                Select Case ComboBox5.SelectedIndex
                    Case 0
                        Tool_1_OffsetX = Val(TextBox123.Text)
                        Tool_1_OffsetY = Val(TextBox122.Text)
                        WriteParam("Motion", "Tool_1_X", Val(TextBox123.Text), MotionPamaPath)
                        WriteParam("Motion", "Tool_1_Y", Val(TextBox122.Text), MotionPamaPath)
                    Case 1
                        Tool_2_OffsetX = Val(TextBox123.Text)
                        Tool_2_OffsetY = Val(TextBox122.Text)
                        WriteParam("Motion", "Tool_2_X", Val(TextBox123.Text), MotionPamaPath)
                        WriteParam("Motion", "Tool_2_Y", Val(TextBox122.Text), MotionPamaPath)
                    Case 2
                        Tool_3_OffsetX = Val(TextBox123.Text)
                        Tool_3_OffsetY = Val(TextBox122.Text)
                        WriteParam("Motion", "Tool_3_X", Val(TextBox123.Text), MotionPamaPath)
                        WriteParam("Motion", "Tool_3_Y", Val(TextBox122.Text), MotionPamaPath)
                        'Case 3
                        '    Tool_4_OffsetX = Val(TextBox123.Text)
                        '    Tool_4_OffsetY = Val(TextBox122.Text)
                        '    WriteParam("Motion", "Tool_4_X", Val(TextBox123.Text), MotionPamaPath)
                        '    WriteParam("Motion", "Tool_4_Y", Val(TextBox122.Text), MotionPamaPath)
                End Select

            Else
                MsgBox("未选择工具号")
            End If
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged

    End Sub

    Private Sub GroupBox8_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button65_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button65.Click
        Button_MinValue = Val(TextBox137.Text)
        WriteParam("Vision_2", "Button_MinValue", Button_MinValue, VisionPamaPath)
        Button_MaxValue = Val(TextBox136.Text)
        WriteParam("Vision_2", "Button_MaxValue", Button_MaxValue, VisionPamaPath)
        Button_Opening = Val(TextBox141.Text)
        WriteParam("Vision_2", "Button_Opening", Button_Opening, VisionPamaPath)
        Button_MinArea = Val(TextBox140.Text)
        WriteParam("Vision_2", "Button_MinArea", Button_MinArea, VisionPamaPath)
        Button_MaxArea = Val(TextBox138.Text)
        WriteParam("Vision_2", "Button_MaxArea", Button_MaxArea, VisionPamaPath)
        Button_MinCircularity = Val(TextBox146.Text)
        WriteParam("Vision_2", "Button_MinCircularity", Button_MinCircularity, VisionPamaPath)
        Button_MinR = Val(TextBox144.Text)
        WriteParam("Vision_2", "Button_MinR", Button_MinR, VisionPamaPath)
        Button_MaxR = Val(TextBox142.Text)
        WriteParam("Vision_2", "Button_MaxR", Button_MaxR, VisionPamaPath)
        Vision_ExTime2 = Val(TextBox28.Text)
        WriteParam("Vision_2", "Vision_ExTime2", Vision_ExTime2, VisionPamaPath)

        Button_HaveMinValue = TextBox32.Text
        Button_HaveMaxValue = TextBox31.Text
        Button_HaveMinArea = TextBox116.Text
        Button_HaveMaxArea = TextBox33.Text
        WriteParam("Vision_2", "Button_HaveMinValue", Button_HaveMinValue, VisionPamaPath)
        WriteParam("Vision_2", "Button_HaveMaxValue", Button_HaveMaxValue, VisionPamaPath)
        WriteParam("Vision_2", "Button_HaveMinArea", Button_HaveMinArea, VisionPamaPath)
        WriteParam("Vision_2", "Button_HaveMaxArea", Button_HaveMaxArea, VisionPamaPath)

    End Sub

    Private Sub Button66_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button66.Click
        Button_MinScore = Val(TextBox150.Text)
        WriteParam("Vision_3", "Button_MinScore", Button_MinScore, VisionPamaPath)
        Button_Goldenlevels = Val(TextBox149.Text)
        WriteParam("Vision_3", "Button_Goldenlevels", Button_Goldenlevels, VisionPamaPath)
        Button_MinContrast = Val(TextBox148.Text)
        WriteParam("Vision_3", "Button_MinContrast", Button_MinContrast, VisionPamaPath)
        Down_Vision_ExpTime = Val(TextBox29.Text)
        WriteParam("Vision_3", "Down_Vision_ExpTime", Down_Vision_ExpTime, VisionPamaPath)
    End Sub

    Private Sub Button59_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button59.Click
        Dim ImageName As String
        Dim ho_Region As HObject = Nothing, ho_Open As HObject = Nothing, ho_Fillup As HObject = Nothing, ho_Connection As HObject = Nothing
        Dim ho_SelectShape As HObject = Nothing, ho_Circularity As HObject = Nothing, ho_Contours As HObject = Nothing
        Dim ho_Circle As HObject = Nothing, ho_Cross As HObject = Nothing, holeROI As HObject = Nothing, Form2ImageReduce As HObject = Nothing

        Dim hv_Circularity As HTuple = Nothing
        Dim hv_CircleRow As HTuple = Nothing, hv_CircleColumn As HTuple = Nothing, hv_CircleR As HTuple = Nothing, hv_StartPhi As HTuple = Nothing, hv_EndPhi As HTuple = Nothing, hv_PointOrder As HTuple = Nothing
        Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_CenterArea As HTuple = Nothing
        ImageName = "MovingButtonDWROI.reg"
        If DrawRaRECTROI(ImageName) Then
            HOperatorSet.GenEmptyObj(ho_Region)
            HOperatorSet.GenEmptyObj(ho_Open)
            HOperatorSet.GenEmptyObj(ho_Fillup)
            HOperatorSet.GenEmptyObj(ho_Connection)
            HOperatorSet.GenEmptyObj(ho_SelectShape)
            HOperatorSet.GenEmptyObj(ho_Circularity)
            HOperatorSet.GenEmptyObj(ho_Contours)
            HOperatorSet.GenEmptyObj(ho_Circle)
            HOperatorSet.GenEmptyObj(ho_Cross)
            HOperatorSet.GenEmptyObj(holeROI)
            HOperatorSet.GenEmptyObj(Form2ImageReduce)


            holeROI.Dispose()
            HOperatorSet.ReadRegion(holeROI, New HTuple(AppPath & "\MovingButtonDWROI.reg"))
            Form2ImageReduce.Dispose()
            HOperatorSet.ReduceDomain(Form2Image, holeROI, Form2ImageReduce)
            ho_Region.Dispose()
            HOperatorSet.Threshold(Form2ImageReduce, ho_Region, New HTuple(Button_MinValue), New HTuple(Button_MaxValue))
            ho_Open.Dispose()
            HOperatorSet.OpeningCircle(ho_Region, ho_Open, New HTuple(3.5))
            ho_Connection.Dispose()
            HOperatorSet.Connection(ho_Open, ho_Connection)
            ho_Fillup.Dispose()
            HOperatorSet.FillUp(ho_Connection, ho_Fillup)
            ho_SelectShape.Dispose()
            HOperatorSet.SelectShape(ho_Fillup, ho_SelectShape, New HTuple("area"), New HTuple("and"), New HTuple(Button_MinArea), New HTuple(Button_MaxArea))
            ho_Circularity.Dispose()
            HOperatorSet.SelectShape(ho_SelectShape, ho_Circularity, New HTuple("circularity"), New HTuple("and"), New HTuple(Button_MinCircularity), New HTuple(1))
            HOperatorSet.Circularity(ho_Circularity, hv_Circularity)
            HOperatorSet.AreaCenter(ho_Circularity, hv_CenterArea, hv_CenterY, hv_CenterX)
            If hv_Circularity.Length = 1 Then
                ho_Contours.Dispose()
                HOperatorSet.GenContourRegionXld(ho_Circularity, ho_Contours, New HTuple("border"))
                HOperatorSet.FitCircleContourXld(ho_Contours, New HTuple("geotukey"), New HTuple(-1), _
                    New HTuple(0), New HTuple(0), New HTuple(3), New HTuple(1), hv_CircleRow, _
                    hv_CircleColumn, hv_CircleR, hv_StartPhi, hv_EndPhi, hv_PointOrder)
                If hv_CircleR.Length > 0 And hv_CircleR.Item(0).D >= Button_MinR And hv_CircleR.Item(0).D <= Button_MaxR Then
                    ho_Circle.Dispose()
                    HOperatorSet.GenCircle(ho_Circle, hv_CircleRow.Item(0).D, hv_CircleColumn.Item(0).D, hv_CircleR.Item(0).D)
                    ho_Cross.Dispose()
                    HOperatorSet.GenCrossContourXld(ho_Cross, hv_CircleRow.Item(0).D, hv_CircleColumn.Item(0).D, New HTuple(20), New HTuple(0))
                    HOperatorSet.DispObj(Form2Image, Form2Window)
                    HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
                    HOperatorSet.SetColor(Form2Window, New HTuple("green"))
                    HOperatorSet.DispObj(ho_Circularity, Form2Window)
                    HOperatorSet.SetColor(Form2Window, New HTuple("red"))
                    HOperatorSet.DispObj(ho_Circle, Form2Window)
                    HOperatorSet.DispObj(ho_Cross, Form2Window)
                Else
                    HOperatorSet.DispObj(Form2Image, Form2Window)
                    HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
                    HOperatorSet.SetColor(Form2Window, New HTuple("green"))
                    HOperatorSet.DispObj(ho_Circularity, Form2Window)
                    MsgBox("中心圆寻找失败！")
                End If
                TextBox145.Text = Round(hv_Circularity.D, 3)
                TextBox143.Text = Round(hv_CircleR.Item(0).D, 3)

                TextBox139.Text = Round(hv_CenterArea.D, 3)
            Else
                HOperatorSet.DispObj(Form2Image, Form2Window)
                MsgBox("喇叭中心寻找失败！")
            End If
            ho_Region.Dispose()
            ho_Open.Dispose()
            ho_Fillup.Dispose()
            ho_Connection.Dispose()
            ho_SelectShape.Dispose()
            ho_Circularity.Dispose()
            ho_Contours.Dispose()
            ho_Circle.Dispose()
            ho_Cross.Dispose()
            holeROI.Dispose()
            Form2ImageReduce.Dispose()
        Else
            MsgBox("画取ROI失败")
        End If
    End Sub

    Private Sub Button58_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button58.Click
        Dim ImageName As String


        ImageName = "DownButonDWROI.reg"
        If DrawCircleROI(ImageName) Then

        Else
            MsgBox("画取ROI失败")
        End If
    End Sub

    Private Sub Button64_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button64.Click
        'Dim holeROI As HObject = Nothing, Form2ImageReduce As HObject = Nothing, ho_ConnectedRegions As HObject = Nothing
        'Dim ho_Region As HObject = Nothing, ho_RegionOpening As HObject = Nothing, ho_RegionFillUp As HObject = Nothing
        'Dim ho_SelectedRegions As HObject = Nothing, ho_BinImage As HObject = Nothing, ho_Cross As HObject = Nothing

        'Dim hv_RX As HTuple = Nothing, hv_RY As HTuple = Nothing, hv_Phi As HTuple = Nothing, hv_Len_1 As HTuple = Nothing, hv_Len_2 As HTuple = Nothing
        'Dim hv_Area As HTuple = Nothing, hv_Row As HTuple = Nothing, hv_Column As HTuple = Nothing
        'Try
        '    HOperatorSet.GenEmptyObj(holeROI)
        '    HOperatorSet.GenEmptyObj(Form2ImageReduce)
        '    HOperatorSet.GenEmptyObj(ho_Region)
        '    HOperatorSet.GenEmptyObj(ho_RegionOpening)
        '    HOperatorSet.GenEmptyObj(ho_ConnectedRegions)
        '    HOperatorSet.GenEmptyObj(ho_SelectedRegions)
        '    HOperatorSet.GenEmptyObj(ho_BinImage)
        '    HOperatorSet.GenEmptyObj(ho_Cross)
        '    HOperatorSet.GenEmptyObj(ho_RegionFillUp)

        '    HOperatorSet.SetColor(Form2Window, New HTuple("red"))
        '    HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
        '    HOperatorSet.DrawCircle(Form2Window, hv_RY, hv_RX, hv_Phi) ', hv_Len_1, hv_Len_2)

        '    holeROI.Dispose()
        '    HOperatorSet.GenCircle(holeROI, hv_RY, hv_RX, hv_Phi) ', hv_Len_1, hv_Len_2)
        '    Dim TemplatePosition As ImagePositon
        '    Dim TemplateFileName As String

        '    TemplateFileName = "DownButtonTemplate"
        '    Form2ImageReduce.Dispose()
        '    HOperatorSet.ReduceDomain(Form2Image, holeROI, Form2ImageReduce)
        '    ho_Region.Dispose()
        '    HOperatorSet.Threshold(Form2ImageReduce, ho_Region, New HTuple(Val(TextBox116.Text)), New HTuple(Val(TextBox117.Text)))
        '    ho_RegionOpening.Dispose()
        '    HOperatorSet.OpeningCircle(ho_Region, ho_RegionOpening, New HTuple(Val(TextBox34.Text)))
        '    ho_RegionFillUp.Dispose()
        '    HOperatorSet.FillUp(ho_RegionOpening, ho_RegionFillUp)
        '    ho_ConnectedRegions.Dispose()
        '    HOperatorSet.Connection(ho_RegionFillUp, ho_ConnectedRegions)
        '    ho_SelectedRegions.Dispose()
        '    HOperatorSet.SelectShape(ho_ConnectedRegions, ho_SelectedRegions, New HTuple("area"), New HTuple("and"), New HTuple(Val(TextBox31.Text)), New HTuple(TextBox33.Text))
        '    HOperatorSet.AreaCenter(ho_SelectedRegions, hv_Area, hv_Row, hv_Column)
        '    ho_BinImage.Dispose()
        '    If hv_Area.Length >= 1 Then
        '        HOperatorSet.RegionToBin(ho_SelectedRegions, ho_BinImage, New HTuple(255), New HTuple(0), New HTuple(2448), New HTuple(2050))
        '        TemplatePosition = LearnGeoTemplate.LearnTemplate(ho_BinImage, Form2Window, holeROI, Button_MinContrast, 10, 8, _
        '                                                  Button_Goldenlevels, Button_MinScore, 0.9, TemplateFileName)

        '        If TemplatePosition.Result = 1 Then
        '            ho_Cross.Dispose()
        '            HOperatorSet.GenCrossContourXld(ho_Cross, hv_Row, hv_Column, New HTuple(20), _
        '                New HTuple(0))
        '            HOperatorSet.SetLineWidth(Form2Window, New HTuple(2))
        '            HOperatorSet.DispObj(Form2Image, Form2Window)
        '            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
        '            HOperatorSet.SetColor(Form2Window, New HTuple("yellow"))
        '            HOperatorSet.DispObj(ho_SelectedRegions, Form2Window)
        '            '  HOperatorSet.DispObj(ho_SelectedRegions2, Form2Window)
        '            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
        '            HOperatorSet.WriteRegion(ho_SelectedRegions, New HTuple(AppPath & "\DownButtonTemplateROI.reg"))
        '            holeROI.Dispose()
        '            HOperatorSet.ReadRegion(holeROI, New HTuple(AppPath & "\DownButtonTemplateROI.reg"))
        '            HOperatorSet.DispObj(holeROI, Form2Window)
        '            HOperatorSet.DispObj(ho_Cross, Form2Window)
        '            TextBox32.Text = hv_Area.D
        '            Button_TemplateX = TemplatePosition.X
        '            WriteParam("Vision_3", "Button_TemplateX", Button_TemplateX, VisionPamaPath)
        '            Button_TemplateY = TemplatePosition.Y
        '            WriteParam("Vision_3", "Button_TemplateY", Button_TemplateY, VisionPamaPath)
        '            Button_TemplateAngle = TemplatePosition.Angle
        '            WriteParam("Vision_3", "Button_TemplateAngle", Button_TemplateAngle, VisionPamaPath)

        '            ' TextBox41.Text = hv_Area2.D
        '        Else
        '            HOperatorSet.SetLineWidth(Form2Window, New HTuple(2))
        '            HOperatorSet.DispObj(Form2Image, Form2Window)
        '            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
        '            HOperatorSet.SetColor(Form2Window, New HTuple("yellow"))
        '            HOperatorSet.DispObj(ho_SelectedRegions, Form2Window)
        '            MsgBox("学习模板失败！")
        '        End If
        '    Else
        '        HOperatorSet.DispObj(Form2Image, Form2Window)
        '        HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
        '        MsgBox("寻找模板失败！")
        '    End If

        '    holeROI.Dispose()
        '    Form2ImageReduce.Dispose()
        '    ho_Region.Dispose()
        '    ho_RegionOpening.Dispose()
        '    ho_ConnectedRegions.Dispose()
        '    ho_SelectedRegions.Dispose()
        '    ho_BinImage.Dispose()
        '    ho_Cross.Dispose()
        '    ho_RegionFillUp.Dispose()
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        '    holeROI.Dispose()
        '    Form2ImageReduce.Dispose()
        '    ho_Region.Dispose()
        '    ho_RegionOpening.Dispose()
        '    ho_ConnectedRegions.Dispose()
        '    ho_SelectedRegions.Dispose()
        '    ho_BinImage.Dispose()
        '    ho_Cross.Dispose()
        '    ho_RegionFillUp.Dispose()
        'End Try





        Dim hv_CenterX As HTuple = Nothing, hv_CenterY As HTuple = Nothing, hv_Len1 As HTuple = Nothing, hv_Len2 As HTuple = Nothing, hv_Phi As HTuple = Nothing
        Dim holeROI1 As HObject = Nothing
        Try
            HOperatorSet.GenEmptyObj(holeROI1)
            HOperatorSet.SetColor(Form2Window, New HTuple("red"))
            HOperatorSet.SetDraw(Form2Window, New HTuple("margin"))
            HOperatorSet.DrawCircle(Form2Window, hv_CenterY, hv_CenterX, hv_Phi)
            holeROI1.Dispose()
            HOperatorSet.GenCircle(holeROI1, hv_CenterY, hv_CenterX, hv_Phi)
            Dim TemplatePosition As ImagePositon
            Dim TemplateFileName As String

            TemplateFileName = "DownButtonTemplate"


            TemplatePosition = LearnGeoTemplate.LearnTemplate(Form2Image, Form2Window, holeROI1, Button_MinContrast, 10, 8, _
                                                          Button_Goldenlevels, Button_MinScore, 0.9, TemplateFileName)
            If TemplatePosition.Result = 1 Then

                Button_TemplateX = TemplatePosition.X
                WriteParam("Vision_3", "Button_TemplateX", Button_TemplateX, VisionPamaPath)
                Button_TemplateY = TemplatePosition.Y
                WriteParam("Vision_3", "Button_TemplateY", Button_TemplateY, VisionPamaPath)
                Button_TemplateAngle = TemplatePosition.Angle
                WriteParam("Vision_3", "Button_TemplateAngle", Button_TemplateAngle, VisionPamaPath)
            Else
                MsgBox("学习模板失败！")
            End If
        Catch ex As Exception
            MsgBox("学习模板出错！")
        End Try
    End Sub

    Private Sub Button28_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button28.Click
        Dim Position As RobotImagePositon
        Dim aaa As RobotPositon
        aaa.U = 0
        aaa.X = 0
        aaa.Y = 0

        Position = LightMovingCamera.GetMovingButton(Form2Image, Form2Window, False, True, aaa) '处理图像，获得位置

        TextBox145.Text = ButtonData_Circularity
        TextBox143.Text = ButtonData_R
        TextBox34.Text = ButtonData_HaveArea
    End Sub

    Private Sub Button57_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button57.Click
        Dim Position As RobotImagePositon
        Dim aaa As RobotPositon
        aaa.U = 0
        aaa.X = 0
        aaa.Y = 0

        Position = LightMovingCamera.GetDownButton(Form2Image, Form2Window, False, False, aaa) '处理图像，获得位置

        TextBox147.Text = ButtonData_Score
    End Sub

    Private Sub Button60_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button60.Click
        Dim ImageName As String
        ImageName = "移动按键基准图像"
        If OpenBaseImage(ImageName) = True Then

            Button59.Enabled = True
            '  Button64.Enabled = True
            ImageOpen = True
        End If
    End Sub

    Private Sub Button61_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button61.Click
        Dim ImageName As String
        Dim str As String

        str = MessageBox.Show("确认注册基准图像吗 ？", "提示 ", MessageBoxButtons.YesNo)
        If str = DialogResult.Yes Then

            ImageName = "移动按键基准图像"


            If SaveBaseImage(ImageName) = True Then
                Button59.Enabled = True
                ' Button64.Enabled = True

            End If
        Else
            Exit Sub
        End If
    End Sub


    Private Sub Button62_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button62.Click
        Dim ImageName As String
        ImageName = "底部按键基准图像"
        If OpenBaseImage(ImageName) = True Then

            Button58.Enabled = True
            Button64.Enabled = True
            ImageOpen = True
        End If
    End Sub

    Private Sub Button63_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button63.Click
        Dim ImageName As String
        Dim str As String

        str = MessageBox.Show("确认注册基准图像吗 ？", "提示 ", MessageBoxButtons.YesNo)
        If str = DialogResult.Yes Then

            ImageName = "底部按键基准图像"


            If SaveBaseImage(ImageName) = True Then
                Button58.Enabled = True
                Button64.Enabled = True

            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub GroupBox7_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox7.Enter

    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        Dim ImageName As String
        ImageName = "ImageRegion.reg"
        If DrawAnnular(ImageName) Then

        End If
    End Sub

    Private Sub XGOHOME_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles XGOHOME.DoWork
        Motion_XGoHome()
        If Check_XGoHomeStatus() = True Then
            Motion_X_GoHomeFinish = True
        Else
            Motion_X_GoHomeFinish = False
        End If
    End Sub

    Private Sub YGOHOME_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles YGOHOME.DoWork
        Motion_YGoHome()
        If Check_YGoHomeStatus() = True Then
            Motion_Y_GoHomeFinish = True
        Else
            Motion_Y_GoHomeFinish = False
        End If
    End Sub

    Private Sub RGOHOME_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles RGOHOME.DoWork
        Motion_RGoHome()
        If Check_RGoHomeStatus() = True Then
            Motion_R_GoHomeFinish = True
        Else
            Motion_R_GoHomeFinish = False
        End If
    End Sub

    Private Sub EmergyStop_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles EmergyStop.DoWork
        Do
            Motion_EmStop = CBool(adt8940a1_read_bit(0, 15) Xor 1)
            If Motion_EmStop = True Then  '急停中
                For i = 1 To 4
                    adt8940a1_sudden_stop(0, i)
                Next
                Motion_ResetFinish = False
                Motion_AutoRun = False
                MotionPause = False
                Motion_Reseting = False
                PickEmpty = False
                EmptyNumAlam = False
                'LeftButtonPress = False
                'RightButtonPress = False
                adt8940a1_write_bit(0, 6, 0)
            End If
            If Motion_EmStop = False And LastStopStatus = True Then '急停按钮抬起，上升沿，做复位操作

            ElseIf Motion_EmStop = True And LastStopStatus = False Then '急停按钮按下，下降沿 ，自动运行及复位线程后台退出
                AutoRunPause.Set()
                If Motion_AutoRun = True Then
                    AutoRun.CancelAsync()
                End If
                If Motion_Reseting = True Then
                    Reset.CancelAsync()
                End If
            End If
            LastStopStatus = Motion_EmStop
            Thread.Sleep(50)
            Application.DoEvents()
        Loop
    End Sub

    Private Sub Button55_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button55.Click
        PickOffsetX = Val(TextBox117.Text)
        PickOffsetY = Val(TextBox127.Text)
        WriteParam("Motion", "PickOffsetX", PickOffsetX, MotionPamaPath)
        WriteParam("Motion", "PickOffsetY", PickOffsetY, MotionPamaPath)
    End Sub

    Private Sub Button67_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button67.Click
        PutOffsetX = Val(TextBox130.Text)
        PutOffsetY = Val(TextBox129.Text)
        WriteParam("Motion", "PutOffsetX", PutOffsetX, MotionPamaPath)
        WriteParam("Motion", "PutOffsetY", PutOffsetY, MotionPamaPath)
    End Sub

    Private Sub Button68_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button68.Click

        Motion_DianJiaoTime = Val(TextBox134.Text)
        WriteParam("Motion", "Motion_DianJiaoTime", Motion_DianJiaoTime, MotionPamaPath)
        Motion_DianJiaoTime2 = Val(TextBox154.Text)
        WriteParam("Motion", "Motion_DianJiaoTime2", Motion_DianJiaoTime2, MotionPamaPath)
        Motion_DianJiaoPositon2 = Val(TextBox155.Text)
        WriteParam("Motion", "Motion_DianJiaoPositon2", Motion_DianJiaoPositon2, MotionPamaPath)

    End Sub

    Private Sub TabPage5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabPage5.Click

    End Sub

    Private Sub DisplayPallet_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles DisplayPallet.DoWork
        Do
            For i = 0 To 9
                For j = 0 To 8
                    If BasePalletStaus(i, j) = 0 Then
                        BasePalletButton(i, j).BackColor = Color.DimGray
                    ElseIf BasePalletStaus(i, j) = 1 Then
                        BasePalletButton(i, j).BackColor = Color.Lime
                    ElseIf BasePalletStaus(i, j) = 2 Then
                        BasePalletButton(i, j).BackColor = Color.Red
                    End If
                Next
            Next
            For i = 0 To 9
                For j = 0 To 8
                    If ButtonPalletStaus(i, j) = 0 Then
                        ButtonPalletButton(i, j).BackColor = Color.DimGray
                    ElseIf ButtonPalletStaus(i, j) = 1 Then
                        ButtonPalletButton(i, j).BackColor = Color.Lime
                    ElseIf ButtonPalletStaus(i, j) = 2 Then
                        ButtonPalletButton(i, j).BackColor = Color.Red
                    End If
                Next
            Next
            For i = 0 To 9
                BasePalletButton(i, 9).BackColor = Color.DimGray
                ButtonPalletButton(i, 9).BackColor = Color.DimGray
            Next
            Thread.Sleep(1000)
        Loop
    End Sub

    Private Sub Button70_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button70.Click
        ProductAdd = 0
        WriteParam("Motion", "ProductAdd", ProductAdd, MotionPamaPath)
    End Sub

    Private Sub Button72_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button72.Click
        If Motion_Out_DianQG = True Then

            If RadioButton1.Checked = True Then
                If Abs(Val(TextBox1.Text) - DianJiao_Point.X) <= 15 And Abs(Val(TextBox2.Text) - DianJiao_Point.Y) <= 15 And Abs(Val(TextBox3.Text) - DianJiao_Point.Z) <= 15 Then
                    WriteParam("OffSetDianJiao_Point", "X", Val(TextBox1.Text), PointsPath)
                    WriteParam("OffSetDianJiao_Point", "Y", Val(TextBox2.Text), PointsPath)
                    WriteParam("OffSetDianJiao_Point", "Z", Val(TextBox3.Text), PointsPath)
                    WriteParam("OffSetDianJiao_Point", "R", Val(TextBox4.Text), PointsPath)
                    WriteParam("OffSetDianJiao_Point", "Tool", ComboBox2.SelectedIndex, PointsPath)
                    OffSetDianJiao_Point.X = Val(TextBox1.Text)
                    OffSetDianJiao_Point.Y = Val(TextBox2.Text)
                    OffSetDianJiao_Point.Z = Val(TextBox3.Text)
                    OffSetDianJiao_Point.R = Val(TextBox4.Text)
                    OffSetDianJiao_Point.Tool = ComboBox2.SelectedIndex
                    DJOffsetX2 = OffSetDianJiao_Point.X - DianJiao_Point.X
                    DJOffsetY2 = OffSetDianJiao_Point.Y - DianJiao_Point.Y
                    DJOffsetZ2 = OffSetDianJiao_Point.Z - DianJiao_Point.Z
                Else
                    MsgBox("当前位置不能设置为对针点，请步进针筒到第一个底座位置设置对针点！")
                End If
            Else
                MsgBox("请切换到世界坐标模式，再设置对针点")
            End If
        Else
            MsgBox("点胶气缸未开，请先打开点胶气缸，再确认位置！")
        End If
    End Sub

    Private Sub Button71_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button71.Click
        If Motion_ResetFinish = True Then
            adt8940a1_write_bit(0, 4, 0)
            Call Motion_SingleAxisGo_Abs(3, Wait_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
            If Wait_SingAxisG0_AbsFinish(3) = True Then
                Call Motion_XYGo_Abs(OffSetDianJiao_Point.X / X_PlsToWld, OffSetDianJiao_Point.Y / Y_PlsToWld, Motion_XY_RunSpeed, Motion_XY_RunAccTime)
                Call Motion_SingleAxisGo_Abs(4, OffSetDianJiao_Point.R / R_PlsToWld, Motion_R_RunSpeed, Motion_R_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(4)
                Call Wait_XYGo_AbsFinish()
                Call Motion_SingleAxisGo_Abs(3, OffSetDianJiao_Point.Z / Z_PlsToWld, Motion_Z_RunSpeed, Motion_Z_RunAccTime)
                Call Wait_SingAxisG0_AbsFinish(3)
                adt8940a1_write_bit(0, 4, 1)
            End If
        End If
    End Sub

    Private Sub Button69_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button69.Click

    End Sub
End Class