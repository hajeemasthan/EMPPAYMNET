Imports System.Data.SqlClient

Public Class dbfunctionscommand
    Dim objLogs As New Utils.Logs
    Dim objcon As New dbconnections
    Function getconnection(Optional ByVal _dbname As String = "0", Optional ByVal _serversts As String = "0") As SqlConnection
        Dim connetionString As String
        Dim cnn As SqlConnection
        connetionString = objcon.getconnectionstring(_dbname, _serversts)
        cnn = New SqlConnection(connetionString)
        Try
            cnn.Open()
        Catch ex As Exception
            objLogs.ReportError(ex, connetionString)
        End Try
        Return cnn
    End Function
    Function gettable(ByVal cmd As SqlCommand, Optional ByVal _dbname As String = "0", Optional ByVal _serversts As String = "0") As DataTable
        Dim dt As New DataTable
        Try
            Dim con As SqlConnection = getconnection(_dbname, _serversts)
            cmd.Connection = con
            cmd.CommandTimeout = 0
            Dim ad As New SqlDataAdapter(cmd)
            If con.State = ConnectionState.Closed Then con.Open()
            ad.Fill(dt)
            If con.State = ConnectionState.Open Then con.Close()
        Catch ex As Exception
            objLogs.ReportError(ex, "get datatable")
        End Try
        Return dt
    End Function

    Function getdataset(ByVal cmd As SqlCommand, Optional ByVal _dbname As String = "0", Optional ByVal _serversts As String = "0") As DataSet
        Dim ds As New DataSet
        Try
            Dim con As SqlConnection = getconnection(_dbname, _serversts)
            cmd.Connection = con
            cmd.CommandTimeout = 0
            Dim ad As New SqlDataAdapter(cmd)
            If con.State = ConnectionState.Closed Then con.Open()
            ad.Fill(ds)
            If con.State = ConnectionState.Open Then con.Close()
        Catch ex As Exception
            objLogs.ReportError(ex, "get dataset")
        End Try
        Return ds
    End Function

    Function getsinglerecord(ByVal cmd As SqlCommand, Optional ByVal _dbname As String = "0", Optional ByVal _serversts As String = "0") As String
        Dim r As String = ""
        Try

            Dim con As SqlConnection = getconnection(_dbname, _serversts)
            cmd.Connection = con
            cmd.CommandTimeout = 0
            If con.State = ConnectionState.Closed Then con.Open()
            r = cmd.ExecuteScalar()
            If con.State = ConnectionState.Open Then con.Close()

        Catch ex As Exception
            objLogs.ReportError(ex, "get single value")
        End Try

        Return IIf(r Is Nothing, "", r)

    End Function

    Function dmlopeartions(ByVal cmd As SqlCommand, Optional ByVal _dbname As String = "0", Optional ByVal _serversts As String = "0") As String
        Dim r As String = ""
        Try
            Dim con As SqlConnection = getconnection(_dbname, _serversts)
            cmd.Connection = con
            If con.State = ConnectionState.Closed Then con.Open()
            r = cmd.ExecuteNonQuery()
            If con.State = ConnectionState.Open Then con.Close()
        Catch ex As Exception
            objLogs.ReportError(ex, "dmlopeartions")
        End Try
        Return r
    End Function

End Class
