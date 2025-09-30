Public Class frmMain
    Private Sub btnSinhVien_Click(sender As Object, e As EventArgs) Handles btnSinhVien.Click
        frmSinhVien.Show()
    End Sub
    Private Sub btnLop_Click(sender As Object, e As EventArgs) Handles btnLop.Click
        frmLop.Show()
    End Sub
    Private Sub btnMonHoc_Click(sender As Object, e As EventArgs) Handles btnMonHoc.Click
        frmMonHoc.Show()
    End Sub
    Private Sub btnDiem_Click(sender As Object, e As EventArgs) Handles btnDiem.Click
        frmDiem.Show()
    End Sub
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub
End Class
