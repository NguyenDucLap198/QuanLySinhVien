<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMonHoc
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
        Me.txtMaMH = New System.Windows.Forms.TextBox()
        Me.txtSoTinChi = New System.Windows.Forms.TextBox()
        Me.txtTenMH = New System.Windows.Forms.TextBox()
        Me.txtTimMH = New System.Windows.Forms.TextBox()
        Me.btnThemMH = New System.Windows.Forms.Button()
        Me.btnSuaMH = New System.Windows.Forms.Button()
        Me.btnXoaMH = New System.Windows.Forms.Button()
        Me.btnClearMH = New System.Windows.Forms.Button()
        Me.btnTimMH = New System.Windows.Forms.Button()
        Me.dgvMonHoc = New System.Windows.Forms.DataGridView()
        CType(Me.dgvMonHoc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(59, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mã MH:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(59, 85)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 20)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Số tín chỉ:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(59, 262)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 20)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Tìm kiếm:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(674, 28)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 20)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Tên MH:"
        '
        'txtMaMH
        '
        Me.txtMaMH.Location = New System.Drawing.Point(171, 28)
        Me.txtMaMH.Name = "txtMaMH"
        Me.txtMaMH.Size = New System.Drawing.Size(427, 26)
        Me.txtMaMH.TabIndex = 1
        '
        'txtSoTinChi
        '
        Me.txtSoTinChi.Location = New System.Drawing.Point(171, 79)
        Me.txtSoTinChi.Name = "txtSoTinChi"
        Me.txtSoTinChi.Size = New System.Drawing.Size(427, 26)
        Me.txtSoTinChi.TabIndex = 1
        '
        'txtTenMH
        '
        Me.txtTenMH.Location = New System.Drawing.Point(794, 25)
        Me.txtTenMH.Name = "txtTenMH"
        Me.txtTenMH.Size = New System.Drawing.Size(427, 26)
        Me.txtTenMH.TabIndex = 1
        '
        'txtTimMH
        '
        Me.txtTimMH.Location = New System.Drawing.Point(151, 262)
        Me.txtTimMH.Name = "txtTimMH"
        Me.txtTimMH.Size = New System.Drawing.Size(427, 26)
        Me.txtTimMH.TabIndex = 1
        '
        'btnThemMH
        '
        Me.btnThemMH.Location = New System.Drawing.Point(63, 159)
        Me.btnThemMH.Name = "btnThemMH"
        Me.btnThemMH.Size = New System.Drawing.Size(218, 44)
        Me.btnThemMH.TabIndex = 2
        Me.btnThemMH.Text = "Thêm"
        Me.btnThemMH.UseVisualStyleBackColor = True
        '
        'btnSuaMH
        '
        Me.btnSuaMH.Location = New System.Drawing.Point(343, 159)
        Me.btnSuaMH.Name = "btnSuaMH"
        Me.btnSuaMH.Size = New System.Drawing.Size(218, 44)
        Me.btnSuaMH.TabIndex = 2
        Me.btnSuaMH.Text = "Sửa"
        Me.btnSuaMH.UseVisualStyleBackColor = True
        '
        'btnXoaMH
        '
        Me.btnXoaMH.Location = New System.Drawing.Point(599, 159)
        Me.btnXoaMH.Name = "btnXoaMH"
        Me.btnXoaMH.Size = New System.Drawing.Size(218, 44)
        Me.btnXoaMH.TabIndex = 2
        Me.btnXoaMH.Text = "Xóa"
        Me.btnXoaMH.UseVisualStyleBackColor = True
        '
        'btnClearMH
        '
        Me.btnClearMH.Location = New System.Drawing.Point(882, 159)
        Me.btnClearMH.Name = "btnClearMH"
        Me.btnClearMH.Size = New System.Drawing.Size(218, 44)
        Me.btnClearMH.TabIndex = 2
        Me.btnClearMH.Text = "Clear"
        Me.btnClearMH.UseVisualStyleBackColor = True
        '
        'btnTimMH
        '
        Me.btnTimMH.Location = New System.Drawing.Point(584, 259)
        Me.btnTimMH.Name = "btnTimMH"
        Me.btnTimMH.Size = New System.Drawing.Size(78, 32)
        Me.btnTimMH.TabIndex = 2
        Me.btnTimMH.Text = "Tìm"
        Me.btnTimMH.UseVisualStyleBackColor = True
        '
        'dgvMonHoc
        '
        Me.dgvMonHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMonHoc.Location = New System.Drawing.Point(151, 319)
        Me.dgvMonHoc.Name = "dgvMonHoc"
        Me.dgvMonHoc.RowHeadersWidth = 62
        Me.dgvMonHoc.RowTemplate.Height = 28
        Me.dgvMonHoc.Size = New System.Drawing.Size(937, 221)
        Me.dgvMonHoc.TabIndex = 3
        '
        'frmMonHoc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1245, 552)
        Me.Controls.Add(Me.dgvMonHoc)
        Me.Controls.Add(Me.btnTimMH)
        Me.Controls.Add(Me.btnClearMH)
        Me.Controls.Add(Me.btnXoaMH)
        Me.Controls.Add(Me.btnSuaMH)
        Me.Controls.Add(Me.btnThemMH)
        Me.Controls.Add(Me.txtTimMH)
        Me.Controls.Add(Me.txtTenMH)
        Me.Controls.Add(Me.txtSoTinChi)
        Me.Controls.Add(Me.txtMaMH)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmMonHoc"
        Me.Text = "frmMonHoc"
        CType(Me.dgvMonHoc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtMaMH As TextBox
    Friend WithEvents txtSoTinChi As TextBox
    Friend WithEvents txtTenMH As TextBox
    Friend WithEvents txtTimMH As TextBox
    Friend WithEvents btnThemMH As Button
    Friend WithEvents btnSuaMH As Button
    Friend WithEvents btnXoaMH As Button
    Friend WithEvents btnClearMH As Button
    Friend WithEvents btnTimMH As Button
    Friend WithEvents dgvMonHoc As DataGridView
End Class
