Imports System.Data
Imports Asg.Common
Imports System.Data.SqlClient
Public Class clsfaq
    Dim objdbcomd As New dbfunctionscommand
    Dim objLogs As New Utils.Logs

    Function getfaq(Optional ByVal _actioncode As String = "",
                        Optional ByVal _lang As String = "",
                        Optional ByVal _activestatus As Integer = Nothing,
                        Optional ByVal _dbname As String = "",
                        Optional ByVal _server As String = "",
                        Optional ByVal _cmdcomments As String = "1") As DataTable


        Dim dt As DataTable = Nothing
        Try
            Dim cmd = New SqlCommand("spfaq")
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@ActionCode", IIf(_actioncode = "", DBNull.Value, _actioncode))
            cmd.Parameters.AddWithValue("@Lang", IIf(_lang = "", DBNull.Value, _lang))
            cmd.Parameters.AddWithValue("@ActiveStatus", IIf(_activestatus = Nothing, DBNull.Value, _activestatus))
            dt = objdbcomd.gettable(cmd, _dbname, _server)

            ' objLogs.WriteResponse("spfaq" & _actioncode & "," & _lang & "," & _activestatus)

        Catch ex As Exception
            objLogs.ReportError(ex, _cmdcomments)
            Return dt
        End Try
        Return dt

    End Function

End Class
