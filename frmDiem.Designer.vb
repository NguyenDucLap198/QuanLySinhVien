<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDiem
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
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtMaSV_D = New System.Windows.Forms.TextBox()
        Me.txtDiemThi = New System.Windows.Forms.TextBox()
        Me.txtMaMH_D = New System.Windows.Forms.TextBox()
        Me.txtDiemTB = New System.Windows.Forms.TextBox()
        Me.txtTimDiem = New System.Windows.Forms.TextBox()
        Me.btnThemDiem = New System.Windows.Forms.Button()
        Me.btnSuaDiem = New System.Windows.Forms.Button()
        Me.btnXoaDiem = New System.Windows.Forms.Button()
        Me.btnClearDiem = New System.Windows.Forms.Button()
        Me.btnTimDiem = New System.Windows.Forms.Button()
        Me.dgvDiem = New System.Windows.Forms.DataGridView()
        CType(Me.dgvDiem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(77, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mã SV:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(77, 84)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 20)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Điểm thi:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(702, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 20)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Mã MH:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(702, 87)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(70, 20)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Điểm TB"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(87, 269)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 20)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Tìm kiếm:"
        '
        'txtMaSV_D
        '
        Me.txtMaSV_D.Location = New System.Drawing.Point(188, 37)
        Me.txtMaSV_D.Name = "txtMaSV_D"
        Me.txtMaSV_D.Size = New System.Drawing.Size(431, 26)
        Me.txtMaSV_D.TabIndex = 1
        '
        'txtDiemThi
        '
        Me.txtDiemThi.Location = New System.Drawing.Point(188, 84)
        Me.txtDiemThi.Name = "txtDiemThi"
        Me.txtDiemThi.Size = New System.Drawing.Size(431, 26)
        Me.txtDiemThi.TabIndex = 1
        '
        'txtMaMH_D
        '
        Me.txtMaMH_D.Location = New System.Drawing.Point(791, 40)
        Me.txtMaMH_D.Name = "txtMaMH_D"
        Me.txtMaMH_D.Size = New System.Drawing.Size(431, 26)
        Me.txtMaMH_D.TabIndex = 1
        '
        'txtDiemTB
        '
        Me.txtDiemTB.Location = New System.Drawing.Point(791, 87)
        Me.txtDiemTB.Name = "txtDiemTB"
        Me.txtDiemTB.Size = New System.Drawing.Size(431, 26)
        Me.txtDiemTB.TabIndex = 1
        '
        'txtTimDiem
        '
        Me.txtTimDiem.Location = New System.Drawing.Point(172, 266)
        Me.txtTimDiem.Name = "txtTimDiem"
        Me.txtTimDiem.Size = New System.Drawing.Size(431, 26)
        Me.txtTimDiem.TabIndex = 1
        '
        'btnThemDiem
        '
        Me.btnThemDiem.Location = New System.Drawing.Point(126, 173)
        Me.btnThemDiem.Name = "btnThemDiem"
        Me.btnThemDiem.Size = New System.Drawing.Size(167, 47)
        Me.btnThemDiem.TabIndex = 2
        Me.btnThemDiem.Text = "Thêm"
        Me.btnThemDiem.UseVisualStyleBackColor = True
        '
        'btnSuaDiem
        '
        Me.btnSuaDiem.Location = New System.Drawing.Point(364, 173)
        Me.btnSuaDiem.Name = "btnSuaDiem"
        Me.btnSuaDiem.Size = New System.Drawing.Size(167, 47)
        Me.btnSuaDiem.TabIndex = 2
        Me.btnSuaDiem.Text = "Sửa"
        Me.btnSuaDiem.UseVisualStyleBackColor = True
        '
        'btnXoaDiem
        '
        Me.btnXoaDiem.Location = New System.Drawing.Point(611, 173)
        Me.btnXoaDiem.Name = "btnXoaDiem"
        Me.btnXoaDiem.Size = New System.Drawing.Size(167, 47)
        Me.btnXoaDiem.TabIndex = 2
        Me.btnXoaDiem.Text = "Xóa"
        Me.btnXoaDiem.UseVisualStyleBackColor = True
        '
        'btnClearDiem
        '
        Me.btnClearDiem.Location = New System.Drawing.Point(838, 173)
        Me.btnClearDiem.Name = "btnClearDiem"
        Me.btnClearDiem.Size = New System.Drawing.Size(167, 47)
        Me.btnClearDiem.TabIndex = 2
        Me.btnClearDiem.Text = "Clear"
        Me.btnClearDiem.UseVisualStyleBackColor = True
        '
        'btnTimDiem
        '
        Me.btnTimDiem.Location = New System.Drawing.Point(611, 266)
        Me.btnTimDiem.Name = "btnTimDiem"
        Me.btnTimDiem.Size = New System.Drawing.Size(57, 26)
        Me.btnTimDiem.TabIndex = 2
        Me.btnTimDiem.Text = "Tìm"
        Me.btnTimDiem.UseVisualStyleBackColor = True
        '
        'dgvDiem
        '
        Me.dgvDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDiem.Location = New System.Drawing.Point(172, 330)
        Me.dgvDiem.Name = "dgvDiem"
        Me.dgvDiem.RowHeadersWidth = 62
        Me.dgvDiem.RowTemplate.Height = 28
        Me.dgvDiem.Size = New System.Drawing.Size(855, 178)
        Me.dgvDiem.TabIndex = 3
        '
        'frmDiem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1234, 545)
        Me.Controls.Add(Me.dgvDiem)
        Me.Controls.Add(Me.btnTimDiem)
        Me.Controls.Add(Me.btnClearDiem)
        Me.Controls.Add(Me.btnSuaDiem)
        Me.Controls.Add(Me.btnXoaDiem)
        Me.Controls.Add(Me.btnThemDiem)
        Me.Controls.Add(Me.txtDiemTB)
        Me.Controls.Add(Me.txtMaMH_D)
        Me.Controls.Add(Me.txtTimDiem)
        Me.Controls.Add(Me.txtDiemThi)
        Me.Controls.Add(Me.txtMaSV_D)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmDiem"
        Me.Text = "frmDiem"
        CType(Me.dgvDiem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtMaSV_D As TextBox
    Friend WithEvents txtDiemThi As TextBox
    Friend WithEvents txtMaMH_D As TextBox
    Friend WithEvents txtDiemTB As TextBox
    Friend WithEvents txtTimDiem As TextBox
    Friend WithEvents btnThemDiem As Button
    Friend WithEvents btnSuaDiem As Button
    Friend WithEvents btnXoaDiem As Button
    Friend WithEvents btnClearDiem As Button
    Friend WithEvents btnTimDiem As Button
    Friend WithEvents dgvDiem As DataGridView
End Class
