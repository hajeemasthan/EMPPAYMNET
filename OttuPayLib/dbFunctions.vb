Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data
Imports System.IO
Imports System.Net
Imports System.Xml

Public Class dbFunctions


    Dim objLogs As New logs

    Dim strConn1 As String = ""

    Dim Conn1 As String = "1"

    Function getConnection(ByVal ConIp As String) As SqlConnection
        Dim con As New SqlConnection
        Select Case ConIp
            Case "1"
                con.ConnectionString = strConn1
            Case Else
                con.ConnectionString = ConIp
        End Select
        Return con
    End Function


    Function isExist(ByVal sql As String, Optional ByVal VarConIp As String = "1") As Boolean
        Try
            Dim ds As DataSet = getDS(Sql, VarConIp)
            If ds.Tables(0).Rows.Count = 0 Then
                Return False
            Else
                Return True
            End If

        Catch ex As Exception
            objLogs.reportError(ex, sql)
            Return False
        End Try

    End Function
    Function getDS(ByVal sql As String, Optional ByVal VarConIp As String = "1") As DataSet
        Dim ds As New DataSet
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            cmd.CommandTimeout = 0
            Dim ad As New SqlDataAdapter(cmd)
            ad.Fill(ds, "dset")

        Catch ex As Exception
            objLogs.ReportError(ex, sql)
        End Try
        Return ds
    End Function

    Function getDS(ByVal cmd As SqlCommand, Optional ByVal VarConIp As String = "1") As DataSet
        Dim ds As New DataSet
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            cmd.Connection = con
            cmd.CommandTimeout = 0
            Dim ad As New SqlDataAdapter(cmd)
            ad.Fill(ds, "dset")

        Catch ex As Exception
            objLogs.reportError(ex)
        End Try
        Return ds
    End Function

    Function getTable(ByVal sql As String, Optional ByVal VarConIp As String = "1") As DataTable
        Dim dt As New DataTable
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            cmd.CommandTimeout = 0
            Dim ad As New SqlDataAdapter(cmd)
            ad.Fill(dt)

        Catch ex As Exception
            objLogs.ReportError(ex, sql)
        End Try
        Return dt
    End Function

    Function getTable(ByVal cmd As SqlCommand, Optional ByVal VarConIp As String = "1") As DataTable
        Dim dt As New DataTable
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            cmd.Connection = con
            cmd.CommandTimeout = 0
            Dim ad As New SqlDataAdapter(cmd)
            ad.Fill(dt)

        Catch ex As Exception
            objLogs.reportError(ex, "Command Execution")
        End Try
        Return dt
    End Function

    Function processQuery(ByVal sql As String, Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try
            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            cmd.CommandTimeout = 0
            If con.State = ConnectionState.Closed Then con.Open()
            r = cmd.ExecuteNonQuery()
            If con.State = ConnectionState.Open Then con.Close()

        Catch ex As Exception
            objLogs.reportError(ex, sql)
        End Try
        Return r
    End Function



    Function getSingleRecord(ByVal sql As String, Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try

            Dim con As SqlConnection = getConnection(VarConIp)
            Dim cmd As New SqlCommand(sql, con)
            cmd.CommandTimeout = 0
            If con.State = ConnectionState.Closed Then con.Open()
            r = cmd.ExecuteScalar()
            If con.State = ConnectionState.Open Then con.Close()

        Catch ex As Exception
            objLogs.ReportError(ex, sql)
        End Try

        Return IIf(r Is Nothing, "", r)

    End Function


    Function ExecuteNonQuery(ByVal cmd As SqlCommand, Optional ByVal VarConIp As String = "1") As String
        Dim r As String = ""
        Try

            Dim con As SqlConnection = getConnection(VarConIp)
            cmd.CommandTimeout = 0
            cmd.Connection = con
            If con.State = ConnectionState.Closed Then con.Open()
            r = cmd.ExecuteNonQuery()
            If con.State = ConnectionState.Open Then con.Close()
        Catch ex As Exception
            objLogs.reportError(ex)
        End Try

        Return IIf(r Is Nothing, "", r)

    End Function



End Class


