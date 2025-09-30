Imports System.Data.SqlClient

Public Class frmSinhVien
    Private Sub frmSinhVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KetNoi()
        HienThi()
    End Sub

    Private Sub HienThi()
        dgvSinhVien.DataSource = GetTable("SELECT MaSV, HoTen, NgaySinh, CASE WHEN GioiTinh=1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinh, DiaChi, MaLop FROM SinhVien")
    End Sub

    Private Sub ClearFields()
        txtMaSV.Clear()
        txtHoTen.Clear()
        dtpNgaySinh.Value = DateTime.Now
        chkNam.Checked = True
        txtDiaChi.Clear()
        txtMaLop.Clear()
        txtTim.Clear()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Dim sql As String = "INSERT INTO SinhVien (MaSV,HoTen,NgaySinh,GioiTinh,DiaChi,MaLop) VALUES (@MaSV,@HoTen,@NgaySinh,@GioiTinh,@DiaChi,@MaLop)"
            ExecSQL(sql,
                    New SqlParameter("@MaSV", txtMaSV.Text),
                    New SqlParameter("@HoTen", txtHoTen.Text),
                    New SqlParameter("@NgaySinh", dtpNgaySinh.Value),
                    New SqlParameter("@GioiTinh", chkNam.Checked),
                    New SqlParameter("@DiaChi", txtDiaChi.Text),
                    New SqlParameter("@MaLop", If(txtMaLop.Text = "", DBNull.Value, CType(txtMaLop.Text, Object)))
            )
            HienThi()
            MessageBox.Show("Thêm thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, DiaChi=@DiaChi, MaLop=@MaLop WHERE MaSV=@MaSV"
            ExecSQL(sql,
                    New SqlParameter("@HoTen", txtHoTen.Text),
                    New SqlParameter("@NgaySinh", dtpNgaySinh.Value),
                    New SqlParameter("@GioiTinh", chkNam.Checked),
                    New SqlParameter("@DiaChi", txtDiaChi.Text),
                    New SqlParameter("@MaLop", If(txtMaLop.Text = "", DBNull.Value, CType(txtMaLop.Text, Object))),
                    New SqlParameter("@MaSV", txtMaSV.Text)
            )
            HienThi()
            MessageBox.Show("Sửa thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
            ExecSQL(sql, New SqlParameter("@MaSV", txtMaSV.Text))
            HienThi()
            ClearFields()
            MessageBox.Show("Xóa thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnTim_Click(sender As Object, e As EventArgs) Handles btnTim.Click
        Dim key As String = txtTim.Text.Replace("'", "''")
        dgvSinhVien.DataSource = GetTable("SELECT MaSV, HoTen, NgaySinh, CASE WHEN GioiTinh=1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinh, DiaChi, MaLop FROM SinhVien WHERE HoTen LIKE N'%" & key & "%' OR MaSV LIKE '%" & key & "%'")
    End Sub

    Private Sub dgvSinhVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSinhVien.CellClick
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgvSinhVien.Rows(e.RowIndex)
        txtMaSV.Text = r.Cells("MaSV").Value?.ToString()
        txtHoTen.Text = r.Cells("HoTen").Value?.ToString()
        If Not IsDBNull(r.Cells("NgaySinh").Value) Then dtpNgaySinh.Value = Convert.ToDateTime(r.Cells("NgaySinh").Value)
        chkNam.Checked = (r.Cells("GioiTinh").Value?.ToString() = "Nam")
        txtDiaChi.Text = r.Cells("DiaChi").Value?.ToString()
        txtMaLop.Text = r.Cells("MaLop").Value?.ToString()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles txtMaLop.TextChanged, txtTim.TextChanged

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtMaSV.TextChanged

    End Sub
End Class
