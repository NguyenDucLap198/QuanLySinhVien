<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLop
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
        Me.txtMaLop = New System.Windows.Forms.TextBox()
        Me.txtKhoa = New System.Windows.Forms.TextBox()
        Me.txtTenLop = New System.Windows.Forms.TextBox()
        Me.txtTimLop = New System.Windows.Forms.TextBox()
        Me.btnThemLop = New System.Windows.Forms.Button()
        Me.btnSuaLop = New System.Windows.Forms.Button()
        Me.btnXoaLop = New System.Windows.Forms.Button()
        Me.btnTimLop = New System.Windows.Forms.Button()
        Me.dgvLop = New System.Windows.Forms.DataGridView()
        Me.btnClearLop = New System.Windows.Forms.Button()
        CType(Me.dgvLop, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(92, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mã lớp:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(87, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 20)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Khoa:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(809, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 20)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Tên lớp:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(77, 282)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 20)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Tìm kiếm:"
        '
        'txtMaLop
        '
        Me.txtMaLop.Location = New System.Drawing.Point(200, 45)
        Me.txtMaLop.Name = "txtMaLop"
        Me.txtMaLop.Size = New System.Drawing.Size(395, 26)
        Me.txtMaLop.TabIndex = 1
        '
        'txtKhoa
        '
        Me.txtKhoa.Location = New System.Drawing.Point(199, 112)
        Me.txtKhoa.Name = "txtKhoa"
        Me.txtKhoa.Size = New System.Drawing.Size(396, 26)
        Me.txtKhoa.TabIndex = 1
        '
        'txtTenLop
        '
        Me.txtTenLop.Location = New System.Drawing.Point(915, 52)
        Me.txtTenLop.Name = "txtTenLop"
        Me.txtTenLop.Size = New System.Drawing.Size(291, 26)
        Me.txtTenLop.TabIndex = 1
        '
        'txtTimLop
        '
        Me.txtTimLop.Location = New System.Drawing.Point(158, 277)
        Me.txtTimLop.Name = "txtTimLop"
        Me.txtTimLop.Size = New System.Drawing.Size(286, 26)
        Me.txtTimLop.TabIndex = 1
        '
        'btnThemLop
        '
        Me.btnThemLop.Location = New System.Drawing.Point(128, 194)
        Me.btnThemLop.Name = "btnThemLop"
        Me.btnThemLop.Size = New System.Drawing.Size(171, 40)
        Me.btnThemLop.TabIndex = 2
        Me.btnThemLop.Text = "Thêm lớp"
        Me.btnThemLop.UseVisualStyleBackColor = True
        '
        'btnSuaLop
        '
        Me.btnSuaLop.Location = New System.Drawing.Point(374, 194)
        Me.btnSuaLop.Name = "btnSuaLop"
        Me.btnSuaLop.Size = New System.Drawing.Size(171, 40)
        Me.btnSuaLop.TabIndex = 2
        Me.btnSuaLop.Text = "Sửa lớp"
        Me.btnSuaLop.UseVisualStyleBackColor = True
        '
        'btnXoaLop
        '
        Me.btnXoaLop.Location = New System.Drawing.Point(624, 194)
        Me.btnXoaLop.Name = "btnXoaLop"
        Me.btnXoaLop.Size = New System.Drawing.Size(171, 40)
        Me.btnXoaLop.TabIndex = 2
        Me.btnXoaLop.Text = "Xóa lớp"
        Me.btnXoaLop.UseVisualStyleBackColor = True
        '
        'btnTimLop
        '
        Me.btnTimLop.Location = New System.Drawing.Point(471, 277)
        Me.btnTimLop.Name = "btnTimLop"
        Me.btnTimLop.Size = New System.Drawing.Size(94, 30)
        Me.btnTimLop.TabIndex = 2
        Me.btnTimLop.Text = "Tìm lớp"
        Me.btnTimLop.UseVisualStyleBackColor = True
        '
        'dgvLop
        '
        Me.dgvLop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLop.Location = New System.Drawing.Point(272, 327)
        Me.dgvLop.Name = "dgvLop"
        Me.dgvLop.RowHeadersWidth = 62
        Me.dgvLop.RowTemplate.Height = 28
        Me.dgvLop.Size = New System.Drawing.Size(727, 194)
        Me.dgvLop.TabIndex = 3
        '
        'btnClearLop
        '
        Me.btnClearLop.Location = New System.Drawing.Point(881, 194)
        Me.btnClearLop.Name = "btnClearLop"
        Me.btnClearLop.Size = New System.Drawing.Size(171, 40)
        Me.btnClearLop.TabIndex = 4
        Me.btnClearLop.Text = "Clear"
        Me.btnClearLop.UseVisualStyleBackColor = True
        '
        'frmLop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1258, 533)
        Me.Controls.Add(Me.btnClearLop)
        Me.Controls.Add(Me.dgvLop)
        Me.Controls.Add(Me.btnTimLop)
        Me.Controls.Add(Me.btnXoaLop)
        Me.Controls.Add(Me.btnSuaLop)
        Me.Controls.Add(Me.btnThemLop)
        Me.Controls.Add(Me.txtTimLop)
        Me.Controls.Add(Me.txtKhoa)
        Me.Controls.Add(Me.txtTenLop)
        Me.Controls.Add(Me.txtMaLop)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmLop"
        Me.Text = "frmLop"
        CType(Me.dgvLop, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtMaLop As TextBox
    Friend WithEvents txtKhoa As TextBox
    Friend WithEvents txtTenLop As TextBox
    Friend WithEvents txtTimLop As TextBox
    Friend WithEvents btnThemLop As Button
    Friend WithEvents btnSuaLop As Button
    Friend WithEvents btnXoaLop As Button
    Friend WithEvents btnTimLop As Button
    Friend WithEvents dgvLop As DataGridView
    Friend WithEvents btnClearLop As Button
End Class
