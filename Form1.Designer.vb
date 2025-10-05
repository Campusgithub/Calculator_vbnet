<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtdisplay = New TextBox()
        btnc = New Button()
        btn1 = New Button()
        btn4 = New Button()
        btn7 = New Button()
        btn0 = New Button()
        btn8 = New Button()
        btn5 = New Button()
        btn2 = New Button()
        btnbackspace = New Button()
        btnhasil = New Button()
        btn9 = New Button()
        btn6 = New Button()
        btn3 = New Button()
        btnbagi = New Button()
        btnkali = New Button()
        btntambah = New Button()
        btnkurang = New Button()
        SuspendLayout()
        ' 
        ' txtdisplay
        ' 
        txtdisplay.BackColor = SystemColors.ActiveBorder
        txtdisplay.Location = New Point(105, 42)
        txtdisplay.Multiline = True
        txtdisplay.Name = "txtdisplay"
        txtdisplay.Size = New Size(306, 52)
        txtdisplay.TabIndex = 0
        ' 
        ' btnc
        ' 
        btnc.BackColor = SystemColors.ActiveBorder
        btnc.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btnc.Location = New Point(71, 140)
        btnc.Name = "btnc"
        btnc.Size = New Size(68, 46)
        btnc.TabIndex = 1
        btnc.Text = "C"
        btnc.UseVisualStyleBackColor = False
        ' 
        ' btn1
        ' 
        btn1.BackColor = SystemColors.ActiveBorder
        btn1.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn1.Location = New Point(71, 208)
        btn1.Name = "btn1"
        btn1.Size = New Size(68, 46)
        btn1.TabIndex = 2
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = False
        ' 
        ' btn4
        ' 
        btn4.BackColor = SystemColors.ActiveBorder
        btn4.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn4.Location = New Point(71, 274)
        btn4.Name = "btn4"
        btn4.Size = New Size(68, 46)
        btn4.TabIndex = 3
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = False
        ' 
        ' btn7
        ' 
        btn7.BackColor = SystemColors.ActiveBorder
        btn7.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn7.Location = New Point(71, 341)
        btn7.Name = "btn7"
        btn7.Size = New Size(68, 46)
        btn7.TabIndex = 4
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = False
        ' 
        ' btn0
        ' 
        btn0.BackColor = SystemColors.ActiveBorder
        btn0.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn0.Location = New Point(71, 401)
        btn0.Name = "btn0"
        btn0.Size = New Size(68, 46)
        btn0.TabIndex = 5
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = False
        ' 
        ' btn8
        ' 
        btn8.BackColor = SystemColors.ActiveBorder
        btn8.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn8.Location = New Point(180, 341)
        btn8.Name = "btn8"
        btn8.Size = New Size(68, 46)
        btn8.TabIndex = 9
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = False
        ' 
        ' btn5
        ' 
        btn5.BackColor = SystemColors.ActiveBorder
        btn5.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn5.Location = New Point(180, 274)
        btn5.Name = "btn5"
        btn5.Size = New Size(68, 46)
        btn5.TabIndex = 8
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = False
        ' 
        ' btn2
        ' 
        btn2.BackColor = SystemColors.ActiveBorder
        btn2.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn2.Location = New Point(180, 208)
        btn2.Name = "btn2"
        btn2.Size = New Size(68, 46)
        btn2.TabIndex = 7
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = False
        ' 
        ' btnbackspace
        ' 
        btnbackspace.BackColor = SystemColors.ActiveBorder
        btnbackspace.BackgroundImage = My.Resources.Resources.backsapace_icon
        btnbackspace.BackgroundImageLayout = ImageLayout.Stretch
        btnbackspace.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btnbackspace.Location = New Point(180, 140)
        btnbackspace.Name = "btnbackspace"
        btnbackspace.Size = New Size(68, 46)
        btnbackspace.TabIndex = 6
        btnbackspace.UseVisualStyleBackColor = False
        ' 
        ' btnhasil
        ' 
        btnhasil.BackColor = SystemColors.ActiveBorder
        btnhasil.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btnhasil.Location = New Point(180, 401)
        btnhasil.Name = "btnhasil"
        btnhasil.Size = New Size(171, 46)
        btnhasil.TabIndex = 15
        btnhasil.Text = "="
        btnhasil.UseVisualStyleBackColor = False
        ' 
        ' btn9
        ' 
        btn9.BackColor = SystemColors.ActiveBorder
        btn9.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn9.Location = New Point(274, 341)
        btn9.Name = "btn9"
        btn9.Size = New Size(68, 46)
        btn9.TabIndex = 14
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = False
        ' 
        ' btn6
        ' 
        btn6.BackColor = SystemColors.ActiveBorder
        btn6.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn6.Location = New Point(274, 274)
        btn6.Name = "btn6"
        btn6.Size = New Size(68, 46)
        btn6.TabIndex = 13
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = False
        ' 
        ' btn3
        ' 
        btn3.BackColor = SystemColors.ActiveBorder
        btn3.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btn3.Location = New Point(274, 208)
        btn3.Name = "btn3"
        btn3.Size = New Size(68, 46)
        btn3.TabIndex = 12
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = False
        ' 
        ' btnbagi
        ' 
        btnbagi.BackColor = SystemColors.ActiveBorder
        btnbagi.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btnbagi.Location = New Point(377, 341)
        btnbagi.Name = "btnbagi"
        btnbagi.Size = New Size(68, 46)
        btnbagi.TabIndex = 19
        btnbagi.Text = ":"
        btnbagi.UseVisualStyleBackColor = False
        ' 
        ' btnkali
        ' 
        btnkali.BackColor = SystemColors.ActiveBorder
        btnkali.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btnkali.Location = New Point(377, 274)
        btnkali.Name = "btnkali"
        btnkali.Size = New Size(68, 46)
        btnkali.TabIndex = 18
        btnkali.Text = "x"
        btnkali.UseVisualStyleBackColor = False
        ' 
        ' btntambah
        ' 
        btntambah.BackColor = SystemColors.ActiveBorder
        btntambah.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btntambah.Location = New Point(377, 208)
        btntambah.Name = "btntambah"
        btntambah.Size = New Size(68, 46)
        btntambah.TabIndex = 17
        btntambah.Text = "+"
        btntambah.UseVisualStyleBackColor = False
        ' 
        ' btnkurang
        ' 
        btnkurang.BackColor = SystemColors.ActiveBorder
        btnkurang.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold)
        btnkurang.Location = New Point(377, 140)
        btnkurang.Name = "btnkurang"
        btnkurang.Size = New Size(68, 46)
        btnkurang.TabIndex = 16
        btnkurang.Text = "-"
        btnkurang.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.image_upbpng
        ClientSize = New Size(503, 493)
        Controls.Add(btnbagi)
        Controls.Add(btnkali)
        Controls.Add(btntambah)
        Controls.Add(btnkurang)
        Controls.Add(btnhasil)
        Controls.Add(btn9)
        Controls.Add(btn6)
        Controls.Add(btn3)
        Controls.Add(btn8)
        Controls.Add(btn5)
        Controls.Add(btn2)
        Controls.Add(btnbackspace)
        Controls.Add(btn0)
        Controls.Add(btn7)
        Controls.Add(btn4)
        Controls.Add(btn1)
        Controls.Add(btnc)
        Controls.Add(txtdisplay)
        Name = "Form1"
        Text = "Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtdisplay As TextBox
    Friend WithEvents btnc As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btnbackspace As Button
    Friend WithEvents btnhasil As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btnbagi As Button
    Friend WithEvents btnkali As Button
    Friend WithEvents btntambah As Button
    Friend WithEvents btnkurang As Button

End Class
