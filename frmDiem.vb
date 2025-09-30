Imports System.Data.SqlClient

Public Class frmDiem
    Private Sub frmDiem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KetNoi()
        HienThi()
    End Sub

    Private Sub HienThi()
        dgvDiem.DataSource = GetTable("SELECT * FROM Diem")
    End Sub

    Private Sub ClearFields()
        txtMaSV_D.Clear()
        txtMaMH_D.Clear()
        txtDiemThi.Clear()
        txtDiemTB.Clear()
        txtTimDiem.Clear()
    End Sub

    Private Sub btnThemDiem_Click(sender As Object, e As EventArgs) Handles btnThemDiem.Click
        Try
            Dim sql As String = "INSERT INTO Diem VALUES (@MaSV,@MaMH,@DiemThi,@DiemTB)"
            ExecSQL(sql,
                New SqlParameter("@MaSV", txtMaSV_D.Text),
                New SqlParameter("@MaMH", txtMaMH_D.Text),
                New SqlParameter("@DiemThi", If(txtDiemThi.Text = "", DBNull.Value, CType(txtDiemThi.Text, Object))),
                New SqlParameter("@DiemTB", If(txtDiemTB.Text = "", DBNull.Value, CType(txtDiemTB.Text, Object)))
            )
            HienThi()
            MessageBox.Show("Nhập điểm thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSuaDiem_Click(sender As Object, e As EventArgs) Handles btnSuaDiem.Click
        Try
            Dim sql As String = "UPDATE Diem SET DiemThi=@DiemThi, DiemTB=@DiemTB WHERE MaSV=@MaSV AND MaMH=@MaMH"
            ExecSQL(sql,
                New SqlParameter("@DiemThi", If(txtDiemThi.Text = "", DBNull.Value, CType(txtDiemThi.Text, Object))),
                New SqlParameter("@DiemTB", If(txtDiemTB.Text = "", DBNull.Value, CType(txtDiemTB.Text, Object))),
                New SqlParameter("@MaSV", txtMaSV_D.Text),
                New SqlParameter("@MaMH", txtMaMH_D.Text)
            )
            HienThi()
            MessageBox.Show("Sửa điểm thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoaDiem_Click(sender As Object, e As EventArgs) Handles btnXoaDiem.Click
        If MessageBox.Show("Bạn có chắc muốn xóa điểm này?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Dim sql As String = "DELETE FROM Diem WHERE MaSV=@MaSV AND MaMH=@MaMH"
            ExecSQL(sql,
                New SqlParameter("@MaSV", txtMaSV_D.Text),
                New SqlParameter("@MaMH", txtMaMH_D.Text)
            )
            HienThi()
            ClearFields()
            MessageBox.Show("Xóa điểm thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnTimDiem_Click(sender As Object, e As EventArgs) Handles btnTimDiem.Click
        Dim key As String = txtTimDiem.Text.Replace("'", "''")
        dgvDiem.DataSource = GetTable("SELECT * FROM Diem WHERE MaSV LIKE '%" & key & "%' OR MaMH LIKE '%" & key & "%'")
    End Sub

    Private Sub dgvDiem_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDiem.CellClick
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgvDiem.Rows(e.RowIndex)
        txtMaSV_D.Text = r.Cells("MaSV").Value?.ToString()
        txtMaMH_D.Text = r.Cells("MaMH").Value?.ToString()
        txtDiemThi.Text = r.Cells("DiemThi").Value?.ToString()
        txtDiemTB.Text = r.Cells("DiemTB").Value?.ToString()
    End Sub

    Private Sub btnClearDiem_Click(sender As Object, e As EventArgs) Handles btnClearDiem.Click
        ClearFields()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click, Label5.Click

    End Sub
End Class
