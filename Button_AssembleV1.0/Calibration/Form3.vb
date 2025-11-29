Imports System.Threading
Public Class Form3
    Dim BasePalletButton(9, 9) As Button, ButtonPalletButton(9, 9) As Button
    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim WidthAdd As Integer = 31
        Dim HeightAdd As Integer = 18
        CheckForIllegalCrossThreadCalls = False
        For i = 0 To 9
            For j = 0 To 9
                BasePalletButton(i, j) = New Button
                BasePalletButton(i, j).BackColor = Color.Lime
                BasePalletButton(i, j).Size = Button1.Size
                BasePalletButton(i, j).FlatStyle = FlatStyle.Flat
                Dim Positon As Point
                Positon.X = Button1.Location.X + j * WidthAdd
                Positon.Y = Button1.Location.Y + i * HeightAdd
                BasePalletButton(i, j).Location = Positon
                Me.Controls.Add(BasePalletButton(i, j))
                BasePalletButton(i, j).BringToFront()
            Next
        Next
        For i = 0 To 9
            For j = 0 To 9
                ButtonPalletButton(i, j) = New Button
                ButtonPalletButton(i, j).BackColor = Color.Lime
                ButtonPalletButton(i, j).Size = Button2.Size
                ButtonPalletButton(i, j).FlatStyle = FlatStyle.Flat
                Dim Positon As Point
                Positon.X = Button2.Location.X + j * WidthAdd
                Positon.Y = Button2.Location.Y + i * HeightAdd
                ButtonPalletButton(i, j).Location = Positon
                Me.Controls.Add(ButtonPalletButton(i, j))
                ButtonPalletButton(i, j).BringToFront()
            Next
        Next

        Me.ShowInTaskbar = True
        If BackgroundWorker1.IsBusy = False Then
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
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
End Class