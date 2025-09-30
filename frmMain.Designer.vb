<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.btnSinhVien = New System.Windows.Forms.Button()
        Me.btnLop = New System.Windows.Forms.Button()
        Me.btnMonHoc = New System.Windows.Forms.Button()
        Me.btnDiem = New System.Windows.Forms.Button()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnSinhVien
        '
        Me.btnSinhVien.Location = New System.Drawing.Point(134, 104)
        Me.btnSinhVien.Name = "btnSinhVien"
        Me.btnSinhVien.Size = New System.Drawing.Size(258, 43)
        Me.btnSinhVien.TabIndex = 0
        Me.btnSinhVien.Text = "Quản lý sinh viên"
        Me.btnSinhVien.UseVisualStyleBackColor = True
        '
        'btnLop
        '
        Me.btnLop.Location = New System.Drawing.Point(554, 104)
        Me.btnLop.Name = "btnLop"
        Me.btnLop.Size = New System.Drawing.Size(258, 43)
        Me.btnLop.TabIndex = 0
        Me.btnLop.Text = "Quản lý lớp"
        Me.btnLop.UseVisualStyleBackColor = True
        '
        'btnMonHoc
        '
        Me.btnMonHoc.Location = New System.Drawing.Point(134, 205)
        Me.btnMonHoc.Name = "btnMonHoc"
        Me.btnMonHoc.Size = New System.Drawing.Size(258, 46)
        Me.btnMonHoc.TabIndex = 0
        Me.btnMonHoc.Text = "Quản lý môn học"
        Me.btnMonHoc.UseVisualStyleBackColor = True
        '
        'btnDiem
        '
        Me.btnDiem.Location = New System.Drawing.Point(554, 205)
        Me.btnDiem.Name = "btnDiem"
        Me.btnDiem.Size = New System.Drawing.Size(258, 46)
        Me.btnDiem.TabIndex = 0
        Me.btnDiem.Text = "Quản lý điểm"
        Me.btnDiem.UseVisualStyleBackColor = True
        '
        'btnThoat
        '
        Me.btnThoat.Location = New System.Drawing.Point(814, 336)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(134, 52)
        Me.btnThoat.TabIndex = 0
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1195, 554)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnDiem)
        Me.Controls.Add(Me.btnMonHoc)
        Me.Controls.Add(Me.btnLop)
        Me.Controls.Add(Me.btnSinhVien)
        Me.Name = "frmMain"
        Me.Text = "QUẢN LÝ SINH VIÊN"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnSinhVien As Button
    Friend WithEvents btnLop As Button
    Friend WithEvents btnMonHoc As Button
    Friend WithEvents btnDiem As Button
    Friend WithEvents btnThoat As Button
End Class
