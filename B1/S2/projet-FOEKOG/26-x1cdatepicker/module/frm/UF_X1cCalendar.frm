VERSION 5.00
Begin {C62A69F0-16DC-11CE-9E98-00AA00574A4F} UF_X1cCalendar 
   Caption         =   "X1cCalendar"
   ClientHeight    =   480
   ClientLeft      =   45
   ClientTop       =   375
   ClientWidth     =   1800
   OleObjectBlob   =   "UF_X1cCalendar.frx":0000
   StartUpPosition =   1  'CenterOwner
End
Attribute VB_Name = "UF_X1cCalendar"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False



'00.00-UF_X1cCalendar (XlOneClick: inspiré de nombreux développeurs G.Charrault)
Option Explicit
Private Declare PtrSafe Function CreateWindowEx Lib "user32" Alias "CreateWindowExA" (ByVal dwExStyle As Long, ByVal lpClassName As String _
    , ByVal lpWindowName As String, ByVal dwStyle As Long, ByVal X As Long _
    , ByVal y As Long, ByVal nWidth As Long, ByVal nHeight As Long _
    , ByVal hwndParent As Long, ByVal hMenu As Long, ByVal hInstance As Long _
    , lpParam As Any) As Long
Private Declare PtrSafe Function FindWindow Lib "user32" Alias "FindWindowA" _
     (ByVal lpClassName As String, ByVal lpWindowName As String) As Long
Private Declare PtrSafe Function DestroyWindow Lib "user32" (ByVal hWnd As Long) As Long
Private Declare PtrSafe Function SendMessage Lib "user32" Alias "SendMessageA" _
      (ByVal hWnd As Long, ByVal wMsg As Long, ByVal wParam As Long _
      , lParam As Any) As Long
Private Declare PtrSafe Function SetParent Lib "user32" (ByVal hWndChild As Long, ByVal hWndNewParent As Long) As Long
Private Declare PtrSafe Function GetSystemMetrics Lib "user32" (ByVal nIndex As Long) As Long
Private Type SYSTEMTIME
    wYear As Integer
    wMonth As Integer
    wDayOfWeek As Integer
    wDay As Integer
    wHour As Integer
    wMinute As Integer
    wSecond As Integer
    wMilliseconds As Integer
End Type
Private dtHwnd As Long
Dim meHwnd As Long, h&
Dim WidthCalendar As Integer
Dim HeightCalendar As Integer
Dim HeightForm As Integer
Dim WidthForm As Integer
Dim ButtonTop As Integer
Dim ButtonLeft As Integer
Dim ButtonHeight As Integer
Dim ButtonWidth As Integer
Dim HeightTittleBar As Integer

Private Sub Cmd_OK_Click()
 '00.01-UF_X1cCalendar (XlOneClick: G.Charrault)
    Dim CurSysTime As SYSTEMTIME
    SendMessage dtHwnd, &H1001, 0&, CurSysTime
    With CurSysTime
        MyDate = Format(DateSerial(.wYear, .wMonth, .wDay), "Short Date")
        'MsgBox MyDate
    End With
    UF_X1cCalendar.Hide
    Unload UF_X1cCalendar
End Sub
Private Sub UserForm_Initialize()
 '00.03-UF_X1cCalendar (XlOneClick: G.Charrault) Win64

    '------Form---------------
    HeightTittleBar = 12 ' Hauteur du bandeau supérieur
    HeightForm = 190 'Hauteur de la forme
    WidthForm = 190 'Largeur de la forme
    '--------Button OK--------
    ButtonHeight = 24
    ButtonWidth = 60
    ButtonTop = HeightForm - (2 * ButtonHeight + HeightTittleBar)
    ButtonLeft = (WidthForm - ButtonWidth) / 2
    '------Calendar--------
    HeightCalendar = HeightForm
    WidthCalendar = WidthForm + 20
    '-------------------------
    Me.Height = HeightForm
    Me.Width = WidthForm
    
    h = GetSystemMetrics(51)
    meHwnd = FindWindow(vbNullString, Me.Caption)
    dtHwnd = CreateWindowEx(0, "SysMonthCal32", vbNullString, &H50000000, 4, -h, WidthCalendar, HeightCalendar, meHwnd, 0&, 0, ByVal 0&)
    SetParent dtHwnd, meHwnd

    Cmd_OK.Top = ButtonTop
    Cmd_OK.Left = ButtonLeft
    Cmd_OK.Height = ButtonHeight
    Cmd_OK.Width = ButtonWidth
    Cmd_OK.Caption = "OK"
    Cmd_OK.ZOrder 0
End Sub

Private Sub UserForm_QueryClose(Cancel As Integer, CloseMode As Integer)
 '00.02-UF_X1cCalendar (XlOneClick: G.Charrault)
 Dim CurSysTime As SYSTEMTIME
 'If CurSysTime.wYear = 0 Then MyDate = 0
    DestroyWindow dtHwnd
 End Sub

