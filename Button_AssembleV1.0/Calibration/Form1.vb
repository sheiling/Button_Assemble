Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ComboBox1.SelectedIndex = 0
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.Close()
    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        If TextBox1.Text = GuestPassword And ComboBox1.SelectedIndex = 0 Then
            Me.Close()
            Form2.GroupBox9.Enabled = True
            Form2.TabControl4.Enabled = True
            Form2.Button43.Enabled = True
            Form2.Button44.Enabled = True
            Form2.Button18.Enabled = True
            Form2.GroupBox1.Enabled = True
            Form2.GroupBox16.Enabled = True
            Form2.GroupBox8.Visible = False
        ElseIf TextBox1.Text = AdministratorPassword And ComboBox1.SelectedIndex = 1 Then
            Me.Close()
            Form2.GroupBox9.Enabled = True
            Form2.TabControl4.Enabled = True
            Form2.Button43.Enabled = True
            Form2.Button44.Enabled = True
            Form2.Button18.Enabled = True
            Form2.GroupBox1.Enabled = True
            Form2.GroupBox4.Enabled = True
            Form2.GroupBox14.Enabled = True
            Form2.GroupBox13.Enabled = True
            Form2.GroupBox15.Enabled = True
            Form2.GroupBox16.Enabled = True
            Form2.GroupBox17.Enabled = True
            ' Form2.GroupBox4.Enabled = True
            '  Form2.GroupBox8.Enabled = True
            Form2.Button46.Enabled = True
            Form2.Button4.Enabled = True
            Form2.TabControl3.Enabled = True
            Form2.GroupBox8.Visible = False
            ' Form2.GroupBox8.Enabled = True
            'ElseIf TextBox1.Text = AdministratorPassword And ComboBox1.SelectedIndex = 2 Then

        Else
            MsgBox("密码错误，请重新输入！", MsgBoxStyle.OkOnly, "登录")
            TextBox1.Text = ""
        End If
    End Sub
End Class