<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtFirst = New System.Windows.Forms.TextBox()
        Me.TxtFather = New System.Windows.Forms.TextBox()
        Me.txtGrand = New System.Windows.Forms.TextBox()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.btnSubstring = New System.Windows.Forms.Button()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.btnInsert = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(341, 132)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(109, 27)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "الاسم الأول"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(341, 171)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 27)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "اسم الأب"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(341, 213)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(109, 27)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "اسم الجد"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(341, 256)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(109, 27)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "النتيجة"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtFirst
        '
        Me.txtFirst.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFirst.Location = New System.Drawing.Point(12, 134)
        Me.txtFirst.Name = "txtFirst"
        Me.txtFirst.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.txtFirst.Size = New System.Drawing.Size(296, 24)
        Me.txtFirst.TabIndex = 4
        Me.txtFirst.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFather
        '
        Me.TxtFather.Location = New System.Drawing.Point(12, 174)
        Me.TxtFather.Name = "TxtFather"
        Me.TxtFather.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.TxtFather.Size = New System.Drawing.Size(296, 24)
        Me.TxtFather.TabIndex = 5
        Me.TxtFather.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtGrand
        '
        Me.txtGrand.Location = New System.Drawing.Point(12, 216)
        Me.txtGrand.Name = "txtGrand"
        Me.txtGrand.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.txtGrand.Size = New System.Drawing.Size(296, 24)
        Me.txtGrand.TabIndex = 6
        Me.txtGrand.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtResult
        '
        Me.txtResult.Location = New System.Drawing.Point(12, 258)
        Me.txtResult.Name = "txtResult"
        Me.txtResult.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.txtResult.Size = New System.Drawing.Size(296, 24)
        Me.txtResult.TabIndex = 7
        Me.txtResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnSubstring
        '
        Me.btnSubstring.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnSubstring.Location = New System.Drawing.Point(12, 57)
        Me.btnSubstring.Name = "btnSubstring"
        Me.btnSubstring.Size = New System.Drawing.Size(145, 36)
        Me.btnSubstring.TabIndex = 8
        Me.btnSubstring.Text = "استخراج اسم الأب"
        Me.btnSubstring.UseVisualStyleBackColor = False
        '
        'btnRemove
        '
        Me.btnRemove.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRemove.Location = New System.Drawing.Point(163, 57)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(145, 36)
        Me.btnRemove.TabIndex = 9
        Me.btnRemove.Text = "عرض أول اسمين"
        Me.btnRemove.UseVisualStyleBackColor = False
        '
        'btnInsert
        '
        Me.btnInsert.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnInsert.Location = New System.Drawing.Point(314, 57)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(145, 36)
        Me.btnInsert.TabIndex = 10
        Me.btnInsert.Text = "الاسم الرباعي"
        Me.btnInsert.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(705, 547)
        Me.Controls.Add(Me.btnInsert)
        Me.Controls.Add(Me.btnRemove)
        Me.Controls.Add(Me.btnSubstring)
        Me.Controls.Add(Me.txtResult)
        Me.Controls.Add(Me.txtGrand)
        Me.Controls.Add(Me.TxtFather)
        Me.Controls.Add(Me.txtFirst)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFirst As TextBox
    Friend WithEvents TxtFather As TextBox
    Friend WithEvents txtGrand As TextBox
    Friend WithEvents txtResult As TextBox
    Friend WithEvents btnSubstring As Button
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnInsert As Button
End Class
