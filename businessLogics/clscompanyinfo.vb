Imports System.Data
Imports Asg.Common
Imports System.Data.SqlClient
Public Class clscompanyinfo
    Dim objLogs As New Utils.Logs
    Dim objdbcomd As New dbfunctionscommand

    Function getcompanyinfo(Optional ByVal _actioncode As String = "",
                            Optional ByVal _lang As String = "",
                            Optional ByVal _id As Integer = Nothing,
                            Optional ByVal _activestatus As Integer = Nothing,
                            Optional ByVal _dbname As String = "",
                            Optional ByVal _server As String = "",
                            Optional ByVal _cmdcomments As String = "") As DataTable

        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spReadCompanyInfo")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@ID", IIf(_id = Nothing, DBNull.Value, _id))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))

            dt = objdbcomd.gettable(cmd, _dbname, _server)

            'If _actioncode = "1" Then
            '    objLogs.WriteResponse("spReadCompanyInfo" & _actioncode & "," & _lang & "," & _id & "," & _activestatus)
            'End If

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function

End Class
