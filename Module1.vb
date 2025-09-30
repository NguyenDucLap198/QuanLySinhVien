Imports System.Data.SqlClient

Module Module1
    Public conn As SqlConnection

    Public connStr As String = "Data Source=.\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True"

    Public Sub KetNoi()
        If conn Is Nothing Then
            conn = New SqlConnection(connStr)
        End If
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Public Function GetTable(sql As String) As DataTable
        Dim da As New SqlDataAdapter(sql, conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        Return dt
    End Function

    Public Sub ExecSQL(sql As String, ParamArray parameters() As SqlParameter)
        Using cmd As New SqlCommand(sql, conn)
            If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                cmd.Parameters.AddRange(parameters)
            End If
            cmd.ExecuteNonQuery()
        End Using
    End Sub
End Module
