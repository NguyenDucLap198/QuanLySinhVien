Imports System.Data.SqlClient

Public Class frmMonHoc
    Private Sub frmMonHoc_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KetNoi()
        HienThi()
    End Sub

    Private Sub HienThi()
        dgvMonHoc.DataSource = GetTable("SELECT * FROM MonHoc")
    End Sub

    Private Sub ClearFields()
        txtMaMH.Clear()
        txtTenMH.Clear()
        txtSoTinChi.Clear()
        txtTimMH.Clear()
    End Sub

    Private Sub btnThemMH_Click(sender As Object, e As EventArgs) Handles btnThemMH.Click
        Try
            Dim sql As String = "INSERT INTO MonHoc VALUES (@MaMH,@TenMH,@SoTinChi)"
            ExecSQL(sql,
                New SqlParameter("@MaMH", txtMaMH.Text),
                New SqlParameter("@TenMH", txtTenMH.Text),
                New SqlParameter("@SoTinChi", Integer.Parse(txtSoTinChi.Text))
            )
            HienThi()
            MessageBox.Show("Thêm môn học thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSuaMH_Click(sender As Object, e As EventArgs) Handles btnSuaMH.Click
        Try
            Dim sql As String = "UPDATE MonHoc SET TenMH=@TenMH, SoTinChi=@SoTinChi WHERE MaMH=@MaMH"
            ExecSQL(sql,
                New SqlParameter("@TenMH", txtTenMH.Text),
                New SqlParameter("@SoTinChi", Integer.Parse(txtSoTinChi.Text)),
                New SqlParameter("@MaMH", txtMaMH.Text)
            )
            HienThi()
            MessageBox.Show("Sửa môn học thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoaMH_Click(sender As Object, e As EventArgs) Handles btnXoaMH.Click
        If MessageBox.Show("Bạn có chắc muốn xóa môn học này?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Dim sql As String = "DELETE FROM MonHoc WHERE MaMH=@MaMH"
            ExecSQL(sql, New SqlParameter("@MaMH", txtMaMH.Text))
            HienThi()
            ClearFields()
            MessageBox.Show("Xóa môn học thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnTimMH_Click(sender As Object, e As EventArgs) Handles btnTimMH.Click
        Dim key As String = txtTimMH.Text.Replace("'", "''")
        dgvMonHoc.DataSource = GetTable("SELECT * FROM MonHoc WHERE TenMH LIKE N'%" & key & "%' OR MaMH LIKE '%" & key & "%'")
    End Sub

    Private Sub dgvMonHoc_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMonHoc.CellClick
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgvMonHoc.Rows(e.RowIndex)
        txtMaMH.Text = r.Cells("MaMH").Value?.ToString()
        txtTenMH.Text = r.Cells("TenMH").Value?.ToString()
        txtSoTinChi.Text = r.Cells("SoTinChi").Value?.ToString()
    End Sub

    Private Sub btnClearMH_Click(sender As Object, e As EventArgs) Handles btnClearMH.Click
        ClearFields()
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles txtTimMH.TextChanged

    End Sub
End Class
