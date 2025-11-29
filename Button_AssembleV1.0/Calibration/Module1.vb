Imports HalconDotNet
Module Module1
    Public R1Down_Image As HObject = Nothing, R2Down_Image As HObject = Nothing '图像句柄
    Public R1Down_Window As HTuple = Nothing   '窗体句柄
    Public R1DownCameraOpen As Boolean, R2DownCameraOpen As Boolean
    Public R1Down_AcqHandle As HTuple = Nothing, R2Down_AcqHandle As HTuple = Nothing '相机采集图像句柄
    Public Form2Image As HObject = Nothing
    Public Form2Window As HTuple = Nothing

    Public ProgramProgress As Integer = 0
    Public R1CameraOpen As Boolean, R2CameraOpen As Boolean

    Public hv_Width As HTuple = Nothing, hv_Height As HTuple = Nothing '图像长、宽尺寸变量
    ' Local control variables 
    Public CheckROI As HObject = Nothing '检测区域句柄
    ' Initialize local and output iconic variables 
    Public Zoom_imgwidth, Zoom_imgheight As Integer
    Public mposition_row, mposition_col As Integer
    Public zoom_beginRow, zoom_beginCol As Integer
    Public AppPath As String '程序根路径
    Public ParamfileName As String '参数路径 
    Public PointsPath As String
    Public RobotPamaFile As String
    Public MotionPamaPath As String
    Public VisionPamaPath As String
    Public Password As String 'password
    Public MovingButtonNGImageTemp As String, DownButtonNGImageTemp As String, BaseNGImageTemp As String
    Public Product As Integer
    Public IsDebug As Integer
    Public CameraExptime As Long
    Public VisionReady As Boolean
    Public CameraName As String, CameraName_2 As String
    '  Public HaveCorrect As Boolean = False
    Public AdministratorPassword As String, GuestPassword As String, TechPassword As String
    Public BaseCross As HObject = Nothing
    Public DisplayBase As Boolean = False

    '底座视觉参数
    Public ButtonAngleOffset As Double ', RightAngleOffset As Double
    Public Vision_ExpTime As Long, Vision_ExTime2 As Long, Down_Vision_ExpTime As Long

    Public Template_MinValue As Integer, Template_MaxValue As Integer
    Public Template_Opening As Double
    Public Template_MinArea As Long, Template_MaxArea As Long
    Public Template_MinScore As Double, Template_MinContrast As Integer, Template_Goldenlevels As Integer
    Public TemplateX As Double, TemplateY As Double, TemplateAngle As Double
    Public TemplateData_Score As Double

    '移动按键参数
    Public Button_MinValue As Integer, Button_MaxValue As Integer
    Public Button_Opening As Double, Button_MinCircularity As Double
    Public Button_MinArea As Long, Button_MaxArea As Long
    Public Button_MinR As Integer, Button_MaxR As Integer
    Public ButtonData_Circularity As Double, ButtonData_Area As Long
    Public ButtonData_R As Integer, ButtonData_HaveArea As Long
    Public Button_HaveMinValue As Integer, Button_HaveMaxValue As Integer
    Public Button_HaveMinArea As Long, Button_HaveMaxArea As Long


    '底部按键参数
    Public Button_MinScore As Double, Button_Goldenlevels As Integer, Button_MinContrast As Integer
    Public Button_TemplateX As Double, Button_TemplateY As Double, Button_TemplateAngle As Double
    Public ButtonData_Score




    Public R1HandEyePama As Hand_Eye_CalibrationPama



    ''图像标定参数
    'Public MinEdgeValue As Integer, MaxEdgeValue As Integer, MinEdgeDistance As Integer, MaxEdgeDistance As Integer, ClassifyValue As Double
    'Public FilterSize As Integer, UnionMaxDistance As Integer
    'Public CalibrationSccess As Boolean = False
    '二值找圆参数
    'Public Erzhi_MinValue As Integer, Erzhi_MaxValue As Integer, Erzhi_MinArea As Long, Erzhi_MaxArea As Long, Erzhi_MinR As Integer, Erzhi_MaxR As Integer, Erzhi_Fit As Boolean
    'Public Erzhi_MinCircularity As Double, Erzhi_FillUp As Boolean
    'Public Erzhi_DataArea As Long, Erzhi_DataCircularity As Double, Erzhi_DataR As Double
    'spoke找圆
    Public Spoke_Contrast As Integer, Spoke_Polarity As Integer, Spoke_Dir As Integer, Spoke_Size As Integer, Spoke_ROIWidth As Integer
    Public Spoke_GaussSigma As Double
    ''Blob分析
    'Public Blob_MinValue As Integer, Blob_MaxValue As Integer, Blob_IsOpen As Boolean, Blob_Opening As Double, Blob_IsFillUp As Boolean
    'Public Blob_MinArea As Long, Blob_MaxArea As Long, Blob_IsRoundness As Boolean, Blob_Roundness As Double, Blob_IsRECT As Boolean, Blob_Rectangularity As Double
    'Public Blob_DataArea As Long, Blob_DataCircularity As Double, Blob_DataRectangularity As Double
    ''Template
    'Public Template_MinScore As Double, Template_GoldenLevels As Integer, Template_Contrast As Integer, Template_Num As Integer, Template_IsNcc As Boolean

    '  Public RobotTransX(9) As Double, RobotTransY(9) As Double, RobotMaxOffsetX As Double, RobotMaxOffsetY As Double, RobotAvgOffsetX As Double, RobotAvgOffsetY As Double

    '运动控制卡参数
    Public Tool_1_OffsetX As Double, Tool_1_OffsetY As Double
    Public Tool_2_OffsetX As Double, Tool_2_OffsetY As Double
    Public Tool_3_OffsetX As Double, Tool_3_OffsetY As Double
    Public Tool_4_OffsetX As Double, Tool_4_OffsetY As Double

    Public X_PlsToWld As Double, Y_PlsToWld As Double, Z_PlsToWld As Double, R_PlsToWld As Double
    Public Motion_HomeLowSpeed As Long, Motion_HomeHighSpeed As Long
    Public Motion_XY_RunSpeed As Long, Motion_Z_RunSpeed As Long, Motion_R_RunSpeed As Long
    Public Motion_XY_RunAccTime As Integer, Motion_Z_RunAccTime As Integer, Motion_R_RunAccTime As Long
    Public Motion_PickTimeDelay As Double, Motion_PutTimeDelay As Double
    Public Motion_DianJiaoTime As Double, Motion_AfterDianJiaoTime As Double
    Public Motion_DianJiaoTime2 As Double, Motion_DianJiaoPositon2 As Double
    Public Motion_EmStop As Boolean, Motion_ResetFinish As Boolean

    Public Motion_X_GoingHome As Boolean, Motion_X_GoHomeFinish As Boolean
    Public Motion_Y_GoingHome As Boolean, Motion_Y_GoHomeFinish As Boolean
    Public Motion_Z_GoingHome As Boolean, Motion_Z_GoHomeFinish As Boolean
    Public Motion_R_GoingHome As Boolean, Motion_R_GoHomeFinish As Boolean

    Public XLimt_Na As Boolean, XLimt_Po As Boolean, X_Stop0 As Boolean
    Public YLimt_Na As Boolean, YLimt_Po As Boolean, Y_Stop0 As Boolean
    Public ZLimt_Na As Boolean, ZLimt_Po As Boolean, Z_Stop0 As Boolean
    Public R_Stop0 As Boolean

    Public ButtonQG_Yuan As Boolean, ButtonQG_Dong As Boolean, ZK_GY As Boolean, Motion_ioReset As Boolean
    Public DianQG_Yuan As Boolean, DianQG_Dong As Boolean, Manual_DianJiao As Boolean = False
    Public RunButton As Boolean ', LeftStartButton As Boolean, RightStartButton As Boolean
    Public Motion_Out_UpGY As Boolean, Motion_Out_ButtonQG As Boolean, Motion_Out_ZK As Boolean
    Public Motion_Out_DownGY As Boolean, Motion_Out_DianQG As Boolean, Motion_Out_DianJiao As Boolean

    Public Wait_Point As RobotPoint, DownCameraTakePhoto As RobotPoint
    Public Pick_Point As RobotPoint, Put_Point As RobotPoint, DianJiao_Point As RobotPoint, OffSetDianJiao_Point As RobotPoint
    Public TakePhoto_1 As RobotPoint, TakePhoto_2 As RobotPoint, TakePhoto_3 As RobotPoint, TakePhoto_4 As RobotPoint
    Public TakePhoto(9, 8) As RobotPoint, TakePhoto2(9, 8) As RobotPoint
    Public Motion_AutoRun As Boolean = False, MotionPause As Boolean = False, MotionStop As Boolean = True
    Public Motion_Reseting As Boolean
    Public LastStopStatus As Boolean, LastRunStatus As Boolean
    ' Public LeftButtonPress As Boolean = False, RightButtonPress As Boolean = False
    'Public LeftColumNum As Integer = 0, LeftRowNum As Integer = 0, RightColumNum As Integer = 0, RightRowNum As Integer = 0
    'Public HornPickEmpty As Boolean = False, ZK_Alam As Boolean, QG_DongAlam As Boolean, QG_YuanAlam As Boolean
    Public ZK_Alam As Boolean, ButtonQG_DongAlam As Boolean, ButtonQG_YuanAlam As Boolean, DianQG_DongAlam As Boolean, DianQG_YuanAlam As Boolean
    Public ButtonColumNum As Integer, ButtonRowNum As Integer, BaseColumNum As Integer, BaseRowNum As Integer, PickEmpty As Boolean
    Public ProductAdd As Long, CycleTime As Double
    Public PickOffsetX As Double, PickOffsetY As Double, PutOffsetX As Double, PutOffsetY As Double, DJOffsetX As Double, DJOffsetY As Double, DJOffsetZ As Double
    Public DJOffsetX2 As Double, DJOffsetY2 As Double, DJOffsetZ2 As Double
    Public EmptyNum As Integer, EmptyNumAlam As Boolean
    Public ButtonPalletStaus(9, 9) As Integer, BasePalletStaus(9, 9) As Integer
    Public CameraLost As Boolean


    Public Structure ImagePositon
        Public Result As Integer
        Public X As String
        Public Y As String
        Public Angle As String
    End Structure
    Public Structure RobotImagePositon
        Public Result As Integer
        Public X As String
        Public Y As String
        Public RobotX As String
        Public RobotY As String
        Public Angle As String
    End Structure
    Public Structure CenterPiexl
        Public X As Double
        Public Y As Double
    End Structure
    Public Structure RobotPoint
        Public Tool As Integer
        Public X As Double
        Public Y As Double
        Public Z As Double
        Public R As Double
    End Structure
End Module
