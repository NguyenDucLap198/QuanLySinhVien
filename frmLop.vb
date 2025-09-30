Imports System.Data.SqlClient

Public Class frmLop
    Private Sub frmLop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KetNoi()
        HienThi()
    End Sub

    Private Sub HienThi()
        dgvLop.DataSource = GetTable("SELECT * FROM Lop")
    End Sub

    Private Sub ClearFields()
        txtMaLop.Clear()
        txtTenLop.Clear()
        txtKhoa.Clear()
        txtTimLop.Clear()
    End Sub

    Private Sub btnThemLop_Click(sender As Object, e As EventArgs) Handles btnThemLop.Click
        Try
            Dim sql As String = "INSERT INTO Lop VALUES (@MaLop,@TenLop,@Khoa)"
            ExecSQL(sql,
                New SqlParameter("@MaLop", txtMaLop.Text),
                New SqlParameter("@TenLop", txtTenLop.Text),
                New SqlParameter("@Khoa", txtKhoa.Text)
            )
            HienThi()
            MessageBox.Show("Thêm lớp thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSuaLop_Click(sender As Object, e As EventArgs) Handles btnSuaLop.Click
        Try
            Dim sql As String = "UPDATE Lop SET TenLop=@TenLop, Khoa=@Khoa WHERE MaLop=@MaLop"
            ExecSQL(sql,
                New SqlParameter("@TenLop", txtTenLop.Text),
                New SqlParameter("@Khoa", txtKhoa.Text),
                New SqlParameter("@MaLop", txtMaLop.Text)
            )
            HienThi()
            MessageBox.Show("Sửa lớp thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoaLop_Click(sender As Object, e As EventArgs) Handles btnXoaLop.Click
        If MessageBox.Show("Bạn có chắc muốn xóa lớp này?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Dim sql As String = "DELETE FROM Lop WHERE MaLop=@MaLop"
            ExecSQL(sql, New SqlParameter("@MaLop", txtMaLop.Text))
            HienThi()
            ClearFields()
            MessageBox.Show("Xóa lớp thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnTimLop_Click(sender As Object, e As EventArgs) Handles btnTimLop.Click
        Dim key As String = txtTimLop.Text.Replace("'", "''")
        dgvLop.DataSource = GetTable("SELECT * FROM Lop WHERE TenLop LIKE N'%" & key & "%' OR Khoa LIKE N'%" & key & "%'")
    End Sub

    Private Sub dgvLop_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLop.CellClick
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgvLop.Rows(e.RowIndex)
        txtMaLop.Text = r.Cells("MaLop").Value?.ToString()
        txtTenLop.Text = r.Cells("TenLop").Value?.ToString()
        txtKhoa.Text = r.Cells("Khoa").Value?.ToString()
    End Sub

    Private Sub btnClearLop_Click(sender As Object, e As EventArgs) Handles btnClearLop.Click
        ClearFields()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles txtTimLop.TextChanged

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class
